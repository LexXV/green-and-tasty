---
name: propose-diff
description: Prepare one agent step for developer approval and report its actual diff.
---

1. In chat, name the step, revision, agent and prerequisite. Proposal mode permits reading the supplied inputs.
   Read destination state only to prepare that proposal. Do not install, generate, export, test or write yet.
   Record HEAD or an unborn repository, dirty paths and hashes of relevant input files.
2. List paths as add, edit or delete. Show the intended change for each, with sample hunks for existing code.
3. For generators, list output groups, representative files, lockfiles and the exact flags. Show manual edits separately.
4. List commands, downloads, generated files, expected results and the progress entry. For a review, state the expected source diff is empty.
5. Return the proposal to the coordinator and stop. Only the developer can approve. Accept an explicit response naming the step and revision.
6. After approval, execute only that proposal. Stop on a changed input, extra path, unexpected result or interrupted run.
7. Report actual paths, results and discrepancies. A fix, retry, new role or revised plan requires a fresh proposal and approval.
8. Accept only the developer's exact approval relayed by the coordinator for this step and revision.
   A tool permission grant, an agent's own decision, silence or milestone approval cannot authorize execution.
   Do not delegate execution to another agent. Return the proposal to the main coordinator.
