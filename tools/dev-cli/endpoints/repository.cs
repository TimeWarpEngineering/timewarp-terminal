#region Purpose
// Resolve the worktree containing the caller, including invocations from subdirectories.
#endregion

namespace DevCli;

internal static class Repository
{
  internal static string FindRoot() =>
    Git.FindRoot() ?? throw new InvalidOperationException("Could not find git repository root");
}
