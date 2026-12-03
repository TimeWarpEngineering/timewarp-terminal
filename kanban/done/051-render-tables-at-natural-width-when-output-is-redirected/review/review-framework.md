# Review framework

## Budget (by-diff)

- Lines changed: 601
- Effort: 2
- TCB hits: none
- Roster axes: general
- Turn cap: 120 (--max-turns; cursor uncapped)

# Review framework — task 051

**Date:** 2026-12-03
**Host task:** kanban/in-progress/051-render-tables-at-natural-width-when-output-is-redirected/
**Diff scope:** branch `task/051-render-tables-at-natural-width-when-output-is` vs `master` (commits f0d07f0, 0e90288; kanban commits excluded from product review)
**Plan / brief:** task.md Requirements + `## Goal (implementer restatement)`: `WriteTable` picks `Table.RenderNatural()` when `IsOutputRedirected`, else `Render(WindowWidth)`; new public `Table.RenderNatural()`.
**Effort:** 2 (by-diff budget), roster axis general only
**Reviewer roster:** general (review oracle, claude-opus-5-5)
**Session IDs:** review oracle session not exposed to the oracle

## Ground rules

- Reviewers are read-only on product code; they write only under `review/round-N/`
- Severity: bug | suggestion | nit — Status starts as open
- Do not invent issues to fill space; zero issues is a valid outcome
- Address the diff and surrounding call sites; re-verify falsifiable claims by reading
  the diff and the kitchen `## Results` and `### How to validate` record
- Do not re-run a full build, a full test run, an audit, or the hooks
- Exception: one targeted command may check one suspected bug; the finding names it
- A missing or thin recorded result is a finding, not a reason to run the gates
- Prior rounds are immutable; new work goes in `round-(N+1)/`
