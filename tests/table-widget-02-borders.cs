#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Purpose
// Test Table widget border styles
#endregion

#region Design
// A bordered single-row table uses five lines including the header separator.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.Core.TableWidgetBorders
{
  [TestTag("Widgets")]
  public class TableWidgetBorderTests
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<TableWidgetBorderTests>();

    public static async Task Should_render_table_with_rounded_border()
    {
      Table table = new TableBuilder()
        .AddColumn("A")
        .AddColumn("B")
        .AddRow("1", "2")
        .Border(BorderStyle.Rounded)
        .Build();

      string[] lines = table.Render(40);

      lines.Length.ShouldBe(5);
      lines[0].ShouldContain("╭");
      lines[0].ShouldContain("╮");
      lines[0].ShouldContain("┬");
      lines[4].ShouldContain("╰");
      lines[4].ShouldContain("╯");

      await Task.CompletedTask;
    }

    public static async Task Should_render_table_with_square_border()
    {
      Table table = new TableBuilder()
        .AddColumn("A")
        .AddColumn("B")
        .AddRow("1", "2")
        .Border(BorderStyle.Square)
        .Build();

      string[] lines = table.Render(40);

      lines.Length.ShouldBe(5);
      lines[0].ShouldContain("┌");
      lines[0].ShouldContain("┐");
      lines[0].ShouldContain("┬");
      lines[2].ShouldContain("├");
      lines[2].ShouldContain("┼");
      lines[2].ShouldContain("┤");
      lines[4].ShouldContain("└");
      lines[4].ShouldContain("┘");
      lines[4].ShouldContain("┴");

      await Task.CompletedTask;
    }

    public static async Task Should_render_table_with_double_border()
    {
      Table table = new TableBuilder()
        .AddColumn("A")
        .AddColumn("B")
        .AddRow("1", "2")
        .Border(BorderStyle.Doubled)
        .Build();

      string[] lines = table.Render(40);

      lines.Length.ShouldBe(5);
      lines[0].ShouldContain("╔");
      lines[0].ShouldContain("╗");
      lines[0].ShouldContain("═");
      lines[0].ShouldContain("╦");
      lines[1].ShouldContain("║");
      lines[2].ShouldContain("╠");
      lines[2].ShouldContain("╬");
      lines[2].ShouldContain("╣");
      lines[4].ShouldContain("╚");
      lines[4].ShouldContain("╝");
      lines[4].ShouldContain("╩");

      await Task.CompletedTask;
    }

    public static async Task Should_render_table_with_heavy_border()
    {
      Table table = new TableBuilder()
        .AddColumn("A")
        .AddColumn("B")
        .AddRow("1", "2")
        .Border(BorderStyle.Heavy)
        .Build();

      string[] lines = table.Render(40);

      lines.Length.ShouldBe(5);
      lines[0].ShouldContain("┏");
      lines[0].ShouldContain("┓");
      lines[0].ShouldContain("━");
      lines[0].ShouldContain("┳");
      lines[1].ShouldContain("┃");
      lines[2].ShouldContain("┣");
      lines[2].ShouldContain("╋");
      lines[2].ShouldContain("┫");
      lines[4].ShouldContain("┗");
      lines[4].ShouldContain("┛");
      lines[4].ShouldContain("┻");

      await Task.CompletedTask;
    }

    public static async Task Should_render_table_without_border_when_style_is_none()
    {
      Table table = new TableBuilder()
        .AddColumn("Name")
        .AddColumn("Value")
        .AddRow("Foo", "123")
        .AddRow("Bar", "456")
        .Border(BorderStyle.None)
        .Build();

      string[] lines = table.Render(40);

      lines.Length.ShouldBe(3);
      lines[0].ShouldContain("Name");
      lines[0].ShouldContain("Value");
      lines[0].ShouldNotContain("│");
      lines[0].ShouldNotContain("┌");
      lines[1].ShouldContain("Foo");
      lines[1].ShouldContain("123");
      lines[2].ShouldContain("Bar");
      lines[2].ShouldContain("456");

      await Task.CompletedTask;
    }

    public static async Task Should_render_table_with_border_color()
    {
      Table table = new TableBuilder()
        .AddColumn("Name")
        .AddRow("Test")
        .BorderColor(AnsiColors.Cyan)
        .Build();

      string[] lines = table.Render(40);

      lines[0].ShouldContain(AnsiColors.Cyan);
      lines[0].ShouldContain(AnsiColors.Reset);
      lines[1].ShouldContain(AnsiColors.Cyan);
      lines[4].ShouldContain(AnsiColors.Cyan);

      await Task.CompletedTask;
    }
  }
}
