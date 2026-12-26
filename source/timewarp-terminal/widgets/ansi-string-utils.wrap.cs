#region Design
// Member documentation stays attached to its member inside this region.
namespace TimeWarp.Terminal;

#region Purpose
// Word wrap that carries SGR and OSC 8 state across lines.
#endregion

#region Design
// Same type as ansi-string-utils.cs. Wrap reads the private ANSI regex and hyperlink closer.
// SplitLines expands each tab to four spaces so width is independent of terminal tab stops.
// It is the one place that turns explicit newlines into lines. It normalizes \r\n and
// \r to \n and makes each line self-contained: SGR and OSC 8 state still open at a line end is
// closed there and replayed at the start of the next line, so a style never reaches the padding
// or border that follows. WrapLines is SplitLines followed by WrapText on each line. Table, Panel,
// and the layout text leaf share these two helpers.
#endregion

public static partial class AnsiStringUtils
{
  /// <summary>
  /// Wraps text at word boundaries to fit within a specified width, preserving ANSI escape codes.
  /// Visible characters separated only by ANSI codes (no whitespace) are treated as one word.
  /// </summary>
  /// <param name="text">The text to wrap, potentially containing ANSI escape codes.</param>
  /// <param name="maxWidth">The maximum visible width per line.</param>
  /// <returns>A list of wrapped lines with ANSI codes properly carried across line breaks.</returns>
  /// <remarks>
  /// A grapheme wider than <paramref name="maxWidth"/> is dropped (same as <see cref="TruncateVisible"/>),
  /// so every returned line's visible width is at most <paramref name="maxWidth"/>
  /// (after the existing maxWidth &lt; 1 → 1 clamp).
  /// </remarks>
  /// <example>
  /// <code>
  /// string longText = "This is a very long text that needs wrapping";
  /// var lines = AnsiStringUtils.WrapText(longText, 20);
  /// // Returns multiple lines, each with visible length &lt;= 20
  /// </code>
  /// </example>
  public static IReadOnlyList<string> WrapText(string? text, int maxWidth)
  {
    if (string.IsNullOrEmpty(text))
    {
      return [""];
    }

    if (maxWidth < 1)
    {
      maxWidth = 1;
    }

    List<string> result = [];

    // Tokenize into words: breakable whitespace in the visible text ends a word, embedded ANSI codes stay attached
    List<string> words = TokenizeWords(ParseTextSegments(text));

    // Track active state to carry across lines (SGR and hyperlink are independent channels)
    AnsiState ansiState = new();
    StringBuilder currentLineStringBuilder = new();
    int currentLineWidth = 0;

    foreach (string token in words)
    {
      int tokenWidth = GetVisibleLength(token);
      if (currentLineWidth + tokenWidth <= maxWidth)
      {
        AppendWord(currentLineStringBuilder, ansiState, token);
        currentLineWidth += tokenWidth;
        continue;
      }

      // Only the last character can be a separator. Keep it out of grapheme splitting.
      bool hasSeparator = IsBreakSpace(token[^1]);
      string word = hasSeparator ? token[..^1] : token;
      int wordWidth = hasSeparator ? GetVisibleLength(word) : tokenWidth;
      if (currentLineWidth > 0 && currentLineWidth + wordWidth > maxWidth)
      {
        StartNewLine(result, currentLineStringBuilder, ansiState);
        currentLineWidth = 0;
      }

      if (wordWidth <= maxWidth)
      {
        AppendWord(currentLineStringBuilder, ansiState, word);
        currentLineWidth += wordWidth;
      }
      else
      {
        currentLineWidth = BreakLongWord(word, maxWidth, result, currentLineStringBuilder, ansiState);
      }

      int separatorWidth = tokenWidth - wordWidth;
      if (hasSeparator && currentLineWidth > 0 && currentLineWidth + separatorWidth <= maxWidth)
      {
        _ = currentLineStringBuilder.Append(token[^1]);
        currentLineWidth += separatorWidth;
      }
    }

    // Add the last line if it has content
    if (currentLineStringBuilder.Length > 0)
    {
      result.Add(currentLineStringBuilder.ToString());
    }

    // Ensure we return at least one empty line
    if (result.Count == 0)
    {
      result.Add("");
    }

    return result;
  }

  /// <summary>
  /// Splits text on explicit line breaks, keeping ANSI styling self-contained on each line.
  /// </summary>
  /// <param name="text">The text to split, potentially containing ANSI escape codes and line breaks.</param>
  /// <returns>
  /// One entry per explicit line. <c>\r\n</c> and <c>\r</c> count as <c>\n</c>.
  /// Empty or <see langword="null"/> text returns one empty line.
  /// </returns>
  /// <remarks>
  /// SGR styling or an OSC 8 hyperlink still active at the end of a line is closed there and
  /// opened again at the start of the next line, so each line can be padded or bordered on its own.
  /// Each tab expands to four spaces.
  /// </remarks>
  /// <example>
  /// <code>
  /// IReadOnlyList&lt;string&gt; lines = AnsiStringUtils.SplitLines("\x1b[31mone\r\ntwo\x1b[0m");
  /// // lines[0] == "\x1b[31mone\x1b[0m", lines[1] == "\x1b[31mtwo\x1b[0m"
  /// </code>
  /// </example>
  public static IReadOnlyList<string> SplitLines(string? text)
  {
    if (string.IsNullOrEmpty(text))
    {
      return [""];
    }

    string[] rawLines = text
      .Replace("\t", "    ", StringComparison.Ordinal)
      .Replace("\r\n", "\n", StringComparison.Ordinal)
      .Replace('\r', '\n')
      .Split('\n');

    List<string> lines = [];
    AnsiState ansiState = new();
    StringBuilder lineStringBuilder = new();

    foreach (string rawLine in rawLines)
    {
      _ = lineStringBuilder.Clear();
      ansiState.AppendOpen(lineStringBuilder);
      AppendWord(lineStringBuilder, ansiState, rawLine);
      ansiState.AppendClose(lineStringBuilder);
      lines.Add(lineStringBuilder.ToString());
    }

    return lines;
  }

  /// <summary>
  /// Splits text on explicit line breaks with <see cref="SplitLines"/>, then wraps each line
  /// at word boundaries with <see cref="WrapText"/>.
  /// </summary>
  /// <param name="text">The text to wrap, potentially containing ANSI escape codes and line breaks.</param>
  /// <param name="maxWidth">The maximum visible width per line.</param>
  /// <returns>The wrapped lines, at least one.</returns>
  /// <example>
  /// <code>
  /// IReadOnlyList&lt;string&gt; lines = AnsiStringUtils.WrapLines("alpha beta\ngamma", 6);
  /// // ["alpha ", "beta", "gamma"]
  /// </code>
  /// </example>
  public static IReadOnlyList<string> WrapLines(string? text, int maxWidth)
  {
    List<string> lines = [];
    foreach (string line in SplitLines(text))
    {
      lines.AddRange(WrapText(line, maxWidth));
    }

    return lines;
  }

  /// <summary>
  /// Represents a segment of text (either ANSI code or visible text).
  /// </summary>
  private readonly struct TextSegment(string text, bool isAnsiCode)
  {
    public string Text { get; } = text;
    public bool IsAnsiCode { get; } = isAnsiCode;
  }

  /// <summary>
  /// Parses text into segments of ANSI codes and visible text.
  /// </summary>
  private static List<TextSegment> ParseTextSegments(string text)
  {
    List<TextSegment> segments = [];
    int lastEnd = 0;

    foreach (Match match in AnsiRegex().Matches(text))
    {
      // Add any text before this ANSI code
      if (match.Index > lastEnd)
      {
        segments.Add(new TextSegment(text[lastEnd..match.Index], isAnsiCode: false));
      }

      // Add the ANSI code
      segments.Add(new TextSegment(match.Value, isAnsiCode: true));
      lastEnd = match.Index + match.Length;
    }

    // Add any remaining text after the last ANSI code
    if (lastEnd < text.Length)
    {
      segments.Add(new TextSegment(text[lastEnd..], isAnsiCode: false));
    }

    return segments;
  }

  /// <summary>
  /// Splits parsed segments into word tokens. A word ends at each breakable whitespace character in the
  /// visible text (the whitespace is kept as the word's last character); ANSI codes never end a
  /// word, so visible characters separated only by ANSI codes stay in one token.
  /// </summary>
  private static List<string> TokenizeWords(List<TextSegment> segments)
  {
    List<string> words = [];
    StringBuilder stringBuilder = new();

    foreach (TextSegment textSegment in segments)
    {
      if (textSegment.IsAnsiCode)
      {
        _ = stringBuilder.Append(textSegment.Text);
        continue;
      }

      foreach (char c in textSegment.Text)
      {
        _ = stringBuilder.Append(c);

        if (IsBreakSpace(c))
        {
          // End of word (including trailing whitespace)
          words.Add(stringBuilder.ToString());
          _ = stringBuilder.Clear();
        }
      }
    }

    // Add remaining text
    if (stringBuilder.Length > 0)
    {
      words.Add(stringBuilder.ToString());
    }

    return words;
  }

  /// <summary>
  /// Appends a word to the current line and updates the active state from any ANSI codes it contains.
  /// </summary>
  private static void AppendWord(StringBuilder currentLineStringBuilder, AnsiState ansiState, string word)
  {
    _ = currentLineStringBuilder.Append(word);

    if (!word.Contains('\x1b', StringComparison.Ordinal))
    {
      return;
    }

    foreach (Match match in AnsiRegex().Matches(word))
    {
      ansiState.Apply(match.Value);
    }
  }

  /// <summary>
  /// Finishes the current line (closing any active SGR styling and hyperlink so state does not
  /// bleed past the break), adds it to the result, and seeds the new line with the active state.
  /// </summary>
  private static void StartNewLine(List<string> result, StringBuilder currentLineStringBuilder, AnsiState ansiState)
  {
    ansiState.AppendClose(currentLineStringBuilder);
    result.Add(currentLineStringBuilder.ToString());
    _ = currentLineStringBuilder.Clear();
    ansiState.AppendOpen(currentLineStringBuilder);
  }

  /// <summary>
  /// Breaks a word wider than <paramref name="maxWidth"/> across lines grapheme by grapheme,
  /// emitting embedded ANSI codes in place and keeping the carry state current.
  /// </summary>
  /// <remarks>
  /// A grapheme wider than <paramref name="maxWidth"/> is dropped (same as <see cref="TruncateVisible"/>).
  /// </remarks>
  private static int BreakLongWord
  (
    string word,
    int maxWidth,
    List<string> result,
    StringBuilder currentLineStringBuilder,
    AnsiState ansiState
  )
  {
    int currentLineWidth = 0;
    foreach (TextSegment textSegment in ParseTextSegments(word))
    {
      if (textSegment.IsAnsiCode)
      {
        _ = currentLineStringBuilder.Append(textSegment.Text);
        ansiState.Apply(textSegment.Text);
        continue;
      }

      TextElementEnumerator textElementEnumerator = StringInfo.GetTextElementEnumerator(textSegment.Text);
      while (textElementEnumerator.MoveNext())
      {
        string grapheme = textElementEnumerator.GetTextElement();

        int graphemeWidth = UnicodeWidth.GetTextWidth(grapheme);

        if (currentLineWidth + graphemeWidth > maxWidth && currentLineWidth > 0)
        {
          StartNewLine(result, currentLineStringBuilder, ansiState);
          currentLineWidth = 0;
        }

        if (graphemeWidth > maxWidth)
        {
          continue;
        }

        _ = currentLineStringBuilder.Append(grapheme);
        currentLineWidth += graphemeWidth;
      }
    }

    return currentLineWidth;
  }

  private static bool IsBreakSpace(char c) =>
    char.IsWhiteSpace(c) && c is not ('\u00A0' or '\u2007' or '\u202F');

  // Closing a line leaves both channels intact for replay on the next line.
  private sealed class AnsiState
  {
    private readonly StringBuilder SgrStringBuilder = new();
    private string? Hyperlink;

    public void Apply(string ansiCode)
    {
      if (ansiCode is "\x1b[0m" or "\x1b[m")
      {
        _ = SgrStringBuilder.Clear();
      }
      else if (ansiCode.StartsWith("\x1b]8;", StringComparison.Ordinal))
      {
        Hyperlink = ExtractHyperlinkUrl(ansiCode).Length == 0 ? null : ansiCode;
      }
      else if (ansiCode.StartsWith("\x1b[", StringComparison.Ordinal) && ansiCode.EndsWith('m', StringComparison.Ordinal))
      {
        _ = SgrStringBuilder.Append(ansiCode);
      }
    }

    public void AppendClose(StringBuilder stringBuilder)
    {
      if (Hyperlink is not null)
      {
        _ = stringBuilder.Append(HyperlinkClose);
      }

      if (SgrStringBuilder.Length > 0)
      {
        _ = stringBuilder.Append(AnsiColors.Reset);
      }
    }

    public void AppendOpen(StringBuilder stringBuilder)
    {
      _ = stringBuilder.Append(SgrStringBuilder).Append(Hyperlink);
    }
  }

  /// <summary>
  /// Extracts the URL from an OSC 8 hyperlink sequence (ESC ] 8 ; params ; URL, terminated by BEL or ST).
  /// </summary>
  private static string ExtractHyperlinkUrl(string ansiCode)
  {
    int terminatorLength = 0;

    if (ansiCode.EndsWith("\x1b\\", StringComparison.Ordinal))
    {
      terminatorLength = 2;
    }
    else if (ansiCode.EndsWith('\x07', StringComparison.Ordinal))
    {
      terminatorLength = 1;
    }

    // URL starts after the ';' that ends the params section ("\x1b]8;" is 4 characters)
    int separatorIndex = ansiCode.IndexOf(';', 4, StringComparison.Ordinal);

    if (separatorIndex < 0 || separatorIndex + 1 > ansiCode.Length - terminatorLength)
    {
      return string.Empty;
    }

    return ansiCode[(separatorIndex + 1)..^terminatorLength];
  }

}
#endregion
