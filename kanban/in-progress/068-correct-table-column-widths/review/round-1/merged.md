# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 070d67708a0232bd4d0e233840a0fac95690873e..a919feab9549e1fca02dfadf54a872b9353e6df8
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 1 | 0 | 0 |
| suggestion | 1 | 0 | 0 |
| nit | 0 | 0 | 0 |

## Issues


### M1 — Severity: bug — Status: open

- Axis: general
- Location: source/timewarp-terminal/widgets/table-widget.widths.cs:205

Violation. Spare cells are dropped while a growing column can still take them, so the table no longer fills the window. The card asks to give spare cells only to columns that grow; here they go to no column. Trigger (produced): the committed sweep in tests/rendering-01-width-range.cs (seed 68) already generates such tables. Replaying its generator gave 16 underfilled renders with an uncapped growing column and no droppable column, in samples 13, 28, 96, 97 and 123; the first is sample 13 at width 50, which renders 49. Clearest case: three Grow columns with MaxWidth 29, 43 and none, one-cell content, square border, Render(100). This branch gives 64 cells with columns 18/18/18; published 2.0.0-beta.10, which still has AddSpareCells, gives 100 cells with 29/31/30. Over 1560 cap pairs at width 100, 169 Grow tables and 196 Expand tables underfill (worst 36 and 39 cells short); beta.10 underfills none. No application table with this combination was found in the org repos. Impact: a Grow or Expand table can render far narrower than the terminal with every column below its cap. The card's premise that AddSpareCells is reached only when no Grow column can take more is false, because one RunFlexPass can return a short row when several columns have caps. Fix: after RunFlexPass in the Fit pass, hand the remaining cells only to slots with grow[slot] > 0 that are below their maximum, left to right, before PlaceRemainderLeft. Fixed columns then stay at natural width, and the table stays narrow only when every growing column is capped. Recurrence: in the seeded sweep, assert that a rendered line equals the terminal width when no column can drop, the natural content fits, and a visible growing column (Grow, or Expand on a bordered table with no Grow column) has no cap. Add the 29/43/none case for both Grow and Expand. Targeted command used: dotnet run of a throwaway console probe outside the repo, in a few variants, referencing the built Debug assembly and beta.10. Reason: to test the card's by-reading claim about AddSpareCells.

### M2 — Severity: suggestion — Status: open

- Axis: general
- Location: kanban/in-progress/068-correct-table-column-widths/work.md:43

Opportunity. The recorded results do not cover the change. Trigger (produced): Results lists ./bin/dev build, the single file tests/rendering-01-width-range.cs, and the audit. The change rewrites the solver and row renderer behind every table, and Table.MeasureNaturalWidth, which TimeWarp.Terminal.Layout uses. No run is recorded for the existing table suites (table-widget-04-expand, 08-shrink-drop, 09-natural-width, 10-column-roles, 11-word-wrap) or the layout tests. Impact: the record does not show that existing expand, shrink, drop and natural-width behavior still holds. Fix: after fixing M1, run ./bin/dev test and record the command and result under How to validate. Recurrence: the host audit node and CI remain the backstop.

## Reviewer summary

Reviewed task 068 at a919fea against the card and the implementer restatement. The restatement matches the card, so no misread was recorded.

Most of the change is correct. Hidden headers no longer set widths, empty columns cost nothing, and measuring and drawing share one VisibleColumn list. The second Flexbox pass is gone. Keeping TrimToContainer is allowed by the card, because the implementer's probe entered it at width 13.

Two findings are open.

M1 (bug): deleting AddSpareCells outright loses cells that growing columns should receive. The card said that call is reached only when no Grow column can take more. That is false. With three Grow columns capped at 29, 43 and none, a 100-cell render is now 64 cells wide with columns 18/18/18. The published 2.0.0-beta.10, which still has AddSpareCells, gives 100 cells with 29/31/30. Expand tables break the same way. The new sweep generates underfilled tables of this kind but never checks for them.

M2 (suggestion): the recorded results show only one test file run, not the table and layout suites this solver change reaches.

I ran no build, full test run or audit. To check M1, I ran a small throwaway console probe outside the repo, in a few variants. It compared this worktree's built Debug assembly with the published beta.10, and I have since removed it. My search of org repos found no application table with the failing combination. Current org tables with a single Grow column were not shown to be affected.

No disposition is written to work.md yet, because findings are still open.

## Reviewer detail

fix pass needed for open findings M1, M2
