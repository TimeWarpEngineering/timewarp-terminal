# RFC: seven choices from the repository review

**Status:** open. No ballots yet.

- **Author:** claude-opus-5-6 / 987689cf-1b0d-421e-9cd1-d842f5bbbc0e, 2026-12-23
- **Host task:** 065. **Snapshot:** `eb0ee81da`
- **This is working material, not a rule.** Each outcome is recorded under its finding in
  `../repo-review/disposition.md`. Nothing is changed or filed because of this ballot.

## Why this exists

The review ended with seven questions whose facts are settled and whose answer is a choice. A challenger on
a different model upheld the facts of each. The evidence is in the boundary files under
`../repo-review/boundaries/`, in `../repo-review/synthesis.md` for RR-x-01, and in
`../repo-review/challenge/round-1/`.

**Out of scope:** the other 66 findings, which already have verdicts in `../repo-review/disposition.md`.

Decision 2 depends on decision 1. The others are independent. Source paths are relative to
`source/timewarp-terminal/` unless they start with another folder.

## Decision 1: Does Flexbox stay in Core? (RR-widgets-09)

**Now:** Core uses `TimeWarp.Flexbox` only to size table columns. The Design region of
`widgets/table-widget.widths.cs` and task 049 chose this to replace about 500 lines of hand-written
arithmetic. The two width files now total 582 lines, comments included.

| Option | For | Against |
|--------|-----|---------|
| A. Keep Flexbox | it is the stated design, and it works | every Core consumer gets a second package for one feature |
| B. Write a whole-number solver in one file | removes the dependency and the rounding corrections | its size and risk are a hypothesis; nobody has written it |

**Author lean:** A. The accepted fixes to RR-widgets-01, -05, -08, and -11 shrink the solver either way.
Reopen the question only with a prototype that passes the `table-widget-*` tests.

## Decision 2: Does Layout stay a separate package? (RR-layout-08)

**Now:** task 023 split Layout off to keep Flexbox out of Core. Core has since taken Flexbox. Both packages
share a version and release together, and Core opens its internals to Layout. The only use found outside
this repository is a copy of the layout sample in timewarp-jenzi.

| Option | For | Against |
|--------|-----|---------|
| A. Move the 11 source files into Core | one package fewer; no `InternalsVisibleTo`; no second facade class | Flexbox types become part of Core's public API; harder to undo if Flexbox leaves Core |
| B. Keep it separate and write down why | no move; keeps Core's public API free of Flexbox types | two packages to release for no known user |
| C. Retire it until something needs it | removes the most code, and most `layout` findings with it | loses working code; task 023 calls it a proving ground for timewarp-tui |

**Author lean:** A if decision 1 keeps Flexbox, B if it does not. Whether timewarp-tui still plans to use
Layout was not checked. If it does not, C deserves a serious look.

## Decision 3: Do the builders keep `IBuilder<T>` from TimeWarp.Builder? (RR-x-01)

**Now:** the interface is the only thing Core uses from that package. No code was found that takes a
Terminal builder as an `IBuilder<T>`. Builders in timewarp-nuru and timewarp-ramani implement it too, but no
Terminal Design region, org skill, or analyzer source searched asks for it.

| Option | For | Against |
|--------|-----|---------|
| A. Remove the interface and the package reference | one dependency fewer for every consumer; also closes RR-layout-09; no method changes | Terminal differs from the other org libraries |
| B. Keep it and record the convention in a Design region | consistent across libraries | keeps a dependency that no code uses |

**Author lean:** A. If the convention matters, B needs the rule written down for all libraries, not only
this one.

## Decision 4: When should optional columns drop? (RR-widgets-10)

**Now:** optional columns drop until the rest fit at their full, unwrapped width. Task 049 specifies this and
`tests/table-widget-10-column-roles.cs` enforces it. Wrapping came later. In `ganda usage`, one long
`screen` value can therefore hide optional columns although `screen` could wrap.

| Option | For | Against |
|--------|-----|---------|
| A. Keep today's rule | specified and tested; tables stay short | one long cell decides what the user sees |
| B. Count a wrapping Grow column at its `MinWidth` when it states one | keeps more columns; tables without a `MinWidth` do not change | rows get taller; `ganda usage` has to add a `MinWidth` to benefit |

**Author lean:** B. It changes nothing until a table asks for it.

## Decision 5: Do the format overloads and `FormatProvider` stay? (RR-core-io-06)

**Now:** `Terminal.Write("{0}", x)` and its variants are 12 overloads plus ambient state that every test context
must restore. The Design region of `terminal-static.cs` wants a drop-in replacement for `System.Console`.
No consumer calls them; callers use interpolated strings.

| Option | For | Against |
|--------|-----|---------|
| A. Delete the overloads and `FormatProvider` | removes about 200 lines and the ambient state | code moved from `Console` with format strings has to change |
| B. Replace the 12 with 3 `params ReadOnlySpan<object?>` overloads | keeps the drop-in goal with less code | keeps `FormatProvider` and its state, for no known user |
| C. Keep them as they are | no work | the most code, for no known user |

**Author lean:** A. If the drop-in goal still matters, B.

## Decision 6: Does the static `Terminal.CancelKeyPress` stay? (RR-core-io-07)

**Now:** the static event needs its own handler list, a bound terminal, a forwarder, and a hook in the
`Instance` setter. The same Design region describes that behavior. No consumer uses it; Nuru subscribes on
an `ITerminal`. Two parallel test scopes that both subscribe would share the first scope's terminal.

| Option | For | Against |
|--------|-----|---------|
| A. Delete it | removes the state and the parallel-test hazard; callers write `Terminal.Instance.CancelKeyPress += …` | `Console.CancelKeyPress` no longer has a direct counterpart |
| B. Keep it, with one binding per terminal | keeps the counterpart and fixes the hazard | more code for no known user |

**Author lean:** A. The answer also decides which cases of `tests/cancel-key-press-01-basic.cs` are converted
under RR-core-io-01.

## Decision 7: Do widget colors follow `SupportsColor`? (RR-widgets-15)

**Now:** `BorderColor`, `HeaderColor`, and `Rule.Color` are written even when output is redirected or
`NO_COLOR` is set. The `ConsoleColor` arguments of the same methods do check. No rule says which is right.

| Option | For | Against |
|--------|-----|---------|
| A. Yes: remove color codes where widget lines are written | one rule for every widget write; no escape codes in files or pipes | also removes colors a caller put in a cell with `.Cyan()` |
| B. No: the caller decides, and the Design region says so | no code change; matches string helpers such as `.Cyan()` | escape codes end up in redirected output |

**Author lean:** A, in the shared line writer from RR-widgets-07. `Render()` keeps returning the colors, so a
caller that wants them can still get them.

## Ballot template

```markdown
### <agent/model name> — <date>
**Overall:** <one line>
**Decision 1 (Flexbox in Core):** <A or B> — <why>
**Decision 2 (Layout package):** <A, B, or C> — <why>
**Decision 3 (IBuilder):** <A or B> — <why>
**Decision 4 (optional columns):** <A or B> — <why>
**Decision 5 (format overloads):** <A, B, or C> — <why>
**Decision 6 (static CancelKeyPress):** <A or B> — <why>
**Decision 7 (SupportsColor):** <A or B> — <why>
**Anything the author missed:** <…>
```

## Reviewer opinions

None yet. No participants are named, because the owner has not named any. The owner may also decide directly
without ballots.

## Tally

| # | Topic | Finding | Author lean | Ballots | Status |
|---|-------|---------|-------------|---------|--------|
| 1 | Flexbox in Core | RR-widgets-09 | A | none | open |
| 2 | Layout package | RR-layout-08 | A if 1 is A, else B | none | open |
| 3 | IBuilder | RR-x-01 | A | none | open |
| 4 | optional columns | RR-widgets-10 | B | none | open |
| 5 | format overloads | RR-core-io-06 | A | none | open |
| 6 | static CancelKeyPress | RR-core-io-07 | A | none | open |
| 7 | SupportsColor | RR-widgets-15 | A | none | open |
