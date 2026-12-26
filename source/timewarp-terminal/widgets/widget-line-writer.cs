namespace TimeWarp.Terminal;

#region Purpose
// Write rendered widget lines with one optional style for the whole widget.
#endregion

#region Design
// Render keeps embedded styles for callers. When SupportsColor is false, strip ANSI
// from each line at write time, including colors supplied in headers and cells.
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
      foreach (string line in lines)
      {
        _ = terminal.WriteLine(AnsiStringUtils.StripAnsiCodes(line));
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
