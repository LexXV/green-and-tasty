# M2d shared resources and outputs

[M1c.2 r1](../build-progress.md#m1c2-r1) verified the empty Terraform root and provider lock. [M2c.REVIEW r2](../build-progress.md#m2creview-r2) passed all 773 local tests, including the 209 gateway and function cases. [M2d.PLAN r1](../build-progress.md#approved-m2dplan-r1) defines [40 cases](../acceptance-ledger.md#m2d--shared-resources-and-outputs) for [M2d](../build-plan/README.md#m2-dispatch-data-and-deployment-declarations). This step changes documentation only.

## What the local checks prove

The [platform ownership table](../build-plan/platform.md#resource-ownership) assigns each resource to one lifecycle owner. Check the proposed configuration against that table and the [M2c consumers](M2c.md#function-bindings). M2d owns no new HTTP operation, request body, application record or handler. A local case reads declarations or evaluates a mock plan. It never authenticates a user, writes an object or database row, invokes a function, queues a message or sends mail. HTTP outcomes below describe configured routing and the observations due after publication.

Use the permanent prefix `CLOUD-TF-` and the [coverage rules](../build-plan/acceptance.md#coverage-and-completion). A later TEST proposal targets `foundation/tests/test_bindings.py` for source and manifest checks and `foundation/tests/shared.tftest.hcl` for Terraform assertions.

| Case suffixes | Count | Local evidence |
|---|---:|---|
| FORMAT, INIT, VALIDATE, BACKEND, PROVIDER | 5 | Run the three scaffold checks. Inspect the partial backend, provider guard, inputs and lock. |
| POOL, CLIENT | 2 | Evaluate the user pool and its client together. |
| BUCKETS, CATALOG-DISHES, CATALOG-LOCATIONS, PROFILE, SWAGGER, FRONTEND | 6 | Check all four bucket names and encryption, then each access boundary. |
| OAC, CDN, ROOT, FALLBACK-403, FALLBACK-404 | 5 | Check the signed origin, distribution settings and each routing outcome. |
| QUEUE, DLQ, REDRIVE, MAPPING | 4 | Compare both queues, the redrive policy and the worker's source. |
| SCHEDULE, SCHEDULE-OFF, SCHEDULE-ON, TARGET, INVOKE | 5 | Check timing, both input states, the target and the attached invocation grant. |
| OUT-POOL, OUT-CLIENT, OUT-CATALOG, OUT-PROFILE, OUT-SWAGGER, OUT-FRONTEND, OUT-CDN-DOMAIN, OUT-CDN-ID | 8 | Match each output to its resource attribute and downstream use. |
| OWNERSHIP, GATEWAY, API, WORKER, SENDER | 5 | Compare the owners, private inputs, aliases, environment keys and scoped permissions with the existing service declarations. |

Use a fresh set of synthetic inputs per case. Use account alias `synthetic`, ID `000000000000`, region `us-west-2`, pool `us-west-2_example`, source `192.0.2.10/32` and sender `sender@example.invalid`. Give the mock client, distribution ID, distribution host and each bucket distinct values so a swapped binding fails. Use a mocked AWS provider and `command = plan` with deterministic computed values. Start the default and enabled schedule checks independently. Use Friday 08:00 UTC where a time is needed. No profile, credentials, remote state or live fixture reset is required.

Before BUILD, run the source checks first. The scaffold declares zero of the eight required outputs and lacks the provider account restriction. Expect explicit inventory and account-guard assertion failures. A missing executable, provider, broken test fixture or unavailable dependency leaves its observation pending. The existing scaffold can pass validation with zero resources. Require independent TEST-REVIEW before implementation.

## Foundation files for BUILD

All paths here are relative to `foundation/`. Preserve `backend.tf` with partial S3 configuration, `encrypt = true` and `use_lockfile = true`. The account bootstrap operator provides the private versioned encrypted state bucket with all public access blocked and grants access to the named state and lock objects. Retain the AWS 5.100.0 checksums in `.terraform.lock.hcl`.

| Path | Proposed declaration |
|---|---|
| Edit `providers.tf` | Keep Terraform `>= 1.10.0, < 2.0.0`, `hashicorp/aws` at `~> 5.0` and `region = var.aws_region`. Add `allowed_account_ids = [var.account_id]`. |
| Edit `variables.tf` | Keep required strings `aws_region` and `account_id`. Add Boolean `weekly_reports_enabled` with default `false`. |
| Add `identity.tf` | Define the user pool and secretless app client. |
| Add `storage.tf` | Define four AES256 buckets, public access controls, catalog and Swagger policies and the Swagger website. |
| Add `hosting.tf` | Define CloudFront, the origin access control and the distribution-scoped frontend policy. |
| Add `queues.tf` | Define the source queue, dead-letter queue and redrive policy. |
| Add `scheduler.tf` | Define the Friday schedule, its role, policy and attachment. |
| Add `outputs.tf` | Expose exactly the eight values in the handoff table. |

### Identity

Follow [identity and browser access](../build-plan/platform.md#identity-iam-and-browser-access). Name the pool `restaurant-backend-user-pool`. Permit self-registration with email as username and the API's `email`, `given_name` and `family_name` attributes. Require at least eight characters with uppercase, lowercase, a number and a symbol. Temporary passwords last seven days. Prefer verified email for recovery, then verified phone. Disable deletion protection for this disposable environment.

Bind `restaurant-backend-api-client` to that pool without a client secret. Enable `ALLOW_USER_PASSWORD_AUTH`, token revocation, 30-day refresh tokens and a three-minute authentication session. The API uses `USER_PASSWORD_AUTH`. The application and fixture loader own groups, memberships and account records. Keep account ID tokens and guest session bearers separate under the [HTTP contract](../build-plan/api-contract.md#reading-the-tables).

### Storage and routing

Use the [hosting rules](../build-plan/platform.md#hosting-and-assets). Substitute the account ID in the four names below. A name collision requires a unique replacement supplied through the same output. Give each bucket AES256 server-side encryption.

| Bucket name | Access and consumer |
|---|---|
| `restaurant-backend-dev-images-<account>` | Allow public `s3:GetObject` only on `assets/img/dishes/*` and `assets/img/locations/*` without an IP condition. Check both prefixes and exclude sibling keys. Catalog URLs must match these prefixes. |
| `restaurant-backend-dev-profile-images-<account>` | Block all public access. The API uses `profile-img/user_{sub}`, stores the key in `ProfileImages` and supplies a one-hour presigned GET URL. |
| `restaurant-backend-dev-swagger-ui-<account>` | Terraform alone creates the public S3 website with object-read permission, `index.html` and `error.html`. The publisher uploads the UI and stage-bound public definition. |
| `restaurant-frontend-<account>` | Block all public access. The publisher uploads the web bundle. Only the CloudFront service principal gets origin object reads under the distribution's exact `AWS:SourceArn`. |

Use the private S3 regional REST endpoint and always sign requests through the SigV4 OAC. Redirect HTTP to HTTPS, compress responses, cache GET/HEAD, forward neither cookies nor query strings, and use the default certificate and `PriceClass_100`. Serve `index.html` at root. Map origin 403 and 404 independently to `/index.html` with viewer status 200. At M8e compare the shell bytes for `/` and `/join/example-invite`, verify anonymous direct origin access is denied and load a public catalog image. The browser resolves the actual [invitation](../build-plan/experience.md#1-routes-navigation-and-overlays).

### Queues and Friday delivery

Define the [standard source queue](../build-plan/platform.md#reservation-completion-and-sqs) `restaurant-reports-queue` with SQS-managed encryption, maximum 1,024 bytes, zero delay and receive wait, retention 345,600 seconds and visibility 600 seconds. Use an encrypted standard `restaurant-reports-queue-dlq` with retention 1,209,600 seconds. Decode the source redrive policy and check the DLQ ARN and numeric `maxReceiveCount` of 3.

The API looks up the source URL by name. Syndicate resolves that same queue for the sole `reports-handler` mapping with batch size 10, zero batching window and `ReportBatchItemFailures`. Preserve the case-sensitive completion message and failed SQS message IDs. The worker's key is `Reports(waiterId, ReservationStart.Date)`. M7 checks mixed batches. M9f separately tracks the aggregate and the tagged disposable DLQ message within 2,400 seconds.

Use the [scheduled email contract](../build-plan/platform.md#scheduled-email). In group `default`, configure `weekly-reports-schedule` with `cron(0 8 ? * FRI *)`, UTC, flexible window `OFF`, three delivery retries and maximum event age 3,600 seconds. Omission or false gives `DISABLED` during setup and manual tests. Explicit true gives `ENABLED` in the mock. Derive `arn:aws:lambda:<region>:<account>:function:report-sender` without an alias. Both the target and the sole `lambda:InvokeFunction` grant in `event-bridge-policy` use this ARN. Attach it to `event-bridge-role`, trusted by `scheduler.amazonaws.com`. Verify Scheduler delivery, Lambda execution, SES and inbox receipt independently.

## Output and private input handoff

Use the [eight required outputs](../build-plan/platform.md#build-the-deployment-manifests) and [private alias bindings](../build-plan/platform.md#2-bind-and-deploy-the-backend). Compare the exact output set and each value's source. Reject omitted, extra, duplicated, mis-cased or swapped bindings. Verify the Swagger bucket has one provisioning owner across both tools.

| Terraform output | Source | Private binding and consumer |
|---|---|---|
| `pool_id` | User pool ID | `POOL_ID` feeds the gateway pool ARN and alias `pool_id` for API `COGNITO_USER_POOL_ID` and sender `CognitoUserPoolId`. |
| `client_id` | App client ID | `CLIENT_ID` feeds alias `client_id` for API `COGNITO_USER_POOL_CLIENT_ID`. |
| `catalog_bucket` | Catalog bucket name | `CATALOG_BUCKET` feeds `imagesBucketName` in the API environment and catalog policy resources. |
| `profile_bucket` | Profile bucket name | `PROFILE_BUCKET` feeds `profileImagesBucketName` in the API environment and private object policy resources. |
| `swagger_bucket` | Swagger bucket name | `SWAGGER_BUCKET` is the publisher's destination for the UI and public `openapi.json`. |
| `frontend_bucket` | Browser bucket name | `WEB_BUCKET` is the publisher's browser destination. |
| `cloudfront_distribution_domain_name` | Distribution domain name | `CDN_HOST` identifies the browser origin and shell checks. |
| `cloudfront_distribution_id` | Distribution ID | `CDN_ID` identifies the distribution for deployment checks and cache invalidation. |

The operator supplies private profile, independently approved account, region, state bucket/key, artifact bucket, tester networks and verified sender. Bind `TF_VAR_account_id` and `AWS_REGION` to the same account and region as the provider and Syndicate aliases `account_id` and `region`. Syndicate bootstrap owns `deploy_target_bucket`. Bind `user_pool_name` and `reports_queue_name` to the fixed pool and source names. The operator owns regional SES approval and controlled recipient access. Bind `email_from` to the verified sender. Keep all real values outside Git.

Syndicate owns `restaurant-backend-api`, authorizer, integrations, invoke permission and `develop` stage. Its verified stage URL becomes `BACKEND_URL` for the browser and public Swagger definition. Compare `service/scripts/render-gateway.py` and [M2c gateway evidence](M2c.md#gateway-and-proxy) with `POOL_ID`, region, account and private `TEST_CIDRS`. Preserve the whole-API tester restriction from first deployment, 41 Cognito and 28 NONE operations, 51 unauthenticated OPTIONS integrations and `api-handler:dev` proxy target. Preserve origin `*` on isolated proxy and gateway errors, Authorization, Content-Type, path methods including PATCH and exposed Content-Disposition. M8 checks allowed and denied networks, real preflight and effective invoke permission.

Compare each `lambda_config.json` and `deployment_resources.json` under `service/dnapp/lambdas/` against the [runtime variables](../build-plan/platform.md#runtime-variables). Syndicate owns packages, versions, `dev` aliases, Lambda-trusted roles, separate execution policies and logs. Preserve each function's log permissions and table descriptions for mapped tables.

| Function and exact handler | Environment and permission boundary |
|---|---|
| `api-handler` · `APIHandler::APIHandler.Function::FunctionHandler` | `REGION`, `reports_queue_name`, the four identity/image bindings above, 13 table and eight index bindings. Check pool, scoped image access, table/index actions including batch and transaction operations, queue lookup/send and 30-day logs. |
| `reports-handler` · `ReportsHandler::ReportsHandler.Function::FunctionHandler` | `AwsRegion`, `ReportsTableName=Reports`. Check source receive/delete/attributes and aggregate reads/writes. |
| `report-sender` · `ReportSender::ReportSender.Function::FunctionHandler` | `Region`, `CognitoUserPoolId`, `EmailFrom`, `ReportTableName=Reports`, `LocationTableName=Locations`. Check reads/scans, group listing and `ses:SendRawEmail` for the verified identity. |

Syndicate alone declares the 13 tables and 14 GSIs in `service/deployment_resources.json`. Compare ordered keys and types per table and index with the [schema](../build-plan/platform.md#dynamodb-schema). Only `tableNumber` is numeric. Count `UserIdIndex` separately on Notifications and ReportsHistory. Keep the existing capacity and projection checks with M2b.

## Later verification and deployment

Request PLAN-REVIEW, TEST, TEST-REVIEW, BUILD and REVIEW separately. The later local checks run in Git Bash from the repository root.

```bash
python3.11 -B -m unittest discover -s foundation/tests -p 'test_bindings.py'
(
  TF_DATA_DIR="$(mktemp -d)"
  export TF_DATA_DIR
  terraform -chdir=foundation fmt -check -recursive
  terraform -chdir=foundation init -backend=false -input=false -lockfile=readonly
  terraform -chdir=foundation validate
  terraform -chdir=foundation test -filter=tests/shared.tftest.hcl
)
```

Record each exit, warning, assertion result and case ID. Expect empty format output, successful backend-free initialization with unchanged lock, valid configuration and passing binding and mock checks after BUILD. Initialization can install the locked provider in the fresh temporary directory. The checks require no saved remote plan or AWS changes.

[D8 and D9](../build-plan/README.md#decisions-and-missing-inputs) remain open for the account, region, profile, names, state, tester networks, public content permissions, regional identities, controlled inbox and Friday window. M8a requires M7e, separate identity and input checks, state bootstrap, a private [saved plan and digest](../build-plan/platform.md#1-bootstrap-state-and-apply-the-shared-foundation) and independent review. M8b applies only the separately approved matching plan to the checked target. Changed inputs or plan require fresh review. M8c–e separately verify bindings, deploy the backend, seed and publish. Keep live access, queue delivery, redrive, M9g manual mail and M9h Friday inbox evidence pending. Enabling recurring delivery requires a separate reviewed change and approval after the Friday dataset and controlled inbox are ready.
