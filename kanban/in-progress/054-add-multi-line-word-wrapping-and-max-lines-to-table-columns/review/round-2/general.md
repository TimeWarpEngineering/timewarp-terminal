# Round 2 — general
**Date:** 2026-12-08
**Scope reviewed:** Delta since round 1 (`65773d5..HEAD`, commit `be39f0a` and `6ae3262`: `table-widget.layout.cs`, `ansi-string-utils.wrap.cs`, `table-column.cs`, `table-widget.cs`, `readme.md`, `tests/ansi-string-utils-04-split-lines.cs`, `tests/table-widget-11-word-wrap.cs`, `tests/table-widget-12-max-lines.cs`, and `task.md`)

## Summary

All three round-1 findings (`M1`, `M2`, `M3`) are cleanly resolved in commit `be39f0a`: `CapOverflow` was removed in favor of `TruncateWithEllipsis(..., width, TruncateMode.End)`, direct unit tests for `AnsiStringUtils.SplitLines` / `WrapLines` and styled `MaxLines` cases were added (with `MaxLines` tests split cleanly into `tests/table-widget-12-max-lines.cs` to stay under the 500-line cap), and the XML docs and `readme.md` table were aligned. The implementer also reconciled `## Goal (implementer restatement)` in `task.md` with Requirement 4 and recorded build and targeted test results for all three touched runfiles. One new defect was introduced in the fix delta: the two new Jaribu test runfiles (`tests/ansi-string-utils-04-split-lines.cs` and `tests/table-widget-12-max-lines.cs`) have `#!/usr/bin/env -S dotnet --` shebangs but were committed as mode `100644` (missing `+x`), violating Requirement 6 and the blocking `runfile-executable` audit check.

## Prior findings verification

- **M1 (`bug`) → fixed:** `FormatCell` (`source/timewarp-terminal/widgets/table-widget.layout.cs:288`) now calls `TruncateWithEllipsis(overflowStringBuilder.ToString(), width, TruncateMode.End)` and `CapOverflow` is removed. Exact-fit, short-fit, and `AddTextColumn` preset cases are covered by `Should_keep_joined_overflow_whole_when_it_fits` in `tests/table-widget-12-max-lines.cs:81-116`.
- **M2 (`suggestion`) → fixed:** `tests/ansi-string-utils-04-split-lines.cs` directly tests `SplitLines` and `WrapLines` (null/empty, `\r\n`/`\r`/`\n` normalization, SGR and OSC-8 close/replay), and `tests/table-widget-12-max-lines.cs` adds `Should_preserve_style_across_explicit_newlines_and_max_lines_cap` and `Should_close_hyperlink_across_max_lines_cap`.
- **M3 (`nit`) → fixed:** `AnsiStringUtils.WrapLines` XML `<example>` now uses width `6` (`source/timewarp-terminal/widgets/ansi-string-utils.wrap.cs:189`), `TableColumn.MaxWidth` (`table-column.cs:89`) and `Table.RenderNatural()` (`table-widget.cs:203-204`) note `WordWrap`, and `readme.md:348-349` lists `WordWrap = true` in the `Sets` column for `AddTextColumn` and `AddContentColumn` (`readme.md` is 414 lines).

## Issues

### Issue 1 — Severity: bug
- File: tests/table-widget-12-max-lines.cs:1
- Description: Both new Jaribu test runfiles added in commit `be39f0a` (`tests/table-widget-12-max-lines.cs` and `tests/ansi-string-utils-04-split-lines.cs`) begin with `#!/usr/bin/env -S dotnet --` but were committed with file mode `100644` (`-rw-r--r--`) rather than `100755` (`-rwxr-xr-x`). Every other `.cs` test runfile in `tests/` (all 48 of them, including `tests/table-widget-11-word-wrap.cs` from which the `MaxLines` tests were split) has the executable bit set. Missing `+x` on shebang runfiles fails Requirement 6 ("executable Jaribu test runfile ..., executable bit set"), prevents direct execution (`./tests/table-widget-12-max-lines.cs`), and fails the blocking `ganda repo audit` `runfile-executable` check.
- Suggestion: Set the executable bit on both files (`chmod +x tests/ansi-string-utils-04-split-lines.cs tests/table-widget-12-max-lines.cs`) so git records mode `100755`.
- Status: open
