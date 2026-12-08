# Add multi-line word wrapping and max lines to Table columns

## Description

`Table` currently emits one line per header and data row (`RenderCellRow` / `RenderDataRow` in `source/timewarp-terminal/widgets/table-widget.layout.cs`) and truncates overflowing cell content with `…`. On narrow terminals, prose columns like `Task` or `Title` lose readability even when wrapping into two lines would keep every row scannable alongside top-aligned key columns (`#`, `Completed`).

Keep `TimeWarp.Flexbox` as the single 1D horizontal column track solver (`table-widget.widths.cs`), and add a unified multi-line cell pipeline for row rendering so columns can wrap inside their resolved Flexbox widths while row height naturally expands to `max(cellLines.Count)`.

## Requirements

### 1. `TableColumn` properties (`source/timewarp-terminal/widgets/table-column.cs`)

- Add `public bool WordWrap { get; set; }` (default `false` on raw `TableColumn`, matching `Panel.WordWrap` naming).
- Add `public int? MaxLines { get; set; }` (default `null`, meaning unlimited). Caps both wrapped lines and explicit newline lines. Validate `value is null or >= 1` (`ArgumentOutOfRangeException` when `< 1`).
- Add XML docs on both properties.

### 2. `TableBuilder` role presets (`source/timewarp-terminal/widgets/table-builder.cs`)

Extend the four column role presets with optional `wordWrap` and `maxLines` parameters and forward them to `TableColumn`:

- `AddKeyColumn(string header, Alignment alignment = Alignment.Left, int? minWidth = null, int? maxWidth = null, TruncateMode truncateMode = TruncateMode.End, bool wordWrap = false, int? maxLines = null)`
- `AddTextColumn(string header, Alignment alignment = Alignment.Left, int? minWidth = null, int? maxWidth = null, TruncateMode truncateMode = TruncateMode.End, bool wordWrap = true, int? maxLines = null)`
- `AddContentColumn(string header, Alignment alignment = Alignment.Left, int? minWidth = null, int? maxWidth = null, TruncateMode truncateMode = TruncateMode.End, bool wordWrap = true, int? maxLines = null)`
- `AddOptionalColumn(string header, ColumnDrop drop, Alignment alignment = Alignment.Left, int? minWidth = null, int? maxWidth = null, TruncateMode truncateMode = TruncateMode.End, bool wordWrap = false, int? maxLines = null)`

`AddTextColumn` and `AddContentColumn` default to `wordWrap: true` so prose columns wrap out of the box while key and optional columns stay single-line by default. Callers needing single-line truncation on a text column (such as a file path) pass `wordWrap: false` (with `TruncateMode.Start` / `Middle` / `End`) or `maxLines: 1`. Update XML docs accordingly.

### 3. Shared newline-aware wrap helper (`source/timewarp-terminal/widgets/ansi-string-utils.wrap.cs`)

- Add a shared newline-normalizing wrap helper in `AnsiStringUtils` (normalizes `\r\n` and `\r` to `\n`, splits on `\n`, and wraps each explicit line with `AnsiStringUtils.WrapText`).
- Reuse it across `Table`, `Panel` (`source/timewarp-terminal/widgets/panel-widget.cs`), and `WidgetMeasure.RenderText` (`source/timewarp-terminal-layout/widget-measure.cs`) instead of duplicating newline-splitting loops.

### 4. Unified multi-line row rendering (`source/timewarp-terminal/widgets/table-widget.layout.cs`)

- Replace the duplicated single-line cell formatting in `RenderCellRow` and `RenderDataRow` with one shared cell formatter returning `IReadOnlyList<string>` lines per visible cell:
  - **Headers:** Stay single-line (truncated to column width with `TruncateWithEllipsis` if narrower than the header).
  - **Explicit newlines:** Normalize `\r\n` / `\r` → `\n` and split data cells on `\n` for **all** columns (even when `WordWrap == false`), so embedded newlines never corrupt borders.
  - **Overflow:** When `WordWrap == false`, truncate each explicit line with `TruncateWithEllipsis(line, width, tableColumn.TruncateMode)`. When `WordWrap == true`, wrap each explicit line with `AnsiStringUtils.WrapText(line, width)`.
  - **`MaxLines` cap:** When `tableColumn.MaxLines is int maxLines` and the formatted lines exceed `maxLines`, keep lines `0 .. maxLines - 2`, join the remaining overflow text for line `maxLines - 1`, and truncate it with `TruncateWithEllipsis(..., width, TruncateMode.End)` — preserving active ANSI SGR / OSC-8 state from earlier lines and keeping the trailing `…` plain.
  - **Row composition:** Compute `rowHeight = max(1, max over visible columns of cellLines.Count)`. Emit `rowHeight` lines per logical row, top-aligned (shorter columns render `""` on continuation lines), aligned per column via `AlignCell`.
  - **ANSI / border safety:** Ensure active SGR or OSC-8 styles in wrapped/multi-line cells do not bleed into cell padding or borders.
  - **Borders & separators:** `ShowRowSeparators` draws horizontal rules between logical rows only (never between wrapped lines of the same row). `BorderStyle.None` pads continuation lines with spaces and `"  "` column gaps.

### 5. Natural width measurement & `TimeWarp.Terminal.Layout` SSOT

- Update `Table.MeasureNaturalWidths()` (`source/timewarp-terminal/widgets/table-widget.widths.cs`) to measure the widest `\n`-split line per cell (still capped by `MaxWidth`).
- Keep the Flexbox horizontal column-width pass (`DropPriority`, `Shrink`, `Grow`, `MinWidth`, `MaxWidth`, `Expand`, `DefaultMinColumnWidth`) decoupled and unchanged.
- `RenderNatural()` continues calling `RenderMeasured(MeasureNaturalWidths())`: with no `MaxWidth`, cells do not wrap (only explicit `\n` splits); when `MaxWidth` is set on a `WordWrap = true` column, cells wrap to `MaxWidth` consistently with `Render(int)`.
- Deduplicate `WidgetMeasure.GetTableNaturalWidth(Table)` (`source/timewarp-terminal-layout/widget-measure.cs`) by delegating to a single measurement helper on `Table` (e.g., `internal` via `InternalsVisibleTo` or a small helper method). Verify wrapped multi-line tables render and measure to the exact line count inside `TimeWarp.Terminal.Layout`.

### 6. Tests and documentation

- Add an executable Jaribu test runfile (`tests/table-widget-11-word-wrap.cs`, executable bit set) covering:
  - `TableColumn.WordWrap` on bordered and borderless (`BorderStyle.None`) tables, top-aligned continuation lines, and `ShowRowSeparators` between logical rows only
  - `TableColumn.MaxLines` capping wrapped and explicit-`\n` cells with plain `…` on the last line, ANSI style preservation across the cap, and `ArgumentOutOfRangeException` for values `< 1`
  - Explicit `\n` and `\r\n` in cells for both `WordWrap = true` and `WordWrap = false`, and `MeasureNaturalWidths()` measuring max line width
  - ANSI SGR colors, OSC-8 hyperlinks, and wide Unicode/emoji graphemes across wrapped cell lines without border drift or style bleed
  - Headers staying single-line on `WordWrap = true` columns
  - `TableBuilder` role presets (`AddTextColumn` / `AddContentColumn` defaulting to `wordWrap: true`, `AddKeyColumn` / `AddOptionalColumn` defaulting to `wordWrap: false`, plus explicit `wordWrap` and `maxLines` overrides)
  - `RenderNatural()` with and without `MaxWidth` on `WordWrap = true` columns
  - `TimeWarp.Terminal.Layout` rendering a wrapped multi-line `Table` at the expected height
- Update existing tests whose assertions depended on `AddTextColumn` / `AddContentColumn` truncating by default (such as `tests/table-widget-10-column-roles.cs`).
- Update `readme.md` (keep under the 500-line `source-file-line-cap` audit rule) and XML docs.

## Goal (implementer restatement)

Let `Table` cells span several lines. A column with `WordWrap` wraps its text inside the width Flexbox already gave it, and the row grows to the tallest cell. Short cells stay at the top of the row. `MaxLines` caps how many lines a cell may take; the remaining lines are joined (explicit lines by a space) onto the last kept line, which is cut with `TruncateWithEllipsis(..., width, TruncateMode.End)`: a plain `…` only when the joined text does not fit, and the whole text when it does. Embedded `\n` / `\r\n` always split a cell into lines, wrap or not, so a newline never breaks a border. Headers stay one line. Colors and hyperlinks are closed at the end of each cell line, so they never leak into padding or borders.

Acceptance:
- `TableColumn.WordWrap` (default `false`) and `TableColumn.MaxLines` (default `null`, `< 1` throws `ArgumentOutOfRangeException`).
- `TableBuilder` presets take `wordWrap` and `maxLines`; text and content columns wrap by default, key and optional columns do not.
- One shared newline-aware wrap helper in `AnsiStringUtils`, used by `Table`, `Panel`, and `WidgetMeasure.RenderText`.
- Row separators sit between logical rows only; borderless tables pad continuation lines.
- `MeasureNaturalWidths()` measures the widest explicit line; `WidgetMeasure.GetTableNaturalWidth` delegates to one `Table` helper; a wrapped table inside a Layout renders at its real height.
- New runfiles `tests/table-widget-11-word-wrap.cs`, `tests/table-widget-12-max-lines.cs`, and `tests/ansi-string-utils-04-split-lines.cs`; existing tests that assumed truncation updated; readme stays under 500 lines.
- Build passes and the touched test files pass (CI runs the full suite and audit).

## Checklist

- [x] Add `WordWrap` and `MaxLines` (with `< 1` validation) to `TableColumn`
- [x] Add `wordWrap` and `maxLines` parameters to `TableBuilder` role presets (`AddTextColumn` and `AddContentColumn` default `wordWrap: true`)
- [x] Extract shared newline-aware wrap helper in `AnsiStringUtils` and reuse in `Table`, `Panel`, and `WidgetMeasure`
- [x] Implement unified multi-line cell formatting and row emission in `table-widget.layout.cs` (bordered, borderless, `MaxLines`, explicit `\n`, single-line headers, top-aligned continuation lines, ANSI/OSC-8 safe)
- [x] Update `MeasureNaturalWidths()` for `\n`-split lines and deduplicate `WidgetMeasure.GetTableNaturalWidth`
- [x] Add executable Jaribu test runfile `tests/table-widget-11-word-wrap.cs` and update affected existing tests
- [x] Update `readme.md` (staying under 500 lines) and XML docs
- [ ] `./bin/dev build`, `./bin/dev test`, `./bin/dev verify-samples`, and `ganda repo audit` pass

## Acceptance criteria

- `TableColumn` exposes `WordWrap` (default `false`) and `MaxLines` (default `null`, rejects `< 1` with `ArgumentOutOfRangeException`).
- `TableBuilder` presets expose `wordWrap` and `maxLines`, with `AddTextColumn` and `AddContentColumn` defaulting to `wordWrap: true` and `AddKeyColumn` / `AddOptionalColumn` defaulting to `wordWrap: false`.
- A narrow table with key + wrapped text columns keeps key columns intact, wraps the text column into top-aligned multi-line rows without corrupting borders or ANSI/OSC-8 styling, keeps headers single-line, and respects `MaxLines` with a plain `…` on the last allowed line.
- Explicit `\n` / `\r\n` in cell text never corrupts borders and is measured by widest line in `MeasureNaturalWidths()` and `WidgetMeasure.GetTableNaturalWidth`.
- `./bin/dev build`, `./bin/dev test`, `./bin/dev verify-samples`, and `ganda repo audit` pass.

## Results

`Table` cells can now span several lines. `TableColumn.WordWrap` wraps data cells inside the width the Flexbox column pass already gave them, and the row grows to its tallest cell with shorter cells top-aligned. `TableColumn.MaxLines` (null or at least 1, otherwise `ArgumentOutOfRangeException`) caps a cell's lines; the overflow is joined into the last kept line and cut with a plain `…` only when it does not fit the column, keeping earlier color and hyperlink state. Explicit `\n`, `\r\n`, and `\r` split every data cell, wrapped or not, so newlines no longer break borders, and `MeasureNaturalWidths()` measures the widest line. Headers stay one line. `TableBuilder.AddTextColumn` and `AddContentColumn` now wrap by default (`wordWrap: true`), while `AddKeyColumn` and `AddOptionalColumn` stay single-line; all four take `wordWrap` and `maxLines`. A new shared helper pair, `AnsiStringUtils.SplitLines` (newline-normalizing, closes SGR and OSC 8 at each line end and replays it on the next) and `AnsiStringUtils.WrapLines`, replaces the duplicate newline loops in `Table`, `Panel`, and `WidgetMeasure.RenderText`. `WidgetMeasure.GetTableNaturalWidth` now delegates to a new internal `Table.MeasureNaturalWidth()` (the core project grants `InternalsVisibleTo` to `TimeWarp.Terminal.Layout`). The Flexbox width pass is unchanged. Behavior change: text and content preset columns wrap instead of truncating; `tests/table-widget-10-column-roles.cs` was updated for that and gained a `wordWrap: false` truncation test. Readme (414 lines) and `documentation/styling.md` document the new options and helpers.

### How to validate

Smoke: build a narrow table with `new TableBuilder().AddKeyColumn("#").AddTextColumn("Task").AddKeyColumn("Done").AddRow("1", "alpha beta gamma", "yes").Build().Render(26)`.
Expect: six lines; the row is `│ 1 │ alpha beta  │ yes  │` then `│   │ gamma       │      │`, every line 26 cells wide. Setting `MaxLines = 1` on the Task column shows `alpha beta…` on one line instead.

Gates (`./bin/dev test` takes no file argument in this repo, so each runfile ran alone with `dotnet run --file`, one after another):
- `./bin/dev build` — pass (0 warnings, 0 errors)
- `dotnet run --file tests/table-widget-11-word-wrap.cs` — 13/13 pass (new)
- `dotnet run --file tests/table-widget-10-column-roles.cs` — 10/10 pass (edited)
- `dotnet run --file tests/table-widget-01-basic.cs` — 10/10 pass
- `dotnet run --file tests/table-widget-02-borders.cs` — 6/6 pass
- `dotnet run --file tests/table-widget-03-styling.cs` — 11/11 pass
- `dotnet run --file tests/table-widget-04-expand.cs` — 7/7 pass
- `dotnet run --file tests/table-widget-05-shrink.cs` — 16/16 pass
- `dotnet run --file tests/table-widget-06-emoji.cs` — 3/3 pass
- `dotnet run --file tests/table-widget-07-grow.cs` — 12/12 pass
- `dotnet run --file tests/table-widget-08-shrink-drop.cs` — 12/12 pass
- `dotnet run --file tests/table-widget-09-natural-width.cs` — 6/6 pass
- `dotnet run --file tests/panel-widget-01-basic.cs` — 19/19 pass
- `dotnet run --file tests/panel-widget-02-terminal-extensions.cs` — 9/9 pass
- `dotnet run --file tests/panel-widget-03-word-wrap.cs` — 10/10 pass
- `dotnet run --file tests/layout-01-basic.cs` … `tests/layout-10-widgets.cs` — each pass (1, 2, 1, 1, 1, 1, 3, 1, 4, 1)
- `dotnet run --file tests/ansi-string-utils-02-wrap-text.cs` — 15/15 pass
- `dotnet run --file tests/terminal-static-05-widgets.cs` — 16/16 pass
- `./bin/dev verify-samples` — all 6 samples verified
- No package reference changed, so no deps check. Full `./bin/dev test` and `ganda repo audit` are left to CI and the host audit step.

Fix pass for review round 1 (M1, M2, M3), one runfile at a time with `dotnet run --file`:
- `./bin/dev build` — pass (0 warnings, 0 errors)
- `dotnet run --file tests/ansi-string-utils-04-split-lines.cs` — 6/6 pass (new: `SplitLines` / `WrapLines` null, empty, line endings, SGR and OSC 8 close/replay)
- `dotnet run --file tests/table-widget-11-word-wrap.cs` — 9/9 pass (edited: `MaxLines` tests moved out to stay under the 500-line TWA0038 limit)
- `dotnet run --file tests/table-widget-12-max-lines.cs` — 7/7 pass (new: moved `MaxLines` tests plus joined-overflow-fits, styled explicit newlines across the cap, OSC 8 across the cap)

Fix pass for review round 2 (M4), mode-only change (`100644` → `100755`), each runfile run through its shebang to prove the bit:
- `./bin/dev build` — pass
- `./tests/ansi-string-utils-04-split-lines.cs` — 6/6 pass
- `./tests/table-widget-12-max-lines.cs` — 7/7 pass

### Review

- Round 1 (`general`, effort 3): 1 `bug` (`M1`), 1 `suggestion` (`M2`), 1 `nit` (`M3`) — all fixed in the fix pass.
  - M1: `FormatCell` cuts the joined overflow with `TruncateWithEllipsis(..., width, TruncateMode.End)`; `CapOverflow` is removed, so `"a\nbc\nde"` at width 5 with `MaxLines = 2` shows `bc de`, not `bc d…`.
  - M2: direct `SplitLines` / `WrapLines` tests and table tests for styled explicit newlines and OSC 8 across the `MaxLines` cap.
  - M3: `WrapLines` example uses width 6; `RenderNatural` and `MaxWidth` XML docs mention `WordWrap`; readme `Sets` column lists `WordWrap = true` for the text and content presets.
- Artifacts: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/round-2/general.md`, `review/round-2/merged.md`, `review/round-3/general.md`, `review/round-3/merged.md`, `review/disposition.md`.
- Round 2 (`general`, effort 2): `M1`, `M2`, `M3` verified fixed; 1 new `bug` (`M4` — missing executable bit `+x` on `tests/ansi-string-utils-04-split-lines.cs` and `tests/table-widget-12-max-lines.cs`).
  - M4: fixed — both runfiles are now committed as `100755`, matching every other runfile in `tests/`.
- Round 3 (`general`, effort 1): `M4` verified fixed in `3d5912b`; 0 new findings.
- Final counts (3 rounds, `general` roster: effort 3 / 2 / 1): `bug` 0 open / 2 fixed / 0 wontfix; `suggestion` 0 open / 1 fixed / 0 wontfix; `nit` 0 open / 1 fixed / 0 wontfix (total: 0 open, 4 fixed, 0 wontfix).
- Disposition: `clean` (`review/disposition.md`, no wontfix exceptions or escalations).

## Session

- Created: 2460357 (2026-12-08)
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session dedb511b-c82e-40a3-9b3a-2a18fdbcec44, max-turns 500, Done — 2026-12-08T12:29:35Z
- Review oracle (round 1): general reviewer (agy, effort 3, turn cap 200), session e75b1af7-2069-4995-a9d9-758043696d50, Blocked (fix pass needed for open findings M1, M2, M3) — 2026-12-08
- Review oracle: review by reviewer-antigravity (antigravity, vendor google, model gemini-4-neon-high), session not reported, max-turns uncapped (no --max-turns flag; bound 200), artifacts general.md, merged.md, warning: 1 turn below the floor of 8 — 2026-12-08T12:38:18Z
- Implement oracle: implement-fix-2 by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 3159c31c-9873-491a-b081-c58fd6fc6d27, max-turns 500, Done — 2026-12-08T12:41:04Z
- Review oracle (round 2): general reviewer (agy, effort 2, turn cap 120), session cfa41dbd-e115-420a-a4bd-5ea692e34f06, Blocked (fix pass needed for open findings M4) — 2026-12-08
- Implement oracle: implement-fix-3 by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 055312b2-b263-4409-8463-68cecda2b087, max-turns 500, Done — 2026-12-08T12:45:23Z
- Review oracle (round 3): general reviewer (agy, effort 1, turn cap 80), session 40222288-ee0b-4561-b32f-308fd8fa3a2d, Done (disposition: clean; 0 open / 4 fixed / 0 wontfix) — 2026-12-08

## Learnings

- Misread (`## Goal (implementer restatement)` vs Requirement 4): the restatement simplified `MaxLines` to "the last kept line ends with a plain `…`", dropping Requirement 4's rule to join the remaining overflow text and truncate it with `TruncateWithEllipsis(..., width, TruncateMode.End)`. That led to `CapOverflow` forcing a trailing `…` and clipping the last character even when the joined overflow fits inside the column width (M1).

## Review

- Round 1: Blocked — open M1, M2, M3
- Round 2: Blocked — open M4
- Round 3: Done
## Notes

- No version bump in this task; cutting the next beta release is a separate task after this merges.
- `readme.md` is subject to the 500-line `source-file-line-cap` audit rule (412 lines as of task 052); keep additions concise or link to `documentation/`.
- why: Steven 2026-12-08 designed multi-line word wrapping for `Table` columns so narrow tables wrap prose readably instead of truncating titles.
