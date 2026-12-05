#region Purpose
// Git and Actions steps the release pipeline uses to pin the tag and fetch Packages-*.
#endregion

#region Design
// Same Handler as workflow.cs. Tag pin, ancestor-of-master, locate-run, and
// artifact download stay here with the outcome types they return.
#endregion

namespace DevCli;

public sealed partial class WorkflowCommand
{
  internal sealed partial class Handler
  {
    private static async Task<TagPinOutcome> CheckTagPinAsync(string version)
    {
      string tag = $"v{version}";

      CommandOutput verifyCommandOutput = await Shell.Builder("git")
        .WithArguments("rev-parse", "-q", "--verify", $"refs/tags/{tag}")
        .WithNoValidation()
        .CaptureAsync(CancellationToken.None);

      if (verifyCommandOutput.ExitCode != 0)
      {
        if (!string.IsNullOrWhiteSpace(verifyCommandOutput.Stderr))
        {
          return new TagPinOutcome(TagPinStatus.GitError, null, null, verifyCommandOutput.Stderr.Trim());
        }

        return new TagPinOutcome(TagPinStatus.NoTag, null, null, null);
      }

      CommandOutput tagCommitCommandOutput = await Shell.Builder("git")
        .WithArguments("rev-parse", $"{tag}^{{commit}}")
        .WithNoValidation()
        .CaptureAsync(CancellationToken.None);

      if (tagCommitCommandOutput.ExitCode != 0)
      {
        return new TagPinOutcome(TagPinStatus.GitError, null, null, tagCommitCommandOutput.Stderr.Trim());
      }

      CommandOutput headCommandOutput = await Shell.Builder("git")
        .WithArguments("rev-parse", "HEAD")
        .WithNoValidation()
        .CaptureAsync(CancellationToken.None);

      if (headCommandOutput.ExitCode != 0)
      {
        return new TagPinOutcome(TagPinStatus.GitError, null, null, headCommandOutput.Stderr.Trim());
      }

      string tagCommit = tagCommitCommandOutput.Stdout.Trim();
      string headCommit = headCommandOutput.Stdout.Trim();

      return string.Equals(tagCommit, headCommit, StringComparison.Ordinal)
        ? new TagPinOutcome(TagPinStatus.Match, tagCommit, headCommit, null)
        : new TagPinOutcome(TagPinStatus.Mismatch, tagCommit, headCommit, null);
    }

    private async Task<AncestorCheckOutcome> CheckHeadAncestorOfMasterAsync()
    {
      string masterRef = "origin/master";

      CommandOutput verifyCommandOutput = await Shell.Builder("git")
        .WithArguments("rev-parse", "--verify", "origin/master")
        .WithNoValidation()
        .CaptureAsync(CancellationToken.None);

      if (verifyCommandOutput.ExitCode != 0)
      {
        masterRef = "master";

        CommandOutput fallbackVerifyCommandOutput = await Shell.Builder("git")
          .WithArguments("rev-parse", "--verify", "master")
          .WithNoValidation()
          .CaptureAsync(CancellationToken.None);

        if (fallbackVerifyCommandOutput.ExitCode != 0)
        {
          return new AncestorCheckOutcome(AncestorCheckStatus.MasterUnresolvable, null);
        }

        Terminal.WriteLine("origin/master not found; using local master.");
      }

      CommandOutput ancestorCommandOutput = await Shell.Builder("git")
        .WithArguments("merge-base", "--is-ancestor", "HEAD", masterRef)
        .WithNoValidation()
        .CaptureAsync(CancellationToken.None);

      if (ancestorCommandOutput.ExitCode == 0)
      {
        return new AncestorCheckOutcome(AncestorCheckStatus.Ancestor, null);
      }

      if (ancestorCommandOutput.ExitCode == 1)
      {
        return new AncestorCheckOutcome(AncestorCheckStatus.NotAncestor, null);
      }

      return new AncestorCheckOutcome(AncestorCheckStatus.GitError, ancestorCommandOutput.Stderr.Trim());
    }

    private static async Task<LocateRunOutcome> LocateCiRunAsync()
    {
      CommandOutput headCommandOutput = await Shell.Builder("git")
        .WithArguments("rev-parse", "HEAD")
        .WithNoValidation()
        .CaptureAsync(CancellationToken.None);

      if (headCommandOutput.ExitCode != 0)
      {
        throw new InvalidOperationException($"Could not determine HEAD commit: {headCommandOutput.Stderr.Trim()}");
      }

      string headSha = headCommandOutput.Stdout.Trim();

      CommandOutput runListCommandOutput;
      try
      {
        runListCommandOutput = await Gh.Run().List()
          .WithWorkflow("workflow.yml")
          .WithCommit(headSha)
          .WithStatus("success")
          .WithJson("databaseId", "event", "headSha", "createdAt")
          .WithNoValidation()
          .CaptureAsync(CancellationToken.None);
      }
      catch (System.ComponentModel.Win32Exception)
      {
        return new LocateRunOutcome(LocateRunStatus.GhUnavailable, headSha, [], null);
      }

      if (runListCommandOutput.ExitCode != 0)
      {
        return new LocateRunOutcome(LocateRunStatus.GhFailed, headSha, [], runListCommandOutput.Stderr.Trim());
      }

      List<CiRunSummary>? runs = JsonSerializer.Deserialize(runListCommandOutput.Stdout, DevCliJsonContext.Default.ListCiRunSummary);
      IReadOnlyList<CiRunSummary> candidateRuns = CiRunPromotion.OrderCandidateRuns(runs ?? [], headSha);

      return candidateRuns.Count == 0
        ? new LocateRunOutcome(LocateRunStatus.NoMatchingRun, headSha, [], null)
        : new LocateRunOutcome(LocateRunStatus.Found, headSha, candidateRuns, null);
    }

    private async Task<DownloadArtifactOutcome> DownloadPackagesArtifactAsync(string repoRoot, IReadOnlyList<CiRunSummary> candidateRuns)
    {
      string artifactsDir = Path.Combine(repoRoot, ArtifactsSubPath);
      List<ExpiredArtifactEncounter> expiredEncounters = [];

      foreach (CiRunSummary ciRunSummary in candidateRuns)
      {
        CommandOutput artifactsCommandOutput = await Gh.Api($"repos/{{owner}}/{{repo}}/actions/runs/{ciRunSummary.DatabaseId}/artifacts")
          .WithNoValidation()
          .CaptureAsync(CancellationToken.None);

        if (artifactsCommandOutput.ExitCode != 0)
        {
          throw new InvalidOperationException($"Failed to list artifacts for run {ciRunSummary.DatabaseId}: {artifactsCommandOutput.Stderr.Trim()}");
        }

        RunArtifactListResponse? runArtifactListResponse = JsonSerializer.Deserialize(artifactsCommandOutput.Stdout, DevCliJsonContext.Default.RunArtifactListResponse);
        PackagesArtifactOutcome packagesArtifactOutcome = CiRunPromotion.SelectPackagesArtifact(runArtifactListResponse?.Artifacts ?? []);

        if (packagesArtifactOutcome.PackagesArtifactStatus == PackagesArtifactStatus.Expired)
        {
          expiredEncounters.Add(new ExpiredArtifactEncounter(ciRunSummary.DatabaseId, ciRunSummary.Event, packagesArtifactOutcome.ExpiredNames));
          continue;
        }

        if (packagesArtifactOutcome.PackagesArtifactStatus == PackagesArtifactStatus.NoneMatching)
        {
          continue;
        }

        RunArtifact runArtifact = packagesArtifactOutcome.RunArtifact!;

        if (Directory.Exists(artifactsDir))
        {
          Directory.Delete(artifactsDir, recursive: true);
        }

        Directory.CreateDirectory(artifactsDir);

        Terminal.WriteLine($"Downloading artifact '{runArtifact.Name}' from run {ciRunSummary.DatabaseId} ({ciRunSummary.Event})...");

        int exitCode = await Gh.Run().Download(ciRunSummary.DatabaseId.ToString(System.Globalization.CultureInfo.InvariantCulture))
          .WithName(runArtifact.Name)
          .WithDirectory(artifactsDir)
          .WithWorkingDirectory(repoRoot)
          .WithNoValidation()
          .RunAsync();

        if (exitCode != 0)
        {
          throw new InvalidOperationException($"Failed to download artifact '{runArtifact.Name}' from run {ciRunSummary.DatabaseId}!");
        }

        return new DownloadArtifactOutcome(DownloadArtifactStatus.Downloaded, ciRunSummary, runArtifact.Name, expiredEncounters);
      }

      return new DownloadArtifactOutcome(DownloadArtifactStatus.Exhausted, null, null, expiredEncounters);
    }

    private sealed record ReleasePackage(string PackageId, string Version)
    {
      public string FileName => $"{PackageId}.{Version}.nupkg";

      public string SymbolFileName => $"{PackageId}.{Version}.snupkg";
    }

    private enum AncestorCheckStatus
    {
      Ancestor,
      NotAncestor,
      MasterUnresolvable,
      GitError
    }

    private sealed record AncestorCheckOutcome(AncestorCheckStatus AncestorCheckStatus, string? Detail);

    private enum TagPinStatus
    {
      NoTag,
      Match,
      Mismatch,
      GitError
    }

    private sealed record TagPinOutcome(TagPinStatus TagPinStatus, string? TagCommit, string? HeadCommit, string? Detail);

    private enum LocateRunStatus
    {
      Found,
      GhUnavailable,
      GhFailed,
      NoMatchingRun
    }

    private sealed record LocateRunOutcome(LocateRunStatus LocateRunStatus, string HeadSha, IReadOnlyList<CiRunSummary> CandidateRuns, string? Detail);

    private enum DownloadArtifactStatus
    {
      Downloaded,
      Exhausted
    }

    private sealed record DownloadArtifactOutcome(DownloadArtifactStatus DownloadArtifactStatus, CiRunSummary? CiRunSummary, string? ArtifactName, IReadOnlyList<ExpiredArtifactEncounter> ExpiredEncounters);

    private sealed record ExpiredArtifactEncounter(long RunId, string Event, IReadOnlyList<string> ArtifactNames);
  }
}
