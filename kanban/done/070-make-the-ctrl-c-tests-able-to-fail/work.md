## Goal (implementer restatement)

- Make the Ctrl+C tests able to fail.
- RR-core-io-01: CancelKeyPress runfile exits 0 on a failed check.
- Move the `ITerminal` cases to Jaribu.
- The static-event cases stay in the old file until task 093, but a failed check there must set a non-zero exit code.
- Check that each place still looks as described before changing it. The review read snapshot eb0ee81da.
- Change only what this card names. Stop before a release.

## Session

Confirmed that the runfile mixed instance and static cases, printed Cancel without asserting its value, and returned normally on every failed check.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T18:30:45Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 3ad5daaa-c41a-4326-891b-9304e94ae988, max-turns 120, artifacts verdict.json — 2026-12-26T18:32:03Z

## Results

Moved the ITerminal Ctrl+C, Ctrl+Break, unsubscribe and no-handler cases to Jaribu. The Ctrl+C test now checks that Cancel starts false. The static facade checks remain in their standalone runfile until task 093 and return 1 on any failed check so CI can detect regressions.

### Review disposition

- Outcome: clean. One round, effort 2, roster general, reviewed at b475abf7.
- Findings: 0 bugs, 0 suggestions, 0 nits. Nothing open, nothing wontfix.
- Record: `review/review-framework.md` and `review/round-1/`.

### How to validate

- Smoke — Run the commands below in order. The dev test command has no files parameter.
- Expect — Both runfiles exit 0. Temporarily invert the static ControlC comparison or the Jaribu Cancel assertion to verify that the affected runfile reports a failure and exits 1. Both negative checks produced exit 1 and were restored.
- `./bin/dev build` passed with zero warnings and errors.
- `dotnet run --file tests/cancel-key-press-01-basic.cs` passed all static checks. This standalone top-level program has no JARIBU_MULTI guard.
- `dotnet run --file tests/cancel-key-press-02-terminal.cs` passed all four Jaribu tests.
- `ganda repo audit --fix` passed after the GitHub GraphQL rate limit reset. 47 passed, 0 failed, one written-paths warning in unchanged files (.agent/workspace and .editorconfig).

## Review

- Round 1: Done
