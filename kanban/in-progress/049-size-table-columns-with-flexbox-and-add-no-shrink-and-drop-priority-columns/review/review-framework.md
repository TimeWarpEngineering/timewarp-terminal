# Review framework

## Budget (by-diff)

- Lines changed: 1085
- Effort: 3
- TCB hits: none
- Roster axes: general
- Turn cap: 200 (--max-turns; cursor uncapped)

# Review framework — task 049

**Date:** 2026-12-03
**Host task:** kanban/in-progress/049-size-table-columns-with-flexbox-and-add-no-shrink-and-drop-priority-columns/
**Diff scope:** branch `task/049-size-table-columns-with-flexbox-and-add-no-shrink` vs `master` (commits 24e9a2b..e4041b3)
**Plan / brief:** task.md `## Goal (implementer restatement)` and `## Requirements`: Flexbox row for column widths, `TableColumn.Shrink`, `TableColumn.DropPriority`
**Effort:** 3 (by-diff budget), roster axes: general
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
