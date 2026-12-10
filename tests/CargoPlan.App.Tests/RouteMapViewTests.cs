using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using CargoPlan.App.Routing;
using CargoPlan.App.Settings;
using CargoPlan.Core.Models;
using CargoPlan.Core.Routing;
using CargoPlan.Core.ShipData;
using CommunityToolkit.Mvvm.Input;
using Xunit.Abstractions;

namespace CargoPlan.App.Tests;

/// <summary>
/// The map view rendered as a control (T13.7, D128; the T13.2 backlog's render test of a Plan tab view): labels in the
/// legend's font, lines solid or dashed, the dimmed and the route's, zoom that only projects (K4). WPF only through
/// <see cref="Sta.Run"/>, in software (A12). The pin's data only where the pin is the test (A10): the label overlap.
/// Env CARGOPLAN_MAP_PNG = a folder: the pin's maps as PNG there, for the picture by hand.
/// </summary>
public sealed class RouteMapViewTests(ITestOutputHelper output)
{
    private const string Tressler = "Port Tressler";
    private const string MicL1 = "MIC-L1 Shallow Frontier Station";
    private const string MicL2 = "MIC-L2 Long Forest Station";
    private const string MicL3 = "MIC-L3 Endless Odyssey Station";
    private const string Everus = "Everus Harbor";
    private const string L1 = "HUR-L1 Green Glade Station";
    private const string L5 = "HUR-L5 High Course Station";
    private const string Baijini = "Baijini Point";

    private static readonly Size Wide = new(1100, 700);

    // K19c.1b: the mechanics run with two values of their own, not the look's defaults: the lock gate set both to 40 %,
    // and with rest == dimmed a pointer that does not dim the rest would pass. The pictures take the defaults.
    private const double Rest = 0.4;

    private const double Dim = 0.25;

    private static readonly DateTime Monday = new(2026, 11, 23, 12, 0, 0, DateTimeKind.Utc);

    private static readonly Positions Places = new(
    [
        P(Everus, "Manmade", 12.849, 0.001), P(L1, "Manmade_VisibleOnInteraction", 11.56, 0),
        P(L5, "Manmade_VisibleOnInteraction", 6.43, -11.13), P(Baijini, "Manmade", 18.59, -22.15),
    ]);

    private static readonly HaulTemplate Seen = T([Everus], [L1], "seen");

    private const string ArcL1 = "ARC-L1 Wide Forest Station";

    // K19c.2: two planets' boards, each station with its parent as in positions.json; the L stations' parent is the star.
    private static readonly Positions Boards = new(
    [
        P("Hurston", "Planet", 12.85, 0, "Stanton"), P(Everus, "Manmade", 12.849, 0.001, "Hurston"), P(L1, "Manmade_VisibleOnInteraction", 11.56, 0, "Stanton"),
        P(L5, "Manmade_VisibleOnInteraction", 6.43, -11.13, "Stanton"),
        P("ArcCorp", "Planet", 18.59, -22.15, "Stanton"), P(Baijini, "Manmade", 18.59, -22.14, "ArcCorp"), P(ArcL1, "Manmade_VisibleOnInteraction", 17.4, -20.7, "Stanton"),
    ]);

    // Hurston → ArcCorp 200,000 aUEC (two pairs), back 100,000; inside Hurston two contracts.
    private static readonly HaulTemplate[] BoardTemplates =
        [T([Everus], [Baijini]), T([L1], [ArcL1]), T([Everus], [L1]), T([Baijini], [Everus]), T([L5], [Everus])];

    private const string Surface = "Hurston (surface)";

    // K21b: the boards with places on Hurston's surface (1,000 km from it) and its moon Ita.
    private static readonly Positions Surfaces = new(
    [
        .. Boards.All, P("Lorville", "LandingZone", 12.8497, -0.0007, "Hurston"), P("Ludlow", "Outpost", 12.8501, 0.0007, "Hurston"),
        P("Ita", "Moon", 12.83, 0.11, "Hurston"),
    ]);

    // Everus → Lorville stellar; Lorville → Ludlow and Lorville → Ita planetary (Hurston's area).
    private static readonly HaulTemplate[] SurfaceTemplates =
        [T([Everus], ["Lorville"]), T(["Lorville"], ["Ludlow"], type: HaulMissionType.Planetary), T(["Lorville"], ["Ita"], type: HaulMissionType.Planetary)];

    [Theory]
    [InlineData(StarSystem.Stanton)]
    [InlineData(StarSystem.Pyro)]
    public void The_pins_map_at_1100_by_700_has_a_label_per_node_and_no_two_shown_labels_overlap(StarSystem system) => Sta.Run(() =>
    {
        var model = PinModel(system);
        var view = Shown(model.Map!);
        (view.RestOpacity, view.DimOpacity) = (MapAppearance.Default.RestOpacity, MapAppearance.Default.DimOpacity);

        // K19c.2: the clusters' labels too; at fit the clusters' and the nodes alone show (Stanton 4 clusters, Pyro 2, P1).
        var clusters = model.Map!.Clusters!.Nodes.Where(n => n.Kind == MapNodeKind.Cluster).Select(n => n.Key).ToList();
        clusters.Should().HaveCount(system == StarSystem.Stanton ? 4 : 2);
        view.Clustered.Should().BeTrue();
        view.Labels.Keys.Should().BeEquivalentTo(model.Map!.Graph.Nodes.Select(n => n.Key).Concat(clusters));
        output.WriteLine($"{system} at fit: {string.Join(", ", view.ShownNodes.Select(n => n.Label))}");
        Rect[] boxes = [.. view.Labels.Values.Where(b => b.Visibility == Visibility.Visible).Select(Box)];
        boxes.SelectMany((a, i) => boxes.Skip(i + 1).Where(b => a.IntersectsWith(b) && Rect.Intersect(a, b) is { Width: > 0, Height: > 0 })).Should().BeEmpty();
        Picture(view, $"map-{system}.png");
        var pictures = Environment.GetEnvironmentVariable("CARGOPLAN_MAP_PNG") is { Length: > 0 };
        var start = system == StarSystem.Stanton ? Everus : "Ruin Station";
        if (pictures)
        {
            // K19c.1 gate: the pointer on the start at rest.
            view.HoverAt(Screen(view, start));
            Picture(view, $"map-{system}-hover-start.png");
            view.HoverAt(new Point(5, 5));

            // K19c.2 gate: about the view's centre at 2× and 3×, then back to fit.
            foreach (var zoom in new[] { 2, 3 })
            {
                view.Project(zoom, default);
                view.UpdateLayout();
                Picture(view, $"map-{system}-{zoom}x.png");
            }

            view.Fit();
            view.UpdateLayout();
        }

        model.FocusCommand.Execute(start);
        view.Scene = model.Map;
        view.UpdateLayout();
        Picture(view, $"map-{system}-focus.png");
        var graph = model.Map!.Graph;
        if (pictures && graph.Nodes.FirstOrDefault(n => n.Key != start && graph.Edges.Where(e => e.From == n.Key || e.To == n.Key).All(e => !graph.IsLit(e)))?.Key is { } dimmed)
        {
            // K19c.1 gate: with the focus, the pointer on a node all of whose edges are dimmed (Pyro's focus touches every node).
            output.WriteLine($"{system}: focus {start}, pointer on {dimmed}");
            view.HoverAt(Screen(view, dimmed));
            Picture(view, $"map-{system}-focus-hover.png");
            view.HoverAt(new Point(5, 5));
        }

        if (system == StarSystem.Stanton && Environment.GetEnvironmentVariable("CARGOPLAN_MAP_PNG") is { Length: > 0 })
        {
            // By hand (gate finding 7a/7b, Martin's condition 1): the pin's Everus ring, its order's dots on Everus → HUR-L1.
            var data = ((HaulingLoad.Loaded)HaulingFiles.Load(ActiveShipData.ReadBaseline(ActiveShipData.BaselineFolder))).Data;
            var ring = Loops.For(data.Templates, data.Positions, ObservedEdges.Empty, CargoPlan.Core.Tests.FrozenShips.Load("hull_b"), HaulRank.Senior, null, Everus)
                .Single(c => c.Kind == LoopKind.LocalRing && c.Start == Everus);
            model.FocusCommand.Execute(Everus);
            model.ShowRoute(Route.From(ring, "Everus Harbor ring", ObservedEdges.Empty, Monday));
            view.Scene = model.Map;
            view.Fit();
            view.UpdateLayout();
            Picture(view, "map-Stanton-everus-ring.png");
            var at = view.Layout!.Project(view.Layout.Points[Everus], 1, default);
            view.ZoomAt(new Point(at.X, at.Y), 120 * 13);
            view.UpdateLayout();
            Picture(view, "map-Stanton-everus-ring-zoom.png");
        }
    });

    [Fact]
    public void At_rest_at_fit_a_planets_board_is_one_node_its_lines_one_bundle_and_its_inside_a_number() => Sta.Run(() =>
    {
        // K19c.2: Hurston's board (Everus, L1, L5) and ArcCorp's (Baijini, ARC-L1) as two nodes.
        var view = Shown(Model(BoardTemplates, places: Boards).Map!);

        view.Clustered.Should().BeTrue();
        view.ShownNodes.Select(n => n.Key).Should().Equal("ArcCorp", "Hurston");
        view.Labels["Hurston"].Should().BeEquivalentTo(new { Text = "Hurston · 3 · 2 inside", Visibility = Visibility.Visible });
        view.Labels["ArcCorp"].Text.Should().Be("ArcCorp · 2");
        view.Labels[Everus].Visibility.Should().Be(Visibility.Collapsed, "a member's label waits for the open map");
        Lines(view).Select(l => (l.From, l.To, l.Opacity, l.Thickness)).Should().BeEquivalentTo(
            [("Hurston", "ArcCorp", Rest, 1.0), ("ArcCorp", "Hurston", Rest, 1.0)]);
    });

    [Fact]
    public void Under_Stellar_there_is_no_place_level_and_a_click_on_the_surface_focuses_it() => Sta.Run(() =>
    {
        // K21b (D139): the Stellar map as before, at every zoom.
        var model = Model(SurfaceTemplates, places: Surfaces);
        var view = Shown(model.Map!);
        view.FocusCommand = model.FocusCommand;

        model.Map!.PlaceGraph.Should().BeNull();
        CentreOn(view, Surface, MapLayout.PlaceZoom);
        view.ShownNodes.Select(n => n.Key).Should().Contain(Surface).And.NotContain("Lorville");
        view.Labels[Surface].Text.Should().Be(Surface);

        view.ClickAt(view.ScreenOf(Surface));
        model.Map!.Graph.Focus.Should().Be(Surface);
    });

    [Fact]
    public void Under_all_areas_the_surface_counts_its_places_and_a_click_zooms_in_where_they_and_their_edges_are_drawn() => Sta.Run(() =>
    {
        // K21b (D139, P5): open map → "Hurston (surface) · 3"; its click → the places at PlaceZoom, outpost → outpost an edge.
        var model = AllAreas(Model(SurfaceTemplates, places: Surfaces));
        var view = Shown(model.Map!);
        view.FocusCommand = model.FocusCommand;
        MapEdge? opened = null;
        view.EdgeCommand = new RelayCommand<MapEdge>(e => opened = e);
        CentreOn(view, Surface, RouteMapView.ExpandZoom);
        view.ShownNodes.Select(n => n.Key).Should().Contain(Surface);
        view.Labels[Surface].Text.Should().Be($"{Surface} · 3");
        Box(view.Labels[Surface]).Contains(view.ScreenOf(Surface)).Should().BeFalse("the wider label keeps clear of its disc");

        var pointer = view.ScreenOf(Surface);
        view.ClickAt(pointer);

        view.Zoom.Should().Be(MapLayout.PlaceZoom);
        (view.ScreenOf(Surface) - pointer).Length.Should().BeLessThan(1e-9, "the surface's place under the pointer");
        model.Map!.Graph.Focus.Should().BeNull("a click on a surface with places zooms, it focuses nothing");
        view.ShownNodes.Select(n => n.Key).Should().Contain(["Lorville", "Ludlow", "Ita", Everus]).And.NotContain(Surface);
        view.Labels["Ludlow"].Visibility.Should().Be(Visibility.Visible);
        var line = Lines(view).Single(l => l.From == "Lorville" && l.To == "Ludlow");
        view.ClickAt(line.Mid);
        opened!.Parts.Select(p => (p.Pickup, p.Dropoff)).Should().Equal(("Lorville", "Ludlow"));
        view.ToolTipAt(view.ScreenOf("Ludlow")).Should().StartWith("Ludlow · Hurston (surface) · 0 out · 1 in");
    });

    [Fact]
    public void The_places_open_from_PlaceZoom_and_close_only_two_notches_below() => Sta.Run(() =>
    {
        var view = Shown(AllAreas(Model(SurfaceTemplates, places: Surfaces)).Map!);
        var at = view.ScreenOf(Surface);

        // From fit: 1.2^12 = 8.9 opens, 7.4 and 6.2 stay (≥ 8 / 1.44), 5.2 closes, 6.2 and 7.4 stay closed, 8.9 opens.
        view.ZoomAt(at, 11 * Mouse.MouseWheelDeltaForOneLine);
        bool[] places = [.. new[] { 1, -1, -1, -1, 1, 1, 1 }.Select(notch =>
        {
            view.ZoomAt(at, notch * Mouse.MouseWheelDeltaForOneLine);
            return view.ShownNodes.Any(n => n.Kind == MapNodeKind.Place);
        })];

        places.Should().Equal(true, true, true, false, false, false, true);
        view.Fit();
        view.ShownNodes.Should().NotContain(n => n.Kind == MapNodeKind.Place);
    });

    [Fact]
    public void At_fit_a_clusters_inside_counts_its_surfaces_contracts_under_all_areas() => Sta.Run(() =>
    {
        // K21b (P6): Everus → L1, L5 → Everus, Everus → Lorville inside under Stellar; Lorville → Ludlow and → Ita too under all areas.
        var model = Model([.. BoardTemplates, .. SurfaceTemplates], places: Surfaces);
        Shown(model.Map!).Labels["Hurston"].Text.Should().Be("Hurston · 3 · 3 inside");

        Shown(AllAreas(model).Map!).Labels["Hurston"].Text.Should().Be("Hurston · 3 · 5 inside");
    });

    [Fact]
    public void The_map_opens_from_2x_and_closes_only_two_notches_below_so_one_notch_back_and_forth_does_not_flip() => Sta.Run(() =>
    {
        var view = Shown(Model(BoardTemplates, places: Boards).Map!);
        var centre = new Point(Wide.Width / 2, Wide.Height / 2);

        bool[] clustered = [.. new[] { 1, 1, 1, 1, -1, -1, -1, 1, 1, 1 }.Select(notch =>
        {
            view.ZoomAt(centre, notch * Mouse.MouseWheelDeltaForOneLine);
            return view.Clustered;
        })];

        // 1.2, 1.44, 1.73, 2.07 open; 1.73, 1.44 still open (≥ 2 / 1.2²); 1.2 closed; 1.44, 1.73 still closed; 2.07 open.
        clustered.Should().Equal(true, true, true, false, false, false, true, true, true, false);
        view.ShownNodes.Select(n => n.Key).Should().Contain(Everus);
    });

    [Fact]
    public void With_a_focus_or_a_route_the_map_stays_open_at_fit() => Sta.Run(() =>
    {
        // K19c.2 (P3): the cluster level is the map at rest; c.1 dims the rest of an open one.
        var model = Model(BoardTemplates, places: Boards);
        model.FocusCommand.Execute(Everus);
        var view = Shown(model.Map!);
        (view.Zoom, view.Clustered).Should().Be((1.0, false));

        model.FocusCommand.Execute(Everus);
        view.Scene = model.Map;
        view.Clustered.Should().BeTrue("the focus gone, at rest again");

        model.ShowRoute(Ring([L1], Out(1, L1)));
        view.Scene = model.Map;
        view.Clustered.Should().BeFalse("a route");
    });

    [Fact]
    public void A_click_on_a_cluster_zooms_to_2x_with_it_under_the_pointer_and_a_double_click_on_free_room_fits_again() => Sta.Run(() =>
    {
        var model = Model(BoardTemplates, places: Boards);
        var view = Shown(model.Map!);
        view.FocusCommand = model.FocusCommand;
        var hurston = view.ScreenOf("Hurston");
        var pointer = new Point(hurston.X + 3, hurston.Y - 2);

        view.ClickAt(pointer);

        (view.Zoom, view.Clustered).Should().Be((RouteMapView.ExpandZoom, false));
        (view.ScreenOf("Hurston") - pointer).Length.Should().BeLessThan(1e-9, "the cluster's place lies under the pointer");
        model.Map!.Graph.Focus.Should().BeNull("a click on a cluster zooms, it focuses nothing (P4)");

        view.DoubleClickAt(new Point(5, 5)).Should().BeTrue();
        (view.Zoom, view.Clustered).Should().Be((1.0, true));
    });

    [Fact]
    public void Pointing_at_a_cluster_lights_its_bundles_and_a_click_on_a_bundle_opens_it_with_every_part() => Sta.Run(() =>
    {
        var view = Shown(Model(BoardTemplates, places: Boards).Map!);
        MapEdge? opened = null;
        view.EdgeCommand = new RelayCommand<MapEdge>(e => opened = e);

        view.HoverAt(view.ScreenOf("ArcCorp"));
        Lines(view).Select(l => (l.From, l.To, l.Opacity, l.Thickness)).Should().BeEquivalentTo(
            [("Hurston", "ArcCorp", 1.0, 2.0), ("ArcCorp", "Hurston", 1.0, 2.0)], "both in their strength: 200,000 and 100,000 aUEC");

        view.HoverAt(new Point(5, 5));
        view.ClickAt(Lines(view).Single(l => l.From == "Hurston").Mid);
        opened!.Parts.Select(p => (p.Pickup, p.Dropoff)).Should().Equal((Everus, Baijini), (L1, ArcL1));
    });

    [Fact]
    public void A_template_edge_is_dashed_an_observed_one_solid_the_dimmed_at_a_quarter_and_the_route_in_its_violet() => Sta.Run(() =>
    {
        // Gate finding 7a/7b: the route's contract solid in its colour, its order dotted with a halo, its station in a pill.
        var model = Model([Seen, T([Everus], [L5]), T([Baijini], [L1])], observed: true);
        model.FocusCommand.Execute(Everus);
        model.ShowRoute(Ring([L5], Out(1, L5)));
        var view = Shown(model.Map!);

        var all = Lines(view);
        var lines = all.Where(l => !l.Halo).ToList();
        lines.Where(l => !l.Route).Should().HaveCount(3);
        all.Where(l => l.Halo).Select(l => (l.From, l.To)).Should().Equal([(Everus, L5), (L5, Everus)], "the order's halo");
        lines.Single(l => l.From == Everus && l.To == L1).Should().BeEquivalentTo(new { Dashed = false, Dimmed = false }, "seen in a scan: solid");
        lines.Single(l => l.From == Everus && l.To == L5 && !l.Route).Should().BeEquivalentTo(new { Dashed = true, Dimmed = false }, "the pools only: dashed");
        lines.Single(l => l.From == Baijini).Should().BeEquivalentTo(new { Opacity = Dim, Thickness = 1.0 }, "the focus is Everus: the rest dimmed, thin (K19c.1)");
        lines.Single(l => l.From == Everus && l.To == L1).Thickness.Should().Be(2, "lit in its strength: 100,000 aUEC");
        lines.Where(l => l.Route && !l.Dashed).Select(l => (l.From, l.To, l.Thickness)).Should().Equal([(Everus, L5, 3.0)], "the contract, solid");
        lines.Where(l => l.Route && l.Dashed).Select(l => (l.From, l.To, l.Thickness)).Should().Equal([(Everus, L5, 2.0), (L5, Everus, 2.0)], "the order, dotted");
        view.Badges.Should().ContainSingle().Which.Key.Should().Be(L5);
        Text(view.Badges[L5]).Should().Be("1");
        view.Badges[L5].Background.Should().Be(RouteBrush);
    });

    [Fact]
    public void While_a_route_runs_without_a_focus_the_edges_off_it_are_dimmed() => Sta.Run(() =>
    {
        var model = Model([T([Everus], [L1]), T([Everus], [Baijini]), T([Baijini], [L1])]);
        model.ShowRoute(Ring([L1], Out(1, L1)));
        var view = Shown(model.Map!);

        Lines(view).Where(l => !l.Route && !l.Halo).Select(l => (l.From, l.To, l.Opacity, l.Thickness)).Should().BeEquivalentTo(
            [(Everus, L1, 1.0, 2.0), (Everus, Baijini, Dim, 1.0), (Baijini, L1, Dim, 1.0)]);
        model.MapLegend.Should().EndWith(" · violet: your plan");
    });

    [Fact]
    public void At_rest_every_edge_is_thin_and_faint_and_no_node_or_label_fades() => Sta.Run(() =>
    {
        // K19c.1: no focus, no route, no pointer: every edge at rest (the look's value) and 1 px, whatever its aUEC; nodes and labels full.
        var view = Shown(Model([T([Everus], [L1]), T([Everus], [Baijini]), T([Baijini], [L1])]).Map!);
        view.Project(2, default);

        Lines(view).Select(l => (l.From, l.To, l.Opacity, l.Thickness)).Should().BeEquivalentTo(
            [(Everus, L1, Rest, 1.0), (Everus, Baijini, Rest, 1.0), (Baijini, L1, Rest, 1.0)]);
        HeadGeometries(view).Should().HaveCount(3, "the heads in the same faint groups");
        view.Labels.Values.Should().OnlyContain(l => l.Opacity == 1);
    });

    [Fact]
    public void Pointing_at_a_node_lights_its_edges_both_ways_in_their_strength_over_the_rest() => Sta.Run(() =>
    {
        var view = Shown(Model([T([Everus], [L1]), T([L1], [Everus]), T([Baijini], [L1]), T([Everus], [Baijini])]).Map!);

        view.HoverAt(Screen(view, L1));

        var lines = Lines(view);
        lines.Select(l => (l.From, l.To, l.Opacity, l.Thickness)).Should().BeEquivalentTo(
            [(Everus, L1, 1.0, 2.0), (L1, Everus, 1.0, 2.0), (Baijini, L1, 1.0, 2.0), (Everus, Baijini, Dim, 1.0)], "to and from HUR-L1, the rest dimmed (K19c.1b, P1)");
        lines.FindIndex(l => l.Opacity == 1).Should().BeGreaterThan(lines.FindLastIndex(l => l.Opacity < 1), "the lit over the faint");
        view.Labels.Values.Should().OnlyContain(l => l.Opacity == 1, "no node fades");
    });

    [Fact]
    public void Pointing_at_an_edge_lights_that_edge_only_not_its_way_back() => Sta.Run(() =>
    {
        var view = Shown(Model([T([Everus], [L1]), T([L1], [Everus]), T([Everus], [Baijini])]).Map!);
        view.Project(3, default);
        var there = Lines(view).Single(l => l.From == Everus && l.To == L1);

        view.HoverAt(there.Mid);

        Lines(view).Select(l => (l.From, l.To, l.Opacity)).Should().BeEquivalentTo(
            [(Everus, L1, 1.0), (L1, Everus, Dim), (Everus, Baijini, Dim)], "the rest dimmed (K19c.1b, P1)");
    });

    [Fact]
    public void The_opacities_at_rest_and_dimmed_come_from_the_look_and_a_change_redraws_at_once() => Sta.Run(() =>
    {
        // K19c.1b (D30): bound by DynamicResource as in the overlay; the settings window's sliders set the resources.
        var fresh = new RouteMapView();
        (fresh.RestOpacity, fresh.DimOpacity).Should().Be((MapAppearance.Default.RestOpacity, MapAppearance.Default.DimOpacity), "without a look: its defaults");
        var view = Shown(Model([T([Everus], [L1]), T([Everus], [Baijini]), T([Baijini], [L1])]).Map!);
        view.Resources["MapRestOpacity"] = 0.7;
        view.Resources["MapDimOpacity"] = 0.15;
        view.SetResourceReference(RouteMapView.RestOpacityProperty, "MapRestOpacity");
        view.SetResourceReference(RouteMapView.DimOpacityProperty, "MapDimOpacity");

        Lines(view).Should().OnlyContain(l => l.Opacity == 0.7, "at rest");
        view.HoverAt(Screen(view, L1));
        Lines(view).Single(l => l.From == Everus && l.To == Baijini).Opacity.Should().Be(0.15, "the pointer dims the rest");

        var redraws = view.Redraws;
        view.Resources["MapDimOpacity"] = 0.5;
        view.Redraws.Should().Be(redraws + 1);
        Lines(view).Single(l => l.From == Everus && l.To == Baijini).Opacity.Should().Be(0.5);
    });

    [Fact]
    public void Free_room_and_leaving_the_map_go_back_to_rest() => Sta.Run(() =>
    {
        var view = Shown(Model([T([Everus], [L1]), T([Everus], [Baijini])]).Map!);

        view.HoverAt(Screen(view, Everus));
        Lines(view).Should().OnlyContain(l => l.Opacity == 1);
        view.HoverAt(new Point(5, 5));
        Lines(view).Should().OnlyContain(l => l.Opacity == Rest, "free room");

        view.HoverAt(Screen(view, Everus));
        view.RaiseEvent(new MouseEventArgs(Mouse.PrimaryDevice, 0) { RoutedEvent = Mouse.MouseLeaveEvent });
        Lines(view).Should().OnlyContain(l => l.Opacity == Rest, "the pointer left the map");
    });

    [Fact]
    public void With_a_focus_pointing_lights_a_dimmed_node_and_away_brings_the_focus_back() => Sta.Run(() =>
    {
        // K19c.1 (P2): the pointer lights in every state, over a focus and a route too; away, the focus's picture again.
        var model = Model([T([Everus], [L1]), T([Baijini], [L1]), T([L5], [Baijini])]);
        model.FocusCommand.Execute(Everus);
        var view = Shown(model.Map!);
        (string?, string?, double, double)[] focus = [(Everus, L1, 1.0, 2.0), (Baijini, L1, Dim, 1.0), (L5, Baijini, Dim, 1.0)];
        Lines(view).Select(l => (l.From, l.To, l.Opacity, l.Thickness)).Should().BeEquivalentTo(focus);

        view.HoverAt(Screen(view, Baijini));
        Lines(view).Select(l => (l.From, l.To, l.Opacity, l.Thickness)).Should().BeEquivalentTo(
            [(Everus, L1, 1.0, 2.0), (Baijini, L1, 1.0, 2.0), (L5, Baijini, 1.0, 2.0)]);

        view.HoverAt(new Point(5, 5));
        Lines(view).Select(l => (l.From, l.To, l.Opacity, l.Thickness)).Should().BeEquivalentTo(focus);
    });

    [Fact]
    public void The_pointer_redraws_once_when_what_it_lights_changes() => Sta.Run(() =>
    {
        var view = Shown(Model([T([Everus], [L1]), T([Everus], [Baijini])]).Map!);
        var (at, redraws) = (Screen(view, Everus), view.Redraws);

        view.HoverAt(at);
        view.HoverAt(new Point(at.X + 1, at.Y));
        view.Redraws.Should().Be(redraws + 1, "within one node nothing changes");
        view.HoverAt(new Point(5, 5));
        view.HoverAt(new Point(6, 5));
        view.Redraws.Should().Be(redraws + 2);
    });

    [Fact]
    public void The_order_is_dotted_in_a_dark_halo_on_the_same_centres_so_it_shows_on_its_contract() => Sta.Run(() =>
    {
        // Martin's condition 1: Everus → HUR-L1 is the contract's line and the order's; the dots must show on it.
        var model = Model([T([Everus], [L1]), T([L1], [Everus])]);
        model.ShowRoute(Ring([L1], Out(1, L1)));
        var view = Shown(model.Map!);

        var lines = Lines(view);
        var dots = lines.Where(l => l.Route && l.Dashed).ToList();
        var halos = lines.Where(l => l.Halo).ToList();
        dots.Should().HaveCount(2);
        halos.Select(l => (l.A, l.B)).Should().Equal(dots.Select(l => (l.A, l.B)), "a halo under each line of dots");
        halos.Should().OnlyContain(h => h.Thickness == 2 + 2 && h.Brush == HaloBrush && h.Period == dots[0].Period, "1 px each side, the same dots");
        dots[0].Period.Should().BeApproximately(6, 1e-9);
        lines.IndexOf(halos[0]).Should().BeGreaterThan(lines.FindIndex(l => l.Route && !l.Dashed), "over the contract");
    });

    [Fact]
    public void An_own_plan_is_drawn_in_the_lines_colour_its_contracts_solid_its_order_dotted_its_numbers_in_white_pills() => Sta.Run(() =>
    {
        // T13.7b in the route's scheme (R1 of gate finding 7a/7b: white, so the active route stays apart).
        var model = Model([T([Everus], [L1]), T([L1], [Everus])]);
        model.ShowShip(CargoPlan.Core.Tests.FrozenShips.Load("hull_b"));
        model.FocusCommand.Execute(Everus);
        model.OpenEdgeCommand.Execute(model.Map!.Graph.Edge(Everus, L1));
        model.AddMissionCommand.Execute(model.EdgePanel!.Rows[0]);
        var view = Shown(model.Map!);

        var white = Lines(view).Where(l => l.Brush == Brushes.White && l.Thickness >= 2).ToList();
        white.Where(l => !l.Dashed).Select(l => (l.From, l.To, l.Thickness)).Should().Equal([(Everus, L1, 3.0)]);
        white.Where(l => l.Dashed).Select(l => (l.From, l.To)).Should().Equal((Everus, L1), (L1, Everus));
        Text(view.DraftBadges[L1]).Should().Be("1");
        view.DraftBadges[L1].Background.Should().Be(Brushes.White);
        view.Badges.Should().BeEmpty();
    });

    [Fact]
    public void A_node_in_the_route_and_the_draft_has_two_pills_that_dont_overlap() => Sta.Run(() =>
    {
        // Martin's condition 2: the route's above left, the draft's above right.
        var model = Model([T([Everus], [L1]), T([L1], [Everus])]);
        model.ShowShip(CargoPlan.Core.Tests.FrozenShips.Load("hull_b"));
        model.ShowRoute(Ring([L1], Out(1, L1)));
        model.FocusCommand.Execute(Everus);
        model.OpenEdgeCommand.Execute(model.Map!.Graph.Edge(Everus, L1));
        model.AddMissionCommand.Execute(model.EdgePanel!.Rows[0]);
        var view = Shown(model.Map!);

        var (route, draft) = (Box(view.Badges[L1]), Box(view.DraftBadges[L1]));
        (route.Width, draft.Width).Should().Match<(double, double)>(w => w.Item1 > 0 && w.Item2 > 0);
        Rect.Intersect(route, draft).Should().Match<Rect>(r => r.IsEmpty || r.Width <= 0 || r.Height <= 0);
        route.Right.Should().BeLessThanOrEqualTo(draft.Left);
        var node = view.Layout!.Project(view.Layout.Points[L1], view.Zoom, view.Pan);
        (route.Right <= node.X && draft.Left >= node.X).Should().BeTrue("left and right of the node");
    });

    [Fact]
    public void An_extra_is_dashed_in_the_routes_colour_and_its_tool_tip_says_extra() => Sta.Run(() =>
    {
        var model = Model([T([Everus], [L1]), T([Everus], [Baijini]), T([L1], [L5])]);
        model.ShowRoute(Ring([L1], Out(1, L1)), [new MapExtra(Baijini, L5, 4, 160_250), new MapExtra(Everus, Baijini, 5, null)]);
        var map = model.Map!;
        var view = Shown(map);

        var extras = Lines(view).Where(l => l.Route && l.Dashed && l.Thickness == 2.5).ToList();
        extras.Select(l => (l.From, l.To)).Should().BeEquivalentTo([(Baijini, L5), (Everus, Baijini)]);
        view.ToolTipAt(extras.Single(l => l.From == Baijini).Mid).Should().Be("Baijini Point → HUR-L5 High Course Station: not in your plan\n+ #4 extra · 160,250 aUEC");
        view.ToolTipAt(extras.Single(l => l.From == Everus).Mid).Should().StartWith("Everus Harbor → Baijini Point: not in your plan\n+ #5 extra\nEverus Harbor → Baijini Point · ",
            "on an edge of the filter the extra comes first, then the edge");
    });

    [Fact]
    public void A_zoom_only_projects_the_same_layout_and_labels_move_keep_their_size_and_stop_at_the_bounds() => Sta.Run(() =>
    {
        var view = Shown(Model([T([Everus], [L1]), T([Everus], [Baijini])]).Map!);
        var layout = view.Layout;
        var labels = view.Labels.Values.ToList();
        var (left, size, redraws) = (Canvas.GetLeft(view.Labels[Baijini]), view.Labels[Baijini].FontSize, view.Redraws);

        view.ZoomAt(new Point(300, 200), 120);

        view.Layout.Should().BeSameAs(layout, "no layout anew (K4)");
        view.Labels.Values.Should().Equal(labels, "the same text blocks, nothing built");
        view.Redraws.Should().Be(redraws + 1);
        view.Zoom.Should().BeApproximately(RouteMapView.ZoomStep, 1e-9);
        Canvas.GetLeft(view.Labels[Baijini]).Should().NotBe(left);
        view.Labels[Baijini].FontSize.Should().Be(size, "text keeps its size");

        for (var i = 0; i < 30; i++)
        {
            view.ZoomAt(new Point(300, 200), 120);
        }

        view.Zoom.Should().Be(RouteMapView.MaxZoom);
        for (var i = 0; i < 60; i++)
        {
            view.ZoomAt(new Point(300, 200), -120);
        }

        view.Zoom.Should().Be(RouteMapView.MinZoom);
    });

    [Fact]
    public void A_new_size_or_a_new_scene_keeps_the_zoom_and_the_part_of_the_map_in_the_middle() => Sta.Run(() =>
    {
        // Gate finding 7b (Martin): resizing the window or a click on an edge (its plan's bar takes room) reset the zoom.
        var model = Model([T([Everus], [L1]), T([Everus], [Baijini])]);
        var view = Shown(model.Map!);
        view.ZoomAt(new Point(700, 200), 360);
        var (zoom, pan, scale) = (view.Zoom, view.Pan, view.Layout!.PixelsPerGm);

        view.Measure(new Size(1100, 560));
        view.Arrange(new Rect(0, 0, 1100, 560));
        view.UpdateLayout();

        view.Zoom.Should().Be(zoom);
        var ratio = view.Layout!.PixelsPerGm / scale;
        ratio.Should().BeLessThan(1, "a smaller view lays the system out smaller");
        (view.Pan.X, view.Pan.Y).Should().Be((pan.X * ratio, pan.Y * ratio), "the point in the middle stays in the middle");

        var before = view.Pan;
        view.Scene = model.Map! with { Hub = null };
        (view.Zoom, view.Pan).Should().Be((zoom, before), "a new scene over the same nodes is no new layout");
    });

    [Fact]
    public void The_arrow_heads_show_from_half_the_wheels_notches_on() => Sta.Run(() =>
    {
        // Gate finding 7b (Martin): at every zoom the heads were too much; from half the notches between all out (0.5x)
        // and all in (6x), no zoom steps: √(0.5 · 6) ≈ 1.73x, the 7th of about 14 notches from all out, the 4th from fit.
        var model = Model([T([Everus], [L1]), T([L1], [Everus]), T([Everus], [Baijini])]);
        model.ShowRoute(Ring([L1], Out(1, L1)));
        var view = Shown(model.Map!);

        RouteMapView.ArrowsFromZoom.Should().BeApproximately(Math.Sqrt(3), 1e-9);
        Heads(view).Should().Be(0, "fit");
        for (var notch = 1; notch <= 3; notch++)
        {
            view.ZoomAt(new Point(550, 350), 120);
        }

        Heads(view).Should().Be(0, "three notches in: 1.73x is just under the half");
        view.ZoomAt(new Point(550, 350), 120);
        Heads(view).Should().Be(3 + 1, "the 4th notch from fit: three edges and the route's contract; the order has none, its pills say it");
    });

    [Fact]
    public void At_24x_Port_Tressler_and_its_L_stations_are_hit_on_their_discs_and_nothing_grows() => Sta.Run(() =>
    {
        // K19 (F19, E1): the zoom ends at 24x, where the pin's Port Tressler, MIC-L1 and MIC-L2 lie far apart; discs, labels
        // and the hit radius stay in screen pixels. Their edges: the next test (K19b).
        string[] three = [Tressler, MicL1, MicL2];
        var model = PinModel(StarSystem.Stanton);
        var scene = model.Map!;
        var view = Shown(scene);
        var layout = view.Layout!;
        var nodes = scene.Graph.Nodes.ToDictionary(n => n.Key);
        RouteMapView.MaxZoom.Should().Be(24);
        RouteMapView.ArrowsFromZoom.Should().BeApproximately(Math.Sqrt(3), 1e-9, "P2: the arrows still come at the 4th notch from fit");

        Point Screen(string key)
        {
            var at = layout.Project(layout.Points[key], view.Zoom, view.Pan);
            return new Point(at.X, at.Y);
        }

        double[] Discs() => [.. Geometries(view).OfType<EllipseGeometry>().Select(e => Math.Round(e.Bounds.Width, 3)).Distinct().Order()];

        // Each node in the middle at 24x is hit on its disc.
        foreach (var key in three)
        {
            CentreOn(view, key, RouteMapView.MaxZoom);
            view.ToolTipAt(Screen(key)).Should().Be(scene.NodeToolTip(nodes[key]), $"{key} at 24x");
        }

        CentreOn(view, Tressler, 6);
        var (label, discs) = (view.Labels[MicL1].DesiredSize, Discs());
        CentreOn(view, Tressler, 24);
        view.Zoom.Should().Be(24);
        view.Labels[MicL1].DesiredSize.Should().Be(label, "text keeps its size at every zoom");
        Discs().Should().Equal(discs, "a node's disc keeps its size at every zoom");
    });

    [Fact]
    public void The_axis_edges_about_Port_Tressler_are_hit_one_by_one_at_6x_and_24x() => Sta.Run(() =>
    {
        // K19b (F19): MIC-L2 – Port Tressler – MIC-L1 – MIC-L3 is nearly one line; the K19 table had 0 px for every edge on it
        // at 6x and 24x. Now each edge has pixels of its own arc in the view where all five offsets across it, −2 to +2 px,
        // take its tool tip (K19's measure). At fit (1x) printed only (E1: the L stations are 30 px apart there, zoom to pick).
        // Tressler → MIC-L1 from 8x (Martin, 08.12.2026): MIC-L3 lies opposite Tressler as far from the star, so the L3 pair
        // bends to the side of Tressler ↔ MIC-L1 and runs 4–6 px beside it at 6x and 7x (measured: 0, 0, 57 px at 6x, 7x, 8x).
        string[] axis = [Tressler, MicL1, MicL2, MicL3];
        var scene = PinModel(StarSystem.Stanton).Map!;
        var view = Shown(scene);
        MapEdge[] edges = [.. scene.Graph.Edges.Where(e => axis.Contains(e.From) && axis.Contains(e.To))];
        edges.Should().NotBeEmpty("the K19 table's axis edges under senior");

        // E2: the longest edge where the stations show and its bend, for the picture gate (halt above ~800 px). K19c.2: fit
        // draws the planets' boards, the stations begin at ExpandZoom; there and below the table's first column.
        view.Project(RouteMapView.ExpandZoom, default);
        var longest = Lines(view).Where(l => !l.Route && !l.Halo).MaxBy(l => (l.B - l.A).Length)!;
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Longest Stanton edge at {RouteMapView.ExpandZoom}x: {longest.From} → {longest.To}, {(longest.B - longest.A).Length:0} px rim to rim, bend {(longest.Mid - new Point((longest.A.X + longest.B.X) / 2, (longest.A.Y + longest.B.Y) / 2)).Length:0.0} px"));

        // The full table in pixels only by hand with the pictures (it costs seconds); else each edge's first own point.
        var table = Environment.GetEnvironmentVariable("CARGOPLAN_MAP_PNG") is { Length: > 0 };
        double[] zooms = [RouteMapView.ExpandZoom, 6, 8, 24];
        Dictionary<MapEdge, int[]> own = edges.ToDictionary(e => e, _ => new int[zooms.Length]);

        // As K19 measured, by node: each axis node in the middle in turn, every axis edge measured there, the best taken.
        for (var z = 0; z < zooms.Length; z++)
        {
            foreach (var node in axis)
            {
                CentreOn(view, node, zooms[z]);
                if (node == Tressler)
                {
                    Picture(view, string.Create(CultureInfo.InvariantCulture, $"map-Stanton-tressler-{zooms[z]}x.png"));
                }

                var drawn = Lines(view).Where(l => !l.Route && !l.Halo).ToList();
                foreach (var edge in edges)
                {
                    // K21b: an arc wholly outside the view is not drawn; it has no pixel in the view (OneByOne) either way.
                    if (drawn.SingleOrDefault(l => l.From == edge.From && l.To == edge.To) is { } line && (table || own[edge][z] == 0))
                    {
                        own[edge][z] = Math.Max(own[edge][z], OwnPx(view, line.Arc, scene.EdgeToolTip(edge), firstOnly: !table));
                    }
                }
            }
        }

        output.WriteLine("| Edge | 2x | 6x | 8x | 24x |");
        output.WriteLine("|---|---|---|---|---|");
        foreach (var (edge, px) in own)
        {
            output.WriteLine($"| {Short(edge.From)} → {Short(edge.To)} | {string.Join(" | ", px.Select(p => $"{p} px"))} |");
        }

        static bool Late(MapEdge e) => e.From == Tressler && e.To == MicL1;
        own.Where(o => o.Value[3] == 0).Select(o => $"{o.Key.From} → {o.Key.To}").Should().BeEmpty("every axis edge is hit on its own at 24x");
        own.Where(o => o.Value[1] == 0 && !Late(o.Key)).Select(o => $"{o.Key.From} → {o.Key.To}").Should().BeEmpty("and at 6x");
        own.Where(o => Late(o.Key)).Should().ContainSingle().Which.Value[2].Should().BePositive("Tressler → MIC-L1 from 8x");
    });

    [Fact]
    public void An_arrow_head_sits_in_the_middle_of_its_line_and_is_ten_pixels_long() => Sta.Run(() =>
    {
        // Gate finding 7b (Martin): a little larger, in the middle of the line, not at its end.
        var view = Shown(Model([T([Everus], [Baijini])]).Map!);

        // The edge's middle in the middle of the view at 24x (K21b: an arc wholly outside the view is not drawn).
        var (c, e, b) = (view.Layout!.Centre, view.Layout.Points[Everus], view.Layout.Points[Baijini]);
        var (mx, my) = ((e.X + b.X) / 2, (e.Y + b.Y) / 2);
        view.Project(RouteMapView.MaxZoom, new MapPoint(-RouteMapView.MaxZoom * (mx - c.X), -RouteMapView.MaxZoom * (my - c.Y)));

        // K19b: the middle of the arc, its vertex; the head points along the chord (the tangent there).
        var line = Lines(view).Single();
        var head = HeadGeometries(view).Single().Bounds;
        var middle = line.Mid;
        (middle - new Point((line.A.X + line.B.X) / 2, (line.A.Y + line.B.Y) / 2)).Length.Should().BeGreaterThan(3, "an arc, not the chord");

        (head.X + (head.Width / 2) - middle.X).Should().BeInRange(-3, 3);
        (head.Y + (head.Height / 2) - middle.Y).Should().BeInRange(-3, 3);
        Math.Max(head.Width, head.Height).Should().BeGreaterThanOrEqualTo(RouteMapView.ArrowLength - 0.5);
    });

    [Fact]
    public void The_wheel_zooms_about_the_pointer_and_fit_goes_back() => Sta.Run(() =>
    {
        var view = Shown(Model([T([Everus], [Baijini])]).Map!);
        var before = view.Layout!.Project(view.Layout.Points[Baijini], 1, default);

        view.ZoomAt(new Point(before.X, before.Y), 240);

        var after = view.Layout.Project(view.Layout.Points[Baijini], view.Zoom, view.Pan);
        (after.X, after.Y).Should().Be((before.X, before.Y), "what lies under the pointer stays there");

        view.PanBy(new Vector(20, -10));
        view.Fit();
        (view.Zoom, view.Pan).Should().Be((1, default(MapPoint)));
    });

    [Fact]
    public void The_tool_tip_under_the_pointer_is_the_nodes_or_the_nearest_edges_and_free_room_has_none() => Sta.Run(() =>
    {
        var map = Model([T([Everus], [Baijini])]).Map!;
        var view = Shown(map);
        var e = view.Layout!.Points[Everus];

        view.ToolTipAt(new Point(e.X, e.Y)).Should().Be(map.NodeToolTip(map.Graph.Nodes.Single(n => n.Key == Everus)));
        view.ToolTipAt(Lines(view).Single().Mid).Should().Be(map.EdgeToolTip(map.Graph.Edge(Everus, Baijini)!), "on the arc's vertex");
        view.ToolTipAt(new Point(5, 5)).Should().BeNull();
    });

    private static Brush RouteBrush { get; } = new SolidColorBrush(Color.FromRgb(0xE0, 0x40, 0xFB));

    private static Brush HaloBrush { get; } = new SolidColorBrush(Color.FromRgb(0x14, 0x14, 0x14));

    private static Route Ring(IReadOnlyList<string> stations, params Placeholder[] placeholders) =>
        new("Everus Harbor ring", Monday, Everus, LoopKind.LocalRing, StarSystem.Stanton, stations, placeholders, []);

    private static Placeholder Out(int id, string to) =>
        new(id, RecipeKind.Bulk, $"t-{id}", "Senior Rank - Medium Cargo Haul", 100_000, [new HaulLeg("Gold", 10, 64, CrateSize.Sixteen)], [to]);

    private static string Text(Border badge) => ((TextBlock)badge.Child).Text;

    private static Rect Box(FrameworkElement element)
    {
        element.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        return new(Canvas.GetLeft(element), Canvas.GetTop(element), element.DesiredSize.Width, element.DesiredSize.Height);
    }

    // The view at the overlay's size for the map, with the legend's style pinned to Segoe UI 12 px (the font of CI; a
    // machine at 110 % would measure 11 px) and the status line's colour.
    private static RouteMapView Shown(MapScene scene)
    {
        var view = new RouteMapView();
        view.Resources["LegendTextStyle"] = new Style(typeof(TextBlock))
        {
            Setters =
            {
                new Setter(TextBlock.FontFamilyProperty, new FontFamily("Segoe UI")), new Setter(TextBlock.FontSizeProperty, 12.0),
                new Setter(TextBlock.ForegroundProperty, Brushes.White),
            },
        };
        view.Resources["LegendForegroundBrush"] = Brushes.White;
        view.Resources["MapRouteBrush"] = RouteBrush;
        view.Resources["MapHaloBrush"] = HaloBrush;
        view.RestOpacity = Rest;
        view.DimOpacity = Dim;
        view.Scene = scene;
        view.Measure(Wide);
        view.Arrange(new Rect(Wide));
        view.UpdateLayout();
        return view;
    }

    // A node where the view draws it.
    private static Point Screen(RouteMapView view, string key) => view.ScreenOf(key);

    // One node in the middle of the view at zoom: at = c + zoom (p − c) + pan.
    private static void CentreOn(RouteMapView view, string key, double zoom)
    {
        var (c, p) = (view.Layout!.Centre, view.Layout.Points[key]);
        view.Project(zoom, new MapPoint(-zoom * (p.X - c.X), -zoom * (p.Y - c.Y)));
        view.UpdateLayout();
    }

    // K19's measure in pixels: how much of the arc, in the view, takes the pointer on its own (OneByOne), probed every 2 px
    // along it. Its ends lie in the nodes' discs and take the node. With firstOnly it stops at the first such point (> 0).
    private static int OwnPx(RouteMapView view, MapArc arc, string tip, bool firstOnly)
    {
        const int Steps = 4000;
        const double ProbePx = 2;
        var length = Enumerable.Range(1, Steps).Sum(i => Distance(arc.At((i - 1) / (double)Steps), arc.At(i / (double)Steps)));
        var step = length / Steps;
        var stride = Math.Max(1, (int)Math.Ceiling(ProbePx / step));
        var hits = 0;
        for (var i = 0; i <= Steps; i += stride)
        {
            hits += OneByOne(view, arc, i / (double)Steps, tip) ? 1 : 0;
            if (firstOnly && hits > 0)
            {
                break;
            }
        }

        return (int)Math.Round(hits * stride * step);
    }

    private static double Distance(MapPoint a, MapPoint b) => Math.Sqrt(Math.Pow(b.X - a.X, 2) + Math.Pow(b.Y - a.Y, 2));

    // K19's measure: the point at t on the arc lies in the view, and all five offsets across the arc (−2 to +2 px) take
    // the edge's tool tip, not a node's and not another edge's.
    private static bool OneByOne(RouteMapView view, MapArc arc, double t, string tip)
    {
        var at = arc.At(t);
        if (at.X < 0 || at.Y < 0 || at.X > view.ActualWidth || at.Y > view.ActualHeight)
        {
            return false;
        }

        // The tangent of a quadratic Bézier: 2 (1 − t) (C − A) + 2 t (B − C); across it, its normal.
        var (tx, ty) = ((2 * (1 - t) * (arc.Control.X - arc.A.X)) + (2 * t * (arc.B.X - arc.Control.X)), (2 * (1 - t) * (arc.Control.Y - arc.A.Y)) + (2 * t * (arc.B.Y - arc.Control.Y)));
        var length = Math.Sqrt((tx * tx) + (ty * ty));
        var (nx, ny) = (-ty / length, tx / length);
        return Enumerable.Range(-2, 5).All(o => view.ToolTipAt(new Point(at.X + (o * nx), at.Y + (o * ny))) == tip);
    }

    private static string Short(string station) => station.Split(' ')[0] == "Port" ? "Tressler" : station.Split(' ')[0];

    private static Rect Box(TextBlock block) => new(Canvas.GetLeft(block), Canvas.GetTop(block), block.ActualWidth, block.ActualHeight);

    /// <param name="Period">The pen's dash pattern in pixels (its lengths are in the thickness); 0 for a solid line.</param>
    /// <param name="Control">The arc's control point (K19b): a quadratic Bézier from A to B.</param>
    /// <param name="Opacity">The product of the opacities it is drawn under (K19c.1: 1, else the look's at rest or dimmed).</param>
    private sealed record Line(
        string? From, string? To, bool Dashed, bool Route, Brush Brush, double Thickness, Point A = default, Point B = default, bool Halo = false, double Period = 0,
        Point Control = default, double Opacity = 1)
    {
        public bool Dimmed => Opacity < 1;

        public MapArc Arc => new(new(A.X, A.Y), new(Control.X, Control.Y), new(B.X, B.Y));

        /// <summary>The arc's middle, its vertex: where its arrow and its observed mark sit.</summary>
        public Point Mid => new(Arc.Mid.X, Arc.Mid.Y);
    }

    // Every geometry the drawing holds.
    private static List<Geometry> Geometries(RouteMapView view)
    {
        List<Geometry> all = [];
        void Walk(Drawing d)
        {
            if (d is DrawingGroup g)
            {
                foreach (var child in g.Children)
                {
                    Walk(child);
                }
            }
            else if (d is GeometryDrawing { Geometry: { } geometry })
            {
                all.Add(geometry);
            }
        }

        Walk(VisualTreeHelper.GetDrawing(Host(view)) ?? new DrawingGroup());
        return all;
    }

    // The drawing's lines, told apart by their pens; each mapped back to its edge or leg by its ends.
    private static List<Line> Lines(RouteMapView view)
    {
        var drawing = VisualTreeHelper.GetDrawing(Host(view)) ?? new DrawingGroup();
        // The nodes drawn, a cluster's too (K19c.2), where they are drawn.
        var points = view.ShownNodes.ToDictionary(n => n.Key, n => view.ScreenOf(n.Key));
        string? Near(Point p) => points.MinBy(kv => (Math.Pow(kv.Value.X - p.X, 2) + Math.Pow(kv.Value.Y - p.Y, 2))).Key;
        List<Line> lines = [];
        void Walk(Drawing d, double opacity)
        {
            switch (d)
            {
                case DrawingGroup g:
                    foreach (var child in g.Children)
                    {
                        Walk(child, opacity * g.Opacity);
                    }

                    break;
                // K19b: every line between two nodes is a stroked quadratic Bézier, one figure of one segment.
                case GeometryDrawing { Geometry: StreamGeometry geometry, Pen: { } pen }:
                    var figure = PathGeometry.CreateFromGeometry(geometry).Figures.Single();
                    var curve = (QuadraticBezierSegment)figure.Segments.Single();
                    var route = pen.Brush == view.TryFindResource("MapRouteBrush");
                    var halo = pen.Brush == view.TryFindResource("MapHaloBrush");
                    var dashed = pen.DashStyle is { } style && style != DashStyles.Solid && style.Dashes.Count > 0;
                    var period = dashed ? pen.DashStyle!.Dashes.Sum() * pen.Thickness : 0;
                    lines.Add(new Line(
                        Near(figure.StartPoint), Near(curve.Point2), dashed, route, pen.Brush, pen.Thickness, figure.StartPoint, curve.Point2, halo, period, curve.Point1, opacity));
                    break;
            }
        }

        Walk(drawing, 1);
        return lines;
    }

    private static int Heads(RouteMapView view) => HeadGeometries(view).Count;

    // The arrow heads: filled stream geometries without a pen (the lines are stroked ones, K19b), no disc.
    private static List<Geometry> HeadGeometries(RouteMapView view)
    {
        List<Geometry> heads = [];
        void Walk(Drawing d)
        {
            if (d is DrawingGroup g)
            {
                foreach (var child in g.Children)
                {
                    Walk(child);
                }
            }
            else if (d is GeometryDrawing { Geometry: StreamGeometry head, Pen: null })
            {
                heads.Add(head);
            }
        }

        Walk(VisualTreeHelper.GetDrawing(Host(view)) ?? new DrawingGroup());
        return heads;
    }

    private static Visual Host(RouteMapView view) =>
        Enumerable.Range(0, VisualTreeHelper.GetChildrenCount(view)).Select(i => VisualTreeHelper.GetChild(view, i)).OfType<FrameworkElement>()
            .Where(c => c is not TextBlock).Select(c => (Visual)VisualTreeHelper.GetChild(c, 0)).First();

    private static RoutesViewModel Model(IReadOnlyList<HaulTemplate> templates, bool observed = false, Positions? places = null)
    {
        var edges = observed ? Observed() : null;
        var model = new RoutesViewModel(new HaulingLoad.Loaded(new HaulingData(templates, places ?? Places), []), new ShipDataVersion(2026, 11, 2), RoutesSettings.Default, null, edges);
        model.PreviousCommand.Execute("view");
        return model;
    }

    // A scan of the "seen" template from Everus to L1.
    private static ObservedEdges Observed()
    {
        var key = new ObservationKey(HaulContractor.Covalex, HaulRank.Senior, HaulSize.Medium, false, 100_000, ["Gold"]);
        var scan = new ObservedScan(key, null, [Everus], [new ObservedDelivery(L1, "Gold", 30)], Monday);
        return ObservedEdges.From(new Observations([Observation.Of(scan).With(scan)]), [Seen], Places);
    }

    // By hand (B23 gate, Martin): a real routes.json, read and matched as at the start; prints the counts, every none with
    // its reason and every name resolved one letter off. Same number as SurfaceScansMatchTests on the fixture of that day,
    // at least 138 of 148 after the rescans at Port Tressler (E1, B23b). Env CARGOPLAN_ROUTES_JSON (CIG material, never
    // into the repo).
    [Fact]
    public void A_real_routes_json_matches_as_at_the_start()
    {
        if (Environment.GetEnvironmentVariable("CARGOPLAN_ROUTES_JSON") is not { Length: > 0 } path)
        {
            return;
        }

        var data = ((HaulingLoad.Loaded)HaulingFiles.Load(ActiveShipData.ReadBaseline(ActiveShipData.BaselineFolder))).Data;
        var book = RoutesBook.Load(path, data.Positions);

        var observed = ObservedEdges.From(book.Observations, data.Templates, data.Positions);

        output.WriteLine($"{book.Observations.Entries.Count} observations: {observed.Matched} matched, {observed.Ambiguous} ambiguous, {observed.None} none");
        foreach (var (key, reason) in observed.Unmatched)
        {
            output.WriteLine($"  none {key}: {reason}");
        }

        foreach (var hit in PlaceMatch.ByDistance(book.Observations.Entries, data.Positions))
        {
            output.WriteLine($"  resolved '{hit.Read}' as {hit.Position!.Name} (distance 1)");
        }

        observed.Matched.Should().BeGreaterThanOrEqualTo(126, "the anchor of B23");
    }

    // By hand (K19c.2 gate condition, Martin): a real routes.json, folded as at the start; at fit every observed edge between
    // two clusters is part of an observed bundle between them, under the default area and under all areas. Env
    // CARGOPLAN_ROUTES_JSON (CIG material, never into the repo), pictures with CARGOPLAN_MAP_PNG.
    [Fact]
    public void Observed_edges_between_two_boards_are_bundled_between_their_clusters_at_fit() => Sta.Run(() =>
    {
        if (Environment.GetEnvironmentVariable("CARGOPLAN_ROUTES_JSON") is not { Length: > 0 } path)
        {
            return;
        }

        var load = HaulingFiles.Load(ActiveShipData.ReadBaseline(ActiveShipData.BaselineFolder));
        var data = ((HaulingLoad.Loaded)load).Data;
        var book = RoutesBook.Load(path, data.Positions);
        var observed = ObservedEdges.From(book.Observations, data.Templates, data.Positions);
        output.WriteLine($"{book.Observations.Entries.Count} observations: {observed.Matched} matched, {observed.Ambiguous} ambiguous, {observed.None} none");
        var model = new RoutesViewModel(load, new ShipDataVersion(2026, 11, 2), RoutesSettings.Default with { Rank = RoutesSettings.AnyRank }, null, observed);
        model.PreviousCommand.Execute("view");
        var view = Shown(model.Map!);
        (view.RestOpacity, view.DimOpacity) = (MapAppearance.Default.RestOpacity, MapAppearance.Default.DimOpacity);
        var hubs = BoardHubs.ByArea.Values.ToHashSet();
        var bundled = 0;
        foreach (var area in new[] { model.AreaLabel, "All areas" })
        {
            while (model.AreaLabel != area)
            {
                model.NextCommand.Execute("area");
            }

            view.Scene = model.Map;
            view.Fit();
            view.UpdateLayout();
            var clusters = model.Map!.Clusters!;
            string KeyOf(string node) => clusters.Nodes.FirstOrDefault(c => c.Kind == MapNodeKind.Cluster
                && model.Map.Graph.Nodes.Single(n => n.Key == node).Places.Any(c.Places.Contains))?.Key ?? node;
            view.Clustered.Should().BeTrue();
            var between = model.Map.Graph.Edges.Where(e => e.Observed && KeyOf(e.From) != KeyOf(e.To)).ToList();
            foreach (var edge in between)
            {
                var (from, to) = (KeyOf(edge.From), KeyOf(edge.To));
                var bundle = view.ShownEdges.Should().ContainSingle(b => b.From == from && b.To == to).Subject;
                bundle.Observed.Should().BeTrue();
                bundle.Parts.Should().Contain(edge.Parts.Where(p => p.Cell.Observed));
                output.WriteLine($"{area}: {(hubs.Contains(edge.From) && hubs.Contains(edge.To) ? "hub → hub " : "")}{edge.From} → {edge.To} ●, in {bundle.From} → {bundle.To} ({bundle.Count} pairs, Σ {bundle.RewardSum:N0} aUEC)");
            }

            bundled += between.Count;
            output.WriteLine($"{area}: {between.Count} observed edges between boards, {view.ShownEdges.Count(e => e.Observed)} observed bundles of {view.ShownEdges.Count} lines at fit");
            Picture(view, $"map-Stanton-observed-{area.Replace(' ', '-').ToLowerInvariant()}.png");
        }

        bundled.Should().BePositive("the routes.json names edges between boards");
    });

    private static RoutesViewModel PinModel(StarSystem system)
    {
        var load = HaulingFiles.Load(ActiveShipData.ReadBaseline(ActiveShipData.BaselineFolder));
        var model = new RoutesViewModel(load, new ShipDataVersion(2026, 11, 2), RoutesSettings.Default with { Rank = "senior" }, null);
        if (system == StarSystem.Pyro)
        {
            model.NextCommand.Execute("system");
        }

        model.PreviousCommand.Execute("view");
        return model;
    }

    // By hand (K21b, Commit 0): the pin's map per scene against a golden folder made on the code before; "Stellar" must stay
    // bit for bit (D139). Env CARGOPLAN_MAP_GOLDEN = a folder outside the repo (CIG names in the pictures): a missing
    // <name>.sha256 is written with its PNG, a present one compared; a mismatch leaves <name>.actual.png beside it. The
    // "all areas" scenes are written each run, not compared: their cluster labels count the surfaces' contracts (P6).
    [Fact]
    public void The_pins_map_under_Stellar_matches_its_golden_pictures() => Sta.Run(() =>
    {
        if (Environment.GetEnvironmentVariable("CARGOPLAN_MAP_GOLDEN") is not { Length: > 0 } folder)
        {
            return;
        }

        Directory.CreateDirectory(folder);
        List<string> written = [];
        List<string> differ = [];
        var compared = 0;
        void Golden(RouteMapView view, string name, bool compare = true)
        {
            view.UpdateLayout();
            var bitmap = Render(view);
            var pixels = new byte[(int)Wide.Width * (int)Wide.Height * 4];
            bitmap.CopyPixels(pixels, (int)Wide.Width * 4, 0);
            var hash = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(pixels));
            var sha = Path.Combine(folder, name + ".sha256");
            if (!compare || !File.Exists(sha))
            {
                Save(bitmap, Path.Combine(folder, name + ".png"));
                File.WriteAllText(sha, hash);
                written.Add(name);
                return;
            }

            compared++;
            if (File.ReadAllText(sha).Trim() != hash)
            {
                Save(bitmap, Path.Combine(folder, name + ".actual.png"));
                differ.Add(name);
            }
        }

        foreach (var system in new[] { StarSystem.Stanton, StarSystem.Pyro })
        {
            var model = PinModel(system);
            var view = Shown(model.Map!);
            (view.RestOpacity, view.DimOpacity) = (MapAppearance.Default.RestOpacity, MapAppearance.Default.DimOpacity);
            var surface = model.Map!.Universe.Where(n => n.Kind == MapNodeKind.Surface).MaxBy(n => n.Places.Count)!.Key;
            var hub = system == StarSystem.Stanton ? Everus : "Ruin Station";
            Golden(view, $"{system}-stellar-fit");
            foreach (var zoom in new[] { 2, 3 })
            {
                view.Project(zoom, default);
                Golden(view, $"{system}-stellar-{zoom}x");
            }

            foreach (var zoom in new[] { 8, 24 })
            {
                CentreOn(view, surface, zoom);
                Golden(view, $"{system}-stellar-surface-{zoom}x");
                CentreOn(view, hub, zoom);
                Golden(view, $"{system}-stellar-hub-{zoom}x");
            }

            view.Fit();
            model.FocusCommand.Execute(hub);
            view.Scene = model.Map;
            Golden(view, $"{system}-stellar-focus");
            model.FocusCommand.Execute(hub);

            if (system == StarSystem.Stanton)
            {
                var data = ((HaulingLoad.Loaded)HaulingFiles.Load(ActiveShipData.ReadBaseline(ActiveShipData.BaselineFolder))).Data;
                var ring = Loops.For(data.Templates, data.Positions, ObservedEdges.Empty, CargoPlan.Core.Tests.FrozenShips.Load("hull_b"), HaulRank.Senior, null, Everus)
                    .Single(c => c.Kind == LoopKind.LocalRing && c.Start == Everus);
                model.ShowRoute(Route.From(ring, "Everus Harbor ring", ObservedEdges.Empty, Monday));
                view.Scene = model.Map;
                view.Fit();
                Golden(view, "Stanton-stellar-everus-ring");
                CentreOn(view, Everus, 8);
                Golden(view, "Stanton-stellar-everus-ring-8x");
                model.ShowRoute(null);
            }

            // All areas: written for the picture, not compared.
            while (model.AreaLabel != "All areas")
            {
                model.NextCommand.Execute("area");
            }

            view.Scene = model.Map;
            view.Fit();
            Golden(view, $"{system}-all-fit", compare: false);
            view.Project(2, default);
            Golden(view, $"{system}-all-2x", compare: false);
            CentreOn(view, surface, 8);
            Golden(view, $"{system}-all-surface-8x", compare: false);
        }

        output.WriteLine($"{folder}: {compared} compared, {differ.Count} differ, {written.Count} written ({string.Join(", ", written)})");
        differ.Should().BeEmpty("the map under Stellar stays bit for bit (D139)");
    });

    // By hand: the view as a PNG into CARGOPLAN_MAP_PNG, on the overlay's dark background.
    private static void Picture(RouteMapView view, string name)
    {
        if (Environment.GetEnvironmentVariable("CARGOPLAN_MAP_PNG") is not { Length: > 0 } folder)
        {
            return;
        }

        Directory.CreateDirectory(folder);
        Save(Render(view), Path.Combine(folder, name));
    }

    // The view at the wide size on the overlay's dark background.
    private static RenderTargetBitmap Render(RouteMapView view)
    {
        var background = new DrawingVisual();
        using (var dc = background.RenderOpen())
        {
            dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(0x10, 0x14, 0x1C)), null, new Rect(Wide));
        }

        var bitmap = new RenderTargetBitmap((int)Wide.Width, (int)Wide.Height, 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(background);
        bitmap.Render(view);
        return bitmap;
    }

    private static void Save(BitmapSource bitmap, string path)
    {
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using var file = File.Create(path);
        encoder.Save(file);
    }

    private static HaulTemplate T(string[] pickups, string[] dropoffs, string? uuid = null, HaulMissionType type = HaulMissionType.Stellar) => new(
        uuid ?? Guid.NewGuid().ToString("N"), "d", HaulContractor.Covalex, "Senior Rank - Medium Cargo Haul", HaulRank.Senior, HaulSize.Medium, false,
        HaulShape.AToB, 1, StarSystem.Stanton, "Stanton1", type, null, 100_000, [new HaulLeg("Gold", 10, 64, CrateSize.Sixteen)], pickups, dropoffs);

    // The area filter on "All areas" (K21b).
    private static RoutesViewModel AllAreas(RoutesViewModel model)
    {
        while (model.AreaLabel != "All areas")
        {
            model.NextCommand.Execute("area");
        }

        return model;
    }

    private static StarPosition P(string name, string type, double xGm, double yGm, string? parent = null) =>
        new(name, name, StarSystem.Stanton, type, parent, xGm * 1e9, yGm * 1e9, 0, []);
}
