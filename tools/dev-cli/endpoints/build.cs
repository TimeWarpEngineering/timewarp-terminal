#region Purpose
// Development CLI for TimeWarp.Terminal repository operations
#endregion

namespace DevCli;

[NuruRoute("build", Description = "Build all TimeWarp.Terminal projects")]
public sealed class BuildCommand : ICommand<Unit>
{
  public sealed class Handler : IRequestHandler<BuildCommand, Unit>
  {
    private readonly ITerminal Terminal;

    public Handler(ITerminal terminal)
    {
      Terminal = terminal;
    }

    public async ValueTask<Unit> Handle(BuildCommand command, CancellationToken cancellationToken)
    {
      string repoRoot = Repository.FindRoot();

      Terminal.WriteLine("Building solution...");

      int exitCode = await DotNet.Build(Path.Combine(repoRoot, "timewarp-terminal.slnx"))
        .WithConfiguration("Release")
        .WithWorkingDirectory(repoRoot)
        .RunAsync(cancellationToken);

      if (exitCode != 0)
      {
        throw new InvalidOperationException("Build failed!");
      }

      Terminal.WriteLine("\n✓ Build completed successfully");
      return Unit.Value;
    }
  }
}
