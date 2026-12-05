# Review framework — task 053

## Budget (by-diff)

- Lines changed: 116
- Effort: 1
- TCB hits: none
- Roster axes: general
- Turn cap: 80 (--max-turns; cursor uncapped)

## Scope (review oracle)

**Date:** 2026-12-05
**Host task:** kanban/in-progress/053-bump-version-to-2-0-0-beta-6-for-release/
**Diff scope:** branch `task/053-bump-version-to-2-0-0-beta-6-for-release` vs `master` (product: `source/Directory.Build.props`; kitchen: `task.md`)
**Plan / brief:** bump `<Version>` 2.0.0-beta.5 → 2.0.0-beta.6; no tag or publish
**Effort:** 1 (general only)
**Reviewer roster:** general
**Session IDs:** review oracle Grok 4.7 (session id not exposed)

## Ground rules

- Reviewers are read-only on product code; they write only under `review/round-N/`
- Severity: bug | suggestion | nit — Status starts as open
- Do not invent issues to fill space; zero issues is a valid outcome
- Address the diff and surrounding call sites; re-verify falsifiable claims by reading the diff and the kitchen `## Results` and `### How to validate` record
- Do not re-run a full build, a full test run, an audit, or the hooks; those belong to the implementer's recorded results, the host audit node, and CI
- Exception: one targeted command may check one suspected bug; the finding names the command and the reason. A full build, full test run, or audit is never that command
- A missing or thin recorded result is a finding, not a reason to run the gates
- Prior rounds are immutable; new work goes in `round-(N+1)/`
