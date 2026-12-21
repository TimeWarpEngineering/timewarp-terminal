# Work: 060 Move TimeWarp tool config and Ganda audit baselines to .tools/timewarp

## Goal (implementer restatement)

- Move this repository's TimeWarp tool config and Ganda audit baselines from `.timewarp/` to `.tools/timewarp/`, following the TimeWarp tooling path migration specification, revision 2 (blob `cfcfe8af0b830cce7e33a44af5bdc19ac3c87198`).
- Follow its Procedure in the claimed worktree: save `tools-timewarp-path-migration.sh` outside the checkout, run pre-checks P1 to P9, `ttp plan`, `ttp apply`, `ttp refs` and `ttp triggers` with only the edits its Allowed updates table permits, one commit, then post-checks Q1 to Q9 on it. Record Q10 (host) and Q11 (after merge) by kind.
- Move only the six mapped files, with unchanged bytes and mode. Change no key, value, or baseline entry.
- Leave Git hooks, `core.hooksPath`, every other `.timewarp/` file, the flat pilot paths, and every path ADR-0015 keeps where they are.
- On a `divergent`, `unreadable`, or `flat-pilot` row, a `paths-ignore` filter that `ttp triggers` stops on, a failed pre-check, or a stopping match under Allowed updates, change nothing and end Blocked, naming each path.
- When every row is `missing` or `migrated`, record `No product change: already current under repo change spec tools-timewarp-paths`.
- No package bump and no release.
- Under `## Results`, write a `### Migration evidence` section: the plan lines, then one line per check id with its kind and its result.
- Done when, on the merged default branch, `.timewarp/dev.jsonc`, `.timewarp/ganda.jsonc`, `.timewarp/suppression-baseline.json`, `.timewarp/line-cap-baseline.json`, `.timewarp/source-comments-baseline.json` and `.timewarp/region-annotations-baseline.json` are all missing.
- Recheck first: test those conditions again before changing anything.

## Review

- Round 1: Done

## Notes

- Recheck: `.timewarp/dev.jsonc` and `.timewarp/suppression-baseline.json` are tracked, so the change is needed.
- Procedure script saved outside the checkout at `/tmp/ttp-timewarp-terminal.sh` (blob `0e503cd45e4fc1e161820052f57c73676cb2a9af`).

## Results

This moves the two TimeWarp files that timewarp-terminal tracks under `.timewarp/` to their `.tools/timewarp/` paths, following tools-timewarp-paths revision 2. `.timewarp/dev.jsonc` is now `.tools/timewarp/dev-cli/dev.jsonc`, and `.timewarp/suppression-baseline.json` is now `.tools/timewarp/ganda/audit/suppression-baseline.json`. Both are 100% renames with the same bytes and mode. Two comments named the old `dev.jsonc` path, one in `documentation/developer/guides/releasing.md` and one in the `tools/dev-cli/endpoints/workflow.cs` Design region. They now name the new path. No key, value, or baseline entry changed. Git hooks, `.gitignore`'s `/.timewarp/signals/`, workflows, and package versions are untouched. Nothing is released.

### How to validate

Smoke:
- `git diff -M --stat --summary origin/master...HEAD`
- `ganda repo audit --verbose`
- Source the procedure script (`git -C <timewarp-flow origin-home> cat-file -p 0e503cd45e4fc1e161820052f57c73676cb2a9af > /tmp/ttp.sh`), then run `bash -c 'source /tmp/ttp.sh && ttp check'` from the checkout root.

Expect:
- The diff shows two renames at 100% and one changed line in `releasing.md` and in `workflow.cs`. It also shows the kanban files.
- The audit passes. `analyzer-suppressions` reports 82 suppressions, none above the baseline.
- `ttp check` prints `check: pass`, and `.timewarp/` is gone from the tree.

Gates (implementer, on commit 56308a1):
- `./bin/dev build`: exit 0, 0 warnings, 0 errors.
- Test files: none added or edited. The only production edit is a comment in `tools/dev-cli/endpoints/workflow.cs`, and no test file covers that endpoint (grep of `tests/` and `tools/` for the type found none).
- `ganda repo audit --fix`: exit 0, 44 passed, 0 failed, 0 warnings. `--fix` changed no tracked file. It wrote only the git-ignored `.vscode/settings.json`, which cleared the `vscode-window-icon` advisory.

### Migration evidence

```text
Spec: tools-timewarp-paths revision 2, sha256 1f9d7f453f3db99d3a0913feef6f1dd1ca35f7bbe73192802b8f5ae5082f5161
Plan:
plan .timewarp/dev.jsonc -> .tools/timewarp/dev-cli/dev.jsonc: legacy-only => move
plan .timewarp/ganda.jsonc -> .tools/timewarp/ganda/ganda.jsonc: missing => none
plan .timewarp/suppression-baseline.json -> .tools/timewarp/ganda/audit/suppression-baseline.json: legacy-only => move
plan .timewarp/line-cap-baseline.json -> .tools/timewarp/ganda/audit/line-cap-baseline.json: missing => none
plan .timewarp/source-comments-baseline.json -> .tools/timewarp/ganda/audit/source-comments-baseline.json: missing => none
plan .timewarp/region-annotations-baseline.json -> .tools/timewarp/ganda/audit/region-annotations-baseline.json: missing => none
Checks:
- P1 ran: ganda 1.0.0-beta.40+22ec1a3cceac32d267826486346bf9ffc28bad68; merge-base --is-ancestor 23859d8d exit 0
- P2 ran: Directory.Packages.props:22 TimeWarp.Nuru.DevCli Version="4.0.0-beta.26"
- P3 ran: origin/HEAD tracks .timewarp/dev.jsonc 100644 a5ea5d476444eed25a3fffd7845238841c90608e and .timewarp/suppression-baseline.json 100644 4e140642ea6c96b107ff623edf7e59f77ba20a61; nothing under .tools
- P4 n/a: ganda.jsonc is not tracked
- P5 ran: probes at 4f8946d from the root and from source/: readme.md (a dev.jsonc buildPaths entry the defaults skip) pull_request => build; kanban-only pull_request => skip; kanban-only push => build; no conflict warning, no "could not be read". dev.jsonc declares no nonBuildPaths
- P6 ran: ganda repo audit --verbose exit 0 (42 passed, 5 skipped, 1 warning vscode-window-icon); analyzer-suppressions 82, none above the baseline; source-file-line-cap PASS; source-comments SKIP (off until [ganda.audit] source-comments.include names a language); region-annotations PASS
- P7 ran: ttp refs: documentation/developer/guides/releasing.md:154 (.timewarp/dev.jsonc); tools/dev-cli/endpoints/workflow.cs:30 (.timewarp/dev.jsonc); no .tools/ match
- P8 ran: ttp triggers exit 0, no => stop and no => needs line; workflow.yml pull_request runs for every legacy path (no-filter); workflow.yml push skips every legacy path (paths allowlist)
- P9 source review: releasing.md:154 is Markdown prose (replace); workflow.cs:30 is a code comment in the Design region (replace); no workflow filter needs .tools/**; no dev.jsonc entry names .tools or .timewarp; ganda.jsonc not tracked, so no worktree.onCreate
- Q1 ran: ttp check: both canonical files keep mode 100644 and their origin/HEAD blobs; check: pass
- Q2 ran: git diff -M --stat origin/HEAD...HEAD: both moves are renames at 100%; otherwise only the two one-line comment edits and the kanban kitchen files
- Q3 n/a: ganda.jsonc is not tracked
- Q4 ran: the P5 probes at 56308a1 from the root and from source/ give the same decisions (build, skip, build); readme.md => build shows the canonical dev.jsonc was read; no conflict warning
- Q5 ran: Q4 ran in a linked scratch worktree and gave the P5 results. In a git clone --no-local of the task branch (removed afterwards), the readme.md pull_request probe gave decision: build from the root and from source/. Q3 part n/a (no ganda.jsonc)
- Q6 ran: ganda repo audit --verbose exit 0. analyzer-suppressions 82, line-cap PASS, source-comments SKIP, and region-annotations PASS, all equal to P6. dev-audit went from SKIP to PASS because the diff now has build paths. Ratchet probe: appending #pragma warning disable CA1822 to source/timewarp-terminal-layout/flex-item-builder.cs made analyzer-suppressions FAIL and name .tools/timewarp/ganda/audit/suppression-baseline.json. The probe was reverted and git status is clean. Line-cap probe n/a (no line-cap baseline)
- Q7 ran: base 02b6702 to an apply-only commit gives pull_request => build ("Build path changed: .timewarp/dev.jsonc") and push => build. 56308a1 to a probe changing only .tools/timewarp/ganda/audit/suppression-baseline.json gives pull_request => build ("Build path changed: .tools/timewarp/ganda/audit/suppression-baseline.json")
- Q8 ran: ttp triggers exit 0; workflow.yml pull_request runs for every canonical path, and every legacy decision equals P8. push skipped the legacy paths in P8 and skips the canonical paths too
- Q9 n/a: no worktree.onCreate (ganda.jsonc not tracked)
- Q10 host: see the walk's audit and the pull request checks
- Q11 after merge: Flow 273. P8 showed no push workflow runs for a legacy path, so no push run is expected for these paths alone
```

### Review disposition

Round 1 (general, effort 1) was clean. No bugs, suggestions or nits were raised. Open, fixed and wontfix counts were all zero. The task and restatement agree. Both moves preserve Git blob IDs and file modes. The recorded classifier probes and suppression ratchet check cover the affected consumers. Only work.md changed after the validated product commit.

The host records the review in `review/review-framework.md`, `review/round-1/merged.md` and `review/round-1/verdict.json`.

## Checklist additions

None.

## Refactor proposal

None.

## Spec corrections

None.

## Session

- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 2c9b6022-574d-43ea-b460-db559a0137a9, max-turns 500, Done — 2026-12-21T09:28:40Z
- Round 1 general reviewer, Codex session 01a297ee-dc2b-7492-9949-73c6c0bbae29, effort 1, uncapped. The references helper (gpt-6-luna) searched for active uses of the old paths.
- Review oracle: review by reviewer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 80), artifacts verdict.json — 2026-12-21T09:29:49Z
