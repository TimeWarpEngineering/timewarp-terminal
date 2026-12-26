# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: c80ef30862c2d273caa4dd26af0165b633ddce49..4c2cfe6f792c2b889b224ad77b3c768b36265b11
- Round: 2
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 1 | 0 |
| nit | 0 | 2 | 1 |

## Issues


### M1 — Severity: suggestion — Status: fixed

- Axis: general
- Location: source/timewarp-terminal/widgets/table-widget.widths.cells.cs:49

Opportunity. The minimum guard in PlaceRemainderLeft was dead code once the Grow with Shrink = false case was removed. Fixed in 1c90342: the guard, the `minimum` parameter, the Design sentence and the method comment are removed, and the call at table-widget.widths.cs:194 is updated. The reachable maximum check stays. AssignSlot gives Text columns (floor, floor, 1, 1) in the Fit pass, so the assigned width cannot fall below the minimum.

### M2 — Severity: nit — Status: fixed

- Axis: general
- Location: tests/table-widget-12-max-lines.cs:121

Opportunity. Test comments described the removed column flags. Fixed in 1c90342: the comments in table-widget-07, 08, 09 and 12 now say text column and key column. A search of comments in source, tests, samples, skills and the readme found no remaining mention of the removed table flags.

### M3 — Severity: nit — Status: fixed

- Axis: general
- Location: source/timewarp-terminal/widgets/table-column.cs:104

Opportunity. The new range checks were missing from the public XML docs. Fixed in 1c90342: ColumnRole and ColumnDrop each document ArgumentOutOfRangeException, and the AddOptionalColumn exception doc now covers an undefined `drop`.

### M4 — Severity: nit — Status: wontfix

- Axis: general
- Location: tests/table-widget-07-grow.cs:211

Opportunity. The comment reworded in the fix pass says the fixed columns leave the Branch text column 'just enough space for its full content'. Trigger (produced): reading Should_keep_grow_column_natural_width_when_no_remaining_space. At width 100 the chrome takes 10 cells and the other columns take 17 and 20, so Branch gets 53 cells for 21 cells of content. Impact: the comment misdescribes the setup, and the test does not reach the tight case its name describes. Fix: render at width 68, where Branch gets exactly 21 cells, or say the column has spare space. Recurrence: none needed. Wontfix rationale: the replaced comment was also wrong ('no room for grow column to expand'), the gap between the test name and its width predates this task, the assertion is correct, and changing the test's width is outside what the card names.

## Reviewer summary

I reviewed the round 1 fix delta (commit 1c90342) at branch tip 4c2cfe6. All three earlier findings are fixed, and no finding is open.

- M1: the dead minimum check, its parameter and both stale comments are gone. The maximum check stays. Reading the code confirms that text columns are the only ones that grow in that pass, and their minimum equals their starting width, so layout behavior does not change.
- M2: the test comments now say text column and key column. The only test edits in the fix are comments; no assertion or input changed.
- M3: the ColumnRole, ColumnDrop and AddOptionalColumn docs now describe the range exception.

I found one new nit, M4, and marked it wontfix. A reworded comment in tests/table-widget-07-grow.cs says the Branch column gets just enough space, but it gets 53 cells for 21 cells of content. The comment it replaced was also wrong. The test does not exercise the tight case its name describes, and that was true before this task.

I ran no build, tests or audit. The implementer recorded a clean build, a passing audit and passing runs of the four test files edited in the fix. No full test run is recorded, so CI has to cover the rest. The branch is 12 commits behind master; a read-only trial merge had no conflicts, but I did not compile the merged result.

I added the review disposition (accepted-exceptions) to Results in work.md and left it unstaged for the host. Follow-up outside this task, carried from round 1: timewarp-ganda's worktree-list-command.cs:78 sets Grow = true and must change when ganda takes this package version.
