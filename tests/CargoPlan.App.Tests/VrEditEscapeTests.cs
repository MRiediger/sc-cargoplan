using CargoPlan.App.Hotkeys;

namespace CargoPlan.App.Tests;

/// <summary>
/// Esc ends VR edit (K15, D132, gate 2): it closes the mobiGlas like F1, but only F1 toggled VR edit, so after Esc the
/// shared key ran the wrong way round. Read like a hotkey (D97, polled, the key reaches the game), but no setting: it only
/// ends, never starts, and only with the game in front while VR edit is on.
/// </summary>
public class VrEditEscapeTests
{
    private const uint VK_ESCAPE = 0x1B;
    private const uint VK_SHIFT = 0x10;

    private readonly HashSet<uint> _down = [];

    private VrEditEscape Create() => new(_down.Contains);

    private static bool Poll(VrEditEscape escape, string? process = AutoLockRule.GameProcessName, bool own = false, bool editing = true) =>
        escape.Poll(process, own, editing);

    [Fact]
    public void A_press_with_the_game_in_front_ends_vr_edit_once()
    {
        var escape = Create();
        Poll(escape).Should().BeFalse();

        _down.Add(VK_ESCAPE);
        Poll(escape).Should().BeTrue();
        Poll(escape).Should().BeFalse("held is one press");

        _down.Remove(VK_ESCAPE);
        Poll(escape).Should().BeFalse();
        _down.Add(VK_ESCAPE);
        Poll(escape).Should().BeTrue();
    }

    [Theory]
    [InlineData("Code", false)]
    [InlineData(null, true)] // our own window in front: there Esc closes dialogs and ends a recording
    public void Not_with_another_window_in_front(string? process, bool own)
    {
        var escape = Create();
        _down.Add(VK_ESCAPE);

        Poll(escape, process, own).Should().BeFalse();
    }

    [Fact]
    public void Not_while_vr_edit_is_off_and_a_key_held_since_then_is_no_press()
    {
        var escape = Create();
        _down.Add(VK_ESCAPE);
        Poll(escape, editing: false).Should().BeFalse();

        Poll(escape).Should().BeFalse("Esc went down before VR edit was on");
    }

    [Fact]
    public void With_a_modifier_it_is_not_the_plain_escape()
    {
        var escape = Create();
        _down.UnionWith([VK_SHIFT, VK_ESCAPE]);

        Poll(escape).Should().BeFalse();
    }
}
