#region Design
// Member documentation stays attached to its member inside this region.
namespace TimeWarp.Terminal;

#region Purpose
// Panel widget: renders content inside a bordered box with optional header, padding, and word wrap.
#endregion

#region Design
// Padding is clamped to >= 0 at render. Bordered width floors at 2 + 2*padH + 1 so contentAreaWidth
// is naturally >= 1 and every rendered line shares the same visible width. Content newlines are
// normalized (CRLF and lone CR -> LF) before split so a leftover CR cannot rewind the cursor over
// the left border. Every content row is rendered at exactly the content-area width so the right
// border always aligns: with WordWrap on, lines are wrapped by AnsiStringUtils.WrapText; with
// WordWrap off, over-long lines are truncated with AnsiStringUtils.TruncateVisible — a plain
// ANSI-aware, grapheme-aware cut (no ellipsis; the panel has no ellipsis convention) that appends
// a reset when styling is active at the cut so the border and padding are never styled. A wide
// grapheme straddling the last column is dropped and the shortfall is absorbed by PadRightVisible.
#endregion

/// <summary>
/// Represents a bordered box (panel) for terminal output.
/// Can optionally include a header in the top border.
/// </summary>
/// <example>
/// <code>
/// // Simple panel
/// terminal.WritePanel("Hello World");
///
/// // Panel with header
/// terminal.WritePanel(p => p
///     .Header("Notice")
///     .Content("Important information here")
///     .Border(BorderStyle.Rounded));
///
/// // Panel with styling and padding
/// terminal.WritePanel(p => p
///     .Header("Results".Cyan().Bold())
///     .Content("Line 1\nLine 2")
///     .Border(BorderStyle.Doubled)
///     .Padding(2, 1));
/// </code>
/// </example>
public sealed class Panel
{
  internal Panel() { }
  /// <summary>
  /// Gets or sets the optional header to display in the top border.
  /// Can include ANSI color codes.
  /// </summary>
  public string? Header { get; set; }

  /// <summary>
  /// Gets or sets the content to display inside the panel.
  /// Can be multi-line (use \n) and can include ANSI color codes.
  /// </summary>
  public string? Content { get; set; }

  /// <summary>
  /// Gets or sets the border style for the panel.
  /// Defaults to <see cref="BorderStyle.Rounded"/>.
  /// </summary>
  [TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")]
  public BorderStyle Border { get; set; } = BorderStyle.Rounded;

  /// <summary>
  /// Gets or sets the ANSI color code for the border.
  /// Defaults to no color (uses terminal default).
  /// </summary>
  public string? BorderColor { get; set; }

  /// <summary>
  /// Gets or sets the horizontal padding (left and right) inside the panel.
  /// Defaults to 1.
  /// </summary>
  public int PaddingHorizontal { get; set; } = 1;

  /// <summary>
  /// Gets or sets the vertical padding (top and bottom) inside the panel.
  /// Defaults to 0.
  /// </summary>
  public int PaddingVertical { get; set; }

  /// <summary>
  /// Gets or sets the fixed width of the panel.
  /// If null, uses the terminal width.
  /// </summary>
  public int? Width { get; set; }

  /// <summary>
  /// Gets or sets whether to wrap long text at word boundaries to fit within the panel width.
  /// Defaults to true.
  /// </summary>
  public bool WordWrap { get; set; } = true;

  /// <summary>
  /// Renders the panel to an array of strings (one per line).
  /// </summary>
  /// <param name="terminalWidth">The terminal width to use if <see cref="Width"/> is not set.</param>
  /// <returns>The rendered panel lines.</returns>
  public string[] Render(int terminalWidth = 80)
  {
    if (Border == BorderStyle.None)
    {
      return RenderWithoutBorder();
    }

    return RenderWithBorder(terminalWidth);
  }

  private string[] RenderWithoutBorder()
  {
    if (string.IsNullOrEmpty(Content))
    {
      return [];
    }

    return SplitContentLines(Content);
  }

  private string[] RenderWithBorder(int terminalWidth)
  {
    int width = Width ?? terminalWidth;
    int paddingHorizontal = Math.Max(0, PaddingHorizontal);
    int paddingVertical = Math.Max(0, PaddingVertical);

    // Floor at borders + horizontal padding + at least 1 content column
    width = Math.Max(width, 2 + (2 * paddingHorizontal) + 1);

    char topLeft = BoxChars.GetTopLeft(Border);
    char topRight = BoxChars.GetTopRight(Border);
    char bottomLeft = BoxChars.GetBottomLeft(Border);
    char bottomRight = BoxChars.GetBottomRight(Border);
    char horizontal = BoxChars.GetHorizontal(Border);
    char vertical = BoxChars.GetVertical(Border);

    // Content area width = total width - 2 borders - 2×horizontal padding
    int contentAreaWidth = width - 2 - (2 * paddingHorizontal);

    // Split content into lines and optionally wrap
    List<string> contentLines = [];
    if (!string.IsNullOrEmpty(Content))
    {
      string[] rawLines = SplitContentLines(Content);
      foreach (string rawLine in rawLines)
      {
        if (WordWrap)
        {
          // Wrap each line that exceeds the content area width
          contentLines.AddRange(AnsiStringUtils.WrapText(rawLine, contentAreaWidth));
        }
        else
        {
          contentLines.Add(rawLine);
        }
      }
    }

    List<string> result = [];

    // Render top border with optional header
    result.Add(RenderTopBorder(width, topLeft, topRight, horizontal));

    // Render vertical padding rows
    for (int i = 0; i < paddingVertical; i++)
    {
      result.Add(RenderEmptyContentRow(vertical, contentAreaWidth, paddingHorizontal));
    }

    // Render content rows
    foreach (string line in contentLines)
    {
      result.Add(RenderContentRow(line, vertical, contentAreaWidth, paddingHorizontal));
    }

    // Handle empty content
    if (contentLines.Count == 0)
    {
      result.Add(RenderEmptyContentRow(vertical, contentAreaWidth, paddingHorizontal));
    }

    // Render vertical padding rows
    for (int i = 0; i < paddingVertical; i++)
    {
      result.Add(RenderEmptyContentRow(vertical, contentAreaWidth, paddingHorizontal));
    }

    // Render bottom border
    result.Add(RenderBottomBorder(width, bottomLeft, bottomRight, horizontal));

    return [.. result];
  }

  private string RenderTopBorder(int width, char topLeft, char topRight, char horizontal)
  {
    string colorStart = !string.IsNullOrEmpty(BorderColor) ? BorderColor : "";
    string colorEnd = !string.IsNullOrEmpty(BorderColor) ? AnsiColors.Reset : "";

    if (string.IsNullOrEmpty(Header))
    {
      // Simple top border without header
      string line = new(horizontal, width - 2);
      return $"{colorStart}{topLeft}{line}{topRight}{colorEnd}";
    }

    // Top border with header
    int headerVisibleLength = AnsiStringUtils.GetVisibleLength(Header);

    // Format: ╭─ Header ─────────────╮
    // Need: corner + dash + space + header + space + dashes + corner
    int minimumWidth = headerVisibleLength + 6; // 2 corners + 2 dashes + 2 spaces

    if (width < minimumWidth)
    {
      // Not enough space, just render simple border
      string line = new(horizontal, width - 2);
      return $"{colorStart}{topLeft}{line}{topRight}{colorEnd}";
    }

    // Calculate remaining space for dashes after header
    int remainingForDashes = width - 2 - 4 - headerVisibleLength; // -2 corners, -4 for "─ " and " ─"
    string rightDashes = new(horizontal, remainingForDashes);

    return $"{colorStart}{topLeft}{horizontal}{colorEnd} {Header} {colorStart}{rightDashes}{horizontal}{topRight}{colorEnd}";
  }

  private string RenderBottomBorder(int width, char bottomLeft, char bottomRight, char horizontal)
  {
    string colorStart = !string.IsNullOrEmpty(BorderColor) ? BorderColor : "";
    string colorEnd = !string.IsNullOrEmpty(BorderColor) ? AnsiColors.Reset : "";

    string line = new(horizontal, width - 2);
    return $"{colorStart}{bottomLeft}{line}{bottomRight}{colorEnd}";
  }

  private string RenderContentRow(string content, char vertical, int contentAreaWidth, int paddingHorizontal)
  {
    string colorStart = !string.IsNullOrEmpty(BorderColor) ? BorderColor : "";
    string colorEnd = !string.IsNullOrEmpty(BorderColor) ? AnsiColors.Reset : "";

    string padding = new(' ', paddingHorizontal);

    // Truncate (ANSI-aware, grapheme-aware, no ellipsis) then pad to exactly the content area width
    string truncatedContent = AnsiStringUtils.TruncateVisible(content, contentAreaWidth);
    string paddedContent = AnsiStringUtils.PadRightVisible(truncatedContent, contentAreaWidth);

    return $"{colorStart}{vertical}{colorEnd}{padding}{paddedContent}{padding}{colorStart}{vertical}{colorEnd}";
  }

  private string RenderEmptyContentRow(char vertical, int contentAreaWidth, int paddingHorizontal)
  {
    return RenderContentRow("", vertical, contentAreaWidth, paddingHorizontal);
  }

  private static string[] SplitContentLines(string content)
  {
    return content
      .Replace("\r\n", "\n", StringComparison.Ordinal)
      .Replace('\r', '\n')
      .Split('\n');
  }
}

/// <summary>
/// Fluent builder for creating <see cref="Panel"/> instances.
/// </summary>
/// <example>
/// <code>
/// var panel = new PanelBuilder()
///     .Header("Notice")
///     .Content("Important information")
///     .Border(BorderStyle.Rounded)
///     .Padding(2, 1)
///     .Build();
/// </code>
/// </example>
public sealed class PanelBuilder : IBuilder<Panel>
{
  private readonly Panel Panel = new();

  /// <summary>
  /// Sets the header for the panel.
  /// </summary>
  /// <param name="header">The header to display in the top border.</param>
  /// <returns>This builder for method chaining.</returns>
  public PanelBuilder Header(string header)
  {
    Panel.Header = header;
    return this;
  }

  /// <summary>
  /// Sets the content for the panel.
  /// </summary>
  /// <param name="content">The content to display inside the panel.</param>
  /// <returns>This builder for method chaining.</returns>
  public PanelBuilder Content(string? content)
  {
    Panel.Content = content;
    return this;
  }

  /// <summary>
  /// Sets the border style for the panel.
  /// </summary>
  /// <param name="style">The border style to use.</param>
  /// <returns>This builder for method chaining.</returns>
  public PanelBuilder Border([TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")] BorderStyle style)
  {
    Panel.Border = style;
    return this;
  }

  /// <summary>
  /// Sets the border color for the panel.
  /// </summary>
  /// <param name="color">The ANSI color code to use.</param>
  /// <returns>This builder for method chaining.</returns>
  public PanelBuilder BorderColor(string color)
  {
    Panel.BorderColor = color;
    return this;
  }

  /// <summary>
  /// Sets both horizontal and vertical padding for the panel.
  /// </summary>
  /// <param name="horizontal">The horizontal padding (left and right).</param>
  /// <param name="vertical">The vertical padding (top and bottom).</param>
  /// <returns>This builder for method chaining.</returns>
  public PanelBuilder Padding(int horizontal, int vertical)
  {
    Panel.PaddingHorizontal = Math.Max(0, horizontal);
    Panel.PaddingVertical = Math.Max(0, vertical);
    return this;
  }

  /// <summary>
  /// Sets the horizontal padding for the panel.
  /// </summary>
  /// <param name="padding">The horizontal padding (left and right).</param>
  /// <returns>This builder for method chaining.</returns>
  public PanelBuilder PaddingHorizontal(int padding)
  {
    Panel.PaddingHorizontal = Math.Max(0, padding);
    return this;
  }

  /// <summary>
  /// Sets the vertical padding for the panel.
  /// </summary>
  /// <param name="padding">The vertical padding (top and bottom).</param>
  /// <returns>This builder for method chaining.</returns>
  public PanelBuilder PaddingVertical(int padding)
  {
    Panel.PaddingVertical = Math.Max(0, padding);
    return this;
  }

  /// <summary>
  /// Sets a fixed width for the panel.
  /// </summary>
  /// <param name="width">The width in characters.</param>
  /// <returns>This builder for method chaining.</returns>
  public PanelBuilder Width(int width)
  {
    Panel.Width = width;
    return this;
  }

  /// <summary>
  /// Sets whether to wrap long text at word boundaries.
  /// </summary>
  /// <param name="wrap">True to enable word wrapping, false to disable.</param>
  /// <returns>This builder for method chaining.</returns>
  public PanelBuilder WordWrap(bool wrap)
  {
    Panel.WordWrap = wrap;
    return this;
  }

  /// <summary>
  /// Builds a <see cref="Panel"/> snapshot of the current builder state.
  /// Each call returns an independent panel; mutating the builder afterwards
  /// does not affect previously built instances.
  /// </summary>
  /// <returns>The configured panel.</returns>
  public Panel Build()
  {
    return new Panel
    {
      Header = Panel.Header,
      Content = Panel.Content,
      Border = Panel.Border,
      BorderColor = Panel.BorderColor,
      PaddingHorizontal = Panel.PaddingHorizontal,
      PaddingVertical = Panel.PaddingVertical,
      Width = Panel.Width,
      WordWrap = Panel.WordWrap
    };
  }

  /// <summary>
  /// Builds a <see cref="Panel"/> snapshot of the current builder state.
  /// Explicit alternative to <see cref="Build"/>.
  /// </summary>
  /// <returns>The configured panel.</returns>
  public Panel ToPanel() => Build();
}
#endregion
