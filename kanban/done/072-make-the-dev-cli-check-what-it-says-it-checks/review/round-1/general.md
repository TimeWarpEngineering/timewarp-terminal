# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: a93028a08757d57a7fd990068b5d3141c64503ae..37fad70e76994d117cb0e91d4a8179b3029ad3ab
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: documentation/developer/guides/releasing.md:36

Opportunity (documentation drift caused by this change). The release guide still describes the merge pipeline as `clean → build → verify-samples → test`, but this change deleted the Clean step, and workflow.cs:110 now prints `build -> verify-samples -> test`. Trigger (produced): anyone following the guide after this merges. Impact: the guide names a step that no longer exists. Fix: change the line to `build → verify-samples → test`. Recurrence: none proposed; it is a single line of prose.

### M2 — Severity: nit — Status: open

- Location: tools/dev-cli/endpoints/verify-samples.cs:11

Opportunity. The route description says "Verify sample compilation", but the handler runs each sample with `dotnet run --file` and requires exit code 0. With `--help` dropped, a full run is the stated behavior, and this card is about the CLI checking what it says it checks. Trigger (produced): reading `dev --help` or the capabilities output. Impact: the help text understates the check. Fix: change the description to something like "Run every sample and fail if one is missing or exits non-zero". Recurrence: none proposed; it is a single string.

## Reviewer notes

I reviewed the full tools/dev-cli diff against the task card and the goal restatement, along with the resulting endpoint files, the CI workflow, the samples, the build gate test and the release guide.

RR-delivery-02: verify-samples resolves the root with Repository.FindRoot(), which wraps Git.FindRoot() and throws when there is no Git root. It throws distinct errors for a missing samples/ folder and for a folder with no top-level .cs file.

RR-delivery-06: build, test, verify-samples and workflow share that one root lookup. The duplicate ResolveRepoRoot and VerifySamplesAsync are deleted, and the pipeline calls the build and verify-samples handlers. --help is gone, and the cancellation token reaches both dotnet calls. A failing sample now throws instead of calling Environment.Exit, so the failure propagates through the pipeline. No sample reads input or arguments, so running them without --help does not block.

RR-delivery-09: the Clean step is deleted. It only cleaned Debug, so the Release build's inputs are unchanged. The solution check now runs before the packages directory is cleared. The package hash gate and the nupkg/snupkg requirement are intact.

The recorded results cover the changed commands and both failure cases. They do not include an end-to-end workflow run, which CI performs. The conclusion is no correctness bugs and two open text findings, M1 and M2.
