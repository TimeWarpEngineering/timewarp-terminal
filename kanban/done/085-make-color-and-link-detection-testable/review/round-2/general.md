# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 0af6854e5ccdc972afd1eb9ae29e4fafbba7462e..e384eb3ea3d3b1f493b49535360da9041aff3302
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: fixed

- Location: source/timewarp-terminal/iterminal.cs:227

Opportunity (documentation drift caused by this change). The public remarks on ITerminal.SupportsHyperlinks omitted Ghostty after detection began to recognize it. Fixed in 128ce4f: the sentence now lists Ghostty and matches the rules in terminal-capabilities.cs:28-33.

### M2 — Severity: suggestion — Status: open

- Location: source/timewarp-terminal/terminal-static.console.cs:373

Opportunity (documentation drift caused by this change; the rest of M1, which round 1 did not name). Three more copies of the supported-terminal list still omit Ghostty: the remarks on the static Terminal.SupportsHyperlinks (terminal-static.console.cs:372-373), the summary on AnsiHyperlinkExtensions (ansi-hyperlink-extensions.cs:106-107), and the line printed by samples/hyperlink-widget.cs:94. Trigger (produced): a consumer reads IntelliSense for Terminal.SupportsHyperlinks or the Link extensions, or runs the sample in Ghostty. Impact: the static Terminal documentation contradicts ITerminal for the same property, and the shipped docs omit a terminal that detection reports as supported. Fix: add Ghostty after Hyper in those three places, or replace the remarks on the static property with an inheritdoc or see cref reference to ITerminal.SupportsHyperlinks so that copy goes away. A repository search outside kanban found no other full copy; documentation/styling.md:78 ends in 'etc.' and needs no change. Recurrence: pointing the copies at ITerminal.SupportsHyperlinks leaves one list to maintain; no analyzer is worth building for this.

## Reviewer notes

Reviewed the delta since round 1 (0af6854..e384eb3): the one-line remarks change in iterminal.cs and the updated work.md record. The new sentence is accurate against TerminalCapabilities.SupportsHyperlinks, so M1 is fixed. The delta changes no behavior.

Searched the source, samples, tests and documentation for other copies of the terminal list. Three still omit Ghostty: the static Terminal.SupportsHyperlinks remarks, the AnsiHyperlinkExtensions summary, and the hyperlink sample's printed text. They are raised together as M2 because they are the same drift as M1 on other surfaces, and round 1 missed them.

The record covers the fix: a clean build, a check of the generated XML documentation, and an audit with zero failures. Not re-running the tests is reasonable for a comment-only change. The implementer restatement still matches the task.
