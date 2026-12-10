using CargoPlan.Core.Models;
using CargoPlan.Core.Routing;
using static CargoPlan.Core.Tests.PlanetsTests;
using static CargoPlan.Core.Tests.TemplateFixtures;

namespace CargoPlan.Core.Tests;

/// <summary>
/// Planetary contracts in the planner (K21a, D136): a direct run and a shuttle from where they pick up, a pool side only
/// up to five places (else where the scans saw them), never in a hub's ring or the LEO ring; at the hub a section of the
/// recipe of their own, an offer checked against it, a custom route that starts at the outpost. The places are
/// PlanetsTests' (A10): Lorville a landing zone, Ita a moon, Ruptura an outpost, all on Hurston, the area Stanton1.
/// </summary>
public sealed class PlanetaryLoopsTests
{
    private static readonly DateTime Monday = new(2026, 12, 7, 10, 0, 0, DateTimeKind.Utc);

    private static readonly Ship HullB = FrozenShips.Load("hull_b");

    // Quartz on Hurston; each template its own reward, so a scan's key names one.
    private static HaulTemplate Planetary(
        string[] pickups, string[] dropoffs, long reward, bool direct = true, HaulSize size = HaulSize.Small, int maxScu = 32,
        CrateSize crate = CrateSize.Four, HaulShape shape = HaulShape.AToB, int stops = 1, string area = "Stanton1") =>
        T(pickups, dropoffs, reward, size: size, direct: direct, type: HaulMissionType.Planetary, shape: shape, stops: stops, areaKey: area,
            legs: [Leg("Quartz", 1, maxScu, crate)]);

    // A stellar bulk from Everus Harbor (the hub for its empty pickup pool, D121) to HUR-L1.
    private static HaulTemplate Bulk(int maxScu = 128) => T([], [L1], 200_000, legs: [Leg("Gold", 1, maxScu)]);

    // What scans saw, matched as the app matches them: each template once from a place to others.
    private static ObservedEdges Seen(IReadOnlyList<HaulTemplate> templates, params (HaulTemplate Template, string From, string[] To)[] scans) =>
        ObservedEdges.From(
            new Observations(
            [
                .. scans.Select(s => Observation.Of(new ObservedScan(
                    new ObservationKey(HaulContractor.Covalex, s.Template.Rank, s.Template.Size, s.Template.Direct, s.Template.Reward!.Value, ["Quartz"]),
                    null,
                    [s.From],
                    [.. s.To.Select(to => new ObservedDelivery(to, "Quartz", s.Template.Legs[0].MaxScu / s.To.Length))],
                    Monday))),
            ]),
            templates,
            World);

    private static IReadOnlyList<LoopCandidate> LoopsOf(IReadOnlyList<HaulTemplate> templates, ObservedEdges edges) =>
        Loops.For(templates, World, edges, HullB, HaulRank.Senior, null, Everus);

    private static IEnumerable<LoopCandidate> With(IEnumerable<LoopCandidate> loops, HaulTemplate template) =>
        loops.Where(l => l.Contracts.Any(c => c.Template.Uuid == template.Uuid));

    // --- Loops (P5) ---

    [Fact]
    public void A_planetary_direct_a_scan_saw_from_a_landing_zone_runs_from_there_with_its_surface_landings_and_the_travel_from_routes_hub()
    {
        var quartz = Planetary([], [], 40_000);

        var run = With(LoopsOf([quartz], Seen([quartz], (quartz, Lorville, [Ita]))), quartz).Should().ContainSingle().Subject;

        (run.Kind, run.Start).Should().Be((LoopKind.Direct, Lorville));
        run.Stations.Should().Equal(Ita);
        run.SurfaceLandings.Should().Be(2, "Lorville is a landing zone, Ita a moon");
        run.TravelGm.Should().Be(Positions.DistanceGm(World.Find(StarSystem.Stanton, Everus)!, World.Find(StarSystem.Stanton, Lorville)!));
    }

    [Fact]
    public void A_way_back_of_the_area_rides_along_and_both_ways_make_shuttles()
    {
        var quartz = Planetary([], [], 40_000);
        var back = Planetary([Ita], [Lorville, Ruptura], 30_000, direct: false);

        var loops = With(LoopsOf([quartz, back], Seen([quartz, back], (quartz, Lorville, [Ita]))), quartz).ToList();

        loops.Single(l => l.Kind == LoopKind.Direct).Contracts.Select(c => (c.Template.Uuid, c.Kind, c.AcceptAt))
            .Should().Equal((quartz.Uuid, RecipeKind.Direct, (string?)null), (back.Uuid, RecipeKind.Return, Ita));
        loops.Where(l => l.Kind == LoopKind.Shuttle).Select(l => (l.Start, l.Stations[0])).Should().BeEquivalentTo([(Lorville, Ita), (Ita, Lorville)]);
    }

    [Theory]
    [InlineData(5, true)]
    [InlineData(6, false)]
    public void A_drop_off_pool_counts_up_to_five_places_a_larger_one_only_where_a_scan_saw_it(int places, bool row)
    {
        var quartz = Planetary([Ruptura], [.. new[] { L1, L2, L3, L4, L5, Ita }.Take(places)], 40_000);

        With(LoopsOf([quartz], ObservedEdges.Empty), quartz).Any(l => l.Kind == LoopKind.Direct && l.Start == Ruptura).Should().Be(row);
    }

    [Fact]
    public void A_pickup_pool_of_six_places_starts_nowhere_until_a_scan_saw_one()
    {
        var quartz = Planetary([L1, L2, L3, L4, L5, Ruptura], [Ita], 40_000);

        With(LoopsOf([quartz], ObservedEdges.Empty), quartz).Should().BeEmpty();
        With(LoopsOf([quartz], Seen([quartz], (quartz, Ruptura, [Ita]))), quartz).Should().ContainSingle().Which.Start.Should().Be(Ruptura);
    }

    [Theory]
    [InlineData(new[] { Ita }, true)]
    [InlineData(new[] { Ita, Ruptura }, false)]
    public void A_multi_stop_contract_whose_many_side_is_one_place_shuttles_there(string[] dropoffs, bool shuttle)
    {
        // As the data's six single-to-multi ones to Clio or Lyria alone: every stop the one place.
        var tin = Planetary([Lorville], dropoffs, 45_000, direct: false, shape: HaulShape.SingleToMulti, stops: 2);
        var back = Planetary([Ita], [Lorville], 30_000, direct: false);

        With(LoopsOf([tin, back], ObservedEdges.Empty), tin).Any(l => l.Kind == LoopKind.Shuttle && l.Start == Lorville && l.Stations[0] == Ita)
            .Should().Be(shuttle);
    }

    [Fact]
    public void A_planetary_contract_from_the_hub_is_a_run_of_its_own_never_in_the_hubs_ring_or_the_LEO_ring()
    {
        var bulk = Bulk();
        var quartz = Planetary([], [], 40_000);

        var loops = LoopsOf([bulk, quartz], Seen([bulk, quartz], (quartz, Everus, [Lorville])));

        loops.Single(l => l.Kind == LoopKind.LocalRing && l.Start == Everus).Contracts.Should().ContainSingle().Which.Template.Should().Be(bulk);
        loops.Single(l => l.Kind == LoopKind.SystemWide).Contracts.Should().BeEmpty();
        var run = With(loops, quartz).Should().ContainSingle().Subject;
        (run.Kind, run.Start, run.Stations[0], run.SurfaceLandings).Should().Be((LoopKind.Direct, Everus, Lorville, 1));
    }

    // --- Recipe (P7) and the offer (P8) ---

    [Fact]
    public void The_hubs_recipe_has_a_planetary_section_from_what_the_scans_saw_leave_the_hub_and_the_rest_stays()
    {
        var bulk = Bulk();
        var quartz = Planetary([], [], 40_000);
        var board = Board.For([bulk, quartz], StarSystem.Stanton, "Stanton1", HaulRank.Senior, null);
        var without = Recipe.For(board with { Templates = [bulk] }, HullB, ObservedEdges.Empty);

        var recipe = Recipe.For(board, HullB, Seen([bulk, quartz], (quartz, Everus, [Lorville])));

        recipe.Planetary.Should().ContainSingle().Which.Should().Match<RecipeRole>(r => r.Template == quartz && r.Destinations.SequenceEqual(new[] { Lorville }));
        recipe.Outbound.Should().BeEquivalentTo(without.Outbound, o => o.WithStrictOrdering());
        recipe.Returns.Should().BeEquivalentTo(without.Returns, o => o.WithStrictOrdering());
        (recipe.RewardSum, recipe.ReturnSum).Should().Be((without.RewardSum, without.ReturnSum));
        Recipe.For(board, HullB, ObservedEdges.Empty).Planetary.Should().BeEmpty("both its sides are empty, no hub: only scans bring it there");
    }

    // B23 (D121 addendum, D136 addendum): an empty side beside a pool is the area's hub, so these run without a scan.
    [Fact]
    public void A_planetary_contract_with_an_empty_side_beside_a_pool_runs_from_or_to_its_areas_hub_without_a_scan()
    {
        var quartz = Planetary([], [Lorville], 40_000);
        var back = Planetary([Lorville], [], 30_000);

        var loops = LoopsOf([quartz, back], ObservedEdges.Empty);

        loops.Single(l => l.Kind == LoopKind.Direct && l.Start == Everus).Contracts[0].Template.Should().Be(quartz);
        loops.Single(l => l.Kind == LoopKind.Direct && l.Start == Everus).Stations.Should().Equal(Lorville);
        loops.Single(l => l.Kind == LoopKind.Direct && l.Start == Lorville).Contracts[0].Template.Should().Be(back);
        loops.Where(l => l.Kind == LoopKind.Shuttle).Select(l => (l.Start, l.Stations[0])).Should().BeEquivalentTo([(Everus, Lorville), (Lorville, Everus)]);
    }

    [Fact]
    public void The_hubs_recipe_has_a_planetary_section_from_an_empty_pickup_beside_a_pool_without_a_scan()
    {
        var quartz = Planetary([], [Lorville], 40_000);
        var board = Board.For([Bulk(), quartz], StarSystem.Stanton, "Stanton1", HaulRank.Senior, null);

        Recipe.For(board, HullB, ObservedEdges.Empty).Planetary.Should().ContainSingle()
            .Which.Should().Match<RecipeRole>(r => r.Template == quartz && r.Destinations.SequenceEqual(new[] { Lorville }));
    }

    [Fact]
    public void A_planetary_offer_is_checked_against_the_planetary_section_never_against_the_stellar_roles()
    {
        // Hull B (512): the stellar bulk of 448 and a small of 384 don't; the planetary direct of 32 and the small do.
        var bulk = Bulk(448);
        var quartz = Planetary([], [], 40_000);
        var ore = Planetary([], [], 90_000, direct: false, maxScu: 384, crate: CrateSize.Sixteen);
        var board = Board.For([bulk, quartz, ore], StarSystem.Stanton, "Stanton1", HaulRank.Senior, null);
        var recipe = Recipe.For(board, HullB, Seen([bulk, quartz, ore], (quartz, Everus, [Lorville])));

        RecipeFit.Of(new MatchResult.Matched(quartz), recipe, HullB).Should().Be(new RecipeFit.FitsAs(RecipeKind.Direct));
        RecipeFit.Of(new MatchResult.Matched(ore), recipe, HullB, [Lorville]).Should().Be(new RecipeFit.FitsAs(RecipeKind.Small));
        RecipeFit.Of(new MatchResult.Matched(ore with { MissionType = HaulMissionType.Stellar }), recipe, HullB, [Lorville])
            .Should().BeOfType<RecipeFit.TooBig>("as a stellar one it would go on top of the bulk");
    }

    // --- Custom route (P9) ---

    [Fact]
    public void A_custom_route_takes_the_areas_planetary_contracts_and_starts_at_the_outpost_of_the_first()
    {
        var quartz = Planetary([Ruptura], [Ita], 40_000);
        var elsewhere = Planetary([NewBabbage], [Tressler], 40_000, area: "Stanton4");
        var bulk = Bulk();
        var plan = CustomPlan.Empty(StarSystem.Stanton, "Stanton1");
        var context = new CustomContext(StarSystem.Stanton, World, ObservedEdges.Empty, HullB, null);

        plan.Offer(new CustomPick(Ruptura, Ita, quartz), context).Offer.Should().Be(CustomOffer.Fits);
        plan.Offer(new CustomPick(NewBabbage, Tressler, elsewhere), context).Offer.Should().Be(CustomOffer.DifferentBoard);

        var surface = plan.Add(new CustomPick(Ruptura, Ita, quartz));
        surface.Start(World).Should().Be(Ruptura);
        var result = surface.Evaluate(context);
        (result.Loop.Start, result.Loop.SurfaceLandings).Should().Be((Ruptura, 2));
        result.Loop.Stations.Should().Equal(Ita);
        result.Roles.Should().ContainSingle().Which.Role.AcceptAt.Should().BeNull("it leaves the start");

        plan.Add(new CustomPick(Everus, L1, bulk)).Add(new CustomPick(Ruptura, Ita, quartz)).Start(World).Should().Be(Everus, "the first mission leaves the hub");
        plan.Start(World).Should().Be(Everus);
    }
}
