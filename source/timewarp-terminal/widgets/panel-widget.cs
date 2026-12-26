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
public sealed record Panel : IWidget
{
  internal Panel() { }
  /// <summary>
  /// Gets or initializes the optional header displayed in the top border or above borderless content.
  /// Can include ANSI color codes.
  /// </summary>
  public string? Header { get; init; }

  /// <summary>
  /// Gets or initializes the content to display inside the panel.
  /// Can be multi-line (use \n) and can include ANSI color codes.
  /// </summary>
  public string? Content { get; init; }

  /// <summary>
  /// Gets or initializes the border style for the panel.
  /// Defaults to <see cref="BorderStyle.Rounded"/>.
  /// </summary>
  [TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")]
  public BorderStyle Border { get; init; } = BorderStyle.Rounded;

  /// <summary>
  /// Gets or initializes the ANSI color code for the border.
  /// Defaults to no color (uses terminal default).
  /// </summary>
  public string? BorderColor { get; init; }

  /// <summary>
  /// Gets or initializes the horizontal padding (left and right) inside the panel.
  /// Defaults to 1.
  /// </summary>
  public int PaddingHorizontal { get; init; } = 1;

  /// <summary>
  /// Gets or initializes the vertical padding (top and bottom) inside the panel.
  /// Defaults to 0.
  /// </summary>
  public int PaddingVertical { get; init; }

  /// <summary>
  /// Gets or initializes the fixed width of the panel.
  /// If null, uses the terminal width.
  /// </summary>
  public int? Width { get; init; }

  /// <summary>
  /// Gets or initializes whether to wrap long text at word boundaries to fit within the panel width.
  /// Defaults to true.
  /// </summary>
  public bool WordWrap { get; init; } = true;

  /// <inheritdoc/>
  public int MinWidth => (Border == BorderStyle.None ? 0 : 2) + (2 * Math.Max(0, PaddingHorizontal)) + 1;

  /// <inheritdoc/>
  public int NaturalWidth
  {
    get
    {
      if (Width is int preferred)
      {
        return Math.Max(MinWidth, preferred);
      }

      int content = AnsiStringUtils.SplitLines(Content).Max(AnsiStringUtils.GetVisibleLength);
      int header = AnsiStringUtils.GetVisibleLength(AnsiStringUtils.SingleLine(Header ?? ""));
      int body = MinWidth - 1 + Math.Max(1, content);
      return header == 0 ? body : Math.Max(body, header + (Border == BorderStyle.None ? MinWidth - 1 : 6));
    }
  }

  /// <summary>
  /// Renders the panel to an array of strings (one per line).
  /// </summary>
  /// <param name="terminalWidth">The terminal width to use if <see cref="Width"/> is not set.</param>
  /// <returns>The rendered panel lines.</returns>
  public string[] Render(int terminalWidth = 80) => RenderExact(Math.Max(MinWidth, Width ?? terminalWidth));

  /// <inheritdoc/>
  public string[] RenderExact(int width)
  {
    ArgumentOutOfRangeException.ThrowIfLessThan(width, MinWidth);
    bool hasBorder = Border != BorderStyle.None;
    int borderWidth = hasBorder ? 2 : 0;
    int paddingHorizontal = Math.Max(0, PaddingHorizontal);
    int paddingVertical = Math.Max(0, PaddingVertical);

    int contentAreaWidth = width - borderWidth - (2 * paddingHorizontal);
    string padding = new(' ', paddingHorizontal);
    BorderGlyphs borderGlyphs = BorderGlyphs.For(Border);
    string edge = hasBorder ? borderGlyphs.Vertical.ToString() : "";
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
      result.Add(RenderTopBorder(width, header, borderGlyphs));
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
      result.Add(RenderBottomBorder(width, borderGlyphs));
    }

    return [.. result];
  }

  private string RenderTopBorder(int width, string header, BorderGlyphs borderGlyphs)
  {
    string colorStart = !string.IsNullOrEmpty(BorderColor) ? BorderColor : "";
    string colorEnd = !string.IsNullOrEmpty(BorderColor) ? AnsiColors.Reset : "";

    if (header.Length == 0)
    {
      // Simple top border without header
      string line = new(borderGlyphs.Horizontal, width - 2);
      return $"{colorStart}{borderGlyphs.TopLeft}{line}{borderGlyphs.TopRight}{colorEnd}";
    }

    // Top border with header
    int headerVisibleLength = AnsiStringUtils.GetVisibleLength(header);

    // Format: ╭─ Header ─────────────╮
    // Need: corner + dash + space + header + space + dashes + corner
    int minimumWidth = headerVisibleLength + 6; // 2 corners + 2 dashes + 2 spaces

    if (width < minimumWidth)
    {
      // Not enough space, just render simple border
      string line = new(borderGlyphs.Horizontal, width - 2);
      return $"{colorStart}{borderGlyphs.TopLeft}{line}{borderGlyphs.TopRight}{colorEnd}";
    }

    // Calculate remaining space for dashes after header
    int remainingForDashes = width - 2 - 4 - headerVisibleLength; // -2 corners, -4 for "─ " and " ─"
    string rightDashes = new(borderGlyphs.Horizontal, remainingForDashes);

    return $"{colorStart}{borderGlyphs.TopLeft}{borderGlyphs.Horizontal}{colorEnd} {header} {colorStart}{rightDashes}{borderGlyphs.Horizontal}{borderGlyphs.TopRight}{colorEnd}";
  }

  private string RenderBottomBorder(int width, BorderGlyphs borderGlyphs)
  {
    string colorStart = !string.IsNullOrEmpty(BorderColor) ? BorderColor : "";
    string colorEnd = !string.IsNullOrEmpty(BorderColor) ? AnsiColors.Reset : "";

    string line = new(borderGlyphs.Horizontal, width - 2);
    return $"{colorStart}{borderGlyphs.BottomLeft}{line}{borderGlyphs.BottomRight}{colorEnd}";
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
  private Panel Panel = new();

  /// <summary>
  /// Sets the header for the panel.
  /// </summary>
  /// <param name="header">The header to display in the top border.</param>
  /// <returns>This builder for method chaining.</returns>
  public PanelBuilder Header(string header)
  {
    Panel = Panel with { Header = header };
    return this;
  }

  /// <summary>
  /// Sets the content for the panel.
  /// </summary>
  /// <param name="content">The content to display inside the panel.</param>
  /// <returns>This builder for method chaining.</returns>
  public PanelBuilder Content(string? content)
  {
    Panel = Panel with { Content = content };
    return this;
  }

  /// <summary>
  /// Sets the border style for the panel.
  /// </summary>
  /// <param name="style">The border style to use.</param>
  /// <returns>This builder for method chaining.</returns>
  public PanelBuilder Border([TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")] BorderStyle style)
  {
    Panel = Panel with { Border = style };
    return this;
  }

  /// <summary>
  /// Sets the border color for the panel.
  /// </summary>
  /// <param name="color">The ANSI color code to use.</param>
  /// <returns>This builder for method chaining.</returns>
  public PanelBuilder BorderColor(string color)
  {
    Panel = Panel with { BorderColor = color };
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
    Panel = Panel with
    {
      PaddingHorizontal = Math.Max(0, horizontal),
      PaddingVertical = Math.Max(0, vertical)
    };
    return this;
  }

  /// <summary>
  /// Sets the horizontal padding for the panel.
  /// </summary>
  /// <param name="padding">The horizontal padding (left and right).</param>
  /// <returns>This builder for method chaining.</returns>
  public PanelBuilder PaddingHorizontal(int padding)
  {
    Panel = Panel with { PaddingHorizontal = Math.Max(0, padding) };
    return this;
  }

  /// <summary>
  /// Sets the vertical padding for the panel.
  /// </summary>
  /// <param name="padding">The vertical padding (top and bottom).</param>
  /// <returns>This builder for method chaining.</returns>
  public PanelBuilder PaddingVertical(int padding)
  {
    Panel = Panel with { PaddingVertical = Math.Max(0, padding) };
    return this;
  }

  /// <summary>
  /// Sets a fixed width for the panel.
  /// </summary>
  /// <param name="width">The width in characters.</param>
  /// <returns>This builder for method chaining.</returns>
  public PanelBuilder Width(int width)
  {
    Panel = Panel with { Width = width };
    return this;
  }

  /// <summary>
  /// Sets whether to wrap long text at word boundaries.
  /// </summary>
  /// <param name="wrap">True to enable word wrapping, false to disable.</param>
  /// <returns>This builder for method chaining.</returns>
  public PanelBuilder WordWrap(bool wrap)
  {
    Panel = Panel with { WordWrap = wrap };
    return this;
  }

  /// <summary>
  /// Returns the current immutable <see cref="Panel"/> snapshot.
  /// Builder changes create a new snapshot and leave earlier ones unchanged.
  /// </summary>
  /// <returns>The configured panel.</returns>
  public Panel Build() => Panel;
}
