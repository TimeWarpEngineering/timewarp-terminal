#!/usr/bin/env -S dotnet --
#:property DefineConstants=JARIBU_MULTI
#:property AssemblyName=TimeWarp.Terminal.Tests
#:package TimeWarp.Amuru
#:package TimeWarp.Amuru.Tools
#:project $(SourceDirectory)timewarp-terminal-layout/timewarp-terminal-layout.csproj
#:include ../*.cs

#region Purpose
// Run all top-level test files through their Jaribu module initializers.
#endregion

return await RunAllTests();
