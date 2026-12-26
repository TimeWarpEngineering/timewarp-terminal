## Session

- Implementation: Codex, task 074 (2026-12-27).
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T22:03:00Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session cbc7dd83-c527-4cdc-b27d-c5e1a5b2df90, max-turns 80, artifacts verdict.json — 2026-12-26T22:04:55Z

## Goal (implementer restatement)

- Correct the workflow file and the release guide.
- Replace the push path list with `paths-ignore: ['kanban/**']` and rewrite the comment above it.
- Move artifact pruning to its own job, so pull requests get a read-only token.
- Update the three old actions.
- The guide links to the filter instead of copying it.
- Coordinate with open task 058, which edits the same guide.
- **RR-delivery-03:** A merge that changes only docs, skills, or .editorconfig blocks the next release (constructed trigger).
- **RR-delivery-07:** The CI job gives pull requests a token that only the master push needs.
- **RR-delivery-08:** GitHub Actions versions are old, and the publishing job uses movable tags (includes an evidence gap).
- **RR-docs-samples-07:** Documentation drift: the release guide has an old path list and a resume promise that fails.
- In the release job, pin each action to a commit.
- Check that each place still looks as described before changing it. The review read snapshot eb0ee81da.
- Change only what this card names. Stop before a release.

## Review

- Round 1: Done

## Notes

- Checked the workflow and guide against the findings. Task 058 owns the version-bump instructions, which remain untouched. Task 091 tracks RR-delivery-01. The local release handler still aborts on a nonzero check-version result, so the guide explains the symbol-only retry limit.
- Resolved release commits from upstream tags with `gh api`. Kept the login and app-token majors as scoped. The pinned app-token v2.2.2 still declares Node 20.

## Results

Master pushes now build release artifacts for every change outside kanban, including documentation. Pull requests have read-only CI permissions. A separate job prunes artifacts after successful master CI. The workflow updates checkout, setup-dotnet and upload-artifact and pins all four release actions to commits. The guide links to the push filter and explains when a partial publish can resume.

### How to validate

- Smoke — Compare a documentation-only master push with a kanban-only push. Inspect the job permissions on a pull request and the release action references without dispatching a release.
- Expect — The documentation push builds packages and then prunes. The kanban-only push triggers no run. Pull requests report CI with contents read access and skip pruning. Each release action uses a full commit SHA.
- `./bin/dev build` passed with zero warnings and errors.
- No production or test files changed. No test runfiles apply.
- Python/PyYAML assertions passed for the push filter, unchanged PR trigger, CI permissions, prune dependency and condition, unchanged pruning script, release pins and guide link. Checked each action's declared inputs against its upstream action.yml via `gh api`.
- `ganda repo audit --fix` passed (47 passed, 0 failed). The existing `written-paths` advisory for `.editorconfig:11` (`[_Imports.cs]`) is outside task 074.

### Review disposition

- Round 1, effort 1, roster `general`, reviewed at `920af49`. Findings: 0 bug, 0 suggestion, 0 nit.
- Disposition: clean. Files: `review/review-framework.md`, `review/round-1/`.
- Follow-up for task 091: when it fixes RR-delivery-01, remove the symbol-only retry limit from the Break-glass section of `releasing.md`.
