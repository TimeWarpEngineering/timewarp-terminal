# Review framework — task 052

**Date:** 2026-12-05
**Host task:** kanban/in-progress/052-add-table-builder-column-role-presets-and-guard-zero-window-width-in-write-table/
**Diff scope:** branch `task/052-add-table-builder-column-role-presets-and-guard` vs `master`. Round 1 reviewed the feature at `86e1fb2` (`column-drop.cs`, `table-builder.cs`, `terminal-table-extensions.cs`, `tests/table-widget-10-column-roles.cs`, `readme.md`). Round 2 re-reads that surface and reviews the delta through `HEAD` (`86e1fb2..HEAD`): analyzer renames, samples, dev CLI, `documentation/styling.md`, audit hook and package changes, and the root oracle prompts.
**Plan / brief:** Move column-role helpers onto `TableBuilder` (`ColumnDrop`, `AddKeyColumn`, `AddTextColumn`, `AddContentColumn`, `AddOptionalColumn`) and make `WriteTable` fall back to `Table.Render()` when a non-redirected terminal reports `WindowWidth` below 1. Later commits make the tree compile under SourceGenerators beta.21 and fix the six samples.
**Effort:** round 1 was 2 (general only); round 2 is 3 (general only)
**Reviewer roster:** general
**Session IDs:** round 1 review oracle Grok session `7337c736-6be6-4bde-9636-75dcb77233f9` (ganda session `177247`); implementer Claude session `07ab68e7-9900-4785-925e-9548b88d7046`. Round 2 review oracle Grok session `f3d4b3a6-1843-4828-a771-20b0423a35de` (ganda session `907080`); samples implementer Claude session `10aea697-f553-47a8-8594-35942b39a07c`.

## Budget (by-diff)

- Lines changed: 6282
- Effort: 3
- TCB hits: none
- Roster axes: general
- Turn cap: 200 (--max-turns; cursor uncapped)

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

**Date:** 2026-12-05
**Scope:** feature surface re-read, plus `86e1fb2..HEAD`.
**Live ledger:** `review/round-2/merged.md` (M1 open). Round 1 stays frozen.
