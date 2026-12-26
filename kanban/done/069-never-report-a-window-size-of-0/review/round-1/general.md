# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: b85164f9e4b77a33b684c90954870fea741e25cb..6cc032fb819ce74c6ed1c1886d275f85bb3513ab
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: readme.md:334

Opportunity (documentation drift caused by this change). The readme still says that when WindowWidth is less than 1 on a terminal, WriteTable renders at the default 80 columns through Table.Render(). This change deleted that guard: RenderForOutput now always calls table.Render(terminal.WindowWidth), and Render(0) returns no lines, as tests/table-widget-10-column-roles.cs still asserts. Trigger (produced): a reader follows the published readme for headless sizing, or sets TestTerminal.WindowWidth to 0. Impact: the readme promises behavior WriteTable no longer has, and says WindowWidth can be 0 where TimeWarpTerminal now returns 80. Fix: delete the paragraph at line 334, or replace it with one sentence saying TimeWarpTerminal reports 80 columns and 24 rows when the console reports a nonpositive size, so tables, panels, rules and layouts all get a usable width. Recurrence: none needed beyond removing the duplicated statement; the interface remarks already own this fact.

## Reviewer notes

Reviewed the full branch diff (b85164f..6cc032f), every WindowWidth and WindowHeight consumer in source, the source finding RR-core-io-02 with its disposition and synthesis in task 065, and the recorded Results. The restatement matches the task. The getters apply OrDefault inside the try block and return the same constant on IOException, so both paths agree and positive sizes, including 1, pass through. All widget and layout writers read ITerminal.WindowWidth, so moving the fallback into TimeWarpTerminal covers panels, rules and layouts that had no guard. Removing the WriteTable guard and replacing its TestTerminal test is what the card and synthesis conflict 4 ask for, so it is not a weakened check. The new helper test covers -1, 0, 1 and 120, and asserts that the production getters are positive; the recorded run used an unset TERM, which is the condition that produced the original zero. The replacement table test compares all four overloads with explicit rendering at 40, 80 and 120 columns. The interface remarks for window and buffer sizes agree with the source finding. The recorded build, targeted tests and audit cover the changed files. No gate and no targeted command was run in this review. One finding: the readme paragraph describing the deleted guard was left behind (M1).
