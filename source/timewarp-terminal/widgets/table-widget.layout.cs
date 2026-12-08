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
// A logical row is one or more physical lines. Each visible cell is formatted to a list of lines
// (FormatCell): headers are one truncated line; data cells split on explicit line breaks for every
// column, then wrap (WordWrap) or truncate each line with the column's TruncateMode. MaxLines keeps
// the first MaxLines - 1 lines and joins the rest into the last line, cut with a plain marker.
// The row is max(1, tallest cell) lines high and shorter cells are top-aligned with blank
// continuation lines. AnsiStringUtils.SplitLines closes styling at each line end, so SGR and
// OSC 8 never reach padding or borders. Row separators sit between logical rows only.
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
      lines.AddRange(RenderRow(HeaderCells(), columnWidths, vertical: null, isHeader: true));
    }

    // Render data rows
    foreach (string[] row in RowsList)
    {
      lines.AddRange(RenderRow(row, columnWidths, vertical: null, isHeader: false));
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
      lines.AddRange(RenderRow(HeaderCells(), columnWidths, vertical, isHeader: true));

      // Header separator
      lines.Add(RenderHorizontalBorder(columnWidths, horizontal, leftT, rightT, cross));
    }

    // Data rows. A separator goes between logical rows, never between the lines of one row.
    for (int i = 0; i < RowsList.Count; i++)
    {
      lines.AddRange(RenderRow(RowsList[i], columnWidths, vertical, isHeader: false));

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

  private string[] HeaderCells() => [.. ColumnsList.Select(HeaderText)];

  // A header is always one line, so line breaks inside it become spaces.
  private static string HeaderText(TableColumn tableColumn) => tableColumn.Header.ReplaceLineEndings(" ");

  // One logical row: every visible cell formatted to its lines, then rowHeight physical lines,
  // top-aligned. vertical is the border character, or null for a borderless table.
  private List<string> RenderRow(string[] cells, int[] columnWidths, char? vertical, bool isHeader)
  {
    List<string>[] cellLines = new List<string>[columnWidths.Length];
    int rowHeight = 1;
    for (int i = 0; i < columnWidths.Length; i++)
    {
      if (columnWidths[i] == 0)
      {
        cellLines[i] = [];
        continue;
      }

      string cellValue = i < cells.Length ? cells[i] ?? "" : "";
      cellLines[i] = FormatCell(cellValue, ColumnsList[i], columnWidths[i], isHeader);
      rowHeight = Math.Max(rowHeight, cellLines[i].Count);
    }

    List<string> lines = [];
    for (int lineIndex = 0; lineIndex < rowHeight; lineIndex++)
    {
      lines.Add(vertical is char border
        ? ComposeBorderedLine(cellLines, columnWidths, lineIndex, border)
        : ComposeBorderlessLine(cellLines, columnWidths, lineIndex));
    }

    return lines;
  }

  private string ComposeBorderedLine(List<string>[] cellLines, int[] columnWidths, int lineIndex, char vertical)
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

      _ = stringBuilder.Append(' '); // Left padding
      _ = stringBuilder.Append(CellLine(cellLines[i], columnWidths[i], ColumnsList[i].Alignment, lineIndex));
      _ = stringBuilder.Append(' '); // Right padding
      _ = stringBuilder.Append(colorStart);
      _ = stringBuilder.Append(vertical);
      _ = stringBuilder.Append(colorEnd);
    }

    return stringBuilder.ToString();
  }

  private string ComposeBorderlessLine(List<string>[] cellLines, int[] columnWidths, int lineIndex)
  {
    StringBuilder stringBuilder = new();

    bool wroteCell = false;
    for (int i = 0; i < columnWidths.Length; i++)
    {
      if (columnWidths[i] == 0)
      {
        continue;
      }

      if (wroteCell)
      {
        _ = stringBuilder.Append("  "); // Column separator for borderless tables
      }

      _ = stringBuilder.Append(CellLine(cellLines[i], columnWidths[i], ColumnsList[i].Alignment, lineIndex));
      wroteCell = true;
    }

    return stringBuilder.ToString();
  }

  // A cell shorter than the row renders blank continuation lines (top alignment).
  private static string CellLine(List<string> lines, int width, Alignment alignment, int lineIndex)
  {
    string content = lineIndex < lines.Count ? lines[lineIndex] : "";
    return AlignCell(content, width, alignment);
  }

  // The lines of one cell, each no wider than width. Headers are one truncated line. Data cells
  // split on explicit line breaks, then wrap (WordWrap) or truncate each line, then honor MaxLines.
  private static List<string> FormatCell(string cellValue, TableColumn tableColumn, int width, bool isHeader)
  {
    if (isHeader)
    {
      string header = cellValue.ReplaceLineEndings(" ");

      // Apply header color if the column has one
      if (!string.IsNullOrEmpty(tableColumn.HeaderColor))
      {
        header = tableColumn.HeaderColor + header + AnsiColors.Reset;
      }

      return [FitLine(header, width, tableColumn.TruncateMode)];
    }

    // startsExplicitLine marks the first wrapped piece of each explicit line. Pieces of one
    // explicit line already carry the whitespace they broke at; explicit lines are joined by a space.
    List<string> lines = [];
    List<bool> startsExplicitLine = [];
    foreach (string explicitLine in AnsiStringUtils.SplitLines(cellValue))
    {
      IReadOnlyList<string> pieces = tableColumn.WordWrap
        ? AnsiStringUtils.WrapText(explicitLine, width)
        : [explicitLine];
      for (int piece = 0; piece < pieces.Count; piece++)
      {
        lines.Add(pieces[piece]);
        startsExplicitLine.Add(piece == 0);
      }
    }

    int keptCount = lines.Count;
    string? cappedLine = null;
    if (tableColumn.MaxLines is int maxLines && lines.Count > maxLines)
    {
      // Each line closes its own styling and the next replays it, so the joined overflow
      // keeps the style of the earlier lines and the cut closes it before the plain marker.
      keptCount = maxLines - 1;
      StringBuilder overflowStringBuilder = new();
      for (int i = keptCount; i < lines.Count; i++)
      {
        if (i > keptCount && startsExplicitLine[i])
        {
          _ = overflowStringBuilder.Append(' ');
        }

        _ = overflowStringBuilder.Append(lines[i]);
      }

      cappedLine = CapOverflow(overflowStringBuilder.ToString(), width);
    }

    List<string> result = [];
    for (int i = 0; i < keptCount; i++)
    {
      result.Add(FitLine(lines[i], width, tableColumn.TruncateMode));
    }

    if (cappedLine is not null)
    {
      result.Add(cappedLine);
    }

    return result;
  }

  private static string FitLine(string line, int width, TruncateMode truncateMode)
  {
    return AnsiStringUtils.GetVisibleLength(line) > width
      ? TruncateWithEllipsis(line, width, truncateMode)
      : line;
  }

  // The last line allowed by MaxLines always ends with the plain marker, even when the joined
  // overflow would fit, because more text follows it.
  private static string CapOverflow(string overflow, int width)
  {
    if (width < DefaultMinColumnWidth)
    {
      return width >= TruncationMarkerWidth ? TruncationMarker : string.Empty;
    }

    return AnsiStringUtils.TakeVisibleFromStart(overflow, width - TruncationMarkerWidth) + TruncationMarker;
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
