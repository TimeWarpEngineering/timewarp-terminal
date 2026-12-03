# Review framework

## Budget (by-diff)

- Lines changed: 385
- Effort: 2
- TCB hits: none
- Roster axes: general
- Turn cap: 120 (--max-turns; cursor uncapped)

# Review framework — task 047

**Date:** 2026-12-03
**Host task:** kanban/in-progress/047-truncate-table-cells-with-a-single-ellipsis-character/
**Diff scope:** branch `task/047-truncate-table-cells-with-a-single-ellipsis` vs `master` (commit 5051388 plus kanban commits)
**Plan / brief:** replace the `...` truncation marker with `…` (U+2026) in one named constant, width arithmetic from the marker's measured width, default column floor 4 → 2
**Effort:** 2 (by-diff budget)
**Reviewer roster:** general
**Session IDs:** review oracle claude-opus-5-5 (Claude Code, headless), session id not exposed

## Ground rules

- Reviewers are read-only on product code; they write only under `review/round-N/`
- Severity: bug | suggestion | nit — Status starts as open
- Do not invent issues to fill space; zero issues is a valid outcome
- Address the diff and surrounding call sites; re-verify falsifiable claims by reading
  the diff and the kitchen `## Results` and `### How to validate` record
- Do not re-run a full build, a full test run, an audit, or the hooks; those belong to
  the implementer's recorded results, the host audit node, and CI
- Exception: one targeted command may check one suspected bug; the finding names the
  command and the reason. A full build, full test run, or audit is never that command
- A missing or thin recorded result is a finding, not a reason to run the gates
- Prior rounds are immutable; new work goes in `round-(N+1)/`
