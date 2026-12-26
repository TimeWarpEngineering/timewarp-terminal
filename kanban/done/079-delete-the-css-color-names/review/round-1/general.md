# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: bc5d7912c8796c47c2639d41c96a65dd31518bca..0a49e0a3c3333d86e0a33839e104dda8dcfcc653
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: suggestion — Status: wontfix

- Location: kanban/in-progress/079-delete-the-css-color-names/work.md:18

Opportunity. The record of downstream uses is incomplete. The card and Notes name three Nuru uses (Coral, Gold, Navy in samples/fluent/06-testing/fluent-testing-colored-output.cs:116-118). Nuru master also uses AnsiColors.Coral, AnsiColors.DeepPink and AnsiColors.DodgerBlue in samples/fluent/06-testing/fluent-testing-terminal-injection.cs:142-144, and shows removed names in documentation/user/features/terminal-abstractions.md:164-171 and 194-195. Trigger (produced): Nuru moves from TimeWarp.Terminal 2.0.0-beta.10 to the release with this change. Impact: the second sample stops compiling and the guide is wrong if only the three listed uses are replaced. Fix: replace all of them in timewarp-nuru#671; DeepPink is code 198 and DodgerBlue is code 33. Recurrence: the compiler reports each remaining code use at the version bump, but not the guide. Wontfix rationale: no Terminal change is needed, and the work belongs to timewarp-nuru#671, which already depends on this task and waits for the release. The full list and codes are recorded in work.md under Learnings.

## Reviewer notes

Reviewed the source diff from master to 0a49e0a, both resulting files, the task spec, the restatement, the recorded results, and the task 065 disposition behind this card. The diff removes exactly 139 constants and 15 methods and adds no source lines. The 16 background methods, basic and bright colors, text styles, WithStyle and both ConsoleColor mappings are unchanged, and the mappings never used a CSS name. Searches of this branch and master found no remaining caller, and styling.md, the readme and the terminal skill never listed the CSS names. The only leftover mention is a dated comparison report under .agent/workspace, which is history and not a finding. A trial merge with master had no conflicts. The break is intentional and the package is a beta, so it raises no compatibility finding. The recorded build, 15 targeted test files and audit cover the change; no gates were run in this review. A search of the org's local master checkouts found callers only in timewarp-nuru, and more of them than the card lists (M1). The restatement matches the task except that it calls T30 a Nuru recommendation, which is recorded as a misread in work.md. Conclusion: correct and complete for this repo, with one accepted exception.
