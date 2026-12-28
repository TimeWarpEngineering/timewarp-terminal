#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Purpose
// Test Table widget with styled content (ANSI colors)
#endregion

#region Design
// ANSI styling survives rendering and contributes zero cells to column widths.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.Core.TableWidgetStyling
{
  [TestTag("Widgets")]
  public class TableWidgetStylingTests
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<TableWidgetStylingTests>();

    public static async Task Should_render_styled_cell_content()
    {
      string styledValue = $"{AnsiColors.Red}Error{AnsiColors.Reset}";
      Table table = new TableBuilder()
        .AddColumn("Status")
        .AddRow(styledValue)
        .Build();

      string[] lines = table.Render(40);

      lines[3].ShouldContain(AnsiColors.Red);
      lines[3].ShouldContain("Error");
      lines[3].ShouldContain(AnsiColors.Reset);

      await Task.CompletedTask;
    }

    public static async Task Should_calculate_column_width_correctly_with_ansi_codes()
    {
      string styledValue = $"{AnsiColors.Red}Error{AnsiColors.Reset}";
      Table table = new TableBuilder()
        .AddColumn("Status")
        .AddRow(styledValue)
        .Build();

      string[] lines = table.Render(40);

      lines[1].ShouldContain("Status");

      string contentLine = TimeWarp.Terminal.AnsiStringUtils.StripAnsiCodes(lines[3]);
      contentLine.ShouldContain("Error ");

      await Task.CompletedTask;
    }

    public static async Task Should_render_styled_header_text()
    {
      TableColumn tableColumn = new($"{AnsiColors.Yellow}Important{AnsiColors.Reset}");
      Table table = new TableBuilder()
        .AddColumn(tableColumn)
        .AddRow("Value")
        .Build();

      string[] lines = table.Render(40);

      lines[1].ShouldContain(AnsiColors.Yellow);
      lines[1].ShouldContain("Important");
      lines[1].ShouldContain(AnsiColors.Reset);

      await Task.CompletedTask;
    }

    public static async Task Should_handle_multiple_styled_cells_in_same_row()
    {
      string green = $"{AnsiColors.Green}OK{AnsiColors.Reset}";
      string red = $"{AnsiColors.Red}FAIL{AnsiColors.Reset}";
      Table table = new TableBuilder()
        .AddColumn("Test 1")
        .AddColumn("Test 2")
        .AddRow(green, red)
        .Build();

      string[] lines = table.Render(40);

      string dataRow = lines[3];
      dataRow.ShouldContain(AnsiColors.Green);
      dataRow.ShouldContain("OK");
      dataRow.ShouldContain(AnsiColors.Red);
      dataRow.ShouldContain("FAIL");

      await Task.CompletedTask;
    }

    public static async Task Should_truncate_long_content_with_ellipsis()
    {
      TableColumn tableColumn = new("Description")
      {
        MaxWidth = 10
      };
      Table table = new TableBuilder()
        .AddColumn(tableColumn)
        .AddRow("This is a very long description that should be truncated")
        .Build();

      string[] lines = table.Render(40);

      string dataRow = lines[3];
      string plain = TimeWarp.Terminal.AnsiStringUtils.StripAnsiCodes(dataRow);
      plain.ShouldContain("This is a…");
      plain.ShouldNotContain("...");
      TimeWarp.Terminal.AnsiStringUtils.GetVisibleLength(dataRow).ShouldBe(14);

      dataRow.ShouldNotContain("truncated");

      await Task.CompletedTask;
    }

    public static async Task Should_preserve_color_when_truncating_with_End_mode()
    {
      TableColumn tableColumn = new("Description")
      {
        MaxWidth = 10
      };
      string styled = $"{AnsiColors.Red}This is a long red value{AnsiColors.Reset}";
      Table table = new TableBuilder()
        .AddColumn(tableColumn)
        .AddRow(styled)
        .Build();

      string[] lines = table.Render(40);
      string dataRow = lines[3];

      dataRow.ShouldContain(AnsiColors.Red + "This is a");
      dataRow.ShouldContain(AnsiColors.Reset + "…");
      dataRow.ShouldNotContain("...");
      TimeWarp.Terminal.AnsiStringUtils.StripAnsiCodes(dataRow).ShouldContain("This is a…");
      TimeWarp.Terminal.AnsiStringUtils.GetVisibleLength(dataRow).ShouldBe(14);

      await Task.CompletedTask;
    }

    public static async Task Should_replay_color_opened_before_cut_when_truncating_with_Start_mode()
    {
      TableColumn tableColumn = new("Path")
      {
        MaxWidth = 10,
        TruncateMode = TruncateMode.Start
      };
      string styled = $"prefix text {AnsiColors.Red}red tail{AnsiColors.Reset}";
      Table table = new TableBuilder()
        .AddColumn(tableColumn)
        .AddRow(styled)
        .Build();

      string[] lines = table.Render(40);
      string dataRow = lines[3];

      dataRow.ShouldContain("… " + AnsiColors.Red + "red tail");
      dataRow.ShouldContain("red tail" + AnsiColors.Reset);
      dataRow.ShouldNotContain("...");
      TimeWarp.Terminal.AnsiStringUtils.StripAnsiCodes(dataRow).ShouldContain("… red tail");
      TimeWarp.Terminal.AnsiStringUtils.GetVisibleLength(dataRow).ShouldBe(14);

      await Task.CompletedTask;
    }

    public static async Task Should_keep_foreground_after_border_reset_when_writing_table_with_color()
    {
      using TestTerminal testTerminal = new() { WindowWidth = 40 };

      testTerminal.WriteTable(
        tableBuilder => tableBuilder
          .AddColumn("Name")
          .AddRow("Foo")
          .BorderColor(AnsiColors.Yellow),
        ConsoleColor.Cyan);

      testTerminal.Output.ShouldContain(AnsiColors.Yellow);
      testTerminal.Output.ShouldContain(AnsiColors.Reset + AnsiColors.BrightCyan);
      testTerminal.Output.ShouldContain("Foo");

      await Task.CompletedTask;
    }

    public static async Task Should_handle_empty_cells()
    {
      Table table = new TableBuilder()
        .AddColumn("A")
        .AddColumn("B")
        .AddColumn("C")
        .AddRow("1", "", "3")
        .Build();

      string[] lines = table.Render(40);

      lines[3].ShouldContain("1");
      lines[3].ShouldContain("3");

      await Task.CompletedTask;
    }

    public static async Task Should_handle_fewer_cells_than_columns()
    {
      Table table = new TableBuilder()
        .AddColumn("A")
        .AddColumn("B")
        .AddColumn("C")
        .AddRow("1")
        .Build();

      string[] lines = table.Render(40);

      lines[3].ShouldContain("1");

      await Task.CompletedTask;
    }

    public static async Task Should_handle_null_cell_values()
    {
      Table table = new TableBuilder()
        .AddColumn("A")
        .AddColumn("B")
        .AddRow("1", null!)
        .Build();

      string[] lines = table.Render(40);

      lines[3].ShouldContain("1");

      await Task.CompletedTask;
    }
  }
}
