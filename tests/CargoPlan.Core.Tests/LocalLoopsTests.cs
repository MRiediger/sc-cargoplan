using CargoPlan.Core.Models;
using CargoPlan.Core.Routing;
using static CargoPlan.Core.Tests.PlanetsTests;
using static CargoPlan.Core.Tests.TemplateFixtures;

namespace CargoPlan.Core.Tests;

/// <summary>
/// Local contracts in the planner (K21c, D138), as planetary ones (D136): a direct run and a shuttle from where they pick
/// up, a pool side only up to five places, else where the scans saw them; never in a hub's ring or the LEO ring, never in
/// one row with a planetary contract; at the hub a "Local" section of the recipe, an offer checked against it, a custom
/// route that takes them. Each local template of the pin has one side of one place and the whole area on the other: one
/// scan opens the direct run from its pickup, a shuttle needs one each way. The places are PlanetsTests' (A10).
/// </summary>
public sealed class LocalLoopsTests
{
    private static readonly DateTime Monday = new(2026, 12, 9, 10, 0, 0, DateTimeKind.Utc);

    private static readonly Ship HullB = FrozenShips.Load("hull_b");

    // The area as the pin's local pools name it: more than five places, so the side counts only where a scan saw it.
    private static readonly string[] Area = [L1, L2, L3, L4, L5, Lorville, Ita, Ruptura];

    private static HaulTemplate Local(
        string[] pickups, string[] dropoffs, long reward, bool direct = true, int maxScu = 16, CrateSize crate = CrateSize.Four, string area = "Stanton1") =>
        T(pickups, dropoffs, reward, rank: HaulRank.Junior, size: HaulSize.Small, direct: direct, type: HaulMissionType.Local, areaKey: area,
            legs: [Leg("Stims", 1, maxScu, crate)]);

    private static HaulTemplate Planetary(string[] pickups, string[] dropoffs, long reward, bool direct = true) =>
        T(pickups, dropoffs, reward, rank: HaulRank.Junior, size: HaulSize.Small, direct: direct, type: HaulMissionType.Planetary,
            legs: [Leg("Stims", 1, 16, CrateSize.Four)]);

    // A stellar bulk from Everus Harbor (the hub for its empty pickup pool, D121) to HUR-L1.
    private static HaulTemplate Bulk(int maxScu = 128) => T([], [L1], 200_000, legs: [Leg("Gold", 1, maxScu)]);

    private static ObservedEdges Seen(IReadOnlyList<HaulTemplate> templates, params (HaulTemplate Template, string From, string To)[] scans) =>
        ObservedEdges.From(
            new Observations(
            [
                .. scans.Select(s => Observation.Of(new ObservedScan(
                    new ObservationKey(HaulContractor.Covalex, s.Template.Rank, s.Template.Size, s.Template.Direct, s.Template.Reward!.Value, [s.Template.Legs[0].Commodity]),
                    null,
                    [s.From],
                    [new ObservedDelivery(s.To, s.Template.Legs[0].Commodity, s.Template.Legs[0].MaxScu)],
                    Monday))),
            ]),
            templates,
            World);

    private static IReadOnlyList<LoopCandidate> LoopsOf(IReadOnlyList<HaulTemplate> templates, ObservedEdges edges) =>
        Loops.For(templates, World, edges, HullB, HaulRank.Senior, null, Everus);

    private static IEnumerable<LoopCandidate> With(IEnumerable<LoopCandidate> loops, HaulTemplate template) =>
        loops.Where(l => l.Contracts.Any(c => c.Template.Uuid == template.Uuid));

    // --- Loops (P4) ---

    [Fact]
    public void One_scan_opens_the_direct_run_from_the_pickup_of_its_one_place_side()
    {
        var stims = Local([Ruptura], Area, 52_500);

        With(LoopsOf([stims], ObservedEdges.Empty), stims).Should().BeEmpty("the area side has more than five places");

        var run = With(LoopsOf([stims], Seen([stims], (stims, Ruptura, Ita))), stims).Should().ContainSingle().Subject;
        (run.Kind, run.Start).Should().Be((LoopKind.Direct, Ruptura));
        run.Stations.Should().Equal(Ita);
        run.SurfaceLandings.Should().Be(2, "Ruptura is an outpost, Ita a moon");
    }

    [Fact]
    public void A_shuttle_needs_a_scan_each_way()
    {
        var there = Local([Ruptura], Area, 52_500);
        var back = Local(Area, [Ruptura], 60_750);

        LoopsOf([there, back], Seen([there, back], (there, Ruptura, Ita))).Should().NotContain(l => l.Kind == LoopKind.Shuttle);

        var loops = LoopsOf([there, back], Seen([there, back], (there, Ruptura, Ita), (back, Ita, Ruptura)));
        loops.Where(l => l.Kind == LoopKind.Shuttle).Select(l => (l.Start, l.Stations[0])).Should().BeEquivalentTo([(Ruptura, Ita), (Ita, Ruptura)]);
    }

    [Fact]
    public void A_local_contract_from_the_hub_is_a_run_of_its_own_never_in_the_hubs_ring_or_the_LEO_ring()
    {
        var bulk = Bulk();
        var waste = Local([], [Lorville], 69_250);

        var loops = LoopsOf([bulk, waste], Seen([bulk, waste], (waste, Everus, Lorville)));

        loops.Single(l => l.Kind == LoopKind.LocalRing && l.Start == Everus).Contracts.Should().ContainSingle().Which.Template.Should().Be(bulk);
        loops.Single(l => l.Kind == LoopKind.SystemWide).Contracts.Should().BeEmpty();
        var run = With(loops, waste).Should().ContainSingle().Subject;
        (run.Kind, run.Start, run.Stations[0]).Should().Be((LoopKind.Direct, Everus, Lorville));
    }

    [Fact]
    public void A_row_is_local_or_planetary_never_both()
    {
        // Both ways between Lorville and Ita, each by a planetary and a local contract: the planetary run takes no local
        // way back, and a shuttle keeps to one type.
        var planetaryThere = Planetary([Lorville], [Ita], 40_000);
        var planetaryBack = Planetary([Ita], [Lorville], 30_000);
        var localThere = Local([Lorville], Area, 52_500);
        var localBack = Local(Area, [Lorville], 60_750);
        HaulTemplate[] all = [planetaryThere, planetaryBack, localThere, localBack];

        var loops = LoopsOf(all, Seen(all, (localThere, Lorville, Ita), (localBack, Ita, Lorville)));

        loops.Should().NotContain(l => l.Contracts.Any(c => c.Template.MissionType == HaulMissionType.Planetary)
            && l.Contracts.Any(c => c.Template.MissionType == HaulMissionType.Local));
        loops.Where(l => l.Kind == LoopKind.Shuttle && l.Contracts.All(c => c.Template.MissionType == HaulMissionType.Local))
            .Select(l => (l.Start, l.Stations[0])).Should().BeEquivalentTo([(Lorville, Ita), (Ita, Lorville)]);
    }

    // --- Recipe (P7) and the offer (P8) ---

    [Fact]
    public void The_hubs_recipe_has_a_local_section_only_from_a_scan_that_left_the_hub_and_the_rest_stays()
    {
        var bulk = Bulk();
        var waste = Local([], [Lorville], 69_250);
        var quartz = Planetary([], [], 40_000);
        var board = Board.For([bulk, waste, quartz], StarSystem.Stanton, "Stanton1", HaulRank.Senior, null);
        var without = Recipe.For(board with { Templates = [bulk] }, HullB, ObservedEdges.Empty);

        var recipe = Recipe.For(board, HullB, Seen([bulk, waste, quartz], (waste, Everus, Lorville)));

        recipe.Local.Should().ContainSingle().Which.Should().Match<RecipeRole>(r => r.Template == waste && r.Destinations.SequenceEqual(new[] { Lorville }));
        recipe.Planetary.Should().BeEmpty();
        recipe.Outbound.Should().BeEquivalentTo(without.Outbound, o => o.WithStrictOrdering());
        recipe.Returns.Should().BeEquivalentTo(without.Returns, o => o.WithStrictOrdering());
        (recipe.RewardSum, recipe.ReturnSum).Should().Be((without.RewardSum, without.ReturnSum));
        Recipe.For(board, HullB, ObservedEdges.Empty).Local.Should().BeEmpty("no local pool holds a hub: only a scan brings one there");
    }

    [Fact]
    public void A_local_offer_is_checked_against_the_local_section_never_against_the_stellar_roles()
    {
        // Hull B (512): the stellar bulk of 448 and a small of 384 don't; the local one of 384 alone does.
        var bulk = Bulk(448);
        var stims = Local([Ruptura], Area, 52_500, direct: false, maxScu: 384, crate: CrateSize.Sixteen);
        var board = Board.For([bulk, stims], StarSystem.Stanton, "Stanton1", HaulRank.Senior, null);
        var recipe = Recipe.For(board, HullB, ObservedEdges.Empty);

        RecipeFit.Of(new MatchResult.Matched(stims), recipe, HullB, [Ita]).Should().Be(new RecipeFit.FitsAs(RecipeKind.Small));
        RecipeFit.Of(new MatchResult.Matched(stims with { MissionType = HaulMissionType.Stellar }), recipe, HullB, [Ita])
            .Should().BeOfType<RecipeFit.TooBig>("as a stellar one it would go on top of the bulk");
    }

    // --- Custom route (P9) ---

    [Fact]
    public void A_custom_route_takes_the_areas_local_contracts_and_starts_at_the_outpost_of_the_first()
    {
        var stims = Local([Ruptura], Area, 52_500);
        var elsewhere = Local([NewBabbage], [Tressler], 52_500, area: "Stanton4");
        var plan = CustomPlan.Empty(StarSystem.Stanton, "Stanton1");
        var context = new CustomContext(StarSystem.Stanton, World, ObservedEdges.Empty, HullB, null);

        plan.Offer(new CustomPick(Ruptura, Ita, stims), context).Offer.Should().Be(CustomOffer.Fits);
        plan.Offer(new CustomPick(NewBabbage, Tressler, elsewhere), context).Offer.Should().Be(CustomOffer.DifferentBoard);
        plan.Add(new CustomPick(Ruptura, Ita, stims)).Start(World).Should().Be(Ruptura);
        plan.Add(new CustomPick(L1, Ita, Local([L1], Area, 60_750))).Start(World).Should().Be(Everus, "an L station is no surface: the route leaves the hub");
    }
}
