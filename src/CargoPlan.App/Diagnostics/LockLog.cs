using System.Globalization;
using System.Windows;

namespace CargoPlan.App.Diagnostics;

/// <summary>
/// One reading of what decides the auto-lock (D11 addendum T3.3), as <see cref="CursorStateMonitor"/> takes it per tick.
/// </summary>
/// <param name="Process">The foreground window's process name; null = no window, or its process is gone.</param>
/// <param name="Flags">GetCursorInfo's flags as they are (CURSOR_SHOWING, CURSOR_SUPPRESSED); null = denied (secure desktop).</param>
/// <param name="Cursor">GetCursorInfo's hCursor: tells the game's own cursor from a system cursor where the flags look alike.</param>
/// <param name="Clip">
/// GetClipCursor's rectangle in screen pixels (K15 step 0b): the whole screen when nothing clips; a game that pins the
/// cursor clips it to a point. null = the call failed.
/// </param>
public sealed record LockSample(string? Process, uint? Flags, nint Cursor, Int32Rect? Clip, bool AutoLocked);

/// <summary>
/// <c>--log-lock</c> (K15 step 0): a line for cargoplan.log whenever the lock state changes, none while it stays, so a
/// session at 150 ms per tick stays readable; since step 0b also where the cursor is, at most once a second after a move.
/// Pure, so it is testable; observes only, decides nothing.
/// </summary>
public sealed class LockLog
{
    /// <summary>Position lines at most this often: shows whether the cursor moves without flooding the log.</summary>
    public static readonly TimeSpan PositionInterval = TimeSpan.FromSeconds(1);

    private LockSample? _last;
    private Point? _lastPosition;
    private TimeSpan? _lastPositionAt;

    /// <returns>The line for <paramref name="sample"/>, or null if nothing changed since the last one.</returns>
    public string? Next(LockSample sample)
    {
        if (sample == _last)
        {
            return null;
        }

        _last = sample;
        var cursor = sample.Flags is { } flags
            ? $"flags=0x{Hex(flags)} hCursor=0x{Hex(sample.Cursor)}"
            : "flags=denied hCursor=-";
        var clip = sample.Clip is { } c ? Invariant($"clip=({c.X},{c.Y},{c.X + c.Width},{c.Y + c.Height})") : "clip=-";
        return $"process={sample.Process ?? "-"} {cursor} {clip} autoLock={(sample.AutoLocked ? "on" : "off")}";
    }

    /// <summary>
    /// K15 step 0b: does the OS cursor move while the game hides it, or does the game hold it in place? A line when the
    /// position differs from the last one logged and <see cref="PositionInterval"/> has passed since.
    /// </summary>
    /// <param name="position">GetCursorPos in screen pixels; null where the input desktop isn't ours.</param>
    /// <param name="now">Time since any fixed start, from the caller's clock: keeps this testable.</param>
    public string? Position(Point? position, TimeSpan now)
    {
        if (_lastPositionAt is { } at && (position == _lastPosition || now - at < PositionInterval))
        {
            return null;
        }

        _lastPosition = position;
        _lastPositionAt = now;
        return position is { } p ? Invariant($"pos=({p.X},{p.Y})") : "pos=-";
    }

    private static string Hex(uint value) => value.ToString("X", CultureInfo.InvariantCulture);

    private static string Hex(nint value) => value.ToString("X", CultureInfo.InvariantCulture);

    private static string Invariant(FormattableString text) => text.ToString(CultureInfo.InvariantCulture);
}
