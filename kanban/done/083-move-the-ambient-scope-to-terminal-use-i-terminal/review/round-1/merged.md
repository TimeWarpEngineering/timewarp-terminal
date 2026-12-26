# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 97c6c04fc03eba7f34f48cb28f18769e0e7e5fa8..063fda2bf4a21913cad06d95e97a24803a7e99e4
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 1 | 0 | 0 |
| nit | 0 | 0 | 0 |

## Issues


### M1 — Severity: suggestion — Status: open

- Axis: general
- Location: skills/terminal/SKILL.md:223

Opportunity (documentation drift). The terminal skill still teaches TestTerminalContext.Use as the primary scoping API at lines 186, 223, 228 and 395. This change makes Terminal.Use(ITerminal) the owner of the scope and reduces TestTerminalContext to a compatibility wrapper; readme.md was updated to match, but the skill was not. Trigger (produced): an agent loads the skill to write a test or to scope a terminal. Impact: new code keeps being written against the compatibility wrapper, and nothing in the skill says that any ITerminal can be scoped. The old sample still compiles, so this is guidance drift and not a break. Fix: replace TestTerminalContext.Use with Terminal.Use in those four places, and say in the Static Terminal Testing section that it accepts any ITerminal. Recurrence: none needed beyond this edit; if the wrapper is deleted later, a search for its name finds any leftovers.

## Reviewer summary

Round 1 review of task 083 at 063fda2. The change does what the task asks. Terminal.Use(ITerminal) now owns the ambient scope, both Resolve overloads are gone, TestTerminalContext is a one-line forwarder, and the boundary rule is in the Design region of terminal-static.cs with a source test. The implementer's restatement matches the task, so there is no misread to record.

I found no behavior bugs by reading the code. Nested, forked and parallel scopes restore correctly, and scoped formatting is restored with the terminal. There is one open suggestion, M1: skills/terminal/SKILL.md still teaches TestTerminalContext.Use as the recommended API, although readme.md was moved to Terminal.Use in this change.

I ran no build, tests or audit, and no targeted command was needed. The recorded results cover a clean build, the 8 tests in the changed test file, and the repo audit. They do not record a full test-suite run, so that rests on CI. No pull request exists yet, so there was no CI result to check.

Follow-up outside this repo: timewarp-ganda master still calls TestTerminalContext.Resolve(new TimeWarpTerminal()) twice, at tests/timewarp-ganda-tests/agent-orchestrate-service.task-work.tests.cs lines 490 and 494. Ganda pins TimeWarp.Terminal 2.0.0-beta.10, so nothing breaks today, but those calls will stop compiling when it takes the version with this change. Terminal.Instance is the likely replacement. The task orders the deletion, so this is not a finding here. The repository review's statement that Resolve had no consumer callers no longer holds.

## Reviewer detail

fix pass needed for open findings M1
