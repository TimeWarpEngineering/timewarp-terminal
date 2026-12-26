# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 472e67225c8449961e59782a26069fd503d2a600..5ba0f6725b69e974e7455c6ac01aff5d2b502242
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: bug — Status: open

- Location: source/timewarp-terminal/layout/layout-engine.cs:327

Violation. `Render` still throws on overflow in a column. The left-edge shift runs only for Row and RowReverse, so a column with AlignItems Center or FlexEnd gives a too-wide child a negative X, and the canvas reports an overlap that does not exist. Trigger: ordinary API calls in a narrow window. Reproduced: column Center with a bordered panel at width 3 (X=-1); column FlexEnd with Width(20) text at width 10 (X=-10); column Center with a titled rule at width 12 (X=-2); column Center holding a nested row of two Shrink(0) 6-cell texts at width 8 (X=-2). All throw InvalidOperationException. No org repo is known to use such a column, but this stays a bug because the card explicitly requires the seeded test to show that `Render` never throws. Impact: the window size decides whether the program crashes, which is the defect RR-layout-02 describes. Fix: in a column, clamp each child's own negative Left to 0, per child and not per line, so that narrower siblings keep their alignment. Extend the overflow rule in the Design region to columns and keep the canvas exception for real overlaps. Recurrence: the new range test renders only single rows of two Shrink(0) texts. Make it build seeded layouts with tables, panels, text, nesting, every direction, and the AlignItems and JustifyContent values, as RR-x-02 asks, and assert that Render does not throw at each width. Targeted command: `dotnet run --file /tmp/layout-probe-*/probe.cs`, a scratch runfile outside the repo, run to check whether columns still throw. Of 6,000 random layouts of text and panels at widths 1 to 80, 98 threw, all containing a Center or FlexEnd column.

### M2 — Severity: bug — Status: open

- Location: source/timewarp-terminal/layout/layout-engine.cs:156

Violation, and a regression from this change. The natural width of a container ignores a child's explicit Basis. `childWidth = Math.Max(minWidth, fixedWidth ?? childWidth)` uses the text width, and that sum is now forced as the nested container's basis, so the item shrinks back to its text. Trigger: a Row holding a nested Row with Item(Basis(20), "abc"), followed by "!", at width 40. The item is 3 cells wide here and 20 cells wide in the released 2.0.0-beta.10. The same omission leaves Basis ignored in an unstretched column: AlignItems(FlexStart) with Basis(10) and "abc" gives 3 cells. That is one of the cases reproduced under RR-layout-01, where the review says the documented "Basis width in cells" does not hold. Impact: a requested width is silently lost. Fix: use `Math.Max(minWidth, fixedWidth ?? layoutChild.Flex.Basis ?? childWidth)`; that value already feeds both the parent's natural width and the unstretched column width. Recurrence: add both cases to tests/layout-05-nesting.cs. Targeted command: `dotnet run --file /tmp/layout-old-*/old.cs`, a scratch runfile on the released TimeWarp.Terminal.Layout package, run to check whether this is a regression.

### M3 — Severity: nit — Status: open

- Location: kanban/in-progress/095-correct-layout-sizes/work.md

Opportunity. The recorded validation does not cover the change. Every layout goes through BuildPass1 and CollectAbsoluteLeavesCore, but `### How to validate` lists only tests/layout-05-nesting.cs and tests/rendering-01-width-range.cs. Nothing records a run of the other layout tests (layout-01 to layout-04 and layout-06 to layout-10), which guard grow, wrap, rounding, minimum width and widgets. Trigger: a sizing regression in one of those areas would not show in the record. Impact: a reader cannot tell whether existing layout behavior was checked. Fix: after fixing M1 and M2, run the whole layout test set or `./bin/dev test` and record the result.

### M4 — Severity: nit — Status: wontfix

- Location: source/timewarp-terminal/layout/layout-engine.cs:197

Violation, constructed. A nested wrapping row can draw past the container width. BuildPass2 pins leaf widths but not the width pass 1 gave a nested container, so the container is sized again from its content. Trigger (constructed): a Row at width 20 holding a nested wrapping Row of three 8-cell texts, then "!". The "!" lands at X=20 and the line is 21 cells wide. No org repo has this layout. Impact: the line is one cell too wide, although `Layout.Render` promises lines sized to the width. This is a likely cause of the 70 over-wide layouts that RR-layout-02 left open; that link is inferred, not measured. Fix: record each nested container's pass 1 width and set it in pass 2. Recurrence: assert line width in the seeded range test where the content can fit. Rationale for wontfix: constructed trigger, BuildPass2 is unchanged by this diff, and the card makes looking for this cause optional. Recorded once; does not block.

## Reviewer notes

Reviewed the engine diff, the canvas, widget measurement, the builder API, both changed test files, the layout sample, the readme and skill text on layout, the task card, the implementer's restatement and results, and the original layout review from task 065. Bottom-up natural widths are correct for text, fixed widths, minimum widths and gaps, and nested columns are readable again. The shift per flex line keeps order and gaps for rows and keeps lines of different heights aligned. Two defects remain. The overflow rule stops at rows, so centered and end-aligned columns still crash in a narrow window (M1). Natural width leaves out an explicit Basis, which regresses nested rows from the released package (M2). The seeded test is narrower than the card asked for, which is why M1 was missed; that is recorded as a misread in work.md. The validation record is thin for a change to shared sizing code (M3). An over-wide nested wrapping row that predates the change is recorded as wontfix (M4). No dependency edges changed, and no existing assertion was weakened.
