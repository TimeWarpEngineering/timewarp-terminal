#region Design
// Member documentation stays attached to its member inside this region.
namespace TimeWarp.Terminal;

#region Purpose
// Line rendering for Table. Column widths are calculated in table-widget.widths.cs.
#endregion

#region Design
// A dropped or zero-width column is omitted from the header, every row, and the borders.
// The truncation marker is the single-cell ellipsis U+2026, held in TruncationMarker.
// Kept content is the column width minus that marker's measured width, so the arithmetic
// does not hardcode the marker as 1 or 3 columns. Middle mode gives the leftover column
// to the start half. A column narrower than the marker plus one content column renders
// the marker alone, clipped so the result is never wider than the column. The default
// minimum column width is that same floor.
#endregion

public sealed partial class Table
{
  private const string TruncationMarker = "…";

  private const int MinimumKeptContentColumns = 1;

  private static int TruncationMarkerWidth => AnsiStringUtils.GetVisibleLength(TruncationMarker);

  private static int DefaultMinColumnWidth => TruncationMarkerWidth + MinimumKeptContentColumns;

  private string[] RenderWithoutBorder(int[] columnWidths)
  {
    List<string> lines = [];

    // Render header row if enabled
    if (ShowHeaders)
    {
      lines.Add(RenderDataRow([.. ColumnsList.Select(c => c.Header)], columnWidths, isHeader: true));
    }

    // Render data rows
    foreach (string[] row in RowsList)
    {
      lines.Add(RenderDataRow(row, columnWidths, isHeader: false));
    }

    return [.. lines];
  }

  private string[] RenderWithBorder(int[] columnWidths)
  {
    List<string> lines = [];

    char horizontal = BoxChars.GetHorizontal(Border);
    char vertical = BoxChars.GetVertical(Border);
    char topLeft = BoxChars.GetTopLeft(Border);
    char topRight = BoxChars.GetTopRight(Border);
    char bottomLeft = BoxChars.GetBottomLeft(Border);
    char bottomRight = BoxChars.GetBottomRight(Border);
    char topT = BoxChars.GetTopT(Border);
    char bottomT = BoxChars.GetBottomT(Border);
    char leftT = BoxChars.GetLeftT(Border);
    char rightT = BoxChars.GetRightT(Border);
    char cross = BoxChars.GetCross(Border);

    // Top border
    lines.Add(RenderHorizontalBorder(columnWidths, horizontal, topLeft, topRight, topT));

    // Header row if enabled
    if (ShowHeaders)
    {
      lines.Add(RenderCellRow([.. ColumnsList.Select(c => c.Header)], columnWidths, vertical, isHeader: true));

      // Header separator
      lines.Add(RenderHorizontalBorder(columnWidths, horizontal, leftT, rightT, cross));
    }

    // Data rows
    for (int i = 0; i < RowsList.Count; i++)
    {
      lines.Add(RenderCellRow(RowsList[i], columnWidths, vertical, isHeader: false));

      // Row separator (except after last row)
      if (ShowRowSeparators && i < RowsList.Count - 1)
      {
        lines.Add(RenderHorizontalBorder(columnWidths, horizontal, leftT, rightT, cross));
      }
    }

    // Bottom border
    lines.Add(RenderHorizontalBorder(columnWidths, horizontal, bottomLeft, bottomRight, bottomT));

    return [.. lines];
  }

  private string RenderHorizontalBorder(int[] columnWidths, char horizontal, char left, char right, char junction)
  {
    string colorStart = !string.IsNullOrEmpty(BorderColor) ? BorderColor : "";
    string colorEnd = !string.IsNullOrEmpty(BorderColor) ? AnsiColors.Reset : "";

    StringBuilder stringBuilder = new();
    _ = stringBuilder.Append(colorStart);
    _ = stringBuilder.Append(left);

    for (int i = 0; i < columnWidths.Length; i++)
    {
      if (columnWidths[i] == 0)
      {
        continue;
      }

      // Each cell has padding (1 space on each side) plus content width
      _ = stringBuilder.Append(horizontal, columnWidths[i] + 2);

      if (i < columnWidths.Length - 1)
      {
        // Only add junction if the next non-zero column exists
        bool hasNextNonZero = false;
        for (int j = i + 1; j < columnWidths.Length; j++)
        {
          if (columnWidths[j] > 0) { hasNextNonZero = true; break; }
        }

        if (hasNextNonZero)
        {
          _ = stringBuilder.Append(junction);
        }
      }
    }

    _ = stringBuilder.Append(right);
    _ = stringBuilder.Append(colorEnd);

    return stringBuilder.ToString();
  }

  private string RenderCellRow(string[] cells, int[] columnWidths, char vertical, bool isHeader)
  {
    string colorStart = !string.IsNullOrEmpty(BorderColor) ? BorderColor : "";
    string colorEnd = !string.IsNullOrEmpty(BorderColor) ? AnsiColors.Reset : "";

    StringBuilder stringBuilder = new();
    _ = stringBuilder.Append(colorStart);
    _ = stringBuilder.Append(vertical);
    _ = stringBuilder.Append(colorEnd);

    for (int i = 0; i < columnWidths.Length; i++)
    {
      if (columnWidths[i] == 0)
      {
        continue;
      }

      string cellValue = i < cells.Length ? cells[i] ?? "" : "";
      TableColumn tableColumn = ColumnsList[i];

      // Apply header color if this is a header and the column has a header color
      if (isHeader && !string.IsNullOrEmpty(tableColumn.HeaderColor))
      {
        cellValue = tableColumn.HeaderColor + cellValue + AnsiColors.Reset;
      }

      // Truncate if necessary (preserving ANSI codes as much as possible)
      int visibleLength = AnsiStringUtils.GetVisibleLength(cellValue);
      if (visibleLength > columnWidths[i])
      {
        cellValue = TruncateWithEllipsis(cellValue, columnWidths[i], tableColumn.TruncateMode);
      }

      // Apply alignment
      string alignedCell = AlignCell(cellValue, columnWidths[i], tableColumn.Alignment);

      _ = stringBuilder.Append(' '); // Left padding
      _ = stringBuilder.Append(alignedCell);
      _ = stringBuilder.Append(' '); // Right padding
      _ = stringBuilder.Append(colorStart);
      _ = stringBuilder.Append(vertical);
      _ = stringBuilder.Append(colorEnd);
    }

    return stringBuilder.ToString();
  }

  private string RenderDataRow(string[] cells, int[] columnWidths, bool isHeader)
  {
    StringBuilder stringBuilder = new();

    bool wroteCell = false;
    for (int i = 0; i < columnWidths.Length; i++)
    {
      if (columnWidths[i] == 0)
      {
        continue;
      }

      string cellValue = i < cells.Length ? cells[i] ?? "" : "";
      TableColumn tableColumn = ColumnsList[i];

      // Apply header color if this is a header and the column has a header color
      if (isHeader && !string.IsNullOrEmpty(tableColumn.HeaderColor))
      {
        cellValue = tableColumn.HeaderColor + cellValue + AnsiColors.Reset;
      }

      // Truncate if necessary
      int visibleLength = AnsiStringUtils.GetVisibleLength(cellValue);
      if (visibleLength > columnWidths[i])
      {
        cellValue = TruncateWithEllipsis(cellValue, columnWidths[i], tableColumn.TruncateMode);
      }

      // Apply alignment
      string alignedCell = AlignCell(cellValue, columnWidths[i], tableColumn.Alignment);

      if (wroteCell)
      {
        _ = stringBuilder.Append("  "); // Column separator for borderless tables
      }

      _ = stringBuilder.Append(alignedCell);
      wroteCell = true;
    }

    return stringBuilder.ToString();
  }

  private static string AlignCell(string content, int width, Alignment alignment)
  {
    return alignment switch
    {
      Alignment.Left => AnsiStringUtils.PadRightVisible(content, width),
      Alignment.Right => AnsiStringUtils.PadLeftVisible(content, width),
      Alignment.Center => AnsiStringUtils.CenterVisible(content, width),
      _ => AnsiStringUtils.PadRightVisible(content, width)
    };
  }

  private static string TruncateWithEllipsis(string text, int maxWidth, TruncateMode truncateMode)
  {
    // Too narrow for one content column plus the marker: the marker alone, never wider than maxWidth.
    if (maxWidth < DefaultMinColumnWidth)
    {
      return maxWidth >= TruncationMarkerWidth ? TruncationMarker : string.Empty;
    }

    if (AnsiStringUtils.GetVisibleLength(text) <= maxWidth)
    {
      return text; // No truncation needed
    }

    int keptWidth = maxWidth - TruncationMarkerWidth;

    // ANSI codes in the kept visible span stay in place; the ellipsis is always plain:
    // TakeVisibleFromStart closes any style active at the cut, and TakeVisibleFromEnd replays
    // the style established by the discarded prefix so the kept tail keeps its color.
    return truncateMode switch
    {
      TruncateMode.Start => TruncationMarker + AnsiStringUtils.TakeVisibleFromEnd(text, keptWidth),
      TruncateMode.Middle => TruncateMiddle(text, maxWidth),
      TruncateMode.End => AnsiStringUtils.TakeVisibleFromStart(text, keptWidth) + TruncationMarker,
      _ => AnsiStringUtils.TakeVisibleFromStart(text, keptWidth) + TruncationMarker
    };
  }

  private static string TruncateMiddle(string text, int maxWidth)
  {
    int availableWidth = maxWidth - TruncationMarkerWidth;
    // The extra column goes to the start half.
    int startWidth = availableWidth / 2 + availableWidth % 2;
    int endWidth = availableWidth - startWidth;
    string end = endWidth > 0
      ? AnsiStringUtils.TakeVisibleFromEnd(text, endWidth)
      : string.Empty;

    return AnsiStringUtils.TakeVisibleFromStart(text, startWidth) + TruncationMarker + end;
  }

}
#endregion
