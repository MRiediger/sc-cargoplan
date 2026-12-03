namespace CargoPlan.App;

/// <summary>When the overlay locks itself. Pure decision, no Win32 needed, so it is testable (D11, addendum T3.3).</summary>
public static class AutoLockRule
{
    /// <summary>Star Citizen's process name as <see cref="System.Diagnostics.Process.ProcessName"/> returns it: without ".exe".</summary>
    public const string GameProcessName = "StarCitizen";

    /// <summary>
    /// Lock while Star Citizen is in the foreground and has hidden the cursor: the hidden cursor follows the
    /// view, and a click over the overlay would be lost to the game (tractor beam). Both signals are needed:
    /// the game alone shows the cursor at terminals, other programs hide it too (typing in a terminal).
    /// </summary>
    public static bool ShouldLock(string? foregroundProcessName, bool cursorShowing) =>
        !cursorShowing && string.Equals(foregroundProcessName, GameProcessName, StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// The next auto-lock from the current one (K15, D132). Over the overlay in VR the reading may be our own cursor:
    /// Windows shows it over an unlocked overlay, and a tick after it locks again, until the next move hands the cursor
    /// back to the game. There the reading may lock but not unlock. Elsewhere, and always on the desktop, it decides as
    /// <see cref="ShouldLock"/>.
    /// </summary>
    public static bool Next(bool current, string? foregroundProcessName, bool cursorShowing, bool overOverlayInVr)
    {
        var reading = ShouldLock(foregroundProcessName, cursorShowing);
        return overOverlayInVr ? current || reading : reading;
    }
}
