# Bump version to 2.0.0-beta.8 for release

## Description

`v2.0.0-beta.7` is tagged and published. Task 056 (PR #68) has since bumped the
`TimeWarp.Builder` and `TimeWarp.Flexbox` dependencies, which flow to package consumers.
Bump the version so `dev release` can cut `v2.0.0-beta.8`.

## Requirements

- Change `<Version>` in `source/Directory.Build.props` from `2.0.0-beta.7` to `2.0.0-beta.8`.
- Change nothing else outside this task's kitchen.
- Make no hand commits on the branch after the bump commit: an unattested branch tip
  fails the release job's attestation gate.
- Do not tag or run `dev release`. The release is cut from master after this merges.

## Checklist

- [ ] `<Version>` is `2.0.0-beta.8` in `source/Directory.Build.props`
- [ ] `./bin/dev build` is clean
- [ ] `./bin/dev test` passes

## Session

- Created: c3fe3d02-9176-48b5-bdf1-5b1f9ef6b2d8 (2026-12-09)

## Notes

Same shape as task 055 (the beta.7 bump).
