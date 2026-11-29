using System.Collections.Concurrent;
using System.Diagnostics;
using CargoPlan.App.Vr;
using Valve.VR;

namespace CargoPlan.App.Tests;

// T14.1, D131: the session's state machine and its VR thread, without SteamVR; T14.2: with the feed.
public sealed class OpenVrSessionTests : IDisposable
{
    private const string A = "cargoplan.vr.a";
    private const string B = "cargoplan.vr.b";

    private static readonly string[] Connected =
    [
        "TryLoad", "Init VRApplication_Background", $"Create {A}", $"Create {B}", "HeadPose",
        "Width 1 0.6", "Alpha 1 1", "Transform 1", "Width 2 0.6", "Alpha 2 1", "Transform 2",
    ];

    private static readonly string[] Down = ["Destroy 1", "Destroy 2", "Shutdown"];

    private readonly FakeOpenVr _vr = new();
    private readonly ConcurrentQueue<VrReport> _reports = new();
    private readonly ConcurrentQueue<VrOffset> _placed = new();

    // Unchanged by default: no upload, so the call lists stay those of T14.1 unless a test hands over a frame.
    private readonly FakeCapture _capture = new() { Otherwise = VrShotKind.Unchanged };
    private readonly VrFeed _feed;
    private readonly OpenVrSession _session;

    public OpenVrSessionTests()
    {
        _feed = _capture.Feed();
        _session = new OpenVrSession(_vr, _reports.Enqueue, VrOffset.Default, _feed, _placed.Enqueue);
    }

    public void Dispose()
    {
        _capture.Block?.Set();
        _session.Dispose();
    }

    [Fact]
    public void Turning_on_connects_as_a_background_app_with_two_overlays_and_the_first_frame_in_A()
    {
        // Successor of "…and_the_test_image_in_A" (T14.1): the feed's first frame instead of the test picture.
        _capture.Next.Enqueue(VrShotKind.Captured);

        _session.Start();

        WaitFor(() => _vr.Calls.Contains("Raw 1 4x2"));
        _reports.Should().Contain(new VrReport(true, null));
        _vr.Calls.Should().Equal([.. Connected, "Raw 1 4x2"]);
        _feed.IsRunning.Should().BeTrue();

        // A shows only after its image has loaded (SetOverlayRaw is asynchronous, S14.0).
        _vr.Overlay(1, EVREventType.VREvent_ImageLoaded);
        WaitFor(() => _vr.Calls.Contains("Show 1"));
        _vr.Calls.Should().Equal([.. Connected, "Raw 1 4x2", "Show 1"]);
    }

    [Fact]
    public void The_next_frame_waits_for_the_load_and_then_flips_to_B()
    {
        _capture.Otherwise = VrShotKind.Captured;
        Connect();
        WaitFor(() => _vr.Calls.Contains("Raw 1 4x2"));

        // The start's second capture is ready, but A hasn't loaded yet: nothing goes to B before that.
        Thread.Sleep(VrFeed.TrailingDelay * 2);
        _vr.Calls.Should().NotContain("Raw 2 4x2");

        _vr.Overlay(1, EVREventType.VREvent_ImageLoaded);
        WaitFor(() => _vr.Calls.Contains("Raw 2 4x2"));
        _vr.Overlay(2, EVREventType.VREvent_ImageLoaded);
        WaitFor(() => _vr.Calls.Contains("Hide 1"));

        _vr.Calls.Skip(Connected.Length).Should().Equal("Raw 1 4x2", "Show 1", "Raw 2 4x2", "Show 2", "Hide 1");
    }

    [Fact]
    public void Feed_and_session_keep_their_threads_apart()
    {
        // D131: the capture thread makes no OpenVR call, the VR thread no capture.
        _capture.Next.Enqueue(VrShotKind.Captured);
        Connect();
        WaitFor(() => _vr.Calls.Contains("Raw 1 4x2"));

        _vr.Threads.Should().ContainSingle();
        _capture.Captures.Select(c => c.Thread).Distinct().Should().ContainSingle().Which.Should().NotBe(_vr.Threads[0]);
    }

    [Fact]
    public void A_window_above_4096_px_gives_a_notice_once_and_clears_it_when_it_fits()
    {
        _capture.Otherwise = VrShotKind.TooLarge;
        Connect();

        WaitFor(() => _reports.Contains(new VrReport(true, OpenVrSession.TooLargeText)));
        Thread.Sleep(VrFeed.TrailingDelay * 2);
        _reports.Should().Equal(new VrReport(true, null), new VrReport(true, OpenVrSession.TooLargeText));

        _capture.Otherwise = VrShotKind.Unchanged;
        _feed.MarkDirty(VrFrameStyle.None);

        WaitFor(() => _reports.Last() == new VrReport(true, null));
    }

    [Fact]
    public void After_a_quit_the_closed_hint_stays_although_the_window_was_too_large()
    {
        // A13: errors may vanish, hints must stay. The feed's state reaches the notice only through the VR thread.
        _capture.Otherwise = VrShotKind.TooLarge;
        Connect();
        WaitFor(() => _reports.Contains(new VrReport(true, OpenVrSession.TooLargeText)));

        _vr.SystemEvents.Enqueue(EVREventType.VREvent_Quit);
        WaitFor(() => !_session.IsRunning);
        Thread.Sleep(VrFeed.TrailingDelay * 2);

        _reports.Last().Should().Be(new VrReport(false, OpenVrSession.ClosedText));
    }

    [Fact]
    public void A_quit_is_acknowledged_within_a_second_while_the_capture_hangs()
    {
        // PrintWindow waits for the UI thread (S14.0); the VR thread must not wait for PrintWindow (D131).
        _capture.Block = new ManualResetEventSlim(false);
        Connect();
        WaitFor(() => !_capture.Captures.IsEmpty);

        var watch = Stopwatch.StartNew();
        _vr.SystemEvents.Enqueue(EVREventType.VREvent_Quit);
        WaitFor(() => _vr.Calls.Contains("Shutdown"));

        watch.ElapsedMilliseconds.Should().BeLessThan(1000);
        _feed.IsRunning.Should().BeTrue("the capture still hangs");
        _capture.Block.Set();
        WaitFor(() => !_feed.IsRunning);
    }

    [Fact]
    public void Turning_off_stops_the_feed()
    {
        Connect();
        _feed.IsRunning.Should().BeTrue();

        _session.Stop();

        WaitFor(() => !_feed.IsRunning);
    }

    [Fact]
    public void Without_SteamVR_the_feed_never_starts()
    {
        _vr.InitResult = EVRInitError.Init_NoServerForBackgroundApp;

        _session.Start();
        WaitFor(() => !_reports.IsEmpty && !_session.IsRunning);
        Thread.Sleep(50);

        _capture.Captures.Should().BeEmpty();
        _feed.IsRunning.Should().BeFalse();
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
    public void Quit_acknowledges_destroys_both_overlays_and_shuts_down()
    {
        Connect();

        _vr.SystemEvents.Enqueue(EVREventType.VREvent_Quit);

        WaitFor(() => !_session.IsRunning);
        _vr.Calls.Should().Equal([.. Connected, "AcknowledgeQuit", .. Down]);
        _reports.Last().Should().Be(new VrReport(false, OpenVrSession.ClosedText));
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
    }

    [Fact]
    public void A_quit_while_A_is_still_loading_shuts_down_and_shows_nothing()
    {
        // E2 (T14.1): SteamVR closing right after the connect; two expectations are open (ImageLoaded, Show). Since T14.2
        // with the feed's first frame instead of the test picture.
        _capture.Next.Enqueue(VrShotKind.Captured);
        Connect();
        WaitFor(() => _vr.Calls.Contains("Raw 1 4x2"));

        _vr.SystemEvents.Enqueue(EVREventType.VREvent_Quit);
        WaitFor(() => !_session.IsRunning);

        // A late ImageLoaded finds nobody listening.
        _vr.Overlay(1, EVREventType.VREvent_ImageLoaded);
        Thread.Sleep(10 * (int)OpenVrSession.PollInterval.TotalMilliseconds);
        _vr.Calls.Should().Equal([.. Connected, "Raw 1 4x2", "AcknowledgeQuit", .. Down]);
        _reports.Last().Should().Be(new VrReport(false, OpenVrSession.ClosedText));
    }

    [Fact]
    public void A_quit_is_acknowledged_within_a_second_while_the_ui_thread_is_blocked()
    {
        // S14.0 G6: SteamVR ends a process that doesn't acknowledge within ≈ 5 s. The report reaches a blocked UI thread
        // like Dispatcher.InvokeAsync: queued, never waited for.
        using var ui = new ManualResetEventSlim();
        using var session = new OpenVrSession(_vr, report => Task.Run(() => { ui.Wait(); _reports.Enqueue(report); }), VrOffset.Default);
        session.Start();
        WaitFor(() => _vr.Calls.Contains("Transform 2"));

        var watch = Stopwatch.StartNew();
        _vr.SystemEvents.Enqueue(EVREventType.VREvent_Quit);
        WaitFor(() => _vr.Calls.Contains("Shutdown"));

        watch.ElapsedMilliseconds.Should().BeLessThan(1000);
        _reports.Should().BeEmpty();
        ui.Set();
        WaitFor(() => _reports.Count == 2);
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
        _vr.CreateResults[A] = EVROverlayError.KeyInUse;

        _session.Start();

        WaitFor(() => !_reports.IsEmpty && !_session.IsRunning);
        _reports.Should().Equal(new VrReport(false, OpenVrSession.SecondInstanceText));
        _vr.Calls.Should().Equal("TryLoad", "Init VRApplication_Background", $"Create {A}", "Shutdown");
    }

    [Fact]
    public void Key_in_use_on_the_second_overlay_destroys_the_first()
    {
        _vr.CreateResults[B] = EVROverlayError.KeyInUse;

        _session.Start();

        WaitFor(() => !_reports.IsEmpty && !_session.IsRunning);
        _reports.Should().Equal(new VrReport(false, OpenVrSession.SecondInstanceText));
        _vr.Calls.Should().Equal("TryLoad", "Init VRApplication_Background", $"Create {A}", $"Create {B}", "Destroy 1", "Shutdown");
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
    public void Turning_off_shuts_down_and_clears_the_notice()
    {
        Connect();

        _session.Stop();

        WaitFor(() => !_session.IsRunning);
        _vr.Calls.Should().Equal([.. Connected, .. Down]);
        _reports.Last().Should().Be(new VrReport(false, null));
    }

    [Fact]
    public void Never_turned_on_it_calls_nothing_and_has_no_thread()
    {
        // Invariant 3: VR off = no OpenVR call, no thread.
        _session.Stop();
        _session.Dispose();

        _vr.Calls.Should().BeEmpty();
        _reports.Should().BeEmpty();
        _session.IsRunning.Should().BeFalse();
    }

    [Fact]
    public void Dispose_while_connected_shuts_down_before_it_returns()
    {
        Connect();

        _session.Dispose();

        _session.IsRunning.Should().BeFalse();
        _vr.Calls.Should().Equal([.. Connected, .. Down]);
    }

    // T14.3b: recenter (connect, key, seated reset) = reference yaw from the head now plus the stored offset; place (K1) =
    // head-locked while held, the offset from the pose on release.

    [Fact]
    public void A_recenter_places_both_overlays_with_the_head_pose_of_now()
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
        _vr.Calls.Skip(Connected.Length).Should().Contain(["Width 1 0.8", "Alpha 1 0.5", "Width 2 0.8", "Alpha 2 0.5"]);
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
            "TryLoad", "Init VRApplication_Background", $"Create {A}", $"Create {B}", "HeadPose",
            "Width 1 0.8", "Alpha 1 0.5", "Transform 1", "Width 2 0.8", "Alpha 2 0.5", "Transform 2");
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
        _vr.Calls.Skip(calls).Should().Equal("HeadPose", "Width 1 0.6", "Alpha 1 1", "Transform 1", "Width 2 0.6", "Alpha 2 1", "Transform 2");
    }

    [Fact]
    public void The_newest_change_wins_and_its_line_reaches_the_log()
    {
        // E1 of the T14.4 approval: every step of a drag applies, the log keeps at most one line a second, the last one.
        Connect();

        _session.Configure(VrOffset.Default with { WidthMeters = 0.71 });
        _session.Configure(VrOffset.Default with { WidthMeters = 0.72 });
        _session.Configure(VrOffset.Default with { WidthMeters = 0.73 });

        WaitFor(() => _vr.Calls.Contains("Width 2 0.73"));
        WaitFor(() => TestLog.Text().Contains("width=0.73 m", StringComparison.Ordinal));
    }

    // The two newest overlays are the live ones: a reconnect makes new handles (3 and 4), and 1 and 2 keep their last
    // transform (T14.5: checking 1 and 2 passed a reconnect only while 30° right of a head at 30° matched the old hold).
    private bool Placed(HmdMatrix34_t expected)
    {
        ulong[] live = [.. _vr.Transforms.Keys.OrderDescending().Take(2)];
        return live.Length == 2 && live.All(handle => VrPoses.Near(_vr.Transforms[handle], expected));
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
