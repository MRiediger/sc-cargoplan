using System.Globalization;

namespace CargoPlan.App.Diagnostics;

/// <summary>
/// One reading of what decides the auto-lock (D11 addendum T3.3), as <see cref="CursorStateMonitor"/> takes it per tick.
/// </summary>
/// <param name="Process">The foreground window's process name; null = no window, or its process is gone.</param>
/// <param name="Flags">GetCursorInfo's flags as they are (CURSOR_SHOWING, CURSOR_SUPPRESSED); null = denied (secure desktop).</param>
/// <param name="Cursor">GetCursorInfo's hCursor: tells the game's own cursor from a system cursor where the flags look alike.</param>
public sealed record LockSample(string? Process, uint? Flags, nint Cursor, bool AutoLocked);

/// <summary>
/// <c>--log-lock</c> (K15 step 0): a line for cargoplan.log whenever the lock state changes, none while it stays, so a
/// session at 150 ms per tick stays readable. Pure, so it is testable; observes only, decides nothing.
/// </summary>
public sealed class LockLog
{
    private LockSample? _last;

    /// <returns>The line for <paramref name="sample"/>, or null if nothing changed since the last one.</returns>
    public string? Next(LockSample sample)
    {
        if (sample == _last)
        {
            return null;
        }

        _last = sample;
        var cursor = sample.Flags is { } flags
            ? $"flags=0x{flags.ToString("X", CultureInfo.InvariantCulture)} hCursor=0x{sample.Cursor.ToString("X", CultureInfo.InvariantCulture)}"
            : "flags=denied hCursor=-";
        return $"process={sample.Process ?? "-"} {cursor} autoLock={(sample.AutoLocked ? "on" : "off")}";
    }
}
