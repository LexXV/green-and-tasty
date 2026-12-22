# U0 — shared presentation and visual references

[U0.PLAN r1 approval](../build-progress.md#approved-u0plan-r1) · [Manifest](manifest.md) · [Case definitions](../acceptance-ledger.md#u0--shared-presentation-and-visual-references) · [Roadmap](../build-plan/README.md#delivery-sequence)

M1d.2 r3 and UI-BOOT.DISCOVER r2 passed. U0 establishes the design inputs and observation procedures. The 15 PNGs in `reference/` are supplied crops. Rendering, browser tests, deployed behavior and visual comparisons remain pending.

## Ownership and paths

Build each shared control with the first screen that needs it. The paths below describe future work. Each author proposes the actual files, fixture or test changes, commands and outputs for that step. Keep feature assertions with their owning milestone. Reuse the visual case IDs at M7e and M9e.

| Owner | Intended files and work |
|---|---|
| U0.PLAN | `docs/design/U0-plan.md`, `docs/design/manifest.md`, 15 unchanged reference copies and 23 definitions in `docs/acceptance-ledger.md`. The coordinator records approval and results in `docs/build-progress.md`. |
| M3a–b / U1 | `web/src/app/app.routes.ts`, `app.config.ts` and `app.html` in the same directory, account services in `web/src/app/core/`, header and dialog controls under `web/src/app/shared/` and account screens under `web/src/app/features/`. Introduce tokens in `web/src/styles.scss` as needed. |
| M3e / U2 | Home, menu and location components under `web/src/app/features/`. Share list loading, retry and image handling under `web/src/app/shared/`. |
| M3g / U0, U2 | After M3e and the manifest, install `web/public/favicon.ico` and `web/public/assets/` from the ZIP and the separate menu JPEG. Check the public copy rule in `web/angular.json`. Lock `@fontsource/poppins` in `web/package.json` and `web/package-lock.json`, include its license, and complete responsive styles in `web/src/styles.scss`. |
| M4a–e / U3, U4 | Table search, reservation cards and customer cart under `web/src/app/features/`. M4d owns item writes and M4e owns drawer actions and C1/C2. |
| M5a–e / U5, U6 | Invitation and personal guest controls, then reservation-card review under `web/src/app/features/`. M5c owns review and bonus preview, M5d removal and M5e combined submission. Introduce nested focus with the controls that use it. |

The independent plan review must check the manifest, case coverage, scope and omissions. This step only records documents and reference bytes. It has no runnable change or authored tests. Later component and HttpClient fixtures belong in separately approved `*.spec.ts` files with the relevant feature. Review authored tests before building the feature.

## Shared controls

Use the [presentation and asset rules](../build-plan/experience.md#5-shared-presentation-and-assets) across the public, account and invitation screens.

| Surface | Observable rules |
|---|---|
| Header | Use a white background, linked 112 × 38 px `logo_vegeterian.svg` on the left, active navigation in the center and account actions on the right. Use full-screen mobile navigation. |
| Type | Bundle Poppins with a sans-serif fallback. Use weight 400 for body, 500 for headings and 600 for actions. Use size/line height in px of 14/24 for body, 18/32 for cards, 26/40 for dialogs and 48/52 for the hero. |
| Actions and status | Use ink #232323 on white, #DADADA borders, a #0B5B29 to #0F7A37 primary gradient with white text, and green secondary outlines. Pair text with pale green success, amber Reserved or Sent, blue In Progress and red errors. Render USD to two decimals and local times in 24-hour format. |
| Discovery | Use a sage #D6E5D5 hero, 40% desktop text column and full-height cover photo. Use cream #F7F7EC behind lists with 52 px side margins. White cards have 24 px corners and a soft grey shadow. Fit four dishes or three locations per desktop row. Center dish photos in circles. |
| Narrow screens | Below 1024 px move results below the booking form. At 768 px and below stack the hero and locations, and use two dish columns. Stack staff filters and allow horizontal report scrolling. Verify both sides of each applicable breakpoint. |
| Overlays | Use rounded white dialogs on a dim backdrop. Fit the 800 px group dialog to the viewport and scroll it as a whole on short screens. Slide drawers from the right, with maximum widths of 640 px for accounts and 560 px for guests. Use 40 px horizontal padding, reduced to 16 px below 650 px. Center the customer cart title above round 96 px thumbnails. Keep Grand Total and the full-width action reachable while items scroll. |
| Feedback | Announce pending work and changed totals. Use independent discovery skeletons, labelled spinners for reservations and carts, and inline field errors. Disable repeat submission while pending. Retain the last server state on failure and preserve selections for retry. |

**Keyboard procedure.** Start on Sign In with the keyboard. Open the dialog, check that initial focus is inside it and cycle forward and backward across both ends with Tab and Shift+Tab. Keep the backdrop outside the focus cycle. Dismiss and verify focus returns to Sign In. Use visible focus rings and action/item names for icon controls. Operate cards, filters, calendars, ratings and seat arrows without a pointer. In M04 and M09 repeat the cycle in the nested confirmation. Escape dismisses only that confirmation and restores the parent trigger. If removal deletes the trigger, focus a valid remaining dialog control. Dismissing review restores its reservation-card button.

**Image procedure.** Load from root-relative `/assets/` paths in development. At M3g check the home WebP, menu JPEG, registration `vegetarian.jpg`, booking `book-a-table-image.jpg` and table-card Rustaveli image. Use `no-tables-avaliable.svg`, `empty-reservations.svg` and `empty-cart.png` for their empty states. For a missing URL and separately a failed fetch, use `img/dish.png`, `img/restaurant.png` or `img/avatar.png` from the manifest. Fail the fallback once and check that requests stop. Give decorative images empty alternative text. Use public catalog object URLs on deployment.

If artwork is unavailable, propose a declared, separately named SVG under `assets/placeholders/` with a sage field and centered role label. Use 1600 × 900 for hero, 800 × 600 for location and 512 × 512 for dish. Use circled initials for avatar, a labelled plate or table outline for empty states, text “Green & Tasty” within the brand bounds and 24 px control SVGs with 2 px strokes and accessible labels. Never put SVG bytes in a JPEG. Record use and keep the comparison pending.

## Routes and state

Follow [routes and overlays](../build-plan/experience.md#1-routes-navigation-and-overlays) and the [wire conventions](../build-plan/api-contract.md#reading-the-tables). URL-encode path values. Redact credentials and personal data from evidence. Check direct entry independently of menu visibility.

### Public discovery

- Anyone can enter `/main`. Root, an unknown path and the linked brand lead there. Render “Green by nature, Georgian by heart.” and “Seasonal bowls • Vegan friendly • Tbilisi” above the booking and menu actions. Link to `/tables` and `/menu`. Read `GET /dishes/popular` and `GET /locations` without credentials. From each 200 array show up to four dishes (`name`, `price`, `weight`, nullable `imageUrl`) and three locations (`address`, `totalCapacity`, `averageOccupancy`, nullable `imageUrl`). L and M show 3 and 1 tables. Hold one response, resolve the other, then reverse the order. The resolved list remains usable.
- Open `/menu?category=MainCourse&sort=PriceAscending` directly and reload. Both loads request `GET /dishes?dishType=MainCourse&sortBy=PriceAscending`. Show Grain Bowl at $15.00 then Roast Platter at $25.00. Unknown or absent category selects All dishes and omits `dishType`. Unknown or absent sort uses `PopularityDescending`. Allow popularity and price in both directions. When entered from a booking, preserve `preOrder=true`, `reservationId` and URL-encoded `reservationLabel` through filter changes and reload.
- A 200 empty array displays an empty list message. Separately fail a filtered read with 500, retain the applied filters, show a retry action and replay the same query. Replace the error only with the new outcome. Separate a missing detail (404) from a failed list. `GET /dishes/{id}` returns `description`, `calories`, `proteins`, `fats`, `carbohydrates` and `vitamins` alongside the card fields. The list spells `Fats` with a capital F. Display `On stop` and `Out of stock` as unavailable. Public browsing opens details. Allow a reserved diner to add an available dish.
- From the location card enter `/locations/:id`, read `GET /locations/{id}` and show `description`, `rating` out of five and the photo. The booking action passes `locationId` to `/tables`. The menu action opens the public menu.

### Account and invitation

| Entry | Contract and transition |
|---|---|
| Visitor | Offer Main page, Book a Table and Sign In. `/login` overlays home. Close to `/main`. `/signup` returns to sign-in after registration. Authenticated visits to either entry go to `/main`. |
| Account | `POST /signin` with `{email,password}` returns 200 `{message,idToken,accessToken}`. Store tokens in local `auth`. Use `Authorization: Bearer <idToken>` for Cognito, including owner management. `GET /me` returns 200 `{id,firstName,lastName,email,role}`. Store the profile under `user` and restore the account on reload. Use the access token in the change-password body. A wrong password (401) keeps login open. Show the five-minute retry time on lockout. |
| Signed in | C lands on `/main` with Reservations and a cart. W lands on `/waiter-reservations` with Menu and a notification bell. A lands on `/reports`. Show name, role, email, My Profile and Sign Out. Sign-out clears both keys, the cart indicator and active polling, ignores stale responses and returns home. `GET /users/{id}/profile-image` returns `{presignedUrl}` or the JSON string `"Profile image is not uploaded so far."`. Use the avatar fallback for the latter. |
| Direct account entry | Signed-out visits to `/profile`, `/reservations` or `/waiter-reservations` go to sign-in. From customer reservations redirect Waiter to the dashboard and other noncustomer roles home. Only Admin enters reports. `/waiter-pre-order` reads its reservation ID from navigation state, then tab `waiterPreOrderData` on reload. Without either input send zero order requests. |
| Fresh invitation | Keep `/join/:token` independent of account sign-in. Send no account credentials to `GET /guest/invites/{token}` or `POST /guest/sessions`. Show `InviterName`, `RestaurantName`, `LocationAddress`, `StartTime`, `EndTime`, `TableNumber` and `MaxGuestCount`. A nonblank name and `GroupReservationId` supply `{groupReservationId,guestName}`. Persist the returned `SessionId` and `SessionToken` with reservation details, guest name and draft under that invitation. |
| Restored invitation | Clear the prior visible name, cart and submission when the token changes. For a saved session, read `GET /guest/sessions/{guestSessionId}` first using its own bearer. Restore the strip, `name`, `items`, `total` and `isSubmitted`. Keep the same seat even at capacity. Drafts load `/menu` under that session path. Use the session bearer for menu, dish and submit requests. Successful submission replaces the menu with a final receipt on the same URL and a brand-only header. A new visitor to a full table sees the capacity message. |

See the [account contract](../build-plan/api-contract.md#accounts-and-profiles), [catalog](../build-plan/api-contract.md#dishes) and [invitation contract](../build-plan/api-contract.md#group-invitations-and-guest-carts).

### Customer drawer

Open the header cart over the current route as C. Join `GET /orders` to `GET /reservations` on `Order.reservationId = Reservation.id`. Keep dishes visible but submission disabled until `guestCount` is known. Show draft 0 and submitted 1 or 3 in separate groups. Hide order status 2 and reservation status 1. Refresh the green dot after edits when any visible order contains dishes. An empty drawer links to Reservations. Closing returns to the previous screen.

Read `reservationAddress`, `reservationTime` and `orderItems[].dish`, `quantity` and numeric `state`. Use booking instants for local display. Multiply quantity by `dish.price`. Show Pending for 0, Confirmed for 1 and Rejected for 2 (wire state Canceled). Minus stops at one in the customer drawer. Trash removes a line. Add dish preserves reservation context.

| Action | API effect |
|---|---|
| First add | `POST /orders` with `{reservationId,orderItems:[{dishId,quantity,state}]}` returns 201, status 0 and one waiter notice. A second create returns 400. If the notice fails after creation, read the order by reservation before retry. |
| Change | `PUT /orders/{reservationId}` with the complete `{orderItems}` returns 200 and resets states to Pending. Removing the last line uses `DELETE /orders/{reservationId}`. Confirm cancellation of an active submitted order in the cart. A cancelled order disappears from active reads. |
| C1, one seat | Submit Pre-Order calls `POST /orders/{reservationId}/submit` once. Expect 200 and status 3 with booking confirmation. Reopen through `POST /orders/{reservationId}/unsubmit` for status 0. Creation, editing and reopening require at least 30 minutes' notice. |
| C2, two or more seats | Each change already persists. Save Pre-Order shows `Your pre-order is saved.` and closes without a solo or combined submission. Omit the pictured guest count and review link. Keep group progress on the reservation card. |

### Owner review

For C on `/reservations`, show an outlined Group Pre-Order action beside Edit and Pre-order without a badge when `status=0` (Reserved) and `guestCount>=2`. Keep the card underneath the dialog. Use `locationAddress`, `startTime`, `endTime` and `guestCount` for its summary. On development builds only, `/reservations?demo` opens a fixture customer, clears the flag and supplies the Reserved card, empty cart and fixture responses. Deployed comparisons require the seeded production UI.

1. On each open read `GET /reservations/{reservationId}/guest-session-id` with C's ID token. The response `guestSessionId` is `owner-{G}`. Remove the owner prefix to derive G. Reopening retains one marker. Read the owner-authorized `GET /guest/groups/{groupReservationId}/sessions` and public `GET /guest/groups/{groupReservationId}/status`. Use current responses after reload.
2. Present You first, named guests next and numbered dashed Waiting seats last. Distinguish `currentParticipants` from `orderedCount` out of `maxCapacity`. Enable horizontal arrows when needed. In the snapshot, `owner` is separate. `participants` and top-level `total` include guests and their drafts. Show editable personal dishes in the Open state and read-only guest items. Sum active personal quantities once and only participants with `isSubmitted=true`. Show owner and eligible guest subtotals, pre-discount total, award and Grand Total. With a $27 owner, $36 submitted guest and $25 draft, guest snapshot total is $61 and the eligible total is $63.
3. For an eligible invitation, `GET /reservations/{reservationId}/invite-token` returns `{token}`. Copy the current app origin plus `/join/{token}`. A denied clipboard must leave a manually copyable URL. Never put the token into evidence.
4. Only confirmed removal calls `DELETE /guest/groups/{groupReservationId}/sessions/{guestSessionId}`. Disable duplicate confirmation. Replace the snapshot with the 200 response and refresh status. Free the seat and preserve capacity. A rejected removal retains the selection.
5. The status exposes `status` and `bonus.{state,tier,discountPercent,deadline}`. For full groups the latest qualifying time uses the owner's original order creation if active and guest submission times. At least 24 h before service earns `TenPercentDiscount` (10%). From 2 h inclusive to under 24 h earns `FreeDessert` (0%). Later completion earns neither. A full group with no times defaults to the discount. Incomplete Open groups preview the active cutoff until it passes. Follow [all UTC boundaries](../build-plan/acceptance.md#utc-bonus-boundaries). Display times locally, compute deadlines in UTC.
6. Disable submit when empty. A complete group sends once. A partial selection needs confirmation showing waiting and sending counts and any lost bonus. Confirm anyway calls `POST /guest/groups/{groupReservationId}/submit` with `{reservationId}` once. A 200 array lists guest quantities only and may be empty for an owner-only order. The transaction saves group Submitted and order status 3 with `groupBonusTier` and `discountPercent`. Remaining drafts cannot change. On reopen use `GET /orders/{reservationId}` and the saved award. Subtract submitted guest quantities from merged active lines to restore the personal breakdown. Show Sent to Restaurant and remove calendar and edit actions. A repeat fails with 400 `GroupReservationSubmitted` and preserves the order.

See the [reservation fields](../build-plan/api-contract.md#reservations), [order contract](../build-plan/api-contract.md#personal-orders-and-waiter-actions) and [consolidation fixture](../build-plan/acceptance.md#consolidation-and-the-saved-bill).

### Recovery

Apply [client error rules](../build-plan/api-contract.md#client-error-rules) for the actor, operation and state. A 400 can contain `error`, field `errors` or `{message,errorCode}`. Show validation at the field or affected action. `GuestLimitExceeded` means full. `OwnerSessionNotDeletable` preserves the owner. For an invite, `GroupReservationExpired`, `GroupReservationSubmitted` and `GuestSessionExpired` lead to closed-invitation recovery with owner guidance. Expired links use `/guest-pre-order-expired`. Handle 404 or 410 as expired on invite lookup.

Route expired account credentials to sign-in. A session 401 asks the diner to reopen the invitation. Show permission errors for 403. Order detail 404 means no active order and bypasses a global error toast. For other missing resources show the affected item. Preserve input on 409. On transport, 500 or 503 errors keep the last confirmed state, filters and saved session. Offer retry. After an uncertain mutation, first reread the affected cart, order or group snapshot and status. Show success only when confirmed.

## Comparison procedures

Use [separate fixture copies](../build-plan/acceptance.md#seed-records-and-relationships) for alternatives and destructive actions. Freeze local time at `2030-01-07T10:00:00Z` unless overridden. Locally, D is `2030-01-10`. On deployment, capture the UTC date at run start and set D to that date plus three days. Record the resolved UTC instants and use the specified running-clock margins. In both environments, S is 17:00 UTC on D and the stay lasts 90 minutes. Use separate profiles for C, W, A and each guest. Read the [native crop bounds and source files](manifest.md#comparison-states) with this table.

| ID | Setup and observation |
|---|---|
| C1 | On one-seat R1 at T1, show one Spring Salad at $12.00 and Submit Pre-Order. Repeat with enough items to scroll. Verify the reachable footer and 640 px maximum width. |
| C2 | On R at T4 with at least two seats, change one quantity, save and reopen to check persistence. Include the shadow in the 654 px crop. |
| M00 | On Reserved R, check the plain action and open the dialog over its card. Capture the page and backdrop. |
| M01 | Use three seats, C with one salad and one bowl, J with three submitted salads and one unclaimed seat. Expect 2 of 3, $27.00 plus $36.00, one Waiting and incomplete progress. |
| M02 | Expand both M01 rows. Only C's quantities are editable. Verify separate subtotals and $63.00 eligible. |
| M03 | From a fresh M01 remove J after confirmation. Expect capacity three, two Waiting, one ordered, $27.00 and refreshed bonus progress. |
| M03b | Copy the invite and observe Link copied. Independently deny clipboard permission. Show a manual copy option without a false success. |
| M04 | In one M01 copy choose Keep. Send zero requests and restore focus. In a separate copy confirm removal. Send one DELETE and restore focus within review. |
| M05 | Complete a separate two-seat booking at least 24 h early. One $12 owner salad and two $12 guest salads give $36.00, 10% earned and $32.40 due. |
| M06 | Give C one salad on R with no joined guests. Expect No guest has joined yet, two Waiting and $12.00. |
| M07 | Leave C empty on R with J's submitted $36 selection. Show Add my dishes and allow partial submission. On an independent empty copy disable submit. |
| M08 | Use the [isolated 12-seat fixture](../build-plan/acceptance.md#large-group-visual-fixture) at least 48 h ahead. C and six named guests each order one salad. Expect seven ordered and five Waiting. Scroll to the last seat and back to You. |
| M09 | Submit M01. Show one waiting, two selections and lost reward. Wait for guests sends nothing and keeps the group Open. On another copy Confirm anyway submits once, with $63.00 eligible and no award. |
| M10 | On a fresh Open copy of R, C saves one salad and one bowl, J submits three salads and K submits four salads and one platter. Locally, create C's order at S minus 28 hours and submit J's and K's selections at S minus 27 and 26 hours respectively. On deployment, make these selections and submit the group on the run's UTC date (D minus three days). In both environments, C submits the group once, closes review and reopens it. Check eight merged salads, $136.00 less $13.60, $122.40 due, saved award and read-only breakdown. |
| M11 | Use all three ordered seats with the latest qualifying time S minus 1 h 59 min. Expect Missed and no award. The missed deadline alone does not disable submission. |

Keep the functional L catalog (salad $12, bowl $15, platter $25, ice $5, all 100 g) separate from the [visual catalog](../build-plan/experience.md#install-assets-or-explicit-placeholders). For that visual catalog only, use Spring Salad $12.00 / 430 g, Avocado Pine Nut Bowl $14.50 / 380 g, Fresh Strawberry Mint Salad $11.00 / 350 g and Roasted Sweet Potato & Lentil Salad $13.00 / 400 g. Keep the special M08 table out of both the ordinary four-table seed and the visual dish inventory.

## Verification

**Plan checks.** Match all 15 copies to the supplied PNG names, hashes and native sizes. Check the ZIP inventory and separate JPEG, pending font and Figma evidence, relative links and all 23 unique ledger definitions. Preserve earlier results. Record only documentation and reference changes. A separate proposal covers independent plan review.

**Future local gates.** Use the [scaffold browser procedure](../build-plan/scaffold.md#5-prove-the-scaffold-locally) from the root with the approved toolchain. The missing URL must fail in prebuild. Record command exits, hook outcomes, Jasmine totals, bundle size and warnings. These commands do not run during U0.PLAN.

```bash
set -euo pipefail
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

At M3g open `/main` and directly load and reload the filtered menu. Inspect the built brand, cover type and path, Poppins weights, license and fallback requests. At [M7e](../build-plan/README.md#m7-reporting-and-local-integration) reconcile each local fixture and procedure with its ledger ID. Keep component, Lambda and stage evidence separate.

**M9e deployed comparison.** After M3g, M9c and design evidence, use the seeded production build. Capture home, table search, carts and all 15 states at 1440 × 900 and 390 × 844 CSS px. Add C1 at 1280 × 1013. Also use desktop viewports large enough for each native region. Preserve a full capture and separate natural-scale crop, including indicated shadows or backdrop. Record date, route without secrets, case, fixture, browser version, browser timezone, CSS viewport, device scale, export scale if verified, crop origin and bounds, native dimensions and SHA-256. Prefer UTC for repeatability. Derive each expected display time from the resolved UTC instant and the recorded browser timezone, using the offset in effect at that instant. For example, `2030-01-10T17:00:00Z` displays as 17:00 in UTC and 12:00 in America/New_York. Keep booking and reward cutoffs in UTC.

Record action reachability and scrolling at every viewport. Compare layout, typography, imagery, behavior and keyboard access separately. Preserve mobile results even when only desktop references exist. Keep scale-dependent conclusions pending where export scale is unverified. Link observations at [M9e](../build-plan/README.md#m9-deployed-acceptance-and-handoff) and reconcile outstanding results at M9i. Explicit developer acceptance is required for visual differences. Component passes and placeholders alone cannot establish parity.
