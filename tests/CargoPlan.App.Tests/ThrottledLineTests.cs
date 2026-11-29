using CargoPlan.App.Vr;

namespace CargoPlan.App.Tests;

// E1 of the T14.4 approval: a slider drag applies every step in VR but logs at most one line a second, the newest.
public sealed class ThrottledLineTests
{
    private static readonly TimeSpan Second = TimeSpan.FromSeconds(1);

    private readonly List<string> _written = [];

    private ThrottledLine Create() => new(Second, _written.Add);

    [Fact]
    public void The_first_line_is_written_at_once()
    {
        var line = Create();

        line.Write("a", TimeSpan.Zero);

        _written.Should().Equal("a");
    }

    [Fact]
    public void Lines_within_the_interval_wait_and_only_the_newest_is_written_once_it_has_passed()
    {
        var line = Create();
        line.Write("a", TimeSpan.Zero);

        line.Write("b", TimeSpan.FromMilliseconds(100));
        line.Write("c", TimeSpan.FromMilliseconds(200));
        line.Flush(TimeSpan.FromMilliseconds(900));

        _written.Should().Equal("a");

        line.Flush(Second);
        line.Flush(Second * 3);

        _written.Should().Equal("a", "c");
    }

    [Fact]
    public void A_line_after_the_interval_is_written_at_once_and_drops_nothing_newer()
    {
        var line = Create();
        line.Write("a", TimeSpan.Zero);
        line.Write("b", TimeSpan.FromMilliseconds(500));

        line.Write("c", TimeSpan.FromMilliseconds(1500));

        _written.Should().Equal("a", "c");
        line.Flush(Second * 5);
        _written.Should().Equal("a", "c");
    }

    [Fact]
    public void Forced_the_waiting_line_is_written_at_once()
    {
        // The VR thread ends: what waits must not be lost.
        var line = Create();
        line.Write("a", TimeSpan.Zero);
        line.Write("b", TimeSpan.FromMilliseconds(10));

        line.Flush(TimeSpan.FromMilliseconds(20), force: true);

        _written.Should().Equal("a", "b");
    }
}
