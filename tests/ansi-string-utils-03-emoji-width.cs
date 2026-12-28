#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Purpose
// Test AnsiStringUtils with emoji and wide characters
#endregion

#region Design
// Emoji occupy two columns even when a variation selector changes the UTF-16 length.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.Core.AnsiStringUtilsEmoji
{
  [TestTag("Widgets")]
  public class AnsiStringUtilsEmojiTests
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<AnsiStringUtilsEmojiTests>();

    public static async Task Should_keep_ascii_based_graphemes_whole_at_column_boundaries()
    {
      const string Keycap = "1\uFE0F\u20E3";
      AnsiStringUtils.TruncateVisible($"ab{Keycap}cd", 3).ShouldBe("ab");
      AnsiStringUtils.TruncateWithEllipsis($"ab{Keycap}cd", 4, TruncateMode.Start).ShouldBe("…cd");
      AnsiStringUtils.WrapText($"ab{Keycap}cd", 3).ShouldBe(["ab", $"{Keycap}c", "d"]);
      AnsiStringUtils.TruncateVisible("abe\u0301cd", 3).ShouldBe("abe\u0301");

      await Task.CompletedTask;
    }

    public static async Task Should_get_visible_length_for_emoji()
    {
      int length = AnsiStringUtils.GetVisibleLength("📍 Location");

      length.ShouldBe(11);

      await Task.CompletedTask;
    }

    public static async Task Should_get_visible_length_for_styled_emoji()
    {
      string styled = "\x1b[31m📍 Location\x1b[0m";

      int length = AnsiStringUtils.GetVisibleLength(styled);

      length.ShouldBe(11);

      await Task.CompletedTask;
    }

    public static async Task Should_get_visible_length_for_weather_emoji_string()
    {
      int length = AnsiStringUtils.GetVisibleLength("🌡️ Temperature");

      length.ShouldBe(14);

      await Task.CompletedTask;
    }

    public static async Task Should_pad_right_correctly_with_emoji()
    {
      string text = "📍 Pin";

      string padded = AnsiStringUtils.PadRightVisible(text, 15);

      AnsiStringUtils.GetVisibleLength(padded).ShouldBe(15);
      padded.ShouldEndWith("         ");

      await Task.CompletedTask;
    }

    public static async Task Should_pad_left_correctly_with_emoji()
    {
      string text = "📍 Pin";

      string padded = AnsiStringUtils.PadLeftVisible(text, 15);

      AnsiStringUtils.GetVisibleLength(padded).ShouldBe(15);
      padded.ShouldStartWith("         ");

      await Task.CompletedTask;
    }

    public static async Task Should_center_correctly_with_emoji()
    {
      string text = "📍 Pin";

      string centered = AnsiStringUtils.CenterVisible(text, 16);

      AnsiStringUtils.GetVisibleLength(centered).ShouldBe(16);

      await Task.CompletedTask;
    }

    public static async Task Should_get_visible_length_for_plain_ascii_unchanged()
    {
      AnsiStringUtils.GetVisibleLength("Hello World").ShouldBe(11);
      AnsiStringUtils.GetVisibleLength("Error").ShouldBe(5);
      AnsiStringUtils.GetVisibleLength("").ShouldBe(0);
      AnsiStringUtils.GetVisibleLength(null).ShouldBe(0);

      await Task.CompletedTask;
    }
  }
}
