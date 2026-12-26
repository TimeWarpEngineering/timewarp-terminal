#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Purpose
// Check shared rendering rules for reproducible inputs at every width in a range.
#endregion

#region Design
// A fixed Park-Miller sequence gives reproducible word lengths independent of the runtime.
// Check wrapped content without borders or headers. For tables, compute natural widths
// from the generated text and caps independently of the fitter, then sweep terminal widths.
#endregion

using TimeWarp.Flexbox;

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
        return new string('x', 1 + Next(ref seed, 24));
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

    public static async Task Should_draw_every_item_at_its_solved_width()
    {
      long seed = 97;
      for (int sample = 0; sample < 12; sample++)
      {
        int padding = Next(ref seed, 4);
        BorderStyle borderStyle = Next(ref seed, 2) == 0 ? BorderStyle.None : BorderStyle.Square;
        Panel panel = new PanelBuilder().Border(borderStyle).PaddingHorizontal(padding)
          .Content("P").Width(20 + Next(ref seed, 20)).Build();
        Rule rule = new RuleBuilder().Title("R").Width(32).Build();
        Table table = new TableBuilder().Border(borderStyle).AddColumns("T", "K").AddRow("a", "b").Build();
        panel.MinWidth.ShouldBe(2 * padding + (borderStyle == BorderStyle.None ? 1 : 3));
        table.MinWidth.ShouldBe(borderStyle == BorderStyle.None ? 4 : 9);
        Layout layout = new LayoutBuilder().Direction(FlexDirection.Row)
          .Item(panel).Item(rule).Item(table).Item("❤️").Item("Z").Build();

        for (int width = 1; width <= 64; width++)
        {
          string label = $"sample {sample}, width {width}";
          IReadOnlyList<LayoutBox> boxes = layout.CalculateBoxes(width);
          string[] lines = layout.Render(width);
          boxes[3].Width.ShouldBe(2, label);
          for (int y = 0; y < lines.Length; y++)
          {
            int rightEdge = boxes.Where(layoutBox => layoutBox.Y <= y && y < layoutBox.Y + layoutBox.Height)
              .Max(layoutBox => layoutBox.X + layoutBox.Width);
            AnsiStringUtils.GetVisibleLength(lines[y]).ShouldBe(Math.Max(width, rightEdge), label);
          }

          string output = string.Join(Environment.NewLine, lines);
          foreach (string marker in new[] { "P", "R", "T", "K", "❤️", "Z" })
          {
            output.ShouldContain(marker, Case.Sensitive, label);
          }

          foreach (IWidget widget in new IWidget[] { panel, rule, table })
          {
            if (width >= widget.MinWidth)
            {
              string[] exact = widget.RenderExact(width);
              exact.Length.ShouldBeGreaterThan(0, label);
              foreach (string line in exact)
              {
                AnsiStringUtils.GetVisibleLength(line).ShouldBe(width, label);
              }
            }
          }
        }
      }

      await Task.CompletedTask;
    }

    public static async Task Should_size_each_placement_of_the_same_widget_independently()
    {
      Rule rule = new RuleBuilder().Width(25).Build();
      Layout layout = new LayoutBuilder().Direction(FlexDirection.Row)
        .Item(flexItemBuilder => flexItemBuilder.Width(3), rule)
        .Item("X")
        .Item(flexItemBuilder => flexItemBuilder.Width(5), rule)
        .Build();

      layout.Render(9).Single().ShouldBe("───X─────");
      rule.Render(9).Length.ShouldBe(25);

      await Task.CompletedTask;
    }

    public static async Task Should_render_without_throwing_when_rows_overflow()
    {
      long seed = 95;
      for (int sample = 0; sample < 10; sample++)
      {
        string first = new('a', 2 + Next(ref seed, 14));
        string second = new('b', 2 + Next(ref seed, 14));
        int gap = Next(ref seed, 4);
        string spaces = new(' ', gap);
        Layout endLayout = new LayoutBuilder()
          .Direction(FlexDirection.Row)
          .JustifyContent(Justify.FlexEnd)
          .Gap(gap)
          .Item(flexItemBuilder => flexItemBuilder.Shrink(0), first)
          .Item(flexItemBuilder => flexItemBuilder.Shrink(0), second)
          .Build();
        Layout reverseLayout = new LayoutBuilder()
          .Direction(FlexDirection.RowReverse)
          .Gap(gap)
          .Item(flexItemBuilder => flexItemBuilder.Shrink(0), first)
          .Item(flexItemBuilder => flexItemBuilder.Shrink(0), second)
          .Build();

        for (int width = 1; width <= 48; width++)
        {
          string label = $"sample {sample}, width {width}";
          endLayout.Render(width).Single().ShouldBe((first + spaces + second).PadLeft(width), label);
          reverseLayout.Render(width).Single().ShouldBe((second + spaces + first).PadLeft(width), label);
        }
      }

      await Task.CompletedTask;
    }

    public static async Task Should_render_nested_widgets_at_every_width()
    {
      long seed = 95;
      foreach (FlexDirection flexDirection in Enum.GetValues<FlexDirection>())
      {
        foreach (Align align in Enum.GetValues<Align>())
        {
          foreach (Justify justify in Enum.GetValues<Justify>())
          {
            string text = new('x', 3 + Next(ref seed, 18));
            Panel panel = new PanelBuilder().Content(text).Build();
            Table table = new TableBuilder().AddTextColumn("C").AddRow(text).Build();
            Layout layout = new LayoutBuilder()
              .Direction(flexDirection)
              .AlignItems(align)
              .JustifyContent(justify)
              .Gap(Next(ref seed, 3))
              .Item(panel)
              .Item(table)
              .Row(layoutBuilder => layoutBuilder
                .Item(flexItemBuilder => flexItemBuilder.Shrink(0), text)
                .Item(flexItemBuilder => flexItemBuilder.Shrink(0), text))
              .Item(flexItemBuilder => flexItemBuilder.Width(20), text)
              .Build();

            for (int width = 1; width <= 48; width++)
            {
              layout.Render(width).Length.ShouldBeGreaterThan(0, $"{flexDirection}, {align}, {justify}, width {width}");
            }
          }
        }
      }

      await Task.CompletedTask;
    }

    public static async Task Should_keep_narrow_siblings_aligned_when_a_column_overflows()
    {
      foreach (Align align in new[] { Align.Center, Align.FlexEnd })
      {
        Layout layout = new LayoutBuilder()
          .AlignItems(align)
          .Item(flexItemBuilder => flexItemBuilder.Width(20), "wide")
          .Item("ok")
          .Build();

        IReadOnlyList<LayoutBox> boxes = layout.CalculateBoxes(10);
        boxes[0].X.ShouldBe(0);
        boxes[1].X.ShouldBe(align == Align.Center ? 4 : 8);
        layout.Render(10)[0].TrimEnd().ShouldBe("wide");
      }

      await Task.CompletedTask;
    }

    public static async Task Should_shift_all_lines_of_an_overflowing_row_together()
    {
      Layout layout = new LayoutBuilder()
        .Direction(FlexDirection.Row)
        .JustifyContent(Justify.FlexEnd)
        .Gap(1)
        .Item(flexItemBuilder => flexItemBuilder.Shrink(0), "left")
        .Item(flexItemBuilder => flexItemBuilder.Shrink(0), "right\nagain")
        .Build();

      string[] lines = layout.Render(6);
      lines[0].ShouldBe("left right");
      lines[1].ShouldBe("     again");
      layout.CalculateBoxes(6)[0].X.ShouldBe(0);

      await Task.CompletedTask;
    }

    public static async Task Should_only_grow_visible_grow_columns_up_to_their_caps()
    {
      foreach (BorderStyle borderStyle in new[] { BorderStyle.Square, BorderStyle.None })
      {
        Table table = new TableBuilder()
          .Border(borderStyle)
          .HideHeaders()
          .AddColumn(new TableColumn("Hidden long header") { ColumnRole = ColumnRole.Key })
          .AddColumn(new TableColumn("Empty") { ColumnRole = ColumnRole.Text })
          .AddColumn(new TableColumn("Also hidden") { ColumnRole = ColumnRole.Text, MaxWidth = 6 })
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
      Table table = new TableBuilder()
        .Border(BorderStyle.Square)
        .HideHeaders()
        .AddColumn(new TableColumn("A") { ColumnRole = ColumnRole.Text, MaxWidth = 29 })
        .AddColumn(new TableColumn("B") { ColumnRole = ColumnRole.Text, MaxWidth = 43 })
        .AddColumn(new TableColumn("C") { ColumnRole = ColumnRole.Text })
        .AddRow("a", "b", "c")
        .Build();

      string[] lines = table.Render(100);
      lines[1].ShouldBe($"│ {"a".PadRight(29)} │ {"b".PadRight(31)} │ {"c".PadRight(30)} │");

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
        int requiredColumns = 0;
        bool uncappedGrow = false;
        int content = 0;
        for (int index = 0; index < cells.Length; index++)
        {
          string header = new('H', Next(12));
          cells[index] = new string('x', Next(24));
          int? cap = Next(2) == 1 ? Next(16) : null;
          TableColumn tableColumn = new(header)
          {
            ColumnRole = (ColumnRole)Next(3),
            MinWidth = Next(12),
            MaxWidth = cap,
            ColumnDrop = Next(4) == 0 ? ColumnDrop.First : ColumnDrop.None
          };
          _ = tableBuilder.AddColumn(tableColumn);
          int natural = Math.Min(cap ?? int.MaxValue, Math.Max(headers ? header.Length : 0, cells[index].Length));
          if (natural > 0)
          {
            if (tableColumn.ColumnDrop == ColumnDrop.None)
            {
              requiredColumns++;
            }

            uncappedGrow |= tableColumn.ColumnRole == ColumnRole.Text && cap is null;
            visible++;
            content += natural;
          }
        }

        Table table = tableBuilder.AddRow(cells).Build();
        table.ShowHeaders = headers;
        table.Border = bordered ? BorderStyle.Square : BorderStyle.None;
        bool canDrop = requiredColumns < visible;
        int kept = Math.Max(1, requiredColumns);
        int minimum = visible == 0 ? 1 : bordered ? 4 * kept + 1 : 3 * kept - 2;
        table.MinWidth.ShouldBe(minimum, $"minimum sample {sample}");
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
          lines.Length.ShouldBe(width >= minimum ? naturalLines.Length : 0, label);

          if (bordered && !canDrop && lines.Length > 0)
          {
            lines[0].Count(character => character == '┬').ShouldBe(visible - 1, label);
          }

          if (!canDrop && uncappedGrow && width >= content + overhead)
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

    private static int Next(ref long seed, int limit)
    {
      seed = seed * 48271 % 2147483647;
      return (int)(seed % limit);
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
