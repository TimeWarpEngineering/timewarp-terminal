# Review round 3 — general

Written by the host from review/round-3/verdict.json.

- Scope reviewed: 9f221b5bffda9653799402017a127612cd36ed8c..d37036c6433ae79ea36f16c4ea0dc05ec6cda596
- Round: 3
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: bug — Status: fixed

- Location: source/timewarp-terminal/layout/layout-engine.cs:340

Violation, fixed in round 2. `Render` threw when a Center or FlexEnd column held a child wider than the window. The engine now clamps each child's X at its parent's left edge, so narrower siblings keep their alignment. The layout engine is unchanged since round 2. The merge kept both tests that guard this, Should_render_nested_widgets_at_every_width and Should_keep_narrow_siblings_aligned_when_a_column_overflows, and they pass in CI on the merge commit.

### M2 — Severity: bug — Status: fixed

- Location: source/timewarp-terminal/layout/layout-engine.cs:158

Violation, fixed in round 2. A nested container's natural width ignored a child's explicit Basis. The natural width now uses the fixed width, then Basis, then the measured width, with the minimum width as the floor. The code and its test, Should_respect_basis_in_nested_rows_and_unstretched_columns in tests/layout-05-nesting.cs, are unchanged by the merge, and the test passes in CI on the merge commit.

### M3 — Severity: nit — Status: fixed

- Location: kanban/in-progress/095-correct-layout-sizes/work.md:44

Opportunity, fixed in round 2. The record listed only two test files although the engine change affects every layout. `### How to validate` now lists all ten layout test files and the width-range file. After the merge the implementer reran only the width-range file. CI run 52011522082 covers the rest: all ten layout test classes pass on the merge commit 54050f4.

### M4 — Severity: nit — Status: wontfix

- Location: source/timewarp-terminal/layout/layout-engine.cs:199

Violation, constructed. A nested wrapping row can draw past the container width, because BuildPass2 does not set the width pass 1 gave the nested container. Trigger (constructed): a Row at width 20 holding a nested wrapping Row of three 8-cell texts, then "!", gives a 21-cell line. No org repo was found with this layout. Impact: the line is wider than requested. Fix: record each nested container's pass 1 width and set it in pass 2. Recurrence: assert line width in the seeded range test where the content can fit. Rationale for wontfix: constructed trigger, and BuildPass2 is unchanged by this task. The merge does not affect it. Recorded once; does not block.

### M5 — Severity: nit — Status: wontfix

- Location: source/timewarp-terminal/layout/layout-engine.cs:199

Violation, constructed. `Render` can still throw when a nested wrapping row holds a child wider than its share of the window and has a sibling beside it. Trigger (constructed): a Row at width 4 holding a nested wrapping Row with an 8-cell Shrink(0) text, then "!". No org code was found that nests a wrapping row this way. Impact: a very narrow window can crash such a layout. Fix: carry container widths into pass 2 as for M4, and let a wrapping container be at least as wide as its widest pinned child. Recurrence: add nested wrapping rows to the seeded range test. Rationale for wontfix: constructed trigger, the released 2.0.0-beta.10 throws the same way (checked in round 2), and it is a real overlap, for which the card keeps the exception. The merge does not affect it. Recorded once; does not block.

## Reviewer notes

Reviewed the delta since round 2, c3fe7b4..d37036c: the merge of origin/master at 9f221b5 and the updated work.md. The layout source and the ten layout test files are unchanged since round 2. Compared the resolved tests/rendering-01-width-range.cs with both parents. It holds the four layout tests, the three table tests from task 068 and the shared wrapping test, with no assertion weakened and no conflict marker left. The Design region takes master's wording, which still describes the file. The local Next(int) function in one table test hides the shared Next helper by name, but it uses its own seed, so both sequences stay fixed. Read the merged table width code against WidgetMeasure: layouts still measure tables through Table.MeasureNaturalWidth, which now uses the same visible-column selection as rendering, so the two sides agree. The restated goal now includes the merge instruction from the task's resume note and matches the task; no new misread was found. CI is green on the merge commit with 505 tests passed. No new findings and none open; the disposition stays accepted-exceptions for M4 and M5. The build, tests, audit and hooks were not run in this review.
