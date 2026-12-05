#!/usr/bin/env -S dotnet --
#:package TimeWarp.Amuru
#:package TimeWarp.Amuru.Tools
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Design
// Member documentation stays attached to its member inside this region.
#region Purpose
// ContinuousIntegrationBuild is a Release CI gate, not a flag dev workflow passes.
#endregion

#region Design
// The property lives in source/Directory.Build.props. These cases evaluate it
// with dotnet msbuild -getProperty so a local Release build stays unset and a
// GITHUB_ACTIONS or CI Release build is true. Debug stays unset so the
// workflow sample and test steps do not take CI path maps.
#endregion

using TimeWarp.Amuru;

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.Build
{

  [TestTag("Build")]
  public class ContinuousIntegrationBuildGateTests
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<ContinuousIntegrationBuildGateTests>();

    public static async Task Should_leave_the_property_unset_for_a_local_Release_build()
    {
      await AssertProjectsAsync("Release", gitHubActions: "false", ci: "false", expectTrue: false);
    }

    public static async Task Should_set_the_property_when_GITHUB_ACTIONS_is_true()
    {
      await AssertProjectsAsync("Release", gitHubActions: "true", ci: "false", expectTrue: true);
    }

    public static async Task Should_set_the_property_when_CI_is_true()
    {
      await AssertProjectsAsync("Release", gitHubActions: "false", ci: "true", expectTrue: true);
    }

    public static async Task Should_leave_the_property_unset_for_a_Debug_build_in_CI()
    {
      await AssertProjectsAsync("Debug", gitHubActions: "true", ci: "true", expectTrue: false);
    }

    public static async Task Should_not_pass_the_property_from_dev_workflow()
    {
      string workflow = await File.ReadAllTextAsync(Path.Combine(FindRepoRoot(), "tools", "dev-cli", "endpoints", "workflow.cs"));
      workflow.ShouldNotContain("WithProperty(\"ContinuousIntegrationBuild\"");
      workflow.ShouldNotContain("-p:ContinuousIntegrationBuild");
    }

    private static async Task AssertProjectsAsync(string configuration, string gitHubActions, string ci, bool expectTrue)
    {
      string repoRoot = FindRepoRoot();
      string[] projects =
      [
        Path.Combine(repoRoot, "source", "timewarp-terminal", "timewarp-terminal.csproj"),
        Path.Combine(repoRoot, "source", "timewarp-terminal-layout", "timewarp-terminal-layout.csproj")
      ];

      foreach (string project in projects)
      {
        string value = await EvaluateAsync(repoRoot, project, configuration, gitHubActions, ci);
        if (expectTrue)
        {
          value.ShouldBe("true", $"{Path.GetFileName(project)} Configuration={configuration} GITHUB_ACTIONS={gitHubActions} CI={ci}");
        }
        else
        {
          (value is "" or "false").ShouldBeTrue(
            $"{Path.GetFileName(project)} Configuration={configuration} GITHUB_ACTIONS={gitHubActions} CI={ci} evaluated to '{value}'");
        }
      }
    }

    private static async Task<string> EvaluateAsync(
      string repoRoot,
      string project,
      string configuration,
      string gitHubActions,
      string ci)
    {
      CommandOutput commandOutput = await DotNet.MsBuild(project)
        .WithGetProperty("ContinuousIntegrationBuild")
        .WithNoLogo()
        .WithProperty("Configuration", configuration)
        .WithEnvironmentVariable("GITHUB_ACTIONS", gitHubActions)
        .WithEnvironmentVariable("CI", ci)
        .WithWorkingDirectory(repoRoot)
        .WithNoValidation()
        .CaptureAsync();

      commandOutput.ExitCode.ShouldBe(0, commandOutput.Combined);
      return commandOutput.Stdout.Trim();
    }

    private static string FindRepoRoot([CallerFilePath] string sourceFile = "")
    {
      DirectoryInfo? directoryInfo = new FileInfo(sourceFile).Directory;
      while (directoryInfo is not null)
      {
        if (File.Exists(Path.Combine(directoryInfo.FullName, "timewarp-terminal.slnx")))
        {
          return directoryInfo.FullName;
        }

        directoryInfo = directoryInfo.Parent;
      }

      throw new InvalidOperationException("Could not find timewarp-terminal.slnx");
    }
  }

}
#endregion
