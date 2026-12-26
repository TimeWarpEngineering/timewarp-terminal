#region Design
// Member documentation stays attached to its member inside this region.
namespace TimeWarp.Terminal;

#region Purpose
// Unicode box-drawing character lookup by BorderStyle.
#endregion

internal readonly record struct BorderGlyphs(
  char TopLeft,
  char TopRight,
  char BottomLeft,
  char BottomRight,
  char Horizontal,
  char Vertical,
  char TopT,
  char BottomT,
  char LeftT,
  char RightT,
  char Cross)
{
  internal static BorderGlyphs For(BorderStyle borderStyle)
  {
    switch (borderStyle)
    {
      case BorderStyle.None:
        return new(' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ');
      case BorderStyle.Rounded:
        return new('╭', '╮', '╰', '╯', '─', '│', '┬', '┴', '├', '┤', '┼');
      case BorderStyle.Square:
        return new('┌', '┐', '└', '┘', '─', '│', '┬', '┴', '├', '┤', '┼');
      case BorderStyle.Doubled:
        return new('╔', '╗', '╚', '╝', '═', '║', '╦', '╩', '╠', '╣', '╬');
      case BorderStyle.Heavy:
        return new('┏', '┓', '┗', '┛', '━', '┃', '┳', '┻', '┣', '┫', '╋');
    }

    throw new ArgumentOutOfRangeException(nameof(borderStyle), borderStyle, "Unknown border style.");
  }
}
#endregion
