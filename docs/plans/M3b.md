# M3b — Profile

This [approved plan](../build-progress.md#approved-m3bplan-r1) covers the five [M3b operations](../build-plan/README.md#http-operation-assignments) and both U1 profile tabs. The [ledger](../acceptance-ledger.md#m3b--profile) separates Lambda and handler observations, browser cases and live checks. All applicable results start pending. Only this plan and the new definitions belong to the planner.

## Dependencies and boundaries

- [M3a.HANDOFF r1](../build-progress.md#m3ahandoff-r1) satisfies the prerequisite under M3A-01. Reuse the reviewed sign-in, `GET /me`, session, header, interceptor and guard. Preserve the developer's r8 assessment and its incomplete independent evidence. The developer declined r9. Reconcile outstanding observations at M7e and M9e as applicable.
- Reuse M2a's registry and wire types, M2b's `ProfileImages` mapping, M2c's gateway declarations and environment bindings, and M2d's private bucket configuration. Existing declaration and preflight cases remain separate from handler execution. Keep the isolated test access rules in [Accounts and profiles](../build-plan/api-contract.md#accounts-and-profiles). D1 public-release decisions remain open.
- Use [U1](../build-plan/experience.md#8-develop-one-observable-ui-slice-at-a-time), the [design manifest](../design/manifest.md#fonts-and-design-gaps) and the written account behavior. There are no verified full profile captures. M3g owns artwork and fonts. Keep visual equivalence pending at M9e. Reuse U0 header, focus and image fallback checks where applicable. Directory search belongs to M3d.

## Fixtures and observations

Use the [profile and session case](../build-plan/acceptance.md#accounts-and-discovery) and [coverage rules](../build-plan/acceptance.md#coverage-and-completion). P is a disposable `CONFIRMED` Customer with a fresh address as username and email. Q is a second confirmed subject with different names and image state. Leave C, W and A intact. Use aliases locally and private bindings at deployment. Keep a small PNG, its raw base64, the equivalent `data:image/png;base64,` form and different previous bytes for replacement. Reset the isolated identity store, object store, mappings, call histories, browser storage, navigation and fixtures between alternatives. Preserve state across the steps of one save, reload or sign-in journey.

Freeze local signing time at `2030-01-07T10:00:00Z`. Record GET, bucket, key and expiry `2030-01-07T11:00:00Z` with a recording signer. Use recording Cognito, S3 and DynamoDB clients behind the production handlers and mappings. Capture attempted calls separately from accepted writes. Check before and after state for P and Q. Confirm zero unrelated identity, object, table, queue or mail effects. For a provider fault injected before acceptance, check that the failed call did not commit. A transport failure alone cannot establish that fact.

Invoke `APIHandler.Function.FunctionHandler` with REST proxy events. Include method, encoded path segment for each `{id}`, exact JSON bodies, and per-invocation claims. Check status, `application/json`, property casing, quoted scalars and CORS. Use `Authorization: Bearer <idToken>` on all Cognito requests. Only password change carries the access token in the body. Public image lookup and signed object reads carry no account or guest bearer. An absent ID cannot match a template requiring a nonempty segment. Invoke the two GET handlers directly with missing `id` to check their 400 responses. A missing segment through dispatch produces 404. Gateway 401 requires separate stage evidence.

## Operation contracts

The following expectations apply to the `API-M3B-` cases. A GET has no request body or query parameters. For validation failures, preserve existing data and avoid downstream mutations. For unhandled faults return the generic 500 response without provider details. See [client error rules](../build-plan/api-contract.md#client-error-rules).

| Request and actor | Expected response and effects | Rejections and alternatives |
|---|---|---|
| `PUT /me` as P with `sub` and `email`, `ProfileUpdate` body `{firstName,lastName}` | 200 `{message}`. Update only P's Cognito `given_name` and `family_name` using the email claim. Exercise valid lengths 2 and 50, ASCII letters, apostrophes and hyphens. Use `GET /me` with `sub`, `cognito:username` and `cognito:groups` to confirm the new names and unchanged `id`, `email` and `role`. | 400 for each invalid name, 401 for either missing claim, generic 500 on an injected identity failure. |
| `PUT /me/change-password` as P, `PasswordChange` body `{oldPassword,newPassword,accessToken}` | 200 `{message}`. Send the old and new values and P's body access token to Cognito. Keep ID and access tokens distinguishable in the fixture. The access token identifies the account for the provider call. | 400 for an invalid body or empty old password. A provider rejection can reach the generic 500 handler. No confirmation field goes on the wire. |
| `GET /users/{id}/profile-image` as an anonymous caller with P's ID | Look up `userId` in `ProfileImages`. For an existing mapping return 200 `{presignedUrl}` using `ProfileImageUrl` and a one-hour signed GET for the mapped private object. | Without a mapping return 200 JSON string `"Profile image is not uploaded so far."` and do not sign. Missing ID gives handler 400. |
| `PUT /me/profile-image` as P with `sub`, `ProfileImageWrite` body `{base64Image}` | Decode raw base64 or the data URL payload. For new or changed bytes write the PNG privately at `profile-img/user_{sub}` and save `{userId: sub, imageKey: key}` in `ProfileImages`. Return 200 JSON string `"Photo was uploaded successfully!"`. | Identical decoded bytes return 200 `{presignedUrl}` for a one-hour GET. Preserve content and mapping. Null payload gives 400, missing subject 401 and malformed data can yield generic 500. |
| `GET /users/{id}/name` as P with Q's ID | Resolve the requested subject's name. Return 200 `{name}` using `UserName`. Check against Q's known identity, including both names. | For an unavailable name return 200 `{"name":"Anonymous User"}`. Missing ID gives handler 400. |

Use `profileImagesBucketName` and `profileImagesTable` as the API bindings. Verify the [storage contract](../build-plan/platform.md) against the actual recorded object bytes and DynamoDB string attributes `userId` and `imageKey`. The mapping holds the object key. Never store a signed URL there. Name and password changes leave the image intact. Image changes leave the identity intact. Check the same subject across both name edits, password change, fresh `POST /signin` and `GET /me`.

## U1 browser behavior

Exercise the guarded `/profile` route directly and from **My Profile**. Both tabs use that URL without parameters. Reuse `ACCT-U1-GUARD-PROFILE` for signed-out redirection to `/login` and access by Customer, Waiter and Admin. Use Angular router, component and HttpClient fixtures with the actual interceptor and independent responses. Capture request method, URL, exact body keys, token placement, call count, visible state, storage and exit URL. Hold pending requests and attempt repeat submissions. Keep guest state independent.

### General information

1. Read the current user with `GET /me` and fetch `GET /users/{id}/profile-image` for that subject. Show the identity and read-only email beside editable first and last names and the avatar. Announce loading. Show the fallback for an absent image. A failed read offers retry and does not erase the last confirmed state. Use the same fallback if the image cannot render.
2. Validate both names against the account rules above. Display inline errors. Preview the selected PNG before any upload. Save changed names with `PUT /me` and the selected image with `PUT /me/profile-image`. Disable repeat actions while pending. These writes are independent. If one succeeds and the other fails, show the confirmed change and the remaining error. Retry only the unresolved change after reconciliation.
3. After name success read `GET /me` again. Refresh the session's `user`, local storage and the account menu without triggering role landing. Reopen the profile and verify the updated identity. After the upload string response, read the image again. For the identical-content object response use its signed URL. Show the confirmed image separately from any unsaved preview.

### Change Password

Require the old password and two matching entries for a different new password. Show the pool requirements for length and character classes. Send exactly `oldPassword`, `newPassword` and `accessToken` in the body and the ID bearer in the header. Keep password fields transient. On success clear the account session (`auth` and `user`), return to `/login`, sign in with the new password and verify the updated `GET /me` profile. P lands on `/main`. Never persist passwords or record credentials, personal values or signed URLs in evidence.

### Errors and recovery

- Display returned 400 validation details, including field errors. For an expired account request (401) clear the account session and prompt sign-in. For 403 show a permission error and keep the session. Keep pending work and errors accessible to keyboard and screen-reader users.
- For 500, 503 or a lost response, show an error and retain the last confirmed state. Before another write re-read `GET /me` for names or the public image lookup for the avatar. If reconciliation fails, offer a read retry. A signed URL alone does not establish that the selected bytes were saved. Show the returned image for confirmation. Avoid replaying an already confirmed write.
- A profile read cannot reveal the current password. If the password-change outcome is uncertain, explain this to the user and return to sign-in to establish the outcome before another change. Never automatically repeat a password mutation. Keep the established M3a invalid-login behavior.

### Profile browser procedure

In an isolated browser profile, save both names, return to **My Profile**, then reload the actual document at `/profile`. Compare the fresh `GET /me` result with the displayed names, unchanged email, account menu and stored `user`. Capture the route, network observations and visible outcome without secret values. Use an approved browser fixture for local responses and the deployed stage for live checks. Component recreation alone leaves the reload case pending. Verify both tabs, labelled controls, keyboard navigation, focus, inline messages and scrolling at 1440 × 900 and 390 × 844. Record layout separately from visual comparison.

## Intended paths for later approvals

| Path | Proposed change |
|---|---|
| `service/tests/Restaurant.Tests/ProfileTests.cs` | Lambda scenarios and direct missing-ID validation with recording dependencies, response and storage assertions. Reuse M3a test patterns. |
| Under `service/dnapp/lambdas/api-handler/`, `Accounts/AccountHandlers.cs`, `Accounts/AccountService.cs`, `Accounts/CognitoIdentityRepository.cs` | Bind the five operations, validate inputs and claims, implement identity edits and lookups and coordinate image reads and writes. Reuse the name rules. |
| Same root, `Storage/ProfileImageRepository.cs`, `Storage/ProfileImageStore.cs` | Implement `IProfileImageRepository` via `ProfileImageEntity` and `StorageMappings`. Isolate private object reads, writes and GET signing. |
| Same root, `Function.cs`, `RouteDispatcher.cs`, `RouteRegistry.cs`, `WireContracts.cs` | Compose reusable dependencies with test injection. Reuse dispatch captures, the existing five declarations, wire records, CORS and generic errors. Keep request data per invocation. |
| Same root, `APIHandler.csproj`, `packages.lock.json` and `service/tests/Restaurant.Tests/packages.lock.json` | Add `AWSSDK.S3` 4.0.1.7 per the platform guide. Reuse existing Cognito and DynamoDB packages. Declare dependency resolution and affected lock refresh separately before locked checks. |
| Under `web/src/app/`, `app.routes.ts`, `core/api-client.ts`, `core/account-session.ts`, `core/account-interceptor.ts`, `shared/header/header.ts` and `header.html` | Replace the guarded placeholder, add typed PUT support and a profile refresh without landing navigation. Reuse the credential allowlist and reactive header. Cover these interactions in adjacent specs. |
| Same root, `features/account/profile/profile.ts`, `profile.html`, `profile.scss` and `profile.spec.ts` | Build both tabs and their state transitions with the existing Angular dependencies. Test the visible behavior through the route and HTTP fixtures. |

## Verification sequence

1. Obtain a separate independent `M3b.PLAN-REVIEW` against the assigned rows, storage and browser contracts. Later TEST, TEST-REVIEW, BUILD, REVIEW and verification steps each require their own proposal and approval. Review authored tests independently before product implementation.
2. For the first service assertion, invoke the existing Lambda with `GET /users/{id}/profile-image` for P without a mapping. The unbound route should return 500 where `API-M3B-IMAGE-EMPTY` requires 200 and a quoted string. For the first browser assertion open the guarded profile as P. The placeholder should lack both tabs required by `ACCT-M3B-U1-TABS`. Record actual failures. A compile error or unavailable dependency leaves the behavior pending.
3. Use the [affected local gates](../build-plan/README.md#local-verification-commands) below from the root with the approved toolchain in later steps only. Declare restore caches, `bin/`, `obj/`, `node_modules/`, Angular cache, generated production environment and distribution outputs in their owning proposals.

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

Record command exits, xUnit and Jasmine totals, build warnings, bundle size, budget warnings and hook output. Confirm the negative build failed in prebuild for the missing URL. Reconcile each local observation at M7e, including five distinct Lambda successes, rejections, storage effects and actual browser evidence.

## Deployed observations

At M9a after M8e use the production browser, deployed API and an allowed tester network. Run applicable ledger cases against an isolated disposable account. Verify authorizer rejection without credentials for each Cognito operation before handler execution, and successful anonymous image lookup. Record the gateway and browser observations separately from synthetic claims and injected faults.

Save both names, reload and compare the private Cognito attributes. Upload the small PNG, read the private object and mapping through authorized inspection, and confirm the unsigned object is inaccessible. Fetch the signed GET without an account bearer and compare the PNG bytes and one-hour signing parameters. Repeat the upload with identical bytes and check its signed GET. Change the password, sign in with the new value and recheck identity. Record UTC, aliases, outcomes and redacted evidence under each ID. Keep unobserved checks pending. M9e owns comparison evidence and M9i reconciles deployed results.
