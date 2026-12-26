## Session

- 2026-12-27, task 086 implementer, Codex.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T19:39:23Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 9a605324-5733-4abd-af8f-f67f825424f0, max-turns 80, artifacts verdict.json — 2026-12-26T19:40:58Z

## Goal (implementer restatement)

- RR-core-io-13: TypeStemIdentifierAttribute should be internal.
- Rename the private members in Core that use it, and drop it there.
- Layout still compiles through `InternalsVisibleTo`.
- Check that each place still looks as described before changing it. The review read snapshot eb0ee81da.
- Change only what this card names. Stop before a release.

## Review

- Round 1: Done

## Notes

Compared the review at eb0ee81da with this checkout. The two private uses in `test-terminal-context.cs` disappeared when it became a wrapper for `Terminal.Use`. Its public parameter keeps its name. No test references the attribute directly.

## Results

Made `TypeStemIdentifierAttribute` internal so consumers no longer see Core's analyzer exemption. Layout retains access through the existing `InternalsVisibleTo` declaration. Renamed the private box's `Provider` property to `FormatProvider` and removed its unnecessary exemption.

### Review

- Round 1, effort 1, roster `general` (Claude Opus 5.6), at d34eafa.
- Findings: 0 bug, 0 suggestion, 0 nit. Disposition: `clean`.
- Records: `review/review-framework.md` and `review/round-1/`.

### How to validate

- Smoke by building both projects and running the two files below in sequence.
- Expect Layout to compile with the internal attribute and parallel terminal scopes to keep separate format providers.
- `./bin/dev build` passed with zero warnings and errors.
- `dotnet run --file tests/terminal-static-04-format.cs` passed all 18 tests.
- `dotnet run --file tests/test-terminal-context-01-integration.cs` passed all 8 tests.
- `ganda repo audit --fix` passed with 47 checks, zero failures and one written-paths warning for two unmatched paths.
