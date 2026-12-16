# Build progress

## Current handoff
- M1b.4 r1 passed. The independent service review verified the service inventory, locked restore, nonincremental build and three handler cases.
- M1c.1 r1 stopped before creating `foundation/`. Git Bash could not find `terraform` on its PATH.
- M1c.1 r2 stopped at the lock-file comparison. Git Bash ran Terraform 1.14.7 and the module validated. The lock selects AWS 5.100.0 and records the initial exact constraint. The final configuration declares `~> 5.0`.
- M1c.1 r3 passed. The AWS lock selects `5.100.0`, records `~> 5.0` and retains all 16 checksums.
- M1c.2 r1 passed. The independent reviewer verified all four foundation files, formatting, backend-disabled initialization and validation. The next step is a separate M1d.1 r1 proposal from `restaurant_reviewer` for the root ignore review.
- M1d.1 r1 passed. The root ignore rules and six dependency locks met section 4. Request a separate M1d.2 r1 proposal from `restaurant_reviewer`.
- M1d.2 r1 stopped. The browser invocation exited 1 and printed only its wrapper timestamps. The failing command is unknown. The service and Terraform checks are pending. M1d.1 r1 is the last passing step.
- M1d.2 r2 stopped before `npm ci`. The selected portable Node installation reported npm `11.13.0`. The approved preflight requires `11.19.1`. M1d.1 r1 is the last passing step.
- M1 passed with M1d.2 r3. The independent clean-build review passed the browser, service and foundation gates and verified the closing inventory. The next step is a separate SERVICE-BOOT r1 proposal.
- SERVICE-BOOT r1 installed. Fresh-session discovery pending.
- SERVICE-BOOT.DISCOVER r1 passed. The session loaded the approved repository instructions, four project agents and four project skills. Next proposal: M2a.PLAN r1 from restaurant_planner.
- M2a.PLAN r1 stopped at planner handoff on a usage limit. Both planner documents are pending. The next proposal is M2a.PLAN r2 from `restaurant_planner`.
- M2a.PLAN r2 passed. The dispatch plan and acceptance definitions are ready for M2a.PLAN-REVIEW r1 from `restaurant_reviewer`.
- M2a.PLAN-REVIEW r1 stopped during declaration comparison. The reviewer's extraction included prose. The next proposal is M2a.PLAN-REVIEW r2 from `restaurant_reviewer`, with extraction restricted to operation table rows.
- M2a.PLAN-REVIEW r2 matched all 69 operation declarations and found a gap in three report-download cases. Before M2a.TEST, `restaurant_planner` must propose exact filename assertions for CSV, PDF and XLS.
- M2a.PLAN r3 corrected all three filename definitions and passed its checks. The next proposal is M2a.PLAN-REVIEW r3 from `restaurant_reviewer`.
- M2a.PLAN-REVIEW r3 passed. The independent reviewer confirmed the exact CSV, PDF and XLS filename definitions. The next proposal is M2a.TEST r1 from `restaurant_tests`.
- M2a.TEST r1 passed its expected-failure check. The literal route returned 404 where its test expects 200. All three M1 tests passed. The next proposal is M2a.TEST-REVIEW r1 from `restaurant_reviewer`.
- M2a.TEST-REVIEW r1 stopped on a schema assertion shared by `API-DECL-POST-REGISTER` and `API-OPENAPI-SCHEMAS`. It accepts an undeclared Boolean branch for a successful registration. The next proposal is M2a.TEST r2 from `restaurant_tests`. The remaining review and test replay are pending before BUILD.
- M2a.TEST r2 passed its expected-failure check. Both regression rows rejected the extra Boolean and accepted the documented alternatives. The full suite matched the expected five passes and 179 failures. Next is a separate M2a.TEST-REVIEW r2 proposal from `restaurant_reviewer`.
- M2a.TEST-REVIEW r2 stopped during source inspection. The registration assertion rejects a Boolean alternative at the response root but accepts one inside the required `message` property. The next proposal is M2a.TEST r3 from `restaurant_tests`.
- M2a.TEST r3 reproduced and corrected the nested registration assertion for both `oneOf` and `anyOf`. The full suite matched the expected 5 passes and 179 failures. Next is a separate M2a.TEST-REVIEW r3 proposal from `restaurant_reviewer`.
- M2a.TEST-REVIEW r3 confirmed the nested registration union correction by inspection. The shared matcher accepts contradictory `allOf` definitions for the required `message`. The next proposal is M2a.TEST r4 from `restaurant_tests`.
- M2a.TEST r4 was interrupted by a workspace usage limit. The pre-fix run reproduced the defect in one of three rows. The regression and matcher edits are present. Post-fix verification is pending. The next proposal is M2a.TEST r5 from `restaurant_tests` for the remaining checks.
- M2a.TEST r5 passed its post-fix verification. Both conflicting `allOf` orders were rejected and the compatible pair was accepted. All five focused rows passed, and the full suite matched the expected eight passes and 179 failures. The next step is a separate M2a.TEST-REVIEW r4 proposal from `restaurant_reviewer`.
- M2a.TEST-REVIEW r4 confirmed the type-conflict correction by inspection. The registration matcher still rejects a valid response schema when the last of two string definitions allows null. The next proposal is M2a.TEST r6 from `restaurant_tests`.
- M2a.TEST r6 reproduced and corrected the registration matcher’s order-dependent nullability check. All eight focused tests passed. The full suite matched the expected 11 passes and 179 failures. The next step is a separate M2a.TEST-REVIEW r5 proposal from `restaurant_reviewer`.
- M2a.TEST-REVIEW r5 confirmed the r6 nullability correction by inspection. The registration assertion still accepts a Boolean `message` schema whose only `oneOf` or `anyOf` branch requires a string. The reviewer stopped before replay. The next proposal is M2a.TEST r7 from `restaurant_tests`.
- M2a.TEST r7 reproduced all four incorrect verdicts and corrected the registration success matcher. All 16 focused rows passed. The full suite matched the expected 19 passes and 179 failures. The next proposal is M2a.TEST-REVIEW r6 from `restaurant_reviewer`.
- M2a.TEST-REVIEW r6 confirmed the eight r7 rows by inspection. The registration matcher still accepts conflicting types for the same required property on the enclosing object and a referenced union branch. The next proposal is M2a.TEST r8 from `restaurant_tests`.
- The developer declined `M2a.TEST r8` as written. It did not execute. `M2a.PLAN r4` amends the registration HTTP 200 declaration for `API-DECL-POST-REGISTER` and `API-OPENAPI-SCHEMAS`. The direct `Message` reference and target check supersedes the earlier requirement to accept compatible registration unions.
- M2a.PLAN r4 passed its documentation checks. Two existing definitions now require the direct reference and its valid target. All 109 ledger cases are present. The next proposal is `M2a.PLAN-REVIEW r4` from `restaurant_reviewer`.
- M2a.PLAN-REVIEW r4 stopped at the coordinator's opening baseline check before reviewer handoff. All four file hashes matched. HEAD changed and the working tree was clean. The independent review is pending. The developer will request each subsequent proposal before approving its execution separately.
- M2a.PLAN-REVIEW r4 passed on the fresh handoff. The reviewer confirmed both amended registration definitions and all 109 case IDs. The next step is a separately requested proposal from `restaurant_tests` for the amended registration checks.
- M2a.TEST r9 passed its expected-failure checks. Both single-branch registration wrappers reproduced the defect, and all 12 focused cases passed after the matcher change. The full suite returned the expected 15 passes and 179 failures. The next step is a separately requested M2a.TEST-REVIEW r7 proposal from `restaurant_reviewer`.
- M2a.TEST-REVIEW r7 confirmed the registration correction and completed the full review and replay. Five groups of findings require test corrections before BUILD. The next proposal is M2a.TEST r10 from `restaurant_tests` when requested by the developer.
- M2a.TEST r13 completed the approved replay for the five r7 findings. The first focused run reproduced all 17 invalid inputs accepted by the earlier tests. All 38 corrected focused cases passed. The full pre-BUILD suite returned the expected 41 passes and 180 failures. The next step is a separately requested independent M2a.TEST-REVIEW r8 proposal from `restaurant_reviewer`.
- M2a.TEST-REVIEW r8 reproduced the r13 results and traced all 109 ledger cases. The reviewer found five test gaps, detailed under Check results. BUILD awaits test corrections. The next proposal is M2a.TEST r14 from `restaurant_tests` when requested by the developer.
- M2a.TEST r14 completed the five corrections. The first replay reproduced all 20 incorrect verdicts. All 59 corrected focused tests passed, including the 38 earlier checks. The full pre-BUILD suite returned the expected 62 passes and 180 failures. The next step is a separately requested independent M2a.TEST-REVIEW r9 proposal from `restaurant_reviewer`.
- M2a.TEST-REVIEW r9 confirmed all five r14 corrections and traced all 109 ledger IDs. The replay matched the six expected command exits. Source inspection identified six remaining test gaps, detailed under Check results. BUILD awaits test corrections. The next proposal is M2a.TEST r15 from `restaurant_tests` when requested by the developer.
- M2a.TEST r15 stopped at the locked restore permission request. The 20 new focused rows are present in source. Compilation, the first focused replay and all six assertion corrections are pending. The developer requested that the blocked attempt be recorded. A retry starts at locked restore under a separately proposed M2a.TEST r16.
- M2a.TEST r16 completed the six corrections. The first run reproduced the six review findings with 60 passes and 19 failures. All 79 focused tests then passed. The full pre-implementation suite matched the expected 82 passes and 180 failures. Next is a separate M2a.TEST-REVIEW r10 proposal from `restaurant_reviewer` on the developer's request.
- M2a.TEST-REVIEW r10 verified all six r9 corrections and reproduced the r16 replay. The reviewer found four additional cases where an incorrect response, schema or credential description passes its assertion. BUILD awaits test corrections. The next step, on the developer's request, is an M2a.TEST r17 proposal from `restaurant_tests`.
- M2a.TEST r17 reproduced all four r10 findings. The first focus gave 79 passes and 11 failures. The corrected focus passed all 90 cases. The full pre-implementation suite gave the expected 93 passes and 180 failures. Independent test review awaits a separate developer request.
- M2a.TEST-REVIEW r11 passed. The independent reviewer traced all 109 ledger definitions, verified the four r17 corrections, and reconciled all 180 pre-BUILD failures. M2a.BUILD is ready for a separate developer request.
- A workspace usage limit interrupted M2a.BUILD r1. The five production files are present. The builder's command results are unavailable. The next step is a separate M2a.BUILD r2 proposal from `restaurant_builder` for the unfinished work.
- M2a.BUILD r2 passed. All four projects built with zero warnings or errors. The full suite passed all 273 tests, covering 109 local M2a ledger definitions and the three original scaffold cases. The next step is a separate M2a.REVIEW r1 proposal from `restaurant_reviewer` on the developer's request.
- M2a.REVIEW r1 passed. The independent reviewer confirmed all 109 local definitions and 273 passing tests, with no findings. The next step is a separate M2b.PLAN r1 proposal from `restaurant_planner` on the developer's request.
- M2b.PLAN r1 passed. The storage plan and 88 definitions are ready for independent plan review. The next step is a separate M2b.PLAN-REVIEW r1 proposal from `restaurant_reviewer` on the developer's request.
- M2b.PLAN-REVIEW r1 stopped on a missing repository capability for anonymous dish popularity sorting. M2b.TEST awaits a planner correction and independent recheck. On the developer's request, `restaurant_planner` proposes M2b.PLAN r2.
- M2b.PLAN r2 passed. The plan and two ledger definitions now cover order lines across customers for anonymous dish search. On request, `restaurant_reviewer` proposes M2b.PLAN-REVIEW r2 to recheck the correction and complete the interrupted review. M2b.TEST remains pending.
- M2b.PLAN-REVIEW r2 confirmed the order-line correction and stopped at DATA-REPO-NOTIFICATIONS. The storage plan and ledger omit the operation to save a new unread waiter notice. On request, `restaurant_planner` proposes M2b.PLAN r3. The remaining review and M2b.TEST are pending.
- M2b.PLAN r3 passed. The plan and DATA-REPO-NOTIFICATIONS now cover saving an unread waiter notice separately and propagating a failed save. The developer will request M2b.PLAN-REVIEW r3 separately. The independent recheck and M2b.TEST remain pending.
- M2b.PLAN-REVIEW r3 confirmed the notification save correction and stopped at DATA-REPO-FEEDBACK. The repository checks omit creating a new review. On request, `restaurant_planner` proposes M2b.PLAN r4. The rest of the independent review and M2b.TEST remain pending.
- M2b.PLAN r4 passed. The plan and DATA-REPO-FEEDBACK now require saving both RF reviews and preserving the original Service key and author on edit. On request, `restaurant_reviewer` proposes M2b.PLAN-REVIEW r4 to recheck the correction and complete the interrupted review. M2b.TEST remains pending.
- M2b.PLAN-REVIEW r4 confirmed the feedback creation correction and stopped at DATA-REPO-REPORTS. The weekly sender needs strongly consistent scans across all locations. On request, `restaurant_planner` proposes M2b.PLAN r5. The remaining review and M2b.TEST are pending.
- M2b.PLAN r5 passed its documentation checks. DATA-REPO-REPORTS requires strongly consistent weekly scans across all locations on every page of both UTC periods. Manual scans retain the requested location. The developer will request M2b.PLAN-REVIEW r5 directly. The independent recheck and M2b.TEST remain pending.
- M2b.PLAN-REVIEW r5 passed with no findings. The reviewer confirmed both weekly periods and manual location filtering in DATA-REPO-REPORTS and completed the interrupted storage plan review. On developer request, `restaurant_tests` proposes M2b.TEST r1. All 88 DATA cases remain pending.
- M2b.TEST r1 passed its expected-failure check. The manifest probe identified the missing file. All 273 existing tests passed and the 88 new DATA tests failed at the expected missing inputs. The developer will request M2b.TEST-REVIEW r1 directly.
- M2b.TEST-REVIEW r1 stopped on a missing check in `DATA-MAP-REPORTS-HISTORY` and `DATA-VARIANT-SALES-HISTORY`. Decoded records can contain values from the other report type. On developer request, `restaurant_tests` proposes M2b.TEST r2. The remaining review and replay are pending before BUILD.
- M2b.TEST r2 passed its expected-failure check. Both history cases now check for populated fields from the other report type after decoding. The missing mapper prevented execution of those assertions. On developer request, `restaurant_reviewer` proposes M2b.TEST-REVIEW r2 to recheck the correction and complete the interrupted inspection and replay.
- M2b.TEST-REVIEW r2 passed with no findings. The reviewer confirmed both history corrections by inspection and matched all 88 expected failures by ID. The 273 existing tests passed. All 88 DATA observations remain pending implementation. On developer request, `restaurant_builder` proposes M2b.BUILD r1.
- M2b.BUILD r1 stopped during the API lock refresh. The two approved SDK references and the API lock diff are present. The restore exit is unknown. M2b.TEST-REVIEW r2 remains the last passing step. All 88 DATA cases remain pending. On developer request, `restaurant_builder` proposes M2b.BUILD r2 from the observed state.
- M2b.BUILD r2 stopped at the locked API restore request. The tool returned no session ID or exit code. The r1 API files, reviewed test edit and test lock are unchanged. M2b.TEST-REVIEW r2 remains the last passing step. All 88 DATA cases remain pending. On developer request, `restaurant_builder` proposes M2b.BUILD r3.
- M2b.BUILD r3 stopped at the locked API restore request. The tool reported an interruption after 178.3 seconds and returned no cell ID, session ID or exit code. The closing inventory matched the handoff. M2b.TEST-REVIEW r2 remains the last passing step. All 88 DATA cases remain pending. On developer request, `restaurant_builder` proposes M2b.BUILD r4.
- M2b.BUILD r4 is blocked. The developer directed the coordinator to interrupt the builder after its preparation notice. API restore dispatch and completion remain unknown. The closing inventory matched the handoff. M2b.TEST-REVIEW r2 remains the last passing step. All 88 DATA cases remain pending. A retry requires a separate proposal and approval.
- M2b.BUILD r5 reached its 180-second request limit. The coordinator interrupted the builder. The API restore has no confirmed dispatch or exit. The closing inventory matched the handoff. M2b.TEST-REVIEW r2 remains the last passing step. All 88 DATA observations remain pending. A retry requires a separate proposal and approval.
- M2b.BUILD r6 stopped before launch. Windows denied the process query needed to identify an earlier API restore. M2b.TEST-REVIEW r2 remains the last passing step. All 88 DATA observations remain pending. A retry requires a separate proposal and approval.
- M2b.BUILD r7 verified the API lock and stopped before the test lock refresh. The SDK reported installing an HTTPS development certificate outside the approved outputs. M2b.TEST-REVIEW r2 remains the last passing step. All 88 DATA observations remain pending. A new revision needs separate approval.
- M2b.BUILD r8 stopped at `DATA-REPO-REPORTS`. The build and manifest probe passed. The full suite returned 360 passes and one failure. The previous weekly report range returned zero of two expected rows. Both manual ranges remain unobserved. M2b.TEST-REVIEW r2 remains the last passing step. The next proposal needs a separate developer request.
- [M2b.TEST r3](#m2btest-r3) completed the read-only investigation. The recorder compares encoded UTC timestamps as strings. The saved evidence omits the encoded values and comparison results for the period spanning New Year. `DATA-REPO-REPORTS` remains failed and M2b.BUILD remains blocked. On developer request, `restaurant_tests` can propose a separate diagnostic check of those values.
- [M2b.TEST r4](#m2btest-r4) reproduced the exclusion of both endpoints in one isolated probe. The month-first SDK strings put the December lower bound after the January upper bound in ordinal order. `DATA-REPO-REPORTS` remains failed and BUILD remains blocked. On developer request, `restaurant_tests` can propose M2b.TEST r5 for the recorder and fixture.
- [M2b.TEST r5](#m2btest-r5) passed all 13 repository cases. The recorder now checks the encoded report bounds and compares UTC instants. Both weekly and both manual periods passed. M2b.BUILD r8 remains blocked. On developer request, `restaurant_reviewer` can propose M2b.TEST-REVIEW r3 for the revised test.
- [M2b.TEST-REVIEW r3](#m2btest-review-r3) passed with no findings. The independent replay passed all 13 repository cases, including all four report scans. BUILD r8 remains blocked pending a full-suite retry. On developer request, `restaurant_builder` can propose M2b.BUILD r9.
- [M2b.BUILD r9](#m2bbuild-r9) passed all 361 local tests, including all 88 storage cases. The full run confirmed the recorder correction in `DATA-REPO-REPORTS`. On developer request, `restaurant_reviewer` can propose M2b.REVIEW r1 for independent review.
- [M2b.REVIEW r1](#m2breview-r1) passed with no findings. The independent run passed all 361 tests and matched every local DATA case once. M7b and M7d retain verification of live cross-year filtering. On developer request, `restaurant_planner` can propose M2c.PLAN r1 for the gateway and functions.
- [M2c.PLAN r1](#m2cplan-r1) passed. The gateway and functions plan added 209 case definitions.
- [M2c.PLAN-REVIEW r1](#m2cplan-review-r1) passed with no findings. All 209 local observations remain pending. On developer request, `restaurant_tests` can propose M2c.TEST r1.
- [M2c.TEST r1](#m2ctest-r1) passed its expected-failure check. The registration preflight returned 404 instead of 200. The suite matched 364 passes, 206 failures and zero skips. The developer will initiate M2c.TEST-REVIEW r1 separately.
- [M2c.TEST-REVIEW r1](#m2ctest-review-r1) stopped on `API-GW-FUNCTION-API-ROLE` before replay. The test can accept a policy that omits the Reports scan or ReportsHistory writes. On developer request, `restaurant_tests` can propose M2c.TEST r2. Independent review must pass before BUILD.
- [M2c.TEST r2](#m2ctest-r2) passed its expected-failure checks. Both omissions reproduced independently and all four controls passed after correction. The full suite matched 368 passes, 206 failures and zero skips. On developer request, `restaurant_reviewer` can propose M2c.TEST-REVIEW r2 before BUILD.
- [M2c.TEST-REVIEW r2](#m2ctest-review-r2) confirmed the report permission correction by inspection. The review stopped before replay because `API-GW-FUNCTION-API-ROLE` accepts a policy without scans on Dishes and Orders. On developer request, `restaurant_tests` can propose M2c.TEST r3. BUILD awaits independent review.

## Inputs and decisions
| ID | Affected slice | Baseline or exact question | Owner | Answer or private input reference | Status |
|---|---|---|---|---|---|
| BOOT-IN-01 | BOOT | Supplied build packet and artwork | Coordinator | See approved inventory and packet hash below | Received |
| BOOT-IN-02 | BOOT | Supplied repository AI files | Coordinator | None found | Recorded |
| BOOT-IN-03 | BOOT | Existing guide edits and ignore rules | Coordinator | Use working-copy guides and append missing rules | Approved |

## Session attempts
| Slice / step / revision | Agent / UTC time / developer approval | Status | Prerequisite evidence and inputs | Approved proposal | Actual changes |
|---|---|---|---|---|---|
| BOOT / BOOT / r1 | Main-session coordinator / 2026-12-04T14:24:19.0877300Z / APPROVE BOOT r1 | passed | Baseline below | BOOT r1 below | Added `AGENTS.md`, the three agent TOMLs and two skill files named below, and `docs/build-progress.md`. Appended 21 rules to `.gitignore`. Verification completed 2026-12-04T14:26:34.6451946Z. |
| BOOT / BOOT.DISCOVER / r1 | Main-session coordinator / 2026-12-04T14:41:49.4591404Z / APPROVE BOOT.DISCOVER r1 | failed | BOOT r1 and proposal baseline | BOOT.DISCOVER r1 above | Edited docs/build-progress.md only. Stopped at `codex --version`. Recorded 2026-12-04T14:42:38.5967581Z. |
| BOOT / BOOT.DISCOVER / r2 | Main-session coordinator / 2026-12-04T14:48:46.2743292Z / APPROVE BOOT.DISCOVER r2 | passed | BOOT r1 passed. Post-r1 baseline matched. | BOOT.DISCOVER r2 below | Edited docs/build-progress.md only. Completed 2026-12-04T14:49:16.2000072Z. |
| M1a / M1a.1 / r1 | restaurant_builder / 2026-12-04T15:07:49.1119257Z / APPROVE M1a.1 r1 | failed | BOOT.DISCOVER r2 passed. Opening baseline matched. | Approved M1a.1 r1 above the BOOT proposals | Edited `docs/build-progress.md` only. Zero generated files. The Node version check exited 1. Stopped by 2026-12-04T15:09:56.8244550Z. |
| M1a / M1a.1 / r2 | restaurant_builder / 2026-12-04T15:30:02.5019427Z / APPROVE M1a.1 r2 | passed | BOOT.DISCOVER r2 passed. Post-r1 baseline matched. | Approved M1a.1 r2 below | Edited `docs/build-progress.md` and generated `web/`. See the full path inventory under Check results. Closed 2026-12-04T15:36:03.1789447Z. |
| M1a / M1a.2 / r1 | restaurant_tests / 2026-12-04T16:34:06.0074667Z / APPROVE M1a.2 r1 | failed | M1a.1 r2 passed. Opening baseline matched. | Approved M1a.2 r1 below | Edited `web/src/app/app.spec.ts` and `docs/build-progress.md`. Added `web/src/app/core/api-client.spec.ts`. Stopped on the bundler's directory access error. Closed 2026-12-04T16:36:47.3430700Z. See Check results. |
| M1a / M1a.2 / r2 | restaurant_tests / 2026-12-04T17:25:31.9271784Z / APPROVE M1a.2 r2 | passed (expected red) | M1a.1 r2 passed. Both r1 specs and the lock matched the opening hashes. | Approved M1a.2 r2 below | Edited `docs/build-progress.md` only. Closed 2026-12-04T17:28:03.3423379Z. |
| M1a / M1a.3 / r1 | restaurant_builder / 2026-12-07T13:44:32.2675370Z / APPROVE M1a.3 r1 | passed | M1a.2 r2 passed (expected red). Opening HEAD, status, ten hashes and six absent additions matched. | Approved M1a.3 r1 below. | Five production files edited, six added, and the coordinator edited `docs/build-progress.md`. Full paths and results are in Check results. Closed 2026-12-07T13:49:11.0768270Z. |
| M1a / M1a.4 / r1 | restaurant_reviewer / 2026-12-07T14:25:02Z / APPROVE M1a.4 r1 | stopped | M1a.3 r1 passed. Opening baseline matched. | Approved M1a.4 r1 below. | Only the coordinator edited `docs/build-progress.md`. The source comparison found formatting outside the recorded hunks. The clean install and runtime checks remain pending. Closed 2026-12-07T14:27:21Z. |
| M1a / M1a.4 / r2 | restaurant_reviewer / 2026-12-07T14:38:48.9577100Z / APPROVE M1a.4 r2 | passed | M1a.3 r1 passed. M1a.4 r1 stopped before install. Opening baseline matched. | Approved M1a.4 r2 below. | The coordinator edited only `docs/build-progress.md`. The incremental source diff was empty. See Check results for generated outputs. Closed 2026-12-07T18:03:12Z. |
| M1b / M1b.1 / r1 | restaurant_builder / 2026-12-07T18:31:15.7540496Z / APPROVE M1b.1 r1 | passed | M1a.4 r2 passed. Opening baseline matched. | Approved M1b.1 r1 below. | Added 15 scaffold files and edited `docs/build-progress.md`. The generator and restore exited 0. See Check results for the actual paths and four lock hashes. Closed 2026-12-07T18:34:00.9415662Z. |
| M1b / M1b.2 / r1 | restaurant_tests / 2026-12-07T18:59:02.3909996Z / APPROVE M1b.2 r1 | passed (expected red) | M1b.1 r1 passed. The clean opening baseline matched. | Approved M1b.2 r1 below. | Added three handler tests, deleted the template and edited `docs/build-progress.md`. The test command exited 1 with the three expected compiler errors. Closed 2026-12-07T19:01:32.0346020Z. |
| M1b / M1b.3 / r1 | restaurant_builder / approval recorded 2026-12-07T19:14:04.5110514Z / APPROVE M1b.3 r1 | stopped before handoff | M1b.2 r1 passed with the expected compiler errors. The coordinator's opening manifest check was incomplete. | Approved M1b.3 r1 below. | Coordinator edited only `docs/build-progress.md`. See Check results for the inventory error. |
| M1b / M1b.3 / r2 | restaurant_builder / 2026-12-07T19:22:21.4076376Z / APPROVE M1b.3 r2 | passed | M1b.2 r1 produced the expected compiler errors. The revised opening inventory passed. | Approved M1b.3 r2 below. | Replaced three Lambda templates with three handlers and edited `docs/build-progress.md`. Three tests passed. Closed 2026-12-07T19:24:25.0589854Z. |
| M1b / M1b.4 / r1 | restaurant_reviewer / 2026-12-08T09:18:22.9617026Z / APPROVE M1b.4 r1 | passed | M1b.3 r2 passed. The coordinator verified the opening inventory and hashes. | Approved M1b.4 r1 below. | Coordinator edited only `docs/build-progress.md`. The service review produced an empty incremental source diff. All three gates passed. Closed 2026-12-08T09:21:20.2173077Z. |
| M1c / M1c.1 / r1 | restaurant_builder / 2026-12-08T09:46:12.3136482Z / APPROVE M1c.1 r1 | stopped | M1b.4 r1 passed. Opening baseline matched. | Approved M1c.1 r1 below. | Coordinator edited only `docs/build-progress.md`. The Terraform lookup exited 1. The builder created zero files. Stop inventory at 2026-12-08T09:47:54.4855765Z. |
| M1c / M1c.1 / r2 | restaurant_builder / 2026-12-08T10:03:52.0315231Z / APPROVE M1c.1 r2 | stopped | M1b.4 r1 passed. Git Bash lookup failed and the opening inventory matched. | Approved M1c.1 r2 below. | Installed Terraform 1.14.7 for the Windows user, added four foundation files and edited this log. The generated lock retained the initial constraint. Closed 2026-12-08T10:07:06.5044121Z. |
| M1c / M1c.1 / r3 | restaurant_builder / 2026-12-08T10:20:12.0398038Z / APPROVE M1c.1 r3 | passed | M1c.1 r2 stopped at the lock comparison. The opening inventory matched. | Approved M1c.1 r3 below. | Edited `foundation/.terraform.lock.hcl` and `docs/build-progress.md`. Closed 2026-12-08T10:21:55.8818141Z. |
| M1c / M1c.2 / r1 | restaurant_reviewer / 2026-12-08T12:02:53Z / APPROVE M1c.2 r1 | passed | M1c.1 r3 passed, opening inventory matched. | Approved M1c.2 r1 below. | Only the coordinator edited `docs/build-progress.md`. Source diff empty. Review closed 2026-12-08T12:05:14Z. |
| M1d / M1d.1 / r1 | restaurant_reviewer / 2026-12-08T12:24:52.5718963Z / APPROVE M1d.1 r1 | passed | M1c.2 r1 passed. Opening baseline matched. | Approved M1d.1 r1 below. | Coordinator edited `docs/build-progress.md` only. Source diff empty. Review closed 2026-12-08T12:26:27.1464675Z. |
| M1d / M1d.2 / r1 | restaurant_reviewer / 2026-12-08T12:37:11.0448958Z / APPROVE M1d.2 r1 | stopped | M1a.4 r2, M1b.4 r1, M1c.2 r1 and M1d.1 r1 passed. Opening inventory and hashes matched. | Approved M1d.2 r1 below. | Coordinator edited only `docs/build-progress.md`. Browser invocation exited 1. See Check results. Closing inventory completed at 2026-12-08T12:39:04.1622809Z. |
| M1d / M1d.2 / r2 | restaurant_reviewer / 2026-12-08T12:52:24.8703072Z / APPROVE M1d.2 r2 | stopped | M1d.1 r1 passed. M1d.2 r1 stopped in the browser gate. The opening inventory and hashes matched. | Approved M1d.2 r2 below. | The coordinator edited only `docs/build-progress.md`. The npm version comparison exited 1 before the clean install. Closing inventory matched at `2026-12-08T12:54:54.4570514Z`. |
| M1d / M1d.2 / r3 | restaurant_reviewer / 2026-12-08T17:41:20.7680236Z / APPROVE M1d.2 r3 | passed | M1d.1 r1 passed. R2 stopped before the clean install. The opening inventory and hashes matched. | Approved M1d.2 r3 below. | Only the coordinator edited `docs/build-progress.md`. All three gates passed. The closing inventory matched at `2026-12-08T17:46:13.1017900Z`. |
| SERVICE-BOOT / SERVICE-BOOT / r1 | Main-session coordinator / 2026-12-08T18:11:03.3587021Z / APPROVE SERVICE-BOOT r1 | installed | M1d.2 r3 passed. All six guides are present. The opening inventory and hashes matched. | Approved SERVICE-BOOT r1 below. | Added three definitions, appended the instructions to `AGENTS.md` and updated this progress log. Byte comparison passed at `2026-12-08T18:12:27.8098884Z`. |
| SERVICE-BOOT / SERVICE-BOOT.DISCOVER / r1 | Main-session coordinator / 2026-12-08T18:22:31.4561584Z / APPROVE SERVICE-BOOT.DISCOVER r1 | passed | M1d.2 r3 passed. SERVICE-BOOT r1 installed. Fresh-session opening baseline matched. | Approved SERVICE-BOOT.DISCOVER r1 below. | Edited only `docs/build-progress.md`. The client exposed all four project agents and four project skills. Closing inventory verified at `2026-12-08T18:23:30.1963182Z`. |
| M2a / M2a.PLAN / r1 | restaurant_planner / 2026-12-08T18:52:56.8531632Z / APPROVE M2a.PLAN r1 | stopped | M1d.2 r3 and SERVICE-BOOT.DISCOVER r1 passed. Opening baseline matched. | Approved M2a.PLAN r1 below. | Coordinator edited only `docs/build-progress.md`. A usage limit interrupted the planner. The stop inventory at 2026-12-09T09:33:48.1517010Z found zero planner additions. |
| M2a / M2a.PLAN / r2 | restaurant_planner / 2026-12-09T10:57:38.6288610Z / APPROVE M2a.PLAN r2 | passed | M1d.2 r3 and SERVICE-BOOT.DISCOVER r1 passed. The post-r1 baseline matched. | Approved M2a.PLAN r2 below. | Planner added `docs/plans/M2a.md` and `docs/acceptance-ledger.md`. Coordinator edited this log. See Check results for the 69 declarations, 109 cases and closing inventory. |
| M2a / M2a.PLAN-REVIEW / r1 | restaurant_reviewer / 2026-12-09T12:36:03.9952100Z / APPROVE M2a.PLAN-REVIEW r1 | stopped | M2a.PLAN r2 passed. Opening baseline matched. | Approved M2a.PLAN-REVIEW r1 below. | Coordinator edited only `docs/build-progress.md`. The comparison failed on a missing gateway field after extracting prose. Closing inventory matched at 2026-12-09T12:37:58Z. |
| M2a / M2a.PLAN-REVIEW / r2 | restaurant_reviewer / 2026-12-09T12:50:47.6559745Z / APPROVE M2a.PLAN-REVIEW r2 | correction required | M2a.PLAN r2 passed. Post-r1 opening inventory and hashes matched. | Approved M2a.PLAN-REVIEW r2 below. | Coordinator edited only `docs/build-progress.md`. All 69 declarations matched. Three ledger cases check only the filename extension. Reviewer closed at 2026-12-09T12:53:44.6076453Z. |
| M2a / M2a.PLAN / r3 | restaurant_planner / 2026-12-09T14:33:27.2372994Z / APPROVE M2a.PLAN r3 | passed | M2a.PLAN-REVIEW r2 identified three filename checks. Opening inventory and four hashes matched. | Approved M2a.PLAN r3 below. | Planner edited three rows in `docs/acceptance-ledger.md`. Coordinator edited `docs/build-progress.md`. All three definition checks and the ledger hash matched at close. |
| M2a / M2a.PLAN-REVIEW / r3 | restaurant_reviewer / 2026-12-09T14:45:01Z / APPROVE M2a.PLAN-REVIEW r3 | passed | M2a.PLAN r3 corrected three definitions. Opening inventory and four hashes matched. | Approved M2a.PLAN-REVIEW r3 below. | Coordinator edited only `docs/build-progress.md`. The reviewer confirmed all three filenames. Closing inventory matched. |
| M2a / M2a.TEST / r1 | restaurant_tests / 2026-12-09T15:34:26Z / APPROVE M2a.TEST r1 | passed (expected red) | M2a.PLAN-REVIEW r3 passed. Opening HEAD, status and seven input hashes matched. | Approved M2a.TEST r1 below. | Added three test files, edited the existing API handler test and updated this log. Of 182 tests, 3 passed and 179 failed as expected. Actual paths and case results appear below. |
| M2a / M2a.TEST-REVIEW / r1 | restaurant_reviewer / approval recorded 2026-12-09T16:18:24Z / APPROVE M2a.TEST-REVIEW r1 | correction required | M2a.PLAN-REVIEW r3 passed. M2a.TEST r1 produced its expected red result. Opening HEAD, status and eight hashes matched. | Approved M2a.TEST-REVIEW r1 below. | Coordinator edited only `docs/build-progress.md`. The reviewer found that two cases accept an undocumented registration response. Source review stopped before the .NET commands. Result recorded at 2026-12-09T16:20:14Z. |
| M2a / M2a.TEST / r2 | restaurant_tests / 2026-12-09T17:59:51Z / APPROVE M2a.TEST r2 | passed (expected red) | M2a.TEST-REVIEW r1 identified an extra Boolean branch. Opening HEAD, status and ten hashes matched. | Approved M2a.TEST r2 below. | Test author edited `ApiContractTests.cs`. Coordinator edited this log. Both regression rows passed. Full suite matched the expected counts. Results recorded at 2026-12-09T18:03:09Z. |
| M2a / M2a.TEST-REVIEW / r2 | restaurant_reviewer / approval recorded 2026-12-09T18:16:27Z / APPROVE M2a.TEST-REVIEW r2 | correction required | M2a.PLAN-REVIEW r3 passed. M2a.TEST r2 produced the expected pre-implementation results. | Approved M2a.TEST-REVIEW r2 below. | Coordinator edited only this log. The reviewer found a nested schema alternative accepted by two cases and stopped before the .NET commands. Closing inventory verified at 2026-12-09T18:18:07Z. |
| M2a / M2a.TEST / r3 | restaurant_tests / approval recorded 2026-12-09T18:30Z / APPROVE M2a.TEST r3 | passed (expected red) | M2a.TEST-REVIEW r2 identified a Boolean alternative inside the required registration message. The opening inventory and ten input hashes matched. | Approved M2a.TEST r3 below. | Test author edited `ApiContractTests.cs`. Coordinator edited this log. Both focused rows failed before the correction and passed afterward. Full-suite counts and failure categories matched. Results recorded at 2026-12-09T18:33Z. |
| M2a / M2a.TEST-REVIEW / r3 | restaurant_reviewer / approval recorded 2026-12-09T18:51Z / APPROVE M2a.TEST-REVIEW r3 | correction required | M2a.PLAN-REVIEW r3 passed. M2a.TEST r3 corrected the nested registration assertion. The opening inventory and hashes matched. | Approved M2a.TEST-REVIEW r3 below. | Coordinator edited only this log. The reviewer found that two cases accept conflicting property definitions in an `allOf` response schema. Closing inventory verified at 2026-12-09T18:52:43Z. |
| M2a / M2a.TEST / r4 | restaurant_tests / approval recorded 2026-12-09T19:11Z / APPROVE M2a.TEST r4 | interrupted (verification pending) | M2a.TEST-REVIEW r3 found a property overwrite. Opening HEAD, status and hashes matched. | Approved M2a.TEST r4 below. | The author edited `ApiContractTests.cs` and reported the expected pre-fix results. The coordinator edited this log and verified the files on resumption. |
| M2a / M2a.TEST / r5 | restaurant_tests / approval recorded 2026-12-10T08:29Z / APPROVE M2a.TEST r5 | passed (expected red) | r4 reproduced the defect and applied the matcher edit. The opening inventory and hashes matched. | Approved M2a.TEST r5 below. | The coordinator edited only this log. The author verified the build, five focused rows, literal probe and all 187 suite results. Closing inventory matched at 2026-12-10T08:31:16Z. |
| M2a / M2a.TEST-REVIEW / r4 | restaurant_reviewer / approval recorded 2026-12-10T08:52Z / APPROVE M2a.TEST-REVIEW r4 | correction required | M2a.PLAN-REVIEW r3 passed. M2a.TEST r5 verified the matcher correction. The opening inventory and hashes matched. | Approved M2a.TEST-REVIEW r4 below. | Coordinator edited only this log. Source inspection found an order-dependent nullability check in two registration assertions. The reviewer stopped before replay. Closing inventory matched at 2026-12-10T08:54:06Z. |
| M2a / M2a.TEST / r6 | restaurant_tests / approval recorded 2026-12-10T09:14Z / APPROVE M2a.TEST r6 | passed (expected red) | M2a.TEST-REVIEW r4 identified an order-dependent nullability check. Opening inventory and hashes matched. | Approved M2a.TEST r6 below. | Author edited `ApiContractTests.cs`. Coordinator edited this log. One of six rows reproduced the defect before the fix. All eight focused rows and the full-suite counts matched afterward. Author closed at 2026-12-10T09:17:30Z. |
| M2a / M2a.TEST-REVIEW / r5 | restaurant_reviewer / approval recorded 2026-12-10T09:49Z / APPROVE M2a.TEST-REVIEW r5 | correction required | M2a.PLAN-REVIEW r3 and M2a.TEST r6 passed. Opening inventory and hashes matched. | Approved M2a.TEST-REVIEW r5 below. | Only the coordinator edited this log. Two registration cases accept a union branch that contradicts its enclosing type. The reviewer stopped during source inspection. Closing inventory matched at 2026-12-10T09:51:02Z. |
| M2a / M2a.TEST / r7 | restaurant_tests / approval recorded 2026-12-10T10:03Z / APPROVE M2a.TEST r7 | passed (expected red) | M2a.TEST-REVIEW r5 identified a union branch that contradicts its enclosing type. The opening inventory and hashes matched. | Approved M2a.TEST r7 below. | Author edited `ApiContractTests.cs`. Coordinator edited this log. Four of eight new rows reproduced the defect. After the fix all 16 focused rows passed and suite totals matched. Author closed at 2026-12-10T10:06:00Z. |
| M2a / M2a.TEST-REVIEW / r6 | restaurant_reviewer / approval recorded 2026-12-10T10:13Z / APPROVE M2a.TEST-REVIEW r6 | correction required | M2a.PLAN-REVIEW r3 passed. M2a.TEST r7 produced the expected pre-implementation results. Opening inventory and hashes matched. | Approved M2a.TEST-REVIEW r6 below. | Coordinator edited only this log. The reviewer found that two registration cases accept conflicting property definitions through a union and stopped before replay. Closing inventory matched at 2026-12-10T10:14:25Z. |
| M2a / M2a.TEST / r8 | restaurant_tests / developer declined in chat | declined before execution | M2a.TEST-REVIEW r6 identified a registration union-property conflict. | Proposed four regression rows and an extension to the shared matcher. | No edits or test runs. |
| M2a / M2a.PLAN / r4 | restaurant_planner / approval recorded 2026-12-10T12:21:46Z / APPROVE M2a.PLAN r4 | passed | The developer requested a registration-specific amendment. Opening inventory and four hashes matched. | Approved M2a.PLAN r4 below. | Planner edited `docs/plans/M2a.md` and two rows in `docs/acceptance-ledger.md`. Coordinator edited this log. Closing checks matched at 2026-12-10T12:24:04Z. |
| M2a / M2a.PLAN-REVIEW / r4 | restaurant_reviewer / approval recorded 2026-12-10T12:55:36Z / APPROVE M2a.PLAN-REVIEW r4 | stopped before handoff | Four hashes matched. HEAD and the opening working-tree inventory differed from the proposed baseline. | Approved M2a.PLAN-REVIEW r4 below. | Coordinator edited only this log. Independent review remains pending. |
| M2a / M2a.PLAN-REVIEW / r4 (fresh handoff) | restaurant_reviewer / approval recorded 2026-12-10T13:16:22Z / APPROVE M2a.PLAN-REVIEW r4 | passed | M2a.PLAN r4 passed. Opening HEAD, inventory and four hashes matched the fresh proposal. | See the fresh handoff below. | Coordinator edited only this log. Both case definitions and the ledger comparison passed. See the fresh handoff in Check results. |
| M2a / M2a.TEST / r9 | restaurant_tests / approval recorded 2026-12-10T13:40Z / APPROVE M2a.TEST r9 | passed (expected red) | M2a.PLAN-REVIEW r4 passed on its fresh handoff. Opening HEAD, inventory, file hashes and author manifest matched. | Approved M2a.TEST r9 below. | Author edited `service/tests/Restaurant.Tests/ApiContractTests.cs`. Coordinator edited this log. All seven command exits and test counts matched. Author closed at 2026-12-10T13:43:37Z. |
| M2a / M2a.TEST-REVIEW / r7 | restaurant_reviewer / approval recorded 2026-12-10T13:57Z / APPROVE M2a.TEST-REVIEW r7 | correction required | M2a.PLAN-REVIEW r4 passed on the fresh handoff. M2a.TEST r9 produced the expected pre-implementation results. Opening inventory and hashes matched. | Approved M2a.TEST-REVIEW r7 below. | Coordinator edited only this log. The reviewer completed all approved checks, confirmed the registration correction and reported five groups of findings. All five command exits and test counts matched. Reviewer closed at 2026-12-10T14:01:07Z. |
| M2a / M2a.TEST / r10 | restaurant_tests / revision requested | superseded before execution | Five r7 findings. | Proposed a default known-route non-404 check and declaration corrections. | Proposal only. |
| M2a / M2a.TEST / r11 | restaurant_tests / revision requested | superseded before execution | Developer requested an exact local response, live dish 404 schema comparison and override controls. | Proposed a default 200 empty array. | Proposal only. |
| M2a / M2a.TEST / r12 | restaurant_tests / revision requested | superseded before execution | Developer requested observable handler identity and literal focused replay commands. | Proposed per-invocation handler-entry logging. | Proposal only. |
| M2a / M2a.TEST / r13 | restaurant_tests / approval recorded 2026-12-10T17:51Z / APPROVE M2a.TEST r13 | passed (expected red) | M2a.TEST-REVIEW r7 completed. Opening baseline matched. | Approved M2a.TEST r13 below. | Author edited the four approved test files. Coordinator edited this log. All eight command exits and test counts matched. Author closed at 2026-12-10T17:58:19Z. |
| M2a / M2a.TEST-REVIEW / r8 | restaurant_reviewer / approval recorded 2026-12-11T08:23Z / APPROVE M2a.TEST-REVIEW r8 | correction required | M2a.PLAN-REVIEW r4 passed. M2a.TEST r13 returned the expected pre-BUILD results. Opening Git inventory, file hashes and 31-file manifest matched. | Approved M2a.TEST-REVIEW r8 below. | Coordinator edited only this log. All six commands returned the expected exits. The reviewer found five gaps by source inspection and closed at 2026-12-11T08:28:12Z. |
| M2a / M2a.TEST / r14 | restaurant_tests / approval recorded 2026-12-11T10:00:46Z / APPROVE M2a.TEST r14 | passed (expected red) | M2a.TEST-REVIEW r8 identified five gaps. Opening Git inventory, file hashes and 30-file author manifest matched. | Approved M2a.TEST r14 below. | Author edited the four approved test files. Coordinator edited this log. All eight command exits and test counts matched. Author closed at 2026-12-11T10:07:09Z. |
| M2a / M2a.TEST-REVIEW / r9 | restaurant_reviewer / approval recorded 2026-12-11T10:16Z / APPROVE M2a.TEST-REVIEW r9 | correction required | M2a.PLAN-REVIEW r4 passed. M2a.TEST r14 returned the expected pre-BUILD results. Opening Git inventory, individual hashes and 31-file reviewer manifest matched. | Approved M2a.TEST-REVIEW r9 below. | Coordinator edited only this log. The six command exits and test counts matched. The reviewer found six test gaps and closed at 2026-12-11T10:20:09Z. |
| M2a / M2a.TEST / r15 | restaurant_tests / approval recorded 2026-12-11T13:37:57Z / APPROVE M2a.TEST r15 | blocked at locked restore | M2a.TEST-REVIEW r9 identified six test gaps. The clean opening inventory and 30-file author manifest matched. | Approved M2a.TEST r15 below. | The author edited ApiContractTests.cs and RouteDispatchTests.cs for the first replay. The coordinator edited this log. The developer could not access the author's shell-permission request and asked to record the blocked attempt. Zero tests ran. |
| M2a / M2a.TEST / r16 | restaurant_tests / approval recorded 2026-12-11T14:22:14Z / APPROVE M2a.TEST r16 | passed (expected pre-implementation failures) | The 20 r15 regression cases were present. The opening inventory and author manifest matched. | Approved M2a.TEST r16 below. | The author edited the three approved test files and the coordinator edited this log. All nine command exits and test counts matched. Author closed at 2026-12-11T14:26:25Z. |
| M2a / M2a.TEST-REVIEW / r10 | restaurant_reviewer / approval recorded 2026-12-11T14:43:00Z / APPROVE M2a.TEST-REVIEW r10 | correction required | M2a.PLAN-REVIEW r4 passed. M2a.TEST r16 completed. The opening inventory and reviewer manifest matched. | Approved M2a.TEST-REVIEW r10 below. | The coordinator edited only this log. The reviewer verified all six r9 corrections, reconciled all seven command outcomes and identified four incorrect test verdicts by source inspection. Reviewer closed at 2026-12-11T14:47:57Z. |
| M2a / M2a.TEST / r17 | restaurant_tests / approval recorded 2026-12-14T08:38Z / APPROVE M2a.TEST r17 | passed (expected pre-implementation failures) | M2a.TEST-REVIEW r10 identified four incorrect verdicts. The opening inventory and author manifest matched. | Approved M2a.TEST r17 below, including the final guest credential amendment. | The author edited the three approved test files and the coordinator edited this log. All nine command exits and counts matched. Author closed at 2026-12-14T08:42:21Z. |
| M2a / M2a.TEST-REVIEW / r11 | restaurant_reviewer / approval recorded 2026-12-14T09:24:59Z / APPROVE M2a.TEST-REVIEW r11 | passed | M2a.PLAN-REVIEW r4 passed. M2a.TEST r17 completed. The clean opening inventory and reviewer manifest matched. | Approved M2a.TEST-REVIEW r11 below. | The reviewer traced all 109 ledger IDs, verified all four corrections and reconciled all seven command outcomes. Reviewer closed at 2026-12-14T09:29:50Z. The coordinator edited only this log. |
| M2a / M2a.BUILD / r1 | restaurant_builder / approval recorded 2026-12-14T10:02:35Z / APPROVE M2a.BUILD r1 | interrupted by workspace usage limit | M2a.TEST-REVIEW r11 passed. The opening inventory, individual hashes and 32-file manifest matched. | Approved M2a.BUILD r1 below. | The builder edited Function.cs and added the registry, dispatcher, wire contracts and OpenAPI document. The coordinator edited this log and verified the inventory on resumption. Service check results are pending. |
| M2a / M2a.BUILD / r2 | restaurant_builder / approval recorded 2026-12-14T12:35:56Z / APPROVE M2a.BUILD r2 | passed | M2a.TEST-REVIEW r11 passed. The five r1 file hashes, 32 fixed inputs and opening inventory matched. | Approved M2a.BUILD r2 below. | The coordinator edited only this log. The builder verified the recovered implementation and closed at 2026-12-14T12:37:59Z. All three commands exited 0 and all 273 tests passed. |
| M2a / M2a.REVIEW / r1 | restaurant_reviewer / approval recorded 2026-12-14T13:02:57Z / APPROVE M2a.REVIEW r1 | passed | M2a.BUILD r2 passed. All opening paths and hashes matched. | Approved M2a.REVIEW r1 below. | The coordinator edited only this log. The reviewer closed at 2026-12-14T13:06:29Z with no findings. All three commands exited 0, all 273 tests passed and all 109 local ledger definitions matched. |
| M2b / M2b.PLAN / r1 | restaurant_planner / 2026-12-14T13:39:01Z / APPROVE M2b.PLAN r1 | passed | M2a.REVIEW r1 passed. Baseline matched. | Approved M2b.PLAN r1 below. | The planner added `docs/plans/M2b.md` and appended 88 cases to `docs/acceptance-ledger.md`. The coordinator edited `docs/build-progress.md`. Documentation checks passed by 2026-12-14T13:46:32Z. |
| M2b / M2b.PLAN-REVIEW / r1 | restaurant_reviewer / 2026-12-14T14:13:47Z / APPROVE M2b.PLAN-REVIEW r1 | correction required | M2b.PLAN r1 passed. Opening inventory and all 18 inputs matched. | Approved M2b.PLAN-REVIEW r1 below. | The reviewer found a missing source of order-line counts for GET /dishes. The coordinator edited only this log and verified the closing inventory at 2026-12-14T14:15:40Z. |
| M2b / M2b.PLAN / r2 | restaurant_planner / approval recorded 2026-12-14T14:24:24Z / APPROVE M2b.PLAN r2 | passed | M2b.PLAN-REVIEW r1 found missing cross-customer order-line access. Opening inventory and hashes matched. | Approved M2b.PLAN r2 below. | The planner edited `docs/plans/M2b.md` and two rows in `docs/acceptance-ledger.md`. The coordinator updated `docs/build-progress.md` and verified the planner changes by 2026-12-14T14:26:28Z. |
| M2b / M2b.PLAN-REVIEW / r2 | restaurant_reviewer / approval recorded 2026-12-14T14:46:44.1655151Z / APPROVE M2b.PLAN-REVIEW r2 | correction required | M2b.PLAN r2 passed. Opening inventory and hashes matched. | Approved M2b.PLAN-REVIEW r2 below. | The order-line recheck passed. The reviewer found a missing save operation for unread waiter notices. The coordinator edited only this log and verified the closing inventory at 2026-12-14T14:48:33.8949338Z. |
| M2b / M2b.PLAN / r3 | restaurant_planner / approval recorded 2026-12-14T14:59:21Z / APPROVE M2b.PLAN r3 | passed | M2b.PLAN-REVIEW r2 identified the missing waiter notice save. Opening inventory and hashes matched. | Approved M2b.PLAN r3 below. | The planner edited `docs/plans/M2b.md` and the DATA-REPO-NOTIFICATIONS row in `docs/acceptance-ledger.md`. The coordinator updated `docs/build-progress.md` and verified the planner changes by 2026-12-14T15:01:30.6084819Z. |
| M2b / M2b.PLAN-REVIEW / r3 | restaurant_reviewer / approval recorded 2026-12-14T15:10:20.5587578Z / APPROVE M2b.PLAN-REVIEW r3 | correction required | M2b.PLAN r3 passed. Opening inventory and hashes matched. | Approved M2b.PLAN-REVIEW r3 below. | The notification save recheck passed. The reviewer found missing support for feedback creation in the plan and ledger. The coordinator edited only this log and verified the closing inventory at 2026-12-14T15:12:46.7461891Z. |
| M2b / M2b.PLAN / r4 | restaurant_planner / approval recorded 2026-12-14T15:23:09Z / APPROVE M2b.PLAN r4 | passed | M2b.PLAN-REVIEW r3 identified the missing feedback creation operation. Opening inventory and hashes matched. | Approved M2b.PLAN r4 below. | The planner edited `docs/plans/M2b.md` and DATA-REPO-FEEDBACK in `docs/acceptance-ledger.md`. The coordinator updated `docs/build-progress.md` and verified the planner changes by 2026-12-14T15:25:49Z. |
| M2b / M2b.PLAN-REVIEW / r4 | restaurant_reviewer / approval verified 2026-12-14T15:39:50.6496408Z / APPROVE M2b.PLAN-REVIEW r4 | correction required | M2b.PLAN r4 passed. Opening baseline matched. | Approved M2b.PLAN-REVIEW r4 below. | The feedback recheck passed. The reviewer stopped on the missing weekly Reports scan and changed zero paths. The coordinator edited only `docs/build-progress.md`. |
| M2b / M2b.PLAN / r5 | restaurant_planner / approval verified 2026-12-14T15:50:58Z / APPROVE M2b.PLAN r5 | passed | M2b.PLAN-REVIEW r4 identified missing weekly scans across all locations. Opening inventory and hashes matched. | Approved M2b.PLAN r5 below. | The planner edited `docs/plans/M2b.md` and DATA-REPO-REPORTS in `docs/acceptance-ledger.md`. The coordinator verified the planner changes at 2026-12-14T15:54:17Z and recorded the results in `docs/build-progress.md`. |
| M2b / M2b.PLAN-REVIEW / r5 | restaurant_reviewer / approval verified 2026-12-14T16:01:47.0469759Z / APPROVE M2b.PLAN-REVIEW r5 | passed | M2b.PLAN r5 passed. Opening baseline matched. | Approved M2b.PLAN-REVIEW r5 below. | The reviewer confirmed DATA-REPO-REPORTS and completed the independent review with no findings or changed paths. The coordinator edited only `docs/build-progress.md`. |
| M2b / M2b.TEST / r1 | restaurant_tests / 2026-12-15T07:47:07.0388573Z / APPROVE M2b.TEST r1 | passed (expected failure) | M2b.PLAN-REVIEW r5 passed. Opening baseline matched. | Approved M2b.TEST r1 below. | The author added three storage test files. The coordinator verified their hashes at 2026-12-15T07:56:27.7798548Z and edited only `docs/build-progress.md`. See Check results for the 88 expected failures. |
| M2b / M2b.TEST-REVIEW / r1 | restaurant_reviewer / 2026-12-15T08:08:24.2149375Z / APPROVE M2b.TEST-REVIEW r1 | correction required | M2b.TEST r1 passed its expected-failure check. Opening baseline matched. | Approved M2b.TEST-REVIEW r1 below. | The reviewer found that two history tests allow fields from the other report type after decoding. The coordinator verified the closing inventory at 2026-12-15T08:10:43.2291524Z and edited only `docs/build-progress.md`. |
| M2b / M2b.TEST / r2 | restaurant_tests / 2026-12-15T08:41:12.2436867Z / APPROVE M2b.TEST r2 | passed (expected failure) | M2b.TEST-REVIEW r1 finding. Opening baseline matched. | Approved M2b.TEST r2 below. | The author edited `StorageMappingTests.cs` for both decoded history variants. The coordinator verified the diff and hashes at 2026-12-15T08:44:00.2598095Z and edited only `docs/build-progress.md`. All 88 failures matched r1 by ID. |
| M2b / M2b.TEST-REVIEW / r2 | restaurant_reviewer / 2026-12-15T08:50:27.6060091Z / APPROVE M2b.TEST-REVIEW r2 | passed | M2b.TEST r2 passed its expected-failure check. Opening baseline matched. | Approved M2b.TEST-REVIEW r2 below. | The reviewer completed inspection and replay with no findings or source changes. The coordinator verified the closing inventory at 2026-12-15T08:53:40.7158906Z and edited only `docs/build-progress.md`. |
| M2b / M2b.BUILD / r1 | restaurant_builder / 2026-12-15T09:10:59.7921758Z / APPROVE M2b.BUILD r1 | blocked | M2b.TEST-REVIEW r2 passed. The opening inventory and hashes matched. | Approved M2b.BUILD r1 below. | The API project and API lock changed. The coordinator edited only `docs/build-progress.md`. The first restore returned no exit code. The coordinator verified the partial diff at 2026-12-15T10:15:07.1521086Z. |
| M2b / M2b.BUILD / r2 | restaurant_builder / 2026-12-15T11:52:30.3431195Z / APPROVE M2b.BUILD r2 | blocked | M2b.TEST-REVIEW r2 passed. The partial r1 diff and opening hashes matched. | [Approved M2b.BUILD r2](#approved-m2bbuild-r2) | The coordinator edited only `docs/build-progress.md`. The API restore request returned no session ID or result. The closing inventory matched the handoff. See [M2b.BUILD r2](#m2bbuild-r2). |
| M2b / M2b.BUILD / r3 | restaurant_builder / 2026-12-15T12:06:59.3557163Z / APPROVE M2b.BUILD r3 | blocked | M2b.TEST-REVIEW r2 passed. The r2 closing inventory and proposed r3 baseline matched. | [Approved M2b.BUILD r3](#approved-m2bbuild-r3) | Only the coordinator edited `docs/build-progress.md`. The locked API restore request was interrupted without a result. The closing inventory matched the handoff. See [M2b.BUILD r3](#m2bbuild-r3). |
| M2b / M2b.BUILD / r4 | restaurant_builder / 2026-12-15T12:17:36.0512667Z / APPROVE M2b.BUILD r4 | blocked | M2b.TEST-REVIEW r2 passed. The r3 closing inventory and proposed r4 baseline matched. | [Approved M2b.BUILD r4](#approved-m2bbuild-r4) | The developer requested interruption. Only the coordinator edited `docs/build-progress.md`. The locked API restore remains pending. See [M2b.BUILD r4](#m2bbuild-r4). |
| M2b / M2b.BUILD / r5 | restaurant_builder / 2026-12-15T12:29:37.7774778Z / APPROVE M2b.BUILD r5 | blocked | M2b.TEST-REVIEW r2 passed. The r4 closing inventory and proposed r5 baseline matched. | [Approved M2b.BUILD r5](#approved-m2bbuild-r5) | Only the coordinator edited `docs/build-progress.md`. The locked API restore request reached the 180-second limit without a result. See [M2b.BUILD r5](#m2bbuild-r5). |
| M2b / M2b.BUILD / r6 | restaurant_builder / 2026-12-15T12:42:02.1985103Z / APPROVE M2b.BUILD r6 | blocked | M2b.TEST-REVIEW r2 passed. The r5 closing inventory, r6 baseline and 29 cached archives matched. | [Approved M2b.BUILD r6](#approved-m2bbuild-r6) | Only the coordinator edited `docs/build-progress.md`. Windows denied access to the process details needed to identify an earlier restore. See [M2b.BUILD r6](#m2bbuild-r6). |
| M2b / M2b.BUILD / r7 | restaurant_builder / 2026-12-15T12:50:09.7638105Z / APPROVE M2b.BUILD r7 | blocked | M2b.TEST-REVIEW r2 passed. The r6 closing inventory, r7 baseline and 29 cached archives matched. | [Approved M2b.BUILD r7](#approved-m2bbuild-r7) | Only the coordinator edited `docs/build-progress.md`. The locked API restore passed. The SDK reported an unexpected certificate installation. See [M2b.BUILD r7](#m2bbuild-r7). |
| M2b / M2b.BUILD / r8 | restaurant_builder / 2026-12-15T13:02:04.0435573Z / APPROVE M2b.BUILD r8 | blocked | M2b.TEST-REVIEW r2 passed. The r7 API restore exited 0. The approved inputs, archives and r7 logs matched. | [Approved M2b.BUILD r8](#approved-m2bbuild-r8) | The builder refreshed the test lock and added the four storage files. The coordinator edited the progress log and ledger. [M2b.BUILD r8](#m2bbuild-r8) stopped at DATA-REPO-REPORTS with 360 passes and one failure. |
| M2b / M2b.TEST / r3 | restaurant_tests / 2026-12-15T13:27:09.6693202Z / APPROVE M2b.TEST r3 | passed (investigation only) | M2b.TEST-REVIEW r2 passed. M2b.BUILD r8 stopped at DATA-REPO-REPORTS. The opening baseline matched. | [Approved M2b.TEST r3](#approved-m2btest-r3) | The coordinator edited only `docs/build-progress.md`. The author changed no files. [M2b.TEST r3](#m2btest-r3) identified the missing comparison evidence. BUILD remains blocked. |
| M2b / M2b.TEST / r4 | restaurant_tests / 2026-12-15T13:36:03.4576679Z / APPROVE M2b.TEST r4 | passed (diagnostic only) | TEST r3 identified missing values. BUILD r8 blocked. | [Approved M2b.TEST r4](#approved-m2btest-r4) | The coordinator edited only `docs/build-progress.md`. The author changed no files. [M2b.TEST r4](#m2btest-r4) reproduced both endpoint exclusions. |
| M2b / M2b.TEST / r5 | restaurant_tests / 2026-12-15T14:42:22.8002136Z / APPROVE M2b.TEST r5 | passed (filtered run) | TEST r4 reproduced the recorder failure. BUILD r8 blocked. | [Approved M2b.TEST r5](#approved-m2btest-r5) | The author edited `StorageRepositoryTests.cs`. The coordinator edited `docs/build-progress.md`. [M2b.TEST r5](#m2btest-r5) passed all 13 repository cases, including all four report scans. |
| M2b / M2b.TEST-REVIEW / r3 | restaurant_reviewer / 2026-12-15T14:55:21.2680577Z / APPROVE M2b.TEST-REVIEW r3 | passed | TEST r5 passed the filtered run. BUILD r8 remains blocked. The opening baseline matched. | [Approved M2b.TEST-REVIEW r3](#approved-m2btest-review-r3) | The reviewer changed no authored files and found no issues. The coordinator edited only `docs/build-progress.md`. [M2b.TEST-REVIEW r3](#m2btest-review-r3) passed all 13 repository cases. |
| M2b / M2b.BUILD / r9 | restaurant_builder / 2026-12-15T15:06:44.1944428Z / APPROVE M2b.BUILD r9 | passed | TEST-REVIEW r3 passed. The opening baseline matched. | [Approved M2b.BUILD r9](#approved-m2bbuild-r9) | The builder changed no authored files. The coordinator edited `docs/build-progress.md` and `docs/acceptance-ledger.md`. [M2b.BUILD r9](#m2bbuild-r9) passed 361 tests with zero failures or skips. |
| M2b / M2b.REVIEW / r1 | restaurant_reviewer / 2026-12-15T15:24:37.0296866Z / APPROVE M2b.REVIEW r1 | passed | BUILD r9 passed. The opening baseline matched. | [Approved M2b.REVIEW r1](#approved-m2breview-r1) | The reviewer changed no authored files and found no issues. The coordinator edited only `docs/build-progress.md`. [M2b.REVIEW r1](#m2breview-r1) passed 361 tests, including all 88 storage cases. |
| M2c / PLAN / r1 | restaurant_planner / 2026-12-15T16:12:19.5446665Z / APPROVE M2c.PLAN r1 | passed | M2a and M2b reviews passed | [Proposal](#approved-m2cplan-r1) | Added `docs/plans/M2c.md`, appended 209 cases to `docs/acceptance-ledger.md` and updated `docs/build-progress.md`. [Verification](#m2cplan-r1) confirmed 406 unique IDs. |
| M2c / PLAN-REVIEW / r1 | restaurant_reviewer / 2026-12-15T16:39:25.8731105Z / APPROVE M2c.PLAN-REVIEW r1 | passed | M2c.PLAN r1 passed | [Proposal](#approved-m2cplan-review-r1) | The reviewer changed no files. The coordinator edited only `docs/build-progress.md`. [Verification](#m2cplan-review-r1) confirmed 209 new definitions with no findings. |
| M2c / TEST / r1 | restaurant_tests / 2026-12-15T17:52:39.8477967Z / APPROVE M2c.TEST r1 | passed | M2c.PLAN-REVIEW r1 passed | [Proposal](#approved-m2ctest-r1) | Added five test files and updated `docs/build-progress.md`. [Verification](#m2ctest-r1) confirmed all 209 new outcomes and 361 earlier passes. |
| M2c / TEST-REVIEW / r1 | restaurant_reviewer / 2026-12-15T18:14:15.2995795Z / APPROVE M2c.TEST-REVIEW r1 | correction required | M2c.TEST r1 passed its expected-failure check. The baseline matched. | [Proposal and baseline](#approved-m2ctest-review-r1) | The [review](#m2ctest-review-r1) stopped on missing API role assertions. The reviewer changed no files. The coordinator edited only `docs/build-progress.md`. |
| M2c / TEST / r2 | restaurant_tests / 2026-12-16T08:03:51.3073262Z / APPROVE M2c.TEST r2 | passed (expected failures) | M2c.TEST-REVIEW r1 found two missing report permission checks. The baseline matched. | [Proposal and baseline](#approved-m2ctest-r2) | The author edited `LambdaManifestTests.cs`. The coordinator edited `docs/build-progress.md`. [Results](#m2ctest-r2) include four passing controls and all r1 outcomes by ID. |
| M2c / TEST-REVIEW / r2 | restaurant_reviewer / 2026-12-16T08:22:39.6095740Z / APPROVE M2c.TEST-REVIEW r2 | blocked | M2c.TEST r2 passed its expected-failure checks. The baseline matched. | [Proposal and baseline](#approved-m2ctest-review-r2) | The [review](#m2ctest-review-r2) stopped on missing Dishes and Orders scan assertions. The reviewer changed no files. The coordinator edited only `docs/build-progress.md`. |

### Approved M2c.TEST-REVIEW r2

The developer approved `APPROVE M2c.TEST-REVIEW r2` for `restaurant_reviewer` only. [M2c.TEST r2](#m2ctest-r2) passed its expected-failure checks after the [r1 review finding](#m2ctest-review-r1). Independently inspect the correction and the remaining tests. Replay the local checks once only if inspection passes.

At `2026-12-16T08:22:39.6095740Z` the coordinator confirmed HEAD `665e4f14c88990a9c4bf924b001f1339f0cdc87c`, no staged changes, one unstaged edit to this log and five untracked [M2c test files](#approved-m2ctest-review-r1). All nine product paths in the [M2c.TEST inventory](#approved-m2ctest-r1) were absent.

| Opening input | SHA-256 |
|---|---|
| 52 fixed files | `588971249CACBF2C38CE7A07F0B90077A639D8ED68785F1D7BED8FE044F41E9C` |
| `service/tests/Restaurant.Tests/LambdaManifestTests.cs` | `49D7E07C39DFAFE55CDF5C74E3C139599BC75D3712D61E268B15AE8C914647F7` |
| Progress before approval | `1CF5A70803AB34FDB002CBDD2D79A248F1CE0F081277A790457740D0B979E8D0` |

Start with `API-GW-FUNCTION-API-ROLE`. Trace the four fresh `ApiReportPermissions` fixtures through the API branch of `CheckGrants` against the [report procedure](build-plan/platform.md#on-demand-reports-and-downloads) and repository contracts. Require `dynamodb:Scan` on Reports and either `dynamodb:PutItem` or `dynamodb:UpdateItem` on ReportsHistory. Both alternatives must pass. Omitting either requirement independently must produce the [exact r2 diagnostic](#approved-m2ctest-r2) despite other grants. Check preservation of the worker and sender assertions.

Complete the [r1 inspection scope](#approved-m2ctest-review-r1) against the [plan](plans/M2c.md), packet and [ledger](acceptance-ledger.md#m2c--gateway-and-functions). Check one discoverable test per permanent ID and inspect assertions beyond the first failure. Cover 127 gateway contract, 58 CORS, 10 renderer, 13 Lambda and one Swagger UI case. Use synthetic account `000000000000`, region `us-west-2`, alias `dev`, fresh requests, recording collaborators and `2030-01-07T10:00:00Z` where needed. No real credentials or business effects.

Repeat the [PowerShell inventory](#approved-m2ctest-r1) with the [r1 reviewer's 52-input extension](#approved-m2ctest-review-r1) at baseline, handoff and close. Check absence only for `$absent`. Remove only this approval insertion in memory to verify the opening progress hash. Relay the exact approval and replacement hash and retain that hash through reviewer close. Use `Get-Content -Encoding UTF8 -LiteralPath` and `Select-String -LiteralPath` on declared inputs and progress. Run from the repository root with the linked `$g` and `$tests` definitions.

```powershell
git @g diff --check
git @g diff -- docs/build-progress.md
Select-String -LiteralPath $tests -Pattern '[ \t]+$'
Get-FileHash -LiteralPath $tests -Algorithm SHA256
```

Only after inspection passes, run the following in order once.

```powershell
dotnet restore service/Restaurant.slnx --locked-mode
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "FullyQualifiedName~LambdaManifestTests.ApiReportPermissions" --logger "console;verbosity=detailed"
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "CaseId=API-GW-PREFLIGHT-REGISTER"
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --logger "console;verbosity=detailed"
```

Expect restore, build and the four controls to exit 0 with zero build warnings or errors. Expect the isolated registration preflight to exit 1 with 404 instead of 200. Expect the full suite to exit 1 with 574 total, 368 passed, 206 failed and zero skipped. Reconcile all 209 IDs and first failures with the [author's results](#m2ctest-r1). Expect 361 earlier passes, three proxy error passes and four controls. Expect 137 missing-renderer failures, 51 preflight 404s, four missing origin headers, seven missing configurations, three missing role manifests, three missing Linux targets and one missing Swagger directory.

The expected source diff is empty. The reviewer returns findings in chat. Only the coordinator edits `docs/build-progress.md` twice with `apply_patch` for approval and then for the attempt, current handoff, results and open work. Preserve earlier attempts and record actual paths, UTC times, hashes, commands, exits, warnings, results by ID, findings and pending evidence. Allow pinned NuGet downloads, metadata, caches, four projects' ignored `obj/` and `bin/` outputs and temporary runner artifacts. Verify source and locks remain unchanged. No renderer execution, gateway generation, AWS calls, commit, push or deployment.

Stop on a finding, changed input, extra path, changed command or scope, interruption or unexpected result. Fixes and retries require separate proposals. Keep unavailable checks, the absent real role policy, unreached assertions, live AWS and browser evidence and M7b and M7d cross-year checks pending.

### Approved M2c.TEST r2

The developer approved `APPROVE M2c.TEST r2` for `restaurant_tests` only. [M2c.TEST r1](#m2ctest-r1) passed its expected-failure check. [M2c.TEST-REVIEW r1](#m2ctest-review-r1) found that `API-GW-FUNCTION-API-ROLE` could accept a policy missing either the Reports scan or the ReportsHistory save. Correct only this finding.

At `2026-12-16T08:03:51.3073262Z` the coordinator confirmed HEAD `665e4f14c88990a9c4bf924b001f1339f0cdc87c`, no staged changes, one unstaged edit to this log and the five untracked [M2c test files](#m2ctest-r1). All nine M2c product paths were absent.

| Opening input | SHA-256 |
|---|---|
| 49 fixed inputs | `60E4475F56D7645439EF241E060A8D7C90D2AE1586B3DA1F44A1FBE3CBA563DD` |
| `service/tests/Restaurant.Tests/LambdaManifestTests.cs` | `FFF68531991559FBE0E8B649A37EDF79B7186FF83C818DC9BC3A904B83FC4405` |
| `docs/build-progress.md` | `A394427C1CB7AB1BD8139A93229EF7EAEC7DAA6A35DABF20DD9B3310802621F4` |

Repeat the [M2c.TEST r1 inventory](#approved-m2ctest-r1) at baseline, handoff and close. Define `$tests` before `$rows`, extend the original 43 inputs before hashing, hash the target separately and check only `$absent` for absence.

```powershell
$inputs += @('global.json','docs/build-plan/experience.md') + $tests[0,1,2,4]
(Get-FileHash -LiteralPath $tests[3] -Algorithm SHA256).Hash
```

Use `apply_patch` for both paths. Only the coordinator edits `docs/build-progress.md`. Verify that only this approval insertion changed before relaying the exact approval and replacement progress hash. At close, preserve earlier attempts and update the attempt, current handoff, results and open work with actual paths, hashes, UTC times, command exits, warnings, controls before and after, results by ID, discrepancies and pending work.

The author edits only `service/tests/Restaurant.Tests/LambdaManifestTests.cs`. First add four supplementary `ApiReportPermissions` theory rows that exercise the existing API branch of `CheckGrants`. Each uses a fresh synthetic `ApiGrantFixture` satisfying the earlier checks, including GetItem on Reports, history reads, Query on the ReportsHistory UserIdIndex and unrelated writes. Vary only the two report permissions. Use the existing synthetic account and region aliases. No clock, credentials, HTTP requests or business writes are needed.

| Scan Reports | Save ReportsHistory | Expected after correction |
|---|---|---|
| Yes | PutItem | Accept |
| Yes | UpdateItem | Accept |
| No | PutItem | Reject with `Missing dynamodb:Scan on Reports.` |
| Yes | Neither | Reject with `Missing dynamodb:PutItem or dynamodb:UpdateItem on ReportsHistory.` |

Run these commands from the repository root before changing the checker.

```powershell
dotnet restore service/Restaurant.slnx --locked-mode
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "FullyQualifiedName~LambdaManifestTests.ApiReportPermissions" --logger "console;verbosity=detailed"
```

Require exit 1 with both valid policies accepted and both omission rows failing because the checker threw no exception. Only then add assertions in the API branch after the Dishes batch read. Require `dynamodb:Scan` on the Reports table ARN and either `dynamodb:PutItem` or `dynamodb:UpdateItem` on the ReportsHistory table ARN. Check the exact diagnostics above. Preserve the existing checks, worker and sender branches and all 209 permanent case IDs. Run the following in order.

```powershell
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "FullyQualifiedName~LambdaManifestTests.ApiReportPermissions" --logger "console;verbosity=detailed"
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "CaseId=API-GW-PREFLIGHT-REGISTER"
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --logger "console;verbosity=detailed"
git @g diff --check
git @g diff -- docs/build-progress.md
Select-String -LiteralPath $tests -Pattern '[ \t]+$'
Get-FileHash -LiteralPath $tests -Algorithm SHA256
```

Expect restore and both builds to exit 0 with zero build warnings or errors. Require all four focused rows to pass after correction. The isolated registration preflight should exit 1 with 404 instead of 200. Expect the full run to exit 1 with 574 tests, 368 passed, 206 failed and zero skipped. Reconcile all r1 outcomes by ID. The API role case still lacks its deployment manifest. The four controls exercise the checker only.

Locked restore may download pinned NuGet packages and metadata. Allow NuGet caches, ignored `obj/` and `bin/` outputs for four projects and temporary runner artifacts. No authored additions or deletions, production, project, lockfile, plan or ledger changes, renderer execution, cloud actions, commit, push or deployment. Stop on changed inputs, extra paths, altered commands or scope, interruption or unexpected results. Keep unavailable setup, live evidence and M7b and M7d cross-year checks pending. A successful correction requires a separate M2c.TEST-REVIEW r2 proposal from `restaurant_reviewer`.

### Approved M2c.TEST-REVIEW r1

The developer approved `APPROVE M2c.TEST-REVIEW r1` for `restaurant_reviewer` only. [M2c.TEST r1](#m2ctest-r1) passed its expected-failure check. Independently inspect the 209 [gateway and function cases](acceptance-ledger.md#m2c--gateway-and-functions) against the [M2c plan](plans/M2c.md) and packet. Replay the local checks once only if inspection passes.

**Baseline.** At `2026-12-15T18:14:15.2995795Z` the coordinator confirmed HEAD `665e4f14c88990a9c4bf924b001f1339f0cdc87c`, no staged changes, one unstaged edit to `docs/build-progress.md` and the five untracked tests below under `service/tests/Restaurant.Tests/`. All nine product paths in the [M2c.TEST inventory](#approved-m2ctest-r1) were absent.

| Input | SHA-256 |
|---|---|
| 52 fixed files | `66E444F646A4C6837C0944B93B5F0DEE8C5FBE5500C605C983CCF952DFBBEE01` |
| Progress before approval entry | `1898399A5147623EC5A49A9DA0531D8347350EE6C439F62B67D8D713A26636BD` |

Repeat the linked PowerShell inventory at baseline, handoff and close. Define `$tests` before hashing and extend the 43 ordered inputs with the following expression. Retain the same UTF-8 rows with uppercase SHA-256, two spaces, path and LF. The five individual hashes must match the [author's results](#m2ctest-r1). Verify that only this approval entry changed at handoff and retain the replacement progress hash through reviewer close.

```powershell
$inputs += @('.codex/agents/restaurant-reviewer.toml','.agents/skills/restaurant-platform-proof/SKILL.md','global.json','docs/build-plan/experience.md') + $tests
```

**Inspection.** Map each permanent `API-GW-*` ID to one discoverable test. Examine assertions beyond the first failure for incorrect outputs and missing effects that would escape detection.

| Test file | Cases | Checks |
|---|---:|---|
| GatewayContractTests.cs | 127 | Compare the eight HTTP tables, registry and both OpenAPI contracts. Check 69 routes, two location mappings, casing, schemas, statuses, duplicates, 41 Cognito and 28 NONE operations, 51 OPTIONS, 120 proxy integrations, stage, alias, policy, authorizer, media and gateway errors. |
| GatewayCorsTests.cs | 58 | Check 51 anonymous preflights before dispatch, zero handler calls, CORS including PATCH, success, three errors and three downloads with exact bytes, encoding and exposed filenames. |
| GatewayRendererTests.cs | 10 | Verify isolated fixtures, IPv4 and IPv6 normalization, prefix lengths and unchanged absent and sentinel outputs on rejection. Exclude tool failures as rejection evidence. |
| LambdaManifestTests.cs | 13 | Check three entry points, Linux targets and locks, 27/2/5 bindings, 13 tables, 14 indexes, scoped IAM, ownership and the sole worker mapping with partial failures. |
| SwaggerUiTests.cs | 1 | Check both pages, pinned 4.5.0 assets, version evidence, relative definition URL, presets and layout. |

Use synthetic account `000000000000` in `us-west-2`, fresh requests, recording collaborators and `2030-01-07T10:00:00Z` where needed. Keep unobserved assertions, live AWS and browser evidence and M7b and M7d cross-year checks pending.

**Commands.** Use `Get-Content -Encoding UTF8 -LiteralPath` and `Select-String -LiteralPath` on the declared inputs and progress. Run from the repository root with the linked Git settings.

```powershell
git @g diff --check
git @g diff -- docs/build-progress.md
Select-String -LiteralPath $tests -Pattern '[ \t]+$'
Get-FileHash -LiteralPath $tests -Algorithm SHA256
```

If inspection passes, run the following commands once in order.

```powershell
dotnet restore service/Restaurant.slnx --locked-mode
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "CaseId=API-GW-PREFLIGHT-REGISTER"
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --logger "console;verbosity=detailed"
```

Expect restore and build exit 0 with zero build warnings or errors. Require exactly one registration preflight failure, exit 1, HTTP 404 instead of 200. Then expect exit 1 with 570 tests, 364 passed, 206 failed and zero skipped. Reconcile all 361 earlier passes and three error-response passes by ID. Expect 137 failures for the missing renderer, 51 preflights, four missing origin headers, 13 function or mapping cases and one missing Swagger site.

Locked restore may download pinned NuGet packages and metadata. Allow NuGet caches, four projects' ignored `obj/` and `bin/` files and temporary runner artifacts. No renderer execution, gateway generation, AWS calls, deployment, commit or push.

The expected source diff is empty. The reviewer returns evidence in chat and makes no edits. Only the coordinator edits `docs/build-progress.md` with `apply_patch` for approval and then for the attempt, current handoff, results and open work. Preserve earlier attempts and record actual paths, hashes, commands, exits, totals, findings by case ID and pending evidence. Stop on a finding, changed input, extra path, changed scope or command, interruption or unexpected result. Fixes and retries require separate proposals.


### Approved M2c.TEST r1

The developer approved `APPROVE M2c.TEST r1` for `restaurant_tests` only. [M2c.PLAN-REVIEW r1](#m2cplan-review-r1) passed without findings. The [M2c plan](plans/M2c.md) and [209 pending local cases](acceptance-ledger.md#m2c--gateway-and-functions) follow the M2a and M2b reviews. M2b finished with 361 passing tests. The developer will initiate the independent review.

At `2026-12-15T17:52:39.8477967Z` the coordinator confirmed HEAD `665e4f14c88990a9c4bf924b001f1339f0cdc87c` with no staged, unstaged or untracked paths. All five test paths, the renderer and its output, the Swagger UI directory and six Lambda metadata paths were absent.

| Opening input | SHA-256 |
|---|---|
| `docs/plans/M2c.md` | `3EBEDD2213FE6429C17C439FBB969F74BA06D1688971C10240DB73716F44146C` |
| `docs/acceptance-ledger.md` | `0870351C9FF594D1D78FFE36E8CD5467FE887EF29670400F60349BAC93D60E22` |
| `docs/build-progress.md` | `5E5BCB4DF7E8A8F6B45E21056A412DD43AEAB1DF85B13426DE28E193D3F3BF54` |
| 43 fixed inputs excluding progress | `CEB88ED32CAF56B9DECC0BAAEDB861655937CFB45757D3393BBBF1400B3B59D0` |

Add five files under `service/tests/Restaurant.Tests/` with `apply_patch`. Include fixtures and helpers in those files. Each permanent `API-GW-*` ID must have one discoverable xUnit case.

| File | Cases | Approved observations |
|---|---:|---|
| GatewayContractTests.cs | 127 | Compare 69 ROUTE declarations from eight independent HTTP tables against the registry, public OpenAPI and rendered gateway. Check body types, parameters, casing, success and failure schemas, status codes, media, guest credentials, numeric states and only the two approved location mappings. Reject duplicates, omissions and extras. Verify 51 OPTIONS declarations and SET, STAGE, AUTHORIZER, POLICY, BINARY, 4XX and 5XX. Require 41 Cognito, 28 NONE, 120 aws_proxy POST integrations to `api-handler:dev`, stage `develop`, exact pool, tester policy and gateway error CORS. M8c checks effective invoke permission. |
| GatewayCorsTests.cs | 58 | Invoke FunctionHandler on 51 concrete unauthenticated preflights. Require 200 before dispatch, zero handler calls, origin *, allowed headers and every applicable method including PATCH. Cover anonymous catalog success, missing route, domain 404, generic 500 and C's CSV, PDF and Excel downloads. Inject success and download responses without prefilled CORS. Require the Lambda boundary to preserve bodies, MIME, encoding, bytes and exposed attachment names for December 1–7, 2030. |
| GatewayRendererTests.cs | 10 | Check IPv4, IPv6 normalization and prefix-sensitive comparison. Reject empty arrays, malformed JSON, scalars, invalid networks, mixed input and both /0 families. Test each rejected input with an absent output and a sentinel in separate fixtures. Require both to remain unchanged. |
| LambdaManifestTests.cs | 13 | Check CONFIG, ENV, ROLE and LINUX for each function. Verify entry points, runtime, logs, aliases, exact 27/2/5 environment maps, 13 tables, 14 table-qualified indexes, scoped policies, pinned packages and Linux locks. Check the sole worker queue mapping with batch 10, window 0 and ReportBatchItemFailures. |
| SwaggerUiTests.cs | 1 | Check both pages, CSS, bundle, standalone preset, version evidence for swagger-ui-dist@4.5.0, relative ./openapi.json, container, presets and layout. Reject embedded deployment URLs. Leave unavailable asset provenance pending. |

Use fresh requests, fake Lambda contexts and recording handlers. Fix time at `2030-01-07T10:00:00Z` where needed. Separate C's synthetic claims from guest credentials. Use the plan's synthetic aliases, `us-west-2`, `000000000000`, `us-west-2_example`, `192.0.2.10/32` and `dev`. No real credentials, AWS calls, business storage writes, messages or email.

Check for the renderer before invoking `python3.11 scripts/render-gateway.py` in a fresh temporary copy with unchanged input, AWS_REGION, TF_VAR_account_id, POOL_ID and case-specific TEST_CIDRS. Expect no renderer execution or gateway output in r1. Unavailable tools and setup errors cannot satisfy rejection tests. Standalone rendering and jq checks remain for BUILD.

Run the inventory at baseline, handoff and close. Only the coordinator edits this progress file with `apply_patch`. Verify the approval entry and relay the exact approval and replacement progress hash. At close update the attempt, current handoff and open work. Record actual paths, hashes, UTC times, exits, warnings, counts, evidence by ID, discrepancies and pending observations. Preserve earlier attempts and M7b and M7d cross-year checks.

```powershell
$g = @('--no-optional-locks','-c','safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty')
git @g rev-parse HEAD
git @g status --porcelain=v1 --untracked-files=all

$inputs = @('AGENTS.md','.agents/skills/propose-diff/SKILL.md',
  '.agents/skills/restaurant-contract/SKILL.md','.codex/agents/restaurant-tests.toml',
  '.gitignore','docs/build-plan/README.md','docs/build-plan/api-contract.md',
  'docs/build-plan/platform.md','docs/build-plan/acceptance.md',
  'docs/plans/M2a.md','docs/plans/M2b.md','docs/plans/M2c.md',
  'docs/acceptance-ledger.md') + @(git @g ls-files -- service)
$rows = foreach ($p in $inputs) {
  "$((Get-FileHash -LiteralPath $p -Algorithm SHA256).Hash)  $p"
}
$rows
$rows.Count
$bytes = [Text.Encoding]::UTF8.GetBytes(($rows -join "`n") + "`n")
(Get-FileHash -InputStream ([IO.MemoryStream]::new($bytes)) -Algorithm SHA256).Hash
(Get-FileHash -LiteralPath docs/build-progress.md -Algorithm SHA256).Hash

$tests = 'GatewayContract','GatewayCors','GatewayRenderer','LambdaManifest','SwaggerUi' |
  ForEach-Object { "service/tests/Restaurant.Tests/${_}Tests.cs" }

$absent = @('service/scripts/render-gateway.py',
  'service/restaurant_oas_v3.json','service/swagger-ui')
foreach ($name in 'api-handler','reports-handler','report-sender') {
  $absent += "service/dnapp/lambdas/$name/lambda_config.json",
    "service/dnapp/lambdas/$name/deployment_resources.json"
}
foreach ($p in $absent + $tests) { "$p $(Test-Path -LiteralPath $p)" }
[DateTime]::UtcNow.ToString('o')
```

After authoring, run these checks in order from the repository root.

```powershell
dotnet restore service/Restaurant.slnx --locked-mode
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "CaseId=API-GW-PREFLIGHT-REGISTER"
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --logger "console;verbosity=detailed"
git @g diff --check
git @g diff -- docs/build-progress.md
Select-String -LiteralPath $tests -Pattern '[ \t]+$'
Get-FileHash -LiteralPath $tests -Algorithm SHA256
```

Expect restore and build to exit 0 with zero build warnings or errors. Require the isolated probe to discover exactly one case and exit 1 because `OPTIONS /register` returns 404 instead of 200. Only then run the full suite. Expect exit 1 with 570 total, 364 passed, 206 failed and zero skipped. The 361 existing tests and three dispatcher-generated errors should pass. Expect 137 failures for the missing renderer, 51 preflights, four injected responses missing CORS, 13 function or mapping cases and one missing Swagger site. Record each ID once and its first unmet assertion. Leave unobserved checks pending.

Locked restore may download pinned NuGet packages and metadata. Expected outputs include NuGet caches, ignored obj/ and bin/ files for four projects, assets, generated MSBuild files, DLLs, PDBs and temporary test-runner artifacts. No source generators, deletions, production, project, lockfile, plan or ledger changes. No commit, push or deployment. Stop on changed inputs, extra paths, altered commands or scope, interruption or unexpected results. Corrections, retries and review require separate approval.

### Approved M2c.PLAN-REVIEW r1

The developer approved `APPROVE M2c.PLAN-REVIEW r1` for `restaurant_reviewer` to review the [M2c plan](plans/M2c.md) and [209 ledger definitions](acceptance-ledger.md#m2c--gateway-and-functions) offline. [M2c.PLAN r1](#m2cplan-r1) passed after the independent reviews of M2a and M2b.

**Opening baseline.** The coordinator verified the proposal inventory from `2026-12-15T16:27:12.9570039Z` at `2026-12-15T16:39:25.8731105Z`. HEAD was `7c3a545bbf0c58995b64eb784d53930c167c3f53`. The ledger and progress log had unstaged edits. The M2c plan was untracked. Staging was empty.

| Input | SHA-256 |
|---|---|
| 49 fixed inputs in Git order | `A5828211D75F86DF4DB159D36102631F9169F35340F11ED3D98614E0AD66419C` |
| `docs/plans/M2c.md` | `3EBEDD2213FE6429C17C439FBB969F74BA06D1688971C10240DB73716F44146C` |
| `docs/acceptance-ledger.md` | `0870351C9FF594D1D78FFE36E8CD5467FE887EF29670400F60349BAC93D60E22` |
| `docs/build-progress.md` | `8FDE87787069A174711BCA85D3641CE1B75C111C86E4CE9D1C6A6F0C841E01F2` |

**Review scope**

- Compare the actual plan and ledger changes with the approved scope, roadmap, decisions and acceptance rules. Expect 197 unchanged definitions and 209 new eight-column cases with 406 unique IDs overall. Check traceability, actors, credentials, inputs, statuses, effects, test paths and pending evidence by ID.
- Derive 69 methods from the contract tables. Check 41 Cognito and 28 NONE operations, guest credentials, wire casing and schemas, the two location mappings, 51 OPTIONS declarations, 51 Lambda preflights and 120 proxy integrations. Check the `dev` alias, `develop` stage, authorizer, invoke permission, CORS, binary media, downloads and whole-API tester policy.
- Check seven gateway properties, ten CIDR outcomes including preservation of existing output, seven proxy responses, twelve function checks, the worker mapping and Swagger case. Reconcile three handlers, Linux targets, runtime settings, IAM, environment bindings, 13 tables and 14 GSIs with the packet and service files.
- Check isolated fixtures, fixed UTC clock, recording dependencies, expected pre-build 404, missing deliverables and setup failures. Trace Syndicate, Terraform and publishing ownership, including private origin, redrive and scheduled delivery. Keep deployed observations, M7b and M7d cross-year checks and D1, D8 and D9 open. The documents use synthetic account `000000000000` and region `us-west-2`.

**Commands.** Repeat the inventory at baseline, handoff and close. Only the coordinator's declared approval entry may change the handoff progress hash.

```powershell
$g = @('-c','safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty','--no-optional-locks')
[DateTime]::UtcNow.ToString('o')
git @g rev-parse HEAD
git @g status --short --untracked-files=all
$fixed = git @g ls-files .agents/skills .codex/agents .gitignore AGENTS.md 'docs/build-plan/*.md' docs/plans global.json service
$rows = foreach ($p in $fixed) { "$p $((Get-FileHash -LiteralPath $p -Algorithm SHA256).Hash)" }
$sha = [Security.Cryptography.SHA256]::Create()
$rows.Count
[BitConverter]::ToString($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes($rows -join "`n"))).Replace('-','')
Get-FileHash docs/plans/M2c.md,docs/acceptance-ledger.md,docs/build-progress.md | Format-List Path,Hash
```

Read relevant sections in batches using `$p` from the fixed inputs or three documents above and `$start` and `$count` for the selected lines. Compare the rows manually with the independent sources.

```powershell
Get-Content -LiteralPath $p -Encoding UTF8 | Select-Object -Skip $start -First $count
git @g diff -- docs/acceptance-ledger.md
git @g diff --check
git @g diff --name-status
git @g diff --cached --name-status
git @g ls-files --others --exclude-standard
Select-String -Path docs/plans/M2c.md -Pattern '[ \t]+$'
$ids = Select-String -Path docs/acceptance-ledger.md -Pattern '^\| `((?:DATA|API)-[A-Z0-9-]+)`' |
  ForEach-Object { $_.Matches[0].Groups[1].Value }
$ids.Count
$ids | Group-Object | Where-Object Count -ne 1
$ids | Where-Object { $_ -like 'API-GW-*' } | Group-Object { ($_ -split '-')[2] }
Select-String -Path docs/acceptance-ledger.md -Pattern '^\| `API-GW-' |
  Where-Object { ($_.Line -split '\|').Count -ne 10 }
```

Expect successful commands, zero duplicates, malformed rows or whitespace errors, and unchanged source and locks. Report findings in chat with file, line and case references. Stop on a changed input, extra path, unexpected result or interruption.

**Approved effects.** The reviewer expects an empty authored diff. No additions, deletions, generated files, caches, downloads, tests, builds, AWS calls, costs, commits, pushes or deployments. Only the coordinator edits `docs/build-progress.md` with two `apply_patch` calls. First record approval after verifying the baseline and relay the replacement hash. Then record the actual result, paths, handoff and open work. Preserve prior attempts.

```diff
+| M2c / PLAN-REVIEW / r1 | restaurant_reviewer / <UTC> / APPROVE M2c.PLAN-REVIEW r1 | active | M2c.PLAN r1 passed | [Proposal](#approved-m2cplan-review-r1) | Pending |
+### Approved M2c.PLAN-REVIEW r1
+<Approved baseline, checks, commands, hunks and effects>
```

```diff
-<Active attempt and pending review handoff>
+<Attempt status, actual paths and evidence link>
+### M2c.PLAN-REVIEW r1
+<UTC times, exits, hashes, case counts, findings and discrepancies>
+<Next proposal on pass, or specific blocker and owner>
```

### Approved M2c.PLAN r1

The developer approved `APPROVE M2c.PLAN r1` for `restaurant_planner` only. The developer will request independent review personally. [M2a.REVIEW r1](#m2areview-r1) and [M2b.REVIEW r1](#m2breview-r1) passed. The last review confirmed 361 passing tests, 13 tables and 14 GSIs. M7b and M7d retain the live cross-year checks.

**Opening baseline.** At `2026-12-15T16:12:19.5446665Z` the coordinator verified HEAD `7c3a545bbf0c58995b64eb784d53930c167c3f53`, a clean working tree, empty staging and absence of `docs/plans/M2c.md`.

| Opening input | SHA-256 |
|---|---|
| 46 fixed inputs in Git order | `68FE6DFEDA4245244C188DBC827E6055AEA8E128305350B514669217F430C09A` |
| `docs/acceptance-ledger.md` | `B540359E90D2B03E53470501588A833C860FE2195741A5EEA17D070E6E504FEF` |
| `docs/build-progress.md` | `EEC0C6D874379857A96D24D812EFF6D431305F8555EB19F23C35C2BBDC46EA8B` |

**Approved changes.** Use `apply_patch` for the following three documents. No deletes.

- The planner adds `docs/plans/M2c.md`. Compare the 69 independent contract rows with the registry, public OpenAPI and rendered gateway. Cover 41 Cognito and 28 NONE operations, guest bearer checks, exact casing, schemas, statuses and only the two documented locationId to id mappings. Include 51 unauthenticated OPTIONS declarations and 51 Lambda preflights before dispatch, all 120 aws_proxy POST bindings to api-handler:dev, develop, scoped invoke permission, CORS on successes and errors, exposed download names, PDF/XLS binary media and the whole-API tester policy. Validate CIDRs before writing output.
- The planner edits `docs/acceptance-ledger.md` after DATA-VARIANT-SALES-HISTORY. Preserve the 197 existing rows. Append 209 permanent eight-column definitions with source, entry point, actor and credential, input, expected result and effects, planned test, pending local evidence, applicable deployment evidence or local-only reason, and approval link.
- The coordinator edits `docs/build-progress.md` to record the active attempt and approval after verifying the baseline, then relays the exact approval and replacement progress hash. At close record actual paths, counts, hashes, results, discrepancies, handoff and open work. Preserve prior attempts.

| New API-GW- cases | Count |
|---|---:|
| ROUTE- with existing declaration suffixes | 69 |
| OPTIONS- and PREFLIGHT- with stable path names | 51 each |
| SET, STAGE, AUTHORIZER, POLICY, BINARY, 4XX, 5XX | 7 |
| CIDR- IPv4, equivalent IPv6, different prefix, empty, bad JSON, wrong shape, malformed, mixed invalid, IPv4 /0, IPv6 /0 | 10 |
| PROXY- success, 404, domain error, unexpected 500, CSV, PDF, XLS | 7 |
| FUNCTION- configuration, environment, role/policy and Linux build for each of three Lambdas | 12 |
| WORKER-MAPPING, SWAGGER | 2 |

**Sample hunks.** The closing edits depend on successful verification.

```diff
+## M2c — gateway and functions
+| `API-GW-ROUTE-POST-REGISTER` · `POST /register` | M2c.TEST | Rendered gateway, anonymous visitor | NONE, preserve Registration and HTTP 200 Message, POST proxy to api-handler:dev. No invocation or writes. | GatewayContractTests.cs | Pending | Pending · stage inventory | [PLAN r1](build-progress.md#approved-m2cplan-r1) |
+| `API-GW-PREFLIGHT-REGISTER` · `OPTIONS /register` | M2c.TEST | API Lambda, browser without credentials | 200 before dispatch, origin *, allow POST, Authorization and Content-Type. No stored or emitted effects. | GatewayCorsTests.cs | Pending | Pending · browser preflight | [PLAN r1](build-progress.md#approved-m2cplan-r1) |

+| M2c / PLAN / r1 | restaurant_planner / <UTC> / APPROVE M2c.PLAN r1 | active | M2a and M2b reviews passed | [Proposal](#approved-m2cplan-r1) | Pending |
+### Approved M2c.PLAN r1
+<Approved scope, baseline, hunks, commands and expected effects>
+- M2c.PLAN r1 passed. The gateway and functions plan and 209 definitions are ready for independent review.
+### M2c.PLAN r1
+<Actual paths, UTC times, counts, hashes, outcomes and discrepancies>
-| M2c after [M2b.REVIEW r1](#m2breview-r1) | The gateway and functions plan is pending. | M2a and M2b passed independent review. M7b and M7d retain live cross-year filtering checks. | On developer request, `restaurant_planner` can propose M2c.PLAN r1. Execution requires separate approval. |
+| M2c.PLAN-REVIEW r1 | Independent plan review pending. | M7b and M7d retain live cross-year checks. | On request, `restaurant_reviewer` proposes the review. |
```

**Future work to describe only.** Under `service/tests/Restaurant.Tests/` target GatewayContractTests.cs, GatewayCorsTests.cs, GatewayRendererTests.cs, LambdaManifestTests.cs and SwaggerUiTests.cs. Use fresh synthetic fixtures and isolated renderer directories, a fake context, recording handlers, UTC `2030-01-07T10:00:00Z` where needed, and no external calls. Expect a known-path OPTIONS request to return 404 before implementation and the renderer, manifests, Linux targets and Swagger assets to be absent. Missing tools remain pending.

Target `service/scripts/render-gateway.py`, API preflight and response handling in `service/dnapp/lambdas/api-handler/` and each Lambda’s lambda_config.json, deployment_resources.json, .csproj and packages.lock.json. Cover exact handlers, dotnet10, linux-x64, 128 MB, 100 seconds, 512 MB, published dev aliases, log retention, case-sensitive environment maps, scoped Lambda roles and policies, and worker-only SQS mapping with batch 10, window 0 and ReportBatchItemFailures. Check existing M2b table and index bindings. Plan `service/swagger-ui/{index.html,error.html,swagger-ui.css,swagger-ui-bundle.js,swagger-ui-standalone-preset.js}` from `swagger-ui-dist@4.5.0` with the stage-bound definition supplied at M8e.

Future Git Bash checks use the synthetic account 000000000000 in us-west-2 and the ignored renderer output.

```bash
cd service
AWS_REGION=us-west-2 TF_VAR_account_id=000000000000 POOL_ID=us-west-2_example \
TEST_CIDRS='["192.0.2.10/32"]' python3.11 scripts/render-gateway.py
jq -e '.info.title == "restaurant-backend-api" and (.paths | length) == 51' restaurant_oas_v3.json
dotnet restore Restaurant.slnx --locked-mode
dotnet build Restaurant.slnx --no-restore --no-incremental
dotnet test tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build
```

Syndicate owns the backend and mapping. M2d Terraform owns identity, buckets, private browser origin, queues, redrive and Scheduler targeting the unqualified sender. M8–M9 retain deployed access, preflight, binaries, worker, DLQ and scheduled delivery evidence. D1, D8 and D9 remain open for release access, deployment inputs and controlled mail. No planning blocker or contract change was proposed.

**PLAN verification.** Repeat the inventory at opening, handoff and close. Expect only the declared progress edit at handoff.

```powershell
$g = @('-c','safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty','--no-optional-locks')
[DateTime]::UtcNow.ToString('o')
git @g rev-parse HEAD
git @g status --short --untracked-files=all
$fixed = git @g ls-files .agents/skills .codex/agents/restaurant-planner.toml .gitignore AGENTS.md 'docs/build-plan/*.md' docs/plans/M2a.md docs/plans/M2b.md global.json service
$rows = foreach ($p in $fixed) { "$p $((Get-FileHash -LiteralPath $p -Algorithm SHA256).Hash)" }
$sha = [Security.Cryptography.SHA256]::Create()
$rows.Count
[BitConverter]::ToString($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes($rows -join "`n"))).Replace('-','')
Get-FileHash docs/acceptance-ledger.md,docs/build-progress.md | Format-List Path,Hash
Test-Path -LiteralPath docs/plans/M2c.md
```

Read back the plan and definitions against the contract and platform sections. Check the original ledger prefix, all 69 methods and 51 path mappings, case groups, eight-column rows, links and scope.

```powershell
Get-Content -Encoding UTF8 docs/plans/M2c.md,docs/acceptance-ledger.md
$ids = Select-String -Path docs/acceptance-ledger.md -Pattern '^\| `((?:DATA|API)-[A-Z0-9-]+)`' |
  ForEach-Object { $_.Matches[0].Groups[1].Value }
$ids.Count
$ids | Group-Object | Where-Object Count -ne 1
$ids | Where-Object { $_ -like 'API-GW-*' } | Group-Object { ($_ -split '-')[2] }
Select-String -Path docs/acceptance-ledger.md -Pattern '^\| `API-GW-' |
  Where-Object { ($_.Line -split '\|').Count -ne 10 }
git @g diff --check
git @g diff --name-status
git @g diff --cached --name-status
git @g ls-files --others --exclude-standard
Select-String -Path docs/plans/M2c.md -Pattern '[ \t]+$'
Get-FileHash -Algorithm SHA256 -LiteralPath docs/plans/M2c.md,docs/acceptance-ledger.md,docs/build-progress.md
```

Expect 406 unique IDs, zero malformed new rows, two tracked Markdown edits, one new plan, empty staging, unchanged fixed inputs and no whitespace errors. Stop on changed inputs, extra paths, unexpected results or interruption. PLAN has no downloads, generated outputs, test runs, service changes, AWS access, commits, pushes or deployments.

### Approved M2b.REVIEW r1

The developer approved `APPROVE M2b.REVIEW r1` for `restaurant_reviewer` only. [PLAN-REVIEW r5](#m2bplan-review-r5) and [TEST-REVIEW r3](#m2btest-review-r3) passed. [BUILD r8](#m2bbuild-r8) supplied the implementation and locks and failed the cross-year report case. [TEST r5](#m2btest-r5) corrected the recorder. [BUILD r9](#m2bbuild-r9) passed all 361 local tests.

**Opening baseline.** HEAD `2abc19f02fbc7a2896e330b46bc4cfbdcce8ccf8` with zero staged paths. Let `$a` stand for `service/dnapp/lambdas/api-handler` and `$t` for `service/tests/Restaurant.Tests`. The seven unstaged edits are `docs/acceptance-ledger.md`, `docs/build-progress.md`, `$a/APIHandler.csproj`, `$a/packages.lock.json`, `$t/StorageMappingTests.cs`, `$t/StorageRepositoryTests.cs` and `$t/packages.lock.json`. The four untracked files are `service/deployment_resources.json`, `$a/Storage/Entities.cs`, `$a/Storage/RepositoryContracts.cs` and `$a/Storage/StorageMappings.cs`.

| Opening input | SHA-256 |
|---|---|
| 49 inputs in [TEST r5 inventory order](#approved-m2btest-r5) | `CCC6CCFCABBCC277AD2CFF56FB03DC84C5C073B6A289081FF7A01E2BD5804A0D` |
| 48 inputs excluding the ledger | `8CA01EE715EAD70978A854B047DEC99714E03EE3C013666AAA8A513213683299` |
| `docs/build-progress.md` | `7343F38F517260BC8A4819832F37EBA66F5B165A7097DC7DF4815397F57EDA63` |
| `docs/acceptance-ledger.md` | `B540359E90D2B03E53470501588A833C860FE2195741A5EEA17D070E6E504FEF` |
| `.codex/agents/restaurant-reviewer.toml` | `654ABFA5FB35D83510BAC8325F863DC3BCD5F801296FC2C5A435927D54AAED7D` |
| `.agents/skills/restaurant-platform-proof/SKILL.md` | `443AA4AB5C6E645B9CAFFA296BB26A00C5FA7DE2B5DA941AA577A7E08F98C1BF` |

**Inventory.** Repeat the [TEST r5 procedure](#approved-m2btest-r5) for `$g`, `$inputs`, `$rows` and `Get-InputManifestHash` before recording approval, at handoff and at close. The coordinator must reverse only this insertion in memory to reproduce the opening progress hash and relay the replacement hash. Keep it through reviewer close.

```powershell
git @g rev-parse HEAD
git @g status --short --untracked-files=all
git @g ls-files -- service
Get-InputManifestHash $rows
Get-InputManifestHash ($rows | Where-Object { $_ -notlike '*docs/acceptance-ledger.md' })
Get-FileHash -LiteralPath 'docs/build-progress.md','docs/acceptance-ledger.md','.codex/agents/restaurant-reviewer.toml','.agents/skills/restaurant-platform-proof/SKILL.md' -Algorithm SHA256
git @g diff --check
git @g diff -- service docs/acceptance-ledger.md docs/build-progress.md
```

**Independent inspection.** Use `Get-Content -LiteralPath … -Encoding UTF8`, `Select-String -LiteralPath … -Encoding UTF8`, `ConvertFrom-Json` for locks and the Git diff above. Read the untracked files directly. Compare approved BUILD and TEST revisions, the [storage plan](plans/M2b.md), schema, API consumers, acceptance fixtures and 88 DATA definitions with the actual implementation and three storage tests.

- Check Syndicate ownership, duplicate and case-sensitive names, 13 tables, 14 table-qualified GSIs, key order and types, `ALL` projections, on-demand GuestSessions, 1/1 provisioned capacity elsewhere, disabled TTL and autoscaling.
- Trace 13 mappings in both directions against independent raw fixtures, 25 numeric codes and nine variants. Check SDK UTC timestamps, optional fields, saved awards, owner quantities, digest-only identity and exclusive history variants.
- Check 13 typed repository interfaces, bindings, complete keys, continuation through empty pages, eventual GSI reads, cross-customer line counts, conditional submission, unread notice success and failure, feedback creation and preservation on edit, and report scans.
- Check `AWSSDK.Core` 4.0.101 and `AWSSDK.DynamoDBv2` 4.0.1.5, API direct and test transitive lock entries, matching content hashes, Core constraint `[4.0.0.9, 5.0.0)` and unchanged job locks. Inspect the r8 failure and r9 recovery against the corrected tests.

Use fresh synthetic fixtures and recorders, baseline `2030-01-07T10:00:00Z`, feedback at `2030-01-10T13:31:00Z` and one second later, and reports at `2030-01-11T08:00:00Z`. Check W's January 10 UTC midnight key and both inclusive periods, January 4–11, 2030 and December 27, 2029–January 3, 2030. Each scan must preserve encoded bounds across three pages and exclude outside rows. Weekly scans require strong consistency on every page and both W/L and V/M. Manual scans retain L and return W/L alone. M7b and M7d retain verification of live filtering.

**Local verification.** Only after inspection passes, reuse the [TEST r5 seven process settings and directory checks](#approved-m2btest-r5) before each launch with `service/obj/m2b-r8/home` and `service/obj/m2b-r8/packages`. Verify the local package source with `Test-Path -LiteralPath 'C:\Users\Admin\.nuget\packages' -PathType Container`. Run each command once, in order, from the repository root with ordinary sandbox permissions and a 150-second limit per command. Capture UTC times and `$LASTEXITCODE` immediately after each command.

```powershell
$dn = 'C:/Program Files/dotnet/dotnet.exe'
& $dn restore service/Restaurant.slnx --locked-mode --source C:\Users\Admin\.nuget\packages
& $dn build service/Restaurant.slnx --no-restore --no-incremental
& $dn test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --logger "console;verbosity=detailed"
```

Expect three zero exits, four projects built with zero warnings or errors, 361 passes and zero failures or skips. Reconcile 273 existing tests and 88 unique DATA IDs in memory against the ledger, including 28 manifest, 47 mapping and 13 repository cases. Match `DATA-MANIFEST-SET` by method and trait. Separate inspection evidence from runner output. Allow known Git line-ending and VSTest temporary-directory notices.

Allow ignored project `obj/`, `bin/Debug/net10.0/`, generated MSBuild and NuGet files, assemblies, PDBs, runtime files, local CLI and package caches and temporary runner artifacts. Verify all 49 input hashes remain unchanged at close, including restored asset contents, four locks and r8 suite evidence. No downloads, shared cache writes, new evidence files, certificate or PATH changes, credentials, application writes, HTTP, AWS calls, commit, push or deployment. Account and region are inapplicable.

**Authored paths.** The expected reviewer source diff is empty. The coordinator edits only `docs/build-progress.md` using `apply_patch` twice. Preserve the ledger and prior attempts. Verify closing inventory, hashes, progress diff and whitespace.

```diff
+| M2b / M2b.REVIEW / r1 | restaurant_reviewer / <UTC> / APPROVE M2b.REVIEW r1 | active | BUILD r9 passed | [Approved M2b.REVIEW r1](#approved-m2breview-r1) | Pending |
+### Approved M2b.REVIEW r1
+<approved scope, hashes, commands and output limits>
@@ after reviewer return, update Current handoff, Session attempts, Check results and Open work
+### M2b.REVIEW r1
+<actual paths, UTC times, hashes, exits, warnings, counts, case evidence by ID, findings and pending checks>
```

Stop on a finding, drift, extra path, missing input, changed scope or command, interruption, timeout, missing exit or unexpected result. Report evidence through the stop with file and line references. Leave unobserved checks pending. No fix, retry or next step is included.

### Approved M2b.BUILD r9

The developer approved `APPROVE M2b.BUILD r9` for `restaurant_builder` to retry the full local suite once. [BUILD r8](#m2bbuild-r8) passed the locked restore, nonincremental build and manifest probe. The suite passed 360 tests and failed `DATA-REPO-REPORTS`. [TEST r5](#m2btest-r5) corrected the recorder. [TEST-REVIEW r3](#m2btest-review-r3) independently passed all 13 repository cases with no findings.

**Opening baseline.** HEAD `2abc19f02fbc7a2896e330b46bc4cfbdcce8ccf8` with zero staged paths. Let `$a` stand for `service/dnapp/lambdas/api-handler` and `$t` for `service/tests/Restaurant.Tests`. The seven unstaged edits are `docs/acceptance-ledger.md`, `docs/build-progress.md`, `$a/APIHandler.csproj`, `$a/packages.lock.json`, `$t/StorageMappingTests.cs`, `$t/StorageRepositoryTests.cs` and `$t/packages.lock.json`. The four untracked files are `service/deployment_resources.json`, `$a/Storage/Entities.cs`, `$a/Storage/RepositoryContracts.cs` and `$a/Storage/StorageMappings.cs`.

| Opening input | SHA-256 |
|---|---|
| 49 inputs in [TEST r5 inventory order](#approved-m2btest-r5) | `FF9924BD148D27F8F15A7050C4999C40FC894E9A0270143CFC88973A7AF6D9E8` |
| 48 inputs excluding the ledger | `8CA01EE715EAD70978A854B047DEC99714E03EE3C013666AAA8A513213683299` |
| `.codex/agents/restaurant-builder.toml` | `D494EE75DB04E6BBB36C87B875BFF7B928B4BDD7CD3357BDD018FE01E93F9E37` |
| `docs/build-progress.md` | `B955820365CB930CEBFD7889A9C6F0F5C4170339C93242ED2002B2A1BBBDAAAA` |
| `docs/acceptance-ledger.md` | `7B8C6F8F0B2F61E4427C42B124A8153B0A97F9D5C7BA4139C4D7AF68450244B3` |
| `$t/StorageRepositoryTests.cs` | `95D41A4228F8EFB3A81052E402B26A31CF744241964964C2059F622E3BB31764` |

**Inventory and checks.** Repeat the [TEST r5 PowerShell inventory and hashing procedure](#approved-m2btest-r5) before recording approval, at handoff and at builder close. Use the same path variables and ordered input list. Calculate the 48-input hash by excluding the ledger. The coordinator verifies the exact approval insertion in memory and relays the replacement progress hash. Keep it through builder close.

```powershell
git @g rev-parse HEAD
git @g status --short --untracked-files=all
git @g ls-files -- service
Get-InputManifestHash $rows
Get-InputManifestHash ($rows | Where-Object { $_ -notlike '*docs/acceptance-ledger.md' })
Get-FileHash -LiteralPath '.codex/agents/restaurant-builder.toml','docs/build-progress.md','docs/acceptance-ledger.md',"$t/StorageRepositoryTests.cs","$t/StorageMappingTests.cs" -Algorithm SHA256
git @g diff --check
git @g diff -- docs/build-progress.md docs/acceptance-ledger.md "$t/StorageRepositoryTests.cs"
```

**One local run.** Reuse the seven [TEST r5 process settings and directory checks](#approved-m2btest-r5) with `service/obj/m2b-r8/home` and `service/obj/m2b-r8/packages`. Run once from the repository root under ordinary sandbox permissions with a 150-second limit. Build from the reviewed sources with existing restored assets.

```powershell
$dn = 'C:/Program Files/dotnet/dotnet.exe'
& $dn test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-restore --logger "console;verbosity=detailed"
$LASTEXITCODE
```

Expect exit 0, zero compiler warnings or errors, 361 passes, zero failures and zero skips. Reconcile 273 existing tests and 88 distinct DATA IDs against the ledger. Expect 28 manifest, 47 mapping and 13 repository cases. Identify `DATA-MANIFEST-SET` by method and trait. Allow the known VSTest temporary-directory notice and Git line-ending notices.

Use fresh synthetic fixtures and recorders, the baseline clock at `2030-01-07T10:00:00Z`, feedback at `2030-01-10T13:31:00Z` and one second later, and reports at `2030-01-11T08:00:00Z`. In `DATA-REPO-REPORTS`, check January 4–11, 2030 and December 27, 2029–January 3, 2030 inclusively. Expect W/L and V/M on strongly consistent weekly scans and only W/L on manual scans. Continue across the empty page in each scan. M7b and M7d retain verification of live filtering.

Allow ignored project `bin/Debug/net10.0/`, `obj/Debug/net10.0/`, generated MSBuild files, DLLs, PDBs, runtime files, CLI caches and temporary runner artifacts. Preserve locks, restored assets and r8 logs. No restore, downloads, new evidence files, certificate or PATH changes, external calls, persistent writes to application data, commit, push or deployment.

**Authored paths.** The builder changes no authored files. The coordinator uses `apply_patch` for two existing files. Edit `docs/build-progress.md` before handoff for the approval, active attempt and proposal. After return, update Current handoff, Session attempts, Check results and Open work with actual paths, times, hashes, exits, warnings, results by ID, discrepancies and pending checks. Preserve earlier attempts. Edit `docs/acceptance-ledger.md` after builder close only for observed local DATA results and evidence. Append r9 evidence alongside r8. Preserve definitions, deployed results and M2a. Verify final inventory, document diffs, whitespace and fixed hashes. Reversing the approved ledger changes in memory must reproduce the opening ledger hash.

```diff
+| M2b / M2b.BUILD / r9 | restaurant_builder / <UTC> / APPROVE M2b.BUILD r9 | active | TEST-REVIEW r3 passed | [Approved M2b.BUILD r9](#approved-m2bbuild-r9) | Pending |
+### Approved M2b.BUILD r9
+<approved scope, inputs, commands and expected effects>
@@ after return
+### M2b.BUILD r9
+<actual status, changes, evidence and next owner>
@@ DATA-REPO-REPORTS if verified
-... | Failed | ... | ... · [BUILD r8](build-progress.md#m2bbuild-r8) |
+... | Passed | ... | ... · [BUILD r8](build-progress.md#m2bbuild-r8) · [BUILD r9](build-progress.md#m2bbuild-r9) |
```

Stop on drift, extra paths, missing inputs, changed scope or command, interruption, timeout, missing exit or unexpected result. Report observations and leave unobserved checks pending. No fix or repeat. A pass permits a separately requested `M2b.REVIEW r1` proposal from `restaurant_reviewer`.

### Approved M2b.TEST-REVIEW r3

The developer approved `APPROVE M2b.TEST-REVIEW r3` for `restaurant_reviewer` only. M2b.PLAN-REVIEW r5 and M2b.TEST-REVIEW r2 passed. [BUILD r8](#m2bbuild-r8) recorded 360 passes and one failure in `DATA-REPO-REPORTS`. [TEST r3](#m2btest-r3) identified the recorder comparison and [TEST r4](#m2btest-r4) reproduced the cross-year failure. [TEST r5](#m2btest-r5) changed the recorder and passed all 13 repository cases.

**Opening baseline.** HEAD `2abc19f02fbc7a2896e330b46bc4cfbdcce8ccf8`, zero staged paths. Use `$a` for `service/dnapp/lambdas/api-handler` and `$t` for `service/tests/Restaurant.Tests`. The seven unstaged edits are `docs/acceptance-ledger.md`, `docs/build-progress.md`, `$a/APIHandler.csproj`, `$a/packages.lock.json`, `$t/StorageMappingTests.cs`, `$t/StorageRepositoryTests.cs` and `$t/packages.lock.json`. The four untracked paths are `service/deployment_resources.json`, `$a/Storage/Entities.cs`, `$a/Storage/RepositoryContracts.cs` and `$a/Storage/StorageMappings.cs`.

| Opening input | SHA-256 |
|---|---|
| [TEST r5 inventory](#approved-m2btest-r5), 49 inputs | `FF9924BD148D27F8F15A7050C4999C40FC894E9A0270143CFC88973A7AF6D9E8` |
| 48 inputs excluding `StorageRepositoryTests.cs` | `547F88352FD172B7EC27A03FCCDAFAF32E2ECF77AEE8543A30904B2E65D23752` |
| `$t/StorageRepositoryTests.cs` | `95D41A4228F8EFB3A81052E402B26A31CF744241964964C2059F622E3BB31764` |
| `$t/StorageMappingTests.cs` | `B73C735DBC454BA6B428B8D7630C3EFEBE23E54834113462D57BF04A01F8E5E7` |
| `.codex/agents/restaurant-reviewer.toml` | `654ABFA5FB35D83510BAC8325F863DC3BCD5F801296FC2C5A435927D54AAED7D` |
| `docs/build-progress.md` | `2727D782DE906E07B5465918517067346868C5894C2C5316C8676BF6CFB03A23` |

**Inspection.** Repeat the [TEST r5 inventory and hashes](#approved-m2btest-r5) before recording approval, at handoff and at close. Include `Get-FileHash -LiteralPath '.codex/agents/restaurant-reviewer.toml' -Algorithm SHA256`. The coordinator verifies the exact approval insertion in memory and relays the replacement progress hash. Keep it through reviewer close.

Use `Get-Content -Encoding UTF8 -LiteralPath`, `Select-String -LiteralPath` and the Git diff to compare the r5 test change with its approved scope, plan, ledger, packet, r8 evidence, fixtures, new storage files and report bindings. Check whether the assertions detect incorrect mapped keys and bounds, omitted endpoints, included outside rows, broken continuation, unwanted location filtering and missing weekly consistency. Trace the public mapper against the independent SDK conversion, UTC parsing and inclusive comparisons, including the loss of fractional seconds observed in r4. Check worker load and save for W on January 10, 2030 at midnight UTC.

At `2030-01-11T08:00:00Z`, check both January 4–11, 2030 and December 27, 2029–January 3, 2030. Each scan starts with a fresh cursor, preserves bounds across three pages, continues through an empty page and excludes both outside rows. Weekly scans require strong consistency on every page and no location filter. Expect W/L and V/M. Manual scans retain L on each page and return W/L alone. Manual read consistency is unspecified.

**Filtered replay.** Only after inspection passes, reuse the [TEST r5 process settings and directory checks](#approved-m2btest-r5) with `service/obj/m2b-r8/home` and `service/obj/m2b-r8/packages`. Run once from the repository root under ordinary sandbox permissions with a 150-second limit.

```powershell
$dn = 'C:/Program Files/dotnet/dotnet.exe'
& $dn test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-restore --filter "FullyQualifiedName~Restaurant.Tests.StorageRepositoryTests.TypedOperationsAndBindings" --logger "console;verbosity=detailed"
$LASTEXITCODE
```

Expect exit 0, zero compiler warnings or errors, 13 distinct `DATA-REPO-*` passes and zero failures or skips. Allow the known VSTest temporary-directory notice. Separate inspection evidence from runner output.

**Changes and limits.** The expected reviewer source diff is empty. Allow ignored project `bin/Debug/net10.0/` and `obj/Debug/net10.0/` outputs, generated MSBuild files, DLLs, PDBs, runtime files, CLI caches and temporary runner artifacts. Preserve locks, restored assets, r8 evidence and ledger. No restore, downloads, full suite, cloud or HTTP calls, persistent data, commit, push or deployment.

The coordinator alone edits `docs/build-progress.md` twice with `apply_patch`. Record approval and the active attempt before handoff. After return, update Current handoff, Session attempts, Check results and Open work with status, actual paths, UTC times, hashes, exits, warnings, findings, results by case ID, four scan observations, pending checks and next owner. Preserve earlier attempts.

Stop on a finding, changed input, extra path, unexpected result or interruption. Report evidence and pending work in chat. No fix or retry. A full BUILD retry requires separate approval. M7b and M7d retain live filtering verification.

### Approved M2b.TEST r5

The developer approved `APPROVE M2b.TEST r5` for `restaurant_tests` only. M2b.PLAN-REVIEW r5 and M2b.TEST-REVIEW r2 passed. [BUILD r8](#m2bbuild-r8) recorded 360 passes and one failure. `DATA-REPO-REPORTS` returned zero of two previous weekly rows before either manual scan ran. [TEST r4](#m2btest-r4) showed that ordinal comparison reverses the month-first bounds across New Year. The SDK also omitted the upper bound's .999 milliseconds.

**Opening baseline.** HEAD `2abc19f02fbc7a2896e330b46bc4cfbdcce8ccf8` with zero staged paths. The six unstaged edits are `docs/acceptance-ledger.md`, `docs/build-progress.md`, `$a/APIHandler.csproj`, `$a/packages.lock.json`, `$t/StorageMappingTests.cs` and `$t/packages.lock.json`. The four untracked paths are `service/deployment_resources.json`, `$a/Storage/Entities.cs`, `$a/Storage/RepositoryContracts.cs` and `$a/Storage/StorageMappings.cs`. See the path variables below.

| Opening input | SHA-256 |
|---|---|
| `docs/build-progress.md` | `00E21DF49BE7DAB9BF6E744E1726BB3101A02E43EAE0EA5572F4CB8F9A32DE27` |
| `$t/StorageRepositoryTests.cs` | `D3C7D6E7EED8D899592244E528AF8ED14AE1744A408C9B214A8C855D714F3385` |
| `$t/StorageMappingTests.cs` | `B73C735DBC454BA6B428B8D7630C3EFEBE23E54834113462D57BF04A01F8E5E7` |
| All 49 inputs | `07525DD6CCB2C58E311132C4971EF0F881A3D4F99944A2AD6713342BA4050FA1` |
| 48 fixed inputs excluding `StorageRepositoryTests.cs` | `547F88352FD172B7EC27A03FCCDAFAF32E2ECF77AEE8543A30904B2E65D23752` |

**Files and scope.** Use `apply_patch` for both paths. The coordinator edits `docs/build-progress.md` twice. Add the active attempt and approval before handoff. Verify that insertion and relay the replacement hash. After return, update Current handoff, Session attempts, Check results and Open work with actual paths, times, hashes, exit, warnings, results by ID, observed and pending periods, discrepancies and next owner and action. Preserve earlier attempts and the failed BUILD r8 ledger record.

The author edits only `service/tests/Restaurant.Tests/StorageRepositoryTests.cs`. Use the public mapper for the scan arguments. Verify both endpoint records and check the received bounds on every page against the independent SDK conversion in `StorageFixture.Timestamp`. Compare UTC instants in the recorder.

```diff
 using System.Collections;
+using System.Globalization;
@@ Contract.Period
-    var from = Text("fromInclusive", Timestamp(first));
-    var through = Text("throughInclusive", Timestamp(last.AddDays(1).AddMilliseconds(-1)));
+    Fixture.Verify(entity, start);
+    Fixture.Verify(entity, end);
+    var encode = Fixture.PublicType("StorageMappings")
+        .GetMethod("Timestamp", [typeof(DateTime)])?
+        .CreateDelegate<Func<DateTime, string>>()
+        ?? throw new XunitException($"{id} missing StorageMappings.Timestamp(DateTime).");
+    var lastInstant = last.AddDays(1).AddMilliseconds(-1);
+    var from = Text("fromInclusive", encode(first));
+    var through = Text("throughInclusive", encode(lastInstant));
+
+    static DateTime ReadBound(object? value, DateTime expected)
+    {
+        var text = Assert.IsType<string>(value);
+        Assert.Equal(Timestamp(expected), text);
+        return DateTime.Parse(text, CultureInfo.InvariantCulture,
+            DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal);
+    }
@@ On every page, including the empty page
+    var lower = ReadBound(received[1], first);
+    var upper = ReadBound(received[2], lastInstant);
     return pages[page].Where(row =>
     {
-        var date = Timestamp((DateTime)row["date"]!);
-        return string.CompareOrdinal(date, (string)received[1]!) >= 0
-            && string.CompareOrdinal(date, (string)received[2]!) <= 0
+        var date = Assert.IsType<DateTime>(row["date"]);
+        Assert.Equal(DateTimeKind.Utc, date.Kind);
+        return date >= lower && date <= upper
             && (weekly || Equals(row["locationId"], received[3]));
```

**Inventory and hashes.** Check before recording approval, at handoff and at close. Allow only the test edit after handoff. The coordinator verifies the final progress diff.

```powershell
$g = @('--no-optional-locks','-c','safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty')
$a = 'service/dnapp/lambdas/api-handler'
$t = 'service/tests/Restaurant.Tests'
$r = Join-Path (Get-Location).Path 'service/obj/m2b-r8'
$dn = 'C:/Program Files/dotnet/dotnet.exe'

git @g rev-parse HEAD
git @g status --short --untracked-files=all

$inputs = @('AGENTS.md','.agents/skills/propose-diff/SKILL.md',
  '.agents/skills/restaurant-contract/SKILL.md','.codex/agents/restaurant-tests.toml',
  '.gitignore','docs/build-plan/README.md','docs/build-plan/api-contract.md',
  'docs/build-plan/platform.md','docs/build-plan/acceptance.md',
  'docs/plans/M2b.md','docs/acceptance-ledger.md') + @(git @g ls-files -- service) + @(
  'service/deployment_resources.json',"$a/Storage/Entities.cs",
  "$a/Storage/RepositoryContracts.cs","$a/Storage/StorageMappings.cs",
  'service/obj/m2b-r8/suite.out','service/obj/m2b-r8/suite.err','service/obj/m2b-r8/suite.status',
  $dn,"$t/obj/project.assets.json","$a/obj/project.assets.json",
  'service/dnapp/lambdas/reports-handler/obj/project.assets.json',
  'service/dnapp/lambdas/report-sender/obj/project.assets.json')

$rows = foreach ($p in $inputs) {
  "$((Get-FileHash -LiteralPath $p -Algorithm SHA256).Hash)  $p"
}

function Get-InputManifestHash([string[]]$lines) {
  $bytes = [Text.Encoding]::UTF8.GetBytes(($lines -join "`n") + "`n")
  (Get-FileHash -InputStream ([IO.MemoryStream]::new($bytes)) -Algorithm SHA256).Hash
}

$rows.Count
Get-InputManifestHash $rows
Get-InputManifestHash ($rows | Where-Object { $_ -notlike '*StorageRepositoryTests.cs' })
Get-FileHash -LiteralPath 'docs/build-progress.md',"$t/StorageRepositoryTests.cs","$t/StorageMappingTests.cs" -Algorithm SHA256
git @g diff --check
git @g diff -- docs/build-progress.md "$t/StorageRepositoryTests.cs"
```

**One local check.** Reuse the r8 CLI home, packages and restored assets. Verify both directories and the seven process values before launch. Run once from the repository root with ordinary sandbox permissions and a 150-second limit.

```powershell
$settings = @{
  DOTNET_CLI_HOME = (Join-Path $r 'home')
  NUGET_PACKAGES = (Join-Path $r 'packages')
  DOTNET_GENERATE_ASPNET_CERTIFICATE = 'false'
  DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
  DOTNET_CLI_TELEMETRY_OPTOUT = '1'
  DOTNET_NOLOGO = '1'
  DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE = 'true'
}
foreach ($key in $settings.Keys) {
  [Environment]::SetEnvironmentVariable($key,$settings[$key],'Process')
  if ([Environment]::GetEnvironmentVariable($key,'Process') -cne $settings[$key]) {
    throw $key
  }
}
foreach ($path in @($env:DOTNET_CLI_HOME,$env:NUGET_PACKAGES)) {
  if (-not (Test-Path -LiteralPath $path -PathType Container)) {
    throw $path
  }
}

& $dn test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-restore --filter "FullyQualifiedName~Restaurant.Tests.StorageRepositoryTests.TypedOperationsAndBindings" --logger "console;verbosity=detailed"
$LASTEXITCODE
```

**Expected observations.** Expect exit 0, zero compiler warnings or errors, 13 distinct `DATA-REPO-*` passes, zero failures and zero skips. Allow the known VSTest temporary-directory notice. Keep the worker load and save for W on D at midnight UTC. Freeze the clock at `2030-01-11T08:00:00Z`. Check January 4–11, 2030 and December 27, 2029–January 3, 2030. Start each scan with a fresh cursor. Check inclusive bounds on all three pages, continue through the empty page and exclude both outside rows. Weekly scans require strong consistency on every page and no location filter. Expect W/L and V/M. Manual scans retain L on each page and return W/L alone. M7b and M7d own verification of live filtering.

Allow the filtered command to rebuild the test project and references as needed. Allow ignored `bin/Debug/net10.0/`, `obj/Debug/net10.0/`, generated MSBuild files, DLLs, PDBs, runtime files, CLI cache and temporary runner artifacts. Preserve r8 evidence. No authored additions or deletions, production, plan, ledger, dependency or lock changes, downloads, restore, full suite, cloud calls, credentials, HTTP, persistent data, commit, push or deployment.

Stop on drift, extra paths, missing local inputs, changed command, timeout, interruption or unexpected result. Record missing observations as pending. BUILD remains blocked pending separate approval for independent test review and a subsequent BUILD retry.


### Approved M2b.TEST r4

The developer approved `APPROVE M2b.TEST r4` for `restaurant_tests` only. M2b.PLAN-REVIEW r5 and M2b.TEST-REVIEW r2 passed. [M2b.BUILD r8](#m2bbuild-r8) recorded 360 passes and one failure. [M2b.TEST r3](#m2btest-r3) traced `DATA-REPO-REPORTS` to the recorder's ordinal comparisons. The encoded values were missing.

**Scope.** Run one local F# Interactive probe in memory using the two SDK DLLs in the r8 test output. Reproduce the [fixture conversion](../service/tests/Restaurant.Tests/StorageMappingTests.cs#L360) and the [previous weekly predicate](../service/tests/Restaurant.Tests/StorageRepositoryTests.cs#L455). Capture runtime, culture, encoded bounds and endpoint strings, five ordinal comparisons and two inclusion decisions.

**Opening baseline.** HEAD `2abc19f02fbc7a2896e330b46bc4cfbdcce8ccf8`. Zero staged paths. Using the [r3 inventory](#approved-m2btest-r3) with zero-based indexes, the six unstaged paths are `docs/build-progress.md` and inputs 9 and 11–14. Inputs 15–18 are the four untracked paths.

| Opening input | SHA-256 |
|---|---|
| `docs/build-progress.md` | `28936A968EE47CB4375275BD59DB0E8CE19C4FD9F1AE95C304453DD711CB5798` |
| 22 fixed r3 inputs | `DF33ACF5AA9562AB5EF43E53D73897A672F107838A8BC5F71A60E27FA75FEC9C` |
| 29 inputs including the seven below | `AA7856796DEBDC7688BAE2E993E340E38D0422F07487754D24CEB87036ECA899` |

Reuse the [r3 baseline PowerShell block](#approved-m2btest-r3). Append these paths in order and repeat the manifest hash calculation. The coordinator verifies the baseline before recording approval, verifies the sole entry and relays the replacement progress hash. Repeat inventory, hashes and diff checks at handoff and close. The coordinator verifies the final progress diff.

```powershell
$bin = 'service/tests/Restaurant.Tests/bin/Debug/net10.0'
$dn = 'C:/Program Files/dotnet'
$fs = "$dn/sdk/10.0.404/FSharp"
$files += @("$bin/AWSSDK.Core.dll","$bin/AWSSDK.DynamoDBv2.dll",
    "$dn/dotnet.exe","$fs/fsi.dll","$fs/fsi.deps.json",
    "$fs/fsi.runtimeconfig.json","$fs/FSharp.Core.dll")
```

**Files and effects.** The coordinator edits only `docs/build-progress.md` in two writes. The author changes zero files.

```diff
@@ Session attempts before handoff
+| M2b / M2b.TEST / r4 | restaurant_tests / <UTC> / APPROVE M2b.TEST r4 | active | TEST r3 identified missing values. BUILD r8 blocked. | Approved M2b.TEST r4 below. | Pending |
+### Approved M2b.TEST r4
+<Approved diagnostic, baseline, command, expected observations and stop conditions.>
@@ Current handoff, Session attempts, Check results and Open work after return
+<Record UTC times, actual paths, exit, culture, runtime, encoded strings,
+comparisons, decisions and inference or missing evidence. Preserve prior
+attempts, BUILD failure, unobserved manual scans and next owner/action.>
```

**Diagnostic command.** Run from the repository root with the variables above and the seven process-local settings in [BUILD r8](#approved-m2bbuild-r8). Reuse its existing `$r` directory, omit `New-Item` and verify all settings before launch.

```powershell
@'
open System
open System.IO
open System.Reflection
let load name =
    Assembly.LoadFrom(Path.GetFullPath("service/tests/Restaurant.Tests/bin/Debug/net10.0/" + name + ".dll"))
load "AWSSDK.Core" |> ignore
let sdk = load "AWSSDK.DynamoDBv2"
let entry = sdk.GetType("Amazon.DynamoDBv2.DocumentModel.DynamoDBEntry", true)
let convert = entry.GetMethod("op_Implicit", [|typeof<DateTime>|])
let asString = entry.GetMethod("AsString", Type.EmptyTypes)
let stamp (d:DateTime) =
    asString.Invoke(convert.Invoke(null, [|box d|]), null) :?> string
let f = DateTime(2030,1,11,8,0,0,DateTimeKind.Utc).Date
let first, last = f.AddDays(-15.0), f.AddDays(-8.0)
let lo = stamp first
let hi = stamp (last.AddDays(1.0).AddMilliseconds(-1.0))
printfn "runtime=%O culture=%s" Environment.Version Globalization.CultureInfo.CurrentCulture.Name
printfn "lower=%A upper=%A lowerVsUpper=%d" lo hi (String.CompareOrdinal(lo,hi))
for (label,d) in [("W/L",first);("V/M",last)] do
    let s = stamp d
    let a,b = String.CompareOrdinal(s,lo), String.CompareOrdinal(s,hi)
    printfn "%s encoded=%A vsLower=%d vsUpper=%d included=%b" label s a b (a >= 0 && b <= 0)
;;
#quit;;
'@ | & "$dn/dotnet.exe" "$fs/fsi.dll" --nologo --quiet --readline-
$LASTEXITCODE
```

**Expected evidence.** Expect exit 0 and complete console output. The [contract](plans/M2b.md#interfaces-and-consumers) includes W at L at midnight UTC on December 27, 2029 and V at M at midnight UTC on January 3, 2030. The upper bound is `2030-01-03T23:59:59.999Z`. The r3 hypothesis predicts that W equals the lower bound, the lower bound sorts after the upper bound and both endpoints fail the predicate. Record the observed values even if they contradict that hypothesis. This isolated probe cannot establish the historical test process's culture or prove a production scan.

No scripts on disk, generated project files, installations, downloads, credentials, HTTP requests, AWS calls, persisted data, restore, build, test replay, fix, ledger changes or review. Stop on drift, extra paths, missing output, unexpected results or interruption. Keep BUILD blocked and both manual periods unobserved. Any follow-up requires separate approval.

### Approved M2b.TEST r3

The developer approved `APPROVE M2b.TEST r3` for `restaurant_tests` only. M2b.PLAN-REVIEW r5 and [M2b.TEST-REVIEW r2](#m2btest-review-r2) passed. [M2b.BUILD r8](#m2bbuild-r8) returned 360 passes, one failure and zero skips. The current weekly period passed. `DATA-REPO-REPORTS` returned zero of two expected rows for the previous period. Neither manual scan ran.

**Scope.** Inspect the saved r8 evidence and existing source. Trace the synthetic report fixtures, key and bound encoding, inclusive comparisons, page cursors and location filters against the [M2b plan](plans/M2b.md#interfaces-and-consumers) and ledger. Report the first demonstrable discrepancy with file and line references. If the evidence is insufficient, identify the missing observation and stop.

Freeze the reference clock at `2030-01-11T08:00:00Z`. Check January 4–11, 2030 and December 27, 2029–January 3, 2030. Each period uses the UTC encoding of `Reports.date`, includes both endpoints and excludes outside rows. Each scan starts with a fresh cursor and follows continuation through an empty page. Weekly scans require strong consistency on every page and no location filter. Expect W at L and V at M. Fresh manual scans require L on every page and return W only. The scope covers the local interface and recorder.

**Files and effects.** The coordinator edits only `docs/build-progress.md`. Before handoff, add the active attempt and this approved proposal. After return, update the handoff, attempt, results and open work with actual paths, times, findings or missing evidence, and the next owner and action. Preserve earlier attempts, the r8 failure and the unobserved manual scans. The author changes zero files. No changes to tests, fixtures, production, ledger, dependencies or locks. No downloads, generated files, build, test replay, credentials, HTTP requests, AWS calls or stored effects.

```diff
@@ Session attempts before handoff
+| M2b / M2b.TEST / r3 | restaurant_tests / <UTC> / APPROVE M2b.TEST r3 | active | TEST-REVIEW r2 passed. BUILD r8 blocked at DATA-REPO-REPORTS. | Approved M2b.TEST r3 below. | Pending |
+### Approved M2b.TEST r3
+<Approved scope, baseline, paths, commands, expected observations and stop conditions.>
@@ Current handoff, Session attempts, Check results and Open work after return
+<Record actual status, timestamps, paths, checks, finding and line references or missing evidence.>
+<Preserve BUILD r8 failure and unobserved manual scans. Record the next separately proposed action and owner.>
```

**Opening baseline.** HEAD `2abc19f02fbc7a2896e330b46bc4cfbdcce8ccf8`. Zero staged paths. The six unstaged edits are `docs/build-progress.md` and fixed inputs 9, 11, 12, 13 and 14 below. The four untracked additions are inputs 15 through 18. Indexes start at zero.

- Opening progress SHA-256 `EB6A484E18DD128CE3C3564E6E20AA8D32110480A57D81B698CE614E2BBC2077`.
- Fixed 22-input SHA-256 `DF33ACF5AA9562AB5EF43E53D73897A672F107838A8BC5F71A60E27FA75FEC9C`.

The coordinator verifies the baseline before recording approval. The author verifies it at handoff and close, accepting only the approval entry and its replacement progress hash. The coordinator checks the closing inventory and progress diff. Each manifest line contains the uppercase file SHA-256, two spaces and its relative path. Join lines with LF and hash the UTF-8 bytes without a BOM or final LF.

```powershell
$files = @(
'AGENTS.md'
'.codex/agents/restaurant-tests.toml'
'.agents/skills/propose-diff/SKILL.md'
'.agents/skills/restaurant-contract/SKILL.md'
'docs/build-plan/README.md'
'docs/build-plan/api-contract.md'
'docs/build-plan/platform.md'
'docs/build-plan/acceptance.md'
'docs/plans/M2b.md'
'docs/acceptance-ledger.md'
'service/tests/Restaurant.Tests/StorageRepositoryTests.cs'
'service/tests/Restaurant.Tests/StorageMappingTests.cs'
'service/dnapp/lambdas/api-handler/APIHandler.csproj'
'service/dnapp/lambdas/api-handler/packages.lock.json'
'service/tests/Restaurant.Tests/packages.lock.json'
'service/deployment_resources.json'
'service/dnapp/lambdas/api-handler/Storage/Entities.cs'
'service/dnapp/lambdas/api-handler/Storage/RepositoryContracts.cs'
'service/dnapp/lambdas/api-handler/Storage/StorageMappings.cs'
'service/obj/m2b-r8/suite.out'
'service/obj/m2b-r8/suite.err'
'service/obj/m2b-r8/suite.status'
)
git -c safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty rev-parse HEAD
git -c safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty status --short --untracked-files=all
Get-FileHash -Algorithm SHA256 -LiteralPath docs/build-progress.md
$lines = foreach ($file in $files) { "$((Get-FileHash -LiteralPath $file -Algorithm SHA256).Hash)  $file" }
[BitConverter]::ToString([Security.Cryptography.SHA256]::Create().ComputeHash([Text.Encoding]::UTF8.GetBytes(($lines -join "`n")))).Replace('-','')
git -c safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty diff --check
git -c safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty diff -- docs/build-progress.md
```

After handoff, inspect the saved failure, contract, recorder and mapping source.

```powershell
Get-Content -Encoding UTF8 -LiteralPath $files[20,21]
Select-String -Encoding UTF8 -LiteralPath $files[19] -Pattern 'DATA-REPO-REPORTS|StorageRepositoryTests.cs|Failed!|Total tests' -Context 3,8
Select-String -Encoding UTF8 -LiteralPath $files[4..9] -Pattern 'M2b|Reports|weekly|F − 15|2029-12-27' -Context 1,3
Select-String -Encoding UTF8 -LiteralPath $files[10,11,15,16,17,18] -Pattern 'Report|DateTime|Utc|Ordinal|Scan|Cursor|Page' -Context 3,6
Get-Content -Encoding UTF8 -LiteralPath $files[10,11,16,17,18]
```

Stop on changed inputs, extra paths, inconsistent evidence, unexpected command results or interruption. BUILD remains blocked. Any fix, retry or independent review requires its own proposal and developer approval.

### Approved M2b.BUILD r8

The developer approved `APPROVE M2b.BUILD r8` for `restaurant_builder` only. M2a.REVIEW r1 and M2b.PLAN-REVIEW r5 passed. [M2b.TEST-REVIEW r2](#m2btest-review-r2) observed 273 passes and 88 expected failures from missing storage artifacts. Resume at the test lock after the [r7 locked API restore](#m2bbuild-r7) exited 0. Preserve its three logs. The reported certificate installation remains unverified. Exclude certificate inspection, generation, trust and removal, earlier process inspection, SDK warmup and a standalone API restore.

The coordinator verified HEAD `2abc19f02fbc7a2896e330b46bc4cfbdcce8ccf8` and the opening inputs by `2026-12-15T13:02:04.0435573Z`. Use `$a = 'service/dnapp/lambdas/api-handler'` and `$t = 'service/tests/Restaurant.Tests'`. Only `docs/build-progress.md`, `$a/APIHandler.csproj`, `$a/packages.lock.json` and `$t/StorageMappingTests.cs` were unstaged. Nothing was staged or untracked. The three storage tests were tracked. The manifest, `$a/Storage/` and `service/obj/m2b-r8/` were absent.

| Opening input | SHA-256 |
|---|---|
| `docs/build-progress.md` | `8439BB234F070BE84D0BBC0E6D3365198AFF28601C18E782A12DB8D4210FAB41` |
| 37 inputs in [TEST r1 inventory order](#approved-m2btest-r1) | `28C19F41B1AB1D62203D9FB37C07B01E1E64BEE91FA0303D56F20D00727B2617` |
| 36 fixed inputs excluding the test lock | `DEE7043AD2FE9457440DD9E6B818E93EF6A40D05B132F2CBEBB59DF91C86E565` |
| 29 cached archives in [BUILD r6 order](#approved-m2bbuild-r6) | `BED3255B15244E2299F6E0D5E3556C2557302D9EE553E82ADAF69C3A313B14B6` |
| `$a/APIHandler.csproj` | `89F7971B0BB2DD3FCB570601A5DF78B2BF5412CD338562D57DAFFE1E46E2F60C` |
| `$a/packages.lock.json` | `EF8978D83DE948C5D01100A0764EBD07EC0BB808298348A6802B37046C1695FF` |
| `$t/packages.lock.json` | `15D269B7EA396ADCF0272ACD1323C244CC8818A87553B83E3E03A1356F50541A` |
| `$t/StorageMappingTests.cs` | `B73C735DBC454BA6B428B8D7630C3EFEBE23E54834113462D57BF04A01F8E5E7` |
| `docs/acceptance-ledger.md` | `4BACB407BEEDC7B72828F3BD155214B2BEE0DF207E23482AEC86567EA54B520F` |

The plan, builder definition and platform skill hashes match [BUILD r5](#approved-m2bbuild-r5). Repeat the TEST r1 and [BUILD r1 supplemental inventories](#approved-m2bbuild-r1), r6 archive comparisons and r7 evidence hashes at opening, handoff and builder close. Compare the 36 fixed inputs separately. Verify each archive against its SHA-512 sidecar and metadata against the locks. Reuse `$g`, `$tests`, `$added` and `$mutable`. Use the linked Git checks, `Get-Content`, `Select-String`, `Test-Path`, `Get-FileHash` and `ConvertFrom-Json` on declared paths.

| Action | Path | Intended change |
|---|---|---|
| Regenerate | `$t/packages.lock.json` | Add only the two API SDK dependencies and their transitive records. Match API versions and hashes. Preserve the Core constraint `[4.0.0.9, 5.0.0)`. |
| Add | `service/deployment_resources.json` | Declare [13 tables and 14 table-qualified GSIs](plans/M2b.md#manifest-and-repository-inventory), ordered keys, numeric tableNumber and ALL projections. Use on-demand GuestSessions and its indexes, provisioned 1/1 elsewhere, disabled TTL and autoscaling. |
| Add | `$a/Storage/Entities.cs` | Define 13 public storage entities, typed lines and numeric enums. Preserve optional fields, sequences, awards, guest digests and exclusive history variants. |
| Add | `$a/Storage/StorageMappings.cs` | Implement public static `Encode<T>(T)` and `Decode<T>(Dictionary<string, AttributeValue>)` with explicit field names and types, numeric codes, SDK UTC encoding, date-only history, legacy defaults and explicit null feedback author. |
| Add | `$a/Storage/RepositoryContracts.cs` | Define 13 typed async interfaces, `StoragePage<T>` and dictionary-backed `StorageBindings`. Preserve full keys, case-sensitive overrides, pagination, eventual GSI reads, cross-customer line scans, conditional submission, separate notices, feedback save and edit and distinct inclusive location and strongly consistent weekly scans. |
| Edit | `docs/build-progress.md` | The coordinator records approval and results separately, preserving r1–r7. |
| Edit | `docs/acceptance-ledger.md` | The coordinator records observed local DATA results and evidence after builder close. |

The expected generated change in `apihandler.dependencies` follows.

```diff
- "Amazon.Lambda.Serialization.SystemTextJson": "[2.2.0, )"
+ "Amazon.Lambda.Serialization.SystemTextJson": "[2.2.0, )",
+ "AWSSDK.Core": "[4.0.101, )",
+ "AWSSDK.DynamoDBv2": "[4.0.1.5, )"
```

Create the isolated root once. Set and verify all process-local values in every wrapper before launching .NET. Stop before launch on a mismatch. Use ordinary sandbox permissions and the read-only local source.

```powershell
$r = Join-Path (Get-Location).Path 'service/obj/m2b-r8'
New-Item -ItemType Directory -Path $r
$env:DOTNET_CLI_HOME = Join-Path $r 'home'
$env:NUGET_PACKAGES = Join-Path $r 'packages'
$env:DOTNET_GENERATE_ASPNET_CERTIFICATE = 'false'
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$env:DOTNET_NOLOGO = '1'
$env:DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE = 'true'
```

Run from the repository root in order.

```powershell
git @g diff -- $mutable "$t/StorageMappingTests.cs"
dotnet restore service/tests/Restaurant.Tests/Restaurant.Tests.csproj --force-evaluate --no-dependencies --source C:\Users\Admin\.nuget\packages
git @g diff -- $mutable
Get-FileHash -LiteralPath ($mutable + @('service/dnapp/lambdas/reports-handler/packages.lock.json','service/dnapp/lambdas/report-sender/packages.lock.json')) -Algorithm SHA256
```

Require exit 0, only the expected test-lock graph, unchanged protected inputs and no unexpected SDK effects. Add the four production files with `apply_patch`, then run in order.

```powershell
dotnet restore service/Restaurant.slnx --locked-mode --source C:\Users\Admin\.nuget\packages
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "CaseId=DATA-MANIFEST-SET"
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --logger "console;verbosity=detailed"
git @g diff --check
git @g diff -- $mutable docs/acceptance-ledger.md docs/build-progress.md
Get-FileHash -LiteralPath ($added + $mutable) -Algorithm SHA256
```

Use the r6 hidden `Start-Process` wrapper once per .NET command with `-PassThru`, redirected `<step>.out` and `<step>.err`, and `Add-Content` for UTC request, PID, start, exit and code in `<step>.status`. Use `tests-lock`, `solution`, `build`, `probe` and `suite` under `$r`. Retain the handle before `.WaitForExit(150000)`. Poll every ten seconds and report at 60 and 120 seconds. On timeout stop only the identified r8 child and end the step. The coordinator interrupts a blocked tool request at 180 seconds from receiving its request marker. No duplicate requests or inferred exits.

Allow ignored r8 logs, CLI home and first-run markers, extracted packages, four projects' `obj/` and `bin/`, assets, generated MSBuild and runtime outputs and temporary runner artifacts. Preserve the API project and lock, both job locks and reviewed tests byte for byte. No downloads, shared cache writes, online audit, persistent environment changes, deletions, test edits, HTTP or browser changes, cloud calls, commit, push or deployment.

Expect four projects built without warnings or errors, one passing probe and 361 passed with zero failed or skipped. Reconcile 273 existing tests and 88 DATA IDs covering 28 manifest, 47 mapping and 13 repository cases. Reset synthetic records, pages and overrides per case without credentials or HTTP effects. Use UTC `2030-01-07T10:00:00Z`, feedback at `2030-01-10T13:31:00Z` and one second later, and reports at `2030-01-11T08:00:00Z`. Check both history exclusions, owner quantities, digest-only identity, saved awards, conditional outcomes, empty-page continuation, notice failure, feedback keys and both inclusive report ranges.

Recheck the baseline before recording approval. Verify the sole approval entry and relay the exact approval and replacement progress hash. Keep it fixed through builder close. Record actual paths, hashes, process evidence, warnings, exits, results by ID, discrepancies, Current handoff and Open work. For verified passes only, change local `Pending` to `Passed` and append `[BUILD r8](build-progress.md#m2bbuild-r8)` to evidence. Keep unobserved checks pending and preserve definitions, deployed results and M2a. Verify final inventory, hashes, whitespace and document diffs.

Stop on drift, missing packages, unrelated lock changes, certificate or PATH activity, an extra path, changed command or scope, interruption, timeout, missing exit or unexpected result. A fix, retry or independent review needs its own proposal and approval.

### Approved M2b.BUILD r7

The developer approved `APPROVE M2b.BUILD r7` for `restaurant_builder` only. M2a.REVIEW r1 and M2b.PLAN-REVIEW r5 passed. [M2b.TEST-REVIEW r2](#m2btest-review-r2) observed 273 passes and 88 expected failures from missing storage artifacts. Preserve the [r1 API changes](#m2bbuild-r1) and the reviewed tests. Earlier restore exits remain unknown. [BUILD r6](#m2bbuild-r6) stopped before launch when Windows denied the process query.

The coordinator verified HEAD `2abc19f02fbc7a2896e330b46bc4cfbdcce8ccf8` and the opening inputs by `2026-12-15T12:50:09.7638105Z`. Use `$a = 'service/dnapp/lambdas/api-handler'` and `$t = 'service/tests/Restaurant.Tests'`. Only `docs/build-progress.md`, `$a/APIHandler.csproj`, `$a/packages.lock.json` and `$t/StorageMappingTests.cs` were unstaged. Nothing was staged or untracked. All three storage tests were tracked. The manifest, `$a/Storage/` and `service/obj/m2b-r7/` were absent.

| Opening input | SHA-256 |
|---|---|
| `docs/build-progress.md` | `BFD3A46CFCF22113FD07609ECA5C693B441C19D698CBB6FFC0BC6DF3F203570E` |
| 37 inputs in [TEST r1 inventory order](#approved-m2btest-r1) | `28C19F41B1AB1D62203D9FB37C07B01E1E64BEE91FA0303D56F20D00727B2617` |
| 36 fixed inputs excluding the test lock | `DEE7043AD2FE9457440DD9E6B818E93EF6A40D05B132F2CBEBB59DF91C86E565` |
| 29 cached archives in [BUILD r6 order](#approved-m2bbuild-r6) | `BED3255B15244E2299F6E0D5E3556C2557302D9EE553E82ADAF69C3A313B14B6` |

The other individual hashes match [BUILD r5](#approved-m2bbuild-r5). Verify each archive against its SHA-512 sidecar and each metadata content hash against the locks. Repeat the TEST r1 and [BUILD r1 supplemental inventories](#approved-m2bbuild-r1) at opening, handoff and close. Check the 36 fixed inputs separately. Reuse `$g`, `$tests`, `$added` and `$mutable`.

Check the start times of running .NET processes first.

```powershell
Get-Process -ErrorAction Stop |
  Where-Object ProcessName -eq 'dotnet' |
  Select-Object Id, StartTime
```

Exclude processes started before the first approval at `2026-12-15T09:10:59.7921758Z` UTC. If any candidate remains or a start time is unavailable, request separate tool permission for one read-only query outside the sandbox.

```powershell
Get-CimInstance -ClassName Win32_Process -Filter "Name='dotnet.exe'" -Property ProcessId,CreationDate,CommandLine -OperationTimeoutSec 15 -ErrorAction Stop
```

Inspect command lines only in memory. Report only relevant PIDs, UTC starts and classifications. Exclude clearly unrelated commands and exited candidates. Stop on an active earlier API restore, unresolved candidate, denial or failed query. Never terminate an earlier process. A clear inventory permits a fresh locked API restore. It cannot establish earlier exits.

| Action | Path | Intended change |
|---|---|---|
| Regenerate | `$t/packages.lock.json` | Add only the two API SDK dependencies and their transitive records. Match API versions and hashes and retain the Core constraint `[4.0.0.9, 5.0.0)`. |
| Add | `service/deployment_resources.json` | Declare [13 tables and 14 table-qualified GSIs](plans/M2b.md#manifest-and-repository-inventory), ordered keys, numeric tableNumber and ALL projections. Use on-demand GuestSessions and its indexes, provisioned 1/1 elsewhere, disabled TTL and autoscaling. |
| Add | `$a/Storage/Entities.cs` | Define 13 public entities, typed lines, numeric enums, optional fields, sequences, saved awards, guest digests and exclusive history variants. |
| Add | `$a/Storage/StorageMappings.cs` | Implement static `Encode<T>` and `Decode<T>` with explicit attribute names and types, numeric codes, SDK UTC encoding, date-only history, legacy defaults and explicit null feedback author. |
| Add | `$a/Storage/RepositoryContracts.cs` | Define 13 typed async interfaces, `StoragePage<T>` and `StorageBindings`. Preserve full keys, case-sensitive overrides, cursor and consistency contracts, cross-customer line scans, conditional submission, separate notices, feedback save and edit and distinct manual and weekly report scans. |
| Edit | `docs/build-progress.md` | The coordinator records approval and results separately, preserving r1–r6. |
| Edit | `docs/acceptance-ledger.md` | The coordinator records observed local DATA results and evidence after builder close. |

The expected generated change in `apihandler.dependencies` follows.

```diff
- "Amazon.Lambda.Serialization.SystemTextJson": "[2.2.0, )"
+ "Amazon.Lambda.Serialization.SystemTextJson": "[2.2.0, )",
+ "AWSSDK.Core": "[4.0.101, )",
+ "AWSSDK.DynamoDBv2": "[4.0.1.5, )"
```

Reuse the [r6 archive checks, local source, process wrapper, output groups and Git/hash commands](#approved-m2bbuild-r6) with `m2b-r7` replacing `m2b-r6` and the process check above replacing the r6 query. Create ignored `service/obj/m2b-r7/` with `New-Item -ItemType Directory`. Set process-local `DOTNET_CLI_HOME` and `NUGET_PACKAGES` to absolute `home` and `packages` subdirectories there. Run each .NET command once under ordinary sandbox permissions.

```powershell
git @g diff -- $mutable "$t/StorageMappingTests.cs"
dotnet restore service/dnapp/lambdas/api-handler/APIHandler.csproj --locked-mode --force --no-dependencies --source C:\Users\Admin\.nuget\packages
Get-FileHash -LiteralPath $mutable -Algorithm SHA256
```

Require exit 0 and unchanged hashes of the API project, API lock and test lock before continuing.

```powershell
dotnet restore service/tests/Restaurant.Tests/Restaurant.Tests.csproj --force-evaluate --no-dependencies --source C:\Users\Admin\.nuget\packages
git @g diff -- $mutable
Get-FileHash -LiteralPath ($mutable + @('service/dnapp/lambdas/reports-handler/packages.lock.json','service/dnapp/lambdas/report-sender/packages.lock.json')) -Algorithm SHA256
```

Require only the expected test-lock graph. Add the four production files with `apply_patch`, then run in order.

```powershell
dotnet restore service/Restaurant.slnx --locked-mode --source C:\Users\Admin\.nuget\packages
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "CaseId=DATA-MANIFEST-SET"
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --logger "console;verbosity=detailed"
git @g diff --check
git @g diff -- $mutable docs/acceptance-ledger.md docs/build-progress.md
Get-FileHash -LiteralPath ($added + $mutable) -Algorithm SHA256
```

Record UTC request, PID, start, exit and code in `<step>.status` with `<step>.out` and `<step>.err` for `api`, `tests-lock`, `solution`, `build`, `probe` and `suite`. Retain the hidden child handle before `.WaitForExit(150000)`. Poll every ten seconds and report at 60 and 120 seconds. On timeout stop only the identified r7 child and end the step. The coordinator interrupts a blocked tool request at 180 seconds from receipt of its marker, including any permission wait. No duplicate requests or inferred exits.

Expect four projects built without warnings or errors, one passing probe and 361 passed with zero failed or skipped. Reconcile 273 existing tests and 88 DATA IDs covering 28 manifest, 47 mapping and 13 repository cases. Use the [reviewed clocks and isolated fixtures](plans/M2b.md#record-fixtures-and-mapping-checks). Check both history exclusions, owner quantities, digest-only identity, saved awards, empty-page continuation, conditional write outcomes, notice failure, feedback keys and both inclusive report ranges.

Allow the named ignored r7 files, extracted packages, CLI home, project `obj/` and `bin/`, generated MSBuild and runtime outputs and temporary runner artifacts. Preserve the API project and lock, both job locks and reviewed tests byte for byte. No downloads, shared cache writes, online audit, deletion, test edits, HTTP or browser changes, cloud calls, commit, push or deployment.

Recheck the baseline before recording approval. Verify the sole approval entry and relay the exact approval and replacement progress hash. Keep it fixed through builder close. Record actual paths, hashes, process evidence, exits, warnings, results by ID, discrepancies, Current handoff and Open work. For verified passes only, change local `Pending` to `Passed` and append `[BUILD r7](build-progress.md#m2bbuild-r7)` to evidence. Keep unobserved checks pending and preserve definitions, deployed results and M2a. Verify final inventory, hashes, whitespace and document diffs.

Stop on drift, extra paths, missing packages, unrelated lock changes, changed command or scope, interruption, timeout, missing exit or unexpected result. Fixes, retries and independent review need separate proposals and approvals.

### Approved M2b.BUILD r6

The developer approved `APPROVE M2b.BUILD r6` for `restaurant_builder` only. M2a.REVIEW r1 and M2b.PLAN-REVIEW r5 passed. [M2b.TEST-REVIEW r2](#m2btest-review-r2) observed 273 passes and 88 expected failures. Preserve the [r1 API changes](#m2bbuild-r1). The r2–r5 restore outcomes remain unknown. An existing assets file cannot prove completion.

At `2026-12-15T12:42:02.1985103Z` the coordinator verified HEAD `2abc19f02fbc7a2896e330b46bc4cfbdcce8ccf8`. Use `$a = 'service/dnapp/lambdas/api-handler'` and `$t = 'service/tests/Restaurant.Tests'`. Only `docs/build-progress.md`, `$a/APIHandler.csproj`, `$a/packages.lock.json` and `$t/StorageMappingTests.cs` were unstaged. Nothing was staged or untracked. All three storage tests were tracked. The manifest, `$a/Storage/` and `service/obj/m2b-r6/` were absent.

| Opening input | SHA-256 |
|---|---|
| `docs/build-progress.md` | `220CBEB3BCD3B1EF573CAFE877B026FDF0C67365DE140B3EAF475701A1902811` |
| 37 inputs in [TEST r1 inventory order](#approved-m2btest-r1) | `28C19F41B1AB1D62203D9FB37C07B01E1E64BEE91FA0303D56F20D00727B2617` |
| 36 fixed inputs excluding `$t/packages.lock.json` | `DEE7043AD2FE9457440DD9E6B818E93EF6A40D05B132F2CBEBB59DF91C86E565` |
| 29 cached archives, sorted unique uppercase SHA-512, two spaces and lowercase id/version rows, UTF-8 with final LF | `BED3255B15244E2299F6E0D5E3556C2557302D9EE553E82ADAF69C3A313B14B6` |

All other individual opening hashes match [BUILD r5](#approved-m2bbuild-r5). Verify each archive against its SHA-512 sidecar and each metadata content hash against the respective lock. Repeat the TEST r1 and [BUILD r1 supplemental inventories](#approved-m2bbuild-r1) at opening, handoff and close. Reuse `$g`, `$tests`, `$added` and `$mutable`. Compare the 36 fixed inputs separately. Use `Get-Content` and `Select-String` on declared inputs and additions.

| Action | Path | Intended change |
|---|---|---|
| Regenerate | `$t/packages.lock.json` | Add only the two SDK dependencies in the hunk below and their transitive records. Match API versions and content hashes and preserve the Core constraint `[4.0.0.9, 5.0.0)`. |
| Add | `service/deployment_resources.json` | Declare [13 tables and 14 table-qualified GSIs](plans/M2b.md#manifest-and-repository-inventory), ordered keys, numeric tableNumber and ALL projections. Use on-demand GuestSessions and its indexes, provisioned 1/1 elsewhere, disabled TTL and autoscaling. |
| Add | `$a/Storage/Entities.cs` | Define 13 public storage entities, nested lines, numeric enums, optional fields, sequences, saved awards, guest digests and exclusive history variants. |
| Add | `$a/Storage/StorageMappings.cs` | Implement public static `Encode<T>(T)` and `Decode<T>(Dictionary<string, AttributeValue>)` with explicit types and names, numeric codes, SDK UTC timestamps, date-only history, legacy defaults and explicit null feedback author. |
| Add | `$a/Storage/RepositoryContracts.cs` | Define 13 typed async interfaces, `StoragePage<T>` and dictionary-backed `StorageBindings`. Preserve complete keys, argument names, cursors, eventual GSI reads and case-sensitive bindings. Include cross-customer dish-line scans, conditional submission, separate notices, feedback save and edit and separate inclusive manual and strongly consistent weekly scans. No concrete AWS operations. |
| Edit | `docs/build-progress.md` | The coordinator records approval and results separately. |
| Edit | `docs/acceptance-ledger.md` | The coordinator updates observed local DATA results and evidence after builder close. |

The expected generated change in `apihandler.dependencies` follows.

```diff
- "Amazon.Lambda.Serialization.SystemTextJson": "[2.2.0, )"
+ "Amazon.Lambda.Serialization.SystemTextJson": "[2.2.0, )",
+ "AWSSDK.Core": "[4.0.101, )",
+ "AWSSDK.DynamoDBv2": "[4.0.1.5, )"
```

Check `Get-Process -Name dotnet -ErrorAction SilentlyContinue` and, for active candidates, `Get-CimInstance Win32_Process -Filter "Name='dotnet.exe'"` for matching earlier restores. Report only relevant PIDs and start times. Stop on an active or unresolved prior restore. Recheck the archives from the four locks with `ConvertFrom-Json` and `Get-FileHash`.

Use the read-only local source `C:\Users\Admin\.nuget\packages` under ordinary sandbox permissions. Create ignored `service/obj/m2b-r6/` with `New-Item -ItemType Directory`. Set process-local `DOTNET_CLI_HOME` and `NUGET_PACKAGES` to absolute `home` and `packages` subdirectories there. No downloads, shared cache changes or fresh online advisory check are planned.

Launch each .NET command once from the repository root using `Start-Process -FilePath dotnet.exe -ArgumentList <arguments> -WindowStyle Hidden -PassThru -RedirectStandardOutput <step>.out -RedirectStandardError <step>.err`. Use `api`, `tests-lock`, `solution`, `build`, `probe` and `suite` under the ignored directory. Record UTC request, returned PID, start time, exit time and code in `<step>.status` with `Add-Content`. Use `.WaitForExit(150000)`. The coordinator can inspect the files with `Test-Path` and `Get-Content`. Report handles, outputs and exits as available. Poll every ten seconds and report at 60 and 120 seconds. On timeout stop only the identified child with `Stop-Process -Id <PID>`, record its state and stop the step. At 180 seconds from the coordinator's receipt of each request marker interrupt any blocked tool request. Missing PID or exit evidence remains unknown. No duplicate submission.

```powershell
git @g diff -- $mutable "$t/StorageMappingTests.cs"
dotnet restore service/dnapp/lambdas/api-handler/APIHandler.csproj --locked-mode --force --no-dependencies --source C:\Users\Admin\.nuget\packages
Get-FileHash -LiteralPath $mutable -Algorithm SHA256
```

Require exit 0 and unchanged hashes of the API project, API lock and test lock before continuing.

```powershell
dotnet restore service/tests/Restaurant.Tests/Restaurant.Tests.csproj --force-evaluate --no-dependencies --source C:\Users\Admin\.nuget\packages
git @g diff -- $mutable
Get-FileHash -LiteralPath ($mutable + @('service/dnapp/lambdas/reports-handler/packages.lock.json','service/dnapp/lambdas/report-sender/packages.lock.json')) -Algorithm SHA256
```

Require only the expected test-lock graph. Add the four production files with `apply_patch`, then run in order.

```powershell
dotnet restore service/Restaurant.slnx --locked-mode --source C:\Users\Admin\.nuget\packages
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "CaseId=DATA-MANIFEST-SET"
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --logger "console;verbosity=detailed"
git @g diff --check
git @g diff -- $mutable docs/acceptance-ledger.md docs/build-progress.md
Get-FileHash -LiteralPath ($added + $mutable) -Algorithm SHA256
```

Expect four projects built without warnings or errors, one passing probe and 361 passed with zero failed or skipped. Reconcile 273 existing tests and 88 DATA IDs covering 28 manifest, 47 mapping and 13 repository cases. Use the reviewed isolated fixtures, [fixed UTC clocks](plans/M2b.md#record-fixtures-and-mapping-checks) and fresh recorders. Check both corrected history exclusions, owner quantities, digest-only guest identity, saved awards, empty-page continuation, conditional write outcomes, notice failure, feedback keys and both inclusive report ranges.

Allow the named ignored r6 outputs, extracted packages, SDK home, the four projects' ignored `obj/` and `bin/`, assets, generated MSBuild files, DLLs, PDBs, runtime files and temporary runner artifacts. Preserve API project and lock, both job locks and reviewed tests byte for byte. No authored test, plan, HTTP, browser, AWS, deployment, commit, push or deletion work.

Recheck the baseline before recording approval. Verify the sole approval entry and relay the exact approval and replacement progress hash. Keep it fixed through builder close. Preserve r1–r5. Record actual paths, hashes, process evidence, exits, warnings, results by ID, discrepancies, Current handoff and Open work. After close update only observed local DATA results, changing Pending to Passed on verified passes and appending `[BUILD r6](build-progress.md#m2bbuild-r6)` to evidence. Keep unobserved checks pending. Preserve definitions, deployed results and M2a. Verify final status, hashes, whitespace and document diffs.

Stop on drift, extra paths, missing packages, unrelated lock changes, changed command or scope, interruption, timeout, missing exit or unexpected result. Any fix, retry or independent review needs a separate proposal and approval.

### Approved M2b.BUILD r5

The developer approved `APPROVE M2b.BUILD r5` for `restaurant_builder` only. M2a.REVIEW r1 and M2b.PLAN-REVIEW r5 passed. [M2b.TEST-REVIEW r2](#m2btest-review-r2) observed 273 passes and 88 expected failures. Preserve the [r1 API changes](#m2bbuild-r1). Attempts [r2](#m2bbuild-r2) through [r4](#m2bbuild-r4) left the API restore unconfirmed. Verify the API lock before refreshing the test lock.

At `2026-12-15T12:29:37.7774778Z` the coordinator verified HEAD `2abc19f02fbc7a2896e330b46bc4cfbdcce8ccf8`. Only the four paths marked unstaged below were dirty. No paths were staged or untracked. The manifest and API `Storage/` directory were absent. All three storage tests were tracked. Use `$a = 'service/dnapp/lambdas/api-handler'` and `$t = 'service/tests/Restaurant.Tests'`.

| Opening input | SHA-256 |
|---|---|
| 37 inputs in [M2b.TEST r1 inventory](#approved-m2btest-r1) order, UTF-8 with LF | `28C19F41B1AB1D62203D9FB37C07B01E1E64BEE91FA0303D56F20D00727B2617` |
| 36 fixed inputs excluding only `$t/packages.lock.json` | `DEE7043AD2FE9457440DD9E6B818E93EF6A40D05B132F2CBEBB59DF91C86E565` |
| `docs/build-progress.md` (unstaged) | `8EB2B0F699055F753BD2100EAC53149F867E32AA723DD6F72EDB1F52EB4BFA88` |
| `$a/APIHandler.csproj` (unstaged) | `89F7971B0BB2DD3FCB570601A5DF78B2BF5412CD338562D57DAFFE1E46E2F60C` |
| `$a/packages.lock.json` (unstaged) | `EF8978D83DE948C5D01100A0764EBD07EC0BB808298348A6802B37046C1695FF` |
| `$t/StorageMappingTests.cs` (unstaged) | `B73C735DBC454BA6B428B8D7630C3EFEBE23E54834113462D57BF04A01F8E5E7` |
| `$t/packages.lock.json` | `15D269B7EA396ADCF0272ACD1323C244CC8818A87553B83E3E03A1356F50541A` |
| `docs/plans/M2b.md` | `69E09118CEC9E0D6FF489686D4D0A2D77AE4539E6AE3DB59047AB33E6238848C` |
| `docs/acceptance-ledger.md` | `4BACB407BEEDC7B72828F3BD155214B2BEE0DF207E23482AEC86567EA54B520F` |
| `.codex/agents/restaurant-builder.toml` | `D494EE75DB04E6BBB36C87B875BFF7B928B4BDD7CD3357BDD018FE01E93F9E37` |
| `.agents/skills/restaurant-platform-proof/SKILL.md` | `443AA4AB5C6E645B9CAFFA296BB26A00C5FA7DE2B5DA941AA577A7E08F98C1BF` |

Preserve the API project, API lock, both job locks and reviewed test edit byte for byte. Use `apply_patch` for manual additions.

| Action | Path | Intended change |
|---|---|---|
| Regenerate | `$t/packages.lock.json` | Add only the API project's two SDK dependencies and their transitive records. Match API versions, content hashes and DynamoDBv2's Core constraint `[4.0.0.9, 5.0.0)`. |
| Add | `service/deployment_resources.json` | Declare [13 Syndicate tables and 14 table-qualified GSIs](plans/M2b.md#manifest-and-repository-inventory). Use ordered keys, numeric tableNumber, ALL projections, on-demand GuestSessions and its indexes, provisioned 1/1 elsewhere, and disabled TTL and autoscaling. |
| Add | `$a/Storage/Entities.cs` | Public APIHandler.Storage entities for each table, nested dish lines and numeric enums. Preserve optional fields, sequences, award strings, guest digests and exclusive history fields. |
| Add | `$a/Storage/StorageMappings.cs` | Public `Encode<T>(T)` and `Decode<T>(Dictionary<string, AttributeValue>)` with explicit field names and types, numeric codes, SDK UTC encoding, date-only history, legacy defaults and explicit null feedback author. |
| Add | `$a/Storage/RepositoryContracts.cs` | Define 13 typed async interfaces, `StoragePage<T>` and dictionary-backed `StorageBindings`. Match keys, argument names, cursors, consistency defaults, literal indexes and case-sensitive API, worker and sender bindings. Include cross-customer line scans, conditional submission, separate notices, feedback save and edit and separate inclusive manual and weekly scans. No concrete AWS operations. |
| Edit | `docs/build-progress.md` | The coordinator records approval and results separately. |
| Edit | `docs/acceptance-ledger.md` | The coordinator records observed local DATA results and evidence after builder close. |

Expected generated hunk in `apihandler.dependencies` follows.

```diff
- "Amazon.Lambda.Serialization.SystemTextJson": "[2.2.0, )"
+ "Amazon.Lambda.Serialization.SystemTextJson": "[2.2.0, )",
+ "AWSSDK.Core": "[4.0.101, )",
+ "AWSSDK.DynamoDBv2": "[4.0.1.5, )"
```

Repeat the linked inventory and [BUILD r1 supplemental inventory](#approved-m2bbuild-r1) at opening, handoff and builder close. Filter out only the test lock for the 36 fixed rows. Reuse `$g`, `$tests`, `$added` and `$mutable`. Use `Get-Content -Encoding UTF8 -LiteralPath` and `Select-String -LiteralPath` on declared inputs and additions.

Run each .NET command separately from the repository root. Immediately before each request, the builder sends the coordinator the command name and a UTC start marker. The coordinator times the 180-second request limit from receipt, including preparation, permissions and tool waits. The marker alone establishes only the waiting period.

Request elevated SDK and NuGet access separately for each command with a terminal session, ten-second command yields and a one-second outer yield. Omit the preliminary `yield_control()` call. Invoke `tools.exec_command` directly, capture the invocation time and emit it as soon as the pending promise is available, before awaiting the result. Report cell and session IDs, output and exit promptly. Track submission, permission and process startup separately.

Poll available handles at intervals of at most ten seconds. Report known state at 60 and 120 seconds. At the deadline cancel a pending cell and send Ctrl+C only to an identified terminal session. The coordinator may interrupt a blocked builder at that deadline. Record missing dispatch or exit evidence as unknown. Do not duplicate or retry a command.

```powershell
git @g diff -- $mutable "$t/StorageMappingTests.cs"
dotnet restore service/dnapp/lambdas/api-handler/APIHandler.csproj --locked-mode --force --no-dependencies
Get-FileHash -LiteralPath $mutable -Algorithm SHA256
```

Require exit 0 and unchanged hashes for all three files before refreshing the test lock.

```powershell
dotnet restore service/tests/Restaurant.Tests/Restaurant.Tests.csproj --force-evaluate --no-dependencies
git @g diff -- $mutable
Get-FileHash -LiteralPath ($mutable + @('service/dnapp/lambdas/reports-handler/packages.lock.json','service/dnapp/lambdas/report-sender/packages.lock.json')) -Algorithm SHA256
```

Require zero exits, unchanged API files and job locks and only the expected test-lock graph. Then author the four additions and run the following checks.

```powershell
dotnet restore service/Restaurant.slnx --locked-mode
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "CaseId=DATA-MANIFEST-SET"
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --logger "console;verbosity=detailed"
git @g diff --check
git @g diff -- $mutable docs/acceptance-ledger.md docs/build-progress.md
Get-FileHash -LiteralPath ($added + $mutable) -Algorithm SHA256
```

Expect four projects built without warnings or errors, one passing probe and 361 passed with zero failed or skipped. Reconcile detailed output with 273 existing tests and 88 distinct DATA IDs covering 28 manifest, 47 mapping and 13 repository cases. Verify both corrected history exclusions, owner quantities, digest-only identity, saved awards, UTC times, pagination through empty pages, conditional success and preservation on failure, notice errors, feedback keys and both inclusive report ranges. Manual scans retain L and weekly scans require strong consistency across all locations on every page. Use existing isolated fixtures, fresh recorders and [fixed clocks](plans/M2b.md#record-fixtures-and-mapping-checks).

NuGet may download pinned packages, transitive dependencies and metadata. Allow package and HTTP caches, ignored `obj/` and `bin/` outputs in the four projects, assets, generated MSBuild files, DLLs, PDBs, runtime files and temporary runner artifacts. No deletes, authored test or plan edits, job changes, HTTP or browser changes, cloud reads, AWS account or region, resource or data changes, mail, commit, push or deployment.

Only the coordinator edits this log twice. Check the baseline before recording approval. Verify the sole approval entry and relay the exact approval and replacement progress hash. Keep it fixed through builder close. Preserve r1–r4 and record actual paths, hashes, exits, request markers, dispatch, wait and session evidence, warnings, outputs, evidence by ID, discrepancies, Current handoff and Open work. After builder close edit only observed DATA local results and evidence in `docs/acceptance-ledger.md`. Change Pending to Passed on verified passes and append `[BUILD r5](build-progress.md#m2bbuild-r5)` to evidence. Preserve definitions, deployed columns and M2a. Leave unobserved checks pending. Verify final status, hashes, whitespace and both document diffs.

Stop on changed inputs beyond the declared handoff, extra paths, unrelated lock changes, changed command or scope, interruption, timeout, missing exit or unexpected result. Report evidence through the stop. Fixes, retries and independent M2b.REVIEW r1 each require a separate proposal and approval.


### Approved M2b.BUILD r4

The developer approved `APPROVE M2b.BUILD r4` for `restaurant_builder` only. M2a.REVIEW r1 and M2b.PLAN-REVIEW r5 passed. [M2b.TEST-REVIEW r2](#m2btest-review-r2) observed 273 passes and 88 expected failures. Preserve the [r1 API changes](#m2bbuild-r1). Neither [r2](#m2bbuild-r2) nor [r3](#m2bbuild-r3) confirmed restore startup or completion. Verify the API lock before refreshing the test lock.

At `2026-12-15T12:17:36.0512667Z` the coordinator verified HEAD `2abc19f02fbc7a2896e330b46bc4cfbdcce8ccf8`. Only the four paths marked unstaged below were dirty. No paths were staged or untracked. The manifest and API `Storage/` directory were absent. All three storage tests were tracked. Use `$a = 'service/dnapp/lambdas/api-handler'` and `$t = 'service/tests/Restaurant.Tests'`.

| Opening input | SHA-256 |
|---|---|
| 37 inputs in [M2b.TEST r1 inventory](#approved-m2btest-r1) order, UTF-8 with LF | `28C19F41B1AB1D62203D9FB37C07B01E1E64BEE91FA0303D56F20D00727B2617` |
| 36 fixed inputs excluding only `$t/packages.lock.json` | `DEE7043AD2FE9457440DD9E6B818E93EF6A40D05B132F2CBEBB59DF91C86E565` |
| `docs/build-progress.md` (unstaged) | `43D39CE484A40D684E6603A6BDBE26F78CFD2DA5E40D57C3D02B44F21EC0B77B` |
| `$a/APIHandler.csproj` (unstaged) | `89F7971B0BB2DD3FCB570601A5DF78B2BF5412CD338562D57DAFFE1E46E2F60C` |
| `$a/packages.lock.json` (unstaged) | `EF8978D83DE948C5D01100A0764EBD07EC0BB808298348A6802B37046C1695FF` |
| `$t/StorageMappingTests.cs` (unstaged) | `B73C735DBC454BA6B428B8D7630C3EFEBE23E54834113462D57BF04A01F8E5E7` |
| `$t/packages.lock.json` | `15D269B7EA396ADCF0272ACD1323C244CC8818A87553B83E3E03A1356F50541A` |
| `docs/plans/M2b.md` | `69E09118CEC9E0D6FF489686D4D0A2D77AE4539E6AE3DB59047AB33E6238848C` |
| `docs/acceptance-ledger.md` | `4BACB407BEEDC7B72828F3BD155214B2BEE0DF207E23482AEC86567EA54B520F` |
| `.codex/agents/restaurant-builder.toml` | `D494EE75DB04E6BBB36C87B875BFF7B928B4BDD7CD3357BDD018FE01E93F9E37` |
| `.agents/skills/restaurant-platform-proof/SKILL.md` | `443AA4AB5C6E645B9CAFFA296BB26A00C5FA7DE2B5DA941AA577A7E08F98C1BF` |

Preserve the API project, API lock, both job locks and reviewed test edit byte for byte. Use `apply_patch` for manual additions.

| Action | Path | Intended change |
|---|---|---|
| Regenerate | `$t/packages.lock.json` | Add only the API project's two SDK dependencies and their transitive records. Match API versions, content hashes and DynamoDBv2's Core constraint `[4.0.0.9, 5.0.0)`. |
| Add | `service/deployment_resources.json` | Declare [13 Syndicate tables and 14 table-qualified GSIs](plans/M2b.md#manifest-and-repository-inventory). Use ordered keys, numeric tableNumber, ALL projections, on-demand GuestSessions and its indexes, provisioned 1/1 elsewhere, and disabled TTL and autoscaling. |
| Add | `$a/Storage/Entities.cs` | Public APIHandler.Storage entities for each table, nested dish lines and numeric enums. Preserve optional fields, sequences, award strings, guest digests and exclusive history fields. |
| Add | `$a/Storage/StorageMappings.cs` | Public `Encode<T>(T)` and `Decode<T>(Dictionary<string, AttributeValue>)` with explicit field names and types, numeric codes, SDK UTC encoding, date-only history, legacy defaults and explicit null feedback author. |
| Add | `$a/Storage/RepositoryContracts.cs` | Define 13 typed async interfaces, `StoragePage<T>` and dictionary-backed `StorageBindings`. Match keys, argument names, cursors, consistency defaults, literal indexes and case-sensitive API, worker and sender bindings. Include cross-customer line scans, conditional submission, separate notices, feedback save and edit and separate inclusive manual and weekly scans. No concrete AWS operations. |

Expected generated hunk in `apihandler.dependencies` follows.

```diff
- "Amazon.Lambda.Serialization.SystemTextJson": "[2.2.0, )"
+ "Amazon.Lambda.Serialization.SystemTextJson": "[2.2.0, )",
+ "AWSSDK.Core": "[4.0.101, )",
+ "AWSSDK.DynamoDBv2": "[4.0.1.5, )"
```

Repeat the linked inventory and [BUILD r1 supplemental inventory](#approved-m2bbuild-r1) at opening, handoff and builder close. Filter out only the test lock for the 36 fixed rows. Reuse `$g`, `$tests`, `$added` and `$mutable`. Use `Get-Content -Encoding UTF8 -LiteralPath` and `Select-String -LiteralPath` on declared inputs and additions.

Run each .NET command separately from the repository root. Request elevated SDK and NuGet access once per command with a terminal session and 10-second command yields. Before each request use `await yield_control()` to yield the outer cell for its ID before the permission prompt. Record and communicate the UTC dispatch time at the `tools.exec_command` call. Keep announcement and setup times separate.

Start the 180-second limit at dispatch, including permission and tool waits. Poll the cell and then any returned session at intervals of at most 10 seconds within the time remaining. Report known state at 60 and 120 seconds. If permission handling blocks polling, the coordinator monitors independently using dispatch evidence. If only a time observed after dispatch is available, wait at least 180 seconds from that observation before interrupting. Never use the earlier announcement to interrupt. If neither dispatch evidence nor a pollable cell is available, report the limitation and leave timing unknown until the tool returns or the developer interrupts.

At timeout terminate a pending cell and send Ctrl+C only to an identified terminal session. If control is blocked, the coordinator may interrupt the builder once the elapsed limit is established. Record actual duration and exit evidence. Cancellation alone leaves process state unknown. Without a confirmed exit leave the result pending. Do not duplicate or retry a command.

```powershell
git @g diff -- $mutable "$t/StorageMappingTests.cs"
dotnet restore service/dnapp/lambdas/api-handler/APIHandler.csproj --locked-mode --force --no-dependencies
Get-FileHash -LiteralPath $mutable -Algorithm SHA256
```

Require exit 0 and unchanged hashes for all three files before refreshing the test lock.

```powershell
dotnet restore service/tests/Restaurant.Tests/Restaurant.Tests.csproj --force-evaluate --no-dependencies
git @g diff -- $mutable
Get-FileHash -LiteralPath ($mutable + @('service/dnapp/lambdas/reports-handler/packages.lock.json','service/dnapp/lambdas/report-sender/packages.lock.json')) -Algorithm SHA256
```

Require zero exits, unchanged API files and job locks and only the expected test-lock graph. Then author the four additions and run the following checks.

```powershell
dotnet restore service/Restaurant.slnx --locked-mode
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "CaseId=DATA-MANIFEST-SET"
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --logger "console;verbosity=detailed"
git @g diff --check
git @g diff -- $mutable docs/acceptance-ledger.md docs/build-progress.md
Get-FileHash -LiteralPath ($added + $mutable) -Algorithm SHA256
```

Expect four projects built without warnings or errors, one passing probe and 361 passed with zero failed or skipped. Reconcile detailed output with 273 existing tests and 88 distinct DATA IDs covering 28 manifest, 47 mapping and 13 repository cases. Verify both corrected history exclusions, owner quantities, digest-only identity, saved awards, UTC times, pagination through empty pages, conditional success and preservation on failure, notice errors, feedback keys and both inclusive report ranges. Manual scans retain L and weekly scans require strong consistency across all locations on every page. Use existing isolated fixtures, fresh recorders and [fixed clocks](plans/M2b.md#record-fixtures-and-mapping-checks).

NuGet may download pinned packages, transitive dependencies and metadata. Allow package and HTTP caches, ignored `obj/` and `bin/` outputs in the four projects, assets, generated MSBuild files, DLLs, PDBs, runtime files and temporary runner artifacts. No deletes, authored test or plan edits, job changes, HTTP or browser changes, cloud reads, AWS account or region, resource or data changes, mail, commit, push or deployment.

Only the coordinator edits this log twice. Check the baseline before recording approval. Verify the sole approval entry and relay the exact approval and replacement progress hash. Keep it fixed through builder close. Preserve r1–r3 and record actual paths, hashes, exits, dispatch, wait and session evidence, warnings, outputs, evidence by ID, discrepancies, Current handoff and Open work. After builder close edit only observed DATA local results and evidence in `docs/acceptance-ledger.md`. Change Pending to Passed on verified passes and append `[BUILD r4](build-progress.md#m2bbuild-r4)` to evidence. Preserve definitions, deployed columns and M2a. Leave unobserved checks pending. Verify final status, hashes, whitespace and both document diffs.

Stop on changed inputs beyond the declared handoff, extra paths, unrelated lock changes, changed command or scope, interruption, timeout, missing exit or unexpected result. Report evidence through the stop. Fixes, retries and independent M2b.REVIEW r1 each require a separate proposal and approval.

### Approved M2b.BUILD r3

The developer approved `APPROVE M2b.BUILD r3` for `restaurant_builder` only. M2a.REVIEW r1 and M2b.PLAN-REVIEW r5 passed. [M2b.TEST-REVIEW r2](#m2btest-review-r2) observed 273 passes and 88 expected failures. [M2b.BUILD r1](#m2bbuild-r1) left the API project and lock changes in place without a confirmed restore exit. [M2b.BUILD r2](#m2bbuild-r2) returned no session ID, output or exit code. Process startup remains unknown. Verify the API lock before refreshing the test lock.

At `2026-12-15T12:06:59.3557163Z` the coordinator verified HEAD `2abc19f02fbc7a2896e330b46bc4cfbdcce8ccf8`. Only the four paths marked unstaged below were dirty. No paths were staged or untracked. The manifest and API `Storage/` directory were absent. All three storage tests were tracked. Use `$a = 'service/dnapp/lambdas/api-handler'` and `$t = 'service/tests/Restaurant.Tests'`.

| Opening input | SHA-256 |
|---|---|
| 37 inputs in [M2b.TEST r1 inventory](#approved-m2btest-r1) order, UTF-8 with LF | `28C19F41B1AB1D62203D9FB37C07B01E1E64BEE91FA0303D56F20D00727B2617` |
| 36 fixed inputs excluding only `$t/packages.lock.json` | `DEE7043AD2FE9457440DD9E6B818E93EF6A40D05B132F2CBEBB59DF91C86E565` |
| `docs/build-progress.md` (unstaged) | `F5B297E975F4B00184C82759DCB9F27A957CFAD74D6806C705CAB74C7324BE46` |
| `$a/APIHandler.csproj` (unstaged) | `89F7971B0BB2DD3FCB570601A5DF78B2BF5412CD338562D57DAFFE1E46E2F60C` |
| `$a/packages.lock.json` (unstaged) | `EF8978D83DE948C5D01100A0764EBD07EC0BB808298348A6802B37046C1695FF` |
| `$t/StorageMappingTests.cs` (unstaged) | `B73C735DBC454BA6B428B8D7630C3EFEBE23E54834113462D57BF04A01F8E5E7` |
| `$t/packages.lock.json` | `15D269B7EA396ADCF0272ACD1323C244CC8818A87553B83E3E03A1356F50541A` |
| `.codex/agents/restaurant-builder.toml` | `D494EE75DB04E6BBB36C87B875BFF7B928B4BDD7CD3357BDD018FE01E93F9E37` |
| `.agents/skills/restaurant-platform-proof/SKILL.md` | `443AA4AB5C6E645B9CAFFA296BB26A00C5FA7DE2B5DA941AA577A7E08F98C1BF` |

Preserve the API project, API lock, both job locks and reviewed test edit byte for byte. Use `apply_patch` for manual additions.

| Action | Path | Intended change |
|---|---|---|
| Regenerate | `$t/packages.lock.json` | Add only the API project's two SDK dependencies and their transitive records. Match API versions, content hashes and DynamoDBv2's Core constraint `[4.0.0.9, 5.0.0)`. |
| Add | `service/deployment_resources.json` | Declare [13 Syndicate tables and 14 table-qualified GSIs](plans/M2b.md#manifest-and-repository-inventory). Use ordered keys, numeric tableNumber, ALL projections, on-demand GuestSessions and its indexes, provisioned 1/1 elsewhere, and disabled TTL and autoscaling. |
| Add | `$a/Storage/Entities.cs` | Public APIHandler.Storage entities for each table, nested dish lines and numeric enums. Preserve optional fields, sequences, award strings, guest digests and exclusive history fields. |
| Add | `$a/Storage/StorageMappings.cs` | Public `Encode<T>(T)` and `Decode<T>(Dictionary<string, AttributeValue>)` with explicit field names and types, numeric codes, SDK UTC encoding, date-only history, legacy defaults and explicit null feedback author. |
| Add | `$a/Storage/RepositoryContracts.cs` | Define 13 typed async interfaces, `StoragePage<T>` and dictionary-backed `StorageBindings`. Match keys, argument names, cursors, consistency defaults, literal indexes and case-sensitive API, worker and sender bindings. Include cross-customer line scans, conditional submission, separate notices, feedback save and edit and separate inclusive manual and weekly scans. No concrete AWS operations. |

Expected generated hunk in `apihandler.dependencies` follows.

```diff
- "Amazon.Lambda.Serialization.SystemTextJson": "[2.2.0, )"
+ "Amazon.Lambda.Serialization.SystemTextJson": "[2.2.0, )",
+ "AWSSDK.Core": "[4.0.101, )",
+ "AWSSDK.DynamoDBv2": "[4.0.1.5, )"
```

Repeat the linked inventory and [BUILD r1 supplemental inventory](#approved-m2bbuild-r1) at opening, handoff and builder close. Filter out only the test lock for the 36 fixed rows. Reuse `$g`, `$tests`, `$added` and `$mutable`. Use `Get-Content -Encoding UTF8 -LiteralPath` and `Select-String -LiteralPath` on declared inputs and additions.

Run each .NET command separately from the repository root. Start a separate 180-second clock before submitting each request, including permission and tool waits. Request elevated access for NuGet and the SDK. Use a terminal session and 10-second yields for both the outer cell and command. Poll the pending cell every 10 seconds within the time remaining. Once a session ID returns, poll that session with the same outer wait handling. Report elapsed time and known state at 60 and 120 seconds. At the deadline terminate a pending cell and send Ctrl+C only to the known session if available. Cell cancellation cannot confirm process termination. Without a confirmed exit, record the process state as unknown and the result as pending. Do not duplicate or retry the command.

```powershell
git @g diff -- $mutable "$t/StorageMappingTests.cs"
dotnet restore service/dnapp/lambdas/api-handler/APIHandler.csproj --locked-mode --force --no-dependencies
Get-FileHash -LiteralPath $mutable -Algorithm SHA256
```

Require exit 0 and unchanged hashes for all three files before refreshing the test lock.

```powershell
dotnet restore service/tests/Restaurant.Tests/Restaurant.Tests.csproj --force-evaluate --no-dependencies
git @g diff -- $mutable
Get-FileHash -LiteralPath ($mutable + @('service/dnapp/lambdas/reports-handler/packages.lock.json','service/dnapp/lambdas/report-sender/packages.lock.json')) -Algorithm SHA256
```

Require zero exits, unchanged API files and only the expected test-lock graph. Then author the four additions and run the following checks.

```powershell
dotnet restore service/Restaurant.slnx --locked-mode
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "CaseId=DATA-MANIFEST-SET"
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --logger "console;verbosity=detailed"
git @g diff --check
git @g diff -- $mutable docs/acceptance-ledger.md docs/build-progress.md
Get-FileHash -LiteralPath ($added + $mutable) -Algorithm SHA256
```

Expect four projects built without warnings or errors, one passing probe and 361 passed with zero failed or skipped. Reconcile detailed output with 273 existing tests and 88 distinct DATA IDs covering 28 manifest, 47 mapping and 13 repository cases. Verify both corrected history exclusions, owner quantities, digest-only identity, saved awards, UTC times, pagination, conditional success and preservation on failure, notice errors, feedback keys and both inclusive report ranges. Manual scans retain L and weekly scans require strong consistency across all locations on every page. Use existing isolated fixtures, fresh recorders and [fixed clocks](plans/M2b.md#record-fixtures-and-mapping-checks).

NuGet may download pinned packages, transitive dependencies and metadata. Allow package and HTTP caches, ignored `obj/` and `bin/` outputs in the four projects, assets, generated MSBuild files, DLLs, PDBs, runtime files and temporary runner artifacts. No deletes, authored test or plan edits, job changes, HTTP or browser changes, cloud reads, AWS account or region, resource or data changes, mail, commit, push or deployment.

Only the coordinator edits this log twice. Check the baseline before recording approval. Verify the sole approval entry and relay the exact approval and replacement progress hash. Keep it fixed through builder close. Preserve r1 and r2 and record actual paths, hashes, exits, wait and session evidence, warnings, outputs, evidence by ID, discrepancies, Current handoff and Open work. After builder close edit only observed DATA local results and evidence in `docs/acceptance-ledger.md`. Change Pending to Passed on verified passes and append `[BUILD r3](build-progress.md#m2bbuild-r3)` to evidence. Preserve definitions, deployed columns and M2a. Leave unobserved checks pending. Verify final status, hashes, whitespace and both document diffs.

Stop on changed inputs beyond the declared handoff, extra paths, unrelated lock changes, changed command or scope, interruption, timeout, missing exit or unexpected result. Report evidence through the stop. Fixes, retries and independent M2b.REVIEW r1 each require a separate proposal and approval.

### Approved M2b.BUILD r2

The developer approved `APPROVE M2b.BUILD r2` for `restaurant_builder` only. M2a.REVIEW r1 and M2b.PLAN-REVIEW r5 passed. [M2b.TEST-REVIEW r2](#m2btest-review-r2) observed 273 passes and 88 expected failures. [M2b.BUILD r1](#m2bbuild-r1) left the API project and lock changes in place without a confirmed restore exit. Verify the API lock before refreshing the test lock.

At `2026-12-15T11:52:30.3431195Z` the coordinator verified HEAD `2abc19f02fbc7a2896e330b46bc4cfbdcce8ccf8`. Only the four paths marked unstaged below were dirty. No paths were staged or untracked. The manifest and API `Storage/` directory were absent. All three storage tests were tracked. Use `$a = 'service/dnapp/lambdas/api-handler'` and `$t = 'service/tests/Restaurant.Tests'`.

| Opening input | SHA-256 |
|---|---|
| 37 inputs in [M2b.TEST r1 inventory](#approved-m2btest-r1) order, UTF-8 with LF | `28C19F41B1AB1D62203D9FB37C07B01E1E64BEE91FA0303D56F20D00727B2617` |
| 36 fixed inputs excluding only `$t/packages.lock.json` | `DEE7043AD2FE9457440DD9E6B818E93EF6A40D05B132F2CBEBB59DF91C86E565` |
| `docs/build-progress.md` (unstaged) | `1AC35A2BBEB7AAE1BF9CDD2595A37CE9019C976F90E7DF8D7D7679FC1218ABAC` |
| `$a/APIHandler.csproj` (unstaged) | `89F7971B0BB2DD3FCB570601A5DF78B2BF5412CD338562D57DAFFE1E46E2F60C` |
| `$a/packages.lock.json` (unstaged) | `EF8978D83DE948C5D01100A0764EBD07EC0BB808298348A6802B37046C1695FF` |
| `$t/StorageMappingTests.cs` (unstaged) | `B73C735DBC454BA6B428B8D7630C3EFEBE23E54834113462D57BF04A01F8E5E7` |
| `$t/packages.lock.json` | `15D269B7EA396ADCF0272ACD1323C244CC8818A87553B83E3E03A1356F50541A` |
| `.codex/agents/restaurant-builder.toml` | `D494EE75DB04E6BBB36C87B875BFF7B928B4BDD7CD3357BDD018FE01E93F9E37` |
| `.agents/skills/restaurant-platform-proof/SKILL.md` | `443AA4AB5C6E645B9CAFFA296BB26A00C5FA7DE2B5DA941AA577A7E08F98C1BF` |

Preserve the API project, API lock, both job locks and reviewed test edit byte for byte. Use `apply_patch` for manual additions.

| Action | Path | Intended change |
|---|---|---|
| Regenerate | `$t/packages.lock.json` | Add only the API project's two SDK dependencies and their transitive records. Match API versions, content hashes and Core constraint. |
| Add | `service/deployment_resources.json` | Declare [13 Syndicate tables and 14 table-qualified GSIs](plans/M2b.md#manifest-and-repository-inventory). Use ordered keys, numeric tableNumber, ALL projections, on-demand GuestSessions and its indexes, provisioned 1/1 elsewhere, and disabled TTL and autoscaling. |
| Add | `$a/Storage/Entities.cs` | Public APIHandler.Storage entities for each table, nested dish lines and numeric enums. Preserve optional fields, sequences, award strings, guest digests and exclusive history fields. |
| Add | `$a/Storage/StorageMappings.cs` | Public `Encode<T>(T)` and `Decode<T>(Dictionary<string, AttributeValue>)` with explicit field names and types, numeric codes, SDK UTC encoding, date-only history, legacy defaults and explicit null feedback author. |
| Add | `$a/Storage/RepositoryContracts.cs` | Define 13 typed async interfaces, StoragePage<T> and dictionary-backed StorageBindings. Match keys, argument names, cursors, consistency defaults, literal indexes and case-sensitive API, worker and sender bindings. Include cross-customer line scans, conditional submission, separate notices, feedback save and edit and separate inclusive manual and weekly scans. No concrete AWS operations. |

Expected generated hunk in `apihandler.dependencies` follows.

```diff
- "Amazon.Lambda.Serialization.SystemTextJson": "[2.2.0, )"
+ "Amazon.Lambda.Serialization.SystemTextJson": "[2.2.0, )",
+ "AWSSDK.Core": "[4.0.101, )",
+ "AWSSDK.DynamoDBv2": "[4.0.1.5, )"
```

Repeat the linked inventory and [BUILD r1 supplemental inventory](#approved-m2bbuild-r1) at opening, handoff and builder close. Filter out only the test lock for the 36 fixed rows. Reuse `$g`, `$tests`, `$added` and `$mutable`. Use `Get-Content -Encoding UTF8 -LiteralPath` and `Select-String -LiteralPath` on declared inputs and additions.

Run each .NET command separately from the repository root. Poll every 10 seconds, report continuing waits after 60 seconds and interrupt only that invocation at 180 seconds. A timeout or missing exit ends the attempt with the affected check pending. No automatic retry.

```powershell
git @g diff -- $mutable "$t/StorageMappingTests.cs"
dotnet restore service/dnapp/lambdas/api-handler/APIHandler.csproj --locked-mode --force --no-dependencies
Get-FileHash -LiteralPath $mutable -Algorithm SHA256
dotnet restore service/tests/Restaurant.Tests/Restaurant.Tests.csproj --force-evaluate --no-dependencies
git @g diff -- $mutable
Get-FileHash -LiteralPath ($mutable + @('service/dnapp/lambdas/reports-handler/packages.lock.json','service/dnapp/lambdas/report-sender/packages.lock.json')) -Algorithm SHA256
```

Require zero exits, unchanged API files and only the expected test-lock graph. Then author the four additions and run the following checks.

```powershell
dotnet restore service/Restaurant.slnx --locked-mode
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "CaseId=DATA-MANIFEST-SET"
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --logger "console;verbosity=detailed"
git @g diff --check
git @g diff -- $mutable docs/acceptance-ledger.md docs/build-progress.md
Get-FileHash -LiteralPath ($added + $mutable) -Algorithm SHA256
```

Expect four projects built without warnings or errors, one passing probe and 361 passed with zero failed or skipped. Reconcile detailed output with 273 existing tests and 88 distinct DATA IDs covering 28 manifest, 47 mapping and 13 repository cases. Verify both corrected history exclusions, owner quantities, digest-only identity, saved awards, UTC times, pagination, conditional success and preservation on failure, notice errors, feedback keys and both inclusive report ranges. Use existing isolated fixtures, fresh recorders and [fixed clocks](plans/M2b.md#record-fixtures-and-mapping-checks).

NuGet may download pinned packages, transitive dependencies and metadata. Allow package and HTTP caches, ignored `obj/` and `bin/` outputs in the four projects, assets, generated MSBuild files, DLLs, PDBs, runtime files and temporary runner artifacts. No deletes, authored test or plan edits, job changes, HTTP or browser changes, cloud reads, AWS account or region, resource or data changes, mail, commit, push or deployment.

Only the coordinator edits this log twice. Check the baseline before recording approval. Verify the sole approval entry and relay the exact approval and replacement progress hash. Keep it fixed through builder close. Preserve r1 and record actual paths, hashes, exits, warnings, outputs, evidence by ID, discrepancies, Current handoff and Open work. After builder close edit only observed DATA local results and evidence in `docs/acceptance-ledger.md`. Change Pending to Passed on verified passes and append `[BUILD r2](build-progress.md#m2bbuild-r2)` to evidence. Preserve definitions, deployed columns and M2a. Leave unobserved checks pending. Verify final status, hashes, whitespace and both document diffs.

Stop on changed inputs beyond the declared handoff, extra paths, unrelated lock changes, changed command or scope, interruption or unexpected result. Report evidence through the stop. Fixes, retries and independent M2b.REVIEW r1 each require a separate proposal and approval.

### Approved M2b.BUILD r1

The developer approved `APPROVE M2b.BUILD r1` for `restaurant_builder` only. M2a.REVIEW r1 and M2b.PLAN-REVIEW r5 passed. [M2b.TEST-REVIEW r2](#m2btest-review-r2) passed with 273 existing tests and 88 expected failures from missing production artifacts. Both corrected history assertions await execution against the mapper.

The coordinator verified HEAD `2abc19f02fbc7a2896e330b46bc4cfbdcce8ccf8` at `2026-12-15T09:10:59.7921758Z`. The only unstaged edits were `docs/build-progress.md` and `service/tests/Restaurant.Tests/StorageMappingTests.cs`. No paths were staged or untracked. All three storage tests were tracked. The manifest and API `Storage/` directory were absent. Preserve the existing test edit byte for byte.

| Opening input | SHA-256 |
|---|---|
| 37 inputs from the [M2b.TEST r1 inventory](#approved-m2btest-r1) | `E7BADA15BC65F9A4ACB399B2F36FA6F5AF25771A125AB6E21BF6251F2AA5CE8C` |
| 34 fixed inputs excluding the API project and two locks below | `77E7774A288F42487E674553627577772E033AFEDF4A7A6793AC33D378AB3C14` |
| `docs/build-progress.md` | `02BF635BD836F9A629B635B6BDB85BBEDC66F99C3CEA2B2D6BE4FF7AC6A8983B` |
| `StorageMappingTests.cs` | `B73C735DBC454BA6B428B8D7630C3EFEBE23E54834113462D57BF04A01F8E5E7` |
| `.codex/agents/restaurant-builder.toml` | `D494EE75DB04E6BBB36C87B875BFF7B928B4BDD7CD3357BDD018FE01E93F9E37` |
| `.agents/skills/restaurant-platform-proof/SKILL.md` | `443AA4AB5C6E645B9CAFFA296BB26A00C5FA7DE2B5DA941AA577A7E08F98C1BF` |

Use `apply_patch` for manual edits. The API directory `$a` is `service/dnapp/lambdas/api-handler`.

| Action | Path | Intended change |
|---|---|---|
| Add | `service/deployment_resources.json` | Declare the [13 Syndicate tables and 14 table-qualified GSIs](plans/M2b.md#manifest-and-repository-inventory). Use ordered keys, S except numeric tableNumber, ALL projection, PAY_PER_REQUEST for GuestSessions and its indexes, provisioned 1/1 elsewhere, no TTL or autoscaling. |
| Add | `$a/Storage/Entities.cs` | Public APIHandler.Storage entities for all 13 tables, nested dish lines and numeric enums separate from wire DTOs. Preserve nullable fields, empty lists, exact award strings, guest digests and exclusive Service and Sales fields. |
| Add | `$a/Storage/StorageMappings.cs` | Public static `Encode<T>(T)` and `Decode<T>(Dictionary<string, AttributeValue>)` with explicit field names, numeric enum conversions, typed lists and maps, SDK UTC timestamps, date-only history, absent legacy defaults and explicit null feedback author. |
| Add | `$a/Storage/RepositoryContracts.cs` | Define 13 typed async interfaces, StoragePage<T> and dictionary-backed StorageBindings. Match complete keys, argument names, cursor and consistency defaults, literal indexes and case-sensitive API, worker and sender overrides. Include cross-customer dish-line scan, conditional combined submission, independent notices, feedback save and edit and separate inclusive manual and weekly scans. No concrete AWS operations. |
| Edit | `$a/APIHandler.csproj` | Add only the two API storage pins below. |
| Regenerate | `$a/packages.lock.json` | Add the two direct SDK dependencies and their required dependency graph. |
| Regenerate | `service/tests/Restaurant.Tests/packages.lock.json` | Reflect the API project references and transitive SDK graph. Preserve unrelated resolutions and both job locks. |

```diff
     <PackageReference Include="Amazon.Lambda.Serialization.SystemTextJson" Version="2.2.0" />
+    <PackageReference Include="AWSSDK.Core" Version="4.0.101" />
+    <PackageReference Include="AWSSDK.DynamoDBv2" Version="4.0.1.5" />
```

Repeat the linked PowerShell inventory at opening, handoff and builder close from the repository root. At close exclude `$mutable` from `$inputs` for the 34 fixed rows in original order with UTF-8 and LF. Use `Get-Content -Encoding UTF8 -LiteralPath` and `Select-String -LiteralPath` on declared inputs and new paths. Supplement the inventory with these checks.

```powershell
$a = 'service/dnapp/lambdas/api-handler'
$mutable = @("$a/APIHandler.csproj","$a/packages.lock.json",'service/tests/Restaurant.Tests/packages.lock.json')
$added = @('service/deployment_resources.json',"$a/Storage/Entities.cs","$a/Storage/StorageMappings.cs","$a/Storage/RepositoryContracts.cs")
Get-FileHash -LiteralPath ($tests + $mutable + @('.codex/agents/restaurant-builder.toml','.agents/skills/restaurant-platform-proof/SKILL.md')) -Algorithm SHA256
git @g diff --check
git @g diff -- docs/build-progress.md service/tests/Restaurant.Tests/StorageMappingTests.cs
```

Refresh the two locks separately after the project edit. Inspect both diffs and verify the job locks.

```powershell
dotnet restore service/dnapp/lambdas/api-handler/APIHandler.csproj --force-evaluate --no-dependencies
dotnet restore service/tests/Restaurant.Tests/Restaurant.Tests.csproj --force-evaluate --no-dependencies
git @g diff -- $mutable
Get-FileHash -LiteralPath service/dnapp/lambdas/reports-handler/packages.lock.json,service/dnapp/lambdas/report-sender/packages.lock.json -Algorithm SHA256
```

After authoring, run these checks in order.

```powershell
dotnet restore service/Restaurant.slnx --locked-mode
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "CaseId=DATA-MANIFEST-SET"
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --logger "console;verbosity=detailed"
git @g diff --check
git @g diff -- $mutable docs/acceptance-ledger.md docs/build-progress.md
Get-FileHash -LiteralPath ($added + $mutable) -Algorithm SHA256
```

Expect zero exits, four projects built with zero warnings or errors, one passing probe and 361 passed with zero failed or skipped. Reconcile all 88 distinct DATA IDs against detailed output, including the named manifest probe, plus the 273 existing tests.

- Check 28 manifest cases for the exact set, 13 tables and 14 GSIs.
- Check 47 mappings for 13 full records, 25 numeric codes and nine variants. On decode, DATA-MAP-REPORTS-HISTORY excludes five Sales properties and DATA-VARIANT-SALES-HISTORY excludes eight Service properties, including zero and empty strings. Check raw keys, owner quantities, digest-only guest identity, saved awards and UTC instants.
- Check 13 repository cases for full keys and bindings, eventual index reads, empty intermediate pages, one ID per order line, conditional success and preservation on failure, notice errors, feedback key preservation, caller history and both inclusive report ranges. Require location L on each manual page and strongly consistent all-location weekly pages.

Use existing isolated fixtures, fresh recorders and fixed clocks at `2030-01-07T10:00:00Z`, RF feedback at `2030-01-10T13:31:00Z` and one second later, and report scans at `2030-01-11T08:00:00Z`. No HTTP, browser or deployed evidence.

NuGet may download pinned packages, required transitive dependencies and metadata. Allow package and HTTP caches, four projects' ignored `obj/` and `bin/` outputs, assets, MSBuild files, DLLs, PDBs, runtime files and temporary runner artifacts. No deletions, authored test changes, handler or wire changes, plan edits, job dependencies, Terraform, gateway or Lambda manifest changes. No AWS account or region is required. No cloud reads, resource or data changes, billable actions, messages, mail, commit, push or deployment.

Only the coordinator edits this log twice. Verify only the approval entry changed before relaying approval and the replacement progress hash. Keep it fixed through builder close. Preserve earlier attempts and record actual paths, hashes, exits, warnings, generated outputs, results by ID, discrepancies, Current handoff and Open work. After builder close the coordinator edits only observed DATA local results and evidence in `docs/acceptance-ledger.md`. Change Pending to Passed on verified passes and append `[BUILD r1](build-progress.md#m2bbuild-r1)` to evidence. Preserve definition links, deployed columns and all M2a rows. Leave unobserved checks pending. Verify final status, hashes, whitespace and both document diffs.

Stop on changed inputs beyond the declared handoff, extra paths, unrelated lock changes, changed command or scope, interruption or unexpected result. Report evidence through the stop. Fixes, retries and independent M2b.REVIEW r1 require separate proposals and approvals.

### Approved M2b.TEST-REVIEW r2

The developer approved `APPROVE M2b.TEST-REVIEW r2` for `restaurant_reviewer` only. M2a.REVIEW r1 and M2b.PLAN-REVIEW r5 passed. [M2b.TEST r2](#m2btest-r2) reproduced the expected failures after the [r1 review finding](#m2btest-review-r1). The missing mapper prevented execution of both new assertions.

The coordinator verified HEAD `2abc19f02fbc7a2896e330b46bc4cfbdcce8ccf8` at `2026-12-15T08:50:27.6060091Z`. The only unstaged edits were `docs/build-progress.md` and `service/tests/Restaurant.Tests/StorageMappingTests.cs`. No paths were staged or untracked. All three storage tests were tracked. Both `service/deployment_resources.json` and `service/dnapp/lambdas/api-handler/Storage/` were absent.

| Opening input | SHA-256 |
|---|---|
| 37 inputs from the [M2b.TEST r1 inventory](#approved-m2btest-r1), including three tests and four locks | `E7BADA15BC65F9A4ACB399B2F36FA6F5AF25771A125AB6E21BF6251F2AA5CE8C` |
| `StorageMappingTests.cs` | `B73C735DBC454BA6B428B8D7630C3EFEBE23E54834113462D57BF04A01F8E5E7` |
| `.codex/agents/restaurant-reviewer.toml` | `654ABFA5FB35D83510BAC8325F863DC3BCD5F801296FC2C5A435927D54AAED7D` |
| `docs/build-progress.md` | `3C4BBAF133A3E4D603A7938AEB2D55432384C63D462170B6BB415196BC8A192A` |

Repeat the linked PowerShell inventory at opening, handoff and close with the following commands. Verify that only this approval entry changed before relaying the exact approval and replacement progress hash. Keep the handoff hash through reviewer close.

```powershell
Get-FileHash -LiteralPath ($tests + '.codex/agents/restaurant-reviewer.toml') -Algorithm SHA256
git @g diff --check
git @g diff -- docs/build-progress.md service/tests/Restaurant.Tests/StorageMappingTests.cs
```

Use `Get-Content -Encoding UTF8 -LiteralPath` and `Select-String -LiteralPath` on the declared inputs. Compare the three storage tests with the approved plan, ledger, schema, API and acceptance cases. First recheck `DATA-MAP-REPORTS-HISTORY` and `DATA-VARIANT-SALES-HISTORY`. Decoded Service must exclude all five Sales properties. Decoded Sales must exclude all eight Service properties. Allow missing or null values. Reject populated values including zero and empty strings. Verify the independent raw fixtures, positive assertions and exact encoded key sets.

Trace all 88 distinct IDs to discoverable tests. Check runtime interface assumptions, fresh clocks, fixtures and recorders, and absence of external effects.

| Cases | Inspection |
|---|---|
| 28 manifest | Exact sets, duplicates, misplaced indexes, ordered keys, types, capacity, projection, TTL and autoscaling. |
| 47 mapping | Both directions, numeric codes, variants, UTC instants, defaults, casing, nested order, awards, owner quantities, guest digests and feedback keys. |
| 13 repository | Typed keys and bindings, eventual index reads, continuation through empty pages, catalog order, cross-customer line counts, conditional submission and rollback, notice save and failure, feedback creation and edit, caller history and inclusive report ranges. Require location L on each manual page and strongly consistent reads across all locations on every weekly page. |

Only if inspection passes, run the following commands in order from the repository root.

```powershell
dotnet restore service/Restaurant.slnx --locked-mode
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "CaseId=DATA-MANIFEST-SET"
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --logger "console;verbosity=detailed"
```

Expect exits 0, 0, 1 and 1, zero build warnings or errors and exactly one missing-manifest probe failure before the full suite. Expect 361 total, 273 passed, 88 distinct DATA failures and zero skipped. Match the first unmet assertion by ID against the author's evidence for 28 missing-manifest, 47 missing-mapper and 13 missing-interface failures. All 88 behavioral observations remain pending BUILD.

The reviewer reports findings in chat with an empty source diff. Locked restore may download pinned NuGet packages and metadata. Allow NuGet caches, ignored `obj/` and `bin/` outputs for four projects, generated MSBuild files, assets, DLLs, PDBs and temporary runner artifacts. No authored additions or deletions, source, test, dependency, lock, plan or ledger edits, AWS actions, commit, push or deployment.

Only the coordinator edits `docs/build-progress.md` twice with `apply_patch`. Add the active attempt and approved proposal before handoff. Preserve earlier attempts, finalize the row and update Current handoff, Check results and Open work with actual paths, hashes, UTC times, exits, warnings, counts, findings by ID, pending checks and next owner.

Stop at the first finding, changed input, extra path, changed scope or command, interruption or unexpected result. Setup failures leave behavioral checks pending. Any fix, retry, recheck or BUILD needs a separate proposal and approval.

### Approved M2b.TEST r2

The developer approved `APPROVE M2b.TEST r2` for `restaurant_tests` only. M2a.REVIEW r1 and M2b.PLAN-REVIEW r5 passed. M2b.TEST r1 produced the expected failures. [M2b.TEST-REVIEW r1](#m2btest-review-r1) found that both history cases could accept decoded fields from the other report type.

At `2026-12-15T08:41:12.2436867Z` the coordinator verified HEAD `2abc19f02fbc7a2896e330b46bc4cfbdcce8ccf8` and a clean working tree. All three storage tests were tracked. The service manifest and API handler `Storage/` directory were absent.

| Opening input | SHA-256 |
|---|---|
| 37 inputs from the [r1 inventory](#approved-m2btest-r1), including the three storage tests | `3E4151ED07E54F8C11A051C2B7ECFE6E85EDAE3099AA07689F151EEF9D2D0646` |
| 36 fixed inputs excluding `StorageMappingTests.cs` | `3E27D29AD83F1D9DF71532C750521BF4D305AABA1FE1F850071673EACB25443F` |
| `StorageMappingTests.cs` | `4B6F69A7FC8D55330A477699C766FDDF9CC56BBCDD1C7AC977A3DC2EFA721255` |
| `docs/build-progress.md` | `4E01B56F33F04A44E16B716D4E6DC96935B0DBF9048AC07B8F2A1FB69BDB1039` |

Edit only `service/tests/Restaurant.Tests/StorageMappingTests.cs` with `apply_patch`. After `CheckEntity(row, decoded!)` in `StorageFixture.Verify`, use the independent fixture's numeric report type for `ReportHistory`. Check the public instance properties listed below. Allow a missing property or null. Throw an `XunitException` naming the case ID, type and member for every populated value, including zero and empty strings.

| Case | Excluded properties after decoding |
|---|---|
| `DATA-MAP-REPORTS-HISTORY` · Service (0) | `AvgCuisineFeedback`, `MinCuisineFeedback`, `Revenue`, `DeltaAvgCuisineFeedback`, `DeltaRevenue` |
| `DATA-VARIANT-SALES-HISTORY` · Sales (1) | `WaiterId`, `WaiterName`, `WaiterEmail`, `WorkingHours`, `AvgServiceFeedback`, `MinServiceFeedback`, `DeltaAvgServiceFeedback`, `DeltaTotalOrders` |

Preserve independent raw inputs, exact encoded key comparisons, positive assertions and case counts. Each case keeps a fresh synthetic fixture with clock `2030-01-07T10:00:00Z`, a distinct GUID, caller A, location L and the January 4–11 period. No credentials, HTTP calls, persistent writes or emitted effects.

Repeat the [r1 PowerShell inventory](#approved-m2btest-r1) at opening, handoff and close. Also hash the same ordered rows excluding `$tests[1]` with the r1 UTF-8 and LF calculation. Include these commands.

```powershell
Get-FileHash -LiteralPath $tests -Algorithm SHA256
git @g diff --check
git @g diff -- docs/build-progress.md service/tests/Restaurant.Tests/StorageMappingTests.cs
```

Only the coordinator edits `docs/build-progress.md` twice with `apply_patch`. Verify only the approved entry changed before relaying the exact approval and replacement progress hash. At author close require that hash, the unchanged 36 fixed inputs and only the approved test edit alongside the approval entry. Preserve earlier attempts, finalize the row and update Current handoff, Check results and Open work with actual paths, hashes, exits, warnings, counts, evidence by ID, discrepancies and pending checks.

After the test edit, run these commands from the repository root in order.

```powershell
dotnet restore service/Restaurant.slnx --locked-mode
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "CaseId=DATA-MANIFEST-SET"
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --logger "console;verbosity=detailed"
```

Expect exits 0, 0, 1 and 1 with zero build warnings or errors. Require exactly one probe failure for the missing 13-table manifest before the full suite. Expect 361 total, 273 passed, 88 distinct DATA failures and zero skipped. Match 28 missing-manifest failures, 47 missing `StorageMappings` failures and 13 missing interfaces by ID. Both history cases should stop at the missing mapper. The added assertions await BUILD and all 88 observations remain pending.

Locked restore may download pinned NuGet packages and metadata. Allow NuGet caches, ignored `obj/` and `bin/` outputs for four projects, generated MSBuild files, assets, DLLs, PDBs and temporary runner artifacts. No authored additions or deletions, production, dependency, lock, plan or ledger changes, AWS actions, commit, push or deployment.

Stop on changed inputs outside the declared edits, extra paths, changed scope or command, interruption or unexpected result. Setup failures leave behavioral checks pending. Any fix or retry requires a fresh proposal. Independent recheck and completion of the interrupted inspection and replay require a separate M2b.TEST-REVIEW r2 proposal on request.

### Approved M2b.TEST-REVIEW r1

The developer approved `APPROVE M2b.TEST-REVIEW r1` for `restaurant_reviewer` only. M2a.REVIEW r1, M2b.PLAN-REVIEW r5 and [M2b.TEST r1](#m2btest-r1) passed their checks. At `2026-12-15T08:08:24.2149375Z` the coordinator verified HEAD `bddf436cf1e713a178af30cf46c43fad5f7e307d`. Only the progress log had an unstaged edit. The three tests under `service/tests/Restaurant.Tests/` were untracked. No paths were staged. The service manifest and API handler `Storage/` directory were absent.

| Opening input | SHA-256 |
|---|---|
| 34 fixed inputs from [Approved M2b.TEST r1](#approved-m2btest-r1) | `BEBA9444799982C46EF8B75783D2FBECB84B855FF426CA5211EF52FA62F4A6B9` |
| `docs/build-progress.md` | `7C463ED93D3281BAAEBDB116315F7D47DDD3653D5398B3BE1EB0B896E87F5E0B` |
| `.codex/agents/restaurant-reviewer.toml` | `654ABFA5FB35D83510BAC8325F863DC3BCD5F801296FC2C5A435927D54AAED7D` |
| `StorageManifestTests.cs` | `40022FEAC9D49D67E4E52D0CB6065A45853B4E28F1402AC1A034B23BBB9DE4FB` |
| `StorageMappingTests.cs` | `4B6F69A7FC8D55330A477699C766FDDF9CC56BBCDD1C7AC977A3DC2EFA721255` |
| `StorageRepositoryTests.cs` | `D3C7D6E7EED8D899592244E528AF8ED14AE1744A408C9B214A8C855D714F3385` |

Repeat the [M2b.TEST r1 inventory](#approved-m2btest-r1) at opening, handoff and close with these additional commands. Verify that only this approval entry changed before relaying the exact approval and replacement progress hash. Keep the handoff hash through reviewer close.

```powershell
Get-FileHash -LiteralPath ($tests + '.codex/agents/restaurant-reviewer.toml') -Algorithm SHA256
git @g diff --check
git @g diff -- docs/build-progress.md
```

Use `Get-Content -Encoding UTF8 -LiteralPath` and `Select-String -LiteralPath` on these inputs. Trace all 88 DATA IDs to discoverable tests. Check whether incorrect outputs and missing effects would fail. Compare the assumptions for `StorageMappings.Encode<T>`, `Decode<T>`, `StorageBindings`, `StoragePage<T>` and asynchronous repository interfaces with the approved scope. Check fixture isolation, clock and recorder resets and absence of external effects.

| Cases | Independent checks |
|---|---|
| 28 manifest | Exact sets, duplicate and misplaced declarations, ordered keys, types, capacity, projection, TTL and autoscaling. |
| 47 mapping | Independent raw fixtures in both directions, casing, nested order, 25 numeric codes, nine variants, UTC instants, defaults, awards, owner quantities, guest digests, feedback keys and history variants. |
| 13 repository | Typed keys and bindings, eventual index reads, empty intermediate pages, catalog order, cross-customer line counts, conditional submission and rollback, notice save and failure, feedback creation and edit, caller history and both inclusive report ranges. Require strong weekly reads across all locations and location L on each manual page. |

Only if inspection passes, replay the following commands from the repository root in order.

```powershell
dotnet restore service/Restaurant.slnx --locked-mode
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "CaseId=DATA-MANIFEST-SET"
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --logger "console;verbosity=detailed"
```

Expect exits 0, 0, 1 and 1, with zero build warnings or errors. Require exactly one probe failure for the missing 13-table manifest before the full suite. Expect 361 total, 273 passed, 88 distinct DATA failures and zero skipped. Match the first unmet assertion for each ID to the author's evidence for 28 missing-manifest failures, 47 missing `StorageMappings` failures and 13 missing interfaces. Deeper runtime assertions and all DATA observations remain pending BUILD.

The reviewer reports in chat with an empty source diff. Locked restore may download pinned NuGet packages and metadata. Allow NuGet caches, the four projects' ignored `obj/` and `bin/` outputs, generated MSBuild files, assets, DLLs, PDBs and temporary runner artifacts. No ledger, dependency, lock, production or test changes, AWS actions, commit, push or deployment.

Only the coordinator edits `docs/build-progress.md` twice with `apply_patch`. Record approval before handoff. Preserve earlier attempts, finalize the row, update Current handoff and Open work and record actual paths, hashes, exits, warnings, counts, findings by case ID and pending checks after review. Stop on the first finding, changed input, extra path, changed scope or command, interruption or unexpected result. Setup failures leave behavioral checks pending. Any fix, retry, recheck or BUILD needs a separate proposal and approval.

### Approved M2b.TEST r1

The developer approved `APPROVE M2b.TEST r1` for `restaurant_tests` only. M2a.REVIEW r1 passed with 273 tests. [M2b.PLAN-REVIEW r5](#m2bplan-review-r5) confirmed all 88 pending DATA definitions. At `2026-12-15T07:47:07.0388573Z` the coordinator verified HEAD `bddf436cf1e713a178af30cf46c43fad5f7e307d` and a clean working tree. All three proposed tests, `service/deployment_resources.json` and `service/dnapp/lambdas/api-handler/Storage/` were absent.

| Opening input | SHA-256 |
|---|---|
| `docs/plans/M2b.md` | `69E09118CEC9E0D6FF489686D4D0A2D77AE4539E6AE3DB59047AB33E6238848C` |
| `docs/acceptance-ledger.md` | `4BACB407BEEDC7B72828F3BD155214B2BEE0DF207E23482AEC86567EA54B520F` |
| `docs/build-progress.md` | `3507F3D417E3FE8667A20FEE664BC4FD0892C05D99E4781CFA8FD72A6578BDB6` |
| 34 inputs excluding progress | `BEBA9444799982C46EF8B75783D2FBECB84B855FF426CA5211EF52FA62F4A6B9` |

Add three files under `service/tests/Restaurant.Tests/` with `apply_patch`. Give each permanent DATA ID a discoverable xUnit case. Inspect public production types at runtime through `typeof(APIHandler.Function).Assembly` to compile before BUILD.

| File | Cases | Approved checks |
|---|---:|---|
| `StorageManifestTests.cs` | 28 | Mark the set probe with `[Trait("CaseId", "DATA-MANIFEST-SET")]`. Detect missing, extra, repeated, wrongly cased and misplaced declarations. Check the 13 tables and 14 table-qualified indexes for ordered keys and types, resource type, ALL projection, GuestSessions on-demand capacity, 1/1 provisioned capacity elsewhere and disabled TTL and autoscaling. |
| `StorageMappingTests.cs` | 47 | Check 13 complete mappings, 25 numeric codes and nine variants. Compare encoded attributes with independent raw fixtures and decode the fixtures separately. Verify casing, presence, types, values, order, UTC instants, date-only history, defaults, awards, owner quantities, guest digests, nullable authors, distinct feedback keys and exclusive history fields. Distinguish missing types and members from wrong values. |
| `StorageRepositoryTests.cs` | 13 | Inspect typed interfaces, complete keys, table, index and region bindings and eventual GSI reads. Use recorders for empty intermediate pages, catalog order, cross-customer line counts of two salad and one bowl, conditional submission and preservation on failure, independent notice save and error, feedback saves and edits, and caller history. Check both inclusive report ranges with fresh cursors, UTC bounds and endpoints. Require strong consistency across L and M on every weekly page and retain L on each manual page. |

Reset synthetic fixtures, clocks, pages, overrides and recorders per case. Start at `2030-01-07T10:00:00Z`. Save RF feedback at `2030-01-10T13:31:00Z` and one second later. Freeze report scans at `2030-01-11T08:00:00Z` for January 4–11, 2030 and December 27, 2029–January 3, 2030. The local tests use no credentials, HTTP calls, persistent writes, mail or queue effects.

Run this inventory at baseline, handoff and close. Only the coordinator edits `docs/build-progress.md` twice with `apply_patch`. Verify only the approved entry changed at handoff and relay the exact approval and replacement hash. At close expect the unchanged 34-input hash, three new untracked tests and the progress edit. Preserve earlier attempts, record actual paths, hashes, exits, warnings, counts, evidence by ID, discrepancies and pending observations, then update Current handoff and Open work. Leave the ledger unchanged with all 88 observations pending implementation.

```powershell
$g = @('--no-optional-locks','-c','safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty')
git @g rev-parse HEAD
git @g status --porcelain=v1 --untracked-files=all

$inputs = @('AGENTS.md','.agents/skills/propose-diff/SKILL.md',
  '.agents/skills/restaurant-contract/SKILL.md','.codex/agents/restaurant-tests.toml',
  '.gitignore','docs/build-plan/README.md','docs/build-plan/api-contract.md',
  'docs/build-plan/platform.md','docs/build-plan/acceptance.md',
  'docs/plans/M2b.md','docs/acceptance-ledger.md') + @(git @g ls-files -- service)

$rows = foreach ($p in $inputs) {
  "$((Get-FileHash -LiteralPath $p -Algorithm SHA256).Hash)  $p"
}
$rows
$rows.Count
$bytes = [Text.Encoding]::UTF8.GetBytes(($rows -join "`n") + "`n")
(Get-FileHash -InputStream ([IO.MemoryStream]::new($bytes)) -Algorithm SHA256).Hash
(Get-FileHash -LiteralPath docs/build-progress.md -Algorithm SHA256).Hash

$tests = @('service/tests/Restaurant.Tests/StorageManifestTests.cs',
  'service/tests/Restaurant.Tests/StorageMappingTests.cs',
  'service/tests/Restaurant.Tests/StorageRepositoryTests.cs')

foreach ($p in @('service/deployment_resources.json',
  'service/dnapp/lambdas/api-handler/Storage') + $tests) {
  "$p $(Test-Path -LiteralPath $p)"
}
[DateTime]::UtcNow.ToString('o')
```

After authoring, run the following commands in order from the repository root.

```powershell
dotnet restore service/Restaurant.slnx --locked-mode
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "CaseId=DATA-MANIFEST-SET"
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --logger "console;verbosity=detailed"
git @g diff --check
git @g diff -- docs/build-progress.md
Get-FileHash -LiteralPath $tests -Algorithm SHA256
```

Expect restore and build to exit 0 with zero build warnings and errors. The probe must discover exactly one case and exit 1 for the missing `service/deployment_resources.json` where 13 tables are required. Only then run the full suite. Expect exit 1 with 361 total, 273 passed, 88 failed and zero skipped. Separate 28 missing-manifest failures, 47 missing mapping or entity failures and 13 missing repository contract failures. Record the first unmet assertion for each ID. Deeper checks remain unobserved.

Locked restore may download pinned NuGet packages and metadata. Expected outputs include NuGet caches, the four projects' ignored `obj/` and `bin/` files, assets, generated MSBuild files, DLLs, PDBs and temporary test-runner artifacts. No deletions, production, project, lockfile, dependency or plan changes, source generation, AWS calls, commit, push or deployment.

Stop on a changed input, extra path, changed command or scope, interruption or unexpected result. Setup, restore, compilation or discovery failures leave the behavioral check pending. Any fix or retry needs a separate proposal. The developer will request independent review directly.

### Approved M2b.PLAN-REVIEW r5

The developer approved `APPROVE M2b.PLAN-REVIEW r5` for `restaurant_reviewer` to recheck [DATA-REPO-REPORTS after M2b.PLAN r5](#m2bplan-r5) and complete the review interrupted by the [r4 finding](#m2bplan-review-r4). M2a.REVIEW r1 and M2b.PLAN r5 passed. At `2026-12-14T16:01:47.0469759Z` the coordinator verified HEAD `ce8c2d82b1a908d77b78747e5d5b52e84ed499dd`. Git showed unstaged edits to the ledger and progress log, the untracked plan and no staged paths. `service/deployment_resources.json` was absent.

| Opening input | SHA-256 |
|---|---|
| `docs/plans/M2b.md` | `69E09118CEC9E0D6FF489686D4D0A2D77AE4539E6AE3DB59047AB33E6238848C` |
| `docs/acceptance-ledger.md` | `4BACB407BEEDC7B72828F3BD155214B2BEE0DF207E23482AEC86567EA54B520F` |
| `docs/build-progress.md` | `BEC1CBA1E65B2E9D75662A3BB325A5D275FD1AD6D0302B0B34C77A9B3B08A8DF` |
| First 17 r1 manifest inputs | `E46BE46EF85A706D0F5C230B422E0E84D20A689BB1D9B080900564EF2F3AF97A` |
| All 18 r1 manifest inputs | `F60E611C12FBA0F5E0DD0E871A3FCA6A140F63A11700A59B052FD5B4F7BE6217` |
| `docs/build-plan/experience.md` | `AF0E1C9E7A0C583D1379EAA24CA1A9E748D378363668E473E7E7ADB582FFCBF7` |

- Check the three Reports bindings and the waiter/day UTC-midnight key. With the recorder clock at `2030-01-11T08:00:00Z`, verify the inclusive UTC periods January 4–11, 2030 and December 27, 2029–January 3, 2030. Each scan starts with a fresh cursor, preserves bounds in the key's timestamp encoding, follows continuation keys through an empty page until exhausted and excludes dates outside the period.
- Require `ConsistentRead=true` and no location argument or filter on every weekly page of both ranges. Each range returns W at L on its first date and V at M on its last. On a manual `GET /reports/generate` cache miss, every page of both ranges must retain `locationId=L` and return only W at L. Manual consistency remains unspecified.
- Check fixture isolation and reset, caller history, GUID snapshots, Locations reads and ownership of manual and weekly formulas, mail and zero weekly history writes. M2b covers interface and recorder definitions. M7b and M7d own concrete behavior.
- Resume the consumer review, including the feedback, notification and order-line corrections. Trace all 13 repository interfaces, both mapping directions, pagination, conditional writes, UTC boundaries, numeric states, legacy defaults, guest hashes and owner quantities.
- Compare 13 Syndicate tables and 14 table-qualified indexes with the packet. Verify ownership, bindings, keys, types, projections, capacity, TTL and autoscaling. Check dependencies, fixtures, target paths, proposed commands and the expected missing-manifest failure after successful compilation.
- Expect 197 unique IDs, 109 unchanged API cases and 88 pending eight-column DATA definitions covering one manifest, 13 tables, 14 indexes, 13 mappings, 13 repositories, 25 numeric codes and nine variants. Distinguish local evidence from later-slice and deployed checks.

Reuse the [r1 PowerShell block](#approved-m2bplan-review-r1), [r3 additions](#approved-m2bplan-review-r3) and [r4 feedback selection](#approved-m2bplan-review-r4) in full. Use process-local Git options `-c safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty --no-optional-locks`. Run the inventory through the manifest loop, experience hash and UTC timestamp before logging approval, at handoff and at close. Run the remaining reads, diffs and ledger checks during review with this additional selection.

```powershell
Select-String -Encoding utf8 -LiteralPath docs/acceptance-ledger.md -Pattern 'DATA-REPO-REPORTS|DATA-MAP-REPORTS|DATA-TABLE-REPORTS|DATA-GSI-REPORTS|DATA-VARIANT-SALES-HISTORY'
```

Only the coordinator edits `docs/build-progress.md` twice with `apply_patch`. Add the active attempt and approved proposal first. Verify that only this entry changed and relay the exact approval and replacement hashes. At close preserve earlier attempts, record actual paths, checks, hashes, evidence by ID, findings or stop reason, remaining work and owner. Close the attempt and update Current handoff and Open work.

Expect an empty reviewer source diff and evidence in chat by case ID and file location. No additions, deletions, plan or ledger edits, tests, builds, downloads, generation, caches, cloud calls, billable effects, commit, push or deployment. Stop at the first finding, changed input outside the declared log edits, extra path, changed scope or command, unexpected result or interruption. A correction requires a separate planner proposal. A pass leaves M2b.TEST pending a separate proposal on request.

### Approved M2b.PLAN r5

The developer approved `APPROVE M2b.PLAN r5` for `restaurant_planner` to correct the [M2b.PLAN-REVIEW r4 finding](#m2bplan-review-r4). At `2026-12-14T15:50:58Z` the coordinator verified HEAD `ce8c2d82b1a908d77b78747e5d5b52e84ed499dd`. Git showed unstaged edits to the ledger and progress log, the untracked plan and no staged paths. `service/deployment_resources.json` was absent.

| Opening input | SHA-256 |
|---|---|
| `docs/plans/M2b.md` | `A957F3F7C4C40B421B9DAB6A87BA21E0AA8F29CCEE4C03E021236838220C4C7B` |
| `docs/acceptance-ledger.md` | `75B09AB9F8DF8FB1A5A01104F09A0FD1DA00E0618BC28F94E2DFBDEC98653E58` |
| `docs/build-progress.md` | `35BFEEE365EEF67F8EAF134A71C6D2A5060442CC3934AF82999F36A6A48053FC` |
| First 15 fixed inputs in the r1 review manifest | `8416A2EC97DBD43523629091C9EAB6F115C5989B7A932FEBD9920672375E34D5` |
| First 17 inputs | `56342011E488318744F735B5CEDA75671211E8C3061176378C195DE2CB0DB483` |
| All 18 inputs | `562B3F22C62A744749426776639BA30DC9FB081F8EE484C24CE08DF7BF5E74A4` |
| `docs/build-plan/experience.md` | `AF0E1C9E7A0C583D1379EAA24CA1A9E748D378363668E473E7E7ADB582FFCBF7` |

- Edit `docs/plans/M2b.md` under Interfaces and consumers. Separate the M7a waiter/day load and save, M7b–c manual reports and M7d weekly sender. Retain the UTC midnight key, caller history, GUID snapshots and sender's Locations reads.
- Freeze the local recorder clock at `2030-01-11T08:00:00Z`. Include January 4–11, 2030 and December 27, 2029–January 3, 2030. Match the UTC timestamp encoding of `Reports.date`. For each range place W at L on the first date and V at M on the last. Exclude out-of-range dates. Start each range with a fresh cursor and follow continuation keys through an empty page until no key remains.
- Require `ConsistentRead=true`, unchanged bounds and no location argument or filter on every weekly page. Expect both locations. For a manual generation cache miss, retain `locationId=L` on every page of both ranges and return only W at L. Leave manual consistency unspecified. Reset the clock, recorder and pages. Keep these records separate from the M7 fixture.
- Edit only DATA-REPO-REPORTS in `docs/acceptance-ledger.md`. Preserve the three table bindings, link r1 and r5, and keep the interface and recorder case pending. M7b owns manual HTTP outcomes, calculations and history. M7d owns the actual scans, calculations, mail and zero history writes.
- Only the coordinator edits `docs/build-progress.md`. Record approval before handoff and relay the exact approval and replacement hashes. At close preserve earlier attempts, record actual paths, results, hashes and discrepancies or the stop reason, and update the attempt, current handoff and open work. The developer will request M2b.PLAN-REVIEW r5 directly. M2b.TEST remains pending.

Use `apply_patch` for each owner's edits. At opening, handoff and close reuse the [r3 planner commands](#approved-m2bplan-r3), including the [r1 review PowerShell block](#approved-m2bplan-review-r1). Replace the notification selection with this command.

```powershell
Select-String -Encoding utf8 -LiteralPath docs/acceptance-ledger.md -Pattern 'DATA-REPO-REPORTS|DATA-MAP-REPORTS|DATA-TABLE-REPORTS|DATA-GSI-REPORTS|DATA-VARIANT-SALES-HISTORY'
```

Compare with the opening copies. Expect 197 unique IDs in their original order, 109 unchanged API cases, 88 pending eight-column DATA definitions and no whitespace errors. Keep all other cases, bindings, mapping, history and schema unchanged. Stop on changed inputs outside the declared edits, an extra path, changed scope or command, unexpected result or interruption. No file additions or deletions, tests, builds, implementation, downloads, generation, remote actions, commit, push or deployment.

### Approved M2b.PLAN-REVIEW r4

The developer approved `APPROVE M2b.PLAN-REVIEW r4` for `restaurant_reviewer` to recheck the [feedback creation correction](#m2bplan-r4) and complete the independent review interrupted by the [r3 finding](#m2bplan-review-r3). At `2026-12-14T15:39:50.6496408Z` the coordinator verified HEAD `ce8c2d82b1a908d77b78747e5d5b52e84ed499dd`. Git showed unstaged edits to the ledger and progress log, the untracked plan and no staged paths. `service/deployment_resources.json` was absent.

| Opening input | SHA-256 |
|---|---|
| `docs/plans/M2b.md` | `A957F3F7C4C40B421B9DAB6A87BA21E0AA8F29CCEE4C03E021236838220C4C7B` |
| `docs/acceptance-ledger.md` | `75B09AB9F8DF8FB1A5A01104F09A0FD1DA00E0618BC28F94E2DFBDEC98653E58` |
| `docs/build-progress.md` | `86F58E13D76F06383018440C2E64B4B72EC9BE6EB123361BA4426E312704DC7E` |
| First 17 r1 manifest inputs | `56342011E488318744F735B5CEDA75671211E8C3061176378C195DE2CB0DB483` |
| All 18 r1 manifest inputs | `41BFF24AFE8DC66741200538005980AD6F8DF8650E119F88975A6776DB0B97F5` |
| `docs/build-plan/experience.md` | `AF0E1C9E7A0C583D1379EAA24CA1A9E748D378363668E473E7E7ADB582FFCBF7` |

- Recheck DATA-REPO-FEEDBACK against the plan, table, index, mapping, numeric types and RF acceptance case. Check that the fresh recorder saves Service at `2030-01-10T13:31:00Z` and CuisineExperience one second later under distinct `(reservationId, createdAt)` keys. Verify each field, the Service edit from Prompt service and 3 to Attentive service and 4, its preserved key and null author, the unchanged second row, both queries and fixture reset. Trace concrete writes, duplicate rejection, role and rating checks and HTTP behavior to M6c.
- Recheck the waiter notice save and failure behavior, cross-customer order-line counting and their consumers. Finish tracing all 13 repository interfaces, both mapping directions, pagination, conditional writes, UTC boundaries, numeric states, legacy defaults, guest hashes and owner quantities.
- Compare all 13 Syndicate tables and 14 table-qualified indexes with the packet. Verify ownership, bindings, keys, types, projections, capacity, TTL and autoscaling. Check dependencies, fixture isolation, planned paths and commands and the expected first behavioral failure after compilation.
- Expect 197 unique IDs, 109 unchanged API cases and 88 pending eight-column DATA definitions covering one manifest, 13 tables, 14 indexes, 13 mappings, 13 repositories, 25 numeric codes and nine variants. Distinguish local evidence from later-slice and deployed checks.

Reuse the [r1 PowerShell block](#approved-m2bplan-review-r1) and [r3 additions](#approved-m2bplan-review-r3) in full. Run the inventory through the manifest loop, experience hash and UTC timestamp before logging approval, at handoff and at close. Run the remaining reads, diffs and ledger checks during review with this additional selection.

```powershell
Select-String -Encoding utf8 -LiteralPath docs/acceptance-ledger.md -Pattern 'DATA-REPO-FEEDBACK|DATA-MAP-FEEDBACK|DATA-ENUM-FEEDBACK-|DATA-GSI-FEEDBACK-|DATA-TABLE-FEEDBACK'
```

Only the coordinator edits `docs/build-progress.md` twice with `apply_patch`. Add the active attempt and approved proposal first. Relay the exact approval and replacement hashes. At close add the M2b.PLAN-REVIEW r4 results, preserve earlier attempts, record actual paths, checks, hashes, any finding or stop reason, remaining work and owner. Close the attempt and update Current handoff and Open work.

Expect an empty reviewer source diff and evidence in chat by case ID and file location. No additions, deletions, plan or ledger edits, tests, builds, downloads, generation, caches, cloud calls, billable effects, commit, push or deployment. Account and region do not apply. Stop on the first finding, a changed input outside the declared log edits, an extra path, changed scope or command, unexpected result or interruption. A correction requires a separate planner proposal. A pass leaves M2b.TEST pending a separate proposal.

### Approved M2b.PLAN r4

The developer approved `APPROVE M2b.PLAN r4` for `restaurant_planner` to correct the [M2b.PLAN-REVIEW r3 finding](#m2bplan-review-r3). At `2026-12-14T15:22:35Z` the coordinator completed the opening checks at HEAD `ce8c2d82b1a908d77b78747e5d5b52e84ed499dd`. Git showed unstaged edits to the ledger and progress log, the untracked plan and no staged paths. `service/deployment_resources.json` was absent.

| Opening input | SHA-256 |
|---|---|
| `docs/plans/M2b.md` | `DE3EF3F0625C058F77FC3E41E2E43367BDBF640EDC5FC1A063E6282236DD606F` |
| `docs/acceptance-ledger.md` | `081756D4E0561CEF2987C2BF34D5A6B34BDF1A21F4F707B5B181D23BEE940C37` |
| `docs/build-progress.md` | `66099EB49D4F01267A2BC01550AD04B94AAE744EDFFBDEDFFB12A7F8451F6A19` |
| First 15 fixed inputs in the r1 review manifest | `8416A2EC97DBD43523629091C9EAB6F115C5989B7A932FEBD9920672375E34D5` |
| First 17 inputs | `8A44AB1A698F2B21988C1446F449DA43754EF55E8F12789E67A3FA0D5D9EA29A` |
| All 18 inputs | `953B12D35A7BC334B51022741B8460F0569A2D7FF6249CBEEDA5EBCBD2CEA4B2` |
| `docs/build-plan/experience.md` | `AF0E1C9E7A0C583D1379EAA24CA1A9E748D378363668E473E7E7ADB582FFCBF7` |

- Edit `docs/plans/M2b.md` under Interfaces and consumers. Separate the M6a notice and M6c feedback rows. Keep the notice behavior. Specify a typed save for one new Feedback record in `FEEDBACK_TABLE_NAME`, reservation queries and paged `feedbackGlobalIndex` reads by location and creation time. Edits use both key components and change only comment and rating.
- Start with an empty recording repository for RF at L. At `2030-01-10T13:31:00Z` save Service (type 0, Prompt service, 3, null author). One second later save CuisineExperience (type 1, Seasonal menu, 5). Preserve both distinct (reservationId, createdAt) keys, locationId, nullable userId, comment, rating and type. Edit Service to Attentive service and 4. Expect two rows, the original Service key and null author and an unchanged CuisineExperience row. Reset the clock and recorder.
- M6c owns concrete writes, public creation and reads, duplicate rejection, role and rating checks and authenticated edits. Name M2b.PLAN-REVIEW r4 as the next proposal.
- Edit only `DATA-REPO-FEEDBACK` in `docs/acceptance-ledger.md`. Cover the two saves and edit, retain the queries and link both r1 and r4. Keep the local interface and recorder case pending.
- Only the coordinator edits `docs/build-progress.md`. Record approval before handoff and relay the exact approval and replacement hashes. At close preserve earlier attempts, record actual paths, results, hashes and discrepancies or the stop reason, and update the handoff and open work. Independent review and M2b.TEST require separate proposals.

Use `apply_patch` for each owner's edits. At opening, handoff and close reuse the [r3 planner commands](#approved-m2bplan-r3), including the [r1 review PowerShell block](#approved-m2bplan-review-r1). Replace the notification selection with this command.

```powershell
Select-String -Encoding utf8 -LiteralPath docs/acceptance-ledger.md -Pattern 'DATA-REPO-FEEDBACK|DATA-MAP-FEEDBACK|DATA-ENUM-FEEDBACK-|DATA-GSI-FEEDBACK-|DATA-TABLE-FEEDBACK'
```

Compare with the opening copies. Expect 197 unique IDs in their original order, 109 unchanged API cases, 88 pending eight-column DATA definitions, unchanged feedback mapping, enum, table and index rows and no whitespace errors. Stop on changed inputs outside the declared edits, extra paths, changed commands or scope, unexpected results or interruption. No file additions or deletions, tests, builds, implementation, generation, downloads, remote actions, commit, push or deployment.

### Approved M2b.PLAN-REVIEW r3

The developer approved `APPROVE M2b.PLAN-REVIEW r3` for `restaurant_reviewer` to recheck the [r2 finding](#m2bplan-review-r2) after [M2b.PLAN r3](#m2bplan-r3) and complete the interrupted independent review. At `2026-12-14T15:10:00.5435219Z` the coordinator verified HEAD `ce8c2d82b1a908d77b78747e5d5b52e84ed499dd`. Git showed unstaged edits to the ledger and progress log, the untracked plan and no staged paths. `service/deployment_resources.json` was absent.

| Opening input | SHA-256 |
|---|---|
| `docs/plans/M2b.md` | `DE3EF3F0625C058F77FC3E41E2E43367BDBF640EDC5FC1A063E6282236DD606F` |
| `docs/acceptance-ledger.md` | `081756D4E0561CEF2987C2BF34D5A6B34BDF1A21F4F707B5B181D23BEE940C37` |
| `docs/build-progress.md` | `ABA732C12C049A495CEE09F91239956D3265027C9CB9C09B2456093CFEA91FB8` |
| First 17 r1 manifest inputs | `8A44AB1A698F2B21988C1446F449DA43754EF55E8F12789E67A3FA0D5D9EA29A` |
| All 18 r1 manifest inputs | `1B05A70D3A303E3FC1129ACDB7968AB6389443350839234DEB04AC56E4E8AA02` |
| `docs/build-plan/experience.md` | `AF0E1C9E7A0C583D1379EAA24CA1A9E748D378363668E473E7E7ADB582FFCBF7` |

- Recheck DATA-REPO-NOTIFICATIONS against the plan, mapping and optional references. Check the separate typed save to `notificationsTable` on fresh recorders. Success preserves the identifiers, unread status, timestamp and message. A failed save propagates the storage error and leaves no notice. Retain point lookup, read updates and paged unread retrieval.
- Keep the M2b three-guest fixture separate from M4d's solo booking. Trace the order-first write, HTTP 201 and one notice, SOLO-NOTICE with HTTP 500 and the surviving order but no notice, repeat HTTP 400 and the waiter exception. M4d owns these observations.
- Recheck the order-line correction and all consumers. Compare 13 tables and 14 indexes with the contract. Trace mappings, repository interfaces, conditional writes, pagination, UTC boundaries, numeric states, legacy defaults, guest hashes and owner quantities. Check fixture isolation, dependencies, target paths, verification commands and the expected first behavioral failure after compilation.
- Expect 197 unique IDs, 109 unchanged API cases and 88 pending eight-column DATA definitions covering one manifest, 13 tables, 14 indexes, 13 mappings, 13 repositories, 25 numeric codes and nine variants. Distinguish local evidence from later-slice and deployed checks.

Reuse the [approved r1 PowerShell block](#approved-m2bplan-review-r1). Run the inventory through the manifest loop before logging approval, at handoff and at close. Include the first two commands below at each checkpoint. Run the remaining r1 reads and ledger checks during review with the additional commands below.

```powershell
Get-FileHash -LiteralPath docs/build-plan/experience.md -Algorithm SHA256
[DateTime]::UtcNow.ToString('o')
Get-Content -Encoding utf8 -LiteralPath docs/build-plan/experience.md
Select-String -Encoding utf8 -LiteralPath docs/acceptance-ledger.md -Pattern 'DATA-REPO-(NOTIFICATIONS|DISHES|ORDERS)|DATA-MAP-NOTIFICATIONS|DATA-VARIANT-UNREAD-NOTICE'
git @g diff -- docs/acceptance-ledger.md docs/build-progress.md
$storage = Get-Content -Encoding utf8 -LiteralPath docs/acceptance-ledger.md |
  Where-Object { $_ -match '^\| `DATA-' }
$storage.Count
$storage | Where-Object { ($_ -split '\|').Count -ne 10 -or ($_ -split '\|')[6].Trim() -ne 'Pending' }
```

Only the coordinator edits `docs/build-progress.md` with `apply_patch` twice. Record the active attempt and approved proposal first. Relay the exact approval and replacement hashes. At close preserve earlier attempts, record actual paths, checks, hashes, findings or stop reason, remaining work and owner, and update the attempt, current handoff and open work.

Expect an empty reviewer source diff and evidence in chat by case ID and file location. No additions, deletions, ledger edits, tests, builds, downloads, generation, caches, AWS calls, billable effects, commit, push or deployment. Account and region do not apply. Stop on a finding, changed input outside the declared log edits, extra path, changed scope or command, unexpected result or interruption. A correction requires a separate planner proposal. A pass leaves M2b.TEST pending a separate proposal.

### Approved M2b.PLAN r3

The developer approved `APPROVE M2b.PLAN r3` for `restaurant_planner` to correct the [M2b.PLAN-REVIEW r2 finding](#m2bplan-review-r2). At `2026-12-14T14:58:47.6538082Z` the coordinator completed the opening checks at HEAD `ce8c2d82b1a908d77b78747e5d5b52e84ed499dd`. Git showed unstaged edits to the ledger and progress log, the untracked plan and no staged paths. `service/deployment_resources.json` was absent.

| Opening input | SHA-256 |
|---|---|
| `docs/plans/M2b.md` | `34840D5D235D9D15D6EB8E55DD91C555614A0E490003A82EF475E915BB928429` |
| `docs/acceptance-ledger.md` | `453704EF0F41187CC18242425D5B9713011DD74A58962192A2631755F854A473` |
| `docs/build-progress.md` | `C2C243F5C9C804584D381F4D0D8E73A35D68EB5B4CD1A8601A6B8858FDD03FD8` |
| First 15 fixed inputs in the r1 review manifest | `8416A2EC97DBD43523629091C9EAB6F115C5989B7A932FEBD9920672375E34D5` |
| First 17 inputs | `0573D667E073C399144BAC004B88900711936C2D9F8021AF7C1F5861F182759C` |
| All 18 inputs | `65ADC6157E2C1746C64A779F80A28BA430F05EF09BA3E1AF3FB88EE838087554` |
| `docs/build-plan/experience.md` | `AF0E1C9E7A0C583D1379EAA24CA1A9E748D378363668E473E7E7ADB582FFCBF7` |

- Edit `docs/plans/M2b.md` under Interfaces and consumers. Specify a typed save of a new unread waiter notice in `notificationsTable` independent of the order write. Use a fresh recording repository for each outcome. Preserve id N, userId W, orderId O, reservationId R, isRead false, createdAt `2030-01-07T10:00:00Z` and a message with table 4, three guests, 17:00 UTC and 2 × Spring Salad. A storage error before saving reaches the caller and leaves no notice.
- Keep M4d's solo booking R1 at T1 with one seat separate from the M2b fixture. M4d checks customer order creation before the notice, HTTP 201 and one notice, and SOLO-NOTICE with HTTP 500, the original order still readable by R1, no new notice and HTTP 400 on repeat. Waiter creation during service skips the notice. Name M2b.PLAN-REVIEW r3 as the next proposal.
- Edit only `DATA-REPO-NOTIFICATIONS` in `docs/acceptance-ledger.md`. Cover both recorder outcomes and retain point access, read updates and paged unread lookup in repository order. Preserve the r1 link and add the r3 approval link. Keep the mapping and optional reference cases unchanged.
- Only the coordinator edits `docs/build-progress.md`. Record approval before handoff and relay the exact approval and replacement hashes. At close preserve previous attempts, record actual paths, results, hashes and discrepancies or the stop reason, and update the handoff and open work. The developer will request independent review separately. M2b.TEST remains pending.

Use `apply_patch` for each owner's edits. At opening, handoff and close reuse the [r1 review PowerShell block](#approved-m2bplan-review-r1) with `$g = @('--no-optional-locks','-c','safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty')` and `foreach ($last in 14,16,17)`. Include the following commands.

```powershell
Get-FileHash -LiteralPath docs/build-plan/experience.md -Algorithm SHA256
Get-Content -Encoding utf8 -LiteralPath docs/plans/M2b.md
Select-String -LiteralPath docs/acceptance-ledger.md -Pattern 'DATA-REPO-NOTIFICATIONS|DATA-MAP-NOTIFICATIONS|DATA-VARIANT-UNREAD-NOTICE'
git @g diff -- docs/acceptance-ledger.md docs/build-progress.md
$storage = Get-Content -Encoding utf8 -LiteralPath docs/acceptance-ledger.md |
  Where-Object { $_ -match '^\| `DATA-' }
$storage.Count
$storage | Where-Object { ($_ -split '\|').Count -ne 10 -or ($_ -split '\|')[6].Trim() -ne 'Pending' }
```

Compare with the opening copies. Expect 197 unique IDs in the original order, 109 unchanged API cases, 88 pending eight-column DATA definitions and no whitespace errors. Stop on changed inputs outside the declared edits, an extra path, unexpected result, changed scope or interruption. No file additions or deletions, tests, builds, implementation, downloads, generation, remote actions, commit, push or deployment.

### Approved M2b.PLAN-REVIEW r2

The developer approved `APPROVE M2b.PLAN-REVIEW r2` for `restaurant_reviewer` to recheck the [r1 finding](#m2bplan-review-r1) after [M2b.PLAN r2](#m2bplan-r2) and complete the independent offline review. At `2026-12-14T14:46:11.1110447Z` the coordinator verified HEAD `ce8c2d82b1a908d77b78747e5d5b52e84ed499dd`. Git showed unstaged edits to the ledger and progress log, the untracked plan and no staged paths. `service/deployment_resources.json` was absent.

| Opening input | SHA-256 |
|---|---|
| `docs/plans/M2b.md` | `34840D5D235D9D15D6EB8E55DD91C555614A0E490003A82EF475E915BB928429` |
| `docs/acceptance-ledger.md` | `453704EF0F41187CC18242425D5B9713011DD74A58962192A2631755F854A473` |
| `docs/build-progress.md` | `E79DF4819C88A0DD6545AB61AC96A45CCB0D156CF8F1110603B7E067E79B1969` |
| First 17 r1 manifest inputs | `0573D667E073C399144BAC004B88900711936C2D9F8021AF7C1F5861F182759C` |
| All 18 r1 manifest inputs | `01854A2493251973C5889548D315DCA37701EAB397BE93BD754C21601B7BCF1A` |
| `docs/build-plan/experience.md` | `AF0E1C9E7A0C583D1379EAA24CA1A9E748D378363668E473E7E7ADB582FFCBF7` |

- Recheck the plan, DATA-REPO-ORDERS and DATA-REPO-DISHES. Verify a read-only scan across customers and reservations, repeated dish IDs, continuation through an empty page and customer privacy. Salad quantities 3 and 1 yield two lines. Bowl quantity 5 yields one. Check both M3e popularity sorts for anonymous `GET /dishes` and the separate catalog scan order for `GET /dishes/popular`.
- Compare all 13 Syndicate tables and 14 table-qualified indexes with the packet. Check keys, types, bindings, projections, capacity, TTL and autoscaling. Trace both mapping directions and all 13 repository interfaces, including paging, conditional submission, UTC dates, numeric states, legacy defaults, guest hashes and owner quantities. Check consumers, fixture isolation, dependencies, target paths, verification commands and the planned first failure after compilation.
- Expect 197 unique IDs, 109 unchanged API cases and 88 eight-column DATA cases with pending local results. Check one manifest, 13 tables, 14 indexes, 13 mappings, 13 repositories, 25 numeric codes and nine variants. Distinguish local, later-slice and deployed observations.

Reuse the [approved r1 PowerShell block](#approved-m2bplan-review-r1). Run the inventory and hashes through the `foreach ($last in 16,17)` loop before logging approval, at handoff and at close. Include the first two commands below at each checkpoint. Run the remaining r1 reads and ledger checks during review with the additional reads below.

```powershell
Get-FileHash -LiteralPath docs/build-plan/experience.md -Algorithm SHA256
[DateTime]::UtcNow.ToString('o')
Get-Content -Encoding utf8 -LiteralPath docs/build-plan/experience.md
Select-String -Encoding utf8 -LiteralPath docs/acceptance-ledger.md -Pattern 'DATA-REPO-(DISHES|ORDERS)'
git @g diff -- docs/acceptance-ledger.md docs/build-progress.md
```

Only the coordinator edits `docs/build-progress.md` using `apply_patch` twice. Record approval, proposal and active attempt first, then relay the exact approval and replacement hashes. At close preserve earlier attempts, record actual paths, results, hashes, discrepancies and pending checks, close the attempt and update the handoff and open work.

Expect an empty reviewer source diff and evidence in chat by case ID and file location. No files added or deleted, ledger edits, tests, builds, downloads, generation, caches, AWS calls or billable effects. Account and region do not apply. Stop on changed inputs outside the declared log edits, extra paths, changed scope or command, unexpected result or interruption. A finding returns to the planner under a separate proposal. A pass permits a separate M2b.TEST r1 proposal on request.

### Approved M2b.PLAN r2

The developer approved `APPROVE M2b.PLAN r2` for `restaurant_planner` to address the [M2b.PLAN-REVIEW r1 finding](#m2bplan-review-r1). At `2026-12-14T14:23:33Z` the coordinator verified HEAD `ce8c2d82b1a908d77b78747e5d5b52e84ed499dd`. Git showed unstaged edits to the ledger and progress log, the untracked plan and no staged paths. `service/deployment_resources.json` was absent.

| Opening input | SHA-256 |
|---|---|
| `docs/plans/M2b.md` | `7390531E324EF0408563694BE83DBE2F734786AAC512BDE588AA8E476F83F083` |
| `docs/acceptance-ledger.md` | `5F640E72076148948DF2928AFF77FAD9056A2673EB253DDCA74B985D2A06F128` |
| `docs/build-progress.md` | `6A34A9694CC3B256B9C4C343CD56B2BAAFFC539E89C30E2601B359055E273E9A` |
| First 15 fixed inputs in the r1 review manifest | `8416A2EC97DBD43523629091C9EAB6F115C5989B7A932FEBD9920672375E34D5` |
| All 18 r1 review inputs | `F11127AD4A24746F73B3ADD7CCBE6DA9BB958272E4AE50021294FEB79DE86BD2` |
| `docs/build-plan/experience.md` | `AF0E1C9E7A0C583D1379EAA24CA1A9E748D378363668E473E7E7ADB582FFCBF7` |

- Edit `docs/plans/M2b.md` under Interfaces and consumers. Specify a read-only paged scan of `ordersTable` across customers and reservations. Return one dish ID per stored order line, preserving repeats and continuation keys. Keep customer data private. Retain all point reads, index queries, specialty reads and guest fallback. Link the correction to r2 and name the next review revision.
- Use fresh recording pages with the existing synthetic clock. Order O for C and R contains salad ×3 and bowl ×5. An empty page has a continuation key. Order OX for X and RX contains salad ×1. Expect two salad IDs and one bowl ID. M3e owns both popularity sorts for anonymous `GET /dishes`. Anonymous `GET /dishes/popular` returns the full catalog in scan order without needing Orders.
- Edit only `DATA-REPO-ORDERS` and `DATA-REPO-DISHES` in `docs/acceptance-ledger.md` to specify these capabilities. Keep the eight columns, stable IDs, r1 links, pending local results and local-only classification. Add r2 approval links. Expect 197 unique IDs, 109 unchanged API cases and 88 pending DATA definitions.
- Only the coordinator edits `docs/build-progress.md`. Record approval before handoff and relay the exact approval and replacement progress hash. At close preserve previous attempts, record actual paths, results, hashes and discrepancies, and update the handoff and open work. On success, the next proposal on request is an independent M2b.PLAN-REVIEW r2 recheck by `restaurant_reviewer` to complete the interrupted review. M2b.TEST remains pending.

Use `apply_patch` for each owner's edits. Reuse the [approved r1 review PowerShell commands](#approved-m2bplan-review-r1) with `foreach ($last in 14,16,17)` for the manifest hashes. Include the following commands.

```powershell
Get-FileHash -LiteralPath docs/build-plan/experience.md -Algorithm SHA256
Get-Content -Encoding utf8 -LiteralPath docs/plans/M2b.md
Select-String -LiteralPath docs/acceptance-ledger.md -Pattern 'DATA-REPO-(DISHES|ORDERS)'
git @g diff -- docs/acceptance-ledger.md docs/build-progress.md
```

Check the inventory and hashes at opening, handoff and close. Allow only the declared edits. Stop on changed inputs, extra paths, an unexpected result or interruption. No file additions or deletions, tests, implementation, downloads, generated files, AWS actions or billable effects. Account and region do not apply.

### Approved M2b.PLAN-REVIEW r1

The developer approved `APPROVE M2b.PLAN-REVIEW r1` for `restaurant_reviewer`. M2b.PLAN r1 passed. At `2026-12-14T14:13:15Z` the coordinator verified HEAD `ce8c2d82b1a908d77b78747e5d5b52e84ed499dd`. Git showed unstaged edits to the ledger and progress log, the untracked plan and no staged paths. `service/deployment_resources.json` was absent.

| Opening input | SHA-256 |
|---|---|
| `docs/plans/M2b.md` | `7390531E324EF0408563694BE83DBE2F734786AAC512BDE588AA8E476F83F083` |
| `docs/acceptance-ledger.md` | `5F640E72076148948DF2928AFF77FAD9056A2673EB253DDCA74B985D2A06F128` |
| `docs/build-progress.md` | `F8FD572E4250DB5A01276C3D356F7CAE8CB1F2849CFDE3BE5393B5365233883A` |
| First 17 files in the manifest below | `A661996832DCDC8D09F2EAB66952284604263AB61CD0A04823C827111898E692` |
| All 18 files | `03CF431EF84427670EFB5C56CE9F77E63F31909D23B14F3CFB7579A4973721C4` |

Independently review the storage plan and 88 ledger definitions offline against the approved plan, build packet and M2a contracts.

- Compare the 13 tables and 14 table-qualified indexes with `platform.md`. Verify Syndicate ownership, key names and types, projections, capacity, TTL and autoscaling.
- Trace both mapping directions, 13 repository interfaces, paging, conditional submission, UTC dates, numeric states, legacy values, guest hashes and owner quantities. Check fixture isolation, dependencies, consumers, implementation paths, verification commands and the planned first failure after successful compilation.
- Expect 197 unique IDs. Preserve all 109 API definitions and check 88 eight-column storage cases covering one manifest, 13 tables, 14 indexes, 13 mappings, 13 repositories, 25 numeric codes and nine variants. Distinguish local, later-slice and deployed observations. All 88 local results remain pending.

Use the inventory and hashes before logging approval, at handoff and at close. Only the coordinator edits this log with `apply_patch` twice. Record the active attempt and approval first. Relay the exact approval and replacement hashes to the reviewer. At close, preserve earlier attempts, record actual paths, hashes, checks, findings or stop reason and pending work, close the attempt and update the handoff and open work.

```powershell
$g = @('-c','safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty','--no-optional-locks')
git @g rev-parse --verify HEAD
git @g status --porcelain=v1 --untracked-files=all
git @g diff --cached --name-status
git @g diff --check
Test-Path -LiteralPath service/deployment_resources.json
$paths = @(
  'AGENTS.md','.codex/agents/restaurant-planner.toml',
  '.agents/skills/propose-diff/SKILL.md',
  '.agents/skills/restaurant-contract/SKILL.md',
  '.agents/skills/restaurant-platform-proof/SKILL.md',
  'docs/build-plan/README.md','docs/build-plan/api-contract.md',
  'docs/build-plan/platform.md','docs/build-plan/acceptance.md',
  'docs/plans/M2a.md','service/Directory.Build.props',
  'service/dnapp/lambdas/api-handler/APIHandler.csproj',
  'service/dnapp/lambdas/api-handler/WireContracts.cs',
  'service/tests/Restaurant.Tests/Restaurant.Tests.csproj',
  '.codex/agents/restaurant-reviewer.toml','docs/plans/M2b.md',
  'docs/acceptance-ledger.md','docs/build-progress.md'
)
$rows = foreach ($path in $paths) {
  (Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash + '  ' + $path
}
$rows
foreach ($last in 16,17) {
  $bytes = [Text.Encoding]::UTF8.GetBytes(($rows[0..$last] -join "`n") + "`n")
  [BitConverter]::ToString([Security.Cryptography.SHA256]::Create().ComputeHash($bytes)).Replace('-','')
}
Get-Content -Encoding utf8 -LiteralPath $paths
git @g diff -- docs/acceptance-ledger.md
Select-String -LiteralPath docs/plans/M2b.md -Pattern '[ \t]+$'
$ids = Select-String -LiteralPath docs/acceptance-ledger.md -Pattern '^\| `((?:DATA|API)-[A-Z0-9-]+)`' |
  ForEach-Object { $_.Matches[0].Groups[1].Value }
$ids.Count
$ids | Group-Object | Where-Object Count -ne 1
$ids | Group-Object { ($_ -split '-')[0..1] -join '-' }
```

Expect an empty reviewer source diff and findings in chat by case ID and file location. No files added or deleted, ledger edits, tests, downloads, generated files, caches, cloud calls or billable effects. Account and region do not apply. Stop on changed inputs outside the declared log edits, extra paths, an unexpected result, changed scope or interruption. A pass permits a separate M2b.TEST r1 proposal on request. Findings return to the planner under a separate proposal.

### Approved M2b.PLAN r1

The developer approved `APPROVE M2b.PLAN r1` for `restaurant_planner`. M2a.REVIEW r1 passed with 109 local definitions, 273 passing tests and no findings. At `2026-12-14T13:39:01Z` the coordinator verified HEAD `ce8c2d82b1a908d77b78747e5d5b52e84ed499dd`. Git reported no staged, unstaged or untracked paths. Both `docs/plans/M2b.md` and `service/deployment_resources.json` were absent.

| Opening input | SHA-256 |
|---|---|
| First 14 files in the manifest below | `8CDD80370A601063381FC864BA8887FD9E447736DD1D7899179A976821FBB6DF` |
| `docs/acceptance-ledger.md` | `ADE7F177DD3D0F6811EF116CB0308FA9DF3C1D28A91E18E0A768F446E8CF8030` |
| `docs/build-progress.md` | `38FD9FBACEF0E0471A15B2F77C31292B9C99E7E414933A8D265872E87C027D4F` |
| All 16 files | `E8C6733F8A172A1420A49A7E2F855AB08DF47AF85F853AD8D44B63080AEC6759` |

The coordinator uses `apply_patch` to record the active attempt and this approval after matching the opening inventory and hashes. Relay the exact approval and replacement progress hash to the planner. At handoff allow only that progress edit. Use `apply_patch` for the two planner files.

- Add `docs/plans/M2b.md`. Cover the 13 Syndicate tables, 14 indexes, stored attributes, repository interfaces, synthetic fixtures, consumers, implementation targets and verification commands. Specify on-demand capacity for GuestSessions and its indexes, provisioned 1/1 for the rest, ALL projections, disabled TTL and autoscaling, and numeric keys only for tableNumber. Distinguish storage records from wire DTOs, UTC report midnight from history dates and feedback timestamps, bonus defaults, guest hashes and empty owner dishes.
- Edit `docs/acceptance-ledger.md`. Append 88 permanent eight-column definitions after API-WIRE-XLS, preserving all 109 M2a cases. Include one DATA-MANIFEST-SET, 13 DATA-TABLE, 14 DATA-GSI, 13 DATA-MAP, 13 DATA-REPO, 25 DATA-ENUM and nine DATA-VARIANT cases. Check both raw mapping directions, paged reads, exact keys, the conditional submission boundary and each numeric state. The variants cover an empty specialty list, walk-in, legacy order, discount, dessert, owner marker, submitted guest, unread notification and Sales history.
- Edit `docs/build-progress.md` again at close. Preserve earlier attempts, close the active row, record the actual paths, counts, hashes, check outcomes and discrepancies, update the handoff and replace the open-work row with the next action. Leave unfinished work pending.

Use fresh synthetic fixtures per case, a clock at `2030-01-07T10:00:00Z`, booking day `2030-01-10`, recording dependencies and zero external effects. Identify sources, actors, credentials, entry points, HTTP applicability, effects, planned tests and pending local and deployed observations. Explain local-only cases. M2b owns no HTTP operations. M2c owns function manifests and gateway bindings. M5e verifies the transaction, rollback and merged quantities. M6–M7 verify completion and reporting calculations. M8–M9 supply remote evidence.

Sample ledger additions and conditional closing progress edits follow.

```diff
+## M2b — storage declarations and mappings
+| `DATA-TABLE-ORDERS` · Orders | M2b.TEST | Local manifest reader, no credentials | Orders has partition orderId S and sort customerId S, provisioned 1/1, TTL and autoscaling disabled. No writes. | StorageManifestTests.cs | Pending | Pending · deployed schema | [PLAN r1](build-progress.md#approved-m2bplan-r1) |
+| `DATA-VARIANT-LEGACY-ORDER` · Stored values | M2b.TEST | Local mapper, O/C without groupBonusTier, discountPercent or createdAt | Read null tier and zero percent. Missing creation time is accepted. No writes. | StorageMappingTests.cs | Pending | Local only · synthetic legacy input | [PLAN r1](build-progress.md#approved-m2bplan-r1) |

+- M2b.PLAN r1 passed. The storage plan and 88 definitions are ready for independent plan review.
+### M2b.PLAN r1
+<Actual paths, counts, hashes, command outcomes and discrepancies>
-| M2b.PLAN r1 | M2a.REVIEW r1 passed with no findings. | Storage planning is pending. | On the developer's request, `restaurant_planner` proposes M2b.PLAN r1 in chat. |
+| M2b.PLAN-REVIEW r1 | M2b.PLAN r1 passed. | Independent review pending. | On request, `restaurant_reviewer` proposes the review. |
```

Use the following PowerShell at the applicable opening, handoff and closing points. Read back the planner documents and compare every schema row and index with `docs/build-plan/platform.md`. Expect 197 unique IDs, two tracked Markdown edits, one new plan, an empty staging area, no whitespace errors and no service changes. Stop on changed inputs, extra paths, unexpected results or interruption.

```powershell
$g = @('-c','safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty','--no-optional-locks')
git @g rev-parse --verify HEAD
git @g status --porcelain=v1 --untracked-files=all
Test-Path -LiteralPath docs/plans/M2b.md
Test-Path -LiteralPath service/deployment_resources.json

$paths = @(
  'AGENTS.md','.codex/agents/restaurant-planner.toml',
  '.agents/skills/propose-diff/SKILL.md',
  '.agents/skills/restaurant-contract/SKILL.md',
  '.agents/skills/restaurant-platform-proof/SKILL.md',
  'docs/build-plan/README.md','docs/build-plan/api-contract.md',
  'docs/build-plan/platform.md','docs/build-plan/acceptance.md',
  'docs/plans/M2a.md','service/Directory.Build.props',
  'service/dnapp/lambdas/api-handler/APIHandler.csproj',
  'service/dnapp/lambdas/api-handler/WireContracts.cs',
  'service/tests/Restaurant.Tests/Restaurant.Tests.csproj',
  'docs/acceptance-ledger.md','docs/build-progress.md'
)
$rows = foreach ($path in $paths) {
  (Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash + '  ' + $path
}
$rows
foreach ($last in 13,15) {
  $bytes = [Text.Encoding]::UTF8.GetBytes(($rows[0..$last] -join "`n") + "`n")
  [BitConverter]::ToString([Security.Cryptography.SHA256]::Create().ComputeHash($bytes)).Replace('-','')
}

Get-Content -Encoding utf8 -LiteralPath docs/plans/M2b.md,docs/acceptance-ledger.md

$ids = Select-String -Path docs/acceptance-ledger.md -Pattern '^\| `((?:DATA|API)-[A-Z0-9-]+)`' |
  ForEach-Object { $_.Matches[0].Groups[1].Value }
$ids.Count
$ids | Group-Object | Where-Object Count -ne 1
$ids | Group-Object { ($_ -split '-')[0..1] -join '-' }

git @g diff --check
git @g diff --name-status
git @g diff --cached --name-status
git @g ls-files --others --exclude-standard

Select-String -Path docs/plans/M2b.md -Pattern '[ \t]+$'
Get-FileHash -Algorithm SHA256 -LiteralPath docs/plans/M2b.md,docs/acceptance-ledger.md,docs/build-progress.md
```

Document later targets under `service/tests/Restaurant.Tests/` for StorageManifestTests.cs, StorageMappingTests.cs and StorageRepositoryTests.cs. The first behavioral failure must identify the missing 13-table declaration after successful restore and compilation. Future implementation covers `service/deployment_resources.json`, API `Storage/` entities, mapping and repository interface files, the API project and affected NuGet locks. Document the following commands for separately approved work.

```powershell
dotnet restore service/Restaurant.slnx --locked-mode
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build
```

This step has no deletions, generated files, dependency changes, downloads, test runs, AWS calls, commits or deployments. Account alias and region do not apply. Independent plan review requires a separate proposal on request.

### Approved M2a.REVIEW r1

The developer approved `APPROVE M2a.REVIEW r1` for `restaurant_reviewer`. At `2026-12-14T13:02:57Z`, HEAD was `a6f878695994147dd90a5db79df0450e12128033`. The two unstaged edits were `docs/build-progress.md` and `service/dnapp/lambdas/api-handler/Function.cs`. The four untracked additions were `service/openapi.json` and `RouteRegistry.cs`, `RouteDispatcher.cs` and `WireContracts.cs` in the same Lambda directory. The index was empty. All seven Git checks exited 0. Git issued LF-to-CRLF notices for the two edits.

The opening SHA-256 for this log was `71B39A6CC903E68167F8A610E7076FBA3D9C1416A0907D6F6984DD8F3E713155`. The reviewer definition `.codex/agents/restaurant-reviewer.toml` had SHA-256 `654ABFA5FB35D83510BAC8325F863DC3BCD5F801296FC2C5A435927D54AAED7D`. The [BUILD r1 manifest](#approved-m2abuild-r1) for the 32 fixed inputs including tests and four service locks was `6189F97E85C246950B9BB4AE968F1D1B43740ED166BE97CD2727F4E0B2000FEB`. All five production files matched their individual [BUILD r1 hashes](#m2abuild-r1).

Only the coordinator edits this log, twice with `apply_patch`. Record approval and pass the new hash to the reviewer. After review, record actual paths, closing hashes, case IDs, exits, warnings, counts, findings with file and line references and pending checks. Update Current handoff and Open work. Preserve earlier attempts. Expect an empty reviewer diff for source, tests, ledger and lockfiles, with no additions or deletions.

At opening, handoff and close, use `git --no-optional-locks -c safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty` with `rev-parse --verify HEAD`, `status --porcelain=v1 -uall`, `diff --name-status`, `diff --cached --name-status`, `diff --check`, `ls-files --others --exclude-standard` and `ls-files -- service`. Repeat `Get-FileHash -Algorithm SHA256` and the BUILD r1 ordinal UTF-8 manifest procedure. Only the approval entry may change the handoff log hash. Inspect the inputs with the same Git prefix and `diff -- service`, `Get-Content -Encoding utf8` and `Select-String -Encoding utf8`.

Compare all five production files and the reviewed tests with the approved BUILD scope, M2a plan, eight contract tables and 109 ledger definitions. Independently check the registry and OpenAPI for omissions, duplicates and extras, 69 operations, 51 public paths, 41 Cognito and 28 NONE operations, five guest bearer descriptions, both location mappings, parameters, security, statuses, schemas and the direct registration Message reference and target.

Trace the shared matcher through FunctionHandler, both literal probes returning 200 with one injected literal call, captures, isolation, credentials, 404, domain errors and generic 500. Check wire casing, numeric values, omitted and null fields, media types, CSV/PDF/XLS bytes, encoding and first-row filenames. Verify fresh synthetic fixtures, a fixed UTC clock where applicable and zero application writes, messages, mail or external calls. Gateway and deployed checks are outside M2a.

Run once from the repository root.

```powershell
dotnet restore service/Restaurant.slnx --locked-mode
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --logger 'console;verbosity=detailed'
```

Expect three zero exits, four projects built without warnings or errors and 273 passes including the three scaffold cases, with zero failures or skips. Restore may fetch locked NuGet packages on cache misses. Expected outputs include NuGet caches, ignored project `obj/` and `bin/Debug/net10.0/` files and runner temporary files. Stop on any changed input, extra path, unexpected result or interruption. Fixes and retries require separate approval.

### Approved M2a.BUILD r2

The developer approved `APPROVE M2a.BUILD r2` for `restaurant_builder`. Resume at locked restore against the five recovered r1 production files. At `2026-12-14T12:35:56Z`, HEAD was `a6f878695994147dd90a5db79df0450e12128033`. The two unstaged edits were this log and `service/dnapp/lambdas/api-handler/Function.cs`. The four untracked additions were `service/openapi.json` and `RouteRegistry.cs`, `RouteDispatcher.cs` and `WireContracts.cs` in the same Lambda directory. The index was empty. Git's whitespace check passed with LF-to-CRLF notices for the two tracked edits.

The opening SHA-256 for this log was `8D3216B5017976279F6CA5C1832EF222CEADA5395703C9B2229903BF74D9E95F`. All five production hashes matched the [r1 results](#m2abuild-r1). The [r1 manifest procedure](#approved-m2abuild-r1) yielded `6189F97E85C246950B9BB4AE968F1D1B43740ED166BE97CD2727F4E0B2000FEB` for the 32 fixed inputs, including the reviewed tests and four service locks.

The coordinator edits only `docs/build-progress.md` twice with `apply_patch`. Record the approval and verified baseline here, then relay the actual post-entry hash with approval. Append the actual paths, exits, warnings, counts, ledger outcomes and closing hashes under Check results. Update the handoff and open work with the first pending check or next proposal. The expected incremental production, test and dependency diff is empty.

At handoff and close, use `git --no-optional-locks -c safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty` with `rev-parse --verify HEAD`, `status --porcelain=v1 -uall`, `diff --name-status`, `diff --cached --name-status`, `diff --check` and `ls-files --others --exclude-standard`. Compare the five production files, 32 fixed inputs and handoff log hash using `Get-FileHash -Algorithm SHA256` and the r1 manifest procedure. Expect the same six paths and line-ending notices.

Run once from the repository root with .NET SDK 10.0.404.

```powershell
dotnet restore service/Restaurant.slnx --locked-mode
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --logger 'console;verbosity=detailed'
```

Expect three zero exits, four projects built with zero warnings and errors, and 273 passed, zero failed and zero skipped including the three scaffold cases. Report outcomes for all 109 local ledger definitions covering the 69 declarations, 51 public paths, 41 Cognito and 28 NONE operations, both location mappings, routing, isolation, credentials, errors and wire formats. Both literal probes must return 200 and the injected popular handler must run once. Synthetic fixtures use fresh recorders and the fixed UTC clock where applicable, with zero application storage writes, messages, emails or external calls.

Restore may fetch locked NuGet packages on cache misses. Build and test may write ignored bin/, obj/ and runner temporary files. Stop on changed inputs, an extra path, interruption or an unexpected result and report the first pending check. A pass permits a separate M2a.REVIEW r1 proposal.

### Approved M2a.BUILD r1

The developer approved `APPROVE M2a.BUILD r1` for `restaurant_builder`. At opening, HEAD was `a6f878695994147dd90a5db79df0450e12128033`. The sole unstaged edit was this log. The index and untracked inventories were empty, and all four proposed additions were absent. The whitespace check passed with Git's LF-to-CRLF notice for this log. The independent r11 test review traced 109 ledger definitions. Its full run recorded 93 passes and 180 pre-BUILD failures among 273 tests (70 registry, 74 public OpenAPI, 34 injection and two literal-route 404s).

| Opening input | SHA-256 |
|---|---|
| This log | `51901F03610D7B11E25553ADBF3CEC8C9ADE69F3665BCA8E1A761058BB39DA5A` |
| API Lambda `Function.cs` | `2EDC8FB2054735C7D80B081A9835825DF21A3E5DB607FE1665153E454DBFB57E` |
| `docs/plans/M2a.md` | `12FE08A245A8E88E9BF07185499097ADDA42F260DF2D98D9724D94741C5A29DC` |
| `docs/acceptance-ledger.md` | `ADE7F177DD3D0F6811EF116CB0308FA9DF3C1D28A91E18E0A768F446E8CF8030` |
| 32 fixed inputs | `6189F97E85C246950B9BB4AE968F1D1B43740ED166BE97CD2727F4E0B2000FEB` |

The manifest includes the 18 other tracked service files, `AGENTS.md`, the builder definition, the propose-diff and restaurant-contract skills, `.gitignore`, `global.json`, the M2a plan, the ledger and the six build-plan Markdown guides. Hash the UTF-8 concatenation of rows in ordinal path order. Each row contains an uppercase SHA-256, two spaces, a forward-slash repository path and LF. The coordinator relays the actual progress hash after this entry for the builder's checks at handoff and close.

| Action | Approved path | Intended change |
|---|---|---|
| Add | `service/openapi.json` | Author the public OpenAPI 3.0 document from the eight contract tables. Declare 69 operations across 51 paths, 41 Cognito requirements, 28 empty security arrays, five guest-session bearer descriptions and both public location `{id}` mappings. Include parameters, required and nullable fields, statuses, errors, schemas, alternate bodies, media types and download headers. |
| Add | `service/dnapp/lambdas/api-handler/RouteRegistry.cs` | Expose read-only method, template, gateway access and applicable body type for all 69 operations. Build the route index once and retain the two handler-side `{locationId}` mappings. |
| Add | `service/dnapp/lambdas/api-handler/RouteDispatcher.cs` | Share a method and whole-path matcher across default and injected handlers. Normalize method and trailing slashes, compare literals case-sensitively, prefer literal matches and bind one nonempty segment per parameter. Keep captures, query, raw and bound body, headers and claims invocation-local. Return the specified JSON 404, pass through domain failures and return a generic 500 on an unexpected fault. |
| Add | `service/dnapp/lambdas/api-handler/WireContracts.cs` | Define request and response DTOs, binding, DomainException and WireResponse JSON, text and download factories. Preserve casing, numeric states, omitted defaults and explicit nulls. Support quoted JSON strings, bare text, UTF-8 CSV and base64 PDF/XLS with format-specific MIME types and first-row date filenames. |
| Edit | `service/dnapp/lambdas/api-handler/Function.cs` | Connect the default constructor to the production dispatcher, add the reviewed handler dictionary constructor and retain the existing delegate constructor and FunctionHandler signature. |
| Edit | `docs/build-progress.md` | Coordinator records approval and opening baseline, then appends actual paths, hashes, case outcomes, warnings and next action after execution. Preserve earlier attempts. |

Representative Function.cs hunk from the builder:

```diff
-    public Function() : this(DispatchEmpty)
+    public Function() : this(RouteDispatcher.Default.DispatchAsync)
     {
     }
+
+    public Function(
+        IReadOnlyDictionary<string, Func<APIGatewayProxyRequest, object?, object>> handlers)
+        : this(new RouteDispatcher(handlers).DispatchAsync)
+    {
+    }
```

The default popular-dishes delegate returns one unencoded JSON list item with ID `popular-route-probe`. The ordinary dishes list returns `[]`. Other registered operations awaiting feature handlers return the generic 500. The registration HTTP 200 JSON schema directly references `#/components/schemas/Message` with a required non-null string `message`. Preserve profile-image alternatives, report-generation alternatives and individual download media types. Author the registry and public document against the packet and compare them separately with the reviewed tests.

Use `apply_patch` for the five production files and two coordinator edits to this log. Use `git --no-optional-locks -c safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty` with `rev-parse --verify HEAD`, `status --porcelain=v1 -uall`, `diff --name-status`, `diff --cached --name-status`, `diff --check` and `ls-files --others --exclude-standard`. Inspect additions and hashes with Test-Path, Get-Content -Encoding UTF8 and Get-FileHash -Algorithm SHA256. Run the following from the root with .NET SDK 10.0.404.

```powershell
dotnet restore service/Restaurant.slnx --locked-mode
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --logger 'console;verbosity=detailed'
```

Expected exits are 0, 0 and 0, with four projects built, zero warnings or errors, 273 passed, zero failed and zero skipped. Both literal probes must return 200 and the injected probe must call the popular handler exactly once. Expect zero application storage writes, messages, emails and external calls. Synthetic fixtures use fresh recorders and the UTC clock `2030-01-07T10:00:00Z` where applicable. Locked restore may download packages on cache misses. Build and test may write ignored service bin/ and obj/ outputs and runner temporary files. Expect two unstaged edits and four untracked additions. Stop on drift, interruption, an extra path or an unexpected result and report the first pending check. A successful BUILD permits a separate M2a.REVIEW r1 proposal.

### Approved M2a.TEST-REVIEW r11

The developer approved `APPROVE M2a.TEST-REVIEW r11` for `restaurant_reviewer`. At opening on `2026-12-14T09:24:59Z`, HEAD was `a6f878695994147dd90a5db79df0450e12128033`. The working tree, index and untracked inventories were clean. The opening whitespace check passed. The r17 author closed at `2026-12-14T08:42:21Z` with 30-file author manifest `41DB1B2EB694967CD2063413CAA9D3E5E87E2B09DFE420AD9256F13E0D1B1433`. Its first focus (79 passed, 11 failed) is historical evidence. Replay the corrected tree once.

| Opening input | SHA-256 |
|---|---|
| This log | `F6717FA9948BFB89E917440EFAAB1916198362E9B8FFF317B922EE177D92A825` |
| `docs/plans/M2a.md` | `12FE08A245A8E88E9BF07185499097ADDA42F260DF2D98D9724D94741C5A29DC` |
| `docs/acceptance-ledger.md` | `ADE7F177DD3D0F6811EF116CB0308FA9DF3C1D28A91E18E0A768F446E8CF8030` |
| `ApiContractTests.cs` | `C0616A2FF26546A9FDB8934A42677ED5DB282AD4D390A57992DB5DE410B92366` |
| `RouteDispatchTests.cs` | `274A12663042A9F4FD348CC6ED73224089A149DB9970F9402443D966E18C76ED` |
| `WireContractTests.cs` | `2B01FBAB639CE9B0B128CA979508949040F3B06C9BD4E0C2DEDAEBCF0C239C71` |
| `ApiHandlerTests.cs` | `EB69CBB31F3C9D61DBFB12F44BB7043C5E424CB5BC8BB97484F89BFD5D0677E0` |
| 31-file r3 reviewer manifest including four service locks | `BB390431D5E93ECDC9FD05A5515DD82B58800C40ECDCC4A19ED6F2F56097E0CA` |

| Existing ledger IDs | Valid control, incorrect input and assertion to trace |
|---|---|
| API-ERROR-UNEXPECTED | Accept a clean generic 500, plain or correctly encoded. Reject the private marker in an ordinary name, ordinary value, multi-value name or second X-Diagnostic value. Trace the old and new focused rows and the live throwing handler to `AssertGenericFault`, including the decoded-body checks and single handler call. |
| API-DECL-GET-REPORTS-GENERATE, API-WIRE-PLAIN-TEXT, API-DECL-DELETE-ORDERS-BY-RESERVATION-ID, API-WIRE-JSON-STRING, API-OPENAPI-SCHEMAS | Accept bare `Reports were not found` under `were not` and the parsed JSON string `Pre-order canceled successfully.` under `canceled`. Reject each with only its pattern changed to `^wrong$`. Trace the media-specific declaration and received wire values to the bounded, case-sensitive pattern check in `OpenApi.InstanceError`. |
| API-DECL-GET-GUEST-INVITES-BY-TOKEN, API-WIRE-ERROR-GUEST, API-OPENAPI-SCHEMAS | Resolve the referenced 400 response and GuestError schema. Admit `Guest limit exceeded for this reservation.` and `GuestLimitExceeded`. Reject the message enum restricted to `wrong` at `$.message`. Trace `CheckError` and the actual parsed response, after both exact-value checks, to the resolved instance assertion. |
| API-OPENAPI-SECURITY, API-OPENAPI-SCHEMAS, API-DECL-GET-GUEST-SESSIONS-BY-GUEST-SESSION-ID, API-DECL-GET-GUEST-SESSIONS-BY-GUEST-SESSION-ID-MENU, API-DECL-POST-GUEST-SESSIONS-BY-GUEST-SESSION-ID-DISHES, API-DECL-DELETE-GUEST-SESSIONS-BY-GUEST-SESSION-ID-DISHES, API-DECL-POST-GUEST-SESSIONS-BY-GUEST-SESSION-ID-SUBMIT | Use all eight agreed r17 observations for each operation. Reject the split-source account header, the instruction selecting account instead of guest, and the account header paired with an accurate summary. Accept the three guest bearer formulations, the instruction selecting guest instead of account, and the neutral header with the accurate summary. Trace `CheckOperationSecurity`, `EffectiveParameters` and `CheckSecurity` including explicit gateway security, requiredness, references and inherited or overriding parameters. |

Trace all 109 ledger definitions to inputs and assertions. Compare the eight source tables (9/16/6/8/9/13/3/5), 69 pairs, 51 public paths, both location mappings and 41 Cognito/28 NONE overrides. Check omissions, extras, duplicates, status sets, credentials, request and response schemas, media, FunctionHandler captures and selection, call counts, isolation, fresh fixtures, fixed wire clock, effects, all three scaffold cases and CSV/PDF/XLS bytes, flags, media and first-row filenames. For API-DISPATCH-LITERAL, check the default 200 unencoded single dish with ID `popular-route-probe` and the parameter-first injected probe's 200 and sole literal call.

At opening, handoff and close use the four Git inventory commands, separately hashed progress log and ordinal UTF-8 31-file manifest defined under Approved M2a.TEST-REVIEW r10. The approval-entry hash applies at handoff and reviewer close. From the repository root inspect the following sources using the same Git options and twelve named reviewer inputs:

```powershell
git @g diff 2977e1b07ef08d9dd15054515797bf82d0d01483 HEAD -- service/tests/Restaurant.Tests/
Get-Content -Encoding UTF8 -LiteralPath $inputs
Get-Content -Encoding UTF8 service/tests/Restaurant.Tests/*Tests.cs
Get-Content -Encoding UTF8 service/dnapp/lambdas/*/Function.cs
rg -n 'API-(DECL|DISPATCH|CREDENTIAL|ERROR|MAP|OPENAPI|REGISTRY|WIRE)' docs/acceptance-ledger.md service/tests/Restaurant.Tests
```

Use the project and four filters in Approved M2a.TEST r15, with `|Revision=M2aTESTr17` appended to the focused filter as in r17. Run these seven commands in order:

```powershell
dotnet restore service/Restaurant.slnx --locked-mode
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test $project --no-build --filter $focus --logger 'console;verbosity=detailed'
dotnet test $project --no-build --filter $routes
dotnet test $project --no-build --filter $wire
dotnet test $project --no-build --filter $public
dotnet test $project --no-build --logger 'console;verbosity=detailed'
```

Expect exits 0, 0, 0, 1, 1, 1 and 1. Expect one build of four projects with zero warnings and errors, 90 focused passes, 1/6 route passes/failures (four missing injection and two literal 404s), 0/8 wire/fault (missing injection), and 0/71 public declarations (missing document). Expect zero skips and 273 full-suite cases, 93 passed and 180 failed. Reconcile 70 missing registry, 74 missing OpenAPI, 34 missing injection and two literal 404s. Report actual diagnostics and any count inferred by reconciliation. Allowed outputs are the service projects' bin and obj files, runner temporary files and pinned NuGet cache entries as needed.

Pass on complete coverage, correct focused verdicts and shared live assertions, both probes, reconciled exits and causes, and matching inventory. Distinguish source evidence, focused replay and live stopping points. Give each new test blocker an approved requirement, existing ledger ID, concrete input, expected and actual or source-predicted verdicts, and an assertion path. Record broader suggestions as follow-up. Stop on input drift, an extra path, an unexpected outcome or interruption. An environment failure leaves the affected check pending. The reviewer reports in chat with an empty incremental source diff. The coordinator edits only this log to record approval, actual results and open work. A later step requires a separate developer request.

### Approved M2a.TEST r17

The developer approved `APPROVE M2a.TEST r17` for `restaurant_tests`. At the coordinator's opening check on `2026-12-14T08:38:20Z`, HEAD was `2977e1b07ef08d9dd15054515797bf82d0d01483`. This log and the three test paths below had unstaged edits. Staged and untracked inventories were empty. The four Git checks exited 0 with LF-to-CRLF notices for the four paths.

| Opening input | SHA-256 |
|---|---|
| This log, before the approval entry | `47A6007917DDC6D6FD4764831BEDC89B0F6578695A52E487EB4050DD0FF58062` |
| `service/tests/Restaurant.Tests/ApiContractTests.cs` | `886D1050BEA82AB6D2479600FDAEEE963CE3B14495CCAACD5E85489C4C630ED5` |
| `service/tests/Restaurant.Tests/RouteDispatchTests.cs` | `E337EC77C119A71D5C432D088FEF34F9CBC95BEB4494AED0B4365C6BCDC9BDAF` |
| `service/tests/Restaurant.Tests/WireContractTests.cs` | `23203EB5C111645B2FCF0774ADA7BCB207A7CB64234A8F36D26567005F80F513` |
| 30-file author manifest defined in TEST r4, including the four service locks | `B483052C73220A136CC564C301F9C4DC9778B8EDA826C1FDE988A3DE825859B0` |

Add three header, two pattern, one full-invite and five guest-credential cases in the first two test files. Give all four new methods the xUnit trait `Revision=M2aTESTr17`. Use the project, filters and nine replay commands in Approved M2a.TEST r15, with `Revision=M2aTESTr17` appended to the focused filter as an OR clause. Use a fresh fixture per row and retain the existing wire clock. Expect service build and restore outputs in the four projects' bin and obj directories, temporary runner files and any pinned NuGet cache entries required by locked restore.

Before changing the shared assertions, the first focus must discover 90 cases and reproduce the four r10 findings with 79 passed, 11 failed and zero skipped. Each guest row checks all six agreed descriptions. With the summary set to `Supply the guest session bearer.`, also reject the effective header `Bearer account ID token.` and accept the neutral header `Header value.`. Each row must expose the original split-source failure, the instruction selecting the account credential instead of the guest bearer, and the account header masked by the correct summary.

| Finding | Approved assertion changes after the first focused replay |
|---|---|
| Unexpected HTTP 500 | In `RouteDispatchTests.cs`, check ordinary and multi-value header names and each individual value for the private marker. The three placements are the ordinary key, multi-value key and second value of X-Diagnostic. Share the assertion with the live throwing handler. |
| Report and cancellation HTTP 200 | In `ApiContractTests.cs`, apply the string schema pattern in the shared instance checker with a bounded, case-sensitive regex. Admit the matching substring in each success string and reject `^wrong$` for each media-specific declaration and wire check. |
| Full-invite HTTP 400 | In `ApiContractTests.cs`, validate the documented message and code against the resolved GuestError schema. Restricting only the message enum to `wrong` must produce an error at `$.message`. In `WireContractTests.cs`, also pass the actual parsed response to the public document check after both exact-value assertions. |
| Five guest-session operations | In `ApiContractTests.cs`, use the resolved effective Authorization header. An account-selecting header fails, a guest-selecting header passes, and a neutral or absent header can use accurate operation documentation. Classify the selected wording before “instead of” for the agreed examples. Keep the existing reference, inheritance and override controls. |

Expected exits are 0, 0, 1, 0, 0, 1, 1, 1 and 1. Both builds should compile four projects with zero warnings and errors. The corrected focus must pass all 90 cases. The live route, wire/fault and declaration pass/fail forecasts are 1/6, 0/8 and 0/71. Expect 273 discovered, 93 passed, 180 failed and zero skipped in the full suite, comprising 70 missing registry, 74 missing OpenAPI, 34 missing injection and two literal-route 404 failures. Stop on a changed input, extra path, unexpected result or interruption. The coordinator records the actual results. Independent review requires a separate developer request.

### Approved M2a.TEST-REVIEW r10

The developer approved `APPROVE M2a.TEST-REVIEW r10` in chat for `restaurant_reviewer`. At opening (`2026-12-11T14:43:00.6277210Z`), HEAD was `2977e1b07ef08d9dd15054515797bf82d0d01483`. Git showed four unstaged paths, this log and the three r16 test edits listed below. The staged and untracked inventories were empty. The four inventory commands exited 0. The whitespace check reported existing LF-to-CRLF notices for the four paths.

| Input | Opening SHA-256 |
|---|---|
| This log | `47A195BB71A85CCF84EE38E0CC1B81EFD887F1CB96111B67AFAC7D2709E3A567` |
| `docs/plans/M2a.md` | `12FE08A245A8E88E9BF07185499097ADDA42F260DF2D98D9724D94741C5A29DC` |
| `docs/acceptance-ledger.md` | `ADE7F177DD3D0F6811EF116CB0308FA9DF3C1D28A91E18E0A768F446E8CF8030` |
| `service/tests/Restaurant.Tests/ApiContractTests.cs` | `886D1050BEA82AB6D2479600FDAEEE963CE3B14495CCAACD5E85489C4C630ED5` |
| `service/tests/Restaurant.Tests/RouteDispatchTests.cs` | `E337EC77C119A71D5C432D088FEF34F9CBC95BEB4494AED0B4365C6BCDC9BDAF` |
| `service/tests/Restaurant.Tests/WireContractTests.cs` | `23203EB5C111645B2FCF0774ADA7BCB207A7CB64234A8F36D26567005F80F513` |
| `service/tests/Restaurant.Tests/ApiHandlerTests.cs` | `EB69CBB31F3C9D61DBFB12F44BB7043C5E424CB5BC8BB97484F89BFD5D0677E0` |
| 31-file reviewer manifest defined in TEST-REVIEW r3, including the four service locks | `4B41C49036ED16AE7FC3DD82D10F69AFEEE857E4EF5936DEF88D6D9DD1A1788B` |

The r16 author closed at `2026-12-11T14:26:25.4065671Z` with 30-file author manifest `B483052C73220A136CC564C301F9C4DC9778B8EDA826C1FDE988A3DE825859B0`. The author reproduced the six r9 findings with 60 passes and 19 failures before correction, then recorded 79 focused passes and 82 passes and 180 failures overall. Replay the corrected tree once.

| Existing ledger IDs | Valid control, incorrect case and assertion to trace into the live case |
|---|---|
| API-ERROR-DOMAIN, API-ERROR-UNEXPECTED | Accept the unencoded overlap 409 and a plain or correctly encoded generic 500. Reject the raw 409 with its encoding flag flipped, and a decoded 500 containing the marker, exception type or only whitespace, or a marker in a header. Trace both live calls to `AssertConflictResponse` and `AssertGenericFault` and check each handler was called once. |
| API-DECL-GET-REPORTS-GENERATE, API-WIRE-PLAIN-TEXT, API-DECL-DELETE-ORDERS-BY-RESERVATION-ID, API-WIRE-JSON-STRING, API-OPENAPI-SCHEMAS | Admit the exact bare report text and JSON cancellation scalar in their HTTP 200 media schemas. Reject either schema restricted to `"wrong"`. Trace `MatchesSuccessContent` and both wire paths to the media-specific instance check on the received body or parsed scalar. |
| API-DECL-GET-REPORTS-GENERATE, API-OPENAPI-SCHEMAS | Admit [0,1] on both branches or service [0] and sales [1]. Reject swapped values on each witness's branch and union. Trace the nonempty report fixtures and `InstanceError` through the public declaration. Preserve duplicate-branch and plain-text cases. |
| API-DECL-POST-REGISTER, API-OPENAPI-SCHEMAS | Admit an ordinary complete registration request. Reject duplicate matching string branches under `firstName.oneOf` at `$.firstName`. Trace the shape and whole-request instance checks in `CheckRequestContent`. Preserve the Boolean mutations, 200 Message reference and 400 validation checks. |
| API-DECL-GET-DISHES-BY-ID, API-WIRE-ERROR-OBJECT, API-DECL-GET-USERS-BY-ID-PROFILE-IMAGE, API-DECL-PUT-ME-PROFILE-IMAGE, API-OPENAPI-SCHEMAS | Admit minimum lengths of 15, 37 and 32. Reject 16, 38 and 33. Trace the Unicode scalar count through the dish 404 declaration and parsed live body, both profile declarations and their URL alternatives. Retain the corresponding maximum-length boundary tests. |
| API-OPENAPI-SECURITY, API-OPENAPI-SCHEMAS, API-DECL-GET-GUEST-SESSIONS-BY-GUEST-SESSION-ID, API-DECL-GET-GUEST-SESSIONS-BY-GUEST-SESSION-ID-MENU, API-DECL-POST-GUEST-SESSIONS-BY-GUEST-SESSION-ID-DISHES, API-DECL-DELETE-GUEST-SESSIONS-BY-GUEST-SESSION-ID-DISHES, API-DECL-POST-GUEST-SESSIONS-BY-GUEST-SESSION-ID-SUBMIT | Admit documentation in summary, description, a neutral reference's target or a surviving inherited header. Reject a suggestively named reference to an undocumented target overriding a documented header. Trace `CheckSecurity` and `EffectiveParameters` in the focused and live calls and check explicit gateway security and parameter requirements. |

Trace all 109 ledger IDs to assertions. Compare expected pairs, duplicate and extra detection, statuses, credentials, response shapes and media with the eight contract tables. Expected section counts are 9/16/6/8/9/13/3/5 with 69 pairs, 51 public paths, both location mappings and 41 Cognito/28 NONE. Check FunctionHandler selection, call counts, captures, isolation, the fixed UTC clock, effects, the three scaffold cases and CSV/PDF/XLS bytes, encoding, media and first-row filenames. For `API-DISPATCH-LITERAL`, trace both the default 200 unencoded single-dish response marked `popular-route-probe` and the single recorded `GET /dishes/popular` after registering the parameter candidate first.

At opening, reviewer handoff and close, use Git with `--no-optional-locks -c safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty` for `rev-parse HEAD`, `status --porcelain=v1 --untracked-files=all`, `diff --cached --name-status` and `diff --check`. Hash this log separately with `Get-FileHash -Algorithm SHA256`. For the r3 reviewer manifest use the twelve named packet, project and reviewer inputs plus `git ls-files --cached --others --exclude-standard -- service/`. Sort paths ordinally, hash the working files and hash the UTF-8 lines with two spaces before the forward-slash path and a final LF. Use the approval-entry log hash at handoff and close. Inspect the scoped sources from the root with the approved commands:

```powershell
git @g diff -- service/tests/Restaurant.Tests/
Get-Content -Encoding UTF8 -LiteralPath $inputs
Get-Content -Encoding UTF8 service/tests/Restaurant.Tests/*Tests.cs
Get-Content -Encoding UTF8 service/dnapp/lambdas/*/Function.cs
rg -n 'API-(DECL|DISPATCH|ERROR|MAP|OPENAPI|REGISTRY|WIRE)' docs/acceptance-ledger.md service/tests/Restaurant.Tests
```

Use the exact `$project`, `$focus`, `$routes`, `$wire` and `$public` values in Approved M2a.TEST r15. Run the following seven commands in order:

```powershell
dotnet restore service/Restaurant.slnx --locked-mode
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test $project --no-build --filter $focus --logger 'console;verbosity=detailed'
dotnet test $project --no-build --filter $routes
dotnet test $project --no-build --filter $wire
dotnet test $project --no-build --filter $public
dotnet test $project --no-build --logger 'console;verbosity=detailed'
```

Expect exits 0, 0, 0, 1, 1, 1 and 1. Four projects build with zero warnings and errors. The focus passes 79/79 (20 regression and 59 earlier rows). Routes pass/fail 1/6, with four missing injection and both literal probes returning 404 instead of 200. All eight wire/fault cases reach missing injection and all 71 public cases reach missing OpenAPI. The unfiltered run discovers 262, passes 82, fails 180 and skips zero. Reconcile 70 missing registry, 74 missing OpenAPI, 34 missing injection and two literal-route 404s. Record any temporary-directory fallback. Permitted generated outputs are service project bin and obj files, necessary pinned NuGet cache entries and temporary runner files.

Pass on correct control and mutation verdicts through the shared live assertions, complete ledger coverage, reconciled exits and failure causes, and matching closing inventory. A test blocker requires an approved requirement, existing case ID, concrete incorrect verdict and assertion path. Record environment failures as pending with their diagnostic. Stop on input drift, an extra path, unexpected result or interruption. The reviewer reports in chat with an empty incremental source diff. The coordinator alone edits this log at approval and close, preserving previous attempts and recording actual results, paths, discrepancies and the next separately proposed step.

### Approved M2a.TEST r16

The developer approved `APPROVE M2a.TEST r16` for `restaurant_tests`. The coordinator verified HEAD `2977e1b07ef08d9dd15054515797bf82d0d01483`, three unstaged files (this log, `ApiContractTests.cs` and `RouteDispatchTests.cs`), an empty index and an empty untracked inventory. All four repository-scoped Git checks exited 0, with LF-to-CRLF notices for the three paths. The opening progress SHA-256 was `D925342440CDBD843B44D0A7DAF927B02A71FA6B1335ACC70FDA64DBE6E8799E`. The 30-file author manifest was `8819D42B20A7FA4D735C1FD9309570B8B13C20EBA6C16EB81968AF58B02E4186`. The plan, ledger and three proposed test file hashes matched the proposal.

Resume from the preserved r15 fixtures. Use the exact project, filters and nine commands in the Approved M2a.TEST r15 block below, in order from the repository root. Start with ordinary locked restore using existing caches. If a sandbox or network restriction blocks it, request shell permission for the same restore command and report the diagnostic. Expect service `bin/` and `obj/` outputs, pinned NuGet cache entries as needed and temporary runner files.

Both nonincremental builds should compile four projects with zero warnings and errors. The pre-correction focused replay must give 60 passes and 19 failures, including passes for all 59 earlier cases and the swapped-discriminator control. After that result, apply the following six changes under `service/tests/Restaurant.Tests/`, using existing acceptance IDs and synthetic fixtures.

| File | Approved change |
|---|---|
| `RouteDispatchTests.cs` | Require `Assert.False(response.IsBase64Encoded)` before parsing the 409 overlap JSON. For 500, decode the body when the base64 flag is set, then assert nonblank client text with neither the private marker nor the exception type. Retain the header and call-count checks. |
| `ApiContractTests.cs`, `WireContractTests.cs` | Validate the exact bare report text and parsed JSON cancellation string against their HTTP 200 media schemas at declaration and wire entry points. An enum containing only `"wrong"` must reject each fixture. For cancellation, capture `var received = Json(response, 200)`, assert the message and pass the received scalar to the public document instance check. |
| `ApiContractTests.cs` | Check complete service and sales fixtures against each applicable branch and the union. Allow both values on both branches or service 0 and sales 1. Reject swapped discriminators. Scope this change to report rows. |
| `ApiContractTests.cs` | Bind the request schema locally, call `doc.RequireShape(schema, row.Body)`, then for `POST /register` require `Assert.Null(doc.InstanceError(schema, RegistrationRequestBody()))`. Duplicate string branches under `oneOf` must reject the fixture at `$.firstName`. |
| `ApiContractTests.cs` | Use `EnumerateRunes().Count()` to enforce `minLength`. Accept the dish and profile-image lengths 15, 37 and 32. Reject minima of 16, 38 and 33. Exercise the upper bounds, URL and parsed dish-body assertions. |
| `ApiContractTests.cs` | Share the resolved effective parameter map for security and parameter checks. Inspect operation summary, description and effective parameter descriptions on the five guest bearer operations. Exercise neutral references with documented targets, suggestively named references with undocumented targets, inheritance and overrides. |

Forecast exits in command order are 0, 0, 1, 0, 0, 1, 1, 1 and 1. After correction, expect 79 focused passes. Expect the route, wire/fault and public selections to pass/fail 1/6, 0/8 and 0/71. The full forecast is 262 discovered, 82 passed, 180 failed and zero skipped. Expected failures comprise 70 missing registry, 74 missing OpenAPI, 34 missing injection and two literal routes returning 404.

The coordinator owns both progress edits. At handoff and author close verify the inventory, whitespace, approval-entry log hash and manifest. At close record actual paths, three test hashes, agreement of the other 27 inputs, command results, any interruption and the next step. Stop on changed inputs, extra paths, an unexpected result or interruption. A matching run leads to a separate independent review proposal.

### Approved M2a.TEST r15

The developer approved `APPROVE M2a.TEST r15` for `restaurant_tests`. HEAD was `2977e1b07ef08d9dd15054515797bf82d0d01483`. The working tree, index and untracked inventory were clean. All four repository-scoped Git checks exited 0. The opening SHA-256 for this log was `ABEEA91385A2C18A5DEA417EAA7EE1ED1FCA846817AF1BA9C667A3E4075366C3`. The 30-file author manifest from TEST r4 was `AA1F2F0D824F84B81F02CAF1CD350E2989BD0CDE2FD3F1BA8D7269DA2F0347B9`. The plan, ledger, four test hashes and locks matched the approved inputs.

The author edits `ApiContractTests.cs`, `RouteDispatchTests.cs` and `WireContractTests.cs` under `service/tests/Restaurant.Tests/`. The coordinator owns this log. Add 20 focused rows under the existing ledger definitions. Retain the 59 prior rows, the default popular-route marker and the injected literal-precedence probe.

| Existing cases | Approved assertion and evidence |
|---|---|
| API-ERROR-DOMAIN and API-ERROR-UNEXPECTED | Exercise the live fault assertions with synthetic proxy responses. Check the 409 media, false encoding flag and parsed overlap error. For 500, decode according to the flag and check the client body is nonblank and excludes the private marker and exception type. Keep the header marker and handler-call checks. Exercise plain and encoded generic controls, raw JSON mislabeled as base64 and an encoded marker. |
| API-DECL-GET-REPORTS-GENERATE, API-WIRE-PLAIN-TEXT, API-DECL-DELETE-ORDERS-BY-RESERVATION-ID, API-WIRE-JSON-STRING and API-OPENAPI-SCHEMAS | Apply the media-specific instance check to the required report and cancellation strings in the declaration and to the received values in the wire cases. Preserve bare report text and the parsed JSON cancellation string. Each enum containing only `"wrong"` must reject its fixture. |
| API-DECL-GET-REPORTS-GENERATE and API-OPENAPI-SCHEMAS | Check the complete, nonempty service and sales fixtures against their branches and union. Accept `[0,1]` on both branches or service `[0]` and sales `[1]`. Reject the swapped values. Scope the typed-enum change to the two report row shapes. |
| API-DECL-POST-REGISTER and API-OPENAPI-SCHEMAS | Check a whole valid registration request against the request schema. Accept an ordinary string firstName and reject two matching string branches under oneOf at `$.firstName`. Preserve the Boolean-alternative and registration response checks. |
| API-DECL-GET-DISHES-BY-ID, API-WIRE-ERROR-OBJECT, API-DECL-GET-USERS-BY-ID-PROFILE-IMAGE, API-DECL-PUT-ME-PROFILE-IMAGE and API-OPENAPI-SCHEMAS | Through the shared instance checker, accept fixture minima of 15, 37 and 32 Unicode scalar values for the dish and profile-image messages. Reject minima of 16, 38 and 33. Preserve parsed dish-body, URL-object and upper-bound checks. |
| API-OPENAPI-SECURITY, API-OPENAPI-SCHEMAS and the five guest-session bearer operations in ledger rows 103–107 | Share the resolved effective parameter map between security and parameter checks. Inspect operation summary and description and surviving parameter descriptions. Replay both directions per operation. Accept documentation on a neutral local reference, reject an undocumented target referenced by a suggestive name, and exercise inherited and overridden same-key headers. Preserve explicit gateway security and header checks. |

Add the final-expectation fixtures and behavior-preserving assertion extractions before the first build. Apply the six corrections only after the first focused replay matches. Run these commands in order from the repository root.

```powershell
$project = 'service/tests/Restaurant.Tests/Restaurant.Tests.csproj'
$focus = @(
    'FullyQualifiedName~ReviewedDeclarationRejectsMutation'
    'FullyQualifiedName~UnknownRouteBodyRejectsExtraMembers'
    'FullyQualifiedName~EffectiveParameterOverrideRequiredness'
    'FullyQualifiedName~RegistrationSuccessDeclaration'
    'FullyQualifiedName~PublicSuccessSchemaAlternatives'
    'FullyQualifiedName~Dish404InstanceMatchesResolvedSchema'
    'FullyQualifiedName~DishRequestOneOfCardinality'
    'FullyQualifiedName~ReportRowsOneOfCardinality'
    'FullyQualifiedName~DocumentedStringMaxLength'
    'FullyQualifiedName~Registration400AgreesWithWireBody'
    'FullyQualifiedName~UnmatchedRouteEncoding'
    'FullyQualifiedName~LocalPathItemEquivalence'
    'FullyQualifiedName~FaultResponseEncoding'
    'FullyQualifiedName~ExactSuccessStringAgreesWithSchema'
    'FullyQualifiedName~ReportRowDiscriminators'
    'FullyQualifiedName~RegistrationRequestOneOfCardinality'
    'FullyQualifiedName~DocumentedStringMinLength'
    'FullyQualifiedName~GuestBearerDocumentation'
) -join '|'
$routes = @(
    'FullyQualifiedName~DefaultConstructorRoutesKnownLiteral'
    'FullyQualifiedName~LiteralWinsEvenWhenParameterCandidateIsRegisteredFirst'
    'FullyQualifiedName~UnknownRouteReturnsNotFound'
    'FullyQualifiedName~UnmatchedPairReturnsJson404WithoutCallingAnyCandidate'
) -join '|'
$wire = @(
    'FullyQualifiedName~PreservesDocumentedErrorShape'
    'FullyQualifiedName~CancellationUsesAJsonStringScalar'
    'FullyQualifiedName~EmptyReportUsesBareText'
    'FullyQualifiedName~ConflictRaisedByReservationHandlerRetainsItsStatusAndMessage'
    'FullyQualifiedName~UnexpectedHandlerFaultIsGeneric'
) -join '|'
$public = @(
    'FullyQualifiedName~PublicOperationHasItsSourceContract'
    'FullyQualifiedName~DeclaresCognitoSchemeAnd69ExplicitOverrides'
    'FullyQualifiedName~ResolvesAllReferencesAndChecksAllPublicSchemas'
) -join '|'

dotnet restore service/Restaurant.slnx --locked-mode
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test $project --no-build --filter $focus --logger 'console;verbosity=detailed'
# Apply the six corrections here.
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test $project --no-build --filter $focus --logger 'console;verbosity=detailed'
dotnet test $project --no-build --filter $routes
dotnet test $project --no-build --filter $wire
dotnet test $project --no-build --filter $public
dotnet test $project --no-build --logger 'console;verbosity=detailed'
```

Forecast exits are 0, 0, 1, 0, 0, 1, 1, 1 and 1. Both builds should compile four projects with zero warnings and errors. The first focus should pass 60 and fail 19, then all 79 should pass. The live route, wire/fault and public declaration selections should pass/fail 1/6, 0/8 and 0/71. The full forecast is 262 discovered, 82 passed, 180 failed and zero skipped, with 70 missing registry, 74 missing OpenAPI, 34 missing injection and two literal-route 404 failures. Expected generated outputs are pinned NuGet packages as needed, service bin and obj files and temporary runner files.

Verify Git inventory, whitespace and input hashes at opening, handoff and close. Use the approval-entry log hash at handoff and author close. Verify the other 27 manifest inputs and record the actual changed test hashes. Stop on an unexpected result, changed input, extra path or interruption. A successful replay leads to a separately requested independent review proposal.

### Approved M2a.TEST-REVIEW r9

The developer approved `APPROVE M2a.TEST-REVIEW r9` for `restaurant_reviewer`. At `2026-12-11T10:16:13Z`, HEAD was `73ab49539e849bc408379fb9ff522c7e26e44151`. Git showed five unstaged paths, an empty index and no untracked files. All four inventory commands exited 0. The whitespace check reported the existing LF-to-CRLF notices for the five paths.

| Opening input | SHA-256 |
|---|---|
| This log | `7C2FF73C1FF57044D4D5DEFFCAC0ED9D26558C30D75044A7A32C948862865C8D` |
| `docs/plans/M2a.md` | `12FE08A245A8E88E9BF07185499097ADDA42F260DF2D98D9724D94741C5A29DC` |
| `docs/acceptance-ledger.md` | `ADE7F177DD3D0F6811EF116CB0308FA9DF3C1D28A91E18E0A768F446E8CF8030` |
| `service/tests/Restaurant.Tests/ApiContractTests.cs` | `A0141B5D1DB35FAD45509EAD9F15C304C0777279D8C89F34648738C6BF5E492E` |
| `service/tests/Restaurant.Tests/ApiHandlerTests.cs` | `EB69CBB31F3C9D61DBFB12F44BB7043C5E424CB5BC8BB97484F89BFD5D0677E0` |
| `service/tests/Restaurant.Tests/RouteDispatchTests.cs` | `CE5DC77D567F410CAADD911F70178A73BCF572B0F7A02B7782D40CB836AEB62B` |
| `service/tests/Restaurant.Tests/WireContractTests.cs` | `E899E42993CA70C2293BC1E653FD969C050D6DC93DA991750CF3D69E78ACA414` |
| 31-file reviewer manifest defined in TEST-REVIEW r3, including the four service locks | `EFF10CBF9423459F9465137F64B508FF14514946A058EAAAFD3074FA945CE7F0` |

Verify the five r8 findings against the r14 corrections.

1. Trace numeric and named values for both dish fields and operations, independent nonempty service and sales row arrays, and the report text alternative. Check recursive array items, immediate oneOf counts, anyOf behavior and the effect of duplicating either branch on its own and the other branch's witnesses.
2. Verify the actual dish 404 and profile-image strings at limits 15/14, 37/36 and 32/31 through resolved schemas. Check Unicode scalar counting and both URL-object alternatives.
3. Check the parsed registration 400 object with title and email errors through local response and schema references. Compare the valid object and string-only mutation in declaration and wire paths, the 200 direct Message reference and the two earlier Boolean mutations.
4. Trace the default and four injected unmatched routes to the status, JSON media, false base64 flag and exact JSON error envelope. Check the extra-member and flag-only mutations, zero candidate calls and both popular-route probes including the default marker.
5. Compare both mapped location paths inline and behind local Path Item references across inventory, per-operation, security, schema and both mapping checks. Trace HTTP method selection, inherited parameters, operation overrides and security to the resolved node.

Map all 109 ledger IDs to assertions. Independently compare registry and OpenAPI expectations with the eight contract tables, including the 69 method/template pairs, 51 public paths, both mappings, 41 Cognito and 28 NONE operations, duplicates, omissions, unexpected entries, credentials, statuses, media and wire shapes. Inspect FunctionHandler selection, captures and call counts, invocation isolation, fresh fixtures, the fixed UTC clock, recorded external effects and the three scaffold cases. Check CSV, PDF and XLS bytes, encoding, media and filenames derived from the first row.

At opening, handoff and close, use repository-scoped Git with `--no-optional-locks -c safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty` for `rev-parse HEAD`, `status --porcelain=v1 --untracked-files=all`, `diff --cached --name-status` and `diff --check`. Recompute the file and manifest hashes with `Get-FileHash -Algorithm SHA256`, using the approval-entry hash of this log for handoff and reviewer close. Inspect `git diff -- service/tests/Restaurant.Tests/` with the same Git options. Read the scoped packet, ledger, tests and entry points with `Get-Content -Encoding UTF8` and `rg -n`.

Run these six commands once in order from the root, using the exact `$project`, `$focus`, `$routes` and `$wire` definitions in the following Approved M2a.TEST r14 entry.

```powershell
dotnet restore service/Restaurant.slnx --locked-mode
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test $project --no-build --filter $focus --logger 'console;verbosity=detailed'
dotnet test $project --no-build --filter $routes
dotnet test $project --no-build --filter $wire
dotnet test $project --no-build --logger 'console;verbosity=detailed'
```

Expect exits 0, 0, 0, 1, 1 and 1. Four projects should build with zero warnings and errors. All 59 focused rows should pass, including the 38 earlier checks. Of seven live route probes, default unknown should pass, both literal probes should receive a scaffold 404 where they expect 200, and four unmatched cases should reach missing injection. All four live wire-error rows should reach missing injection. Expect 242 discovered, 62 passed, 180 failed and zero skipped overall. Reconcile 70 missing registry, 74 missing OpenAPI, 34 missing injection and two literal-route 404s.

Expected reviewer-authored source diff is empty. Locked restore may download pinned NuGet packages. Allowed outputs include the package cache, the four service projects' bin and obj files and temporary VSTest files. Report findings in chat by ledger ID and source line. The coordinator edits only this log to record approval, actual paths, per-case findings, command exits, counts, warnings, discrepancies and pending prerequisites. Preserve earlier attempts. Stop on changed inputs, an extra path, an interruption or an unexpected execution result. Corrections need a separate test-author proposal. A passing review permits a separately requested BUILD proposal.

### Approved M2a.TEST r14

The developer approved `APPROVE M2a.TEST r14` for `restaurant_tests`. The coordinator verified HEAD `73ab49539e849bc408379fb9ff522c7e26e44151`, five unstaged paths (this log and the four test files below), an empty index and no untracked paths. All four Git checks exited 0. The whitespace check reported the existing LF-to-CRLF notices.

| Opening input | SHA-256 |
|---|---|
| This log | `E108E60D15C25EB5B2C79CAC499B1CFB16913FCCAA917FB7EC2E84565A46D502` |
| `docs/plans/M2a.md` | `12FE08A245A8E88E9BF07185499097ADDA42F260DF2D98D9724D94741C5A29DC` |
| `docs/acceptance-ledger.md` | `ADE7F177DD3D0F6811EF116CB0308FA9DF3C1D28A91E18E0A768F446E8CF8030` |
| `ApiContractTests.cs` | `A26B467813B7B1E6BD1DCBEA278BE27ACD948C15B18663E75E3957DC3A667C34` |
| `ApiHandlerTests.cs` | `92E687E107EC96BBAD5BB5438CC437E8C16D31DDDAD6411E96C3009BE45CAAEC` |
| `RouteDispatchTests.cs` | `E5EBC8E5D04ABF5D8070CF406B02B585EB799FB06AF7F94DBBBE197553875D50` |
| `WireContractTests.cs` | `424258F1A1CD62A1C00746444A7AC0D316CE626D26944872FA81D8F63CD2A43D` |
| 30-file author manifest defined in M2a.TEST r4, including all four service locks | `C5D16E291023EE846257BCA0E87D1CD93E3FAE70CE4AB6567AA19C644C169907` |

The author edits the four files under `service/tests/Restaurant.Tests/`. The coordinator owns this log. Add 21 focused rows under the existing ledger definitions. Preserve the 38 earlier focused rows and both r13 literal-route probes, including the default `popular-route-probe` marker.

| Cases | Approved control, mutation and correction |
|---|---|
| `API-DECL-POST-DISHES`, `API-DECL-PUT-DISHES-BY-ID`, `API-DECL-GET-REPORTS-GENERATE`, `API-OPENAPI-SCHEMAS` | Add eight dish rows and two report rows. For each dish operation and field, check 0, 1, 2 and its three documented names. Duplicate the numeric or named branch separately. Use nonempty service and sales arrays with complete independent fixtures including report type 0 or 1, common report keys and each row's own numeric and identity fields. Retain the plain-text response. Correct the false acceptance of duplicate matching branches by counting immediate matches against actual values and recursively checking array items. Preserve structural checks and anyOf behavior. |
| `API-DECL-GET-DISHES-BY-ID`, `API-WIRE-ERROR-OBJECT`, `API-DECL-GET-USERS-BY-ID-PROFILE-IMAGE`, `API-DECL-PUT-ME-PROFILE-IMAGE`, `API-OPENAPI-SCHEMAS` | Add three rows. Use the actual dish error string and both documented profile-image strings. Check fixture maxLength boundaries 15/14, 37/36 and 32/31. Each one-short limit passes now and must fail after correction. Retain the URL-object branch. Count Unicode scalar values when an instance schema supplies a length limit. |
| `API-DECL-POST-REGISTER`, `API-WIRE-ERROR-VALIDATION`, `API-OPENAPI-SCHEMAS` | Add one row for a locally referenced response and schema. Validate the real parsed 400 object with title "Required field" and errors.email containing "Email is required." A string-only target currently passes the declaration check and must fail. Preserve the HTTP 200 direct Message reference and target checks. Retain the two r13 Boolean mutations and add the valid validation alternative to both their controls and mutants. |
| `API-DISPATCH-UNKNOWN`, `API-DISPATCH-CASE`, `API-DISPATCH-EMPTY`, `API-DISPATCH-EXTRA`, `API-DISPATCH-WRONG-METHOD` | Add one row. Share the exact raw JSON 404 assertion across the default and injected cases. The control uses a false base64 flag. Flip only that flag and show the earlier assertion passes while the corrected one rejects it. Keep the extra-member and zero-candidate-call checks. |
| All 69 public `API-DECL-*` rows, `API-OPENAPI-SET`, `API-OPENAPI-SECURITY`, `API-OPENAPI-SCHEMAS`, `API-MAP-LOCATION-DISH`, `API-MAP-LOCATION-TABLES` | Add six independent comparisons using both mapped public paths with explicit security, inherited parameters and complete operations. Compare the inline controls with identical Path Items behind local pointers under x-path-items. Inventory already accepts both. Per-operation, security, schema and the two mapping consumers must also accept the referenced form. Resolve the Path Item before method selection and read inherited parameters from the same node. Pass the loaded document into the aggregate contract checks. |

Representative code changes in the approved proposal:

```csharp
// ApiContractTests.cs
internal JsonNode PathItem(string publicPath) => Resolve(Root["paths"]![publicPath]);
var path = doc.PathItem(row.PublicPath);
var op = path[row.Method.ToLowerInvariant()]!;
CheckParameters(row, doc, path, op);

// WireContractTests.cs, after the fields on the parsed response have been checked
Assert.Null(ApiContractTests.ResponseInstanceErrorFromPublicDocument(
    "/register", "post", "400", json));

// ApiHandlerTests.cs, in the shared envelope assertion
Assert.False(response.IsBase64Encoded);

// RouteDispatchTests.cs, after an injected unmatched request
ApiHandlerTests.AssertUnknownResponse(response);
Assert.Empty(fixture.Calls);
```

Run these commands from the repository root in order. Add the final-expectation fixtures and extract the current assertion bodies before the first build. Apply the five corrections between builds.

```powershell
$project = 'service/tests/Restaurant.Tests/Restaurant.Tests.csproj'
$focus = @(
    'FullyQualifiedName~ReviewedDeclarationRejectsMutation'
    'FullyQualifiedName~UnknownRouteBodyRejectsExtraMembers'
    'FullyQualifiedName~EffectiveParameterOverrideRequiredness'
    'FullyQualifiedName~RegistrationSuccessDeclaration'
    'FullyQualifiedName~PublicSuccessSchemaAlternatives'
    'FullyQualifiedName~Dish404InstanceMatchesResolvedSchema'
    'FullyQualifiedName~DishRequestOneOfCardinality'
    'FullyQualifiedName~ReportRowsOneOfCardinality'
    'FullyQualifiedName~DocumentedStringMaxLength'
    'FullyQualifiedName~Registration400AgreesWithWireBody'
    'FullyQualifiedName~UnmatchedRouteEncoding'
    'FullyQualifiedName~LocalPathItemEquivalence'
) -join '|'
$routes = @(
    'FullyQualifiedName~DefaultConstructorRoutesKnownLiteral'
    'FullyQualifiedName~LiteralWinsEvenWhenParameterCandidateIsRegisteredFirst'
    'FullyQualifiedName~UnknownRouteReturnsNotFound'
    'FullyQualifiedName~UnmatchedPairReturnsJson404WithoutCallingAnyCandidate'
) -join '|'
$wire = 'FullyQualifiedName~PreservesDocumentedErrorShape'

dotnet restore service/Restaurant.slnx --locked-mode
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test $project --no-build --filter $focus --logger 'console;verbosity=detailed'

dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test $project --no-build --filter $focus --logger 'console;verbosity=detailed'
dotnet test $project --no-build --filter $routes
dotnet test $project --no-build --filter $wire
dotnet test $project --no-build --logger 'console;verbosity=detailed'
```

Expected exits are 0, 0, 1, 0, 0, 1, 1 and 1. Four projects build with zero warnings and errors. The first focused run yields 39 passes and 20 failures. The 38 earlier rows and the Path Item inventory pass. The corrected replay yields all 59 passes. Seven live routes yield one pass, two scaffold 404s and four missing-injection failures. Four wire cases stop at missing injection. The full forecast is 242 discovered, 62 passed, 180 failed and zero skipped, with 70 missing registry, 74 missing OpenAPI, 34 missing injection and two literal-route 404s.

Verify Git inventory, whitespace and input hashes at opening, handoff and close. Use the approval-entry hash of this log at handoff and author close. Verify the other 26 manifest inputs and record all four closing test hashes. Allowed outputs include pinned NuGet packages, service bin and obj files and temporary runner files. Stop on changed inputs, an extra path, an interruption or an unexpected result. Record the actual changes and results before handing off to an independently proposed review.

### Approved M2a.TEST-REVIEW r8

The developer approved `APPROVE M2a.TEST-REVIEW r8` for `restaurant_reviewer`. HEAD was `73ab49539e849bc408379fb9ff522c7e26e44151`. The five unstaged paths were this log and the four test files listed below. The staged and untracked inventories were empty. The four opening Git checks exited 0 with LF-to-CRLF notices for the five paths.

| Opening input | SHA-256 |
|---|---|
| `docs/build-progress.md` | `4CBCC1E5BAF22919491BA3C6AAAB8BA4D4C339F2AAE1AFD4D343459AD3929F1D` |
| `docs/plans/M2a.md` | `12FE08A245A8E88E9BF07185499097ADDA42F260DF2D98D9724D94741C5A29DC` |
| `docs/acceptance-ledger.md` | `ADE7F177DD3D0F6811EF116CB0308FA9DF3C1D28A91E18E0A768F446E8CF8030` |
| `service/tests/Restaurant.Tests/ApiContractTests.cs` | `A26B467813B7B1E6BD1DCBEA278BE27ACD948C15B18663E75E3957DC3A667C34` |
| `service/tests/Restaurant.Tests/ApiHandlerTests.cs` | `92E687E107EC96BBAD5BB5438CC437E8C16D31DDDAD6411E96C3009BE45CAAEC` |
| `service/tests/Restaurant.Tests/RouteDispatchTests.cs` | `E5EBC8E5D04ABF5D8070CF406B02B585EB799FB06AF7F94DBBBE197553875D50` |
| `service/tests/Restaurant.Tests/WireContractTests.cs` | `424258F1A1CD62A1C00746444A7AC0D316CE626D26944872FA81D8F63CD2A43D` |
| 31-file reviewer manifest defined in TEST-REVIEW r3, including all four service locks | `555D97ECF1DF8D0119FC50F7ED31756B066438BD69C2A7D8F333258F3BCE14E7` |

Review the five r7 findings against the r13 tests.

1. Trace anonymous `GET /dishes/popular` through the default constructor and `FunctionHandler`. Inspect the status, JSON media, base64, count and marker checks against a swapped ordinary-list binding. Check injected literal precedence and recorder counts, the exact unknown-route envelope and its extra-member rejection.
2. Trace the registration and dish request assertions and their aggregate through properties, arrays, references, unions and parent constraints. Check Boolean alternatives and both numeric and named dish enums. Check the direct HTTP 200 registration `Message` reference and its required non-null string target in both case paths.
3. Check both profile-image declarations against string and URL-object witnesses, immediate `oneOf` and `anyOf` cardinality, duplicate, reordered, missing and extra alternatives, and the preserved `PUT /me` and report controls.
4. Compare the effective parameters and media for locations, registration and tables. Check inherited headers and cookies, operation overrides, final types and requiredness, guest bearer handling, XML registration input and JSON tables 400 output. Trace all six requiredness controls.
5. Inspect the five incompatible dish 404 declarations and three instance controls. Trace the parsed Lambda response to the resolved `GET /dishes/{id}` HTTP 404 JSON schema. Check the required non-null string `error` and the diagnostic for missing root `traceId`.

Trace all 109 ledger definitions to assertions. Compare registry and OpenAPI expectations independently with the eight contract tables, including all 69 operations, 51 public paths, 41 Cognito and 28 NONE operations, both location parameter mappings, duplicates, omissions, unexpected entries, credentials, statuses, media and wire shapes. Inspect handler selection and counts, captures, isolation across invocations, errors, fresh fixtures, the fixed UTC clock, external effects and the three scaffold cases. Check report bytes, base64, media and filenames derived from the first report row's dates.

At opening, handoff and close, use repository-scoped Git with `--no-optional-locks -c safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty` for `rev-parse HEAD`, `status --porcelain=v1 --untracked-files=all`, `diff --cached --name-status` and `diff --check`. Recompute the file and manifest hashes with `Get-FileHash -Algorithm SHA256`. Use the approval-entry hash of this log at handoff and close. Inspect `git diff -- service/tests/Restaurant.Tests/` with the same Git options. Use `Get-Content -Encoding UTF8` and `rg -n` on tests, Lambda entry points, plan, ledger and packet.

Run the following commands once, in order, from the repository root.

```powershell
$project = 'service/tests/Restaurant.Tests/Restaurant.Tests.csproj'
$focus = @(
    'FullyQualifiedName~ReviewedDeclarationRejectsMutation'
    'FullyQualifiedName~UnknownRouteBodyRejectsExtraMembers'
    'FullyQualifiedName~EffectiveParameterOverrideRequiredness'
    'FullyQualifiedName~RegistrationSuccessDeclaration'
    'FullyQualifiedName~PublicSuccessSchemaAlternatives'
    'FullyQualifiedName~Dish404InstanceMatchesResolvedSchema'
) -join '|'
$routes = @(
    'FullyQualifiedName~DefaultConstructorRoutesKnownLiteral'
    'FullyQualifiedName~LiteralWinsEvenWhenParameterCandidateIsRegisteredFirst'
    'FullyQualifiedName~UnknownRouteReturnsNotFound'
) -join '|'
$wire = 'FullyQualifiedName~PreservesDocumentedErrorShape'

dotnet restore service/Restaurant.slnx --locked-mode
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test $project --no-build --filter $focus
dotnet test $project --no-build --filter $routes
dotnet test $project --no-build --filter $wire
dotnet test $project --no-build --logger 'console;verbosity=detailed'
```

Expect exits 0, 0, 0, 1, 1 and 1. Four projects should build with zero warnings and errors. All 38 focused cases should pass. Of the three live route probes, unknown should pass and both literal cases should receive scaffold 404 where they expect 200. All four live wire-error rows should stop at missing injection. In the full suite expect 221 discovered, 41 passed, 180 failed and zero skipped. Reconcile 70 missing registry, 74 missing OpenAPI, 34 missing injection and two literal-route 404s.

The reviewer returns findings in chat by ledger ID and source line. The expected reviewer-authored source diff is empty. Locked restore may download pinned NuGet packages. Generated outputs can include package cache entries, service bin and obj files and temporary runner files. All four locks must retain their opening hashes. Stop on changed inputs, an extra path, interruption or unexpected result. The coordinator edits this log for approval and results, including actual paths, per-case findings, command exits, counts, warnings, discrepancies and pending prerequisites. A passing review permits a separately requested BUILD proposal. Test corrections require a separate proposal from `restaurant_tests`.

### Approved M2a.TEST r13

The developer approved `APPROVE M2a.TEST r13` for `restaurant_tests`. Opening HEAD was `73ab49539e849bc408379fb9ff522c7e26e44151`. The two unstaged paths were this log and `service/tests/Restaurant.Tests/ApiContractTests.cs`. The index and untracked inventory were empty. The four Git checks exited 0 with LF-to-CRLF notices for the two edited paths.

| Opening input | SHA-256 |
|---|---|
| `docs/build-progress.md` | `EEE90F96BBAB51B5EBC78B34EF6EB2CF669EC2A0E2F71E78E94A639575282191` |
| `docs/plans/M2a.md` | `12FE08A245A8E88E9BF07185499097ADDA42F260DF2D98D9724D94741C5A29DC` |
| `docs/acceptance-ledger.md` | `ADE7F177DD3D0F6811EF116CB0308FA9DF3C1D28A91E18E0A768F446E8CF8030` |
| `ApiContractTests.cs` | `BCA864260FD50C0B7629CAB7B61993BF2968D0D45117D030A88DAE3EBAB735AC` |
| `ApiHandlerTests.cs` | `F5BD448FC14B522FA0D68913968472D9159FF04D9F873AA8A311CDD2922F4270` |
| `RouteDispatchTests.cs` | `CEC531AF1AE46D6BA3D6711DBED3B806BAB0AA0D5F8ED252FA726086E33241A3` |
| `WireContractTests.cs` | `C6650243EBA5089928233BEE0B3B4ADE86DA1F971914571A131850F213FC3219` |
| 30-file author manifest defined in M2a.TEST r4 | `655CDEED688F0DB84219F38F4824ECAB87575DCF67DF244F3CD65831136FE281` |

Edit the four test files above under `service/tests/Restaurant.Tests/`. The five corrections retain the existing ledger IDs.

1. For `API-DISPATCH-LITERAL`, invoke anonymous `GET /dishes/popular` through `new APIHandler.Function().FunctionHandler(...)`. Require HTTP 200, exact JSON media type, false base64 flag and one valid list item with ID `popular-route-probe`. Check the list field casing, token kinds and display values. In M2a only the reserved popular delegate returns this synthetic item. The ordinary list delegate returns an empty array, so swapping them fails the cardinality check. BUILD supplies the bindings. Keep the existing injected recorder precedence check. For `API-DISPATCH-UNKNOWN`, require 404, JSON and the single member `"error":"Not Found"`.
2. For the `API-DECL-POST-REGISTER` request, `API-DECL-POST-DISHES`, `API-DECL-PUT-DISHES-BY-ID` and `API-OPENAPI-SCHEMAS`, check all admitted request and error branches recursively, including arrays and property types, references and parent constraints. Reject hidden Boolean alternatives and require both documented numerical and named dish enum forms. Preserve both registration HTTP 200 checks for the direct Message reference and its required non-null string target field.
3. For `API-DECL-GET-USERS-BY-ID-PROFILE-IMAGE`, `API-DECL-PUT-ME-PROFILE-IMAGE` and the aggregate, require the string and URL-object witnesses to match exactly one immediate branch at oneOf and at least one at anyOf. Exercise duplicate, reordered, missing and extra alternatives. Preserve all 12 r9 controls, including PUT /me and report alternatives.
4. For `API-DECL-GET-LOCATIONS`, `API-DECL-POST-REGISTER`, `API-DECL-POST-TABLES` and the aggregate, check the exact effective parameter set and final types and requiredness after operation overrides. Preserve guest bearer handling. Reject an added header or inherited cookie, XML registration input and JSON tables 400 output. Six controls cover required path id, required query fullName and optional query force.
5. For `API-DECL-GET-DISHES-BY-ID`, `API-WIRE-ERROR-OBJECT` and the aggregate, require a dish 404 JSON object with required non-null string error. Check the actual parsed Lambda response against that operation's resolved 404 JSON schema after the existing wire assertions. Three independent controls accept the canonical body, identify missing required traceId at the root and accept the extended body that supplies it.

Use fresh synthetic fixtures and zero AWS calls. Add 16 declaration mutations, one unknown-body regression, six requiredness controls, three schema-instance controls and the default-constructor case. Run from the repository root in the approved order.

```powershell
$project = 'service/tests/Restaurant.Tests/Restaurant.Tests.csproj'
$focus35 = @(
    'FullyQualifiedName~ReviewedDeclarationRejectsMutation'
    'FullyQualifiedName~UnknownRouteBodyRejectsExtraMembers'
    'FullyQualifiedName~EffectiveParameterOverrideRequiredness'
    'FullyQualifiedName~RegistrationSuccessDeclaration'
    'FullyQualifiedName~PublicSuccessSchemaAlternatives'
) -join '|'
$focus38 = "$focus35|FullyQualifiedName~Dish404InstanceMatchesResolvedSchema"

# After adding regression fixtures, before correcting the assertions
dotnet restore service/Restaurant.slnx --locked-mode
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test $project --no-build --filter $focus35

# After correcting the assertions and adding the three dish 404 instance rows
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test $project --no-build --filter $focus38
$routes = @(
    'FullyQualifiedName~DefaultConstructorRoutesKnownLiteral'
    'FullyQualifiedName~LiteralWinsEvenWhenParameterCandidateIsRegisteredFirst'
    'FullyQualifiedName~UnknownRouteReturnsNotFound'
) -join '|'
$wire = 'FullyQualifiedName~PreservesDocumentedErrorShape'
dotnet test $project --no-build --filter $routes
dotnet test $project --no-build --filter $wire
dotnet test $project --no-build --logger 'console;verbosity=detailed'
```

Expect restore and both builds to exit 0 with four projects built and zero warnings or errors. Expect 18 passes and 17 failures in the first focused replay and all 38 passes in the second. The three live route checks should return one pass and two scaffold 404 failures. The four wire rows should fail at missing injection. Expect 221 full-suite cases, 41 passed, 180 failed and zero skipped. Reconcile 70 missing registry, 74 missing OpenAPI, 34 missing injection and two literal-route 404s. Pinned NuGet packages, service bin and obj outputs and temporary runner files are permitted effects.

Verify HEAD, status, staged inventory, diff whitespace and file and manifest hashes at opening, handoff and close. Use the approval-entry hash of this log at handoff and author close. Verify the 26 other manifest inputs against opening and report actual test hashes. Stop on changed inputs, extra paths, interruption or unexpected results. The coordinator records the actual diff, case observations, command exits, counts, warnings, discrepancies and first unmet prerequisite. A matching run leads to a separately requested independent M2a.TEST-REVIEW r8 proposal.

### Approved M2a.TEST-REVIEW r7

The developer approved `APPROVE M2a.TEST-REVIEW r7` for `restaurant_reviewer`. Opening HEAD was `73ab49539e849bc408379fb9ff522c7e26e44151`. Git showed unstaged edits to this log and `service/tests/Restaurant.Tests/ApiContractTests.cs`. The staged and untracked inventories were empty. The four Git checks exited 0 with LF-to-CRLF notices for the two edited paths.

| Opening input | SHA-256 |
|---|---|
| `docs/build-progress.md` | `24020758AE6F327D8585BB78F3E674C03599E6E80E386386612F478A6AD4EE8A` |
| `docs/plans/M2a.md` | `12FE08A245A8E88E9BF07185499097ADDA42F260DF2D98D9724D94741C5A29DC` |
| `docs/acceptance-ledger.md` | `ADE7F177DD3D0F6811EF116CB0308FA9DF3C1D28A91E18E0A768F446E8CF8030` |
| `service/tests/Restaurant.Tests/ApiContractTests.cs` | `BCA864260FD50C0B7629CAB7B61993BF2968D0D45117D030A88DAE3EBAB735AC` |
| 31-file reviewer manifest defined in M2a.TEST-REVIEW r3, including the four service locks | `F3F1B321FF81708670BCED32A2F68EC68176B15739545883BDF5B81C1185C982` |

Review the HTTP 200 JSON declaration for `POST /register` through both `API-DECL-POST-REGISTER` and `API-OPENAPI-SCHEMAS`. Check the exact direct reference to `#/components/schemas/Message` before resolution, and the required non-null string `message` on its object target. Check the wrong and missing references, inline object, allOf and single- and multi-branch union wrappers, invalid target and invalid or missing message declarations. Inspect the controls for `PUT /me`, both profile-image operations and report alternatives.

Trace all 109 ledger definitions to assertions. Compare registry and OpenAPI expectations independently with the eight source tables, covering 69 operations across 51 paths, 41 Cognito and 28 NONE operations, both location parameter mappings, duplicates, omissions, extras, credentials, request fields, requiredness, casing, response statuses, shapes and media types. Inspect handler selection and counts through `FunctionHandler`, literal precedence, captures, unknown routes, credentials, errors and invocation isolation. Check fresh fixtures, the fixed UTC clock, external effects, wire casing and token types, CSV/PDF/XLS bytes, base64 flags, MIME types, filenames from the first report row's dates, and the three original scaffold cases.

At opening, handoff and close, use repository-scoped Git with `--no-optional-locks -c safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty` for `rev-parse HEAD`, `status --porcelain=v1 --untracked-files=all`, `diff --cached --name-status` and `diff --check`. Recompute the file and manifest hashes with `Get-FileHash`. Use the approval-entry hash of this log at handoff and close. Inspect the test diff with `git diff -- service/tests/Restaurant.Tests/ApiContractTests.cs`, `Get-Content -Encoding UTF8` and `rg -n`.

Run each feasible service command once, in order, from the repository root.

```powershell
dotnet restore service/Restaurant.slnx --locked-mode
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "FullyQualifiedName~RegistrationSuccessDeclaration|FullyQualifiedName~PublicSuccessSchemaAlternatives"
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "CaseId=API-DISPATCH-LITERAL"
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --logger "console;verbosity=detailed"
```

Expect exits 0, 0, 0, 1 and 1. Four projects should build with zero warnings and errors. All 12 focused checks should pass. The literal probe should receive scaffold 404 where its recorder expects 200. Of 194 full-suite tests, expect 15 passes, 179 failures and zero skips. Reconcile the failures to 70 missing registry, 74 missing OpenAPI, 34 missing injection support and one literal-route mismatch.

Complete all independent checks whose prerequisites hold. Report findings together by case ID and source line, and name the prerequisite for any blocked check. Stop on a changed input, extra repository path, interruption or out-of-scope effect. The expected reviewer-authored source diff is empty. Locked restore may download pinned NuGet packages. Generated outputs can include package cache entries, service bin and obj files and temporary runner files. The coordinator edits this log for approval and results, including actual paths, findings, exits, warnings, counts and blocked checks. A passing review permits a separately requested BUILD proposal. Corrections require a separate proposal from `restaurant_tests`.

### Approved M2a.TEST r9

The developer approved `APPROVE M2a.TEST r9` for `restaurant_tests`. HEAD was `73ab49539e849bc408379fb9ff522c7e26e44151`. The sole dirty path was this unstaged progress log. The index and untracked inventory were empty. The four opening Git checks exited 0. Git issued its LF-to-CRLF notice for this log.

| Opening input | SHA-256 |
|---|---|
| `docs/build-progress.md` | `636FE172EA8DFC46C302A8A0A28522EE2D3BF2D33350A48A752839E6112848A8` |
| `docs/plans/M2a.md` | `12FE08A245A8E88E9BF07185499097ADDA42F260DF2D98D9724D94741C5A29DC` |
| `docs/acceptance-ledger.md` | `ADE7F177DD3D0F6811EF116CB0308FA9DF3C1D28A91E18E0A768F446E8CF8030` |
| `service/tests/Restaurant.Tests/ApiContractTests.cs` | `4CC0FD9E06FF9BBE2BFA7295827BC88BB3817DD0E403986D60C93BA9FCBEA121` |
| 30-file author manifest defined in M2a.TEST r4 | `FC837DF56AF04BEE069DF7497193F574EBF2871AC996D3A51CDCD2BCAB75BFAD` |

The author edits `service/tests/Restaurant.Tests/ApiContractTests.cs`. Pass the operation row to the success matcher for `API-DECL-POST-REGISTER` and `API-OPENAPI-SCHEMAS`. Inspect the HTTP 200 JSON schema for `POST /register` before dereferencing. Require the exact direct reference `#/components/schemas/Message` and resolve it in the document. Its target must declare an object with a required string property named `message`. The property accepts omitted `nullable` or Boolean false.

Replace the six allOf and eight union-parent registration fixtures with ten direct-reference and target fixtures. Accept explicit false nullability. Reject a lookalike reference, missing target, inline object, allOf wrapper, non-object target, optional message, missing property definition, Boolean message and nullable string. Both mixed-purpose rows check omitted nullability, single-branch and extra-Boolean wrappers, an inline success control on `PUT /me`, and the existing profile-image and report alternatives.

After adding the fixtures and passing the operation row to the current matcher, run these commands from the repository root.

```powershell
dotnet restore service/Restaurant.slnx --locked-mode
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "FullyQualifiedName~PublicSuccessSchemaAlternatives"
```

Expect exits 0, 0 and 1. Both mixed-purpose rows should fail at the single wrapped reference, expected false and actual true. Then apply the registration check and run the following commands.

```powershell
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "FullyQualifiedName~RegistrationSuccessDeclaration|FullyQualifiedName~PublicSuccessSchemaAlternatives"
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "CaseId=API-DISPATCH-LITERAL"
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --logger "console;verbosity=detailed"
```

Expect exits 0, 0, 1 and 1. Both builds should compile four projects with zero warnings and errors. Expect 12 focused passes and a 404 for the literal route where its test expects 200. Expect 194 full-suite tests, 15 passed, 179 failed and zero skipped. Reconcile the failures to 70 missing registry, 74 missing OpenAPI, 34 missing injection support and one literal-route mismatch. Locked restore may download pinned NuGet packages. Generated outputs can include package cache entries, service bin and obj files and temporary runner files.

Use repository-scoped Git with `--no-optional-locks -c safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty` at opening, handoff and close for `rev-parse HEAD`, `status --porcelain=v1 --untracked-files=all`, `diff --cached --name-status` and `diff --check`. Recompute the file hashes and manifest. At handoff and author close use the coordinator's approval-entry hash for this log. Record the new test hash at close and verify the other 29 manifest inputs. Stop on changed inputs, extra paths, interruption or unexpected results. The coordinator edits this log for approval and results. A matching run leads to a separately requested independent M2a.TEST-REVIEW r7 proposal.

### Approved M2a.PLAN-REVIEW r4 (fresh handoff)

The developer approved `APPROVE M2a.PLAN-REVIEW r4` for the independent review of the registration amendment. At opening, HEAD was `73ab49539e849bc408379fb9ff522c7e26e44151`. Only this log had an unstaged edit. The staged and untracked inventories were empty. The four inventory and whitespace commands exited 0. Git issued its LF-to-CRLF notice for this log.

| Opening input | SHA-256 |
|---|---|
| `docs/plans/M2a.md` | `12FE08A245A8E88E9BF07185499097ADDA42F260DF2D98D9724D94741C5A29DC` |
| `docs/acceptance-ledger.md` | `ADE7F177DD3D0F6811EF116CB0308FA9DF3C1D28A91E18E0A768F446E8CF8030` |
| `service/tests/Restaurant.Tests/ApiContractTests.cs` | `4CC0FD9E06FF9BBE2BFA7295827BC88BB3817DD0E403986D60C93BA9FCBEA121` |
| `docs/build-progress.md` | `F2D71CEFF8E5FD3F8262C079E9954B93463CA4622040BB333BC1C792E5E46469` |

Use `fde12903d8f0c4152e02211ceda0e8ee9788019f` as the pre-amendment comparison commit. For `API-DECL-POST-REGISTER` and `API-OPENAPI-SCHEMAS`, check the literal HTTP 200 JSON reference to `#/components/schemas/Message` before resolution, its object target and required non-null string `message`. Check the wrong and broken reference, inline, wrapper, compatible union, Boolean, optional and nullable rejection criteria. Compare the plan with `PublicSuccessSchemaAlternatives`, the six `RegistrationSuccessAllOf` rows and the eight `RegistrationSuccessUnionParentType` rows. Check preserved endpoint, profile-image, report, registry, route, wire-format and error coverage. Check the future TEST-REVIEW instructions for all feasible checks, grouped findings, exits, warnings, counts, reconciled failure reasons and blocked prerequisites.

Use Git with `--no-optional-locks -c safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty`. At opening, handoff and review close use `rev-parse HEAD`, `status --porcelain=v1 --untracked-files=all`, `diff --cached --name-status`, `diff --check` and `Get-FileHash -Algorithm SHA256` for the four inputs. At handoff and review close use the progress hash computed after this approval entry. Use `git diff <pre-amendment-commit> HEAD -- docs/plans/M2a.md docs/acceptance-ledger.md` and `git show <pre-amendment-commit>:docs/acceptance-ledger.md`. Compare old and current ledger table IDs with total and unique counts and `Compare-Object -CaseSensitive`. Expect 109 rows and 109 unique IDs in each, identical ID sets, exactly two amended definitions and preserved evidence statuses. Use `rg -n` on the plan, ledger, roadmap, API contract, acceptance and platform guides and `Get-Content` on the contract tests.

The reviewer returns findings by case ID in chat. The expected reviewer-authored diff is empty. The proposed run has zero tests, downloads and generated files. The coordinator edits only this log for approval and results. Stop on a changed baseline, unexpected path or interruption. A passing result permits a separately requested TEST proposal. BUILD requires a passing TEST-REVIEW.

### Approved M2a.PLAN-REVIEW r4

The developer approved `APPROVE M2a.PLAN-REVIEW r4` in chat and requested the result before any further proposal. The expected HEAD was `fde12903d8f0c4152e02211ceda0e8ee9788019f`, with four modified tracked files and three untracked test files. The expected index was clean.

The independent reviewer proposed to compare the plan and ledger diff against the registration amendment, check the direct reference and target for both case IDs, compare the superseded matcher assertions with the test source, and check preserved endpoint, route and wire-format coverage. The review would inspect the handoff and TEST-REVIEW guidance, compare working-copy ledger IDs with `HEAD:docs/acceptance-ledger.md`, and report findings by case ID. The proposed evidence included 109 rows, 109 unique IDs and an empty ID comparison. The expected reviewer-authored diff was empty. The coordinator owned the progress entry.

### Approved M2a.PLAN r4

The developer approved `APPROVE M2a.PLAN r4` in chat. Opening HEAD was `fde12903d8f0c4152e02211ceda0e8ee9788019f`. The index was clean. Git showed unstaged edits to this log and `service/tests/Restaurant.Tests/ApiHandlerTests.cs`. The three untracked files in that test directory were `ApiContractTests.cs`, `RouteDispatchTests.cs` and `WireContractTests.cs`.

| Opening SHA-256 input | Value |
|---|---|
| `docs/plans/M2a.md` | `EA1A6B7FD33ABBE1630FB7999D1113AC1A53E3928AF66ABA9BC8C7621A75684C` |
| `docs/acceptance-ledger.md` | `A80131C756EAEDC359470461C4A41F4AAA7E22F40E6634813B91C6A5D9885D6A` |
| `docs/build-progress.md` | `B7B5BDD45EC51A62537387590835397C7C21194C8F097676DADD4107C9CD31E6` |
| `service/tests/Restaurant.Tests/ApiContractTests.cs` | `4CC0FD9E06FF9BBE2BFA7295827BC88BB3817DD0E403986D60C93BA9FCBEA121` |

The planner edits the registration inventory and acceptance guidance in `docs/plans/M2a.md` and the existing `API-DECL-POST-REGISTER` and `API-OPENAPI-SCHEMAS` definitions in `docs/acceptance-ledger.md`. Both declarations check the exact direct HTTP 200 JSON schema reference to `#/components/schemas/Message` before resolving it. The target must be an object with a required, non-null string `message`. Reject wrong and broken references, inline schemas, response wrappers including compatible unions, and Boolean, optional or nullable message properties.

The later TEST targets this operation, status and media type. Replace the registration-specific inline and nested assertions in `PublicSuccessSchemaAlternatives`, the six `RegistrationSuccessAllOf` rows and the eight `RegistrationSuccessUnionParentType` rows. Retain the valid reference and wrapper rejection, all profile-image and report alternatives, and existing registry, route, wire-format, error and other endpoint coverage. TEST-REVIEW completes every independent check that remains possible and reports findings together with actual command exits, warnings, test totals, reconciled failure reasons and blocked prerequisites. A passing TEST-REVIEW permits a separate BUILD proposal.

The coordinator edits this log for the approval, handoff and results. Verify HEAD, porcelain status, staged paths, whitespace, the three-document diff, 109 ledger rows, the two amended definitions, the next plan-review pointer and the four SHA-256 inputs. Check the coordinator's updated progress hash at handoff. The next step after a matching result is a separate `M2a.PLAN-REVIEW r4` proposal. Each later step requires its own approval.

### Approved M2a.TEST-REVIEW r6

The developer approved `APPROVE M2a.TEST-REVIEW r6` in chat. Opening HEAD was `fde12903d8f0c4152e02211ceda0e8ee9788019f`. The index was clean. Git showed unstaged edits to this log and `service/tests/Restaurant.Tests/ApiHandlerTests.cs`. Three files in that test directory were untracked, `ApiContractTests.cs`, `RouteDispatchTests.cs` and `WireContractTests.cs`.

| Opening SHA-256 input | Value |
|---|---|
| This log | `699C1F90B94574C45D841E0A90E319883F1FFEA1B9A75D19EED6A73E8AFE0473` |
| Contract test | `4CC0FD9E06FF9BBE2BFA7295827BC88BB3817DD0E403986D60C93BA9FCBEA121` |
| 31-file reviewer manifest defined in TEST-REVIEW r3, including all four service locks | `94A057DCEFEF15408B32D5240682D8A7358143B584ADA55CBA93C7BB57A4CC23` |

Start with the registration HTTP 200 assertion shared by `API-DECL-POST-REGISTER` and `API-OPENAPI-SCHEMAS`. Inspect the eight r7 rows for `oneOf` and `anyOf`. For the required `message`, reject a Boolean parent with a string branch and accept a string parent with that branch. At the response root, reject a Boolean parent with a referenced `Message` object and accept an object parent with that branch. Check references, nested and untyped unions, `allOf`, nullability and earlier regression controls.

Read the tracked test diff and three untracked test files with `git diff`, `Get-Content -Encoding UTF8` and `rg -n`. Trace all 109 ledger IDs to assertions. Compare registry and OpenAPI expectations independently with the eight contract tables. Check 69 operations, 51 public paths, 41 Cognito and 28 NONE operations, duplicates, omissions, extras, both location parameter mappings, request casing, schema shapes, status codes, media types and response alternatives. Trace both sides of `FunctionHandler`, including handler selection and call counts, literal precedence, captures, credential forwarding, fault responses, invocation isolation, fresh fixtures, the specified UTC clock and zero external effects. For CSV, PDF and XLS, check the exact filename against the first row's dates, MIME type, bytes and base64 flag.

If inspection passes, run each command once, in order, at the repository root.

```powershell
dotnet restore service/Restaurant.slnx --locked-mode
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "FullyQualifiedName~RegistrationSuccessUnionParentType|FullyQualifiedName~RegistrationSuccessAllOf|FullyQualifiedName~PublicSuccessSchemaAlternatives"
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "CaseId=API-DISPATCH-LITERAL"
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --logger "console;verbosity=detailed"
```

Expect exits 0, 0, 0, 1 and 1. Four projects should build with zero warnings and errors. All 16 focused rows should pass. The literal probe should receive 404 where it expects 200 for `GET /dishes/popular`. The full suite should discover 198 tests with 19 passed, 179 failed and zero skipped. Reconcile each failure by case and cause against 70 missing registry, 74 missing OpenAPI, 34 missing injection and one literal route.

At approval, handoff and close, verify the input hashes, HEAD, porcelain status, staged paths and whitespace with repository-scoped Git and `--no-optional-locks`. Use the coordinator's updated progress hash at handoff and close. The expected reviewer-authored source diff is empty. Locked restore may download pinned NuGet packages. Generated outputs may include NuGet cache entries, service `bin/` and `obj/` files and temporary runner files.

The coordinator edits only this log to record approval, handoff hash, actual paths, findings by case ID and source line, reached commands, exits, warnings, counts and the first pending check or next proposal. Stop on the first substantive finding, changed input, extra path, interruption or unexpected result. A test defect returns to `restaurant_tests` for a separate proposal. A passing review permits a separate M2a.BUILD r1 proposal.

### Approved M2a.TEST r7

The developer approved `APPROVE M2a.TEST r7` in chat. Opening HEAD was `fde12903d8f0c4152e02211ceda0e8ee9788019f`. The index was clean. Git showed unstaged edits to this log and `service/tests/Restaurant.Tests/ApiHandlerTests.cs`. Three files in that test directory were untracked, `ApiContractTests.cs`, `RouteDispatchTests.cs` and `WireContractTests.cs`.

| Opening SHA-256 input | Value |
|---|---|
| This log | `B58106F0CE605548E1A2D577EA13B59E66A1B34308C900B3BB5B0F979C13E256` |
| Contract test | `977CC2DC8DB0D31FD8224D7CCBC762E71490349B725ABF07F2280A837B396896` |
| 30-file author manifest defined in M2a.TEST r4 | `9056D0390177BDCBF99080476E06B783CAB338CFB963C31E054F620F9387F27B` |

`restaurant_tests` edits `service/tests/Restaurant.Tests/ApiContractTests.cs`. Add the eight-row theory `RegistrationSuccessUnionParentType`. Each row builds a fresh registration HTTP 200 JSON declaration in memory and calls the assertion shared by `API-DECL-POST-REGISTER` and `API-OPENAPI-SCHEMAS`. Exercise both `oneOf` and `anyOf`. For the required `message`, reject a Boolean parent with a string branch and accept a string parent with a string branch. At the response root, reject a Boolean parent with a referenced `Message` object and accept an object parent with the same branch. The fixtures need no credentials, clock, external clients or storage.

Run the following commands at the repository root before editing the matcher. Expect exits 0, 0 and 1. The four compatible rows should pass. All four contradictory rows should fail with expected false and actual true.

```powershell
dotnet restore service/Restaurant.slnx --locked-mode
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "FullyQualifiedName~RegistrationSuccessUnionParentType"
```

After reproduction, use the existing `Schema` intersection logic to apply an explicit enclosing type and its applicable nullable flag to each branch. Wrap the type constraint and cloned branch in `allOf`. Use the same operation at the response root and inside the exact-success matcher, including referenced and nested branches. An untyped union passes its original branches through. Run each command once, in order.

```powershell
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "FullyQualifiedName~RegistrationSuccessUnionParentType|FullyQualifiedName~RegistrationSuccessAllOf|FullyQualifiedName~PublicSuccessSchemaAlternatives"
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "CaseId=API-DISPATCH-LITERAL"
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --logger "console;verbosity=detailed"
```

Expect exits 0, 0, 1 and 1. Both builds should compile four projects with zero warnings and errors. All 16 focused rows should pass. The literal probe should receive 404 where it expects 200 for `GET /dishes/popular`. The full suite should discover 198 tests with 19 passed, 179 failed and zero skipped. Reconcile 70 missing registry, 74 missing OpenAPI, 34 missing injection and one literal route. Locked restore may download pinned NuGet packages. Generated outputs can include package-cache entries, service `bin/` and `obj/` files and temporary runner files.

At approval, handoff and close, verify HEAD, working-tree and staged paths, whitespace and input hashes. Use the repository-scoped Git safe-directory setting and `--no-optional-locks`. At handoff the coordinator supplies the updated progress hash. At close record the new contract-test hash and verify the other 29 manifest inputs. The coordinator records actual paths, per-row verdicts, exits, counts, discrepancies and the next step in this log. Stop on a changed input, extra path, interruption or unexpected result. A matching run leads to a separate M2a.TEST-REVIEW r6 proposal from `restaurant_reviewer`.

### Approved M2a.TEST-REVIEW r5

The developer approved `APPROVE M2a.TEST-REVIEW r5` in chat. Opening HEAD was `fde12903d8f0c4152e02211ceda0e8ee9788019f`. The index was clean. Git showed unstaged edits to this log and `service/tests/Restaurant.Tests/ApiHandlerTests.cs`. Three files in that test directory were untracked, `ApiContractTests.cs`, `RouteDispatchTests.cs` and `WireContractTests.cs`.

| Opening SHA-256 input | Value |
|---|---|
| This log | `EEB0ABFA329DB1CD29B5040A3331967B715489A32698020C7789243D8069138D` |
| Contract test | `977CC2DC8DB0D31FD8224D7CCBC762E71490349B725ABF07F2280A837B396896` |
| 31-file reviewer manifest defined in M2a.TEST-REVIEW r3, including all four service locks | `C523E9C286AF803F92190F7533D94D2ECCE829E79FA9BDA9DE022169AA1DF087` |

The independent reviewer starts with the registration HTTP 200 assertion shared by `API-DECL-POST-REGISTER` and `API-OPENAPI-SCHEMAS`. Check referenced and inline definitions of the required string `message` through `allOf`. Accept both mixed orders of nullability and reject two nullable definitions. Inspect omitted flags, wrappers without a type, both orders of conflicting types, the compatible string pair and the existing root and nested `oneOf` and `anyOf` controls.

Read the tracked test diff and three untracked tests using `git diff`, `Get-Content -Encoding UTF8` and `rg -n`. Trace all 109 ledger IDs to assertions. Compare both declaration targets with the eight contract tables, including the 69 operations, 51 public paths, 41 Cognito and 28 NONE operations, duplicates, omissions, extras, both location-parameter mappings, request casing, schemas, statuses, media types and response alternatives. Trace dispatch and serialization through the public `FunctionHandler`. Inspect the injection adapter, literal precedence, captures, call counts, credentials, invocation isolation, error handling, fresh fixtures, the specified UTC clock and external effects. For CSV, PDF and XLS, check the exact filename against the first row's dates, MIME type, bytes and base64 flag.

If source inspection passes, run each command once, in order, at the repository root.

```powershell
dotnet restore service/Restaurant.slnx --locked-mode
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "FullyQualifiedName~RegistrationSuccessAllOf|FullyQualifiedName~PublicSuccessSchemaAlternatives"
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "CaseId=API-DISPATCH-LITERAL"
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --logger "console;verbosity=detailed"
```

Expect exits 0, 0, 0, 1 and 1. Four projects should build with zero warnings and errors. The eight focused rows should pass. The literal probe should receive 404 where it expects 200 for `GET /dishes/popular`. The full suite should discover 190 tests, with 11 passes (eight schema rows and three M1 tests), 179 failures and zero skipped. Reconcile all failures by case and cause against 70 missing registry, 74 missing OpenAPI, 34 missing injection and one literal route.

At opening, handoff and close, verify the input hashes and use repository-scoped Git commands for HEAD, porcelain status, staged paths and whitespace. The coordinator supplies the handoff progress hash after this entry. The expected reviewer-authored source diff is empty. Locked restore may download pinned NuGet packages. Generated outputs may include package-cache entries, service `bin/` and `obj/` files and temporary runner files.

The coordinator edits only this log via `apply_patch` for approval and results. Preserve earlier attempts and record actual paths, findings by case ID and source line, reached commands, exits, warnings, counts and the first pending check or next proposal. Stop on the first substantive finding, changed input, extra path, interruption or unexpected result. A test defect returns to `restaurant_tests` for a separate correction proposal. A passing review permits a separate M2a.BUILD r1 proposal.

### Approved M2a.TEST r6

The developer approved `APPROVE M2a.TEST r6` in chat. Opening HEAD was `fde12903d8f0c4152e02211ceda0e8ee9788019f`. The index was clean. Git showed unstaged edits to `docs/build-progress.md` and `service/tests/Restaurant.Tests/ApiHandlerTests.cs` and three untracked files in the same test directory, `ApiContractTests.cs`, `RouteDispatchTests.cs` and `WireContractTests.cs`. Opening SHA-256 values matched `821E05824232B161F6677EB59123A083EF5A98B6036512EF90DDB1C579DA67CA` for this log, `8004233CF99A89E3EB0C9ECB378186C417EDE566A9DE140F2E07EB59F3671C2A` for the contract test and `1728C0EE185CF05484B7EDBC927D90EEC949BE189B722FA0D8382CA3C5B47BF6` for the 30-file author manifest defined in M2a.TEST r4.

`restaurant_tests` edits `service/tests/Restaurant.Tests/ApiContractTests.cs`. Extend `RegistrationSuccessAllOf` with nullable flags for the referenced and inline definitions of the required string `message`. Preserve the three existing type rows with omitted flags. Add three fresh in-memory registration HTTP 200 JSON fixtures. For the expected non-null message, accept both mixed orders and reject the pair where both definitions permit null. The fixtures exercise the assertion shared by `API-DECL-POST-REGISTER` and `API-OPENAPI-SCHEMAS`.

Run the following commands at the repository root before editing the matcher. Expect restore and build to exit 0. Expect the test to exit 1 with five passes and one failure for the non-nullable string followed by the nullable string.

```powershell
dotnet restore service/Restaurant.slnx --locked-mode
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "FullyQualifiedName~RegistrationSuccessAllOf"
```

After reproduction, update `OpenApi.Schema` to intersect nullability across resolved parts that explicitly declare a type. An omitted flag on a typed part defaults to false. An `allOf` wrapper without a type contributes no type constraint. Run each command once in order.

```powershell
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "FullyQualifiedName~RegistrationSuccessAllOf|FullyQualifiedName~PublicSuccessSchemaAlternatives"
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "CaseId=API-DISPATCH-LITERAL"
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --logger "console;verbosity=detailed"
```

Expect exits 0, 0, 1 and 1. Both builds should compile four projects with zero warnings and errors. All eight focused rows should pass. The literal probe should expect 200 and receive 404 for `GET /dishes/popular`. The full suite should discover 190 tests, with 11 passed, 179 failed and zero skipped. Reconcile 70 missing registry, 74 missing OpenAPI, 34 missing injection and one literal route. Locked restore may download pinned packages. Expected outputs include package caches, service `bin/` and `obj/` files and temporary runner files.

At handoff and close, verify the progress hash, author inputs, HEAD, porcelain status, staged paths and whitespace. At close record the new contract-test hash and verify the other 29 inputs. The coordinator records the handoff hash, actual paths, per-row verdicts, exits, warnings, suite totals, discrepancies and the next independent review. Stop on a changed input, extra path, interruption or unexpected result. A matching run leads to a separate M2a.TEST-REVIEW r5 proposal from `restaurant_reviewer`.

### Approved M2a.TEST-REVIEW r4

The developer approved `APPROVE M2a.TEST-REVIEW r4` in chat. Opening HEAD was `fde12903d8f0c4152e02211ceda0e8ee9788019f`. The index was clean. Git showed unstaged edits to `docs/build-progress.md` and `service/tests/Restaurant.Tests/ApiHandlerTests.cs`. The same test directory contained three untracked files, `ApiContractTests.cs`, `RouteDispatchTests.cs` and `WireContractTests.cs`. SHA-256 matched `37C2C2502120BCFFD1DD1C70028835F9E7FA5549D45E221F312F99F5D4FBFAE6` for this log and `8004233CF99A89E3EB0C9ECB378186C417EDE566A9DE140F2E07EB59F3671C2A` for the contract test. The 31-file review manifest defined in M2a.TEST-REVIEW r3 matched `4F5ACB1CEF14E34239FA70847607F9AEF3FC02484F87BD984AAC4B61DB57C0DF`.

The independent reviewer starts with the shared registration success assertion for `API-DECL-POST-REGISTER` and `API-OPENAPI-SCHEMAS`. Check that referenced and inline definitions under `allOf` reject both orders of conflicting Boolean and string types for the required `message` property and accept two string definitions. Trace required names, explicit types and nullability across references and compositions. Inspect root and nested union controls, arrays, maps and the documented profile-image and report alternatives.

Read the tracked test diff and three untracked test files with `git diff`, `Get-Content -Encoding UTF8` and `rg -n`. Trace all 109 ledger IDs to assertions. Compare all eight operation tables with the 69 declarations and 51 public paths, including duplicates, omissions, extras, 41 Cognito and 28 NONE overrides, both location parameter mappings, parameter names, request and response schemas, statuses and media types. Trace dispatch and wire tests through `FunctionHandler`, covering the reflection adapter, selection, call counts, captures, credentials, invocation isolation, error handling, serialization, fixture reset, the UTC clock and external effects. For CSV, PDF and XLS, check the exact filename against the first row's dates, MIME type, bytes and base64 flag.

If inspection passes, run each command once, in order, at the repository root.

```powershell
dotnet restore service/Restaurant.slnx --locked-mode
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "FullyQualifiedName~RegistrationSuccessAllOf|FullyQualifiedName~PublicSuccessSchemaAlternatives"
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "CaseId=API-DISPATCH-LITERAL"
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --logger "console;verbosity=detailed"
```

Expect restore and build to exit 0 with four projects built and zero warnings or errors. Expect five passing focused rows. The literal-route probe should exit 1 with expected 200 and actual 404 for `GET /dishes/popular`. The full suite should exit 1 with 187 tests, eight passed, 179 failed and zero skipped. The passes cover five schema rows and three M1 cases, including `API-DISPATCH-UNKNOWN`. Reconcile failures by case and cause against 70 missing registry, 74 missing OpenAPI, 34 missing injection and one literal route.

At opening, handoff and close, verify SHA-256 hashes and run repository-scoped Git checks for HEAD, porcelain status, staged paths and whitespace. The coordinator supplies the progress hash after this entry. The expected reviewer-authored source diff is empty. Locked restore may download pinned NuGet packages. Generated outputs can include package cache entries, service `bin/` and `obj/` files and temporary runner files. The coordinator edits only this log via `apply_patch` for approval and results, including findings by case ID and source line, actual paths, reached commands, exits, counts, warnings, discrepancies and the first pending check or next proposal. Stop at the first substantive finding, changed input, extra path, interruption or unexpected result. A test defect returns to `restaurant_tests` for a separate correction proposal. A passing review permits a separate BUILD proposal.

### Approved M2a.TEST r5

The developer approved `APPROVE M2a.TEST r5` in chat. At opening, HEAD was `fde12903d8f0c4152e02211ceda0e8ee9788019f`. The index was clean. Git showed unstaged edits to `docs/build-progress.md` and `service/tests/Restaurant.Tests/ApiHandlerTests.cs`, plus three untracked files in the test directory, `ApiContractTests.cs`, `RouteDispatchTests.cs` and `WireContractTests.cs`. Opening SHA-256 values matched `131E0B695E035DC9EDEACC8405A7675988C7C2A7EA7C7C38556501CA88D68035` for this log, `8004233CF99A89E3EB0C9ECB378186C417EDE566A9DE140F2E07EB59F3671C2A` for the edited contract test and `1728C0EE185CF05484B7EDBC927D90EEC949BE189B722FA0D8382CA3C5B47BF6` for the 30-file manifest defined in r4.

`restaurant_tests` verifies the existing tests. The expected author source diff is empty. Run these four commands once, in order, from the repository root.

```powershell
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "FullyQualifiedName~RegistrationSuccessAllOf|FullyQualifiedName~PublicSuccessSchemaAlternatives"
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "CaseId=API-DISPATCH-LITERAL"
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --logger "console;verbosity=detailed"
```

Expect all four projects to build with zero warnings and errors. The five focused rows should pass. The registration matcher should reject both conflicting `allOf` orders, accept two string declarations and pass the existing `oneOf` and `anyOf` controls. The shared assertion covers `API-DECL-POST-REGISTER` and `API-OPENAPI-SCHEMAS`. The literal-route probe should exit 1 with expected 200 and actual 404 for `GET /dishes/popular`. The full suite should exit 1 with 187 tests, eight passed, 179 failed and zero skipped. Reconcile 70 missing registry, 74 missing OpenAPI, 34 missing injection and one literal route.

At handoff and close, verify the hashes, HEAD, porcelain status, staged paths and whitespace with the repository-scoped Git safe-directory setting. Expected generated files are service `bin/` and `obj/` files and temporary runner outputs. Expected downloads are zero. The coordinator edits this log for approval, actual paths, exits, warnings, per-row observations, totals and discrepancies. Stop on a changed input, extra path, interruption or unexpected result. A matching run leads to a separate M2a.TEST-REVIEW r4 proposal from `restaurant_reviewer`.

### Approved M2a.TEST r4

The developer approved `APPROVE M2a.TEST r4` in chat. Opening HEAD was `fde12903d8f0c4152e02211ceda0e8ee9788019f`. The index was clean. Git showed unstaged edits to this log and `service/tests/Restaurant.Tests/ApiHandlerTests.cs`. The same test directory contained three untracked files, `ApiContractTests.cs`, `RouteDispatchTests.cs` and `WireContractTests.cs`.

The opening SHA-256 values were `CCE4E62F275B0580C7CCFDE4A1223D37516F8BFA312949FC1830E2FF49B73B3D` for this log and `D901644825F5773743C802A9CA23F9D6E0D759B89C48E438DA81706D79CEDAF8` for `ApiContractTests.cs`. The 30-file manifest matched `B3F430039399FBEA57432699E15978266F75D1332375E2C7737613CC609175DD`. It covers the 19 files from `git ls-files --cached --others --exclude-standard -- service/`, plus `AGENTS.md`, `global.json`, the propose-diff and restaurant-contract skills, the test-agent TOML, the M2a plan, the acceptance ledger and the README, API contract, acceptance and platform guides. Each UTF-8 manifest line contains the uppercase file SHA-256, two spaces, the forward-slash path and LF, in ordinal path order.

`restaurant_tests` edits `service/tests/Restaurant.Tests/ApiContractTests.cs`. Add a fresh in-memory registration HTTP 200 response per row, combining one referenced object and one inline object under `allOf`. Both require `message`. Exercise `MatchesSuccessContent`, shared by `API-DECL-POST-REGISTER` and `API-OPENAPI-SCHEMAS`, with the existing registration expectation.

```csharp
[Theory]
[InlineData("boolean", "string", false)]
[InlineData("string", "boolean", false)]
[InlineData("string", "string", true)]
public void RegistrationSuccessAllOf(string firstType, string secondType, bool expected)
```

Run the first three commands after adding the theory. Expect restore and build to exit 0. Expect the test run to exit 1 with one failure and two passes. Boolean then string should be accepted incorrectly. The reverse order should be rejected and two strings accepted.

```powershell
dotnet restore service/Restaurant.slnx --locked-mode
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "FullyQualifiedName~RegistrationSuccessAllOf"
```

After reproducing that failure, correct the property assignment in `OpenApi.Schema`. Collect repeated property definitions, resolve references and combine their constraints by property name. Reject incompatible explicit types, preserve the union of required names and accept compatible repeated declarations. Run the following commands at the repository root.

```powershell
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "FullyQualifiedName~RegistrationSuccessAllOf|FullyQualifiedName~PublicSuccessSchemaAlternatives"
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "CaseId=API-DISPATCH-LITERAL"
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --logger "console;verbosity=detailed"
```

Expect exits 0, 0, 1 and 1. All three new rows and both existing union rows should pass. The literal probe should expect 200 and receive 404. The full suite should discover 187 cases, with eight passed, 179 failed and zero skipped. Expected failures comprise 70 missing registry, 74 missing OpenAPI, 34 missing injection and one literal route. Locked restore may download pinned NuGet packages. Expected outputs include package caches, service `bin/` and `obj/` files and temporary runner files.

The coordinator edits this log to record approval, handoff hash, actual paths, three before-and-after observations, exits, totals, warnings, discrepancies and the first pending independent check. At handoff and close, verify hashes and run repository-scoped `git rev-parse HEAD`, `git status --porcelain=v1 -uall`, `git diff --cached --name-status` and `git diff --check`. Stop on a changed input, extra path, interruption or unexpected result. The next independent review requires its own M2a.TEST-REVIEW r4 proposal.

### Approved M2a.TEST-REVIEW r3

The developer approved `APPROVE M2a.TEST-REVIEW r3` in chat. Opening HEAD was `fde12903d8f0c4152e02211ceda0e8ee9788019f`. The index was clean. The log and `service/tests/Restaurant.Tests/ApiHandlerTests.cs` had unstaged edits. The same test directory contained three untracked files, `ApiContractTests.cs`, `RouteDispatchTests.cs` and `WireContractTests.cs`. The opening SHA-256 was `86C1690899292DB269147E87503823A450D9BE478855326A9B88962BD9ED253D` for the log and `D901644825F5773743C802A9CA23F9D6E0D759B89C48E438DA81706D79CEDAF8` for the corrected `ApiContractTests.cs`.

The 31-file manifest SHA-256 was `57F05F06EA62B6B1A13A10A1E39D88B44A43BAE34C1E49516943A0255603011D`. It covers the 19 files from `git ls-files --cached --others --exclude-standard -- service/`, plus `AGENTS.md`, `global.json`, the `propose-diff` and `restaurant-contract` skill files, the reviewer TOML, the M2a plan, the acceptance ledger, and the README, API contract, acceptance, platform and experience guides in `docs/build-plan/`. Each manifest line contains the uppercase file SHA-256, two spaces, the forward-slash path and LF. Hash the UTF-8 lines in ordinal path order. Hash this log separately.

Start with `API-DECL-POST-REGISTER` and `API-OPENAPI-SCHEMAS`. Trace both assertions to the shared matcher. For each of `oneOf` and `anyOf`, check that the required `message` accepts a string and a single string branch, and rejects a mixed Boolean in either order, a nested Boolean and an empty union. Check recursion through properties, array items and map values, including references, `allOf`, required fields and nullability. Check the existing root controls, valid profile-image alternatives, both JSON report arrays and the separate plain-text response.

Read the tracked test diff and all four authored test files. Trace all 109 ledger IDs to assertions. Compare the 69 declarations with the eight contract tables, including duplicates, omissions, extras, 51 public paths, 41 Cognito and 28 NONE operations, both location parameter mappings, request casing, statuses, schemas and media types. Trace dispatch, credentials, faults and serialization through `FunctionHandler`. Inspect the reflection adapter, selection, captures, recorder calls, invocation isolation, fixture reset, fixed clock and external effects. For CSV, PDF and XLS, check first-row dates, full filenames, MIME types, payload bytes and base64 flags.

If source inspection passes, run each command once, in order, at the repository root.

```powershell
dotnet restore service/Restaurant.slnx --locked-mode
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "FullyQualifiedName~PublicSuccessSchemaAlternatives"
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "CaseId=API-DISPATCH-LITERAL"
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --logger "console;verbosity=detailed"
```

Expect exits 0, 0, 0, 1 and 1. Both schema rows should pass. The literal route should return 404 where its test expects 200. Reconcile 184 total, five passed (the three M1 tests and both schema rows), 179 failed and zero skipped. Account for each failure by case and cause across 70 missing registry, 74 missing OpenAPI, 34 missing injection and one literal-route observation.

Use repository-scoped Git inventory and whitespace checks plus input hashes at handoff and close. Inspect source with `git diff`, `Get-Content` and `rg`. Expected reviewer-authored source diff is empty. Locked restore may download pinned NuGet packages. Generated outputs may include cache entries, service `bin/` and `obj/` files and temporary runner files. The coordinator edits only this log to record approval, actual paths, findings by case ID and source line, command exits, counts, warnings and the first pending check or next proposal. Stop at the first substantive finding, changed input, extra path, interruption or unexpected result. A test defect returns to `restaurant_tests` for a correction proposal. A pass permits a separate BUILD proposal.

### Approved M2a.TEST r3

The developer approved `APPROVE M2a.TEST r3` in chat. Opening HEAD was `fde12903d8f0c4152e02211ceda0e8ee9788019f`. The two unstaged edits and three untracked test files matched the preceding review. The index was clean. The opening SHA-256 values were `AC074D17BCFC7A354C13BF060E423EFC95DDD1F86A61109A53DDD6870ABFA2DE` for this log and `0C327127A437C123CAB29F52D816092D171D006D67950B9E66C657A5AFA77B39` for `ApiContractTests.cs`. The other eight inputs matched the proposal.

The test author edits `service/tests/Restaurant.Tests/ApiContractTests.cs`. Extend both rows of `PublicSuccessSchemaAlternatives` using fresh in-memory copies of the registration response schema. For the required `message` property, accept a string and a single string branch. Reject string and Boolean in either order, a nested Boolean and an empty union. Exercise the shared success-content assertion used by `API-DECL-POST-REGISTER` and `API-OPENAPI-SCHEMAS`. Keep the existing root, profile-image and report controls.

Run the following checks after adding the regression assertions.

```powershell
dotnet restore service/Restaurant.slnx --locked-mode
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "FullyQualifiedName~PublicSuccessSchemaAlternatives"
```

Expect restore and build to pass and both theory rows to fail on the first mixed property union. Then require every nested alternative to match in successful responses, recursively through properties, array items and map values. Preserve reference, composition, required-property and nullability checks, and existing request and error matching.

```powershell
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "FullyQualifiedName~PublicSuccessSchemaAlternatives"
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "CaseId=API-DISPATCH-LITERAL"
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --logger "console;verbosity=detailed"
```

Expect a successful build and both focused rows to pass. The literal probe should fail with expected 200 and actual 404. The full suite should run 184 tests, with 5 passed, 179 failed and zero skipped. Expected failures are 70 registry, 74 OpenAPI, 34 injection and one literal-route observation. Locked restore may download pinned NuGet packages. Generated outputs can include package cache entries, service `bin/` and `obj/` files and temporary runner files.

The coordinator edits this progress log. At handoff and close, verify input hashes, HEAD, status, staged paths and whitespace. Record actual paths, failure and pass by keyword, command exits, counts, discrepancies and the first pending independent check. Stop on a changed input, extra path, interruption or unexpected result. Independent review requires its own proposal.

### Approved M2a.TEST-REVIEW r2

The developer approved `APPROVE M2a.TEST-REVIEW r2` in chat. At opening, HEAD was `fde12903d8f0c4152e02211ceda0e8ee9788019f`. The index was clean. Git showed the two unstaged edits and three untracked test files listed under the r1 review. The log SHA-256 was `05E114D22D81263BBFBEACE9A71063DDF64A6E610C6363B783457C967C0AAA85`. The corrected `ApiContractTests.cs` matched `0C327127A437C123CAB29F52D816092D171D006D67950B9E66C657A5AFA77B39`.

The input manifest matched the approved SHA-256, `EE1DB8A5BF8890DD4F02C7BEF2AA36B78A29F3DD086DB5DD927C99C9CE3A3544`. Its lines contain the uppercase file SHA-256, two spaces and the repository path with forward slashes, in ordinal path order, encoded as UTF-8 with LF endings. The proposal described 31 manifest files including 20 under `service/`. The digest reproduced with 19 service files and 11 other files. The progress log is a separately hashed input.

Start with the r1 finding in `API-DECL-POST-REGISTER` and `API-OPENAPI-SCHEMAS`. Check the registration message and extra Boolean under both union keywords, both documented profile-image alternatives, and the two JSON report arrays with their separate plain-text response. Inspect media types, nested alternatives, references, `allOf`, nullability and empty alternatives.

Trace all 109 ledger IDs to assertions in the four authored test files. Compare the 69 declarations with the eight contract tables, including missing, duplicate and extra operations, 51 public paths, the 41 Cognito and 28 NONE overrides and both location parameter mappings. Check request casing, required fields, response statuses, schemas and media types. Trace dispatch, credentials, faults and serialization through `FunctionHandler`. Inspect the reflection adapter, fixtures, clock, recorder calls, invocation isolation and external effects. For CSV, PDF and XLS, check the first row's dates, full filename, MIME type, bytes and base64 flag.

If source inspection passes, run the five commands listed under Approved M2a.TEST r2 in order. Expect restore, build and both focused schema cases to pass. The literal probe should exit 1 with expected 200 and actual 404. The full suite should exit 1 with 184 tests, five passes, 179 failures and zero skipped. Reconcile 70 registry, 74 OpenAPI, 34 injection and one literal-route failure. The unknown-route case should pass.

At handoff and close, check Git HEAD, status, staged paths, whitespace, the manifest and the handoff progress hash. Use the tracked test diff and read the complete test sources. Expected reviewer-authored source diff is empty. Locked restore may download pinned NuGet packages and produce cache entries, service `bin/` and `obj/` outputs and temporary test-runner files. The coordinator edits only this log. Stop on the first substantive finding, changed input, extra path, interruption or unexpected result. Record actual paths, command exits, counts, case IDs and the first pending check.

### Approved M2a.TEST r2

The developer approved `APPROVE M2a.TEST r2` in chat. Opening HEAD was `fde12903d8f0c4152e02211ceda0e8ee9788019f`. The five working-tree paths and clean index matched the r1 review baseline. The opening progress SHA-256 was `58FC3C514C9B65894EA1AA04970FE7930E7A539517C0ADC8A214B11745905652`. The other seven input hashes listed under Approved M2a.TEST-REVIEW r1 matched. Two additional inputs matched their proposal hashes.

| Input | SHA-256 |
|---|---|
| `service/dnapp/lambdas/api-handler/Function.cs` | `2EDC8FB2054735C7D80B081A9835825DF21A3E5DB607FE1665153E454DBFB57E` |
| `service/tests/Restaurant.Tests/Restaurant.Tests.csproj` | `01D14ED8592DD2460095525E5EC56E089215735AFA2B644F9066102D2D819723` |

The test author will edit `service/tests/Restaurant.Tests/ApiContractTests.cs`. Group successful response shapes by media type in the assertion shared by `API-DECL-POST-REGISTER` and `API-OPENAPI-SCHEMAS`. Compare the exact media keys. Resolve references, normalize `allOf`, and match the leaves of direct schemas and nested `oneOf` or `anyOf` alternatives in both directions. Each leaf must match an expected shape and every expected shape must occur. Preserve nullability checks and reject empty alternative lists.

Add one in-memory theory row per union keyword. Both rows check that registration accepts the documented message and rejects an additional Boolean. For profile images they check both orders of the two allowed JSON shapes and reject a missing shape or an extra Boolean. For report generation they check both JSON row arrays with a separate plain-text response and reject moving the text alternative into JSON.

Run the following checks from the repository root.

```powershell
dotnet restore service/Restaurant.slnx --locked-mode
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "FullyQualifiedName~PublicSuccessSchemaAlternatives"
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "CaseId=API-DISPATCH-LITERAL"
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --logger "console;verbosity=detailed"
```

Expect restore, build and the two focused rows to pass. Expect the literal probe to fail with expected 200, actual 404, and the full suite to report 184 tests, five passed, 179 failed and zero skipped. The r1 failure counts are 70 registry, 74 OpenAPI, 34 injection and one literal route. Locked restore may download pinned NuGet packages. Expected generated outputs are NuGet cache entries, service `bin/` and `obj/` outputs and temporary runner files.

Use repository-scoped Git HEAD, porcelain status, cached name-status and diff whitespace checks. Recheck SHA-256 values at handoff and close, accounting for the coordinator's progress edit and the author's test edit. The coordinator records the actual paths, focused observations, checks, counts, warnings, discrepancies and first pending independent check in this log. Stop on changed inputs, extra paths, interruption or an unexpected result. Independent review needs a separate proposal.

### Approved M2a.TEST-REVIEW r1

The developer approved `APPROVE M2a.TEST-REVIEW r1` in chat. Opening HEAD was `fde12903d8f0c4152e02211ceda0e8ee9788019f`. The index was clean. Git showed unstaged edits to the progress log and `ApiHandlerTests.cs`, plus three untracked test files. All test filenames below are relative to `service/tests/Restaurant.Tests/`.

| Input | Opening SHA-256 |
|---|---|
| `docs/build-progress.md` | `44FEEF6A11A0E19FCF73D646F79138E53617E12C0FC4DDA21F80CDA73CF659CD` |
| `ApiHandlerTests.cs` | `F5BD448FC14B522FA0D68913968472D9159FF04D9F873AA8A311CDD2922F4270` |
| `ApiContractTests.cs` | `FFB85498E826091AC121B497F66E09BA98DB37C486060B91CC1632085268FFEB` |
| `RouteDispatchTests.cs` | `CEC531AF1AE46D6BA3D6711DBED3B806BAB0AA0D5F8ED252FA726086E33241A3` |
| `WireContractTests.cs` | `C6650243EBA5089928233BEE0B3B4ADE86DA1F971914571A131850F213FC3219` |
| `docs/plans/M2a.md` | `EA1A6B7FD33ABBE1630FB7999D1113AC1A53E3928AF66ABA9BC8C7621A75684C` |
| `docs/acceptance-ledger.md` | `A80131C756EAEDC359470461C4A41F4AAA7E22F40E6634813B91C6A5D9885D6A` |
| `docs/build-plan/api-contract.md` | `6A1027F9C8CDE12791845E70E1CDABCEADDDAE5541B5B7F6F4D3CEE800B810B1` |

Read the four authored tests and trace the 109 ledger IDs to assertions. Compare 69 declaration fixtures with the eight contract tables and inspect both registry and OpenAPI assertions. Check operation identity, 51 public paths, the 41 Cognito and 28 NONE overrides, both location parameter mappings, parameters, schemas, statuses and media types.

Trace dispatch and wire fixtures through `FunctionHandler`. Inspect the matcher, binder, serializer and reflection adapter for incorrect behavior the tests could accept and valid implementations they could reject. Check recorder calls, captures, isolation, credential forwarding, faults, wire shapes and zero external effects. For CSV, PDF and XLS, check sensitivity to first-row dates, bytes, MIME type, encoding flag and full filename.

If source inspection passes, run the following commands from the repository root.

```powershell
dotnet restore service/Restaurant.slnx --locked-mode
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "CaseId=API-DISPATCH-LITERAL"
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --logger "console;verbosity=detailed"
```

Expect restore and build to exit 0. Expect the literal probe to exit 1 with expected 200 and actual 404 for `GET /dishes/popular`. The full suite should exit 1 with 182 discovered, three M1 tests passing, 179 failing and zero skipped. Reconcile 70 registry, 74 OpenAPI, 34 injection and one literal-route failure. `API-DISPATCH-UNKNOWN` should pass.

Use repository-scoped Git HEAD, porcelain status, cached name-status, tracked test diff and whitespace checks, plus `Get-Content`, `rg` and SHA-256 hashes. Recheck the inventory and hashes at handoff and close using the coordinator's updated log hash. Locked restore may download pinned NuGet packages. Expected generated files are NuGet cache entries, service `bin/` and `obj/` outputs and temporary runner files.

Stop on a substantive finding, changed input, extra path, interruption or unexpected result. Return the affected case ID, file, line and first pending check. The expected reviewer-authored source diff is empty. The coordinator edits only this log to record approval, actual paths, findings and results. A pass leads to a separate BUILD proposal. A test defect goes to `restaurant_tests` for a correction proposal.

### Approved M2a.TEST r1

The developer approved `APPROVE M2a.TEST r1` in chat. At the opening check HEAD was `fde12903d8f0c4152e02211ceda0e8ee9788019f`, the index and working tree were clean, and Git listed zero untracked files.

| Opening input | SHA-256 |
|---|---|
| `docs/plans/M2a.md` | `EA1A6B7FD33ABBE1630FB7999D1113AC1A53E3928AF66ABA9BC8C7621A75684C` |
| `docs/acceptance-ledger.md` | `A80131C756EAEDC359470461C4A41F4AAA7E22F40E6634813B91C6A5D9885D6A` |
| `docs/build-plan/api-contract.md` | `6A1027F9C8CDE12791845E70E1CDABCEADDDAE5541B5B7F6F4D3CEE800B810B1` |
| `docs/build-progress.md` | `225DB9AA87C0EA6C24755B2CD70918538B4DF97EB6FE4AE7CB96C1BA0A3D8227` |
| `service/dnapp/lambdas/api-handler/Function.cs` | `2EDC8FB2054735C7D80B081A9835825DF21A3E5DB607FE1665153E454DBFB57E` |
| `service/tests/Restaurant.Tests/ApiHandlerTests.cs` | `CD1B76902560C6C4DB8A9EDAFEFB889B650DF44045B97583E1EF23BCB7A3E277` |
| `service/tests/Restaurant.Tests/Restaurant.Tests.csproj` | `01D14ED8592DD2460095525E5EC56E089215735AFA2B644F9066102D2D819723` |

The proposal covers 109 ledger cases. At handoff the test author verifies the baseline with the coordinator's updated progress hash, then uses `apply_patch` for the four files below in `service/tests/Restaurant.Tests/`.

| Action and path | Proposed change |
|---|---|
| Add `ApiContractTests.cs` | Independently compare registry metadata and OpenAPI with 69 table-derived operation fixtures. Cover all four integrity cases and the OpenAPI half of both location mappings. Check duplicate and missing or extra entries, 51 public paths, section totals 9/16/6/8/9/13/3/5, explicit 41 Cognito and 28 NONE overrides, guest bearer descriptions, parameters, required and nullable fields, enums, resolved references, success and error schemas, alternate responses and media. |
| Add `RouteDispatchTests.cs` | Exercise 11 dispatch cases, two faults, three credential cases and both location captures through the Lambda. Register the parameter candidate first. Verify selected handler counts, captures, matching boundaries, method and path normalization, query, raw body, invocation isolation, customer, guest and owner credentials, the 409 conflict and a generic 500 that omits the private fixture marker. |
| Edit `ApiHandlerTests.cs` | Retain the default-constructor unknown-route check. Add `[Trait("CaseId", "API-DISPATCH-UNKNOWN")]` to the fact and `Assert.Equal("application/json", response.Headers["Content-Type"]);` alongside its 404 and JSON error assertions. |
| Add `WireContractTests.cs` | Cover 17 wire cases through production binding and serialization. Check integer states, exact property casing, omitted defaults, explicit null, JSON scalars, plain text, four error shapes and CSV/PDF/XLS. Check the MIME type, encoding flag, content and full disposition filename derived from the first row's 2030-12-01 and 2030-12-07 dates. |

Use fresh synthetic C, W and J fixtures, a fake context and the ledger clock at `2030-01-07T10:00:00Z` when needed. Reuse the Function only for invocation isolation. Expected storage changes, queue messages, email deliveries and external client calls are zero. A test-local adapter discovers the public production registry, operation-handler injection point and wire types at runtime. The literal probe can call the current default handler while that seam is absent. A pass requires one call to the popular recorder and zero to the detail recorder. Wire fixtures supply typed values or faults to the production serializer.

Run each command from the repository root.

```powershell
dotnet restore service/Restaurant.slnx --locked-mode
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter "CaseId=API-DISPATCH-LITERAL"
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --logger "console;verbosity=detailed"
git -c safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty diff --check
git -c safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty --no-optional-locks status --short --untracked-files=all
```

Expect restore and build to exit 0. Expect the literal probe to exit 1 with expected 200, actual 404 for `GET /dishes/popular`. Expect the full suite to exit 1 for the missing M2a behavior and declarations, with all three M1 tests passing. Locked restore may download pinned packages. Expected generated files are NuGet cache entries, service `bin/` and `obj/` outputs and temporary test-runner files. Stop on a changed input, extra path, interruption or unexpected result, including setup or test-discovery failures. The coordinator records the actual diff, per-case outcomes, command exits, totals, warnings and discrepancies here. After the expected red run the next proposal is M2a.TEST-REVIEW r1 from `restaurant_reviewer`.

### Approved M2a.PLAN-REVIEW r3

The developer approved `APPROVE M2a.PLAN-REVIEW r3` in chat. Opening HEAD was `e6cd6ff55b8bec24517d8bcba3e54dd1ef30dcf2`. The index was clean. Git listed one unstaged edit to this log and two untracked files, the ledger and plan.

| Opening input | SHA-256 |
|---|---|
| `docs/build-progress.md` | `E57384FA5D1F5A36275A91D747AF658D2B8B75E76BC6A9B980347E85CB1337CC` |
| `docs/build-plan/api-contract.md` | `6A1027F9C8CDE12791845E70E1CDABCEADDDAE5541B5B7F6F4D3CEE800B810B1` |
| `docs/acceptance-ledger.md` | `A80131C756EAEDC359470461C4A41F4AAA7E22F40E6634813B91C6A5D9885D6A` |
| `docs/plans/M2a.md` | `EA1A6B7FD33ABBE1630FB7999D1113AC1A53E3928AF66ABA9BC8C7621A75684C` |

The reviewer checks the filename rule in the contract and plan, selects exactly one ledger row per case and derives the filename from that case's first fixture row. For `startDate=2030-12-01` and `endDate=2030-12-07`, the complete, case-sensitive `Content-Disposition` filename must equal `report_2030-12-01-2030-12-07.csv`, `report_2030-12-01-2030-12-07.pdf` and `report_2030-12-01-2030-12-07.xls` for the CSV, PDF and XLS cases respectively.

```powershell
rg -n 'report_<first-row-start>-<first-row-end>' docs/build-plan/api-contract.md docs/plans/M2a.md
rg -n '^\|[^|]*\bAPI-WIRE-(CSV|PDF|XLS)\b' docs/acceptance-ledger.md
```

Recheck HEAD, porcelain status with all untracked files and the four SHA-256 hashes at handoff and close, using the coordinator's updated log hash. Stop on a changed input, extra path, discrepancy or interruption. The reviewer reports one finding per case in chat. The expected reviewer-authored diff is empty. The coordinator edits only this log to record approval, actual paths and results. The review requires zero downloads, generated files or test runs.

### Approved M2a.PLAN r3

The developer approved `APPROVE M2a.PLAN r3` in chat. HEAD was `e6cd6ff55b8bec24517d8bcba3e54dd1ef30dcf2`. Git reported a clean index, an unstaged edit to this log and two untracked files, `docs/acceptance-ledger.md` and `docs/plans/M2a.md`.

| Opening input | SHA-256 |
|---|---|
| `docs/acceptance-ledger.md` | `6BC0591800E465C2EB14C60F50DE600DD117E5A6CD434E87655D090A7E5E2397` |
| `docs/build-progress.md` | `AA3557F7073D653295BEA935912E1B7A53421B40C5056F3A1797A0139532EEDA` |
| `docs/plans/M2a.md` | `EA1A6B7FD33ABBE1630FB7999D1113AC1A53E3928AF66ABA9BC8C7621A75684C` |
| `docs/build-plan/api-contract.md` | `6A1027F9C8CDE12791845E70E1CDABCEADDDAE5541B5B7F6F4D3CEE800B810B1` |

In `API-WIRE-CSV`, `API-WIRE-PDF` and `API-WIRE-XLS`, the planner will specify first fixture row dates `startDate=2030-12-01` and `endDate=2030-12-07`. The `Content-Disposition` filename parameter must equal `report_2030-12-01-2030-12-07.csv`, `report_2030-12-01-2030-12-07.pdf` and `report_2030-12-01-2030-12-07.xls`, respectively. The edits cover the fixture and filename expectations in those three rows. Evidence stays Pending.

Recheck HEAD, Git status and input hashes with the coordinator's progress hash at handoff. Apply the edits with `apply_patch`, inspect the three rows with `rg`, verify the full ledger SHA-256 against `A80131C756EAEDC359470461C4A41F4AAA7E22F40E6634813B91C6A5D9885D6A`, run `git diff --check` and repeat the inventory. The coordinator records actual paths, per-case results, hashes, any discrepancy and the pending independent review in this log. The proposal requires zero downloads or generated files.

### Approved M2a.PLAN-REVIEW r2

The developer approved `APPROVE M2a.PLAN-REVIEW r2` in chat. At opening, HEAD was `e6cd6ff55b8bec24517d8bcba3e54dd1ef30dcf2` and the index was clean. The only tracked edit was this log, SHA-256 `5DE6C151687931E03A346F3887146563235AA6723CA6CA541BC36ED98DCD2895`. The untracked plan and ledger matched their r1 review hashes. The 16-file supporting manifest matched `F667CCB1E5D8650EED19461143888C6814DB742E484165AF817F50B18AEA3AE4`.

The reviewer reads exactly one operation table per group in each of four documents. For each of the eight groups, validate the header and separator, consume only contiguous data rows and verify the width before reading a cell. In the six-column API contract and nine-column plan inventory, the complete first cell supplies the operation. In the eight-column ledger declaration tables, it must contain the declaration ID, middle dot and operation. In the two-column roadmap assignment tables, split the second cell on the spaced middle dot and take the owner from the first. Each operation is a whole backticked method and path. Compare paths case-sensitively and check query parameters as request data. Record the file and line for a malformed row, ambiguous table or unexpected count.

1. Compare both planner documents independently to the source tables and assignments. Expect 69 unique method/path pairs across 51 templates, 41 Cognito and 28 NONE operations, and group totals of 9, 16, 6, 8, 9, 13, 3 and 5. Check ownership, credentials, wire requests, success and error responses, and effects. Verify both public `{id}` mappings preserve `locationId=L` at the handler and the DELETE preserves `dishId=salad`.
2. Check 109 unique eight-column ledger cases, including 69 declarations and 40 other cases. Inspect sources, outcomes, evidence status, routing, errors, request isolation, credential forwarding, JSON typing and casing, null and omitted fields, CSV/PDF/XLS proxy responses, fixture reset, the UTC clock, recording handlers and zero local side effects.
3. Check proposed production and test paths against the scaffold. Inspect the planned locked restore, nonincremental build and test commands as text. Check the expected first 404 for `GET /dishes/popular`, the existing 404 for `GET /missing-fixture` and the later owners of storage, gateway/preflight, feature, browser and deployed evidence.

Use the six Git inventory commands and the UTF-8 reads and SHA-256 checks listed under the r1 review at opening, handoff and close. Supply the updated progress hash at handoff. The reviewer reports findings in chat by source row or case ID. The expected reviewer-authored source diff is empty. The coordinator edits only this log via `apply_patch` at opening and close and preserves prior attempts. Downloads, generated files, build outputs and remote effects are expected to be zero. A changed input, extra path, unexpected result or interruption stops the review. Record the disposition, actual paths and first pending check. A pass leads to a separate `M2a.TEST r1` proposal. A discrepancy returns to the planner for a separately proposed correction.

### Approved M2a.PLAN-REVIEW r1

The developer approved `APPROVE M2a.PLAN-REVIEW r1` in chat. At the opening check, HEAD was `e6cd6ff55b8bec24517d8bcba3e54dd1ef30dcf2` and the index was clean. The only tracked edit was this log, SHA-256 `874D7626AFBF209F4676D139B21E23A617E962261D645FD5F8AFA10F0C94FBE0`. The two untracked files were `docs/plans/M2a.md` (`EA1A6B7FD33ABBE1630FB7999D1113AC1A53E3928AF66ABA9BC8C7621A75684C`) and `docs/acceptance-ledger.md` (`6BC0591800E465C2EB14C60F50DE600DD117E5A6CD434E87655D090A7E5E2397`).

The supporting manifest matched `F667CCB1E5D8650EED19461143888C6814DB742E484165AF817F50B18AEA3AE4`. Its 16 inputs are the root instructions, reviewer TOML, propose-diff and restaurant-contract skills, six build-plan guides, service build properties and solution, API handler and its project, and the M1 API handler test and its project. The manifest hashes UTF-8 lines in ordinal path order. Each line contains the uppercase file SHA-256, two spaces, the forward-slash relative path and LF.

1. Compare both planner documents independently to the eight API tables and roadmap assignments. Check missing, extra and duplicate pairs, all 69 methods across 51 templates, the 41 Cognito and 28 NONE operations, and section counts of 9, 16, 6, 8, 9, 13, 3 and 5. Check each operation's owner, credential, wire shapes, responses, rejections and eventual effects. Verify both public `{id}` mappings preserve `locationId=L` at the handler and the DELETE preserves `dishId=salad`.
2. Check 109 ledger definitions for unique stable IDs, eight columns, source references, observable assertions and evidence status. Check the 69 declaration cases and 40 other cases for routing, errors, request isolation, credential forwarding, JSON typing and casing, null and omission, CSV/PDF/XLS proxy responses, fixtures, clock, recording handlers and zero local side effects.
3. Check proposed production and test paths, locked restore, build and test commands, the first expected 404 for `GET /dishes/popular` and preservation of the passing unknown-route case. Check ownership of later storage, gateway/preflight, feature, browser and deployed evidence. Runtime observations stay pending.

At opening, handoff and close, use Git prefix `git --no-optional-locks -c safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty` with `rev-parse --verify HEAD`, `status --porcelain=v1 --untracked-files=all`, `diff --check`, `diff --name-status`, `diff --cached --name-status` and `ls-files --others --exclude-standard`. Use `Get-FileHash -Algorithm SHA256 -LiteralPath` and `Get-Content -Encoding UTF8 -LiteralPath` on the named inputs. At handoff use the updated progress hash. The reviewer returns findings in chat with source rows or case IDs and an empty authored source diff. The only proposed edits are the coordinator's opening and closing entries in this log via `apply_patch`. Expected downloads, generated files, build outputs and remote effects are zero.

Stop on a changed input, extra path, unexpected result or interruption. Record actual paths, checks, findings, disposition and the first pending check when applicable. A pass leads to a separate `M2a.TEST r1` proposal. A discrepancy goes back to the planner for a separately proposed correction.

### Approved M2a.PLAN r2

The developer approved `APPROVE M2a.PLAN r2` in chat. HEAD was `e6cd6ff55b8bec24517d8bcba3e54dd1ef30dcf2`. The only dirty path was the unstaged edit to this log, SHA-256 `459A15E43E1BD0DFADCC0FF2B4B1CB764135C80DA35C4F1D9C13B1F31A46D7CD`. All 14 remaining input hashes matched the r1 manifest. The plan directory, both proposed documents and `service/openapi.json` were absent.

The planner will add `docs/plans/M2a.md` and `docs/acceptance-ledger.md` with the operation inventory, future implementation and test paths, dispatch and wire cases, fixtures and expected first failure detailed in the r1 proposal below. The eight-column ledger assigns 69 permanent declaration IDs and separate cases for each distinct routing, mapping, credential and serialization outcome. Unrun observations are Pending. The coordinator edits `docs/build-progress.md` at opening and close, preserving r1.

1. Recheck `git rev-parse --verify HEAD`, `git status --porcelain=v1 --untracked-files=all`, the destinations with `Test-Path -LiteralPath` and the input hashes with `Get-FileHash -Algorithm SHA256`. Use the per-command Git options `-c safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty --no-optional-locks`. Supply the new progress hash at handoff.
2. Use `apply_patch` for the two additions. Read both directly with `Get-Content -LiteralPath`. Check their declarations independently against the eight source tables, unique ledger IDs, the two public location-parameter mappings, the 69 method/path pairs, 51 paths, 41 Cognito and 28 NONE operations and section totals 9, 16, 6, 8, 9, 13, 3 and 5. Document locked restore, nonincremental build and xUnit verification for a future step.
3. Check `git diff --check`, `git diff --name-status`, `git diff --cached --name-status` and `git ls-files --others --exclude-standard`. Expect one tracked progress edit, two new Markdown files and a clean index. Record actual paths, counts, hashes, checks and discrepancies at close. The step has zero downloads, generated outputs and remote effects. Stop on a changed input, extra path, unexpected result or interruption. On success, the next proposal is M2a.PLAN-REVIEW r1 from `restaurant_reviewer`.

### Approved M2a.PLAN r1

The developer approved `APPROVE M2a.PLAN r1` in chat. At the opening check, HEAD was `e6cd6ff55b8bec24517d8bcba3e54dd1ef30dcf2`. The working tree and index were clean. All 15 SHA-256 values matched the planner's proposal, including `3B6496DF87317CF2289D492D49CC989C6FA5B060ACABCC73C2675A0EDA759B79` for this log. The inputs were the root instructions, two skills, the planner definition, this log, six packet guides, the API Function and its project, and the M1 API handler test and its project. The plan directory, both proposed additions and `service/openapi.json` were absent.

| Action and owner | Path | Approved content |
|---|---|---|
| Add, planner | `docs/plans/M2a.md` | Map each operation to its source row, feature owner, registry and public templates, access, actor and credential, request casing, response, rejection and eventual effects. Specify dispatch, wire types, fixtures, target paths and future checks. |
| Add, planner | `docs/acceptance-ledger.md` | Use the packet's eight columns. Define 69 permanent declaration cases and distinct cases for routing, credentials, mappings and serialization. Set unrun observations to Pending. |
| Edit, coordinator | `docs/build-progress.md` | Record approval, UTC time, baseline and proposal before handoff. At close add actual paths, counts, checks, discrepancies and the next proposal. Preserve earlier attempts. |

Compare the registry and public OpenAPI 3.0 document independently to the eight contract tables. Check exact method, template, casing, required parameters, schemas, media types and operation security. Detect missing, extra and duplicate declarations. Define `cognito_authorizer` as an API key in the Authorization header. Describe guest bearer validation in the operation. For DELETE location dish and GET all location tables, the public path parameter is required `id`. Verify concrete handlers receive `locationId=L` and the DELETE also receives `dishId=salad`.

Cover literal precedence, named capture, method normalization, trailing slashes, case-sensitive paths, an empty internal parameter, an extra segment, unknown method and unknown path. Check 404 with `{"error":"Not Found"}`, request forwarding, isolation across reused dispatcher invocations, a documented domain error and a generic 500 from a throwing stub. Use fresh recording handlers, separate synthetic customer, guest and owner credentials, and `2030-01-07T10:00:00Z` where a timestamp is needed. Dispatch cases expect zero stored keys, queue messages or mail. Cover numeric states, session creation with status 200 and PascalCase keys, dish list/detail casing, omission and null, JSON strings, plain text, error bodies and CSV/PDF/XLS proxy representations.

Document the future production targets `service/openapi.json` and the API Lambda's `Function.cs`, `RouteRegistry.cs`, `RouteDispatcher.cs` and `WireContracts.cs`. Future test targets are `ApiHandlerTests.cs`, `ApiContractTests.cs`, `RouteDispatchTests.cs` and `WireContractTests.cs` in `service/tests/Restaurant.Tests/`. The expected first behavioral failure is the scaffold 404 for `GET /dishes/popular`. The existing unknown-route case passes. Document the future commands `dotnet restore service/Restaurant.slnx --locked-mode`, `dotnet build service/Restaurant.slnx --no-restore --no-incremental` and `dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build`. M2c owns rendered gateway and 51 preflight checks. M7e requires successful feature invocations. Browser and deployed observations retain their assigned owners.

1. Recheck HEAD, porcelain status, destination absence and input hashes with `git rev-parse --verify HEAD`, `git status --porcelain=v1 --untracked-files=all`, `Test-Path -LiteralPath` and `Get-FileHash -Algorithm SHA256`. Use the Git options `-c safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty --no-optional-locks`. After recording approval, supply the updated progress hash to the planner.
2. Use `apply_patch` for the two additions and the progress entries. Read the additions with `Get-Content -LiteralPath`. Compare the 69 declarations in memory against the source tables. Check unique ledger IDs, both parameter mappings, 51 templates, 41 Cognito and 28 NONE operations, and group totals of 9, 16, 6, 8, 9, 13, 3 and 5.
3. Check `git diff --check`, `git diff --name-status`, `git diff --cached --name-status` and `git ls-files --others --exclude-standard`. Expect one tracked edit, two new Markdown files and a clean index. Record closing hashes and results. The step has zero downloads, generated outputs and remote effects. On success, the next proposal is M2a.PLAN-REVIEW r1 from `restaurant_reviewer`.

### Approved SERVICE-BOOT.DISCOVER r1

The developer approved `APPROVE SERVICE-BOOT.DISCOVER r1` in chat. At the opening check, the repository root was `C:/Users/Admin/IdeaProjects/green-and-tasty` and HEAD was `8ced89c59e8d8e5aa6d243322c74dd2fd916ead3`. The two unstaged paths were `AGENTS.md` and `docs/build-progress.md`. The three untracked paths were `.agents/skills/restaurant-contract/SKILL.md`, `.agents/skills/restaurant-platform-proof/SKILL.md` and `.codex/agents/restaurant-planner.toml`. The index was clean. The opening SHA-256 for this log was `7A3D8E08BC09E09F63D008AC6D3581A53C28D376409CD126E175F8272A4EBB9E`.

1. Recheck the root, HEAD, dirty paths and input SHA-256 values with `git rev-parse --show-toplevel`, `git rev-parse --verify HEAD`, `git status --porcelain=v1 --untracked-files=all` and `Get-FileHash -Algorithm SHA256`. Use the per-command Git options `-c safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty --no-optional-locks`. Compare the six guides and nine definitions to the BOOT discovery and SERVICE-BOOT records. Record approval and UTC time in this log after the baseline matches.
2. Record the output and exit code of `codex.cmd --version`, the OS from `[Environment]::OSVersion.VersionString`, the PowerShell executable from `(Get-Process -Id $PID).Path` and the version from `$PSVersionTable.PSVersion`.
3. Use `Get-Item -LiteralPath` and `Get-FileHash -Algorithm SHA256` to verify nine regular files against their approved contents. Compare the active repository instruction block to the complete root `AGENTS.md`.
4. Compare the active agent selector's names and descriptions to the four TOML files for `restaurant_builder`, `restaurant_tests`, `restaurant_reviewer` and `restaurant_planner`. Match the names, descriptions and resolved project paths of `propose-diff`, `scaffold-proof`, `restaurant-contract` and `restaurant-platform-proof` in the active skills catalog. Expect four project agents and four project skills.
5. Check the closing inventory with `git diff --check`, `git diff --name-status`, `git diff --cached --name-status` and `git ls-files --others --exclude-standard`. Recheck the definition hashes and read back the progress entry. Stop at the first discrepancy or interruption and record the first pending check.

The coordinator edits only `docs/build-progress.md` with `apply_patch` at approval and close. Preserve prior attempts. Record the environment, loaded instruction source, names and counts, command results, actual paths and UTC time. Discovery uses zero downloads, generated files or agent dispatches. A pass records the next proposal as M2a.PLAN r1 from `restaurant_planner`.

### Approved SERVICE-BOOT r1

The developer approved `APPROVE SERVICE-BOOT r1` in chat. At the opening check, HEAD was `8ced89c59e8d8e5aa6d243322c74dd2fd916ead3`. The only dirty path was the existing unstaged edit to `docs/build-progress.md`. The staged and untracked counts were zero. All three add destinations and both new skill directories were absent.

| Input | Opening SHA-256 |
|---|---|
| `AGENTS.md` | `20E72C4DC2A60637FDD444002C018767B685B2969F8AC97999DCFCCA99AEDB5C` |
| `.agents/skills/propose-diff/SKILL.md` | `EF2626705F495EE9350671E4BB485E01015B173DA67F9B807D550D3A50A65EE1` |
| `docs/build-progress.md` | `83E9265ECBCDE013D491DC3A6C99E3DAC6ADC3A06D6041D8914C42F73A76B1F4` |
| `docs/build-plan/README.md` | `5CA66B64DCA590D9E68A446402F91560BD4D83BDA219CD32F0AFAF903850AE43` |
| `docs/build-plan/scaffold.md` | `DC6ACA37AAB429CA027576F984DA1C411F99D725B21E47305D3FC5ADD7DF1BFF` |
| `docs/build-plan/acceptance.md` | `14490A7EF9F818EC906C5098871CE6170C9EC96F157860D04E3DB9D61ADD05E9` |
| `docs/build-plan/api-contract.md` | `6A1027F9C8CDE12791845E70E1CDABCEADDDAE5541B5B7F6F4D3CEE800B810B1` |
| `docs/build-plan/platform.md` | `C9816605CE918C96E3D38030EFCDE2EB20C0CEB3206E986F6F7341E2555D7A5A` |
| `docs/build-plan/experience.md` | `AF0E1C9E7A0C583D1379EAA24CA1A9E748D378363668E473E7E7ADB582FFCBF7` |

| Action | Approved path and content |
|---|---|
| Add | `.codex/agents/restaurant-planner.toml` from the first fenced block in scaffold section 6. |
| Add | `.agents/skills/restaurant-contract/SKILL.md` from the second block, including all eleven instructions. |
| Add | `.agents/skills/restaurant-platform-proof/SKILL.md` from the third block, including all ten instructions. |
| Edit | Append one blank line and the eight lines of the fourth block to the existing bytes of `AGENTS.md`. |
| Edit | Preserve prior attempts in `docs/build-progress.md`. Record the approval and proposal before installation. Record the observed paths, results and next action afterward. |

1. Recheck the baseline with `git rev-parse --verify HEAD`, `git status --porcelain=v1 --untracked-files=all`, `Get-FileHash -Algorithm SHA256` and `Test-Path -LiteralPath`. Use the per-command Git option `-c safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty`.
2. Record this approval. Create the two skill directories and the three regular files. Copy the exact section 6 block bodies as UTF-8 without BOM, using LF and omitting fences. Append the fourth block to `AGENTS.md`. Request scoped tool permission for the protected paths. On a blocked write, record the actual inventory and stop for a separate handoff.
3. Read back the three files and compare their full contents to the source. Compare the complete `AGENTS.md` to its starting bytes plus the approved append. Run `git diff --check`, `git diff --name-status`, `git diff --cached --name-status` and `git ls-files --others --exclude-standard`.
4. Record the outcome and recheck the closing inventory. Expect three added files, two edited files, zero staged paths and zero downloads. The successful handoff is `SERVICE-BOOT r1 installed. Fresh-session discovery pending.` The next trusted session proposes `SERVICE-BOOT.DISCOVER r1` to record the client version and check four project agents and four project skills.

### Approved M1d.2 r3

The developer approved `APPROVE M1d.2 r3` in chat. At `2026-12-08T17:41:20.7680236Z` the coordinator verified branch `main` at `8ced89c59e8d8e5aa6d243322c74dd2fd916ead3`. Git listed 80 tracked files, including 28 browser, 16 service and four foundation files. The progress log was the sole unstaged edit. Staged, untracked and tracked-but-ignored counts were zero.

| Opening input | SHA-256 |
|---|---|
| Progress log before recording approval | `6A1EA689B31575A1D1AA462878088D19549C2D4DF5DA3E22EEECA324176BA2BC` |
| Scaffold guide | `DC6ACA37AAB429CA027576F984DA1C411F99D725B21E47305D3FC5ADD7DF1BFF` |
| 82-file manifest defined in M1d.2 r1 | `F3E4E5EC41E9B6343A25FBEE2BB0604E85C7A52ADD449234787A1707DD559C42` |
| Portable `node.exe` | `B3094D0B49F9AD602262A9921551737BB97637C05DD357A06AE98188D7290AA3` |
| Bundled `node_modules/npm/bin/npm-cli.js` | `3CE7CBA6F5128DD5F54C98B6A5036B0F850496878CC2E21044B675FE3C594E3E` |

The six lock hashes match the M1d.1 r1 closing table. At handoff and close, repeat the Git inventory and whitespace check specified in M1d.2 r1. Compare the manifest, individual locks and updated progress hash. Review the deliverables, five test bodies and generated and private exclusions against the recorded inventories and scaffold section 5.

Run the browser checks once under native Git Bash using LF-normalized input, the recorded Chrome executable, disabled Angular analytics and the existing npm cache. Set `npm_config_prefer_offline=true`, `npm_config_offline=false` and `npm_config_update_notifier=false`. Report the command, working directory, versions, UTC times and exit status. Verify bootstrap hashes, Node `v24.16.0` and bundled CLI `11.13.0` before installing the temporary toolchain.

```bash
run=/c/Users/Admin/AppData/Local/Temp/m1a1-r2-b35b7618703a4cf59180eadf86551826
nodebin="$run/node-v24.16.0-win-x64"
export PATH="$nodebin:/usr/bin:$PATH"
export npm_config_cache="$(cygpath -am "$run/npm-cache")"
export CHROME_BIN='C:\Program Files\Google\Chrome\Application\chrome.exe'
toolprefix=$(mktemp -d -t m1d2-r3-npm.XXXXXXXX)
"$nodebin/node.exe" "$nodebin/node_modules/npm/bin/npm-cli.js" install \
  --global --prefix "$(cygpath -am "$toolprefix")" \
  --registry=https://registry.npmjs.org/ --ignore-scripts --no-audit --no-fund npm@11.19.1
export PATH="$toolprefix:$nodebin:/usr/bin:$PATH"
hash -r
```

Verify `command -v` for node, npm and npx, `node -p 'process.execPath'`, and filesystem identity against the portable executable and temporary launchers. Check the installed npm package version and both launcher versions. From `web/`, use Node's `execFileSync(process.env.ComSpec, ["/d", "/c", command])` for `node --version`, `npm --version` and `npx --version`. Require `v24.16.0`, `11.19.1` and `11.19.1` in both environments. Verify Chrome and `pwd -P` before printing `BEGIN npm ci`.

Run the browser, service and foundation commands in the M1d.2 r2 proposal in that order. In the browser gate check the bundle hook, emitted URL and nonempty index. Require the missing-URL build to exit 1 during prebuild with the specified error, identical generated-environment hashes and zero later hooks. Expect two Jasmine passes. Require SDK 10.0.404, four built projects and three xUnit passes. Require Terraform 1.14.7 on Windows AMD64, the locked AWS provider 5.100.0, clean formatting, successful backend-disabled initialization in a fresh data directory, and validation.

The temporary prefix contains npm and its launchers. The browser install replaces `web/node_modules/`. Expected outputs include Angular caches and bundles, the production environment file, Chrome/Karma temporary data, four projects' `bin/` and `obj/` directories and the provider executable and license under the fresh Terraform directory. npm, NuGet and Terraform may fetch the specified packages, provider or metadata and write caches and logs.

The coordinator edits only `docs/build-progress.md` at approval and close. The expected source diff is empty. Preserve r1 and r2. Record actual changed paths, command exits, install totals, build warnings, bundle size, hooks, test counts, artifacts, six lock comparisons, closing manifest, UTC and first remaining action. Stop at the first changed input, extra repository path, unexpected result or interruption and capture the closing inventory. Mark M1 passed only after all three gates and closing comparisons pass. On success, the next proposal is SERVICE-BOOT r1.

### Approved M1d.2 r2

The developer approved `APPROVE M1d.2 r2` in chat. At `2026-12-08T12:52:24.8703072Z` the coordinator verified branch `main` at `8ced89c59e8d8e5aa6d243322c74dd2fd916ead3`. The tree contains 80 tracked files, including 28 in `web/`, 16 in `service/` and four in `foundation/`. The sole unstaged edit is this progress log. Staged, untracked and tracked-but-ignored counts are zero.

| Opening input | SHA-256 |
|---|---|
| Progress log before recording approval | `93431F91EF34522C18AD6D7AD0EA2105B69A0110D84CE5EB3E449CFAE2F4FD57` |
| Scaffold guide | `DC6ACA37AAB429CA027576F984DA1C411F99D725B21E47305D3FC5ADD7DF1BFF` |
| 82-file manifest defined in M1d.2 r1 | `F3E4E5EC41E9B6343A25FBEE2BB0604E85C7A52ADD449234787A1707DD559C42` |

The six lock hashes match their individual M1d.1 r1 closing values. At handoff and close the reviewer will repeat the M1d.2 r1 Git inventory and whitespace check, recompute the manifest and lock hashes, and compare the log against its new handoff hash. Inspect the deliverables, five test bodies and generated and private exclusions against the recorded slice reviews and section 5.

1. From the repository root, report UTC, working directory, the Git Bash executable path and its `Test-Path -PathType Leaf` result. Pass LF-normalized script text through standard input to `C:\Program Files\Git\bin\bash.exe --noprofile --norc -s`. Print the startup marker and Bash version. Use `/usr/bin` and the portable Node directory `C:/Users/Admin/AppData/Local/Temp/m1a1-r2-b35b7618703a4cf59180eadf86551826/node-v24.16.0-win-x64` on PATH, the sibling npm cache with the M1a.4 settings, disabled Angular analytics and `CHROME_BIN=C:\Program Files\Google\Chrome\Application\chrome.exe`. Label each check before it runs and record the actual value, expected value and exit. Check `pwd -P`, `command -v node`, `node -p 'process.execPath'`, `node --version`, `command -v npm`, `npm --version`, `command -v npx`, `test -f` on the converted Chrome path, `cd web` and `pwd -P`. Compare paths by filesystem identity. Require the selected installation, Node `v24.16.0`, npm `11.19.1` and the repository's `web/` directory. Print `BEGIN npm ci` only after all preflights pass. PowerShell reports the Bash exit even if its startup marker is absent.
2. Run `npm ci`, both `npx tsc -p <config> --noEmit` checks for `tsconfig.app.json` and `tsconfig.spec.json`, then `BACKEND_URL=https://build.invalid/m1-stage npm run build`. Require the bundle hook, `test -s dist/web/browser/index.html` and `grep -rFq --include='*.js' 'https://build.invalid/m1-stage' dist/web/browser` to pass. Compare `sha256sum src/environments/environment.production.ts` before and after `env -u BACKEND_URL npm run build`. Require exit 1 during prebuild with `Error: BACKEND_URL is required`, zero bundler or postbuild invocations and equal hashes. Run `npm test -- --watch=false --browsers=ChromeHeadless`. Expect two Jasmine passes for the shell and the API client.
3. From the root, require `dotnet --version` to return `10.0.404`. Run `dotnet restore service/Restaurant.slnx --locked-mode`, `dotnet build service/Restaurant.slnx --no-restore --no-incremental` and `dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build`. Expect four projects built and three xUnit passes for the JSON 404, empty SQS batch and single awaited delivery.
4. Select the installed Terraform 1.14.7 directory. Run `terraform -chdir=foundation version -json` and check for `windows_amd64` and AWS 5.100.0. Use `tmp_dir=$(mktemp -d)` and `export TF_DATA_DIR="$(cygpath -am "$tmp_dir")"`. Print the path, then run `terraform -chdir=foundation fmt -check -recursive`, `terraform -chdir=foundation init -backend=false -input=false -lockfile=readonly`, `terraform -chdir=foundation validate` and `find "$tmp_dir" -type f`. Expect clean formatting, successful initialization and validation, and the provider executable and license in the fresh directory.

`npm ci` replaces `web/node_modules/`. Expected outputs include Angular caches and bundles, the generated production environment, the four .NET projects' `bin/` and `obj/` directories, and the temporary Terraform provider tree. The tools may write normal Windows caches, logs and temporary files. npm and NuGet may fetch locked packages or metadata. Terraform may fetch the signed provider, checksums and metadata from HashiCorp.

The expected source diff is empty. The coordinator edits only `docs/build-progress.md` at approval and close, checking `git diff -- docs/build-progress.md` and `git diff --check` after each edit. Preserve r1 and update Current handoff, Session attempts and Open work. Record actual paths, preflight values, exits, install totals, warnings, hooks, bundle size, test counts, artifacts, six lock comparisons, closing manifest and UTC under Check results. Stop on the first changed input, extra path, interruption or unexpected result. Take a read-only closing inventory and record the first pending check. Mark M1 passed only after all gates and the closing inventory pass. The next proposal on success is SERVICE-BOOT r1.

### Approved M1d.2 r1

The developer approved `APPROVE M1d.2 r1` in chat. At `2026-12-08T12:37:11.0448958Z` the coordinator verified branch `main` at `8ced89c59e8d8e5aa6d243322c74dd2fd916ead3`. Of 80 tracked files, 28 are in `web/`, 16 in `service/` and four in `foundation/`. The sole unstaged path is this progress log. Staged, untracked and tracked-but-ignored counts are zero.

| Opening input | SHA-256 |
|---|---|
| Progress log before recording approval | `C722698B20FD1F8505408BA8C0F2CDF66AE7D90ECC5EDDB6C1CE359B2F19B896` |
| Scaffold guide | `DC6ACA37AAB429CA027576F984DA1C411F99D725B21E47305D3FC5ADD7DF1BFF` |
| 82-file manifest | `F3E4E5EC41E9B6343A25FBEE2BB0604E85C7A52ADD449234787A1707DD559C42` |

The manifest covers the other 79 tracked files and the three generated IDE files `web/.vscode/{extensions,launch,tasks}.json`. Sort the repository-relative paths in ordinal order. Hash the UTF-8 rows, each consisting of the uppercase file SHA-256, two spaces, the path and an LF. Compare the six dependency locks separately with M1d.1 r1. The coordinator verified these inputs before the opening entry. The reviewer repeats the inventory at handoff and close using the coordinator's updated progress hash.

Run Git with `-c safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty --no-optional-locks`. Use `rev-parse HEAD`, `status --porcelain=v1 --branch --untracked-files=all`, `diff --name-status`, `diff --cached`, `ls-files --cached`, `ls-files --others --exclude-standard`, `ls-files --cached --ignored --exclude-standard`, `ls-files --others --ignored --exclude-standard --directory` and `diff --check`. Compare the inventory with the approved deliverables, the five test bodies and the six locks. Check generated and private exclusions by filename.

The reviewer runs section 5 once under native Git Bash. Use the Windows tool paths and browser checks recorded in M1a.4 r1, the SDK guard in M1b.4 r1, and the fresh Windows-form Terraform data directory in M1c.2 r1.

| Gate | Approved commands and expected evidence |
|---|---|
| Browser | With Node 24.16.0 and npm 11.19.1 in `web/`, run `npm ci`, then `npx tsc -p tsconfig.app.json --noEmit` and `npx tsc -p tsconfig.spec.json --noEmit`. Run `BACKEND_URL=https://build.invalid/m1-stage npm run build`, check the index is nonempty and grep emitted JavaScript for that URL. Run `env -u BACKEND_URL npm run build` and require exit 1 in prebuild with `Error: BACKEND_URL is required` and the same environment file hash. Run `npm test -- --watch=false --browsers=ChromeHeadless`. Record install totals, warnings, hook outcomes, initial bundle size and the two Jasmine cases. |
| Service | With SDK 10.0.404 from the root, run `dotnet restore service/Restaurant.slnx --locked-mode`, `dotnet build service/Restaurant.slnx --no-restore --no-incremental` and `dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build`. Record exits, warnings, the four project builds and the three xUnit cases for the JSON 404, empty SQS batch and single awaited delivery. |
| Foundation | Run `terraform -chdir=foundation version -json`. Use `tmp_dir=$(mktemp -d)` and `export TF_DATA_DIR="$(cygpath -am "$tmp_dir")"`. Run `terraform -chdir=foundation fmt -check -recursive`, `terraform -chdir=foundation init -backend=false -input=false -lockfile=readonly`, `terraform -chdir=foundation validate` and `find "$tmp_dir" -type f`. Expect Terraform 1.14.7 on Windows AMD64, AWS 5.100.0, clean formatting and successful validation. Record the temporary path and files. |

`npm ci` replaces `web/node_modules/`. Expected outputs include the Angular cache, distribution and generated production environment, the four projects' `bin/` and `obj/` directories, and the provider executable and license under the temporary Terraform data directory. npm, Chrome/Karma, NuGet and the SDK can write caches, logs and temporary files. npm and NuGet may fetch locked packages or metadata. Terraform may fetch the locked provider, checksums and metadata from HashiCorp.

The expected source diff is empty. The coordinator edits only `docs/build-progress.md` at approval and close, inspecting `git diff -- docs/build-progress.md` and `git diff --check` after each edit. The closing entry records actual paths, exits, warnings, test counts, bundle size, hooks, artifacts, six lock comparisons, closing manifest and UTC. Stop on the first changed input, extra path, interruption or unexpected result and record pending checks. Mark M1 passed only after all gates and the closing inventory pass. The subsequent action is a separate SERVICE-BOOT r1 proposal.

### Approved M1d.1 r1

The coordinator recorded `APPROVE M1d.1 r1` and verified the opening inventory at `2026-12-08T12:24:52.5718963Z`. M1c.2 r1 passed. `restaurant_reviewer` will compare the root `.gitignore` with section 4 and return findings in chat. HEAD is `8ced89c59e8d8e5aa6d243322c74dd2fd916ead3`. Git found zero staged, unstaged or untracked paths.

| Opening input | SHA-256 |
|---|---|
| `.gitignore` | `9446DC4DF4557B6078C11C742ABD6184999150D84713B8C87881099E00467E62` |
| `web/.gitignore` | `AE6D22F040C44292C421A5C0715E28B9330B8C26D9F2BF08C7935374C6147967` |
| `docs/build-plan/scaffold.md` | `DC6ACA37AAB429CA027576F984DA1C411F99D725B21E47305D3FC5ADD7DF1BFF` |
| `docs/build-progress.md` | `C6C1D26EDC303BBB12717F32C00BFE340A921035B3DBE02103E05ACA9E0B2DC4` |
| `web/package-lock.json` | `95E41D104FAF0DCD5986062EF3DE3E98593CF8CB5F2732B5A361804B4737CE6D` |
| `service/dnapp/lambdas/api-handler/packages.lock.json` | `5F3BA4C778E1ED8AEA935C37767F4984F7D670D5CC6CA6E461134D0DBD165C25` |
| `service/dnapp/lambdas/reports-handler/packages.lock.json` | `C4FF7ADAC5164733AF75072E87608367E4981BFB1CFD922263E07C3A9767977B` |
| `service/dnapp/lambdas/report-sender/packages.lock.json` | `F97C0F2BA8CD0C13143DA5438A3FF7C41AE03A5709F6A6BB242C561889FDEAF8` |
| `service/tests/Restaurant.Tests/packages.lock.json` | `15D269B7EA396ADCF0272ACD1323C244CC8818A87553B83E3E03A1356F50541A` |
| `foundation/.terraform.lock.hcl` | `6C4D28A195E36FD3194EC9A9B4C1B7366E42AEE81A05AA01E296F34B2CAC9792` |

Run from the repository root in PowerShell. Compare the inventory and hashes before the coordinator records approval, at reviewer handoff and at review close. At the latter two checkpoints, compare the progress file with the coordinator's handoff hash. Stop at the first discrepancy.

```powershell
$ErrorActionPreference = 'Stop'
$gitOptions = @('--no-optional-locks', '-c', 'safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty')
$locks = @(
  'web/package-lock.json'
  'service/dnapp/lambdas/api-handler/packages.lock.json'
  'service/dnapp/lambdas/reports-handler/packages.lock.json'
  'service/dnapp/lambdas/report-sender/packages.lock.json'
  'service/tests/Restaurant.Tests/packages.lock.json'
  'foundation/.terraform.lock.hcl'
)
$inputs = @('.gitignore','web/.gitignore','docs/build-plan/scaffold.md','docs/build-progress.md') + $locks
function Show-Inventory {
  git @gitOptions rev-parse HEAD
  if ($LASTEXITCODE) { throw 'HEAD check failed' }
  git @gitOptions status --porcelain=v1 --untracked-files=all
  if ($LASTEXITCODE) { throw 'Status check failed' }
  git @gitOptions diff --name-status
  if ($LASTEXITCODE) { throw 'Working tree inventory failed' }
  git @gitOptions diff --cached --name-status
  if ($LASTEXITCODE) { throw 'Index inventory failed' }
  git @gitOptions ls-files --others --exclude-standard
  if ($LASTEXITCODE) { throw 'Untracked inventory failed' }
  Get-FileHash -LiteralPath $inputs -Algorithm SHA256 |
    ForEach-Object { '{0}  {1}' -f $_.Hash,(Resolve-Path -Relative $_.Path) }
}
Show-Inventory
```

Expect each of the 27 section 4 patterns exactly once in the root file. Check eight generated or private path strings. Expect exit 0 and a root ignore rule for seven. The browser distribution may resolve to the root or web ignore file. Check each of the six locks separately and expect exit 1 with empty output. These probes require zero downloads, generated files or build outputs.

```powershell
$guide = Get-Content -Raw -Encoding UTF8 docs/build-plan/scaffold.md
$block = [regex]::Match($guide, "(?ms)^cat >> \.gitignore <<'IGNORE'\r?\n(.*?)^IGNORE\r?$")
$rules = @($block.Groups[1].Value -split '\r?\n' | Where-Object { $_ })
if ($rules.Count -ne 27) { throw 'Expected 27 section 4 rules' }

$rootRules = Get-Content -Encoding UTF8 .gitignore
foreach ($rule in $rules) {
  $count = @($rootRules | Where-Object { $_ -ceq $rule }).Count
  if ($count -ne 1) { throw "$rule occurs $count times in root .gitignore" }
}

$ignored = @(
  'web/src/environments/environment.production.ts'
  'web/dist/m1d-probe.js'
  'service/dnapp/lambdas/api-handler/obj/project.assets.json'
  'foundation/.terraform/providers/m1d-probe'
  'foundation/m1d-probe.tfstate'
  'service/.syndicate-config-m1d/probe'
  '.env.m1d-probe'
  '.aws/m1d-probe'
)
foreach ($path in $ignored) {
  $match = @(git @gitOptions check-ignore -v --no-index -- $path)
  $code = $LASTEXITCODE
  "$path | exit $code | $match"
  $source = if ($path -eq 'web/dist/m1d-probe.js') {
    '^(web/)?\.gitignore:\d+:'
  } else {
    '^\.gitignore:\d+:'
  }
  if ($code -ne 0 -or $match.Count -ne 1 -or $match[0] -cnotmatch $source) {
    throw "Unexpected ignore result for $path"
  }
}
foreach ($path in $locks) {
  $match = @(git @gitOptions check-ignore -v --no-index -- $path)
  $code = $LASTEXITCODE
  "$path | exit $code | $match"
  if ($code -ne 1 -or $match.Count -ne 0) { throw "Unexpected lock result for $path" }
}
Show-Inventory
```

**Expected incremental source diff is empty.** The coordinator edits `docs/build-progress.md` twice. Before the review, append the in-progress handoff, approval row and proposal, and replace the pending Open work row. After the report, update the handoff and attempt, append the actual paths, UTCs, rule counts, path decisions, lock exits, closing hashes and inventory under Check results, and update Open work. On pass, record M1d.2 r1 as the next proposal. On a discrepancy or interruption, record the stopped status, observed evidence and first pending check.

After each progress edit, inspect the diff and expect the whitespace check to exit 0.

```powershell
git @gitOptions diff -- docs/build-progress.md
git @gitOptions diff --check
```

### Approved M1c.2 r1

The coordinator recorded `APPROVE M1c.2 r1` and verified the opening inventory at 2026-12-08T12:02:53Z. M1c.1 r3 passed. `restaurant_reviewer` owns the independent comparison with the approved r2 and r3 changes and the section 5 foundation checks. The reviewer returns findings in chat. The coordinator owns both progress edits.

HEAD is `41a70dabbaea0146c928eb9a4d11bbdcd4647e07`. Git reports one unstaged edit to this log, the four untracked foundation files below and zero staged paths. The ignored Windows AMD64 provider tree contains `LICENSE.txt` and `terraform-provider-aws_v5.100.0_x5.exe`.

| Opening input | SHA-256 |
|---|---|
| `foundation/backend.tf` | `393BCEE6BD8990F5DE130098B376E4C80C0C04698AB418E8EF7A3DD08594D6A6` |
| `foundation/providers.tf` | `35C580E393F3A043F6E4817D2D1B13BB8E04D26CEBCB42685209CCF6F5129501` |
| `foundation/variables.tf` | `D531B3430C905DF6F09CF4E00CEF00BAA9D5A8B8B61446F80CC9EE0CDEE15387` |
| `foundation/.terraform.lock.hcl` | `6C4D28A195E36FD3194EC9A9B4C1B7366E42AEE81A05AA01E296F34B2CAC9792` |
| `docs/build-progress.md` | `AB6E62C5A37F385A922CA01CDE57C827F8F95BC5CC2B4BC2FF495ABB499D5F91` |
| `docs/build-plan/scaffold.md` | `DC6ACA37AAB429CA027576F984DA1C411F99D725B21E47305D3FC5ADD7DF1BFF` |
| `.gitignore` | `9446DC4DF4557B6078C11C742ABD6184999150D84713B8C87881099E00467E62` |
| `AGENTS.md` | `20E72C4DC2A60637FDD444002C018767B685B2969F8AC97999DCFCCA99AEDB5C` |
| `.codex/agents/restaurant-reviewer.toml` | `654ABFA5FB35D83510BAC8325F863DC3BCD5F801296FC2C5A435927D54AAED7D` |
| `.agents/skills/propose-diff/SKILL.md` | `EF2626705F495EE9350671E4BB485E01015B173DA67F9B807D550D3A50A65EE1` |
| `.agents/skills/scaffold-proof/SKILL.md` | `EBBE9ECB96DCF9724B8B3890B71D6BB1AAAF18BD490FDCAE4055B1E5F5856F8C` |

Use `C:\Program Files\Git\bin\bash.exe --noprofile --norc` from the repository root. Compare the inventory before the first log edit, at reviewer handoff and after validation. The coordinator supplies the updated progress hash at handoff.

```bash
set -euo pipefail
export PATH=/usr/bin:$PATH
g=(git --no-optional-locks -c safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty)
date -u '+%Y-%m-%dT%H:%M:%SZ'
"${g[@]}" rev-parse HEAD
"${g[@]}" status --porcelain=v1 -uall
"${g[@]}" diff --name-status
"${g[@]}" diff --cached
"${g[@]}" ls-files --others --exclude-standard
"${g[@]}" diff --check
sha256sum AGENTS.md .gitignore .codex/agents/restaurant-reviewer.toml \
  .agents/skills/{propose-diff,scaffold-proof}/SKILL.md \
  docs/{build-plan/scaffold,build-progress}.md \
  foundation/{backend,providers,variables}.tf foundation/.terraform.lock.hcl
find foundation -type f | sort
```

Read the untracked files directly and compare them with scaffold section 3 and the approved builder proposals.

```bash
cat foundation/{backend,providers,variables}.tf foundation/.terraform.lock.hcl
```

Verify S3 backend encryption and lockfile use, the required string inputs `aws_region` and `account_id`, Terraform `>= 1.10.0, < 2.0.0`, `hashicorp/aws` with `~> 5.0`, the region binding `var.aws_region` and zero cloud resources. Verify AWS `5.100.0`, constraint `~> 5.0`, one `h1`, 15 `zh` checksums and the r3 byte hash in the lock.

Run the foundation checks once. Check the version output before continuing to formatting.

```bash
set -euo pipefail
export PATH=/usr/bin:/c/Users/Admin/AppData/Local/Programs/Terraform/1.14.7:$PATH
export CHECKPOINT_DISABLE=1
terraform -chdir=foundation version -json
tmp_dir=$(mktemp -d)
export TF_DATA_DIR="$(cygpath -am "$tmp_dir")"
echo "$TF_DATA_DIR"
terraform -chdir=foundation fmt -check -recursive
terraform -chdir=foundation init -backend=false -input=false -lockfile=readonly
terraform -chdir=foundation validate
find "$tmp_dir" -type f | sort
```

Expect Terraform `1.14.7` on `windows_amd64`, formatting exit 0 with empty output, initialization exit 0 using the locked provider and validation exit 0 with `Success! The configuration is valid.` Initialization may contact HashiCorp's registry and release service for metadata, checksums and the Windows package. Expect the provider executable and license under the fresh temporary provider tree. Record the actual temp path and files, exits, warnings and diagnostics. Compare the closing hashes and existing ignored provider inventory. Stop on a changed input, extra path, failed command, unexpected result or interruption and record the first pending check.

**Expected incremental source diff is empty.** Edit `docs/build-progress.md` twice. After approval, update Current handoff and Open work to show the review in progress, append the approval to Session attempts and record this proposal. After the report, update the handoff and attempt with the observed status, actual changed paths and UTC, then append the evidence under Check results. On pass, record the M1d.1 r1 root ignore review proposal as Open work. On stop, record the discrepancy, first pending check and owner. Preserve earlier attempts.

```diff
@@ Current handoff / Open work
-Request M1c.2 r1 from restaurant_reviewer.
+M1c.2 r1 independent foundation review is in progress.
@@ Session attempts / Approved M1c.2 r1
+M1c.2 r1 | restaurant_reviewer | <UTC> | APPROVE M1c.2 r1 | in progress | <approved proposal and baseline>
@@ Closing progress edit
-M1c.2 r1 independent foundation review is in progress.
+M1c.2 r1 <passed or stopped> | <observations, actual paths, closing UTC and next action>
+Check results | <review UTCs, hashes, HCL findings, lock, command results, artifacts and source diff>
```

Inspect the progress diff and check whitespace after each coordinator edit.

```bash
"${g[@]}" diff -- docs/build-progress.md
"${g[@]}" diff --check
```


### Approved M1c.1 r3

The coordinator recorded `APPROVE M1c.1 r3` at 2026-12-08T10:20:12.0398038Z. The builder owns the one-line lock edit. The coordinator owns both progress edits.

M1c.1 r2 initialized the module with backend access disabled and passed validation. Its lock retained the initial exact constraint. At r3 opening, HEAD was `41a70dabbaea0146c928eb9a4d11bbdcd4647e07`. Git showed one unstaged edit to `docs/build-progress.md`, four untracked foundation files listed below, and zero staged paths. The two ignored provider files were the license and Windows AMD64 provider executable from r2.

| Opening input | SHA-256 |
|---|---|
| `AGENTS.md` | `20E72C4DC2A60637FDD444002C018767B685B2969F8AC97999DCFCCA99AEDB5C` |
| `.agents/skills/propose-diff/SKILL.md` | `EF2626705F495EE9350671E4BB485E01015B173DA67F9B807D550D3A50A65EE1` |
| `.codex/agents/restaurant-builder.toml` | `D494EE75DB04E6BBB36C87B875BFF7B928B4BDD7CD3357BDD018FE01E93F9E37` |
| `docs/build-plan/scaffold.md` | `DC6ACA37AAB429CA027576F984DA1C411F99D725B21E47305D3FC5ADD7DF1BFF` |
| `.gitignore` | `9446DC4DF4557B6078C11C742ABD6184999150D84713B8C87881099E00467E62` |
| `docs/build-progress.md` before approval | `29FCD6959285ADD4724E3EA56E621A79F223F2293558E790016BDC12C8F94045` |
| `foundation/backend.tf` | `393BCEE6BD8990F5DE130098B376E4C80C0C04698AB418E8EF7A3DD08594D6A6` |
| `foundation/providers.tf` | `35C580E393F3A043F6E4817D2D1B13BB8E04D26CEBCB42685209CCF6F5129501` |
| `foundation/variables.tf` | `D531B3430C905DF6F09CF4E00CEF00BAA9D5A8B8B61446F80CC9EE0CDEE15387` |
| `foundation/.terraform.lock.hcl` | `625BD2CDAD3E1BD2C337217630E4C2DDCD3FBA8C5AB918DBEB331444820EFA26` |

```diff
--- foundation/.terraform.lock.hcl
+++ foundation/.terraform.lock.hcl
@@ provider "registry.terraform.io/hashicorp/aws" {
   version     = "5.100.0"
-  constraints = "5.100.0"
+  constraints = "~> 5.0"
   hashes = [
```

Run the following inventory from the repository root in Windows PowerShell. The coordinator compares the opening values before editing the log. The builder repeats the comparison with the coordinator's updated progress hash at handoff and repeats the inventory after validation with the new lock hash.

```powershell
$ErrorActionPreference = 'Stop'
$repoGit = @('--no-optional-locks','-c','safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty')
$inputs = 'AGENTS.md','.agents/skills/propose-diff/SKILL.md','.codex/agents/restaurant-builder.toml',
          'docs/build-plan/scaffold.md','.gitignore','docs/build-progress.md','foundation/backend.tf',
          'foundation/providers.tf','foundation/variables.tf','foundation/.terraform.lock.hcl'
git @repoGit rev-parse HEAD
git @repoGit status --porcelain=v1 -uall
git @repoGit diff --cached --name-status
Get-FileHash -Algorithm SHA256 -LiteralPath $inputs | Format-List Path,Hash
Get-ChildItem -LiteralPath foundation -Force -Recurse -File | Select-Object -ExpandProperty FullName
```

Use the r2 installation. Verify the predicted SHA-256 before and after writing the lock. The expected one-line change preserves the selected version, one h1 checksum and 15 zh checksums.

```powershell
$tf = 'C:\Users\Admin\AppData\Local\Programs\Terraform\1.14.7\terraform.exe'
$env:CHECKPOINT_DISABLE = '1'
$versionJson = & $tf -chdir=foundation version -json
if ($LASTEXITCODE -ne 0) { throw "terraform version exited $LASTEXITCODE" }
$version = $versionJson | Out-String | ConvertFrom-Json
if ($version.terraform_version -ne '1.14.7' -or $version.platform -ne 'windows_amd64' -or
    $version.provider_selections.'registry.terraform.io/hashicorp/aws' -ne '5.100.0') {
    throw 'Unexpected Terraform version, platform or provider selection'
}

$lock = (Resolve-Path -LiteralPath 'foundation/.terraform.lock.hcl').Path
$before = '625BD2CDAD3E1BD2C337217630E4C2DDCD3FBA8C5AB918DBEB331444820EFA26'
$after  = '6C4D28A195E36FD3194EC9A9B4C1B7366E42AEE81A05AA01E296F34B2CAC9792'
if ((Get-FileHash -LiteralPath $lock).Hash -ne $before) { throw 'Opening lock mismatch' }
$ascii = [Text.Encoding]::ASCII
$oldText = $ascii.GetString([IO.File]::ReadAllBytes($lock))
$newText = $oldText.Replace('  constraints = "5.100.0"', '  constraints = "~> 5.0"')
$newBytes = $ascii.GetBytes($newText)
$digest = [Security.Cryptography.SHA256]::Create().ComputeHash($newBytes)
if ([BitConverter]::ToString($digest).Replace('-','') -ne $after) { throw 'Proposed bytes mismatch' }
[IO.File]::WriteAllBytes($lock, $newBytes)
if ((Get-FileHash -LiteralPath $lock).Hash -ne $after) { throw 'Written lock mismatch' }

& $tf -chdir=foundation fmt -check -diff
if ($LASTEXITCODE -ne 0) { throw "terraform fmt exited $LASTEXITCODE" }
& $tf -chdir=foundation validate -no-color
if ($LASTEXITCODE -ne 0) { throw "terraform validate exited $LASTEXITCODE" }
```

Expect zero downloads and new files, format exit 0 with empty output, and validation exit 0 with `Success! The configuration is valid.` Check the closing inventory, including the two existing ignored package files. The coordinator inspects the progress diff and runs the whitespace check after each progress edit.

```powershell
git @repoGit diff -- docs/build-progress.md
git @repoGit diff --check
```

On success, record the handoff UTC and progress hash, CLI version and platform, provider version, constraint and lock hash, format and validation results, diagnostics, actual changed paths, ignored outputs, staged count, Git checks and UTC. Close the r3 row and set the next step to a separate M1c.2 r1 proposal from `restaurant_reviewer`. On a changed input, extra path, failed command, unexpected result or interruption, stop and record the command or comparison, diagnostic, partial changes, UTC and first pending check. Preserve earlier attempts.

### Approved M1c.1 r2

The coordinator recorded `APPROVE M1c.1 r2` and verified the opening inventory at `2026-12-08T10:03:52.0315231Z`. M1b.4 r1 passed. M1c.1 r1 stopped at CLI lookup. The branch was `main` at `41a70dabbaea0146c928eb9a4d11bbdcd4647e07`. Git showed one unstaged edit to `docs/build-progress.md`, zero staged paths and zero untracked paths. Both `foundation/` and the proposed CLI version directory were absent.

The builder reported that native Git Bash 5.2.26 with `/usr/bin` prepended to PATH returned exit 1 for `type -a terraform`. PowerShell's `Get-Command terraform,terraform.exe -All` found no executable. Searches of the usual package-manager, tool, version-manager, IDE, Downloads and cache locations found no candidate. Windows denied enumeration of the protected `Temp\msdtadmin` directory.

| Opening input | SHA-256 |
|---|---|
| `AGENTS.md` | `20E72C4DC2A60637FDD444002C018767B685B2969F8AC97999DCFCCA99AEDB5C` |
| `.agents/skills/propose-diff/SKILL.md` | `EF2626705F495EE9350671E4BB485E01015B173DA67F9B807D550D3A50A65EE1` |
| `.codex/agents/restaurant-builder.toml` | `D494EE75DB04E6BBB36C87B875BFF7B928B4BDD7CD3357BDD018FE01E93F9E37` |
| `docs/build-plan/scaffold.md` | `DC6ACA37AAB429CA027576F984DA1C411F99D725B21E47305D3FC5ADD7DF1BFF` |
| `.gitignore` | `9446DC4DF4557B6078C11C742ABD6184999150D84713B8C87881099E00467E62` |
| `docs/build-progress.md` before approval | `995E80866BBDB36B3A1DCC23BDF124F4C67278AE4A928C1260A675A059D40C9D` |

| Change | Path | Intended content |
|---|---|---|
| Add | `foundation/backend.tf` | Partial S3 backend with encryption and lockfile support. |
| Add | `foundation/variables.tf` | Required string inputs `aws_region` and `account_id`. |
| Add | `foundation/providers.tf` | Terraform `>= 1.10.0, < 2.0.0` and `hashicorp/aws` in `var.aws_region`. Initialize with `= 5.100.0`, then `~> 5.0`. |
| Generate | `foundation/.terraform.lock.hcl` | Provider selection `5.100.0`, final constraint and package checksums. |
| Edit | `docs/build-progress.md` | Coordinator records approval before handoff and results after the builder returns. |

The approved commands run from the repository root. The builder repeats the inventory with the progress hash from the coordinator's handoff.

```powershell
$repoGit = @('--no-optional-locks','-c','safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty')
$inputs = 'AGENTS.md','.agents/skills/propose-diff/SKILL.md','.codex/agents/restaurant-builder.toml','docs/build-plan/scaffold.md','.gitignore','docs/build-progress.md'
$cliDir = 'C:\Users\Admin\AppData\Local\Programs\Terraform\1.14.7'
git @repoGit rev-parse HEAD
git @repoGit status --porcelain=v1 --branch -uall
git @repoGit diff --cached --name-status
Get-FileHash -Algorithm SHA256 -LiteralPath $inputs
Test-Path -LiteralPath foundation
Test-Path -LiteralPath $cliDir
```

Install the per-user Windows AMD64 CLI at the versioned path. Verify the archive against the published SHA-256 before extraction. Retain the executable and packaged license. Remove the verified temporary ZIP after extraction.

```powershell
$ErrorActionPreference = 'Stop'
if (Test-Path -LiteralPath $cliDir) { throw 'CLI destination already exists' }
New-Item -ItemType Directory -Path $cliDir | Out-Null
$zip = Join-Path $cliDir 'terraform_1.14.7_windows_amd64.zip'
$uri = 'https://releases.hashicorp.com/terraform/1.14.7/terraform_1.14.7_windows_amd64.zip'
Invoke-WebRequest -UseBasicParsing -Uri $uri -OutFile $zip
$actual = (Get-FileHash -Algorithm SHA256 -LiteralPath $zip).Hash
if ($actual -ne 'e81958c47acde7bb64e0126c5c45c3919da1ecd51042d84e79030835cbbfdd0c') {
    throw "Terraform ZIP checksum mismatch: $actual"
}
Expand-Archive -LiteralPath $zip -DestinationPath $cliDir
Remove-Item -LiteralPath $zip
Get-ChildItem -LiteralPath $cliDir -File | Select-Object Name,Length
```

Select the installed CLI for this Git Bash process and check its version and platform. Lines 315 through 358 of the hash-checked guide contain the approved Bash body. It guards the destination, creates the three configuration files, runs `terraform init -backend=false -input=false` twice, then runs `terraform fmt` and `terraform validate`. Expect all four commands to exit zero. The module declares zero resources. Initialization may download AWS registry metadata and the provider, with the provider executable and packaged license under ignored `foundation/.terraform/providers/registry.terraform.io/hashicorp/aws/5.100.0/windows_amd64/`.

```powershell
$guide = Get-Content -Encoding UTF8 -LiteralPath docs/build-plan/scaffold.md
$preflight = @'
set -euo pipefail
export PATH=/usr/bin:/c/Users/Admin/AppData/Local/Programs/Terraform/1.14.7:$PATH
export CHECKPOINT_DISABLE=1
command -v terraform
version=$(terraform version | tr -d '\r')
printf '%s\n' "$version"
grep -Fxq 'Terraform v1.14.7' <<< "$version"
grep -Fxq 'on windows_amd64' <<< "$version"
'@
$scriptBody = $preflight.Replace("`r","") + "`n" + ($guide[314..357] -join "`n") + "`nexit 0 # end"
$scriptBody | & 'C:\Program Files\Git\bin\bash.exe' --noprofile --norc -s
if ($LASTEXITCODE -ne 0) { throw "Git Bash exited $LASTEXITCODE" }
```

```powershell
Get-Content -LiteralPath foundation/backend.tf,foundation/variables.tf,foundation/providers.tf,foundation/.terraform.lock.hcl
Get-FileHash -Algorithm SHA256 -LiteralPath foundation/.terraform.lock.hcl
Get-ChildItem -LiteralPath foundation -Recurse -Force -File | Select-Object -ExpandProperty FullName
git @repoGit check-ignore -v -- foundation/.terraform/providers/registry.terraform.io/hashicorp/aws/
git @repoGit ls-files --others --exclude-standard
git @repoGit status --porcelain=v1 --branch -uall
git @repoGit diff --cached --name-status
git @repoGit diff -- docs/build-progress.md
git @repoGit diff --check
```

On success, record actual UTCs, CLI path/version/platform, verified archive hash, installed files, both initializations, provider version/constraint/checksums, lock SHA-256, formatting, validation, diagnostics, actual changed paths, ignored outputs and Git inventory. Expect four untracked foundation files, one unstaged progress edit and zero staged paths. Close the r2 row and hand off to a separate M1c.2 r1 proposal from `restaurant_reviewer`. On a changed input, interruption, extra path or unexpected result, stop and record the command, diagnostic, exit, UTC, actual partial installation and repository paths, and first pending check. Inspect the progress diff and run `git diff --check` after each progress edit.

### Approved M1c.1 r1

The coordinator recorded the developer's `APPROVE M1c.1 r1` at `2026-12-08T09:46:12.3136482Z`. The builder proposed this foundation step after M1b.4 r1 passed. Opening inventory confirmed HEAD `41a70dabbaea0146c928eb9a4d11bbdcd4647e07`, a clean working tree and index, and an absent `foundation/` directory. The builder observed branch `main` and Git Bash at `C:\Program Files\Git\bin\bash.exe`. PowerShell did not resolve Terraform during proposal preparation.

| Opening input | SHA-256 |
|---|---|
| `AGENTS.md` | `20E72C4DC2A60637FDD444002C018767B685B2969F8AC97999DCFCCA99AEDB5C` |
| `.agents/skills/propose-diff/SKILL.md` | `EF2626705F495EE9350671E4BB485E01015B173DA67F9B807D550D3A50A65EE1` |
| `.codex/agents/restaurant-builder.toml` | `D494EE75DB04E6BBB36C87B875BFF7B928B4BDD7CD3357BDD018FE01E93F9E37` |
| `docs/build-plan/scaffold.md` | `DC6ACA37AAB429CA027576F984DA1C411F99D725B21E47305D3FC5ADD7DF1BFF` |
| `.gitignore` | `9446DC4DF4557B6078C11C742ABD6184999150D84713B8C87881099E00467E62` |
| `docs/build-progress.md` | `9CA7947C24207548FA3D467AD00E50B581E5F4A0B880AAEF3E1512575FC055E2` |

Opening inventory in PowerShell at the repository root:

```powershell
$repoGit = @('--no-optional-locks','-c','safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty')
git @repoGit rev-parse HEAD
git @repoGit status --porcelain=v1 -uall
git @repoGit diff --cached --name-status
Get-FileHash -Algorithm SHA256 -LiteralPath AGENTS.md,.agents/skills/propose-diff/SKILL.md,.codex/agents/restaurant-builder.toml,docs/build-plan/scaffold.md,.gitignore,docs/build-progress.md
Test-Path -LiteralPath foundation
```

After verifying the coordinator's handoff and updated progress-file hash, the builder runs this block once at the repository root through `"C:\Program Files\Git\bin\bash.exe" --noprofile --norc -s`.

```bash
set -euo pipefail
export PATH=/usr/bin:$PATH
test ! -e foundation
command -v terraform
version_output=$(terraform version)
printf '%s\n' "$version_output"
[[ ${version_output%%$'\n'*} =~ ^Terraform\ v1\.([0-9]+)\.[0-9]+ ]]
(( 10#${BASH_REMATCH[1]} >= 10 ))

mkdir -p foundation
(
  cd foundation
  cat > backend.tf <<'HCL'
terraform {
  backend "s3" {
    encrypt      = true
    use_lockfile = true
  }
}
HCL
  cat > variables.tf <<'HCL'
variable "aws_region" {
  type = string
}
variable "account_id" {
  type = string
}
HCL
  write_providers() {
    cat > providers.tf <<HCL
terraform {
  required_version = ">= 1.10.0, < 2.0.0"
  required_providers {
    aws = {
      source  = "hashicorp/aws"
      version = "$1"
    }
  }
}
provider "aws" {
  region = var.aws_region
}
HCL
  }
  write_providers '= 5.100.0'
  terraform init -backend=false -input=false
  write_providers '~> 5.0'
  terraform init -backend=false -input=false
  terraform fmt
  terraform validate
)
```

The builder adds `foundation/backend.tf`, `foundation/variables.tf` and `foundation/providers.tf` with the HCL shown above. The module declares zero resources. Initialization retrieves the AWS provider from the registry and HashiCorp distribution endpoints or a configured mirror/cache. The second initialization should retain version `5.100.0` and record `~> 5.0` and the package checksums in `foundation/.terraform.lock.hcl`. The ignored directory `foundation/.terraform/providers/registry.terraform.io/hashicorp/aws/5.100.0/<platform>/` should contain the executable and packaged license. The expected Windows AMD64 executable is `terraform-provider-aws_v5.100.0_x5.exe`. Both initializations, formatting and validation should exit zero, with `Success! The configuration is valid.` from validation.

```powershell
Get-Content -LiteralPath foundation/backend.tf,foundation/providers.tf,foundation/variables.tf,foundation/.terraform.lock.hcl
Get-FileHash -Algorithm SHA256 -LiteralPath foundation/.terraform.lock.hcl
Get-ChildItem -LiteralPath foundation -Recurse -Force -File | Select-Object -ExpandProperty FullName
git @repoGit check-ignore -v -- foundation/.terraform/providers/registry.terraform.io/hashicorp/aws/
git @repoGit ls-files --others --exclude-standard -- foundation/
git @repoGit status --porcelain=v1 -uall
git @repoGit diff --cached --name-status
git @repoGit diff -- docs/build-progress.md
git @repoGit diff --check
```

Expect four untracked foundation files, one unstaged progress edit and zero staged paths. For this step the coordinator edits this progress file to record approval and results. On success, record the CLI version and platform, both initialization results, format and validation results, warnings, provider checksums, lock SHA-256, actual paths and Git inventory. Update the handoff and open work to request an M1c.2 r1 proposal from `restaurant_reviewer`. On a changed input, failed prerequisite, interrupted command, extra path or unexpected result, stop and record the last command, diagnostic, actual paths, pending checks and next action.

### Approved M1b.4 r1

The developer approved `APPROVE M1b.4 r1` in chat for the independent service review by `restaurant_reviewer`. M1b.2 r1 recorded the expected three compiler errors for missing handlers. M1b.3 r1 stopped during inventory. M1b.3 r2 implemented the handlers and recorded three passing tests.

At `2026-12-08T09:18:22.9617026Z`, the coordinator verified branch `main` at `bd8f08ba87bee045fe42262117340c0ee6ffe8e3`. The existing changes were the progress edit, deletion of `Class1.cs` in each Lambda project and `UnitTest1.cs` in the test project, plus six untracked files. These were `Function.cs` in each Lambda directory and `ApiHandlerTests.cs`, `ReportSenderTests.cs` and `ReportsHandlerTests.cs` under `service/tests/Restaurant.Tests/`. All six opening Git commands exited 0. There were zero staged paths. Git printed its usual LF-to-CRLF notice for the progress log.

| Opening input | SHA-256 |
|---|---|
| Progress before approval | `52FD420C5C510285F552CB96DC4DDF5DA2EFB2C38A2A86B3C2D8A7DA2AEC3D4D` |
| 23 review inputs | `1F16392BB1FF6AFA2CDF74C1A8B6D174956F61AB63C4C298E7E1C4CB98DBF71A` |
| API lock | `5F3BA4C778E1ED8AEA935C37767F4984F7D670D5CC6CA6E461134D0DBD165C25` |
| Reports worker lock | `C4FF7ADAC5164733AF75072E87608367E4981BFB1CFD922263E07C3A9767977B` |
| Report sender lock | `F97C0F2BA8CD0C13143DA5438A3FF7C41AE03A5709F6A6BB242C561889FDEAF8` |
| Test project lock | `15D269B7EA396ADCF0272ACD1323C244CC8818A87553B83E3E03A1356F50541A` |

#### Review procedure

1. Verify the opening, handoff and closing state. Use `git -c safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty --no-optional-locks` for `rev-parse HEAD`, `status --porcelain=v1 --branch --untracked-files=all`, `diff --name-status`, `diff --cached --name-status`, `ls-files --others --exclude-standard` and `diff --check`. Reuse the PowerShell service inventory and `ManifestHash` from Approved M1b.3 r2. Include all 16 service files outside `bin/` and `obj/` and the seven explicit inputs below. Before the opening edit check both digests. At reviewer handoff and close check progress against the coordinator's post-edit hash.

   ```powershell
   [string[]]$paths = @('AGENTS.md', '.codex/agents/restaurant-reviewer.toml',
       '.agents/skills/propose-diff/SKILL.md', '.agents/skills/scaffold-proof/SKILL.md',
       '.gitignore', 'docs/build-plan/scaffold.md', 'global.json') + $servicePaths
   [Array]::Sort($paths, [StringComparer]::Ordinal)
   $rows = @(foreach ($path in $paths) {
       (Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash + '  ' + $path
   })
   $rows
   ManifestHash $rows
   (Get-FileHash -LiteralPath 'docs/build-progress.md' -Algorithm SHA256).Hash
   ```

2. With the same Git prefix, run `diff f545dd05e27b7e93ae34c7cc5bedfacae049fb2b HEAD -- global.json service`, `diff -- service global.json` and `diff --cached -- service global.json`. Read `global.json` and every service input, including all six untracked files, with `Get-Content -Raw -Encoding UTF8 -LiteralPath`. Compare generator output, deletions, handler implementations and test bodies with the approved M1b.1–3 proposals and scaffold sections 2 and 5. Check the SDK pin, shared properties, four net10.0 projects, references, package pins, locks, public Lambda bindings, constructors, serializers and local collaborators. Check the API returns 404 with `{"error":"Not Found"}`, the SQS worker processes records and returns failed IDs and the empty fixture yields zero calls and failures, and the sender awaits one delivery for the fixed UTC date. Check for zero product routes and local execution without AWS credentials.

3. Run this block once from the repository root. Restore may consult package metadata or fetch missing locked packages. Expect zero downloads with a populated Windows NuGet cache. Request one-time Windows user/cache and public NuGet access for this invocation if required.

   ```powershell
   $ErrorActionPreference = 'Stop'
   $env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
   $env:DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE = 'true'
   $dotnet = 'C:\Program Files\dotnet\dotnet.exe'
   $sdk = & $dotnet --version
   if ($LASTEXITCODE -ne 0 -or $sdk -ne '10.0.404') { throw "SDK check failed: $sdk" }

   & $dotnet restore service/Restaurant.slnx --locked-mode
   if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
   & $dotnet build service/Restaurant.slnx --no-restore --no-incremental
   if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
   & $dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build
   exit $LASTEXITCODE
   ```

   Expect three command exits of 0, four projects built and three tests passed with zero failed or skipped. Capture warnings, timings and actual counts. Expected artifacts include restore assets, generated props/targets, assemblies, symbols, generated C#, references and testhost files in the four ignored project `obj/` and `bin/` trees, plus ordinary Windows SDK, NuGet and testhost cache or temporary files.

4. Report findings in chat. Inventory generated files with `Get-ChildItem -LiteralPath service -Recurse -Force -File | Where-Object { $_.FullName -match '[\\/](bin|obj)[\\/]' }`. Record the closing manifest, four locks, Git inventory, artifacts and discrepancies. Stop on the first changed input, extra path, unexpected result or interruption and mark unreached checks pending.

#### Approved progress changes

The expected incremental source diff is empty. The coordinator edits `docs/build-progress.md` before handoff and again after the reviewer returns. The opening edit records this approval, UTC session row, scope, commands and pending checks. Its handoff line is “M1b.4 r1 is in progress. `restaurant_reviewer` will inspect the service changes and run the locked restore, build and test gates.”

The closing edit records actual paths, times, findings, exits, warnings, test counts, output inventory and hash comparisons. On success, record that the independent service review verified the service inventory, locked restore, nonincremental build and three handler cases. Set the next action to a separate M1c.1 r1 proposal from `restaurant_builder` for the foundation module. On a stop, retain M1b.3 r2 as the last pass and record the blocker and pending checks. Preserve earlier attempts. Inspect `git diff -- docs/build-progress.md` and run `git diff --check` after each progress edit.

### Approved M1b.3 r2

The developer approved `APPROVE M1b.3 r2` in chat. At `2026-12-07T19:22:21.4076376Z`, the coordinator verified branch `main` at `bd8f08ba87bee045fe42262117340c0ee6ffe8e3`. Git showed the progress edit, the deleted `service/tests/Restaurant.Tests/UnitTest1.cs` and the three untracked handler tests, with zero staged paths. All six opening Git commands exited 0. Git printed an LF-to-CRLF notice for the progress file.

| Opening or comparison input | SHA-256 |
|---|---|
| Progress before approval | `15457E7529F5631B154DDD46E937C188DFE81F9E39F72D6B39B0BCDC1B299FB2` |
| 23 opening inputs, including 16 service files | `EED76E159DE6310F2A1C7B6CF09DA4068C4AD8C70662274A808025295BDE18DA` |
| 22 inputs for handoff, with progress checked separately | `74F4AE5C88E0959C0D6C4D32017DE9807ED01AD33AB13C76A2AA5140720E4C52` |
| 19 retained inputs for close, including three tests and four locks | `4007705D41F834A514E2036709F3CA1D33C34C503F209A60D761E8DF190DBD91` |

The builder proposed the exact three [source additions recorded for r1](#proposed-source-additions). Under each of `service/dnapp/lambdas/api-handler/`, `service/dnapp/lambdas/reports-handler/` and `service/dnapp/lambdas/report-sender/`, use `apply_patch` to delete `Class1.cs` and add `Function.cs`. The API returns JSON with status 404 for an unknown route. The reports worker returns the failed message IDs. The sender awaits delivery for the clock's UTC date. Each library registers the JSON serializer and each handler exposes public default and dependency-injection constructors.

Run the following PowerShell inventory at opening, handoff and close. Verify the 23-input hash at opening. Verify the 22-input hash and the coordinator's updated progress hash at handoff. Verify the 19-input hash and inspect the six changed paths at close.

```powershell
$ErrorActionPreference = 'Stop'
$base = (Get-Location).ProviderPath.TrimEnd('\') + '\'
$servicePaths = @(Get-ChildItem -LiteralPath 'service' -Recurse -File -Force |
    Where-Object { $_.FullName -notmatch '[\\/](bin|obj)[\\/]' } |
    ForEach-Object {
        if (-not $_.FullName.StartsWith($base, [StringComparison]::OrdinalIgnoreCase)) {
            throw $_.FullName
        }
        $_.FullName.Substring($base.Length).Replace('\', '/')
    })
if ($servicePaths.Count -ne 16) { throw "Expected 16 service files, found $($servicePaths.Count)" }
[string[]]$paths = @('AGENTS.md', '.codex/agents/restaurant-builder.toml',
    '.agents/skills/propose-diff/SKILL.md', '.gitignore', 'docs/build-plan/scaffold.md',
    'docs/build-progress.md', 'global.json') + $servicePaths
[Array]::Sort($paths, [StringComparer]::Ordinal)
$rows = @(foreach ($path in $paths) {
    (Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash + '  ' + $path
})
function ManifestHash([string[]]$lines) {
    $sha = [Security.Cryptography.SHA256]::Create()
    try {
        $bytes = [Text.Encoding]::UTF8.GetBytes(($lines -join "`n") + "`n")
        return [BitConverter]::ToString($sha.ComputeHash($bytes)).Replace('-', '')
    } finally { $sha.Dispose() }
}
$rows
ManifestHash $rows
ManifestHash @($rows | Where-Object { -not $_.EndsWith('  docs/build-progress.md') })
ManifestHash @($rows | Where-Object {
    -not $_.EndsWith('  docs/build-progress.md') -and $_ -notmatch '/Class1\.cs$|/Function\.cs$'
})
```

The builder will run the [SDK check and test block from r1](#proposed-commands-and-effects) once, using SDK `10.0.404` and `dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-restore`. Expect exit 0 with three tests passed, zero failed and zero skipped. The test uses the existing package cache with zero expected downloads. It can update the four projects' ignored `bin/` and `obj/` outputs and temporary SDK and testhost files.

Use the same Git inventory commands as r1 and check each exit code. At close, inspect the template deletions with `git diff`, read the new handlers and enumerate ignored build outputs with `Get-ChildItem`. Expect five unstaged tracked paths, six untracked files and zero staged paths. After each of the two coordinator progress edits, inspect `git diff -- docs/build-progress.md` and run `git diff --check`. The closing entry records actual paths, exit codes, test counts, warnings, artifacts, hash comparisons, UTC time and discrepancies. A pass leads to a separate M1b.4 r1 review proposal. A changed input, extra path, interruption or unexpected result stops r2.

### Approved M1b.3 r1

The developer approved `APPROVE M1b.3 r1` in chat. The builder proposed six source changes under `service/dnapp/lambdas/`. In each of `api-handler/`, `reports-handler/` and `report-sender/`, use `apply_patch` to delete the generated `Class1.cs` and add `Function.cs` in the same directory.

The builder's proposal used branch `main` at `bd8f08ba87bee045fe42262117340c0ee6ffe8e3`. Its 23-file opening manifest had SHA-256 `AEA23D15BC823006601246993AB974409E03E34DDEBF18A947476507069BF7D1`. Its inputs were `AGENTS.md`, `.codex/agents/restaurant-builder.toml`, `.agents/skills/propose-diff/SKILL.md`, `.gitignore`, `docs/build-plan/scaffold.md`, `docs/build-progress.md`, `global.json`, and the 16 service source, project and lock files. The manifest uses ordinal-sorted repository-relative paths with forward slashes, each preceded by the uppercase SHA-256 and two spaces. UTF-8 lines end in LF, including the last line.

| Proposed input | SHA-256 |
|---|---|
| Scaffold guide | `DC6ACA37AAB429CA027576F984DA1C411F99D725B21E47305D3FC5ADD7DF1BFF` |
| Progress before approval | `D3BF37305E3725EDD397F8CCC1725D190E9540E015891F9446A802CA6A367351` |
| API template | `507D6AD5E8BB0CB19E026F2546C0687D0DD0B86A7724ACB4CFA4822E8F16D455` |
| Worker template | `6A91A56014361F1ABB0FC3E25B2EC172E45FF0FCB55F259EA62BD3B1C8347702` |
| Sender template | `9D2891DD52B1EAAAF27E6D673B5FD25350FB2E36CF45B629D47DD0DFDA0A1166` |

The three test and four lock hashes in the proposal match the hashes recorded under M1b.2 r1 results.

#### Proposed source additions

`api-handler/Function.cs`

```csharp
using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;
using Amazon.Lambda.Serialization.SystemTextJson;

[assembly: LambdaSerializer(typeof(DefaultLambdaJsonSerializer))]

namespace APIHandler;

public class Function(Func<APIGatewayProxyRequest, ILambdaContext, Task<APIGatewayProxyResponse>> dispatch)
{
    public Function() : this(DispatchEmpty)
    {
    }

    public Task<APIGatewayProxyResponse> FunctionHandler(APIGatewayProxyRequest request, ILambdaContext context)
    {
        return dispatch(request, context);
    }

    private static Task<APIGatewayProxyResponse> DispatchEmpty(APIGatewayProxyRequest request, ILambdaContext context)
    {
        return Task.FromResult(new APIGatewayProxyResponse
        {
            StatusCode = 404,
            Headers = new Dictionary<string, string> { ["Content-Type"] = "application/json" },
            Body = """{"error":"Not Found"}"""
        });
    }
}
```

`reports-handler/Function.cs`

```csharp
using Amazon.Lambda.Core;
using Amazon.Lambda.Serialization.SystemTextJson;
using Amazon.Lambda.SQSEvents;

[assembly: LambdaSerializer(typeof(DefaultLambdaJsonSerializer))]

namespace ReportsHandler;

public class Function(Func<SQSEvent.SQSMessage, Task> processRecord)
{
    public Function() : this(static _ => Task.CompletedTask)
    {
    }

    public async Task<SQSBatchResponse> FunctionHandler(SQSEvent batch, ILambdaContext context)
    {
        var failures = new List<SQSBatchResponse.BatchItemFailure>();
        foreach (var record in batch.Records)
        {
            try
            {
                await processRecord(record);
            }
            catch (Exception)
            {
                failures.Add(new SQSBatchResponse.BatchItemFailure { ItemIdentifier = record.MessageId });
            }
        }

        return new SQSBatchResponse(failures);
    }
}
```

`report-sender/Function.cs`

```csharp
using Amazon.Lambda.Core;
using Amazon.Lambda.Serialization.SystemTextJson;

[assembly: LambdaSerializer(typeof(DefaultLambdaJsonSerializer))]

namespace ReportSender;

public class Function(TimeProvider clock, Func<DateOnly, Task> deliver)
{
    public Function() : this(TimeProvider.System, static _ => Task.CompletedTask)
    {
    }

    public async Task FunctionHandler(ILambdaContext context)
    {
        var date = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
        await deliver(date);
    }
}
```

#### Proposed commands and effects

After confirming the baseline, the coordinator would record approval and relay it to the builder. The builder would verify the remaining inputs, apply the six source changes, and run this block once from the repository root with access to the existing SDK and NuGet cache.

```powershell
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$env:DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE = 'true'
$dotnet = 'C:\Program Files\dotnet\dotnet.exe'
$sdk = & $dotnet --version
if ($LASTEXITCODE -ne 0 -or $sdk -ne '10.0.404') {
    throw "Expected .NET SDK 10.0.404, got $sdk"
}
& $dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-restore
exit $LASTEXITCODE
```

Expected exit 0 with three tests passed, zero failed and zero skipped. Expected downloads were zero. Generated files could include assemblies, symbols, generated sources, references, testhost files and MSBuild caches under each project's ignored `bin/` and `obj/` trees, and temporary SDK and testhost files.

The inventory commands use `git -c safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty --no-optional-locks` with `rev-parse HEAD`, `status --porcelain=v1 --branch --untracked-files=all`, `diff --name-status`, `diff --cached --name-status`, `ls-files --others --exclude-standard` and `diff --check`. The builder would inspect the three template deletions with `git diff`, read the three additions, compare the other source and configuration hashes using `Get-FileHash -Algorithm SHA256`, and inventory ignored outputs with `Get-ChildItem`. Expected closing status on success was five unstaged tracked paths, six untracked files and zero staged paths.

The coordinator's two proposed progress edits would record approval and the pending check before implementation, then actual paths, exit, test counts, warnings, artifacts, input hashes, UTC time and the next step. Each progress edit included `git diff -- docs/build-progress.md` and `git diff --check`. Passing would lead to the M1b.4 r1 independent review proposal. A changed input, extra path, interruption or unexpected result would stop r1 and preserve M1b.2 r1 as the last pass.

### Approved M1b.2 r1

The developer approved `APPROVE M1b.2 r1` in chat. At `2026-12-07T18:59:02.3909996Z` the coordinator verified branch `main` at `bd8f08ba87bee045fe42262117340c0ee6ffe8e3`, with zero staged, unstaged or untracked paths. All three proposed test destinations were absent. Each library contained its generated `Class1.cs`. The tester found restored assets for all four projects and the package cache at `C:\Users\Admin\.nuget\packages\`.

| Opening input | SHA-256 |
|---|---|
| 21-file manifest | `BEF5652DFF4CF7CFD5EE58FFD03C8D4375E8A2918931D82EBBE6C433695C346A` |
| `docs/build-progress.md` before approval | `435587823BF13FB14D011C8028656EB4190BA5411E187D02ACD0A1360C631F32` |
| `docs/build-plan/scaffold.md` | `DC6ACA37AAB429CA027576F984DA1C411F99D725B21E47305D3FC5ADD7DF1BFF` |
| `service/tests/Restaurant.Tests/UnitTest1.cs` | `0DDB814E5070556E09FB56A7424F3C15B0F362DF152C9486362BCE86606FA931` |
| `service/tests/Restaurant.Tests/Restaurant.Tests.csproj` | `01D14ED8592DD2460095525E5EC56E089215735AFA2B644F9066102D2D819723` |
| API lock | `5F3BA4C778E1ED8AEA935C37767F4984F7D670D5CC6CA6E461134D0DBD165C25` |
| Reports worker lock | `C4FF7ADAC5164733AF75072E87608367E4981BFB1CFD922263E07C3A9767977B` |
| Sender lock | `F97C0F2BA8CD0C13143DA5438A3FF7C41AE03A5709F6A6BB242C561889FDEAF8` |
| Test project lock | `15D269B7EA396ADCF0272ACD1323C244CC8818A87553B83E3E03A1356F50541A` |

The manifest includes `AGENTS.md`, `.codex/agents/restaurant-tests.toml`, `.agents/skills/propose-diff/SKILL.md`, `.gitignore`, both documents above, `global.json`, and the 14 service files outside build outputs. Sort the repository-relative paths with forward slashes in ordinal order. Each UTF-8 line contains the uppercase file SHA-256, two spaces, the path and LF, including the final LF.

#### Approved test-file changes

Add `service/tests/Restaurant.Tests/ApiHandlerTests.cs`. The parameterless constructor supplies the empty M1 route registry.

```csharp
using System.Text.Json;
using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;
using Moq;

namespace Restaurant.Tests;

public class ApiHandlerTests
{
    [Fact]
    public async Task UnknownRouteReturnsNotFound()
    {
        var request = new APIGatewayProxyRequest
        {
            HttpMethod = "GET",
            Path = "/missing-fixture"
        };
        var handler = new APIHandler.Function();

        var response = await handler.FunctionHandler(request, Mock.Of<ILambdaContext>());

        Assert.Equal(404, response.StatusCode);
        using var body = JsonDocument.Parse(response.Body);
        Assert.Equal("Not Found", body.RootElement.GetProperty("error").GetString());
    }
}
```

Add `service/tests/Restaurant.Tests/ReportsHandlerTests.cs`. The worker constructor accepts a `Func<SQSEvent.SQSMessage, Task>` processor.

```csharp
using Amazon.Lambda.Core;
using Amazon.Lambda.SQSEvents;
using Moq;

namespace Restaurant.Tests;

public class ReportsHandlerTests
{
    [Fact]
    public async Task EmptyBatchReturnsNoFailuresAndProcessesNoRecords()
    {
        var processed = new List<SQSEvent.SQSMessage>();
        var handler = new ReportsHandler.Function(record =>
        {
            processed.Add(record);
            return Task.CompletedTask;
        });
        var batch = new SQSEvent { Records = [] };

        var response = await handler.FunctionHandler(batch, Mock.Of<ILambdaContext>());

        Assert.Empty(response.BatchItemFailures);
        Assert.Empty(processed);
    }
}
```

Add `service/tests/Restaurant.Tests/ReportSenderTests.cs`. The sender constructor accepts `TimeProvider` and `Func<DateOnly, Task>`.

```csharp
using Amazon.Lambda.Core;
using Moq;

namespace Restaurant.Tests;

public class ReportSenderTests
{
    [Fact]
    public async Task AwaitsOneDeliveryForTheUtcDate()
    {
        var instant = new DateTimeOffset(2031, 2, 3, 0, 15, 0, TimeSpan.Zero);
        var clock = new Mock<TimeProvider>();
        clock.Setup(provider => provider.GetUtcNow()).Returns(instant);

        var dates = new List<DateOnly>();
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var timeout = TimeSpan.FromSeconds(10);
        var handler = new ReportSender.Function(clock.Object, date =>
        {
            dates.Add(date);
            started.TrySetResult();
            return release.Task;
        });

        var invocation = handler.FunctionHandler(Mock.Of<ILambdaContext>());
        try
        {
            await started.Task.WaitAsync(timeout);
            Assert.False(invocation.IsCompleted);
        }
        finally
        {
            release.TrySetResult();
        }

        await invocation.WaitAsync(timeout);
        Assert.Equal(new DateOnly(2031, 2, 3), Assert.Single(dates));
    }
}
```

Delete the template `service/tests/Restaurant.Tests/UnitTest1.cs` after adding the three named tests.

```diff
-namespace Restaurant.Tests;
-
-public class UnitTest1
-{
-    [Fact]
-    public void Test1()
-    {
-
-    }
-}
```

#### Approved commands and effects

The tester rechecks the handoff against the opening baseline, allowing the coordinator's progress edit, then applies the four test-file changes with `apply_patch`. Run the following PowerShell once from the repository root using the existing SDK and restored package cache. Request one-time Windows user/cache access for this invocation if required. The run needs zero downloads.

```powershell
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$env:DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE = 'true'
$sdk = & 'C:\Program Files\dotnet\dotnet.exe' --version
if ($LASTEXITCODE -ne 0 -or $sdk.Trim() -ne '10.0.404') {
    throw "Expected .NET SDK 10.0.404, got $sdk"
}
& 'C:\Program Files\dotnet\dotnet.exe' test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-restore
exit $LASTEXITCODE
```

Expect exit 1 during test-project compilation, with `CS0234` for missing `Function` in each of `APIHandler`, `ReportsHandler` and `ReportSender`. xUnit executes zero cases. Build outputs can include Debug `net10.0` assemblies, symbols, generated C#, references and MSBuild caches under each project's ignored `bin/` and `obj/` trees, plus ordinary SDK temporary files. Stop on an environment error, unrelated diagnostic, unexpected success, changed input, extra source path or interruption.

Use `git -c safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty --no-optional-locks` for `rev-parse HEAD`, `status --porcelain=v1 --branch --untracked-files=all`, `diff --name-status`, `diff --cached --name-status`, `ls-files --others --exclude-standard` and `diff --check`. Inspect the template deletion and the three added files directly, rehash the four locks with `Get-FileHash -Algorithm SHA256`, and inventory `bin/` and `obj/` with `Get-ChildItem`. Expect three added tests, one deleted template and the progress edit, with zero staged paths.

The coordinator records the opening approval and pending red check. At close, record the actual paths, exit, diagnostics, test count, artifacts, lock hashes and UTC time. Inspect `git diff -- docs/build-progress.md` and `git diff --check` after each progress edit. A matching red check completes M1b.2 and makes a separate M1b.3 r1 builder proposal the next action. On a stop, keep M1b.1 r1 as the last pass and record the discrepancy and pending checks.

### Approved M1b.1 r1

The developer approved `APPROVE M1b.1 r1` in chat. The coordinator verified the opening baseline at `2026-12-07T18:31:15.7540496Z`. The independent browser review M1a.4 r2 passed. Branch `main` was clean at `f545dd05e27b7e93ae34c7cc5bedfacae049fb2b` with zero staged, unstaged or untracked paths. Both `global.json` and `service/` were absent. The builder found Git Bash, the installed 10.0.404 SDK directory and the C# class library and xUnit templates during proposal preparation.

| Opening input | SHA-256 |
|---|---|
| `AGENTS.md` | `20E72C4DC2A60637FDD444002C018767B685B2969F8AC97999DCFCCA99AEDB5C` |
| `.codex/agents/restaurant-builder.toml` | `D494EE75DB04E6BBB36C87B875BFF7B928B4BDD7CD3357BDD018FE01E93F9E37` |
| `.agents/skills/propose-diff/SKILL.md` | `EF2626705F495EE9350671E4BB485E01015B173DA67F9B807D550D3A50A65EE1` |
| `docs/build-plan/scaffold.md` | `DC6ACA37AAB429CA027576F984DA1C411F99D725B21E47305D3FC5ADD7DF1BFF` |
| `docs/build-progress.md` before the opening entry | `D9379464DD6FAA29FE660F51328E76E7DC60AD01D81A37BFE3AA8884C7E02AB2` |
| `.gitignore` | `9446DC4DF4557B6078C11C742ABD6184999150D84713B8C87881099E00467E62` |

The coordinator checks `git rev-parse HEAD`, `git status --porcelain=v1 --branch --untracked-files=all`, the six SHA-256 values and both absent destinations before recording approval. Git commands use the prefix `git -c safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty --no-optional-locks`. At handoff the sole expected tracked edit is this progress entry.

| Change | Directory | Files and intended contents |
|---|---|---|
| Add by explicit write | Repository root | `global.json` pins SDK `10.0.404` with `rollForward` set to `disable`. |
| Add by explicit write | `service/` | `Directory.Build.props` sets `RestorePackagesWithLockFile` and `GenerateRuntimeConfigurationFiles` to `true`. |
| Add by generation and project registration | `service/` | `Restaurant.slnx` contains four projects. |
| Add by generation and restore | `service/dnapp/lambdas/api-handler/` | `APIHandler.csproj`, `Class1.cs`, `packages.lock.json` |
| Add by generation and restore | `service/dnapp/lambdas/reports-handler/` | `ReportsHandler.csproj`, `Class1.cs`, `packages.lock.json` |
| Add by generation and restore | `service/dnapp/lambdas/report-sender/` | `ReportSender.csproj`, `Class1.cs`, `packages.lock.json` |
| Add by generation and restore | `service/tests/Restaurant.Tests/` | `Restaurant.Tests.csproj` references the three libraries. `UnitTest1.cs` comes from the template. Restore writes `packages.lock.json`. |
| Edit | `docs/` | The coordinator records approval and closes the attempt in `build-progress.md`. |

The builder runs the following PowerShell once from the repository root. Lines 248–295 of the approved guide are the full section 2 generator commands, explicit writes and package arguments. The LF block is 1,963 bytes with SHA-256 `A219958CCC1C2B7520AF4F00FFEBC073FC4FC30DFBA94A789EB3AD661C9D0C2A`. The invocation trims a possible carriage return in the SDK version output. It requests normal Windows user/cache and public NuGet access if sandbox permission is required.

```powershell
$guide = 'docs/build-plan/scaffold.md'
if ((Get-FileHash -LiteralPath $guide).Hash -ne 'DC6ACA37AAB429CA027576F984DA1C411F99D725B21E47305D3FC5ADD7DF1BFF') {
    throw 'Scaffold guide changed'
}
$lines = Get-Content -Encoding UTF8 -LiteralPath $guide
$body = ($lines[247..294] -join "`n") + "`n"
$body = $body.Replace('$(dotnet --version)', '$(dotnet --version | tr -d ''\r'')')
$start = New-Object System.Diagnostics.ProcessStartInfo
$start.FileName = 'C:\Program Files\Git\bin\bash.exe'
$start.Arguments = '--noprofile --norc -s'
$start.WorkingDirectory = (Get-Location).Path
$start.UseShellExecute = $false
$start.RedirectStandardInput = $true
$start.EnvironmentVariables['DOTNET_CLI_TELEMETRY_OPTOUT'] = '1'
$start.EnvironmentVariables['DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE'] = 'true'
$process = [Diagnostics.Process]::Start($start)
$process.StandardInput.Write("export PATH=/usr/bin:`$PATH`nset -x`n" + $body)
$process.StandardInput.Close()
$process.WaitForExit()
if ($process.ExitCode -ne 0) { throw "M1b.1 generator exited $($process.ExitCode)" }
```

The guide commands create the solution with `--format slnx` and the four projects with `-f net10.0 --no-restore`. They add the projects to the solution, add the three test-project references and apply the following package versions with `dotnet add ... package ... --version ... --no-restore` before a single `dotnet restore Restaurant.slnx` from `service/`.

| Projects | Package pins |
|---|---|
| All three libraries | Amazon.Lambda.Core 2.2.0 and Amazon.Lambda.Serialization.SystemTextJson 2.2.0 |
| APIHandler | Amazon.Lambda.APIGatewayEvents 2.4.0 |
| ReportsHandler | Amazon.Lambda.SQSEvents 2.2.0 |
| Restaurant.Tests | xunit 2.5.3, xunit.runner.visualstudio 2.5.3, Microsoft.NET.Test.Sdk 17.8.0, Moq 4.20.72, AutoFixture.Xunit2 4.18.1 and coverlet.collector 6.0.0 |

NuGet can read or download direct and transitive packages, metadata and audit data from public sources and populate the user package and HTTP caches. The CLI may write per-user first-use or template caches. Each project is expected to contain an ignored `obj/` tree with restore assets, cache, specifications and generated imports.

```powershell
git status --porcelain=v1 --untracked-files=all
git diff --name-status
git diff --cached --name-status
git ls-files --others --exclude-standard
git diff --check
Get-Content -Raw -LiteralPath global.json,service/Directory.Build.props,service/Restaurant.slnx
Get-ChildItem -LiteralPath service -Recurse -Filter *.csproj | Get-Content -Raw
Get-ChildItem -LiteralPath service -Recurse -Filter packages.lock.json | Get-Content -Raw
Get-ChildItem -LiteralPath service -Recurse -Filter packages.lock.json | Get-FileHash -Algorithm SHA256
Get-ChildItem -LiteralPath service -Recurse -Force -File | Select-Object -ExpandProperty FullName
```

Check each project's `obj/project.assets.json` with `git check-ignore -v -- <project-dir>/obj/project.assets.json`. Compare the inventory with the 15 additions and single progress edit. Verify the SDK pin, shared properties, four net10.0 projects, solution membership, three test-project references, package pins and lock resolutions. Record four lock hashes, generator and restore exits, warnings, ignored outputs, staged count and whitespace result. Locked restore, build and the authored handler tests are later steps.

The approved opening progress hunks replace the next action with execution of M1b.1 r1, add its in-progress session row and proposal, and mark generator and restore pending in Open work. After success, set M1b.1 r1 as the last passing step, close the row with actual paths, results and UTC, append its Check results, and replace the Open work row with the M1b.2 r1 handler-test proposal from `restaurant_tests`. A changed input, extra repository path, interruption, command failure or unexpected result stops execution. On a stop keep M1a.4 r2 as the last passing step, close M1b.1 r1 as stopped, and record the failing command or discrepancy, partial paths, pending checks and next decision. Preserve earlier attempts. Inspect `git diff -- docs/build-progress.md` and `git diff --check` after both progress edits.

### Approved M1a.4 r2

The developer approved `APPROVE M1a.4 r2` in chat for one independent review by `restaurant_reviewer`. The reviewer accepts the IDE formatting in `web/angular.json`, `web/src/app/app.ts`, `web/src/app/app.config.ts` and `web/scripts/set-env.mjs`, including the one-line arrays, wrapping and trailing commas. Compare the implementation with scaffold sections 1 and 5 and the M1a.1–3 proposals. Preserve the opening bytes of all 31 browser files. The expected incremental source diff is empty.

The coordinator verified the opening baseline at `2026-12-07T14:38:48.9577100Z`. The pre-entry SHA-256 of `docs/build-progress.md` was `A8D63E740AFBAE5F2F5304D2E2D5A52C5E05AB29D24F81C3D3EBA56CF0CD508A`. All other entries in the [r1 opening inventory](#scope-and-opening-evidence) matched, including branch, HEAD, the seven unstaged and seven untracked paths, the empty index diff, the guide, the lock, both specs and the 31-file manifest.

Use the [r1 PowerShell inventory, Git Bash verification and closing commands](#approved-commands-and-effects) for this revision. Inspect the tracked diff, staged diff and each untracked browser file. Compare the generator inventory and pins, shell, empty routes, bootstrap and providers, both specs, API URL handling, environment replacements, budgets, Karma configuration and build hooks. Run the verification block once with one-time normal Windows access. It guards the working directory, portable Node `v24.16.0` and npm `11.19.1`. npm can use the existing cache and fetch missing locked dependencies, platform packages and audit metadata from the public registry.

| Commands in `web/` | Expected evidence |
|---|---|
| `npm ci` | Exit 0. Record install counts, audit results, deprecations and lifecycle warnings. Verify the closing lock hash. |
| `npx tsc -p tsconfig.app.json --noEmit` and `npx tsc -p tsconfig.spec.json --noEmit` | Each exits 0. |
| `BACKEND_URL=https://build.invalid/m1-stage npm run build` | Exit 0 and `Bundle check passed`. Check the nonempty browser index and the stage in emitted JavaScript. Record initial bundle size and build warnings. Expect zero build warnings. |
| `env -u BACKEND_URL npm run build` | Exit 1 in prebuild with `Error: BACKEND_URL is required`. Confirm Angular and postbuild never start and the generated environment retains its SHA-256. |
| `npm test -- --watch=false --browsers=ChromeHeadless` | Two Jasmine cases pass. Record the browser version and counts. Check the rendered heading and router outlet, and one GET to `https://api.invalid/develop/locations`, its returned fixture and outstanding requests. |

Compare opening and closing Git inventories, manifest, lock and both specs. Inspect the ignore rules and report artifacts under `web/node_modules/`, `web/.angular/cache/`, `web/dist/web/`, `web/dist/test-out/` and `web/src/environments/environment.production.ts`. npm can update its temporary cache and logs. Chrome and Karma can create temporary launcher data.

The coordinator owns both edits to `docs/build-progress.md`. The opening edit records this proposal, the exact approval and the in-progress attempt. On success, mark r2 passed in Current handoff and Session attempts, append UTC, findings, command exits, counts, warnings, artifacts, closing hashes and actual paths to Check results, and replace the M1a.4 Open work row with a request for a separate M1b.1 r1 proposal from `restaurant_builder`. On a changed input, extra path, interruption or unexpected result, stop at the first discrepancy, keep M1a.3 r1 as the last passing step and record the blocker, completed and pending checks, available inventory and actual paths. Preserve earlier attempts. Inspect `RepoGit diff -- docs/build-progress.md` and run `RepoGit diff --check` after each progress edit.

### Approved M1a.4 r1

The developer approved `APPROVE M1a.4 r1` in chat. The coordinator verified the opening baseline at `2026-12-07T14:25:02Z`. The approval covers one independent browser review by `restaurant_reviewer`.

#### Scope and opening evidence

M1a.3 r1 passed after M1a.2 r2 demonstrated the two expected missing imports. Compare the M1a.1 r2 generator inventory and lock, both M1a.2 specs, and the five edited and six added M1a.3 production files with their approved proposals and sections 1 and 5 of the scaffold guide. Review the rendered shell, empty routes, bootstrap and providers, zone and Karma configuration, dependency pins, environment replacements, URL validation and joining, build budgets, lifecycle hooks and recursive bundle scan. Read every untracked browser file.

| Opening state | Value |
|---|---|
| Branch and HEAD | `main`, `0cceab44714549b2fb1bd666c6cfbfe8ccde3a6d` |
| Seven unstaged edits | `docs/build-progress.md`, `web/angular.json`, `web/package.json`, `web/src/app/app.config.ts`, `web/src/app/app.html`, `web/src/app/app.spec.ts`, `web/src/app/app.ts` |
| Seven untracked files | `web/scripts/check-bundle.mjs`, `web/scripts/set-env.mjs`, `web/src/app/core/api-base-url.ts`, `web/src/app/core/api-client.spec.ts`, `web/src/app/core/api-client.ts`, `web/src/environments/environment.development.ts`, `web/src/environments/environment.ts` |
| Staged paths | 0 |
| Scaffold guide SHA-256 | `DC6ACA37AAB429CA027576F984DA1C411F99D725B21E47305D3FC5ADD7DF1BFF` |
| Progress file SHA-256 before opening | `BC97D9BC7E8F9EB4C3D8EE37E83291D2CC2470AB32BE3F871999743AA0560EBF` |
| Manifest SHA-256 (28 Git-visible browser files and three ignored `.vscode` generator files) | `A22B2C241730EE2BF867103225F2849AC75804153313A37F7015845AEA70A54E` |
| npm lock SHA-256 | `95E41D104FAF0DCD5986062EF3DE3E98593CF8CB5F2732B5A361804B4737CE6D` |
| Shell spec SHA-256 | `D15007C6AEAF6305DC38D949674B79B4B76E840B60084D8CB8E14CF200A04052` |
| API client spec SHA-256 | `D4E5571046E8D47300F5CE177E6820C0F4811C4C245C15892400A11C0422E326` |

Expected incremental source diff is empty. The two coordinator edits to `docs/build-progress.md` are the only proposed repository edits, with zero additions or deletions of repository files.

#### Approved commands and effects

Run from `C:\Users\Admin\IdeaProjects\green-and-tasty`. Compare the opening values with the recorded baseline before the coordinator's opening entry.

```powershell
$ErrorActionPreference = 'Stop'
$repo = 'C:/Users/Admin/IdeaProjects/green-and-tasty'
function RepoGit {
    & git -c "safe.directory=$repo" --no-optional-locks @args
    if ($LASTEXITCODE -ne 0) { throw "Git exited $LASTEXITCODE" }
}
function BrowserHash {
    [string[]]$paths = @(RepoGit ls-files --cached --others --exclude-standard -- web) +
        @('web/.vscode/extensions.json','web/.vscode/launch.json','web/.vscode/tasks.json')
    [Array]::Sort($paths, [StringComparer]::Ordinal)
    $rows = foreach ($p in $paths) {
        '{0}  {1}' -f (Get-FileHash -LiteralPath $p -Algorithm SHA256).Hash, $p
    }
    $bytes = [Text.Encoding]::UTF8.GetBytes(($rows -join "`n") + "`n")
    [BitConverter]::ToString([Security.Cryptography.SHA256]::Create().ComputeHash($bytes)).Replace('-','')
}
RepoGit rev-parse HEAD
RepoGit status --porcelain=v1 --branch --untracked-files=all
BrowserHash
Get-FileHash -Algorithm SHA256 -LiteralPath docs/build-plan/scaffold.md,docs/build-progress.md,web/package-lock.json,web/src/app/app.spec.ts,web/src/app/core/api-client.spec.ts | Format-List Path,Hash
```

After the opening entry, inspect the inventory and source before the install.

```powershell
RepoGit diff --check
RepoGit diff -- web
RepoGit diff --cached
RepoGit ls-files --cached --others --exclude-standard -- web
RepoGit ls-files --others --exclude-standard -- web | ForEach-Object {
    Get-Content -Raw -Encoding UTF8 -LiteralPath $_
}
Get-Content -Raw -Encoding UTF8 -LiteralPath web/.nvmrc,web/package.json,web/angular.json,web/tsconfig.app.json,web/tsconfig.spec.json,web/src/main.ts,web/src/app/app.routes.ts
```

Use one invocation with normal Windows access for the clean install, compilers, Angular bundler and Chrome. M1a.2 r1 recorded directory-access failures inside the sandbox. Prefer the existing npm cache. Public registry access can supply missing locked tarballs, platform packages and audit metadata. The reviewer confirmed the portable Node, npm, Git Bash and Chrome paths during proposal preparation.

```powershell
$run = 'C:\Users\Admin\AppData\Local\Temp\m1a1-r2-b35b7618703a4cf59180eadf86551826'
$env:M1A4_NODE = Join-Path $run 'node-v24.16.0-win-x64'
$env:npm_config_cache = Join-Path $run 'npm-cache'
$env:npm_config_prefer_offline = 'true'
$env:npm_config_offline = 'false'
$env:npm_config_update_notifier = 'false'
$env:CHROME_BIN = 'C:\Program Files\Google\Chrome\Application\chrome.exe'
$env:NG_CLI_ANALYTICS = 'false'
$env:M1A4_VERIFY = (@'
set -euo pipefail
export PATH=/usr/bin:$PATH
selected=$(cygpath -u "$M1A4_NODE")
export PATH="/usr/bin:$selected:$PATH"
test "$(command -v npm)" = "$selected/npm"
test "$(node --version)" = v24.16.0
test "$(npm --version)" = 11.19.1
cd web
test "$(pwd -P)" = '/c/Users/Admin/IdeaProjects/green-and-tasty/web'
npm ci
npx tsc -p tsconfig.app.json --noEmit
npx tsc -p tsconfig.spec.json --noEmit
BACKEND_URL=https://build.invalid/m1-stage npm run build
test -s dist/web/browser/index.html
grep -rFq --include='*.js' 'https://build.invalid/m1-stage' dist/web/browser
before=$(sha256sum src/environments/environment.production.ts)
status=0
missing=$(env -u BACKEND_URL npm run build 2>&1) || status=$?
printf '%s\n' "$missing"
printf 'Missing-URL build exit %s\n' "$status"
test "$status" -eq 1
grep -Fq 'Error: BACKEND_URL is required' <<< "$missing"
if grep -Eq '^> (ng build|node scripts/check-bundle\.mjs)' <<< "$missing"; then exit 1; fi
test "$before" = "$(sha256sum src/environments/environment.production.ts)"
npm test -- --watch=false --browsers=ChromeHeadless
'@).Replace("`r`n","`n")
[DateTime]::UtcNow.ToString('o')
& 'C:\Program Files\Git\bin\bash.exe' --noprofile --norc -c '/usr/bin/printenv M1A4_VERIFY | /usr/bin/bash --noprofile --norc'
$gateExit = $LASTEXITCODE
[DateTime]::UtcNow.ToString('o')
if ($gateExit -ne 0) { throw "M1a.4 browser verification exited $gateExit" }
```

| Check | Expected observation |
|---|---|
| Install and type checks | `npm ci` replaces the ignored `web/node_modules/` from the checked lock and exits 0. Record package counts, audit findings, deprecations and lifecycle warnings. Both TypeScript checks exit 0. |
| Configured build | Exit 0, `Bundle check passed`, a nonempty index, selected stage in emitted JavaScript and zero build warnings. Record actual initial bundle size and warnings. M1a.3 measured 245.23 kB. |
| Missing URL | Exit 1 in prebuild with `Error: BACKEND_URL is required`. The hook stops before Angular and postbuild start. The generated production environment retains its hash. |
| Browser cases | Two Jasmine cases pass with zero failures in ChromeHeadless. One renders `Green & Tasty Restaurants` and the router outlet. One observes a single GET to `https://api.invalid/develop/locations`, flushes the synthetic list, checks the subscriber value and verifies outstanding requests. |
| Generated outputs | `web/node_modules/` and its internal lock metadata, `web/.angular/cache/`, `web/src/environments/environment.production.ts`, `web/dist/web/` (browser index, JS, CSS, favicon, licenses and route metadata), and `web/dist/test-out/` with any temporary test bundles. npm may write logs and entries in its existing temp cache. Chrome and Karma may write temporary profiles and launcher data. Record observed outputs. |

Compare the closing inventory, manifest and hashes with the opening state.

```powershell
RepoGit rev-parse HEAD
RepoGit diff --check
RepoGit diff -- web
RepoGit diff --cached
RepoGit ls-files --others --exclude-standard
RepoGit status --porcelain=v1 --branch --untracked-files=all
BrowserHash
Get-FileHash -Algorithm SHA256 -LiteralPath web/package-lock.json,web/src/app/app.spec.ts,web/src/app/core/api-client.spec.ts | Format-List Path,Hash
RepoGit check-ignore -- web/node_modules/ web/.angular/cache/ web/dist/web/browser/index.html web/dist/test-out/ web/src/environments/environment.production.ts
Get-ChildItem -Force -LiteralPath web/dist,web/dist/web,web/dist/web/browser,web/dist/test-out,web/.angular/cache,web/src/environments
```

#### Approved progress edits

| When | Coordinator edit |
|---|---|
| On approval | Keep M1a.3 r1 as the last passing step. Mark M1a.4 r1 in progress in Current handoff and Session attempts, name the reviewer and clean-install/browser checks, and save the exact approval and proposal before execution. |
| On success | Mark M1a.4 r1 passed in Current handoff and Session attempts. Record actual paths, source diff and closing UTC. Append UTC interval, scope findings, command exit codes, install count and warnings, initial bundle size and warnings, both hook outcomes, Jasmine counts and browser version, generated paths, closing inventory, lock/spec hashes and browser manifest to Check results. Replace the M1a.4 Open work row with the separately approved M1b.1 r1 proposal from `restaurant_builder` as the next action. |
| On a changed input, extra path, interruption or unexpected result | Stop at the first discrepancy. Record the observed failure, completed and pending checks, available inventory and actual paths. Retain M1a.3 r1 as the last passing step and the M1a.4 blocker in Open work. A retry or fix requires its own proposal and approval. |

### Approved M1a.3 r1

The developer approved `APPROVE M1a.3 r1` in chat. The coordinator recorded the approval at 2026-12-07T13:44:32.2675370Z and relayed it to restaurant_builder for M1a.3 r1 only.

#### Opening baseline

M1a.2 r2 reproduced the two expected missing imports with zero other compiler errors. HEAD is `0cceab44714549b2fb1bd666c6cfbfe8ccde3a6d` on `main`. Git reports unstaged edits to `docs/build-progress.md` and `web/src/app/app.spec.ts`, the untracked `web/src/app/core/api-client.spec.ts` and zero staged paths. Both specs are retained byte-for-byte. The six proposed additions were absent. The builder identified the portable Node, local CLI, TypeScript and Chrome executables during proposal preparation.

| Input | SHA-256 before the opening edit |
|---|---|
| `docs/build-plan/scaffold.md` | `DC6ACA37AAB429CA027576F984DA1C411F99D725B21E47305D3FC5ADD7DF1BFF` |
| `docs/build-progress.md` | `DBB5137B9353CC1811AE83F67052F3F2B59BC8943399E07FBEED565F1A8C1D62` |
| `web/src/app/app.spec.ts` | `D15007C6AEAF6305DC38D949674B79B4B76E840B60084D8CB8E14CF200A04052` |
| `web/src/app/core/api-client.spec.ts` | `D4E5571046E8D47300F5CE177E6820C0F4811C4C245C15892400A11C0422E326` |
| `web/package-lock.json` | `95E41D104FAF0DCD5986062EF3DE3E98593CF8CB5F2732B5A361804B4737CE6D` |
| `web/src/app/app.html` | `046500F97BA60F3EE569A75912C8AB2C09BA2CC96B54EC1637F494A71394736C` |
| `web/src/app/app.ts` | `42926CE065CBD2FA13FD95B077F9248CF82D25AED0E0C10ED38E4A048BEC99E3` |
| `web/src/app/app.config.ts` | `4539ED4416794A0ABABB3C62F3C67C8EEF1324CEC3254FB9E48C61EE243D16FB` |
| `web/angular.json` | `6F6F5980AEB05D79714F725BA4658C117A7E931CD1F7F400094385F1F20DD220` |
| `web/package.json` | `8C7B1F39C830311B3ABB73BD966F02820CA47F90171076181F7EA29B47F96520` |

#### Production changes

Replace all 344 lines of `web/src/app/app.html` with the following template. The existing router outlet import, empty routes and standalone bootstrap supply their parts of the shell.

~~~html
<h1>Green &amp; Tasty Restaurants</h1>
<router-outlet />
~~~

~~~diff
--- a/web/src/app/app.ts
+++ b/web/src/app/app.ts
@@
-import { Component, signal } from '@angular/core';
+import { Component } from '@angular/core';
@@
-export class App {
-  protected readonly title = signal('web');
-}
+export class App {}

--- a/web/src/app/app.config.ts
+++ b/web/src/app/app.config.ts
@@
+import { provideHttpClient } from '@angular/common/http';
 import { ApplicationConfig, provideBrowserGlobalErrorListeners, provideZoneChangeDetection } from '@angular/core';
 import { provideRouter } from '@angular/router';

+import { environment } from '../environments/environment';
 import { routes } from './app.routes';
+import { API_BASE_URL } from './core/api-base-url';
@@
-    provideRouter(routes)
+    provideRouter(routes),
+    provideHttpClient(),
+    { provide: API_BASE_URL, useValue: environment.backendUrl }

--- /dev/null
+++ b/web/src/app/core/api-base-url.ts
@@
+import { InjectionToken } from '@angular/core';
+
+export const API_BASE_URL = new InjectionToken<string>('API_BASE_URL');

--- /dev/null
+++ b/web/src/app/core/api-client.ts
@@
+import { HttpClient } from '@angular/common/http';
+import { inject, Injectable } from '@angular/core';
+import type { Observable } from 'rxjs';
+import { API_BASE_URL } from './api-base-url';
+
+@Injectable({ providedIn: 'root' })
+export class ApiClient {
+  private readonly http = inject(HttpClient);
+  private readonly baseUrl = inject(API_BASE_URL).replace(/\/+$/, '');
+
+  get<T>(path: string): Observable<T> {
+    const resource = path.replace(/^\/+/, '');
+    return this.http.get<T>(`${this.baseUrl}/${resource}`);
+  }
+}

--- /dev/null
+++ b/web/src/environments/environment.ts
@@
+export const environment = { backendUrl: 'BACKEND_URL_PLACEHOLDER' };

--- /dev/null
+++ b/web/src/environments/environment.development.ts
@@
+export const environment = { backendUrl: 'https://api.invalid/develop' };

--- a/web/angular.json
+++ b/web/angular.json
@@
           "builder": "@angular/build:application",
           "options": {
+            "outputPath": "dist/web",
             "browser": "src/main.ts",
@@
             "production": {
+              "fileReplacements": [
+                {
+                  "replace": "src/environments/environment.ts",
+                  "with": "src/environments/environment.production.ts"
+                }
+              ],
               "budgets": [
@@
                   "type": "anyComponentStyle",
                   "maximumWarning": "4kB",
-                  "maximumError": "8kB"
+                  "maximumError": "10kB"
@@
             "development": {
+              "fileReplacements": [
+                {
+                  "replace": "src/environments/environment.ts",
+                  "with": "src/environments/environment.development.ts"
+                }
+              ],
               "optimization": false,

--- a/web/package.json
+++ b/web/package.json
@@
-    "build": "ng build",
+    "build": "ng build --configuration production",
     "watch": "ng build --watch --configuration development",
-    "test": "ng test"
+    "test": "ng test",
+    "prebuild": "node scripts/set-env.mjs",
+    "postbuild": "node scripts/check-bundle.mjs"

--- /dev/null
+++ b/web/scripts/set-env.mjs
@@
+import { writeFileSync } from 'node:fs';
+
+const value = process.env.BACKEND_URL?.trim();
+if (!value) {
+  throw new Error('BACKEND_URL is required');
+}
+
+const hasHttpAuthority = /^https?:\/\/[^/@?#\\\s]+(?:\/|$)/i.test(value);
+if (value === 'BACKEND_URL_PLACEHOLDER' || !hasHttpAuthority ||
+    /[?#\\\s]/.test(value) || !URL.canParse(value)) {
+  throw new Error('BACKEND_URL must be an absolute HTTP(S) URL without credentials, query or fragment');
+}
+
+const backendUrl = value.replace(/\/+$/, '');
+const source = `export const environment = { backendUrl: ${JSON.stringify(backendUrl)} };\n`;
+writeFileSync('src/environments/environment.production.ts', source, 'utf8');

--- /dev/null
+++ b/web/scripts/check-bundle.mjs
@@
+import { readdirSync, readFileSync, statSync } from 'node:fs';
+import { join } from 'node:path';
+
+const browser = 'dist/web/browser';
+const index = statSync(join(browser, 'index.html'));
+if (!index.isFile() || index.size === 0) {
+  throw new Error('Expected a nonempty dist/web/browser/index.html');
+}
+
+for (const entry of readdirSync(browser, { recursive: true, withFileTypes: true })) {
+  if (!entry.isFile() || !/\.(?:[cm]?js|html|css)$/i.test(entry.name)) continue;
+  const file = join(entry.parentPath, entry.name);
+  if (readFileSync(file, 'utf8').includes('BACKEND_URL_PLACEHOLDER')) {
+    throw new Error(`BACKEND_URL_PLACEHOLDER found in ${file}`);
+  }
+}
+
+console.log('Bundle check passed');
~~~

Apply the package-script edit from `web/` with the pinned npm.

~~~bash
npm pkg set 'scripts.prebuild=node scripts/set-env.mjs' \
  'scripts.build=ng build --configuration production' \
  'scripts.postbuild=node scripts/check-bundle.mjs'
~~~

#### Approved verification and expected effects

Run the following PowerShell blocks from `C:\Users\Admin\IdeaProjects\green-and-tasty`. The opening check precedes the coordinator's progress edit.

~~~powershell
$repo = 'C:/Users/Admin/IdeaProjects/green-and-tasty'
git -c "safe.directory=$repo" --no-optional-locks rev-parse HEAD
git -c "safe.directory=$repo" --no-optional-locks status --porcelain=v1 --branch --untracked-files=all
Get-FileHash -Algorithm SHA256 -LiteralPath docs/build-plan/scaffold.md,docs/build-progress.md,web/src/app/app.spec.ts,web/src/app/core/api-client.spec.ts,web/package-lock.json,web/src/app/app.html,web/src/app/app.ts,web/src/app/app.config.ts,web/angular.json,web/package.json | Format-List Path,Hash
Get-ChildItem -Force -LiteralPath web/scripts,web/src/environments,web/src/app/core
~~~

After the production edits, run the verification block once with one-time normal Windows access. M1a.2 r1 recorded an access error during bundling and r2 verified the working invocation. This run uses the installed dependencies offline. The separately approved M1a.4 review owns the clean-install run.

~~~powershell
$env:CHROME_BIN = 'C:\Program Files\Google\Chrome\Application\chrome.exe'
$env:NG_CLI_ANALYTICS = 'false'
$env:npm_config_offline = 'true'
$env:npm_config_update_notifier = 'false'
$env:M1A3_VERIFY = (@'
set -euo pipefail
export PATH=/usr/bin:/c/Users/Admin/AppData/Local/Temp/m1a1-r2-b35b7618703a4cf59180eadf86551826/node-v24.16.0-win-x64:$PATH
test "$(node --version)" = v24.16.0
test "$(npm --version)" = 11.19.1
cd web
./node_modules/.bin/tsc -p tsconfig.app.json --noEmit
./node_modules/.bin/tsc -p tsconfig.spec.json --noEmit
BACKEND_URL=https://build.invalid/m1-stage npm run build
test -s dist/web/browser/index.html
grep -rFq --include='*.js' 'https://build.invalid/m1-stage' dist/web/browser
before=$(sha256sum src/environments/environment.production.ts)
status=0
missing=$(env -u BACKEND_URL npm run build 2>&1) || status=$?
printf '%s\n' "$missing"
test "$status" -eq 1
grep -Fq 'Error: BACKEND_URL is required' <<< "$missing"
if grep -Eq '^> (ng build|node scripts/check-bundle\.mjs)' <<< "$missing"; then exit 1; fi
test "$before" = "$(sha256sum src/environments/environment.production.ts)"
npm test -- --watch=false --browsers=ChromeHeadless
'@).Replace("`r`n","`n")
& 'C:\Program Files\Git\bin\bash.exe' --noprofile --norc -c '/usr/bin/printenv M1A3_VERIFY | /usr/bin/bash --noprofile --norc'
if ($LASTEXITCODE -ne 0) { throw "M1a.3 verification exited $LASTEXITCODE" }
~~~

Expect both TypeScript checks and the stage build to exit 0. Expect `Bundle check passed`, a nonempty browser index, the stage in emitted JavaScript, and an exit of 1 in prebuild for a missing URL with the generated file's hash intact. Expect ChromeHeadless to run two specs with two passes and zero failures. Capture actual times, initial bundle size and warnings.

~~~powershell
$repo = 'C:/Users/Admin/IdeaProjects/green-and-tasty'
git -c "safe.directory=$repo" --no-optional-locks diff --check
git -c "safe.directory=$repo" --no-optional-locks diff
git -c "safe.directory=$repo" --no-optional-locks diff --cached
git -c "safe.directory=$repo" --no-optional-locks ls-files --others --exclude-standard
git -c "safe.directory=$repo" --no-optional-locks status --porcelain=v1 --branch --untracked-files=all
Get-Content -Raw -LiteralPath web/src/app/core/api-base-url.ts,web/src/app/core/api-client.ts,web/src/environments/environment.ts,web/src/environments/environment.development.ts,web/scripts/set-env.mjs,web/scripts/check-bundle.mjs
Get-FileHash -Algorithm SHA256 -LiteralPath web/src/app/app.spec.ts,web/src/app/core/api-client.spec.ts,web/package-lock.json | Format-List Path,Hash
git -c "safe.directory=$repo" check-ignore -- web/src/environments/environment.production.ts web/dist/web/browser/index.html web/.angular/cache/
Get-ChildItem -Force -LiteralPath web/dist,web/.angular/cache,web/src/environments
~~~

Expect seven unstaged tracked edits and seven untracked paths inclusive of the pre-existing specs, with zero staged paths. Anticipated outputs include the ignored `web/src/environments/environment.production.ts`, `web/dist/web/`, Angular cache and test output, and local npm logs and Chrome temporary data. Expected downloads are zero.

The coordinator closes this attempt with actual paths, checks, start/end UTC, warnings, hashes and inventory. On success, update Current handoff and Open work to the M1a.4 r1 independent review proposal. On a changed input, extra path, interruption or unexpected result, record the first blocker, completed checks and pending work. A retry or handoff requires a separate proposal and approval.

### Approved M1a.2 r2

The developer approved `APPROVE M1a.2 r2` in chat. The coordinator recorded the approval at 2026-12-04T17:25:31.9271784Z.

#### Opening baseline and file changes

HEAD `0cceab44714549b2fb1bd666c6cfbfe8ccde3a6d` on `main`. Git reported unstaged edits to `docs/build-progress.md` and `web/src/app/app.spec.ts`, one untracked file at `web/src/app/core/api-client.spec.ts` and zero staged paths. Both production modules were absent from `web/src/app/core/`. All other input hashes in the r1 opening table matched. Git Bash, the pinned portable Node and npm, the project's Angular CLI, esbuild binary and configured Chrome executable were present during proposal preparation.

| Input | SHA-256 before the opening edit |
|---|---|
| `docs/build-progress.md` | `61D5ECDFC02E2FEEC66C237F3AF25B40BA2A9A8BD775EB64A1AD929F56E18E82` |
| `web/src/app/app.spec.ts` | `D15007C6AEAF6305DC38D949674B79B4B76E840B60084D8CB8E14CF200A04052` |
| `web/src/app/core/api-client.spec.ts` | `D4E5571046E8D47300F5CE177E6820C0F4811C4C245C15892400A11C0422E326` |
| `web/package-lock.json` | `95E41D104FAF0DCD5986062EF3DE3E98593CF8CB5F2732B5A361804B4737CE6D` |

Edit `docs/build-progress.md` only. The coordinator opens this attempt before execution and closes it from observed evidence. Keep both r1 specs byte-for-byte as written.

#### Access change and exact retry

The r1 evidence is consistent with the Windows sandbox denying a parent-directory read during bundling. Request `sandbox_permissions: "require_escalated"` for this single test invocation to let the child bundler use the current Windows account's normal directory access. Use no persistent command rule. If tool permission is denied, record the denial and leave verification pending.

Run the following PowerShell command once with working directory `C:\Users\Admin\IdeaProjects\green-and-tasty`. Git Bash changes to `web` before invoking npm. The last line propagates the actual command exit code.

```powershell
$env:CHROME_BIN = 'C:\Program Files\Google\Chrome\Application\chrome.exe'
$env:NG_CLI_ANALYTICS = 'false'
$env:npm_config_update_notifier = 'false'
$env:npm_config_offline = 'true'
& 'C:\Program Files\Git\bin\bash.exe' --noprofile --norc -c 'set -ex; export PATH=/usr/bin:/c/Users/Admin/AppData/Local/Temp/m1a1-r2-b35b7618703a4cf59180eadf86551826/node-v24.16.0-win-x64:$PATH; test $(node --version) = v24.16.0; test $(npm --version) = 11.19.1; cd web; exec npm test -- --watch=false --browsers=ChromeHeadless'
exit $LASTEXITCODE
```

The command uses installed dependencies in offline mode. Expected incidental writes are the ignored `web/.angular/cache/` and possible `web/dist/test-out/` output, plus local npm logs. The existing cache contains `22.1.3/web/.tsbuildinfo`. Both `web/dist/` and `web/out-tsc/` were absent at opening.

#### Expected result, checks and closing hunks

Require exit 1 during Angular compilation, before Chrome launches or Jasmine executes either case. Require both diagnostics from `src/app/core/api-client.spec.ts`.

```text
4:29  TS2307: Cannot find module './api-base-url' or its corresponding type declarations.
5:26  TS2307: Cannot find module './api-client' or its corresponding type declarations.
```

Angular may also print `Could not resolve` for those same two imports. An access error, any other missing module or asset, another compiler error, a guard failure, browser execution, interruption, or a different exit status stops r2.

At close, use `git -c safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty --no-optional-locks` with `diff --check`, `diff`, `diff --cached`, `ls-files --others --exclude-standard` and `status --porcelain=v1 --branch --untracked-files=all`. Rehash both specs and the lock using `Get-FileHash -Algorithm SHA256`, inspect the declared output locations and read back the progress entry. Expect the same three Git paths and zero staged paths. Record any discrepancy and stop.

| Progress hunk | On the expected compiler failure and matching inventory | On denial, interruption or unexpected result |
|---|---|---|
| Current handoff | Mark M1a.2 r2 as the last passing step (expected red verified). Name the separately approved M1a.3 r1 proposal from restaurant_builder as the next action. | Keep M1a.1 r2 as the last passing step. Return the stop evidence to the coordinator and name the first blocker. |
| Session attempts | Close the r2 row as passed (expected red) with the actual changed paths and end UTC. | Close the r2 row as blocked or failed with actual paths, stop UTC and first blocker. |
| Check results | Append start and end UTC, actual exit, diagnostics, Chrome/Jasmine counts, paths, hashes, Git checks, generated outputs and notices. | Append permission outcome, command reached, exit if available, diagnostic, pending checks and the evidence available at stop. |
| Open work | Replace the M1a.2 blocker with M1a.3 implementation pending and the request for a builder proposal. | Update the M1a.2 blocker with the observed issue and request a separately scoped proposal. |

### Approved M1a.2 r1

The developer approved `APPROVE M1a.2 r1` in chat. The coordinator recorded the approval at 2026-12-04T16:34:06.0074667Z.

#### Opening baseline

HEAD `0cceab44714549b2fb1bd666c6cfbfe8ccde3a6d` on `main`. Git reported a clean index and working tree with zero untracked paths. All 14 SHA-256 values matched. The files `api-base-url.ts`, `api-client.ts` and `api-client.spec.ts` were absent from `web/src/app/core/`.

| Input | SHA-256 |
|---|---|
| `AGENTS.md` | `20E72C4DC2A60637FDD444002C018767B685B2969F8AC97999DCFCCA99AEDB5C` |
| `.codex/agents/restaurant-tests.toml` | `CB98EF9C79CA90B6AE81DCBA28C8089E2A383B055A15904FDA3937164C601B26` |
| `.agents/skills/propose-diff/SKILL.md` | `EF2626705F495EE9350671E4BB485E01015B173DA67F9B807D550D3A50A65EE1` |
| `docs/build-plan/scaffold.md` | `DC6ACA37AAB429CA027576F984DA1C411F99D725B21E47305D3FC5ADD7DF1BFF` |
| `docs/build-progress.md` | `8079141B4EED088471CD0ECC8646592A460E2DC360F3636C7FCDA625E39CA430` |
| `web/.nvmrc` | `2722B61F414F07F08BE7F1F1316012813818F26F1C40D6A24A748686CEC7D2FF` |
| `web/package.json` | `8C7B1F39C830311B3ABB73BD966F02820CA47F90171076181F7EA29B47F96520` |
| `web/package-lock.json` | `95E41D104FAF0DCD5986062EF3DE3E98593CF8CB5F2732B5A361804B4737CE6D` |
| `web/angular.json` | `6F6F5980AEB05D79714F725BA4658C117A7E931CD1F7F400094385F1F20DD220` |
| `web/tsconfig.json` | `A4810E927E51717B4811DE61A9C61C7A903ABBCB2862BAA6AADC781CBF6F9ED0` |
| `web/tsconfig.spec.json` | `8430A17857FAE2CF516B8DE16F2065ADF524945381B30894B4FEA6B4FFC7A909` |
| `web/src/app/app.spec.ts` | `0527ACC33DA17166D7B5C4D62189AC9B52DBEFE103289A5FDCACA6F56925593D` |
| `web/src/app/app.ts` | `42926CE065CBD2FA13FD95B077F9248CF82D25AED0E0C10ED38E4A048BEC99E3` |
| `web/src/app/app.html` | `046500F97BA60F3EE569A75912C8AB2C09BA2CC96B54EC1637F494A71394736C` |

#### Browser spec diff

```diff
--- a/web/src/app/app.spec.ts
+++ b/web/src/app/app.spec.ts
@@ -1,22 +1,19 @@
 import { TestBed } from '@angular/core/testing';
+import { provideRouter } from '@angular/router';
 import { App } from './app';

 describe('App', () => {
-  beforeEach(async () => {
+  it('renders the restaurant heading and router outlet', async () => {
     await TestBed.configureTestingModule({
       imports: [App],
+      providers: [provideRouter([])],
     }).compileComponents();
-  });

-  it('should create the app', () => {
     const fixture = TestBed.createComponent(App);
-    const app = fixture.componentInstance;
-    expect(app).toBeTruthy();
-  });
-
-  it('should render title', () => {
-    const fixture = TestBed.createComponent(App);
     fixture.detectChanges();
-    const compiled = fixture.nativeElement as HTMLElement;
-    expect(compiled.querySelector('h1')?.textContent).toContain('Hello, web');
+
+    const root = fixture.nativeElement as HTMLElement;
+    expect(root.querySelector('h1')?.textContent?.trim()).toBe('Green & Tasty Restaurants');
+    expect(root.querySelector('router-outlet')).not.toBeNull();
   });
 });
--- /dev/null
+++ b/web/src/app/core/api-client.spec.ts
@@ -0,0 +1,31 @@
+import { provideHttpClient } from '@angular/common/http';
+import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
+import { TestBed } from '@angular/core/testing';
+import { API_BASE_URL } from './api-base-url';
+import { ApiClient } from './api-client';
+
+describe('ApiClient', () => {
+  it('gets locations under the configured stage and delivers the response', () => {
+    TestBed.configureTestingModule({
+      providers: [
+        provideHttpClient(),
+        provideHttpClientTesting(),
+        { provide: API_BASE_URL, useValue: 'https://api.invalid/develop' },
+      ],
+    });
+    const client: ApiClient = TestBed.inject(ApiClient);
+    const httpMock = TestBed.inject(HttpTestingController);
+    const locations = ['Test location'];
+    let received: string[] = [];
+
+    client.get<string[]>('/locations').subscribe((body: string[]) => {
+      received = body;
+    });
+
+    const request = httpMock.expectOne('https://api.invalid/develop/locations');
+    expect(request.request.method).toBe('GET');
+    request.flush(locations);
+    expect(received).toEqual(locations);
+    httpMock.verify();
+  });
+});
```

#### Browser test command and expected effects

Run once from the repository root in PowerShell.

```powershell
$env:CHROME_BIN = 'C:\Program Files\Google\Chrome\Application\chrome.exe'
$env:NG_CLI_ANALYTICS = 'false'
$env:npm_config_update_notifier = 'false'
& 'C:\Program Files\Git\bin\bash.exe' --noprofile --norc -c 'set -ex; export PATH=/usr/bin:/c/Users/Admin/AppData/Local/Temp/m1a1-r2-b35b7618703a4cf59180eadf86551826/node-v24.16.0-win-x64:$PATH; test $(node --version) = v24.16.0; test $(npm --version) = 11.19.1; cd web; npm test -- --watch=false --browsers=ChromeHeadless'
$testExit = $LASTEXITCODE
"Browser test exit $testExit"
```

Expect `ng test` to exit 1 during compilation with `TS2307` for both `./api-base-url` and `./api-client` in `src/app/core/api-client.spec.ts`. Angular may report `Could not resolve` for those imports. Compilation should stop before Jasmine executes either case. The command uses installed dependencies and the synthetic HTTP backend. Downloads planned: zero. Angular may write under the ignored `web/.angular/cache/` and `web/dist/test-out/` directories. npm may write local logs.

Inspect `git diff --check`, `git diff`, `git diff --cached`, `git ls-files --others --exclude-standard`, the new spec contents, the lock SHA-256 and final porcelain status. Use Git with `-c safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty --no-optional-locks`. Expect edits to the shell spec and progress file, a new API client spec and zero staged paths. Read back the closing progress entry.

On the expected compiler failure and matching inventory, record the test time, exit code, diagnostics, Jasmine execution evidence, paths and outputs. Close r1 as completed (expected red) and name the M1a.3 r1 proposal from restaurant_builder as the next action. On a changed input, unexpected result or interruption, stop and record the observed blocker, actual paths, exit status and pending checks. Keep M1a.1 r2 as the last passing step and return the evidence to the coordinator.

### Approved M1a.1 r2

The developer approved `APPROVE M1a.1 r2` in chat. The coordinator recorded the approval at the opening of this attempt. BOOT.DISCOVER r2 passed. M1a.1 r1 stopped before creating `web/`. The inspected JetBrains runtime was v24.22.1 and nvm4w pointed to v24.19.0. The builder will select the official portable Windows x64 Node v24.16.0 and its bundled npm in this process.

#### Opening baseline

Run from `C:\Users\Admin\IdeaProjects\green-and-tasty`. Compare HEAD, status, the absence of `web/` and the six input hashes before the coordinator opens this entry. Expect `2d0df24af2779911cbdfc58a948cdf745712a4d8`, `## main...origin/main`, one unstaged edit to `docs/build-progress.md`, zero staged or untracked paths, and `False` for `web`.

| Input | SHA-256 |
|---|---|
| `AGENTS.md` | `20E72C4DC2A60637FDD444002C018767B685B2969F8AC97999DCFCCA99AEDB5C` |
| `.codex/agents/restaurant-builder.toml` | `D494EE75DB04E6BBB36C87B875BFF7B928B4BDD7CD3357BDD018FE01E93F9E37` |
| `.agents/skills/propose-diff/SKILL.md` | `EF2626705F495EE9350671E4BB485E01015B173DA67F9B807D550D3A50A65EE1` |
| `.gitignore` | `9446DC4DF4557B6078C11C742ABD6184999150D84713B8C87881099E00467E62` |
| `docs/build-plan/scaffold.md` | `DC6ACA37AAB429CA027576F984DA1C411F99D725B21E47305D3FC5ADD7DF1BFF` |
| `docs/build-progress.md` | `CF0DEBE4313C819E43096F465386F59A3F8C7923AD400E285B51DAD6F85C3BF0` |

```powershell
$ErrorActionPreference = 'Stop'
function RepoGit {
    & git -c safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty --no-optional-locks @args
    if ($LASTEXITCODE -ne 0) { throw "Git exited $LASTEXITCODE" }
}
RepoGit rev-parse --verify HEAD
RepoGit status --porcelain=v1 --branch --untracked-files=all
Test-Path -LiteralPath 'web'
Get-FileHash -Algorithm SHA256 -LiteralPath 'AGENTS.md','.codex/agents/restaurant-builder.toml','.agents/skills/propose-diff/SKILL.md','.gitignore','docs/build-plan/scaffold.md','docs/build-progress.md' | Format-List Path,Hash
[DateTime]::UtcNow.ToString('o')
```

#### Node selection and generator

The builder runs setup, generation and checks in one PowerShell invocation with `RepoGit` defined above. Download the Node ZIP and published checksum manifest from `nodejs.org`. npm may download the versioned CLI, registry metadata, dependency tarballs and platform-specific packages. The unique temporary directory retains the manifest, ZIP, extracted toolchain, two Bash files and npm cache/logs for diagnosis.

```powershell
$ErrorActionPreference = 'Stop'
$bash = 'C:\Program Files\Git\bin\bash.exe'
$run = Join-Path ([IO.Path]::GetTempPath()) ('m1a1-r2-' + [guid]::NewGuid().ToString('N'))
[void][IO.Directory]::CreateDirectory($run)
$base = 'https://nodejs.org/dist/v24.16.0'
$name = 'node-v24.16.0-win-x64.zip'
$zip = Join-Path $run $name
$manifest = Join-Path $run 'SHASUMS256.txt'
Invoke-WebRequest -UseBasicParsing -Uri "$base/SHASUMS256.txt" -OutFile $manifest
$sums = [IO.File]::ReadAllText($manifest, [Text.Encoding]::ASCII)
$match = [regex]::Matches([string]$sums, '(?m)^([a-fA-F0-9]{64})[ \t]+\*?node-v24\.16\.0-win-x64\.zip\r?$')
if ($match.Count -ne 1) { throw 'Expected one checksum for the Windows x64 ZIP' }
Invoke-WebRequest -UseBasicParsing -Uri "$base/$name" -OutFile $zip
$zipHash = (Get-FileHash -Algorithm SHA256 -LiteralPath $zip).Hash
if ($zipHash -ine $match[0].Groups[1].Value) { throw 'Node archive checksum mismatch' }
"Node ZIP SHA-256 $zipHash"
Expand-Archive -LiteralPath $zip -DestinationPath $run
$env:M1_NODE_DIR = Join-Path $run 'node-v24.16.0-win-x64'
$env:Path = "$env:M1_NODE_DIR;$env:Path"
$env:npm_config_cache = Join-Path $run 'npm-cache'
$env:NG_CLI_ANALYTICS = 'false'

$guide = 'docs/build-plan/scaffold.md'
if ((Get-FileHash $guide).Hash -ne 'DC6ACA37AAB429CA027576F984DA1C411F99D725B21E47305D3FC5ADD7DF1BFF') {
    throw 'Scaffold guide changed'
}
$lines = Get-Content -Encoding UTF8 -LiteralPath $guide
$body = ($lines[167..198] -join "`n") + "`n"
$utf8 = [Text.UTF8Encoding]::new($false)
$block = Join-Path $run 'scaffold.bash'
[IO.File]::WriteAllText($block, $body, $utf8)
if ((Get-Item $block).Length -ne 1365 -or
    (Get-FileHash $block).Hash -ne '5FD474191215D8DC9AE95E2BF9013E4D3F2392D00487BCC168696D83B7533CBB') {
    throw 'Scaffold Bash payload differs from the approved LF bytes'
}

$driver = Join-Path $run 'select-and-run.bash'
$driverText = @'
set -euo pipefail
export PATH=/usr/bin:$PATH
selected=$(cygpath -u "$M1_NODE_DIR")
export PATH="/usr/bin:$selected:$PATH"
test "$(command -v npm)" = "$selected/npm"
node -e 'const p=require("node:path"); if (process.execPath.toLowerCase() !== p.join(process.env.M1_NODE_DIR,"node.exe").toLowerCase()) process.exit(1)'
node -p 'process.execPath'
command -v npm
node --version
npm --version
test "$(node --version)" = v24.16.0
[[ "$(npm --version)" == 11.* ]]
set -x
source "$1"
'@
[IO.File]::WriteAllText($driver, $driverText.Replace("`r`n","`n") + "`n", $utf8)
& $bash --noprofile --norc ($driver.Replace('\','/')) ($block.Replace('\','/'))
if ($LASTEXITCODE -ne 0) { throw "M1a.1 generator exited $LASTEXITCODE" }
```

Git Bash sources the verified guide block, lines 168–199 inclusive, with LF endings and a terminal LF. The block contains this generator command.

```bash
npm exec --yes --package=@angular/cli@22.1.3 -- ng new web --directory=web \
  --standalone --routing --style=scss --strict --ssr=false --zoneless=false \
  --test-runner=karma --package-manager=npm --skip-install --skip-git \
  --defaults --interactive=false --ai-config=none
```

| Change | Expected paths and effects |
|---|---|
| Add workspace configuration | Under `web/`, generate `angular.json`, `package.json`, `tsconfig.json`, `tsconfig.app.json`, `tsconfig.spec.json`, `README.md`, `.editorconfig` and `.gitignore`. Inventory ignored `.vscode/` editor templates on disk, including expected files such as `extensions.json`, `launch.json` and `tasks.json`. |
| Add generated application | Under `web/`, generate `public/favicon.ico`, `src/{index.html,main.ts,styles.scss}` and `src/app/{app.ts,app.html,app.scss,app.config.ts,app.routes.ts,app.spec.ts}`. The spec is the CLI template. |
| Apply manual setup | Add `web/.nvmrc`, set `engines.node`, the actual `npm@11.x` declaration and the guide's dependency pins in `web/package.json`, and create empty `web/scripts/`, `web/src/environments/` and `web/src/app/core/`. |
| Add lockfile and install | `npm install --package-lock-only` creates `web/package-lock.json`. `npm ci` populates ignored `web/node_modules/`. |
| Edit progress | The coordinator records approval before setup and closes this entry with actual evidence. |

#### Post-generation checks

Reuse the hash-verified body of the original r1 post-generation check. It checks the Angular application and unit-test builders, Karma, zone.js, Jasmine types and spec include, setup directories, Node/npm declarations, package pins, every direct dependency against the lock and installed version, the lock SHA-256, ignore rules and Git state. Compare the physical inventory against the CLI CREATE lines plus `.nvmrc` and `package-lock.json`. Expect one tracked progress edit, scaffold files under `web/`, ignored install/editor outputs and zero staged paths.

```powershell
$record = [IO.File]::ReadAllText((Resolve-Path 'docs/build-progress.md')).Replace("`r`n","`n")
$r1 = $record.Substring($record.IndexOf("`n### Approved M1a.1 r1`n"))
$check = [regex]::Match($r1, '(?ms)^#### Checks after generation\n.*?^```powershell\n(.*?)^```$')
if (!$check.Success) { throw 'Missing r1 check block' }
$checkText = $check.Groups[1].Value
$sha = [Security.Cryptography.SHA256]::Create()
$digest = [BitConverter]::ToString($sha.ComputeHash($utf8.GetBytes($checkText))).Replace('-','')
if ($digest -ne '3CB6D45AE4D1F168451150B1DFE10F3F30CE46522C26816625A4B2244CFBDA8E') {
    throw 'Post-generation check body changed'
}
& ([scriptblock]::Create($checkText))

function ShowWebFiles($dir) {
    foreach ($entry in Get-ChildItem -LiteralPath $dir -Force) {
        if (!$entry.PSIsContainer) { (Resolve-Path -LiteralPath $entry.FullName -Relative) }
        elseif ($entry.FullName -ne (Join-Path $PWD 'web\node_modules')) { ShowWebFiles $entry.FullName }
    }
}
ShowWebFiles 'web'
foreach ($dir in 'web/scripts','web/src/environments','web/src/app/core') {
    if (@(Get-ChildItem -Force -LiteralPath $dir).Count) { throw "Expected empty directory $dir" }
}
RepoGit ls-files --others --ignored --exclude-standard --directory -- web/
```

#### Approved progress hunks and stop conditions

| Progress section | Opening edit | Closing edit |
|---|---|---|
| Current handoff | Replace the retry-proposal and approval lines with the active r2 execution and its result-recording action. | On success, mark M1a.1 r2 as the last pass and name the M1a.2 r1 proposal from restaurant_tests as the next step, subject to separate approval. On a stop keep BOOT.DISCOVER r2 as the last pass and name the blocker. |
| Session attempts | Add the r2 row with the exact approval and start UTC, status `in progress` and result `Pending.` Insert the approved proposal before the r1 proposal. | Update only the r2 row with the observed status, end UTC, actual changed paths and check-result reference. |
| Check results | Preserve earlier evidence. | Append r2 results with UTC, resolved versions and paths, observed hashes, generator/install exit status, warnings, checked targets, direct dependency count, actual Git and physical inventory, and empty directories as available. |
| Open work | Preserve the r1 blocker during execution. | On success replace the M1a.1 row with the M1a.2 spec proposal. On a stop name the observed M1a.1 blocker and the need for a fresh proposal. |

Stop at the first changed input, extra path, failed command, unexpected result or interruption. A baseline change before the opening edit returns to the coordinator. A stop after opening closes r2 as failed or interrupted and records the first affected command, diagnostic, exit code if available, partial inventory and pending checks. After either closing edit, read back this file and run `RepoGit status --porcelain=v1 --branch --untracked-files=all`.


### Approved M1a.1 r1

The developer approved `APPROVE M1a.1 r1`. The coordinator records the approval before generation and closes the attempt with the observed results. The builder executes the first Bash block in section 1 of `docs/build-plan/scaffold.md` from the repository root.

#### Opening baseline and check

Expected clean `main` at `2d0df24af2779911cbdfc58a948cdf745712a4d8`, status `## main...origin/main`, and `False` for `web/`. The builder compared all six SHA-256 values before the opening edit.

| Input | SHA-256 |
|---|---|
| `AGENTS.md` | `20E72C4DC2A60637FDD444002C018767B685B2969F8AC97999DCFCCA99AEDB5C` |
| `.codex/agents/restaurant-builder.toml` | `D494EE75DB04E6BBB36C87B875BFF7B928B4BDD7CD3357BDD018FE01E93F9E37` |
| `.agents/skills/propose-diff/SKILL.md` | `EF2626705F495EE9350671E4BB485E01015B173DA67F9B807D550D3A50A65EE1` |
| `.gitignore` | `9446DC4DF4557B6078C11C742ABD6184999150D84713B8C87881099E00467E62` |
| `docs/build-plan/scaffold.md` | `DC6ACA37AAB429CA027576F984DA1C411F99D725B21E47305D3FC5ADD7DF1BFF` |
| `docs/build-progress.md` | `199FD779E66936E7B77813E67441D0C8D3CCF4899A81D55B73E682C4A1E1162E` |

```powershell
function RepoGit {
    & git -c safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty --no-optional-locks @args
    if ($LASTEXITCODE -ne 0) { throw "Git exited $LASTEXITCODE" }
}
RepoGit rev-parse --verify HEAD
RepoGit status --porcelain=v1 --branch --untracked-files=all
Test-Path -LiteralPath 'web'
Get-FileHash -Algorithm SHA256 -LiteralPath 'AGENTS.md','.codex/agents/restaurant-builder.toml','.agents/skills/propose-diff/SKILL.md','.gitignore','docs/build-plan/scaffold.md','docs/build-progress.md' | Format-List Path,Hash
[DateTime]::UtcNow.ToString('o')
```

#### Generator and setup

Run this PowerShell invocation from `C:\Users\Admin\IdeaProjects\green-and-tasty`. It passes the approved guide block to Git Bash.

```powershell
& 'C:\Program Files\Git\bin\bash.exe' --noprofile --norc -c 'export PATH=/usr/bin:$PATH && set -o pipefail && sed -n 168,199p docs/build-plan/scaffold.md | tr -d \\015 | /usr/bin/bash --noprofile --norc -x -s'
if ($LASTEXITCODE -ne 0) { throw "M1a.1 generator block exited $LASTEXITCODE" }
```

```bash
set -euo pipefail
test ! -e web
test "$(node --version)" = v24.16.0
[[ "$(npm --version)" == 11.* ]]
npm exec --yes --package=@angular/cli@22.1.3 -- ng new web --directory=web \
  --standalone --routing --style=scss --strict --ssr=false --zoneless=false \
  --test-runner=karma --package-manager=npm --skip-install --skip-git \
  --defaults --interactive=false --ai-config=none
(
  cd web
  printf '%s\n' 24.16.0 > .nvmrc
  npm pkg set engines.node=24.16.0 "packageManager=npm@$(npm --version)"
  node --input-type=module <<'JS'
import { readFileSync, writeFileSync } from 'node:fs';
const pkg = JSON.parse(readFileSync('package.json', 'utf8'));
for (const name of Object.keys(pkg.dependencies)) {
  if (name.startsWith('@angular/')) pkg.dependencies[name] = '22.1.0';
}
Object.assign(pkg.dependencies, { rxjs: '7.8.2', 'zone.js': '0.15.1' });
Object.assign(pkg.devDependencies, {
  '@angular/cli': '22.1.3', '@angular/build': '22.1.3',
  '@angular/compiler-cli': '22.1.0', typescript: '6.0.3',
  karma: '6.4.4', 'karma-chrome-launcher': '3.2.0', 'karma-coverage': '2.2.1',
  'karma-jasmine': '5.1.0', 'karma-jasmine-html-reporter': '2.1.0',
  'jasmine-core': '5.6.0', '@types/jasmine': '5.1.8',
});
writeFileSync('package.json', JSON.stringify(pkg, null, 2) + '\n');
JS
  npm install --package-lock-only
  npm ci
  mkdir -p scripts src/environments src/app/core
)
```

| Change | Expected paths and effects |
|---|---|
| Add workspace configuration | Under `web/`, `angular.json`, `package.json`, `tsconfig.json`, `tsconfig.app.json`, `tsconfig.spec.json`, `README.md`, `.editorconfig`, `.gitignore`, and CLI editor files such as `.vscode/extensions.json`, `.vscode/launch.json`, and `.vscode/tasks.json`. |
| Add generated application | `web/src/index.html`, `web/src/main.ts`, `web/src/styles.scss`, `web/public/favicon.ico`, and `web/src/app/{app.ts,app.html,app.scss,app.config.ts,app.routes.ts,app.spec.ts}`. The spec is the CLI template. |
| Apply manual setup | Add `web/.nvmrc`, set the toolchain and dependency pins in the new `web/package.json`, and create the empty directories `web/scripts/`, `web/src/environments/`, and `web/src/app/core/`. |
| Add lockfile and install dependencies | Add `web/package-lock.json`. `npm ci` populates the ignored `web/node_modules/` tree. npm may download the CLI, registry metadata, dependency tarballs, and platform-specific packages, and write its cache and logs. |
| Edit the progress record | The coordinator records the approval, then the observed results in `docs/build-progress.md`. |

#### Checks after generation

Expect the Angular application and Karma unit-test targets, zone.js build polyfill, Jasmine spec configuration, toolchain declarations, dependency pins, installed versions matching the lock, and three setup directories. Compare the CLI's CREATE output with Git's untracked inventory and list every actual deliverable. Expect one tracked edit to this progress file, new deliverables under `web/`, an ignored install tree, and zero staged paths.

```powershell
$ErrorActionPreference = 'Stop'
$targets = (Get-Content -Raw -LiteralPath 'web/angular.json' | ConvertFrom-Json).projects.web.architect
if ($targets.build.builder -cne '@angular/build:application' -or
    $targets.test.builder -cne '@angular/build:unit-test' -or
    $targets.test.options.runner -cne 'karma' -or
    'zone.js' -cnotin @($targets.build.options.polyfills)) { throw 'Unexpected Angular targets or polyfills' }
foreach ($text in '"jasmine"','"src/**/*.spec.ts"') {
    if (!(Select-String -LiteralPath 'web/tsconfig.spec.json' -SimpleMatch -Pattern $text -Quiet)) {
        throw "Expected $text in tsconfig.spec.json"
    }
}
foreach ($dir in 'web/scripts','web/src/environments','web/src/app/core','web/node_modules') {
    if (!(Test-Path -LiteralPath $dir -PathType Container)) { throw "Missing $dir" }
}

@'
import { readFileSync } from 'node:fs';
import assert from 'node:assert/strict';

const read = (path) => readFileSync(`web/${path}`, 'utf8');
const pkg = JSON.parse(read('package.json'));
const lock = JSON.parse(read('package-lock.json'));
const root = lock.packages[''];

assert.equal(read('.nvmrc').trim(), '24.16.0');
assert.equal(pkg.engines.node, '24.16.0');
assert.match(pkg.packageManager, /^npm@11\./);

for (const [name, version] of Object.entries(pkg.dependencies)) {
  if (name.startsWith('@angular/')) assert.equal(version, '22.1.0', name);
}
assert.equal(pkg.dependencies.rxjs, '7.8.2');
assert.equal(pkg.dependencies['zone.js'], '0.15.1');

const devPins = {
  '@angular/cli': '22.1.3', '@angular/build': '22.1.3',
  '@angular/compiler-cli': '22.1.0', typescript: '6.0.3',
  karma: '6.4.4', 'karma-chrome-launcher': '3.2.0', 'karma-coverage': '2.2.1',
  'karma-jasmine': '5.1.0', 'karma-jasmine-html-reporter': '2.1.0',
  'jasmine-core': '5.6.0', '@types/jasmine': '5.1.8',
};
for (const [name, version] of Object.entries(devPins)) {
  assert.equal(pkg.devDependencies[name], version, name);
}

let count = 0;
for (const group of ['dependencies', 'devDependencies']) {
  assert.deepEqual(root[group], pkg[group], `Lock root ${group}`);
  for (const [name, spec] of Object.entries(pkg[group])) {
    const path = `node_modules/${name}`;
    const locked = lock.packages[path].version;
    const installed = JSON.parse(read(`${path}/package.json`)).version;
    assert.equal(installed, locked, `Installed ${name}`);
    if (/^\d+\.\d+\.\d+$/.test(spec)) assert.equal(locked, spec, `Locked ${name}`);
    count++;
  }
}
console.log(`${count} direct dependencies match the lock and installed packages`);
'@ | & 'C:\Program Files\Git\bin\bash.exe' --noprofile --norc -c 'export PATH=/usr/bin:$PATH && exec node --input-type=module -'
if ($LASTEXITCODE -ne 0) { throw "Dependency verification exited $LASTEXITCODE" }

Get-FileHash -LiteralPath 'web/package-lock.json' -Algorithm SHA256 | Format-List Path,Hash
RepoGit check-ignore -- web/node_modules/
RepoGit diff --check
RepoGit diff --name-only
RepoGit diff --cached --exit-code
RepoGit ls-files --others --exclude-standard
RepoGit status --porcelain=v1 --branch --untracked-files=all
[DateTime]::UtcNow.ToString('o')
```

On success, record the end UTC, generator and install results, warnings, configuration, direct dependency check, lock hash, complete changed and untracked paths, empty directories, ignored install tree and staged count. Hand off to the coordinator to request the M1a.2 r1 proposal. A changed input, unexpected path or result, failed command, or interruption stops the attempt. If the attempt stops after opening, record the first affected command, available output and exit status, files present, and pending checks. Keep BOOT.DISCOVER r2 as the last pass and record the blocker under M1a.1.

After the closing edit, read back the record and final inventory.

```powershell
Get-Content -Raw -Encoding UTF8 -LiteralPath 'docs/build-progress.md'
RepoGit status --porcelain=v1 --branch --untracked-files=all
```

### Approved BOOT.DISCOVER r2
Retry the discovery checks recorded under Approved BOOT.DISCOVER r1 using `codex.cmd --version`. Use that command name in the exit-code diagnostic as well.
Use `792D4140D8F5F07CBFB864F287D043A025394FA43E7954D90799BC77A5BFA0F9` for the opening progress-file SHA-256.
Run the baseline, environment, six file checks, live instruction and catalog comparisons, Git inventory, and closing readback in that order.
The only planned edit is docs/build-progress.md. Record the approval before discovery and the observed results afterward. Stop at the first discrepancy.

### Approved BOOT.DISCOVER r1
The coordinator will compare the six BOOT definitions with their approved contents and check the loaded repository instructions, three custom agents and two project skills in this session.
The only planned edit is docs/build-progress.md. The opening edit records approval and scope. The closing edit records observations, actual paths and the handoff.

| Check | Evidence required to pass |
|---|---|
| Client and environment | `codex --version` exits 0. Record its output, the repository root, Windows version, PowerShell executable and version, and UTC time. |
| Installed contents | All six regular files match the SHA-256 values derived from the approved BOOT r1 hunks, including LF endings and the final newline. |
| Loaded repository instructions | The active session identifies `AGENTS.md` for this repository root. Compare its supplied instruction text with the verified file, including the one-agent rule, revision-specific approval, independent review, progress recording, and separate approval for commit, push, or deployment. Record the visible instruction source. |
| Three custom agents | Inspect the active session’s agent-type selector for `restaurant_builder`, `restaurant_tests`, and `restaurant_reviewer`. Verify each exact name and its role description against its BOOT definition. This check requires no dispatch. |
| Two project skills | Inspect the active session’s skill catalog for `propose-diff` and `scaffold-proof`. Verify each name, description, and resolved repository-local `SKILL.md` path. Other catalog entries can coexist with these five project entries. |
| Handoff | Record observed names, counts, discrepancies, and actual changed paths. A pass makes the next action the builder’s M1a.1 r1 proposal. A missing or mismatched entry keeps dispatch pending. |

1. Recheck the proposal baseline, then open the progress entry with `apply_patch`.

```powershell
$ErrorActionPreference = 'Stop'
Set-Location -LiteralPath 'C:\Users\Admin\IdeaProjects\green-and-tasty'

function RepoGit {
    & git -c safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty --no-optional-locks @args
    if ($LASTEXITCODE -ne 0) { throw "Git exited $LASTEXITCODE" }
}

$definitions = [ordered]@{
    'AGENTS.md'                              = '20E72C4DC2A60637FDD444002C018767B685B2969F8AC97999DCFCCA99AEDB5C'
    '.codex/agents/restaurant-builder.toml'  = 'D494EE75DB04E6BBB36C87B875BFF7B928B4BDD7CD3357BDD018FE01E93F9E37'
    '.codex/agents/restaurant-tests.toml'    = 'CB98EF9C79CA90B6AE81DCBA28C8089E2A383B055A15904FDA3937164C601B26'
    '.codex/agents/restaurant-reviewer.toml' = '654ABFA5FB35D83510BAC8325F863DC3BCD5F801296FC2C5A435927D54AAED7D'
    '.agents/skills/propose-diff/SKILL.md'   = 'EF2626705F495EE9350671E4BB485E01015B173DA67F9B807D550D3A50A65EE1'
    '.agents/skills/scaffold-proof/SKILL.md' = 'EBBE9ECB96DCF9724B8B3890B71D6BB1AAAF18BD490FDCAE4055B1E5F5856F8C'
}
$inputs = [ordered]@{
    '.gitignore'                    = '9446DC4DF4557B6078C11C742ABD6184999150D84713B8C87881099E00467E62'
    'docs/build-plan/README.md'      = '5CA66B64DCA590D9E68A446402F91560BD4D83BDA219CD32F0AFAF903850AE43'
    'docs/build-plan/scaffold.md'    = 'DC6ACA37AAB429CA027576F984DA1C411F99D725B21E47305D3FC5ADD7DF1BFF'
    'docs/build-plan/acceptance.md'  = '14490A7EF9F818EC906C5098871CE6170C9EC96F157860D04E3DB9D61ADD05E9'
}
function Assert-Hash($path, $expected) {
    $actual = (Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash
    if ($actual -cne $expected) { throw "$path expected $expected, observed $actual" }
}
function Assert-Inventory {
    $head = RepoGit rev-parse --verify HEAD
    if ($head -cne 'ae043aecd5b57028220636e632ec98183352bb50') { throw "HEAD changed to $head" }
    $expected = @(
        '## main...origin/main'
        ' M .gitignore'
        ' M docs/build-plan/README.md'
        ' M docs/build-plan/scaffold.md'
        '?? docs/build-progress.md'
    ) + @($definitions.Keys | ForEach-Object { "?? $_" })
    $actual = @(RepoGit status --porcelain=v1 --branch --untracked-files=all)
    $difference = Compare-Object $expected $actual -CaseSensitive
    if ($difference) { throw ($difference | Out-String) }
    foreach ($path in $inputs.Keys) { Assert-Hash $path $inputs[$path] }
    $actual
}

Assert-Inventory
Assert-Hash 'docs/build-progress.md' '523F9F3D812F5CB451E65F165451FC71BC8CBBE16159AF995E43AC4D0E7A6CE2'
[DateTime]::UtcNow.ToString('o')
```

2. Capture the environment and verify the installed definitions.

```powershell
RepoGit rev-parse --show-toplevel
[Environment]::OSVersion.VersionString
(Get-Process -Id $PID).Path
"$($PSVersionTable.PSEdition) $($PSVersionTable.PSVersion)"
codex --version
if ($LASTEXITCODE -ne 0) { throw "codex --version exited $LASTEXITCODE" }

foreach ($path in $definitions.Keys) {
    $file = Get-Item -LiteralPath $path -Force
    if ($file.PSIsContainer -or ($file.Attributes -band [IO.FileAttributes]::ReparsePoint)) {
        throw "Expected a regular file at $path"
    }
    Assert-Hash $path $definitions[$path]
    "Verified $path"
}
Get-Content -Raw -Encoding UTF8 -LiteralPath 'AGENTS.md'
```

The coordinator then performs the three live-session comparisons in the table above using the visible repository instruction block, agent-type selector, and skill catalog. The progress entry records the names and sources actually observed.

3. Inspect the final inventory, apply the closing progress hunk, and read it back.

```powershell
RepoGit diff --name-status
RepoGit diff --cached --name-status
RepoGit ls-files --others --exclude-standard
Assert-Inventory
[DateTime]::UtcNow.ToString('o')
```

After the closing `apply_patch`:

```powershell
Get-Content -Raw -Encoding UTF8 -LiteralPath 'docs/build-progress.md'
Assert-Inventory
```

If the baseline has drifted before the opening edit, report the difference in chat and stop. If an execution check fails after opening, retain BOOT r1 as the last pass, record the first failed command or observation and its actual output, mark unreached checks pending, and keep BOOT.DISCOVER in Open work. A retry or fix requires its own proposal.

### Approved BOOT r1
All supplied paths are relative to `docs/build-plan/`.

| Input | Files found |
|---|---|
| Six guides | `README.md`, `scaffold.md`, `api-contract.md`, `experience.md`, `platform.md`, `acceptance.md` |
| Browser artwork | `ui-assets.zip` contains 67 files (1 ICO, 52 SVG, 1 WebP, 9 JPG and 4 PNG). |
| Cover photograph | `main-page-cover.jpg` |
| Cart crops in `design-frames/` | `C1-solo-cart.png`, `C2-group-cart.png` |
| Owner-review crops in `design-frames/` | `M00-on-reservations.png`, `M01-default.png`, `M02-expanded.png`, `M03-seat-removed.png`, `M03b-link-copied.png`, `M04-remove-guest-confirm.png`, `M05-bonus-achieved.png`, `M06-no-guest-preorders.png`, `M07-owner-not-ordered.png`, `M08-large-group-slider.png`, `M09-submit-empty-seats.png`, `M10-sent.png`, `M11-deadline-passed.png` |

The packet contains 23 files including 15 design crops. No repository AI instructions, custom agents or project skills were supplied. The root contains a tracked `.gitignore` and ignored `.idea/` metadata.

| Baseline input | Value |
|---|---|
| Git | `main...origin/main` at `ae043aecd5b57028220636e632ec98183352bb50` |
| Git status | Unstaged edits to `docs/build-plan/README.md` and `docs/build-plan/scaffold.md` |
| All packet paths and hashes (SHA-256) | `A7FEDE831CDDDC8430EFDEDD4E7F9B00DF6BAD707D7BF913B21FC13886AA335D` |
| `.gitignore` (SHA-256) | `A43E7CD69EDC2E376E324E7D02FF6608B4E7772F9741191238790FCFCA99D5A2` |
| `README.md` (SHA-256) | `5CA66B64DCA590D9E68A446402F91560BD4D83BDA219CD32F0AFAF903850AE43` |
| `scaffold.md` (SHA-256) | `DC6ACA37AAB429CA027576F984DA1C411F99D725B21E47305D3FC5ADD7DF1BFF` |

#### Approved file changes

Add the following six regular files in UTF-8 with LF endings and a final newline.

```diff
--- /dev/null
+++ AGENTS.md
@@ -0,0 +1,10 @@
+# Green & Tasty Restaurants
+
+The main session coordinates one custom agent at a time. Read docs/build-plan/scaffold.md for M1.
+Read docs/build-progress.md for the last result and the next proposed step.
+For every step, use the project skill at .agents/skills/propose-diff/SKILL.md.
+Ask the named agent for its own proposal in chat. Wait for the developer's approval of that revision.
+Relay approval to that agent for that step only. Stop on a rejection, changed scope or unexpected result.
+Use a different agent to review the work. Review, fixes, retries and handoffs each need a scoped proposal.
+Record the approved proposal, actual changed paths and results in the progress update. Preserve earlier attempts.
+Ask separately before a commit, push or deployment. Use English for repository content.

--- /dev/null
+++ .codex/agents/restaurant-builder.toml
@@ -0,0 +1,7 @@
+name = "restaurant_builder"
+description = "Generates the workspaces and implements approved browser, Lambda and Terraform changes."
+developer_instructions = """
+Use the propose-diff skill. Begin with a proposal only and wait for the coordinator.
+Generate template files only in the approved scaffold step. Leave authored tests to restaurant_tests.
+After approval, apply the named production changes and checks. Return the actual diff and results.
+"""

--- /dev/null
+++ .codex/agents/restaurant-tests.toml
@@ -0,0 +1,7 @@
+name = "restaurant_tests"
+description = "Writes browser and handler tests from the specified observations."
+developer_instructions = """
+Use the propose-diff skill. Begin with a proposal only and wait for the coordinator.
+Own test files, test fixtures and the removal of template tests. Keep production changes with restaurant_builder.
+Use synthetic inputs and the public entry points. Report the expected failing check before implementation.
+"""

--- /dev/null
+++ .codex/agents/restaurant-reviewer.toml
@@ -0,0 +1,8 @@
+name = "restaurant_reviewer"
+description = "Independently checks the proposed scope, resulting files and verification evidence."
+developer_instructions = """
+Use the propose-diff skill. Propose the review scope, commands, generated outputs and expected empty source diff. Wait for approval.
+Use scaffold-proof for M1. Compare actual files, including new files, with the approved proposal and acceptance cases.
+Run approved checks that write declared caches or build outputs. Check that source and lockfiles retain their content.
+Return findings and evidence in chat. Leave edits and fixes to the author.
+"""

--- /dev/null
+++ .agents/skills/propose-diff/SKILL.md
@@ -0,0 +1,17 @@
+---
+name: propose-diff
+description: Prepare one agent step for developer approval and report its actual diff.
+---
+
+1. In chat, name the step, revision, agent and prerequisite. Proposal mode permits reading the supplied inputs.
+   Read destination state only to prepare that proposal. Do not install, generate, export, test or write yet.
+   Record HEAD or an unborn repository, dirty paths and hashes of relevant input files.
+2. List paths as add, edit or delete. Show the intended change for each, with sample hunks for existing code.
+3. For generators, list output groups, representative files, lockfiles and the exact flags. Show manual edits separately.
+4. List commands, downloads, generated files, expected results and the progress entry. For a review, state the expected source diff is empty.
+5. Return the proposal to the coordinator and stop. Only the developer can approve. Accept an explicit response naming the step and revision.
+6. After approval, execute only that proposal. Stop on a changed input, extra path, unexpected result or interrupted run.
+7. Report actual paths, results and discrepancies. A fix, retry, new role or revised plan requires a fresh proposal and approval.
+8. Accept only the developer's exact approval relayed by the coordinator for this step and revision.
+   A tool permission grant, an agent's own decision, silence or milestone approval cannot authorize execution.
+   Do not delegate execution to another agent. Return the proposal to the main coordinator.

--- /dev/null
+++ .agents/skills/scaffold-proof/SKILL.md
@@ -0,0 +1,10 @@
+---
+name: scaffold-proof
+description: Verify an M1 slice against the local browser, Lambda or Terraform acceptance cases.
+---
+
+1. Read the slice and its checks in docs/build-plan/scaffold.md. Propose the exact commands and their expected effects.
+2. After approval, inspect tracked changes, staged changes and untracked files. Compare generator output and authored files with the proposal.
+3. Check the relevant rows in section 5. Record command exit codes, actual counts, warnings and generated artifacts.
+4. Distinguish an expected failing test from an environment failure. Mark an unavailable check pending with the missing input.
+5. Report the result to the coordinator in chat. Name the first remaining action.
```

Edit `.gitignore` by appending 21 missing rules with CRLF endings. The existing six matching rules are `.env`, `**/.terraform/`, `*.tfstate`, `*.tfstate.*`, `*.tfvars`, and `*.tfvars.json`.

```diff
@@ end of .gitignore @@
 crash.log
 crash.*.log
+
+/web/node_modules/
+/web/.angular/
+/web/dist/
+/web/out-tsc/
+/web/coverage/
+/web/src/environments/environment.production.ts
+**/bin/
+**/obj/
+**/TestResults/
+**/.venv/
+**/syndicate_venv/
+**/.syndicate
+**/.syndicate-config*/
+/service/bundles/
+/service/logs/
+/service/restaurant_oas_v3.json
+*.tfbackend
+*.tfplan
+.terraform.tfstate.lock.info
+.env.*
+.aws/
```

Add `docs/build-progress.md` using `apply_patch` after checking the baseline. Record the inventory, approval, scope, commands and evidence. Close the same attempt with a second `apply_patch` after setup or at the first failure. Record actual changed paths, UTC times, command outcomes, Bash version, file counts and verification results. On failure, identify the first failed command, its output, paths present and outstanding work. Unrun checks stay pending.

#### Approved commands and expected effects

Run from `C:\Users\Admin\IdeaProjects\green-and-tasty` in PowerShell. Shared definitions are loaded into each invocation that uses them.

1. Check HEAD, the two unstaged guide edits, the packet digest, the three input hashes above and absent targets. Compare with the recorded baseline before opening the progress entry.

```powershell
$ErrorActionPreference = 'Stop'
function RepoGit {
    & git -c safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty --no-optional-locks @args
    if ($LASTEXITCODE -ne 0) { throw "Git exited $LASTEXITCODE" }
}
function PacketHash {
    $rows = @(Get-ChildItem -LiteralPath docs/build-plan -Force -File -Recurse | ForEach-Object {
        $path = (Resolve-Path -LiteralPath $_.FullName -Relative).Substring(2).Replace('\','/')
        $path + ' ' + (Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash
    })
    [Array]::Sort($rows, [StringComparer]::Ordinal)
    $bytes = [Text.Encoding]::UTF8.GetBytes(($rows -join "`n"))
    [BitConverter]::ToString([Security.Cryptography.SHA256]::Create().ComputeHash($bytes)).Replace('-','')
}

RepoGit rev-parse --verify HEAD
RepoGit status --porcelain=v1 --branch --untracked-files=all
PacketHash
Get-FileHash -Algorithm SHA256 -LiteralPath '.gitignore','docs/build-plan/README.md','docs/build-plan/scaffold.md'
foreach ($path in 'AGENTS.md','.codex','.agents','docs/build-progress.md','web','service','foundation') {
    if (Test-Path -LiteralPath $path) { throw "Baseline changed: $path exists" }
}
[DateTime]::UtcNow.ToString('o')
```

2. Open the approved progress entry, then check Git Bash. Expect exit 0 and a printed major version of at least 4. A missing executable or failed check stops installation.

```powershell
& 'C:\Program Files\Git\bin\bash.exe' --noprofile --norc -c 'export PATH=/usr/bin:$PATH && (( BASH_VERSINFO[0] >= 4 )) && echo $BASH_VERSION'
if ($LASTEXITCODE -ne 0) { throw "Git Bash prerequisite failed: $LASTEXITCODE" }
```

3. Install the six definitions from the approved working copy. These shared definitions use one-based inclusive source line numbers and omit the fences.

```powershell
$ErrorActionPreference = 'Stop'
$root = (Get-Location).Path
$source = Join-Path $root 'docs/build-plan/scaffold.md'
if ((Get-FileHash -LiteralPath $source).Hash -ne 'DC6ACA37AAB429CA027576F984DA1C411F99D725B21E47305D3FC5ADD7DF1BFF') {
    throw 'Scaffold baseline changed'
}
$lines = Get-Content -LiteralPath $source -Encoding UTF8
$utf8 = [Text.UTF8Encoding]::new($false)
$files = [ordered]@{
    'AGENTS.md'                              = @(44,53)
    '.codex/agents/restaurant-builder.toml'  = @(59,65)
    '.codex/agents/restaurant-tests.toml'    = @(71,77)
    '.codex/agents/restaurant-reviewer.toml' = @(83,90)
    '.agents/skills/propose-diff/SKILL.md'   = @(96,112)
    '.agents/skills/scaffold-proof/SKILL.md' = @(118,127)
}
function DefinitionBytes($path) {
    $first,$last = $files[$path]
    $body = ($lines[($first-1)..($last-1)] -join "`n") + "`n"
    return ,($utf8.GetBytes($body))
}
function InstallDefinition($path) {
    $dest = Join-Path $root $path
    $bytes = DefinitionBytes $path
    [void][IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($dest))
    $stream = [IO.File]::Open($dest, [IO.FileMode]::CreateNew, [IO.FileAccess]::Write)
    try { $stream.Write($bytes, 0, $bytes.Length) } finally { $stream.Dispose() }
}
```

Ordinary workspace write. Expect one new repository instruction file.

```powershell
InstallDefinition 'AGENTS.md'
```

Protected-path write. Request tool permission for the five paths and their parent directories. Expect three new agent TOMLs and two new project skill files. A blocked installation requires a progress entry and a separate handoff or retry proposal.

```powershell
InstallDefinition '.codex/agents/restaurant-builder.toml'
InstallDefinition '.codex/agents/restaurant-tests.toml'
InstallDefinition '.codex/agents/restaurant-reviewer.toml'
InstallDefinition '.agents/skills/propose-diff/SKILL.md'
InstallDefinition '.agents/skills/scaffold-proof/SKILL.md'
```

4. Append the approved `.gitignore` hunk. Expect 21 added rules and SHA-256 `9446DC4DF4557B6078C11C742ABD6184999150D84713B8C87881099E00467E62`.

```powershell
$ignore = (Resolve-Path -LiteralPath '.gitignore').Path
if ((Get-FileHash -LiteralPath $ignore).Hash -ne 'A43E7CD69EDC2E376E324E7D02FF6608B4E7772F9741191238790FCFCA99D5A2') {
    throw '.gitignore baseline changed'
}
$existing = Get-Content -LiteralPath $ignore -Encoding UTF8
$missing = @($lines[370..396] | Where-Object { $_ -cnotin $existing })
if ($missing.Count -ne 21) { throw 'Unexpected ignore rule count' }
[IO.File]::AppendAllText($ignore, "`r`n`r`n" + ($missing -join "`r`n") + "`r`n", $utf8)
```

5. Verify the six installed files against the approved bytes, check all six guides’ local links, and compare the packet hash, staged diff, unstaged diff and untracked files. Expect seven new files, the approved ignore hunk, the two pre-existing guide edits, and an empty index diff.

```powershell
foreach ($path in $files.Keys) {
    $actual = [IO.File]::ReadAllBytes((Join-Path $root $path))
    if ([Convert]::ToBase64String($actual) -cne [Convert]::ToBase64String((DefinitionBytes $path))) {
        throw "Content mismatch: $path"
    }
    "Verified $path"
}
if ((Get-FileHash -LiteralPath '.gitignore').Hash -ne '9446DC4DF4557B6078C11C742ABD6184999150D84713B8C87881099E00467E62') {
    throw '.gitignore content mismatch'
}
foreach ($guide in Get-ChildItem -LiteralPath docs/build-plan -Filter '*.md' -File) {
    $body = [IO.File]::ReadAllText($guide.FullName)
    foreach ($link in [regex]::Matches($body, '\]\(([^)\s]+)\)')) {
        $ref = $link.Groups[1].Value
        if ($ref -match '^[a-z]+:') { continue }
        $file,$anchor = $ref -split '#',2
        $target = if ($file) { Join-Path $guide.DirectoryName $file } else { $guide.FullName }
        if (-not (Test-Path -LiteralPath $target -PathType Leaf)) { throw "$($guide.Name) -> $ref" }
        if ($anchor) {
            $headings = Get-Content -LiteralPath $target -Encoding UTF8 |
                Where-Object { $_ -match '^#{1,6} ' } |
                ForEach-Object {
                    (($_ -replace '^#{1,6} ', '').Trim().ToLowerInvariant() -replace '[^\p{L}\p{N}_ -]', '') -replace ' +','-'
                }
            if ($anchor -cnotin $headings) { throw "$($guide.Name) -> $ref" }
        }
    }
    "Verified local links in $($guide.Name)"
}
PacketHash
RepoGit diff --check -- .gitignore
RepoGit diff -- .gitignore
RepoGit diff --cached --name-only
RepoGit ls-files --others --exclude-standard
RepoGit status --porcelain=v1 --branch --untracked-files=all
[DateTime]::UtcNow.ToString('o')
```

After the closing progress edit, read the record and confirm the final path inventory.

```powershell
Get-Content -LiteralPath 'docs/build-progress.md' -Raw -Encoding UTF8
RepoGit status --porcelain=v1 --branch --untracked-files=all
```

The next step belongs to the fresh trusted session’s coordinator. BOOT.DISCOVER checks the client version, OS, shell, loaded instruction sources, three custom agent names and two project skills under its own approval. Each subsequent named agent prepares its own proposal. A change to baseline, scope or commands, and each retry, requires a new proposal and matching developer approval.

## Check results

### M2c.TEST-REVIEW r2

**Correction required for [`API-GW-FUNCTION-API-ROLE`](acceptance-ledger.md#L647).** The [API role checker](../service/tests/Restaurant.Tests/LambdaManifestTests.cs#L389-L406) accepts `GetItem` as the only table read on both Dishes and Orders. The [fixture](../service/tests/Restaurant.Tests/LambdaManifestTests.cs#L295-L327) with either valid report save grants `GetItem` on all tables, `BatchGetItem` on Dishes, index queries and scans on Locations and Reports. It can pass without `dynamodb:Scan` on Dishes or Orders.

The [M2b plan](plans/M2b.md#L68) distinguishes the two operations. [`DATA-REPO-DISHES`](acceptance-ledger.md#L286) requires the [catalog scan](../service/dnapp/lambdas/api-handler/Storage/RepositoryContracts.cs#L56-L62) for `GET /dishes/popular`. Popularity sorting on `GET /dishes` uses the [order line scan](../service/dnapp/lambdas/api-handler/Storage/RepositoryContracts.cs#L95-L107) in [`DATA-REPO-ORDERS`](acceptance-ledger.md#L290). The test author should propose requiring both scans and detecting each omission independently.

**Report correction confirmed by inspection.** The [four controls](../service/tests/Restaurant.Tests/LambdaManifestTests.cs#L276-L293) use fresh synthetic grants and the same API branch of `CheckGrants`. The [corrected assertions](../service/tests/Restaurant.Tests/LambdaManifestTests.cs#L390-L394) require a Reports scan, accept either `PutItem` or `UpdateItem` on ReportsHistory and use the exact [r2 omission diagnostics](#approved-m2ctest-r2). Worker and sender checks remain separate. The reviewer stopped before runtime verification.

| UTC on 2026-12-16 | Local observation |
|---|---|
| 08:22:39.6095740 | The coordinator verified the [approved baseline](#approved-m2ctest-review-r2). |
| 08:23:32.3809371 | The coordinator verified only the approval insertion changed and relayed `APPROVE M2c.TEST-REVIEW r2` and the replacement progress hash. |
| 08:23:55.7497473 | The reviewer verified the handoff inventory. |
| 08:24:03.4267736 | Removing the approval insertion in memory reproduced the opening progress hash. |
| 08:24:12.1209417 | Git diff and whitespace checks exited 0 with LF-to-CRLF notices for progress. No trailing whitespace matched in the five tests. All five hashes matched. |
| 08:24:40.4168006 | The reviewer confirmed the missing scan assertions and stopped inspection. |
| 08:24:44.8729841 | The reviewer's closing inventory matched the handoff. |
| 08:25:12.2844006 | The coordinator confirmed the same inventory and progress hash before recording results. |

Git HEAD, status and tracked service inventory commands, PowerShell reads and hashes exited 0. HEAD remained `665e4f14c88990a9c4bf924b001f1339f0cdc87c`. The 52-file SHA-256 remained `588971249CACBF2C38CE7A07F0B90077A639D8ED68785F1D7BED8FE044F41E9C`, including unchanged locks and the approved `LambdaManifestTests.cs`. Progress SHA-256 from handoff through coordinator close was `3248127D74C24BF6975D48F27DCB23E4ABE15BEDA8B508DFF97DE3C0CCD7C1D8`. Nothing was staged. The same five untracked tests were present and all nine product paths remained absent. The reviewer made no edits. Only the coordinator edited `docs/build-progress.md` for approval and results.

Zero tests ran. The finding prevented restore, build, both focused runs and the full suite. Remaining inspection, discovery, [author result](#m2ctest-r2) replay, the actual role policy, BUILD, live AWS and browser evidence and M7b and M7d cross-year checks remain pending. No downloads, generation, AWS calls, fixes, retries, commit, push or deployment.

### M2c.TEST r2

**Passed the expected-failure checks.** The two incomplete policies reproduced the [r1 review finding](#m2ctest-review-r1) independently. All four controls passed after the correction. The full suite matched the [approved proposal](#approved-m2ctest-r2).

`restaurant_tests` edited [LambdaManifestTests.cs](../service/tests/Restaurant.Tests/LambdaManifestTests.cs#L276) in two patches. The first added the four supplementary rows and a fresh synthetic API grant fixture. The second added [two API role assertions](../service/tests/Restaurant.Tests/LambdaManifestTests.cs#L390). The coordinator edited only `docs/build-progress.md` for approval and results.

| UTC on 2026-12-16 | Local check | Exit and observation |
|---|---|---|
| 08:03:51.3073262 | Coordinator baseline | 0. HEAD, paths, hashes and absent paths matched. |
| 08:04:44.0182717 | Coordinator handoff | 0. Removing the approval entry in memory reproduced the opening hash. The coordinator relayed `APPROVE M2c.TEST r2` and the replacement progress hash. |
| 08:05:13.1981968 | Test author handoff | 0. Inventory matched. |
| 08:05:41–08:05:44 | Locked restore | 0. All four projects were up to date. No downloads reported. |
| 08:05:47–08:06:08 | First nonincremental build | 0. Four projects in 20.76 s. Zero warnings or errors. |
| 08:06:12–08:06:17 | Controls against r1 | 1. Two passed and two failed in 1.3727 s. Both omission rows reported `Assert.ThrowsAny() Failure: No exception was thrown` at `LambdaManifestTests.cs:290`. |
| 08:06:33–08:06:38 | Second nonincremental build | 0. Four projects in 3.86 s. Zero warnings or errors. |
| 08:06:42–08:06:47 | Controls after correction | 0. All four passed in 1.3321 s. |
| 08:06:50–08:06:54 | `API-GW-PREFLIGHT-REGISTER` alone | 1. One failure in 195 ms. `OPTIONS /register` returned 404 instead of 200 at `GatewayCorsTests.cs:62`. |
| 08:06:57–08:07:03 | Detailed full suite | 1. 574 total, 368 passed, 206 failed and zero skipped in 4.4149 s. |
| 08:07:07–08:07:29 | Git, whitespace and hash checks | 0. Both Git diff commands emitted an LF-to-CRLF notice for progress. No trailing whitespace matched in the five tests. |
| 08:07:57.8595862 | Test author close | 0. Only the target test hash changed after handoff. |
| 08:08:35.7457435 | Coordinator close before recording results | 0. The closing inventory matched the author's results. |

Each `ApiReportPermissions` row used fresh grants with the synthetic aliases for account `000000000000` and region `us-west-2`. Both omissions retained ordinary table reads, the ReportsHistory UserIdIndex query, a Locations scan and unrelated writes.

| Reports scan | ReportsHistory save | r1 checker | r2 checker |
|---|---|---|---|
| Present | PutItem | Accepted | Accepted |
| Present | UpdateItem | Accepted | Accepted |
| Absent | PutItem | Accepted | Rejected with `Missing dynamodb:Scan on Reports.` |
| Present | Absent | Accepted | Rejected with `Missing dynamodb:PutItem or dynamodb:UpdateItem on ReportsHistory.` |

The author matched all 209 permanent case IDs to the [r1 results by ID](#m2ctest-r1). Every outcome and first failure matched. The 361 earlier tests, `API-GW-PROXY-404`, `API-GW-PROXY-DOMAIN`, `API-GW-PROXY-500` and the four supplementary rows passed. The failures comprised 137 missing-renderer checks, 51 preflight 404s, four missing origin headers, seven missing function configuration checks, three missing role manifests, three missing `linux-x64` targets and one missing Swagger directory. `API-GW-FUNCTION-API-ROLE` still stopped at the absent `service/dnapp/lambdas/api-handler/deployment_resources.json`. The real API policy remains unverified.

| Closing input | SHA-256 |
|---|---|
| `service/tests/Restaurant.Tests/LambdaManifestTests.cs` | `49D7E07C39DFAFE55CDF5C74E3C139599BC75D3712D61E268B15AE8C914647F7` |
| 49 fixed inputs | `60E4475F56D7645439EF241E060A8D7C90D2AE1586B3DA1F44A1FBE3CBA563DD` |
| Progress from handoff through coordinator close | `B1940E659B2ABAE621D1CB25EE33CA7D67E1BAEFD6DE1AE1915530D4B215C6AC` |

HEAD remained `665e4f14c88990a9c4bf924b001f1339f0cdc87c`. The other four untracked test files retained their r1 hashes. All nine product paths remained absent. The builds reported four `bin/Debug/net10.0` assemblies. No staged files, extra paths, discrepancies, retries, interruptions, renderer execution, cloud actions, commit, push or deployment. Independent review, BUILD, live AWS and browser evidence and the M7b and M7d cross-year checks remain pending.

### M2c.TEST-REVIEW r1

**Correction required.** The independent reviewer stopped during inspection of [`API-GW-FUNCTION-API-ROLE`](acceptance-ledger.md#L647). [LambdaManifestTests.cs lines 336–348](../service/tests/Restaurant.Tests/LambdaManifestTests.cs#L336-L348) accept any one of `GetItem`, `Scan` or `Query` per mapped table and require writes only for Orders, GroupReservations and GuestSessions. An otherwise matching policy could grant only `GetItem` on Reports, allow the history index query and omit all writes to ReportsHistory. The test would accept that policy.

On a cache miss, `GET /reports/generate` must scan Reports and save resulting history rows under the caller. See the [report procedure](build-plan/platform.md#L253-L256) and [repository contracts](../service/dnapp/lambdas/api-handler/Storage/RepositoryContracts.cs#L164-L174). The test author should propose checks for the specific API table operations, including `dynamodb:Scan` on Reports and a supported save operation on ReportsHistory. Each missing permission should independently fail the case.

| UTC on 2026-12-15 | Observation |
|---|---|
| 18:14:15.2995795 | The coordinator verified the [approved baseline](#approved-m2ctest-review-r1) before recording approval. |
| 18:15:09.5749548 | The coordinator confirmed that only the approval entry changed and relayed the exact approval and progress hash. |
| 18:15:35.4320659 | The reviewer's handoff inventory matched. |
| 18:15:42.2663420 | Git diff and whitespace checks passed. Git issued the LF-to-CRLF notice for progress. No trailing whitespace matched in the five tests. |
| 18:15:50.7672640 | Removing only the approval insertion in memory reproduced the opening progress hash. |
| 18:17:06.7570356 | The reviewer's closing inventory matched the handoff. |
| 18:17:41.6645729 | The coordinator verified the same inventory and unchanged progress diff before recording results. |

Static inspection matched all 209 distinct IDs to their files. GatewayContractTests had 127, GatewayCorsTests 58, GatewayRendererTests 10, LambdaManifestTests 13 and SwaggerUiTests one. The contract tables contained 69 routes on 51 paths, with 41 Cognito and 28 NONE operations. The reviewer inspected gateway, CORS, renderer and manifest assertions through the finding. Remaining inspection, including Swagger assertion quality, and runtime discovery are pending.

The approved Git commands for HEAD, status, tracked service files, whitespace and the progress diff exited 0. PowerShell inventory, `Get-Content`, `Select-String` and `Get-FileHash` completed with exit 0. HEAD remained `665e4f14c88990a9c4bf924b001f1339f0cdc87c`. The 52-file SHA-256 remained `66E444F646A4C6837C0944B93B5F0DEE8C5FBE5500C605C983CCF952DFBBEE01`. Progress SHA-256 from handoff through reviewer close was `614F36A97192029CBDF88FEE97018BB42E4D11E1582BC44E5565D548BB31490A`. All five [untracked test hashes](#m2ctest-r1) matched. All nine product paths remained absent. No files were staged. Only the coordinator edited `docs/build-progress.md` for approval and results. The source diff for this step was empty.

The stop condition prevented restore, build, the isolated probe and the full suite. Zero tests ran during review. The [author's totals](#m2ctest-r1) await independent replay. There were no downloads, generated files, AWS calls, fixes, retries, commits, pushes or deployments. Live AWS and browser evidence and M7b and M7d cross-year checks remain pending.

### M2c.TEST r1

**Passed the expected-failure check.** The isolated `OPTIONS /register` request returned 404 instead of 200. The full run matched the [approved proposal](#approved-m2ctest-r1). All 361 earlier tests passed. Of the 209 new cases, three passed and 206 failed as expected before BUILD.

| UTC on 2026-12-15 | Check | Result |
|---|---|---|
| 17:52:39.8477967 | Coordinator baseline | HEAD, clean working tree, hashes and absent paths matched. |
| 17:53:36.6950193 | Coordinator handoff | Verified only the approval entry changed. Relayed `APPROVE M2c.TEST r1` and progress SHA-256 `DA47EB0CE9291ABCC355EF9263C855AA1C774B84D704F873CC36499C4D287747`. |
| 17:53:50.1607796 | Test author handoff | Exit 0. HEAD, all 43 fixed inputs, progress hash and 14 absent paths matched. |
| 18:01:11–18:01:13 | Locked restore | Exit 0 for four projects. |
| 18:01:16–18:01:33 | Nonincremental build | Exit 0 in 16.58 s with zero warnings and zero errors. |
| 18:01:36–18:01:40 | Registration preflight alone | Exit 1. Exactly one test ran in 114 ms. The status assertion failed at `GatewayCorsTests.cs:62`. |
| 18:01:48–18:01:52 | Detailed full suite | Exit 1 in 2.8805 s with 570 tests, 364 passed, 206 failed and zero skipped. |
| 18:02:25.1531002 | Test author inventory | Exit 0. Five untracked tests and the coordinator's progress edit. No staged changes. |
| 18:02:47.7634784 | Coordinator inventory before recording results | Exit 0. HEAD, fixed inputs, progress hash, all five new file hashes and nine absent product paths matched. |

`restaurant_tests` added the following files. The coordinator edited only `docs/build-progress.md` for approval and results.

| Added path | SHA-256 |
|---|---|
| `service/tests/Restaurant.Tests/GatewayContractTests.cs` | `669333D2D1131FFA12C2A287CA21A68DDD7228B91D95D539A70248087F43E227` |
| `service/tests/Restaurant.Tests/GatewayCorsTests.cs` | `B339F1A7C66927ADF14930AE3EFCEE58EE45F492B68D3F6A17A844F8D92CCD00` |
| `service/tests/Restaurant.Tests/GatewayRendererTests.cs` | `E547079BE36A299CC3C3B4585B596C5D2D8E1A40D7EF4549700AA21C6E01828D` |
| `service/tests/Restaurant.Tests/LambdaManifestTests.cs` | `FFF68531991559FBE0E8B649A37EDF79B7186FF83C818DC9BC3A904B83FC4405` |
| `service/tests/Restaurant.Tests/SwaggerUiTests.cs` | `86F11AC7EB8D8CEE56C1848913D221E09AB25BFEF90A1BF508C45462E2447955` |

**First observation for each case group**

| Outcome | Cases | Evidence |
|---|---:|---|
| Missing renderer | 137 | The 69 routes, 51 OPTIONS declarations, seven document checks and ten CIDR tests reached the missing `service/scripts/render-gateway.py` check at `GatewayRendererTests.cs:117`. The renderer never ran. Invalid-input behavior remains unobserved. |
| Preflight returned 404 | 51 | No product handler ran. Each request required 200 at `GatewayCorsTests.cs:62`. |
| Missing origin header | 4 | Catalog and CSV, PDF and Excel responses passed status 200 and body checks. `Access-Control-Allow-Origin` was absent at `GatewayCorsTests.cs:89`. Download header exposure remains unobserved. |
| Passed | 3 | Unknown route and domain error returned 404. The unexpected exception returned a generic 500. All three responses included origin `*`. |
| Missing function configuration | 7 | All three CONFIG and ENV pairs lacked `lambda_config.json` at `LambdaManifestTests.cs:21`. The worker mapping reached the same check for the worker. |
| Missing role and policy file | 3 | Each function lacked its own `deployment_resources.json` at `LambdaManifestTests.cs:21`. |
| Missing Linux runtime target | 3 | All three projects lacked `linux-x64` in `RuntimeIdentifiers` at `LambdaManifestTests.cs:189`. |
| Missing Swagger UI directory | 1 | `service/swagger-ui/` was absent at `SwaggerUiTests.cs:11`. Asset provenance remains pending. |

<details>
<summary>Full suite results by permanent ID, grouped by the first observation</summary>

**Missing renderer (137)**

```text
API-GW-SET
API-GW-STAGE
API-GW-AUTHORIZER
API-GW-POLICY
API-GW-BINARY
API-GW-4XX
API-GW-5XX
API-GW-CIDR-IPV4
API-GW-CIDR-IPV6
API-GW-CIDR-PREFIX
API-GW-CIDR-EMPTY
API-GW-CIDR-JSON
API-GW-CIDR-SHAPE
API-GW-CIDR-MALFORMED
API-GW-CIDR-MIXED
API-GW-CIDR-ZERO4
API-GW-CIDR-ZERO6
API-GW-ROUTE-DELETE-DISHES-BY-ID
API-GW-ROUTE-DELETE-GUEST-GROUPS-BY-GROUP-RESERVATION-ID-SESSIONS-BY-GUEST-SESSION-ID
API-GW-ROUTE-DELETE-GUEST-SESSIONS-BY-GUEST-SESSION-ID-DISHES
API-GW-ROUTE-DELETE-LOCATIONS-BY-ID
API-GW-ROUTE-DELETE-LOCATIONS-BY-LOCATION-ID-DISHES-BY-DISH-ID
API-GW-ROUTE-DELETE-ORDERS-BY-RESERVATION-ID
API-GW-ROUTE-DELETE-RESERVATIONS
API-GW-ROUTE-DELETE-TABLES-BY-ID
API-GW-ROUTE-DELETE-WAITERS
API-GW-ROUTE-GET-AVAILABLE-TABLES
API-GW-ROUTE-GET-DISHES
API-GW-ROUTE-GET-DISHES-BY-ID
API-GW-ROUTE-GET-DISHES-POPULAR
API-GW-ROUTE-GET-FEEDBACK
API-GW-ROUTE-GET-GUEST-GROUPS-BY-GROUP-RESERVATION-ID-SESSIONS
API-GW-ROUTE-GET-GUEST-GROUPS-BY-GROUP-RESERVATION-ID-STATUS
API-GW-ROUTE-GET-GUEST-INVITES-BY-TOKEN
API-GW-ROUTE-GET-GUEST-SESSIONS-BY-GUEST-SESSION-ID
API-GW-ROUTE-GET-GUEST-SESSIONS-BY-GUEST-SESSION-ID-MENU
API-GW-ROUTE-GET-LOCATIONS
API-GW-ROUTE-GET-LOCATIONS-BY-ID
API-GW-ROUTE-GET-LOCATIONS-BY-ID-DISHES
API-GW-ROUTE-GET-LOCATIONS-BY-LOCATION-ID-TABLES-ALL
API-GW-ROUTE-GET-ME
API-GW-ROUTE-GET-NOTIFICATIONS
API-GW-ROUTE-GET-ORDERS
API-GW-ROUTE-GET-ORDERS-BY-RESERVATION-ID
API-GW-ROUTE-GET-REPORTS
API-GW-ROUTE-GET-REPORTS-DOWNLOAD
API-GW-ROUTE-GET-REPORTS-GENERATE
API-GW-ROUTE-GET-RESERVATIONS
API-GW-ROUTE-GET-RESERVATIONS-BY-RESERVATION-ID
API-GW-ROUTE-GET-RESERVATIONS-BY-RESERVATION-ID-FEEDBACK
API-GW-ROUTE-GET-RESERVATIONS-BY-RESERVATION-ID-GUEST-SESSION-ID
API-GW-ROUTE-GET-RESERVATIONS-BY-RESERVATION-ID-INVITE-TOKEN
API-GW-ROUTE-GET-TABLES-BY-ID-AVAILABLE-TIME-SLOTS
API-GW-ROUTE-GET-USERS
API-GW-ROUTE-GET-USERS-BY-ID-NAME
API-GW-ROUTE-GET-USERS-BY-ID-PROFILE-IMAGE
API-GW-ROUTE-GET-WAITERS-BY-USER-ID-LOCATION
API-GW-ROUTE-PATCH-NOTIFICATIONS-BY-ID-READ
API-GW-ROUTE-PATCH-RESERVATIONS-BY-RESERVATION-ID-ORDER-CANCELLATIONS-BY-DISH-ID
API-GW-ROUTE-PATCH-RESERVATIONS-BY-RESERVATION-ID-ORDER-CONFIRMATIONS-BY-DISH-ID
API-GW-ROUTE-PATCH-RESERVATIONS-BY-RESERVATION-ID-STATUS
API-GW-ROUTE-PATCH-RESERVATIONS-BY-RESERVATION-ID-TABLE
API-GW-ROUTE-POST-DISHES
API-GW-ROUTE-POST-FEEDBACK
API-GW-ROUTE-POST-GUEST-GROUPS-BY-GROUP-RESERVATION-ID-SUBMIT
API-GW-ROUTE-POST-GUEST-SESSIONS
API-GW-ROUTE-POST-GUEST-SESSIONS-BY-GUEST-SESSION-ID-DISHES
API-GW-ROUTE-POST-GUEST-SESSIONS-BY-GUEST-SESSION-ID-SUBMIT
API-GW-ROUTE-POST-LOCATIONS
API-GW-ROUTE-POST-ORDERS
API-GW-ROUTE-POST-ORDERS-BY-RESERVATION-ID-SUBMIT
API-GW-ROUTE-POST-ORDERS-BY-RESERVATION-ID-UNSUBMIT
API-GW-ROUTE-POST-REGISTER
API-GW-ROUTE-POST-RESERVATIONS
API-GW-ROUTE-POST-SIGNIN
API-GW-ROUTE-POST-TABLES
API-GW-ROUTE-POST-WAITERS
API-GW-ROUTE-PUT-DISHES-BY-ID
API-GW-ROUTE-PUT-FEEDBACK
API-GW-ROUTE-PUT-LOCATIONS-BY-ID
API-GW-ROUTE-PUT-ME
API-GW-ROUTE-PUT-ME-CHANGE-PASSWORD
API-GW-ROUTE-PUT-ME-PROFILE-IMAGE
API-GW-ROUTE-PUT-ORDERS-BY-RESERVATION-ID
API-GW-ROUTE-PUT-RESERVATIONS
API-GW-ROUTE-PUT-TABLES-BY-ID
API-GW-OPTIONS-AVAILABLE-TABLES
API-GW-OPTIONS-DISHES
API-GW-OPTIONS-DISHES-BY-ID
API-GW-OPTIONS-DISHES-POPULAR
API-GW-OPTIONS-FEEDBACK
API-GW-OPTIONS-GUEST-GROUPS-BY-GROUP-RESERVATION-ID-SESSIONS
API-GW-OPTIONS-GUEST-GROUPS-BY-GROUP-RESERVATION-ID-SESSIONS-BY-GUEST-SESSION-ID
API-GW-OPTIONS-GUEST-GROUPS-BY-GROUP-RESERVATION-ID-STATUS
API-GW-OPTIONS-GUEST-GROUPS-BY-GROUP-RESERVATION-ID-SUBMIT
API-GW-OPTIONS-GUEST-INVITES-BY-TOKEN
API-GW-OPTIONS-GUEST-SESSIONS
API-GW-OPTIONS-GUEST-SESSIONS-BY-GUEST-SESSION-ID
API-GW-OPTIONS-GUEST-SESSIONS-BY-GUEST-SESSION-ID-DISHES
API-GW-OPTIONS-GUEST-SESSIONS-BY-GUEST-SESSION-ID-MENU
API-GW-OPTIONS-GUEST-SESSIONS-BY-GUEST-SESSION-ID-SUBMIT
API-GW-OPTIONS-LOCATIONS
API-GW-OPTIONS-LOCATIONS-BY-ID
API-GW-OPTIONS-LOCATIONS-BY-ID-DISHES
API-GW-OPTIONS-LOCATIONS-BY-ID-DISHES-BY-DISH-ID
API-GW-OPTIONS-LOCATIONS-BY-ID-TABLES-ALL
API-GW-OPTIONS-ME
API-GW-OPTIONS-ME-CHANGE-PASSWORD
API-GW-OPTIONS-ME-PROFILE-IMAGE
API-GW-OPTIONS-NOTIFICATIONS
API-GW-OPTIONS-NOTIFICATIONS-BY-ID-READ
API-GW-OPTIONS-ORDERS
API-GW-OPTIONS-ORDERS-BY-RESERVATION-ID
API-GW-OPTIONS-ORDERS-BY-RESERVATION-ID-SUBMIT
API-GW-OPTIONS-ORDERS-BY-RESERVATION-ID-UNSUBMIT
API-GW-OPTIONS-REGISTER
API-GW-OPTIONS-REPORTS
API-GW-OPTIONS-REPORTS-DOWNLOAD
API-GW-OPTIONS-REPORTS-GENERATE
API-GW-OPTIONS-RESERVATIONS
API-GW-OPTIONS-RESERVATIONS-BY-RESERVATION-ID
API-GW-OPTIONS-RESERVATIONS-BY-RESERVATION-ID-FEEDBACK
API-GW-OPTIONS-RESERVATIONS-BY-RESERVATION-ID-GUEST-SESSION-ID
API-GW-OPTIONS-RESERVATIONS-BY-RESERVATION-ID-INVITE-TOKEN
API-GW-OPTIONS-RESERVATIONS-BY-RESERVATION-ID-ORDER-CANCELLATIONS-BY-DISH-ID
API-GW-OPTIONS-RESERVATIONS-BY-RESERVATION-ID-ORDER-CONFIRMATIONS-BY-DISH-ID
API-GW-OPTIONS-RESERVATIONS-BY-RESERVATION-ID-STATUS
API-GW-OPTIONS-RESERVATIONS-BY-RESERVATION-ID-TABLE
API-GW-OPTIONS-SIGNIN
API-GW-OPTIONS-TABLES
API-GW-OPTIONS-TABLES-BY-ID
API-GW-OPTIONS-TABLES-BY-ID-AVAILABLE-TIME-SLOTS
API-GW-OPTIONS-USERS
API-GW-OPTIONS-USERS-BY-ID-NAME
API-GW-OPTIONS-USERS-BY-ID-PROFILE-IMAGE
API-GW-OPTIONS-WAITERS
API-GW-OPTIONS-WAITERS-BY-USER-ID-LOCATION
```

**Preflight returned 404 (51)**

```text
API-GW-PREFLIGHT-AVAILABLE-TABLES
API-GW-PREFLIGHT-DISHES
API-GW-PREFLIGHT-DISHES-BY-ID
API-GW-PREFLIGHT-DISHES-POPULAR
API-GW-PREFLIGHT-FEEDBACK
API-GW-PREFLIGHT-GUEST-GROUPS-BY-GROUP-RESERVATION-ID-SESSIONS
API-GW-PREFLIGHT-GUEST-GROUPS-BY-GROUP-RESERVATION-ID-SESSIONS-BY-GUEST-SESSION-ID
API-GW-PREFLIGHT-GUEST-GROUPS-BY-GROUP-RESERVATION-ID-STATUS
API-GW-PREFLIGHT-GUEST-GROUPS-BY-GROUP-RESERVATION-ID-SUBMIT
API-GW-PREFLIGHT-GUEST-INVITES-BY-TOKEN
API-GW-PREFLIGHT-GUEST-SESSIONS
API-GW-PREFLIGHT-GUEST-SESSIONS-BY-GUEST-SESSION-ID
API-GW-PREFLIGHT-GUEST-SESSIONS-BY-GUEST-SESSION-ID-DISHES
API-GW-PREFLIGHT-GUEST-SESSIONS-BY-GUEST-SESSION-ID-MENU
API-GW-PREFLIGHT-GUEST-SESSIONS-BY-GUEST-SESSION-ID-SUBMIT
API-GW-PREFLIGHT-LOCATIONS
API-GW-PREFLIGHT-LOCATIONS-BY-ID
API-GW-PREFLIGHT-LOCATIONS-BY-ID-DISHES
API-GW-PREFLIGHT-LOCATIONS-BY-ID-DISHES-BY-DISH-ID
API-GW-PREFLIGHT-LOCATIONS-BY-ID-TABLES-ALL
API-GW-PREFLIGHT-ME
API-GW-PREFLIGHT-ME-CHANGE-PASSWORD
API-GW-PREFLIGHT-ME-PROFILE-IMAGE
API-GW-PREFLIGHT-NOTIFICATIONS
API-GW-PREFLIGHT-NOTIFICATIONS-BY-ID-READ
API-GW-PREFLIGHT-ORDERS
API-GW-PREFLIGHT-ORDERS-BY-RESERVATION-ID
API-GW-PREFLIGHT-ORDERS-BY-RESERVATION-ID-SUBMIT
API-GW-PREFLIGHT-ORDERS-BY-RESERVATION-ID-UNSUBMIT
API-GW-PREFLIGHT-REGISTER
API-GW-PREFLIGHT-REPORTS
API-GW-PREFLIGHT-REPORTS-DOWNLOAD
API-GW-PREFLIGHT-REPORTS-GENERATE
API-GW-PREFLIGHT-RESERVATIONS
API-GW-PREFLIGHT-RESERVATIONS-BY-RESERVATION-ID
API-GW-PREFLIGHT-RESERVATIONS-BY-RESERVATION-ID-FEEDBACK
API-GW-PREFLIGHT-RESERVATIONS-BY-RESERVATION-ID-GUEST-SESSION-ID
API-GW-PREFLIGHT-RESERVATIONS-BY-RESERVATION-ID-INVITE-TOKEN
API-GW-PREFLIGHT-RESERVATIONS-BY-RESERVATION-ID-ORDER-CANCELLATIONS-BY-DISH-ID
API-GW-PREFLIGHT-RESERVATIONS-BY-RESERVATION-ID-ORDER-CONFIRMATIONS-BY-DISH-ID
API-GW-PREFLIGHT-RESERVATIONS-BY-RESERVATION-ID-STATUS
API-GW-PREFLIGHT-RESERVATIONS-BY-RESERVATION-ID-TABLE
API-GW-PREFLIGHT-SIGNIN
API-GW-PREFLIGHT-TABLES
API-GW-PREFLIGHT-TABLES-BY-ID
API-GW-PREFLIGHT-TABLES-BY-ID-AVAILABLE-TIME-SLOTS
API-GW-PREFLIGHT-USERS
API-GW-PREFLIGHT-USERS-BY-ID-NAME
API-GW-PREFLIGHT-USERS-BY-ID-PROFILE-IMAGE
API-GW-PREFLIGHT-WAITERS
API-GW-PREFLIGHT-WAITERS-BY-USER-ID-LOCATION
```

**Missing origin header (4)**

```text
API-GW-PROXY-SUCCESS
API-GW-PROXY-CSV
API-GW-PROXY-PDF
API-GW-PROXY-XLS
```

**Passed (3)**

```text
API-GW-PROXY-404
API-GW-PROXY-DOMAIN
API-GW-PROXY-500
```

**Missing function configuration (7)**

```text
API-GW-FUNCTION-API-CONFIG
API-GW-FUNCTION-API-ENV
API-GW-FUNCTION-WORKER-CONFIG
API-GW-FUNCTION-WORKER-ENV
API-GW-FUNCTION-SENDER-CONFIG
API-GW-FUNCTION-SENDER-ENV
API-GW-WORKER-MAPPING
```

**Missing role and policy file (3)**

```text
API-GW-FUNCTION-API-ROLE
API-GW-FUNCTION-WORKER-ROLE
API-GW-FUNCTION-SENDER-ROLE
```

**Missing Linux runtime target (3)**

```text
API-GW-FUNCTION-API-LINUX
API-GW-FUNCTION-WORKER-LINUX
API-GW-FUNCTION-SENDER-LINUX
```

**Missing Swagger UI directory (1)**

```text
API-GW-SWAGGER
```

</details>

The whitespace checks passed. Git emitted LF-to-CRLF notices for the progress file. The closing inventory matched HEAD `665e4f14c88990a9c4bf924b001f1339f0cdc87c` and the [opening 43-input hash](#approved-m2ctest-r1). No discrepancies, retries or interruptions occurred. The acceptance ledger, plans, production files, projects and locks stayed unchanged. No AWS calls, commit, push or deployment occurred.

Assertions after the reported failures and deployed evidence remain pending. M7b and M7d retain the live cross-year checks. The developer will initiate M2c.TEST-REVIEW r1 separately. No reviewer was contacted.

### M2c.PLAN-REVIEW r1

**Passed with no findings.** The independent offline review confirmed that the [M2c plan](plans/M2c.md) and [ledger definitions](acceptance-ledger.md#m2c--gateway-and-functions) match the approved scope and packet. The reviewer changed no files. The coordinator edited only `docs/build-progress.md` to record approval, results and the next step.

The coordinator verified the [opening baseline](#approved-m2cplan-review-r1) at `2026-12-15T16:39:25.8731105Z`, recorded approval and verified the handoff at `16:40:14.1757228Z`. The coordinator relayed `APPROVE M2c.PLAN-REVIEW r1` and the replacement progress hash to `restaurant_reviewer`. The review ran from `16:40:32.4998286Z` to `16:42:42.4192601Z`. The coordinator confirmed the closing inventory at `16:43:04.9249192Z`. All command blocks exited 0.

| Reviewed cases and evidence | Observation |
|---|---|
| Ledger lines 347–658 | The 197 prior definitions were unchanged. All 209 new `API-GW-*` rows have eight columns. All 406 IDs are unique. All 209 local observations remain pending. Of these, 194 also require deployed evidence and 15 explain why they are local only. |
| `API-GW-ROUTE-*`, `API-GW-OPTIONS-*`, `API-GW-PREFLIGHT-*` at ledger lines 359–592 and plan lines 35–48 | The eight operation tables and `api-contract.md` lines 365–390 agree with the 69 operations. The split is 41 Cognito and 28 NONE, including five guest methods with application authentication. Only ledger lines 381 and 385 map `locationId` to `id`. Each of 51 public paths has a separate OPTIONS declaration and Lambda preflight case. The plan covers all 120 integrations, alias, stage and authorization. |
| Gateway properties, `API-GW-CIDR-*` and `API-GW-PROXY-*` at ledger lines 600–637 | The plan covers seven properties, ten CIDR outcomes and seven proxy responses. `API-GW-STAGE` checks the integration ARN locally. M8c must verify effective invoke permission under `platform.md` line 630. Source inspection of `RouteDispatcher.cs` lines 37–38 and `RouteRegistry.cs` lines 127–131 supports the expected initial 404 for `API-GW-PREFLIGHT-REGISTER`. The target is 200 before dispatch. |
| `API-GW-FUNCTION-*`, `API-GW-WORKER-MAPPING` and `API-GW-SWAGGER` at ledger lines 645–658 and plan lines 58–101 | The twelve function cases, worker mapping and Swagger case match the packet. The review traced three entry points, 27 API bindings, worker and sender bindings, 13 tables, 14 GSIs, IAM, Linux targets and resource ownership. |

HEAD, the 49 fixed inputs, plan and ledger retained their opening hashes. The progress SHA-256 after approval and through reviewer close was `821A668C685D0547F36F77906D1226FA4C77F61B29C2332240955A92078E9728`. Git showed the two existing unstaged Markdown edits and the untracked plan. Staging was empty. Whitespace checks passed with LF-to-CRLF notices for both tracked Markdown files.

There were no discrepancies or interruptions. No tests, builds, downloads, generation or AWS calls ran. Live delivery, redrive, hosting and access remain pending. M7b and M7d retain the live cross-year checks. D1, D8 and D9 remain open. On developer request, `restaurant_tests` can propose M2c.TEST r1.

### M2c.PLAN r1

**Passed.** The coordinator verified the [approved baseline](#approved-m2cplan-r1) at `2026-12-15T16:12:19.5446665Z`, recorded the approval and confirmed the sole progress edit at `16:13:25.1181117Z`. The coordinator relayed `APPROVE M2c.PLAN r1` and the replacement progress hash to `restaurant_planner`. The planner verified the handoff at `16:13:41.7091126Z` and the closing inventory at `16:17:16.2883731Z`. The coordinator repeated the inventory and document checks at `16:17:36.5009871Z`. The command blocks exited 0.

| Actual path | Change | SHA-256 at planner close |
|---|---|---|
| [docs/plans/M2c.md](plans/M2c.md) | Planner added the gateway and functions plan. | `3EBEDD2213FE6429C17C439FBB969F74BA06D1688971C10240DB73716F44146C` |
| [docs/acceptance-ledger.md](acceptance-ledger.md#m2c--gateway-and-functions) | Planner retained 197 definitions and appended 209. | `0870351C9FF594D1D78FFE36E8CD5467FE887EF29670400F60349BAC93D60E22` |
| `docs/build-progress.md` | Coordinator recorded approval and later added this result. The hash covers the handoff before the closing edit. | `355175D01E0FD54E4FBBE29F9B976919074B1EF7606B9EADA03C4CE59A295BA5` |

The ledger contained 406 unique IDs. All 209 new rows had eight columns. The 69 route definitions matched the source operations, with 41 Cognito and 28 NONE. The two approved location mappings yielded 51 public paths, each with a separate OPTIONS declaration and Lambda preflight case. The remaining definitions covered seven gateway properties, ten CIDR outcomes, seven proxy responses, twelve function checks, one worker mapping and one Swagger check. All M2c observations remain pending.

HEAD and all 46 fixed inputs matched the opening baseline. Git reported two tracked edits, one untracked plan, empty staging and no whitespace errors. Git issued LF-to-CRLF notices for both tracked Markdown files. No discrepancies, service changes, test runs, downloads, generation or cloud actions occurred. The developer will request independent review separately.

### M2b.REVIEW r1

**Passed with no findings.** The [approved independent review](#approved-m2breview-r1) verified the implementation, tests and locks. The offline run passed 361 tests with zero failures and zero skips. All local M2b checks are complete.

The coordinator verified the opening baseline at `2026-12-15T15:24:37.0296866Z` and recorded `APPROVE M2b.REVIEW r1`. At `15:25:39.2529542Z`, reversing the exact approval insertion in memory reproduced the opening progress hash. The coordinator relayed approval and the replacement progress hash to `restaurant_reviewer`.

| Reviewer action on 2026-12-15 | UTC start–finish | Exit |
|---|---|---:|
| Handoff inventory and hashes | 15:25:56.3556966–15:25:56.7169581 | 0 |
| Git whitespace and diff | 15:26:03.7802276–15:26:04.0534177 | 0 |
| Approved revisions, storage inputs and r8 suite evidence | 15:26:13.3911077–15:27:05.6988276 | 0 |
| Locked restore from the local package source | 15:27:20.5580973–15:27:22.1088059 | 0 |
| Nonincremental build without restore | 15:27:26.7434559–15:27:38.5106444 | 0 |
| Full detailed test run without build | 15:27:46.7708577–15:27:51.8753798 | 0 |
| Ledger IDs and manifest trait for in-memory comparison | 15:28:03.3361715–15:28:03.5323115 | 0 |
| Closing inventory, hashes, whitespace and diff | 15:28:07.5263867–15:28:08.1541708 | 0 |

**Inspection.** The four additions, API project, two affected locks and three storage tests matched their approved scope. The [manifest](../service/deployment_resources.json) declared 13 Syndicate tables and 14 correctly placed GSIs. Two distinct tables each owned a `UserIdIndex`. Key order, types, case and `ALL` projections matched the schema. GuestSessions used on-demand billing. The other tables used 1/1 provisioned capacity. TTL and autoscaling were disabled.

The API direct and test transitive locks agreed on versions and content hashes for `AWSSDK.Core` 4.0.101 and `AWSSDK.DynamoDBv2` 4.0.1.5. The Core constraint was `[4.0.0.9, 5.0.0)`. Both job locks stayed unchanged.

The [mapping tests](../service/tests/Restaurant.Tests/StorageMappingTests.cs#L445-L480) compared encoded attributes with independent fixtures, decoded separate raw maps and excluded fields from the other history variant. The records, codes and variants matched the approved casing, types, sequence order, timestamps, defaults, awards, owner quantities, digest-only guest identity, feedback and history contracts. The 13 repository interfaces and recorder assertions covered case-sensitive bindings, full keys, eventual GSI reads, empty-page continuation, per-line dish counts, conditional submission and preservation on failure, notice success and failure, and both RF feedback keys with the original Service author preserved after editing.

**Local results by case ID.** Before each launch, the reviewer verified the seven process settings, both local directories and local package source. Restore found every project up to date. The build took 11.42 seconds with zero warnings and zero errors. It produced `ReportSender.dll`, `ReportsHandler.dll`, `APIHandler.dll` and `Restaurant.Tests.dll` in the respective `bin/Debug/net10.0/` directories. The xUnit VSTest adapter `2.5.3.1+6b60a9e56a` ran on 64-bit .NET `10.0.15`. VSTest reported 3.5341 seconds and the known user-private temporary-directory notice.

| Local cases | Passed | Evidence |
|---|---:|---|
| Existing suite | 273 | 227 ApiContract, 24 RouteDispatch, 17 WireContract, 3 ApiHandler, 1 ReportsHandler and 1 ReportSender |
| [DATA-MANIFEST-SET](acceptance-ledger.md#L223) | 1 | [Method and trait](../service/tests/Restaurant.Tests/StorageManifestTests.cs#L62-L63), 18 ms |
| [DATA-TABLE-*](acceptance-ledger.md#L224-L236) | 13 | All physical tables |
| [DATA-GSI-*](acceptance-ledger.md#L244-L257) | 14 | All table and index pairs |
| [DATA-MAP-*](acceptance-ledger.md#L265-L277) | 13 | Both directions for each record |
| [DATA-ENUM-*](acceptance-ledger.md#L305-L329) | 25 | All numeric codes |
| [DATA-VARIANT-*](acceptance-ledger.md#L337-L345) | 9 | All variants |
| [DATA-REPO-*](acceptance-ledger.md#L285-L297) | 13 | All repository contracts, including `DATA-REPO-REPORTS` in 86 ms |

Each of the 88 linked ledger IDs passed exactly once. Detailed output identified 87 IDs directly. The reviewer matched `DATA-MANIFEST-SET` by the trait on `ManifestContainsExactlyThePhysicalTablesAndTheirIndexes`. No IDs were missing, extra or duplicated.

[BUILD r8](#m2bbuild-r8) had returned zero of two expected rows in the previous weekly period. The [corrected report case](../service/tests/Restaurant.Tests/StorageRepositoryTests.cs#L451-L510) checked W's January 10 UTC midnight key, verified the mapped endpoints and compared UTC instants using independently checked SDK bounds on every page. Inspection of this passing recorder case established the following assertions. Each three-page scan continued through an empty page and excluded outside dates.

| Inclusive UTC period | Weekly, strongly consistent on every page | Manual, filtered to L |
|---|---|---|
| January 4–11, 2030 | W/L and V/M | W/L only |
| December 27, 2029–January 3, 2030 | W/L and V/M | W/L only |

M7b and M7d retain verification of live filtering across New Year.

**Actual changes.** Only the coordinator edited `docs/build-progress.md`. The reviewer made no authored changes, fixes or retries. The progress SHA-256 through reviewer close was `4855FDE6AD19B6ED706037C91CEB52A85EEF4657D14DEB9E4F2947C36EB993BF`. Both input manifests, the ledger, reviewer definition and platform skill matched their [opening values](#approved-m2breview-r1). Source, tests, four locks, restored assets and r8 evidence retained their contents. The reviewer reported no downloads, external calls, certificate or PATH changes or other discrepancies.

At `15:28:47.3091495Z` the coordinator confirmed the closing inventory and approval insertion. HEAD remained `2abc19f02fbc7a2896e330b46bc4cfbdcce8ccf8` with the same seven unstaged and four untracked paths and zero staged paths. The whitespace check passed. Git printed the known LF-to-CRLF notices for both documents and both storage test edits.

### M2b.BUILD r9

**Passed.** The [approved full local run](#approved-m2bbuild-r9) passed 361 tests with zero failures and zero skips. The corrected `DATA-REPO-REPORTS` case passed in 66 ms. The builder ran the suite once and made no fixes.

The coordinator verified the opening baseline at `2026-12-15T15:06:44.1944428Z` and recorded `APPROVE M2b.BUILD r9`. At `15:07:38.3182269Z`, removing the exact approval insertion in memory reproduced the opening progress hash. The coordinator relayed approval and the replacement progress hash to `restaurant_builder`.

| Builder action on 2026-12-15 | UTC start–finish | Exit |
|---|---|---:|
| Handoff inventory, hashes and diff | 15:08:10.2673948–15:08:10.8263761 | 0 |
| Seven process settings and two local directories | 15:08:22.1735510–15:08:22.2304233 | 0 |
| Full `dotnet test --no-restore` with detailed console output | 15:08:22.2304233–15:08:26.1110148 | 0 |
| Ledger IDs and manifest trait for in-memory comparison | 15:08:44.6590102–15:08:44.8124720 | 0 |
| Closing inventory, hashes and diff | 15:08:48.0748333–15:08:48.7088436 | 0 |

**Local evidence.** The four project DLLs were `APIHandler.dll`, `ReportSender.dll`, `ReportsHandler.dll` and `Restaurant.Tests.dll` under their respective `bin/Debug/net10.0/` directories. The build finished in 3.6 seconds with zero compiler warnings or errors. The xUnit VSTest adapter `2.5.3.1+6b60a9e56a` ran on 64-bit .NET `10.0.15`. VSTest reported 1.6718 seconds and the known user-private temporary-directory fallback notice. The terminal test summary reported 1.9 seconds. There were no certificate or PATH messages.

| Local tests | Expected | Passed | Coverage |
|---|---:|---:|---|
| Existing suite | 273 | 273 | 227 ApiContract, 24 RouteDispatch, 17 WireContract, 3 ApiHandler, 1 ReportsHandler and 1 ReportSender |
| Storage manifest | 28 | 28 | 1 set, 13 tables and 14 indexes |
| Storage mappings | 47 | 47 | 13 record mappings, 25 numeric codes and 9 variants |
| Repository interfaces | 13 | 13 | All 13 repository contracts, including both report periods |

The [local DATA ledger](acceptance-ledger.md#m2b--storage-declarations-and-mappings) records each of the 88 passes. The detailed output identified 87 cases by ID argument. The passing `ManifestContainsExactlyThePhysicalTablesAndTheirIndexes` method carried the `DATA-MANIFEST-SET` trait. Each ledger ID matched once. No IDs were missing, extra or duplicated.

The local cases used fresh synthetic fixtures and recorders, the baseline clock at `2030-01-07T10:00:00Z` and feedback at `2030-01-10T13:31:00Z` and one second later. The [report case](../service/tests/Restaurant.Tests/StorageRepositoryTests.cs#L451) checked worker load and save for W at midnight UTC on January 10, 2030. With the clock at `2030-01-11T08:00:00Z`, all four scans continued through an empty middle page and excluded outside dates. These are assertions within one passing local case.

| Inclusive UTC period | Weekly, strongly consistent | Manual, filtered to L |
|---|---|---|
| January 4–11, 2030 | W/L and V/M | W/L only |
| December 27, 2029–January 3, 2030 | W/L and V/M | W/L only |

**Actual changes.** The builder changed no authored files, created no new evidence files and reported no discrepancies. The coordinator edited only `docs/build-progress.md` and `docs/acceptance-ledger.md`. The progress SHA-256 through builder close was `9F367005C1351742066A16BBE847ACE591032D344FE5B2116B9FFF1DA0CC69EA`. Both manifests, the builder definition, the ledger and both storage test hashes matched the [opening values](#approved-m2bbuild-r9) through builder close. Locks, restored assets and r8 logs stayed unchanged.

At `15:09:29.3498404Z` the coordinator confirmed the closing inventory and approval insertion. HEAD remained `2abc19f02fbc7a2896e330b46bc4cfbdcce8ccf8` with the same seven unstaged and four untracked paths and zero staged paths. The whitespace check passed with LF-to-CRLF notices for both documents and both storage test edits.

The coordinator appended r9 evidence to all 88 local rows alongside [BUILD r8](#m2bbuild-r8) and changed the local result for `DATA-REPO-REPORTS` from Failed to Passed. At `15:09:49.3196405Z`, reversing those edits in memory reproduced the opening ledger hash. Definitions, deployed results and M2a stayed unchanged. The updated ledger SHA-256 was `B540359E90D2B03E53470501588A833C860FE2195741A5EEA17D070E6E504FEF`. The updated 49-input hash was `CCC6CCFCABBCC277AD2CFF56FB03DC84C5C073B6A289081FF7A01E2BD5804A0D`. The 48 fixed inputs matched the opening hash.

Independent M2b.REVIEW r1 remains pending. M7b and M7d own verification of live cross-year filtering.

### M2b.TEST-REVIEW r3

**Passed with no findings.** The [approved independent review](#approved-m2btest-review-r3) confirmed the [TEST r5](#m2btest-r5) change. The filtered replay passed 13 distinct repository cases with zero failures or skips.

The coordinator verified the opening baseline at `2026-12-15T14:55:21.2680577Z` and recorded `APPROVE M2b.TEST-REVIEW r3`. At `14:56:13.6382001Z`, removing the exact approval insertion in memory reproduced the opening progress hash. The coordinator relayed approval and the replacement progress hash to `restaurant_reviewer`.

| Reviewer check on 2026-12-15 | UTC start–finish | Exit |
|---|---|---:|
| Handoff inventory, hashes and diff | 14:56:31.5174697–14:56:32.0132400 | 0 |
| Approval, r8 evidence, test, fixture, mapping, binding and contract inspection | 14:56:39.5385510–14:56:59.6307604 | 0 |
| Seven process settings and two local directories | 14:57:11.7089061–14:57:11.7315213 | 0 |
| One filtered `dotnet test --no-restore` | 14:57:11.7315213–14:57:15.0021805 | 0 |
| Closing inventory, hashes and diff | 14:57:18.7711292–14:57:19.5855419 | 0 |

**Inspection.** The [report case](../service/tests/Restaurant.Tests/StorageRepositoryTests.cs#L451) checks the three report table bindings and worker load and save for W on `2030-01-10T00:00:00Z`. With the clock at `2030-01-11T08:00:00Z`, the test verifies both mapped endpoint records against independent fixtures. On every page the recorder checks both public `StorageMappings.Timestamp` bounds against the fixture SDK encoding. It compares UTC instants inclusively. Dropping the upper bound’s `.999` still includes the final midnight and excludes the next midnight for these daily records.

`Call`, `ReadPages` and `CheckRows` verify typed arguments, defaults, cursors, page counts, result counts and row values. Each scan starts with a fresh cursor, follows both continuation keys across an empty middle page and excludes both outside rows. The four observations below come from the assertions exercised by the single passing `DATA-REPO-REPORTS` case.

| Inclusive UTC period | Weekly, strong consistency on all three pages, no location filter | Manual, L on all three pages |
|---|---|---|
| January 4–11, 2030 | W/L and V/M | W/L only |
| December 27, 2029–January 3, 2030 | W/L and V/M | W/L only |

**Runner evidence.** The output listed the four project DLLs under `bin/Debug/net10.0/` and zero compiler warnings or errors. VSTest reported 1.0906 seconds and the expected temporary-directory fallback notice.

| Passed case | ms |
|---|---:|
| `DATA-REPO-GUEST-SESSIONS` | 92 |
| `DATA-REPO-PROFILE-IMAGES` | 2 |
| `DATA-REPO-TABLES` | 7 |
| `DATA-REPO-GROUP-RESERVATIONS` | 33 |
| `DATA-REPO-NOTIFICATIONS` | 11 |
| `DATA-REPO-REPORTS` | 35 |
| `DATA-REPO-LOCATIONS` | 8 |
| `DATA-REPO-DISHES` | 16 |
| `DATA-REPO-WAITERS` | 6 |
| `DATA-REPO-REPORTS-HISTORY` | 20 |
| `DATA-REPO-ORDERS` | 7 |
| `DATA-REPO-FEEDBACK` | 29 |
| `DATA-REPO-RESERVATIONS` | 37 |

**Actual changes.** The reviewer changed no authored paths. The coordinator edited only `docs/build-progress.md` for approval and results. The reviewer reported no discrepancies. The progress SHA-256 through handoff and reviewer close was `5349E56CCBAD102C3BE195ABA569144316D9CEF6BC62524512768606656D004C`. Both manifest hashes, both test hashes and the reviewer definition hash matched the [opening values](#approved-m2btest-review-r3). Locks, restored assets, r8 evidence and the ledger stayed unchanged.

At `14:57:52.5130623Z` the coordinator confirmed the closing inventory and approval insertion. HEAD remained `2abc19f02fbc7a2896e330b46bc4cfbdcce8ccf8`. Git showed the same seven unstaged and four untracked paths, with zero staged paths. The whitespace check passed with LF-to-CRLF notices for the ledger, progress log and both storage test files. [BUILD r8](#m2bbuild-r8) remains the last full-suite result with 360 passes and one failure. A full BUILD retry requires separate approval. M7b and M7d retain verification of live cross-year filtering.

### M2b.TEST r5

**Filtered run passed.** The [approved test correction](#approved-m2btest-r5) passed 13 distinct repository cases with zero failures and zero skips. `DATA-REPO-REPORTS` passed both weekly periods and both manual periods. [BUILD r8](#m2bbuild-r8) remains the last full-suite result with 360 passes and one failure.

The coordinator verified the baseline at `2026-12-15T14:42:22.8002136Z`. The first approval patch omitted a blank line from its context. Validation failed before any write and the opening progress hash still matched. The coordinator corrected the patch context and recorded `APPROVE M2b.TEST r5`. At `14:44:13.9589413Z`, removing the exact insertion in memory reproduced the opening hash. The coordinator relayed approval with the replacement progress hash below.

| Author check on 2026-12-15 | UTC start–finish | Exit |
|---|---|---:|
| Handoff inventory and diff | 14:44:41.1546755–14:44:41.6108479 | 0 |
| Seven process settings and both local directories | 14:45:04.3008839–14:45:04.3511050 | 0 |
| One filtered `dotnet test --no-restore` | 14:45:04.3511050–14:45:10.8883756 | 0 |
| Closing inventory and diff | 14:45:18.0136310–14:45:18.4838881 | 0 |

All four project DLL paths appeared under `bin/Debug/net10.0/`. No compiler warnings or errors appeared. VSTest used a user-private temporary directory because `VSTEST_ARTIFACTS_DIRECTORY` was unset. The runner reported 1.1492 seconds.

| Passed case | ms |
|---|---:|
| `DATA-REPO-GUEST-SESSIONS` | 92 |
| `DATA-REPO-PROFILE-IMAGES` | 3 |
| `DATA-REPO-TABLES` | 9 |
| `DATA-REPO-GROUP-RESERVATIONS` | 28 |
| `DATA-REPO-NOTIFICATIONS` | 10 |
| `DATA-REPO-REPORTS` | 38 |
| `DATA-REPO-LOCATIONS` | 5 |
| `DATA-REPO-DISHES` | 16 |
| `DATA-REPO-WAITERS` | 5 |
| `DATA-REPO-REPORTS-HISTORY` | 18 |
| `DATA-REPO-ORDERS` | 5 |
| `DATA-REPO-FEEDBACK` | 23 |
| `DATA-REPO-RESERVATIONS` | 23 |

**Report observations.** The worker load and save passed for W on D at midnight UTC. The [recorder](../service/tests/Restaurant.Tests/StorageRepositoryTests.cs#L465) verified both mapped endpoint records. It supplied bounds from `StorageMappings.Timestamp`, compared each received bound to `StorageFixture.Timestamp` and tested inclusive UTC membership. With the clock at `2030-01-11T08:00:00Z`, all four scans started with fresh cursors, checked bounds on all three pages, continued through the empty page and excluded both outside rows.

| Inclusive UTC period | Weekly, strong consistency on every page, all locations | Manual, L on every page |
|---|---|---|
| January 4–11, 2030 | W/L and V/M | W/L only |
| December 27, 2029–January 3, 2030 | W/L and V/M | W/L only |

**Actual changes.** The author edited only `service/tests/Restaurant.Tests/StorageRepositoryTests.cs` (+24/−5). The coordinator edited only `docs/build-progress.md` for approval and results. The author ran the approved command once with no discrepancies. The ledger, r8 evidence, production files and locks stayed unchanged.

| Input at author close | SHA-256 |
|---|---|
| `StorageRepositoryTests.cs` | `95D41A4228F8EFB3A81052E402B26A31CF744241964964C2059F622E3BB31764` |
| 49 inputs | `FF9924BD148D27F8F15A7050C4999C40FC894E9A0270143CFC88973A7AF6D9E8` |
| 48 fixed inputs | `547F88352FD172B7EC27A03FCCDAFAF32E2ECF77AEE8543A30904B2E65D23752` |
| `docs/build-progress.md` through handoff and author close | `6AA7DA3A828C30B0F605A2F4F26D73E587FBBA82583F54AD41F0D23FC6884588` |
| `StorageMappingTests.cs` | `B73C735DBC454BA6B428B8D7630C3EFEBE23E54834113462D57BF04A01F8E5E7` |

At `14:45:47.8008511Z` the coordinator confirmed the closing inventory. HEAD remained `2abc19f02fbc7a2896e330b46bc4cfbdcce8ccf8`. Git reported seven unstaged paths, four untracked paths and zero staged paths. The only new dirty path was the approved test file. The progress diff matched the handoff. The whitespace check passed with LF-to-CRLF notices for the ledger, progress log and both storage test files above. Independent test review and the full BUILD retry remain pending. M7b and M7d still need evidence for live filtering across New Year.

### M2b.TEST r4

**Diagnostic passed.** The [approved probe](#approved-m2btest-r4) reproduced the exclusion of both endpoints for the previous weekly period in `DATA-REPO-REPORTS`. The [BUILD r8 result](#m2bbuild-r8) remains 360 passes, one failure and zero skips. Neither manual period ran.

The coordinator verified the opening baseline at `2026-12-15T13:36:03.4576679Z` and recorded `APPROVE M2b.TEST r4`. The first in-memory comparison removed an extra pre-existing blank line and exited 1. At `13:37:13.4509817Z`, removing exactly the 75 added lines in memory reproduced the opening hash. The file stayed unchanged during verification. The coordinator relayed the approval with replacement progress SHA-256 `ADE878C1234DD69E1A54CD95F99D6A076C3AD79320FDC481AE1AF4A2D75741C0`.

| Author check on 2026-12-15 | UTC start–finish | Exit |
|---|---|---:|
| Handoff | 13:37:49.8006613–13:37:50.2799432 | 0 |
| Seven process-local settings | 13:38:10.3536188–13:38:10.4004285 | 0 |
| One local F# Interactive probe | 13:38:10.4004285–13:38:12.1850931 | 0 |
| Closing inventory | 13:38:16.3891778–13:38:16.8662604 | 0 |

With the clock fixed at `2030-01-11T08:00:00Z`, the [fixture conversion](../service/tests/Restaurant.Tests/StorageMappingTests.cs#L360) and [recorder predicate](../service/tests/Restaurant.Tests/StorageRepositoryTests.cs#L485) produced the following output in isolation.

```text
runtime=10.0.15 culture=ru-RU
lower="12/27/2029 00:00:00" upper="01/03/2030 23:59:59" lowerVsUpper=1
W/L encoded="12/27/2029 00:00:00" vsLower=0 vsUpper=1 included=false
V/M encoded="01/03/2030 00:00:00" vsLower=-1 vsUpper=-2 included=false
0
```

The [plan](plans/M2b.md#interfaces-and-consumers) includes both UTC midnights. The SDK returned month-first text. Under ordinal comparison, `12/27/2029` sorts after `01/03/2030`, leaving an empty interval. W equals the lower bound but exceeds the upper bound. V falls below the lower bound. The encoded upper bound also omits the input's `.999` milliseconds. The probe does not establish the r8 process's culture or the behavior of a production scan.

At `13:38:37.5153237Z` the coordinator confirmed the closing inventory. HEAD, the 22- and 29-input hashes, the replacement progress hash, six unstaged paths, four untracked paths and zero staged paths matched at handoff and close. Git passed the whitespace check with LF-to-CRLF notices for the ledger, progress log and `StorageMappingTests.cs`. Only the coordinator edited `docs/build-progress.md` for approval and results. The author changed zero paths. No build, test replay, fix, ledger change, external action or review occurred.

### M2b.TEST r3

**Read-only investigation completed.** The [approved investigation](#approved-m2btest-r3) located the row filter in the test recorder. The exact encoding cause remains unverified. `DATA-REPO-REPORTS` still has the [M2b.BUILD r8](#m2bbuild-r8) result of zero rows against two expected. The saved suite exited 1 with 360 passes, one failure and zero skips. Neither manual period ran.

The coordinator verified the opening baseline at `2026-12-15T13:27:09.6693202Z`. Removing the approval entry in memory reproduced the opening progress hash at `13:27:58.2358098Z`. The coordinator relayed `APPROVE M2b.TEST r3` with replacement progress SHA-256 `5AD8657CE80404191D279942E5290653F1E0C07A32C0F6B188D9543E07366FBA`.

| Author check on 2026-12-15 | UTC start–finish | Exit | Observation |
|---|---|---:|---|
| Handoff | 13:28:19.4183427–13:28:19.8407946 | 0 | HEAD, inventory, fixed inputs, replacement progress hash and diff matched. |
| Saved failure and contract | 13:28:30.0152084–13:28:33.1073748 | 0 | `service/obj/m2b-r8/suite.err` identified the case. `suite.out` lines 225–231 and 237–246 recorded the counts and stack through `StorageRepositoryTests.cs` lines 298, 491, 460 and 114. |
| Source inspection | 13:28:40.6730773–13:28:42.5817325 | 0 | Traced the clock, endpoints, pages, filters and timestamp conversions. The logs contain no encoded timestamps or ordinal comparison results. |
| Closing checks | 13:29:16.2326976–13:29:16.6982930 | 0 | Handoff inputs and inventory matched. The author changed no files. |

**Case findings.** The [plan](plans/M2b.md#L78) and [ledger](acceptance-ledger.md#L296) require both endpoints in each weekly period. The [fixture](../service/tests/Restaurant.Tests/StorageRepositoryTests.cs#L455) computes the correct periods from `2030-01-11T08:00:00Z`. January 4–11 passed. The previous period places W at L at `2029-12-27T00:00:00Z` and V at M at `2030-01-03T00:00:00Z`. Its upper bound is `2030-01-03T23:59:59.999Z`.

The [page checks](../service/tests/Restaurant.Tests/StorageRepositoryTests.cs#L303) and [scan loop](../service/tests/Restaurant.Tests/StorageRepositoryTests.cs#L473) start each scan with a fresh cursor and follow three pages through an empty page. The weekly path requires strong consistency and bypasses the location filter. The failure occurred at `CheckRows` after the page checks. The [repository interface](../service/dnapp/lambdas/api-handler/Storage/RepositoryContracts.cs#L158) declares the scan. The synthetic recorder selects the rows. No production scan ran.

The [recorder](../service/tests/Restaurant.Tests/StorageRepositoryTests.cs#L485) compares each timestamp against both bounds with `string.CompareOrdinal`. The [fixture encoder](../service/tests/Restaurant.Tests/StorageMappingTests.cs#L359) converts UTC `DateTime` through `DynamoDBEntry` and `AsString()`. The [report key mapping](../service/dnapp/lambdas/api-handler/Storage/StorageMappings.cs#L193) also uses the SDK conversion. W and the lower bound represent the same instant. If conversion is stable, W compares equal to the lower bound. Its exclusion then implies that the lower bound sorts after the upper bound as text, leaving an empty interval. The encoded values and comparison results are needed to confirm that inference.

The coordinator matched the author’s closing inventory at `13:29:38.4475306Z`. HEAD, the 22 fixed inputs, six unstaged edits, four untracked additions and zero staged paths matched the approved baseline. Git passed the whitespace check with LF-to-CRLF notices for the ledger, progress log and `StorageMappingTests.cs`. Only the coordinator edited `docs/build-progress.md` for approval and results. No builds, tests, downloads, generated files, external actions, fixes or independent reviews occurred. BUILD remains blocked pending separately approved work.

### M2b.BUILD r8

**Blocked at DATA-REPO-REPORTS.** The full local suite returned 360 passes, one failure and zero skips. The builder stopped at exit 1 without a fix or retry. Independent review remains pending.

The coordinator verified the [approval entry](#approved-m2bbuild-r8) at `2026-12-15T13:03:16.6839929Z` and relayed `APPROVE M2b.BUILD r8` with the replacement progress hash. The builder verified the handoff at `13:03:43.2197408Z`. The inventory and diff checks exited 0. The builder checked all seven process-local values before each launch. Each command ran once under ordinary sandbox permissions on 2026-12-15.

| Local command | Request UTC | PID | Start UTC | Exit UTC | Code | Observation |
|---|---|---:|---|---|---:|---|
| Test lock refresh | 13:04:12.1862243 | 12868 | 13:04:12.2031217 | 13:04:15.7368513 | 0 | Restore took 1.05 seconds. NuGet placed the two AWSSDK keys before Amazon in `apihandler.dependencies`. Only the order differed from the sample. Both transitive records, versions, content hashes and the Core constraint matched. |
| Locked solution restore | 13:08:20.9544521 | 18240 | 13:08:20.9703630 | 13:08:22.5045216 | 0 | All four projects restored from the local source. |
| Nonincremental build | 13:08:29.6633427 | 21992 | 13:08:29.6839255 | 13:08:36.7648436 | 0 | Four projects built in 6.78 seconds with zero warnings and zero errors. |
| Manifest probe | 13:08:43.6741672 | 10284 | 13:08:43.6990454 | 13:08:46.2675560 | 0 | `DATA-MANIFEST-SET` passed in 31 ms. |
| Full suite | 13:09:01.3483347 | 13832 | 13:09:01.3695051 | 13:09:03.6454669 | 1 | Of 361 expected passes, 273 existing tests and 87 DATA cases passed. `DATA-REPO-REPORTS` failed. |

Both test runs reported the known VSTest fallback to a user-private temporary directory because `VSTEST_ARTIFACTS_DIRECTORY` was unset. No certificate or PATH messages appeared. The r7 certificate-store observation remains unverified. The builder did not query or change certificate trust. No request timed out or required a second launch.

**Case evidence.** The [local DATA ledger](acceptance-ledger.md#m2b--storage-declarations-and-mappings) records all 88 distinct observations by ID. The suite identified 87 rows by argument and the manifest set by its test method and trait. The separate probe adds no case to the total. The 28 manifest cases, all 47 mapping cases and 12 of 13 repository cases passed. Fixtures used fresh records and recorders, the baseline UTC clock at `2030-01-07T10:00:00Z`, RF feedback at `2030-01-10T13:31:00Z` and one second later, and reports at `2030-01-11T08:00:00Z`.

The current weekly scan for January 4–11, 2030 passed. For December 27, 2029 through January 3, 2030, the recorder returned zero rows where the test expected the first and last rows for W at L and V at M. The [test stack](../service/tests/Restaurant.Tests/StorageRepositoryTests.cs#L298) runs through lines 298, 491, 460 and 114. The recorder compares timestamp strings ordinally at lines 485–488. The cause is unverified. Execution stopped before the two manual location scans, which remain pending.

| Actual change or evidence | SHA-256 |
|---|---|
| Regenerated `service/tests/Restaurant.Tests/packages.lock.json` | `00432D970FCAE5AB047850535317B68323D740E9471636CF4D8A8FF6B105136E` |
| Added `service/deployment_resources.json` | `C16C0DC564B29066C565B185961FB112F25C87B4ED0B26FED25B630FFBDCBE29` |
| Added `service/dnapp/lambdas/api-handler/Storage/Entities.cs` | `348F960076EB6205D11ED1CA607D313223630AD935E626EEE9DBD54347718C23` |
| Added `service/dnapp/lambdas/api-handler/Storage/StorageMappings.cs` | `539A8774A5DE959C1209DAA364516F188E9A0AE59B78EEAF327AF6662E1DE1E4` |
| Added `service/dnapp/lambdas/api-handler/Storage/RepositoryContracts.cs` | `4F29A08DFB2D42662CB89BAB01F8A1585724340053E4C3FE66F19920B62AD740` |
| Coordinator edit to `docs/build-progress.md` before this result | `9D2BD8EC72968C7E022D906D78037996F8DB886DA179E3D322B6C93B71CF446A` |
| Coordinator edit to `docs/acceptance-ledger.md` after builder close | `7B8C6F8F0B2F61E4427C42B124A8153B0A97F9D5C7BA4139C4D7AF68450244B3` |
| Ignored `service/obj/m2b-r8/suite.out` | `2FC8E71EB8A891BD6377E7DC98AC672C0C973EEB90B00A5514CCB24A694FC286` |
| Ignored `service/obj/m2b-r8/suite.err` | `57613AB09404139DF58B56F1C6FF8F0334CB4F4448F5A45CAE7593BA73CC94F0` |
| Ignored `service/obj/m2b-r8/suite.status` | `98FBF0F4F9D5B04D3183BD0AA94302FA54CA790197131C303AC30B2327CF1840` |

Ignored outputs include the isolated CLI home, packages and five sets of command logs in `service/obj/m2b-r8/`, project `obj/` and `bin/Debug/net10.0/` outputs and temporary runner artifacts. The builder's closing checks exited 0 at `13:09:24.8854158Z`. The coordinator matched the inventory at `13:09:45.1324626Z`. HEAD remained `2abc19f02fbc7a2896e330b46bc4cfbdcce8ccf8` with five unstaged paths, four untracked additions and no staged paths at builder close. The revised 37-input hash was `4A0C671FDD05A60476084CD055BC0062F41762CC7876C76DF87C3FE563B46FD5`. The 36 fixed inputs, 29 cached archives and r7 logs matched the opening hashes. The whitespace check passed with LF-to-CRLF notices for the existing progress and test edits.

The coordinator then updated only the local DATA results and evidence links in the ledger. Reversing those fields in memory reproduced its opening SHA-256. Case definitions, deployed results and M2a stayed unchanged. The coordinator recorded the result here and preserved earlier attempts.

### M2b.BUILD r7

**Blocked after API lock verification.** The coordinator verified the [approval entry](#approved-m2bbuild-r7) at `2026-12-15T12:51:16.8811860Z` and relayed `APPROVE M2b.BUILD r7` with the replacement progress hash. The builder verified the handoff at `2026-12-15T12:51:51.2314363Z`. The inventory and diff group exited 0.

| Local check | Observed result |
|---|---|
| Prior restore check | At `12:51:57.7314299Z` on 2026-12-15, `Get-Process` exited 0. The only running .NET process predated r1 approval. No candidates remained. The builder needed no CIM query or elevation. Earlier exits remain unknown. |
| Locked API restore | The builder submitted the approved local-source command once. The request was logged at `12:52:23.9260121Z`. PID `24988` started at `12:52:23.9517118Z` and exited 0 at `12:52:26.5184178Z`. The API project, API lock and test lock retained their opening hashes. No interruption or retry occurred. |
| Unexpected SDK output | The .NET SDK 10.0.404 first-run message in `api.err` reported installing an ASP.NET Core HTTPS development certificate. This effect was outside the listed outputs. The builder stopped before refreshing the test lock. No one queried the certificate store, requested trust or removed a certificate during r7. The actual store change remains unverified. |
| Other SDK output | `api.out` reported that the SDK could not add the isolated `home/.dotnet/tools` directory to PATH. It reported restoring `APIHandler.csproj` in 1.01 seconds. |
| Remaining checks | The test lock refresh, four production additions, solution restore, build, probe and suite did not run. Zero tests ran. All [88 DATA observations](acceptance-ledger.md#m2b--storage-declarations-and-mappings) remain pending, comprising 28 manifest, 47 mapping and 13 repository cases. The ledger is unchanged. |

The ignored `service/obj/m2b-r7/` directory contains `home/`, `packages/` and the three files below. The ignored `service/dnapp/lambdas/api-handler/obj/project.assets.json` references the isolated package directory.

| Evidence or input | Closing SHA-256 |
|---|---|
| `api.status` | `00AA04146019747FDBC5906573A23FDAA72BC428AE06D3FA8F1C6AF8003C4824` |
| `api.out` | `6E72A8C34424DAEA2BA42BE611E989B7150A000DD3E6B5D04417D3B1D2285743` |
| `api.err` | `7481DCD3C3CCC43EF2F323EA1478A828C651FC4AAD4AF5B0D1A13302740FB9D1` |
| `docs/build-progress.md` before this result | `5BC2F261542781B781B6EA78B97DF923C7BF5A910F84CFE71B0B8CACBD84BEF6` |
| `service/dnapp/lambdas/api-handler/APIHandler.csproj` | `89F7971B0BB2DD3FCB570601A5DF78B2BF5412CD338562D57DAFFE1E46E2F60C` |
| `service/dnapp/lambdas/api-handler/packages.lock.json` | `EF8978D83DE948C5D01100A0764EBD07EC0BB808298348A6802B37046C1695FF` |
| `service/tests/Restaurant.Tests/packages.lock.json` | `15D269B7EA396ADCF0272ACD1323C244CC8818A87553B83E3E03A1356F50541A` |
| `docs/acceptance-ledger.md` | `4BACB407BEEDC7B72828F3BD155214B2BEE0DF207E23482AEC86567EA54B520F` |

The builder's closing checks exited 0 at `2026-12-15T12:52:45.0762310Z`. The coordinator confirmed the inventory at `12:52:51.3512587Z` and the cached archives at `12:53:01.8406436Z`. The 37-input, 36-fixed-input and 29-archive hashes matched the opening values. HEAD remained `2abc19f02fbc7a2896e330b46bc4cfbdcce8ccf8` with the same four unstaged paths and no staged or untracked paths. The whitespace and diff checks exited 0 with LF-to-CRLF notices for the existing progress and test edits.

Only the coordinator edited `docs/build-progress.md` for approval and results. The builder changed no tracked files. The manifest and API `Storage/` remain absent.

### M2b.BUILD r6

**Blocked before the first restore.** The coordinator verified the [approval entry](#approved-m2bbuild-r6) at `2026-12-15T12:43:10.6137071Z` and relayed `APPROVE M2b.BUILD r6` with the replacement progress hash. The builder verified the handoff at `2026-12-15T12:43:31.4236065Z`. The inventory and diff group exited 0.

| Local check | Observed result |
|---|---|
| Coordinator opening inventory | All 29 cached archives matched their SHA-512 sidecars. The metadata content hashes matched the four locks. |
| Builder check for a previous API restore | `Get-Process -Name dotnet -ErrorAction SilentlyContinue` found running processes. Windows denied access to `Get-CimInstance Win32_Process -Filter "Name='dotnet.exe'"` with HRESULT `0x80041003`. The command group exited 1. Whether any process was an earlier API restore remains unknown. |
| Builder execution | The builder stopped before its archive recheck, directory creation or launch. No process was started or stopped by r6. There was no retry. No r6 output files, package downloads or cache changes were reported. |
| Local verification | API lock verification, test lock refresh, production additions, solution restore, build, probe and suite remain pending. Zero tests ran. All [88 DATA observations](acceptance-ledger.md#m2b--storage-declarations-and-mappings) remain pending, comprising 28 manifest, 47 mapping and 13 repository cases. The ledger is unchanged. |

The builder's closing inventory passed at `2026-12-15T12:43:58.8201882Z`. The coordinator confirmed the same inventory at `2026-12-15T12:44:00.8802441Z`. HEAD remained `2abc19f02fbc7a2896e330b46bc4cfbdcce8ccf8` with the four opening unstaged paths and zero staged or untracked paths. The whitespace and diff checks exited 0. Git issued LF-to-CRLF notices for the existing progress and test edits.

| Closing input | SHA-256 |
|---|---|
| All 37 inputs | `28C19F41B1AB1D62203D9FB37C07B01E1E64BEE91FA0303D56F20D00727B2617` |
| 36 fixed inputs | `DEE7043AD2FE9457440DD9E6B818E93EF6A40D05B132F2CBEBB59DF91C86E565` |
| `docs/build-progress.md` before this result | `B38366C86576F2E21E9426412660F638413034C629332FE51BC14FE7C104DDAF` |
| `service/tests/Restaurant.Tests/packages.lock.json` | `15D269B7EA396ADCF0272ACD1323C244CC8818A87553B83E3E03A1356F50541A` |
| `docs/acceptance-ledger.md` | `4BACB407BEEDC7B72828F3BD155214B2BEE0DF207E23482AEC86567EA54B520F` |

Only the coordinator edited `docs/build-progress.md` for approval and results. The API project, all four locks and reviewed tests retained their opening hashes. The manifest, API `Storage/` and `service/obj/m2b-r6/` remain absent.

### M2b.BUILD r5

**Blocked at the locked API restore request.** The coordinator verified the [approval entry](#approved-m2bbuild-r5) at `2026-12-15T12:30:08.7975167Z` and relayed `APPROVE M2b.BUILD r5` with the replacement progress hash. The builder reported a matching handoff at `2026-12-15T12:30:26.8954378Z` and exit 0 for the inventory and diff group. Git issued LF-to-CRLF notices for the existing progress and test edits.

```powershell
dotnet restore service/dnapp/lambdas/api-handler/APIHandler.csproj --locked-mode --force --no-dependencies
```

| UTC on 2026-12-15 | Coordinator observation |
|---|---|
| 12:30:29.578 | The builder marked the start of the request. |
| 12:30:37.799 | The coordinator recorded receipt of the marker and started the 180-second wait. |
| 12:31:37.821 and 12:32:37.806 | At 60 and 120 seconds the builder was running. No dispatch timestamp, cell ID, session ID, output or exit code had arrived. |
| 12:33:37.813 | After 180.014 seconds of waiting, the coordinator interrupted the blocked builder and confirmed its status as interrupted. |

No cell or terminal session was available to the coordinator for cancellation. The builder interruption leaves submission, permission, process startup, termination, duration, exit, warnings, downloads and cache effects unknown. No retry occurred.

At `2026-12-15T12:33:52.2023363Z` the coordinator verified HEAD `2abc19f02fbc7a2896e330b46bc4cfbdcce8ccf8` and the same four unstaged paths, with zero staged or untracked paths. The inventory, whitespace and diff checks exited 0 with the same line-ending notices. The API project, API lock, both job locks and reviewed test edit retained their opening hashes.

| Input | Closing SHA-256 |
|---|---|
| All 37 inputs | `28C19F41B1AB1D62203D9FB37C07B01E1E64BEE91FA0303D56F20D00727B2617` |
| 36 fixed inputs | `DEE7043AD2FE9457440DD9E6B818E93EF6A40D05B132F2CBEBB59DF91C86E565` |
| `docs/build-progress.md` before this result | `03BE02B60AB6BA418A2B9C53A3D4687F712842647FC65FD5DE09AE4579733806` |
| `service/tests/Restaurant.Tests/packages.lock.json` | `15D269B7EA396ADCF0272ACD1323C244CC8818A87553B83E3E03A1356F50541A` |
| `docs/acceptance-ledger.md` | `4BACB407BEEDC7B72828F3BD155214B2BEE0DF207E23482AEC86567EA54B520F` |

Only the coordinator edited `docs/build-progress.md` for approval and results. The test lock was unchanged. The manifest and three storage files remain absent. The solution restore, build, probe and suite were unreached. Zero tests ran. All [88 DATA observations](acceptance-ledger.md#m2b--storage-declarations-and-mappings) remain pending, comprising 28 manifest, 47 mapping and 13 repository cases. The ledger remains unchanged.

### M2b.BUILD r4

**Blocked at the locked API restore step.** The coordinator verified the [approval entry](#approved-m2bbuild-r4) at `2026-12-15T12:18:13.0737860Z` and relayed `APPROVE M2b.BUILD r4` with the replacement progress hash. The builder reported a matching handoff at `2026-12-15T12:18:35.6817796Z` and exit 0 for the inventory and diff command group.

The builder announced that it was preparing to yield the outer cell before requesting permission for the following command.

```powershell
dotnet restore service/dnapp/lambdas/api-handler/APIHandler.csproj --locked-mode --force --no-dependencies
```

The coordinator received no dispatch timestamp, pollable cell ID, session ID, restore output or exit code. The preparation notice gave no evidence of submission. The coordinator could not time the 60- and 120-second checks or establish the 180-second limit. The developer chose “Interrupt the builder and record r4 as blocked”. The coordinator interrupted the running builder and confirmed its status as interrupted. No automatic timeout or retry occurred. Dispatch, permission status, process startup, completion, duration, warnings, downloads and cache effects remain unknown. Interrupting the builder does not establish that a restore process stopped.

At `2026-12-15T12:24:57.2649105Z` the coordinator verified HEAD `2abc19f02fbc7a2896e330b46bc4cfbdcce8ccf8` and the same four unstaged paths as at handoff. Git showed zero staged or untracked paths. The inventory, whitespace and diff checks exited 0 with LF-to-CRLF notices for the existing progress and test edits. The API project, API lock, both job locks and reviewed test edit retained their opening hashes.

| Input | Closing SHA-256 |
|---|---|
| All 37 inputs | `28C19F41B1AB1D62203D9FB37C07B01E1E64BEE91FA0303D56F20D00727B2617` |
| 36 fixed inputs | `DEE7043AD2FE9457440DD9E6B818E93EF6A40D05B132F2CBEBB59DF91C86E565` |
| `docs/build-progress.md` before this result | `8682ADAE12698586D9BDFB2A263DB92F655AE0993388B60AA91643C06E9BFFDA` |
| `service/tests/Restaurant.Tests/packages.lock.json` | `15D269B7EA396ADCF0272ACD1323C244CC8818A87553B83E3E03A1356F50541A` |
| `docs/acceptance-ledger.md` | `4BACB407BEEDC7B72828F3BD155214B2BEE0DF207E23482AEC86567EA54B520F` |

The only r4 change was the coordinator's approval and result in `docs/build-progress.md`. The test lock was unchanged. The manifest and three storage files remain absent. The solution restore, build, probe and suite were unreached. Zero tests ran. All [88 DATA observations](acceptance-ledger.md#m2b--storage-declarations-and-mappings) remain pending, comprising 28 manifest, 47 mapping and 13 repository cases. The ledger remains unchanged.

### M2b.BUILD r3

**Blocked at the locked API restore request.** The coordinator verified the [approval entry](#approved-m2bbuild-r3) at `2026-12-15T12:07:30.8671026Z` and relayed `APPROVE M2b.BUILD r3` and the replacement progress hash. At `2026-12-15T12:07:49.9386107Z` the builder confirmed the inventory. The handoff and diff checks exited 0 with LF-to-CRLF notices for the existing progress and test edits.

The builder submitted this request once from the repository root with elevated permissions for NuGet, a terminal session and 10-second yields for both the outer cell and the command.

```powershell
dotnet restore service/dnapp/lambdas/api-handler/APIHandler.csproj --locked-mode --force --no-dependencies
```

The builder requested a start notification before submission. No notification or outer cell ID came back. The builder could not poll, send the scheduled 60- and 120-second reports or interrupt a specific process. The coordinator reported the elapsed wait to the developer using the builder's earlier announcement. The exact submission time is unavailable.

The coordinator interrupted the builder using that estimate. The tool reported `aborted by user after 178.3s`, 1.7 seconds short of the approved 180-second limit. The tool returned no session ID, command output or exit code. The interruption does not establish whether the restore started, finished or continued. Permission status, warnings, downloads and cache effects are unknown. No retry ran.

At `2026-12-15T12:11:10.8157563Z` the coordinator confirmed HEAD `2abc19f02fbc7a2896e330b46bc4cfbdcce8ccf8` and the same four unstaged paths, with no staged or untracked paths. The whitespace check passed with the same line-ending notices. The API project, API lock, both job locks and reviewed test edit retained their opening hashes.

| Input | Closing SHA-256 |
|---|---|
| All 37 inputs | `28C19F41B1AB1D62203D9FB37C07B01E1E64BEE91FA0303D56F20D00727B2617` |
| 36 fixed inputs | `DEE7043AD2FE9457440DD9E6B818E93EF6A40D05B132F2CBEBB59DF91C86E565` |
| `docs/build-progress.md` through builder close, before this result | `B7C27A94453D2DCB40B32301BF26FB97163C9F6328082F50A7FC657A4DD78AD7` |
| `service/tests/Restaurant.Tests/packages.lock.json` | `15D269B7EA396ADCF0272ACD1323C244CC8818A87553B83E3E03A1356F50541A` |
| `docs/acceptance-ledger.md` | `4BACB407BEEDC7B72828F3BD155214B2BEE0DF207E23482AEC86567EA54B520F` |

Only the coordinator edited `docs/build-progress.md` for approval and results. The builder did not refresh the test lock or add the manifest or three C# files. The locked solution restore, build, probe and suite were unreached. Zero tests ran. All [88 DATA cases](acceptance-ledger.md#m2b--storage-declarations-and-mappings) remain pending, including 28 manifest, 47 mapping and 13 repository cases. The ledger has no new observations. A retry requires its own proposal and approval.

### M2b.BUILD r2

**Blocked at the locked API restore request.** The coordinator verified the [approved entry](#approved-m2bbuild-r2) at `2026-12-15T11:53:35.2089042Z` and relayed `APPROVE M2b.BUILD r2` with the replacement progress hash. At `2026-12-15T11:53:58.9583388Z` the builder confirmed the handoff inventory. The whitespace check printed LF-to-CRLF notices for the existing progress and test edits.

The builder requested elevated execution with a 10-second initial yield.

```powershell
dotnet restore service/dnapp/lambdas/api-handler/APIHandler.csproj --locked-mode --force --no-dependencies
```

The coordinator interrupted the outstanding tool request after receiving no result or status response. The tool reported `aborted by user after 298.0s`. It returned no session ID, command output or exit code. Without a session ID the builder could neither poll at 10-second intervals nor interrupt the invocation at 180 seconds. The 298 seconds measure the tool wait. Permission status, process startup, restore completion, warnings, downloads and cache effects are unknown. No retry ran.

At `2026-12-15T11:59:16.2499017Z` the coordinator verified HEAD `2abc19f02fbc7a2896e330b46bc4cfbdcce8ccf8` and the closing inventory.

| Input | Closing SHA-256 |
|---|---|
| All 37 inputs | `28C19F41B1AB1D62203D9FB37C07B01E1E64BEE91FA0303D56F20D00727B2617` |
| 36 fixed inputs | `DEE7043AD2FE9457440DD9E6B818E93EF6A40D05B132F2CBEBB59DF91C86E565` |
| `docs/build-progress.md` through builder close, before this result | `54A2C76D6E116EC98EF59DEE86B0B324D20A2E8333288935F9545FC6C2E83419` |
| `service/tests/Restaurant.Tests/packages.lock.json` | `15D269B7EA396ADCF0272ACD1323C244CC8818A87553B83E3E03A1356F50541A` |
| `docs/acceptance-ledger.md` | `4BACB407BEEDC7B72828F3BD155214B2BEE0DF207E23482AEC86567EA54B520F` |

Git showed the same four unstaged paths and no staged or untracked paths. The whitespace check exited 0. The API project, API lock, both job locks and reviewed `StorageMappingTests.cs` matched their opening hashes. Only the coordinator edited `docs/build-progress.md` for approval and results.

The test lock refresh, manifest and three C# additions, locked solution restore, build, probe and suite were unreached. Zero tests ran. All [88 DATA cases](acceptance-ledger.md#m2b--storage-declarations-and-mappings) remain pending, including 28 manifest, 47 mapping and 13 repository cases. The ledger has no new observations. A retry requires a separate proposal and approval.

### M2b.BUILD r1

**Blocked during the API lock refresh.** The coordinator verified the [approved entry](#approved-m2bbuild-r1) at `2026-12-15T09:11:59.6109481Z` and relayed `APPROVE M2b.BUILD r1` with the replacement progress hash. The builder confirmed the handoff at `2026-12-15T09:12:22.6333126Z`. The opening and handoff inventory and diff checks exited 0.

The builder added the two approved package references and invoked the following command.

```powershell
dotnet restore service/dnapp/lambdas/api-handler/APIHandler.csproj --force-evaluate --no-dependencies
```

The coordinator interrupted the builder after more than an hour without a command result or a response to status requests. The tool reported `aborted by user after 3728.2s` when the coordinator interrupted the run. The builder received no command output or exit code. The generated API lock diff establishes the selected versions. Restore completion, warnings, downloads and cache outputs remain unverified. No retry ran.

At `2026-12-15T10:15:07.1521086Z` the coordinator verified HEAD `2abc19f02fbc7a2896e330b46bc4cfbdcce8ccf8` and the following partial result.

| Path or input | Observation | SHA-256 |
|---|---|---|
| `service/dnapp/lambdas/api-handler/APIHandler.csproj` | Added only AWSSDK.Core 4.0.101 and AWSSDK.DynamoDBv2 4.0.1.5. | `89F7971B0BB2DD3FCB570601A5DF78B2BF5412CD338562D57DAFFE1E46E2F60C` |
| `service/dnapp/lambdas/api-handler/packages.lock.json` | The diff adds the two direct dependencies at the approved versions and DynamoDBv2's Core constraint. | `EF8978D83DE948C5D01100A0764EBD07EC0BB808298348A6802B37046C1695FF` |
| `docs/build-progress.md` | Coordinator approval through the interrupted run, before this result entry. | `83CADBC62ABA1B98EC15C7B09CD924B3E40FD9978A2588F2DC474D1F49BA4629` |
| `service/tests/Restaurant.Tests/StorageMappingTests.cs` | Existing unstaged edit preserved byte for byte. | `B73C735DBC454BA6B428B8D7630C3EFEBE23E54834113462D57BF04A01F8E5E7` |
| `service/tests/Restaurant.Tests/packages.lock.json` | Unchanged. The test project refresh did not run. | `15D269B7EA396ADCF0272ACD1323C244CC8818A87553B83E3E03A1356F50541A` |
| 34 fixed inputs | Matched the opening inventory, including both job locks and the ledger. | `77E7774A288F42487E674553627577772E033AFEDF4A7A6793AC33D378AB3C14` |
| 37 inputs | Only the API project and its lock differed from opening. | `28C19F41B1AB1D62203D9FB37C07B01E1E64BEE91FA0303D56F20D00727B2617` |

Git showed four unstaged paths and no staged or untracked paths. The coordinator's whitespace check exited 0. Git printed LF-to-CRLF notices for the existing progress and test edits. The builder did not add `service/deployment_resources.json`, `Storage/Entities.cs`, `Storage/StorageMappings.cs` or `Storage/RepositoryContracts.cs`. The locked solution restore, build, manifest probe and full suite did not run. All [88 DATA cases](acceptance-ledger.md#m2b--storage-declarations-and-mappings) remain pending, including 28 manifest, 47 mapping and 13 repository cases. The ledger has no new observations. On developer request, the next step is a separate M2b.BUILD r2 proposal from `restaurant_builder`.

### M2b.TEST-REVIEW r2

The coordinator recorded `APPROVE M2b.TEST-REVIEW r2` and verified that only the approval entry changed at `2026-12-15T08:51:13.9085180Z`. The coordinator relayed approval and the replacement progress hash to `restaurant_reviewer`. The reviewer confirmed the handoff at `2026-12-15T08:51:34.0039152Z`.

**Passed with no findings.** The reviewer confirmed the [r1 correction](../service/tests/Restaurant.Tests/StorageMappingTests.cs#L462) by inspection. After checking expected decoded values, `DATA-MAP-REPORTS-HISTORY` rejects all five Sales properties when populated and `DATA-VARIANT-SALES-HISTORY` rejects all eight Service properties when populated. Both checks reject zero and empty strings. The independent raw inputs and exact encoded key comparisons remain in place.

The 88 distinct ledger IDs matched 28 manifest, 47 mapping and 13 repository tests. The reviewer completed the inspection of keys, bindings, pagination, conditional submission, notice and feedback outcomes and both inclusive report ranges. The weekly recorder requires strongly consistent reads across locations. The manual recorder keeps location L on every page.

| Check on December 15, 2026 (UTC) | Exit | Observation |
|---|---:|---|
| Handoff and inspection | 0 | The baseline matched. The reviewer found no issues in the tests or their coverage of the approved plan. |
| Locked restore, 08:52:39–08:52:40 | 0 | All four projects were up to date. No package downloads were reported. |
| Nonincremental build, 08:52:43–08:52:46 | 0 | Four projects built in 2.76 seconds with zero warnings and zero errors. |
| Filtered probe, 08:52:49–08:52:51 | 1 | One expected failure in 3 ms. `DATA-MANIFEST-SET` expected 13 tables in the missing `service/deployment_resources.json`. |
| Detailed suite, 08:52:54–08:52:57 | 1 | 361 tests in 1.9636 seconds. All 273 existing tests passed. The 88 failures had 88 distinct DATA IDs. Zero skipped. |
| Reviewer close and coordinator verification | 0 | The inventories and whitespace checks passed. Both Git diff commands printed LF-to-CRLF notices for the two edited files. |

Every failed ID and first unmet assertion matched the [author's case tables](#first-unmet-assertions-by-case-id). The missing manifest accounted for 28 failures, the missing `StorageMappings` type for 47 and the missing repository interfaces for 13. Both history tests stopped at `missing public storage type StorageMappings in APIHandler.` The new assertions have yet to run. All 88 DATA observations remain pending BUILD.

The reviewer's source diff was empty. The build reported `ReportsHandler.dll`, `ReportSender.dll`, `APIHandler.dll` and `Restaurant.Tests.dll` in the respective ignored `bin/Debug/net10.0/` directories. The coordinator edited only `docs/build-progress.md` for approval and results.

At reviewer close `2026-12-15T08:53:15.4054068Z` and coordinator verification `2026-12-15T08:53:40.7158906Z`, HEAD remained `2abc19f02fbc7a2896e330b46bc4cfbdcce8ccf8`. Only the log and `service/tests/Restaurant.Tests/StorageMappingTests.cs` had unstaged edits. No paths were staged or untracked. The manifest and API handler `Storage/` directory remained absent. All three storage tests, four locks and the reviewer definition matched the [opening inventory](#approved-m2btest-review-r2).

| Verified input | SHA-256 |
|---|---|
| 37 fixed inputs | `E7BADA15BC65F9A4ACB399B2F36FA6F5AF25771A125AB6E21BF6251F2AA5CE8C` |
| `docs/build-progress.md` from handoff through coordinator verification | `73918BE9ACBEEF150ECA9845D40583BBFEA847A98A3CFA40CACF55754E7D22DC` |

On developer request, `restaurant_builder` proposes M2b.BUILD r1. Implementation requires separate approval.

### M2b.TEST r2

The coordinator recorded `APPROVE M2b.TEST r2` and verified that only the approved entry changed at `2026-12-15T08:41:55.3127487Z`. The coordinator relayed approval and the replacement progress hash to `restaurant_tests`. The author confirmed the handoff at `2026-12-15T08:42:21.0016251Z`.

The author added 16 lines to [StorageMappingTests.cs](../service/tests/Restaurant.Tests/StorageMappingTests.cs#L465). After comparing the expected decoded values, the test rejects populated properties from the other report type, including zero and empty strings. The independent raw fixtures and encoded key checks are unchanged. The coordinator edited only `docs/build-progress.md` to record approval and results.

| Check on December 15, 2026 (UTC) | Exit | Observation |
|---|---:|---|
| Locked restore, 08:42:34–08:42:36 | 0 | All four projects were up to date. |
| Nonincremental build, 08:42:42–08:42:52 | 0 | Four projects built in 8.70 seconds with zero warnings and zero errors. |
| Filtered probe, 08:42:56–08:43:00 | 1 | Exactly one failure in 9 ms. `DATA-MANIFEST-SET` expected 13 tables in the missing `service/deployment_resources.json`. |
| Detailed suite, 08:43:05–08:43:09 | 1 | 361 tests in 2.6170 seconds. All 273 existing tests passed. The 88 failures had 88 distinct DATA IDs. Zero skipped. |
| Author handoff and close, coordinator verification | 0 | The inventories and whitespace checks passed. Both Git diff commands printed LF-to-CRLF notices for the log at handoff and both edited files at close. |

The author matched every failed ID and first unmet assertion to the [M2b.TEST r1 results](#m2btest-r1) and [case tables](#first-unmet-assertions-by-case-id). The missing manifest accounted for 28 failures. The missing public `StorageMappings` type accounted for 47. The remaining 13 cases each reported the same missing repository interface as in r1.

| Case | Added check | Observed first failure |
|---|---|---|
| `DATA-MAP-REPORTS-HISTORY` | Exclude all five Sales properties after decoding Service. | `missing public storage type StorageMappings in APIHandler.` |
| `DATA-VARIANT-SALES-HISTORY` | Exclude all eight Service properties after decoding Sales. | `missing public storage type StorageMappings in APIHandler.` |

At author close `2026-12-15T08:43:28.9648628Z` and coordinator verification `2026-12-15T08:44:00.2598095Z`, HEAD remained `2abc19f02fbc7a2896e330b46bc4cfbdcce8ccf8`. Git showed only the two approved unstaged edits and no staged or untracked paths. The service manifest and API handler `Storage/` directory remained absent. The test diff matched the approved hunk.

| Verified input | SHA-256 |
|---|---|
| `service/tests/Restaurant.Tests/StorageMappingTests.cs` | `B73C735DBC454BA6B428B8D7630C3EFEBE23E54834113462D57BF04A01F8E5E7` |
| 37 inputs after the test edit | `E7BADA15BC65F9A4ACB399B2F36FA6F5AF25771A125AB6E21BF6251F2AA5CE8C` |
| 36 unchanged inputs | `3E27D29AD83F1D9DF71532C750521BF4D305AABA1FE1F850071673EACB25443F` |
| `docs/build-progress.md` from handoff through coordinator verification | `32B2207619D6BA93B63DFD118E3E89BFC01E12F1D30C1AB97C808470447E4801` |

The results matched the approved expectations. The new assertions compiled and await the mapper implementation. All 88 DATA observations remain pending. The next step on developer request is a separate M2b.TEST-REVIEW r2 proposal for the independent recheck, remaining inspection and replay.

### M2b.TEST-REVIEW r1

The coordinator recorded `APPROVE M2b.TEST-REVIEW r1`, verified that only the approved entry changed at `2026-12-15T08:09:06.8346856Z` and relayed the approval and replacement progress hash to `restaurant_reviewer`. The reviewer confirmed the handoff at `2026-12-15T08:09:20.1559847Z`.

**Correction required for decoded report history.** [DATA-MAP-REPORTS-HISTORY](acceptance-ledger.md#L277) excludes Sales fields and [DATA-VARIANT-SALES-HISTORY](acceptance-ledger.md#L345) excludes Service fields. The [mapping checks](plans/M2b.md#L93) require field presence to match [the selected variant](plans/M2b.md#L111).

[History](../service/tests/Restaurant.Tests/StorageMappingTests.cs#L254) supplies only the selected variant's expected keys. [CheckMap](../service/tests/Restaurant.Tests/StorageMappingTests.cs#L410) compares the full encoded key set. After decoding the independent fixture, [Verify](../service/tests/Restaurant.Tests/StorageMappingTests.cs#L462) calls [CheckEntity](../service/tests/Restaurant.Tests/StorageMappingTests.cs#L316), which checks only the expected keys. A decoder could populate `WaiterEmail` on a Sales record or set `Revenue = 60` on a Service record and still pass if the expected fields were correct. The reviewer found this by inspection. No decoder ran.

The reviewer recommends checking that values unique to the other variant are absent or unset on both decoded records. Preserve the independent raw inputs and exact encoded key comparison. The correction and independent recheck each need a separate proposal and approval.

| Check | Result |
|---|---|
| Inventory and source reads | Both reviewer inventory groups, `Get-Content` and `Select-String` exited 0. The whitespace check passed. Both Git diff commands printed LF-to-CRLF notices for the progress log. |
| Case IDs | The 88 distinct ledger IDs matched 28 manifest, 47 mapping and 13 repository test IDs, with no missing or extra IDs. |
| Inspection | The reviewer inspected the manifest tests and stopped at the first finding in the mapping tests. Remaining inspection, including repository behavior, is pending. |
| Replay | Restore, build, filtered probe and full suite did not run. Zero tests ran. All 88 DATA observations remain pending. |

The reviewer closed at `2026-12-15T08:10:17.4369620Z`. The coordinator verified the same inventory at `2026-12-15T08:10:43.2291524Z`. HEAD, the 34 fixed inputs including four locks, the reviewer definition and all three untracked test hashes matched the [opening values](#approved-m2btest-review-r1). The progress SHA-256 from handoff through verification was `07763BA61693FF18FA467E4A9FA7F932D2654BBB9F273302797D39ECAD626300`. No paths were staged. The service manifest and API handler `Storage/` directory remained absent.

The reviewer changed zero paths, generated no files and downloaded nothing. Only the coordinator edited `docs/build-progress.md` to record approval and results. The source diff for this step was empty. On developer request, `restaurant_tests` proposes M2b.TEST r2.

### M2b.TEST r1

The coordinator recorded `APPROVE M2b.TEST r1` and verified the handoff at `2026-12-15T07:47:56.1666223Z`. The diff contained only the approved entry. The coordinator relayed approval and the replacement progress hash to `restaurant_tests`. The author confirmed the handoff at `2026-12-15T07:48:18.5346582Z`.

| Approved check on December 15, 2026 (UTC) | Exit | Observation |
|---|---:|---|
| Locked restore, 07:55:00–07:55:02 | 0 | All four projects were up to date. |
| Nonincremental build, 07:55:06–07:55:16 | 0 | Four projects built in 9.51 seconds with zero warnings and zero errors. |
| Filtered probe, 07:55:21–07:55:24 | 1 | One discovered test failed in 4 ms with `DATA-MANIFEST-SET expected 13 tables in service/deployment_resources.json. Manifest missing.` |
| Full suite with detailed console output, 07:55:38–07:55:41 | 1 | 361 tests in 1.6562 seconds. All 273 existing tests passed. The 88 failures had 88 distinct DATA IDs. Zero skipped. |
| Author inventory, whitespace check, progress diff and test hashes | 0 each | The tracked diff contained only the coordinator's approval entry. Both diff commands printed an LF-to-CRLF notice for the progress log. |

The author added three untracked files. The coordinator edited only `docs/build-progress.md` to record approval and results.

| Added path | SHA-256 |
|---|---|
| `service/tests/Restaurant.Tests/StorageManifestTests.cs` | `40022FEAC9D49D67E4E52D0CB6065A45853B4E28F1402AC1A034B23BBB9DE4FB` |
| `service/tests/Restaurant.Tests/StorageMappingTests.cs` | `4B6F69A7FC8D55330A477699C766FDDF9CC56BBCDD1C7AC977A3DC2EFA721255` |
| `service/tests/Restaurant.Tests/StorageRepositoryTests.cs` | `D3C7D6E7EED8D899592244E528AF8ED14AE1744A408C9B214A8C855D714F3385` |

#### First unmet assertions by case ID

The manifest was absent for `DATA-MANIFEST-SET`, the 13 table cases below and all 14 index cases. All 28 stopped at [the manifest check](../service/tests/Restaurant.Tests/StorageManifestTests.cs#L51). The 13 mapping cases, 25 numeric codes and nine variants stopped at the missing public `StorageMappings` type in [the mapping check](../service/tests/Restaurant.Tests/StorageMappingTests.cs#L282) and [public type lookup](../service/tests/Restaurant.Tests/StorageMappingTests.cs#L447). Each of the 13 repository cases stopped in `StorageFixture.PublicType` at the named missing public interface.

| Missing manifest | Missing StorageMappings | Repository case | Missing interface |
|---|---|---|---|
| `DATA-TABLE-LOCATIONS` | `DATA-MAP-LOCATIONS` | `DATA-REPO-LOCATIONS` | `ILocationRepository` |
| `DATA-TABLE-DISHES` | `DATA-MAP-DISHES` | `DATA-REPO-DISHES` | `IDishRepository` |
| `DATA-TABLE-TABLES` | `DATA-MAP-TABLES` | `DATA-REPO-TABLES` | `ITableRepository` |
| `DATA-TABLE-WAITERS` | `DATA-MAP-WAITERS` | `DATA-REPO-WAITERS` | `IWaiterRepository` |
| `DATA-TABLE-RESERVATIONS` | `DATA-MAP-RESERVATIONS` | `DATA-REPO-RESERVATIONS` | `IReservationRepository` |
| `DATA-TABLE-ORDERS` | `DATA-MAP-ORDERS` | `DATA-REPO-ORDERS` | `IOrderRepository` |
| `DATA-TABLE-GROUP-RESERVATIONS` | `DATA-MAP-GROUP-RESERVATIONS` | `DATA-REPO-GROUP-RESERVATIONS` | `IGroupReservationRepository` |
| `DATA-TABLE-GUEST-SESSIONS` | `DATA-MAP-GUEST-SESSIONS` | `DATA-REPO-GUEST-SESSIONS` | `IGuestSessionRepository` |
| `DATA-TABLE-FEEDBACK` | `DATA-MAP-FEEDBACK` | `DATA-REPO-FEEDBACK` | `IFeedbackRepository` |
| `DATA-TABLE-PROFILE-IMAGES` | `DATA-MAP-PROFILE-IMAGES` | `DATA-REPO-PROFILE-IMAGES` | `IProfileImageRepository` |
| `DATA-TABLE-NOTIFICATIONS` | `DATA-MAP-NOTIFICATIONS` | `DATA-REPO-NOTIFICATIONS` | `INotificationRepository` |
| `DATA-TABLE-REPORTS` | `DATA-MAP-REPORTS` | `DATA-REPO-REPORTS` | `IReportRepository` |
| `DATA-TABLE-REPORTS-HISTORY` | `DATA-MAP-REPORTS-HISTORY` | `DATA-REPO-REPORTS-HISTORY` | `IReportHistoryRepository` |

| First missing input | Other affected IDs |
|---|---|
| Manifest | `DATA-GSI-TABLES-LOCATION-NUMBER`, `DATA-GSI-WAITERS-LOCATION`, `DATA-GSI-RESERVATIONS-TABLE`, `DATA-GSI-RESERVATIONS-WAITER` |
| Manifest | `DATA-GSI-RESERVATIONS-CUSTOMER`, `DATA-GSI-ORDERS-CUSTOMER`, `DATA-GSI-ORDERS-RESERVATION`, `DATA-GSI-GROUP-RESERVATIONS-TOKEN` |
| Manifest | `DATA-GSI-GROUP-RESERVATIONS-RESERVATION`, `DATA-GSI-GUEST-SESSIONS-GROUP`, `DATA-GSI-GUEST-SESSIONS-HASH`, `DATA-GSI-FEEDBACK-LOCATION-TIME` |
| Manifest | `DATA-GSI-NOTIFICATIONS-USER`, `DATA-GSI-REPORTS-HISTORY-USER` |
| `StorageMappings` | `DATA-ENUM-DISH-TYPE-APPETIZER`, `DATA-ENUM-DISH-TYPE-MAIN-COURSE`, `DATA-ENUM-DISH-TYPE-DESSERT`, `DATA-ENUM-DISH-ON-STOP` |
| `StorageMappings` | `DATA-ENUM-DISH-AVAILABLE`, `DATA-ENUM-DISH-OUT-OF-STOCK`, `DATA-ENUM-RESERVATION-RESERVED`, `DATA-ENUM-RESERVATION-CANCELLED` |
| `StorageMappings` | `DATA-ENUM-RESERVATION-IN-PROGRESS`, `DATA-ENUM-RESERVATION-COMPLETED`, `DATA-ENUM-ORDER-CREATED`, `DATA-ENUM-ORDER-SUBMITTED` |
| `StorageMappings` | `DATA-ENUM-ORDER-CANCELLED`, `DATA-ENUM-ORDER-SUBMITTED-BY-CUSTOMER`, `DATA-ENUM-ORDER-ITEM-PENDING`, `DATA-ENUM-ORDER-ITEM-CONFIRMED` |
| `StorageMappings` | `DATA-ENUM-ORDER-ITEM-CANCELED`, `DATA-ENUM-GUEST-ITEM-PENDING`, `DATA-ENUM-GUEST-ITEM-CONFIRMED`, `DATA-ENUM-GUEST-ITEM-CANCELED` |
| `StorageMappings` | `DATA-ENUM-GROUP-OPEN`, `DATA-ENUM-GROUP-SUBMITTED`, `DATA-ENUM-GROUP-CLOSED`, `DATA-ENUM-FEEDBACK-SERVICE` |
| `StorageMappings` | `DATA-ENUM-FEEDBACK-CUISINE` |
| `StorageMappings` | `DATA-VARIANT-EMPTY-SPECIALTIES`, `DATA-VARIANT-WALK-IN`, `DATA-VARIANT-LEGACY-ORDER`, `DATA-VARIANT-DISCOUNT` |
| `StorageMappings` | `DATA-VARIANT-DESSERT`, `DATA-VARIANT-OWNER-MARKER`, `DATA-VARIANT-SUBMITTED-GUEST`, `DATA-VARIANT-UNREAD-NOTICE` |
| `StorageMappings` | `DATA-VARIANT-SALES-HISTORY` |

At author close `2026-12-15T07:55:55.7083662Z` and coordinator verification `2026-12-15T07:56:27.7798548Z`, HEAD remained `bddf436cf1e713a178af30cf46c43fad5f7e307d`. The 34-input SHA-256 was `BEBA9444799982C46EF8B75783D2FBECB84B855FF426CA5211EF52FA62F4A6B9`. The progress SHA-256 from handoff through verification was `4EEDEC0121AD46DBDFEA2455C6AB4D86EA4EFDE30FBC5898B2C9E43FE64B5416`. The test hashes matched. Git showed the three additions and one unstaged edit listed above, with zero staged paths. The manifest and API handler Storage directory remained absent. The checks matched the approved expectations. The ledger, plan, production files, projects and locks were unchanged.

The tests assume public `StorageMappings.Encode<T>` and `Decode<T>` methods, `StorageBindings`, `StoragePage<T>` and asynchronous repository signatures for runtime inspection. Those conventions and all assertions beyond the missing inputs remain unverified. All 88 DATA acceptance observations remain pending implementation. The developer will request M2b.TEST-REVIEW r1 directly. The coordinator did not contact the reviewer.

### M2b.PLAN-REVIEW r5

The coordinator recorded `APPROVE M2b.PLAN-REVIEW r5` and verified the handoff at `2026-12-14T16:02:37.1706306Z`. Only the approved entry in `docs/build-progress.md` changed. The coordinator relayed the exact approval and replacement hashes to `restaurant_reviewer`. The reviewer verified them at `2026-12-14T16:02:59.9871930Z` and completed the independent storage plan review with no findings.

| Case or check | Review evidence |
|---|---|
| [DATA-REPO-REPORTS](acceptance-ledger.md#L296) and [recorder fixture](plans/M2b.md#L78) | The three bindings and UTC-midnight waiter/day key agree. The inclusive periods are January 4–11, 2030 and December 27, 2029–January 3, 2030. In each period, [weekly scans](build-plan/platform.md#L284) require `ConsistentRead=true` and no location argument or filter on every page. The first date returns W at L and the last returns V at M. [Manual generation](build-plan/platform.md#L254) on a cache miss retains L on every page of both ranges and excludes M. Manual consistency remains unspecified. Both modes start each period with a fresh cursor, preserve bounds in the key's timestamp encoding, follow continuation keys through an empty page, exclude out-of-range dates and reset the fixture. |
| [DATA-REPO-LOCATIONS, DATA-REPO-REPORTS-HISTORY, DATA-MAP-REPORTS, DATA-MAP-REPORTS-HISTORY and DATA-VARIANT-SALES-HISTORY](acceptance-ledger.md#L276) | The plan covers sender Locations reads, caller history, GUID snapshots, daily timestamps, date-only history and both variants. M7b and M7d own the distinct manual and weekly formulas. Weekly delivery requires zero history writes. |
| [DATA-REPO-FEEDBACK, DATA-REPO-NOTIFICATIONS, DATA-REPO-DISHES and DATA-REPO-ORDERS](plans/M2b.md#L66) | The plan retains both typed feedback saves and preserves the original Service key and author on edit. It specifies separate notice success and failure, line counts across customers and catalog scan order. |
| [DATA-MANIFEST-SET, DATA-TABLE and DATA-GSI](acceptance-ledger.md#L223) | All 13 Syndicate tables and 14 table-qualified indexes match the packet for ownership, bindings, key order and types, projections, capacity, TTL and autoscaling settings. |
| [DATA-REPO, DATA-MAP, DATA-ENUM and DATA-VARIANT](plans/M2b.md#L45) | The 13 interfaces and both mapping directions cover full keys, pagination, conditional submission, UTC timestamps, numeric states, legacy defaults, guest digests and owner quantities. The stored eight salads count the owner once. The guest response contains seven. |
| Ledger and [planned checks](plans/M2b.md#L127) | There are 197 unique IDs, including 109 unchanged API cases and 88 pending eight-column DATA definitions. Counts matched one manifest, 13 tables, 14 indexes, 13 mappings, 13 repositories, 25 numeric codes and nine variants. Dependencies, SDK pins, target files and proposed commands agree. The first expected behavioral failure is the missing manifest after compilation and test discovery succeed. |

| Input from handoff through review close | SHA-256 |
|---|---|
| First 17 r1 manifest inputs | `E46BE46EF85A706D0F5C230B422E0E84D20A689BB1D9B080900564EF2F3AF97A` |
| `docs/build-progress.md` before the closing edit | `02975AE64D064B54E3DE951E4722806512C464937AA74B3D0D78DF2FB5781759` |
| All 18 r1 manifest inputs | `75DA172B0614EBAB34DE4716B18A8B087D1E495CD17217A52C44EA812A47CDC0` |
| `docs/build-plan/experience.md` | `AF0E1C9E7A0C583D1379EAA24CA1A9E748D378363668E473E7E7ADB582FFCBF7` |

The reviewer closed at `2026-12-14T16:04:15.0778901Z`. The coordinator confirmed the same inventory and hashes at `2026-12-14T16:04:45.4388057Z`. HEAD remained `ce8c2d82b1a908d77b78747e5d5b52e84ed499dd`. Git showed unstaged edits to the ledger and progress log, the untracked plan and no staged paths. The service manifest remained absent. All reviewer command groups exited 0. Whitespace checks passed with LF-to-CRLF notices for the ledger and progress log.

The reviewer changed zero paths. The coordinator edited only `docs/build-progress.md` to record approval and results. The source diff for this step was empty. No tests, builds, downloads, generation or remote actions ran. All 88 DATA observations remain pending. On developer request, `restaurant_tests` proposes M2b.TEST r1 for separate approval.

### M2b.PLAN r5

The coordinator recorded `APPROVE M2b.PLAN r5` and verified the handoff at `2026-12-14T15:51:56Z`. Only the approved entry in `docs/build-progress.md` changed before handoff. The coordinator relayed the exact approval and replacement hashes to `restaurant_planner`. The planner verified the handoff before editing.

| Path and case | Observed result |
|---|---|
| [docs/plans/M2b.md](plans/M2b.md#interfaces-and-consumers) | The plan separates daily storage, manual reporting and weekly delivery. The weekly recorder requires `ConsistentRead=true` with no location constraint on every page for January 4–11, 2030 and December 27, 2029–January 3, 2030. Each range includes W at L and V at M at opposite endpoints. Manual scans retain L and exclude M. Both modes use the key's UTC encoding and fresh cursors, follow continuation keys through an empty page and exclude dates outside the range. |
| [docs/acceptance-ledger.md](acceptance-ledger.md#L296) | Only DATA-REPO-REPORTS changed. It retains the three Reports bindings and the waiter/day key. The 197 unique IDs stayed in order. All 109 API cases were unchanged. All 88 DATA cases retained eight columns and pending local results. The table, mapping, history and index definitions were unchanged. |
| `docs/build-progress.md` | The coordinator recorded approval and results in two edits and preserved earlier attempts. The developer will request the independent recheck. The coordinator did not contact the reviewer. |

| Input | SHA-256 |
|---|---|
| Progress log from handoff through planner close | `92878E67EA9EE0EA9DB046206A4241F88BAF2E2A9CD9B7D1558F1F39C7D68705` |
| All 18 inputs at handoff | `2850C41AAC1709EDACDBAE7A94617D0DCAAD29EC0F6D462FDB36D428BFFF1EF0` |
| Closing `docs/plans/M2b.md` | `69E09118CEC9E0D6FF489686D4D0A2D77AE4539E6AE3DB59047AB33E6238848C` |
| Closing `docs/acceptance-ledger.md` | `4BACB407BEEDC7B72828F3BD155214B2BEE0DF207E23482AEC86567EA54B520F` |
| First 17 inputs at planner close | `E46BE46EF85A706D0F5C230B422E0E84D20A689BB1D9B080900564EF2F3AF97A` |
| All 18 inputs before the closing progress edit | `C42E7A1DE0284C4CC4438B8AEC7916F9A86AB4F0C9427941A1BDFA2FFDD4DF77` |

At `2026-12-14T15:54:17Z` the coordinator confirmed the planner's closing hashes and compared both files with the opening copies. HEAD, the three dirty paths, fixed inputs, experience document and absent service manifest matched the opening inventory. No paths were staged. The command groups exited 0. Whitespace checks passed with LF-to-CRLF notices for the ledger and progress log. There were no discrepancies. No tests, builds, downloads, generation or remote actions ran. The independent review and M2b.TEST remain pending.

### M2b.PLAN-REVIEW r4

The coordinator recorded `APPROVE M2b.PLAN-REVIEW r4` and verified the handoff at `2026-12-14T15:40:32.1265155Z` before relaying approval to `restaurant_reviewer`. The reviewer verified the handoff at `2026-12-14T15:40:52.5672263Z` and stopped on one finding during the consumer review.

**Missing weekly scan across all locations in DATA-REPO-REPORTS.** The [repository plan](plans/M2b.md#L62) and [ledger case](acceptance-ledger.md#L296) permit an interface that requires a location and supports only eventually consistent reads. Location filtering fits [manual report generation](build-plan/platform.md#L254). The [weekly sender](build-plan/platform.md#L284) requires strongly consistent scans across all locations for both UTC periods.

The reviewer recommended retaining the manual scan and specifying a paged, strongly consistent Reports scan without a location filter. A recorder should check consistency, continuation, matching UTC key encoding and both inclusive periods with rows from two locations. The [weekly fixture](build-plan/acceptance.md#L265) covers January 4–11, 2030 and December 27, 2029–January 3, 2030. M7d owns the actual scans, calculations and mail evidence.

| Completed check | Result |
|---|---|
| [DATA-REPO-FEEDBACK](acceptance-ledger.md#L293) and [RF fixture](plans/M2b.md#L61) | Passed. The plan requires both typed saves one second apart at distinct keys with all supplied fields. Editing Service preserves its key and null author and leaves CuisineExperience unchanged. Both queries and the fixture reset are present. The table, index, mapping and type definitions agree. M6c owns the HTTP outcomes. |
| [DATA-REPO-NOTIFICATIONS](acceptance-ledger.md#L295), [DATA-REPO-DISHES](acceptance-ledger.md#L286) and [DATA-REPO-ORDERS](acceptance-ledger.md#L290) | The separate unread save and error propagation remain specified. Cross-customer order-line counts continue through an empty page and preserve separate catalog scan order. |
| [DATA-MANIFEST-SET, DATA-TABLE and DATA-GSI](acceptance-ledger.md#L223) | All 13 tables and 14 table-qualified indexes matched, including key types, capacity, projections and bindings. |
| Ledger | The 197 unique IDs include 109 unchanged API cases and 88 pending eight-column DATA definitions. Counts matched one manifest, 13 tables, 14 indexes, 13 mappings, 13 repositories, 25 numeric codes and nine variants. |

| Input from handoff through review close | SHA-256 |
|---|---|
| First 17 r1 manifest inputs | `56342011E488318744F735B5CEDA75671211E8C3061176378C195DE2CB0DB483` |
| `docs/build-progress.md` before the closing edit | `E56F03BBBAB9B0D817ED5E6F6FBCC5A436D9E2A9DC995C64D55EEAE17DDB3CB1` |
| All 18 r1 manifest inputs | `F9FF346CCF580AAF61844EC3E81C8C2C29CD0086794ADEED04DB2D7E28D39D7F` |
| `docs/build-plan/experience.md` | `AF0E1C9E7A0C583D1379EAA24CA1A9E748D378363668E473E7E7ADB582FFCBF7` |

The reviewer closed at `2026-12-14T15:42:05.7286938Z`. The coordinator confirmed the same inventory and hashes at `2026-12-14T15:42:35.8368931Z`. HEAD remained `ce8c2d82b1a908d77b78747e5d5b52e84ed499dd`. Git showed unstaged edits to the ledger and progress log, the untracked plan and no staged paths. The service manifest remained absent. All reviewer command groups exited 0. Whitespace checks passed with LF-to-CRLF notices for the ledger and progress log.

The reviewer changed zero paths. The coordinator edited only `docs/build-progress.md` to record approval and results. No tests, builds, downloads, generation or remote actions ran. The planner correction and independent recheck each need a separate proposal and approval. The remaining review and M2b.TEST are pending.

### M2b.PLAN r4

The coordinator recorded `APPROVE M2b.PLAN r4` and verified the handoff at `2026-12-14T15:23:30Z`. Only the approved entry in `docs/build-progress.md` changed before handoff. The coordinator relayed the exact approval and replacement hashes to `restaurant_planner`. The planner verified the handoff before editing.

| Path and case | Observed result |
|---|---|
| [docs/plans/M2b.md](plans/M2b.md#interfaces-and-consumers) | The M6c interface now requires a typed save for new feedback. The RF recorder captures Service and CuisineExperience one second apart at distinct keys. Editing Service retains its key and null author and leaves CuisineExperience unchanged. Both queries and the M6a notice behavior remain intact. M6c owns the concrete writes and HTTP outcomes. |
| [docs/acceptance-ledger.md](acceptance-ledger.md#L293) | Only DATA-REPO-FEEDBACK changed. It covers both saves, the edit and both queries. All 197 unique IDs stayed in order. All 109 API cases were unchanged. All 88 DATA cases retained eight columns and pending local results. The Feedback table, index, mapping and enum definitions were unchanged. |
| `docs/build-progress.md` | The coordinator recorded the approved proposal and the results in two edits. Earlier attempts remain intact. The independent recheck and M2b.TEST remain pending. |

| Input | SHA-256 |
|---|---|
| Progress log from handoff through planner close | `93280568E9A89CB04E9E07822A39AB544AFB4C01C0A40A16C204F0F8BEA1397F` |
| All 18 inputs at handoff | `8A9AE32A2284D5F92E6E293F3C45EDFF7886809B8EAD576B296FFAAFFD32571A` |
| Closing `docs/plans/M2b.md` | `A957F3F7C4C40B421B9DAB6A87BA21E0AA8F29CCEE4C03E021236838220C4C7B` |
| Closing `docs/acceptance-ledger.md` | `75B09AB9F8DF8FB1A5A01104F09A0FD1DA00E0618BC28F94E2DFBDEC98653E58` |
| First 17 inputs at planner close | `56342011E488318744F735B5CEDA75671211E8C3061176378C195DE2CB0DB483` |
| All 18 inputs before the closing log edit | `27CB3661081E86C3F194DA92C07577303648A611C3DC53CE0C8F1DB2E1524A29` |

At `2026-12-14T15:25:49Z` the coordinator confirmed the planner's closing hashes and compared both documents with their opening copies. HEAD, the first 15 fixed inputs and the experience guide matched the opening baseline. Git showed the same two unstaged paths, untracked plan and no staged paths. The service manifest remained absent. All command groups exited 0. Whitespace checks passed with LF-to-CRLF notices for the ledger and progress log. The documentation checks passed with no discrepancies. No tests, builds, downloads, generation or remote actions ran.

### M2b.PLAN-REVIEW r3

The coordinator recorded `APPROVE M2b.PLAN-REVIEW r3` and verified the handoff at `2026-12-14T15:10:55.5208599Z` before relaying approval to `restaurant_reviewer`. The reviewer confirmed the handoff at `2026-12-14T15:11:26.2942018Z` and stopped on one finding during the consumer review.

**Missing creation of feedback.** The [repository plan](plans/M2b.md#L60) and [DATA-REPO-FEEDBACK](acceptance-ledger.md#L293) allow an interface that can query and edit reviews but cannot create the first review for `POST /feedback`. [DATA-MAP-FEEDBACK](acceptance-ledger.md#L273) checks attribute conversion. The [HTTP contract](build-plan/api-contract.md#L281) and [acceptance case](build-plan/acceptance.md#L208) require creation of both Service and CuisineExperience reviews, then an edit of Service that preserves the original key and author.

The reviewer recommends a typed save for new feedback. A recording repository should accept both RF rows one second apart at distinct `(reservationId, createdAt)` keys and preserve location, nullable author, comment, rating and type. Retain the edit and query operations. M6c owns duplicate rejection, HTTP outcomes and concrete writes. A planner correction and independent recheck each need a separate proposal and approval.

| Completed check | Result |
|---|---|
| [Notification save](plans/M2b.md#L59), [DATA-REPO-NOTIFICATIONS](acceptance-ledger.md#L295), [DATA-MAP-NOTIFICATIONS](acceptance-ledger.md#L275) and [DATA-VARIANT-UNREAD-NOTICE](acceptance-ledger.md#L344) | Passed. The plan requires a separate save that preserves all supplied fields or propagates the storage error with no notice. M4d covers the order-first write, HTTP 201, SOLO-NOTICE with HTTP 500 and the surviving order, repeat HTTP 400 and the waiter exception. |
| [DATA-REPO-DISHES](acceptance-ledger.md#L286) and [DATA-REPO-ORDERS](acceptance-ledger.md#L290) | The plan retains paged order-line counts across customers and a separate catalog scan order. |
| Storage declarations and bindings | The 13 tables, 14 indexes and runtime bindings matched the [platform specification](build-plan/platform.md#L120). |
| Ledger | The 197 unique IDs include 109 unchanged API cases and 88 pending eight-column DATA cases. Counts matched one manifest, 13 tables, 14 indexes, 13 mappings, 13 repositories, 25 numeric codes and nine variants. |

| Input from handoff through review close | SHA-256 |
|---|---|
| First 17 r1 manifest inputs | `8A44AB1A698F2B21988C1446F449DA43754EF55E8F12789E67A3FA0D5D9EA29A` |
| `docs/build-progress.md` before the closing edit | `72227F3F6441FA3A0E9CD4BD5D03C7BA14BFE063DD8CA0A29EDC595AF80090E3` |
| All 18 r1 manifest inputs | `8FE1F50409BAA82C6BF7448B08EFD124E822486F0CD4D274525DFB00EBA2B71A` |
| `docs/build-plan/experience.md` | `AF0E1C9E7A0C583D1379EAA24CA1A9E748D378363668E473E7E7ADB582FFCBF7` |

The reviewer closed at `2026-12-14T15:12:16.4075790Z`. The coordinator verified the same inventory and hashes at `2026-12-14T15:12:46.7461891Z`. HEAD stayed `ce8c2d82b1a908d77b78747e5d5b52e84ed499dd`. Git showed unstaged edits to the ledger and progress log, the untracked plan and no staged paths. The service manifest remained absent. All reviewer command groups exited 0. Whitespace checks passed with LF-to-CRLF notices for the ledger and log.

The reviewer changed zero paths. The coordinator edited only `docs/build-progress.md` to record approval and results. No tests, builds, downloads, generation or remote actions ran. The remaining review and M2b.TEST are pending.

### M2b.PLAN r3

The coordinator recorded `APPROVE M2b.PLAN r3` and verified the handoff at `2026-12-14T14:59:34.4354316Z` before relaying the approval to `restaurant_planner`. Only the approved entry in `docs/build-progress.md` changed at handoff. The planner verified the replacement hashes before editing. The coordinator compared both returned documents with the opening copies and confirmed the following changes.

| Path and case | Observed result |
|---|---|
| [docs/plans/M2b.md](plans/M2b.md#interfaces-and-consumers) | The repository contract specifies a separate typed save for one unread waiter notice. A fresh recorder preserves all supplied fields on success or reports the storage error without saving a notice. The plan separates the R/T4 storage fixture from M4d's R1/T1 solo booking and names the r3 recheck. M4d owns write ordering, the surviving order, the HTTP outcomes and the waiter exception. |
| [docs/acceptance-ledger.md](acceptance-ledger.md#L295) | Only DATA-REPO-NOTIFICATIONS changed. The definition covers both save outcomes, retains point access, read updates and paged unread lookup, and links both approvals. All 197 unique IDs stayed in order. All 109 API cases were unchanged. All 88 DATA cases retained eight columns and pending local results. |
| `docs/build-progress.md` | The coordinator recorded approval and results in two edits. Earlier attempts remain intact. The developer will initiate the independent review. |

| Input | SHA-256 |
|---|---|
| Progress log from handoff through planner close | `82E148A7B830788E2A9CE80F058564E8EB6D108B64CD445B089B11DB25426843` |
| All 18 inputs at handoff | `7AE3E479E6F52DBADAE4E66E40FE98C661F564B1DC2F5793DC8A7B22E84FD59C` |
| Closing `docs/plans/M2b.md` | `DE3EF3F0625C058F77FC3E41E2E43367BDBF640EDC5FC1A063E6282236DD606F` |
| Closing `docs/acceptance-ledger.md` | `081756D4E0561CEF2987C2BF34D5A6B34BDF1A21F4F707B5B181D23BEE940C37` |
| First 17 inputs at planner close | `8A44AB1A698F2B21988C1446F449DA43754EF55E8F12789E67A3FA0D5D9EA29A` |
| All 18 inputs before the closing log edit | `FB851064780804E9519FB25E2146E0BF27424B1B63179CCFB72BCB6536ABF815` |

At `2026-12-14T15:01:30.6084819Z` the coordinator confirmed the planner's closing hashes. HEAD, the first 15 fixed inputs and the experience guide matched the opening baseline. Git showed the same two unstaged paths, untracked plan and empty staged inventory. The service manifest remained absent. All command groups exited 0. Whitespace checks passed with LF-to-CRLF notices for the ledger and progress log. There were no discrepancies. No tests, builds, downloads, generation or remote actions ran. The documentation checks passed. Independent review and M2b.TEST remain pending.

### M2b.PLAN-REVIEW r2

The coordinator relayed `APPROVE M2b.PLAN-REVIEW r2` to `restaurant_reviewer` after recording approval and verifying the handoff at `2026-12-14T14:46:49.9044267Z`. The reviewer confirmed the prior correction and stopped during the consumer review on one new finding.

**Missing save operation for an unread waiter notice.** The [repository plan](plans/M2b.md#L57) and [DATA-REPO-NOTIFICATIONS](acceptance-ledger.md#L295) allow an interface with only lookup, unread listing and marking a notice as read. The mapping cases cover stored attributes. M4d also needs to create a notice after saving the customer's order. The [order contract](build-plan/api-contract.md#L198) and [SOLO-NOTICE](build-plan/acceptance.md#L280) require the order to survive a failure of that separate write.

The reviewer recommended a typed save operation for a new unread notice with the recipient, message, timestamp and both IDs. A recording repository should accept the notice and propagate a save failure. M4d owns HTTP behavior, write ordering and the failure scenario. The correction requires a separate proposal from `restaurant_planner` and an independent recheck. The rest of the review and M2b.TEST remain pending.

| Completed check | Result |
|---|---|
| [Order-line recheck](plans/M2b.md#L55), [DATA-REPO-DISHES](acceptance-ledger.md#L286) and [DATA-REPO-ORDERS](acceptance-ledger.md#L290) | Passed. The read-only scan across customers continues through an empty page. Salad quantities 3 and 1 yield two lines and bowl quantity 5 yields one. Both anonymous popularity sorts for `GET /dishes` and the separate catalog scan order for `GET /dishes/popular` match the contract. |
| Storage declarations | The 13 table and 14 index definitions matched the schema. |
| Ledger inventory | The 197 unique IDs included 109 unchanged API cases and 88 pending DATA definitions. The latter cover one manifest, 13 tables, 14 indexes, 13 mappings, 13 repositories, 25 numeric codes and nine variants. |

The reviewer verified the handoff at `2026-12-14T14:47:10.4134028Z` and closed at `2026-12-14T14:48:10.1486166Z`. The coordinator confirmed the same inventory and hashes at `2026-12-14T14:48:33.8949338Z` before this closing edit.

| Input from handoff through review close | SHA-256 |
|---|---|
| First 17 r1 manifest inputs | `0573D667E073C399144BAC004B88900711936C2D9F8021AF7C1F5861F182759C` |
| `docs/build-progress.md` | `2A8184A4DD83D7A84C0F7626DB99A9B3445116F061210CD27B3EEC194E993CD6` |
| All 18 r1 manifest inputs | `E9DF2F230E31DCB81073BDA88942697300BAF237CFC4023799C26F1C5BBBC904` |
| `docs/build-plan/experience.md` | `AF0E1C9E7A0C583D1379EAA24CA1A9E748D378363668E473E7E7ADB582FFCBF7` |

HEAD remained `ce8c2d82b1a908d77b78747e5d5b52e84ed499dd`. Git listed the two unstaged edits and the untracked plan from the opening inventory. Nothing was staged and `service/deployment_resources.json` remained absent. All command groups exited 0. Whitespace checks passed with LF-to-CRLF notices for the ledger and log. The reviewer changed no paths. The coordinator edited only `docs/build-progress.md` to record approval and results. No tests, builds, downloads, generation or remote actions ran.

### M2b.PLAN r2

The coordinator recorded `APPROVE M2b.PLAN r2` in `docs/build-progress.md` and relayed it to `restaurant_planner` after verifying the handoff at `2026-12-14T14:24:32Z`. Only the progress log changed between opening and handoff. The planner verified the replacement hashes before editing. The coordinator compared the returned files with the opening copies and confirmed the following changes.

| Path | Result |
|---|---|
| [docs/plans/M2b.md](plans/M2b.md#interfaces-and-consumers) | The read-only Orders scan accepts no customer or reservation scope. It carries repeated dish IDs and continuation keys through an empty page. The fixture specifies two salad lines and one bowl line across two customers. M3e owns both popularity sorts for `GET /dishes`. `GET /dishes/popular` retains catalog scan order. The plan names the r2 recheck. |
| [docs/acceptance-ledger.md](acceptance-ledger.md#L286) | Only DATA-REPO-DISHES and DATA-REPO-ORDERS changed. Both retain their r1 links and add r2 approval links. All 197 unique IDs stayed in order. The 109 API cases were unchanged. All 88 DATA cases retained eight columns and pending local results. |
| `docs/build-progress.md` | The coordinator recorded the approval and handoff, closed the attempt, preserved earlier attempts and updated the next action. |

| Verified input | SHA-256 |
|---|---|
| Progress log from handoff through planner close | `D25BF38B63BE67DC1A4A712A1136C396714742BB1B2376796219674AE9252C81` |
| All 18 inputs at handoff | `A1F0658E68D8C43CFDAC612D53F35691BDD15FF61C284AE73C0760489494274A` |
| Revised storage plan | `34840D5D235D9D15D6EB8E55DD91C555614A0E490003A82EF475E915BB928429` |
| Revised acceptance ledger | `453704EF0F41187CC18242425D5B9713011DD74A58962192A2631755F854A473` |
| First 17 inputs at planner close | `0573D667E073C399144BAC004B88900711936C2D9F8021AF7C1F5861F182759C` |
| All 18 inputs before the closing log edit | `0075A2C4C16DE47798CF4C1C3824C635F3C90F01CD53C8B55B47C51FDD3FF6E1` |

The read-only command groups exited 0. The first 15 fixed inputs and experience guide retained their opening hashes. HEAD, the two unstaged edits and the untracked plan matched the opening inventory. Nothing was staged and the service manifest remained absent. Git and the direct plan check found no whitespace errors. Git issued LF-to-CRLF notices for the ledger and progress log. There were no discrepancies. No tests, builds, downloads, generation or remote actions ran. The independent recheck and M2b.TEST remain pending.

### M2b.PLAN-REVIEW r1

The coordinator relayed `APPROVE M2b.PLAN-REVIEW r1` to `restaurant_reviewer` after recording approval. The reviewer stopped on one finding before completing the review.

**Missing order-line counts for anonymous dish search.** The [storage plan](plans/M2b.md#L54) and ledger cases [DATA-REPO-DISHES](acceptance-ledger.md#L286) and [DATA-REPO-ORDERS](acceptance-ledger.md#L290) permit catalog reads, order reads by key and queries scoped to a customer or reservation. Anonymous [GET /dishes](plans/M2a.md#L83) has neither scope. Its [popularity sort](build-plan/api-contract.md#L121) counts order lines per dish across orders. The separate `GET /dishes/popular` operation returns the catalog in scan order.

The reviewer recommended specifying paged access to order lines or equivalent counts in the plan and ledger. A suggested fixture puts the same dish on two pages in orders for different customers. Quantities three and one yield two order lines. M3e owns sorting. The remaining review and M2b.TEST await a separately approved correction and independent recheck.

| Completed check | Result |
|---|---|
| Schema | All 13 tables and 14 table-qualified indexes matched, including ownership, key order and types, capacity and projection. |
| Ledger | The diff appended 88 eight-column storage cases after the 109 unchanged API cases. All 197 IDs were unique. Counts matched one manifest, 13 tables, 14 indexes, 13 mappings, 13 repository contracts, 25 numeric codes and nine variants. All 88 local observations remain pending. |
| Commands | The read-only command groups exited 0. Git and the direct plan check found no whitespace errors. Git issued LF-to-CRLF notices for the ledger and progress log. |

At close, HEAD remained `ce8c2d82b1a908d77b78747e5d5b52e84ed499dd`. Git showed the same two unstaged edits and untracked plan, with nothing staged. The service manifest remained absent. The plan, ledger and 17 fixed input hashes matched the opening values. From handoff through review, the progress SHA-256 was `ADA46C01A2F7382BEC7A0F7A3322AA2FA825EFC93213769F7E5D84771AFAFE7C` and the 18-file manifest was `495F6C8EDC62FCDCCE70E9E5C3306C8FCE8428170E77B89276D8EEAB9FCBDD86`.

The coordinator edited only `docs/build-progress.md` for approval and close. The reviewer made no edits. There were no tests, downloads, generated files or remote actions.

### M2b.PLAN r1

The coordinator relayed `APPROVE M2b.PLAN r1` to `restaurant_planner` after recording approval. The planner verified the same HEAD, the 14 fixed inputs, the unchanged ledger and the absence of both the new plan and service manifest. The only handoff change was this log. The 16-file handoff manifest was `A963A7AB22CE1234400F537070CE764A685D86BE6A379B1499A85ECD344CBC79`.

| Actual path | Change | SHA-256 before the coordinator's closing entry |
|---|---|---|
| `docs/plans/M2b.md` | Added by the planner | `7390531E324EF0408563694BE83DBE2F734786AAC512BDE588AA8E476F83F083` |
| `docs/acceptance-ledger.md` | Edited by the planner | `5F640E72076148948DF2928AFF77FAD9056A2673EB253DDCA74B985D2A06F128` |
| `docs/build-progress.md` | Edited by the coordinator. The handoff hash held throughout the planner's work. | `AA0A041EF66978CB530DBA90198A61204AC1B5D2179C5BEB5103E1FCDCA0D364` |

| Local documentation check | Observation | Result |
|---|---|---|
| Plan and ledger readback | The planner matched primary keys and persisted fields for all 13 tables and all 14 table-qualified indexes against the [DynamoDB schema](build-plan/platform.md#dynamodb-schema). | Passed |
| Case counts and duplicates | 197 unique IDs, including the 109 prior API cases. The 88 new eight-column rows cover one manifest, 13 tables, 14 indexes, 13 mappings, 13 repository contracts, 25 numeric codes and nine variants. The duplicate query returned zero groups. | Passed |
| Inventory and hashes | The coordinator confirmed both planner hashes, the fixed input manifest and the unchanged handoff log. HEAD remained `ce8c2d82b1a908d77b78747e5d5b52e84ed499dd`. Git listed the two unstaged edits and the untracked plan above. The staged inventory was empty. The plan was present and `service/deployment_resources.json` remained absent. | Passed |
| Whitespace | Git's diff check exited 0. The direct plan check found no trailing whitespace. Git issued LF-to-CRLF notices for the ledger and progress log. | Passed |

The local readback and inventory commands completed with exit 0. There were no discrepancies, service changes, test runs, downloads, generated files or remote actions. All 88 [M2b local observations](acceptance-ledger.md#m2b--storage-declarations-and-mappings) remain pending. The [plan](plans/M2b.md) assigns deployed observations to later steps where applicable.

### M2a.REVIEW r1

The coordinator relayed `APPROVE M2a.REVIEW r1` to `restaurant_reviewer` with handoff progress SHA-256 `E80009D3BE4BDCF31E1A486C4608AD9D500BAB36D336F8C52A1CFBD4BA2B49AE`. The reviewer verified the baseline at `2026-12-14T13:03:58Z`, inspected all five production files and the reviewed tests, and ran each approved service command once. The independent review found no defects or pending local checks within M2a.

| Check | Exit | Observed result |
|---|---:|---|
| Locked restore | 0 | All projects were up to date. |
| Nonincremental build | 0 | Four projects built in 12.95 seconds with zero warnings and zero errors. Each project's `bin/Debug/net10.0/` contained its assembly, respectively `APIHandler.dll`, `ReportsHandler.dll`, `ReportSender.dll` and `Restaurant.Tests.dll`. |
| Detailed full suite | 0 | 273 passed, zero failed or skipped in 3.6518 seconds. The runner issued zero warnings. The passes comprised 227 API contract, 24 dispatch, 17 wire, three API handler, one worker and one sender test. All three original scaffold cases passed. |

All 109 local [acceptance ledger](acceptance-ledger.md) definitions passed. Both declaration theories passed 69 rows each. The reviewer reconciled abbreviated console IDs with the full IDs in source.

| Ledger IDs | Count | Independent evidence |
|---|---:|---|
| `API-DECL-*` | 69 | Each registry and OpenAPI declaration matched its source operation in the eight contract tables, including access, parameters and response statuses. |
| `API-REGISTRY-SET`, `API-OPENAPI-SET`, `API-OPENAPI-SECURITY`, `API-OPENAPI-SCHEMAS` | 4 | Both sets contained 69 distinct operations across 51 public paths, with 41 Cognito and 28 NONE operations. Five guest bearer descriptions, schema alternatives and the direct registration Message reference and target matched. All 460 local references resolved. No duplicate JSON members appeared. |
| `API-MAP-LOCATION-DISH`, `API-MAP-LOCATION-TABLES` | 2 | Both public `id` parameters mapped to the handler's `locationId`. |
| `API-DISPATCH-*` | 12 | Both literal probes returned 200. The injected popular handler ran exactly once. Normalization, capture, unmatched-route 404, query, body and isolation checks passed. |
| `API-ERROR-DOMAIN`, `API-ERROR-UNEXPECTED` | 2 | The domain 409 and generic 500 responses matched. |
| `API-CREDENTIAL-*` | 3 | Customer, owner and guest credentials remained separate. |
| `API-WIRE-*` | 17 | Numeric states, casing, defaults, nulls, error shapes, quoted JSON and bare text passed. CSV, PDF and XLS preserved bytes, encoding, MIME type and first-row filenames. |

The reviewer traced dispatch in `RouteRegistry.cs` lines 95–141 and `RouteDispatcher.cs` lines 30–59, and response formatting in `WireContracts.cs` lines 121–173. Tests used fresh recorders and fixed UTC time where applicable. No application storage writes, messages, email or external calls occurred. The default catalog bindings are temporary fixtures. Other reserved operations return a generic 500 until their feature handlers arrive. M2c owns gateway and preflight checks.

The reviewer closed at `2026-12-14T13:06:29Z`. The coordinator confirmed the closing inventory at `2026-12-14T13:06:52Z` before recording these results. All seven Git checks exited 0 at handoff and close. HEAD remained `a6f878695994147dd90a5db79df0450e12128033`. The same two unstaged edits and four untracked additions remained, with zero staged changes. The whitespace check passed with LF-to-CRLF notices for this log and the API Lambda's Function.cs.

The handoff log hash held through review. The 32-file manifest remained `6189F97E85C246950B9BB4AE968F1D1B43740ED166BE97CD2727F4E0B2000FEB`. The reviewer definition and all five individual production hashes matched the [approved baseline](#approved-m2areview-r1). The reviewer made no edits. The coordinator's two edits to `docs/build-progress.md` were the only repository changes during this step. Source, tests, ledger and lockfiles were unchanged.

### M2a.BUILD r2

The coordinator relayed `APPROVE M2a.BUILD r2` to `restaurant_builder` with handoff progress SHA-256 `D4446E4E5FE00223D08074E8F307AD2FEC4F3B0F7064A3CDDE0AE1C56033A530`. The builder verified the handoff at `2026-12-14T12:36:48Z` and ran each approved service command once.

| Check | Exit | Observed result |
|---|---:|---|
| Locked restore | 0 | All projects up to date. |
| Nonincremental build | 0 | Four projects built in 11.98 seconds, with zero warnings and zero errors. Outputs included the four assemblies under the projects' `bin/Debug/net10.0/` directories. |
| Detailed full suite | 0 | 273 discovered, 273 passed, zero failed and zero skipped in 2.2226 seconds. The builder reconciled all 273 individual pass lines, including the three scaffold cases. The test runner issued zero warnings. |

All 109 local [acceptance ledger](acceptance-ledger.md) definitions passed.

| Ledger IDs | Count | Observed result |
|---|---:|---|
| `API-DECL-*` | 69 | Each operation passed its separate registry and public contract checks. |
| `API-REGISTRY-SET`, `API-OPENAPI-SET`, `API-OPENAPI-SECURITY`, `API-OPENAPI-SCHEMAS` | 4 | The sets, security declarations and schemas passed for 69 operations across 51 public paths, with 41 Cognito and 28 NONE operations. |
| `API-MAP-LOCATION-DISH`, `API-MAP-LOCATION-TABLES` | 2 | Both public `id` to handler `locationId` mappings passed. |
| `API-DISPATCH-*` | 12 | Both literal probes returned 200. The injected popular handler ran exactly once. Method, path, capture, query, body, isolation and unmatched-route checks passed. |
| `API-ERROR-DOMAIN`, `API-ERROR-UNEXPECTED` | 2 | Domain response and generic fault assertions passed. |
| `API-CREDENTIAL-*` | 3 | Customer, owner and guest credential cases passed. |
| `API-WIRE-*` | 17 | Casing, state values, nulls, omitted inputs, errors, strings and plain text passed. CSV, PDF and XLS passed byte, encoding and first-row filename assertions. |

The builder closed at `2026-12-14T12:37:59Z`. The coordinator confirmed the closing inventory at `2026-12-14T12:38:34Z` before recording these results. HEAD remained `a6f878695994147dd90a5db79df0450e12128033`. The handoff log hash matched. All five production hashes matched the [r1 file table](#m2abuild-r1), and the SHA-256 for the 32 fixed inputs including the service locks was `6189F97E85C246950B9BB4AE968F1D1B43740ED166BE97CD2727F4E0B2000FEB`.

All six Git checks exited 0 at handoff and close. Git reported the same two unstaged edits and four untracked additions with an empty index. The whitespace check passed with LF-to-CRLF notices for this log and the API Lambda's Function.cs. The only repository file edited during r2 was `docs/build-progress.md`, by the coordinator. Independent review awaits a separate proposal.

### M2a.BUILD r1

The coordinator relayed `APPROVE M2a.BUILD r1` to `restaurant_builder` with handoff progress SHA-256 `C847B135419BB3D64EA38891B01E288B496C136C3DAE1BFF419912CC87283E24`. The builder's turn ended at the workspace credit limit before it returned its command results. The developer requested continuation. At `2026-12-14T12:29:21Z`, the coordinator found all five production paths in the working tree.

| Observed change | Path | SHA-256 at resumption |
|---|---|---|
| Edited | `service/dnapp/lambdas/api-handler/Function.cs` | `D970CB8DFC973431EC279C2F6C68295F69C7C3D9B6253FFF1C0898ED6333C91E` |
| Added | `service/dnapp/lambdas/api-handler/RouteRegistry.cs` | `7711FD5C71A053078D63622B98FAC7C1266EF5ADF90FD7905709A2BF7F9FBAC3` |
| Added | `service/dnapp/lambdas/api-handler/RouteDispatcher.cs` | `36369E4AD850B14718D1A7205245C64DFDB76533A6FD6309671950EE83850630` |
| Added | `service/dnapp/lambdas/api-handler/WireContracts.cs` | `A49A67E57C586CAEE0E45F9ABE182DEF5FF22A09729B3FB1BD75DD7C6CB85F79` |
| Added | `service/openapi.json` | `4F4A71E39EFEEBB573C3A54A5DDB71206B7FB6E212A110A061BD42D38BE70A39` |

The coordinator's two edits to `docs/build-progress.md` recorded the approval and this outcome. Before this results entry, HEAD, the handoff log hash and all 32 fixed inputs matched. All six Git inventory checks exited 0. Git showed two unstaged edits, four untracked additions and an empty index. The whitespace check passed with LF-to-CRLF notices for this log and Function.cs.

The locked restore is the first check without a confirmed result. Restore, nonincremental build and full-suite exit codes, warnings, counts and case outcomes remain pending. The 109 local ledger definitions await BUILD evidence. The next step is a separately approved M2a.BUILD r2 proposal based on the recovered files.

### M2a.TEST-REVIEW r11

The coordinator relayed `APPROVE M2a.TEST-REVIEW r11` to `restaurant_reviewer` with handoff progress SHA-256 `7F32598B15B868F8F87DF754D917F28408C9BB77F6405C6558B0B3CF026E57A8`. The independent reviewer passed the corrected tree. The author's before-correction run remains historical evidence.

| Ledger IDs | Focused replay on the corrected tree | Source inspection and live stopping point |
|---|---|---|
| API-ERROR-UNEXPECTED | Clean generic 500 controls passed. The ordinary X-Fixture value case and the three r17 rows rejected `internal-fixture-8a91` in the ordinary value, ordinary name, multi-value name and second X-Diagnostic value. | `AssertGenericFault` checks the decoded body, header names and individual values. The live throwing-handler case uses the same helper and requires one call. Missing injection stopped it before that assertion. |
| API-DECL-GET-REPORTS-GENERATE, API-WIRE-PLAIN-TEXT, API-DECL-DELETE-ORDERS-BY-RESERVATION-ID, API-WIRE-JSON-STRING, API-OPENAPI-SCHEMAS | The corresponding substring patterns admitted `Reports were not found` and `Pre-order canceled successfully.`. Both declarations rejected `^wrong$`. Each instance check returned `String does not match pattern at $.` | The declaration and wire paths use the same media-specific instance checker. The wire cases pass the received report body and parsed cancellation scalar. The wire selection stopped at injection and the public selection at document load. |
| API-DECL-GET-GUEST-INVITES-BY-TOKEN, API-WIRE-ERROR-GUEST, API-OPENAPI-SCHEMAS | The referenced 400 response and GuestError schema admitted `Guest limit exceeded for this reservation.` and `GuestLimitExceeded`. Restricting only the message enum to `wrong` failed the declaration and returned `Value outside enum at $.message.` | The wire test parses the received 400, checks both exact values and passes that same parsed object to the resolved public schema check. Its live replay stopped at injection. |
| API-OPENAPI-SECURITY, API-OPENAPI-SCHEMAS and the five guest-session declaration IDs in Approved M2a.TEST-REVIEW r11 | All eight observations passed in each of the five rows. All rejected the split-source account bearer, the instruction selecting account instead of guest and the explicit account header paired with the accurate guest summary. All admitted the four guest-selecting descriptions and the neutral header with that summary. The earlier reference, inheritance and override controls passed. | Focused and public entry points share effective parameter resolution and `CheckSecurity`. The public replay stopped at the missing document. |

The reviewer traced all 69 declaration IDs and 40 other IDs. The eight source tables agreed with the 69 distinct operation pairs, their success and error status sets, counts 9/16/6/8/9/13/3/5, 51 public paths and 41 Cognito/28 NONE overrides. Both location mappings retain `locationId` for the registry and recorder and use required `id` in the public template. Source inspection covered missing, extra and duplicate operations, FunctionHandler dispatch, captures, isolation, credentials, fresh recorders, the fixed UTC clock, effects and CSV/PDF/XLS bytes, encoding, media and first-row filenames.

| Replay, in order | Exit | Actual result |
|---|---:|---|
| Locked restore | 0 | All projects up to date. |
| Nonincremental build | 0 | Four projects built with zero warnings and zero errors. |
| Corrected focus | 0 | 90 discovered, 90 passed, zero skipped. |
| Live routes | 1 | 7 discovered, 1 passed, 6 failed, zero skipped. The default unknown route passed. Four unmatched cases stopped at missing injection. Both literal probes received 404. |
| Live wire and faults | 1 | 8 discovered, 8 failed at missing handler injection, zero skipped. |
| Public declarations | 1 | 71 discovered, 71 failed at the missing public OpenAPI document, zero skipped. |
| Full suite | 1 | 273 discovered, 93 passed, 180 failed, zero skipped. All 90 focused tests and all three scaffold cases passed. |

For API-DISPATCH-LITERAL, the default probe expected 200 and stopped at 404 before it could inspect the single unencoded JSON dish marked `popular-route-probe`. The injected probe registered the parameter candidate first. It also stopped at 404 before checking for exactly one call to `GET /dishes/popular`.

The reviewer reconciled all 180 named failed rows by test method and stopping point to 70 missing registry, 74 missing OpenAPI, 34 missing injection and two literal-route 404s. The detailed runner output interleaved diagnostic lines. All five test invocations reported the VSTest fallback to its user-private temporary directory. The reviewer found no further test blocker within the approved M2a requirements.

The reviewer closed at `2026-12-14T09:29:50Z`. The coordinator verified the closing inventory at `2026-12-14T09:30:22Z` before recording these results. HEAD, the approval-entry log hash and the 31-file reviewer manifest matched handoff, including all corrected test sources and the four service locks. Staged and untracked inventories were empty. The whitespace check passed with the LF-to-CRLF notice for this log. The incremental reviewer-authored diff was empty. The only repository path edited during r11 was `docs/build-progress.md`, by the coordinator.

### M2a.TEST r17

The coordinator relayed `APPROVE M2a.TEST r17` to `restaurant_tests` with handoff progress SHA-256 `FA2F6CC0A9EE75BC6AD113D3D74248372F67EDB74551EADF4B510152D94EB035`. The author verified the inventory and the opening 30-file manifest before adding the 11 regression cases.

| Replay, in order | Exit | Actual result |
|---|---:|---|
| Locked restore | 0 | All projects up to date. |
| First nonincremental build | 0 | Four projects built with zero warnings and zero errors. |
| First focused run | 1 | 90 discovered, 79 passed, 11 failed, zero skipped. All prior cases passed. The failures were the three header, two pattern, one invite and five credential cases. |
| Second nonincremental build | 0 | Four projects built with zero warnings and zero errors. |
| Corrected focused run | 0 | 90 discovered, 90 passed, zero skipped. |
| Live routes | 1 | 1 passed and 6 failed. Four cases stopped at missing injection. Two literal routes returned 404 instead of 200. |
| Live wire and faults | 1 | All 8 failed at missing handler injection. |
| Public declarations | 1 | All 71 failed at the missing public OpenAPI document. |
| Full suite | 1 | 273 discovered, 93 passed, 180 failed, zero skipped. The totals reconcile to 70 missing registry, 74 missing OpenAPI, 34 missing injection and two literal-route 404s. |

| Ledger coverage | Observed focused result and live assertion |
|---|---|
| API-ERROR-UNEXPECTED | Each clean HTTP 500 control passed. The shared fault assertion now rejects the marker in an ordinary header key, a multi-value key and the second X-Diagnostic value. |
| API-DECL-GET-REPORTS-GENERATE, API-WIRE-PLAIN-TEXT, API-DECL-DELETE-ORDERS-BY-RESERVATION-ID, API-WIRE-JSON-STRING, API-OPENAPI-SCHEMAS | The media-specific declaration and instance checks accepted each documented success string under its matching substring pattern and rejected it under `^wrong$`. |
| API-DECL-GET-GUEST-INVITES-BY-TOKEN, API-WIRE-ERROR-GUEST, API-OPENAPI-SCHEMAS | The declaration accepted the documented full-invite message and code and rejected the incompatible message enum. The instance diagnostic identified `$.message`. The live wire assertion now passes the actual parsed response to the resolved public schema check. |
| API-OPENAPI-SECURITY, API-OPENAPI-SCHEMAS and the five guest-session declaration IDs listed in M2a.TEST-REVIEW r10 | Each guest row initially reported exactly three of eight mismatches, named `r10 split sources`, `account selected instead of guest` and `account header overrides guest summary`. After correction, all eight observations passed in all five rows. A correct summary could supply the credential for a neutral effective header and could not mask an explicit account header. |

Both builds produced assemblies under the four service projects' `bin/Debug/net10.0/` directories. All six test runs reported the VSTest fallback to a user-private temporary directory. In the full run, a runner status line interleaved with one failure message. The other 179 failure messages and the reported totals reconciled to the forecast.

| Actual author edit | Closing SHA-256 |
|---|---|
| `service/tests/Restaurant.Tests/ApiContractTests.cs` | `C0616A2FF26546A9FDB8934A42677ED5DB282AD4D390A57992DB5DE410B92366` |
| `service/tests/Restaurant.Tests/RouteDispatchTests.cs` | `274A12663042A9F4FD348CC6ED73224089A149DB9970F9402443D966E18C76ED` |
| `service/tests/Restaurant.Tests/WireContractTests.cs` | `2B01FBAB639CE9B0B128CA979508949040F3B06C9BD4E0C2DEDAEBCF0C239C71` |

The author closed at `2026-12-14T08:42:21Z`. The coordinator verified HEAD, the handoff log hash, the three test hashes and the closing manifest `41DB1B2EB694967CD2063413CAA9D3E5E87E2B09DFE420AD9256F13E0D1B1433` at `2026-12-14T08:43:03Z`. Substituting the three opening test hashes reproduced the opening manifest and confirmed all 27 other inputs, including four service locks. Git reported the three author edits and the coordinator's edit to this log. Staged and untracked inventories were empty. The whitespace check passed with the existing LF-to-CRLF notices.

### M2a.TEST-REVIEW r10

The coordinator relayed `APPROVE M2a.TEST-REVIEW r10` to `restaurant_reviewer` with handoff progress SHA-256 `9E95D07A3E8885CF03DE63869F1A6E1CA30DB943DDF5551EDB9614F1892589CC`. The reviewer traced all 109 ledger definitions to authored tests. The eight source tables agreed with the 69 distinct operation pairs, their success and error status sets, 51 public paths, both location mappings and the 41 Cognito/28 NONE split. Section totals were 9, 16, 6, 8, 9, 13, 3 and 5. The reviewer also traced FunctionHandler selection, captures and call counts, invocation isolation, credentials, fresh fixtures, the fixed UTC clock, and CSV/PDF/XLS bytes, encoding, media and first-row filenames.

| r9 finding and cases | Independent r10 observation |
|---|---|
| 1 · API-ERROR-DOMAIN and API-ERROR-UNEXPECTED | Both focused rows passed. The false-flag overlap 409 passed and the raw body marked as base64 was rejected. Plain and encoded generic 500 bodies passed. Encoded private text, exception type, whitespace and an ordinary header value containing the marker were rejected. Both live tests share the fault helpers and require one call. |
| 2 · Report and cancellation declaration, wire and schema IDs in the approved proposal | Both rows admitted the exact success string and rejected its `"wrong"` enum. The live checks pass the actual bare report body or parsed cancellation scalar to the same media-specific instance check. |
| 3 · API-DECL-GET-REPORTS-GENERATE and API-OPENAPI-SCHEMAS | Both rows passed. Complete service and sales fixtures passed the broad and correctly narrowed discriminators. Swapping them rejected each at its branch and union. The public success assertion uses both witnesses. |
| 4 · API-DECL-POST-REGISTER and API-OPENAPI-SCHEMAS | The whole valid request passed. The duplicate string alternatives produced `2 matching oneOf alternatives at $.firstName.` The live declaration uses the same whole-request assertion. |
| 5 · Dish, missing-dish wire, profile-image and schema IDs in the approved proposal | All three minima passed at 15, 37 and 32 and rejected 16, 38 and 33. The earlier maximum-length controls passed. The reviewer verified Unicode scalar counting, the URL alternatives and the live parsed 404 body reaching the same instance checker. |
| 6 · API-OPENAPI-SECURITY, API-OPENAPI-SCHEMAS and the five guest-session declaration IDs in the approved proposal | All ten rows passed. A neutral reference with a documented target, direct operation documentation and a documented inherited header passed. A suggestively named reference with an undocumented overriding target failed. The live security and parameter checks use the effective (in,name) map. |

| Approved command, in execution order | Exit | Actual result |
|---|---:|---|
| Locked restore | 0 | All projects up to date. |
| Nonincremental build | 0 | Four assemblies under the service projects' bin/Debug/net10.0 directories. Zero warnings and zero errors. |
| Corrected focus | 0 | 79 passed, comprising the 20 regressions and 59 earlier rows. |
| Live routes | 1 | 1 passed, 6 failed, zero skipped. Default unknown passed. Four injected unmatched cases stopped at missing injection. Both literal probes expected 200 and received the scaffold 404. The default probe requires the single correctly shaped dish with ID `popular-route-probe`. The injected probe registers the parameter candidate first and requires one call to the literal operation. |
| Live wire and faults | 1 | All 8 failed at missing handler injection. |
| Public declarations | 1 | All 71 failed at the missing public OpenAPI document. |
| Unfiltered full suite | 1 | 262 discovered, 82 passed, 180 failed, zero skipped. All 79 focused tests and three scaffold tests passed. The failures were 70 missing registry, 74 missing OpenAPI, 34 missing injection and two literal-route 404s. |

All five test invocations reported the VSTest user-private temporary-directory fallback. The full-suite failures matched the pre-implementation forecast. The registry, public OpenAPI document, injected dispatch and successful literal dispatch still await their M2a implementations.

The reviewer identified the following four additional incorrect verdicts by tracing the current source. Each example describes an input that must fail under the listed requirement and the assertion that would accept it. The approved replay exercised the existing suite.

| Approved requirement and ledger IDs | Input and incorrect verdict |
|---|---|
| The private marker must be absent from an unexpected-error response · API-ERROR-UNEXPECTED | A generic 500 with the marker in `MultiValueHeaders["X-Diagnostic"]` would pass. A marker in an ordinary header name with a clean value would also pass. The helper checks the decoded body and ordinary header values. [Ledger](acceptance-ledger.md#L175) · [Fault assertion](../service/tests/Restaurant.Tests/RouteDispatchTests.cs#L224) |
| Both HTTP 200 media schemas must admit their exact success strings · API-DECL-GET-REPORTS-GENERATE, API-WIRE-PLAIN-TEXT, API-DECL-DELETE-ORDERS-BY-RESERVATION-ID, API-WIRE-JSON-STRING, API-OPENAPI-SCHEMAS | A string schema restricted by `pattern: "^wrong$"` excludes both documented strings. The structural check accepts the string type and the instance check omits the pattern, so each declaration and its wire assertion would accept the incompatible schema. [Wire definitions](acceptance-ledger.md#L201) · [Success checks](../service/tests/Restaurant.Tests/ApiContractTests.cs#L596) · [Instance checker](../service/tests/Restaurant.Tests/ApiContractTests.cs#L1298) |
| The full-invite HTTP 400 must admit the documented message and code · API-DECL-GET-GUEST-INVITES-BY-TOKEN, API-WIRE-ERROR-GUEST, API-OPENAPI-SCHEMAS | A guest-error schema restricting `message` to `enum: ["wrong"]` excludes `Guest limit exceeded for this reservation.` The declaration would accept the string property. The wire assertion would accept the documented message and `GuestLimitExceeded` code without checking the received object against the schema. [Ledger](acceptance-ledger.md#L205) · [Declaration](../service/tests/Restaurant.Tests/ApiContractTests.cs#L1084) · [Wire assertion](../service/tests/Restaurant.Tests/WireContractTests.cs#L204) |
| The five guest-session operations must document the guest session bearer · API-OPENAPI-SECURITY, API-OPENAPI-SCHEMAS and the five declaration IDs in finding 6 | With empty gateway security and no operation documentation, describe the path parameter as `Guest session identifier.` and Authorization as `Bearer account ID token.` This directs the caller to the wrong credential. The assertion would pass because it finds “session” and “bearer” anywhere in the combined descriptions. [Approved credential distinction](plans/M2a.md#L11) · [Ledger rows](acceptance-ledger.md#L103) · [Security assertion](../service/tests/Restaurant.Tests/ApiContractTests.cs#L884) |

Reviewer handoff was `2026-12-11T14:44:22.0240829Z` and close was `2026-12-11T14:47:57.7286381Z`. The coordinator verified the closing inventory at `2026-12-11T14:48:53.1803843Z` before recording results. HEAD, four unstaged paths, empty staged and untracked inventories, individual file and lock hashes, the 31-file reviewer manifest and handoff log hash all matched. The whitespace check passed with the existing LF-to-CRLF notices. The incremental reviewer-authored source diff was empty. Only the coordinator edited `docs/build-progress.md` during r10.

### M2a.TEST r16

The coordinator relayed `APPROVE M2a.TEST r16` to `restaurant_tests` after recording the proposal. At handoff the progress SHA-256 was `5FCBBDFD98B5FB6D45BC57521394AFD9703CE08F4422C62900AF6B8B48FCFD6C`. The first focused replay exercised the 20 cases preserved from r15 and reproduced all six r9 findings before the author edited the assertions.

| Approved command | Exit | Actual observation |
|---|---:|---|
| Locked restore | 0 | All projects were up to date using ordinary workspace permissions. |
| First nonincremental build | 0 | Four projects built with zero warnings and errors. |
| First focused replay | 1 | 60 passed and 19 failed. The 59 earlier cases and the swapped-discriminator control passed. |
| Post-correction nonincremental build | 0 | Four projects built with zero warnings and errors. |
| Corrected focused replay | 0 | All 79 passed, including the 20 regression cases for the six findings. |
| Live route selection | 1 | One passed and six failed. Four cases reached missing handler injection. Two expected 200 and received 404. |
| Wire and fault selection | 1 | Eight failed at missing handler injection. |
| Public declaration selection | 1 | All 71 failed as forecast. |
| Full suite | 1 | 262 discovered, 82 passed, 180 failed, zero skipped. The failures comprised 70 missing registry, 74 missing OpenAPI, 34 missing injection and two literal-route 404s. |

| Actual author-edited path under `service/tests/Restaurant.Tests/` | Coverage corrected | Closing SHA-256 |
|---|---|---|
| `ApiContractTests.cs` | Media-specific report and cancellation success strings, report-row discriminators, registration request `oneOf` cardinality, Unicode `minLength` and effective guest bearer documentation | `886D1050BEA82AB6D2479600FDAEEE963CE3B14495CCAACD5E85489C4C630ED5` |
| `RouteDispatchTests.cs` | The 409 encoding flag and the decoded client-visible 500 body | `E337EC77C119A71D5C432D088FEF34F9CBC95BEB4494AED0B4365C6BCDC9BDAF` |
| `WireContractTests.cs` | The received JSON cancellation scalar and bare report text against their HTTP 200 media schemas | `23203EB5C111645B2FCF0774ADA7BCB207A7CB64234A8F36D26567005F80F513` |

Both builds produced assemblies under the four projects' `bin/Debug/net10.0/` directories. All six test runs reported VSTest's user-private temporary-directory fallback. At author close (`2026-12-11T14:26:25.4065671Z`), the coordinator verified HEAD, the handoff progress hash, all three closing test hashes and the closing 30-file manifest `B483052C73220A136CC564C301F9C4DC9778B8EDA826C1FDE988A3DE825859B0`. The other 27 inputs, including the four dependency locks, matched opening. The working tree contained the three test edits and this log. The index and untracked inventory were empty. The whitespace check passed with LF-to-CRLF notices. All results matched the approved proposal.

### M2a.TEST r15

The coordinator relayed `APPROVE M2a.TEST r15` to `restaurant_tests` with handoff progress SHA-256 `0EA6E27986E6D8A8F737988408D332DD4B1B5C020FE03C0003AFD16125FD00B5`. The author added all 20 proposed focused rows in source and extracted the existing fault assertions, response-schema lookup and length-boundary fixture for the first replay.

At `2026-12-11T13:40:59Z` the author issued `dotnet restore service/Restaurant.slnx --locked-mode` with a shell-permission request for access to the pinned NuGet packages. The developer reported that their client could not display the request, including in the test-author session, and asked the coordinator to record the blocked attempt. The coordinator interrupted the waiting author. The restore returned no output or exit code. Neither build ran. Zero tests ran, so the first focused verdicts, subsequent corrections and all post-correction counts remain unverified. The r9 counts are the last verified replay.

| Actual path | Source evidence at stop | Closing test SHA-256 |
|---|---|---|
| `service/tests/Restaurant.Tests/ApiContractTests.cs` | Eighteen rows cover the two exact success strings, two report discriminator cases, the registration request, three minimum-length boundaries and ten guest documentation cases. The three prior maximum-length rows use the shared boundary fixture. | `F0F8232EBB3C529E83E77E70D507563553B38A4C6722A73811DC7E876B525DD1` |
| `service/tests/Restaurant.Tests/RouteDispatchTests.cs` | Two rows call the extracted 409 and 500 response assertions. These assertions retain their pre-correction behavior for the first replay. | `0B5E7AF0817DD7752501D8B920DD6FA5963BB926CD04851AF035AA6AEE9324B9` |
| `docs/build-progress.md` | The coordinator recorded the approved proposal, verified inventory, blocked restore and restart point. | Handoff hash above. |

At the stop inventory (`2026-12-11T14:13:17Z`), HEAD was `2977e1b07ef08d9dd15054515797bf82d0d01483`. The three paths above had unstaged edits. The staged and untracked inventories were empty. The four Git checks exited 0, with LF-to-CRLF notices for the three paths. The 30-file author manifest was `8819D42B20A7FA4D735C1FD9309570B8B13C20EBA6C16EB81968AF58B02E4186`. The other 28 inputs, including `WireContractTests.cs` and the four dependency locks, matched opening.

The restart point for a separately approved M2a.TEST r16 is the locked restore from the repository root, followed by the first nonincremental build and the 79-row focused replay against the current assertions. The forecast for that replay is 60 passes and 19 failures. All six corrections and the post-correction replays follow a matching first result. Independent review remains pending.

### M2a.TEST-REVIEW r9

The coordinator relayed `APPROVE M2a.TEST-REVIEW r9` to the independent reviewer with handoff progress SHA-256 `34EC2E2D432454708CF81E3059594BB5236DBA93F4674B8C3CA1CF60B4548911`. The reviewer traced all 109 unique ledger IDs to assertions. Comparison with the eight contract tables matched all 69 operation pairs, their success and error status sets, 51 public paths, both location mappings and 41 Cognito and 28 NONE operations. The section totals were 9, 16, 6, 8, 9, 13, 3 and 5.

The reviewer confirmed the five r14 corrections for duplicate dish and report branches, the three upper length boundaries, the parsed registration 400 and its referenced schema, the encoding and exact envelope for unmatched routes, and both forms of the location Path Items across all six consumers. The review also traced default and injected literal selection, captures and call counts, invocation isolation, credentials, fixed UTC fixtures, the three scaffold cases and the CSV, PDF and XLS bytes, encoding, media and first-row filenames.

The reviewer identified these six test gaps by source inspection. The approved replay used the existing suite.

| Affected ledger cases | Finding and source |
|---|---|
| `API-ERROR-DOMAIN`, `API-ERROR-UNEXPECTED` | Both tests inspect the raw proxy body without checking its encoding. The 409 test accepts raw JSON marked as base64. The 500 test can miss a private exception marker in the decoded body received by the client. [Domain error](../service/tests/Restaurant.Tests/RouteDispatchTests.cs#L199), [unexpected error](../service/tests/Restaurant.Tests/RouteDispatchTests.cs#L214) |
| `API-DECL-GET-REPORTS-GENERATE`, `API-WIRE-PLAIN-TEXT`, `API-DECL-DELETE-ORDERS-BY-RESERVATION-ID`, `API-WIRE-JSON-STRING`, `API-OPENAPI-SCHEMAS` | A string enum containing only `"wrong"` passes both success declaration checks. Their wire fixtures require `Reports were not found` and `Pre-order canceled successfully.`. [Success content](../service/tests/Restaurant.Tests/ApiContractTests.cs#L503), [string matcher](../service/tests/Restaurant.Tests/ApiContractTests.cs#L1312), [cancellation wire case](../service/tests/Restaurant.Tests/WireContractTests.cs#L139), [report wire case](../service/tests/Restaurant.Tests/WireContractTests.cs#L160) |
| `API-DECL-GET-REPORTS-GENERATE`, `API-OPENAPI-SCHEMAS` | The report-row check requires both integer discriminator values on each branch. It rejects a valid declaration with `reportType` limited to 0 for service rows and 1 for sales rows, even though both documented fixtures satisfy it. [Fixtures](../service/tests/Restaurant.Tests/ApiContractTests.cs#L648), [row definitions](../service/tests/Restaurant.Tests/ApiContractTests.cs#L1021), [enum comparison](../service/tests/Restaurant.Tests/ApiContractTests.cs#L1278) |
| `API-DECL-POST-REGISTER`, `API-OPENAPI-SCHEMAS` | The registration request check accepts a `firstName` property with two identical string alternatives under `oneOf`. Every valid name matches both branches and fails the declaration. [Registration mutation](../service/tests/Restaurant.Tests/ApiContractTests.cs#L369), [generic union matcher](../service/tests/Restaurant.Tests/ApiContractTests.cs#L1263) |
| `API-DECL-GET-DISHES-BY-ID`, `API-WIRE-ERROR-OBJECT`, `API-DECL-GET-USERS-BY-ID-PROFILE-IMAGE`, `API-DECL-PUT-ME-PROFILE-IMAGE`, `API-OPENAPI-SCHEMAS` | The instance checker omits `minLength`. A minimum of 16 excludes the 15-character `Dish not found.` fixture while the declaration and parsed-body assertions accept it. The same issue affects both profile-image messages. [Dish declaration](../service/tests/Restaurant.Tests/ApiContractTests.cs#L915), [instance checker](../service/tests/Restaurant.Tests/ApiContractTests.cs#L1136), [parsed body](../service/tests/Restaurant.Tests/WireContractTests.cs#L196) |
| `API-OPENAPI-SECURITY`, `API-OPENAPI-SCHEMAS` and the five guest-session bearer [declaration cases](acceptance-ledger.md#L103) | The bearer-documentation check searches serialized operation parameters before resolving references. It can miss documentation in a referenced parameter, or count words in a reference name even when its target lacks the documentation. [Security check](../service/tests/Restaurant.Tests/ApiContractTests.cs#L748), [resolved parameters](../service/tests/Restaurant.Tests/ApiContractTests.cs#L869) |

| Approved replay | Exit | Observation |
|---|---:|---|
| Locked restore | 0 | All projects were up to date. |
| Nonincremental build | 0 | Four projects built with zero warnings and errors. |
| Focused suite | 0 | 59 discovered, 59 passed, zero skipped. All 21 r14 regressions and the 38 earlier checks passed. |
| Live route probes | 1 | Seven discovered, one passed, six failed, zero skipped. The default unknown route passed. Both literal probes expected 200 and received the scaffold 404. Four unmatched cases stopped at missing injection. |
| Live wire-error probes | 1 | Four discovered, four failed at missing injection, zero skipped. |
| Full suite | 1 | 242 discovered, 62 passed, 180 failed, zero skipped. The failures were 70 missing registry, 74 missing public OpenAPI document, 34 missing handler injection and two literal-route 404s. All three original scaffold cases passed. |

All six command exits and counts matched the forecast. Each of the four test runs reported the VSTest fallback to a user-private temporary directory. The build emitted four assemblies under the service projects' `bin/Debug/net10.0/` directories. Live verification of registry entries, public declarations, injected handlers and successful literal dispatch awaits the corresponding M2a implementation.

At reviewer handoff (`2026-12-11T10:17:21Z`) and close (`2026-12-11T10:20:09Z`), HEAD, the five unstaged paths, the empty staged and untracked inventories, the individual hashes including all four locks, the 31-file reviewer manifest and the handoff progress hash matched. The coordinator verified the same inventory and hashes before recording results. The Git checks exited 0 with the existing LF-to-CRLF notices. The reviewer-authored source diff was empty. The coordinator edited only `docs/build-progress.md` during this step. The six findings require a separate test-author proposal before BUILD.

### M2a.TEST r14

The coordinator relayed `APPROVE M2a.TEST r14` to `restaurant_tests` after verifying progress SHA-256 `BC28334F02DBEAB60CA12AB004FE780A9A774DFEE97F700FD5FE16C65A0E80F5` and the opening manifest. The author added 21 focused test rows under the existing case IDs. The four author-edited paths are relative to `service/tests/Restaurant.Tests/`.

| Actual path | Change | Closing SHA-256 |
|---|---|---|
| `ApiContractTests.cs` | Added 20 rows for dish and report unions, string boundaries, registration 400 and local Path Items. The declaration checks now evaluate the documented fixture instances. The instance matcher recurses into array items and checks declared string limits. Public operation checks share the resolved Path Item. | `A0141B5D1DB35FAD45509EAD9F15C304C0777279D8C89F34648738C6BF5E492E` |
| `ApiHandlerTests.cs` | Added one flag-only regression. The default unknown-route check shares its status, media, encoding and exact JSON body assertions with the injected cases. | `EB69CBB31F3C9D61DBFB12F44BB7043C5E424CB5BC8BB97484F89BFD5D0677E0` |
| `RouteDispatchTests.cs` | Passed the four injected unmatched responses to the shared assertion and retained the empty recorder check. The r13 default and injected literal fixtures were preserved. | `CE5DC77D567F410CAADD911F70178A73BCF572B0F7A02B7782D40CB836AEB62B` |
| `WireContractTests.cs` | Passed the parsed registration 400 body to the resolved public response schema after checking its title and email error. The missing-dish wire check uses the same lookup for its parsed 404 body. | `E899E42993CA70C2293BC1E653FD969C050D6DC93DA991750CF3D69E78ACA414` |

| Approved replay | Exit | Observed |
|---|---:|---|
| Locked restore | 0 | All projects were up to date. |
| First nonincremental build | 0 | Four projects built, zero warnings and zero errors. |
| First focused run | 1 | 59 discovered, 39 passed, 20 failed, zero skipped. All 38 r13 checks and the Path Item inventory control passed. Fifteen mutants were accepted and five valid referenced Path Items were rejected by their respective checks. |
| Second nonincremental build | 0 | Four projects built, zero warnings and zero errors. |
| Corrected focused run | 0 | 59 discovered, 59 passed, zero skipped. |
| Seven live route probes | 1 | One default unknown-route pass. Both literal probes expected 200 and received the scaffold 404. Four injected unmatched cases stopped at missing handler injection. |
| Four live wire-error rows | 1 | All four stopped at missing handler injection. |
| Full suite with detailed output | 1 | 242 discovered, 62 passed, 180 failed, zero skipped. Failure counts were 70 missing RouteRegistry, 74 missing service/openapi.json, 34 missing injection and two literal-route 404s. |

| Existing case IDs | Focused evidence |
|---|---|
| `API-DECL-POST-DISHES`, `API-DECL-PUT-DISHES-BY-ID`, `API-DECL-GET-REPORTS-GENERATE`, `API-OPENAPI-SCHEMAS` | Eight dish rows and two report rows first accepted the duplicate matching branch. After correction, every documented integer and name and each nonempty service or sales array passed the original declaration. The duplicated witnesses reported two matching oneOf alternatives. Witnesses for the unduplicated branch passed. |
| `API-DECL-GET-DISHES-BY-ID`, `API-WIRE-ERROR-OBJECT`, `API-DECL-GET-USERS-BY-ID-PROFILE-IMAGE`, `API-DECL-PUT-ME-PROFILE-IMAGE`, `API-OPENAPI-SCHEMAS` | The three strings initially passed both fixture limits. After correction, “Dish not found.” passed at 15 and failed at 14. “Profile image is not uploaded so far.” passed at 37 and failed at 36. “Photo was uploaded successfully!” passed at 32 and failed at 31. Both URL-object controls passed. |
| `API-DECL-POST-REGISTER`, `API-WIRE-ERROR-VALIDATION`, `API-OPENAPI-SCHEMAS` | The focused validation object passed its referenced schema. Substituting a string target originally passed the declaration check. After correction the declaration rejected it, and checking the object against that response produced `Expected string at $.` The two r13 Boolean mutations and direct HTTP 200 Message reference checks passed. The live parsed-body comparison awaits handler injection and the public document. |
| `API-DISPATCH-UNKNOWN`, `API-DISPATCH-CASE`, `API-DISPATCH-EMPTY`, `API-DISPATCH-EXTRA`, `API-DISPATCH-WRONG-METHOD` | The raw JSON 404 originally passed after flipping only IsBase64Encoded to true. The corrected shared assertion accepted false and rejected true. The default handler's actual response and the extra-member regression passed. The four injected live cases await injection. |
| All 69 public `API-DECL-*` rows, `API-OPENAPI-SET`, `API-OPENAPI-SECURITY`, `API-OPENAPI-SCHEMAS`, `API-MAP-LOCATION-DISH`, `API-MAP-LOCATION-TABLES` | Inline controls passed. Inventory accepted both document forms on the first run. Per-operation, security, schema and the two mapping consumers initially rejected the referenced form. All six comparisons passed after correction for the public paths /locations/{id}/dishes/{dishId} and /locations/{id}/tables/all. Live public-document checks await BUILD. |

At author close (`2026-12-11T10:07:09.4981600Z`), the 30-file author manifest was `AA1F2F0D824F84B81F02CAF1CD350E2989BD0CDE2FD3F1BA8D7269DA2F0347B9`. The coordinator independently matched that manifest, the four closing test hashes, the other 26 opening hashes including all four locks, and the approval-entry hash of this log. HEAD, the five unstaged paths and the empty staged and untracked inventories matched. Git's whitespace check exited 0 with the existing LF-to-CRLF notices. All five test invocations reported the VSTest temporary-directory fallback. All commands and counts matched the approved forecast. The coordinator edited only this log. Independent test review is pending before BUILD.

### M2a.TEST-REVIEW r8

The coordinator relayed `APPROVE M2a.TEST-REVIEW r8` with handoff progress SHA-256 `A305B36EFF763E9AAF6A64CEF262C803FEACBC6C56464CD67E03D014683B774C`. The independent reviewer mapped all 109 unique ledger IDs to authored cases. The eight source tables and test inventory agreed on all 69 method/template pairs, 51 public paths, both location parameter mappings, 41 Cognito and 28 NONE operations, section totals and success/error status sets.

The default popular probe checks the handler-specific marker, item fields, JSON media and encoding. The injected probe checks handler selection and count. The six requiredness controls exercise operation overrides. Both registration HTTP 200 cases check the direct `Message` reference and target. The missing-dish test passes its parsed response body to the schema checker. The reviewer traced credentials through the dispatch harness, fixed UTC fixture data, wire field casing and types, and CSV/PDF/XLS bytes, encoding, media and first-row filenames.

The five findings below come from tracing the assertions in source. The runtime replay exercised the existing fixtures.

| Affected cases | Finding | Source |
|---|---|---|
| `API-DECL-POST-DISHES`, `API-DECL-PUT-DISHES-BY-ID`, `API-DECL-GET-REPORTS-GENERATE`, `API-OPENAPI-SCHEMAS` | Flattening unions hides duplicate matches. The matcher accepts a dish `oneOf` with two identical numeric enum branches and one named branch. An integer matches twice and violates the declaration. Duplicating the service-row branch of a report `oneOf` likewise excludes service results while passing the check. | [Union matcher](../service/tests/Restaurant.Tests/ApiContractTests.cs#L934), [dish enum check](../service/tests/Restaurant.Tests/ApiContractTests.cs#L972) |
| `API-DECL-GET-DISHES-BY-ID`, `API-WIRE-ERROR-OBJECT`, `API-DECL-GET-USERS-BY-ID-PROFILE-IMAGE`, `API-DECL-PUT-ME-PROFILE-IMAGE`, `API-OPENAPI-SCHEMAS` | The instance checker accepts strings after checking type and enum. For example, `maxLength: 0` would exclude the serialized error text `"Dish not found."` or the profile-image success message while allowing the checks to pass. | [Instance checker](../service/tests/Restaurant.Tests/ApiContractTests.cs#L863), [dish wire assertion](../service/tests/Restaurant.Tests/WireContractTests.cs#L194) |
| `API-DECL-POST-REGISTER`, `API-WIRE-ERROR-VALIDATION`, `API-OPENAPI-SCHEMAS` | The generic registration 400 matcher accepts a JSON string as the sole allowed shape. The wire test separately accepts the structured validation fixture with `title` and `errors`. These checks can pass together even when that fixture violates the declaration. | [Error matcher](../service/tests/Restaurant.Tests/ApiContractTests.cs#L665), [registration validation fixture](../service/tests/Restaurant.Tests/WireContractTests.cs#L172) |
| `API-DISPATCH-UNKNOWN`, `API-DISPATCH-CASE`, `API-DISPATCH-EMPTY`, `API-DISPATCH-EXTRA`, `API-DISPATCH-WRONG-METHOD` | The exact envelope and extra-member regression work. The response checks parse the raw JSON and omit the proxy encoding flag. Returning literal JSON with `IsBase64Encoded = true` still passes. | [Default constructor case](../service/tests/Restaurant.Tests/ApiHandlerTests.cs#L23), [injected unmatched routes](../service/tests/Restaurant.Tests/RouteDispatchTests.cs#L99) |
| Per-operation public declaration cases, `API-OPENAPI-SECURITY`, `API-OPENAPI-SCHEMAS`, both location parameter mappings | Operation enumeration resolves a local OpenAPI Path Item `$ref`. The per-operation, security and location checks look up the HTTP method on the unresolved node and reject the equivalent referenced operations. | [Operation lookup](../service/tests/Restaurant.Tests/ApiContractTests.cs#L124), [enumeration](../service/tests/Restaurant.Tests/ApiContractTests.cs#L530), [security](../service/tests/Restaurant.Tests/ApiContractTests.cs#L556), [location mapping](../service/tests/Restaurant.Tests/ApiContractTests.cs#L601) |

| Approved check | Exit | Observation |
|---|---:|---|
| Locked restore | 0 | All projects were up to date. |
| Nonincremental build | 0 | Four projects built with zero warnings and zero errors. |
| Focused corrections and controls | 0 | All 38 passed, zero skipped. |
| Live route probes | 1 | One passed. Both literal probes expected 200 and received scaffold 404 at lines 19 and 53 of `RouteDispatchTests.cs`. |
| Live wire-error probes | 1 | All four stopped at missing operation-handler injection. |
| Full suite, detailed logger | 1 | 221 discovered, 41 passed, 180 failed, zero skipped. Of the 180 failures, 70 lacked `RouteRegistry`, 74 lacked `service/openapi.json`, 34 lacked injection support and two received literal-route 404s. All three original scaffold cases passed. |

Handoff at `2026-12-11T08:24:45.6874691Z` and close at `2026-12-11T08:28:12.4144194Z` matched HEAD, the five unstaged paths, the empty index and untracked inventories, all individual hashes and the 31-file reviewer manifest. All four locks matched. The coordinator verified the same manifest, handoff log hash and Git inventory before entering results. Git reported LF-to-CRLF notices for the five paths. All four test invocations reported the VSTest user-private temporary-directory fallback. Build and test outputs stayed within the approved service and temporary-runner groups.

Only the coordinator edited `docs/build-progress.md` during r8. The reviewer-authored source diff was empty. All command exits and test counts matched the forecast. Live verification of the registry, OpenAPI declaration, successful literal dispatch and serialized dish response against its schema awaits M2a implementation. The five findings require a separate test correction proposal before BUILD.

### M2a.TEST r13

The coordinator relayed `APPROVE M2a.TEST r13` to `restaurant_tests` with handoff progress SHA-256 `464A34864C1F282E840A0AAE6F8EE502D34F2F4DDFE47E4C9EF3C7E9844BC993`. The author added 27 test rows. The live dish wire assertion extends an existing row. The following entries identify all four author-edited paths relative to `service/tests/Restaurant.Tests/`.

| File | Actual change | Closing SHA-256 |
|---|---|---|
| `RouteDispatchTests.cs` | Added the default-constructor popular handler probe and its case-sensitive list item check. Retained the injected precedence case. | `E5EBC8E5D04ABF5D8070CF406B02B585EB799FB06AF7F94DBBBE197553875D50` |
| `ApiHandlerTests.cs` | Added the exact unknown-route envelope assertion and extra-member regression fixture. | `92E687E107EC96BBAD5BB5438CC437E8C16D31DDDAD6411E96C3009BE45CAAEC` |
| `ApiContractTests.cs` | Updated the shared declaration matchers and added mutation, override and resolved-schema instance fixtures. | `A26B467813B7B1E6BD1DCBEA278BE27ACD948C15B18663E75E3957DC3A667C34` |
| `WireContractTests.cs` | Passed the serialized missing-dish response through the operation-specific 404 schema check after the existing proxy and error assertions. | `424258F1A1CD62A1C00746444A7AC0D316CE626D26944872FA81D8F63CD2A43D` |

| Service check | Exit | Observation |
|---|---:|---|
| Locked restore | 0 | All projects were up to date. |
| Nonincremental build before correction | 0 | Four projects built with zero warnings and errors. |
| First focused replay | 1 | 35 discovered, 18 passed, 17 failed, zero skipped. Each of the 16 declaration mutations and the extra unknown-body member was accepted. Six requiredness controls and all 12 r9 fixtures passed. |
| Nonincremental build after correction | 0 | Four projects built with zero warnings and errors. |
| Second focused replay | 0 | 38 discovered, 38 passed, zero skipped, including all three dish 404 instance controls. |
| Live dispatch probes | 1 | Three discovered, one passed, two failed. The exact default unknown-route check passed. The default and injected literal checks both expected 200 and received scaffold 404. |
| Live wire-error rows | 1 | Four discovered, four failed on missing operation-handler injection, zero skipped. The dish 404 response and its live schema comparison await BUILD. |
| Full suite | 1 | 221 discovered, 41 passed, 180 failed, zero skipped. The detailed output reconciled 70 missing RouteRegistry, 74 missing service/openapi.json, 34 missing injection support and two literal-route 404s. |

| Affected cases | Recorded outcome |
|---|---|
| `API-DISPATCH-LITERAL`, `API-DISPATCH-UNKNOWN` | The default literal call reached the public entry point and failed at status 404 before it could inspect the marker. The injected literal probe also received 404. The exact unknown-route and extra-member checks passed. |
| `API-DECL-POST-REGISTER`, `API-DECL-POST-DISHES`, `API-DECL-PUT-DISHES-BY-ID`, `API-OPENAPI-SCHEMAS` | All five Boolean mutations were rejected after correction. The 12 r9 fixtures passed in both replays, including registration HTTP 200 direct reference and target coverage. |
| `API-DECL-GET-USERS-BY-ID-PROFILE-IMAGE`, `API-DECL-PUT-ME-PROFILE-IMAGE`, `API-OPENAPI-SCHEMAS` | Duplicate-string oneOf was rejected for both operations. Duplicate anyOf and the preserved alternative controls passed. |
| `API-DECL-GET-LOCATIONS`, `API-DECL-POST-REGISTER`, `API-DECL-POST-TABLES`, `API-OPENAPI-SCHEMAS` | All four parameter and media-type mutations were rejected. All six final requiredness controls passed before and after the correction. |
| `API-DECL-GET-DISHES-BY-ID`, `API-WIRE-ERROR-OBJECT`, `API-OPENAPI-SCHEMAS` | All five incompatible dish 404 schema mutations were rejected. The independent instance checks accepted the canonical body, reported the absent required traceId at the root and accepted the extended body. The live wire row stopped at the injection prerequisite. |

The author closed at `2026-12-10T17:58:19.3850247Z`. The coordinator verified the same HEAD, handoff log hash, four test hashes and closing 30-file manifest `C5D16E291023EE846257BCA0E87D1CD93E3FAE70CE4AB6567AA19C644C169907`. The other 26 manifest inputs matched opening. The closing Git checks exited 0 with LF-to-CRLF notices for the five unstaged paths. Staged and untracked inventories were empty. The coordinator edited only `docs/build-progress.md`. All five test runs reported VSTest's private temporary-directory fallback. All counts and failure categories matched the approved forecast. Independent test review is pending.

### M2a.TEST-REVIEW r7

The coordinator relayed `APPROVE M2a.TEST-REVIEW r7` to `restaurant_reviewer` with handoff progress SHA-256 `6FE6F8B9AA5FB67F38FB0ABD22A145962B6151ED2F37A4B2B43EEF80DEFA797B`. The reviewer completed every approved check. Both registration case IDs reach the direct HTTP 200 JSON reference check and its target check. All 12 focused fixtures passed.

The reviewer mapped all 109 unique ledger IDs to authored cases. The test inventory and eight source tables agreed on all 69 method/template pairs, 51 public paths, 41 Cognito and 28 NONE operations, section counts, both location parameter mappings, and the success and error status sets. The reviewer inspected handler selection, captures, credentials, invocation isolation, faults and wire fields. The CSV, PDF and XLS tests check content, MIME type, base64 flag and the exact filename using first-row dates distinct from the request dates.

| Affected cases | Incorrect behavior the tests can accept | Source |
|---|---|---|
| `API-DISPATCH-LITERAL`, `API-DISPATCH-UNKNOWN` | Once injection exists, every known-route test uses the injected constructor. The default constructor could keep returning the scaffold 404 for every route and still pass its unknown-route test. That test also accepts extra JSON members alongside `error`. | [Dispatch harness](../service/tests/Restaurant.Tests/RouteDispatchTests.cs#L240), [default-constructor case and response assertion](../service/tests/Restaurant.Tests/ApiHandlerTests.cs#L19), [scaffold dispatch](../service/dnapp/lambdas/api-handler/Function.cs#L11), [plan](plans/M2a.md#dispatch-and-wire-contract) |
| `API-DECL-POST-REGISTER` request, `API-DECL-POST-DISHES`, `API-DECL-PUT-DISHES-BY-ID`, `API-OPENAPI-SCHEMAS` | One matching schema branch suffices for request and error checks. The matcher accepts a registration `firstName` declared as string or Boolean. It also accepts a `DishWrite` enum with a Boolean branch in addition to its documented integer and string branches. | [Request assertion](../service/tests/Restaurant.Tests/ApiContractTests.cs#L134), [branch matcher](../service/tests/Restaurant.Tests/ApiContractTests.cs#L637), [property check](../service/tests/Restaurant.Tests/ApiContractTests.cs#L681), [type check](../service/tests/Restaurant.Tests/ApiContractTests.cs#L695) |
| `API-DECL-GET-USERS-BY-ID-PROFILE-IMAGE`, `API-DECL-PUT-ME-PROFILE-IMAGE`, `API-OPENAPI-SCHEMAS` | The matcher accepts a profile-image `oneOf` with a URL object and two identical string branches. A valid string would match twice and violate the declaration's exactly-one requirement. | [Profile-image fixtures](../service/tests/Restaurant.Tests/ApiContractTests.cs#L213), [success matcher](../service/tests/Restaurant.Tests/ApiContractTests.cs#L640), [union expansion](../service/tests/Restaurant.Tests/ApiContractTests.cs#L653) |
| `API-DECL-GET-LOCATIONS`, `API-DECL-POST-REGISTER`, `API-DECL-POST-TABLES`, `API-OPENAPI-SCHEMAS` | An added required header on anonymous `GET /locations` passes the path and query comparison. The media checks accept an added XML registration request type or an added JSON response type on the documented plain-text tables 400. | [Request content](../service/tests/Restaurant.Tests/ApiContractTests.cs#L134), [parameters](../service/tests/Restaurant.Tests/ApiContractTests.cs#L432), [error content](../service/tests/Restaurant.Tests/ApiContractTests.cs#L450) |
| `API-DECL-GET-DISHES-BY-ID`, `API-WIRE-ERROR-OBJECT`, `API-OPENAPI-SCHEMAS` | The dish 404 wire fixture checks an object carrying an error string. Its OpenAPI check accepts a JSON string or any of four object shapes, allowing an incompatible declaration to pass. | [OpenAPI error assertion](../service/tests/Restaurant.Tests/ApiContractTests.cs#L465), [wire fixture](../service/tests/Restaurant.Tests/WireContractTests.cs#L169), [wire assertion](../service/tests/Restaurant.Tests/WireContractTests.cs#L194) |

| Service check | Exit | Observation |
|---|---:|---|
| Locked restore | 0 | All projects were up to date. |
| Nonincremental build | 0 | Four Debug `net10.0` assemblies built with zero warnings and zero errors. |
| Focused registration and alternative fixtures | 0 | 12 passed, zero failed or skipped. |
| `API-DISPATCH-LITERAL` | 1 | One discovered, one failed. Expected 200, received scaffold 404 at `RouteDispatchTests.cs:23`. |
| Full suite | 1 | 194 discovered, 15 passed, 179 failed and zero skipped. The 12 focused rows and all three scaffold cases passed. Of the 179 failures, 70 lacked the registry, 74 lacked OpenAPI, 34 lacked injection support and one received the literal-route 404. |

All three test runs reported VSTest's user-private temporary-directory fallback. No environment prerequisite blocked review. Passing runtime evidence for the 179 pre-implementation failures awaits BUILD.

The reviewer closed at `2026-12-10T14:01:07.8712305Z`. The coordinator verified HEAD, the four individual hashes including the handoff progress hash, and the 31-file manifest before recording results. All opening and closing Git checks exited 0 with LF-to-CRLF notices for the same two unstaged paths. The index and untracked inventory were empty. The coordinator edited only `docs/build-progress.md` during r7. The reviewer-authored source diff was empty. The five findings require a separate test correction proposal before BUILD.

### M2a.TEST r9

The coordinator relayed `APPROVE M2a.TEST r9` to `restaurant_tests` with handoff progress SHA-256 `87B954C2B415B1AD68DF51F4AD2779EBC664D4FE187DDE998A9C46186D30F0E2`. The author changed the declaration assertion used by `API-DECL-POST-REGISTER` and `API-OPENAPI-SCHEMAS` in `service/tests/Restaurant.Tests/ApiContractTests.cs`. The coordinator edited `docs/build-progress.md` for approval and results.

| Approved check | Exit | Observation |
|---|---:|---|
| Locked restore | 0 | All projects were up to date. |
| Pre-fix nonincremental build | 0 | Four projects built with zero warnings and zero errors. |
| Pre-fix mixed theory | 1 | At line 194, both the single-branch `oneOf` and `anyOf` returned true where false was expected. Two tests failed, zero passed and zero skipped. |
| Post-fix nonincremental build | 0 | Four projects built with zero warnings and zero errors. |
| Focused declaration fixtures and mixed theory | 0 | All 12 tests passed, with zero skipped. |
| `API-DISPATCH-LITERAL` | 1 | `GET /dishes/popular` returned 404 where its recorder should return 200. |
| Full suite | 1 | Of 194 tests, 15 passed, 179 failed and zero were skipped. VSTest reported using its user-private temporary directory. |

For both registration case IDs, the positive fixtures accepted the exact direct reference and its valid target with `nullable` omitted or false. The negative fixtures rejected a reference to a lookalike, a missing target, an inline object, an allOf wrapper, a non-object target, an optional message, a missing property definition, a Boolean message and a nullable string. Both mixed theory rows rejected single-branch and extra-Boolean wrappers and passed the `PUT /me`, profile-image and report controls. The 179 full-suite failures comprise 70 missing registry, 74 missing OpenAPI, 34 missing injection support and the one literal-route mismatch.

At author close (`2026-12-10T13:43:37.3652438Z`), HEAD and the handoff progress hash matched. Only the test file and this log had unstaged edits. The staged and untracked inventories were empty. The test diff had 82 insertions and 78 deletions. The coordinator verified the same inventory before recording these results. The Git whitespace check exited 0 with LF-to-CRLF notices for the two edited paths.

The closing test SHA-256 was `BCA864260FD50C0B7629CAB7B61993BF2968D0D45117D030A88DAE3EBAB735AC`. The closing 30-file author manifest was `655CDEED688F0DB84219F38F4824ECAB87575DCF67DF244F3CD65831136FE281`. Substituting the opening test hash reproduced the opening manifest, verifying the other 29 inputs. All observations matched r9. Independent test review is pending.

### M2a.PLAN-REVIEW r4 (fresh handoff)

The coordinator relayed `APPROVE M2a.PLAN-REVIEW r4` to `restaurant_reviewer`. Using pre-amendment commit `fde12903d8f0c4152e02211ceda0e8ee9788019f`, the reviewer found 109 ledger rows and 109 unique IDs in each version. The case-sensitive ID comparison returned zero differences. Exactly two definitions changed, and both retained their local and deployed evidence statuses.

| Case ID | Independent finding |
|---|---|
| `API-DECL-POST-REGISTER` | The HTTP 200 `application/json` declaration requires a direct reference to `#/components/schemas/Message` before resolution. Its object target must require a non-null string `message`. The plan covers wrong and broken references, inline schemas, `oneOf`, `anyOf` and `allOf` wrappers, and Boolean, optional or nullable message properties. |
| `API-OPENAPI-SCHEMAS` | The aggregate test calls the per-operation assertion. The amended definition applies the same registration rule and rejects even a single compatible union branch. The plan preserves both profile-image alternatives, report representations, other endpoints, registry, route, wire-format and error coverage. |

The future TEST scope matches the two inline positive assertions, six `RegistrationSuccessAllOf` rows and eight `RegistrationSuccessUnionParentType` rows in the test source. The TEST-REVIEW instructions cover all feasible independent checks, grouped findings, command exits, warnings, test counts, reconciled failure reasons and blocked prerequisites. BUILD requires a passing TEST-REVIEW.

At handoff and review close, HEAD was `73ab49539e849bc408379fb9ff522c7e26e44151`. All four input hashes matched. The progress SHA-256 at both checks was `F2B0FF5AA44D429C183EBE876A9A24984BC227CD7CD1CF34329B783ABC41ABB6`. The sole dirty path was the coordinator's unstaged `docs/build-progress.md`. The staged and untracked inventories were empty. All approved commands exited 0. The whitespace checks passed with Git's LF-to-CRLF notice for this log. The reviewer reported zero discrepancies and an empty reviewer-authored diff. The review ran zero tests, downloaded nothing and generated zero files. The coordinator recorded the result at `2026-12-10T13:17:58Z`.

### M2a.PLAN-REVIEW r4

The coordinator checked the opening baseline at `2026-12-10T12:55:36Z`. The actual HEAD was `73ab49539e849bc408379fb9ff522c7e26e44151`. Porcelain status and staged paths were empty, and the whitespace check passed. Each opening SHA-256 matched the proposal.

| Input | Observed SHA-256 |
|---|---|
| `docs/plans/M2a.md` | `12FE08A245A8E88E9BF07185499097ADDA42F260DF2D98D9724D94741C5A29DC` |
| `docs/acceptance-ledger.md` | `ADE7F177DD3D0F6811EF116CB0308FA9DF3C1D28A91E18E0A768F446E8CF8030` |
| `docs/build-progress.md` | `693C0C72D428E557ECA0EC6CF311BBEC1CB87DE5D0FA9FBAA5C260662E38C8B5` |
| `service/tests/Restaurant.Tests/ApiContractTests.cs` | `4CC0FD9E06FF9BBE2BFA7295827BC88BB3817DD0E403986D60C93BA9FCBEA121` |

With the plan and ledger clean against the new HEAD, the approved working-tree diff would be empty, and the ledger ID comparison would use the amended version as its baseline. The coordinator stopped before relaying approval. The reviewer produced no findings. Both case IDs and the independent coverage checks remain pending. Only the coordinator edited `docs/build-progress.md` to record this result. Zero tests ran.

### M2a.PLAN r4

The planner edited `docs/plans/M2a.md` and `docs/acceptance-ledger.md`. The coordinator edited `docs/build-progress.md` for approval, handoff and results. The ledger diff changed the definitions of `API-DECL-POST-REGISTER` and `API-OPENAPI-SCHEMAS`. It retained all 109 case IDs and their evidence statuses. The plan records the required reference and target, superseded matcher assertions, preserved endpoint coverage and the subsequent TEST-REVIEW procedure.

All eight planner checks exited 0. HEAD matched the opening baseline, the staged inventory was empty and `git diff --check` passed. Git issued LF-to-CRLF notices for the four modified tracked files. The two searches returned 109 ledger rows and the expected declaration and next-proposal text. The coordinator verified the two document diffs and all four hashes. The run generated zero files, downloaded zero packages and ran zero tests. The earlier test totals and review findings remain in their original entries.

| SHA-256 at planner close | Value |
|---|---|
| `docs/plans/M2a.md` | `12FE08A245A8E88E9BF07185499097ADDA42F260DF2D98D9724D94741C5A29DC` |
| `docs/acceptance-ledger.md` | `ADE7F177DD3D0F6811EF116CB0308FA9DF3C1D28A91E18E0A768F446E8CF8030` |
| `docs/build-progress.md` at handoff and through planner close | `0CFA92679759F0247594D8F332CFBD7463712E87BB3E8399E4B08BDC85A6521C` |
| `service/tests/Restaurant.Tests/ApiContractTests.cs` | `4CC0FD9E06FF9BBE2BFA7295827BC88BB3817DD0E403986D60C93BA9FCBEA121` |

### M2a.TEST-REVIEW r6

The coordinator relayed `APPROVE M2a.TEST-REVIEW r6` to `restaurant_reviewer`. Source inspection confirmed the eight r7 cases. For both `oneOf` and `anyOf`, the shared matcher rejects conflicting enclosing and branch types and accepts compatible types at the response root and inside `message`. [Regression theory](../service/tests/Restaurant.Tests/ApiContractTests.cs#L235)

**Correction required for `API-DECL-POST-REGISTER` and `API-OPENAPI-SCHEMAS`.** Both assertions accept the registration HTTP 200 schema below. Its enclosing object requires a Boolean `message`, while the referenced `Message` requires a string for the same property. No response satisfies both. When checking the branch, `ApplyUnionType` copies the enclosing `type` and its applicable `nullable` flag and drops `properties` and `required`. The branch therefore passes. Substituting `anyOf` gives the same verdict by inspection. [Registration assertion](../service/tests/Restaurant.Tests/ApiContractTests.cs#L141) · [Aggregate case](../service/tests/Restaurant.Tests/ApiContractTests.cs#L402) · [Branch traversal](../service/tests/Restaurant.Tests/ApiContractTests.cs#L658) · [Constraint copy](../service/tests/Restaurant.Tests/ApiContractTests.cs#L664)

```json
{
  "type": "object",
  "required": ["message"],
  "properties": {"message": {"type": "boolean"}},
  "oneOf": [{"$ref": "#/components/schemas/Message"}]
}
```

The reviewer stopped at this finding. The remaining coverage inspection, locked restore, nonincremental build and three test commands are pending. The review ran zero tests, downloaded nothing and generated zero files. The reviewer-authored diff was empty. Only the coordinator edited `docs/build-progress.md` for approval and results.

At reviewer handoff (`2026-12-10T10:14:09.3872644Z`) and close (`2026-12-10T10:14:25.8571674Z`), HEAD, the clean index, all five working-tree paths, the 31-file manifest and the contract-test hash matched the approved baseline. The handoff progress SHA-256 was `1F26796521DB9F7828F8597E1F2837323631F89A6E15B40933BA611667227A82` at both checks. All Git inventory, hash and source-read commands exited 0. The whitespace check emitted LF-to-CRLF notices for the two tracked edits. The coordinator verified the same inventory and hashes before recording these results.

The next step is a separate M2a.TEST r8 proposal from `restaurant_tests`. The first regression should reject the conflicting Boolean and string property definitions above and accept matching string definitions for both union keywords.

### M2a.TEST r7

The coordinator relayed `APPROVE M2a.TEST r7` to `restaurant_tests`. The author edited `service/tests/Restaurant.Tests/ApiContractTests.cs`. The coordinator edited `docs/build-progress.md` for approval and results.

The assertion shared by `API-DECL-POST-REGISTER` and `API-OPENAPI-SCHEMAS` now applies the enclosing type when it checks a union branch. Each row below produced the same result for `oneOf` and `anyOf`, for eight tests in total. [Regression theory](../service/tests/Restaurant.Tests/ApiContractTests.cs#L235) · [Enclosing type constraint](../service/tests/Restaurant.Tests/ApiContractTests.cs#L661)

| Location | Enclosing type and single branch | Before fix | After fix |
|---|---|---|---|
| Required `message` | Boolean parent, string branch | Accepted | Rejected |
| Required `message` | String parent, string branch | Accepted | Accepted |
| Response root | Boolean parent, referenced `Message` object | Accepted | Rejected |
| Response root | Object parent, referenced `Message` object | Accepted | Accepted |

| Approved check | Exit | Observation |
|---|---:|---|
| Locked restore | 0 | All projects were up to date. |
| Pre-fix nonincremental build | 0 | Four projects built with zero warnings and errors. |
| Pre-fix regression | 1 | Four compatible rows passed. The four contradictory rows expected false and received true at line 258. Zero skipped. |
| Post-fix nonincremental build | 0 | Four projects built with zero warnings and errors. |
| Post-fix focused tests | 0 | All 16 rows passed. |
| Literal-route probe | 1 | `GET /dishes/popular` expected HTTP 200 and received HTTP 404. |
| Full suite | 1 | 198 tests, 19 passed, 179 failed and zero skipped. |

The 179 expected failures comprised 70 missing registry, 74 missing OpenAPI, 34 missing injection and one literal route. VSTest reported using its user-private temporary directory. All observations matched the approved expectations.

At handoff (`2026-12-10T10:04:15.4889883Z`) and author close (`2026-12-10T10:06:00.4838870Z`), HEAD, the clean index, the five working-tree paths and the handoff progress hash matched. The progress hash was `C980A9DF3753AD4B571289AAF00E5D7BC5E571422BDEBCBF7086961B004B6349`. The closing contract-test hash was `4CC0FD9E06FF9BBE2BFA7295827BC88BB3817DD0E403986D60C93BA9FCBEA121`. The 30-file author manifest was `4E88A3EADA42C766E9221D89B245E6A474619168FDCD9622F5053CD4963AA5C5`. The coordinator verified the same inventory and hashes before this entry, including a match on the other 29 manifest inputs. All closing checks exited 0. Git emitted LF-to-CRLF notices for the two tracked edits.

Independent review of the correction, the remaining coverage inspection and replay are pending. The next step is a separate M2a.TEST-REVIEW r6 proposal from `restaurant_reviewer`.

### M2a.TEST-REVIEW r5

The coordinator relayed `APPROVE M2a.TEST-REVIEW r5` to `restaurant_reviewer`. By inspection, the r6 matcher intersects the nullable flags on typed `allOf` parts. For a required string `message`, it accepts both mixed flag orders and rejects two nullable definitions. [Nullability calculation](../service/tests/Restaurant.Tests/ApiContractTests.cs#L569)

**Correction required for `API-DECL-POST-REGISTER` and `API-OPENAPI-SCHEMAS`.** Both cases check the HTTP 200 registration schema through the same assertion. A required `message` property with the schema below cannot hold any value. The enclosing type requires a Boolean and the only branch requires a string. The matcher accepts the string branch and returns before checking the enclosing type. Substituting `anyOf` produces the same verdict. [Declaration assertion](../service/tests/Restaurant.Tests/ApiContractTests.cs#L141) · [Aggregate case](../service/tests/Restaurant.Tests/ApiContractTests.cs#L362) · [Union return](../service/tests/Restaurant.Tests/ApiContractTests.cs#L644) · [Enclosing type check](../service/tests/Restaurant.Tests/ApiContractTests.cs#L650)

```json
{"type":"boolean","oneOf":[{"type":"string"}]}
```

The reviewer stopped at this finding. The remaining coverage inspection, locked restore, build and three test commands are pending. This review ran zero tests, downloaded nothing and generated zero files. The reviewer-authored diff was empty. Only the coordinator edited `docs/build-progress.md` for approval and results.

At handoff (`2026-12-10T09:50:42.1691122Z`) and close (`2026-12-10T09:51:02.6476680Z`), HEAD, the clean index, all five working-tree paths, the 31-file manifest and the contract-test hash matched the approved baseline. The handoff progress SHA-256 was `9C9272EDF5F04FF532D69D79F7658D643F9F1ACAFFBBE90268BA0ABC9125C8DE` at both checks. The Git inventory, file hash checks and source reads with `rg -n` and `Get-Content` exited 0. The whitespace check emitted LF-to-CRLF notices for the two tracked edits.

The next proposal is M2a.TEST r7 from `restaurant_tests`. The first pending regression checks the required `message` with both `oneOf` and `anyOf`. Reject the conflicting Boolean parent and string branch. Accept a string parent with a compatible string branch.

### M2a.TEST r6

The coordinator relayed `APPROVE M2a.TEST r6` to `restaurant_tests` with handoff progress SHA-256 `9E9A923970DD7C5A7AEB9BB4814B9FEEF509DE7C910F2985978399BC1A16A1D2`. The test author edited `service/tests/Restaurant.Tests/ApiContractTests.cs`. The coordinator edited `docs/build-progress.md` for approval and results.

The cases `API-DECL-POST-REGISTER` and `API-OPENAPI-SCHEMAS` share the HTTP 200 registration assertion. Both `allOf` branches require a string `message`. The fixed matcher accepts the non-null string contract in either mixed order and rejects the schema when both definitions allow null. [Regression rows](../service/tests/Restaurant.Tests/ApiContractTests.cs#L227)

| First nullable flag | Second nullable flag | Expected verdict | Before fix | After fix |
|---|---|---|---|---|
| false | true | Accept | Rejected | Accepted |
| true | false | Accept | Accepted | Accepted |
| true | true | Reject | Rejected | Rejected |

| Approved check | Exit | Observation |
|---|---:|---|
| Locked restore | 0 | All projects were up to date. |
| Pre-fix nonincremental build | 0 | Four projects built with zero warnings and errors. |
| Pre-fix registration regression | 1 | Five passed, one failed, zero skipped. The assertion at line 255 expected true and received false for the first mixed order. |
| Post-fix nonincremental build | 0 | Four projects built with zero warnings and errors. |
| Post-fix focused tests | 0 | All eight passed, including all six registration rows and the existing `oneOf` and `anyOf` controls. Zero skipped. |
| `API-DISPATCH-LITERAL` | 1 | `GET /dishes/popular` returned 404 where the test expects 200. |
| Full suite | 1 | 190 discovered, 11 passed, 179 failed and zero skipped. Failures comprised 70 missing registry, 74 missing OpenAPI, 34 missing injection and one literal route. |

At handoff (`2026-12-10T09:15:47.4026155Z`) and close (`2026-12-10T09:17:30.2373639Z`), HEAD, the clean index, the five working-tree paths and the handoff progress hash matched. All author inventory commands exited 0. The whitespace check emitted LF-to-CRLF notices for the two tracked edits. The closing contract-test SHA-256 was `977CC2DC8DB0D31FD8224D7CCBC762E71490349B725ABF07F2280A837B396896`. The 30-file author manifest was `9056D0390177BDCBF99080476E06B783CAB338CFB963C31E054F620F9387F27B`. Substituting the opening test-file hash reproduced the opening manifest and verified the other 29 inputs.

Each Lambda project contained four files in `bin/` and 22 in `obj/` at close. The test project contained 107 and 23 respectively. VSTest reported using its user-private temporary directory. All observations matched the proposal. Independent test review is pending.

### M2a.TEST-REVIEW r4

The coordinator relayed `APPROVE M2a.TEST-REVIEW r4` with handoff progress SHA-256 `0735BD4F9BD66B11371A9CD0D290A5084EDC9718F9428E7BF8B9CFFD811F6B99`. The reviewer confirmed by source inspection that the corrected matcher rejects a Boolean and a string in either order and accepts two strings. [Three regression rows](../service/tests/Restaurant.Tests/ApiContractTests.cs#L227)

**Correction required for `API-DECL-POST-REGISTER` and `API-OPENAPI-SCHEMAS`.** Both cases use the same matcher for the registration HTTP 200 response. Consider two `allOf` branches that each require a string `message`. One explicitly sets `nullable: false`, the other `nullable: true`. A value must satisfy both branches, so their intersection permits only non-null strings in either order. The matcher overwrites the first nullability flag with the second. It rejects the valid schema with `true` last and accepts it with `false` last. [Declaration assertion](../service/tests/Restaurant.Tests/ApiContractTests.cs#L141) · [Aggregate assertion](../service/tests/Restaurant.Tests/ApiContractTests.cs#L358) · [Flag overwrite](../service/tests/Restaurant.Tests/ApiContractTests.cs#L559) · [Nullability check](../service/tests/Restaurant.Tests/ApiContractTests.cs#L631)

The reviewer stopped at the finding. The remaining case inspection and all five .NET commands are pending. This review ran zero tests, downloaded nothing and generated zero files. The reviewer-authored diff was empty. Only the coordinator edited `docs/build-progress.md`.

At handoff (`2026-12-10T08:53:39.7846378Z`) and close (`2026-12-10T08:54:06.2419859Z`), HEAD, the clean index, all five working-tree paths, the 31-file manifest, the contract-test hash and the handoff progress hash matched. All reviewer inventory commands exited 0. The whitespace check emitted LF-to-CRLF notices for the two tracked edits.

The next proposal is M2a.TEST r6 from `restaurant_tests`. The first pending check covers both orders of the mixed nullability flags and a control with two nullable strings. The matcher should accept both mixed orders for the required non-null registration message and reject the schema that permits null in both branches.

### M2a.TEST r5

The coordinator relayed `APPROVE M2a.TEST r5` with handoff progress SHA-256 `139DB1934CAEBE447CD497E59BA13B0E99F238E87809D6C415ADE5CBBCC8E88C`. The test author ran all four approved local commands. Results matched the proposal.

| Check | Exit | Observation |
|---|---:|---|
| Nonincremental solution build | 0 | All four projects built in 12.61 seconds with zero warnings and zero errors. |
| Focused schema tests | 0 | Five passed, zero failed, zero skipped. The shared success assertion used by `API-DECL-POST-REGISTER` and `API-OPENAPI-SCHEMAS` rejected Boolean then string and string then Boolean for the required registration `message`. It accepted two strings. The `oneOf` and `anyOf` regression rows both passed. |
| `API-DISPATCH-LITERAL` | 1 | `GET /dishes/popular` returned 404. The test expects 200. |
| Full suite | 1 | Of 187 tests, eight passed, 179 failed and zero were skipped. The three M1 tests and all five schema rows passed. The failures comprised 70 missing route registry, 74 missing `service/openapi.json`, 34 missing operation-handler injection and one literal route. |

At close (`2026-12-10T08:31:16.9626781Z`), HEAD, the clean index and all five working-tree paths matched handoff. The handoff progress hash matched. The test-file hash remained `8004233CF99A89E3EB0C9ECB378186C417EDE566A9DE140F2E07EB59F3671C2A` and the 30-file manifest remained `1728C0EE185CF05484B7EDBC927D90EEC949BE189B722FA0D8382CA3C5B47BF6`. All author inventory commands exited 0. The whitespace check emitted LF-to-CRLF notices for the two tracked edits.

The build emitted four DLLs. Each Lambda project contained four files in `bin/` and 22 in `obj/` at close. The test project contained 107 and 23 respectively. VSTest reported using its user-private temporary directory. The author source diff was empty. The coordinator edited `docs/build-progress.md` to record approval and results. Independent test review is pending. The production OpenAPI document and dispatch behavior await BUILD.

### M2a.TEST r4

The coordinator relayed `APPROVE M2a.TEST r4` with handoff progress SHA-256 `2EF8785DBAE22B0B15AB4F5E4C808BFA3E012745F44058A7E3C1A7F8D668E342`. The test author reported the following local results for the schema assertion shared by `API-DECL-POST-REGISTER` and `API-OPENAPI-SCHEMAS`.

| Check | Exit | Observation |
|---|---:|---|
| Locked restore | 0 | Restore succeeded. |
| Initial nonincremental build | 0 | All four projects built with zero warnings and zero errors. |
| Three regression rows before the matcher edit | 1 | Boolean then string was accepted (expected rejection). String then Boolean was rejected. Two string declarations were accepted. One failed, two passed. |
| Build and tests after the matcher edit | Pending | The author hit a workspace usage limit before returning a report for these commands. |

On resumption at 2026-12-10T06:00Z the coordinator found both the three-row theory and the matcher edit in `service/tests/Restaurant.Tests/ApiContractTests.cs`, SHA-256 `8004233CF99A89E3EB0C9ECB378186C417EDE566A9DE140F2E07EB59F3671C2A`. Repeated property definitions are grouped under `allOf`. The matcher checks explicit types for compatibility. The 30-file manifest was `1728C0EE185CF05484B7EDBC927D90EEC949BE189B722FA0D8382CA3C5B47BF6`. Substituting the opening test-file hash reproduced the opening digest, confirming the other 29 inputs matched. HEAD, index, five dirty paths and the handoff log hash also matched. The Git whitespace check exited 0 with LF-to-CRLF notices for the two tracked edits.

The two paths changed during r4 were the test file and this log. The post-fix build, focused rows, literal probe and full-suite counts still require evidence. Independent review remains pending.

### M2a.TEST-REVIEW r3

The coordinator relayed `APPROVE M2a.TEST-REVIEW r3` with handoff progress SHA-256 `92BBDD03522B994E410ED57B96C9FF465E9D0D8EACBD5BA93392FB4D9DC7ADFF`. At handoff (`2026-12-09T18:52:07Z`) and close (`2026-12-09T18:52:43Z`), HEAD, the clean index, five dirty paths, 31-file manifest, corrected test hash and handoff log hash matched. All reviewer Git checks exited 0. The whitespace check emitted LF-to-CRLF notices for the two tracked edits.

**Correction required for `API-DECL-POST-REGISTER` and `API-OPENAPI-SCHEMAS`.** Source inspection confirmed that the corrected matcher checks every nested `oneOf` and `anyOf` branch for the registration message. In `allOf`, however, the matcher overwrites an earlier definition of the same property. If two object schemas both require `message`, the first as a Boolean and the second as a string, their composition cannot admit any response. The matcher retains the string definition and accepts the composition for the registration HTTP 200 response. Both ledger cases reach this assertion. [Property overwrite](../service/tests/Restaurant.Tests/ApiContractTests.cs#L528) · [Declaration assertion](../service/tests/Restaurant.Tests/ApiContractTests.cs#L141) · [Aggregate schema assertion](../service/tests/Restaurant.Tests/ApiContractTests.cs#L335) · [Registration contract](build-plan/api-contract.md#accounts-and-profiles)

The reviewer stopped at this finding. The remaining case inspection and all five .NET commands are pending. This review ran zero tests, downloaded nothing, generated zero files and produced an empty reviewer-authored diff. The coordinator edited only `docs/build-progress.md`. The next proposal is M2a.TEST r4 from `restaurant_tests`. The first check is that both ledger cases reject incompatible declarations of `message` under `allOf` in either order and accept a compatible composition.

### M2a.TEST r3

The coordinator relayed `APPROVE M2a.TEST r3` with handoff progress SHA-256 `F51730C45C6E1C162BE52ABF352F479764548F1F0293DB4C283D8FDF6164C61C`. The author changed `service/tests/Restaurant.Tests/ApiContractTests.cs`. The coordinator changed `docs/build-progress.md`.

| Check in execution order | Exit | Observation |
|---|---:|---|
| Locked restore | 0 | All projects were up to date. |
| Initial nonincremental build | 0 | Four projects built with zero warnings and zero errors. |
| Focused theory before matcher correction | 1 | Both `oneOf` and `anyOf` failed at line 206. The assertion expected false and received true for the required `message` property permitting a string or Boolean. |
| Nonincremental build after matcher correction | 0 | Four projects built with zero warnings and zero errors. |
| Focused theory after matcher correction | 0 | Both rows passed. Each accepted a string and a single string branch, and rejected a mixed union in either order, a nested Boolean and an empty union. The root, profile-image and report controls passed in both rows. |
| `API-DISPATCH-LITERAL` | 1 | `GET /dishes/popular` returned 404 where its test expects 200. |
| Full suite | 1 | 184 total, 5 passed, 179 failed, 0 skipped. The failures comprised 70 missing registry, 74 missing OpenAPI, 34 missing injection and one literal route. All three M1 tests passed. |

Both focused rows exercised the success-content matcher shared by `API-DECL-POST-REGISTER` and `API-OPENAPI-SCHEMAS`. Their assertions against the production OpenAPI document await BUILD. VSTest reported use of its user-private temporary directory. The author's handoff and closing Git checks exited 0 with the same HEAD, clean index and five dirty paths. The whitespace check emitted LF-to-CRLF notices for the two tracked edits. Closing test SHA-256 was `D901644825F5773743C802A9CA23F9D6E0D759B89C48E438DA81706D79CEDAF8`. All nine other handoff hashes matched. The first pending independent check is the review of the corrected matcher and its two regression rows.

### M2a.TEST-REVIEW r2

The coordinator relayed `APPROVE M2a.TEST-REVIEW r2` to `restaurant_reviewer` with handoff progress SHA-256 `CF5C28251C5F01D15BE0103BB4B9DF87AB36F439A792FF2BCCCD44E22C65BBA8`. The reviewer confirmed that the manifest count in the proposal was incorrect. Its digest covered all 30 manifest inputs, including 19 service files. The progress log was the 31st input and matched its separate hash.

**Correction required for `API-DECL-POST-REGISTER` and `API-OPENAPI-SCHEMAS`.** Source inspection confirmed that the corrected matcher checks each alternative at the response root. The theory covers the extra root Boolean and the documented profile-image and report alternatives. Object properties go through recursive `Matches` calls. For a required `message` with a `oneOf` or `anyOf` of string and Boolean, the string branch satisfies `union.Any(...)`. Both cases would accept a schema permitting `{"message":true}` for a successful registration. [Union matching](../service/tests/Restaurant.Tests/ApiContractTests.cs#L567) · [Object properties](../service/tests/Restaurant.Tests/ApiContractTests.cs#L597) · [Registration contract](build-plan/api-contract.md#accounts-and-profiles)

The reviewer stopped at this finding. The remaining case review, restore, build, both focused test commands and full-suite replay are pending. The first pending check is that both union keywords reject a Boolean alternative inside `message` and accept the documented string while preserving valid profile-image and report alternatives.

At `2026-12-09T18:18:07.6583016Z`, HEAD, the clean index, five dirty paths, manifest, corrected test hash and handoff log hash matched. All four reviewer Git checks exited 0 at handoff and close. The whitespace check emitted LF-to-CRLF notices for the two tracked edits. Only the coordinator edited `docs/build-progress.md` during this step. The reviewer authored zero changes, downloaded nothing and generated zero files.

### M2a.TEST r2

The coordinator relayed `APPROVE M2a.TEST r2` to `restaurant_tests` with handoff progress SHA-256 `FB48573D200BBC6A76A2ED30BCAA14A20B29A1EB6C3356AA72CD32EFDB3980FA`. The two changed paths for this revision were `service/tests/Restaurant.Tests/ApiContractTests.cs` and this progress log. The test file's closing SHA-256 was `0C327127A437C123CAB29F52D816092D171D006D67950B9E66C657A5AFA77B39`.

| Check | Exit | Observed result |
|---|---:|---|
| Locked restore | 0 | All projects up to date. |
| Nonincremental build | 0 | Four projects built, zero warnings and zero errors. |
| Focused success-schema theory | 0 | Both rows passed, zero skipped. For both `oneOf` and `anyOf`, registration accepted `Message` and rejected the additional Boolean. Profile-image controls accepted either branch order and rejected missing or extra shapes. Report controls accepted both JSON row arrays with a separate plain-text response and rejected the text alternative under JSON. |
| `API-DISPATCH-LITERAL` | 1 | `GET /dishes/popular` returned 404 where the test expects 200. |
| Full xUnit suite | 1 | 184 tests, five passed, 179 failed and zero skipped. The three M1 tests and both focused rows passed. The failures comprised 70 missing registry observations, 74 missing OpenAPI observations, 34 missing injection observations and one literal route. |

Each test invocation reported that VSTest selected its user-private temporary directory. The test author verified the closing inventory at the opening HEAD with a clean index and the same five working-tree paths. The nine other input hashes matched handoff. The Git whitespace check exited 0 with LF-to-CRLF notices for the progress log and `ApiHandlerTests.cs`. All results matched the proposal.

The focused checks used synthetic schemas. The two ledger cases `API-DECL-POST-REGISTER` and `API-OPENAPI-SCHEMAS` still await the production OpenAPI document. The first pending independent check is for `restaurant_reviewer` to inspect the corrected assertion and its positive and negative controls, then resume the remaining M2a test review.

### M2a.TEST-REVIEW r1

The coordinator relayed `APPROVE M2a.TEST-REVIEW r1` to `restaurant_reviewer` with handoff progress SHA-256 `925B97BB317E3A4507FF13D73690652684923977B0F64D37DDBE5D554AC8F444`. The reviewer read the tracked test diff, all three untracked test files, the plan, the ledger and the API contract.

| Case | Source observation | Consequence |
|---|---|---|
| `API-DECL-POST-REGISTER` | `docs/build-plan/api-contract.md:57` and `docs/acceptance-ledger.md:17` specify HTTP 200 with a `Message` object containing a string `message`. The fixture in `service/tests/Restaurant.Tests/ApiContractTests.cs:27` expects `Message`. The schema matcher at line 459 accepts `oneOf` or `anyOf` when any branch matches. | The assertion accepts a union of the specified object and an undeclared Boolean. |
| `API-OPENAPI-SCHEMAS` | The aggregate check at `service/tests/Restaurant.Tests/ApiContractTests.cs:237` uses the same assertion. | The aggregate check also accepts the extra branch. |

The reviewer stopped at this source finding. Opening and closing Git inventory and SHA-256 checks exited 0. HEAD, the clean index, the five working-tree paths and the 19 input hashes checked by the reviewer matched the handoff. `git diff --check` exited 0 with LF-to-CRLF notices for the two tracked edits. The reviewer changed zero paths and generated zero files. Only the coordinator edited `docs/build-progress.md` during this step.

The .NET restore, build, literal probe and full-suite replay were not run. The first pending check is that the registration assertion rejects the extra Boolean branch and still accepts documented alternatives for operations that allow them. The rest of the 109-case review is open. The next step is a separate M2a.TEST r2 correction proposal from `restaurant_tests`.

### M2a.TEST r1

The coordinator relayed `APPROVE M2a.TEST r1` to `restaurant_tests` with handoff progress SHA-256 `24A5A9C64C89CAF2F39C3DCA033E4BAB40A59FA7DD93CF7FFBB58365886B7E29`. The test author reported these local results.

| Approved command | Exit | Observation |
|---|---:|---|
| Locked solution restore | 0 | Restore succeeded. |
| Nonincremental solution build | 0 | Four projects built, 0 warnings, 0 errors. |
| Filtered test, `CaseId=API-DISPATCH-LITERAL` | 1 | The public Lambda received `GET /dishes/popular`. The status assertion reported expected 200, actual 404. |
| Full xUnit project, detailed console logger | 1 | 182 total, 3 passed, 179 failed, 0 skipped. The three M1 handler tests passed. |
| `git diff --check` | 0 | Git emitted LF-to-CRLF notices for the two modified tracked files. |
| Git status with all untracked files | 0 | The index was clean. Git showed the five paths listed below. |

Across the 109 case IDs in the [M2a ledger](acceptance-ledger.md), `API-DISPATCH-UNKNOWN` passed. Each of the other 108 case IDs had one or more failing tests. The full run includes separate registry and OpenAPI observations for each declaration and separate public and handler checks for both location mappings.

| First failing observation | Failed xUnit tests |
|---|---:|
| Registry unavailable, including 69 declaration checks | 70 |
| Public OpenAPI file absent, including 69 declaration checks and both location mappings | 74 |
| Operation-handler injection unavailable for dispatch, credentials, faults, wire fixtures and both location captures | 34 |
| Literal route returned 404 | 1 |

The three download tests stopped at the missing operation-handler injection point. Their filename, MIME, encoding and content assertions await implementation. VSTest selected its user-private temporary directory on both invocations because `VSTEST_ARTIFACTS_DIRECTORY` was unset.

| Actual path | Change | SHA-256 at author handoff or close |
|---|---|---|
| `service/tests/Restaurant.Tests/ApiContractTests.cs` | Added by test author | `FFB85498E826091AC121B497F66E09BA98DB37C486060B91CC1632085268FFEB` |
| `service/tests/Restaurant.Tests/RouteDispatchTests.cs` | Added by test author | `CEC531AF1AE46D6BA3D6711DBED3B806BAB0AA0D5F8ED252FA726086E33241A3` |
| `service/tests/Restaurant.Tests/WireContractTests.cs` | Added by test author | `C6650243EBA5089928233BEE0B3B4ADE86DA1F971914571A131850F213FC3219` |
| `service/tests/Restaurant.Tests/ApiHandlerTests.cs` | Edited by test author | `F5BD448FC14B522FA0D68913968472D9159FF04D9F873AA8A311CDD2922F4270` |
| `docs/build-progress.md` | Edited by coordinator for approval and results | Matched the handoff hash before this closing entry. |

The coordinator confirmed the closing inventory at `2026-12-09T15:51:25Z`. The next proposed step is an independent test review before product implementation.

### M2a.PLAN-REVIEW r3

The independent reviewer found exactly one definition for each case. Each first fixture row specifies `startDate=2030-12-01` and `endDate=2030-12-07`. Each expected response requires the complete `Content-Disposition` filename parameter derived from those dates and the format extension. The filename rule appears at line 332 of the [API contract](build-plan/api-contract.md#report-download-example) and line 19 of the [M2a plan](plans/M2a.md#dispatch-and-wire-contract).

| Case | Ledger line | Exact filename confirmed |
|---|---:|---|
| `API-WIRE-CSV` | 207 | `report_2030-12-01-2030-12-07.csv` |
| `API-WIRE-PDF` | 208 | `report_2030-12-01-2030-12-07.pdf` |
| `API-WIRE-XLS` | 209 | `report_2030-12-01-2030-12-07.xls` |

The coordinator relayed `APPROVE M2a.PLAN-REVIEW r3` and the handoff progress SHA-256 `AAA2F1947A4C711BBEFE750582C62E107E3572A15D5542A02DB45F134E297C9F`. At handoff and close, the reviewer confirmed HEAD, the clean index, the three dirty paths and all four handoff hashes. All eight reviewer commands exited 0. The coordinator confirmed the closing inventory at `2026-12-09T14:46:14Z` before recording the results. Only the coordinator edited `docs/build-progress.md`. The reviewer-authored diff was empty. Downloads, generated files and test runs were zero. Runtime and deployed observations remain pending.

### M2a.PLAN r3

The coordinator relayed `APPROVE M2a.PLAN r3` to `restaurant_planner` with handoff progress SHA-256 `5C0D78D4F1B5B57B0C084BFA799D0E645FE53DA8B31A4DA49FFB50C30B331611`. The planner edited `docs/acceptance-ledger.md`. The coordinator recorded the approval and result in `docs/build-progress.md`.

Each of the three ledger fixtures specifies `startDate=2030-12-01` and `endDate=2030-12-07` on its first row. The planner and coordinator checked each exact filename in the resulting definitions.

| Case | Expected `Content-Disposition` filename | Definition check |
|---|---|---|
| `API-WIRE-CSV` | `report_2030-12-01-2030-12-07.csv` | Passed |
| `API-WIRE-PDF` | `report_2030-12-01-2030-12-07.pdf` | Passed |
| `API-WIRE-XLS` | `report_2030-12-01-2030-12-07.xls` | Passed |

At the closing check on `2026-12-09T14:34:59.4666381Z`, the ledger SHA-256 matched the approved `A80131C756EAEDC359470461C4A41F4AAA7E22F40E6634813B91C6A5D9885D6A`. The plan and contract matched their opening hashes and this log matched its handoff hash. HEAD, the clean index and the dirty paths matched the opening inventory. All checks exited 0. `git diff --check` printed an LF-to-CRLF notice for this log. The planner reported zero downloads and generated files. All three runtime observations and independent review remain pending.

### M2a.PLAN-REVIEW r2

The independent reviewer selected contiguous operation table rows and found 69 unique method/path pairs in each of the contract, plan, acceptance ledger and roadmap. The eight group counts were 9, 16, 6, 8, 9, 13, 3 and 5. All 51 templates, 41 Cognito operations, 28 NONE operations and implementation owners matched. Both public `{id}` mappings preserve `locationId=L` at the handler. The location-dish DELETE also preserves `dishId=salad`. The plan's request, success and rejection cells matched all 69 contract rows.

All 109 ledger definitions had unique IDs and eight populated columns. They include 69 declarations and 40 other cases. All local observations are pending. The ledger marks 107 deployed observations pending and two injected handler faults inapplicable. The scaffold's default 404 supports the planned first failure for `GET /dishes/popular`. The existing test covers `GET /missing-fixture`. The reviewer inspected the planned restore, build and test commands as text.

**Correction required before M2a.TEST.** `API-WIRE-CSV`, `API-WIRE-PDF` and `API-WIRE-XLS` check only the filename extension in `Content-Disposition`. A filename such as `wrong.pdf` would satisfy the PDF filename criterion. The contract and plan require `report_<first-row-start>-<first-row-end>.<extension>`. The first pending check is an exact filename assertion for each format using known first-row dates. The next proposal belongs to `restaurant_planner`. [Ledger cases](acceptance-ledger.md#wire-representations) · [Download contract](build-plan/api-contract.md#report-download-example) · [Plan](plans/M2a.md#dispatch-and-wire-contract)

The coordinator relayed `APPROVE M2a.PLAN-REVIEW r2` and the handoff progress SHA-256 `959603EFC5F8FD925F35E4F96B0E88FAA20CDE07C3E001C3561DB0E3A10BB843`. All six Git commands exited 0 at handoff and reviewer close. At `2026-12-09T12:53:44.6076453Z`, the progress hash, HEAD, clean index, both planner document hashes and the 16-input manifest matched the handoff. The coordinator confirmed the same inventory before recording this result. The only path edited in this attempt was `docs/build-progress.md`, by the coordinator. Git listed the two pre-existing untracked planner documents and emitted an LF-to-CRLF notice for the progress log. The reviewer-authored diff was empty. Downloads, generated files and build outputs were zero.

### M2a.PLAN-REVIEW r1

The coordinator relayed `APPROVE M2a.PLAN-REVIEW r1` and the handoff progress SHA-256 `431ED32BFF8DE8F656D214D47126A8C6123E866D3F0ABF27D9737EF94327BC6A` to the independent reviewer. At handoff and close, all six Git commands exited 0. HEAD, index, dirty paths, both planner document hashes, the progress hash and the 16-file supporting manifest matched the approved handoff. Git printed its LF-to-CRLF notice for the progress log.

The in-memory comparison included prose containing an HTTP operation. It selected 70 candidates from the contract, 70 from the plan, 69 from the ledger and 69 roadmap assignments. It then failed while reading a missing gateway field. The reviewer stopped at `2026-12-09T12:37:58Z`. The candidate counts cannot establish a discrepancy in the plan or ledger.

The reviewer authored zero changes and generated zero files. The coordinator edited only `docs/build-progress.md` to record approval and results. The first pending check is the independent comparison of all 69 API declarations across the eight source tables, plan, ledger and roadmap. The remaining coverage and scaffold checks are pending. A separate M2a.PLAN-REVIEW r2 proposal from `restaurant_reviewer` must specify how to select only operation table rows.

### M2a.PLAN r2

The planner received `APPROVE M2a.PLAN r2` and the handoff progress hash `D8D9C86C600C955F96521234D41AC3CE2378304399C0C32ECC62EB6244A5D2C7`. The two additions and the coordinator's progress edit were the only changed paths.

| Planner addition | Read-back result | Closing SHA-256 |
|---|---|---|
| `docs/plans/M2a.md` | All 69 source operations mapped to handler and public templates, feature owners, wire contracts, rejections and eventual effects. | `EA1A6B7FD33ABBE1630FB7999D1113AC1A53E3928AF66ABA9BC8C7621A75684C` |
| `docs/acceptance-ledger.md` | 109 unique IDs in eight-column rows. These comprise 69 declaration cases and 40 other cases. All 109 local results are Pending. | `6BC0591800E465C2EB14C60F50DE600DD117E5A6CD434E87655D090A7E5E2397` |

The planner and coordinator each compared the two documents with the eight operation tables. Each document matched all 69 method/path pairs, 51 path templates and their access settings (41 Cognito and 28 NONE). Section counts were 9, 16, 6, 8, 9, 13, 3 and 5. The location dish DELETE and all-tables GET use the required public `id` and pass `locationId` to the handler. All other template names matched exactly.

At the inventory check on 2026-12-09T11:02:41.2041582Z, the progress file still matched its handoff hash. All four Git checks exited 0, with one tracked edit, the two untracked additions and a clean index. Git emitted its LF-to-CRLF notice for this log. The document comparisons found zero discrepancies. Runtime and deployed observations are pending. The next proposal is M2a.PLAN-REVIEW r1 from `restaurant_reviewer`.

### M2a.PLAN r1

The coordinator relayed `APPROVE M2a.PLAN r1` and the progress-file SHA-256 `BCD37AD6623EEF37E41EFDEBF33716DDE54EC335B396D018998E97016C29DB64` to the author. The planner's turn returned a usage-limit error. At the stop inventory, HEAD matched the proposal and this log still matched the handoff hash. Both `docs/plans/M2a.md` and `docs/acceptance-ledger.md` were absent. All four closing Git checks exited 0. Git listed one unstaged edit to this log, zero staged and zero untracked files, and emitted its LF-to-CRLF notice. The first pending action is authoring the plan and acceptance definitions. Verification against the operation tables is pending. The retry requires a scoped M2a.PLAN r2 proposal and approval.
| Attempt | Local or deployed / environment label | Command or actor action | Fixture aliases and UTC times | Expected | Observed / counts / evidence reference | Result |
|---|---|---|---|---|---|---|
| BOOT r1 | Local Windows workspace | Baseline check | Repository / 2026-12-04T14:24:19.0877300Z | Approved HEAD, status, input hashes and absent targets | Exit 0. HEAD, two unstaged paths, packet hash and all three file hashes matched the baseline above. All seven target paths checked for absence were absent. | passed |
| BOOT r1 | Local Windows workspace | Git Bash prerequisite | BOOT / by 2026-12-04T14:26:34.6451946Z | Bash 4 or later | Exit 0. Git Bash printed `5.2.26(1)-release`. | passed |
| BOOT r1 | Local Windows workspace | Install repository instructions and protected definitions | BOOT / by 2026-12-04T14:26:34.6451946Z | One instruction file, three agent TOMLs and two skill files | Both install commands exited 0. The scoped protected write succeeded. Byte comparison passed for all six paths named in the file diff. | passed |
| BOOT r1 | Local Windows workspace | Append and verify root ignore rules | BOOT / by 2026-12-04T14:26:34.6451946Z | 21 missing rules, approved final bytes | Append exited 0. The SHA-256 comparison matched `9446DC4DF4557B6078C11C742ABD6184999150D84713B8C87881099E00467E62`. Git diff showed the added rules and the line ending at the former end of file. | passed |
| BOOT r1 | Local Windows workspace | Verify guide links and packet identity | BOOT / by 2026-12-04T14:26:34.6451946Z | All six guides resolve local links and the packet hash matches | Six guides passed. Digest of the 23 paths and hashes matched `A7FEDE831CDDDC8430EFDEDD4E7F9B00DF6BAD707D7BF913B21FC13886AA335D`. | passed |
| BOOT r1 | Local Windows workspace | Check Git diff, staged paths, untracked paths and status | BOOT / by 2026-12-04T14:26:34.6451946Z | One approved tracked edit, the two pre-existing guide edits, seven new files, empty staged diff | Exit 0 for each Git command. `diff --check` was clean. The only modified tracked paths were `.gitignore` and the two supplied guides. The seven untracked paths were `AGENTS.md`, `.codex/agents/restaurant-builder.toml`, `.codex/agents/restaurant-tests.toml`, `.codex/agents/restaurant-reviewer.toml`, `.agents/skills/propose-diff/SKILL.md`, `.agents/skills/scaffold-proof/SKILL.md`, and `docs/build-progress.md`. Zero staged paths. | passed |

| BOOT.DISCOVER r1 | Local Windows workspace | Proposal baseline | 2026-12-04T14:41:49.4591404Z | Approved HEAD, status and hashes | Exit 0. HEAD and all five input hashes matched. Three unstaged tracked edits, seven untracked paths, zero staged paths. | passed |
| BOOT.DISCOVER r1 | Local Windows workspace | Client, shell and repository root | By 2026-12-04T14:42:38.5967581Z | Client version and environment identified | Root `C:/Users/Admin/IdeaProjects/green-and-tasty`. OS `Microsoft Windows NT 10.0.26200.0`. Shell `C:\WINDOWS\System32\WindowsPowerShell\v1.0\powershell.exe`, Desktop 5.1.26100.9818. The PowerShell command block exited 1 at `codex --version`; the launcher returned no client version. See the diagnostic below. | failed |
| BOOT.DISCOVER r1 | Local Windows workspace | Installed BOOT contents | By 2026-12-04T14:42:38.5967581Z | Six approved files | The version command stopped execution before the file loop. 0 of 6 checked in this attempt. | pending |
| BOOT.DISCOVER r1 | Active session | Loaded instructions and project inventory | By 2026-12-04T14:42:38.5967581Z | Root instructions, three agents, two skills | Comparison was not reached. 0 of 1 instruction sources, 0 of 3 agents, and 0 of 2 skills checked. | pending |
| BOOT.DISCOVER r1 | Local Windows workspace | End-of-discovery Git diff and inventory block | By 2026-12-04T14:42:38.5967581Z | Approved baseline plus progress edits | This discovery block was not reached. The approved failure write and its readback close this attempt. | pending |

PowerShell blocked the `.ps1` launcher under its script execution policy. The host emitted this diagnostic in Russian.

```text
codex : Невозможно загрузить файл C:\Users\Admin\AppData\Local\JetBrains\IntelliJIdea2026.3\acp-agents\codex-acp\2.13.0
\node_modules\.bin\codex.ps1, так как выполнение сценариев отключено в этой системе. Для получения дополнительных сведе
ний см. about_Execution_Policies по адресу https:/go.microsoft.com/fwlink/?LinkID=135170.
строка:49 знак:1
+ codex --version
+ ~~~~~
    + CategoryInfo          : Ошибка безопасности: (:) [], ParentContainsErrorRecordException
    + FullyQualifiedErrorId : UnauthorizedAccess
```

| Attempt | Local or deployed / environment label | Command or actor action | Fixture aliases and UTC times | Expected | Observed / counts / evidence reference | Result |
|---|---|---|---|---|---|---|
| BOOT.DISCOVER r2 | Local Windows workspace | Baseline and client | 2026-12-04T14:48:46.2743292Z to 2026-12-04T14:49:16.2000072Z | Approved baseline and a client version | HEAD, status and all five input hashes matched. `codex.cmd --version` exited 0 and printed `codex-cli 0.172.0` with `WARNING: proceeding, even though we could not create PATH aliases: Could not find home directory`. Root `C:/Users/Admin/IdeaProjects/green-and-tasty`. OS `Microsoft Windows NT 10.0.26200.0`. Shell `C:\WINDOWS\System32\WindowsPowerShell\v1.0\powershell.exe`, Desktop 5.1.26100.9818. | passed |
| BOOT.DISCOVER r2 | Local Windows workspace | Installed definitions | By 2026-12-04T14:49:16.2000072Z | Six approved regular files | 6/6 regular files matched the approved SHA-256 values. Verified `AGENTS.md`, `.codex/agents/restaurant-builder.toml`, `.codex/agents/restaurant-tests.toml`, `.codex/agents/restaurant-reviewer.toml`, `.agents/skills/propose-diff/SKILL.md`, and `.agents/skills/scaffold-proof/SKILL.md`. | passed |
| BOOT.DISCOVER r2 | Active session | Instructions, agents and skills | By 2026-12-04T14:49:16.2000072Z | One root instruction source, three agents, two skills | 1/1 instruction source. The session's AGENTS.md instruction block for `C:\Users\Admin\IdeaProjects\green-and-tasty` matched the verified root file. 3/3 names and descriptions in the agent-type selector matched the definitions for `restaurant_builder`, `restaurant_tests`, and `restaurant_reviewer`. 2/2 skill names, descriptions and resolved project paths matched. The catalog mapped `propose-diff` to `.agents/skills/propose-diff/SKILL.md` and `scaffold-proof` to `.agents/skills/scaffold-proof/SKILL.md` under that root. | passed |
| BOOT.DISCOVER r2 | Local Windows workspace | Final Git inventory | 2026-12-04T14:49:16.2000072Z | Approved path inventory | All Git commands exited 0. Three unstaged tracked edits, zero staged paths and seven untracked files matched the baseline. This step edited only `docs/build-progress.md`. | passed |

### M1a.1 r1

- The opening baseline check exited 0 at `2026-12-04T15:07:49.1119257Z`. HEAD, clean Git status, all six input hashes, and the absence of `web/` matched the proposal.
- The generator block exited 1 at the Node prerequisite. Git Bash resolved `node --version` to `v24.22.1`. The guide requires `v24.16.0`. The approved pipeline containing `tr -d \\015` altered the comparison literal to `v24.6.` before Bash evaluated it. The recorded trace and PowerShell diagnostic follow.

```text
+ set -euo pipefail
+ test '!' -e web
++ node --version
+ test v24.22.1 = v24.6.
M1a.1 generator block exited 1
```

- Stop inventory at `2026-12-04T15:09:56.8244550Z`: `web/` was absent. Git showed one unstaged edit to `docs/build-progress.md`, zero staged paths, and zero untracked paths. Zero files or directories were generated under `web/`.
- The npm version check, Angular CLI, package setup, lockfile creation, install, and directory creation were not reached. All post-generation checks remain pending.

### M1a.1 r2

- The opening baseline exited 0 at `2026-12-04T15:30:02.5019427Z`. HEAD, branch, all six hashes and the absence of `web/` matched the proposal. Git reported one existing unstaged edit to `docs/build-progress.md`, zero staged paths and zero untracked paths.
- The portable Node ZIP matched the published SHA-256, `EDACA9BD58EC8E92037DAC4E877D52F6B8F430B81C18B57E264B4E2FB111CD56`. Git Bash selected Node `v24.16.0` at `C:\Users\Admin\AppData\Local\Temp\m1a1-r2-b35b7618703a4cf59180eadf86551826\node-v24.16.0-win-x64\node.exe` and npm `11.19.1` at `/tmp/m1a1-r2-b35b7618703a4cf59180eadf86551826/node-v24.16.0-win-x64/npm`.
- The 1,365-byte guide block matched SHA-256 `5FD474191215D8DC9AE95E2BF9013E4D3F2392D00487BCC168696D83B7533CBB`. Bash traced `test v24.16.0 = v24.16.0`. Angular CLI 22.1.3 reported 22 template files. The CREATE lines plus `.nvmrc` and `package-lock.json` matched the 24 files on disk outside `node_modules/`. The template's workspace configuration included `web/.prettierrc` (173 bytes).
- The approved generator, `npm install --package-lock-only`, `npm ci` and verification exited 0. The clean install added 497 packages and audited 498. Checks passed for the Angular application and unit-test builders, Karma, zone.js, Jasmine spec configuration, toolchain declarations and dependency pins. All 22 direct dependencies matched the lock and installed versions. The SHA-256 of `web/package-lock.json` was `95E41D104FAF0DCD5986062EF3DE3E98593CF8CB5F2732B5A361804B4737CE6D`.
- Both npm commands reported 11 vulnerabilities (4 moderate, 5 high and 2 critical). npm flagged install scripts outside `allowScripts` for `esbuild@0.28.1`, `lmdb@3.5.6`, `msgpackr-extract@3.0.7` and `@parcel/watcher@2.6.0`. The install printed deprecation warnings for `rimraf@3.0.2`, `inflight@1.0.6` and `glob@7.2.3`. npm advertised an update from 11.19.1 to 12.2.3.
- The builder's Git inventory at `2026-12-04T15:35:17.4474218Z` showed one unstaged tracked edit to `docs/build-progress.md`, 21 untracked scaffold files and zero staged paths. `git diff --check` exited 0 and printed the LF-to-CRLF notice for the progress file. The physical and empty-directory checks passed.

| Inventory | Actual paths |
|---|---|
| Untracked workspace configuration and metadata | `web/.editorconfig`, `web/.gitignore`, `web/.nvmrc`, `web/.prettierrc`, `web/README.md`, `web/angular.json`, `web/package-lock.json`, `web/package.json`, `web/tsconfig.app.json`, `web/tsconfig.json`, `web/tsconfig.spec.json` |
| Untracked application and template spec | `web/public/favicon.ico`, `web/src/app/app.config.ts`, `web/src/app/app.html`, `web/src/app/app.routes.ts`, `web/src/app/app.scss`, `web/src/app/app.spec.ts`, `web/src/app/app.ts`, `web/src/index.html`, `web/src/main.ts`, `web/src/styles.scss` |
| Ignored outputs | `web/.vscode/extensions.json`, `web/.vscode/launch.json`, `web/.vscode/tasks.json` and the installed `web/node_modules/` tree |
| Empty directories | `web/scripts/`, `web/src/environments/`, `web/src/app/core/` |

### M1a.2 r1

- The single approved browser test command ran from `2026-12-04T16:35:42.0986453Z` to `2026-12-04T16:35:53.0155609Z`. The guards selected Node `v24.16.0` and npm `11.19.1`. The test command exited 1. The enclosing PowerShell command printed the captured exit code and returned 0.
- Angular reported the bundle failure at `2026-12-04T16:35:50.923Z`. TypeScript reported the expected `TS2307` diagnostics in `src/app/core/api-client.spec.ts` at line 4, column 29 for `./api-base-url` and line 5, column 26 for `./api-client`.
- The first unexpected diagnostic was `Cannot read directory "../../..": Access is denied.`. It appeared three times. The bundler also failed to resolve both specs, `src/styles.scss`, `@angular/core`, `@angular/core/testing`, `@angular/platform-browser/testing`, `zone.js`, `zone.js/testing`, `jasmine_global.js`, `jasmine_global_cleanup.js` and `init_sourcemaps.js`. Chrome never launched. Jasmine executed zero cases. Verification that the build fails only for the two missing production modules remains pending.
- Git reported two tracked edits and one untracked file, as listed in Session attempts, with zero staged paths. Both resulting spec bodies matched the proposal. Its shell diff header counted 22 original lines. Git counted 23. The replacement shell spec has the proposed 19 lines. Its SHA-256 is `D15007C6AEAF6305DC38D949674B79B4B76E840B60084D8CB8E14CF200A04052`. The API spec's SHA-256 is `D4E5571046E8D47300F5CE177E6820C0F4811C4C245C15892400A11C0422E326`.
- `git diff --check` exited 0 with an LF-to-CRLF notice for `docs/build-progress.md`. The lock SHA-256 matched `95E41D104FAF0DCD5986062EF3DE3E98593CF8CB5F2732B5A361804B4737CE6D`. The run updated the ignored `web/.angular/cache/22.1.3/web/.tsbuildinfo`. Both `web/dist/` and `web/out-tsc/` were absent at the stop inventory.

### M1a.2 r2

- The single retry ran with one-time tool permission between `2026-12-04T17:26:57.7182493Z` and `2026-12-04T17:27:23.8841471Z`. The guards confirmed Node `v24.16.0` and npm `11.19.1`. Angular reported bundle generation failed after 3.630 seconds at `2026-12-04T17:27:22.438Z`. The PowerShell command propagated exit 1.
- In `src/app/core/api-client.spec.ts`, TypeScript reported `TS2307: Cannot find module './api-base-url' or its corresponding type declarations.` at 4:29 and `TS2307: Cannot find module './api-client' or its corresponding type declarations.` at 5:26. The bundler also printed `Could not resolve` for each of those two imports. There were zero directory-access errors, zero other errors, zero Chrome launches and zero Jasmine cases executed.
- The final SHA-256 values matched the approved baseline for `web/src/app/app.spec.ts` (`D15007C6AEAF6305DC38D949674B79B4B76E840B60084D8CB8E14CF200A04052`), `web/src/app/core/api-client.spec.ts` (`D4E5571046E8D47300F5CE177E6820C0F4811C4C245C15892400A11C0422E326`) and `web/package-lock.json` (`95E41D104FAF0DCD5986062EF3DE3E98593CF8CB5F2732B5A361804B4737CE6D`).
- All five Git checks exited 0. The final inventory showed unstaged edits to `docs/build-progress.md` and `web/src/app/app.spec.ts`, the untracked `web/src/app/core/api-client.spec.ts` and zero staged paths. Only the progress file was edited in r2. The diff and whitespace checks printed an LF-to-CRLF notice for the progress file.
- The retry wrote three ignored cache files under `web/.angular/cache/22.1.3/web/` (`.tsbuildinfo`, `angular-compiler.db` and `angular-compiler.db-lock`). `web/dist/`, `web/dist/test-out/` and `web/out-tsc/` were absent after the retry.

### M1a.3 r1

- The coordinator verified the opening baseline and recorded the approval at `2026-12-07T13:44:32.2675370Z`. The builder's first write completed at `2026-12-07T13:46:33.7028412Z`. The approved `npm pkg set` command exited 0.
- The verification block ran once with one-time normal Windows access and exited 0. The version guards selected Node `v24.16.0` and npm `11.19.1`. Both TypeScript checks exited 0.
- With `BACKEND_URL=https://build.invalid/m1-stage`, the production build exited 0. Angular finished in 4.673 seconds at `2026-12-07T13:48:05.550Z`. The initial bundle was 245.23 kB, with estimated transfer of 68.34 kB and zero build warnings. Postbuild printed `Bundle check passed`. The browser index was nonempty, and emitted JavaScript contained the selected stage.
- With `BACKEND_URL` unset, the next build exited 1 in prebuild at `set-env.mjs:5` with `Error: BACKEND_URL is required`. Angular build and postbuild did not run. The generated environment file retained its pre-check hash.
- The test bundle completed in 1.985 seconds at `2026-12-07T13:48:14.368Z`. Karma 6.4.4 launched Chrome Headless 158.0.0.0 on Windows. The shell and API client specs both passed. Jasmine reported 2 executed, 2 passed and 0 failed in 0.043 seconds. The command exited 0.
- The builder completed the approved closing inventory by `2026-12-07T13:48:41Z`. All nine inventory commands exited 0. Git showed seven unstaged tracked edits and seven untracked files, including the two pre-existing spec paths, and zero staged paths. The actual source diff matched the proposed hunks. `git diff --check` passed. Git printed LF-to-CRLF notices for `docs/build-progress.md` and `web/package.json`.

| Actual change | Paths and observations |
|---|---|
| Edited | `web/src/app/app.html`, `web/src/app/app.ts`, `web/src/app/app.config.ts`, `web/angular.json`, `web/package.json`, and the coordinator's `docs/build-progress.md` |
| Added | `web/src/app/core/api-base-url.ts`, `web/src/app/core/api-client.ts`, `web/src/environments/environment.ts`, `web/src/environments/environment.development.ts`, `web/scripts/set-env.mjs`, `web/scripts/check-bundle.mjs` |
| Retained inputs | SHA-256 for `web/src/app/app.spec.ts` was `D15007C6AEAF6305DC38D949674B79B4B76E840B60084D8CB8E14CF200A04052`, for `web/src/app/core/api-client.spec.ts` was `D4E5571046E8D47300F5CE177E6820C0F4811C4C245C15892400A11C0422E326`, and for `web/package-lock.json` was `95E41D104FAF0DCD5986062EF3DE3E98593CF8CB5F2732B5A361804B4737CE6D`. All matched the opening hashes. |
| Generated outputs | The builder observed `web/dist/web/`, `web/dist/test-out/`, `web/.angular/cache/22.1.3/` and the 77-byte `web/src/environments/environment.production.ts`. Git confirmed ignore rules for the production environment file, browser index and Angular cache. |

### M1a.4 r1

- The coordinator verified the opening baseline at `2026-12-07T14:25:02Z`. The reviewer stopped before `npm ci` when comparing the working tree with the approved M1a.3 r1 hunks. In `web/angular.json`, the existing `polyfills` and `styles` arrays each occupy one line. The recorded hunks did not include that reformatting. The arrays still contain `zone.js` and `src/styles.scss`, respectively.
- The same comparison showed formatting differences in `web/src/app/app.ts`, `web/src/app/app.config.ts` and `web/scripts/set-env.mjs`, including line wrapping and trailing commas. The differences were present at the opening baseline. This review could not date them. The earlier M1a.3 result is preserved above.
- The stop inventory completed by `2026-12-07T14:26:53Z`. All inventory commands exited 0. HEAD and all seven unstaged and seven untracked paths matched the opening inventory, with zero staged paths. The actual incremental source diff was empty. Only the coordinator edited `docs/build-progress.md`.
- `git diff --check` passed. Git printed LF-to-CRLF notices for `docs/build-progress.md`, `web/angular.json`, `web/package.json`, `web/src/app/app.config.ts` and `web/src/app/app.ts`.

| Closing input | SHA-256 |
|---|---|
| 31-file browser manifest | `A22B2C241730EE2BF867103225F2849AC75804153313A37F7015845AEA70A54E` |
| npm lock | `95E41D104FAF0DCD5986062EF3DE3E98593CF8CB5F2732B5A361804B4737CE6D` |
| Shell spec | `D15007C6AEAF6305DC38D949674B79B4B76E840B60084D8CB8E14CF200A04052` |
| API client spec | `D4E5571046E8D47300F5CE177E6820C0F4811C4C245C15892400A11C0422E326` |

- No install, TypeScript check, build, Chrome launch or Jasmine case ran in this attempt. Install counts and warnings, initial bundle size and build warnings, hook outcomes and Jasmine results remain pending. The review generated zero artifacts.
- Git confirmed the ignore rules for `web/node_modules/`, `web/.angular/cache/`, the browser index, the test output and the generated production environment. The reviewer observed the existing 489-byte index, hashed JavaScript and CSS, favicon, licenses, route metadata, versioned cache, empty `web/dist/test-out/` and 77-byte `web/src/environments/environment.production.ts`.

### M1a.4 r2

The reviewer inspected all seven untracked browser files and compared the source with the approved M1a.1–3 changes and scaffold sections 1 and 5. The shell, empty routes, bootstrap and providers, dependency pins, budgets, environment replacements, URL validation and joining, recursive bundle scan and both test fixtures matched the approved behavior.

The Windows verification ran once from `2026-12-07T14:40:37.7606979Z` to `2026-12-07T14:41:22.4397569Z` and exited 0 with Node `v24.16.0` and npm `11.19.1`.

| Check | Observed result |
|---|---|
| Clean install | `npm ci` exited 0. npm added 497 packages and audited 498 in 29 seconds. It reported 16 vulnerabilities (9 moderate, 5 high and 2 critical). Deprecation warnings named `inflight@1.0.6`, `rimraf@3.0.2` and `glob@7.2.3`. npm flagged install scripts outside `allowScripts` for `@parcel/watcher@2.6.0`, `esbuild@0.28.1`, `lmdb@3.5.6` and `msgpackr-extract@3.0.7`. |
| TypeScript | Both the application and spec `tsc --noEmit` checks exited 0. |
| Configured production build | Exit 0. Angular finished in 3.317 seconds at `2026-12-07T14:41:16.858Z`. The initial bundle was 245.23 kB, estimated transfer 68.34 kB, with zero build warnings. Postbuild printed `Bundle check passed`. The browser index was 489 bytes and emitted JavaScript contained `https://build.invalid/m1-stage`. |
| Missing URL | Exit 1 in prebuild at `set-env.mjs:5` with `Error: BACKEND_URL is required`. Angular and postbuild did not run. The generated production environment retained its SHA-256. |
| ChromeHeadless | Exit 0. Karma 6.4.4 launched Chrome Headless 158.0.0.0 on Windows. The shell and API client specs passed. Jasmine executed 2, passed 2 and failed 0 in 0.042 seconds overall. |

At `2026-12-07T14:41:37Z` the closing Git checks exited 0. HEAD, seven unstaged paths, seven untracked paths and zero staged paths matched the opening inventory. The incremental source diff was empty. All 31 browser files retained their opening bytes, including the four IDE-formatted files. Only the coordinator edited `docs/build-progress.md`. The whitespace check passed. Git printed LF-to-CRLF notices for the progress file, `web/angular.json`, `web/package.json`, `web/src/app/app.config.ts` and `web/src/app/app.ts`.

| Closing input | SHA-256 |
|---|---|
| 31-file browser manifest | `A22B2C241730EE2BF867103225F2849AC75804153313A37F7015845AEA70A54E` |
| npm lock | `95E41D104FAF0DCD5986062EF3DE3E98593CF8CB5F2732B5A361804B4737CE6D` |
| Shell spec | `D15007C6AEAF6305DC38D949674B79B4B76E840B60084D8CB8E14CF200A04052` |
| API client spec | `D4E5571046E8D47300F5CE177E6820C0F4811C4C245C15892400A11C0422E326` |

Git confirmed the ignore rules for `web/node_modules/`, `web/.angular/cache/`, the browser index, test output and generated production environment. The build produced a browser index, hashed JavaScript and CSS, favicon, licenses and route metadata under `web/dist/web/`. The closing inventory also found `web/.angular/cache/22.1.3/`, an empty `web/dist/test-out/` and the 77-byte `web/src/environments/environment.production.ts`.

### M1b.1 r1

The coordinator verified the clean opening baseline at `2026-12-07T18:31:15.7540496Z`. The builder verified the handoff at `2026-12-07T18:32:40.1910461Z` and ran the approved section 2 block once. Git Bash selected .NET SDK `10.0.404`. The generator and `dotnet restore Restaurant.slnx` exited 0.

| Actual change | Directory | Files |
|---|---|---|
| Added | Repository root | `global.json` |
| Added | `service/` | `Directory.Build.props`, `Restaurant.slnx` |
| Added | `service/dnapp/lambdas/api-handler/` | `APIHandler.csproj`, `Class1.cs`, `packages.lock.json` |
| Added | `service/dnapp/lambdas/reports-handler/` | `ReportsHandler.csproj`, `Class1.cs`, `packages.lock.json` |
| Added | `service/dnapp/lambdas/report-sender/` | `ReportSender.csproj`, `Class1.cs`, `packages.lock.json` |
| Added | `service/tests/Restaurant.Tests/` | `Restaurant.Tests.csproj`, `UnitTest1.cs`, `packages.lock.json` |
| Edited | `docs/` | The coordinator recorded the approval and result in `build-progress.md`. |

The root SDK pin disables roll-forward. Both requested properties in `service/Directory.Build.props` are true. The solution contains all four `net10.0` projects, and the test project references all three libraries. The 14 direct package references across the projects resolved to the approved versions.

| Lock path | SHA-256 |
|---|---|
| `service/dnapp/lambdas/api-handler/packages.lock.json` | `5F3BA4C778E1ED8AEA935C37767F4984F7D670D5CC6CA6E461134D0DBD165C25` |
| `service/dnapp/lambdas/reports-handler/packages.lock.json` | `C4FF7ADAC5164733AF75072E87608367E4981BFB1CFD922263E07C3A9767977B` |
| `service/dnapp/lambdas/report-sender/packages.lock.json` | `F97C0F2BA8CD0C13143DA5438A3FF7C41AE03A5709F6A6BB242C561889FDEAF8` |
| `service/tests/Restaurant.Tests/packages.lock.json` | `15D269B7EA396ADCF0272ACD1323C244CC8818A87553B83E3E03A1356F50541A` |

Each package-add command printed the standard `--no-restore` warning that compatibility checks were deferred. The subsequent restore emitted zero warnings and reported 517 ms per library and 565 ms for the test project. The four ignored `obj/` trees contained five restore artifacts each, 20 in total. Git confirmed that line 35 of `.gitignore` covers each project's assets file.

The builder's closing inventory at `2026-12-07T18:33:38.9509619Z` matched the proposal. Git reported the 15 additions above, one unstaged edit to the progress file and zero staged paths. All closing checks exited 0. The whitespace check passed with an LF-to-CRLF notice for the progress file. Locked restore, build and the three handler cases belong to later service steps.

### M1b.2 r1

The tester verified the handoff and 21-file opening manifest at `2026-12-07T19:00:24.8756961Z`. The single approved `dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-restore` run used SDK `10.0.404` and built all three Lambda libraries. Test-project compilation exited 1 with exactly three `CS0234` errors. It produced zero warnings and zero unrelated diagnostics. xUnit executed zero cases.

| Actual addition | Missing type | Line, column | File SHA-256 |
|---|---|---|---|
| `service/tests/Restaurant.Tests/ApiHandlerTests.cs` | `APIHandler.Function` | 18, 38 | `CD1B76902560C6C4DB8A9EDAFEFB889B650DF44045B97583E1EF23BCB7A3E277` |
| `service/tests/Restaurant.Tests/ReportsHandlerTests.cs` | `ReportsHandler.Function` | 13, 42 | `0B2D2486922A197EB8D9DF5D836A65A1A96AAFA98495BBD92C6A3D3EE71B0CE1` |
| `service/tests/Restaurant.Tests/ReportSenderTests.cs` | `ReportSender.Function` | 19, 40 | `32ED4FA7F33E149D1E0DF03FDDEAA8A34544F87CB9D6958195AF3C60EC4C4FE8` |

The tester deleted `service/tests/Restaurant.Tests/UnitTest1.cs`. All three added bodies and the template deletion matched the proposal. The coordinator edited `docs/build-progress.md`. Each library had four ignored files under `bin/` and 20 under `obj/`. The test project had one Coverlet source-roots mapping under `bin/` and 15 files under `obj/`.

| Project lock | Closing SHA-256 |
|---|---|
| `service/dnapp/lambdas/api-handler/packages.lock.json` | `5F3BA4C778E1ED8AEA935C37767F4984F7D670D5CC6CA6E461134D0DBD165C25` |
| `service/dnapp/lambdas/reports-handler/packages.lock.json` | `C4FF7ADAC5164733AF75072E87608367E4981BFB1CFD922263E07C3A9767977B` |
| `service/dnapp/lambdas/report-sender/packages.lock.json` | `F97C0F2BA8CD0C13143DA5438A3FF7C41AE03A5709F6A6BB242C561889FDEAF8` |
| `service/tests/Restaurant.Tests/packages.lock.json` | `15D269B7EA396ADCF0272ACD1323C244CC8818A87553B83E3E03A1356F50541A` |

The closing inventory completed at `2026-12-07T19:01:14.3430143Z`. The four lock hashes matched the opening baseline. HEAD remained `bd8f08ba87bee045fe42262117340c0ee6ffe8e3`. All seven Git checks exited 0. Git showed the three added test paths as untracked, the template deletion and the progress edit as unstaged, and zero staged paths. The whitespace check passed with an LF-to-CRLF notice for the progress file.

### M1b.3 r1

The coordinator stopped during the opening inventory, before relaying the developer's approval. The service file listing called `[IO.Path]::GetRelativePath((Get-Location).Path, $_.FullName)`. Windows PowerShell reported `MethodNotFound` for each of the 16 files. The shell returned exit 0 because the errors were nonterminating. The listing produced no relative paths, and the coordinator did not verify the aggregate manifest.

At `2026-12-07T19:14:04.5110514Z`, the stop inventory confirmed the proposed HEAD, the pre-edit progress hash and the expected dirty paths. Git reported the existing progress edit, the deleted `service/tests/Restaurant.Tests/UnitTest1.cs`, the three untracked handler tests and zero staged paths. The actual change for this attempt was the coordinator's edit to `docs/build-progress.md`. The builder made zero handler changes. The SDK check and test command did not run. This attempt produced zero build artifacts.

### M1b.3 r2

The builder verified the handoff at `2026-12-07T19:23:18.9245955Z`. The 22-input digest matched the approved value. The updated progress log matched the coordinator's SHA-256 of `056B36A42C1B9B5AF9949818E5CE0ECD0801EED32FB334C8F19FEF5C265B5327`.

| Directory under `service/dnapp/lambdas/` | Deleted | Added | SHA-256 of addition |
|---|---|---|---|
| `api-handler/` | `Class1.cs` | `Function.cs` | `2EDC8FB2054735C7D80B081A9835825DF21A3E5DB607FE1665153E454DBFB57E` |
| `reports-handler/` | `Class1.cs` | `Function.cs` | `43AEFC5A3F192F0327EDC9682768A1307B681325CF018F9A958CB442E5A38D52` |
| `report-sender/` | `Class1.cs` | `Function.cs` | `CDCF0B6F4D97E96AC7EEDB182F1E6626EF1144464FC771AF196C52C3106623E1` |

The builder inspected each addition and deletion against the approved hunks. The coordinator edited `docs/build-progress.md`. The single `dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-restore` run used SDK `10.0.404`, built all four projects and exited 0 with zero warnings. xUnit reported three passed, zero failed and zero skipped in 85 ms.

At `2026-12-07T19:24:05.4710536Z`, the builder verified the closing 19-input digest of `4007705D41F834A514E2036709F3CA1D33C34C503F209A60D761E8DF190DBD91`, including all three tests and four project locks. The progress hash matched the handoff. HEAD remained `bd8f08ba87bee045fe42262117340c0ee6ffe8e3`. All seven closing Git commands exited 0. Git showed the expected five unstaged tracked paths, six untracked files and zero staged paths. The whitespace check passed with an LF-to-CRLF notice for the progress file.

Each Lambda project contained four ignored files under `bin/` and 20 under `obj/`. The test project contained 107 under `bin/` and 21 under `obj/`, including the test assembly, symbols, dependencies, testhost and intermediate build outputs. The builder reported no discrepancies.

### M1b.4 r1

The reviewer verified the handoff at `2026-12-08T09:19:53.8592521Z`. The 15-file scaffold, four deleted templates and six untracked files matched the approved M1b.1–3 proposals. Inspection covered the SDK pin, shared properties, all four projects and locks, 14 direct package references, three Lambda bindings and their constructors, serializers and local collaborators. The API has zero product routes.

The single verification run used .NET SDK `10.0.404` and one-time Windows cache access. It started at `2026-12-08T09:20:26.6581917Z` and finished at `2026-12-08T09:20:45.6634342Z`.

| Service check | Exit | Observed result |
|---|---:|---|
| Locked restore | 0 | All four projects restored. NuGet reported 540 ms per library and 544 ms for the test project. The output showed zero warnings and did not report package-download counts. |
| Nonincremental build | 0 | All four projects built in 13.12 seconds, with zero warnings and zero errors. |
| Test without rebuilding | 0 | Three passed, zero failed and zero skipped in 134 ms. The API returned a JSON 404 for the missing route, the empty SQS batch produced zero processor calls and batch failures, and the sender awaited one delivery for the fixed UTC date. |

At `2026-12-08T09:21:02.3947556Z`, the closing digest of the 23 review inputs was `1F16392BB1FF6AFA2CDF74C1A8B6D174956F61AB63C4C298E7E1C4CB98DBF71A`. All four locks matched their opening hashes. The progress log matched the coordinator's handoff hash of `CBEE66C82E1D23AE737BC78873B673DF62E63E08292B09D3FD0D85CDC83B68DF`. The reviewer found no discrepancies.

All reviewer Git commands exited 0. HEAD remained `bd8f08ba87bee045fe42262117340c0ee6ffe8e3`. The five unstaged tracked paths, six untracked files and zero staged paths matched the opening inventory. The whitespace check passed with an LF-to-CRLF notice for the progress file. The coordinator edited `docs/build-progress.md` for this review. The incremental source diff was empty.

| Ignored output directory | Files under `bin/` | Files under `obj/` |
|---|---:|---:|
| `service/dnapp/lambdas/api-handler/` | 4 | 21 |
| `service/dnapp/lambdas/report-sender/` | 4 | 21 |
| `service/dnapp/lambdas/reports-handler/` | 4 | 21 |
| `service/tests/Restaurant.Tests/` | 107 | 22 |

The closing inventory included the four assets files and built assemblies, test dependencies and `testhost.dll`.

### M1c.1 r1

The builder ran the approved Git Bash block once with normal Windows access. The directory guard passed. The next command, `command -v terraform`, exited 1 with empty stdout and stderr. Git Bash could not resolve the CLI on its PATH. Execution stopped before the version check and directory creation. Both provider initializations, formatting and validation remain pending.

At `2026-12-08T09:47:54.4855765Z`, the builder confirmed that `foundation/` was absent. The attempt produced zero module files, provider files or locks. HEAD was `41a70dabbaea0146c928eb9a4d11bbdcd4647e07`. The only changed path was the coordinator's unstaged edit to `docs/build-progress.md`, with SHA-256 `AF95CC6FAE3333530F456E2BEC40180C16F0A45036F55EBB9A87C4587196420C` before this closing entry. The staged inventory was empty.

### M1c.1 r2

The builder verified the handoff at `2026-12-08T10:05:10.3498745Z`, including progress SHA-256 `DE6FD44DBD85CE0C8E323B0349F5C4A64ACC028D7645508A3794F048A0D2FD14`. Installation ran from `10:05:27.0414172Z` to `10:05:54.6289410Z` and exited 0. The Windows AMD64 archive matched SHA-256 `e81958c47acde7bb64e0126c5c45c3919da1ecd51042d84e79030835cbbfdd0c`. The installation left `terraform.exe` (102,927,496 bytes) and `LICENSE.txt` (4,922 bytes) in `C:\Users\Admin\AppData\Local\Programs\Terraform\1.14.7`.

Native Git Bash ran the approved block from `10:06:13.0374446Z` to `10:06:25.3527029Z`. The version checks selected the installed Terraform v1.14.7 on `windows_amd64`.

| Command or check | Result |
|---|---|
| First `terraform init -backend=false -input=false` | Exit 0. Installed HashiCorp-signed `hashicorp/aws` 5.100.0. |
| Second `terraform init -backend=false -input=false` | Exit 0. Reused the selected provider after the configuration changed to `~> 5.0`. |
| `terraform fmt` | Exit 0 with empty output. |
| `terraform validate` | Exit 0 with `Success! The configuration is valid.` Terraform emitted zero warnings. |
| Closing file inspection with `Get-Content` | The read succeeded. The manual comparison failed. The lock contains `version = "5.100.0"` and `constraints = "5.100.0"`. The expected constraint from the final `providers.tf` is `~> 5.0`. Execution stopped at this discrepancy. |

The builder added `foundation/backend.tf`, `foundation/variables.tf`, `foundation/providers.tf` and `foundation/.terraform.lock.hcl`. The lock contains one `h1` checksum (`h1:H3mU/7URhP0uCRGK8jeQRKxx2XFzEqLiOq/L2Bbiaxs=`) and 15 `zh` entries. The SHA-256 of the entire lock, including all 16 entries, is `625BD2CDAD3E1BD2C337217630E4C2DDCD3FBA8C5AB918DBEB331444820EFA26`.

The closing inventory showed the four foundation files as untracked, the coordinator's unstaged edit to `docs/build-progress.md`, and zero staged paths. Line 20 of `.gitignore` covers the two generated provider files, `LICENSE.txt` and `terraform-provider-aws_v5.100.0_x5.exe`, under `foundation/.terraform/providers/registry.terraform.io/hashicorp/aws/5.100.0/windows_amd64/`. All builder Git checks exited 0. Git printed an LF-to-CRLF notice for the progress file. The first pending check is the lock constraint comparison.

### M1c.1 r3

The builder verified the handoff inventory at `2026-12-08T10:21:25.4104809Z`, including the progress SHA-256 of `990B020BF2E35A44C2738D7B437C2FC0DBFB041C3FA12C91DE96505AF4E21AEC`. From `2026-12-08T10:21:41.5170685Z` to `2026-12-08T10:21:43.7771620Z`, the builder ran the approved lock edit and Terraform checks.

| Command | Exit | Observed result |
|---|---:|---|
| `terraform -chdir=foundation version -json` | 0 | Terraform 1.14.7 on `windows_amd64` selected `registry.terraform.io/hashicorp/aws` 5.100.0. |
| `terraform -chdir=foundation fmt -check -diff` | 0 | Empty output. |
| `terraform -chdir=foundation validate -no-color` | 0 | `Success! The configuration is valid.` Zero warnings. |

The builder edited one line in `foundation/.terraform.lock.hcl`, changing the constraint from `5.100.0` to `~> 5.0`. At `2026-12-08T10:21:55.8818141Z` the closing SHA-256 matched the predicted `6C4D28A195E36FD3194EC9A9B4C1B7366E42AEE81A05AA01E296F34B2CAC9792`. The lock retained the provider version and all 16 original checksum entries byte for byte. The other nine input hashes matched the handoff.

All six builder Git commands exited 0. HEAD remained `41a70dabbaea0146c928eb9a4d11bbdcd4647e07`. Git showed the coordinator's unstaged edit to `docs/build-progress.md`, the four untracked foundation files from r2 and zero staged paths. The ignored Windows AMD64 provider directory contained its existing `LICENSE.txt` and `terraform-provider-aws_v5.100.0_x5.exe`. This run added zero files.

### M1c.2 r1

The independent reviewer checked the handoff at `2026-12-08T12:04:21Z`. The four untracked foundation files matched the approved M1c.1 r2 and r3 changes. The S3 backend enables encryption and lockfile use. The module requires string inputs `aws_region` and `account_id`, requires Terraform `>= 1.10.0, < 2.0.0`, binds the AWS provider region to `var.aws_region` and declares zero cloud resources.

| Foundation check | Exit | Observed result |
|---|---:|---|
| `terraform -chdir=foundation version -json` | 0 | Terraform 1.14.7 on `windows_amd64`, AWS 5.100.0. |
| `terraform -chdir=foundation fmt -check -recursive` | 0 | Empty output. |
| `terraform -chdir=foundation init -backend=false -input=false -lockfile=readonly` | 0 | Installed HashiCorp-signed AWS 5.100.0 in the fresh data directory. |
| `terraform -chdir=foundation validate` | 0 | `Success! The configuration is valid.` |

Terraform emitted zero warnings. The fresh data directory was `C:/Users/Admin/AppData/Local/Temp/tmp.oXX3psEzAI`. Its two files were `LICENSE.txt` and `terraform-provider-aws_v5.100.0_x5.exe` under `providers/registry.terraform.io/hashicorp/aws/5.100.0/windows_amd64/`. The existing ignored provider directory under `foundation/.terraform/` retained its two files.

At `2026-12-08T12:05:14Z`, all 11 closing input hashes matched the handoff. The lock retained AWS `5.100.0`, constraint `~> 5.0`, one `h1`, 15 `zh` checksums and SHA-256 `6C4D28A195E36FD3194EC9A9B4C1B7366E42AEE81A05AA01E296F34B2CAC9792`. The progress hash through the review was `4967C21F147A4FA751543636F83ADE8BE696C107C85D140C84E1C95B683B6435`.

The incremental source diff was empty. HEAD remained `41a70dabbaea0146c928eb9a4d11bbdcd4647e07`. Git reported the coordinator's unstaged edit to `docs/build-progress.md`, the four pre-existing untracked foundation files and zero staged paths. All reviewer Git checks exited 0. Git printed an LF-to-CRLF notice for the progress file.

### M1d.1 r1

The reviewer verified the handoff at `2026-12-08T12:26:11.5142312Z`. The section 4 checks ran from `2026-12-08T12:26:26.1582568Z` to `2026-12-08T12:26:27.1464675Z` and exited 0. Each of the 27 patterns appeared exactly once in the root `.gitignore`.

| Probed path | Git exit | Matching file and line | Matching rule |
|---|---:|---|---|
| `web/src/environments/environment.production.ts` | 0 | `.gitignore:33` | `/web/src/environments/environment.production.ts` |
| `web/dist/m1d-probe.js` | 0 | `web/.gitignore:4` | `/dist` |
| `service/dnapp/lambdas/api-handler/obj/project.assets.json` | 0 | `.gitignore:35` | `**/obj/` |
| `foundation/.terraform/providers/m1d-probe` | 0 | `.gitignore:20` | `**/.terraform/` |
| `foundation/m1d-probe.tfstate` | 0 | `.gitignore:21` | `*.tfstate` |
| `service/.syndicate-config-m1d/probe` | 0 | `.gitignore:40` | `**/.syndicate-config*/` |
| `.env.m1d-probe` | 0 | `.gitignore:47` | `.env.*` |
| `.aws/m1d-probe` | 0 | `.gitignore:48` | `.aws/` |

Each individual lockfile probe exited 1 with empty output, confirming Git can track all six locks.

| Lockfile | Git exit | Closing SHA-256 |
|---|---:|---|
| `web/package-lock.json` | 1 | `95E41D104FAF0DCD5986062EF3DE3E98593CF8CB5F2732B5A361804B4737CE6D` |
| `service/dnapp/lambdas/api-handler/packages.lock.json` | 1 | `5F3BA4C778E1ED8AEA935C37767F4984F7D670D5CC6CA6E461134D0DBD165C25` |
| `service/dnapp/lambdas/reports-handler/packages.lock.json` | 1 | `C4FF7ADAC5164733AF75072E87608367E4981BFB1CFD922263E07C3A9767977B` |
| `service/dnapp/lambdas/report-sender/packages.lock.json` | 1 | `F97C0F2BA8CD0C13143DA5438A3FF7C41AE03A5709F6A6BB242C561889FDEAF8` |
| `service/tests/Restaurant.Tests/packages.lock.json` | 1 | `15D269B7EA396ADCF0272ACD1323C244CC8818A87553B83E3E03A1356F50541A` |
| `foundation/.terraform.lock.hcl` | 1 | `6C4D28A195E36FD3194EC9A9B4C1B7366E42AEE81A05AA01E296F34B2CAC9792` |

All ten closing hashes matched the handoff, including the progress SHA-256 `7E8D9269EF42C53B04E3076944C1C65D608E59EB909B38B79DE1EE537B87BC5F`. All five Git inventory commands exited 0 at handoff and close. HEAD was `8ced89c59e8d8e5aa6d243322c74dd2fd916ead3`. Git found one unstaged edit to `docs/build-progress.md`, zero staged paths and zero untracked paths. Git printed an LF-to-CRLF notice for the progress file. The coordinator's two progress edits were the only changes. The source diff was empty. The review downloaded nothing and generated zero files.

### M1d.2 r1

The reviewer verified the handoff at `2026-12-08T12:38:20.4885107Z`. The tracked deliverables and all five test bodies matched the approved slice inventories and section 5 cases.

| Gate | Exit | Observed result |
|---|---:|---|
| Browser | 1 | The Git Bash invocation ran from `2026-12-08T12:38:44.3796586Z` to `2026-12-08T12:38:46.8842840Z`. Only the wrapper timestamps appeared. The failing command and whether `npm ci` started are unknown. Install totals, compiler results, bundle size, build warnings, hook outcomes and Jasmine counts are unavailable. |
| Service | — | The review stopped before restore, build or test. Zero xUnit cases ran during this attempt. |
| Foundation | — | Formatting, initialization and validation are pending. This attempt created zero fresh Terraform data directories. |

At `2026-12-08T12:39:04.1622809Z`, the closing inventory matched the handoff. HEAD was `8ced89c59e8d8e5aa6d243322c74dd2fd916ead3`. Of 80 tracked files, Git showed the coordinator's sole unstaged edit to `docs/build-progress.md`, zero staged or untracked paths and zero tracked paths matching ignore rules. All inventory commands exited 0. Git printed an LF-to-CRLF notice for the progress log.

The 82-file manifest was `F3E4E5EC41E9B6343A25FBEE2BB0604E85C7A52ADD449234787A1707DD559C42`. The progress SHA-256 through the review was `6778BC87D0049A1EBEA9C9A087FEA05CCE404A15FB24E09B3C58B4021542AFF4`. All six lock hashes individually matched the M1d.1 r1 closing values. The ignored path list matched the handoff. The browser distribution and generated production environment predated this invocation. The existing .NET build outputs and Terraform provider and license were present. The source diff was empty.

### M1d.2 r2

The reviewer verified the handoff at `2026-12-08T12:53:51.7005094Z`. The browser preflight ran once, from `2026-12-08T12:54:38.3278966Z` to `2026-12-08T12:54:39.9755866Z`.

| Preflight | Observed value | Result |
|---|---|---|
| PowerShell working directory and Bash executable | `C:\Users\Admin\IdeaProjects\green-and-tasty`. `Test-Path -PathType Leaf` returned `True` for `C:\Program Files\Git\bin\bash.exe`. | Passed. |
| Bash startup and `pwd -P` | Bash `5.2.26(1)-release` in `/c/Users/Admin/IdeaProjects/green-and-tasty`. | Working directory command and comparison exited 0. |
| `command -v node` and `node -p 'process.execPath'` | Bash resolved `node` and Windows resolved `node.exe` under the selected `node-v24.16.0-win-x64` directory. | Both commands and both path comparisons exited 0. |
| `node --version` | `v24.16.0` | Command and comparison exited 0. |
| `command -v npm` | The `npm` launcher under the selected portable Node directory. | Command and path comparison exited 0. |
| `npm --version` | `11.13.0`. The approved version is `11.19.1`. | Command exited 0. Version comparison and Bash exited 1. |

The review stopped before the `npx`, Chrome and `web/` directory checks. The `BEGIN npm ci` marker never appeared. The clean install, both TypeScript checks, both builds and the browser tests remain pending. There are no install totals, build warnings, bundle size or hook results from this attempt. Zero Jasmine and zero xUnit cases ran. The service and Terraform commands were unreached. Existing browser and service outputs predate this run. The existing Terraform provider and license were present. This attempt created zero fresh Terraform directories.

At `2026-12-08T12:54:54.4570514Z` the closing inventory matched the handoff. HEAD remained `8ced89c59e8d8e5aa6d243322c74dd2fd916ead3`. Of 80 tracked files, Git showed the coordinator's sole unstaged edit to `docs/build-progress.md`. Staged, untracked and tracked-but-ignored counts were zero. The ignored path list matched. All reviewer inventory commands exited 0. The whitespace check passed with an LF-to-CRLF notice for the progress log.

The 82-file manifest was `F3E4E5EC41E9B6343A25FBEE2BB0604E85C7A52ADD449234787A1707DD559C42`. The progress SHA-256 through the review was `1B784DA76055A543845EA6D4FACF42DE69681A454EB3254245EFBECF2A87A1A6`. The npm lock, all four NuGet locks and the Terraform lock each matched their M1d.1 r1 closing hashes. The source diff was empty.

### M1d.2 r3

The independent reviewer verified the handoff at `2026-12-08T17:42:46.7573053Z`. The tracked deliverables, five test bodies and private and generated file exclusions matched the approved scope. The browser gate ran from `2026-12-08T17:43:27.2177965Z` to `2026-12-08T17:45:00.9887747Z` and exited 0.

| Browser check | Observed result |
|---|---|
| Toolchain | Git Bash `5.2.26(1)-release` started at the repository root. Portable Node `v24.16.0` and bundled npm `11.13.0` passed the bootstrap checks. The temporary install added one package in 20 seconds. Bash and Windows command-shell children both resolved Node `v24.16.0` and npm/npx `11.19.1`. The Chrome and working directory checks passed. |
| Clean install | `npm ci` exited 0. It added 497 packages and audited 498 in 33 seconds. npm reported 16 vulnerabilities (9 moderate, 5 high and 2 critical). It reported deprecations for `inflight@1.0.6`, `rimraf@3.0.2` and `glob@7.2.3`, and install-script notices for `@parcel/watcher@2.6.0`, `esbuild@0.28.1`, `lmdb@3.5.6` and `msgpackr-extract@3.0.7`. |
| Compile and build | Both TypeScript checks exited 0. The configured production build exited 0 with zero build warnings. The initial bundle measured 245.23 kB with an estimated transfer size of 68.34 kB. Postbuild printed `Bundle check passed`. The index was 489 bytes and emitted JavaScript contained `https://build.invalid/m1-stage`. |
| Missing URL | The expected failure exited 1 in prebuild at `set-env.mjs:5` with `Error: BACKEND_URL is required`. Angular and postbuild had zero invocations. The generated environment SHA-256 before and after was `74DE5A46C27F44E7C4F74B243623DA315856E9F92B553A50DB1A37B1ECEA043D`. |
| Browser tests | Karma `6.4.4` launched Chrome Headless `158.0.0.0`. Both Jasmine cases passed. The rendered shell contained the heading and router outlet. The API client issued one GET and delivered the flushed synthetic response to the subscriber. |

The service and foundation checks ran from `2026-12-08T17:45:27.2469129Z` to `2026-12-08T17:45:54.2993365Z`.

| Check | Exit | Observed result |
|---|---:|---|
| Locked restore | 0 | SDK `10.0.404` found all four projects up to date. |
| Nonincremental build | 0 | Four projects built in 6.37 seconds with zero warnings and zero errors. |
| Tests without rebuilding | 0 | Three xUnit cases passed in 80 ms, with zero failed or skipped. The cases verified the JSON 404, empty SQS batch and single awaited delivery for the fixed UTC date. |
| Terraform version and recursive format check | 0 | Terraform `1.14.7` on `windows_amd64`, AWS provider `5.100.0`. The format check produced zero output. |
| Backend-disabled initialization with read-only lock | 0 | Terraform installed the HashiCorp-signed provider in the fresh data directory. |
| Terraform validation | 0 | `Success! The configuration is valid.` Terraform emitted zero warnings. |

Observed outputs included the following files and directories.

- `C:\Users\Admin\AppData\Local\Temp\m1d2-r3-npm.RGr2qdnm` contained `node_modules/` and the shell, `.cmd` and `.ps1` launchers for npm and npx.
- The browser workspace contained `web/node_modules/.package-lock.json`, `web/.angular/cache/22.1.3/web/` and the 77-byte `web/src/environments/environment.production.ts`. Under `web/dist/web/`, the review found `3rdpartylicenses.txt`, `prerendered-routes.json` and the browser outputs `favicon.ico`, `index.html`, `main-WOLNAQ2T.js`, `polyfills-5CFQRCPP.js` and `styles-5INURTSO.css`. The closing `web/dist/test-out/` contained zero files.
- Each of the three Lambda projects contained four files in `bin/` and 21 in `obj/`. The test project contained 107 in `bin/` and 22 in `obj/`.
- The fresh Terraform directory `C:\Users\Admin\AppData\Local\Temp\tmp.LxelM0vCNz` contained `LICENSE.txt` and `terraform-provider-aws_v5.100.0_x5.exe` under `providers/registry.terraform.io/hashicorp/aws/5.100.0/windows_amd64/`. The existing ignored `foundation/.terraform/` tree also contained these two provider files.

At `2026-12-08T17:46:13.1017900Z` the closing inventory matched the handoff. HEAD was `8ced89c59e8d8e5aa6d243322c74dd2fd916ead3`. All nine inventory commands exited 0 at handoff and close. Git reported 80 tracked files, the coordinator's sole unstaged edit to `docs/build-progress.md` and zero staged, untracked or tracked-but-ignored paths. The ignored path list matched. The whitespace check passed with an LF-to-CRLF notice for the progress log.

The 82-file manifest was `F3E4E5EC41E9B6343A25FBEE2BB0604E85C7A52ADD449234787A1707DD559C42`. Each of the six locks matched its M1d.1 r1 closing hash, and both bootstrap files matched the opening hashes. The progress SHA-256 through the review was `B54949999C3175468C79F5EC4D9AD70B91CAAD72C7B507422DA5300EB7BCCAF6`. The incremental source diff was empty. M1a through M1d have passing independent review evidence.

### SERVICE-BOOT r1

The coordinator installed the following three regular files. Each file matched its complete scaffold section 6 block byte for byte in UTF-8 with LF endings.

| Added path | Bytes | SHA-256 |
|---|---:|---|
| `.codex/agents/restaurant-planner.toml` | 846 | `FC8887EE65BD2C5A9851951DD37A121DF40DF7E3A40AD0EF0987E8F31A7E993D` |
| `.agents/skills/restaurant-contract/SKILL.md` | 1343 | `6F6FF399A1090FA3823A2C2D4EC46CB032C45F351A58A0845F8941630445CD0A` |
| `.agents/skills/restaurant-platform-proof/SKILL.md` | 1303 | `443AA4AB5C6E645B9CAFFA296BB26A00C5FA7DE2B5DA941AA577A7E08F98C1BF` |

The two edited paths were `AGENTS.md` and `docs/build-progress.md`. The original instruction bytes matched the opening SHA-256. The suffix matched one blank line and all eight lines of the fourth block. The resulting file measured 1603 bytes, with SHA-256 `B691E6A295A158B1FEEB513DBF3061301CCDCC87B521A536091E8CAD6A0831A1`. The progress edits recorded approval before installation and results afterward.

The file comparison and all four Git checks exited 0. Git showed the two unstaged edits and the three untracked files listed above. The staged inventory was empty. Git issued LF-to-CRLF notices for the two edited paths. The installation downloaded zero files. The observed paths and contents matched the approved revision.

### SERVICE-BOOT.DISCOVER r1

| Check | Observation |
|---|---|
| Opening baseline | At `2026-12-08T18:22:31.4561584Z`, the root, HEAD, five dirty paths and 16 input hashes matched. The coordinator recorded approval before running discovery. |
| Client and shell | `codex.cmd --version` printed `codex-cli 0.172.0` and exited 0. It also reported `WARNING: proceeding, even though we could not create PATH aliases: Could not find home directory`. The OS was `Microsoft Windows NT 10.0.26200.0`. The shell was `C:\WINDOWS\System32\WindowsPowerShell\v1.0\powershell.exe`, version `5.1.26100.9818`. |
| Installed definitions and loaded instructions | All nine regular files matched their approved SHA-256 values. The active instruction block for `C:\Users\Admin\IdeaProjects\green-and-tasty\AGENTS.md` matched the full root file, including the eight SERVICE-BOOT lines. |
| Agent selector | All four project names and descriptions matched their installed TOML files. The selector listed `restaurant_builder`, `restaurant_tests`, `restaurant_reviewer` and `restaurant_planner`. |
| Skill catalog | All four names, descriptions and repository paths matched. The catalog mapped `propose-diff`, `scaffold-proof`, `restaurant-contract` and `restaurant-platform-proof` to their respective `.agents/skills/<name>/SKILL.md` files under the repository root. |
| Closing inventory | At `2026-12-08T18:23:30.1963182Z`, all four Git checks exited 0 and all nine definition hashes still matched. Git listed the same two unstaged and three untracked paths, with zero staged paths. It emitted LF-to-CRLF notices for the two tracked edits. Only the coordinator's progress log changed during discovery. |

GATE-05 passed for SERVICE-BOOT. Discovery downloaded and generated zero files and dispatched zero agents.

## Open work
| Slice | Failed check or exact missing input | Effect | Concrete next action and owner |
|---|---|---|---|
| M2c.TEST r3 | `API-GW-FUNCTION-API-ROLE` can pass without `dynamodb:Scan` on Dishes or Orders. | Remaining inspection, replay and BUILD are pending. The real API role manifest is absent. M7b and M7d retain live cross-year checks. | On developer request, `restaurant_tests` proposes checks for both table scans and independent omission cases. A separate independent review must pass before BUILD. |
