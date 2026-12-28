# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 2ed9cc74d407ca790694df03adeeec3c9cacdcad..1dff921f2cf109a852354c20c30440d1b59036d3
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
- Location: tools/dev-cli/endpoints/test.cs:76

Violation. The Amuru.Tools beta.19 bump breaks `dev test --coverage`, which CI runs as step 3 of `dev workflow`. Trigger (produced): any `dev test --coverage` run or any CI build. RunWithCoverageAsync passes a leading "--" to DotNet.Tool().Run("dotnet-coverage").WithArguments(...). In beta.18, DotNetToolRunBuilder.Build appended the arguments as given. In beta.19 it calls DotNetArguments.Build(..., separate: true), which inserts its own "--" before forwarded arguments. The command becomes `dotnet tool run dotnet-coverage -- -- collect ...`, and the tool receives a literal "--" first. Impact: the coverage step throws "Tests failed!" before any test runs, so CI fails. It still compiles, so the build did not catch it. Targeted command, run to confirm this one suspected bug: `dotnet tool run dotnet-coverage -- -- collect --nologo --disable-console-output --settings tests/coverage.runsettings --output-format cobertura --output <tmp> -- dotnet --version` exited 1 with "Unrecognized command or argument 'collect'". The same command with a single "--" exited 0 and wrote the report. Fix: delete the first "--" element (line 76) from the arguments array. Keep the second "--" at line 86, which separates the inner command for dotnet-coverage. Recurrence: the CI coverage step catches it in this repo. In Amuru, WithArguments on the tool-run builder could reject a leading "--".

### M2 — Severity: suggestion — Status: open

- Axis: general
- Location: kanban/in-progress/102-refresh-outdated-nu-get-packages-in-time-warp-engineering-timewarp-terminal/work.md:30

Opportunity. The recorded validation does not cover the changed commands. Trigger (produced): the change edits the launch path in test.cs and verify-samples.cs, and it bumps an analyzer package that the root Directory.Build.props applies to every test and sample. The record lists only a library build, a `--capabilities` smoke, one test file and the audit. Impact: `dev test`, `dev test --coverage` and `dev verify-samples` have no recorded run, the other test files and all samples have no recorded compile against SourceGenerators beta.24, and M1 went unnoticed. Fix: after fixing M1, run `./bin/dev test --coverage` and `./bin/dev verify-samples` with a dev CLI rebuilt from this branch, then record the commands and results under `### How to validate`. Recurrence: CI runs both paths through `dev workflow`.

## Reviewer summary

Round 1 review of task 102 found one bug and one gap in the validation record. Both are open, so this needs a fix pass.

The three version pins match the task. The 2.0.0-beta.12 version change is the one the task allows: tag v2.0.0-beta.11 exists and origin/master is still on beta.11. I decompiled Amuru.Tools beta.18 and beta.19 to check the three CLI edits. RunTarget.File still emits --file, and the numeric Download overload still passes the run id, so all three are correct.

The bug (M1) is in a call site the change did not touch. In beta.19, DotNetToolRunBuilder adds its own "--" before forwarded arguments. `dev test --coverage` already passes a leading "--", so dotnet-coverage now receives a literal "--" and exits 1. CI runs this path as step 3 of `dev workflow`, so the PR's CI should fail there.

The gap (M2) is that work.md records no run of `dev test`, `dev test --coverage` or `dev verify-samples`, although the change edits two of those commands. Running the coverage command would have exposed M1.

I ran one targeted command to confirm M1, the pinned dotnet-coverage tool with a doubled and then a single separator. The doubled form exited 1 with "Unrecognized command or argument 'collect'". The single form exited 0 and wrote its report. I did not run the build, tests, audit or hooks.

The NuGet push API key also moved in beta.19, from --api-key to the NUGET_API_KEY environment variable. The NuGet assemblies in the installed SDK 11.0.101 contain that variable name, so I raised no finding, but I did not test a push. The implementer's goal restatement matches the task, so there is no misread to record. I edited no kitchen files, and no disposition is recorded because findings are open.

## Reviewer detail

fix pass needed for open findings M1, M2
