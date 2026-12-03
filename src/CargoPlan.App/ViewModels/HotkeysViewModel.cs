using CargoPlan.App.Hotkeys;
using CargoPlan.App.Settings;

namespace CargoPlan.App.ViewModels;

/// <summary>
/// The Hotkeys section of the settings window (T4.4, D35): every action, so one can refuse another's combination by
/// name. No defaults but the scan's F3 (D17, D104); the re-plan came with B4 (D66), the discard with K2.3, the scan with
/// T10.3. The three VR hotkeys (T14.4) show in the window's VR section, but are checked in the same list.
/// </summary>
public sealed class HotkeysViewModel
{
    public const string Hint = "Ctrl, Alt or Win required, except for F keys and the numpad. Hotkeys work while Star Citizen or CargoPlan is in front. The keys reach the game and Windows too, so pick ones neither uses.";

    /// <summary>Under the VR section's hotkeys (T14.4): only Numpad 5 has a code of its own with NumLock off (T14.3b).</summary>
    public const string VrHint = "Numpad keys need NumLock on; Numpad 5 works either way.";

    /// <summary>
    /// Under the VR rows (K15, D132, E4): F1 is a suggestion, not a default (D104). Shared with the mobiGlas, the key keeps
    /// VR edit in step with it; leaving the overlay only pauses VR edit, so nothing turns it around.
    /// </summary>
    public const string EditVrHint = "Bind the same key as your mobiGlas (F1): opening it unlocks the overlay, closing it locks again.";

    /// <summary>
    /// Under the scan's row (D108): clearing the key is how scanning is turned off, and the OCR then stays unloaded. No
    /// number of megabytes: it would age with every model or runtime version; D108 and the wiki hold it.
    /// </summary>
    public const string ScanHint = "Open a contract in the mobiGlas and press the key. Clear it to turn scanning off: the OCR then doesn't load at start; the editor's Scan button still works.";

    private readonly Func<HotkeyAction, Hotkey?, string?> _set;

    /// <param name="settings">As the session holds them; null = <see cref="HotkeySettings.Default"/>.</param>
    /// <param name="set">Sets the hotkey and saves it, or returns why not; null clears.</param>
    /// <param name="suspend">Stops our hotkeys while a combination is recorded.</param>
    /// <param name="resume">Lets them fire again.</param>
    public HotkeysViewModel(HotkeySettings? settings, Func<HotkeyAction, Hotkey?, string?> set, Action suspend, Action resume)
    {
        _set = set;
        settings ??= HotkeySettings.Default;
        Lock = new(HotkeyAction.ToggleLock, HotkeyEditor.LockLabel, settings.ToggleLock, Commit, suspend, resume);
        Overlay = new(HotkeyAction.ToggleOverlay, HotkeyEditor.OverlayLabel, settings.ToggleOverlay, Commit, suspend, resume);
        Scan = new(HotkeyAction.ScanContracts, HotkeyEditor.ScanLabel, settings.ScanContracts, Commit, suspend, resume);
        Replan = new(HotkeyAction.Replan, HotkeyEditor.ReplanLabel, settings.Replan, Commit, suspend, resume);
        Discard = new(HotkeyAction.DiscardPlan, HotkeyEditor.DiscardLabel, settings.DiscardPlan, Commit, suspend, resume);
        Undo = new(HotkeyAction.Undo, HotkeyEditor.UndoLabel, settings.Undo, Commit, suspend, resume);
        Redo = new(HotkeyAction.Redo, HotkeyEditor.RedoLabel, settings.Redo, Commit, suspend, resume);
        ResetView = new(HotkeyAction.ResetView, HotkeyEditor.ResetViewLabel, settings.ResetView, Commit, suspend, resume);
        ToggleVr = new(HotkeyAction.ToggleVr, HotkeyEditor.ToggleVrLabel, settings.ToggleVr, Commit, suspend, resume);
        RecenterVr = new(HotkeyAction.RecenterVr, HotkeyEditor.RecenterVrLabel, settings.RecenterVr, Commit, suspend, resume);
        PlaceVr = new(HotkeyAction.PlaceVr, HotkeyEditor.PlaceVrLabel, settings.PlaceVr, Commit, suspend, resume);
        EditVr = new(HotkeyAction.EditVr, HotkeyEditor.EditVrLabel, settings.EditVr, Commit, suspend, resume);
    }

    public HotkeyEditor Lock { get; }

    public HotkeyEditor Overlay { get; }

    public HotkeyEditor Scan { get; }

    public HotkeyEditor Replan { get; }

    public HotkeyEditor Discard { get; }

    public HotkeyEditor Undo { get; }

    public HotkeyEditor Redo { get; }

    public HotkeyEditor ResetView { get; }

    public HotkeyEditor ToggleVr { get; }

    public HotkeyEditor RecenterVr { get; }

    public HotkeyEditor PlaceVr { get; }

    public HotkeyEditor EditVr { get; }

    /// <summary>Every editor, in the window's order (the VR ones last, in their section); the window cancels their recordings.</summary>
    public IEnumerable<HotkeyEditor> All => [Lock, Overlay, Scan, Replan, Discard, Undo, Redo, ResetView, ToggleVr, RecenterVr, PlaceVr, EditVr];

    private string? Commit(HotkeyEditor editor, Hotkey? hotkey) =>
        hotkey is not null && All.FirstOrDefault(other => !ReferenceEquals(other, editor) && other.Hotkey == hotkey) is { } taken
            ? $"{hotkey} is already used for {taken.Label}."
            : _set(editor.Action, hotkey);
}
