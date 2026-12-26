# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 33bf6912dde3f604c132bfd6bed7a15b35e2e736..aa0c0db03f07c61fd3978c2ec710470aed8f90ba
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: bug — Status: fixed

- Location: source/timewarp-terminal/widgets/widget-line-writer.cs:24

Violation. The writer removed OSC 8 hyperlinks along with colors when SupportsColor was false. Trigger (produced): NO_COLOR=1 on a hyperlink-capable terminal writing a panel or table with .Link(...) text. Impact: links and their URLs were lost. Fixed in fab43b0: when SupportsHyperlinks is true the writer calls StripSgrCodes, which removes only CSI sequences ending in 'm' and keeps OSC 8; otherwise it keeps the full strip. The Design region states the rule. Recurrence: Should_keep_links_without_color_when_supported and Should_strip_all_escapes_without_color_or_links cover both cases. Verified by reading the code; no command was run.

### M2 — Severity: suggestion — Status: fixed

- Location: skills/terminal/SKILL.md:173

Opportunity, documentation drift. The shipped skill told callers that BorderColor and embedded ANSI in widgets do not self-gate. Fixed in fab43b0: both passages (lines 173-177 and 315) now say WriteTable, WritePanel, WriteRule and WriteLayout remove embedded colors when SupportsColor is false, while Render() output and styled strings sent to Write or WriteLine stay the caller's responsibility. This matches the code.

## Reviewer notes

Reviewed the delta since round 1 (fab43b0) and the code it reaches: the escape-sequence regex, the new StripSgrCodes helper, WidgetLineWriter and its four call sites (table, panel, rule, layout), TerminalCapabilities, the new tests, the existing layout test without color, and the shipped skill text. StripSgrCodes is safe on every regex match, because each match has at least two characters, and an unterminated OSC sequence ending in 'm' is not mistaken for a style code. SupportsHyperlinks is false whenever output is redirected, so redirected widget output still has no escapes. The existing layout test without color still fits the new behavior. No existing assertion was loosened. The Design region and skill text agree with the code, and the restatement matches the task. M1 and M2 are fixed and there are no new findings. The recorded results cover the build, the targeted test file and the audit; a full test run is not recorded and is left to CI.
