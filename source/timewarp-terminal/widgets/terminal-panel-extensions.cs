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
    => terminal.WritePanel(content, border, null, null);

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
    return terminal.WritePanel(panel, foregroundColor, backgroundColor);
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
    => terminal.WritePanel(content, header, border, null, null);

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
    return terminal.WritePanel(panel, foregroundColor, backgroundColor);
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
    => terminal.WritePanel(configure, null, null);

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

    return terminal.WritePanel(panelBuilder.Build(), foregroundColor, backgroundColor);
  }

  /// <summary>
  /// Writes a pre-configured <see cref="Panel"/> to the terminal.
  /// </summary>
  /// <param name="terminal">The terminal to write to.</param>
  /// <param name="panel">The panel to write.</param>
  /// <returns>The terminal instance for fluent chaining.</returns>
  public static ITerminal WritePanel(this ITerminal terminal, Panel panel)
    => terminal.WritePanel(panel, null, null);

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

    return WidgetLineWriter.WriteLines(terminal, panel.Render(terminal.WindowWidth), foregroundColor, backgroundColor);
  }
}
