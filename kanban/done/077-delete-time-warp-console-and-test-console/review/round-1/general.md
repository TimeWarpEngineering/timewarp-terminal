# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 6dec314c1228da43c0acca193b20b136f70ba1fb..239e2d37f3ffe6164c675e7dfaa2abdebb4a0324
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: nit — Status: open

- Location: tests/stream-access-01-basic.cs:7

Opportunity. The file no longer tests what it says it tests. Trigger (produced): this change deleted all 17 stream tests and left one test, Should_chain_console_writes_on_the_same_terminal, which checks the ITerminal write bridges and GetErrorLines. The Purpose region still says 'Test IConsole stream access APIs', the class is ConsoleStreamAccessTests, and the tag is Stream. Impact: the Purpose region is false, and someone looking for the bridge test will not find it by file name, class or tag. Fix: move the test to a file named for it, for example tests/console-write-01-chaining.cs, with a matching Purpose, class name and tag, and delete stream-access-01-basic.cs; stream-access-02-terminal.cs already covers the streams. The dev CLI finds tests by listing tests/*.cs, so no list needs an edit. Update the test file name in the work.md validation record. Recurrence: none needed.

### M2 — Severity: nit — Status: open

- Location: source/timewarp-terminal/iterminal.cs:10

Opportunity. The reason for the new bridge design is not recorded where the bridges live. Trigger (produced): this change deleted both statements about the bridges, the AGENTS.md pattern section and the Design line in timewarp-terminal.cs, and the ITerminal Design region still describes only the 'new' return types. Impact: nothing tells a maintainer that ITerminal owns the IConsole Write, WriteLine and WriteErrorLine bridges, so a new implementer may copy them again, as timewarp-nuru does today. Fix: add one line to the ITerminal Design region, for example 'ITerminal implements the IConsole sync writes explicitly by forwarding to its own members, so implementers write only the ITerminal versions.' Recurrence: the interface itself supplies the bridges; the Design line records why.

## Reviewer notes

Reviewed the full diff against master, the task spec, the implementer's restatement and record, and the originating findings RR-core-io-05, -09 and -15 in task 065.

Correctness: the explicit implementations in ITerminal forward to the 'new' ITerminal members, so an IConsole call reaches the implementer's method and returns the same instance. There is no recursion, and null messages pass through as before. TimeWarpTerminal and TestTerminal lose only the duplicate bridges. External implementers in timewarp-nuru (nuru-call-terminal.cs and repl-49-redirected-input.cs) keep their own explicit versions, which remain valid. GetErrorLines is the same code as the deleted TestConsole version.

Deletions: no reference to either type remains in source, tests, samples, readme, documentation or the skill. A search of the org master checkouts found no code consumer. The folder AGENTS.md was removed as the task asked. The suppression baseline entries for the edited tests still match the remaining pragmas.

Tests: I compared the deleted TestConsole cases with the remaining TestTerminal cases for encoding, redirection, streams, redirected writers and reads. Each has an equivalent, so this is not a weakened check. The new test exercises the bridges through an IConsole parameter and checks identity, stdout and the error lines.

Record: build, four targeted test files and the audit are recorded as passing. The full suite is not recorded and is left to CI. Master is ahead only by kanban commits and merges cleanly.

Conclusion: no bugs. Two nits remain: a test file whose Purpose and name no longer match its content (M1), and a missing Design line for the bridges (M2).
