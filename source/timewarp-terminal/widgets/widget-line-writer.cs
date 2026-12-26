namespace TimeWarp.Terminal;

#region Purpose
// Write rendered widget lines with one optional style for the whole widget.
#endregion

internal static class WidgetLineWriter
{
  internal static ITerminal WriteLines(
    ITerminal terminal,
    string[] lines,
    ConsoleColor? foregroundConsoleColor,
    ConsoleColor? backgroundConsoleColor)
  {
    bool useColor = (foregroundConsoleColor.HasValue || backgroundConsoleColor.HasValue) && terminal.SupportsColor;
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
