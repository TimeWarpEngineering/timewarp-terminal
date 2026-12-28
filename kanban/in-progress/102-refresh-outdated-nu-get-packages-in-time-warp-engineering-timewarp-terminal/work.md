## Session

Task 102, dev-only wave 20261227T201055Z-924303.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Blocked — 2026-12-27T21:07:23Z
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-28T05:57:32Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session f1dd580c-85a9-4458-b765-f36adc960866, max-turns 80, artifacts verdict.json — 2026-12-28T05:59:30Z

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

## Notes

The 2026-12-28 task revision accepts the released-version change in 1ea961d. The three pins and CLI fixes were already committed in e3b1a99 and 7313eb6.

The solution builds only the library. Compiling the CLI separately exposed two CS1061 sites and one CS1503 site. Both `ganda repo fix CS1061 --dry-run` and `ganda repo fix CS1503 --dry-run` proposed zero changes. Following the task's hand-fix instruction, we updated the three CLI call sites left by those dry runs. No tests reference the three command types directly.

## Results

Updated TimeWarp.Amuru and TimeWarp.Amuru.Tools to 3.0.0-beta.19 and TimeWarp.SourceGenerators to 1.0.0-beta.24. The test and sample commands now use RunTarget.File to preserve dotnet's --file argument. Artifact downloads pass the numeric GitHub run ID directly. The separate released-version audit fix advances the already tagged 2.0.0-beta.11 to 2.0.0-beta.12. No release was cut.

### How to validate

- Build with `./bin/dev build` (produced 2.0.0-beta.12 locally with zero warnings and errors).
- Smoke the CLI with `dotnet run --file tools/dev-cli/dev.cs -- --capabilities`. Expect valid JSON listing endpoints. Passed after the three compatibility fixes.
- Run `dotnet run --file tests/continuous-integration-build-01-gate.cs`. Expect all five cases to pass. All five passed.
- `ganda repo audit --fix` passed 47 checks with zero failures and one advisory for the unmatched `[_Imports.cs]` pattern at .editorconfig line 11. The released-version check required the next prerelease because the origin version already has tag v2.0.0-beta.11.
