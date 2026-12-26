# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 90205f7279b998c28ef841500fc83df6a06b15ae..c487333fcbaac0135bace79c6e3ea7674f2d637b
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: bug — Status: open

- Location: tests/runner/run-tests.cs:6

Violation. The runner references $(SourceDirectory)timewarp-terminal-layout/timewarp-terminal-layout.csproj, which no longer exists on master. Trigger (produced): task 098 merged as PR #93 at 2026-12-26T20:43:07Z and deleted that project; its head 536c399 has no files under source/timewarp-terminal-layout/. It updated the test files that named the project, but could not update this new runner. Impact: once this branch is merged with current master, the runner cannot load the project, so `dev test` and the CI pipeline fail before any test runs. Fix: bring in current master and delete the runner's #:project line. Do not repoint it: the included test files already declare their own projects. Also delete the runner's AssemblyName property and its two TimeWarp.Amuru package lines, which repeat terminal-static-02-properties.cs and continuous-integration-build-01-gate.cs. Keep DefineConstants and #:include. Then re-run the combined runner and record the result. Recurrence: with each directive declared only in the test file that needs it, a project move cannot leave the runner behind. Targeted command: `dotnet run --file` on a throwaway runfile in /tmp whose only directives were DefineConstants and #:include ../*.cs. Reason: to check whether directives in included files reach the entry program. It built and ran with the included file's #:project and AssemblyName applied. The sample did not cover #:package, so confirm those two deletions with the re-run.

### M2 — Severity: suggestion — Status: open

- Location: kanban/in-progress/094-run-the-tests-in-one-program/work.md:27

Opportunity. The recorded validation does not cover the changed command. Trigger (produced): this change rewrites the TestCommand handler in tools/dev-cli/endpoints/test.cs, but Results lists only direct runs of the runner, two standalone files, the build and the audit. Coverage is left to CI, which has not run on this branch. Impact: nothing on record shows that `dev test` launches the runner, or that --coverage still writes artifacts/coverage/coverage.cobertura.xml from the combined process. Fix: after the M1 fix, run `./bin/dev test --coverage` with a dev CLI built from this branch (it runs the plain `dev test` inside it). Record the pass count, the elapsed time and that the Cobertura file contains TimeWarp.Terminal, and list the command under How to validate. For comparison, master CI run 52004149506 took about 164 seconds for the 55 separate files under coverage (20:29:03 to 20:31:47 UTC). Recurrence: CI runs this same path on every pull request.

## Reviewer notes

Reviewed the full diff at c487333 against the task and the goal restatement: the new runner, the test endpoint, the tests .editorconfig, the two test renames and the recorded Results.

Suite coverage: all 55 top-level test files contain the JARIBU_MULTI guard, and there are 56 RegisterTests calls, matching the 56 suites recorded.

Endpoint: a nonzero runner exit still throws, cancellation is passed through, and the coverage wrapper still calls the inner `dev test`. The coverage module filter does not match the TimeWarp.Terminal.Tests assembly. The per-file failure list is gone, which is expected with one program.

Assembly name: TimeWarp.Terminal.Tests is needed for the existing InternalsVisibleTo grant, and terminal-static-02-properties.cs already declares it.

Style settings: the tests .editorconfig changes the namespace and using-placement preferences and keeps their severities. The file and the task notes state the reason, so this is a deliberate change and not a silenced check.

Stale builds: a throwaway sample showed that adding or editing an included file is picked up on the next run.

Dependency on 093: the static Terminal.CancelKeyPress is gone from source; only the instance members remain.

Conclusion: the design is sound, but the runner's explicit layout project reference breaks against current master (M1), and the changed command has no recorded run (M2). The restatement matches the task.
