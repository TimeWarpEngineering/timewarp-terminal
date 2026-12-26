## Session

2026-12-27, task 094 implementer.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T20:40:13Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session c402e675-69e3-4c0d-be8b-5e6ba5097142, max-turns 80, artifacts verdict.json — 2026-12-26T20:43:55Z

## Goal (implementer restatement)

- Depends on 093
- The static `Terminal.CancelKeyPress` is deleted.
- **RR-delivery-05:** Tests take 69% of the CI pipeline because each file starts its own process.
- Run the tests in one program. Time one combined run first. That process startup is the main cost is a hypothesis.
- **Where:** `endpoints/test.cs:127-164`
- **Fix:** compile the test files into one program. They already contain the `#if !JARIBU_MULTI` switch for this, but nothing here sets it. timewarp-amuru has a working runner in `tests/timewarp-amuru/multi-file-runners/`.
- Check that each place still looks as described before changing it. The review read snapshot eb0ee81da.
- Change only what this card names. Stop before a release.

## Review

- Round 1: Blocked — open M1, M2

## Notes

The endpoint still enumerated and launched 55 top-level files individually. All had the standalone guard. The first combined compile exposed a duplicate color class and an ANSI utility namespace that hid the production type. Renaming those test identifiers preserved the assertions. The test style settings keep both existing severities and enforce the syntax required by the standalone entry points.

## Results

The test command now launches one Jaribu program for all 55 files, including runs under the existing coverage wrapper. The first successful combined run took 93.792 seconds locally and passed 514 tests across all 56 registered suites. This timing includes compilation. It does not isolate process startup or establish a CI speedup.

### How to validate

- Smoke with `dotnet run --file tests/runner/run-tests.cs`. Expect all registered suites and a nonzero exit on any failure. The timed run passed 514/514. This entry point has no standalone guard of its own. CI exercises it through the coverage path.
- `./bin/dev build` passed with zero warnings and zero errors.
- `dotnet run --file tests/ansi-string-utils-01-basic.cs` passed 23/23.
- `dotnet run --file tests/terminal-static-08-color.cs` passed 13/13.
- `ganda repo audit --fix` passed 47 checks with no failures and one advisory for the existing unmatched `[_Imports.cs]` pattern in the root `.editorconfig`.

### Review

- Round 1, effort 1, roster `general`, reviewed at c487333. Open: 1 bug (M1), 1 suggestion (M2). No disposition yet; a fix pass is needed. Details are in `review/round-1/`.
