# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 793c27c598d0ee165ec61f38eefdd7ad57452f7c..ad18b7c08f3986499cc8b8661e61861de3fb9f54
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: suggestion — Status: fixed

- Location: source/timewarp-terminal/layout/layout.cs:8

Opportunity. The Design region said keeping Layout in this assembly lets layouts reuse internal widget measurements, which this change made false, and the reason for minimum widths was no longer recorded in source. Fixed in 8c33946: layout.cs now says Layout measures widgets through IWidget so each widget owns its sizing rules, and i-widget.cs has a Design region that says why MinWidth is a floor and why RenderExact ignores Width.

### M2 — Severity: suggestion — Status: fixed

- Location: kanban/in-progress/097-let-each-widget-measure-itself/work.md

Opportunity. The recorded validation named only one test file, although the change also rewrote code covered by the layout, panel, rule, table and terminal widget tests. Fixed in 8c33946: How to validate now lists the build, 29 test files with 216 passing tests, and the audit. The recorded count for each file matches the number of test methods in it.

## Reviewer notes

Reviewed the delta 793c27c..ad18b7c: the comment changes in layout.cs and i-widget.cs, and the new records in work.md. No executable code changed in this delta.

M1: compared the new Design text with the code. Panel, Rule, Table and TextWidget each own MinWidth, NaturalWidth and RenderExact. RenderExact uses the assigned width and does not read the widget's own Width. The text is accurate and fixes the finding.

M2: the record now covers every test file that round 1 named. The per-file counts match the test methods in the source and add up to 216. The gates were not rerun.

The implementer's goal restatement still matches the task, so no misread is recorded.

Also checked the 16 newer commits on master. Task 089 touches table-widget.cs, table-column.cs and the readme. In source it changes only XML comments, and a trial merge reported no conflicts.

Conclusion: both findings are fixed and no new findings were raised.
