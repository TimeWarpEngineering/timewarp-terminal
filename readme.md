# TimeWarp.Terminal

A framework-agnostic, testable console and output layer for any .NET CLI or console app. 2.x targets `net11.0`. The last release that targets `net10.0` is 1.0.2.

TimeWarp.Terminal writes the text, widgets, and layouts a program prints. Plain `Main` passes `IConsole` or `ITerminal` in. System.CommandLine, Spectre.Console.Cli, Cocona, Nuru, and any other host can pass the same interfaces. The library does not require a CLI framework. It does not run an event loop, and it does not depend on a reactive framework. Tests capture output with `TestTerminal` and `Terminal.Use`. The package is marked `IsAotCompatible` and runs the trim and AOT analyzers.

## What you get

- **`IConsole` and `ITerminal`.** The static `Terminal` class covers the usual `Console` calls. `TimeWarpTerminal` implements both interfaces.
- **Parallel-safe test capture.** Give each test its own `TestTerminal`. `Terminal.Use` stores that instance in an async-local scope, so parallel tests do not share or mutate the process-global terminal. One `TestTerminal` serves a single test flow. Its members are not thread-safe.
- **Static widgets.** Panels, tables, and rules. OSC 8 hyperlinks. Unicode display width for emoji and wide characters. Widgets render once. They do not redraw in place.
- **Flexbox layout.** Compose widgets into rows and columns. Layouts print once and scroll with the rest of the output.

## When to use something else

TimeWarp.Terminal is the output you assert on after a command finishes. It does not redraw a live region, and it does not host windows, focus, or a widget event loop.

- **[Spectre.Console](https://github.com/spectreconsole/spectre.console)** draws live displays, progress, and status, and it has its own widgets. Use it when a command should update the same lines while work is still running.
- **[Termina](https://github.com/Aaronontheweb/termina)** is a reactive terminal UI with input and routing. It can take the full screen, or keep one inline live region in the primary buffer. Use it when the program is an interactive view.
- **[Terminal.Gui](https://github.com/gui-cs/Terminal.Gui)** is a full-screen terminal GUI with windows and controls. Use it when the program is a TUI application rather than a command that prints a result.

A command can call one of these libraries when it needs a live display or a full interactive TUI. TimeWarp.Terminal stays the layer for output a test should capture.

## Installation

```bash
dotnet add package TimeWarp.Terminal
```

## Quick Start

```csharp
using TimeWarp.Terminal;

// Use the static Terminal class
Terminal.WriteLine("Hello, World!".Green());
Terminal.WriteLine("Warning!".Yellow().Bold());

// Or get a terminal instance — all Write methods return ITerminal for fluent chaining
ITerminal terminal = TimeWarpTerminal.Default;
terminal
  .WritePanel("Important message", "Notice")
  .WriteRule("Section")
  .WriteTable(t => t
    .AddColumn("Name")
    .AddColumn("Value")
    .AddRow("Status", "OK".Green()))
  .WriteLine("Done!");
```

## Testing a plain Main

Pass `TimeWarpTerminal.Default` from `Main`. A method that only writes lines can take `IConsole`. A method that needs widgets, color, or cursor control takes `ITerminal`. `ITerminal` implements `IConsole`, so one production instance satisfies both.

```csharp
using TimeWarp.Terminal;

ITerminal terminal = TimeWarpTerminal.Default;
AppStatus.Write(terminal, "ready");
Greeting.Write(terminal, args.Length > 0 ? args[0] : "World");

static class AppStatus
{
  public static void Write(IConsole console, string status)
  {
    console.WriteLine(status);
  }
}

static class Greeting
{
  public static void Write(ITerminal terminal, string name)
  {
    terminal.WriteLine($"Hello, {name}");
  }
}
```

Give the test its own `TestTerminal` and pass that same instance. `OutputContains` is on `TestTerminal`. `ShouldBeTrue()` is [Shouldly](https://github.com/shouldly/shouldly). `Assert.Contains("Hello, World", terminal.Output)` checks the same string.

```csharp
using Shouldly;
using TimeWarp.Terminal;

using TestTerminal terminal = new();
AppStatus.Write(terminal, "ready");
Greeting.Write(terminal, "World");

terminal.OutputContains("ready").ShouldBeTrue();
terminal.OutputContains("Hello, World").ShouldBeTrue();

static class AppStatus
{
  public static void Write(IConsole console, string status)
  {
    console.WriteLine(status);
  }
}

static class Greeting
{
  public static void Write(ITerminal terminal, string name)
  {
    terminal.WriteLine($"Hello, {name}");
  }
}
```

Code that calls the static `Terminal` class, instead of a passed-in instance, uses `Terminal.Use` below. You can also pass `TestTerminal` to code that only needs `IConsole`.

## Static Terminal API

The static `Terminal` class covers common `Console` operations. Use interpolated strings to format values before writing them.

```csharp
using static TimeWarp.Terminal.Terminal;

// Input and output
WriteLine("Hello, World!");
WriteErrorLine("Error occurred!");
string? input = ReadLine();
Clear();

// Properties
int width = WindowWidth;
bool interactive = IsInteractive;
bool colorSupport = SupportsColor;

// Cursor operations
SetCursorPosition(10, 5);
var (left, top) = GetCursorPosition();
```

### Testing with Static Terminal

Use `Terminal.Use` to redirect the static `Terminal` class in tests:

```csharp
using TestTerminal terminal = new();
using IDisposable scope = Terminal.Use(terminal);

Terminal.WriteLine("Hello");
terminal.OutputContains("Hello").ShouldBeTrue();
```

The scope is async-context isolated - each test flow sees only its own `TestTerminal`, so parallel tests never interfere with each other, and the global terminal is never mutated. Disposing the scope restores the previous context automatically.

For serial tests you can also swap `Terminal.Instance` directly, but remember to restore it:

```csharp
using TestTerminal testTerminal = new();
Terminal.Instance = testTerminal;

Terminal.WriteLine("test output");
Assert.Contains("test output", testTerminal.Output);

// Restore after test
Terminal.Instance = TimeWarpTerminal.Default;
```

## Works well with Nuru

[Nuru](https://github.com/TimeWarpEngineering/timewarp-nuru) is one host that takes this library. It is not required, and the `TimeWarp.Terminal` package does not reference it.

A Nuru handler takes `ITerminal`, which also implements `IConsole`. Nuru does not register `IConsole` as its own handler service, so the handler parameter is `ITerminal`. `NuruAppBuilder.UseTerminal` supplies that instance. Pass a `TestTerminal` and assert on what it captured. When you do not call `UseTerminal`, Nuru uses `TimeWarpTerminal.Default`.

```csharp
using Shouldly;
using TimeWarp.Nuru;
using TimeWarp.Terminal;

using TestTerminal terminal = new();

NuruApp app = NuruApp.CreateBuilder()
  .UseTerminal(terminal)
  .Map("greet {name}")
    .WithHandler((string name, ITerminal output) =>
    {
      output.WriteLine($"Hello, {name}");
    })
    .AsCommand()
    .Done()
  .Build();

await app.RunAsync(["greet", "World"]);

terminal.OutputContains("Hello, World").ShouldBeTrue();
```

## Interfaces

The sketches below are the members the examples use. The full contracts also include streams, encodings, redirection flags, cursor and window geometry, and cancel-key notification.

### IConsole

Basic console I/O abstraction for testable console applications.

```csharp
public interface IConsole
{
    IConsole Write(string message);
    IConsole WriteLine(string? message = null);
    Task WriteLineAsync(string? message = null);
    IConsole WriteErrorLine(string? message = null);
    Task WriteErrorLineAsync(string? message = null);
    string? ReadLine();
}
```

### ITerminal

Extended terminal interface with cursor control, colors, and hyperlinks.

```csharp
public interface ITerminal : IConsole
{
    new ITerminal Write(string message);
    new ITerminal WriteLine(string? message = null);
    new ITerminal WriteErrorLine(string? message = null);
    ConsoleKeyInfo ReadKey(bool intercept);
    void SetCursorPosition(int left, int top);
    (int Left, int Top) GetCursorPosition();
    int WindowWidth { get; }
    bool IsInteractive { get; }
    bool SupportsColor { get; }
    bool SupportsHyperlinks { get; }
    void Clear();
}
```

## Implementations

| Class | Description |
|-------|-------------|
| `TimeWarpTerminal` | Production `ITerminal` with full terminal capabilities |
| `TestTerminal` | Test implementation with captured output and scripted input |

### Scripted input

```csharp
using TimeWarp.Terminal;

using TestTerminal terminal = new("line1\nline2");

// ReadLine consumes the constructor input.
string? first = terminal.ReadLine();  // "line1"
string? second = terminal.ReadLine(); // "line2"

// ReadKey consumes queued keystrokes.
terminal.QueueKey(ConsoleKey.Enter);
terminal.QueueKeys("hello");
terminal.QueueLine("complete line");
```

## Widgets

### Panel

Bordered panel with optional header and content.

```csharp
// Simple panel
terminal.WritePanel("This is important information");

// Panel with header
terminal.WritePanel("Content here", "Notice");

// Fluent builder with full options
terminal.WritePanel
( 
  panel => 
    panel
    .Header("Configuration".Cyan().Bold())
    .Content("Setting: value")
    .Border(BorderStyle.Rounded)
    .BorderColor(AnsiColors.Cyan)
    .Padding(2, 1)
    .Width(60)
    .WordWrap(true)
);
```

**Border Styles:** `Rounded`, `Square`, `Doubled`, `Heavy`, `None`

### Table

Formatted table with columns, alignment, and styling.

```csharp
// Simple table
terminal.WriteTable
( 
  t => t
    .AddColumn("Name")
    .AddColumn("Value", Alignment.Right)
    .AddRow("CPU", "45%")
    .AddRow("Memory", "2.1 GB")
);

// Full-featured table
terminal.WriteTable(t => t
    .AddColumn("Package")
    .AddColumn("Downloads", Alignment.Right)
    .AddColumn(new TableColumn("Path") { TruncateMode = TruncateMode.Start })
    .AddRow("GuardClauses", "12M", "/home/user/packages/guard")
    .Border(BorderStyle.Rounded)
    .BorderColor(AnsiColors.Cyan));  // on a terminal, fit the window; redirected output keeps natural width

terminal.WriteTable(table);
```

**Alignment:** `Left` (default), `Right`, `Center`

**TruncateMode:** `End` (default), `Start`, `Middle`

**ColumnRole** controls how a column uses width. Plain `AddColumn("Name")` uses `Content`. Text columns share spare cells evenly from their floors, with extra cells going to the left. Keys keep their natural width up to `MaxWidth` until other columns reach their floors. Keys then narrow to one cell before text and content narrow below their floors. If the borders, padding and one cell per column cannot fit, the table renders no lines.

**WordWrap / MaxLines:** `WordWrap = true` wraps data cells at word boundaries inside the column width instead of truncating. The row grows to its tallest cell, and shorter cells stay at the top. Headers stay on one line. `MaxLines` (null by default, at least 1) caps a cell's lines; the last kept line ends with a plain `…`. Explicit `\n` or `\r\n` in a cell always starts a new line, wrapped or not. Colors and hyperlinks close at each line end, so they never reach padding or borders. `ShowRowSeparators` draws a rule between rows, not between the lines of one row.

**Width:** `WriteTable` fits `WindowWidth` when standard output is a terminal, so no line is wider than the window. When output is redirected, it renders at the natural width (`Table.RenderNatural()`): each column is its content width, capped by `MaxWidth`. Columns are not shrunk, truncated to a window, or dropped. Neither `MinWidth` nor the text role adds width. `Table.Render(int)` still fits the width the caller passes. Panels, rules, and layouts still render at `WindowWidth`.

```csharp
.AddColumn(new TableColumn("Package") { ColumnRole = ColumnRole.Key })
.AddColumn(new TableColumn("Path") { ColumnDrop = ColumnDrop.First, TruncateMode = TruncateMode.Start })
```

The builder accepts a nonempty header and optional alignment, maximum width, truncation mode, wrapping and line limit. All methods except `AddKeyColumn` also accept `minWidth`.

| Builder method | Role | Wraps by default | Use |
|---|---|---|---|
| `AddKeyColumn` | Key | No | Identifiers such as a package name or version |
| `AddTextColumn` | Text | Yes | A title or message that fills spare width |
| `AddContentColumn` | Content | Yes | A second description that only needs its content width |
| `AddOptionalColumn` | Content | No | A column that can disappear when space is tight |

`ColumnDrop` sets the order for removing whole columns before any column shrinks. The order is `First`, `Next`, `Later`, then `Last`. Ties drop rightmost first. The default `None` keeps a column visible. Dropping always leaves at least one column and affects only the current render.

```csharp
terminal.WriteTable(t => t
    .AddKeyColumn("Id")
    .AddTextColumn("Title", maxLines: 2)
    .AddContentColumn("Notes")
    .AddOptionalColumn("Owner", ColumnDrop.Later)
    .AddOptionalColumn("Path", ColumnDrop.First, truncateMode: TruncateMode.Start)
    .AddRow("052", "Add column role presets", "Moved from ganda", "steve", "/kanban/in-progress"));
```

### Rule

Horizontal rule with optional centered title.

```csharp
// Simple rule
terminal.WriteRule();

// Rule with title
terminal.WriteRule("Section Title");

// Styled rule
terminal.WriteRule("Results".Cyan().Bold());

// Fluent builder
terminal.WriteRule(rule => rule
    .Title("Configuration")
    .Style(LineStyle.Doubled)
    .Color(AnsiColors.Cyan));
```

**Line Styles:** `Thin`, `Doubled`, `Heavy`

## Layout

`TimeWarp.Terminal` includes `LayoutBuilder` and `Layout`. Use `WriteLayout` for side-by-side panels, status bars, and dashboards.

```csharp
using TimeWarp.Terminal;
using TimeWarp.Flexbox;

terminal.WriteLayout(layout => layout
  .Direction(FlexDirection.Row)
  .Gap(2)
  .Item(i => i.Grow(1), panel => panel.Header("Build").Content(buildSummary))
  .Item(i => i.Grow(2), table => table.AddColumns("Test", "Result").AddRow("unit", "pass")));

// Column of rows. statusPanel, versionPanel, and logTable are widgets built earlier.
terminal.WriteLayout(layout => layout
  .Direction(FlexDirection.Column)
  .Row(r => r.Item(statusPanel).Item(versionPanel))
  .Row(r => r.Item(i => i.Grow(1), logTable)));
```

Layout uses each `IWidget` to measure its minimum and natural widths, then calls `RenderExact` at the width assigned by flexbox. A panel keeps its borders, horizontal padding, and one content cell (five cells with the default settings). A table keeps one cell per required visible column plus borders, padding, and separators. If all visible columns can drop, one stays. Text needs room for its widest grapheme. When the minimum widths and gaps exceed the available space, the row extends to the right.

## Colors, styles, and hyperlinks

ANSI color and style extensions (`"Error!".Red().Bold()`), `ConsoleColor` overloads (`Terminal.WriteLine("Error!", ConsoleColor.Red)`), OSC 8 hyperlinks (`terminal.WriteLink(url, text)`), and `AnsiStringUtils` (visible length, ANSI stripping, padding, wrapping) are covered in [documentation/styling.md](https://github.com/TimeWarpEngineering/timewarp-terminal/blob/master/documentation/styling.md).
