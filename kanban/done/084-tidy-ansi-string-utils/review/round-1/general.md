# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 3ddf3c3445e886fa2d3da619986270dab13ba02c..32adf7a2fa25033eef8710947bb9181fc1e0d306
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: documentation/styling.md:114

Opportunity (documentation drift). The change publishes AnsiStringUtils.TruncateWithEllipsis so that ganda and other consumers stop rewriting it, but neither AnsiStringUtils reference mentions it: documentation/styling.md:99-123 and skills/terminal/SKILL.md:376-388. Trigger (produced): an agent or developer in an org repo looks up AnsiStringUtils in the terminal skill or styling.md, finds strip, measure, pad and wrap but no truncation, and writes a local cutter again, as ganda did with TerminalCells. Impact: the purpose of RR-ansi-text-09 is only half met. Fix: add one example line to each code block, for example AnsiStringUtils.TruncateWithEllipsis(styledPath, 20, TruncateMode.Middle), with a short comment that Start, Middle and End are supported and the ellipsis stays plain. Recurrence: none needed beyond the reference lines.

### M2 — Severity: nit — Status: open

- Location: source/timewarp-terminal/widgets/table-widget.cs:9

Opportunity (duplicated fact). The Table Design region (lines 9-17) still explains cell truncation through AnsiStringUtils.TakeVisibleFromEnd and AnsiStringUtils.TakeVisibleFromStart. This change made both methods private and Table no longer calls either one. The same rules are already in the Design region of ansi-string-utils.cs. Trigger (produced): someone reading Table follows the names to methods Table cannot reach. Impact: two copies of the truncation rules, one naming the wrong entry point. Fix: replace the passage with a sentence saying cells are truncated by AnsiStringUtils.TruncateWithEllipsis, which keeps styling and a plain ellipsis, and that AlignCell pads the column lost when a wide grapheme is dropped. Recurrence: one owner for the rule, in ansi-string-utils.cs.

## Reviewer notes

Reviewed the whole diff against task.md and the restatement, plus the Table call sites, the MaxLines tests, the documentation that references AnsiStringUtils, and ganda's TerminalCells.

RR-ansi-text-07: AnsiState keeps the old behavior. SGR reset clears styling only, an empty OSC 8 URL closes the link, close order is link then reset, and open order is SGR then link. BreakLongWord now starts its width at 0 instead of taking a ref; that is safe because its caller always starts a new line first when the current line has content and the word is wider than the limit.

RR-ansi-text-09: the single public method covers Start, Middle and End, and Middle still gives the odd column to the start. Moving the fits check ahead of the narrow-width check makes the Table wrapper FitLine unnecessary. It also means one-column text in a one-column limit is now kept rather than replaced by the marker, which is the better result and has a test. Neither TakeVisible helper has a caller outside AnsiStringUtils, so making them private breaks nothing.

RR-ansi-text-12: the 1.0 history is gone, the color mapping rule and hyperlink argument order remain, and TakeVisibleFromEnd is split with plain names. GetPrefixWidthToSkip returns 0 only when the text already fits, so the early return is correct. The remaining other2 names are in the Layout package, outside this card, which limits the cleanup to Core.

The new tests cover all three modes, narrow limits, wide graphemes, and a styled link cut in the middle. The recorded results cover the changed paths. Conclusion: the code is sound; two documentation items remain open.
