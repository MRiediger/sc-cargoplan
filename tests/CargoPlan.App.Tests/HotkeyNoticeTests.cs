using CargoPlan.App.Hotkeys;

namespace CargoPlan.App.Tests;

/// <summary>
/// The one line set of <c>NoticeSource.Hotkeys</c> (A13): its only writer joins the invalid hotkeys, ContractTracker on
/// F3 (D104) and Star Citizen as administrator (K18, D134), so changing a hotkey keeps the other lines.
/// </summary>
public sealed class HotkeyNoticeTests
{
    private const string Problem = "Hotkey toggleLock \"Ctrl+Space\" ignored: Space is reserved.";

    [Fact]
    public void Nothing_to_say_is_no_notice()
    {
        HotkeyService.NoticeText([], null, null).Should().BeNull();
    }

    [Fact]
    public void Problems_then_ContractTracker_then_administrator_one_line_each()
    {
        HotkeyService.NoticeText([Problem], ScanKeyCheck.Text, ElevationCheck.Text).Should().Be(
            string.Join(Environment.NewLine, Problem, ScanKeyCheck.Text, ElevationCheck.Text));
    }

    [Fact]
    public void The_administrator_line_stays_without_the_others()
    {
        // A fixed hotkey removes its problem line; the cause of dead hotkeys over the game stays.
        HotkeyService.NoticeText([], null, ElevationCheck.Text).Should().Be(ElevationCheck.Text);
    }
}
