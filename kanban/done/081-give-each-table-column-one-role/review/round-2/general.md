# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: c80ef30862c2d273caa4dd26af0165b633ddce49..4c2cfe6f792c2b889b224ad77b3c768b36265b11
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: suggestion — Status: fixed

- Location: source/timewarp-terminal/widgets/table-widget.widths.cells.cs:49

Opportunity. The minimum guard in PlaceRemainderLeft was dead code once the Grow with Shrink = false case was removed. Fixed in 1c90342: the guard, the `minimum` parameter, the Design sentence and the method comment are removed, and the call at table-widget.widths.cs:194 is updated. The reachable maximum check stays. AssignSlot gives Text columns (floor, floor, 1, 1) in the Fit pass, so the assigned width cannot fall below the minimum.

### M2 — Severity: nit — Status: fixed

- Location: tests/table-widget-12-max-lines.cs:121

Opportunity. Test comments described the removed column flags. Fixed in 1c90342: the comments in table-widget-07, 08, 09 and 12 now say text column and key column. A search of comments in source, tests, samples, skills and the readme found no remaining mention of the removed table flags.

### M3 — Severity: nit — Status: fixed

- Location: source/timewarp-terminal/widgets/table-column.cs:104

Opportunity. The new range checks were missing from the public XML docs. Fixed in 1c90342: ColumnRole and ColumnDrop each document ArgumentOutOfRangeException, and the AddOptionalColumn exception doc now covers an undefined `drop`.

### M4 — Severity: nit — Status: wontfix

- Location: tests/table-widget-07-grow.cs:211

Opportunity. The comment reworded in the fix pass says the fixed columns leave the Branch text column 'just enough space for its full content'. Trigger (produced): reading Should_keep_grow_column_natural_width_when_no_remaining_space. At width 100 the chrome takes 10 cells and the other columns take 17 and 20, so Branch gets 53 cells for 21 cells of content. Impact: the comment misdescribes the setup, and the test does not reach the tight case its name describes. Fix: render at width 68, where Branch gets exactly 21 cells, or say the column has spare space. Recurrence: none needed. Wontfix rationale: the replaced comment was also wrong ('no room for grow column to expand'), the gap between the test name and its width predates this task, the assertion is correct, and changing the test's width is outside what the card names.

## Reviewer notes

Reviewed the delta since round 1: commit 1c90342 (three source files plus table-widget-07, 08, 09 and 12 tests) and the updated work.md record. Read both width-layout files in full to confirm that removing the minimum guard cannot change a width: only Text columns grow in the Fit pass, and their basis equals their minimum. The minimum array is still used by the Flexbox pass, so nothing is left unused. Test edits are comments only, so no check was weakened. The XML docs match the setters. The goal restatement still matches the task, so there is no misread to record. The recorded results cover the fix with a clean build, a passing audit and the four edited test files. A read-only trial merge with master had no conflicts. Conclusion: M1, M2 and M3 are fixed. One inaccurate test comment (M4) is recorded as wontfix.
