# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 69689025193d9ce7106ccceffc521364a823c8bb..7f86fc7509dcc98cb4c2dcc319b5ce31d45e5b3d
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 2 | 0 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 0 | 0 |

## Issues


### M1 — Severity: bug — Status: open

- Axis: general
- Location: .editorconfig:417

Violation. Setting IDE1006 to warning breaks the build of test runfiles. Trigger (produced): the constants naming rule covers const locals and requires PascalCase, tests/ inherits EnforceCodeStyleInBuild and TreatWarningsAsErrors, and tests/Directory.Build.props does not exempt IDE1006. Confirmed with one targeted command, `dotnet build tests/layout-03-grow.cs --no-incremental`, run because `./bin/dev build` never compiles tests: it fails with error IDE1006 at tests/layout-03-grow.cs(27,17) `width` and (28,17) `gap`. The same pattern is in tests/ansi-string-utils-01-basic.cs lines 38 (`open`), 39 (`close`), 50, 303, 318 and 333 (`input`); that file was found by search and not built. Impact: `dev test` and the CI workflow should fail on these files. Fix: rename these const locals and their uses to PascalCase, which is what the kept rule asks for and what timewarp-nuru's identical rule uses. Do not suppress IDE1006 for tests. Then run `./bin/dev test` and `./bin/dev verify-samples` and fix any further IDE1006 report. Recurrence: IDE1006 at warning, once every runfile builds with it.

### M2 — Severity: bug — Status: open

- Axis: general
- Location: kanban/in-progress/087-delete-settings-that-do-nothing-and-facts-that-went-stale/work.md:37

Violation. The recorded validation does not cover the change. Trigger (produced): .editorconfig and the root Directory.Build.props apply to tests/ and samples/, but the record holds only self-install, the two-project Release build, --capabilities, an MSBuild property check and the audit. It gives 'No test files changed and no test references TestCommand' in place of a test run, which overlooks that the analyzer severity change affects every test and sample compile. Impact: the claim that the naming rules were kept after a clean build holds only for the source projects, and M1 went unseen. Fix: after fixing M1, run `./bin/dev test` and `./bin/dev verify-samples`, record both commands and their outcomes under How to validate, and correct the clean-build statement in Results to name what was built. Recurrence: CI runs both suites, so the record should too when a repo-wide analyzer setting changes.

## Reviewer summary

Round 1 review of 7f86fc7: two open bugs, so the task needs a fix pass.

The deletions and comment corrections match the card and the implementer's restatement; I found no misread. The problem is IDE1006. Setting it to warning also affects tests/, because warnings are errors there. A targeted build of tests/layout-03-grow.cs fails with two IDE1006 errors. tests/ansi-string-utils-01-basic.cs has six more lowercase local constants that break the same rule; I did not build that file. As it stands, `dev test` and the CI pipeline should fail.

The recorded results missed this because `./bin/dev build` compiles only the two source projects, and neither `dev test` nor `dev verify-samples` is recorded.

I ran one targeted command, `dotnet build tests/layout-03-grow.cs --no-incremental`, to check the suspected IDE1006 break. I did not run the full build, the test suite, sample verification or the audit. Other IDE1006 violations in tests or samples may surface when the fix pass runs the full suites. I added a short review note to work.md and left it unstaged.

## Reviewer detail

fix pass needed for open findings M1, M2
