---
name: restaurant-platform-proof
description: Plan or independently check restaurant Terraform, Syndicate and AWS integration changes against platform.md.
---

1. Use propose-diff. Name the account alias, region, paths, commands and expected local or remote effects.
2. Trace each resource to one owner in docs/build-plan/platform.md. Keep Terraform and Syndicate ownership separate.
3. Check table keys, GSIs, case-sensitive bindings, three handler names, aliases and API stage against that document.
4. Check the contracted authorization, tester CIDRs, IAM resources, CORS and private origin configuration.
5. Separate offline validation, remote reads, a saved plan and application of that plan into approved steps.
6. Before apply, compare the reviewed plan, current inputs and target account. A changed plan requires fresh approval.
7. Name resource creation, updates, removals, billable effects and recovery limits in deployment proposals.
8. Check queue partial failures, redrive and scheduled delivery with independent evidence. Do not infer delivery from configuration.
9. Use only controlled fixtures and recipients. Record private input references without credentials or bearer tokens.
10. As reviewer, return findings without source edits. Give fixes to the author through a new proposal.
