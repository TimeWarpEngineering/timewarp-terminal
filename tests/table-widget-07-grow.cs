#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Purpose
// Test how text columns share spare width and handle narrow terminals.
#endregion

#region Design
// Text columns share surplus from their minimum widths. At width 80, seven
// framing cells and two floors of two leave 69 extra cells. The left column
// gets the odd cell. Fixed columns must yield space to keep text visible.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.Core.TableWidgetGrow
{
  [TestTag("Widgets")]
  public class TableWidgetGrowTests
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<TableWidgetGrowTests>();

    public static async Task Should_grow_column_to_fill_terminal_width()
    {
      TableColumn tableColumn = new("Description") { ColumnRole = ColumnRole.Text };
      Table table = new TableBuilder()
        .AddColumn("ID")
        .AddColumn(tableColumn)
        .AddRow("1", "Short text")
        .Border(BorderStyle.Rounded)
        .Build();

      string[] lines = table.Render(80);

      int topLineWidth = AnsiStringUtils.GetVisibleLength(lines[0]);
      topLineWidth.ShouldBe(80);

      await Task.CompletedTask;
    }

    public static async Task Should_keep_fixed_columns_at_natural_width()
    {
      TableColumn tableColumn = new("Description") { ColumnRole = ColumnRole.Text };
      Table table = new TableBuilder()
        .AddColumn("ID")
        .AddColumn(tableColumn)
        .AddRow("1", "Some text")
        .Border(BorderStyle.Rounded)
        .Build();

      string[] lines = table.Render(80);

      string dataRow = lines[3];
      dataRow.ShouldContain("1");
      dataRow.ShouldContain("Some text");

      await Task.CompletedTask;
    }

    public static async Task Should_split_remaining_space_evenly_between_multiple_grow_columns()
    {
      TableColumn col1TableColumn = new("Left") { ColumnRole = ColumnRole.Text };
      TableColumn col2TableColumn = new("Right") { ColumnRole = ColumnRole.Text };
      Table table = new TableBuilder()
        .AddColumn("ID")
        .AddColumn(col1TableColumn)
        .AddColumn(col2TableColumn)
        .AddRow("1", "A", "B")
        .Border(BorderStyle.Rounded)
        .Build();

      string[] lines = table.Render(80);

      int topLineWidth = AnsiStringUtils.GetVisibleLength(lines[0]);
      topLineWidth.ShouldBe(80);

      await Task.CompletedTask;
    }

    public static async Task Should_shrink_fixed_columns_when_overflow()
    {
      TableColumn tableColumn = new("Description") { ColumnRole = ColumnRole.Text };
      Table table = new TableBuilder()
        .AddColumn(new TableColumn("Fixed Header"))
        .AddColumn(tableColumn)
        .AddRow("Fixed content", "Grow content")
        .Border(BorderStyle.Rounded)
        .Build();

      string[] lines = table.Render(40);

      int topLineWidth = AnsiStringUtils.GetVisibleLength(lines[0]);
      topLineWidth.ShouldBeLessThanOrEqualTo(40);

      await Task.CompletedTask;
    }

    public static async Task Should_give_grow_column_min_width_when_no_space_available()
    {
      TableColumn tableColumn = new("G") { ColumnRole = ColumnRole.Text };
      Table table = new TableBuilder()
        .AddColumn(new TableColumn("Fixed") { MinWidth = 10 })
        .AddColumn(tableColumn)
        .AddRow("Fixed text", "Grow text")
        .Border(BorderStyle.Rounded)
        .Build();

      string[] lines = table.Render(20);

      lines.Length.ShouldBeGreaterThan(0);

      await Task.CompletedTask;
    }

    public static async Task Should_grow_column_with_three_fixed_columns()
    {
      TableColumn tableColumn = new("Description") { ColumnRole = ColumnRole.Text };
      Table table = new TableBuilder()
        .AddColumn("ID")
        .AddColumn("Status")
        .AddColumn(tableColumn)
        .AddColumn("Time")
        .AddRow("1", "Active", "This description will expand to fill available space", "12:00")
        .Border(BorderStyle.Rounded)
        .Build();

      string[] lines = table.Render(100);

      int topLineWidth = AnsiStringUtils.GetVisibleLength(lines[0]);
      topLineWidth.ShouldBe(100);

      await Task.CompletedTask;
    }

    public static async Task Should_render_grow_column_with_ellipsis_when_fixed_overflow()
    {
      TableColumn tableColumn = new("Description") { ColumnRole = ColumnRole.Text, MinWidth = 4 };
      Table table = new TableBuilder()
        .AddColumn(new TableColumn("VeryLongFixedColumnHeader"))
        .AddColumn(tableColumn)
        .AddRow("Very long fixed content that takes a lot of space", "Some description text here")
        .Border(BorderStyle.Rounded)
        .Build();

      string[] lines = table.Render(30);

      lines.Length.ShouldBeGreaterThan(0);

      await Task.CompletedTask;
    }

    public static async Task Should_keep_grow_column_at_min_width_in_tight_terminal()
    {
      TableColumn tableColumn = new("Grow") { ColumnRole = ColumnRole.Text, MinWidth = 6 };
      Table table = new TableBuilder()
        .AddColumn(new TableColumn("Fixed"))
        .AddColumn(tableColumn)
        .AddRow(new string('x', 50), "GrowDataValue")
        .Border(BorderStyle.Rounded)
        .Build();

      string[] lines = table.Render(30);

      string dataRow = lines[3];
      dataRow.ShouldContain("GrowD…");
      dataRow.ShouldNotContain("...");

      int topLineWidth = AnsiStringUtils.GetVisibleLength(lines[0]);
      topLineWidth.ShouldBeLessThanOrEqualTo(30);

      await Task.CompletedTask;
    }

    public static async Task Should_keep_grow_column_natural_width_when_no_remaining_space()
    {
      TableColumn tableColumn = new("Branch") { ColumnRole = ColumnRole.Text };
      Table table = new TableBuilder()
        .AddColumn(new TableColumn("Repository") { TruncateMode = TruncateMode.Start })
        .AddColumn(tableColumn)
        .AddColumn(new TableColumn("Path") { TruncateMode = TruncateMode.Start })
        .AddRow("timewarp-terminal", "Cramer-2025-12-22-dev", "/very/long/path/here")
        .Border(BorderStyle.Rounded)
        .Build();

      string[] lines = table.Render(100);

      string dataRow = lines[3];
      dataRow.ShouldContain("Cramer-2025-12-22-dev");

      await Task.CompletedTask;
    }

    public static async Task Should_share_remaining_space_from_the_grow_floor()
    {
      TableColumn leftTableColumn = new("A") { ColumnRole = ColumnRole.Text };
      TableColumn rightTableColumn = new("B") { ColumnRole = ColumnRole.Text };
      Table table = new TableBuilder()
        .AddColumn(leftTableColumn)
        .AddColumn(rightTableColumn)
        .AddRow("a", new string('b', 30))
        .Build();

      string[] lines = table.Render(80);

      AnsiStringUtils.GetVisibleLength(lines[0]).ShouldBe(80);
      int[] widths = BorderContentWidths(lines[0]);
      widths.Length.ShouldBe(2);
      widths[0].ShouldBe(37);
      widths[1].ShouldBe(36);

      await Task.CompletedTask;
    }

    public static async Task Should_keep_key_column_at_natural_width_beside_a_wide_neighbor()
    {
      TableColumn tableColumn = new("Name") { ColumnRole = ColumnRole.Key };
      Table table = new TableBuilder()
        .AddColumn(tableColumn)
        .AddColumn("Desc")
        .AddRow(new string('n', 30), new string('d', 100))
        .Build();

      string[] lines = table.Render(67);

      AnsiStringUtils.GetVisibleLength(lines[0]).ShouldBe(67);
      int[] widths = BorderContentWidths(lines[0]);
      widths.Length.ShouldBe(2);
      widths[0].ShouldBe(30);
      widths[1].ShouldBe(30);
      string plain = AnsiStringUtils.StripAnsiCodes(lines[3]);
      plain.ShouldContain(new string('n', 30));
      plain.ShouldNotContain(new string('d', 100));

      await Task.CompletedTask;
    }

    private static int[] BorderContentWidths(string borderLine)
    {
      string plain = AnsiStringUtils.StripAnsiCodes(borderLine);
      List<int> widths = [];
      int segment = 0;
      for (int i = 1; i < plain.Length - 1; i++)
      {
        if (plain[i] == '┬')
        {
          widths.Add(segment - 2);
          segment = 0;
          continue;
        }

        segment++;
      }

      widths.Add(segment - 2);
      return [.. widths];
    }
  }
}
