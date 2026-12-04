# Build progress

## Current handoff
- Last passing slice and evidence: BOOT.DISCOVER r2. See the client, file and live-session observations under Check results.
- Next slice and first executable action: The coordinator asks restaurant_builder to propose M1a.1 r1.
- Required input or event, its owner and when to retry: The developer reviews the builder's proposal before generator execution.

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

## Open work
| Slice | Failed check or exact missing input | Effect | Concrete next action and owner |
|---|---|---|---|
| M1a.1 | Builder proposal and separate approval | Browser generation pending | Coordinator requests M1a.1 r1 from restaurant_builder. |
