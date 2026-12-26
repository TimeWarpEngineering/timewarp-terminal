#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Purpose
// Check shared rendering rules for reproducible inputs at every width in a range.
#endregion

#region Design
// A fixed Park-Miller sequence gives reproducible word lengths independent of the runtime.
// Exclude borders and the table header. Every content line must carry text.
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
