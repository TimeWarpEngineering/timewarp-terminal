#region Design
// Member documentation stays attached to its member inside this region.
namespace TimeWarp.Terminal;

#region Purpose
// ITerminal extension methods for rendering Table widgets.
#endregion

#region Design
// WriteTable fits WindowWidth when output is a terminal, so a line is never wider than
// the window. Redirected output has no window: RenderNatural keeps every column at its
// content width. The 80-column WindowWidth fallback is not a width for that case.
// Passing int.MaxValue through Render would let Grow and Expand stretch without a window.
// A headless terminal with no TERM can report WindowWidth 0 without throwing. Render(0)
// returns no lines and hides the table, so a width below 1 falls back to Render()'s default.
#endregion

/// <summary>
/// Extension methods for writing <see cref="Table"/> widgets to an <see cref="ITerminal"/>.
/// </summary>
/// <remarks>
/// <see cref="WriteTable(ITerminal, Action{TableBuilder})"/> fits
/// <see cref="ITerminal.WindowWidth"/> when output is a terminal, so no line is wider than
/// the window. When <see cref="IConsole.IsOutputRedirected"/> is true, it renders at natural
/// width (<see cref="Table.RenderNatural"/>): each column at its content width, capped by
/// <see cref="TableColumn.MaxWidth"/>, with no shrink, no window truncation, no
/// <see cref="TableColumn.DropPriority"/> removal, and no extra width from
/// <see cref="TableColumn.Grow"/> or <see cref="Table.Expand"/>.
/// When output is a terminal but <see cref="ITerminal.WindowWidth"/> is less than 1 (a headless
/// session with no <c>TERM</c>), it renders at the default width of <see cref="Table.Render(int)"/>
/// (80 columns) instead of rendering no lines.
/// </remarks>
/// <example>
/// <code>
/// // Simple table with columns and rows
/// terminal.WriteTable(table => table
///     .AddColumn("Name")
///     .AddColumn("Stars", Alignment.Right)
///     .AddRow("CleanArchitecture", "16.5k")
///     .AddRow("GuardClauses", "3.2k"));
///
/// // Pre-built table
/// terminal.WriteTable(myTable);
/// </code>
/// </example>
public static class TerminalTableExtensions
{
  /// <summary>
  /// Writes a table configured via a builder action to the terminal.
  /// </summary>
  /// <param name="terminal">The terminal to write to.</param>
  /// <param name="configure">An action to configure the table using a <see cref="TableBuilder"/>.</param>
  /// <returns>The terminal instance for fluent chaining.</returns>
  /// <remarks>
  /// Uses <see cref="ITerminal.WindowWidth"/> when output is a terminal and
  /// <see cref="Table.RenderNatural"/> when <see cref="IConsole.IsOutputRedirected"/> is true.
  /// Natural width does not shrink, truncate to a window, drop columns, or grow.
  /// A <see cref="ITerminal.WindowWidth"/> below 1 on a terminal renders at the default 80 columns.
  /// </remarks>
  /// <example>
  /// <code>
  /// terminal.WriteTable(table => table
  ///     .AddColumns("Package", "Downloads", "Version")
  ///     .AddRow("Ardalis.GuardClauses", "12M", "5.0.0")
  ///     .AddRow("Ardalis.Result", "8M", "10.0.0")
  ///     .Border(BorderStyle.Rounded));
  /// </code>
  /// </example>
  public static ITerminal WriteTable(this ITerminal terminal, Action<TableBuilder> configure)
  {
    ArgumentNullException.ThrowIfNull(terminal);
    ArgumentNullException.ThrowIfNull(configure);

    TableBuilder tableBuilder = new();
    configure(tableBuilder);

    Table table = tableBuilder.Build();
    WriteTableInternal(terminal, table);
    return terminal;
  }

  /// <summary>
  /// Writes a table configured via a builder action to the terminal with optional colors.
  /// </summary>
  /// <param name="terminal">The terminal to write to.</param>
  /// <param name="configure">An action to configure the table using a <see cref="TableBuilder"/>.</param>
  /// <param name="foregroundColor">The foreground color to apply to table content. Defaults to <c>null</c>.</param>
  /// <param name="backgroundColor">The background color to apply to table content. Defaults to <c>null</c>.</param>
  /// <returns>The terminal instance for fluent chaining.</returns>
  /// <remarks>
  /// Uses <see cref="ITerminal.WindowWidth"/> when output is a terminal and
  /// <see cref="Table.RenderNatural"/> when <see cref="IConsole.IsOutputRedirected"/> is true.
  /// Natural width does not shrink, truncate to a window, drop columns, or grow.
  /// A <see cref="ITerminal.WindowWidth"/> below 1 on a terminal renders at the default 80 columns.
  /// </remarks>
  public static ITerminal WriteTable(this ITerminal terminal, Action<TableBuilder> configure, [TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")] ConsoleColor? foregroundColor = null, [TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")] ConsoleColor? backgroundColor = null)
  {
    ArgumentNullException.ThrowIfNull(terminal);
    ArgumentNullException.ThrowIfNull(configure);

    TableBuilder tableBuilder = new();
    configure(tableBuilder);

    Table table = tableBuilder.Build();
    WriteLinesWithColor(terminal, RenderForOutput(terminal, table), foregroundColor, backgroundColor);
    return terminal;
  }

  /// <summary>
  /// Writes a pre-configured <see cref="Table"/> to the terminal with optional colors.
  /// </summary>
  /// <param name="terminal">The terminal to write to.</param>
  /// <param name="table">The table to write.</param>
  /// <param name="foregroundColor">The foreground color to apply to table content. Defaults to <c>null</c>.</param>
  /// <param name="backgroundColor">The background color to apply to table content. Defaults to <c>null</c>.</param>
  /// <returns>The terminal instance for fluent chaining.</returns>
  /// <remarks>
  /// Uses <see cref="ITerminal.WindowWidth"/> when output is a terminal and
  /// <see cref="Table.RenderNatural"/> when <see cref="IConsole.IsOutputRedirected"/> is true.
  /// Natural width does not shrink, truncate to a window, drop columns, or grow.
  /// A <see cref="ITerminal.WindowWidth"/> below 1 on a terminal renders at the default 80 columns.
  /// </remarks>
  public static ITerminal WriteTable(this ITerminal terminal, Table table, [TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")] ConsoleColor? foregroundColor = null, [TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")] ConsoleColor? backgroundColor = null)
  {
    ArgumentNullException.ThrowIfNull(terminal);
    ArgumentNullException.ThrowIfNull(table);

    WriteLinesWithColor(terminal, RenderForOutput(terminal, table), foregroundColor, backgroundColor);
    return terminal;
  }

  private static void WriteLinesWithColor(ITerminal terminal, string[] lines, ConsoleColor? foregroundConsoleColor, ConsoleColor? backgroundConsoleColor)
  {
    bool useColor = (foregroundConsoleColor.HasValue || backgroundConsoleColor.HasValue) && terminal.SupportsColor;
    string colorPrefix = useColor
      ? (foregroundConsoleColor.HasValue ? AnsiColors.GetForeground(foregroundConsoleColor.Value) : "") +
        (backgroundConsoleColor.HasValue ? AnsiColors.GetBackground(backgroundConsoleColor.Value) : "")
      : "";
    foreach (string line in lines)
    {
      if (useColor)
      {
        // Re-apply the color prefix after any embedded SGR reset (from BorderColor or styled
        // cells) so the requested colors are not cancelled mid-line.
        string coloredLine = colorPrefix +
                             line.Replace(AnsiColors.Reset, AnsiColors.Reset + colorPrefix, StringComparison.Ordinal) +
                             AnsiColors.Reset;
        _ = terminal.WriteLine(coloredLine);
      }
      else
      {
        _ = terminal.WriteLine(line);
      }
    }
  }

  /// <summary>
  /// Writes a pre-configured <see cref="Table"/> to the terminal.
  /// </summary>
  /// <param name="terminal">The terminal to write to.</param>
  /// <param name="table">The table to write.</param>
  /// <returns>The terminal instance for fluent chaining.</returns>
  /// <remarks>
  /// Uses <see cref="ITerminal.WindowWidth"/> when output is a terminal and
  /// <see cref="Table.RenderNatural"/> when <see cref="IConsole.IsOutputRedirected"/> is true.
  /// Natural width does not shrink, truncate to a window, drop columns, or grow.
  /// A <see cref="ITerminal.WindowWidth"/> below 1 on a terminal renders at the default 80 columns.
  /// </remarks>
  public static ITerminal WriteTable(this ITerminal terminal, Table table)
  {
    ArgumentNullException.ThrowIfNull(terminal);
    ArgumentNullException.ThrowIfNull(table);

    WriteTableInternal(terminal, table);
    return terminal;
  }

  private static void WriteTableInternal(ITerminal terminal, Table table)
  {
    string[] lines = RenderForOutput(terminal, table);
    foreach (string line in lines)
    {
      _ = terminal.WriteLine(line);
    }
  }

  private static string[] RenderForOutput(ITerminal terminal, Table table)
  {
    if (terminal.IsOutputRedirected)
    {
      return table.RenderNatural();
    }

    int windowWidth = terminal.WindowWidth;
    return windowWidth < 1 ? table.Render() : table.Render(windowWidth);
  }
}
#endregion
