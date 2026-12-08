# Round 3 — merged findings
**Date:** 2026-12-08
**Sources:** general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 2 | 0 |
| suggestion | 0 | 1 | 0 |
| nit | 0 | 1 | 0 |

## Issues

### M1 — Severity: bug — Status: fixed
- File: source/timewarp-terminal/widgets/table-widget.layout.cs:288
- Description: `CapOverflow` unconditionally appended `…` and clipped characters even when joined `MaxLines` overflow fit within the column width.
- Suggestion: Replace `CapOverflow` with `TruncateWithEllipsis(..., width, TruncateMode.End)` and add fit-width test coverage.
- Source: general (round 1)
- Disposition notes: Verified fixed in round 2 (`be39f0a`): `FormatCell` calls `TruncateWithEllipsis(overflowStringBuilder.ToString(), width, TruncateMode.End)`, `CapOverflow` is removed, and `Should_keep_joined_overflow_whole_when_it_fits` covers exact fit, short fit, and `AddTextColumn`.

### M2 — Severity: suggestion — Status: fixed
- File: tests/ansi-string-utils-04-split-lines.cs:1
- Description: Missing direct unit tests for `AnsiStringUtils.SplitLines` / `WrapLines` and missing table tests for styled explicit newlines and OSC-8 hyperlinks across `MaxLines`.
- Suggestion: Add direct `SplitLines`/`WrapLines` tests and styled/OSC-8 `MaxLines` table tests.
- Source: general (round 1)
- Disposition notes: Verified fixed in round 2 (`be39f0a`): added `tests/ansi-string-utils-04-split-lines.cs` (6 tests) and added `Should_preserve_style_across_explicit_newlines_and_max_lines_cap` + `Should_close_hyperlink_across_max_lines_cap` in `tests/table-widget-12-max-lines.cs`.

### M3 — Severity: nit — Status: fixed
- File: source/timewarp-terminal/widgets/ansi-string-utils.wrap.cs:189
- Description: `WrapLines` XML `<example>` mismatched actual output at width 5; minor doc staleness in `TableColumn.MaxWidth`, `Table.RenderNatural()`, and `readme.md`.
- Suggestion: Align the `WrapLines` `<example>` and related docs with `WordWrap`.
- Source: general (round 1)
- Disposition notes: Verified fixed in round 2 (`be39f0a`): `WrapLines` example updated to width 6; `TableColumn.MaxWidth`, `Table.RenderNatural()`, and `readme.md` `Sets` column updated.

### M4 — Severity: bug — Status: fixed
- File: tests/table-widget-12-max-lines.cs:1
- Description: Both new Jaribu test runfiles added in `be39f0a` (`tests/table-widget-12-max-lines.cs` and `tests/ansi-string-utils-04-split-lines.cs`) carried `#!/usr/bin/env -S dotnet --` shebangs but were committed with mode `100644` instead of `100755`.
- Suggestion: Run `chmod +x tests/ansi-string-utils-04-split-lines.cs tests/table-widget-12-max-lines.cs` and commit the mode change (`100755`).
- Source: general (round 2)
- Disposition notes: Verified fixed in round 3 (`3d5912b`): both `tests/ansi-string-utils-04-split-lines.cs` and `tests/table-widget-12-max-lines.cs` are committed as `100755` (`-rwxr-xr-x`), matching every other `.cs` runfile in `tests/`, and both passed via direct shebang execution as recorded in `task.md`.

## Duplicates / conflicts

- Single reviewer (`general`); no duplicates or conflicts.
