#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Design
// Member documentation stays attached to its member inside this region.
#region Purpose
// Test AnsiStringUtils.SplitLines and AnsiStringUtils.WrapLines: null and empty input,
// line-ending normalization, and SGR and OSC 8 close/replay across explicit line breaks.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.Core.AnsiStringUtilsSplitLines
{

  [TestTag("Widgets")]
  public class AnsiStringUtilsSplitLinesTests
  {
    private const string Red = "\x1b[31m";

    private const string Reset = "\x1b[0m";

    private const string LinkOpen = "\x1b]8;;https://example.com\x1b\\";

    private const string LinkClose = "\x1b]8;;\x1b\\";

    [ModuleInitializer]
    internal static void Register() => RegisterTests<AnsiStringUtilsSplitLinesTests>();

    public static async Task Should_expand_each_tab_to_four_spaces_across_styled_lines()
    {
      AnsiStringUtils.SplitLines($"{Red}a\tb\r\n\t\tc{Reset}")
        .ShouldBe([$"{Red}a    b{Reset}", $"{Red}        c{Reset}"]);

      await Task.CompletedTask;
    }

    public static async Task Should_return_one_empty_line_for_null_or_empty_text()
    {
      AnsiStringUtils.SplitLines(null).ShouldBe([""]);
      AnsiStringUtils.SplitLines("").ShouldBe([""]);
      AnsiStringUtils.WrapLines(null, 10).ShouldBe([""]);
      AnsiStringUtils.WrapLines("", 10).ShouldBe([""]);

      await Task.CompletedTask;
    }

    public static async Task Should_normalize_crlf_cr_and_lf_line_endings()
    {
      // Act
      IReadOnlyList<string> lines = AnsiStringUtils.SplitLines("a\r\nb\rc\nd");

      // Assert
      lines.ShouldBe(["a", "b", "c", "d"]);

      // A trailing break yields a final empty line; plain text is returned unchanged.
      AnsiStringUtils.SplitLines("plain\n").ShouldBe(["plain", ""]);
      AnsiStringUtils.SplitLines("no break").ShouldBe(["no break"]);

      await Task.CompletedTask;
    }

    public static async Task Should_close_and_replay_sgr_across_line_breaks()
    {
      // Act
      IReadOnlyList<string> lines = AnsiStringUtils.SplitLines($"{Red}one\r\ntwo\nthree{Reset} plain\nlast");

      // Assert — each styled line closes its color and the next line opens it again.
      lines.ShouldBe(
      [
        $"{Red}one{Reset}",
        $"{Red}two{Reset}",
        $"{Red}three{Reset} plain",
        "last"
      ]);

      await Task.CompletedTask;
    }

    public static async Task Should_close_and_replay_hyperlink_across_line_breaks()
    {
      // Act
      IReadOnlyList<string> lines = AnsiStringUtils.SplitLines($"{LinkOpen}one\ntwo{LinkClose} three\nfour");

      // Assert
      lines.ShouldBe(
      [
        $"{LinkOpen}one{LinkClose}",
        $"{LinkOpen}two{LinkClose} three",
        "four"
      ]);

      await Task.CompletedTask;
    }

    public static async Task Should_wrap_each_explicit_line()
    {
      // Act
      IReadOnlyList<string> lines = AnsiStringUtils.WrapLines("alpha beta\ngamma", 6);

      // Assert — pieces keep the whitespace they broke at; the explicit break starts a new line.
      lines.ShouldBe(["alpha ", "beta", "gamma"]);

      await Task.CompletedTask;
    }

    public static async Task Should_keep_style_and_hyperlink_closed_per_wrapped_line()
    {
      // Act
      IReadOnlyList<string> lines = AnsiStringUtils.WrapLines(
        $"{Red}{LinkOpen}alpha beta\r\ngamma{LinkClose}{Reset}", 6);

      // Assert
      lines.Count.ShouldBe(3);
      lines.Select(AnsiStringUtils.StripAnsiCodes).ShouldBe(["alpha ", "beta", "gamma"]);
      foreach (string line in lines)
      {
        line.ShouldStartWith(Red, Case.Sensitive, line);
        line.ShouldContain(LinkOpen, Case.Sensitive, line);
        line.LastIndexOf(LinkClose, StringComparison.Ordinal)
          .ShouldBeGreaterThan(line.LastIndexOf(LinkOpen, StringComparison.Ordinal), line);
        line.LastIndexOf(Reset, StringComparison.Ordinal)
          .ShouldBeGreaterThan(line.LastIndexOf(Red, StringComparison.Ordinal), line);
        line.ShouldNotContain('\r');
        line.ShouldNotContain('\n');
      }

      await Task.CompletedTask;
    }
  }

} // namespace TimeWarp.Terminal.Tests.Core.AnsiStringUtilsSplitLines
#endregion
