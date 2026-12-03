# Round 1 — merged findings
**Date:** 2026-12-03
**Sources:** general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 2 | 1 |
| suggestion | 0 | 2 | 0 |
| nit | 0 | 1 | 0 |

## Issues

### M1 — Severity: bug — Status: fixed
- File: source/timewarp-terminal/widgets/table-widget.widths.cs:198
- Description: Tables with more than one Grow column no longer render as before even when they fit. Grow columns now get their natural width plus an equal share of the free space. Before, each got its floor plus an equal share. For two Grow columns ("a" and 30 "b") at width 80, the old widths were 37 and 36 and the new widths are 22 and 51. This breaks "renders exactly as today" and the Grow contract ("share remaining space evenly", which the diff quietly reworded). Results says there were no expectation changes, but the grow test only checks total width. Grow columns now also shrink in overflow. Before, they held at their floor. Nothing records that change.
- Suggestion: Give Grow columns flex-basis and min equal to their grow floor so the old fit-time result comes back, and pin per-column widths in a test. Alternatively, record the change as deliberate in Results, the XML doc, and the readme, and get operator sign-off.
- Source: general
- Disposition notes: Grow columns take flex-basis and min-width from the grow floor. `Should_share_remaining_space_from_the_grow_floor` pins 37 and 36 at width 80. Extra cells of an even split go to the left columns.

### M2 — Severity: bug — Status: fixed
- File: source/timewarp-terminal/widgets/table-widget.widths.cs:55 (:195, :199)
- Description: The force-shrink fallback runs on any overflow left after the first pass. It sets every column to min 0 and shrink 1, weighted by basis. In a mixed table, a `Shrink = false` column gets truncated while a shrinkable column stays above its MinWidth floor. Example: Id no-shrink natural 30, Desc natural 100 with MinWidth 20, width 50 bordered. The result is Id ≈ 10 and Desc ≈ 33, where Id 23 and Desc 20 was possible.
- Suggestion: Escalate in stages. Hold shrinkable columns at their floor widths and shrink only the no-shrink columns. Drop the floors only if the floors alone overflow. Add a mixed-case test.
- Source: general
- Disposition notes: The second pass holds shrinkable columns at their floors and shrinks only the no-shrink columns. Floors drop only when those floors do not fit, and a column stops at one cell. `Should_shrink_the_no_shrink_column_only_after_the_floor_is_held` expects Id 23 and Desc 20 at width 50.

### M3 — Severity: bug — Status: wontfix
- File: kanban/in-progress/049-size-table-columns-with-flexbox-and-add-no-shrink-and-drop-priority-columns/task.md:106
- Description: The acceptance criteria require `./bin/dev test` to pass. The recorded gates list only the build, the eight table test files, and the audit. Core gained the `TimeWarp.Flexbox` dependency and the `TimeWarp.SourceGenerators` pin moved, and Layout renders tables inside flex items.
- Suggestion: Run `./bin/dev test` and record the result under Gates.
- Source: general
- Disposition notes: wontfix. This implement node must not run `./bin/dev test` with no file argument; CI runs that suite. The recorded gates are the build, the eight table files, and `ganda repo audit`. Decider: the task-work implement oracle.

### M4 — Severity: suggestion — Status: fixed
- File: tests/table-widget-08-shrink-drop.cs:46
- Description: `Should_drop_highest_priority_first` puts the higher priority on the rightmost column (`dropB: 1, dropC: 5`), so it does not tell priority order apart from position order.
- Suggestion: Use `dropB: 5, dropC: 1` and assert that B drops and C stays.
- Source: general
- Disposition notes: The test now uses priority 5 on B and 1 on C, and asserts that B drops and C stays.

### M5 — Severity: suggestion — Status: fixed
- File: source/timewarp-terminal/widgets/table-widget.widths.cs:28 (:35, :321)
- Description: The table silently renders nothing when the chrome alone is wider than the terminal, or when every column is droppable and all are dropped. The fallback can also take a non-droppable column to width 0, and the renderer then hides it. None of this is documented or tested.
- Suggestion: Choose the behavior: keep at least one column, never take a non-droppable column below one cell, or overflow as the old code did. Then document it and add a test.
- Source: general
- Disposition notes: Dropping always leaves one column. No column goes below one cell. When the chrome, or one cell per remaining column, does not fit, the table renders no lines. Documented on `Shrink`, `DropPriority`, and the readme, and covered by three tests in `table-widget-08-shrink-drop.cs`.

### M6 — Severity: nit — Status: fixed
- File: source/timewarp-terminal/widgets/table-widget.widths.cs:197
- Description: Expand remainder cells now follow Yoga rounding. Three one-letter columns at width 23 render 4, 5, 4; the old code gave 5, 4, 4.
- Suggestion: Handle it together with M1, or note it in Results.
- Source: general
- Disposition notes: `PlaceRemainderLeft` puts the extra cells on the left columns. `Should_give_extra_expand_cells_to_the_left_columns` pins 5, 4, 4 at width 23.

## Evidence

- No screenshots were listed under `evidence/` for this task. None were viewed.
- One targeted command: `dotnet run --file /tmp/tw049-check/check.cs`, a scratch runfile outside the repo that references the core project. It checked the suspected change in fit-time width distribution (M1, M6). Output: two Grow columns came out 22 and 51 at width 80, and Expand at width 23 gave 4, 5, 4.
- M2 comes from reading the code. Flexbox shrink is weighted by `flex-shrink × basis`, and the fallback sets every min to 0. It was not run, because the review allows only one targeted command.

## Duplicates / conflicts

- There was a single reviewer, so no duplicates. M6 is kept separate from M1 because it is a one-cell cosmetic difference with its own fix path.
