namespace CargoPlan.App.Tests;

public class AutoLockRuleTests
{
    [Fact]
    public void Locks_when_Star_Citizen_is_in_front_and_the_cursor_is_hidden()
    {
        AutoLockRule.ShouldLock(AutoLockRule.GameProcessName, cursorShowing: false).Should().BeTrue();
    }

    [Fact]
    public void Stays_unlocked_when_Star_Citizen_shows_the_cursor()
    {
        // mobiGlas, Esc menu, freight elevator terminal: the player needs the overlay.
        AutoLockRule.ShouldLock(AutoLockRule.GameProcessName, cursorShowing: true).Should().BeFalse();
    }

    [Fact]
    public void Stays_unlocked_when_another_program_hides_the_cursor()
    {
        // Windows Terminal hides the cursor while typing (spike, D11 addendum T3.3).
        AutoLockRule.ShouldLock("WindowsTerminal", cursorShowing: false).Should().BeFalse();
    }

    [Fact]
    public void Stays_unlocked_without_a_foreground_process()
    {
        AutoLockRule.ShouldLock(null, cursorShowing: false).Should().BeFalse();
    }

    [Theory]
    [InlineData("starcitizen")]
    [InlineData("STARCITIZEN")]
    public void Compares_the_process_name_case_insensitively(string processName)
    {
        AutoLockRule.ShouldLock(processName, cursorShowing: false).Should().BeTrue();
    }

    // K15, D132: over the overlay in VR the monitor may read our own cursor, which Windows shows over an unlocked overlay
    // and can still show a tick after it locked again (the visibility follows the window under the cursor only on the next
    // move). There the reading may lock, but not unlock.

    [Theory]
    // current, cursor showing → next
    [InlineData(true, true, true)] // our own cursor over the unlocked overlay: stays locked
    [InlineData(true, false, true)]
    [InlineData(false, false, true)] // the game hid the cursor: locks
    [InlineData(false, true, false)]
    public void Over_the_overlay_in_vr_the_reading_locks_but_does_not_unlock(bool current, bool showing, bool next)
    {
        AutoLockRule.Next(current, AutoLockRule.GameProcessName, showing, overOverlayInVr: true).Should().Be(next);
    }

    [Theory]
    [InlineData(true, true, false)]
    [InlineData(false, false, true)]
    public void Elsewhere_the_reading_decides_as_before(bool current, bool showing, bool next)
    {
        AutoLockRule.Next(current, AutoLockRule.GameProcessName, showing, overOverlayInVr: false).Should().Be(next);
    }
}
