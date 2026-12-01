using System.Collections.Concurrent;
using System.Runtime.InteropServices;
using CargoPlan.App.Vr;
using Valve.VR;

namespace CargoPlan.App.Tests;

// T14.7a, D131: the feed pumped by the VR thread, without a thread or a window. WGC delivers a frame only on a change
// (S14.7 G6), so the feed needs no dirty signal; it drains on every poll and uploads the newest frame at most every 100 ms
// (G3 of T14.2), so the last frame of a burst still goes up. Successors of the capture thread's tests (T14.2).
public sealed class VrFeedTests
{
    private static readonly TimeSpan Window = TimeSpan.FromSeconds(1);

    private readonly FakeOpenVr _vr = new();
    private readonly FakeFrameSource _source = new();
    private readonly ConcurrentQueue<string> _log = new();
    private readonly VrOverlayHost _host;
    private readonly VrFeed _feed;

    public VrFeedTests()
    {
        _host = new VrOverlayHost(_vr);
        _host.Create().Should().Be(EVROverlayError.None);
        _feed = new VrFeed(_source, _log.Enqueue, Window);
    }

    [Fact]
    public void The_first_frame_goes_up_at_once_and_shows_the_overlay()
    {
        _source.Arrive(4, 2);

        _feed.Pump(_host, At(0));

        Uploads().Should().Equal("Texture 1 101", "Show 1");
        _source.Commits.Single().Size.Should().Be(new VrFrameSize(4, 2));
    }

    [Fact]
    public void Nothing_arrives_at_rest_and_nothing_goes_up()
    {
        // Successor of "Unchanged_pictures_hand_nothing_over" and RenderSignal's rest: WGC itself is the dirty signal.
        for (var ms = 0; ms < 900; ms += 10)
        {
            _feed.Pump(_host, At(ms));
        }

        Uploads().Should().BeEmpty();
        _source.Commits.Should().BeEmpty();
    }

    [Fact]
    public void A_burst_within_the_interval_goes_up_as_its_newest_frame_at_the_gate()
    {
        // Successor of the trailing capture (K2 of T14.2): the last frame of a burst is held, not lost in a full pool.
        _source.Arrive(4, 2);
        _feed.Pump(_host, At(0));
        _source.Arrive(5, 2);
        _feed.Pump(_host, At(30));
        _source.Arrive(6, 2);
        _feed.Pump(_host, At(60));
        _feed.Pump(_host, At(90));
        _source.Commits.Should().HaveCount(1, "the gate is still closed");

        _feed.Pump(_host, At(100));

        _source.Commits.Select(c => c.Size).Should().Equal(new VrFrameSize(4, 2), new VrFrameSize(6, 2));
        Uploads().Should().Equal("Texture 1 101", "Show 1", "Texture 1 102");
    }

    [Fact]
    public void A_steady_stream_goes_up_at_most_10_times_a_second()
    {
        // Successor of "A_steady_signal_captures_at_most_10_times_a_second" (G3 of T14.2).
        for (var ms = 0; ms < 1000; ms += 10)
        {
            _source.Arrive(4, 2);
            _feed.Pump(_host, At(ms));
        }

        _source.Commits.Should().HaveCount(10);
    }

    [Fact]
    public void A_frame_above_4096_px_is_too_large_until_one_fits_again()
    {
        // Successor of the capture thread's TooLarge (K4 of T14.2): refused, not scaled down.
        _source.Arrive(4097, 100);
        _feed.Pump(_host, At(0));

        _feed.TooLarge.Should().BeTrue();
        _source.Drops.Should().Be(1);
        Uploads().Should().BeEmpty();

        _source.Arrive(100, 4096);
        _feed.Pump(_host, At(100));

        _feed.TooLarge.Should().BeFalse();
        Uploads().Should().Equal("Texture 1 101", "Show 1");
    }

    [Fact]
    public void A_failing_copy_logs_one_line_per_window_and_the_next_frame_tries_again()
    {
        // A boundary (D3D11, WinRT, A6): counted, one line per window, not ten a second.
        _source.CommitThrows = new COMException("device removed", unchecked((int)0x887A0005));
        _source.Arrive(4, 2);
        _feed.Pump(_host, At(0));
        _source.Arrive(4, 2);
        _feed.Pump(_host, At(100));

        _log.Count(l => l.StartsWith("capture failed", StringComparison.Ordinal)).Should().Be(1);
        _feed.Pump(_host, At(1000));
        _log.Should().Contain(l => l.StartsWith("feed:", StringComparison.Ordinal) && l.Contains("failed=2", StringComparison.Ordinal));

        _source.CommitThrows = null;
        _source.Arrive(4, 2);
        _feed.Pump(_host, At(1100));
        Uploads().Should().Equal("Texture 1 101", "Show 1");
    }

    [Fact]
    public void A_refused_texture_counts_as_failed_and_shows_nothing()
    {
        _vr.TextureResult = EVROverlayError.InvalidTexture;
        _source.Arrive(4, 2);

        _feed.Pump(_host, At(0));
        _feed.Pump(_host, At(1000));

        Uploads().Should().Equal("Texture 1 101");
        _log.Should().Contain(l => l.StartsWith("feed:", StringComparison.Ordinal) && l.Contains("uploads=0", StringComparison.Ordinal) && l.Contains("failed=1", StringComparison.Ordinal));
    }

    [Fact]
    public void Every_window_logs_one_line_also_at_rest()
    {
        // K5 of T14.2: one line per window, so the log shows the rest (uploads=0) and the memory (ws, gdi).
        _source.Arrive(4, 2);
        _source.Arrive(4, 2);
        for (var ms = 0; ms <= 3000; ms += 10)
        {
            _feed.Pump(_host, At(ms));
        }

        var lines = _log.Where(l => l.StartsWith("feed:", StringComparison.Ordinal)).ToList();
        lines.Should().HaveCount(3);
        lines[0].Should().Contain("arrived=2").And.Contain("uploads=1").And.Contain("copy=").And.Contain("ws=").And.Contain("gdi=").And.Contain("size=4×2");
        lines[^1].Should().Contain("arrived=0").And.Contain("uploads=0");
    }

    [Fact]
    public void Dispose_disposes_the_source()
    {
        _feed.Dispose();

        _source.Disposed.Should().BeTrue();
    }

    private static TimeSpan At(int milliseconds) => TimeSpan.FromMilliseconds(milliseconds);

    private IReadOnlyList<string> Uploads() =>
        [.. _vr.Calls.Where(c => c.StartsWith("Texture", StringComparison.Ordinal) || c.StartsWith("Show", StringComparison.Ordinal) || c.StartsWith("Hide", StringComparison.Ordinal))];
}
