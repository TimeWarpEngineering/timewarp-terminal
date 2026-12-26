namespace TimeWarp.Terminal;

#region Purpose
// Two-pass Yoga layout: allocate integer widths, then heights, collect leaf boxes.
#endregion

#region Design
// Yoga measure funcs on grow items disturb pixel-grid rounding (unequal Grow ratios
// stop tiling). Pass 1 sets FlexBasis/fixed widths with no measure funcs; pass 2 pins
// those widths and content heights with FlexGrow/FlexShrink frozen at 0 so leftover
// rounding space cannot re-allocate. One Config (PointScaleFactor=1) per tree.
// Pass 1 measures containers bottom-up. Width is the main axis for rows and the
// cross axis for columns, where only unstretched children need an explicit width.
// Shift each overflowing flex line to start at the left edge, retaining order and
// gaps even when widgets have different heights. Excess cells extend to the right.
// In columns clamp each child independently at the left edge so narrower siblings
// keep their alignment.
// Positions from Yoga are parent-relative and are accumulated to root-relative boxes.
#endregion

internal sealed class LaidOutLeaf
{
  [TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")]
  public required LayoutLeaf Leaf { get; init; }
  [TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")]
  public required LayoutBox Box { get; init; }
  public required string[] Lines { get; init; }
}

internal static class LayoutEngine
{
  public static IReadOnlyList<LaidOutLeaf> Calculate([TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")] LayoutContainer root, int width)
  {
    ArgumentNullException.ThrowIfNull(root);
    width = Math.Max(1, width);

    Config config = new() { PointScaleFactor = 1.0f };

    List<LayoutLeaf> leafOrder = [];
    CollectLeaves(root, leafOrder);

    Dictionary<LayoutLeaf, Node> pass1Nodes = [];
    Node pass1RootNode = BuildPass1(root, config, pass1Nodes, out _);
    pass1RootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(width));
    pass1RootNode.CalculateLayout(width, float.NaN, Direction.LTR);

    Dictionary<LayoutLeaf, int> widths = [];
    Dictionary<LayoutLeaf, string[]> rendered = [];
    Dictionary<LayoutLeaf, int> heights = [];

    foreach (LayoutLeaf layoutLeaf in leafOrder)
    {
      Node node = pass1Nodes[layoutLeaf];
      int leafWidth = ToCell(node.Layout.GetDimension(Dimension.Width));
      leafWidth = Math.Max(1, leafWidth);
      widths[layoutLeaf] = leafWidth;

      // Flex options were applied on the child wrapper; height override lives on the leaf's flex via BuildPass2.
      string[] lines = WidgetMeasure.RenderLeaf(layoutLeaf, leafWidth);
      rendered[layoutLeaf] = lines;
    }

    // Re-walk to apply Height overrides from flex options
    ApplyHeightOverrides(root, rendered, heights);

    Dictionary<LayoutLeaf, Node> pass2Nodes = [];
    Node pass2RootNode = BuildPass2(root, config, widths, heights, pass2Nodes, isRoot: true);
    pass2RootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(width));
    pass2RootNode.CalculateLayout(width, float.NaN, Direction.LTR);

    List<LaidOutLeaf> result = [];
    CollectAbsoluteLeaves(pass2RootNode, pass2Nodes, rendered, heights, 0, 0, result);
    return result;
  }

  public static IReadOnlyList<LayoutBox> CalculateBoxes([TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")] LayoutContainer root, int width)
  {
    IReadOnlyList<LaidOutLeaf> leaves = Calculate(root, width);
    List<LayoutBox> boxes = [with(leaves.Count)];
    foreach (LaidOutLeaf laidOutLeaf in leaves)
    {
      boxes.Add(laidOutLeaf.Box);
    }

    return boxes;
  }

  private static void ApplyHeightOverrides(
    LayoutContainer layoutContainer,
    Dictionary<LayoutLeaf, string[]> rendered,
    Dictionary<LayoutLeaf, int> heights)
  {
    foreach (LayoutChild layoutChild in layoutContainer.Children)
    {
      if (layoutChild.Leaf is not null)
      {
        heights[layoutChild.Leaf] = layoutChild.Flex.Height.HasValue
          ? Math.Max(1, layoutChild.Flex.Height.Value)
          : Math.Max(1, rendered[layoutChild.Leaf].Length);
      }
      else if (layoutChild.Nested is not null)
      {
        ApplyHeightOverrides(layoutChild.Nested, rendered, heights);
      }
    }
  }

  private static void CollectLeaves(LayoutContainer layoutContainer, List<LayoutLeaf> leaves)
  {
    foreach (LayoutChild layoutChild in layoutContainer.Children)
    {
      if (layoutChild.Leaf is not null)
      {
        leaves.Add(layoutChild.Leaf);
      }
      else if (layoutChild.Nested is not null)
      {
        CollectLeaves(layoutChild.Nested, leaves);
      }
    }
  }

  private static Node BuildPass1(
    LayoutContainer layoutContainer,
    Config config,
    Dictionary<LayoutLeaf, Node> leafNodes,
    out int naturalWidth)
  {
    Node node = new(config);
    ApplyContainerStyle(node, layoutContainer);
    bool isRow = layoutContainer.Direction is FlexDirection.Row or FlexDirection.RowReverse;
    naturalWidth = 0;

    int index = 0;
    foreach (LayoutChild layoutChild in layoutContainer.Children)
    {
      Node childNode;
      int childWidth;
      int minWidth = 0;
      int? fixedWidth = null;
      if (layoutChild.Leaf is not null)
      {
        childNode = new(config);
        minWidth = WidgetMeasure.ResolveMinWidth(layoutChild.Leaf, layoutChild.Flex);
        fixedWidth = WidgetMeasure.ResolveFixedWidth(layoutChild.Leaf, layoutChild.Flex);
        childWidth = WidgetMeasure.GetNaturalWidth(layoutChild.Leaf);
        leafNodes[layoutChild.Leaf] = childNode;
      }
      else if (layoutChild.Nested is not null)
      {
        childNode = BuildPass1(layoutChild.Nested, config, leafNodes, out childWidth);
      }
      else
      {
        continue;
      }

      childWidth = Math.Max(minWidth, fixedWidth ?? layoutChild.Flex.Basis ?? childWidth);
      ApplyItemFlex(childNode, layoutChild.Flex, minWidth, fixedWidth, childWidth, isRow, layoutContainer.AlignItems);
      naturalWidth = isRow
        ? naturalWidth + (index == 0 ? 0 : layoutContainer.Gap) + childWidth
        : Math.Max(naturalWidth, childWidth);
      node.InsertChild(childNode, index);
      index++;
    }

    return node;
  }

  private static Node BuildPass2(
    LayoutContainer layoutContainer,
    Config config,
    Dictionary<LayoutLeaf, int> widths,
    Dictionary<LayoutLeaf, int> heights,
    Dictionary<LayoutLeaf, Node> leafNodes,
    bool isRoot)
  {
    Node node = new(config);
    ApplyContainerStyle(node, layoutContainer);

    int index = 0;
    foreach (LayoutChild layoutChild in layoutContainer.Children)
    {
      Node childNode;
      if (layoutChild.Leaf is not null)
      {
        childNode = new(config);
        int leafWidth = widths[layoutChild.Leaf];
        int leafHeight = heights[layoutChild.Leaf];
        childNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(leafWidth));
        childNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(leafHeight));
        // Freeze pass-1 sizes so leftover rounding space cannot re-grow items.
        childNode.Style.FlexGrow = 0;
        childNode.Style.FlexShrink = 0;
        leafNodes[layoutChild.Leaf] = childNode;
      }
      else if (layoutChild.Nested is not null)
      {
        childNode = BuildPass2(layoutChild.Nested, config, widths, heights, leafNodes, isRoot: false);
        childNode.Style.FlexGrow = 0;
        childNode.Style.FlexShrink = 0;
      }
      else
      {
        continue;
      }

      node.InsertChild(childNode, index);
      index++;
    }

    _ = isRoot;
    return node;
  }

  private static void ApplyContainerStyle(Node node, LayoutContainer layoutContainer)
  {
    node.Style.FlexDirection = layoutContainer.Direction;
    node.Style.FlexWrap = layoutContainer.Wrap;
    node.Style.AlignItems = layoutContainer.AlignItems;
    node.Style.JustifyContent = layoutContainer.JustifyContent;
    if (layoutContainer.Gap > 0)
    {
      node.Style.SetGap(Gutter.All, StyleLength.Points(layoutContainer.Gap));
    }
  }

  private static void ApplyItemFlex(
    Node node,
    FlexItemOptions flexItemOptions,
    int minWidth,
    int? fixedWidth,
    int naturalWidth,
    bool isRow,
    Align align)
  {
    node.Style.FlexGrow = flexItemOptions.Grow;
    node.Style.FlexShrink = flexItemOptions.Shrink;

    if (minWidth > 0)
    {
      node.Style.SetMinDimension(Dimension.Width, StyleSizeLength.Points(minWidth));
    }

    if (fixedWidth.HasValue)
    {
      node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(Math.Max(minWidth, fixedWidth.Value)));
      return;
    }

    if (!isRow && align != Align.Stretch)
    {
      node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(naturalWidth));
      node.Style.SetMaxDimension(Dimension.Width, StyleSizeLength.Percent(100));
    }

    if (flexItemOptions.Basis.HasValue)
    {
      node.Style.FlexBasis = StyleSizeLength.Points(Math.Max(minWidth, flexItemOptions.Basis.Value));
      return;
    }

    if (flexItemOptions.Grow > 0f)
    {
      node.Style.FlexBasis = StyleSizeLength.Points(0);
      return;
    }

    if (isRow)
    {
      node.Style.FlexBasis = StyleSizeLength.Points(naturalWidth);
    }
  }

  private static void CollectAbsoluteLeaves(
    Node node,
    Dictionary<LayoutLeaf, Node> leafNodes,
    Dictionary<LayoutLeaf, string[]> rendered,
    Dictionary<LayoutLeaf, int> heights,
    int parentAbsX,
    int parentAbsY,
    List<LaidOutLeaf> result)
  {
    // Invert leafNodes for lookup by Node reference
    Dictionary<Node, LayoutLeaf> nodeToLeaf = [];
    foreach (KeyValuePair<LayoutLeaf, Node> keyValuePair in leafNodes)
    {
      nodeToLeaf[keyValuePair.Value] = keyValuePair.Key;
    }

    CollectAbsoluteLeavesCore(node, nodeToLeaf, rendered, heights, parentAbsX, parentAbsY, result);
  }

  private static void CollectAbsoluteLeavesCore(
    Node node,
    Dictionary<Node, LayoutLeaf> nodeToLeaf,
    Dictionary<LayoutLeaf, string[]> rendered,
    Dictionary<LayoutLeaf, int> heights,
    int absX,
    int absY,
    List<LaidOutLeaf> result)
  {
    if (nodeToLeaf.TryGetValue(node, out LayoutLeaf? layoutLeaf))
    {
      int width = ToCell(node.Layout.GetDimension(Dimension.Width));
      int height = heights[layoutLeaf];
      // Prefer Yoga height when present (should match); still use measured height for canvas.
      int yogaHeight = ToCell(node.Layout.GetDimension(Dimension.Height));
      if (yogaHeight > 0)
      {
        height = yogaHeight;
      }

      result.Add(new LaidOutLeaf
      {
        Leaf = layoutLeaf,
        Box = new LayoutBox(absX, absY, Math.Max(1, width), Math.Max(1, height)),
        Lines = rendered[layoutLeaf]
      });
      return;
    }

    int childCount = node.GetChildCount();
    int lineStart = 0;
    int lineEnd = 0;
    for (int i = 0; i < childCount; i++)
    {
      Node childNode = node.GetChild(i);
      if (i == lineEnd && node.Style.FlexDirection is FlexDirection.Row or FlexDirection.RowReverse)
      {
        lineStart = 0;
        while (lineEnd < childCount && node.GetChild(lineEnd).LineIndex == childNode.LineIndex)
        {
          lineStart = Math.Min(lineStart, ToCell(node.GetChild(lineEnd).Layout.GetPosition(PhysicalEdge.Left)));
          lineEnd++;
        }
      }

      int left = ToCell(childNode.Layout.GetPosition(PhysicalEdge.Left));
      int childX = absX + Math.Max(0, left - lineStart);
      int childY = absY + ToCell(childNode.Layout.GetPosition(PhysicalEdge.Top));
      CollectAbsoluteLeavesCore(childNode, nodeToLeaf, rendered, heights, childX, childY, result);
    }
  }

  private static int ToCell(float value)
  {
    if (float.IsNaN(value) || float.IsInfinity(value))
    {
      throw new InvalidOperationException($"Layout value '{value}' is not a finite cell coordinate.");
    }

    double rounded = Math.Round(value, MidpointRounding.AwayFromZero);
    if (Math.Abs(value - rounded) > 0.001)
    {
      throw new InvalidOperationException($"Layout value '{value}' is not within 0.001 of an integer cell.");
    }

    return checked((int)rounded);
  }
}
