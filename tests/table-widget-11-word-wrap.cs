#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal-layout/timewarp-terminal-layout.csproj

#region Design
// Member documentation stays attached to its member inside this region.
#region Purpose
// Test Table multi-line cells: TableColumn.WordWrap, TableColumn.MaxLines, explicit line breaks,
// ANSI and OSC 8 safety, TableBuilder role preset defaults, RenderNatural, and Layout height.
#endregion

using TimeWarp.Flexbox;

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.Core.TableWidgetWordWrap
{

  [TestTag("Widgets")]
  public class TableWidgetWordWrapTests
  {
    private const string Red = "\x1b[31m";

    private const string Green = "\x1b[32m";

    private const string Reset = "\x1b[0m";

    private const string LinkOpen = "\x1b]8;;https://example.com\x1b\\";

    private const string LinkClose = "\x1b]8;;\x1b\\";

    [ModuleInitializer]
    internal static void Register() => RegisterTests<TableWidgetWordWrapTests>();

    public static async Task Should_wrap_text_column_into_top_aligned_bordered_lines()
    {
      // Arrange — # 1, Task 16 natural, Done 4. Overhead 10. Width 26 leaves Task 11 cells.
      Table table = new TableBuilder()
        .AddKeyColumn("#")
        .AddTextColumn("Task")
        .AddKeyColumn("Done")
        .AddRow("1", "alpha beta gamma", "yes")
        .Build();

      // Act
      string[] lines = Plain(table.Render(26));

      // Assert — the row is two lines; key columns stay on the first line.
      lines.Length.ShouldBe(6);
      lines[1].ShouldBe("│ # │ Task        │ Done │");
      lines[3].ShouldBe("│ 1 │ alpha beta  │ yes  │");
      lines[4].ShouldBe("│   │ gamma       │      │");
      AssertWidth(lines, 26);

      await Task.CompletedTask;
    }

    public static async Task Should_wrap_borderless_table_with_padded_continuation_lines()
    {
      // Arrange — borderless overhead is two spaces per gap: 1 + 2 + 11 + 2 + 4 = 20.
      Table table = new TableBuilder()
        .AddKeyColumn("#")
        .AddTextColumn("Task")
        .AddKeyColumn("Done")
        .AddRow("1", "alpha beta gamma", "yes")
        .Border(BorderStyle.None)
        .Build();

      // Act
      string[] lines = Plain(table.Render(20));

      // Assert
      lines.Length.ShouldBe(3);
      lines[0].ShouldBe($"{"#",-1}  {"Task",-11}  {"Done",-4}");
      lines[1].ShouldBe($"{"1",-1}  {"alpha beta ",-11}  {"yes",-4}");
      lines[2].ShouldBe($"{"",-1}  {"gamma",-11}  {"",-4}");

      await Task.CompletedTask;
    }

    public static async Task Should_draw_row_separators_between_logical_rows_only()
    {
      // Arrange
      Table table = new TableBuilder()
        .AddKeyColumn("#")
        .AddTextColumn("Task")
        .AddRow("1", "alpha beta gamma")
        .AddRow("2", "delta epsilon")
        .ShowRowSeparators()
        .Build();

      // Act — # 1 + Task 10 + overhead 7 = 18.
      string[] lines = Plain(table.Render(18));

      // Assert — top, header, separator, row 1 (2 lines), separator, row 2 (2 lines), bottom.
      lines.Length.ShouldBe(9);
      lines.Count(line => line.StartsWith('├')).ShouldBe(2);
      lines[3].ShouldBe("│ 1 │ alpha      │");
      lines[4].ShouldBe("│   │ beta gamma │");
      lines[5].ShouldStartWith("├");
      lines[6].ShouldBe("│ 2 │ delta      │");
      lines[7].ShouldBe("│   │ epsilon    │");
      AssertWidth(lines, 18);

      await Task.CompletedTask;
    }

    public static async Task Should_keep_headers_single_line_on_wrapped_columns()
    {
      // Arrange — the header is wider than the cell content and the column.
      Table table = new TableBuilder()
        .AddKeyColumn("#")
        .AddTextColumn("Long header text", maxWidth: 6)
        .AddRow("1", "aa bb cc")
        .Build();

      // Act — # 1 + Title 6 + overhead 7 = 14.
      string[] lines = Plain(table.Render(14));

      // Assert — the header is one truncated line; the cell wraps.
      lines[1].ShouldBe("│ # │ Long … │");
      lines[3].ShouldBe("│ 1 │ aa bb  │");
      lines[4].ShouldBe("│   │ cc     │");
      lines.Length.ShouldBe(6);

      await Task.CompletedTask;
    }

    public static async Task Should_cap_wrapped_cell_at_max_lines_with_plain_ellipsis()
    {
      // Arrange — at 8 cells the text wraps to "one two ", "three ", "four ", "five".
      Table table = new TableBuilder()
        .AddColumn(new TableColumn("Text") { WordWrap = true, MaxWidth = 8, MaxLines = 2 })
        .AddRow("one two three four five")
        .Build();

      // Act
      string[] lines = Plain(table.Render(80));

      // Assert — line 2 joins the overflow and ends with the marker.
      lines.Length.ShouldBe(6);
      lines[3].ShouldBe("│ one two  │");
      lines[4].ShouldBe("│ three f… │");

      // MaxLines 1 keeps one line.
      Table singleTable = new TableBuilder()
        .AddColumn(new TableColumn("Text") { WordWrap = true, MaxWidth = 8, MaxLines = 1 })
        .AddRow("one two three")
        .Build();
      string[] singleLines = Plain(singleTable.Render(80));
      singleLines.Length.ShouldBe(5);
      singleLines[3].ShouldBe("│ one two… │");

      await Task.CompletedTask;
    }

    public static async Task Should_cap_explicit_newline_cell_at_max_lines()
    {
      // Arrange — WordWrap off; the explicit lines still count against MaxLines.
      Table table = new TableBuilder()
        .AddColumn(new TableColumn("Lines") { MaxLines = 2 })
        .AddRow("first\nsecond\nthird")
        .Build();

      // Act
      string[] lines = Plain(table.Render(80));

      // Assert — natural width is the widest line (6); the second line marks the overflow.
      lines.Length.ShouldBe(6);
      lines[3].ShouldBe("│ first  │");
      lines[4].ShouldBe("│ secon… │");

      await Task.CompletedTask;
    }

    public static async Task Should_preserve_style_across_max_lines_cap()
    {
      // Arrange
      Table table = new TableBuilder()
        .AddColumn(new TableColumn("Text") { WordWrap = true, MaxWidth = 8, MaxLines = 2 })
        .AddRow($"{Red}one two three four five{Reset}")
        .Build();

      // Act
      string[] lines = table.Render(80);

      // Assert — the capped line keeps the red style and the marker is plain.
      string capped = lines[4];
      capped.ShouldContain(Red);
      capped.ShouldContain($"{Reset}…");
      AnsiStringUtils.StripAnsiCodes(capped).ShouldBe("│ three f… │");
      AssertNoBleed(lines);

      await Task.CompletedTask;
    }

    public static async Task Should_reject_max_lines_below_one()
    {
      Should.Throw<ArgumentOutOfRangeException>(() => new TableColumn("A") { MaxLines = 0 });
      Should.Throw<ArgumentOutOfRangeException>(() => new TableColumn("A") { MaxLines = -3 });
      Should.Throw<ArgumentOutOfRangeException>(() => new TableBuilder().AddTextColumn("A", maxLines: 0));
      Should.Throw<ArgumentOutOfRangeException>(() => new TableBuilder().AddKeyColumn("A", maxLines: 0));

      TableColumn tableColumn = new("A") { MaxLines = 1 };
      tableColumn.MaxLines.ShouldBe(1);
      tableColumn.MaxLines = null;
      tableColumn.MaxLines.ShouldBeNull();
      new TableColumn().WordWrap.ShouldBeFalse();
      new TableColumn().MaxLines.ShouldBeNull();

      await Task.CompletedTask;
    }

    public static async Task Should_split_explicit_newlines_with_and_without_word_wrap()
    {
      foreach (bool wordWrap in new[] { false, true })
      {
        foreach (string text in new[] { "ab\nabcdef", "ab\r\nabcdef", "ab\rabcdef" })
        {
          // Arrange
          string label = $"wordWrap {wordWrap} text {text.Replace("\r", "\\r", StringComparison.Ordinal).Replace("\n", "\\n", StringComparison.Ordinal)}";
          Table table = new TableBuilder()
            .AddColumn(new TableColumn("C") { WordWrap = wordWrap })
            .AddRow(text)
            .Build();

          // Act — natural width is the widest line (6), so each row is 10 cells.
          string[] raw = table.RenderNatural();
          string[] lines = Plain(raw);

          // Assert
          lines.Length.ShouldBe(6, label);
          lines[3].ShouldBe("│ ab     │", label);
          lines[4].ShouldBe("│ abcdef │", label);
          AssertWidth(lines, 10);
          foreach (string line in raw)
          {
            line.ShouldNotContain('\r', label);
            line.ShouldNotContain('\n', label);
          }
        }
      }

      // Narrower than the widest line, WordWrap off truncates each explicit line.
      Table narrowTable = new TableBuilder()
        .AddColumn(new TableColumn("C") { MaxWidth = 4 })
        .AddRow("ab\nabcdef")
        .Build();
      string[] narrowLines = Plain(narrowTable.Render(80));
      narrowLines[3].ShouldBe("│ ab   │");
      narrowLines[4].ShouldBe("│ abc… │");

      await Task.CompletedTask;
    }

    public static async Task Should_keep_ansi_hyperlinks_and_emoji_inside_wrapped_cells()
    {
      // Arrange
      string cell = $"{Green}green words here{Reset} {LinkOpen}link text here{LinkClose} 🚀🚀🚀 rockets";
      Table table = new TableBuilder()
        .AddKeyColumn("#")
        .AddTextColumn("Task")
        .AddRow("1", cell)
        .ShowRowSeparators()
        .Build();

      foreach (int width in new[] { 14, 15, 18, 25 })
      {
        // Act
        string[] lines = table.Render(width);

        // Assert — no border drift and no style past the cell.
        string label = $"width {width}";
        lines.Length.ShouldBeGreaterThan(5, label);
        string[] plain = Plain(lines);
        AssertWidth(plain, width);
        foreach (string line in plain)
        {
          line[^1].ShouldBeOneOf(['│', '┐', '┤', '┘'], label);
        }

        AssertNoBleed(lines);
        string text = string.Concat(plain.Skip(3).Select(line => line[4..^1].Trim()));
        text.ShouldContain("green", Case.Sensitive, label);
        text.ShouldContain("🚀", Case.Sensitive, label);
      }

      await Task.CompletedTask;
    }

    public static async Task Should_default_preset_word_wrap_by_role()
    {
      // Act
      Table table = new TableBuilder()
        .AddKeyColumn("Id")
        .AddTextColumn("Title")
        .AddContentColumn("Notes")
        .AddOptionalColumn("Path", ColumnDrop.Next)
        .Build();

      // Assert
      table.Columns[0].WordWrap.ShouldBeFalse();
      table.Columns[1].WordWrap.ShouldBeTrue();
      table.Columns[2].WordWrap.ShouldBeTrue();
      table.Columns[3].WordWrap.ShouldBeFalse();
      foreach (TableColumn tableColumn in table.Columns)
      {
        tableColumn.MaxLines.ShouldBeNull(tableColumn.Header);
      }

      // Explicit overrides are forwarded.
      Table overriddenTable = new TableBuilder()
        .AddKeyColumn("Id", wordWrap: true, maxLines: 2)
        .AddTextColumn("Title", wordWrap: false, maxLines: 3)
        .AddContentColumn("Notes", wordWrap: false, maxLines: 4)
        .AddOptionalColumn("Path", ColumnDrop.First, wordWrap: true, maxLines: 5)
        .Build();
      (bool WordWrap, int MaxLines)[] expected = [(true, 2), (false, 3), (false, 4), (true, 5)];
      for (int i = 0; i < expected.Length; i++)
      {
        overriddenTable.Columns[i].WordWrap.ShouldBe(expected[i].WordWrap, overriddenTable.Columns[i].Header);
        overriddenTable.Columns[i].MaxLines.ShouldBe(expected[i].MaxLines, overriddenTable.Columns[i].Header);
      }

      // wordWrap: false truncates a path on one line.
      Table pathTable = new TableBuilder()
        .AddTextColumn("Path", maxWidth: 8, truncateMode: TruncateMode.Start, wordWrap: false)
        .AddRow("/home/user/project")
        .Build();
      string[] pathLines = Plain(pathTable.Render(80));
      pathLines.Length.ShouldBe(5);
      pathLines[3].ShouldBe("│ …project │");

      await Task.CompletedTask;
    }

    public static async Task Should_render_natural_without_wrapping_unless_max_width_is_set()
    {
      // Arrange — no MaxWidth: the cell keeps its natural width on one line.
      Table naturalTable = new TableBuilder()
        .AddColumn(new TableColumn("T") { WordWrap = true })
        .AddRow("alpha beta gamma")
        .Build();

      // Act + Assert
      string[] naturalLines = Plain(naturalTable.RenderNatural());
      naturalLines.Length.ShouldBe(5);
      naturalLines[3].ShouldBe("│ alpha beta gamma │");

      // MaxWidth wraps to that width, the same as Render(int).
      Table cappedTable = new TableBuilder()
        .AddColumn(new TableColumn("T") { WordWrap = true, MaxWidth = 6 })
        .AddRow("alpha beta gamma")
        .Build();
      string[] cappedLines = cappedTable.RenderNatural();
      Plain(cappedLines).ShouldBe(
      [
        "┌────────┐",
        "│ T      │",
        "├────────┤",
        "│ alpha  │",
        "│ beta   │",
        "│ gamma  │",
        "└────────┘"
      ]);
      cappedLines.ShouldBe(cappedTable.Render(80));

      await Task.CompletedTask;
    }

    public static async Task Should_render_wrapped_table_at_full_height_in_layout()
    {
      // Arrange
      static void Configure(TableBuilder tableBuilder) => _ = tableBuilder
        .AddKeyColumn("#")
        .AddTextColumn("Task")
        .AddRow("1", "alpha beta gamma delta")
        .AddRow("2", "epsilon zeta");
      TableBuilder standaloneTableBuilder = new();
      Configure(standaloneTableBuilder);
      string[] expected = Plain(standaloneTableBuilder.Build().Render(18));

      Layout layout = new LayoutBuilder()
        .Direction(FlexDirection.Column)
        .Item(Configure)
        .Item("after")
        .Build();

      // Act
      string[] lines = Plain(layout.Render(18));

      // Assert — every wrapped line is present, then the next item.
      expected.Length.ShouldBe(10);
      lines.Length.ShouldBe(expected.Length + 1);
      for (int i = 0; i < expected.Length; i++)
      {
        lines[i].TrimEnd().ShouldBe(expected[i].TrimEnd(), $"line {i}");
      }

      lines[^1].TrimEnd().ShouldBe("after");

      await Task.CompletedTask;
    }

    private static string[] Plain(string[] lines) => [.. lines.Select(AnsiStringUtils.StripAnsiCodes)];

    private static void AssertWidth(string[] lines, int width)
    {
      foreach (string line in lines)
      {
        AnsiStringUtils.GetVisibleLength(line).ShouldBe(width, line);
      }
    }

    // Every physical line closes the styles it opens before its end.
    private static void AssertNoBleed(string[] lines)
    {
      foreach (string line in lines)
      {
        foreach (string open in new[] { Red, Green })
        {
          int lastOpen = line.LastIndexOf(open, StringComparison.Ordinal);
          if (lastOpen >= 0)
          {
            line.LastIndexOf(Reset, StringComparison.Ordinal).ShouldBeGreaterThan(lastOpen, line);
          }
        }

        int lastLink = line.LastIndexOf(LinkOpen, StringComparison.Ordinal);
        if (lastLink >= 0)
        {
          line.LastIndexOf(LinkClose, StringComparison.Ordinal).ShouldBeGreaterThan(lastLink, line);
        }
      }
    }
  }

} // namespace TimeWarp.Terminal.Tests.Core.TableWidgetWordWrap
#endregion
