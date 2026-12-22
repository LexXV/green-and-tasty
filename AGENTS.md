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

For UI work, follow docs/build-plan/experience.md sections 7–8.
Use experience_planner for slice plans and restaurant_reviewer for independent plan and result reviews.
Use restaurant-ui-contract for UI planning, tests and implementation. Use restaurant-ui-proof for UI reviews.
Use the `propose-diff` skill for every execution step, including plans, tests, reviews, fixes and asset exports.
Only proposal preparation may read the supplied inputs before approval. Do not execute the proposed work yet.
Never infer approval from silence, a passing review, a parent milestone approval or a tool permission grant.
