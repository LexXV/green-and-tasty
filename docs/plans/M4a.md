# M4a availability

[M4a](../build-plan/README.md#m4-booking-and-personal-orders) owns two public GETs. Use the reviewed [M3f base](M3f.md#base-and-isolated-records), M2a routes and wire types, and M2b storage mappings. The [ledger](../acceptance-ledger.md#m4a-availability) records service cases. U3 owns browser observations. M4b owns creation, lead time and booking conflicts.

## Requests and observations

Follow the [table contract](../build-plan/api-contract.md#locations-tables-and-waiters). Invoke `APIHandler.Function.FunctionHandler` with REST proxy requests, no body, no bearer and no authorizer claims. Both routes use gateway access `NONE`. Check the status, CORS headers, `application/json` and exact property names. Send UTC ISO 8601 instants with `Z`. Compare returned times as instants. Keep identity and reservation details out of both arrays.

- `GET /available-tables?locationId=L&capacity=3&startTime=2030-01-10T10:00:00Z` returns 200 with an array of `{id,locationId,capacity,tableNumber}`. IDs are strings, capacity and number integers. Compare complete tables by ID without imposing a sort order. Omit `locationId` to search across locations. Apply capacity as an inclusive minimum. Missing or unparseable capacity defaults to zero. Missing or unparseable start defaults to the default date-time, which precedes the fixture clock. Reject past starts with 400 `{message}`.
- For each qualifying table, look for a continuous gap of at least 90 minutes from the requested start through 22:00 UTC on that day. Only Reserved (0) rows block search. Check gaps before, between and after reservations. Search does not require the requested start itself to be free.
- `GET /tables/T4/available-time-slots?startTime=2030-01-10T10:00:00Z` returns 200 with a chronological array of `{start,end}` ISO 8601 strings. URL-encode the supplied path `id`. Missing ID or missing or invalid `startTime` returns 400. Invoke the production handler directly for missing ID because the route requires one nonempty segment.
- Read reservations for that ID, including cancelled rows. Before 10:00 use the requested time. Otherwise round up to a 90-minute boundary anchored at 10:00, retaining exact boundaries. If the candidate overlaps a booking, retry 15 minutes after its end. After emitting a 90-minute slot advance 105 minutes from its start. Stop before emitting any interval ending after 22:00. Do not look up the table or require its existence.

## Case map

Each row uses the [seed records](../build-plan/acceptance.md#seed-records-and-relationships) on a fresh isolated copy. Freeze `TimeProvider` at `2030-01-07T10:00:00Z`. Times below are UTC on D, `2030-01-10`, unless stated otherwise. Begin with no bookings. L has T1 (number 1, capacity 2), T4 (4, 4) and T5 (5, 4). M has TM (1, 4). For each added booking use a distinct ID, C, the table's assigned waiter (W at L, V at M), a valid party size and the matching waiter reverse reference. Reset rows and recordings between cases.

Search defaults to L, capacity 3, 10:00. Slot lookup defaults to T4 at 10:00. Change only the listed inputs. The no-write and no-event checks below apply to every case.

| Case ID | Search variation | Expected result |
|---|---|---|
| `BOOK-M4A-SEARCH` | Empty D | 200 with T4 and T5 only. |
| `BOOK-M4A-ALL` | Omit location, request capacity 4 | 200 with T4, T5 and TM. |
| `BOOK-M4A-CAP-OMITTED` | Omit capacity | 200 with T1, T4 and T5. |
| `BOOK-M4A-CAP-INVALID` | Send `capacity=abc` | 200 with T1, T4 and T5. |
| `BOOK-M4A-NONE` | Request capacity 5 | 200 with `[]`. |
| `BOOK-M4A-PAST` | Start at `2030-01-07T09:59:59Z` | 400 with `{message}`. |
| `BOOK-M4A-START-OMITTED` | Omit startTime | 400 with `{message}`. |
| `BOOK-M4A-START-INVALID` | Send `startTime=abc` | 400 with `{message}`. |
| `BOOK-M4A-GAP90` | Start at 20:30 | 200 with T4 and T5. Exactly 90 minutes remain. |
| `BOOK-M4A-GAP89` | Start at 20:31 | 200 with `[]`. Only 89 minutes remain. |
| `BOOK-M4A-GAP-BEFORE` | Start at 19:00. Reserve T4 20:30–22:00 and T5 20:29–21:59. | 200 with T4 only. Its only gap is 19:00–20:30. T5 has gaps of 89 and one minute. |
| `BOOK-M4A-GAP-BETWEEN` | Start at 17:30. Reserve both T4 and T5 17:30–19:00. Also reserve T4 20:30–22:00 and T5 20:29–21:59. | 200 with T4 only. Its only gap is 19:00–20:30 between bookings. T5 has gaps of 89 and one minute. |
| `BOOK-M4A-LATER` | Start at 18:30. Reserve T4 18:30–20:00 and T5 19:45–21:15. | 200 with T4 only. Its later gap lasts 120 minutes. Neither T5 gap reaches 90. |
| `BOOK-M4A-NONRESERVED` | All locations, capacity 2, start 20:30. Occupy 20:30–22:00 with T1 Reserved (0), T4 Cancelled (1), T5 InProgress (2), TM Completed (3). | 200 with T4, T5 and TM only. |
| `BOOK-M4A-FAILURE` | Fail the tables query | Generic 500 with no provider detail. Verify the attempted read. |

| Case ID | Slot variation | Expected result |
|---|---|---|
| `BOOK-M4A-SLOT-EMPTY` | Empty D | 200 with starts 10:00, 11:45, 13:30, 15:15, 17:00, 18:45 and 20:30. Final end 22:00. |
| `BOOK-M4A-SLOT-EXACT` | Request 11:30 | 200. First slot 11:30–13:00. |
| `BOOK-M4A-SLOT-ROUND` | Request 11:31 | 200. First slot 13:00–14:30. |
| `BOOK-M4A-SLOT-EARLY` | Request 09:00 | 200. First slot 09:00–10:30. |
| `BOOK-M4A-SLOT-LATE` | Request 20:31 | 200 with `[]`. |
| `BOOK-M4A-SLOT-OVERLAP` | Reserved 12:00–13:30 | 200 with starts 10:00, 13:45, 15:30, 17:15 and 19:00. The 11:45 candidate overlaps. |
| `BOOK-M4A-SLOT-CANCELLED` | Cancelled 17:00–18:30 | 200 with the empty-day sequence except 17:00. Resume at 18:45. |
| `BOOK-M4A-SLOT-UNKNOWN` | Supply an unbound table ID with no reservations | 200 with all seven starts. Query reservations by that ID without reading Tables. |
| `BOOK-M4A-SLOT-ID` | Direct handler with no `id` | 400. |
| `BOOK-M4A-SLOT-REQUIRED` | Omit startTime | 400. |
| `BOOK-M4A-SLOT-INVALID` | Send `startTime=abc` | 400. |
| `BOOK-M4A-SLOT-FAILURE` | Fail the reservation query | Generic 500 with no provider detail. Verify the attempted read. |

## Storage observations

Use the real repositories and [storage mappings](../build-plan/platform.md#dynamodb-schema) with synthetic bindings and a recording DynamoDB client. Use inert collaborators for unrelated services. Compare complete pages, including an empty middle page with a continuation. Stop only when the cursor is absent. Include the qualifying table or blocking reservation on a later page.

- Read `tablesTable` (Tables, string key `id`) by `tableLocationIdIndex` (`locationId-tableNumber-index`, string `locationId` and numeric `tableNumber`) for L. Scan across locations when the filter is absent. Preserve the full continuation key.
- Query `reservationsTable` (Reservations, string key `id`) by `reservationsTableGlobalIndex` (`GSI_ByTableId`, string `tableId`). Decode mapped `startTime`, `endTime` and numeric `status`. Use eventual GSI reads. Check the requested partition and the absence of a Tables read for slot lookup.
- Snapshot keys and full attributes before and after each request. Preserve tables, bookings, waiter lists and unrelated records. Require zero writes, queue sends or mail, including on errors. Verify injected failures reach the intended read before the shared error handler returns 500.

## Proposed implementation and local checks

1. In `service/tests/Restaurant.Tests/` add `AvailabilityTests.cs` and `AvailabilityFixture.cs` for the case map. Exercise Lambda composition and dispatch. Use a direct handler call only for the missing ID. Before implementation expect the registered, unwired GETs to return generic 500 where 200 or 400 is required. A setup failure or a 500 without the injected read provides no behavioral evidence.
2. Obtain independent test review before implementation. In `service/dnapp/lambdas/api-handler/` edit `Function.cs` and `RouteDispatcher.cs` for warm composition and dispatch. Add `Availability/AvailabilityHandlers.cs` for HTTP binding, `Availability/AvailabilityService.cs` for the two scheduling rules and `Storage/AvailabilityRepository.cs` for paged reads. Reuse `Table`, `TimeSlot`, `TimeProvider`, existing storage access and the shared response boundary. Keep dependencies, manifests and browser files unchanged.
3. Use the retained M3f SDK, Python, test temp directory and package cache from the repository root. Restore and build before the focused run. After implementation repeat the gates and run the complete suite. Record exit codes, warnings, failures, skips, API, worker and sender totals and case evidence. Retain the offline advisory caveat.

```powershell
$env:DOTNET_ROOT = (Resolve-Path service/obj/M3d.SDK-r1).Path
$env:PATH = $env:DOTNET_ROOT + ';' + (Resolve-Path service/obj/M2c.BUILD-r3/python/tools).Path + ';' + $env:PATH
dotnet restore service/Restaurant.slnx --locked-mode --source $env:NUGET_PACKAGES
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter FullyQualifiedName~AvailabilityTests
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build
```

## U3 handoff

The [customer journey](../build-plan/experience.md#2-customer-journeys) sends the selected local start as one UTC instant with party size and optional location. Repeat without location for “Show all slots”. Request slots with the same instant for each returned table, at most six at once. Preserve table order, show no slots on a single lookup failure and ignore superseded results. Keep slot selection and edits in the draft. Only signed-in confirmation creates a booking at M4b. U3 needs separate browser tests and observations.

## Later verification

At M7e reconcile both successful GETs through the real Lambda and all applicable local cases by ID. At M9b after M9a, use the seeded isolated stage from an allowed network. Resolve private aliases, record the run's UTC date and set D to that date plus three days. Use a safely past UTC instant for PAST. Use separate disposable copies for alternatives. Before dependent actions poll indexes for up to 60 seconds. Leave timeouts pending.

Replay the 24 applicable reads without credentials, recording request inputs, status, response and before/after rows by primary key. Direct missing ID cannot reach the gateway route. The two injected faults require local recording clients. For [Book a free table](../build-plan/acceptance.md#booking-and-the-solo-cart), verify both reads as C on the empty fixture and carry 17:00–18:30 on T4 into M4b. Keep browser and stage results separate from local service evidence.
