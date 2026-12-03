using System.Windows;
using CargoPlan.App.Settings;

namespace CargoPlan.App;

/// <summary>Where the settings window opens. Pure geometry in DIP like <see cref="LockWindowPlacement"/>, testable.</summary>
public static class SettingsWindowPlacement
{
    /// <summary>Space between overlay and settings window.</summary>
    public const double Gap = 8;

    /// <summary>
    /// Where it stood last (K14), brought on screen like the overlay's bounds; never moved yet, <see cref="NextTo"/> the
    /// overlay at <paramref name="window"/>'s size.
    /// </summary>
    public static Rect Place(WindowBounds? saved, Rect overlay, Size window, Size minSize, Rect virtualScreen) =>
        saved is null
            ? new Rect(NextTo(overlay, window, virtualScreen), window)
            : WindowBoundsRestore.Clamp(saved.ToRect(), virtualScreen, minSize);

    /// <summary>
    /// Next to the overlay, top edges aligned, so the window covers neither the overlay nor, usually, the game in the
    /// middle of the screen: right if it fits, else left, else pushed on screen.
    /// </summary>
    public static Point NextTo(Rect overlay, Size window, Rect virtualScreen)
    {
        Rect right = new(overlay.Right + Gap, overlay.Top, window.Width, window.Height);
        Rect left = new(overlay.Left - Gap - window.Width, overlay.Top, window.Width, window.Height);
        var side = right.Right <= virtualScreen.Right || left.Left < virtualScreen.Left ? right : left;

        return WindowBoundsRestore.Clamp(side, virtualScreen, window).TopLeft;
    }
}
