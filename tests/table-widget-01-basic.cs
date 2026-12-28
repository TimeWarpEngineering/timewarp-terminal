#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Purpose
// Test Table widget basic functionality
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.Core.TableWidget
{
  [TestTag("Widgets")]
  public class TableWidgetBasicTests
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<TableWidgetBasicTests>();

    public static async Task Should_render_basic_table_with_two_columns_and_two_rows()
    {
      Table table = new TableBuilder()
        .AddColumn("Name")
        .AddColumn("Value")
        .AddRow("Foo", "123")
        .AddRow("Bar", "456")
        .Build();

      string[] lines = table.Render(40);

      lines.Length.ShouldBe(6);
      lines[0].ShouldContain("┌");
      lines[0].ShouldContain("┬");
      lines[0].ShouldContain("┐");
      lines[1].ShouldContain("Name");
      lines[1].ShouldContain("Value");
      lines[2].ShouldContain("├");
      lines[2].ShouldContain("┼");
      lines[2].ShouldContain("┤");
      lines[3].ShouldContain("Foo");
      lines[3].ShouldContain("123");
      lines[4].ShouldContain("Bar");
      lines[4].ShouldContain("456");
      lines[5].ShouldContain("└");
      lines[5].ShouldContain("┴");
      lines[5].ShouldContain("┘");

      await Task.CompletedTask;
    }

    public static async Task Should_render_right_aligned_column()
    {
      Table table = new TableBuilder()
        .AddColumn("Item")
        .AddColumn("Count", Alignment.Right)
        .AddRow("Apples", "5")
        .AddRow("Oranges", "123")
        .Build();

      string[] lines = table.Render(40);

      lines[3].ShouldContain("    5");
      lines[4].ShouldContain("  123");

      await Task.CompletedTask;
    }

    public static async Task Should_render_center_aligned_column()
    {
      Table table = new TableBuilder()
        .AddColumn("Status", Alignment.Center)
        .AddRow("OK")
        .AddRow("Error")
        .Build();

      string[] lines = table.Render(40);

      lines[1].ShouldContain("Status");
      lines[3].ShouldContain("OK");

      await Task.CompletedTask;
    }

    public static async Task Should_render_multi_column_table()
    {
      Table table = new TableBuilder()
        .AddColumns("A", "B", "C", "D", "E")
        .AddRow("1", "2", "3", "4", "5")
        .Build();

      string[] lines = table.Render(80);

      lines[0].ShouldContain("┬");
      lines[1].ShouldContain("A");
      lines[1].ShouldContain("E");
      lines[3].ShouldContain("1");
      lines[3].ShouldContain("5");

      await Task.CompletedTask;
    }

    public static async Task Should_render_headerless_table()
    {
      Table table = new TableBuilder()
        .AddColumn("Col1")
        .AddColumn("Col2")
        .AddRow("A", "B")
        .AddRow("C", "D")
        .HideHeaders()
        .Build();

      string[] lines = table.Render(40);

      lines.Length.ShouldBe(4);
      lines[0].ShouldContain("┌");
      lines[1].ShouldContain("A");
      lines[1].ShouldContain("B");
      lines[2].ShouldContain("C");
      lines[3].ShouldContain("└");

      await Task.CompletedTask;
    }

    public static async Task Should_render_row_separators()
    {
      Table table = new TableBuilder()
        .AddColumn("Name")
        .AddRow("Alice")
        .AddRow("Bob")
        .AddRow("Carol")
        .ShowRowSeparators()
        .Build();

      string[] lines = table.Render(40);

      lines.Length.ShouldBe(9);

      await Task.CompletedTask;
    }

    public static async Task Should_render_empty_table_with_headers_only()
    {
      Table table = new TableBuilder()
        .AddColumn("Name")
        .AddColumn("Age")
        .Build();

      string[] lines = table.Render(40);

      lines.Length.ShouldBe(4);
      lines[1].ShouldContain("Name");
      lines[1].ShouldContain("Age");

      await Task.CompletedTask;
    }

    public static async Task Should_return_empty_array_when_no_columns()
    {
      Table table = new TableBuilder()
        .Build();

      string[] lines = table.Render(40);

      lines.Length.ShouldBe(0);

      await Task.CompletedTask;
    }

    public static async Task Should_throw_when_adding_null_row()
    {
      TableBuilder tableBuilder = new TableBuilder()
        .AddColumn("Name");

      Should.Throw<ArgumentNullException>(() => tableBuilder.AddRow(null!));

      await Task.CompletedTask;
    }

    public static async Task Should_build_independent_snapshots()
    {
      TableBuilder tableBuilder = new TableBuilder()
        .AddColumn("Name")
        .AddRow("First");

      Table firstTable = tableBuilder.Build();

      _ = tableBuilder
        .AddColumn("Extra")
        .AddRow("Second", "X");

      Table secondTable = tableBuilder.Build();

      ReferenceEquals(firstTable, secondTable).ShouldBeFalse();
      firstTable.Columns.Count.ShouldBe(1);
      firstTable.Rows.Count.ShouldBe(1);
      secondTable.Columns.Count.ShouldBe(2);
      secondTable.Rows.Count.ShouldBe(2);

      await Task.CompletedTask;
    }
  }
}
