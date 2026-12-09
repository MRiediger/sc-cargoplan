using CargoPlan.Core.Routing;
using static CargoPlan.Core.Tests.TemplateFixtures;

namespace CargoPlan.Core.Tests;

/// <summary>
/// The map's cluster level (K19c.2, D128 addendum): a cluster is a planet's board, its hub, its L stations and its
/// surface (P1); a station joins by its parent, its moon's parent or its L code, one of the star stays alone; at the
/// cluster level an edge between clusters bundles every part of its edges, the edges inside a cluster are a number.
/// Positions built here (A10).
/// </summary>
public sealed class MapClustersTests
{
    private const string Everus = "Everus Harbor";
    private const string L1 = "HUR-L1 Green Glade Station";
    private const string L5 = "HUR-L5 High Course Station";
    private const string Seraphim = "Seraphim Station";
    private const string Gundo = "Covalex Shipping Hub Gundo";
    private const string Baijini = "Baijini Point";
    private const string Gateway = "Nyx Gateway";
    private const string Wikelo = "Wikelo Emporium Dasi Station";
    private const string Surface = "Hurston (surface)";

    private static readonly RouteFilter All = RouteFilter.Everything(StarSystem.Stanton);

    private static readonly Positions Places = new(
    [
        P("Hurston", "Planet", 12.85, 0, "Stanton"), P(Everus, "Manmade", 12.849, 0.001, "Hurston"),
        P(L1, "Manmade_VisibleOnInteraction", 11.56, 0, "Stanton"), P(L5, "Manmade_VisibleOnInteraction", 6.43, -11.13, "Stanton"),
        P("Lorville", "LandingZone", 12.85, 0, "Hurston"),
        P("Crusader", "Planet", -18.96, -2.66, "Stanton"), P("Daymar", "Moon", -18.93, -2.61, "Crusader"),
        P(Gundo, "Manmade", -18.93, -2.6, "Daymar"), P(Seraphim, "Manmade", -18.96, -2.65, "Crusader"),
        P("ArcCorp", "Planet", 18.59, -22.15, "Stanton"), P(Baijini, "Manmade", 18.59, -22.14, "ArcCorp"),
        P(Gateway, "Manmade", 20, 20, "Stanton"), P(Wikelo, "Manmade_VisibleOnInteraction", 5, 5, "Stanton"),
        P("XYZ-L1 Nowhere Station", "Manmade_VisibleOnInteraction", -5, 5, "Stanton"),
        P("Terminus", "Planet", -10, 10, "Pyro", StarSystem.Pyro), P("Ruin Station", "Manmade", -10.01, 10, "Terminus", StarSystem.Pyro),
        P("Checkmate", "Manmade_VisibleOnInteraction", 3, 3, "Pyro", StarSystem.Pyro),
    ]);

    [Fact]
    public void A_station_joins_its_planet_by_its_parent_its_moons_parent_or_its_l_code_and_the_surface_joins_too()
    {
        var clusters = Clusters(StarSystem.Stanton);

        var hurston = clusters[Everus];
        hurston.Should().BeEquivalentTo(new { Key = "Hurston", Label = "Hurston", Kind = MapNodeKind.Cluster, X = 12.85e9, Y = 0.0 });
        clusters[L1].Should().BeSameAs(hurston, "the L code: its parent is the star");
        clusters[L5].Should().BeSameAs(hurston, "L5 too, far from the planet: the cluster is the planet's board, not a place (P1)");
        clusters[Surface].Should().BeSameAs(hurston);
        hurston.Places.Should().Equal([Everus, L1, L5, "Hurston", "Lorville"], "the members' places in place order");
        clusters[Gundo].Key.Should().Be("Crusader", "its parent is a moon of Crusader");
        clusters[Seraphim].Should().BeSameAs(clusters[Gundo]);
        clusters["Crusader (surface)"].Should().BeSameAs(clusters[Gundo]);
        clusters[Baijini].Key.Should().Be("ArcCorp");
    }

    [Fact]
    public void A_station_of_the_star_and_an_l_code_without_its_planet_stay_alone()
    {
        var clusters = Clusters(StarSystem.Stanton);

        clusters.Keys.Should().NotContain([Gateway, Wikelo, "XYZ-L1 Nowhere Station"]);
    }

    [Fact]
    public void In_Pyro_a_station_joins_the_planet_its_parent_names_and_one_of_the_star_stays_alone()
    {
        var clusters = Clusters(StarSystem.Pyro);

        clusters["Ruin Station"].Key.Should().Be("Terminus");
        clusters.Keys.Should().NotContain("Checkmate");
    }

    [Fact]
    public void A_planet_without_a_station_is_no_cluster_and_its_surface_stays_alone()
    {
        var positions = new Positions([P("Hurston", "Planet", 12.85, 0, "Stanton"), P("Lorville", "LandingZone", 12.85, 0, "Hurston")]);
        MapNode[] universe = [.. MapNodes.For(["Lorville"], positions, StarSystem.Stanton).Values.Distinct()];

        MapClusters.For(universe, positions, StarSystem.Stanton).Should().BeEmpty();
    }

    [Fact]
    public void Between_clusters_an_edge_is_the_bundle_of_every_part_of_its_edges_in_place_order()
    {
        var matrix = PortMatrix.Build(
            [T([Everus], [Seraphim], reward: 100_000, maxScu: 64), T([L1], [Gundo], reward: 50_000, maxScu: 200), T([Seraphim], [L5], reward: 10_000)], All);

        var clustered = Collapse(matrix);

        var bundle = clustered.Edge("Hurston", "Crusader")!;
        bundle.Parts.Select(p => (p.Pickup, p.Dropoff)).Should().Equal((Everus, Seraphim), (L1, Gundo));
        (bundle.Count, bundle.RewardSum, bundle.MaxScu, bundle.TwoWay).Should().Be((2, 150_000L, 200, true));
        clustered.Edge("Crusader", "Hurston")!.Count.Should().Be(1);
        bundle.Gm.Should().BeApproximately(Math.Sqrt(Math.Pow(12.85 + 18.96, 2) + Math.Pow(2.66, 2)), 1e-9, "between the planets");
        clustered.Edges.Sum(e => e.Count).Should().Be(Map(matrix).Edges.Sum(e => e.Count), "no contract is lost");
        clustered.Nodes.Select(n => n.Key).Should().Equal("Crusader", "Hurston");
    }

    [Fact]
    public void Edges_inside_a_cluster_are_its_number_and_reward_and_its_label_names_its_stations()
    {
        var matrix = PortMatrix.Build(
            [T([Everus], [L1], reward: 100_000), T([L1], [Everus], reward: null), T([Everus], [L5], reward: 20_000), T([Everus], [Baijini])], All);

        var clustered = Collapse(matrix);

        clustered.Edges.Select(e => (e.From, e.To)).Should().Equal([("Hurston", Baijini)], "Baijini alone: one node of its planet shown (P8)");
        clustered.Cluster("Hurston").Should().Be(new MapClusterFigures(Stations: 3, Inside: 3, InsideReward: 120_000, InsideWithoutReward: 1));
        clustered.Nodes.Single(n => n.Key == "Hurston").Label.Should().Be("Hurston · 3 · 3 inside");
        clustered.Cluster(Baijini).Should().BeNull();
    }

    [Fact]
    public void Without_an_edge_inside_the_label_names_the_planet_and_its_stations_only()
    {
        var clustered = Collapse(PortMatrix.Build([T([Everus], [Baijini]), T([L1], [Seraphim]), T([Gundo], [Baijini])], All));

        clustered.Nodes.Select(n => n.Label).Should().Equal("Crusader · 2", "Hurston · 2", Baijini);
        clustered.Cluster("Hurston").Should().Be(new MapClusterFigures(2, 0, null, 0));
    }

    [Fact]
    public void A_cluster_with_one_node_shown_or_no_station_shown_keeps_its_node()
    {
        // P8: a cluster needs two of its nodes shown, a station among them; else the node keeps its name.
        var clustered = Collapse(PortMatrix.Build([T([Everus], ["Lorville"]), T([Seraphim], [Baijini])], All));

        clustered.Nodes.Select(n => n.Key).Should().Equal("Hurston", Seraphim, Baijini);
        clustered.Edges.Select(e => (e.From, e.To)).Should().Equal((Seraphim, Baijini));
        clustered.Cluster("Hurston").Should().Be(new MapClusterFigures(1, 1, 100_000, 0), "Everus and the surface: one station");
    }

    [Fact]
    public void An_edge_between_two_nodes_alone_is_the_same_edge_and_a_cluster_level_has_no_focus_or_plan()
    {
        var matrix = PortMatrix.Build([T([Seraphim], [Gateway]), T([Everus], [L1])], All);
        var map = Map(matrix, focus: Everus);

        var clustered = map.Collapse(MapClusters.For(Universe(StarSystem.Stanton), Places, StarSystem.Stanton));

        clustered.Edge(Seraphim, Gateway).Should().BeSameAs(map.Edge(Seraphim, Gateway));
        (clustered.Focus, clustered.Dims, clustered.Active.Legs.Count, clustered.Draft.Legs.Count).Should().Be(((string?)null, false, 0, 0));
    }

    [Fact]
    public void At_the_place_level_a_place_joins_its_planets_cluster_its_contracts_count_inside_and_no_place_is_a_station()
    {
        // K21b (D139, P6): the cluster level of the place graph; Lorville → Daymar would bundle, Lorville → HDMS inside.
        var nodeOf = MapNodes.For(Places.All.Where(p => p.System == StarSystem.Stanton).Select(p => p.Name), Places, StarSystem.Stanton);
        var places = MapNodes.Places(nodeOf, Places, StarSystem.Stanton);
        MapNode[] universe = [.. places.PlaceOf.Values.Distinct()];
        var clusters = MapClusters.For(universe, Places, StarSystem.Stanton);
        clusters["Lorville"].Key.Should().Be("Hurston");
        clusters["Hurston (planet)"].Should().BeSameAs(clusters[Everus], "the planet as a place of its surface");
        clusters["Daymar"].Key.Should().Be("Crusader");

        var matrix = PortMatrix.Build([T(["Lorville"], ["Hurston"], reward: 30_000), T([Everus], ["Lorville"], reward: 20_000), T([L1], [Baijini])], All);
        var clustered = RouteMap.Build(matrix, places.PlaceOf, StarSystem.Stanton).Collapse(clusters);

        clustered.Cluster("Hurston").Should().Be(new MapClusterFigures(Stations: 2, Inside: 2, InsideReward: 50_000, InsideWithoutReward: 0), "Everus and L1 the stations; Lorville and the planet places");
        clustered.Nodes.Single(n => n.Key == "Hurston").Label.Should().Be("Hurston · 2 · 2 inside");
    }

    [Fact]
    public void Places_alone_form_no_cluster()
    {
        var nodeOf = MapNodes.For(Places.All.Where(p => p.System == StarSystem.Stanton).Select(p => p.Name), Places, StarSystem.Stanton);
        var places = MapNodes.Places(nodeOf, Places, StarSystem.Stanton);
        var clusters = MapClusters.For([.. places.PlaceOf.Values.Distinct()], Places, StarSystem.Stanton);

        var clustered = RouteMap.Build(PortMatrix.Build([T(["Lorville"], ["Hurston"])], All), places.PlaceOf, StarSystem.Stanton).Collapse(clusters);

        clustered.Nodes.Select(n => n.Key).Should().Equal("Hurston (planet)", "Lorville");
        clustered.Edges.Select(e => (e.From, e.To)).Should().Equal(("Lorville", "Hurston (planet)"));
    }

    internal static StarPosition P(string name, string type, double xGm, double yGm, string? parent, StarSystem system = StarSystem.Stanton) =>
        new(Guid.NewGuid().ToString("N"), name, system, type, parent, xGm * 1e9, yGm * 1e9, 0, []);

    private static MapNode[] Universe(StarSystem system) =>
        [.. MapNodes.For(Places.All.Where(p => p.System == system).Select(p => p.Name), Places, system).Values.Distinct()];

    private static IReadOnlyDictionary<string, MapNode> Clusters(StarSystem system) => MapClusters.For(Universe(system), Places, system);

    private static RouteMap Map(PortMatrix matrix, string? focus = null) =>
        RouteMap.Build(matrix, MapNodes.For(Places.All.Where(p => p.System == StarSystem.Stanton).Select(p => p.Name), Places, StarSystem.Stanton), StarSystem.Stanton, focus);

    private static RouteMap Collapse(PortMatrix matrix) => Map(matrix).Collapse(Clusters(StarSystem.Stanton));
}
