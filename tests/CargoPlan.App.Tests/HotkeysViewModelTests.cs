using CargoPlan.App.Hotkeys;
using CargoPlan.App.Settings;
using CargoPlan.App.ViewModels;

namespace CargoPlan.App.Tests;

public sealed class HotkeysViewModelTests
{
    private const uint VK_L = 0x4C;
    private const uint VK_H = 0x48;
    private const uint VK_F12 = 0x7B;
    private const uint VK_F3 = 0x72;
    private const uint VK_CLEAR = 0x0C;
    private const uint VK_NUMPAD0 = 0x60;
    private const uint VK_NUMPAD5 = 0x65;
    private const uint VK_F5 = 0x74;
    private const uint VK_F1 = 0x70;
    private const HotkeyModifiers CtrlAlt = HotkeyModifiers.Control | HotkeyModifiers.Alt;

    private readonly List<string> _calls = [];
    private readonly List<(HotkeyAction Action, Hotkey? Hotkey)> _set = [];

    // What the service answers to the next set: null = registered, text = refused.
    private string? _refusal;

    private HotkeysViewModel Create(HotkeySettings? settings = null) => new(
        settings,
        (action, hotkey) =>
        {
            _calls.Add("set");
            _set.Add((action, hotkey));
            return _refusal;
        },
        () => _calls.Add("suspend"),
        () => _calls.Add("resume"));

    private static Hotkey Key(string text)
    {
        HotkeyParser.TryParse(text, out var hotkey, out _).Should().BeTrue();
        return hotkey!;
    }

    [Fact]
    public void Opening_shows_the_hotkeys_of_the_file_and_changes_nothing()
    {
        var viewModel = Create(new HotkeySettings("Ctrl+Alt+L", null));

        viewModel.Lock.Hotkey.Should().Be(Key("Ctrl+Alt+L"));
        viewModel.Lock.Display.Should().Be("Ctrl+Alt+L");
        viewModel.Overlay.Hotkey.Should().BeNull();
        viewModel.Overlay.Display.Should().Be(HotkeyEditor.NotSetText);
        _calls.Should().BeEmpty();
    }

    [Fact]
    public void An_invalid_hotkey_in_the_file_shows_why()
    {
        var viewModel = Create(new HotkeySettings("Shift+L", null));

        viewModel.Lock.Hotkey.Should().BeNull();
        viewModel.Lock.Problem.Should().Contain("Shift+L").And.Contain("needs Ctrl, Alt or Win");
    }

    [Fact]
    public void Recording_suspends_our_hotkeys_so_their_keys_arrive_here()
    {
        var viewModel = Create();

        viewModel.Lock.RecordCommand.Execute(null);

        viewModel.Lock.IsRecording.Should().BeTrue();
        viewModel.Lock.Display.Should().Be(HotkeyEditor.RecordingText);
        _calls.Should().Equal("suspend");
    }

    [Fact]
    public void A_valid_combination_resumes_then_sets_and_shows_it()
    {
        var viewModel = Create();
        viewModel.Lock.RecordCommand.Execute(null);

        viewModel.Lock.Capture(CtrlAlt, VK_L);

        _calls.Should().Equal("suspend", "resume", "set");
        _set.Should().Equal((HotkeyAction.ToggleLock, Key("Ctrl+Alt+L")));
        viewModel.Lock.IsRecording.Should().BeFalse();
        viewModel.Lock.Hotkey.Should().Be(Key("Ctrl+Alt+L"));
        viewModel.Lock.Problem.Should().BeNull();
    }

    [Theory]
    [InlineData(HotkeyModifiers.Shift, VK_L, "needs Ctrl, Alt or Win")]
    [InlineData(HotkeyModifiers.Control, VK_F12, "reserved")]
    public void A_rejected_combination_keeps_recording_and_sets_nothing(HotkeyModifiers modifiers, uint virtualKey, string reasonPart)
    {
        var viewModel = Create(new HotkeySettings("Ctrl+Alt+K", null));
        viewModel.Lock.RecordCommand.Execute(null);

        viewModel.Lock.Capture(modifiers, virtualKey);

        viewModel.Lock.Problem.Should().Contain(reasonPart);
        viewModel.Lock.IsRecording.Should().BeTrue();
        viewModel.Lock.Hotkey.Should().Be(Key("Ctrl+Alt+K"));
        _calls.Should().Equal("suspend");
    }

    [Fact]
    public void The_other_actions_combination_is_refused_by_name()
    {
        var viewModel = Create(new HotkeySettings("Ctrl+Alt+L", "Ctrl+Alt+H"));
        viewModel.Overlay.RecordCommand.Execute(null);

        viewModel.Overlay.Capture(CtrlAlt, VK_L);

        viewModel.Overlay.Problem.Should().Be($"Ctrl+Alt+L is already used for {HotkeyEditor.LockLabel}.");
        viewModel.Overlay.Hotkey.Should().Be(Key("Ctrl+Alt+H"));
        viewModel.Overlay.IsRecording.Should().BeFalse();
        _set.Should().BeEmpty();
        _calls.Should().Equal("suspend", "resume");
    }

    [Fact]
    public void Its_own_combination_again_is_no_conflict()
    {
        var viewModel = Create(new HotkeySettings("Ctrl+Alt+L", null));
        viewModel.Lock.RecordCommand.Execute(null);

        viewModel.Lock.Capture(CtrlAlt, VK_L);

        viewModel.Lock.Problem.Should().BeNull();
        _set.Should().ContainSingle();
    }

    [Fact]
    public void A_combination_taken_by_another_program_is_refused_and_the_old_one_stays()
    {
        var viewModel = Create(new HotkeySettings("Ctrl+Alt+K", null));
        _refusal = "Ctrl+Alt+L is in use by another program; pick another one.";
        viewModel.Lock.RecordCommand.Execute(null);

        viewModel.Lock.Capture(CtrlAlt, VK_L);

        viewModel.Lock.Problem.Should().Be(_refusal);
        viewModel.Lock.Hotkey.Should().Be(Key("Ctrl+Alt+K"));
        viewModel.Lock.Display.Should().Be("Ctrl+Alt+K");
    }

    [Fact]
    public void Cancel_resumes_and_keeps_the_hotkey()
    {
        var viewModel = Create(new HotkeySettings("Ctrl+Alt+K", null));
        viewModel.Lock.RecordCommand.Execute(null);

        viewModel.Lock.Cancel();

        viewModel.Lock.IsRecording.Should().BeFalse();
        viewModel.Lock.Hotkey.Should().Be(Key("Ctrl+Alt+K"));
        _calls.Should().Equal("suspend", "resume");
    }

    [Fact]
    public void Cancel_without_recording_does_nothing()
    {
        var viewModel = Create();

        viewModel.Lock.Cancel();

        _calls.Should().BeEmpty();
    }

    [Fact]
    public void Recording_twice_suspends_once()
    {
        var viewModel = Create();

        viewModel.Lock.RecordCommand.Execute(null);
        viewModel.Lock.RecordCommand.Execute(null);

        _calls.Should().Equal("suspend");
    }

    [Fact]
    public void Clear_sets_no_hotkey()
    {
        var viewModel = Create(new HotkeySettings("Ctrl+Alt+K", "Ctrl+Alt+H"));

        viewModel.Overlay.ClearCommand.Execute(null);

        _set.Should().Equal((HotkeyAction.ToggleOverlay, (Hotkey?)null));
        viewModel.Overlay.Hotkey.Should().BeNull();
        viewModel.Overlay.Display.Should().Be(HotkeyEditor.NotSetText);
        viewModel.Lock.Hotkey.Should().Be(Key("Ctrl+Alt+K"));
    }

    [Fact]
    public void Clear_while_recording_ends_the_recording_first()
    {
        var viewModel = Create(new HotkeySettings("Ctrl+Alt+K", null));
        viewModel.Lock.RecordCommand.Execute(null);

        viewModel.Lock.ClearCommand.Execute(null);

        _calls.Should().Equal("suspend", "resume", "set");
        viewModel.Lock.IsRecording.Should().BeFalse();
    }

    [Fact]
    public void Clear_removes_the_problem_of_an_invalid_file_hotkey()
    {
        var viewModel = Create(new HotkeySettings("Shift+L", null));

        viewModel.Lock.ClearCommand.Execute(null);

        viewModel.Lock.Problem.Should().BeNull();
    }

    [Fact]
    public void Starting_a_recording_clears_the_last_problem()
    {
        var viewModel = Create();
        viewModel.Lock.RecordCommand.Execute(null);
        viewModel.Lock.Capture(HotkeyModifiers.Shift, VK_L);
        viewModel.Lock.Cancel();

        viewModel.Lock.RecordCommand.Execute(null);

        viewModel.Lock.Problem.Should().BeNull();
    }

    [Fact]
    public void Every_action_has_its_label()
    {
        var viewModel = Create();

        viewModel.Lock.Action.Should().Be(HotkeyAction.ToggleLock);
        viewModel.Lock.Label.Should().Be(HotkeyEditor.LockLabel);
        viewModel.Overlay.Action.Should().Be(HotkeyAction.ToggleOverlay);
        viewModel.Overlay.Label.Should().Be(HotkeyEditor.OverlayLabel);
        viewModel.Scan.Action.Should().Be(HotkeyAction.ScanContracts);
        viewModel.Scan.Label.Should().Be("Scan contract");
        viewModel.Replan.Action.Should().Be(HotkeyAction.Replan);
        viewModel.Replan.Label.Should().Be("Re-plan");
        viewModel.Discard.Action.Should().Be(HotkeyAction.DiscardPlan);
        viewModel.Discard.Label.Should().Be("Discard cargo");
        viewModel.Undo.Action.Should().Be(HotkeyAction.Undo);
        viewModel.Undo.Label.Should().Be("Undo");
        viewModel.Redo.Action.Should().Be(HotkeyAction.Redo);
        viewModel.Redo.Label.Should().Be("Redo");
        viewModel.ResetView.Action.Should().Be(HotkeyAction.ResetView);
        viewModel.ResetView.Label.Should().Be("Reset view");
        viewModel.ToggleVr.Action.Should().Be(HotkeyAction.ToggleVr);
        viewModel.ToggleVr.Label.Should().Be("VR on / off");
        viewModel.RecenterVr.Action.Should().Be(HotkeyAction.RecenterVr);
        viewModel.RecenterVr.Label.Should().Be("Recenter in VR");
        viewModel.PlaceVr.Action.Should().Be(HotkeyAction.PlaceVr);
        viewModel.PlaceVr.Label.Should().Be("Place in VR (hold)");
        viewModel.EditVr.Action.Should().Be(HotkeyAction.EditVr);
        viewModel.EditVr.Label.Should().Be("Edit in VR on / off");
        viewModel.All.Should().Equal(
            viewModel.Lock, viewModel.Overlay, viewModel.Scan, viewModel.Replan, viewModel.Discard, viewModel.Undo, viewModel.Redo, viewModel.ResetView,
            viewModel.ToggleVr, viewModel.RecenterVr, viewModel.PlaceVr, viewModel.EditVr);
    }

    [Fact]
    public void The_scan_hotkey_is_F3_by_default_and_null_turns_it_off()
    {
        // The one default (D104); null in the file is the player's Clear.
        Create().Scan.Display.Should().Be("F3");
        Create(new HotkeySettings()).Scan.Display.Should().Be("F3");
        Create(new HotkeySettings(ScanContracts: null)).Scan.Hotkey.Should().BeNull();
        Create(new HotkeySettings(ScanContracts: "Ctrl+Alt+S")).Scan.Display.Should().Be("Ctrl+Alt+S");
    }

    [Fact]
    public void F3_is_refused_for_another_action_while_the_scan_has_it()
    {
        var viewModel = Create();

        viewModel.Lock.RecordCommand.Execute(null);
        viewModel.Lock.Capture(HotkeyModifiers.None, VK_F3);

        viewModel.Lock.Problem.Should().Be($"F3 is already used for {HotkeyEditor.ScanLabel}.");
        _set.Should().BeEmpty();
    }

    [Fact]
    public void The_reset_view_hotkey_is_not_set_by_default_and_comes_from_the_file()
    {
        // No defaults (D17), like undo and redo (K2.4).
        Create().ResetView.Hotkey.Should().BeNull();
        Create(new HotkeySettings(ResetView: "Ctrl+Alt+V")).ResetView.Display.Should().Be("Ctrl+Alt+V");
    }

    [Fact]
    public void The_undo_combination_is_refused_for_the_reset_view()
    {
        var viewModel = Create(new HotkeySettings(Undo: "Ctrl+Alt+H"));

        viewModel.ResetView.RecordCommand.Execute(null);
        viewModel.ResetView.Capture(CtrlAlt, VK_H);

        viewModel.ResetView.Problem.Should().Be($"Ctrl+Alt+H is already used for {HotkeyEditor.UndoLabel}.");
        _set.Should().BeEmpty();
    }

    [Fact]
    public void The_undo_and_redo_hotkeys_are_not_set_by_default_and_come_from_the_file()
    {
        Create().Undo.Hotkey.Should().BeNull();
        Create().Redo.Hotkey.Should().BeNull();
        Create(new HotkeySettings(Undo: "Ctrl+Alt+Z", Redo: "Ctrl+Alt+Y")).Undo.Display.Should().Be("Ctrl+Alt+Z");
        Create(new HotkeySettings(Undo: "Ctrl+Alt+Z", Redo: "Ctrl+Alt+Y")).Redo.Display.Should().Be("Ctrl+Alt+Y");
    }

    [Fact]
    public void The_discard_hotkey_is_not_set_by_default_and_comes_from_the_file()
    {
        // No defaults (D17), like the re-plan (D66).
        Create().Discard.Hotkey.Should().BeNull();
        Create(new HotkeySettings(DiscardPlan: "Ctrl+Alt+D")).Discard.Display.Should().Be("Ctrl+Alt+D");
    }

    [Fact]
    public void The_replan_combination_is_refused_for_the_discard()
    {
        var viewModel = Create(new HotkeySettings(Replan: "Ctrl+Alt+H"));

        viewModel.Discard.RecordCommand.Execute(null);
        viewModel.Discard.Capture(CtrlAlt, VK_H);

        viewModel.Discard.Problem.Should().Be($"Ctrl+Alt+H is already used for {HotkeyEditor.ReplanLabel}.");
        _set.Should().BeEmpty();
    }

    [Fact]
    public void The_replan_hotkey_is_not_set_by_default_and_comes_from_the_file()
    {
        // No defaults (D17), like the sync (D44): without an entry there is no hotkey.
        Create().Replan.Hotkey.Should().BeNull();
        Create(new HotkeySettings(Replan: "Ctrl+Alt+R")).Replan.Display.Should().Be("Ctrl+Alt+R");
    }

    [Fact]
    public void Recording_the_replan_hotkey_sets_it_and_clear_removes_it()
    {
        var viewModel = Create();

        viewModel.Replan.RecordCommand.Execute(null);
        viewModel.Replan.Capture(CtrlAlt, VK_L);
        viewModel.Replan.ClearCommand.Execute(null);

        _set.Should().Equal((HotkeyAction.Replan, Key("Ctrl+Alt+L")), (HotkeyAction.Replan, (Hotkey?)null));
        viewModel.Replan.Hotkey.Should().BeNull();
    }

    [Fact]
    public void A_set_hotkey_of_the_other_action_counts_for_the_conflict_check()
    {
        var viewModel = Create();
        viewModel.Lock.RecordCommand.Execute(null);
        viewModel.Lock.Capture(CtrlAlt, VK_H);

        viewModel.Overlay.RecordCommand.Execute(null);
        viewModel.Overlay.Capture(CtrlAlt, VK_H);

        viewModel.Overlay.Problem.Should().Contain("already used for");
    }
    // T14.4: the three VR hotkeys in the settings window's VR section, with the numpad rule of T14.3b and the same
    // conflict check as every other hotkey (one list, All).

    [Fact]
    public void The_vr_hotkeys_come_from_the_file_and_are_not_set_by_default()
    {
        Create().ToggleVr.Hotkey.Should().BeNull();
        Create().RecenterVr.Hotkey.Should().BeNull();
        Create().PlaceVr.Hotkey.Should().BeNull();
        Create().EditVr.Hotkey.Should().BeNull("F1 is the suggestion, not the default (D104, D132)");

        var viewModel = Create(new HotkeySettings(ToggleVr: "Ctrl+Alt+V", RecenterVr: "Num5", PlaceVr: "Num0", EditVr: "F1"));

        viewModel.ToggleVr.Display.Should().Be("Ctrl+Alt+V");
        viewModel.RecenterVr.Display.Should().Be("Num5");
        viewModel.PlaceVr.Display.Should().Be("Num0");
        viewModel.EditVr.Display.Should().Be("F1");
        _calls.Should().BeEmpty();
    }

    [Fact]
    public void Vr_edit_takes_the_mobiglas_key_without_a_modifier()
    {
        // K15, D132 (E4): the same key as the mobiGlas, so opening it unlocks the overlay and closing it locks again.
        var viewModel = Create();

        viewModel.EditVr.RecordCommand.Execute(null);
        viewModel.EditVr.Capture(HotkeyModifiers.None, VK_F1);

        viewModel.EditVr.Problem.Should().BeNull();
        _set.Should().Equal((HotkeyAction.EditVr, Key("F1")));
    }

    [Fact]
    public void The_vr_edit_hint_names_the_mobiglas_key()
    {
        HotkeysViewModel.EditVrHint.Should().Be(
            "Bind the same key as your mobiGlas (F1): opening it unlocks the overlay, closing it locks again.");
    }

    [Theory]
    [InlineData(HotkeyAction.ToggleVr)]
    [InlineData(HotkeyAction.RecenterVr)]
    [InlineData(HotkeyAction.PlaceVr)]
    [InlineData(HotkeyAction.EditVr)]
    public void Numpad_5_without_a_modifier_is_taken_with_numlock_on_and_off(HotkeyAction action)
    {
        var viewModel = Create();
        var editor = viewModel.All.Single(e => e.Action == action);

        editor.RecordCommand.Execute(null);
        editor.Capture(HotkeyModifiers.None, VK_NUMPAD5);
        editor.RecordCommand.Execute(null);
        editor.Capture(HotkeyModifiers.None, VK_CLEAR);

        editor.Problem.Should().BeNull();
        editor.Display.Should().Be("Num5");
        _set.Should().Equal((action, Key("Num5")), (action, Key("Num5")));
    }

    [Fact]
    public void A_letter_without_a_modifier_is_refused_and_an_f_key_taken()
    {
        var viewModel = Create();

        viewModel.RecenterVr.RecordCommand.Execute(null);
        viewModel.RecenterVr.Capture(HotkeyModifiers.None, VK_L);

        viewModel.RecenterVr.Problem.Should().Contain("needs Ctrl, Alt or Win");
        viewModel.RecenterVr.IsRecording.Should().BeTrue();

        viewModel.RecenterVr.Capture(HotkeyModifiers.None, VK_F5);

        viewModel.RecenterVr.Display.Should().Be("F5");
        _set.Should().Equal((HotkeyAction.RecenterVr, Key("F5")));
    }

    [Fact]
    public void A_vr_hotkey_is_refused_for_another_action_and_the_other_way_round()
    {
        var viewModel = Create(new HotkeySettings("Ctrl+Alt+L", null, PlaceVr: "Num0"));

        viewModel.ToggleVr.RecordCommand.Execute(null);
        viewModel.ToggleVr.Capture(CtrlAlt, VK_L);
        viewModel.Undo.RecordCommand.Execute(null);
        viewModel.Undo.Capture(HotkeyModifiers.None, VK_NUMPAD0);

        viewModel.ToggleVr.Problem.Should().Be($"Ctrl+Alt+L is already used for {HotkeyEditor.LockLabel}.");
        viewModel.Undo.Problem.Should().Be($"Num0 is already used for {HotkeyEditor.PlaceVrLabel}.");
        _set.Should().BeEmpty();
    }

    [Fact]
    public void Numpad_5_with_numlock_off_counts_as_numpad_5_in_the_conflict_check()
    {
        var viewModel = Create(new HotkeySettings(RecenterVr: "Num5"));

        viewModel.ToggleVr.RecordCommand.Execute(null);
        viewModel.ToggleVr.Capture(HotkeyModifiers.None, VK_CLEAR);

        viewModel.ToggleVr.Problem.Should().Be($"Num5 is already used for {HotkeyEditor.RecenterVrLabel}.");
    }
}
