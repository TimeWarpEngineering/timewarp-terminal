## Goal (implementer restatement)

Make `TestTerminal` behave like the real terminal.

- RR-core-io-03. `ReadLine` takes queued keys first.
- RR-core-io-04. The color getters document -1 as "unknown", and `TestTerminal` starts and resets to it.
- RR-core-io-14. Delete the dead code.
- Check that each place still looks as described before changing it. The review read snapshot eb0ee81da.
- Change only what this card names. Stop before a release.

## Session

Checked task 065's core I/O findings against the claimed tree for task 073.

The obsolete Dispose comment was already absent. Removed the redundant cursor reads and unreachable ReadKey fallback. The cancellation helper now uses UnsafeAccessor for the internal constructor identified in RR-core-io-14. It still depends on that runtime signature.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T21:53:05Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session c38702f5-744c-417d-9c19-cab4936c2af3, max-turns 120, artifacts verdict.json — 2026-12-26T21:55:12Z

CI fix for PR #101 (run 52014373482). The production source check includes XML comments. Remove both test type references from the ITerminal color remarks while preserving the Unix unknown value and reset behavior.
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T22:01:02Z

## Results

TestTerminal.ReadLine now consumes queued keys through Enter and completes a partial line from the input reader. Both colors start and reset to -1, matching the documented Unix unknown state. The cleanup removes redundant reads, an unreachable fallback and reflection from cancellation simulation.

### Review disposition

- Round 1, effort 2, roster `general`, reviewed at e74a507. Outcome: `accepted-exceptions`. 0 open, 0 fixed, 2 nits `wontfix`.
- M1 (nit, `wontfix`, constructed trigger): `ReadLine` appends the character of every queued key. The .NET 11 Unix reader deletes on Backspace, skips keys with no character such as arrows, and ends input on Ctrl+D. No org test queues those keys and then calls `ReadLine`.
- M2 (nit, `wontfix`): the readme example and the `QueueKey` summary mention only `ReadKey` for queued keys. The text is incomplete, not wrong.
- Round 2, effort 1, roster `general`, reviewed the CI fix delta at bd5957a. Outcome: `accepted-exceptions`. 0 open, no new findings. M1 and M2 stay `wontfix` for the reasons above.
- The review framework and the round records are under `review/`.

### How to validate

- Smoke with ReadKey followed by two ReadLine calls on `"ab\ncd"`. Expect a, b and cd in order. QueueLine should also work with an empty reader.
- Set both colors and call ResetColor. Expect both getters to return -1 as they do on construction.
- `./bin/dev build` passed with zero warnings and errors after correcting import placement and identifier names.
- `dotnet run --file tests/rich-input-01-basic.cs` passed 21 tests.
- `dotnet run --file tests/terminal-color-state-01-basic.cs` passed 7 tests.
- `dotnet run --file tests/terminal-static-08-color.cs` passed 13 tests.
- `dotnet run --file tests/cancel-key-press-02-terminal.cs` passed 4 tests.
- `ganda repo audit --fix` passed 46 checks with zero failures and two warnings. Output flagged an unmatched written path and noted the separate live task 072.

#### PR 101 CI fix

- `./bin/dev build` passed with zero warnings and errors.
- `dotnet run --file tests/test-terminal-context-01-integration.cs` passed all 7 tests, including the production source scan.
- `ganda repo audit --fix` passed 47 checks with zero failures and one unmatched path warning.

## Review

- Round 1: Done
- Round 2: Done
