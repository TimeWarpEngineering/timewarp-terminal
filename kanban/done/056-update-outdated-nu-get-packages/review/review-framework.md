# Review framework — task 056

**Date:** 2026-12-09
**Host task:** kanban/in-progress/056-update-outdated-nu-get-packages/
**Diff scope:** branch `task/056-update-outdated-nu-get-packages` vs merge-base `ec36d4759c999f3169681b7f202d078136d0e9e1` (`master`). Product change is `Directory.Packages.props` only (five `PackageVersion` pins). Kitchen change is `task.md`. The branch is one commit behind `master`; that commit renames the task folder from `to-do` to `in-progress` and does not change file content.
**Plan / brief:** Bump the five outdated pins named in the task (NetAnalyzers 11.0.101, Build.Tasks 2.0.1-beta.3, SourceGenerators 1.0.0-beta.22, Builder 2.1.0-beta.2, Flexbox 2.0.0-beta.4). Fix new analyzer or generator diagnostics in code. Do not suppress them. `./bin/dev build` and `./bin/dev test` pass, and `ganda nuget outdated` reports nothing outdated.
**Effort:** 1 (general only)
**Reviewer roster:** general
**Session IDs:** review grok `01a25a87-df66-7462-b415-f50af02a0d53` (2026-12-09); implementer claude `b6dff37b-c2e0-4460-a3fb-9a2b9f533ac4`

## Budget (by-diff)

- Lines changed: 133
- Effort: 1
- TCB hits: none
- Roster axes: general
- Turn cap: 80 (--max-turns; cursor uncapped)

## Ground rules

- Reviewers are read-only on product code; they write only under `review/round-N/`
- Severity: bug | suggestion | nit — Status starts as open
- Do not invent issues to fill space; zero issues is a valid outcome
- Address the diff and surrounding call sites; re-verify falsifiable claims by reading the diff and the kitchen `## Results` and `### How to validate` record
- Do not re-run a full build, a full test run, an audit, or the hooks; those belong to the implementer's recorded results, the host audit node, and CI
- Exception: one targeted command may check one suspected bug; the finding names the command and the reason. A full build, full test run, or audit is never that command
- A missing or thin recorded result is a finding, not a reason to run the gates
- Prior rounds are immutable; new work goes in `round-(N+1)/`

## Round 2

**Date:** 2026-12-09
**Diff scope:** Delta since round 1. Commit `2003974` updates the kitchen only. Product diff versus merge-base `ec36d4759c999f3169681b7f202d078136d0e9e1` remains the five `PackageVersion` pins in `Directory.Packages.props`.
**Session IDs:** review grok `01a25a90-f4fa-7d30-8356-c6dfa52adb14` (2026-12-09), effort 1, roster general, max-turns 80
