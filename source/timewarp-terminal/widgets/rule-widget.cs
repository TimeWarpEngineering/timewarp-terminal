namespace TimeWarp.Terminal;

#region Purpose
// Horizontal rule widget and fluent builder for terminal divider lines.
#endregion

/// <summary>
/// Represents a horizontal rule (divider line) for terminal output.
/// Can optionally include a centered title.
/// </summary>
/// <example>
/// <code>
/// // Simple rule
/// terminal.WriteRule();
///
/// // Rule with title
/// terminal.WriteRule("Section");
///
/// // Rule with styling
/// terminal.WriteRule(r => r
///     .Title("Results")
///     .Style(LineStyle.Doubled)
///     .Color(AnsiColors.Cyan));
/// </code>
/// </example>
public sealed record Rule : IWidget
{
  internal Rule() { }
  /// <summary>
  /// Gets or initializes the optional title to display centered in the rule.
  /// Can include ANSI color codes.
  /// </summary>
  public string? Title { get; init; }

  /// <summary>
  /// Gets or initializes the line style for the rule.
  /// Defaults to <see cref="LineStyle.Thin"/>.
  /// </summary>
  [TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")]
  public LineStyle Style { get; init; } = LineStyle.Thin;

  /// <summary>
  /// Gets or initializes the ANSI color code for the rule line.
  /// Defaults to no color (uses terminal default).
  /// </summary>
  public string? Color { get; init; }

  /// <summary>
  /// Gets or initializes the width of the rule.
  /// If null, uses the terminal width.
  /// </summary>
  public int? Width { get; init; }

  /// <inheritdoc/>
  public int MinWidth => string.IsNullOrEmpty(Title) ? 1 : AnsiStringUtils.GetVisibleLength(AnsiStringUtils.SingleLine(Title)) + 4;

  /// <inheritdoc/>
  public int NaturalWidth => Math.Max(MinWidth, Width ?? 0);

  /// <inheritdoc/>
  public string[] RenderExact(int width)
  {
    ArgumentOutOfRangeException.ThrowIfLessThan(width, MinWidth);
    return [RenderLine(width)];
  }

  /// <summary>
  /// Renders the rule to a string.
  /// </summary>
  /// <param name="terminalWidth">The terminal width to use if <see cref="Width"/> is not set.</param>
  /// <returns>The rendered rule string.</returns>
  public string Render(int terminalWidth = 80)
    => RenderLine(Math.Max(0, Width ?? terminalWidth));

  private string RenderLine(int width)
  {
    char lineChar = LineChars.GetHorizontal(Style);
    bool hasColor = !string.IsNullOrEmpty(Color);

    if (string.IsNullOrEmpty(Title))
    {
      // Simple line without title
      string line = new(lineChar, width);
      return hasColor ? Color + line + AnsiColors.Reset : line;
    }

    // Line with centered title
    string title = AnsiStringUtils.SingleLine(Title);
    int titleVisibleLength = AnsiStringUtils.GetVisibleLength(title);

    // Need at least: 1 char + space + title + space + 1 char
    int minimumWidth = titleVisibleLength + 4;
    if (width < minimumWidth)
    {
      // Not enough space, just show the title
      return title;
    }

    // Calculate padding for centered title
    int availableForLines = width - titleVisibleLength - 2; // -2 for spaces around title
    int leftLineLength = availableForLines / 2;
    int rightLineLength = availableForLines - leftLineLength;

    string leftLine = new(lineChar, leftLineLength);
    string rightLine = new(lineChar, rightLineLength);

    // Only colorize the line characters, not the title (title may have its own colors)
    return hasColor
      ? $"{Color}{leftLine}{AnsiColors.Reset} {title} {Color}{rightLine}{AnsiColors.Reset}"
      : $"{leftLine} {title} {rightLine}";
  }
}

/// <summary>
/// Fluent builder for creating <see cref="Rule"/> instances.
/// </summary>
/// <example>
/// <code>
/// var rule = new RuleBuilder()
///     .Title("Configuration")
///     .Style(LineStyle.Doubled)
///     .Color(AnsiColors.Cyan)
///     .Build();
/// </code>
/// </example>
public sealed class RuleBuilder
{
  private Rule Rule = new();

  /// <summary>
  /// Sets the title for the rule.
  /// </summary>
  /// <param name="title">The title to display centered in the rule.</param>
  /// <returns>This builder for method chaining.</returns>
  public RuleBuilder Title(string title)
  {
    Rule = Rule with { Title = title };
    return this;
  }

  /// <summary>
  /// Sets the line style for the rule.
  /// </summary>
  /// <param name="style">The line style to use.</param>
  /// <returns>This builder for method chaining.</returns>
  public RuleBuilder Style([TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")] LineStyle style)
  {
    Rule = Rule with { Style = style };
    return this;
  }

  /// <summary>
  /// Sets the color for the rule line.
  /// </summary>
  /// <param name="color">The ANSI color code to use.</param>
  /// <returns>This builder for method chaining.</returns>
  public RuleBuilder Color(string color)
  {
    Rule = Rule with { Color = color };
    return this;
  }

  /// <summary>
  /// Sets a fixed width for the rule.
  /// </summary>
  /// <param name="width">The width in characters.</param>
  /// <returns>This builder for method chaining.</returns>
  public RuleBuilder Width(int width)
  {
    Rule = Rule with { Width = width };
    return this;
  }

  /// <summary>
  /// Returns the current immutable <see cref="Rule"/> snapshot.
  /// Builder changes create a new snapshot and leave earlier ones unchanged.
  /// </summary>
  /// <returns>The configured rule.</returns>
  public Rule Build() => Rule;
}
