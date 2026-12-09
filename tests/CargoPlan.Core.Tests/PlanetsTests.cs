using CargoPlan.Core.Routing;
using static CargoPlan.Core.Tests.MapClustersTests;

namespace CargoPlan.Core.Tests;

/// <summary>
/// The planet of a place and the area of its board (K21a, D136): by its parent, its moon's parent or its L code (as the
/// map's clusters, K19c.2), else the nearest planet; the area is the one whose hub lies on that planet. Positions built
/// here (A10), at the pin's places in Gm.
/// </summary>
public sealed class PlanetsTests
{
    public const string Everus = "Everus Harbor";
    public const string L1 = "HUR-L1 Green Glade Station";
    public const string L2 = "HUR-L2 Faithful Dream Station";
    public const string L3 = "HUR-L3 Thundering Express Station";
    public const string L4 = "HUR-L4 Melodic Fields Station";
    public const string L5 = "HUR-L5 High Course Station";
    public const string Lorville = "Lorville";
    public const string Ita = "Ita";
    public const string Ruptura = "Ruptura PAF-I";
    public const string Tressler = "Port Tressler";
    public const string NewBabbage = "New Babbage";
    public const string Seraphim = "Seraphim Station";
    public const string Baijini = "Baijini Point";
    public const string Wikelo = "Wikelo Emporium Dasi Station";

    /// <summary>Stanton's four boards with a few places each, and Pyro without a hub.</summary>
    public static Positions World { get; } = new(
    [
        P("Stanton", "Star", 0, 0, null),
        P("Hurston", "Planet", 12.85, 0, "Stanton"), P(Everus, "Manmade", 12.849, 0.001, "Hurston"),
        P(L1, "Manmade_VisibleOnInteraction", 11.56, 0, "Stanton"), P(L2, "Manmade_VisibleOnInteraction", 14.14, 0, "Stanton"),
        P(L3, "Manmade_VisibleOnInteraction", -12.85, 0, "Stanton"), P(L4, "Manmade_VisibleOnInteraction", 6.43, 11.13, "Stanton"),
        P(L5, "Manmade_VisibleOnInteraction", 6.43, -11.13, "Stanton"),
        P(Lorville, "LandingZone", 12.85, 0.0005, "Hurston"), P(Ita, "Moon", 12.86, 0.01, "Hurston"),
        P(Ruptura, "Outpost", 12.86, -0.01, null),
        P("Crusader", "Planet", -18.96, -2.66, "Stanton"), P(Seraphim, "Manmade", -18.96, -2.65, "Crusader"),
        P("ArcCorp", "Planet", 18.59, -22.15, "Stanton"), P(Baijini, "Manmade", 18.59, -22.14, "ArcCorp"),
        P("microTech", "Planet", 22.46, 37.18, "Stanton"), P(Tressler, "Manmade", 22.46, 37.17, "microTech"),
        P(NewBabbage, "LandingZone", 22.46, 37.181, "microTech"),
        P(Wikelo, "Manmade_VisibleOnInteraction", 13.5, 0.5, "Stanton"),
        P("Terminus", "Planet", -10, 10, "Pyro", StarSystem.Pyro), P("Ruin Station", "Manmade", -10.01, 10, "Terminus", StarSystem.Pyro),
    ]);

    [Theory]
    [InlineData(Everus, "Hurston")]
    [InlineData(L3, "Hurston")]
    [InlineData(Ita, "Hurston")]
    [InlineData(Lorville, "Hurston")]
    [InlineData("Hurston", "Hurston")]
    [InlineData(Ruptura, "Hurston")]
    [InlineData(Wikelo, "Hurston")]
    [InlineData(NewBabbage, "microTech")]
    public void A_place_lies_on_the_planet_of_its_parent_its_moon_its_l_code_or_else_the_nearest(string place, string planet) =>
        Planets.Of(World.Find(StarSystem.Stanton, place)!, World).Should().Be(planet);

    [Fact]
    public void The_maps_rule_leaves_a_place_of_the_star_without_a_code_alone()
    {
        Planets.ByParentOrCode(World.Find(StarSystem.Stanton, Wikelo)!, World).Should().BeNull("the clusters keep it alone (K19c.2)");
        Planets.ByParentOrCode(World.Find(StarSystem.Stanton, L3)!, World).Should().Be("Hurston");
    }

    [Theory]
    [InlineData(Everus, "Stanton1")]
    [InlineData(L5, "Stanton1")]
    [InlineData(Lorville, "Stanton1")]
    [InlineData(Ruptura, "Stanton1")]
    [InlineData(Seraphim, "Stanton2")]
    [InlineData(Baijini, "Stanton3")]
    [InlineData(NewBabbage, "Stanton4")]
    public void A_places_area_is_the_one_whose_hub_lies_on_its_planet(string place, string area) =>
        BoardHubs.AreaOf(World.Find(StarSystem.Stanton, place)!, World).Should().Be(area);

    [Fact]
    public void A_place_of_a_planet_without_a_hub_or_of_Pyro_has_no_area()
    {
        BoardHubs.AreaOf(World.Find(StarSystem.Pyro, "Ruin Station")!, World).Should().BeNull();
        BoardHubs.AreaOf(World.Find(StarSystem.Stanton, Everus)!, new Positions([World.Find(StarSystem.Stanton, Everus)!]))
            .Should().BeNull("without the planets there is no planet to stand on");
    }
}
