"""Offline checks for the Terraform / Syndicate handoff in docs/plans/M2d.md."""

from collections import Counter
from contextlib import chdir
import json
import os
from pathlib import Path
import re
import runpy
import unittest
from unittest.mock import patch


FOUNDATION = Path(__file__).resolve().parents[1]
ROOT = FOUNDATION.parent
SERVICE = ROOT / "service"
LAMBDAS = SERVICE / "dnapp/lambdas"
PLATFORM = ROOT / "docs/build-plan/platform.md"
REGION = "us-west-2"
ACCOUNT = "000000000000"
POOL = "us-west-2_example"
QUEUE = "restaurant-reports-queue"
SENDER = "sender@example.invalid"
POOL_ARN = f"arn:aws:cognito-idp:{REGION}:{ACCOUNT}:userpool/{POOL}"
QUEUE_ARN = f"arn:aws:sqs:{REGION}:{ACCOUNT}:{QUEUE}"
TABLE_ARN = f"arn:aws:dynamodb:{REGION}:{ACCOUNT}:table/"
HANDLERS = {
    "api-handler": "APIHandler::APIHandler.Function::FunctionHandler",
    "reports-handler": "ReportsHandler::ReportsHandler.Function::FunctionHandler",
    "report-sender": "ReportSender::ReportSender.Function::FunctionHandler",
}

# The CLI output names and the consuming shell variables are case sensitive.
OUTPUTS = {
    "pool_id": ("POOL_ID", "aws_cognito_user_pool.restaurant.id"),
    "client_id": ("CLIENT_ID", "aws_cognito_user_pool_client.api.id"),
    "catalog_bucket": ("CATALOG_BUCKET", 'aws_s3_bucket.app["catalog"].bucket'),
    "profile_bucket": ("PROFILE_BUCKET", 'aws_s3_bucket.app["profile"].bucket'),
    "swagger_bucket": ("SWAGGER_BUCKET", 'aws_s3_bucket.app["swagger"].bucket'),
    "frontend_bucket": ("WEB_BUCKET", 'aws_s3_bucket.app["frontend"].bucket'),
    "cloudfront_distribution_domain_name": ("CDN_HOST", "aws_cloudfront_distribution.frontend.domain_name"),
    "cloudfront_distribution_id": ("CDN_ID", "aws_cloudfront_distribution.frontend.id"),
}

# The index name alone is not unique. The ordered keys belong to a table/index pair.
TABLES = {
    "Locations": ("id",),
    "Dishes": ("id",),
    "Tables": ("id",),
    "Waiters": ("userId",),
    "Reservations": ("id",),
    "Orders": ("orderId", "customerId"),
    "GroupReservations": ("groupReservationId",),
    "GuestSessions": ("guestSessionId",),
    "Feedback": ("reservationId", "createdAt"),
    "ProfileImages": ("userId",),
    "Notifications": ("id",),
    "Reports": ("waiterId", "date"),
    "ReportsHistory": ("id",),
}
INDEXES = {
    ("Tables", "locationId-tableNumber-index"): ("locationId", "tableNumber"),
    ("Waiters", "locationId-index"): ("locationId",),
    ("Reservations", "GSI_ByTableId"): ("tableId",),
    ("Reservations", "GSI_WaiterId"): ("waiterId",),
    ("Reservations", "GSI_UserId"): ("customerId",),
    ("Orders", "GSI_CustomerId"): ("customerId",),
    ("Orders", "GSI_ReservationId"): ("reservationId",),
    ("GroupReservations", "reservationToken"): ("reservationToken",),
    ("GroupReservations", "reservationId"): ("reservationId",),
    ("GuestSessions", "groupReservationId"): ("groupReservationId",),
    ("GuestSessions", "guestSessionTokenHash"): ("guestSessionTokenHash",),
    ("Feedback", "locationId-createdAt-index"): ("locationId", "createdAt"),
    ("Notifications", "UserIdIndex"): ("userId",),
    ("ReportsHistory", "UserIdIndex"): ("userId",),
}


def unique(pairs):
    result = {}
    for key, value in pairs:
        if key in result:
            raise AssertionError(f"duplicate member {key}")
        result[key] = value
    return result


def read_json(path):
    return json.loads(path.read_text(encoding="utf-8"), object_pairs_hook=unique)


# Read only the declaration subset needed here. Terraform validates the module and
# evaluates expressions. Treat quoted strings and heredocs as opaque tokens.
TOKEN = re.compile(
    r'(?P<comment>#[^\n]*|//[^\n]*|/\*[\s\S]*?\*/)'
    r'|<<-?(?P<end>\w+)[ \t]*\n[\s\S]*?^[ \t]*(?P=end)[ \t]*$'
    r'|"(?:\\.|[^"\\])*"|[\w.-]+|[^\s]|\n',
    re.MULTILINE,
)


def declarations(source):
    """Return top-level block headers and bodies, preserving duplicate labels."""
    header, body = [], []
    depth = 0
    for match in TOKEN.finditer(source):
        if match.group("comment"):
            continue
        token = match[0]
        if token == "{":
            depth += 1
            if depth == 1:
                continue
        elif token == "}":
            depth -= 1
            if depth == 0:
                yield tuple(header), "".join(body).strip()
                header, body = [], []
                continue
        if depth:
            body.append(token)
        elif token != "\n":
            header.append(token.strip('"'))
    if depth or header:
        raise AssertionError(f"unbalanced or unsupported declaration {header}")


def root_blocks():
    for path in sorted(FOUNDATION.glob("*.tf")):
        yield from declarations(path.read_text(encoding="utf-8"))


def single_block(*header):
    matches = [body for labels, body in root_blocks() if labels == header]
    if len(matches) != 1:
        raise AssertionError(f"expected one {header}, found {len(matches)}")
    return matches[0]


def check_keys(test, definition, fields, prefixes):
    for index, prefix in enumerate(prefixes):
        name, kind = prefix + "_name", prefix + "_type"
        if index < len(fields):
            test.assertEqual(definition[name], fields[index])
            test.assertEqual(definition[kind], "N" if fields[index] == "tableNumber" else "S")
        else:
            test.assertNotIn(name, definition)
            test.assertNotIn(kind, definition)


class Bindings(unittest.TestCase):
    def setUp(self):
        self.aliases = {
            "region": REGION, "account_id": ACCOUNT, "pool_id": POOL, "client_id": "client123",
            "imagesBucketName": f"restaurant-backend-dev-images-{ACCOUNT}",
            "profileImagesBucketName": f"restaurant-backend-dev-profile-images-{ACCOUNT}",
            "reports_queue_name": QUEUE, "email_from": SENDER, "lambdas_alias_name": "dev",
        }

    def resolve(self, text):
        return re.sub(r"\$\{(\w+)\}", lambda m: self.aliases[m[1]], text)

    def test_backend(self):
        """CLOUD-TF-BACKEND"""
        backends = [
            (labels, body)
            for header, source in root_blocks() if header == ("terraform",)
            for labels, body in declarations(source) if labels[0] == "backend"
        ]
        self.assertEqual(len(backends), 1)
        header, body = backends[0]
        self.assertEqual(header, ("backend", "s3"))
        self.assertCountEqual(body.split(), ["encrypt=true", "use_lockfile=true"])

    def test_provider(self):
        """CLOUD-TF-PROVIDER"""
        for name in ("aws_region", "account_id"):
            variable = single_block("variable", name).splitlines()
            self.assertIn("type=string", variable)
            self.assertFalse(any(line.startswith("default=") for line in variable))
        config = "\n".join(body for header, body in root_blocks() if header == ("terraform",))
        self.assertIn('required_version=">= 1.10.0, < 2.0.0"', config.splitlines())
        self.assertRegex(config, r'required_providers\{\s*aws=\{\s*source="hashicorp/aws"\s+version="~> 5.0"\s*\}')
        lock = (FOUNDATION / ".terraform.lock.hcl").read_text(encoding="utf-8")
        [(provider, settings)] = list(declarations(lock))
        self.assertEqual(provider, ("provider", "registry.terraform.io/hashicorp/aws"))
        self.assertIn('version="5.100.0"', settings.splitlines())
        self.assertIn('constraints="~> 5.0"', settings.splitlines())
        self.assertIn('"h1:H3mU/7URhP0uCRGK8jeQRKxx2XFzEqLiOq/L2Bbiaxs="', settings)
        self.assertEqual(len(set(re.findall(r'"zh:[0-9a-f]{64}"', settings))), 15)
        aws = single_block("provider", "aws").splitlines()
        self.assertIn("region=var.aws_region", aws)
        self.assertIn("allowed_account_ids=[var.account_id]", aws, "missing account guard")

    def test_mapping(self):
        """CLOUD-TF-MAPPING"""
        for function in HANDLERS:
            config = read_json(LAMBDAS / function / "lambda_config.json")
            expected = [{
                "resource_type": "sqs_trigger",
                "target_queue": "${reports_queue_name}",
                "batch_size": 10,
                "batch_window": 0,
                "function_response_types": ["ReportBatchItemFailures"],
            }] if function == "reports-handler" else []
            self.assertEqual(config["event_sources"], expected)
            if expected:
                trigger = config["event_sources"][0]
                self.assertIs(type(trigger["batch_window"]), int)
                self.assertEqual(self.resolve(trigger["target_queue"]), QUEUE)
        self.assertFalse(any(header[:2] == ("resource", "aws_lambda_event_source_mapping")
                             for header, _ in root_blocks()))

    def test_ownership(self):
        """CLOUD-TF-OWNERSHIP"""
        blocks = list(root_blocks())
        outputs = [name for (kind, *names), _ in blocks if kind == "output" for name in names]
        self.assertCountEqual(outputs, list(OUTPUTS),
                              f"found {len(outputs)} of 8 outputs")
        for name, (_, reference) in OUTPUTS.items():
            body = single_block("output", name)
            self.assertIn("value=" + reference, body.splitlines(), name)

        # The four instances of app and their names are checked in the mock plan.
        # Only Terraform owns those buckets. The two bootstrap buckets, objects,
        # fixtures, SES, tables, API, worker mapping and functions are external.
        allowed_types = {
            "aws_cognito_user_pool", "aws_cognito_user_pool_client", "aws_s3_bucket",
            "aws_s3_bucket_server_side_encryption_configuration", "aws_s3_bucket_public_access_block",
            "aws_s3_bucket_policy", "aws_s3_bucket_website_configuration",
            "aws_cloudfront_origin_access_control", "aws_cloudfront_distribution",
            "aws_sqs_queue", "aws_scheduler_schedule", "aws_iam_role", "aws_iam_policy",
            "aws_iam_role_policy_attachment",
        }
        resources = [header[1:] for header, _ in blocks if header[0] == "resource"]
        self.assertEqual({kind for kind, _ in resources}, allowed_types)
        self.assertFalse(any(header[0] == "module" for header, _ in blocks))
        self.assertCountEqual([name for kind, name in resources if kind == "aws_s3_bucket"], ["app"])
        self.assertCountEqual([name for kind, name in resources if kind == "aws_s3_bucket_policy"],
                              ["catalog", "swagger", "frontend"])
        for kind in ("aws_iam_role", "aws_iam_policy", "aws_iam_role_policy_attachment"):
            self.assertEqual([name for k, name in resources if k == kind], ["scheduler"])
        self.assertCountEqual([path.parent.name for path in LAMBDAS.glob("*/lambda_config.json")], HANDLERS.keys())
        self.assertCountEqual([path.parent.name for path in LAMBDAS.glob("*/deployment_resources.json")], HANDLERS.keys())

        tables = read_json(SERVICE / "deployment_resources.json")
        self.assertEqual(tables.keys(), TABLES.keys())
        index_names = []
        for name, table in tables.items():
            self.assertEqual(table["resource_type"], "dynamodb_table")
            check_keys(self, table, TABLES[name], ("hash_key", "sort_key"))
            for index in table.get("global_indexes", []):
                key = name, index["name"]
                index_names.append(key)
                check_keys(self, index, INDEXES[key], ("index_key", "index_sort_key"))
        self.assertCountEqual(index_names, INDEXES.keys())

        # Trace the actual operator commands without sourcing any private file.
        guide = PLATFORM.read_text(encoding="utf-8")
        bindings = re.findall(r'^(\w+)="\$\(terraform output -raw (\w+)\)"$', guide, re.MULTILINE)
        self.assertCountEqual(bindings, [(shell, name) for name, (shell, _) in OUTPUTS.items()])
        for binding in (
            'export TF_VAR_account_id="$EXPECTED_ACCOUNT_ID"', 'export TF_VAR_aws_region="$AWS_REGION"',
            '--arg b "$ARTIFACT_BUCKET"', 'deploy_target_bucket:$b', '--arg a "$TF_VAR_account_id"',
            '--arg r "$AWS_REGION"', '--arg p "$POOL_ID"', '--arg c "$CLIENT_ID"',
            '--arg i "$CATALOG_BUCKET"', '--arg b "$PROFILE_BUCKET"', '--arg f "$EMAIL_FROM"',
            'region:$r,account_id:$a,pool_id:$p,client_id:$c,imagesBucketName:$i,profileImagesBucketName:$b',
            'email_from:$f,user_pool_name:"restaurant-backend-user-pool",reports_queue_name:"restaurant-reports-queue"',
            'aws s3 sync "$BROWSER_OUT/" "s3://$WEB_BUCKET/"',
            'aws s3 sync "$SWAGGER_OUT/" "s3://$SWAGGER_BUCKET/"',
            'jq --arg url "$BACKEND_URL"', '"$SWAGGER_OUT/openapi.json"',
            'aws cloudfront create-invalidation --distribution-id "$CDN_ID"',
            '"https://$CDN_HOST/"', '"https://$CDN_HOST/join/example-invite"',
        ):
            self.assertIn(binding, guide)

    def test_gateway(self):
        """CLOUD-TF-GATEWAY"""
        inputs = {"AWS_REGION": REGION, "TF_VAR_account_id": ACCOUNT,
                  "POOL_ID": POOL, "TEST_CIDRS": '["192.0.2.10/32"]'}
        public = read_json(SERVICE / "openapi.json")
        with chdir(SERVICE), patch.dict(os.environ, inputs, clear=True):
            render = runpy.run_path("scripts/render-gateway.py")["render"]
            gateway = json.loads(render(), object_pairs_hook=unique)
        self.assertEqual(gateway["info"]["title"], "restaurant-backend-api")
        self.assertEqual(gateway["servers"][0], {
            "url": "https://api.invalid/{basePath}", "variables": {"basePath": {"default": "develop"}},
        })
        prefix = "x-amazon-apigateway-"
        scheme = gateway["components"]["securitySchemes"]["cognito_authorizer"]
        self.assertEqual((scheme["type"], scheme["name"], scheme["in"]), ("apiKey", "Authorization", "header"))
        self.assertEqual(scheme[prefix + "authtype"], "cognito_user_pools")
        self.assertEqual(scheme[prefix + "authorizer"], {
            "type": "cognito_user_pools", "identitySource": "method.request.header.Authorization",
            "providerARNs": [POOL_ARN],
        })
        policy = gateway[prefix + "policy"]
        self.assertEqual(policy["Version"], "2012-10-17")
        scope = {"Principal": "*", "Action": "execute-api:Invoke", "Resource": "execute-api:/*"}
        self.assertCountEqual(policy["Statement"], [
            {"Effect": "Allow", **scope},
            {"Effect": "Deny", **scope, "Condition": {"NotIpAddress": {"aws:SourceIp": ["192.0.2.10/32"]}}},
        ])
        self.assertEqual(gateway["paths"].keys(), public["paths"].keys())
        self.assertEqual(len(gateway["paths"]), 51)
        proxy = {
            "type": "aws_proxy", "httpMethod": "POST",
            "uri": (f"arn:aws:apigateway:{REGION}:lambda:path/2015-03-31/functions/"
                    f"arn:aws:lambda:{REGION}:{ACCOUNT}:function:api-handler:dev/invocations"),
        }
        counts = Counter()
        for path, methods in gateway["paths"].items():
            contract = public["paths"][path]
            self.assertEqual(set(methods), set(contract) | {"options"}, path)
            for verb, operation in methods.items():
                if verb == "parameters":
                    continue
                self.assertEqual(operation[prefix + "integration"], proxy, (verb, path))
                security = operation["security"]
                if verb == "options":
                    self.assertEqual(security, [])
                    self.assertIn("200", operation["responses"])
                    counts["options"] += 1
                else:
                    self.assertEqual(security, contract[verb]["security"], (verb, path))
                    self.assertIn(security, ([], [{"cognito_authorizer": []}]))
                    counts["cognito" if security else "public"] += 1
        self.assertEqual(counts, {"options": 51, "cognito": 41, "public": 28})
        self.assertTrue(any("patch" in item for item in gateway["paths"].values()))
        self.assertCountEqual(gateway[prefix + "binary-media-types"], ["application/pdf", "application/vnd.ms-excel"])
        for error in ("DEFAULT_4XX", "DEFAULT_5XX"):
            headers = gateway[prefix + "gateway-responses"][error]["responseParameters"]
            self.assertEqual(headers["gatewayresponse.header.Access-Control-Allow-Origin"], "'*'")

        # M2c.REVIEW r2 exercised the 51 preflights and seven proxy cases through
        # FunctionHandler. Here we trace their bindings to the proxy boundary.
        api = LAMBDAS / "api-handler"
        function = (api / "Function.cs").read_text(encoding="utf-8")
        dispatcher = (api / "RouteDispatcher.cs").read_text(encoding="utf-8")
        for statement in (
            "RouteDispatcher.Preflight(request) ?? await dispatch(request, context)",
            "return WithCors(response)", 'origin = "Access-Control-Allow-Origin"', 'headers[origin] = "*"',
            'disposition = "Content-Disposition"', 'headers["Access-Control-Expose-Headers"] = disposition',
        ):
            self.assertIn(statement, function)
        for statement in (
            '["Access-Control-Allow-Headers"] = "Authorization, Content-Type"',
            '["Access-Control-Allow-Methods"] = string.Join(", ", methods)',
            "RouteRegistry.Match(method, request.Path, out _)",
        ):
            self.assertIn(statement, dispatcher)
        self.assertIn('export BACKEND_URL="https://${API_ID}.execute-api.${AWS_REGION}.amazonaws.com/develop"',
                      PLATFORM.read_text(encoding="utf-8"))

    def function_grants(self, name, environment):
        folder = LAMBDAS / name
        config = read_json(folder / "lambda_config.json")
        self.assertEqual(config["resource_type"], "lambda")
        self.assertEqual(config["name"], name)
        self.assertEqual(config["func_name"], HANDLERS[name])
        self.assertIs(config["publish_version"], True)
        self.assertEqual(config["alias"], "${lambdas_alias_name}")
        self.assertEqual(self.resolve(config["alias"]), "dev")
        self.assertEqual(config["env_variables"], environment)
        for value in config["env_variables"].values():
            self.assertNotIn("${", self.resolve(value))
        if name == "api-handler":
            self.assertEqual(config["logs_expiration"], 30)
        else:
            self.assertNotIn("logs_expiration", config)

        role, policy = name + "-role", name + "-policy"
        self.assertEqual(config["iam_role_name"], role)
        resources = read_json(folder / "deployment_resources.json")
        self.assertEqual(set(resources), {role, policy})
        self.assertEqual(resources[role], {
            "resource_type": "iam_role", "principal_service": "lambda", "custom_policies": [policy],
        })
        self.assertEqual(resources[policy]["resource_type"], "iam_policy")
        content = resources[policy]["policy_content"]
        self.assertEqual(content["Version"], "2012-10-17")
        grants = set()
        for statement in content["Statement"]:
            self.assertEqual(statement["Effect"], "Allow")
            self.assertFalse(set(statement) - {"Sid", "Effect", "Action", "Resource"})
            actions = statement["Action"]
            targets = statement["Resource"]
            for target in [targets] if isinstance(targets, str) else targets:
                if not target.startswith("arn:aws:s3:"):
                    self.assertIn(":${region}:${account_id}:", target)
                for key in ("pool_id", "imagesBucketName", "profileImagesBucketName", "reports_queue_name", "email_from"):
                    self.assertNotIn(self.aliases[key], target, f"expected alias for {key}")
                for action in [actions] if isinstance(actions, str) else actions:
                    grants.add((action, self.resolve(target)))
        log = f"arn:aws:logs:{REGION}:{ACCOUNT}:log-group:/aws/lambda/{name}"
        self.consume(grants, "logs:CreateLogGroup", log, log + ":*")
        for action in ("logs:CreateLogStream", "logs:PutLogEvents"):
            self.consume(grants, action, log + ":log-stream:*", log + ":*")
        return grants

    def consume(self, grants, action, *targets):
        """Require one permitted resource form and leave unrelated grants visible."""
        choices = {(action, target) for target in targets}
        self.assertTrue(grants & choices, f"missing {action} for {targets}")
        grants.difference_update(choices)

    def check_tables(self, grants, tables):
        for table, names in tables.items():
            resource = TABLE_ARN + table
            self.consume(grants, "dynamodb:DescribeTable", resource)
            for name in names.split():
                if name == "Save":
                    writes = {("dynamodb:PutItem", resource), ("dynamodb:UpdateItem", resource)}
                    self.assertTrue(grants & writes, f"missing write for {table}")
                    grants.difference_update(writes)
                else:
                    self.consume(grants, "dynamodb:" + name, resource)

    def test_api(self):
        """CLOUD-TF-API"""
        grants = self.function_grants("api-handler", {
            "REGION": "${region}", "reports_queue_name": "${reports_queue_name}",
            "COGNITO_USER_POOL_ID": "${pool_id}", "COGNITO_USER_POOL_CLIENT_ID": "${client_id}",
            "imagesBucketName": "${imagesBucketName}", "profileImagesBucketName": "${profileImagesBucketName}",
            "locationsTable": "Locations", "dishesTable": "Dishes", "tablesTable": "Tables",
            "WaiterListTableName": "Waiters", "reservationsTable": "Reservations", "ordersTable": "Orders",
            "groupReservationsTable": "GroupReservations", "guestSessionTable": "GuestSessions",
            "FEEDBACK_TABLE_NAME": "Feedback", "profileImagesTable": "ProfileImages",
            "reportsTable": "Reports", "reportsHistoryTable": "ReportsHistory", "notificationsTable": "Notifications",
            "notificationsUserIdIndex": "UserIdIndex", "reservationsTableGlobalIndex": "GSI_ByTableId",
            "reservationsWaiterIdGlobalIndex": "GSI_WaiterId", "reservationsCustomerIdGlobalIndex": "GSI_UserId",
            "OrderIndexReservationId": "GSI_ReservationId", "waitersGlobalIndex": "locationId-index",
            "tableLocationIdIndex": "locationId-tableNumber-index", "feedbackGlobalIndex": "locationId-createdAt-index",
        })
        for action in ("AdminConfirmSignUp", "AdminAddUserToGroup", "AdminRemoveUserFromGroup",
                       "ListUsers", "AdminUpdateUserAttributes"):
            self.consume(grants, "cognito-idp:" + action, POOL_ARN)
        for action in ("AdminGetUser", "AdminListGroupsForUser", "ListUsersInGroup"):
            grants.discard(("cognito-idp:" + action, POOL_ARN))
        for action in ("sqs:GetQueueUrl", "sqs:SendMessage"):
            self.consume(grants, action, QUEUE_ARN)
        for prefix in ("dishes", "locations"):
            self.consume(grants, "s3:PutObject", f"arn:aws:s3:::{self.aliases['imagesBucketName']}/assets/img/{prefix}/*")
        profile = f"arn:aws:s3:::{self.aliases['profileImagesBucketName']}/profile-img/"
        for action in ("s3:GetObject", "s3:PutObject"):
            self.consume(grants, action, profile + "user_*", profile + "*")

        # Transactions require the underlying Orders put and group write.
        self.check_tables(grants, {
            "Locations": "GetItem Scan Save DeleteItem", "Dishes": "GetItem Scan BatchGetItem Save DeleteItem",
            "Tables": "GetItem Save DeleteItem", "Waiters": "GetItem Save DeleteItem",
            "Reservations": "GetItem Save", "Orders": "GetItem Scan PutItem",
            "GroupReservations": "GetItem Save", "GuestSessions": "GetItem Save DeleteItem",
            "Feedback": "Query Save", "ProfileImages": "GetItem Save", "Notifications": "GetItem Save",
            "Reports": "Scan", "ReportsHistory": "Save",
        })
        for table, index in INDEXES:
            prefix = TABLE_ARN + table + "/index/"
            if ("dynamodb:Query", prefix + "*") not in grants:
                self.consume(grants, "dynamodb:Query", prefix + index)
        for table, _ in INDEXES:
            grants.discard(("dynamodb:Query", TABLE_ARN + table + "/index/*"))
        self.assertEqual(grants, set())

    def test_worker(self):
        """CLOUD-TF-WORKER"""
        grants = self.function_grants("reports-handler", {
            "ReportsTableName": "Reports", "AwsRegion": "${region}",
        })
        for action in ("sqs:ReceiveMessage", "sqs:DeleteMessage", "sqs:GetQueueAttributes"):
            self.consume(grants, action, QUEUE_ARN)
        self.check_tables(grants, {"Reports": "GetItem Save"})
        self.assertEqual(grants, set())

    def test_sender(self):
        """CLOUD-TF-SENDER"""
        grants = self.function_grants("report-sender", {
            "ReportTableName": "Reports", "LocationTableName": "Locations", "Region": "${region}",
            "CognitoUserPoolId": "${pool_id}", "EmailFrom": "${email_from}",
        })
        self.check_tables(grants, {"Reports": "GetItem Scan", "Locations": "GetItem Scan"})
        self.consume(grants, "cognito-idp:ListUsersInGroup", POOL_ARN)
        self.consume(grants, "ses:SendRawEmail", f"arn:aws:ses:{REGION}:{ACCOUNT}:identity/{SENDER}")
        self.assertEqual(grants, set())
