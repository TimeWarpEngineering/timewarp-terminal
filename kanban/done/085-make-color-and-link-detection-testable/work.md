## Session

- Implementation: 01a2b3d2-2c41-7a71-b9cc-d42e9b6bee5a (2026-12-27)
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T19:31:21Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session be2a7548-1004-49bc-9194-be03107ec31d, max-turns 120, artifacts verdict.json — 2026-12-26T19:32:39Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T19:34:03Z
- Implement oracle: implement-fix-3 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T19:36:56Z

## Goal (implementer restatement)

- Make color and link detection testable.
- RR-core-io-12: Capability detection is untestable and its terminal list is old.
- Move the rules to a function of the redirect flags and an environment lookup, with a table test.
- Add Ghostty only after checking that it renders OSC 8 links.
- Check that each place still looks as described before changing it. The review read snapshot eb0ee81da.
- Change only what this card names. Stop before a release.
- Round 1 M1 requested adding Ghostty to the supported terminals in ITerminal.SupportsHyperlinks.
- Round 2 M2 requested adding Ghostty after Hyper in Terminal.SupportsHyperlinks, AnsiHyperlinkExtensions and the hyperlink sample.

## Review

- Round 1: Blocked — open M1
- Round 2: Blocked — open M2
- Round 3: Done
## Notes

- Confirmed the direct Console and Environment reads and the tests that pass whenever stdout is redirected.
- [Ghostty's configuration reference](https://ghostty.org/docs/config/reference#link-previews) documents rendered OSC 8 links with distinct label and destination and preview on hover. The review observed TERM_PROGRAM=ghostty.

## Results

TimeWarpTerminal evaluates interactivity, color and OSC 8 support from redirect flags and an environment lookup. It recognizes Ghostty and keeps the existing terminal and color rules. A 19-row table replaces checks that depended on the test runner's console and changed process-wide variables.

Round 1 M1 resolved. The public ITerminal.SupportsHyperlinks remarks now list Ghostty alongside the other recognized terminals.
Round 2 M2 resolved. Terminal.SupportsHyperlinks, AnsiHyperlinkExtensions and the hyperlink sample now list Ghostty consistently with ITerminal.SupportsHyperlinks.

### Review disposition

- Disposition: clean after 3 rounds, effort 1, roster general (reviewer-claude).
- Final counts: 2 suggestions fixed (M1, M2). 0 open, 0 wontfix, 0 bugs, 0 nits.
- Files: `review/review-framework.md` and `review/round-3/merged.md`.

### How to validate

- Smoke — `./bin/dev build` passed with zero warnings and errors after correcting the TWA0023 property name.
- Smoke — `dotnet run --file tests/terminal-static-02-properties.cs` passed all 8 tests.
- Expect — redirected stdout disables color and links. Redirected stdin alone disables interactivity while Ghostty retains color and links. Nonempty NO_COLOR and TERM=dumb disable color, and VTE link support starts at version 5000.
- `ganda repo audit --fix` passed 47 checks with zero failures and one advisory for unmatched paths in an existing comparison document and .editorconfig.
- Round 1 fix — `./bin/dev build` passed with zero warnings and errors. Confirmed Ghostty appears in the generated TimeWarp.Terminal.xml remarks for ITerminal.SupportsHyperlinks. No tests changed or were named by M1, so the earlier test result stands.
- Round 1 fix — `ganda repo audit --fix` passed 47 checks with zero failures and the same written-paths warning for two unmatched paths.
- Round 2 fix — `./bin/dev build` passed with zero warnings and errors. All three generated XML lists include Ghostty. M2 named no test file and this pass changed none.
- Smoke — `dotnet run --file samples/hyperlink-widget.cs` with redirected stdout printed Ghostty between Hyper and Konsole as expected.
- Round 2 fix — `ganda repo audit --fix` passed 47 checks with zero failures and the existing written-paths warning for two unmatched paths.
