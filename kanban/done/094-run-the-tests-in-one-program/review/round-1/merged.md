# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 90205f7279b998c28ef841500fc83df6a06b15ae..c487333fcbaac0135bace79c6e3ea7674f2d637b
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 1 | 0 | 0 |
| suggestion | 1 | 0 | 0 |
| nit | 0 | 0 | 0 |

## Issues


### M1 — Severity: bug — Status: open

- Axis: general
- Location: tests/runner/run-tests.cs:6

Violation. The runner references $(SourceDirectory)timewarp-terminal-layout/timewarp-terminal-layout.csproj, which no longer exists on master. Trigger (produced): task 098 merged as PR #93 at 2026-12-26T20:43:07Z and deleted that project; its head 536c399 has no files under source/timewarp-terminal-layout/. It updated the test files that named the project, but could not update this new runner. Impact: once this branch is merged with current master, the runner cannot load the project, so `dev test` and the CI pipeline fail before any test runs. Fix: bring in current master and delete the runner's #:project line. Do not repoint it: the included test files already declare their own projects. Also delete the runner's AssemblyName property and its two TimeWarp.Amuru package lines, which repeat terminal-static-02-properties.cs and continuous-integration-build-01-gate.cs. Keep DefineConstants and #:include. Then re-run the combined runner and record the result. Recurrence: with each directive declared only in the test file that needs it, a project move cannot leave the runner behind. Targeted command: `dotnet run --file` on a throwaway runfile in /tmp whose only directives were DefineConstants and #:include ../*.cs. Reason: to check whether directives in included files reach the entry program. It built and ran with the included file's #:project and AssemblyName applied. The sample did not cover #:package, so confirm those two deletions with the re-run.

### M2 — Severity: suggestion — Status: open

- Axis: general
- Location: kanban/in-progress/094-run-the-tests-in-one-program/work.md:27

Opportunity. The recorded validation does not cover the changed command. Trigger (produced): this change rewrites the TestCommand handler in tools/dev-cli/endpoints/test.cs, but Results lists only direct runs of the runner, two standalone files, the build and the audit. Coverage is left to CI, which has not run on this branch. Impact: nothing on record shows that `dev test` launches the runner, or that --coverage still writes artifacts/coverage/coverage.cobertura.xml from the combined process. Fix: after the M1 fix, run `./bin/dev test --coverage` with a dev CLI built from this branch (it runs the plain `dev test` inside it). Record the pass count, the elapsed time and that the Cobertura file contains TimeWarp.Terminal, and list the command under How to validate. For comparison, master CI run 52004149506 took about 164 seconds for the 55 separate files under coverage (20:29:03 to 20:31:47 UTC). Recurrence: CI runs this same path on every pull request.

## Reviewer summary

Round 1 needs a fix pass: one bug and one suggestion are open.

The approach is right. `dev test` now runs one Jaribu program instead of 55 processes. All 55 files carry the standalone guard, and there are 56 suite registrations, matching the 56 suites and 514 tests in Results. The two test renames keep their assertions, and a failing run still fails the command.

M1 (bug): the runner names the layout project directly. Task 098 merged as PR #93 during this review and deleted that project, so the runner cannot build once this branch is on current master. The line is redundant because the included test files already declare what they need, so the fix is to delete it.

M2 (suggestion): Results never records a run of the changed command itself, `./bin/dev test`, with or without `--coverage`.

I did not run the build, the test suite or the audit. I ran one small throwaway sample in /tmp to check two things. Added and edited test files are picked up on the next run, and directives in included files apply to the runner. My first attempt at the sample failed on a wrong path in the sample itself. I removed the sample afterwards.

Baseline for the speed question: the last master CI run (52004149506) spent about 164 seconds running the 55 files under coverage. The new local combined run took 93.8 seconds including compilation. Those are different machines and only one had coverage on, so the speedup is unproven until this branch runs in CI.

The implementer's goal restatement matches the task, so I recorded no misread. I added a short round 1 note to `work.md` and left it unstaged.

## Reviewer detail

fix pass needed for open findings M1, M2
