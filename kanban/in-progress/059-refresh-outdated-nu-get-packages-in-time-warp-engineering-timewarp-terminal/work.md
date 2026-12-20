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

- Original: "Do not change <Version> in source/Directory.Build.props: the wave merges this task and does not release this repo."
  Change: `ganda repo audit --fix` (check `released-version`) bumped <Version> 2.0.0-beta.8 -> 2.0.0-beta.9 because 2.0.0-beta.8 is already released; the host audit fails without it. Kept per the audit-fixes-are-policy rule. This sets the next version only; nothing is released. The same audit (`package-pin-currency`) also bumped TimeWarp.Jaribu 1.0.0-beta.20 -> 1.0.0-beta.23.

## Results

Bumps the dev-only TimeWarp.Nuru and TimeWarp.Nuru.DevCli pins from 4.0.0-beta.21 to 4.0.0-beta.26 in Directory.Packages.props. Nuru beta.26 requires TimeWarp.Amuru >= 3.0.0-beta.15, so TimeWarp.Amuru and TimeWarp.Amuru.Tools move from 3.0.0-beta.12 to 3.0.0-beta.15 as well (the dev-cli restore failed NU1605 otherwise). The bump raised no new diagnostics in the product build or the dev-cli build, so no `ganda repo fix` run was needed. `ganda repo audit --fix` also bumped TimeWarp.Jaribu to 1.0.0-beta.23 and moved source/Directory.Build.props <Version> to 2.0.0-beta.9 because 2.0.0-beta.8 is already released; this sets the next version and does not release anything.

### How to validate

Smoke: `./bin/dev build` and `dotnet run --file tools/dev-cli/dev.cs -- self-install` from the task worktree.
Expect: both succeed with 0 warnings and 0 errors; `./bin/dev --version` runs from the rebuilt binary.

Gates run on this tree:

- `./bin/dev build` — succeeded, 0 warnings, 0 errors.
- `dotnet run --file tools/dev-cli/dev.cs -- self-install` (dev-cli is the only Nuru consumer; the solution build does not compile it) — succeeded with Nuru/DevCli beta.26 and Amuru beta.15, 0 warnings. First attempt with Amuru beta.12 failed NU1605; fixed by the Amuru bump.
- New diagnostic ids after the bump: none, so no `ganda repo fix <ID>` runs.
- `dotnet run --file tests/continuous-integration-build-01-gate.cs` (no test file edited; this runfile consumes the bumped Amuru pins) — 5/5 passed.
- `ganda repo audit --fix` (first run) — pass: 44 passed, 0 failed, 0 warnings; it changed files: `package-pin-currency` bumped TimeWarp.Jaribu 1.0.0-beta.20 -> 1.0.0-beta.23 and `released-version` bumped source/Directory.Build.props <Version> 2.0.0-beta.8 -> 2.0.0-beta.9 (beta.8 already released). Committed.
- After those audit fixes: `./bin/dev build` — succeeded, 0 warnings, 0 errors; `dotnet run --file tests/continuous-integration-build-01-gate.cs` — 5/5 passed.
- `ganda repo audit --fix` (second run, final tree) — pass: 44 passed, 0 failed, 0 warnings; no files changed.

### Review

Round 1 (general, effort 1) was clean. There were zero bugs, suggestions or nits and no open, fixed or wontfix findings. The dev CLI uses both central Nuru pins. The Nuru package manifest confirms the Amuru minimum. Recorded validation covers the CLI rebuild, product build, five gate tests and final audit.

See `review/review-framework.md`, `review/round-1/merged.md` and `review/round-1/verdict.json` for the roster, review and disposition.

## Session

- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session d59f471a-0f9d-4096-9886-524fe12dfa04, max-turns 500, Done — 2026-12-20T15:39:57Z
- Round 1 general reviewer — Codex, session 01a2941c-6f55-7571-9ddc-f4cfdbce4fd7, effort 1, uncapped. A read-only search helper checked package references.
- Review oracle: review by reviewer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 80), artifacts verdict.json — 2026-12-20T15:41:04Z

## Review

- Round 1: Done
