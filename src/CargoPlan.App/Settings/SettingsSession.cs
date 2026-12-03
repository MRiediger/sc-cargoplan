using System.IO;
using System.Windows;
using System.Windows.Threading;
using CargoPlan.App.Hotkeys;
using CargoPlan.App.ShipView;
using CargoPlan.App.Theme;
using CargoPlan.App.ViewModels;

namespace CargoPlan.App.Settings;

/// <summary>
/// The one owner of the current <see cref="AppSettings"/> while the app runs (D34). Startup and the settings window
/// apply through the same method, and window bounds and look are saved from the same record, so neither overwrites the
/// other with an old copy.
/// </summary>
public sealed class SettingsSession
{
    /// <summary>Same rest as window bounds and plan (D13, D30): a slider drag writes once, not per step.</summary>
    public static readonly TimeSpan Debounce = TimeSpan.FromMilliseconds(500);

    private readonly ResourceDictionary _resources;
    private readonly OverlayViewModel _viewModel;
    private readonly string _path;
    private readonly DispatcherTimer _timer = new() { Interval = Debounce };

    // What the last look change had corrected: the notice stays after saving, so a wrong slider limit can't hide (D34).
    private string? _corrections;

    // The migration's hint, a hotkey it took (T10.4a): stays for the run, every successful save shows it again (B14).
    private string? _hint;

    // Set after the first backup succeeded, not before: a failed copy writes nothing and the next save tries again (D47).
    private bool _backedUp;

    /// <summary>Applies <paramref name="settings"/> at once, before any window exists; writes nothing (D31: the file stays as the player left it until a change).</summary>
    /// <param name="settings">As loaded, checked by <see cref="AppearanceRules"/>.</param>
    public SettingsSession(ResourceDictionary resources, OverlayViewModel viewModel, string path, AppSettings settings)
    {
        _resources = resources;
        _viewModel = viewModel;
        _path = path;
        _timer.Tick += OnTick;
        Current = settings;
        ApplyLook();
        _viewModel.OutlineMode = ShipOutline;
        _viewModel.HoloOpacity = Current.HoloOpacity;
        _viewModel.HoloHullColor = Current.HoloHullColor;
        _viewModel.HoloEdgeColor = Current.HoloEdgeColor;
        _viewModel.MaxZoomPxPerCell = Current.ShipView.MaxZoomPxPerCell;
    }

    public AppSettings Current { get; private set; }

    /// <summary>
    /// From the settings window: the same check as loading (<see cref="AppearanceRules.Normalize(AppearanceSettings)"/>),
    /// so what the overlay shows now is what it shows after a restart; applied at once, saved after <see cref="Debounce"/>.
    /// </summary>
    public void ChangeLook(AppearanceSettings appearance, LegendSettings legend)
    {
        var (checkedAppearance, appearanceProblems) = AppearanceRules.Normalize(appearance);
        var (checkedLegend, legendProblems) = AppearanceRules.Normalize(legend);
        _corrections = SettingsStore.Corrections([.. legendProblems, .. appearanceProblems]);
        if (_corrections is not null)
        {
            _viewModel.SetNotice(NoticeSource.Settings, _corrections);
        }

        Current = Current with { Appearance = checkedAppearance, Legend = checkedLegend };
        ApplyLook();
        _timer.Stop();
        _timer.Start();
    }

    /// <summary>
    /// From the settings window, once the hotkey is set (D35): saved after <see cref="Debounce"/> as canonical
    /// text. null clears the action and is written as null, so the key stays visible in the file; missing reads the same,
    /// except for the scan, whose missing key is F3 (D104): there the written null is what keeps it off. The VR hotkeys
    /// are the exception the other way: cleared, they leave the file (T14.3b, <see cref="HotkeySettings"/>).
    /// </summary>
    public void ChangeHotkey(HotkeyAction action, Hotkey? hotkey)
    {
        var hotkeys = Current.Hotkeys;
        var text = hotkey?.ToString();
        Current = Current with
        {
            Hotkeys = action switch
            {
                HotkeyAction.ToggleLock => hotkeys with { ToggleLock = text },
                HotkeyAction.ToggleOverlay => hotkeys with { ToggleOverlay = text },
                HotkeyAction.Replan => hotkeys with { Replan = text },
                HotkeyAction.DiscardPlan => hotkeys with { DiscardPlan = text },
                HotkeyAction.Undo => hotkeys with { Undo = text },
                HotkeyAction.Redo => hotkeys with { Redo = text },
                HotkeyAction.ResetView => hotkeys with { ResetView = text },
                HotkeyAction.ScanContracts => hotkeys with { ScanContracts = text },
                HotkeyAction.ToggleVr => hotkeys with { ToggleVr = text },
                HotkeyAction.RecenterVr => hotkeys with { RecenterVr = text },
                HotkeyAction.PlaceVr => hotkeys with { PlaceVr = text },
                HotkeyAction.EditVr => hotkeys with { EditVr = text },
                _ => throw new ArgumentOutOfRangeException(nameof(action), action, null),
            },
        };
        _timer.Stop();
        _timer.Start();
    }

    /// <summary>
    /// From a ship change in the overlay header (T7.2b): saved after <see cref="Debounce"/> like a hotkey. Applying it is the
    /// overlay's job (it replans, D59); the start's fallback ship never comes here, so the file keeps the choice.
    /// The recent ships come along: the overlay keeps them (T7.2c).
    /// </summary>
    public void ChangeShip(string shipId, IReadOnlyList<string> recentShips)
    {
        if (shipId == Current.Ship)
        {
            return;
        }

        Current = Current with { Ship = shipId, RecentShips = recentShips };
        _timer.Stop();
        _timer.Start();
    }

    /// <summary>The tool windows' mode (D36); the overlay switches the open ones, new ones read it here.</summary>
    public ToolWindowTheme ToolWindowTheme => ToolWindowThemes.Parse(Current.ToolWindowTheme);

    /// <summary>
    /// From the settings window: saved after <see cref="Debounce"/> like a hotkey. Applying it is the overlay's job: it owns
    /// the tool windows, this session only the overlay's look.
    /// </summary>
    public void ChangeToolWindowTheme(ToolWindowTheme theme)
    {
        Current = Current with { ToolWindowTheme = ToolWindowThemes.ToName(theme) };
        _timer.Stop();
        _timer.Start();
    }

    /// <summary>What lies behind the racks in the ship view (D62, D63).</summary>
    public ShipOutlineMode ShipOutline => ShipOutlineModes.Parse(Current.ShipOutline);

    /// <summary>The switch "Download ship holograms" (D63).</summary>
    public bool DownloadShipHolograms => Current.DownloadShipHolograms;

    /// <summary>
    /// Look or download switch changed: the composition root asks the hologram loader again. An event, not a call into
    /// the loader: the session owns settings and the overlay's look, the loader belongs to the app.
    /// </summary>
    public event EventHandler? ShipViewChanged;

    /// <summary>From the settings window: the overlay redraws at once (D30), saved after <see cref="Debounce"/>.</summary>
    public void ChangeShipOutline(ShipOutlineMode mode)
    {
        _viewModel.OutlineMode = mode;
        Current = Current with { ShipOutline = ShipOutlineModes.ToName(mode) };
        _timer.Stop();
        _timer.Start();
        ShipViewChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>The hologram backdrop's opacity (D63).</summary>
    public double HoloOpacity => Current.HoloOpacity;

    /// <summary>
    /// From the settings window's slider: the overlay redraws at once (D30), saved after <see cref="Debounce"/>, so a drag
    /// writes once. Not checked again: the slider only hands over values in range (A6).
    /// </summary>
    public void ChangeHoloOpacity(double opacity)
    {
        _viewModel.HoloOpacity = opacity;
        Current = Current with { HoloOpacity = opacity };
        _timer.Stop();
        _timer.Start();
    }

    /// <summary>
    /// From the settings window's two colour fields (D63): the overlay redraws at once (D30), saved after
    /// <see cref="Debounce"/>. Not checked again: the fields hand over opaque "#AARRGGBB" only (A6).
    /// </summary>
    public void ChangeHoloColors(string hull, string edge)
    {
        _viewModel.HoloHullColor = hull;
        _viewModel.HoloEdgeColor = edge;
        Current = Current with { HoloHullColor = hull, HoloEdgeColor = edge };
        _timer.Stop();
        _timer.Start();
    }

    /// <summary>The max zoom of the ship view in pixels per cell (D76).</summary>
    public double MaxZoom => Current.ShipView.MaxZoomPxPerCell;

    /// <summary>
    /// From the settings window's slider: the view follows at once (D30), a framing above the new limit shrinks; saved after
    /// <see cref="Debounce"/>. Not checked again: the slider only hands over values in range (A6).
    /// </summary>
    public void ChangeMaxZoom(double pxPerCell)
    {
        _viewModel.MaxZoomPxPerCell = pxPerCell;
        Current = Current with { ShipView = Current.ShipView with { MaxZoomPxPerCell = pxPerCell } };
        _timer.Stop();
        _timer.Start();
    }

    /// <summary>
    /// From the overlay (K1.2): the cameras per ship after the player turned, zoomed, panned or reset the view. Saved after
    /// <see cref="Debounce"/> of rest, so a drag that changes them every frame writes once at its end (T3.4).
    /// </summary>
    public void ChangeCameras(IReadOnlyDictionary<string, ShipCamera> cameras)
    {
        Current = Current with { ShipView = Current.ShipView with { Cameras = cameras } };
        _timer.Stop();
        _timer.Start();
    }

    /// <summary>From the settings window (D63): saved after <see cref="Debounce"/>; the loader follows via <see cref="ShipViewChanged"/>.</summary>
    public void ChangeDownloadShipHolograms(bool download)
    {
        if (download == Current.DownloadShipHolograms)
        {
            return;
        }

        Current = Current with { DownloadShipHolograms = download };
        _timer.Stop();
        _timer.Start();
        ShipViewChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// The update settings changed (T11.2): an open settings window shows a Skip from the overlay. Carries the new ones.
    /// </summary>
    public event EventHandler<UpdateSettings>? UpdatesChanged;

    /// <summary>The settings window's switch (U8, D109): saved after <see cref="Debounce"/>, read by the next start.</summary>
    public void ChangeCheckOnStartup(bool check) => ChangeUpdates(Current.Updates with { CheckOnStartup = check });

    /// <summary>
    /// The overlay's Skip (U3) or the settings window's Clear (null, U8): saved after <see cref="Debounce"/> like every
    /// change (D30), so the next start's check reads it.
    /// </summary>
    public void ChangeSkippedVersion(string? version) => ChangeUpdates(Current.Updates with { SkippedVersion = version });

    /// <summary>The ship data settings changed (T12.3): an open settings window shows a Skip from the ship data line.</summary>
    public event EventHandler<UpdateSettings>? ShipDataChanged;

    /// <summary>The Ship data section's switch: saved after <see cref="Debounce"/>, read by the next start.</summary>
    public void ChangeShipDataCheckOnStartup(bool check) => ChangeShipData(Current.ShipData with { CheckOnStartup = check });

    /// <summary>The ship data line's Skip (a release tag) or the Ship data section's Clear (null).</summary>
    public void ChangeShipDataSkippedVersion(string? version) => ChangeShipData(Current.ShipData with { SkippedVersion = version });

    /// <summary>
    /// The routes section changed (T13.3): the Plan tab's filter and an open settings window show a change the other made.
    /// Carries the new section.
    /// </summary>
    public event EventHandler<RoutesSettings>? RoutesChanged;

    /// <summary>
    /// The route planner's tab, rank or faction changed (T13.2): saved after <see cref="Debounce"/> like every change
    /// (D30), so the next start opens the same tab and the boards (T13.3) read the rank.
    /// </summary>
    public void ChangeRoutes(RoutesSettings routes)
    {
        if (routes == Current.Routes)
        {
            return;
        }

        Current = Current with { Routes = routes };
        _timer.Stop();
        _timer.Start();
        RoutesChanged?.Invoke(this, routes);
    }

    /// <summary>Raised after a VR change: the settings window's VR section and the mirror follow it (T14.4).</summary>
    public event EventHandler<VrSettings>? VrChanged;

    /// <summary>
    /// The VR toggle (vr.enabled), the place mode's release (yaw, pitch) (T14.3b) and the settings window's VR section
    /// (T14.4): saved after <see cref="Debounce"/> like every change (D30). The first change writes <c>vr</c> into the file
    /// (T14.3a: not before); the values in force again are no change, so a reset with nothing set writes no <c>vr</c>.
    /// Applying it is the listeners' of <see cref="VrChanged"/> and the caller's: the toggle is the view model's wish.
    /// </summary>
    public void ChangeVr(VrSettings vr)
    {
        if (vr == Current.EffectiveVr)
        {
            return;
        }

        Current = Current with { Vr = vr };
        _timer.Stop();
        _timer.Start();
        VrChanged?.Invoke(this, vr);
    }

    private void ChangeShipData(UpdateSettings shipData)
    {
        if (shipData == Current.ShipData)
        {
            return;
        }

        Current = Current with { ShipData = shipData };
        _timer.Stop();
        _timer.Start();
        ShipDataChanged?.Invoke(this, shipData);
    }

    private void ChangeUpdates(UpdateSettings updates)
    {
        if (updates == Current.Updates)
        {
            return;
        }

        Current = Current with { Updates = updates };
        _timer.Stop();
        _timer.Start();
        UpdatesChanged?.Invoke(this, updates);
    }

    /// <summary>
    /// From <see cref="WindowBoundsSaver"/>, which has debounced already: saved at once, a pending look change with it.
    /// </summary>
    public void ChangeBounds(WindowBounds bounds)
    {
        if (bounds == Current.Overlay)
        {
            return;
        }

        Current = Current with { Overlay = bounds };
        Save();
    }

    /// <summary>The settings window's <see cref="WindowBoundsSaver"/> (K14): like <see cref="ChangeBounds"/>.</summary>
    public void ChangeSettingsWindowBounds(WindowBounds bounds) =>
        ChangeToolWindows((Current.ToolWindows ?? new()) with { Settings = bounds });

    /// <summary>The editor's <see cref="WindowBoundsSaver"/> (K14): like <see cref="ChangeBounds"/>.</summary>
    public void ChangeEditorBounds(WindowBounds bounds) =>
        ChangeToolWindows((Current.ToolWindows ?? new()) with { Editor = bounds });

    private void ChangeToolWindows(ToolWindowBounds toolWindows)
    {
        if (toolWindows == Current.ToolWindows)
        {
            return;
        }

        Current = Current with { ToolWindows = toolWindows };
        Save();
    }

    /// <summary>
    /// Writes the settings now, backing up the file first (D47): at the start, when the migration to schema 3 took a hotkey
    /// the player had set (T10.4a), so <paramref name="hint"/> comes once and the old file stays as settings.json.bak.
    /// The hint shows once the file is written and stays for the run (B14); a failed write says so instead, the next
    /// successful save shows the hint, and if none comes the next start tries again.
    /// </summary>
    /// <param name="problem">The load's problem, shown with the hint until the next save.</param>
    public void WriteBack(string hint, string? problem = null)
    {
        _hint = hint;
        if (Save())
        {
            _viewModel.SetNotice(NoticeSource.Settings, Lines(problem, _hint));
        }
    }

    private static string? Lines(params string?[] lines) =>
        lines.Where(line => line is not null).ToArray() is { Length: > 0 } some ? string.Join(Environment.NewLine, some) : null;

    /// <summary>Writes only what is still pending: closing without a change leaves the file alone.</summary>
    public void Flush()
    {
        if (_timer.IsEnabled)
        {
            Save();
        }
    }

    /// <summary>The one way from settings to the overlay, at startup and on every change: theme resources, legend layout and stop palette.</summary>
    private void ApplyLook()
    {
        ThemeResources.Apply(_resources, Current.Appearance);
        _viewModel.IsLegendVisible = Current.Legend.Visible;
        _viewModel.LegendPosition = LegendPosition.Parse(Current.Legend.Position);
        _viewModel.LegendMaxHeightShare = Current.Legend.MaxHeightShare;
        _viewModel.StopPalette = StopPalettes.For(StopPaletteNames.Parse(Current.Appearance.Crates.StopPalette));
    }

    private void OnTick(object? sender, EventArgs e) => Save();

    /// <returns>false if the file couldn't be written; the notice line says so.</returns>
    private bool Save()
    {
        _timer.Stop();
        try
        {
            if (!_backedUp)
            {
                SettingsStore.BackUp(_path);
                _backedUp = true;
            }

            SettingsStore.Save(_path, Current);

            // A load or save problem is solved once the file is written; a correction of the last change and the
            // migration's hint are not (D34, B14).
            _viewModel.SetNotice(NoticeSource.Settings, Lines(_corrections, _hint));
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Saves only happen on changes, and an unchanged text raises no PropertyChanged: no spam.
            var problem = $"Settings not saved ({ex.Message}).";
            AppLog.Write("Settings", $"{problem} [{ex.GetType().Name}]");
            _viewModel.SetNotice(NoticeSource.Settings, problem);
            return false;
        }
    }
}
