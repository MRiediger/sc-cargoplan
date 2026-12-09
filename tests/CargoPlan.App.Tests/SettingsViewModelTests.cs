using CargoPlan.App.Settings;
using CargoPlan.App.ViewModels;

namespace CargoPlan.App.Tests;

public sealed class SettingsViewModelTests : IDisposable
{
    private const double WindowsFontSize = 11;

    private readonly string _folder = Path.Combine(Path.GetTempPath(), "CargoPlan.Tests", Guid.NewGuid().ToString("N"));
    private readonly List<(AppearanceSettings Appearance, LegendSettings Legend)> _applied = [];
    private readonly List<ToolWindowTheme> _themes = [];
    private readonly List<ShipOutlineMode> _outlines = [];
    private readonly List<bool> _downloads = [];
    private readonly List<double> _opacities = [];
    private readonly List<(string Hull, string Edge)> _colours = [];
    private readonly List<double> _maxZooms = [];
    private readonly List<string?> _lookNotices = [];

    public void Dispose()
    {
        if (Directory.Exists(_folder))
        {
            Directory.Delete(_folder, recursive: true);
        }
    }

    private string LookPath(string name)
    {
        Directory.CreateDirectory(_folder);
        return Path.Combine(_folder, name);
    }

    private SettingsViewModel Create(
        AppearanceSettings? appearance = null,
        LegendSettings? legend = null,
        double windowsFontSize = WindowsFontSize,
        ToolWindowTheme toolWindowTheme = ToolWindowTheme.System,
        ShipOutlineMode shipOutline = ShipOutlineMode.Outline,
        bool downloadShipHolograms = true,
        double holoOpacity = 0.4,
        string holoHullColor = "#FF9CB0C0",
        string holoEdgeColor = "#FFE6E6E6",
        double maxZoom = 160,
        string? hologramsUnavailable = null) =>
        new(
            appearance ?? AppearanceSettings.Default,
            legend ?? LegendSettings.Default,
            windowsFontSize,
            (a, l) => _applied.Add((a, l)),
            toolWindowTheme,
            _themes.Add,
            shipOutline,
            _outlines.Add,
            downloadShipHolograms,
            _downloads.Add,
            holoOpacity,
            _opacities.Add,
            holoHullColor,
            holoEdgeColor,
            (hull, edge) => _colours.Add((hull, edge)),
            maxZoom,
            _maxZooms.Add,
            _lookNotices.Add)
        {
            HologramsUnavailable = hologramsUnavailable,
        };

    private (AppearanceSettings Appearance, LegendSettings Legend) Last => _applied[^1];

    /// <summary>A look with every value of the window and legend sections off its default, the other sections too.</summary>
    private static readonly AppearanceSettings Changed = new(
        new WindowAppearance("#40102030", "#FF00FF00", 2),
        new HeaderAppearance("#FF123456", HaloSettings.On),
        new LegendAppearance("#FFABCDEF", 14, new HaloSettings(true, "#80FFFFFF", 5), "#80FF0000", "#FF00FF00"),
        new CrateAppearance(FillAlpha: 100, StopPalette: "tolBright"),
        new ButtonAppearance(CornerRadius: 0));

    [Fact]
    public void Opening_applies_nothing()
    {
        Create();

        _applied.Should().BeEmpty();
    }

    [Fact]
    public void A_value_change_applies_once_with_only_that_value_changed()
    {
        var viewModel = Create(Changed);

        viewModel.WindowBorderThickness = 5;

        _applied.Should().ContainSingle();
        Last.Appearance.Should().Be(Changed with { Window = Changed.Window with { BorderThickness = 5 } });
        Last.Legend.Should().Be(LegendSettings.Default);
    }

    [Fact]
    public void Fields_start_with_the_current_look()
    {
        var viewModel = Create(Changed);

        viewModel.WindowBackground.Hex.Should().Be("#102030");
        viewModel.WindowBackground.Alpha.Should().Be(0x40);
        viewModel.WindowBorderColor.Value.Should().Be("#FF00FF00");
        viewModel.WindowBorderThickness.Should().Be(2);
        viewModel.LegendForeground.Value.Should().Be("#FFABCDEF");
        viewModel.UseWindowsFontSize.Should().BeFalse();
        viewModel.LegendFontSize.Should().Be(14);
        viewModel.LegendHalo.Value.Should().Be(new HaloSettings(true, "#80FFFFFF", 5));
        viewModel.LegendCheckBox.Value.Should().Be("#80FF0000");
        viewModel.LegendCheckMark.Value.Should().Be("#FF00FF00");
    }

    [Fact]
    public void Check_box_and_check_mark_apply_apart()
    {
        // K4.1, D69: the box's frame and the mark inside it (tick and bar) are two colours, each with its own alpha.
        var viewModel = Create();

        viewModel.LegendCheckMark.Hex = "#FF0000";
        viewModel.LegendCheckBox.Alpha = 0x40;

        _applied.Should().HaveCount(2);
        Last.Appearance.Legend.Should().Be(LegendAppearance.Default with { CheckBoxColor = "#40B0B0B0", CheckMarkColor = "#FFFF0000" });
        viewModel.LegendCheckBox.MinAlpha.Should().Be(0);
        viewModel.LegendCheckMark.MinAlpha.Should().Be(0);
    }

    [Fact]
    public void Hex_and_alpha_make_the_colour()
    {
        var viewModel = Create();

        viewModel.WindowBackground.Hex = "#FF0000";
        viewModel.WindowBackground.Alpha = 0xA0;

        Last.Appearance.Window.Background.Should().Be("#A0FF0000");
    }

    [Fact]
    public void Alpha_keeps_the_hex_colour()
    {
        var viewModel = Create();

        viewModel.WindowBackground.Alpha = 0x20;

        Last.Appearance.Window.Background.Should().Be("#20141414");
    }

    [Theory]
    [InlineData("ff0000")]
    [InlineData("#ff0000")]
    [InlineData("#FF0000")]
    public void Hex_takes_any_case_with_or_without_hash(string hex)
    {
        var viewModel = Create();

        viewModel.WindowBorderColor.Hex = hex;

        viewModel.WindowBorderColor.IsValid.Should().BeTrue();
        Last.Appearance.Window.BorderColor.Should().Be("#FFFF0000");
    }

    [Theory]
    [InlineData("#12345")]
    [InlineData("red")]
    [InlineData("#80FF0000")]
    [InlineData("")]
    [InlineData("#GG0000")]
    public void Invalid_hex_is_marked_and_applies_nothing(string hex)
    {
        var viewModel = Create();

        viewModel.WindowBorderColor.Hex = hex;
        viewModel.WindowBorderColor.Alpha = 0x80;

        viewModel.WindowBorderColor.IsValid.Should().BeFalse();
        _applied.Should().BeEmpty();
    }

    [Fact]
    public void Fixing_an_invalid_hex_applies_again()
    {
        var viewModel = Create();
        viewModel.WindowBorderColor.Hex = "#12";

        viewModel.WindowBorderColor.Hex = "#123456";

        viewModel.WindowBorderColor.IsValid.Should().BeTrue();
        Last.Appearance.Window.BorderColor.Should().Be("#FF123456");
    }

    [Fact]
    public void Other_values_apply_with_the_last_valid_colour_while_a_hex_is_invalid()
    {
        var viewModel = Create();
        viewModel.WindowBorderColor.Hex = "nope";

        viewModel.WindowBorderThickness = 3;

        Last.Appearance.Window.Should().Be(WindowAppearance.Default with { BorderThickness = 3 });
    }

    [Fact]
    public void Clickable_backgrounds_keep_alpha_one()
    {
        var viewModel = Create();

        viewModel.WindowBackground.MinAlpha.Should().Be(AppearanceRules.MinClickableAlpha);
        viewModel.WindowBorderColor.MinAlpha.Should().Be(0);
        viewModel.LegendForeground.MinAlpha.Should().Be(0);
    }

    [Fact]
    public void Windows_text_size_means_no_font_size()
    {
        var viewModel = Create(Changed);

        viewModel.UseWindowsFontSize = true;

        Last.Appearance.Legend.FontSize.Should().BeNull();
        viewModel.LegendFontSize.Should().Be(WindowsFontSize);
    }

    [Fact]
    public void Default_legend_shows_the_windows_size_on_the_slider()
    {
        var viewModel = Create();

        viewModel.UseWindowsFontSize.Should().BeTrue();
        viewModel.LegendFontSize.Should().Be(WindowsFontSize);
    }

    [Theory]
    [InlineData(11, 11)]
    [InlineData(7, AppearanceRules.MinFontSize)]
    [InlineData(40, AppearanceRules.MaxFontSize)]
    public void Unticking_windows_text_size_starts_at_the_windows_size_in_range(double windows, double expected)
    {
        var viewModel = Create(windowsFontSize: windows);

        viewModel.UseWindowsFontSize = false;

        Last.Appearance.Legend.FontSize.Should().Be(expected);
    }

    [Fact]
    public void Slider_sets_the_font_size()
    {
        var viewModel = Create();
        viewModel.UseWindowsFontSize = false;

        viewModel.LegendFontSize = 18;

        Last.Appearance.Legend.FontSize.Should().Be(18);
    }

    [Fact]
    public void Turning_a_halo_off_keeps_colour_and_size()
    {
        var viewModel = Create(Changed);

        viewModel.LegendHalo.Enabled = false;

        Last.Appearance.Legend.Halo.Should().Be(new HaloSettings(false, "#80FFFFFF", 5));
    }

    [Fact]
    public void Halo_colour_and_size_apply()
    {
        var viewModel = Create();

        viewModel.LegendHalo.Colour.Hex = "#FFFFFF";
        viewModel.LegendHalo.Size = 7;

        Last.Appearance.Legend.Halo.Should().Be(HaloSettings.Off with { Color = "#E0FFFFFF", Size = 7 });
    }

    [Fact]
    public void Legend_layout_applies_with_the_look_unchanged()
    {
        var viewModel = Create(Changed);

        viewModel.IsLegendVisible = false;
        viewModel.LegendPosition = "top-right";

        Last.Legend.Should().Be(new LegendSettings(false, "top-right"));
        Last.Appearance.Should().Be(Changed);
    }

    [Fact]
    public void The_height_share_slider_works_in_percent_and_applies_with_the_layout()
    {
        // K7: the file holds the share, the slider percent, like the hologram's opacity.
        var viewModel = Create(Changed, new LegendSettings(false, "top-right", 0.65));
        viewModel.LegendMaxHeightSharePercent.Should().Be(65);
        viewModel.LegendMaxHeightShareText.Should().Be("65 %");

        viewModel.LegendMaxHeightSharePercent = 30;

        _applied.Should().ContainSingle();
        Last.Legend.Should().Be(new LegendSettings(false, "top-right", 0.3));
        Last.Appearance.Should().Be(Changed);
        viewModel.Look.Legend.MaxHeightShare.Should().Be(0.3);
    }

    [Fact]
    public void The_height_share_slider_spans_the_checked_range()
    {
        SettingsViewModel.MinLegendMaxHeightSharePercent.Should().Be(20);
        SettingsViewModel.MaxLegendMaxHeightSharePercent.Should().Be(80);
    }

    [Fact]
    public void Positions_are_the_six_names()
    {
        Create().LegendPositions.Should().Equal(LegendPosition.Names);
    }

    [Fact]
    public void Reset_window_resets_only_the_window_once()
    {
        var viewModel = Create(Changed, new LegendSettings(false, "top-center"));

        viewModel.ResetWindowCommand.Execute(null);

        _applied.Should().ContainSingle();
        Last.Appearance.Should().Be(Changed with { Window = WindowAppearance.Default });
        Last.Legend.Should().Be(new LegendSettings(false, "top-center"));
        viewModel.WindowBackground.Value.Should().Be(WindowAppearance.Default.Background);
        viewModel.WindowBorderThickness.Should().Be(WindowAppearance.Default.BorderThickness);
    }

    [Fact]
    public void Reset_legend_resets_its_look_but_not_its_position()
    {
        var viewModel = Create(Changed, new LegendSettings(false, "top-center", 0.3));

        viewModel.ResetLegendCommand.Execute(null);

        _applied.Should().ContainSingle();
        Last.Appearance.Should().Be(Changed with { Legend = LegendAppearance.Default });
        Last.Legend.Should().Be(new LegendSettings(false, "top-center", 0.3));
        viewModel.UseWindowsFontSize.Should().BeTrue();
        viewModel.LegendHalo.Enabled.Should().BeFalse();
        viewModel.LegendCheckBox.Value.Should().Be("#FFB0B0B0");
        viewModel.LegendCheckMark.Value.Should().Be("#FFB0B0B0");
    }

    [Fact]
    public void Reset_legend_layout_resets_only_the_layout()
    {
        var viewModel = Create(Changed, new LegendSettings(false, "top-center", 0.3));

        viewModel.ResetLegendLayoutCommand.Execute(null);

        _applied.Should().ContainSingle();
        Last.Appearance.Should().Be(Changed);
        Last.Legend.Should().Be(LegendSettings.Default);
        viewModel.IsLegendVisible.Should().BeTrue();
        viewModel.LegendPosition.Should().Be("bottom-left");
        viewModel.LegendMaxHeightSharePercent.Should().Be(50);
    }

    [Fact]
    public void Reset_heals_an_invalid_hex()
    {
        var viewModel = Create();
        viewModel.WindowBorderColor.Hex = "nope";

        viewModel.ResetWindowCommand.Execute(null);

        viewModel.WindowBorderColor.IsValid.Should().BeTrue();
        viewModel.WindowBorderColor.Hex.Should().Be("#E6E6E6");
    }

    // Crates, header, buttons (T4.2b)

    [Fact]
    public void Fields_of_crates_header_and_buttons_start_with_the_current_look()
    {
        var appearance = Changed with
        {
            Crates = new CrateAppearance(100, 50, "#FF00FFFF", 30, HaloSettings.Off, "tolMuted", "#C000FF00", 4, new HaloSettings(false, "#FFFFFFFF", 2)),
            Buttons = new ButtonAppearance("#20FFFFFF", "#FF0000FF", 2, 5, HaloSettings.On),
        };

        var viewModel = Create(appearance);

        viewModel.StopPalette.Should().Be(StopPaletteName.TolMuted);
        viewModel.CratesSelectionColor.Value.Should().Be("#C000FF00");
        viewModel.CratesSelectionWidth.Should().Be(4);
        viewModel.CratesSelectionOutline.Value.Should().Be(new HaloSettings(false, "#FFFFFFFF", 2));
        viewModel.CratesFillAlpha.Should().Be(100);
        viewModel.CratesEdgeAlpha.Should().Be(50);
        viewModel.CratesRackNumberColor.Value.Should().Be("#FF00FFFF");
        viewModel.CratesRackNumberFontSize.Should().Be(30);
        viewModel.CratesHalo.Enabled.Should().BeFalse();
        viewModel.HeaderForeground.Value.Should().Be("#FF123456");
        viewModel.HeaderHalo.Enabled.Should().BeTrue();
        viewModel.ButtonsBackground.Value.Should().Be("#20FFFFFF");
        viewModel.ButtonsBorderColor.Value.Should().Be("#FF0000FF");
        viewModel.ButtonsBorderThickness.Should().Be(2);
        viewModel.ButtonsCornerRadius.Should().Be(5);
        viewModel.ButtonsHalo.Enabled.Should().BeTrue();
    }

    [Fact]
    public void Crate_values_apply_once_with_only_that_value_changed()
    {
        var viewModel = Create(Changed);

        viewModel.CratesEdgeAlpha = 10;

        _applied.Should().ContainSingle();
        Last.Appearance.Should().Be(Changed with { Crates = Changed.Crates with { EdgeAlpha = 10 } });
    }

    [Fact]
    public void Every_crate_value_applies()
    {
        var viewModel = Create();

        viewModel.CratesFillAlpha = 64;
        viewModel.CratesRackNumberColor.Hex = "#FFFF00";
        viewModel.CratesRackNumberFontSize = 40;
        viewModel.CratesHalo.Enabled = false;

        Last.Appearance.Crates.Should().Be(new CrateAppearance(64, 0xC0, "#FFFFFF00", 40, HaloSettings.On with { Enabled = false }));
    }

    [Fact]
    public void Header_values_apply()
    {
        var viewModel = Create();

        viewModel.HeaderForeground.Hex = "#00FF00";
        viewModel.HeaderHalo.Enabled = true;

        Last.Appearance.Header.Should().Be(new HeaderAppearance("#FF00FF00", HaloSettings.On));
    }

    [Fact]
    public void Every_button_value_applies()
    {
        var viewModel = Create();

        viewModel.ButtonsBackground.Alpha = 0x80;
        viewModel.ButtonsBorderColor.Hex = "#FF0000";
        viewModel.ButtonsBorderThickness = 1;
        viewModel.ButtonsCornerRadius = 0;
        viewModel.ButtonsHalo.Size = 6;

        Last.Appearance.Buttons.Should().Be(new ButtonAppearance("#80000000", "#FFFF0000", 1, 0, HaloSettings.Off with { Size = 6 }));
    }

    [Fact]
    public void Button_background_keeps_alpha_one()
    {
        Create().ButtonsBackground.MinAlpha.Should().Be(AppearanceRules.MinClickableAlpha);
    }

    [Fact]
    public void Reset_crates_resets_only_the_crates_once()
    {
        var viewModel = Create(Changed, new LegendSettings(false, "top-center"));

        viewModel.ResetCratesCommand.Execute(null);

        _applied.Should().ContainSingle();
        Last.Appearance.Should().Be(Changed with { Crates = CrateAppearance.Default });
        Last.Legend.Should().Be(new LegendSettings(false, "top-center"));
        viewModel.CratesFillAlpha.Should().Be(CrateAppearance.Default.FillAlpha);
        viewModel.CratesHalo.Enabled.Should().BeTrue();
        viewModel.StopPalette.Should().Be(StopPaletteName.OkabeIto);
        viewModel.CratesSelectionWidth.Should().Be(2.5);
    }

    [Fact]
    public void The_selection_edge_applies_colour_width_and_contour()
    {
        // K4.4: Martin at K4.2's look gate.
        var viewModel = Create();

        viewModel.CratesSelectionColor.Hex = "#00FF00";
        viewModel.CratesSelectionWidth = 5;
        viewModel.CratesSelectionOutline.Size = 3;

        Last.Appearance.Crates.Should().Be(CrateAppearance.Default with
        {
            SelectionColor = "#FF00FF00",
            SelectionWidth = 5,
            SelectionOutline = CrateAppearance.Default.SelectionOutline with { Size = 3 },
        });
        viewModel.CratesSelectionColor.MinAlpha.Should().Be(0);
        viewModel.CratesSelectionOutline.Label.Should().Be(SettingsViewModel.SelectionOutlineLabel);
    }

    [Fact]
    public void A_stop_palette_applies_once_with_only_the_palette_changed()
    {
        var viewModel = Create();

        viewModel.StopPalette = StopPaletteName.TolMuted;

        _applied.Should().ContainSingle();
        Last.Appearance.Should().Be(AppearanceSettings.Default with { Crates = CrateAppearance.Default with { StopPalette = "tolMuted" } });
    }

    [Fact]
    public void The_stop_palettes_name_their_colour_count()
    {
        SettingsViewModel.StopPaletteChoices.Select(c => (c.Value, c.Text)).Should().Equal(
            (StopPaletteName.OkabeIto, "Okabe-Ito · 8 colors"),
            (StopPaletteName.TolBright, "Tol Bright · 6 colors"),
            (StopPaletteName.TolMuted, "Tol Muted · 7 colors"));
    }

    [Fact]
    public void Reset_header_resets_only_the_header_once()
    {
        var viewModel = Create(Changed);

        viewModel.ResetHeaderCommand.Execute(null);

        _applied.Should().ContainSingle();
        Last.Appearance.Should().Be(Changed with { Header = HeaderAppearance.Default });
        viewModel.HeaderForeground.Value.Should().Be(HeaderAppearance.Default.Foreground);
    }

    [Fact]
    public void Reset_buttons_resets_only_the_buttons_once()
    {
        var viewModel = Create(Changed);

        viewModel.ResetButtonsCommand.Execute(null);

        _applied.Should().ContainSingle();
        Last.Appearance.Should().Be(Changed with { Buttons = ButtonAppearance.Default });
        viewModel.ButtonsCornerRadius.Should().Be(ButtonAppearance.Default.CornerRadius);
    }

    [Fact]
    public void A_plan_colour_changed_in_the_window_applies_at_once_and_the_look_turns_custom()
    {
        // K17: the placeholder lines' colours per state, in the Plan tab section, part of the look.
        var viewModel = Create();
        viewModel.SelectedPreset.Text.Should().Be("Default");
        (viewModel.PlanOpenForeground.Value, viewModel.PlanSeenForeground.Value, viewModel.PlanFilledForeground.Value)
            .Should().Be(("#99E6E6E6", "#FFD0F8C0", "#FFE6E6E6"));

        viewModel.PlanSeenForeground.Hex = "#A0A0FF";

        Last.Appearance.EffectivePlan.Should().Be(PlanAppearance.Default with { SeenForeground = "#FFA0A0FF" });
        viewModel.SelectedPreset.Text.Should().Be("Custom");
    }

    [Fact]
    public void Reset_plan_resets_only_the_plan_colours_once()
    {
        // K17: the Plan tab section's Reset to defaults takes its three colours too (RoutesSettingsViewModel.Resetting).
        var viewModel = Create(Changed with { Plan = new PlanAppearance("#80FFFFFF", "#FFA0A0FF", "#FFFFFFFF") });

        viewModel.ResetPlan();

        _applied.Should().ContainSingle();
        Last.Appearance.Should().Be(Changed);
        viewModel.PlanSeenForeground.Value.Should().Be(PlanAppearance.Default.SeenForeground);
    }

    [Fact]
    public void A_map_colour_changed_in_the_window_applies_at_once_and_reset_plan_leaves_the_map()
    {
        // K19 (F18): the map panel's two colours, part of the look; since K19c.1b in the Map section, so the Plan tab's reset
        // keeps them.
        var viewModel = Create();
        (viewModel.MapPanelBackground.Value, viewModel.MapPanelForeground.Value).Should().Be(("#F0141414", "#FFE6E6E6"));

        viewModel.MapPanelForeground.Hex = "#202020";

        Last.Appearance.EffectiveMap.Should().Be(MapAppearance.Default with { PanelForeground = "#FF202020" });
        viewModel.SelectedPreset.Text.Should().Be("Custom");

        var map = new MapAppearance("#FFF0F0F0", "#FF202020", 0.7, 0.15);
        viewModel = Create(Changed with { Plan = new PlanAppearance("#80FFFFFF", "#FFA0A0FF", "#FFFFFFFF"), Map = map });
        _applied.Clear();
        viewModel.ResetPlan();

        _applied.Should().ContainSingle();
        Last.Appearance.Should().Be(Changed with { Map = map });
    }

    [Fact]
    public void The_map_line_sliders_show_percent_apply_a_share_at_once_and_reset_map_takes_colours_and_sliders_in_one_change()
    {
        // K19c.1b: "Lines at rest" and "Lines dimmed", 10–100 % in steps of 5, the file a share (P3); the Map section's reset (D30).
        SettingsViewModel.MinMapLineOpacityPercent.Should().Be(10);
        SettingsViewModel.MaxMapLineOpacityPercent.Should().Be(100);
        var viewModel = Create();
        (viewModel.MapRestOpacityPercent, viewModel.MapDimOpacityPercent).Should().Be(
            ((int)Math.Round(MapAppearance.Default.RestOpacity * 100), (int)Math.Round(MapAppearance.Default.DimOpacity * 100)));

        viewModel.MapRestOpacityPercent = 70;
        viewModel.MapDimOpacityPercent = 15;

        Last.Appearance.EffectiveMap.Should().Be(MapAppearance.Default with { RestOpacity = 0.7, DimOpacity = 0.15 });
        (viewModel.MapRestOpacityText, viewModel.MapDimOpacityText).Should().Be(("70 %", "15 %"));
        viewModel.SelectedPreset.Text.Should().Be("Custom");

        viewModel = Create(Changed with { Map = new MapAppearance("#FFF0F0F0", "#FF202020", 0.55, 0.15) });
        viewModel.MapRestOpacityPercent.Should().Be(55);
        _applied.Clear();
        viewModel.ResetMapCommand.Execute(null);

        _applied.Should().ContainSingle();
        Last.Appearance.Should().Be(Changed);
        (viewModel.MapPanelBackground.Value, viewModel.MapRestOpacityPercent).Should().Be(
            (MapAppearance.Default.PanelBackground, (int)Math.Round(MapAppearance.Default.RestOpacity * 100)));
    }

    /// <summary>The crates' halo is the sharp outline of the rack numbers, its size a stroke width (D31): the window says so.</summary>
    [Fact]
    public void Each_halo_says_what_it_surrounds()
    {
        var viewModel = Create();

        viewModel.LegendHalo.Label.Should().Be("Halo around the text");
        viewModel.CratesHalo.Label.Should().Be("Outline around the rack numbers and the bow label");
        viewModel.HeaderHalo.Label.Should().Be("Halo around the ship name");
        viewModel.ButtonsHalo.Label.Should().Be("Halo around the glyphs");
    }

    [Theory]
    [InlineData(0, "0 %")]
    [InlineData(208, "82 %")]
    [InlineData(255, "100 %")]
    public void Crate_alphas_show_as_percent_like_the_colours(int alpha, string expected)
    {
        var viewModel = Create();

        viewModel.CratesFillAlpha = alpha;
        viewModel.CratesEdgeAlpha = alpha;

        viewModel.CratesFillPercent.Should().Be(expected);
        viewModel.CratesEdgePercent.Should().Be(expected);
        ColourField.Percent(alpha).Should().Be(expected);
    }

    /// <summary>
    /// The sliders take their limits from <see cref="AppearanceRules"/> (x:Static in the window): at every limit the result
    /// needs no correction, so the settings window never causes a notice.
    /// </summary>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Values_at_the_slider_limits_need_no_correction(bool atMinimum)
    {
        var viewModel = Create();
        viewModel.UseWindowsFontSize = false;

        ColourField[] colours =
        [
            viewModel.WindowBackground, viewModel.WindowBorderColor, viewModel.LegendForeground, viewModel.CratesRackNumberColor,
            viewModel.HeaderForeground, viewModel.ButtonsBackground, viewModel.ButtonsBorderColor,
        ];
        HaloEditor[] halos = [viewModel.LegendHalo, viewModel.CratesHalo, viewModel.HeaderHalo, viewModel.ButtonsHalo];
        foreach (var field in colours.Concat(halos.Select(h => h.Colour)))
        {
            field.Alpha = atMinimum ? field.MinAlpha : byte.MaxValue;
        }

        foreach (var halo in halos)
        {
            halo.Size = atMinimum ? AppearanceRules.MinHaloSize : AppearanceRules.MaxHaloSize;
        }

        viewModel.WindowBorderThickness = atMinimum ? 0 : AppearanceRules.MaxBorderThickness;
        viewModel.LegendFontSize = atMinimum ? AppearanceRules.MinFontSize : AppearanceRules.MaxFontSize;
        viewModel.CratesFillAlpha = atMinimum ? byte.MinValue : byte.MaxValue;
        viewModel.CratesEdgeAlpha = atMinimum ? byte.MinValue : byte.MaxValue;
        viewModel.CratesRackNumberFontSize = atMinimum ? AppearanceRules.MinRackNumberFontSize : AppearanceRules.MaxRackNumberFontSize;
        viewModel.ButtonsBorderThickness = atMinimum ? 0 : AppearanceRules.MaxBorderThickness;
        viewModel.ButtonsCornerRadius = atMinimum ? 0 : AppearanceRules.MaxCornerRadius;

        AppearanceRules.Normalize(Last.Appearance).Problems.Should().BeEmpty();
        AppearanceRules.Normalize(Last.Legend).Problems.Should().BeEmpty();
    }

    // Tool windows (T4.7b): not part of the look, so it has its own callback and no reset.

    [Fact]
    public void The_tool_window_theme_starts_as_given_and_opening_changes_nothing()
    {
        var viewModel = Create(toolWindowTheme: ToolWindowTheme.Dark);

        viewModel.ToolWindowTheme.Should().Be(ToolWindowTheme.Dark);
        _themes.Should().BeEmpty();
    }

    [Fact]
    public void Choosing_a_tool_window_theme_calls_its_callback_not_apply()
    {
        var viewModel = Create();

        viewModel.ToolWindowTheme = ToolWindowTheme.Light;

        _themes.Should().Equal(ToolWindowTheme.Light);
        _applied.Should().BeEmpty();
    }

    [Fact]
    public void Choosing_the_same_tool_window_theme_again_calls_nothing()
    {
        var viewModel = Create(toolWindowTheme: ToolWindowTheme.Light);

        viewModel.ToolWindowTheme = ToolWindowTheme.Light;

        _themes.Should().BeEmpty();
    }

    [Fact]
    public void No_reset_touches_the_tool_window_theme()
    {
        var viewModel = Create(Changed, toolWindowTheme: ToolWindowTheme.Dark);

        viewModel.ResetWindowCommand.Execute(null);
        viewModel.ResetLegendCommand.Execute(null);
        viewModel.ResetLegendLayoutCommand.Execute(null);
        viewModel.ResetCratesCommand.Execute(null);
        viewModel.ResetHeaderCommand.Execute(null);
        viewModel.ResetButtonsCommand.Execute(null);

        viewModel.ToolWindowTheme.Should().Be(ToolWindowTheme.Dark);
        _themes.Should().BeEmpty();
    }

    [Fact]
    public void The_tool_window_choices_are_every_mode_in_the_file_order_with_player_words()
    {
        SettingsViewModel.ToolWindowThemeChoices.Select(c => ToolWindowThemes.ToName(c.Value)).Should().Equal(ToolWindowThemes.Names);
        SettingsViewModel.ToolWindowThemeChoices.Select(c => c.Text).Should().Equal("Follow Windows", "Light", "Dark");
    }

    [Fact]
    public void Choosing_a_ship_outline_mode_calls_its_callback_not_apply()
    {
        var viewModel = Create();

        viewModel.ShipOutline = ShipOutlineMode.None;

        _outlines.Should().Equal(ShipOutlineMode.None);
        _applied.Should().BeEmpty();
    }

    [Fact]
    public void The_constructor_loads_the_ship_outline_mode_without_calling_back()
    {
        var viewModel = Create(shipOutline: ShipOutlineMode.None);

        viewModel.ShipOutline.Should().Be(ShipOutlineMode.None);
        _outlines.Should().BeEmpty();
    }

    [Fact]
    public void Reset_of_the_ship_view_goes_back_to_the_outline_and_leaves_the_download_switch()
    {
        // The switch is consent to network access, not part of the view (T7.5a2, D63 addendum): a reset doesn't renew it.
        var viewModel = Create(shipOutline: ShipOutlineMode.None, downloadShipHolograms: false);

        viewModel.ResetShipViewCommand.Execute(null);

        viewModel.ShipOutline.Should().Be(ShipOutlineMode.Outline);
        viewModel.DownloadShipHolograms.Should().BeFalse();
        _outlines.Should().Equal(ShipOutlineMode.Outline);
        _downloads.Should().BeEmpty();
    }

    [Fact]
    public void The_download_switch_calls_its_callback_not_apply_and_loads_without_calling_back()
    {
        var viewModel = Create(downloadShipHolograms: false);
        viewModel.DownloadShipHolograms.Should().BeFalse();
        _downloads.Should().BeEmpty();

        viewModel.DownloadShipHolograms = true;

        _downloads.Should().Equal(true);
        _applied.Should().BeEmpty();
    }

    [Fact]
    public void The_opacity_slider_works_in_percent_and_calls_its_callback_with_the_share()
    {
        var viewModel = Create(holoOpacity: 0.65);
        viewModel.HoloOpacityPercent.Should().Be(65);
        viewModel.HoloOpacityText.Should().Be("65 %");
        _opacities.Should().BeEmpty();

        viewModel.HoloOpacityPercent = 30;

        _opacities.Should().Equal(0.3);
        _applied.Should().BeEmpty();
    }

    // Martin at the T8.5 acceptance: 1 % to 100 % in steps of 1 (the step is the slider's TickFrequency, SettingsWindowXamlTests).
    [Fact]
    public void The_opacity_slider_reaches_down_to_one_percent()
    {
        var viewModel = Create();

        SettingsViewModel.MinHoloOpacityPercent.Should().Be(1);
        viewModel.HoloOpacityPercent = 1;

        _opacities.Should().Equal(0.01);
    }

    [Fact]
    public void Reset_of_the_ship_view_sets_the_opacity_back_to_40_percent()
    {
        var viewModel = Create(holoOpacity: 0.8);

        viewModel.ResetShipViewCommand.Execute(null);

        viewModel.HoloOpacityPercent.Should().Be(40);
        _opacities.Should().Equal(0.4);
    }

    [Theory]
    [InlineData(ShipOutlineMode.Outline, false)]
    [InlineData(ShipOutlineMode.HoloHiddenline, true)]
    [InlineData(ShipOutlineMode.None, false)]
    public void The_opacity_slider_is_on_only_for_a_hologram_look(ShipOutlineMode mode, bool on)
    {
        var viewModel = Create(shipOutline: ShipOutlineMode.HoloFlat);

        viewModel.ShipOutline = mode;

        viewModel.IsHologramLook.Should().Be(on);
    }

    [Fact]
    public void The_hologram_colours_load_without_alpha_and_call_back_with_both()
    {
        var viewModel = Create(holoHullColor: "#FF336699");
        viewModel.HoloHullColour.HasAlpha.Should().BeFalse();
        viewModel.HoloEdgeColour.HasAlpha.Should().BeFalse();
        _colours.Should().BeEmpty();

        viewModel.HoloEdgeColour.Hex = "#FFCC00";

        _colours.Should().Equal(("#FF336699", "#FFFFCC00"));
        _applied.Should().BeEmpty();
    }

    [Fact]
    public void Reset_of_the_ship_view_sets_the_accepted_hologram_colours_once()
    {
        var viewModel = Create(holoHullColor: "#FF336699", holoEdgeColor: "#FFFFCC00");

        viewModel.ResetShipViewCommand.Execute(null);

        viewModel.HoloHullColour.Value.Should().Be("#FF9CB0C0");
        viewModel.HoloEdgeColour.Value.Should().Be("#FFE6E6E6");
        _colours.Should().Equal(("#FF9CB0C0", "#FFE6E6E6"));
    }

    [Fact]
    public void The_max_zoom_slider_loads_without_calling_back_and_calls_its_callback_not_apply()
    {
        // A setting of its own in the file (shipView, D76), like the hologram's opacity.
        var viewModel = Create(maxZoom: 120);
        viewModel.MaxZoom.Should().Be(120);
        viewModel.MaxZoomText.Should().Be("120 px");
        _maxZooms.Should().BeEmpty();

        viewModel.MaxZoom = 200;

        _maxZooms.Should().Equal(200);
        _applied.Should().BeEmpty();
    }

    [Fact]
    public void The_max_zoom_slider_has_the_file_s_range()
    {
        SettingsViewModel.MinMaxZoom.Should().Be(AppearanceRules.MinMaxZoom);
        SettingsViewModel.MaxMaxZoom.Should().Be(AppearanceRules.MaxMaxZoom);
    }

    [Fact]
    public void Reset_of_the_ship_view_sets_the_max_zoom_back_to_160()
    {
        var viewModel = Create(maxZoom: 80);

        viewModel.ResetShipViewCommand.Execute(null);

        viewModel.MaxZoom.Should().Be(160);
        _maxZooms.Should().Equal(160);
    }

    [Theory]
    [InlineData(ShipOutlineMode.Outline, false, false)]
    [InlineData(ShipOutlineMode.HoloShaded, true, false)]
    [InlineData(ShipOutlineMode.HoloFlat, true, false)]
    [InlineData(ShipOutlineMode.HoloHiddenline, false, true)]
    [InlineData(ShipOutlineMode.None, false, false)]
    public void Each_colour_row_is_on_for_the_looks_it_colours(ShipOutlineMode mode, bool hull, bool edges)
    {
        var viewModel = Create(shipOutline: ShipOutlineMode.HoloFlat);

        viewModel.ShipOutline = mode;

        viewModel.ColoursHull.Should().Be(hull);
        viewModel.ColoursEdges.Should().Be(edges);
    }

    [Fact]
    public void The_switch_says_what_it_sends_and_what_stays()
    {
        SettingsViewModel.DownloadShipHologramsHint.Should().Be(
            "Downloads one file per ship from github.com when you pick a ship. Nothing else is sent. Already downloaded holograms stay.");
    }

    // T12.4, R3: under the switch, which stays usable, the line says why no hologram comes; with holograms on offer it isn't there.
    [Fact]
    public void Without_holograms_on_offer_the_switch_says_why()
    {
        Create().HasHologramsUnavailable.Should().BeFalse();

        var notOffered = Create(hologramsUnavailable: "Holograms: not offered by ship data 2026.11.2");

        notOffered.HasHologramsUnavailable.Should().BeTrue();
        notOffered.HologramsUnavailable.Should().Be("Holograms: not offered by ship data 2026.11.2");
        notOffered.DownloadShipHolograms.Should().BeTrue();
    }

    [Fact]
    public void The_ship_outline_choices_are_every_mode_in_the_file_order_with_player_words()
    {
        SettingsViewModel.ShipOutlineChoices.Select(c => ShipOutlineModes.ToName(c.Value)).Should().Equal(ShipOutlineModes.Names);
        SettingsViewModel.ShipOutlineChoices.Select(c => c.Text).Should().Equal("Outline", "Hologram – shaded", "Hologram – flat", "Hologram – hidden line", "None");
    }

    // Look presets, export and import (K4.3, D77)

    private PresetChoice Preset(SettingsViewModel viewModel, string text) => viewModel.PresetChoices.Single(c => c.Text == text);

    private string WriteLook(string name, Look look)
    {
        var path = LookPath(name);
        using var file = File.Create(path);
        LookFile.Write(file, look);
        return path;
    }

    [Fact]
    public void The_preset_box_lists_the_presets_and_custom()
    {
        Create().PresetChoices.Select(c => c.Text).Should().Equal("Default", "High contrast", "Minimal", "Custom");
    }

    [Fact]
    public void The_window_opens_on_the_preset_the_look_is()
    {
        Create().SelectedPreset.Text.Should().Be("Default");
        Create(Changed).SelectedPreset.Text.Should().Be("Custom");
    }

    [Fact]
    public void The_look_is_what_the_window_shows()
    {
        var viewModel = Create(LookFileTests.Custom.Appearance, LookFileTests.Custom.Legend, toolWindowTheme: ToolWindowTheme.Dark,
            shipOutline: ShipOutlineMode.HoloFlat, holoOpacity: 0.55, holoHullColor: "#FF336699", holoEdgeColor: "#FFFFCC00", maxZoom: 120);

        viewModel.Look.Should().Be(LookFileTests.Custom);
    }

    [Fact]
    public void A_changed_value_shows_custom_and_changing_it_back_the_preset()
    {
        var viewModel = Create();

        viewModel.WindowBorderThickness = 5;
        viewModel.SelectedPreset.Text.Should().Be("Custom");

        viewModel.WindowBorderThickness = 0;
        viewModel.SelectedPreset.Text.Should().Be("Default");
    }

    [Fact]
    public void A_setting_outside_the_appearance_counts_too()
    {
        var viewModel = Create();

        viewModel.MaxZoom = 200;

        viewModel.SelectedPreset.Text.Should().Be("Custom");
    }

    [Fact]
    public void A_preset_applies_once_each_setting_only_if_it_changes_and_says_so()
    {
        var viewModel = Create();
        var preset = LookPresets.All.Single(p => p.Name == "High contrast").Look;

        viewModel.SelectedPreset = Preset(viewModel, "High contrast");

        _applied.Should().ContainSingle();
        Last.Should().Be((preset.Appearance, preset.Legend));
        _themes.Should().BeEmpty();
        _outlines.Should().BeEmpty();
        _opacities.Should().BeEmpty();
        _colours.Should().BeEmpty();
        _maxZooms.Should().BeEmpty();
        _downloads.Should().BeEmpty();
        viewModel.Look.Should().Be(preset);
        viewModel.SelectedPreset.Text.Should().Be("High contrast");
        _lookNotices[^1].Should().Be("Preset applied: High contrast.");
    }

    [Fact]
    public void A_preset_sets_every_setting_that_differs_but_never_the_download_switch()
    {
        var viewModel = Create(Changed, toolWindowTheme: ToolWindowTheme.Dark, shipOutline: ShipOutlineMode.HoloFlat, downloadShipHolograms: false,
            holoOpacity: 0.8, holoHullColor: "#FF336699", maxZoom: 80);

        viewModel.SelectedPreset = Preset(viewModel, "Default");

        _applied.Should().ContainSingle();
        Last.Should().Be((AppearanceSettings.Default, LegendSettings.Default));
        _themes.Should().Equal(ToolWindowTheme.System);
        _outlines.Should().Equal(ShipOutlineMode.Outline);
        _opacities.Should().Equal(0.4);
        _colours.Should().Equal((AppearanceRules.DefaultHoloHullColor, AppearanceRules.DefaultHoloEdgeColor));
        _maxZooms.Should().Equal(160);
        _downloads.Should().BeEmpty();
        viewModel.DownloadShipHolograms.Should().BeFalse();
    }

    [Fact]
    public void Choosing_custom_does_nothing()
    {
        var viewModel = Create(Changed);

        viewModel.SelectedPreset = Preset(viewModel, "Custom");

        _applied.Should().BeEmpty();
        _lookNotices.Should().BeEmpty();
    }

    [Fact]
    public void Import_applies_the_file_and_says_so()
    {
        var path = WriteLook("haul.cargoplan-look.json", LookFileTests.Custom);
        var viewModel = Create();

        viewModel.ImportLook(path);

        viewModel.Look.Should().Be(LookFileTests.Custom);
        _applied.Should().ContainSingle();
        _themes.Should().Equal(ToolWindowTheme.Dark);
        _lookNotices[^1].Should().Be("Look imported: haul.cargoplan-look.json");
        viewModel.SelectedPreset.Text.Should().Be("Custom");
    }

    [Fact]
    public void A_file_of_another_schema_changes_nothing_and_says_why()
    {
        var path = LookPath("new.cargoplan-look.json");
        File.WriteAllText(path, """{ "schemaVersion": 2, "appearance": {} }""");
        var viewModel = Create(Changed);

        viewModel.ImportLook(path);

        _applied.Should().BeEmpty();
        viewModel.SelectedPreset.Text.Should().Be("Custom");
        _lookNotices[^1].Should().Be("Look not imported: schemaVersion 2 is not supported (expected 1).");
    }

    [Fact]
    public void A_missing_file_is_a_notice_too()
    {
        var viewModel = Create();

        viewModel.ImportLook(LookPath("gone.cargoplan-look.json"));

        _applied.Should().BeEmpty();
        _lookNotices[^1].Should().StartWith("Look not imported: ");
    }

    [Fact]
    public void Import_names_what_it_corrected()
    {
        var path = LookPath("bad.cargoplan-look.json");
        File.WriteAllText(path, """{ "schemaVersion": 1, "appearance": { "window": { "background": "red" } } }""");
        var viewModel = Create();

        viewModel.ImportLook(path);

        _lookNotices[^1].Should().StartWith("Look imported: bad.cargoplan-look.json")
            .And.Contain("bad.cargoplan-look.json: appearance.window.background \"red\" is not a color");
    }

    [Fact]
    public void Export_then_import_gives_the_look_back()
    {
        var path = LookPath("mine.cargoplan-look.json");
        var source = Create(Changed, new LegendSettings(false, "top-center"), maxZoom: 90);
        source.ExportLook(path);
        _lookNotices[^1].Should().Be("Look exported: mine.cargoplan-look.json");

        var target = Create();
        target.ImportLook(path);

        target.Look.Should().Be(source.Look);
    }

    [Fact]
    public void An_own_change_clears_the_look_notice()
    {
        var viewModel = Create();
        viewModel.SelectedPreset = Preset(viewModel, "Minimal");

        viewModel.WindowBorderThickness = 3;

        _lookNotices[^1].Should().BeNull();
    }
}
