using CargoPlan.Core.Routing;

namespace CargoPlan.Core.Tests;

/// <summary>
/// The map's layout (T13.7, D128): polar about the star, angle and radius to scale; what lies close
/// spreads around the first node in place order at its real angle; labels where they are free. Nodes built here (A10).
/// </summary>
public sealed class MapLayoutTests
{
    private static readonly MapSize View = new(1100, 700);

    [Fact]
    public void The_angle_about_the_star_is_kept()
    {
        MapNode[] nodes = [N("A", 10, 0), N("B", 20, 50), N("C", 40, -120), N("D", 60, 170)];

        var layout = MapLayout.For(nodes, View, TestLabels.Size);

        foreach (var node in nodes)
        {
            Polar(layout, node.Key).Should().BeApproximately(Math.Atan2(node.Y, node.X) * 180 / Math.PI, 1e-6, node.Key);
        }
    }

    [Fact]
    public void The_radius_is_the_distance_to_scale_and_the_farthest_fits_the_view_with_room_for_a_label()
    {
        var layout = MapLayout.For([N("A", 16, 0), N("B", 64, 90)], View, TestLabels.Size);

        (Radius(layout, "B") / Radius(layout, "A")).Should().BeApproximately(4, 1e-9, "64 Gm / 16 Gm, no compression");
        Radius(layout, "B").Should().BeApproximately((View.Height / 2) - MapLayout.MarginPx, 1e-9);
    }

    [Fact]
    public void Close_nodes_spread_around_the_first_in_place_order_at_their_real_angle()
    {
        // Everus with L1 inside and L2 outside, 1.3 Gm each: a few pixels apart without the spread, with a far node out
        // where MIC-L2 lies to set Stanton's scale.
        var layout = MapLayout.For(
            [N("HUR-L2 Faithful Dream Station", 14.14, 0), N("Everus Harbor", 12.85, 0, MapNodeKind.Hub), N("HUR-L1 Green Glade Station", 11.56, 0), N("Far", 47.8, 58.9)],
            View, TestLabels.Size);

        var everus = layout.Points["Everus Harbor"];
        Polar(layout, "Everus Harbor").Should().BeApproximately(0, 1e-9, "the anchor stays where the star puts it");
        var l1 = Relative(layout, "HUR-L1 Green Glade Station", everus);
        var l2 = Relative(layout, "HUR-L2 Faithful Dream Station", everus);
        (l1.Angle, l2.Angle).Should().Be((180, 0), "L1 lies towards the star, L2 away from it");
        l1.Distance.Should().BeApproximately(MapLayout.SpreadPx, 1e-6);
        l2.Distance.Should().BeApproximately(MapLayout.SpreadPx, 1e-6);
    }

    [Fact]
    public void A_cluster_lies_at_its_planet_to_scale_unspread_its_label_outwards_and_a_node_where_the_layout_put_it()
    {
        // K19c.2: a cluster is no node of the layout; it lies where its planet does, by the layout's scale, its label away
        // from the star, shown at every zoom.
        var layout = MapLayout.For(
            [N("Everus Harbor", 12.85, 0, MapNodeKind.Hub), N("HUR-L1 Green Glade Station", 11.56, 0), N("Far", 64, 90)], View, TestLabels.Size);
        var hurston = N("Hurston", 12.85, 0, MapNodeKind.Cluster);

        var at = layout.PointOf(hurston);

        (at.X - layout.Centre.X, at.Y - layout.Centre.Y).Should().Be((12.85 * layout.PixelsPerGm, 0));
        layout.PointOf(N("HUR-L1 Green Glade Station", 11.56, 0)).Should().Be(layout.Points["HUR-L1 Green Glade Station"], "spread as laid out");
        var label = layout.ClusterLabel(hurston, new MapSize(80, 16));
        label.Box(at).X.Should().BeGreaterThan(at.X + MapLayout.Radius(MapNodeKind.Cluster), "the star lies to its left");
        label.Box(at).Y.Should().BeLessThan(at.Y).And.BeGreaterThan(at.Y - 16, "centred on its height");
        (label.Always, label.Width, label.Height).Should().Be((true, 80.0, 16.0));
        MapLayout.Radius(MapNodeKind.Cluster).Should().BeGreaterThan(MapLayout.Radius(MapNodeKind.Hub));
    }

    [Fact]
    public void Members_in_one_direction_keep_a_minimum_angle_apart()
    {
        var layout = MapLayout.For([N("Hub", 30, 0, MapNodeKind.Hub), N("X1", 30.2, 0), N("X2", 30.3, 0)], View, TestLabels.Size);

        var hub = layout.Points["Hub"];
        var (a, b) = (Relative(layout, "X1", hub).Angle, Relative(layout, "X2", hub).Angle);
        Math.Abs(a - b).Should().BeGreaterThanOrEqualTo(MapLayout.MinSpreadDegrees - 1e-9);
    }

    [Fact]
    public void Far_nodes_do_not_spread()
    {
        var layout = MapLayout.For([N("A", 20, 0), N("B", 20, 60)], View, TestLabels.Size);

        Polar(layout, "B").Should().BeApproximately(60, 1e-9);
    }

    [Fact]
    public void The_same_nodes_in_another_order_give_the_same_layout()
    {
        MapNode[] nodes = [N("Hub", 30, 0, MapNodeKind.Hub), N("X1", 30.2, 0), N("X2", 30.3, 0), N("Far", 50, 120)];

        var one = MapLayout.For(nodes, View, TestLabels.Size);
        var other = MapLayout.For([.. nodes.Reverse()], View, TestLabels.Size);

        other.Points.Should().BeEquivalentTo(one.Points);
        other.Labels.Should().BeEquivalentTo(one.Labels);
    }

    [Fact]
    public void Labels_lie_free_of_each_other_and_of_the_nodes()
    {
        MapNode[] nodes = [N("Hub", 30, 0, MapNodeKind.Hub), N("X1", 30.2, 0), N("X2", 29.8, 0), N("Far", 50, 120), N("Near", 31, 10)];

        var layout = MapLayout.For(nodes, View, TestLabels.Size);

        var boxes = nodes.Select(n => layout.Labels[n.Key].Box(layout.Points[n.Key])).ToList();
        foreach (var (box, i) in boxes.Select((b, i) => (b, i)))
        {
            boxes.Where((_, j) => j != i).Should().NotContain(other => other.Intersects(box));
            nodes.Where((_, j) => j != i).Select(n => MapLayout.Disc(layout.Points[n.Key], n.Kind)).Should().NotContain(d => d.Intersects(box));
        }
    }

    [Fact]
    public void A_station_label_with_no_free_place_shows_from_one_and_a_half_hubs_and_surface_always()
    {
        // Eight stations around one hub, spread into one ring: not all eight labels find room at zoom 1.
        MapNode[] nodes =
        [
            N("Hub", 30, 0, MapNodeKind.Hub), N("Hurston (surface)", 30.05, 0, MapNodeKind.Surface),
            .. Enumerable.Range(1, 8).Select(i => N($"Station Number {i}", 30 + (0.01 * i), 0.01 * i)),
        ];

        var layout = MapLayout.For(nodes, View, TestLabels.Size);

        layout.Labels.Values.Should().Contain(l => !l.Free, "the case needs a label without room");
        layout.ShownLabels(1).Should().Contain(["Hub", "Hurston (surface)"]).And.HaveCount(layout.Labels.Count(l => l.Value.Free || l.Value.Always));
        layout.ShownLabels(1.49).Should().BeEquivalentTo(layout.ShownLabels(1));
        layout.ShownLabels(MapLayout.AllLabelsZoom).Should().HaveCount(nodes.Length);
    }

    [Fact]
    public void A_projection_zooms_about_the_view_centre_and_pans()
    {
        var layout = MapLayout.For([N("A", 16, 0)], View, TestLabels.Size);

        var p = layout.Points["A"];
        layout.Project(p, 2, new MapPoint(10, -5)).Should().Be(new MapPoint(550 + (2 * (p.X - 550)) + 10, 350 + (2 * (p.Y - 350)) - 5));
    }

    [Fact]
    public void Places_lie_on_a_ring_about_their_surface_at_their_real_angle_and_the_layout_stays_as_it_was()
    {
        // K21b (D139, P2): Hurston's places a few hundred km from it never part to scale; they go round the surface's
        // point at their real angle, on one radius. Every point and label the layout had stays.
        MapNode[] universe = [N("Everus Harbor", 30, 0, MapNodeKind.Hub), N("Hurston (surface)", 30.001, 0, MapNodeKind.Surface), N("Far", 64, 90)];
        var surface = universe[1];
        MapNode[] ring = [Place("East", surface, 0), Place("North", surface, 90), Place("West", surface, 180)];
        var layout = MapLayout.For(universe, View, TestLabels.Size);

        var placed = layout.WithPlaces(universe, Places(surface, ring), TestLabels.Size);

        placed.Points.Where(p => layout.Points.ContainsKey(p.Key)).Should().BeEquivalentTo(layout.Points);
        placed.Labels.Where(l => layout.Labels.ContainsKey(l.Key)).Should().BeEquivalentTo(layout.Labels);
        var at = placed.Points["Hurston (surface)"];
        ring.Select(p => Relative(placed, p.Key, at).Angle).Should().Equal(0, 90, 180);
        var radius = Relative(placed, "East", at).Distance;
        ring.Should().AllSatisfy(p => Relative(placed, p.Key, at).Distance.Should().BeApproximately(radius, 1e-9));
        (radius * MapLayout.PlaceZoom).Should().BeGreaterThanOrEqualTo(MapLayout.PlaceGapPx - 1e-9, "a place clear of the ring's middle at PlaceZoom");
        placed.Crowded.Should().BeEmpty();
    }

    [Fact]
    public void Places_at_one_angle_keep_the_least_angle_apart_and_PlaceGap_at_PlaceZoom()
    {
        // 25 places as on Hurston, all where the planet lies: none on another, each two PlaceGapPx apart at PlaceZoom.
        MapNode[] universe = [N("Hurston (surface)", 30, 0, MapNodeKind.Surface), N("Far", 64, 90)];
        MapNode[] ring = [.. Enumerable.Range(1, 25).Select(i => Place($"Outpost {i:00}", universe[0], 45))];

        var placed = MapLayout.For(universe, View, TestLabels.Size).WithPlaces(universe, Places(universe[0], ring), TestLabels.Size);

        var points = ring.Select(p => placed.Points[p.Key]).ToList();
        var least = points.SelectMany((a, i) => points.Skip(i + 1).Select(b => Distance(a, b))).Min();
        (least * MapLayout.PlaceZoom).Should().BeGreaterThanOrEqualTo(MapLayout.PlaceGapPx - 1e-6);
        placed.Crowded.Should().BeEmpty();
    }

    [Fact]
    public void A_ring_whose_push_would_go_round_lies_evenly_in_the_same_order()
    {
        // Six places at 0°, one at 200°: from the widest empty arc (after 200°) the six pushed on would pass a full turn.
        MapNode[] universe = [N("Hurston (surface)", 30, 0, MapNodeKind.Surface), N("Far", 64, 90)];
        MapNode[] ring = [.. Enumerable.Range(1, 6).Select(i => Place($"Zero {i}", universe[0], 0)), Place("Lone", universe[0], 200)];

        var placed = MapLayout.For(universe, View, TestLabels.Size).WithPlaces(universe, Places(universe[0], ring), TestLabels.Size);

        var at = placed.Points["Hurston (surface)"];
        string[] round = ["Lone", .. Enumerable.Range(1, 6).Select(i => $"Zero {i}")];
        round.Select((k, i) => Math.Round(Normalized(Relative(placed, k, at).Angle - Relative(placed, "Lone", at).Angle - (i * 360.0 / 7)), 6))
            .Should().AllBeEquivalentTo(0, "evenly, from the lone place on in their order");
        Relative(placed, "Lone", at).Angle.Should().BeApproximately(-160, 1e-6, "the first keeps its real angle");
    }

    [Fact]
    public void The_ring_grows_until_every_place_is_clear_of_the_stations_and_their_labels_at_PlaceZoom()
    {
        // K1 of the approval: a station 24 layout px below the surface, beyond ClusterPx so nothing spreads; 50 places want a
        // ring of 21.9 px, which runs into it. The ring grows, its angles stay.
        MapNode[] universe = [N("Surface (surface)", 30, 0, MapNodeKind.Surface), N("Far", 64, 90)];
        var layout = MapLayout.For(universe, View, TestLabels.Size);
        var below = 24 / layout.PixelsPerGm;
        MapNode station = new("Y", "Y", MapNodeKind.Station, 30e9, -below * 1e9, 0, ["Y"]);
        universe = [.. universe, station];
        layout = MapLayout.For(universe, View, TestLabels.Size);
        Distance(layout.Points["Y"], layout.Points["Surface (surface)"]).Should().BeApproximately(24, 1e-6, "the case: no spread");
        MapNode[] ring = [.. Enumerable.Range(0, 50).Select(i => Place($"P{i:00}", universe[0], i * 7.2))];

        var placed = layout.WithPlaces(universe, Places(universe[0], ring), TestLabels.Size);

        var at = placed.Points["Surface (surface)"];
        var first = MapLayout.PlaceGapPx / (MapLayout.PlaceZoom * 2 * Math.Sin(7.2 / 2 * Math.PI / 180));
        Relative(placed, "P00", at).Distance.Should().BeGreaterThan(first, "the ring grew");
        var y = Zoomed(placed, placed.Points["Y"]);
        var box = placed.Labels["Y"].Box(y);
        foreach (var place in ring)
        {
            var p = Zoomed(placed, placed.Points[place.Key]);
            Distance(p, y).Should().BeGreaterThanOrEqualTo(MapLayout.PlaceGapPx - 1e-6, place.Key);
            ToBox(p, box).Should().BeGreaterThanOrEqualTo(MapLayout.PlaceGapPx - 1e-6, place.Key);
        }

        ring.Select(p => Math.Round(Relative(placed, p.Key, at).Angle, 6)).Should().Equal(ring.Select((_, i) => Math.Round(i * 7.2 > 180 ? (i * 7.2) - 360 : i * 7.2, 6)), "the angles stay");
        placed.Crowded.Should().BeEmpty();
    }

    [Fact]
    public void A_place_label_free_at_PlaceZoom_shows_there_the_others_from_PlaceLabelsZoom_and_none_lies_on_a_station_label()
    {
        MapNode[] universe = [N("Everus Harbor", 30, 0, MapNodeKind.Hub), N("Hurston (surface)", 30.001, 0, MapNodeKind.Surface), N("Far", 64, 90)];
        MapNode[] ring = [.. Enumerable.Range(1, 25).Select(i => Place($"Long Outpost Name {i:00}", universe[1], i * 14.4))];
        var placed = MapLayout.For(universe, View, TestLabels.Size).WithPlaces(universe, Places(universe[1], ring), TestLabels.Size);

        var keys = ring.Select(p => p.Key).ToHashSet();
        var at = placed.ShownLabels(MapLayout.PlaceZoom).Where(keys.Contains).ToList();
        at.Should().NotBeEmpty().And.HaveCountLessThan(25, "the case needs a label without room");
        at.Should().BeEquivalentTo(keys.Where(k => placed.Labels[k].Free));
        placed.ShownLabels(MapLayout.PlaceLabelsZoom).Where(keys.Contains).Should().HaveCount(25);
        // The surface is not drawn where its places are (P5).
        MapRect[] boxes = [.. placed.ShownLabels(MapLayout.PlaceZoom).Where(k => k != "Hurston (surface)").Select(k => placed.Labels[k].Box(Zoomed(placed, placed.Points[k])))];
        boxes.SelectMany((a, i) => boxes.Skip(i + 1).Where(a.Intersects)).Should().BeEmpty();
    }

    [Theory]
    [InlineData(10, 0)]
    [InlineData(-60, -20)]
    [InlineData(-30, -10)]
    public void A_wider_text_keeps_the_side_of_its_label_that_faces_the_node(double dx, double shift)
    {
        // K21b (P5): "Hurston (surface) · 25" in the place the layout found for "Hurston (surface)": right of the node it
        // grows to the right, left of it to the left, centred both ways.
        var label = new MapLabel(dx, -8, 60, 16, Always: true, Free: true);

        label.Widened(80).Should().Be(label with { Dx = dx + shift, Width = 80 });
    }

    private static MapNode Place(string key, MapNode surface, double angleDegrees)
    {
        var a = angleDegrees * Math.PI / 180;
        return new MapNode(key, key, MapNodeKind.Place, surface.X + (1e6 * Math.Cos(a)), surface.Y + (1e6 * Math.Sin(a)), 0, [key]);
    }

    private static MapPlaces Places(MapNode surface, IReadOnlyList<MapNode> ring) => new(
        ring.ToDictionary(p => p.Key, StringComparer.Ordinal), new Dictionary<string, IReadOnlyList<MapNode>>(StringComparer.Ordinal) { [surface.Key] = ring });

    private static double Normalized(double degrees) => ((degrees % 360) + 540) % 360 - 180;

    private static MapPoint Zoomed(MapLayout layout, MapPoint point) => layout.Project(point, MapLayout.PlaceZoom, default);

    private static double Distance(MapPoint a, MapPoint b) => Math.Sqrt(Math.Pow(a.X - b.X, 2) + Math.Pow(a.Y - b.Y, 2));

    private static double ToBox(MapPoint p, MapRect box)
    {
        var dx = Math.Max(Math.Max(box.X - p.X, 0), p.X - box.Right);
        var dy = Math.Max(Math.Max(box.Y - p.Y, 0), p.Y - box.Bottom);
        return Math.Sqrt((dx * dx) + (dy * dy));
    }

    private static MapNode N(string key, double radiusGm, double angleDegrees, MapNodeKind kind = MapNodeKind.Station)
    {
        var a = angleDegrees * Math.PI / 180;
        return new MapNode(key, PlaceNames.Short(key), kind, radiusGm * 1e9 * Math.Cos(a), radiusGm * 1e9 * Math.Sin(a), 0, [key]);
    }

    // The angle about the view's centre (the star) in the star's orientation: y up.
    private static double Polar(MapLayout layout, string key)
    {
        var p = layout.Points[key];
        return Math.Atan2(layout.Centre.Y - p.Y, p.X - layout.Centre.X) * 180 / Math.PI;
    }

    private static double Radius(MapLayout layout, string key)
    {
        var p = layout.Points[key];
        return Math.Sqrt(Math.Pow(p.X - layout.Centre.X, 2) + Math.Pow(p.Y - layout.Centre.Y, 2));
    }

    private static (double Angle, double Distance) Relative(MapLayout layout, string key, MapPoint from)
    {
        var p = layout.Points[key];
        var angle = Math.Round(Math.Atan2(from.Y - p.Y, p.X - from.X) * 180 / Math.PI, 6);
        return (angle == -180 ? 180 : angle, Math.Sqrt(Math.Pow(p.X - from.X, 2) + Math.Pow(p.Y - from.Y, 2)));
    }
}

/// <summary>A label's size without WPF: a little wider than Segoe UI 12 px measures, so a test that passes here passes rendered.</summary>
internal static class TestLabels
{
    public const double CharWidth = 7.5;
    public const double Height = 16;

    public static MapSize Size(string text) => new((text.Length * CharWidth) + 4, Height);
}
