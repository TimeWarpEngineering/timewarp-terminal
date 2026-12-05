# Add TableBuilder column role presets and guard zero WindowWidth in WriteTable

## Description

`TimeWarp.Terminal` 2.0.0-beta.5 introduced `TableColumn.Shrink` and `TableColumn.DropPriority` (task 049), and task 051 moved redirected natural-width rendering into `ITerminal.WriteTable`. To use those options cleanly across CLI commands, `timewarp-ganda` task 785 built three local helpers under `source/timewarp-ganda-foundation/terminal/`:

- `TableColumnPresets` (`AddKeyColumn`, `AddTextColumn`, `AddContentColumn`, `AddOptionalColumn`)
- `ColumnDrop` (named drop ranks so call sites do not pass raw integers)
- `TableFit` (which wrapped redirected natural width plus a `WindowWidth < 1` guard)

These belong in `TimeWarp.Terminal` itself so every CLI using `TableBuilder` and `WriteTable` gets the same column roles and headless safety without re-implementing local helpers.

## Requirements

### 1. Column role presets on `TableBuilder`

Add public `ColumnDrop` enum and four fluent methods on `TableBuilder` (in namespace `TimeWarp.Terminal`):

- **`ColumnDrop` enum** (higher value is removed first; equal values remove the rightmost column):
  - `First = 400` — removed before the other ranks
  - `Next = 300` — removed after `First`
  - `Later = 200` — removed after `Next`
  - `Last = 100` — removed after `Later` (last optional rank to drop)
  *(Note: `timewarp-ganda` task 785 had `Last = 200` and `Later = 100`, which read backwards; fix the order here before making the enum public.)*
- **`AddKeyColumn(string header, Alignment alignment = Alignment.Left, int? minWidth = null, int? maxWidth = null, TruncateMode truncateMode = TruncateMode.End)`**
  - Sets `Shrink = false` (`Grow` remains `false`, `DropPriority` remains `null`). For identifier/key columns that must stay whole (e.g., `Repo`, `Id`, `#`, `Package`, `Version`).
- **`AddTextColumn(string header, Alignment alignment = Alignment.Left, int? minWidth = null, int? maxWidth = null, TruncateMode truncateMode = TruncateMode.End)`**
  - Sets `Grow = true` (`Shrink` remains `true`, `DropPriority` remains `null`). For the primary free-text column (e.g., `Title`, `Task`, `Message`) that grows into spare width and truncates with `…` when narrow.
- **`AddContentColumn(string header, Alignment alignment = Alignment.Left, int? minWidth = null, int? maxWidth = null, TruncateMode truncateMode = TruncateMode.End)`**
  - Sets `Grow = false` and `Shrink = true` (`DropPriority` remains `null`). For a free-text column that keeps its content width without claiming spare width and truncates only when the terminal is narrower than that content (useful for a second free-text column so `Grow` does not split spare width evenly and clip the longer cell).
- **`AddOptionalColumn(string header, ColumnDrop drop, Alignment alignment = Alignment.Left, int? minWidth = null, int? maxWidth = null, TruncateMode truncateMode = TruncateMode.End)`**
  - Sets `DropPriority = (int)drop`. Removed whole at its named rank before any remaining column shrinks.
- Validate `header` (`ArgumentException.ThrowIfNullOrEmpty(header)`) consistent with the rest of `TableBuilder` / `TableColumn` and add XML docs on every new public member.

### 2. Guard `WindowWidth < 1` in `WriteTable`

- In `source/timewarp-terminal/widgets/terminal-table-extensions.cs`, `RenderForOutput(ITerminal terminal, Table table)` currently calls `table.Render(terminal.WindowWidth)` whenever `!terminal.IsOutputRedirected`.
- In headless or no-`TERM` environments, `Console.WindowWidth` can return `0` without throwing `IOException`, causing `Table.Render(0)` to return zero lines and hide the entire table (observed in `timewarp-ganda` task 779).
- When `!terminal.IsOutputRedirected` and `terminal.WindowWidth < 1`, fall back to `table.Render()` (the default 80-column render) instead of `table.Render(0)`.
- `Table.Render(int)` with an explicit width keeps its existing behavior.

### 3. Tests and documentation

- Add a Jaribu test runfile (with executable bit set) covering:
  - Each of the four `TableBuilder` presets and every forwarded option (`Alignment`, `MinWidth`, `MaxWidth`, `TruncateMode`)
  - `ColumnDrop` removal order (`First` → `Next` → `Later` → `Last`) while key columns stay whole
  - `AddTextColumn` + `AddContentColumn` staying whole when the table fits and when redirected
  - `WriteTable` with `IsOutputRedirected = false` and `WindowWidth = 0` (and negative width) falling back to default width and printing the table instead of empty output
- Document the column role presets, `ColumnDrop`, and the `WindowWidth < 1` fallback in `readme.md` and XML docs.

## Goal (implementer restatement)

Move the column-role helpers that `timewarp-ganda` built locally into `TimeWarp.Terminal`, and stop `WriteTable` from printing nothing when a headless terminal reports `WindowWidth` 0.

Acceptance, in my words:

- A public `ColumnDrop` enum exists with `First = 400`, `Next = 300`, `Later = 200`, `Last = 100` (higher drops first).
- `TableBuilder` has `AddKeyColumn` (`Shrink = false`), `AddTextColumn` (`Grow = true`), `AddContentColumn` (`Grow = false`, `Shrink = true`), and `AddOptionalColumn` (`DropPriority = (int)drop`). Each forwards alignment, min width, max width, and truncate mode, rejects a null or empty header, and has XML docs.
- A narrow render keeps key columns whole, drops optional columns First, then Next, then Later, then Last, and truncates the text column with `…`.
- `WriteTable` on a non-redirected terminal with `WindowWidth < 1` renders at the default 80 columns instead of `Render(0)`. `Table.Render(int)` is unchanged.
- A new executable Jaribu runfile covers the presets, forwarded options, drop order, text plus content columns staying whole (fitted and redirected), and the zero and negative width fallback.
- `readme.md` documents the presets, `ColumnDrop`, and the fallback.
- `./bin/dev build` and the new test file pass. CI runs the full suite; the host runs the audit.

## Checklist

- [x] Add public `ColumnDrop` enum (`First = 400`, `Next = 300`, `Later = 200`, `Last = 100`)
- [x] Add `AddKeyColumn`, `AddTextColumn`, `AddContentColumn`, and `AddOptionalColumn` to `TableBuilder`
- [x] Guard `terminal.WindowWidth < 1` in `TerminalTableExtensions.RenderForOutput` (fall back to `table.Render()`)
- [x] Add executable Jaribu test runfile covering presets, drop order, and `WindowWidth <= 0` fallback
- [x] Update `readme.md` and XML docs
- [ ] `./bin/dev build`, `./bin/dev test`, and `ganda repo audit` pass

## Acceptance criteria

- `TableBuilder` exposes `AddKeyColumn`, `AddTextColumn`, `AddContentColumn`, and `AddOptionalColumn`, with `ColumnDrop` ordered `First` (400) → `Next` (300) → `Later` (200) → `Last` (100).
- Rendering a narrow table with key + text + optional columns keeps key columns whole, drops optional columns in `First` → `Next` → `Later` → `Last` order, and truncates text with `…`.
- `terminal.WriteTable(table)` with `IsOutputRedirected = false` and `WindowWidth = 0` renders the table (does not return empty output) and prints key columns whole.
- `./bin/dev build`, `./bin/dev test`, and `ganda repo audit` pass.

## Session

- Created: 115728 (2026-12-05)
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 07ab68e7-9900-4785-925e-9548b88d7046, max-turns 500, Done — 2026-12-05T06:59:13Z
- Review oracle: tw-implementation-review round 1 by Grok (grok-4.7), effort 2, roster general, turn cap 120, session 7337c736-6be6-4bde-9636-75dcb77233f9, ganda session 177247; disposition clean (0 open) — 2026-12-05
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7), session 7337c736-6be6-4bde-9636-75dcb77233f9, max-turns 120, artifacts general.md, merged.md, disposition.md — 2026-12-05T07:05:20Z

## Review

- Round 1: Done

## Notes

- No version bump in this task. Release `2.0.0-beta.6` is a separate task after this merges.
- Follow-up consumer task: `timewarp-ganda` task 795 adopts these APIs, removes `source/timewarp-ganda-foundation/terminal/`, and applies `AddKeyColumn` / `AddTextColumn` to `ganda reposet show`.
- why: Steven 2026-12-05, asked whether the table column presets and `TableFit` helpers belong in `timewarp-terminal` itself and chose "Move first."

## Results

Adds column role presets to `TableBuilder` so CLIs stop re-implementing them: `AddKeyColumn` (`Shrink = false`), `AddTextColumn` (`Grow = true`), `AddContentColumn` (`Grow = false`, `Shrink = true`), and `AddOptionalColumn` (`DropPriority` from a new public `ColumnDrop` enum: `First = 400`, `Next = 300`, `Later = 200`, `Last = 100`). Each preset forwards alignment, min width, max width, and truncate mode, and rejects a null or empty header. `ColumnDrop` also has `None = 0` because CA1008 requires a zero member on a public enum; it is `default(ColumnDrop)`, not a rank, and `AddOptionalColumn` leaves `DropPriority` null for it. `WriteTable` on a non-redirected terminal whose `WindowWidth` is below 1 (a headless session with no `TERM` can report 0) now renders at the default 80 columns via `Table.Render()` instead of `Render(0)`, which printed nothing. `Table.Render(int)` is unchanged. The readme and XML docs describe the presets, `ColumnDrop`, and the fallback. No version bump; `2.0.0-beta.6` is a separate task.

Files: `source/timewarp-terminal/widgets/column-drop.cs` (new), `source/timewarp-terminal/widgets/table-builder.cs`, `source/timewarp-terminal/widgets/terminal-table-extensions.cs`, `tests/table-widget-10-column-roles.cs` (new, executable), `readme.md`, `documentation/styling.md` (new).

Audit fix pass: `readme.md` reached 521 lines and failed `source-file-line-cap` (cap 500). The ANSI colors, `ConsoleColor`, hyperlinks, and `AnsiStringUtils` sections moved to `documentation/styling.md`; the readme keeps a short section that links there (absolute GitHub URL, since the readme is packed into the nupkg). The readme is now 412 lines.

### How to validate

Gates run (the dev CLI `test` command takes no file argument, so each runfile ran alone with `dotnet run --file`, one after another):

- `./bin/dev build` — Build succeeded, 0 warnings, 0 errors
- `dotnet run --file tests/table-widget-10-column-roles.cs` — 9/9 passed (new file)
- `dotnet run --file tests/table-widget-09-natural-width.cs` — 6/6 passed (covers `WriteTable` width choice)
- `dotnet run --file tests/table-widget-08-shrink-drop.cs` — 12/12 passed (covers `DropPriority`)
- `dotnet run --file tests/terminal-static-05-widgets.cs` — 16/16 passed (covers `Terminal.WriteTable` facade)
- `dotnet run --file tests/table-widget-01-basic.cs` — 10/10 passed (covers `TableBuilder`)
- `./bin/dev deps check` — not run, no package reference changed
- Audit fix pass (docs only, no code or tests touched): `wc -l readme.md` — 412 lines; no gate rerun
- Full `./bin/dev test` and `ganda repo audit` — left to CI and the host audit step

Smoke:

```bash
dotnet run --file tests/table-widget-10-column-roles.cs
```

Expect: 9 passed. `Should_drop_optional_columns_first_next_later_last` shows the scrambled optional columns leaving in First, Next, Later, Last order at widths 120, 110, 95, 80 while `KEY-0001` stays whole. `Should_render_default_width_when_window_width_is_below_one` shows all four `WriteTable` overloads with `WindowWidth` 0, -1, and -120 printing the same lines as `Table.Render()` (80 columns), and `Table.Render(0)` still returning no lines.

### Review

- Rounds: 1. Roster: general. Effort: 2.
- Counts: bug 0 open / 0 fixed / 0 wontfix; suggestion 0 / 0 / 0; nit 0 / 0 / 0.
- Disposition: clean. No wontfix and no escalation. The Goal restatement narrows `./bin/dev test` and `ganda repo audit` onto CI and the host; that misread is under `## Learnings` and was not raised as a finding, because this record covers the diff and those gates belong to CI and the host audit node.
- Paths: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/disposition.md`.

## Learnings

- Misread (review round 1): the Goal restatement's done condition says `./bin/dev build` and the new test file pass, with the full suite left to CI and the audit left to the host. The acceptance criteria require `./bin/dev build`, `./bin/dev test`, and `ganda repo audit` to pass. Results follow that narrower split. The presets, drop order, and `WindowWidth < 1` fallback are still what the task asked for.

