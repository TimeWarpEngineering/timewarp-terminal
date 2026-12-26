# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 8d5ee8aacbcd75bc17006e96044093541bbeb9f0..6cb45ab550127c9e4bc37d69b622a84c41158568
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: kanban/in-progress/080-delete-second-names-in-the-widget-api/work.md:28

Opportunity. The recorded results do not cover the whole change. Trigger (produced): How to validate lists ./bin/dev build, seven widget test files and the audit. The change also edits LayoutVisibleColumns and AssignSlot in table-widget.widths.cs, which size every table, and samples/table-widget.cs. No run is recorded for table-widget-05-shrink, 07-grow, 08-shrink-drop, 10-column-roles, 11-word-wrap, 12-max-lines, rendering-01-width-range or the layout suites, and no sample check is recorded. Impact: the record does not show that shrink, drop and layout sizing are unchanged, or that the edited sample compiles. By reading, the solver edit is safe: it only removes the branch that ran when Expand was set. Fix: run ./bin/dev test and ./bin/dev verify-samples, then record both commands and their results under How to validate. No product change is expected. Recurrence: CI already runs verify-samples and test through the dev workflow command, so it remains the backstop.

## Reviewer notes

Reviewed the full product diff from master to 6cb45ab, the card, the restatement, the recorded results, the width solver, the row renderer, the panel renderer, and callers in this repo and the org's master checkouts.

RR-widgets-13 is done as the card asks. The three aliases, Expand and HeaderColor are deleted, and LineChars is internal. A search of this repo outside kanban finds no remaining use. In the solver, the removed expand flag was the only input to the deleted branch, so fixed columns now always get grow 0 and Grow columns are unchanged. Removing the header color branch leaves header truncation as it was. The org search found no code callers outside this repo, only documentation pages in timewarp-nuru and timewarp-software.

RR-widgets-14 is done as the card asks. All eleven glyphs for each of the five styles match the old switches. Table and Panel each read one BorderGlyphs value per render. The switch has no catch-all arm, and an undefined style now throws instead of drawing spaces, which work.md states. A new style added without glyphs would still compile and would fail at render time. I raise no finding on that, because a switch expression without a default arm would need a compiler warning suppressed under this repo's warnings-as-errors setting.

The tests were moved from Expand to Grow with their width assertions kept, so no check was weakened. The borderless case now covers fixed columns, because the Expand rule it tested no longer exists. The readme, skill, sample and XML docs match the new API.

The one finding is the validation record (M1).
