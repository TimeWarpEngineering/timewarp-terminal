# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 5ba0f6725b69e974e7455c6ac01aff5d2b502242..c3fe7b4ecfd1a49f63afe472507cb607d3380799
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: bug — Status: fixed

- Location: source/timewarp-terminal/layout/layout-engine.cs:340

Violation, now fixed. `Render` threw when a Center or FlexEnd column held a child wider than the window, because the child got a negative X. The engine now clamps each child's X at its parent's left edge, per child, so narrower siblings keep their alignment. The Design region states the column rule, and the canvas still throws on real overlaps. Recurrence: Should_render_nested_widgets_at_every_width covers panels, tables, text and a nested row for every direction, alignment and justification at widths 1 to 48. Should_keep_narrow_siblings_aligned_when_a_column_overflows checks the positions. Targeted command: `dotnet run --file /tmp/layout-probe2-8c9A/probe.cs`, a scratch runfile run to check whether columns still throw. All round 1 cases render, and 12,000 random nested layouts without wrapping gave 0 throws.

### M2 — Severity: bug — Status: fixed

- Location: source/timewarp-terminal/layout/layout-engine.cs:158

Violation, now fixed. A nested container's natural width ignored a child's explicit Basis, so a 20-cell item shrank to 3 cells. The natural width now uses `fixedWidth ?? Basis ?? natural width`, with the minimum width as the floor. The scratch probe shows Basis(20) in a nested row giving 20 cells with the next item at X=20, and Basis(10) in an unstretched column giving 10 cells. Recurrence: Should_respect_basis_in_nested_rows_and_unstretched_columns covers both cases, plus the cap at the available width.

### M3 — Severity: nit — Status: fixed

- Location: kanban/in-progress/095-correct-layout-sizes/work.md:36

Opportunity, now fixed. The record listed only two test files although the engine change affects every layout. `### How to validate` now records passing runs of tests/layout-01 through layout-10 and tests/rendering-01-width-range.cs, plus the build and the audit. The recorded counts for layout-05 (3) and rendering-01 (5) match the test methods in those files.

### M4 — Severity: nit — Status: wontfix

- Location: source/timewarp-terminal/layout/layout-engine.cs:199

Violation, constructed. A nested wrapping row can draw past the container width, because BuildPass2 does not set the width pass 1 gave the nested container. Trigger (constructed): a Row at width 20 holding a nested wrapping Row of three 8-cell texts, then "!". The line is still 21 cells wide. No org repo was found with this layout. Impact: the line is wider than requested. Fix: record each nested container's pass 1 width and set it in pass 2. Recurrence: assert line width in the seeded range test where the content can fit. Rationale for wontfix: constructed trigger, and BuildPass2 is unchanged by this task. Recorded once; does not block.

### M5 — Severity: nit — Status: wontfix

- Location: source/timewarp-terminal/layout/layout-engine.cs:199

Violation, constructed. `Render` still throws when a nested wrapping row holds a child wider than its share of the window and has a sibling beside it. Trigger (constructed): a Row at width 4 holding a nested wrapping Row with an 8-cell Shrink(0) text, then "!", gives "Layout leaf at X=4 overlaps previous content ending at cursor=8". Two small panels in the nested wrapping row beside a text also throw at width 4. The same nested row without wrapping renders. A search of .cs files in the org's master worktrees found Wrap used in this package only by tests/layout-04-wrap.cs, which wraps the root row and not a nested one. Impact: a very narrow window can crash such a layout. Likely cause, inferred from the code: the wrapping container is held to the available width in pass 2 while its child keeps its wider pass 1 width, so the sibling is placed inside the child. Fix: carry container widths into pass 2 as for M4, and let a wrapping container be at least as wide as its widest pinned child. Recurrence: add nested wrapping rows to the seeded range test. Rationale for wontfix: constructed trigger, not a regression, and a real overlap, for which the card says to keep the exception. Recorded once; does not block. Targeted commands: the scratch probe above with its wrap option (23 throws in 12,000 random layouts), and two scratch runfiles, /tmp/layout-min-new-*/new.cs on this branch and /tmp/layout-min-old-*/old.cs on the released TimeWarp.Terminal.Layout 2.0.0-beta.10, run to check whether this is a regression. Both reduced cases throw identically on both versions.

## Reviewer notes

Reviewed the fix delta 6655151..c3fe7b4 against the original task, the implementer's restated goal and findings M1 to M4. Read the whole layout engine, the canvas overlap check, the new tests and the updated work.md. M1, M2 and M3 are fixed. The per-child clamp keeps row spacing intact, because an overflowing row is still shifted as a whole line before the clamp applies. The Basis change feeds both the parent's natural width and the unstretched column width. The Design region records the column rule, as the card asks. The range test now builds tables, panels and nested layouts, which closes the gap behind the misread recorded in round 1, and the restated goal now names them. No new misread was found. A scratch fuzz run found no throws without wrapping. With wrapping allowed it found a rare throw in nested wrapping rows, recorded as M5: a constructed trigger that the released beta.10 package shares. No open findings remain; the disposition is accepted-exceptions for M4 and M5. The build, test suite, audit and hooks were not run in this review, and no pull request or CI run was found for the branch.
