namespace TimeWarp.Terminal;

#region Purpose
// ANSI-aware string utilities: strip, measure, pad, center, and word-wrap text containing escape codes.
#endregion

#region Design
// AnsiRegex recognizes ESC-prefixed CSI with any valid final byte (so cursor
// movement, erase, and private modes are invisible to measurement), any OSC command terminated by
// BEL or ESC \ (terminator optional so truncated sequences still strip), and two-byte ESC sequences
// with final byte 0x40-0x5F excluding '[' and ']' which open CSI/OSC. [GeneratedRegex] keeps the
// library AOT-compatible (IsAotCompatible).
// WrapText tokenizes on breakable whitespace in visible text. U+00A0, U+2007 and U+202F never
// act as word breaks. A trailing separator is dropped if it would overflow the line.
// Embedded ANSI codes stay attached, so "un" + red("break") + "able" wraps as one word.
// Line-carry state has two independent channels: accumulated SGR codes (cleared by SGR reset) and
// the active OSC 8 hyperlink (cleared by an empty-URL OSC 8; NOT cleared by SGR reset). Only SGR
// and OSC 8 are re-emitted on wrapped lines; one-shot sequences (cursor movement, erase, titles)
// are never carried across line breaks.
// Truncation helpers reuse the same state channels: TakeVisibleFromStart keeps embedded codes in
// place and closes any open hyperlink/SGR at the cut so styling never bleeds into what follows
// (padding, borders, ellipsis); TakeVisibleFromEnd replays the state established by the discarded
// prefix (SGR then hyperlink) before the kept tail so a color opened before the cut still styles
// it. Both cut on grapheme boundaries and never split a wide (two-column) grapheme — a straddling
// grapheme is dropped, so the result may be one column short; callers pad to the exact width.
// Word wrap lives in ansi-string-utils.wrap.cs (same type).
#endregion

/// <summary>
/// Utility methods for working with strings containing ANSI escape codes.
/// </summary>
public static partial class AnsiStringUtils
{
  // Measure and render widget labels with the same single-line text.
  internal static string SingleLine(string text) => text.ReplaceLineEndings(" ");

  /// <summary>
  /// OSC 8 sequence that terminates the active hyperlink.
  /// </summary>
  private const string HyperlinkClose = "\x1b]8;;\x1b\\";

  /// <summary>
  /// Source-generated regex matching ANSI escape sequences:
  /// - CSI: ESC [ + parameter bytes (0x30-0x3F) + intermediate bytes (0x20-0x2F) + one final byte
  ///   (0x40-0x7E), e.g. \x1b[31m, \x1b[38;5;214m, \x1b[2K, \x1b[?25l, \x1b[2A
  /// - OSC: ESC ] + content terminated by BEL (\x07) or ST (ESC \); the terminator is optional so
  ///   truncated sequences still strip, e.g. \x1b]8;;URL\x1b\ hyperlinks, \x1b]0;title\x07
  /// - Two-byte ESC sequences: ESC + one final byte 0x40-0x5F excluding '[' and ']' (which open
  ///   CSI/OSC), e.g. \x1bD (index), \x1bM (reverse index), standalone ESC \ (ST)
  /// </summary>
  [GeneratedRegex(@"\x1b\[[0-\x3f]*[ -/]*[@-~]|\x1b\][^\x07\x1b]*(?:\x07|\x1b\\)?|\x1b[@-Z\\^_]")]
  private static partial Regex AnsiRegex();

  /// <summary>
  /// Removes supported CSI, OSC and two-byte ESC sequences from a string.
  /// </summary>
  /// <param name="text">The text potentially containing ANSI escape codes.</param>
  /// <returns>The text with supported escape sequences removed.</returns>
  /// <example>
  /// <code>
  /// string styled = "\x1b[31mError\x1b[0m";
  /// string plain = AnsiStringUtils.StripAnsiCodes(styled);
  /// // plain == "Error"
  /// </code>
  /// </example>
  public static string StripAnsiCodes(string? text)
  {
    if (string.IsNullOrEmpty(text))
    {
      return string.Empty;
    }

    return AnsiRegex().Replace(text, string.Empty);
  }

  internal static string StripSgrCodes(string text) =>
    AnsiRegex().Replace(text, static match =>
      match.ValueSpan[1] == '[' && match.ValueSpan[^1] == 'm' ? string.Empty : match.Value);

  /// <summary>
  /// Gets the visible length of a string, excluding ANSI escape codes.
  /// </summary>
  /// <param name="text">The text potentially containing ANSI escape codes.</param>
  /// <returns>The number of visible characters (excluding ANSI codes).</returns>
  /// <example>
  /// <code>
  /// string styled = "\x1b[31mError\x1b[0m";
  /// int length = AnsiStringUtils.GetVisibleLength(styled);
  /// // length == 5 (for "Error")
  /// </code>
  /// </example>
  public static int GetVisibleLength(string? text)
  {
    if (string.IsNullOrEmpty(text))
    {
      return 0;
    }

    return UnicodeWidth.GetTextWidth(StripAnsiCodes(text));
  }

  /// <summary>
  /// Pads a string to a specified length, accounting for ANSI codes.
  /// </summary>
  /// <param name="text">The text to pad.</param>
  /// <param name="totalWidth">The desired total visible width. Negative values are clamped to 0.</param>
  /// <param name="paddingChar">The character to use for padding (default is space).</param>
  /// <returns>
  /// The padded string with original ANSI codes preserved. Text already at or beyond
  /// <paramref name="totalWidth"/> is returned unchanged.
  /// </returns>
  public static string PadRightVisible(string? text, int totalWidth, char paddingChar = ' ')
  {
    if (totalWidth < 0)
    {
      totalWidth = 0;
    }

    if (string.IsNullOrEmpty(text))
    {
      return new string(paddingChar, totalWidth);
    }

    int visibleLength = GetVisibleLength(text);
    if (visibleLength >= totalWidth)
    {
      return text;
    }

    return text + new string(paddingChar, totalWidth - visibleLength);
  }

  /// <summary>
  /// Pads a string on the left to a specified length, accounting for ANSI codes.
  /// </summary>
  /// <param name="text">The text to pad.</param>
  /// <param name="totalWidth">The desired total visible width. Negative values are clamped to 0.</param>
  /// <param name="paddingChar">The character to use for padding (default is space).</param>
  /// <returns>
  /// The padded string with original ANSI codes preserved. Text already at or beyond
  /// <paramref name="totalWidth"/> is returned unchanged.
  /// </returns>
  public static string PadLeftVisible(string? text, int totalWidth, char paddingChar = ' ')
  {
    if (totalWidth < 0)
    {
      totalWidth = 0;
    }

    if (string.IsNullOrEmpty(text))
    {
      return new string(paddingChar, totalWidth);
    }

    int visibleLength = GetVisibleLength(text);
    if (visibleLength >= totalWidth)
    {
      return text;
    }

    return new string(paddingChar, totalWidth - visibleLength) + text;
  }

  /// <summary>
  /// Centers a string within a specified width, accounting for ANSI codes.
  /// </summary>
  /// <param name="text">The text to center.</param>
  /// <param name="totalWidth">The desired total visible width. Negative values are clamped to 0.</param>
  /// <param name="paddingChar">The character to use for padding (default is space).</param>
  /// <returns>
  /// The centered string with original ANSI codes preserved. Text already at or beyond
  /// <paramref name="totalWidth"/> is returned unchanged.
  /// </returns>
  public static string CenterVisible(string? text, int totalWidth, char paddingChar = ' ')
  {
    if (totalWidth < 0)
    {
      totalWidth = 0;
    }

    if (string.IsNullOrEmpty(text))
    {
      return new string(paddingChar, totalWidth);
    }

    int visibleLength = GetVisibleLength(text);
    if (visibleLength >= totalWidth)
    {
      return text;
    }

    int totalPadding = totalWidth - visibleLength;
    int leftPadding = totalPadding / 2;
    int rightPadding = totalPadding - leftPadding;

    return new string(paddingChar, leftPadding) + text + new string(paddingChar, rightPadding);
  }

  /// <summary>
  /// Truncates a string to a maximum visible width, preserving embedded ANSI escape codes.
  /// If the text already fits, it is returned unchanged. The cut is grapheme-aware and never
  /// splits a wide (two-column) grapheme: if the last column would split one, the cut happens
  /// before it and the result is one column short (callers pad to the exact width). If SGR
  /// styling or an OSC 8 hyperlink is active at the cut point, closing sequences are appended
  /// so styling does not bleed past the truncated text.
  /// </summary>
  /// <param name="text">The text to truncate, potentially containing ANSI escape codes.</param>
  /// <param name="maxWidth">The maximum visible width in terminal columns.</param>
  /// <returns>The text truncated to at most <paramref name="maxWidth"/> visible columns.</returns>
  public static string TruncateVisible(string? text, int maxWidth)
  {
    if (string.IsNullOrEmpty(text) || maxWidth <= 0)
    {
      return string.Empty;
    }

    if (GetVisibleLength(text) <= maxWidth)
    {
      return text;
    }

    return TakeVisibleFromStart(text, maxWidth);
  }

  private const string TruncationMarker = "…";
  internal static int TruncationMarkerWidth => GetVisibleLength(TruncationMarker);

  /// <summary>
  /// Fits text to a terminal column limit, placing a plain ellipsis at the start, middle
  /// or end when the text overflows. Wide graphemes are never split. Middle truncation
  /// gives the extra column to the start when the remaining width is odd.
  /// </summary>
  public static string TruncateWithEllipsis(string? text, int maxWidth, TruncateMode truncateMode)
  {
    if (string.IsNullOrEmpty(text) || maxWidth <= 0)
    {
      return string.Empty;
    }

    if (GetVisibleLength(text) <= maxWidth)
    {
      return text;
    }

    int keptWidth = maxWidth - TruncationMarkerWidth;
    if (keptWidth <= 0)
    {
      return keptWidth == 0 ? TruncationMarker : string.Empty;
    }

    if (truncateMode == TruncateMode.Start)
    {
      return TruncationMarker + TakeVisibleFromEnd(text, keptWidth);
    }

    if (truncateMode == TruncateMode.Middle)
    {
      int endWidth = keptWidth / 2;
      string end = endWidth > 0 ? TakeVisibleFromEnd(text, endWidth) : string.Empty;
      return TakeVisibleFromStart(text, keptWidth - endWidth) + TruncationMarker + end;
    }

    return TakeVisibleFromStart(text, keptWidth) + TruncationMarker;
  }

  /// <summary>
  /// Takes up to <paramref name="maxColumns"/> visible columns from the start of the text,
  /// keeping embedded ANSI codes in their original positions. Never splits a wide grapheme.
  /// If the text is cut while SGR styling or a hyperlink is active, closing sequences are
  /// appended so the style does not bleed past the kept portion.
  /// </summary>
  private static string TakeVisibleFromStart(string text, int maxColumns)
  {
    StringBuilder resultStringBuilder = new();
    AnsiState ansiState = new();
    int width = 0;
    bool cut = false;

    foreach (TextSegment textSegment in ParseTextSegments(text))
    {
      if (cut)
      {
        break;
      }

      if (textSegment.IsAnsiCode)
      {
        _ = resultStringBuilder.Append(textSegment.Text);
        ansiState.Apply(textSegment.Text);
        continue;
      }

      ReadOnlySpan<char> remaining = textSegment.Text.AsSpan();
      while (!remaining.IsEmpty)
      {
        ReadOnlySpan<char> grapheme = UnicodeWidth.ReadGrapheme(ref remaining);
        int graphemeWidth = UnicodeWidth.GetGraphemeWidth(grapheme);

        if (width + graphemeWidth > maxColumns)
        {
          cut = true;
          break;
        }

        _ = resultStringBuilder.Append(grapheme);
        width += graphemeWidth;
      }
    }

    if (cut)
    {
      ansiState.AppendClose(resultStringBuilder);
    }

    return resultStringBuilder.ToString();
  }

  /// <summary>
  /// Takes up to <paramref name="maxColumns"/> visible columns from the end of the text,
  /// keeping embedded ANSI codes in their original positions within the kept span. Never
  /// splits a wide grapheme. SGR styling and any hyperlink established by the discarded
  /// prefix are replayed before the kept tail so it renders with its original style.
  /// </summary>
  private static string TakeVisibleFromEnd(string text, int maxColumns)
  {
    List<TextSegment> segments = ParseTextSegments(text);

    int skipWidth = GetPrefixWidthToSkip(segments, maxColumns);
    if (skipWidth == 0)
    {
      return text;
    }

    // Fold discarded-prefix codes into carry state, emit the kept span verbatim
    StringBuilder keptStringBuilder = new();
    AnsiState ansiState = new();
    int accumulated = 0;

    foreach (TextSegment textSegment in segments)
    {
      if (textSegment.IsAnsiCode)
      {
        if (accumulated < skipWidth)
        {
          ansiState.Apply(textSegment.Text);
        }
        else
        {
          _ = keptStringBuilder.Append(textSegment.Text);
        }

        continue;
      }

      ReadOnlySpan<char> remaining = textSegment.Text.AsSpan();
      while (!remaining.IsEmpty)
      {
        ReadOnlySpan<char> grapheme = UnicodeWidth.ReadGrapheme(ref remaining);

        if (accumulated < skipWidth)
        {
          accumulated += UnicodeWidth.GetGraphemeWidth(grapheme);
        }
        else
        {
          _ = keptStringBuilder.Append(grapheme);
        }
      }
    }

    StringBuilder resultStringBuilder = new();
    ansiState.AppendOpen(resultStringBuilder);
    _ = resultStringBuilder.Append(keptStringBuilder);
    return resultStringBuilder.ToString();
  }

  private static int GetPrefixWidthToSkip(List<TextSegment> segments, int maxColumns)
  {
    List<int> graphemeWidths = [];
    int totalWidth = 0;

    foreach (TextSegment textSegment in segments)
    {
      if (textSegment.IsAnsiCode)
      {
        continue;
      }

      ReadOnlySpan<char> remaining = textSegment.Text.AsSpan();
      while (!remaining.IsEmpty)
      {
        ReadOnlySpan<char> grapheme = UnicodeWidth.ReadGrapheme(ref remaining);
        int graphemeWidth = UnicodeWidth.GetGraphemeWidth(grapheme);
        graphemeWidths.Add(graphemeWidth);
        totalWidth += graphemeWidth;
      }
    }

    if (totalWidth <= maxColumns)
    {
      return 0;
    }

    int keepWidth = 0;
    for (int i = graphemeWidths.Count - 1; i >= 0; i--)
    {
      if (keepWidth + graphemeWidths[i] > maxColumns)
      {
        break;
      }

      keepWidth += graphemeWidths[i];
    }

    return totalWidth - keepWidth;
  }
}
