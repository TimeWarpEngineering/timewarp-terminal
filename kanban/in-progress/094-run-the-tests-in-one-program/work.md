## Session

2026-12-27, task 094 implementer.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T20:40:13Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session c402e675-69e3-4c0d-be8b-5e6ba5097142, max-turns 80, artifacts verdict.json — 2026-12-26T20:43:55Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T20:48:50Z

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
- Round 2: Done
## Notes

The endpoint still enumerated and launched 55 top-level files individually. All had the standalone guard. The first combined compile exposed a duplicate color class and an ANSI utility namespace that hid the production type. Renaming those test identifiers preserved the assertions. The test style settings keep both existing severities and enforce the syntax required by the standalone entry points.

Round 1 fix pass (M1 and M2). The runner now takes the project, assembly name and Amuru package directives from the included tests. On origin/master at 472e672 those tests reference the main project after PR #93 removed the layout project. The walk leaves integration to the host. Validation below used the task branch and its installed dev CLI.

## Results

The test command now launches one Jaribu program for all 55 files, including runs under the existing coverage wrapper. The included tests declare their dependencies so project moves need no runner edit. The first successful combined run took 93.792 seconds locally and passed 514 tests across all 56 registered suites. This timing includes compilation. It does not isolate process startup or establish a CI speedup.

### How to validate

- Smoke with `dotnet run --file tests/runner/run-tests.cs`. Expect all registered suites and a nonzero exit on any failure. The timed run passed 514/514. This entry point has no standalone guard of its own. CI exercises it through the coverage path.
- `./bin/dev build` passed again after M1 with zero warnings and zero errors.
- `dotnet run --file tests/ansi-string-utils-01-basic.cs` passed 23/23.
- `dotnet run --file tests/terminal-static-08-color.cs` passed 13/13.
- Smoke with `./bin/dev test --coverage` (M1 and M2). Expect one combined summary and a Cobertura report. All 514 tests passed in 104.870 seconds wall time. Parsing `artifacts/coverage/coverage.cobertura.xml` confirmed the `TimeWarp.Terminal` package.
- `dotnet run --file tests/terminal-static-02-properties.cs` passed 8/8.
- `dotnet run --file tests/continuous-integration-build-01-gate.cs` passed 5/5.
- `ganda repo audit --fix` passed 47 checks with no failures and one advisory for the existing unmatched `[_Imports.cs]` pattern in the root `.editorconfig`.

### Review

- Round 1, effort 1, roster `general`, reviewed at c487333. Raised 1 bug (M1) and 1 suggestion (M2), which went to a fix pass. Details are in `review/round-1/`.
- Round 2, effort 1, roster `general`, reviewed at 1bad681. M1 and M2 are fixed and there are no new findings. Final counts: 0 open, 2 fixed, 0 wontfix. Details are in `review/round-2/`.
- Disposition: `clean`.
- The recorded runs predate integration with master. The branch merges with origin/master c127056 without conflicts, but the combined runner has not run on that merged tree. The pull request's CI is the first run that can cover it.
