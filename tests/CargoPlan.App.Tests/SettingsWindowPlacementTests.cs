using System.Windows;
using CargoPlan.App.Settings;

namespace CargoPlan.App.Tests;

public class SettingsWindowPlacementTests
{
    private static readonly Rect Screen = new(0, 0, 1920, 1080);
    private static readonly Size WindowSize = new(380, 600);

    [Fact]
    public void Opens_right_of_the_overlay()
    {
        Rect overlay = new(100, 200, 420, 460);

        var position = SettingsWindowPlacement.NextTo(overlay, WindowSize, Screen);

        position.Should().Be(new Point(overlay.Right + SettingsWindowPlacement.Gap, overlay.Top));
    }

    [Fact]
    public void Opens_left_when_the_right_side_is_too_narrow()
    {
        Rect overlay = new(1400, 200, 420, 460);

        var position = SettingsWindowPlacement.NextTo(overlay, WindowSize, Screen);

        position.Should().Be(new Point(overlay.Left - SettingsWindowPlacement.Gap - WindowSize.Width, overlay.Top));
    }

    [Fact]
    public void Stays_on_screen_when_neither_side_fits()
    {
        Rect overlay = new(100, 700, 1700, 300);

        var position = SettingsWindowPlacement.NextTo(overlay, WindowSize, Screen);

        (position.X + WindowSize.Width).Should().BeLessThanOrEqualTo(Screen.Right);
        (position.Y + WindowSize.Height).Should().BeLessThanOrEqualTo(Screen.Bottom);
        position.X.Should().BeGreaterThanOrEqualTo(Screen.Left);
    }

    // K14: a saved position wins over NextTo, clamped like the overlay's.

    private static readonly Size MinSize = new(340, 300);
    private static readonly Rect Overlay = new(100, 200, 420, 460);

    [Fact]
    public void Opens_where_it_was_saved()
    {
        WindowBounds saved = new(1300, 50, 420, 700);

        SettingsWindowPlacement.Place(saved, Overlay, WindowSize, MinSize, Screen).Should().Be(saved.ToRect());
    }

    [Fact]
    public void A_saved_position_right_of_the_screen_lands_at_the_right_edge()
    {
        // Saved on a monitor that is gone now (Martin's Luma as second display).
        WindowBounds saved = new(2500, 50, 420, 700);

        SettingsWindowPlacement.Place(saved, Overlay, WindowSize, MinSize, Screen)
            .Should().Be(new Rect(Screen.Right - 420, 50, 420, 700));
    }

    [Fact]
    public void A_saved_size_below_the_minimum_grows_to_it()
    {
        WindowBounds saved = new(300, 50, 100, 80);

        SettingsWindowPlacement.Place(saved, Overlay, WindowSize, MinSize, Screen)
            .Should().Be(new Rect(300, 50, MinSize.Width, MinSize.Height));
    }

    [Fact]
    public void Without_a_saved_position_it_opens_next_to_the_overlay_as_before()
    {
        SettingsWindowPlacement.Place(null, Overlay, WindowSize, MinSize, Screen)
            .Should().Be(new Rect(SettingsWindowPlacement.NextTo(Overlay, WindowSize, Screen), WindowSize));
    }
}
