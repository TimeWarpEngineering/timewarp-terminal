#region Purpose
// Development CLI for TimeWarp.Terminal repository operations
#endregion

#region Design
// Samples run with working directory samples/ so relative paths in the runfiles resolve.
#endregion

namespace DevCli;

[NuruRoute("verify-samples", Description = "Verify sample compilation")]
public sealed class VerifySamplesCommand : ICommand<Unit>
{
  public sealed class Handler : IRequestHandler<VerifySamplesCommand, Unit>
  {
    private readonly ITerminal Terminal;

    public Handler(ITerminal terminal)
    {
      Terminal = terminal;
    }

    public async ValueTask<Unit> Handle(VerifySamplesCommand command, CancellationToken cancellationToken)
    {
      string repoRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));
      if (!File.Exists(Path.Combine(repoRoot, "timewarp-terminal.slnx")))
      {
        repoRoot = Path.GetFullPath(Directory.GetCurrentDirectory());
      }

      string samplesDir = Path.Combine(repoRoot, "samples");
      if (!Directory.Exists(samplesDir))
      {
        Terminal.WriteLine("No samples directory found - skipping");
        return Unit.Value;
      }

      string[] sampleFiles = Directory.GetFiles(samplesDir, "*.cs", SearchOption.TopDirectoryOnly);

      if (sampleFiles.Length == 0)
      {
        Terminal.WriteLine("No sample files found");
        return Unit.Value;
      }

      Terminal.WriteLine($"Found {sampleFiles.Length} sample file(s)");

      foreach (string sampleFile in sampleFiles)
      {
        string fileName = Path.GetFileName(sampleFile);
        Terminal.WriteLine($"\n  Verifying {fileName}...");

        int exitCode = await DotNet.Run()
          .WithFile(sampleFile)
          .WithArguments("--help")
          .WithWorkingDirectory(samplesDir)
          .RunAsync();

        if (exitCode != 0)
        {
          Terminal.WriteLine($"    ⚠ {fileName} failed verification (exit code: {exitCode})");
          Environment.Exit(1);
        }
        else
        {
          Terminal.WriteLine($"    ✓ {fileName} verified");
        }
      }

      Terminal.WriteLine($"\n✓ All {sampleFiles.Length} sample(s) verified successfully");
      return Unit.Value;
    }
  }
}
