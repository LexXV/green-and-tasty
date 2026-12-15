# M2c gateway and functions plan

[M2a.REVIEW r1](../build-progress.md#m2areview-r1) passed for the HTTP declarations. [M2b.REVIEW r1](../build-progress.md#m2breview-r1) passed with 361 tests and confirmed the 13 tables and 14 indexes. [M2c.PLAN r1](../build-progress.md#approved-m2cplan-r1) defines [209 pending cases](../acceptance-ledger.md#m2c--gateway-and-functions) for the [M2c slice](../build-plan/README.md#m2-dispatch-data-and-deployment-declarations). This step changes documentation only.

## Scope and evidence

M2c adds gateway verification for every [operation](../build-plan/api-contract.md#contract-checks). It owns no new business method. The [M2a inventory](M2a.md#operation-inventory) supplies the handler templates and feature owners. The [storage plan](M2b.md) covers persistence. Feature slices retain their application success, rejection, stored keys and emitted effects. At M7e require successful calls through the API Lambda for all 69 operations. Keep M7b and M7d cross-year checks pending.

Use permanent `API-GW-` IDs and the [coverage rules](../build-plan/acceptance.md#coverage-and-completion). Test paths below are under `service/tests/Restaurant.Tests/`.

| IDs after the prefix | Count | Planned test file | Local observation |
|---|---:|---|---|
| ROUTE | 69 | GatewayContractTests.cs | Compare one product method with its independent source row. |
| OPTIONS | 51 | GatewayContractTests.cs | Read one preflight declaration per public path. |
| PREFLIGHT | 51 | GatewayCorsTests.cs | Call the API Lambda before product dispatch. |
| SET, STAGE, AUTHORIZER, POLICY, BINARY, 4XX, 5XX | 7 | GatewayContractTests.cs | Check whole-document properties and integration scope. |
| CIDR | 10 | GatewayRendererTests.cs | Check canonical networks, policy comparison and refusal to write invalid output. |
| PROXY | 7 | GatewayCorsTests.cs | Check success, route miss, domain failure, unexpected failure and three downloads. |
| FUNCTION | 12 | LambdaManifestTests.cs | Check configuration, environment, role and Linux target for each project. |
| WORKER-MAPPING | 1 | LambdaManifestTests.cs | Inspect the SQS source on the worker. |
| SWAGGER | 1 | SwaggerUiTests.cs | Inspect the pinned assets, pages and relative definition URL. |

## Local fixtures

Use synthetic account `000000000000`, region `us-west-2`, pool `us-west-2_example` and tester source `192.0.2.10/32`. Substitute synthetic client and bucket names, a controlled fixture sender such as `sender@example.invalid`, queue `restaurant-reports-queue` and alias `dev`. No profile, deployment credentials, AWS resources or live network are needed for these observations. Start each renderer case in a fresh directory with an unchanged copy of the input definition. Keep fault cases separate from the valid render. Use an absent output and a second fixture containing sentinel bytes for each rejection.

For each Lambda case use a fresh proxy request, fake context, recording handler and recording dependencies. Fix the clock at `2030-01-07T10:00:00Z` where needed. Use one concrete segment per parameter, for example `L` for location ID, `D` for dishId, `R` for reservationId, `G` for groupReservationId, `J` for guestSessionId and `invite` for token. Leave the path literal outside these substitutions. For preflight send an Origin, the requested method and requested header names. Do not send claims or bearer tokens. For account proxy fixtures use C's synthetic claims. Keep guest and account credentials separate. No local case writes stored keys, emits SQS messages, delivers email or calls external clients.

Before BUILD, expect a concrete `OPTIONS /register` request to return 404 where its local case requires 200. The existing dispatcher attempts product matching first. The renderer, Lambda metadata, Linux runtime declarations and Swagger assets are initially absent. Distinguish these missing deliverables from an unavailable Python interpreter, jq, .NET SDK, locked packages or failed setup. Leave unavailable observations pending. Require TEST-REVIEW before implementation.

## Gateway and proxy

Plan `service/scripts/render-gateway.py` to read `service/openapi.json` and the four environment variables in the [renderer procedure](../build-plan/platform.md#generate-the-test-gateway). The resulting `service/restaurant_oas_v3.json` is environment-specific and already ignored. Keep the public definition, registry and M2b table manifest as inputs.

1. Extract expected method, template, gateway access, actor, inputs, success and failure shapes from the eight [HTTP tables](../build-plan/api-contract.md#reading-the-tables). Exclude examples and mapping tables. Use an independent test inventory. Check the registry's uppercase method, template, access and body type. Check both OpenAPI documents for exact path and query parameter names, required flags, request bodies, response status codes, media, schema references and casing. Preserve guest `SessionId` and `SessionToken` and numeric booking and order states. Detect duplicate object members before building dictionaries. Reject omissions, extras, duplicates, renamed segments and incorrect security even if totals match.
2. Apply only the two mappings below. The public and rendered definitions use required string parameter `id` for the variable child of `/locations`. The handler receives `locationId` from the concrete URL. Keep all other parameters, including `dishId`, unchanged.
3. Require 69 product operations on 51 paths. Exactly 41 declare `[{"cognito_authorizer":[]}]` and 28 declare `[]`. The `apiKey` scheme `cognito_authorizer` uses `Authorization` in the header. Require `x-amazon-apigateway-authtype` and authorizer `type` equal to `cognito_user_pools` and only the synthetic pool ARN in `providerARNs`. The identity source is `method.request.header.Authorization`. Account routes receive the ID token as a bearer. The password-change body carries its own access token. Guest session bearers are authenticated inside the application on NONE methods.
4. Require title `restaurant-backend-api` and first server `https://api.invalid/{basePath}` with `variables.basePath.default` equal to `develop`. Require one extra `options` with explicit empty security and HTTP 200 on each rendered path. For all 120 integrations require `type=aws_proxy`, `httpMethod=POST` and the exact URI below. Check the Syndicate invoke permission against this API and qualified alias, then verify the effective permission at M8c.
5. Check `x-amazon-apigateway-gateway-responses` for origin `*` on both `DEFAULT_4XX` and `DEFAULT_5XX` under the isolated test contract. Require exactly `application/pdf` and `application/vnd.ms-excel` as binary media types.

| Registry template | Public and gateway template |
|---|---|
| `DELETE /locations/{locationId}/dishes/{dishId}` | `DELETE /locations/{id}/dishes/{dishId}` |
| `GET /locations/{locationId}/tables/all` | `GET /locations/{id}/tables/all` |

`arn:aws:apigateway:us-west-2:lambda:path/2015-03-31/functions/arn:aws:lambda:us-west-2:000000000000:function:api-handler:dev/invocations`

In `service/dnapp/lambdas/api-handler/` plan preflight handling before product dispatch and shared response headers at the Lambda boundary in `Function.cs` and `RouteDispatcher.cs`. Call `FunctionHandler` for the 51 concrete paths and verify the product handler was never invoked. Require HTTP 200, origin `*`, allowed `Authorization` and `Content-Type` and all supported methods for that path, including PATCH where assigned. Preserve unknown-route 404, domain errors and generic 500 bodies. Return origin on each success and error. Keep production credentials and private data out of logs.

For `GET /reports/download` let a test handler supply each [wire fixture](../build-plan/platform.md#on-demand-reports-and-downloads). Use `locationId=L` and a first saved row dated `2030-12-01` through `2030-12-07`. Preserve `Content-Disposition` with attachment filename `report_2030-12-01-2030-12-07.<extension>` and expose that header to the browser. CSV stays UTF-8 `text/csv` with `isBase64Encoded=false`. PDF and Excel use Base64 with `isBase64Encoded=true` and must decode to the original PDF and XLS bytes. Browser checks later send the requested MIME type first in `Accept` and inspect actual downloaded bytes. M7 retains file generation and report formulas.

## Tester policy

Parse `TEST_CIDRS` as a nonempty JSON array of strings. Use `ipaddress.ip_network` on every member. Reject invalid JSON, a scalar, an empty array, invalid networks, mixtures containing a bad member and either family's prefix zero. Validate the entire input before creating or replacing the output. Compare parsed network sets including prefix lengths. Expanded and compressed IPv6 spellings of the same /64 match. A /48 at the same base address differs.

Require `x-amazon-apigateway-policy` version `2012-10-17` and two statements covering the entire API from first deployment, including NONE and OPTIONS. Both use principal `*`, action `execute-api:Invoke` and resource `execute-api:/*`. Allow without conditions and deny with only `NotIpAddress` on `aws:SourceIp` containing the canonical tester networks. At M8c compare the effective policy with private tester inputs under the [deployed policy procedure](../build-plan/platform.md#check-the-deployed-api-before-seeding). Use synthetic documentation addresses only for offline fixtures.

## Function bindings

Under `service/dnapp/lambdas/` each directory below needs `lambda_config.json` plus its own `deployment_resources.json` for the role and policy. Include `linux-x64` in each project's `RuntimeIdentifiers` and refresh its adjacent `packages.lock.json` under a separate BUILD approval. Retain the package pins and check the locked Linux targets, assemblies, namespaces, serialization and runtime configuration against [service construction](../build-plan/platform.md#service-construction).

| Directory and project | Exact func_name | Invocation | Logging |
|---|---|---|---|
| api-handler/APIHandler.csproj | `APIHandler::APIHandler.Function::FunctionHandler` | REST proxy request and context to proxy response, empty event_sources | Numeric logs_expiration 30 |
| reports-handler/ReportsHandler.csproj | `ReportsHandler::ReportsHandler.Function::FunctionHandler` | SQSEvent and context to SQSBatchResponse | Default retention |
| report-sender/ReportSender.csproj | `ReportSender::ReportSender.Function::FunctionHandler` | Context-only async sender, empty event_sources | Default retention |

Compare each declaration with [the manifest example](../build-plan/platform.md#build-the-deployment-manifests). Use version `1.0`, resource type `lambda`, physical directory name, `lambdas/<name>`, `<name>-role` and empty dependencies. Use `net10.0`, `dotnet10`, memory 128 MB, timeout 100 seconds, ephemeral storage 512 MB, `publish_version=true` and `alias=${lambdas_alias_name}` resolving to `dev`.

Check exact case and values in [runtime variables](../build-plan/platform.md#runtime-variables). The API requires all 27 entries below. Use literal table and index names. Reconcile all 13 tables and 14 GSIs in `service/deployment_resources.json` with [the schema](../build-plan/platform.md#dynamodb-schema) including per-table index identity, ordered keys, types, capacities and projections. Count `UserIdIndex` separately on Notifications and ReportsHistory. Keep literal repository lookups for order, group, session and history indexes.

| API variable | Expected value | API variable | Expected value |
|---|---|---|---|
| REGION | `${region}` | reports_queue_name | `${reports_queue_name}` |
| COGNITO_USER_POOL_ID | `${pool_id}` | COGNITO_USER_POOL_CLIENT_ID | `${client_id}` |
| imagesBucketName | `${imagesBucketName}` | profileImagesBucketName | `${profileImagesBucketName}` |
| locationsTable | Locations | dishesTable | Dishes |
| tablesTable | Tables | WaiterListTableName | Waiters |
| reservationsTable | Reservations | ordersTable | Orders |
| groupReservationsTable | GroupReservations | guestSessionTable | GuestSessions |
| FEEDBACK_TABLE_NAME | Feedback | profileImagesTable | ProfileImages |
| reportsTable | Reports | reportsHistoryTable | ReportsHistory |
| notificationsTable | Notifications | notificationsUserIdIndex | UserIdIndex |
| reservationsTableGlobalIndex | GSI_ByTableId | reservationsWaiterIdGlobalIndex | GSI_WaiterId |
| reservationsCustomerIdGlobalIndex | GSI_UserId | OrderIndexReservationId | GSI_ReservationId |
| waitersGlobalIndex | locationId-index | tableLocationIdIndex | locationId-tableNumber-index |
| feedbackGlobalIndex | locationId-createdAt-index | | |

Worker bindings are `ReportsTableName=Reports` and `AwsRegion=${region}`. Sender bindings are `ReportTableName=Reports`, `LocationTableName=Locations`, `Region=${region}`, `CognitoUserPoolId=${pool_id}` and `EmailFrom=${email_from}`.

Each `iam_role` trusts `principal_service=lambda` and references its own uniquely named `iam_policy` in `custom_policies`. Compare `policy_content` actions and resources with [IAM requirements](../build-plan/platform.md#identity-iam-and-browser-access) using `${account_id}` and `${region}` in applicable ARNs. Scope logging to each function and `dynamodb:DescribeTable` to its mapped tables.

- `api-handler-role` needs pool operations, table and index access, batch reads, transactional order and group writes, catalog and profile object access, and queue lookup and send.
- `reports-handler-role` needs source queue receive, delete and attributes plus Reports reads and writes. The only `sqs_trigger` targets `${reports_queue_name}`, batch size 10, window 0 and `["ReportBatchItemFailures"]`. Partial failures return SQS message IDs.
- `report-sender-role` needs Reports and Locations scans and reads, Cognito group listing and regional `ses:SendRawEmail` for the controlled identity. Scheduler invokes the unqualified sender ARN through its own Terraform-managed role.

## Documentation and ownership

Plan `service/swagger-ui/index.html` and `error.html` with `swagger-ui.css`, `swagger-ui-bundle.js` and `swagger-ui-standalone-preset.js` from `swagger-ui-dist@4.5.0`. Load `./openapi.json` into `#swagger-ui` with `SwaggerUIBundle.presets.apis`, `SwaggerUIStandalonePreset` and `StandaloneLayout`. At M8e the publisher copies the public definition with the actual stage URL into the publication directory. Keep the environment-specific gateway definition out of the public website.

Follow [resource ownership](../build-plan/platform.md#resource-ownership). Syndicate owns the backend, aliases, permissions, tables and worker mapping. M2d Terraform supplies the pool and client IDs, four bucket names, CloudFront distribution domain and ID, fixed queue and DLQ, redrive, and Scheduler. Keep the browser origin private with distribution-scoped OAC access. Terraform owns the Swagger bucket. The publisher owns its objects. The schedule starts disabled. Account bootstrap owns state, Syndicate bootstrap owns its deployment bucket and the operator supplies regional SES approval.

## Later verification

After independent plan review, propose TEST, TEST-REVIEW, BUILD and REVIEW separately. From the repository root in Git Bash, the later local verification commands are as follows.

```bash
cd service
AWS_REGION=us-west-2 TF_VAR_account_id=000000000000 POOL_ID=us-west-2_example \
TEST_CIDRS='["192.0.2.10/32"]' python3.11 scripts/render-gateway.py
jq -e '.info.title == "restaurant-backend-api" and (.paths | length) == 51' restaurant_oas_v3.json
dotnet restore Restaurant.slnx --locked-mode
dotnet build Restaurant.slnx --no-restore --no-incremental
dotnet test tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build
```

Require zero exit codes, jq true, exact case coverage, locked restore, a clean build and full xUnit results with warnings and totals recorded. Keep the ignored renderer output separate from tracked inputs. Record observations by ID. Leave skipped, unavailable and timed-out cases pending.

**Later evidence.** M8c verifies the effective API policy, handler aliases, bindings and enabled mapping. M8e checks the published definition and PATCH preflight. M9a requires catalog 200 and anonymous reports 401 inside the network, plus catalog 403 outside. M9f and M9g check real processing, redrive and file signatures. M9h verifies Friday delivery independently through Scheduler, Lambda, SES and the controlled inbox. Local configuration proves none of these remote results. Keep [D1, D8 and D9](../build-plan/README.md#decisions-and-missing-inputs) open for release access, actual deployment inputs and mail. No contract deviation or live input is required for this plan.
