#region Purpose
// Development CLI for TimeWarp.Terminal repository operations
#endregion

#region Design
// Samples run with working directory samples/ so relative paths in the runfiles resolve.
#endregion

namespace DevCli;

[NuruRoute("verify-samples", Description = "Run all C# samples and fail if none are found or any exits non-zero")]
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
      string repoRoot = Repository.FindRoot();

      string samplesDir = Path.Combine(repoRoot, "samples");
      if (!Directory.Exists(samplesDir))
      {
        throw new DirectoryNotFoundException($"Samples directory not found: {samplesDir}");
      }

      string[] sampleFiles = Directory.GetFiles(samplesDir, "*.cs", SearchOption.TopDirectoryOnly);

      if (sampleFiles.Length == 0)
      {
        throw new InvalidOperationException($"No .cs sample files found in {samplesDir}");
      }

      Array.Sort(sampleFiles, StringComparer.Ordinal);
      Terminal.WriteLine($"Found {sampleFiles.Length} sample file(s)");

      foreach (string sampleFile in sampleFiles)
      {
        cancellationToken.ThrowIfCancellationRequested();
        string fileName = Path.GetFileName(sampleFile);
        Terminal.WriteLine($"\n  Verifying {fileName}...");

        int exitCode = await DotNet.Run()
          .WithTarget(RunTarget.File(sampleFile))
          .WithWorkingDirectory(samplesDir)
          .RunAsync(cancellationToken);

        if (exitCode != 0)
        {
          throw new InvalidOperationException($"Sample verification failed: {fileName} (exit code: {exitCode})");
        }

        Terminal.WriteLine($"    ✓ {fileName} verified");
      }

      Terminal.WriteLine($"\n✓ All {sampleFiles.Length} sample(s) verified successfully");
      return Unit.Value;
    }
  }
}
