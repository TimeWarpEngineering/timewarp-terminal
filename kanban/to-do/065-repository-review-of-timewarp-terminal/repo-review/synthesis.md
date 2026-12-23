# Synthesis

- Author: claude-opus-5-6 / a9bc6371-75b1-441c-8697-20a6045d4093
- Snapshot: `eb0ee81da`, read in the source checkout. Its `HEAD` (`5af21a3`) differs only in the
  excluded host task folder, and `git status` is empty.
- Independence: all six boundary reviews were written by the same model in other sessions. Agreement
  between them is not independent confirmation. The challenge round has to supply that.
- **One scratch check was run** outside the repository, since deleted. It listed every
  `TimeWarp.Terminal` and `TimeWarp.Builder` type and member that the pinned Jaribu, Amuru, Amuru.Tools,
  and Nuru packages refer to. The Jaribu calls were then read with `ilspycmd`. No repository build, test
  run, or audit was run.

Source paths are relative to `source/timewarp-terminal/` unless they start with another folder.

## Result

| | Count |
|---|---|
| Findings from the six boundaries | 73 |
| Merged as duplicates | 2 |
| New cross-boundary findings | 2 |
| **Open findings** | **73** |
| Violations with a trigger that happens today | 9 |
| Violations with a constructed trigger | 15 |
| Opportunities | 49 |

Three points matter most:

1. **Rendered width is wrong in ordinary use.** Wrapped text gets blank lines (RR-ansi-text-01), key
   columns are stretched (RR-widgets-01), and hidden headers take up space (RR-widgets-02). Every widget
   works out its own width, and no test checks the result over a range of widths (RR-x-02).
2. **Some checks pass without checking.** One test file cannot fail (RR-core-io-01), and
   `dev verify-samples` succeeds when it finds no samples (RR-delivery-02).
3. **Much of the public API has no user in the organization.** Almost all of it can be deleted in one
   step: the packages this repository is built and tested with do not use it. The one exception is under
   **Conflicts between fixes**, number 1.

## Merged findings

### RR-layout-11 into RR-core-io-13

Both report `[TypeStemIdentifier]` with a reason that is false on members nobody outside can see. The
merged finding: the attribute is public for no reason, and it is used to silence a naming rule where the
stated reason does not hold.

- Size: 113 uses in `source/`, 97 of them with "Public contract name; a type-stem rename would break
  callers." At least 16 of those are on internal Layout types.
- Fix: make the attribute internal, rename the private and internal members, and drop it there.

### RR-docs-samples-08 into RR-docs-samples-02

RR-docs-samples-02 reports that the skill's table section is out of date. RR-docs-samples-08 gives the
cause: the width rules are written out in five places. The merged finding keeps both.

- Fix: the XML comments hold the exact rules. The readme keeps the column-role table and one example. The
  skill points there. Correct the `MinWidth` comment, which promises a floor that the last width pass
  ignores.
- The wrong text in `samples/table-widget.cs` stays with RR-docs-samples-04.

Not merged, although they touch the same code: RR-core-io-11 and RR-widgets-07 (plain text and widget
lines have separate writers), RR-delivery-02 and -06 (a wrong result and a duplication), and
RR-docs-samples-07 with RR-delivery-01 and -03 (the guide's path list is wrong today whatever happens to
the filter).

## Cross-boundary findings

### RR-x-01

**Opportunity (deletion, includes an evidence gap).** Core depends on `TimeWarp.Builder` for one
interface that nobody calls through.

- **Location:** `timewarp-terminal.csproj:22`; `widgets/table-builder.cs:29`;
  `widgets/panel-widget.cs:259`; `widgets/rule-widget.cs:112`;
  `source/timewarp-terminal-layout/layout-builder.cs:12`
- **Evidence:**
  - The only use of the package here is `: IBuilder<T>` on four builders. That interface has one member,
    `Build()`, which each builder declares anyway. The package's helper methods (`Also`, `Apply`, `Let`,
    `Run`) are not used.
  - In the 33 `master` checkouts on this machine, no code takes a Terminal builder as an `IBuilder<T>`.
    Besides this repository, only timewarp-nuru and timewarp-ramani pin the package, and both do so
    directly.
  - Of the four pinned packages checked, only Nuru refers to Builder types.
- **Trigger:** every project that installs `TimeWarp.Terminal` also gets `TimeWarp.Builder`.
- **Impact:** one more package for every consumer and one more for Terminal to keep up to date. It also
  causes the undeclared dependency in RR-layout-09.
- **Evidence gap:** no Design region or task says why Core takes this dependency. `ganda why` finds only
  the commit that moved the code from timewarp-nuru. Following the organization's builder convention may be
  reason enough. If so, that belongs in a Design region on the project.
- **Fix:** remove the interface from the four builders, the two `global using` lines, and the package
  reference. No method changes. This also closes RR-layout-09. If RR-widgets-09 then removes Flexbox, Core
  has no library dependency left.
- **Recurrence:** the package conformance test proposed as I1 in `architecture.md`, with a list of allowed
  dependencies.

### RR-x-02

**Opportunity (enforcement).** No test checks the basic rules of rendering over a range of widths. Each
boundary review found errors that such a test would catch, and each proposed its own.

- **Location:** `tests/table-widget-08-shrink-drop.cs:277`; `tests/table-widget-10-column-roles.cs:175,209,242`;
  `tests/table-widget-11-word-wrap.cs:183`
- **Evidence:** a search for width loops and random input in `tests/` found only these five. The first
  walks one table from 50 cells down to 9. The others try three or four chosen widths. None covers panels,
  rules, or layouts.
- **Rules that would have caught open findings:**

  | Rule | Finding |
  |------|---------|
  | A column that does not grow is never wider than its visible content | RR-widgets-01, -02 |
  | `MeasureNaturalWidth()` equals the width that `RenderNatural()` draws | RR-widgets-05 |
  | Wrapping never adds a blank line | RR-ansi-text-01 |
  | `Layout.Render(width)` never throws, and every line is exactly `width` cells | RR-layout-02, -03 |
  | Every item with content draws something | RR-layout-04, -05 |

- **Impact:** a narrow or wide window finds these errors instead of a test.
- **Fix:** one test file that builds tables, panels, and layouts from a fixed random seed and checks these
  rules at every width in a range. Add each rule together with the fix it covers, so the suite stays green.
  It also settles whether `TrimToContainer` is ever needed (RR-widgets-08), and it can look for the cause of
  the 70 over-wide layouts that RR-layout-02 left open.
- **Not covered:** RR-layout-01, where every rule holds but the text is one cell wide. It needs its own
  test.
- **Recurrence:** the test itself.

## Conflicts between fixes

These boundary findings propose fixes that do not work together. The resolution here replaces the fix in
the boundary file where they differ. The challenger should test it.

1. **Which `WriteTable` and `WritePanel` overloads to delete.** RR-widgets-07 deletes the short overload of
   each pair. RR-widgets-13 deletes the color arguments, which removes the long one.
   - Jaribu 1.0.0-beta.25 was compiled against the short
     `WriteTable(ITerminal, Action<TableBuilder>)` and calls it in two places to print test results.
     Deleting it would make the test runner here fail when it prints a table. That follows from the
     compiled references and was not run.
   - **Resolution:** keep the short overloads and delete the color arguments. No consumer was found for
     them. Most of the repeated line writing in RR-widgets-07 then disappears. If the owner keeps the
     colors, Jaribu has to be rebuilt before the short overload can go.
2. **`InternalsVisibleTo` from Core to Layout.** RR-layout-07 removes it. RR-widgets-07, RR-widgets-08, and
   RR-core-io-13 use it to share a line writer, `ToCell`, and the attribute.
   - **Resolution:** settle RR-layout-08 first. If Layout moves into Core, the question is gone. If it stays
     separate, take RR-layout-07 and let Layout keep its own `ToCell` and its own internal attribute, as
     other org libraries do. The shared writer is not needed once the color arguments are gone from
     `WriteLayout` too.
3. **`TruncateMode.Middle`.** RR-widgets-13 lists it as unused. RR-ansi-text-09 shows that timewarp-ganda
   wrote the same thing itself.
   - **Resolution:** keep it and make it public through RR-ansi-text-09.
4. **The guard for a window width of 0.** RR-core-io-02 moves it from `WriteTable` into
   `TimeWarpTerminal`. `tests/table-widget-10-column-roles.cs:275` checks the present guard through a
   `TestTerminal`, which the move does not cover.
   - **Resolution:** make the move, and replace that test with one for the shared helper. Any other
     `ITerminal` has to return a real width, as the contract already says.
5. **Zero-width columns.** Fixing RR-widgets-02 alone makes RR-widgets-05 easy to reach. Fix both in one
   change.

## Deleting public API

The delivery review asked whether deletions would break the packages this repository is built and tested
with. Compiled references were checked for Jaribu 1.0.0-beta.25, Amuru and Amuru.Tools 3.0.0-beta.17, and
Nuru 4.0.0-beta.28. The DevCli package ships as source and was searched as text.

| Finding | What goes | Used by those packages |
|---------|-----------|------------------------|
| RR-core-io-05 | `TimeWarpConsole`, `TestConsole` | no |
| RR-core-io-06, -11 | format and color overloads, `FormatProvider` | no |
| RR-core-io-07 | static `CancelKeyPress` | no; Nuru uses the one on `ITerminal`, which stays |
| RR-core-io-08 | `TestTerminalContext` | no; 8 test files in timewarp-ganda use it |
| RR-core-io-13 | public `TypeStemIdentifierAttribute` | no |
| RR-widgets-07 | short `WriteTable` overload | **yes, Jaribu** (conflict 1) |
| RR-widgets-13 | aliases, `Expand`, `HeaderColor`, color arguments, glyph types | no |
| RR-ansi-text-08 | CSS colors and their 15 methods | no; they use `Red`, `Green`, `Yellow`, `Gray`, `Bold`, `WithStyle`, which stay |
| RR-ansi-text-10 | `AnsiHyperlinks` as a public type | no |
| RR-x-01 | `IBuilder<T>` on the builders | no |

These can therefore go in one release without updating the other packages first. Repositories not checked
out on this machine were not searched.

## Root causes

Findings that share a cause are best fixed together. Each keeps its own ID, because each has its own
trigger and needs its own verdict.

| # | Cause | Findings | What fixes the group |
|---|-------|----------|----------------------|
| A | No widget owns its smallest, natural, and exact width, so other code guesses | RR-widgets-02, -03, -05; RR-layout-01, -03, -04, -05, -07, -12; RR-x-02 | the measuring contract in RR-layout-07, checked by RR-x-02. RR-layout-01 needs its own fix in the engine |
| B | The width solver corrects its own result several times | RR-widgets-01, -04, -08, -09, -10, -11 | delete the extra steps, then use one column role |
| C | "Color, then reset" is decided in many places | RR-ansi-text-02, -07; RR-widgets-07, -15; RR-core-io-11 | one helper that reapplies a style after a reset, and one written rule for `SupportsColor` |
| D | Text is not cleaned or measured by one rule before layout | RR-ansi-text-01, -03, -04, -05, -06, -11; RR-widgets-06 | clean line breaks and tabs in `SplitLines`, and generate the width table |
| E | API was added for completeness, without a user | RR-core-io-05, -06, -07, -14; RR-widgets-13; RR-ansi-text-08, -10; RR-layout-10; RR-x-01 | one deletion release |
| F | The terminal's state and limits have no single owner | RR-core-io-02, -03, -04, -08, -09, -12 | apply fallbacks in `TimeWarpTerminal`; put the ambient scope on `Terminal` |
| G | A check can pass without checking | RR-core-io-01, -12; RR-delivery-02; RR-docs-samples-04 | fail when nothing was checked |
| H | Package boundaries have no written reason | RR-widgets-09; RR-layout-08, -09; RR-x-01; RR-docs-samples-01 | decide Flexbox, then Layout, then Builder; record it in Design regions and a conformance test |
| I | Copies of shared code and rules | RR-delivery-01, -03, -04, -06; RR-docs-samples-02, -06, -07 | move the release steps to DevCli, and link instead of copying |
| J | Analyzer rules are met on paper only | RR-core-io-10, -13; RR-ansi-text-12; RR-delivery-10 | settle the rules in timewarp-source-generators, then remove the workarounds |

## Order of work

- **RR-widgets-09, then RR-layout-08.** Whether Flexbox stays in Core decides whether a separate Layout
  package makes sense. RR-docs-samples-01 waits for both and for RR-x-01.
- **RR-widgets-01, -05, and -08 before RR-widgets-09.** They shrink the solver whichever way that goes.
- **RR-widgets-11 before RR-docs-samples-02.** One column role removes most of the text to correct. It also
  closes RR-widgets-04.
- **RR-layout-08 before RR-layout-07 and -10.** The first may move the files.
- **RR-core-io-07 before RR-core-io-01.** It removes most of what the test file covers.
- **RR-core-io-01 before RR-delivery-05.** A combined test program cannot hold that file as it is.
- **RR-delivery-01 inside or after RR-delivery-04.** The pipeline code exists in at least 14 repositories.
- **RR-docs-samples-07 with open task 058**, which already rewrites part of the same guide.

## Decisions for the owner

These are choices, not disputed facts. Disposition decides whether to route them.

| Question | Findings |
|----------|----------|
| Does Flexbox stay in Core? | RR-widgets-09 |
| Does Layout stay a separate package? | RR-layout-08 |
| Does Core keep Builder for the sake of convention? | RR-x-01 |
| Should optional columns stay when the text column could wrap? | RR-widgets-10 |
| How close should `Terminal` stay to `System.Console`? | RR-core-io-06, -07, -11 |
| Do the unused color arguments, row separators, and hyperlinks stay? | RR-widgets-13, RR-ansi-text-10 |
| Do widget colors follow `SupportsColor`? | RR-widgets-15 |

## Ranking

Violations with a trigger that happens today come first, then constructed ones, then Opportunities by how
much code or risk they remove.

### Violations that happen today

| Rank | ID | Why here |
|------|----|----------|
| 1 | RR-ansi-text-01 | blank lines in any wrapped column or panel; reproduced |
| 2 | RR-widgets-01 | affects `ganda herdr sessions` in a wide window; reproduced |
| 3 | RR-core-io-02 | has already hidden a table in CI; only tables are guarded |
| 4 | RR-core-io-01 | the only test of the Ctrl+C rules cannot fail |
| 5 | RR-widgets-02 | affects Nuru's generated help |
| 6 | RR-delivery-01 | a release can end without symbols; rare, and costly to repair |
| 7 | RR-ansi-text-02 | part of a styled message loses its color; reproduced |
| 8 | RR-delivery-02 | a local check reports success after checking nothing; reproduced |
| 9 | RR-core-io-04 | wrong value documented; nothing reads it today |

### Violations with a constructed trigger

| Rank | ID | Why here |
|------|----|----------|
| 10 | RR-layout-01 | an ordinary sidebar layout is unreadable |
| 11 | RR-layout-02 | a narrow window crashes the program |
| 12 | RR-layout-04 | a table disappears without a sign |
| 13 | RR-layout-03 | columns move out of line |
| 14 | RR-delivery-03 | an ordinary documentation merge blocks the next release |
| 15 | RR-widgets-05 | becomes easy to reach once RR-widgets-02 is fixed |
| 16 | RR-core-io-03 | tests can see input in the wrong order |
| 17 | RR-widgets-03 | a borderless panel ignores its settings |
| 18 | RR-ansi-text-04 | a tab moves the border |
| 19 | RR-widgets-06 | a line break splits the frame |
| 20 | RR-widgets-04 | a documented setting does nothing |
| 21 | RR-ansi-text-03 | the width of about 1,100 characters differs from the stated rule |
| 22 | RR-ansi-text-05 | foreign escape sequences are measured as text |
| 23 | RR-ansi-text-06 | breaks at a non-breaking space |
| 24 | RR-layout-05 | one emoji form can disappear |

### Opportunities

| Rank | ID | What it removes or protects |
|------|----|-----------------------------|
| 25 | RR-delivery-04 | about 720 lines copied across repositories |
| 26 | RR-core-io-05 | two types, 455 lines, and their tests |
| 27 | RR-widgets-09 | possibly a dependency; decides later work |
| 28 | RR-layout-07 | measuring code in the wrong package |
| 29 | RR-layout-08 | possibly a package; decides later work |
| 30 | RR-x-02 | the errors behind ranks 1, 2, 5, and others |
| 31 | RR-widgets-07 | three of four line writers |
| 32 | RR-widgets-11 | three settings, one solver rule |
| 33 | RR-widgets-13 | unused widget API |
| 34 | RR-core-io-06 | about 200 lines and ambient state |
| 35 | RR-ansi-text-08 | 139 constants, many inaccurate |
| 36 | RR-core-io-08 | a loop between production code and a test double |
| 37 | RR-core-io-07 | event state nobody uses |
| 38 | RR-x-01 | a dependency for every consumer |
| 39 | RR-widgets-12 | three hand-written copies |
| 40 | RR-delivery-05 | much of a 169-second CI step (hypothesis) |
| 41 | RR-ansi-text-09 | duplicate code in timewarp-ganda |
| 42 | RR-widgets-08 | two solver steps |
| 43 | RR-core-io-11 | about 60 lines |
| 44 | RR-ansi-text-10 | repeated link branches |
| 45 | RR-layout-06 | adds a missing option |
| 46 | RR-widgets-14 | ten switches |
| 47 | RR-ansi-text-07 | repeated close and reopen code |
| 48 | RR-core-io-09 | 12 repeated lines and a prose rule |
| 49 | RR-delivery-06 | duplicate dev CLI steps |
| 50 | RR-core-io-10 | a wrapper that switches off a rule |
| 51 | RR-core-io-13 | a public attribute and false reasons (with RR-layout-11) |
| 52 | RR-core-io-12 | makes the color and link rules testable |
| 53 | RR-widgets-15 | settles a missing rule |
| 54 | RR-widgets-10 | keeps more columns visible |
| 55 | RR-delivery-07 | an unneeded token permission |
| 56 | RR-delivery-08 | old and movable action versions |
| 57 | RR-layout-10 | dead code |
| 58 | RR-core-io-14 | dead code |
| 59 | RR-delivery-10 | settings without effect |
| 60 | RR-docs-samples-02 | outdated guidance for agents (with RR-docs-samples-08) |
| 61 | RR-docs-samples-01 | a false claim on the NuGet page |
| 62 | RR-docs-samples-05 | 1,421 lines of old notes |
| 63 | RR-docs-samples-03 | an example that does not compile |
| 64 | RR-docs-samples-06 | a list that misses most consumers |
| 65 | RR-docs-samples-04 | wrong statements in samples |
| 66 | RR-docs-samples-07 | wrong lines in the release guide |
| 67 | RR-layout-09 | closed by RR-x-01 or RR-layout-08 |
| 68 | RR-ansi-text-11 | allocations; benefit not measured |
| 69 | RR-ansi-text-12 | old history and poor names |
| 70 | RR-delivery-09 | a step that cleans the wrong output |
| 71 | RR-delivery-11 | outdated comments |
| 72 | RR-layout-12 | one wrong number in a readme |
| 73 | RR-core-io-15 | one wrong list |

## Still unverified

- Test, build, and audit results. The review ran none.
- Why 70 of 12,000 random layouts drew a line that is too wide (RR-layout-02).
- The release pipeline against the real NuGet and GitHub (RR-delivery-01).
- Behaviour on Windows, and character widths in real terminals.
- Consumers in repositories that are not checked out on this machine.

Status: complete
