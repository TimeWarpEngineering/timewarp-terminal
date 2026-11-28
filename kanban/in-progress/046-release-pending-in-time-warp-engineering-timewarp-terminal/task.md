# Release pending in TimeWarpEngineering/timewarp-terminal

## Description

Release pending in TimeWarpEngineering/timewarp-terminal.
State: needs-release
shipping commits on the default branch since v2.0.0-beta.2
The version is not already ahead of the feed. Plan one bump for this change. Do not bump twice.

Version: set <Version> in source/Directory.Build.props from 2.0.0-beta.2 to 2.0.0-beta.3 in this pull request. The prerelease suffix is -beta.N, never +beta.N. The wave releases it after merge.

## Goal (implementer restatement)

The default branch has shipping commits since the v2.0.0-beta.2 release (the shared pull-request build classifier and the later dev-cli package refreshes), and the published feed is still v2.0.0-beta.2. This pull request raises the product version once so the wave can publish it after merge.

Acceptance criteria:
- `source/Directory.Build.props` has `<Version>2.0.0-beta.3</Version>`.
- The prerelease suffix is the hyphen form `-beta.3`.
- That is the only version bump. Package pins stay as they are.
- `./bin/dev build` and `ganda repo audit` pass, and `./bin/dev check-version` shows the source version ahead of the feed.

## Session

- Minted by ganda task wave run 20261128T201439Z-9785fe
- Implement oracle 2026-11-29: set `<Version>` to `2.0.0-beta.3`. `ganda repo audit --fix --checks vscode-window-icon` wrote gitignored `.vscode/settings.json` (window title, blur image, peacock color). That file stays untracked because `.gitignore` ignores `.vscode/*` except tasks, launch, extensions, and snippets.

## Results

`source/Directory.Build.props` `<Version>` is `2.0.0-beta.3`. `./bin/dev check-version` reports source `2.0.0-beta.3` and NuGet `2.0.0-beta.2` for `TimeWarp.Terminal` and `TimeWarp.Terminal.Layout`. Release build packed both packages at `2.0.0-beta.3`.

### Gates

- `./bin/dev build`: passed (0 warnings, 0 errors). Packed `TimeWarp.Terminal.2.0.0-beta.3` and `TimeWarp.Terminal.Layout.2.0.0-beta.3`.
- No test file was added or edited. No test covers the `<Version>` property, so no `dotnet run --file` gate applies. CI runs the suite on the pull request.
- `./bin/dev check-version`: passed (exit 0). Source is one prerelease increment ahead of v2.0.0-beta.2.
- `ganda repo audit`: passed (exit 0, 42 passed, 0 failed, 0 warnings) after `--fix --checks vscode-window-icon`. The first run was exit 0 with one advisory warning because gitignored `.vscode/settings.json` was missing.

### How to validate

Smoke: `./bin/dev check-version`
Expect: source version `2.0.0-beta.3`, latest NuGet version `2.0.0-beta.2`, and "Version in source is new — safe to release." `rg '<Version>' source/Directory.Build.props` prints `2.0.0-beta.3`.
