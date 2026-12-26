# Review round 3 — merged

Written by the host from review/round-3/verdict.json.

- Scope reviewed: 9f221b5bffda9653799402017a127612cd36ed8c..d37036c6433ae79ea36f16c4ea0dc05ec6cda596
- Round: 3
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 2 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 1 | 2 |

## Issues


### M1 — Severity: bug — Status: fixed

- Axis: general
- Location: source/timewarp-terminal/layout/layout-engine.cs:340

Violation, fixed in round 2. `Render` threw when a Center or FlexEnd column held a child wider than the window. The engine now clamps each child's X at its parent's left edge, so narrower siblings keep their alignment. The layout engine is unchanged since round 2. The merge kept both tests that guard this, Should_render_nested_widgets_at_every_width and Should_keep_narrow_siblings_aligned_when_a_column_overflows, and they pass in CI on the merge commit.

### M2 — Severity: bug — Status: fixed

- Axis: general
- Location: source/timewarp-terminal/layout/layout-engine.cs:158

Violation, fixed in round 2. A nested container's natural width ignored a child's explicit Basis. The natural width now uses the fixed width, then Basis, then the measured width, with the minimum width as the floor. The code and its test, Should_respect_basis_in_nested_rows_and_unstretched_columns in tests/layout-05-nesting.cs, are unchanged by the merge, and the test passes in CI on the merge commit.

### M3 — Severity: nit — Status: fixed

- Axis: general
- Location: kanban/in-progress/095-correct-layout-sizes/work.md:44

Opportunity, fixed in round 2. The record listed only two test files although the engine change affects every layout. `### How to validate` now lists all ten layout test files and the width-range file. After the merge the implementer reran only the width-range file. CI run 52011522082 covers the rest: all ten layout test classes pass on the merge commit 54050f4.

### M4 — Severity: nit — Status: wontfix

- Axis: general
- Location: source/timewarp-terminal/layout/layout-engine.cs:199

Violation, constructed. A nested wrapping row can draw past the container width, because BuildPass2 does not set the width pass 1 gave the nested container. Trigger (constructed): a Row at width 20 holding a nested wrapping Row of three 8-cell texts, then "!", gives a 21-cell line. No org repo was found with this layout. Impact: the line is wider than requested. Fix: record each nested container's pass 1 width and set it in pass 2. Recurrence: assert line width in the seeded range test where the content can fit. Rationale for wontfix: constructed trigger, and BuildPass2 is unchanged by this task. The merge does not affect it. Recorded once; does not block.

### M5 — Severity: nit — Status: wontfix

- Axis: general
- Location: source/timewarp-terminal/layout/layout-engine.cs:199

Violation, constructed. `Render` can still throw when a nested wrapping row holds a child wider than its share of the window and has a sibling beside it. Trigger (constructed): a Row at width 4 holding a nested wrapping Row with an 8-cell Shrink(0) text, then "!". No org code was found that nests a wrapping row this way. Impact: a very narrow window can crash such a layout. Fix: carry container widths into pass 2 as for M4, and let a wrapping container be at least as wide as its widest pinned child. Recurrence: add nested wrapping rows to the seeded range test. Rationale for wontfix: constructed trigger, the released 2.0.0-beta.10 throws the same way (checked in round 2), and it is a real overlap, for which the card keeps the exception. The merge does not affect it. Recorded once; does not block.

## Reviewer summary

Round 3 passes: no new findings and none open. This round reviewed c3fe7b4..d37036c, which is the merge of origin/master (54050f4) into the task branch plus task notes.

- The merge is clean. The only product and test files that differ from the merged master are the layout engine, `tests/layout-05-nesting.cs` and `tests/rendering-01-width-range.cs`. The first two are unchanged since round 2.
- The conflicting file, `tests/rendering-01-width-range.cs`, keeps both sides: four layout tests from this task, three table tests from task 068, and the shared wrapping test. No assertion was dropped or loosened.
- I read the new table width code from master against the way layouts measure tables. Both still use the same measurement, so tables inside layouts are sized consistently.
- M1, M2 and M3 stay fixed. M4 and M5 stay wontfix.

CI passed on the merge commit 54050f4 (PR #98, https://github.com/TimeWarpEngineering/timewarp-terminal/actions/runs/52011522082). It passed 505 tests, including all ten layout test classes and all eight width-range tests. This matters because the implementer reran only the width-range file after the merge. The reviewed commit d37036c adds only a `work.md` change on top of that, and CI has not run on it.

I did not run the build, tests, audit or hooks myself.

When last checked, GitHub showed PR #98 as conflicting, because its pushed head (54050f4) lacks the latest task notes. A local trial merge of d37036c with the locally known origin/master (8a9cb27) had no conflicts, so pushing the branch should clear it.

Follow-up: one new card could cover M4 and M5, which both involve nested wrapping rows. I updated the review disposition in `work.md` to three rounds and left it unstaged.
