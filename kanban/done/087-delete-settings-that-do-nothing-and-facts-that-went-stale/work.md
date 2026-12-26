## Session

- Implementation: 01a2b3e2-5355-73e3-88bd-317f526b0a3b (2026-12-27)
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T19:50:05Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 7d594d47-f043-4657-9659-073d7f38cb0e, max-turns 80, artifacts verdict.json — 2026-12-26T19:51:50Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T19:54:20Z

## Goal (implementer restatement)

Delete settings that do nothing and facts that went stale.

- RR-delivery-10: Delete configuration that does nothing.
- Turn IDE1006 on and see what it reports. Keep the naming rules if the result is acceptable.
- Delete globalusingsanalyzer0001 to 0003, TWA002 and the Scripts/Documentation comment.
- Delete checkVersionStrategy from dev.jsonc.
- Delete the duplicate InterceptorsNamespaces from Directory.Build.props.
- Use one Or condition for ContinuousIntegrationBuild in source/Directory.Build.props.
- Whatever ganda repo audit --fix writes back stays.
- RR-delivery-11: Stale facts in Design regions, comments, and telemetry.md (includes documentation drift).
- Remove the test file count from endpoints/test.cs.
- Remove numbers that change from the Amuru, Nuru and Jaribu comments in Directory.Packages.props.
- Check the ITerminal async and DevCli JSON comments in tools/dev-cli/Directory.Build.props.
- Check IL2026, IL3050, CA5399, IL2104 and IL3053 and keep only the reason that still holds.
- Remove the stale list of DevCli commands from tools/dev-cli/telemetry.md.
- Check each place against the current tree. Change only what this card names. Stop before a release.

- M1 — Rename the local constants and their uses to PascalCase without suppressing IDE1006.
- M2 — Name the projects built and record test and sample validation.

## Review

- Round 1: Blocked — open M1, M2
- Round 2: Done
## Notes

The current package pins had advanced since the review. The pinned DevCli uses generated JSON metadata. IConsole provides WriteLineAsync to ITerminal. Only the dev CLI uses Nuru and its own props already enable interceptors.

## Results

Enabled IDE1006 at warning level and renamed eight local constants in the layout and ANSI string tests to follow the existing PascalCase rule. The Release build covers TimeWarp.Terminal and TimeWarp.Terminal.Layout. Both test runfiles and all six samples passed separately. Removed unused analyzer and version settings, limited Nuru interceptors to the dev CLI, and combined the Release CI conditions. Removed five unnecessary CLI warning suppressions and replaced stale package history, test counts and route lists with descriptions that hold as dependencies and tests change.

### How to validate

- Smoke — Run `dotnet run --file tools/dev-cli/dev.cs -- self-install`. Expect a successful Native AOT publish. Passed without CA5399, IL2026, IL2104, IL3050 or IL3053 suppressions.
- Smoke — Run `./bin/dev build`. Expect both Release projects to build with IDE1006 enabled. Passed with zero warnings and zero errors.
- Smoke — Run `./bin/dev --capabilities`. Expect audit, doctor, benchmark list and benchmark run alongside the repository commands. Passed.
- Smoke — Run `dotnet run --file tests/layout-03-grow.cs`. Expect proportional widths with the same gap. Passed 1 of 1 without IDE1006 errors.
- Smoke — Run `dotnet run --file tests/ansi-string-utils-01-basic.cs`. Expect ANSI truncation, stripping and visible length checks to pass. Passed 23 of 23 without IDE1006 errors.
- Smoke — Run `./bin/dev verify-samples`. Expect every sample to compile and exit successfully. Passed 6 of 6.
- CI — Expect `./bin/dev test` to pass all runfiles. The fix-pass instructions reserve the full suite for CI. The test command has no files parameter, so the two files named in M1 ran individually above.
- Smoke — Run `dotnet msbuild source/timewarp-terminal/timewarp-terminal.csproj -p:Configuration=Release -getProperty:ContinuousIntegrationBuild` for all true/false combinations of CI and GITHUB_ACTIONS and repeat with Debug. Expect true only in Release with at least one flag true, otherwise unset. All eight cases passed.
- Smoke — Run `ganda repo audit --fix`. Expect no blocking failures and no restoration of removed settings. Passed with 47 checks passing, zero failures and one nonblocking written-paths advisory on unchanged lines in the archived Spectre.Console comparison and the .editorconfig _Imports.cs selector. Both fall outside this card.

### Review

- Round 1, effort 1, roster `general`, reviewed commit 7f86fc7509dcc98cb4c2dcc319b5ce31d45e5b3d: 2 open bugs (M1, M2), 0 fixed, 0 wontfix. The fix pass addressed M1 with the constant renames and M2 with separate build, test and sample results. Full-suite coverage awaits CI. Findings are in `review/round-1/`.
- Round 2, effort 1, roster `general`, reviewed commit 088939e3e4b1571e8b9fdb1b64f0ac85701b95d8: 0 open, 2 bugs fixed (M1, M2), 0 wontfix, no new findings. Disposition: clean. The full `./bin/dev test` run is still left to CI. Findings are in `review/round-2/`.
