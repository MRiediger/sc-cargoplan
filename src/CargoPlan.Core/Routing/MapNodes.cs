namespace CargoPlan.Core.Routing;

/// <summary>
/// What a node of the map stands for (T13.7): a board's hub, any other station, a planet's surface, or at the cluster
/// level (K19c.2) a planet's board as one node (<see cref="MapClusters"/>); at the place level (K21b, D139) one place
/// of a surface (<see cref="MapNodes.Places"/>).
/// </summary>
public enum MapNodeKind
{
    Hub,
    Station,
    Surface,
    Cluster,
    Place,
}

/// <summary>
/// One node of the map (T13.7, D128): a station, or every place on a planet and its moons as one node at the planet
/// (K1 of the approval: "Hurston (surface)"). Coordinates in metres, the system's.
/// </summary>
/// <param name="Key">The station's position name; for a surface the label.</param>
/// <param name="Label">"HUR-L1", "Everus Harbor", "Hurston (surface)".</param>
/// <param name="Places">The positions it stands for, in place order: the station itself, or the surface places asked for.</param>
public sealed record MapNode(string Key, string Label, MapNodeKind Kind, double X, double Y, double Z, IReadOnlyList<string> Places);

/// <summary>
/// The map's place level (K21b, D139): every surface place a node of its own. A planet's places never part to scale
/// (Hurston's lie a few hundred to a few ten thousand km apart, 0.2–8 px at 24×), so the layout puts them on a ring about
/// their surface (<see cref="MapLayout.WithPlaces"/>).
/// </summary>
/// <param name="PlaceOf">Every place to its node there: a station to its own (the same instance), a surface place to its place's.</param>
/// <param name="BySurface">Each surface's key to its places' nodes, in place order.</param>
public sealed record MapPlaces(IReadOnlyDictionary<string, MapNode> PlaceOf, IReadOnlyDictionary<string, IReadOnlyList<MapNode>> BySurface);

/// <summary>Places to the map's nodes (T13.7): stations stay, the rest joins the nearest planet.</summary>
public static class MapNodes
{
    private const string StationType = "Manmade";

    /// <summary>A station of the starmap: <c>Manmade</c> or <c>Manmade_VisibleOnInteraction</c>.</summary>
    public static bool IsStation(StarPosition position) => position.Type.StartsWith(StationType, StringComparison.Ordinal);

    /// <summary>
    /// The place level of <paramref name="nodeOf"/> (K21b, D139, P1): each place of a surface becomes a node
    /// <see cref="MapNodeKind.Place"/> at its own position, keyed and labelled by its short name; a planet named as a place
    /// ("Hurston", "microTech" in the pin) by <see cref="PlanetPlaceOf"/>, as its cluster has the planet's name (K19c.2).
    /// Every other place keeps its node.
    /// </summary>
    public static MapPlaces Places(IReadOnlyDictionary<string, MapNode> nodeOf, Positions positions, StarSystem system)
    {
        var planets = Planets.OfSystem(system, positions).Select(p => p.Name).ToHashSet(StringComparer.Ordinal);
        var placeOf = new Dictionary<string, MapNode>(StringComparer.Ordinal);
        var bySurface = new Dictionary<string, List<MapNode>>(StringComparer.Ordinal);
        foreach (var (place, node) in nodeOf.OrderBy(n => n.Key, PlaceNames.Order))
        {
            if (node.Kind != MapNodeKind.Surface || positions.Find(system, place) is not { } at)
            {
                placeOf[place] = node;
                continue;
            }

            var key = planets.Contains(place) ? PlanetPlaceOf(place) : place;
            var own = new MapNode(key, key == place ? PlaceNames.Short(place) : key, MapNodeKind.Place, at.X, at.Y, at.Z, [place]);
            placeOf[place] = own;
            (bySurface.TryGetValue(node.Key, out var ring) ? ring : bySurface[node.Key] = []).Add(own);
        }

        return new(placeOf, bySurface.ToDictionary(s => s.Key, s => (IReadOnlyList<MapNode>)[.. s.Value], StringComparer.Ordinal));
    }

    /// <summary>"Hurston" as a place → "Hurston (planet)": the key of its node at the place level (D139).</summary>
    public static string PlanetPlaceOf(string planet) => $"{planet} (planet)";

    /// <summary>"Hurston" → "Hurston (surface)".</summary>
    public static string SurfaceOf(string planet) => $"{planet} (surface)";

    /// <summary>
    /// Each place of <paramref name="places"/> with a position in <paramref name="system"/> to its node: a station to its
    /// own, any other place (a landing zone, an outpost, a moon, the planet itself) to the node of the nearest planet; a
    /// system without planets keeps every place a node of its own. Places of one node share one instance.
    /// </summary>
    public static IReadOnlyDictionary<string, MapNode> For(IEnumerable<string> places, Positions positions, StarSystem system)
    {
        var planets = Planets.OfSystem(system, positions);
        var byKey = new Dictionary<string, (StarPosition At, MapNodeKind Kind, string Label, SortedSet<string> Places)>(StringComparer.Ordinal);
        var keyOf = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var place in places.Distinct(StringComparer.Ordinal))
        {
            if (positions.Find(system, place) is not { } position)
            {
                continue;
            }

            (string Key, StarPosition At, MapNodeKind Kind, string Label) node;
            if (IsStation(position) || planets.Length == 0)
            {
                var kind = BoardHubs.ByArea.Values.Contains(place) ? MapNodeKind.Hub : MapNodeKind.Station;
                node = (place, position, kind, PlaceNames.Short(place));
            }
            else
            {
                var planet = Planets.Nearest(position, planets)!;
                node = (SurfaceOf(planet.Name), planet, MapNodeKind.Surface, SurfaceOf(planet.Name));
            }

            if (!byKey.TryGetValue(node.Key, out var entry))
            {
                byKey[node.Key] = entry = (node.At, node.Kind, node.Label, new SortedSet<string>(PlaceNames.Order));
            }

            entry.Places.Add(place);
            keyOf[place] = node.Key;
        }

        var nodes = byKey.ToDictionary(e => e.Key, e => new MapNode(e.Key, e.Value.Label, e.Value.Kind, e.Value.At.X, e.Value.At.Y, e.Value.At.Z, [.. e.Value.Places]), StringComparer.Ordinal);
        return keyOf.OrderBy(k => k.Key, PlaceNames.Order).ToDictionary(k => k.Key, k => nodes[k.Value], StringComparer.Ordinal);
    }
}
