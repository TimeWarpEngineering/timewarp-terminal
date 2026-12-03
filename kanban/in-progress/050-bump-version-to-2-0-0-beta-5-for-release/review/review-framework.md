# Review framework

## Budget (by-diff)

- Lines changed: 51
- Effort: 1
- TCB hits: none
- Roster axes: general
- Turn cap: 80 (--max-turns; cursor uncapped)

## Scope (review oracle)

**Date:** 2026-12-03
**Host task:** kanban/in-progress/050-bump-version-to-2-0-0-beta-5-for-release/
**Diff scope:** branch `task/050-bump-version-to-2-0-0-beta-5-for-release` vs `master` (product: `source/Directory.Build.props`; kitchen: `task.md`)
**Plan / brief:** bump `<Version>` 2.0.0-beta.4 → 2.0.0-beta.5; no tag/publish
**Effort:** 1 (general only)
**Reviewer roster:** general
**Session IDs:** review oracle Claude Opus 5.5 (session id not exposed)

## Ground rules

- Reviewers are read-only on product code; they write only under `review/round-N/`
- Severity: bug | suggestion | nit — Status starts as open
- Do not invent issues to fill space; zero issues is a valid outcome
- Re-verify falsifiable claims by reading the diff and the kitchen `## Results` / `### How to validate` record
- No full build, test run, audit, or hooks; one targeted command may check one suspected bug
- Prior rounds are immutable; new work goes in `round-(N+1)/`
