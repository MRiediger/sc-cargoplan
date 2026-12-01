using System.Diagnostics;
using CargoPlan.App.Diagnostics;
using CargoPlan.App.Win32;
using Valve.VR;
using static System.FormattableString;

namespace CargoPlan.App.Vr;

/// <summary>
/// The VR feed (T14.7a, D131): pumped by the VR thread on every poll, it takes what the capture delivered and uploads the
/// newest frame at most every <see cref="MinInterval"/>. WGC delivers a frame only on a change (S14.7 G6), so there is no
/// dirty signal and no thread of its own; it drains on every poll, so the last frame of a burst waits for the gate instead
/// of being dropped by a full pool. An edge above 4096 px is refused (<see cref="TooLarge"/>), not scaled down.
/// </summary>
/// <param name="log">One line per <paramref name="statsWindow"/> (10 s), and one per window when the capture fails.</param>
internal sealed class VrFeed(IVrFrameSource source, Action<string> log, TimeSpan? statsWindow = null) : IDisposable
{
    /// <summary>10 Hz: D131 allows up to 15, G3 of T14.2 over the game didn't (+3.2 pp late frames at 15 Hz).</summary>
    public static readonly TimeSpan MinInterval = TimeSpan.FromSeconds(1.0 / 10);

    public static readonly TimeSpan StatsWindow = TimeSpan.FromSeconds(10);

    /// <summary>The longest edge SteamVR took in S14.0 (K4 of T14.2); kept for textures, which weren't measured.</summary>
    public const int MaxEdge = 4096;

    private readonly TimeSpan _statsWindow = statsWindow ?? StatsWindow;
    private TimeSpan? _last;
    private TimeSpan? _nextStats;
    private int _arrivedBefore;
    private bool _failureLogged;

    public VrFeedStats Stats { get; } = new();

    /// <summary>Whether the last frame had an edge above 4096 px; the session turns it into the notice.</summary>
    public bool TooLarge { get; private set; }

    /// <summary>VR thread, every poll, with the session's clock.</summary>
    public void Pump(VrOverlayHost host, TimeSpan now)
    {
        _nextStats ??= now + _statsWindow;
        if (Guarded(source.Poll) is { } size && (_last is not { } last || now - last >= MinInterval))
        {
            _last = now;
            if (size.Width > MaxEdge || size.Height > MaxEdge)
            {
                TooLarge = true;
                Stats.Count("tooLarge");
                Guarded(() =>
                {
                    source.Drop();
                    return 0;
                });
            }
            else
            {
                TooLarge = false;
                Upload(host, size);
            }
        }

        if (now >= _nextStats)
        {
            _nextStats = now + _statsWindow;
            _failureLogged = false;
            var arrived = source.Arrived;
            Stats.Count("arrived", arrived - _arrivedBefore);
            _arrivedBefore = arrived;
            log(Stats.Drain());
        }
    }

    public void Dispose() => source.Dispose();

    private void Upload(VrOverlayHost host, VrFrameSize size)
    {
        var watch = Stopwatch.StartNew();
        var texture = Guarded(() => (nint?)source.Commit());
        if (texture is not { } handle)
        {
            return;
        }

        Stats.Add("copy", watch.Elapsed.TotalMilliseconds);
        watch.Restart();
        var error = host.Upload(handle);
        Stats.Add("submit", watch.Elapsed.TotalMilliseconds);
        Stats.Count(error == EVROverlayError.None ? "uploads" : "failed");
        Stats.Size(size.Width, size.Height);
    }

    /// <summary>
    /// D3D11 and WinRT are a boundary (A6): a removed device or a closed window throws. Counted, one line per window, not
    /// ten a second; the next frame tries again.
    /// </summary>
    private T? Guarded<T>(Func<T> call)
    {
        try
        {
            return call();
        }
        catch (Exception error)
        {
            Stats.Count("failed");
            if (!_failureLogged)
            {
                _failureLogged = true;
                log($"capture failed: {error}");
            }

            return default;
        }
    }
}

/// <summary>
/// Counts and times of the feed per window (K5 of T14.2): one line per window, also at rest, so the log shows the rest
/// (uploads=0) and the memory (working set, GDI) over time. VR thread only.
/// </summary>
internal sealed class VrFeedStats
{
    private static readonly string[] Counted = ["arrived", "uploads", "tooLarge", "failed"];
    private static readonly string[] Timed = ["copy", "submit"];

    private readonly Dictionary<string, int> _counts = [];
    private readonly Dictionary<string, List<double>> _times = [];
    private (int Width, int Height)? _size;

    public void Count(string name, int by = 1) => _counts[name] = _counts.GetValueOrDefault(name) + by;

    public void Add(string name, double milliseconds)
    {
        if (!_times.TryGetValue(name, out var list))
        {
            _times[name] = list = [];
        }

        list.Add(milliseconds);
    }

    public void Size(int width, int height) => _size = (width, height);

    /// <summary>One line, then the window starts again.</summary>
    public string Drain()
    {
        var counts = string.Join(" ", Counted.Select(c => Invariant($"{c}={_counts.GetValueOrDefault(c)}")));
        var times = string.Join(" ", Timed.Select(t => $"{t}={Spread(_times.GetValueOrDefault(t))}"));
        var size = _size is var (w, h) ? Invariant($"{w}×{h}") : "-";
        _counts.Clear();
        _times.Clear();

        using var process = Process.GetCurrentProcess();
        return Invariant($"feed: {counts} {times} (median/p95/max ms) ws={process.WorkingSet64 / 1048576.0:F1} MB gdi={NativeMethods.GdiObjectCount()} size={size}");
    }

    private static string Spread(List<double>? values) => values is { Count: > 0 }
        ? Invariant($"{FrameStatistics.Percentile(values, 0.5):F2}/{FrameStatistics.Percentile(values, 0.95):F2}/{values.Max():F2}")
        : "-";
}
