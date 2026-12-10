# M2a — HTTP declarations and dispatch

M2a reserves the 69 product operations in the API Lambda and describes their public HTTP contracts in OpenAPI 3.0. The routing checks use recording handlers. Each feature owner later supplies its business handler, rejection tests and stored-effect evidence. M1d.2 r3 and SERVICE-BOOT.DISCOVER r1 passed. The planning approval is recorded in [build progress](../build-progress.md#approved-m2aplan-r2).

## Dispatch and wire contract

Build the route registry once per Lambda execution environment. Both the default Lambda constructor and the test harness must use the production route matcher. Inject recording handlers behind selected registered operations so tests exercise handler selection through `FunctionHandler`. Preserve the existing injectable entry point. Keep the path captures, query map, headers, body and authorizer claims local to the current invocation.

Index by uppercased HTTP method. Trim trailing slashes, compare path literals case-sensitively and require a whole-path match. Each named parameter consumes exactly one nonempty segment. Prefer a literal route over an overlapping parameterized route regardless of registration order. For an unmatched pair return 404, `application/json` and `{"error":"Not Found"}`. Return the documented domain status and body for a known failure. Handle unexpected exceptions centrally with a generic 500 response. [Lambda dispatch contract](../build-plan/api-contract.md#api-lambda)

Declare every product method once. The empty security array identifies gateway authorization `NONE`. Cognito operations explicitly declare `[{"cognito_authorizer":[]}]` using an `apiKey` in the `Authorization` header. The applicable guest session operations declare empty gateway security and describe the separate session bearer in the operation. Account requests carry an ID token. The handler obtains the account identity from gateway claims. Password change also carries the access token in the request body. Owner group operations use the account ID token. [Public OpenAPI rules](../build-plan/platform.md#build-the-deployment-manifests)

For each ledger declaration, compare the contract row independently to the registry and to the public OpenAPI operation. A test can enumerate dictionary entries and JSON properties, checking for duplicates before constructing sets. Compare the sets in both directions. Count 69 methods and 51 templates, with 41 Cognito and 28 `NONE` operations. Section totals in source order are 9, 16, 6, 8, 9, 13, 3 and 5. Obtain expected values from the eight source tables. Registry or OpenAPI output used as a fixture for the other artifact would hide shared mistakes. [Contract checks](../build-plan/api-contract.md#contract-checks)

The registry retains `locationId` for `DELETE /locations/{locationId}/dishes/{dishId}` and `GET /locations/{locationId}/tables/all`. In their public OpenAPI templates the first parameter is the required path string `id`. Bind `locationId=L` at both recording handlers and `dishId=salad` at the DELETE handler. Every other path segment and parameter compares exactly, including case.

Use request and response types that preserve the field spelling and JSON token kind for each operation. Document each query field, request body, required property, nullable field, array item, success and error status, media type and alternate response. Resolve all schema references. Use the DTO definitions under each linked source table for named shapes. Dates use `YYYY-MM-DD` and request instants use UTC with `Z`. Preserve the 200 session creation fields `SessionId` and `SessionToken`, PascalCase invite fields, list `Fats`, detail `fats`, integer reservation and order statuses and integer item states. Represent optional input and explicit null independently. The common errors in the packet apply to every operation, including the generic 500. Gateway rejection on a Cognito operation occurs before the handler. [Wire conventions](../build-plan/api-contract.md#reading-the-tables) · [Client error rules](../build-plan/api-contract.md#client-error-rules)

Use `application/json` for JSON objects, arrays and quoted string scalars. Use `text/plain` for bare text such as `Reports were not found`. Preserve `{error}`, `{message}`, coded guest errors and structured required-field errors as documented. For CSV return UTF-8 text with a false base64 flag. PDF and XLS return base64 of the original file bytes with a true flag. Preserve the format-specific MIME type and the `Content-Disposition` filename `report_<first-row-start>-<first-row-end>.<extension>`. The proxy encoding flag is part of the Lambda response. [Download formats](../build-plan/api-contract.md#report-download-example)

For `API-DECL-POST-REGISTER` and the registration check in `API-OPENAPI-SCHEMAS`, inspect the HTTP 200 `application/json` schema before dereferencing it. Require a direct `$ref` with the exact value `#/components/schemas/Message`. Resolve that reference in the same document. The target must declare an object, include `message` in `required`, and define `properties.message` as a non-null string. In OpenAPI 3.0, `nullable` may be absent or `false` on that string.

A correct direct reference and target pass. A wrong reference to a lookalike component, a missing target, an inline response schema, a Boolean, optional or nullable `message`, and a `oneOf` or `anyOf` response wrapper all fail. A single compatible branch still fails. An `allOf` wrapper also fails the direct-reference check.

This rule supersedes the earlier instruction that compatible registration unions must pass. Apply it only to this operation, status and media type. Keep both profile-image operations' JSON string and `{presignedUrl}` alternatives, and report generation's `ServiceRow[]`, `SalesRow[]` and `text/plain` alternatives. Preserve report-download, registry, route, wire-format, error-response and other endpoint checks.

## Fixtures and ownership of evidence

Use an independent synthetic gateway request, fake Lambda context and fresh recording handler for each case. Reuse the same dispatcher only for the invocation-isolation case and give each request distinct inputs. Use C for a customer or reservation owner, W for a waiter and J for an independent guest. The fixture clock is `2030-01-07T10:00:00Z` whenever an instant is required. The fixture handlers record arguments and return a selected response or raise a selected error. All M2a checks expect zero storage changes, queue messages, emails and external client calls. [Ledger cases](../acceptance-ledger.md) · [Acceptance fixtures](../build-plan/acceptance.md#run-the-cases)

The inventory below records each feature's eventual business effects. The future owner exercises the applicable success and each specified rejection through the Lambda. M2b owns storage declarations. M2c compares the rendered gateway and its 51 preflights. M7e requires one real feature success through the local Lambda for each operation. Browser behavior belongs to its owning UI slice. M9 uses the named environment for gateway authorization, CORS/preflight, real credentials, file bytes and business effects. Local-only injected faults are identified in the ledger. This slice needs no external input or change to a packet decision. [Operation assignments](../build-plan/README.md#http-operation-assignments)

## Operation inventory

Each operation below is the method and template from the source table and the required registry entry. The public path cell says **Same** where OpenAPI uses that exact template. The owner is the later feature slice. B denotes a JSON body and Q denotes query parameters. Named types expand to the definitions in the linked table section.

### Accounts and profiles

[HTTP contract and type definitions](../build-plan/api-contract.md#accounts-and-profiles)

| Registry operation | Public path | Owner | Gateway | Actor / credential | Request | Success | Documented rejections | Feature reads, writes or emissions |
|---|---|---|---|---|---|---|---|---|
| `POST /register` | Same | M3a | NONE | Visitor creates own account in Customer group. Anonymous request. | B `{firstName,lastName,email,password,confirmPassword}` | 200 `application/json`, direct `$ref` to `#/components/schemas/Message` | 400 invalid fields or mismatch. 500 registration, confirmation or group failure, including duplicate signup. | Create the Cognito user by email, confirm it and add it to Customer. |
| `POST /signin` | Same | M3a | NONE | Account holder. Anonymous request. | B `{email,password}` | 200 `{message,idToken,accessToken}` | 400 invalid input. 401 invalid credentials. | Authenticate the supplied credentials with Cognito and issue the account tokens. |
| `GET /me` | Same | M3a | Cognito | Own account by subject and username. Uses the account ID token. | — | 200 User | 401 missing identity claims. | Read the caller's Cognito attributes and select the role from the recognized groups. |
| `PUT /me` | Same | M3b | Cognito | Own account by subject and email claim. Uses the account ID token. | B `{firstName,lastName}` | 200 Message | 400 invalid names. 401 missing claims. Identity service failure can propagate. | Update the caller's given and family names in Cognito. |
| `PUT /me/change-password` | Same | M3b | Cognito | Account identified by body access token. Uses the account ID token and a body access token. | B `{oldPassword,newPassword,accessToken}` | 200 Message | 400 invalid body or empty old password. Provider rejection can surface as 500. | Change the caller's Cognito password using the supplied access token. |
| `GET /users` | Same | M3d | Cognito | Waiter searches account directory. Uses the account ID token. | Q `fullName` required | 200 User[] | 400 invalid name. 403 missing Waiter role. | Search Cognito users by name. |
| `GET /users/{id}/profile-image` | Same | M3b | NONE | Anyone with a user ID. Anonymous request. | — | 200 `{presignedUrl}` or JSON string `"Profile image is not uploaded so far."` | 400 missing ID. | Read ProfileImages[userId] and sign its private S3 object for one hour when present. |
| `PUT /me/profile-image` | Same | M3b | Cognito | Own image by subject. Uses the account ID token. | B `{base64Image}` | 200 JSON string `"Photo was uploaded successfully!"` or `{presignedUrl}` for identical content | 400 null payload. 401 missing subject. Malformed image data can yield 500. | Store the private object at profile-img/user_{sub} and map ProfileImages[sub] to that key. Identical content returns its signed URL. |
| `GET /users/{id}/name` | Same | M3b | Cognito | Any account, any user ID. Uses the account ID token. | — | 200 `{name}`, fallback `{"name":"Anonymous User"}` | 400 missing ID. | Resolve the user's display name from Cognito. |

### Locations, tables and waiters

[HTTP contract and type definitions](../build-plan/api-contract.md#locations-tables-and-waiters)

| Registry operation | Public path | Owner | Gateway | Actor / credential | Request | Success | Documented rejections | Feature reads, writes or emissions |
|---|---|---|---|---|---|---|---|---|
| `POST /locations` | Same | M3c | NONE | Anyone can create a location. Anonymous request. | B LocationWrite | 201 Location | 400 body or occupancy. | Create Locations[id] and associate the catalog image when supplied. |
| `GET /locations` | Same | M3c | NONE | Public catalog. Anonymous request. | — | 200 Location[] | 400 serialization error. 503 database failure. | Read Locations, count each location's tables and average its feedback. |
| `GET /locations/{id}/dishes` | Same | M3e | NONE | Public menu for location. Anonymous request. | — | 200 DishListItem[], empty for no linked dishes | 400 missing ID. 404 location absent. | Read Locations[id].specialtyDishIds and the linked Dishes[id] rows. |
| `GET /locations/{id}` | Same | M3c | NONE | Public catalog. Anonymous request. | — | 200 Location | 400 missing ID. 404 location absent. | Read Locations[id] with the derived table count and feedback mean. |
| `PUT /locations/{id}` | Same | M3c | Cognito | Any account, any location. Uses the account ID token. | B LocationWrite | 200 Location | 400 invalid input or missing location. | Update Locations[id], including the supplied catalog fields and optional image. |
| `DELETE /locations/{id}` | Same | M3c | Cognito | Any account, any location. Uses the account ID token. | Q `force?:bool`, default false | 200 Message | 400 missing location or dependencies without force. | Remove Locations[id]. Forced removal also removes dependent tables and waiter assignments. |
| `DELETE /locations/{locationId}/dishes/{dishId}` | `/locations/{id}/dishes/{dishId}` | M3e | Cognito | Waiter, any location. Uses the account ID token. | — | 200 Message after removing the dish ID from the location's specialty list | 400 missing path ID, location or menu link, including repeated removal. 403 role. | Remove dishId from Locations[locationId].specialtyDishIds. Retain the dish row. |
| `POST /tables` | Same | M3c | NONE | Anyone can create a table for a location. Anonymous request. | B `{locationId,capacity:int,tableNumber:int}` | 201 Table | 400 text for invalid body, blank location or nonpositive numbers. | Create Tables[id] with locationId, tableNumber and capacity. |
| `GET /available-tables` | Same | M4a | NONE | Public availability across matching locations. Anonymous request. | Q `locationId?,capacity?:int,startTime?:time` | 200 Table[] | 400 `{message}` for past start. | Read matching tables and their Reserved bookings to find a 90-minute gap. |
| `GET /tables/{id}/available-time-slots` | Same | M4a | NONE | Public availability for table. Anonymous request. | Q `startTime:time` required | 200 `{start:time,end:time}[]` | 400 missing ID or invalid time. | Read Reservations by tableId to calculate slots. Include cancelled rows. |
| `GET /locations/{locationId}/tables/all` | `/locations/{id}/tables/all` | M3c | Cognito | Waiter, any location. Uses the account ID token. | — | 200 Table[] | 400 missing location ID. 403 role. | Read Tables by locationId. |
| `PUT /tables/{id}` | Same | M3c | Cognito | Waiter, any table. Uses the account ID token. | B `{tableNumber:int,capacity:int}` | 200 Table | 400 missing ID, empty body or absent table. 403 role. Malformed JSON can yield 500. | Update Tables[id] with the supplied number and capacity. |
| `DELETE /tables/{id}` | Same | M3c | Cognito | Waiter, any table. Uses the account ID token. | — | 200 Message | 400 absent table or active upcoming reservations. 403 role. | Remove Tables[id] after the reservation check. |
| `POST /waiters` | Same | M3d | NONE | Anyone can assign a registered user to a location. Anonymous request. | B `{email,locationId}` | 200 Message | 400 invalid input. 404 unknown user. 409 already assigned. | Resolve the email to a subject, create Waiters[userId] and add Waiter membership in Cognito. |
| `GET /waiters/{userId}/location` | Same | M3d | NONE | Anyone with waiter ID. Anonymous request. | — | 200 `{locationId}` | 400 invalid ID. 404 no assignment. | Read Waiters[userId].locationId. |
| `DELETE /waiters` | Same | M3d | NONE | Anyone can remove a waiter assignment. Anonymous request. | B `{email,locationId}` | 200 Message | 400 invalid input. 404 unknown waiter or user. | Remove Waiters[userId] and its Cognito Waiter membership. |

### Dishes

[HTTP contract and type definitions](../build-plan/api-contract.md#dishes)

| Registry operation | Public path | Owner | Gateway | Actor / credential | Request | Success | Documented rejections | Feature reads, writes or emissions |
|---|---|---|---|---|---|---|---|---|
| `POST /dishes` | Same | M3e | NONE | Anyone can create dishes and link locations. Anonymous request. | B DishWrite | 201 Dish | 400 invalid body. 404 unknown location, possibly after dish creation. | Create Dishes[id] and append the ID once to each supplied location's specialty list. A missing location can leave the dish saved. |
| `GET /dishes` | Same | M3e | NONE | Public catalog. Anonymous request. | Q `dishType?,sortBy?,name?` | 200 DishListItem[] | Common failures only. | Read and filter Dishes. Popularity sorting counts order lines. |
| `GET /dishes/popular` | Same | M3e | NONE | Public catalog. Anonymous request. | — | 200 DishListItem[] | Common failures only. | Read all Dishes in scan order. |
| `GET /dishes/{id}` | Same | M3e | NONE | Public catalog. Anonymous request. | — | 200 Dish | 400 missing ID. 404 dish absent. | Read Dishes[id]. |
| `PUT /dishes/{id}` | Same | M3e | Cognito | Any account, any dish. Uses the account ID token. | B DishWrite | 200 Dish | 400 invalid input or absent dish. | Update Dishes[id] and add links to the supplied locations. |
| `DELETE /dishes/{id}` | Same | M3e | Cognito | Any account, any dish. Uses the account ID token. | Q `force?:bool`, default false | 200 Message | 400 absent dish or linked locations without force. | Remove Dishes[id]. Forced removal also removes its location links. |

### Reservations

[HTTP contract and type definitions](../build-plan/api-contract.md#reservations)

| Registry operation | Public path | Owner | Gateway | Actor / credential | Request | Success | Documented rejections | Feature reads, writes or emissions |
|---|---|---|---|---|---|---|---|---|
| `POST /reservations` | Same | M4b | Cognito | Any authenticated non-Waiter books for self. A Waiter books at the assigned location. Uses the account ID token. | B Booking | 201 Reservation | 400 invalid time, table, capacity or overlap. 401 missing subject. 403 wrong location. | Save Reservations[id], append the ID to Waiters[userId].reservations and create an Open group for a party of at least two. |
| `GET /reservations` | Same | M4b | Cognito | Waiter sees assigned bookings. Customer sees own bookings. An Admin-only account receives 403. Uses the account ID token. | — | 200 Reservation[] | 401 missing subject. 403 missing permitted group. | Query Reservations by waiterId or customerId. Join table, order and group values for the list fields. |
| `GET /reservations/{reservationId}` | Same | M4b | Cognito | Any account with subject, any reservation. Uses the account ID token. | — | 200 Reservation | 400 missing ID. 401 missing subject. 404 missing reservation. Missing related records can yield 500. | Read Reservations[reservationId] and related location, table and pre-order information. |
| `PATCH /reservations/{reservationId}/status` | Same | M6d | Cognito | Waiter role, any reservation. Uses the account ID token. | B `{newStatus:int}` | 200 Message | 400 invalid body, target Reserved or completion without feedback. 403 role. 404 missing reservation. | Save the numeric reservation status. Close an existing customer-linked group for statuses 1–3. Completion requires feedback and emits the report message with zero revenue. |
| `GET /reservations/{reservationId}/feedback` | Same | M6c | NONE | Anyone with reservation ID. Anonymous request. | — | 200 `{service:FeedbackItem?,cuisineExperience:FeedbackItem?}` | 400 missing ID. Empty result has two null fields. | Read Feedback by reservationId and return the Service and CuisineExperience entries. |
| `DELETE /reservations` | Same | M4c | Cognito | Owner or assigned waiter. Uses the account ID token. | B `{id}` | 200 Message | 400 missing ID or too late. 401 missing subject. 403 wrong caller. 404 missing reservation. 503 database failure. | Cancel Reservations[id], close its customer-linked group, cancel its active order and remove the ID from the waiter's list. Check each record on partial failure. |
| `PUT /reservations` | Same | M4c | Cognito | Owner or assigned waiter. Uses the account ID token. | B `{reservationId,startTime:time,endTime:time,guestCount?:int}` | 200 Reservation | 400 invalid time or capacity. 401 missing subject. 403 wrong caller. 404 reservation, table or location absent. 409 overlap. | Save Reservations[reservationId] before synchronizing the customer-owned Reserved booking's group with the new seat count. |
| `PATCH /reservations/{reservationId}/table` | Same | M6a | Cognito | Assigned waiter, both tables at waiter's location. Uses the account ID token. | B `{tableId}` | 200 Reservation | 400 invalid table, capacity or overlap. 401 missing subject. 403 assignment. 404 missing booking. | Update Reservations[reservationId].tableId after checking both tables, assignment, capacity and overlap. |

### Personal orders and waiter actions

[HTTP contract and type definitions](../build-plan/api-contract.md#personal-orders-and-waiter-actions)

| Registry operation | Public path | Owner | Gateway | Actor / credential | Request | Success | Documented rejections | Feature reads, writes or emissions |
|---|---|---|---|---|---|---|---|---|
| `GET /orders` | Same | M4d | Cognito | Orders for calling customer subject. Uses the account ID token. | — | 200 Order[], excludes Cancelled | 401 missing subject. | Query Orders by customerId and exclude Cancelled. |
| `GET /orders/{reservationId}` | Same | M4d | Cognito | Order customer or any waiter. Uses the account ID token. | — | 200 Order | 400 missing ID. 403 wrong caller. 404 no order. | Read Orders by reservationId, with the caller's access check. |
| `POST /orders` | Same | M4d | Cognito | Reservation owner while Reserved, assigned waiter while InProgress. Uses the account ID token. | B `{reservationId,orderItems:ItemWrite[]}` | 201 Order | 400 invalid dishes, booking, cutoff or existing active order. 401 missing subject with groups present. 403 wrong owner or assignment. 500 missing groups claim. | Create Orders[orderId,customerId]. Customer creation also saves an unread notification for the waiter after the order write. |
| `PUT /orders/{reservationId}` | Same | M4d | Cognito | Same owner or waiter scope as creation. Uses the account ID token. | B `{orderItems:ItemWrite[]}` | 200 JSON string | 400 missing subject with groups present, invalid state, dishes, cutoff or absent order. 401 missing groups claim. 403 wrong caller. 404 missing booking. | Replace the order's items and reset each item state to Pending. |
| `DELETE /orders/{reservationId}` | Same | M4d | Cognito | Reservation owner. Uses the account ID token. | — | 200 JSON string `"Pre-order canceled successfully."` | 400 invalid ID or absent order. 401 missing subject. 403 wrong owner. 404 missing booking. | Set the linked order status to Cancelled (2). |
| `POST /orders/{reservationId}/submit` | Same | M4e | Cognito | Reservation owner. Uses the account ID token. | — | 200 JSON string `"Pre-order submitted successfully."` | 400 absent order. 401 missing subject. 403 wrong owner. 404 missing booking. | Set the linked order status to SubmittedByCustomer (3). |
| `POST /orders/{reservationId}/unsubmit` | Same | M4e | Cognito | Reservation owner. Uses the account ID token. | — | 200 JSON string `"Pre-order unsubmitted successfully."` | 400 absent order or cutoff. 401 missing subject. 403 wrong owner. 404 missing booking. | Set the linked order status to Created (0). |
| `PATCH /reservations/{reservationId}/order/confirmations/{dishId}` | Same | M6b | Cognito | Assigned waiter, dish on reservation's order. Uses the account ID token. | — | 200 Message | 400 missing order, ID or cutoff. 401 missing subject. 403 role or assignment. 404 absent booking or dish. | Set the matching dish line to Confirmed (1). When all lines have decisions and one is confirmed, set the order to Submitted (1). |
| `PATCH /reservations/{reservationId}/order/cancellations/{dishId}` | Same | M6b | Cognito | Assigned waiter, dish on reservation's order. Uses the account ID token. | — | 200 Message | 400 missing order, ID or cutoff. 401 missing subject. 403 role or assignment. 404 absent booking or dish. | Set the matching dish line to Canceled (2). Apply the same all-lines-decided and at-least-one-confirmed rule for the order status. |

### Group invitations and guest carts

[HTTP contract and type definitions](../build-plan/api-contract.md#group-invitations-and-guest-carts)

| Registry operation | Public path | Owner | Gateway | Actor / credential | Request | Success | Documented rejections | Feature reads, writes or emissions |
|---|---|---|---|---|---|---|---|---|
| `GET /reservations/{reservationId}/invite-token` | Same | M5a | Cognito | Any account, any eligible reservation. Uses the account ID token. | — | 200 `{token}` | 404 missing reservation. 400 coded for solo, expired or submitted. 500 if eligible booking lacks group. | Read the eligible booking and the linked group's stored invite token. |
| `GET /guest/invites/{token}` | Same | M5a | NONE | Visitor with group invite token. Anonymous request. | — | 200 Invite | 400 missing token, expired group or capacity reached. 404 unknown token. | Read GroupReservations by reservationToken, booking, table, location and inviter to build the invite. |
| `POST /guest/sessions` | Same | M5a | NONE | Visitor with group ID. The owner occupies one seat. Anonymous request. | B `{groupReservationId,guestName}` | 200 `{SessionId,SessionToken}` | 400 invalid body or coded group, booking or seat failure. | Save GuestSessions[guestSessionId] for the group with the hash of the new token and return the original token to that guest. |
| `GET /guest/sessions/{guestSessionId}` | Same | M5b | NONE | Session bearer, own cart. Uses the session’s bearer. | — | 200 Cart | 401 invalid bearer. 404 missing session (JSON string on lookup failure). 500 if a saved dish disappeared. | Read the bound GuestSessions row and its dish prices. |
| `GET /guest/sessions/{guestSessionId}/menu` | Same | M5b | NONE | Session bearer, group's location. Uses the session’s bearer. | — | 200 GuestMenu | 400 invalid ID or coded invalid session/group. 401 invalid bearer. 403 forbidden. 404 missing group. | Read the guest's group/location and union specialty IDs with directly linked dishes. An empty union uses the full catalog. |
| `POST /guest/sessions/{guestSessionId}/dishes` | Same | M5b | NONE | Session bearer, own editable cart. Uses the session’s bearer. | B Delta | 200 Message | 400 invalid delta, unavailable dish or submitted cart. 401 invalid bearer. 409 closed or submitted group. | Increase the quantity in GuestSessions[guestSessionId].dishes for an available menu item. |
| `DELETE /guest/sessions/{guestSessionId}/dishes` | Same | M5b | NONE | Session bearer, own editable cart. Uses the session’s bearer. | B Delta | 200 Message | 400 invalid delta, absent dish or submitted cart. 401 invalid bearer. 409 closed or submitted group. | Decrease the quantity in GuestSessions[guestSessionId].dishes and remove the item when exhausted. |
| `POST /guest/sessions/{guestSessionId}/submit` | Same | M5b | NONE | Session bearer, own editable cart. Uses the session’s bearer. | — | 200 Message `{"message":"Cart submitted successfully."}` | 400 empty cart or unavailable dish. 401 invalid bearer. 404 missing path ID. 409 submitted cart or closed/submitted group. | Save isSubmitted and the UTC submittedAt on GuestSessions[guestSessionId]. |
| `GET /guest/groups/{groupReservationId}/status` | Same | M5c | NONE | Anyone with group ID, including owner UI. Anonymous request. | — | 200 GroupStatus | 400 missing ID. 404 unknown group. | Read group, booking, guest carts and the owner's active personal items to compute counts and the live UTC bonus preview. |
| `GET /reservations/{reservationId}/guest-session-id` | Same | M5a | Cognito | Reservation owner. Uses the account ID token. | — | 200 `{guestSessionId}` | 400 missing ID. 401 missing subject. 403 wrong owner. 404 reservation or group absent. | Read or create GuestSessions[owner-{groupReservationId}] for the owner. |
| `GET /guest/groups/{groupReservationId}/sessions` | Same | M5c | Cognito | Reservation owner. Uses the account ID token. | — | 200 Snapshot | 400 missing ID. 401 missing subject. 403 wrong owner. 404 reservation or group absent. | Read guest cart totals and the owner's separate subtotal. After group submission subtract submitted guest quantities from matching merged active lines. |
| `DELETE /guest/groups/{groupReservationId}/sessions/{guestSessionId}` | Same | M5d | Cognito | Owner removes a guest of this open group. Uses the account ID token. | — | 200 updated Snapshot | 400 owner seat, expired or submitted group. 401 missing subject. 403 wrong owner. 404 absent or mismatched session/group/booking. | Delete the specified guest session and return the refreshed guest snapshot. |
| `POST /guest/groups/{groupReservationId}/submit` | Same | M5e | Cognito | Owner of body reservation, group must belong to it. Uses the account ID token. | B `{reservationId}` | 200 `{dishId,quantity:int}[]` | 400 empty, expired or already submitted. 401 missing subject. 403 wrong owner. 404 missing/mismatched group or reservation. | Condition on Open and atomically save Orders[orderId,customerId] with status 3 and the frozen bonus, plus GroupReservations[groupReservationId] as Submitted. Return only the guest quantities. |

### Feedback

[HTTP contract and type definitions](../build-plan/api-contract.md#feedback)

| Registry operation | Public path | Owner | Gateway | Actor / credential | Request | Success | Documented rejections | Feature reads, writes or emissions |
|---|---|---|---|---|---|---|---|---|
| `GET /feedback` | Same | M6c | NONE | Public reviews by location. Anonymous request. | Q `locationId,type,sort,page:int`, all required | 200 `{items:FeedbackItem[],totalPages:int,currentPage:int}` | 400 invalid query. | Query Feedback by locationId and creation time, then filter, sort and page. |
| `POST /feedback` | Same | M6c | NONE | Intended customer or anonymous reviewer. Body supplies identity. Anonymous request. | B FeedbackWrite | 200 FeedbackItem | 400 invalid booking or rating. 403 resolved role. 409 type already exists for booking. | Save Feedback[reservationId,createdAt] for one review per booking/type after deriving its location. |
| `PUT /feedback` | Same | M6c | Cognito | Account subject must match a supplied non-null userId. Stored ownership unchecked. Uses the account ID token. | B FeedbackWrite | 200 Message | 400 invalid input or missing review of this type. 401 missing subject. 403 identity mismatch. | Find the existing Feedback row by reservation and type. Change only its comment and rating. |

### Reports and notifications

[HTTP contract and type definitions](../build-plan/api-contract.md#reports-and-notifications)

| Registry operation | Public path | Owner | Gateway | Actor / credential | Request | Success | Documented rejections | Feature reads, writes or emissions |
|---|---|---|---|---|---|---|---|---|
| `GET /reports/generate` | Same | M7b | Cognito | Any account, any location. History belongs to caller. Uses the account ID token. | Q GenerateQuery | 200 ServiceRow[] or SalesRow[], or text `Reports were not found` | 400 text for invalid query. 401 missing subject. 404 unknown location. | Read matching ReportsHistory for the caller. When needed compute from Reports and save history rows under generated IDs. |
| `GET /reports/download` | Same | M7c | Cognito | Any account, caller's matching history. Uses the account ID token. | Q DownloadQuery | 200 attachment in selected format | 400 invalid type, range or missing location. 401 missing subject. 500 if no history row exists. | Read the caller's selected ReportsHistory rows and render the attachment. |
| `GET /reports` | Same | M7b | Cognito | Any account, own history. Uses the account ID token. | — | 200 ReportKey[] | 401 missing subject. | Read the caller's ReportsHistory and list distinct report keys. |
| `GET /notifications` | Same | M6a | Cognito | Unread notifications for subject, intended for waiters. Uses the account ID token. | — | 200 Notification[], up to 20 in repository order, without pagination | 403 missing subject. | Query Notifications by userId and return up to 20 unread rows. |
| `PATCH /notifications/{id}/read` | Same | M6a | Cognito | Notification recipient only. Uses the account ID token. | — | 200 Message | 400 invalid ID or missing subject in handler. 403 wrong recipient. 404 absent notification. | Set Notifications[id].isRead after checking its recipient. |

## Future steps and verification

| Step | Target | Observable result |
|---|---|---|
| PLAN-REVIEW | Plan and acceptance ledger | Independent comparison with all eight operation tables, assignments, wire shapes and fixture rules. |
| TEST | `service/tests/Restaurant.Tests/ApiContractTests.cs`, `RouteDispatchTests.cs`, `WireContractTests.cs` and existing `ApiHandlerTests.cs` in the same directory | Test data independent of production declarations. The first behavioral failure is the scaffold's 404 for `GET /dishes/popular`, where the selected recorder should return 200. Preserve the already-passing `GET /missing-fixture` case. Missing OpenAPI content is expected on the scaffold. A failed restore or tool lookup is an environment issue. |
| TEST-REVIEW | Authored tests and fixtures | Complete every independent check that remains possible and report the findings together by case ID. Inspect all 109 ledger definitions, registry and OpenAPI parity against the eight source tables, route dispatch through `FunctionHandler`, credentials, wire formats, report downloads and scaffold coverage. Run the approved restore, build, focused cases, literal-route probe and full suite wherever prerequisites permit. Record actual exits, warnings, discovered/passed/failed/skipped counts and failure reasons by case or reconciled cause. Identify each blocked check and its prerequisite. A passing TEST-REVIEW leads to a separate M2a.BUILD proposal. |
| BUILD | `service/openapi.json` and `service/dnapp/lambdas/api-handler/` files `Function.cs`, `RouteRegistry.cs`, `RouteDispatcher.cs` and `WireContracts.cs` | Wire the Lambda to the matcher and operation handlers. Provide all public declarations, HTTP wire types and proxy response serialization. The ledger defines the required outcomes. |
| REVIEW | Service and test artifacts | Independent verification of declarations, source/lockfile inventory, routing, serialization and the original scaffold cases. |

For the separately approved TEST, apply the declaration check to the registration operation, HTTP 200 and `application/json`. Other operations also use the success shape `Message`. The two registration case IDs reach the same operation check in `ApiContractTests.cs`.

| Existing matcher test | Registration amendment |
|---|---|
| `PublicSuccessSchemaAlternatives` | Retain the valid direct `Message` reference and wrapper rejection. Replace the registration-only inline and nested-union assertions, including the two positives `MessageWith(text)` and `MessageWith(Union(text))`, with direct-reference and target checks. Retain all profile-image and report assertions in this mixed-purpose theory. |
| `RegistrationSuccessAllOf` | Supersede all six registration-only rows that judge type order and nullability intersections inside an `allOf` wrapper. Cover nullable `message` on the actual referenced target and rejection of the response wrapper. |
| `RegistrationSuccessUnionParentType` | Supersede all eight registration-only root and property compatibility rows. Check both union keywords, including a wrapper around a single valid `Message` reference. The developer declined the r8 property-intersection expansion. |

For the separately approved service checks, run these commands from the repository root in order. Record exit codes, test totals, warnings and the applicable case IDs in the progress record.

```powershell
dotnet restore service/Restaurant.slnx --locked-mode
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build
```

The next proposal is `M2a.PLAN-REVIEW r4` from `restaurant_reviewer`. [Agent steps](../build-plan/README.md#agent-steps-after-the-scaffold)
