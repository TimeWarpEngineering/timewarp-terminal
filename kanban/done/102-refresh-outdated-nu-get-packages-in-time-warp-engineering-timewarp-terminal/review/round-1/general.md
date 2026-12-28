# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 2ed9cc74d407ca790694df03adeeec3c9cacdcad..1dff921f2cf109a852354c20c30440d1b59036d3
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: bug — Status: open

- Location: tools/dev-cli/endpoints/test.cs:76

Violation. The Amuru.Tools beta.19 bump breaks `dev test --coverage`, which CI runs as step 3 of `dev workflow`. Trigger (produced): any `dev test --coverage` run or any CI build. RunWithCoverageAsync passes a leading "--" to DotNet.Tool().Run("dotnet-coverage").WithArguments(...). In beta.18, DotNetToolRunBuilder.Build appended the arguments as given. In beta.19 it calls DotNetArguments.Build(..., separate: true), which inserts its own "--" before forwarded arguments. The command becomes `dotnet tool run dotnet-coverage -- -- collect ...`, and the tool receives a literal "--" first. Impact: the coverage step throws "Tests failed!" before any test runs, so CI fails. It still compiles, so the build did not catch it. Targeted command, run to confirm this one suspected bug: `dotnet tool run dotnet-coverage -- -- collect --nologo --disable-console-output --settings tests/coverage.runsettings --output-format cobertura --output <tmp> -- dotnet --version` exited 1 with "Unrecognized command or argument 'collect'". The same command with a single "--" exited 0 and wrote the report. Fix: delete the first "--" element (line 76) from the arguments array. Keep the second "--" at line 86, which separates the inner command for dotnet-coverage. Recurrence: the CI coverage step catches it in this repo. In Amuru, WithArguments on the tool-run builder could reject a leading "--".

### M2 — Severity: suggestion — Status: open

- Location: kanban/in-progress/102-refresh-outdated-nu-get-packages-in-time-warp-engineering-timewarp-terminal/work.md:30

Opportunity. The recorded validation does not cover the changed commands. Trigger (produced): the change edits the launch path in test.cs and verify-samples.cs, and it bumps an analyzer package that the root Directory.Build.props applies to every test and sample. The record lists only a library build, a `--capabilities` smoke, one test file and the audit. Impact: `dev test`, `dev test --coverage` and `dev verify-samples` have no recorded run, the other test files and all samples have no recorded compile against SourceGenerators beta.24, and M1 went unnoticed. Fix: after fixing M1, run `./bin/dev test --coverage` and `./bin/dev verify-samples` with a dev CLI rebuilt from this branch, then record the commands and results under `### How to validate`. Recurrence: CI runs both paths through `dev workflow`.

## Reviewer notes

Reviewed the full product diff (Directory.Packages.props, source/Directory.Build.props and three dev CLI endpoints) against task.md, the goal restatement and the recorded results. Also reviewed the unchanged Amuru call sites the bump reaches: build, tool restore and run, NuGet push, msbuild property reads, and the gh run and api calls. Compared the decompiled Amuru.Tools beta.18 and beta.19 builders for behavior changes that still compile. The pins, the audit-written version and the three edited call sites are correct, and no WithFile call remains. The unchanged coverage call in test.cs is broken by the separator beta.19 now adds (M1, confirmed with one targeted command). The validation record does not exercise the test, coverage or sample commands (M2). The NuGet push key now travels in NUGET_API_KEY; the installed SDK 11.0.101 NuGet assemblies contain that name, so no finding was raised, and a push was not tested. The restatement matches the task.
