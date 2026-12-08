# Round 1 — merged findings
**Date:** 2026-12-08
**Sources:** general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 1 | 0 |
| suggestion | 0 | 1 | 0 |
| nit | 0 | 1 | 0 |

## Issues

### M1 — Severity: bug — Status: fixed
- File: source/timewarp-terminal/widgets/table-widget.layout.cs:287
- Description: When `lines.Count > maxLines`, `FormatCell` joins all remaining lines (`keptCount .. lines.Count - 1`) into `overflowStringBuilder` and calls `CapOverflow(overflow, width)` (`table-widget.layout.cs:313-321`), which unconditionally takes `width - TruncationMarkerWidth` visible columns and appends `…` even when `overflow` fits within `width`. Its comment (`"because more text follows it"`) is false because all remaining lines were already joined. When explicit newlines exceed `MaxLines` in a column wide enough for the joined remainder (common with `AddTextColumn(..., maxLines: 2)` where `Grow = true`), this appends a false `…` after the final character of the cell (`"a\nb\nc"` → `"b c…"`) and clips the last character on an exact width fit (`"a\nbc\nde"` at width 5 → `"bc d…"` instead of `"bc de"`). Requirement 4 specifies truncating the joined overflow with `TruncateWithEllipsis(..., width, TruncateMode.End)`.
- Suggestion: Replace `CapOverflow(overflowStringBuilder.ToString(), width)` with `TruncateWithEllipsis(overflowStringBuilder.ToString(), width, TruncateMode.End)` and remove `CapOverflow`. Add a test in `tests/table-widget-11-word-wrap.cs` covering explicit newlines exceeding `MaxLines` when the joined overflow fits within the column width (including exact-fit width).
- Source: general
- Disposition notes: Fixed: `FormatCell` uses `TruncateWithEllipsis(joined, width, TruncateMode.End)`; `CapOverflow` removed. Covered by `Should_keep_joined_overflow_whole_when_it_fits` in `tests/table-widget-12-max-lines.cs` (exact fit and short fit, plus the `AddTextColumn` preset).

### M2 — Severity: suggestion — Status: fixed
- File: tests/table-widget-11-word-wrap.cs:215
- Description: New public helpers `AnsiStringUtils.SplitLines` and `AnsiStringUtils.WrapLines` (`source/timewarp-terminal/widgets/ansi-string-utils.wrap.cs:136-202`) have no direct unit tests, and existing tests in `tests/table-widget-11-word-wrap.cs` do not exercise SGR or OSC-8 hyperlinks spanning explicit `\n`/`\r\n`/`\r` line breaks or an OSC-8 hyperlink across a `MaxLines` cap.
- Suggestion: Add direct unit tests for `AnsiStringUtils.SplitLines` and `AnsiStringUtils.WrapLines` (null/empty, line-ending normalization, SGR + OSC-8 close/replay across explicit line breaks) and cover styled explicit newlines and OSC-8 across `MaxLines` in `Table`.
- Source: general
- Disposition notes: Fixed: new `tests/ansi-string-utils-04-split-lines.cs` (null/empty, CRLF/CR/LF, SGR and OSC 8 close/replay, `WrapLines`); `Should_preserve_style_across_explicit_newlines_and_max_lines_cap` and `Should_close_hyperlink_across_max_lines_cap` in `tests/table-widget-12-max-lines.cs`.

### M3 — Severity: nit — Status: fixed
- File: source/timewarp-terminal/widgets/ansi-string-utils.wrap.cs:189
- Description: XML `<example>` on `AnsiStringUtils.WrapLines("alpha beta\ngamma", 5)` claims `["alpha ", "beta", "gamma"]`, which has width 6 on line 0 and does not match actual output (`["alpha", "beta", "gamma"]` at width 5, or `["alpha ", "beta", "gamma"]` at width 6). Minor doc staleness also in `Table.RenderNatural()` (`table-widget.cs:203`), `TableColumn.MaxWidth` (`table-column.cs:89`), and the `Sets` column of `readme.md:348-349`.
- Suggestion: Fix the `WrapLines` `<example>` to match actual behavior, and optionally align the `RenderNatural`/`MaxWidth` XML docs and `readme.md` `Sets` column with `WordWrap`.
- Source: general
- Disposition notes: Fixed: `WrapLines` example now uses width 6; `RenderNatural` and `TableColumn.MaxWidth` docs mention `WordWrap`; readme `Sets` column lists `WordWrap = true`.

## Duplicates / conflicts

- Single reviewer (`general`); no duplicates or conflicts.
