# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: bc5d7912c8796c47c2639d41c96a65dd31518bca..0a49e0a3c3333d86e0a33839e104dda8dcfcc653
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 0 | 1 |
| nit | 0 | 0 | 0 |

## Issues


### M1 — Severity: suggestion — Status: wontfix

- Axis: general
- Location: kanban/in-progress/079-delete-the-css-color-names/work.md:18

Opportunity. The record of downstream uses is incomplete. The card and Notes name three Nuru uses (Coral, Gold, Navy in samples/fluent/06-testing/fluent-testing-colored-output.cs:116-118). Nuru master also uses AnsiColors.Coral, AnsiColors.DeepPink and AnsiColors.DodgerBlue in samples/fluent/06-testing/fluent-testing-terminal-injection.cs:142-144, and shows removed names in documentation/user/features/terminal-abstractions.md:164-171 and 194-195. Trigger (produced): Nuru moves from TimeWarp.Terminal 2.0.0-beta.10 to the release with this change. Impact: the second sample stops compiling and the guide is wrong if only the three listed uses are replaced. Fix: replace all of them in timewarp-nuru#671; DeepPink is code 198 and DodgerBlue is code 33. Recurrence: the compiler reports each remaining code use at the version bump, but not the guide. Wontfix rationale: no Terminal change is needed, and the work belongs to timewarp-nuru#671, which already depends on this task and waits for the release. The full list and codes are recorded in work.md under Learnings.

## Reviewer summary

The change does what the task asks and is ready to go on. It deletes the 139 CSS color constants and their 15 string methods, and changes nothing else in product code except one stale summary line. All 16 background methods, the basic and bright colors, the text styles, `WithStyle` and the `ConsoleColor` mappings are untouched. No source, test, sample or current document in this repo uses a removed name, on this branch or on master. The branch is 12 commits behind master, and a trial merge had no conflicts.

I ran no build, test or audit. The recorded results show a clean build, 15 passing test files that cover color and styling, and a passing audit. The full test suite was not recorded as run, so CI covers the rest.

There is one suggestion, marked wontfix here because the work belongs to another repo. The card says Nuru samples use three of the removed names, but there are six uses in two sample files, plus one Nuru guide. TimeWarpEngineering/timewarp-nuru#671 already tracks the move and waits for the next Terminal release, but its card repeats the count of three. Nuru is still pinned to 2.0.0-beta.10, so nothing breaks today.

I added the full list of uses and the two missing color codes to `work.md` under Learnings. I also noted there that the implementer's restatement wrongly calls T30 a Nuru recommendation; it comes from the Terminal review. Follow-up: update the timewarp-nuru#671 card with that list before it is worked.
