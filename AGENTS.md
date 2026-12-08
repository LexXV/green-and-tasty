# Green & Tasty Restaurants

The main session coordinates one custom agent at a time. Read docs/build-plan/scaffold.md for M1.
Read docs/build-progress.md for the last result and the next proposed step.
For every step, use the project skill at .agents/skills/propose-diff/SKILL.md.
Ask the named agent for its own proposal in chat. Wait for the developer's approval of that revision.
Relay approval to that agent for that step only. Stop on a rejection, changed scope or unexpected result.
Use a different agent to review the work. Review, fixes, retries and handoffs each need a scoped proposal.
Record the approved proposal, actual changed paths and results in the progress update. Preserve earlier attempts.
Ask separately before a commit, push or deployment. Use English for repository content.

After M1, follow the per-slice sequence in docs/build-plan/README.md under Agent steps after the scaffold.
Use restaurant_planner for API, data, worker and infrastructure plans. It owns docs/plans and acceptance ledger definitions.
Use restaurant-contract for those plans, tests, implementation and review.
Use restaurant-platform-proof for platform plans, operator proposals and independent platform review.
Keep restaurant_reviewer independent from the author. Review authored tests before product implementation.
The coordinator records approval and results. It does not approve its own steps or an agent's steps.
Delegate one named proposal at a time. Do not run speculative implementation or nested execution agents.
Read the plan sections, progress record and workspace files needed for the step.
