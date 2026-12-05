using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using CargoPlan.App.Hotkeys;
using CargoPlan.App.Settings;
using CargoPlan.App.Theme;
using CargoPlan.App.ViewModels;
using Microsoft.Win32;

namespace CargoPlan.App;

/// <summary>
/// The settings window (D30, D34): the state lives in <see cref="SettingsViewModel"/>, applying and saving in the
/// session. Owned by the overlay: closes with it, stays above it, hides with it and while auto-locked.
/// </summary>
public partial class SettingsWindow : Window
{
    // The colour picker that is open, if any: only one, a click elsewhere closes it (StaysOpen=False).
    private Popup? _openPicker;

    private const string LookFilter = $"SC-CargoPlan look (*{LookFile.Extension})|*{LookFile.Extension}|All files (*.*)|*.*";

    private readonly SettingsViewModel _viewModel;
    private readonly HotkeysViewModel _hotkeys;
    private readonly UpdateSettingsViewModel _updates;
    private readonly UpdateSettingsViewModel _shipData;
    private readonly RoutesSettingsViewModel _routes;
    private readonly VrSettingsViewModel _vr;

    /// <param name="hotkeys">The Hotkeys section's own data context: hotkeys are no part of the look (D35).</param>
    /// <param name="updates">The Updates section's own data context (T11.2): no part of the look either.</param>
    /// <param name="shipData">The Ship data section's own data context (T12.3), the same kind as <paramref name="updates"/>.</param>
    /// <param name="routes">The Plan tab section's own data context (T13.3).</param>
    /// <param name="vr">The VR section's own data context (T14.4); its hotkey rows take <paramref name="hotkeys"/>.</param>
    /// <param name="theme">The tool windows' mode (D36); the overlay switches it later through <see cref="ToolWindowThemer"/>.</param>
    /// <param name="owner">Must already be shown: Owner rejects a window that was never shown.</param>
    public SettingsWindow(
        SettingsViewModel viewModel,
        HotkeysViewModel hotkeys,
        UpdateSettingsViewModel updates,
        UpdateSettingsViewModel shipData,
        RoutesSettingsViewModel routes,
        VrSettingsViewModel vr,
        OverlayViewModel overlay,
        ToolWindowTheme theme,
        Window owner)
    {
        // Before InitializeComponent, so the own styles in the XAML find Fluent's with BasedOn (D36).
        ToolWindowThemer.Apply(this, theme);
        InitializeComponent();
        DataContext = viewModel;
        _viewModel = viewModel;
        _hotkeys = hotkeys;
        _updates = updates;
        _shipData = shipData;
        _routes = routes;
        _vr = vr;
        HotkeysSection.DataContext = hotkeys;
        VrSection.DataContext = vr;
        VrHotkeysPanel.DataContext = hotkeys;
        UpdatesSection.DataContext = updates;
        ShipDataSection.DataContext = shipData;
        RoutesSection.DataContext = routes;
        routes.Resetting += OnRoutesResetting;
        Owner = owner;
        OverlayWindow.HideWithOverlay(this, overlay);

        // A popup is a window of its own and stays when this one hides. Hidden means Star Citizen just took the cursor:
        // the tractor-beam grab, and a colour pad left standing would catch exactly that click (T4.2c). A recording
        // ends too, or our hotkeys would stay suspended in flight (D35).
        IsVisibleChanged += (_, _) =>
        {
            ClosePicker();
            CancelRecording();
        };
    }

    // The Plan tab section's reset takes its colours too, which are the look's (K17, D30).
    private void OnRoutesResetting(object? sender, EventArgs e) => _viewModel.ResetPlan();

    protected override void OnClosed(EventArgs e)
    {
        CancelRecording();
        _updates.Detach();
        _shipData.Detach();
        _routes.Resetting -= OnRoutesResetting;
        _routes.Detach();
        _vr.Detach();
        base.OnClosed(e);
    }

    /// <summary>
    /// Esc closes an open colour picker, otherwise the window, like X: there is nothing to cancel (D30). The picker is
    /// checked here because its key events bubble from the popup into this window, and with the focus on the swatch they
    /// start here anyway. KeyDown, not PreviewKeyDown: an open combo box closes its list on Esc first and marks the key
    /// handled, so the window stays.
    /// </summary>
    private void OnKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Escape)
        {
            return;
        }

        if (_openPicker is not null)
        {
            ClosePicker();
        }
        else
        {
            Close();
        }

        e.Handled = true;
    }

    /// <summary>
    /// While a hotkey records, every key belongs to it: no Esc closing the window, no Space pressing the button. Esc
    /// cancels; a modifier alone waits for the key after it.
    /// </summary>
    private void OnHotkeyKeyDown(object sender, KeyEventArgs e)
    {
        if (sender is not FrameworkElement { DataContext: HotkeyEditor { IsRecording: true } editor })
        {
            return;
        }

        e.Handled = true;
        if (e.Key == Key.Escape)
        {
            editor.Cancel();
        }
        else if (RecordedKey.From(e.Key, e.SystemKey, Keyboard.Modifiers) is var (modifiers, virtualKey))
        {
            editor.Capture(modifiers, virtualKey);
        }
    }

    // Clicked elsewhere, Alt+Tab, window hidden: the recording ends and our hotkeys come back.
    private void OnHotkeyLostFocus(object sender, KeyboardFocusChangedEventArgs e)
    {
        if (sender is FrameworkElement { DataContext: HotkeyEditor editor })
        {
            editor.Cancel();
        }
    }

    private void CancelRecording()
    {
        foreach (var editor in _hotkeys.All)
        {
            editor.Cancel();
        }
    }

    // Microsoft.Win32 dialogs ship with WPF, like the editor's Import.
    // Source: https://learn.microsoft.com/dotnet/desktop/wpf/windows/how-to-open-common-system-dialog-box
    // Look files (K4.3): the dialogs here, reading and writing in the view model, which tests run without a window.
    // A name typed without an extension gets one taken from the filter first, DefaultExt only if the filter gives none;
    // how the dialog reads the double extension from the filter isn't documented, so the gate checks it by hand.
    // Source: https://learn.microsoft.com/dotnet/api/microsoft.win32.filedialog.defaultext (Remarks)
    private void OnExportLook(object sender, RoutedEventArgs e)
    {
        SaveFileDialog dialog = new()
        {
            Title = "Export look",
            Filter = LookFilter,
            DefaultExt = LookFile.Extension,
            AddExtension = true,
            FileName = "my-look" + LookFile.Extension,
        };
        if (dialog.ShowDialog(this) == true)
        {
            _viewModel.ExportLook(dialog.FileName);
        }
    }

    private void OnImportLook(object sender, RoutedEventArgs e)
    {
        OpenFileDialog dialog = new() { Title = "Import look", Filter = LookFilter };
        if (dialog.ShowDialog(this) == true)
        {
            _viewModel.ImportLook(dialog.FileName);
        }
    }

    private void OnPickerOpened(object? sender, EventArgs e) => _openPicker = (Popup?)sender;

    private void OnPickerClosed(object? sender, EventArgs e)
    {
        if (ReferenceEquals(sender, _openPicker))
        {
            _openPicker = null;
        }
    }

    // IsOpen is bound to the swatch button both ways; SetCurrentValue keeps that binding.
    private void ClosePicker() => _openPicker?.SetCurrentValue(Popup.IsOpenProperty, false);
}
