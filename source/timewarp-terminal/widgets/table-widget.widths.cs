#region Design
// Member documentation stays attached to its member inside this region.
namespace TimeWarp.Terminal;

#region Purpose
// Flexbox column widths for Table, including no-shrink columns and drop priority.
#endregion

#region Design
// One Flexbox row sizes the visible columns. Its width is the terminal width minus
// border and separator overhead. A Grow column's basis is its floor. Shrink true
// uses that floor as the minimum, so several Grow columns share the remaining cells
// evenly and extra cells sit on the left. Shrink false keeps that basis and raises
// the minimum to the natural width, so the column holds it while a shrinkable
// neighbor is above its floor. Other columns use their natural width as the basis.
// Shrink false holds that width until every shrinkable column is at its floor; then
// the no-shrink columns shrink to one cell. When the floors themselves do not fit,
// those columns stay at one cell and only the shrinkable columns narrow below their
// floors. Dropping removes the highest DropPriority first, rightmost on a tie, and
// always leaves one column. The table renders no lines when the chrome, or one cell
// per column, does not fit. PointScaleFactor is 1 and a second pass pins the widths.
// Core does not reference TimeWarp.Terminal.Layout.
#endregion

public sealed partial class Table
{
  private enum ColumnWidthPass
  {
    Fit,
    HoldFloors,
    DropFloors
  }

  private (int[] Widths, bool AnyVisible) CalculateColumnWidths(int terminalWidth)
  {
    int[] naturalWidths = MeasureNaturalWidths();
    List<int> visible = SelectVisibleColumns(naturalWidths, terminalWidth);
    int[] widths = new int[ColumnsList.Count];
    if (visible.Count == 0)
    {
      return (widths, false);
    }

    int overhead = ColumnOverhead(visible.Count);
    int containerWidth = terminalWidth - overhead;
    // Chrome alone, or one cell per remaining column, does not fit.
    if (containerWidth < visible.Count)
    {
      return (widths, false);
    }

    int[] flexWidths = LayoutVisibleColumns(visible, naturalWidths, containerWidth, ColumnWidthPass.Fit);
    if (Sum(flexWidths) > containerWidth)
    {
      flexWidths = LayoutVisibleColumns(visible, naturalWidths, containerWidth, ColumnWidthPass.HoldFloors);
    }

    if (Sum(flexWidths) > containerWidth)
    {
      flexWidths = LayoutVisibleColumns(visible, naturalWidths, containerWidth, ColumnWidthPass.DropFloors);
    }

    int excess = Sum(flexWidths) - containerWidth;
    if (excess > 0 && !TrimToContainer(flexWidths, excess))
    {
      return (widths, false);
    }

    for (int slot = 0; slot < visible.Count; slot++)
    {
      widths[visible[slot]] = flexWidths[slot];
    }

    return (widths, true);
  }

  /// <summary>
  /// Measures the table's natural row width: every column at its natural width plus the border,
  /// padding, and separator overhead. The single measurement shared with TimeWarp.Terminal.Layout.
  /// </summary>
  /// <returns>The natural width in terminal columns, or 0 when the table has no columns.</returns>
  internal int MeasureNaturalWidth()
  {
    if (ColumnsList.Count == 0)
    {
      return 0;
    }

    int[] widths = MeasureNaturalWidths();
    return ColumnOverhead(widths.Length) + Sum(widths);
  }

  // Each cell counts its widest explicit line; the header is one line.
  private int[] MeasureNaturalWidths()
  {
    int[] widths = new int[ColumnsList.Count];
    for (int i = 0; i < ColumnsList.Count; i++)
    {
      TableColumn tableColumn = ColumnsList[i];
      int maxWidth = AnsiStringUtils.GetVisibleLength(HeaderText(tableColumn));
      foreach (string[] row in RowsList)
      {
        if (i < row.Length && row[i] is not null)
        {
          foreach (string line in AnsiStringUtils.SplitLines(row[i]))
          {
            maxWidth = Math.Max(maxWidth, AnsiStringUtils.GetVisibleLength(line));
          }
        }
      }

      if (tableColumn.MaxWidth is int columnMax)
      {
        maxWidth = Math.Min(maxWidth, columnMax);
      }

      widths[i] = Math.Max(0, maxWidth);
    }

    return widths;
  }

  private List<int> SelectVisibleColumns(int[] naturalWidths, int terminalWidth)
  {
    List<int> visible = [];
    for (int i = 0; i < naturalWidths.Length; i++)
    {
      visible.Add(i);
    }

    while (visible.Count > 1 && NaturalRowWidth(visible, naturalWidths) > terminalWidth)
    {
      int dropSlot = ChooseDropSlot(visible);
      if (dropSlot < 0)
      {
        break;
      }

      visible.RemoveAt(dropSlot);
    }

    return visible;
  }

  private int NaturalRowWidth(List<int> visible, int[] naturalWidths)
  {
    int width = ColumnOverhead(visible.Count);
    for (int slot = 0; slot < visible.Count; slot++)
    {
      width += naturalWidths[visible[slot]];
    }

    return width;
  }

  // Highest DropPriority, and the rightmost column when the values tie.
  private int ChooseDropSlot(List<int> visible)
  {
    int dropSlot = -1;
    int bestPriority = 0;
    bool found = false;
    for (int slot = 0; slot < visible.Count; slot++)
    {
      int? priority = ColumnsList[visible[slot]].DropPriority;
      if (priority is null)
      {
        continue;
      }

      if (!found || priority.Value >= bestPriority)
      {
        found = true;
        bestPriority = priority.Value;
        dropSlot = slot;
      }
    }

    return dropSlot;
  }

  private int ColumnOverhead(int columnCount)
  {
    if (columnCount <= 0)
    {
      return 0;
    }

    // │ cell │ cell │ = 2 outer borders + (n-1) separators + 2*n padding spaces.
    // Borderless tables separate columns with two spaces.
    return Border != BorderStyle.None
      ? 2 + (columnCount - 1) + (2 * columnCount)
      : (columnCount - 1) * 2;
  }

  private int[] LayoutVisibleColumns(
    List<int> visible,
    int[] naturalWidths,
    int containerWidth,
    ColumnWidthPass columnWidthPass)
  {
    int slotCount = visible.Count;
    int[] basis = new int[slotCount];
    int[] minimum = new int[slotCount];
    int?[] maximum = new int?[slotCount];
    float[] grow = new float[slotCount];
    float[] shrink = new float[slotCount];
    bool anyGrowColumn = false;
    for (int slot = 0; slot < slotCount; slot++)
    {
      if (ColumnsList[visible[slot]].Grow)
      {
        anyGrowColumn = true;
        break;
      }
    }

    bool expand = columnWidthPass == ColumnWidthPass.Fit && Expand && !anyGrowColumn && Border != BorderStyle.None;
    for (int slot = 0; slot < slotCount; slot++)
    {
      TableColumn tableColumn = ColumnsList[visible[slot]];
      int natural = naturalWidths[visible[slot]];
      maximum[slot] = tableColumn.MaxWidth is int maxWidth && maxWidth >= 0 ? maxWidth : null;
      bool expands = expand && (maximum[slot] is not int cap || natural < cap);
      AssignSlot(tableColumn, natural, expands, columnWidthPass, slot, basis, minimum, grow, shrink);
    }

    Config config = new() { PointScaleFactor = 1.0f };
    int[] flexWidths = RunFlexPass(
      config,
      containerWidth,
      basis,
      minimum,
      maximum,
      grow,
      shrink,
      pinned: null);
    int[] widths = RunFlexPass(
      config,
      containerWidth,
      basis,
      minimum,
      maximum,
      grow,
      shrink,
      pinned: flexWidths);

    int sum = Sum(widths);
    if (columnWidthPass == ColumnWidthPass.Fit && sum < containerWidth && Array.Exists(grow, value => value > 0f))
    {
      AddSpareCells(widths, maximum, containerWidth - sum);
    }

    if (columnWidthPass == ColumnWidthPass.Fit && Sum(widths) <= containerWidth)
    {
      PlaceRemainderLeft(widths, basis, minimum, grow, maximum);
    }

    return widths;
  }

  private static void AssignSlot(
    TableColumn tableColumn,
    int natural,
    bool expands,
    ColumnWidthPass columnWidthPass,
    int slot,
    int[] basis,
    int[] minimum,
    float[] grow,
    float[] shrink)
  {
    if (columnWidthPass == ColumnWidthPass.DropFloors)
    {
      // HoldFloors already left each no-shrink column at one cell. Keep it there and
      // shrink only the floors. A natural-width basis makes that column wider on a
      // narrower terminal.
      if (!tableColumn.Shrink)
      {
        basis[slot] = 1;
        minimum[slot] = 1;
        grow[slot] = 0f;
        shrink[slot] = 0f;
        return;
      }

      int floor = tableColumn.Grow ? GrowFloor(tableColumn) : ShrinkFloor(tableColumn, natural);
      basis[slot] = floor;
      minimum[slot] = 1;
      grow[slot] = 0f;
      shrink[slot] = 1f;
      return;
    }

    if (columnWidthPass == ColumnWidthPass.HoldFloors)
    {
      if (tableColumn.Shrink)
      {
        int floor = tableColumn.Grow ? GrowFloor(tableColumn) : ShrinkFloor(tableColumn, natural);
        basis[slot] = floor;
        minimum[slot] = floor;
        grow[slot] = 0f;
        shrink[slot] = 0f;
        return;
      }

      basis[slot] = natural;
      minimum[slot] = 1;
      grow[slot] = 0f;
      shrink[slot] = 1f;
      return;
    }

    if (tableColumn.Grow)
    {
      int floor = GrowFloor(tableColumn);
      basis[slot] = floor;
      // Shrink false holds the natural width, already capped by MaxWidth, while a
      // shrinkable neighbor is above its floor. The basis stays at the floor so an
      // even split is unchanged when that width fits inside the share.
      minimum[slot] = tableColumn.Shrink ? floor : Math.Max(floor, natural);
      grow[slot] = 1f;
      shrink[slot] = tableColumn.Shrink ? 1f : 0f;
      return;
    }

    basis[slot] = natural;
    minimum[slot] = tableColumn.Shrink ? ShrinkFloor(tableColumn, natural) : natural;
    grow[slot] = expands ? 1f : 0f;
    shrink[slot] = tableColumn.Shrink ? 1f : 0f;
  }

  private static int GrowFloor(TableColumn tableColumn)
  {
    int requested = tableColumn.MinWidth ?? DefaultMinColumnWidth;
    if (requested < 0)
    {
      requested = 0;
    }

    int floor = Math.Max(DefaultMinColumnWidth, requested);
    if (tableColumn.MaxWidth is int maxWidth && maxWidth >= 0 && floor > maxWidth)
    {
      floor = maxWidth;
    }

    return floor;
  }

  private static int ShrinkFloor(TableColumn tableColumn, int natural)
  {
    int floor = tableColumn.MinWidth ?? DefaultMinColumnWidth;
    if (floor < 0)
    {
      floor = 0;
    }

    return Math.Min(natural, floor);
  }

  private static int[] RunFlexPass(
    Config config,
    int containerWidth,
    int[] basis,
    int[] minimum,
    int?[] maximum,
    float[] grow,
    float[] shrink,
    int[]? pinned)
  {
    Node rowNode = new(config);
    rowNode.Style.FlexDirection = FlexDirection.Row;
    rowNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(containerWidth));

    int slotCount = basis.Length;
    Node[] items = new Node[slotCount];
    for (int slot = 0; slot < slotCount; slot++)
    {
      Node itemNode = new(config);
      if (pinned is not null)
      {
        itemNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(pinned[slot]));
        itemNode.Style.FlexGrow = 0f;
        itemNode.Style.FlexShrink = 0f;
      }
      else
      {
        itemNode.Style.FlexGrow = grow[slot];
        itemNode.Style.FlexShrink = shrink[slot];
        itemNode.Style.FlexBasis = StyleSizeLength.Points(basis[slot]);
        itemNode.Style.SetMinDimension(Dimension.Width, StyleSizeLength.Points(minimum[slot]));
        if (maximum[slot] is int maxWidth)
        {
          itemNode.Style.SetMaxDimension(Dimension.Width, StyleSizeLength.Points(maxWidth));
        }
      }

      rowNode.InsertChild(itemNode, slot);
      items[slot] = itemNode;
    }

    rowNode.CalculateLayout(containerWidth, float.NaN, Direction.LTR);

    int[] widths = new int[slotCount];
    for (int slot = 0; slot < slotCount; slot++)
    {
      widths[slot] = ToCell(items[slot].Layout.GetDimension(Dimension.Width));
    }

    return widths;
  }

}
#endregion
