#region Design
// Member documentation stays attached to its member inside this region.
namespace TimeWarp.Terminal;

#region Purpose
// ITerminal extension methods for rendering Panel widgets.
#endregion

/// <summary>
/// Extension methods for writing <see cref="Panel"/> widgets to an <see cref="ITerminal"/>.
/// </summary>
/// <example>
/// <code>
/// // Simple panel with content
/// terminal.WritePanel("This is important information");
///
/// // Panel with header
/// terminal.WritePanel("Content here", header: "Notice");
///
/// // Fluent builder
/// terminal.WritePanel(panel => panel
///     .Header("Configuration")
///     .Content("Setting: value")
///     .Border(BorderStyle.Rounded)
///     .Padding(2, 1));
/// </code>
/// </example>
public static class TerminalPanelExtensions
{
  /// <summary>
  /// Writes a simple panel with content to the terminal.
  /// </summary>
  /// <param name="terminal">The terminal to write to.</param>
  /// <param name="content">The content to display inside the panel.</param>
  /// <param name="border">The border style to use. Defaults to <see cref="BorderStyle.Rounded"/>.</param>
  /// <returns>The terminal instance for fluent chaining.</returns>
  public static ITerminal WritePanel(this ITerminal terminal, string content, [TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")] BorderStyle border = BorderStyle.Rounded)
  {
    ArgumentNullException.ThrowIfNull(terminal);

    Panel panel = new() { Content = content, Border = border };
    WritePanelInternal(terminal, panel);
    return terminal;
  }

  /// <summary>
  /// Writes a simple panel with content to the terminal with optional colors.
  /// </summary>
  /// <param name="terminal">The terminal to write to.</param>
  /// <param name="content">The content to display inside the panel.</param>
  /// <param name="border">The border style to use. Defaults to <see cref="BorderStyle.Rounded"/>.</param>
  /// <param name="foregroundColor">The foreground color to apply to panel content. Defaults to <c>null</c>.</param>
  /// <param name="backgroundColor">The background color to apply to panel content. Defaults to <c>null</c>.</param>
  /// <returns>The terminal instance for fluent chaining.</returns>
  public static ITerminal WritePanel(this ITerminal terminal, string content, [TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")] BorderStyle border, [TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")] ConsoleColor? foregroundColor = null, [TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")] ConsoleColor? backgroundColor = null)
  {
    ArgumentNullException.ThrowIfNull(terminal);

    Panel panel = new() { Content = content, Border = border };
    WriteLinesWithColor(terminal, panel.Render(terminal.WindowWidth), foregroundColor, backgroundColor);
    return terminal;
  }

  /// <summary>
  /// Writes a panel with a header and content to the terminal.
  /// </summary>
  /// <param name="terminal">The terminal to write to.</param>
  /// <param name="content">The content to display inside the panel.</param>
  /// <param name="header">The header to display in the top border.</param>
  /// <param name="border">The border style to use. Defaults to <see cref="BorderStyle.Rounded"/>.</param>
  /// <returns>The terminal instance for fluent chaining.</returns>
  public static ITerminal WritePanel(this ITerminal terminal, string content, string header, [TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")] BorderStyle border = BorderStyle.Rounded)
  {
    ArgumentNullException.ThrowIfNull(terminal);

    Panel panel = new() { Content = content, Header = header, Border = border };
    WritePanelInternal(terminal, panel);
    return terminal;
  }

  /// <summary>
  /// Writes a panel with a header and content to the terminal with optional colors.
  /// </summary>
  /// <param name="terminal">The terminal to write to.</param>
  /// <param name="content">The content to display inside the panel.</param>
  /// <param name="header">The header to display in the top border.</param>
  /// <param name="border">The border style to use. Defaults to <see cref="BorderStyle.Rounded"/>.</param>
  /// <param name="foregroundColor">The foreground color to apply to panel content. Defaults to <c>null</c>.</param>
  /// <param name="backgroundColor">The background color to apply to panel content. Defaults to <c>null</c>.</param>
  /// <returns>The terminal instance for fluent chaining.</returns>
  public static ITerminal WritePanel(this ITerminal terminal, string content, string header, [TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")] BorderStyle border, [TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")] ConsoleColor? foregroundColor = null, [TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")] ConsoleColor? backgroundColor = null)
  {
    ArgumentNullException.ThrowIfNull(terminal);

    Panel panel = new() { Content = content, Header = header, Border = border };
    WriteLinesWithColor(terminal, panel.Render(terminal.WindowWidth), foregroundColor, backgroundColor);
    return terminal;
  }

  /// <summary>
  /// Writes a panel configured via a builder action to the terminal.
  /// </summary>
  /// <param name="terminal">The terminal to write to.</param>
  /// <param name="configure">An action to configure the panel using a <see cref="PanelBuilder"/>.</param>
  /// <returns>The terminal instance for fluent chaining.</returns>
  /// <example>
  /// <code>
  /// terminal.WritePanel(panel => panel
  ///     .Header("Configuration")
  ///     .Content("Setting: value")
  ///     .Border(BorderStyle.Rounded)
  ///     .Padding(2, 1));
  /// </code>
  /// </example>
  public static ITerminal WritePanel(this ITerminal terminal, Action<PanelBuilder> configure)
  {
    ArgumentNullException.ThrowIfNull(terminal);
    ArgumentNullException.ThrowIfNull(configure);

    PanelBuilder panelBuilder = new();
    configure(panelBuilder);

    Panel panel = panelBuilder.Build();
    WritePanelInternal(terminal, panel);
    return terminal;
  }

  /// <summary>
  /// Writes a panel configured via a builder action to the terminal with optional colors.
  /// </summary>
  /// <param name="terminal">The terminal to write to.</param>
  /// <param name="configure">An action to configure the panel using a <see cref="PanelBuilder"/>.</param>
  /// <param name="foregroundColor">The foreground color to apply to panel content. Defaults to <c>null</c>.</param>
  /// <param name="backgroundColor">The background color to apply to panel content. Defaults to <c>null</c>.</param>
  /// <returns>The terminal instance for fluent chaining.</returns>
  public static ITerminal WritePanel(this ITerminal terminal, Action<PanelBuilder> configure, [TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")] ConsoleColor? foregroundColor = null, [TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")] ConsoleColor? backgroundColor = null)
  {
    ArgumentNullException.ThrowIfNull(terminal);
    ArgumentNullException.ThrowIfNull(configure);

    PanelBuilder panelBuilder = new();
    configure(panelBuilder);

    Panel panel = panelBuilder.Build();
    WriteLinesWithColor(terminal, panel.Render(terminal.WindowWidth), foregroundColor, backgroundColor);
    return terminal;
  }

  /// <summary>
  /// Writes a pre-configured <see cref="Panel"/> to the terminal.
  /// </summary>
  /// <param name="terminal">The terminal to write to.</param>
  /// <param name="panel">The panel to write.</param>
  /// <returns>The terminal instance for fluent chaining.</returns>
  public static ITerminal WritePanel(this ITerminal terminal, Panel panel)
  {
    ArgumentNullException.ThrowIfNull(terminal);
    ArgumentNullException.ThrowIfNull(panel);

    WritePanelInternal(terminal, panel);
    return terminal;
  }

  /// <summary>
  /// Writes a pre-configured <see cref="Panel"/> to the terminal with optional colors.
  /// </summary>
  /// <param name="terminal">The terminal to write to.</param>
  /// <param name="panel">The panel to write.</param>
  /// <param name="foregroundColor">The foreground color to apply to panel content. Defaults to <c>null</c>.</param>
  /// <param name="backgroundColor">The background color to apply to panel content. Defaults to <c>null</c>.</param>
  /// <returns>The terminal instance for fluent chaining.</returns>
  public static ITerminal WritePanel(this ITerminal terminal, Panel panel, [TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")] ConsoleColor? foregroundColor = null, [TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")] ConsoleColor? backgroundColor = null)
  {
    ArgumentNullException.ThrowIfNull(terminal);
    ArgumentNullException.ThrowIfNull(panel);

    WriteLinesWithColor(terminal, panel.Render(terminal.WindowWidth), foregroundColor, backgroundColor);
    return terminal;
  }

  private static void WritePanelInternal(ITerminal terminal, Panel panel)
  {
    string[] lines = panel.Render(terminal.WindowWidth);
    foreach (string line in lines)
    {
      _ = terminal.WriteLine(line);
    }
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
        // content) so the requested colors are not cancelled mid-line.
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
}
#endregion
