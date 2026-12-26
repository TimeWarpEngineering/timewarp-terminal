# Recommendations

- Author: claude-opus-5-6 / 53e41de4-447a-418f-b9e7-5c856de65e0d
- Snapshot: `eb0ee81da`. The source checkout is clean and differs only in the excluded host folder.
- Source: the 58 Accept and 8 Revise findings in `disposition.md`. A Revise uses its corrected text there.
- **This is a proposal.** Nothing has been filed or changed. You choose what to file.

There are 36 candidate tasks. 30 can be filed now, and 6 wait for a vote in `../rfc/rfc.md`. The seven
escalated findings have no task here.

## Start here

1. **T1, T2, T3** correct wrong output that users see today: blank lines in wrapped text, stretched key
   columns, and tables, panels, and rules that break when the window width reads as 0.
2. **T4 and T6** correct two checks that pass without checking anything.
3. **T8** (in timewarp-nuru) lets a release that failed on its last symbol package be resumed.
4. **Decision 2** holds up the most work: four of the six waiting tasks. It depends on decision 1.

## Tasks

Paths are relative to `source/timewarp-terminal/` unless they start with another folder. "Release" means a
published `TimeWarp.Terminal` that contains the tasks named beside it.

### Wrong behavior today

| # | Task | Depends on | Finding |
|---|------|------------|---------|
| T1 | **Wrap text without blank lines.** Test whether a word fits without its trailing space, and drop a space that would overflow. Never break at a non-breaking space. Start the test file that checks rendering over a range of widths, with the rule "wrapping never adds a blank line". | none | RR-ansi-text-01, RR-ansi-text-06, RR-x-02 |
| T2 | **Correct table column widths.** Give spare cells only to columns that grow. Ignore hidden headers. Use one list of visible columns for measuring and drawing. Delete the second `RunFlexPass` and its `pinned` argument. Add the column and natural-width rules to the T1 test file. Delete `TrimToContainer` only if that test shows it is never entered. | T1 (test file) | RR-widgets-01, RR-widgets-02, RR-widgets-05, RR-widgets-08, RR-x-02 |
| T3 | **Never report a window size of 0.** Apply the 80 and 24 fallback once in `TimeWarpTerminal`, through a small helper with its own test. Delete the guard in `WriteTable`, and replace the `TestTerminal` test of that guard. Correct the remarks in `iterminal.cs`. | none | RR-core-io-02 |
| T4 | **Make the Ctrl+C tests able to fail.** Move the `ITerminal` cases to Jaribu. The static-event cases stay in the old file until T31, but a failed check there must set a non-zero exit code. | none | RR-core-io-01 |
| T5 | **Keep the outer style after a styled part.** `WithStyle` applies its style again after each inner reset, including the short form `\e[m`. | none | RR-ansi-text-02 |
| T6 | **Make the dev CLI check what it says it checks.** `verify-samples` fails when `samples/` is missing or has no `.cs` file. All commands find the root with `Git.FindRoot()`. The pipeline calls the `build` and `verify-samples` handlers. Drop `--help`, and pass the cancellation token on. Delete the Clean step. | none | RR-delivery-02, RR-delivery-06, RR-delivery-09 |
| T7 | **Make `TestTerminal` behave like the real terminal.** `ReadLine` takes queued keys first. The color getters document -1 as "unknown", and `TestTerminal` starts and resets to it. Delete the dead code. | none | RR-core-io-03, RR-core-io-04, RR-core-io-14 |
| T8 | **timewarp-nuru: move the release steps and the trace helper into DevCli.** A run whose tag matches the commit continues when the packages are already published, so missing symbols can be pushed. Test that decision. | none | RR-delivery-04, RR-delivery-01 |

### Broken promises that nobody hits today

| # | Task | Depends on | Finding |
|---|------|------------|---------|
| T9 | **Correct the workflow file and the release guide.** Replace the push path list with `paths-ignore: ['kanban/**']` and rewrite the comment above it. Move artifact pruning to its own job, so pull requests get a read-only token. Update the three old actions. The guide links to the filter instead of copying it. Coordinate with open task 058, which edits the same guide. | none | RR-delivery-03, RR-delivery-07, RR-delivery-08, RR-docs-samples-07 |
| T10 | **Correct panels and rules.** A borderless panel uses the same width, padding, and wrapping as a bordered one. Record in the Design region what it does with a header. Headers and titles become a single line through one shared helper. | none | RR-widgets-03, RR-widgets-06 |
| T11 | **Measure text as the Design regions say.** Generate the width table from the Unicode data files. Expand tabs in `SplitLines` and record the tab width. Narrow the Design sentence on escape sequences to the forms the code handles. | none | RR-ansi-text-03, RR-ansi-text-04, RR-ansi-text-05 |

### Deletions and simpler types

| # | Task | Depends on | Finding |
|---|------|------------|---------|
| T12 | **Delete `TimeWarpConsole` and `TestConsole`.** Move `GetErrorLines` to `TestTerminal`. Implement the three `IConsole` write bridges once in `ITerminal`. Nobody has compiled that form; if it fails, use one shared helper. Delete `AGENTS.md` in the same folder. | none | RR-core-io-05, RR-core-io-09, RR-core-io-15 |
| T13 | **One writer for colored lines.** Widgets share one internal line writer built on `WithStyle`, and the six plain-text color overloads share one helper. Links use one internal `Format`, and `AnsiHyperlinks` becomes internal. Facade widget methods call their extension method. Keep the color arguments and the short `WriteTable` and `WritePanel` overloads. Layout uses the public `WithStyle`, which works for every outcome of decision 2. | T5 | RR-widgets-07, RR-core-io-11, RR-ansi-text-10 |
| T14 | **Delete the CSS color names** and their methods. Keep the background methods. | none | RR-ansi-text-08 |
| T15 | **Delete second names in the widget API:** `ToTable()`, `ToPanel()`, `ToRule()`, `Expand`, and `HeaderColor`. Replace the `BoxChars` switches with one internal glyph record, and make `LineChars` internal. Keep `ShowRowSeparators`. | none | RR-widgets-13, RR-widgets-14 |
| T16 | **Give each table column one role** (key, text, or content) instead of `Grow`, `Shrink`, and `DropPriority`. `ColumnDrop` becomes the only way to state drop order. `AddKeyColumn` loses `minWidth`. Keep `AddColumn(string)`, which Jaribu calls. | T2 | RR-widgets-11, RR-widgets-04 |
| T17 | **Make `Panel` and `Rule` immutable records** and delete the hand-written copies. `Table` can follow, with rows copied in `AddRow`. | T10, T15, T16 | RR-widgets-12 |
| T18 | **Move the ambient scope to `Terminal.Use(ITerminal)`.** Delete both `Resolve` overloads. Reduce `TestTerminalContext` to that call, or delete it. Write "production types do not name test types" into the Design region of `terminal-static.cs`, with a test. | none | RR-core-io-08 |
| T19 | **Tidy `AnsiStringUtils`.** Put the open style and link state in one private type. Publish one truncation method that takes a `TruncateMode`, `Middle` included. Remove the 1.0 history and the `other2…` names in Core. | T1 | RR-ansi-text-07, RR-ansi-text-09, RR-ansi-text-12 |
| T20 | **Make color and link detection testable.** Move the rules to a function of the redirect flags and an environment lookup, with a table test. Add Ghostty only after checking that it renders OSC 8 links. | none | RR-core-io-12 |
| T21 | **Make `TypeStemIdentifierAttribute` internal.** Rename the private members in Core that use it, and drop it there. Layout still compiles through `InternalsVisibleTo`. | none | RR-core-io-13 |
| T22 | **Delete settings that do nothing and facts that went stale** in `.editorconfig`, `dev.jsonc`, the props files, and the dev CLI. Turn `IDE1006` on and look at the result before deleting the naming rules. Whatever `ganda repo audit --fix` writes back stays. | none | RR-delivery-10, RR-delivery-11 |

### Documentation

| # | Task | Depends on | Finding |
|---|------|------------|---------|
| T23 | **Correct the readme, skill, samples, and old notes.** Remove the version and both dependency sentences. Fix the example that does not compile. Correct the two sample texts and delete the version line and three links. Delete the dependents table, the beta.1 notes, and the five committed session and report files. | none | RR-docs-samples-01, RR-docs-samples-03, RR-docs-samples-04, RR-docs-samples-05, RR-docs-samples-06 |
| T24 | **State the table width rules once.** The XML comments hold the exact rules, the readme keeps the role table and one example, and the skill points there. | T16 | RR-docs-samples-02 |

### Other repositories, and work that needs a release first

| # | Task | Depends on | Finding |
|---|------|------------|---------|
| T25 | **timewarp-source-generators: settle TWA0053's open question.** Allow XML documentation on public members, and stop counting a region that holds code. | none | RR-core-io-10 |
| T26 | **Remove the file-wide Design region** from this repository and fix the comments TWA0053 then reports. It touches 104 files, so do it after the deletions above. | T25, released | RR-core-io-10 |
| T27 | **Delete the local copies of the release pipeline** and use the DevCli package. | T8, released | RR-delivery-04, RR-delivery-01 |
| T28 | **Measure the allocations of a real table.** Walk the text as a span only if the measurement shows they matter. Otherwise close the task. | T11 | RR-ansi-text-11 |
| T29 | **timewarp-ganda: move to the new API.** Eight test files use the new scope, `worktree-list-command.cs` uses a column role, and `TerminalCells` gives way to the public truncation method. | Release with T16, T18, T19 | RR-core-io-08, RR-widgets-11, RR-ansi-text-09 |
| T30 | **timewarp-nuru: move to the new API.** Replace the three CSS color uses in samples, and delete the write bridges in two files. | Release with T12, T14 | RR-ansi-text-08, RR-core-io-09 |

### Waiting for a vote

If decision 2 retires Layout (option C), drop T33 to T36.

| # | Task | Depends on | Finding |
|---|------|------------|---------|
| T31 | **Finish the Ctrl+C tests.** Convert the static-event cases to Jaribu, or delete them with the event. | T4, decision 6 | RR-core-io-01 |
| T32 | **Run the tests in one program.** Time one combined run first. That process startup is the main cost is a hypothesis. | T31, so decision 6 | RR-delivery-05 |
| T33 | **Correct Layout sizes.** Containers get a natural width, so nested columns keep their text readable. A row that does not fit is placed from the left instead of throwing. Give nested width its own test, and add "`Render` never throws" to the T1 test file. | T1, decision 2 | RR-layout-01, RR-layout-02, RR-x-02 |
| T34 | **Delete dead code in Layout.** Follow the list in `disposition.md` for RR-layout-10. Remove the nested `Grow` branch and correct the Purpose region. Rename the `other2…` local. If Layout moves into Core, use Core's `ToCell`. | T2, T33, decision 2 | RR-layout-10, RR-layout-06, RR-ansi-text-12, RR-widgets-08 |
| T35 | **Let each widget measure itself.** One contract gives the smallest width, the natural width, and a render at an exact width. It replaces the leaf enum, most of `WidgetMeasure`, and `InternalsVisibleTo`. It also stops overflow, vanishing tables, and dropped emoji. Correct the minimum width in the readme. Drop the false attribute reasons in Layout; if Layout stays separate, it gets its own internal attribute. Add the exact-width and "every item draws something" rules to the T1 test file. | T21, T34, decision 2 | RR-layout-07, RR-layout-03, RR-layout-04, RR-layout-05, RR-layout-12, RR-core-io-13, RR-x-02 |
| T36 | **Declare the Builder dependency in Layout.** Needed only if Layout stays separate and the builders keep `IBuilder<T>`. Otherwise drop it. | decisions 2 and 3 | RR-layout-09 |

Decisions 1, 4, 5, and 7 hold up no task directly. Decision 1 matters here only because decision 2 depends
on it.

## Order and conflicts

- **T1 to T15 can be done in any order**, apart from the dependencies listed. Several edit the
  same files, so run these one after the other: T7, T12, and T18 (`test-terminal*.cs`), and T10, T13, and T15
  (panel, rule, and facade files).
- **T12, T13, T14, T15, T16, T18, T19, and T21 remove or change public API.** The packages are still prerelease
  (`2.0.0-beta.11`), so they can ship together. T29 and T30 then update the consumers.
- **This repository's own tools keep working, as far as compiled references show.** Jaribu 1.0.0-beta.25 uses
  `AddColumn` and the short `WriteTable`, and both stay. Nuru, Amuru, and Amuru.Tools use none of the table
  members that change. Nothing was built or run to confirm this.
- **T27 closes RR-delivery-01 for this repository.** Until then, a release that fails on the last symbol
  package cannot be resumed.

## How firmly each fix was checked

A different model upheld every finding here in round 1. Some corrected fixes were checked less:

| Findings | Tasks | Check of the corrected fix |
|----------|-------|----------------------------|
| RR-widgets-01, RR-widgets-08, RR-delivery-02 | T2, T6 | round 2, by the same model that wrote the correction, in a fresh session |
| RR-layout-10 | T34 | corrected again in round 2, and not challenged after that |
| RR-widgets-07, RR-widgets-13, RR-delivery-08 | T13, T15, T9 | final wording set at disposition, following the challenger |
| RR-layout-06 | T34 | set at disposition **against** the challenger, who wanted options for nested containers. Read the dissent in `disposition.md` before filing |

## Checks that would prevent a repeat

These come from the accepted findings. They are not tasks; add one to the related task if you want it.

| Check | Where | Finding |
|-------|-------|---------|
| Refuse a file in `tests/` that never runs a test | `dev test` or `ganda repo audit` | RR-core-io-01 |
| Compare the workflow push filter with the release rule | `ganda repo audit` | RR-delivery-03 |
| Report write permissions on a job that pull requests run | `ganda repo audit` | RR-delivery-07 |
| Require commit pins for actions in a publishing job. No org rule asks for this yet | `ganda repo audit` | RR-delivery-08 |
| Report a severity set on an unknown rule | `ganda repo audit` | RR-delivery-10 |
| Report tracked files in `.memsearch/memory/` | `ganda repo audit` | RR-docs-samples-05 |
| Refuse the TWA0023 opt-out on a member nobody outside can see | timewarp-source-generators | RR-core-io-13 |

Status: complete
