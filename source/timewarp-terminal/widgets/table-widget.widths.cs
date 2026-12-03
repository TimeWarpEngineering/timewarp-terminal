namespace TimeWarp.Terminal;

using TimeWarp.Flexbox;

#region Purpose
// Flexbox column widths for Table, including no-shrink columns and drop priority.
#endregion

#region Design
// One Flexbox row sizes the visible columns. Its width is the terminal width minus
// border and separator overhead. Basis is the natural content width capped by MaxWidth;
// min-width is the shrink floor (MinWidth or the ellipsis plus one column) and never
// exceeds the basis, so a short column stays at its content width when the table fits.
// Grow and Expand map to flex-grow, Shrink to flex-shrink. PointScaleFactor is 1, then
// a second pass pins the cell widths with grow and shrink frozen so rounding space cannot
// move. DropPriority removes whole columns, highest value first and the rightmost on a
// tie, until the rest fit at their natural widths. When the row still exceeds the terminal,
// every visible column shrinks. Core does not reference TimeWarp.Terminal.Layout.
#endregion

public sealed partial class Table
{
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
    // Chrome alone is wider than the terminal, and a column without DropPriority cannot be removed.
    if (overhead > terminalWidth)
    {
      return (widths, false);
    }

    int containerWidth = terminalWidth - overhead;
    bool anyGrowColumn = false;
    for (int slot = 0; slot < visible.Count; slot++)
    {
      if (ColumnsList[visible[slot]].Grow)
      {
        anyGrowColumn = true;
        break;
      }
    }

    bool expand = Expand && !anyGrowColumn && Border != BorderStyle.None;
    int[] flexWidths = LayoutVisibleColumns(visible, naturalWidths, containerWidth, expand, forceShrink: false);
    if (Sum(flexWidths) > containerWidth)
    {
      flexWidths = LayoutVisibleColumns(visible, naturalWidths, containerWidth, expand: false, forceShrink: true);
      int excess = Sum(flexWidths) - containerWidth;
      if (excess > 0)
      {
        RemoveExcessCells(flexWidths, excess);
      }
    }

    for (int slot = 0; slot < visible.Count; slot++)
    {
      widths[visible[slot]] = flexWidths[slot];
    }

    return (widths, true);
  }

  private int[] MeasureNaturalWidths()
  {
    int[] widths = new int[ColumnsList.Count];
    for (int i = 0; i < ColumnsList.Count; i++)
    {
      TableColumn column = ColumnsList[i];
      int maxWidth = AnsiStringUtils.GetVisibleLength(column.Header);
      foreach (string[] row in RowsList)
      {
        if (i < row.Length && row[i] is not null)
        {
          int cellWidth = AnsiStringUtils.GetVisibleLength(row[i]);
          maxWidth = Math.Max(maxWidth, cellWidth);
        }
      }

      if (column.MaxWidth is int columnMax)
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

    while (visible.Count > 0 && NaturalRowWidth(visible, naturalWidths) > terminalWidth)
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
    bool expand,
    bool forceShrink)
  {
    int slotCount = visible.Count;
    int[] basis = new int[slotCount];
    int[] minimum = new int[slotCount];
    int?[] maximum = new int?[slotCount];
    float[] grow = new float[slotCount];
    float[] shrink = new float[slotCount];

    for (int slot = 0; slot < slotCount; slot++)
    {
      TableColumn column = ColumnsList[visible[slot]];
      int natural = naturalWidths[visible[slot]];
      basis[slot] = natural;
      int floor = column.MinWidth ?? DefaultMinColumnWidth;
      if (floor < 0)
      {
        floor = 0;
      }

      minimum[slot] = forceShrink ? 0 : Math.Min(natural, floor);
      maximum[slot] = column.MaxWidth is int maxWidth && maxWidth >= 0 ? maxWidth : null;
      bool expands = expand && (maximum[slot] is not int cap || natural < cap);
      grow[slot] = !forceShrink && (column.Grow || expands) ? 1f : 0f;
      shrink[slot] = forceShrink || column.Shrink ? 1f : 0f;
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
    if (sum < containerWidth && !forceShrink && Array.Exists(grow, value => value > 0f))
    {
      AddSpareCells(widths, maximum, containerWidth - sum);
    }

    return widths;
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
    Node row = new(config);
    row.Style.FlexDirection = FlexDirection.Row;
    row.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(containerWidth));

    int slotCount = basis.Length;
    Node[] items = new Node[slotCount];
    for (int slot = 0; slot < slotCount; slot++)
    {
      Node item = new(config);
      if (pinned is not null)
      {
        item.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(pinned[slot]));
        item.Style.FlexGrow = 0f;
        item.Style.FlexShrink = 0f;
      }
      else
      {
        item.Style.FlexGrow = grow[slot];
        item.Style.FlexShrink = shrink[slot];
        item.Style.FlexBasis = StyleSizeLength.Points(basis[slot]);
        item.Style.SetMinDimension(Dimension.Width, StyleSizeLength.Points(minimum[slot]));
        if (maximum[slot] is int maxWidth)
        {
          item.Style.SetMaxDimension(Dimension.Width, StyleSizeLength.Points(maxWidth));
        }
      }

      row.InsertChild(item, slot);
      items[slot] = item;
    }

    row.CalculateLayout(containerWidth, float.NaN, Direction.LTR);

    int[] widths = new int[slotCount];
    for (int slot = 0; slot < slotCount; slot++)
    {
      widths[slot] = ToCell(items[slot].Layout.GetDimension(Dimension.Width));
    }

    return widths;
  }

  private static int Sum(int[] values)
  {
    int sum = 0;
    for (int i = 0; i < values.Length; i++)
    {
      sum += values[i];
    }

    return sum;
  }

  // Places leftover cells after Flexbox rounding. Stops at MaxWidth.
  private static void AddSpareCells(int[] widths, int?[] maximum, int spare)
  {
    int guard = spare * widths.Length + 1;
    while (spare > 0 && guard-- > 0)
    {
      bool added = false;
      for (int slot = 0; slot < widths.Length && spare > 0; slot++)
      {
        if (maximum[slot] is int maxWidth && widths[slot] >= maxWidth)
        {
          continue;
        }

        widths[slot]++;
        spare--;
        added = true;
      }

      if (!added)
      {
        break;
      }
    }
  }

  // Drops a cell that would otherwise make the row wider than the terminal.
  private static void RemoveExcessCells(int[] widths, int excess)
  {
    int guard = excess * widths.Length + 1;
    while (excess > 0 && guard-- > 0)
    {
      int widest = 0;
      for (int slot = 1; slot < widths.Length; slot++)
      {
        if (widths[slot] >= widths[widest])
        {
          widest = slot;
        }
      }

      if (widths[widest] == 0)
      {
        break;
      }

      widths[widest]--;
      excess--;
    }
  }

  private static int ToCell(float value)
  {
    if (float.IsNaN(value) || float.IsInfinity(value))
    {
      throw new InvalidOperationException($"Layout value '{value}' is not a finite cell width.");
    }

    double rounded = Math.Round(value, MidpointRounding.AwayFromZero);
    if (Math.Abs(value - rounded) > 0.001)
    {
      throw new InvalidOperationException($"Layout value '{value}' is not within 0.001 of an integer cell.");
    }

    return checked((int)rounded);
  }
}
