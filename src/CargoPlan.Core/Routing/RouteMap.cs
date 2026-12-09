namespace CargoPlan.Core.Routing;

/// <summary>One cell of the port matrix an edge of the map stands for, with its places.</summary>
public sealed record MapEdgePart(string Pickup, string Dropoff, PortCell Cell);

/// <summary>A node's contracts as its tool tip names them: out, in, and the known aUEC out.</summary>
public sealed record MapNodeFigures(int Out, int In, long? OutReward);

/// <summary>
/// A cluster at the cluster level (K19c.2): its stations shown, and the contracts between its own nodes (the hub's local
/// ring), which no line draws there: their number, their known aUEC (null when none is known, never estimated) and how
/// many of them have no reward.
/// </summary>
public sealed record MapClusterFigures(int Stations, int Inside, long? InsideReward, int InsideWithoutReward);

/// <summary>
/// One directed edge of the map (T13.7, D128): the port matrix's cell between two stations, or the sum of the cells
/// of a surface's places (K1). Its figures are the cells', added up; nothing is counted here a second way (A1).
/// </summary>
/// <param name="Parts">The cells, in place order; one between two stations.</param>
/// <param name="Gm">Between the nodes' positions (a surface's is its planet's).</param>
/// <param name="TwoWay">The way back is an edge too: both are drawn a little apart.</param>
public sealed record MapEdge(string From, string To, IReadOnlyList<MapEdgePart> Parts, double Gm, bool TwoWay)
{
    public int Count => Parts.Sum(p => p.Cell.Count);

    /// <summary>The known rewards of its cells; null when they know none, never estimated.</summary>
    public long? RewardSum => Parts.Any(p => p.Cell.RewardSum is not null) ? Parts.Sum(p => p.Cell.RewardSum ?? 0) : null;

    public int UnknownRewards => Parts.Sum(p => p.Cell.UnknownRewards);

    public int MaxScu => Parts.Max(p => p.Cell.MaxScu);

    /// <summary>A scan saw one of its templates serve one of its pairs (design §8.3): drawn solid with a mark.</summary>
    public bool Observed => Parts.Any(p => p.Cell.Observed);

    /// <summary>Its colour: the highest rank of its templates.</summary>
    public HaulRank TopRank => Parts.SelectMany(p => p.Cell.Templates).Max(t => t.Template.Rank);

    /// <summary>1 to 3 by <see cref="RewardSum"/> (<see cref="RouteMap.StrongerFrom"/>, <see cref="RouteMap.StrongestFrom"/>); 1 without one.</summary>
    public int Strength => RewardSum switch
    {
        >= RouteMap.StrongestFrom => 3,
        >= RouteMap.StrongerFrom => 2,
        _ => 1,
    };
}

/// <summary>
/// The map's graph (T13.7, D128) of one port matrix: its cells as directed edges between the map's nodes
/// (<see cref="MapNodes"/>), the nodes that have one, the focus, and the lines of the active route and the draft. Pure; the app lays it out
/// (<see cref="MapLayout"/>) and draws it.
/// </summary>
public sealed class RouteMap
{
    /// <summary>
    /// An edge from this many aUEC on is drawn in the second strength: about the lower third of the pin's Stanton stellar
    /// edges (63,500 in ships-2026.11.2, D128).
    /// </summary>
    public const long StrongerFrom = 60_000;

    /// <summary>An edge from this many aUEC on is drawn in the third strength: about the upper third (344,750).</summary>
    public const long StrongestFrom = 350_000;

    private readonly Dictionary<(string, string), MapEdge> _edges;
    private readonly HashSet<(string, string)>? _lit;
    private readonly Dictionary<string, MapNodeFigures> _figures;
    private readonly Dictionary<(string, string), MapExtraEdge> _extras;
    private readonly Dictionary<string, MapClusterFigures> _clusters;

    private RouteMap(
        IReadOnlyList<MapNode> nodes, Dictionary<(string, string), MapEdge> edges, string? focus, HashSet<(string, string)>? lit,
        MapPlanLines active, MapPlanLines draft, Dictionary<(string, string), MapExtraEdge> extras, int insideOneNode,
        Dictionary<string, MapClusterFigures>? clusters = null)
    {
        _clusters = clusters ?? [];
        Nodes = nodes;
        _edges = edges;
        Edges = [.. edges.Values];
        Focus = focus;
        _lit = lit;
        Active = active;
        Draft = draft;
        _extras = extras;
        Extras = [.. extras.Values];
        InsideOneNode = insideOneNode;
        _figures = nodes.ToDictionary(
            n => n.Key,
            n =>
            {
                MapEdge[] outward = [.. Edges.Where(e => e.From == n.Key)];
                long? reward = outward.Any(e => e.RewardSum is not null) ? outward.Sum(e => e.RewardSum ?? 0) : null;
                return new MapNodeFigures(outward.Sum(e => e.Count), Edges.Where(e => e.To == n.Key).Sum(e => e.Count), reward);
            },
            StringComparer.Ordinal);
    }

    /// <summary>The nodes with an edge or a leg of the route, in place order (hubs first).</summary>
    public IReadOnlyList<MapNode> Nodes { get; }

    public IReadOnlyList<MapEdge> Edges { get; }

    /// <summary>The start the player clicked, for the session; null without one or when the filter hides it.</summary>
    public string? Focus { get; }

    /// <summary>
    /// The active route's lines (gate finding 7a/7b): its contracts' edges, drawn in the route's colour, its legs as the
    /// order flown and its stations' numbers; none without a route of this system.
    /// </summary>
    public MapPlanLines Active { get; }

    /// <summary>The custom route being clicked (T13.7b), its lines as <see cref="Active"/>'s; none without one.</summary>
    public MapPlanLines Draft { get; }

    /// <summary>The active route's extras between nodes no contract of the route joins, in place order.</summary>
    public IReadOnlyList<MapExtraEdge> Extras { get; }

    /// <summary>Contracts whose pickup and drop-off fall into one node (one planet's surface): not drawn, counted.</summary>
    public int InsideOneNode { get; }

    public MapEdge? Edge(string from, string to) => _edges.GetValueOrDefault((from, to));

    /// <summary>The extras from <paramref name="from"/> to <paramref name="to"/>; null for none.</summary>
    public MapExtraEdge? Extra(string from, string to) => _extras.GetValueOrDefault((from, to));

    public MapNodeFigures Figures(string node) => _figures[node];

    /// <summary>A cluster's figures at the cluster level (<see cref="Collapse"/>); null for any other node.</summary>
    public MapClusterFigures? Cluster(string node) => _clusters.GetValueOrDefault(node);

    /// <summary>
    /// The cluster level of this graph (K19c.2): each planet of <paramref name="clusterOf"/> with two of its nodes shown,
    /// a station among them (P8), becomes its cluster, labelled "Hurston · 6 · 23 inside"; an edge between two clusters,
    /// or a cluster and a node alone, bundles every part of its edges (its figures follow from them, A1); an edge between
    /// a cluster's own nodes is counted in <see cref="Cluster"/>, not drawn; an edge between two nodes alone stays the same
    /// edge. Clusters first, by name in place order, then the nodes alone as before. No focus, route, draft or extras:
    /// the cluster level is the map at rest (P3).
    /// </summary>
    /// <param name="clusterOf">Node keys to their cluster (<see cref="MapClusters.For"/>).</param>
    public RouteMap Collapse(IReadOnlyDictionary<string, MapNode> clusterOf)
    {
        var formed = Nodes.Where(n => clusterOf.ContainsKey(n.Key)).GroupBy(n => clusterOf[n.Key])
            .Where(g => g.Count() >= 2 && g.Any(IsStation))
            .ToDictionary(g => g.Key.Key, g => (Cluster: g.Key, Stations: g.Count(IsStation)), StringComparer.Ordinal);
        string KeyOf(string node) => clusterOf.GetValueOrDefault(node) is { } cluster && formed.ContainsKey(cluster.Key) ? cluster.Key : node;

        Dictionary<(string, string), List<MapEdge>> bundled = [];
        Dictionary<string, List<MapEdge>> inside = [];
        foreach (var edge in Edges)
        {
            var (from, to) = (KeyOf(edge.From), KeyOf(edge.To));
            if (from == to)
            {
                (inside.TryGetValue(from, out var own) ? own : inside[from] = []).Add(edge);
            }
            else
            {
                (bundled.TryGetValue((from, to), out var list) ? list : bundled[(from, to)] = []).Add(edge);
            }
        }

        var figures = formed.ToDictionary(f => f.Key, f => inside.GetValueOrDefault(f.Key) is { } own
            ? new MapClusterFigures(
                f.Value.Stations, own.Sum(e => e.Count),
                own.Any(e => e.RewardSum is not null) ? own.Sum(e => e.RewardSum ?? 0) : null, own.Sum(e => e.UnknownRewards))
            : new MapClusterFigures(f.Value.Stations, 0, null, 0), StringComparer.Ordinal);
        var nodes = formed.Values
            .Select(f => f.Cluster with { Label = figures[f.Cluster.Key] is { Inside: > 0 } c ? $"{f.Cluster.Key} · {c.Stations} · {c.Inside} inside" : $"{f.Cluster.Key} · {f.Stations}" })
            .OrderBy(n => n.Key, PlaceNames.Order)
            .Concat(Nodes.Where(n => KeyOf(n.Key) == n.Key))
            .ToList();
        var byKey = nodes.ToDictionary(n => n.Key, StringComparer.Ordinal);
        var edges = bundled.ToDictionary(
            b => b.Key,
            b => b.Value is [var alone] && (alone.From, alone.To) == b.Key
                ? alone
                : new MapEdge(
                    b.Key.Item1, b.Key.Item2, [.. b.Value.SelectMany(e => e.Parts).OrderBy(p => p.Pickup, PlaceNames.Order).ThenBy(p => p.Dropoff, PlaceNames.Order)],
                    DistanceGm(byKey[b.Key.Item1], byKey[b.Key.Item2]), bundled.ContainsKey((b.Key.Item2, b.Key.Item1))));
        return new RouteMap(nodes, edges, null, null, MapPlanLines.None, MapPlanLines.None, [], InsideOneNode, figures);
    }

    // A cluster's station: neither its surface nor, at the place level (K21b, D139, P6), one of its places.
    private static bool IsStation(MapNode node) => node.Kind is not (MapNodeKind.Surface or MapNodeKind.Place);

    /// <summary>
    /// With a focus: the edge leaves the focus or a station of the draft, leads back to the focus from a place they go to,
    /// or is a contract's of the draft. Without one, with a draft: the same from the draft's start (T13.7c, D130), and the
    /// active route's contracts and extras. Without either: the edge is a contract's or an extra's of the active route
    /// (gate finding 7a/7b: the rest at 25 %), else every edge is full.
    /// </summary>
    public bool IsLit(MapEdge edge) => _lit is null || _lit.Contains((edge.From, edge.To));

    /// <summary>
    /// A focus, the active route or a draft lights a part of the edges (<see cref="IsLit"/>) and dims the rest; false when
    /// nothing does and the map is at rest (K19c.1: there every edge is faint until the pointer lights it).
    /// </summary>
    public bool Dims => _lit is not null;

    /// <param name="nodeOf">Every place of the system to its node (<see cref="MapNodes.For"/>); a place without is left out.</param>
    /// <param name="focus">A node's key; ignored when no edge of the filter touches it.</param>
    /// <param name="route">The active route (T13.6); only one of <paramref name="system"/> is drawn.</param>
    /// <param name="draft">The custom route being clicked (T13.7b); with a focus its stations light the edges from them too
    /// (design §8.4.1).</param>
    /// <param name="extras">The active route's extras (<see cref="MapExtra.Of"/>); drawn only with the route.</param>
    public static RouteMap Build(
        PortMatrix matrix, IReadOnlyDictionary<string, MapNode> nodeOf, StarSystem system, string? focus = null, Route? route = null,
        MapPlan? draft = null, IReadOnlyList<MapExtra>? extras = null)
    {
        Dictionary<(string, string), List<MapEdgePart>> parts = [];
        var inside = 0;
        foreach (var pickup in matrix.Pickups)
        {
            foreach (var dropoff in matrix.Dropoffs)
            {
                if (matrix.Cell(pickup, dropoff) is not { } cell || nodeOf.GetValueOrDefault(pickup) is not { } from || nodeOf.GetValueOrDefault(dropoff) is not { } to)
                {
                    continue;
                }

                if (from == to)
                {
                    inside += cell.Count;
                    continue;
                }

                if (!parts.TryGetValue((from.Key, to.Key), out var list))
                {
                    parts[(from.Key, to.Key)] = list = [];
                }

                list.Add(new MapEdgePart(pickup, dropoff, cell));
            }
        }

        var byKey = nodeOf.Values.DistinctBy(n => n.Key).ToDictionary(n => n.Key, StringComparer.Ordinal);
        var edges = parts.ToDictionary(
            p => p.Key,
            p => new MapEdge(
                p.Key.Item1, p.Key.Item2, [.. p.Value.OrderBy(x => x.Pickup, PlaceNames.Order).ThenBy(x => x.Dropoff, PlaceNames.Order)],
                DistanceGm(byKey[p.Key.Item1], byKey[p.Key.Item2]), parts.ContainsKey((p.Key.Item2, p.Key.Item1))));

        var drawn = route is { } r && r.System == system ? r : null;
        var active = drawn is null ? MapPlanLines.None : MapPlanLines.Of(MapPlan.Of(drawn), nodeOf);
        var drafted = draft is null ? MapPlanLines.None : MapPlanLines.Of(draft, nodeOf);
        HashSet<(string, string)> planned = [.. active.Edges];
        var extraEdges = drawn is null ? [] : (extras ?? [])
            .Select(x => (From: nodeOf.GetValueOrDefault(x.Pickup)?.Key, To: nodeOf.GetValueOrDefault(x.Dropoff)?.Key, Extra: x))
            .Where(x => x.From is not null && x.To is not null && x.From != x.To && !planned.Contains((x.From, x.To)))
            .GroupBy(x => (x.From!, x.To!))
            .OrderBy(g => g.Key.Item1, PlaceNames.Order).ThenBy(g => g.Key.Item2, PlaceNames.Order)
            .ToDictionary(g => g.Key, g => new MapExtraEdge(g.Key.Item1, g.Key.Item2, [.. g.Select(x => x.Extra).Distinct()]));

        var shown = edges.Keys.Concat(active.Legs).Concat(active.Edges).Concat(drafted.Legs).Concat(drafted.Edges).Concat(extraEdges.Keys)
            .SelectMany(k => new[] { k.Item1, k.Item2 }).ToHashSet(StringComparer.Ordinal);
        MapNode[] nodes = [.. byKey.Values.Where(v => shown.Contains(v.Key)).OrderBy(v => v.Kind == MapNodeKind.Hub ? 0 : 1).ThenBy(v => v.Key, PlaceNames.Order)];

        var start = focus is not null && edges.Keys.Any(k => k.Item1 == focus || k.Item2 == focus) ? focus : null;
        var draftStart = draft is not null && drafted.Legs.Count > 0 ? nodeOf.GetValueOrDefault(draft.Start)?.Key : null;
        HashSet<(string, string)>? lit = (start, draftStart) switch
        {
            ({ } s, _) => [.. Lit(edges.Keys, s, [.. drafted.Numbers.Keys]), .. drafted.Edges],

            // A draft without a focus acts as one on its start (T13.7c, D130, Martin's R4; replaces condition 3 there).
            (null, { } d) => [.. Lit(edges.Keys, d, [.. drafted.Numbers.Keys]), .. drafted.Edges, .. planned, .. extraEdges.Keys],
            _ => planned.Count + extraEdges.Count > 0 ? [.. planned, .. extraEdges.Keys] : null,
        };
        return new RouteMap(nodes, edges, start, lit, active, drafted, extraEdges, inside);
    }

    // From the start and the draft's stations, and back to the start from where they go (Martin's "Rückkanten").
    private static HashSet<(string, string)> Lit(IEnumerable<(string From, string To)> edges, string start, IReadOnlyCollection<string> along)
    {
        (string From, string To)[] all = [.. edges];
        HashSet<string> from = [start, .. along];
        var reached = all.Where(e => from.Contains(e.From)).Select(e => e.To).ToHashSet(StringComparer.Ordinal);
        return [.. all.Where(e => from.Contains(e.From) || (e.To == start && reached.Contains(e.From)))];
    }

    private static double DistanceGm(MapNode a, MapNode b) =>
        Math.Sqrt(Math.Pow(a.X - b.X, 2) + Math.Pow(a.Y - b.Y, 2) + Math.Pow(a.Z - b.Z, 2)) / 1e9;
}

/// <summary>
/// A line of the map between two nodes (K19b): a quadratic Bézier from <see cref="A"/> through the pull of
/// <see cref="Control"/> to <see cref="B"/>, in pixels, y down. A straight line has its control point in the middle.
/// </summary>
public readonly record struct MapArc(MapPoint A, MapPoint Control, MapPoint B)
{
    /// <summary>The point at t = ½, its vertex: half way from the chord's middle to the control point. The arrow and the observed mark sit here.</summary>
    public MapPoint Mid => At(0.5);

    /// <summary>The point at <paramref name="t"/> (0 = A, 1 = B): (1 − t)² A + 2 (1 − t) t C + t² B.</summary>
    public MapPoint At(double t)
    {
        var (a, c, b) = ((1 - t) * (1 - t), 2 * (1 - t) * t, t * t);
        return new((a * A.X) + (c * Control.X) + (b * B.X), (a * A.Y) + (c * Control.Y) + (b * B.Y));
    }
}

/// <summary>The map's lines in pixels (T13.7): where an edge is drawn, and which a pointer hits. Pure, for drawing and hit test alike.</summary>
public static class MapGeometry
{
    /// <summary>A pointer this close to an edge hits it (startprompt 2.6).</summary>
    public const double HitPx = 6;

    /// <summary>A two-way pair's edges lie this far to the right of their way, so both show.</summary>
    public const double TwoWayOffsetPx = 3;

    /// <summary>
    /// An arc bends this many pixels per pixel of its length on the screen up to <see cref="BendKneePx"/> (K19b): flat, a
    /// 100 px edge 10 px, so collinear edges of different length come apart by a tenth of the difference.
    /// </summary>
    public const double BendPerPx = 0.1;

    /// <summary>
    /// From this bend on an arc bends only a quarter as fast (K19b, Martin): the map at fit stays calm, and two long collinear
    /// edges still differ at 24×, which a hard clamp would lay on top of each other again.
    /// </summary>
    public const double BendKneePx = 40;

    /// <summary>The hit test follows an arc along this many chords.</summary>
    public const int ArcSegments = 16;

    // Two ends whose squared distances to the star differ by less than this share are as near (Inner).
    private const double TieTolerance = 1e-9;

    /// <summary>How far an edge <paramref name="lengthPx"/> long bends in its middle: k · length up to the knee, then k/4 more per pixel.</summary>
    public static double Bend(double lengthPx)
    {
        var knee = BendKneePx / BendPerPx;
        return lengthPx <= knee ? BendPerPx * lengthPx : BendKneePx + (BendPerPx / 4 * (lengthPx - knee));
    }

    /// <summary>
    /// The edge from <paramref name="from"/> to <paramref name="to"/> as an arc from rim to rim (K19b). It bends by
    /// <see cref="Bend"/> of the length between the nodes, to the right of the way out from the <paramref name="star"/>
    /// (from the nearer end; as near: the smaller x, then y), so both orders of the ends give the same arc and collinear
    /// edges of one direction bend to one side, apart by their length. A two-way one lies <see cref="TwoWayOffsetPx"/> to
    /// the right of its own way. Nodes closer than their radii: a straight line from centre to centre.
    /// </summary>
    public static MapArc Arc(MapPoint from, MapPoint to, double fromRadius, double toRadius, bool twoWay, MapPoint star)
    {
        var (dx, dy) = (to.X - from.X, to.Y - from.Y);
        var length = Math.Sqrt((dx * dx) + (dy * dy));
        if (length <= fromRadius + toRadius)
        {
            return new(from, Middle(from, to), to);
        }

        var (ux, uy) = (dx / length, dy / length);

        // The right of a way with y down: (-uy, ux); the way out from the star is this one or its reverse.
        var side = Inner(from, to, star) ? 1 : -1;
        var (ox, oy) = twoWay ? (-uy * TwoWayOffsetPx, ux * TwoWayOffsetPx) : (0, 0);
        var a = new MapPoint(from.X + (ux * fromRadius) + ox, from.Y + (uy * fromRadius) + oy);
        var b = new MapPoint(to.X - (ux * toRadius) + ox, to.Y - (uy * toRadius) + oy);

        // The vertex lies half way to the control point: twice the bend off the chord's middle.
        var pull = 2 * Bend(length) * side;
        var middle = Middle(a, b);
        return new(a, new(middle.X - (uy * pull), middle.Y + (ux * pull)), b);
    }

    /// <summary>The index of the arc nearest to <paramref name="point"/> within <paramref name="maxPx"/>; null if none.</summary>
    public static int? Nearest(MapPoint point, IReadOnlyList<MapArc> arcs, double maxPx)
    {
        int? best = null;
        var bestDistance = maxPx;
        for (var i = 0; i < arcs.Count; i++)
        {
            var distance = Distance(point, arcs[i]);
            if (distance <= bestDistance)
            {
                (best, bestDistance) = (i, distance);
            }
        }

        return best;
    }

    /// <summary>From a point to an arc: to the nearest of its <see cref="ArcSegments"/> chords.</summary>
    public static double Distance(MapPoint p, MapArc arc)
    {
        var nearest = double.MaxValue;
        var before = arc.A;
        for (var i = 1; i <= ArcSegments; i++)
        {
            var next = arc.At(i / (double)ArcSegments);
            nearest = Math.Min(nearest, Distance(p, before, next));
            before = next;
        }

        return nearest;
    }

    /// <summary>From a point to a segment: to its nearest point, an end beyond the ends.</summary>
    public static double Distance(MapPoint p, MapPoint a, MapPoint b)
    {
        var (dx, dy) = (b.X - a.X, b.Y - a.Y);
        var squared = (dx * dx) + (dy * dy);
        var t = squared == 0 ? 0 : Math.Clamp((((p.X - a.X) * dx) + ((p.Y - a.Y) * dy)) / squared, 0, 1);
        var (x, y) = (a.X + (t * dx), a.Y + (t * dy));
        return Math.Sqrt(Math.Pow(p.X - x, 2) + Math.Pow(p.Y - y, 2));
    }

    private static MapPoint Middle(MapPoint a, MapPoint b) => new((a.X + b.X) / 2, (a.Y + b.Y) / 2);

    // True when the way out from the star runs from a to b: a is nearer, or as near and first by x, then y. "As near" up
    // to a relative TieTolerance: an L3 lies opposite its planet at the same distance, and the projection's rounding must
    // not choose the side anew at each zoom (K19b).
    private static bool Inner(MapPoint a, MapPoint b, MapPoint star)
    {
        var (da, db) = (Squared(a, star), Squared(b, star));
        return Math.Abs(da - db) > TieTolerance * Math.Max(da, db) ? da < db : a.X != b.X ? a.X < b.X : a.Y <= b.Y;
    }

    private static double Squared(MapPoint p, MapPoint q) => ((p.X - q.X) * (p.X - q.X)) + ((p.Y - q.Y) * (p.Y - q.Y));
}
