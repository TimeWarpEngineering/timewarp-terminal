#!/usr/bin/env -S dotnet --

#region Purpose
// Development CLI for TimeWarp.Terminal repository operations
#endregion
#region Design
// UseTelemetry is on so a CI job or a ganda walk that shells out to dev
// exports one command span per route, including the DevCli routes. The OTLP
// endpoint stays unset here: a non-literal OtlpEndpoint is ignored, and an
// unset OTEL_EXPORTER_OTLP_ENDPOINT exports nothing. ServiceName is the
// literal timewarp-terminal-dev. OTEL_SERVICE_NAME overrides it. This repo has
// no ActivitySource of its own, so none is registered. IncomingTraceContext
// restores TRACEPARENT before RunAsync because TelemetryBehavior parents its
// span to Activity.Current. See tools/dev-cli/telemetry.md.
#endregion

NuruApp nuruApp = NuruApp.CreateBuilder()
  .WithDescription("Development CLI for timewarp-terminal")
  .UseTelemetry(nuruTelemetryOptions => nuruTelemetryOptions.ServiceName = "timewarp-terminal-dev")
  .ConfigureServices(serviceCollection =>
  {
    serviceCollection.AddSingleton<IRepoCleanService, RepoCleanService>();
    serviceCollection.AddSingleton<NuGetVersionService>();
    serviceCollection.AddSingleton<IRepoConfigService, RepoConfigService>();
    serviceCollection.AddSingleton<IPackableProjectService, PackableProjectService>();
  })
  .DiscoverEndpoints()
  .Build();

using IDisposable? disposable = IncomingTraceContext.Restore();
return await nuruApp.RunAsync(args);
