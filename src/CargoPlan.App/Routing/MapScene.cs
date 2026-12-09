using CargoPlan.Core.Routing;

namespace CargoPlan.App.Routing;

/// <summary>
/// What the map view draws (T13.7, D128): the graph of the matrix under the filter, every node of the system for the
/// layout (so a filter hides nodes but moves none), the hub the recipe shows (a ring), and the tool tips, built when
/// the pointer asks. A new scene means a new graph; zoom and pan keep it (K4).
/// </summary>
/// <param name="Universe">Every node the system's templates can name: the layout is made of these.</param>
/// <param name="Hub">The recipe's hub (routes.hub or the session's, D123 addendum), ringed; null outside Stanton.</param>
/// <param name="CanPick">A station is in focus and a ship known: a click on a lit edge adds to the custom route (T13.7b).</param>
/// <param name="ExtraToolTip">For an extra of the active route where no edge of the filter lies (gate finding 7a/7b); null: none.</param>
/// <param name="Clusters">
/// The graph's cluster level (K19c.2, <see cref="RouteMap.Collapse"/>): the view draws it at rest below its zoom; null
/// where no planet's board forms one. The tool tips answer for its clusters and bundles too.
/// </param>
/// <param name="PlaceGraph">
/// The graph with the surfaces' places as nodes (K21b, D139): the view draws it from <see cref="RouteMapView.PlaceZoom"/>;
/// null under area "Stellar", whose map stays as it was.
/// </param>
/// <param name="Places">The system's place level, for the layout's rings (<see cref="MapLayout.WithPlaces"/>); laid out with the first scene that has a <paramref name="PlaceGraph"/>.</param>
public sealed record MapScene(
    RouteMap Graph,
    IReadOnlyList<MapNode> Universe,
    StarSystem System,
    string? Hub,
    Func<MapEdge, string> EdgeToolTip,
    Func<MapNode, string> NodeToolTip,
    bool CanPick = false,
    Func<MapExtraEdge, string>? ExtraToolTip = null,
    RouteMap? Clusters = null,
    RouteMap? PlaceGraph = null,
    MapPlaces? Places = null);
