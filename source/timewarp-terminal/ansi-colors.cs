#region Design
// Member documentation stays attached to its member inside this region.
namespace TimeWarp.Terminal;

#region Purpose
// ANSI escape code constants and ConsoleColor-to-SGR conversion for colored terminal output.
#endregion

#region Design
// ConsoleColor mapping follows the standard Windows-console-to-ANSI convention: Dark* colors map
// to the dim SGR range 30-37 (backgrounds 40-47) and the normal colors map to the bright range
// 90-97 (backgrounds 100-107). The two grays cross over: DarkGray is bright black (90/100) and
// Gray is dim white (37/47), matching how conhost renders them.
// RELEASE NOTE (1.0): GetForeground/GetBackground previously collapsed dark and normal colors to
// the same dim SGR code (e.g. Red and DarkRed both emitted 31). Output now uses the standard
// mapping above, so normal colors render bright — a visible-output change.
#endregion

/// <summary>
/// ANSI escape codes for colored terminal output.
/// </summary>
public static class AnsiColors
{
  /// <summary>
  /// Resets all ANSI formatting.
  /// </summary>
  public const string Reset = "\x1b[0m";

  // Basic colors
  public const string Black = "\x1b[30m";
  public const string Red = "\x1b[31m";
  public const string Green = "\x1b[32m";
  public const string Yellow = "\x1b[33m";
  public const string Blue = "\x1b[34m";
  public const string Magenta = "\x1b[35m";
  public const string Cyan = "\x1b[36m";
  public const string White = "\x1b[37m";
  public const string Gray = "\x1b[90m";

  // Bright colors
  public const string BrightRed = "\x1b[91m";
  public const string BrightGreen = "\x1b[92m";
  public const string BrightYellow = "\x1b[93m";
  public const string BrightBlue = "\x1b[94m";
  public const string BrightMagenta = "\x1b[95m";
  public const string BrightCyan = "\x1b[96m";
  public const string BrightWhite = "\x1b[97m";

  // Background colors (using standard 8-bit background codes)
  public const string BgBlack = "\x1b[40m";
  public const string BgRed = "\x1b[41m";
  public const string BgGreen = "\x1b[42m";
  public const string BgYellow = "\x1b[43m";
  public const string BgBlue = "\x1b[44m";
  public const string BgMagenta = "\x1b[45m";
  public const string BgCyan = "\x1b[46m";
  public const string BgWhite = "\x1b[47m";

  // Bright background colors
  public const string BgBrightBlack = "\x1b[100m";
  public const string BgBrightRed = "\x1b[101m";
  public const string BgBrightGreen = "\x1b[102m";
  public const string BgBrightYellow = "\x1b[103m";
  public const string BgBrightBlue = "\x1b[104m";
  public const string BgBrightMagenta = "\x1b[105m";
  public const string BgBrightCyan = "\x1b[106m";
  public const string BgBrightWhite = "\x1b[107m";

  // Text formatting
  public const string Bold = "\x1b[1m";
  public const string Dim = "\x1b[2m";
  public const string Italic = "\x1b[3m";
  public const string Underline = "\x1b[4m";
  public const string Blink = "\x1b[5m";
  public const string Reverse = "\x1b[7m";
  public const string Hidden = "\x1b[8m";
  public const string Strikethrough = "\x1b[9m";

  /// <summary>
  /// Converts a <see cref="ConsoleColor"/> to its corresponding ANSI foreground code.
  /// Dark colors map to the dim SGR range (30-37) and normal colors map to the bright
  /// range (90-97); <see cref="ConsoleColor.Gray"/> is dim white (37) and
  /// <see cref="ConsoleColor.DarkGray"/> is bright black (90).
  /// </summary>
  /// <param name="color">The ConsoleColor to convert.</param>
  /// <returns>The ANSI escape code for the specified foreground color.</returns>
  public static string GetForeground([TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")] ConsoleColor color) => color switch
  {
    ConsoleColor.Black => Black,
    ConsoleColor.DarkRed => Red,
    ConsoleColor.DarkGreen => Green,
    ConsoleColor.DarkYellow => Yellow,
    ConsoleColor.DarkBlue => Blue,
    ConsoleColor.DarkMagenta => Magenta,
    ConsoleColor.DarkCyan => Cyan,
    ConsoleColor.Gray => White,
    ConsoleColor.DarkGray => Gray,
    ConsoleColor.Red => BrightRed,
    ConsoleColor.Green => BrightGreen,
    ConsoleColor.Yellow => BrightYellow,
    ConsoleColor.Blue => BrightBlue,
    ConsoleColor.Magenta => BrightMagenta,
    ConsoleColor.Cyan => BrightCyan,
    ConsoleColor.White => BrightWhite,
    _ => BrightWhite
  };

  /// <summary>
  /// Converts a <see cref="ConsoleColor"/> to its corresponding ANSI background code.
  /// Dark colors map to the dim SGR range 40-47 and normal colors map to the bright
  /// range 100-107. <see cref="ConsoleColor.Gray"/> is dim white, code 47, and
  /// <see cref="ConsoleColor.DarkGray"/> is bright black, code 100.
  /// </summary>
  /// <param name="color">The ConsoleColor to convert.</param>
  /// <returns>The ANSI escape code for the specified background color.</returns>
  public static string GetBackground([TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")] ConsoleColor color) => color switch
  {
    ConsoleColor.Black => BgBlack,
    ConsoleColor.DarkRed => BgRed,
    ConsoleColor.DarkGreen => BgGreen,
    ConsoleColor.DarkYellow => BgYellow,
    ConsoleColor.DarkBlue => BgBlue,
    ConsoleColor.DarkMagenta => BgMagenta,
    ConsoleColor.DarkCyan => BgCyan,
    ConsoleColor.Gray => BgWhite,
    ConsoleColor.DarkGray => BgBrightBlack,
    ConsoleColor.Red => BgBrightRed,
    ConsoleColor.Green => BgBrightGreen,
    ConsoleColor.Yellow => BgBrightYellow,
    ConsoleColor.Blue => BgBrightBlue,
    ConsoleColor.Magenta => BgBrightMagenta,
    ConsoleColor.Cyan => BgBrightCyan,
    ConsoleColor.White => BgBrightWhite,
    _ => BgBrightWhite
  };
}
#endregion
