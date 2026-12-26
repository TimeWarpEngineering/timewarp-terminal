#region Design
// Member documentation stays attached to its member inside this region.
namespace TimeWarp.Terminal;

#region Purpose
// Preserve the scoped test helper for callers that use the original API.
#endregion

/// <summary>Compatibility wrapper for <see cref="Terminal.Use"/>.</summary>
public static class TestTerminalContext
{
  /// <summary>Routes static calls to the supplied terminal until the scope is disposed.</summary>
  public static IDisposable Use([TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")] TestTerminal terminal)
    => Terminal.Use(terminal);
}
#endregion
