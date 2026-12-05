#region Design
// Member documentation stays attached to its member inside this region.
namespace TimeWarp.Terminal;

#region Purpose
// Ambient async-local TestTerminal for zero-config tests without mutating Terminal.Instance.
#endregion

#region Design
// Instance resolution prefers AsyncLocal Current over the process-global Terminal.Instance.
// FormatProvider overrides are also AsyncLocal (set while a context is active) so parallel Use
// scopes that assign Terminal.FormatProvider do not race the process-global value.
// SnapshotHead is an immutable linked list stored in AsyncLocal: Task.Run inside Use copies the
// head reference, and a nested push allocates a new node only in the forked flow.
#endregion

/// <summary>
/// Provides an ambient context for <see cref="TestTerminal"/> that enables zero-configuration testing
/// of CLI applications. While a context is active, <see cref="TimeWarp.Terminal.Terminal.Instance"/>
/// resolves to it without the process-global instance ever being mutated.
/// </summary>
/// <remarks>
/// <para>
/// This class uses <see cref="AsyncLocal{T}"/> to provide a test terminal that flows with the
/// async execution context, and <c>Terminal.Instance</c>'s getter consults it first. Because
/// <see cref="SetCurrent"/> and <see cref="Use"/> never touch the process-global instance,
/// each test gets its own isolated terminal even when running tests in parallel.
/// </para>
/// <para>
/// Use <see cref="SetCurrent"/> and <see cref="ClearCurrent"/> for explicit lifecycle control,
/// or <see cref="Use"/> for a scoped pattern that restores automatically.
/// </para>
/// <para>
/// Resolution order for <c>Terminal.Instance</c>:
/// <list type="number">
///   <item><description><see cref="Current"/> (if set for the current async flow)</description></item>
///   <item><description>the process-global instance (assignable directly; defaults to
///   <see cref="TimeWarpTerminal.Default"/>)</description></item>
/// </list>
/// </para>
/// </remarks>
/// <example>
/// Scoped test pattern:
/// <code>
/// public static async Task Should_display_greeting()
/// {
///     using TestTerminal terminal = new();
///     using IDisposable scope = TestTerminalContext.Use(terminal);
///
///     // TimeWarp.Terminal.Terminal.Instance now resolves to terminal in this async flow
///     Terminal.WriteLine("Hello");  // Routes to test terminal
///
///     await Program.Main(["greet", "World"]);
///
///     terminal.OutputContains("Hello, World!").ShouldBeTrue();
/// }
/// </code>
/// </example>
public static class TestTerminalContext
{
  private static readonly AsyncLocal<TestTerminal?> ContextAsyncLocal = new();
  private static readonly AsyncLocal<ContextSnapshot?> SnapshotHeadAsyncLocal = new();

  private sealed class ContextSnapshot
  {
    [TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")]
    public required TestTerminal? PreviousContext { get; init; }
    public required bool HasFormatProviderOverride { get; init; }
    public IFormatProvider? PreviousFormatProvider { get; init; }
    [TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")]
    public ContextSnapshot? Parent { get; init; }
  }

  /// <summary>
  /// Gets the current <see cref="TestTerminal"/> for the async execution context.
  /// </summary>
  /// <value>
  /// The <see cref="TestTerminal"/> for the current context, or <c>null</c> if not set.
  /// </value>
  [TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")]
  public static TestTerminal? Current => ContextAsyncLocal.Value;

  /// <summary>
  /// Gets a value indicating whether a <see cref="TestTerminal"/> is set for the current context.
  /// </summary>
  public static bool HasValue => ContextAsyncLocal.Value is not null;

  /// <summary>
  /// Sets the current <see cref="TestTerminal"/> for the async execution context.
  /// <see cref="TimeWarp.Terminal.Terminal.Instance"/> resolves to it while the context is
  /// active; the process-global instance is never mutated.
  /// </summary>
  /// <param name="terminal">The terminal to set as current.</param>
  public static void SetCurrent([TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")] TestTerminal terminal)
  {
    ArgumentNullException.ThrowIfNull(terminal);

    TimeWarp.Terminal.Terminal.CaptureFormatProviderOverride
    (
      out bool hasFormatProviderOverride,
      out IFormatProvider? previousFormatProvider
    );

    SnapshotHeadAsyncLocal.Value = new ContextSnapshot
    {
      PreviousContext = ContextAsyncLocal.Value,
      HasFormatProviderOverride = hasFormatProviderOverride,
      PreviousFormatProvider = previousFormatProvider,
      Parent = SnapshotHeadAsyncLocal.Value
    };

    ContextAsyncLocal.Value = terminal;
  }

  /// <summary>
  /// Clears the current context, restoring the previous context and any async-local
  /// <see cref="TimeWarp.Terminal.Terminal.FormatProvider"/> override. The process-global
  /// <see cref="TimeWarp.Terminal.Terminal.Instance"/> is never touched — once the context
  /// is cleared, resolution simply falls back to it.
  /// </summary>
  public static void ClearCurrent()
  {
    ContextSnapshot? contextSnapshot = SnapshotHeadAsyncLocal.Value;
    if (contextSnapshot is null)
    {
      ContextAsyncLocal.Value = null;
      return;
    }

    ContextAsyncLocal.Value = contextSnapshot.PreviousContext;
    TimeWarp.Terminal.Terminal.RestoreFormatProviderOverride
    (
      contextSnapshot.HasFormatProviderOverride,
      contextSnapshot.PreviousFormatProvider
    );
    SnapshotHeadAsyncLocal.Value = contextSnapshot.Parent;
  }

  /// <summary>
  /// Creates a scoped test terminal context that is restored on dispose.
  /// </summary>
  /// <param name="terminal">The terminal to set for the scope.</param>
  /// <returns>An <see cref="IDisposable"/> scope that restores the previous context.</returns>
  public static IDisposable Use([TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")] TestTerminal terminal)
  {
    SetCurrent(terminal);
    return new Scope();
  }

  /// <summary>
  /// Gets the <see cref="TestTerminal"/> for the current context, or throws if not set.
  /// </summary>
  /// <returns>The current <see cref="TestTerminal"/>.</returns>
  /// <exception cref="InvalidOperationException">Thrown when no test terminal is set.</exception>
  [TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")]
  public static TestTerminal Terminal
    => ContextAsyncLocal.Value ?? throw new InvalidOperationException("No TestTerminal set in current context. Call TestTerminalContext.SetCurrent or TestTerminalContext.Use first.");

  private sealed class Scope : IDisposable
  {
    private bool Disposed;

    public void Dispose()
    {
      if (Disposed)
      {
        return;
      }

      ClearCurrent();
      Disposed = true;
    }
  }

  /// <summary>
  /// Resolves a terminal using the standard resolution order:
  /// TestTerminalContext.Current → provided terminal → fallback.
  /// </summary>
  /// <param name="terminal">The terminal to use if no context is set.</param>
  /// <param name="fallback">The fallback terminal if both context and terminal are null.</param>
  /// <returns>The resolved terminal.</returns>
  public static ITerminal Resolve(ITerminal? terminal, [TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")] ITerminal fallback)
    => Current ?? terminal ?? fallback;

  /// <summary>
  /// Resolves a terminal using the standard resolution order with TimeWarpTerminal.Default as fallback:
  /// TestTerminalContext.Current → provided terminal → TimeWarpTerminal.Default.
  /// </summary>
  /// <param name="terminal">The terminal to use if no context is set.</param>
  /// <returns>The resolved terminal.</returns>
  public static ITerminal Resolve(ITerminal? terminal)
    => Current ?? terminal ?? TimeWarpTerminal.Default;
}
#endregion
