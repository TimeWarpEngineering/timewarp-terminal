# Bump version to 2.0.0-beta.5 for release

## Description

Master has one shipping change since v2.0.0-beta.4: task 049 (table column widths from a
TimeWarp.Flexbox row, plus `TableColumn.Shrink` and `TableColumn.DropPriority`, PR #61).
Source and feed are both at 2.0.0-beta.4.

Set `<Version>` in `source/Directory.Build.props` from `2.0.0-beta.4` to `2.0.0-beta.5`.
The prerelease suffix is `-beta.N`, never `+beta.N`. Bump once. The release is cut with
`dev release` from origin-home after this merges and master CI is green; this task does
not tag or publish.

## Requirements

- `source/Directory.Build.props` has `<Version>2.0.0-beta.5</Version>`.
- No other product change. Whatever `ganda repo audit --fix` changes is committed with it.
- No hand commits on the branch after the bump commit that leave the tip unattested.

## Checklist

- [ ] Set `<Version>` to `2.0.0-beta.5`
- [ ] `./bin/dev build` passes
- [ ] `./bin/dev check-version` shows the source version ahead of the feed
- [ ] `ganda repo audit` passes

## Acceptance criteria

- `./bin/dev check-version` reports source `2.0.0-beta.5`, latest NuGet `2.0.0-beta.4`, and that the version is safe to release.

## Notes

- Core `TimeWarp.Terminal` now depends on `TimeWarp.Flexbox`; confirm the packed nuspec lists it.
- why: Steven 2026-12-03 "release and then file follow up in ganda", after 049 merged
