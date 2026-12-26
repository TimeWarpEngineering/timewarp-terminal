# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 97c6c04fc03eba7f34f48cb28f18769e0e7e5fa8..063fda2bf4a21913cad06d95e97a24803a7e99e4
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: skills/terminal/SKILL.md:223

Opportunity (documentation drift). The terminal skill still teaches TestTerminalContext.Use as the primary scoping API at lines 186, 223, 228 and 395. This change makes Terminal.Use(ITerminal) the owner of the scope and reduces TestTerminalContext to a compatibility wrapper; readme.md was updated to match, but the skill was not. Trigger (produced): an agent loads the skill to write a test or to scope a terminal. Impact: new code keeps being written against the compatibility wrapper, and nothing in the skill says that any ITerminal can be scoped. The old sample still compiles, so this is guidance drift and not a break. Fix: replace TestTerminalContext.Use with Terminal.Use in those four places, and say in the Static Terminal Testing section that it accepts any ITerminal. Recurrence: none needed beyond this edit; if the wrapper is deleted later, a search for its name finds any leftovers.

## Reviewer notes

Reviewed the full source, test and readme diff against the merge base, the previous TestTerminalContext implementation, the task, the implementer's restatement and recorded results, the original RR-core-io-08 finding, and callers of the removed members in sibling TimeWarp repositories.

Correctness: Instance reads the innermost scope and falls back to the assigned process-wide terminal. Each Scope holds its own terminal, the previous scope and the previous format provider, so nested scopes restore both, and a forked flow can pop without touching its parent. Dispose acts only when the scope is the current one, so a second dispose does nothing. Disposing scopes out of order would leave the outer one active; the member documentation requires reverse order, and using blocks enforce it. Dropping the async-local reset from the FormatProvider setter is safe, because an override can only be set inside a scope and is restored when that scope ends. TestTerminal.Dispose no longer changes the ambient scope; this is deliberate, recorded in Notes and tested.

Tests: the removed tests covered deleted members. The remaining ones cover nested formatting across an await, null rejection, scope-only restoration, parallel isolation and forked flows. The new source test enforces the boundary rule by matching Test-prefixed names in production files. It finds the source folder through CallerFilePath, as an existing test in this repository does, and ContinuousIntegrationBuild is set only under source/, so I expect no path remapping in CI.

Compatibility: the breaking removals are requested by the task. No remaining caller of the removed members was found in this repository. timewarp-ganda has two Resolve calls to migrate when it takes the new package version.

Documentation: readme.md is updated, but skills/terminal/SKILL.md is not (M1).

Conclusion: the implementation is sound, with one open documentation suggestion.
