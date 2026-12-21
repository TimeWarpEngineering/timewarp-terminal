#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal-layout/timewarp-terminal-layout.csproj

#region Design
// Member documentation stays attached to its member inside this region.
#region Purpose
// Test column of rows (dashboard sketch)
#endregion

using TimeWarp.Flexbox;

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.FlexLayout.Nesting
{

  [TestTag("Layout")]
  public class LayoutNestingTests
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<LayoutNestingTests>();

    public static async Task Should_compose_column_of_rows()
    {
      Panel statusPanel = new PanelBuilder().Header("Status").Content("OK").Build();
      Panel versionPanel = new PanelBuilder().Header("Ver").Content("1.0").Build();
      Table table = new TableBuilder()
        .AddColumns("Msg")
        .AddRow("boot")
        .Build();

      Layout layout = new LayoutBuilder()
        .Direction(FlexDirection.Column)
        .Gap(1)
        .Row(layoutBuilder => layoutBuilder.Gap(2).Item(statusPanel).Item(versionPanel))
        .Row(layoutBuilder => layoutBuilder.Item(flexItemBuilder => flexItemBuilder.Grow(1), table))
        .Build();

      IReadOnlyList<LayoutBox> boxes = layout.CalculateBoxes(60);
      boxes.Count.ShouldBe(3);

      // First row: two panels side by side
      boxes[0].Y.ShouldBe(boxes[1].Y);
      boxes[0].X.ShouldBeLessThan(boxes[1].X);

      // Second row below
      boxes[2].Y.ShouldBeGreaterThan(boxes[0].Y);

      string[] lines = layout.Render(60);
      string joined = string.Join('\n', lines);
      joined.ShouldContain("Status");
      joined.ShouldContain("Ver");
      joined.ShouldContain("boot");

      await Task.CompletedTask;
    }
  }

} // namespace TimeWarp.Terminal.Tests.FlexLayout.Nesting
#endregion
