#!/usr/bin/env -S dotnet --
#:property DefineConstants=JARIBU_MULTI
#:include ../*.cs

#region Purpose
// Run all top-level test files through their Jaribu module initializers.
#endregion

return await RunAllTests();
