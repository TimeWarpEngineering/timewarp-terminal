# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: fba32f1f42db954a78ca4bda305e7de85061302a..bd5957a53f3c9cd031c3f44549a12c9b49ff3e01
- Round: 2
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 0 | 2 |

## Issues


### M1 — Severity: nit — Status: wontfix

- Axis: general
- Location: source/timewarp-terminal/test-terminal.cs:252

Violation, constructed. ReadLine appends KeyChar for every queued key except Enter. The .NET 11.0.1 Unix reader removes the last character on Backspace, skips keys whose KeyChar is '\0', clears the line on Clear, and ends input on Ctrl+D. Trigger (constructed): QueueKeys("ab"), QueueKey(Backspace) or QueueArrow(LeftArrow), QueueKey(Enter), then ReadLine(). Impact: the result holds '\b' or '\0', and Ctrl+D returns "\u0004" instead of null. Round 1 found no org test that queues such keys and then calls ReadLine. Fix: in the loop, shorten the builder on Backspace, skip '\0', and stop on '\u0004', returning null when the line is empty. Recurrence: a rich-input test for each key. Rationale for wontfix: constructed trigger, recorded once; does not block. Round 2: the fix delta does not touch this code, so the status is unchanged.

### M2 — Severity: nit — Status: wontfix

- Axis: general
- Location: readme.md:249

Opportunity, documentation drift. The readme example says ReadLine consumes the constructor input and ReadKey consumes queued keystrokes, and the QueueKey summary (source/timewarp-terminal/test-terminal.input.cs:16) says it queues for the next ReadKey call. Trigger (produced): a reader looking for how to script ReadLine with QueueLine. Impact: the new ReadLine behavior is not described there. Fix: say that Read, ReadLine and ReadKey take queued keys first, then the constructor input. Recurrence: none proposed; this is prose. Rationale for wontfix: the text is incomplete, not wrong; it already left out Read, and the card limits changes to what it names. Round 2: the fix delta does not touch this text, so the status is unchanged.

## Reviewer summary

I reviewed the CI fix made since round 1 and found no new problems. No finding is open, so the disposition stays accepted-exceptions.

- **What failed:** CI run 52014373482 on PR #101 had 1 failing test out of 511. The failing suite was TestTerminalContextIntegration, whose source scan rejects names starting with `Test` in production files. The round 1 docs change had put two references to TestTerminal in the ITerminal color remarks, and round 1 missed that.
- **The fix:** commit 9a17c4c removes both references and changes no code. The remaining text is still correct: on Unix the colors start at -1 and return to it after ResetColor. The scan test itself was not changed.
- **Earlier findings:** M1 and M2 stay wontfix, because this fix does not touch the code or text they describe.

I did not run a build, tests or an audit. I ran one targeted check: a search of the production sources with the scan test's own pattern, to confirm no other file would fail it. It found no matches. The recorded results show a clean build, all 7 tests passing in the affected file, and an audit with zero failures and one warning.

**PR #101 is not ready to merge yet:**
- GitHub reports the pushed head 9a17c4c as conflicting with master, and no CI checks are reported for it. The conflict is only in this task's work.md.
- The local head bd5957a merged cleanly with master in a trial merge, so pushing the current branch should clear the conflict, provided the task files on master and the branch still match.
- CI still has to pass on the new head. The fix has no full test run behind it yet.

I added the round 2 disposition to work.md and left it unstaged for the host.
