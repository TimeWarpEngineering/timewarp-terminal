## Goal (implementer restatement)

- Delete the static `CancelKeyPress` and finish the Ctrl+C tests.
- The static `Terminal.CancelKeyPress` is deleted.
- **RR-core-io-01:** CancelKeyPress runfile exits 0 on a failed check.
- Finish the Ctrl+C tests. Convert the static-event cases to Jaribu, or delete them with the event.
- Check that each place still looks as described before changing it. The review read snapshot eb0ee81da.
- Change only what this card names. Stop before a release.

## Session

Task 093 implementer, 2026-12-27. Dependency 070 supplied the instance-level Jaribu tests.

Confirmed that task 070 already changed each static failure path to return 1. The remaining standalone runfile lacked a JARIBU_MULTI guard and only exercised the deleted event. Removed it and its CA1508 baseline entry. The dev test command has no files parameter.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T20:20:51Z

## Results

Removed the static `Terminal.CancelKeyPress` event and the code that rebound handlers on `Terminal.Instance` assignment. Callers should subscribe and unsubscribe on the same `ITerminal` instance. Deleted the obsolete static checks and retained Jaribu coverage for Ctrl+C, Ctrl+Break, unsubscription and simulation without handlers.

### How to validate

- Smoke — Build and run the three files below in order.
- Expect — Ctrl+C arrives with Cancel initially false, Ctrl+Break is distinguished, and unsubscribed handlers receive no further signals. Instance assignment still rejects null and forwards terminal operations.
- `./bin/dev build` passed with zero warnings and errors.
- `dotnet run --file tests/cancel-key-press-02-terminal.cs` passed all four tests.
- `dotnet run --file tests/terminal-static-01-basic.cs` passed.
- `dotnet run --file tests/terminal-static-02-properties.cs` passed all eight tests.
- `ganda repo audit --fix` passed with 46 checks, zero failures and two advisories for live task 090 and the existing `_Imports.cs` pattern in .editorconfig.
