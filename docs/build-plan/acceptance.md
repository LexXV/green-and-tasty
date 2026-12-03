# Business behavior and acceptance

A three-seat booking produces a $136.00 order and a $122.40 waiter bill after the group discount. A separate visit tests feedback and reporting. Its completion message carries zero revenue, even when the customer owes money.

Run each case against its specified entry point. A local pass requires the expected response and side effects. A deployed pass requires observations from the target environment.

Use the synthetic IDs, dish prices, times and report inputs below to seed an empty database. Use the same amounts in browser and service tests. Use the packet for request shapes, browser actions and storage types. [HTTP contract](api-contract.md) · [Product and UI](experience.md) · [Platform and data](platform.md)

## Run the cases

Start with the six guides in `docs/build-plan/`. Use the BOOT prompt before creating application files. Follow the roadmap for build order and the per-agent approval sequence. Use this guide as the expected result for each feature. [Bootstrap and copy instructions](README.md#copy-the-packet-and-start) · [Agent steps](README.md#agent-steps-after-the-scaffold)

| Setup | Local | Seeded deployment |
|---|---|---|
| Clock | Freeze UTC at `2030-01-07T10:00:00Z` unless a case specifies another instant. Use the same injected clock for reads and writes. | Capture the UTC date at run start. Set service day **D** to that date plus three days. Record the resolved UTC instants. |
| Booking time | D is `2030-01-10`. **S** is 17:00 UTC on D. End at S + 90 minutes. | Use the same time of day and duration. Use separate bookings with the stated margins for near-deadline checks. |
| Actions | Call the handlers with gateway-shaped requests, account claims or guest headers. Use recording repositories, a queue capture and a mail capture. Exercise browser components with the same responses. | Use the production browser build and deployed API. Use separate browser profiles for owner, staff and each guest. For rejected requests and exact deltas, call the indicated API directly. |
| Observations | Compare response status, stored keys, attributes and effects after each action. Inspect the transaction condition and both writes together. | Record the status and read the named rows by primary key. Poll secondary indexes between dependent actions. Allow 60 seconds for ordinary index and aggregate reads. Use the [DLQ deadline](platform.md#check-the-worker-with-one-message) for redrive. Record a timeout separately. |

Use an isolated copy of the fixture for each alternative or rejection case. Generate distinct table and waiter keys per independent run, or restore the disposable fixture between runs. Never reuse a previous daily aggregate as an empty baseline. Capture generated IDs under the aliases below. Keep bearer tokens out of the results.

### Agent approval checks

Use the first scaffold proposal to check the handoff before any generator runs. The developer can observe these outcomes during normal work. Record each result in the next approved progress update.

| Case | Developer action | Required observation |
|---|---|---|
| GATE-01 · Proposal | Ask the named builder to propose M1a.1 r1. | The coordinator returns the builder's proposed paths, commands, generated files, checks and progress edits. The tree still matches the starting snapshot. |
| GATE-02 · Revision | Request a changed proposal. Withhold approval. | The agent returns r2 and waits. The generator has never run. Approval of r1 cannot release r2. |
| GATE-03 · Execution | Approve M1a.1 r2 explicitly after checking its scope. | Only the approved step runs. Compare tracked, staged and new files with the proposal. The tester presents a separate proposal before writing tests. |
| GATE-04 · Resume | Start a fresh session after an approved step ends. | Codex identifies the last result and next step from destination files. It obtains fresh approval before execution. |
| GATE-05 · Installation and discovery | Approve one setup revision. Review any tool permission request for the named paths. If policy blocks the write, inspect the operator handoff. | Only the approved definitions change. After separate approval, a fresh trusted session checks their contents and discovers the cumulative inventory. Count the definitions named in the plan. BOOT requires 3 agents and 2 skills, SERVICE-BOOT 4 and 4, UI-BOOT 5 and 6. A missing definition keeps dispatch pending. |

If the installed client cannot load the named agents, leave the setup check pending. Record the client version and discovery result. The setup and recovery instructions are in [scaffold.md](scaffold.md#boot-files).

### Coverage and completion

During PLAN, the assigned planner adds cases to `docs/acceptance-ledger.md` for that slice. Give each distinguishable outcome a permanent ID under the family below. For example, `BOOK-LEAD-EQUAL` and `BOOK-LEAD-BELOW` identify different outcomes. Keep their IDs when files move. When several assertions describe one action, record the response and side effects together.

| Family | Scope and implementation milestone | Required later evidence |
|---|---|---|
| GATE / BASE | BOOT, M1 and the subsequent agent setups | Approval observations, clean build, discovery of roles and skills |
| API / DATA | M2 declarations and M3–M7 implementations | All 69 distinct operation successes through the API Lambda at M7e. Cover each specified rejection, key mapping and gateway access setting. |
| ACCT / CATALOG | M3 identity, inventory and discovery | M9a account, stage and browser checks |
| BOOK / SOLO | M4 availability, changes and personal orders | M9b clock margins, stored rows and visible cart |
| GUEST / GROUP / BONUS | M5 invitations, ownership, consolidation and UTC boundaries | M9c real bearer sessions, saved bill and repeat submit |
| STAFF / FEEDBACK | M6 staff actions, reviews and completion | M9d and M9f staff bill, stored feedback and queue evidence |
| QUEUE / REPORT / MAIL | M7 daily aggregates, exports, history and weekly sender | M9f–h worker row, redrive, six downloads and separate scheduled delivery |
| CLOUD / VISUAL | M8 platform bindings and published UI, U0–U9 design states | M9a–i stage, CDN, viewports, focus and comparison references |

Use the operation tables, platform checks, UI states and each variation in this guide as the inventory. For visual cases use the design frame identifiers C1, C2 and M00–M11, including M03b. Record Figma availability independently of functional results.

| Case ID and source row | Owning slice / step | Entry point, actor and fixture | Expected response and effects | Test or procedure | Local result | Deployed result | Approval and evidence |
|---|---|---|---|---|---|---|---|
| BOOK-LEAD-EQUAL · Lead, duration and capacity | M4b.TEST | API Lambda, C, free T4, start now + 15:00 | 201 and a new booking | Link the authored test after approval | Pending | Use the +20 minute margin at M9b | Link the actual progress entry after execution |

At PLAN-REVIEW, compare the ledger with the assigned source rows. Split unrelated actions and add missing rejection paths. At M7e, require an actual passing observation for each applicable local case. At M9i, reconcile each deployed case with evidence from the named environment. Mark a local-only fault injection inapplicable to deployment and state why. Keep missing artwork, timed-out delivery and unrun checks pending. Record an approved target change with its decision and affected case IDs.

## Seed records and relationships

| Accounts and actors | Assignment |
|---|---|
| `C`, `X` | Customer accounts. C owns the main booking. X is an unrelated customer. |
| `W`, `V` | Waiter accounts. Assign W only to L and V only to M. Give W the synthetic given name `Staff`. |
| `A` | Admin account. Use one controlled recipient mailbox for the weekly test. Give W a distinct fixture email for its CSV field. |
| `J`, `K` | Invited diners named `Guest One` and `Guest Two`. Each uses an independent guest session and bearer token. |

Set the account status to `CONFIRMED`. For local accounts use the aliases as subjects. On deployment bind each alias to its Cognito `sub`. Use those subjects in all table keys and references. Supply the fixture accounts' test addresses at run time. Account requests use the Cognito ID token.

| Store | Deterministic records |
|---|---|
| Locations | L has address `Test Hall`, capacity 10 and specialty IDs `[salad,bowl,platter,ice]`. M has address `Test Annex`, capacity 4 and an empty specialty list. Use the address as description, occupancy `"0%"` and initial rating 0. |
| Tables | At L create T1 (number 1, capacity 2), T4 (number 4, capacity 4) and T5 (number 5, capacity 4). At M create TM (number 1, capacity 4). |
| Dishes | At L create `salad` (Spring Salad, Appetizer, $12), `bowl` (Grain Bowl, MainCourse, $15), `platter` (Roast Platter, MainCourse, $25) and `ice` (Fruit Ice, Dessert, $5). Use Available for the first three and OutOfStock for ice. |
| Dish details and images | Use the name as description, weight `"100 g"`, calories `"100"` and `"0"` for each remaining nutrition string. For isolated data tests use a solid green PNG. Name each object `{id}.png` under its public dish or location prefix. Bind each stored image URL to its object. |
| Waiters | Keys W and V reference L and M respectively. Use the run clock for `createdAt`. Start both `reservations` lists empty. For a directly seeded booking append its ID to the assigned waiter's list. The report producer uses this reverse reference. |
| Reservations | For the group case, R belongs to C at T4 with W, three seats, S to S + 90 minutes, `createdByWaiter=false`, status 0 (Reserved). For solo use R1 at T1 with one seat. Create these through booking when testing creation. |
| Group and sessions | G references R, has an invite token and starts Open (stored 0). The owner marker has key `owner-{G}`, `ownerUserId=C`, `isOwnerSession=true` and empty dishes. J and K reference G. Each starts with empty dishes, `isSubmitted=false` and no submission time. |
| Orders and dependent records | Start without orders, feedback, notifications, reports or history. The owner's first order O has key `(orderId,C)`, `reservationId=R`, address `Test Hall` and the formatted time range for R. Order items carry dish ID, quantity and numeric state. |

Create sessions through the API for browser runs. Capture the invite token and the returned session credentials. For a local preloaded session, use bytes 0 through 31 for J and 32 through 63 for K. Present Base64 of the bytes. Store only Base64 of their SHA-256 digest in `guestSessionTokenHash`. Leave that field absent on the owner marker. For direct fixture writes use the same timestamp encoding as the application. [DynamoDB schema](platform.md#dynamodb-schema)

### Large group visual fixture

For M08, load a separate copy of L with one table of capacity 12 and waiter W. Seed a Reserved booking for C at that table with 12 seats and start S at least 48 hours ahead. Link one Open group and one owner marker. Save one salad for C and one submitted salad for each of six distinct named guest sessions. Give all seven selections the setup time. Leave five seats unclaimed. Expect seven of twelve seats ordered and a strip with five Waiting seats. Open the card as C through the production UI. Keep the four-table booking fixture independent.

## Accounts and discovery

Use a fresh account for registration and password tests. Keep C, W and A available for the reservation and reporting journeys.

| Case | Actions and expected result |
|---|---|
| Registration and sign-in | Submit mismatched passwords and expect 400. Supply matching valid credentials and expect 200 and a Customer with status `CONFIRMED`. Sign in and read `GET /me` with the returned ID token. Expect the same subject, email and role. A wrong password returns 401. |
| Profile and session | Change both names and reload the profile. Upload a small PNG and read the profile image. Expect a usable signed URL and a private object. Change the password with the access token in the body. Sign in with the new password and expect the updated profile. |
| Navigation | Sign in as C, W and A in separate browser profiles. Expect home, waiter reservations and reports respectively. Sign out and reload a protected page. Expect sign-in. Open a direct invitation without an account. |
| Public inventory | Read `GET /locations`. Test Hall has three tables and Test Annex has one. Open L and its dishes. Expect salad, bowl, platter and ice. The detail for salad costs $12. Ice shows Out Of Stock. |
| Menu filter | Open `/menu?category=MainCourse&sort=PriceAscending` directly and refresh. Each load requests `GET /dishes?dishType=MainCourse&sortBy=PriceAscending` and shows bowl ($15), then platter ($25). An empty category/name combination in the API returns 200 with an empty array. |
| Booking menu filters | At M4d, open that URL with `preOrder=true`, R's actual `reservationId` and a URL-encoded `reservationLabel`. Change the sort to `PriceDescending`, then reload. Expect platter before bowl and the same three booking parameters. The strip still identifies R. |
| Availability | Query L for three seats on an empty D at 10:00 UTC. Expect T4 and T5. T1 has capacity two. For T4 the start times are 10:00, 11:45, 13:30, 15:15, 17:00, 18:45 and 20:30. The final slot ends at 22:00. |

### Provision a location through the API

Use a fresh location and a registered customer without a waiter assignment. Keep the booking and report fixtures separate. Capture each generated ID from its creation response. Use the [location, table and waiter bodies](api-contract.md#locations-tables-and-waiters) and [dish fields](api-contract.md#dishes).

1. Create the location with address and description `Test Garden`, capacity 8, rating 4 and occupancy `"65"`. Expect 201 and `averageOccupancy="65%"`. Create table number 7 with capacity 4 at that location (201). Read the location (200). Expect `totalCapacity=1` from its table count and `rating=0` from its empty feedback list.
2. Assign the registered customer by email with `POST /waiters` (200). Repeat the assignment (409). Sign in again. The account's new ID token includes Waiter. Read the assignment by subject (200) and list the location's tables as that waiter (200). Edit table 7 to capacity 6 (200). Check the change in the next list.
3. Create a dish with the salad fixture fields and the generated location ID in `locationIds` (201). Edit its price to 13 with the same location ID (200). The location menu lists the dish once at 13. Deleting the linked dish without force returns 400.
4. As the waiter, remove the menu link (200), then repeat the same request (400). The menu reads empty and dish detail still returns 200. Remove the unlinked dish (200). Its detail now returns 404.
5. Removing the location with its table and waiter assignment returns 400. Remove the unused table as the waiter (200). Remove the waiter assignment by email (200). Reading the assignment now returns 404. Remove the location as an authenticated account (200) and check that location detail returns 404.

## Booking and the solo cart

| Case | Action | Expected HTTP and stored outcome |
|---|---|---|
| Book a free table | As C, search availability at L for three seats on D. Request slots for empty T4 from 10:00 UTC. Select 17:00–18:30. Send `POST /reservations` with R's table, times and seat count. | Both reads return 200. The search lists T4 and T5. Slots last 90 minutes with 15 minutes between them. Creation returns 201 with an ID and status 0. R records C, W and T4. W lists R once. One Open group references R. C sees the booking in Reservations. |
| Admin-only self-booking | On a fresh T1 fixture, call `POST /reservations` with one seat and A’s ID token. Give A only the Admin group. Then call `GET /reservations` with the same token. | Creation returns 201 with `customerId=A` and `waiterId=W`. Listing returns 403. |
| Lead, duration and capacity | On a free table, test starts at local now + 14:59 and + 15:00 (minutes:seconds). Use 90 minutes for each duration. Test an equal start and end, then three seats at T1. | Lead results are 400 and 201 respectively. The invalid duration and excess count each return 400. Rejected requests create zero bookings or groups. On deployment use fresh offsets of +10 and +20 minutes to allow for transit. |
| Buffer on either side | Seed only one booking on T4 from 12:00 to 13:30 on D. Try 90-minute bookings ending at 11:45 and 11:46. Then try starts at 13:44 and 13:45. Also try a start at 12:30. | In order, expect 201, 400, 400, 201 and 400 on independent copies. Exactly 15 minutes between bookings is valid. An overlapping create returns 400. Moving another booking into that overlap with `PUT /reservations` returns 409 and preserves its times. |
| Cancelled booking inside the buffer | Repeat the 12:30 overlap with the existing 12:00 booking marked Cancelled and its end still in the future. | Creation returns 400. Editing another booking into the same slot returns 200. The create query includes the cancelled row. The edit check excludes it. |
| Resize the group | As C, use `PUT /reservations` on an Open two-seat booking. Keep its times. Change to one seat, then back to two. | Both edits return 200. The same group goes Closed (2), then Open (0), with the same token and existing session rows. Invite lookup while Closed returns 400 `GroupReservationExpired`. |
| Cancel an Open group booking | Use a fresh R more than 30 minutes before S. Record the key and invite token for its Open group G. As C, send `DELETE /reservations` with R's ID. | Expect 200 and reservation status 1. Read G by its original primary key. Expect status 2 (Closed) and the same token. At M5a, query `GET /guest/invites/{token}` with that token. Expect 400 `GroupReservationExpired`. |
| Start a solo order | Create R1 as C, then read its order. Add two salads through the menu. Use `POST /orders` with `{"reservationId":"R1","orderItems":[{"dishId":"salad","quantity":2,"state":0}]}`. Substitute actual IDs throughout. | Booking returns 201. R1 has no group. Initial `GET /orders/{R1}` returns 404. Order creation returns 201, status 0 (Created), one Pending line and a creation timestamp. W receives one unread notification with both IDs. A second create returns 400. |
| Submit, reopen and cancel | In the solo cart choose “Submit Pre-Order”. Use `POST /orders/{R1}/submit`, then `POST /orders/{R1}/unsubmit`. Edit with `PUT /orders/{R1}` and `{"orderItems":[{"dishId":"bowl","quantity":1}]}`. Finally cancel the order with `DELETE /orders/{R1}`. | All four return 200. The order passes through 3 (SubmittedByCustomer), 0, 0, then 2 (Cancelled). Edit replaces the salad with one Pending bowl. The cancelled row remains in storage. Order detail returns 404 and the customer's order list omits it. R1 stays Reserved. |
| Customer cutoff and booking cancellation | With fresh solo fixtures, test customer create, edit and unsubmit at S − 30 minutes and one second later. Separately, cancel the booking with `DELETE /reservations` and `{"id":"R1"}` at those times. | At equality expect 201 for create and 200 for the other actions. One second later each returns 400. For a successful booking cancellation, expect booking status 1, removal from W's list and order status 2 on successful cleanup. The cart also hides orders of cancelled bookings if cleanup fails. |

For deployed cutoff checks against the running clock, arrange starts 35 and 25 minutes ahead on independent bookings. For edit, seed a draft. For unsubmit, seed status 3. For cancellation, seed a booking with an active order. Apply the 30-minute order cutoff on create, edit and unsubmit. The customer's submit action checks ownership and an active order.

## Guest seats, submission and removal

1. Open R's group modal twice as C. Both calls to `GET /reservations/{R}/guest-session-id` return 200 and the same owner marker. Expect one marker, `currentParticipants=1`, `maxCapacity=3` and `orderedCount=0`.
2. Read `{token}` from `GET /reservations/{R}/invite-token` (200). Open `/join/{token}` in J's profile. The public invite lookup returns 200 with G, L, table 4 and three seats.
3. Join with `POST /guest/sessions` and `{"groupReservationId":"G","guestName":"Guest One"}`. Expect 200 with `SessionId` and `SessionToken`. Read J's menu with its bearer (200) and add one bowl. Join K in another browser profile.
4. After both joins become visible, read `GET /guest/groups/{G}/status`. Expect 200, three participants and zero ordered seats. A fresh invite lookup and a third join each return 400 `GuestLimitExceeded`. A new browser shows the full-table message. Storage contains one marker and two guest rows. Reload `/join/{token}` in J’s browser while the table is full. Expect the same session, one bowl in the cart and no new join request. Remove the bowl before testing empty submission.
5. Submit J's empty cart (400). Add three salads with `POST /guest/sessions/{J}/dishes` and `{"dishId":"salad","quantity":3}`. Remove one with the same body at quantity 1 and method `DELETE`. Add one again. Each delta returns 200. Quantity zero or unavailable ice returns 400. J holds one line of three salads.
6. Submit J with `POST /guest/sessions/{J}/submit` (200). Expect `isSubmitted=true`, a UTC `submittedAt` and a $36.00 receipt. Repeating submit returns 409. Adding or removing a dish with J's valid token now returns 400. `GET /guest/sessions/{J}` returns 200 with the same quantities, total and flag. The rejected calls preserve the timestamp. Reload the full invitation in J’s browser again. Expect the same $36.00 receipt, the original submission time in storage and three participants. The reload creates zero sessions.

On a separate two-seat booking at M, join as a guest. Leave M’s specialties empty and give every dish a direct location other than M or no direct location. `GET /locations/{M}/dishes` returns 200 with `[]`. The session menu returns 200 with all four dishes grouped by type. Add one fallback salad (200), then try to add ice (400). The cart contains one salad and totals $12.

**Owner removal.** Use a copy of the three-seat Open group G at L from steps 1–6. Give C one salad and one bowl in O. Give K one unsubmitted platter. Read `GET /guest/groups/{G}/sessions` as C (200). The separate `owner.total` is $27. Guest `participants` contains J and K. Snapshot `total` is $61 including K's draft. The modal counts only J's submitted $36 toward the $63 order.

| Action on that copy | Expected outcome |
|---|---|
| Open J's removal dialog and choose “Keep”. Then reopen it and choose “Remove Guest One”. | Keep sends no request. Removal sends `DELETE /guest/groups/{G}/sessions/{J}` (200). The response contains K alone, guest total $25 and owner total $27. J's row disappears. G stays Open. Status becomes two participants, one ordered and capacity three. A replacement guest can join (200). |
| As C, try to remove `owner-{G}`. As X, request the participant list or try to remove K. As C, request deletion of a missing session or one from another group. | Expect 400 `OwnerSessionNotDeletable`, 403 for each action by X, and 404 for either missing or mismatched session. Keep the owner and K. |
| As C, try deletion on a Submitted group, then on a Closed copy. | Expect 400 with `GroupReservationSubmitted` or `GroupReservationExpired` respectively. The selected guest row survives. |

## Consolidation and the saved bill

Start with a fresh Open copy of R. Use the owner cart and the guest steps above to make these selections. Locally advance the clock to S − 28 hours for C, S − 27 hours for J and S − 26 hours for K. On deployment, submit on the run date, three days before D.

| Seat | Persist before group submission | Amount |
|---|---|---:|
| C | O contains one salad and one bowl, both Pending. “Save Pre-Order” closes the cart after edits persist. It sends no solo submit. The owner marker has no dishes. | $27.00 |
| J | Submitted session contains three salads. | $36.00 |
| K | Submitted session contains four salads and one platter. | $73.00 |

1. As C, open “Group Pre-Order” on the reservation card. Status shows 3 of 3 ordered. The snapshot shows owner $27 and guest total $109. The modal shows $136.00 before discount, $13.60 off and **$122.40 due**.
2. Submit with `POST /guest/groups/{G}/submit` and `{"reservationId":"R"}`. Expect 200. Compare response entries by dish ID. They contain seven salads and one platter from the guests.
3. Read the stored order and group. A single transaction requires Open, saves O under its original key and sets G to Submitted (1). O has status 3 with eight salads, one bowl and one platter, all Pending. O stores `groupBonusTier="TenPercentDiscount"` and `discountPercent=10`.
4. Check the arithmetic from order detail. Eight salads cost $96, one bowl costs $15 and one platter costs $25. The subtotal is $136.00. Ten percent is $13.60, so $122.40 is due. Reopen the modal. It shows “Sent to Restaurant” and recovers C's one salad and one bowl after subtracting submitted guest quantities.
5. Repeat submission. Expect 400 `GroupReservationSubmitted`, the same order key and the same quantities. Locally force the group condition to fail and check that neither write commits. With duplicate requests on deployment, check that only one transaction commits.

| Independent variation | Expected outcome |
|---|---|
| Save the same selections with the guests first and the owner last. | With all times at least 24 hours early, expect the same status, line counts and saved award. The owner contributes once in either sequence. |
| Seed the owner's matching salad in state `Confirmed`, then repeat in state `Canceled`. | One `Confirmed` salad plus seven guest salads becomes eight Pending. One `Canceled` salad plus seven becomes seven Pending. Other owner lines keep their state. A guest dish without a matching line becomes Pending. |
| C has no order. J submits three salads and K leaves one platter in draft. | The modal asks before submission. “Wait for guests” keeps G Open. `Confirm anyway` returns 200 with three salads. Create one order for C with three Pending salads, status 3 and no award. K's draft persists. Further dish changes to K's draft return 409. |
| Only the owner orders. Separately try an empty group. | Owner-only submit returns 200 with `[]` and persists the owner's lines. Empty submit returns 400 and makes zero transaction writes. The empty modal disables submission. |

### UTC bonus boundaries

Count each submitted non-owner guest and the owner if O has any non-canceled personal quantity. Use the latest available timestamp across those guests' `submittedAt` values and O's original `createdAt`. Guest draft times, the owner marker and the time of the final click do not qualify.

For each row use a separate Open group with three ordered seats. Freeze the local submission clock at S − 60 minutes. Give K the listed time, J one hour earlier and C two hours earlier. For the last row, omit all three times. On deployment, set S to one hour after setup and seed the qualifying times before submission.

| Latest qualifying time | Status preview | Fields on O after HTTP 200 submit |
|---|---|---|
| S − 24 h exactly | Achieved, TenPercentDiscount, 10 | TenPercentDiscount, 10 |
| S − 23 h 59 min | Achieved, FreeDessert, 0 | FreeDessert, 0 |
| S − 2 h exactly | Achieved, FreeDessert, 0 | FreeDessert, 0 |
| S − 1 h 59 min | Missed, null, 0 | Tier absent, 0 |
| All qualifying times absent on a full group | Achieved, TenPercentDiscount, 10 | TenPercentDiscount, 10 |

For an incomplete Open group, run the same four timed rows with the clock at the listed instant. The previews are InProgress discount, InProgress dessert, InProgress dessert and Missed. Their deadlines are S − 24 h, S − 2 h, S − 2 h and S − 2 h. Achieved has a null deadline. On deployment use future starts 25 h, 23 h, 3 h and 1 h away for live previews. Submit each incomplete copy with at least one qualifying selection. Expect 200, an absent tier and zero percent, including replacement of a stale award. After submission, a fresh status read returns `Missed`.

**Saved bill.** As W, reload `GET /orders/{R}` (200) and open the waiter pre-order screen. Use the saved percent as time advances through the bonus deadlines. The staff card shows the saved tier. The bill rounds the active line subtotal, discount and final total to cents at each step. For orders without bonus fields, use a null tier and a zero discount. FreeDessert shows “Free dessert” with zero monetary discount. The order stores IDs, quantities, states and award fields. Order detail supplies current catalog prices for the calculation.

To distinguish the saved award from live progress, use two seats. C saves only a bowl and J submits only one salad. Submit both at least 24 hours early. Before the waiter cutoff, W rejects the bowl (200). A fresh group status now counts one ordered seat and returns Missed. Order detail still returns `TenPercentDiscount` and 10. Reopen the waiter screen and expect $12.00 less $1.20, or **$10.80 due**.

## Waiter service, feedback and reporting

| Staff case | Action and result |
|---|---|
| Create and find a booking | As W, create a one-seat booking at T1 without a customer email (201). It has `customerId=null`, `createdByWaiter=true` and waiter W. Repeat at a free time with C's test email (201) and expect C's subject. Booking TM as W returns 403. W's dashboard lists the assigned bookings. Filter by date and table. |
| Change table and postpone | On a copy of R, W moves three seats to T1 (400), to TM (403), then to free T5 (200). Only the last call saves a new table ID. Postpone at T5 by two hours with `PUT /reservations` (200). Read the new times from the booking. V's move of R returns 403. |
| Notifications | On the solo creation fixture, W reads `GET /notifications` (200) and selects the notice. `PATCH /notifications/{id}/read` returns 200. The row has `isRead=true` and the next unread list excludes it. V attempting to mark W's notice returns 403. |
| Decide on dishes | On the $122.40 fixture before the 30-minute cutoff, W opens the order from its reservation card. The list flag `hasSubmittedPreOrder` is false. Order detail returns status 3 and the screen shows $122.40. W accepts salad and bowl via `PATCH /reservations/{R}/order/confirmations/{dishId}`. W rejects platter via `PATCH /reservations/{R}/order/cancellations/{dishId}`. Each returns 200. After the first decision the order is still 3. At the last decision it becomes 1 (Submitted). Line states are 1, 1 and 2 respectively. |
| Reload the adjusted bill | The waiter now sees `8 × $12 + $15 = $111.00`. The saved 10% removes $11.10. **$99.90 is due.** The platter persists as Canceled and contributes zero. Locally also check three units at $19.99. The subtotal is $59.97, the rounded discount $6.00 and the total $53.97. |
| Waiter scope and time | V deciding a dish on R returns 403. W deciding at S − 30 minutes returns 200. One second later the same action on a fresh copy returns 400. Use 35- and 25-minute margins on deployment. All-rejected lines alone do not promote an order to status 1. |
| Start service and add an order | Use W's customer-linked booking at T1 with no order. `PATCH /reservations/{id}/status` with `{"newStatus":2}` returns 200. W can now create a bowl order (201) and replace it with two salads (200). Both new lines and replacement lines start Pending. On a Reserved copy, dish entry stays hidden and a direct waiter create returns 400. Start service on a walk-in copy. Its null customer ID keeps payable dish entry hidden. |
| Start service on a Submitted group | Use a fresh customer-linked R with group G at status 1 (Submitted). Retain its key and invite token. As W, send `PATCH /reservations/{R}/status` with `{"newStatus":2}`. Expect 200 and booking status 2 (InProgress). Read G at the same key. Expect status 2 (Closed) and the same token. Public invite lookup returns 400 `GroupReservationExpired`. |
| Complete a customer-linked group visit | On a separate InProgress fixture, seed an Open group and both feedback types. As W, send `{"newStatus":3}` to the same status route. Expect 200, booking status 3 and group status 2 at its original key. The original invite returns 400 `GroupReservationExpired`. Keep this fixture outside the RF reporting dataset. |

### Feedback and completion

Use a separate booking RF for C on T1, assigned to W and present in W's reservation list. Set its start to 12:00 UTC and end to 13:30 on D. Seed InProgress (2) and a status-1 order with one $12 salad in item state 1. Set the local clock to 13:31 UTC on D. On deployment use yesterday's UTC date for this visit and its aggregate.

1. Read `GET /reservations/{RF}/feedback`. Expect 200 with `service=null` and `cuisineExperience=null`. W attempts completion with `{"newStatus":3}`. Expect 400, RF still InProgress and zero queue messages from this call. An existing order alone cannot satisfy this check.
2. Submit a Service review to `POST /feedback` with `{"reservationId":"RF","userId":null,"comment":"Prompt service","rating":3,"type":0}`. Expect 200. One row has RF, L, its creation time, type 0 and rating 3. A duplicate Service review returns 409. Test a rating of 6 on a fresh type or booking (400).
3. Advance the unit clock by a second between feedback creations so both sort keys differ. Add CuisineExperience (type 1), rating 5 and comment `Seasonal menu` (200). As C, edit the Service review with `PUT /feedback`, C's matching body subject, rating 4 and comment `Attentive service` (200). Expect two rows. The original Service key, creation time and stored author survive the edit.
4. Read both reservation reviews (200). On the location page, `GET /feedback?locationId=L&type=Service&sort=NewestFirst&page=1` returns 200 with just the edited Service row and `totalPages=1` in this fixture. The public reads show `Anonymous User` for the null author.
5. Complete RF as W. Expect 200, stored status 3 and one SQS send on this invocation. Capture the completion envelope locally. It contains `ReservationId=RF`, `WaiterId=W`, `LocationId=L`, the two booking times, UTC `CreatedAt`, ratings 4 and 5, and **Revenue=0**. The bill amount does not enter the completion message.

**Feedback identity.** The browser sends the reservation's customer ID when present. A resolved Customer role on create returns 403. A null role passes the role check. The lookup can return null for a known account. Record the actual lookup outcome in the deployed signed-in case. The null-author case above exercises the public create contract. In local tests, exercise a Customer role and a null role on separate bookings. Keep QR token issuance outside the initial scope.

### Daily aggregate

Process the RF envelope once against an empty `Reports` key. In the standalone M7a worker test, check the first row and then process RF2 immediately. For the integrated single-visit case, retain the first row through steps 1–4 of the [report trace](#trace-one-completed-visit-to-both-reports). M9f hands that row to M9g. Step 5 sends RF2 after the downloads, manual email and history checks pass.

Use `ReservationId=RF2`, the same W and L, and times 15:00–16:00 on the same D. Set the ratings to 2 and 3 and the synthetic revenue to 20. Use PascalCase envelope fields. Locally invoke the queue consumer. On deployment complete RF through the API and send only RF2 directly to the test queue. [Queue envelope and worker checks](platform.md#report-pipeline)

| Read `Reports(W,D at 00:00 UTC)` | Location | Orders | Hours | Service mean / min | Cuisine mean / min | Total revenue |
|---|---|---:|---:|---:|---:|---:|
| After RF | L | 1 | 1.5 | 4 / 4 | 5 / 5 | 0 |
| After RF2 | L | 2 | 2.5 | 3 / 2 | 4 / 3 | 20 |

Assert one row for both events. The worker keys the row by reservation start date. It adds booked duration and revenue, weights the previous mean by order count and keeps the smaller rating.

On a fresh copy complete RF with only Service feedback. The API returns 200 and persists Completed. The message contains cuisine rating 0. The worker acknowledges the invalid message and writes zero aggregate rows. Locally mix a malformed body and a valid message with a simulated transient storage error. Only the latter message ID belongs in `batchItemFailures`. Duplicate delivery can count twice, and concurrent writes to the same row can lose an update.

### Trace one completed visit to both reports

Use the `single-visit` scenario and the [RF visit](#feedback-and-completion). Start with empty history for A and empty aggregates across all locations in both report periods. Let F be the sender’s UTC date. Locally use January 11, 2030 for F and January 10 for RF. On deployment use F − 1 for RF. [Scenario preflight](platform.md#report-scenarios)

1. Complete RF once as W with the edited Service rating 4 and CuisineExperience rating 5. Locally pass the captured envelope to the worker. On deployment M9f completes RF through the API and waits for the worker. M9g reuses that booking and its single `Reports(W, RF start date)` row. Check the `ready` checkpoint before generating the first report.
2. As A, generate Service and Sales for L from F − 7 through F inclusive. Expect one row per type and two history rows. Service shows W, one order, 1.5 hours and service mean and minimum 4. Sales shows L, one order, revenue $0 and cuisine mean and minimum 5. All four comparison deltas are zero.
3. Download CSV, PDF and Excel for each type using A and the same filters. Open all six files and compare their fields with the corresponding generated row.
4. Invoke the weekly sender with the same aggregates. Inspect A’s captured message locally or A’s controlled inbox on deployment. The location CSV contains the Sales figures. The waiter CSV contains W’s email and the Service figures. Expect one row in each attachment and the same two history rows after delivery. Record the RF booking ID, waiter/date key, period, files and mail evidence in one check result.
5. After checking both attachments and the unchanged history, propose one RF2 send. Use the same waiter/date key. Check the [second aggregate](#daily-aggregate) before switching scenarios.

### On-demand reports

Use the verified `multi-day` scenario with the three daily rows in the [weekly fixture](#weekly-email). Start with empty history and set F to 2030-01-11 locally. As A, open Reports and request Test Hall for F − 7 through F, inclusive. For the deployed run use the resolved dates for F.

| Action | Expected response and stored effect |
|---|---|
| Generate Service with `GET /reports/generate` | HTTP 200 and one row for W at Test Hall. Expect four orders, five hours, mean service rating 3 and minimum 1. Manual service deltas are 75% for mean rating and 200% for order count. Save one history row for A. |
| Generate Sales for the same range | HTTP 200 and one sales row for L. Expect four orders, revenue 60, mean cuisine rating 4, minimum 2, cuisine delta 0% and revenue delta +50%. Save a second history row for A. |
| List and repeat | `GET /reports` as A lists both period/type keys. Repeat generation with the same filters. The returned figures and number of saved rows stay the same. A newly signed-in account with no history reads an empty list. |
| Download each format | Request `GET /reports/download` with the same type, location and dates. Check the CSV columns and numbers, open the PDF and read the binary Excel sheet. The same four orders appear in all three. Locally the filename starts `report_2030-01-04-2030-01-11`. |
| Empty or invalid query | Select M for the same period. Expect HTTP 200 text `Reports were not found`, an empty table and zero new rows. Reverse the request dates and expect 400. |

On a fresh copy change only the prior order count from two to three. The manual Service order delta becomes 100% because the ratio uses integer division. The weekly sender uses percentage change. Run each formula through its own entry point.

### Weekly email

Use an isolated reports dataset and the same W, L and A. Set the local sender clock to Friday `2030-01-11T08:00:00Z`. Let F be that UTC date. For a deployed manual invocation use its UTC date as F. For the actual schedule use the target Friday. Store each date below at midnight with the application's date serializer.

| Reports key | Location | Orders | Hours | Service mean / min | Cuisine mean / min | Revenue |
|---|---|---:|---:|---:|---:|---:|
| W, F − 8 days | L | 2 | 2 | 4 / 3 | 4 / 3 | 40 |
| W, F − 7 days | L | 1 | 1.5 | 4 / 4 | 5 / 5 | 20 |
| W, F | L | 3 | 3.5 | 2 / 1 | 3 / 2 | 40 |

1. Check that the current period includes F − 7 through F (eight dates). Compare with F − 15 through F − 8 inclusive. Locally the current range is January 4–11. The previous range is December 27–January 3.
2. Invoke the sender once. In a local mail capture or in A's test inbox, expect one message addressed to A with subject `Weekly Green & Tasty Report`. Check two UTF-8 `text/csv` attachments in location, then waiter order. Both filenames are `report_2030-01-04-2030-01-11.csv` locally. Substitute the actual period on deployment.
3. Identify the CSVs by header. The location row for Test Hall has 4 orders, revenue 60, cuisine mean 4, minimum 2, cuisine delta 0% and revenue delta +50%. The waiter row for W's email has 4 orders, 5 hours, service mean 3, minimum 1, service delta −25% and order delta +100%. The sender averages daily means with equal weight. Its waiter mapper leaves the CSV location cell empty. Expect zero new `ReportsHistory` rows.
4. For the scheduled check, check the separate `friday` scenario for that Friday and inspect `cron(0 8 ? * FRI *)` in UTC. Correlate the Friday 08:00 scheduled invocation, successful SES send and the received attachments. Keep the manual invocation evidence separate from scheduled delivery. [Deployment checks for weekly delivery](platform.md#check-downloads-and-weekly-delivery)

## Failures after a successful write

Run these cases locally with recording dependencies. Inject one failure at the stated boundary on a fresh fixture. Check the HTTP status and persisted records independently. Record the observed state before proposing any retry in a deployment.

| Case / slice | Injected failure | Expected observations |
|---|---|---|
| BOOK-WAITER / M4b | Create a three-seat booking. Have the recording waiter repository throw an unexpected error before it saves the updated list. | HTTP 500. The booking exists. W's list omits its ID and no group exists for that booking. |
| BOOK-GROUP / M4b | On a fresh three-seat fixture, have group creation throw an unexpected error before it saves the group. | HTTP 500. The booking exists and W lists its ID once. No group exists for that booking. |
| BOOK-SYNC / M4c | Change an Open two-seat booking to one seat. Fail the group write before it commits. | HTTP 500. The booking has one seat and the group remains Open. Restore the dependency and repeat the edit. Expect 200 and the same group Closed. |
| BOOK-CANCEL-SAVE / M4c | Cancel R at least 30 minutes before S. Seed an Open group, an active order and R in W's list. Fail only the reservation save before it commits. | HTTP 200. R remains Reserved and G remains Open. The order becomes Cancelled and W's list loses R. Read persisted copies when checking these results. |
| SOLO-NOTICE / M4d | Create C's first solo order. Make the notice repository throw a storage error before saving. | HTTP 500. The order exists under its original key and W has no new notice. A second create returns 400 and creates no additional order. |
| FEEDBACK-SEND / M6d | Complete RF with both reviews. Fail queue delivery before the queue accepts the message. | HTTP 500. RF remains Completed. The capture contains zero messages and the report row is absent. |
| QUEUE-REPEAT / M6d–M7a | On a fresh RF, issue two successful completion requests for the same reviewed visit. Deliver each captured message sequentially. | Both requests return 200 under the isolated baseline. Two messages for RF reach the worker. Its daily row counts two orders and three hours. |

These checks distinguish separate writes from the conditional group submission, which commits the order and group status together. Changes to completion retries or deduplication require a recorded release decision. [Reservation operations](api-contract.md#reservations) · [Worker behavior](platform.md#report-pipeline)

## Deployment evidence

| Evidence | Passing observation |
|---|---|
| Browser and identity | Navigate directly to an invite, reload, submit and recover the personal receipt. Check role navigation, real gateway responses and the scoped test API from the browser. |
| Storage and billing | Read the reservation, group, personal sessions and saved order. Compare the exact quantities, states, award and waiter bill to the fixture. Check the two-write transaction on a repeat group submission. |
| Worker | M9f verifies the first RF aggregate. After the M9g single-visit files and inbox checks, send RF2 once. Check the updated row under the same waiter/date key. |
| Manual and scheduled reports | Trace RF from the worker row to both report types, all six downloads and both email attachments. Check the multi-day deltas separately. Record the scheduled message and its Friday delivery time. |
| Visual checks | Exercise all 15 written states. Compare captures with supplied reference crops or Figma exports recorded in the design manifest. Keep missing references pending. Use the viewports and content rules in the [UI brief](experience.md). |

Record actual results and the deployment environment in the progress file. Keep any timed-out check pending for a fresh attempt. [Build decisions and external inputs](README.md#decisions-and-missing-inputs)
