using System.Globalization;
using CargoPlan.Core.Routing;
using CargoPlan.Core.ShipData;
using Xunit.Abstractions;

namespace CargoPlan.Core.Tests;

/// <summary>
/// The map's layout on the pinned release (T13.7, D128): every place the templates of a system name, laid out for the
/// view the overlay gets for the map (K3: 1100 × 700 asserted, 470 × 700 counted). A data test of the baseline (A10).
/// </summary>
public class MapLayoutBaselineTests(ITestOutputHelper output)
{
    private static readonly MapSize Wide = new(1100, 700);

    private static readonly MapSize Narrow = new(470, 700);

    private static readonly Lazy<HaulingData> Data = new(() =>
        ((HaulingLoad.Loaded)HaulingFiles.Load(ActiveShipData.ReadBaseline(ActiveShipData.BaselineFolder))).Data);

    [Theory]
    [InlineData(StarSystem.Stanton)]
    [InlineData(StarSystem.Pyro)]
    public void At_1100_by_700_no_two_shown_labels_overlap_and_from_one_and_a_half_none_at_all(StarSystem system)
    {
        var nodes = Universe(system);
        var layout = MapLayout.For(nodes, Wide, TestLabels.Size);

        var hidden = nodes.Where(n => !layout.ShownLabels(1).Contains(n.Key)).Select(n => n.Label).ToList();
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"{system}: {nodes.Count} nodes, {hidden.Count} labels only from {MapLayout.AllLabelsZoom}×: {string.Join(", ", hidden)}"));
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"{system} at {Narrow.Width} × {Narrow.Height}: {Overlaps(MapLayout.For(nodes, Narrow, TestLabels.Size), 1)} overlapping pairs at 1×, {Overlaps(MapLayout.For(nodes, Narrow, TestLabels.Size), MapLayout.AllLabelsZoom)} at {MapLayout.AllLabelsZoom}× (counted, K3)"));

        Overlaps(layout, 1).Should().Be(0);
        Overlaps(layout, MapLayout.AllLabelsZoom).Should().Be(0);
    }

    [Theory]
    [InlineData("Everus Harbor")]
    [InlineData("Baijini Point")]
    [InlineData("Port Tressler")]
    [InlineData("Seraphim Station")]
    public void A_hubs_angle_about_the_star_is_its_angle_in_the_data(string hub)
    {
        var layout = MapLayout.For(Universe(StarSystem.Stanton), Wide, TestLabels.Size);

        Polar(layout, hub).Should().BeApproximately(RawAngle(hub), 2);
    }

    [Theory]
    [InlineData("HUR-L3 Thundering Express Station", 180)]
    [InlineData("HUR-L4 Melodic Fields Station", 60)]
    [InlineData("HUR-L5 High Course Station", -60)]
    public void HUR_L3_lies_opposite_Everus_across_the_star_and_L4_L5_before_and_behind_it_on_its_orbit(string station, double fromEverus)
    {
        var layout = MapLayout.For(Universe(StarSystem.Stanton), Wide, TestLabels.Size);

        var angle = Polar(layout, station) - Polar(layout, "Everus Harbor");
        Math.Abs(Normalized(angle - fromEverus)).Should().BeLessThanOrEqualTo(2);
    }

    [Theory]
    [InlineData(StarSystem.Stanton, "Lorville", "Hurston (surface)")]
    [InlineData(StarSystem.Stanton, "Ita", "Hurston (surface)")]
    [InlineData(StarSystem.Stanton, "Magda", "Hurston (surface)")]
    [InlineData(StarSystem.Stanton, "Ruptura PAF-I", "Hurston (surface)")]
    [InlineData(StarSystem.Stanton, "Area18", "ArcCorp (surface)")]
    [InlineData(StarSystem.Stanton, "Lyria", "ArcCorp (surface)")]
    [InlineData(StarSystem.Stanton, "Wala", "ArcCorp (surface)")]
    [InlineData(StarSystem.Stanton, "Covalex Distribution Centre S4DC05", "microTech (surface)")]
    [InlineData(StarSystem.Pyro, "Last Landings", "Terminus (surface)")]
    [InlineData(StarSystem.Pyro, "Shepherd's Rest", "Bloom (surface)")]
    [InlineData(StarSystem.Pyro, "Rustville", "Pyro I (surface)")]
    public void A_surface_place_joins_its_nearest_planet(StarSystem system, string place, string node) =>
        MapNodes.For([place], Data.Value.Positions, system)[place].Key.Should().Be(node);

    [Fact]
    public void Ruin_Station_and_the_surface_of_Terminus_under_it_lie_apart()
    {
        var layout = MapLayout.For(Universe(StarSystem.Pyro), Wide, TestLabels.Size);

        var (ruin, terminus) = (layout.Points["Ruin Station"], layout.Points["Terminus (surface)"]);
        Math.Sqrt(Math.Pow(ruin.X - terminus.X, 2) + Math.Pow(ruin.Y - terminus.Y, 2)).Should().BeApproximately(MapLayout.SpreadPx, 1e-6);
    }

    [Theory]
    [InlineData(StarSystem.Stanton)]
    [InlineData(StarSystem.Pyro)]
    public void At_PlaceZoom_every_surfaces_places_lie_PlaceGap_apart_and_clear_of_every_station_and_its_label(StarSystem system)
    {
        // K21b (D139, P2, P3, K1): the pin's rings at 1100 × 700; Hurston (25 places) and microTech (16) are the case.
        var nodes = Universe(system);
        var places = MapNodes.Places(NodeOf(system), Data.Value.Positions, system);
        var layout = MapLayout.For(nodes, Wide, TestLabels.Size).WithPlaces(nodes, places, TestLabels.Size);
        MapNode[] stations = [.. nodes.Where(n => n.Kind is MapNodeKind.Hub or MapNodeKind.Station)];
        MapPoint At(string key) => layout.Project(layout.Points[key], MapLayout.PlaceZoom, default);

        output.WriteLine("| Surface | places | ring px at 1× | least apart px | least to a station px | least to a station's label px |");
        output.WriteLine("|---|---|---|---|---|---|");
        foreach (var (surface, ring) in places.BySurface.OrderBy(s => s.Key, PlaceNames.Order))
        {
            var points = ring.Select(p => At(p.Key)).ToList();
            var apart = points.SelectMany((a, i) => points.Skip(i + 1).Select(b => Distance(a, b))).DefaultIfEmpty(double.PositiveInfinity).Min();
            var toStation = points.SelectMany(p => stations.Select(s => Distance(p, At(s.Key)))).Min();
            var toLabel = points.SelectMany(p => stations.Select(s => ToBox(p, layout.Labels[s.Key].Box(At(s.Key))))).Min();
            var radius = Distance(layout.Points[ring[0].Key], layout.Points[surface]);
            output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"| {surface} | {ring.Count} | {radius:0.00} | {apart:0.0} | {toStation:0.0} | {toLabel:0.0} |"));
            apart.Should().BeGreaterThanOrEqualTo(MapLayout.PlaceGapPx - 1e-6, surface);
            toStation.Should().BeGreaterThanOrEqualTo(MapLayout.PlaceGapPx - 1e-6, surface);
            toLabel.Should().BeGreaterThanOrEqualTo(MapLayout.PlaceGapPx - 1e-6, surface);
        }

        places.BySurface.Keys.Should().Contain(system == StarSystem.Stanton ? ["Hurston (surface)", "microTech (surface)"] : ["Bloom (surface)"]);
        layout.Crowded.Should().BeEmpty();

        // The labels shown at PlaceZoom: the stations' and the free places', none on another (the surfaces are not drawn there).
        MapRect[] boxes = [.. layout.ShownLabels(MapLayout.PlaceZoom).Where(k => !k.EndsWith(" (surface)", StringComparison.Ordinal)).Select(k => layout.Labels[k].Box(At(k)))];
        var placeKeys = places.BySurface.Values.SelectMany(r => r).Select(p => p.Key).ToHashSet();
        output.WriteLine($"{system}: {placeKeys.Count(layout.ShownLabels(MapLayout.PlaceZoom).Contains)} of {placeKeys.Count} place labels shown at {MapLayout.PlaceZoom}×, all from {MapLayout.PlaceLabelsZoom}×");
        boxes.SelectMany((a, i) => boxes.Skip(i + 1).Where(a.Intersects)).Should().BeEmpty();
    }

    private static IReadOnlyDictionary<string, MapNode> NodeOf(StarSystem system)
    {
        var matrix = PortMatrix.Build(Data.Value.Templates, RouteFilter.Everything(system));
        return MapNodes.For(matrix.Pickups.Concat(matrix.Dropoffs), Data.Value.Positions, system);
    }

    private static double Distance(MapPoint a, MapPoint b) => Math.Sqrt(Math.Pow(a.X - b.X, 2) + Math.Pow(a.Y - b.Y, 2));

    private static double ToBox(MapPoint p, MapRect box)
    {
        var dx = Math.Max(Math.Max(box.X - p.X, 0), p.X - box.Right);
        var dy = Math.Max(Math.Max(box.Y - p.Y, 0), p.Y - box.Bottom);
        return Math.Sqrt((dx * dx) + (dy * dy));
    }

    internal static IReadOnlyList<MapNode> Universe(StarSystem system)
    {
        var matrix = PortMatrix.Build(Data.Value.Templates, RouteFilter.Everything(system));
        return [.. MapNodes.For(matrix.Pickups.Concat(matrix.Dropoffs), Data.Value.Positions, system).Values.Distinct()];
    }

    // Pairs of shown labels that share area at zoom.
    private static int Overlaps(MapLayout layout, double zoom)
    {
        MapRect[] boxes = [.. layout.ShownLabels(zoom).Select(k => layout.Labels[k].Box(layout.Project(layout.Points[k], zoom, default)))];
        return boxes.SelectMany((a, i) => boxes.Skip(i + 1).Where(a.Intersects)).Count();
    }

    private static double Polar(MapLayout layout, string key)
    {
        var p = layout.Points[key];
        return Math.Atan2(layout.Centre.Y - p.Y, p.X - layout.Centre.X) * 180 / Math.PI;
    }

    private static double RawAngle(string name)
    {
        var p = Data.Value.Positions.Find(StarSystem.Stanton, name)!;
        return Math.Atan2(p.Y, p.X) * 180 / Math.PI;
    }

    private static double Normalized(double degrees) => ((degrees % 360) + 540) % 360 - 180;
}
