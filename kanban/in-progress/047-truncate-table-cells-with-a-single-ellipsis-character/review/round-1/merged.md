# Round 1 — merged findings
**Date:** 2026-12-03
**Sources:** general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 0 | 1 |
| nit | 0 | 0 | 1 |

## Issues

### M1 — Severity: suggestion — Status: wontfix
- File: kanban/in-progress/047-truncate-table-cells-with-a-single-ellipsis-character/task.md (## Results)
- Description: The task's acceptance criteria require `./bin/dev test` to pass. The restatement narrowed this to the edited test files, and `## Results` records only `table-widget-03/05/07`. The floor change touches every shrinking table.
- Suggestion: Record a full `./bin/dev test` run, or rely on CI.
- Source: general
- Disposition notes: wontfix (review oracle). CI runs the full suite and the walk's merge waits for green CI, so the acceptance criterion is still enforced before merge. A read of the unedited table and layout tests found no assertion on the old floor of 4 or on `...`. The narrowed restatement is recorded under `## Learnings` as a misread.

### M2 — Severity: nit — Status: wontfix
- File: source/timewarp-terminal/widgets/table-widget.layout.cs:23
- Description: `TruncationMarkerWidth` / `DefaultMinColumnWidth` re-measure `"…"` on each read.
- Suggestion: Cache them in `static readonly` fields.
- Source: general
- Disposition notes: wontfix (review oracle). Measuring a one-character string a few times per render costs almost nothing, and a fix pass for a nit is not worth a round.

## Duplicates / conflicts

- None (single reviewer).

## Evidence

- No screenshots were listed under `evidence/` for this review; none viewed. Output was checked against the test assertions and the `### How to validate` record.
