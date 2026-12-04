# Green & Tasty Restaurants

The main session coordinates one custom agent at a time. Read docs/build-plan/scaffold.md for M1.
Read docs/build-progress.md for the last result and the next proposed step.
For every step, use the project skill at .agents/skills/propose-diff/SKILL.md.
Ask the named agent for its own proposal in chat. Wait for the developer's approval of that revision.
Relay approval to that agent for that step only. Stop on a rejection, changed scope or unexpected result.
Use a different agent to review the work. Review, fixes, retries and handoffs each need a scoped proposal.
Record the approved proposal, actual changed paths and results in the progress update. Preserve earlier attempts.
Ask separately before a commit, push or deployment. Use English for repository content.
