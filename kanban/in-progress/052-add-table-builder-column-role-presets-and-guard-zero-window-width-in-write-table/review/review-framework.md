# Review framework — task 052

**Date:** 2026-12-05
**Host task:** kanban/in-progress/052-add-table-builder-column-role-presets-and-guard-zero-window-width-in-write-table/
**Diff scope:** branch `task/052-add-table-builder-column-role-presets-and-guard` vs `master`. Round 1 reviewed the feature at `86e1fb2` (`column-drop.cs`, `table-builder.cs`, `terminal-table-extensions.cs`, `tests/table-widget-10-column-roles.cs`, `readme.md`). Round 2 re-read that surface and the delta through `f11c0e4` (`86e1fb2..f11c0e4`): analyzer renames, samples, dev CLI, `documentation/styling.md`, audit hook and package changes, and the root oracle prompts. Round 3 reviews only `f11c0e4..HEAD`: deletion of the two root prompts in `7cba23f`, plus the kanban land `60dad4b`.
**Plan / brief:** Move column-role helpers onto `TableBuilder` (`ColumnDrop`, `AddKeyColumn`, `AddTextColumn`, `AddContentColumn`, `AddOptionalColumn`) and make `WriteTable` fall back to `Table.Render()` when a non-redirected terminal reports `WindowWidth` below 1. Later commits make the tree compile under SourceGenerators beta.21 and fix the six samples. The round 3 delta removes the two committed walk prompts.
**Effort:** round 1 was 2 (general only); round 2 was 3 (general only); round 3 is 2 (general only)
**Reviewer roster:** general
**Session IDs:** round 1 review oracle Grok session `7337c736-6be6-4bde-9636-75dcb77233f9` (ganda session `177247`); implementer Claude session `07ab68e7-9900-4785-925e-9548b88d7046`. Round 2 review oracle Grok session `f3d4b3a6-1843-4828-a771-20b0423a35de` (ganda session `907080`); samples implementer Claude session `10aea697-f553-47a8-8594-35942b39a07c`. Round 3 review oracle Grok session `f7adf851-5764-4f35-b8e7-110c28a05466` (ganda session `907080`); fix implementer Claude session `9fad089e-efef-4911-96e6-881d12dfcce4`.

## Budget (by-diff)

- Lines changed: 218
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

## Round 2

**Date:** 2026-12-05
**Scope:** feature surface re-read, plus `86e1fb2..f11c0e4`.
**Ledger at close of that round:** `review/round-2/merged.md` (M1 was open). Round 1 stays frozen. The implementer then marked M1 fixed on that ledger during the fix loop.

## Round 3

**Date:** 2026-12-05
**Scope:** `f11c0e4..HEAD` (prompt deletion only).
**Live ledger:** `review/round-3/merged.md` (M1 fixed, 0 open). Rounds 1 and 2 stay frozen.
