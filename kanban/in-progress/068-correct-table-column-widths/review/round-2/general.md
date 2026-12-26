# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: a919feab9549e1fca02dfadf54a872b9353e6df8..9bf4d0da6aae6b0cba4d91911b43ce18973445a1
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: bug — Status: fixed

- Location: source/timewarp-terminal/widgets/table-widget.widths.cs:192

Violation, now fixed. Spare cells were dropped while a growing column could still take them, so three Grow columns capped at 29, 43 and none rendered 64 cells at width 100. DistributeToGrowingColumns now hands the spare cells only to growing columns below their caps, and the fallback passes restore Grow eligibility first. Recurrence: Should_fill_the_row_when_two_columns_have_caps expects 29/31/30, and the seeded sweep asserts a full row when an uncapped Grow column is visible, nothing can drop and the content fits. The Expand half of the finding no longer applies because master removed Table.Expand. Targeted command: dotnet run of a throwaway console probe outside the repo, against the built Release assembly and 2.0.0-beta.10. Reason: to check whether the fallback path underfills or cuts columns. Over 128 and 3000 random samples it found 0 underfilled rows with an uncapped Grow column, and 0 non-growing columns cut when everything fits.

### M2 — Severity: suggestion — Status: fixed

- Location: kanban/in-progress/068-correct-table-column-widths/work.md:55

Opportunity, now fixed. The recorded results did not cover the solver change. How to validate now records passing runs after the master merge for ./bin/dev build, rendering-01-width-range, table-widget-01 to 12 except the emoji-free gaps none (all eleven files present in the list), layout-10-widgets and the audit. The full suite was not run and is left to CI, as the Notes state.

### M3 — Severity: nit — Status: wontfix

- Location: source/timewarp-terminal/widgets/table-widget.widths.cs:47

Violation, constructed. A table with no column able to grow can render short of the window while its cells are truncated. Trigger (constructed): randomly generated tables only; no org table with this shape was identified. Example: five non-growing columns with natural widths 20/12/19/23/14 and minimums 11/7/4/1/11, where only the second has Shrink = false. At width 71 they render 11/12/4/1/11, 16 cells short, although the natural row needs 104. Impact: text is cut that could have been shown. The same renders are short in published 2.0.0-beta.10, so this change did not cause it; it cut such rows from 128 to 15 in the same 3000-sample run. Fix, if ever wanted: when a pass returns a short row, give the spare cells to columns still below their natural width before the growing columns. Recurrence: a sweep rule that no row is both short of the terminal and truncated. Found by the same probe as M1. Constructed trigger, recorded once; does not block.

## Reviewer notes

Reviewed the fix delta for M1 and M2, the merge of origin/master 32f0a4b, and the resulting difference from master, against the card, the restatement and the recorded results.

M1: the replacement helper only touches growing columns below their caps, so fixed columns keep their natural width and RR-widgets-01 stays fixed. It stops when every growing column is capped. The spec correction in work.md explains why the card's by-reading claim was wrong. A probe on random tables found no underfilled row with an uncapped growing column, and no non-growing column cut when everything fits.

Merge: only the four table source files, the sweep test and work.md differ from master. BorderGlyphs is used with the shared visible-column list, and no use of Table.Expand remains in source, tests or samples. Dropping the Expand cases from the tests follows master's removal of that property and does not weaken a check.

The one-cell floor in ShrinkFloor is safe because every selected column has a natural width of at least one. The layout code still measures tables through MeasureNaturalWidth.

M2: the record now covers the table suites and the layout widget test after the merge. The full suite is left to CI.

One new nit, M3, is recorded as wontfix: it needs a constructed table and already exists in the published beta.10. The restatement matches the card, so there is no misread.
