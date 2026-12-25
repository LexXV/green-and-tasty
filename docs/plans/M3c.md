# M3c location and table inventory

[Session authorization](../build-progress.md#m3c-local-development) covers the local work for the [nine assigned operations](../build-plan/README.md#http-operation-assignments). M3a supplies account claims and M2b supplies storage contracts. Reuse M2a routing and DTOs, M2c bindings, the existing S3 client and the isolated D1 access baseline. M3d owns waiter membership and assignment operations. M3e owns menu links and the first [U2 discovery screens](../build-plan/experience.md#8-develop-one-observable-ui-slice-at-a-time). M3f owns the loader. Availability and booking remain with M4.

## Contract and case map

The [ledger](../acceptance-ledger.md#m3c-location-and-table-inventory) gives each suffix below the prefix `API-M3C-`. Each row there is one observation with its response and effects. Apply the [operation contracts](../build-plan/api-contract.md#locations-tables-and-waiters) and [error rules](../build-plan/api-contract.md#client-error-rules).

| Method and template | Local cases |
|---|---|
| `POST /locations` | `LOC-CREATE`, `LOC-DEFAULT`, `LOC-IMAGE`, `LOC-BODY`, `LOC-REQUIRED`, `LOC-LOW`, `LOC-HIGH`, `LOC-FORMAT` |
| `GET /locations` | `LIST-SEED`, `LIST-RATINGS`, `LIST-SERIALIZE`, `LIST-DB` |
| `GET /locations/{id}` | `DETAIL-SEED`, `DETAIL-GARDEN`, `DETAIL-OCCUPANCY`, `DETAIL-ID`, `DETAIL-ABSENT` |
| `PUT /locations/{id}` | `EDIT-SAVE`, `EDIT-DEFAULT`, `EDIT-IMAGE`, `EDIT-INVALID`, `EDIT-OCCUPANCY`, `EDIT-ABSENT` |
| `DELETE /locations/{id}` | `REMOVE-FREE`, `REMOVE-ABSENT`, `REMOVE-BOTH`, `REMOVE-TABLE`, `REMOVE-WAITER`, `REMOVE-FORCE` |
| `POST /tables` | `TABLE-CREATE`, `TABLE-BODY`, `TABLE-LOCATION`, `TABLE-CAPACITY`, `TABLE-NUMBER` |
| `GET /locations/{locationId}/tables/all` | `TABLES-GARDEN`, `TABLES-AFTER`, `TABLES-OTHER`, `TABLES-ID`, `TABLES-ROLE` |
| `PUT /tables/{id}` | `UPDATE-GARDEN`, `UPDATE-OTHER`, `UPDATE-ID`, `UPDATE-BODY`, `UPDATE-ABSENT`, `UPDATE-ROLE`, `UPDATE-JSON` |
| `DELETE /tables/{id}` | `DELETE-FREE`, `DELETE-OTHER`, `DELETE-ABSENT`, `DELETE-UPCOMING`, `DELETE-INACTIVE`, `DELETE-ROLE` |

Use gateway-shaped requests to `APIHandler.Function.FunctionHandler`. Anonymous calls carry no credentials. For any account editing or deleting any location, and for the three Waiter-only table operations, send the account ID bearer and the gateway claims `sub` and `cognito:groups`. Customer C, Admin A and Waiters W and V have distinct identities. V belongs only to M and can still manage L's tables. Use fresh claims per invocation. Capture `locationId` for the table listing even though the OpenAPI path calls it `id`. Directly invoke the production handlers for DETAIL-ID, TABLES-ID and UPDATE-ID. Those missing parameters cannot be supplied by a successful route match.

Assert the status, CORS on Lambda responses, media type and case-sensitive JSON. Errors normally carry `error` or validation details. Table creation errors use unquoted `text/plain`. Return a generic 500 for unhandled failures without exposing provider details. Send no query or body unless specified.

- POST and PUT locations use `{address,description,totalCapacity?:int,averageOccupancy,imageBase64?:string?,rating?:number}`. Require an integer string 0–100 with optional trailing percent and store with percent. Return `{id,address,description,totalCapacity:int,averageOccupancy,imageUrl:string?,rating:number}`. POST defaults both numbers to zero. PUT defaults capacity to zero and preserves stored rating. Keep existing specialty links through edits.
- Both public reads count tables and average all location feedback across both types to two decimals, or zero with no feedback. Extract digits from stored occupancy and clamp to 0–100. Test `about 42%` → `42%`, `150` → `100%`, mixed-case High, Medium and Low → `75%`, `50%` and `25%`, and unknown → `0%`. Do not replace stored values during reads.
- POST tables takes `{locationId,capacity:int,tableNumber:int}`. PUT takes `{tableNumber:int,capacity:int}`. Table is `{id,locationId,capacity:int,tableNumber:int}`. Lists use arrays. Both deletes return `{message}`. Only location removal accepts the Boolean query `force`, default false. Its forced cleanup removes dependent table and waiter rows. Waiter group management is a separate operation.

## Local observations

Use the [seed](../build-plan/acceptance.md#seed-records-and-relationships), frozen clock `2030-01-07T10:00:00Z` and isolated copies for alternatives. L is Test Hall, stored capacity 10, four specialties, T1 (1,2), T4 (4,4), T5 (5,4) and W. M is Test Annex, stored capacity 4, no specialties, TM (1,4) and V. Descriptions match addresses. Both start at `0%`, rating 0, with no feedback. For the mixed case use L ratings 5, 4 and 2 across Service and CuisineExperience at distinct keys. Keep M empty. R runs on T4 from 17:00 to 18:30 UTC on 2030-01-10 with state 0. Use numeric 1 for Cancelled and 3 for Completed in the separate inactive case. Use disposable fixtures for removals.

Follow [provisioning](../build-plan/acceptance.md#provision-a-location-through-the-api). POST `{"address":"Test Garden","description":"Test Garden","totalCapacity":8,"rating":4,"averageOccupancy":"65"}`. Capture the generated location ID and create table 7 there. Carry both IDs through reads, edit, dependency refusal, table deletion, location deletion and final 404. Stub the assignment and later removal of fresh subject P with matching changes in claims. M3d and M3e supply the intervening actions on stage. For isolated image requests use a solid green PNG as raw base64. Check decoded content, media type, catalog bucket, public `assets/img/locations/` prefix and matching stored and returned object URL.

Use recording DynamoDB and S3 clients with synthetic bindings and the real repositories. Keep identity, queues and mail isolated. Check exact changed keys, scalar types and attributes against [storage](../build-plan/platform.md#dynamodb-schema) before and after each action. All reads and rejections leave state unchanged. No action emits mail, queue messages or unrelated writes. Exercise continuation across scans and index queries, including an empty page with a continuation. Read GSIs with eventual consistency. Distinguish list serialization failure from database failure by injecting each separately.

| Store and binding | Access |
|---|---|
| Locations, `locationsTable` | Scan or read, save and delete by string `id`. Numeric rating and capacity, string occupancy and sequence of specialty IDs. |
| Tables, `tablesTable` | String `id`, numeric capacity and number. Query `tableLocationIdIndex` by `locationId`, sorted by numeric `tableNumber`. |
| Waiters, `WaiterListTableName` | Query `waitersGlobalIndex` by `locationId` and delete by string `userId`. |
| Feedback, `FEEDBACK_TABLE_NAME` | Query `feedbackGlobalIndex` by `locationId` with `createdAt` sort. Base key is `reservationId` and `createdAt`. |
| Reservations, `reservationsTable` | Query `reservationsTableGlobalIndex` by `tableId`. Compare UTC times and numeric status. Retain all reservation IDs. |

## Proposed implementation and checks

- Add `service/tests/Restaurant.Tests/InventoryTests.cs` with public entry point checks, recorders and stable case identifiers. Use the existing client and clock injection or a compatible test adapter so tests compile before implementation.
- In `service/dnapp/lambdas/api-handler/` edit `Function.cs` and `RouteDispatcher.cs` to compose reusable dependencies and bind the handlers. Reuse registry and wire types. Add `Inventory/InventoryHandlers.cs` for parsing, claims and responses, `Inventory/InventoryService.cs` for business rules, and repository and catalog object adapters under `Storage/` using the existing mappings, region and `imagesBucketName`.
- [Service construction](../build-plan/platform.md#service-construction) specifies `SixLabors.ImageSharp` 3.1.12 for reading uploaded image formats. The developer separately approved that version and both lock updates. Limit the change to `APIHandler.csproj` and the API and test `packages.lock.json` files.

From the repository root, reuse the pinned SDK, private temporary directory and gateway Python. Before implementation run the build and focused test command. Expect LOC-CREATE to get 500 from the unimplemented route instead of 201. Compilation or setup errors cannot establish this. Independently review the tests first. After implementation run all commands and compare the passed IDs with the ledger. Record warnings, skips and all three Lambda entry point results.

```powershell
$env:PATH = (Resolve-Path service/obj/M2c.BUILD-r3/python/tools).Path + ';' + $env:PATH
dotnet --version
dotnet restore service/Restaurant.slnx --locked-mode
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter FullyQualifiedName~InventoryTests
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build
```

On the first BUILD only, after editing the API project, refresh the two affected lockfiles from the local cache before locked restore. Verify no other dependency or lock changes.

```powershell
dotnet restore service/dnapp/lambdas/api-handler/APIHandler.csproj --no-dependencies --force-evaluate --source C:\Users\Admin\.nuget\packages -p:NuGetAudit=false
dotnet restore service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-dependencies --force-evaluate --source C:\Users\Admin\.nuget\packages -p:NuGetAudit=false
```

## Stage procedure

M7e reconciles the nine Lambda successes. At M9a use an approved, disposable stage fixture inside the tester network and separate accounts. Replay the applicable ledger rows over HTTP with actual IDs. Check primary keys and poll indexes up to 60 seconds between dependent steps. Record public catalog reads, provisioning and cleanup separately from the five missing-bearer gateway checks. Retain the stage clock and UTC instants using D three days after the run date. Reconcile uncertain writes before repeating them. Local tests establish no deployed, browser or visual results.
