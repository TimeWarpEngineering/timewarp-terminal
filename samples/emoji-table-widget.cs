#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Purpose
// Demonstrates emoji and wide character alignment in table, panel, and rule borders.
#endregion

#region Design
// Each section exercises one width rule in the Unicode width tables:
// - Emoji blocks (U+1F000-U+1FAFF) are width 2.
// - Emoji_Presentation=Yes symbols are width 2 without VS16.
// - Text-presentation symbols are width 2 only when followed by VS16 (U+FE0F).
// - CJK, Hiragana, Katakana, Hangul, and fullwidth forms are width 2.
// - Multi-codepoint clusters (flags, skin tones, ZWJ) count as one grapheme.
// - The final panel mixes these inside a border.
#endregion

using TimeWarp.Terminal;

TimeWarpTerminal timeWarpTerminal = new();

timeWarpTerminal
  .WriteRule("🌤️ Weather Report", style: LineStyle.Doubled)
  .WriteTable(tableBuilder => tableBuilder
    .AddColumn("Info")
    .AddColumn("Value")
    .AddRow("📍 Location", "Dallas, United States")
    .AddRow("🌡️ Temperature", "25.2°C (77.4°F)")
    .AddRow("☁️ Condition", "Overcast")
    .Border(BorderStyle.Rounded))
  .WriteLine();

timeWarpTerminal
  .WriteRule("Default Emoji Presentation")
  .WriteTable(tableBuilder => tableBuilder
    .AddColumn("Symbol")
    .AddColumn("Name")
    .AddColumn("Range")
    .AddRow("⚡ Zap", "U+26A1", "Misc Symbols")
    .AddRow("✅ Check", "U+2705", "Dingbats")
    .AddRow("❌ Cross", "U+274C", "Dingbats")
    .AddRow("⭐ Star", "U+2B50", "Misc Sym+Arrows")
    .AddRow("⬛ Black", "U+2B1B", "Misc Sym+Arrows")
    .AddRow("☔ Rain", "U+2614", "Misc Symbols")
    .AddRow("⌚ Watch", "U+231A", "Misc Technical")
    .AddRow("⏰ Alarm", "U+23F0", "Misc Technical")
    .AddRow("➕ Plus", "U+2795", "Dingbats")
    .AddRow("❗ Exclaim", "U+2757", "Dingbats")
    .Border(BorderStyle.Rounded))
  .WriteLine();

timeWarpTerminal
  .WriteRule("Text Presentation + VS16")
  .WriteTable(tableBuilder => tableBuilder
    .AddColumn("With VS16")
    .AddColumn("Name")
    .AddRow("☀️ Sun", "U+2600 + U+FE0F")
    .AddRow("♻️ Recycle", "U+267B + U+FE0F")
    .AddRow("✈️ Plane", "U+2708 + U+FE0F")
    .AddRow("▶️ Play", "U+25B6 + U+FE0F")
    .AddRow("☁️ Cloud", "U+2601 + U+FE0F")
    .Border(BorderStyle.Rounded))
  .WriteLine();

timeWarpTerminal
  .WriteRule("CJK Characters")
  .WriteTable(tableBuilder => tableBuilder
    .AddColumn("Text")
    .AddColumn("Range")
    .AddRow("漢字", "CJK Unified (U+4E00)")
    .AddRow("ひらがな", "Hiragana (U+3041)")
    .AddRow("カタカナ", "Katakana (U+30A0)")
    .AddRow("한글", "Hangul (U+AC00)")
    .Border(BorderStyle.Rounded))
  .WriteLine();

timeWarpTerminal
  .WriteRule("Fullwidth Forms")
  .WriteTable(tableBuilder => tableBuilder
    .AddColumn("Fullwidth")
    .AddColumn("Normal")
    .AddRow("ＡＢＣＤ", "ABCD")
    .AddRow("１２３４", "1234")
    .Border(BorderStyle.Rounded))
  .WriteLine();

timeWarpTerminal
  .WriteRule("Multi-Codepoint Clusters")
  .WriteTable(tableBuilder => tableBuilder
    .AddColumn("Emoji")
    .AddColumn("Type")
    .AddRow("🇺🇸 Flag", "Regional Indicators")
    .AddRow("👋🏽 Wave", "Skin Tone Modified")
    .AddRow("🌤️ Cloud", "Variation Selector")
    .Border(BorderStyle.Rounded))
  .WriteLine();

timeWarpTerminal
  .WritePanel(panelBuilder => panelBuilder
    .Header("💠 Status Dashboard")
    .Content("✅ API online  ❌ DB offline  ⏳ Cache warming  ⭐ 99.9% uptime")
    .Border(BorderStyle.Rounded))
  .WriteLine()
  .WriteLine("Demo complete!");
