"""Render the isolated REST gateway from the public OpenAPI definition."""

import ipaddress
import json
import os
import re
import sys
from pathlib import Path


def unique_object(pairs):
    result = {}
    for key, value in pairs:
        if key in result:
            raise ValueError(f"duplicate JSON member: {key}")
        result[key] = value
    return result


def tester_policy(raw):
    entries = json.loads(raw)
    if not isinstance(entries, list) or not entries:
        raise ValueError("TEST_CIDRS must be a nonempty array")

    networks = []
    for entry in entries:
        if not isinstance(entry, str):
            raise ValueError("each tester network must be a string")
        network = ipaddress.ip_network(entry)
        if network.prefixlen == 0:
            raise ValueError("unrestricted tester networks are forbidden")
        networks.append(str(network))

    scope = {"Principal": "*", "Action": "execute-api:Invoke", "Resource": "execute-api:/*"}
    return {
        "Version": "2012-10-17",
        "Statement": [
            {"Effect": "Allow", **scope},
            {
                "Effect": "Deny",
                **scope,
                "Condition": {"NotIpAddress": {"aws:SourceIp": networks}},
            },
        ],
    }


def bind_routes(paths, region, account):
    proxy = {
        "type": "aws_proxy",
        "httpMethod": "POST",
        "uri": (
            f"arn:aws:apigateway:{region}:lambda:path/2015-03-31/functions/"
            f"arn:aws:lambda:{region}:{account}:function:api-handler:dev/invocations"
        ),
    }
    cognito = public = 0
    for path, item in paths.items():
        for method, operation in item.items():
            if method == "parameters":
                continue
            if method not in {"get", "post", "put", "patch", "delete"}:
                raise ValueError(f"unexpected operation on {path}: {method}")
            if operation["security"] == [{"cognito_authorizer": []}]:
                cognito += 1
            elif operation["security"] == []:
                public += 1
            else:
                raise ValueError(f"unexpected security on {method} {path}")
            operation["x-amazon-apigateway-integration"] = proxy

        options = {
            "security": [],
            "responses": {"200": {"description": "CORS preflight"}},
            "x-amazon-apigateway-integration": proxy,
        }
        # A preflight needs the same URL variables even when product methods
        # declare them individually instead of on their shared path.
        names = re.findall(r"\{([^}]+)\}", path)
        if names and "parameters" not in item:
            options["parameters"] = [
                {"in": "path", "name": name, "required": True, "schema": {"type": "string"}}
                for name in names
            ]
        item["options"] = options

    if (len(paths), cognito, public) != (51, 41, 28):
        raise ValueError("unexpected path or authorization counts")


def render():
    region = os.environ["AWS_REGION"]
    account = os.environ["TF_VAR_account_id"]
    pool = os.environ["POOL_ID"]
    policy = tester_policy(os.environ["TEST_CIDRS"])
    with Path("openapi.json").open(encoding="utf-8") as source:
        api = json.load(source, object_pairs_hook=unique_object)

    api["info"]["title"] = "restaurant-backend-api"
    api["servers"] = [{
        "url": "https://api.invalid/{basePath}",
        "variables": {"basePath": {"default": "develop"}},
    }]
    scheme = api["components"]["securitySchemes"]["cognito_authorizer"]
    scheme["x-amazon-apigateway-authtype"] = "cognito_user_pools"
    scheme["x-amazon-apigateway-authorizer"] = {
        "type": "cognito_user_pools",
        "identitySource": "method.request.header.Authorization",
        "providerARNs": [f"arn:aws:cognito-idp:{region}:{account}:userpool/{pool}"],
    }
    bind_routes(api["paths"], region, account)
    api["x-amazon-apigateway-policy"] = policy
    api["x-amazon-apigateway-binary-media-types"] = ["application/pdf", "application/vnd.ms-excel"]
    api["x-amazon-apigateway-gateway-responses"] = {
        error: {"responseParameters": {"gatewayresponse.header.Access-Control-Allow-Origin": "'*'"}}
        for error in ("DEFAULT_4XX", "DEFAULT_5XX")
    }
    return json.dumps(api, indent=2, allow_nan=False) + "\n"


if __name__ == "__main__":
    try:
        document = render()
    except (ValueError, KeyError) as error:
        sys.exit(f"Invalid gateway input: {error}")
    Path("restaurant_oas_v3.json").write_text(document, encoding="utf-8", newline="\n")
