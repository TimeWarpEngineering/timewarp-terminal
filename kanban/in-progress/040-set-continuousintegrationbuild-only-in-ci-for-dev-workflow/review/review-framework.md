# Review framework

## Budget (by-diff)

- Lines changed: 250
- Effort: 2
- TCB hits: none
- Roster axes: general
- Turn cap: 120 (--max-turns; cursor uncapped)

## Scope (review oracle, round 1)

**Date:** 2026-12-03
**Host task:** kanban/in-progress/040-set-continuousintegrationbuild-only-in-ci-for-dev-workflow/
**Diff scope:** branch `task/040-set-continuousintegrationbuild-only-in-ci-for-dev` vs `master` (commits d6ea9cf..0e128d2)
**Plan / brief:** task.md `## Goal (implementer restatement)`: drop the unconditional `ContinuousIntegrationBuild=true` from `dev workflow`; gate it in MSBuild props on Release + `GITHUB_ACTIONS`/`CI`.
**Effort:** 2 (by-diff budget), roster: general
**Session IDs:** review oracle (claude-opus-5-5), session id not exposed in print mode

## Ground rules

- Reviewers are read-only on product code; they write only under `review/round-N/`
- Severity: bug | suggestion | nit — Status starts as open
- Do not invent issues to fill space; zero issues is a valid outcome
- Re-verify claims by reading the diff and the kitchen `## Results` / `### How to validate` record
- No full build, full test run, audit, or hooks; one targeted command may check one suspected bug
- Prior rounds are immutable; new work goes in `round-(N+1)/`
