#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Design
// Member documentation stays attached to its member inside this region.
#region Purpose
// Test Table column shrinking and drop order.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.Core.TableWidgetShrinkDrop
{

  [TestTag("Widgets")]
  public class TableWidgetShrinkDropTests
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<TableWidgetShrinkDropTests>();

    public static async Task Should_keep_no_shrink_column_at_natural_width()
    {
      // Arrange - Name is 5 columns ("Alpha") and must not shrink; Description is the overflow.
      Table table = new TableBuilder()
        .AddColumn(new TableColumn("Name") { ColumnRole = ColumnRole.Key })
        .AddColumn("Description")
        .AddRow("Alpha", new string('x', 80))
        .Build();

      // Act
      string[] lines = table.Render(24);

      // Assert - first content segment is 5 columns plus 2 padding, so the junction sits at index 8.
      AnsiStringUtils.GetVisibleLength(lines[0]).ShouldBeLessThanOrEqualTo(24);
      lines[0].IndexOf('┬').ShouldBe(8);
      string plain = AnsiStringUtils.StripAnsiCodes(lines[3]);
      plain.ShouldContain("Alpha");
      plain.ShouldContain("…");

      await Task.CompletedTask;
    }

    public static async Task Should_drop_highest_priority_first()
    {
      // Arrange - each column is 10 wide. Three columns need 40; 28 fits two (27) and not three.
      // The higher priority is the middle column, so a rightmost-first rule would keep it.
      Table table = PriorityTable(bColumnDrop: ColumnDrop.First, cColumnDrop: ColumnDrop.Last);

      // Act
      string header = Header(table.Render(28));

      // Assert - First leaves before Last.
      header.ShouldContain("AAAAAAAAAA");
      header.ShouldNotContain("BBBBBBBBBB");
      header.ShouldContain("CCCCCCCCCC");

      await Task.CompletedTask;
    }

    public static async Task Should_drop_rightmost_column_when_priorities_tie()
    {
      // Arrange - equal priorities. 28 fits two columns and not three.
      Table table = PriorityTable(bColumnDrop: ColumnDrop.Last, cColumnDrop: ColumnDrop.Last);

      // Act
      string header = Header(table.Render(28));

      // Assert
      header.ShouldContain("AAAAAAAAAA");
      header.ShouldContain("BBBBBBBBBB");
      header.ShouldNotContain("CCCCCCCCCC");

      await Task.CompletedTask;
    }

    public static async Task Should_show_dropped_column_again_at_a_wider_width()
    {
      // Arrange
      Table table = PriorityTable(bColumnDrop: ColumnDrop.Last, cColumnDrop: ColumnDrop.First);

      // Act
      string[] narrow = table.Render(16);
      string[] wide = table.Render(80);

      // Assert - 16 fits only A (14). The wide render shows every column, and the row is unchanged.
      Header(narrow).ShouldContain("AAAAAAAAAA");
      Header(narrow).ShouldNotContain("BBBBBBBBBB");
      Header(narrow).ShouldNotContain("CCCCCCCCCC");
      Header(wide).ShouldContain("AAAAAAAAAA");
      Header(wide).ShouldContain("BBBBBBBBBB");
      Header(wide).ShouldContain("CCCCCCCCCC");
      table.Columns.Count.ShouldBe(3);
      table.Rows.Count.ShouldBe(1);
      table.Rows[0][0].ShouldBe("AAAAAAAAAA");
      table.Rows[0][1].ShouldBe("BBBBBBBBBB");
      table.Rows[0][2].ShouldBe("CCCCCCCCCC");

      await Task.CompletedTask;
    }

    public static async Task Should_shrink_when_every_column_refuses_to_shrink()
    {
      // Arrange - neither column can shrink or drop, and the natural row is wider than 20.
      string left = new('a', 40);
      string right = new('b', 40);
      Table table = new TableBuilder()
        .AddColumn(new TableColumn("LeftCol") { ColumnRole = ColumnRole.Key })
        .AddColumn(new TableColumn("RightCol") { ColumnRole = ColumnRole.Key })
        .AddRow(left, right)
        .Build();

      // Act
      string[] lines = table.Render(20);

      // Assert - the fallback shrink keeps the table inside the terminal and both columns stay.
      AnsiStringUtils.GetVisibleLength(lines[0]).ShouldBeLessThanOrEqualTo(20);
      lines[0].ShouldContain("┬");
      string plain = AnsiStringUtils.StripAnsiCodes(lines[3]);
      plain.ShouldContain("…");
      plain.ShouldNotContain(left);
      plain.ShouldNotContain(right);
      table.Rows[0][0].ShouldBe(left);
      table.Rows[0][1].ShouldBe(right);

      await Task.CompletedTask;
    }

    public static async Task Should_keep_fixed_columns_drop_the_rest_when_narrow_and_show_all_when_wide()
    {
      // Arrange - Id and Name never shrink. Note grows. Extra is the only droppable column.
      // Natural widths: 2 + 6 + 4 + 10. With chrome, 35 exceeds 30 and 22 fits after Extra leaves.
      Table table = new TableBuilder()
        .AddColumn(new TableColumn("Id") { ColumnRole = ColumnRole.Key })
        .AddColumn(new TableColumn("Name") { ColumnRole = ColumnRole.Key })
        .AddColumn(new TableColumn("Note") { ColumnRole = ColumnRole.Text })
        .AddColumn(new TableColumn("ExtraExtra") { ColumnDrop = ColumnDrop.Last })
        .AddRow("7", "Widget", "Note", "ExtraExtra")
        .Build();

      // Act
      string[] narrow = table.Render(30);
      string[] wide = table.Render(80);

      // Assert
      AnsiStringUtils.GetVisibleLength(narrow[0]).ShouldBe(30);
      string narrowHeader = Header(narrow);
      narrowHeader.ShouldContain("Id");
      narrowHeader.ShouldContain("Name");
      narrowHeader.ShouldContain("Note");
      narrowHeader.ShouldNotContain("ExtraExtra");
      string narrowData = AnsiStringUtils.StripAnsiCodes(narrow[3]);
      narrowData.ShouldContain("7");
      narrowData.ShouldContain("Widget");
      narrowData.ShouldContain("Note");
      AnsiStringUtils.GetVisibleLength(wide[0]).ShouldBe(80);
      Header(wide).ShouldContain("ExtraExtra");
      table.Columns.Count.ShouldBe(4);
      table.Rows[0][3].ShouldBe("ExtraExtra");

      await Task.CompletedTask;
    }

    public static async Task Should_shrink_the_no_shrink_column_only_after_the_floor_is_held()
    {
      // Id is no-shrink and 30 wide. Desc may shrink and its floor is 20. Width 50 leaves 43 for cells.
      // Desc stays at 20 and Id takes the other 23, instead of both being squeezed by their basis.
      Table table = new TableBuilder()
        .AddColumn(new TableColumn("Id") { ColumnRole = ColumnRole.Key })
        .AddColumn(new TableColumn("Desc") { MinWidth = 20 })
        .AddRow(new string('i', 30), new string('d', 100))
        .Build();

      string[] lines = table.Render(50);

      AnsiStringUtils.GetVisibleLength(lines[0]).ShouldBe(50);
      int[] widths = BorderContentWidths(lines[0]);
      widths.Length.ShouldBe(2);
      widths[0].ShouldBe(23);
      widths[1].ShouldBe(20);
      string plain = AnsiStringUtils.StripAnsiCodes(lines[3]);
      plain.ShouldContain(new string('i', 22) + "…");
      plain.ShouldNotContain(new string('i', 30));
      plain.ShouldNotContain(new string('d', 100));

      await Task.CompletedTask;
    }

    public static async Task Should_keep_one_column_when_every_column_is_droppable()
    {
      // Each column is 10 wide. Width 10 cannot fit one column at its natural width (14 with chrome).
      // The higher priority leaves, and the remaining column shrinks into the terminal.
      Table table = new TableBuilder()
        .AddColumn(new TableColumn("AAAAAAAAAA") { ColumnDrop = ColumnDrop.Last })
        .AddColumn(new TableColumn("BBBBBBBBBB") { ColumnDrop = ColumnDrop.First })
        .AddRow("AAAAAAAAAA", "BBBBBBBBBB")
        .Build();

      string[] lines = table.Render(10);

      AnsiStringUtils.GetVisibleLength(lines[0]).ShouldBe(10);
      string header = Header(lines);
      header.ShouldContain("AAAAA");
      header.ShouldNotContain("BBBBBBBBBB");
      table.Columns.Count.ShouldBe(2);
      table.Rows[0][1].ShouldBe("BBBBBBBBBB");

      await Task.CompletedTask;
    }

    public static async Task Should_render_nothing_when_chrome_exceeds_the_terminal()
    {
      Table table = new TableBuilder()
        .AddColumn("Name")
        .AddRow("A")
        .Build();

      string[] lines = table.Render(3);

      lines.Length.ShouldBe(0);
      table.Columns.Count.ShouldBe(1);

      await Task.CompletedTask;
    }

    public static async Task Should_render_nothing_when_one_cell_per_column_does_not_fit()
    {
      // Two bordered columns need 9 cells for one content cell each. Width 8 cannot.
      Table table = new TableBuilder()
        .AddColumn(new TableColumn("LeftCol") { ColumnRole = ColumnRole.Key })
        .AddColumn(new TableColumn("RightCol") { ColumnRole = ColumnRole.Key })
        .AddRow(new string('a', 30), new string('b', 30))
        .Build();

      string[] lines = table.Render(8);

      lines.Length.ShouldBe(0);
      table.Rows[0][0].ShouldBe(new string('a', 30));

      await Task.CompletedTask;
    }

    public static async Task Should_keep_every_non_droppable_column_at_least_one_cell()
    {
      // Width 9 is exactly two one-cell columns plus chrome. Neither column is omitted.
      Table table = new TableBuilder()
        .AddColumn(new TableColumn("LeftCol") { ColumnRole = ColumnRole.Key })
        .AddColumn(new TableColumn("RightCol") { ColumnRole = ColumnRole.Key })
        .AddRow(new string('a', 30), new string('b', 30))
        .Build();

      string[] lines = table.Render(9);

      AnsiStringUtils.GetVisibleLength(lines[0]).ShouldBe(9);
      lines[0].Count(static c => c == '┬').ShouldBe(1);
      int[] widths = BorderContentWidths(lines[0]);
      widths.Length.ShouldBe(2);
      widths[0].ShouldBe(1);
      widths[1].ShouldBe(1);

      await Task.CompletedTask;
    }

    public static async Task Should_not_widen_a_column_when_the_terminal_crosses_the_floor_boundary()
    {
      // Id does not shrink and is 30 cells. Desc's floor is 20 and its content is 100 cells.
      // Width 28 holds Desc at its floor and Id at one cell. One cell narrower, Desc gives up
      // a cell and Id stays at one. Walking the width down, neither column gets wider.
      Table table = new TableBuilder()
        .AddColumn(new TableColumn("Id") { ColumnRole = ColumnRole.Key })
        .AddColumn(new TableColumn("Desc") { MinWidth = 20 })
        .AddRow(new string('i', 30), new string('d', 100))
        .Build();

      int[]? previous = null;
      for (int width = 50; width >= 9; width--)
      {
        string[] lines = table.Render(width);
        lines.Length.ShouldBeGreaterThan(0);
        int[] widths = BorderContentWidths(lines[0]);
        widths.Length.ShouldBe(2);
        if (previous is not null)
        {
          widths[0].ShouldBeLessThanOrEqualTo(previous[0]);
          widths[1].ShouldBeLessThanOrEqualTo(previous[1]);
        }

        if (width == 50)
        {
          widths[0].ShouldBe(23);
          widths[1].ShouldBe(20);
        }

        if (width == 28)
        {
          widths[0].ShouldBe(1);
          widths[1].ShouldBe(20);
        }

        if (width == 27)
        {
          widths[0].ShouldBe(1);
          widths[1].ShouldBe(19);
        }

        previous = widths;
      }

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

    private static Table PriorityTable(ColumnDrop bColumnDrop, ColumnDrop cColumnDrop)
    {
      return new TableBuilder()
        .AddColumn("AAAAAAAAAA")
        .AddColumn(new TableColumn("BBBBBBBBBB") { ColumnDrop = bColumnDrop })
        .AddColumn(new TableColumn("CCCCCCCCCC") { ColumnDrop = cColumnDrop })
        .AddRow("AAAAAAAAAA", "BBBBBBBBBB", "CCCCCCCCCC")
        .Build();
    }

    private static string Header(string[] lines)
    {
      return AnsiStringUtils.StripAnsiCodes(lines[1]);
    }
  }

} // namespace TimeWarp.Terminal.Tests.Core.TableWidgetShrinkDrop
#endregion
