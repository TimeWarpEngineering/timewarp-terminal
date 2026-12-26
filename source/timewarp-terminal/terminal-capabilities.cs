#region Purpose
// Evaluate terminal capabilities independently of the host console and environment.
#endregion

#region Design
// Evaluate only the requested capability so colored writes skip hyperlink probes.
// VTE advertises version 0.50 and later as 5000 and above.
#endregion

namespace TimeWarp.Terminal;

internal readonly record struct TerminalCapabilities
(
  bool IsInputRedirected,
  bool IsOutputRedirected,
  Func<string, string?> GetVariable
)
{
  internal bool IsInteractive => !IsInputRedirected && !IsOutputRedirected;

  internal bool SupportsColor =>
    !IsOutputRedirected
    && string.IsNullOrEmpty(GetVariable("NO_COLOR"))
    && GetVariable("TERM") != "dumb";

  internal bool SupportsHyperlinks =>
    !IsOutputRedirected
    &&
    (
      GetVariable("WT_SESSION") is not null
      || GetVariable("TERM_PROGRAM") is "vscode" or "iTerm.app" or "Hyper" or "ghostty"
      || GetVariable("KONSOLE_VERSION") is not null
      || (int.TryParse(GetVariable("VTE_VERSION"), out int version) && version >= 5000)
    );
}
