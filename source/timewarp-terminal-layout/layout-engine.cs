#region Design
// Member documentation stays attached to its member inside this region.
namespace TimeWarp.Terminal;

#region Purpose
// Two-pass Yoga layout: allocate integer widths, then heights, collect leaf boxes.
#endregion

#region Design
// Yoga measure funcs on grow items disturb pixel-grid rounding (unequal Grow ratios
// stop tiling). Pass 1 sets FlexBasis/fixed widths with no measure funcs; pass 2 pins
// those widths and content heights with FlexGrow/FlexShrink frozen at 0 so leftover
// rounding space cannot re-allocate. One Config (PointScaleFactor=1) per tree.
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
    Node pass1RootNode = BuildPass1(root, config, pass1Nodes, isRoot: true);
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
        ApplyPass1LeafStyle(childNode, layoutChild.Leaf, layoutChild.Flex);
        leafNodes[layoutChild.Leaf] = childNode;
      }
      else if (layoutChild.Nested is not null)
      {
        childNode = BuildPass1(layoutChild.Nested, config, leafNodes, isRoot: false);
        ApplyItemFlex(childNode, layoutChild.Flex, minWidth: 0, fixedWidth: null, naturalWidth: null, preferGrowBasis: layoutChild.Flex.Grow > 0f);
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

  private static void ApplyPass1LeafStyle(Node node, LayoutLeaf layoutLeaf, FlexItemOptions flexItemOptions)
  {
    int minWidth = WidgetMeasure.ResolveMinWidth(layoutLeaf, flexItemOptions);
    int? fixedWidth = WidgetMeasure.ResolveFixedWidth(layoutLeaf, flexItemOptions);
    int naturalWidth = WidgetMeasure.GetNaturalWidth(layoutLeaf);
    ApplyItemFlex(node, flexItemOptions, minWidth, fixedWidth, naturalWidth, preferGrowBasis: flexItemOptions.Grow > 0f);
  }

  private static void ApplyItemFlex(
    Node node,
    FlexItemOptions flexItemOptions,
    int minWidth,
    int? fixedWidth,
    int? naturalWidth,
    bool preferGrowBasis)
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

    if (flexItemOptions.Basis.HasValue)
    {
      node.Style.FlexBasis = StyleSizeLength.Points(Math.Max(minWidth, flexItemOptions.Basis.Value));
      return;
    }

    if (preferGrowBasis)
    {
      node.Style.FlexBasis = StyleSizeLength.Points(0);
      return;
    }

    if (naturalWidth.HasValue)
    {
      node.Style.FlexBasis = StyleSizeLength.Points(Math.Max(minWidth, naturalWidth.Value));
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
    for (int i = 0; i < childCount; i++)
    {
      Node childNode = node.GetChild(i);
      int childX = absX + ToCell(childNode.Layout.GetPosition(PhysicalEdge.Left));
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
#endregion
