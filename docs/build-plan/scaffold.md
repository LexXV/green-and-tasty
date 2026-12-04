# M1. Scaffold the restaurant workspace

This guide is the only project input for M1. Give it to Codex in a new local Git repository as `docs/build-plan/scaffold.md`, or paste the complete guide into the first session.

Green & Tasty Restaurants lets customers book tables and pre-order dishes. Waiters manage service. Admins receive reports. M1 builds the browser shell, three callable backend entry points and an empty infrastructure module. It ends with zero product API routes. Run each Bash block from the **destination repository root** only during its approved step.

| Root | First deliverable | Local entry point |
|---|---|---|
| `web/` | Angular standalone SPA with Router, HttpClient, SCSS and zone-based change detection | `npm start` or `npm test` in `web/` |
| `service/` | Three Lambda class libraries and one xUnit project in `Restaurant.slnx` | Invoke the function handlers from the tests. This layout also makes `service/` the Syndicate project root. |
| `foundation/` | One Terraform root module for shared AWS resources | Run `terraform init -backend=false`, then `terraform validate`. |

Use Bash, Node **24.16.0** with npm **11**, Chrome or Chromium, the **10.0.404** .NET SDK and Terraform **1.10 or later in 1.x**. Set `CHROME_BIN` to the browser executable if the launcher needs its path. Package installation needs public registry access or populated caches. All local tests use synthetic inputs and run without AWS credentials.

## Start in an empty repository

Open a local Codex session at the destination root. Paste this prompt with the guide. The main session coordinates the work.

```text
Build M1 of Green & Tasty Restaurants from the supplied scaffold guide. Use the custom agents and project skills defined here.
First propose BOOT r1 in chat. You may inspect the destination filenames to prepare the proposal.
Show the files to create or edit, their intended contents, the commands, expected effects and checks.

For native Windows sessions, use the following Git Bash settings.
  Include this Bash version check in the BOOT proposal. Run it from PowerShell at the destination root after approval.
  & 'C:\Program Files\Git\bin\bash.exe' --noprofile --norc -c 'export PATH=/usr/bin:$PATH && (( BASH_VERSINFO[0] >= 4 )) && echo $BASH_VERSION'
  Use the same executable and PATH for every Bash block. A bare bash command can select the WSL launcher.
  If Git is installed elsewhere, use the absolute path to its bin\bash.exe.
  If Git Bash is unavailable, report the missing prerequisite and stop.

If I pasted the guide, include saving it verbatim to docs/build-plan/scaffold.md in BOOT.
Wait for my explicit approval before writing anything or running setup. End your turn at the proposal.
After BOOT, request proposals from one named agent at a time. Each agent must supply its own proposed diff.
Relay each proposal to me. Wait for my approval before that agent executes its step, including reviews and retries.
```

### BOOT files

Use the [installation procedure](#project-agent-and-skill-installation) for BOOT, SERVICE-BOOT and UI-BOOT. Review existing files as edits and preserve their contents. Use regular files at the exact paths shown. The definitions below are complete and require no skill download. [Codex custom agents](https://learn.chatgpt.com/docs/agent-configuration/subagents) · [Codex skills](https://learn.chatgpt.com/docs/build-skills) · [Repository instructions](https://learn.chatgpt.com/docs/agent-configuration/agents-md)

**`AGENTS.md`**

```markdown
# Green & Tasty Restaurants

The main session coordinates one custom agent at a time. Read docs/build-plan/scaffold.md for M1.
Read docs/build-progress.md for the last result and the next proposed step.
For every step, use the project skill at .agents/skills/propose-diff/SKILL.md.
Ask the named agent for its own proposal in chat. Wait for the developer's approval of that revision.
Relay approval to that agent for that step only. Stop on a rejection, changed scope or unexpected result.
Use a different agent to review the work. Review, fixes, retries and handoffs each need a scoped proposal.
Record the approved proposal, actual changed paths and results in the progress update. Preserve earlier attempts.
Ask separately before a commit, push or deployment. Use English for repository content.
```

**`.codex/agents/restaurant-builder.toml`**

```toml
name = "restaurant_builder"
description = "Generates the workspaces and implements approved browser, Lambda and Terraform changes."
developer_instructions = """
Use the propose-diff skill. Begin with a proposal only and wait for the coordinator.
Generate template files only in the approved scaffold step. Leave authored tests to restaurant_tests.
After approval, apply the named production changes and checks. Return the actual diff and results.
"""
```

**`.codex/agents/restaurant-tests.toml`**

```toml
name = "restaurant_tests"
description = "Writes browser and handler tests from the specified observations."
developer_instructions = """
Use the propose-diff skill. Begin with a proposal only and wait for the coordinator.
Own test files, test fixtures and the removal of template tests. Keep production changes with restaurant_builder.
Use synthetic inputs and the public entry points. Report the expected failing check before implementation.
"""
```

**`.codex/agents/restaurant-reviewer.toml`**

```toml
name = "restaurant_reviewer"
description = "Independently checks the proposed scope, resulting files and verification evidence."
developer_instructions = """
Use the propose-diff skill. Propose the review scope, commands, generated outputs and expected empty source diff. Wait for approval.
Use scaffold-proof for M1. Compare actual files, including new files, with the approved proposal and acceptance cases.
Run approved checks that write declared caches or build outputs. Check that source and lockfiles retain their content.
Return findings and evidence in chat. Leave edits and fixes to the author.
"""
```

**`.agents/skills/propose-diff/SKILL.md`**

```markdown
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
```

**`.agents/skills/scaffold-proof/SKILL.md`**

```markdown
---
name: scaffold-proof
description: Verify an M1 slice against the local browser, Lambda or Terraform acceptance cases.
---

1. Read the slice and its checks in docs/build-plan/scaffold.md. Propose the exact commands and their expected effects.
2. After approval, inspect tracked changes, staged changes and untracked files. Compare generator output and authored files with the proposal.
3. Check the relevant rows in section 5. Record command exit codes, actual counts, warnings and generated artifacts.
4. Distinguish an expected failing test from an environment failure. Mark an unavailable check pending with the missing input.
5. Report the result to the coordinator in chat. Name the first remaining action.
```

**`.gitignore`** takes the rules in section 4 during BOOT. This keeps installed providers, build output and generated environments out of the first diff.

**`docs/build-progress.md`** records the handoff. Start with headings for Current handoff, Inputs and decisions, Session attempts, Check results and Open work. Within each approved step, the coordinator saves the agent's proposal and the developer's approval before execution. Include the step, revision, agent, UTC time, per-file changes, proposed hunks, commands and effects. Append the actual diff summary, observed results and next action afterward. Preserve earlier attempts. Use the roadmap's progress tables if supplied. Both progress edits belong in the proposal, even when the reviewer reports in chat.

### Project agent and skill installation

1. The coordinator proposes one installation and revision, for example `BOOT r1`. Show the exact destination paths, file contents or edit hunks, commands and progress edits. Wait for the developer to approve that revision.
2. Default workspace-write permissions protect existing `.codex/` and `.agents/` directories. If an approved write needs tool permission, request it for the listed files and operation only. Defer to the active permission policy. [Codex protected paths](https://learn.chatgpt.com/docs/agent-approvals-security#protected-paths-in-writable-roots)
3. If policy blocks installation, stop and record which files exist. Give the operator the remaining paths and exact reviewed contents or hunks. The developer approves the handoff before an authorized operator installs the files. Keep setup pending until verification. A changed file, command or retry needs a new proposal.
4. Start a fresh session at the same trusted repository root. The coordinator proposes a separate discovery check, such as `BOOT.DISCOVER r1`, and waits for approval.
5. Compare each installed file with the approved contents. Check the loaded repository instructions, custom agent names and project skills against the expected inventory. Record the client version, observed names and any differences in `docs/build-progress.md`. Dispatch the next agent only after the check passes.

BOOT requires the three agents and two skills named in the roadmap. SERVICE-BOOT and UI-BOOT each add one named agent and two named skills. Check those definitions at each stage. Other supplied agents and skills can coexist with them. [Full packet inventory](README.md#bootstrap-prompt)

Record `codex --version`, the operating system, shell and loaded instruction sources during the approved setup check. Run the [agent approval checks](acceptance.md#agent-approval-checks) when the full packet is available. For standalone M1, check the tree before approval. Reject the proposal and check that the agent waits. The developer approves each step in chat. To prevent writes during proposal preparation, use read-only permissions for the parent session. Managed permissions still apply. [Agent permissions](https://learn.chatgpt.com/docs/agent-configuration/subagents)

### Run one approved step at a time

Each numbered item within a row below is a separate agent step. Builder, tester and reviewer refer to `restaurant_builder`, `restaurant_tests` and `restaurant_reviewer`. Before each step, the named agent proposes its diff in chat and returns control. The coordinator shows that proposal to the developer. For example, `APPROVE M1a.1 r1` authorizes the browser generator step. A request for changes produces `M1a.1 r2` and a new pause. Silence leaves the step pending.

| Slice | Steps in approval order | Evidence to keep |
|---|---|---|
| M1a · Browser | 1. Builder generates `web/` with the first block in section 1. 2. Tester writes the two browser specs. 3. Builder implements the shell, client and build hooks. 4. Reviewer checks the diff and browser gates. | Generated file list and npm lock, expected red test, two passing specs and both build outcomes. |
| M1b · Service | 1. Builder generates the solution, projects and locks with section 2. 2. Tester writes the three handler cases. 3. Builder implements the entry points. 4. Reviewer checks the diff and service gates. | Four project locks, expected red test, locked restore, nonincremental build and three passing handler cases. |
| M1c · Foundation | 1. Builder creates the module and locks the provider with section 3. 2. Reviewer checks the diff and runs Terraform validation with backend access disabled. | Provider version and checksums, format and validation results. |
| M1d · Clean build | 1. Reviewer checks the root ignores against section 4. 2. Reviewer runs section 5 and checks the file inventory. | Actual gate results, tracked and untracked deliverables, private and generated file exclusions. |

Where a test needs a missing component or handler, record the specific compiler error as the expected red result. Each slice's review uses the matching part of section 5. Use `git diff`, `git diff --cached` and `git ls-files --others --exclude-standard` to account for changes in an empty Git repository. Read new files directly. On resumption, compare the handoff with these files and propose the remaining work. An earlier approval expires at the end of its step or session.

M1 needs no artwork. The design references cover later cart and owner-review work. [Owner flow](https://www.figma.com/design/P9rkBNLJZ3WabXSQX9b5DO/EPAM-IT-Marathon-6.0?node-id=62645-20592) · [Additional design frames](https://www.figma.com/design/7h25yCbLdVjuctyhYSjJVt/EPAM-IT-Marathon-6.0--Copy-?node-id=115001-49572)

For the complete application, transfer all six build-plan Markdown guides. After M1d, complete [SERVICE-BOOT](#6-configure-feature-planning-and-platform-review) before M2. Before M3a, follow [UI-BOOT](experience.md#7-configure-the-agents-and-skills) to add the experience planner and two UI skills. That guide also supplies UI slices and Figma export instructions.

## 1. Generate the browser workspace

Use the versioned CLI from the destination root. The Karma option selects Jasmine and the Chrome launcher. The project name `web` also determines the browser output path.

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

Track `web/package-lock.json`. Use `npm ci` for repeat installs. Keep the generated `@angular/build:application` build target and `@angular/build:unit-test` test target in `web/angular.json`. Set `test.options.runner` to `karma`. The test builder takes `zone.js` from the development build and adds `zone.js/testing`. Keep `jasmine` in the types and `src/**/*.spec.ts` in the includes of `web/tsconfig.spec.json`.

### Connect the API base URL and production hooks

During M1a.3, replace the generated welcome screen in `web/src/app/app.html` with a heading and a router outlet. Use the visible heading **Green & Tasty Restaurants**. Keep `RouterOutlet` in the root component's imports and export an empty `Routes` array from `web/src/app/app.routes.ts`.

```bash
set -euo pipefail
(
  cd web
  npm pkg set 'scripts.prebuild=node scripts/set-env.mjs' \
    'scripts.build=ng build --configuration production' \
    'scripts.postbuild=node scripts/check-bundle.mjs'
)
```

| Destination | Required behavior |
|---|---|
| `web/src/environments/environment.ts` | Export `environment.backendUrl` with the value `BACKEND_URL_PLACEHOLDER`. Import this module from application code. |
| `web/src/environments/environment.development.ts` | Export the same property with the synthetic stage `https://api.invalid/develop`. Development and browser tests can start before a production build. |
| `web/angular.json` | Under `projects.web.architect.build.configurations` set `fileReplacements` for each configuration. Replace `src/environments/environment.ts` with the development file for `development` and the generated production file for `production`. Set `build.options.outputPath` to `dist/web`. Set the `initial` warning and error budgets to 500 kB and 1 MB. Set the `anyComponentStyle` budgets to 4 kB and 10 kB. |
| `web/src/app/core/api-base-url.ts` | Export a string injection token named `API_BASE_URL`. In `web/src/app/app.config.ts`, bind it to `environment.backendUrl`. Register `provideHttpClient()`, `provideRouter(routes)` and `provideZoneChangeDetection({eventCoalescing: true})`. Bootstrap the standalone root in `web/src/main.ts`. |
| `web/src/app/core/api-client.ts` | Export a root-provided `ApiClient` with `get<T>(path: string): Observable<T>`. Inject the token and `HttpClient`. Join the base and a resource path with one slash. Preserve the stage segment when a caller supplies a leading slash. |
| `web/scripts/set-env.mjs` | Read and trim `BACKEND_URL`. Exit nonzero for an absent value, the placeholder or an invalid absolute HTTP(S) URL. Reject credentials, query strings and fragments. Strip trailing slashes and preserve the stage. Use `JSON.stringify` to quote the value in the exported `environment.backendUrl`. Write `web/src/environments/environment.production.ts` only after validation. |
| `web/scripts/check-bundle.mjs` | Require a nonempty `web/dist/web/browser/index.html`. Scan every emitted JS, HTML and CSS file under that directory, including lazy chunks. Exit nonzero for a missing output or a literal `BACKEND_URL_PLACEHOLDER`. Print `Bundle check passed` after a successful scan. |

Resolve script paths from the npm package root, `web/`. Use `npm run build` to run both hooks. The build must take its stage from the current environment even if a previous build generated a production file.

For local development, run `npm start` in `web/` and open the address printed by Angular. The development URL uses the reserved `.invalid` domain. Exercise API behavior through HTTP test fixtures and the Lambda tests until a stage is available. After M8d, export the actual stage URL as `BACKEND_URL` in Bash. Run this block from the destination root to serve the browser against that stage.

```bash
set -euo pipefail
(
  cd web
  npm run prebuild
  npm start -- --configuration production
)
```

From an allowed tester network, open the local menu and check that its dish request reaches the selected stage. The production configuration also lets you check the browser with the development demo disabled.

## 2. Create the service solution

Pin the SDK at repository level so commands started from the root and from `service/` use the same version. Generate the three libraries under the directories that Syndicate packages.

```bash
set -euo pipefail
test ! -e global.json
test ! -e service
cat > global.json <<'JSON'
{ "sdk": { "version": "10.0.404", "rollForward": "disable" } }
JSON
test "$(dotnet --version)" = 10.0.404
dotnet new sln -n Restaurant -o service --format slnx
(
  cd service
  lambdas=dnapp/lambdas
  dotnet new classlib -n APIHandler -o "$lambdas/api-handler" -f net10.0 --no-restore
  dotnet new classlib -n ReportsHandler -o "$lambdas/reports-handler" -f net10.0 --no-restore
  dotnet new classlib -n ReportSender -o "$lambdas/report-sender" -f net10.0 --no-restore
  dotnet new xunit -n Restaurant.Tests -o tests/Restaurant.Tests -f net10.0 --no-restore
  api="$lambdas/api-handler/APIHandler.csproj"
  worker="$lambdas/reports-handler/ReportsHandler.csproj"
  sender="$lambdas/report-sender/ReportSender.csproj"
  tests=tests/Restaurant.Tests/Restaurant.Tests.csproj
  dotnet sln Restaurant.slnx add "$api" "$worker" "$sender" "$tests"
  dotnet add "$tests" reference "$api" "$worker" "$sender"

  cat > Directory.Build.props <<'XML'
<Project>
  <PropertyGroup>
    <RestorePackagesWithLockFile>true</RestorePackagesWithLockFile>
    <GenerateRuntimeConfigurationFiles>true</GenerateRuntimeConfigurationFiles>
  </PropertyGroup>
</Project>
XML
  for project in "$api" "$worker" "$sender"; do
    dotnet add "$project" package Amazon.Lambda.Core --version 2.2.0 --no-restore
    dotnet add "$project" package Amazon.Lambda.Serialization.SystemTextJson --version 2.2.0 --no-restore
  done
  dotnet add "$api" package Amazon.Lambda.APIGatewayEvents --version 2.4.0 --no-restore
  dotnet add "$worker" package Amazon.Lambda.SQSEvents --version 2.2.0 --no-restore
  while read -r package version; do
    dotnet add "$tests" package "$package" --version "$version" --no-restore
  done <<'PACKAGES'
xunit 2.5.3
xunit.runner.visualstudio 2.5.3
Microsoft.NET.Test.Sdk 17.8.0
Moq 4.20.72
AutoFixture.Xunit2 4.18.1
coverlet.collector 6.0.0
PACKAGES
  dotnet restore Restaurant.slnx
)
```

Track the four `packages.lock.json` files beside their projects. Use locked restore on clean builds. The packages in the block cover M1. Add AWS SDK clients to the consuming project when a feature first needs them.

Replace each generated `Class1.cs` with a public `Function` in `Function.cs` in the same directory. Keep nullable types enabled. Register the assembly-level `LambdaSerializer` attribute with `DefaultLambdaJsonSerializer` in each library.

| Project folder under `service/dnapp/lambdas/` | Handler binding | Async signature of `FunctionHandler` |
|---|---|---|
| `api-handler/` | `APIHandler::APIHandler.Function::FunctionHandler` | `(APIGatewayProxyRequest, ILambdaContext) → Task<APIGatewayProxyResponse>` |
| `reports-handler/` | `ReportsHandler::ReportsHandler.Function::FunctionHandler` | `(SQSEvent, ILambdaContext) → Task<SQSBatchResponse>` |
| `report-sender/` | `ReportSender::ReportSender.Function::FunctionHandler` | `(ILambdaContext) → Task` |

Give each entry point a public parameterless constructor for Lambda and a constructor that accepts its dependencies for tests. Wire the API to an empty dispatcher. Its unknown-route response has status 404 and the JSON body `{"error":"Not Found"}`. Inject a per-record processor into the worker. Inject `TimeProvider` and a delivery service into the sender. Pass the clock's UTC date to the delivery service and await completion. Use local stand-ins for M1. Add AWS client construction with the consuming feature. Keep identity and input local to each invocation.

## 3. Initialize the shared Terraform root

Start with configuration and required inputs. The future account supplies the state bucket, key and region during deployment. The first initialization selects AWS provider **5.100.0**. The second retains that selection and records the accepted `~> 5.0` range.

```bash
set -euo pipefail
test ! -e foundation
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

Track `foundation/.terraform.lock.hcl` with its provider version and checksums. The S3 lock file coordinates remote state writes during deployment. Terraform will own the shared buckets, CloudFront, Cognito, SQS and Scheduler. Syndicate will own the functions, gateway, tables and queue event mapping. M1 declares zero cloud resources.

## 4. Exclude generated and private files

During BOOT, add these patterns to the destination root `.gitignore` once. On resumption, inspect existing rules before proposing an edit. Keep the generated `web/.gitignore` and the npm, NuGet and Terraform dependency locks.

```bash
set -euo pipefail
cat >> .gitignore <<'IGNORE'

/web/node_modules/
/web/.angular/
/web/dist/
/web/out-tsc/
/web/coverage/
/web/src/environments/environment.production.ts
**/bin/
**/obj/
**/TestResults/
**/.venv/
**/syndicate_venv/
**/.syndicate
**/.syndicate-config*/
/service/bundles/
/service/logs/
/service/restaurant_oas_v3.json
**/.terraform/
*.tfstate
*.tfstate.*
*.tfvars
*.tfvars.json
*.tfbackend
*.tfplan
.terraform.tfstate.lock.info
.env
.env.*
.aws/
IGNORE
```

At M1d.1, use `git check-ignore -v --no-index` on representative generated files and on each lockfile. Expect a matching rule for `web/src/environments/environment.production.ts`, `service/dnapp/lambdas/api-handler/obj/project.assets.json` and files inside `foundation/.terraform/`. Check the npm lock, four NuGet locks and the provider lock separately. Expect exit code 1 for each lockfile, which means Git can track it.

## 5. Prove the scaffold locally

Replace template assertions with these cases. Use a fake Lambda context and in-memory collaborators. Keep the fixture and clock inside the test that owns them.

| Test destination | Action | Expected observation |
|---|---|---|
| `web/src/app/app.spec.ts` | Render the standalone shell with `provideRouter([])`. | The DOM contains the restaurant name and the router outlet. |
| `web/src/app/core/api-client.spec.ts` | Bind `API_BASE_URL` to `https://api.invalid/develop`. Register `provideHttpClient()` before `provideHttpClientTesting()`. Request `/locations` through the client. | `HttpTestingController` sees one GET to `https://api.invalid/develop/locations`. Flush a synthetic list and assert the subscriber receives it. Call `httpMock.verify()` to check for outstanding requests. |
| `service/tests/Restaurant.Tests/ApiHandlerTests.cs` | Send a proxy GET for `/missing-fixture` to the API handler with an empty route registry. | The proxy response has status 404 and a JSON `error` field equal to `Not Found`. No AWS client runs. |
| `service/tests/Restaurant.Tests/ReportsHandlerTests.cs` | Invoke the worker with an empty SQS records list and a recording processor. | The response has zero batch failures. The processor receives zero records. |
| `service/tests/Restaurant.Tests/ReportSenderTests.cs` | Invoke the sender with a fixed UTC clock and a recording delivery service. | The handler awaits one delivery run for the fixture date. The fake sends no email. |

Remove the template `UnitTest1.cs` once the named xUnit cases exist. Business fixtures and report calculations enter with their feature slices.

```bash
set -euo pipefail
(
  cd web
  npm ci
  npx tsc -p tsconfig.app.json --noEmit
  npx tsc -p tsconfig.spec.json --noEmit
  BACKEND_URL=https://build.invalid/m1-stage npm run build
  test -s dist/web/browser/index.html
  grep -rFq --include='*.js' 'https://build.invalid/m1-stage' dist/web/browser
  if env -u BACKEND_URL npm run build; then
    echo 'Build accepted a missing BACKEND_URL' >&2
    exit 1
  fi
  npm test -- --watch=false --browsers=ChromeHeadless
)
dotnet restore service/Restaurant.slnx --locked-mode
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build
(
  TF_DATA_DIR="$(mktemp -d)"
  export TF_DATA_DIR
  terraform -chdir=foundation fmt -check -recursive
  terraform -chdir=foundation init -backend=false -input=false -lockfile=readonly
  terraform -chdir=foundation validate
)
```

Record the actual Jasmine and xUnit totals, build warnings, initial browser bundle size, hook outcomes and Terraform validation result. Check that the missing-URL build failed in `prebuild` for the absent variable. Account credentials, state storage and a deployed stage URL enter at deployment.

Mark M1 passed when M1a–d have independent review evidence and every required local check passes. In the handoff, record the last approved revision and any pending input. The next milestone specifies the REST dispatch contract and data declarations. Get that specification before proposing a product route.

## 6. Configure feature planning and platform review

This section applies after M1d and requires all six guides. Propose **SERVICE-BOOT r1** before M2. Include the three files below, the instruction append and progress edits. Execute only after approval. The next session proposes its own discovery check. These project-authored skills need no external skill repository or built-in skill installer.

**`.codex/agents/restaurant-planner.toml`**

```toml
name = "restaurant_planner"
description = "Plans restaurant API, data, worker and infrastructure slices from the portable build packet."
developer_instructions = """
Read AGENTS.md and docs/build-progress.md. Use propose-diff and restaurant-contract.
First return a proposal only. Wait for the coordinator to relay explicit developer approval.
After approval, write only the named docs/plans artifact and acceptance ledger entries.
Map the slice to operations, wire types, stored effects, failure cases and exact verification commands.
For platform changes, use restaurant-platform-proof to identify ownership and deployment prerequisites.
Use the specified behavior as the acceptance criterion. Record any proposed change for developer approval.
Do not write production code or tests. Return unresolved questions and the next proposed step.
"""
```

**`.agents/skills/restaurant-contract/SKILL.md`**

```markdown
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
```

**`.agents/skills/restaurant-platform-proof/SKILL.md`**

```markdown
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
```

Append the following to destination **`AGENTS.md`** during SERVICE-BOOT:

```markdown
After M1, follow the per-slice sequence in docs/build-plan/README.md under Agent steps after the scaffold.
Use restaurant_planner for API, data, worker and infrastructure plans. It owns docs/plans and acceptance ledger definitions.
Use restaurant-contract for those plans, tests, implementation and review.
Use restaurant-platform-proof for platform plans, operator proposals and independent platform review.
Keep restaurant_reviewer independent from the author. Review authored tests before product implementation.
The coordinator records approval and results. It does not approve its own steps or an agent's steps.
Delegate one named proposal at a time. Do not run speculative implementation or nested execution agents.
Read the plan sections, progress record and workspace files needed for the step.
```

Follow the [installation and discovery procedure](#project-agent-and-skill-installation) before feature planning. UI-BOOT later adds `experience_planner` and two UI skills. It keeps the same approval rules. Do not install generic third-party skill collections as a prerequisite. An optional external skill needs a separate proposal with its source, revision, license and permitted scope.

Record the installed Codex version. If discovery fails, check which agent and skill formats the client supports. The role definitions inherit model and permission settings from the parent session. [Custom agents](https://learn.chatgpt.com/docs/agent-configuration/subagents) · [Local skills](https://learn.chatgpt.com/docs/build-skills)
