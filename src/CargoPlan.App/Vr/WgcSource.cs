using System.Runtime.InteropServices;
using Windows.Graphics;
using Windows.Graphics.Capture;
using Windows.Graphics.DirectX;
using Windows.Graphics.DirectX.Direct3D11;
using WinRT;
using static System.FormattableString;

namespace CargoPlan.App.Vr;

/// <summary>
/// Windows.Graphics.Capture on one window with a D3D11 device of its own (T14.7a, D131; spike S14.7): the window's own
/// pixels with their alpha, premultiplied, in B8G8R8A8 (G1), delivered by DWM only on a change (G6), none while it is
/// cloaked (G4), the cursor included, the yellow border off from build 20348 (G5). Free-threaded pool: FrameArrived only
/// counts, on a pool thread; everything else runs on the thread that made the source (the VR thread), the only one that
/// touches the immediate context. A frame waiting is copied on the GPU into a texture of ours, because the pool takes its
/// surface back (G2: 0.09 ms median), and that texture goes to SteamVR.
/// </summary>
internal sealed class WgcSource : IVrFrameSource
{
    /// <summary>The border can be turned off from here on (UniversalApiContract 12).</summary>
    public const int BorderlessBuild = 20348;

    /// <summary>MinUpdateInterval exists from here on (UniversalApiContract 19); below it the feed's gate alone limits.</summary>
    public const int MinUpdateIntervalBuild = 26100;

    private const DirectXPixelFormat Format = DirectXPixelFormat.B8G8R8A8UIntNormalized;

    // One frame held while waiting for the gate, one for WGC to write the next change into (S14.7: 2).
    private const int Buffers = 2;

    /// <summary>The wait for the borderless access (E2 of the approval): a hung WinRT call must not hold the VR thread's quit.</summary>
    private static readonly TimeSpan AccessTimeout = TimeSpan.FromSeconds(5);

    private readonly nint _device;
    private readonly nint _context;
    private readonly nint _winRtDevice;
    private readonly IDirect3DDevice? _direct3D;
    private readonly GraphicsCaptureItem? _item;
    private readonly bool _cursor;
    private readonly string _access = "-";
    private Direct3D11CaptureFramePool? _pool;
    private GraphicsCaptureSession? _session;
    private SizeInt32 _poolSize;
    private Direct3D11CaptureFrame? _pending;
    private nint _texture;
    private (uint Width, uint Height) _textureSize;
    private int _arrived;

    /// <param name="cursor">Off only in tests, where a mouse resting over the window would deliver frames.</param>
    public WgcSource(nint hwnd, bool cursor = true)
    {
        _cursor = cursor;
        try
        {
            (_device, _context) = D3D11.CreateDevice();
            _winRtDevice = D3D11.WinRtDevice(_device);
            _direct3D = MarshalInterface<IDirect3DDevice>.FromAbi(_winRtDevice);

            var factory = ActivationFactory.Get("Windows.Graphics.Capture.GraphicsCaptureItem");
            var itemAbi = D3D11.CreateItemForWindow(factory.ThisPtr, hwnd);
            try
            {
                _item = GraphicsCaptureItem.FromAbi(itemAbi);
            }
            finally
            {
                Marshal.Release(itemAbi);
            }

            if (OperatingSystem.IsWindowsVersionAtLeast(10, 0, BorderlessBuild))
            {
                _access = RequestBorderless();
            }

            Begin(_item.Size);
        }
        catch
        {
            // What was made so far goes with the failure; the session reports it (OpenVrSession.CaptureFailedText).
            Dispose();
            throw;
        }
    }

    public int Arrived => Volatile.Read(ref _arrived);

    public bool IsCursorCaptureEnabled => _session?.IsCursorCaptureEnabled ?? false;

    /// <summary>Null below build 20348, where the border can't be turned off.</summary>
    public bool? IsBorderRequired => OperatingSystem.IsWindowsVersionAtLeast(10, 0, BorderlessBuild) ? _session?.IsBorderRequired : null;

    /// <summary>The device and its immediate context, for the tests' read-back; the source's thread only.</summary>
    public nint Device => _device;

    public nint Context => _context;

    public string Description => Invariant(
        $"window {_poolSize.Width}×{_poolSize.Height}, borderless access {_access}, border required {IsBorderRequired?.ToString() ?? "(below 20348)"}, cursor {IsCursorCaptureEnabled}, min update interval {(OperatingSystem.IsWindowsVersionAtLeast(10, 0, MinUpdateIntervalBuild) ? $"{_session?.MinUpdateInterval.TotalMilliseconds} ms" : "(below 26100, the feed's gate)")}");

    public VrFrameSize? Poll()
    {
        while (_pool!.TryGetNextFrame() is { } frame)
        {
            _pending?.Dispose();
            _pending = frame;
        }

        if (_pending is not { ContentSize: var size })
        {
            return null;
        }

        if (size.Width <= 0 || size.Height <= 0)
        {
            // Minimised: nothing to show.
            Drop();
            return null;
        }

        if (size.Width != _poolSize.Width || size.Height != _poolSize.Height)
        {
            // The window has a new size, and this frame came in a surface of the old one (cut). A pool made anew delivers
            // nothing until the next change; a new session delivers its first frame at once, in surfaces of the new size.
            Drop();
            End();
            Begin(size);
            return null;
        }

        return new VrFrameSize(size.Width, size.Height);
    }

    public nint Commit()
    {
        var frame = _pending ?? throw new InvalidOperationException("No frame is waiting.");
        _pending = null;
        using (frame)
        {
            var surface = MarshalInterface<IDirect3DSurface>.FromManaged(frame.Surface);
            nint captured;
            try
            {
                captured = D3D11.TextureOf(surface);
            }
            finally
            {
                Marshal.Release(surface);
            }

            try
            {
                var desc = D3D11.Desc(captured);
                var (width, height) = ((uint)Math.Min(frame.ContentSize.Width, (int)desc.Width), (uint)Math.Min(frame.ContentSize.Height, (int)desc.Height));
                if (_texture == 0 || _textureSize != (width, height))
                {
                    ReleaseTexture();
                    _texture = D3D11.CreateTexture(_device, desc with
                    {
                        Width = width,
                        Height = height,
                        MipLevels = 1,
                        ArraySize = 1,
                        SampleCount = 1,
                        SampleQuality = 0,
                        Usage = D3D11.UsageDefault,
                        BindFlags = D3D11.BindShaderResource,
                        CpuAccessFlags = 0,
                        MiscFlags = 0,
                    });
                    _textureSize = (width, height);
                }

                D3D11.CopyRegion(_context, _texture, captured, width, height);
                D3D11.Flush(_context);
            }
            finally
            {
                Marshal.Release(captured);
            }
        }

        return _texture;
    }

    public void Drop()
    {
        _pending?.Dispose();
        _pending = null;
    }

    public void Dispose()
    {
        Drop();
        ReleaseTexture();
        End();
        _direct3D?.Dispose();
        Release(_winRtDevice);
        Release(_context);
        Release(_device);
    }

    /// <summary>A pool with surfaces of <paramref name="size"/> and a session on it; WGC delivers the window at once.</summary>
    private void Begin(SizeInt32 size)
    {
        _poolSize = size;
        _pool = Direct3D11CaptureFramePool.CreateFreeThreaded(_direct3D, Format, Buffers, size);
        _pool.FrameArrived += (_, _) => Interlocked.Increment(ref _arrived);
        _session = _pool.CreateCaptureSession(_item);
        _session.IsCursorCaptureEnabled = _cursor;
        if (OperatingSystem.IsWindowsVersionAtLeast(10, 0, BorderlessBuild))
        {
            _session.IsBorderRequired = false;
        }

        if (OperatingSystem.IsWindowsVersionAtLeast(10, 0, MinUpdateIntervalBuild))
        {
            _session.MinUpdateInterval = VrFeed.MinInterval;
        }

        _session.StartCapture();
    }

    private void End()
    {
        _session?.Dispose();
        _pool?.Dispose();
        (_session, _pool) = (null, null);
    }

    /// <summary>
    /// Asks for the capture without the border (S14.7 G5: "Allowed" without a prompt for an unpackaged app). Waited for
    /// blocking: this runs on the VR thread, which has no dispatcher, never on the UI thread (CLAUDE.md "NIEMALS .Wait()
    /// im UI-Thread"); with a timeout, so a hung call can't hold the quit (E2 of the approval).
    /// Source: https://learn.microsoft.com/uwp/api/windows.graphics.capture.graphicscaptureaccess.requestaccessasync
    /// </summary>
    [System.Runtime.Versioning.SupportedOSPlatform("windows10.0.20348.0")]
    private static string RequestBorderless()
    {
        try
        {
            var request = GraphicsCaptureAccess.RequestAccessAsync(GraphicsCaptureAccessKind.Borderless).AsTask();
            return request.Wait(AccessTimeout) ? request.Result.ToString() : Invariant($"no answer within {AccessTimeout.TotalSeconds:F0} s");
        }
        catch (Exception error)
        {
            // A WinRT boundary (A6): the capture still runs, perhaps with the border; the reason goes to the log line.
            return $"failed ({error.GetType().Name}: {error.Message})";
        }
    }

    private static void Release(nint pointer)
    {
        if (pointer != 0)
        {
            Marshal.Release(pointer);
        }
    }

    private void ReleaseTexture()
    {
        Release(_texture);
        (_texture, _textureSize) = (0, (0, 0));
    }
}
