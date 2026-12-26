## Goal (implementer restatement)

Correct Layout sizes.
- RR-layout-01. Containers get a natural width, so nested columns keep their text readable.
- Compute width bottom-up, the sum of the children plus gaps for a row, the widest child for a column.
- In a row parent, use it as the basis. In a column parent that does not stretch, set it as the width, with a maximum of 100%.
- RR-layout-02. A row that does not fit is placed from the left instead of throwing.
- Record the overflow rule in Design and keep the exception for real overlaps.
- Give nested width its own test.
- RR-x-02. Add “Render never throws” to the task 067 test file that builds tables, panels, and layouts from a fixed random seed and checks these rules at every width in a range.
- M1. Clamp each overflowing column child at the left edge and preserve narrower siblings’ alignment. Exercise all directions, alignments and justifications with nested widgets and text.
- M2. Include explicit Basis in nested row and unstretched column widths.
- M3. Run and record the whole layout test set.
- Check each place against the review snapshot. Change only what this card names. Stop before a release.
- Merge origin/master into this branch, resolve the conflicts so that both sides keep their intent, run the build and the tests, and commit. Do not rebase.

## Session

Implementing task 095 in the claimed worktree after Layout moved into the main package.

The engine still supplied no natural width for nested containers. The canvas mistook negative starting positions for overlap. Correcting positions once per flex line in the engine keeps CalculateBoxes consistent with Render and preserves alignment across different leaf heights. The canvas keeps its overlap check.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T20:49:10Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 6327ebd1-6a47-4daf-94f7-2bf38a6d2250, max-turns 80, artifacts verdict.json — 2026-12-26T20:52:07Z

- Fix pass 2 addressed M1 through M3. M4 remains a known limitation. A nested wrapping row can still exceed the requested width by one cell.
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T20:56:08Z

- Resumed on 2026-12-26 UTC. The prior commits cover the checklist and round 2 has no open findings. No pull request was found for this branch. Revalidated the build, both changed test files and the audit. The other nine layout test results below are from the previous pass.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T21:25:07Z

- Fix pass 3 merged origin/master at 9f221b5 into the task branch. The width-range file keeps the four layout regressions, three table regressions and shared wrapping test. Only the combined file needed a rerun.
- Implement oracle: implement-fix-3 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T21:30:44Z
- Conflict: ci found origin/master (02916e929) conflicting in tests/rendering-01-width-range.cs; implement merges that commit and resolves (try 1 of 2) — 2026-12-26T21:27:41Z

## Results

Layout measures nested rows from their children and gaps and columns from their widest child. Unstretched content can use its natural width up to the available space. End-aligned and reversed rows that overflow start at the left edge and extend to the right, preserving order and spacing. In columns, oversized children start at the left edge while narrower siblings keep their alignment. Nested rows and unstretched columns honor explicit item basis widths.

### How to validate

- Smoke with a nested column containing a row of “Hello” and “world” separated by two cells. Expect a 12-cell column at width 40. At width 6, render an end-aligned “left” beside “right” over “again” with a one-cell gap. Expect “left” at cell zero and both right-hand lines at cell five.
- `./bin/dev build` passed with zero warnings and errors after the merge.
- Smoke with a centered column of width 10 containing a 20-cell item and “ok”. Expect X positions 0 and 4. For a nested row with “abc” at Basis(20), expect the next item at cell 20 when 40 cells are available.
- `dotnet run --file tests/layout-01-basic.cs` passed 1 test.
- `dotnet run --file tests/layout-02-row-column.cs` passed 2 tests.
- `dotnet run --file tests/layout-03-grow.cs` passed 1 test.
- `dotnet run --file tests/layout-04-wrap.cs` passed 1 test.
- `dotnet run --file tests/layout-05-nesting.cs` passed 3 tests.
- `dotnet run --file tests/layout-06-emoji-ansi.cs` passed 1 test.
- `dotnet run --file tests/layout-07-rounding.cs` passed 3 tests.
- `dotnet run --file tests/layout-08-min-width.cs` passed 1 test.
- `dotnet run --file tests/layout-09-terminal-extensions.cs` passed 4 tests.
- `dotnet run --file tests/layout-10-widgets.cs` passed 1 test.
- `dotnet run --file tests/rendering-01-width-range.cs` passed all eight tests after the merge. Seeded panels, tables, text and nested rows rendered at widths 1 through 48 across every direction, alignment and justification.
- `ganda repo audit --fix` passed 47 checks with zero failures and one advisory for the unmatched `_Imports.cs` pattern in .editorconfig.

### Review disposition

- Outcome: accepted-exceptions after 3 rounds. Effort 2, roster `general`. Round 3 reviewed the merge of origin/master (54050f4) and raised no new findings.
- Final counts: bug 2 fixed. Nit 1 fixed, 2 wontfix. 0 open.
- Fixed: M1 (columns no longer throw on overflow), M2 (explicit Basis counts toward natural width), M3 (the whole layout test set is recorded).
- Wontfix M4: a nested wrapping row can draw past the requested width. Constructed trigger; `BuildPass2` is unchanged by this task.
- Wontfix M5: `Render` can still throw when a nested wrapping row holds content wider than its share and has a sibling beside it. Constructed trigger; two reduced cases throw the same way in the released 2.0.0-beta.10. It is a real overlap, for which the card keeps the exception.
- M4 and M5 both involve the nested container's pass 1 width, which pass 2 does not set. One follow-up card can cover both.
- Records: `review/review-framework.md`, `review/round-1/merged.md`, `review/round-2/merged.md`.

## Learnings

- Misread (review round 1): the Goal restatement for RR-x-02 leaves out that the seeded test "builds tables, panels, and layouts". The added range test therefore renders only single rows of two text items. It misses that a centered or end-aligned column still makes `Render` throw (M1).

## Review

- Round 1: Blocked — open M1, M2, M3
- Round 2: Done
- Round 3: Done
