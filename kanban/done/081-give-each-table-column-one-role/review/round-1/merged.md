# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 845d58abf742ac7f62776508d46e8df8333a25e2..c80ef30862c2d273caa4dd26af0165b633ddce49
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 1 | 0 | 0 |
| nit | 2 | 0 | 0 |

## Issues


### M1 — Severity: suggestion — Status: open

- Axis: general
- Location: source/timewarp-terminal/widgets/table-widget.widths.cells.cs:96

Opportunity. This change makes the minimum guard in PlaceRemainderLeft dead code. Trigger (produced): every Fit pass. Only Text columns have grow > 0, and AssignSlot gives them (floor, floor, 1, 1), so minimum equals basis. The assigned width is basis plus a non-negative share, so `width < minimum[slot]` can never be true. The guard served only the removed Grow with Shrink = false case, where the minimum could exceed the basis. Impact: the Design region (lines 7-8, 'The split yields when it would put a column under its minimum') and the comment at line 50 describe a case that no longer exists. Fix: delete the guard and the `minimum` parameter of PlaceRemainderLeft, update the call at table-widget.widths.cs:194, and remove both sentences. Keep the maximum check, which is still reachable. Recurrence: with the parameter gone, the method can no longer express the old case.

### M2 — Severity: nit — Status: open

- Axis: general
- Location: tests/table-widget-12-max-lines.cs:121

Opportunity. Test comments still describe the removed column flags. Trigger (produced): reading these tests after the change. Places: tests/table-widget-12-max-lines.cs:121 ('The AddTextColumn preset (Grow, WordWrap)'), the Purpose region at tests/table-widget-07-grow.cs:7 and the comments at 206, 225 and 234 ('Grow column'), tests/table-widget-08-shrink-drop.cs:167 ('Id is no-shrink'), and tests/table-widget-09-natural-width.cs:21 ('The Grow column'). Impact: they name an API that no longer exists on TableColumn. Fix: say text column and key column instead. File names and test names can stay. Recurrence: none needed beyond this rename.

### M3 — Severity: nit — Status: open

- Axis: general
- Location: source/timewarp-terminal/widgets/table-column.cs:104

Opportunity. The new range checks are not in the public XML docs. Trigger (produced): the ColumnRole and ColumnDrop setters now throw ArgumentOutOfRangeException for an undefined value, and AddOptionalColumn passes that through for `drop`. Its exception doc (table-builder.cs, above AddOptionalColumn) names only maxLines. Impact: raw priorities cast to ColumnDrop used to work and now throw, and the docs do not say so. The MaxLines setter in the same file does document its exception. Fix: add an `<exception cref="ArgumentOutOfRangeException">` line to both properties and extend the one on AddOptionalColumn to cover an undefined `drop`. Recurrence: none needed.

## Reviewer summary

I reviewed commit c80ef30 against the task and the implementer's restatement. The restatement matches the task, so there is no misread to record.

The refactor is correct. Grow, Shrink and DropPriority are gone from TableColumn. ColumnRole (Content, Key, Text) and ColumnDrop replace them, AssignSlot is a switch over role and pass, AddKeyColumn has no minWidth, and AddColumn(string) is kept. I compared the old and new layout values for every role and pass by reading the code, and they match for each combination that still exists.

Three small findings are open:
- M1 (suggestion): a minimum-width guard and its Design text are now dead, because the Grow with Shrink = false case is gone.
- M2 (nit): some test comments still name the removed flags.
- M3 (nit): the new range exceptions are missing from the XML docs.

I ran no build, tests or audit. The recorded results list a clean build, a passing audit and passing runs of all six changed test files. They do not list a full test run, so CI has to cover the wrap, max-lines and layout tests.

Follow-up outside this task: timewarp-ganda's source/ganda-worktree/endpoints/worktree-list-command.cs:78 still sets Grow = true and must change when ganda takes this package version. My search of the local org master checkouts, which matched single lines only, found no caller passing AddKeyColumn a width by position.

## Reviewer detail

fix pass needed for open findings M1, M2, M3
