#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal-layout/timewarp-terminal-layout.csproj

#region Design
// Member documentation stays attached to its member inside this region.
#region Purpose
// Narrow terminal: bordered panels must not collapse to width 0
#endregion

using TimeWarp.Flexbox;

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.FlexLayout.MinWidth
{

  [TestTag("Layout")]
  public class LayoutMinWidthTests
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<LayoutMinWidthTests>();

    public static async Task Should_keep_bordered_panels_above_zero_width()
    {
      Layout layout = new LayoutBuilder()
        .Direction(FlexDirection.Row)
        .Gap(1)
        .Item(flexItemBuilder => flexItemBuilder.Grow(1), panelBuilder => panelBuilder.Header("A").Content("one"))
        .Item(flexItemBuilder => flexItemBuilder.Grow(1), panelBuilder => panelBuilder.Header("B").Content("two"))
        .Build();

      // Default pad 1 → bordered min 5; two grow panels + gap 1 need width 11+.
      IReadOnlyList<LayoutBox> boxes = layout.CalculateBoxes(12);
      boxes.Count.ShouldBe(2);
      boxes[0].Width.ShouldBeGreaterThan(0);
      boxes[1].Width.ShouldBeGreaterThan(0);
      boxes[0].Width.ShouldBeGreaterThanOrEqualTo(5);
      boxes[1].Width.ShouldBeGreaterThanOrEqualTo(5);

      await Task.CompletedTask;
    }
  }

} // namespace TimeWarp.Terminal.Tests.FlexLayout.MinWidth
#endregion
