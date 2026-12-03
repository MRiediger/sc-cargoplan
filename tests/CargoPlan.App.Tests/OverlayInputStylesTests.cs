using System.Windows;
using System.Windows.Interop;
using CargoPlan.App.ViewModels;
using CargoPlan.App.Win32;

namespace CargoPlan.App.Tests;

/// <summary>
/// The overlay's ex-styles from lock and tab (D11 addendum T13.3a), on a real HWND: locked always click-through and never
/// activated; unlocked on the Cargo tab clickable without activation as since T3.6; unlocked on the Plan tab clickable
/// and activated by a click, so the scroll bars get capture and wheel over the game. Never SetForegroundWindow.
/// </summary>
public class OverlayInputStylesTests
{
    [Theory]
    [InlineData(false, false, false, true)]
    [InlineData(false, true, false, false)]
    [InlineData(true, false, true, true)]
    [InlineData(true, true, true, true)]
    public void Lock_and_tab_set_the_overlays_ex_styles(bool locked, bool planTab, bool transparent, bool noActivate) => Sta.Run(() =>
    {
        var window = new Window { AllowsTransparency = true, WindowStyle = WindowStyle.None, ShowInTaskbar = true };
        var hwnd = new WindowInteropHelper(window).EnsureHandle();
        NativeMethods.PreventActivation(hwnd, showInTaskbar: true); // as the overlay's OnSourceInitialized
        try
        {
            // From the opposite state first: every bit has to be switched, both ways.
            NativeMethods.SetOverlayInput(hwnd, !locked, !planTab);
            NativeMethods.SetOverlayInput(hwnd, locked, planTab);

            var style = NativeMethods.GetExStyle(hwnd);
            ((style & NativeMethods.WS_EX_TRANSPARENT) != 0).Should().Be(transparent, "click-through only while locked");
            ((style & NativeMethods.WS_EX_NOACTIVATE) != 0).Should().Be(noActivate, "activated by a click only unlocked on the Plan tab");
            ((style & NativeMethods.WS_EX_LAYERED) != 0).Should().BeTrue("WPF owns it for AllowsTransparency (D11)");
            ((style & NativeMethods.WS_EX_APPWINDOW) != 0).Should().BeTrue("the taskbar button stays");
        }
        finally
        {
            window.Close();
        }
    });

    [Theory]
    [InlineData(false, false, true)] // VR edit off: the auto-lock holds, click-through
    [InlineData(true, false, true)] // paused, the cursor is outside (B)
    [InlineData(true, true, false)] // over the overlay: clickable, as unlocked
    public void Vr_edit_sets_the_styles_through_the_lock(bool editing, bool overOverlay, bool transparent) => Sta.Run(() =>
    {
        // K15, D132: VR edit has no style of its own; it reaches the HWND only through IsLocked, auto-locked in the game.
        var viewModel = new OverlayViewModel(CargoPlan.Core.Tests.FrozenShips.Load("hull_a")) { IsAutoLocked = true, IsCursorOverOverlay = overOverlay };
        viewModel.ToggleVrCommand.Execute(null);
        viewModel.ApplyVrReport(new CargoPlan.App.Vr.VrReport(true, null));
        if (editing)
        {
            viewModel.ToggleVrEditCommand.Execute(null);
        }

        var window = new Window { AllowsTransparency = true, WindowStyle = WindowStyle.None, ShowInTaskbar = true };
        var hwnd = new WindowInteropHelper(window).EnsureHandle();
        NativeMethods.PreventActivation(hwnd, showInTaskbar: true);
        try
        {
            NativeMethods.SetOverlayInput(hwnd, !viewModel.IsLocked, planTab: false);
            NativeMethods.SetOverlayInput(hwnd, viewModel.IsLocked, planTab: false);

            var style = NativeMethods.GetExStyle(hwnd);
            ((style & NativeMethods.WS_EX_TRANSPARENT) != 0).Should().Be(transparent);
            ((style & NativeMethods.WS_EX_NOACTIVATE) != 0).Should().BeTrue("VR edit takes no focus: the game stays in front");
        }
        finally
        {
            window.Close();
        }
    });

    [Theory]
    [InlineData(nameof(OverlayViewModel.IsLocked), true)]
    [InlineData(nameof(OverlayViewModel.IsPlanTabActive), true)]
    [InlineData(nameof(OverlayViewModel.IsRoutesTabSelected), false)] // K13: the choice of a hidden tab sets nothing; IsPlanTabActive follows it
    [InlineData(nameof(OverlayViewModel.IsManuallyLocked), false)]
    [InlineData(nameof(OverlayViewModel.IsOverlayHidden), false)]
    [InlineData(null, false)]
    public void Lock_and_tab_changes_apply_the_styles_again(string? property, bool applies) =>
        OverlayWindow.AffectsInputStyles(property).Should().Be(applies);
}
