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
