#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Purpose
// Demonstrates the Table widget for rendering columnar data.
#endregion

#region Design
// Example 13 uses column roles. At narrow widths the table drops Owner first,
// then wraps the text while keeping the ID intact as long as space permits.
#endregion

using TimeWarp.Terminal;

TimeWarpTerminal timeWarpTerminal = new();

timeWarpTerminal
  .WriteLine("Table Widget Demo")
  .WriteLine("==================\n");

timeWarpTerminal
  .WriteLine("1. Basic Table")
  .WriteLine("--------------")
  .WriteTable(tableBuilder => tableBuilder
    .AddColumn("Name")
    .AddColumn("Value")
    .AddRow("Host", "localhost")
    .AddRow("Port", "8080")
    .AddRow("Protocol", "HTTP/2"))
  .WriteLine();

timeWarpTerminal
  .WriteLine("2. Table with Column Alignment")
  .WriteLine("-------------------------------")
  .WriteTable(tableBuilder => tableBuilder
    .AddColumn("Package")
    .AddColumn("Downloads", Alignment.Right)
    .AddColumn("Version", Alignment.Center)
    .AddRow("Ardalis.GuardClauses", "12,543,210", "5.0.0")
    .AddRow("Ardalis.Result", "8,234,567", "10.0.0")
    .AddRow("TimeWarp.Terminal", "42,000", "1.0.0"))
  .WriteLine();

timeWarpTerminal
  .WriteLine("3. Table with Styled Content")
  .WriteLine("----------------------------")
  .WriteTable(tableBuilder => tableBuilder
    .AddColumn("Test")
    .AddColumn("Status")
    .AddRow("Unit Tests", "PASSED".Green())
    .AddRow("Integration Tests", "PASSED".Green())
    .AddRow("E2E Tests", "FAILED".Red()))
  .WriteLine();

timeWarpTerminal
  .WriteLine("4. Border Styles")
  .WriteLine("----------------");

string[] borderNames = ["Square", "Rounded", "Double", "Heavy", "None"];
BorderStyle[] borderStyles = [BorderStyle.Square, BorderStyle.Rounded, BorderStyle.Doubled, BorderStyle.Heavy, BorderStyle.None];

for (int i = 0; i < borderStyles.Length; i++)
{
  timeWarpTerminal
    .WriteLine($"\n{borderNames[i]} Border:")
    .WriteTable(tableBuilder => tableBuilder
      .AddColumn("A")
      .AddColumn("B")
      .AddRow("1", "2")
      .Border(borderStyles[i]));
}

timeWarpTerminal.WriteLine();

timeWarpTerminal
  .WriteLine("5. Colored Border")
  .WriteLine("-----------------")
  .WriteTable(tableBuilder => tableBuilder
    .AddColumn("Project")
    .AddColumn("Status")
    .AddRow("Backend", "Running")
    .AddRow("Frontend", "Building")
    .BorderColor(AnsiColors.Cyan)
    .Border(BorderStyle.Rounded))
  .WriteLine();

timeWarpTerminal
  .WriteLine("6. Headerless Table")
  .WriteLine("-------------------")
  .WriteTable(tableBuilder => tableBuilder
    .AddColumn("Key")
    .AddColumn("Value")
    .AddRow("API_KEY", "sk-abc123...")
    .AddRow("DB_HOST", "database.example.com")
    .AddRow("CACHE_TTL", "3600")
    .HideHeaders())
  .WriteLine();

timeWarpTerminal
  .WriteLine("7. Table with Row Separators")
  .WriteLine("----------------------------")
  .WriteTable(tableBuilder => tableBuilder
    .AddColumn("Time")
    .AddColumn("Event")
    .AddRow("09:00", "Meeting started")
    .AddRow("10:30", "Coffee break")
    .AddRow("11:00", "Presentation")
    .ShowRowSeparators())
  .WriteLine();

timeWarpTerminal
  .WriteLine("8. Growing Column (fills terminal width)")
  .WriteLine("-----------------------------------------")
  .WriteTable(tableBuilder => tableBuilder
    .AddColumn("Name")
    .AddColumn(new TableColumn("Description") { ColumnRole = ColumnRole.Text })
    .AddRow("table", "Renders columnar data")
    .AddRow("panel", "Renders bordered boxes")
    .AddRow("rule", "Renders horizontal dividers")
    .Border(BorderStyle.Rounded))
  .WriteLine();

timeWarpTerminal
  .WriteLine("9. Fluent Builder Pattern")
  .WriteLine("-------------------------")
  .WriteTable(tableBuilder => tableBuilder
    .AddColumns("Method", "Endpoint", "Status")
    .AddRow("GET", "/api/users", "200")
    .AddRow("POST", "/api/orders", "201")
    .AddRow("DELETE", "/api/items/42", "404")
    .Border(BorderStyle.Rounded))
  .WriteLine();

timeWarpTerminal
  .WriteLine("10. Shrink to Fit Terminal Width (default)")
  .WriteLine("-------------------------------------------")
  .WriteTable(tableBuilder => tableBuilder
    .AddColumn("Repository")
    .AddColumn(new TableColumn("Worktree Path") { TruncateMode = TruncateMode.Start })
    .AddColumn("Branch")
    .AddRow("timewarp-terminal", "/home/user/worktrees/github.com/TimeWarpEngineering/timewarp-terminal/feature-branch-name", "feature-xyz")
    .AddRow("timewarp-state", "/home/user/worktrees/github.com/TimeWarpEngineering/timewarp-state/main", "main")
    .Border(BorderStyle.Rounded))
  .WriteLine()
  .WriteLine("Note: Path column uses TruncateMode.Start to show the end of paths.")
  .WriteLine();

string longText = "This-is-a-very-long-text-that-will-be-truncated-differently";

timeWarpTerminal
  .WriteLine("11. TruncateMode Options")
  .WriteLine("------------------------")
  .WriteTable(tableBuilder => tableBuilder
    .AddColumn(new TableColumn("Mode") { MaxWidth = 8 })
    .AddColumn(new TableColumn("End (default)") { MaxWidth = 25, TruncateMode = TruncateMode.End })
    .AddColumn(new TableColumn("Start") { MaxWidth = 25, TruncateMode = TruncateMode.Start })
    .AddColumn(new TableColumn("Middle") { MaxWidth = 25, TruncateMode = TruncateMode.Middle })
    .AddRow("Result", longText, longText, longText)
    .Border(BorderStyle.Rounded))
  .WriteLine()
  .WriteLine("TruncateMode.End:    'long text…'  - Shows beginning (default)")
  .WriteLine("TruncateMode.Start:  '…long text'  - Shows end (good for paths)")
  .WriteLine("TruncateMode.Middle: 'long…text'   - Shows both ends")
  .WriteLine();

timeWarpTerminal
  .WriteLine("12. Fluent Chaining")
  .WriteLine("-------------------")
  .WriteRule("Build Output")
  .WriteTable(tableBuilder => tableBuilder
    .AddColumn("Test")
    .AddColumn("Status")
    .AddRow("Unit", "PASSED".Green())
    .AddRow("Integration", "PASSED".Green())
    .AddRow("E2E", "FAILED".Red()))
  .WriteRule()
  .WriteLine("Done!")
  .WriteLine();

timeWarpTerminal
  .WriteLine("13. Column roles")
  .WriteLine("----------------")
  .WriteLine("Narrow the terminal and rerun to see Owner drop and Description wrap.")
  .WriteTable(tableBuilder => tableBuilder
    .AddKeyColumn("ID")
    .AddContentColumn("Status")
    .AddTextColumn("Description")
    .AddOptionalColumn("Owner", ColumnDrop.First)
    .AddRow("10001", "In review".Yellow(), "Check the deployment plan for the next release", "Sam")
    .AddRow("10002", "Done".Green(), "Update the installation guide", "Alex")
    .Border(BorderStyle.Rounded))
  .WriteLine()
  .WriteLine("Demo complete!");
