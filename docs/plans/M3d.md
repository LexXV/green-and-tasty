# M3d waiter assignments and directory

[Local authorization](../build-progress.md#m3d-local-development) covers [four operations](../build-plan/README.md#http-operation-assignments). M3a supplies identity and M3c supplies inventory. Keep the isolated D1 access policy. M3f owns fixture loading and M6a connects the staff dashboard. No changes to the browser, dependencies, gateway or infrastructure.

## Contract and case map

The [ledger](../acceptance-ledger.md#m3d-waiter-assignments-and-directory) uses the prefix `API-M3D-` for the local suffixes below. Follow the [waiter](../build-plan/api-contract.md#locations-tables-and-waiters) and [directory](../build-plan/api-contract.md#accounts-and-profiles) contracts.

| Operation | Local cases |
|---|---|
| `POST /waiters` | `ASSIGN-W`, `ASSIGN-V`, `ASSIGN-DUPLICATE`, `ASSIGN-OTHER`, `ASSIGN-BODY`, `ASSIGN-EMAIL`, `ASSIGN-LOCATION`, `ASSIGN-UNKNOWN` |
| `GET /waiters/{userId}/location` | `READ-W`, `READ-V`, `READ-ID`, `READ-REMOVED` |
| `DELETE /waiters` | `REMOVE-W`, `REMOVE-EMAIL`, `REMOVE-BODY`, `REMOVE-INVALID`, `REMOVE-LOCATION`, `REMOVE-UNKNOWN`, `REMOVE-ABSENT` |
| `GET /users` | `SEARCH-PREFIX`, `SEARCH-SURNAME`, `SEARCH-EMPTY`, `SEARCH-MISSING`, `SEARCH-BLANK`, `SEARCH-INVALID`, `SEARCH-CUSTOMER`, `SEARCH-ADMIN` |

Send gateway requests to `APIHandler.Function.FunctionHandler`. Assert CORS, status, `application/json` and exact property names. Follow the [error rules](../build-plan/api-contract.md#client-error-rules) for `error` or required-field validation details. Keep the shared generic 500 for unexpected failures. Only READ-ID uses a direct production handler because an absent path segment cannot match the template.

- The three waiter operations accept anonymous requests. POST and DELETE require `{email,locationId}` and return `{message}`. Resolve the registered email to Cognito `sub`. Return 400 on invalid input and 404 for an unknown account. POST returns 409 if that subject already has any assignment. DELETE returns 404 for a registered account with no assignment. Select by email even when the supplied location belongs to another waiter.
- GET by `userId` returns `{locationId}` from the subject key, 400 on invalid ID and 404 if unassigned.
- Directory callers send an account ID bearer and gateway claims `sub` and `cognito:groups`. Require Waiter membership, including when Customer is also present. Customer alone and Admin alone get 403. Require the query `fullName` and return 400 on an invalid name. Match the first-name prefix and optionally the exact case-insensitive surname. Return an array of `{id,firstName,lastName,email,role}` using `sub`, `given_name`, `family_name`, `email` and the literal `Customer` for every match.

## Local observations

Use [isolated fixtures](../build-plan/acceptance.md#seed-records-and-relationships) at `2030-01-07T10:00:00Z`. Bind distinct synthetic email usernames to confirmed subjects W (Staff Baker), V (Stacy Bakerson), C (Stan Miller), X (Eastaff Baker) and A (Alex Baker). C and X are Customers, A is Admin. Start assignment tests with W and V as registered Customers. Assign W to L (Test Hall), then V to M (Test Annex). Use those assignments and updated groups for reads, searches and removal. Reset before each alternative. Read W after removal to establish 404. Use an existing subject with a prior timestamp and reservations to detect replacement on conflict.

Inject recording Cognito and DynamoDB clients with synthetic settings and the real repositories. Check pool, username, group and all pages of directory matches, including a match on a later page. Compare exact result sets without depending on order. Keep credentials and claims local to the invocation.

Use [Waiters](../build-plan/platform.md#dynamodb-schema) via `WaiterListTableName`. Check string key `userId=sub`, string `locationId`, string `createdAt` in the shared UTC format and empty list `reservations` on create. Add Waiter membership on success. On removal delete the selected key and remove that account’s Waiter membership. Compare before and after each call. Preserve other memberships, accounts, assignments and inventory. All reads and rejections leave data unchanged. No object, queue or mail effects.

## Proposed implementation and checks

- Add `service/tests/Restaurant.Tests/WaiterTests.cs` and a recording fixture in `WaiterFixture.cs`. Keep tests compilable against the existing entry points before implementation.
- In `service/dnapp/lambdas/api-handler/`, edit `Function.cs` and `RouteDispatcher.cs` for warm composition, dispatch, test injection and the direct read. Add `Waiters/WaiterHandlers.cs` for requests and responses, `Waiters/WaiterService.cs` for business rules and `Storage/WaiterRepository.cs` for the mapped rows. Extend `Accounts/CognitoIdentityRepository.cs` for directory and group calls. Reuse the registry, DTOs and storage bindings.

From the root use the pinned SDK, private VSTest temporary directory and retained Python. Before implementation run the build and focused tests. Expect ASSIGN-W to return 500 from the unimplemented route instead of 200. Separate setup failures from this result. Independently review tests before BUILD. Run all commands after implementation. Record warnings, failures and skips, match the focused cases to the ledger and verify all three Lambda entry points in the full suite.

```powershell
$env:PATH = (Resolve-Path service/obj/M2c.BUILD-r3/python/tools).Path + ';' + $env:PATH
dotnet --version
dotnet restore service/Restaurant.slnx --locked-mode
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter FullyQualifiedName~WaiterTests
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build
```

## Stage procedure

M7e reconciles the four Lambda successes. At M9a replay applicable rows inside the tester network with approved disposable fixtures and actual subjects. Record UTC times, read keys and memberships and allow 60 seconds for dependent index reads. Reconcile uncertain mutations before retrying. Check `ACCT-M3D-AUTH` at the gateway without credentials. For [Test Garden](../build-plan/acceptance.md#provision-a-location-through-the-api), assign a fresh registered customer, repeat for 409 and sign in again for `ACCT-M3D-TOKEN`. Verify Waiter in the new ID token without recording the token. Read the assignment, exercise M3c table access, then remove the assignment after the table cleanup. Check membership removal and the final 404. Local runs provide no deployed, browser or visual evidence.
