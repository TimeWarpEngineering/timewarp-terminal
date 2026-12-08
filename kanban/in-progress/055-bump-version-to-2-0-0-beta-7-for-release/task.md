# Bump version to 2.0.0-beta.7 for release

## Description

Master has one shipping change since v2.0.0-beta.6: task 054 (multi-line word wrapping, `MaxLines`, explicit newline handling, `TableBuilder` column preset wrapping defaults, and `TimeWarp.Terminal.Layout` natural-width deduplication, PR #66).
Source and feed are both at `2.0.0-beta.6`.

Set `<Version>` in `source/Directory.Build.props` from `2.0.0-beta.6` to `2.0.0-beta.7`.
The prerelease suffix is `-beta.N`, never `+beta.N`. Bump once. The release is cut with `dev release` from origin-home after this merges and master CI is green; this task does not tag or publish.

## Goal (implementer restatement)

Prepare the 2.0.0-beta.7 release of TimeWarp.Terminal and TimeWarp.Terminal.Layout by changing `<Version>` in `source/Directory.Build.props` from `2.0.0-beta.6` to `2.0.0-beta.7` and nothing else in product code. Done when the build passes and `./bin/dev check-version` reports source `2.0.0-beta.7` against latest NuGet `2.0.0-beta.6` as safe to release. Tagging and publishing are out of scope (`dev release` runs from origin-home after merge).

## Requirements

- `source/Directory.Build.props` has `<Version>2.0.0-beta.7</Version>`.
- No other product change. Whatever `ganda repo audit --fix` changes is committed with it.
- No hand commits on the branch after the bump commit that leave the tip unattested.

## Checklist

- [x] Set `<Version>` to `2.0.0-beta.7` in `source/Directory.Build.props`
- [x] `./bin/dev build` passes
- [x] `./bin/dev check-version` shows source `2.0.0-beta.7`, latest NuGet `2.0.0-beta.6`, and safe to release
- [ ] `ganda repo audit` passes

## Acceptance criteria

- `./bin/dev check-version` reports source `2.0.0-beta.7`, latest NuGet `2.0.0-beta.6`, and that the version is safe to release.
- `./bin/dev build` and `ganda repo audit` pass.

## Session

- Created: 2878466 (2026-12-08)
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 9d5968ad-e9ab-4fb6-8c81-c613b205222e, max-turns 500, Done — 2026-12-08T13:04:10Z
- Review oracle: round 1 reviewed by reviewer-claude (claude, vendor anthropic, model claude-fable-5-2), effort 1, roster general, max-turns 80, disposition clean, 0 open — 2026-12-08
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-fable-5-2, response model claude-fable-5-2), session 33b18b10-65e1-4f30-996a-28db30db9b3c, max-turns 80, artifacts general.md, merged.md, disposition.md — 2026-12-08T13:05:06Z

## Results

Bumps the package version in `source/Directory.Build.props` from `2.0.0-beta.6` to `2.0.0-beta.7` so the next beta can be cut with `dev release` after merge. The release ships task 054 (multi-line word wrapping, `MaxLines`, explicit newline handling, `TableBuilder` column wrapping defaults, and Layout natural-width deduplication, PR #66). No other product change.

Gates:

- `./bin/dev build`: passed (0 warnings, 0 errors).
- Tests: none run; the change edits only the version property and no test file covers it. CI runs the full suite.
- `./bin/dev check-version`: source `2.0.0-beta.7`, latest NuGet `2.0.0-beta.6`, "Version in source is new — safe to release" (TimeWarp.Terminal, TimeWarp.Terminal.Layout).
- `ganda repo audit`: left to the host audit step.

Review:

- Rounds: 1. Effort 1, roster `general` (reviewer-claude, claude-fable-5-2).
- Counts (final): bug 0 open / 0 fixed / 0 wontfix; suggestion 0 / 0 / 0; nit 0 / 0 / 0.
- Disposition: `clean`. No findings raised, no wontfix, no escalation.
- The reviewer ran no gate and no targeted command; it read the diff and this record.
- Paths: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/disposition.md`.

### How to validate

- Smoke: `./bin/dev check-version`
- Expect: `Version in source: 2.0.0-beta.7`, `Latest NuGet version: 2.0.0-beta.6`, and `safe to release`.
- Smoke: `./bin/dev build`
- Expect: build succeeds with 0 errors.

## Review

- Round 1: Done

## Notes

- why: Steven 2026-12-08 "cut next beta", after task 054 (PR #66) merged.
