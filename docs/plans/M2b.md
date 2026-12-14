# M2b storage plan

[M2a.REVIEW r1](../build-progress.md#m2areview-r1) passed with 109 local cases and 273 tests. [M2b.PLAN r1](../build-progress.md#approved-m2bplan-r1) defines how to check the storage declarations, record mappings and repository interfaces. The [88 DATA cases](../acceptance-ledger.md#m2b--storage-declarations-and-mappings) are pending. Passing PLAN establishes their definitions only.

## Scope and evidence

The [M2 storage slice](../build-plan/README.md#m2-dispatch-data-and-deployment-declarations) owns no HTTP operations. Keep DynamoDB entities separate from [M2a wire types](M2a.md#dispatch-and-wire-contract). The [operation assignments](../build-plan/README.md#http-operation-assignments) and [API tables](../build-plan/api-contract.md#reading-the-tables) continue to govern actor, credential, casing, HTTP status, failure and emitted effects for each feature. M2b adds no new application rejection or decision.

| Evidence | Cases | What to check locally |
|---|---:|---|
| DATA-MANIFEST-SET | 1 | Compare exact source and manifest sets, including duplicates. |
| DATA-TABLE | 13 | Read each physical table declaration and its ordered primary key. |
| DATA-GSI | 14 | Compare each index within its table, including sort keys and projection. |
| DATA-MAP | 13 | Encode and decode a full fixture for each table. Use Service for the base history case. |
| DATA-REPO | 13 | Inspect typed interface operations, key arguments, binding names and access patterns. |
| DATA-ENUM | 25 | Check each legal numeric value in both directions. Check order and session lines independently. |
| DATA-VARIANT | 9 | Exercise optional fields, saved awards, ownership, submission and Sales history. |

Use the [coverage rules](../build-plan/acceptance.md#coverage-and-completion). Record each later result under its permanent ID. Keep failures in setup, unavailable inputs and timeouts pending. A local interface or record check cannot prove a network effect. M2c owns function manifests, gateway rendering, roles and runtime configuration. M3f owns the fixture loader. M8 owns provisioning and seeded reads. M9 reconciles stage, browser and database evidence. No account, region, deployed resources or credentials are required here.

## Manifest and repository inventory

[Syndicate owns](../build-plan/platform.md#resource-ownership) the tables and indexes. Terraform has no table declaration. Read the root object of `service/deployment_resources.json` with duplicate detection. Require exactly the 13 physical names below, each with `resource_type` equal to `dynamodb_table`. Within `global_indexes` compare **(table, index name)** pairs. Two tables have a `UserIdIndex`. Reject missing, extra, repeated, wrongly cased or misplaced names even if the counts match.

Use [manifest fields](../build-plan/platform.md#build-the-deployment-manifests) `hash_key_name` and `hash_key_type`, plus `sort_key_name` and `sort_key_type` only for composite keys. Each index has `name`, `index_key_name` and `index_key_type`. Only the Tables and Feedback indexes add `index_sort_key_name` and `index_sort_key_type`. The following lists give partition key first and sort key second. All keys are `S` except `tableNumber`, which is `N`.

| Table | Primary key | Global secondary indexes and ordered keys | API table override |
|---|---|---|---|
| `Locations` | `id` | None | `locationsTable` |
| `Dishes` | `id` | None | `dishesTable` |
| `Tables` | `id` | `locationId-tableNumber-index(locationId, tableNumber)` | `tablesTable` |
| `Waiters` | `userId` | `locationId-index(locationId)` | `WaiterListTableName` |
| `Reservations` | `id` | `GSI_ByTableId(tableId)`, `GSI_WaiterId(waiterId)`, `GSI_UserId(customerId)` | `reservationsTable` |
| `Orders` | `orderId`, `customerId` | `GSI_CustomerId(customerId)`, `GSI_ReservationId(reservationId)` | `ordersTable` |
| `GroupReservations` | `groupReservationId` | `reservationToken(reservationToken)`, `reservationId(reservationId)` | `groupReservationsTable` |
| `GuestSessions` | `guestSessionId` | `groupReservationId(groupReservationId)`, `guestSessionTokenHash(guestSessionTokenHash)` | `guestSessionTable` |
| `Feedback` | `reservationId`, `createdAt` | `locationId-createdAt-index(locationId, createdAt)` | `FEEDBACK_TABLE_NAME` |
| `ProfileImages` | `userId` | None | `profileImagesTable` |
| `Notifications` | `id` | `UserIdIndex(userId)` | `notificationsTable` |
| `Reports` | `waiterId`, `date` | None | `reportsTable` |
| `ReportsHistory` | `id` | `UserIdIndex(userId)` | `reportsHistoryTable` |

Apply the [capacity rules](../build-plan/platform.md#dynamodb-schema) to every row. `GuestSessions` and both its indexes use `PAY_PER_REQUEST`. The twelve other tables and twelve other indexes each start at one provisioned read and one write unit. Require `ALL` projection on every index. Keep TTL and autoscaling disabled.

Use the exact [runtime variables](../build-plan/platform.md#runtime-variables) with synthetic values. Match `tableLocationIdIndex`, `waitersGlobalIndex`, `feedbackGlobalIndex` and `notificationsUserIdIndex` to their respective single indexes. The three Reservations indexes in table order use `reservationsTableGlobalIndex`, `reservationsWaiterIdGlobalIndex` and `reservationsCustomerIdGlobalIndex`. Match `OrderIndexReservationId` to `GSI_ReservationId` and preserve both literal Orders index names. History, groups and sessions use the literal names above. The worker binds `ReportsTableName` to Reports. The sender binds `ReportTableName` to Reports and `LocationTableName` to Locations. Keep `REGION`, `AwsRegion` and `Region` distinct for API, worker and sender.

### Interfaces and consumers

Expose typed operations for each storage boundary. For a point read, update or delete require the whole primary key. Carry explicit table overrides and allow scans and index queries to consume every page. Check continuation inputs and outputs with recording collaborators and synthetic pages, including an empty page with a continuation key. Keep GSI reads eventually consistent. Verify the interface allows these accesses here. The feature owners exercise concrete repositories, client calls and business outcomes.

| Consumer and wire data | Interface capabilities |
|---|---|
| M3b profile image reads and writes | Look up or save an image key by subject. Cognito holds account data. S3 and the signed URL belong to the feature. |
| M3c–e Location, Table, WaiterLocation and Dish | Read and maintain locations, tables, assignments and dishes. List tables by location and number and waiters by location. Resolve specialty IDs independently of catalog scans. The public menu uses only specialty IDs. M5b unions these with location matches and uses the full catalog only for an empty union. |
| M3e anonymous dish search | Expose a read-only, paged scan of `ordersTable` across all customers and reservations. Require neither a customer nor a reservation argument. Return one `dishId` per entry in `Orders.dishes[]`, preserving repeated IDs and continuation keys. Keep customer data out of the public response. |
| M4a–c availability and Reservation, M6a and M6d staff changes | Read by reservation ID. Query overlaps by table and lists by customer or waiter. Preserve the waiter's reservation ID sequence. Support booking, group and waiter updates as separate operations. |
| M4d–e Order and OrderItem, M6b decisions | Read and save an order by both IDs. Find orders by customer and reservation. Keep stored dish IDs separate from expanded wire dishes. Preserve address and display range. |
| M5a–e Invite, SessionCreated, Cart, GroupStatus and Snapshot | Find a group by invitation token or booking. Read a session by ID, look up identity by hash and list sessions by group. Support session changes and removal. Expose one conditional group submission operation with the proposed order and group key. |
| M4d personal order notice | Expose a typed save for one new unread notice in `notificationsTable`, independent of the Orders write. Propagate a storage error to the caller. |
| M6a Notification | Read notices by recipient and update by ID. The HTTP list returns at most 20 unread items in repository order. |
| M6c FeedbackWrite and FeedbackItem | Expose a typed save for one new Feedback record in `FEEDBACK_TABLE_NAME`. Query by reservation and page through `feedbackGlobalIndex` by location and creation time. Edit only comment and rating using the full original `(reservationId, createdAt)` key. Preserve the stored author. |
| M7a daily aggregate | Load and save a Reports row by (waiterId, date at UTC midnight). |
| M7b–c ReportKey, ServiceRow and SalesRow | On a generation cache miss, page through Reports for the requested location from the first day's start through the last day's end, including the comparison range for the same location. Read saved history by caller and save each snapshot by GUID. |
| M7d weekly sender | Expose a paged, strongly consistent Reports table scan across all locations without a location argument or filter. Require strong consistency on every page of both inclusive UTC periods. The sender also reads Locations. |

For [M2b.PLAN r2](../build-progress.md#approved-m2bplan-r2), use fresh recording pages with the fixture clock below. The first page contains order (O, C) for R with salad ×3 and bowl ×5. Follow the continuation key through an empty page with its own continuation key. The final page contains order (OX, X) for RX with salad ×1. Expect two salad IDs and one bowl ID across the pages. Each line contributes once regardless of quantity.

M2b checks the repository contract. M3e counts lines by dish for [anonymous dish search](../build-plan/api-contract.md#dishes) with `GET /dishes` and `sortBy` set to `PopularityAscending` or `PopularityDescending`. The separate anonymous `GET /dishes/popular` returns the full catalog in scan order without needing an Orders read. Both return HTTP 200 with `DishListItem[]` on success.

For [M2b.PLAN r3](../build-progress.md#approved-m2bplan-r3), keep the synthetic storage fixture R at T4 with three guests. Use a fresh recording repository for each outcome. Accept one notice with `id=N`, `userId=W`, `orderId=O`, `reservationId=R`, `isRead=false`, `createdAt=2030-01-07T10:00:00Z` and a message containing table 4, three guests, the 17:00 UTC start and 2 × Spring Salad. Preserve every supplied value. When the recorder throws before saving, the caller observes the storage error and the recorder stores no notice.

M4d uses a separate solo booking R1 at T1 with one seat and no group. C sends `POST /orders` with a Cognito ID token and `{"reservationId":"R1","orderItems":[{"dishId":"salad","quantity":2,"state":0}]}`. Save the order before the separate notice. Success returns 201 Order and creates one unread notice for W with the new order ID and R1. For [SOLO-NOTICE](../build-plan/acceptance.md#failures-after-a-successful-write), inject a notice save failure on a fresh solo fixture. Expect 500. Read the surviving order by R1 and verify its original key `(orderId, C)`. W has no new notice. A second create returns 400 without another order. [Waiter creation during service](../build-plan/api-contract.md#personal-orders-and-waiter-actions) skips the notice.

For [M2b.PLAN r4](../build-progress.md#approved-m2bplan-r4), start with an empty recording repository for RF at L. Set the injected clock to `2030-01-10T13:31:00Z`. Save Service (type 0, `Prompt service`, rating 3, null `userId`). Advance one second and save CuisineExperience (type 1, `Seasonal menu`, rating 5). Capture both records at distinct `(RF, createdAt)` keys with all supplied values, including `locationId` and nullable `userId`. Edit Service to `Attentive service`, rating 4. Expect two rows, the original Service key and null author, and unchanged CuisineExperience. Reset the recorder and clock after the case.

M6c owns concrete writes and [HTTP behavior](../build-plan/api-contract.md#feedback). Public `POST /feedback` takes `FeedbackWrite` and returns 200 `FeedbackItem` for a valid new review with a null role. Invalid booking or rating returns 400, a resolved role including Customer returns 403, and a duplicate type on RF returns 409. C edits Service via Cognito `PUT /feedback` with matching `userId`, returning 200 `Message`. Keep the existing public reads. M2b checks only the interface and recorder.

For [M2b.PLAN r5](../build-progress.md#approved-m2bplan-r5), freeze the clock at `2030-01-11T08:00:00Z`. Let F be that UTC date. Use the inclusive periods from the [weekly fixture](../build-plan/acceptance.md#weekly-email). The current period runs from F − 7 through F (`2030-01-04` through `2030-01-11`). The previous period runs from F − 15 through F − 8 (`2029-12-27` through `2030-01-03`). Compare scan bounds using the same .NET DynamoDB UTC DateTime encoding as the `Reports.date` key.

Use synthetic pages separate from M7's three-row fixture. For each period place W at L on the first date and V at M on the last date. Start each scan with a fresh cursor. Follow continuation keys through an empty intermediate page until no key remains. Keep the bounds unchanged on every page and exclude rows outside the period.

- For the [weekly sender](../build-plan/platform.md#scheduled-email), record `ConsistentRead=true` and no location argument or filter on every page. Expect both endpoint rows from the two locations in each period.
- For a [manual generation](../build-plan/platform.md#on-demand-reports-and-downloads) cache miss on `GET /reports/generate`, use a fresh recorder. Require `locationId=L` on every page of both periods. Expect only W at L. Manual read consistency is unspecified.

Reset the clock, recorder and pages. M2b checks the interface and recorder. M7b owns manual HTTP outcomes, calculations and history. M7d checks the actual weekly scans, calculations, mail and zero writes to `ReportsHistory`.

The [submission boundary](../build-plan/api-contract.md#group-invitations-and-guest-carts) must distinguish success from a failed Open condition. Its contract combines the order write at (O, C) with G changing from 0 to 1. Failure preserves both rows. M5e checks the actual transaction, forced failure and repeat rejection. In its success fixture C's one salad plus seven guest salads yields eight on O, while the response contains seven salads. The owner marker contributes none. The [UTC award cases](../build-plan/acceptance.md#utc-bonus-boundaries) include equality at 24 hours and two hours, one minute inside each cutoff and missing qualifying times. M2b preserves the inputs and saved fields. M5c and M5e check the decisions.

## Record fixtures and mapping checks

Use a fresh copy of the [seed records](../build-plan/acceptance.md#seed-records-and-relationships) for each case. Freeze the injected clock at `2030-01-07T10:00:00Z`. D is `2030-01-10`. R runs from S at 17:00 UTC to 18:30 UTC on D. Use C, W and A as synthetic subjects, with J and K as guests. Start with empty dependent collections and supply only the rows for the case. Reset the clock, overrides, recorders, pages, aggregates and history between cases. No real tokens or identities enter test output.

For each [stored field](../build-plan/platform.md#stored-values-and-access-patterns), compare an entity's encoded attributes with an independently specified raw record. Decode that raw fixture separately and compare the resulting values. Include the key columns from the inventory. Check exact casing, field presence, DynamoDB type and value, nested item maps and sequence order. A mapper reading its own output alone can hide a symmetric defect. Use explicit attribute names, numeric enum converters and the same .NET DynamoDB DateTime encoding in the API, fixtures and both jobs. Use a fixed UTC DateTime reference independent of the production mapper to compare the serialized strings. Do not compare only calendar dates.

The following inventory lists non-key fields. IDs, names, textual fields and URLs are strings. Counts, ratings, capacities, price, percentages, hours, revenue, deltas and numeric codes are numbers. Flags carry Boolean values. Preserve absent optional fields as described below.

| Record | Attributes and independent observations |
|---|---|
| Locations | `address`, `description`, `totalCapacity`, `averageOccupancy`, `imageUrl`, `rating`, `specialtyDishIds`. L has Test Hall, 10, string `0%`, rating 0 and salad, bowl, platter, ice in order. M has an empty list. |
| Dishes | `name`, `description`, `dishType`, `price`, `weight`, `calories`, `proteins`, `fats`, `carbohydrates`, `vitamins`, `imageUrl`, `state`, `locationId`. Use Spring Salad at L, price 12, weight `100 g`, calories `100` and remaining nutrition strings `0`. Keep lowercase `fats` even where list JSON uses `Fats`. |
| Tables | `locationId`, `capacity`, `tableNumber`. T4 at L has number 4 and capacity 4. Use T1 with capacity 2 to distinguish the two numeric fields. |
| Waiters | `locationId`, `createdAt`, `reservations`. Use W at L with a timestamp and an ordered sequence of reservation IDs. V at M starts empty. |
| Reservations | `tableId`, `customerId`, `waiterId`, `createdByWaiter`, `startTime`, `endTime`, `guestCount`, `status`. R belongs to C at T4 with W, three seats and flag false. Omit the customer attribute for a walk-in. |
| Orders | `reservationId`, `reservationAddress`, `reservationTime`, `dishes`, `status`, `createdAt`, `groupBonusTier`, `discountPercent`. R has Test Hall and the display string `Jan 10, 2030, 5:00 PM - 6:30 PM`. An absent tier reads as null, an absent percent as zero and missing creation time is allowed. Freeze `TenPercentDiscount` with 10 or `FreeDessert` with 0. |
| GroupReservations | `reservationId`, `reservationToken`, `status`. G links R and its synthetic invitation token. Keep the token distinct from guest credentials. |
| GuestSessions | `groupReservationId`, `guestName`, `dishes`, `guestSessionTokenHash`, `isOwnerSession`, `ownerUserId`, `isSubmitted`, `submittedAt`. Store only Base64 of the SHA-256 digest of the 32 token bytes. Use bytes 0–31 for J and 32–63 for K. Hash the bytes directly. Keep the bearer out of storage. The owner key is `owner-G` with owner C, empty dishes and no hash. Guest rows may omit owner and submission time. |
| Feedback | `locationId`, `userId`, `comment`, `rating`, `type`. Use RF at L with a nullable author. Keep the full creation instant. Service and CuisineExperience one second apart have distinct sort keys. |
| ProfileImages | `imageKey`. Store C's object key. Leave URLs and profile attributes out of this record. |
| Notifications | `userId`, `message`, `orderId`, `reservationId`, `isRead`, `createdAt`. Use W and references O/R, then an unread default without either reference. |
| Reports | `locationId`, `averageServiceRating`, `minimumServiceRating`, `averageCuisineRating`, `minimumCuisineRating`, `totalRevenue`, `hoursWorked`, `ordersProcessed`. Use [RF's first daily row](../build-plan/acceptance.md#daily-aggregate) for W at L. Serialize D at midnight UTC for `date`. Preserve the timestamp form in scan bounds. |
| ReportsHistory | `userId`, `reportType`, `startDate`, `endDate`, `locationId`, `locationName`, `totalOrders` and exactly the matching variant below. Each row has its own GUID string. Use A, L, Test Hall, four orders and the date-only strings `2030-01-04` and `2030-01-11`. |

Use [manual generation fixtures](../build-plan/acceptance.md#on-demand-reports) for both history variants. Preserve name and email snapshots. Service (numeric 0) adds `waiterId`, `waiterName`, `waiterEmail`, `workingHours`, `avgServiceFeedback`, `minServiceFeedback`, `deltaAvgServiceFeedback` and `deltaTotalOrders`. Sales (numeric 1) adds `avgCuisineFeedback`, `minCuisineFeedback`, `revenue`, `deltaAvgCuisineFeedback` and `deltaRevenue`. Keep M6b's saved bill separate from M6d's completion revenue of zero. M7 verifies daily aggregation, manual generation and weekly calculations at their respective entry points.

In both `dishes` sequences each item is a map with `dishId` string, integer `quantity` and numeric `state`. Check each numbered value independently in each affected table.

| Stored field | Numeric codes in order, starting at 0 |
|---|---|
| Dishes.dishType | Appetizer, MainCourse, Dessert |
| Dishes.state | OnStop, Available, OutOfStock |
| Reservations.status | Reserved, Cancelled, InProgress, Completed |
| Orders.status | Created, Submitted, Cancelled, SubmittedByCustomer |
| Orders.dishes[].state and GuestSessions.dishes[].state | Pending, Confirmed, Canceled |
| GroupReservations.status | Open, Submitted, Closed |
| Feedback.type | Service, CuisineExperience |

## Future steps and verification

Each row needs a separate proposal and approval under the [agent sequence](../build-plan/README.md#agent-steps-after-the-scaffold).

| Step | Proposed targets and result |
|---|---|
| PLAN-REVIEW | Compare the plan and all 88 definitions independently with the schema, bindings, API, fixtures and feature ownership. Preserve the 109 API cases. |
| TEST | Add `StorageManifestTests.cs`, `StorageMappingTests.cs` and `StorageRepositoryTests.cs` under `service/tests/Restaurant.Tests/`. Use independent expected data. Keep pre-BUILD tests compilable by inspecting the available assembly and manifest at runtime. First run the manifest set check. It should report the missing `service/deployment_resources.json` where 13 tables are required. Report missing types and members separately from mapping failures. A failed restore, build or discovery cannot establish this expected failure. |
| TEST-REVIEW | Independently inspect test coverage and replay the approved checks. Confirm the comparisons can detect wrong keys, misplaced indexes, type and casing errors, lost times and incorrect defaults. Complete this review before BUILD. |
| BUILD | Add `service/deployment_resources.json` and `Storage/Entities.cs`, `Storage/StorageMappings.cs` and `Storage/RepositoryContracts.cs` under `service/dnapp/lambdas/api-handler/`. Apply the [service pins](../build-plan/platform.md#service-construction) for `AWSSDK.Core` 4.0.101 and `AWSSDK.DynamoDBv2` 4.0.1.5 in `APIHandler.csproj`. Declare lock refresh separately in the BUILD proposal for the API and referencing `service/tests/Restaurant.Tests/packages.lock.json`. Keep job-specific package pins for their later consumers. |
| REVIEW | Independently verify the exact declarations, mappings, interfaces, affected locks and service results by case ID. Check that the M2a and scaffold tests still pass. |

For future approved checks run the following from the repository root after any separately declared lock refresh. Record command exits, warnings, test totals, individual failed IDs and all pending checks. Expect a clean restore and build, the described failure before implementation and a passing suite after implementation.

```powershell
dotnet restore service/Restaurant.slnx --locked-mode
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build
```

The next proposal on request is `M2b.PLAN-REVIEW r5` from `restaurant_reviewer`.
