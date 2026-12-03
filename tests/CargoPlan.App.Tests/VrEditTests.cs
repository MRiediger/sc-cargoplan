using CargoPlan.App.ViewModels;
using CargoPlan.App.Vr;
using CargoPlan.Core.Tests;

namespace CargoPlan.App.Tests;

/// <summary>
/// VR edit (K15, D132): the editVr key lifts the auto-lock in VR while the cursor is over the overlay. Leaving the overlay
/// only pauses it (B), so a key shared with the mobiGlas keeps in step; the key, a lost connection, VR off and a hidden
/// overlay end it. The manual lock still wins.
/// </summary>
public class VrEditTests
{
    private static OverlayViewModel Connected()
    {
        var viewModel = new OverlayViewModel(FrozenShips.Load("hull_a"));
        viewModel.ShowPlan(TestPlans.SplitAndShared());
        viewModel.ToggleVrCommand.Execute(null);
        viewModel.ApplyVrReport(new VrReport(true, null));
        return viewModel;
    }

    private static OverlayViewModel Editing(bool overOverlay = true)
    {
        var viewModel = Connected();
        viewModel.IsAutoLocked = true;
        viewModel.IsCursorOverOverlay = overOverlay;
        viewModel.ToggleVrEditCommand.Execute(null);
        return viewModel;
    }

    [Theory]
    // manual, auto, editing, over overlay → locked
    [InlineData(false, false, false, false, false)]
    [InlineData(false, true, false, false, true)]
    [InlineData(false, true, false, true, true)] // over the overlay without VR edit: the auto-lock holds (D11)
    [InlineData(false, true, true, false, true)] // paused: the cursor is outside (B)
    [InlineData(false, true, true, true, false)] // the one case VR edit is for
    [InlineData(false, false, true, true, false)]
    [InlineData(true, true, true, true, true)] // the manual lock wins
    [InlineData(true, false, true, true, true)]
    public void Vr_edit_lifts_only_the_auto_lock_and_only_over_the_overlay(
        bool manual, bool auto, bool editing, bool overOverlay, bool locked)
    {
        var viewModel = Connected();
        if (editing)
        {
            viewModel.ToggleVrEditCommand.Execute(null);
        }

        viewModel.IsManuallyLocked = manual;
        viewModel.IsAutoLocked = auto;
        viewModel.IsCursorOverOverlay = overOverlay;

        viewModel.IsVrEditing.Should().Be(editing);
        viewModel.IsLocked.Should().Be(locked);
    }

    [Fact]
    public void The_key_switches_vr_edit_on_and_off()
    {
        var viewModel = Editing();
        viewModel.IsVrEditing.Should().BeTrue();
        viewModel.IsLocked.Should().BeFalse();

        viewModel.ToggleVrEditCommand.Execute(null);

        viewModel.IsVrEditing.Should().BeFalse();
        viewModel.IsLocked.Should().BeTrue("the auto-lock is back at once, with the cursor still over the overlay");
    }

    [Fact]
    public void Leaving_the_overlay_pauses_vr_edit_and_coming_back_resumes_it()
    {
        // B: no end on leaving, or the next press of a key shared with the mobiGlas would turn it on in flight.
        var viewModel = Editing();

        viewModel.IsCursorOverOverlay = false;
        viewModel.IsLocked.Should().BeTrue();
        viewModel.IsVrEditing.Should().BeTrue();

        viewModel.IsCursorOverOverlay = true;
        viewModel.IsLocked.Should().BeFalse();
    }

    [Fact]
    public void Lock_changes_are_told_for_the_overlays_styles()
    {
        var viewModel = Editing(overOverlay: false);
        List<string?> changed = [];
        viewModel.PropertyChanged += (_, e) => changed.Add(e.PropertyName);

        viewModel.IsCursorOverOverlay = true;
        viewModel.ToggleVrEditCommand.Execute(null);

        changed.Count(name => name == nameof(OverlayViewModel.IsLocked)).Should().Be(2);
    }

    [Fact]
    public void Without_a_vr_connection_the_key_does_nothing_but_say_why()
    {
        var viewModel = new OverlayViewModel(FrozenShips.Load("hull_a")) { IsAutoLocked = true, IsCursorOverOverlay = true };

        viewModel.ToggleVrEditCommand.Execute(null);

        viewModel.IsVrEditing.Should().BeFalse();
        viewModel.IsLocked.Should().BeTrue();
        viewModel.Notices.Should().Equal(OverlayViewModel.VrEditNeedsVrText);
    }

    [Fact]
    public void Vr_on_without_a_connection_yet_is_not_enough()
    {
        // IsVrOn is the wish; only the session's report says SteamVR is there (D131).
        var viewModel = new OverlayViewModel(FrozenShips.Load("hull_a"));
        viewModel.ToggleVrCommand.Execute(null);

        viewModel.ToggleVrEditCommand.Execute(null);

        viewModel.IsVrEditing.Should().BeFalse();
        viewModel.Notices.Should().Equal(OverlayViewModel.VrEditNeedsVrText);
    }

    [Fact]
    public void The_refusal_goes_when_vr_connects_or_the_key_works()
    {
        var viewModel = new OverlayViewModel(FrozenShips.Load("hull_a"));
        viewModel.ToggleVrEditCommand.Execute(null);
        viewModel.ToggleVrCommand.Execute(null);

        viewModel.ApplyVrReport(new VrReport(true, null));
        viewModel.Notices.Should().BeEmpty();

        viewModel.ToggleVrCommand.Execute(null); // off
        viewModel.ToggleVrEditCommand.Execute(null);
        viewModel.Notices.Should().Equal(OverlayViewModel.VrEditNeedsVrText);
        viewModel.ToggleVrCommand.Execute(null);
        viewModel.ApplyVrReport(new VrReport(true, null));
        viewModel.ToggleVrEditCommand.Execute(null);

        viewModel.IsVrEditing.Should().BeTrue();
        viewModel.Notices.Should().BeEmpty();
    }

    [Fact]
    public void A_lost_connection_ends_vr_edit()
    {
        var viewModel = Editing();

        viewModel.ApplyVrReport(new VrReport(false, OpenVrSession.ClosedText));

        viewModel.IsVrEditing.Should().BeFalse();
        viewModel.IsLocked.Should().BeTrue();
    }

    [Fact]
    public void Vr_off_ends_vr_edit()
    {
        var viewModel = Editing();

        viewModel.ToggleVrCommand.Execute(null);

        viewModel.IsVrEditing.Should().BeFalse();
        viewModel.IsLocked.Should().BeTrue();
    }

    [Fact]
    public void A_hidden_overlay_ends_vr_edit()
    {
        var viewModel = Editing();

        viewModel.ToggleOverlayCommand.Execute(null);

        viewModel.IsVrEditing.Should().BeFalse();
    }

    [Fact]
    public void Vr_off_then_on_again_needs_the_connection_again()
    {
        var viewModel = Editing();
        viewModel.ToggleVrCommand.Execute(null);
        viewModel.ToggleVrCommand.Execute(null);

        viewModel.ToggleVrEditCommand.Execute(null);

        viewModel.IsVrEditing.Should().BeFalse("no report has said SteamVR is there since VR went off");
    }

    [Fact]
    public void An_overlay_out_of_the_cursors_reach_is_told_while_vr_edit_is_on()
    {
        // Star Citizen clips the hidden cursor to its window (K15 0b): an overlay outside it can't be reached.
        var viewModel = Connected();
        viewModel.IsOverlayOutOfReach = true;
        viewModel.Notices.Should().BeEmpty("without VR edit the cursor doesn't need to get there");

        viewModel.ToggleVrEditCommand.Execute(null);
        viewModel.Notices.Should().Equal(OverlayViewModel.VrEditOutOfReachText);

        viewModel.IsOverlayOutOfReach = false;
        viewModel.Notices.Should().BeEmpty();

        viewModel.IsOverlayOutOfReach = true;
        viewModel.ToggleVrEditCommand.Execute(null);
        viewModel.Notices.Should().BeEmpty();
    }

    [Fact]
    public void The_vr_edit_line_and_the_vr_line_stand_side_by_side()
    {
        // A13: NoticeSource.VrEdit has one writer in the view model; the session's VR line is another source and neither
        // clears the other.
        var viewModel = new OverlayViewModel(FrozenShips.Load("hull_a"));
        viewModel.ToggleVrCommand.Execute(null);
        viewModel.ApplyVrReport(new VrReport(false, OpenVrSession.NotRunningText));

        viewModel.ToggleVrEditCommand.Execute(null);
        viewModel.Notices.Should().Equal(OpenVrSession.NotRunningText, OverlayViewModel.VrEditNeedsVrText);

        viewModel.SetNotice(NoticeSource.Vr, null);
        viewModel.Notices.Should().Equal(OverlayViewModel.VrEditNeedsVrText);
    }

    [Fact]
    public void Turning_vr_edit_on_asks_for_the_cursor_on_the_overlay_and_nothing_else_does()
    {
        // Gate 03.12.2026: in VR the desktop cursor has nothing to do with the view, it stayed below the overlay. So the
        // app puts it there when VR edit goes on, and only then: not on a refusal, not on off, not on an end by itself.
        var viewModel = Connected();
        var started = 0;
        viewModel.VrEditStarted += () => started++;

        viewModel.ToggleVrEditCommand.Execute(null);
        started.Should().Be(1);

        viewModel.ToggleVrEditCommand.Execute(null);
        viewModel.ToggleVrCommand.Execute(null);
        viewModel.ToggleVrEditCommand.Execute(null);
        viewModel.ToggleVrCommand.Execute(null);
        viewModel.ApplyVrReport(new VrReport(true, null));
        viewModel.ToggleVrEditCommand.Execute(null);
        viewModel.ApplyVrReport(new VrReport(false, OpenVrSession.ClosedText));

        started.Should().Be(2);
    }

    [Fact]
    public void Esc_ends_vr_edit_so_the_shared_key_stays_in_step()
    {
        // Gate 2: F1 on, Esc closed the mobiGlas, the next F1 opened it and switched VR edit off. Esc now ends it.
        var viewModel = Connected();
        viewModel.IsAutoLocked = true;
        viewModel.IsCursorOverOverlay = true;
        var started = 0;
        viewModel.VrEditStarted += () => started++;

        viewModel.ToggleVrEditCommand.Execute(null); // F1: mobiGlas open
        viewModel.EndVrEdit(); // Esc: mobiGlas closed
        viewModel.IsVrEditing.Should().BeFalse();
        viewModel.IsLocked.Should().BeTrue();

        viewModel.ToggleVrEditCommand.Execute(null); // F1: mobiGlas open again
        viewModel.IsVrEditing.Should().BeTrue();
        viewModel.IsLocked.Should().BeFalse();
        started.Should().Be(2, "ending puts the cursor nowhere");
    }

    [Fact]
    public void Ending_vr_edit_that_is_off_changes_nothing()
    {
        var viewModel = Connected();
        List<string?> changed = [];
        viewModel.PropertyChanged += (_, e) => changed.Add(e.PropertyName);

        viewModel.EndVrEdit();

        viewModel.IsVrEditing.Should().BeFalse();
        changed.Should().BeEmpty();
    }

    [Fact]
    public void Tool_windows_stay_hidden_while_vr_edit_unlocks_the_overlay()
    {
        // They are not mirrored to the headset, and topmost they would catch the next click in flight (D19).
        var viewModel = Editing();

        viewModel.IsLocked.Should().BeFalse();
        viewModel.AreToolWindowsHidden.Should().BeTrue();
    }
}
