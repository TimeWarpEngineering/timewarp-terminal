# Round 1 — general
**Date:** 2026-12-03
**Scope reviewed:** branch vs master: `source/timewarp-terminal/widgets/table-widget.cs`,
`source/timewarp-terminal/widgets/terminal-table-extensions.cs`,
`source/timewarp-terminal/terminal-static.widgets.cs`, `readme.md`,
`tests/table-widget-09-natural-width.cs`; surrounding `table-widget.widths.cs`,
`table-widget.layout.cs`, `test-terminal.cs`, `test-console.cs`.

## Summary

The change adds `Table.RenderNatural()`, which renders with `MeasureNaturalWidths()`
(content width capped by `MaxWidth`) and skips the flex pass, so `Shrink`, `DropPriority`,
`Grow`, `Expand`, and the `MinWidth` grow floor cannot change any width. A private
`RenderForOutput` in `TerminalTableExtensions` picks `RenderNatural()` when
`IsOutputRedirected` and `Render(WindowWidth)` otherwise, and all four extension overloads
plus all four static `Terminal.WriteTable` overloads now go through it. The static facade
now delegates to the extensions, which removes the duplicated color logic; the color
behavior is the same (`SupportsColor` on the same instance, same SGR re-apply). The
`Render(int)` path is unchanged apart from the extract into `RenderMeasured`. Risk is low.

Checked and not raised:

- `TestTerminal.IsOutputRedirected` and `TestConsole.IsOutputRedirected` default to `false`,
  so existing tests that write tables through a `TestTerminal` keep the fitted path. The only
  other tests that set `IsOutputRedirected = true` (`console-encoding-01-basic.cs`,
  `terminal-static-08-streams.cs`) do not write tables.
- The 129-column fixture adds up: content 40+30+20+1+22 = 113, bordered chrome for 5 columns
  2+4+10 = 16.
- `MinWidth` does not widen a non-Grow column in `Render(int)` either (its minimum is
  `min(natural, floor)`), so ignoring it in `RenderNatural()` matches the task's
  "content width, capped by `MaxWidth`".
- A column whose header and cells are all empty measures 0 and the layout skips 0-width
  columns. `Render(int)` does the same for such a column, so this is not new behavior.

## Issues

### Issue 1 — Severity: suggestion
- File: kanban/in-progress/051-render-tables-at-natural-width-when-output-is-redirected/task.md:82
- Description: Acceptance criteria require `./bin/dev build`, `./bin/dev test`, and
  `ganda repo audit` to pass. `## Results` records the build, the audit, and five individual
  test files, but not `./bin/dev test`. The Goal restatement also narrowed that criterion to
  "the new test file". The change touches every `WriteTable` caller, so the record does not
  show the full suite.
- Suggestion: Record a `./bin/dev test` run, or rely on CI's full test job before merge.
- Status: open

### Issue 2 — Severity: nit
- File: kanban/in-progress/051-render-tables-at-natural-width-when-output-is-redirected/task.md:75
- Description: The task asks for Results to say whether the same rule looks right for panels
  and layouts. That opinion ("the same choice looks right for them") is in `## Session`;
  `## Results` only says they still render at `WindowWidth`.
- Suggestion: Carry the sentence into `## Results`.
- Status: open
