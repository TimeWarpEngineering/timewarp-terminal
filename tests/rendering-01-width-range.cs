#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal-layout/timewarp-terminal-layout.csproj

#region Purpose
// Check shared rendering rules for reproducible inputs at every width in a range.
#endregion

#region Design
// A fixed Park-Miller sequence gives reproducible word lengths independent of the runtime.
// Exclude borders and the table header. Every content line must carry text.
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
