## Goal (implementer restatement)

Correct Layout sizes.
- RR-layout-01. Containers get a natural width, so nested columns keep their text readable.
- Compute width bottom-up, the sum of the children plus gaps for a row, the widest child for a column.
- In a row parent, use it as the basis. In a column parent that does not stretch, set it as the width, with a maximum of 100%.
- RR-layout-02. A row that does not fit is placed from the left instead of throwing.
- Record the overflow rule in Design and keep the exception for real overlaps.
- Give nested width its own test.
- RR-x-02. Add “Render never throws” to the task 067 test file with a fixed random seed over a range of widths.
- Check each place against the review snapshot. Change only what this card names. Stop before a release.

## Session

Implementing task 095 in the claimed worktree after Layout moved into the main package.

The engine still supplied no natural width for nested containers. The canvas mistook negative starting positions for overlap. Correcting positions once per flex line in the engine keeps CalculateBoxes consistent with Render and preserves alignment across different leaf heights. The canvas keeps its overlap check.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T20:49:10Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 6327ebd1-6a47-4daf-94f7-2bf38a6d2250, max-turns 80, artifacts verdict.json — 2026-12-26T20:52:07Z

## Results

Layout measures nested rows from their children and gaps and columns from their widest child. Unstretched content can use its natural width up to the available space. End-aligned and reversed rows that overflow start at the left edge and extend to the right, preserving order and spacing.

### How to validate

- Smoke with a nested column containing a row of “Hello” and “world” separated by two cells. Expect a 12-cell column at width 40. At width 6, render an end-aligned “left” beside “right” over “again” with a one-cell gap. Expect “left” at cell zero and both right-hand lines at cell five.
- `./bin/dev build` passed with zero warnings and errors.
- `dotnet run --file tests/layout-05-nesting.cs` passed both tests.
- `dotnet run --file tests/rendering-01-width-range.cs` passed all three tests, including 960 end-aligned and reversed renders at widths 1 through 48.
- `ganda repo audit --fix` passed 46 checks with zero failures. Advisories cover the active task 094 worktree and the unmatched `_Imports.cs` pattern in .editorconfig.

## Learnings

- Misread (review round 1): the Goal restatement for RR-x-02 leaves out that the seeded test "builds tables, panels, and layouts". The added range test therefore renders only single rows of two text items. It misses that a centered or end-aligned column still makes `Render` throw (M1).

## Review

- Round 1: Blocked — open M1, M2, M3
