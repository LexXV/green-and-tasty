# AWS platform and data specification

A browser loads the restaurant app from CloudFront and calls the API Gateway REST stage `/develop`. One Lambda handles HTTP requests. Completing a reservation sends an SQS message to a second Lambda, which updates daily waiter totals. A third Lambda reads those totals and emails weekly reports.

## Start in an empty repository

Give the new Codex session the six build guides as files or pasted text. Keep them together under `docs/build-plan/` in the destination. The paths below name files to create there. Platform work uses the written specifications and synthetic fixtures. Figma supplies visual references for browser work. [Packet inventory](README.md#copy-the-packet-and-start)

| Input | What the platform agent takes from it |
|---|---|
| `scaffold.md` and `README.md` | Complete BOOT file contents, tool pins, build commands, milestone order and the progress record. |
| `api-contract.md` | Every method, path, authorizer assignment, request and response. Use the operation tables as independent test expectations. |
| `platform.md` | Resource owners, physical names, storage types, worker messages, reporting rules and deployment commands. |
| `acceptance.md` and `experience.md` | Fixture values, expected bills and report totals, browser routes, token use and direct invitation entry. |

Use the synthetic fixtures to check HTTP responses, stored records and report delivery. Terraform alone owns the Swagger bucket. The worker handler uses the compiled `ReportsHandler` name. Each function gets its own execution policy. The test API admits only the approved tester networks from its first deployment. [Public release decisions](api-contract.md#release-decisions)

Paste this prompt in the destination repository. The first reply should contain a proposal you can accept or revise.

```text
Read the supplied roadmap, scaffold and platform guides. Use the scaffold's BOOT definitions.
In this empty repository, propose BOOT r1 in chat. Include saving any pasted specifications.
Show the paths, representative diff hunks, exact commands, side effects and expected checks. Stop for my approval.
After BOOT, use the named custom agents. Relay each agent's own proposal to me before it executes its step.
Apply this rule to tests, implementation, independent review, cloud reads and writes, retries and handoffs.
On resumption, read docs/build-progress.md. Propose only the first outstanding step and wait.
```

### Who proposes and who approves

At BOOT, configure `AGENTS.md`, the three project agents under `.codex/agents/`, and the project skills under `.agents/skills/`. Use the scaffold's verbatim TOML and `SKILL.md` definitions. Start a fresh session at the trusted repository root and check discovery. [BOOT files](scaffold.md#boot-files) · [Codex custom agents](https://learn.chatgpt.com/docs/agent-configuration/subagents) · [Codex skills](https://learn.chatgpt.com/docs/build-skills)

| Role | One proposed step |
|---|---|
| Main session | Ask one named agent for a **proposal only**. Relay it unchanged for a decision. The developer alone approves execution. |
| `restaurant_tests` | Use the project-authored `propose-diff` skill. Specify test paths, fixture inputs, expected failures and the command that demonstrates them. |
| `restaurant_builder` | Use `propose-diff` for one implementation or operator action. Include before/after hunks, generated files and expected changes to AWS resources or records. |
| `restaurant_reviewer` | Use `propose-diff` for an independent check. Use `scaffold-proof` at M1. Name the expected empty source diff, commands, generated output and acceptance criteria. Return findings to the coordinator. |

After M1d, complete SERVICE-BOOT. Use the planner and reviewer for each platform plan. For example, the tester can propose this step after M2b plan review. [Per-slice sequence](README.md#agent-steps-after-the-scaffold)

```text
M2b.TEST r1 | restaurant_tests | prerequisite: M2b.PLAN-REVIEW passed
Add service/tests/Restaurant.Tests/Platform/TableManifestTests.cs.
Assert that Orders uses (orderId S, customerId S) and Tables indexes (locationId S, tableNumber N).
Run from service/: dotnet test tests/Restaurant.Tests/Restaurant.Tests.csproj --filter FullyQualifiedName~TableManifestTests
Expect red because the table manifest is absent. Generated outputs: test bin/ and obj/. AWS effects: none.
Coordinator edits docs/build-progress.md to record this proposal, the decision and the observed result.
Await APPROVE M2b.TEST r1.
```

The reviewer proposes TEST-REVIEW before the builder proposes the manifest changes. Each review, fix and retry requires its own approval. Use `restaurant-platform-proof` with `propose-diff` from M2 through M9. Compare each binding with its producer and consumer. Record the actual diff, cloud effects, evidence and next action. Keep sensitive values in private files. [Complete project skill](scaffold.md#6-configure-feature-planning-and-platform-review) · [Progress and recovery](README.md#progress-file-and-recovery)

### Platform build order

Each row is a deliverable. Use separate agent steps for tests, implementation and review within the row. Propose each deployment or verification action before executing its commands. For a cloud action, include the account label, region, resource names, expected AWS changes and private evidence path.

| Roadmap slice and prerequisite | Destination diff or cloud action | Evidence to accept |
|---|---|---|
| BOOT → M1a–d | Create the agent files, locked `web/` and `service/` workspaces and backend-free `foundation/` module. | Run the scaffold checks. Three .NET entry points work locally. Terraform passes local validation with zero deployed resources. [Scaffold checks](scaffold.md#5-prove-the-scaffold-locally) |
| M2a–b after M1d | Build the registry and `service/openapi.json`. Add the entity mappings and the table manifest. | Compare the exact 69 operations, 13 key schemas and 14 GSIs. Round-trip a report date and an order without bonus fields. |
| M2c–d after M2b | Add the gateway renderer, Lambda and IAM manifests, worker mapping and Swagger UI. Add Terraform resources and outputs in `foundation/`. | Render with synthetic bindings. Check the 41/28 authorization split, 51 preflights, handler strings, queue and Scheduler targets. Run `terraform validate` locally. |
| M3–M6 after M2 | Build account and catalog operations and the M3f fixture loader. Add booking, personal orders, guest sessions, consolidation, waiter actions and completion in roadmap order. | A customer books at a staffed location. Owner and guests produce one conditional group submission. A separate completed visit with both ratings emits the specified SQS body. [Feature assignments](README.md#delivery-sequence) |
| M7a–e after completion | Implement the queue worker, report generation, downloads and weekly sender. Run local integration with an injected UTC clock and recording clients. | Check the failed message ID in a mixed batch, both report periods, all three formats and the two email attachments. [Report cases](acceptance.md#daily-aggregate) |
| M8a–e after M7e | Bootstrap state, review the saved plan, apply it, deploy the backend, check the stage, seed fixtures and publish the browser. | Compare actual resources with their owners. Read the seeded records. Open the root and a direct invitation through CloudFront. |
| M9 after M8 | Run the seeded journeys, queue and DLQ checks, report downloads, controlled mail test and Friday observation. | Record observed API responses, stored rows, readable files and inbox evidence. Keep unavailable checks pending with the missing input and next action. [Deployed cases](README.md#m9-deployed-acceptance-and-handoff) |

## Resource ownership

Each row has one lifecycle owner. Use a single application region and keep function names identical across tools. Provision the shared foundation first, deploy the backend next, then publish the static content.

| Owner | Resource | Value consumed across the boundary |
|---|---|---|
| Account bootstrap | Private, versioned, encrypted S3 state bucket with all public access blocked | Terraform uses the bucket, region, state key and S3 lock file. Grant the deployment identity access to state and lock objects. |
| Terraform | Cognito pool `restaurant-backend-user-pool` and secretless client `restaurant-backend-api-client` | Gateway needs the pool. Lambda configuration needs the pool ID and client ID. |
| Terraform | Four application buckets for catalog images, profile images, Swagger UI and the browser bundle | API uses the two image bucket names. The publishing step writes objects to the two hosting buckets. |
| Terraform | CloudFront distribution, S3 origin access control (OAC) and distribution-scoped bucket policy | Expose `cloudfront_distribution_domain_name` and `cloudfront_distribution_id` to the publisher. |
| Terraform | Standard queue `restaurant-reports-queue` and DLQ `restaurant-reports-queue-dlq`, including redrive | API resolves the queue URL by name. Syndicate attaches the worker to the queue ARN. |
| Terraform | `weekly-reports-schedule`, `event-bridge-role`, `event-bridge-policy` and their attachment | Derive the unqualified sender ARN from region, account ID and `report-sender`. The target can be named before the function exists. |
| Syndicate bootstrap | Private S3 deployment target bucket | Configure `deploy_target_bucket`. The CLI stores bundles and deployment outputs here. |
| Syndicate | Three Lambda packages, versions, `dev` aliases, execution roles, scoped execution policies and log settings | Each role trusts Lambda. The physical function names and handler strings appear below. |
| Syndicate | REST API `restaurant-backend-api`, Cognito authorizer, Lambda proxy integrations, invoke permissions, `develop` deployment and CORS | The web build consumes the resulting stage URL as `BACKEND_URL`. |
| Syndicate | Thirteen DynamoDB tables and their global secondary indexes (GSIs) | The API uses all thirteen. The worker writes `Reports`. The sender reads `Reports` and `Locations`. |
| Syndicate | SQS event source mapping | The mapping connects the Terraform queue to `reports-handler` and enables partial batch responses. |
| Account operator | Regional SES identity and recipient approval | The sender needs verified outbound mail and controlled recipients in the pool's `Admin` group. |
| Application and fixture loader | Cognito groups and memberships, catalog and fixture records, profile metadata and report rows | The loader creates the initial fixtures and Admin membership. Registration and staff operations maintain their application relationships. |
| Publisher | Browser and Swagger objects | Upload the two builds to their Terraform-owned buckets. |

## Runtime and ingress

| Physical function | .NET handler | Invocation and result |
|---|---|---|
| `api-handler` | `APIHandler::APIHandler.Function::FunctionHandler` | API Gateway proxy request and Lambda context → proxy response. Match HTTP method and path template. Return 404 for an unknown route. |
| `reports-handler` | `ReportsHandler::ReportsHandler.Function::FunctionHandler` | `SQSEvent` and context → `SQSBatchResponse`. Identify failed records by their SQS message IDs. |
| `report-sender` | `ReportSender::ReportSender.Function::FunctionHandler` | Scheduler invokes a context-only async handler. It takes its dates from the UTC clock. |

Build three `net10.0` libraries. Select `dotnet10`, 128 MB memory, a 100-second timeout and 512 MB ephemeral storage for each Lambda. Publish a version and assign `dev` to it. Set API log retention to 30 days. Use default log retention for the other functions. Point Scheduler at the unqualified sender ARN.

### Service construction

1. Create `service/Restaurant.slnx`. Under `service/dnapp/lambdas/`, create `api-handler/APIHandler.csproj`, `reports-handler/ReportsHandler.csproj` and `report-sender/ReportSender.csproj`. Match each assembly name, namespace and entry point to the table above. Set `Nullable=enable` and `GenerateRuntimeConfigurationFiles=true` in all three projects.
2. Add these libraries to the solution. Add `service/tests/Restaurant.Tests/Restaurant.Tests.csproj` with xUnit, Moq and project references to the three libraries. Supply an injectable UTC clock and AWS client interfaces for handler-level tests.
3. Give each library a public `Function` class and the assembly-level `DefaultLambdaJsonSerializer` from `Amazon.Lambda.Serialization.SystemTextJson`. Use `Amazon.Lambda.Core` throughout. Use `Amazon.Lambda.APIGatewayEvents` in the API and `Amazon.Lambda.SQSEvents` in the worker.
4. Compose stateless handlers, domain services, repositories and AWS clients once per warm API execution environment using `Microsoft.Extensions.DependencyInjection`. Construct DynamoDB, Cognito, S3 and SQS clients for the configured region. Store user identity and request data within each invocation.
5. Index the route registry by uppercase HTTP method. Trim the trailing slash. Match the entire path and capture one nonempty segment for each named parameter. Match literal routes before overlapping parameterized routes. Pass captured values, query parameters and gateway claims to the handler. Map domain errors to the documented responses and unknown exceptions to HTTP 500.
6. Keep request and response DTOs separate from DynamoDB entities. Put business rules in services and AWS operations in repositories. Use explicit attribute names, enum converters and table-name overrides. Use paginated reads for scans and index queries. Register AWS SDK for .NET v4 clients and `DynamoDBContext`.
7. Use ImageSharp to read uploaded image formats, NPOI HSSF for binary `.xls`, QuestPDF for PDFs and MimeKit for SES raw email. Include the required Linux runtime assets in the deployment bundle. Pin package versions in the projects and commit the NuGet lock files.

Use these direct package versions to construct the service. Add each dependency to the project that uses it. At M2c, include `linux-x64` in `RuntimeIdentifiers` for the three Lambda projects. Refresh their package locks in the approved diff so the release publish also resolves against pinned dependencies. Use `dotnet restore --locked-mode` for repeat builds.

| Project or concern | NuGet packages and versions |
|---|---|
| Lambda entry points | `Amazon.Lambda.Core` 2.2.0, `Amazon.Lambda.Serialization.SystemTextJson` 2.2.0, `Amazon.Lambda.APIGatewayEvents` 2.4.0, `Amazon.Lambda.SQSEvents` 2.2.0 |
| API storage and accounts | `AWSSDK.Core` 4.0.101, `AWSSDK.CognitoIdentityProvider` 4.0.1.4, `AWSSDK.DynamoDBv2` 4.0.1.5, `AWSSDK.S3` 4.0.1.7, `AWSSDK.SQS` 4.0.0.12 |
| API composition and tokens | `Microsoft.Extensions.DependencyInjection` 10.0.12, `Microsoft.IdentityModel.JsonWebTokens` and `Microsoft.IdentityModel.Protocols.OpenIdConnect` 8.23.0 |
| API files | `NPOI` 2.7.4, `QuestPDF` 2025.1.1, `SixLabors.ImageSharp` 3.1.12, `System.Security.Cryptography.Xml` 8.0.4 |
| Report jobs | `AWSSDK.DynamoDBv2` 4.0.1.9 in both jobs. The sender uses `AWSSDK.CognitoIdentityProvider` 4.0.1.4, `AWSSDK.SimpleEmail` 4.0.0.11 and `MimeKit` 4.13.0. |
| Tests | `xunit` and `xunit.runner.visualstudio` 2.5.3, `Microsoft.NET.Test.Sdk` 17.8.0, `Moq` 4.20.72, `AutoFixture.Xunit2` 4.18.1 and `coverlet.collector` 6.0.0 |

### Runtime variables

Names in this table are case-sensitive. A table or index value is its physical name. Supply the selected region to all three functions.

| API variable | Value | API variable | Value |
|---|---|---|---|
| `REGION` | Application region | `reports_queue_name` | `restaurant-reports-queue` |
| `COGNITO_USER_POOL_ID` | Pool ID | `COGNITO_USER_POOL_CLIENT_ID` | App client ID |
| `imagesBucketName` | Catalog bucket | `profileImagesBucketName` | Private profile bucket |
| `locationsTable` | `Locations` | `dishesTable` | `Dishes` |
| `tablesTable` | `Tables` | `WaiterListTableName` | `Waiters` |
| `reservationsTable` | `Reservations` | `ordersTable` | `Orders` |
| `groupReservationsTable` | `GroupReservations` | `guestSessionTable` | `GuestSessions` |
| `FEEDBACK_TABLE_NAME` | `Feedback` | `profileImagesTable` | `ProfileImages` |
| `reportsTable` | `Reports` | `reportsHistoryTable` | `ReportsHistory` |
| `notificationsTable` | `Notifications` | `notificationsUserIdIndex` | `UserIdIndex` |
| `reservationsTableGlobalIndex` | `GSI_ByTableId` | `reservationsWaiterIdGlobalIndex` | `GSI_WaiterId` |
| `reservationsCustomerIdGlobalIndex` | `GSI_UserId` | `OrderIndexReservationId` | `GSI_ReservationId` |
| `waitersGlobalIndex` | `locationId-index` | `tableLocationIdIndex` | `locationId-tableNumber-index` |
| `feedbackGlobalIndex` | `locationId-createdAt-index` | | |

The order repository also uses literal `GSI_CustomerId` and `GSI_ReservationId`. History uses `UserIdIndex`. Group and session lookups use the literal GSI names in the schema.

| Function | Variables and values |
|---|---|
| Worker | `ReportsTableName` = `Reports`, `AwsRegion` = application region |
| Sender | `ReportTableName` = `Reports`, `LocationTableName` = `Locations`, `Region` = application region, `CognitoUserPoolId` = pool ID, `EmailFrom` = verified sender address |

### Identity, IAM and browser access

- Cognito permits self-registration. The API signs up with email as username and sets `email`, `given_name` and `family_name`. It calls `AdminConfirmSignUp` and assigns `Customer`. Waiter assignment writes a `Waiters` record keyed by Cognito `sub` and adds `Waiter` membership. Bootstrap `Admin` membership separately.
- Require at least eight password characters, uppercase, lowercase, a number and a symbol. Temporary passwords last seven days. Recovery prefers verified email, then verified phone. Disable pool deletion protection for the disposable environment.
- The app client enables `ALLOW_USER_PASSWORD_AUTH`, token revocation, a 30-day refresh-token lifetime and a three-minute authentication session. The API uses `USER_PASSWORD_AUTH`. The browser presents the ID token on account routes. The gateway authorizer reads `method.request.header.Authorization`. Guest bearer tokens use application checks.
- Route all 69 operations through the API Lambda. For isolated acceptance, assign 41 operations to the Cognito authorizer and 28 to `NONE`. Restrict the entire test API to testers' public egress CIDRs from its first deployment. Angular calls the API directly from the tester's browser. Apply the method-level checks and release decisions in the HTTP contract. [Method-level access decisions](api-contract.md#release-decisions)
- Create `api-handler-role`, `reports-handler-role` and `report-sender-role` with Lambda trust. Give the API its pool operations, table and index access, batch reads, transactional order/group writes, image access and queue lookup/send. Give the worker queue receive/delete/attribute access and aggregate reads/writes. Give the sender table scans/reads, Cognito group listing and `ses:SendRawEmail`. Grant each function log access and `dynamodb:DescribeTable` on the tables its SDK maps. Trust `scheduler.amazonaws.com` on the Scheduler role and grant `lambda:InvokeFunction` on its target ARN.
- Enable unauthenticated CORS preflight on each of the 51 paths. Allow the web origin, `Authorization`, `Content-Type` and each implemented method, including `PATCH`. Return the origin on gateway errors and Lambda responses. Expose `Content-Disposition` on downloads. Configure binary media for PDF and Excel. Make the Angular download client send its MIME type first in `Accept`. Test file signatures through the stage.

### Hosting and assets

Use AES256 server-side encryption on all four application buckets. Names must be globally unique. Keep the bucket prefix in each stored object URL consistent with its public access policy.

Use these bucket names for a single development environment. Replace `<account>` with the deployment account ID. If a name is unavailable, select another unique name and publish it through the same Terraform output.

| Terraform output | Bucket name |
|---|---|
| `catalog_bucket` | `restaurant-backend-dev-images-<account>` |
| `profile_bucket` | `restaurant-backend-dev-profile-images-<account>` |
| `swagger_bucket` | `restaurant-backend-dev-swagger-ui-<account>` |
| `frontend_bucket` | `restaurant-frontend-<account>` |

| Content | Storage and delivery |
|---|---|
| Browser | Private S3 regional REST origin. Block all public access. CloudFront signs requests with SigV4 OAC. Grant `s3:GetObject` to the CloudFront service principal only for this distribution's `AWS:SourceArn`. |
| Browser routing | Serve `index.html` at the root. Return `/index.html` with HTTP 200 for origin 403 and 404. Redirect HTTP to HTTPS, compress responses, cache GET/HEAD and forward neither cookies nor query strings. Use the default CloudFront certificate and `PriceClass_100`. |
| Catalog | Allow public `s3:GetObject` on `assets/img/dishes/*` and `assets/img/locations/*`. The policy has no IP condition. Store the resulting object URL in the catalog item. |
| Profiles | Block public access. Keep objects under `profile-img/`. Store the object key in `ProfileImages`. The API returns a presigned GET URL valid for one hour. |
| Swagger UI | Public S3 website with `index.html`, `error.html` and object-read permission. Upload the UI and its API definition with the deployed stage as its server. |

## DynamoDB schema

The first key is the partition key. A second key is the sort key. The same order applies inside each GSI's parentheses. Every key is a DynamoDB string (`S`) except `tableNumber`, which is a number (`N`). A dash means no GSI. The last column lists persisted attributes in addition to the primary key, including indexed attributes.

| Table | Primary key | GSI and keys | Other persisted fields |
|---|---|---|---|
| `Locations` | `id` | — | `address`, `description`, `totalCapacity`, `averageOccupancy`, `imageUrl`, `rating`, `specialtyDishIds` |
| `Dishes` | `id` | — | `name`, `description`, `dishType`, `price`, `weight`, `calories`, `proteins`, `fats`, `carbohydrates`, `vitamins`, `imageUrl`, `state`, `locationId` |
| `Tables` | `id` | `locationId-tableNumber-index` (`locationId`, `tableNumber`) | `locationId`, `capacity`, `tableNumber` |
| `Waiters` | `userId` | `locationId-index` (`locationId`) | `locationId`, `createdAt`, `reservations` |
| `Reservations` | `id` | `GSI_ByTableId` (`tableId`), `GSI_WaiterId` (`waiterId`), `GSI_UserId` (`customerId`) | `tableId`, `customerId`, `waiterId`, `createdByWaiter`, `startTime`, `endTime`, `guestCount`, `status` |
| `Orders` | `orderId`, `customerId` | `GSI_CustomerId` (`customerId`), `GSI_ReservationId` (`reservationId`) | `reservationId`, `reservationAddress`, `reservationTime`, `dishes`, `status`, `createdAt`, `groupBonusTier`, `discountPercent` |
| `GroupReservations` | `groupReservationId` | `reservationToken` (`reservationToken`), `reservationId` (`reservationId`) | `reservationId`, `reservationToken`, `status` |
| `GuestSessions` | `guestSessionId` | `groupReservationId` (`groupReservationId`), `guestSessionTokenHash` (`guestSessionTokenHash`) | `groupReservationId`, `guestName`, `dishes`, `guestSessionTokenHash`, `isOwnerSession`, `ownerUserId`, `isSubmitted`, `submittedAt` |
| `Feedback` | `reservationId`, `createdAt` | `locationId-createdAt-index` (`locationId`, `createdAt`) | `locationId`, `userId`, `comment`, `rating`, `type` |
| `ProfileImages` | `userId` | — | `imageKey` |
| `Notifications` | `id` | `UserIdIndex` (`userId`) | `userId`, `message`, `orderId`, `reservationId`, `isRead`, `createdAt` |
| `Reports` | `waiterId`, `date` | — | `locationId`, `averageServiceRating`, `minimumServiceRating`, `averageCuisineRating`, `minimumCuisineRating`, `totalRevenue`, `hoursWorked`, `ordersProcessed` |
| `ReportsHistory` | `id` | `UserIdIndex` (`userId`) | `userId`, `reportType`, `startDate`, `endDate`, `locationId`, `locationName`, `totalOrders` and the variant fields below |

**History variants.** Service (`reportType` 0) adds `waiterId`, `waiterName`, `waiterEmail`, `workingHours`, `avgServiceFeedback`, `minServiceFeedback`, `deltaAvgServiceFeedback` and `deltaTotalOrders`. Sales (1) adds `avgCuisineFeedback`, `minCuisineFeedback`, `revenue`, `deltaAvgCuisineFeedback` and `deltaRevenue`. Give each saved row its own GUID string. Dates in history are `yyyy-MM-dd` strings. Names and email are snapshots.

**Capacity.** Select `PAY_PER_REQUEST` for `GuestSessions` and its indexes. Use provisioned capacity for the other twelve tables. Start each provisioned table and index at one read and one write unit. Use projection type `ALL` on the indexes. Leave autoscaling and TTL disabled.

### Stored values and access patterns

- Store IDs as strings. Use the same .NET DynamoDB timestamp encoding in the API and both jobs. `Reports.date` is the reservation start date at midnight as a serialized `DateTime`. Preserve its timestamp format in scans and fixtures. History uses date-only strings. `Feedback.createdAt` retains the time.
- `averageOccupancy` and all nutrition and weight fields are strings. Prices, ratings, capacities, counts, hours and monetary totals are numeric. `specialtyDishIds` and `reservations` hold sequences of IDs. The public location menu reads only `specialtyDishIds`. An empty list produces `[]`. The guest session menu merges specialty IDs with matches on `Dishes.locationId`. Only the guest menu returns the full catalog when that union is empty. [Dish lookup rules](api-contract.md#dishes)
- Store dish type as 0 Appetizer, 1 MainCourse or 2 Dessert. Dish state is 0 OnStop, 1 Available or 2 OutOfStock. Feedback type is 0 Service or 1 CuisineExperience. Query feedback by reservation or by location and creation time.
- Reservation status is 0 Reserved, 1 Cancelled, 2 InProgress or 3 Completed. A walk-in may omit `customerId`. Query by table for overlaps and by customer or waiter for dashboards. A GSI read is eventually consistent.
- `Orders.dishes` and `GuestSessions.dishes` hold item maps with `dishId`, integer `quantity` and numeric `state` (0 `Pending`, 1 `Confirmed`, 2 `Canceled`). Order status is 0 Created, 1 Submitted, 2 Cancelled or 3 SubmittedByCustomer. Orders retain the reservation display address and time.
- Store `groupBonusTier` as the exact string `TenPercentDiscount` or `FreeDessert` when earned. An absent tier reads as null. An absent `discountPercent` reads as zero. Freeze 10 for the discount and zero otherwise. Allow `createdAt` to be absent on read.
- A group links a reservation ID and invitation token. Persist numeric status 0 Open, 1 Submitted or 2 Closed. Submit the consolidated order and the update to Submitted in one DynamoDB transaction conditioned on Open. A failed condition rolls back both writes.
- Guest sessions store the Base64 SHA-256 hash of 32 random token bytes. Return the Base64 token to the guest. Query by hash for identity and by group for participants. The owner session ID is `owner-<groupReservationId>`. Owner identity and submission time are optional. Owner dishes live in the order.
- `ProfileImages` holds a key, and Cognito holds account attributes. Notifications default to unread and may omit order or reservation references. Use the recipient index for notifications and the caller's index for saved reports.

## Report pipeline

### Reservation completion and SQS

The waiter submits `PATCH /reservations/{reservationId}/status` with Completed (3). Completion requires at least one feedback row. The handler saves the reservation, reloads it and its waiter assignment, and reads feedback by reservation. It resolves `reports_queue_name` to a queue URL and sends one JSON body. A failure after the status write can leave a completed reservation without an aggregate.

Use the following message as the contract. The producer uses default `System.Text.Json` serialization. The consumer uses case-sensitive deserialization. The lower camel case of HTTP and DynamoDB fields does not carry over to this message.

```json
{
  "ReservationId": "reservation-example",
  "CreatedAt": "2030-04-05T11:01:00Z",
  "ReservationStart": "2030-04-05T10:00:00Z",
  "ReservationEnd": "2030-04-05T11:00:00Z",
  "WaiterId": "waiter-example",
  "LocationId": "location-example",
  "ServiceRating": 4,
  "CuisineRating": 5,
  "Revenue": 0
}
```

`CreatedAt` is the UTC production time. Take the waiter ID and location from the waiter assignment and the times from the reservation. Take one rating per feedback type. A missing type becomes zero. The producer sets `Revenue` to zero even when the reservation has an order.

The standard queue uses SQS-managed encryption, 1,024-byte messages, zero delay, zero receive wait, four-day retention and 600-second visibility. The encrypted DLQ retains messages for 14 days. The redrive policy sets `maxReceiveCount` to 3. The Lambda mapping uses a batch size of 10, a zero-second batching window and `ReportBatchItemFailures`.

| Worker outcome | Aggregate and delivery behavior |
|---|---|
| Valid record | Require nonblank waiter and location, nondefault start and end, end after start, both ratings in 1–5 and revenue ≥ 0. Load by waiter and `ReservationStart.Date`. |
| First record for this key | Initialize count, sums and means to zero and both minima to the largest integer. Bind the location on first use. |
| Update | For each rating compute `(oldMean × oldCount + rating) / (oldCount + 1)`. Keep the smaller minimum. Add revenue and duration in hours. Increment `ordersProcessed` by one and save. |
| Invalid or inconsistent | Acknowledge malformed JSON, failed validation and aggregate identity mismatches (location, waiter or date). Log the permanent failure. These records bypass retries and the DLQ. A completion with one feedback type follows this path. |
| Transient failure | Return only the failed `messageId` values as `batchItemFailures[].itemIdentifier`. Successful siblings leave the queue. A failed read, failed write or unexpected exception can redeliver after visibility expires and eventually redrive. |

The worker processes each batch sequentially. It loads and saves each aggregate without reservation deduplication or a conditional version check. Redelivery can double count. Overlapping invocations can overwrite an update. `ReservationId` and `CreatedAt` do not participate in the aggregate key.

### On-demand reports and downloads

1. `GET /reports/generate` requires `locationId`, `startDate` and `endDate`. Both dates are inclusive. The API rejects a reversed range or an unknown location. `type` defaults to Service. It accepts Service/0 and Sales/1.
2. Query `ReportsHistory.UserIdIndex` by the caller's Cognito subject. Reuse matching type and location rows whose entire period falls inside the request. A narrower saved period can therefore satisfy a wider request.
3. On a cache miss, scan `Reports` for that location from the first day's start through the last day's end. For a period of `N = end − start + 1` dates, compare `[start − N, start − 1]`. An empty scan returns HTTP 200 with the plain text `Reports were not found`.
4. Group Service rows by waiter and location. Sum orders and hours, average the daily means without weighting, and take the lowest service rating. Look up waiter details in Cognito and the address in `Locations`. The manual Service deltas are current divided by previous times 100. The order-count calculation uses integer division first.
5. Group Sales rows by location. Sum revenue and orders, average the daily cuisine means and take the lowest cuisine rating. Revenue and cuisine deltas use `100 × (current − previous) / previous`. Both manual report types use zero for an absent or zero comparison denominator. Save the resulting history rows under the requesting user.
6. `GET /reports` groups the caller's history by start, end, user, location and type. `GET /reports/download` reads matching saved rows using the same containment rule. It requires the location. Missing or unparseable dates default independently to UTC today minus seven days and UTC today. For the baseline download contract, return 500 when no matching history row exists.

| Download format | MIME type | File and proxy representation |
|---|---|---|
| `csv`, missing or unknown | `text/csv` | UTF-8 text, `.csv`, `isBase64Encoded=false` |
| `pdf` | `application/pdf` | PDF bytes, `.pdf`, Base64 proxy body with `isBase64Encoded=true` |
| `excel` | `application/vnd.ms-excel` | Binary Excel workbook, `.xls`, Base64 proxy body with `isBase64Encoded=true` |

Format matching uses lowercase. Set `Content-Disposition` to attachment with filename `report_<first-row-start>-<first-row-end>.<extension>`. Generate the files from saved data at request time. [Download example](api-contract.md#report-download-example)

Use these column labels in order. In manual CSVs display two decimals for hours, revenue and ratings. Round deltas to at most three decimal places and append `%`. Give the workbook one sheet named `Report`. Set `QuestPDF.Settings.License` before generating the first PDF. Use `LicenseType.Community` if it applies to the deployment. Use an A4 PDF headed `Service Report` or `Sales Report` and the inclusive dates.

| File | Header row |
|---|---|
| Manual Service CSV | `Location,Waiter Name,Email,Total Orders,Working Hours,Average Feedback,Minimal Feedback,Delta Avg Feedback,Delta Orders` |
| Manual Sales CSV | `Location,Total Orders,Revenue,Average Cuisine Feedback,Minimal Cuisine Feedback,Delta Avg Cuisine Feedback,Delta Revenue` |
| Manual Service XLS | `Waiter ID,Name,Email,Working Hours,Total Orders,Avg Feedback,Min Feedback,Delta Avg,Delta Orders` |
| Manual Sales XLS | `Location Name,Total Orders,Revenue,Avg Cuisine Feedback,Min Cuisine Feedback,Delta Avg Cuisine Feedback,Delta Revenue` |
| Weekly Service CSV | `Location,Waiter,Email,TotalOrders,WorkingHours,AvgServiceFeedback,MinServiceFeedback,DeltaAvgServiceFeedback,DeltaTotalOrders` |
| Weekly Sales CSV | `Location,TotalOrders,Revenue,AvgCuisineFeedback,MinCuisineFeedback,DeltaAvgCuisineFeedback,DeltaRevenue` |

### Scheduled email

Scheduler uses the default group, `cron(0 8 ? * FRI *)`, UTC, and flexible window `OFF`. It invokes `report-sender` on Friday at 08:00 UTC. Its target delivery policy permits three retries with maximum event age 3,600 seconds. Inspect Lambda execution failures separately from Scheduler delivery retries.

For a fresh deployment, set the Terraform schedule state from a Boolean input `weekly_reports_enabled` with default `false`. Use `DISABLED` during setup and manual mail tests. Enable the schedule through a reviewed Terraform plan when the developer approves recurring delivery to the verified test inbox. The final scheduled acceptance case requires `ENABLED`.

The sender scans all locations' aggregates for `[today − 7, today]`, eight UTC calendar dates. Its previous period is `[today − 15, today − 8]`. Consecutive Friday runs share one date. It performs strongly consistent scans and groups the current rows by location for Sales and by waiter for Service. It reads location addresses and matches waiter subjects in the Cognito `Waiter` group.

The sender sums counts, hours and revenue, averages daily means, and takes the lowest daily minima. Scheduled deltas measure percentage change from the preceding period, rounded to two decimal places. An absent prior group yields zero. A prior group with zero revenue can cause decimal division by zero. A missing waiter record can also fail the send. The sender creates both CSVs in memory and does not write to `ReportsHistory`.

Read every page of the `Admin` group (60 users per request). Collect nonempty `email` attributes into the To field of one MIME message. Send it with `ses:SendRawEmail` from `EmailFrom`. Set the subject to `Weekly Green & Tasty Report` and the body to `Please find the attached report.`. Attach two UTF-8 CSV files, location first and waiter second. Both files can share the same period-based filename. Empty datasets produce empty `report.csv` attachments.

## Build the deployment manifests

Build these files at M2c. Use the `service/` workspace from M1 and the entities and table declarations from M2b. Syndicate scans its project root for metadata and `dnapp/` for .NET packages.

1. Create one `lambda_config.json` beside each Lambda project. Use the worker example below for the file structure. For the API and sender, substitute their names, handler strings, roles, paths and complete environment maps. Use empty `event_sources` for those two. Add numeric `logs_expiration: 30` to the API. Use the private aliases generated by the deployment commands for environment-specific values.
2. Read the M2b table manifest, `service/deployment_resources.json`. Its 13 table entries use physical names as keys. In each function directory, add a `deployment_resources.json` that declares the function's own IAM role and policy. Give each policy a unique name.
3. Check each table entry for `resource_type: dynamodb_table`, `hash_key_name` and `hash_key_type`. Composite keys also need `sort_key_name` and `sort_key_type`. Each entry in `global_indexes` requires `name`, `index_key_name` and `index_key_type`. The two composite indexes need `index_sort_key_name` and `index_sort_key_type`. Compare keys, capacities and types with the schema above.
4. Read the public OpenAPI 3.0 document from M2a at `service/openapi.json`. Compare its paths, schemas, parameters and responses with the HTTP contract. Use `{id}` for every location ID directly below `/locations`, including its dishes and tables subpaths. API Gateway permits one variable child per resource. Name the corresponding OpenAPI path parameter `id`. The handler can extract its own parameter name from the concrete URL.
5. Use an `apiKey` security scheme named `cognito_authorizer`, with `name: Authorization` and `in: header`. Set per-operation security to `[{"cognito_authorizer":[]}]` or `[]` according to the gateway access column. Document guest bearer requirements on the respective operations. Syndicate deploys one API from the generated OpenAPI document described below.
6. Use `swagger-ui-dist@4.5.0` for the API documentation. Place its CSS, browser bundle and standalone preset under `service/swagger-ui/` with `index.html` and `error.html`. Configure `SwaggerUIBundle.presets.apis`, `SwaggerUIStandalonePreset` and `StandaloneLayout`. Load `./openapi.json` into `#swagger-ui`. The publish step writes the stage URL into the served definition.

```json
{
  "version": "1.0",
  "resource_type": "lambda",
  "name": "reports-handler",
  "func_name": "ReportsHandler::ReportsHandler.Function::FunctionHandler",
  "iam_role_name": "reports-handler-role",
  "runtime": "dotnet10",
  "memory": 128,
  "timeout": 100,
  "ephemeral_storage": 512,
  "lambda_path": "lambdas/reports-handler",
  "publish_version": true,
  "alias": "${lambdas_alias_name}",
  "env_variables": {"ReportsTableName": "Reports", "AwsRegion": "${region}"},
  "dependencies": [],
  "event_sources": [{
    "resource_type": "sqs_trigger",
    "target_queue": "${reports_queue_name}",
    "batch_size": 10,
    "batch_window": 0,
    "function_response_types": ["ReportBatchItemFailures"]
  }]
}
```

Use literal table and index names in the environment maps. For the API, source the pool and client IDs from `${pool_id}` and `${client_id}`. Use `${imagesBucketName}`, `${profileImagesBucketName}`, `${reports_queue_name}` and `${region}` for its other environment-specific bindings. The sender consumes `${pool_id}`, `${region}` and `${email_from}`.

At M2d, add eight named Terraform outputs in `foundation/outputs.tf`. Return the pool and app client IDs as `pool_id` and `client_id`. Return the four bucket names from the hosting table. Return the distribution domain and ID from the ownership table. The worker binding resolves the queue by its fixed name. The Scheduler role and target share the unqualified sender ARN.

Declare each role as `resource_type: iam_role`, with `principal_service: lambda` and its policy name in `custom_policies`. Declare each policy as `resource_type: iam_policy` with an IAM policy document under `policy_content`. Use the `${account_id}` and `${region}` aliases in ARNs. Check the resource types and final bindings during M2.

### Generate the test gateway

Create `service/scripts/render-gateway.py` with the following behavior. Invoke it from `service/` before each build. Read `AWS_REGION`, `TF_VAR_account_id`, `POOL_ID` and `TEST_CIDRS` from the environment. At M2c, propose this local check from the destination root.

```bash
cd service
AWS_REGION=us-west-2 TF_VAR_account_id=000000000000 POOL_ID=us-west-2_example \
TEST_CIDRS='["192.0.2.10/32"]' python3.11 scripts/render-gateway.py
jq -e '.info.title == "restaurant-backend-api" and (.paths | length) == 51' restaurant_oas_v3.json
```

1. Load `openapi.json` and set `info.title` to `restaurant-backend-api`. Give the first server URL `https://api.invalid/{basePath}` with `variables.basePath.default = "develop"`. Syndicate uses this segment as the deployment stage.
2. Set `x-amazon-apigateway-authtype` to `cognito_user_pools` on the Cognito security scheme. Set `x-amazon-apigateway-authorizer` to `{"type":"cognito_user_pools","providerARNs":["<pool-arn>"]}`. Build that ARN as `arn:aws:cognito-idp:<region>:<account>:userpool/<pool-id>`.
3. Add a path-level `options` operation to every resource with empty security, HTTP 200 and the same proxy integration. The API handler answers OPTIONS before dispatch. For all operation integrations, set `x-amazon-apigateway-integration.type = "aws_proxy"` and `httpMethod = "POST"`. Use URI `arn:aws:apigateway:<region>:lambda:path/2015-03-31/functions/arn:aws:lambda:<region>:<account>:function:api-handler:dev/invocations`. Grant API Gateway invoke permission for this API on the `dev` alias.
4. Set the top-level `x-amazon-apigateway-binary-media-types` to the PDF and Excel MIME types in the download table. Set CORS headers on both `DEFAULT_4XX` and `DEFAULT_5XX` under `x-amazon-apigateway-gateway-responses`. For isolated acceptance, allow origin `*` on gateway and proxy responses and use bearer headers.
5. Read `TEST_CIDRS` as a JSON array of the testers' public IPv4 or IPv6 networks. Parse each with Python's `ipaddress.ip_network`. Reject an empty array, malformed networks and prefix length zero. Put the canonical CIDRs into the policy below. Write the resulting document to `restaurant_oas_v3.json` only after the checks pass. Exclude that environment-specific output from Git. Syndicate discovers it by filename.

```json
{
  "x-amazon-apigateway-policy": {
    "Version": "2012-10-17",
    "Statement": [
      {
        "Effect": "Allow",
        "Principal": "*",
        "Action": "execute-api:Invoke",
        "Resource": "execute-api:/*"
      },
      {
        "Effect": "Deny",
        "Principal": "*",
        "Action": "execute-api:Invoke",
        "Resource": "execute-api:/*",
        "Condition": {"NotIpAddress": {"aws:SourceIp": ["192.0.2.10/32"]}}
      }
    ]
  }
}
```

Use the example CIDR for local tests. At M2 compare all 69 declarations and their access settings. Apply the two [location parameter mappings](api-contract.md#contract-checks) to both OpenAPI documents. Check all 51 OPTIONS preflights separately. Include equivalent IPv6 spellings and a different prefix length in the policy comparison tests.

## Build the fixture loader at M3f

Add a .NET console project at `service/scripts/Fixtures/Fixtures.csproj` to `Restaurant.slnx`. Reference the application mappings and AWS clients. Track its package lock. Implement `plan`, `apply` and `verify` commands for the M8d base load and the M9 report scenarios. Test all three locally with recording clients before using AWS. [Fixture values and relationships](acceptance.md#seed-records-and-relationships)

| Private loader input | Meaning |
|---|---|
| `--inputs <file>` | JSON object containing `runId`, `accountId`, `region`, `poolId`, `catalogBucket` and `accounts`. Under `accounts`, key entries by C, X, W, V and A. Each entry supplies `email` and `passwordEnv` (the name of a private environment variable). |
| `--plan <file>` | The plan command saves the target, fixture keys, content hashes and proposed creates, reuses or conflicts. The apply command reads that exact file. |
| `--bindings <file>` | Base planning reads existing bindings when this file exists. Base apply records resolved Cognito subjects, object keys and fixture IDs here. Base verification and all scenario commands read these bindings. Preserve the private file across retries. |

1. Compare the caller's account and region with the input. Check that the pool and bucket belong to that target. Use deterministic fixture keys for the run. Preserve the logical aliases in test output.
2. Plan five accounts and the `Customer`, `Waiter` and `Admin` groups. Check each email against the sign-in rules. Use it for both the Cognito username and the `email` attribute. Supply synthetic `given_name` and `family_name` attributes. Set W's given name to `Staff` for the directory lookup. Create missing users with invitation messages suppressed. Set permanent test passwords. Bind C/X to Customer, W/V to Waiter and A to Admin. Read back each subject, name, membership and `CONFIRMED` status. [Account contract](api-contract.md#accounts-and-profiles)
3. Upload six synthetic PNGs under `assets/img/dishes/` and `assets/img/locations/`. Put both locations, four dishes, four tables and the W→L and V→M assignments. Store matching object URLs. Serialize dates and enums with the same mappers as the runtime. Use the acceptance values for capacities, dish prices, availability and sort keys.
4. On a repeated base load, reuse matching fixtures and preserve permanent passwords. Record each created subject in the private bindings before setting its password. On an approved retry, finish password setup for a recorded subject still in `FORCE_CHANGE_PASSWORD`. Check existing records and object contents before writing. Stop on an unknown subject or conflicting value. Preserve existing orders, reports and reservations.
5. Read the records by primary key and through the service's indexes. Poll index reads for up to 60 seconds. Compare the two location menus and the four table capacities with the fixtures. Use separate bookings for group ordering and reporting. Apply later scenario data in an approved step for that case.

For example, the private account entry for C has the shape `{"email":"customer@example.com","passwordEnv":"FIXTURE_C_PASSWORD"}`. Use controlled addresses in the deployed input. Keep the loader's base catalog independent of Figma or private media.

### Report scenarios

Keep the M8d base commands as the default. At M3f, also implement `--scenario single-visit|multi-day|friday` and `--as-of YYYY-MM-DD` for `plan`, `apply` and `verify`. Use the existing base bindings to resolve A, C, W, L and T1. F is the supplied UTC date. Keep a private scenario plan and evidence directory for each run.

| Scenario | Approved setup | Expected data before generation or delivery |
|---|---|---|
| `single-visit` | Prepare the [RF booking, order and waiter assignment](acceptance.md#feedback-and-completion) for F − 1. Leave feedback, aggregates and history empty. M9f exercises feedback and completion through the API once. | The worker supplies the sole aggregate. Expect W at L, one order, 1.5 hours, service 4, cuisine 5 and zero revenue. |
| `multi-day` | Seed the three [comparison rows](acceptance.md#weekly-email) for the manual sender's UTC date F. | Exactly W's rows at F − 8, F − 7 and F, with all fields from the fixture. A starts with empty history. |
| `friday` | Prepare an independent copy of those three rows for the scheduled Friday F. | Check both periods before enabling the schedule. Keep the dataset exclusive to this case through inbox verification. A starts and ends with empty history. |

Run one report scenario at a time in a disposable target. To reuse that target, request a separate approval for the fixture reset. The sender scans every location in both periods.

1. `plan` performs the empty-data check below. List the resolved account, region, dates, record keys, existing values and proposed writes. Save these with the scenario and base binding identities in the plan.
2. Request separate approval for `apply` against that exact plan. Recheck the target and baseline before writing. Record the applied keys and values privately.
3. `verify` only reads AWS. Accept `--checkpoint empty|ready|exported|after-rf2` to select the expected state. Read every page of `Reports` across **all** waiters and locations from F − 15 through F inclusive. Read all history for A. Use consistent base-table reads for these checks. Compare full keys, fields and counts. Record the results under the scenario and checkpoint.
4. Compare the observed state with the checkpoint named in the proposal.

   | Checkpoint | Expected aggregates and caller history |
   |---|---|
   | `empty` | Zero aggregates in both periods and zero history rows for A. |
   | `ready` | All and only the scenario rows above. A has empty history. For `single-visit`, run this check after the worker writes RF. For `friday`, repeat it after scheduled delivery. |
   | `exported` | The same aggregates and exactly two history rows for A, L and the requested period, one Service and one Sales. Check before and after manual mail. |
   | `after-rf2` | The [second aggregate](acceptance.md#daily-aggregate) and the same two `single-visit` history rows. |

5. If unexpected rows exist, stop and list their keys. An approved reset lists exact run-owned keys, current values, deletions or restorations, and expected results. Preserve other records. Recheck `empty` under separate approval before the next setup. After an interruption, reconcile the observed checkpoint before proposing any new write or send.

For example, propose these calls separately from `service/`. Set `REPORT_CASE`, `REPORT_DATE` and `SCENARIO_PLAN` to the selected name, UTC date and unique private plan path. Restore these bindings before each call.

```bash
report_args=(--scenario "$REPORT_CASE" --as-of "$REPORT_DATE" --inputs "$FIXTURE_INPUTS"
             --bindings "$RUN_DIR/fixtures.bindings.json")
dotnet run --no-build --project scripts/Fixtures/Fixtures.csproj -- plan "${report_args[@]}" --plan "$SCENARIO_PLAN"
```

Use the same arguments and plan path for the approved `apply` call. For each read-only check, replace `plan` with `verify` and `--plan "$SCENARIO_PLAN"` with the appropriate `--checkpoint` value. Test all three scenarios locally. Include an extra aggregate for another location and stale caller history. Each must fail preflight before any remote write.

## Fresh-account deployment

Start M8 after M7e passes. Each Bash block below is a separate proposed agent step. Steps that change AWS need an approved resource diff even when the Git diff is empty. A later verification, upload or invocation needs its own approval. The commands target one fresh test environment in the standard AWS partition.

Use Bash 4 or later at the destination root. The operator keeps private bindings in a trusted Bash file outside Git. Persist the selected profile, expected account, region, bucket names, state key, absolute workspace paths and private run directory there. Add generated identifiers and the bundle name after their steps. In a new shell, enable `set -euo pipefail`, source those bindings and enter the directory named for the block. Activate the saved Python environment for Syndicate commands. Keep passwords and tokens out of shell history and the progress file.

Install AWS CLI v2, Terraform ≥ 1.10, the .NET 10 SDK, Python 3.11 and Node 24.16.0 with npm. The checks also use `jq`, `curl`, `cmp` and `sha256sum`. Constrain the AWS provider to `~> 5.0` and commit its lockfile. Use provider 5.100.0 and Syndicate 1.21.3 for the first build. Supply credentials through an AWS profile. Keep local config, state, plans, tokens and build outputs outside version control.

### 1. Bootstrap state and apply the shared foundation

In `foundation/`, configure a partial `backend "s3"` with `encrypt = true` and `use_lockfile = true`. Set the provider region to `var.aws_region` and `allowed_account_ids = [var.account_id]`. Require both variables. Derive the Scheduler target as `arn:aws:lambda:<region>:<account>:function:report-sender`. Grant the deployment identity access to the named state and lock objects, the owned services and the execution roles it must pass. Check that account-level S3 settings permit the two public content policies. [S3 state permissions](https://developer.hashicorp.com/terraform/language/backend/s3#permissions-required)

At M8a, first propose the following identity and input check. Get the expected account from the operator's approved target independently of the active profile. The examples use `us-west-2`. For a different region, check regional service availability and the pinned packager's bucket-creation support before provisioning. [Syndicate S3 region handling](https://github.com/epam/aws-syndicate/blob/1.21.3/syndicate/connection/s3_connection.py)

```bash
set -euo pipefail
umask 077
export AWS_PROFILE='<deployment-profile>' AWS_REGION='<region>'
export AWS_DEFAULT_REGION="$AWS_REGION" AWS_DEFAULT_OUTPUT=json AWS_PAGER=''
export EXPECTED_ACCOUNT_ID='<approved-12-digit-account-id>'
test "$(aws sts get-caller-identity --query Account --output text)" = "$EXPECTED_ACCOUNT_ID"
export TF_VAR_account_id="$EXPECTED_ACCOUNT_ID"
export TF_VAR_aws_region="$AWS_REGION"
TF_DIR="$PWD/foundation"
SERVICE_DIR="$PWD/service"
WEB_DIR="$PWD/web"
STATE_BUCKET='<globally-unique-state-bucket>'
ARTIFACT_BUCKET='<globally-unique-artifacts-bucket>'
STATE_KEY='<environment>/terraform.tfstate'
RUN_DIR="$(mktemp -d)"
```

Next propose creation and configuration of the state bucket. On resumption, propose a read of the bucket owner and settings. Wait for approval before the read. Use the result to propose any remaining change.

```bash
region_args=()
if [[ "$AWS_REGION" != us-east-1 ]]; then
  region_args=(--create-bucket-configuration "LocationConstraint=$AWS_REGION")
fi
aws s3api create-bucket --bucket "$STATE_BUCKET" "${region_args[@]}"
aws s3api put-public-access-block --bucket "$STATE_BUCKET" \
  --public-access-block-configuration BlockPublicAcls=true,IgnorePublicAcls=true,BlockPublicPolicy=true,RestrictPublicBuckets=true
aws s3api put-bucket-versioning --bucket "$STATE_BUCKET" --versioning-configuration Status=Enabled
aws s3api put-bucket-encryption --bucket "$STATE_BUCKET" \
  --server-side-encryption-configuration '{"Rules":[{"ApplyServerSideEncryptionByDefault":{"SSEAlgorithm":"AES256"}}]}'
```

Propose backend initialization and planning from `foundation/`. Retain the plan file privately and record its SHA-256 digest with the resource diff.

```bash
cd "$TF_DIR"
terraform fmt -check -recursive
terraform init -backend-config="bucket=$STATE_BUCKET" -backend-config="key=$STATE_KEY" \
  -backend-config="region=$AWS_REGION"
terraform validate
terraform plan -out="$RUN_DIR/foundation.tfplan"
terraform show "$RUN_DIR/foundation.tfplan"
sha256sum "$RUN_DIR/foundation.tfplan"
```

Have the reviewer check the plan against the ownership matrix in a separate approved step. At M8b, request approval to apply that exact plan and digest. If the target, inputs or plan change, propose a new plan and review.

```bash
cd "$TF_DIR"
printf '%s  %s\n' '<approved-plan-sha256>' "$RUN_DIR/foundation.tfplan" | sha256sum --check -
terraform apply "$RUN_DIR/foundation.tfplan"
```

### 2. Bind and deploy the backend

Export the pool ID as `pool_id` and the app client ID as `client_id`. Export the four bucket names and two CloudFront outputs from the Terraform root. Bind these outputs to the Lambda configurations and publisher.

At M8c, propose the output and SES checks first. Bind `email_from` to an address covered by the verified regional identity. In a sandbox account, the controlled recipient also needs a verified address or domain in that region.

```bash
cd "$TF_DIR"
POOL_ID="$(terraform output -raw pool_id)"
export POOL_ID
: "${TEST_CIDRS:?Set TEST_CIDRS to a JSON array of tester egress CIDRs}"
export TEST_CIDRS
CLIENT_ID="$(terraform output -raw client_id)"
CATALOG_BUCKET="$(terraform output -raw catalog_bucket)"
PROFILE_BUCKET="$(terraform output -raw profile_bucket)"
SWAGGER_BUCKET="$(terraform output -raw swagger_bucket)"
WEB_BUCKET="$(terraform output -raw frontend_bucket)"
CDN_HOST="$(terraform output -raw cloudfront_distribution_domain_name)"
CDN_ID="$(terraform output -raw cloudfront_distribution_id)"
EMAIL_FROM='<verified-sender-address>'
SES_IDENTITY='<verified-sender-address-or-domain>'
test "$(aws sesv2 get-email-identity --email-identity "$SES_IDENTITY" --query VerifiedForSendingStatus --output json)" = true
aws sesv2 get-account > "$RUN_DIR/ses-account.json"
jq -e '.SendingEnabled == true' "$RUN_DIR/ses-account.json"
if ! jq -e '.ProductionAccessEnabled == true' "$RUN_DIR/ses-account.json" > /dev/null; then
  RECIPIENT_IDENTITY='<controlled-recipient-address-or-covering-domain>'
  test "$(aws sesv2 get-email-identity --email-identity "$RECIPIENT_IDENTITY" --query VerifiedForSendingStatus --output json)" = true
fi
```

Propose local configuration, package installation, build and rendering. The config files are JSON mappings that the YAML reader accepts. Store them outside the checkout. Use a new private directory for the environment.

```bash
cd "$SERVICE_DIR"
export SDCT_CONF='<absolute-private-syndicate-config-directory>'
mkdir -p "$SDCT_CONF"
jq -n --arg a "$TF_VAR_account_id" --arg r "$AWS_REGION" --arg p "$PWD" --arg b "$ARTIFACT_BUCKET" \
  '{account_id:$a,region:$r,project_path:$p,deploy_target_bucket:$b}' > "$SDCT_CONF/syndicate.yml"
jq -n --arg r "$AWS_REGION" --arg a "$TF_VAR_account_id" --arg p "$POOL_ID" --arg c "$CLIENT_ID" \
  --arg i "$CATALOG_BUCKET" --arg b "$PROFILE_BUCKET" --arg f "$EMAIL_FROM" \
  '{region:$r,account_id:$a,pool_id:$p,client_id:$c,imagesBucketName:$i,profileImagesBucketName:$b,
    email_from:$f,user_pool_name:"restaurant-backend-user-pool",reports_queue_name:"restaurant-reports-queue",
    api_gateway_name:"restaurant-backend-api",lambdas_alias_name:"dev",logs_expiration:30}' \
  > "$SDCT_CONF/syndicate_aliases.yml"

python3.11 -m venv "$RUN_DIR/venv"
source "$RUN_DIR/venv/bin/activate"
python -m pip install 'aws-syndicate==1.21.3'
dotnet restore Restaurant.slnx --locked-mode
dotnet build Restaurant.slnx --no-restore --no-incremental
dotnet test tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build
python scripts/render-gateway.py
```

Propose the private artifact bucket separately. Check its owner and access settings before uploading a bundle.

```bash
syndicate create-deploy-target-bucket
aws s3api head-bucket --bucket "$ARTIFACT_BUCKET" --expected-bucket-owner "$EXPECTED_ACCOUNT_ID"
aws s3api get-public-access-block --bucket "$ARTIFACT_BUCKET" |
  jq -e '.PublicAccessBlockConfiguration | all(.[]; . == true)'
```

Propose the build with a unique bundle name. This command publishes the three projects for Linux x64, packages them and uploads artifacts to S3. Record the bundle name and manifest privately. [Syndicate .NET packager](https://github.com/epam/aws-syndicate/blob/1.21.3/syndicate/core/build/runtime/dotnet.py) · [Syndicate build and deploy commands](https://github.com/epam/aws-syndicate/blob/1.21.3/syndicate/core/handlers.py)

```bash
cd "$SERVICE_DIR"
BUNDLE_NAME='<unique-approved-bundle-name>'
syndicate build --bundle-name "$BUNDLE_NAME"
```

Have the reviewer check the rendered policy, resource inventory and the three release packages. Require the handler DLL, `.deps.json` and `.runtimeconfig.json` at each package root. Check the native PDF dependencies in the API package. Propose the following deployment against the reviewed bundle.

```bash
cd "$SERVICE_DIR"
syndicate deploy --deploy-name dev --bundle-name "$BUNDLE_NAME"
```

For an approved update, build a new named bundle. Review it and propose `syndicate update --deploy-name dev --bundle-name "$BUNDLE_NAME"`. Inspect deployment output and actual resources after an interrupted run before proposing recovery.

### Check the deployed API before seeding

At M8c, propose a read-only check. Require exactly one API with the expected name in the approved account and region. Get the deployed stage and compare its effective resource policy with the rendered policy.

```bash
API_ID="$(aws apigateway get-rest-apis --output json |
  jq -er '[.items[] | select(.name == "restaurant-backend-api") | .id] | select(length == 1) | .[0]')"
export BACKEND_URL="https://${API_ID}.execute-api.${AWS_REGION}.amazonaws.com/develop"
aws apigateway get-stage --rest-api-id "$API_ID" --stage-name develop --query deploymentId
aws apigateway get-rest-api --rest-api-id "$API_ID" --query policy --output text > "$RUN_DIR/deployed-policy.json"
python3.11 - "$RUN_DIR/deployed-policy.json" "$API_ID" <<'PY'
import json
import os
import sys
from ipaddress import ip_network
from pathlib import Path

def networks(values):
    if not isinstance(values, list) or not values or not all(isinstance(value, str) for value in values):
        raise ValueError("Expected a nonempty list of CIDRs")
    result = {ip_network(value) for value in values}
    if any(network.prefixlen == 0 for network in result):
        raise ValueError("Unrestricted CIDR")
    return result

def as_list(value):
    return value if isinstance(value, list) else [value]

region = os.environ["AWS_REGION"]
account = os.environ["EXPECTED_ACCOUNT_ID"]
api_arn = f"arn:aws:execute-api:{region}:{account}:{sys.argv[2]}/*"
expected = networks(json.loads(os.environ["TEST_CIDRS"]))
statements = json.loads(Path(sys.argv[1]).read_text())["Statement"]
if sorted(s["Effect"] for s in statements) != ["Allow", "Deny"]:
    sys.exit("Expected the two approved policy statements")
for s in statements:
    if set(s) - {"Sid", "Effect", "Principal", "Action", "Resource", "Condition"}:
        sys.exit("Unexpected policy element")
    if s["Principal"] not in ("*", {"AWS": "*"}, {"AWS": ["*"]}):
        sys.exit("Unexpected principal")
    if as_list(s["Action"]) != ["execute-api:Invoke"] or as_list(s["Resource"]) not in ([api_arn], ["execute-api:/*"]):
        sys.exit("Unexpected invoke scope")
    if s["Effect"] == "Allow" and "Condition" in s:
        sys.exit("Unexpected allow condition")
    if s["Effect"] == "Deny":
        condition = s["Condition"]
        if set(condition) != {"NotIpAddress"} or set(condition["NotIpAddress"]) != {"aws:SourceIp"}:
            sys.exit("Unexpected deny condition")
        if networks(as_list(condition["NotIpAddress"]["aws:SourceIp"])) != expected:
            sys.exit("Deployed source networks differ from TEST_CIDRS")
PY
```

Check the deployed methods against the 69 assignments and 51 OPTIONS operations. Inspect the Cognito pool ARN and the Lambda invoke permission on `api-handler:dev`. Syndicate creates the permission from the integration ARN. From an allowed client expect catalog 200 on the empty store and anonymous reports 401. From an outside client expect catalog 403. Resolve any discrepancy before seeding. [Gateway implementation](https://github.com/epam/aws-syndicate/blob/1.21.3/syndicate/core/resources/api_gateway_resource.py)

### Load and check the base fixtures

At M8d, supply the five private fixture addresses and password variables. Set `FIXTURE_INPUTS` to the operator's absolute JSON path. Propose the loader's read-only comparison first. Review the planned account, membership, object and record changes, including existing fixtures it will reuse.

```bash
cd "$SERVICE_DIR"
dotnet run --no-build --project scripts/Fixtures/Fixtures.csproj -- plan \
  --inputs "$FIXTURE_INPUTS" --plan "$RUN_DIR/fixtures.plan.json" --bindings "$RUN_DIR/fixtures.bindings.json"
```

Bind approval to the reviewed plan and exact inputs. Apply it once against the same target.

```bash
cd "$SERVICE_DIR"
dotnet run --no-build --project scripts/Fixtures/Fixtures.csproj -- apply \
  --inputs "$FIXTURE_INPUTS" --plan "$RUN_DIR/fixtures.plan.json" --bindings "$RUN_DIR/fixtures.bindings.json"
```

Propose independent read-back. Require five subjects with status `CONFIRMED`, two assignments, two locations, four tables, four dishes and six matching image objects. Get new ID tokens after membership changes.

```bash
cd "$SERVICE_DIR"
dotnet run --no-build --project scripts/Fixtures/Fixtures.csproj -- verify \
  --inputs "$FIXTURE_INPUTS" --bindings "$RUN_DIR/fixtures.bindings.json"
```

### 3. Publish the browser and Swagger UI

At M8e, use the verified `BACKEND_URL` for both builds. First propose local assembly and inspection.

```bash
cd "$WEB_DIR"
npm ci
npm run build
BROWSER_OUT="$WEB_DIR/dist/web/browser"
SWAGGER_OUT="$RUN_DIR/swagger-ui"
mkdir -p "$SWAGGER_OUT"
cp -R "$SERVICE_DIR/swagger-ui/." "$SWAGGER_OUT/"
jq --arg url "$BACKEND_URL" '.servers = [{url:$url}]' "$SERVICE_DIR/openapi.json" > "$SWAGGER_OUT/openapi.json"
test -f "$BROWSER_OUT/index.html"
test -f "$SWAGGER_OUT/index.html"
test -s "$SWAGGER_OUT/openapi.json"
```

Next propose publication with both bucket destinations, object diffs and the distribution ID. Include the cache invalidation in the proposed effects.

```bash
aws s3 sync "$BROWSER_OUT/" "s3://$WEB_BUCKET/"
aws s3 sync "$SWAGGER_OUT/" "s3://$SWAGGER_BUCKET/"
aws cloudfront create-invalidation --distribution-id "$CDN_ID" --paths '/*'
```

## Check a test deployment

Load the private bindings for this deployment. Compare AWS responses with the tables above. The first block reads configuration and public content. Checks that create a record or send mail follow separately.

```bash
for table in Locations Dishes Tables Waiters Reservations Orders GroupReservations GuestSessions \
             Feedback ProfileImages Notifications Reports ReportsHistory; do
  aws dynamodb describe-table --table-name "$table" \
    --query 'Table.{name:TableName,status:TableStatus,keys:KeySchema,types:AttributeDefinitions,indexes:GlobalSecondaryIndexes[].{name:IndexName,keys:KeySchema,status:IndexStatus},billing:BillingModeSummary.BillingMode}'
done
for fn in api-handler reports-handler report-sender; do
  aws lambda get-alias --function-name "$fn" --name dev --query FunctionVersion
  aws lambda get-function-configuration --function-name "$fn" --qualifier dev \
    --query '{handler:Handler,runtime:Runtime,memory:MemorySize,timeout:Timeout,disk:EphemeralStorage.Size,envKeys:keys(Environment.Variables)}'
done
QUEUE_URL="$(aws sqs get-queue-url --queue-name restaurant-reports-queue --query QueueUrl --output text)"
QUEUE_ARN="$(aws sqs get-queue-attributes --queue-url "$QUEUE_URL" --attribute-names QueueArn \
  --query Attributes.QueueArn --output text)"
aws sqs get-queue-attributes --queue-url "$QUEUE_URL" --attribute-names All
DLQ_URL="$(aws sqs get-queue-url --queue-name restaurant-reports-queue-dlq --query QueueUrl --output text)"
aws sqs get-queue-attributes --queue-url "$DLQ_URL" --attribute-names QueueArn MessageRetentionPeriod SqsManagedSseEnabled
aws lambda list-event-source-mappings --event-source-arn "$QUEUE_ARN" \
  --query 'EventSourceMappings[].{function:FunctionArn,state:State,batch:BatchSize,window:MaximumBatchingWindowInSeconds,responses:FunctionResponseTypes}'
aws scheduler get-schedule --group-name default --name weekly-reports-schedule \
  --query '{state:State,cron:ScheduleExpression,zone:ScheduleExpressionTimezone,window:FlexibleTimeWindow,target:Target}'
aws apigateway get-authorizers --rest-api-id "$API_ID" --query 'items[].{type:type,pools:providerARNs,source:identitySource}'
aws cognito-idp describe-user-pool-client --user-pool-id "$POOL_ID" --client-id "$CLIENT_ID" \
  --query 'UserPoolClient.{flows:ExplicitAuthFlows,refresh:RefreshTokenValidity,session:AuthSessionValidity}'
aws cloudfront wait distribution-deployed --id "$CDN_ID"
curl -fsS "https://$CDN_HOST/" -o "$RUN_DIR/index.html"
curl -fsS "https://$CDN_HOST/join/example-invite" -o "$RUN_DIR/deep-link.html"
cmp "$RUN_DIR/index.html" "$RUN_DIR/deep-link.html"
curl -fsS "$BACKEND_URL/locations" > "$RUN_DIR/locations.json"
curl -sS -o /dev/null -w 'Unauthenticated reports: %{http_code}\n' "$BACKEND_URL/reports"
curl -sS -i -X OPTIONS "$BACKEND_URL/reservations/example/status" \
  -H "Origin: https://$CDN_HOST" -H 'Access-Control-Request-Method: PATCH' \
  -H 'Access-Control-Request-Headers: authorization,content-type'
```

Expect 13 active tables, 14 GSIs, three published aliases, one enabled worker mapping and one Friday schedule targeting the unqualified sender. Check the Lambda variable values privately against the runtime table. From a tester CIDR, expect 200 on anonymous `/locations` and 401 on unauthenticated `/reports`. From outside those CIDRs, expect 403 on `GET /locations`. The preflight must allow the requested method, origin and headers. Check that a private frontend object rejects an anonymous direct GET and that a catalog image loads from its public prefix.

### Check the worker with one message

Use an isolated test environment and a new waiter/date key for each run. The following example exercises SQS delivery, handler binding, permissions, timestamp encoding and persistence together. It uses synthetic IDs and a fixed UTC date so the expected row is reproducible.

```bash
TRACE_ID="$(python3.11 -c 'import uuid; print(uuid.uuid4())')"
TEST_WAITER="waiter-$TRACE_ID"
TEST_LOCATION='location-example'
TEST_DAY='2030-04-05'
BODY="$(jq -nc --arg w "$TEST_WAITER" --arg l "$TEST_LOCATION" --arg r "$TRACE_ID" \
  '{ReservationId:$r,CreatedAt:"2030-04-05T11:01:00Z",ReservationStart:"2030-04-05T10:00:00Z",
    ReservationEnd:"2030-04-05T11:00:00Z",WaiterId:$w,LocationId:$l,ServiceRating:4,CuisineRating:5,Revenue:0}')"
aws sqs send-message --queue-url "$QUEUE_URL" --message-body "$BODY" --query MessageId
VALUES="$(jq -nc --arg w "$TEST_WAITER" --arg d "$TEST_DAY" '{":w":{S:$w},":d":{S:$d}}')"
for attempt in {1..30}; do
  aws dynamodb query --table-name Reports --consistent-read \
    --key-condition-expression 'waiterId = :w AND begins_with(#d, :d)' \
    --expression-attribute-names '{"#d":"date"}' --expression-attribute-values "$VALUES" > "$RUN_DIR/aggregate.json"
  if jq -e '.Count == 1' "$RUN_DIR/aggregate.json" > /dev/null; then break; fi
  sleep 2
done
jq -e --arg l "$TEST_LOCATION" '.Count == 1 and (.Items[0] |
  .locationId.S == $l and (.ordersProcessed.N|tonumber) == 1 and (.hoursWorked.N|tonumber) == 1
  and (.averageServiceRating.N|tonumber) == 4 and (.minimumServiceRating.N|tonumber) == 4
  and (.averageCuisineRating.N|tonumber) == 5 and (.minimumCuisineRating.N|tonumber) == 5
  and (.totalRevenue.N|tonumber) == 0)' "$RUN_DIR/aggregate.json"
```

Use the RF completion from M9f as producer evidence. Preserve its worker row for the [single-visit trace](acceptance.md#trace-one-completed-visit-to-both-reports). Run other worker probes outside the active report dataset.

For local retry tests, mix valid and malformed records. The worker acknowledges both and counts only the valid one. Simulate a transient store failure for a third record. Its message ID alone must appear in the partial failure response.

For deployed redrive, use a disposable source queue, DLQ and worker mapping with the specified queue settings. Make the test worker return the tagged record as a batch failure on every delivery. Send one valid envelope with a unique `ReservationId`. Record its ID and receive counts from the worker. Poll the DLQ for the matching body. Allow 2,400 seconds from send for three 600-second visibility intervals and polling delays. Pass only after reading that record from the DLQ. Record a timeout as pending.

### Check downloads and weekly delivery

At M9g, use the M9f worker row for the [single-visit report check](acceptance.md#trace-one-completed-visit-to-both-reports). After the files, manual mail and RF2 checks, prepare the independent `multi-day` dataset for the [period comparison](acceptance.md#on-demand-reports). Check `ready` once per scenario, before generating the first report. The first generation creates history. Supply A’s ID token. The block saves both report types and six downloads under the selected case.

History reads use the eventually consistent `UserIdIndex`. After each generation, poll the read-only history endpoint for the matching key before requesting its files. If the key takes more than 60 seconds to appear, record the pending read and resume there.

```bash
read -rs -p 'Test ID token: ' ID_TOKEN
echo
LOCATION_ID='<seeded-location-id>'
FROM_DATE='<first-UTC-date>'
TO_DATE='<last-UTC-date>'
read -r -p 'Report fixture (single-visit or multi-day): ' REPORT_CASE
case "$REPORT_CASE" in
  single-visit|multi-day) ;;
  *) echo 'Unknown report fixture' >&2; exit 1 ;;
esac
CASE_OUT="$RUN_DIR/downloads/$REPORT_CASE"
for REPORT_TYPE in Service Sales; do
  REPORT_OUT="$CASE_OUT/$REPORT_TYPE"
  mkdir -p "$REPORT_OUT"
  QUERY="locationId=$LOCATION_ID&type=$REPORT_TYPE&startDate=$FROM_DATE&endDate=$TO_DATE"
  curl -fsS -H "Authorization: Bearer $ID_TOKEN" "$BACKEND_URL/reports/generate?$QUERY" -o "$REPORT_OUT/rows.json"
  case "$REPORT_TYPE" in Service) type_id=0 ;; Sales) type_id=1 ;; esac
  match_key='any(.[]; .locationId == $location and .startDate == $fromDate and .endDate == $toDate and .reportType == $kind)'
  key_args=(--arg location "$LOCATION_ID" --arg fromDate "$FROM_DATE" --arg toDate "$TO_DATE" --argjson kind "$type_id")
  jq -e "${key_args[@]}" "$match_key" "$REPORT_OUT/rows.json"
  for attempt in {1..30}; do
    curl -fsS -H "Authorization: Bearer $ID_TOKEN" "$BACKEND_URL/reports" -o "$REPORT_OUT/history.json"
    if jq -e "${key_args[@]}" "$match_key" "$REPORT_OUT/history.json" > /dev/null; then break; fi
    sleep 2
  done
  jq -e "${key_args[@]}" "$match_key" "$REPORT_OUT/history.json"
  for format in csv pdf excel; do
    case "$format" in
      csv) mime=text/csv; ext=csv ;;
      pdf) mime=application/pdf; ext=pdf ;;
      excel) mime=application/vnd.ms-excel; ext=xls ;;
    esac
    curl -fsS -D "$REPORT_OUT/$ext.headers" -o "$REPORT_OUT/report.$ext" \
      -H "Authorization: Bearer $ID_TOKEN" -H "Accept: $mime" "$BACKEND_URL/reports/download?$QUERY&format=$format"
    test -s "$REPORT_OUT/report.$ext"
  done
  python3.11 - "$REPORT_OUT" <<'PY'
import sys
from pathlib import Path

report = Path(sys.argv[1])
assert (report / "report.csv").read_text(encoding="utf-8").startswith("Location,")
assert (report / "report.pdf").read_bytes().startswith(b"%PDF-")
assert (report / "report.xls").read_bytes().startswith(bytes.fromhex("D0 CF 11 E0 A1 B1 1A E1"))
PY
done
curl -fsS -H "Authorization: Bearer $ID_TOKEN" "$BACKEND_URL/reports" -o "$CASE_OUT/history.json"
unset ID_TOKEN
```

For each manual send, check the [exported checkpoint](#report-scenarios), the sender’s UTC date F and the actual recipient. If UTC midnight changes F, reconcile the periods and propose a revised check before any send. The developer approves the resolved fixture, dates and recipient. In the private input, A’s email must match the approved inbox. Check every page of the Admin group before invoking the sender.

```bash
APPROVED_RECIPIENT="$(jq -er '.accounts.A.email | select(length > 0)' "$FIXTURE_INPUTS")"
aws cognito-idp list-users-in-group --user-pool-id "$POOL_ID" --group-name Admin --output json |
  jq -e --arg recipient "$APPROVED_RECIPIENT" \
    '[.Users[] | [.Attributes[] | select(.Name == "email") | .Value]] == [[$recipient]]'
```

In the approved send step, repeat the recipient check immediately before this invocation. Record receipt in A's inbox and compare the CSV values with the fixture. If a response is lost, inspect delivery evidence before proposing a retry.

```bash
aws lambda invoke --function-name report-sender --cli-binary-format raw-in-base64-out \
  --payload '{}' "$CASE_OUT/sender-response.json" | jq -e '.StatusCode == 200 and (.FunctionError == null)'
```

After each manual send, check both attachments in A’s inbox and repeat the `exported` check. For `single-visit`, only then propose RF2 and check `after-rf2`. Finish that comparison before switching to `multi-day`.

At M9h, prepare the independent `friday` scenario. Check `ready` for the selected Friday and repeat the recipient check. Propose a Terraform plan with `TF_VAR_weekly_reports_enabled=true`. Require one in-place schedule change from `DISABLED` to `ENABLED`. After independent review, request separate approval to apply that saved plan using its digest. Retain the approved input for subsequent plans.

Observe the Friday 08:00 UTC invocation. Correlate its Lambda request time with one received email, the expected eight dates and both attachments. Repeat `ready` to check that delivery preserved the fixture and history. Record a missed trigger or absent mail as pending. A successful manual invocation covers only the manual test.

The deployment owner supplies the target account, region, AWS profile, unique bucket names, SES identity and controlled recipient addresses. The packet supplies the acceptance catalog, AWS bindings and expected outcomes. Record actual deployment and delivery evidence against the milestone. [Build roadmap](README.md) · [Acceptance fixtures](acceptance.md)
