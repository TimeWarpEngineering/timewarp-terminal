#region Design
// Member documentation stays attached to its member inside this region.
namespace TimeWarp.Terminal;

#region Purpose
// Panel widget: renders content inside a bordered box with optional header, padding, and word wrap.
#endregion

#region Design
// Padding is clamped to >= 0 at render. The border takes zero or two cells. A borderless header
// occupies one left-aligned row above the vertical padding, clipped to the padded content area.
// Width floors at border cells + 2*padH + 1 so contentAreaWidth
// is naturally >= 1 and every rendered line shares the same visible width. Content newlines are
// split by AnsiStringUtils.SplitLines (CRLF and lone CR -> LF, styling closed per line) so a
// leftover CR cannot rewind the cursor over the left border. Every content row is rendered at
// exactly the content-area width so the right border always aligns: with WordWrap on, lines are
// wrapped by AnsiStringUtils.WrapLines; with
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
  /// Gets or sets the optional header displayed in the top border or above borderless content.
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
    bool hasBorder = Border != BorderStyle.None;
    int borderWidth = hasBorder ? 2 : 0;
    int width = Width ?? terminalWidth;
    int paddingHorizontal = Math.Max(0, PaddingHorizontal);
    int paddingVertical = Math.Max(0, PaddingVertical);

    // Floor at borders + horizontal padding + at least 1 content column
    width = Math.Max(width, borderWidth + (2 * paddingHorizontal) + 1);
    int contentAreaWidth = width - borderWidth - (2 * paddingHorizontal);
    string padding = new(' ', paddingHorizontal);
    string edge = hasBorder ? BoxChars.GetVertical(Border).ToString() : "";
    if (hasBorder && !string.IsNullOrEmpty(BorderColor))
    {
      edge = BorderColor + edge + AnsiColors.Reset;
    }

    string RenderRow(string content)
    {
      string truncated = AnsiStringUtils.TruncateVisible(content, contentAreaWidth);
      string padded = AnsiStringUtils.PadRightVisible(truncated, contentAreaWidth);
      return $"{edge}{padding}{padded}{padding}{edge}";
    }

    // Split content into lines and optionally wrap
    IReadOnlyList<string> contentLines = string.IsNullOrEmpty(Content)
      ? []
      : WordWrap
        ? AnsiStringUtils.WrapLines(Content, contentAreaWidth)
        : AnsiStringUtils.SplitLines(Content);

    List<string> result = [];

    string header = AnsiStringUtils.SingleLine(Header ?? "");
    if (hasBorder)
    {
      result.Add(RenderTopBorder(width, header));
    }
    else if (header.Length > 0)
    {
      result.Add(RenderRow(header));
    }

    IEnumerable<string> paddingRows = paddingVertical > 0
      ? Enumerable.Repeat(RenderRow(""), paddingVertical)
      : [];
    result.AddRange(paddingRows);
    foreach (string line in contentLines.DefaultIfEmpty(""))
    {
      result.Add(RenderRow(line));
    }

    result.AddRange(paddingRows);
    if (hasBorder)
    {
      result.Add(RenderBottomBorder(width));
    }

    return [.. result];
  }

  private string RenderTopBorder(int width, string header)
  {
    char topLeft = BoxChars.GetTopLeft(Border);
    char topRight = BoxChars.GetTopRight(Border);
    char horizontal = BoxChars.GetHorizontal(Border);
    string colorStart = !string.IsNullOrEmpty(BorderColor) ? BorderColor : "";
    string colorEnd = !string.IsNullOrEmpty(BorderColor) ? AnsiColors.Reset : "";

    if (header.Length == 0)
    {
      // Simple top border without header
      string line = new(horizontal, width - 2);
      return $"{colorStart}{topLeft}{line}{topRight}{colorEnd}";
    }

    // Top border with header
    int headerVisibleLength = AnsiStringUtils.GetVisibleLength(header);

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

    return $"{colorStart}{topLeft}{horizontal}{colorEnd} {header} {colorStart}{rightDashes}{horizontal}{topRight}{colorEnd}";
  }

  private string RenderBottomBorder(int width)
  {
    char bottomLeft = BoxChars.GetBottomLeft(Border);
    char bottomRight = BoxChars.GetBottomRight(Border);
    char horizontal = BoxChars.GetHorizontal(Border);
    string colorStart = !string.IsNullOrEmpty(BorderColor) ? BorderColor : "";
    string colorEnd = !string.IsNullOrEmpty(BorderColor) ? AnsiColors.Reset : "";

    string line = new(horizontal, width - 2);
    return $"{colorStart}{bottomLeft}{line}{bottomRight}{colorEnd}";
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
public sealed class PanelBuilder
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
