using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using CargoPlan.App.Diagnostics;
using CargoPlan.App.Win32;
using Valve.VR;

namespace CargoPlan.App.Vr.Spike;

/// <summary>
/// S14.7 spike G2: WGC frames into the overlay without a CPU copy. Made and used on the VR thread only (D3D11's immediate
/// context and every OpenVR call there). At most one frame per <see cref="Interval"/>: the newest, copied on the GPU into
/// a texture of our own, then SetOverlayTexture. Switches (environment): CARGOPLAN_S147_CAPTURE=wgc turns it on,
/// CARGOPLAN_S147_SINGLE=1 one overlay instead of the flip, CARGOPLAN_S147_SHARED=1 our texture with MISC_SHARED,
/// CARGOPLAN_S147_STRAIGHT=1 without the IsPremultiplied flag.
/// </summary>
internal sealed class WgcVrFeed : IDisposable
{
    public static readonly TimeSpan Interval = TimeSpan.FromMilliseconds(100);
    private static readonly TimeSpan StatsWindow = TimeSpan.FromSeconds(10);

    private static readonly bool Single = Environment.GetEnvironmentVariable("CARGOPLAN_S147_SINGLE") == "1";
    private static readonly bool Shared = Environment.GetEnvironmentVariable("CARGOPLAN_S147_SHARED") == "1";
    private static readonly bool Premultiplied = Environment.GetEnvironmentVariable("CARGOPLAN_S147_STRAIGHT") != "1";

    private readonly WgcSource _source;
    private readonly Stopwatch _clock = Stopwatch.StartNew();
    private nint _texture;
    private (uint Width, uint Height) _textureSize;
    private double _last = double.NegativeInfinity;
    private double _nextStats;
    private int _uploads;
    private int _failed;
    private int _arrivedAtStats;
    private readonly List<double> _copy = [];
    private readonly List<double> _submit = [];
    private string _lastError = "-";

    public WgcVrFeed(nint hwnd)
    {
        var watch = Stopwatch.StartNew();
        _source = new WgcSource(hwnd, cursor: true, border: false, minInterval: Interval);
        _nextStats = StatsWindow.TotalMilliseconds;
        AppLog.Write(OpenVrSession.LogContext, string.Create(CultureInfo.InvariantCulture,
            $"S14.7 wgc: source up in {watch.Elapsed.TotalMilliseconds:F1} ms, item {_source.ItemSize.Width}×{_source.ItemSize.Height}, border required {_source.BorderRequired}, min interval {_source.MinUpdateInterval?.TotalMilliseconds} ms"));
    }

    public static bool Wanted => Environment.GetEnvironmentVariable("CARGOPLAN_S147_CAPTURE") == "wgc";

    public static string Describe() => $"single={Single} shared={Shared} premultiplied={Premultiplied}";

    /// <summary>Called on every poll of the VR thread (10 ms).</summary>
    public void Pump(VrOverlayHost host)
    {
        var now = _clock.Elapsed.TotalMilliseconds;
        host.Poll();
        if (now - _last >= Interval.TotalMilliseconds && _source.TryTake() is { } frame)
        {
            _last = now;
            using (frame)
            {
                var watch = Stopwatch.StartNew();
                var texture = WgcSource.Texture(frame);
                try
                {
                    var desc = D3D.Desc(texture);
                    if (_texture == 0 || _textureSize != (desc.Width, desc.Height))
                    {
                        if (_texture != 0)
                        {
                            Marshal.Release(_texture);
                        }

                        _texture = D3D.CreateTexture(_source.Device, desc with
                        {
                            Usage = D3D.D3D11_USAGE_DEFAULT,
                            BindFlags = D3D.D3D11_BIND_SHADER_RESOURCE,
                            CpuAccessFlags = 0,
                            MiscFlags = Shared ? D3D.D3D11_RESOURCE_MISC_SHARED : 0,
                        });
                        _textureSize = (desc.Width, desc.Height);
                        AppLog.Write(OpenVrSession.LogContext, string.Create(CultureInfo.InvariantCulture, $"S14.7 wgc: WGC frame texture {desc.Width}×{desc.Height} format {desc.Format} misc 0x{desc.MiscFlags:X} bind 0x{desc.BindFlags:X}; ours format {D3D.Desc(_texture).Format} misc 0x{D3D.Desc(_texture).MiscFlags:X} bind 0x{D3D.Desc(_texture).BindFlags:X} (87 = B8G8R8A8_UNORM, 91 = _UNORM_SRGB, 90 = _TYPELESS)"));
                    }

                    D3D.CopyResource(_source.Context, _texture, texture);
                    D3D.Flush(_source.Context);
                }
                finally
                {
                    Marshal.Release(texture);
                }

                _copy.Add(watch.Elapsed.TotalMilliseconds);
                watch.Restart();
                var error = host.UploadTexture(_texture, Single, Premultiplied);
                _submit.Add(watch.Elapsed.TotalMilliseconds);
                if (error == EVROverlayError.None)
                {
                    _uploads++;
                }
                else
                {
                    _failed++;
                    _lastError = error.ToString();
                }
            }
        }

        if (now >= _nextStats)
        {
            _nextStats = now + StatsWindow.TotalMilliseconds;
            using var process = Process.GetCurrentProcess();
            var arrived = _source.Arrived;
            AppLog.Write(OpenVrSession.LogContext, string.Create(CultureInfo.InvariantCulture,
                $"feed(wgc): arrived={arrived - _arrivedAtStats} uploads={_uploads} failed={_failed} lastError={_lastError} copy={Spread(_copy)} submit={Spread(_submit)} (median/p95/max ms) ws={process.WorkingSet64 / 1048576.0:F1} MB gdi={NativeMethods.GdiObjectCount()}"));
            (_arrivedAtStats, _uploads, _failed) = (arrived, 0, 0);
            _copy.Clear();
            _submit.Clear();
        }
    }

    private static string Spread(List<double> values) => values.Count > 0
        ? string.Create(CultureInfo.InvariantCulture, $"{FrameStatistics.Percentile(values, 0.5):F2}/{FrameStatistics.Percentile(values, 0.95):F2}/{values.Max():F2}")
        : "-";

    public void Dispose()
    {
        if (_texture != 0)
        {
            Marshal.Release(_texture);
            _texture = 0;
        }

        _source.Dispose();
    }
}
