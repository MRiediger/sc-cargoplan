using System.Windows;
using CargoPlan.App.Diagnostics;

namespace CargoPlan.App.Tests;

/// <summary>K15 step 0: one line per change of the lock state, nothing while it stays; step 0b: clip and position.</summary>
public class LockLogTests
{
    private static readonly Int32Rect Screen = new(0, 0, 3440, 1440);
    private static readonly LockSample Flight = new("StarCitizen", 0x0, 0, Screen, AutoLocked: true);

    [Fact]
    public void The_first_sample_gives_a_line()
    {
        new LockLog().Next(Flight).Should().Be("process=StarCitizen flags=0x0 hCursor=0x0 clip=(0,0,3440,1440) autoLock=on");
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
        new LockLog().Next(new("StarCitizen", 0x1, 0x10003, Screen, AutoLocked: false))
            .Should().Be("process=StarCitizen flags=0x1 hCursor=0x10003 clip=(0,0,3440,1440) autoLock=off");
    }

    [Fact]
    public void The_clip_is_left_top_right_bottom()
    {
        // 0b: a game pinning the cursor clips it to one pixel; the line shows the rectangle as GetClipCursor gives it.
        new LockLog().Next(Flight with { Clip = new Int32Rect(1720, 720, 1, 1) })
            .Should().Be("process=StarCitizen flags=0x0 hCursor=0x0 clip=(1720,720,1721,721) autoLock=on");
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
            Flight with { Process = "explorer", Flags = 0x1, Cursor = 0x10003, Clip = new Int32Rect(0, 0, 1, 1) },
            Flight with { Process = "explorer", Flags = 0x1, Cursor = 0x10003, Clip = new Int32Rect(0, 0, 1, 1), AutoLocked = false },
        ];

        changes.Select(log.Next).Should().AllSatisfy(line => line.Should().NotBeNull());
        log.Next(changes[^1]).Should().BeNull();
    }

    [Fact]
    public void No_window_and_the_secure_desktop_have_a_line_of_their_own()
    {
        // GetCursorInfo is denied on the secure desktop (Win+L, UAC): counted as showing, so no auto-lock.
        new LockLog().Next(new(null, null, 0, null, AutoLocked: false))
            .Should().Be("process=- flags=denied hCursor=- clip=- autoLock=off");
    }

    // 0b: does the OS cursor move while the game hides it? At most one line a second, and only after a move.

    [Fact]
    public void The_first_position_gives_a_line()
    {
        new LockLog().Position(new Point(100, 200), TimeSpan.Zero).Should().Be("pos=(100,200)");
    }

    [Fact]
    public void A_position_that_stays_gives_none_however_long()
    {
        LockLog log = new();
        log.Position(new Point(100, 200), TimeSpan.Zero);

        log.Position(new Point(100, 200), TimeSpan.FromSeconds(5)).Should().BeNull();
    }

    [Fact]
    public void A_move_within_a_second_waits_and_the_next_tick_after_it_tells_where_the_cursor_is_then()
    {
        LockLog log = new();
        log.Position(new Point(100, 200), TimeSpan.Zero);

        log.Position(new Point(150, 200), TimeSpan.FromMilliseconds(500)).Should().BeNull();
        log.Position(new Point(180, 210), TimeSpan.FromMilliseconds(1050)).Should().Be("pos=(180,210)");
    }

    [Fact]
    public void An_unknown_position_gives_a_line_of_its_own()
    {
        // GetCursorPos fails where the input desktop isn't ours (secure desktop).
        new LockLog().Position(null, TimeSpan.Zero).Should().Be("pos=-");
    }
}
