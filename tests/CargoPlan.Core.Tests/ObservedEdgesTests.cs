using CargoPlan.Core.Models;
using CargoPlan.Core.Routing;
using static CargoPlan.Core.Tests.TemplateFixtures;

namespace CargoPlan.Core.Tests;

/// <summary>Observed edges and rewards (T13.3, design §8.3), and how the port matrix shows them. Built templates (A10).</summary>
public sealed class ObservedEdgesTests
{
    private const string Everus = "Everus Harbor";
    private const string Baijini = "Baijini Point";
    private const string Tressler = "Port Tressler";
    private const string Seraphim = "Seraphim Station";
    private const string L1 = "HUR-L1 Green Glade Station";

    private static readonly DateTime Monday = new(2026, 11, 23, 10, 0, 0, DateTimeKind.Utc);

    private static readonly Positions Places = new(
    [
        .. new[] { Everus, Baijini, Tressler, Seraphim, L1 }.Select(n => Position(n, StarSystem.Stanton)),
        .. new[] { "Ruin Station", "Checkmate" }.Select(n => Position(n, StarSystem.Pyro)),
    ]);

    // Design §8.6: Senior Medium 289,000 Tin from Everus to Baijini, Port Tressler and Seraphim; the data name no place.
    private static readonly HaulTemplate SystemWide = T([], [], reward: 289_000, areaKey: "Stanton", shape: HaulShape.SingleToMulti, stops: 3,
        legs: [Leg("Tin", 41, 144), Leg("Tin", 41, 144), Leg("Tin", 41, 144)]);

    private static readonly ObservationKey Tin = new(HaulContractor.Covalex, HaulRank.Senior, HaulSize.Medium, false, 289_000, ["Tin"]);

    private static readonly RouteFilter Stellar = RouteFilter.Default;

    [Fact]
    public void A_matched_observation_gives_its_template_an_edge_per_pickup_and_drop_off()
    {
        var edges = ObservedEdges.From(Seen(Scan(Tin, [Everus], (Baijini, "Tin", 113), (Tressler, "Tin", 129), (Seraphim, "Tin", 91))), [SystemWide], Places);

        edges.Of(SystemWide).Should().BeEquivalentTo(
        [
            new ObservedEdge(Everus, Baijini, 1, Monday),
            new ObservedEdge(Everus, Tressler, 1, Monday),
            new ObservedEdge(Everus, Seraphim, 1, Monday),
        ]);
        (edges.Matched, edges.Ambiguous, edges.None).Should().Be((1, 0, 0));
    }

    // K21a (D136): one key on four planets (Rookie Direct XS Quartz for 50,250). Scanned on Hurston and on microTech it is
    // one observation (the key has no area), and its places lie in two areas: each area's places go to that area's template.
    [Fact]
    public void A_planetary_observation_over_two_areas_gives_each_areas_template_its_own_edges()
    {
        var hurston = T([], [], reward: 50_250, rank: HaulRank.Rookie, size: HaulSize.Xs, direct: true, areaKey: "Stanton1",
            type: HaulMissionType.Planetary, legs: [Leg("Quartz", 6, 12, CrateSize.Two)]);
        var microTech = hurston with { Uuid = "microTech", AreaKey = "Stanton4" };
        var key = new ObservationKey(HaulContractor.Covalex, HaulRank.Rookie, HaulSize.Xs, true, 50_250, ["Quartz"]);
        var seen = new Observations([Observation.Of(Delivered(key, [PlanetsTests.Lorville], (PlanetsTests.Ita, "Quartz", 10)))
            .With(Delivered(key, [PlanetsTests.NewBabbage], (PlanetsTests.Tressler, "Quartz", 12)))]);

        var edges = ObservedEdges.From(seen, [hurston, microTech], PlanetsTests.World);

        edges.Of(hurston).Should().BeEquivalentTo([new ObservedEdge(PlanetsTests.Lorville, PlanetsTests.Ita, 2, Monday)]);
        edges.Of(microTech).Should().BeEquivalentTo([new ObservedEdge(PlanetsTests.NewBabbage, PlanetsTests.Tressler, 2, Monday)]);
        (edges.Matched, edges.Ambiguous, edges.None).Should().Be((1, 0, 0), "one observation, matched in both its areas");
        TemplateMatch.Find(seen.Entries[0], [hurston, microTech], PlanetsTests.World).Should().BeOfType<MatchResult.None>("as a whole it lies in two areas");
    }

    // B23 (D121 addendum): Martin scanned the microTech offers at Covalex Distribution Centre S4DC05 on the surface; the card
    // reads "from a freight elevator at Port Tressler above microTech". The text decides, not where it was scanned (no
    // observation keeps that): the empty pickup side is the area's hub, the edge starts there, and the surface does not pass.
    [Fact]
    public void A_planetary_offer_scanned_on_the_surface_is_an_edge_from_the_hub_its_text_names()
    {
        var quartz = T([], [PlanetsTests.NewBabbage], reward: 50_250, rank: HaulRank.Rookie, size: HaulSize.Xs, direct: true, areaKey: "Stanton4",
            type: HaulMissionType.Planetary, legs: [Leg("Quartz", 6, 12, CrateSize.Two)]);
        var key = new ObservationKey(HaulContractor.Covalex, HaulRank.Rookie, HaulSize.Xs, true, 50_250, ["Quartz"]);

        var fromHub = ObservedEdges.From(Seen(Scan(key, [Tressler], (PlanetsTests.NewBabbage, "Quartz", 10))), [quartz], PlaceMatchTests.World);
        var fromSurface = ObservedEdges.From(
            Seen(Scan(key, ["Covalex Distribution Centre S4DC05"], (PlanetsTests.NewBabbage, "Quartz", 10))), [quartz], PlaceMatchTests.World);

        fromHub.Of(quartz).Should().BeEquivalentTo([new ObservedEdge(Tressler, PlanetsTests.NewBabbage, 1, Monday)]);
        (fromSurface.Matched, fromSurface.None).Should().Be((0, 1), "the pickup is the hub, the surface is in no pool");
    }

    // K21c (D138): the same for a local key (Junior Direct Small Stims for 52,500 is local on Hurston and on microTech).
    [Fact]
    public void A_local_observation_over_two_areas_gives_each_areas_template_its_own_edges()
    {
        var hurston = T([], [], reward: 52_500, rank: HaulRank.Junior, size: HaulSize.Small, direct: true, areaKey: "Stanton1",
            type: HaulMissionType.Local, legs: [Leg("Stims", 8, 16, CrateSize.Four)]);
        var microTech = hurston with { Uuid = "microTech", AreaKey = "Stanton4" };
        var key = new ObservationKey(HaulContractor.Covalex, HaulRank.Junior, HaulSize.Small, true, 52_500, ["Stims"]);
        var seen = new Observations([Observation.Of(Delivered(key, [PlanetsTests.Lorville], (PlanetsTests.Ita, "Stims", 10)))
            .With(Delivered(key, [PlanetsTests.NewBabbage], (PlanetsTests.Tressler, "Stims", 12)))]);

        var edges = ObservedEdges.From(seen, [hurston, microTech], PlanetsTests.World);

        edges.Of(hurston).Should().BeEquivalentTo([new ObservedEdge(PlanetsTests.Lorville, PlanetsTests.Ita, 2, Monday)]);
        edges.Of(microTech).Should().BeEquivalentTo([new ObservedEdge(PlanetsTests.NewBabbage, PlanetsTests.Tressler, 2, Monday)]);
        (edges.Matched, edges.Ambiguous, edges.None).Should().Be((1, 0, 0));
    }

    [Fact]
    public void A_stellar_key_of_two_local_blocks_seen_at_both_hubs_stays_unmatched_as_before()
    {
        // Each half would match its block; the whole lies outside both pools. K21a splits only for planetary templates.
        var hurston = T([], [PlanetsTests.L1], reward: 60_000, legs: [Leg("Quartz", 1, 64)]);
        var microTech = hurston with { Uuid = "microTech-local", AreaKey = "Stanton4", DropoffPool = [PlanetsTests.NewBabbage] };
        var key = new ObservationKey(HaulContractor.Covalex, HaulRank.Senior, HaulSize.Medium, false, 60_000, ["Quartz"]);
        var seen = new Observations([Observation.Of(Delivered(key, [PlanetsTests.Everus], (PlanetsTests.L1, "Quartz", 10)))
            .With(Delivered(key, [PlanetsTests.Tressler], (PlanetsTests.NewBabbage, "Quartz", 12)))]);

        var edges = ObservedEdges.From(seen, [hurston, microTech], PlanetsTests.World);

        (edges.Of(hurston).Count, edges.Of(microTech).Count).Should().Be((0, 0));
        (edges.Matched, edges.Ambiguous, edges.None).Should().Be((0, 0, 1));
    }

    [Fact]
    public void A_stellar_observation_over_two_areas_is_never_split()
    {
        // The system-wide Tin goes from Everus (Hurston) to Baijini, Tressler and Seraphim: matched whole, as before.
        var edges = ObservedEdges.From(Seen(Scan(Tin, [PlanetsTests.Everus], (PlanetsTests.Baijini, "Tin", 113), (PlanetsTests.Tressler, "Tin", 129), (PlanetsTests.Seraphim, "Tin", 91))),
            [SystemWide], PlanetsTests.World);

        edges.Of(SystemWide).Should().HaveCount(3);
        (edges.Matched, edges.Ambiguous, edges.None).Should().Be((1, 0, 0));
    }

    [Fact]
    public void A_system_wide_template_leaves_the_line_below_the_matrix_once_observed()
    {
        var before = PortMatrix.Build([SystemWide], Stellar);
        var after = PortMatrix.Build([SystemWide], Stellar,
            ObservedEdges.From(Seen(Scan(Tin, [Everus], (Baijini, "Tin", 113), (Tressler, "Tin", 129), (Seraphim, "Tin", 91))), [SystemWide], Places));

        before.WithoutPlace.Should().Be(1);
        after.WithoutPlace.Should().Be(0);
        after.Cell(Everus, Baijini)!.Should().Match<PortCell>(c => c.Count == 1 && c.RewardSum == 289_000 && c.Observed);
        after.Pickups.Should().Equal(Everus);
        after.Dropoffs.Should().Equal(Seraphim, Baijini, Tressler);
    }

    [Fact]
    public void An_observed_pair_of_the_pools_marks_the_template_there_and_nowhere_else()
    {
        var local = T([], [L1, Baijini], reward: 50_500, rank: HaulRank.Rookie, direct: true, legs: [Leg("Iron (Ore)", 80, 112, CrateSize.Eight)]);
        var key = new ObservationKey(HaulContractor.Covalex, HaulRank.Rookie, HaulSize.Medium, true, 50_500, ["Iron (Ore)"]);

        var matrix = PortMatrix.Build([local], Stellar, ObservedEdges.From(Seen(Scan(key, [Everus], (L1, "Iron (Ore)", 94))), [local], Places));

        matrix.Cell(Everus, L1)!.Observed.Should().BeTrue();
        matrix.Cell(Everus, L1)!.Count.Should().Be(1, "the observed pair is the pool's, not a second entry");
        matrix.Cell(Everus, Baijini)!.Observed.Should().BeFalse();
    }

    [Fact]
    public void Faction_twins_share_the_observation_and_its_reward()
    {
        var hh = T(["Checkmate"], ["Ruin Station"], reward: null, contractor: HaulContractor.RedWind, rank: HaulRank.Member, system: StarSystem.Pyro,
            areaKey: "Solar", faction: HaulFaction.Hh, legs: [Leg("Carbon", 25, 175, CrateSize.Eight)]);
        var cfp = hh with { Uuid = "cfp", Faction = HaulFaction.Cfp };
        var key = new ObservationKey(HaulContractor.RedWind, HaulRank.Member, HaulSize.Medium, null, 532_500, ["Carbon"]);
        var earlier = new ObservationKey(HaulContractor.RedWind, HaulRank.Member, HaulSize.Medium, null, 500_000, ["Carbon"]);

        var edges = ObservedEdges.From(
            Seen(Scan(earlier, ["Checkmate"], ("Ruin Station", "Carbon", 90)) with { LastUtc = Monday.AddDays(-1) }, Scan(key, ["Checkmate"], ("Ruin Station", "Carbon", 80))),
            [hh, cfp], Places);

        edges.RewardOf(hh).Should().Be(532_500, "the last reward seen");
        edges.RewardOf(cfp).Should().Be(532_500);
        var cell = PortMatrix.Build([hh, cfp], RouteFilter.Default with { System = StarSystem.Pyro }, edges).Cell("Checkmate", "Ruin Station")!;
        cell.RewardSum.Should().Be(1_065_000);
        cell.UnknownRewards.Should().Be(0);
        PortMatrix.Build([hh, cfp], RouteFilter.Default with { System = StarSystem.Pyro, Faction = HaulFaction.Hh }, edges)
            .Cell("Checkmate", "Ruin Station")!.RewardSum.Should().Be(532_500, "the faction filter shows the player's side");
    }

    [Fact]
    public void A_Covalex_reward_stays_the_datas()
    {
        var key = new ObservationKey(HaulContractor.Covalex, HaulRank.Senior, HaulSize.Medium, false, 289_000, ["Tin"]);

        ObservedEdges.From(Seen(Scan(key, [Everus], (Baijini, "Tin", 113), (Tressler, "Tin", 129), (Seraphim, "Tin", 91))), [SystemWide], Places)
            .RewardOf(SystemWide).Should().BeNull("the data know it");
    }

    [Fact]
    public void Templates_ambiguous_beyond_the_faction_or_none_add_nothing()
    {
        var twin = SystemWide with { Uuid = "twin", Legs = [.. SystemWide.Legs] };
        var unknown = Tin with { Reward = 1 };

        var edges = ObservedEdges.From(
            Seen(Scan(Tin, [Everus], (Baijini, "Tin", 113), (Tressler, "Tin", 129), (Seraphim, "Tin", 91)), Scan(unknown, [Everus], (Baijini, "Tin", 50))),
            [SystemWide, twin], Places);

        edges.Of(SystemWide).Should().BeEmpty();
        (edges.Matched, edges.Ambiguous, edges.None).Should().Be((0, 1, 1));
        edges.Unmatched.Should().ContainSingle("the one none, with its reason for the start's log line (T13.4 acceptance)")
            .Which.Should().Match<(ObservationKey Key, string Reason)>(u => u.Key == unknown && u.Reason.Length > 0);
    }

    [Fact]
    public void A_place_no_position_answers_to_makes_no_edge()
    {
        var edges = ObservedEdges.From(Seen(Scan(Tin, [Everus], (Baijini, "Tin", 113), ("Bajini Pt", "Tin", 129), (Seraphim, "Tin", 91))), [SystemWide], Places);

        edges.Of(SystemWide).Select(e => e.To).Should().Equal(Baijini, Seraphim);
    }

    [Fact]
    public void A_matched_template_knows_the_bands_its_scans_saw()
    {
        var edges = ObservedEdges.From(
            Seen(Scan(Tin, [Everus], (Baijini, "Tin", 113), (Tressler, "Tin", 129), (Seraphim, "Tin", 91))), [SystemWide], Places);

        edges.ScuOf(SystemWide).Should().Equal(new ScuBand("Tin", 91, 129));
        ObservedEdges.Empty.ScuOf(SystemWide).Should().BeNull("never observed");
    }

    [Fact]
    public void Faction_twins_share_the_bands()
    {
        var hh = T(["Checkmate"], ["Ruin Station"], reward: null, contractor: HaulContractor.RedWind, rank: HaulRank.Member, system: StarSystem.Pyro,
            areaKey: "Solar", faction: HaulFaction.Hh, legs: [Leg("Carbon", 25, 175, CrateSize.Eight)]);
        var cfp = hh with { Uuid = "cfp", Faction = HaulFaction.Cfp };
        var key = new ObservationKey(HaulContractor.RedWind, HaulRank.Member, HaulSize.Medium, null, 532_500, ["Carbon"]);

        var edges = ObservedEdges.From(Seen(Scan(key, ["Checkmate"], ("Ruin Station", "Carbon", 80))), [hh, cfp], Places);

        edges.ScuOf(hh).Should().Equal(new ScuBand("Carbon", 80, 80));
        edges.ScuOf(cfp).Should().Equal(new ScuBand("Carbon", 80, 80));
    }

    [Fact]
    public void An_ambiguous_observation_gives_no_bands()
    {
        var twin = SystemWide with { Uuid = "twin", Legs = [.. SystemWide.Legs] };

        ObservedEdges.From(Seen(Scan(Tin, [Everus], (Baijini, "Tin", 113))), [SystemWide, twin], Places)
            .ScuOf(SystemWide).Should().BeNull();
    }

    private static Observations Seen(params Observation[] entries) => new(entries);

    private static Observation Scan(ObservationKey key, string[] pickups, params (string Destination, string Commodity, int Scu)[] deliveries) =>
        Observation.Of(Delivered(key, pickups, deliveries));

    private static ObservedScan Delivered(ObservationKey key, string[] pickups, params (string Destination, string Commodity, int Scu)[] deliveries) =>
        new(key, null, pickups, [.. deliveries.Select(d => new ObservedDelivery(d.Destination, d.Commodity, d.Scu))], Monday);

    private static StarPosition Position(string name, StarSystem system) => new(name, name, system, "Manmade", null, 0, 0, 0, []);
}
