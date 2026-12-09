using CargoPlan.Core.Routing;
using CargoPlan.Core.ShipData;
using Xunit.Abstractions;

namespace CargoPlan.Core.Tests;

/// <summary>
/// The cluster rule against the pinned release (K19c.2, K1): the L code is an assumption about data we don't own (A11),
/// so a renamed or new station must break this test loudly, not drop out of its cluster silently. A data test of the
/// baseline (A10).
/// </summary>
public class MapClustersBaselineTests(ITestOutputHelper output)
{
    // Stations of the star without a planet code: alone by the rule, named here so a new one shows (K1).
    private static readonly string[] Alone = ["Wikelo Emporium Dasi Station", "Wikelo Emporium Kinga Station", "Wikelo Emporium Selo Station"];

    private static readonly Lazy<HaulingData> Data = new(() =>
        ((HaulingLoad.Loaded)HaulingFiles.Load(ActiveShipData.ReadBaseline(ActiveShipData.BaselineFolder))).Data);

    [Fact]
    public void Every_Stanton_l_station_joins_exactly_one_of_the_four_planets_by_its_code()
    {
        var positions = Data.Value.Positions;
        StarPosition[] stations = [.. positions.All.Where(p => p.System == StarSystem.Stanton && p.Type == "Manmade_VisibleOnInteraction")];
        var clusters = MapClusters.For(Nodes(stations.Select(s => s.Name), StarSystem.Stanton), positions, StarSystem.Stanton);

        var byPlanet = stations.Where(s => !Alone.Contains(s.Name)).ToDictionary(s => s.Name, s => clusters.GetValueOrDefault(s.Name)?.Key);
        byPlanet.Should().OnlyContain(s => s.Value != null, "an L station without its planet would stand alone silently");
        byPlanet.Should().OnlyContain(s => s.Value == Planet(PlaceNames.PlanetCode(s.Key)));
        byPlanet.GroupBy(s => s.Value).ToDictionary(g => g.Key!, g => g.Count()).Should().BeEquivalentTo(
            new Dictionary<string, int> { ["Hurston"] = 5, ["Crusader"] = 3, ["ArcCorp"] = 5, ["microTech"] = 5 });
        Alone.Should().OnlyContain(name => stations.Any(s => s.Name == name) && !clusters.ContainsKey(name), "the exceptions are there and alone");
    }

    [Fact]
    public void Each_Stanton_hub_joins_its_planet_and_the_pins_map_has_four_clusters()
    {
        var clusters = MapClusters.For(Universe(StarSystem.Stanton), Data.Value.Positions, StarSystem.Stanton);

        BoardHubs.ByArea.Values.ToDictionary(h => h, h => clusters[h].Key).Should().BeEquivalentTo(new Dictionary<string, string>
        {
            ["Everus Harbor"] = "Hurston",
            ["Seraphim Station"] = "Crusader",
            ["Baijini Point"] = "ArcCorp",
            ["Port Tressler"] = "microTech",
        });
        clusters.Values.Distinct().Select(c => c.Key).Should().BeEquivalentTo(["Hurston", "Crusader", "ArcCorp", "microTech"]);
        output.WriteLine(string.Join("; ", clusters.Values.Distinct().Select(c => $"{c.Key}: {string.Join(", ", clusters.Where(m => m.Value == c).Select(m => PlaceNames.Short(m.Key)))}")));
    }

    [Fact]
    public void In_Pyro_only_Ruin_Station_and_Orbituary_join_a_planet()
    {
        var positions = Data.Value.Positions;
        var stations = positions.All.Where(p => p.System == StarSystem.Pyro && MapNodes.IsStation(p)).Select(p => p.Name);
        var clusters = MapClusters.For(Nodes(stations, StarSystem.Pyro), positions, StarSystem.Pyro);

        clusters.ToDictionary(c => c.Key, c => c.Value.Key).Should().BeEquivalentTo(
            new Dictionary<string, string> { ["Ruin Station"] = "Terminus", ["Orbituary"] = "Bloom" });
        MapClusters.For(Universe(StarSystem.Pyro), positions, StarSystem.Pyro).Values.Distinct().Select(c => c.Key)
            .Should().BeEquivalentTo(["Terminus", "Bloom"], "the pin's map: two clusters, the rest of Pyro's stations have the star as parent");
    }

    private static string Planet(string? code) => code switch
    {
        "HUR" => "Hurston",
        "CRU" => "Crusader",
        "ARC" => "ArcCorp",
        "MIC" => "microTech",
        _ => $"unknown code {code}",
    };

    private static MapNode[] Nodes(IEnumerable<string> places, StarSystem system) =>
        [.. MapNodes.For(places, Data.Value.Positions, system).Values.Distinct()];

    private static MapNode[] Universe(StarSystem system)
    {
        var everything = PortMatrix.Build(Data.Value.Templates, RouteFilter.Everything(system));
        return Nodes(everything.Pickups.Concat(everything.Dropoffs), system);
    }
}
