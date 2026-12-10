using CargoPlan.Core.Routing;

namespace CargoPlan.Core.Tests;

/// <summary>
/// B23, D140: the places a scan names, as the matching resolves them. Exact (the B1 key, the contract names), then
/// cleaned (a question, a dangling preposition, where the place lies cut off), a unique prefix (else the one in the
/// area of the other places), one letter off, the body it lies on. Positions built here (A10).
/// </summary>
public sealed class PlaceMatchTests
{
    private const string Tressler = "Port Tressler";
    private const string NewBabbage = "New Babbage";
    private const string GreycatIvA = "Greycat Stanton IV Production Complex-A";
    private const string Goldenrod = "Sakura Sun Goldenrod Workcenter";
    private const string S4DC05 = "Covalex Distribution Centre S4DC05";
    private const string S1DC06 = "Covalex Distribution Centre S1DC06";
    private const string Lorville = "Lorville";
    private const string Cassillo = "HDPC-Cassillo";
    private const string Baijini = "Baijini Point";

    /// <summary>A part of Stanton as the pin names it: microTech with its moons, Hurston, the hubs of the other two.</summary>
    public static Positions World { get; } = new(
    [
        At("microTech", "Planet", 22.46, 37.18, "Stanton"), At(Tressler, "Manmade", 22.46, 37.17, "microTech"),
        At(NewBabbage, "LandingZone", 22.46, 37.181, "microTech", "NB Int. Spaceport"),
        At(GreycatIvA, "Outpost", 22.461, 37.18, "microTech"), At(Goldenrod, "Outpost", 22.462, 37.18, "microTech"),
        At(S4DC05, "Outpost", 22.463, 37.18, "microTech", "Covalex Distribution Center S4DC05"),
        At("microTech Logistics Depot S4LD01", "Outpost", 22.464, 37.18, "microTech"),
        At("microTech Logistics Depot S4LD13", "Outpost", 22.465, 37.18, "microTech"),
        At("Clio", "Moon", 22.5, 37.2, "microTech"), At("Euterpe", "Moon", 22.4, 37.1, "microTech"),
        At("Hurston", "Planet", 12.85, 0, "Stanton"), At("Everus Harbor", "Manmade", 12.849, 0.001, "Hurston"),
        At(Lorville, "LandingZone", 12.85, 0.0005, "Hurston", "Teasa Spaceport"), At(Cassillo, "Outpost", 12.851, 0, "Hurston"),
        At("Sakura Sun Magnolia Workcenter", "Outpost", 12.852, 0, "Hurston"),
        At(S1DC06, "Outpost", 12.853, 0, "Hurston", "Covalex Distribution Center S1DC06"),
        At("Greycat Stanton I Production Complex-B", "Outpost", 12.854, 0, "Hurston"),
        At("ArcCorp", "Planet", 18.59, -22.15, "Stanton"), At(Baijini, "Manmade", 18.59, -22.14, "ArcCorp"),
        At("Crusader", "Planet", -18.96, -2.66, "Stanton"), At("Seraphim Station", "Manmade", -18.96, -2.65, "Crusader"),
    ]);

    [Theory]
    [InlineData(Tressler, Tressler)]
    [InlineData("NB Int. Spaceport", NewBabbage)]
    [InlineData("Covalex Distribution Center S4DCO5", S4DC05)]
    public void A_name_a_position_answers_to_is_exact(string read, string position) =>
        Hit(read).Should().Be(new PlaceHit(read, World.Find(StarSystem.Stanton, position), PlaceStep.Exact));

    [Theory]
    [InlineData("Teasa Spaceport in", Lorville)]
    [InlineData("Teasa Spaceport in Lorville", Lorville)]
    [InlineData("HDPC-Cassillo on", Cassillo)]
    [InlineData("HDPC-Cassillo on Hurston", Cassillo)]
    [InlineData("NB Int. Spaceport on microTech", NewBabbage)]
    [InlineData("Sakura Sun Goldenrod Workcenter? By the way, we strongly encourage contractors to bring a handheld tractor beam along", Goldenrod)]
    [InlineData("Long Forest Station at microTech's L2 Lagrange point", null)]
    public void A_name_with_a_question_a_dangling_preposition_or_where_it_lies_is_cleaned(string read, string? position) =>
        Hit(read).Position?.Name.Should().Be(position);

    [Theory]
    [InlineData("NB Int", NewBabbage)]
    [InlineData("Greycat Stanton IV", GreycatIvA)]
    [InlineData("Sakura Sun Goldenrod", Goldenrod)]
    public void A_torn_name_is_the_one_place_it_starts(string read, string position) =>
        Hit(read).Should().Be(new PlaceHit(read, World.Find(StarSystem.Stanton, position), PlaceStep.Prefix));

    [Fact]
    public void A_torn_name_of_several_places_is_the_one_in_the_area_of_the_others()
    {
        var (pickups, destinations) = PlaceMatch.Of(StarSystem.Stanton, [Tressler], ["Covalex Distribution", "Sakura Sun"], World);

        pickups.Single().Step.Should().Be(PlaceStep.Exact);
        destinations.Select(d => (d.Position?.Name, d.Step)).Should().Equal((S4DC05, PlaceStep.PrefixInArea), (Goldenrod, PlaceStep.PrefixInArea));
    }

    [Theory]
    [InlineData("Covalex Distribution")]
    [InlineData("microTech Logistics")]
    public void A_torn_name_of_several_places_stays_unknown_where_the_area_does_not_decide(string read)
    {
        Hit(read).Position.Should().BeNull("alone it starts several places");
        PlaceMatch.Of(StarSystem.Stanton, [Tressler], ["microTech Logistics"], World).Destinations.Single().Position
            .Should().BeNull("both depots lie on microTech");
    }

    [Theory]
    [InlineData("Port Tressiler", Tressler)]
    [InlineData("Baiini Point", Baijini)]
    public void A_name_one_letter_off_one_place_is_that_place(string read, string position) =>
        Hit(read).Should().Be(new PlaceHit(read, World.Find(StarSystem.Stanton, position), PlaceStep.Distance));

    [Theory]
    [InlineData("Covalex Distribution Center S4DC06")]
    [InlineData("Lorvile")]
    public void A_name_one_letter_off_two_places_or_shorter_than_eight_stays_unknown(string read) =>
        Hit(read).Should().Be(new PlaceHit(read, null, null));

    [Theory]
    [InlineData("Rayari McGrath Research Outpost on Clio", "Clio")]
    [InlineData("Devlin Scrap & Salvage on Euterpe for processing", "Euterpe")]
    [InlineData("Shubin Mining Facility SMCa-6 on Calliope", null)]
    public void A_place_no_position_answers_to_is_the_body_it_lies_on(string read, string? body)
    {
        var hit = Hit(read);

        hit.Position?.Name.Should().Be(body);
        hit.Step.Should().Be(body is null ? null : PlaceStep.Body);
    }

    [Fact]
    public void One_letter_off_goes_before_the_body()
    {
        // P5 of the B23 plan: the body is the coarsest answer, an outpost misread by one letter is still the outpost.
        Hit("Covalex Distribution Center S4aco5 on microTech").Should().Be(
            new PlaceHit("Covalex Distribution Center S4aco5 on microTech", World.Find(StarSystem.Stanton, S4DC05), PlaceStep.Distance));
    }

    [Fact]
    public void An_unknown_start_of_another_name_of_its_side_is_left_out()
    {
        var (_, destinations) = PlaceMatch.Of(
            StarSystem.Stanton, [Tressler], ["Rayari", "Rayari Cantwell", "Rayari Cantwell Research Outpost on Clio", "Rayari McGrath"], World);

        destinations.Select(d => (d.Read, d.Position?.Name)).Should().Equal(
            ("Rayari Cantwell Research Outpost on Clio", "Clio"), ("Rayari McGrath", null));
    }

    // P3: the app logs each name resolved one letter off, once per name; Core only lists them.
    [Fact]
    public void The_names_resolved_one_letter_off_are_listed_once_each()
    {
        var key = new ObservationKey(HaulContractor.Covalex, HaulRank.Rookie, HaulSize.Xs, true, 50_250, ["Quartz"]);
        var other = key with { Reward = 48_500 };
        Observation[] seen =
        [
            Observation.Of(new ObservedScan(key, null, ["Port Tressiler"], [new ObservedDelivery(NewBabbage, "Quartz", 10)], DateTime.UnixEpoch)),
            Observation.Of(new ObservedScan(other, null, ["Port Tressiler"], [new ObservedDelivery("Baiini Point", "Quartz", 10)], DateTime.UnixEpoch)),
        ];

        PlaceMatch.ByDistance(seen, World).Select(h => (h.Read, h.Position!.Name)).Should().Equal(
            ("Port Tressiler", Tressler), ("Baiini Point", Baijini));
    }

    [Fact]
    public void Positions_without_a_prefix_or_near_name_change_nothing_for_pyro()
    {
        var pyro = new Positions([At("Ruin Station", "Manmade", -10, 10, "Terminus", system: StarSystem.Pyro)]);

        PlaceMatch.One(StarSystem.Pyro, "Ruin Station", pyro).Step.Should().Be(PlaceStep.Exact);
        PlaceMatch.One(StarSystem.Stanton, "Ruin Station", pyro).Position.Should().BeNull("a name is resolved in its system only");
    }

    private static PlaceHit Hit(string read) => PlaceMatch.One(StarSystem.Stanton, read, World);

    private static StarPosition At(string name, string type, double xGm, double yGm, string? parent, string? contractName = null, StarSystem system = StarSystem.Stanton) =>
        new(name, name, system, type, parent, xGm * 1e9, yGm * 1e9, 0, contractName is null ? [] : [contractName]);
}
