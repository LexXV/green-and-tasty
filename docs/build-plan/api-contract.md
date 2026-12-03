# Restaurant HTTP contract

Implement **69 method/path pairs on 51 path templates** relative to a configurable API base URL. For the initial build, 41 operations use the Cognito authorizer and 28 use gateway authorization `NONE`. Automatic `OPTIONS` preflight is outside this count.

Use the tables as the contract for local tests and an isolated test deployment. The public-release decisions identify changes to access and failure handling. Keep each authorized success status, property spelling and response type when applying a release decision. [Release decisions](#release-decisions)

## Build the API from an empty repository

Give the new Codex session the build packet in `docs/build-plan/`. The guides can travel as files or pasted text. Start with the scaffold’s BOOT prompt. It defines the three custom agents, the repository-local `propose-diff` skill and the progress record. The API steps use synthetic records. [Scaffold and agent definitions](scaffold.md#start-in-an-empty-repository) · [Packet contents](README.md#copy-the-packet-and-start)

| When | What to build | Evidence required to advance |
|---|---|---|
| BOOT and M1 | Install the agent definitions and skills. Create the three Lambda projects, locked dependencies and xUnit harness. | Invoke the API entry point locally. An unknown path returns 404. The scaffold has zero product routes. |
| M2a | Declare the operations in `service/openapi.json` and the API registry. Define wire types, dispatch and serialization. | Compare both declarations against the tables below. Dispatch a literal route, a parameterized route and an unknown path. Keep feature implementations pending. |
| M2b–c | Map storage records and indexes. Render the REST gateway with synthetic bindings, the Cognito authorizer and the Lambda proxy integration. | Compare the rendered methods and access settings with this contract. Check preflights and both location parameter mappings. [Gateway renderer](platform.md#generate-the-test-gateway) |
| M3–M4 | Build accounts and catalog first. Then build availability, reservations and personal orders. | A seeded customer books a table with an assigned waiter, sees the reservation and submits a solo order. |
| M5–M6 | Build invitation and owner lookup, guest cart, owner review, removal and consolidation. Then add staff actions, feedback and completion. | Capture the guest response, merged order and waiter bill on one booking. Capture the completion message on a separate visit. |
| M7–M9 | Build report aggregation, history and downloads. Run all local cases before deploying to the approved test environment. | At M7e, record a successful Lambda invocation per operation. Check real gateway authorization, browser preflight and downloaded file bytes on the deployed stage. |

The roadmap assigns each method to one slice. Use the assigned slice and the acceptance fixture before proposing any implementation. [HTTP operation assignments](README.md#http-operation-assignments) · [Fixture records](acceptance.md#seed-records-and-relationships)

### Approval for each agent step

After M1d, complete SERVICE-BOOT and check discovery. The planner maps each assigned operation to its contract, acceptance ID and stored effects. The reviewer checks that plan. The tester then proposes the failing tests. The reviewer checks the tests before the builder implements the operation. Each agent proposes its own diff, commands, expected effects and progress edits. The coordinator relays the proposal and waits for developer approval at each step. Use `restaurant-contract` with `propose-diff`. [Agent steps and recovery](README.md#agent-steps-after-the-scaffold)

For the first API step after M1d, give the coordinator this prompt.

```text
Read AGENTS.md, docs/build-progress.md and docs/build-plan/api-contract.md.
Check that M1d passed and SERVICE-BOOT is complete. If setup is pending, propose SERVICE-BOOT and stop.
Ask restaurant_planner for the M2a.PLAN r1 proposal using propose-diff and restaurant-contract.
Use the operation tables as independent expectations for the registry and OpenAPI checks.
Show me the intended plan and ledger diff, commands and progress edits. Stop for my approval.
```

## API Lambda

Use one .NET REST proxy entry point. Build its dispatch table and reusable AWS clients once per Lambda execution environment. Keep per-request claims, credentials, path values and bodies in the invocation. Match the uppercased method and the case-sensitive path after trimming trailing slashes. Each template parameter matches one nonempty segment. Match literal routes such as `/dishes/popular` before `/dishes/{id}`. A matched handler receives named path parameters. Return 404 with `{"error":"Not Found"}` for an unknown method/path pair.

Use a handler for HTTP parsing and serialization, a service for business rules, and a repository for each storage or identity boundary. Inject the UTC clock into scheduling, cutoff and award calculations. Read account identity from gateway authorizer claims. Read guest credentials from the Authorization header. Separate storage models from wire types so serializer defaults cannot change enum values or property casing.

On the test stage, answer unauthenticated `OPTIONS` on all 51 paths. Allow `Authorization`, `Content-Type` and each supported method, including `PATCH`. Emit CORS headers on proxy responses and gateway errors. Expose `Content-Disposition` for downloads. Route unexpected errors to one handler that returns a generic 500. Keep tokens and personal data out of logs. [AWS platform and data](platform.md#generate-the-test-gateway)

## Reading the tables

- **Gateway** is either **Cognito** or **None**. Send `Authorization: Bearer <idToken>` for Cognito. Use the access token in the password-change body. The actor column describes checks inside the application.
- **Session bearer** means the gateway permits the request and the handler authenticates a separate token against the session in the path. **Owner** means the reservation's customer matches the account subject (`sub`).
- Braces in paths identify required, URL-encoded string parameters. The request column lists only additional inputs. `Q` introduces query parameters and `B` introduces a JSON body. A dash means no query or body.
- Shapes use exact JSON property names. An untyped field is a string. `int`, `number` and `bool` mean JSON integers, numbers and booleans. `T[]` means an array. `field?:T` permits omission on input. `T?` permits null. `time` is an ISO 8601 date-time string. Use UTC with `Z` for request instants. `date` is `YYYY-MM-DD`.
- Unless marked otherwise, responses use `application/json`. `Message` is `{message}`. `JSON string` is a quoted scalar. `text` is an unquoted `text/plain` body. There is no common success envelope.
- The error column lists application failures. Every Cognito route can also fail gateway authentication before the handler runs. All routes can return 500 for an unhandled failure. All error columns inherit the [client error rules](#client-error-rules).

## Accounts and profiles

| Operation | Gateway | Actor and scope | Request | Success | Errors |
|---|---|---|---|---|---|
| `POST /register` | None | Visitor creates own account in Customer group | B `{firstName,lastName,email,password,confirmPassword}` | 200 Message | 400 invalid fields or mismatch. 500 registration, confirmation or group failure, including duplicate signup. |
| `POST /signin` | None | Account holder | B `{email,password}` | 200 `{message,idToken,accessToken}` | 400 invalid input. 401 invalid credentials. |
| `GET /me` | Cognito | Own account by subject and username | — | 200 User | 401 missing identity claims. |
| `PUT /me` | Cognito | Own account by subject and email claim | B `{firstName,lastName}` | 200 Message | 400 invalid names. 401 missing claims. Identity service failure can propagate. |
| `PUT /me/change-password` | Cognito | Account identified by body access token | B `{oldPassword,newPassword,accessToken}` | 200 Message | 400 invalid body or empty old password. Provider rejection can surface as 500. |
| `GET /users` | Cognito | Waiter searches account directory | Q `fullName` required | 200 User[] | 400 invalid name. 403 missing Waiter role. |
| `GET /users/{id}/profile-image` | None | Anyone with a user ID | — | 200 `{presignedUrl}` or JSON string `"Profile image is not uploaded so far."` | 400 missing ID. |
| `PUT /me/profile-image` | Cognito | Own image by subject | B `{base64Image}` | 200 JSON string `"Photo was uploaded successfully!"` or `{presignedUrl}` for identical content | 400 null payload. 401 missing subject. Malformed image data can yield 500. |
| `GET /users/{id}/name` | Cognito | Any account, any user ID | — | 200 `{name}`, fallback `{"name":"Anonymous User"}` | 400 missing ID. |

**User** = `{id,firstName,lastName,email,role}`. Role names are strings. Profile lookup chooses Admin, then Waiter, then Customer from recognized groups. Directory results label every match Customer. Directory search matches a first-name prefix and optionally an exact case-insensitive surname.

Account names accept 2–50 ASCII letters, hyphens or apostrophes. Check the email on registration and sign-in. Limit it to 254 characters and match `^([\w.\-]+)@([\w\-]+)((\.(\w){2,3})+)$`. Registration requires matching passwords of 8–16 characters. The pool also requires uppercase, lowercase, a number and a symbol. Use email as the Cognito username. Set `email`, `given_name` and `family_name`. Call `AdminConfirmSignUp` and add the account to Customer before returning success. Sign in with `USER_PASSWORD_AUTH` and a nonblank password.

Use `sub` as the account key, `cognito:username` to read the profile, and `cognito:groups` for group checks. Update the name attributes on profile edits. Change the password with the old and new values and the body access token. For a profile image, decode raw base64 or the base64 portion of a data URL. Store the object under `profile-img/user_{sub}` and map the subject to that key. Issue a one-hour signed GET URL for reads and identical uploads.

## Locations, tables and waiters

| Operation | Gateway | Actor and scope | Request | Success | Errors |
|---|---|---|---|---|---|
| `POST /locations` | None | Anyone can create a location | B LocationWrite | 201 Location | 400 body or occupancy. |
| `GET /locations` | None | Public catalog | — | 200 Location[] | 400 serialization error. 503 database failure. |
| `GET /locations/{id}/dishes` | None | Public menu for location | — | 200 DishListItem[], empty for no linked dishes | 400 missing ID. 404 location absent. |
| `GET /locations/{id}` | None | Public catalog | — | 200 Location | 400 missing ID. 404 location absent. |
| `PUT /locations/{id}` | Cognito | Any account, any location | B LocationWrite | 200 Location | 400 invalid input or missing location. |
| `DELETE /locations/{id}` | Cognito | Any account, any location | Q `force?:bool`, default false | 200 Message | 400 missing location or dependencies without force. |
| `DELETE /locations/{locationId}/dishes/{dishId}` | Cognito | Waiter, any location | — | 200 Message after removing the dish ID from the location's specialty list | 400 missing path ID, location or menu link, including repeated removal. 403 role. |
| `POST /tables` | None | Anyone can create a table for a location | B `{locationId,capacity:int,tableNumber:int}` | 201 Table | 400 text for invalid body, blank location or nonpositive numbers. |
| `GET /available-tables` | None | Public availability across matching locations | Q `locationId?,capacity?:int,startTime?:time` | 200 Table[] | 400 `{message}` for past start. |
| `GET /tables/{id}/available-time-slots` | None | Public availability for table | Q `startTime:time` required | 200 `{start:time,end:time}[]` | 400 missing ID or invalid time. |
| `GET /locations/{locationId}/tables/all` | Cognito | Waiter, any location | — | 200 Table[] | 400 missing location ID. 403 role. |
| `PUT /tables/{id}` | Cognito | Waiter, any table | B `{tableNumber:int,capacity:int}` | 200 Table | 400 missing ID, empty body or absent table. 403 role. Malformed JSON can yield 500. |
| `DELETE /tables/{id}` | Cognito | Waiter, any table | — | 200 Message | 400 absent table or active upcoming reservations. 403 role. |
| `POST /waiters` | None | Anyone can assign a registered user to a location | B `{email,locationId}` | 200 Message | 400 invalid input. 404 unknown user. 409 already assigned. |
| `GET /waiters/{userId}/location` | None | Anyone with waiter ID | — | 200 `{locationId}` | 400 invalid ID. 404 no assignment. |
| `DELETE /waiters` | None | Anyone can remove a waiter assignment | B `{email,locationId}` | 200 Message | 400 invalid input. 404 unknown waiter or user. |

**LocationWrite** = `{address,description,totalCapacity?:int,averageOccupancy,imageBase64?:string?,rating?:number}`. Both optional numbers default to zero. Send occupancy as an integer string from 0 through 100, with an optional percent sign. Store it with a percent sign. **Location** = `{id,address,description,totalCapacity:int,averageOccupancy,imageUrl:string?,rating:number}`.

Create returns the supplied capacity and rating or their defaults. Edit returns the supplied capacity or zero and preserves the stored rating. For list and detail, return the number of tables as `totalCapacity`. Return the mean across all location feedback ratings rounded to two decimal places, or zero for no feedback. For the acceptance fixture, L returns 3 tables and M returns 1. [Seed records and relationships](acceptance.md#seed-records-and-relationships)

For occupancy reads, extract digits and clamp the result to 0–100. Map High, Medium and Low to 75%, 50% and 25%, ignoring case. Default to 0%. Forced location deletion removes dependent tables and waiter assignments. On waiter assignment, resolve the registered email to its subject. Save the subject/location record and add the Waiter group. Removal requires the location in the body, selects the waiter by email, removes the assignment and removes Waiter membership.

**Table** = `{id,locationId,capacity:int,tableNumber:int}`. Availability accepts a minimum capacity. An absent or unparseable capacity becomes zero and an absent or unparseable start becomes the default date-time. Clients send an explicit UTC start. Table search considers Reserved bookings and finds a gap of at least 90 minutes between the requested start and 22:00.

Slot lookup reads reservations by table, including cancelled rows. For a request during opening hours, round the start up to a 90-minute boundary anchored at 10:00. On an exact boundary, use the requested time. If the candidate 90-minute interval overlaps a booking, try again 15 minutes after that booking ends. Otherwise emit it, then advance 105 minutes. Stop when an interval would end after 22:00. On an empty day from 10:00 the starts are 10:00, 11:45, 13:30, 15:15, 17:00, 18:45 and 20:30. The lookup uses the supplied table ID without reading the table record.

Before 10:00, slot lookup starts at the supplied time. On an empty day, a 09:00 request returns 09:00–10:30 as its first slot. A request after 20:30 returns an empty array.

## Dishes

| Operation | Gateway | Actor and scope | Request | Success | Errors |
|---|---|---|---|---|---|
| `POST /dishes` | None | Anyone can create dishes and link locations | B DishWrite | 201 Dish | 400 invalid body. 404 unknown location, possibly after dish creation. |
| `GET /dishes` | None | Public catalog | Q `dishType?,sortBy?,name?` | 200 DishListItem[] | Common failures only. |
| `GET /dishes/popular` | None | Public catalog | — | 200 DishListItem[] | Common failures only. |
| `GET /dishes/{id}` | None | Public catalog | — | 200 Dish | 400 missing ID. 404 dish absent. |
| `PUT /dishes/{id}` | Cognito | Any account, any dish | B DishWrite | 200 Dish | 400 invalid input or absent dish. |
| `DELETE /dishes/{id}` | Cognito | Any account, any dish | Q `force?:bool`, default false | 200 Message | 400 absent dish or linked locations without force. |

**DishWrite** = `{name,description,dishType?:string|int,price?:number,weight,calories,proteins,fats,carbohydrates,vitamins,imageBase64?:string?,state?:string|int,locationIds:string[]}`. Use `Appetizer`, `MainCourse` or `Dessert` for dishType. Use `OnStop`, `Available` or `OutOfStock` for state. The input enum converters also accept their respective integers 0, 1 and 2. Omitted price and enums default to zero.

**Dish** = `{id,name,description,dishType,price:number,weight,calories,proteins,fats,carbohydrates,vitamins,imageUrl:string?,state}`. Types have display values `Appetizer`, `Main course` and `Dessert`. States have display values `On stop`, `Available` and `Out of stock`. Both can fall back to `Unknown`. **DishListItem** has the same fields except that the list serializer spells `Fats` with a capital F.

Dish search uses case-insensitive substring matching on name and an enum name or number for dishType. Use `PriceAscending`, `PriceDescending`, `PopularityAscending` or `PopularityDescending` for sortBy. Popularity counts order lines per dish. The popular endpoint returns every dish in scan order. Forced dish deletion removes location links.

At creation, generate a dish ID, save the dish and add its ID once to each named location's specialty list. On edits, add links for the supplied locations. Remove an individual link with the menu removal route. The public location menu reads only specialty IDs. The guest menu combines specialties with dishes whose direct location ID matches, keyed by dish ID. If that union is empty, the guest menu returns the full catalog. Group the result by dish type, including categories with at least one dish. Seed both the location specialty list and its dish rows.

## Reservations

| Operation | Gateway | Actor and scope | Request | Success | Errors |
|---|---|---|---|---|---|
| `POST /reservations` | Cognito | Any authenticated non-Waiter books for self. A Waiter books at the assigned location | B Booking | 201 Reservation | 400 invalid time, table, capacity or overlap. 401 missing subject. 403 wrong location. |
| `GET /reservations` | Cognito | Waiter sees assigned bookings. Customer sees own bookings. An Admin-only account receives 403 | — | 200 Reservation[] | 401 missing subject. 403 missing permitted group. |
| `GET /reservations/{reservationId}` | Cognito | Any account with subject, any reservation | — | 200 Reservation | 400 missing ID. 401 missing subject. 404 missing reservation. Missing related records can yield 500. |
| `PATCH /reservations/{reservationId}/status` | Cognito | Waiter role, any reservation | B `{newStatus:int}` | 200 Message | 400 invalid body, target Reserved or completion without feedback. 403 role. 404 missing reservation. |
| `GET /reservations/{reservationId}/feedback` | None | Anyone with reservation ID | — | 200 `{service:FeedbackItem?,cuisineExperience:FeedbackItem?}` | 400 missing ID. Empty result has two null fields. |
| `DELETE /reservations` | Cognito | Owner or assigned waiter | B `{id}` | 200 Message | 400 missing ID or too late. 401 missing subject. 403 wrong caller. 404 missing reservation. 503 database failure. |
| `PUT /reservations` | Cognito | Owner or assigned waiter | B `{reservationId,startTime:time,endTime:time,guestCount?:int}` | 200 Reservation | 400 invalid time or capacity. 401 missing subject. 403 wrong caller. 404 reservation, table or location absent. 409 overlap. |
| `PATCH /reservations/{reservationId}/table` | Cognito | Assigned waiter, both tables at waiter's location | B `{tableId}` | 200 Reservation | 400 invalid table, capacity or overlap. 401 missing subject. 403 assignment. 404 missing booking. |

**Booking** = `{tableId,startTime:time,endTime:time,guestCount?:int,customerEmail?:string?,customerId?:string?}`. Derive customer identity from the calling subject for a non-waiter. Ignore the supplied customerId. A waiter books at the assigned location and can supply a registered customer's email or omit it for a walk-in. Store a walk-in with a null customer ID. The walk-in booking has no account owner for personal cart or invitation management.

For a self-booking, choose the first location waiter with the fewest IDs in its reservation list. Reject creation with 400 if the location has no waiter. Assign the caller for waiter-created bookings. Save the reservation and append its ID to the assigned waiter's list. For two or more seats, create an Open group with its own invite token.

Creation checks an eventually consistent table index for overlaps before it writes. The booking, waiter update and group creation are separate writes. An error can leave a booking without its waiter-list entry or group. Check the stored state before retrying. Sequential overlap rejection alone cannot establish exclusive booking under concurrency. For create and edit, the capacity check rejects counts above table capacity. Zero and negative counts pass this capacity check. An omitted integer count defaults to zero. Record the release policy for minimum seats, simultaneous bookings and retries under D11. [Decision register](README.md#decisions-and-missing-inputs)

**Reservation** = `{id,tableId,tableNumber:int?,startTime:time,endTime:time,guestCount:int,status:int,customerId:string?,waiterId,locationAddress,restaurantName,hasSubmittedPreOrder:bool,guestInviteLinkAvailable:bool}`. Status is numeric in both directions. Values are 0 Reserved, 1 Cancelled, 2 InProgress and 3 Completed.

| Response | `tableNumber` | `hasSubmittedPreOrder` | `guestInviteLinkAvailable` |
|---|---|---|---|
| Create or edit | Current table number | false | false |
| Detail or table reassignment | null | True for order status 1 | false |
| List | Table number when available, otherwise null | True for order status 1 | True for a party of at least two with an Open group and a booking other than Completed |

Create and edit require an end after the start, sufficient capacity and a 15-minute lead. Both check for overlaps with a 15-minute buffer. Exactly 15 minutes of separation is valid. Creation and table reassignment include future cancelled bookings in the overlap check. On edit, exclude cancelled bookings and the current booking ID.

Cancellation requires at least 30 minutes. Save the booking as Cancelled and close the customer-linked group. Then attempt to cancel the active order and remove the booking ID from the waiter's list. The cancellation handler continues cleanup when the booking save signals failure. A 200 can therefore leave a Reserved booking with its order cancelled and its waiter-list entry removed. Reconcile all affected records before retrying. [Failure cases](acceptance.md#failures-after-a-successful-write)

Changing the seat count synchronizes the group for a customer-owned Reserved booking. At one seat, close an Open group. At two or more, create the group if absent or reopen the same Closed group. A Submitted group keeps its status across seat-count edits. The service saves the booking before it synchronizes the group. At M4c, simulate a failed group write. Expect 500 with the edited booking in storage. After restoring the dependency, the same edit synchronizes the group.

After saving Cancelled (1), InProgress (2) or Completed (3) on a customer-linked reservation, close its existing group. Write Closed (2) under the same group key and retain its invitation token. This also closes a Submitted (1) group. A missing group requires no group write. A walk-in with no customer ID skips group synchronization. A public lookup of the saved token on a Closed group returns HTTP 400 with `GroupReservationExpired`.

The status operation rejects a target of Reserved. Completion requires at least one feedback record and sends report data after the status write. A repeated or terminal transition can reach that write. Use the acceptance cases to test state and report effects separately. [Booking and reporting cases](acceptance.md) · [Release decisions](#release-decisions)

### Booking through the Lambda entry point

At M4b, freeze UTC at `2030-01-07T10:00:00Z`. Seed location L at `Test Hall`, table T4 with number 4 and capacity 4, and waiter W assigned to L. Use customer subject C. Invoke the API with this REST proxy event. The `body` field contains a JSON string.

```json
{
  "httpMethod": "POST",
  "path": "/reservations",
  "headers": {"Content-Type": "application/json"},
  "requestContext": {"authorizer": {"claims": {"sub": "C", "cognito:groups": "Customer"}}},
  "body": "{\"tableId\":\"T4\",\"startTime\":\"2030-01-10T17:00:00Z\",\"endTime\":\"2030-01-10T18:30:00Z\",\"guestCount\":3}"
}
```

Expect HTTP 201. Parse the proxy response body and bind its generated `id` to R. Assert `tableNumber=4`, `status=0`, `customerId="C"`, `waiterId="W"` and both flags false. Read back R, W’s reservation list and the Open group for R. Then invoke `GET /reservations` as C. Expect HTTP 200 with R and `guestInviteLinkAvailable=true`. A browser calls the stage with C’s ID token. The gateway supplies the claims shown here.

## Personal orders and waiter actions

| Operation | Gateway | Actor and scope | Request | Success | Errors |
|---|---|---|---|---|---|
| `GET /orders` | Cognito | Orders for calling customer subject | — | 200 Order[], excludes Cancelled | 401 missing subject. |
| `GET /orders/{reservationId}` | Cognito | Order customer or any waiter | — | 200 Order | 400 missing ID. 403 wrong caller. 404 no order. |
| `POST /orders` | Cognito | Reservation owner while Reserved, assigned waiter while InProgress | B `{reservationId,orderItems:ItemWrite[]}` | 201 Order | 400 invalid dishes, booking, cutoff or existing active order. 401 missing subject with groups present. 403 wrong owner or assignment. 500 missing groups claim. |
| `PUT /orders/{reservationId}` | Cognito | Same owner or waiter scope as creation | B `{orderItems:ItemWrite[]}` | 200 JSON string | 400 missing subject with groups present, invalid state, dishes, cutoff or absent order. 401 missing groups claim. 403 wrong caller. 404 missing booking. |
| `DELETE /orders/{reservationId}` | Cognito | Reservation owner | — | 200 JSON string `"Pre-order canceled successfully."` | 400 invalid ID or absent order. 401 missing subject. 403 wrong owner. 404 missing booking. |
| `POST /orders/{reservationId}/submit` | Cognito | Reservation owner | — | 200 JSON string `"Pre-order submitted successfully."` | 400 absent order. 401 missing subject. 403 wrong owner. 404 missing booking. |
| `POST /orders/{reservationId}/unsubmit` | Cognito | Reservation owner | — | 200 JSON string `"Pre-order unsubmitted successfully."` | 400 absent order or cutoff. 401 missing subject. 403 wrong owner. 404 missing booking. |
| `PATCH /reservations/{reservationId}/order/confirmations/{dishId}` | Cognito | Assigned waiter, dish on reservation's order | — | 200 Message | 400 missing order, ID or cutoff. 401 missing subject. 403 role or assignment. 404 absent booking or dish. |
| `PATCH /reservations/{reservationId}/order/cancellations/{dishId}` | Cognito | Assigned waiter, dish on reservation's order | — | 200 Message | 400 missing order, ID or cutoff. 401 missing subject. 403 role or assignment. 404 absent booking or dish. |

**ItemWrite** = `{dishId,quantity:int,state?:int}`. Supply at least one available dish, with positive quantity. Order edit replaces all items and resets their states to Pending. Edit returns `"Pre-order updated successfully."` for the customer and `"Order updated successfully."` for the waiter.

**Order** = `{orderId,reservationId,reservationAddress,reservationTime,orderItems:OrderItem[],status:int,groupBonusTier:Tier?,discountPercent:int}`. **OrderItem** = `{dish:Dish,quantity:int,state:int}`. The reservation time is a display range such as `Dec 10, 2030, 5:00 PM - 6:30 PM`. Order status values are 0 Created, 1 Submitted, 2 Cancelled and 3 SubmittedByCustomer. Item state values are 0 `Pending`, 1 `Confirmed` and 2 `Canceled`. **Tier** is the string `TenPercentDiscount` or `FreeDessert`.

Customer create, edit and unsubmit require at least 30 minutes before the reservation. Waiter dish confirmation and cancellation use the same cutoff. Customer submit sets status 3. Unsubmit sets status 0. The order becomes Submitted when every dish has a decision and at least one has state `Confirmed`. A missing order in the detail response is a normal empty-cart case.

Personal order creation sets `createdAt` to the UTC clock. After a customer creates an order, write one unread notification for the assigned waiter with the reservation and order IDs. Include the table number, guest count, start time and list of quantities and dish names in the message. At M4d, simulate a failed notification write. Read the order by reservation ID after the error. The customer’s order already exists. Waiter creation during service skips that notification.

The Orders key requires a nonempty customer subject. For the initial build, exercise waiter dish entry on a customer-linked booking. A walk-in booking can appear in the waiter's list without a payable order. [Walk-in decision D10](README.md#decisions-and-missing-inputs)

## Group invitations and guest carts

| Operation | Gateway | Actor and scope | Request | Success | Errors |
|---|---|---|---|---|---|
| `GET /reservations/{reservationId}/invite-token` | Cognito | Any account, any eligible reservation | — | 200 `{token}` | 404 missing reservation. 400 coded for solo, expired or submitted. 500 if eligible booking lacks group. |
| `GET /guest/invites/{token}` | None | Visitor with group invite token | — | 200 Invite | 400 missing token, expired group or capacity reached. 404 unknown token. |
| `POST /guest/sessions` | None | Visitor with group ID. The owner occupies one seat | B `{groupReservationId,guestName}` | 200 `{SessionId,SessionToken}` | 400 invalid body or coded group, booking or seat failure. |
| `GET /guest/sessions/{guestSessionId}` | None | Session bearer, own cart | — | 200 Cart | 401 invalid bearer. 404 missing session (JSON string on lookup failure). 500 if a saved dish disappeared. |
| `GET /guest/sessions/{guestSessionId}/menu` | None | Session bearer, group's location | — | 200 GuestMenu | 400 invalid ID or coded invalid session/group. 401 invalid bearer. 403 forbidden. 404 missing group. |
| `POST /guest/sessions/{guestSessionId}/dishes` | None | Session bearer, own editable cart | B Delta | 200 Message | 400 invalid delta, unavailable dish or submitted cart. 401 invalid bearer. 409 closed or submitted group. |
| `DELETE /guest/sessions/{guestSessionId}/dishes` | None | Session bearer, own editable cart | B Delta | 200 Message | 400 invalid delta, absent dish or submitted cart. 401 invalid bearer. 409 closed or submitted group. |
| `POST /guest/sessions/{guestSessionId}/submit` | None | Session bearer, own editable cart | — | 200 Message `{"message":"Cart submitted successfully."}` | 400 empty cart or unavailable dish. 401 invalid bearer. 404 missing path ID. 409 submitted cart or closed/submitted group. |
| `GET /guest/groups/{groupReservationId}/status` | None | Anyone with group ID, including owner UI | — | 200 GroupStatus | 400 missing ID. 404 unknown group. |
| `GET /reservations/{reservationId}/guest-session-id` | Cognito | Reservation owner | — | 200 `{guestSessionId}` | 400 missing ID. 401 missing subject. 403 wrong owner. 404 reservation or group absent. |
| `GET /guest/groups/{groupReservationId}/sessions` | Cognito | Reservation owner | — | 200 Snapshot | 400 missing ID. 401 missing subject. 403 wrong owner. 404 reservation or group absent. |
| `DELETE /guest/groups/{groupReservationId}/sessions/{guestSessionId}` | Cognito | Owner removes a guest of this open group | — | 200 updated Snapshot | 400 owner seat, expired or submitted group. 401 missing subject. 403 wrong owner. 404 absent or mismatched session/group/booking. |
| `POST /guest/groups/{groupReservationId}/submit` | Cognito | Owner of body reservation, group must belong to it | B `{reservationId}` | 200 `{dishId,quantity:int}[]` | 400 empty, expired or already submitted. 401 missing subject. 403 wrong owner. 404 missing/mismatched group or reservation. |

**Invite** = `{GroupReservationId,LocationId,RestaurantName,LocationAddress,StartTime:time,EndTime:time,MaxGuestCount:int,TableNumber:int,InviterName}`. Use the group's stored invitation token for lookup. Return restaurant name `Green & Tasty`, the table's location address, the reservation times and the owner's name. Use `Unknown` for an unavailable inviter. Session creation requires a group ID and nonblank guest name. Require group status `Open` and booking status `Reserved`. Count joined guests plus one owner. Allow a new session only when a seat remains.

**Delta** = `{dishId,quantity:int}`. Quantity is a positive increment or decrement. Subtracting the remaining quantity or more removes the item. Add requires an Available dish in the guest menu, including the full-catalog fallback. **Cart** = `{name,items:OrderItem[],total:number,isSubmitted:bool}`. A submitted cart remains readable. The service computes its total from current dish prices.

**GuestMenu** = `{dishes:{<category>:GuestDish[]}}`. Keys use `Appetizer`, `MainCourse` or `Dessert`. A **GuestDish** has `{id,name,description,price:number,weight,calories,proteins,fats,carbohydrates,vitamins,imageUrl:string?,state,selectable:bool}`. State is the enum name `OnStop`, `Available` or `OutOfStock`. Only Available dishes are selectable.

**GroupStatus** = `{currentParticipants:int,maxCapacity:int,status,orderedCount:int,bonus:Bonus}`. Status is `Open`, `Submitted` or `Closed`. The owner counts as one participant. **Bonus** = `{state,tier:Tier?,discountPercent:int,deadline:time?}`. State is `InProgress`, `Achieved` or `Missed`. All seats must order. The latest qualifying time determines the award. At least 24 hours in advance earns 10 percent. From 2 hours through less than 24 hours earns dessert. A full group without a recorded order time receives the discount. The live preview can differ from the award saved at submission.

For a fully ordered group, the qualifying order times determine the preview even after the deadline passes. An Achieved preview returns a null deadline. An incomplete Open group previews the discount until the 24-hour cutoff, then dessert until the two-hour cutoff. Each cutoff includes equality. Return the active cutoff as the deadline. An incomplete group returns Missed after the dessert cutoff or when the group closes or submits. Every Missed result has a null tier, zero percent and the two-hour cutoff as its deadline. [UTC bonus cases](acceptance.md#utc-bonus-boundaries)

**Snapshot** = `{participants:Participant[],total:number,owner:Participant?}`. **Participant** = `{id:string?,type,name,items:OrderItem[],total:number,isSubmitted:bool}`. Type is `Guest` or `Owner`. Participants and top-level total cover guests only. The owner has a separate subtotal. The owner's synthetic session ID is `owner-<groupReservationId>`. The owner lookup creates this record if needed. The owner client removes the prefix to get the group ID and uses account authorization for group management.

Group submission sums submitted guests' quantities by dish ID in order of first appearance. Merge these with the owner's personal items and create an order if needed. For a matching cancelled line, replace its quantity with the guest quantity. For another matching line, add the guest quantity. Set affected lines to Pending. Calculate the bonus before merging, using the owner's order creation time and each submitted guest's submission time. Count the owner only when personal active items exist.

Write order status 3, the achieved tier and percent, and group status Submitted in one transaction conditional on Open. An unearned award saves null and zero. A failed condition leaves both records as they were. The response contains only guest quantities. An owner-only submission can succeed with `[]`. A second submission fails. For a snapshot after submission, subtract submitted guest quantities from active merged lines to recover the owner's personal items. [Consolidation and the saved bill](acceptance.md#consolidation-and-the-saved-bill)

### Example exchange

These are synthetic identifiers. Substitute the returned SessionToken verbatim in the guest header. Use a separate account token for owner operations.

```http
GET /guest/invites/invite-example

HTTP/1.1 200 OK
Content-Type: application/json

{"GroupReservationId":"group-example","LocationId":"location-example","RestaurantName":"Green & Tasty","LocationAddress":"Example location","StartTime":"2030-12-10T17:00:00Z","EndTime":"2030-12-10T18:30:00Z","MaxGuestCount":3,"TableNumber":4,"InviterName":"Host"}
```

```http
POST /guest/sessions
Content-Type: application/json

{"groupReservationId":"group-example","guestName":"Guest"}

HTTP/1.1 200 OK
Content-Type: application/json

{"SessionId":"session-example","SessionToken":"AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA="}
```

```http
POST /guest/sessions/session-example/dishes
Authorization: Bearer AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=
Content-Type: application/json

{"dishId":"dish-example","quantity":2}

HTTP/1.1 200 OK
Content-Type: application/json

{"message":"Dish added successfully."}
```

The service issues 32 random bytes encoded as base64. It stores the base64-encoded SHA-256 hash of those bytes. It checks the presented token against that hash and the session ID against the path. The account interceptor must preserve the guest header.

## Feedback

| Operation | Gateway | Actor and scope | Request | Success | Errors |
|---|---|---|---|---|---|
| `GET /feedback` | None | Public reviews by location | Q `locationId,type,sort,page:int`, all required | 200 `{items:FeedbackItem[],totalPages:int,currentPage:int}` | 400 invalid query. |
| `POST /feedback` | None | Intended customer or anonymous reviewer. Body supplies identity | B FeedbackWrite | 200 FeedbackItem | 400 invalid booking or rating. 403 resolved role. 409 type already exists for booking. |
| `PUT /feedback` | Cognito | Account subject must match a supplied non-null userId. Stored ownership unchecked | B FeedbackWrite | 200 Message | 400 invalid input or missing review of this type. 401 missing subject. 403 identity mismatch. |

**FeedbackWrite** = `{reservationId,userId?:string?,comment?:string?,rating:int,type:int}`. Rating is 1 through 5. Type is 0 Service or 1 CuisineExperience. **FeedbackItem** = `{reservationId,locationId,userId:string?,comment:string?,rating:int,createdAt:time,type:int,username:string?}`. Read handlers resolve the display name or use `Anonymous User`.

The query accepts feedback type and sort as case-insensitive names or numeric enum values. Sort values are 0 TopRatedFirst, 1 LowRatedFirst, 2 NewestFirst and 3 OldestFirst. Page starts at 1. Filter by type, sort and take up to four items. Compute `totalPages` from all reviews at the location before the type filter. Return an empty list and zero pages for a location with no reviews.

Derive location via reservation → table → location. Record `createdAt` in UTC. Creation allows one rating per reservation and type. Its role check rejects every resolved role, including Customer. A null role passes this check. An omitted user ID or an identity lookup without a recognized role yields a null role. Read handlers display `Anonymous User` for an unknown author. An update finds a review by reservation and type and replaces only comment and rating. QR issuance and authorization of feedback mutations for a public release are separate decisions. [Release decisions](#release-decisions)

## Reports and notifications

| Operation | Gateway | Actor and scope | Request | Success | Errors |
|---|---|---|---|---|---|
| `GET /reports/generate` | Cognito | Any account, any location. History belongs to caller | Q GenerateQuery | 200 ServiceRow[] or SalesRow[], or text `Reports were not found` | 400 text for invalid query. 401 missing subject. 404 unknown location. |
| `GET /reports/download` | Cognito | Any account, caller's matching history | Q DownloadQuery | 200 attachment in selected format | 400 invalid type, range or missing location. 401 missing subject. 500 if no history row exists. |
| `GET /reports` | Cognito | Any account, own history | — | 200 ReportKey[] | 401 missing subject. |
| `GET /notifications` | Cognito | Unread notifications for subject, intended for waiters | — | 200 Notification[], up to 20 in repository order, without pagination | 403 missing subject. |
| `PATCH /notifications/{id}/read` | Cognito | Notification recipient only | — | 200 Message | 400 invalid ID or missing subject in handler. 403 wrong recipient. 404 absent notification. |

**GenerateQuery** requires `locationId`, `startDate:date` and `endDate:date`. Start must be on or before end. Optional `type` defaults to Service. Send `0` or `Service` for staff performance and `1` or `Sales` for location sales. The parser accepts names without case sensitivity. Generation returns matching saved rows when available. Otherwise it computes and stores rows from the location's aggregates. For HTTP 200 with `text/plain` and body `Reports were not found`, display the empty state. Decode a JSON row array for a populated result. [Report calculations and storage](platform.md)

**DownloadQuery** requires `locationId`. Optional fields are `type`, `startDate:date`, `endDate:date` and `format`. Type defaults to Service. Missing or unparseable dates default individually to UTC today minus seven days and UTC today, respectively. History selection includes periods wholly contained in the requested range. Generate history before downloading. Use lowercase `csv`, `pdf` or `excel`. An absent or unrecognized format selects CSV.

**ReportKey** = `{startDate:date,endDate:date,userId,locationId,locationName,reportType:int}`. History lists one entry per user, location, period and type. Report rows contain all ReportKey fields. The discriminator reportType is numeric.

- **ServiceRow** adds `{waiterId,waiterName,waiterEmail,workingHours:number,totalOrders:int,avgServiceFeedback:number,minServiceFeedback:number,deltaAvgServiceFeedback:number,deltaTotalOrders:number}`.
- **SalesRow** adds `{totalOrders:int,avgCuisineFeedback:number,minCuisineFeedback:number,revenue:number,deltaAvgCuisineFeedback:number,deltaRevenue:number}`.
- **Notification** = `{id,message,orderId:string?,reservationId:string?,createdAt:time,isRead:bool}`.

### Report download example

Generate sales history for a location, then request the same period with the same account. With a matching row, the CSV exchange looks like this.

```http
GET /reports/download?locationId=location-example&type=1&startDate=2030-12-01&endDate=2030-12-07&format=csv
Authorization: Bearer <idToken>

HTTP/1.1 200 OK
Content-Type: text/csv
Content-Disposition: attachment; filename="report_2030-12-01-2030-12-07.csv"

Location,Total Orders,Revenue,Average Cuisine Feedback,Minimal Cuisine Feedback,Delta Avg Cuisine Feedback,Delta Revenue
Example location,4,80.00,4.50,4.00,0%,0%
```

| Query format | Content-Type | Attachment extension | Lambda proxy body | HTTP client |
|---|---|---|---|---|
| `csv` | `text/csv` | `.csv` | UTF-8 text, isBase64Encoded false | Read text |
| `pdf` | `application/pdf` | `.pdf` | Base64, isBase64Encoded true | Read PDF bytes as a blob |
| `excel` | `application/vnd.ms-excel` | `.xls` | Base64, isBase64Encoded true | Read binary workbook as a blob |

Use `report_<first-row-start>-<first-row-end>.<extension>` in Content-Disposition. For example, changing `format=csv` to `format=pdf` selects `report_2030-12-01-2030-12-07.pdf` for the row above. Configure binary media handling at the gateway and check that the browser receives file bytes. The proxy encoding flag belongs to the integration response.

## Client error rules

| Signal | Wire and client behavior |
|---|---|
| 400 | Usually `{"error":"…" }`. Display the server text. Booking creation treats a message containing `overlap` as a slot conflict. Guest validation can return `{message,errorCode}`. Required-property validation can return `{title,errors:{<field>:string[]}}`. |
| 401 | Account calls prompt sign-in. Session calls ask the guest to reopen the invite. A well-formed token for a different session fails with 401. A malformed base64 value can reach the generic 500 handler. |
| 403 | Display a permission error. Distinguish authenticated callers outside a resource's scope from expired credentials. |
| 404 | Display a missing-resource message. The account interceptor passes order 404 to the caller without a global error toast. Reservation screens can treat this as no pre-order. |
| 409 | Display the conflict and keep the current input. Examples include overlapping reservation edits, duplicate feedback and a cart submission after the group closes. |
| 410, 422 | The invite screen treats 404 or 410 as expired. The common client handles 422 as validation. These client branches do not establish server responses for the listed routes. |
| 500, 503 or transport failure | Display a server or retry message. For other statuses, use the returned string, `error` or `message` when available. Re-read state before retrying a mutation with an uncertain outcome. |

Coded guest errors use exact strings `GroupReservationExpired`, `GroupReservationSubmitted`, `GuestLimitExceeded`, `GuestSessionExpired`, `OwnerSessionNotDeletable` and `Unknown`. A full invite returns 400 `{"message":"Guest limit exceeded for this reservation.","errorCode":"GuestLimitExceeded"}`. Map that code to the full-table view. Map expired, submitted or expired-session codes to the closed-invitation view. Keep the HTTP 400 status on these validation responses. Offer retry on a transport or service failure.

Guest dish changes use ordinary 409 errors for a closed or submitted group. A change to an already submitted personal cart can return coded 400 `Unknown`. Submitting that cart again returns 409. Update local quantities only after the server returns success. Owner deletion returns the new snapshot so the UI can replace its guest list and total.

## Release decisions

Use the operation tables for the initial isolated build. Before public release, record the policy for each item below. For an approved change, update the affected operation, client and acceptance cases together. [Decision register](README.md#decisions-and-missing-inputs)

| Decision | Proposed release behavior and acceptance check |
|---|---|
| Management writes | Require an administrative role for waiter assignment/removal and catalog provisioning. Choose whether location waiters can manage their own tables and menus. Enforce that location on every permitted staff operation, including forced removal. Test anonymous, customer, other-location waiter and authorized staff cases. Preserve each authorized success body and status. |
| Booking and private reads | Restrict reservation detail and reservation feedback to the owner or assigned staff. Restrict invite-token lookup to the owner. Restrict order detail and reservation status changes for waiters to assigned bookings. Decide who can read profile images, user names and waiter locations. Define the minimum fields for public location reviews. Check two unrelated accounts and two locations. |
| Guest access | Decide if group status may remain public by group ID. Decide whether creation requires proof of an invitation in addition to a group ID. Preserve guest-only access to a personal menu and cart. Keep owner list, removal and consolidation bound to the reservation owner. |
| Feedback mutations and QR | Choose account-only reviews or reservation-scoped anonymous reviews. Derive identity from authenticated claims or a scoped token. Check ownership on creation and edit. Defer QR issuance in the initial build. A future `GET /feedback/token?reservationId=…` would need an issuer role, token format, scope, expiry, reuse policy, redemption rule and errors. The 69 operations cover feedback creation, edit and retrieval without QR issuance. |
| Report roles | The UI requires Admin. The three server routes require only an account and scope history by subject. Decide whether Admin alone may generate, list and download, or whether scoped staff may also do so. Enforce the approved role and location on all three. Test file access with a second account. |
| Error responses and write conditions | Define 401 for malformed guest credentials, 400 for missing dish-change bodies and 404 for missing linked resources. Handle missing dishes in stored carts. Condition guest writes and removal on a live session and an open group. Test both the error shape and the visible client state. |
| Reservation transitions | Enforce assignment and valid numeric transitions. Reject no-op and terminal changes. Define retries for completion if report delivery fails after the status write. Preserve the 200 message on a valid change. |
| Report responses and downloads | The initial contract uses HTTP 200 text for an empty generation. Specify a response for missing download history if replacing the 500. Version any change to the empty-generation shape. Test CSV text and binary downloads through the deployed gateway. |

## Contract checks

Use the operation tables as the expected inventory. At M2a, extract method and path from the registry. Extract method, path and operation security from `service/openapi.json`. At M2c, repeat the comparison against the rendered gateway. Use `cognito_authorizer` for Cognito and an empty security array for None. The guest bearer check runs inside the handler.

API Gateway permits one variable child per resource. Use `{id}` under `/locations` in both OpenAPI documents. Declare `id` as the required path parameter. For the two routes below, the registry matches the request path and passes the value to the handler as `locationId`.

| Method | Handler template | OpenAPI and gateway template |
|---|---|---|
| `DELETE` | `/locations/{locationId}/dishes/{dishId}` | `/locations/{id}/dishes/{dishId}` |
| `GET` | `/locations/{locationId}/tables/all` | `/locations/{id}/tables/all` |

Apply only these two mappings when comparing declarations. Compare every other segment and parameter exactly, including case. Fail on missing, extra or duplicate pairs and incorrect gateway access. Check the 51 OPTIONS preflights separately. For example, dispatch `GET /locations/L/tables/all` locally and assert the handler receives `locationId=L`. Generate expected values from the operation tables independently of production code.

At M7e, repeat the declaration checks. Run one successful request per operation through the Lambda entry point. Run the applicable role, validation and conflict cases.

| Section | Distinct operations |
|---|---:|
| Accounts and profiles | 9 |
| Locations, tables and waiters | 16 |
| Dishes | 6 |
| Reservations | 8 |
| Personal orders and waiter actions | 9 |
| Group invitations and guest carts | 13 |
| Feedback | 3 |
| Reports and notifications | 5 |
| **Total** | **69** |

Assert numeric booking and order statuses, the 200 session-creation response and its PascalCase keys. Test a customer call, a session call and an owner call using separate credentials. On a test deployment, check authorizer rejection, browser preflight, the report file MIME type and binary bytes. [Acceptance journeys](acceptance.md) · [Deployment checks](platform.md)
