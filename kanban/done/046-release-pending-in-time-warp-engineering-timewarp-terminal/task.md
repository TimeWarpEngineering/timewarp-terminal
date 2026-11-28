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
- `<Version>` is bumped once. `ganda repo audit --fix` also moves stale dev pins; that is not a second product-version bump.
- `./bin/dev build` and `ganda repo audit` pass, and `./bin/dev check-version` shows the source version ahead of the feed.

## Session

- Minted by ganda task wave run 20261128T201439Z-9785fe
- Implement oracle 2026-11-29: set `<Version>` to `2.0.0-beta.3`. `ganda repo audit --fix --checks vscode-window-icon` wrote gitignored `.vscode/settings.json` (window title, blur image, peacock color). That file stays untracked because `.gitignore` ignores `.vscode/*` except tasks, launch, extensions, and snippets.
- The version commit's attest hook failed `package-pin-currency`. `ganda repo audit --fix` moved TimeWarp.Amuru and TimeWarp.Amuru.Tools 3.0.0-beta.10 to 3.0.0-beta.11, TimeWarp.Build.Tasks 2.0.1-beta.1 to 2.0.1-beta.2, and TimeWarp.Nuru and TimeWarp.Nuru.DevCli 4.0.0-beta.17 to 4.0.0-beta.18. The Amuru comment in `Directory.Packages.props` now names beta.11.
- Implement oracle: implemented by implementer-cursor (cursor, vendor xai, model grok-4.7-high), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-11-28T20:49:57Z
- Review oracle 2026-11-29: tw-implementation-review, effort 1, roster general (Claude Opus 5.5), turn cap 80, session id not exposed. Round 1 clean.
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 3d15449e-31a8-42c2-8fdb-0e305e2764af, max-turns 80, artifacts general.md, merged.md, disposition.md — 2026-11-28T20:50:59Z

## Results

`source/Directory.Build.props` `<Version>` is `2.0.0-beta.3` (one bump). `./bin/dev check-version` reports source `2.0.0-beta.3` and NuGet `2.0.0-beta.2` for `TimeWarp.Terminal` and `TimeWarp.Terminal.Layout`. Release build packed both packages at `2.0.0-beta.3`. Audit also moved the five stale dev pins listed under Session. Dev-cli compiled against those pins.

### Gates

- `./bin/dev build`: passed (0 warnings, 0 errors) after the pin bump. Packed `TimeWarp.Terminal.2.0.0-beta.3` and `TimeWarp.Terminal.Layout.2.0.0-beta.3`.
- No test file was added or edited. No test covers `<Version>` or the central pins, so no `dotnet run --file` test gate applies. CI runs the suite on the pull request.
- `dotnet run --file tools/dev-cli/dev.cs -- --capabilities`: passed (exit 0). Dev-cli compiled and listed its routes against Amuru 3.0.0-beta.11 and Nuru 4.0.0-beta.18.
- `./bin/dev check-version`: passed (exit 0). Source is one prerelease increment ahead of v2.0.0-beta.2.
- `ganda repo audit`: passed (exit 0, 42 passed, 0 failed, 0 warnings) after `ganda repo audit --fix` moved the five pins. The earlier attest failure was `package-pin-currency`. `vscode-window-icon` was an advisory on the first run; `--fix` wrote the gitignored settings file.

### How to validate

Smoke: `./bin/dev check-version`
Expect: source version `2.0.0-beta.3`, latest NuGet version `2.0.0-beta.2`, and "Version in source is new — safe to release." `rg '<Version>' source/Directory.Build.props` prints `2.0.0-beta.3`.

### Review disposition

- Rounds: 1, effort 1, roster: general.
- Final counts: bug 0, suggestion 0, nit 0 (0 open, 0 fixed, 0 wontfix).
- Disposition: clean.
- Paths: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/disposition.md`.

## Review

- Round 1: Done
