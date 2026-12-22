# M3a — account session

This [approved plan](../build-progress.md#approved-m3aplan-r1) covers registration, sign-in, current-user lookup and the U1 account session. The [M3a ledger](../acceptance-ledger.md#m3a--account-session) assigns 21 API cases, 42 browser cases and two stage observations. All applicable observations are pending. The [roadmap](../build-plan/README.md#agent-steps-after-the-scaffold) requires a separately approved independent plan review before tests, and review of the authored tests before implementation.

## Starting point

| Prerequisite | What M3a consumes |
|---|---|
| [M2a.REVIEW r1](../build-progress.md#m2areview-r1) | Reuse the registry, proxy entry point and wire records. Keep the three `API-DECL-` rows for `POST-REGISTER`, `POST-SIGNIN` and `GET-ME` and the `API-CREDENTIAL-CUSTOMER` forwarding case. Actual handler successes are separate. |
| [M2b.REVIEW r1](../build-progress.md#m2breview-r1) | Account identity lives in Cognito. No account table or profile-image mapping changes. |
| [M2c.REVIEW r2](../build-progress.md#m2creview-r2) | Preserve the three `API-GW-ROUTE-` rows and corresponding `API-GW-OPTIONS-` rows for register, signin and me. Use existing runtime bindings and pool permissions. |
| [UI-BOOT.DISCOVER r2](../build-progress.md#ui-bootdiscover-r2) and [U0.REVIEW r1](../build-progress.md#u0review-r1) | Implement the first header and dialog with these screens. Reuse `VISUAL-U0-HEADER` and `VISUAL-U0-DIALOG-FOCUS` under their existing owners. |

Keep the [isolated baseline](../build-plan/README.md#decisions-and-missing-inputs) for D1 access, D2 separate identities, D7 missing artwork and D9 private identity inputs. Apply [REVIEW-01](../build-progress.md#review-01). No public-release decisions change.

## Fixtures and observations

Follow [Accounts and discovery](../build-plan/acceptance.md#accounts-and-discovery) and [coverage rules](../build-plan/acceptance.md#coverage-and-completion). Freeze local time at `2030-01-07T10:00:00Z`. Use a disposable registration alias R1A with a fresh test address and matching valid passwords. Keep C (Customer), W (Waiter) and A (Admin) as separate confirmed subjects. Use local aliases for subjects and bind deployed aliases privately to real subjects. Reset the isolated identity store, provider calls, clock, browser profile, navigation and storage between independent cases. Preserve state within a registration → sign-in → profile sequence or a reload test.

Invoke `APIHandler.Function.FunctionHandler` with REST proxy events, JSON bodies and per-request authorizer claims. Inject a recording identity collaborator behind the real account handlers. Track call order, counts, accepted writes, subject, attributes, confirmation status, memberships, lookup parameters and pagination. Separate failed calls from accepted writes. Check HTTP status, JSON shape, content type and CORS. For a rejected action compare the identity state before and after it. Use no live provider locally. Expect zero application DynamoDB, S3, SQS or mail effects throughout M3a.

Use the same response shapes in Angular component, router and HttpClient fixtures. Capture method, stage-relative path, body, authorization placement, call count, visible state, storage changes and final URL. Hold requests for pending-state checks and flush each response separately. Record aliases and redacted observations only. Exclude credentials, personal data and raw provider details from logs and evidence.

## API contract

Use the [account operations](../build-plan/api-contract.md#accounts-and-profiles), [proxy rules](../build-plan/api-contract.md#api-lambda) and [identity bindings](../build-plan/platform.md#identity-iam-and-browser-access). All three successes are HTTP 200 `application/json` objects. For domain failures use the contracted JSON error text. Unexpected exceptions use the dispatcher’s generic 500 `{"error":"Internal server error"}`. Keep caller data within the invocation, including successive calls in the same warm environment.

### Register

`API-M3A-REGISTER-*` calls anonymous `POST /register` (gateway NONE) with `{firstName,lastName,email,password,confirmPassword}`. Bind the existing `Registration` record. Validate before mutating identity.

| Fields | Boundary fixtures and observations |
|---|---|
| `firstName`, `lastName` | Independently accept 2 and 50 ASCII letters, apostrophes or hyphens, including names with embedded punctuation. Reject absent, empty, 1 or 51 characters, spaces, digits and non-ASCII letters. |
| `email` | Require at most 254 characters matching `^([\w.\-]+)@([\w\-]+)((\.(\w){2,3})+)$`. Include otherwise matching 254 and 255 character fixtures, missing input and malformed domains. Use the same rule for sign-in. |
| `password`, `confirmPassword` | Require matching entries of length 8–16. Exercise valid 8 and 16, absent or empty values, 7 and 17, and two individually valid entries that differ. Show uppercase, lowercase, digit and symbol requirements on the form. Distinguish the pool complexity policy from field validation. Exercise complexity rejection by the provider as a signup failure. |

Each field failure or mismatch yields 400 with zero signup, confirmation or membership calls. On valid input perform the following sequence once.

1. Sign up with the app client and email as username. Set `email`, `given_name=firstName` and `family_name=lastName`. Capture the assigned subject. Send the password only as a credential.
2. Call `AdminConfirmSignUp` for the same pool and username. Add the user to `Customer` only after successful confirmation.
3. Return `{message}` only after membership succeeds. Read back one subject with the expected attributes, `CONFIRMED` status and Customer membership.

For duplicate signup expect 500 with the existing account unchanged. Inject signup, confirmation and group failures immediately before the named effect. Expect 500 and no later call. The respective fixtures retain no new account, an unconfirmed account without Customer, or a confirmed account without Customer. A live failure may leave partial state. Inspect the provider record under an approved procedure before any retry. Assume neither rollback nor automatic replay.

### Sign in

`API-M3A-SIGNIN-*` calls anonymous `POST /signin` (gateway NONE) with `{email,password}` bound to `SignIn`. Reject invalid email or absent, empty or whitespace-only password with 400 before authentication. Use `USER_PASSWORD_AUTH` with the app client, email as username and the supplied password. Invalid credentials give 401. Unexpected provider failure gives generic 500. Neither returns tokens. Success returns `SignInResult` as `{message,idToken,accessToken}` with distinct fixture tokens. Check no profile or membership changes.

### Read the current user

`API-M3A-ME-*` calls `GET /me` with no body or query parameters. The browser sends `Authorization: Bearer <idToken>` to the Cognito-authorized operation. The Lambda reads `requestContext.authorizer.claims`. Test missing `sub` and missing `cognito:username` independently. Each returns 401 before lookup. Test actual gateway rejection separately at M9a.

Use `cognito:username` for a username-filtered `ListUsers` lookup in the configured pool. Follow pagination tokens through the matching result, including a fixture with the matching record on a later page. Verify the record's subject against `sub` before exposing any profile. Use the existing pool permission. For a provider failure expect generic 500. Make no writes.

Return `User` as `{id,firstName,lastName,email,role}` from the subject, `given_name`, `family_name`, `email` and the highest recognized role in `cognito:groups`. Check Customer alone, Waiter alone and with Customer, and Admin alone and with both other groups in different orders. Admin takes precedence over Waiter, then Customer. In the linked fresh-account fixture compare the subject, email and Customer membership with the signup record and the identity represented by the sign-in ID token.

## U1 browser behavior

Use the [routes](../build-plan/experience.md#1-routes-navigation-and-overlays), [account journey](../build-plan/experience.md#2-customer-journeys) and [client error rules](../build-plan/api-contract.md#client-error-rules). Use route fixtures for later feature screens. A navigation check proves only the session and destination.

### Entry and forms

- `ACCT-U1-NAV-ROOT`, `UNKNOWN` and `BRAND` lead to `/main`. Visitors see Main page, Book a Table and Sign In. Authenticated visits to `/login` or `/signup` go to `/main` without submitting a form.
- `ACCT-U1-SIGNUP-*` opens `/signup` from Create an Account. Pair the brand and food panel with labelled first name, last name, email, password and confirmation fields. Map each field to its registration property. Show the length and complexity rules, matching error and inline field feedback. Invalid forms issue zero requests. Announce submission and disable repeats. Send one anonymous registration. Success opens sign-in. Preserve editable input and show server validation text on 400. On 500 or lost response explain that completion is uncertain. Avoid automatic resubmission or a false success. Reconcile identity before repeating the mutation.
- `ACCT-U1-LOGIN-*` opens `/login` over home. Provide labelled email and password inputs, a visibility toggle that preserves the value, and a close action returning to `/main`. Prevent duplicate requests while submitting. On 400 show validation text. On wrong-password 401 keep the dialog open, retain the email and allow a corrected attempt. No profile request or successful session follows rejection. A service or transport error offers a deliberate retry. On a lockout fixture display the five-minute retry time. The packet defines no distinct live lockout signal. The developer owns that input. Leave its recognition pending without selecting a new status, response field, attempt threshold or automatic retry.
- Store the returned ID and access tokens in local storage under `auth` after 200. Request `GET /me` once with the ID token. Only a successful profile response writes `user` and determines the role destination. A failed profile read must leave no newly authenticated header or landing based on stale user data. Show the failure and allow a read retry for transient failures. Route account 401 to sign-in.

### Navigation and guards

Use distinct browser profiles for C, W and A. Assert direct route behavior independently of visible links.

| Case group | Required observation |
|---|---|
| `ACCT-U1-NAV-C`, `W`, `A` | C lands on `/main` with Reservations and a cart. W lands on `/waiter-reservations` with Reservations, Menu and notification bell. A lands on `/reports` with Reports. The account menu shows name, role, email, My Profile and Sign Out. |
| `RESTORE`, `SIGNOUT`, `RELOAD` | Reload restores a valid account from `auth` and `user`. Sign Out clears both keys, returns home and restores the visitor header. Reloading a protected URL then opens sign-in. Preserve unrelated guest and reservation data. |
| `ACCT-U1-GUARD-PROFILE`, `RESERVATIONS`, `WAITER`, `REPORTS` | Signed-out visits to `/profile`, `/reservations`, `/waiter-reservations` and `/reports` lead to `/login`. Any account can enter profile. C enters customer reservations. Test the sign-in guard on the waiter dashboard. Only A enters reports. |
| `NONADMIN`, `WAITER-REDIRECT`, `ADMIN-REDIRECT` | Deny C and W direct report access. W entering customer reservations goes to the waiter dashboard. A entering customer reservations goes home. |
| `UNGUARDED`, `INVITATION` | Leave `/waiter-pre-order` without a router guard. Preserve navigation state and tab `waiterPreOrderData` on reload. With neither reservation source send no order request. Allow anonymous direct `/join/:token` with its token and context intact. Later slices own service and invitation workflows. |

### Interceptor

`ACCT-U1-HTTP-*` uses the configured API stage and separate fixture credentials. Inspect the actual outgoing requests.

| Request or response | Expected behavior |
|---|---|
| Account and owner | Attach the ID-token bearer to `GET /me` and account operations including owner reads, removal and submission under `/guest/groups/{groupReservationId}`. Reserve the access token for the M3b password-change body. |
| Public | Keep registration, sign-in, `GET /guest/invites/{token}`, `POST /guest/sessions` and `GET /guest/groups/{groupReservationId}/status` free of account credentials even with an active account. |
| Guest session | Preserve the specific session's bearer on its read, menu, dish and submit requests. Preserve guest and reservation context through reload and account sign-out. |
| Rejection | Account expiry prompts sign-in. Guest 401 asks the diner to reopen the invitation without ending the account session. Show a permission error on 403. Pass order-detail 404 to the caller without a global toast. |

### Presentation evidence

Use [U0 shared controls](../design/U0-plan.md#shared-controls) and the [design gaps](../design/manifest.md#fonts-and-design-gaps). For `VISUAL-U0-HEADER` exercise the linked left brand, centered active navigation, right account actions and full-screen mobile navigation across the four header states. For `VISUAL-U0-DIALOG-FOCUS`, open Sign In by keyboard, check initial visible focus inside the rounded white dialog, traverse both boundaries with Tab and Shift+Tab, exclude the dim backdrop and restore focus to the trigger on dismissal. Verify usable controls and scrolling at 1440 × 900 and 390 × 844. Record browser, viewport, time zone and observed keyboard behavior separately from visual comparisons.

Use written rules while full account references and verified Figma child nodes are missing. M3g owns artwork, including the registration panel image, and Poppins installation. Keep visual equivalence pending for M9e. M3b owns profile tabs, name, password and image changes. Discovery, booking, guest workflows, staff orders and report contents stay with their respective slices.

## Intended changes for later approvals

| Paths | Purpose |
|---|---|
| `service/tests/Restaurant.Tests/AccountSessionTests.cs` | Exercise production handlers via the Lambda entry point, with recording identity fixtures, isolated state, injected failures and proxy assertions. |
| Under `service/dnapp/lambdas/api-handler/`, `Function.cs` and `RouteDispatcher.cs` | Compose warm reusable services and an asynchronous dispatch path. Preserve the existing test injection seam, catalog bindings, route matching, generic error mapping, OPTIONS and CORS. |
| Under the same API root, `Accounts/AccountHandlers.cs`, `Accounts/AccountService.cs`, `Accounts/CognitoIdentityRepository.cs` | Separate proxy binding and serialization, validation and sequencing, and provider operations. Reuse `RouteRegistry.cs` and `WireContracts.cs`. Read `REGION`, `COGNITO_USER_POOL_ID` and `COGNITO_USER_POOL_CLIENT_ID`. |
| API `APIHandler.csproj` and `packages.lock.json`, plus `service/tests/Restaurant.Tests/packages.lock.json` | Under [service construction](../build-plan/platform.md#service-construction), propose `AWSSDK.CognitoIdentityProvider` 4.0.1.4 and `Microsoft.Extensions.DependencyInjection` 10.0.12. Declare lock refresh separately before locked verification. |
| Under `web/src/app/`, `app.ts`, `app.html`, `app.scss`, `app.spec.ts`, `app.routes.ts`, `app.config.ts` | Wire shell, routes, header, guards and interceptor. Preserve the heading and router outlet checks. |
| Under the same app root, `core/api-client.ts`, `core/account-session.ts`, `core/account-interceptor.ts`, `core/account-guards.ts` | Add typed POST support, session storage and profile orchestration, credential separation and redirect rules. Use `core/account-session.spec.ts` for session and landing fixtures and adjacent interceptor and guard specs for request and navigation cases. |
| `web/src/app/shared/header/`, `web/src/app/shared/dialog/`, `web/src/app/features/account/login/`, `web/src/app/features/account/signup/`, `web/src/styles.scss` | Plan standalone components, templates, responsive styles and adjacent component specs for the forms, pending and error states, focus behavior and role controls. Use the existing Angular dependencies. |

## Verification sequence

1. After independent plan review, propose behavioral tests. For the first handler failure use the existing default Lambda entry point. The unbound registration route is expected to return 500 where a mismatched confirmation requires 400. For the first browser failure use the existing shell and router. Expect the Sign In overlay to be absent on the empty route configuration. Record the observed failing assertions separately. A broken toolchain or compile failure leaves the behavioral check pending.
2. Have a different agent review the tests under separate approval before implementation. At BUILD and REVIEW run affected [local gates](../build-plan/scaffold.md#5-prove-the-scaffold-locally) from the root with the approved toolchain. The following commands are for those later steps only.

```bash
set -euo pipefail
dotnet restore service/Restaurant.slnx --locked-mode
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build
(
  cd web
  npm ci
  npx tsc -p tsconfig.app.json --noEmit
  npx tsc -p tsconfig.spec.json --noEmit
  BACKEND_URL=https://build.invalid/m1-stage npm run build
  test -s dist/web/browser/index.html
  grep -rFq --include='*.js' 'https://build.invalid/m1-stage' dist/web/browser
  if env -u BACKEND_URL npm run build; then
    echo 'Build accepted a missing BACKEND_URL' >&2
    exit 1
  fi
  npm test -- --watch=false --browsers=ChromeHeadless
)
```

Record command exits, build warnings, xUnit and Jasmine totals, production hook output, bundle size and budget warnings. Verify the negative build failed in prebuild for the missing URL. Declare NuGet, `bin/`, `obj/`, npm, Angular cache, generated production environment and browser distribution outputs in the owning proposals. At M7e reconcile three distinct Lambda successes, rejections and the local browser observations against their IDs.

## Deployed observations

At M9a after M8e use the deployed stage and production browser from an allowed tester network. Record run UTC and redacted evidence under the applicable IDs. Reuse the gateway and preflight checks. Local HTTP fixtures do not establish live identity or gateway behavior.

- `ACCT-STAGE-ME-401` requests `GET /me` without credentials and checks 401 at the authorizer before handler execution. Keep synthetic missing-claim tests separate.
- `ACCT-STAGE-IDENTITY` uses a fresh account. Check mismatch 400 and no new account, valid registration 200 and a single confirmed Customer, then wrong password 401 and correct sign-in 200. Present the returned ID token to `GET /me` and compare the 200 profile with the subject, email and role from the private pool read-back. Record no credentials.
- Repeat the assigned browser cases with C, W and A in separate profiles. Check landing, sign-out, protected reload and independent invitation access. Keep injected provider failures local. Retain the unresolved lockout signal and missing comparison evidence as open items. At M9e record actual header and focus evidence against the existing U0 IDs.
