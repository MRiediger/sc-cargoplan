using System.Collections.Concurrent;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Valve.VR;
using static System.FormattableString;

namespace CargoPlan.App.Vr;

/// <summary>What the session reports: connected or not, and the notice line for <c>NoticeSource.Vr</c> (null clears it).</summary>
internal sealed record VrReport(bool Connected, string? Notice);

/// <summary>The player's placement gestures (T14.3b, K1): recenter, and the place mode's press and release.</summary>
public enum VrGesture
{
    Recenter,
    BeginPlace,
    EndPlace,
}

/// <summary>
/// What the VR thread is asked to do, in order (T14.3b: recenter and the place mode next to on and off; T14.4: a change
/// from the settings window, whose offset waits in the session, the newest only).
/// </summary>
internal enum VrWish
{
    On,
    Off,
    Recenter,
    BeginPlace,
    EndPlace,
    Configure,
}

/// <summary>
/// The connection to SteamVR (T14.1, D131). A VR thread of its own owns every OpenVR call: it exists from
/// <see cref="Start"/> until the connection ends, so VR off means no thread. It connects as
/// <c>VRApplication_Background</c>, which never starts SteamVR; without SteamVR it reports and ends, with no retry timer
/// (only the next <see cref="Start"/>). <c>VREvent_Quit</c> is acknowledged and shut down on that thread at once, and the
/// report only queued, so a hung UI thread can't hold the quit (S14.0 G6: SteamVR ends a process after ≈ 5 s).
/// Placement (T14.3b): a recenter (connect, <see cref="Recenter"/>, <c>VREvent_SeatedZeroPoseReset</c>) takes the head's
/// yaw of now as the reference and applies the offset; the place mode (<see cref="BeginPlace"/> … <see cref="EndPlace"/>)
/// holds the overlay in front of the head and on release keeps it there as the new offset. The reference lives only here.
/// A change from the settings window (<see cref="Configure"/>, T14.4) applies at once, placed from that reference.
/// The feed (T14.7a) lives on this thread too: WGC never waits for the UI thread, and D3D11's immediate context wants one
/// thread. Turning off and the app's exit end with one more connect and disconnect right after the shutdown (S14.7 G7):
/// VRto3D takes every OpenVR client for the app and pauses its renderer when one disconnects later than ≈ 5 s after its
/// last app event, which froze the headset while SC ran; a disconnect inside that wait is ignored.
/// </summary>
/// <param name="report">Called on the VR thread; must queue, never wait for the UI thread (Dispatcher.InvokeAsync).</param>
/// <param name="source">
/// The window's capture (T14.7a), built on this thread when connected and disposed when the connection ends; null =
/// nothing to show. A build that throws turns VR off with <see cref="CaptureFailedText"/>.
/// </param>
/// <param name="placed">
/// The offset of a place mode's release (T14.3b), called on the VR thread; must queue like <paramref name="report"/>. Not a
/// <see cref="VrReport"/>: its null notice would clear the line (A13).
/// </param>
internal sealed class OpenVrSession(IOpenVr vr, Action<VrReport> report, VrOffset offset, Func<IVrFrameSource>? source = null, Action<VrOffset>? placed = null) : IDisposable
{
    public const string LogContext = "VR";
    public const string ThreadName = "CargoPlan VR";

    public const string NotRunningText = "VR: SteamVR is not running. Start SteamVR, then turn VR on again.";
    public const string DllMissingText = "VR: openvr_api.dll is missing or can't be loaded. Reinstall SC-CargoPlan to use VR.";
    public const string SecondInstanceText = "VR: another SC-CargoPlan already shows its overlay in SteamVR. Close it, then turn VR on again.";
    public const string ClosedText = "VR: SteamVR has closed, so VR is off. Turn it on again once SteamVR runs.";
    public const string TooLargeText = "VR: the overlay is larger than 4096 px, which SteamVR can't show. Make it smaller.";
    public const string CaptureFailedText = "VR: the window capture couldn't start, so VR is off. Details are in cargoplan.log.";

    /// <summary>How often the VR thread looks at the event queues while connected (the spike's 10 ms).</summary>
    public static readonly TimeSpan PollInterval = TimeSpan.FromMilliseconds(10);

    private static readonly TimeSpan JoinTimeout = TimeSpan.FromSeconds(3);

    /// <summary>A slider drag applies every step but logs at most one line this often, the newest (T14.4 E1).</summary>
    private static readonly TimeSpan ConfigureLogInterval = TimeSpan.FromSeconds(1);

    private readonly Lock _gate = new();
    private readonly ConcurrentQueue<VrWish> _wishes = new();
    private readonly AutoResetEvent _wake = new(false);
    private readonly VrOverlayHost _host = new(vr);

    // Under _gate.
    private Thread? _thread;
    private bool _disposed;
    private VrOffset? _requested;

    // VR thread only.
    private bool _initialized;
    private bool _connected;
    private bool _toldTooLarge;
    private VrOffset _offset = offset;
    private double _referenceYaw;
    private bool _placing;
    private VrFeed? _feed;
    private readonly ThrottledLine _configureLog = new(ConfigureLogInterval, line => AppLog.Write(LogContext, line));
    private readonly long _started = Stopwatch.GetTimestamp();

    /// <summary>Whether the VR thread exists: from <see cref="Start"/> until the connection has ended.</summary>
    internal bool IsRunning
    {
        get
        {
            lock (_gate)
            {
                return _thread is not null;
            }
        }
    }

    public static string RefusedText(string error) => $"VR: SteamVR refused the connection ({error}).";

    public void Start() => Wish(VrWish.On);

    public void Stop() => Wish(VrWish.Off);

    /// <summary>Places the overlay relative to the head's yaw of now, with the offset (T14.3b); dropped while not connected.</summary>
    public void Recenter() => Wish(VrWish.Recenter);

    /// <summary>The place mode's press: the overlay follows the head until <see cref="EndPlace"/> (T14.3b, K1).</summary>
    public void BeginPlace() => Wish(VrWish.BeginPlace);

    /// <summary>The place mode's release: the overlay stays where it is, and its offset goes to <c>placed</c>.</summary>
    public void EndPlace() => Wish(VrWish.EndPlace);

    /// <summary>
    /// A change from the settings window (T14.4): applied at once while connected, kept for the next connect otherwise.
    /// No thread is started for it (invariant 3); the newest of several waiting changes wins.
    /// </summary>
    public void Configure(VrOffset offset)
    {
        lock (_gate)
        {
            if (_disposed)
            {
                return;
            }

            _requested = offset;
            if (_thread is null)
            {
                return;
            }

            _wishes.Enqueue(VrWish.Configure);
        }

        _wake.Set();
    }

    /// <summary>Turns VR off and waits up to 3 s for the VR thread to end (app exit).</summary>
    public void Dispose()
    {
        Thread? thread;
        lock (_gate)
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            thread = _thread;
            if (thread is not null)
            {
                _wishes.Enqueue(VrWish.Off);
            }
        }

        _wake.Set();
        if (thread is not null && !thread.Join(JoinTimeout))
        {
            // A hung OpenVR call; the thread is a background thread and ends with the process.
            AppLog.Write(LogContext, Invariant($"the VR thread didn't end within {JoinTimeout.TotalSeconds:F0} s"));
            return;
        }

        _wake.Dispose();
    }

    private void Wish(VrWish wish)
    {
        lock (_gate)
        {
            // Only On starts a thread: off, a recenter or a place with no thread has nothing to act on (invariant 3).
            if (_disposed || (wish is not VrWish.On && _thread is null))
            {
                return;
            }

            _wishes.Enqueue(wish);
            if (_thread is null)
            {
                _thread = new Thread(Run) { IsBackground = true, Name = ThreadName };
                _thread.Start();
            }
        }

        _wake.Set();
    }

    private void Run()
    {
        while (true)
        {
            while (_wishes.TryDequeue(out var wish))
            {
                // Recenter and place while not connected are dropped, like a press with VR off.
                switch (wish)
                {
                    case VrWish.On when !_connected:
                        Guarded(Connect);
                        break;
                    case VrWish.Off when _connected:
                        Guarded(() => Disconnect(quit: false));
                        break;
                    case VrWish.Recenter when _connected:
                        Guarded(() => Recenter("recenter"));
                        break;
                    case VrWish.BeginPlace when _connected:
                        _placing = true;
                        AppLog.Write(LogContext, "place: held");
                        break;
                    case VrWish.EndPlace when _connected && _placing:
                        Guarded(EndPlacing);
                        break;
                    case VrWish.Configure:
                        Guarded(TakeRequested);
                        break;
                }
            }

            if (_connected)
            {
                Guarded(Poll);
            }

            _configureLog.Flush(Stopwatch.GetElapsedTime(_started));
            lock (_gate)
            {
                if (!_connected && _wishes.IsEmpty)
                {
                    _thread = null;
                    _configureLog.Flush(Stopwatch.GetElapsedTime(_started), force: true);
                    return;
                }
            }

            _wake.WaitOne(PollInterval);
        }
    }

    private void Connect()
    {
        // A change made while off counts from this connect.
        TakeRequested();
        if (!vr.TryLoad())
        {
            AppLog.Write(LogContext, $"{OpenVrApi.LibraryFile} doesn't load");
            report(new VrReport(false, DllMissingText));
            return;
        }

        var watch = Stopwatch.StartNew();
        var error = vr.Init(EVRApplicationType.VRApplication_Background);
        AppLog.Write(LogContext, Invariant($"init as background app: {error} in {watch.Elapsed.TotalMilliseconds:F1} ms"));
        if (error != EVRInitError.None)
        {
            report(new VrReport(false, error is EVRInitError.Init_NoServerForBackgroundApp ? NotRunningText : RefusedText(error.ToString())));
            return;
        }

        _initialized = true;
        var created = _host.Create();
        if (created != EVROverlayError.None)
        {
            AppLog.Write(LogContext, $"CreateOverlay: {created}");
            ShutDown(reinit: false);
            report(new VrReport(false, created is EVROverlayError.KeyInUse ? SecondInstanceText : RefusedText(created.ToString())));
            return;
        }

        Recenter("connect");
        if (source is not null && !StartFeed(source))
        {
            // Within the connect's second: inside VRto3D's wait, so no re-init (S14.7 G7).
            ShutDown(reinit: false);
            report(new VrReport(false, CaptureFailedText));
            return;
        }

        (_connected, _toldTooLarge, _placing) = (true, false, false);
        report(new VrReport(true, null));
    }

    /// <summary>
    /// Builds the capture (S14.7: 0.4–1.2 s on this thread). WinRT and D3D11 are a boundary (A6): no adapter, a window gone
    /// or a Windows without the capture throw; the reason goes to the log, the notice names the log.
    /// </summary>
    private bool StartFeed(Func<IVrFrameSource> build)
    {
        var watch = Stopwatch.StartNew();
        IVrFrameSource capture;
        try
        {
            capture = build();
        }
        catch (Exception error)
        {
            AppLog.Write(LogContext, $"the window capture couldn't start: {error}");
            return false;
        }

        _feed = new VrFeed(capture, line => AppLog.Write(LogContext, line));
        AppLog.Write(LogContext, Invariant($"capture up in {watch.Elapsed.TotalMilliseconds:F1} ms: {capture.Description}"));
        return true;
    }

    /// <summary>The head's yaw of now becomes the reference, the offset applies (D131); the log names why (T14.3b).</summary>
    private void Recenter(string cause)
    {
        var head = vr.HeadPose();
        var pose = head ?? VrPlacement.Identity;
        var place = VrPlacement.Place(pose, _offset);
        _referenceYaw = place.HeadYawDegrees;
        _host.Apply(_offset, place.Transform);
        var t = place.Transform;
        AppLog.Write(LogContext, Invariant(
            $"placed ({cause}): pose valid={head is not null} head at ({pose.m3:F3}, {pose.m7:F3}, {pose.m11:F3}) headYaw(openvr)={place.HeadYawDegrees:F1}° userYaw={_offset.YawDegrees:F1}° pitch={_offset.PitchDegrees:F1}° → overlayYaw(openvr)={place.OverlayYawDegrees:F1}° at ({t.m3:F3}, {t.m7:F3}, {t.m11:F3})"));
    }

    /// <summary>
    /// The settings window's newest offset, if it differs (T14.4): while connected applied with width and alpha, placed
    /// from the reference and the head's position of now like a release (T14.3b point 10), or held in front of the head
    /// while placing; otherwise kept for the connect. A release's offset coming back through the settings is no change.
    /// </summary>
    private void TakeRequested()
    {
        VrOffset? requested;
        lock (_gate)
        {
            (requested, _requested) = (_requested, null);
        }

        if (requested is null || requested == _offset)
        {
            return;
        }

        _offset = requested;
        if (!_connected)
        {
            return;
        }

        var head = vr.HeadPose() ?? VrPlacement.Identity;
        var place = _placing ? VrPlacement.Hold(head, _offset) : VrPlacement.Place(_referenceYaw, (head.m3, head.m7, head.m11), _offset);
        _host.Apply(_offset, place.Transform);
        _configureLog.Write(
            Invariant($"configured: userYaw={_offset.YawDegrees:F1}° pitch={_offset.PitchDegrees:F1}° distance={_offset.DistanceMeters:0.00} m height={_offset.HeightMeters:0.00} m width={_offset.WidthMeters:0.00} m opacity={_offset.Opacity:0.00}{(_placing ? " (held)" : "")}"),
            Stopwatch.GetElapsedTime(_started));
    }

    /// <summary>While held: in front of the head, every poll (T14.3b, K1). Transform only; width and alpha stay.</summary>
    private void Follow()
    {
        if (vr.HeadPose() is { } head)
        {
            _host.Move(VrPlacement.Hold(head, _offset).Transform);
        }
    }

    /// <summary>The release: the offset from the pose and the reference, applied, kept here and handed to the settings.</summary>
    private void EndPlacing()
    {
        _placing = false;
        var head = vr.HeadPose() ?? VrPlacement.Identity;
        var released = VrPlacement.Release(_referenceYaw, head, _offset);
        _offset = released.Offset;
        var place = VrPlacement.Place(_referenceYaw, (head.m3, head.m7, head.m11), _offset);
        _host.Move(place.Transform);
        AppLog.Write(LogContext, Invariant(
            $"place: released at headYaw(openvr)={VrPlacement.HeadYawDegrees(head):F1}° reference={_referenceYaw:F1}° → userYaw={_offset.YawDegrees:F1}° pitch={_offset.PitchDegrees:F1}°{(released.Clamped ? " (clamped to the settings' ranges)" : "")}"));
        placed?.Invoke(_offset);
    }

    private void Poll()
    {
        // The system's queue first: a quit wins over a picture that has just loaded.
        while (vr.PollSystem() is { } type)
        {
            switch (type)
            {
                case EVREventType.VREvent_Quit:
                    Disconnect(quit: true);
                    return;

                // Under VRto3D 13–18 s after the connect, from a source not known (S14.0 open point 1): the seated origin
                // moved, so the place is taken again from the new pose, as a recenter would (T14.3b).
                case EVREventType.VREvent_SeatedZeroPoseReset:
                    Recenter("seated zero pose reset");
                    break;
                case EVREventType.VREvent_StandingZeroPoseReset:
                    AppLog.Write(LogContext, "standing zero pose reset: nothing to do, the overlay is placed seated");
                    break;
            }
        }

        if (_placing)
        {
            Follow();
        }

        _host.Poll();
        if (_feed is null)
        {
            return;
        }

        _feed.Pump(_host, Stopwatch.GetElapsedTime(_started));

        // The feed's state reaches the notice only from here, so nothing of it follows a quit's hint (A13).
        if (_feed.TooLarge != _toldTooLarge)
        {
            _toldTooLarge = _feed.TooLarge;
            report(new VrReport(true, _toldTooLarge ? TooLargeText : null));
        }
    }

    private void Disconnect(bool quit)
    {
        var watch = Stopwatch.StartNew();
        if (quit)
        {
            vr.AcknowledgeQuit();
        }

        // SteamVR closing leaves nobody to connect to; the player's off and the app's exit get the re-init (S14.7 G7).
        ShutDown(reinit: !quit);
        AppLog.Write(LogContext, Invariant($"{(quit ? "VREvent_Quit acknowledged and shut down" : "turned off")} in {watch.Elapsed.TotalMilliseconds:F1} ms"));
        report(new VrReport(false, quit ? ClosedText : null));
    }

    private void ShutDown(bool reinit)
    {
        DisposeFeed();
        _host.Destroy();
        vr.Shutdown();
        (_initialized, _connected, _placing) = (false, false, false);
        if (reinit)
        {
            ReInit();
        }
    }

    /// <summary>
    /// One more connect and disconnect right after the shutdown (S14.7 G7, exit variant "reinit": 89.6 ms, no freeze, the
    /// renderer paused ≈ 77 ms): VRto3D ignores a disconnect within ≈ 5 s of an app event, and the connect is one. No
    /// overlay, no wait constant. A refusal (SteamVR gone meanwhile) is only logged.
    /// </summary>
    private void ReInit()
    {
        var watch = Stopwatch.StartNew();
        var error = vr.Init(EVRApplicationType.VRApplication_Background);
        if (error == EVRInitError.None)
        {
            vr.Shutdown();
        }

        AppLog.Write(LogContext, Invariant($"re-init: {error} in {watch.Elapsed.TotalMilliseconds:F1} ms"));
    }

    private void DisposeFeed()
    {
        var feed = _feed;
        _feed = null;
        try
        {
            feed?.Dispose();
        }
        catch (Exception error)
        {
            // WinRT and D3D11 are a boundary (A6): a failed release must not keep the session from shutting down.
            AppLog.Write(LogContext, $"the window capture didn't close cleanly: {error}");
        }
    }

    /// <summary>
    /// OpenVR is a boundary (A6): a DLL that loads but lacks or breaks an entry point fails on its first call. Our own
    /// English line, not the exception's text, which Windows localises (S14.0 G6).
    /// </summary>
    private void Guarded(Action action)
    {
        try
        {
            action();
        }
        catch (Exception error) when (error is DllNotFoundException or EntryPointNotFoundException or BadImageFormatException)
        {
            Fail(error, DllMissingText);
        }
        catch (SEHException error)
        {
            Fail(error, RefusedText(nameof(SEHException)));
        }
    }

    private void Fail(Exception error, string notice)
    {
        AppLog.Write(LogContext, error);
        if (_initialized)
        {
            try
            {
                ShutDown(reinit: false);
            }
            catch (Exception again) when (again is DllNotFoundException or EntryPointNotFoundException or BadImageFormatException or SEHException)
            {
                AppLog.Write(LogContext, again);
            }
        }

        (_initialized, _connected, _placing) = (false, false, false);
        DisposeFeed();
        report(new VrReport(false, notice));
    }
}
