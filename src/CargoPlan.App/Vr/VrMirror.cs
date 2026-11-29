using System.Windows;
using System.Windows.Interop;

namespace CargoPlan.App.Vr;

/// <summary>
/// One window mirrored into the headset (T14.2, D131): the session, the feed on that window and the dirty signal, made on
/// the first <see cref="On"/>, so VR off loads no OpenVR, starts no thread and hooks nothing (invariant 3). The overlay
/// and the measuring window of <c>--measure-frames vr</c> (E4) use it alike. UI thread only.
/// </summary>
/// <param name="offset">Where the overlay hangs (settings.json's <c>vr</c>, T14.3a); <see cref="Configure"/> changes it (T14.4).</param>
/// <param name="report">The session's reports; called on the VR thread, so it must queue (Dispatcher.InvokeAsync).</param>
/// <param name="placed">The offset of a place mode's release (T14.3b); called on the VR thread, so it must queue too.</param>
internal sealed class VrMirror(Window window, VrOffset offset, Action<VrReport> report, Action<VrOffset> placed, VrScanPause pause) : IDisposable
{
    private VrOffset _offset = offset;
    private OpenVrSession? _session;
    private RenderSignal? _signal;
    private VrFeed? _feed;

    /// <summary>After the window has its handle (the first frame).</summary>
    public void On()
    {
        if (_session is null)
        {
            var hwnd = new WindowInteropHelper(window).Handle;
            if (Spike.WgcVrFeed.Wanted)
            {
                AppLog.Write(OpenVrSession.LogContext, $"S14.7 spike: WGC feed ({Spike.WgcVrFeed.Describe()})");
                _session = new OpenVrSession(new OpenVrApi(), report, _offset, null, placed, () => new Spike.WgcVrFeed(hwnd));
                _session.Start();
                return;
            }

            var capture = new WindowCapture(hwnd);
            var feed = _feed = new VrFeed(
                () => WindowCapture.CursorOver(hwnd), capture.Capture, capture.Release, pause, line => AppLog.Write(OpenVrSession.LogContext, line));
            _session = new OpenVrSession(new OpenVrApi(), report, _offset, feed, placed);
            _signal = new RenderSignal(window.Dispatcher, () => feed.MarkDirty(VrFrameStyle.Of(window)));
        }

        _feed?.MarkDirty(VrFrameStyle.Of(window));
        _signal?.Attach();
        _session.Start();
    }

    public void Off()
    {
        _signal?.Detach();
        _session?.Stop();
    }

    /// <summary>
    /// A change from the settings window (T14.4): applied at once while connected; before the first <see cref="On"/> only
    /// kept, so nothing of OpenVR loads for it (invariant 3).
    /// </summary>
    public void Configure(VrOffset offset)
    {
        _offset = offset;
        _session?.Configure(offset);
    }

    /// <summary>The player's recenter and place mode (T14.3b); nothing before the first <see cref="On"/>.</summary>
    public void Apply(VrGesture gesture)
    {
        switch (gesture)
        {
            case VrGesture.Recenter:
                _session?.Recenter();
                break;
            case VrGesture.BeginPlace:
                _session?.BeginPlace();
                break;
            case VrGesture.EndPlace:
                _session?.EndPlace();
                break;
        }
    }

    /// <summary>App exit: turns VR off and waits up to 3 s for the VR thread (OpenVrSession.Dispose).</summary>
    public void Dispose()
    {
        _signal?.Detach();
        _session?.Dispose();
    }
}
