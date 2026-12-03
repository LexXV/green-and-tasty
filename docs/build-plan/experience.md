# Green & Tasty Restaurants — product, UI and agent delivery guide

Build the specified restaurant experience in a new repository. This guide defines screens, state changes, design inputs and approved agent steps. Sections 1–5 specify the product. Section 6 supplies the visual acquisition procedure. Sections 7–8 turn those requirements into development steps.

## Start with the portable specification

Keep the six guides together in `docs/build-plan/`. Use them for the milestone requirements and acceptance checks.

| File | Information the new session needs |
|---|---|
| [README.md](README.md) | M1–M9 dependencies, operation ownership, decisions and session recovery |
| [scaffold.md](scaffold.md) | Exact tool pins, generation commands, custom agents, initial skills and local build checks |
| [api-contract.md](api-contract.md) | All 69 HTTP operations, request and response fields, casing, actors, statuses and errors |
| `experience.md` | Routes, journeys, screen states, design rules and UI delivery steps |
| [platform.md](platform.md) | Three Lambda functions, 13 tables, 14 indexes, resource ownership, deployment and reporting |
| [acceptance.md](acceptance.md) | Repeatable synthetic data, clocks, expected totals and local/deployed acceptance cases |

This file alone is not the complete application specification. If another text is missing, name it before proposing dependent work. Do not reconstruct its contracts from screenshots. M1 can start with `scaffold.md` alone.

Use the supplied `ui-assets.zip`, `main-page-cover.jpg` and PNG design frames for the browser UI. The two Figma designs in section 6 provide additional visual references. Use the synthetic catalog and accounts from the acceptance guide for functional checks.

Follow the platform guide for worker configuration and resource ownership. Use the release decisions for changes to access rules, retries or billing. Keep QR issuance disabled until the developer approves its contract. [Platform](platform.md#resource-ownership) · [Release decisions](README.md#decisions-and-missing-inputs)

## 1. Routes, navigation and overlays

| Browser route | Actor and entry | Destination or overlay |
|---|---|---|
| `/`, unknown path, `/main` | Anyone opens the app or selects the logo | Root and unknown paths redirect to `/main`. Home offers table search, menu, dish details and locations. Section 4 describes the optional feedback link. |
| `/locations/:id`, `/menu` | Select a location card or “View Menu” | Location details lead to search with `locationId` or to the public menu. Reservation actions open the menu with `preOrder=true`, `reservationId` and a readable `reservationLabel`. |
| `/login`, `/signup` | “Sign In”, a protected account page, or “Create an Account” | Sign-in overlays home. Close to return home. Registration has its own page and returns to sign-in on success. Signed-in visitors to either entry go to `/main`. |
| `/tables`, `/reservation-confirmed` | Anyone selects “Book a Table” | Search hosts draft review, editing and confirmation. Show confirmation when a booking is available. Redirect a direct visit without a booking to `/reservations`. |
| `/reservations`, `/profile` | Customer selects “Reservations” or “View Reservation”. Any account selects “My Profile”. | Reservation cards open booking edits, feedback and group review in place. Both profile tabs share one URL. Signed-out visitors go to sign-in. Waiters entering customer reservations go to their dashboard, other noncustomer roles to home. |
| `/join/:token`, `/guest-pre-order-expired` | Invited diner opens a shared link directly | Resolve the invitation without account sign-in. Host name entry, guest menu, personal cart and final receipt on the invitation URL. An expired link leads to the expired page. |
| `/waiter-reservations`, `/waiter-pre-order` | Waiter signs in, then opens a reservation’s order | The assigned-location dashboard hosts booking, available slots and order entry. Dish decisions and the bill use the order page. Retain reservation context on reload. “Reservations” returns to the list. |
| `/reports` | Admin signs in or selects “Reports” | Report filters, range calendar, results and downloads share one page. |

Test direct navigation separately from menu visibility. The sign-in guard on `/waiter-reservations` redirects signed-out visitors to `/login`. The `/waiter-pre-order` route has no router guard. Read the reservation ID from navigation state, then from the tab's `waiterPreOrderData` session storage entry. With neither input, opening the route sends zero order requests. With a reservation ID, the API enforces the order's access rules. The Admin guard admits only an Admin to `/reports`.

The header places the linked brand left, active navigation centrally and account actions right. Visitors see Main page, Book a Table and Sign In. Customers land on home and gain Reservations and a cart. Waiters land on Reservations and have Menu and a notification bell. Admins land on Reports. The account menu shows name, role, email, My Profile and Sign Out. Signing out clears the account session and returns home. The invitation uses its own cart in the reservation strip. Its submitted screen has only the brand in the header.

In development, `/reservations?demo` opens a fixture customer session and clears the flag. Supply a Reserved group card, an empty cart and fixture responses for its invite, seat list, status and guest removal. Register the fixture provider only in the development build. Use the seeded API for booking, guest submission, combined submission, waiter service and reports.

After `POST /signin`, store the returned tokens under `auth` in local storage. Call `GET /me` with the ID token and store that profile under `user`. Choose the landing route from the profile's role. Clear both keys on sign-out. Use the ID token for account routes, including owner routes under `/guest/groups/`. Password change also needs the access token in its body. Preserve each guest session's own bearer on its menu and dish requests. Send no account credentials to the public invitation endpoints. Route account expiry to sign-in and guest expiry to invitation recovery.

## 2. Customer journeys

**Discover a restaurant.** Place “Green by nature, Georgian by heart.” beside the hero photograph. Add the uppercase tagline “Seasonal bowls • Vegan friendly • Tbilisi” above the booking and menu actions. Follow with up to four popular dishes and three locations. Show dish photo, name, price and weight. Dish details show description, calories, protein, fat, carbohydrates, vitamins, price and weight. Location cards show photo, address, capacity and occupancy. On location detail, pair the photo with atmosphere, rating out of five and booking actions. Paginate reviews by Service or Cuisine experience and sort by rating or date. Choosing Book a Table here preselects that location.

**Browse the menu.** Under a wide food cover, show All dishes, Appetizers, Main Courses and Desserts. Sort by popularity or price in either direction, initially most popular first. In a booking’s menu, show address, table and service time above the cards. Preserve the reservation when filters change. “Pre-Order” adds one available dish and updates the cart indicator. Mark unavailable dishes “On Stop” or “Out Of Stock”. Browsing without a reservation opens dish details.

The public menu URL uses `category` and `sort`. Map them to `dishType` and `sortBy` in the HTTP request. For example, opening `/menu?category=MainCourse&sort=PriceAscending` requests `GET /dishes?dishType=MainCourse&sortBy=PriceAscending`. All dishes omits the category filter. An unknown category selects All dishes. An absent or unknown sort selects `PopularityDescending`. Merge filter changes with `preOrder`, `reservationId` and `reservationLabel` when a booking supplies them.

**Create and manage an account.** Registration pairs a form with a food and brand panel. Collect first and last names, email, password and matching confirmation. Accept names up to 50 characters with Latin letters, apostrophes and hyphens. Show the 8–16 character requirement and rules for uppercase, lowercase, digit and special character. Sign-in offers email, password and a visibility toggle. Invalid credentials keep the dialog open. A lockout gives the five-minute retry time. On the profile’s General information tab, show identity and email beside editable names and an avatar. Preview the chosen image, save changes and show the new identity when the profile reopens. Change Password requires the old password and two matching entries for a different new password. Success returns to sign-in.

**Find and book a table.**

1. Offer all locations or one address, 14 dates, half-hour starts from 10:00 through 21:30, and 1–4 guests. List today first when an eligible start remains. Leave date and time unselected. Allow at least 15 minutes' notice. Show “For groups larger than 4, please call us directly at +123 445 678 8990” in the visual fixture. Read the phone number from configuration.
2. Require date and time for “Find a Table”. Keep the applied filters visible. Replace the dining-room photo with table cards showing address, table number, capacity and available starts. Disable unavailable slots. “Show all slots” clears the location and repeats the search with the same date, time and party size.
3. Selecting a slot opens `Review & Confirm Reservation` with location, date, time range and guest count. “Edit” changes the draft’s start, guests within capacity and stay of 1.5, 2, 2.5 or 3 hours. Saving returns to review. Only a signed-in customer’s `Confirm` creates the reservation. Direct a signed-out customer to sign-in. On a conflict, keep the draft available to change the slot or duration.
4. Success shows the booking details, “View Reservation” and “Make Pre-Order”. For two or more seats, also offer a copyable invitation on the current app origin. Allow manual copy if clipboard access fails. “View Reservation” must reveal one Reserved card matching the booking.

First call `GET /available-tables` with capacity, the selected local start as a UTC instant and the optional location ID. For each returned table, call `GET /tables/{id}/available-time-slots` with the same start. Limit simultaneous slot requests to six and preserve the original table order. If one slot request fails, show that table with no slots. A new search supersedes any earlier response. At booking, derive the end instant from the start plus the selected duration, including stays across UTC midnight.

**Manage a booking and leave feedback.** Cards under the customer greeting show address, date, time, party size and status. An empty dashboard offers “Book a table”. A Reserved card has Edit, Pre-order and a top-right cancel icon. The editor shows the assigned table. Change party size or select available From/To times. Show the saved details on success. Cancellation requires at least 30 minutes’ notice. Keep the Cancelled card and remove its order from the cart and indicator. Changing between one seat and multiple seats changes group eligibility.

On an In Progress or Finished card, “Leave Feedback” opens Service and Culinary Experience ratings. Identify the waiter on the service tab. Each section accepts 1–5 stars and an optional comment. Once both ratings exist, the card offers “Update Feedback” and the dialog prefills them.

## 3. From pre-order to restaurant

**Customer cart · C1 and C2.** Open the header cart over the current page. Group orders by draft or submitted status, then by reservation. Each draft shows its reservation caption, dish photos, quantities, line prices, trash and “Add dish”. Minus stops at one. Removing the last dish clears that order. Keep Grand Total and its full-width action at the bottom as dishes scroll. An empty cart links to Reservations. Wait for the reservation details before choosing the action. If party size is unknown, keep dishes visible and disable submission.

Join `GET /orders` to `GET /reservations` by reservation ID. Order status 0 is a draft. Show statuses 1 and 3 under submitted. Hide status 2 and orders whose reservation has status Cancelled. Show a green dot on the header cart when a visible order has dishes. Refresh it after edits and clear it on sign-out. Ignore late responses for a previous account.

| Reservation | Customer action | Observable result |
|---|---|---|
| C1 · one seat | “Submit Pre-Order” sends the order from the cart. | The confirmation identifies the reservation. Show the dish status as `Pending`, `Confirmed` or `Rejected`. The customer can reopen the draft at least 30 minutes before service or cancel the active order after confirmation. |
| C2 · two or more seats, including the owner | The owner changes personal dishes, then selects “Save Pre-Order”. Each item change already persists. | Show `Your pre-order is saved.` and close the drawer. Progress and group review belong on the reservation card. Omit C2’s guest counter and review link. |

**Invited guest.** The owner shares `/join/{token}` from confirmation or group review. On first entry, read the public invite and show the inviter, place, time and party size in “You’re Invited!”. Require a nonblank name to join. Store the reservation details, guest name, session ID, bearer and draft under that invitation in browser storage.

On reload, use the saved session ID and bearer to read the personal cart first. Restore the reservation strip from the saved details. For a draft, load the session menu. For a submitted cart, show the server receipt. A returning guest keeps the same seat even when the table is full. A new browser with no session uses the public invite and sees the capacity message for a full table. Handle an invalid session through invitation recovery. Use the API error code for a closed invitation or submitted group. Direct the diner to the owner for help. Preserve the saved session on a temporary failure and offer retry.

When the URL changes to a different invite, reset the visible cart, name and submitted state before restoring that invitation's session.

Show the location’s menu under the reservation strip, with categories and recommended or price order. The diner controls only their own selection. In the guest drawer, minus at one removes the item. “Go to Menu” returns from an empty cart. “Submit Pre-Order” replaces the menu with a final receipt showing reservation details, quantities, line amounts and total. Direct changes to the owner. The guest’s submission makes their selection count in group review.

**Owner review · M00–M11.** On a Reserved card with at least two seats, “Group Pre-Order” opens an 800 px dialog over Reservations. Place the outlined action beside Edit and Pre-order. Use a plain button with no notification badge. Read fresh group data each time the dialog opens. Keep the reservation card as the entry throughout.

- Show address, date, time and party size, then ordered seats out of reserved seats. Place “You” first, followed by named guests and numbered, dashed Waiting seats. Use horizontal scroll arrows for large groups. The owner uses “Copy pre-order link” to send a reminder. Show “Link copied” on success.
- Below the seats, show bonus progress, remaining orders and deadline. Use the latest qualifying order time across all seats. At least 24 hours before service earns 10% off. From two hours inclusive to under 24 earns dessert for the table. An incomplete group or a later finish earns neither.
- Expand “My Pre-Order” to change or remove personal dishes while open. An empty owner row offers “Add my dishes”. Guest rows expand to show dishes and quantities. Show a submitted guest’s subtotal or “Waiting”. With no guests, show `No guest has joined yet`. The owner can remove a named guest after confirmation. Removal discards that selection and frees the seat. The booking determines the seat count. Use the booking editor for party-size changes.
- The footer sums the owner’s dishes once and only submitted guests’ selections. Show owner and guest subtotals, pre-discount total, earned discount and Grand Total, or identify the dessert reward. Disable submit for an empty order. A guest-only order can qualify for submission even when the owner has no dishes.
- With every seat ordered, “Submit Pre-Order” sends once. For a partial order, show how many seats are waiting and how many selections the restaurant will receive. Explain any bonus the group will lose. “Wait for guests” keeps the group open. `Confirm anyway` sends the eligible dishes and closes all guest drafts. Successful submission shows “Sent to Restaurant”. The breakdown becomes read-only and the footer has no calendar action. A submitted group has no cart edit action. The owner can still cancel the active order through the account cart after confirmation.

**Two-seat order.** Book two seats and save one $12 dish as owner. In a separate guest session, submit two units of the same dish. The guest receipt shows $24.00. If both seats qualified at least 24 hours ahead, review shows two ordered seats, $36.00 before discount and $32.40 due. When the owner submits, the assigned waiter sees one dish line with quantity three, the stored 10% bonus and the same total.

## 4. Staff journeys

**Waiter service.** At the assigned location, apply date, time and table filters to reservation cards. “New Reservation” books a suitable table and time for a visitor or a customer selected by name. Refresh the list after creation. On a Reserved card the waiter can change table, postpone to an available slot, cancel or start service.

Read `GET /orders/{reservationId}` to decide which order action to show. A newly consolidated group order has status 3 while `hasSubmittedPreOrder` is false. Open the existing order from its reservation card and show the dishes, creator, table, time and bill. On an order 404, offer dish entry only for an InProgress booking with a customer ID and the assigned waiter. A walk-in can start service and has no payable order action.

Waiters can accept or reject dishes up to 30 minutes before the reservation starts. Exclude rejected lines from the bill and apply the stored bonus to the remaining subtotal. Load notifications when the waiter header opens and refresh every 60 seconds while it is active. The bell shows the unread count. Selecting a notice marks it read. Stop polling on sign-out or when the header closes. “Finish service” moves an In Progress booking to Finished once it has feedback. Without feedback, show the reason and keep service open.

For anonymous visits, the QR design places a scannable code inside a “Send feedback” dialog. It targets `/main?reservationId=…&token=…` on the current SPA origin. The 69 operations cover the signed-in screens. Keep QR issuance disabled in that build. Enable the waiter action only with a reservation-scoped issuer and redemption contract. [Feedback policy](api-contract.md)

**Admin reports.** With report data for a location, select Staff performance or Sales, an inclusive date range and a location. “Generate Report” shows rows for those filters. Staff rows show waiter identity, hours, order count and change, and average service feedback. Sales rows show orders, revenue and its change, plus minimum, average and change in cuisine feedback. Changing filters clears the previous rows. Download the selected report as PDF, Excel or CSV. The export must use the same location and dates as the table.

## 5. Shared presentation and assets

- **Layout.** Put a 112 × 38 px linked brand mark in the white header. Use sage (#D6E5D5) behind the home hero and cream (#F7F7EC) behind the discovery cards. Give the desktop hero a 40% text column and a full-height image cropped to cover. Use 52 px side margins around the home lists. Give white cards 24 px corners and a soft grey shadow. Show four dishes or three locations per desktop row. Put the booking form beside the table results. Below 1024 px put results under the form. At 768 px and below, stack hero content, show dishes in two columns and stack location cards. Use full-screen mobile navigation. Stack staff filters and let the report table scroll horizontally.
- **Type and color.** Use Poppins, 14/24 px for body, 18/32 for card headings, 26/40 for dialogs and 48/52 for the hero. Use medium-weight headings and semibold actions. Pair ink #232323 with white surfaces and #DADADA borders. Primary buttons use a gradient from #0B5B29 to #0F7A37 with white text. Secondary actions have a green outline. Use pale green for success, amber for Reserved or Sent, blue for In Progress and red for errors. Give each status a text label. Show local reservation times in 24-hour format and USD amounts to two decimals.
- **Overlays and input.** Use rounded white dialogs on a dim backdrop. Account and guest drawers slide from the right, capped at 640 and 560 px respectively. Center the customer cart title above 96 px round dish thumbnails. Use 40 px horizontal padding on desktop and 16 px below 650 px. Fit drawers to narrow viewports and allow the whole group dialog to scroll on short screens. Name icon buttons by action and item. Support keyboard operation for cards, filters, calendar and ratings. Show a visible focus ring. Move focus into the top dialog, contain it there and restore it to its trigger on dismissal. Escape closes a nested confirmation first.
- **Feedback.** Use independent skeletons for discovery lists, labelled spinners for reservations and carts, and inline field errors. Announce pending work and updated totals. Disable repeated submissions until the response arrives. Distinguish an empty result from a failed request and preserve filters or selections for retry.

## 6. Install the artwork and check the screens

### Obtain visual inputs from the permitted sources

Use these design documents. The frame labels below are acceptance identifiers, not verified Figma node names.

- [Owner flow](https://www.figma.com/design/P9rkBNLJZ3WabXSQX9b5DO/EPAM-IT-Marathon-6.0?node-id=62645-20592)
- [Additional design frames](https://www.figma.com/design/7h25yCbLdVjuctyhYSjJVt/EPAM-IT-Marathon-6.0--Copy-?node-id=115001-49572)

1. During the approved design step, inventory any supplied files. For additional exports, open the design links through an available Figma integration or browser. Record access failures explicitly.
2. At U0, create a manifest row for each of the 15 states below. Record the supplied reference filename or the verified Figma link and child `node-id`. Mark a state `unavailable` when neither source covers it.
3. Export available logos and icons as SVG. Export photographs as JPEG/WebP and comparison frames as PNG at recorded dimensions.
4. Save application assets under `web/public/assets/`. Save references under `docs/design/reference/`. Do not use temporary Figma CDN URLs in application code.
5. Record the manifest below. Use `unavailable` when an asset or state has no accessible source. Do not invent a node ID.
6. Propose each replacement or changed design separately. Record its approval and its effect on visual equivalence.

Use the written screen requirements when neither a supplied image nor a Figma export covers a screen. Keep the visual comparison pending until a design reference is available or the developer approves a replacement.

Create `docs/design/manifest.md` during the approved design step. Each row records:

| ID | Supplied filename or Figma URL and node | Access/export outcome | Destination file | Dimensions and crop | SHA-256 | Usage permission/reference | Approval or remaining gap |
|---|---|---|---|---|---|---|---|

Record separate rows for photographs, icons, fonts and comparison states. Beside each screenshot, record the capture date, viewport, browser version, browser timezone, device scale and fixture. For times rendered from UTC instants, use the browser's timezone. For example, show `2030-01-10T17:00:00Z` as 17:00 in UTC and 12:00 in America/New_York. Use UTC for repeatable fixture captures. Keep booking and reward cutoffs in UTC.

At U0, record each supplied image path and SHA-256 in the manifest. Copy `design-frames/*.png` to `docs/design/reference/` for C1, C2 and M00–M11, including M03b. Where a pictured control differs from the written interaction, follow the interaction specified for that state. Record any screen or viewport that still needs a Figma export.

At M3g, use the paths recorded in the manifest. Extract `ui-assets.zip` into `web/public/` to install `favicon.ico` and `assets/`. Copy `main-page-cover.jpg` to `web/public/assets/img/main-page-cover.jpg`. Check that the production bundle serves the WebP cover on home and the JPEG cover on the menu. For a text-only handoff, use the fallback rules below.

### Install assets or explicit placeholders

Configure Angular to copy `public/` into the browser output. Serve `/assets/` from home and deep links. Bundle Poppins weights 400, 500 and 600 through a locked `@fontsource/poppins` dependency. Include its license. Use `sans-serif` while fonts load.

Use the following destination paths for supplied or exported assets.

| Screen or role | Destination resource, relative to `assets/` |
|---|---|
| Brand and controls | `svg/logo_vegeterian.svg` is the horizontal header mark. Export calendar, clock, location, people, table, copy, trash, star, cart and bell icons. |
| Home, menu and registration | Use `img/main-page-cover.webp` on home. Use `img/main-page-cover.jpg` on the menu. If only the archive is available, use its WebP for both. Use `img/vegetarian.jpg` on the registration panel. |
| Booking and fallback images | `img/book-a-table-image.jpg` for the booking form. Use `img/locations/rustaveli-avenue-48.jpg` behind table cards. Use `img/dish.png`, `img/restaurant.png` and `img/avatar.png` for missing photos. |
| Empty states | `svg/no-tables-avaliable.svg` for search. `svg/empty-reservations.svg` for the dashboard. `img/empty-cart.png` for the customer cart. |
| Location cards | Under `img/locations/`, use `rustaveli-avenue-48.jpg`, `abashidze-street-9.jpg` and `baratashvili-street-14.jpg`. Label them Rustaveli Avenue 48, Abashidze Street 9 and Baratashvili Street 14. |
| Dish cards | Under `img/dishes/`, use the filenames, prices and weights below. Center each photo inside a circular crop. |

If a photo is unavailable, use a local SVG with a sage background and centered role label. Use a 1600 × 900 hero, 800 × 600 location and 512 × 512 dish placeholder. An avatar uses initials in a circle. Empty states use a simple plate or table outline with the written message beside it. A temporary brand uses the text `Green & Tasty` within the header dimensions. Use 24 px control SVGs with a 2 px stroke and accessible action labels. Give decorative images empty alternative text.

Save placeholders under explicit names such as `assets/placeholders/dish.svg`. Map missing and failed image loads to those paths without a retry loop. Do not put SVG bytes in a JPEG file. Include placeholder use in the manifest and the step proposal. These assets support layout and functional checks only.

Use these names, prices and weights for the separate visual catalog. Never replace the business acceptance catalog with these prices. Bind each visual image to an exported asset or its declared placeholder.

| Dish | Image filename | Price | Weight |
|---|---|---:|---:|
| Spring Salad | `spring-salad.jpg` | $12.00 | 430 g |
| Avocado Pine Nut Bowl | `avocado-pine-nut-bowl.jpg` | $14.50 | 380 g |
| Fresh Strawberry Mint Salad | `fresh-strawberry-mint-salad.jpg` | $11.00 | 350 g |
| Roasted Sweet Potato & Lentil Salad | `roasted-sweet-potato-and-lentil-salad.jpg` | $13.00 | 400 g |

Use root-relative URLs in development. For deployment, upload catalog images with the correct content type to the public prefixes and store their object URLs. [Catalog hosting](platform.md#hosting-and-assets)

### Reproduce the comparison states

Use independent fixtures for destructive alternatives. See [acceptance data](acceptance.md) for exact prices, clock boundaries and API effects.

| ID | Desktop reference crop (px) | Setup and action | Required observation |
|---|---|---|---|
| C1 | Solo drawer, edge to edge · 640 × 1013 | Open a one-seat draft with one salad in the account cart. Repeat with enough rows to scroll. | $12.00 total, full-width Submit Pre-Order, accessible footer and 640 px maximum drawer width. |
| C2 | Group drawer and left shadow · 654 × 1013 | Open the group owner's personal cart. Change quantity, then Save Pre-Order. | Personal edits persist. No guest count or review link in this drawer. Save closes it without group submission. |
| M00 | Reservations page with dialog and backdrop · 1200 × 750 | Open Reservations with a Reserved group booking. Select Group Pre-Order for the comparison capture. | Group Pre-Order sits beside Edit and Pre-order. No badge. Selection opens the dialog over that card. |
| M01 | Group dialog and outer shadow · 800 × 768 | Open a three-seat group with the owner ordered, one submitted guest and one waiting seat. | Owner first, two of three ordered, waiting seat and incomplete bonus progress. |
| M02 | Group dialog and outer shadow · 800 × 768 | Expand the owner's and guest's rows in M01. | Owner quantities are editable. Guest quantities are read-only. Subtotals match the eligible items. |
| M03 | Group dialog and outer shadow · 800 × 768 | Remove the submitted guest from M01 after confirmation. | Capacity remains three. Two Waiting seats appear. Totals and progress refresh. |
| M03b | Group dialog and outer shadow · 800 × 768 | Copy the invite. Repeat with clipboard access denied. | Show Link copied on success. Offer manual copying on failure. |
| M04 | Group dialog, shadow and nested confirmation · 800 × 768 | Start removal, select Keep, then repeat and authorize removal. | Keep sends zero requests. Nested confirmation owns focus. Removal returns focus to a valid dialog control. |
| M05 | Group dialog and outer shadow · 800 × 768 | Complete every seat at least 24 hours before service. | Show 10% earned. The two-seat example in section 3 totals $32.40. |
| M06 | Group dialog and outer shadow · 800 × 768 | Open a group with owner dishes and no joined guests. | Show No guest has joined yet, waiting seats and an owner-only total. |
| M07 | Group dialog and outer shadow · 800 × 768 | Open a group with a submitted guest and no owner dishes. | Show Add my dishes. The nonempty guest-only selection permits partial submission. |
| M08 | Group dialog and outer shadow · 800 × 768 | Load the separate [12-seat fixture](acceptance.md#large-group-visual-fixture). | Seven of twelve ordered, five Waiting seats. Scroll to the last seat and back to the owner. |
| M09 | Group dialog, shadow and partial-submit confirmation · 800 × 768 | Submit the partial selection from M01. | Show waiting count and lost bonus. Wait for guests sends nothing. `Confirm anyway` submits eligible dishes once. |
| M10 | Group dialog and outer shadow · 800 × 768 | Complete submission, close and reopen review. | Sent to Restaurant with the personal breakdown, stored reward and read-only rows. No calendar or edit action. |
| M11 | Group dialog and outer shadow · 800 × 768 | Complete all seats less than two hours before service. | No earned bonus. Missing a reward deadline alone must not invent a new API submission restriction. |

Capture home, search, carts and group review at 1440 × 900 and 390 × 844 CSS pixels. Also capture C1 at 1280 × 1013. Check scrolling and action reachability at each viewport.

For desktop comparison, also capture each state at a size that contains its reference crop. Use the verified export scale and crop the named region, including any listed shadow or backdrop. Save both the full capture and its crop. Record the viewport in CSS pixels, device scale, crop bounds and native PNG dimensions. Preserve the natural scale. Use the mobile captures for responsive checks.

Compare each capture with the supplied reference crop or verified Figma export for that state. Record layout, typography, imagery, behavior and keyboard results separately. Keep missing reference comparisons pending. Ask the developer to accept any visual differences explicitly. Do not report screenshot parity from component tests or placeholders.

## 7. Configure the agents and skills

First complete BOOT, M1 and SERVICE-BOOT using the [scaffold guide](scaffold.md#start-in-an-empty-repository). Use a local Codex client that loads project custom agents. Record `codex --version` and the available agent names. Do not assume another IDE integration loads these definitions.

Before M3a, propose **UI-BOOT r1** to install the three files below and append the routing instructions to `AGENTS.md`. Include the progress entry in that proposal. Write them only after developer approval. These are complete project skills, not built-in Codex skills. No external skill repository is required.

Use the [installation and discovery procedure](scaffold.md#project-agent-and-skill-installation) for UI-BOOT. Check that all five custom agents and six project skills load in a fresh session before dispatch. If discovery fails, keep setup pending and propose a correction.

### Agent ownership

| Agent | Responsibility | Permitted authored output after approval |
|---|---|---|
| Main coordinator | Relay proposals and user approvals. Dispatch one role at a time. | Approved progress entries, ledger results and the named bootstrap files. |
| `experience_planner` | Convert one UI slice into states, contracts, paths and checks. | `docs/design/` plans, manifest metadata and UI case definitions in `docs/acceptance-ledger.md`. |
| `restaurant_tests` | Derive observable tests from the approved plan. | Browser tests, fixtures and test configuration. |
| `restaurant_builder` | Implement the approved UI and asset changes. | Production code, styles, assets and declared dependency files. |
| `restaurant_reviewer` | Independently review plans, tests, implementation and evidence. | Findings in chat. No authored source edits. Declare generated check outputs. |

The last three agents and the `propose-diff` skill come from `scaffold.md`. The author never reviews their own artifact. The author addresses review findings.

**`.codex/agents/experience-planner.toml`**

```toml
name = "experience_planner"
description = "Plans restaurant UI slices from the portable specification, supplied references and available Figma evidence."
developer_instructions = """
Read AGENTS.md and docs/build-progress.md. Use propose-diff and restaurant-ui-contract.
Begin with a proposal only. Read inputs to prepare it. Return it to the coordinator and stop.
After explicit developer approval, write only the named docs/design artifacts and approved UI case definitions in docs/acceptance-ledger.md.
Identify route, actor, API fields, states, acceptance fixtures, intended files and unresolved design evidence.
Do not write product code or tests. Do not treat missing design evidence as verified.
"""
```

**`.agents/skills/restaurant-ui-contract/SKILL.md`**

```markdown
---
name: restaurant-ui-contract
description: Plan or implement restaurant UI behavior from the portable build packet and verified design inputs.
---

1. Read the current slice in docs/build-plan/README.md and the relevant sections of experience.md.
2. Read matching operations in api-contract.md and fixtures in acceptance.md. Do not infer schemas from screenshots.
3. Specify actor, route, URL parameters, entry condition, credential type and exit state.
4. Cover loading, empty, failed, unauthorized, expired, submitted and retry states where applicable.
5. Map visible fields and actions to exact API fields, casing, errors and effects.
6. Keep account ID tokens separate from guest bearers. Preserve reservation and invitation context across reloads.
7. Keep owner review on the reservation card. Count owner quantities once and include only eligible guest selections.
8. Record supplied references, Figma evidence or the written fallback. Identify placeholders and unresolved visual comparisons.
9. Use propose-diff before execution. Include tests, files, dependencies, generated outputs and progress edits in scope.
10. Return actual changes and results. Leave review to a different agent.
```

**`.agents/skills/restaurant-ui-proof/SKILL.md`**

```markdown
---
name: restaurant-ui-proof
description: Independently review a restaurant UI plan or implementation against behavior, design and approval evidence.
---

1. Use propose-diff. Name the artifact, review mode, checks and expected empty source diff. Return the proposal and stop.
2. After approval, inspect the plan or actual diff, including untracked files and dependency changes.
3. For plans, check operation mapping, states, fixture prices, credentials and the permitted write scope.
4. For implementations, check observable results and side effects against the approved plan and acceptance.md.
5. Verify keyboard access, nested focus, narrow layouts, retry behavior and context restoration.
6. Compare screenshots with the supplied crops or verified exports recorded in the manifest. Report missing references as pending.
7. Separate fixture tests, Lambda checks and deployed evidence. Record actual commands, exit codes and test totals.
8. Report findings with paths, reproduction steps and acceptance impact. Do not edit the author's files.
```

Append these instructions to the destination **`AGENTS.md`** during UI-BOOT:

```markdown
For UI work, follow docs/build-plan/experience.md sections 7–8.
Use experience_planner for slice plans and restaurant_reviewer for independent plan and result reviews.
Use restaurant-ui-contract for UI planning, tests and implementation. Use restaurant-ui-proof for UI reviews.
Use the `propose-diff` skill for every execution step, including plans, tests, reviews, fixes and asset exports.
Only proposal preparation may read the supplied inputs before approval. Do not execute the proposed work yet.
Never infer approval from silence, a passing review, a parent milestone approval or a tool permission grant.
```

### Approval protocol for every step

Proposal preparation permits reading the supplied inputs and current destination state. It does not permit generators, installs, writes, exports or test execution. The named agent returns its proposal to the coordinator. The coordinator presents it and ends the turn. The developer then approves one step and revision, for example `APPROVE U6.BUILD r2`.

```text
Step and revision: U6.BUILD r2
Agent: restaurant_builder
Prerequisites: U6.PLAN and U6.PLAN-REVIEW passed, U6.TEST has the expected red result, and U6.TEST-REVIEW passed.
Input baseline: current HEAD or unborn repository, plus the recorded dirty-file list and input hashes.
ADD web/src/app/features/group-review/group-review.component.ts
  Render the owner, submitted guests and waiting seats from the approved group view model.
ADD web/src/app/features/group-review/group-review.component.html and .scss
  Implement the 800 px dialog, keyboard controls and partial-submit confirmation.
EDIT web/src/app/features/reservations/reservation-card.component.html
  Add the Group Pre-Order action for Reserved bookings with at least two seats.
  Show the exact proposed template hunk here, using the real file contents from U6.PLAN.
EDIT docs/build-progress.md by the coordinator
  Save this proposal and approval before execution, then append the diff and check results.
DELETE: none. Dependencies: none. Tests: no authored test changes.
Commands: name the exact selected test command and both TypeScript checks in web/.
Effects: declare browser test output and Angular caches. No remote effects.
Expected results: dialog tests pass, owner counted once, cancellation sends no request.
Recovery: preserve user edits. On failure, report state and propose a separate fix or retry.
Stop after this step. Do not begin review without its own approved proposal.
```

This illustrates a proposal's required detail. Replace illustrative paths and commands with the actual approved plan. List every source path, dependency file and generated output group. For existing files, show intended hunks. For a new component, describe its public inputs, outputs and state changes.

Before execution, check that the input baseline still matches. A changed file, broader scope or unexpected result ends the step. Each correction or retry needs a new proposal. A reviewer finding never authorizes the builder automatically. A resumed session reads the saved state and obtains approval for its next step. Old approvals do not cover new sessions.

The coordinator records the exact approval message, step, revision, agent, input baseline and UTC time in `docs/build-progress.md`. Keep proposed and actual changes separate. Include failed attempts, missing evidence and the next action. After each step, inspect tracked, staged and untracked changes. Do not create commits unless requested.

Chat approval is a workflow rule. Agent instructions do not enforce filesystem isolation. Custom agents inherit the parent session's permissions. Tool approval and step approval serve different purposes. To prevent writes during planning, use a parent session with read-only permissions. Change permissions only for the approved execution step, subject to managed policy. [Agent permissions](https://learn.chatgpt.com/docs/agent-configuration/subagents)

## 8. Develop one observable UI slice at a time

Use the backend and infrastructure slices from the roadmap alongside these UI slices. A mocked browser result does not complete its corresponding service operation. The API Lambda has no local HTTP host. Use HttpClient/component fixtures locally and the deployed stage for full integration, as specified in the packet.

For each row, run the following sequence. Each item needs its own proposal and approval.

1. **PLAN:** `experience_planner` writes `docs/design/<slice>-plan.md` with states, operation mappings, artifacts and verification commands.
2. **PLAN-REVIEW:** `restaurant_reviewer` checks that plan. The planner proposes each required revision separately.
3. **TEST:** `restaurant_tests` writes tests for observable behavior and records the expected failing result.
4. **TEST-REVIEW** uses `restaurant_reviewer` to check the tests against visible states, API effects and case IDs.
5. **BUILD** uses `restaurant_builder` to implement the approved changes and run the named checks.
6. **REVIEW** uses `restaurant_reviewer` to check the result. The author proposes each correction for approval.

For an asset-only or plan-only slice, the proposal can omit authored tests with a reason. Use the relevant rendering, export and manifest checks. Approval of PLAN does not authorize TEST or BUILD. Proposal preparation and review execution remain separate.

| Slice and roadmap dependency | Intended implementation boundary | Observable completion evidence |
|---|---|---|
| U0 · M1d, UI-BOOT | Design manifest, CSS tokens, shared header, buttons, dialogs, spinners and image fallbacks. Export available assets under M3g. | Home and deep links load assets. A dialog contains and restores focus. Missing images show declared fallbacks. |
| U1 · M3a–b | Auth client, token interceptor, role guards, login overlay, registration and profile. | Three role landing routes. Invalid login stays open. Profile survives reload. Password change returns to sign-in. |
| U2 · M3c–g | Home, menu, location page, dish details, filters and visual catalog. | URL filters survive reload. Discovery skeletons are independent. Empty menu and failed menu have different states. |
| U3 · M4a–c | Table search, draft editor, confirmation, booking cards, editing and cancellation. | Conflict retains the draft. Only `Confirm` creates a booking. Two seats to one and back retain the specified invite behavior. |
| U4 · M4d–e | Reservation-aware menu and account cart with solo Submit and group Save. | C1/C2 actions use the correct endpoints. Unknown party size disables submission. Cancellation removes the active order. |
| U5 · M5a–b | Invitation entry, name form, guest session storage, menu, drawer and receipt. | Separate guest bearer. Reload at full capacity retains the seat. Invalid session recovers. Submitted receipt remains final. |
| U6 · M5c–e | Reservation-card group modal, bonus, removal and conditional submission. | M00–M11 states. Partial confirmation counts eligible selections. Duplicate submission preserves the stored order. |
| U7 · M6a–d | Waiter dashboard, notifications, order decisions, bill and feedback. | Assigned-location scope. Existing group order opens despite a false pre-order flag. Stored reward drives the adjusted bill. QR stays disabled. |
| U8 · M7b–d | Admin filters, calendar, report rows and three file downloads. | Changing filters clears old rows. Downloads match the selected filters. Weekly delivery has separate worker/sender evidence. |
| U9 · Local checks at M7e, deployed checks after M8e | Cross-role browser journey and final design evidence. Coordinate deployed checks with M9a–h. Supply the evidence before M9i handoff. | Production deep links, separate identities, real API effects, readable exports and all available frame comparisons. |

U0 can use placeholders before catalog data exists. U1–U8 finish only when the named roadmap dependencies pass. Use their service fixtures for browser tests. The visual catalog and the 12-seat fixture remain separate datasets.

### State and verification checklist

| Surface | States that must survive implementation and review |
|---|---|
| Discovery and search | Independent loading, empty result, failed request with retry, missing detail, URL filters and selected slot |
| Account and profile | Signed out, submitting, invalid credentials, lockout, expired token, save failure and password-change success |
| Booking and account cart | Missing reservation context, unresolved party size, conflict, cancelled booking, empty draft, pending submit and rejected dish |
| Invitation | New guest, returning draft, returning receipt, full table, expired invite, invalid bearer and temporary network failure |
| Owner review | Loading snapshot, no guests, owner empty, guest drafts, partial order, removal pending, submitted group and failed mutation |
| Waiter | Assigned location, forbidden operation, missing order, customer-linked service, walk-in, decision cutoff and missing feedback |
| Reports | Initial filters, loading, empty results, failed generation, changed filters, download error and unauthorized actor |

If a mutation fails, show the error and keep the last state returned by the API. Reconcile ambiguous submissions through the appropriate read before offering a retry. Do not report success from an optimistic local total. Use exact error and status mappings from `api-contract.md`.

Run the browser gates from [scaffold.md](scaffold.md#5-prove-the-scaffold-locally): app/spec TypeScript checks, production build hooks and ChromeHeadless tests. Record actual totals and warnings. Add browser interaction automation only through a proposal that names its dependency, lockfile and commands. Manual browser checks must record the steps and observations. Neither form replaces deployed AWS evidence.

### Start a new UI session

```text
Read AGENTS.md, docs/build-progress.md and all six docs/build-plan Markdown guides as needed for this slice.
Use the packet, any design files the operator supplied, and permitted public references. The session needs no earlier repository or conversation.
If BOOT/M1 is pending, start with scaffold.md. Complete SERVICE-BOOT before proposing UI-BOOT.
If UI-BOOT is pending, propose its exact files and stop.
Otherwise select the next eligible UI slice from experience.md section 8 and the matching roadmap dependencies.
Ask the named custom agent for its own proposal using propose-diff and the appropriate restaurant UI skill.
Show me the proposed diff, commands, effects, evidence and progress edit. End your turn and wait for my approval.
Apply approval to that step and revision only. Repeat the gate for plans, reviews, tests, builds, fixes and retries.
Record missing design access as pending. Never claim exact visual parity from placeholders.
```
