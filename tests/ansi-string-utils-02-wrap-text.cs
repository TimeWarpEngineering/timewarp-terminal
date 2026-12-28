#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Purpose
// Test AnsiStringUtils.WrapText functionality
#endregion

#region Design
// Each wrapped line must restore active color. Only the link label occupies columns.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.Core.AnsiStringUtilsWrap
{
  [TestTag("Widgets")]
  public class AnsiStringUtilsWrapTextTests
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<AnsiStringUtilsWrapTextTests>();

    public static async Task Should_wrap_plain_text_at_word_boundaries()
    {
      string text = "Hello World Test";

      IReadOnlyList<string> lines = TimeWarp.Terminal.AnsiStringUtils.WrapText(text, 10);

      lines.Count.ShouldBe(2);
      lines[0].ShouldBe("Hello ");
      lines[1].ShouldBe("World Test");

      await Task.CompletedTask;
    }

    public static async Task Should_drop_only_overflowing_separators()
    {
      TimeWarp.Terminal.AnsiStringUtils.WrapText("Hello World ", 5).ShouldBe(["Hello", "World"]);
      TimeWarp.Terminal.AnsiStringUtils.WrapText("a abc   d", 5).ShouldBe(["a abc", "d"]);
      TimeWarp.Terminal.AnsiStringUtils.WrapText("abcdef gh", 3).ShouldBe(["abc", "def", "gh"]);
      TimeWarp.Terminal.AnsiStringUtils.WrapText("a abc d", 4).ShouldBe(["a ", "abc ", "d"]);
      TimeWarp.Terminal.AnsiStringUtils.WrapText("界界 x", 4).ShouldBe(["界界", "x"]);

      await Task.CompletedTask;
    }

    public static async Task Should_keep_non_breaking_spaces_in_words()
    {
      foreach (char space in new[] { '\u00A0', '\u2007', '\u202F' })
      {
        string unit = $"10{space}km";
        TimeWarp.Terminal.AnsiStringUtils.WrapText($"a {unit} away", 5).ShouldBe(["a ", unit, "away"]);
        TimeWarp.Terminal.AnsiStringUtils.WrapText($"{unit} away", 4).ShouldBe([$"10{space}k", "m ", "away"]);
        TimeWarp.Terminal.AnsiStringUtils.WrapText($"abc {space}x", 4).ShouldBe(["abc ", $"{space}x"]);
        string styled = $"\x1b[31m{space}x\x1b[0m";
        TimeWarp.Terminal.AnsiStringUtils.WrapText($"abc {styled}", 4).ShouldBe(["abc ", styled]);
      }

      await Task.CompletedTask;
    }

    public static async Task Should_return_empty_line_for_null_input()
    {
      IReadOnlyList<string> lines = TimeWarp.Terminal.AnsiStringUtils.WrapText(null, 20);

      lines.Count.ShouldBe(1);
      lines[0].ShouldBe("");

      await Task.CompletedTask;
    }

    public static async Task Should_return_empty_line_for_empty_input()
    {
      IReadOnlyList<string> lines = TimeWarp.Terminal.AnsiStringUtils.WrapText("", 20);

      lines.Count.ShouldBe(1);
      lines[0].ShouldBe("");

      await Task.CompletedTask;
    }

    public static async Task Should_break_long_words()
    {
      string text = "Supercalifragilisticexpialidocious";

      IReadOnlyList<string> lines = TimeWarp.Terminal.AnsiStringUtils.WrapText(text, 10);

      lines.Count.ShouldBeGreaterThan(1);

      foreach (string line in lines)
      {
        TimeWarp.Terminal.AnsiStringUtils.GetVisibleLength(line).ShouldBeLessThanOrEqualTo(10);
      }

      await Task.CompletedTask;
    }

    public static async Task Should_preserve_ansi_color_codes_across_lines()
    {
      string text = $"{AnsiColors.Red}This is red text that wraps{AnsiColors.Reset}";

      IReadOnlyList<string> lines = TimeWarp.Terminal.AnsiStringUtils.WrapText(text, 15);

      lines.Count.ShouldBeGreaterThan(1);

      lines[0].ShouldContain(AnsiColors.Red);

      if (lines.Count > 1)
      {
        lines[1].ShouldContain(AnsiColors.Red);
      }

      await Task.CompletedTask;
    }

    public static async Task Should_handle_text_shorter_than_width()
    {
      string text = "Short";

      IReadOnlyList<string> lines = TimeWarp.Terminal.AnsiStringUtils.WrapText(text, 20);

      lines.Count.ShouldBe(1);
      lines[0].ShouldBe("Short");

      await Task.CompletedTask;
    }

    public static async Task Should_handle_text_exactly_at_width()
    {
      string text = "1234567890";

      IReadOnlyList<string> lines = TimeWarp.Terminal.AnsiStringUtils.WrapText(text, 10);

      lines.Count.ShouldBe(1);
      lines[0].ShouldBe("1234567890");

      await Task.CompletedTask;
    }

    public static async Task Should_handle_minimum_width_of_one()
    {
      string text = "ABC";

      IReadOnlyList<string> lines = TimeWarp.Terminal.AnsiStringUtils.WrapText(text, 0);

      lines.Count.ShouldBe(3);
      lines[0].ShouldBe("A");
      lines[1].ShouldBe("B");
      lines[2].ShouldBe("C");

      await Task.CompletedTask;
    }

    public static async Task Should_handle_multiple_spaces()
    {
      string text = "Hello   World";

      IReadOnlyList<string> lines = TimeWarp.Terminal.AnsiStringUtils.WrapText(text, 20);

      lines.Count.ShouldBe(1);

      await Task.CompletedTask;
    }

    public static async Task Should_handle_osc8_hyperlinks()
    {
      string text = "\x1b]8;;https://example.com\x1b\\Click Here\x1b]8;;\x1b\\";

      IReadOnlyList<string> lines = TimeWarp.Terminal.AnsiStringUtils.WrapText(text, 20);

      lines.Count.ShouldBe(1);

      TimeWarp.Terminal.AnsiStringUtils.GetVisibleLength(lines[0]).ShouldBe(10);

      await Task.CompletedTask;
    }

    public static async Task Should_keep_word_with_embedded_ansi_codes_together()
    {
      string text = "go un\x1b[31mbreak\x1b[0mable";

      IReadOnlyList<string> lines = TimeWarp.Terminal.AnsiStringUtils.WrapText(text, 11);

      lines.Count.ShouldBe(2);
      TimeWarp.Terminal.AnsiStringUtils.StripAnsiCodes(lines[0]).ShouldBe("go ");
      TimeWarp.Terminal.AnsiStringUtils.StripAnsiCodes(lines[1]).ShouldBe("unbreakable");

      await Task.CompletedTask;
    }

    public static async Task Should_not_reopen_closed_hyperlink_on_wrapped_lines()
    {
      string url = "https://example.com";
      string text = $"\x1b]8;;{url}\x1b\\Link\x1b]8;;\x1b\\ trailing words that wrap here";

      IReadOnlyList<string> lines = TimeWarp.Terminal.AnsiStringUtils.WrapText(text, 12);

      lines.Count.ShouldBeGreaterThan(1);

      for (int i = 1; i < lines.Count; i++)
      {
        lines[i].ShouldNotContain(url);
      }

      await Task.CompletedTask;
    }

    public static async Task Should_carry_open_hyperlink_across_wrapped_lines()
    {
      string url = "https://example.com";
      string text = $"\x1b]8;;{url}\x1b\\linked text that wraps across\x1b]8;;\x1b\\";

      IReadOnlyList<string> lines = TimeWarp.Terminal.AnsiStringUtils.WrapText(text, 12);

      lines.Count.ShouldBeGreaterThan(1);
      lines[1].ShouldContain(url);

      await Task.CompletedTask;
    }

    public static async Task Should_drop_grapheme_wider_than_max_width()
    {
      UnicodeWidth.GetTextWidth("😀").ShouldBe(2);

      IReadOnlyList<string> lines = TimeWarp.Terminal.AnsiStringUtils.WrapText("😀", 1);

      foreach (string line in lines)
      {
        TimeWarp.Terminal.AnsiStringUtils.GetVisibleLength(line).ShouldBeLessThanOrEqualTo(1);
        TimeWarp.Terminal.AnsiStringUtils.StripAnsiCodes(line).ShouldNotContain("😀");
      }

      await Task.CompletedTask;
    }

    public static async Task Should_drop_wide_grapheme_between_narrow_characters()
    {
      IReadOnlyList<string> lines = TimeWarp.Terminal.AnsiStringUtils.WrapText("A😀B", 1);

      List<string> visible = [];
      foreach (string line in lines)
      {
        int width = TimeWarp.Terminal.AnsiStringUtils.GetVisibleLength(line);
        width.ShouldBeLessThanOrEqualTo(1);
        string plain = TimeWarp.Terminal.AnsiStringUtils.StripAnsiCodes(line);
        plain.ShouldNotContain("😀");
        if (plain.Length > 0)
        {
          visible.Add(plain);
        }
      }

      visible.ShouldBe(["A", "B"]);

      await Task.CompletedTask;
    }
  }
}
