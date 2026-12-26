namespace TimeWarp.Terminal;

#region Purpose
// Write rendered widget lines with one optional style for the whole widget.
#endregion

#region Design
// Render keeps embedded styles for callers. When SupportsColor is false, strip SGR
// styles at write time, including colors in headers and cells. Preserve OSC 8 links
// when supported. If both capabilities are absent, strip all ANSI sequences.
#endregion

internal static class WidgetLineWriter
{
  internal static ITerminal WriteLines(
    ITerminal terminal,
    string[] lines,
    ConsoleColor? foregroundConsoleColor,
    ConsoleColor? backgroundConsoleColor)
  {
    if (!terminal.SupportsColor)
    {
      bool supportsHyperlinks = terminal.SupportsHyperlinks;
      foreach (string line in lines)
      {
        _ = terminal.WriteLine(supportsHyperlinks
          ? AnsiStringUtils.StripSgrCodes(line)
          : AnsiStringUtils.StripAnsiCodes(line));
      }

      return terminal;
    }

    bool useColor = foregroundConsoleColor.HasValue || backgroundConsoleColor.HasValue;
    string colorPrefix = useColor
      ? (foregroundConsoleColor.HasValue ? AnsiColors.GetForeground(foregroundConsoleColor.Value) : "") +
        (backgroundConsoleColor.HasValue ? AnsiColors.GetBackground(backgroundConsoleColor.Value) : "")
      : "";

    foreach (string line in lines)
    {
      _ = terminal.WriteLine(useColor ? line.WithStyle(colorPrefix) : line);
    }

    return terminal;
  }
}
