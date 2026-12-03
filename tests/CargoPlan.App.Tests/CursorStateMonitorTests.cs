using System.Windows;

namespace CargoPlan.App.Tests;

/// <summary>
/// The monitor's geometry for VR edit (K15, D132), in screen pixels: the cursor over the overlay's window, and an overlay
/// the clipped cursor can't reach. Star Citizen clips the hidden cursor to its window (K15 0b: (440,0,3000,1440)).
/// </summary>
public class CursorStateMonitorTests
{
    // The overlay of the 0b measurement: 497 × 664 px at (2505, 348).
    private static readonly (int X, int Y, int Width, int Height) Overlay = (2505, 348, 497, 664);

    private static readonly Int32Rect GameWindow = new(440, 0, 2560, 1440);

    [Theory]
    [InlineData(2505, 348, true)] // top left corner is in
    [InlineData(3001, 1011, true)] // last pixel
    [InlineData(3002, 600, false)] // right and bottom edges are out, like GetWindowRect's
    [InlineData(2700, 1012, false)]
    [InlineData(2504, 600, false)]
    [InlineData(1720, 720, false)] // the game window's middle, where SC puts the cursor on a change
    public void The_cursor_is_over_the_overlay_inside_its_window_rectangle(double x, double y, bool over)
    {
        CursorStateMonitor.IsOver(new Point(x, y), Overlay).Should().Be(over);
    }

    [Fact]
    public void Without_a_cursor_or_a_window_the_cursor_is_not_over_it()
    {
        CursorStateMonitor.IsOver(null, Overlay).Should().BeFalse();
        CursorStateMonitor.IsOver(new Point(2600, 400), null).Should().BeFalse();
    }

    [Fact]
    public void Vr_edit_puts_the_cursor_in_the_overlays_middle()
    {
        CursorStateMonitor.Middle(Overlay).Should().Be(new Point(2753, 680));
        CursorStateMonitor.IsOver(CursorStateMonitor.Middle(Overlay), Overlay).Should().BeTrue();
    }

    [Fact]
    public void An_overlay_inside_the_game_window_is_in_reach_even_if_it_sticks_out_a_little()
    {
        // 0b: the overlay ends at 3002, the clip at 3000; the cursor still gets onto most of it.
        CursorStateMonitor.IsOutOfReach(GameWindow, Overlay).Should().BeFalse();
    }

    [Fact]
    public void An_overlay_on_another_screen_is_out_of_reach()
    {
        // Luma as the second display right of the 3440 px one.
        CursorStateMonitor.IsOutOfReach(GameWindow, (3600, 300, 497, 664)).Should().BeTrue();
    }

    [Fact]
    public void Nothing_clipped_or_nothing_known_is_no_reason_to_tell()
    {
        CursorStateMonitor.IsOutOfReach(new Int32Rect(0, 0, 7280, 1440), (3600, 300, 497, 664)).Should().BeFalse();
        CursorStateMonitor.IsOutOfReach(null, Overlay).Should().BeFalse();
        CursorStateMonitor.IsOutOfReach(GameWindow, null).Should().BeFalse();
    }
}
