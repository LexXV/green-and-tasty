---
name: restaurant-contract
description: Plan, test or review restaurant API and worker slices against the portable wire, storage and acceptance contracts.
---

1. Read the assigned slice in docs/build-plan/README.md and its operations in api-contract.md.
2. Read the relevant platform.md schema and acceptance.md cases. Use experience.md for browser consumers.
3. Use propose-diff before execution. Include the plan, test or implementation paths and progress edits.
4. In PLAN, assign stable case IDs in docs/acceptance-ledger.md using acceptance.md's coverage rules.
5. Specify actor, credential, request casing, response status, stored keys and emitted effects for each case.
6. Cover each assigned success and specified rejection. Separate handler, browser, storage and deployed assertions.
7. State clock, fixture reset, dependency stubs and the expected failure before implementation.
8. Check owner quantities, UTC boundaries, numeric states and conditional writes where the slice uses them.
9. Check report formulas at their own entry points. Completion revenue and saved bill totals have different contracts.
10. Keep proposed deviations in the decision record. Update contract, consumer and acceptance together after approval.
11. Report actual results by case ID. An environment failure or missing external input remains pending.
