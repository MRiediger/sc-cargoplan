namespace CargoPlan.App.Vr;

/// <summary>
/// A log line that may come many times a second (a slider drag, T14.4 E1): at most one per <paramref name="interval"/>,
/// the newest wins. Pure, the caller hands in the time, so the tests need no clock. One thread only.
/// </summary>
internal sealed class ThrottledLine(TimeSpan interval, Action<string> write)
{
    private TimeSpan? _written;
    private string? _waiting;

    /// <summary>Written at once if the interval has passed since the last line, otherwise kept until <see cref="Flush"/>.</summary>
    public void Write(string line, TimeSpan now)
    {
        if (_written is { } last && now - last < interval)
        {
            _waiting = line;
            return;
        }

        Emit(line, now);
    }

    /// <summary>Writes the waiting line once the interval has passed, or at once with <paramref name="force"/>.</summary>
    public void Flush(TimeSpan now, bool force = false)
    {
        if (_waiting is { } line && (force || _written is not { } last || now - last >= interval))
        {
            Emit(line, now);
        }
    }

    private void Emit(string line, TimeSpan now)
    {
        write(line);
        (_written, _waiting) = (now, null);
    }
}
