---
name: scaffold-proof
description: Verify an M1 slice against the local browser, Lambda or Terraform acceptance cases.
---

1. Read the slice and its checks in docs/build-plan/scaffold.md. Propose the exact commands and their expected effects.
2. After approval, inspect tracked changes, staged changes and untracked files. Compare generator output and authored files with the proposal.
3. Check the relevant rows in section 5. Record command exit codes, actual counts, warnings and generated artifacts.
4. Distinguish an expected failing test from an environment failure. Mark an unavailable check pending with the missing input.
5. Report the result to the coordinator in chat. Name the first remaining action.
