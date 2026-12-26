# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 5ba0f6725b69e974e7455c6ac01aff5d2b502242..c3fe7b4ecfd1a49f63afe472507cb607d3380799
- Round: 2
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

Violation, now fixed. `Render` threw when a Center or FlexEnd column held a child wider than the window, because the child got a negative X. The engine now clamps each child's X at its parent's left edge, per child, so narrower siblings keep their alignment. The Design region states the column rule, and the canvas still throws on real overlaps. Recurrence: Should_render_nested_widgets_at_every_width covers panels, tables, text and a nested row for every direction, alignment and justification at widths 1 to 48. Should_keep_narrow_siblings_aligned_when_a_column_overflows checks the positions. Targeted command: `dotnet run --file /tmp/layout-probe2-8c9A/probe.cs`, a scratch runfile run to check whether columns still throw. All round 1 cases render, and 12,000 random nested layouts without wrapping gave 0 throws.

### M2 — Severity: bug — Status: fixed

- Axis: general
- Location: source/timewarp-terminal/layout/layout-engine.cs:158

Violation, now fixed. A nested container's natural width ignored a child's explicit Basis, so a 20-cell item shrank to 3 cells. The natural width now uses `fixedWidth ?? Basis ?? natural width`, with the minimum width as the floor. The scratch probe shows Basis(20) in a nested row giving 20 cells with the next item at X=20, and Basis(10) in an unstretched column giving 10 cells. Recurrence: Should_respect_basis_in_nested_rows_and_unstretched_columns covers both cases, plus the cap at the available width.

### M3 — Severity: nit — Status: fixed

- Axis: general
- Location: kanban/in-progress/095-correct-layout-sizes/work.md:36

Opportunity, now fixed. The record listed only two test files although the engine change affects every layout. `### How to validate` now records passing runs of tests/layout-01 through layout-10 and tests/rendering-01-width-range.cs, plus the build and the audit. The recorded counts for layout-05 (3) and rendering-01 (5) match the test methods in those files.

### M4 — Severity: nit — Status: wontfix

- Axis: general
- Location: source/timewarp-terminal/layout/layout-engine.cs:199

Violation, constructed. A nested wrapping row can draw past the container width, because BuildPass2 does not set the width pass 1 gave the nested container. Trigger (constructed): a Row at width 20 holding a nested wrapping Row of three 8-cell texts, then "!". The line is still 21 cells wide. No org repo was found with this layout. Impact: the line is wider than requested. Fix: record each nested container's pass 1 width and set it in pass 2. Recurrence: assert line width in the seeded range test where the content can fit. Rationale for wontfix: constructed trigger, and BuildPass2 is unchanged by this task. Recorded once; does not block.

### M5 — Severity: nit — Status: wontfix

- Axis: general
- Location: source/timewarp-terminal/layout/layout-engine.cs:199

Violation, constructed. `Render` still throws when a nested wrapping row holds a child wider than its share of the window and has a sibling beside it. Trigger (constructed): a Row at width 4 holding a nested wrapping Row with an 8-cell Shrink(0) text, then "!", gives "Layout leaf at X=4 overlaps previous content ending at cursor=8". Two small panels in the nested wrapping row beside a text also throw at width 4. The same nested row without wrapping renders. A search of .cs files in the org's master worktrees found Wrap used in this package only by tests/layout-04-wrap.cs, which wraps the root row and not a nested one. Impact: a very narrow window can crash such a layout. Likely cause, inferred from the code: the wrapping container is held to the available width in pass 2 while its child keeps its wider pass 1 width, so the sibling is placed inside the child. Fix: carry container widths into pass 2 as for M4, and let a wrapping container be at least as wide as its widest pinned child. Recurrence: add nested wrapping rows to the seeded range test. Rationale for wontfix: constructed trigger, not a regression, and a real overlap, for which the card says to keep the exception. Recorded once; does not block. Targeted commands: the scratch probe above with its wrap option (23 throws in 12,000 random layouts), and two scratch runfiles, /tmp/layout-min-new-*/new.cs on this branch and /tmp/layout-min-old-*/old.cs on the released TimeWarp.Terminal.Layout 2.0.0-beta.10, run to check whether this is a regression. Both reduced cases throw identically on both versions.

## Reviewer summary

Round 2 passes with no open findings. I reviewed the fix pass (6655151..c3fe7b4: the layout engine, two test files and the task notes).

- M1 is fixed. A centered or end-aligned column no longer makes `Render` throw when a child is too wide. The child starts at the left edge and narrower siblings keep their alignment.
- M2 is fixed. An explicit `Basis` is honored again in nested rows and unstretched columns (20 cells and 10 cells in the round 1 cases).
- M3 is fixed. work.md now records a passing run of all ten layout test files plus the width-range test.
- M4 stays wontfix: a nested wrapping row can draw past the requested width.
- M5 is new, a nit recorded as wontfix. `Render` can still throw when a nested wrapping row holds content wider than its share of a narrow window and has a sibling beside it. This is not a regression: two reduced cases throw the same way in the released 2.0.0-beta.10 package. I found no org code that nests a wrapping row this way, and the card keeps the exception for real overlaps.

To check M1, I ran a scratch program from /tmp: 12,000 random nested layouts without wrapping gave 0 throws. Another 12,000 with wrapping allowed gave 23 throws; the eight shortest, which are the ones I looked at, all contain a nested wrapping row. A second scratch program compared the reduced cases on this branch and on beta.10.

I did not run the build, the test suite, the audit or the hooks; those results come from the implementer's record. I found no pull request or CI run for this branch, so there is no CI result to cite.

Follow-up: M4 and M5 both involve nested wrapping rows, whose first-pass width is not carried into the second pass. One new card could cover both. I added the review disposition to work.md and left it unstaged.
