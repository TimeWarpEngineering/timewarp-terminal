namespace TimeWarp.Terminal;

#region Purpose
// Internal layout tree: containers hold children; leaves wrap widgets or text.
#endregion

internal sealed class FlexItemOptions
{
  public float Grow { get; init; }
  public float Shrink { get; init; } = 1f;
  public int? Basis { get; init; }
  public int? Width { get; init; }
  public int? Height { get; init; }
  public int? MinWidth { get; init; }
}

internal sealed class LayoutContainer
{
  public FlexDirection FlexDirection { get; init; } = FlexDirection.Column;
  public int Gap { get; init; }
  public TimeWarp.Flexbox.Wrap Wrap { get; init; } = TimeWarp.Flexbox.Wrap.NoWrap;
  public Align Align { get; init; } = Align.Stretch;
  public Justify Justify { get; init; } = Justify.FlexStart;
  public required IReadOnlyList<LayoutChild> Children { get; init; }
}

internal sealed class LayoutChild
{
  public required FlexItemOptions FlexItemOptions { get; init; }
  public IWidget? Widget { get; init; }
  public LayoutContainer? LayoutContainer { get; init; }
}
