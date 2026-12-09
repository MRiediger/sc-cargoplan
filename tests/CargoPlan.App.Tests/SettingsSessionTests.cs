using System.Windows;
using System.Windows.Media;
using CargoPlan.App.Hotkeys;
using CargoPlan.App.Routing;
using CargoPlan.App.Settings;
using CargoPlan.App.ViewModels;
using CargoPlan.Core.Routing;
using CargoPlan.Core.Ships;
using CargoPlan.Core.Tests;
using Keys = CargoPlan.App.Theme.ThemeResources.Keys;

namespace CargoPlan.App.Tests;

/// <summary>Works on a fresh temp folder per test, like <see cref="SettingsStoreTests"/>. The debounce timer never ticks here: no dispatcher loop runs, so <see cref="SettingsSession.Flush"/> writes.</summary>
public sealed class SettingsSessionTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "CargoPlan.Tests", Guid.NewGuid().ToString("N"));
    private readonly ResourceDictionary _resources = new();
    private readonly OverlayViewModel _viewModel = new(FrozenShips.Load("hull_a"));

    private string SettingsPath => Path.Combine(_folder, "settings.json");

    private static readonly WindowBounds Bounds = new(10, 20, 400, 500);

    private static readonly AppearanceSettings Thick = AppearanceSettings.Default with
    {
        Window = WindowAppearance.Default with { BorderThickness = 4 },
    };

    public void Dispose()
    {
        if (Directory.Exists(_folder))
        {
            Directory.Delete(_folder, recursive: true);
        }
    }

    private SettingsSession Create(AppSettings? settings = null) =>
        new(_resources, _viewModel, SettingsPath, settings ?? AppSettings.Default);

    private AppSettings Saved() => SettingsStore.Load(SettingsPath).Settings;

    [Fact]
    public void Start_applies_the_look_and_the_legend_layout_without_writing()
    {
        Create(AppSettings.Default with { Appearance = Thick, Legend = new LegendSettings(false, "top-right") });

        _resources[Keys.WindowBorderThickness].Should().Be(new Thickness(4));
        _viewModel.IsLegendVisible.Should().BeFalse();
        _viewModel.LegendPosition.Should().Be(LegendPosition.Parse("top-right"));
        File.Exists(SettingsPath).Should().BeFalse();
    }

    [Fact]
    public void ChangeLook_applies_at_once_and_writes_on_flush()
    {
        var session = Create();

        session.ChangeLook(Thick, new LegendSettings(false, "top-center"));

        _resources[Keys.WindowBorderThickness].Should().Be(new Thickness(4));
        _viewModel.IsLegendVisible.Should().BeFalse();
        _viewModel.LegendPosition.Should().Be(LegendPosition.Parse("top-center"));
        File.Exists(SettingsPath).Should().BeFalse();

        session.Flush();

        Saved().Appearance.Should().Be(Thick);
        Saved().Legend.Should().Be(new LegendSettings(false, "top-center"));
    }

    [Fact]
    public void The_legend_height_share_goes_to_the_view_model_at_start_and_on_change()
    {
        // K7: bound by the legend's scroll area, like the legend's other layout values.
        _viewModel.LegendMaxHeightShare.Should().Be(0.5);
        var session = Create(AppSettings.Default with { Legend = new LegendSettings(MaxHeightShare: 0.7) });
        _viewModel.LegendMaxHeightShare.Should().Be(0.7);

        session.ChangeLook(AppearanceSettings.Default, new LegendSettings(MaxHeightShare: 0.25));

        _viewModel.LegendMaxHeightShare.Should().Be(0.25);
    }

    [Fact]
    public void The_stop_palette_goes_to_the_view_model_at_start_and_on_change()
    {
        // K4.2: not a theme resource but a view model property, so the scene and with it the selection stay (D25).
        _viewModel.StopPalette.Should().BeSameAs(ShipView.StopPalettes.OkabeIto);
        var session = Create(AppSettings.Default with
        {
            Appearance = AppearanceSettings.Default with { Crates = CrateAppearance.Default with { StopPalette = "tolMuted" } },
        });
        _viewModel.StopPalette.Should().BeSameAs(ShipView.StopPalettes.TolMuted);
        var scene = _viewModel.Scene;

        session.ChangeLook(AppearanceSettings.Default with { Crates = CrateAppearance.Default with { StopPalette = "tolBright" } }, LegendSettings.Default);

        _viewModel.StopPalette.Should().BeSameAs(ShipView.StopPalettes.TolBright);
        _viewModel.Scene.Should().BeSameAs(scene);
    }

    [Fact]
    public void An_imported_look_changes_the_look_and_nothing_else()
    {
        // K4.3 gate: hotkeys, bounds, cameras, ship and the download switch stay; the window is wired to
        // the session as the overlay wires it.
        var before = AppSettings.Default with
        {
            Overlay = Bounds,
            Hotkeys = new HotkeySettings(ToggleLock: "Ctrl+Alt+L", Undo: "Ctrl+Alt+Z"),
            Ship = "c2_hercules",
            RecentShips = ["c2_hercules", "hull_a"],
            DownloadShipHolograms = false,
            ShipView = new ShipViewSettings(100, new Dictionary<string, ShipCamera> { ["c2_hercules"] = new(30, 20, Distance: 50, Target: new CameraTarget(1, 2, 0)) }),
        };
        var session = Create(before);
        SettingsViewModel window = new(
            before.Appearance, before.Legend, 11, session.ChangeLook,
            session.ToolWindowTheme, session.ChangeToolWindowTheme,
            session.ShipOutline, session.ChangeShipOutline,
            session.DownloadShipHolograms, session.ChangeDownloadShipHolograms,
            session.HoloOpacity, session.ChangeHoloOpacity,
            before.HoloHullColor, before.HoloEdgeColor, session.ChangeHoloColors,
            session.MaxZoom, session.ChangeMaxZoom,
            notice => _viewModel.SetNotice(NoticeSource.Look, notice));
        Directory.CreateDirectory(_folder);
        var path = Path.Combine(_folder, "haul.cargoplan-look.json");
        using (var file = File.Create(path))
        {
            LookFile.Write(file, LookFileTests.Custom);
        }

        window.ImportLook(path);
        session.Flush();

        var saved = Saved();
        Look.Of(saved).Should().Be(LookFileTests.Custom);
        saved.Should().Be(before with
        {
            Appearance = saved.Appearance,
            Legend = saved.Legend,
            ToolWindowTheme = saved.ToolWindowTheme,
            ShipOutline = saved.ShipOutline,
            HoloOpacity = saved.HoloOpacity,
            HoloHullColor = saved.HoloHullColor,
            HoloEdgeColor = saved.HoloEdgeColor,
            // Lists and dictionaries compare by reference in a record: checked one by one below.
            ShipView = saved.ShipView,
            RecentShips = saved.RecentShips,
        });
        saved.ShipView.MaxZoomPxPerCell.Should().Be(LookFileTests.Custom.MaxZoomPxPerCell);
        saved.ShipView.Cameras.Should().BeEquivalentTo(before.ShipView.Cameras);
        saved.RecentShips.Should().Equal("c2_hercules", "hull_a");
        _viewModel.Notices.Should().Contain("Look imported: haul.cargoplan-look.json");
    }

    [Fact]
    public void ChangeBounds_writes_at_once_with_a_pending_look()
    {
        var session = Create();
        session.ChangeLook(Thick, LegendSettings.Default);

        session.ChangeBounds(Bounds);

        Saved().Should().Be(AppSettings.Default with { Overlay = Bounds, Appearance = Thick });
    }

    [Fact]
    public void ChangeLook_keeps_bounds_set_meanwhile()
    {
        var session = Create();
        session.ChangeBounds(Bounds);

        session.ChangeLook(Thick, LegendSettings.Default);
        session.Flush();

        Saved().Overlay.Should().Be(Bounds);
        Saved().Appearance.Should().Be(Thick);
    }

    [Fact]
    public void ChangeLook_keeps_the_hotkeys()
    {
        var hotkeys = new HotkeySettings("Ctrl+Alt+L", "Ctrl+Alt+H");
        var session = Create(AppSettings.Default with { Hotkeys = hotkeys });

        session.ChangeLook(Thick, LegendSettings.Default);
        session.Flush();

        Saved().Hotkeys.Should().Be(hotkeys);
    }

    [Fact]
    public void Unchanged_bounds_write_nothing()
    {
        var session = Create(AppSettings.Default with { Overlay = Bounds });

        session.ChangeBounds(Bounds);

        File.Exists(SettingsPath).Should().BeFalse();
    }

    [Fact]
    public void Tool_window_bounds_write_at_once_and_keep_each_other_and_the_overlay()
    {
        // K14: the saver has debounced already, like the overlay's.
        WindowBounds settingsWindow = new(1500, 40, 420, 700);
        WindowBounds editor = new(-1700, 300, 760, 480);
        var session = Create(AppSettings.Default with { Overlay = Bounds });

        session.ChangeSettingsWindowBounds(settingsWindow);
        Saved().ToolWindows.Should().Be(new ToolWindowBounds(settingsWindow, null));

        session.ChangeEditorBounds(editor);
        Saved().ToolWindows.Should().Be(new ToolWindowBounds(settingsWindow, editor));
        Saved().Overlay.Should().Be(Bounds);
    }

    [Fact]
    public void Unchanged_tool_window_bounds_write_nothing()
    {
        WindowBounds settingsWindow = new(1500, 40, 420, 700);
        WindowBounds editor = new(-1700, 300, 760, 480);
        var session = Create(AppSettings.Default with { ToolWindows = new ToolWindowBounds(settingsWindow, editor) });

        session.ChangeSettingsWindowBounds(settingsWindow);
        session.ChangeEditorBounds(editor);

        File.Exists(SettingsPath).Should().BeFalse();
    }

    [Fact]
    public void Flush_without_a_change_writes_nothing()
    {
        Create().Flush();

        File.Exists(SettingsPath).Should().BeFalse();
    }

    [Fact]
    public void A_save_clears_a_load_problem()
    {
        var session = Create();
        _viewModel.SetNotice(NoticeSource.Settings, "Settings not loaded");

        session.ChangeBounds(Bounds);

        _viewModel.Notices.Should().BeEmpty();
    }

    [Fact]
    public void A_failed_save_shows_a_notice_and_the_next_save_clears_it()
    {
        Directory.CreateDirectory(SettingsPath); // A folder where the file should be: the move fails.
        var session = Create();

        session.ChangeBounds(Bounds);

        _viewModel.Notices.Should().ContainSingle().Which.Should().StartWith("Settings not saved");

        Directory.Delete(SettingsPath);
        session.ChangeBounds(Bounds with { Left = 11 });

        _viewModel.Notices.Should().BeEmpty();
    }

    // Backup (T6.1)

    private string BackupPath => SettingsStore.BackupPath(SettingsPath);

    [Fact]
    public void WriteBack_writes_a_migrated_file_once_and_keeps_the_old_one_as_the_backup()
    {
        // T10.4a: a removed sync hotkey is said once; the file is schema 3 from then on, the backup schema 2 (downgrade).
        const string old = """{ "schemaVersion": 2, "hotkeys": { "toggleLock": "Ctrl+Alt+L", "syncContractTracker": "Ctrl+Alt+S" } }""";
        Directory.CreateDirectory(_folder);
        File.WriteAllText(SettingsPath, old);
        var loaded = SettingsStore.Load(SettingsPath);

        Create(loaded.Settings).WriteBack(loaded.Removed!);

        _viewModel.Notices.Should().Equal(SettingsStore.SyncHotkeyRemovedText("Ctrl+Alt+S"));

        File.ReadAllText(BackupPath).Should().Be(old);
        File.ReadAllText(SettingsPath).Should().Contain("\"schemaVersion\": 3").And.NotContain("syncContractTracker");
        SettingsStore.Load(SettingsPath).Removed.Should().BeNull("the next start says nothing again");
        Saved().Hotkeys.Should().Be(new HotkeySettings(ToggleLock: "Ctrl+Alt+L"));
    }

    // --- The Settings line after a save: problems go, the migration's hint stays for the run (B14) ---

    private static readonly string Removed = SettingsStore.SyncHotkeyRemovedText("Ctrl+Alt+S");

    /// <summary>A schema 2 file with a sync hotkey, migrated and written back as App.ComposeOverlay does.</summary>
    private SettingsSession Migrated()
    {
        Directory.CreateDirectory(_folder);
        File.WriteAllText(SettingsPath, """{ "schemaVersion": 2, "hotkeys": { "syncContractTracker": "Ctrl+Alt+S" } }""");
        var loaded = SettingsStore.Load(SettingsPath);
        var session = Create(loaded.Settings);
        session.WriteBack(loaded.Removed!);
        return session;
    }

    /// <summary>The find of B14: turning the view saves the cameras, and that save cleared the hint.</summary>
    [Fact]
    public void The_migration_hint_stays_after_a_camera_change_is_saved()
    {
        var session = Migrated();

        session.ChangeCameras(new Dictionary<string, ShipCamera> { ["hull_a"] = new ShipCamera(120, 20) });
        session.Flush();

        Saved().ShipView.Cameras.Should().ContainKey("hull_a");
        _viewModel.Notices.Should().Equal(Removed);
    }

    [Fact]
    public void A_failed_save_shows_its_problem_and_the_next_save_brings_the_migration_hint_back()
    {
        var session = Migrated();
        File.Delete(SettingsPath);
        Directory.CreateDirectory(SettingsPath); // A folder where the file should be: the move fails.

        session.ChangeBounds(Bounds);

        _viewModel.Notices.Should().ContainSingle().Which.Should().StartWith("Settings not saved");

        Directory.Delete(SettingsPath);
        session.ChangeBounds(Bounds with { Left = 11 });

        _viewModel.Notices.Should().Equal(Removed);
    }

    [Fact]
    public void A_look_correction_and_the_migration_hint_stand_together()
    {
        var session = Migrated();

        session.ChangeLook(AppearanceSettings.Default with { Window = WindowAppearance.Default with { BorderThickness = 99 } }, LegendSettings.Default);
        session.Flush();

        _viewModel.Notices.Should().ContainSingle().Which.Should().Contain("window.borderThickness 99").And.EndWith(Removed);
    }

    [Fact]
    public void The_first_save_backs_up_the_file_as_it_was_and_later_saves_leave_the_backup()
    {
        const string broken = """{ "schemaVersion": 2, "overlay": """;
        Directory.CreateDirectory(_folder);
        File.WriteAllText(SettingsPath, broken);
        var original = File.ReadAllBytes(SettingsPath);
        var session = Create();

        session.ChangeBounds(Bounds);
        session.ChangeBounds(Bounds with { Left = 11 });

        File.ReadAllBytes(BackupPath).Should().Equal(original);
        Saved().Overlay.Should().Be(Bounds with { Left = 11 });
    }

    [Fact]
    public void Without_a_file_no_backup_is_written()
    {
        var session = Create();

        session.ChangeBounds(Bounds);
        session.ChangeBounds(Bounds with { Left = 11 });

        File.Exists(BackupPath).Should().BeFalse();
        _viewModel.Notices.Should().BeEmpty();
    }

    [Fact]
    public void A_failed_backup_leaves_the_file_alone_and_the_next_save_retries()
    {
        const string handEdited = """{ "schemaVersion": 2 }""";
        Directory.CreateDirectory(_folder);
        File.WriteAllText(SettingsPath, handEdited);
        var session = Create();

        using (File.Open(BackupPath, FileMode.Create, FileAccess.ReadWrite, FileShare.None)) // locked: the copy fails
        {
            session.ChangeBounds(Bounds);

            _viewModel.Notices.Should().ContainSingle().Which.Should().StartWith("Settings not saved");
            File.ReadAllText(SettingsPath).Should().Be(handEdited);
        }

        session.ChangeBounds(Bounds with { Left = 11 });

        File.ReadAllText(BackupPath).Should().Be(handEdited);
        Saved().Overlay.Should().Be(Bounds with { Left = 11 });
        _viewModel.Notices.Should().BeEmpty();
    }

    /// <summary>Preview and save run the same check as loading: what the overlay shows now is what it shows after a restart.</summary>
    [Fact]
    public void ChangeLook_corrects_like_loading_and_the_notice_outlasts_the_save()
    {
        var session = Create();

        session.ChangeLook(AppearanceSettings.Default with { Window = WindowAppearance.Default with { BorderThickness = 99 } }, LegendSettings.Default);

        _resources[Keys.WindowBorderThickness].Should().Be(new Thickness(AppearanceRules.MaxBorderThickness));
        _viewModel.Notices.Should().ContainSingle().Which.Should().Contain("window.borderThickness 99");

        session.Flush();

        Saved().Appearance.Window.BorderThickness.Should().Be(AppearanceRules.MaxBorderThickness);
        _viewModel.Notices.Should().ContainSingle().Which.Should().Contain("window.borderThickness 99");
    }

    [Fact]
    public void A_valid_change_after_a_correction_clears_its_notice_on_save()
    {
        var session = Create();
        session.ChangeLook(AppearanceSettings.Default with { Window = WindowAppearance.Default with { BorderThickness = 99 } }, LegendSettings.Default);

        session.ChangeLook(Thick, LegendSettings.Default);
        session.Flush();

        _viewModel.Notices.Should().BeEmpty();
    }

    [Fact]
    public void An_unknown_legend_position_is_corrected_too()
    {
        var session = Create();

        session.ChangeLook(AppearanceSettings.Default, new LegendSettings(true, "up"));

        _viewModel.LegendPosition.Should().Be(LegendPosition.Default);
        _viewModel.Notices.Should().ContainSingle().Which.Should().Contain("legend.position \"up\"");
    }

    // Hotkeys (T4.4)

    private static Hotkey Key(string text)
    {
        HotkeyParser.TryParse(text, out var hotkey, out _).Should().BeTrue();
        return hotkey!;
    }

    [Fact]
    public void ChangeHotkey_writes_the_canonical_text_on_flush_and_keeps_the_rest()
    {
        var session = Create(AppSettings.Default with { Overlay = Bounds, Appearance = Thick });

        session.ChangeHotkey(HotkeyAction.ToggleLock, Key("alt+ctrl+l"));
        File.Exists(SettingsPath).Should().BeFalse();
        session.Flush();

        Saved().Hotkeys.Should().Be(new HotkeySettings("Ctrl+Alt+L", null));
        Saved().Overlay.Should().Be(Bounds);
        Saved().Appearance.Should().Be(Thick);
    }

    [Fact]
    public void ChangeHotkey_keeps_the_other_action()
    {
        var session = Create(AppSettings.Default with { Hotkeys = new HotkeySettings("Ctrl+Alt+L", "Ctrl+Alt+H") });

        session.ChangeHotkey(HotkeyAction.ToggleOverlay, Key("Ctrl+Alt+O"));

        session.Current.Hotkeys.Should().Be(new HotkeySettings("Ctrl+Alt+L", "Ctrl+Alt+O"));
    }

    /// <summary>A cleared hotkey is written as null, so the player sees the key exists; missing and null read the same.</summary>
    [Fact]
    public void Clearing_writes_null_for_the_action()
    {
        var session = Create(AppSettings.Default with { Hotkeys = new HotkeySettings("Ctrl+Alt+L", "Ctrl+Alt+H") });

        session.ChangeHotkey(HotkeyAction.ToggleLock, null);
        session.Flush();

        File.ReadAllText(SettingsPath).Should().Contain("\"toggleLock\": null").And.Contain("\"toggleOverlay\": \"Ctrl+Alt+H\"");
        Saved().Hotkeys.Should().Be(new HotkeySettings(null, "Ctrl+Alt+H"));
    }

    [Fact]
    public void Clearing_without_hotkeys_still_writes_every_key()
    {
        var session = Create();

        session.ChangeHotkey(HotkeyAction.ToggleLock, null);
        session.Flush();

        File.ReadAllText(SettingsPath).Should().Contain("\"toggleLock\": null").And.Contain("\"toggleOverlay\": null")
            .And.Contain("\"replan\": null").And.Contain("\"discardPlan\": null")
            .And.Contain("\"undo\": null").And.Contain("\"redo\": null").And.Contain("\"resetView\": null")
            .And.Contain("\"scanContracts\": \"F3\"");
    }

    /// <summary>
    /// B1 (T10.3): a missing scanContracts means F3, null means off; so a cleared scan hotkey must reach the file as null and
    /// come back off after the next start, or F3 fires again in a game that binds it.
    /// </summary>
    [Fact]
    public void A_cleared_scan_hotkey_stays_off_after_saving_and_loading()
    {
        var session = Create();

        session.ChangeHotkey(HotkeyAction.ScanContracts, null);
        session.Flush();

        File.ReadAllText(SettingsPath).Should().Contain("\"scanContracts\": null");
        var loaded = Saved().Hotkeys;
        loaded.ScanContracts.Should().BeNull();
        new HotkeysViewModel(loaded, (_, _) => null, () => { }, () => { }).Scan.Display.Should().Be(HotkeyEditor.NotSetText);
    }

    [Fact]
    public void A_recorded_scan_hotkey_is_saved()
    {
        var session = Create();

        session.ChangeHotkey(HotkeyAction.ScanContracts, Key("F5"));
        session.Flush();

        Saved().Hotkeys.ScanContracts.Should().Be("F5");
    }

    [Fact]
    public void ChangeHotkey_for_the_reset_view_keeps_the_other_actions()
    {
        var session = Create(AppSettings.Default with { Hotkeys = new HotkeySettings("Ctrl+Alt+L", Undo: "Ctrl+Alt+Z") });

        session.ChangeHotkey(HotkeyAction.ResetView, Key("Ctrl+Alt+V"));
        session.Flush();

        Saved().Hotkeys.Should().Be(new HotkeySettings("Ctrl+Alt+L", Undo: "Ctrl+Alt+Z", ResetView: "Ctrl+Alt+V"));
    }

    [Fact]
    public void ChangeHotkey_for_the_replan_keeps_the_other_actions()
    {
        var session = Create(AppSettings.Default with { Hotkeys = new HotkeySettings("Ctrl+Alt+L", "Ctrl+Alt+H") });

        session.ChangeHotkey(HotkeyAction.Replan, Key("Ctrl+Alt+R"));
        session.Flush();

        Saved().Hotkeys.Should().Be(new HotkeySettings("Ctrl+Alt+L", "Ctrl+Alt+H", Replan: "Ctrl+Alt+R"));
    }

    [Fact]
    public void ChangeHotkey_for_the_discard_keeps_the_other_actions()
    {
        var session = Create(AppSettings.Default with { Hotkeys = new HotkeySettings("Ctrl+Alt+L", "Ctrl+Alt+H", Replan: "Ctrl+Alt+R") });

        session.ChangeHotkey(HotkeyAction.DiscardPlan, Key("Ctrl+Alt+D"));
        session.Flush();

        Saved().Hotkeys.Should().Be(new HotkeySettings("Ctrl+Alt+L", "Ctrl+Alt+H", Replan: "Ctrl+Alt+R", DiscardPlan: "Ctrl+Alt+D"));
    }

    [Fact]
    public void ChangeHotkey_for_undo_and_redo_keeps_the_other_actions()
    {
        var session = Create(AppSettings.Default with { Hotkeys = new HotkeySettings("Ctrl+Alt+L") });

        session.ChangeHotkey(HotkeyAction.Undo, Key("Ctrl+Alt+Z"));
        session.ChangeHotkey(HotkeyAction.Redo, Key("Ctrl+Alt+Y"));
        session.Flush();

        Saved().Hotkeys.Should().Be(new HotkeySettings("Ctrl+Alt+L", Undo: "Ctrl+Alt+Z", Redo: "Ctrl+Alt+Y"));
    }

    // Ship (T7.2)

    [Fact]
    public void ChangeShip_writes_on_flush_and_keeps_the_rest()
    {
        var session = Create(AppSettings.Default with { Overlay = Bounds, Appearance = Thick });

        session.ChangeShip("c2_hercules", ["c2_hercules", "hull_a"]);

        session.Current.Ship.Should().Be("c2_hercules");
        File.Exists(SettingsPath).Should().BeFalse();

        session.Flush();

        // The recent ships with it (T7.2c); a list compares by reference in a record, so field by field.
        Saved().Should().BeEquivalentTo(
            AppSettings.Default with { Overlay = Bounds, Appearance = Thick, Ship = "c2_hercules", RecentShips = ["c2_hercules", "hull_a"] },
            o => o.WithStrictOrdering());
    }

    [Fact]
    public void ChangeShip_to_the_ship_already_set_writes_nothing()
    {
        var session = Create(AppSettings.Default with { Ship = "c2_hercules" });

        session.ChangeShip("c2_hercules", ["c2_hercules"]);
        session.Flush();

        File.Exists(SettingsPath).Should().BeFalse();
    }

    // Tool window theme (T4.7b)

    [Fact]
    public void ChangeToolWindowTheme_writes_on_flush_and_keeps_the_rest()
    {
        var hotkeys = new HotkeySettings("Ctrl+Alt+L", null);
        var session = Create(AppSettings.Default with { Overlay = Bounds, Appearance = Thick, Hotkeys = hotkeys });

        session.ChangeToolWindowTheme(ToolWindowTheme.Dark);

        session.ToolWindowTheme.Should().Be(ToolWindowTheme.Dark);
        File.Exists(SettingsPath).Should().BeFalse();

        session.Flush();

        Saved().Should().Be(AppSettings.Default with { Overlay = Bounds, Appearance = Thick, Hotkeys = hotkeys, ToolWindowTheme = "dark" });
    }

    [Fact]
    public void The_start_applies_the_ship_outline_mode_to_the_overlay()
    {
        Create(AppSettings.Default with { ShipOutline = "none" });

        _viewModel.OutlineMode.Should().Be(ShipOutlineMode.None);
    }

    [Fact]
    public void ChangeShipOutline_applies_at_once_writes_on_flush_and_keeps_the_rest()
    {
        var session = Create(AppSettings.Default with { Overlay = Bounds, Appearance = Thick, ToolWindowTheme = "dark" });

        session.ChangeShipOutline(ShipOutlineMode.None);

        _viewModel.OutlineMode.Should().Be(ShipOutlineMode.None);
        session.ShipOutline.Should().Be(ShipOutlineMode.None);
        File.Exists(SettingsPath).Should().BeFalse();

        session.Flush();

        Saved().Should().Be(AppSettings.Default with { Overlay = Bounds, Appearance = Thick, ToolWindowTheme = "dark", ShipOutline = "none" });
    }

    [Fact]
    public void ChangeDownloadShipHolograms_writes_on_flush_and_tells_the_ship_view()
    {
        var session = Create(AppSettings.Default with { ShipOutline = "holo-shaded" });
        var told = 0;
        session.ShipViewChanged += (_, _) => told++;

        session.ChangeDownloadShipHolograms(false);
        session.ChangeDownloadShipHolograms(false);

        told.Should().Be(1);
        session.DownloadShipHolograms.Should().BeFalse();
        session.Flush();
        Saved().Should().Be(AppSettings.Default with { ShipOutline = "holo-shaded", DownloadShipHolograms = false });
    }

    [Fact]
    public void ChangeSkippedVersion_writes_on_flush_and_tells_the_settings_window()
    {
        // U3: the overlay's Skip; U8: Clear in the settings window, through the same session (D30).
        var session = Create();
        var told = 0;
        session.UpdatesChanged += (_, _) => told++;

        session.ChangeSkippedVersion("0.9.1");
        session.ChangeSkippedVersion("0.9.1");

        told.Should().Be(1);
        session.Flush();
        Saved().Updates.Should().Be(new UpdateSettings(CheckOnStartup: true, SkippedVersion: "0.9.1"));

        session.ChangeSkippedVersion(null);
        session.Flush();
        Saved().Updates.Should().Be(UpdateSettings.Default);
        told.Should().Be(2);
    }

    [Fact]
    public void Clear_writes_null_into_the_file()
    {
        var session = Create(AppSettings.Default with { Updates = new UpdateSettings(SkippedVersion: "0.9.1") });

        session.ChangeSkippedVersion(null);
        session.Flush();

        File.ReadAllText(SettingsPath).Should().Contain("\"skippedVersion\": null");
    }

    [Fact]
    public void Ship_data_changes_write_on_flush_and_tell_the_settings_window()
    {
        // T12.3: the ship data line's Skip and the Ship data section, apart from the app's updates.
        var session = Create();
        var told = 0;
        var updatesTold = 0;
        session.ShipDataChanged += (_, _) => told++;
        session.UpdatesChanged += (_, _) => updatesTold++;

        session.ChangeShipDataSkippedVersion("ships-2026.11.1");
        session.ChangeShipDataSkippedVersion("ships-2026.11.1");
        session.ChangeShipDataCheckOnStartup(false);

        told.Should().Be(2);
        updatesTold.Should().Be(0);
        session.Flush();
        Saved().ShipData.Should().Be(new UpdateSettings(CheckOnStartup: false, SkippedVersion: "ships-2026.11.1"));
        Saved().Updates.Should().Be(UpdateSettings.Default);

        session.ChangeShipDataSkippedVersion(null);
        session.Flush();
        Saved().ShipData.Should().Be(new UpdateSettings(CheckOnStartup: false));
    }

    [Fact]
    public void Route_changes_write_on_flush()
    {
        // T13.2: the selected tab, the rank and the faction; the next start opens the same tab.
        var session = Create();

        session.ChangeRoutes(session.Current.Routes with { Tab = RoutesSettings.PlanTab });
        session.ChangeRoutes(session.Current.Routes with { Rank = "senior", Faction = "hh" });
        session.Flush();

        Saved().Routes.Should().Be(new RoutesSettings("plan", "senior", "hh"));
        Saved().ShipData.Should().Be(UpdateSettings.Default);
    }

    [Fact]
    public void A_route_change_is_told_once_and_the_same_section_not_at_all()
    {
        // T13.3: the Plan tab's filter and the settings window's section follow each other through this.
        var session = Create();
        List<RoutesSettings> told = [];
        session.RoutesChanged += (_, routes) => told.Add(routes);

        session.ChangeRoutes(session.Current.Routes with { Rank = "senior" });
        session.ChangeRoutes(session.Current.Routes with { Rank = "senior" });

        told.Should().Equal(RoutesSettings.Default with { Rank = "senior" });
    }

    [Fact]
    public void A_filter_button_shows_in_the_settings_window_and_the_window_in_the_filter()
    {
        // T13.3: both write routes.rank and routes.faction; each shows what the other set, neither writes it back.
        var session = Create();
        var tab = new RoutesViewModel(new HaulingLoad.None("no data in this test"), new(2026, 11, 2), session.Current.Routes,
            changed => session.ChangeRoutes(session.Current.Routes with { Rank = changed.Rank, Faction = changed.Faction }));
        session.RoutesChanged += (_, changed) => tab.Follow(changed);
        var window = new RoutesSettingsViewModel(session.Current.Routes,
            ChangeRoutes(session),
            handler => session.RoutesChanged += handler, handler => session.RoutesChanged -= handler);

        tab.NextCommand.Execute("faction");
        window.Faction.Should().Be("hh");

        window.Rank = "junior";
        tab.RankLabel.Should().Be("Rank ≤ Junior");
        tab.Filter.MaxRank.Should().Be(HaulRank.Junior);

        window.Detach();
        tab.NextCommand.Execute("faction");
        window.Faction.Should().Be("hh", "a closed window follows nothing");
        session.Current.Routes.Should().Be(RoutesSettings.Default with { Rank = "junior", Faction = "cfp" });
    }

    [Fact]
    public void The_map_legend_height_slider_goes_into_the_routes_section_and_the_plan_tab_follows()
    {
        // Gate finding 7b (Martin): its own slider in the Plan tab section, in percent; the file holds the share.
        var session = Create();
        var tab = new RoutesViewModel(new HaulingLoad.None("no data in this test"), new(2026, 11, 2), session.Current.Routes, null);
        session.RoutesChanged += (_, changed) => tab.Follow(changed);
        var window = new RoutesSettingsViewModel(session.Current.Routes,
            ChangeRoutes(session),
            handler => session.RoutesChanged += handler, handler => session.RoutesChanged -= handler);
        (window.MapLegendHeightPercent, window.MapLegendHeightText, tab.MapLegendHeight).Should().Be((50, "50 %", 0.5));

        window.MapLegendHeightPercent = 35;

        session.Current.Routes.MapLegendHeight.Should().Be(0.35);
        tab.MapLegendHeight.Should().Be(0.35);
        window.MapLegendHeightText.Should().Be("35 %");
        window.Detach();
    }

    [Fact]
    public void The_settings_windows_loop_times_go_into_the_routes_section_and_another_window_follows()
    {
        // T13.4: the loops' times are set in the window only; rank and faction stay as they were.
        var session = Create();
        RoutesSettingsViewModel Window() => new(session.Current.Routes,
            ChangeRoutes(session),
            handler => session.RoutesChanged += handler, handler => session.RoutesChanged -= handler);
        var (window, other) = (Window(), Window());

        window.Station = 5;
        window.Crate = 30.4;

        session.Current.Routes.Should().Be(RoutesSettings.Default with { Times = new RoutesTimes(5, 30, 4) });
        (other.Station, other.StationText, other.CrateText, other.JumpText).Should().Be((5d, "5 min", "30 s", "4 min"));
    }

    [Fact]
    public void The_settings_windows_surface_time_goes_into_the_routes_section_only_when_not_the_default()
    {
        // K21a (D136): "Per surface landing", 7 min by default; the default stays out of settings.json.
        var session = Create();
        RoutesSettingsViewModel Window() => new(session.Current.Routes,
            ChangeRoutes(session),
            handler => session.RoutesChanged += handler, handler => session.RoutesChanged -= handler);
        var (window, other) = (Window(), Window());
        (window.Surface, window.SurfaceText).Should().Be((7d, "7 min"));

        window.Surface = 12;

        session.Current.Routes.Times.Should().Be(RoutesTimes.Default with { Surface = 12 });
        (other.Surface, other.SurfaceText).Should().Be((12d, "12 min"));

        window.Surface = 7;

        session.Current.Routes.Times.Should().Be(RoutesTimes.Default, "7 is the default, written as nothing");
    }

    [Fact]
    public void The_measured_times_switch_goes_into_the_routes_section_and_another_window_follows()
    {
        // T13.6c: set in the window only, as the times; the Plan tab follows through RoutesChanged (RoutesViewModelTests).
        var session = Create();
        List<RoutesSettings> told = [];
        session.RoutesChanged += (_, routes) => told.Add(routes);
        RoutesSettingsViewModel Window() => new(session.Current.Routes,
            ChangeRoutes(session),
            handler => session.RoutesChanged += handler, handler => session.RoutesChanged -= handler);
        var (window, other) = (Window(), Window());
        window.UseMeasured.Should().BeTrue();

        window.UseMeasured = false;

        session.Current.Routes.Should().Be(RoutesSettings.Default with { UseMeasured = false });
        other.UseMeasured.Should().BeFalse();
        told.Should().Equal(RoutesSettings.Default with { UseMeasured = false });
    }

    [Fact]
    public void The_window_shows_the_measured_summary_under_the_switch_and_follows_it_until_it_closes()
    {
        // Gate finding T13.6c (E): the window knows an IMeasuredSummary, not the Plan tab; here a fake.
        var session = Create();
        var summary = new FakeSummary("No loop measured yet with MISC Hull B – finish a plan 3 times.");
        RoutesSettingsViewModel Window(IMeasuredSummary? measured) => new(session.Current.Routes, (_, _, _, _, _, _, _) => { },
            handler => session.RoutesChanged += handler, handler => session.RoutesChanged -= handler, measured);
        var window = Window(summary);
        (window.MeasuredText, window.HasMeasuredText).Should().Be((summary.Text, true));

        summary.Change("1 loop measured with MISC Hull B");
        window.MeasuredText.Should().Be("1 loop measured with MISC Hull B");

        window.Detach();
        summary.Listeners.Should().Be(0, "a closed window follows nothing");
        summary.Change("2 loops measured with MISC Hull B");
        window.MeasuredText.Should().Be("1 loop measured with MISC Hull B");

        (Window(new FakeSummary("")).HasMeasuredText, Window(null).HasMeasuredText).Should().Be((false, false), "no ship, or no tab: no line");
    }

    [Fact]
    public void The_Plan_tab_switch_goes_into_the_routes_section_off_as_false_and_on_without_the_key()
    {
        // K13 (point 1): missing = shown, so on writes null and the file loses the key; another window follows.
        var session = Create();
        RoutesSettingsViewModel Window() => new(session.Current.Routes, ChangeRoutes(session),
            handler => session.RoutesChanged += handler, handler => session.RoutesChanged -= handler);
        var (window, other) = (Window(), Window());
        (window.ShowPlanTab, window.CanChangeShowPlanTab, window.IsShowPlanTabLocked).Should().Be((true, true, false));

        window.ShowPlanTab = false;
        session.Current.Routes.Should().Be(RoutesSettings.Default with { ShowPlanTab = false });
        other.ShowPlanTab.Should().BeFalse();

        window.ShowPlanTab = true;
        session.Current.Routes.Should().Be(RoutesSettings.Default);
        other.ShowPlanTab.Should().BeTrue();
    }

    [Fact]
    public void The_plan_blocks_start_goes_into_the_routes_section_auto_without_the_key()
    {
        // K17 (P1): routes.planBlockStart, written only when not auto; another window follows.
        var session = Create();
        RoutesSettingsViewModel Window() => new(session.Current.Routes, ChangeRoutes(session),
            handler => session.RoutesChanged += handler, handler => session.RoutesChanged -= handler);
        var (window, other) = (Window(), Window());
        RoutesSettingsViewModel.BlockStartChoices.Select(c => (c.Value, c.Text)).Should().Equal(
            ("auto", "Auto – open at Start plan, folded at the first departure"), ("open", "Always open"), ("closed", "Always folded"));
        window.BlockStart.Should().Be("auto");

        window.BlockStart = "closed";
        session.Current.Routes.Should().Be(RoutesSettings.Default with { PlanBlockStart = "closed" });
        other.BlockStart.Should().Be("closed");

        window.BlockStart = "auto";
        session.Current.Routes.Should().Be(RoutesSettings.Default);
    }

    [Fact]
    public void Reset_of_the_Plan_tab_writes_every_value_but_the_tabs_switch_once_and_asks_for_the_plan_colours()
    {
        // K17 (Martin, D30): rank, faction, times, measured times, map legend, the block's start, and the three plan colours
        // (SettingsViewModel.ResetPlan through Resetting); "Show the Plan tab" stays.
        var session = Create();
        var changed = RoutesSettings.Default with
        {
            Rank = "junior",
            Faction = "hh",
            Times = new RoutesTimes(5, 30, 8),
            UseMeasured = false,
            MapLegendHeight = 0.3,
            PlanBlockStart = "open",
            ShowPlanTab = false,
            Tab = "plan",
            Hub = "Port Tressler",
            LoopsSort = "crate",
            PlanBlock = "closed",
        };
        session.ChangeRoutes(changed);
        var told = new List<RoutesSettings>();
        session.RoutesChanged += (_, routes) => told.Add(routes);
        var window = new RoutesSettingsViewModel(session.Current.Routes, ChangeRoutes(session),
            handler => session.RoutesChanged += handler, handler => session.RoutesChanged -= handler);
        var resets = 0;
        window.Resetting += (_, _) => resets++;

        window.ResetCommand.Execute(null);

        session.Current.Routes.Should().Be(RoutesSettings.Default with
        {
            ShowPlanTab = false,
            Tab = "plan",
            Hub = "Port Tressler",
            LoopsSort = "crate",
            PlanBlock = "closed",
        }, "the tab's own buttons and the block's state are no settings of this section");
        told.Should().ContainSingle();
        resets.Should().Be(1);
        (window.Rank, window.ShowPlanTab, window.BlockStart).Should().Be(("master", false, "auto"));
    }

    /// <summary>The settings window's writer of the routes section, as the app's (App.CreateRoutesSettingsViewModel).</summary>
    private static Action<string, string?, RoutesTimes, bool, double, bool?, string?> ChangeRoutes(SettingsSession session) =>
        (rank, faction, times, measured, height, showPlanTab, blockStart) => session.ChangeRoutes(session.Current.Routes with
        {
            Rank = rank,
            Faction = faction,
            Times = times,
            UseMeasured = measured,
            MapLegendHeight = height,
            ShowPlanTab = showPlanTab,
            PlanBlockStart = blockStart,
        });

    private sealed class FakeSummary(string text) : IMeasuredSummary
    {
        public event EventHandler? Changed;

        public string Text { get; private set; } = text;

        public int Listeners => Changed?.GetInvocationList().Length ?? 0;

        public void Change(string text)
        {
            Text = text;
            Changed?.Invoke(this, EventArgs.Empty);
        }
    }

    [Fact]
    public void ChangeCheckOnStartup_writes_on_flush()
    {
        var session = Create();
        var told = 0;
        session.UpdatesChanged += (_, _) => told++;

        session.ChangeCheckOnStartup(false);

        told.Should().Be(1);
        session.Current.Updates.CheckOnStartup.Should().BeFalse();
        session.Flush();
        Saved().Updates.Should().Be(new UpdateSettings(CheckOnStartup: false));
    }

    [Fact]
    public void The_start_and_ChangeHoloColors_apply_the_hologram_colours_and_save_on_flush()
    {
        var session = Create(AppSettings.Default with { HoloEdgeColor = "#FFFFCC00" });
        _viewModel.HoloEdgeColor.Should().Be("#FFFFCC00");
        _viewModel.HoloHullColor.Should().Be("#FF9CB0C0");

        session.ChangeHoloColors("#FF336699", "#FF00FF00");

        _viewModel.HoloHullColor.Should().Be("#FF336699");
        _viewModel.HoloEdgeColor.Should().Be("#FF00FF00");
        File.Exists(SettingsPath).Should().BeFalse();
        session.Flush();
        Saved().Should().Be(AppSettings.Default with { HoloHullColor = "#FF336699", HoloEdgeColor = "#FF00FF00" });
    }

    [Fact]
    public void The_start_applies_the_hologram_opacity_to_the_overlay()
    {
        Create(AppSettings.Default with { HoloOpacity = 0.7 });

        _viewModel.HoloOpacity.Should().Be(0.7);
    }

    [Fact]
    public void ChangeHoloOpacity_applies_at_once_and_writes_on_flush()
    {
        var session = Create(AppSettings.Default with { ShipOutline = "holo-flat" });

        session.ChangeHoloOpacity(0.25);

        _viewModel.HoloOpacity.Should().Be(0.25);
        File.Exists(SettingsPath).Should().BeFalse();
        session.Flush();
        Saved().Should().Be(AppSettings.Default with { ShipOutline = "holo-flat", HoloOpacity = 0.25 });
    }

    [Fact]
    public void The_start_applies_the_max_zoom_to_the_overlay()
    {
        Create(AppSettings.Default with { ShipView = new ShipViewSettings(MaxZoomPxPerCell: 90) });

        _viewModel.MaxZoomPxPerCell.Should().Be(90);
    }

    [Fact]
    public void ChangeMaxZoom_applies_at_once_and_writes_on_flush()
    {
        var session = Create();

        session.ChangeMaxZoom(200);

        _viewModel.MaxZoomPxPerCell.Should().Be(200);
        File.Exists(SettingsPath).Should().BeFalse();
        session.Flush();
        Saved().Should().Be(AppSettings.Default with { ShipView = new ShipViewSettings(MaxZoomPxPerCell: 200) });
    }

    [Fact]
    public void ChangeCameras_writes_on_flush_and_keeps_the_max_zoom()
    {
        // Debounced like a look change (D13, T3.4): an orbit drag writes once, after 500 ms of rest.
        var session = Create(AppSettings.Default with { ShipView = new ShipViewSettings(MaxZoomPxPerCell: 90) });
        Dictionary<string, ShipCamera> cameras = new() { ["hull_a"] = new ShipCamera(120, 20) };

        session.ChangeCameras(cameras);

        File.Exists(SettingsPath).Should().BeFalse();
        session.Flush();
        Saved().ShipView.MaxZoomPxPerCell.Should().Be(90);
        Saved().ShipView.Cameras.Should().BeEquivalentTo(cameras);
    }

    [Fact]
    public void ChangeMaxZoom_keeps_the_cameras()
    {
        // The Ship view section's reset sets the zoom, never the cameras.
        Dictionary<string, ShipCamera> cameras = new() { ["hull_a"] = new ShipCamera(120, 20) };
        var session = Create(AppSettings.Default with { ShipView = new ShipViewSettings(Cameras: cameras) });

        session.ChangeMaxZoom(200);
        session.Flush();

        Saved().ShipView.Cameras.Should().BeEquivalentTo(cameras);
    }

    [Fact]
    public void ChangeShipOutline_tells_the_ship_view()
    {
        var session = Create(AppSettings.Default);
        var told = 0;
        session.ShipViewChanged += (_, _) => told++;

        session.ChangeShipOutline(ShipOutlineMode.HoloFlat);

        told.Should().Be(1);
        _viewModel.OutlineMode.Should().Be(ShipOutlineMode.HoloFlat);
    }

    [Fact]
    public void ChangeLook_keeps_the_tool_window_theme()
    {
        var session = Create(AppSettings.Default with { ToolWindowTheme = "light" });

        session.ChangeLook(Thick, LegendSettings.Default);
        session.Flush();

        Saved().ToolWindowTheme.Should().Be("light");
        session.ToolWindowTheme.Should().Be(ToolWindowTheme.Light);
    }

    [Fact]
    public void Colours_reach_the_resources()
    {
        var session = Create();

        session.ChangeLook(AppearanceSettings.Default with { Window = WindowAppearance.Default with { Background = "#40FF0000" } }, LegendSettings.Default);

        ((SolidColorBrush)_resources[Keys.WindowBackgroundBrush]).Color.Should().Be(Color.FromArgb(0x40, 0xFF, 0, 0));
    }

    // Every save the overlay makes keeps an unknown section and adds no vr (T14.3a, lesson B18).

    private const string FutureSection = """{ "a": 1, "deep": { "list": [1, "x"] } }""";

    private System.Text.Json.Nodes.JsonObject SavedFile() =>
        System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(SettingsPath))!.AsObject();

    private SettingsSession CreateFromFile(string content)
    {
        Directory.CreateDirectory(_folder);
        File.WriteAllText(SettingsPath, content);
        return Create(SettingsStore.Load(SettingsPath).Settings);
    }

    [Fact]
    public void An_unknown_section_survives_every_kind_of_save_and_no_vr_is_added()
    {
        var session = CreateFromFile($$"""{ "schemaVersion": 3, "future": {{FutureSection}} }""");

        session.ChangeBounds(Bounds);
        var afterBounds = SavedFile();
        session.ChangeLook(Thick, LegendSettings.Default);
        session.ChangeRoutes(RoutesSettings.Default with { Tab = RoutesSettings.PlanTab });
        session.ChangeHotkey(HotkeyAction.ToggleLock, Key("Ctrl+Alt+L"));
        session.Flush();
        var afterFlush = SavedFile();

        foreach (var file in new[] { afterBounds, afterFlush })
        {
            System.Text.Json.Nodes.JsonNode.DeepEquals(file["future"], System.Text.Json.Nodes.JsonNode.Parse(FutureSection)).Should().BeTrue();
            file.ContainsKey("vr").Should().BeFalse();
        }

        Saved().Routes.Tab.Should().Be(RoutesSettings.PlanTab);
        Saved().Hotkeys.ToggleLock.Should().Be("Ctrl+Alt+L");
    }

    [Fact]
    public void A_vr_in_the_file_survives_a_save_of_something_else()
    {
        var session = CreateFromFile("""{ "schemaVersion": 3, "vr": { "enabled": true, "widthMeters": 0.7 } }""");

        session.ChangeBounds(Bounds);

        Saved().Vr.Should().Be(VrSettings.Default with { Enabled = true, WidthMeters = 0.7 });
    }

    // T14.3b: the VR toggle and the place mode write vr; the VR hotkeys are written only once set.

    [Fact]
    public void ChangeVr_writes_vr_on_flush_and_keeps_an_unknown_section()
    {
        Directory.CreateDirectory(_folder);
        File.WriteAllText(SettingsPath, """{ "schemaVersion": 3, "future": { "x": 1 }, "vr": { "widthMeters": 0.8 } }""");
        var session = Create(SettingsStore.Load(SettingsPath).Settings);

        session.ChangeVr(session.Current.EffectiveVr with { Enabled = true });
        session.Current.Vr.Should().Be(VrSettings.Default with { Enabled = true, WidthMeters = 0.8 });
        session.Flush();

        Saved().Vr.Should().Be(VrSettings.Default with { Enabled = true, WidthMeters = 0.8 });
        File.ReadAllText(SettingsPath).Should().Contain("\"future\"");
    }

    [Fact]
    public void ChangeVr_from_the_defaults_writes_vr_for_the_first_time()
    {
        var session = Create();

        session.ChangeVr(session.Current.EffectiveVr with { YawDegrees = -15, PitchDegrees = -10 });
        session.Flush();

        Saved().Vr.Should().Be(VrSettings.Default with { YawDegrees = -15, PitchDegrees = -10 });
    }

    // T14.4: the settings window's VR section and the mirror follow vr through VrChanged.

    [Fact]
    public void A_vr_change_is_told_once_and_the_same_values_not_at_all()
    {
        var session = Create();
        List<VrSettings> told = [];
        session.VrChanged += (_, vr) => told.Add(vr);

        session.ChangeVr(session.Current.EffectiveVr with { WidthMeters = 0.9 });
        session.ChangeVr(session.Current.EffectiveVr with { WidthMeters = 0.9 });

        told.Should().Equal(VrSettings.Default with { WidthMeters = 0.9 });
    }

    [Fact]
    public void The_defaults_without_vr_in_the_file_are_no_change_and_write_no_vr()
    {
        // The VR section's reset with nothing set (T14.4): vr stays out of the file, so v0.8.0 still reads it (T14.3a).
        var session = Create();
        List<VrSettings> told = [];
        session.VrChanged += (_, vr) => told.Add(vr);

        session.ChangeVr(VrSettings.Default);
        session.ChangeBounds(Bounds);
        session.Flush();

        session.Current.Vr.Should().BeNull();
        told.Should().BeEmpty();
        File.ReadAllText(SettingsPath).Should().NotContain("\"vr\"");
    }

    [Theory]
    [InlineData(HotkeyAction.ToggleVr, "toggleVr")]
    [InlineData(HotkeyAction.RecenterVr, "recenterVr")]
    [InlineData(HotkeyAction.PlaceVr, "placeVr")]
    [InlineData(HotkeyAction.EditVr, "editVr")]
    public void ChangeHotkey_sets_a_vr_hotkey_and_clearing_removes_it(HotkeyAction action, string key)
    {
        var session = Create();

        session.ChangeHotkey(action, new Hotkey(HotkeyModifiers.None, 0x65));
        session.Flush();
        File.ReadAllText(SettingsPath).Should().Contain($"\"{key}\": \"Num5\"");

        session.ChangeHotkey(action, null);
        session.Flush();
        File.ReadAllText(SettingsPath).Should().NotContain(key, "unlike the other hotkeys, so v0.8.0 still reads the file");
    }
}
