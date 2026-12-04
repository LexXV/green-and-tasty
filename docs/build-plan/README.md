# Green & Tasty Restaurants build roadmap

Build a restaurant booking application in an empty repository. Start with the [scaffold bootstrap proposal](scaffold.md#start-in-an-empty-repository). Each session leaves an artifact the next session can use and a check another developer can repeat.

The six guides in `docs/build-plan/` specify the application. Start with the supplied UI artwork, design images and any repository instructions, custom agents or skills.

A customer books a staffed table and saves dishes. Invited guests order through a shared link. The owner submits the combined order from the reservation card. The waiter serves the table and sees the saved discount. Completion and feedback feed the reporting worker. An Admin can export reports and receive the Friday email. [Guest journey](experience.md#3-from-pre-order-to-restaurant)

Use synthetic catalog and account records for local checks and the isolated AWS test deployment. Compare the UI with the supplied design images and the linked Figma frames. [Artwork and comparison states](experience.md#6-install-the-artwork-and-check-the-screens) · [Release decisions](#decisions-and-missing-inputs)

| Use this document to answer | Packet section |
|---|---|
| How do I create the first build? | [Start with Codex](scaffold.md#start-in-an-empty-repository) and [prove the scaffold locally](scaffold.md#5-prove-the-scaffold-locally) |
| What does each request do? | [HTTP operations and contract checks](api-contract.md#contract-checks) |
| What does each actor see and do? | [Browser routes and overlays](experience.md#1-routes-navigation-and-overlays), [UI agents](experience.md#7-configure-the-agents-and-skills) and [UI slices](experience.md#8-develop-one-observable-ui-slice-at-a-time) |
| Where does the data live and who provisions it? | [Resource ownership](platform.md#resource-ownership) and [DynamoDB schema](platform.md#dynamodb-schema) |
| What proves the feature works? | [Acceptance setup](acceptance.md#run-the-cases) and [deployed evidence](acceptance.md#deployment-evidence) |
| How do agents plan and request approval after M1? | [Agent sequence](#agent-steps-after-the-scaffold), [feature skills](scaffold.md#6-configure-feature-planning-and-platform-review) and [coverage ledger](acceptance.md#coverage-and-completion) |

## Application layout

| Directory to create | Responsibility |
|---|---|
| `web/` | Build an Angular 22 application with standalone routes, SCSS and Karma/Jasmine tests. Read the API stage URL during the production build. [Browser journeys](experience.md#1-routes-navigation-and-overlays) |
| `service/` | Implement the 69 HTTP operations in a .NET 10 API Lambda. Add an SQS reporting worker and a scheduled email sender. Test all three entry points. [API ingress](api-contract.md#api-lambda) · [Contract checks](api-contract.md#contract-checks) · [Service construction](platform.md#service-construction) |
| `foundation/` | Use Terraform to provision shared AWS resources. Then deploy the functions, gateway and tables with Syndicate from `service/`. Publish the browser bundle after the API stage is available. [Platform setup](platform.md#start-in-an-empty-repository) · [Resource ownership](platform.md#resource-ownership) |

M1–M7 run locally. Use `npm start` in `web/` for the shell, and `/reservations?demo` for the owner flow after M5c. The local service checks call the Lambda handlers from xUnit. The synthetic stage supplies an address for HTTP tests. Interactive booking, sign-in and reporting use the seeded AWS stage from M8. [Local checks](#local-verification-commands) · [Development demo](experience.md#1-routes-navigation-and-overlays)

## Copy the packet and start

For M1 alone, supply `scaffold.md` as a file or paste its complete text into a new local Codex session. It contains the bootstrap prompt, agent definitions, skills, exact commands and acceptance checks. The complete application requires all six Markdown texts below. Supply them before dependent feature work.

The layout below shows where to place the supplied guides and artwork and where each milestone creates its outputs.

```text
docs/
  build-plan/
    README.md              Roadmap and session prompts
    scaffold.md            Tools, generators and first tests
    api-contract.md        HTTP operations, actors and wire types
    experience.md          Screens, UI agent steps and design acquisition
    platform.md            AWS bindings, data and deployment procedures
    acceptance.md          Fixtures and observable results
    ui-assets.zip          Browser favicon, icons and images
    main-page-cover.jpg    Menu photograph
    design-frames/         Desktop cart and owner-review crops
  design/                  Plans, asset manifest and newly obtained references
  plans/                   Approved service and platform slice plans
  acceptance-ledger.md      Stable cases, test locations and observed evidence
  build-progress.md        Inputs, decisions, evidence and next action
web/                       Angular application
service/
  Restaurant.slnx
  dnapp/lambdas/           api-handler, reports-handler and report-sender
  tests/Restaurant.Tests/  xUnit project
  scripts/                 Gateway renderer and fixture loader
  swagger-ui/              Static API documentation
foundation/                Shared Terraform root
global.json                .NET SDK pin
```

1. Open a shell at the root of the new Git repository. Keep any supplied AI instructions, agent definitions and skills in place.
2. Keep the six guides together in `docs/build-plan/`. If you receive the guides separately, place them there before starting the full roadmap.
3. Locate `ui-assets.zip`, `main-page-cover.jpg` and the 15 PNGs in `design-frames/`. The examples use paths relative to `docs/build-plan/`. If the artwork is elsewhere in the repository, record those paths and use them for the asset steps.
4. Check that the relative links between the six guides resolve. Open a local Codex session at the repository root. Use the [bootstrap prompt](#bootstrap-prompt).

At U0, record the design crops in the manifest. At M3g, install the browser artwork. At M9e, compare the rendered screens with the recorded references. [Artwork and comparison states](experience.md#6-install-the-artwork-and-check-the-screens)

During the approved prerequisite check, compare each tool and package version with its pin before running the generator. Keep exact resolved versions and lockfiles. An unavailable version requires a proposed pin change with compatibility checks. Do not silently substitute a newer version. Run the supplied blocks in Bash 4 or later.

### Bootstrap prompt

```text
Read docs/build-plan/README.md and docs/build-plan/scaffold.md. Follow "Start in an empty repository" in scaffold.md.
Propose BOOT r1 in chat. Show each intended file change, command and check. Wait for my approval.

For native Windows sessions, use the following Git Bash settings.
  Include this Bash version check in the BOOT proposal. Run it from PowerShell at the destination root after approval.
  & 'C:\Program Files\Git\bin\bash.exe' --noprofile --norc -c 'export PATH=/usr/bin:$PATH && (( BASH_VERSINFO[0] >= 4 )) && echo $BASH_VERSION'
  Use the same executable and PATH for every Bash block. A bare bash command can select the WSL launcher.
  If Git is installed elsewhere, use the absolute path to its bin\bash.exe.
  If Git Bash is unavailable, report the missing prerequisite and stop.

Use the progress schema in README.md. Record the guide paths, artwork paths and supplied AI files in the approved BOOT entry.
Use the custom agents and local skills for M1. Bring me each agent's own diff proposal before it executes.
Each approval covers one named step and revision. End this first turn after the BOOT proposal.
```

The main session proposes BOOT. Check the supplied AI files before proposing additions or edits. For each installation below, follow the [protected-path installation and discovery procedure](scaffold.md#project-agent-and-skill-installation). Approve the exact file changes first. Check their contents and cumulative inventory in a fresh trusted session before dispatch.

| Installation | Newly available custom agents | Newly available project skills |
|---|---|---|
| BOOT | `restaurant_builder`, `restaurant_tests`, `restaurant_reviewer` | `propose-diff`, `scaffold-proof` |
| SERVICE-BOOT after M1d | `restaurant_planner` | `restaurant-contract`, `restaurant-platform-proof` |
| UI-BOOT before M3a | `experience_planner` | `restaurant-ui-contract`, `restaurant-ui-proof` |

Use the TOML and skill definitions in the packet. The installation paths are `.codex/agents/<file>.toml` and `.agents/skills/<name>/SKILL.md`. Custom agents inherit the parent session's permissions. The coordinator enforces the approval sequence in conversation. Check revision, refusal and resume behavior with the first builder proposal. [Approval checks](acceptance.md#agent-approval-checks) · [Official Codex manual](https://developers.openai.com/codex/codex-manual.md)

All six skills are project-authored. The Codex build requires zero external skill downloads. For manual installation, copy each definition without its Markdown fences to the path above its code block. Include the matching agent TOML files and the instructions for `AGENTS.md`. [BOOT files](scaffold.md#boot-files) · [SERVICE-BOOT files](scaffold.md#6-configure-feature-planning-and-platform-review) · [UI-BOOT files](experience.md#7-configure-the-agents-and-skills)

### Progress file and recovery

Maintain `docs/build-progress.md` in the destination. Use the following fields for each attempt. Keep earlier results when a check fails or requires another run.

```markdown
# Build progress

## Current handoff
- Last passing slice and evidence:
- Next slice and first executable action:
- Required input or event, its owner and when to retry:

## Inputs and decisions
| ID | Affected slice | Baseline or exact question | Owner | Answer or private input reference | Status |
|---|---|---|---|---|---|

## Session attempts
| Slice / step / revision | Agent / UTC time / developer approval | Status | Prerequisite evidence and inputs | Approved proposal | Actual changes |
|---|---|---|---|---|---|

Save the approved per-file changes, proposed hunks, commands and expected effects under each attempt.

## Check results
| Attempt | Local or deployed / environment label | Command or actor action | Fixture aliases and UTC times | Expected | Observed / counts / evidence reference | Result |
|---|---|---|---|---|---|---|

## Open work
| Slice | Failed check or exact missing input | Effect | Concrete next action and owner |
|---|---|---|---|
```

Use `pending`, `active`, `blocked` or `passed` for a slice. Mark it passed when its required checks pass. Record a skipped check or timeout as pending. Record the status, exit code, observed response and stored effect where applicable. Keep test identities under fixture aliases. Store deployment values and credentials privately. Refer to evidence by a redacted file path or run label.

On resumption, check the last result against the working tree. For an interrupted booking, submission, deployment or mail send, use the local evidence to propose a read-only reconciliation. Wait for approval before querying the environment. Use the observed state to decide whether to propose a retry on the specified fixture. If an input is missing, record the exact question and propose an independent step.

### Reusable milestone prompt

```text
Prepare slice <ID> from this roadmap. Read AGENTS.md, docs/build-progress.md and the required slice inputs.
Check prerequisites, operation assignments and fixtures. Select one named custom agent for the next step.
Ask it to propose its file-level diff, commands, expected effects and evidence using the propose-diff skill.
Show me the proposal and wait. Execute only after I explicitly approve that step and revision.
Get a separate approval for each subsequent test, implementation, review, verification or retry step.
Include the progress edit in the proposal. Record actual results, any missing input and the next action.
```

### Agent steps after the scaffold

After M1d, complete SERVICE-BOOT from [scaffold section 6](scaffold.md#6-configure-feature-planning-and-platform-review). Before M3a, also complete UI-BOOT from [experience section 7](experience.md#7-configure-the-agents-and-skills). These steps install complete project-authored agent and skill definitions. Their installation needs its own approval.

Use this sequence for each M2–M9 slice. A UI slice uses `experience_planner`. Other slices use `restaurant_planner`. Combined slices select one plan owner and name both contract and UI checks. Every row is a separate proposal and approval. Only the main session relays approval.

| Step suffix | Custom agent | Proposed artifact or effect | Required result |
|---|---|---|---|
| PLAN | Appropriate planner | `docs/plans/<slice>.md` or `docs/design/<slice>-plan.md`, plus acceptance ledger definitions | Dependencies, atomic cases, contracts, target paths, proposed changes and check commands are explicit. |
| PLAN-REVIEW | `restaurant_reviewer` | Findings in chat, empty authored source diff | Plan matches packet and decisions. The reviewer identifies omissions before tests or implementation. |
| TEST | `restaurant_tests` | Tests, fixtures and declared test configuration | Record the expected behavioral failure. Distinguish it from unavailable tools or broken setup. |
| TEST-REVIEW | `restaurant_reviewer` | Findings in chat, empty authored source diff | Tests derive from the approved contract and can detect incorrect outputs or missing effects. |
| BUILD | `restaurant_builder` | Production files, dependencies and declared checks | Approved cases pass. Report the actual diff, warnings and command results. |
| REVIEW | `restaurant_reviewer` | Independent checks and findings | Compare code and tests with the approved scope and acceptance ledger. Use `restaurant-platform-proof` for infrastructure. |
| `VERIFY` or `EXECUTE` | Builder for operator actions, reviewer for verification | Exact local or remote action, output files and progress update | Record observations from the specified environment. A local mock cannot prove an AWS integration. |

PLAN lists justified omissions for a deployment-only, asset-only or documentation-only slice. For example, an approved cloud verification can omit TEST and BUILD. Meaningful checks still apply. The reviewer checks those omissions before execution. The explicit M1 sequence remains unchanged.

The proposal names a step and revision, such as `M5e.BUILD r1`. Include every authored path, proposed hunk, generated output group, command and remote effect. Record the input baseline and planned progress edits. A reviewer can propose no source changes while declaring build caches and test outputs. The coordinator ends the turn after relaying the proposal.

For example, `APPROVE M2a.PLAN r1` lets `restaurant_planner` write its proposed dispatch plan and ledger cases. The coordinator records that approval and the result. The reviewer next proposes `M2a.PLAN-REVIEW r1` with its input files, checks and expected empty source diff. If you request a revision, the agent returns the revised proposal in chat and waits again. A fresh session asks for fresh approval, including after an interruption.

Only an explicit developer response such as `APPROVE M5e.BUILD r1` permits that step. Recheck relevant input hashes before execution. A changed baseline, unexpected failure, extra path or changed command requires a revised proposal. Silence, tool approval, a passing review and approval of another step do not authorize work. Fixes return to the author. They need new approval and a separately approved recheck.

Check the proposal baseline before the coordinator records the exact approval in the progress file. Treat only that declared entry as an expected change before the agent starts. The final progress write records actual changes and results. Both writes belong in the approved proposal. During execution, ledger result updates belong to the coordinator's declared scope. Case definitions belong to the planner. For interrupted effects, follow the approved read and retry sequence in [Progress file and recovery](#progress-file-and-recovery).

For M8, review the saved Terraform plan before proposing its application. Include plan identity, target account, region, resource effects and recovery limits. Backend deployment, seeding, publishing, mail sends and fixture cleanup are separate operator steps. Approval of a deployment milestone alone does not authorize these actions.

## Delivery sequence

Each row defines a slice. A slice can span several approvals or sessions. The prerequisites column names the results it consumes. Use the [operation assignments](#http-operation-assignments) for method ownership. Each feature session delivers handler tests for its assigned operations. A later session can exercise those operations from another actor's screen.

Use M1–M9 as the execution order. U0–U9 identify UI work within those milestones. Track a browser case once under its owning M slice and tag it with its U identifier. For a mixed slice, split oversized changes into independently approved service and browser steps. Give each step a single author. [UI scope and checks](experience.md#8-develop-one-observable-ui-slice-at-a-time)

| When | Handoff between slices |
|---|---|
| After UI-BOOT | Start U0 with an approved `experience_planner` step for `docs/design/manifest.md`. Record the supplied reference file, verified Figma node or evidence gap and the expected crop for each state. Build shared controls as their first screens need them. M3g owns asset installation and the home and deep-link checks. |
| M3a through M3g | Use U1 for accounts and U2 for discovery. M3e can test the location review panel with HTTP fixtures. Connect and check the feedback operation at M6c. |
| M4 through M5 | Use U3 for booking and U4 for the account cart. M4b tests booking confirmation. M5a verifies copying a usable invitation. U5 covers the guest session. U6 covers owner review and submission. |
| M6 through M7e | U7 covers staff service and U8 covers reports. At M7e, run the local U9 journey and reconcile evidence for U0–U8. |
| M8 through M9i | Publish the integrated build at M8e. Record the deployed U9 journey across M9a–h. M9i consumes those results. |

### M1. Scaffold and local build

Use the pinned tools and exact generator commands in the [scaffold](scaffold.md). After BOOT, follow its [per-agent step sequence](scaffold.md#run-one-approved-step-at-a-time). M1 ends with zero product routes.

| Slice | Prerequisites | Implementation boundary and target artifacts | Completion check |
|---|---|---|---|
| M1a · Browser | BOOT, Bash, Node 24.16.0, npm 11, Chrome or Chromium, package access | Generate `web/`. Add the shell, router, HTTP client, production hooks, lockfile and two browser specs. | Both TypeScript projects compile. The shell renders and the HTTP test keeps the stage segment. The positive and missing-URL builds give the expected results. |
| M1b · Service | BOOT, Bash, .NET SDK 10.0.404, package access | Create `global.json`, `service/Restaurant.slnx`, three Lambda projects, four package locks and the xUnit project. | Locked restore and nonincremental build succeed. Invoke all three entry points through the [scaffold tests](scaffold.md#5-prove-the-scaffold-locally). |
| M1c · Foundation | BOOT, Bash, Terraform 1.10–1.x, provider access | Create `foundation/` with S3 backend configuration, variables and the AWS provider lock. | Backend-free initialization selects provider 5.100.0. Formatting and validation pass. |
| M1d · Clean build | M1a–c | Check the ignore rules installed at BOOT and run all three builds from their locked inputs. | The [local scaffold gate](scaffold.md#5-prove-the-scaffold-locally) passes. Record test counts, bundle size, warnings and hook results. |

### M2. Dispatch, data and deployment declarations

Complete SERVICE-BOOT first. Use synthetic bindings throughout M2. Reserve a handler entry for each product operation. Count a working operation only after its feature slice passes. [API Lambda](api-contract.md#api-lambda) · [Service construction](platform.md#service-construction)

| Slice | Prerequisites | Implementation boundary and target artifacts | Completion check |
|---|---|---|---|
| M2a · HTTP contract | M1d | Create `service/openapi.json`, the API dispatch registry, wire types and parity tests. Wire the dispatcher into the API Lambda. | Check all 69 declarations, literal route precedence, parameter capture and unknown-route 404. Check the two location parameter mappings for OpenAPI. |
| M2b · Storage | M2a | Create entity mappings, repository interfaces and the 13 table declarations in `service/deployment_resources.json`. | Compare every key, type and all 14 GSI definitions with the [schema](platform.md#dynamodb-schema). Round-trip fixture timestamps, numeric states and absent bonus fields. |
| M2c · Gateway and functions | M2a, M2b | Create `service/scripts/render-gateway.py`, three Lambda manifests, execution roles, policies and worker mapping. Prepare `service/swagger-ui/`. | Compare registry, OpenAPI and rendered gateway sets. Check 41 Cognito and 28 NONE operations, 51 preflights, all handler bindings and CIDR validation. [Gateway generation](platform.md#generate-the-test-gateway) |
| M2d · Shared resources | M1c, M2c | Implement Terraform resources and outputs for identity, storage, hosting, queues and scheduling in `foundation/`. | Backend-free validation passes. Trace each cross-tool input to one output or private deployment input. Check the Swagger bucket has one owner. [Resource ownership](platform.md#resource-ownership) |

### M3. Accounts, inventory and discovery

Use the [account and discovery cases](acceptance.md#accounts-and-discovery), [customer journeys](experience.md#2-customer-journeys) and [seed relationships](acceptance.md#seed-records-and-relationships). Use synthetic records until the deployment session supplies account subjects. Complete [UI-BOOT](experience.md#7-configure-the-agents-and-skills) before M3a. Use the UI slice sequence alongside the service work.

| Slice | Prerequisites | Implementation boundary and target artifacts | Completion check |
|---|---|---|---|
| M3a · Account session | M2a, M2b, UI-BOOT | Build registration, sign-in and current-user handlers. Add the browser auth client, account interceptor, guards, header and role navigation. | Mismatched passwords return 400. Valid registration creates a Customer with status `CONFIRMED`. Sign-in and profile read agree on the subject. Test landing routes for three roles. |
| M3b · Profile | M3a | Build name, password and image handlers plus both profile tabs. Wire private object storage and the profile mapping. | Changed names survive reload. The private image has a signed read URL. The new password works. Check ID-token and access-token placement. |
| M3c · Location and table inventory | M3a, M2b | Implement location and table administration, location reads and their repositories. Add fixtures for dependencies and forced removal. | Fixture locations report three tables and one table. Test guarded table removal, forced location cleanup and the contracted roles. |
| M3d · Waiter assignments | M3a, M3c | Implement waiter membership, location assignments and the staff directory search. | Assign W to L and V to M. Duplicate assignment returns 409. Removal clears the membership and record. Test the waiter-only search. |
| M3e · Menu and discovery | M3c | Implement dishes, location menu links, home, menu and location detail. Add URL filters, loading and empty states. | The public location menu returns four dishes at L and an empty list at M. Open `/menu?category=MainCourse&sort=PriceAscending` directly. After reload, expect the matching API filters and bowl before platter. Check an empty query and a missing detail. |
| M3f · Repeatable fixtures | M3b–e | Add the fixture loader under `service/scripts/`. Bind aliases to subjects, objects and keys. Provide separate booking, reporting and [12-seat visual fixtures](acceptance.md#large-group-visual-fixture). | Load an empty test store. Check five account fixtures with status `CONFIRMED`, two assignments, four tables and four linked dishes. Test [single-visit, multi-day and Friday scenario preflights](platform.md#report-scenarios) against extra aggregates and stale history. |
| M3g · Artwork | M3e, U0 design manifest | Install supplied artwork, export accessible Figma assets or create declared placeholders in `web/public/`. Bundle Poppins and apply shared controls and responsive styles. | Build the browser. Check brand, hero, image fallbacks and fonts on home and a deep link. Record outstanding artwork equivalence separately. [Artwork acquisition](experience.md#6-install-the-artwork-and-check-the-screens) |

### M4. Booking and personal orders

Use the [booking and solo cases](acceptance.md#booking-and-the-solo-cart) for fixture times, status codes and stored effects.

| Slice | Prerequisites | Implementation boundary and target artifacts | Completion check |
|---|---|---|---|
| M4a · Availability | M3f | Build availability and slot queries plus the table search and draft editor in `web/`. | Three seats at L return T4 and T5. T4 returns seven starts on the empty fixture day. The last slot ends at 22:00. |
| M4b · Book and list | M4a | Implement customer and waiter booking, list and detail handlers. Build customer confirmation and the Reservations cards. | Creation returns 201. The assigned waiter lists the booking once. Three seats create one Open group. A one-seat booking creates zero groups. Check lead, capacity and buffer cases. An Admin-only account can book for itself (201) and gets 403 on list. |
| M4c · Change a booking | M4b | Add booking edit and cancellation, group synchronization, waiter-list cleanup and card actions. | A conflicting edit returns 409 and preserves the booking. Two seats to one and back reuse the invite. Check both cancellation cutoffs. Cancelling a customer-linked group booking closes its existing group at the same key. |
| M4d · Personal dishes | M4b, M3e | Build active order reads, create, replace and cancel. Persist personal dishes and the waiter notice. Connect menu actions and cart quantities. | Two salads create one Pending line and one notice. Booking menu filter changes and reload preserve the `preOrder`, `reservationId` and `reservationLabel`. A second create fails. Replacement resets line state. A cancelled order disappears from active reads. |
| M4e · Cart actions | M4c, M4d | Build solo submission and reopening, plus group-owner Save. Complete the cart drawer, empty state and cancelled-booking filter. | Solo status changes from 0 to 3 and back to 0. Group Save preserves personal edits without sending a solo submit. Check cutoff equality and one second later. [Cart actions](experience.md#3-from-pre-order-to-restaurant) |

### M5. Invitations, owner review and the group bill

Use separate guest and account credentials. The owner opens the review dialog from the reservation card. [Guest and removal cases](acceptance.md#guest-seats-submission-and-removal) · [Consolidation cases](acceptance.md#consolidation-and-the-saved-bill)

| Slice | Prerequisites | Implementation boundary and target artifacts | Completion check |
|---|---|---|---|
| M5a · Seat and invitation | M4b, M4c | Build invite lookup, guest join and owner marker creation. Add invitation copying, direct entry, capacity and expired screens. | Two owner lookups return the same marker. Two guests fit the three-seat fixture. A third join returns the capacity error. The session rows store bearer hashes. The original invite for the cancelled M4c group returns 400 `GroupReservationExpired`. |
| M5b · Guest cart | M5a, M3e | Build guest menu, quantity changes, personal submission and receipt. Persist browser state per invite. | At a full table J reloads the same draft, submits three salads and reloads the $36 receipt. A new browser sees the full-table message. At M the guest menu falls back to four dishes. A repeat returns 409. A different session's credential cannot read J's cart. |
| M5c · Owner snapshot and bonus | M5b, M4e | Build group status, owner snapshot, bonus calculator and the reservation-card dialog. Add the development-only demo and seat strip. | Check all full-group and incomplete-group previews at the [UTC boundaries](acceptance.md#utc-bonus-boundaries). The snapshot includes draft subtotals. The review footer counts submitted guests and the owner once. |
| M5d · Guest removal | M5c | Build removal in an Open group. Wire the nested dialog, focus handling, returned snapshot and refreshed status. | Keep sends zero requests. Removing J frees one seat. Capacity stays three. Owner removal and wrong-owner removal preserve the selected row. |
| M5e · Submit to restaurant | M5c, M5d | Implement the conditional group/order transaction and partial-submit confirmation. Restore the personal breakdown when reopening the read-only dialog. | Seven guest salads become eight merged salads with the owner's line. The $136 order saves a 10% award. Check the persisted tier and percent for every UTC boundary. Repeat submission preserves the order. Test owner-only, guest-only, empty and failed-condition cases. |

### M6. Waiter service, feedback and completion

Use the [staff journeys](experience.md#4-staff-journeys) and [waiter acceptance cases](acceptance.md#waiter-service-feedback-and-reporting). Use a separate visit for feedback and completion.

| Slice | Prerequisites | Implementation boundary and target artifacts | Completion check |
|---|---|---|---|
| M6a · Waiter dashboard | M3d, M4c, M4d | Add table reassignment, unread notices and read actions. Connect staff booking, postponement, cancellation and directory search on the dashboard. | W moves the booking to T5. An undersized table and a foreign location fail. The notice disappears from W's unread list after W reads it. V cannot mark it read. |
| M6b · Dish decisions and bill | M6a, M5e | Build dish confirmation and rejection. Connect the waiter order page and bill. Exercise dish entry on a seeded InProgress booking. | W opens the status-3 order from the card with `hasSubmittedPreOrder=false`. W sees $122.40 due before decisions and $99.90 after rejecting platter. Test the $10.80 saved-award case, rounding and the waiter cutoff. |
| M6c · Feedback | M4b, M3e | Build review creation, editing, reservation reads and paginated location reviews. Add the signed-in feedback dialog. Keep QR issuance disabled. | One review per type persists. A duplicate returns 409. Editing keeps the original key. Test both resolved Customer and null-role creation. [Feedback cases](acceptance.md#feedback-and-completion) |
| M6d · Service transitions | M6a–c | Build start and finish actions and the completion producer. Connect waiter order entry to the live InProgress transition. | Start a customer-linked visit and add a dish. Starting service closes a Submitted group. Successful completion also closes an existing group. Check its key and expired invite. Completion without feedback returns 400. Completing RF with both ratings saves status 3 and emits one zero-revenue envelope. [Completion and SQS](platform.md#reservation-completion-and-sqs) |

### M7. Reporting and local integration

Use [report processing](platform.md#report-pipeline) for worker, file and email formats. Each entry point has its own arithmetic and evidence.

| Slice | Prerequisites | Implementation boundary and target artifacts | Completion check |
|---|---|---|---|
| M7a · Queue worker | M6d, M2c | Implement `reports-handler`, daily aggregate writes and partial batch responses. | RF then RF2 produce one row with two orders, 2.5 hours and revenue 20. Only the transient failure returns a message ID. [Aggregate cases](acceptance.md#daily-aggregate) |
| M7b · Report generation | M7a, M3a | Implement generation, caller history and the Admin report filters and results. | Service and Sales produce the [expected rows and deltas](acceptance.md#on-demand-reports). A repeat reuses history. An empty query shows the empty state. |
| M7c · Report files | M7b | Implement the download handler and the browser's file requests for the selected filters. | Read four orders from each of CSV, PDF and binary XLS. Check MIME, filename, byte encoding and empty-history behavior. [Download example](api-contract.md#report-download-example) |
| M7d · Weekly sender | M7a, M3f | Implement `report-sender` with an injected clock, paginated group lookup and SES delivery. | Capture one mail with two ordered CSV attachments and zero history writes. Check both periods and the weekly deltas. [Weekly fixture](acceptance.md#weekly-email) |
| M7e · Local integration | M1d, M2d, M3f–g, M4e, M5e, M6d, M7a–d | Exercise account, guest, owner, waiter and Admin flows through browser tests and Lambda entry points. [Trace a completed visit](acceptance.md#trace-one-completed-visit-to-both-reports) through the worker, both exports and captured mail. Complete fixture, route and manifest coverage. | All [local gates](#local-verification-commands) pass. Record a successful handler case for each of 69 operations and every applicable local acceptance case. |

### M8. Deploy and seed an isolated test environment

Use the deployment owner's environment inputs. Follow the Bash blocks in [fresh-account deployment](platform.md#fresh-account-deployment) in order. Each shell invocation can start with an empty environment, even within one Codex session.

At M8a, include the private run directory and its local handoff file in the proposal. Record their absolute paths privately. Save the target profile name, region, expected account, workspace paths and bucket names there. Append resolved outputs and the approved bundle name as their steps finish. Keep credentials in the profile and fixture secrets in the operator's environment.

In each later command proposal, include restoring those bindings, activating the existing Syndicate environment when needed, and selecting the working directory. Reuse the saved plan, checksum and fixture bindings from the same run directory. If that directory disappears, propose a reconciliation before recreating any artifact or repeating a cloud action.

| Slice | Prerequisites | Implementation boundary and target artifacts | Completion check |
|---|---|---|---|
| M8a · State and plan | M7e, M2d, target account and deployment profile | Bootstrap private state storage. Initialize the remote backend. Save a Terraform plan for the named environment. | Check account and region. Inspect the plan against the ownership table. The plan contains only shared resources. |
| M8b · Foundation | M8a, reviewed plan | Apply that plan. Capture the pool, client, four application buckets and both CloudFront outputs privately. | Read each required output. Check the queue, DLQ and Scheduler target names against the service manifests. [Foundation procedure](platform.md#1-bootstrap-state-and-apply-the-shared-foundation) |
| M8c · Backend | M8b, tester CIDRs, artifact bucket and SES bindings | Bind Syndicate aliases, render the restricted gateway and deploy the functions. | Check 13 active tables, 14 GSIs, three `dev` aliases and an enabled worker mapping. [Backend procedure](platform.md#2-bind-and-deploy-the-backend) |
| M8d · Seed | M8c, controlled accounts | Run the M3f fixture loader with the deployment outputs. Refresh ID tokens after group changes. | Check five bound subjects, two waiter assignments, the catalog objects and their stored URLs. [Seed relationships](acceptance.md#seed-records-and-relationships) |
| M8e · Publish | M8d, deployed `develop` stage | Build `web/` with the real `BACKEND_URL`. Publish its browser output and the stage-bound Swagger UI. Invalidate the distribution. | Load the published definition and SPA. Root and direct invite paths serve the same shell. Check private origin access, catalog image access and PATCH preflight. [Publishing procedure](platform.md#3-publish-the-browser-and-swagger-ui) |

### M9. Deployed acceptance and handoff

Use the production build and the seeded stage. Capture actual UTC times, fixture aliases, browser results and persisted rows. Use independent copies for alternatives. Allow up to 60 seconds for ordinary index and aggregate reads. Use the [worker procedure](platform.md#check-the-worker-with-one-message) for the longer DLQ check. Keep a timeout pending. [Run the cases](acceptance.md#run-the-cases)

| Slice | Prerequisites | Implementation boundary and target artifacts | Completion check |
|---|---|---|---|
| M9a · Access and discovery | M8e, test clients inside and outside the allowed networks | Record stage, browser and storage evidence for accounts, public inventory and filtered search. | From an allowed network, expect 200 for the catalog and 401 for reports without credentials. The outside client gets catalog 403. Check role navigation, signed image reads and fixture search results. |
| M9b · Booking and solo cart | M9a | Exercise slot selection, booking changes, group resizing and the solo cart. Record the booking, waiter assignment, order and notice. | Run the [deployed booking cases](acceptance.md#booking-and-the-solo-cart) with the specified clock margins. Check conflict responses, the solo status sequence and cancellation cleanup. |
| M9c · Guest and owner | M9b | Run direct invitation, guest reload, owner removal and consolidation in separate browser profiles. Capture the group, sessions and order. | Check the $122.40 group bill, the stored quantities and a single committed submission under duplicate requests. Compare live previews and persisted awards for the [deployed UTC variants](acceptance.md#utc-bonus-boundaries). |
| M9d · Waiter service | M9c | Exercise staff booking, table changes, notifications and in-service dish entry. Reopen the saved group order as W. | Check W and V's scope, the decision cutoff and the $99.90 adjusted bill. Compare the saved award with live progress in the $10.80 case. [Waiter cases](acceptance.md#waiter-service-feedback-and-reporting) |
| M9e · Visual comparison | M3g, M9c and design evidence | Capture home, search, carts and all 15 written comparison states. Load the 12-seat fixture for M08. Compare available references and test focus and scrolling. | Record results at 1440 × 900 and 390 × 844. Check C1 at 1280 × 1013. Compare each desktop crop at its specified size and record its bounds. Missing references remain pending. An approved replacement changes the visual target explicitly. [Visual checks](experience.md#6-install-the-artwork-and-check-the-screens) |
| M9f · Feedback and queue | M8e, verified empty `single-visit` scenario | Prepare RF, edit its feedback and complete it once through the API. Trace SQS to the waiter/date row. Exercise the single-rating and disposable redrive cases outside this dataset. | Check the first [aggregate](acceptance.md#daily-aggregate) and hand its key, RF ID and F to M9g. Reserve RF2 for M9g. Read the tagged DLQ record within 2,400 seconds. [Worker proof](platform.md#check-the-worker-with-one-message) |
| M9g · Downloads and manual email | M9f's RF row, verified SES and controlled inbox | Reuse RF for the [single-visit trace](acceptance.md#trace-one-completed-visit-to-both-reports). Check both report types, six downloads, two inbox attachments and unchanged history after mail. Then send RF2 once and check the second aggregate. | Run the independent `multi-day` scenario. Check its report deltas, six files and manual delivery. Record each [scenario checkpoint](platform.md#report-scenarios) and its evidence. |
| M9h · Scheduled delivery | M8d, Friday fixture, verified SES and controlled inbox | Prepare and check the independent `friday` dataset for both periods before enabling the schedule. Correlate Scheduler, Lambda, SES and recipient evidence for that run. | The Friday 08:00 UTC invocation produces one received message with the two expected CSVs. Record its own timestamp and attachment totals. [Weekly delivery](acceptance.md#weekly-email) |
| M9i · Handoff | M9a–h | Reconcile all acceptance cases with the progress records, decisions and evidence. Complete the [handoff checklist](#final-handoff-checklist). | Every required check has an observed result. Mark isolated acceptance passed only when all required results pass. Record release decisions separately. |

Reserve the Friday observation window early. Keep its dataset isolated throughout that window. A shared test environment requires a separately approved record-level reset between scenarios. Keep scheduled delivery pending until the controlled inbox receives both attachments.

## HTTP operation assignments

Each pair has one implementation owner. M2 declares the interfaces. Each owner delivers the success case and the specified error cases through the API Lambda. M7e compares all 69 pairs against the [contract checks](api-contract.md#contract-checks). Generated OPTIONS methods are additional preflight checks.

**[Accounts and profiles](api-contract.md#accounts-and-profiles)** (9)

| Slice | HTTP operations |
|---|---|
| M3a | `POST /register` · `POST /signin` · `GET /me` |
| M3b | `PUT /me` · `PUT /me/change-password` · `GET /users/{id}/profile-image` · `PUT /me/profile-image` · `GET /users/{id}/name` |
| M3d | `GET /users` |

**[Locations, tables and waiters](api-contract.md#locations-tables-and-waiters)** (16)

| Slice | HTTP operations |
|---|---|
| M3c | `POST /locations` · `GET /locations` · `GET /locations/{id}` · `PUT /locations/{id}` · `DELETE /locations/{id}` · `POST /tables` · `GET /locations/{locationId}/tables/all` · `PUT /tables/{id}` · `DELETE /tables/{id}` |
| M3d | `POST /waiters` · `GET /waiters/{userId}/location` · `DELETE /waiters` |
| M3e | `GET /locations/{id}/dishes` · `DELETE /locations/{locationId}/dishes/{dishId}` |
| M4a | `GET /available-tables` · `GET /tables/{id}/available-time-slots` |

**[Dishes](api-contract.md#dishes)** (6)

| Slice | HTTP operations |
|---|---|
| M3e | `POST /dishes` · `GET /dishes` · `GET /dishes/popular` · `GET /dishes/{id}` · `PUT /dishes/{id}` · `DELETE /dishes/{id}` |

**[Reservations](api-contract.md#reservations)** (8)

| Slice | HTTP operations |
|---|---|
| M4b | `POST /reservations` · `GET /reservations` · `GET /reservations/{reservationId}` |
| M4c | `DELETE /reservations` · `PUT /reservations` |
| M6a | `PATCH /reservations/{reservationId}/table` |
| M6c | `GET /reservations/{reservationId}/feedback` |
| M6d | `PATCH /reservations/{reservationId}/status` |

**[Personal orders and waiter actions](api-contract.md#personal-orders-and-waiter-actions)** (9)

| Slice | HTTP operations |
|---|---|
| M4d | `GET /orders` · `GET /orders/{reservationId}` · `POST /orders` · `PUT /orders/{reservationId}` · `DELETE /orders/{reservationId}` |
| M4e | `POST /orders/{reservationId}/submit` · `POST /orders/{reservationId}/unsubmit` |
| M6b | `PATCH /reservations/{reservationId}/order/confirmations/{dishId}` · `PATCH /reservations/{reservationId}/order/cancellations/{dishId}` |

**[Group invitations and guest carts](api-contract.md#group-invitations-and-guest-carts)** (13)

| Slice | HTTP operations |
|---|---|
| M5a | `GET /reservations/{reservationId}/invite-token` · `GET /guest/invites/{token}` · `POST /guest/sessions` · `GET /reservations/{reservationId}/guest-session-id` |
| M5b | `GET /guest/sessions/{guestSessionId}` · `GET /guest/sessions/{guestSessionId}/menu` · `POST /guest/sessions/{guestSessionId}/dishes` · `DELETE /guest/sessions/{guestSessionId}/dishes` · `POST /guest/sessions/{guestSessionId}/submit` |
| M5c | `GET /guest/groups/{groupReservationId}/status` · `GET /guest/groups/{groupReservationId}/sessions` |
| M5d | `DELETE /guest/groups/{groupReservationId}/sessions/{guestSessionId}` |
| M5e | `POST /guest/groups/{groupReservationId}/submit` |

**[Feedback](api-contract.md#feedback)** (3)

| Slice | HTTP operations |
|---|---|
| M6c | `GET /feedback` · `POST /feedback` · `PUT /feedback` |

**[Reports and notifications](api-contract.md#reports-and-notifications)** (5)

| Slice | HTTP operations |
|---|---|
| M6a | `GET /notifications` · `PATCH /notifications/{id}/read` |
| M7b | `GET /reports/generate` · `GET /reports` |
| M7c | `GET /reports/download` |

## Local verification commands

Run the [complete command block](scaffold.md#5-prove-the-scaffold-locally) from the destination root at M1d and M7e. Run the affected checks at each intervening slice. Use the synthetic stage from the scaffold for local builds.

| Gate | Required result |
|---|---|
| Browser | In `web/`, `npm ci` succeeds. Both app and spec TypeScript checks pass. The production build passes both hooks with a valid stage. Missing `BACKEND_URL` fails the build. The output contains `dist/web/browser/index.html`. Record ChromeHeadless Jasmine totals, initial bundle size and budget warnings. |
| Service | Locked restore, nonincremental solution build and the xUnit project pass. Record test totals and build warnings. Invoke the API, worker and sender through their Lambda entry points. Use an injected clock and recording collaborators. |
| Infrastructure | Formatting, backend-free initialization with the provider lock, and validation pass. Check the manifests with synthetic bindings. Check the remote Terraform plan at M8a. |
| Contract at M2 and M7 | Compare the exact method, literal segments, parameter names, case and gateway access against the operation tables. Apply the two documented location-parameter mappings when comparing the registry with OpenAPI and the rendered gateway. Fail on missing, duplicate or extra operations. Check all 51 path preflights separately. [Contract checks](api-contract.md#contract-checks) · [Gateway rules](platform.md#build-the-deployment-manifests) |
| Business behavior by M7e | Match the local acceptance rows at their named entry points. Record the actor, fixture, response, UI state and stored or emitted effect. Use the local clock for exact boundaries. [Run the cases](acceptance.md#run-the-cases) |

Keep development fixtures out of production builds. Use them for the reservation-card demo. Use the deployed stage for real account and guest credentials, storage, browser preflight, CDN routing, queue delivery and email. [Browser entry points](experience.md#1-routes-navigation-and-overlays) · [Deployed platform checks](platform.md#check-a-test-deployment)

## Decisions and missing inputs

Use the **isolated test baseline** for M1–M9. Local implementation can start with package access, the pinned tools and synthetic fixtures. AWS values enter at M8. Record each later decision with its owner, affected slices and required checks.

| ID | Baseline for this build | Input or exact question for the developer |
|---|---|---|
| D1 · Access | Use the 41/28 gateway split and application checks from the contract. Restrict the entire deployed test API to tester CIDRs from its first deployment. | Which roles and locations may manage inventory, assignments and reports at release? Who may read booking, profile, group or invite details? Resolve the [access decisions](api-contract.md#release-decisions) before public exposure. |
| D2 · Guest and owner identity | Keep account ID tokens separate from guest session bearers. Bind owner mutations to the owner. Preserve the guest wire casing and error codes. | Will joining require invitation proof? Which error responses and conditions will protect simultaneous guest edits, removal and group submission at release? [Guest contract](api-contract.md#group-invitations-and-guest-carts) |
| D3 · Feedback and QR | Implement the listed review operations and test both identity lookup outcomes. Keep QR issuance disabled. | Will release accept account reviews only, or a reservation-scoped token? Who can issue or redeem it, for how long, and with what reuse and ownership rules? [Feedback policy](api-contract.md#release-decisions) |
| D4 · Completion and reporting | Preserve the specified transitions, zero completion revenue and worker retry behavior. Prove manual generation and Friday delivery separately. | Which transitions and retries should release allow? How should completion recover from a failed send, deduplicate redelivery and handle concurrent aggregate writes? [Completion and worker behavior](platform.md#reservation-completion-and-sqs) |
| D5 · Report responses and calculations | Keep caller-scoped history, the empty generation text and the documented missing-history response. Preserve the manual and weekly formulas. | Which release roles may export data? Should empty results, missing history or zero comparison values change? Update client, contract and acceptance cases together. [Report cases](acceptance.md#on-demand-reports) |
| D6 · Booking and award | Use the packet's UTC cutoffs, numeric states, conditional submission and saved award. Use dated synthetic fixtures for acceptance. | Which fixture aliases and UTC dates apply to this run? Record them before each deployed case. [Booking](acceptance.md#booking-and-the-solo-cart) · [Bonus boundaries](acceptance.md#utc-bonus-boundaries) |
| D7 · Artwork and release content | Use written journeys and acceptance prices. Keep the visual catalog separate. Record supplied references, Figma exports and unavailable states. Placeholders do not prove visual parity. | Which inaccessible artwork or comparison states need an approved replacement target? Which assets and booking phone number should appear at release? [Visual inventory](experience.md#6-install-the-artwork-and-check-the-screens) |
| D8 · Deployment | Use one test region, private versioned state, `dev` aliases and the `develop` stage. Terraform owns the shared foundation. Syndicate owns the backend. | Which account, region, profile, state bucket/key, artifact bucket, application bucket names and tester CIDRs will M8 use? Can the account serve the specified public catalog and Swagger objects? [Deployment inputs](platform.md#fresh-account-deployment) |
| D9 · Identity and mail | Seed the five account aliases in the isolated pool. Use a controlled Admin recipient. Bind the worker and unqualified scheduled sender as specified. | Who supplies fixture addresses, verified regional SES sender, eligible recipient inbox and Friday observation window? Record the references privately before provisioning or sending. [Scheduled email](platform.md#scheduled-email) |
| D10 · Walk-in orders | A waiter can book a walk-in. Exercise payable dish entry on a customer-linked booking. The Orders key requires a customer subject. | How should a walk-in own a payable order? Decide the key, authorized actor and billing tests before enabling that workflow. [Personal orders](api-contract.md#personal-orders-and-waiter-actions) |
| D11 · Booking integrity | Creation checks the table index and saves the booking, waiter update and optional group in sequence. | What minimum party size should the API enforce? How should simultaneous bookings and interrupted writes resolve? Specify the stored result and retry response before promising either guarantee. [Booking behavior](api-contract.md#reservations) · [Failure cases](acceptance.md#failures-after-a-successful-write) |

For an approved release change, revise the packet contract, consumer and acceptance case together. Give the changed behavior its own evidence in the progress file.

## Final handoff checklist

- [ ] Check that all six guides are present in `docs/build-plan/` and their links resolve. Check the design manifest for supplied files, source nodes, exports and access outcomes. Record gaps and their owners.
- [ ] Check that a fresh session can find `docs/build-progress.md`, the last passing slice and the next action using only the destination repository.
- [ ] Check the approval protocol and installed custom agent/skill inventory. Reconcile each acceptance ledger case with its plan, approval and local or deployed evidence.
- [ ] Record locked build results, actual test totals, bundle size, warnings, contract parity and one handler success for each of the 69 operations.
- [ ] Check the deployment order and ownership. Keep private references to the reviewed plan, foundation outputs, backend deployment, seeded subjects and published browser build.
- [ ] Attach stage evidence for access, CORS, deep links, account and guest journeys, booking, waiter actions, feedback and the saved bill.
- [ ] Attach the persisted group transaction and both RF aggregate checkpoints. For `single-visit` and `multi-day`, attach six downloads and the manual inbox evidence. For `friday`, attach the separate scheduled message and both CSVs.
- [ ] Record frame comparisons, viewport sizes and keyboard results. Leave unavailable evidence pending with its first repeatable check.
- [ ] Reconcile every deployed case with its expected observation. Name any failing slice, missing input or public-release decision, its owner and the next action.
