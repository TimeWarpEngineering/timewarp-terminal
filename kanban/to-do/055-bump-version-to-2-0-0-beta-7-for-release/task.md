# Bump version to 2.0.0-beta.7 for release

## Description

Master has one shipping change since v2.0.0-beta.6: task 054 (multi-line word wrapping, `MaxLines`, explicit newline handling, `TableBuilder` column preset wrapping defaults, and `TimeWarp.Terminal.Layout` natural-width deduplication, PR #66).
Source and feed are both at `2.0.0-beta.6`.

Set `<Version>` in `source/Directory.Build.props` from `2.0.0-beta.6` to `2.0.0-beta.7`.
The prerelease suffix is `-beta.N`, never `+beta.N`. Bump once. The release is cut with `dev release` from origin-home after this merges and master CI is green; this task does not tag or publish.

## Requirements

- `source/Directory.Build.props` has `<Version>2.0.0-beta.7</Version>`.
- No other product change. Whatever `ganda repo audit --fix` changes is committed with it.
- No hand commits on the branch after the bump commit that leave the tip unattested.

## Checklist

- [ ] Set `<Version>` to `2.0.0-beta.7` in `source/Directory.Build.props`
- [ ] `./bin/dev build` passes
- [ ] `./bin/dev check-version` shows source `2.0.0-beta.7`, latest NuGet `2.0.0-beta.6`, and safe to release
- [ ] `ganda repo audit` passes

## Acceptance criteria

- `./bin/dev check-version` reports source `2.0.0-beta.7`, latest NuGet `2.0.0-beta.6`, and that the version is safe to release.
- `./bin/dev build` and `ganda repo audit` pass.

## Session

- Created: 2878466 (2026-12-08)

## Notes

- why: Steven 2026-12-08 "cut next beta", after task 054 (PR #66) merged.
