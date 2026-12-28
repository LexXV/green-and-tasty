# M3f repeatable fixtures

[M3b–e](../build-plan/README.md#m3-accounts-inventory-and-discovery) supply account, inventory, staff and catalog behavior. M3f owns a .NET 10 console loader and [acceptance cases](../acceptance-ledger.md#m3f-repeatable-fixtures). It has no assigned HTTP operation, browser build or infrastructure change. The loader owns fixture data and memberships. Terraform owns the pool and bucket. Syndicate owns the tables. Keep Lambda composition, dispatch, web assets and deployment configuration unchanged.

## Command contract

Use the [platform command forms](../build-plan/platform.md#build-the-fixture-loader-at-m3f). Each invocation takes `--inputs <file> --bindings <file>`. The operator supplies AWS credentials separately. Return zero on success and nonzero on rejection or incomplete verification. Show logical aliases and actions. Store targets, resolved keys, values and evidence privately, without passwords, access keys or bearer credentials.

- Parse the case-sensitive JSON fields `runId, accountId, region, poolId, catalogBucket, accounts`. Require C, X, W, V and A with distinct `email` values. Each supplies `passwordEnv`, a private variable name. Use [sign-in email rules](../build-plan/api-contract.md#accounts-and-profiles). Read a password only for setup. Require needed values before mutating.
- Compare the caller account and configured region, pool identity and ownership, and catalog bucket owner and region with these inputs. Use the existing AWS CLI for caller identity with the same credentials as the regional SDK clients, or an equivalent approach using existing dependencies. Bind new IDs and object keys deterministically to this run. Reject incompatible bindings. Base `plan` reads bindings if present. Base `verify` and every report command require resolved bindings.
- `plan --plan <file>` inspects existing subjects, memberships, object bytes and mapped rows. Save target, input and binding identity, setup UTC instant, fixture keys, content hashes and create, reuse or conflict decisions. Identify keys derived from unresolved subjects by alias until creation. No remote writes. A conflict blocks apply.
- `apply --plan <file>` reads the exact saved plan. Recheck target, inputs, bindings, proposed values and current baseline before any write. Reject altered proposals, drift and conflicts. Keep the same setup time during application and reuse. Bind the real subjects, fixture IDs and object keys privately. Preserve prior subjects across failures. Never delete or reset existing rows as part of the load.
- `verify` reads the bound resources. Check all expected primary keys, fields, object contents, URLs and relationships. Query applicable [service indexes](../build-plan/platform.md#dynamodb-schema), including `locationId-tableNumber-index` and `locationId-index`. Follow continuation keys and poll eventual reads for at most 60 seconds. Report a timeout separately as pending. Do not repair data during verification.

## Base and isolated records

Use [the seed matrix](../build-plan/acceptance.md#seed-records-and-relationships) and `APIHandler.Storage.StorageMappings` for persisted fields, timestamps and numeric states. Use distinct disposable targets for alternatives. Locally freeze UTC at 2030-01-07 10:00, D at January 10 and S at 17:00 on D. On deployment D is the run's UTC date plus three days. Test nonliteral bindings as well as local aliases.

1. Plan Customer, Waiter and Admin groups. Create missing users with invitations suppressed. Use email as username and attribute, synthetic given and family names and W's given name Staff. Persist each new `sub` before setting a permanent password. Bind C/X to Customer, W/V to Waiter and A to Admin. Read back attributes, subject, groups and `CONFIRMED`. Reuse matching users without resetting permanent passwords. A fresh approved plan can finish `FORCE_CHANGE_PASSWORD` for a recorded subject. Stop on unknown subjects or conflicting values.
2. Base loads L and M with 10 and 4 stored capacity, four dishes linked at L in salad, bowl, platter, ice order, none at M. Use direct location L. Check prices 12, 15, 25 and 5, nutrition strings, states and dish types. Bind six solid green PNGs to matching public regional URLs under `assets/img/{locations|dishes}/{id}.png`. Check T1, T4, T5 at L and TM at M with capacities 2, 4, 4 and 4. Set W→L and V→M by subject with run timestamp and empty reservation lists. Start free of bookings, orders, feedback, notices, aggregates and history. Repetition must preserve existing reservations, waiter references, orders and reports.
3. Use `--fixture booking` or `--fixture m08` on all three commands for independent copies, separately from report scenarios. Keep default tables free for booking creation tests. On the booking copy preload Reserved R and R1 for C/W at T4 and T1, three seats and one seat, S to S + 90 minutes, customer-created. Append each ID to W once. Only R has an Open G with invitation and empty owner marker `owner-{G}` referencing C without token hash. Preloaded local J and K use the specified names, empty unsubmitted carts and Base64 SHA-256 token hashes of bytes 0–31 and 32–63. Browser journeys create their own sessions via the API.
4. On the separate [M08 copy](../build-plan/acceptance.md#large-group-visual-fixture) use one 12-seat table at L, W and a 12-seat Reserved C booking at least 48 hours ahead, linked to W. One Open group, empty owner marker and one owner salad in a Created order. Six named guest sessions have distinct token hashes and one submitted salad each. Use the setup time for order creation and all guest submissions. Preserve five unclaimed seats. M9e owns the rendered result.

## Report scenarios

Each [scenario](../build-plan/platform.md#report-scenarios) adds `--scenario single-visit|multi-day|friday --as-of YYYY-MM-DD` to each command. Use F = 2030-01-11 locally. Use the actual sender's UTC date or the scheduled Friday on deployment. Resolve A, C, W, L and T1 from the existing base. Keep separate private plans and evidence per run. Record scenario, bindings, target, resolved dates, observed keys and values, proposed writes, applied keys and values, and verification by checkpoint.

Both plan and apply require the empty check before writes. For these and every checkpoint use consistent base-table reads across every page of `Reports` for all locations and waiters in F − 15 through F inclusive, and all `ReportsHistory` for A regardless of dates. Follow empty pages with continuations. Compare full keys, fields and counts. List unexpected keys privately and stop. Unrelated dates and other callers' history are outside this comparison.

- `single-visit` prepares [RF](../build-plan/acceptance.md#feedback-and-completion) on F − 1 at 12:00–13:30 UTC, status 2, C on T1 with W. Link W once and preserve other references. Store a status 1 order keyed by order ID and C, Test Hall and formatted range, one $12 salad in state 1. Leave RF feedback, aggregates and history empty. Completion and RF2 belong to later cases.
- `multi-day` and a separate `friday` instance each write only the [three exact weekly rows](../build-plan/acceptance.md#weekly-email) at W, L, keyed by W and mapped midnight UTC on F − 8, F − 7 and F.
- Report `verify` adds `--checkpoint`. At `empty` require zero aggregates and zero A history. At `ready` require zero A history and exactly the three comparison rows or the [first RF aggregate](../build-plan/acceptance.md#daily-aggregate) after the worker. Repeat Friday ready after delivery.
- At `exported` for either manual case preserve ready aggregates and require exactly one Service (0) and one Sales (1) history row for A and L, date strings F − 7 through F. Check distinct GUID keys, Test Hall, W snapshots and all variant fields against the [single-visit trace](../build-plan/acceptance.md#trace-one-completed-visit-to-both-reports) or [manual comparison](../build-plan/acceptance.md#on-demand-reports). Recheck unchanged rows after manual mail. At `after-rf2` require the second RF aggregate and the same two single-visit history rows including IDs. Keep private evidence to compare repeated observations.

## Development and local gates

Add focused xUnit tests and recording clients under `service/tests/Restaurant.Tests/Fixture*.cs`. Exercise the command boundary with private temporary files, synthetic caller 000000000000 in us-west-2, controlled environment variables, recording Cognito, S3 and DynamoDB clients and an injected clock. Reset between cases. Compare independent stored values and request traces, including zero unexpected writes. Map cases by ledger ID. Demonstrate the missing command before implementation, for example via a test adapter locating its entry point. Distinguish tool failure from missing behavior. Independently review tests before BUILD.

Add `service/scripts/Fixtures/Fixtures.csproj`, entry point, loader and AWS adapters under that directory, and track `packages.lock.json`. Reference APIHandler for existing mappings and SDKs. Include the console project in `service/Restaurant.slnx`. Add a test project reference and refresh its lock if needed. No new package, changed pin or deployment. Use the existing local package cache for initial project lock generation. Run affected service gates from the root with the retained SDK, Python, test temp and cache paths.

```powershell
$env:DOTNET_ROOT = (Resolve-Path service/obj/M3d.SDK-r1).Path
$env:PATH = $env:DOTNET_ROOT + ';' + (Resolve-Path service/obj/M2c.BUILD-r3/python/tools).Path + ';' + $env:PATH
dotnet --version
dotnet restore service/Restaurant.slnx --locked-mode
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter FullyQualifiedName~FixtureLoader
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build
```

Record warnings, pass, fail and skip counts including the three existing Lambda entry points. Run only offline checks. The independent reviewer verifies the ledger and command wiring. Local recordings cannot establish deployment behavior.

## Later operator checks

After M8c and separate target approval use [M8d commands](../build-plan/platform.md#load-and-check-the-base-fixtures) from `service/` with the approved private D8/D9 account, region, inputs and bindings. Review the saved plan before one apply. Independently verify the base, then refresh ID tokens. Use fresh targets for alternatives, including M08 at M9e. Run [report commands](../build-plan/platform.md#report-scenarios) separately for M9f–h. Keep worker, exports, manual and scheduled delivery evidence separate. No loader action sends emails, submits bookings through HTTP, processes queues or enables schedules. Reconcile any interrupted write before proposing a retry. A reset requires separate approval of exact owned keys, values, restorations or deletions and a subsequent empty check.
