## Goal (implementer restatement)

Delete the format overloads and FormatProvider.

- Search our repositories again for calls with format arguments, and for `FormatProvider`.
- Delete the overloads, the property and the state behind them, with their tests.
- Correct the Design region of `terminal-static.cs`, which promises a drop-in replacement for `System.Console`.

## Session

Task 100 implementer, 2026-12-27.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T20:58:52Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 761da5e7-5d51-4f5a-b59d-cf4fc8ab0b8e, max-turns 120, artifacts verdict.json — 2026-12-26T21:00:53Z

## Review

- Round 1: Done

## Notes

Searched the claim and local TimeWarpEngineering master checkouts for format arguments to Terminal.Write, WriteLine and WriteErrorLine and for FormatProvider. No live consumers outside the removed tests surfaced. Jenzi video stills contain test copies and timewarp-software has generated copies of the old skill. Updated the source skill here.

## Results

Removed the 12 composite formatting overloads, Terminal.FormatProvider and its process and async scope state. Callers can pass interpolated strings and use FormattableString.Invariant for culture-independent output. The remaining scope tests verify terminal routing and restoration.

### How to validate

- Smoke with `./bin/dev build`. Passed with zero warnings and errors.
- Run `dotnet run --file tests/test-terminal-context-01-integration.cs`. All seven tests passed. Expect nested scopes to restore the previous terminal and parallel flows to capture only their own writes.
- Removed `tests/terminal-static-04-format.cs` with the APIs it exercised.
- `ganda repo audit --fix` passed 47 checks with zero failures. The existing `[_Imports.cs]` pattern in `.editorconfig` line 11 produced one advisory written-paths warning.

### Review

- Round 1, effort 2, roster `general`, reviewed at 697b6af.
- Findings: 0 bug, 0 suggestion, 0 nit.
- Disposition: `clean`. No wontfix and no escalation.
- Files: `review/review-framework.md` and `review/round-1/`.
