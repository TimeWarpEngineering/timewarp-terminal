# Round 1 — general
**Date:** 2026-12-03
**Scope reviewed:** branch vs `master`: `source/timewarp-terminal/widgets/{table-widget.layout.cs,table-widget.cs,table-column.cs,truncate-mode.cs}`, `tests/table-widget-{03,05,07}-*.cs`, `samples/table-widget.cs`, `skills/terminal/SKILL.md`, plus call sites (`RenderHeaderRow`/data row truncation, `timewarp-terminal-layout/widget-measure.cs`)

## Summary

The change swaps the three-dot marker for `…` (U+2026) held in `TruncationMarker`, derives kept width and the default column floor (`DefaultMinColumnWidth` = marker width + 1 = 2) from the marker's measured width, and applies that floor at all three former `?? 4` / `Math.Max(4, …)` sites. The narrow guard returns the marker alone at width 1 and an empty string at width 0, so output is never wider than the column. `TruncateWithEllipsis` is only called when the cell is wider than the column, so the guard running before the fit check does not change fitting text. U+2026 is outside every wide range in `unicode-width.cs`, so its measured width is 1. `Middle` keeps the extra column on the start half (`a/2 + a%2` equals the old `(a+1)/2` for a ≥ 0) and skips `TakeVisibleFromEnd(…, 0)`. No `"..."` literal remains under `source/`, and no doc outside kanban still shows the old marker or floor. Tests cover End/Start/Middle at width 2, the width-1 guard, unchanged fitting text, visible width equal to the column, and the floor of 2. Risk is low; the only gap is the recorded gate coverage.

## Issues

### Issue 1 — Severity: suggestion
- File: kanban/in-progress/047-truncate-table-cells-with-a-single-ellipsis-character/task.md (## Results)
- Description: The task's acceptance criteria require `./bin/dev build` **and `./bin/dev test`** to pass. The implementer restatement narrowed that to "each test file this change edits passes", and `## Results` records only the three edited test files. The default column floor change affects every shrinking table, and unedited files also render tables (`table-widget-01/02/04/06`, `layout-05-nesting`, `terminal-static-05/06`). A read of those files found no assertion that depends on the floor of 4 or the three-dot marker (they render at 40–80 columns), so a break is unlikely, but the record does not show the full suite.
- Suggestion: Record a full `./bin/dev test` run in `## Results`, or rely on CI, which runs the full suite before the walk merges.
- Status: open

### Issue 2 — Severity: nit
- File: source/timewarp-terminal/widgets/table-widget.layout.cs:23
- Description: `TruncationMarkerWidth` and `DefaultMinColumnWidth` are expression-bodied properties, so each read re-runs grapheme measurement of `"…"`. They are read per column in the width loops and twice per truncated cell.
- Suggestion: `private static readonly int TruncationMarkerWidth = AnsiStringUtils.GetVisibleLength(TruncationMarker);` (and the same for the floor) to measure once.
- Status: open
