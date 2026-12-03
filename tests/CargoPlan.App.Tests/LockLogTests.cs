using CargoPlan.App.Diagnostics;

namespace CargoPlan.App.Tests;

/// <summary>K15 step 0: one line per change of the lock state, nothing while it stays.</summary>
public class LockLogTests
{
    private static readonly LockSample Flight = new("StarCitizen", 0x0, 0, AutoLocked: true);

    [Fact]
    public void The_first_sample_gives_a_line()
    {
        new LockLog().Next(Flight).Should().Be("process=StarCitizen flags=0x0 hCursor=0x0 autoLock=on");
    }

    [Fact]
    public void An_unchanged_sample_gives_none()
    {
        LockLog log = new();
        log.Next(Flight);

        log.Next(Flight with { }).Should().BeNull();
    }

    [Fact]
    public void Flags_and_handle_are_hex()
    {
        // E1 of the approval: the handle tells the game's own cursor from a system cursor, where the flags look the same.
        new LockLog().Next(new("StarCitizen", 0x1, 0x10003, AutoLocked: false))
            .Should().Be("process=StarCitizen flags=0x1 hCursor=0x10003 autoLock=off");
    }

    [Fact]
    public void Each_change_gives_one_line()
    {
        LockLog log = new();
        log.Next(Flight);

        LockSample[] changes =
        [
            Flight with { Process = "explorer" },
            Flight with { Process = "explorer", Flags = 0x1 },
            Flight with { Process = "explorer", Flags = 0x1, Cursor = 0x10003 },
            Flight with { Process = "explorer", Flags = 0x1, Cursor = 0x10003, AutoLocked = false },
        ];

        changes.Select(log.Next).Should().AllSatisfy(line => line.Should().NotBeNull());
        log.Next(changes[^1]).Should().BeNull();
    }

    [Fact]
    public void No_window_and_the_secure_desktop_have_a_line_of_their_own()
    {
        // GetCursorInfo is denied on the secure desktop (Win+L, UAC): counted as showing, so no auto-lock.
        new LockLog().Next(new(null, null, 0, AutoLocked: false))
            .Should().Be("process=- flags=denied hCursor=- autoLock=off");
    }
}
