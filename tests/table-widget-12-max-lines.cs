#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Design
// Member documentation stays attached to its member inside this region.
#region Purpose
// Test Table TableColumn.MaxLines: the cap on wrapped and explicit-newline cells, the joined
// overflow on the last kept line, the plain marker, ANSI and OSC 8 safety, and validation.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.Core.TableWidgetMaxLines
{

  [TestTag("Widgets")]
  public class TableWidgetMaxLinesTests
  {
    private const string Red = "\x1b[31m";

    private const string Green = "\x1b[32m";

    private const string Reset = "\x1b[0m";

    private const string LinkOpen = "\x1b]8;;https://example.com\x1b\\";

    private const string LinkClose = "\x1b]8;;\x1b\\";

    [ModuleInitializer]
    internal static void Register() => RegisterTests<TableWidgetMaxLinesTests>();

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

    public static async Task Should_cut_before_a_dropped_separator_when_overflow_starts_with_a_full_word()
    {
      Table table = new TableBuilder()
        .AddColumn(new TableColumn("Text") { WordWrap = true, MaxWidth = 5, MaxLines = 2 })
        .AddRow("one Hello World")
        .Build();

      string[] lines = Plain(table.Render(80));

      lines.Length.ShouldBe(6);
      lines[3].ShouldBe("│ one   │");
      lines[4].ShouldBe("│ Hell… │");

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

    public static async Task Should_keep_joined_overflow_whole_when_it_fits()
    {
      // Arrange — header "Lines" sets the natural width to 5; the joined overflow fits in it.
      Table exactTable = new TableBuilder()
        .AddColumn(new TableColumn("Lines") { MaxLines = 2 })
        .AddRow("a\nbc\nde")
        .Build();
      Table shortTable = new TableBuilder()
        .AddColumn(new TableColumn("Lines") { MaxLines = 2 })
        .AddRow("a\nb\nc")
        .Build();

      // Act
      string[] exactLines = Plain(exactTable.Render(80));
      string[] shortLines = Plain(shortTable.Render(80));

      // Assert — no marker and no clipped character: every line of text is shown.
      exactLines.Length.ShouldBe(6);
      exactLines[3].ShouldBe("│ a     │");
      exactLines[4].ShouldBe("│ bc de │");
      shortLines.Length.ShouldBe(6);
      shortLines[3].ShouldBe("│ a     │");
      shortLines[4].ShouldBe("│ b c   │");

      // A text column created with AddTextColumn wraps the same way.
      Table presetTable = new TableBuilder()
        .AddTextColumn("Task", maxLines: 2)
        .AddRow("a\nb\nc")
        .Build();
      string[] presetLines = Plain(presetTable.Render(12));
      presetLines[3].ShouldBe("│ a        │");
      presetLines[4].ShouldBe("│ b c      │");
      presetLines.ShouldAllBe(line => !line.Contains('…'));

      await Task.CompletedTask;
    }

    public static async Task Should_preserve_style_across_explicit_newlines_and_max_lines_cap()
    {
      // Arrange — styled explicit lines, one row that fits the cap and one that is cut.
      Table table = new TableBuilder()
        .AddColumn(new TableColumn("Lines") { MaxLines = 2 })
        .AddRow($"{Red}a\nbc\nde{Reset}")
        .AddRow($"{Red}first\nsecond\nthird{Reset}")
        .Build();

      // Act — natural width is the widest explicit line (6).
      string[] lines = table.Render(80);
      string[] plain = Plain(lines);

      // Assert
      plain.Length.ShouldBe(8);
      plain[3].ShouldBe("│ a      │");
      plain[4].ShouldBe("│ bc de  │");
      plain[5].ShouldBe("│ first  │");
      plain[6].ShouldBe("│ secon… │");
      for (int i = 3; i <= 6; i++)
      {
        lines[i].ShouldContain(Red, Case.Sensitive, $"line {i}");
      }

      lines[6].ShouldContain($"{Reset}…");
      AssertNoBleed(lines);

      await Task.CompletedTask;
    }

    public static async Task Should_close_hyperlink_across_max_lines_cap()
    {
      // Arrange — at 8 cells the link text wraps to "one two ", "three ", "four ", "five".
      Table table = new TableBuilder()
        .AddColumn(new TableColumn("Text") { WordWrap = true, MaxWidth = 8, MaxLines = 2 })
        .AddRow($"{LinkOpen}one two three four five{LinkClose}")
        .Build();

      // Act
      string[] lines = table.Render(80);

      // Assert — both lines carry the link, and the marker sits after the link closes.
      string[] plain = Plain(lines);
      plain[3].ShouldBe("│ one two  │");
      plain[4].ShouldBe("│ three f… │");
      lines[3].ShouldContain(LinkOpen);
      lines[4].ShouldContain(LinkOpen);
      lines[4].IndexOf('…', StringComparison.Ordinal)
        .ShouldBeGreaterThan(lines[4].LastIndexOf(LinkClose, StringComparison.Ordinal));
      AssertNoBleed(lines);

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

    private static string[] Plain(string[] lines) => [.. lines.Select(AnsiStringUtils.StripAnsiCodes)];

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

} // namespace TimeWarp.Terminal.Tests.Core.TableWidgetMaxLines
#endregion
