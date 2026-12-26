# Disposition

- **By** (every row): claude-opus-5-6 / 987689cf-1b0d-421e-9cd1-d842f5bbbc0e, written `987689cf` below.
- **Independence:** this session raised, revised, and challenged none of the findings. It is the same
  model as the raiser, although `state.md` asked for a different one. The check by a different model is
  challenge round 1.
- **Snapshot:** `eb0ee81da`. The source checkout is clean, and its `HEAD` (`5af21a3`) differs from the
  snapshot only in the excluded host folder.
- **Challenge files:** `R1` is `challenge/round-1/grok-4.7-01a2a2ea-7064-7901-aefe-de079b85e428.md`
  (different model from the raiser). `R2` is
  `challenge/round-2/grok-4.7-01a2a2f3-5599-7d60-8f0a-bc987a86a1ba.md` (same model as R1, fresh context).
- **"Source read"** means this session opened the cited code. **"R1 read"** means the row relies on the
  challenger's reading. No build, test, audit, or probe was run.
- Source paths are relative to `source/timewarp-terminal/` unless they start with another folder.

## Result

| Verdict | Count | Findings |
|---------|-------|----------|
| Accept | 58 | all not named below |
| Revise | 8 | RR-widgets-01, RR-widgets-07, RR-widgets-08, RR-widgets-13, RR-layout-06, RR-layout-10, RR-delivery-02, RR-delivery-08 |
| Escalate | 7 | RR-widgets-09, RR-widgets-10, RR-widgets-15, RR-layout-08, RR-core-io-06, RR-core-io-07, RR-x-01 |
| Reject | 0 | no challenge refuted a finding, and no code read here did |

All seven escalations have the reason `several-decisions` and share one ballot, `../rfc/rfc.md`. None is a
dispute about what the code does. RR-layout-11 and RR-docs-samples-08 stay merged and get no verdict.

## Rules used for the choices

- **Deleting public API.** With no consumer and no source region that asks for the API, the deletion is
  accepted. When a Design region states the goal the API serves, the owner decides. That sends
  RR-core-io-06 and RR-core-io-07 to the ballot: the Design region of `terminal-static.cs` says the class
  "mimics System.Console for easy migration from existing code" and describes both features.
- **Ordinary features with no consumer** stay unless the finding shows a defect or a second way to do the
  same thing. The owner can still remove them when filing the task.
- **Constructed triggers** are accepted when the code breaks its own stated contract. They rank below the
  violations that happen today.

## core-io

### RR-core-io-01

- **Accept.** By `987689cf`. Source read: every failed check in `tests/cancel-key-press-01-basic.cs`
  prints and returns, so the process exits 0. R1 upheld.
- The `ITerminal` cases can be converted now. The static-event cases wait for RR-core-io-07 (ballot
  decision 6), which may delete them.

### RR-core-io-02

- **Accept.** By `987689cf`. Source read: `timewarp-terminal.geometry.cs:138-150` replaces the width only on
  `IOException`, while `iterminal.cs:141-145` promises 80. Only `WriteTable` guards against 0. R1 upheld.
- Take the synthesis resolution (conflict 4): replace the `TestTerminal` guard test with one for the shared
  helper.

### RR-core-io-03

- **Accept.** By `987689cf`. Source read: `ReadLine` reads only `In`, while `Read` and `ReadKey` take from
  `KeyQueue` first (`test-terminal.cs:246-310`). Constructed. R1 upheld.

### RR-core-io-04

- **Accept.** By `987689cf`. Source read: the getters return `Console.ForegroundColor` and
  `Console.BackgroundColor` unchanged, and the documented gray and black apply only on `IOException`. The
  Unix value of -1 is as R1 states. R1 upheld.
- Take R1's fix: document -1 as "unknown" and make `TestTerminal` start and reset to the same value.

### RR-core-io-05

- **Accept.** By `987689cf`. No use of `TimeWarpConsole` or `TestConsole` was found in the consumer
  repositories searched again here. R1 upheld.
- The Design region of `test-console.cs` asks for a lighter double for code that needs only `IConsole`.
  `ITerminal` extends `IConsole`, so `TestTerminal` already does that job. Deleting the type keeps the goal.

### RR-core-io-06

- **Escalate** (`several-decisions`, ballot decision 5). By `987689cf`. The facts are upheld by R1: 12 format
  overloads, `FormatProvider`, and no consumer. Source read: the Design region of `terminal-static.cs`
  asks for both, so deleting them reverses a stated goal.
- R1: "Keeping Console parity is the owner's choice, which the finding already records."

### RR-core-io-07

- **Escalate** (`several-decisions`, ballot decision 6). By `987689cf`. The facts are upheld by R1: no consumer uses
  the static event, and Nuru subscribes on an instance. Source read: the same Design region specifies how
  the static event binds and rebinds, so the deletion is the owner's decision.

### RR-core-io-08

- **Accept.** By `987689cf`. Source read: `Terminal.Instance` reads `TestTerminalContext.Current`, the context
  calls back into `Terminal`, and `Resolve(terminal)` falls back to `TimeWarpTerminal.Default` instead of
  the assigned instance. R1 upheld.
- The evidence gap stays: the task writes the rule "production types do not name test types" into the
  Design region of `terminal-static.cs`. Eight test files in timewarp-ganda change with it.

### RR-core-io-09

- **Accept.** By `987689cf`. The write bridges are repeated in `timewarp-terminal.cs`, `test-terminal.cs`, and two
  files in timewarp-nuru, confirmed by search. R1 upheld.
- Nobody has compiled the default-interface form. If it fails, use one shared helper, as R1 says.

### RR-core-io-10

- **Accept.** By `987689cf`. Source read: every file opened here starts with a file-wide Design region that holds
  the whole type. R1 upheld.
- The first step belongs to timewarp-source-generators: settle TWA0053's open question. This repository
  removes the wrapper after that.

### RR-core-io-11

- **Accept.** By `987689cf`. Source read for `Write` (`terminal-static.write.cs:36-48`); R1 read the other
  five. R1 upheld. One helper is right whatever the ballot decides, because the color overloads are not
  part of RR-core-io-06.

### RR-core-io-12

- **Accept.** By `987689cf`. Source read: `SupportsColor` and `DetectHyperlinkSupport` read the environment
  directly (`timewarp-terminal.cs:151-208`), so a test under redirected output cannot see the other rules.
  R1 upheld.
- Add Ghostty to the hyperlink list only after checking that it renders OSC 8.

### RR-core-io-13

- **Accept**, with RR-layout-11 merged in. By `987689cf`. Source read: the attribute is public, and
  `layout-engine.cs:19-21` gives the reason "Public contract name" on an internal type. R1 upheld.

### RR-core-io-14

- **Accept.** By `987689cf`. Source read: the constructor reads two public properties to silence a warning, and
  `ReadKey` always queues Enter before its `Count > 0` test, so the other arm cannot run. R1 upheld.

### RR-core-io-15

- **Accept.** By `987689cf`. Source read: `AGENTS.md` lists `test-console.cs` as needing explicit bridges, but
  `TestConsole` implements only `IConsole`. R1 upheld. Documentation drift: the fix edits the document.
- Delete the section now, and the file after RR-core-io-05 and RR-core-io-09.

## widgets

### RR-widgets-01

- **Revise.** By `987689cf`. Source read: `AddSpareCells` (`widgets/table-widget.widths.cells.cs:30-52`) skips
  only columns at `MaxWidth` and never sees which columns grow. R1 upheld the violation and revised the
  fix; R2 upheld that revision.
- **Corrected finding:** when every Grow column is at its cap, the spare cells go to columns that must not
  grow, such as key columns.
- **Corrected fix:** keep `AddSpareCells`, because it also corrects Flexbox rounding. Pass it `grow` and
  skip slots whose value is not positive. Add a wide-window test with a key column beside a capped text
  column.

### RR-widgets-02

- **Accept.** By `987689cf`. Source read: `MeasureNaturalWidths` starts from the header width with no
  `ShowHeaders` test (`widgets/table-widget.widths.cs:100`). R1 upheld. Fix together with RR-widgets-05.

### RR-widgets-03

- **Accept.** By `987689cf`. Source read: `RenderWithoutBorder` only splits lines (`widgets/panel-widget.cs:112-120`).
  Constructed. R1 upheld.
- What a borderless panel does with a header is an evidence gap. The task records the choice in the
  file's Design region.

### RR-widgets-04

- **Accept.** By `987689cf`. Source read: for a column that neither grows nor shrinks, no pass in `AssignSlot`
  reads `MinWidth`. Constructed. R1 upheld.
- Remove the parameter from `AddKeyColumn`. RR-widgets-11 does this if it lands first.

### RR-widgets-05

- **Accept.** By `987689cf`. Source read: `ColumnOverhead` counts every column, while drawing skips columns of width
  0 (`widgets/table-widget.layout.cs:112`). Constructed today, and easy to reach once RR-widgets-02 is
  fixed. R1 upheld. Fix both in one change.

### RR-widgets-06

- **Accept.** By `987689cf`. Source read: `Header` and `Title` go into the line unchanged (`widgets/panel-widget.cs`
  `RenderTopBorder`, `widgets/rule-widget.cs:75-97`). Constructed. R1 upheld.

### RR-widgets-07

- **Revise.** By `987689cf`. Source read: the four writers contain the same prefix and the same replace step. R1
  upheld the duplication and rejected one part of the fix: "Deleting the short overload is the wrong half
  of the pair".
- **Corrected finding:** four copies of one color decision, and facade methods for panels and rules that
  repeat the extension methods.
- **Corrected fix:**
  1. Keep the short `WriteTable` and `WritePanel` overloads. Jaribu 1.0.0-beta.25 was compiled against the
     short `WriteTable`.
  2. Keep the color arguments. The Design region of `terminal-static.cs` describes them as intended.
  3. Use one internal line writer in Core, built on the reset handling that RR-ansi-text-02 adds to
     `WithStyle`.
  4. Make each facade widget method a one-line call to its extension method.
- This replaces the part of synthesis conflict 1 that deletes the color arguments. If Layout stays a
  separate package without `InternalsVisibleTo`, it uses the public `WithStyle` instead of the internal
  writer.

### RR-widgets-08

- **Revise.** By `987689cf`. Source read: the second `RunFlexPass` pins every slot to the whole-number width the
  first pass returned. R1 revised the finding; R2 upheld the revision.
- **Corrected finding:** one solver step does nothing, not two.
- **Corrected fix:** delete the second `RunFlexPass` and the `pinned` argument, and correct the Design
  sentence that says "a second pass pins the widths". Keep `AddSpareCells` as RR-widgets-01 narrows it. Keep
  `TrimToContainer` until the width test of RR-x-02 shows it is never entered.
- Sharing `ToCell` with Layout waits for ballot decision 2.

### RR-widgets-09

- **Escalate** (`several-decisions`, ballot decision 1). By `987689cf`. R1 upheld the facts and picked no side. The
  Design region of `widgets/table-widget.widths.cs` states the current choice, so changing it needs a
  decision. Fixing RR-widgets-01, -05, and -08 does not wait for it.

### RR-widgets-10

- **Escalate** (`several-decisions`, ballot decision 4). By `987689cf`. R1 upheld the facts and picked no side. The
  current drop rule is specified in task 049 and enforced by `tests/table-widget-10-column-roles.cs`, so
  this is a proposed change of behavior, not a defect.

### RR-widgets-11

- **Accept.** By `987689cf`. Source read: `AssignSlot` has a separate rule for `Grow` with `Shrink = false`, a pair no
  builder method produces. R1 upheld. It closes RR-widgets-04. The one direct `Grow = true` in
  timewarp-ganda moves to a role.

### RR-widgets-12

- **Accept.** By `987689cf`. R1 read the hand-written copies in the three `Build()` methods and upheld. Table rows
  still need a copy in `AddRow`.

### RR-widgets-13

- **Revise.** By `987689cf`. R1 upheld with a split: "Leave the color arguments, row separators, and `Middle` as the
  owner's choice."
- **Corrected finding:** some widget members are second names or second ways to do one thing, and nobody
  uses them.
- **Corrected fix:** delete `ToTable()`, `ToPanel()`, `ToRule()`, `Expand`, and `HeaderColor`. Make
  `BoxChars` and `LineChars` internal. Keep the color arguments (see RR-widgets-07), `ShowRowSeparators`,
  and `TruncateMode.Middle`, which RR-ansi-text-09 publishes.

### RR-widgets-14

- **Accept.** By `987689cf`. Source read for the corner methods in `widgets/box-chars.cs`: one switch each, ending in
  a blank catch-all. R1 upheld.

### RR-widgets-15

- **Escalate** (`several-decisions`, ballot decision 7). By `987689cf`. R1 upheld it as an evidence gap. Source read:
  the color arguments check `SupportsColor`, while `BorderColor` and `Rule.Color` do not. No Design region
  gives the rule for widget properties, so somebody has to choose it.

## ansi-text

### RR-ansi-text-01

- **Accept.** By `987689cf`. Source read: a word keeps its trailing space (`widgets/ansi-string-utils.wrap.cs:263-269`),
  so a word that exactly fills the line counts as too long. `BreakLongWord` then puts the space on a new
  line. R1 upheld. Highest-ranked finding.

### RR-ansi-text-02

- **Accept.** By `987689cf`. Source read: `WithStyle` is `colorCode + text + Reset` (`ansi-color-extensions.cs:29`), so
  an inner reset ends the outer style. R1 upheld. RR-widgets-07 builds on this fix.

### RR-ansi-text-03

- **Accept.** By `987689cf`. Source read: `1F6DC-1F6EC` is measured as 2, which contradicts the rule in the file's own
  Design region for U+1F6E0. The totals (826 and 279) were not recounted here or in R1. Constructed. R1
  upheld.

### RR-ansi-text-04

- **Accept.** By `987689cf`. Source read: both paths measure a tab as 0 (`widgets/unicode-width.cs:45-48,357-361`).
  Constructed. R1 upheld.

### RR-ansi-text-05

- **Accept.** By `987689cf`. Source read: the expression at `widgets/ansi-string-utils.cs:49` covers CSI, OSC, and
  two-byte sequences ending in `@` to `_`. Constructed. R1 upheld.
- Of the two fixes, take the smaller: narrow the Design sentence to those forms. No consumer puts other
  sequences in a cell.

### RR-ansi-text-06

- **Accept.** By `987689cf`. Source read: words end at `char.IsWhiteSpace` (`widgets/ansi-string-utils.wrap.cs:265`),
  which includes the non-breaking space. Constructed. R1 upheld.

### RR-ansi-text-07

- **Accept.** By `987689cf`. Source read: the style and link state pass through `WrapText`, `AppendWord`,
  `StartNewLine`, and `BreakLongWord` as separate parameters. R1 upheld.

### RR-ansi-text-08

- **Accept.** By `987689cf`. R1 upheld. Delete the CSS block and its methods. The Design region of `ansi-colors.cs`
  covers only the `ConsoleColor` mapping and gives no reason for the CSS names. The count of 42 inaccurate
  colors was not redone. The background methods stay.

### RR-ansi-text-09

- **Accept.** By `987689cf`. Source read: ellipsis truncation and the middle cut are private to `Table`
  (`widgets/table-widget.layout.cs:325-361`). R1 upheld.

### RR-ansi-text-10

- **Accept.** By `987689cf`. R1 read the repeated branches and upheld. Take the consolidation: one internal `Format`,
  one-line facade methods, and an internal `AnsiHyperlinks`. The link feature itself stays.

### RR-ansi-text-11

- **Accept.** By `987689cf`. Source read: the ASCII check runs after `GetTextElement()` has made the string
  (`widgets/unicode-width.cs:349-361`). R1 upheld, with a condition kept here: "Land it only if a
  measurement of a real table says the allocation is the cost."

### RR-ansi-text-12

- **Accept.** By `987689cf`. Source read: the 1.0 notes in the Design regions of `ansi-colors.cs` and
  `ansi-hyperlink-extensions.cs`, and `other2leafLaidOutLeaf` in `layout-canvas.cs`. R1 upheld.

## layout

Which package these fixes land in depends on ballot decision 2 (RR-layout-08). The one use of Layout found
outside this repository is a copy of `samples/layout-dashboard.cs` in timewarp-jenzi, made for a video.

### RR-layout-01

- **Accept.** By `987689cf`. Source read: a leaf's natural width becomes `FlexBasis` in either direction
  (`layout-engine.cs:256-259`), and in a column the basis is a height. Constructed. R1 upheld.

### RR-layout-02

- **Accept.** By `987689cf`. Source read: `ComposeRow` throws for any X left of the cursor, and the cursor starts at 0
  (`layout-canvas.cs:60-74`). Constructed. R1 upheld.
- Place a row that does not fit from the left, and record that rule in the Design region. The 70 over-wide
  layouts stay unverified.

### RR-layout-03

- **Accept.** By `987689cf`. Source read: the canvas pads short lines but never cuts long ones, and a panel prefers its
  own `Width` to the width it is given (`widgets/panel-widget.cs:124`). Constructed. R1 upheld.

### RR-layout-04

- **Accept.** By `987689cf`. Source read: a bordered table's minimum is the constant 4 (`widget-measure.cs:191-194`),
  although several columns need more. Constructed. R1 upheld.

### RR-layout-05

- **Accept.** By `987689cf`. Source read: `GetTextMinWidth` measures single runes, so an emoji that needs U+FE0F counts
  as 1 (`widget-measure.cs:105-120`). Constructed. R1 upheld.

### RR-layout-06

- **Revise.** By `987689cf`. Source read: `Row` and `Column` always store default options
  (`layout-builder.cs:227-258`), so the nested `Grow` handling at `layout-engine.cs:142` never applies.
- **Corrected finding:** the Purpose region of `flex-item-builder.cs` and one engine branch describe an
  option that no caller can set.
- **Corrected fix:** correct the Purpose region and remove the nested `Grow` branch. Keep `FlexShrink` at 1
  for nested containers, which today's default options set. Add `Row(flex, configure)` and
  `Column(flex, configure)` when a consumer needs them.
- **Dissent:** R1 upheld the added overloads: "A fixed sidebar beside a growing column cannot be written."
  That is true, but no org repository writes one. R1 also names this smaller fix as the alternative.

### RR-layout-07

- **Accept.** By `987689cf`. Source read: `GetPanelMinWidth` repeats the panel's own formula (`widget-measure.cs:138-147`,
  `widgets/panel-widget.cs:129`). R1 upheld.
- After ballot decision 2. If Layout moves into Core, the measuring contract can be internal.

### RR-layout-08

- **Escalate** (`several-decisions`, ballot decision 2). By `987689cf`. R1 upheld the facts and picked no side. The
  original reason, keeping Flexbox out of Core, no longer holds, and no Design region gives a new one.

### RR-layout-09

- **Accept.** By `987689cf`. Source read: `LayoutBuilder : IBuilder<Layout>` (`layout-builder.cs:12`), while the project
  lists only Flexbox and Core. R1 upheld.
- The reference is needed only if the interface stays (decision 3) and Layout stays a separate package
  (decision 2). Otherwise this closes without its own change.

### RR-layout-10

- **Revise.** By `987689cf`. R1 revised the finding, and R2 revised it again. R2's text is taken as written, without
  another challenge. Source read: it matches the code.
- **Corrected finding and fix:**
  - Delete `isRoot`, `LaidOutLeaf.Leaf`, and `ToLayout`.
  - Keep the node-to-leaf lookup. Fill it in pass 2 and delete the loop that inverts it.
  - Delete the `yogaHeight` preference and keep the pass 2 height pin.
  - Delete the `height <= 0` return. It is not the rule for negative positions; RR-layout-02 is.
- **Dissent:** R1 would keep the `height <= 0` return until RR-layout-02 is decided. R2 showed that the
  RR-layout-02 failure has a negative X, not a negative Y, so the return never runs there.

### RR-layout-12

- **Accept.** By `987689cf`. Source read: the readme promises a floor of 4 for bordered widgets, while a panel with
  default padding needs 5. R1 upheld. Documentation drift. The table sentence waits for RR-layout-04.

## delivery

### RR-delivery-01

- **Accept.** By `987689cf`. Source read: each `.snupkg` is pushed after its `.nupkg`
  (`tools/dev-cli/endpoints/workflow.release.cs:305-314`). Step 2 stops on any non-zero exit, and DevCli
  sets one when every package version is already published. R1 upheld. Not reproduced against NuGet.

### RR-delivery-02

- **Revise.** By `987689cf`. Source read: both early returns in `verify-samples.cs` report success. R1 widened the
  finding; R2 upheld the wider version.
- **Corrected finding:** the command succeeds without checking anything when `samples/` is missing or has
  no `.cs` file.
- **Corrected fix:** find the root with `Git.FindRoot()` and throw when it returns null, as `dev test`
  does. Fail in both empty cases.

### RR-delivery-03

- **Accept.** By `987689cf`. Source read: the push filter is a list of build paths (`.github/workflows/workflow.yml:15-27`),
  while DevCli treats only `kanban/` as non-shipping (`release-guard.cs`). A documentation-only merge has
  no run, and the release then refuses it. Constructed. R1 upheld.
- `paths-ignore: ['kanban/**']` keeps what the workflow comment wants: a kanban-only push still gets no run.
  Rewrite that comment in the same change.

### RR-delivery-04

- **Accept.** By `987689cf`. R1 upheld the duplication; the line count was not redone. The work belongs to timewarp-nuru.
  RR-delivery-01 is best fixed there, once.

### RR-delivery-05

- **Accept.** By `987689cf`. R1 upheld the structure. That process startup is the main cost is a hypothesis, so the task
  starts by timing one combined run. After RR-core-io-01.

### RR-delivery-06

- **Accept.** By `987689cf`. Source read: `verify-samples.cs` finds the root by its own rule, passes `--help`, and calls
  `Environment.Exit(1)`. R1 upheld. Do it together with RR-delivery-02.

### RR-delivery-07

- **Accept.** By `987689cf`. Source read: the `ci` job has `actions: write` for artifact pruning, which runs only after an
  upload on a master push (`workflow.yml:72-76,108,120`). R1 upheld.

### RR-delivery-08

- **Revise.** By `987689cf`. Source read: `checkout`, `setup-dotnet`, and `upload-artifact` are at v4. R1 upheld, with
  the pin left to the owner: "Pin the release-job actions to a commit if the owner wants that".
- **Corrected finding:** three action versions are old. Whether org workflows pin actions to commits is an
  evidence gap, not a defect.
- **Corrected fix:** move the three actions to the versions other org repositories use. Propose the pinning
  rule separately, as a `ganda repo audit` check.

### RR-delivery-09

- **Accept.** By `987689cf`. Source read: the clean step passes no configuration (`tools/dev-cli/endpoints/workflow.cs:114`).
  R1 upheld. Delete the step.

### RR-delivery-10

- **Accept.** By `987689cf`. Source read: `IDE1006` is `none`, so the naming rules cannot report. The interceptor
  property is set twice, and `dev.jsonc` still has `checkVersionStrategy`. R1 upheld.
- Turn on `IDE1006` and look at the result before deleting the naming rules. Confirm that
  `ganda repo audit --fix` does not put the removed `.editorconfig` lines back. Whatever it writes is policy.

### RR-delivery-11

- **Accept.** By `987689cf`. Source read: `tools/dev-cli/endpoints/test.cs:10` says 47 runfiles while `tests/` holds 54
  `.cs` files, and `tools/dev-cli/Directory.Build.props` says `ITerminal` has no async methods. R1 upheld.
- Leave the IL2026 and IL3050 suppressions until a build shows they are unused.

## docs-samples

Every row here except RR-docs-samples-04 and -05 is documentation drift. The fix edits the document.

### RR-docs-samples-01

- **Accept.** By `987689cf`. Source read: `readme.md:3` names 2.0.0-beta.1, and the readme and the skill name Builder as
  the only dependency although Core also references Flexbox. R1 upheld.
- Remove the version and both dependency sentences. That is correct under every ballot outcome, so it does
  not wait.

### RR-docs-samples-02

- **Accept**, with RR-docs-samples-08 merged in. By `987689cf`. Source read: the skill never mentions `AddKeyColumn`,
  `AddTextColumn`, or `DropPriority`. R1 upheld. After RR-widgets-11, which removes most of the text to
  correct.

### RR-docs-samples-03

- **Accept.** By `987689cf`. Source read: the readme example assigns to a `using` variable, which does not compile. R1
  upheld.

### RR-docs-samples-04

- **Accept.** By `987689cf`. Source read: `samples/table-widget.cs:9-13` says a Grow column can get zero width, but the
  solver gives it a floor. `samples/layout-dashboard.cs` prints an old version. R1 upheld.

### RR-docs-samples-05

- **Accept.** By `987689cf`. The five files are tracked, confirmed with `git ls-files`. R1 upheld. They remain in git
  history.

### RR-docs-samples-06

- **Accept.** By `987689cf`. Source read: `documentation/dependents.md` says timewarp-nuru uses `TimeWarpConsole`, and no
  such use was found there. R1 upheld. The total number of dependents was not recounted.

### RR-docs-samples-07

- **Accept.** By `987689cf`. Source read: the guide's list lacks `.config/dotnet-tools.json`, `readme.md`, and
  `assets/logo.png`, which the workflow has. R1 upheld. Coordinate with open task 058, which edits the same
  guide.

## Cross-boundary

### RR-x-01

- **Escalate** (`several-decisions`, ballot decision 3). By `987689cf`. R1 upheld the facts and asked to route the
  convention question as an evidence gap. Checked here: timewarp-nuru and timewarp-ramani builders also
  implement `IBuilder<T>`, so the pattern is in use. No Terminal Design region, no org skill, and nothing in
  timewarp-source-generators requires it.

### RR-x-02

- **Accept.** By `987689cf`. R1 upheld. Add each rule in the same change as the fix it covers, so the suite stays green.
  RR-layout-01 needs its own test.

Status: complete
