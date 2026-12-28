#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Purpose
// Test Table widget with emoji content
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.Core.TableWidgetEmoji
{
  [TestTag("Widgets")]
  public class TableWidgetEmojiTests
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<TableWidgetEmojiTests>();

    public static async Task Should_render_table_with_emoji_in_cells_aligned()
    {
      Table table = new TableBuilder()
        .AddColumn("Info")
        .AddColumn("Value")
        .AddRow("📍 Location", "Dallas, United States")
        .AddRow("🌡️ Temperature", "25.2°C (77.4°F)")
        .AddRow("☁️ Condition", "Overcast")
        .Build();

      string[] lines = table.Render(80);

      int topWidth = AnsiStringUtils.GetVisibleLength(lines[0]);
      int separatorWidth = AnsiStringUtils.GetVisibleLength(lines[2]);
      int bottomWidth = AnsiStringUtils.GetVisibleLength(lines[^1]);

      topWidth.ShouldBe(separatorWidth);
      topWidth.ShouldBe(bottomWidth);

      for (int i = 1; i < lines.Length - 1; i++)
      {
        AnsiStringUtils.GetVisibleLength(lines[i]).ShouldBe(topWidth);
      }

      await Task.CompletedTask;
    }

    public static async Task Should_render_table_with_emoji_headers_aligned()
    {
      Table table = new TableBuilder()
        .AddColumn("📍 Location")
        .AddColumn("🌡️ Temp")
        .AddRow("Dallas", "25°C")
        .AddRow("London", "12°C")
        .Build();

      string[] lines = table.Render(80);

      int topWidth = AnsiStringUtils.GetVisibleLength(lines[0]);
      int bottomWidth = AnsiStringUtils.GetVisibleLength(lines[^1]);

      topWidth.ShouldBe(bottomWidth);

      for (int i = 1; i < lines.Length - 1; i++)
      {
        AnsiStringUtils.GetVisibleLength(lines[i]).ShouldBe(topWidth);
      }

      await Task.CompletedTask;
    }

    public static async Task Should_render_table_without_emoji_unchanged()
    {
      Table table = new TableBuilder()
        .AddColumn("Name")
        .AddColumn("Value")
        .AddRow("Foo", "123")
        .AddRow("Bar", "456")
        .Build();

      string[] lines = table.Render(40);

      int topWidth = AnsiStringUtils.GetVisibleLength(lines[0]);
      int bottomWidth = AnsiStringUtils.GetVisibleLength(lines[^1]);

      topWidth.ShouldBe(bottomWidth);

      for (int i = 1; i < lines.Length - 1; i++)
      {
        AnsiStringUtils.GetVisibleLength(lines[i]).ShouldBe(topWidth);
      }

      await Task.CompletedTask;
    }
  }
}
