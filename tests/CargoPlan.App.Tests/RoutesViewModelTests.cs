using CargoPlan.App.Routing;
using CargoPlan.App.Settings;
using CargoPlan.Core.Models;
using CargoPlan.Core.Routing;
using CargoPlan.Core.ShipData;
using CargoPlan.Core.Tests;

namespace CargoPlan.App.Tests;

/// <summary>
/// The Plan tab's view model (T13.2): the port matrix as rows and cells, the filter as buttons that cycle, rank and
/// faction saved in settings.json, a sentence instead of the matrix without hauling data. The matrix is Core's.
/// </summary>
public sealed class RoutesViewModelTests
{
    private static readonly ShipDataVersion Version = new(2026, 11, 2);

    private readonly List<RoutesSettings> _saved = [];

    private static HaulTemplate T(
        string[] pickups,
        string[] dropoffs,
        long? reward = 100_000,
        int min = 10,
        int max = 64,
        HaulRank rank = HaulRank.Senior,
        HaulContractor contractor = HaulContractor.Covalex,
        StarSystem? system = StarSystem.Stanton,
        string areaKey = "Stanton1",
        HaulMissionType type = HaulMissionType.Stellar,
        HaulFaction? faction = null,
        string title = "Senior Rank - Medium Cargo Haul") => new(
        "u", "d", contractor, title, rank, HaulSize.Medium, false, HaulShape.AToB, 1, system, areaKey, type, faction, reward,
        [new HaulLeg("Gold", min, max, CrateSize.Sixteen)], pickups, dropoffs);

    private RoutesViewModel Model(IReadOnlyList<HaulTemplate> templates, RoutesSettings? settings = null, ObservedEdges? observed = null, Positions? positions = null) =>
        new(new HaulingLoad.Loaded(new HaulingData(templates, positions ?? Positions.Empty), []), Version, settings ?? RoutesSettings.Default, _saved.Add, observed);

    private static readonly DateTime Monday = new(2026, 11, 23, 12, 0, 0, DateTimeKind.Utc);

    private static readonly Positions Places = new(
    [
        .. new[] { "Everus Harbor", "Baijini Point" }.Select(n => new StarPosition(n, n, StarSystem.Stanton, "Manmade", null, 0, 0, 0, [])),
        .. new[] { "P", "Q" }.Select(n => new StarPosition(n, n, StarSystem.Pyro, "Manmade", null, 0, 0, 0, [])),
    ]);

    // Seen twice: a Senior Medium for the reward, Gold, from the first place to the second.
    private static ObservedEdges Seen(HaulTemplate template, HaulContractor contractor, long reward, string from, string to)
    {
        var key = new ObservationKey(contractor, HaulRank.Senior, HaulSize.Medium, contractor == HaulContractor.Covalex ? false : null, reward, ["Gold"]);
        var scan = new ObservedScan(key, null, [from], [new ObservedDelivery(to, "Gold", 30)], Monday);
        return ObservedEdges.From(new Observations([Observation.Of(scan).With(scan)]), [template], Places);
    }

    private static PortCellView? Cell(RoutesViewModel model, string pickup, string dropoff) =>
        model.Rows.Single(r => r.Pickup == pickup).Cells[model.Columns.ToList().IndexOf(dropoff)];

    [Fact]
    public void Rows_are_pickups_columns_drop_offs_and_a_cell_reads_count_reward_and_scu()
    {
        var model = Model([T(["A"], ["B"], reward: 100_000, max: 64), T(["A"], ["B"], reward: 250_250, max: 144), T(["A"], ["C"])]);

        model.HasData.Should().BeTrue();
        model.StatusText.Should().BeNull();
        model.Columns.Should().Equal("B", "C");
        model.Rows.Select(r => r.Pickup).Should().Equal("A");
        Cell(model, "A", "B")!.Text.Should().Be("2 · 350k");
        Cell(model, "A", "C")!.Text.Should().Be("1 · 100k");
        model.Legend.Should().Be("Each cell: contracts · aUEC together; ● seen in your scans");
    }

    [Fact]
    public void A_cell_without_rewards_shows_a_dash_and_one_with_some_shows_a_plus()
    {
        var redWind = T(["P"], ["Q"], reward: null, max: 600, contractor: HaulContractor.RedWind, system: StarSystem.Pyro, areaKey: "Solar", faction: HaulFaction.Hh);
        var model = Model([redWind]);

        model.NextCommand.Execute("system");

        model.SystemLabel.Should().Be("Pyro");
        Cell(model, "P", "Q")!.Text.Should().Be("1 · –");
        RoutesViewModel.CellText(new PortCell([new(T(["A"], ["B"]), false, false), new(redWind, false, false)])).Should().Be("2 · 100k+");
    }

    [Theory]
    [InlineData(950L, "950")]
    [InlineData(57_000L, "57k")]
    [InlineData(482_250L, "482k")]
    [InlineData(1_234_567L, "1.2M")]
    public void Rewards_are_short(long reward, string text) => RoutesViewModel.Short(reward).Should().Be(text);

    // K16: per crate one decimal between 1k and 100k, cut like Short; below and above as Short.
    [Theory]
    [InlineData(850.0, "850")]
    [InlineData(999.9, "999")]
    [InlineData(1_000.0, "1.0k")]
    [InlineData(12_046.3, "12.0k")]
    [InlineData(13_799.0, "13.7k")]
    [InlineData(99_999.0, "99.9k")]
    [InlineData(100_000.0, "100k")]
    [InlineData(150_000.0, "150k")]
    public void Per_crate_figures_keep_one_decimal_in_the_thousands(double value, string text) => RoutesViewModel.Fine(value).Should().Be(text);

    [Theory]
    [InlineData(LoopKind.LocalRing, "ring")]
    [InlineData(LoopKind.Direct, "direct")]
    [InlineData(LoopKind.SystemWide, "system")]
    [InlineData(LoopKind.Custom, "custom")]
    [InlineData(LoopKind.Shuttle, "shuttle")]
    public void Every_loop_kind_has_a_type_word(LoopKind kind, string word) => RoutesViewModel.TypeOf(kind).Should().Be(word);

    [Fact]
    public void The_tool_tip_lists_the_templates_and_marks_the_boards_hub()
    {
        var model = Model([T([], ["HUR-L1"], reward: 160_250, min: 90, max: 144, title: "Experienced Rank - Direct Medium Cargo Haul")]);

        var tip = Cell(model, "Everus Harbor", "HUR-L1")!.ToolTip;

        tip.Should().StartWith("Everus Harbor → HUR-L1 · most SCU in one contract: 144");
        tip.Should().Contain("Experienced Rank - Direct Medium Cargo Haul · 160,250 aUEC · 90–144 SCU");
    }

    [Fact]
    public void Templates_at_the_boards_hub_carry_a_mark_the_head_explains_once()
    {
        // E2 of T13.3a: the hint once at the top, a short mark on each row it concerns, not the hint on every row.
        var model = Model(
        [
            T([], ["HUR-L1"], title: "Rookie Rank - Small Cargo Haul"),
            T(["Everus Harbor"], ["HUR-L1"], title: "Junior Rank - Small Cargo Haul"),
            T([], ["HUR-L1"], title: "Member Rank - Small Cargo Haul"),
            T(["HUR-L1"], [], title: "Senior Rank - Small Cargo Haul"),
        ]);

        Cell(model, "Everus Harbor", "HUR-L1")!.ToolTip.Split('\n').Should().Equal(
            "Everus Harbor → HUR-L1 · most SCU in one contract: 64",
            "⌂ pickup: the board's hub, not in the game data",
            "⌂ Rookie Rank - Small Cargo Haul · 100,000 aUEC · 10–64 SCU",
            "Junior Rank - Small Cargo Haul · 100,000 aUEC · 10–64 SCU",
            "⌂ Member Rank - Small Cargo Haul · 100,000 aUEC · 10–64 SCU");
        Cell(model, "HUR-L1", "Everus Harbor")!.ToolTip.Split('\n').Should().Equal(
            "HUR-L1 → Everus Harbor · most SCU in one contract: 64",
            "⌂ drop-off: the board's hub, not in the game data",
            "⌂ Senior Rank - Small Cargo Haul · 100,000 aUEC · 10–64 SCU");
        Model([T(["A"], ["B"])]).Rows.Single().Cells.Single()!.ToolTip.Should().NotContain("⌂", "no hub, no mark and no head line");
    }

    // Picture gate: L stations by their code, hubs in full; the full name stays in the row and the cell's tool tip.
    [Fact]
    public void L_stations_show_by_their_code_and_keep_their_full_name()
    {
        var model = Model([T(["HUR-L1 Green Glade Station"], ["Everus Harbor"]), T([], ["HUR-L3 Thundering Express Station"])]);

        model.Rows.Select(r => (r.Label, r.Pickup)).Should().Equal(("Everus Harbor", "Everus Harbor"), ("HUR-L1", "HUR-L1 Green Glade Station"));
        model.Columns.Should().Equal("Everus Harbor", "HUR-L3 Thundering Express Station");
        Cell(model, "Everus Harbor", "HUR-L3 Thundering Express Station")!.ToolTip.Should().StartWith("Everus Harbor → HUR-L3 Thundering Express Station");
    }

    [Fact]
    public void Templates_without_a_place_are_counted_below_the_matrix()
    {
        Model([T(["A"], [], areaKey: "Stanton"), T(["A"], ["B"])]).WithoutPlaceText
            .Should().Be("1 template not shown: the game data name no pickup or destination for it.");
        Model([T(["A"], [], areaKey: "Stanton"), T(["A"], [], areaKey: "Stanton")]).WithoutPlaceText
            .Should().Be("2 templates not shown: the game data name no pickup or destination for them.");
        Model([T(["A"], ["B"])]).WithoutPlaceText.Should().BeNull();
    }

    [Fact]
    public void A_pair_a_scan_saw_carries_a_mark_and_says_when_in_its_tool_tip()
    {
        // T13.3: a system-wide template without a place in the data gets its cell from the scans.
        var wide = T([], [], areaKey: "Stanton", title: "Senior Rank - Medium Cargo Haul") with { Uuid = "wide" };
        var model = Model([wide]);
        model.WithoutPlaceText.Should().NotBeNull();

        model.ShowObserved(Seen(wide, HaulContractor.Covalex, 100_000, "Everus Harbor", "Baijini Point"));

        var cell = Cell(model, "Everus Harbor", "Baijini Point")!;
        cell.Text.Should().Be("● 1 · 100k");
        cell.ToolTip.Should().Contain("Senior Rank - Medium Cargo Haul · 100,000 aUEC · 10–64 SCU · observed 2× · last 23 Nov");
        model.WithoutPlaceText.Should().BeNull("the template has a cell now");
    }

    [Fact]
    public void A_Red_Wind_cell_shows_the_reward_a_scan_saw()
    {
        var redWind = T(["P"], ["Q"], reward: null, contractor: HaulContractor.RedWind, system: StarSystem.Pyro, areaKey: "Solar", faction: HaulFaction.Hh) with { Uuid = "rw" };
        var model = Model([redWind], observed: Seen(redWind, HaulContractor.RedWind, 532_500, "P", "Q"));

        model.NextCommand.Execute("system");

        var cell = Cell(model, "P", "Q")!;
        cell.Text.Should().Be("● 1 · 532k");
        cell.ToolTip.Should().Contain("532,500 aUEC observed");
    }

    [Fact]
    public void Rank_and_faction_set_in_the_settings_window_show_in_the_filter_and_are_not_saved_again()
    {
        var model = Model([T(["A"], ["B"], rank: HaulRank.Senior)]);

        model.Follow(RoutesSettings.Default with { Rank = "junior", Faction = "cfp" });

        model.RankLabel.Should().Be("Rank ≤ Junior");
        model.FactionLabel.Should().Be("CFP");
        model.Rows.Should().BeEmpty("a Senior template is above the rank");
        _saved.Should().BeEmpty();
    }

    [Fact]
    public void Pyro_says_its_regional_templates_are_not_shown_yet()
    {
        var model = Model([T(["A"], ["B"])]);
        model.RegionsText.Should().BeNull();

        model.NextCommand.Execute("system");

        model.SystemLabel.Should().Be("Pyro");
        model.RegionsText.Should().Be("Red Wind's regional templates are not shown yet: no scan has placed them.");
    }

    [Fact]
    public void A_filter_that_lets_nothing_through_says_so()
    {
        var model = Model([T(["A"], ["B"])]);

        model.ShowMedium = false;

        model.Rows.Should().BeEmpty();
        model.EmptyText.Should().Be("No templates for this filter.");
    }

    [Fact]
    public void Rank_and_faction_start_from_the_settings_and_are_saved_on_every_change()
    {
        var model = Model([T(["A"], ["B"], rank: HaulRank.Junior), T(["A"], ["B"], rank: HaulRank.Master)], new RoutesSettings("plan", "senior", "cfp"));

        model.RankLabel.Should().Be("Rank ≤ Senior");
        model.FactionLabel.Should().Be("CFP");
        Cell(model, "A", "B")!.Text.Should().StartWith("1 ·");

        model.NextCommand.Execute("rank");
        model.RankLabel.Should().Be("Rank ≤ Master");
        Cell(model, "A", "B")!.Text.Should().StartWith("2 ·");
        model.PreviousCommand.Execute("faction");

        _saved.Should().Equal(new RoutesSettings("plan", "master", "cfp"), new RoutesSettings("plan", "master", "hh"));
    }

    [Fact]
    public void Every_filter_cycles_round_and_back()
    {
        var model = Model([T(["A"], ["B"])]);

        model.DirectLabel.Should().Be("Direct: any");
        model.NextCommand.Execute("direct");
        model.DirectLabel.Should().Be("Direct only");
        model.PreviousCommand.Execute("direct");
        model.PreviousCommand.Execute("direct");
        model.DirectLabel.Should().Be("No direct");

        model.ContractorLabel.Should().Be("Any contractor");
        model.AreaLabel.Should().Be("Stellar", "the matrix starts with stellar (picture gate)");
        model.NextCommand.Execute("area");
        model.AreaLabel.Should().Be("Interstellar");
        model.NextCommand.Execute("area");
        model.AreaLabel.Should().Be("All areas");
        model.SystemLabel.Should().Be("Stanton");
        model.PreviousCommand.Execute("system");
        model.SystemLabel.Should().Be("Interstellar");
        _saved.Should().BeEmpty("only rank and faction are kept");
    }

    // --- Recipe (T13.3b, D123) ---

    private const string L1 = "HUR-L1 Green Glade Station";

    private static readonly Ship HullA = FrozenShips.Load("hull_a");
    private static readonly Ship HullB = FrozenShips.Load("hull_b");

    private static readonly HaulTemplate SeniorBulk = T([], [L1], reward: 325_250, min: 41, max: 432, title: "Senior Rank - Medium Cargo Haul");

    // From L1 back to the board's hub (D121): an empty drop-off pool.
    private static readonly HaulTemplate JuniorBack = T([L1], [], reward: 72_500, title: "Junior Rank - Small Cargo Haul") with
    {
        Size = HaulSize.Small,
        Legs = [new HaulLeg("Gold", 4, 16, CrateSize.Four)],
    };

    [Fact]
    public void The_view_switches_between_matrix_and_recipe_and_the_hub_cycles_and_is_saved()
    {
        var model = Model([SeniorBulk]);
        model.ViewLabel.Should().Be("Matrix");
        model.IsRecipe.Should().BeFalse();

        model.NextCommand.Execute("view");
        model.ViewLabel.Should().Be("Recipe");
        model.IsRecipe.Should().BeTrue();
        model.HubLabel.Should().Be("Hub: Everus Harbor");

        model.NextCommand.Execute("hub");
        model.HubLabel.Should().Be("Hub: Seraphim Station");
        model.PreviousCommand.Execute("hub");
        model.PreviousCommand.Execute("hub");
        model.HubLabel.Should().Be("Hub: Port Tressler");
        _saved.Select(s => s.Hub).Should().Equal("Seraphim Station", "Everus Harbor", "Port Tressler");

        model.PreviousCommand.Execute("view");
        model.IsRecipe.Should().BeFalse();
    }

    [Fact]
    public void The_recipe_lists_its_roles_and_the_way_back_for_the_ship()
    {
        var model = Model([SeniorBulk, JuniorBack]);
        model.ShowShip(HullB);

        model.NextCommand.Execute("view");

        (model.ShowsMatrix, model.ShowsRecipe).Should().Be((false, true));
        model.WithoutPlaceText.Should().BeNull("the matrix's lines say nothing about the recipe");
        model.RecipeLines.Should().Equal(
            "Bulk · Senior Rank - Medium Cargo Haul · 325,250 aUEC · 41–432 SCU in 16s · HUR-L1",
            "Back · Junior Rank - Small Cargo Haul · 72,500 aUEC · 4–16 SCU in 4s · accept at HUR-L1");
        model.RecipeSummary.Should().Be("Σ 325,250 out · +72,500 back = 397,750 aUEC · worst case 432/512 SCU in 27 crates · fits MISC Hull B");
        model.RecipeNote.Should().BeNull();
    }

    [Fact]
    public void A_way_back_with_several_pickups_is_one_line_that_says_where_it_collects()
    {
        // Gate T13.4: one multi-to-single template, not one line per pickup station.
        const string L2 = "HUR-L2 Faithful Dream Station";
        var bulk = T([], [L1, L2], reward: 325_250, min: 41, max: 432) with
        {
            Uuid = "bulk",
            Shape = HaulShape.SingleToMulti,
            Stops = 2,
            Legs = [new HaulLeg("Gold", 41, 216, CrateSize.Sixteen), new HaulLeg("Gold", 41, 216, CrateSize.Sixteen)],
        };
        var back = JuniorBack with
        {
            Uuid = "back",
            PickupPool = [L1, L2],
            Shape = HaulShape.MultiToSingle,
            Stops = 2,
            Legs = [new HaulLeg("Gold", 4, 16, CrateSize.Four), new HaulLeg("Gold", 4, 16, CrateSize.Four)],
        };
        var model = Model([bulk, back]);
        model.ShowShip(HullB);

        model.NextCommand.Execute("view");

        model.RecipeLines.Should().ContainSingle(l => l.StartsWith("Back · ", StringComparison.Ordinal))
            .Which.Should().EndWith("· accept at HUR-L1, collect at HUR-L2");
    }

    [Fact]
    public void Another_ship_or_rank_makes_the_recipe_anew()
    {
        var model = Model([SeniorBulk, JuniorBack], RoutesSettings.Default with { Hub = "Everus Harbor" });
        model.ShowShip(HullB);
        model.NextCommand.Execute("view");

        model.ShowShip(HullA);
        model.RecipeLines.Should().BeEmpty("432 SCU don't go into 64");
        model.RecipeNote.Should().Be("Recipe: nothing from this hub fits the ship");

        model.ShowShip(HullB);
        model.Follow(RoutesSettings.Default with { Rank = "junior" });
        model.RecipeLines.Should().BeEmpty("the Senior Medium is above the rank, the Junior is a way back only");
    }

    [Fact]
    public void Pyro_and_no_ship_have_no_recipe_and_say_why()
    {
        var model = Model([SeniorBulk]);
        model.NextCommand.Execute("view");
        model.RecipeNote.Should().Be("Recipe: no ship");

        model.ShowShip(HullB);
        model.NextCommand.Execute("system");

        model.RecipeLines.Should().BeEmpty();
        model.RecipeNote.Should().Be("Recipe: Stanton hubs only");
    }

    [Fact]
    public void The_overlays_ship_is_the_recipes_from_the_start_and_on_every_change()
    {
        var model = Model([SeniorBulk]);
        var overlay = new ViewModels.OverlayViewModel(HullA) { Routes = model };
        model.NextCommand.Execute("view");
        model.RecipeLines.Should().BeEmpty("the Hull A holds 64 SCU");

        overlay.ChangeShip(HullB);

        model.RecipeLines.Should().ContainSingle().Which.Should().StartWith("Bulk · ");
    }

    [Fact]
    public void A_scanned_offer_is_checked_against_the_hubs_recipe_for_the_ship_in_either_view()
    {
        Positions places = new([.. new[] { "Everus Harbor", L1 }.Select(n => new StarPosition(n, n, StarSystem.Stanton, "Manmade", null, 0, 0, 0, []))]);
        var model = Model([SeniorBulk], positions: places);
        var key = new ObservationKey(HaulContractor.Covalex, HaulRank.Senior, HaulSize.Medium, false, 325_250, ["Gold"]);
        var scan = new ObservedScan(key, null, ["Everus Harbor"], [new ObservedDelivery("Green Glade Station", "Gold", 300)], Monday);

        model.FitOf(scan).Should().BeNull("no ship yet");
        model.ShowShip(HullB);
        model.IsRecipe.Should().BeFalse();
        model.FitOf(scan).Should().Be(new RecipeFit.FitsAs(RecipeKind.Bulk));
        model.ShowShip(HullA);
        model.FitOf(scan).Should().Be(new RecipeFit.TooBig(432, CrateSize.Sixteen, HullA.Name));
    }

    // --- Planetary (K21a, D136) ---

    // Hurston with its hub, HUR-L1, the landing zone Lorville and the moon Ita: a scan's places give a planetary one its area.
    private static readonly Positions Hurston = new(
    [
        new StarPosition("Hurston", "Hurston", StarSystem.Stanton, "Planet", "Stanton", 12.85e9, 0, 0, []),
        new StarPosition("Everus Harbor", "Everus Harbor", StarSystem.Stanton, "Manmade", "Hurston", 12.849e9, 0.001e9, 0, []),
        new StarPosition(L1, L1, StarSystem.Stanton, "Manmade_VisibleOnInteraction", "Stanton", 11.56e9, 0, 0, []),
        new StarPosition("Lorville", "Lorville", StarSystem.Stanton, "LandingZone", "Hurston", 12.85e9, 0.0005e9, 0, []),
        new StarPosition("Ita", "Ita", StarSystem.Stanton, "Moon", "Hurston", 12.86e9, 0.01e9, 0, []),
    ]);

    // A planetary Senior Direct Small of 32 SCU Gold; no place in its pools, only a scan tells where it goes.
    private static readonly HaulTemplate Quartz = T([], [], reward: 40_000, min: 1, max: 32, type: HaulMissionType.Planetary, title: "Senior Rank - Direct Small Cargo Haul") with
    {
        Uuid = "quartz",
        Size = HaulSize.Small,
        Direct = true,
        Legs = [new HaulLeg("Gold", 1, 32, CrateSize.Four)],
    };

    private static ObservedEdges SeenOnHurston(HaulTemplate template, string from, string to)
    {
        var key = new ObservationKey(HaulContractor.Covalex, template.Rank, template.Size, template.Direct, template.Reward!.Value, ["Gold"]);
        var scan = new ObservedScan(key, null, [from], [new ObservedDelivery(to, "Gold", 30)], Monday);
        return ObservedEdges.From(new Observations([Observation.Of(scan)]), [template], Hurston);
    }

    [Fact]
    public void The_recipe_shows_what_the_scans_saw_leave_the_hub_for_the_surface_in_a_section_of_its_own()
    {
        var model = Model([SeniorBulk, Quartz], observed: SeenOnHurston(Quartz, "Everus Harbor", "Lorville"), positions: Hurston);
        model.ShowShip(HullB);

        model.NextCommand.Execute("view");

        model.RecipeLines.Should().Equal(
            "Bulk · Senior Rank - Medium Cargo Haul · 325,250 aUEC · 41–432 SCU in 16s · HUR-L1",
            "Planetary (surface)",
            "Direct · Senior Rank - Direct Small Cargo Haul · 40,000 aUEC · 1–32 SCU in 4s · Lorville",
            "Σ 40,000 aUEC · worst case 32/512 SCU in 8 crates");
        model.RecipeSummary.Should().Be("Σ 325,250 out · +0 back = 325,250 aUEC · worst case 432/512 SCU in 27 crates · fits MISC Hull B", "the planetary section is apart");
    }

    [Fact]
    public void A_loop_that_lands_on_a_surface_says_so_and_one_from_an_outpost_shows_its_own_roles()
    {
        // B24: before, such a row opened no recipe ("none stands at a landing zone"); its roles need no hub.
        var bulk = SeniorBulk with { Uuid = "bulk", DropoffPool = ["Lorville"] };
        var model = Model([bulk, Quartz], observed: SeenOnHurston(Quartz, "Lorville", "Ita"), positions: Hurston);
        model.NextCommand.Execute("view");
        model.NextCommand.Execute("view");
        model.ShowShip(HullB);
        Compute(model);

        var everus = model.LoopRows.Single(r => r.Title == "Everus Harbor ring");
        everus.Details.Should().Be("2 landings (1 surface) · 27 crates · 2 jumps (0 long) · travel – · templates");
        everus.Figures.Should().Contain("~750k/h", "325,250 aUEC in 10 + 7 min + 27 crates × 20 s = 26 min");
        model.PreviousCommand.Execute("area");
        var run = model.LoopRows.Single(r => r.Loop.Start == "Lorville");
        run.Title.Should().Be("Lorville → Ita · Senior Direct Small");
        run.Details.Should().StartWith("2 landings (2 surface) · ");
        run.CanOpen.Should().BeTrue();
        List<PlanStart> started = [];
        model.StartRequested += (_, start) => started.Add(start);

        model.OpenLoopCommand.Execute(run);

        (model.IsRecipe, model.HubLabel).Should().Be((true, "Direct: Lorville → Ita (from Loops)"));
        model.RecipeLines.Should().Equal("Direct · Senior Rank - Direct Small Cargo Haul · 40,000 aUEC · 1–32 SCU in 4s · Ita");
        model.StartPlanCommand.Execute(null);
        started.Should().ContainSingle().Which.Should().Match<PlanStart>(s => s.Loop == run.Loop && s.Name == run.Title);
    }

    [Fact]
    public void The_area_filter_shows_a_row_with_a_planetary_contract_under_planetary_and_all_areas_and_only_filters()
    {
        // E3 of K21a: one area for matrix, map and loops, Stellar by default (T13.2); a ring that lands on a surface is stellar.
        var bulk = SeniorBulk with { Uuid = "bulk", DropoffPool = ["Lorville"] };
        var model = Model([bulk, Quartz], observed: SeenOnHurston(Quartz, "Lorville", "Ita"), positions: Hurston);
        model.NextCommand.Execute("view");
        model.NextCommand.Execute("view");
        model.ShowShip(HullB);
        Compute(model);
        List<LoopInputs> asked = [];
        model.LoopInputsChanged += (_, inputs) => asked.Add(inputs);

        model.AreaLabel.Should().Be("Stellar");
        model.LoopRows.Should().Contain(r => r.Title == "Everus Harbor ring").And.NotContain(r => r.Loop.Start == "Lorville");

        model.PreviousCommand.Execute("area");
        model.AreaLabel.Should().Be("Planetary");
        model.LoopRows.Should().ContainSingle().Which.Title.Should().Be("Lorville → Ita · Senior Direct Small");
        model.StartPlanToolTip.Should().Be("Start plan: Lorville → Ita · Senior Direct Small – its contracts as placeholders in the Cargo tab");

        model.PreviousCommand.Execute("area");
        model.PreviousCommand.Execute("area");
        model.AreaLabel.Should().Be("All areas");
        model.LoopRows.Should().Contain(r => r.Title == "Everus Harbor ring").And.Contain(r => r.Loop.Start == "Lorville");
        asked.Should().BeEmpty("the area only filters the loops worked out");
    }

    [Fact]
    public void An_empty_loop_list_says_why_for_its_area_and_the_line_goes_once_a_row_is_there()
    {
        // E4 of K21a: in place of the list, as the LEO ring's "needs scans", no notice.
        var bulk = SeniorBulk with { Uuid = "bulk", DropoffPool = ["Lorville"] };
        var model = Model([bulk, Quartz], positions: Hurston);
        model.NextCommand.Execute("view");
        model.NextCommand.Execute("view");
        model.ShowShip(HullB);
        Compute(model);
        model.LoopsNote.Should().BeNull("Stellar has its rows");

        model.PreviousCommand.Execute("area");
        (model.AreaLabel, model.LoopRows.Count).Should().Be(("Planetary", 0));
        model.LoopsNote.Should().Be("No planetary loops yet – scan offers at a surface location (Lorville, an outpost); loops appear from your scans.");

        model.ShowObserved(SeenOnHurston(Quartz, "Lorville", "Ita"));
        Compute(model);
        model.LoopRows.Should().ContainSingle();
        model.LoopsNote.Should().BeNull();

        // K21c (D138): local from scans as planetary; interstellar alone is not the planner's.
        const string NotPlanned = "Loops plan stellar, planetary and local contracts; interstellar shows in the matrix and on the map.";
        model.PreviousCommand.Execute("area");
        (model.AreaLabel, model.LoopRows.Count, model.LoopsNote).Should().Be(("Local", 0, NoLocalLoops));
        model.NextCommand.Execute("area");
        model.NextCommand.Execute("area");
        model.NextCommand.Execute("area");
        (model.AreaLabel, model.LoopRows.Count, model.LoopsNote).Should().Be(("Interstellar", 0, NotPlanned));
        model.NextCommand.Execute("area");
        model.AreaLabel.Should().Be("All areas");
        model.LoopsNote.Should().BeNull();
    }

    // --- Local (K21c, D138) ---

    private const string NoLocalLoops = "No local loops yet – scan local offers where they are shown; loops appear from your scans.";

    // A local Junior Direct Small of 32 SCU Gold on Hurston, as the planetary one: only a scan tells where it goes.
    private static readonly HaulTemplate Stims = Quartz with
    {
        Uuid = "stims",
        Title = "Junior Rank - Direct Small Cargo Haul",
        Rank = HaulRank.Junior,
        Reward = 52_500,
        MissionType = HaulMissionType.Local,
    };

    [Fact]
    public void A_local_row_shows_under_local_and_all_areas_only_and_before_a_scan_the_list_says_how()
    {
        var bulk = SeniorBulk with { Uuid = "bulk", DropoffPool = ["Lorville"] };
        var model = Model([bulk, Quartz, Stims], positions: Hurston);
        model.NextCommand.Execute("view");
        model.NextCommand.Execute("view");
        model.ShowShip(HullB);
        Compute(model);
        model.PreviousCommand.Execute("area");
        model.PreviousCommand.Execute("area");
        (model.AreaLabel, model.LoopRows.Count, model.LoopsNote).Should().Be(("Local", 0, NoLocalLoops));

        model.ShowObserved(SeenOnHurston(Stims, "Lorville", "Ita"));
        Compute(model);

        model.LoopRows.Should().ContainSingle().Which.Title.Should().Be("Lorville → Ita · Junior Direct Small");
        model.LoopsNote.Should().BeNull();
        model.NextCommand.Execute("area");
        (model.AreaLabel, model.LoopRows.Count).Should().Be(("Planetary", 0));
        model.NextCommand.Execute("area");
        model.LoopRows.Should().NotContain(r => r.Loop.Start == "Lorville");
        model.PreviousCommand.Execute("area");
        model.PreviousCommand.Execute("area");
        model.PreviousCommand.Execute("area");
        model.AreaLabel.Should().Be("All areas");
        model.LoopRows.Should().Contain(r => r.Title == "Lorville → Ita · Junior Direct Small").And.Contain(r => r.Title == "Everus Harbor ring");
    }

    [Fact]
    public void The_recipe_shows_what_the_scans_saw_leave_the_hub_as_local_in_a_section_of_its_own()
    {
        var model = Model([SeniorBulk, Stims], observed: SeenOnHurston(Stims, "Everus Harbor", "Lorville"), positions: Hurston);
        model.ShowShip(HullB);

        model.NextCommand.Execute("view");

        model.RecipeLines.Should().Equal(
            "Bulk · Senior Rank - Medium Cargo Haul · 325,250 aUEC · 41–432 SCU in 16s · HUR-L1",
            "Local",
            "Direct · Junior Rank - Direct Small Cargo Haul · 52,500 aUEC · 1–32 SCU in 4s · Lorville",
            "Σ 52,500 aUEC · worst case 32/512 SCU in 8 crates");
        model.RecipeSummary.Should().Be("Σ 325,250 out · +0 back = 325,250 aUEC · worst case 432/512 SCU in 27 crates · fits MISC Hull B", "the local section is apart");
    }

    // --- Loops (T13.4, D124) ---

    private const string ArcL1 = "ARC-L1 Wide Forest Station";

    // In Gm: Everus ↔ L1 1.3 (short), Everus ↔ Baijini 22.9, Baijini ↔ ARC-L1 3.
    private static readonly Positions Stanton = new(
    [
        At("Everus Harbor", 0), At(L1, 1.3), At("Baijini Point", 22.9), At(ArcL1, 25.9), At("Seraphim Station", -30), At("Port Tressler", 40),
        new StarPosition("Ruin Station", "Ruin Station", StarSystem.Pyro, "Manmade", null, 0, 0, 0, []),
        new StarPosition("Checkmate", "Checkmate", StarSystem.Pyro, "Manmade", null, 5e9, 0, 0, []),
    ]);

    private static readonly HaulTemplate EverusBulk = SeniorBulk with { Uuid = "everus-bulk" };

    private static readonly HaulTemplate BaijiniBulk = T([], [ArcL1], reward: 300_000, min: 41, max: 400, areaKey: "Stanton3") with { Uuid = "baijini-bulk" };

    // A direct of 100 SCU from Everus: with the Everus bulk 532 SCU, with the Baijini one 500.
    private static readonly HaulTemplate EverusDirect = T([], [L1], reward: 90_000, title: "Senior Rank - Direct Small Cargo Haul") with
    {
        Uuid = "everus-direct",
        Size = HaulSize.Small,
        Direct = true,
        Legs = [new HaulLeg("Gold", 1, 100, CrateSize.Four)],
    };

    private static readonly HaulTemplate PyroSmall = T(["Ruin Station"], ["Checkmate"], reward: null, max: 20, contractor: HaulContractor.RedWind,
        system: StarSystem.Pyro, areaKey: "Solar", faction: HaulFaction.Hh) with
    { Uuid = "pyro", Size = HaulSize.Small };

    private static StarPosition At(string name, double gm) => new(name, name, StarSystem.Stanton, "Manmade", null, gm * 1e9, 0, 0, []);

    private RoutesViewModel Loops(RoutesSettings? settings = null, params HaulTemplate[] templates)
    {
        var model = Model(templates.Length > 0 ? templates : [EverusBulk, BaijiniBulk, PyroSmall], settings, positions: Stanton);
        model.NextCommand.Execute("view");
        model.NextCommand.Execute("view");
        return model;
    }

    // What the App does off the UI thread, here at once.
    private static void Compute(RoutesViewModel model) => model.ShowLoops(model.LoopInputs!, model.LoopInputs!.Run());

    [Fact]
    public void The_view_cycles_matrix_recipe_loops_map_and_back()
    {
        var model = Model([SeniorBulk]);

        model.NextCommand.Execute("view");
        model.NextCommand.Execute("view");
        (model.ViewLabel, model.IsLoops, model.IsRecipe, model.IsMatrix, model.IsMap).Should().Be(("Loops", true, false, false, false));
        (model.ShowsLoops, model.ShowsRecipe, model.ShowsMatrix, model.ShowsMap).Should().Be((true, false, false, false));

        model.NextCommand.Execute("view");
        (model.ViewLabel, model.IsMap, model.ShowsMap, model.IsLoops).Should().Be(("Map", true, true, false));
        model.NextCommand.Execute("view");
        model.ViewLabel.Should().Be("Matrix");
        model.PreviousCommand.Execute("view");
        model.ViewLabel.Should().Be("Map");
    }

    [Fact]
    public void The_loops_are_asked_for_with_a_ship_and_shown_when_they_come()
    {
        var model = Loops();
        List<LoopInputs> asked = [];
        model.LoopInputsChanged += (_, inputs) => asked.Add(inputs);
        model.LoopsNote.Should().Be("Loops: no ship");

        model.ShowShip(HullB);

        asked.Should().ContainSingle().Which.Should().BeSameAs(model.LoopInputs);
        model.LoopInputs!.Hub.Should().Be("Everus Harbor");
        model.LoopsNote.Should().Be("Loops: working them out …");
        Compute(model);
        model.LoopsNote.Should().BeNull();
        model.LoopRows.Select(r => r.Title).Should().Equal("Everus Harbor ring", "Baijini Point ring", "LEO ring from Everus Harbor");
    }

    [Fact]
    public void A_result_for_inputs_that_changed_since_is_dropped()
    {
        var model = Loops();
        model.ShowShip(HullB);
        var old = model.LoopInputs!;
        var result = old.Run();

        model.ShowShip(HullA);
        model.ShowLoops(old, result);

        model.LoopRows.Should().BeEmpty();
        model.LoopsNote.Should().Be("Loops: working them out …");
    }

    [Fact]
    public void A_row_reads_title_figures_and_structure()
    {
        var model = Loops();
        model.ShowShip(HullB);
        Compute(model);

        var everus = model.LoopRows.Single(r => r.Title == "Everus Harbor ring");
        everus.Figures.Should().Be("325k/loop · ~672k/h · 162k/landing · 12.0k/crate", "325,250 aUEC in 2 landings × 10 min + 27 crates × 20 s = 29 min");
        everus.Details.Should().Be("2 landings · 27 crates · 2 jumps (0 long) · travel – · templates");
        everus.Type.Should().Be("ring");
        everus.ToolTip.Should().StartWith("Everus Harbor → HUR-L1 → Everus Harbor\nBulk · Senior Rank - Medium Cargo Haul · 325,250 aUEC · 432 SCU");
        (everus.CanOpen, everus.Grey).Should().Be((true, false));
        model.LoopRows.Single(r => r.Title == "Baijini Point ring").Details.Should().Contain("travel 22.9 Gm");
        var leo = model.LoopRows.Single(r => r.Title.StartsWith("LEO", StringComparison.Ordinal));
        (leo.Figures, leo.Details, leo.Grey, leo.CanOpen).Should().Be(((string?)null, "needs scans at Everus Harbor", true, false));
        leo.Type.Should().Be("system");
    }

    [Fact]
    public void A_direct_row_carries_its_type()
    {
        var model = Loops(null, EverusBulk, EverusDirect);
        model.ShowShip(HullB);
        Compute(model);

        var direct = model.LoopRows.Single(r => r.Loop.Kind == LoopKind.Direct);
        direct.Type.Should().Be("direct");
        direct.Figures.Should().EndWith("/crate");
    }

    [Fact]
    public void The_sort_cycles_is_saved_and_the_times_from_the_settings_rank_without_a_new_computation()
    {
        var model = Loops();
        model.ShowShip(HullB);
        Compute(model);
        var asked = 0;
        model.LoopInputsChanged += (_, _) => asked++;

        model.SortLabel.Should().Be("Sort: ~aUEC/h");
        model.LoopRows.Select(r => r.Title).Take(2).Should().Equal("Everus Harbor ring", "Baijini Point ring");
        model.NextCommand.Execute("sort");
        model.SortLabel.Should().Be("Sort: aUEC/loop");
        model.LoopRows.Select(r => r.Title).Take(2).Should().Equal("Everus Harbor ring", "Baijini Point ring");
        _saved.Last().LoopsSort.Should().Be("loop");

        // Baijini's two long jumps weigh little when a jump is short, much when it is long.
        model.TimesText.Should().Be("10/7 min · 20 s · 4 min", "per landing at a station and on a surface (K21a)");
        model.PreviousCommand.Execute("sort");
        model.Follow(RoutesSettings.Default with { Times = new RoutesTimes(10, 20, 1) });
        model.TimesText.Should().Be("10/7 min · 20 s · 1 min");
        model.LoopRows.Select(r => r.Title).Take(2).Should().Equal("Everus Harbor ring", "Baijini Point ring");
        asked.Should().Be(0, "times and sort only rank");
    }

    [Fact]
    public void The_sort_cycles_through_four_and_a_restart_keeps_crate()
    {
        var model = Loops();
        model.ShowShip(HullB);
        Compute(model);

        string[] labels = [.. Enumerable.Range(0, 4).Select(_ =>
        {
            model.NextCommand.Execute("sort");
            return model.SortLabel;
        })];

        labels.Should().Equal("Sort: aUEC/loop", "Sort: aUEC/landing", "Sort: aUEC/crate", "Sort: ~aUEC/h");
        _saved.TakeLast(4).Select(s => s.LoopsSort).Should().Equal("loop", "landing", "crate", "hour");
        Loops(RoutesSettings.Default with { LoopsSort = "crate" }).SortLabel.Should().Be("Sort: aUEC/crate");
    }

    // --- Measured loop times (T13.6c, D127) ---

    // The loops with runs of the Everus ring that took minutes, finished every other day from Monday (23, 25, 27 Nov).
    private RoutesViewModel MeasuredEverus(RoutesSettings? settings, params double[] minutes)
    {
        var model = Loops(settings);
        model.ShowShip(HullB);
        Compute(model);
        model.ShowRuns(EverusRuns(model, minutes));
        return model;
    }

    private static RouteRun[] EverusRuns(RoutesViewModel model, params double[] minutes) => RunsOf(Row(model, "Everus Harbor ring").Loop, minutes);

    private static RouteRun[] RunsOf(LoopCandidate loop, params double[] minutes) =>
    [
        .. minutes.Select((m, i) => new RouteRun("run", Monday.AddDays(2 * i).AddMinutes(-m), null, Monday.AddDays(2 * i),
            loop.Start, loop.Kind, loop.System, loop.Landings, loop.Crates, loop.LongJumps, 325_250, 1, 1, 0, HullB.Id, loop.Stations)),
    ];

    [Fact]
    public void The_summary_counts_the_measured_loops_of_the_ship_and_tells_when_it_changes()
    {
        // Gate finding T13.6c: the settings window says under the switch why it changes nothing yet.
        var model = Loops();
        IMeasuredSummary summary = model;
        var changed = 0;
        summary.Changed += (_, _) => changed++;
        summary.Text.Should().BeEmpty("no ship, no line");

        model.ShowShip(HullB);
        Compute(model);
        summary.Text.Should().Be("No loop measured yet with MISC Hull B – finish a plan 3 times.");

        var everus = EverusRuns(model, 70, 80, 150);
        model.ShowRuns([.. everus, .. RunsOf(Row(model, "Baijini Point ring").Loop, 60, 70)]);
        summary.Text.Should().Be("1 loop measured with MISC Hull B", "two runs of Baijini don't count yet");

        model.ShowRuns([.. everus, .. RunsOf(Row(model, "Baijini Point ring").Loop, 60, 70, 80)]);
        summary.Text.Should().Be("2 loops measured with MISC Hull B");

        model.ShowShip(FrozenShips.Load("raft"));
        summary.Text.Should().Be("No loop measured yet with ARGO RAFT – finish a plan 3 times.", "the Hull B's runs measure nothing for the RAFT");
        changed.Should().Be(4, "once per new text");
    }

    private static LoopRowView Row(RoutesViewModel model, string title) => model.LoopRows.Single(r => r.Title == title);

    [Fact]
    public void A_loop_flown_three_times_ranks_by_the_median_of_its_runs_without_a_tilde()
    {
        var model = Loops();
        model.ShowShip(HullB);
        Compute(model);
        var asked = 0;
        model.LoopInputsChanged += (_, _) => asked++;

        model.ShowRuns(EverusRuns(model, 70, 80, 150));

        var everus = Row(model, "Everus Harbor ring");
        everus.Figures.Should().Be("325k/loop · 243k/h · 162k/landing · 12.0k/crate", "325,250 aUEC in a median 80 min, the slow 150 aside");
        everus.Details.Should().Be("2 landings · 27 crates · 2 jumps (0 long) · travel – · measured 3× · 1 h 20 min");
        everus.ToolTip.Should().EndWith("\nmeasured 3×, median 1 h 20 min: 2 h 30 min (27 Nov) · 1 h 20 min (25 Nov) · 1 h 10 min (23 Nov)");
        Row(model, "Baijini Point ring").Figures.Should().Contain("~", "a loop not flown stays on the model");
        model.LoopRows.Select(r => r.Title).Take(2).Should().Equal(["Baijini Point ring", "Everus Harbor ring"], "measured and model rows rank together");
        asked.Should().Be(0, "runs only rank");
    }

    [Fact]
    public void Switched_off_every_row_is_the_models_and_the_tool_tip_says_what_is_not_used()
    {
        var model = MeasuredEverus(RoutesSettings.Default with { UseMeasured = false }, 70, 80, 150);
        var asked = 0;
        model.LoopInputsChanged += (_, _) => asked++;

        var everus = Row(model, "Everus Harbor ring");
        everus.Figures.Should().Be("325k/loop · ~672k/h · 162k/landing · 12.0k/crate", "T13.4's figures");
        everus.Details.Should().Be("2 landings · 27 crates · 2 jumps (0 long) · travel – · templates");
        everus.ToolTip.Should().EndWith("\nmeasured 3× · 1 h 20 min – not used");
        model.LoopRows.Select(r => r.Title).Take(2).Should().Equal("Everus Harbor ring", "Baijini Point ring");

        model.Follow(RoutesSettings.Default);

        Row(model, "Everus Harbor ring").Figures.Should().Be("325k/loop · 243k/h · 162k/landing · 12.0k/crate", "on again at once");
        model.LoopRows.Select(r => r.Title).Take(2).Should().Equal("Baijini Point ring", "Everus Harbor ring");
        asked.Should().Be(0, "the switch only ranks");
    }

    [Fact]
    public void Two_runs_leave_the_row_on_the_model_and_say_how_many_are_needed()
    {
        var everus = Row(MeasuredEverus(null, 70, 80), "Everus Harbor ring");

        everus.Figures.Should().Be("325k/loop · ~672k/h · 162k/landing · 12.0k/crate");
        everus.Details.Should().EndWith("· templates");
        everus.ToolTip.Should().EndWith("\nmeasured 2× – 3 needed");
    }

    [Fact]
    public void The_times_from_the_settings_move_the_model_rows_and_leave_a_measured_one()
    {
        // U9: the sliders stay the model's; a measured row doesn't follow them.
        var model = MeasuredEverus(null, 70, 80, 150);
        var before = model.LoopRows.ToDictionary(r => r.Title, r => r.Figures);

        model.Follow(RoutesSettings.Default with { Times = new RoutesTimes(20, 20, 4) });

        Row(model, "Everus Harbor ring").Figures.Should().Be(before["Everus Harbor ring"]);
        Row(model, "Baijini Point ring").Figures.Should().NotBe(before["Baijini Point ring"]);
    }

    [Fact]
    public void Without_runs_a_row_names_no_measurement()
    {
        var model = Loops();
        model.ShowShip(HullB);
        Compute(model);

        model.LoopRows.Should().NotContain(r => r.ToolTip.Contains("measured", StringComparison.Ordinal));
    }

    [Fact]
    public void The_system_filter_shows_its_systems_loops()
    {
        var model = Loops();
        model.ShowShip(HullB);
        Compute(model);

        model.LoopRows.Should().OnlyContain(r => r.Loop.System == StarSystem.Stanton);
        model.NextCommand.Execute("system");
        model.LoopRows.Select(r => (r.Title, r.Figures)).Should().Equal(("Ruin Station ring", "– aUEC: no reward in the game data, a scan shows it"));
        model.LoopRows.Single().Details.Should().Contain("travel: Pyro").And.Contain("templates");
        model.NextCommand.Execute("system");
        model.LoopRows.Should().BeEmpty();
        model.LoopsNote.Should().Be("No loops for this system.");
    }

    [Fact]
    public void A_rows_click_shows_its_hubs_recipe_for_the_session_and_the_offer_check_stays_at_routes_hub()
    {
        // K1 of the T13.4 approval: the scan happens at routes.hub, whatever the recipe shows.
        var model = Loops(null, EverusBulk, EverusDirect, BaijiniBulk);
        model.ShowShip(HullB);
        Compute(model);
        var key = new ObservationKey(HaulContractor.Covalex, HaulRank.Senior, HaulSize.Small, true, 90_000, ["Gold"]);
        var scan = new ObservedScan(key, null, ["Everus Harbor"], [new ObservedDelivery("Green Glade Station", "Gold", 50)], Monday);
        var match = TemplateMatch.Find(Observation.Of(scan), [EverusBulk, EverusDirect, BaijiniBulk], Stanton);
        var atBaijini = RecipeFit.Of(match, Recipe.For(Board.For([EverusBulk, EverusDirect, BaijiniBulk], StarSystem.Stanton, "Stanton3", HaulRank.Master, null), HullB, ObservedEdges.Empty), HullB);
        atBaijini.Should().Be(new RecipeFit.FitsAs(RecipeKind.Direct), "Baijini's recipe would take it: this test tells the hubs apart");

        model.OpenLoopCommand.Execute(model.LoopRows.Single(r => r.Title == "Baijini Point ring"));

        (model.IsRecipe, model.HubLabel).Should().Be((true, "Hub: Baijini Point (from Loops)"));
        model.RecipeLines.Should().ContainSingle().Which.Should().Contain("300,000 aUEC");
        _saved.Should().BeEmpty("routes.hub stays");
        model.FitOf(scan).Should().Be(new RecipeFit.TooBig(100, CrateSize.Four, HullB.Name), "432 + 100 SCU at Everus");

        model.NextCommand.Execute("hub");
        model.HubLabel.Should().Be("Hub: Port Tressler", "the hub button goes on from the hub shown and saves");
        _saved.Select(s => s.Hub).Should().Equal("Port Tressler");
    }

    [Fact]
    public void A_row_without_a_recipe_is_only_marked_on_a_click_and_stays_in_the_loops()
    {
        // K4 of T13.6: before, such a click did nothing; now it chooses the loop "Start plan" starts.
        var model = Loops();
        model.ShowShip(HullB);
        Compute(model);

        model.OpenLoopCommand.Execute(model.LoopRows.Single(r => r.Title.StartsWith("LEO", StringComparison.Ordinal)));

        model.IsLoops.Should().BeTrue();
        model.HubLabel.Should().Be("Hub: Everus Harbor");
        model.LoopRows.Should().ContainSingle(r => r.Chosen).Which.Title.Should().StartWith("LEO");
    }

    [Fact]
    public void Start_plan_in_the_loops_starts_the_clicked_row_else_the_top_row_with_figures()
    {
        var model = Loops(null, EverusBulk, EverusDirect, BaijiniBulk);
        model.ShowShip(HullB);
        Compute(model);
        List<PlanStart> started = [];
        model.StartRequested += (_, start) => started.Add(start);
        var top = model.LoopRows.First(r => r.Loop.HasNumbers);

        (model.CanStartPlan, model.StartPlanToolTip).Should().Be((true, $"Start plan: {top.Title} – its contracts as placeholders in the Cargo tab"));
        model.StartPlanCommand.Execute(null);

        model.OpenLoopCommand.Execute(model.LoopRows.Single(r => r.Title.StartsWith("LEO", StringComparison.Ordinal)));
        (model.CanStartPlan, model.StartPlanToolTip).Should().Be((false, "Start plan: LEO ring from Everus Harbor – needs scans at Everus Harbor"));
        model.StartPlanCommand.CanExecute(null).Should().BeFalse();

        started.Should().ContainSingle().Which.Should().Be(new PlanStart(top.Loop, top.Title, ObservedEdges.Empty));
    }

    [Fact]
    public void Start_plan_in_the_recipe_starts_the_clicked_direct_at_the_hub_shown_else_that_hubs_ring()
    {
        var model = Loops(null, EverusBulk, EverusDirect, BaijiniBulk);
        model.ShowShip(HullB);
        Compute(model);
        List<PlanStart> started = [];
        model.StartRequested += (_, start) => started.Add(start);
        var direct = model.LoopRows.Single(r => r.Loop.Kind == LoopKind.Direct);

        model.OpenLoopCommand.Execute(direct);
        model.IsRecipe.Should().BeTrue();
        model.StartPlanCommand.Execute(null);

        model.NextCommand.Execute("hub");
        model.NextCommand.Execute("hub");
        model.HubLabel.Should().Be("Hub: Baijini Point");
        model.StartPlanCommand.Execute(null);

        started.Select(s => s.Name).Should().Equal(direct.Title, "Baijini Point ring");
        started[1].Loop.Kind.Should().Be(LoopKind.LocalRing);
    }

    // --- Shuttles (K20, D135) ---

    // Two ways back from HUR-L1 to Everus: a ring takes the better one, a shuttle both.
    private static readonly HaulTemplate EverusBack = JuniorBack with { Uuid = "everus-back" };

    private static readonly HaulTemplate EverusBackRookie = JuniorBack with { Uuid = "everus-back-rookie", Title = "Rookie Rank - Small Cargo Haul", Reward = 60_000 };

    private RoutesViewModel Shuttles(RoutesSettings? settings = null)
    {
        var model = Loops(settings, EverusBulk, EverusDirect, BaijiniBulk, EverusBack, EverusBackRookie);
        model.ShowShip(HullB);
        Compute(model);
        return model;
    }

    [Fact]
    public void A_shuttle_row_names_both_ends_and_carries_its_type()
    {
        var shuttle = Shuttles().LoopRows.Single(r => r.Loop.Kind == LoopKind.Shuttle);

        (shuttle.Title, shuttle.Type, shuttle.CanOpen).Should().Be(("Everus Harbor ⇄ HUR-L1", "shuttle", true));
        shuttle.Details.Should().StartWith("2 landings");
        shuttle.ToolTip.Should().StartWith("Everus Harbor → HUR-L1 → Everus Harbor\nBulk · Senior Rank - Medium Cargo Haul");
    }

    [Fact]
    public void A_shuttle_rows_click_shows_its_own_roles_in_the_recipe_and_start_plan_starts_it()
    {
        var model = Shuttles();
        List<PlanStart> started = [];
        model.StartRequested += (_, start) => started.Add(start);
        var shuttle = model.LoopRows.Single(r => r.Loop.Kind == LoopKind.Shuttle);

        model.OpenLoopCommand.Execute(shuttle);

        (model.IsRecipe, model.HubLabel).Should().Be((true, "Shuttle: Everus Harbor ⇄ HUR-L1 (from Loops)"));
        model.RecipeLines.Should().Equal(
            "Bulk · Senior Rank - Medium Cargo Haul · 325,250 aUEC · 41–432 SCU in 16s · HUR-L1",
            "Back · Junior Rank - Small Cargo Haul · 72,500 aUEC · 4–16 SCU in 4s · accept at HUR-L1",
            "Back · Rookie Rank - Small Cargo Haul · 60,000 aUEC · 4–16 SCU in 4s · accept at HUR-L1");
        model.RecipeSummary.Should().Be("Σ 325,250 out · +132,500 back = 457,750 aUEC · worst case 432/512 SCU in 27 crates · fits MISC Hull B");
        model.StartPlanCommand.Execute(null);
        started.Should().ContainSingle().Which.Should().Be(new PlanStart(shuttle.Loop, shuttle.Title, ObservedEdges.Empty));

        model.PreviousCommand.Execute("hub");
        model.NextCommand.Execute("hub");
        model.HubLabel.Should().Be("Hub: Everus Harbor", "the hub button ends the shuttle's view");
        model.RecipeLines.Should().Equal(
            ["Bulk · Senior Rank - Medium Cargo Haul · 325,250 aUEC · 41–432 SCU in 16s · HUR-L1",
            "Back · Junior Rank - Small Cargo Haul · 72,500 aUEC · 4–16 SCU in 4s · accept at HUR-L1"],
            "the hub's recipe again, which takes one way back per station");
    }

    // --- A row's own roles (B24): every kind but the hub's ring ---

    [Fact]
    public void A_direct_rows_click_shows_its_own_roles_in_the_recipe_and_the_hub_button_ends_them()
    {
        // B24 (Martin, 10 Dec): the direct opened the hub's recipe (bulk, smalls, ways back), Start plan took the direct.
        var model = Shuttles();
        List<PlanStart> started = [];
        model.StartRequested += (_, start) => started.Add(start);
        var direct = model.LoopRows.Single(r => r.Loop.Kind == LoopKind.Direct);

        model.OpenLoopCommand.Execute(direct);

        (model.IsRecipe, model.HubLabel).Should().Be((true, "Direct: Everus Harbor → HUR-L1 (from Loops)"));
        model.RecipeLines.Should().HaveCount(direct.Loop.Contracts.Count);
        model.RecipeLines.Where(l => !l.StartsWith("Back · ", StringComparison.Ordinal)).Should().ContainSingle()
            .Which.Should().StartWith("Direct · Senior Rank - Direct Small Cargo Haul · 90,000 aUEC");
        model.RecipeLines.Should().Contain(l => l.StartsWith("Back · ", StringComparison.Ordinal) && l.EndsWith("accept at HUR-L1", StringComparison.Ordinal));
        model.RecipeLines.Should().NotContain(l => l.StartsWith("Bulk · ", StringComparison.Ordinal), "the hub's bulk is not this row's");
        model.RecipeSummary.Should().StartWith("Σ 90,000 out · +");
        model.StartPlanCommand.Execute(null);
        started.Should().ContainSingle().Which.Should().Match<PlanStart>(s => s.Loop == direct.Loop && s.Name == direct.Title);

        model.PreviousCommand.Execute("hub");
        model.NextCommand.Execute("hub");
        model.HubLabel.Should().Be("Hub: Everus Harbor", "the hub button ends the row's view");
        model.RecipeLines[0].Should().StartWith("Bulk · ", "the hub's recipe again");
    }

    [Fact]
    public void A_LEO_rows_click_shows_its_own_roles_and_one_without_contracts_stays_only_marked()
    {
        var wide = T([], [], reward: 289_000, areaKey: "Stanton", title: "Senior Rank - Medium Cargo Haul") with { Uuid = "wide" };
        var model = Model([EverusBulk, BaijiniBulk, wide], observed: Seen(wide, HaulContractor.Covalex, 289_000, "Everus Harbor", "Baijini Point"), positions: Stanton);
        model.NextCommand.Execute("view");
        model.NextCommand.Execute("view");
        model.ShowShip(HullB);
        Compute(model);
        List<PlanStart> started = [];
        model.StartRequested += (_, start) => started.Add(start);
        var leo = model.LoopRows.Single(r => r.Loop.Kind == LoopKind.SystemWide);
        leo.Loop.HasNumbers.Should().BeTrue("a scan saw the system-wide contract leave Everus Harbor");

        model.OpenLoopCommand.Execute(leo);

        (model.IsRecipe, model.HubLabel).Should().Be((true, "LEO ring from Everus Harbor (from Loops)"));
        model.RecipeLines.Should().HaveCount(leo.Loop.Contracts.Count).And.Contain(l => l.Contains("289,000 aUEC", StringComparison.Ordinal));
        model.StartPlanCommand.Execute(null);
        started.Should().ContainSingle().Which.Loop.Should().Be(leo.Loop);
    }

    [Fact]
    public void A_Pyro_rows_click_shows_its_own_roles_and_the_hub_button_goes_back_to_a_Stanton_hub()
    {
        var back = T(["Checkmate"], ["Ruin Station"], reward: null, max: 20, contractor: HaulContractor.RedWind, system: StarSystem.Pyro, areaKey: "Solar",
            faction: HaulFaction.Hh) with
        { Uuid = "pyro-back", Size = HaulSize.Small };
        var model = Loops(null, EverusBulk, PyroSmall, back);
        model.ShowShip(HullB);
        Compute(model);
        model.NextCommand.Execute("system");
        List<PlanStart> started = [];
        model.StartRequested += (_, start) => started.Add(start);
        var shuttle = model.LoopRows.Single(r => r.Loop.Kind == LoopKind.Shuttle && r.Loop.Start == "Ruin Station");
        shuttle.CanOpen.Should().BeTrue();

        model.OpenLoopCommand.Execute(shuttle);

        (model.IsRecipe, model.SystemLabel, model.HubLabel).Should().Be((true, "Pyro", "Shuttle: Ruin Station ⇄ Checkmate (from Loops)"));
        model.RecipeNote.Should().BeNull("a row's roles need no Stanton hub");
        model.RecipeLines.Should().HaveCount(2);
        model.RecipeLines[0].Should().EndWith("Checkmate");
        model.RecipeLines[1].Should().StartWith("Back · ").And.EndWith("accept at Checkmate");
        model.StartPlanCommand.Execute(null);
        started.Should().ContainSingle().Which.Loop.Should().Be(shuttle.Loop);

        model.PreviousCommand.Execute("hub");
        model.NextCommand.Execute("hub");
        (model.SystemLabel, model.HubLabel).Should().Be(("Stanton", "Hub: Everus Harbor"));
        model.RecipeLines[0].Should().StartWith("Bulk · ");
    }

    [Fact]
    public void A_Pyro_ring_stays_only_marked()
    {
        var model = Loops();
        model.ShowShip(HullB);
        Compute(model);
        model.NextCommand.Execute("system");
        var ring = model.LoopRows.Single(r => r.Title == "Ruin Station ring");

        model.OpenLoopCommand.Execute(ring);

        (ring.CanOpen, model.IsLoops).Should().Be((false, true), "a ring shows its hub's recipe, and Pyro has none");
    }

    [Fact]
    public void The_type_filter_cycles_five_words_is_saved_but_not_as_all_and_start_plan_takes_its_top_row()
    {
        var model = Shuttles();

        model.TypeLabel.Should().Be("Type: all");
        model.LoopRows.Select(r => r.Type).Distinct().Should().BeEquivalentTo(["ring", "direct", "system", "shuttle"]);
        string[] labels = [.. Enumerable.Range(0, 5).Select(_ =>
        {
            model.NextCommand.Execute("type");
            model.LoopRows.Should().OnlyContain(r => model.TypeLabel == "Type: all" || model.TypeLabel == $"Type: {r.Type}");
            return model.TypeLabel;
        })];

        labels.Should().Equal("Type: ring", "Type: direct", "Type: system", "Type: shuttle", "Type: all");
        _saved.TakeLast(5).Select(s => s.LoopsType).Should().Equal("ring", "direct", "system", "shuttle", null);
        model.PreviousCommand.Execute("type");
        model.StartPlanToolTip.Should().Be("Start plan: Everus Harbor ⇄ HUR-L1 – its contracts as placeholders in the Cargo tab");
        Loops(RoutesSettings.Default with { LoopsType = "shuttle" }).TypeLabel.Should().Be("Type: shuttle", "a restart keeps it");
    }

    [Fact]
    public void Start_plan_waits_for_the_loops_and_says_where_there_is_none()
    {
        var model = Model([EverusBulk], positions: Stanton);
        model.NextCommand.Execute("view");
        model.ShowShip(HullB);

        (model.CanStartPlan, model.StartPlanToolTip).Should().Be((false, "Start plan: the loops are being worked out …"));
        Compute(model);
        model.CanStartPlan.Should().BeTrue();

        model.NextCommand.Execute("hub");
        (model.CanStartPlan, model.StartPlanToolTip).Should().Be((false, "Start plan: no loop starts at Seraphim Station"));
    }

    [Fact]
    public void Rank_hub_and_new_observations_ask_for_new_loops()
    {
        var model = Loops();
        model.ShowShip(HullB);
        List<LoopInputs> asked = [];
        model.LoopInputsChanged += (_, inputs) => asked.Add(inputs);

        model.NextCommand.Execute("rank");
        model.NextCommand.Execute("faction");
        model.NextCommand.Execute("hub");
        model.ShowObserved(ObservedEdges.Empty);
        model.Follow(model.LoopInputs is { } ? RoutesSettings.Default with { Rank = "junior" } : RoutesSettings.Default);

        asked.Select(a => (a.Rank, a.Faction, a.Hub)).Should().Equal(
            (HaulRank.Trainee, (HaulFaction?)null, "Everus Harbor"),
            (HaulRank.Trainee, HaulFaction.Hh, "Everus Harbor"),
            (HaulRank.Trainee, HaulFaction.Hh, "Seraphim Station"),
            (HaulRank.Trainee, HaulFaction.Hh, "Seraphim Station"),
            (HaulRank.Junior, (HaulFaction?)null, "Seraphim Station"));
    }

    [Fact]
    public void Without_hauling_data_the_tab_says_why_and_shows_no_matrix()
    {
        var none = new RoutesViewModel(new HaulingLoad.None("ships-2026.11.1 has no hauling data"), new ShipDataVersion(2026, 11, 1), RoutesSettings.Default, null);
        var unknown = new RoutesViewModel(new HaulingLoad.UnknownFormat("positions.json doesn't match"), Version, RoutesSettings.Default, null);

        none.HasData.Should().BeFalse();
        none.StatusText.Should().Be("No hauling data in ship data 2026.11.1 – update ship data");
        none.Rows.Should().BeEmpty();
        none.EmptyText.Should().BeNull();
        unknown.StatusText.Should().Be("The hauling data in ship data 2026.11.2 can't be used by this app – see cargoplan.log");
    }

    // --- T13.9: the hauling data after the first frame ---

    [Fact]
    public void Until_the_hauling_data_come_the_tab_says_so_in_one_line_and_asks_for_no_loops()
    {
        var model = new RoutesViewModel(Version, RoutesSettings.Default, _saved.Add);
        var asked = 0;
        model.LoopInputsChanged += (_, _) => asked++;

        model.ShowShip(HullB);

        model.StatusText.Should().Be(RoutesViewModel.LoadingText);
        (model.HasData, model.OffersStart, model.ShowsMatrix, model.ShowsLoops).Should().Be((false, false, false, false));
        model.Rows.Should().BeEmpty();
        (asked, model.LoopInputs).Should().Be((0, (LoopInputs?)null));
    }

    [Fact]
    public void The_late_data_show_what_a_start_with_them_shows_and_ask_for_the_loops_once()
    {
        var model = new RoutesViewModel(Version, RoutesSettings.Default, _saved.Add);
        List<LoopInputs> asked = [];
        model.LoopInputsChanged += (_, inputs) => asked.Add(inputs);
        List<string?> told = [];
        model.PropertyChanged += (_, e) => told.Add(e.PropertyName);
        model.ShowShip(HullB);
        var observed = Seen(EverusBulk, HaulContractor.Covalex, 100_000, "Everus Harbor", "Baijini Point");

        model.Load(new HaulingLoad.Loaded(new HaulingData([EverusBulk, BaijiniBulk, PyroSmall], Stanton), []), observed);

        var atOnce = Model([EverusBulk, BaijiniBulk, PyroSmall], observed: observed, positions: Stanton);
        atOnce.ShowShip(HullB);
        (model.HasData, model.StatusText).Should().Be((true, (string?)null));
        model.Columns.Should().Equal(atOnce.Columns);
        model.Rows.Select(r => (r.Pickup, string.Join("|", r.Cells.Select(c => c?.Text)))).Should()
            .Equal(atOnce.Rows.Select(r => (r.Pickup, string.Join("|", r.Cells.Select(c => c?.Text)))));
        asked.Should().ContainSingle().Which.Should().BeSameAs(model.LoopInputs);
        model.LoopInputs!.Edges.Should().BeSameAs(observed);
        told.Should().Contain([nameof(RoutesViewModel.StatusText), nameof(RoutesViewModel.HasData), nameof(RoutesViewModel.ShowsMatrix), nameof(RoutesViewModel.OffersStart)]);
    }

    [Fact]
    public void Late_data_that_fail_say_why_as_a_start_without_them()
    {
        var none = new RoutesViewModel(new ShipDataVersion(2026, 11, 1), RoutesSettings.Default, null);
        var unknown = new RoutesViewModel(Version, RoutesSettings.Default, null);

        none.Load(new HaulingLoad.None("ships-2026.11.1 has no hauling data"), ObservedEdges.Empty);
        unknown.Load(new HaulingLoad.UnknownFormat("hauling-templates.json doesn't match"), ObservedEdges.Empty);

        (none.HasData, none.StatusText).Should().Be((false, "No hauling data in ship data 2026.11.1 – update ship data"));
        unknown.StatusText.Should().Be("The hauling data in ship data 2026.11.2 can't be used by this app – see cargoplan.log");
    }
}
