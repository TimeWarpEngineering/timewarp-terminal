namespace TimeWarp.Terminal;

#region Purpose
// Colored writes and asynchronous error output on the Terminal facade.
#endregion

#region Design
// Same public type as terminal-static.cs. Color writes honor SupportsColor and, for stderr, !IsErrorRedirected.
#endregion

public static partial class Terminal
{
  /// <summary>
  /// Writes the specified string value to the standard output stream with the specified foreground color.
  /// </summary>
  /// <param name="message">The value to write. If null, an empty string is written without color codes.</param>
  /// <param name="foregroundColor">The foreground color to apply.</param>
  /// <example>
  /// <code>
  /// Terminal.Write("Error occurred!", ConsoleColor.Red);
  /// Terminal.Write("Success!", ConsoleColor.Green);
  /// </code>
  /// </example>
  /// <remarks>
  /// The color is applied only when the current instance's <see cref="ITerminal.SupportsColor"/>
  /// is <c>true</c>; otherwise the text is written plain (honoring NO_COLOR and redirected output).
  /// </remarks>
  public static void Write(string? message, [TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")] ConsoleColor foregroundColor)
  {
    ITerminal terminal = Instance;
    if (message is null || !terminal.SupportsColor)
    {
      _ = terminal.Write(message ?? string.Empty);
      return;
    }

    string coloredMessage = AnsiColors.GetForeground(foregroundColor) + message + AnsiColors.Reset;
    _ = terminal.Write(coloredMessage);
  }

  /// <summary>
  /// Writes the specified string value to the standard output stream with the specified
  /// foreground and background colors.
  /// </summary>
  /// <param name="message">The value to write. If null, an empty string is written without color codes.</param>
  /// <param name="foregroundColor">The foreground color to apply.</param>
  /// <param name="backgroundColor">The background color to apply.</param>
  /// <example>
  /// <code>
  /// Terminal.Write("Highlighted text", ConsoleColor.Black, ConsoleColor.Yellow);
  /// </code>
  /// </example>
  /// <remarks>
  /// The color is applied only when the current instance's <see cref="ITerminal.SupportsColor"/>
  /// is <c>true</c>; otherwise the text is written plain (honoring NO_COLOR and redirected output).
  /// </remarks>
  public static void Write(string? message, [TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")] ConsoleColor foregroundColor, [TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")] ConsoleColor backgroundColor)
  {
    ITerminal terminal = Instance;
    if (message is null || !terminal.SupportsColor)
    {
      _ = terminal.Write(message ?? string.Empty);
      return;
    }

    string coloredMessage = AnsiColors.GetForeground(foregroundColor) +
                            AnsiColors.GetBackground(backgroundColor) +
                            message +
                            AnsiColors.Reset;
    _ = terminal.Write(coloredMessage);
  }

  /// <summary>
  /// Writes the specified string value, followed by the current line terminator,
  /// to the standard output stream with the specified foreground color.
  /// </summary>
  /// <param name="message">The value to write. If null, only the line terminator is written (no color codes).</param>
  /// <param name="foregroundColor">The foreground color to apply.</param>
  /// <example>
  /// <code>
  /// Terminal.WriteLine("Error occurred!", ConsoleColor.Red);
  /// Terminal.WriteLine("Success!", ConsoleColor.Green);
  /// </code>
  /// </example>
  /// <remarks>
  /// The color is applied only when the current instance's <see cref="ITerminal.SupportsColor"/>
  /// is <c>true</c>; otherwise the text is written plain (honoring NO_COLOR and redirected output).
  /// </remarks>
  public static void WriteLine(string? message, [TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")] ConsoleColor foregroundColor)
  {
    ITerminal terminal = Instance;
    if (message is null || !terminal.SupportsColor)
    {
      _ = terminal.WriteLine(message);
      return;
    }

    string coloredMessage = AnsiColors.GetForeground(foregroundColor) + message + AnsiColors.Reset;
    _ = terminal.WriteLine(coloredMessage);
  }

  /// <summary>
  /// Writes the specified string value, followed by the current line terminator,
  /// to the standard output stream with the specified foreground and background colors.
  /// </summary>
  /// <param name="message">The value to write. If null, only the line terminator is written (no color codes).</param>
  /// <param name="foregroundColor">The foreground color to apply.</param>
  /// <param name="backgroundColor">The background color to apply.</param>
  /// <example>
  /// <code>
  /// Terminal.WriteLine("Highlighted text", ConsoleColor.Black, ConsoleColor.Yellow);
  /// </code>
  /// </example>
  /// <remarks>
  /// The color is applied only when the current instance's <see cref="ITerminal.SupportsColor"/>
  /// is <c>true</c>; otherwise the text is written plain (honoring NO_COLOR and redirected output).
  /// </remarks>
  public static void WriteLine(string? message, [TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")] ConsoleColor foregroundColor, [TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")] ConsoleColor backgroundColor)
  {
    ITerminal terminal = Instance;
    if (message is null || !terminal.SupportsColor)
    {
      _ = terminal.WriteLine(message);
      return;
    }

    string coloredMessage = AnsiColors.GetForeground(foregroundColor) +
                            AnsiColors.GetBackground(backgroundColor) +
                            message +
                            AnsiColors.Reset;
    _ = terminal.WriteLine(coloredMessage);
  }

  /// <summary>
  /// Asynchronously writes the specified string value, followed by the current line terminator,
  /// to the standard output stream.
  /// </summary>
  /// <param name="message">The value to write. If null, only the line terminator is written.</param>
  /// <returns>A task that represents the asynchronous write operation.</returns>
  public static Task WriteLineAsync(string? message = null) => Instance.WriteLineAsync(message);

  /// <summary>
  /// Writes the specified string value, followed by the current line terminator,
  /// to the standard error stream.
  /// </summary>
  /// <param name="message">The value to write. If null, only the line terminator is written.</param>
  public static void WriteErrorLine(string? message = null) => Instance.WriteErrorLine(message);

  /// <summary>
  /// Writes the specified string value, followed by the current line terminator,
  /// to the standard error stream with the specified foreground color.
  /// </summary>
  /// <param name="message">The value to write. If null, only the line terminator is written (no color codes).</param>
  /// <param name="foregroundColor">The foreground color to apply.</param>
  /// <example>
  /// <code>
  /// Terminal.WriteErrorLine("Error: File not found", ConsoleColor.Red);
  /// </code>
  /// </example>
  /// <remarks>
  /// The color is applied only when the current instance's <see cref="ITerminal.SupportsColor"/>
  /// is <c>true</c> and standard error is not redirected; otherwise the text is written plain
  /// (honoring NO_COLOR, redirected stdout, and redirected stderr).
  /// </remarks>
  public static void WriteErrorLine(string? message, [TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")] ConsoleColor foregroundColor)
  {
    ITerminal terminal = Instance;
    if (message is null || !terminal.SupportsColor || terminal.IsErrorRedirected)
    {
      _ = terminal.WriteErrorLine(message);
      return;
    }

    string coloredMessage = AnsiColors.GetForeground(foregroundColor) + message + AnsiColors.Reset;
    _ = terminal.WriteErrorLine(coloredMessage);
  }

  /// <summary>
  /// Writes the specified string value, followed by the current line terminator,
  /// to the standard error stream with the specified foreground and background colors.
  /// </summary>
  /// <param name="message">The value to write. If null, only the line terminator is written (no color codes).</param>
  /// <param name="foregroundColor">The foreground color to apply.</param>
  /// <param name="backgroundColor">The background color to apply.</param>
  /// <example>
  /// <code>
  /// Terminal.WriteErrorLine("Fatal error", ConsoleColor.White, ConsoleColor.Red);
  /// </code>
  /// </example>
  /// <remarks>
  /// The color is applied only when the current instance's <see cref="ITerminal.SupportsColor"/>
  /// is <c>true</c> and standard error is not redirected; otherwise the text is written plain
  /// (honoring NO_COLOR, redirected stdout, and redirected stderr).
  /// </remarks>
  public static void WriteErrorLine(string? message, [TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")] ConsoleColor foregroundColor, [TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")] ConsoleColor backgroundColor)
  {
    ITerminal terminal = Instance;
    if (message is null || !terminal.SupportsColor || terminal.IsErrorRedirected)
    {
      _ = terminal.WriteErrorLine(message);
      return;
    }

    string coloredMessage = AnsiColors.GetForeground(foregroundColor) +
                            AnsiColors.GetBackground(backgroundColor) +
                            message +
                            AnsiColors.Reset;
    _ = terminal.WriteErrorLine(coloredMessage);
  }

  /// <summary>
  /// Asynchronously writes the specified string value, followed by the current line terminator,
  /// to the standard error stream.
  /// </summary>
  /// <param name="message">The value to write. If null, only the line terminator is written.</param>
  /// <returns>A task that represents the asynchronous write operation.</returns>
  public static Task WriteErrorLineAsync(string? message = null) => Instance.WriteErrorLineAsync(message);
}
