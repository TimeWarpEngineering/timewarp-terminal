#!/usr/bin/env -S dotnet --
#:property AssemblyName=TimeWarp.Terminal.Tests
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Purpose
// Test Terminal static facade class - Properties
#endregion

#region Design
// The getter defaults to false when no console is attached.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.Core.TerminalStaticProperties
{
  [TestTag("Terminal")]
  public class TerminalStaticPropertyTests
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<TerminalStaticPropertyTests>();

    public static async Task Should_get_window_width_from_instance()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { WindowWidth = 120 };
      Terminal.Instance = testTerminal;

      try
      {
        int width = Terminal.WindowWidth;

        width.ShouldBe(120);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_get_is_interactive_from_instance()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { IsInteractive = true };
      Terminal.Instance = testTerminal;

      try
      {
        bool interactive = Terminal.IsInteractive;

        interactive.ShouldBeTrue();
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_get_supports_color_from_instance()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { SupportsColor = true };
      Terminal.Instance = testTerminal;

      try
      {
        bool supportsColor = Terminal.SupportsColor;

        supportsColor.ShouldBeTrue();
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_get_supports_hyperlinks_from_instance()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { SupportsHyperlinks = true };
      Terminal.Instance = testTerminal;

      try
      {
        bool supportsHyperlinks = Terminal.SupportsHyperlinks;

        supportsHyperlinks.ShouldBeTrue();
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_default_supports_color_to_true_in_test_terminal()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;

      try
      {
        Terminal.SupportsColor.ShouldBeTrue();
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_default_supports_hyperlinks_to_false_in_test_terminal()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;

      try
      {
        Terminal.SupportsHyperlinks.ShouldBeFalse();
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_detect_capabilities_independently_of_the_host()
    {
      (bool stdin, bool stdout, string key, string? value, bool interactive, bool color, bool links)[] cases =
      [
        (false, false, "TERM_PROGRAM", null,       true,  true,  false),
        (true,  false, "TERM_PROGRAM", "ghostty",  false, true,  true),
        (false, true,  "TERM_PROGRAM", "ghostty",  false, false, false),
        (true,  true,  "WT_SESSION",   "session",  false, false, false),
        (false, false, "NO_COLOR",     "",         true,  true,  false),
        (false, false, "NO_COLOR",     "0",        true,  false, false),
        (false, false, "TERM",         "dumb",     true,  false, false),
        (false, false, "TERM",         "xterm",    true,  true,  false),
        (false, false, "TERM_PROGRAM", "unknown",  true,  true,  false),
        (false, false, "TERM_PROGRAM", "vscode",   true,  true,  true),
        (false, false, "TERM_PROGRAM", "iTerm.app", true,  true,  true),
        (false, false, "TERM_PROGRAM", "Hyper",    true,  true,  true),
        (false, false, "TERM_PROGRAM", "ghostty",  true,  true,  true),
        (false, false, "WT_SESSION",   "",         true,  true,  true),
        (false, false, "KONSOLE_VERSION", "1",     true,  true,  true),
        (false, false, "VTE_VERSION",  "bad",      true,  true,  false),
        (false, false, "VTE_VERSION",  "4999",     true,  true,  false),
        (false, false, "VTE_VERSION",  "5000",     true,  true,  true),
        (false, false, "VTE_VERSION",  "6000",     true,  true,  true)
      ];

      foreach ((bool stdin, bool stdout, string key, string? value, bool interactive, bool color, bool links) in cases)
      {
        TerminalCapabilities terminalCapabilities = new(stdin, stdout, name => name == key ? value : null);
        string scenario = $"stdin redirected={stdin}, stdout redirected={stdout}, {key}={value}";
        terminalCapabilities.IsInteractive.ShouldBe(interactive, scenario);
        terminalCapabilities.SupportsColor.ShouldBe(color, scenario);
        terminalCapabilities.SupportsHyperlinks.ShouldBe(links, scenario);
      }

      await Task.CompletedTask;
    }

    public static async Task Should_not_throw_for_treat_control_c_as_input_without_console()
    {
      TimeWarpTerminal timeWarpTerminal = TimeWarpTerminal.Default;

      bool value = Should.NotThrow(() => timeWarpTerminal.TreatControlCAsInput);
      Should.NotThrow(() => timeWarpTerminal.TreatControlCAsInput = value);

      if (Console.IsInputRedirected)
      {
        value.ShouldBeFalse();
      }

      await Task.CompletedTask;
    }
  }
}
