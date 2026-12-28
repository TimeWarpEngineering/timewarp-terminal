#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Purpose
// Test window and buffer geometry properties on ITerminal
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.Core.TerminalWindowBufferGeometry
{
  [TestTag("Terminal")]
  public class TerminalWindowBufferGeometryTests
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<TerminalWindowBufferGeometryTests>();

    [UnsafeAccessor(UnsafeAccessorKind.StaticMethod, Name = "OrDefault")]
    private static extern int OrDefault(TimeWarpTerminal timeWarpTerminal, int size, int fallback);

    public static async Task Should_replace_only_nonpositive_window_dimensions()
    {
      TimeWarpTerminal timeWarpTerminal = TimeWarpTerminal.Default;
      foreach (int fallback in new[] { 80, 24 })
      {
        OrDefault(timeWarpTerminal, -1, fallback).ShouldBe(fallback);
        OrDefault(timeWarpTerminal, 0, fallback).ShouldBe(fallback);
        OrDefault(timeWarpTerminal, 1, fallback).ShouldBe(1);
        OrDefault(timeWarpTerminal, 120, fallback).ShouldBe(120);
      }

      timeWarpTerminal.WindowWidth.ShouldBeGreaterThan(0);
      timeWarpTerminal.WindowHeight.ShouldBeGreaterThan(0);

      await Task.CompletedTask;
    }

    public static async Task Should_get_and_set_window_height()
    {
      using TestTerminal testTerminal = new();

      testTerminal.WindowHeight = 40;

      testTerminal.WindowHeight.ShouldBe(40);

      await Task.CompletedTask;
    }

    public static async Task Should_default_window_height_to_24()
    {
      using TestTerminal testTerminal = new();

      testTerminal.WindowHeight.ShouldBe(24);

      await Task.CompletedTask;
    }

    public static async Task Should_get_and_set_buffer_width()
    {
      using TestTerminal testTerminal = new();

      testTerminal.BufferWidth = 120;

      testTerminal.BufferWidth.ShouldBe(120);

      await Task.CompletedTask;
    }

    public static async Task Should_default_buffer_width_to_80()
    {
      using TestTerminal testTerminal = new();

      testTerminal.BufferWidth.ShouldBe(80);

      await Task.CompletedTask;
    }

    public static async Task Should_get_and_set_buffer_height()
    {
      using TestTerminal testTerminal = new();

      testTerminal.BufferHeight = 500;

      testTerminal.BufferHeight.ShouldBe(500);

      await Task.CompletedTask;
    }

    public static async Task Should_default_buffer_height_to_300()
    {
      using TestTerminal testTerminal = new();

      testTerminal.BufferHeight.ShouldBe(300);

      await Task.CompletedTask;
    }

    public static async Task Should_get_and_set_window_width()
    {
      using TestTerminal testTerminal = new();

      testTerminal.WindowWidth = 100;

      testTerminal.WindowWidth.ShouldBe(100);

      await Task.CompletedTask;
    }

    public static async Task Should_default_window_width_to_80()
    {
      using TestTerminal testTerminal = new();

      testTerminal.WindowWidth.ShouldBe(80);

      await Task.CompletedTask;
    }

    public static async Task Should_expose_geometry_via_iterminal_getters()
    {
      using TestTerminal testTerminal = new()
      {
        WindowWidth = 100,
        WindowHeight = 30,
        BufferWidth = 120,
        BufferHeight = 400
      };
#pragma warning disable CA1859 // Intentionally testing ITerminal interface access
      ITerminal iterminal = testTerminal;
#pragma warning restore CA1859

      iterminal.WindowWidth.ShouldBe(100);
      iterminal.WindowHeight.ShouldBe(30);
      iterminal.BufferWidth.ShouldBe(120);
      iterminal.BufferHeight.ShouldBe(400);

      await Task.CompletedTask;
    }
  }
}
