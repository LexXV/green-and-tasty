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
