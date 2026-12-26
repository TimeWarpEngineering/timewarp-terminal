# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: a93028a08757d57a7fd990068b5d3141c64503ae..e57a4ceb8953e42dbd80253f23a0ea3dbfc68a38
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: nit — Status: wontfix

- Location: kanban/in-progress/071-keep-the-outer-style-after-a-styled-part/work.md:29

Opportunity. The recorded test runs do not cover every changed writer. Trigger (produced): Results lists only tests/ansi-string-utils-01-basic.cs and tests/panel-widget-02-terminal-extensions.cs, while the table, layout and static widget writers also changed. Impact: the local record alone does not show those three still pass. Fix: also run and record tests/table-widget-03-styling.cs, tests/terminal-static-06-color.cs and tests/layout-09-terminal-extensions.cs. Recurrence: the pull request CI workflow runs the test suite. Wontfix rationale: each writer is now a single call to the tested helper, reading the existing table and static assertions (reset followed by bright cyan) shows they still hold, and CI runs these files before the merge.

## Reviewer notes

Reviewed the full diff against the task, the goal restatement and the original RR-ansi-text-02 evidence in task 065.

Correctness: the scan matches only the two full reset forms, so hyperlink sequences and other color codes pass through unchanged. Null and empty text behave as before. A reset at the very end does not reopen the style. When several styles are chained, the text ends in more than one reset, and the style is reopened between them with no text after it. That adds a few bytes, has no visible effect, and follows the task's wording.

Line writers: all four pass the combined foreground and background prefix to WithStyle. Lines that end in a border reset no longer get a redundant reopen, and short resets are now handled.

Tests: the new tests assert exact output for middle resets in both forms, final resets in both forms, and both panel colors after a short reset. No existing assertion was loosened.

Scope: the six plain-text color overloads in terminal-static.write.cs still concatenate directly. Task 078 (RR-core-io-11) owns them and depends on this task, so this is not a finding. The comments explaining the reapply step were removed with the duplicate code; the new tests now carry that rule.

Record: build, audit and two test files are recorded as passing. The gap for the other three writers is M1, a nit marked wontfix. Conclusion: no open findings.
