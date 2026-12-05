# Review framework — task 052

**Date:** 2026-12-05
**Host task:** kanban/in-progress/052-add-table-builder-column-role-presets-and-guard-zero-window-width-in-write-table/
**Diff scope:** branch `task/052-add-table-builder-column-role-presets-and-guard` vs `master` (`86e1fb2` plus kitchen commits). Product files: `source/timewarp-terminal/widgets/column-drop.cs`, `table-builder.cs`, `terminal-table-extensions.cs`, `tests/table-widget-10-column-roles.cs`, `readme.md`.
**Plan / brief:** Move column-role helpers onto `TableBuilder` (`ColumnDrop`, `AddKeyColumn`, `AddTextColumn`, `AddContentColumn`, `AddOptionalColumn`) and make `WriteTable` fall back to `Table.Render()` when a non-redirected terminal reports `WindowWidth` below 1.
**Effort:** 2 (general only)
**Reviewer roster:** general
**Session IDs:** review oracle Grok session `7337c736-6be6-4bde-9636-75dcb77233f9` (ganda session `177247`); implementer Claude session `07ab68e7-9900-4785-925e-9548b88d7046`

## Budget (by-diff)

- Lines changed: 614
- Effort: 2
- TCB hits: none
- Roster axes: general
- Turn cap: 120 (--max-turns; cursor uncapped)

## Ground rules

- Reviewers are read-only on product code; they write only under `review/round-N/`
- Severity: bug | suggestion | nit — Status starts as open
- Do not invent issues to fill space; zero issues is a valid outcome
- Address the diff and surrounding call sites; re-verify falsifiable claims by reading the diff and the kitchen `## Results` and `### How to validate` record
- Do not re-run a full build, a full test run, an audit, or the hooks; those belong to the implementer's recorded results, the host audit node, and CI
- Exception: one targeted command may check one suspected bug; the finding names the command and the reason. A full build, full test run, or audit is never that command
- A missing or thin recorded result is a finding, not a reason to run the gates
- Prior rounds are immutable; new work goes in `round-(N+1)/`
