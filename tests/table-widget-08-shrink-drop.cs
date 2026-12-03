#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Purpose
// Test Table column Shrink and DropPriority.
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
        .AddColumn(new TableColumn("Name") { Shrink = false })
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
      Table table = PriorityTable(dropB: 1, dropC: 5);

      // Act
      string header = Header(table.Render(28));

      // Assert - priority 5 leaves before priority 1.
      header.ShouldContain("AAAAAAAAAA");
      header.ShouldContain("BBBBBBBBBB");
      header.ShouldNotContain("CCCCCCCCCC");

      await Task.CompletedTask;
    }

    public static async Task Should_drop_rightmost_column_when_priorities_tie()
    {
      // Arrange - equal priorities. 28 fits two columns and not three.
      Table table = PriorityTable(dropB: 1, dropC: 1);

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
      Table table = PriorityTable(dropB: 1, dropC: 5);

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
        .AddColumn(new TableColumn("LeftCol") { Shrink = false })
        .AddColumn(new TableColumn("RightCol") { Shrink = false })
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
        .AddColumn(new TableColumn("Id") { Shrink = false })
        .AddColumn(new TableColumn("Name") { Shrink = false })
        .AddColumn(new TableColumn("Note") { Grow = true })
        .AddColumn(new TableColumn("ExtraExtra") { DropPriority = 1 })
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

    private static Table PriorityTable(int dropB, int dropC)
    {
      return new TableBuilder()
        .AddColumn("AAAAAAAAAA")
        .AddColumn(new TableColumn("BBBBBBBBBB") { DropPriority = dropB })
        .AddColumn(new TableColumn("CCCCCCCCCC") { DropPriority = dropC })
        .AddRow("AAAAAAAAAA", "BBBBBBBBBB", "CCCCCCCCCC")
        .Build();
    }

    private static string Header(string[] lines)
    {
      return AnsiStringUtils.StripAnsiCodes(lines[1]);
    }
  }

} // namespace TimeWarp.Terminal.Tests.Core.TableWidgetShrinkDrop
