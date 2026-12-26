#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal-layout/timewarp-terminal-layout.csproj

#region Purpose
// Check shared rendering rules for reproducible inputs at every width in a range.
#endregion

#region Design
// A fixed Park-Miller sequence gives reproducible word lengths independent of the runtime.
// Check wrapped content without borders or headers. For tables, compute natural widths
// from the generated text and caps independently of the fitter, then sweep terminal widths.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.Rendering
{
  [TestTag("Widgets")]
  public class RenderingWidthRangeTests
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<RenderingWidthRangeTests>();

    public static async Task Should_never_add_a_blank_line_when_wrapping()
    {
      long seed = 67;
      string NextWord()
      {
        seed = seed * 48271 % 2147483647;
        return new string('x', 1 + (int)(seed % 24));
      }

      for (int sample = 0; sample < 10; sample++)
      {
        string text = string.Join(" ", Enumerable.Range(0, 12).Select(_ => NextWord()));
        Table table = new TableBuilder().AddTextColumn("C").AddRow(text).Build();
        Panel panel = new PanelBuilder().Content(text).WordWrap(true).Build();
        Layout layout = new LayoutBuilder().Item(text).Build();

        for (int width = 8; width <= 48; width++)
        {
          string label = $"sample {sample}, width {width}";
          AssertContent(table.Render(width)[3..^1], $"table {label}");
          AssertContent(panel.Render(width)[1..^1], $"panel {label}");
          AssertContent(layout.Render(width), $"layout {label}");
        }
      }

      await Task.CompletedTask;
    }

    public static async Task Should_only_grow_visible_grow_columns_up_to_their_caps()
    {
      foreach (BorderStyle borderStyle in new[] { BorderStyle.Square, BorderStyle.None })
      {
        Table table = new TableBuilder()
          .Border(borderStyle)
          .HideHeaders()
          .AddColumn(new TableColumn("Hidden long header") { Shrink = false })
          .AddColumn(new TableColumn("Empty") { Grow = true })
          .AddColumn(new TableColumn("Also hidden") { Grow = true, MaxWidth = 6 })
          .AddRow("ab", "", "cd")
          .Build();

        int overhead = borderStyle == BorderStyle.None ? 2 : 7;
        table.RenderNatural().ShouldBe(table.Render(overhead + 4));
        for (int available = 4; available <= 48; available++)
        {
          string right = "cd".PadRight(Math.Min(available - 2, 6));
          string[] lines = table.Render(overhead + available);
          if (borderStyle == BorderStyle.None)
          {
            lines.ShouldBe([$"ab  {right}"]);
          }
          else
          {
            lines[1].ShouldBe($"│ ab │ {right} │");
          }
        }
      }

      await Task.CompletedTask;
    }

    public static async Task Should_fill_the_row_when_two_columns_have_caps()
    {
      foreach (bool grow in new[] { true, false })
      {
        Table table = new TableBuilder()
          .Border(BorderStyle.Square)
          .HideHeaders()
          .AddColumn(new TableColumn("A") { Grow = grow, MaxWidth = 29 })
          .AddColumn(new TableColumn("B") { Grow = grow, MaxWidth = 43 })
          .AddColumn(new TableColumn("C") { Grow = grow })
          .AddRow("a", "b", "c")
          .Build();
        table.Expand = !grow;

        string[] lines = table.Render(100);
        lines[1].ShouldBe($"│ {"a".PadRight(29)} │ {"b".PadRight(31)} │ {"c".PadRight(30)} │", $"Grow = {grow}");
      }

      await Task.CompletedTask;
    }

    public static async Task Should_fit_columns_and_measure_only_visible_content()
    {
      long seed = 68;
      int Next(int limit)
      {
        seed = seed * 48271 % 2147483647;
        return (int)(seed % limit);
      }

      for (int sample = 0; sample < 128; sample++)
      {
        TableBuilder tableBuilder = new();
        bool headers = Next(2) == 1;
        bool bordered = Next(2) == 1;
        string[] cells = new string[1 + Next(6)];
        int visible = 0;
        bool canDrop = false;
        bool anyGrow = false;
        bool uncappedGrow = false;
        bool anyUncapped = false;
        int content = 0;
        for (int index = 0; index < cells.Length; index++)
        {
          string header = new('H', Next(12));
          cells[index] = new string('x', Next(24));
          int? cap = Next(2) == 1 ? Next(16) : null;
          TableColumn tableColumn = new(header)
          {
            Grow = Next(2) == 1,
            Shrink = Next(2) == 1,
            MinWidth = Next(12),
            MaxWidth = cap,
            DropPriority = Next(4) == 0 ? Next(3) : null
          };
          _ = tableBuilder.AddColumn(tableColumn);
          int natural = Math.Min(cap ?? int.MaxValue, Math.Max(headers ? header.Length : 0, cells[index].Length));
          if (natural > 0)
          {
            canDrop |= tableColumn.DropPriority.HasValue;
            anyGrow |= tableColumn.Grow;
            uncappedGrow |= tableColumn.Grow && cap is null;
            anyUncapped |= cap is null;
            visible++;
            content += natural;
          }
        }

        Table table = tableBuilder.AddRow(cells).Build();
        table.ShowHeaders = headers;
        table.Border = bordered ? BorderStyle.Square : BorderStyle.None;
        table.Expand = Next(2) == 1;
        bool fillsRow = anyGrow ? uncappedGrow : table.Expand && bordered && anyUncapped;
        int overhead = bordered ? 3 * visible + 1 : 2 * (visible - 1);
        string[] naturalLines = table.RenderNatural();
        int expectedLines = bordered ? 3 : 1;
        if (headers)
        {
          expectedLines += bordered ? 2 : 1;
        }

        naturalLines.Length.ShouldBe(visible == 0 ? 0 : expectedLines, $"natural sample {sample}");
        foreach (string line in naturalLines)
        {
          AnsiStringUtils.GetVisibleLength(line).ShouldBe(content + overhead, $"natural sample {sample}");
        }

        for (int width = 1; width <= 64; width++)
        {
          string label = $"sample {sample}, width {width}";
          string[] lines = table.Render(width);
          if (width >= visible + overhead)
          {
            lines.Length.ShouldBe(naturalLines.Length, label);
          }

          if (bordered && !canDrop && lines.Length > 0)
          {
            lines[0].Count(character => character == '┬').ShouldBe(visible - 1, label);
          }

          if (!canDrop && fillsRow && width >= content + overhead)
          {
            AnsiStringUtils.GetVisibleLength(lines[0]).ShouldBe(width, label);
          }

          foreach (string line in lines)
          {
            AnsiStringUtils.GetVisibleLength(line).ShouldBeLessThanOrEqualTo(width, label);
            line.Length.ShouldBe(lines[0].Length, label);
          }
        }
      }

      await Task.CompletedTask;
    }

    private static void AssertContent(string[] lines, string label)
    {
      lines.Length.ShouldBeGreaterThan(0, label);
      foreach (string line in lines)
      {
        line.ShouldContain("x", Case.Sensitive, label);
      }
    }
  }
}
