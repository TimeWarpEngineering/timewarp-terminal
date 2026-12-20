# Work — 059 Refresh outdated NuGet packages

## Goal (implementer restatement)

- Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-terminal (filter TimeWarp.Nuru*).
- Bump TimeWarp.Nuru 4.0.0-beta.21 -> 4.0.0-beta.26 (dev-only: tools/dev-cli/Directory.Build.props).
- Bump TimeWarp.Nuru.DevCli 4.0.0-beta.21 -> 4.0.0-beta.26 (dev-only: tools/dev-cli/Directory.Build.props).
- Do not change <Version> in source/Directory.Build.props (no release of this repo).
- After the bump, build. Commit the bump.
- For each new diagnostic id run `ganda repo fix <ID> --dry-run`; apply shipped code fixes with `ganda repo fix <ID>` and commit; hand-fix ids with no code fix and leftover sites; hand-fix text-deleting fixes (TWA0053).
- Edit Directory.Packages.props in this repo only.

## Spec corrections

- Original: "Edit Directory.Packages.props in this repo only." / Outdated list names only TimeWarp.Nuru and TimeWarp.Nuru.DevCli.
  Change: also bump TimeWarp.Amuru and TimeWarp.Amuru.Tools 3.0.0-beta.12 -> 3.0.0-beta.15 in the same Directory.Packages.props. TimeWarp.Nuru 4.0.0-beta.26 depends on TimeWarp.Amuru >= 3.0.0-beta.15, and the dev-cli restore failed with NU1605 (package downgrade, warning as error) at beta.12. Tools stays in lockstep with Amuru. Goal unchanged: dev-only bump, no release.

## Results

Bumps the dev-only TimeWarp.Nuru and TimeWarp.Nuru.DevCli pins from 4.0.0-beta.21 to 4.0.0-beta.26 in Directory.Packages.props. Nuru beta.26 requires TimeWarp.Amuru >= 3.0.0-beta.15, so TimeWarp.Amuru and TimeWarp.Amuru.Tools move from 3.0.0-beta.12 to 3.0.0-beta.15 as well (the dev-cli restore failed NU1605 otherwise). The bump raised no new diagnostics in the product build or the dev-cli build, so no `ganda repo fix` run was needed. source/Directory.Build.props <Version> is unchanged: no release.

### How to validate

Smoke: `./bin/dev build` and `dotnet run --file tools/dev-cli/dev.cs -- self-install` from the task worktree.
Expect: both succeed with 0 warnings and 0 errors; `./bin/dev --version` runs from the rebuilt binary.

Gates run on this tree:

- `./bin/dev build` — succeeded, 0 warnings, 0 errors.
- `dotnet run --file tools/dev-cli/dev.cs -- self-install` (dev-cli is the only Nuru consumer; the solution build does not compile it) — succeeded with Nuru/DevCli beta.26 and Amuru beta.15, 0 warnings. First attempt with Amuru beta.12 failed NU1605; fixed by the Amuru bump.
- New diagnostic ids after the bump: none, so no `ganda repo fix <ID>` runs.
- `dotnet run --file tests/continuous-integration-build-01-gate.cs` (no test file edited; this runfile consumes the bumped Amuru pins) — 5/5 passed.
- `ganda repo audit --fix` — pass: 44 passed, 0 failed, 0 warnings; no files changed.
