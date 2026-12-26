#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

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

    public static async Task Should_size_nested_columns_and_unstretched_children_to_content()
    {
      Layout layout = new LayoutBuilder()
        .Direction(FlexDirection.Row)
        .Column(columnLayoutBuilder => columnLayoutBuilder
          .Item("short")
          .Row(rowLayoutBuilder => rowLayoutBuilder.Gap(2).Item("Hello").Item("world")))
        .Item("!")
        .Build();

      IReadOnlyList<LayoutBox> boxes = layout.CalculateBoxes(40);
      boxes[0].Width.ShouldBe(12);
      boxes[3].X.ShouldBe(12);
      layout.Render(40)[1].TrimEnd().ShouldBe("Hello  world");

      Layout columnLayout = new LayoutBuilder()
        .AlignItems(Align.FlexStart)
        .Item("Hello world")
        .Column(columnLayoutBuilder => columnLayoutBuilder.Item("nested").Item("text"))
        .Build();

      columnLayout.CalculateBoxes(40)[0].Width.ShouldBe(11);
      columnLayout.CalculateBoxes(40)[2].Width.ShouldBe(6);
      columnLayout.CalculateBoxes(4)[0].Width.ShouldBe(4);
      columnLayout.CalculateBoxes(4)[1].Width.ShouldBe(4);

      await Task.CompletedTask;
    }

    public static async Task Should_respect_basis_in_nested_rows_and_unstretched_columns()
    {
      Layout rowLayout = new LayoutBuilder()
        .Direction(FlexDirection.Row)
        .Row(layoutBuilder => layoutBuilder.Item(flexItemBuilder => flexItemBuilder.Basis(20), "abc"))
        .Item("!")
        .Build();

      IReadOnlyList<LayoutBox> boxes = rowLayout.CalculateBoxes(40);
      boxes[0].Width.ShouldBe(20);
      boxes[1].X.ShouldBe(20);

      Layout columnLayout = new LayoutBuilder()
        .AlignItems(Align.FlexStart)
        .Item(flexItemBuilder => flexItemBuilder.Basis(10), "abc")
        .Build();

      columnLayout.CalculateBoxes(40)[0].Width.ShouldBe(10);
      columnLayout.CalculateBoxes(6)[0].Width.ShouldBe(6);

      await Task.CompletedTask;
    }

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
