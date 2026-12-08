# Review framework — task 054

**Date:** 2026-12-08
**Host task:** `kanban/in-progress/054-add-multi-line-word-wrapping-and-max-lines-to-table-columns/`
**Diff scope:** `master...HEAD` (`task/054-add-multi-line-word-wrapping-and-max-lines-to`, 13 files, +913 / -153, 1066 lines changed)
**Plan / brief:** Add `TableColumn.WordWrap` and `TableColumn.MaxLines`, extend `TableBuilder` role presets (`AddTextColumn` / `AddContentColumn` default `wordWrap: true`), extract shared `AnsiStringUtils.SplitLines` / `WrapLines` reused by `Table`, `Panel`, and `WidgetMeasure.RenderText`, unify multi-line row rendering in `table-widget.layout.cs`, update `MeasureNaturalWidths()` and deduplicate `WidgetMeasure.GetTableNaturalWidth`, add `tests/table-widget-11-word-wrap.cs`, update affected tests and docs.
**Effort:** 3 (general)
**Reviewer roster:** general
**Session IDs:** `e75b1af7-2069-4995-a9d9-758043696d50` (round 1 — general), `cfa41dbd-e115-420a-a4bd-5ea692e34f06` (round 2 — general), `40222288-ee0b-4561-b32f-308fd8fa3a2d` (round 3 — general)

## Budget (by-diff)

- Lines changed: 87
- Effort: 1
- TCB hits: none
- Roster axes: general
- Turn cap: 80 (--max-turns; cursor uncapped)

## Ground rules

- Reviewers are read-only on product code; they write only under `review/round-N/`
- Severity: bug | suggestion | nit — Status starts as open
- Do not invent issues to fill space; zero issues is a valid outcome
- Address the diff and surrounding call sites; re-verify falsifiable claims by reading the diff and the kitchen `## Results` and `### How to validate` record
- Do not re-run a full build, a full test run, an audit, or the hooks; those belong to the implementer's recorded results, the host audit node, and CI
- Exception: one targeted command may check one suspected bug; the finding names the command and the reason. A full build, full test run, or audit is never that command
- A missing or thin recorded result is a finding, not a reason to run the gates
- Prior rounds are immutable; new work goes in `round-(N+1)/`
