# Round 1 — general
**Date:** 2026-12-08
**Scope reviewed:** `master...HEAD` (all 13 changed files across `source/timewarp-terminal/`, `source/timewarp-terminal-layout/`, `tests/`, `readme.md`, `documentation/styling.md`, and `task.md`)

## Summary

The implementation cleanly delivers multi-line cell wrapping for `Table`, shares `AnsiStringUtils.SplitLines` / `WrapLines` across `Table`, `Panel`, and `WidgetMeasure.RenderText`, deduplicates `WidgetMeasure.GetTableNaturalWidth` via `Table.MeasureNaturalWidth()`, keeps the Flexbox width solver untouched, and records thorough per-file test validation plus build and sample checks. One behavioral bug was found in `MaxLines` overflow capping (`CapOverflow` forces a trailing `…` and clips characters even when the joined overflow fits inside the column width, diverging from Requirement 4), alongside a test-coverage gap for the new public `AnsiStringUtils` helpers / styled explicit-newline cases and a small documentation inaccuracy in the `WrapLines` XML example.

## Issues

### Issue 1 — Severity: bug
- File: source/timewarp-terminal/widgets/table-widget.layout.cs:287
- Description: When `lines.Count > maxLines`, `FormatCell` joins **all** remaining lines (`keptCount .. lines.Count - 1`) into `overflowStringBuilder` and passes the result to `CapOverflow(overflow, width)` (`table-widget.layout.cs:313-321`). Unlike `TruncateWithEllipsis`, `CapOverflow` unconditionally takes `width - TruncationMarkerWidth` visible columns and appends `…` even when `overflow` already fits within `width`. Its justifying comment (`"because more text follows it"`) is false because every remaining line has already been joined into `overflow`. On any table where explicit line breaks exceed `MaxLines` inside a column wide enough to hold the joined remainder (common with `AddTextColumn(..., maxLines: 2)` since `Grow = true`), this produces two defects: (1) a false trailing `…` when all text is already displayed (e.g., `"a\nb\nc"` with `MaxLines = 2` at width 11 renders `"b c…"`), and (2) data loss when `GetVisibleLength(overflow) == width` (e.g., `"a\nbc\nde"` with `MaxLines = 2` at width 5 drops `'e'` to render `"bc d…"` even though `"bc de"` fits in 5 columns). This also diverges from Requirement 4, which specifies truncating the joined overflow with `TruncateWithEllipsis(..., width, TruncateMode.End)`.
- Suggestion: Replace `CapOverflow(overflowStringBuilder.ToString(), width)` with `TruncateWithEllipsis(overflowStringBuilder.ToString(), width, TruncateMode.End)` and delete `CapOverflow`. Add test coverage in `tests/table-widget-11-word-wrap.cs` for explicit newlines exceeding `MaxLines` when the joined overflow fits within the column width (both strictly narrower and exact fit `GetVisibleLength(overflow) == width`).
- Status: open

### Issue 2 — Severity: suggestion
- File: tests/table-widget-11-word-wrap.cs:215
- Description: Two new public methods were added to `AnsiStringUtils` (`SplitLines` and `WrapLines` in `source/timewarp-terminal/widgets/ansi-string-utils.wrap.cs:136-202`), whose main contract is normalizing `\r\n`/`\r` and closing/replaying active SGR and OSC-8 hyperlink state across explicit line breaks. Neither method has direct unit tests, and the explicit-newline tests in `tests/table-widget-11-word-wrap.cs` (`Should_split_explicit_newlines_with_and_without_word_wrap`, `Should_cap_explicit_newline_cell_at_max_lines`) only use plain unstyled strings; likewise, `Should_preserve_style_across_max_lines_cap` covers SGR (`Red`) but not an OSC-8 hyperlink across a `MaxLines` cap.
- Suggestion: Add direct unit tests for `AnsiStringUtils.SplitLines` and `AnsiStringUtils.WrapLines` (null/empty, `\r\n`/`\r`/`\n`, unclosed styles closed at line end, SGR and OSC-8 hyperlinks spanning explicit line breaks) — either in `tests/ansi-string-utils-02-wrap-text.cs` or `tests/table-widget-11-word-wrap.cs` — and cover SGR + OSC-8 spanning explicit newlines and OSC-8 across `MaxLines` in `Table`.
- Status: open

### Issue 3 — Severity: nit
- File: source/timewarp-terminal/widgets/ansi-string-utils.wrap.cs:189
- Description: The XML `<example>` on `AnsiStringUtils.WrapLines("alpha beta\ngamma", 5)` claims the output is `// ["alpha ", "beta", "gamma"]`, but `"alpha "` has visible width 6 and cannot be returned when `maxWidth` is `5` (`BreakLongWord` breaks `"alpha "` at width 5 and skips the leading space on the next line, returning `["alpha", "beta", "gamma"]`; `maxWidth: 6` returns `["alpha ", "beta", "gamma"]`). Minor related doc staleness: `Table.RenderNatural()` (`source/timewarp-terminal/widgets/table-widget.cs:203`) and `TableColumn.MaxWidth` (`source/timewarp-terminal/widgets/table-column.cs:89`) still say content wider than `MaxWidth` is truncated without noting `WordWrap`, and the `Column roles` table in `readme.md:348-349` omits `WordWrap = true` from the `Sets` column for `AddTextColumn` / `AddContentColumn`.
- Suggestion: Update the `WrapLines` XML `<example>` comment to `["alpha", "beta", "gamma"]` (or pass `maxWidth: 6`), and optionally align `Table.RenderNatural()`, `TableColumn.MaxWidth`, and the `readme.md` `Sets` column with `WordWrap`.
- Status: open
