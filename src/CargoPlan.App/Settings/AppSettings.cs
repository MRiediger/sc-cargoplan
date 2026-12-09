using System.Text.Json;
using System.Text.Json.Serialization;
using CargoPlan.Core.Json;
using CargoPlan.Core.Routing;

namespace CargoPlan.App.Settings;

/// <summary>
/// Content of settings.json (schema version 3, T10.4a). UI state only, so it lives in the app, not in Core.
/// New settings get a default value, so files written by an older version stay readable.
/// </summary>
/// <param name="Overlay">null = never saved: the window keeps its XAML size and Windows picks the position.</param>
/// <param name="Hotkeys">Missing or null = <see cref="HotkeySettings.Default"/>: no hotkeys but the scan's F3 (D17, D104).</param>
/// <param name="Appearance">Missing (schema 1) or null = the default look (D31).</param>
/// <param name="Legend">Missing (before T4.3) or null = the legend at the bottom left with its stop lines (D33).</param>
/// <param name="ToolWindowTheme">
/// Missing (before T4.7b) or null = "system". Top level, not in <c>appearance</c>: "Reset to defaults" resets the overlay's
/// look per section and must not switch the tool windows (D36). One of <see cref="ToolWindowThemes.Names"/>.
/// </param>
/// <param name="Ship">
/// The ship's catalog id (D59), written only by a choice in the overlay header (T7.2b). Missing (before T7.2) or null = the ship of
/// plan.json, else the Hull A. A ship that doesn't load is kept here; the start falls back and says so (T7.2).
/// </param>
/// <param name="RecentShips">
/// Catalog ids of the ships chosen last, latest first, the current one included (T7.2c, <c>ShipChoices.Remember</c>); written
/// with <paramref name="Ship"/>. Missing (before T7.2c) or null = none yet. Unknown ids stay, like <c>ship</c>.
/// </param>
/// <param name="ShipOutline">
/// What lies behind the racks in the ship view (D62, D63), one of <see cref="ShipOutlineModes.Names"/>. Missing (before
/// T7.4) or null = "outline". Top level like <paramref name="ToolWindowTheme"/>: the crates' "Reset to defaults" must not
/// switch it.
/// </param>
/// <param name="DownloadShipHolograms">
/// Missing (before T7.4c-2) = true: a hologram look downloads the ship's file from the release (D63). false = no network
/// access at all, holograms already downloaded still show. A default like <c>LegendSettings.Visible</c>, optional, no
/// schema bump (D31).
/// </param>
/// <param name="HoloOpacity">
/// The hologram backdrop's opacity, <see cref="AppearanceRules.MinHoloOpacity"/> to 1 (D63); missing (before T7.4c-2) =
/// <see cref="AppearanceRules.DefaultHoloOpacity"/>. Top level next to <paramref name="ShipOutline"/>: the Ship view
/// section resets it, the crates' reset doesn't.
/// </param>
/// <param name="HoloHullColor">
/// The hologram's hull in the shaded and flat looks (D63), "#AARRGGBB", always opaque. Missing or null =
/// <see cref="AppearanceRules.DefaultHoloHullColor"/>; checked by <see cref="AppearanceRules.NormalizeHoloColor"/>.
/// </param>
/// <param name="HoloEdgeColor">The hologram's edges in the hidden-line look, like <paramref name="HoloHullColor"/>.</param>
/// <param name="ShipView">
/// Missing (before K1) or null = the defaults (D76). An object of its own, not flat like <paramref name="ShipOutline"/>:
/// zoom and the cameras per ship (K1.2) belong together; the Ship view section resets the zoom only.
/// </param>
/// <param name="Updates">
/// Missing (before v0.5.0) or null = <see cref="UpdateSettings.Default"/>: check at start, skip nothing (D109). Optional, no
/// schema bump (D31, D105 addendum).
/// </param>
/// <param name="ShipData">
/// The ship data check (T12.3, D112), the same two keys as <paramref name="Updates"/>; the skipped version is a data
/// release's tag ("ships-2026.11.1"). Missing (before v0.6.0) or null = check at start, skip nothing. Optional, no schema
/// bump (R1 of the approval, as for <paramref name="Updates"/>).
/// </param>
/// <param name="Vr">
/// The VR mode (T14.3a, D131). Missing or null stays null and is <b>not written</b>, so a file the player never set VR in
/// still opens in v0.8.0 (approval T14.3a, point 1); readers take <see cref="EffectiveVr"/>.
/// </param>
/// <param name="ToolWindows">
/// Where the settings window and the editor stood last (K14). Missing or null stays null and is <b>not written</b>, like
/// <paramref name="Vr"/>: v0.9.0 keeps an unknown object, but an unknown null costs it the file.
/// </param>
public sealed record AppSettings(
    int SchemaVersion,
    WindowBounds? Overlay = null,
    HotkeySettings? Hotkeys = null,
    AppearanceSettings? Appearance = null,
    LegendSettings? Legend = null,
    string? ToolWindowTheme = null,
    string? Ship = null,
    IReadOnlyList<string>? RecentShips = null,
    string? ShipOutline = null,
    bool DownloadShipHolograms = true,
    double HoloOpacity = AppearanceRules.DefaultHoloOpacity,
    string? HoloHullColor = null,
    string? HoloEdgeColor = null,
    ShipViewSettings? ShipView = null,
    UpdateSettings? Updates = null,
    UpdateSettings? ShipData = null,
    RoutesSettings? Routes = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] VrSettings? Vr = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] ToolWindowBounds? ToolWindows = null)
{
    public static AppSettings Default { get; } = new(SettingsStore.SupportedSchemaVersion);

    /// <summary>The VR settings in force: the file's, or the defaults while it has none.</summary>
    [JsonIgnore]
    public VrSettings EffectiveVr => Vr ?? VrSettings.Default;

    /// <summary>
    /// Objects at the top level this version doesn't know, as read (T14.3a, D105 addendum): from a newer version or a
    /// misspelt section. Written back unchanged by <see cref="SettingsStore.Save"/>; null if there were none, so records
    /// without them stay equal. JsonElement can't change, and <c>with</c> carries it through every change of the session.
    /// </summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement>? UnknownSections { get; init; }

    // Edited by hand, a gap names no ship: dropped here, at the file boundary (A6). RespectNullableAnnotations doesn't
    // reach list elements ("Limitations"). Source: https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/nullable-annotations
    public IReadOnlyList<string>? RecentShips { get; init; } =
        RecentShips is null ? null : [.. RecentShips.Where(id => !string.IsNullOrWhiteSpace(id))];

    // Not a constant, so not a default parameter value; see AppearanceSettings.
    public AppearanceSettings Appearance { get; init; } = Appearance ?? AppearanceSettings.Default;

    // A file without hotkeys gets the scan's default too (D104).
    public HotkeySettings Hotkeys { get; init; } = Hotkeys ?? HotkeySettings.Default;

    public LegendSettings Legend { get; init; } = Legend ?? LegendSettings.Default;

    public string ToolWindowTheme { get; init; } = ToolWindowTheme ?? ToolWindowThemes.DefaultName;

    public string ShipOutline { get; init; } = ShipOutline ?? ShipOutlineModes.DefaultName;

    public string HoloHullColor { get; init; } = HoloHullColor ?? AppearanceRules.DefaultHoloHullColor;

    public string HoloEdgeColor { get; init; } = HoloEdgeColor ?? AppearanceRules.DefaultHoloEdgeColor;

    public ShipViewSettings ShipView { get; init; } = ShipView ?? ShipViewSettings.Default;

    public UpdateSettings Updates { get; init; } = Updates ?? UpdateSettings.Default;

    public UpdateSettings ShipData { get; init; } = ShipData ?? UpdateSettings.Default;

    public RoutesSettings Routes { get; init; } = Routes ?? RoutesSettings.Default;
}

/// <summary>
/// The route planner (T13.2): the selected tab and the player's rank and faction, which the boards use (T13.3). Optional,
/// no schema bump (as <c>shipData</c>). Words as in docs/hauling-data-format.md; one out of the format falls back with a
/// line (<see cref="SettingsStore.Load"/>).
/// </summary>
/// <param name="Tab">
/// "cargo" or "plan": the tab the overlay starts in. "plan" is the Routes tab, labelled Plan (K1 of the T13.2 approval);
/// while it is selected an offer scan goes into routes.json only, not into the cargo (D118).
/// </param>
/// <param name="Rank">The highest rank the matrix shows, "trainee" to "master"; "master" shows every template.</param>
/// <param name="Faction">The player's side in Pyro, "hh" or "cfp"; null = both.</param>
/// <param name="Hub">
/// The Stanton hub the recipe starts from (T13.3b): Everus Harbor, Seraphim Station, Baijini Point or Port Tressler, set
/// with the Plan tab's hub button; T13.4 and T13.6 start there too. The loops measure the travel from it and start the
/// system-wide ring there (T13.4); a loop's row shows its own hub's recipe without changing this (D124).
/// </param>
/// <param name="Times">The loops' times (T13.4, design §4.7): missing or null = the defaults.</param>
/// <param name="LoopsSort">What the loop list is sorted by: "hour" (~aUEC/h), "loop", "landing" (T13.4) or "crate" (K16).</param>
/// <param name="PlanBlock">The Cargo tab's block "Plan" (T13.6, gate 6b): "open" or "closed"; Start plan opens it, the first
/// departure closes it, a click on its head toggles it.</param>
/// <param name="UseMeasured">A loop flown 3 times or more with the ship ranks per hour by the median of the player's runs
/// instead of <see cref="Times"/> (T13.6c, D127); false ranks every loop by the times. Set in the settings window only.</param>
/// <param name="MapLegendHeight">The share of the overlay's height the custom route's bar under the map takes at most, then
/// it scrolls (gate finding 7b, D129): <see cref="MinMapLegendHeight"/> to <see cref="MaxMapLegendHeight"/>. Set in the
/// settings window only.</param>
/// <param name="ShowPlanTab">The tab strip "Cargo | Plan" with the Plan tab (K13): missing or null = shown, false = hidden,
/// the overlay as in v0.7.0. Written only as false: v0.8.0 refuses an unknown key in a known section, so turning it on
/// removes the key. A running route keeps the tab shown (the overlay's <c>IsPlanTabShown</c>). Set in the settings window
/// only.</param>
/// <param name="PlanBlockStart">How the block "Plan" starts (K17, P1): missing or null = "auto" (the state kept in
/// <see cref="PlanBlock"/>, Start plan opens it, the first departure folds it), "open" or "closed" = so at the app start and
/// at Start plan, never folded at a departure; a click toggles it in every mode. Written only when not auto: v0.9.1 refuses
/// an unknown key in routes (like <see cref="ShowPlanTab"/>). Set in the settings window only.</param>
/// <param name="LoopsType">The loop list's type filter (K20, D135): missing or null = "all", else "ring", "direct", "system"
/// or "shuttle". Written only when not all: v0.9.2 refuses an unknown key in routes (like <see cref="PlanBlockStart"/>). Set
/// with the Type button in the Loops view.</param>
public sealed record RoutesSettings(
    string Tab = RoutesSettings.CargoTab,
    string Rank = RoutesSettings.AnyRank,
    string? Faction = null,
    string Hub = RoutesSettings.DefaultHub,
    RoutesTimes? Times = null,
    string LoopsSort = RoutesSettings.SortByHour,
    string PlanBlock = RoutesSettings.BlockOpen,
    bool UseMeasured = true,
    double MapLegendHeight = RoutesSettings.DefaultMapLegendHeight,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] bool? ShowPlanTab = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? PlanBlockStart = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? LoopsType = null)
{
    /// <summary>The word of every type (K20); read, never written (null instead).</summary>
    public const string TypeAll = "all";

    public const string TypeRing = "ring";

    public const string TypeDirect = "direct";

    public const string TypeSystem = "system";

    public const string TypeShuttle = "shuttle";

    /// <summary>The loops the list shows; null for every kind. A word out of the format is all (the load corrected it with a line).</summary>
    [JsonIgnore]
    public LoopKind? Type => LoopsType switch
    {
        TypeRing => LoopKind.LocalRing,
        TypeDirect => LoopKind.Direct,
        TypeSystem => LoopKind.SystemWide,
        TypeShuttle => LoopKind.Shuttle,
        _ => null,
    };

    /// <summary>The settings word of <paramref name="type"/>; null for every kind, so the key stays out of the file.</summary>
    public static string? Word(LoopKind? type) => type switch
    {
        LoopKind.LocalRing => TypeRing,
        LoopKind.Direct => TypeDirect,
        LoopKind.SystemWide => TypeSystem,
        LoopKind.Shuttle => TypeShuttle,
        _ => null,
    };

    /// <summary>The word of <see cref="PlanBlockMode.Auto"/>; read, never written (null instead).</summary>
    public const string BlockAuto = "auto";

    /// <summary>The block's mode; a word out of the format is auto (the load corrected it with a line).</summary>
    [JsonIgnore]
    public PlanBlockMode BlockMode => PlanBlockStart switch
    {
        BlockOpen => PlanBlockMode.Open,
        BlockClosed => PlanBlockMode.Closed,
        _ => PlanBlockMode.Auto,
    };

    public const double MinMapLegendHeight = 0.1;

    public const double MaxMapLegendHeight = 0.9;

    public const double DefaultMapLegendHeight = 0.5;

    public const string BlockOpen = "open";

    public const string BlockClosed = "closed";

    [JsonIgnore]
    public bool IsBlockOpen => PlanBlock != BlockClosed;

    public const string DefaultHub = "Everus Harbor";

    public const string SortByHour = "hour";

    public const string SortByLoop = "loop";

    public const string SortByLanding = "landing";

    public const string SortByCrate = "crate";

    public const string CargoTab = "cargo";

    public const string PlanTab = "plan";

    public const string AnyRank = "master";

    public static RoutesSettings Default { get; } = new();

    public RoutesTimes Times { get; init; } = Times ?? RoutesTimes.Default;

    [JsonIgnore]
    public bool IsPlanTab => Tab == PlanTab;

    /// <summary>The player wants the Plan tab (K13); the overlay shows it also while a route runs.</summary>
    [JsonIgnore]
    public bool IsPlanTabShown => ShowPlanTab != false;

    /// <summary>The sort as Core knows it; a word out of the format is the default (the load corrected it with a line).</summary>
    [JsonIgnore]
    public LoopSort Sort => LoopsSort switch
    {
        SortByLoop => LoopSort.PerLoop,
        SortByLanding => LoopSort.PerLanding,
        SortByCrate => LoopSort.PerCrate,
        _ => LoopSort.PerHour,
    };

    /// <summary>The settings word of <paramref name="sort"/>.</summary>
    public static string Word(LoopSort sort) => sort switch
    {
        LoopSort.PerLoop => SortByLoop,
        LoopSort.PerLanding => SortByLanding,
        LoopSort.PerCrate => SortByCrate,
        _ => SortByHour,
    };

    [JsonIgnore]
    public HaulRank MaxRank => EnumWords.TryParse<HaulRank>(Rank, out var rank) ? rank : HaulRank.Master;

    [JsonIgnore]
    public HaulFaction? PlayerFaction => Faction is not null && EnumWords.TryParse<HaulFaction>(Faction, out var faction) ? faction : null;
}

/// <summary>How the block "Plan" starts (K17, <see cref="RoutesSettings.PlanBlockStart"/>).</summary>
public enum PlanBlockMode
{
    /// <summary>The state kept; Start plan opens it, the first departure folds it (T13.6, gate 6b).</summary>
    Auto,

    /// <summary>Open at the app start and at Start plan, never folded at a departure.</summary>
    Open,

    /// <summary>Folded at the app start and at Start plan.</summary>
    Closed,
}

/// <summary>
/// The player's times for a loop's ~aUEC/h (T13.4, design §4.7), whole numbers in the units the settings window shows.
/// Optional; out of range = that time's default with a line (<see cref="SettingsStore.Load"/>).
/// </summary>
/// <param name="Station">Minutes per landing: docking, the elevator, the short jumps near it.</param>
/// <param name="Crate">Seconds per crate, loaded and unloaded.</param>
/// <param name="Jump">Minutes per long jump (over 10 Gm).</param>
/// <param name="Surface">Minutes per landing on a surface (K21a, D136): missing or null = <see cref="LoopTimes.DefaultSurfaceMinutes"/>,
/// Martin's measurement. Written only when not the default: v0.9.2 refuses an unknown key in routes (as
/// <see cref="RoutesSettings.LoopsType"/>); <see cref="WithSurface"/> keeps it so.</param>
public sealed record RoutesTimes(
    int Station = LoopTimes.DefaultStationMinutes,
    int Crate = LoopTimes.DefaultCrateSeconds,
    int Jump = LoopTimes.DefaultJumpMinutes,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] int? Surface = null)
{
    public const int MinStation = 1;

    public const int MaxStation = 60;

    public const int MinCrate = 5;

    public const int MaxCrate = 120;

    public const int MinJump = 1;

    public const int MaxJump = 30;

    public const int MinSurface = 1;

    public const int MaxSurface = 60;

    public static RoutesTimes Default { get; } = new();

    /// <summary>Minutes per landing on a surface: <see cref="Surface"/> or its default.</summary>
    [JsonIgnore]
    public int SurfaceMinutes => Surface ?? LoopTimes.DefaultSurfaceMinutes;

    /// <summary>The times as Core ranks with them.</summary>
    [JsonIgnore]
    public LoopTimes Loop => new(Station, Crate, Jump, SurfaceMinutes);

    /// <summary>These times with <paramref name="minutes"/> per surface landing; the default as null, so it isn't written.</summary>
    public RoutesTimes WithSurface(int minutes) => this with { Surface = minutes == LoopTimes.DefaultSurfaceMinutes ? null : minutes };
}

/// <summary>
/// The VR mode (T14.3a, D131): on or off and where the overlay hangs relative to the head at the recenter. Optional, no
/// schema bump (D105 addendum T14.0); a value out of its range is clamped with a line (<see cref="SettingsStore.Load"/>).
/// </summary>
/// <param name="Enabled">VR on at the start; the toggleVr hotkey writes the player's choice (T14.3b).</param>
/// <param name="YawDegrees">Degrees, <b>positive = right</b> of the view.</param>
/// <param name="PitchDegrees">Degrees, <b>positive = above</b> eye height on the arc, tilted towards the head (E1 of T14.3a, T14.3b).</param>
/// <param name="DistanceMeters">From the head.</param>
/// <param name="HeightMeters">Up from eye height.</param>
/// <param name="WidthMeters">The overlay's width in the headset; the height follows the window.</param>
/// <param name="Opacity">0.1 to 1.</param>
public sealed record VrSettings(
    bool Enabled = false,
    double YawDegrees = 28,
    double PitchDegrees = 1,
    double DistanceMeters = 1.45,
    double HeightMeters = 0.1,
    double WidthMeters = 0.6,
    double Opacity = 1.0)
{
    public const double MaxYawDegrees = 90;

    public const double MaxPitchDegrees = 60;

    public const double MinDistanceMeters = 0.3;

    public const double MaxDistanceMeters = 5;

    public const double MaxHeightMeters = 1;

    public const double MinWidthMeters = 0.1;

    public const double MaxWidthMeters = 3;

    public const double MinOpacity = 0.1;

    /// <summary>
    /// Martin's values at the Luma in the game gate (T14.5, D131 addendum): off, 28° right, 1° up, 1.45 m away, 0.1 m
    /// above eye height, 0.6 m wide, opaque. Before: the spike's 30 / 0 / 1.2 / 0 / 0.5 (S14.0).
    /// </summary>
    public static VrSettings Default { get; } = new();
}

/// <summary>The update check (D109). Optional, no schema bump (D31); the settings window's section comes with T11.2.</summary>
/// <param name="CheckOnStartup">
/// Ask GitHub once per start, after the overlay's first frame, whether a newer release is out. false = no request at all
/// (the update check's switch, like <c>downloadShipHolograms</c> for the holograms, D63).
/// </param>
/// <param name="SkippedVersion">
/// The release the player chose to skip ("0.9.1"): not offered again, a newer one is (E7). null = none. Not a version =
/// null with a line (<see cref="SettingsStore.Load"/>). Written as null, so a player editing the file sees the key.
/// </param>
public sealed record UpdateSettings(bool CheckOnStartup = true, string? SkippedVersion = null)
{
    public static UpdateSettings Default { get; } = new();
}

/// <summary>The ship view's zoom and the player's camera per ship (D76). Optional, no schema bump (D31).</summary>
/// <param name="MaxZoomPxPerCell">
/// How far the wheel zooms in, in pixels per cell (DIPs), <see cref="AppearanceRules.MinMaxZoom"/> to
/// <see cref="AppearanceRules.MaxMaxZoom"/>; checked by <see cref="AppearanceRules.Normalize(ShipViewSettings)"/>.
/// </param>
/// <param name="Cameras">
/// Catalog id → the view as the player left it on that ship (K1.2); only the recent ships and the current one
/// (<c>OverlayViewModel.Cameras</c>). Missing or null = none: every ship fits from its own default camera.
/// </param>
// IReadOnlyDictionary<string, T> reads and writes as a JSON object.
// Source: https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/supported-types
public sealed record ShipViewSettings(double MaxZoomPxPerCell = AppearanceRules.DefaultMaxZoom, IReadOnlyDictionary<string, ShipCamera>? Cameras = null)
{
    public static ShipViewSettings Default { get; } = new();

    // Edited by hand, an entry without a camera or an id names nothing: dropped at the file boundary (A6), like a gap in
    // recentShips. RespectNullableAnnotations doesn't reach dictionary values ("Limitations").
    // Source: https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/nullable-annotations
    // A framing from before the perspective view (D83) went with the migration to schema 3 (SettingsStore.Migrate).
    public IReadOnlyDictionary<string, ShipCamera>? Cameras { get; init; } =
        Cameras?.Where(c => !string.IsNullOrWhiteSpace(c.Key) && c.Value is not null).ToDictionary();
}

/// <summary>
/// The ship view as the player left it on one ship (D76, D83): the orientation, and distance and target once zoomed,
/// panned or turned. Written by the view, not by hand; read as the camera can be (the yaw wraps, the pitch and the
/// distance are clamped). Null values are not written.
/// </summary>
/// <param name="Yaw">Degrees, like <c>CameraOrientation.Yaw</c>.</param>
/// <param name="Pitch">Degrees, like <c>CameraOrientation.Pitch</c>.</param>
/// <param name="Distance">Cells from the camera to <paramref name="Target"/>; with it the placement, both or none (none = fit).</param>
/// <param name="Target">The point the camera looks at, in ship coordinates (cells): fixed to the ship, so cargo doesn't move it.</param>
public sealed record ShipCamera(
    double Yaw,
    double Pitch,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] double? Distance = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] CameraTarget? Target = null);

/// <summary>A point in ship coordinates, in cells (x bow, y port, z up); the camera's target (D83).</summary>
public sealed record CameraTarget(double X, double Y, double Z);

/// <summary>
/// The legend's layout (D33): top level, not in <c>appearance.legend</c>, because it is layout, not look, and the
/// settings window resets the look per section (D30). Optional, no schema bump (D31).
/// </summary>
/// <param name="Visible">false hides the stop lines only; warnings and notices stay where the legend is.</param>
/// <param name="Position">One of <see cref="LegendPosition.Names"/>; checked by <see cref="AppearanceRules"/>.</param>
/// <param name="MaxHeightShare">
/// The stop lines take at most this share of the overlay's height and scroll beyond it (K7, D80);
/// <see cref="AppearanceRules.MinLegendMaxHeightShare"/> to <see cref="AppearanceRules.MaxLegendMaxHeightShare"/>, missing (before K7)
/// = <see cref="AppearanceRules.DefaultLegendMaxHeightShare"/>. Warnings below the lines don't count and never scroll.
/// </param>
public sealed record LegendSettings(bool Visible = true, string Position = "bottom-left", double MaxHeightShare = AppearanceRules.DefaultLegendMaxHeightShare)
{
    public static LegendSettings Default { get; } = new();
}

/// <summary>
/// Global hotkeys as text, e.g. "Ctrl+Alt+L" (<see cref="Hotkeys.HotkeyParser"/>). No defaults but the scan's: a polled
/// hotkey's keys reach Star Citizen too, so the player picks them, knowing their own bindings (D17, D97). The scan is the
/// app's main way in and needs a key from the first start (D104). null and missing read the same, except for the scan.
/// </summary>
/// <param name="ToggleLock">Switches the manual lock, like the padlock.</param>
/// <param name="ToggleOverlay">Hides the overlay and shows it again.</param>
/// <param name="Replan">Lays out the cargo on board anew (D66).</param>
/// <param name="DiscardPlan">Empties the plan, so the next scan starts a new one (K2.3).</param>
/// <param name="Undo">Goes back one step (K2.4).</param>
/// <param name="Redo">Goes forward one undone step (K2.4).</param>
/// <param name="ResetView">Fits the ship view from the ship's default camera (K1.3).</param>
/// <param name="ScanContracts">
/// Reads the open contract (T10.3, D104). Missing = <see cref="DefaultScanKey"/>; null = off, the player cleared it. The
/// distinction holds on disk because nulls are written (no ignore condition in SettingsJsonContext or on this property).
/// After the actions of v0.8.0, so positional calls keep their meaning.
/// </param>
/// <param name="ToggleVr">Turns VR on and off and keeps the choice as <c>vr.enabled</c> (T14.3b).</param>
/// <param name="RecenterVr">Places the VR overlay relative to the head's yaw of now (T14.3b).</param>
/// <param name="PlaceVr">Held: the VR overlay hangs in front of the head; released: it stays there (T14.3b, K1).</param>
/// <param name="EditVr">Switches VR edit: the auto-lock gives way over the overlay in VR (K15, D132). Suggested F1, no default.</param>
/// <remarks>
/// The VR hotkeys are written only once set (T14.3b, like <see cref="AppSettings.Vr"/>): v0.8.0 and v0.9.0 refuse an
/// unknown key in a known section, so a <c>"toggleVr": null</c> (v0.8.0) or <c>"editVr": null</c> (v0.9.0) would cost
/// them the whole file. Clear removes them from the file.
/// </remarks>
public sealed record HotkeySettings(
    string? ToggleLock = null, string? ToggleOverlay = null, string? Replan = null, string? DiscardPlan = null,
    string? Undo = null, string? Redo = null, string? ResetView = null, string? ScanContracts = HotkeySettings.DefaultScanKey,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? ToggleVr = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? RecenterVr = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? PlaceVr = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? EditVr = null)
{
    /// <summary>F3: next to the game's own panel keys (F1 mobiGlas, F2 starmap) (S10.0).</summary>
    public const string DefaultScanKey = "F3";

    /// <summary>No hotkey but the scan's.</summary>
    public static HotkeySettings Default { get; } = new();
}
