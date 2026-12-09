namespace CargoPlan.Core.Routing;

/// <summary>
/// The map's clusters (K19c.2, D128 addendum): a planet's board as one node, its hub, its L stations and its surface
/// (P1). A cluster is the unit of the recipe and the loops (D121), not a place: L3 lies across the star and still belongs
/// to it; distances come from <see cref="Positions"/>, never from the map. A station joins the planet its parent names,
/// the planet of the moon its parent names, or else the planet its L code names (the L stations' parent is the star); one
/// of the star stays alone (gateways, Wikelo, most of Pyro). At the place level (K21b, D139) a surface's places join its
/// planet as the surface does.
/// </summary>
public static class MapClusters
{
    /// <summary>
    /// Each node of <paramref name="universe"/> whose planet has a station among them, to that planet's cluster: a node
    /// <see cref="MapNodeKind.Cluster"/> keyed and labelled by the planet's name, at its position, with the members'
    /// places in place order; one instance per planet. Nodes of no planet are left out.
    /// </summary>
    public static IReadOnlyDictionary<string, MapNode> For(IEnumerable<MapNode> universe, Positions positions, StarSystem system)
    {
        var planets = Planets.OfSystem(system, positions).ToDictionary(p => p.Name, StringComparer.Ordinal);
        string? PlanetOf(MapNode node) => node.Kind switch
        {
            MapNodeKind.Surface => planets.Values.FirstOrDefault(p => MapNodes.SurfaceOf(p.Name) == node.Key)?.Name,

            // K21b (D139, P6): a place joins the planet its surface is of, the nearest (MapNodes.For).
            MapNodeKind.Place => positions.Find(system, node.Places[0]) is { } place ? Planets.Nearest(place, planets.Values)?.Name : null,
            _ => positions.Find(system, node.Key) is { } station ? Planets.ByParentOrCode(station, positions) : null,
        };

        var clusters = new Dictionary<string, MapNode>(StringComparer.Ordinal);
        foreach (var members in universe.DistinctBy(n => n.Key).Select(n => (Node: n, Planet: PlanetOf(n))).Where(m => m.Planet is not null).GroupBy(m => m.Planet!))
        {
            if (members.All(m => m.Node.Kind is MapNodeKind.Surface or MapNodeKind.Place))
            {
                continue;
            }

            var planet = planets[members.Key];
            var cluster = new MapNode(
                planet.Name, planet.Name, MapNodeKind.Cluster, planet.X, planet.Y, planet.Z,
                [.. members.SelectMany(m => m.Node.Places).Distinct(StringComparer.Ordinal).Order(PlaceNames.Order)]);
            foreach (var (node, _) in members)
            {
                clusters[node.Key] = cluster;
            }
        }

        return clusters;
    }
}
