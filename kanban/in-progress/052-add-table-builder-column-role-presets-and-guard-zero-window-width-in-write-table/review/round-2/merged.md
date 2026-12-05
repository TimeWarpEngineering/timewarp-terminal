# Round 2 — merged findings
**Date:** 2026-12-05
**Sources:** general
**Scope:** Re-review after round 1. Feature surface re-read in place. Delta `86e1fb2..HEAD` (analyzer renames, samples, dev CLI, docs split, audit hook and package changes, root oracle prompts) plus the updated `## Results` record.

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 1 | 0 |
| nit | 0 | 0 | 0 |

## Carried from round 1

Round 1 raised no findings. No prior `M#` ids to carry.

## Issues

### M1 — Severity: suggestion — Status: fixed
- File: oracle-ci-fix-1-20261205t070928139z.prompt.md:1
- Description: Commits `611ea52` and `2a22eb9` are labeled `chore(audit): apply ganda repo audit fixes`, and each commit only adds a walk prompt at the repository root: `oracle-ci-fix-1-20261205t070928139z.prompt.md` and `oracle-ci-fix-2-20261205t075329019z.prompt.md`. The files are the CI-fix instructions plus a pasted failing log. They are not product code, docs, or audit output, and they are not packed (the nupkg packs `readme.md` only). They will land on master with this branch.
- Suggestion: Delete both files. Do not replace them with anything in the product tree.
- Source: general
- Disposition notes: fixed in implement-fix-2. Both root prompt files are deleted (`git rm`); nothing replaces them and no file in the tree references them.

## Duplicates / conflicts

- One finding. Nothing to collapse.

## Evidence

No screenshots were listed in the review prompt, and the task kitchen has no `evidence/` files. None were viewed.
