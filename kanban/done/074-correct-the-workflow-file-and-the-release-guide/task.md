# Correct the workflow file and the release guide

## Description

The repository review found the problems below. This task fixes them together.

## Checklist

- [x] **RR-delivery-03:** A merge that changes only docs, skills, or .editorconfig blocks the next release (constructed trigger).
- [x] **RR-delivery-07:** The CI job gives pull requests a token that only the master push needs.
- [x] **RR-delivery-08:** GitHub Actions versions are old, and the publishing job uses movable tags (includes an evidence gap).
- [x] **RR-docs-samples-07:** Documentation drift: the release guide has an old path list and a resume promise that fails.

## What to do

Correct the workflow file and the release guide. Replace the push path list with `paths-ignore: ['kanban/**']` and rewrite the comment above it. Move artifact pruning to its own job, so pull requests get a read-only token. Update the three old actions. The guide links to the filter instead of copying it. Coordinate with open task 058, which edits the same guide.

## Findings

### RR-delivery-03

- **Where:** `.github/workflows/workflow.yml:7-27`
- **Fix:** list what does not need a run instead: `paths-ignore: ['kanban/**']`. That is the same rule
  `dev release` uses, and pull requests already have their own classifier. The cost is one CI run, about
  four and a half minutes, for a merge that touches only documentation.

### RR-delivery-07

- **Where:** `.github/workflows/workflow.yml:72-75,88-91`
- **Fix:** move the pruning step to its own small job with `actions: write` that runs only on a push to
  `master`. Set the `ci` job to `contents: read` and remove `GH_TOKEN` from the pipeline step.

### RR-delivery-08

- **Where:** `.github/workflows/workflow.yml:79,84,95,109,185,190,203,219`
- **Fix:** update the versions. In the release job, pin each action to a commit.

### RR-docs-samples-07

- **Where:** `documentation/developer/guides/releasing.md:53-58`, `:124-126`
- **Fix:** link to the filter instead of copying it. RR-delivery-03 proposes replacing the filter, so
  change the text together with it. The resume sentence becomes true when RR-delivery-01 is fixed; no
  text change is needed then.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot eb0ee81da.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T9 of the repository review in task 065. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
