# Challenge round 1

- Challenger: grok-4.7 / 01a2a2ea-7064-7901-aefe-de079b85e428
- Independence: different model for every open finding. Each one was raised by claude-opus-5-6. This session raised none of them and had not revised any of them before this round.
- Source read: `/home/steve/worktrees/github.com/TimeWarpEngineering/timewarp-terminal/master`. DevCli behavior cited by the delivery findings was read in `timewarp-nuru/master` `source/timewarp-nuru-devcli`, not taken from the finding text.
- Order: `synthesis.md` Ranking. Merged rows `RR-layout-11` and `RR-docs-samples-08` are not challenged again; their survivors are.
- Coverage statuses are unchanged. This round re-read cited source; it did not run the repository build, tests, or audit.

## Verdicts

### RR-ansi-text-01

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** `TokenizeWords` keeps the trailing space on the word (`ansi-string-utils.wrap.cs:265-268`). A word whose visible width exceeds `maxWidth` goes to `BreakLongWord` (`:89-98`). The leading-space skip (`:361-363`) runs only at the start of a grapheme, before the overflow wrap (`:368-371`), so the overflowing space is appended on the new line.
- **Disproof:** none. `"hello "` at width 5 is width 6, breaks, fills five cells, then places the space alone. The next word cannot sit beside that space. The existing exact-width test has no space after the word, so it does not cover this.
- **Remedy:** the stated fix is the smallest: measure the word without trailing whitespace, and drop whitespace that would overflow.

### RR-widgets-01

- **Verdict:** Revise
- **Independence:** different model
- **Checked:** `AddSpareCells` (`table-widget.widths.cells.cs:30-52`) walks every slot and skips only a column already at `MaxWidth`. It never receives `grow`. The caller (`table-widget.widths.cs:247-251`) runs it whenever the pass is Fit, the sum is short of the container, and any grow value is positive. `PlaceRemainderLeft` (`:57-118`) redistributes only the surplus grow columns already hold. It does not pull in container cells that are still unallocated.
- **Disproof of the violation:** none. A capped grow column leaves a gap, and the leftover cells land on columns with `Grow` false, including an `AddKeyColumn`. The reproduced shape follows from that loop.
- **Disproof of the fix:** the call is not "reached only when no Grow column can take more." The method comment says it places leftover cells after Flexbox rounding, and the caller does not test whether a grow column is under its maximum. Deleting it also drops that rounding correction. Nothing else assigns the unallocated cells to a grow column that can still take them.
- **Corrected fix:** keep `AddSpareCells`. Pass `grow` in and skip slots whose grow is not positive. Still delete nothing else in this finding. A wide-window test with a key column beside a capped text column still belongs here.

### RR-core-io-02

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** `ITerminal.WindowWidth` says a redirected or unavailable console returns 80 (`iterminal.cs:141-145`). `TimeWarpTerminal.WindowWidth` returns `Console.WindowWidth` and substitutes 80 only on `IOException` (`timewarp-terminal.geometry.cs:138-150`). `WriteTable` is the only widget path that treats a width below 1 as 80 (`terminal-table-extensions.cs:194-195`).
- **Disproof:** none in this tree. On Unix a missing size is a 0 return, not an `IOException`, so the catch does not run. Panels, rules, and layouts read `WindowWidth` with no such guard.
- **Remedy:** one fallback in `TimeWarpTerminal`, then delete the table-only guard. Conflict 4 below is why the current `TestTerminal` test cannot stay as it is.

### RR-core-io-01

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** `tests/cancel-key-press-01-basic.cs` is top-level code. A failed check prints and `return`s (`:25-28` and the later checks). Nothing sets `Environment.ExitCode`. The "Cancel property accessible" line (`:56`) prints without an assertion. `dev test` fails a runfile only when `exitCode != 0` (`tools/dev-cli/endpoints/test.cs:97` and `:146`).
- **Disproof:** none. A failing check exits 0.
- **Remedy:** Jaribu plus Shouldly, as the other runfiles do. If `RR-core-io-07` deletes the static event, only the `TestTerminal` cases remain.

### RR-widgets-02

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** `MeasureNaturalWidths` starts each column at `GetVisibleLength(HeaderText(...))` (`table-widget.widths.cs:100`) with no `ShowHeaders` test. `ShowHeaders` is read when drawing (`table-widget.layout.cs:41`), after widths exist.
- **Disproof:** none. A hidden header still widens the column and still counts toward drop and shrink.
- **Remedy:** start from 0 when headers are hidden. Do it in the same change as `RR-widgets-05` (conflict 5).

### RR-delivery-01

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** this repo pushes each `.nupkg` and then its `.snupkg`, and returns on the first non-zero exit (`workflow.release.cs:305-314`). Step 2 aborts the pipeline when check-version sets a non-zero exit (`:119-122`). In timewarp-nuru DevCli, `PublishState.All` is "every checked package version is already published" (`check-version-command.cs:234-258`), and that sets exit code 1. The lookup is the package version, not the symbol package. `ReleaseGuard.CheckPublishState` fails `PublishState.All` outright (`release-guard.cs:200-201`).
- **Disproof:** none. A failed last symbol push leaves every nupkg present, so the next run classifies `All` and stops before `--skip-duplicate` can send the missing symbol.
- **Remedy:** the stated one. A tag-pin match may continue; a run with no tag still stops.

### RR-ansi-text-02

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** `WithStyle` is `colorCode + text + Reset` (`ansi-color-extensions.cs:29`). An inner styled part already ends in `Reset`, so the outer color does not cover the text after that reset.
- **Disproof:** none. The four line writers reapply a color after an embedded reset; `WithStyle` does not.
- **Remedy:** reapply `colorCode` after a reset that is not the final one, including the short `\e[m` form. One helper, then the line writers call it.

### RR-delivery-02

- **Verdict:** Revise
- **Independence:** different model
- **Checked:** `verify-samples.cs:25-36` walks four directories up from `AppContext.BaseDirectory`, and on a missing solution file uses the current directory. A missing `samples/` prints "No samples directory found - skipping" and returns `Unit.Value`. `dev test` uses a different root lookup. The same method, when `samples/` exists and contains no `*.cs` file, prints "No sample files found" and also returns success (`:38-43`).
- **Disproof of the stated trigger:** none. From a subfolder the installed `bin/dev` does not find this repository's solution by that four-up walk, so the command can skip and exit 0.
- **Corrected fix:** find the root with `Git.FindRoot()`, and fail both when `samples/` is missing and when it contains no `*.cs` file. The empty-directory path is the same "success after checking nothing" bug; the original fix named only the missing directory.

### RR-core-io-04

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** the remarks say the default foreground is gray and the default background is black (`iterminal.cs:223-245`, as cited). The Unix getter returns `Console.ForegroundColor` and maps to gray only in a catch. On Unix that property starts at `(ConsoleColor)(-1)` and `ResetColor` restores -1, without throwing. `TestTerminal` returns gray (`test-terminal.cs:350-360`), so the tests agree with the remarks and not with Unix.
- **Disproof:** none. No caller in the cited search reads the value except pass-through wrappers, so the impact stays low. The contract is still false.
- **Remedy:** document -1 as unknown on Unix, and make the double start and reset at the same value. Do not map -1 to gray; a later save and restore would then force gray.

### RR-layout-01

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** a nested container is passed to `ApplyItemFlex` with `naturalWidth: null` (`layout-engine.cs:141`). A leaf's natural width is stored as `FlexBasis` (`:256-258`). Yoga treats flex basis as the main-axis size. In a column that axis is height, so a text width becomes a height and the cross-axis width falls to the minimum. `Basis` on the item is ignored unless `flexItemOptions.Basis` is set (`:244-247`), and a nested column does not receive the leaf's basis.
- **Disproof:** none. The reproduced "one letter per line" follows from that axis mix-up. No current nesting test puts a column in a row. The trigger stays constructed: this package has no consumer that builds that layout.
- **Remedy:** a bottom-up natural width, used as the basis in a row and as the width in a column that does not stretch. The stated fix does not need a Yoga measure function.

### RR-layout-02

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** `ComposeRow` throws when a leaf's X is left of the cursor (`layout-canvas.cs:70-73`). It never clamps a negative X. `FlexEnd` and `RowReverse` place overflow to the left of 0; that is ordinary flex behavior, and the exception text then calls it an overlap.
- **Disproof:** none in the canvas. The 16 throws in 6,000 random layouts were not re-run here. The throw path does not need that count to be real: a row whose items do not fit, justified to the end, produces X below 0.
- **Remedy:** when a row does not fit, place it from the left and keep the exception for a real overlap. The 70 over-wide lines stay unverified, as synthesis already says.

### RR-layout-04

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** `GetTableMinWidth` is a constant (`widget-measure.cs:191-194`). A table that cannot fit its chrome returns no lines (`table-widget.cs` as cited; `CalculateColumnWidths` returns no widths when `containerWidth < visible.Count`, `table-widget.widths.cs:46-49`). The canvas then pads an empty leaf, so the row shows blanks where the table was.
- **Disproof:** none. Three columns of chrome are wider than 4, so the constant does not prevent the collapse the Design region names.
- **Remedy:** the table reports the smallest width at which it still draws a row. `RR-layout-07` is the natural home for that method.

### RR-layout-03

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** `ComposeRow` pads a short line to the box width and does not cut a long one (`layout-canvas.cs:81-83`). The cursor then advances by the box width only, so the next leaf is appended after the overflow and the row is wider than the container. `Panel.Render` uses `Width ?? terminalWidth` (`panel-widget.cs:124`), so a panel wider than the solved box ignores the width the engine passed.
- **Disproof:** none. The widget's own `Width` was already the preferred size. Rendering must use the solved width.
- **Remedy:** an internal render at exactly the solved width. Borderless overflow stays `RR-widgets-03`.

### RR-delivery-03

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** push to `master` is an allowlist (`workflow.yml:7-27`). `documentation/`, `skills/`, `glossary.md`, `.editorconfig`, `.tools/`, and the solution file are not on it. The comment says a push that matches nothing gets no run so `dev release` can walk back. DevCli `FindShippingPath` treats only the prefix `kanban/` as non-shipping (`release-guard.cs:110`, `:211-215`) and refuses a commit outside that prefix when it has no green run (`:239`).
- **Disproof:** none. The two rules are not the same rule. The trigger stays constructed: the finding records that no first-parent commit since 2026-10-01 was docs-only. The code still blocks the next release if one is merged.
- **Remedy:** `paths-ignore: ['kanban/**']` matches the release guard. The cost is one CI run for a documentation push.

### RR-widgets-05

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** `MeasureNaturalWidth` and `ColumnOverhead` count every column (`table-widget.widths.cs:90`, `:181-193`). The renderer skips a column whose solved width is 0 (`table-widget.layout.cs:112-114`) but the overhead for that column was already reserved.
- **Disproof:** none. A 0-width column still costs a separator and padding in the solver, so `MeasureNaturalWidth` and the drawn width differ. The trigger is constructed until `RR-widgets-02` makes an all-empty hidden-header column ordinary.
- **Remedy:** one visible-column list for measure and draw. Same change as `RR-widgets-02`.

### RR-core-io-03

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** `Read` and `ReadKey` dequeue `KeyQueue` first (`test-terminal.cs:250-258`, `:280-282`). `ReadLine` reads only `In` (`:246-247`). After `ReadKey` has moved the rest of a constructor line into `KeyQueue`, `ReadLine` skips those keys. `QueueLine` fills the queue, and `ReadLine` never reads it, so it returns null at end of `In`.
- **Disproof:** none. No org test mixes the two, so the trigger stays constructed. A prompt that calls both, which ganda and nuru do on the real console, would see order the real console does not produce.
- **Remedy:** `ReadLine` consumes queued keys through Enter, then `In`. The `TestConsole` copy goes away with `RR-core-io-05`.

### RR-widgets-03

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** `BorderStyle.None` returns `RenderWithoutBorder` (`panel-widget.cs:104-106`), which splits lines and returns them (`:112-119`). It does not read `Width`, `WordWrap`, padding, or `Header`. Layout's minimum for that panel is 1 (`widget-measure.cs:140-142`), and the canvas does not cut.
- **Disproof:** none. No consumer builds a borderless panel, so the trigger stays constructed. The properties are still ignored on a path the type documents.
- **Remedy:** one render path; the border adds 0 or 2. What a borderless header should do remains an evidence gap, as the finding says.

### RR-ansi-text-04

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** a tab is a control rune. `GetRuneWidth` returns 0 for controls (`unicode-width.cs:46-48`). The ASCII fast path in `GetTextWidth` does the same (`:357-359`). Nothing in the widget or layout path expands tabs.
- **Disproof:** none. The terminal advances a tab; the measurer does not. No consumer cell containing a tab was shown, so the trigger stays constructed.
- **Remedy:** expand tabs in `SplitLines`, and record the tab width in that Design region. Width 0 is the wrong measurer result either way.

### RR-widgets-06

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** a rule title is interpolated in full (`rule-widget.cs:75-96`). A newline in `Title` is a newline in the one returned string, so the rule breaks. Table headers already pass through `ReplaceLineEndings(" ")` (`table-widget.layout.cs:145`). The panel header path is the same class of raw text (`panel-widget.cs:196-213`).
- **Disproof:** none. Callers found so far pass constants, so the trigger stays constructed.
- **Remedy:** one single-line helper for header and title text. The "drop a header that does not fit" behavior stays out of this finding, as Layout documents it.

### RR-widgets-04

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** `MinWidth` is read by `GrowFloor` and `ShrinkFloor` (`table-widget.widths.cs:332-357`). A column with `Shrink` false and `Grow` false, which is what `AddKeyColumn` stores, uses `natural` as its Fit minimum (`:326-327`) and 1 in the later passes (`:305-309`). `minWidth` on `AddKeyColumn` is stored and then unused for that role.
- **Disproof:** none. The parameter cannot hold the floor its remarks describe. No consumer passes it, so the trigger stays constructed.
- **Remedy:** remove `minWidth` from `AddKeyColumn`. That is smaller than teaching the later passes a floor the Design region says they drop to one cell. `RR-widgets-11` then has no such setting on the key role.

### RR-ansi-text-03

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** the Design region says width follows Unicode 16 East Asian Width plus emoji presentation (`unicode-width.cs:10-18`). The counts 826 and 279 were not recomputed. The cited examples match the table: U+1F6E0 sits in `1F6DC-1F6EC` and returns 2 (`:235-238`); U+2EBF0 and U+4DC0 are not in any wide range, so they return 1. The stated rule gives emoji presentation of 2 only for `Emoji_Presentation=Yes`, and text-presentation symbols become 2 only with U+FE0F in `GetTextWidth`.
- **Disproof:** none for the examples. A full recount could move the totals; it would not remove the mismatch.
- **Remedy:** generate the ranges. The trigger stays constructed: the consumer scan found none of these characters in cells.

### RR-ansi-text-05

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** `AnsiRegex` (`ansi-string-utils.cs:49`) is CSI, OSC ended by BEL or ST, and a two-byte ESC whose final byte is in `@`–`_`. `ESC ( B` has an intermediate byte, so it is not that two-byte form. `ESC P ... ESC \` is a device-control string, not OSC. Those bytes are then measured as text.
- **Disproof:** none. The Design comment claims a broader surface than the expression implements. The library does not emit these sequences, so the trigger stays constructed.
- **Remedy:** either extend the expression, or narrow the Design sentence to the three forms the expression actually matches. Narrowing is the smaller fix if no consumer emits the rest.

### RR-ansi-text-06

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** words end on `char.IsWhiteSpace` (`ansi-string-utils.wrap.cs:265`), which is true for U+00A0, U+2007, and U+202F. `TrimStart` (`:392`) and `TrimStartVisible` (`:406`) remove the same characters.
- **Disproof:** none. A non-breaking space is a break. The characters show up in test data, not in table or panel text, so the trigger stays constructed.
- **Remedy:** one `IsBreakSpace` used by the tokenizer and both trims.

### RR-layout-05

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** `GetTextMinWidth` takes the max `GetRuneWidth` (`widget-measure.cs:105-119`). U+FE0F is a variation selector and has rune width 0 (`unicode-width.cs:72-74`). A base emoji of width 1 plus U+FE0F therefore has minimum 1, while `GetTextWidth` on the cluster returns 2. Wrapping then drops the cluster from a one-cell box.
- **Disproof:** none. The local is already named `maxGrapheme`. The trigger stays constructed.
- **Remedy:** measure with `UnicodeWidth.GetTextWidth` on text elements, not runes.

### RR-delivery-04

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** this repo's release steps and `incoming-trace-context.cs` are local copies. The same step names exist under `tools/dev-cli/` in the other checkouts the finding counted. `RR-delivery-01` is in that copied decision. No test in this repo runs the pipeline.
- **Disproof:** none. The line count "about 720" was not re-added. The duplication is visible without that total.
- **Remedy:** move the shared steps into the DevCli package. This repo keeps its build, sample, and test steps. A result type per step is already tracked on timewarp-nuru task 568, so it stays out of this finding.

### RR-core-io-05

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** `ITerminal` extends `IConsole`, and `TimeWarpTerminal` and `TestTerminal` already implement it. `TimeWarpConsole` and `TestConsole` repeat that surface. The finding's consumer search found no use of either extra type. The Design note that wants an independent double explains the shape, not a caller.
- **Disproof:** none in this tree. A consumer outside the checkouts was not searched again.
- **Remedy:** delete both types and their tests. Move `GetErrorLines` onto `TestTerminal`.

### RR-widgets-09

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** Core's library references are Builder and Flexbox (`timewarp-terminal.csproj:22-23`). Flexbox is used to size table columns (`RunFlexPass` builds a Flexbox row). The two width files still carry three passes and the integer corrections around that call. The Design region records that this replaced hand-written arithmetic on purpose.
- **Disproof:** none of the facts. Which way to go is a contested choice, and this verdict does not pick it. The "582 lines" total was not re-counted.
- **Remedy:** decide after `RR-widgets-01`, `RR-widgets-05`, and `RR-widgets-08`. Record the choice in a Design region. Route remains `contested-choice`.

### RR-layout-07

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** a leaf is a kind plus nullable payloads, and `WidgetMeasure` repeats panel and rule geometry that the widgets already compute (`widget-measure.cs:145-146` matches `panel-widget.cs:129`). `InternalsVisibleTo` exists so Layout can call Core internals (`timewarp-terminal.csproj:27`). Table is the one widget that already measures itself.
- **Disproof:** none. A public measure-and-render contract removes the enum, the duplicated geometry, and the need for that friend assembly.
- **Remedy:** the stated contract. Conflict 2 says what happens to the shared writer if Layout stays a separate package.

### RR-layout-08

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** Layout is a second package that references Core, and Core opens its internals to Layout (`timewarp-terminal.csproj:27`, `timewarp-terminal-layout.csproj` as cited). Flexbox is now also a Core dependency, so the original "keep Flexbox out of Core" split no longer describes the graph. No Design region states a replacement reason. No consumer of the Layout package was shown.
- **Disproof:** none of the facts. The three options stay open. This verdict does not pick one.
- **Remedy:** decide after `RR-widgets-09`. Route remains `contested-choice`. The evidence gap on the current reason stays part of the finding.

### RR-x-02

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** the width tests cited in synthesis try a handful of chosen widths, not a sweep of panels, rules, and layouts. The rules in the finding are the ones the violations above break: spare cells on a non-grow column, a hidden header counted in the width, a blank wrap line, a throw or an over-wide layout line, a table or emoji that draws nothing.
- **Disproof:** none. A test cannot land before the fixes it would fail, which the finding already says.
- **Remedy:** one seeded sweep, each rule added with the fix that makes it pass. `RR-layout-01` still needs its own assertion, because a one-cell column satisfies "every line is `width` cells."

### RR-widgets-07

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** table, panel, the static facade, and layout each build a color prefix and reapply it after `AnsiColors.Reset` (`terminal-layout-extensions.cs:64-91` is the layout copy). The short and long `WriteTable` overloads both exist (`terminal-table-extensions.cs:69` and `:96`). The facade's panel and rule methods do not forward every extension parameter.
- **Disproof:** none of the duplication. Deleting the short overload is the wrong half of the pair; conflict 1.
- **Remedy:** one writer for the color decision. Keep the short `WriteTable` and `WritePanel` overloads. The color-argument overloads go only if `RR-widgets-13` drops them.

### RR-widgets-11

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** `AssignSlot` branches on `Grow`, `Shrink`, and the pass (`table-widget.widths.cs:261-329`). The builder methods already name key, text, content, and optional. `ColumnDrop` exists beside a raw `int?` priority. The one external `Grow = true` the finding cites does not by itself justify three independent flags: that call is one role.
- **Disproof:** none. Combinations such as grow without shrink are representable and have solver text, and no consumer was shown using them.
- **Remedy:** a closed role plus `ColumnDrop` as the only drop vocabulary. That also removes the unused `minWidth` on the key role (`RR-widgets-04`).

### RR-widgets-13

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** `ToTable` is an alias of `Build` at the cited builder line. `Expand` is a second way to fill the row (`table-widget.widths.cs:217`) and is ignored when any column grows or the border is none. The color overloads exist beside the short methods. `TruncateMode.Middle` is a real enum value and is documented in the skill (`skills/terminal/SKILL.md:304`); the finding does not claim the enum value is absent, only that no consumer calls it.
- **Disproof:** none of the "no consumer in the searched checkouts" claim. Repositories not checked out were not searched again.
- **Remedy:** delete the aliases, `Expand`, and `HeaderColor`. Leave the color arguments, row separators, and `Middle` as the owner's choice. Conflict 3 keeps `Middle` if the truncation helper is published. Do not delete the short `WriteTable` (`RR-widgets-07`, conflict 1).

### RR-core-io-06

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** the format overloads and `FormatProvider` exist at the cited lines, and they require the async-local and the snapshot fields. The skill still documents them (`skills/terminal/SKILL.md:180-186`). The consumer search found no composite-format call and no `FormatProvider` use. The constructed hazard is real: a format string plus a `ConsoleColor` binds the color overload.
- **Disproof:** none in the searched checkouts. Keeping Console parity is the owner's choice, which the finding already records.
- **Remedy:** deletion is the smaller option. The single `params ReadOnlySpan<object?>` overload is the alternative if parity stays.

### RR-ansi-text-08

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** `ansi-colors.cs` holds a large hand-written CSS block, and the extension methods forward to it. The "42 are not the nearest" count was not recomputed. `Gray` versus `Grey`, and `DarkGray` versus `GetForeground(ConsoleColor.DarkGray)`, are different sequences in the cited code. Consumers found use a handful of the names, in samples.
- **Disproof:** none of the "almost unused" claim. A nearest-color recount could shrink the inaccurate subset; the public surface would still be unused.
- **Remedy:** delete the CSS block and its methods, and point the three Nuru sample uses at another call. Generating the list is the alternative if the names stay. Background methods stay an owner choice, as the finding says.

### RR-core-io-08

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** `Terminal.Instance` reads `TestTerminalContext.Current` (`terminal-static.cs:95`). The context calls back into `Terminal` for format-provider capture. `Resolve` falls back to `TimeWarpTerminal.Default` rather than the assigned `Instance`, and neither overload has a caller in this repo.
- **Disproof:** none. Production code depends on the test double. The evidence gap (no Design rule about that dependency) stays part of the finding.
- **Remedy:** one async-local `ITerminal` scope on `Terminal`. The eight ganda test files move with it. Delete both `Resolve` overloads.

### RR-core-io-07

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** the static event keeps a handler list, a bound terminal, and a forwarder (`terminal-static.console.cs:276-300`). The binding is chosen at first subscribe. Nuru subscribes on an `ITerminal` instance. No use of the static event was shown.
- **Disproof:** none. The parallel-scope hazard stays constructed. The static event is still unused machinery.
- **Remedy:** delete the static event and its state. Callers that need the event subscribe on the instance they hold.

### RR-x-01

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** Core references `TimeWarp.Builder` (`timewarp-terminal.csproj:22`). The four builders implement `IBuilder<T>` and also declare `Build()`. No call through `IBuilder<T>` was shown, and the package helpers `Also`, `Apply`, `Let`, and `Run` are not used here. Layout's public `IBuilder<Layout>` does not come with a Layout package reference (`RR-layout-09`).
- **Disproof:** none of those facts. A convention that every builder implements the interface would be a reason to keep it, and no Design region says that. The evidence gap stays.
- **Remedy:** drop the interface, the global usings, and the package reference. That also removes `RR-layout-09`. If the convention stays, write it in a Design region instead of deleting. Route the convention question as the evidence gap, not as a second choice beside Flexbox.

### RR-widgets-12

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** `Build()` copies builder fields onto a new model (`panel-widget.cs:370-383` and the rule and table copies). The models stay mutable after build, which is why padding is clamped in two places. `Table` shares column objects and row arrays with the caller.
- **Disproof:** none. A missed property in the copy is silent.
- **Remedy:** immutable records and `with` expressions, so `Build()` returns the current value. Table rows still need a copy in `AddRow` if the snapshot is to cover them.

### RR-delivery-05

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** `test.cs` starts one process per runfile (`:127-164`). The Design region still says 47 processes (`:10`); the suite is larger (`RR-delivery-11`). The 169-second CI split was not re-measured. The finding already labels the "most of 3.1 seconds is startup" claim as a hypothesis.
- **Disproof:** none of the structure. Combining the runfiles is a real opportunity. The 15 files that replace `Terminal.Instance` or console output cannot share a process unchanged, and `RR-core-io-01` is not a Jaribu test yet.
- **Remedy:** one program, after those files are safe to combine. Time the combined run before calling the 169 seconds a startup cost.

### RR-ansi-text-09

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** truncation with an ellipsis and `TruncateMode` live on `Table` (`table-widget.layout.cs:322-361`, as cited). The public cut on `AnsiStringUtils` has no ellipsis. The ganda `TerminalCells` rewrite was not re-opened in this round; the local API still gives a caller no shared ellipsis cut, which is enough for the opportunity.
- **Disproof:** none of the local claim.
- **Remedy:** one public method on `AnsiStringUtils` that takes `TruncateMode`. Keep `Middle` (conflict 3). Table calls it. Ganda can then drop its copy.

### RR-widgets-08

- **Verdict:** Revise
- **Independence:** different model
- **Checked:** the second `RunFlexPass` pins each slot to an integer width and sets grow and shrink to 0 (`table-widget.widths.cs:237-245`, `:379-384`). `ToCell` has already required those widths to be whole cells, so the pass returns its input. `TrimToContainer` runs only when DropFloors still overflows (`:63-66`). The pre-check at `:46-49` has already rejected a container that cannot hold one cell per column, and DropFloors sets every minimum to 1.
- **Disproof of the second pass:** none. It does not change the numbers.
- **Disproof of deleting `AddSpareCells`:** that deletion is `RR-widgets-01`'s original fix, and it does not hold. `TrimToContainer` is not shown dead. A one-cell rounding overflow after DropFloors would still enter it. The finding already asks for a sweep before deleting it.
- **Corrected fix:** delete the second `RunFlexPass` and the `pinned` argument. Keep `AddSpareCells`, narrowed as in `RR-widgets-01`. Keep `TrimToContainer` until the sweep shows it is never entered. `ToCell` can still move to one copy.

### RR-core-io-11

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** the six colored writers at `terminal-static.write.cs:30-211` each repeat "plain when null or no color, otherwise prefix, text, reset." The stderr pair adds the redirected-error exception in two places.
- **Disproof:** none. No external `ConsoleColor` argument was shown, so deletion is also available under `RR-core-io-06`.
- **Remedy:** one helper that returns the final text. That is the same decision as the widget line writer (`RR-widgets-07`), kept for plain text because the widget writer is not this path.

### RR-ansi-text-10

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** `WriteLink` and `WriteLinkLine` each contain the "OSC 8 or plain text" branch, in the extension and again on the facade. `ResolveDisplayText` repeats `CreateLink`'s fallback. No consumer of `Link`, `CreateLink`, `WriteLink`, or `WriteLinkLine` was shown.
- **Disproof:** none. Whether to keep a feature with no consumer is the owner's decision, which the finding already says.
- **Remedy:** one internal `Format`. The facade methods become one-line forwards. `AnsiHyperlinks` can be internal once `string.Link` is the public surface.

### RR-layout-06

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** `Row` and `Column` store a nested builder and default flex options (`layout-builder.cs:227-258`). `FlexItemBuilder` says its options apply to a nested container. The engine will honor a nested `Grow` (`layout-engine.cs:141`) and never receives one from those methods.
- **Disproof:** none. A fixed sidebar beside a growing column cannot be written. `RR-layout-01` still decides the size of a nested column that has no options.
- **Remedy:** `Row(flex, configure)` and `Column(flex, configure)`. If nesting should stay option-free, delete the engine branch and correct the Purpose region.

### RR-widgets-14

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** `box-chars.cs` is a set of switches on `BorderStyle`, each ending in a blank catch-all. Rounded and Square differ in the corners. A new style would render as spaces with no compiler error.
- **Disproof:** none.
- **Remedy:** one glyph record and one switch with no catch-all. `RenderWithBorder` then reads one value.

### RR-ansi-text-07

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** SGR state and the hyperlink travel as a `StringBuilder` and a `ref string?` through `WrapText`, `BreakLongWord`, `StartNewLine`, and the cut helpers (`ansi-string-utils.wrap.cs:57-59`, `:305-326`). Close-then-reset and reopen are written at each of those sites.
- **Disproof:** none. A third channel would have to be threaded through every site.
- **Remedy:** a private `AnsiState` with apply, close, and open. The `ref` parameters go away.

### RR-core-io-09

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** `ITerminal` redeclares the three writes with `new` and an `ITerminal` return (`iterminal.cs:37-53`). Each implementer repeats `IConsole IConsole.Write(...) => Write(...)`. `AGENTS.md:3-4` tells the next author to copy those bridges. Two more copies exist in timewarp-nuru, as cited.
- **Disproof:** none of the duplication. The default-interface implementation was not compiled in this round. The finding already says that. The duplication does not depend on it: if the interface form failed to compile, a single helper would still replace the four copies, and the verdict would be the same opportunity.
- **Remedy:** one explicit implementation on `ITerminal`, then delete the copies and the `AGENTS.md` rule.

### RR-delivery-06

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** `verify-samples.cs` and the pipeline each walk samples. `build.cs:21-25` uses the same four-up root as verify-samples. `test.cs` uses another lookup. Samples are invoked with `--help` (`verify-samples.cs:55`) and the sample files do not read arguments. The command calls `Environment.Exit(1)` on failure (`:62`), which skips the rest of the telemetry span.
- **Disproof:** none.
- **Remedy:** the pipeline calls the `build` and `verify-samples` handlers. One `Git.FindRoot()`. Drop `--help`. Turn CA2016 back on after the two uncanceled calls are fixed.

### RR-core-io-10

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** source files in this boundary open with a file-wide Design region so that XML docs sit inside a region. TWA0053's own open question says a region around a whole type shelters every comment in it. Restating comments such as the cursor-property banner remain inside that shelter.
- **Disproof:** none. The wrapper is a local workaround for an analyzer question that is still open in timewarp-source-generators. The finding's "104 files" and "7 other repositories" were not re-counted; the pattern is in the files this round opened.
- **Remedy:** settle that analyzer question so public XML docs are allowed and a region that contains code does not count. Then remove the wrapper. This is not a Terminal-only edit.

### RR-core-io-13

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** `TypeStemIdentifierAttribute` is public (`type-stem-identifier-attribute.cs:19`). The cited private members use it with the reason "Public contract name." Other org libraries ship the same attribute as `internal`. Layout can see an internal attribute through `InternalsVisibleTo` (`timewarp-terminal.csproj:27`).
- **Disproof:** none. Consumers of the Terminal namespace see an analyzer opt-out that is not a terminal API.
- **Remedy:** make it `internal`. Rename the private members that only exist to satisfy the analyzer, and drop the attribute there. `RR-layout-11` is the same false reason on Layout's internal types and stays merged here.

### RR-core-io-12

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** `SupportsColor` is false when stdout is redirected (`timewarp-terminal.cs:149-211`). A test that asserts false on a redirected console still passes if the `NO_COLOR` and `TERM=dumb` checks are removed. The hyperlink list is a fixed set of `TERM_PROGRAM` names and does not include Ghostty. This session's terminal is Ghostty, which is outside that list; whether Ghostty renders OSC 8 was not tested, and the finding already says so.
- **Disproof:** none. No `WriteLink` caller was shown, so the Ghostty fallback has no current output. The color rule still affects every colored write and is untested under redirection.
- **Remedy:** a pure function of the redirect flags and an environment lookup, plus a table test. Add the terminals the org actually runs.

### RR-widgets-15

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** table borders, panel borders, and rule lines emit their color strings with no `SupportsColor` test (`table-widget.layout.cs:103-104`, `rule-widget.cs:65-71`). The `ConsoleColor` arguments on the extension methods do check it (`terminal-layout-extensions.cs:70`). No Design region says which rule widget properties follow.
- **Disproof:** none. This is an evidence gap, correctly not a Violation. String helpers such as `.Cyan()` also skip the check, on purpose per the skill (`skills/terminal/SKILL.md:176-178`).
- **Remedy:** write the rule on `ITerminal`. If widget properties should follow `SupportsColor`, the shared line writer is the one place to strip SGR. Do not treat the skill sentence as the decision; it is documentation.

### RR-widgets-10

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** `SelectVisibleColumns` drops while the natural row width exceeds the terminal (`table-widget.widths.cs:131-140`). Natural width is the unwrapped cell (`MeasureNaturalWidths`). A wrapping grow column is therefore counted at its full text while an optional column is dropped. Task 049's rule and the current test describe that behavior. Wrapping came later.
- **Disproof:** none of the facts. Changing the drop rule is a contested choice. This verdict does not pick it.
- **Remedy:** if the owner wants the later wrapping behavior, count a wrapping grow column's `MinWidth` floor in the drop decision and leave tables without a floor alone. Route remains `contested-choice`.

### RR-delivery-07

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** the `ci` job has `actions: write`, and the pipeline step receives `GH_TOKEN` (`workflow.yml:72-91`). Package pruning is the write, and it runs on the master push, not on a pull request. The pipeline command does not call `gh` in pull-request mode.
- **Disproof:** none. Forks get a read-only token, so the extra permission applies to branches people who can push already have. It is still a wider token than that job uses.
- **Remedy:** a separate prune job on master pushes. The `ci` job stays `contents: read`, and the pipeline step loses `GH_TOKEN`.

### RR-delivery-08

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** the workflow pins `checkout`, `setup-dotnet`, and `upload-artifact` at v4, and the release job uses `nuget/login@v1` and `create-github-app-token@v2` by moving tag (`workflow.yml` at the cited lines). Other org repos have moved the first three forward. No org rule in this repo requires a commit pin. The evidence gap stays.
- **Disproof:** none. The Node 20 deprecation warning was not re-read from a run log; the version tags are old relative to the other repos either way.
- **Remedy:** move the three actions forward. Pin the release-job actions to a commit if the owner wants that, and record the rule where an audit check would live.

### RR-layout-10

- **Verdict:** Revise
- **Independence:** different model
- **Checked:** `isRoot` is discarded (`layout-engine.cs:152`, `:198`). `LaidOutLeaf.Leaf` is set (`:303`) and has no reader. `ToLayout` only calls `Build` (`layout-builder.cs:268`) and has no caller. `nodeToLeaf` exists to invert `leafNodes` for pass 2 (`:271-276`). `yogaHeight` is read and, when positive, replaces the measured height (`:293-299`). Pass 2 has already set that dimension (`:177`) and frozen grow and shrink, so under that pin the assignment writes the same number back. `height <= 0` returns no lines (`layout-canvas.cs:33-36`). Boxes are at least one row tall (`:304`), but Y comes from Yoga (`:315`). The overflow in `RR-layout-02` can put a box above row 0. A set of boxes whose bottoms are at or above 0 makes `height <= 0` the path that drops them.
- **Disproof of the unused rows:** none for `isRoot`, `Leaf`, `ToLayout`, and the dictionary inversion.
- **Corrected claim:** those four are unused and can go. `yogaHeight` is redundant only while pass 2 freezes height; delete it with the pin, not as a separate dead read. Do not delete `height <= 0` until the overflow rule in `RR-layout-02` decides what a negative Y should draw. Deleting it now turns a silent empty canvas into a throw, or the reverse, with no chosen rule.

### RR-core-io-14

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** the constructor reads `CursorLeft` and `CursorTop` only to quiet an unused-field warning, and both are public properties. `ReadKey` always enqueues Enter before the `Count > 0` test (`test-terminal.cs:301-306`), so the `NoName` arm does not run for an empty line either. The `Dispose` comment describes a restore the context no longer does. `SimulateCancelKeyPress` uses reflection for a call an `[UnsafeAccessor]` can name.
- **Disproof:** none.
- **Remedy:** delete the dead reads and the dead arm, correct the comment, and replace the reflection with `[UnsafeAccessor]`.

### RR-delivery-10

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** `IDE1006` is `none` (`.editorconfig:427`), so the naming block above it does not report. `TWA002` at `:421` is not a four-digit TWA id. The global-usings analyzer keys at `:416-418` have no matching package reference in the props this round opened. `checkVersionConfig.checkVersionStrategy` is still in `dev.jsonc:3-5`. DevCli's config comment says a removed `checkVersionStrategy` key is ignored on deserialize (`repo-config-service.cs` in timewarp-nuru). Root `Directory.Build.props:38-42` sets `InterceptorsNamespaces`, and `tools/dev-cli/Directory.Build.props:38` sets the same property again. `source/Directory.Build.props:22-23` is two conditions for one property that GitHub sets together.
- **Disproof:** none of those rows. The naming rules may still be worth keeping once `IDE1006` is on; the finding already says to turn it on and look before deleting them.
- **Remedy:** delete the settings that cannot fire. Confirm `ganda repo audit --fix` does not restore the editorconfig lines.

### RR-docs-samples-02

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** the skill's table section lists `AddColumn` and says shrink is always on (`skills/terminal/SKILL.md:261`, `:366-370`). It does not mention `AddKeyColumn`, `AddTextColumn`, `Shrink`, `DropPriority`, or `WordWrap`. `TableColumn.Shrink` can be false, and `AddKeyColumn` sets it false. `MinWidth` does not hold in the DropFloors pass (`table-widget.widths.cs:272-290`). `RR-docs-samples-08` stays merged here: the same rules are also in the readme, the sample, the XML comments, and the Design region.
- **Disproof:** none. Agents that follow the skill will not use the column roles the solver actually implements.
- **Remedy:** replace the section with the role table and point at the readme. Do that after `RR-widgets-11`, which removes most of the flag text. The readme's long `Grow` paragraph is part of the merged finding and goes with it.

### RR-docs-samples-01

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** `readme.md:3` says `2.0.0-beta.1`. `source/Directory.Build.props:28` says `2.0.0-beta.11`. `readme.md:7` and `:15`, and `skills/terminal/SKILL.md:10`, say the only library dependency is `TimeWarp.Builder`. The project also references `TimeWarp.Flexbox` (`timewarp-terminal.csproj:23`). The readme is packed (`timewarp-terminal.csproj:31`).
- **Disproof:** none. If Flexbox leaves Core, the dependency sentence becomes true again, so the text waits on `RR-widgets-09`. The version sentence does not.
- **Remedy:** drop the version pin and name both packages, or drop the dependency sentence and let the NuGet page list them.

### RR-docs-samples-05

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** the five paths are tracked notes and reports. The finding's line count was not re-added. The memory files are session logs with local paths. No product code links to them. `.gitignore` ignoring the folder does not untrack a file that was added anyway.
- **Disproof:** none. Deleting them leaves them in git history; the finding does not ask to rewrite history.
- **Remedy:** delete the five files.

### RR-docs-samples-03

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** `readme.md:246-249` declares `using TestTerminal terminal = new();` and then assigns `terminal = new TestTerminal(...)`. A `using` variable cannot be assigned. That is CS1656.
- **Disproof:** none. The rest of the readme was not recompiled in this round. This block does not compile, which is the finding.
- **Remedy:** one declaration, `using TestTerminal terminal = new("line1\nline2");`. A compile-the-samples test is optional and comes after the deletion.

### RR-docs-samples-06

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** `documentation/dependents.md` is a hand-kept list. The "25 repositories" count was not re-counted. The page names `TimeWarpConsole` for timewarp-nuru, and `RR-core-io-05` found no use of that type. It names a skill path under timewarp-flow that the finding says is absent. It is a public file naming private repositories.
- **Disproof:** none of the shape. A recount could change 25; the page would still be a second source beside the search commands it already prints.
- **Remedy:** delete the table and the beta.1 section. Keep the search commands, or delete the page if the release skill already says how to find consumers.

### RR-docs-samples-04

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** `samples/table-widget.cs:9-12` says a grow column gets zero width when the fixed columns leave no room. Grow columns have a floor (`GrowFloor` is at least the default minimum, `table-widget.widths.cs:332-345`). The sample text and the Design region disagree. The other samples print `2.0.0-beta.1` or link issues that are not this repository's, as cited.
- **Disproof:** none. CI only requires the sample process to exit 0, and redirected output draws natural width, so this sentence is never shown at a narrow width in CI.
- **Remedy:** correct the grow sentence, delete the version line, and delete the three links.

### RR-docs-samples-07

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** the guide's path list does not match `workflow.yml:15-27`, which includes `.config/dotnet-tools.json`, `readme.md`, `assets/logo.png`, and the whole workflows folder. The resume sentence promises a partial push can continue. `RR-delivery-01` shows the last missing symbol package does not continue.
- **Disproof:** none. The path list is wrong whether or not `RR-delivery-03` replaces the filter. The resume sentence becomes true only after `RR-delivery-01`.
- **Remedy:** link to the workflow filter instead of copying it. Change that link in the same edit as `RR-delivery-03` if the filter changes. Leave the resume sentence until `RR-delivery-01` lands, then it needs no edit.

### RR-layout-09

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** `LayoutBuilder` implements `IBuilder<Layout>` (`layout-builder.cs:12`) and the Layout project does not reference `TimeWarp.Builder`. The type arrives because Core references Builder. `RR-x-01` removes that reference.
- **Disproof:** none. Today the package compiles. The failure appears only if Core drops Builder and Layout still implements the interface.
- **Remedy:** do not add a PackageReference as the first fix. `RR-x-01` removes the interface and closes this. Add the reference only if the interface stays and Layout stays a separate package.

### RR-ansi-text-11

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** `GetTextWidth` enumerates with `StringInfo.GetTextElementEnumerator` and `GetTextElement()`, which allocates a string per cluster, and the ASCII branch runs after that allocation (`unicode-width.cs:349-359`). The "24,048 bytes" figure was not re-measured. The finding already marks the table-size impact as a hypothesis.
- **Disproof:** none of the allocation. No benchmark in this round shows it matters for a real table.
- **Remedy:** a span walk is reasonable. Land it only if a measurement of a real table says the allocation is the cost. Do not treat the byte count as that measurement.

### RR-ansi-text-12

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** Design regions in `ansi-colors.cs` and `ansi-hyperlink-extensions.cs` still explain the 1.0 change. The package version is `2.0.0-beta.11`. Locals such as `other2segmentTextSegment` are the type-stem workaround. The same `other2` prefix is on `layout-canvas.cs:63`.
- **Disproof:** none. The history is not a current constraint. The names are ugly and they are what the analyzer required; `RR-core-io-13` is the attribute behind them.
- **Remedy:** delete the 1.0 sentences. Split the two passes that forced the `other2` names if that lets the locals be ordinary words. An analyzer that rejects an `other` plus digit prefix is optional.

### RR-delivery-09

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** the clean step calls `dotnet clean` with no `-c` (`workflow.cs:113-121`). The following step builds Release. `dotnet clean` without a configuration cleans Debug. On CI that deletes the Debug output just produced for the dev CLI. On a machine it leaves old Release output in place.
- **Disproof:** none. The time saved is small, which the finding already says. The step still cleans the wrong configuration.
- **Remedy:** delete the step. CI starts from a fresh checkout. A local clean, if one is wanted, should name Release.

### RR-delivery-11

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** `test.cs:10` says 47 runfiles. `Directory.Packages.props` still explains older beta numbers than the versions it pins. `tools/dev-cli/Directory.Build.props:16` says `ITerminal` has no async methods, while `IConsole` has `WriteLineAsync` and `ITerminal` inherits it (`iterminal.cs` does not redeclare the async writes). `telemetry.md:5` lists four commands and the package now adds more. The IL2026 and IL3050 suppression was not proved unnecessary; the finding already says a build would show that, and this round did not build.
- **Disproof:** none of the stale sentences. The suppressor question stays open until a build.
- **Remedy:** delete counts and version stories that the file itself contradicts. Leave the suppressor lines until a build says they are unused.

### RR-layout-12

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** `source/timewarp-terminal-layout/readme.md:40` says bordered widgets keep a floor of 4. A panel's minimum is `2 + 2 * padding + 1`, which is 5 at the default padding (`widget-measure.cs:145-146`). Tables use 4, and that constant does not keep them on screen (`RR-layout-04`).
- **Disproof:** none.
- **Remedy:** describe the panel floor as borders, padding, and one content cell. Describe tables after `RR-layout-04` chooses their minimum.

### RR-core-io-15

- **Verdict:** Uphold
- **Independence:** different model
- **Checked:** `source/timewarp-terminal/AGENTS.md:8` says a new sync `IConsole` write needs explicit bridges in `timewarp-terminal.cs`, `test-terminal.cs`, and `test-console.cs`. `TestConsole` implements `IConsole` only, so it implements the new member directly and has no `IConsole` bridge. `timewarp-console.cs` also implements `IConsole` and is not on that line. The compiler already reports a missing member.
- **Disproof:** none.
- **Remedy:** delete the "Files That Must Change Together" section. After `RR-core-io-05` and `RR-core-io-09`, delete the file.

## Conflicts between fixes

The five resolutions in `synthesis.md` were tested against the code and against the revisions above.

1. **Which `WriteTable` and `WritePanel` overload to delete.** Holds. The short `WriteTable(ITerminal, Action<TableBuilder>)` is a different method from the overload that adds two optional `ConsoleColor` arguments (`terminal-table-extensions.cs:69` and `:96`). A compiled call to the short method does not bind to the longer one. This repo's own test calls the color overloads (`tests/table-widget-10-column-roles.cs:288-289`), so dropping the color arguments includes that test. Keep the short overloads. `RR-widgets-07` is upheld with that fix, not with "delete the short overload."

2. **`InternalsVisibleTo` from Core to Layout.** Holds. The friend assembly is `timewarp-terminal.csproj:27`. `RR-layout-07` removes the reason for it. Layout's color writer (`terminal-layout-extensions.cs:64-91`) is the fourth copy `RR-widgets-07` wants to share through that friend assembly. Once the color arguments are gone, that copy's color branch is gone and Layout can keep a plain line loop without the friend assembly. If Layout folds into Core (`RR-layout-08` option 1), the question disappears. Settle `RR-layout-08` before either fix. The `RR-widgets-01` revision does not change this conflict.

3. **`TruncateMode.Middle`.** Holds. `RR-widgets-13` already leaves `Middle` as an owner choice, and the skill documents it (`skills/terminal/SKILL.md:304`). `RR-ansi-text-09` gives that mode one public method. Deleting the enum and publishing the helper contradict each other; keeping the enum and publishing the helper do not. The ganda rewrite was not re-opened here. The local API is enough to prefer keep-and-publish over delete.

4. **The guard for a window width of 0.** Holds. `Should_render_default_width_when_window_width_is_below_one` sets `TestTerminal.WindowWidth` to 0, -1, and -120 and expects the table guard (`tests/table-widget-10-column-roles.cs:275-313`). `TestTerminal` is not `TimeWarpTerminal`, so moving the fallback into `TimeWarpTerminal.WindowWidth` leaves this test red and leaves any other `ITerminal` free to return 0. Replacing the test with one for the pure helper is required. The contract already says other implementations return a real width.

5. **Zero-width columns.** Holds. `RR-widgets-02` stops counting a hidden header. A column whose cells are empty then has natural width 0. The renderer already skips that width (`table-widget.layout.cs:112`) while `ColumnOverhead` still counts the column (`table-widget.widths.cs:181-193`). Fixing only `RR-widgets-02` makes `RR-widgets-05` easy to reach. One change should do both. This does not conflict with the `RR-widgets-01` revision.

`RR-widgets-08` originally said to delete `AddSpareCells` along with `RR-widgets-01`. That pairing does not hold. The revision of `RR-widgets-08` keeps `AddSpareCells` and only deletes the second flex pass.

## Misses

No new `RR-x-NN`. The empty `samples/` directory that still exits 0 is part of the `RR-delivery-02` revision, not a separate finding.

Status: complete
