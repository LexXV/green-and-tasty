# Build progress

## Current handoff
- Last passing step: M1a.1 r2. See Check results.
- Next action: Ask restaurant_tests to propose M1a.2 r1 in chat.
- Required event: Developer approval of that proposal.

## Inputs and decisions
| ID | Affected slice | Baseline or exact question | Owner | Answer or private input reference | Status |
|---|---|---|---|---|---|
| BOOT-IN-01 | BOOT | Supplied build packet and artwork | Coordinator | See approved inventory and packet hash below | Received |
| BOOT-IN-02 | BOOT | Supplied repository AI files | Coordinator | None found | Recorded |
| BOOT-IN-03 | BOOT | Existing guide edits and ignore rules | Coordinator | Use working-copy guides and append missing rules | Approved |

## Session attempts
| Slice / step / revision | Agent / UTC time / developer approval | Status | Prerequisite evidence and inputs | Approved proposal | Actual changes |
|---|---|---|---|---|---|
| BOOT / BOOT / r1 | Main-session coordinator / 2026-12-04T14:24:19.0877300Z / APPROVE BOOT r1 | passed | Baseline below | BOOT r1 below | Added `AGENTS.md`, the three agent TOMLs and two skill files named below, and `docs/build-progress.md`. Appended 21 rules to `.gitignore`. Verification completed 2026-12-04T14:26:34.6451946Z. |
| BOOT / BOOT.DISCOVER / r1 | Main-session coordinator / 2026-12-04T14:41:49.4591404Z / APPROVE BOOT.DISCOVER r1 | failed | BOOT r1 and proposal baseline | BOOT.DISCOVER r1 above | Edited docs/build-progress.md only. Stopped at `codex --version`. Recorded 2026-12-04T14:42:38.5967581Z. |
| BOOT / BOOT.DISCOVER / r2 | Main-session coordinator / 2026-12-04T14:48:46.2743292Z / APPROVE BOOT.DISCOVER r2 | passed | BOOT r1 passed. Post-r1 baseline matched. | BOOT.DISCOVER r2 below | Edited docs/build-progress.md only. Completed 2026-12-04T14:49:16.2000072Z. |
| M1a / M1a.1 / r1 | restaurant_builder / 2026-12-04T15:07:49.1119257Z / APPROVE M1a.1 r1 | failed | BOOT.DISCOVER r2 passed. Opening baseline matched. | Approved M1a.1 r1 above the BOOT proposals | Edited `docs/build-progress.md` only. Zero generated files. The Node version check exited 1. Stopped by 2026-12-04T15:09:56.8244550Z. |
| M1a / M1a.1 / r2 | restaurant_builder / 2026-12-04T15:30:02.5019427Z / APPROVE M1a.1 r2 | passed | BOOT.DISCOVER r2 passed. Post-r1 baseline matched. | Approved M1a.1 r2 below | Edited `docs/build-progress.md` and generated `web/`. See the full path inventory under Check results. Closed 2026-12-04T15:36:03.1789447Z. |

### Approved M1a.1 r2

The developer approved `APPROVE M1a.1 r2` in chat. The coordinator recorded the approval at the opening of this attempt. BOOT.DISCOVER r2 passed. M1a.1 r1 stopped before creating `web/`. The inspected JetBrains runtime was v24.22.1 and nvm4w pointed to v24.19.0. The builder will select the official portable Windows x64 Node v24.16.0 and its bundled npm in this process.

#### Opening baseline

Run from `C:\Users\Admin\IdeaProjects\green-and-tasty`. Compare HEAD, status, the absence of `web/` and the six input hashes before the coordinator opens this entry. Expect `2d0df24af2779911cbdfc58a948cdf745712a4d8`, `## main...origin/main`, one unstaged edit to `docs/build-progress.md`, zero staged or untracked paths, and `False` for `web`.

| Input | SHA-256 |
|---|---|
| `AGENTS.md` | `20E72C4DC2A60637FDD444002C018767B685B2969F8AC97999DCFCCA99AEDB5C` |
| `.codex/agents/restaurant-builder.toml` | `D494EE75DB04E6BBB36C87B875BFF7B928B4BDD7CD3357BDD018FE01E93F9E37` |
| `.agents/skills/propose-diff/SKILL.md` | `EF2626705F495EE9350671E4BB485E01015B173DA67F9B807D550D3A50A65EE1` |
| `.gitignore` | `9446DC4DF4557B6078C11C742ABD6184999150D84713B8C87881099E00467E62` |
| `docs/build-plan/scaffold.md` | `DC6ACA37AAB429CA027576F984DA1C411F99D725B21E47305D3FC5ADD7DF1BFF` |
| `docs/build-progress.md` | `CF0DEBE4313C819E43096F465386F59A3F8C7923AD400E285B51DAD6F85C3BF0` |

```powershell
$ErrorActionPreference = 'Stop'
function RepoGit {
    & git -c safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty --no-optional-locks @args
    if ($LASTEXITCODE -ne 0) { throw "Git exited $LASTEXITCODE" }
}
RepoGit rev-parse --verify HEAD
RepoGit status --porcelain=v1 --branch --untracked-files=all
Test-Path -LiteralPath 'web'
Get-FileHash -Algorithm SHA256 -LiteralPath 'AGENTS.md','.codex/agents/restaurant-builder.toml','.agents/skills/propose-diff/SKILL.md','.gitignore','docs/build-plan/scaffold.md','docs/build-progress.md' | Format-List Path,Hash
[DateTime]::UtcNow.ToString('o')
```

#### Node selection and generator

The builder runs setup, generation and checks in one PowerShell invocation with `RepoGit` defined above. Download the Node ZIP and published checksum manifest from `nodejs.org`. npm may download the versioned CLI, registry metadata, dependency tarballs and platform-specific packages. The unique temporary directory retains the manifest, ZIP, extracted toolchain, two Bash files and npm cache/logs for diagnosis.

```powershell
$ErrorActionPreference = 'Stop'
$bash = 'C:\Program Files\Git\bin\bash.exe'
$run = Join-Path ([IO.Path]::GetTempPath()) ('m1a1-r2-' + [guid]::NewGuid().ToString('N'))
[void][IO.Directory]::CreateDirectory($run)
$base = 'https://nodejs.org/dist/v24.16.0'
$name = 'node-v24.16.0-win-x64.zip'
$zip = Join-Path $run $name
$manifest = Join-Path $run 'SHASUMS256.txt'
Invoke-WebRequest -UseBasicParsing -Uri "$base/SHASUMS256.txt" -OutFile $manifest
$sums = [IO.File]::ReadAllText($manifest, [Text.Encoding]::ASCII)
$match = [regex]::Matches([string]$sums, '(?m)^([a-fA-F0-9]{64})[ \t]+\*?node-v24\.16\.0-win-x64\.zip\r?$')
if ($match.Count -ne 1) { throw 'Expected one checksum for the Windows x64 ZIP' }
Invoke-WebRequest -UseBasicParsing -Uri "$base/$name" -OutFile $zip
$zipHash = (Get-FileHash -Algorithm SHA256 -LiteralPath $zip).Hash
if ($zipHash -ine $match[0].Groups[1].Value) { throw 'Node archive checksum mismatch' }
"Node ZIP SHA-256 $zipHash"
Expand-Archive -LiteralPath $zip -DestinationPath $run
$env:M1_NODE_DIR = Join-Path $run 'node-v24.16.0-win-x64'
$env:Path = "$env:M1_NODE_DIR;$env:Path"
$env:npm_config_cache = Join-Path $run 'npm-cache'
$env:NG_CLI_ANALYTICS = 'false'

$guide = 'docs/build-plan/scaffold.md'
if ((Get-FileHash $guide).Hash -ne 'DC6ACA37AAB429CA027576F984DA1C411F99D725B21E47305D3FC5ADD7DF1BFF') {
    throw 'Scaffold guide changed'
}
$lines = Get-Content -Encoding UTF8 -LiteralPath $guide
$body = ($lines[167..198] -join "`n") + "`n"
$utf8 = [Text.UTF8Encoding]::new($false)
$block = Join-Path $run 'scaffold.bash'
[IO.File]::WriteAllText($block, $body, $utf8)
if ((Get-Item $block).Length -ne 1365 -or
    (Get-FileHash $block).Hash -ne '5FD474191215D8DC9AE95E2BF9013E4D3F2392D00487BCC168696D83B7533CBB') {
    throw 'Scaffold Bash payload differs from the approved LF bytes'
}

$driver = Join-Path $run 'select-and-run.bash'
$driverText = @'
set -euo pipefail
export PATH=/usr/bin:$PATH
selected=$(cygpath -u "$M1_NODE_DIR")
export PATH="/usr/bin:$selected:$PATH"
test "$(command -v npm)" = "$selected/npm"
node -e 'const p=require("node:path"); if (process.execPath.toLowerCase() !== p.join(process.env.M1_NODE_DIR,"node.exe").toLowerCase()) process.exit(1)'
node -p 'process.execPath'
command -v npm
node --version
npm --version
test "$(node --version)" = v24.16.0
[[ "$(npm --version)" == 11.* ]]
set -x
source "$1"
'@
[IO.File]::WriteAllText($driver, $driverText.Replace("`r`n","`n") + "`n", $utf8)
& $bash --noprofile --norc ($driver.Replace('\','/')) ($block.Replace('\','/'))
if ($LASTEXITCODE -ne 0) { throw "M1a.1 generator exited $LASTEXITCODE" }
```

Git Bash sources the verified guide block, lines 168–199 inclusive, with LF endings and a terminal LF. The block contains this generator command.

```bash
npm exec --yes --package=@angular/cli@22.1.3 -- ng new web --directory=web \
  --standalone --routing --style=scss --strict --ssr=false --zoneless=false \
  --test-runner=karma --package-manager=npm --skip-install --skip-git \
  --defaults --interactive=false --ai-config=none
```

| Change | Expected paths and effects |
|---|---|
| Add workspace configuration | Under `web/`, generate `angular.json`, `package.json`, `tsconfig.json`, `tsconfig.app.json`, `tsconfig.spec.json`, `README.md`, `.editorconfig` and `.gitignore`. Inventory ignored `.vscode/` editor templates on disk, including expected files such as `extensions.json`, `launch.json` and `tasks.json`. |
| Add generated application | Under `web/`, generate `public/favicon.ico`, `src/{index.html,main.ts,styles.scss}` and `src/app/{app.ts,app.html,app.scss,app.config.ts,app.routes.ts,app.spec.ts}`. The spec is the CLI template. |
| Apply manual setup | Add `web/.nvmrc`, set `engines.node`, the actual `npm@11.x` declaration and the guide's dependency pins in `web/package.json`, and create empty `web/scripts/`, `web/src/environments/` and `web/src/app/core/`. |
| Add lockfile and install | `npm install --package-lock-only` creates `web/package-lock.json`. `npm ci` populates ignored `web/node_modules/`. |
| Edit progress | The coordinator records approval before setup and closes this entry with actual evidence. |

#### Post-generation checks

Reuse the hash-verified body of the original r1 post-generation check. It checks the Angular application and unit-test builders, Karma, zone.js, Jasmine types and spec include, setup directories, Node/npm declarations, package pins, every direct dependency against the lock and installed version, the lock SHA-256, ignore rules and Git state. Compare the physical inventory against the CLI CREATE lines plus `.nvmrc` and `package-lock.json`. Expect one tracked progress edit, scaffold files under `web/`, ignored install/editor outputs and zero staged paths.

```powershell
$record = [IO.File]::ReadAllText((Resolve-Path 'docs/build-progress.md')).Replace("`r`n","`n")
$r1 = $record.Substring($record.IndexOf("`n### Approved M1a.1 r1`n"))
$check = [regex]::Match($r1, '(?ms)^#### Checks after generation\n.*?^```powershell\n(.*?)^```$')
if (!$check.Success) { throw 'Missing r1 check block' }
$checkText = $check.Groups[1].Value
$sha = [Security.Cryptography.SHA256]::Create()
$digest = [BitConverter]::ToString($sha.ComputeHash($utf8.GetBytes($checkText))).Replace('-','')
if ($digest -ne '3CB6D45AE4D1F168451150B1DFE10F3F30CE46522C26816625A4B2244CFBDA8E') {
    throw 'Post-generation check body changed'
}
& ([scriptblock]::Create($checkText))

function ShowWebFiles($dir) {
    foreach ($entry in Get-ChildItem -LiteralPath $dir -Force) {
        if (!$entry.PSIsContainer) { (Resolve-Path -LiteralPath $entry.FullName -Relative) }
        elseif ($entry.FullName -ne (Join-Path $PWD 'web\node_modules')) { ShowWebFiles $entry.FullName }
    }
}
ShowWebFiles 'web'
foreach ($dir in 'web/scripts','web/src/environments','web/src/app/core') {
    if (@(Get-ChildItem -Force -LiteralPath $dir).Count) { throw "Expected empty directory $dir" }
}
RepoGit ls-files --others --ignored --exclude-standard --directory -- web/
```

#### Approved progress hunks and stop conditions

| Progress section | Opening edit | Closing edit |
|---|---|---|
| Current handoff | Replace the retry-proposal and approval lines with the active r2 execution and its result-recording action. | On success, mark M1a.1 r2 as the last pass and name the M1a.2 r1 proposal from restaurant_tests as the next step, subject to separate approval. On a stop keep BOOT.DISCOVER r2 as the last pass and name the blocker. |
| Session attempts | Add the r2 row with the exact approval and start UTC, status `in progress` and result `Pending.` Insert the approved proposal before the r1 proposal. | Update only the r2 row with the observed status, end UTC, actual changed paths and check-result reference. |
| Check results | Preserve earlier evidence. | Append r2 results with UTC, resolved versions and paths, observed hashes, generator/install exit status, warnings, checked targets, direct dependency count, actual Git and physical inventory, and empty directories as available. |
| Open work | Preserve the r1 blocker during execution. | On success replace the M1a.1 row with the M1a.2 spec proposal. On a stop name the observed M1a.1 blocker and the need for a fresh proposal. |

Stop at the first changed input, extra path, failed command, unexpected result or interruption. A baseline change before the opening edit returns to the coordinator. A stop after opening closes r2 as failed or interrupted and records the first affected command, diagnostic, exit code if available, partial inventory and pending checks. After either closing edit, read back this file and run `RepoGit status --porcelain=v1 --branch --untracked-files=all`.


### Approved M1a.1 r1

The developer approved `APPROVE M1a.1 r1`. The coordinator records the approval before generation and closes the attempt with the observed results. The builder executes the first Bash block in section 1 of `docs/build-plan/scaffold.md` from the repository root.

#### Opening baseline and check

Expected clean `main` at `2d0df24af2779911cbdfc58a948cdf745712a4d8`, status `## main...origin/main`, and `False` for `web/`. The builder compared all six SHA-256 values before the opening edit.

| Input | SHA-256 |
|---|---|
| `AGENTS.md` | `20E72C4DC2A60637FDD444002C018767B685B2969F8AC97999DCFCCA99AEDB5C` |
| `.codex/agents/restaurant-builder.toml` | `D494EE75DB04E6BBB36C87B875BFF7B928B4BDD7CD3357BDD018FE01E93F9E37` |
| `.agents/skills/propose-diff/SKILL.md` | `EF2626705F495EE9350671E4BB485E01015B173DA67F9B807D550D3A50A65EE1` |
| `.gitignore` | `9446DC4DF4557B6078C11C742ABD6184999150D84713B8C87881099E00467E62` |
| `docs/build-plan/scaffold.md` | `DC6ACA37AAB429CA027576F984DA1C411F99D725B21E47305D3FC5ADD7DF1BFF` |
| `docs/build-progress.md` | `199FD779E66936E7B77813E67441D0C8D3CCF4899A81D55B73E682C4A1E1162E` |

```powershell
function RepoGit {
    & git -c safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty --no-optional-locks @args
    if ($LASTEXITCODE -ne 0) { throw "Git exited $LASTEXITCODE" }
}
RepoGit rev-parse --verify HEAD
RepoGit status --porcelain=v1 --branch --untracked-files=all
Test-Path -LiteralPath 'web'
Get-FileHash -Algorithm SHA256 -LiteralPath 'AGENTS.md','.codex/agents/restaurant-builder.toml','.agents/skills/propose-diff/SKILL.md','.gitignore','docs/build-plan/scaffold.md','docs/build-progress.md' | Format-List Path,Hash
[DateTime]::UtcNow.ToString('o')
```

#### Generator and setup

Run this PowerShell invocation from `C:\Users\Admin\IdeaProjects\green-and-tasty`. It passes the approved guide block to Git Bash.

```powershell
& 'C:\Program Files\Git\bin\bash.exe' --noprofile --norc -c 'export PATH=/usr/bin:$PATH && set -o pipefail && sed -n 168,199p docs/build-plan/scaffold.md | tr -d \\015 | /usr/bin/bash --noprofile --norc -x -s'
if ($LASTEXITCODE -ne 0) { throw "M1a.1 generator block exited $LASTEXITCODE" }
```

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

| Change | Expected paths and effects |
|---|---|
| Add workspace configuration | Under `web/`, `angular.json`, `package.json`, `tsconfig.json`, `tsconfig.app.json`, `tsconfig.spec.json`, `README.md`, `.editorconfig`, `.gitignore`, and CLI editor files such as `.vscode/extensions.json`, `.vscode/launch.json`, and `.vscode/tasks.json`. |
| Add generated application | `web/src/index.html`, `web/src/main.ts`, `web/src/styles.scss`, `web/public/favicon.ico`, and `web/src/app/{app.ts,app.html,app.scss,app.config.ts,app.routes.ts,app.spec.ts}`. The spec is the CLI template. |
| Apply manual setup | Add `web/.nvmrc`, set the toolchain and dependency pins in the new `web/package.json`, and create the empty directories `web/scripts/`, `web/src/environments/`, and `web/src/app/core/`. |
| Add lockfile and install dependencies | Add `web/package-lock.json`. `npm ci` populates the ignored `web/node_modules/` tree. npm may download the CLI, registry metadata, dependency tarballs, and platform-specific packages, and write its cache and logs. |
| Edit the progress record | The coordinator records the approval, then the observed results in `docs/build-progress.md`. |

#### Checks after generation

Expect the Angular application and Karma unit-test targets, zone.js build polyfill, Jasmine spec configuration, toolchain declarations, dependency pins, installed versions matching the lock, and three setup directories. Compare the CLI's CREATE output with Git's untracked inventory and list every actual deliverable. Expect one tracked edit to this progress file, new deliverables under `web/`, an ignored install tree, and zero staged paths.

```powershell
$ErrorActionPreference = 'Stop'
$targets = (Get-Content -Raw -LiteralPath 'web/angular.json' | ConvertFrom-Json).projects.web.architect
if ($targets.build.builder -cne '@angular/build:application' -or
    $targets.test.builder -cne '@angular/build:unit-test' -or
    $targets.test.options.runner -cne 'karma' -or
    'zone.js' -cnotin @($targets.build.options.polyfills)) { throw 'Unexpected Angular targets or polyfills' }
foreach ($text in '"jasmine"','"src/**/*.spec.ts"') {
    if (!(Select-String -LiteralPath 'web/tsconfig.spec.json' -SimpleMatch -Pattern $text -Quiet)) {
        throw "Expected $text in tsconfig.spec.json"
    }
}
foreach ($dir in 'web/scripts','web/src/environments','web/src/app/core','web/node_modules') {
    if (!(Test-Path -LiteralPath $dir -PathType Container)) { throw "Missing $dir" }
}

@'
import { readFileSync } from 'node:fs';
import assert from 'node:assert/strict';

const read = (path) => readFileSync(`web/${path}`, 'utf8');
const pkg = JSON.parse(read('package.json'));
const lock = JSON.parse(read('package-lock.json'));
const root = lock.packages[''];

assert.equal(read('.nvmrc').trim(), '24.16.0');
assert.equal(pkg.engines.node, '24.16.0');
assert.match(pkg.packageManager, /^npm@11\./);

for (const [name, version] of Object.entries(pkg.dependencies)) {
  if (name.startsWith('@angular/')) assert.equal(version, '22.1.0', name);
}
assert.equal(pkg.dependencies.rxjs, '7.8.2');
assert.equal(pkg.dependencies['zone.js'], '0.15.1');

const devPins = {
  '@angular/cli': '22.1.3', '@angular/build': '22.1.3',
  '@angular/compiler-cli': '22.1.0', typescript: '6.0.3',
  karma: '6.4.4', 'karma-chrome-launcher': '3.2.0', 'karma-coverage': '2.2.1',
  'karma-jasmine': '5.1.0', 'karma-jasmine-html-reporter': '2.1.0',
  'jasmine-core': '5.6.0', '@types/jasmine': '5.1.8',
};
for (const [name, version] of Object.entries(devPins)) {
  assert.equal(pkg.devDependencies[name], version, name);
}

let count = 0;
for (const group of ['dependencies', 'devDependencies']) {
  assert.deepEqual(root[group], pkg[group], `Lock root ${group}`);
  for (const [name, spec] of Object.entries(pkg[group])) {
    const path = `node_modules/${name}`;
    const locked = lock.packages[path].version;
    const installed = JSON.parse(read(`${path}/package.json`)).version;
    assert.equal(installed, locked, `Installed ${name}`);
    if (/^\d+\.\d+\.\d+$/.test(spec)) assert.equal(locked, spec, `Locked ${name}`);
    count++;
  }
}
console.log(`${count} direct dependencies match the lock and installed packages`);
'@ | & 'C:\Program Files\Git\bin\bash.exe' --noprofile --norc -c 'export PATH=/usr/bin:$PATH && exec node --input-type=module -'
if ($LASTEXITCODE -ne 0) { throw "Dependency verification exited $LASTEXITCODE" }

Get-FileHash -LiteralPath 'web/package-lock.json' -Algorithm SHA256 | Format-List Path,Hash
RepoGit check-ignore -- web/node_modules/
RepoGit diff --check
RepoGit diff --name-only
RepoGit diff --cached --exit-code
RepoGit ls-files --others --exclude-standard
RepoGit status --porcelain=v1 --branch --untracked-files=all
[DateTime]::UtcNow.ToString('o')
```

On success, record the end UTC, generator and install results, warnings, configuration, direct dependency check, lock hash, complete changed and untracked paths, empty directories, ignored install tree and staged count. Hand off to the coordinator to request the M1a.2 r1 proposal. A changed input, unexpected path or result, failed command, or interruption stops the attempt. If the attempt stops after opening, record the first affected command, available output and exit status, files present, and pending checks. Keep BOOT.DISCOVER r2 as the last pass and record the blocker under M1a.1.

After the closing edit, read back the record and final inventory.

```powershell
Get-Content -Raw -Encoding UTF8 -LiteralPath 'docs/build-progress.md'
RepoGit status --porcelain=v1 --branch --untracked-files=all
```

### Approved BOOT.DISCOVER r2
Retry the discovery checks recorded under Approved BOOT.DISCOVER r1 using `codex.cmd --version`. Use that command name in the exit-code diagnostic as well.
Use `792D4140D8F5F07CBFB864F287D043A025394FA43E7954D90799BC77A5BFA0F9` for the opening progress-file SHA-256.
Run the baseline, environment, six file checks, live instruction and catalog comparisons, Git inventory, and closing readback in that order.
The only planned edit is docs/build-progress.md. Record the approval before discovery and the observed results afterward. Stop at the first discrepancy.

### Approved BOOT.DISCOVER r1
The coordinator will compare the six BOOT definitions with their approved contents and check the loaded repository instructions, three custom agents and two project skills in this session.
The only planned edit is docs/build-progress.md. The opening edit records approval and scope. The closing edit records observations, actual paths and the handoff.

| Check | Evidence required to pass |
|---|---|
| Client and environment | `codex --version` exits 0. Record its output, the repository root, Windows version, PowerShell executable and version, and UTC time. |
| Installed contents | All six regular files match the SHA-256 values derived from the approved BOOT r1 hunks, including LF endings and the final newline. |
| Loaded repository instructions | The active session identifies `AGENTS.md` for this repository root. Compare its supplied instruction text with the verified file, including the one-agent rule, revision-specific approval, independent review, progress recording, and separate approval for commit, push, or deployment. Record the visible instruction source. |
| Three custom agents | Inspect the active session’s agent-type selector for `restaurant_builder`, `restaurant_tests`, and `restaurant_reviewer`. Verify each exact name and its role description against its BOOT definition. This check requires no dispatch. |
| Two project skills | Inspect the active session’s skill catalog for `propose-diff` and `scaffold-proof`. Verify each name, description, and resolved repository-local `SKILL.md` path. Other catalog entries can coexist with these five project entries. |
| Handoff | Record observed names, counts, discrepancies, and actual changed paths. A pass makes the next action the builder’s M1a.1 r1 proposal. A missing or mismatched entry keeps dispatch pending. |

1. Recheck the proposal baseline, then open the progress entry with `apply_patch`.

```powershell
$ErrorActionPreference = 'Stop'
Set-Location -LiteralPath 'C:\Users\Admin\IdeaProjects\green-and-tasty'

function RepoGit {
    & git -c safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty --no-optional-locks @args
    if ($LASTEXITCODE -ne 0) { throw "Git exited $LASTEXITCODE" }
}

$definitions = [ordered]@{
    'AGENTS.md'                              = '20E72C4DC2A60637FDD444002C018767B685B2969F8AC97999DCFCCA99AEDB5C'
    '.codex/agents/restaurant-builder.toml'  = 'D494EE75DB04E6BBB36C87B875BFF7B928B4BDD7CD3357BDD018FE01E93F9E37'
    '.codex/agents/restaurant-tests.toml'    = 'CB98EF9C79CA90B6AE81DCBA28C8089E2A383B055A15904FDA3937164C601B26'
    '.codex/agents/restaurant-reviewer.toml' = '654ABFA5FB35D83510BAC8325F863DC3BCD5F801296FC2C5A435927D54AAED7D'
    '.agents/skills/propose-diff/SKILL.md'   = 'EF2626705F495EE9350671E4BB485E01015B173DA67F9B807D550D3A50A65EE1'
    '.agents/skills/scaffold-proof/SKILL.md' = 'EBBE9ECB96DCF9724B8B3890B71D6BB1AAAF18BD490FDCAE4055B1E5F5856F8C'
}
$inputs = [ordered]@{
    '.gitignore'                    = '9446DC4DF4557B6078C11C742ABD6184999150D84713B8C87881099E00467E62'
    'docs/build-plan/README.md'      = '5CA66B64DCA590D9E68A446402F91560BD4D83BDA219CD32F0AFAF903850AE43'
    'docs/build-plan/scaffold.md'    = 'DC6ACA37AAB429CA027576F984DA1C411F99D725B21E47305D3FC5ADD7DF1BFF'
    'docs/build-plan/acceptance.md'  = '14490A7EF9F818EC906C5098871CE6170C9EC96F157860D04E3DB9D61ADD05E9'
}
function Assert-Hash($path, $expected) {
    $actual = (Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash
    if ($actual -cne $expected) { throw "$path expected $expected, observed $actual" }
}
function Assert-Inventory {
    $head = RepoGit rev-parse --verify HEAD
    if ($head -cne 'ae043aecd5b57028220636e632ec98183352bb50') { throw "HEAD changed to $head" }
    $expected = @(
        '## main...origin/main'
        ' M .gitignore'
        ' M docs/build-plan/README.md'
        ' M docs/build-plan/scaffold.md'
        '?? docs/build-progress.md'
    ) + @($definitions.Keys | ForEach-Object { "?? $_" })
    $actual = @(RepoGit status --porcelain=v1 --branch --untracked-files=all)
    $difference = Compare-Object $expected $actual -CaseSensitive
    if ($difference) { throw ($difference | Out-String) }
    foreach ($path in $inputs.Keys) { Assert-Hash $path $inputs[$path] }
    $actual
}

Assert-Inventory
Assert-Hash 'docs/build-progress.md' '523F9F3D812F5CB451E65F165451FC71BC8CBBE16159AF995E43AC4D0E7A6CE2'
[DateTime]::UtcNow.ToString('o')
```

2. Capture the environment and verify the installed definitions.

```powershell
RepoGit rev-parse --show-toplevel
[Environment]::OSVersion.VersionString
(Get-Process -Id $PID).Path
"$($PSVersionTable.PSEdition) $($PSVersionTable.PSVersion)"
codex --version
if ($LASTEXITCODE -ne 0) { throw "codex --version exited $LASTEXITCODE" }

foreach ($path in $definitions.Keys) {
    $file = Get-Item -LiteralPath $path -Force
    if ($file.PSIsContainer -or ($file.Attributes -band [IO.FileAttributes]::ReparsePoint)) {
        throw "Expected a regular file at $path"
    }
    Assert-Hash $path $definitions[$path]
    "Verified $path"
}
Get-Content -Raw -Encoding UTF8 -LiteralPath 'AGENTS.md'
```

The coordinator then performs the three live-session comparisons in the table above using the visible repository instruction block, agent-type selector, and skill catalog. The progress entry records the names and sources actually observed.

3. Inspect the final inventory, apply the closing progress hunk, and read it back.

```powershell
RepoGit diff --name-status
RepoGit diff --cached --name-status
RepoGit ls-files --others --exclude-standard
Assert-Inventory
[DateTime]::UtcNow.ToString('o')
```

After the closing `apply_patch`:

```powershell
Get-Content -Raw -Encoding UTF8 -LiteralPath 'docs/build-progress.md'
Assert-Inventory
```

If the baseline has drifted before the opening edit, report the difference in chat and stop. If an execution check fails after opening, retain BOOT r1 as the last pass, record the first failed command or observation and its actual output, mark unreached checks pending, and keep BOOT.DISCOVER in Open work. A retry or fix requires its own proposal.

### Approved BOOT r1
All supplied paths are relative to `docs/build-plan/`.

| Input | Files found |
|---|---|
| Six guides | `README.md`, `scaffold.md`, `api-contract.md`, `experience.md`, `platform.md`, `acceptance.md` |
| Browser artwork | `ui-assets.zip` contains 67 files (1 ICO, 52 SVG, 1 WebP, 9 JPG and 4 PNG). |
| Cover photograph | `main-page-cover.jpg` |
| Cart crops in `design-frames/` | `C1-solo-cart.png`, `C2-group-cart.png` |
| Owner-review crops in `design-frames/` | `M00-on-reservations.png`, `M01-default.png`, `M02-expanded.png`, `M03-seat-removed.png`, `M03b-link-copied.png`, `M04-remove-guest-confirm.png`, `M05-bonus-achieved.png`, `M06-no-guest-preorders.png`, `M07-owner-not-ordered.png`, `M08-large-group-slider.png`, `M09-submit-empty-seats.png`, `M10-sent.png`, `M11-deadline-passed.png` |

The packet contains 23 files including 15 design crops. No repository AI instructions, custom agents or project skills were supplied. The root contains a tracked `.gitignore` and ignored `.idea/` metadata.

| Baseline input | Value |
|---|---|
| Git | `main...origin/main` at `ae043aecd5b57028220636e632ec98183352bb50` |
| Git status | Unstaged edits to `docs/build-plan/README.md` and `docs/build-plan/scaffold.md` |
| All packet paths and hashes (SHA-256) | `A7FEDE831CDDDC8430EFDEDD4E7F9B00DF6BAD707D7BF913B21FC13886AA335D` |
| `.gitignore` (SHA-256) | `A43E7CD69EDC2E376E324E7D02FF6608B4E7772F9741191238790FCFCA99D5A2` |
| `README.md` (SHA-256) | `5CA66B64DCA590D9E68A446402F91560BD4D83BDA219CD32F0AFAF903850AE43` |
| `scaffold.md` (SHA-256) | `DC6ACA37AAB429CA027576F984DA1C411F99D725B21E47305D3FC5ADD7DF1BFF` |

#### Approved file changes

Add the following six regular files in UTF-8 with LF endings and a final newline.

```diff
--- /dev/null
+++ AGENTS.md
@@ -0,0 +1,10 @@
+# Green & Tasty Restaurants
+
+The main session coordinates one custom agent at a time. Read docs/build-plan/scaffold.md for M1.
+Read docs/build-progress.md for the last result and the next proposed step.
+For every step, use the project skill at .agents/skills/propose-diff/SKILL.md.
+Ask the named agent for its own proposal in chat. Wait for the developer's approval of that revision.
+Relay approval to that agent for that step only. Stop on a rejection, changed scope or unexpected result.
+Use a different agent to review the work. Review, fixes, retries and handoffs each need a scoped proposal.
+Record the approved proposal, actual changed paths and results in the progress update. Preserve earlier attempts.
+Ask separately before a commit, push or deployment. Use English for repository content.

--- /dev/null
+++ .codex/agents/restaurant-builder.toml
@@ -0,0 +1,7 @@
+name = "restaurant_builder"
+description = "Generates the workspaces and implements approved browser, Lambda and Terraform changes."
+developer_instructions = """
+Use the propose-diff skill. Begin with a proposal only and wait for the coordinator.
+Generate template files only in the approved scaffold step. Leave authored tests to restaurant_tests.
+After approval, apply the named production changes and checks. Return the actual diff and results.
+"""

--- /dev/null
+++ .codex/agents/restaurant-tests.toml
@@ -0,0 +1,7 @@
+name = "restaurant_tests"
+description = "Writes browser and handler tests from the specified observations."
+developer_instructions = """
+Use the propose-diff skill. Begin with a proposal only and wait for the coordinator.
+Own test files, test fixtures and the removal of template tests. Keep production changes with restaurant_builder.
+Use synthetic inputs and the public entry points. Report the expected failing check before implementation.
+"""

--- /dev/null
+++ .codex/agents/restaurant-reviewer.toml
@@ -0,0 +1,8 @@
+name = "restaurant_reviewer"
+description = "Independently checks the proposed scope, resulting files and verification evidence."
+developer_instructions = """
+Use the propose-diff skill. Propose the review scope, commands, generated outputs and expected empty source diff. Wait for approval.
+Use scaffold-proof for M1. Compare actual files, including new files, with the approved proposal and acceptance cases.
+Run approved checks that write declared caches or build outputs. Check that source and lockfiles retain their content.
+Return findings and evidence in chat. Leave edits and fixes to the author.
+"""

--- /dev/null
+++ .agents/skills/propose-diff/SKILL.md
@@ -0,0 +1,17 @@
+---
+name: propose-diff
+description: Prepare one agent step for developer approval and report its actual diff.
+---
+
+1. In chat, name the step, revision, agent and prerequisite. Proposal mode permits reading the supplied inputs.
+   Read destination state only to prepare that proposal. Do not install, generate, export, test or write yet.
+   Record HEAD or an unborn repository, dirty paths and hashes of relevant input files.
+2. List paths as add, edit or delete. Show the intended change for each, with sample hunks for existing code.
+3. For generators, list output groups, representative files, lockfiles and the exact flags. Show manual edits separately.
+4. List commands, downloads, generated files, expected results and the progress entry. For a review, state the expected source diff is empty.
+5. Return the proposal to the coordinator and stop. Only the developer can approve. Accept an explicit response naming the step and revision.
+6. After approval, execute only that proposal. Stop on a changed input, extra path, unexpected result or interrupted run.
+7. Report actual paths, results and discrepancies. A fix, retry, new role or revised plan requires a fresh proposal and approval.
+8. Accept only the developer's exact approval relayed by the coordinator for this step and revision.
+   A tool permission grant, an agent's own decision, silence or milestone approval cannot authorize execution.
+   Do not delegate execution to another agent. Return the proposal to the main coordinator.

--- /dev/null
+++ .agents/skills/scaffold-proof/SKILL.md
@@ -0,0 +1,10 @@
+---
+name: scaffold-proof
+description: Verify an M1 slice against the local browser, Lambda or Terraform acceptance cases.
+---
+
+1. Read the slice and its checks in docs/build-plan/scaffold.md. Propose the exact commands and their expected effects.
+2. After approval, inspect tracked changes, staged changes and untracked files. Compare generator output and authored files with the proposal.
+3. Check the relevant rows in section 5. Record command exit codes, actual counts, warnings and generated artifacts.
+4. Distinguish an expected failing test from an environment failure. Mark an unavailable check pending with the missing input.
+5. Report the result to the coordinator in chat. Name the first remaining action.
```

Edit `.gitignore` by appending 21 missing rules with CRLF endings. The existing six matching rules are `.env`, `**/.terraform/`, `*.tfstate`, `*.tfstate.*`, `*.tfvars`, and `*.tfvars.json`.

```diff
@@ end of .gitignore @@
 crash.log
 crash.*.log
+
+/web/node_modules/
+/web/.angular/
+/web/dist/
+/web/out-tsc/
+/web/coverage/
+/web/src/environments/environment.production.ts
+**/bin/
+**/obj/
+**/TestResults/
+**/.venv/
+**/syndicate_venv/
+**/.syndicate
+**/.syndicate-config*/
+/service/bundles/
+/service/logs/
+/service/restaurant_oas_v3.json
+*.tfbackend
+*.tfplan
+.terraform.tfstate.lock.info
+.env.*
+.aws/
```

Add `docs/build-progress.md` using `apply_patch` after checking the baseline. Record the inventory, approval, scope, commands and evidence. Close the same attempt with a second `apply_patch` after setup or at the first failure. Record actual changed paths, UTC times, command outcomes, Bash version, file counts and verification results. On failure, identify the first failed command, its output, paths present and outstanding work. Unrun checks stay pending.

#### Approved commands and expected effects

Run from `C:\Users\Admin\IdeaProjects\green-and-tasty` in PowerShell. Shared definitions are loaded into each invocation that uses them.

1. Check HEAD, the two unstaged guide edits, the packet digest, the three input hashes above and absent targets. Compare with the recorded baseline before opening the progress entry.

```powershell
$ErrorActionPreference = 'Stop'
function RepoGit {
    & git -c safe.directory=C:/Users/Admin/IdeaProjects/green-and-tasty --no-optional-locks @args
    if ($LASTEXITCODE -ne 0) { throw "Git exited $LASTEXITCODE" }
}
function PacketHash {
    $rows = @(Get-ChildItem -LiteralPath docs/build-plan -Force -File -Recurse | ForEach-Object {
        $path = (Resolve-Path -LiteralPath $_.FullName -Relative).Substring(2).Replace('\','/')
        $path + ' ' + (Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash
    })
    [Array]::Sort($rows, [StringComparer]::Ordinal)
    $bytes = [Text.Encoding]::UTF8.GetBytes(($rows -join "`n"))
    [BitConverter]::ToString([Security.Cryptography.SHA256]::Create().ComputeHash($bytes)).Replace('-','')
}

RepoGit rev-parse --verify HEAD
RepoGit status --porcelain=v1 --branch --untracked-files=all
PacketHash
Get-FileHash -Algorithm SHA256 -LiteralPath '.gitignore','docs/build-plan/README.md','docs/build-plan/scaffold.md'
foreach ($path in 'AGENTS.md','.codex','.agents','docs/build-progress.md','web','service','foundation') {
    if (Test-Path -LiteralPath $path) { throw "Baseline changed: $path exists" }
}
[DateTime]::UtcNow.ToString('o')
```

2. Open the approved progress entry, then check Git Bash. Expect exit 0 and a printed major version of at least 4. A missing executable or failed check stops installation.

```powershell
& 'C:\Program Files\Git\bin\bash.exe' --noprofile --norc -c 'export PATH=/usr/bin:$PATH && (( BASH_VERSINFO[0] >= 4 )) && echo $BASH_VERSION'
if ($LASTEXITCODE -ne 0) { throw "Git Bash prerequisite failed: $LASTEXITCODE" }
```

3. Install the six definitions from the approved working copy. These shared definitions use one-based inclusive source line numbers and omit the fences.

```powershell
$ErrorActionPreference = 'Stop'
$root = (Get-Location).Path
$source = Join-Path $root 'docs/build-plan/scaffold.md'
if ((Get-FileHash -LiteralPath $source).Hash -ne 'DC6ACA37AAB429CA027576F984DA1C411F99D725B21E47305D3FC5ADD7DF1BFF') {
    throw 'Scaffold baseline changed'
}
$lines = Get-Content -LiteralPath $source -Encoding UTF8
$utf8 = [Text.UTF8Encoding]::new($false)
$files = [ordered]@{
    'AGENTS.md'                              = @(44,53)
    '.codex/agents/restaurant-builder.toml'  = @(59,65)
    '.codex/agents/restaurant-tests.toml'    = @(71,77)
    '.codex/agents/restaurant-reviewer.toml' = @(83,90)
    '.agents/skills/propose-diff/SKILL.md'   = @(96,112)
    '.agents/skills/scaffold-proof/SKILL.md' = @(118,127)
}
function DefinitionBytes($path) {
    $first,$last = $files[$path]
    $body = ($lines[($first-1)..($last-1)] -join "`n") + "`n"
    return ,($utf8.GetBytes($body))
}
function InstallDefinition($path) {
    $dest = Join-Path $root $path
    $bytes = DefinitionBytes $path
    [void][IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($dest))
    $stream = [IO.File]::Open($dest, [IO.FileMode]::CreateNew, [IO.FileAccess]::Write)
    try { $stream.Write($bytes, 0, $bytes.Length) } finally { $stream.Dispose() }
}
```

Ordinary workspace write. Expect one new repository instruction file.

```powershell
InstallDefinition 'AGENTS.md'
```

Protected-path write. Request tool permission for the five paths and their parent directories. Expect three new agent TOMLs and two new project skill files. A blocked installation requires a progress entry and a separate handoff or retry proposal.

```powershell
InstallDefinition '.codex/agents/restaurant-builder.toml'
InstallDefinition '.codex/agents/restaurant-tests.toml'
InstallDefinition '.codex/agents/restaurant-reviewer.toml'
InstallDefinition '.agents/skills/propose-diff/SKILL.md'
InstallDefinition '.agents/skills/scaffold-proof/SKILL.md'
```

4. Append the approved `.gitignore` hunk. Expect 21 added rules and SHA-256 `9446DC4DF4557B6078C11C742ABD6184999150D84713B8C87881099E00467E62`.

```powershell
$ignore = (Resolve-Path -LiteralPath '.gitignore').Path
if ((Get-FileHash -LiteralPath $ignore).Hash -ne 'A43E7CD69EDC2E376E324E7D02FF6608B4E7772F9741191238790FCFCA99D5A2') {
    throw '.gitignore baseline changed'
}
$existing = Get-Content -LiteralPath $ignore -Encoding UTF8
$missing = @($lines[370..396] | Where-Object { $_ -cnotin $existing })
if ($missing.Count -ne 21) { throw 'Unexpected ignore rule count' }
[IO.File]::AppendAllText($ignore, "`r`n`r`n" + ($missing -join "`r`n") + "`r`n", $utf8)
```

5. Verify the six installed files against the approved bytes, check all six guides’ local links, and compare the packet hash, staged diff, unstaged diff and untracked files. Expect seven new files, the approved ignore hunk, the two pre-existing guide edits, and an empty index diff.

```powershell
foreach ($path in $files.Keys) {
    $actual = [IO.File]::ReadAllBytes((Join-Path $root $path))
    if ([Convert]::ToBase64String($actual) -cne [Convert]::ToBase64String((DefinitionBytes $path))) {
        throw "Content mismatch: $path"
    }
    "Verified $path"
}
if ((Get-FileHash -LiteralPath '.gitignore').Hash -ne '9446DC4DF4557B6078C11C742ABD6184999150D84713B8C87881099E00467E62') {
    throw '.gitignore content mismatch'
}
foreach ($guide in Get-ChildItem -LiteralPath docs/build-plan -Filter '*.md' -File) {
    $body = [IO.File]::ReadAllText($guide.FullName)
    foreach ($link in [regex]::Matches($body, '\]\(([^)\s]+)\)')) {
        $ref = $link.Groups[1].Value
        if ($ref -match '^[a-z]+:') { continue }
        $file,$anchor = $ref -split '#',2
        $target = if ($file) { Join-Path $guide.DirectoryName $file } else { $guide.FullName }
        if (-not (Test-Path -LiteralPath $target -PathType Leaf)) { throw "$($guide.Name) -> $ref" }
        if ($anchor) {
            $headings = Get-Content -LiteralPath $target -Encoding UTF8 |
                Where-Object { $_ -match '^#{1,6} ' } |
                ForEach-Object {
                    (($_ -replace '^#{1,6} ', '').Trim().ToLowerInvariant() -replace '[^\p{L}\p{N}_ -]', '') -replace ' +','-'
                }
            if ($anchor -cnotin $headings) { throw "$($guide.Name) -> $ref" }
        }
    }
    "Verified local links in $($guide.Name)"
}
PacketHash
RepoGit diff --check -- .gitignore
RepoGit diff -- .gitignore
RepoGit diff --cached --name-only
RepoGit ls-files --others --exclude-standard
RepoGit status --porcelain=v1 --branch --untracked-files=all
[DateTime]::UtcNow.ToString('o')
```

After the closing progress edit, read the record and confirm the final path inventory.

```powershell
Get-Content -LiteralPath 'docs/build-progress.md' -Raw -Encoding UTF8
RepoGit status --porcelain=v1 --branch --untracked-files=all
```

The next step belongs to the fresh trusted session’s coordinator. BOOT.DISCOVER checks the client version, OS, shell, loaded instruction sources, three custom agent names and two project skills under its own approval. Each subsequent named agent prepares its own proposal. A change to baseline, scope or commands, and each retry, requires a new proposal and matching developer approval.

## Check results
| Attempt | Local or deployed / environment label | Command or actor action | Fixture aliases and UTC times | Expected | Observed / counts / evidence reference | Result |
|---|---|---|---|---|---|---|
| BOOT r1 | Local Windows workspace | Baseline check | Repository / 2026-12-04T14:24:19.0877300Z | Approved HEAD, status, input hashes and absent targets | Exit 0. HEAD, two unstaged paths, packet hash and all three file hashes matched the baseline above. All seven target paths checked for absence were absent. | passed |
| BOOT r1 | Local Windows workspace | Git Bash prerequisite | BOOT / by 2026-12-04T14:26:34.6451946Z | Bash 4 or later | Exit 0. Git Bash printed `5.2.26(1)-release`. | passed |
| BOOT r1 | Local Windows workspace | Install repository instructions and protected definitions | BOOT / by 2026-12-04T14:26:34.6451946Z | One instruction file, three agent TOMLs and two skill files | Both install commands exited 0. The scoped protected write succeeded. Byte comparison passed for all six paths named in the file diff. | passed |
| BOOT r1 | Local Windows workspace | Append and verify root ignore rules | BOOT / by 2026-12-04T14:26:34.6451946Z | 21 missing rules, approved final bytes | Append exited 0. The SHA-256 comparison matched `9446DC4DF4557B6078C11C742ABD6184999150D84713B8C87881099E00467E62`. Git diff showed the added rules and the line ending at the former end of file. | passed |
| BOOT r1 | Local Windows workspace | Verify guide links and packet identity | BOOT / by 2026-12-04T14:26:34.6451946Z | All six guides resolve local links and the packet hash matches | Six guides passed. Digest of the 23 paths and hashes matched `A7FEDE831CDDDC8430EFDEDD4E7F9B00DF6BAD707D7BF913B21FC13886AA335D`. | passed |
| BOOT r1 | Local Windows workspace | Check Git diff, staged paths, untracked paths and status | BOOT / by 2026-12-04T14:26:34.6451946Z | One approved tracked edit, the two pre-existing guide edits, seven new files, empty staged diff | Exit 0 for each Git command. `diff --check` was clean. The only modified tracked paths were `.gitignore` and the two supplied guides. The seven untracked paths were `AGENTS.md`, `.codex/agents/restaurant-builder.toml`, `.codex/agents/restaurant-tests.toml`, `.codex/agents/restaurant-reviewer.toml`, `.agents/skills/propose-diff/SKILL.md`, `.agents/skills/scaffold-proof/SKILL.md`, and `docs/build-progress.md`. Zero staged paths. | passed |

| BOOT.DISCOVER r1 | Local Windows workspace | Proposal baseline | 2026-12-04T14:41:49.4591404Z | Approved HEAD, status and hashes | Exit 0. HEAD and all five input hashes matched. Three unstaged tracked edits, seven untracked paths, zero staged paths. | passed |
| BOOT.DISCOVER r1 | Local Windows workspace | Client, shell and repository root | By 2026-12-04T14:42:38.5967581Z | Client version and environment identified | Root `C:/Users/Admin/IdeaProjects/green-and-tasty`. OS `Microsoft Windows NT 10.0.26200.0`. Shell `C:\WINDOWS\System32\WindowsPowerShell\v1.0\powershell.exe`, Desktop 5.1.26100.9818. The PowerShell command block exited 1 at `codex --version`; the launcher returned no client version. See the diagnostic below. | failed |
| BOOT.DISCOVER r1 | Local Windows workspace | Installed BOOT contents | By 2026-12-04T14:42:38.5967581Z | Six approved files | The version command stopped execution before the file loop. 0 of 6 checked in this attempt. | pending |
| BOOT.DISCOVER r1 | Active session | Loaded instructions and project inventory | By 2026-12-04T14:42:38.5967581Z | Root instructions, three agents, two skills | Comparison was not reached. 0 of 1 instruction sources, 0 of 3 agents, and 0 of 2 skills checked. | pending |
| BOOT.DISCOVER r1 | Local Windows workspace | End-of-discovery Git diff and inventory block | By 2026-12-04T14:42:38.5967581Z | Approved baseline plus progress edits | This discovery block was not reached. The approved failure write and its readback close this attempt. | pending |

PowerShell blocked the `.ps1` launcher under its script execution policy. The host emitted this diagnostic in Russian.

```text
codex : Невозможно загрузить файл C:\Users\Admin\AppData\Local\JetBrains\IntelliJIdea2026.3\acp-agents\codex-acp\2.13.0
\node_modules\.bin\codex.ps1, так как выполнение сценариев отключено в этой системе. Для получения дополнительных сведе
ний см. about_Execution_Policies по адресу https:/go.microsoft.com/fwlink/?LinkID=135170.
строка:49 знак:1
+ codex --version
+ ~~~~~
    + CategoryInfo          : Ошибка безопасности: (:) [], ParentContainsErrorRecordException
    + FullyQualifiedErrorId : UnauthorizedAccess
```

| Attempt | Local or deployed / environment label | Command or actor action | Fixture aliases and UTC times | Expected | Observed / counts / evidence reference | Result |
|---|---|---|---|---|---|---|
| BOOT.DISCOVER r2 | Local Windows workspace | Baseline and client | 2026-12-04T14:48:46.2743292Z to 2026-12-04T14:49:16.2000072Z | Approved baseline and a client version | HEAD, status and all five input hashes matched. `codex.cmd --version` exited 0 and printed `codex-cli 0.172.0` with `WARNING: proceeding, even though we could not create PATH aliases: Could not find home directory`. Root `C:/Users/Admin/IdeaProjects/green-and-tasty`. OS `Microsoft Windows NT 10.0.26200.0`. Shell `C:\WINDOWS\System32\WindowsPowerShell\v1.0\powershell.exe`, Desktop 5.1.26100.9818. | passed |
| BOOT.DISCOVER r2 | Local Windows workspace | Installed definitions | By 2026-12-04T14:49:16.2000072Z | Six approved regular files | 6/6 regular files matched the approved SHA-256 values. Verified `AGENTS.md`, `.codex/agents/restaurant-builder.toml`, `.codex/agents/restaurant-tests.toml`, `.codex/agents/restaurant-reviewer.toml`, `.agents/skills/propose-diff/SKILL.md`, and `.agents/skills/scaffold-proof/SKILL.md`. | passed |
| BOOT.DISCOVER r2 | Active session | Instructions, agents and skills | By 2026-12-04T14:49:16.2000072Z | One root instruction source, three agents, two skills | 1/1 instruction source. The session's AGENTS.md instruction block for `C:\Users\Admin\IdeaProjects\green-and-tasty` matched the verified root file. 3/3 names and descriptions in the agent-type selector matched the definitions for `restaurant_builder`, `restaurant_tests`, and `restaurant_reviewer`. 2/2 skill names, descriptions and resolved project paths matched. The catalog mapped `propose-diff` to `.agents/skills/propose-diff/SKILL.md` and `scaffold-proof` to `.agents/skills/scaffold-proof/SKILL.md` under that root. | passed |
| BOOT.DISCOVER r2 | Local Windows workspace | Final Git inventory | 2026-12-04T14:49:16.2000072Z | Approved path inventory | All Git commands exited 0. Three unstaged tracked edits, zero staged paths and seven untracked files matched the baseline. This step edited only `docs/build-progress.md`. | passed |

### M1a.1 r1

- The opening baseline check exited 0 at `2026-12-04T15:07:49.1119257Z`. HEAD, clean Git status, all six input hashes, and the absence of `web/` matched the proposal.
- The generator block exited 1 at the Node prerequisite. Git Bash resolved `node --version` to `v24.22.1`. The guide requires `v24.16.0`. The approved pipeline containing `tr -d \\015` altered the comparison literal to `v24.6.` before Bash evaluated it. The recorded trace and PowerShell diagnostic follow.

```text
+ set -euo pipefail
+ test '!' -e web
++ node --version
+ test v24.22.1 = v24.6.
M1a.1 generator block exited 1
```

- Stop inventory at `2026-12-04T15:09:56.8244550Z`: `web/` was absent. Git showed one unstaged edit to `docs/build-progress.md`, zero staged paths, and zero untracked paths. Zero files or directories were generated under `web/`.
- The npm version check, Angular CLI, package setup, lockfile creation, install, and directory creation were not reached. All post-generation checks remain pending.

### M1a.1 r2

- The opening baseline exited 0 at `2026-12-04T15:30:02.5019427Z`. HEAD, branch, all six hashes and the absence of `web/` matched the proposal. Git reported one existing unstaged edit to `docs/build-progress.md`, zero staged paths and zero untracked paths.
- The portable Node ZIP matched the published SHA-256, `EDACA9BD58EC8E92037DAC4E877D52F6B8F430B81C18B57E264B4E2FB111CD56`. Git Bash selected Node `v24.16.0` at `C:\Users\Admin\AppData\Local\Temp\m1a1-r2-b35b7618703a4cf59180eadf86551826\node-v24.16.0-win-x64\node.exe` and npm `11.19.1` at `/tmp/m1a1-r2-b35b7618703a4cf59180eadf86551826/node-v24.16.0-win-x64/npm`.
- The 1,365-byte guide block matched SHA-256 `5FD474191215D8DC9AE95E2BF9013E4D3F2392D00487BCC168696D83B7533CBB`. Bash traced `test v24.16.0 = v24.16.0`. Angular CLI 22.1.3 reported 22 template files. The CREATE lines plus `.nvmrc` and `package-lock.json` matched the 24 files on disk outside `node_modules/`. The template's workspace configuration included `web/.prettierrc` (173 bytes).
- The approved generator, `npm install --package-lock-only`, `npm ci` and verification exited 0. The clean install added 497 packages and audited 498. Checks passed for the Angular application and unit-test builders, Karma, zone.js, Jasmine spec configuration, toolchain declarations and dependency pins. All 22 direct dependencies matched the lock and installed versions. The SHA-256 of `web/package-lock.json` was `95E41D104FAF0DCD5986062EF3DE3E98593CF8CB5F2732B5A361804B4737CE6D`.
- Both npm commands reported 11 vulnerabilities (4 moderate, 5 high and 2 critical). npm flagged install scripts outside `allowScripts` for `esbuild@0.28.1`, `lmdb@3.5.6`, `msgpackr-extract@3.0.7` and `@parcel/watcher@2.6.0`. The install printed deprecation warnings for `rimraf@3.0.2`, `inflight@1.0.6` and `glob@7.2.3`. npm advertised an update from 11.19.1 to 12.2.3.
- The builder's Git inventory at `2026-12-04T15:35:17.4474218Z` showed one unstaged tracked edit to `docs/build-progress.md`, 21 untracked scaffold files and zero staged paths. `git diff --check` exited 0 and printed the LF-to-CRLF notice for the progress file. The physical and empty-directory checks passed.

| Inventory | Actual paths |
|---|---|
| Untracked workspace configuration and metadata | `web/.editorconfig`, `web/.gitignore`, `web/.nvmrc`, `web/.prettierrc`, `web/README.md`, `web/angular.json`, `web/package-lock.json`, `web/package.json`, `web/tsconfig.app.json`, `web/tsconfig.json`, `web/tsconfig.spec.json` |
| Untracked application and template spec | `web/public/favicon.ico`, `web/src/app/app.config.ts`, `web/src/app/app.html`, `web/src/app/app.routes.ts`, `web/src/app/app.scss`, `web/src/app/app.spec.ts`, `web/src/app/app.ts`, `web/src/index.html`, `web/src/main.ts`, `web/src/styles.scss` |
| Ignored outputs | `web/.vscode/extensions.json`, `web/.vscode/launch.json`, `web/.vscode/tasks.json` and the installed `web/node_modules/` tree |
| Empty directories | `web/scripts/`, `web/src/environments/`, `web/src/app/core/` |

## Open work
| Slice | Failed check or exact missing input | Effect | Concrete next action and owner |
|---|---|---|---|
| M1a.2 | Browser specs await an approved proposal. | Browser test step pending | restaurant_tests proposes M1a.2 r1 in chat. |
