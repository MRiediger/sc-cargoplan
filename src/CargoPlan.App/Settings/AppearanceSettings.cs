using System.Text.Json.Serialization;

namespace CargoPlan.App.Settings;

// The overlay's look in settings.json (schema 2, D31). Colours are "#AARRGGBB" text, so the model needs no WPF types:
// AppearanceRules checks them, ThemeResources turns them into brushes. Every value is optional in the file, and the
// defaults are the look the overlay had before it was configurable.
//
// Positional records with default parameters, not init properties with initializers: up to .NET 10 the source generator
// sets every init property, an omitted one to null or 0 (checked in a spike, T4.1). "Starting in .NET 11, a
// source-generated setter runs only when the JSON payload contains the property."
// Source: https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/immutability#init-only-properties
// A nested record can't be a default parameter value (not a constant), so those parameters are nullable and the
// property of the same name takes the section's default: a missing or null section means its defaults.

/// <summary>All sections; each has a <c>Default</c> for "Reset to defaults" per section (D30).</summary>
public sealed record AppearanceSettings(
    WindowAppearance? Window = null,
    HeaderAppearance? Header = null,
    LegendAppearance? Legend = null,
    CrateAppearance? Crates = null,
    ButtonAppearance? Buttons = null,
    PlanAppearance? Plan = null,
    MapAppearance? Map = null)
{
    public static AppearanceSettings Default { get; } = new();

    /// <summary>
    /// The placeholder lines' colours (K17), null while they are the defaults: v0.9.1 refuses an unknown key in appearance,
    /// so the file has the section only with colours of one's own. Set to the defaults, it is null too, so a look that
    /// differs from a preset only in having them written still equals it. Read <see cref="EffectivePlan"/>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public PlanAppearance? Plan { get; init => field = OwnOnly(value); } = OwnOnly(Plan);

    /// <summary>The placeholder lines' colours in force: the file's, or the defaults.</summary>
    [JsonIgnore]
    public PlanAppearance EffectivePlan => Plan ?? PlanAppearance.Default;

    /// <summary>The map's panel and the bar below the map (K19), null while they are the defaults, as <see cref="Plan"/>.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public MapAppearance? Map { get; init => field = OwnOnly(value); } = OwnOnly(Map);

    /// <summary>The map's panel colours in force: the file's, or the defaults.</summary>
    [JsonIgnore]
    public MapAppearance EffectiveMap => Map ?? MapAppearance.Default;

    public WindowAppearance Window { get; init; } = Window ?? WindowAppearance.Default;

    public HeaderAppearance Header { get; init; } = Header ?? HeaderAppearance.Default;

    public LegendAppearance Legend { get; init; } = Legend ?? LegendAppearance.Default;

    public CrateAppearance Crates { get; init; } = Crates ?? CrateAppearance.Default;

    public ButtonAppearance Buttons { get; init; } = Buttons ?? ButtonAppearance.Default;

    private static PlanAppearance? OwnOnly(PlanAppearance? plan) => plan == PlanAppearance.Default ? null : plan;

    private static MapAppearance? OwnOnly(MapAppearance? map) => map == MapAppearance.Default ? null : map;
}

/// <summary>The overlay's background and frame. "Transparency" is the alpha of <paramref name="Background"/>.</summary>
/// <param name="Background">At least alpha 1, or clicks pass through the overlay (<see cref="AppearanceRules"/>).</param>
/// <param name="BorderThickness">0 = no frame.</param>
public sealed record WindowAppearance(string Background = "#A0141414", string BorderColor = "#FFE6E6E6", double BorderThickness = 0)
{
    public static WindowAppearance Default { get; } = new();
}

/// <summary>Ship name, "All stops delivered." and the glyphs in the header, padlock included.</summary>
public sealed record HeaderAppearance(string Foreground = "#FFE6E6E6", HaloSettings? Halo = null)
{
    public static HeaderAppearance Default { get; } = new();

    public HaloSettings Halo { get; init; } = Halo ?? HaloSettings.Off;
}

/// <summary>Stop lines, hints, violations and notices.</summary>
/// <param name="FontSize">null = the Windows message font size, as before settings existed; a number overrides it.</param>
/// <param name="CheckBoxColor">
/// The frame of the legend's check boxes (D69, K4.1). The default grey is Martin's from B6's look gate (not the selection's
/// magenta): lighter than the grey of a ticked line's text, which has no box anyway, darker than the legend's text.
/// Alpha 0 is allowed, the box takes clicks anyway.
/// </param>
/// <param name="CheckMarkColor">What stands in the box: the tick for all selected, the bar for part of them.</param>
public sealed record LegendAppearance(
    string Foreground = "#FFE6E6E6",
    double? FontSize = null,
    HaloSettings? Halo = null,
    string CheckBoxColor = "#FFB0B0B0",
    string CheckMarkColor = "#FFB0B0B0")
{
    public static LegendAppearance Default { get; } = new();

    public HaloSettings Halo { get; init; } = Halo ?? HaloSettings.Off;
}

/// <summary>
/// Crates in the ship view. Their colours are the stop colours from one of the checked palettes (D29, K4.2), so their
/// alpha and the palette's name are set here, never a colour. The halo is the outline of the rack numbers (D28).
/// </summary>
/// <param name="FillAlpha">0–255; int, not byte, so 300 in the file is clamped instead of breaking it.</param>
/// <param name="EdgeAlpha">0–255, the edges of the crates.</param>
/// <param name="RackNumberFontSize">
/// Pixels, the same at every zoom; smaller only where the number would no longer fit its rack (D32). The default is the
/// size at zoom 1 in the default overlay before it was a setting.
/// </param>
/// <param name="StopPalette">One of <see cref="StopPaletteNames.Names"/>; the default is the palette of before.</param>
/// <param name="SelectionColor">The edge of a selected crate (D25, K4.4); the default magenta is in no stop colour.</param>
/// <param name="SelectionWidth">That edge's width in screen pixels.</param>
/// <param name="SelectionOutline">
/// A dark contour under the edge, so it reads on every stop colour (K4.2); its size is the contour's width on each side
/// of the edge. The default draws the edge as K4.2 did: 2.5 px over 4.5 px.
/// </param>
public sealed record CrateAppearance(
    int FillAlpha = 0xD0,
    int EdgeAlpha = 0xC0,
    string RackNumberColor = "#FFFFFFFF",
    double RackNumberFontSize = 27,
    HaloSettings? Halo = null,
    string StopPalette = "okabeIto",
    string SelectionColor = "#FFFF00FF",
    double SelectionWidth = 2.5,
    HaloSettings? SelectionOutline = null)
{
    public static CrateAppearance Default { get; } = new();

    public HaloSettings Halo { get; init; } = Halo ?? HaloSettings.On;

    public HaloSettings SelectionOutline { get; init; } = SelectionOutline ?? new HaloSettings(true, "#A0000000", 1);
}

/// <summary>
/// The glyph buttons (pencil, split, merge, padlock) and "Open editor". The border is the glyph buttons' only:
/// "Open editor" keeps its outline in the legend's text colour.
/// </summary>
/// <param name="Background">At least alpha 1, or clicks pass through the button.</param>
/// <param name="BorderThickness">0 = no frame.</param>
public sealed record ButtonAppearance(
    string Background = "#01000000",
    string BorderColor = "#FFE6E6E6",
    double BorderThickness = 0,
    double CornerRadius = 3,
    HaloSettings? Halo = null)
{
    public static ButtonAppearance Default { get; } = new();

    public HaloSettings Halo { get; init; } = Halo ?? HaloSettings.Off;
}

/// <summary>
/// The lines of the route's placeholders (K17, D133), in the station bar and the block "Plan": one colour per state. The
/// defaults are the look of before: open in the legend's grey at 60 %, filled in full; seen a pale green, at least ΔE 20 from
/// every stop colour, the notice amber, open and filled, also for deuteranopia and protanopia (RouteToneTests).
/// </summary>
/// <param name="OpenForeground">No offer of its template scanned yet.</param>
/// <param name="SeenForeground">An offer scanned at the terminal (routes.json seenBy), not accepted yet.</param>
/// <param name="FilledForeground">Its contract accepted and in the cargo.</param>
public sealed record PlanAppearance(
    string OpenForeground = "#99E6E6E6",
    string SeenForeground = "#FFD0F8C0",
    string FilledForeground = "#FFE6E6E6")
{
    public static PlanAppearance Default { get; } = new();
}

/// <summary>
/// The map's panel (the missions of a clicked edge, top right in the map) and the bar below the map (K19, F18). The panel is
/// opaque over the map, so it has a background of its own; the bar stays on the window's background like the legend and
/// takes only the text colour. The defaults are the window's colours at the panel's alpha of before; the text reads at
/// WCAG 7:1 or better on the background (SettingsStoreTests).
/// </summary>
/// <param name="PanelBackground">The panel only.</param>
/// <param name="PanelForeground">The text of the panel and of the bar below the map, and the panel's frame.</param>
/// <param name="RestOpacity">
/// The map's lines at rest, no focus, route, draft or pointer (K19c.1b): a share, 0.1–1, the settings window's "Lines at rest".
/// </param>
/// <param name="DimOpacity">The lines a focus, route, draft or the pointer leaves out: "Lines dimmed", 0.1–1.</param>
public sealed record MapAppearance(
    string PanelBackground = "#F0141414",
    string PanelForeground = "#FFE6E6E6",
    double RestOpacity = MapAppearance.GateOpacity,
    double DimOpacity = MapAppearance.GateOpacity)
{
    // K19c.1b lock gate (Martin, 9 Dec 2026, over the game from two metres): 20 % the lowest readable for both sliders,
    // 40 % for both the default; the pointer and a focus still stand out by 100 % and their strength.
    private const double GateOpacity = 0.4;

    public static MapAppearance Default { get; } = new();
}

/// <summary>
/// A soft outline around text and glyphs (D28). Enabled is its own switch, so turning it off keeps colour and size.
/// Missing keys inside a halo take these defaults, not the section's: a crates halo written as <c>{ "size": 5 }</c> is off.
/// </summary>
/// <param name="Size">Blur radius in pixels for text, outline width for rack numbers.</param>
public sealed record HaloSettings(bool Enabled = false, string Color = "#E0141414", double Size = 3)
{
    public static HaloSettings Off { get; } = new();

    public static HaloSettings On { get; } = new(Enabled: true);
}
