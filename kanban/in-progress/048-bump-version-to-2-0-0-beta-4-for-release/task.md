# Bump version to 2.0.0-beta.4 for release

## Description

Master has two shipping changes since v2.0.0-beta.3: task 040 (`ContinuousIntegrationBuild`
set only for CI Release packs, PR #58) and task 047 (table cells truncate with the single
`…` character, PR #59). `dev check-version` reports source and feed both at 2.0.0-beta.3.

Set `<Version>` in `source/Directory.Build.props` from `2.0.0-beta.3` to `2.0.0-beta.4`.
The prerelease suffix is `-beta.N`, never `+beta.N`. Bump once. The release is cut with
`dev release` from origin-home after this merges and master CI is green; this task does
not tag or publish.

## Requirements

- `source/Directory.Build.props` has `<Version>2.0.0-beta.4</Version>`.
- No other product change. Whatever `ganda repo audit --fix` changes is committed with it.
- No hand commits on the branch after the bump commit that leave the tip unattested.

## Checklist

- [ ] Set `<Version>` to `2.0.0-beta.4`
- [ ] `./bin/dev build` passes
- [ ] `./bin/dev check-version` shows the source version ahead of the feed
- [ ] `ganda repo audit` passes

## Acceptance criteria

- `./bin/dev check-version` reports source `2.0.0-beta.4`, latest NuGet `2.0.0-beta.3`, and that the version is safe to release.

## Notes

- why: Steven 2026-12-03 "release", after 040 and 047 merged
