# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 8d5ee8aacbcd75bc17006e96044093541bbeb9f0..6cb45ab550127c9e4bc37d69b622a84c41158568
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
| nit | 0 | 0 | 0 |

## Issues


### M1 — Severity: suggestion — Status: open

- Axis: general
- Location: kanban/in-progress/080-delete-second-names-in-the-widget-api/work.md:28

Opportunity. The recorded results do not cover the whole change. Trigger (produced): How to validate lists ./bin/dev build, seven widget test files and the audit. The change also edits LayoutVisibleColumns and AssignSlot in table-widget.widths.cs, which size every table, and samples/table-widget.cs. No run is recorded for table-widget-05-shrink, 07-grow, 08-shrink-drop, 10-column-roles, 11-word-wrap, 12-max-lines, rendering-01-width-range or the layout suites, and no sample check is recorded. Impact: the record does not show that shrink, drop and layout sizing are unchanged, or that the edited sample compiles. By reading, the solver edit is safe: it only removes the branch that ran when Expand was set. Fix: run ./bin/dev test and ./bin/dev verify-samples, then record both commands and their results under How to validate. No product change is expected. Recurrence: CI already runs verify-samples and test through the dev workflow command, so it remains the backstop.

## Reviewer summary

Reviewed task 080 at 6cb45ab against the card and the implementer restatement. The restatement matches the card, so I recorded no misread.

The code change is correct, and I found no bugs. ToTable(), ToPanel(), ToRule(), Expand and HeaderColor are gone, and nothing in this repo still calls them. BoxChars is replaced by one internal BorderGlyphs record, and all 55 glyphs match the old switches. LineChars is internal. ShowRowSeparators, the color arguments and TruncateMode.Middle are kept as the card asks.

One suggestion is open. M1: the recorded results do not cover the whole change. The change edits the table width solver and a sample. The record has no run of the shrink, grow, drop, column-role, word-wrap, max-lines or layout suites, and no sample check. By reading, the solver edit is safe, because it only removes a branch that ran when Expand was set.

I ran no build, tests, audit or targeted command. No disposition is written to work.md yet, because M1 is open.

Follow-ups outside this task:
- timewarp-nuru's documentation/user/features/widgets.md (lines 416 and 430) still lists HeaderColor and .Expand(). It needs an edit when Nuru takes this version.
- timewarp-software's published package and skill pages for timewarp.terminal also matched my search for the removed names. I did not open them.
- Task 068 is unmerged and edits the same width solver, including Expand behavior, so whichever task lands second will probably have to reconcile it.

## Reviewer detail

fix pass needed for open findings M1
