#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Purpose
// Test OSC 8 hyperlink functionality
#endregion

#region Design
// Only the OSC 8 framing may contain raw ESC or BEL. The label counts toward
// display width even when it repeats the URL. Both write methods honor SupportsHyperlinks.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.Core.Hyperlink
{
  [TestTag("Hyperlinks")]
  public class HyperlinkTests
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<HyperlinkTests>();

    public static async Task Should_create_hyperlink_with_link_extension()
    {
      string displayText = "Click here";
      string url = "https://example.com";

      string result = displayText.Link(url);

      result.ShouldContain("\x1b]8;;");
      result.ShouldContain(url);
      result.ShouldContain(displayText);
      result.ShouldEndWith("\x1b]8;;\x1b\\");

      await Task.CompletedTask;
    }

    public static async Task Should_emit_exact_osc8_sequence()
    {
      string displayText = "GitHub";
      string url = "https://github.com";

      string result = displayText.Link(url);

      string expected = $"\x1b]8;;{url}\x1b\\{displayText}\x1b]8;;\x1b\\";
      result.ShouldBe(expected);

      await Task.CompletedTask;
    }

    public static async Task Should_create_link_with_url_first_parameter_order()
    {
      using TestTerminal testTerminal = new() { SupportsHyperlinks = true };
      testTerminal.WriteLink("https://x", "text");
      string result = testTerminal.Output;

      result.ShouldBe("\x1b]8;;https://x\x1b\\text\x1b]8;;\x1b\\");

      await Task.CompletedTask;
    }

    public static async Task Should_use_url_as_display_text_when_write_link_line_display_text_omitted()
    {
      using TestTerminal testTerminal = new() { SupportsHyperlinks = true };
      testTerminal.WriteLinkLine("https://example.com");
      string result = testTerminal.Output;

      result.ShouldBe("\x1b]8;;https://example.com\x1b\\https://example.com\x1b]8;;\x1b\\" + Environment.NewLine);

      await Task.CompletedTask;
    }

    public static async Task Should_chain_hyperlink_with_color_extensions()
    {
      string displayText = "Styled Link";
      string url = "https://example.com";

      string result = displayText.Link(url).Cyan();

      result.ShouldContain("\x1b]8;;");
      result.ShouldContain(url);
      result.ShouldContain(AnsiColors.Cyan);
      result.ShouldContain(AnsiColors.Reset);

      await Task.CompletedTask;
    }

    public static async Task Should_chain_color_then_hyperlink()
    {
      string displayText = "Colored then linked";
      string url = "https://example.com";

      string result = displayText.Blue().Link(url);

      result.ShouldContain("\x1b]8;;");
      result.ShouldContain(url);
      result.ShouldContain(AnsiColors.Blue);

      await Task.CompletedTask;
    }

    public static async Task Should_write_link_to_terminal_when_supported()
    {
      using TestTerminal testTerminal = new();
      testTerminal.SupportsHyperlinks = true;
      string url = "https://docs.microsoft.com";
      string displayText = "Microsoft Docs";

      testTerminal.WriteLink(url, displayText);

      testTerminal.Output.ShouldContain("\x1b]8;;");
      testTerminal.Output.ShouldContain(url);
      testTerminal.Output.ShouldContain(displayText);

      await Task.CompletedTask;
    }

    public static async Task Should_write_plain_text_when_hyperlinks_not_supported()
    {
      using TestTerminal testTerminal = new();
      testTerminal.SupportsHyperlinks = false;
      string url = "https://docs.microsoft.com";
      string displayText = "Microsoft Docs";

      testTerminal.WriteLink(url, displayText);

      testTerminal.Output.ShouldNotContain("\x1b]8;;");
      testTerminal.Output.ShouldBe(displayText);

      await Task.CompletedTask;
    }

    public static async Task Should_write_link_line_with_newline()
    {
      using TestTerminal testTerminal = new();
      testTerminal.SupportsHyperlinks = true;
      string url = "https://example.com";

      testTerminal.WriteLinkLine(url, "Example");

      testTerminal.Output.ShouldEndWith(Environment.NewLine);

      await Task.CompletedTask;
    }

    public static async Task Should_use_url_as_display_text_when_not_specified()
    {
      using TestTerminal testTerminal = new();
      testTerminal.SupportsHyperlinks = true;
      string url = "https://example.com";

      testTerminal.WriteLink(url);

      string output = testTerminal.Output;

      int urlCount = (output.Length - output.Replace(url, "").Length) / url.Length;
      urlCount.ShouldBe(2);

      await Task.CompletedTask;
    }

    public static async Task Should_handle_empty_display_text()
    {
      string displayText = "";
      string url = "https://example.com";

      string result = displayText.Link(url);

      result.ShouldContain("\x1b]8;;");
      result.ShouldContain(url);

      string expected = $"\x1b]8;;{url}\x1b\\\x1b]8;;\x1b\\";
      result.ShouldBe(expected);

      await Task.CompletedTask;
    }

    public static async Task Should_percent_encode_control_characters_in_url()
    {
      string displayText = "Click here";
      string url = "https://example.com/\x1bmalicious\x07path";

      string result = displayText.Link(url);

      result.ShouldContain("%1B");
      result.ShouldContain("%07");

      string expected = $"\x1b]8;;https://example.com/%1Bmalicious%07path\x1b\\{displayText}\x1b]8;;\x1b\\";
      result.ShouldBe(expected);

      int payloadStart = "\x1b]8;;".Length;
      int payloadEnd = result.IndexOf("\x1b\\", payloadStart, StringComparison.Ordinal);
      string payload = result[payloadStart..payloadEnd];
      payload.ShouldNotContain("\x1b");
      payload.ShouldNotContain("\x07");

      await Task.CompletedTask;
    }

    public static async Task Should_percent_encode_c1_string_terminator_in_url()
    {
      string displayText = "Click here";
      string url = "https://example.com/\x9cmalicious";

      string result = displayText.Link(url);

      string expected = $"\x1b]8;;https://example.com/%9Cmalicious\x1b\\{displayText}\x1b]8;;\x1b\\";
      result.ShouldBe(expected);

      int payloadStart = "\x1b]8;;".Length;
      int payloadEnd = result.IndexOf("\x1b\\", payloadStart, StringComparison.Ordinal);
      string payload = result[payloadStart..payloadEnd];
      payload.ShouldNotContain("\x9c");
      payload.ShouldContain("%9C");

      await Task.CompletedTask;
    }

    public static async Task Should_percent_encode_full_c1_range_in_url()
    {
      string displayText = "Click here";
      string url = "https://example.com/\x80\x9d\x9f";

      string result = displayText.Link(url);

      string expected = $"\x1b]8;;https://example.com/%80%9D%9F\x1b\\{displayText}\x1b]8;;\x1b\\";
      result.ShouldBe(expected);

      await Task.CompletedTask;
    }

    public static async Task Should_sanitize_url_when_used_as_display_text()
    {
      string url = "https://example.com/\x1b]0;Hacked\x07";

      using TestTerminal testTerminal = new() { SupportsHyperlinks = true };
      testTerminal.WriteLink(url);
      string result = testTerminal.Output;

      string sanitized = "https://example.com/%1B]0;Hacked%07";
      string expected = $"\x1b]8;;{sanitized}\x1b\\{sanitized}\x1b]8;;\x1b\\";
      result.ShouldBe(expected);

      await Task.CompletedTask;
    }

    public static async Task Should_leave_explicit_display_text_unmodified()
    {
      string displayText = "Click \x1b[31mhere\x1b[0m";
      string url = "https://example.com/\x1b]0;Hacked\x07";

      string result = displayText.Link(url);

      string expected = $"\x1b]8;;https://example.com/%1B]0;Hacked%07\x1b\\{displayText}\x1b]8;;\x1b\\";
      result.ShouldBe(expected);

      await Task.CompletedTask;
    }

    public static async Task Should_leave_link_extension_display_text_unmodified()
    {
      string displayText = "Click \x1b[31mhere";
      string url = "https://example.com/\x9c";

      string result = displayText.Link(url);

      string expected = $"\x1b]8;;https://example.com/%9C\x1b\\{displayText}\x1b]8;;\x1b\\";
      result.ShouldBe(expected);

      await Task.CompletedTask;
    }

    public static async Task Should_sanitize_url_as_plain_text_when_hyperlinks_not_supported()
    {
      using TestTerminal testTerminal = new();
      testTerminal.SupportsHyperlinks = false;
      string url = "https://example.com/\x1b]0;Hacked\x07";

      testTerminal.WriteLink(url);

      testTerminal.Output.ShouldBe("https://example.com/%1B]0;Hacked%07");
      testTerminal.Output.ShouldNotContain("\x1b");
      testTerminal.Output.ShouldNotContain("\x07");

      await Task.CompletedTask;
    }

    public static async Task Should_sanitize_url_as_display_text_on_write_link_when_supported()
    {
      using TestTerminal testTerminal = new();
      testTerminal.SupportsHyperlinks = true;
      string url = "https://example.com/\x1b]0;Hacked\x07";

      testTerminal.WriteLink(url);

      string sanitized = "https://example.com/%1B]0;Hacked%07";
      testTerminal.Output.ShouldBe($"\x1b]8;;{sanitized}\x1b\\{sanitized}\x1b]8;;\x1b\\");

      await Task.CompletedTask;
    }

    public static async Task Should_leave_explicit_display_text_unmodified_on_plain_write_link()
    {
      using TestTerminal testTerminal = new();
      testTerminal.SupportsHyperlinks = false;
      string displayText = "Click \x1b[31mhere";
      string url = "https://example.com/\x07";

      testTerminal.WriteLink(url, displayText);

      testTerminal.Output.ShouldBe(displayText);

      await Task.CompletedTask;
    }

    public static async Task Should_sanitize_url_as_plain_text_on_write_link_line_when_not_supported()
    {
      using TestTerminal testTerminal = new();
      testTerminal.SupportsHyperlinks = false;
      string url = "https://example.com/\x1b]0;Hacked\x07";

      testTerminal.WriteLinkLine(url);

      testTerminal.Output.ShouldBe("https://example.com/%1B]0;Hacked%07" + Environment.NewLine);

      await Task.CompletedTask;
    }

    public static async Task Should_leave_normal_url_unchanged()
    {
      string displayText = "GitHub";
      string url = "https://github.com/TimeWarpEngineering/timewarp-terminal?tab=readme#usage";

      string result = displayText.Link(url);

      string expected = $"\x1b]8;;{url}\x1b\\{displayText}\x1b]8;;\x1b\\";
      result.ShouldBe(expected);

      await Task.CompletedTask;
    }

    public static async Task Should_test_terminal_default_hyperlink_support_is_false()
    {
      using TestTerminal testTerminal = new();

      testTerminal.SupportsHyperlinks.ShouldBeFalse();

      await Task.CompletedTask;
    }

    public static async Task Should_write_plain_text_when_facade_hyperlinks_not_supported()
    {
      ITerminal terminal = TimeWarp.Terminal.Terminal.Instance;
      using TestTerminal noLinksTestTerminal = new();
      using TestTerminal withLinksTestTerminal = new() { SupportsHyperlinks = true };

      try
      {
        TimeWarp.Terminal.Terminal.Instance = noLinksTestTerminal;
        TimeWarp.Terminal.Terminal.WriteLink("https://example.com", "Example");
        noLinksTestTerminal.Output.ShouldBe("Example");
        noLinksTestTerminal.Output.ShouldNotContain("\u001b");

        TimeWarp.Terminal.Terminal.Instance = withLinksTestTerminal;
        TimeWarp.Terminal.Terminal.WriteLink("https://example.com", "Example");
        withLinksTestTerminal.Output.ShouldContain("\u001b]8;;https://example.com");
        withLinksTestTerminal.Output.ShouldContain("Example");
      }
      finally
      {
        TimeWarp.Terminal.Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_write_link_line_via_facade_with_newline_and_hyperlink_gating()
    {
      ITerminal terminal = TimeWarp.Terminal.Terminal.Instance;
      using TestTerminal noLinksTestTerminal = new();
      using TestTerminal withLinksTestTerminal = new() { SupportsHyperlinks = true };

      try
      {
        TimeWarp.Terminal.Terminal.Instance = noLinksTestTerminal;
        TimeWarp.Terminal.Terminal.WriteLinkLine("https://example.com", "Example");
        noLinksTestTerminal.Output.ShouldBe("Example" + Environment.NewLine);
        noLinksTestTerminal.Output.ShouldNotContain("\u001b");

        TimeWarp.Terminal.Terminal.Instance = withLinksTestTerminal;
        TimeWarp.Terminal.Terminal.WriteLinkLine("https://example.com", "Example");
        withLinksTestTerminal.Output.ShouldContain("\u001b]8;;https://example.com");
        withLinksTestTerminal.Output.ShouldContain("Example");
        withLinksTestTerminal.Output.ShouldEndWith(Environment.NewLine);
      }
      finally
      {
        TimeWarp.Terminal.Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }
  }
}
