# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 845d58abf742ac7f62776508d46e8df8333a25e2..c80ef30862c2d273caa4dd26af0165b633ddce49
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: source/timewarp-terminal/widgets/table-widget.widths.cells.cs:96

Opportunity. This change makes the minimum guard in PlaceRemainderLeft dead code. Trigger (produced): every Fit pass. Only Text columns have grow > 0, and AssignSlot gives them (floor, floor, 1, 1), so minimum equals basis. The assigned width is basis plus a non-negative share, so `width < minimum[slot]` can never be true. The guard served only the removed Grow with Shrink = false case, where the minimum could exceed the basis. Impact: the Design region (lines 7-8, 'The split yields when it would put a column under its minimum') and the comment at line 50 describe a case that no longer exists. Fix: delete the guard and the `minimum` parameter of PlaceRemainderLeft, update the call at table-widget.widths.cs:194, and remove both sentences. Keep the maximum check, which is still reachable. Recurrence: with the parameter gone, the method can no longer express the old case.

### M2 — Severity: nit — Status: open

- Location: tests/table-widget-12-max-lines.cs:121

Opportunity. Test comments still describe the removed column flags. Trigger (produced): reading these tests after the change. Places: tests/table-widget-12-max-lines.cs:121 ('The AddTextColumn preset (Grow, WordWrap)'), the Purpose region at tests/table-widget-07-grow.cs:7 and the comments at 206, 225 and 234 ('Grow column'), tests/table-widget-08-shrink-drop.cs:167 ('Id is no-shrink'), and tests/table-widget-09-natural-width.cs:21 ('The Grow column'). Impact: they name an API that no longer exists on TableColumn. Fix: say text column and key column instead. File names and test names can stay. Recurrence: none needed beyond this rename.

### M3 — Severity: nit — Status: open

- Location: source/timewarp-terminal/widgets/table-column.cs:104

Opportunity. The new range checks are not in the public XML docs. Trigger (produced): the ColumnRole and ColumnDrop setters now throw ArgumentOutOfRangeException for an undefined value, and AddOptionalColumn passes that through for `drop`. Its exception doc (table-builder.cs, above AddOptionalColumn) names only maxLines. Impact: raw priorities cast to ColumnDrop used to work and now throw, and the docs do not say so. The MaxLines setter in the same file does document its exception. Fix: add an `<exception cref="ArgumentOutOfRangeException">` line to both properties and extend the one on AddOptionalColumn to cover an undefined `drop`. Recurrence: none needed.

## Reviewer notes

Reviewed the full diff from 845d58a to c80ef30: source, tests, sample, readme, terminal skill and the kitchen record. Compared the old and new AssignSlot values for each role in the Fit, HoldFloors and DropFloors passes, and they match for every combination that still exists. Drop selection keeps highest rank first and rightmost on a tie, and None is never chosen. AddKeyColumn lost minWidth and keeps the one-cell stop. AddColumn(string) still creates a Content column. The deleted even-split test covered only the removed Grow with Shrink = false case, and the related natural-width test was moved to the Key role, so no check was weakened. The readme and skill text agree with the code. The goal restatement matches the task. The recorded results cover the build, the audit and all six changed test files. Conclusion: behavior is correct, with one dead guard left by the change and two small text cleanups open.
