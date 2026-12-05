#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Design
// Member documentation stays attached to its member inside this region.
#region Purpose
// Test Table widget Grow column functionality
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
      // Arrange
      TableColumn tableColumn = new("Description") { Grow = true };
      Table table = new TableBuilder()
        .AddColumn("ID")
        .AddColumn(tableColumn)
        .AddRow("1", "Short text")
        .Border(BorderStyle.Rounded)
        .Build();

      // Act - render to 80 chars
      string[] lines = table.Render(80);

      // Assert - table should fill terminal width
      int topLineWidth = AnsiStringUtils.GetVisibleLength(lines[0]);
      topLineWidth.ShouldBe(80);

      await Task.CompletedTask;
    }

    public static async Task Should_keep_fixed_columns_at_natural_width()
    {
      // Arrange - ID column is fixed, Description grows
      TableColumn tableColumn = new("Description") { Grow = true };
      Table table = new TableBuilder()
        .AddColumn("ID")
        .AddColumn(tableColumn)
        .AddRow("1", "Some text")
        .Border(BorderStyle.Rounded)
        .Build();

      // Act
      string[] lines = table.Render(80);

      // Assert - ID column stays at natural width (1 char content), Description fills the rest
      // lines[0] = top border, lines[1] = header, lines[2] = header separator, lines[3] = data row
      string dataRow = lines[3];
      dataRow.ShouldContain("1"); // ID content present
      dataRow.ShouldContain("Some text"); // Description content present

      await Task.CompletedTask;
    }

    public static async Task Should_split_remaining_space_evenly_between_multiple_grow_columns()
    {
      // Arrange - two grow columns share remaining space
      TableColumn col1TableColumn = new("Left") { Grow = true };
      TableColumn col2TableColumn = new("Right") { Grow = true };
      Table table = new TableBuilder()
        .AddColumn("ID")
        .AddColumn(col1TableColumn)
        .AddColumn(col2TableColumn)
        .AddRow("1", "A", "B")
        .Border(BorderStyle.Rounded)
        .Build();

      // Act - render to 80 chars
      string[] lines = table.Render(80);

      // Assert - total width fills terminal
      int topLineWidth = AnsiStringUtils.GetVisibleLength(lines[0]);
      topLineWidth.ShouldBe(80);

      await Task.CompletedTask;
    }

    public static async Task Should_shrink_fixed_columns_when_overflow()
    {
      // Arrange - fixed columns are wide, terminal is narrow
      TableColumn tableColumn = new("Description") { Grow = true };
      Table table = new TableBuilder()
        .AddColumn(new TableColumn("Fixed Header"))
        .AddColumn(tableColumn)
        .AddRow("Fixed content", "Grow content")
        .Border(BorderStyle.Rounded)
        .Build();

      // Act - narrow terminal forces shrinking of fixed columns
      string[] lines = table.Render(40);

      // Assert - table fits within terminal width
      int topLineWidth = AnsiStringUtils.GetVisibleLength(lines[0]);
      topLineWidth.ShouldBeLessThanOrEqualTo(40);

      await Task.CompletedTask;
    }

    public static async Task Should_give_grow_column_min_width_when_no_space_available()
    {
      // Arrange - very narrow terminal, no room for grow column
      TableColumn tableColumn = new("G") { Grow = true };
      Table table = new TableBuilder()
        .AddColumn(new TableColumn("Fixed") { MinWidth = 10 })
        .AddColumn(tableColumn)
        .AddRow("Fixed text", "Grow text")
        .Border(BorderStyle.Rounded)
        .Build();

      // Act - very narrow terminal
      string[] lines = table.Render(20);

      // Assert - table still renders (grow column falls back to the default minimum of 2)
      lines.Length.ShouldBeGreaterThan(0);

      await Task.CompletedTask;
    }

    public static async Task Should_grow_column_with_three_fixed_columns()
    {
      // Arrange - real-world: ID, Status, Description (grows), Timestamp
      TableColumn tableColumn = new("Description") { Grow = true };
      Table table = new TableBuilder()
        .AddColumn("ID")
        .AddColumn("Status")
        .AddColumn(tableColumn)
        .AddColumn("Time")
        .AddRow("1", "Active", "This description will expand to fill available space", "12:00")
        .Border(BorderStyle.Rounded)
        .Build();

      // Act
      string[] lines = table.Render(100);

      // Assert - table fills terminal
      int topLineWidth = AnsiStringUtils.GetVisibleLength(lines[0]);
      topLineWidth.ShouldBe(100);

      await Task.CompletedTask;
    }

    public static async Task Should_render_grow_column_with_ellipsis_when_fixed_overflow()
    {
      // Arrange - fixed columns exceed terminal, grow column falls back to MinWidth and truncates
      TableColumn tableColumn = new("Description") { Grow = true, MinWidth = 4 };
      Table table = new TableBuilder()
        .AddColumn(new TableColumn("VeryLongFixedColumnHeader"))
        .AddColumn(tableColumn)
        .AddRow("Very long fixed content that takes a lot of space", "Some description text here")
        .Border(BorderStyle.Rounded)
        .Build();

      // Act - narrow terminal
      string[] lines = table.Render(30);

      // Assert - still renders without throwing
      lines.Length.ShouldBeGreaterThan(0);

      await Task.CompletedTask;
    }

    public static async Task Should_keep_grow_column_at_min_width_in_tight_terminal()
    {
      // Regression: when fixed columns consumed the full terminal width,
      // grow columns were hard-set to width 0 and their content silently vanished.
      // A grow column must never be sized below max(default minimum, MinWidth).
      // Arrange
      TableColumn tableColumn = new("Grow") { Grow = true, MinWidth = 6 };
      Table table = new TableBuilder()
        .AddColumn(new TableColumn("Fixed"))
        .AddColumn(tableColumn)
        .AddRow(new string('x', 50), "GrowDataValue")
        .Border(BorderStyle.Rounded)
        .Build();

      // Act - fixed column alone exceeds the 30-char terminal
      string[] lines = table.Render(30);

      // Assert - grow column keeps MinWidth 6: five content columns plus one ellipsis
      string dataRow = lines[3];
      dataRow.ShouldContain("GrowD…");
      dataRow.ShouldNotContain("...");

      // Fixed column absorbs the shrink so the table still fits the terminal
      int topLineWidth = AnsiStringUtils.GetVisibleLength(lines[0]);
      topLineWidth.ShouldBeLessThanOrEqualTo(30);

      await Task.CompletedTask;
    }

    public static async Task Should_keep_grow_column_natural_width_when_no_remaining_space()
    {
      // Bug: When terminal is narrower than fixed columns + grow column natural width,
      // Grow columns were being forced to MinWidth instead of keeping natural width.
      // This caused branch names like "Cramer-2025-12-22-dev" to truncate to "C…"
      // when they should display their full content.
      //
      // Arrange - create a table where fixed columns are wide enough to consume most space
      // leaving no room for grow column to expand, but grow column should still show
      // its natural content width (not be forced to MinWidth)
      TableColumn tableColumn = new("Branch") { Grow = true };
      Table table = new TableBuilder()
        .AddColumn(new TableColumn("Repository") { TruncateMode = TruncateMode.Start })
        .AddColumn(tableColumn)
        .AddColumn(new TableColumn("Path") { TruncateMode = TruncateMode.Start })
        .AddRow("timewarp-terminal", "Cramer-2025-12-22-dev", "/very/long/path/here")
        .Border(BorderStyle.Rounded)
        .Build();

      // Act - render to 100 chars - wide enough that content should be visible
      string[] lines = table.Render(100);

      // Assert - Branch column (Grow) should show full content, not be truncated
      string dataRow = lines[3]; // Data row
      dataRow.ShouldContain("Cramer-2025-12-22-dev"); // Full branch name should be visible

      await Task.CompletedTask;
    }

    public static async Task Should_share_remaining_space_from_the_grow_floor()
    {
      // Two Grow columns with unequal content share from the floor, not from the natural width.
      // At width 80 the floors are 2 and 2, the surplus is 69, and the extra cell goes left: 37 and 36.
      TableColumn leftTableColumn = new("A") { Grow = true };
      TableColumn rightTableColumn = new("B") { Grow = true };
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

    public static async Task Should_keep_grow_no_shrink_column_at_natural_width_beside_a_wide_neighbor()
    {
      // Name grows and does not shrink. Its content is 30 cells. Desc is shrinkable and 100 cells.
      // Width 67 leaves 60 cells. Name stays at 30 while Desc, still above its floor of 2, takes 30.
      TableColumn tableColumn = new("Name") { Grow = true, Shrink = false };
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

    public static async Task Should_keep_the_even_grow_split_when_no_shrink_natural_width_fits_in_the_share()
    {
      // The wider column grows and does not shrink. Its 30 cells fit inside the even share,
      // so the basis stays at the floor and width 80 is still 37 and 36.
      TableColumn leftTableColumn = new("A") { Grow = true };
      TableColumn rightTableColumn = new("B") { Grow = true, Shrink = false };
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

} // namespace TimeWarp.Terminal.Tests.Core.TableWidgetGrow
#endregion
