using System.Windows;
using System.Windows.Interop;

namespace CargoPlan.App.Vr;

/// <summary>
/// One window mirrored into the headset (T14.2, D131; T14.7a: through Windows.Graphics.Capture): the session, made on the
/// first <see cref="On"/>, builds the window's capture on its own thread when it connects, so VR off loads no OpenVR, no
/// WinRT and no D3D11 and starts no thread (invariant 3). The overlay and the measuring window of
/// <c>--measure-frames vr</c> (E4) use it alike. UI thread only.
/// </summary>
/// <param name="offset">Where the overlay hangs (settings.json's <c>vr</c>, T14.3a); <see cref="Configure"/> changes it (T14.4).</param>
/// <param name="report">The session's reports; called on the VR thread, so it must queue (Dispatcher.InvokeAsync).</param>
/// <param name="placed">The offset of a place mode's release (T14.3b); called on the VR thread, so it must queue too.</param>
internal sealed class VrMirror(Window window, VrOffset offset, Action<VrReport> report, Action<VrOffset> placed) : IDisposable
{
    private VrOffset _offset = offset;
    private OpenVrSession? _session;

    /// <summary>After the window has its handle (the first frame).</summary>
    public void On()
    {
        if (_session is null)
        {
            var hwnd = new WindowInteropHelper(window).Handle;
            _session = new OpenVrSession(new OpenVrApi(), report, _offset, () => new WgcSource(hwnd), placed);
        }

        _session.Start();
    }

    public void Off() => _session?.Stop();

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

    /// <summary>App exit: turns VR off and waits up to 3 s for the VR thread (OpenVrSession.Dispose), re-init included.</summary>
    public void Dispose() => _session?.Dispose();
}
