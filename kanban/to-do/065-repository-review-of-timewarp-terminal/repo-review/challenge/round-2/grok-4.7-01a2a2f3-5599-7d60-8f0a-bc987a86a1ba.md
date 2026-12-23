# Challenge round 2

- Challenger: grok-4.7 / 01a2a2f3-5599-7d60-8f0a-bc987a86a1ba
- Independence: `same model, fresh context` (degraded) for every finding in this round. Round 1 revised each one in grok-4.7 / 01a2a2ea-7064-7901-aefe-de079b85e428. This session did not raise or revise them. The original raiser is claude-opus-5-6.
- Claims under test: the corrected claim in `challenge/round-1/grok-4.7-01a2a2ea-7064-7901-aefe-de079b85e428.md` for each id. The boundary text is the claim round 1 already revised.
- Source read: `/home/steve/worktrees/github.com/TimeWarpEngineering/timewarp-terminal/master`. `Git.FindRoot` was read in timewarp-amuru `master`. `IBuilder<T>` was read in timewarp-builder `master`. Pixel-grid rounding, justify fallback, and stretch were read in timewarp-flexbox `master` at the algorithm files named below. No build, test, or audit was run.
- Scope: the four round-1 revisions. Round 1 raised no `RR-x-NN` miss.
- Coverage statuses are unchanged. This round re-read cited source and the libraries those fixes name.

## Verdicts

### RR-widgets-01

- **Verdict:** Uphold
- **Independence:** same model, fresh context
- **Checked:** `AddSpareCells` (`table-widget.widths.cells.cs:30-52`) walks every slot and skips only a column already at `MaxWidth`. The Fit caller (`table-widget.widths.cs:247-251`) runs it when the sum is short of the container and any grow value is positive. It does not ask whether a grow column is still under its maximum. `AddKeyColumn` leaves `Grow` false (`table-builder.cs:71-72`, `:97-98`; `table-column.cs:140`). `PlaceRemainderLeft` (`table-widget.widths.cells.cs:57-118`) redistributes the surplus those grow columns already hold. It never reads the container width, so unallocated cells stay unallocated.
- **Disproof of the violation:** none. A capped grow column leaves a gap, and the leftover cells land on columns whose grow value is 0, including a key column.
- **Disproof of the corrected fix:** none. Pixel-grid rounding sets a child's width to the difference of its rounded edges (`timewarp-flexbox` `source/timewarp-flexbox/algorithm/PixelGrid.cs:106-117`), so the integer sum can fall short of the container while a grow column is still under its maximum. Deleting `AddSpareCells` would drop that correction. The `Grow` remarks send the extra cells to the growing columns on the left (`table-column.cs:129-130`). Expand stores grow `1` on a column under its cap (`table-widget.widths.cs:217-223`, `:328`), so the skip has to use the grow array.
- **Remedy:** the round-1 fix stands. Keep `AddSpareCells`. Pass `grow` and skip slots whose grow is not positive. The wide-window test with a key column beside a capped text column still belongs on this finding.

### RR-widgets-08

- **Verdict:** Uphold
- **Independence:** same model, fresh context
- **Checked:** the second `RunFlexPass` (`table-widget.widths.cs:237-245`, `:379-384`) pins each slot to the first pass's width and sets grow and shrink to 0. `ToCell` (`table-widget.widths.cells.cs:153-166`) has already required those widths to be whole cells. An integer width survives edge rounding, because an integer translation leaves the fractional part unchanged (`PixelGrid.cs:22-64`). Flex grow 0 and flex shrink 0 keep that main size. The pass returns its input. `pinned` is read only on that second call.
- **Disproof of deleting the second pass:** none. The widths the table keeps are the same without it.
- **Disproof of keeping `TrimToContainer`:** none. The same edge rounding can leave the integer sum one cell over the container. The pre-check at `table-widget.widths.cs:46-49` and the DropFloors floors prove only that the flex minimums fit, not that the rounded sum does. `TrimToContainer` (`:63-66`, `table-widget.widths.cells.cs:122-151`) is the correction for that overshoot.
- **Remedy:** the round-1 fix stands. Delete the second `RunFlexPass` and the `pinned` argument. Keep `AddSpareCells`, narrowed as in `RR-widgets-01`. Keep `TrimToContainer` until a sweep shows it is never entered. `ToCell` in `layout-engine.cs:320-334` is still the same check and can move to one copy.

### RR-delivery-02

- **Verdict:** Uphold
- **Independence:** same model, fresh context
- **Checked:** `verify-samples.cs:25-36` walks four directories up from `AppContext.BaseDirectory` and, when `timewarp-terminal.slnx` is missing there, uses the current directory. A missing `samples/` prints "No samples directory found - skipping" and returns success. A directory with no top-level `*.cs` file prints "No sample files found" and returns success (`:38-43`). `Git.FindRoot` walks parents for a `.git` directory or a `.git` file and returns null when it finds neither (timewarp-amuru `source/timewarp-amuru-tools/git-commands/git.find-root.cs:14-37`). `dev test` already uses that method and throws on null (`test.cs:39-40`). This repository's `samples/` holds six top-level `.cs` files.
- **Disproof of the false pass:** none. From a subfolder the four-up walk misses this repository, the command uses the current directory, and a missing `samples/` exits 0.
- **Disproof of failing on an empty directory:** none. That return is the same success after the command has verified no file. The search is already top-level `*.cs` only, which is the set this repository uses.
- **CI copy:** `workflow.cs:151-165` tries `Git.FindRoot` first. `VerifySamplesAsync` (`:276-285`) still returns without error when `samples/` is missing or empty. It runs with the root the pipeline already resolved, where `samples/` exists. That copy does not make the command's false pass false.
- **Remedy:** the round-1 fix stands. Find the root with `Git.FindRoot()` and throw on null, as `dev test` does. Fail when `samples/` is missing and when it contains no top-level `*.cs` file.

### RR-layout-10

- **Verdict:** Revise
- **Independence:** same model, fresh context
- **Checked:** `isRoot` is discarded (`layout-engine.cs:152`, `:198`). `LaidOutLeaf.Leaf` is set (`:303`) and has no reader. `ToLayout` only calls `Build` (`layout-builder.cs:268`). `IBuilder<Layout>` requires `Build` and no other method (timewarp-builder `source/timewarp-builder/i-builder.cs:15-18`). No other file in this repository calls `ToLayout`. `CollectAbsoluteLeavesCore` reads `nodeToLeaf` (`layout-engine.cs:290`). The loop at `:271-276` builds that map by inverting `leafNodes`. Pass 2 sets each leaf's height and freezes grow and shrink (`:176-180`). Stretch replaces a cross size only when the child has no definite length (timewarp-flexbox `source/timewarp-flexbox/algorithm/FlexDistribution.cs:283-287`). `yogaHeight` then copies that height back (`layout-engine.cs:293-299`). `Compose` returns no lines when the greatest box bottom is at or below 0 (`layout-canvas.cs:33-36`). Each box is at least one row tall (`layout-engine.cs:304`).
- **Disproof of the unused rows:** none for `isRoot`, `Leaf`, and `ToLayout`. The node-to-leaf lookup is the match from a node to its lines. Deleting it leaves pass 2 with no way to emit a leaf.
- **Disproof of keeping `yogaHeight` until the pin goes:** the assignment writes the measured height back while the pin stays. Edge rounding keeps an integer height, because an integer translation does not change the fractional part (`PixelGrid.cs:22-64`). The pin is the layout contract (`layout-engine.cs` Design, "pass 2 pins those widths and content heights"). The read can go while the pin stays.
- **Disproof of tying `height <= 0` to `RR-layout-02`:** that finding is a negative X. On negative free space, `FlexEnd` stays `FlexEnd` (`AlignUtils.cs:52-63`, `JustifyContent.cs:96-109`), and the reproduced failure throws in `ComposeRow` at `layout-canvas.cs:70-73`. The root calls `CalculateLayout` with an undefined height (`layout-engine.cs:64-65`). `CalculateLayout` then sizes that axis as max-content (timewarp-flexbox `source/timewarp-flexbox/algorithm/CalculateLayout.cs:79-100`). No container in this engine sets a height smaller than its children, which is what a negative main-axis position on a column needs. A box at a negative X with `Y >= 0` still makes the canvas height at least 1, so this guard does not run on that failure and does not decide what a negative X draws.
- **Corrected claim:** delete `isRoot`, `LaidOutLeaf.Leaf`, and `ToLayout`. Keep the node-to-leaf lookup. Fill `Dictionary<Node, LayoutLeaf>` in pass 2 and delete the invert loop. Delete the `yogaHeight` preference and keep the pass-2 pin. Delete the `height <= 0` return. `RR-layout-02` still owns the negative-position rule, and this guard is not that rule.

## Misses

No new `RR-x-NN`. The CI sample check's silent success on a missing directory stays inside `RR-delivery-02`'s note above. It is not a separate finding: that path runs only after the pipeline has the real root.

Status: complete
