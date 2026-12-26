# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 69689025193d9ce7106ccceffc521364a823c8bb..7f86fc7509dcc98cb4c2dcc319b5ce31d45e5b3d
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: bug — Status: open

- Location: .editorconfig:417

Violation. Setting IDE1006 to warning breaks the build of test runfiles. Trigger (produced): the constants naming rule covers const locals and requires PascalCase, tests/ inherits EnforceCodeStyleInBuild and TreatWarningsAsErrors, and tests/Directory.Build.props does not exempt IDE1006. Confirmed with one targeted command, `dotnet build tests/layout-03-grow.cs --no-incremental`, run because `./bin/dev build` never compiles tests: it fails with error IDE1006 at tests/layout-03-grow.cs(27,17) `width` and (28,17) `gap`. The same pattern is in tests/ansi-string-utils-01-basic.cs lines 38 (`open`), 39 (`close`), 50, 303, 318 and 333 (`input`); that file was found by search and not built. Impact: `dev test` and the CI workflow should fail on these files. Fix: rename these const locals and their uses to PascalCase, which is what the kept rule asks for and what timewarp-nuru's identical rule uses. Do not suppress IDE1006 for tests. Then run `./bin/dev test` and `./bin/dev verify-samples` and fix any further IDE1006 report. Recurrence: IDE1006 at warning, once every runfile builds with it.

### M2 — Severity: bug — Status: open

- Location: kanban/in-progress/087-delete-settings-that-do-nothing-and-facts-that-went-stale/work.md:37

Violation. The recorded validation does not cover the change. Trigger (produced): .editorconfig and the root Directory.Build.props apply to tests/ and samples/, but the record holds only self-install, the two-project Release build, --capabilities, an MSBuild property check and the audit. It gives 'No test files changed and no test references TestCommand' in place of a test run, which overlooks that the analyzer severity change affects every test and sample compile. Impact: the claim that the naming rules were kept after a clean build holds only for the source projects, and M1 went unseen. Fix: after fixing M1, run `./bin/dev test` and `./bin/dev verify-samples`, record both commands and their outcomes under How to validate, and correct the clean-build statement in Results to name what was built. Recurrence: CI runs both suites, so the record should too when a repo-wide analyzer setting changes.

## Reviewer notes

Reviewed the full product diff against the card, the implementer restatement, the current tree and the recorded results.

Confirmed by reading: only tools/dev-cli references Nuru, and its own props file still sets InterceptorsNamespaces, so the root copy was redundant. The pinned DevCli beta.31 source says a legacy checkVersionStrategy key is ignored, and it uses a JsonSerializerContext, which supports removing IL2026 and IL3050. The combined ContinuousIntegrationBuild condition is equivalent to the two it replaces. The telemetry.md and test.cs wording no longer carries counts or lists that go stale. The suppression baseline shrinks in step with the removed suppressions. Amuru still depends on TimeWarp.Terminal, so the shortened package comment holds. The successful AOT publish without the five suppressions is taken from the implementer's record; I did not rerun it.

The defect is IDE1006 at warning. It is enforced in tests/ as an error, and a targeted build of one test runfile fails (M1). The recorded validation never compiled tests or samples (M2). No misread of the task was found.
