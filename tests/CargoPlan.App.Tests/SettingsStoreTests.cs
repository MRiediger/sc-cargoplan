using System.Text.Json;
using System.Text.Json.Nodes;
using CargoPlan.App.Settings;
using CargoPlan.App.ShipView;
using CargoPlan.Core.Routing;

namespace CargoPlan.App.Tests;

/// <summary>Works on a fresh temp folder per test; xUnit creates a new instance for every test.</summary>
public sealed class SettingsStoreTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "CargoPlan.Tests", Guid.NewGuid().ToString("N"));

    private string SettingsPath => Path.Combine(_folder, "settings.json");

    public void Dispose()
    {
        if (Directory.Exists(_folder))
        {
            Directory.Delete(_folder, recursive: true);
        }
    }

    private void WriteFile(string content)
    {
        Directory.CreateDirectory(_folder);
        File.WriteAllText(SettingsPath, content);
    }

    [Fact]
    public void Save_then_Load_returns_the_same_settings()
    {
        var settings = AppSettings.Default with { Overlay = new WindowBounds(100.5, -20, 520, 200) };

        SettingsStore.Save(SettingsPath, settings);
        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        loaded.Should().Be(settings);
        problem.Should().BeNull();
    }

    [Fact]
    public void Save_then_Load_keeps_the_hotkeys()
    {
        var settings = AppSettings.Default with
        {
            Overlay = new WindowBounds(1, 2, 300, 400),
            Hotkeys = new HotkeySettings(ToggleLock: "Ctrl+Alt+L", ToggleOverlay: "Ctrl+Alt+H"),
        };

        SettingsStore.Save(SettingsPath, settings);
        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        loaded.Should().Be(settings);
        problem.Should().BeNull();
        File.ReadAllText(SettingsPath).Should().Contain("\"hotkeys\"").And.Contain("\"toggleLock\": \"Ctrl+Alt+L\"");
    }

    [Fact]
    public void File_without_hotkeys_gives_only_the_scan_default()
    {
        // Written by T3.4–T3.6: still readable, no schemaVersion bump for an optional field (D13). The scan is the one
        // hotkey with a default (D104).
        WriteFile("""{ "schemaVersion": 1, "overlay": { "left": 1, "top": 2, "width": 300, "height": 400 } }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        loaded.Hotkeys.Should().Be(HotkeySettings.Default);
        loaded.Hotkeys.ScanContracts.Should().Be("F3");
        loaded.Hotkeys.ToggleLock.Should().BeNull();
        problem.Should().BeNull();
    }

    [Fact]
    public void Hotkeys_null_give_the_scan_default_too()
    {
        WriteFile("""{ "schemaVersion": 2, "hotkeys": null }""");

        SettingsStore.Load(SettingsPath).Settings.Hotkeys.ScanContracts.Should().Be("F3");
    }

    [Fact]
    public void Hotkeys_written_before_the_scan_get_F3()
    {
        // v0.3.x wrote every key but scanContracts: missing is the default (D104).
        WriteFile("""{ "schemaVersion": 2, "hotkeys": { "toggleLock": "Ctrl+Alt+L", "syncContractTracker": null } }""");

        SettingsStore.Load(SettingsPath).Settings.Hotkeys.Should().Be(new HotkeySettings(ToggleLock: "Ctrl+Alt+L"));
        SettingsStore.Load(SettingsPath).Settings.Hotkeys.ScanContracts.Should().Be("F3");
    }

    [Fact]
    public void A_scan_hotkey_written_as_null_stays_off()
    {
        // null is the player's Clear (D104): unlike a missing key it doesn't bring F3 back.
        WriteFile("""{ "schemaVersion": 2, "hotkeys": { "scanContracts": null } }""");

        SettingsStore.Load(SettingsPath).Settings.Hotkeys.ScanContracts.Should().BeNull();
    }

    [Fact]
    public void Hotkeys_with_one_action_leave_the_other_unset()
    {
        WriteFile("""{ "schemaVersion": 1, "hotkeys": { "toggleOverlay": "Ctrl+Alt+H" } }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        loaded.Hotkeys.Should().Be(new HotkeySettings(ToggleLock: null, ToggleOverlay: "Ctrl+Alt+H"));
        problem.Should().BeNull();
    }

    [Fact]
    public void Save_creates_the_missing_folder()
    {
        SettingsStore.Save(SettingsPath, AppSettings.Default);

        File.Exists(SettingsPath).Should().BeTrue();
    }

    [Fact]
    public void Save_leaves_no_temp_file_behind()
    {
        SettingsStore.Save(SettingsPath, AppSettings.Default);
        SettingsStore.Save(SettingsPath, AppSettings.Default with { Overlay = new WindowBounds(1, 2, 300, 400) });

        Directory.GetFiles(_folder).Should().ContainSingle().Which.Should().Be(SettingsPath);
    }

    [Fact]
    public void Save_writes_camel_case_with_schema_version()
    {
        SettingsStore.Save(SettingsPath, AppSettings.Default with { Overlay = new WindowBounds(1, 2, 300, 400) });

        var json = File.ReadAllText(SettingsPath);
        json.Should().Contain("\"schemaVersion\": 3").And.Contain("\"overlay\"").And.Contain("\"left\": 1");
    }

    [Fact]
    public void Save_writes_the_whole_appearance()
    {
        SettingsStore.Save(SettingsPath, AppSettings.Default);

        // Every key in the file, so a player editing it by hand sees what there is (D31).
        File.ReadAllText(SettingsPath).Should()
            .Contain("\"appearance\"").And.Contain("\"background\": \"#A0141414\"")
            .And.Contain("\"fontSize\": null").And.Contain("\"fillAlpha\": 208").And.Contain("\"cornerRadius\": 3")
            .And.Contain("\"visible\": true").And.Contain("\"position\": \"bottom-left\"").And.Contain("\"maxHeightShare\": 0.5");
    }

    [Fact]
    public void Save_then_Load_keeps_the_legend()
    {
        var settings = AppSettings.Default with { Legend = new LegendSettings(Visible: false, Position: "top-right") };

        SettingsStore.Save(SettingsPath, settings);
        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        loaded.Should().Be(settings);
        problem.Should().BeNull();
    }

    [Theory]
    [InlineData("""{ "schemaVersion": 1 }""")]
    [InlineData("""{ "schemaVersion": 2, "appearance": { "crates": { "fillAlpha": 100 } } }""")]
    [InlineData("""{ "schemaVersion": 2, "legend": null }""")]
    public void File_without_legend_gets_the_old_layout(string content)
    {
        // Optional since T4.3, no schemaVersion bump (D31): bottom left, stop lines shown, as before.
        WriteFile(content);

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        problem.Should().BeNull();
        loaded.Legend.Should().Be(LegendSettings.Default);
    }

    [Fact]
    public void Legend_without_a_height_share_takes_half_the_overlay()
    {
        // K7: optional, no schemaVersion bump (D31).
        WriteFile("""{ "schemaVersion": 2, "legend": { "visible": true, "position": "top-left" } }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        problem.Should().BeNull();
        loaded.Legend.MaxHeightShare.Should().Be(0.5);
    }

    [Fact]
    public void Save_then_Load_keeps_the_legend_height_share()
    {
        var settings = AppSettings.Default with { Legend = new LegendSettings(MaxHeightShare: 0.3) };

        SettingsStore.Save(SettingsPath, settings);
        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        loaded.Should().Be(settings);
        problem.Should().BeNull();
        File.ReadAllText(SettingsPath).Should().Contain("\"maxHeightShare\": 0.3");
    }

    [Fact]
    public void Legend_height_share_outside_its_range_is_clamped_with_a_problem()
    {
        WriteFile("""{ "schemaVersion": 2, "legend": { "maxHeightShare": 1 } }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        loaded.Legend.MaxHeightShare.Should().Be(0.8);
        problem.Should().Contain("legend.maxHeightShare 1 is outside 0.2–0.8, using 0.8.");
    }

    [Fact]
    public void Legend_with_visible_only_keeps_the_default_position()
    {
        WriteFile("""{ "schemaVersion": 2, "legend": { "visible": false } }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        problem.Should().BeNull();
        loaded.Legend.Should().Be(new LegendSettings(Visible: false, Position: "bottom-left"));
    }

    [Fact]
    public void Invalid_legend_position_takes_the_default_with_a_problem_and_the_rest_applies()
    {
        // The notice must show with the stop lines hidden: it stands where the legend would be (T4.3).
        const string content = """
            { "schemaVersion": 2, "overlay": { "left": 1, "top": 2, "width": 300, "height": 400 },
              "legend": { "visible": false, "position": "up" }, "appearance": { "crates": { "fillAlpha": 300 } } }
            """;
        WriteFile(content);

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        loaded.Legend.Should().Be(new LegendSettings(Visible: false, Position: "bottom-left"));
        loaded.Overlay.Should().Be(new WindowBounds(1, 2, 300, 400));
        problem.Should().Contain("settings.json: legend.position \"up\"").And.Contain("crates.fillAlpha");
        File.ReadAllText(SettingsPath).Should().Be(content);
    }

    // Hotkeys of the plan (B4, K2.3)

    [Fact]
    public void Save_then_Load_keeps_the_replan_and_discard_hotkeys()
    {
        var settings = AppSettings.Default with { Hotkeys = new HotkeySettings(Replan: "Ctrl+Alt+R", DiscardPlan: "Ctrl+Alt+D") };

        SettingsStore.Save(SettingsPath, settings);
        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        loaded.Should().Be(settings);
        problem.Should().BeNull();
        File.ReadAllText(SettingsPath).Should().Contain("\"replan\": \"Ctrl+Alt+R\"").And.Contain("\"discardPlan\": \"Ctrl+Alt+D\"");
    }

    // Ship (T7.2, D59)

    [Fact]
    public void Save_then_Load_keeps_the_ship()
    {
        var settings = AppSettings.Default with { Ship = "c2_hercules" };

        SettingsStore.Save(SettingsPath, settings);
        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        loaded.Should().Be(settings);
        problem.Should().BeNull();
        File.ReadAllText(SettingsPath).Should().Contain("\"ship\": \"c2_hercules\"");
    }

    [Theory]
    [InlineData("""{ "schemaVersion": 2 }""")]
    [InlineData("""{ "schemaVersion": 2, "ship": null }""")]
    public void File_without_a_ship_names_none_without_a_problem(string content)
    {
        // Optional, no schemaVersion bump (D31); the start picks the ship then (plan.json's or the Hull A).
        WriteFile(content);

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        problem.Should().BeNull();
        loaded.Ship.Should().BeNull();
    }

    [Fact]
    public void An_unknown_ship_is_kept_as_written()
    {
        // Only the ship catalog knows which ships load; the start falls back and says so, the file keeps the choice.
        WriteFile("""{ "schemaVersion": 2, "ship": "nope" }""");

        SettingsStore.Load(SettingsPath).Settings.Ship.Should().Be("nope");
    }

    // Recent ships (T7.2c)

    [Fact]
    public void Save_then_Load_keeps_the_recent_ships_in_order()
    {
        var settings = AppSettings.Default with { Ship = "hull_c", RecentShips = ["hull_c", "c2_hercules", "hull_a"] };

        SettingsStore.Save(SettingsPath, settings);
        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        // A list compares by reference in a record, so field by field.
        loaded.Should().BeEquivalentTo(settings, o => o.WithStrictOrdering());
        problem.Should().BeNull();
    }

    [Theory]
    [InlineData("""{ "schemaVersion": 2 }""")]
    [InlineData("""{ "schemaVersion": 2, "recentShips": null }""")]
    public void File_without_recent_ships_names_none_without_a_problem(string content)
    {
        // Optional, no schemaVersion bump (D31), like "ship".
        WriteFile(content);

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        problem.Should().BeNull();
        loaded.RecentShips.Should().BeNull();
    }

    [Fact]
    public void Empty_entries_in_recent_ships_are_dropped()
    {
        // Edited by hand: a gap names no ship. Unknown ids stay; only the catalog knows which load (like "ship").
        WriteFile("""{ "schemaVersion": 2, "recentShips": ["hull_c", null, " ", "nope"] }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        problem.Should().BeNull();
        loaded.RecentShips.Should().Equal("hull_c", "nope");
    }

    // Tool window theme (T4.7b, D36)

    [Fact]
    public void Save_then_Load_keeps_the_tool_window_theme()
    {
        var settings = AppSettings.Default with { ToolWindowTheme = "dark" };

        SettingsStore.Save(SettingsPath, settings);
        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        loaded.Should().Be(settings);
        problem.Should().BeNull();
        File.ReadAllText(SettingsPath).Should().Contain("\"toolWindowTheme\": \"dark\"");
    }

    [Theory]
    [InlineData("""{ "schemaVersion": 2 }""")]
    [InlineData("""{ "schemaVersion": 2, "toolWindowTheme": null }""")]
    public void File_without_tool_window_theme_follows_Windows_without_a_problem(string content)
    {
        // Optional, no schemaVersion bump (D31); null reads like missing, as legend: null (T4.3).
        WriteFile(content);

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        problem.Should().BeNull();
        loaded.ToolWindowTheme.Should().Be("system");
    }

    [Fact]
    public void Invalid_tool_window_theme_follows_Windows_with_a_problem_and_the_rest_applies()
    {
        const string content = """
            { "schemaVersion": 2, "toolWindowTheme": "blue", "legend": { "visible": false } }
            """;
        WriteFile(content);

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        loaded.ToolWindowTheme.Should().Be("system");
        loaded.Legend.Visible.Should().BeFalse();
        problem.Should().Be("settings.json: toolWindowTheme \"blue\" is not valid (system, light or dark), using system.");
        File.ReadAllText(SettingsPath).Should().Be(content);
    }

    [Fact]
    public void Save_then_Load_keeps_the_ship_outline_mode()
    {
        var settings = AppSettings.Default with { ShipOutline = "none" };

        SettingsStore.Save(SettingsPath, settings);
        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        loaded.Should().Be(settings);
        problem.Should().BeNull();
        File.ReadAllText(SettingsPath).Should().Contain("\"shipOutline\": \"none\"");
    }

    [Fact]
    public void Save_then_Load_keeps_a_hologram_look_and_downloads_off()
    {
        var settings = AppSettings.Default with { ShipOutline = "holo-hiddenline", DownloadShipHolograms = false };

        SettingsStore.Save(SettingsPath, settings);
        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        loaded.Should().Be(settings);
        problem.Should().BeNull();
        File.ReadAllText(SettingsPath).Should().Contain("\"shipOutline\": \"holo-hiddenline\"").And.Contain("\"downloadShipHolograms\": false");
    }

    [Fact]
    public void Save_then_Load_keeps_the_hologram_colours()
    {
        var settings = AppSettings.Default with { HoloHullColor = "#FF336699", HoloEdgeColor = "#FFFFCC00" };

        SettingsStore.Save(SettingsPath, settings);
        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        loaded.Should().Be(settings);
        problem.Should().BeNull();
        File.ReadAllText(SettingsPath).Should().Contain("\"holoHullColor\": \"#FF336699\"").And.Contain("\"holoEdgeColor\": \"#FFFFCC00\"");
    }

    [Fact]
    public void File_without_hologram_colours_takes_the_accepted_ones_without_a_problem()
    {
        WriteFile("""{ "schemaVersion": 2, "holoHullColor": null }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        problem.Should().BeNull();
        loaded.HoloHullColor.Should().Be("#FF9CB0C0");
        loaded.HoloEdgeColor.Should().Be("#FFE6E6E6");
    }

    [Fact]
    public void Hologram_colours_are_opaque_and_an_invalid_one_takes_its_default_with_a_problem()
    {
        WriteFile("""{ "schemaVersion": 2, "holoHullColor": "blue", "holoEdgeColor": "#80FFCC00" }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        loaded.HoloHullColor.Should().Be("#FF9CB0C0");
        loaded.HoloEdgeColor.Should().Be("#FFFFCC00");
        problem.Should().Be(
            "settings.json: holoHullColor \"blue\" is not a color (#RRGGBB), using #FF9CB0C0." + Environment.NewLine
            + "settings.json: holoEdgeColor alpha 128 is not used, holograms are opaque, using #FFFFCC00.");
    }

    [Fact]
    public void Save_then_Load_keeps_the_hologram_opacity()
    {
        var settings = AppSettings.Default with { HoloOpacity = 0.65 };

        SettingsStore.Save(SettingsPath, settings);
        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        loaded.Should().Be(settings);
        problem.Should().BeNull();
        File.ReadAllText(SettingsPath).Should().Contain("\"holoOpacity\": 0.65");
    }

    [Fact]
    public void File_without_the_hologram_opacity_takes_40_percent_without_a_problem()
    {
        WriteFile("""{ "schemaVersion": 2 }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        problem.Should().BeNull();
        loaded.HoloOpacity.Should().Be(0.4);
    }

    [Theory]
    [InlineData("0.005", 0.01, "0.01")]
    [InlineData("1.5", 1, "1")]
    public void A_hologram_opacity_out_of_range_is_clamped_with_a_problem(string written, double used, string usedText)
    {
        WriteFile($$"""{ "schemaVersion": 2, "holoOpacity": {{written}} }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        loaded.HoloOpacity.Should().Be(used);
        problem.Should().Be($"settings.json: holoOpacity {written} is outside 0.01–1, using {usedText}.");
    }

    // Martin at the T8.5 acceptance: down to 1 %, before 10 %.
    [Theory]
    [InlineData("0.01")]
    [InlineData("0.05")]
    public void A_hologram_opacity_down_to_one_percent_is_kept(string written)
    {
        WriteFile($$"""{ "schemaVersion": 2, "holoOpacity": {{written}} }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        problem.Should().BeNull();
        loaded.HoloOpacity.Should().Be(double.Parse(written, System.Globalization.CultureInfo.InvariantCulture));
    }

    [Fact]
    public void File_without_the_ship_view_zooms_to_160_pixels_per_cell_without_a_problem()
    {
        // Optional, no schemaVersion bump (D31, D76).
        WriteFile("""{ "schemaVersion": 2 }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        problem.Should().BeNull();
        loaded.ShipView.Should().Be(ShipViewSettings.Default);
        loaded.ShipView.MaxZoomPxPerCell.Should().Be(160);
    }

    [Fact]
    public void Save_then_Load_keeps_the_max_zoom()
    {
        var settings = AppSettings.Default with { ShipView = new ShipViewSettings(MaxZoomPxPerCell: 90) };

        SettingsStore.Save(SettingsPath, settings);
        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        loaded.Should().Be(settings);
        problem.Should().BeNull();
        File.ReadAllText(SettingsPath).Should().Contain("\"maxZoomPxPerCell\": 90");
    }

    [Fact]
    public void Save_then_Load_keeps_the_cameras_per_ship()
    {
        // K1.2 in perspective (D83): turned only (the fit), and placed (distance and target in cells).
        Dictionary<string, ShipCamera> cameras = new()
        {
            ["hull_a"] = new ShipCamera(120, 20),
            ["hull_c"] = new ShipCamera(70, 35.26, Distance: 90, Target: new CameraTarget(1.5, -2.25, 3)),
        };
        var settings = AppSettings.Default with { ShipView = new ShipViewSettings(Cameras: cameras) };

        SettingsStore.Save(SettingsPath, settings);
        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        problem.Should().BeNull();
        loaded.ShipView.Cameras.Should().BeEquivalentTo(cameras);
        File.ReadAllText(SettingsPath).Should().Contain("\"cameras\": {").And.Contain("\"hull_c\": {")
            .And.Contain("\"distance\": 90").And.Contain("\"target\": {").And.Contain("\"z\": 3");
    }

    [Fact]
    public void A_camera_writes_no_null_values()
    {
        var settings = AppSettings.Default with { ShipView = new ShipViewSettings(Cameras: new Dictionary<string, ShipCamera> { ["hull_a"] = new(120, 20) }) };

        SettingsStore.Save(SettingsPath, settings);

        File.ReadAllText(SettingsPath).Should().NotContain("pxPerCell").And.NotContain("panX").And.NotContain("distance").And.NotContain("target");
    }

    [Fact]
    public void A_camera_framed_before_the_perspective_view_is_dropped_and_the_file_loads()
    {
        // D83: the orthographic framing has no meaning in perspective; the ship starts at its default camera. The strict
        // options would refuse the whole file for an unknown key, so the old keys stay readable (until the next schema bump).
        WriteFile("""
            { "schemaVersion": 2, "ship": "hull_c", "shipView": { "maxZoomPxPerCell": 100, "cameras": {
              "hull_c": { "yaw": 70, "pitch": 35.26, "pxPerCell": 90, "panX": 1.5, "panY": -2.25 },
              "hull_a": { "yaw": 120, "pitch": 20, "pxPerCell": null, "panX": null, "panY": null },
              "c2_hercules": { "yaw": 30, "pitch": 10, "panX": 1 } } } }
            """);

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        problem.Should().BeNull();
        loaded.Ship.Should().Be("hull_c");
        loaded.ShipView.MaxZoomPxPerCell.Should().Be(100);
        loaded.ShipView.Cameras.Should().BeEquivalentTo(new Dictionary<string, ShipCamera> { ["hull_a"] = new(120, 20) });
    }

    [Fact]
    public void A_camera_with_distance_but_no_target_loads_and_fits()
    {
        WriteFile("""{ "schemaVersion": 2, "shipView": { "cameras": { "hull_a": { "yaw": 120, "pitch": 20, "distance": 30 } } } }""");

        var camera = SettingsStore.Load(SettingsPath).Settings.ShipView.Cameras!["hull_a"];

        CameraNavigation.From(camera).Placement.Should().BeNull();
    }

    [Fact]
    public void A_camera_entry_without_a_camera_or_an_id_is_dropped()
    {
        // Edited by hand; RespectNullableAnnotations doesn't reach dictionary values, so the file boundary drops them (A6).
        WriteFile("""{ "schemaVersion": 2, "shipView": { "cameras": { "hull_a": null, "": { "yaw": 1, "pitch": 2 }, "c2_hercules": { "yaw": 30, "pitch": 10 } } } }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        problem.Should().BeNull();
        loaded.ShipView.Cameras.Should().BeEquivalentTo(new Dictionary<string, ShipCamera> { ["c2_hercules"] = new(30, 10) });
    }

    [Fact]
    public void A_file_without_cameras_has_none()
    {
        WriteFile("""{ "schemaVersion": 2, "shipView": { "maxZoomPxPerCell": 100 } }""");

        SettingsStore.Load(SettingsPath).Settings.ShipView.Cameras.Should().BeNull();
    }

    [Theory]
    [InlineData("20", 40)]
    [InlineData("500", 240)]
    public void A_max_zoom_out_of_range_is_clamped_with_a_problem(string written, double used)
    {
        WriteFile($$"""{ "schemaVersion": 2, "shipView": { "maxZoomPxPerCell": {{written}} } }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        loaded.ShipView.MaxZoomPxPerCell.Should().Be(used);
        problem.Should().Be($"settings.json: shipView.maxZoomPxPerCell {written} is outside 40–240, using {used}.");
    }

    [Fact]
    public void File_without_the_download_switch_downloads_holograms_without_a_problem()
    {
        // Optional, no schemaVersion bump (D31, D63); default on.
        WriteFile("""{ "schemaVersion": 2, "shipOutline": "holo-flat" }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        problem.Should().BeNull();
        loaded.DownloadShipHolograms.Should().BeTrue();
        loaded.ShipOutline.Should().Be("holo-flat");
    }

    [Theory]
    [InlineData("""{ "schemaVersion": 2 }""")]
    [InlineData("""{ "schemaVersion": 2, "shipOutline": null }""")]
    public void File_without_ship_outline_draws_the_outline_without_a_problem(string content)
    {
        // Optional, no schemaVersion bump (D31, D62).
        WriteFile(content);

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        problem.Should().BeNull();
        loaded.ShipOutline.Should().Be("outline");
    }

    [Fact]
    public void Invalid_ship_outline_draws_the_outline_with_a_problem_and_the_rest_applies()
    {
        const string content = """
            { "schemaVersion": 2, "shipOutline": "prism", "legend": { "visible": false } }
            """;
        WriteFile(content);

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        loaded.ShipOutline.Should().Be("outline");
        loaded.Legend.Visible.Should().BeFalse();
        problem.Should().Be("settings.json: shipOutline \"prism\" is not valid (outline, holo-shaded, holo-flat, holo-hiddenline or none), using outline.");
        File.ReadAllText(SettingsPath).Should().Be(content);
    }

    [Fact]
    public void Tool_window_theme_of_the_wrong_JSON_type_makes_the_file_invalid()
    {
        // Structural like every wrong type (D13): defaults plus a notice, not a correction.
        WriteFile("""{ "schemaVersion": 2, "toolWindowTheme": 1 }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        loaded.Should().Be(AppSettings.Default);
        problem.Should().StartWith("Settings not loaded");
    }

    [Fact]
    public void Save_then_Load_keeps_the_appearance()
    {
        var settings = AppSettings.Default with
        {
            Appearance = new AppearanceSettings(
                new WindowAppearance("#E0300000", "#FF00FF00", 2),
                new HeaderAppearance("#FFFFFF00", new HaloSettings(true, "#FF000000", 4)),
                new LegendAppearance("#FF00FFFF", 16, new HaloSettings(true, "#80000000", 6), "#80FF0000", "#FF00FF00"),
                new CrateAppearance(120, 64, "#FFFF0000", 40, HaloSettings.Off, "tolBright", "#FF00FFFF", 3.5, new HaloSettings(true, "#FF202020", 2)),
                new ButtonAppearance("#40FFFFFF", "#FFFFFFFF", 1, 6, new HaloSettings(true, "#FF101010", 2))),
        };

        SettingsStore.Save(SettingsPath, settings);
        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        loaded.Should().Be(settings);
        problem.Should().BeNull();
    }

    [Fact]
    public void Schema_1_file_gets_appearance_defaults_and_stays_untouched()
    {
        // Written by T3.4–T3.15: schema 1 is a subset of 2, so loading converts nothing and writes nothing (D31).
        const string content = """
            { "schemaVersion": 1, "overlay": { "left": 1, "top": 2, "width": 300, "height": 400 }, "hotkeys": { "toggleLock": "Ctrl+Alt+L" } }
            """;
        WriteFile(content);

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        problem.Should().BeNull();
        loaded.SchemaVersion.Should().Be(3);
        loaded.Overlay.Should().Be(new WindowBounds(1, 2, 300, 400));
        loaded.Hotkeys.Should().Be(new HotkeySettings(ToggleLock: "Ctrl+Alt+L"));
        loaded.Appearance.Should().Be(AppearanceSettings.Default);
        File.ReadAllText(SettingsPath).Should().Be(content);
    }

    [Fact]
    public void Schema_1_file_is_saved_as_schema_3()
    {
        WriteFile("""{ "schemaVersion": 1, "hotkeys": { "toggleLock": "Ctrl+Alt+L" } }""");

        var (loaded, _) = SettingsStore.Load(SettingsPath);
        SettingsStore.Save(SettingsPath, loaded);

        File.ReadAllText(SettingsPath).Should().Contain("\"schemaVersion\": 3").And.Contain("\"appearance\"").And.Contain("\"toggleLock\": \"Ctrl+Alt+L\"");
    }

    [Fact]
    public void Partial_appearance_keeps_the_defaults_of_the_rest()
    {
        WriteFile("""{ "schemaVersion": 2, "appearance": { "legend": { "fontSize": 14 }, "crates": { "fillAlpha": 100 } } }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        problem.Should().BeNull();
        loaded.Appearance.Should().Be(AppearanceSettings.Default with
        {
            Legend = LegendAppearance.Default with { FontSize = 14 },
            Crates = CrateAppearance.Default with { FillAlpha = 100 },
        });
    }

    [Fact]
    public void Schema_2_file_without_rack_number_font_size_gets_the_default()
    {
        // Optional since T4.6, no schemaVersion bump (D31): a schema 2 file of T4.1 has no rackNumberFontSize.
        WriteFile("""{ "schemaVersion": 2, "appearance": { "crates": { "fillAlpha": 100 } } }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        problem.Should().BeNull();
        loaded.Appearance.Crates.Should().Be(CrateAppearance.Default with { FillAlpha = 100 });
        loaded.Appearance.Crates.RackNumberFontSize.Should().Be(27);
    }

    [Fact]
    public void Null_section_or_halo_means_its_defaults()
    {
        WriteFile("""{ "schemaVersion": 2, "appearance": { "window": null, "crates": { "halo": null } } }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        problem.Should().BeNull();
        loaded.Appearance.Should().Be(AppearanceSettings.Default);
    }

    [Fact]
    public void Value_out_of_range_is_clamped_with_a_problem_and_the_rest_applies()
    {
        const string content = """
            { "schemaVersion": 2, "overlay": { "left": 1, "top": 2, "width": 300, "height": 400 },
              "appearance": { "legend": { "fontSize": 0 }, "crates": { "fillAlpha": 300 }, "window": { "background": "#80FF0000" } } }
            """;
        WriteFile(content);

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        loaded.Appearance.Legend.FontSize.Should().Be(AppearanceRules.MinFontSize);
        loaded.Appearance.Crates.FillAlpha.Should().Be(255);
        loaded.Appearance.Window.Background.Should().Be("#80FF0000");
        loaded.Overlay.Should().Be(new WindowBounds(1, 2, 300, 400));
        problem.Should().Contain("legend.fontSize").And.Contain("crates.fillAlpha");
        File.ReadAllText(SettingsPath).Should().Be(content);
    }

    [Fact]
    public void Missing_file_gives_defaults_without_a_problem()
    {
        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        loaded.Should().Be(AppSettings.Default);
        problem.Should().BeNull();
    }

    [Theory]
    [InlineData("this is not json")]
    [InlineData("null")]
    [InlineData("""{ "overlay": null }""")]                                     // no schemaVersion
    [InlineData("""{ "schemaVersion": 4, "overlay": null }""")]                 // newer app wrote it
    [InlineData("""{ "schemaVersion": 1, "overlay": null, "opacity": 0.5 }""")] // unknown property
    [InlineData("""{ "schemaVersion": 1, "overlay": { "left": 1, "top": 2 } }""")] // missing width/height
    [InlineData("""{ "schemaVersion": 1, "hotkeys": { "toggleLok": "Ctrl+Alt+L" } }""")] // typo in a hotkey name
    [InlineData("""{ "schemaVersion": 2, "appearance": { "legend": { "fontsize": 14 } } }""")]      // typo in a key (D31: strict)
    [InlineData("""{ "schemaVersion": 2, "appearance": { "legend": { "fontSize": "big" } } }""")]   // wrong JSON type
    [InlineData("""{ "schemaVersion": 2, "appearance": { "crates": { "fillAlpha": 3.5 } } }""")]    // not a whole number
    [InlineData("""{ "schemaVersion": 2, "appearance": { "window": { "background": null } } }""")]  // null for a colour
    [InlineData("""{ "schemaVersion": 2, "legend": { "align": "left" } }""")]                       // unknown key in legend
    [InlineData("""{ "schemaVersion": 2, "legend": { "visible": "no" } }""")]                       // wrong JSON type
    [InlineData("""{ "schemaVersion": 2, "legend": { "position": 3 } }""")]                         // a number, not a name
    [InlineData("""{ "schemaVersion": 2, "appearance": { "legend": { "position": "top-left" } } }""")] // look, not layout: wrong level
    [InlineData("""{ "schemaVersion": 3, "updates": { "checkOnStartup": true, "channel": "beta" } }""")] // unknown key in updates (T11.1)
    [InlineData("""{ "schemaVersion": 3, "updates": { "checkOnStartup": "yes" } }""")]                  // wrong JSON type
    [InlineData("""{ "schemaVersion": 3, "shipData": { "checkOnStartup": true, "source": "x" } }""")]  // unknown key in shipData (T12.3)
    [InlineData("""{ "schemaVersion": 3, "shipData": { "skippedVersion": 3 } }""")]                    // wrong JSON type
    public void Broken_file_gives_defaults_with_a_problem_and_stays_untouched(string content)
    {
        WriteFile(content);

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        loaded.Should().Be(AppSettings.Default);
        problem.Should().NotBeNullOrWhiteSpace();
        File.ReadAllText(SettingsPath).Should().Be(content);
    }

    [Fact]
    public void File_without_overlay_gives_no_bounds()
    {
        WriteFile("""{ "schemaVersion": 1 }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        loaded.Overlay.Should().BeNull();
        problem.Should().BeNull();
    }

    [Fact]
    public void Broken_file_problem_says_the_next_save_keeps_a_backup()
    {
        WriteFile("{ broken");

        var (_, problem) = SettingsStore.Load(SettingsPath);

        problem.Should().Contain($"The next save overwrites {SettingsPath}, keeping the old file as settings.json.bak.");
    }

    [Fact]
    public void Broken_file_writes_its_notice_to_the_log()
    {
        WriteFile("{ broken");

        var (_, problem) = SettingsStore.Load(SettingsPath);

        // The path holds this test's own folder, so parallel tests writing the same log don't matter (K10, F9). Since the
        // migration (T10.4a) the reader of the tree finds broken JSON: its JsonException subtype is logged by name.
        TestLog.Text().Should().Contain($" Settings: {problem} [JsonReaderException]");
    }

    // Backup (T6.1)

    [Fact]
    public void BackUp_copies_byte_for_byte_even_if_the_file_is_not_JSON()
    {
        // BOM, broken JSON and a byte that is no UTF-8: a copy that decodes and re-encodes would change it.
        byte[] content = [0xEF, 0xBB, 0xBF, (byte)'{', (byte)' ', 0xFF, (byte)'\r', (byte)'\n'];
        Directory.CreateDirectory(_folder);
        File.WriteAllBytes(SettingsPath, content);

        SettingsStore.BackUp(SettingsPath);

        File.ReadAllBytes(SettingsStore.BackupPath(SettingsPath)).Should().Equal(content);
        File.ReadAllBytes(SettingsPath).Should().Equal(content);
    }

    [Fact]
    public void BackUp_replaces_an_older_backup()
    {
        WriteFile("new");
        File.WriteAllText(SettingsStore.BackupPath(SettingsPath), "from an earlier run");

        SettingsStore.BackUp(SettingsPath);

        File.ReadAllText(SettingsStore.BackupPath(SettingsPath)).Should().Be("new");
    }

    [Fact]
    public void BackUp_without_a_file_writes_nothing()
    {
        SettingsStore.BackUp(SettingsPath);

        File.Exists(SettingsStore.BackupPath(SettingsPath)).Should().BeFalse();
    }

    [Fact]
    public void BackupPath_is_next_to_the_file()
    {
        SettingsStore.BackupPath(SettingsPath).Should().Be(Path.Combine(_folder, "settings.json.bak"));
    }

    [Fact]
    public void DefaultPath_is_in_local_app_data()
    {
        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

        SettingsStore.DefaultPath.Should().Be(Path.Combine(localAppData, "SC-CargoPlan", "settings.json"));
    }

    // T11.1 (D109, D105 addendum): optional, no schemaVersion bump (D31).
    [Theory]
    [InlineData("""{ "schemaVersion": 3 }""")]
    [InlineData("""{ "schemaVersion": 3, "updates": null }""")]
    [InlineData("""{ "schemaVersion": 3, "updates": {} }""")]
    [InlineData("""{ "schemaVersion": 2 }""")]
    public void File_without_updates_checks_at_start_and_skips_nothing(string content)
    {
        WriteFile(content);

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        problem.Should().BeNull();
        loaded.Updates.Should().Be(new UpdateSettings(CheckOnStartup: true, SkippedVersion: null));
    }

    [Fact]
    public void Updates_keep_what_the_file_says()
    {
        WriteFile("""{ "schemaVersion": 3, "updates": { "checkOnStartup": false, "skippedVersion": "0.9.1" } }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        problem.Should().BeNull();
        loaded.Updates.Should().Be(new UpdateSettings(false, "0.9.1"));
    }

    [Fact]
    public void A_skipped_version_that_is_no_version_is_dropped_with_a_line()
    {
        // At the file boundary (A6): the rest of the file applies.
        WriteFile("""{ "schemaVersion": 3, "updates": { "checkOnStartup": false, "skippedVersion": "later" } }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        loaded.Updates.Should().Be(new UpdateSettings(false, null));
        problem.Should().Be("settings.json: updates.skippedVersion \"later\" is not a version (like 0.5.0), skipping none.");
    }

    [Fact]
    public void Save_writes_the_updates_with_a_null_skipped_version()
    {
        // Every key in the file, so a player editing it by hand sees what there is (D31).
        SettingsStore.Save(SettingsPath, AppSettings.Default);

        var updates = JsonNode.Parse(File.ReadAllText(SettingsPath))!["updates"]!.AsObject();
        updates.Select(p => p.Key).Should().Equal("checkOnStartup", "skippedVersion");
        updates["checkOnStartup"]!.GetValue<bool>().Should().BeTrue();
        updates["skippedVersion"].Should().BeNull();
    }

    [Fact]
    public void Save_then_Load_keeps_the_updates()
    {
        var settings = AppSettings.Default with { Updates = new UpdateSettings(false, "0.9.1") };

        SettingsStore.Save(SettingsPath, settings);
        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        loaded.Should().Be(settings);
        problem.Should().BeNull();
    }

    // T12.3 (R1 of the approval): optional like updates, settings.json stays schema 3.
    [Theory]
    [InlineData("""{ "schemaVersion": 3 }""")]
    [InlineData("""{ "schemaVersion": 3, "shipData": null }""")]
    [InlineData("""{ "schemaVersion": 3, "shipData": {} }""")]
    [InlineData("""{ "schemaVersion": 2 }""")]
    public void File_without_ship_data_checks_at_start_and_skips_nothing(string content)
    {
        WriteFile(content);

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        problem.Should().BeNull();
        loaded.ShipData.Should().Be(new UpdateSettings(CheckOnStartup: true, SkippedVersion: null));
        loaded.SchemaVersion.Should().Be(3);
    }

    [Fact]
    public void Ship_data_keep_what_the_file_says()
    {
        WriteFile("""{ "schemaVersion": 3, "shipData": { "checkOnStartup": false, "skippedVersion": "ships-2026.11.1" } }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        problem.Should().BeNull();
        loaded.ShipData.Should().Be(new UpdateSettings(false, "ships-2026.11.1"));
        loaded.Updates.Should().Be(UpdateSettings.Default);
    }

    [Theory]
    [InlineData("2026.11.1")]
    [InlineData("0.9.1")]
    [InlineData("later")]
    public void A_skipped_ship_data_release_that_is_no_tag_is_dropped_with_a_line(string skipped)
    {
        WriteFile($$"""{ "schemaVersion": 3, "shipData": { "checkOnStartup": false, "skippedVersion": "{{skipped}}" } }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        loaded.ShipData.Should().Be(new UpdateSettings(false, null));
        problem.Should().Be($"settings.json: shipData.skippedVersion \"{skipped}\" is not a data release (like ships-2026.11.1), skipping none.");
    }

    [Fact]
    public void Save_writes_the_ship_data_after_the_updates()
    {
        SettingsStore.Save(SettingsPath, AppSettings.Default);

        var file = JsonNode.Parse(File.ReadAllText(SettingsPath))!.AsObject();
        var keys = file.Select(p => p.Key).ToList();
        keys.IndexOf("shipData").Should().Be(keys.IndexOf("updates") + 1);
        file["shipData"]!.AsObject().Select(p => p.Key).Should().Equal("checkOnStartup", "skippedVersion");
        file["schemaVersion"]!.GetValue<int>().Should().Be(3);
    }

    [Fact]
    public void Save_then_Load_keeps_the_ship_data()
    {
        var settings = AppSettings.Default with { ShipData = new UpdateSettings(false, "ships-2026.11.1") };

        SettingsStore.Save(SettingsPath, settings);
        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        loaded.Should().Be(settings);
        problem.Should().BeNull();
    }

    // T13.2: the tab, the rank and the faction of the route planner; optional like shipData, settings.json stays schema 3.
    [Theory]
    [InlineData("""{ "schemaVersion": 3 }""")]
    [InlineData("""{ "schemaVersion": 3, "routes": null }""")]
    [InlineData("""{ "schemaVersion": 3, "routes": {} }""")]
    [InlineData("""{ "schemaVersion": 2 }""")]
    public void File_without_routes_starts_in_the_cargo_tab_with_every_rank(string content)
    {
        WriteFile(content);

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        problem.Should().BeNull();
        loaded.Routes.Should().Be(new RoutesSettings("cargo", "master", null, "Everus Harbor"));
        loaded.Routes.IsPlanTab.Should().BeFalse();
        loaded.Routes.Times.Should().Be(new RoutesTimes(10, 20, 4), "design §4.7's defaults (T13.4)");
        loaded.Routes.Times.Loop.Should().Be(LoopTimes.Default);
        (loaded.Routes.LoopsSort, loaded.Routes.Sort).Should().Be(("hour", LoopSort.PerHour));
        loaded.SchemaVersion.Should().Be(3);
    }

    // T13.4: the loops' times and sort; additive like hub, no schema bump.
    [Fact]
    public void Routes_keep_the_loops_times_and_sort()
    {
        WriteFile("""{ "schemaVersion": 3, "routes": { "times": { "station": 5, "crate": 30, "jump": 2 }, "loopsSort": "landing" } }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        problem.Should().BeNull();
        loaded.Routes.Times.Should().Be(new RoutesTimes(5, 30, 2));
        loaded.Routes.Times.Loop.Should().Be(new LoopTimes(5, 30, 2));
        loaded.Routes.Sort.Should().Be(LoopSort.PerLanding);
    }

    // K16 (lesson B18): every word the sort button can reach, read, written and read again.
    [Theory]
    [InlineData("hour", LoopSort.PerHour)]
    [InlineData("loop", LoopSort.PerLoop)]
    [InlineData("landing", LoopSort.PerLanding)]
    [InlineData("crate", LoopSort.PerCrate)]
    public void Every_loops_sort_word_round_trips(string word, LoopSort sort)
    {
        WriteFile($$"""{ "schemaVersion": 3, "routes": { "loopsSort": "{{word}}" } }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);
        SettingsStore.Save(SettingsPath, loaded);
        var (again, _) = SettingsStore.Load(SettingsPath);

        problem.Should().BeNull();
        loaded.Routes.Sort.Should().Be(sort);
        RoutesSettings.Word(sort).Should().Be(word);
        JsonNode.Parse(File.ReadAllText(SettingsPath))!["routes"]!["loopsSort"]!.GetValue<string>().Should().Be(word);
        again.Should().Be(loaded);
    }

    // K20 (D135, lesson B18): every word the type button reaches, read, written and read again.
    [Theory]
    [InlineData("ring", LoopKind.LocalRing)]
    [InlineData("direct", LoopKind.Direct)]
    [InlineData("system", LoopKind.SystemWide)]
    [InlineData("shuttle", LoopKind.Shuttle)]
    public void Every_loops_type_word_round_trips(string word, LoopKind kind)
    {
        WriteFile($$"""{ "schemaVersion": 3, "routes": { "loopsType": "{{word}}" } }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);
        SettingsStore.Save(SettingsPath, loaded);
        var (again, _) = SettingsStore.Load(SettingsPath);

        problem.Should().BeNull();
        loaded.Routes.Type.Should().Be(kind);
        JsonNode.Parse(File.ReadAllText(SettingsPath))!["routes"]!["loopsType"]!.GetValue<string>().Should().Be(word);
        again.Should().Be(loaded);
    }

    // K21a (D136): a surface landing's time, Martin's measurement (7 min) by default; v0.9.2 refuses an unknown key in
    // routes.times, so the default stays out of the file.
    [Fact]
    public void The_surface_time_is_7_minutes_when_missing_and_a_set_one_round_trips()
    {
        WriteFile("""{ "schemaVersion": 3, "routes": { "times": { "station": 10, "crate": 20, "jump": 4 } } }""");
        var (missing, _) = SettingsStore.Load(SettingsPath);

        missing.Routes.Times.Should().Be(RoutesTimes.Default);
        (missing.Routes.Times.SurfaceMinutes, missing.Routes.Times.Loop.SurfaceMinutes).Should().Be((7, 7));

        WriteFile("""{ "schemaVersion": 3, "routes": { "times": { "station": 10, "crate": 20, "jump": 4, "surface": 12 } } }""");
        var (loaded, problem) = SettingsStore.Load(SettingsPath);
        SettingsStore.Save(SettingsPath, loaded);
        var (again, _) = SettingsStore.Load(SettingsPath);

        problem.Should().BeNull();
        loaded.Routes.Times.Loop.Should().Be(new LoopTimes(10, 20, 4, 12));
        JsonNode.Parse(File.ReadAllText(SettingsPath))!["routes"]!["times"]!["surface"]!.GetValue<int>().Should().Be(12);
        again.Should().Be(loaded);
    }

    [Fact]
    public void The_default_surface_time_is_read_and_never_written()
    {
        WriteFile("""{ "schemaVersion": 3, "routes": { "times": { "surface": 7 } } }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);
        SettingsStore.Save(SettingsPath, loaded);

        problem.Should().BeNull();
        loaded.Routes.Times.Should().Be(RoutesTimes.Default);
        JsonNode.Parse(File.ReadAllText(SettingsPath))!["routes"]!["times"]!.AsObject().ContainsKey("surface").Should().BeFalse();
        (RoutesTimes.Default with { }).WithSurface(7).Should().Be(RoutesTimes.Default);
        RoutesTimes.Default.WithSurface(12).WithSurface(7).Should().Be(RoutesTimes.Default);
    }

    [Fact]
    public void The_loops_type_all_is_read_and_never_written()
    {
        // B-c of the K20 plan: v0.9.2 refuses an unknown key in routes, so the default stays out of the file.
        WriteFile("""{ "schemaVersion": 3, "routes": { "loopsType": "all" } }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);
        SettingsStore.Save(SettingsPath, loaded);

        problem.Should().BeNull();
        (loaded.Routes.LoopsType, loaded.Routes.Type).Should().Be(((string?)null, (LoopKind?)null));
        JsonNode.Parse(File.ReadAllText(SettingsPath))!["routes"]!.AsObject().ContainsKey("loopsType").Should().BeFalse();
    }

    [Theory]
    [InlineData("loopsType", "\"planetary\"", "routes.loopsType \"planetary\" is not all, ring, direct, system or shuttle, using all.")]
    [InlineData("times", """{ "station": 0 }""", "routes.times.station 0 is not 1–60 minutes, using 10.")]
    [InlineData("times", """{ "crate": 121 }""", "routes.times.crate 121 is not 5–120 seconds, using 20.")]
    [InlineData("times", """{ "jump": 31 }""", "routes.times.jump 31 is not 1–30 minutes, using 4.")]
    [InlineData("times", """{ "surface": 0 }""", "routes.times.surface 0 is not 1–60 minutes, using 7.")]
    [InlineData("times", """{ "surface": 61 }""", "routes.times.surface 61 is not 1–60 minutes, using 7.")]
    [InlineData("times", "null", null)]
    [InlineData("loopsSort", "\"aUEC\"", "routes.loopsSort \"aUEC\" is not hour, loop, landing or crate, using hour.")]
    [InlineData("planBlock", "\"folded\"", "routes.planBlock \"folded\" is not open or closed, using open.")]
    public void A_loop_setting_out_of_range_falls_back_with_a_line(string key, string json, string? line)
    {
        WriteFile($$"""{ "schemaVersion": 3, "routes": { "{{key}}": {{json}} } }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        loaded.Routes.Should().Be(RoutesSettings.Default);
        problem.Should().Be(line is null ? null : $"settings.json: {line}");
    }

    [Theory]
    [InlineData("0.3", 0.3, null)]
    [InlineData("0.05", 0.5, "routes.mapLegendHeight 0.05 is not 0.1–0.9, using 0.5.")]
    [InlineData("0.95", 0.5, "routes.mapLegendHeight 0.95 is not 0.1–0.9, using 0.5.")]
    public void Routes_keep_the_map_legend_height_and_one_out_of_its_range_falls_back_with_a_line(string json, double kept, string? line)
    {
        // Gate finding 7b (Martin): the plan's bar under the map has its own share of the overlay, 10–90 %, default 50 %.
        WriteFile($$"""{ "schemaVersion": 3, "routes": { "mapLegendHeight": {{json}} } }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        loaded.Routes.MapLegendHeight.Should().Be(kept);
        problem.Should().Be(line is null ? null : $"settings.json: {line}");
        RoutesSettings.Default.MapLegendHeight.Should().Be(0.5);
    }

    [Fact]
    public void Routes_keep_the_plan_blocks_state()
    {
        // Gate 6b (T13.6): the block "Plan" folded or not, kept for the next start.
        WriteFile("""{ "schemaVersion": 3, "routes": { "planBlock": "closed" } }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        problem.Should().BeNull();
        (loaded.Routes.PlanBlock, loaded.Routes.IsBlockOpen).Should().Be(("closed", false));
        RoutesSettings.Default.IsBlockOpen.Should().BeTrue("open while nothing says otherwise");
    }

    [Fact]
    public void Routes_keep_the_measured_times_switch_and_it_is_on_without_one()
    {
        // T13.6c: additive like planBlock, no schema bump; a file without the key ranks by the player's runs.
        RoutesSettings.Default.UseMeasured.Should().BeTrue();
        var settings = AppSettings.Default with { Routes = RoutesSettings.Default with { UseMeasured = false } };

        SettingsStore.Save(SettingsPath, settings);
        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        File.ReadAllText(SettingsPath).Should().Contain("\"useMeasured\": false");
        loaded.Should().Be(settings);
        problem.Should().BeNull();
    }

    [Fact]
    public void The_Plan_tab_shows_without_the_switch_and_its_key_is_not_written()
    {
        // K13 (point 1): missing = shown; v0.8.0 refuses an unknown key in a known section, so only "false" is ever written.
        RoutesSettings.Default.ShowPlanTab.Should().BeNull();
        RoutesSettings.Default.IsPlanTabShown.Should().BeTrue();

        SettingsStore.Save(SettingsPath, AppSettings.Default);

        SavedFile()["routes"]!.AsObject().ContainsKey("showPlanTab").Should().BeFalse();
    }

    [Fact]
    public void A_hidden_Plan_tab_is_kept_and_written_as_false()
    {
        var settings = AppSettings.Default with { Routes = RoutesSettings.Default with { ShowPlanTab = false } };

        SettingsStore.Save(SettingsPath, settings);
        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        SavedFile()["routes"]!["showPlanTab"]!.GetValue<bool>().Should().BeFalse();
        loaded.Should().Be(settings);
        loaded.Routes.IsPlanTabShown.Should().BeFalse();
        problem.Should().BeNull();
    }

    [Fact]
    public void A_shown_Plan_tab_written_by_hand_reads_as_the_default_and_loses_its_key_on_the_next_save()
    {
        // K13: "true" is what a missing key says; kept as null, the next save leaves the key out for v0.8.0.
        WriteFile("""{ "schemaVersion": 3, "routes": { "showPlanTab": true } }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);
        SettingsStore.Save(SettingsPath, loaded);

        problem.Should().BeNull();
        loaded.Routes.Should().Be(RoutesSettings.Default);
        SavedFile()["routes"]!.AsObject().ContainsKey("showPlanTab").Should().BeFalse();
    }

    // K17 (P1): routes.planBlockStart, the block's mode next to its state (planBlock); written only when not auto, since
    // v0.9.1 refuses an unknown key in routes (like showPlanTab).

    [Theory]
    [InlineData(null, PlanBlockMode.Auto)]
    [InlineData("open", PlanBlockMode.Open)]
    [InlineData("closed", PlanBlockMode.Closed)]
    public void The_plan_blocks_start_mode_survives_write_read_write_and_auto_writes_no_key(string? word, PlanBlockMode mode)
    {
        var settings = AppSettings.Default with { Routes = RoutesSettings.Default with { PlanBlockStart = word } };

        SettingsStore.Save(SettingsPath, settings);
        var first = File.ReadAllText(SettingsPath);
        var (loaded, problem) = SettingsStore.Load(SettingsPath);
        SettingsStore.Save(SettingsPath, loaded);

        problem.Should().BeNull();
        loaded.Should().Be(settings);
        loaded.Routes.BlockMode.Should().Be(mode);
        File.ReadAllText(SettingsPath).Should().Be(first);
        SavedFile()["routes"]!.AsObject().ContainsKey("planBlockStart").Should().Be(word is not null);
    }

    [Theory]
    [InlineData("\"auto\"", null)]
    [InlineData("\"folded\"", "routes.planBlockStart \"folded\" is not auto, open or closed, using auto.")]
    public void A_plan_block_start_of_auto_or_out_of_the_format_reads_as_auto_and_loses_its_key(string json, string? line)
    {
        WriteFile($$"""{ "schemaVersion": 3, "routes": { "planBlockStart": {{json}} } }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);
        SettingsStore.Save(SettingsPath, loaded);

        loaded.Routes.Should().Be(RoutesSettings.Default);
        problem.Should().Be(line is null ? null : $"settings.json: {line}");
        SavedFile()["routes"]!.AsObject().ContainsKey("planBlockStart").Should().BeFalse();
    }

    // K17: appearance.plan, the placeholder lines' colours per state; written only when not the defaults, since v0.9.1
    // refuses an unknown key in appearance.

    [Fact]
    public void The_plan_colours_survive_write_read_write_and_the_defaults_write_no_key()
    {
        PlanAppearance.Default.Should().Be(new PlanAppearance("#99E6E6E6", "#FFD0F8C0", "#FFE6E6E6"));
        AppearanceSettings.Default.Plan.Should().BeNull();
        AppearanceSettings.Default.EffectivePlan.Should().Be(PlanAppearance.Default);
        (AppearanceSettings.Default with { Plan = PlanAppearance.Default }).Should().Be(AppearanceSettings.Default, "the defaults are no colours of one's own");

        SettingsStore.Save(SettingsPath, AppSettings.Default);
        SavedFile()["appearance"]!.AsObject().ContainsKey("plan").Should().BeFalse();

        var settings = AppSettings.Default with
        {
            Appearance = AppearanceSettings.Default with { Plan = new PlanAppearance("#80FFFFFF", "#FFA0A0FF", "#FFFFFFFF") },
        };
        SettingsStore.Save(SettingsPath, settings);
        var first = File.ReadAllText(SettingsPath);
        var (loaded, problem) = SettingsStore.Load(SettingsPath);
        SettingsStore.Save(SettingsPath, loaded);

        problem.Should().BeNull();
        loaded.Should().Be(settings);
        File.ReadAllText(SettingsPath).Should().Be(first);
        SavedFile()["appearance"]!["plan"]!.AsObject().Select(p => p.Key).Should().Equal("openForeground", "seenForeground", "filledForeground");
    }

    [Fact]
    public void A_plan_colour_that_is_none_falls_back_with_a_line_and_the_rest_keep_theirs()
    {
        WriteFile("""{ "schemaVersion": 3, "appearance": { "plan": { "seenForeground": "mint", "filledForeground": "#FFFFFFFF" } } }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        loaded.Appearance.EffectivePlan.Should().Be(PlanAppearance.Default with { FilledForeground = "#FFFFFFFF" });
        problem.Should().Be("settings.json: appearance.plan.seenForeground \"mint\" is not a color (#AARRGGBB or #RRGGBB), using #FFD0F8C0.");
    }

    // K19: appearance.map, the map's mission panel; written only when not the defaults, since v0.9.2 refuses an unknown key
    // in appearance (P3).

    [Fact]
    public void The_map_colours_survive_write_read_write_and_the_defaults_write_no_key()
    {
        MapAppearance.Default.Should().Be(new MapAppearance("#F0141414", "#FFE6E6E6"));
        // K19c.1b lock gate (Martin, 9 Dec 2026): 20 % the lowest readable for both, 40 % for both the default.
        (MapAppearance.Default.RestOpacity, MapAppearance.Default.DimOpacity).Should().Be((0.4, 0.4));
        AppearanceSettings.Default.Map.Should().BeNull();
        AppearanceSettings.Default.EffectiveMap.Should().Be(MapAppearance.Default);
        (AppearanceSettings.Default with { Map = MapAppearance.Default }).Should().Be(AppearanceSettings.Default, "the defaults are no colours of one's own");

        SettingsStore.Save(SettingsPath, AppSettings.Default);
        SavedFile()["appearance"]!.AsObject().ContainsKey("map").Should().BeFalse();

        var settings = AppSettings.Default with
        {
            Appearance = AppearanceSettings.Default with { Map = new MapAppearance("#FFF0F0F0", "#FF202020") },
        };
        SettingsStore.Save(SettingsPath, settings);
        var first = File.ReadAllText(SettingsPath);
        var (loaded, problem) = SettingsStore.Load(SettingsPath);
        SettingsStore.Save(SettingsPath, loaded);

        problem.Should().BeNull();
        loaded.Should().Be(settings);
        File.ReadAllText(SettingsPath).Should().Be(first);
        SavedFile()["appearance"]!["map"]!.AsObject().Select(p => p.Key).Should().Equal("panelBackground", "panelForeground", "restOpacity", "dimOpacity");
    }

    // K19c.1b (lesson B18): the map's line opacities, both of one's own, one, none (the colours only), write–read–write.
    [Theory]
    [InlineData(0.7, 0.15)]
    [InlineData(0.7, null)]
    [InlineData(null, 0.15)]
    [InlineData(null, null)]
    public void The_map_line_opacities_survive_write_read_write(double? rest, double? dim)
    {
        var map = new MapAppearance("#FFF0F0F0", "#FF202020") with
        {
            RestOpacity = rest ?? MapAppearance.Default.RestOpacity,
            DimOpacity = dim ?? MapAppearance.Default.DimOpacity,
        };
        var settings = AppSettings.Default with { Appearance = AppearanceSettings.Default with { Map = map } };

        SettingsStore.Save(SettingsPath, settings);
        var first = File.ReadAllText(SettingsPath);
        var (loaded, problem) = SettingsStore.Load(SettingsPath);
        SettingsStore.Save(SettingsPath, loaded);

        problem.Should().BeNull();
        loaded.Appearance.EffectiveMap.Should().Be(map);
        File.ReadAllText(SettingsPath).Should().Be(first);
    }

    [Fact]
    public void Map_line_opacities_missing_in_the_file_take_the_defaults_and_only_they_of_one_own_write_the_key()
    {
        // Additive (D105 pattern): a K19 file with the colours only reads as before; the defaults alone write no "map".
        WriteFile("""{ "schemaVersion": 3, "appearance": { "map": { "panelBackground": "#FFF0F0F0" } } }""");
        SettingsStore.Load(SettingsPath).Settings.Appearance.EffectiveMap.Should().Be(MapAppearance.Default with { PanelBackground = "#FFF0F0F0" });

        (AppearanceSettings.Default with { Map = MapAppearance.Default with { RestOpacity = MapAppearance.Default.RestOpacity } }).Map.Should().BeNull();
        (AppearanceSettings.Default with { Map = MapAppearance.Default with { DimOpacity = 0.5 } }).Map.Should().NotBeNull("an opacity of one's own is written");
    }

    [Theory]
    [InlineData("restOpacity", 0.05, 0.1)]
    [InlineData("restOpacity", 1.5, 1.0)]
    [InlineData("dimOpacity", 0, 0.1)]
    [InlineData("dimOpacity", 2, 1.0)]
    public void A_map_line_opacity_outside_10_to_100_percent_is_clamped_with_a_line(string key, double value, double clamped)
    {
        // K19c.1b: not 0, at 0 the map shows only its nodes and looks broken.
        WriteFile($$"""{ "schemaVersion": 3, "appearance": { "map": { "{{key}}": {{value.ToString(System.Globalization.CultureInfo.InvariantCulture)}} } } }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        var map = loaded.Appearance.EffectiveMap;
        (key == "restOpacity" ? map.RestOpacity : map.DimOpacity).Should().Be(clamped);
        problem.Should().Be(string.Create(System.Globalization.CultureInfo.InvariantCulture,
            $"settings.json: appearance.map.{key} {value} is outside 0.1–1, using {clamped}."));
    }

    [Fact]
    public void A_map_colour_that_is_none_falls_back_with_a_line_and_the_other_keeps_its()
    {
        WriteFile("""{ "schemaVersion": 3, "appearance": { "map": { "panelBackground": "dark", "panelForeground": "#FF000000" } } }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        loaded.Appearance.EffectiveMap.Should().Be(MapAppearance.Default with { PanelForeground = "#FF000000" });
        problem.Should().Be("settings.json: appearance.map.panelBackground \"dark\" is not a color (#AARRGGBB or #RRGGBB), using #F0141414.");
    }

    [Fact]
    public void The_map_panels_default_text_reads_on_its_default_background()
    {
        // P5: the text is grey, so contrast instead of a ΔE against the stop colours (WCAG 2.x, AAA for normal text).
        // The panel's background is nearly opaque; over the map it is taken as opaque.
        ContrastRatio(MapAppearance.Default.PanelForeground, MapAppearance.Default.PanelBackground).Should().BeGreaterThanOrEqualTo(7);
    }

    // Source: https://www.w3.org/TR/WCAG21/#dfn-contrast-ratio and #dfn-relative-luminance
    private static double ContrastRatio(string a, string b)
    {
        var (la, lb) = (Luminance(a), Luminance(b));
        return (Math.Max(la, lb) + 0.05) / (Math.Min(la, lb) + 0.05);

        static double Luminance(string argb)
        {
            var colour = (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(argb);
            return (0.2126 * Linear(colour.R)) + (0.7152 * Linear(colour.G)) + (0.0722 * Linear(colour.B));
        }

        static double Linear(byte channel)
        {
            var c = channel / 255.0;
            return c <= 0.04045 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4);
        }
    }

    [Fact]
    public void Routes_keep_what_the_file_says()
    {
        WriteFile("""{ "schemaVersion": 3, "routes": { "tab": "plan", "rank": "senior", "faction": "cfp", "hub": "Baijini Point" } }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        problem.Should().BeNull();
        loaded.Routes.Should().Be(new RoutesSettings("plan", "senior", "cfp", "Baijini Point"));
        loaded.Routes.IsPlanTab.Should().BeTrue();
        loaded.Routes.MaxRank.Should().Be(HaulRank.Senior);
        loaded.Routes.PlayerFaction.Should().Be(HaulFaction.Cfp);
    }

    [Theory]
    [InlineData("tab", "routes", "routes.tab \"routes\" is not cargo or plan, using cargo.")]
    [InlineData("rank", "Senior", "routes.rank \"Senior\" is not a rank (trainee … master), using master.")]
    [InlineData("faction", "xenothreat", "routes.faction \"xenothreat\" is not hh or cfp, using none.")]
    [InlineData("hub", "Area18", "routes.hub \"Area18\" is not a Stanton hub (Everus Harbor, Seraphim Station, Baijini Point, Port Tressler), using Everus Harbor.")]
    public void A_route_word_out_of_the_format_falls_back_with_a_line(string key, string word, string line)
    {
        WriteFile($$"""{ "schemaVersion": 3, "routes": { "{{key}}": "{{word}}" } }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        loaded.Routes.Should().Be(RoutesSettings.Default);
        problem.Should().Be($"settings.json: {line}");
    }

    [Fact]
    public void Save_writes_the_routes_after_the_ship_data()
    {
        SettingsStore.Save(SettingsPath, AppSettings.Default);

        var file = JsonNode.Parse(File.ReadAllText(SettingsPath))!.AsObject();
        var keys = file.Select(p => p.Key).ToList();
        keys.IndexOf("routes").Should().Be(keys.IndexOf("shipData") + 1);
        file["routes"]!.AsObject().Select(p => p.Key).Should().Equal("tab", "rank", "faction", "hub", "loopsSort", "planBlock", "useMeasured", "mapLegendHeight", "times");
        file["routes"]!["times"]!.AsObject().Select(p => p.Key).Should().Equal("station", "crate", "jump");
    }

    [Fact]
    public void Save_then_Load_keeps_the_routes()
    {
        var settings = AppSettings.Default with { Routes = new RoutesSettings("plan", "junior", "hh", "Port Tressler", new RoutesTimes(7, 15, 3), "loop") };

        SettingsStore.Save(SettingsPath, settings);
        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        loaded.Should().Be(settings);
        problem.Should().BeNull();
    }

    // Unknown sections (T14.3a, D105 addendum): an object at the top level the reader doesn't know is kept and written back.

    private const string FutureSection = """{ "a": 1, "list": [1, "Ctrl+Alt+L", null, 2.5], "deep": { "b": true, "c": "x" } }""";

    private JsonObject SavedFile() => JsonNode.Parse(File.ReadAllText(SettingsPath))!.AsObject();

    [Fact]
    public void An_unknown_section_is_kept_and_written_back_unchanged()
    {
        WriteFile($$"""{ "schemaVersion": 3, "overlay": { "left": 1, "top": 2, "width": 300, "height": 400 }, "future": {{FutureSection}} }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);
        SettingsStore.Save(SettingsPath, loaded);

        problem.Should().BeNull();
        loaded.Overlay.Should().Be(new WindowBounds(1, 2, 300, 400));
        JsonNode.DeepEquals(SavedFile()["future"], JsonNode.Parse(FutureSection)).Should().BeTrue(SavedFile().ToJsonString());
    }

    [Fact]
    public void An_unknown_section_next_to_vr_is_kept_and_vr_is_read()
    {
        WriteFile($$"""{ "schemaVersion": 3, "vr": { "enabled": true, "widthMeters": 0.8 }, "future": {{FutureSection}} }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);
        SettingsStore.Save(SettingsPath, loaded);

        problem.Should().BeNull();
        loaded.Vr.Should().Be(VrSettings.Default with { Enabled = true, WidthMeters = 0.8 });
        JsonNode.DeepEquals(SavedFile()["future"], JsonNode.Parse(FutureSection)).Should().BeTrue();
        SavedFile()["vr"]!["widthMeters"]!.GetValue<double>().Should().Be(0.8);
    }

    [Fact]
    public void Two_unknown_sections_are_both_kept()
    {
        WriteFile($$"""{ "schemaVersion": 3, "future": {{FutureSection}}, "other": {} }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);
        SettingsStore.Save(SettingsPath, loaded);

        problem.Should().BeNull();
        JsonNode.DeepEquals(SavedFile()["future"], JsonNode.Parse(FutureSection)).Should().BeTrue();
        JsonNode.DeepEquals(SavedFile()["other"], new JsonObject()).Should().BeTrue();
    }

    [Fact]
    public void An_unknown_section_in_a_schema_2_file_is_kept_after_the_migration()
    {
        WriteFile($$"""{ "schemaVersion": 2, "contractTracker": { "enabled": true }, "future": {{FutureSection}} }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);
        SettingsStore.Save(SettingsPath, loaded);

        problem.Should().BeNull();
        SavedFile()["schemaVersion"]!.GetValue<int>().Should().Be(3);
        SavedFile().ContainsKey("contractTracker").Should().BeFalse("the migration takes it, the tolerance must not keep it");
        JsonNode.DeepEquals(SavedFile()["future"], JsonNode.Parse(FutureSection)).Should().BeTrue();
    }

    [Theory]
    [InlineData("""{ "schemaVersion": 3, "vr": { "widthMeter": 1 } }""")]                 // typo in a known section
    [InlineData("""{ "schemaVersion": 3, "routes": { "tabb": "plan" } }""")]              // typo in a known section
    [InlineData("""{ "schemaVersion": 3, "vr": { "enabled": "yes" } }""")]                // wrong JSON type
    [InlineData("""{ "schemaVersion": 3, "shipOutlin": "hologram" }""")]                  // unknown scalar: a misspelt flat key
    [InlineData("""{ "schemaVersion": 3, "future": [1, 2] }""")]                          // unknown array
    [InlineData("""{ "schemaVersion": 3, "future": null }""")]                            // unknown null
    public void An_unknown_key_that_is_no_section_still_costs_the_file(string content)
    {
        WriteFile(content);

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        loaded.Should().Be(AppSettings.Default);
        problem.Should().StartWith("Settings not loaded");
        File.ReadAllText(SettingsPath).Should().Be(content);
    }

    [Fact]
    public void A_kept_section_is_logged()
    {
        WriteFile($$"""{ "schemaVersion": 3, "future": {{FutureSection}}, "other": {} }""");

        SettingsStore.Load(SettingsPath);

        // The path holds this test's own folder, so parallel tests writing the same log don't matter.
        TestLog.Text().Should().Contain($" Settings: {SettingsPath}: kept unknown section(s) \"future\", \"other\" as they are");
    }

    [Theory]
    [InlineData("hotkey", "hotkeys")]
    [InlineData("Hotkeys", "hotkeys")]
    [InlineData("apperance", "appearance")]
    [InlineData("ROUTES", "routes")]
    public void A_kept_section_named_like_a_known_one_gets_a_line(string name, string known)
    {
        // K1 of the approval: a misspelt section keeps the file but not its settings; the line says which.
        WriteFile($$"""{ "schemaVersion": 3, "{{name}}": { "toggleLock": "Ctrl+Alt+L" } }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        loaded.Hotkeys.Should().Be(HotkeySettings.Default);
        problem.Should().Be($"settings.json: section \"{name}\" is unknown and kept as it is – did you mean \"{known}\"? Those settings use their defaults.");
    }

    [Theory]
    [InlineData("future")]
    [InlineData("effectiveVrr")]    // a [JsonIgnore] property is no known key: no "did you mean effectiveVr"
    [InlineData("unknownSections")] // and not one the reader would take: kept like any other
    public void A_kept_section_named_like_none_gets_no_line(string name)
    {
        WriteFile($$"""{ "schemaVersion": 3, "{{name}}": {{FutureSection}} }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        problem.Should().BeNull();
        loaded.UnknownSections.Should().ContainSingle().Which.Key.Should().Be(name);
    }

    // vr (T14.3a, D131): optional, written only once set.

    [Fact]
    public void The_vr_defaults_are_the_values_of_the_game_gate()
    {
        // T14.5 (Martin at the Luma): 28° right, 1° up, 1.45 m away, 0.1 m above eye height, 0.6 m wide, opaque.
        VrSettings.Default.Should().Be(new VrSettings(false, 28, 1, 1.45, 0.1, 0.6, 1.0));
        AppSettings.Default.Vr.Should().BeNull();
        AppSettings.Default.EffectiveVr.Should().Be(VrSettings.Default);
    }

    [Theory]
    [InlineData("""{ "schemaVersion": 3 }""")]
    [InlineData("""{ "schemaVersion": 3, "vr": null }""")]
    public void File_without_vr_reads_the_defaults_and_writes_no_vr(string content)
    {
        WriteFile(content);

        var (loaded, problem) = SettingsStore.Load(SettingsPath);
        SettingsStore.Save(SettingsPath, loaded);

        problem.Should().BeNull();
        loaded.Vr.Should().BeNull();
        loaded.EffectiveVr.Should().Be(VrSettings.Default);
        SavedFile().ContainsKey("vr").Should().BeFalse();
    }

    [Fact]
    public void Save_then_Load_keeps_every_vr_value()
    {
        var settings = AppSettings.Default with { Vr = new VrSettings(true, -12.5, 10, 2, -0.3, 1.1, 0.8) };

        SettingsStore.Save(SettingsPath, settings);
        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        problem.Should().BeNull();
        loaded.Should().Be(settings);
        SavedFile()["vr"]!.AsObject().Select(p => p.Key).Should().Equal(
            "enabled", "yawDegrees", "pitchDegrees", "distanceMeters", "heightMeters", "widthMeters", "opacity");
    }

    [Fact]
    public void A_partial_vr_keeps_the_defaults_of_the_rest()
    {
        WriteFile("""{ "schemaVersion": 3, "vr": { "yawDegrees": -20 } }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        problem.Should().BeNull();
        loaded.Vr.Should().Be(VrSettings.Default with { YawDegrees = -20 });
    }

    [Theory]
    [InlineData("yawDegrees", "120", 90, "vr.yawDegrees 120 is outside -90–90, using 90.")]
    [InlineData("yawDegrees", "-91", -90, "vr.yawDegrees -91 is outside -90–90, using -90.")]
    [InlineData("pitchDegrees", "75", 60, "vr.pitchDegrees 75 is outside -60–60, using 60.")]
    [InlineData("distanceMeters", "0.1", 0.3, "vr.distanceMeters 0.1 is outside 0.3–5, using 0.3.")]
    [InlineData("heightMeters", "-2", -1, "vr.heightMeters -2 is outside -1–1, using -1.")]
    [InlineData("widthMeters", "9", 3, "vr.widthMeters 9 is outside 0.1–3, using 3.")]
    [InlineData("opacity", "0", 0.1, "vr.opacity 0 is outside 0.1–1, using 0.1.")]
    public void A_vr_value_out_of_range_is_clamped_with_a_line_and_the_rest_applies(string key, string written, double used, string line)
    {
        WriteFile($$"""{ "schemaVersion": 3, "overlay": { "left": 1, "top": 2, "width": 300, "height": 400 }, "vr": { "enabled": true, "{{key}}": {{written}} } }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        problem.Should().Be($"settings.json: {line}");
        loaded.Overlay.Should().Be(new WindowBounds(1, 2, 300, 400));
        loaded.Vr!.Enabled.Should().BeTrue();
        var values = JsonSerializer.SerializeToNode(loaded.Vr, new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
        values[key]!.GetValue<double>().Should().Be(used);
    }

    // T14.3b: the VR hotkeys (since K15 four, with editVr), written only once set, so a file without them stays readable
    // for v0.8.0 and v0.9.0 (like vr).

    [Fact]
    public void The_vr_hotkeys_are_read()
    {
        WriteFile("""{ "schemaVersion": 3, "hotkeys": { "toggleVr": "Ctrl+Alt+V", "recenterVr": "Num5", "placeVr": "Num0", "editVr": "F1" } }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        problem.Should().BeNull();
        loaded.Hotkeys.Should().Be(new HotkeySettings(ToggleVr: "Ctrl+Alt+V", RecenterVr: "Num5", PlaceVr: "Num0", EditVr: "F1"));
        loaded.Hotkeys.ScanContracts.Should().Be("F3", "missing is still the scan's default");
    }

    [Theory]
    [InlineData("""{ "schemaVersion": 3, "hotkeys": { "toggleLock": "Ctrl+Alt+L" } }""")]
    [InlineData("""{ "schemaVersion": 3, "hotkeys": { "toggleLock": "Ctrl+Alt+L", "toggleVr": null, "recenterVr": null, "placeVr": null, "editVr": null } }""")]
    public void Vr_hotkeys_missing_or_null_are_not_written(string content)
    {
        WriteFile(content);
        var (loaded, _) = SettingsStore.Load(SettingsPath);

        SettingsStore.Save(SettingsPath, loaded);

        var hotkeys = SavedFile()["hotkeys"]!.AsObject();
        hotkeys.Select(p => p.Key).Should().Equal("toggleLock", "toggleOverlay", "replan", "discardPlan", "undo", "redo", "resetView", "scanContracts");
        hotkeys["toggleLock"]!.GetValue<string>().Should().Be("Ctrl+Alt+L");
    }

    [Fact]
    public void Set_vr_hotkeys_are_written_and_read_back()
    {
        var settings = AppSettings.Default with { Hotkeys = new HotkeySettings(ToggleVr: "Ctrl+Alt+V", PlaceVr: "Num0", EditVr: "F1") };

        SettingsStore.Save(SettingsPath, settings);
        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        problem.Should().BeNull();
        loaded.Should().Be(settings);
        var hotkeys = SavedFile()["hotkeys"]!.AsObject();
        hotkeys["toggleVr"]!.GetValue<string>().Should().Be("Ctrl+Alt+V");
        hotkeys["placeVr"]!.GetValue<string>().Should().Be("Num0");
        hotkeys["editVr"]!.GetValue<string>().Should().Be("F1", "K15, D132: the key the wiki suggests, the mobiGlas's own");
        hotkeys.ContainsKey("recenterVr").Should().BeFalse();
    }

    // toolWindows (K14): optional, written only once a tool window was moved.

    [Theory]
    [InlineData(true, true)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(false, false)]
    public void Tool_window_bounds_survive_write_read_write(bool settingsWindow, bool editor)
    {
        // Every state the tool windows reach (lesson B18): none moved, one of them, both.
        WindowBounds? settingsBounds = settingsWindow ? new(1500, 40, 420, 700) : null;
        WindowBounds? editorBounds = editor ? new(-1700, 300, 760, 480) : null;
        var settings = AppSettings.Default with
        {
            ToolWindows = settingsWindow || editor ? new ToolWindowBounds(settingsBounds, editorBounds) : null,
        };

        SettingsStore.Save(SettingsPath, settings);
        var first = File.ReadAllText(SettingsPath);
        var (loaded, problem) = SettingsStore.Load(SettingsPath);
        SettingsStore.Save(SettingsPath, loaded);

        problem.Should().BeNull();
        loaded.Should().Be(settings);
        File.ReadAllText(SettingsPath).Should().Be(first);
        SavedFile().ContainsKey("toolWindows").Should().Be(settingsWindow || editor);
        if (SavedFile()["toolWindows"] is JsonObject written)
        {
            written.ContainsKey("settings").Should().Be(settingsWindow);
            written.ContainsKey("editor").Should().Be(editor);
        }
    }

    [Theory]
    [InlineData("""{ "schemaVersion": 3 }""")]
    [InlineData("""{ "schemaVersion": 3, "toolWindows": null }""")]
    public void File_without_tool_windows_reads_none_and_writes_none(string content)
    {
        WriteFile(content);

        var (loaded, problem) = SettingsStore.Load(SettingsPath);
        SettingsStore.Save(SettingsPath, loaded);

        problem.Should().BeNull();
        loaded.ToolWindows.Should().BeNull();
        SavedFile().ContainsKey("toolWindows").Should().BeFalse("v0.9.0 keeps an unknown object but not an unknown null");
    }

    [Fact]
    public void Empty_tool_windows_read_as_no_bounds()
    {
        WriteFile("""{ "schemaVersion": 3, "toolWindows": { "editor": null } }""");

        var (loaded, problem) = SettingsStore.Load(SettingsPath);

        problem.Should().BeNull();
        loaded.ToolWindows.Should().Be(new ToolWindowBounds());
    }
}
