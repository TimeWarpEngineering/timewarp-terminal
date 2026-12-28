#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Purpose
// Test Table widget shrink functionality
#endregion

#region Design
// Truncating the start of a path keeps the branch name visible.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.Core.TableWidgetShrink
{
  [TestTag("Widgets")]
  public class TableWidgetShrinkTests
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<TableWidgetShrinkTests>();

    public static async Task Should_shrink_table_to_fit_terminal_width()
    {
      Table table = new TableBuilder()
        .AddColumn("Name")
        .AddColumn("Very Long Path That Exceeds Normal Width")
        .AddRow("repo", "/home/user/worktrees/github.com/Organization/project-name/feature-branch")
        .Build();

      string[] lines = table.Render(60);

      int topLineWidth = TimeWarp.Terminal.AnsiStringUtils.GetVisibleLength(lines[0]);
      topLineWidth.ShouldBeLessThanOrEqualTo(60);

      await Task.CompletedTask;
    }

    public static async Task Should_shrink_wider_columns_more_aggressively()
    {
      Table table = new TableBuilder()
        .AddColumn("A")
        .AddColumn("B")
        .AddRow("Short", "This is a very long string that takes up lots of space")
        .Build();

      string[] lines = table.Render(40);

      int topLineWidth = TimeWarp.Terminal.AnsiStringUtils.GetVisibleLength(lines[0]);
      topLineWidth.ShouldBeLessThanOrEqualTo(40);

      string dataRow = lines[3];
      dataRow.ShouldContain("…");
      dataRow.ShouldNotContain("...");

      await Task.CompletedTask;
    }

    public static async Task Should_respect_column_min_width()
    {
      TableColumn tableColumn = new("Description")
      {
        MinWidth = 20
      };
      Table table = new TableBuilder()
        .AddColumn("ID")
        .AddColumn(tableColumn)
        .AddRow("1", "This is a long description that would normally be truncated heavily")
        .Build();

      string[] lines = table.Render(40);

      int topLineWidth = TimeWarp.Terminal.AnsiStringUtils.GetVisibleLength(lines[0]);
      topLineWidth.ShouldBeLessThanOrEqualTo(40);

      await Task.CompletedTask;
    }

    public static async Task Should_use_default_min_width_of_2()
    {
      Table table = new TableBuilder()
        .AddColumn("Column One With Long Header")
        .AddColumn("Column Two With Long Header")
        .AddColumn("Column Three With Long Header")
        .AddRow("Value 1", "Value 2", "Value 3")
        .Build();

      string[] lines = table.Render(16);

      TimeWarp.Terminal.AnsiStringUtils.GetVisibleLength(lines[0]).ShouldBe(16);
      string header = TimeWarp.Terminal.AnsiStringUtils.StripAnsiCodes(lines[1]);
      header.ShouldContain("C…");
      header.ShouldNotContain("Column");
      header.ShouldNotContain("...");
      string dataRow = TimeWarp.Terminal.AnsiStringUtils.StripAnsiCodes(lines[3]);
      dataRow.ShouldContain("V…");
      dataRow.ShouldNotContain("Value");

      await Task.CompletedTask;
    }

    public static async Task Should_truncate_content_after_shrinking()
    {
      Table table = new TableBuilder()
        .AddColumn("Path")
        .AddRow("/home/steventcramer/worktrees/github.com/TimeWarpEngineering/timewarp-nuru/feature")
        .Build();

      string[] lines = table.Render(30);

      string dataRow = lines[3];
      dataRow.ShouldContain("…");
      dataRow.ShouldNotContain("...");

      dataRow.ShouldNotContain("feature");

      await Task.CompletedTask;
    }

    public static async Task Should_handle_table_already_fits()
    {
      Table table = new TableBuilder()
        .AddColumn("A")
        .AddColumn("B")
        .AddRow("1", "2")
        .Build();

      string[] lines = table.Render(80);

      int topLineWidth = TimeWarp.Terminal.AnsiStringUtils.GetVisibleLength(lines[0]);
      topLineWidth.ShouldBeLessThan(80);

      string dataRow = lines[3];
      dataRow.ShouldNotContain("…");
      dataRow.ShouldNotContain("...");

      await Task.CompletedTask;
    }

    public static async Task Should_work_with_ansi_colored_content()
    {
      string coloredPath = $"{AnsiColors.Cyan}/home/user/very/long/path/that/needs/truncation{AnsiColors.Reset}";
      Table table = new TableBuilder()
        .AddColumn("Path")
        .AddRow(coloredPath)
        .Build();

      string[] lines = table.Render(30);

      int topLineWidth = TimeWarp.Terminal.AnsiStringUtils.GetVisibleLength(lines[0]);
      topLineWidth.ShouldBeLessThanOrEqualTo(30);

      await Task.CompletedTask;
    }

    public static async Task Should_work_with_different_border_styles()
    {
      BorderStyle[] styles = [BorderStyle.Square, BorderStyle.Rounded, BorderStyle.Doubled, BorderStyle.Heavy];

      foreach (BorderStyle borderStyle in styles)
      {
        Table table = new TableBuilder()
          .AddColumn("Long Column Header Name")
          .AddRow("Some content that is fairly long")
          .Border(borderStyle)
          .Build();

        string[] lines = table.Render(30);

        int topLineWidth = TimeWarp.Terminal.AnsiStringUtils.GetVisibleLength(lines[0]);
        topLineWidth.ShouldBeLessThanOrEqualTo(30, $"Border style {borderStyle} should fit within 30 chars");
      }

      await Task.CompletedTask;
    }

    public static async Task Should_work_with_borderless_table()
    {
      Table table = new TableBuilder()
        .AddColumn("Long Column Header Name")
        .AddColumn("Another Long Column Header")
        .AddRow("Content one", "Content two that is long")
        .Border(BorderStyle.None)
        .Build();

      string[] lines = table.Render(40);

      int lineWidth = TimeWarp.Terminal.AnsiStringUtils.GetVisibleLength(lines[0]);
      lineWidth.ShouldBeLessThanOrEqualTo(40);

      await Task.CompletedTask;
    }

    public static async Task Should_truncate_at_start_with_truncate_mode_start()
    {
      TableColumn tableColumn = new("Path")
      {
        TruncateMode = TruncateMode.Start,
        MaxWidth = 20
      };
      Table table = new TableBuilder()
        .AddColumn(tableColumn)
        .AddRow("/home/user/worktrees/github.com/TimeWarpEngineering/timewarp-nuru")
        .Build();

      string[] lines = table.Render(30);

      string dataRow = lines[3];
      string plain = TimeWarp.Terminal.AnsiStringUtils.StripAnsiCodes(dataRow);
      plain.ShouldContain("…ering/timewarp-nuru");
      plain.ShouldNotContain("...");
      plain.ShouldNotContain("/home");
      TimeWarp.Terminal.AnsiStringUtils.GetVisibleLength(dataRow).ShouldBe(24);

      await Task.CompletedTask;
    }

    public static async Task Should_truncate_at_middle_with_truncate_mode_middle()
    {
      TableColumn tableColumn = new("Description")
      {
        TruncateMode = TruncateMode.Middle,
        MaxWidth = 20
      };
      Table table = new TableBuilder()
        .AddColumn(tableColumn)
        .AddRow("beginning-of-text-middle-part-end-of-text")
        .Build();

      string[] lines = table.Render(30);

      string dataRow = lines[3];
      string plain = TimeWarp.Terminal.AnsiStringUtils.StripAnsiCodes(dataRow);
      plain.ShouldContain("beginning-…d-of-text");
      plain.ShouldNotContain("...");
      TimeWarp.Terminal.AnsiStringUtils.GetVisibleLength(dataRow).ShouldBe(24);

      await Task.CompletedTask;
    }

    public static async Task Should_truncate_at_end_by_default()
    {
      Table table = new TableBuilder()
        .AddColumn(new TableColumn("Path") { MaxWidth = 20 })
        .AddRow("/home/user/worktrees/github.com/TimeWarpEngineering/timewarp-nuru")
        .Build();

      string[] lines = table.Render(30);

      string dataRow = lines[3];
      string plain = TimeWarp.Terminal.AnsiStringUtils.StripAnsiCodes(dataRow);
      plain.ShouldContain("/home/user/worktree…");
      plain.ShouldNotContain("...");
      plain.ShouldNotContain("nuru");
      TimeWarp.Terminal.AnsiStringUtils.GetVisibleLength(dataRow).ShouldBe(24);

      await Task.CompletedTask;
    }

    public static async Task Should_show_end_of_path_when_shrinking_with_start_mode()
    {
      TableColumn repoTableColumn = new("Repository");
      TableColumn pathTableColumn = new("Worktree Path")
      {
        TruncateMode = TruncateMode.Start
      };
      TableColumn branchTableColumn = new("Branch");

      Table table = new TableBuilder()
        .AddColumn(repoTableColumn)
        .AddColumn(pathTableColumn)
        .AddColumn(branchTableColumn)
        .AddRow("timewarp-nuru", "/home/user/worktrees/github.com/TimeWarpEngineering/timewarp-nuru/feature-branch-name", "feature-xyz")
        .Build();

      string[] lines = table.Render(80);

      string dataRow = lines[3];

      dataRow.ShouldContain("feature-branch-name");

      await Task.CompletedTask;
    }

    public static async Task Should_render_marker_alone_when_narrower_than_one_content_column()
    {
      Table table = new TableBuilder()
        .AddColumn(new TableColumn("H") { MaxWidth = 1 })
        .AddRow("TooLong")
        .Build();

      string[] lines = table.Render(20);
      string plain = TimeWarp.Terminal.AnsiStringUtils.StripAnsiCodes(lines[3]);

      plain.ShouldContain("…");
      plain.ShouldNotContain("T");
      plain.ShouldNotContain("...");
      TimeWarp.Terminal.AnsiStringUtils.GetVisibleLength(lines[3]).ShouldBe(5);

      await Task.CompletedTask;
    }

    public static async Task Should_keep_one_content_column_at_the_new_floor_for_each_mode()
    {
      Table endTable = new TableBuilder()
        .AddColumn(new TableColumn("Hd") { MaxWidth = 2, TruncateMode = TruncateMode.End })
        .AddRow("TooLong")
        .Build();
      Table startTable = new TableBuilder()
        .AddColumn(new TableColumn("Hd") { MaxWidth = 2, TruncateMode = TruncateMode.Start })
        .AddRow("TooLong")
        .Build();
      Table middleTable = new TableBuilder()
        .AddColumn(new TableColumn("Hd") { MaxWidth = 2, TruncateMode = TruncateMode.Middle })
        .AddRow("TooLong")
        .Build();

      string endPlain = TimeWarp.Terminal.AnsiStringUtils.StripAnsiCodes(endTable.Render(20)[3]);
      string startPlain = TimeWarp.Terminal.AnsiStringUtils.StripAnsiCodes(startTable.Render(20)[3]);
      string middlePlain = TimeWarp.Terminal.AnsiStringUtils.StripAnsiCodes(middleTable.Render(20)[3]);

      endPlain.ShouldContain("T…");
      startPlain.ShouldContain("…g");
      middlePlain.ShouldContain("T…");
      endPlain.ShouldNotContain("...");
      TimeWarp.Terminal.AnsiStringUtils.GetVisibleLength(endTable.Render(20)[3]).ShouldBe(6);

      await Task.CompletedTask;
    }

    public static async Task Should_leave_text_that_fits_unchanged()
    {
      Table table = new TableBuilder()
        .AddColumn(new TableColumn("Hd") { MaxWidth = 2 })
        .AddRow("AB")
        .Build();

      string plain = TimeWarp.Terminal.AnsiStringUtils.StripAnsiCodes(table.Render(20)[3]);

      plain.ShouldContain("AB");
      plain.ShouldNotContain("…");

      await Task.CompletedTask;
    }
  }
}
