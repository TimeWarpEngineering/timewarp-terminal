# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 33bf6912dde3f604c132bfd6bed7a15b35e2e736..aa0c0db03f07c61fd3978c2ec710470aed8f90ba
- Round: 2
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 1 | 0 |
| suggestion | 0 | 1 | 0 |
| nit | 0 | 0 | 0 |

## Issues


### M1 — Severity: bug — Status: fixed

- Axis: general
- Location: source/timewarp-terminal/widgets/widget-line-writer.cs:24

Violation. The writer removed OSC 8 hyperlinks along with colors when SupportsColor was false. Trigger (produced): NO_COLOR=1 on a hyperlink-capable terminal writing a panel or table with .Link(...) text. Impact: links and their URLs were lost. Fixed in fab43b0: when SupportsHyperlinks is true the writer calls StripSgrCodes, which removes only CSI sequences ending in 'm' and keeps OSC 8; otherwise it keeps the full strip. The Design region states the rule. Recurrence: Should_keep_links_without_color_when_supported and Should_strip_all_escapes_without_color_or_links cover both cases. Verified by reading the code; no command was run.

### M2 — Severity: suggestion — Status: fixed

- Axis: general
- Location: skills/terminal/SKILL.md:173

Opportunity, documentation drift. The shipped skill told callers that BorderColor and embedded ANSI in widgets do not self-gate. Fixed in fab43b0: both passages (lines 173-177 and 315) now say WriteTable, WritePanel, WriteRule and WriteLayout remove embedded colors when SupportsColor is false, while Render() output and styled strings sent to Write or WriteLine stay the caller's responsibility. This matches the code.

## Reviewer summary

Round 2 review of task 101 at aa0c0db: both round 1 findings are fixed, there are no new findings, and the disposition is clean.

M1 (bug) is fixed. When color is unsupported but hyperlinks are supported, the widget line writer now removes only color and style codes and keeps the links. When neither is supported, it still removes every escape sequence, so redirected output stays plain. Two new test scenarios cover both cases.

M2 (suggestion) is fixed. Both passages in the shipped terminal skill now say that widget writes remove embedded colors, and that Render() output and plain Write/WriteLine calls remain the caller's responsibility.

The implementer's restatement matches the task, so I recorded no misread. I read the fix, its call sites, the tests and the recorded results, and ran no build, test or audit. The implementer recorded a passing build, five passing scenarios in the new test file and a passing audit. A full test run is not recorded, so CI has to cover the other widget and layout tests. The branch is also 5 commits behind master. I added the review disposition to Results in work.md and left it unstaged for the host.
