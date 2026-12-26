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
// per column, does not fit. PointScaleFactor is 1.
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

  private readonly record struct VisibleColumn(int Index, int Width);

  private List<VisibleColumn> CalculateColumnWidths(int terminalWidth)
  {
    List<VisibleColumn> visible = SelectVisibleColumns(terminalWidth);
    int overhead = ColumnOverhead(visible.Count);
    int containerWidth = terminalWidth - overhead;
    // Chrome alone, or one cell per remaining column, does not fit.
    if (visible.Count == 0 || containerWidth < visible.Count)
    {
      return [];
    }

    int[] flexWidths = LayoutVisibleColumns(visible, containerWidth, ColumnWidthPass.Fit);
    if (Sum(flexWidths) > containerWidth)
    {
      flexWidths = LayoutVisibleColumns(visible, containerWidth, ColumnWidthPass.HoldFloors);
    }

    if (Sum(flexWidths) > containerWidth)
    {
      flexWidths = LayoutVisibleColumns(visible, containerWidth, ColumnWidthPass.DropFloors);
    }

    int excess = Sum(flexWidths) - containerWidth;
    if (excess > 0 && !TrimToContainer(flexWidths, excess))
    {
      return [];
    }

    for (int slot = 0; slot < visible.Count; slot++)
    {
      visible[slot] = visible[slot] with { Width = flexWidths[slot] };
    }

    return visible;
  }

  /// <summary>
  /// Measures the table's natural row width: every visible column at its natural width plus the border,
  /// padding, and separator overhead. The single measurement shared with TimeWarp.Terminal.Layout.
  /// </summary>
  /// <returns>The natural width in terminal columns, or 0 when the table has no visible columns.</returns>
  internal int MeasureNaturalWidth() => NaturalRowWidth(SelectVisibleColumns());

  // Each cell counts its widest explicit line. Only visible headers contribute.
  private List<VisibleColumn> SelectVisibleColumns(int? terminalWidth = null)
  {
    List<VisibleColumn> visible = [];
    for (int i = 0; i < ColumnsList.Count; i++)
    {
      TableColumn tableColumn = ColumnsList[i];
      int maxWidth = ShowHeaders ? AnsiStringUtils.GetVisibleLength(HeaderText(tableColumn)) : 0;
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

      if (maxWidth > 0)
      {
        visible.Add(new VisibleColumn(i, maxWidth));
      }
    }

    while (terminalWidth is int limit && visible.Count > 1 && NaturalRowWidth(visible) > limit)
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

  private int NaturalRowWidth(List<VisibleColumn> visible)
  {
    int width = ColumnOverhead(visible.Count);
    for (int slot = 0; slot < visible.Count; slot++)
    {
      width += visible[slot].Width;
    }

    return width;
  }

  // Highest DropPriority, and the rightmost column when the values tie.
  private int ChooseDropSlot(List<VisibleColumn> visible)
  {
    int dropSlot = -1;
    int bestPriority = 0;
    bool found = false;
    for (int slot = 0; slot < visible.Count; slot++)
    {
      int? priority = ColumnsList[visible[slot].Index].DropPriority;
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
    List<VisibleColumn> visible,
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
      if (ColumnsList[visible[slot].Index].Grow)
      {
        anyGrowColumn = true;
        break;
      }
    }

    bool expand = columnWidthPass == ColumnWidthPass.Fit && Expand && !anyGrowColumn && Border != BorderStyle.None;
    for (int slot = 0; slot < slotCount; slot++)
    {
      TableColumn tableColumn = ColumnsList[visible[slot].Index];
      int natural = visible[slot].Width;
      maximum[slot] = tableColumn.MaxWidth is int maxWidth && maxWidth >= 0 ? maxWidth : null;
      bool expands = expand && (maximum[slot] is not int cap || natural < cap);
      AssignSlot(tableColumn, natural, expands, columnWidthPass, slot, basis, minimum, grow, shrink);
    }

    Config config = new() { PointScaleFactor = 1.0f };
    int[] widths = RunFlexPass(config, containerWidth, basis, minimum, maximum, grow, shrink);

    int spare = containerWidth - Sum(widths);
    if (spare > 0)
    {
      // The fallback passes turn off flex growth to shrink below floors. A short
      // result can still give cells back to the original Grow columns.
      if (columnWidthPass != ColumnWidthPass.Fit)
      {
        for (int slot = 0; slot < slotCount; slot++)
        {
          grow[slot] = ColumnsList[visible[slot].Index].Grow ? 1f : 0f;
        }
      }

      DistributeToGrowingColumns(widths, grow, maximum, spare);
    }

    if (columnWidthPass == ColumnWidthPass.Fit && spare >= 0)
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
    // A selected column needs at least one cell, even with an explicit zero minimum.
    return Math.Clamp(floor, 1, natural);
  }

  private static int[] RunFlexPass(
    Config config,
    int containerWidth,
    int[] basis,
    int[] minimum,
    int?[] maximum,
    float[] grow,
    float[] shrink)
  {
    Node rowNode = new(config);
    rowNode.Style.FlexDirection = FlexDirection.Row;
    rowNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(containerWidth));

    int slotCount = basis.Length;
    Node[] items = new Node[slotCount];
    for (int slot = 0; slot < slotCount; slot++)
    {
      Node itemNode = new(config);
      itemNode.Style.FlexGrow = grow[slot];
      itemNode.Style.FlexShrink = shrink[slot];
      itemNode.Style.FlexBasis = StyleSizeLength.Points(basis[slot]);
      itemNode.Style.SetMinDimension(Dimension.Width, StyleSizeLength.Points(minimum[slot]));
      if (maximum[slot] is int maxWidth)
      {
        itemNode.Style.SetMaxDimension(Dimension.Width, StyleSizeLength.Points(maxWidth));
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
