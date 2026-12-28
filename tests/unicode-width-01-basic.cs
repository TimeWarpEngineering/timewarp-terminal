#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

using System.Text;

#region Purpose
// Test UnicodeWidth functionality
#endregion

#region Design
// Regional indicator pairs and modified emoji each form a single grapheme.
// ZWJ, VS16 and combining marks add no width. U+1F004 has emoji presentation
// even though nearby playing cards and alchemical symbols have neutral width.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.Core.UnicodeWidthTests
{
  [TestTag("Widgets")]
  public class UnicodeWidthBasicTests
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<UnicodeWidthBasicTests>();

    public static async Task Should_keep_the_last_ascii_base_with_its_marks()
    {
      UnicodeWidth.GetTextWidth("abc1\uFE0F\u20E3def").ShouldBe(8);
      UnicodeWidth.GetTextWidth("abcde\u0301\r\n~").ShouldBe(6);

      await Task.CompletedTask;
    }

    public static async Task Should_follow_unicode_16_width_boundaries_and_emoji_presentation()
    {
      UnicodeWidth.GetRuneWidth(new Rune(0x262F)).ShouldBe(1);
      UnicodeWidth.GetRuneWidth(new Rune(0x2630)).ShouldBe(2);
      UnicodeWidth.GetRuneWidth(new Rune(0x2637)).ShouldBe(2);
      UnicodeWidth.GetRuneWidth(new Rune(0x2638)).ShouldBe(1);
      UnicodeWidth.GetRuneWidth(new Rune(0x4DC0)).ShouldBe(2);
      UnicodeWidth.GetRuneWidth(new Rune(0x18D00)).ShouldBe(2);
      UnicodeWidth.GetRuneWidth(new Rune(0x2EBF0)).ShouldBe(2);
      UnicodeWidth.GetRuneWidth(new Rune(0x1F1E6)).ShouldBe(2);
      UnicodeWidth.GetRuneWidth(new Rune(0x3099)).ShouldBe(0);
      UnicodeWidth.GetTextWidth("\U0001F6E0").ShouldBe(1);
      UnicodeWidth.GetTextWidth("\U0001F6E0\uFE0F").ShouldBe(2);

      await Task.CompletedTask;
    }

    public static async Task Should_return_width_1_for_ascii_characters()
    {
      UnicodeWidth.GetTextWidth("Hello").ShouldBe(5);
      UnicodeWidth.GetTextWidth("ABC").ShouldBe(3);

      await Task.CompletedTask;
    }

    public static async Task Should_return_width_0_for_empty_and_null()
    {
      UnicodeWidth.GetTextWidth("").ShouldBe(0);
      UnicodeWidth.GetTextWidth(null).ShouldBe(0);

      await Task.CompletedTask;
    }

    public static async Task Should_return_width_2_for_basic_emoji()
    {
      UnicodeWidth.GetTextWidth("😀").ShouldBe(2);
      UnicodeWidth.GetTextWidth("🎉").ShouldBe(2);

      await Task.CompletedTask;
    }

    public static async Task Should_return_width_2_for_weather_emoji()
    {
      UnicodeWidth.GetTextWidth("🌤️").ShouldBe(2);

      await Task.CompletedTask;
    }

    public static async Task Should_return_width_2_for_pin_emoji()
    {
      UnicodeWidth.GetTextWidth("📍").ShouldBe(2);

      await Task.CompletedTask;
    }

    public static async Task Should_return_width_2_for_thermometer_emoji()
    {
      UnicodeWidth.GetTextWidth("🌡️").ShouldBe(2);

      await Task.CompletedTask;
    }

    public static async Task Should_return_width_2_for_cloud_emoji()
    {
      UnicodeWidth.GetTextWidth("☁️").ShouldBe(2);

      await Task.CompletedTask;
    }

    public static async Task Should_return_width_2_for_cjk_character()
    {
      UnicodeWidth.GetTextWidth("漢").ShouldBe(2);
      UnicodeWidth.GetTextWidth("字").ShouldBe(2);

      await Task.CompletedTask;
    }

    public static async Task Should_return_width_2_for_fullwidth_form()
    {
      UnicodeWidth.GetTextWidth("\uFF21").ShouldBe(2);

      await Task.CompletedTask;
    }

    public static async Task Should_return_width_2_for_hangul()
    {
      UnicodeWidth.GetTextWidth("한").ShouldBe(2);

      await Task.CompletedTask;
    }

    public static async Task Should_return_width_2_for_flag_emoji()
    {
      UnicodeWidth.GetTextWidth("🇺🇸").ShouldBe(2);

      await Task.CompletedTask;
    }

    public static async Task Should_return_width_2_for_skin_tone_emoji()
    {
      UnicodeWidth.GetTextWidth("👋🏽").ShouldBe(2);

      await Task.CompletedTask;
    }

    public static async Task Should_return_correct_width_for_mixed_string()
    {
      UnicodeWidth.GetTextWidth("📍 Location").ShouldBe(11);

      await Task.CompletedTask;
    }

    public static async Task Should_return_correct_width_for_multiple_emoji()
    {
      UnicodeWidth.GetTextWidth("📍🌡️☁️").ShouldBe(6);

      await Task.CompletedTask;
    }

    public static async Task Should_return_correct_width_for_cjk_string()
    {
      UnicodeWidth.GetTextWidth("漢字テスト").ShouldBe(10);

      await Task.CompletedTask;
    }

    public static async Task Should_return_width_1_for_box_drawing_characters()
    {
      UnicodeWidth.GetTextWidth("─").ShouldBe(1);
      UnicodeWidth.GetTextWidth("│").ShouldBe(1);
      UnicodeWidth.GetTextWidth("╭").ShouldBe(1);
      UnicodeWidth.GetTextWidth("╮").ShouldBe(1);

      await Task.CompletedTask;
    }

    public static async Task Should_return_rune_width_for_single_runes()
    {
      UnicodeWidth.GetRuneWidth(new Rune('A')).ShouldBe(1);
      UnicodeWidth.GetRuneWidth(new Rune('漢')).ShouldBe(2);
      UnicodeWidth.GetRuneWidth(new Rune(0x200D)).ShouldBe(0);
      UnicodeWidth.GetRuneWidth(new Rune(0xFE0F)).ShouldBe(0);

      await Task.CompletedTask;
    }

    public static async Task Should_return_width_1_for_nfd_combining_sequence()
    {
      UnicodeWidth.GetTextWidth("e\u0301").ShouldBe(1);

      await Task.CompletedTask;
    }

    public static async Task Should_return_width_1_for_narrow_smp_symbol_blocks()
    {
      UnicodeWidth.GetRuneWidth(new Rune(0x1F0A1)).ShouldBe(1);

      UnicodeWidth.GetRuneWidth(new Rune(0x1F70A)).ShouldBe(1);

      await Task.CompletedTask;
    }

    public static async Task Should_return_width_2_for_mahjong_red_dragon()
    {
      UnicodeWidth.GetRuneWidth(new Rune(0x1F004)).ShouldBe(2);

      await Task.CompletedTask;
    }

    public static async Task Should_return_width_2_for_tangut_character()
    {
      UnicodeWidth.GetRuneWidth(new Rune(0x17000)).ShouldBe(2);

      await Task.CompletedTask;
    }
  }
}
