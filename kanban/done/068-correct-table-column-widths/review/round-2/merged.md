# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: a919feab9549e1fca02dfadf54a872b9353e6df8..9bf4d0da6aae6b0cba4d91911b43ce18973445a1
- Round: 2
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 1 | 0 |
| suggestion | 0 | 1 | 0 |
| nit | 0 | 0 | 1 |

## Issues


### M1 — Severity: bug — Status: fixed

- Axis: general
- Location: source/timewarp-terminal/widgets/table-widget.widths.cs:192

Violation, now fixed. Spare cells were dropped while a growing column could still take them, so three Grow columns capped at 29, 43 and none rendered 64 cells at width 100. DistributeToGrowingColumns now hands the spare cells only to growing columns below their caps, and the fallback passes restore Grow eligibility first. Recurrence: Should_fill_the_row_when_two_columns_have_caps expects 29/31/30, and the seeded sweep asserts a full row when an uncapped Grow column is visible, nothing can drop and the content fits. The Expand half of the finding no longer applies because master removed Table.Expand. Targeted command: dotnet run of a throwaway console probe outside the repo, against the built Release assembly and 2.0.0-beta.10. Reason: to check whether the fallback path underfills or cuts columns. Over 128 and 3000 random samples it found 0 underfilled rows with an uncapped Grow column, and 0 non-growing columns cut when everything fits.

### M2 — Severity: suggestion — Status: fixed

- Axis: general
- Location: kanban/in-progress/068-correct-table-column-widths/work.md:55

Opportunity, now fixed. The recorded results did not cover the solver change. How to validate now records passing runs after the master merge for ./bin/dev build, rendering-01-width-range, table-widget-01 to 12 except the emoji-free gaps none (all eleven files present in the list), layout-10-widgets and the audit. The full suite was not run and is left to CI, as the Notes state.

### M3 — Severity: nit — Status: wontfix

- Axis: general
- Location: source/timewarp-terminal/widgets/table-widget.widths.cs:47

Violation, constructed. A table with no column able to grow can render short of the window while its cells are truncated. Trigger (constructed): randomly generated tables only; no org table with this shape was identified. Example: five non-growing columns with natural widths 20/12/19/23/14 and minimums 11/7/4/1/11, where only the second has Shrink = false. At width 71 they render 11/12/4/1/11, 16 cells short, although the natural row needs 104. Impact: text is cut that could have been shown. The same renders are short in published 2.0.0-beta.10, so this change did not cause it; it cut such rows from 128 to 15 in the same 3000-sample run. Fix, if ever wanted: when a pass returns a short row, give the spare cells to columns still below their natural width before the growing columns. Recurrence: a sweep rule that no row is both short of the terminal and truncated. Found by the same probe as M1. Constructed trigger, recorded once; does not block.

## Reviewer summary

Round 2 reviewed the delta since round 1 at 9bf4d0d: the M1 fix, the wider validation record, and the merge of origin/master 32f0a4b. No findings are open, so the result is Done with accepted exceptions.

M1 is fixed. Spare cells now go only to growing columns below their caps, and the 29/43/none case and the seeded sweep both check it. M2 is fixed. The build, the width sweep, all eleven table suites, layout-10-widgets and the audit are recorded as passing after the merge. The full suite was not run and is left to CI.

The merge is clean. Against master, only the four table source files, the sweep test and this task's work.md differ. Master's BorderGlyphs change and its removal of Table.Expand are both kept.

M3 is new, a nit marked wontfix. A table with no column able to grow can render short of the window while its cells are cut. Published 2.0.0-beta.10 does the same, and I only saw it in randomly generated tables.

I ran no build of the repo, test suite or audit. To check whether the new fallback path cuts or underfills columns, I ran one throwaway probe outside the repo. It compared this worktree's built Release assembly with beta.10 on random tables, and I have removed it. In the larger run (3000 samples), cuts of non-growing columns where everything fits went from 83 in beta.10 to 0. Rows left short although an uncapped column could grow went from 34 to 0. Rows both short and truncated went from 128 to 15, and all 15 also occur in beta.10.

The implementer's restatement matches the card, so no misread was recorded. The review disposition is in work.md under Results, left unstaged for the host.
