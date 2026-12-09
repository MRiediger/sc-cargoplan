using System.Reflection;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using CargoPlan.App.ViewModels;

namespace CargoPlan.App.Tests;

/// <summary>
/// The settings window's XAML read as XML, like <see cref="OverlayHeaderXamlTests"/>: the project has no window tests,
/// so what only fails when the window opens is checked in the markup.
/// </summary>
public partial class SettingsWindowXamlTests
{
    private const string ResourceName = "xaml/SettingsWindow.xaml";

    private static XElement Root()
    {
        using var stream = typeof(SettingsWindowXamlTests).Assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException($"Test resource '{ResourceName}' not found.");
        return XDocument.Load(stream).Root!;
    }

    [Fact]
    public void Every_static_slider_bound_is_a_double()
    {
        // x:Static hands its value over as it is, WPF doesn't convert it: an int on Slider.Minimum (a double) threw when
        // the window opened and closed the app (T7.4c-2, "10" is no valid value for Minimum).
        var root = Root();
        var namespaces = root.Attributes().Where(a => a.IsNamespaceDeclaration && a.Value.StartsWith("clr-namespace:", StringComparison.Ordinal))
            .ToDictionary(a => a.Name.LocalName, a => a.Value["clr-namespace:".Length..].Split(';')[0]);
        var bounds = root.Descendants().Where(e => e.Name.LocalName == "Slider")
            .SelectMany(s => new[] { s.Attribute("Minimum"), s.Attribute("Maximum") })
            .Select(a => a is null ? null : StaticReference().Match(a.Value))
            .Where(m => m is { Success: true })
            .ToList();

        bounds.Should().NotBeEmpty();
        foreach (var match in bounds)
        {
            var type = typeof(SettingsViewModel).Assembly.GetType($"{namespaces[match!.Groups["prefix"].Value]}.{match.Groups["type"].Value}")!;
            var member = type.GetMember(match.Groups["member"].Value, BindingFlags.Public | BindingFlags.Static).Single();
            var memberType = member switch { FieldInfo f => f.FieldType, PropertyInfo p => p.PropertyType, _ => null };
            memberType.Should().Be(typeof(double), because: $"{match.Value} sets a slider bound");
        }
    }

    [Fact]
    public void Preset_export_and_import_stand_on_top_outside_the_scroll()
    {
        // K4.3: always in reach, like the version footer below; the sections scroll between them.
        var root = Root();
        var box = root.Descendants().Single(e => e.Name.LocalName == "ComboBox" && (string?)e.Attribute("ItemsSource") == "{Binding PresetChoices, Mode=OneTime}");
        var row = box.Ancestors().First(a => a.Attribute(XName.Get("DockPanel.Dock")) is not null);

        box.Attribute("SelectedItem")!.Value.Should().Be("{Binding SelectedPreset}");
        row.Attribute(XName.Get("DockPanel.Dock"))!.Value.Should().Be("Top");
        box.Ancestors().Should().NotContain(a => a.Name.LocalName == "ScrollViewer");
        // Both docked right, so the markup's order is the reverse of the screen's: only which buttons, not in what order.
        row.Descendants().Where(e => e.Name.LocalName == "Button").Select(b => ((string?)b.Attribute("Content"), (string?)b.Attribute("Click")))
            .Should().BeEquivalentTo([("Export…", "OnExportLook"), ("Import…", "OnImportLook")]);
    }

    [Fact]
    public void The_header_color_names_every_glyph()
    {
        // T7.5a2: re-plan, undo, redo and reset view came after the list was written.
        var row = Root().Descendants().Single(e => ((string?)e.Attribute("ToolTip"))?.StartsWith("Ship name and the glyphs", StringComparison.Ordinal) == true);

        row.Attribute("ToolTip")!.Value.Should().Be(
            "Ship name and the glyphs: split, merge, re-plan, pencil, undo, redo, reset view, gear, exit, padlock. Made invisible, the gear still shows its tooltip.");
    }

    [Fact]
    public void The_ship_view_reset_says_that_the_download_switch_stays()
    {
        var button = Root().Descendants()
            .Single(e => e.Name.LocalName == "Button" && (string?)e.Attribute("Command") == "{Binding ResetShipViewCommand, Mode=OneTime}");

        button.Attribute("ToolTip")!.Value.Should().Be("Reset the view settings to defaults. Download ship holograms stays as it is.");
    }

    // D83: pixels per cell hold only in the plane the view turns around, and the outline lies on the floor (T8.5).
    [Theory]
    [InlineData("Max zoom per cell",
        "How far the wheel zooms in: the size of one cell (1 SCU) in pixels at the middle of the view; nearer cells look larger. A large ship zooms in as far as a small one")]
    [InlineData("Backdrop", "The ship's outline on its floor or its hologram around the racks shows where the bow is")]
    public void The_ship_view_rows_say_what_the_perspective_view_does(string label, string toolTip)
    {
        var row = Root().Descendants()
            .Single(e => e.Name.LocalName == "TextBlock" && (string?)e.Attribute("Text") == label).Parent!;

        row.Attribute("ToolTip")!.Value.Should().Be(toolTip);
    }

    [Fact]
    public void The_hologram_opacity_moves_in_steps_of_one_percent()
    {
        var slider = Root().Descendants()
            .Single(e => e.Name.LocalName == "Slider" && (string?)e.Attribute("Value") == "{Binding HoloOpacityPercent}");

        slider.Attribute("TickFrequency")!.Value.Should().Be("1");
    }

    [Fact]
    public void The_updates_section_binds_its_view_model()
    {
        // U8: the switch, the skipped version with Clear (only when set), Check now with its status (T11.2).
        XNamespace x = "http://schemas.microsoft.com/winfx/2006/xaml";
        var section = Root().Descendants().Single(e => (string?)e.Attribute(x + "Name") == "UpdatesSection");
        var bindings = section.Descendants().SelectMany(e => e.Attributes()).Select(a => $"{a.Parent!.Name.LocalName}.{a.Name.LocalName}={a.Value}").ToList();

        section.Attribute("Header")!.Value.Should().Be("Updates");
        bindings.Should().Contain("CheckBox.IsChecked={Binding CheckOnStartup}");
        bindings.Should().Contain("DockPanel.Visibility={Binding HasSkippedVersion, Converter={StaticResource BooleanToVisibilityConverter}}");
        bindings.Should().Contain("TextBlock.Text={Binding SkippedText, Mode=OneWay}");
        bindings.Should().Contain("Button.Command={Binding ClearSkippedCommand, Mode=OneTime}");
        bindings.Should().Contain("Button.Command={Binding CheckNowCommand, Mode=OneTime}");
        bindings.Should().Contain("TextBlock.Text={Binding Status, Mode=OneWay}");
    }

    [Fact]
    public void The_ship_data_section_binds_the_same_view_model_and_shows_the_data_in_use()
    {
        // T12.3: the switch, the skipped release with Clear, Check now, and which data the overlay runs on.
        XNamespace x = "http://schemas.microsoft.com/winfx/2006/xaml";
        var section = Root().Descendants().Single(e => (string?)e.Attribute(x + "Name") == "ShipDataSection");
        var bindings = section.Descendants().SelectMany(e => e.Attributes()).Select(a => $"{a.Parent!.Name.LocalName}.{a.Name.LocalName}={a.Value}").ToList();

        section.Attribute("Header")!.Value.Should().Be("Ship data");
        bindings.Should().Contain("CheckBox.IsChecked={Binding CheckOnStartup}");
        bindings.Should().Contain("TextBlock.Text={Binding SkippedText, Mode=OneWay}");
        bindings.Should().Contain("Button.Command={Binding ClearSkippedCommand, Mode=OneTime}");
        bindings.Should().Contain("Button.Command={Binding CheckNowCommand, Mode=OneTime}");
        bindings.Should().Contain("TextBlock.Text={Binding Status, Mode=OneWay}");
        bindings.Should().Contain("TextBlock.Text={Binding ActiveText, Mode=OneWay}");
        bindings.Should().Contain("TextBlock.Visibility={Binding HasActiveText, Converter={StaticResource BooleanToVisibilityConverter}}");
    }

    [Fact]
    public void The_plan_tab_section_binds_rank_and_faction()
    {
        // T13.3: set once what the boards show; the tab's filter buttons write the same values.
        XNamespace x = "http://schemas.microsoft.com/winfx/2006/xaml";
        var section = Root().Descendants().Single(e => (string?)e.Attribute(x + "Name") == "RoutesSection");
        var bindings = section.Descendants().SelectMany(e => e.Attributes()).Select(a => $"{a.Parent!.Name.LocalName}.{a.Name.LocalName}={a.Value}").ToList();

        section.Attribute("Header")!.Value.Should().Be("Plan tab");

        // K13: the first row hides the tab; locked while a plan runs, with the reason under it.
        var first = section.Elements().Single().Elements().First();
        (first.Name.LocalName, (string?)first.Attribute("Content")).Should().Be(("CheckBox", "Show the Plan tab"));
        bindings.Should().Contain("CheckBox.IsChecked={Binding ShowPlanTab}");
        bindings.Should().Contain("CheckBox.IsEnabled={Binding CanChangeShowPlanTab}");
        bindings.Should().Contain("TextBlock.Text={x:Static vm:RoutesSettingsViewModel.LockedHint}");
        bindings.Should().Contain("TextBlock.Visibility={Binding IsShowPlanTabLocked, Converter={StaticResource BooleanToVisibilityConverter}}");
        bindings.Should().Contain("ComboBox.ItemsSource={x:Static vm:RoutesSettingsViewModel.RankChoices}");
        bindings.Should().Contain("ComboBox.SelectedValue={Binding Rank}");
        bindings.Should().Contain("ComboBox.ItemsSource={x:Static vm:RoutesSettingsViewModel.FactionChoices}");
        bindings.Should().Contain("ComboBox.SelectedValue={Binding Faction}");

        // T13.4: the loops' times, limits from the settings' ranges.
        bindings.Should().Contain("Slider.Value={Binding Station}");
        bindings.Should().Contain("Slider.Value={Binding Crate}");
        bindings.Should().Contain("Slider.Value={Binding Jump}");
        bindings.Should().Contain("Slider.Maximum={x:Static vm:RoutesSettingsViewModel.MaxStation}");

        // T13.6c: the switch for the player's own loop times, under the sliders it overrides.
        bindings.Should().Contain("CheckBox.IsChecked={Binding UseMeasured}");
        bindings.Should().Contain("CheckBox.Content=Use my measured loop times (3+ runs)");
        bindings.Should().Contain("CheckBox.ToolTip=Loops you finished 3+ times with this ship use your median time instead of the values above.");
        bindings.Should().Contain("TextBlock.Text={Binding MeasuredText}");
        bindings.Should().Contain("TextBlock.Visibility={Binding HasMeasuredText, Converter={StaticResource BooleanToVisibilityConverter}}");

        // Gate finding 7b (Martin): the height of the plan's bar under the map, 10–90 % in steps of 5 like the legend's.
        bindings.Should().Contain("TextBlock.Text=Map legend height");
        bindings.Should().Contain("Slider.Value={Binding MapLegendHeightPercent}");
        bindings.Should().Contain("Slider.Minimum={x:Static vm:RoutesSettingsViewModel.MinMapLegendHeightPercent}");
        bindings.Should().Contain("Slider.Maximum={x:Static vm:RoutesSettingsViewModel.MaxMapLegendHeightPercent}");
        bindings.Should().Contain("Slider.TickFrequency=5");
        bindings.Should().Contain("TextBlock.Text={Binding MapLegendHeightText}");

        // K17 (P1): the block's start; the three plan colours from the window's look (SettingsViewModel), and the section's
        // reset (D30), which takes them too.
        bindings.Should().Contain("ComboBox.ItemsSource={x:Static vm:RoutesSettingsViewModel.BlockStartChoices}");
        bindings.Should().Contain("ComboBox.SelectedValue={Binding BlockStart}");
        bindings.Should().Contain("StackPanel.DataContext={Binding DataContext, RelativeSource={RelativeSource AncestorType=Window}}");
        bindings.Should().Contain("ContentControl.Content={Binding PlanOpenForeground, Mode=OneTime}");
        bindings.Should().Contain("ContentControl.Content={Binding PlanSeenForeground, Mode=OneTime}");
        bindings.Should().Contain("ContentControl.Content={Binding PlanFilledForeground, Mode=OneTime}");

        // K19c.1b (P2): the map panel's colours moved to the Map section; the legend height stays here, a routes value.
        bindings.Should().NotContain(b => b.Contains("MapPanel"));
        var reset = section.Elements().Single().Elements().Last();
        (reset.Name.LocalName, (string?)reset.Attribute("Command"), (string?)reset.Attribute("Style"))
            .Should().Be(("Button", "{Binding ResetCommand, Mode=OneTime}", "{StaticResource ResetButtonStyle}"));
    }

    [Fact]
    public void The_map_section_follows_the_plan_tab_with_the_panel_colours_two_line_sliders_and_its_reset()
    {
        // K19c.1b: look values only (P2), the window's own data context; the sliders 10–100 % in steps of 5 with their percent.
        XNamespace x = "http://schemas.microsoft.com/winfx/2006/xaml";
        var groups = Root().Descendants().Where(e => e.Name.LocalName == "GroupBox").ToList();
        var section = groups.Single(e => (string?)e.Attribute(x + "Name") == "MapSection");
        groups.IndexOf(section).Should().Be(groups.FindIndex(e => (string?)e.Attribute(x + "Name") == "RoutesSection") + 1, "right after the Plan tab");
        var bindings = section.Descendants().SelectMany(e => e.Attributes()).Select(a => $"{a.Parent!.Name.LocalName}.{a.Name.LocalName}={a.Value}").ToList();

        section.Attribute("Header")!.Value.Should().Be("Map");
        ((string?)section.Attribute("ToolTip")).Should().Contain("Plan tab", "the bar's height under the map lives there");
        bindings.Should().Contain("ContentControl.Content={Binding MapPanelBackground, Mode=OneTime}");
        bindings.Should().Contain("ContentControl.Content={Binding MapPanelForeground, Mode=OneTime}");
        bindings.Should().Contain("TextBlock.Text=Lines at rest");
        bindings.Should().Contain("TextBlock.Text=Lines dimmed");
        foreach (var name in new[] { "MapRestOpacity", "MapDimOpacity" })
        {
            bindings.Should().Contain($"Slider.Value={{Binding {name}Percent}}");
            bindings.Should().Contain($"TextBlock.Text={{Binding {name}Text}}");
        }

        bindings.Count(b => b == "Slider.Minimum={x:Static vm:SettingsViewModel.MinMapLineOpacityPercent}").Should().Be(2);
        bindings.Count(b => b == "Slider.Maximum={x:Static vm:SettingsViewModel.MaxMapLineOpacityPercent}").Should().Be(2);
        bindings.Count(b => b == "Slider.TickFrequency=5").Should().Be(2);
        var reset = section.Elements().Single().Elements().Last();
        (reset.Name.LocalName, (string?)reset.Attribute("Command"), (string?)reset.Attribute("Style"))
            .Should().Be(("Button", "{Binding ResetMapCommand, Mode=OneTime}", "{StaticResource ResetButtonStyle}"));
    }

    [Fact]
    public void The_vr_section_binds_switch_values_place_hotkeys_and_reset()
    {
        // T14.4: every value of vr, the place countdown, the three VR hotkeys and the section's reset (D30).
        XNamespace x = "http://schemas.microsoft.com/winfx/2006/xaml";
        var root = Root();
        var section = root.Descendants().Single(e => (string?)e.Attribute(x + "Name") == "VrSection");
        var bindings = section.Descendants().SelectMany(e => e.Attributes()).Select(a => $"{a.Parent!.Name.LocalName}.{a.Name.LocalName}={a.Value}").ToList();

        section.Attribute("Header")!.Value.Should().Be("VR");
        bindings.Should().Contain("CheckBox.IsChecked={Binding IsOn}");
        foreach (var value in (string[])["YawDegrees", "PitchDegrees", "DistanceMeters", "HeightMeters", "WidthMeters", "OpacityPercent"])
        {
            bindings.Should().Contain($"Slider.Value={{Binding {value}}}");
        }

        foreach (var text in (string[])["YawText", "PitchText", "DistanceText", "HeightText", "WidthText", "OpacityText"])
        {
            bindings.Should().Contain($"TextBlock.Text={{Binding {text}}}");
        }

        bindings.Should().Contain("Button.Content={Binding PlaceText}");
        bindings.Should().Contain("Button.Command={Binding PlaceCommand, Mode=OneTime}");
        bindings.Should().Contain("Button.Command={Binding ResetCommand, Mode=OneTime}");

        // The hotkeys' editors, in a panel of their own that takes HotkeysViewModel; after the Plan tab, before Updates.
        var hotkeys = section.Descendants().Single(e => (string?)e.Attribute(x + "Name") == "VrHotkeysPanel");
        hotkeys.Elements().Where(e => e.Name.LocalName == "ContentControl").Select(e => (string?)e.Attribute("Content"))
            .Should().Equal("{Binding ToggleVr, Mode=OneTime}", "{Binding RecenterVr, Mode=OneTime}", "{Binding PlaceVr, Mode=OneTime}",
                "{Binding EditVr, Mode=OneTime}");
        // K15, D132 (E4): the suggestion stands under the rows, with the numpad's.
        hotkeys.Elements().Where(e => e.Name.LocalName == "TextBlock").Select(e => (string?)e.Attribute("Text"))
            .Should().Equal("{x:Static vm:HotkeysViewModel.VrHint}", "{x:Static vm:HotkeysViewModel.EditVrHint}");
        var sections = root.Descendants().Where(e => e.Name.LocalName == "GroupBox").Select(e => (string?)e.Attribute("Header")).ToList();
        // K19c.1b: the Map section sits between the Plan tab and VR.
        sections.IndexOf("VR").Should().Be(sections.IndexOf("Map") + 1);
        sections.IndexOf("Updates").Should().Be(sections.IndexOf("VR") + 1);
    }

    [Fact]
    public void Below_Windows_11_the_vr_section_keeps_its_header_and_shows_one_line_instead_of_its_controls()
    {
        // T14.7a, E1: the line and the controls take turns; the header "VR" stays.
        XNamespace x = "http://schemas.microsoft.com/winfx/2006/xaml";
        var section = Root().Descendants().Single(e => (string?)e.Attribute(x + "Name") == "VrSection");
        var line = section.Descendants().Single(e => (string?)e.Attribute("Text") == "{x:Static vm:VrSettingsViewModel.UnavailableText}");
        var controls = section.Descendants().Single(e => (string?)e.Attribute(x + "Name") == "VrControls");

        line.Attribute("Visibility")!.Value.Should().Be("{Binding IsUnavailable, Mode=OneTime, Converter={StaticResource BooleanToVisibilityConverter}}");
        controls.Attribute("Visibility")!.Value.Should().Be("{Binding IsAvailable, Mode=OneTime, Converter={StaticResource BooleanToVisibilityConverter}}");
        controls.Descendants().Should().Contain(e => e.Name.LocalName == "CheckBox", "the switch is a control too");
        controls.Descendants().Should().Contain(e => (string?)e.Attribute(x + "Name") == "VrHotkeysPanel");
    }

    [GeneratedRegex(@"\{x:Static (?<prefix>\w+):(?<type>\w+)\.(?<member>\w+)\}")]
    private static partial Regex StaticReference();
}
