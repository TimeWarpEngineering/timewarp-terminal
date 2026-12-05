# Round 1 — general
**Date:** 2026-12-05
**Scope reviewed:** branch vs master: `source/timewarp-terminal/widgets/column-drop.cs`, `table-builder.cs`, `terminal-table-extensions.cs`, `tests/table-widget-10-column-roles.cs`, `readme.md`; surrounding `table-column.cs`, `table-widget.cs`, `table-widget.widths.cs`, `terminal-static.widgets.cs`, `timewarp-terminal.geometry.cs`, `test-terminal.cs`, and `tools/dev-cli/endpoints/test.cs` (runfile discovery only).

## Summary

`TableBuilder` gains four role methods and a public `ColumnDrop` enum. `AddKeyColumn` sets `Shrink = false`, `AddTextColumn` sets `Grow = true`, `AddContentColumn` pins `Grow = false` and `Shrink = true`, and `AddOptionalColumn` maps a rank to `DropPriority`. `None = 0` is the CA1008 zero member (`AnalysisMode` is `All`); `AddOptionalColumn` leaves `DropPriority` null for it, which matches `ChooseDropSlot` skipping null. `RenderForOutput` uses `Table.Render()` when output is a terminal and `WindowWidth` is below 1, and still uses `Render(windowWidth)` otherwise and `RenderNatural()` when redirected. All four `ITerminal.WriteTable` overloads go through that method, and the static `Terminal.WriteTable` overloads delegate to them. The new runfile is mode `100755`, `dev test` globs `tests/*.cs`, and the recorded build plus the new file and the four related runfiles cover this diff. No product issues.

## Issues

<!-- None. -->
