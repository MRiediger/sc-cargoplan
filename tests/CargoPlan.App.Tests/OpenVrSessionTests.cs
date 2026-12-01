using System.Collections.Concurrent;
using System.Diagnostics;
using System.Runtime.InteropServices;
using CargoPlan.App.Vr;
using Valve.VR;

namespace CargoPlan.App.Tests;

// T14.1, D131: the session's state machine and its VR thread, without SteamVR; T14.7a: with the WGC feed on that thread,
// one overlay, and a re-init on every disconnect of the player's (S14.7 G7: VRto3D pauses its renderer otherwise).
public sealed class OpenVrSessionTests : IDisposable
{
    private static readonly string Key = VrOverlayHost.Key;

    private static readonly string[] Connected =
    [
        "TryLoad", "Init VRApplication_Background", $"Create {Key}", "Flag 1 IsPremultiplied True", "HeadPose",
        "Width 1 0.6", "Alpha 1 1", "Transform 1",
    ];

    // VR off and app exit: a connect right after the shutdown, inside VRto3D's wait after an app event (S14.7 G7).
    private static readonly string[] Off = ["Destroy 1", "Shutdown", "Init VRApplication_Background", "Shutdown"];

    // SteamVR closing: no re-init, there is nobody left to talk to.
    private static readonly string[] Down = ["Destroy 1", "Shutdown"];

    private readonly FakeOpenVr _vr = new();
    private readonly ConcurrentQueue<VrReport> _reports = new();
    private readonly ConcurrentQueue<VrOffset> _placed = new();
    private readonly FakeFrameSource _source = new();
    private readonly ConcurrentQueue<int> _builds = new();
    private readonly OpenVrSession _session;

    public OpenVrSessionTests() => _session = new OpenVrSession(_vr, _reports.Enqueue, VrOffset.Default, Build, _placed.Enqueue);

    /// <summary>Thrown by the next build of the source, like a capture that can't start.</summary>
    private Exception? BuildThrows { get; set; }

    public void Dispose() => _session.Dispose();

    [Fact]
    public void Turning_on_connects_as_a_background_app_with_one_overlay_and_the_first_frame_shows()
    {
        // Successor of "…two_overlays_and_the_first_frame_in_A" (T14.2): one overlay, shown with its first texture.
        _source.Arrive(4, 2);

        _session.Start();

        WaitFor(() => _vr.Calls.Contains("Show 1"));
        _reports.Should().Contain(new VrReport(true, null));
        _vr.Calls.Should().Equal([.. Connected, "Texture 1 101", "Show 1"]);
    }

    [Fact]
    public void The_next_frame_goes_up_into_the_same_overlay()
    {
        // Successor of "The_next_frame_waits_for_the_load_and_then_flips_to_B" (T14.2).
        _source.Arrive(4, 2);
        Connect();
        WaitFor(() => _vr.Calls.Contains("Show 1"));

        _source.Arrive(5, 2);

        WaitFor(() => _vr.Calls.Contains("Texture 1 102"));
        _vr.Calls.Skip(Connected.Length).Should().Equal("Texture 1 101", "Show 1", "Texture 1 102");
    }

    [Fact]
    public void The_source_is_built_used_and_disposed_on_the_VR_thread()
    {
        // Successor of "Feed_and_session_keep_their_threads_apart" (T14.2): D3D11's immediate context isn't thread-safe,
        // so one thread owns it and every OpenVR call (S14.7).
        _source.Arrive(4, 2);
        Connect();
        WaitFor(() => _vr.Calls.Contains("Show 1"));

        _session.Stop();
        WaitFor(() => !_session.IsRunning);

        _vr.Threads.Should().ContainSingle().Which.Should().NotBe(Environment.CurrentManagedThreadId);
        _builds.Should().Equal(_vr.Threads[0]);
        _source.Threads.Distinct().Should().Equal(_vr.Threads[0]);
        _source.Disposed.Should().BeTrue();
    }

    [Fact]
    public void A_window_above_4096_px_gives_a_notice_once_and_clears_it_when_it_fits()
    {
        _source.Arrive(5000, 10);
        Connect();

        WaitFor(() => _reports.Contains(new VrReport(true, OpenVrSession.TooLargeText)));
        Thread.Sleep(10 * (int)OpenVrSession.PollInterval.TotalMilliseconds);
        _reports.Should().Equal(new VrReport(true, null), new VrReport(true, OpenVrSession.TooLargeText));

        _source.Arrive(4, 2);

        WaitFor(() => _reports.Last() == new VrReport(true, null));
    }

    [Fact]
    public void After_a_quit_the_closed_hint_stays_although_the_window_was_too_large()
    {
        // A13: errors may vanish, hints must stay. The feed's state reaches the notice only through the VR thread.
        _source.Arrive(5000, 10);
        Connect();
        WaitFor(() => _reports.Contains(new VrReport(true, OpenVrSession.TooLargeText)));

        _vr.SystemEvents.Enqueue(EVREventType.VREvent_Quit);
        WaitFor(() => !_session.IsRunning);

        _reports.Last().Should().Be(new VrReport(false, OpenVrSession.ClosedText));
    }

    [Fact]
    public void Turning_off_disposes_the_source()
    {
        // Successor of "Turning_off_stops_the_feed" (T14.2).
        Connect();

        _session.Stop();

        WaitFor(() => _source.Disposed);
    }

    [Fact]
    public void Without_SteamVR_no_source_is_built()
    {
        // Successor of "Without_SteamVR_the_feed_never_starts" (T14.2).
        _vr.InitResult = EVRInitError.Init_NoServerForBackgroundApp;

        _session.Start();
        WaitFor(() => !_reports.IsEmpty && !_session.IsRunning);

        _builds.Should().BeEmpty();
    }

    [Fact]
    public void A_capture_that_cannot_start_turns_vr_off_with_a_notice()
    {
        // WinRT and D3D11 are a boundary (A6): no device, no capture item. Within a second of the connect, inside VRto3D's
        // wait, so no re-init (S14.7 G7).
        BuildThrows = new COMException("no adapter", unchecked((int)0x887A0004));

        _session.Start();

        WaitFor(() => !_reports.IsEmpty && !_session.IsRunning);
        _reports.Should().Equal(new VrReport(false, OpenVrSession.CaptureFailedText));
        _vr.Calls.Should().Equal([.. Connected, .. Down]);
        TestLog.Text().Should().Contain("no adapter");
    }

    [Fact]
    public void Every_call_runs_on_one_thread_of_its_own()
    {
        _session.Start();
        WaitFor(() => _reports.Contains(new VrReport(true, null)));
        _session.Stop();
        WaitFor(() => !_session.IsRunning);

        _vr.Threads.Should().ContainSingle().Which.Should().NotBe(Environment.CurrentManagedThreadId);
    }

    [Fact]
    public void Quit_acknowledges_destroys_the_overlay_and_shuts_down_without_a_re_init()
    {
        Connect();

        _vr.SystemEvents.Enqueue(EVREventType.VREvent_Quit);

        WaitFor(() => !_session.IsRunning);
        _vr.Calls.Should().Equal([.. Connected, "AcknowledgeQuit", .. Down]);
        _reports.Last().Should().Be(new VrReport(false, OpenVrSession.ClosedText));
        _source.Disposed.Should().BeTrue();
    }

    [Fact]
    public void Turning_on_again_after_a_quit_connects_in_the_same_session()
    {
        Connect();
        _vr.SystemEvents.Enqueue(EVREventType.VREvent_Quit);
        WaitFor(() => !_session.IsRunning);

        _session.Start();

        WaitFor(() => _reports.Last() == new VrReport(true, null));
        _vr.Calls.Count(c => c == "Init VRApplication_Background").Should().Be(2);
        _builds.Should().HaveCount(2);
    }

    [Fact]
    public void A_quit_is_acknowledged_within_a_second_while_the_ui_thread_is_blocked()
    {
        // S14.0 G6: SteamVR ends a process that doesn't acknowledge within ≈ 5 s. The report reaches a blocked UI thread
        // like Dispatcher.InvokeAsync: queued, never waited for. The UI thread is a thread of its own with a queue, not a
        // pool thread per report: blocked pool threads starved under parallel tests (CI run 46613823758 on main waited 5 s
        // for the second report).
        using var ui = new ManualResetEventSlim();
        using var queue = new BlockingCollection<VrReport>();
        var uiThread = new Thread(() =>
        {
            ui.Wait();
            foreach (var report in queue.GetConsumingEnumerable())
            {
                _reports.Enqueue(report);
            }
        })
        { IsBackground = true, Name = "blocked UI thread" };
        uiThread.Start();
        using var session = new OpenVrSession(_vr, queue.Add, VrOffset.Default);
        session.Start();
        WaitFor(() => _vr.Calls.Contains("Transform 1"));

        var watch = Stopwatch.StartNew();
        _vr.SystemEvents.Enqueue(EVREventType.VREvent_Quit);
        WaitFor(() => _vr.Calls.Contains("Shutdown"));

        watch.ElapsedMilliseconds.Should().BeLessThan(1000);
        _reports.Should().BeEmpty();
        ui.Set();
        WaitFor(() => _reports.Count == 2);
        queue.CompleteAdding();
        uiThread.Join();
    }

    [Fact]
    public void Without_SteamVR_it_stays_off_with_a_notice_and_creates_nothing()
    {
        _vr.InitResult = EVRInitError.Init_NoServerForBackgroundApp;

        _session.Start();

        WaitFor(() => !_reports.IsEmpty && !_session.IsRunning);
        _reports.Should().Equal(new VrReport(false, OpenVrSession.NotRunningText));
        _vr.Calls.Should().Equal("TryLoad", "Init VRApplication_Background");
    }

    [Fact]
    public void A_missing_dll_stays_off_with_its_own_notice()
    {
        _vr.Loadable = false;

        _session.Start();

        WaitFor(() => !_reports.IsEmpty && !_session.IsRunning);
        _reports.Should().Equal(new VrReport(false, OpenVrSession.DllMissingText));
        _vr.Calls.Should().Equal("TryLoad");
    }

    [Theory]
    [InlineData(typeof(DllNotFoundException))]
    [InlineData(typeof(EntryPointNotFoundException))]
    [InlineData(typeof(BadImageFormatException))]
    public void A_dll_that_fails_on_the_first_call_gives_the_same_notice(Type error)
    {
        // The exception text is localised by Windows (S14.0 G6): our own English line instead.
        _vr.InitThrows = (Exception)Activator.CreateInstance(error)!;

        _session.Start();

        WaitFor(() => !_reports.IsEmpty && !_session.IsRunning);
        _reports.Should().Equal(new VrReport(false, OpenVrSession.DllMissingText));
    }

    [Fact]
    public void A_second_instance_gets_key_in_use_and_shuts_down()
    {
        _vr.CreateResults[Key] = EVROverlayError.KeyInUse;

        _session.Start();

        WaitFor(() => !_reports.IsEmpty && !_session.IsRunning);
        _reports.Should().Equal(new VrReport(false, OpenVrSession.SecondInstanceText));
        _vr.Calls.Should().Equal("TryLoad", "Init VRApplication_Background", $"Create {Key}", "Shutdown");
    }

    [Fact]
    public void Any_other_refusal_names_the_error()
    {
        _vr.InitResult = EVRInitError.Init_HmdNotFound;

        _session.Start();

        WaitFor(() => !_reports.IsEmpty && !_session.IsRunning);
        _reports.Should().Equal(new VrReport(false, OpenVrSession.RefusedText("Init_HmdNotFound")));
    }

    [Fact]
    public void Turning_off_shuts_down_connects_once_more_and_clears_the_notice()
    {
        // S14.7 G7: a disconnect later than ≈ 5 s after VRto3D's last app event pauses its renderer while SC runs; one
        // more connect and disconnect right after the shutdown falls inside that wait (Exit variant "reinit").
        Connect();

        _session.Stop();

        WaitFor(() => !_session.IsRunning);
        _vr.Calls.Should().Equal([.. Connected, .. Off]);
        _reports.Last().Should().Be(new VrReport(false, null));
        TestLog.Text().Should().Contain("re-init: None");
    }

    [Fact]
    public void A_refused_re_init_is_only_logged()
    {
        Connect();
        _vr.InitResults.Enqueue(EVRInitError.Init_NoServerForBackgroundApp);

        _session.Stop();

        WaitFor(() => !_session.IsRunning);
        _vr.Calls.Should().Equal([.. Connected, "Destroy 1", "Shutdown", "Init VRApplication_Background"]);
        _reports.Last().Should().Be(new VrReport(false, null));
        TestLog.Text().Should().Contain("re-init: Init_NoServerForBackgroundApp");
    }

    [Fact]
    public void Never_turned_on_it_calls_nothing_and_has_no_thread()
    {
        // Invariant 3: VR off = no OpenVR call, no thread, no capture.
        _session.Stop();
        _session.Dispose();

        _vr.Calls.Should().BeEmpty();
        _reports.Should().BeEmpty();
        _builds.Should().BeEmpty();
        _session.IsRunning.Should().BeFalse();
    }

    [Fact]
    public void Dispose_while_connected_shuts_down_with_a_re_init_before_it_returns()
    {
        // App exit with VR on: the case of the freeze in S14.7 G7.
        Connect();

        _session.Dispose();

        _session.IsRunning.Should().BeFalse();
        _vr.Calls.Should().Equal([.. Connected, .. Off]);
        _source.Disposed.Should().BeTrue();
    }

    // T14.3b: recenter (connect, key, seated reset) = reference yaw from the head now plus the stored offset; place (K1) =
    // head-locked while held, the offset from the pose on release.

    [Fact]
    public void A_recenter_places_the_overlay_with_the_head_pose_of_now()
    {
        Connect();
        var head = VrPoses.Pose(40, at: (0.2f, 1.1f, -0.1f));
        _vr.Head = head;

        _session.Recenter();

        var expected = VrPlacement.Place(head, VrOffset.Default).Transform;
        WaitFor(() => Placed(expected));
        _vr.Calls.Count(c => c == "HeadPose").Should().Be(2);
    }

    [Fact]
    public void A_recenter_while_off_starts_no_thread_and_calls_nothing()
    {
        _session.Recenter();
        _session.BeginPlace();
        _session.EndPlace();

        _session.IsRunning.Should().BeFalse();
        _vr.Calls.Should().BeEmpty();
        _placed.Should().BeEmpty();
    }

    [Fact]
    public void A_seated_zero_pose_reset_places_again_with_the_new_pose()
    {
        // S14.0 open point 1: under VRto3D the reset comes 13–18 s after the connect and moves the seated origin.
        _vr.Head = VrPoses.Pose(0, at: (0f, 1.6f, 0f));
        Connect();
        var after = VrPoses.Pose(-15);
        _vr.Head = after;

        _vr.SystemEvents.Enqueue(EVREventType.VREvent_SeatedZeroPoseReset);

        WaitFor(() => Placed(VrPlacement.Place(after, VrOffset.Default).Transform));
    }

    [Fact]
    public void A_standing_zero_pose_reset_places_nothing()
    {
        Connect();

        _vr.SystemEvents.Enqueue(EVREventType.VREvent_StandingZeroPoseReset);
        _vr.SystemEvents.Enqueue(EVREventType.VREvent_Quit);

        WaitFor(() => !_session.IsRunning);
        _vr.Calls.Should().Equal([.. Connected, "AcknowledgeQuit", .. Down]);
    }

    [Fact]
    public void After_a_quit_a_reset_in_the_same_poll_places_nothing()
    {
        Connect();

        _vr.SystemEvents.Enqueue(EVREventType.VREvent_Quit);
        _vr.SystemEvents.Enqueue(EVREventType.VREvent_SeatedZeroPoseReset);

        WaitFor(() => !_session.IsRunning);
        _vr.Calls.Should().Equal([.. Connected, "AcknowledgeQuit", .. Down]);
    }

    [Fact]
    public void Held_the_overlay_follows_the_head()
    {
        Connect();
        _session.BeginPlace();

        var first = VrPoses.Pose(25, pitch: 10);
        _vr.Head = first;
        WaitFor(() => Placed(VrPlacement.Hold(first, VrOffset.Default).Transform));

        var second = VrPoses.Pose(-50, pitch: -20, at: (0.1f, 0.2f, 0f));
        _vr.Head = second;
        WaitFor(() => Placed(VrPlacement.Hold(second, VrOffset.Default).Transform));
        _placed.Should().BeEmpty("only the release stores the place");
    }

    [Fact]
    public void Released_the_offset_is_the_pose_minus_the_reference_and_a_recenter_brings_it_back()
    {
        _vr.Head = VrPoses.Pose(10);
        Connect();
        _session.BeginPlace();
        var there = VrPoses.Pose(-30, pitch: -12);
        _vr.Head = there;
        WaitFor(() => Placed(VrPlacement.Hold(there, VrOffset.Default).Transform));

        _session.EndPlace();

        // The reference is the yaw read back from the connect's pose, which went through float.
        var released = VrPlacement.Release(VrPlacement.HeadYawDegrees(VrPoses.Pose(10)), there, VrOffset.Default).Offset;
        WaitFor(() => !_placed.IsEmpty);
        _placed.Should().ContainSingle().Which.Should().Be(released);
        WaitFor(() => Placed(VrPlacement.Hold(there, VrOffset.Default).Transform));

        // Recentered with a third pose: the same place relative to the head, from the new offset.
        var third = VrPoses.Pose(70, at: (0f, 0.1f, 0.3f));
        _vr.Head = third;
        _session.Recenter();
        WaitFor(() => Placed(VrPlacement.Place(third, released).Transform));
    }

    [Fact]
    public void A_release_beyond_the_ranges_stores_the_clamped_offset()
    {
        _vr.Head = VrPoses.Pose(0);
        Connect();
        _session.BeginPlace();
        _vr.Head = VrPoses.Pose(-120, pitch: 75);
        WaitFor(() => _vr.Calls.Count(c => c == "HeadPose") > 2);

        _session.EndPlace();

        WaitFor(() => !_placed.IsEmpty);
        _placed.Single().YawDegrees.Should().BeApproximately(90, 1e-4);
        _placed.Single().PitchDegrees.Should().BeApproximately(60, 1e-4);
    }

    [Fact]
    public void A_release_without_a_press_does_nothing()
    {
        Connect();

        _session.EndPlace();
        _session.Recenter();

        WaitFor(() => _vr.Calls.Count(c => c == "HeadPose") == 2);
        Thread.Sleep(10 * (int)OpenVrSession.PollInterval.TotalMilliseconds);
        _placed.Should().BeEmpty();
        _vr.Calls.Count(c => c == "HeadPose").Should().Be(2, "no hold follows the head");
    }

    [Fact]
    public void Turning_off_while_held_stores_nothing_and_ends_the_hold()
    {
        Connect();
        _session.BeginPlace();
        WaitFor(() => _vr.Calls.Count(c => c == "HeadPose") > 2);

        _session.Stop();
        WaitFor(() => !_session.IsRunning);
        _session.EndPlace();

        _placed.Should().BeEmpty();

        // On again: placed once from the stored offset, no hold.
        var head = VrPoses.Pose(30);
        _vr.Head = head;
        var calls = _vr.Calls.Count;
        Connect();
        WaitFor(() => Placed(VrPlacement.Place(head, VrOffset.Default).Transform));
        Thread.Sleep(10 * (int)OpenVrSession.PollInterval.TotalMilliseconds);
        _vr.Calls.Skip(calls).Count(c => c == "HeadPose").Should().Be(1);
    }

    // T14.4: the settings window's changes apply at once (Configure), from the reference of the last recenter.

    [Fact]
    public void A_change_while_connected_sets_width_and_alpha_and_places_from_the_reference_with_the_head_of_now()
    {
        _vr.Head = VrPoses.Pose(10);
        Connect();
        var now = VrPoses.Pose(-40, at: (0.1f, 0.2f, 0f));
        _vr.Head = now;
        var offset = VrOffset.Default with { YawDegrees = -20, DistanceMeters = 2, WidthMeters = 0.8, Opacity = 0.5 };

        _session.Configure(offset);

        // The reference stays the connect's (no recenter); the position is the head's of now, as on a release (T14.3b).
        var expected = VrPlacement.Place(VrPlacement.HeadYawDegrees(VrPoses.Pose(10)), (0.1, 0.2, 0), offset).Transform;
        WaitFor(() => Placed(expected));
        _vr.Calls.Skip(Connected.Length).Should().Contain(["Width 1 0.8", "Alpha 1 0.5"]);
        _placed.Should().BeEmpty("a change from the window is stored by the window");
    }

    [Fact]
    public void A_change_while_held_moves_the_hold_with_the_new_distance()
    {
        Connect();
        _session.BeginPlace();
        var head = VrPoses.Pose(15, pitch: 5);
        _vr.Head = head;
        var offset = VrOffset.Default with { DistanceMeters = 2.5, HeightMeters = 0.2 };

        _session.Configure(offset);

        WaitFor(() => Placed(VrPlacement.Hold(head, offset).Transform));
        _session.EndPlace();
        WaitFor(() => !_placed.IsEmpty);
        _placed.Single().DistanceMeters.Should().Be(2.5, "the release keeps the window's distance");
    }

    [Fact]
    public void A_change_while_off_starts_no_thread_and_the_next_connect_uses_it()
    {
        var offset = VrOffset.Default with { WidthMeters = 0.8, Opacity = 0.5 };

        _session.Configure(offset);

        _session.IsRunning.Should().BeFalse();
        _vr.Calls.Should().BeEmpty();

        var head = VrPoses.Pose(20);
        _vr.Head = head;
        Connect();
        _vr.Calls.Take(Connected.Length).Should().Equal(
            "TryLoad", "Init VRApplication_Background", $"Create {Key}", "Flag 1 IsPremultiplied True", "HeadPose",
            "Width 1 0.8", "Alpha 1 0.5", "Transform 1");
        Placed(VrPlacement.Place(head, offset).Transform).Should().BeTrue();
    }

    [Fact]
    public void The_same_offset_again_does_nothing()
    {
        // A release's offset comes back from the settings through VrChanged: no second placement.
        Connect();
        var calls = _vr.Calls.Count;
        var head = VrPoses.Pose(-25);
        _vr.Head = head;

        _session.Configure(VrOffset.Default);
        _session.Recenter();

        WaitFor(() => Placed(VrPlacement.Place(head, VrOffset.Default).Transform));
        Thread.Sleep(10 * (int)OpenVrSession.PollInterval.TotalMilliseconds);
        _vr.Calls.Skip(calls).Should().Equal("HeadPose", "Width 1 0.6", "Alpha 1 1", "Transform 1");
    }

    [Fact]
    public void The_newest_change_wins_and_its_line_reaches_the_log()
    {
        // E1 of the T14.4 approval: every step of a drag applies, the log keeps at most one line a second, the last one.
        Connect();

        _session.Configure(VrOffset.Default with { WidthMeters = 0.71 });
        _session.Configure(VrOffset.Default with { WidthMeters = 0.72 });
        _session.Configure(VrOffset.Default with { WidthMeters = 0.73 });

        WaitFor(() => _vr.Calls.Contains("Width 1 0.73"));
        WaitFor(() => TestLog.Text().Contains("width=0.73 m", StringComparison.Ordinal));
    }

    // The newest overlay is the live one: a reconnect makes a new handle, and the old one keeps its last transform (T14.5:
    // checking fixed handles passed a reconnect only while 30° right of a head at 30° matched the old hold).
    private bool Placed(HmdMatrix34_t expected) =>
        !_vr.Transforms.IsEmpty && VrPoses.Near(_vr.Transforms[_vr.Transforms.Keys.Max()], expected);

    private IVrFrameSource Build()
    {
        _builds.Enqueue(Environment.CurrentManagedThreadId);
        return BuildThrows is { } error ? throw error : _source;
    }

    private void Connect()
    {
        _session.Start();
        WaitFor(() => _reports.Contains(new VrReport(true, null)));
    }

    private static void WaitFor(Func<bool> condition)
    {
        var watch = Stopwatch.StartNew();
        while (!condition())
        {
            watch.Elapsed.Should().BeLessThan(TimeSpan.FromSeconds(5), "the VR thread should have got there");
            Thread.Sleep(5);
        }
    }
}
