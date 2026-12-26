#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Purpose
// Demonstrates OSC 8 clickable hyperlinks in terminal output.
#endregion

#region Design
// GitHub issue: https://github.com/TimeWarpEngineering/timewarp-terminal/issues/95
#endregion

using TimeWarp.Terminal;

TimeWarpTerminal timeWarpTerminal = TimeWarpTerminal.Default;

timeWarpTerminal
  .WriteLine()
  .WriteLine("OSC 8 Hyperlink Demo".Cyan().Bold())
  .WriteLine("Demonstrates clickable hyperlinks in supported terminals")
  .WriteLine()
  .WriteLine($"Terminal hyperlink support: {(timeWarpTerminal.SupportsHyperlinks ? "✓ Yes".Green() : "✗ No".Yellow())}")
  .WriteLine();

timeWarpTerminal
  .WriteLine("1. String extension - Link():")
  .WriteLine($"   Visit {"Ardalis.com".Link("https://ardalis.com")}")
  .WriteLine();

timeWarpTerminal
  .WriteLine("2. Terminal extension - WriteLink():")
  .Write("   Check out: ")
  .WriteLink("https://github.com", "GitHub")
  .WriteLine()
  .WriteLine();

timeWarpTerminal
  .WriteLine("3. URL as display text:")
  .Write("   ")
  .WriteLinkLine("https://docs.microsoft.com/dotnet")
  .WriteLine();

timeWarpTerminal
  .WriteLine("4. Hyperlinks with styling:")
  .WriteLine($"   {"Download here".Link("https://example.com/download").Blue().Underline()}")
  .WriteLine($"   {"Read the docs".Link("https://docs.example.com").Cyan().Bold()}")
  .WriteLine($"   {"Report a bug".Link("https://github.com/issues").Yellow()}")
  .WriteLine();

timeWarpTerminal
  .WriteLine("5. Multiple links in one line:")
  .WriteLine($"   {"Home".Link("https://example.com")} | {"About".Link("https://example.com/about")} | {"Contact".Link("https://example.com/contact")}")
  .WriteLine();

timeWarpTerminal
  .WriteLine("6. Links in formatted output:")
  .WriteLine($"   For more information, see the {"documentation".Link("https://docs.example.com").Cyan()}")
  .WriteLine($"   or visit our {"community forum".Link("https://forum.example.com").Green()}.")
  .WriteLine();

timeWarpTerminal
  .WriteLine("7. Practical example - Help text with links:")
  .WriteLine()
  .WritePanel(panelBuilder => panelBuilder
    .Header("TimeWarp.Terminal".Cyan().Bold())
    .Content(
        "Terminal abstractions and widgets for .NET 11\n\n" +
        $"Documentation: {"https://timewarp.dev/terminal".Link("https://timewarp.dev/terminal").Cyan()}\n" +
        $"Source:        {"GitHub".Link("https://github.com/TimeWarpEngineering/timewarp-terminal").Cyan()}\n" +
        $"Issues:        {"Report bugs".Link("https://github.com/TimeWarpEngineering/timewarp-terminal/issues").Yellow()}")
    .Border(BorderStyle.Rounded)
    .BorderColor(AnsiColors.Cyan)
    .Padding(2, 1))
  .WriteLine();

timeWarpTerminal
  .WriteLine("7b. Hyperlink in a table row:")
  .WriteLine()
  .WriteTable(tableBuilder => tableBuilder
    .AddColumn("Name")
    .AddColumn("Link")
    .AddRow("TimeWarp", "Website".Link("https://timewarp.software").Cyan()))
  .WriteLine();

timeWarpTerminal.WriteLine("8. Graceful degradation:");
if (timeWarpTerminal.SupportsHyperlinks)
{
  timeWarpTerminal.WriteLine($"   Your terminal supports hyperlinks! {"Try clicking this".Link("https://example.com").Green()}");
}
else
{
  timeWarpTerminal
    .WriteLine("   Your terminal doesn't support OSC 8 hyperlinks.")
    .WriteLine("   The text still displays, but won't be clickable.")
    .WriteLine("   Supported terminals: Windows Terminal, iTerm2, VS Code, Hyper, Ghostty, Konsole, GNOME Terminal 3.26+");
}

timeWarpTerminal.WriteLine();

timeWarpTerminal
  .WriteLine("9. OSC 8 escape sequence format:")
  .WriteLine("   \\e]8;;URL\\e\\\\DISPLAY_TEXT\\e]8;;\\e\\\\".Gray())
  .WriteLine()
  .WriteLine("Demo complete! Try running this in different terminals to see hyperlink support.".Gray())
  .WriteLine();

return 0;
