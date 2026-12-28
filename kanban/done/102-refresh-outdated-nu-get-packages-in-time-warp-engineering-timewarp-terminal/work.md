## Session

Task 102, dev-only wave 20261227T201055Z-924303.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Blocked — 2026-12-27T21:07:23Z
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-28T05:57:32Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session f1dd580c-85a9-4458-b765-f36adc960866, max-turns 80, artifacts verdict.json — 2026-12-28T05:59:30Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-28T06:10:59Z

## Goal (implementer restatement)

- Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-terminal.
- Filter to TimeWarp.* and edit Directory.Packages.props in this repo only.
- TimeWarp.Amuru 3.0.0-beta.18 -> 3.0.0-beta.19 (dev-only in tools/dev-cli/Directory.Build.props).
- TimeWarp.Amuru.Tools 3.0.0-beta.18 -> 3.0.0-beta.19 (dev-only in tools/dev-cli/Directory.Build.props).
- TimeWarp.SourceGenerators 1.0.0-beta.23 -> 1.0.0-beta.24 (dev-only with PrivateAssets=all on Directory.Build.props).
- Change <Version> in source/Directory.Build.props only as the released-version check of `ganda repo audit --fix` writes it.
- The wave merges this task and does not release this repo.
- After the bump, build and commit the bump.
- For each new diagnostic id run `ganda repo fix <ID> --dry-run`. Apply shipped code fixes with `ganda repo fix <ID>` and commit that diff.
- Hand-fix ids with no code fix and the sites it leaves. Hand-fix destructive fixes like TWA0053 without passing those ids to the tool.

## Review

- Round 1: Blocked — open M1, M2
- Round 2: Done
## Notes

The 2026-12-28 task revision accepts the released-version change in 1ea961d. The three pins and CLI fixes were already committed in e3b1a99 and 7313eb6.

The solution builds only the library. Compiling the CLI separately exposed two CS1061 sites and one CS1503 site. Both `ganda repo fix CS1061 --dry-run` and `ganda repo fix CS1503 --dry-run` proposed zero changes. Following the task's hand-fix instruction, we updated the three CLI call sites left by those dry runs. No tests reference the three command types directly.

Round 1 fix pass addressed M1 and M2. The first coverage smoke reached the compiler after the separator fix. Compiling the combined runner exposed 1,504 TWA0053 errors in 52 files. We handled those sites without invoking the destructive code fix. A comparison against the previous commit confirmed all executable test lines stayed intact.

## Results

Updated TimeWarp.Amuru and TimeWarp.Amuru.Tools to 3.0.0-beta.19 and TimeWarp.SourceGenerators to 1.0.0-beta.24. The test and sample commands now use RunTarget.File to preserve dotnet's --file argument. Coverage now lets Amuru supply the separator before `collect` and retains the separator before the inner command. The updated analyzer flagged test comments outside opening regions. We moved design notes into those regions and removed redundant labels without changing test logic. Artifact downloads pass the numeric GitHub run ID directly. The separate released-version audit fix advances the already tagged 2.0.0-beta.11 to 2.0.0-beta.12. No release was cut.

### Review disposition

- Outcome: clean after 2 rounds. Effort 3, roster `general`.
- Final counts: bug 0 open, 1 fixed (M1). Suggestion 0 open, 1 fixed (M2). Nit 0. No wontfix.
- Round 2 reviewed 191ac2a. With comments, regions, and blank lines removed, all 52 changed test files match their pre-fix versions.
- Artifacts: `review/review-framework.md`, `review/round-1/`, `review/round-2/`.

### How to validate

- Build with `./bin/dev build` (produced 2.0.0-beta.12 locally with zero warnings and errors).
- Smoke the CLI with `dotnet run --file tools/dev-cli/dev.cs -- --capabilities`. Expect valid JSON listing endpoints. Passed after the three compatibility fixes.
- Rebuild the CLI with `dotnet run --file tools/dev-cli/dev.cs -- self-install`. Passed. `./bin/dev --capabilities` confirmed that test has no files parameter.
- Smoke coverage with `./bin/dev test --coverage`. Expect the inner `dev test` to succeed and write `artifacts/coverage/coverage.cobertura.xml`. Passed with 77 lines covered. For this targeted run we temporarily replaced the runner's final call with `await TimeWarp.Terminal.Tests.Core.AnsiStringUtilsBasic.AnsiStringUtilsTests.Should_strip_basic_ansi_codes();` and restored it afterward. All 55 test files compiled together. CI runs the full suite.
- Smoke `./bin/dev verify-samples`. Expect every sample to exit successfully. All six passed.
- Run `dotnet run --file tests/continuous-integration-build-01-gate.cs`. Expect all five cases to pass. All five passed.
- `dotnet run --file tests/ansi-string-utils-01-basic.cs` passed 25 of 25 cases.
- `dotnet run --file tests/ansi-string-utils-02-wrap-text.cs` passed 17 of 17 cases.
- `dotnet run --file tests/ansi-string-utils-03-emoji-width.cs` passed 8 of 8 cases.
- `dotnet run --file tests/ansi-string-utils-04-split-lines.cs` passed 7 of 7 cases.
- `dotnet run --file tests/cancel-key-press-02-terminal.cs` passed 4 of 4 cases.
- `dotnet run --file tests/console-encoding-01-basic.cs` passed 12 of 12 cases.
- `dotnet run --file tests/console-write-01-chaining.cs` passed 1 of 1 cases.
- `dotnet run --file tests/hyperlink-01-basic.cs` passed 25 of 25 cases.
- `dotnet run --file tests/layout-01-basic.cs` passed 1 of 1 cases.
- `dotnet run --file tests/layout-02-row-column.cs` passed 2 of 2 cases.
- `dotnet run --file tests/layout-03-grow.cs` passed 1 of 1 cases.
- `dotnet run --file tests/layout-04-wrap.cs` passed 1 of 1 cases.
- `dotnet run --file tests/layout-05-nesting.cs` passed 3 of 3 cases.
- `dotnet run --file tests/layout-06-emoji-ansi.cs` passed 1 of 1 cases.
- `dotnet run --file tests/layout-07-rounding.cs` passed 3 of 3 cases.
- `dotnet run --file tests/layout-08-min-width.cs` passed 1 of 1 cases.
- `dotnet run --file tests/layout-09-terminal-extensions.cs` passed 4 of 4 cases.
- `dotnet run --file tests/layout-10-widgets.cs` passed 1 of 1 cases.
- `dotnet run --file tests/panel-widget-01-basic.cs` passed 23 of 23 cases.
- `dotnet run --file tests/panel-widget-02-terminal-extensions.cs` passed 10 of 10 cases.
- `dotnet run --file tests/panel-widget-03-word-wrap.cs` passed 10 of 10 cases.
- `dotnet run --file tests/plain-main-01-capture.cs` passed 1 of 1 cases.
- `dotnet run --file tests/rich-input-01-basic.cs` passed 21 of 21 cases.
- `dotnet run --file tests/rule-widget-01-basic.cs` passed 11 of 11 cases.
- `dotnet run --file tests/rule-widget-02-terminal-extensions.cs` passed 9 of 9 cases.
- `dotnet run --file tests/stream-access-02-terminal.cs` passed 19 of 19 cases.
- `dotnet run --file tests/table-widget-01-basic.cs` passed 10 of 10 cases.
- `dotnet run --file tests/table-widget-02-borders.cs` passed 6 of 6 cases.
- `dotnet run --file tests/table-widget-03-styling.cs` passed 11 of 11 cases.
- `dotnet run --file tests/table-widget-04-column-widths.cs` passed 7 of 7 cases.
- `dotnet run --file tests/table-widget-05-shrink.cs` passed 16 of 16 cases.
- `dotnet run --file tests/table-widget-06-emoji.cs` passed 3 of 3 cases.
- `dotnet run --file tests/table-widget-07-grow.cs` passed 11 of 11 cases.
- `dotnet run --file tests/table-widget-08-shrink-drop.cs` passed 12 of 12 cases.
- `dotnet run --file tests/table-widget-09-natural-width.cs` passed 6 of 6 cases.
- `dotnet run --file tests/table-widget-10-column-roles.cs` passed 11 of 11 cases.
- `dotnet run --file tests/table-widget-11-word-wrap.cs` passed 9 of 9 cases.
- `dotnet run --file tests/table-widget-12-max-lines.cs` passed 8 of 8 cases.
- `dotnet run --file tests/terminal-color-state-01-basic.cs` passed 7 of 7 cases.
- `dotnet run --file tests/terminal-control-utilities-01-basic.cs` passed 13 of 13 cases.
- `dotnet run --file tests/terminal-cursor-properties.cs` passed 8 of 8 cases.
- `dotnet run --file tests/terminal-static-01-basic.cs` passed 10 of 10 cases.
- `dotnet run --file tests/terminal-static-02-properties.cs` passed 8 of 8 cases.
- `dotnet run --file tests/terminal-static-03-operations.cs` passed 7 of 7 cases.
- `dotnet run --file tests/terminal-static-05-widgets.cs` passed 16 of 16 cases.
- `dotnet run --file tests/terminal-static-06-color.cs` passed 14 of 14 cases.
- `dotnet run --file tests/terminal-static-08-color.cs` passed 13 of 13 cases.
- `dotnet run --file tests/terminal-static-08-geometry.cs` passed 13 of 13 cases.
- `dotnet run --file tests/terminal-static-08-streams.cs` passed 18 of 18 cases.
- `dotnet run --file tests/terminal-window-buffer-geometry.cs` passed 10 of 10 cases.
- `dotnet run --file tests/test-terminal-context-01-integration.cs` passed 7 of 7 cases.
- `dotnet run --file tests/unicode-width-01-basic.cs` passed 23 of 23 cases.
- `ganda repo audit --fix` passed 47 checks with zero failures. The sole advisory was the unmatched `[_Imports.cs]` pattern at .editorconfig line 11.
