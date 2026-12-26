namespace TimeWarp.Terminal;

#region Purpose
// Composite laid-out leaf lines onto a full-width character-cell canvas.
#endregion

#region Design
// Never slice ANSI by cell index. Each output row gathers covering leaves sorted by X,
// PadRightVisible to the leaf width, and fills X-gaps with spaces. Overlapping boxes
// throw (tiling contract). Short widgets pad; tall widgets clip to the leaf box height.
#endregion

internal static class LayoutCanvas
{
  public static string[] Compose(IReadOnlyList<LaidOutLeaf> leaves, int width)
  {
    ArgumentNullException.ThrowIfNull(leaves);
    width = Math.Max(1, width);

    if (leaves.Count == 0)
    {
      return [];
    }

    int height = 0;
    foreach (LaidOutLeaf laidOutLeaf in leaves)
    {
      height = Math.Max(height, laidOutLeaf.Box.Y + laidOutLeaf.Box.Height);
    }

    string[] lines = new string[height];
    for (int y = 0; y < height; y++)
    {
      lines[y] = ComposeRow(leaves, y, width);
    }

    return lines;
  }

  private static string ComposeRow(IReadOnlyList<LaidOutLeaf> leaves, int y, int width)
  {
    List<LaidOutLeaf> covering = [];
    foreach (LaidOutLeaf laidOutLeaf in leaves)
    {
      if (y >= laidOutLeaf.Box.Y && y < laidOutLeaf.Box.Y + laidOutLeaf.Box.Height)
      {
        covering.Add(laidOutLeaf);
      }
    }

    covering.Sort(static (leftLaidOutLeaf, rightLaidOutLeaf) => leftLaidOutLeaf.Box.X.CompareTo(rightLaidOutLeaf.Box.X));

    StringBuilder stringBuilder = new();
    int cursor = 0;

    foreach (LaidOutLeaf laidOutLeaf in covering)
    {
      if (laidOutLeaf.Box.X > cursor)
      {
        _ = stringBuilder.Append(' ', laidOutLeaf.Box.X - cursor);
        cursor = laidOutLeaf.Box.X;
      }
      else if (laidOutLeaf.Box.X < cursor)
      {
        throw new InvalidOperationException(
          $"Layout leaf at X={laidOutLeaf.Box.X} overlaps previous content ending at cursor={cursor}.");
      }

      int lineIndex = y - laidOutLeaf.Box.Y;
      string content = lineIndex < laidOutLeaf.Lines.Length
        ? laidOutLeaf.Lines[lineIndex]
        : string.Empty;

      string padded = AnsiStringUtils.PadRightVisible(content, laidOutLeaf.Box.Width);
      _ = stringBuilder.Append(padded);
      cursor += laidOutLeaf.Box.Width;
    }

    if (cursor < width)
    {
      _ = stringBuilder.Append(' ', width - cursor);
    }

    return stringBuilder.ToString();
  }
}
