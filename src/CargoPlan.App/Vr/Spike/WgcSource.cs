using System.Diagnostics;
using System.Runtime.InteropServices;
using Windows.Graphics;
using Windows.Graphics.Capture;
using Windows.Graphics.DirectX;
using Windows.Graphics.DirectX.Direct3D11;
using WinRT;

namespace CargoPlan.App.Vr.Spike;

/// <summary>
/// S14.7 spike: Windows.Graphics.Capture on one HWND with a D3D11 device of its own. Free-threaded pool: FrameArrived
/// comes on a worker thread and only counts; frames are taken with <see cref="TryTake"/> on the caller's thread, which must
/// be the only thread that touches <see cref="Context"/> (D3D11's immediate context is not thread-safe).
/// </summary>
internal sealed class WgcSource : IDisposable
{
    private readonly nint _winrtDevice;
    private readonly IDirect3DDevice _device;
    private readonly GraphicsCaptureItem _item;
    private readonly Direct3D11CaptureFramePool _pool;
    private readonly GraphicsCaptureSession _session;
    private SizeInt32 _size;
    private int _arrived;
    private readonly List<double> _arrivals = [];
    private readonly Stopwatch _clock = Stopwatch.StartNew();

    public WgcSource(nint hwnd, bool cursor, bool? border = null, TimeSpan? minInterval = null, bool secondary = false)
    {
        (Device, Context) = D3D.CreateDevice();
        _winrtDevice = D3D.WinRtDevice(Device);
        _device = MarshalInterface<IDirect3DDevice>.FromAbi(_winrtDevice);

        var factory = ActivationFactory.Get("Windows.Graphics.Capture.GraphicsCaptureItem");
        var itemAbi = D3D.CreateItemForWindow(factory.ThisPtr, hwnd);
        _item = GraphicsCaptureItem.FromAbi(itemAbi);
        Marshal.Release(itemAbi);
        _size = _item.Size;

        _pool = Direct3D11CaptureFramePool.CreateFreeThreaded(_device, DirectXPixelFormat.B8G8R8A8UIntNormalized, 2, _size);
        _pool.FrameArrived += (_, _) =>
        {
            Interlocked.Increment(ref _arrived);
            lock (_arrivals)
            {
                _arrivals.Add(_clock.Elapsed.TotalMilliseconds);
            }
        };
        _session = _pool.CreateCaptureSession(_item);
        _session.IsCursorCaptureEnabled = cursor;
        if (border is { } b && OperatingSystem.IsWindowsVersionAtLeast(10, 0, 20348))
        {
            _session.IsBorderRequired = b;
        }

        if (minInterval is { } interval && OperatingSystem.IsWindowsVersionAtLeast(10, 0, 26100))
        {
            _session.MinUpdateInterval = interval;
        }

        if (secondary && OperatingSystem.IsWindowsVersionAtLeast(10, 0, 26100))
        {
            _session.IncludeSecondaryWindows = true;
        }

        _session.StartCapture();
    }

    public nint Device { get; }

    public nint Context { get; }

    public SizeInt32 ItemSize => _item.Size;

    public int Arrived => Volatile.Read(ref _arrived);

    public bool? BorderRequired => OperatingSystem.IsWindowsVersionAtLeast(10, 0, 20348) ? _session.IsBorderRequired : null;

    public bool? SecondaryWindows => OperatingSystem.IsWindowsVersionAtLeast(10, 0, 26100) ? _session.IncludeSecondaryWindows : null;

    public TimeSpan? MinUpdateInterval => OperatingSystem.IsWindowsVersionAtLeast(10, 0, 26100) ? _session.MinUpdateInterval : null;

    /// <summary>Times of FrameArrived (ms since start) and the count, then cleared.</summary>
    public List<double> DrainArrivals()
    {
        lock (_arrivals)
        {
            var copy = _arrivals.ToList();
            _arrivals.Clear();
            return copy;
        }
    }

    /// <summary>The newest frame waiting, older ones dropped; null when none. Recreates the pool on a size change.</summary>
    public Direct3D11CaptureFrame? TryTake()
    {
        Direct3D11CaptureFrame? newest = null;
        while (_pool.TryGetNextFrame() is { } frame)
        {
            newest?.Dispose();
            newest = frame;
        }

        if (newest is not null && (newest.ContentSize.Width != _size.Width || newest.ContentSize.Height != _size.Height))
        {
            _size = newest.ContentSize;
            _pool.Recreate(_device, DirectXPixelFormat.B8G8R8A8UIntNormalized, 2, _size);
        }

        return newest;
    }

    /// <summary>Waits up to <paramref name="timeout"/> for a frame (polling, 5 ms).</summary>
    public Direct3D11CaptureFrame? Wait(TimeSpan timeout)
    {
        var watch = Stopwatch.StartNew();
        while (watch.Elapsed < timeout)
        {
            if (TryTake() is { } frame)
            {
                return frame;
            }

            Thread.Sleep(5);
        }

        return null;
    }

    /// <summary>The frame's texture (AddRef'd: release it).</summary>
    public static nint Texture(Direct3D11CaptureFrame frame)
    {
        var surface = MarshalInterface<IDirect3DSurface>.FromManaged(frame.Surface);
        try
        {
            return D3D.TextureOf(surface);
        }
        finally
        {
            Marshal.Release(surface);
        }
    }

    /// <summary>The frame's pixels in BGRA (top-down, tight), only its content size; a staging copy.</summary>
    public (byte[] Bgra, int Width, int Height) Read(Direct3D11CaptureFrame frame)
    {
        var texture = Texture(frame);
        try
        {
            var desc = D3D.Desc(texture);
            var (w, h) = (Math.Min((int)desc.Width, frame.ContentSize.Width), Math.Min((int)desc.Height, frame.ContentSize.Height));
            var staging = D3D.CreateTexture(Device, desc with { Usage = D3D.D3D11_USAGE_STAGING, BindFlags = 0, CpuAccessFlags = D3D.D3D11_CPU_ACCESS_READ, MiscFlags = 0 });
            try
            {
                D3D.CopyResource(Context, staging, texture);
                var full = D3D.Read(Context, staging, (int)desc.Width, (int)desc.Height);
                if (w == desc.Width && h == desc.Height)
                {
                    return (full, w, h);
                }

                var cut = new byte[w * h * 4];
                for (var row = 0; row < h; row++)
                {
                    full.AsSpan(row * (int)desc.Width * 4, w * 4).CopyTo(cut.AsSpan(row * w * 4));
                }

                return (cut, w, h);
            }
            finally
            {
                Marshal.Release(staging);
            }
        }
        finally
        {
            Marshal.Release(texture);
        }
    }

    public void Dispose()
    {
        _session.Dispose();
        _pool.Dispose();
        _device.Dispose();
        Marshal.Release(_winrtDevice);
        Marshal.Release(Context);
        Marshal.Release(Device);
    }
}
