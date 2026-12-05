# Round 2 — general
**Date:** 2026-12-05
**Scope reviewed:** Re-review of branch `task/052-add-table-builder-column-role-presets-and-guard` vs `master` after round 1. Feature surface re-read in place: `source/timewarp-terminal/widgets/column-drop.cs`, `table-builder.cs`, `terminal-table-extensions.cs`, `table-column.cs`, `table-widget.cs` (`Render(int terminalWidth = 80)`), `table-widget.widths.cs` (`ChooseDropSlot`), `terminal-static.widgets.cs`, `tests/table-widget-10-column-roles.cs`, `readme.md`. Post-round-1 delta (`86e1fb2..HEAD`): analyzer renames and `TypeStemIdentifier` opt-outs, `documentation/styling.md`, samples, `tools/dev-cli`, audit hook and package changes, and the two root `oracle-ci-fix-*.prompt.md` files. `## Results` and `### How to validate` checked against the 51 runfiles on disk. No build, test, audit, or hook run.

## Summary

The column-role presets and the `WindowWidth < 1` fallback still match the task. `ColumnDrop` is `First = 400`, `Next = 300`, `Later = 200`, `Last = 100`, with `None = 0` left as a null `DropPriority`. The four builder methods set the flags the task names, forward alignment, min width, max width, and truncate mode, and reject a null or empty header. `RenderForOutput` calls `table.Render()` when a terminal reports a width below 1, and `Table.Render(int)` still defaults to 80. Samples are the same statements as before the analyzer pass, with `terminal` renamed to `timeWarpTerminal` and comments moved into a Design region. The recorded validation lists every runfile under `tests/`. The new defect is two CI-fix oracle prompts committed at the repository root.

## Issues

### Issue 1 — Severity: suggestion
- File: oracle-ci-fix-1-20261205t070928139z.prompt.md:1
- Description: Commits `611ea52` and `2a22eb9` are labeled `chore(audit): apply ganda repo audit fixes`, and each commit only adds a walk prompt at the repository root: `oracle-ci-fix-1-20261205t070928139z.prompt.md` and `oracle-ci-fix-2-20261205t075329019z.prompt.md`. The files are the CI-fix instructions plus a pasted failing log. They are not product code, docs, or audit output, and they are not packed (the nupkg packs `readme.md` only). They will land on master with this branch.
- Suggestion: Delete both files. Do not replace them with anything in the product tree.
- Status: open
