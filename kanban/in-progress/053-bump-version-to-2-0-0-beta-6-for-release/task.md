# Bump version to 2.0.0-beta.6 for release

## Description

Master has two shipping changes since v2.0.0-beta.5: task 051 (tables render at natural
width when output is redirected, PR #63) and task 052 (`TableBuilder` column role presets,
`ColumnDrop`, and the `WindowWidth` below 1 fallback in `WriteTable`, PR #64).
Source and feed are both at 2.0.0-beta.5.

Set `<Version>` in `source/Directory.Build.props` from `2.0.0-beta.5` to `2.0.0-beta.6`.
The prerelease suffix is `-beta.N`, never `+beta.N`. Bump once. The release is cut with
`dev release` from origin-home after this merges and master CI is green; this task does
not tag or publish.

## Requirements

- `source/Directory.Build.props` has `<Version>2.0.0-beta.6</Version>`.
- No other product change. Whatever `ganda repo audit --fix` changes is committed with it.
- No hand commits on the branch after the bump commit that leave the tip unattested.

## Checklist

- [ ] Set `<Version>` to `2.0.0-beta.6`
- [ ] `./bin/dev build` passes
- [ ] `./bin/dev check-version` shows the source version ahead of the feed
- [ ] `ganda repo audit` passes

## Acceptance criteria

- `./bin/dev check-version` reports source `2.0.0-beta.6`, latest NuGet `2.0.0-beta.5`, and that the version is safe to release.

## Notes

- Task 052 already moved the whole repo, samples included, onto the `TimeWarp.SourceGenerators` 1.0.0-beta.21 analyzers. A new analyzer error here would be a new package bump from `ganda repo audit --fix`, not this task's edit.
- Follow-up consumer: `timewarp-ganda` task 795 adopts the 052 APIs once this version is on the feed.
- why: Steven 2026-12-05 "release 2.0.0-beta.6", after 052 merged

## Session

- Created: Claude Fable 5.2 (2026-12-05)

## Results
