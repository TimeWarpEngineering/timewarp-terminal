# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 6dec314c1228da43c0acca193b20b136f70ba1fb..239e2d37f3ffe6164c675e7dfaa2abdebb4a0324
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 2 | 0 | 0 |

## Issues


### M1 — Severity: nit — Status: open

- Axis: general
- Location: tests/stream-access-01-basic.cs:7

Opportunity. The file no longer tests what it says it tests. Trigger (produced): this change deleted all 17 stream tests and left one test, Should_chain_console_writes_on_the_same_terminal, which checks the ITerminal write bridges and GetErrorLines. The Purpose region still says 'Test IConsole stream access APIs', the class is ConsoleStreamAccessTests, and the tag is Stream. Impact: the Purpose region is false, and someone looking for the bridge test will not find it by file name, class or tag. Fix: move the test to a file named for it, for example tests/console-write-01-chaining.cs, with a matching Purpose, class name and tag, and delete stream-access-01-basic.cs; stream-access-02-terminal.cs already covers the streams. The dev CLI finds tests by listing tests/*.cs, so no list needs an edit. Update the test file name in the work.md validation record. Recurrence: none needed.

### M2 — Severity: nit — Status: open

- Axis: general
- Location: source/timewarp-terminal/iterminal.cs:10

Opportunity. The reason for the new bridge design is not recorded where the bridges live. Trigger (produced): this change deleted both statements about the bridges, the AGENTS.md pattern section and the Design line in timewarp-terminal.cs, and the ITerminal Design region still describes only the 'new' return types. Impact: nothing tells a maintainer that ITerminal owns the IConsole Write, WriteLine and WriteErrorLine bridges, so a new implementer may copy them again, as timewarp-nuru does today. Fix: add one line to the ITerminal Design region, for example 'ITerminal implements the IConsole sync writes explicitly by forwarding to its own members, so implementers write only the ITerminal versions.' Recurrence: the interface itself supplies the bridges; the Design line records why.

## Reviewer summary

Round 1 review of task 077 at 239e2d3. The product change is correct and matches both the task and the implementer's restatement, so there is no misread to record. Two small nits are open and need one short fix pass.

What I checked:
- TimeWarpConsole and TestConsole are gone. No reference remains in source, tests, samples or current docs. A search of the org repos' master checkouts on this machine found no code that uses either type; the remaining mentions are prose, including published copies of the docs in timewarp-software.
- The three IConsole write bridges are now default implementations on ITerminal, and the copies in TimeWarpTerminal and TestTerminal are removed. The two timewarp-nuru classes that implement ITerminal keep their own explicit bridges, which stay legal.
- GetErrorLines moved to TestTerminal with the same behavior.
- Every deleted TestConsole test has a matching TestTerminal test, and a new test covers chained writes through IConsole.

I ran no build, tests or audit. The implementer recorded a clean build, passing runs of the four affected test files (12, 18, 1 and 19 tests) and an audit with zero failures. The full test suite is not in that record, so CI has to cover it.

Open nits: tests/stream-access-01-basic.cs still says it tests stream access but now holds only the chained-write test (M1), and the ITerminal Design region does not mention that it now owns the bridges (M2).

Follow-up outside this task: timewarp-nuru can delete its own bridge copies, already listed as T30 in the repository review.

## Reviewer detail

fix pass needed for open findings M1, M2
