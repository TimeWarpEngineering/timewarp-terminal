#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Design
// Member documentation stays attached to its member inside this region.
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

    // ========== WindowHeight Tests ==========

    public static async Task Should_get_and_set_window_height()
    {
      // Arrange
      using TestTerminal testTerminal = new();

      // Act
      testTerminal.WindowHeight = 40;

      // Assert
      testTerminal.WindowHeight.ShouldBe(40);

      await Task.CompletedTask;
    }

    public static async Task Should_default_window_height_to_24()
    {
      // Arrange & Act
      using TestTerminal testTerminal = new();

      // Assert
      testTerminal.WindowHeight.ShouldBe(24);

      await Task.CompletedTask;
    }

    // ========== BufferWidth Tests ==========

    public static async Task Should_get_and_set_buffer_width()
    {
      // Arrange
      using TestTerminal testTerminal = new();

      // Act
      testTerminal.BufferWidth = 120;

      // Assert
      testTerminal.BufferWidth.ShouldBe(120);

      await Task.CompletedTask;
    }

    public static async Task Should_default_buffer_width_to_80()
    {
      // Arrange & Act
      using TestTerminal testTerminal = new();

      // Assert
      testTerminal.BufferWidth.ShouldBe(80);

      await Task.CompletedTask;
    }

    // ========== BufferHeight Tests ==========

    public static async Task Should_get_and_set_buffer_height()
    {
      // Arrange
      using TestTerminal testTerminal = new();

      // Act
      testTerminal.BufferHeight = 500;

      // Assert
      testTerminal.BufferHeight.ShouldBe(500);

      await Task.CompletedTask;
    }

    public static async Task Should_default_buffer_height_to_300()
    {
      // Arrange & Act
      using TestTerminal testTerminal = new();

      // Assert
      testTerminal.BufferHeight.ShouldBe(300);

      await Task.CompletedTask;
    }

    // ========== WindowWidth Tests ==========

    public static async Task Should_get_and_set_window_width()
    {
      // Arrange
      using TestTerminal testTerminal = new();

      // Act
      testTerminal.WindowWidth = 100;

      // Assert
      testTerminal.WindowWidth.ShouldBe(100);

      await Task.CompletedTask;
    }

    public static async Task Should_default_window_width_to_80()
    {
      // Arrange & Act
      using TestTerminal testTerminal = new();

      // Assert
      testTerminal.WindowWidth.ShouldBe(80);

      await Task.CompletedTask;
    }

    // ========== ITerminal Getter Tests ==========

    public static async Task Should_expose_geometry_via_iterminal_getters()
    {
      // Arrange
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

      // Act & Assert
      iterminal.WindowWidth.ShouldBe(100);
      iterminal.WindowHeight.ShouldBe(30);
      iterminal.BufferWidth.ShouldBe(120);
      iterminal.BufferHeight.ShouldBe(400);

      await Task.CompletedTask;
    }
  }

} // namespace TimeWarp.Terminal.Tests.Core.TerminalWindowBufferGeometry
#endregion
