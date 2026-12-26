# Make the dev CLI check what it says it checks

## Description

The repository review found the problems below. This task fixes them together.

## Checklist

- [ ] **RR-delivery-02:** dev verify-samples passes without checking anything outside the repository root.
- [ ] **RR-delivery-06:** One implementation each for sample checks, builds, and finding the root.
- [ ] **RR-delivery-09:** The Clean step cleans Debug before a Release build.

## What to do

Make the dev CLI check what it says it checks. `verify-samples` fails when `samples/` is missing or has no `.cs` file. All commands find the root with `Git.FindRoot()`. The pipeline calls the `build` and `verify-samples` handlers. Drop `--help`, and pass the cancellation token on. Delete the Clean step.

## Findings

### RR-delivery-02

- **Where:** `endpoints/verify-samples.cs:25-36`; the same lookup in `endpoints/build.cs:21-25`
- **Fix:** use `Git.FindRoot()`, as `dev test` does, and treat a missing `samples/` folder as an error.

### RR-delivery-06

- **Where:** `endpoints/verify-samples.cs`; `endpoints/workflow.cs:125-133,151-166,276-301`;
  `endpoints/build.cs`; `endpoints/test.cs:39`
- **Fix:** let the pipeline call the `build` and `verify-samples` handlers, as it already does for
  `test`. Use `Git.FindRoot()` everywhere. Drop `--help`.

### RR-delivery-09

- **Where:** `endpoints/workflow.cs:113-121`
- **Fix:** delete the step. CI starts from a fresh checkout. If a clean local build is wanted, clean
  Release. The time saved is small, a few seconds.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot eb0ee81da.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T6 of the repository review in task 065. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
