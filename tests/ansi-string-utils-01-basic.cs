#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Purpose
// Test AnsiStringUtils functionality
#endregion

#region Design
// Negative padding widths clamp to zero. OSC examples use fixed-width escapes
// so a following hex digit cannot become part of the escape.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.Core.AnsiStringUtilsBasic
{
  [TestTag("Widgets")]
  public class AnsiStringUtilsTests
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<AnsiStringUtilsTests>();

    public static async Task Should_restore_outer_style_after_each_inner_reset()
    {
      string text = "before " + "one".Red() + " between \e[34mtwo\e[m after";

      text.Bold().ShouldBe("\e[1mbefore \e[31mone\e[0m\e[1m between \e[34mtwo\e[m\e[1m after\e[0m");

      await Task.CompletedTask;
    }

    public static async Task Should_leave_a_final_reset_without_reopening_the_style()
    {
      "end".Red().Bold().ShouldBe("\e[1m\e[31mend\e[0m\e[0m");
      "end\e[m".Bold().ShouldBe("\e[1mend\e[m\e[0m");

      await Task.CompletedTask;
    }

    public static async Task Should_place_ellipsis_within_the_column_budget()
    {
      TimeWarp.Terminal.AnsiStringUtils.TruncateWithEllipsis("abcdef", 4, TruncateMode.Start).ShouldBe("…def");
      TimeWarp.Terminal.AnsiStringUtils.TruncateWithEllipsis("abcdef", 4, TruncateMode.Middle).ShouldBe("ab…f");
      TimeWarp.Terminal.AnsiStringUtils.TruncateWithEllipsis("abcdef", 4, TruncateMode.End).ShouldBe("abc…");
      TimeWarp.Terminal.AnsiStringUtils.TruncateWithEllipsis("a", 1, TruncateMode.End).ShouldBe("a");
      TimeWarp.Terminal.AnsiStringUtils.TruncateWithEllipsis("界", 1, TruncateMode.End).ShouldBe("…");
      TimeWarp.Terminal.AnsiStringUtils.TruncateWithEllipsis("界", 0, TruncateMode.End).ShouldBe("");
      TimeWarp.Terminal.AnsiStringUtils.TruncateWithEllipsis("ab界z", 3, TruncateMode.Start).ShouldBe("…z");

      await Task.CompletedTask;
    }

    public static async Task Should_keep_the_middle_ellipsis_outside_the_link_and_color()
    {
      const string Open = "\x1b[31m\x1b]8;;https://example.com\x1b\\";
      const string Close = "\x1b]8;;\x1b\\\x1b[0m";
      string result = TimeWarp.Terminal.AnsiStringUtils.TruncateWithEllipsis(Open + "abcdef" + Close, 5, TruncateMode.Middle);

      result.ShouldBe(Open + "ab" + Close + "…" + Open + "ef" + Close);

      await Task.CompletedTask;
    }

    public static async Task Should_strip_basic_ansi_codes()
    {
      const string Input = "\x1b[31mError\x1b[0m";

      string result = TimeWarp.Terminal.AnsiStringUtils.StripAnsiCodes(Input);

      result.ShouldBe("Error");

      await Task.CompletedTask;
    }

    public static async Task Should_strip_256_color_codes()
    {
      string input = "\x1b[38;5;214mOrange\x1b[0m";

      string result = TimeWarp.Terminal.AnsiStringUtils.StripAnsiCodes(input);

      result.ShouldBe("Orange");

      await Task.CompletedTask;
    }

    public static async Task Should_handle_null_input()
    {
      string result = TimeWarp.Terminal.AnsiStringUtils.StripAnsiCodes(null);

      result.ShouldBe(string.Empty);

      await Task.CompletedTask;
    }

    public static async Task Should_handle_empty_input()
    {
      string result = TimeWarp.Terminal.AnsiStringUtils.StripAnsiCodes("");

      result.ShouldBe(string.Empty);

      await Task.CompletedTask;
    }

    public static async Task Should_get_visible_length_with_ansi_codes()
    {
      string styled = "\x1b[31mError\x1b[0m";

      int length = TimeWarp.Terminal.AnsiStringUtils.GetVisibleLength(styled);

      length.ShouldBe(5);

      await Task.CompletedTask;
    }

    public static async Task Should_get_visible_length_with_chained_styles()
    {
      string styled = "Warning".Yellow().Bold();

      int length = TimeWarp.Terminal.AnsiStringUtils.GetVisibleLength(styled);

      length.ShouldBe(7);

      await Task.CompletedTask;
    }

    public static async Task Should_get_visible_length_without_ansi_codes()
    {
      string plain = "Hello World";

      int length = TimeWarp.Terminal.AnsiStringUtils.GetVisibleLength(plain);

      length.ShouldBe(11);

      await Task.CompletedTask;
    }

    public static async Task Should_pad_right_accounting_for_ansi()
    {
      string styled = "Hi".Red();

      string padded = TimeWarp.Terminal.AnsiStringUtils.PadRightVisible(styled, 10);

      int visibleLength = TimeWarp.Terminal.AnsiStringUtils.GetVisibleLength(padded);
      visibleLength.ShouldBe(10);
      padded.ShouldContain(AnsiColors.Red);
      padded.ShouldEndWith("        ");

      await Task.CompletedTask;
    }

    public static async Task Should_pad_left_accounting_for_ansi()
    {
      string styled = "Hi".Blue();

      string padded = TimeWarp.Terminal.AnsiStringUtils.PadLeftVisible(styled, 10);

      int visibleLength = TimeWarp.Terminal.AnsiStringUtils.GetVisibleLength(padded);
      visibleLength.ShouldBe(10);
      padded.ShouldContain(AnsiColors.Blue);
      padded.ShouldStartWith("        ");

      await Task.CompletedTask;
    }

    public static async Task Should_center_accounting_for_ansi()
    {
      string styled = "Hi".Green();

      string centered = TimeWarp.Terminal.AnsiStringUtils.CenterVisible(styled, 10);

      int visibleLength = TimeWarp.Terminal.AnsiStringUtils.GetVisibleLength(centered);
      visibleLength.ShouldBe(10);

      centered.ShouldStartWith("    ");

      await Task.CompletedTask;
    }

    public static async Task Should_not_pad_if_already_at_width()
    {
      string text = "Hello";

      string padded = TimeWarp.Terminal.AnsiStringUtils.PadRightVisible(text, 5);

      padded.ShouldBe("Hello");

      await Task.CompletedTask;
    }

    public static async Task Should_not_truncate_if_exceeds_width()
    {
      string text = "Hello World";

      string padded = TimeWarp.Terminal.AnsiStringUtils.PadRightVisible(text, 5);

      padded.ShouldBe("Hello World");

      await Task.CompletedTask;
    }

    public static async Task Should_clamp_negative_width_to_zero_without_throwing()
    {
      TimeWarp.Terminal.AnsiStringUtils.PadRightVisible("text", -5).ShouldBe("text");
      TimeWarp.Terminal.AnsiStringUtils.PadLeftVisible("text", -5).ShouldBe("text");
      TimeWarp.Terminal.AnsiStringUtils.CenterVisible("text", -5).ShouldBe("text");

      TimeWarp.Terminal.AnsiStringUtils.PadRightVisible(null, -5).ShouldBe(string.Empty);
      TimeWarp.Terminal.AnsiStringUtils.PadLeftVisible("", -5).ShouldBe(string.Empty);
      TimeWarp.Terminal.AnsiStringUtils.CenterVisible(null, -5).ShouldBe(string.Empty);

      await Task.CompletedTask;
    }

    public static async Task Should_strip_osc8_hyperlink_sequences()
    {
      string hyperlink = "\x1b]8;;https://example.com\x1b\\Click Here\x1b]8;;\x1b\\";

      string result = TimeWarp.Terminal.AnsiStringUtils.StripAnsiCodes(hyperlink);

      result.ShouldBe("Click Here");

      await Task.CompletedTask;
    }

    public static async Task Should_strip_osc8_hyperlink_with_bel_terminator()
    {
      string hyperlink = "\x1b]8;;https://example.com\u0007Click Here\x1b]8;;\u0007";

      string result = TimeWarp.Terminal.AnsiStringUtils.StripAnsiCodes(hyperlink);

      result.ShouldBe("Click Here");

      await Task.CompletedTask;
    }

    public static async Task Should_get_visible_length_with_hyperlinks()
    {
      string displayText = "Clean Architecture with ASP.NET Core 10";
      string url = "https://www.youtube.com/watch?v=dQw4w9WgXcQ&list=PLdo4fOcmZ0oUv7O0RYoxBVJw";
      string hyperlink = $"\x1b]8;;{url}\x1b\\{displayText}\x1b]8;;\x1b\\";

      int length = TimeWarp.Terminal.AnsiStringUtils.GetVisibleLength(hyperlink);

      length.ShouldBe(39);

      await Task.CompletedTask;
    }

    public static async Task Should_handle_styled_hyperlinks()
    {
      string url = "https://example.com";
      string displayText = "Link";

      string styledHyperlink = $"\x1b[31m\x1b]8;;{url}\x1b\\{displayText}\x1b]8;;\x1b\\\x1b[0m";

      string stripped = TimeWarp.Terminal.AnsiStringUtils.StripAnsiCodes(styledHyperlink);
      int length = TimeWarp.Terminal.AnsiStringUtils.GetVisibleLength(styledHyperlink);

      stripped.ShouldBe("Link");
      length.ShouldBe(4);

      await Task.CompletedTask;
    }

    public static async Task Should_count_only_visible_chars_with_control_sequences()
    {
      const string Input = "\x1b[2K\x1b[?25lAB";

      int length = TimeWarp.Terminal.AnsiStringUtils.GetVisibleLength(Input);

      length.ShouldBe(2);

      await Task.CompletedTask;
    }

    public static async Task Should_strip_osc_title_sequence()
    {
      const string Input = "\x1b]0;My Title\u0007Hello";

      string result = TimeWarp.Terminal.AnsiStringUtils.StripAnsiCodes(Input);

      result.ShouldBe("Hello");

      await Task.CompletedTask;
    }

    public static async Task Should_strip_two_byte_escape_sequences()
    {
      const string Input = "\u001bMUp\u001bD";

      string result = TimeWarp.Terminal.AnsiStringUtils.StripAnsiCodes(Input);

      result.ShouldBe("Up");

      await Task.CompletedTask;
    }

    public static async Task Should_handle_multiple_hyperlinks_in_text()
    {
      string text = "\x1b]8;;https://a.com\x1b\\First\x1b]8;;\x1b\\ and \x1b]8;;https://b.com\x1b\\Second\x1b]8;;\x1b\\";

      string result = TimeWarp.Terminal.AnsiStringUtils.StripAnsiCodes(text);
      int length = TimeWarp.Terminal.AnsiStringUtils.GetVisibleLength(text);

      result.ShouldBe("First and Second");
      length.ShouldBe(16);

      await Task.CompletedTask;
    }
  }
}
