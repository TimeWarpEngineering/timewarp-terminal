namespace TimeWarp.Terminal;

#region Purpose
// Size visible table columns with Flexbox after dropping optional columns.
#endregion

#region Design
// Fit holds keys at natural width while content shrinks and text shares spare cells.
// HoldFloors lets keys narrow to one cell. DropFloors keeps keys there and lets
// the remaining columns narrow to one cell. Render nothing if even that cannot fit.
// Equal drop ranks remove the rightmost column first. Always leave one column.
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

  /// <inheritdoc/>
  public int MinWidth
  {
    get
    {
      List<VisibleColumn> visible = SelectVisibleColumns();
      if (visible.Count == 0)
      {
        return 1;
      }

      int kept = Math.Max(1, visible.Count(visibleColumn => ColumnsList[visibleColumn.Index].ColumnDrop == ColumnDrop.None));
      return ColumnOverhead(kept) + kept;
    }
  }

  /// <inheritdoc/>
  public int NaturalWidth => Math.Max(1, RowWidth(SelectVisibleColumns(), forDrop: false));

  /// <inheritdoc/>
  public string[] RenderExact(int width)
  {
    ArgumentOutOfRangeException.ThrowIfLessThan(width, MinWidth);
    string[] lines = Render(width);
    for (int i = 0; i < lines.Length; i++)
    {
      lines[i] = AnsiStringUtils.PadRightVisible(lines[i], width);
    }

    return lines;
  }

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

    while (terminalWidth is int limit && visible.Count > 1 && RowWidth(visible, forDrop: true) > limit)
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

  private int RowWidth(List<VisibleColumn> visible, bool forDrop)
  {
    int width = ColumnOverhead(visible.Count);
    for (int slot = 0; slot < visible.Count; slot++)
    {
      TableColumn tableColumn = ColumnsList[visible[slot].Index];
      width += forDrop && tableColumn.ColumnRole == ColumnRole.Text && tableColumn.WordWrap && tableColumn.MinWidth.HasValue
        ? TextFloor(tableColumn)
        : visible[slot].Width;
    }

    return width;
  }

  private int ChooseDropSlot(List<VisibleColumn> visible)
  {
    int dropSlot = -1;
    ColumnDrop bestColumnDrop = ColumnDrop.None;
    for (int slot = 0; slot < visible.Count; slot++)
    {
      ColumnDrop columnDrop = ColumnsList[visible[slot].Index].ColumnDrop;
      if (columnDrop != ColumnDrop.None && columnDrop >= bestColumnDrop)
      {
        bestColumnDrop = columnDrop;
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
    for (int slot = 0; slot < slotCount; slot++)
    {
      TableColumn tableColumn = ColumnsList[visible[slot].Index];
      int natural = visible[slot].Width;
      maximum[slot] = tableColumn.MaxWidth is int maxWidth && maxWidth >= 0 ? maxWidth : null;
      AssignSlot(tableColumn, natural, columnWidthPass, slot, basis, minimum, grow, shrink);
    }

    Config config = new() { PointScaleFactor = 1.0f };
    int[] widths = RunFlexPass(config, containerWidth, basis, minimum, maximum, grow, shrink);

    int spare = containerWidth - Sum(widths);
    if (spare > 0)
    {
      // The fallback passes turn off flex growth to shrink below floors. A short
      // result can still give cells back to the text columns.
      if (columnWidthPass != ColumnWidthPass.Fit)
      {
        for (int slot = 0; slot < slotCount; slot++)
        {
          grow[slot] = ColumnsList[visible[slot].Index].ColumnRole == ColumnRole.Text ? 1f : 0f;
        }
      }

      DistributeToGrowingColumns(widths, grow, maximum, spare);
    }

    if (columnWidthPass == ColumnWidthPass.Fit && spare >= 0)
    {
      PlaceRemainderLeft(widths, basis, grow, maximum);
    }

    return widths;
  }

  private static void AssignSlot(
    TableColumn tableColumn,
    int natural,
    ColumnWidthPass columnWidthPass,
    int slot,
    int[] basis,
    int[] minimum,
    float[] grow,
    float[] shrink)
  {
    int floor = tableColumn.ColumnRole switch
    {
      ColumnRole.Content => ContentFloor(tableColumn, natural),
      ColumnRole.Text => TextFloor(tableColumn),
      ColumnRole.Key => 1,
      _ => throw new ArgumentOutOfRangeException(nameof(tableColumn))
    };

    (basis[slot], minimum[slot], grow[slot], shrink[slot]) = (tableColumn.ColumnRole, columnWidthPass) switch
    {
      (ColumnRole.Key, ColumnWidthPass.Fit) => (natural, natural, 0f, 0f),
      (ColumnRole.Key, ColumnWidthPass.HoldFloors) => (natural, floor, 0f, 1f),
      (ColumnRole.Key, ColumnWidthPass.DropFloors) => (floor, floor, 0f, 0f),
      (ColumnRole.Text, ColumnWidthPass.Fit) => (floor, floor, 1f, 1f),
      (ColumnRole.Content, ColumnWidthPass.Fit) => (natural, floor, 0f, 1f),
      (_, ColumnWidthPass.HoldFloors) => (floor, floor, 0f, 0f),
      (_, ColumnWidthPass.DropFloors) => (floor, 1, 0f, 1f),
      _ => throw new ArgumentOutOfRangeException(nameof(columnWidthPass))
    };
  }

  private static int TextFloor(TableColumn tableColumn)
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

  private static int ContentFloor(TableColumn tableColumn, int natural)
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
      widths[slot] = CellGeometry.ToCell(items[slot].Layout.GetDimension(Dimension.Width));
    }

    return widths;
  }

}
