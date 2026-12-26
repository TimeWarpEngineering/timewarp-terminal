namespace TimeWarp.Terminal;

#region Purpose
// Plain or styled text wraps at the assigned width without splitting a grapheme.
#endregion

internal sealed class TextWidget(string text) : IWidget
{
  public int MinWidth
  {
    get
    {
      int maxGrapheme = 1;
      ReadOnlySpan<char> remaining = AnsiStringUtils.StripAnsiCodes(text);
      while (!remaining.IsEmpty)
      {
        maxGrapheme = Math.Max(maxGrapheme, UnicodeWidth.GetGraphemeWidth(UnicodeWidth.ReadGrapheme(ref remaining)));
      }

      return maxGrapheme;
    }
  }

  public int NaturalWidth => Math.Max(1, AnsiStringUtils.SplitLines(text).Max(AnsiStringUtils.GetVisibleLength));

  public string[] RenderExact(int width)
  {
    ArgumentOutOfRangeException.ThrowIfLessThan(width, MinWidth);
    return [.. AnsiStringUtils.WrapLines(text, width).Select(line => AnsiStringUtils.PadRightVisible(line, width))];
  }
}
