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

## Results

TestTerminal.ReadLine now consumes queued keys through Enter and completes a partial line from the input reader. Both colors start and reset to -1, matching the documented Unix unknown state. The cleanup removes redundant reads, an unreachable fallback and reflection from cancellation simulation.

### How to validate

- Smoke with ReadKey followed by two ReadLine calls on `"ab\ncd"`. Expect a, b and cd in order. QueueLine should also work with an empty reader.
- Set both colors and call ResetColor. Expect both getters to return -1 as they do on construction.
- `./bin/dev build` passed with zero warnings and errors after correcting import placement and identifier names.
- `dotnet run --file tests/rich-input-01-basic.cs` passed 21 tests.
- `dotnet run --file tests/terminal-color-state-01-basic.cs` passed 7 tests.
- `dotnet run --file tests/terminal-static-08-color.cs` passed 13 tests.
- `dotnet run --file tests/cancel-key-press-02-terminal.cs` passed 4 tests.
- `ganda repo audit --fix` passed 46 checks with zero failures and two warnings. Output flagged an unmatched written path and noted the separate live task 072.
