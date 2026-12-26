namespace TimeWarp.Terminal;

#region Purpose
// Static facade for testable terminal operations.
// Routes all calls to configurable Instance property, enabling test doubles.
#endregion

#region Design
// The facade covers common System.Console operations. Callers format values with
// interpolated strings before passing messages to the write methods.
// Instance property allows swapping implementation for testing without DI container.
// Boundary: production types do not name test types. Use accepts any ITerminal.
// Each scope captures immutable references so a forked flow can pop independently.
// Color methods use AnsiColors to wrap messages with ANSI escape sequences, applied only
// when Instance.SupportsColor is true (NO_COLOR / redirected output degrade to plain text).
// A null message writes plain (no color prefix/reset), matching the non-colored overloads.
// Error-colored writers also require !IsErrorRedirected so library SGR is not written into
// a redirected stderr when stdout is still a TTY.
// Colored widget output re-applies the color prefix after every embedded SGR reset (from
// BorderColor or styled cells) so the requested colors survive styled segments in a line.
// CA1054 suppressed for WriteLink/WriteLinkLine: OSC 8 hyperlinks use raw URL strings by design.
// Write, widget, and console members live in terminal-static.write.cs,
// terminal-static.widgets.cs, and terminal-static.console.cs so Terminal stays one
// public type and each file stays within the 500-line cap.
#endregion

/// <summary>
/// Provides static access to common terminal operations.
/// Routes all calls to the configurable <see cref="Instance"/>.
/// </summary>
/// <remarks>
/// This class provides a convenient static API similar to <see cref="System.Console"/>
/// while maintaining testability through the configurable <see cref="Instance"/> property.
/// <para>
/// Usage patterns:
/// <list type="bullet">
///   <item><description>Production code uses the static methods directly</description></item>
///   <item><description>Tests can replace <see cref="Instance"/> with a test implementation</description></item>
/// </list>
/// </para>
/// <example>
/// Production usage:
/// <code>
/// Terminal.WriteLine("Hello, World!");
/// var input = Terminal.ReadLine();
/// </code>
/// </example>
/// <example>
/// Redirect calls for the duration of an operation:
/// <code>
/// using IDisposable scope = Terminal.Use(terminal);
/// Terminal.WriteLine("Scoped output");
/// </code>
/// </example>
/// </remarks>
public static partial class Terminal
{
  private static readonly AsyncLocal<Scope?> ScopeAsyncLocal = new();

  /// <summary>
  /// Gets or sets the terminal instance used by all static methods.
  /// Defaults to <see cref="TimeWarpTerminal.Default"/> for production use.
  /// </summary>
  /// <value>The current terminal implementation.</value>
  /// <exception cref="ArgumentNullException">Thrown when attempting to set a null value.</exception>
  /// <remarks>
  /// The getter prefers the innermost <see cref="Use"/> scope in this async flow.
  /// The setter always assigns the process-wide fallback.
  /// </remarks>
  [TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")]
  public static ITerminal Instance
  {
    get => ScopeAsyncLocal.Value?.Terminal ?? field;
    set => field = value ?? throw new ArgumentNullException(nameof(value));
  } = TimeWarpTerminal.Default;

  /// <summary>
  /// Routes static calls to <paramref name="terminal"/> in this async flow.
  /// Dispose scopes in reverse order to restore the previous terminal.
  /// The caller retains ownership of the terminal.
  /// </summary>
  /// <exception cref="ArgumentNullException">The terminal is null.</exception>
  public static IDisposable Use(ITerminal terminal)
  {
    ArgumentNullException.ThrowIfNull(terminal);
    Scope scope = new(terminal, ScopeAsyncLocal.Value);
    ScopeAsyncLocal.Value = scope;
    return scope;
  }

  private sealed class Scope(ITerminal terminal, Scope? previousScope) : IDisposable
  {
    public ITerminal Terminal { get; } = terminal;

    public void Dispose()
    {
      if (ScopeAsyncLocal.Value == this)
      {
        ScopeAsyncLocal.Value = previousScope;
      }
    }
  }

  // Output Methods

  /// <summary>
  /// Writes the specified string value to the standard output stream.
  /// </summary>
  /// <param name="message">The value to write. If null, an empty string is written.</param>
  public static void Write(string? message) => Instance.Write(message ?? string.Empty);

  /// <summary>
  /// Writes the specified string value, followed by the current line terminator,
  /// to the standard output stream.
  /// </summary>
  /// <param name="message">The value to write. If null, only the line terminator is written.</param>
  public static void WriteLine(string? message = null) => Instance.WriteLine(message);

}
