namespace TimeWarp.Terminal;

#region Purpose
// ITerminal extension methods for writing flexbox layouts.
#endregion

/// <summary>
/// Extension methods for writing <see cref="Layout"/> trees to an <see cref="ITerminal"/>.
/// </summary>
public static class TerminalLayoutExtensions
{
  /// <summary>
  /// Builds and writes a layout configured via <paramref name="configure"/> using the terminal width.
  /// </summary>
  /// <param name="terminal">The terminal to write to.</param>
  /// <param name="configure">Configures the layout builder.</param>
  /// <returns>The terminal instance for fluent chaining.</returns>
  public static ITerminal WriteLayout(this ITerminal terminal, Action<LayoutBuilder> configure)
    => terminal.WriteLayout(configure, null, null);

  /// <summary>
  /// Builds and writes a layout with optional foreground/background colors when the terminal supports color.
  /// </summary>
  /// <param name="terminal">The terminal to write to.</param>
  /// <param name="configure">Configures the layout builder.</param>
  /// <param name="foregroundColor">Optional foreground color.</param>
  /// <param name="backgroundColor">Optional background color.</param>
  /// <returns>The terminal instance for fluent chaining.</returns>
  public static ITerminal WriteLayout(
    this ITerminal terminal,
    Action<LayoutBuilder> configure,
    [TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")] ConsoleColor? foregroundColor,
    [TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")] ConsoleColor? backgroundColor = null)
  {
    ArgumentNullException.ThrowIfNull(terminal);
    ArgumentNullException.ThrowIfNull(configure);

    LayoutBuilder layoutBuilder = new();
    configure(layoutBuilder);
    Layout layout = layoutBuilder.Build();
    return WidgetLineWriter.WriteLines(terminal, layout.Render(terminal.WindowWidth), foregroundColor, backgroundColor);
  }
}
