using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using CargoPlan.App.Settings;
using CargoPlan.App.ShipView;
using CargoPlan.Core.Routing;
using static System.FormattableString;

namespace CargoPlan.App.Routing;

/// <summary>
/// The Plan tab's map (T13.7, D128): the scene's graph over the layout of the system's nodes. One
/// <see cref="DrawingVisual"/> draws edges, nodes, rings and the route; <see cref="TextBlock"/>s in the legend's style carry
/// the labels and the route's numbers. A new scene builds the labels anew; zoom and pan only project (K4): the drawing is
/// redrawn from the cached layout and the labels move, text and lines keep their size.
/// Wheel = zoom about the pointer (0.5× to 24×), drag on free room = pan (it takes the left button, so free room here
/// doesn't move the window), double click on free room = fit, click on a node = <see cref="FocusCommand"/>; with a
/// click on an edge = <see cref="EdgeCommand"/> (its panel of missions, T13.7c), on free room = <see cref="FreeCommand"/>, a
/// right click on an edge = <see cref="RemoveEdgeCommand"/> (T13.7b). Every line between two nodes is a flat arc
/// (<see cref="MapGeometry.Arc"/>, K19b), so collinear edges come apart. At rest every edge is thin and faint
/// (<see cref="RestOpacity"/>, K19c.1); the pointer lights a node's edges or one edge in its strength, over a focus too. A plan (gate finding 7a/7b): its contracts solid, its extras dashed, its order dotted, its stations in
/// numbered pills; the active route in its violet (MapRouteBrush), the custom route in the line's; a tool tip
/// for the node or edge under the pointer. Locked, the window is click-through and none of this reaches it (D11).
/// </summary>
public sealed class RouteMapView : Canvas
{
    public const double MinZoom = 0.5;

    /// <summary>24× since K19 (F19): Port Tressler and its two L stations lie a few pixels apart at 6× and come apart only here.</summary>
    public const double MaxZoom = 24;

    /// <summary>One notch of the wheel zooms by this factor.</summary>
    public const double ZoomStep = 1.2;

    /// <summary>
    /// Arrow heads show from here on (gate finding 7b, Martin): half the wheel's notches between all out and all in while the
    /// zoom ended at 6×, the geometric mean √(0.5 · 6) ≈ 1.73×. Kept there when the zoom went to 24× (K19, P2): the arrows
    /// still come at the 4th notch from fit, not at √12 ≈ 3.5×.
    /// </summary>
    public static readonly double ArrowsFromZoom = Math.Sqrt(3);

    /// <summary>
    /// The clusters open from this zoom on (K19c.2, Martin's ≈ 2×): the 4th notch from fit, 2.07×, where the arrows come too.
    /// </summary>
    public const double ExpandZoom = 2;

    /// <summary>
    /// An open map closes below this zoom only, two notches below <see cref="ExpandZoom"/> (≈ 1.39×): one notch back and
    /// forth about the threshold doesn't flip the picture (K19c.2, hysteresis).
    /// </summary>
    public static readonly double CollapseZoom = ExpandZoom / (ZoomStep * ZoomStep);

    /// <summary>
    /// A surface's places are drawn from this zoom on, where the scene has a place level (K21b, D139, P3): two of a ring
    /// lie <see cref="MapLayout.PlaceGapPx"/> apart here.
    /// </summary>
    public const double PlaceZoom = MapLayout.PlaceZoom;

    /// <summary>The place level closes below this zoom only, two notches below <see cref="PlaceZoom"/> (≈ 5.6×), as the clusters do.</summary>
    public static readonly double PlaceCloseZoom = PlaceZoom / (ZoomStep * ZoomStep);

    /// <summary>A press that moves less than this is a click, more is a pan.</summary>
    private const double DragPx = 4;

    // A node takes the pointer this far beyond its rim.
    private const double NodeHitPx = 4;

    /// <summary>An edge not lit is this thin, whatever its aUEC: its strength shows only lit (K19c.1).</summary>
    public const double RestThickness = 1;

    /// <summary>An arrow head's length along its line (gate finding 7b: a little larger, was 7).</summary>
    public const double ArrowLength = 10;

    private const double ArrowHalfWidth = 4.5;

    // A plan's contracts (gate finding 7a/7b): solid, the active route's in its colour, the draft's in the line's.
    private const double RouteThickness = 3;

    // The active route's extras: dashed, thinner than its contracts, thicker than its order.
    private const double ExtraThickness = 2.5;

    // A plan's order: dots this thick, this far apart, each in a dark halo of HaloPx, so they show on the contract
    // they lie on (Martin's condition 1, e.g. Everus → HUR-L1). At 1.5 px in 5 the halo swallowed the dot (picture at 6×).
    private const double DotThickness = 2;

    private const double DotPeriodPx = 6;

    private const double HaloPx = 1;

    private const double BadgePaddingPx = 3;

    private const double ObservedMarkRadius = 2.5;

    private const double RingGap = 4;

    // An arc this far outside the view is not drawn: more than half an arrow head and the thickest line (K21b).
    private const double CullPx = 2 * ArrowLength;

    private const string LabelStyleKey = "LegendTextStyle";

    private const string LineBrushKey = "LegendForegroundBrush";

    // The route's own violet (D128 addendum): no rank colour of any stop palette, unlike the notice amber.
    private const string RouteBrushKey = "MapRouteBrush";

    private const string HaloBrushKey = "MapHaloBrush";

    public static readonly DependencyProperty SceneProperty = DependencyProperty.Register(
        nameof(Scene), typeof(MapScene), typeof(RouteMapView), new PropertyMetadata(null, (d, _) => ((RouteMapView)d).Rebuild()));

    public static readonly DependencyProperty FocusCommandProperty = DependencyProperty.Register(
        nameof(FocusCommand), typeof(ICommand), typeof(RouteMapView));

    public static readonly DependencyProperty EdgeCommandProperty = DependencyProperty.Register(
        nameof(EdgeCommand), typeof(ICommand), typeof(RouteMapView));

    public static readonly DependencyProperty FreeCommandProperty = DependencyProperty.Register(
        nameof(FreeCommand), typeof(ICommand), typeof(RouteMapView));

    public static readonly DependencyProperty RemoveEdgeCommandProperty = DependencyProperty.Register(
        nameof(RemoveEdgeCommand), typeof(ICommand), typeof(RouteMapView));

    public static readonly DependencyProperty PaletteProperty = DependencyProperty.Register(
        nameof(Palette), typeof(StopPalette), typeof(RouteMapView), new PropertyMetadata(StopPalettes.OkabeIto, (d, _) => ((RouteMapView)d).Redraw()));

    /// <summary>The look's "Lines at rest" (K19c.1b; the overlay binds MapRestOpacity): every edge with nothing lit.</summary>
    public static readonly DependencyProperty RestOpacityProperty = DependencyProperty.Register(
        nameof(RestOpacity), typeof(double), typeof(RouteMapView), new PropertyMetadata(MapAppearance.Default.RestOpacity, (d, _) => ((RouteMapView)d).Redraw()));

    /// <summary>The look's "Lines dimmed" (K19c.1b; MapDimOpacity): what a focus, the route, a draft or the pointer leaves out.</summary>
    public static readonly DependencyProperty DimOpacityProperty = DependencyProperty.Register(
        nameof(DimOpacity), typeof(double), typeof(RouteMapView), new PropertyMetadata(MapAppearance.Default.DimOpacity, (d, _) => ((RouteMapView)d).Redraw()));

    private static readonly double[] Thickness = [1, 2, 3.5];

    private static readonly DashStyle Dashed = Frozen(new DashStyle([4, 3], 0));

    // A dash style's lengths are in the pen's thickness: 2 × 2.5 px dash, 2 × 2.5 px gap.
    private static readonly DashStyle ExtraDashes = Frozen(new DashStyle([2, 2], 0));

    private readonly DrawingHost _drawing = new();
    private readonly Dictionary<string, TextBlock> _labels = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Border> _badges = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Border> _draftBadges = new(StringComparer.Ordinal);
    private readonly ToolTip _tip = new() { Placement = PlacementMode.Relative, StaysOpen = true };
    private readonly DispatcherTimer _tipDelay;

    // The edges and the active route's extras as drawn, for the hit test (MapGeometry.Nearest): a MapEdge or a MapExtraEdge.
    private readonly List<(object Target, MapArc Arc)> _lines = [];

    private MapLayout? _layout;
    private IReadOnlyList<MapNode>? _laidOut;
    private Size _laidOutFor;
    private MapPoint _pan;
    private Point? _press;
    private bool _panning;
    private object? _hovered;

    // What the pointer lights (K19c.1): a node's key, or a directed edge's ends; by key, so it outlasts a new scene.
    private (string? Node, string? From, string? To) _lift;

    // The hysteresis's side (K19c.2): opened at ExpandZoom, closed below CollapseZoom; fit closes it.
    private bool _open;

    // The place level's side (K21b): opened at PlaceZoom, closed below PlaceCloseZoom.
    private bool _places;

    // The graph the pills were made for: they follow the graph drawn (K21b, the place level numbers its places).
    private RouteMap? _badgesOf;

    // The layout has the surfaces' rings (K21b): made with the first scene that has a place level.
    private bool _ringsLaidOut;

    // Every node's place at zoom 1 and its label, the layout's and the clusters' (K19c.2), by key; made with the scene.
    private Dictionary<string, MapPoint> _points = new(StringComparer.Ordinal);
    private Dictionary<string, MapLabel> _labelOf = new(StringComparer.Ordinal);

    public RouteMapView()
    {
        Background = Brushes.Transparent;
        ClipToBounds = true;
        Focusable = false;
        Children.Add(_drawing);
        _tip.PlacementTarget = this;
        // The system's hover time, as a tool tip waits. Source: https://learn.microsoft.com/dotnet/api/system.windows.systemparameters.mousehovertime
        _tipDelay = new DispatcherTimer(DispatcherPriority.Input) { Interval = SystemParameters.MouseHoverTime };
        _tipDelay.Tick += (_, _) => OpenTip();
        IsVisibleChanged += (_, e) =>
        {
            // Fit each time the view opens (startprompt 2.5: no state kept).
            if (e.NewValue is true)
            {
                Fit();
            }
            else
            {
                CloseTip();
                _lift = default;
            }
        };
    }

    public MapScene? Scene
    {
        get => (MapScene?)GetValue(SceneProperty);
        set => SetValue(SceneProperty, value);
    }

    /// <summary>Gets a node's key on a click (RoutesViewModel.FocusCommand).</summary>
    public ICommand? FocusCommand
    {
        get => (ICommand?)GetValue(FocusCommandProperty);
        set => SetValue(FocusCommandProperty, value);
    }

    /// <summary>Gets an edge on a click (T13.7c: RoutesViewModel.OpenEdgeCommand, its panel of missions).</summary>
    public ICommand? EdgeCommand
    {
        get => (ICommand?)GetValue(EdgeCommandProperty);
        set => SetValue(EdgeCommandProperty, value);
    }

    /// <summary>A click on free room, no drag (T13.7c: RoutesViewModel.ClosePanelCommand).</summary>
    public ICommand? FreeCommand
    {
        get => (ICommand?)GetValue(FreeCommandProperty);
        set => SetValue(FreeCommandProperty, value);
    }

    /// <summary>Gets an edge on a right click while the scene can pick (T13.7b: RoutesViewModel.RemoveEdgeCommand).</summary>
    public ICommand? RemoveEdgeCommand
    {
        get => (ICommand?)GetValue(RemoveEdgeCommandProperty);
        set => SetValue(RemoveEdgeCommandProperty, value);
    }

    /// <summary>The legend's stop colours (K4.2): an edge's colour is its highest rank's.</summary>
    public StopPalette Palette
    {
        get => (StopPalette)GetValue(PaletteProperty);
        set => SetValue(PaletteProperty, value);
    }

    public double RestOpacity
    {
        get => (double)GetValue(RestOpacityProperty);
        set => SetValue(RestOpacityProperty, value);
    }

    public double DimOpacity
    {
        get => (double)GetValue(DimOpacityProperty);
        set => SetValue(DimOpacityProperty, value);
    }

    /// <summary>The zoom about the view's centre; 1 = fit.</summary>
    public double Zoom { get; private set; } = 1;

    internal MapPoint Pan => _pan;

    internal MapLayout? Layout => _layout;

    internal IReadOnlyDictionary<string, TextBlock> Labels => _labels;

    /// <summary>The active route's numbers by node, violet pills above left of the node (gate finding 7a/7b, D128 addendum).</summary>
    internal IReadOnlyDictionary<string, Border> Badges => _badges;

    /// <summary>The draft's numbers by node, white pills above right, clear of the route's (Martin's condition 2).</summary>
    internal IReadOnlyDictionary<string, Border> DraftBadges => _draftBadges;

    /// <summary>How often the drawing was redrawn: a zoom redraws, it builds nothing.</summary>
    internal int Redraws { get; private set; }

    /// <summary>
    /// The cluster level is drawn (K19c.2): the scene has one, nothing dims (no focus, route or draft, P3) and the zoom
    /// has not opened it.
    /// </summary>
    internal bool Clustered => Scene is { Clusters: not null, Graph.Dims: false } && !_open;

    /// <summary>The nodes drawn: the cluster level's or the graph's.</summary>
    internal IReadOnlyList<MapNode> ShownNodes => Shown?.Nodes ?? [];

    /// <summary>The edges drawn: the clusters' bundles while <see cref="Clustered"/>, else the graph's.</summary>
    internal IReadOnlyList<MapEdge> ShownEdges => Shown?.Edges ?? [];

    /// <summary>Where the node <paramref name="key"/> is drawn, a cluster's too.</summary>
    internal Point ScreenOf(string key) => P(At(key));

    // The graph drawn: its cluster level at rest below the zoom (K19c.2), its place level from PlaceZoom (K21b), else the scene's.
    private RouteMap? Shown => Scene is { } scene ? (Clustered ? scene.Clusters : _places && scene.PlaceGraph is { } places ? places : scene.Graph) : null;

    /// <summary>The tool tip's text for what lies under <paramref name="point"/>: a node first, else the nearest edge; null for free room.</summary>
    internal string? ToolTipAt(Point point) => Hit(point) switch
    {
        MapNode node when Scene is { } scene => scene.NodeToolTip(node),
        MapEdge edge when Scene is { } scene => scene.EdgeToolTip(edge),
        MapExtraEdge extra when Scene is { ExtraToolTip: { } tip } => tip(extra),
        _ => null,
    };

    /// <summary>Back to the layout as made for the view: zoom 1, no pan; the clusters close (K19c.2).</summary>
    public void Fit()
    {
        _pan = default;
        SetZoom(1);
        Redraw();
    }

    /// <summary>
    /// A click at <paramref name="at"/>, no drag: a cluster zooms to <see cref="ExpandZoom"/> with its place under the
    /// pointer (K19c.2, P4), a surface with a place level to <see cref="PlaceZoom"/> (K21b, P5); a node =
    /// <see cref="FocusCommand"/>; an edge = <see cref="EdgeCommand"/>; free room = <see cref="FreeCommand"/>.
    /// </summary>
    internal void ClickAt(Point at)
    {
        switch (Hit(at))
        {
            case MapNode { Kind: MapNodeKind.Cluster } cluster:
                ZoomInto(cluster.Key, ExpandZoom, at);
                break;
            case MapNode { Kind: MapNodeKind.Surface } surface when Scene is { PlaceGraph: not null }:
                ZoomInto(surface.Key, PlaceZoom, at);
                break;
            case MapNode node when FocusCommand is { } focus && focus.CanExecute(node.Key):
                focus.Execute(node.Key);
                break;
            case MapEdge edge when EdgeCommand is { } open && open.CanExecute(edge):
                // T13.7c: the edge's panel with its missions, whatever is in focus; a bundle's too (K19c.2).
                open.Execute(edge);
                break;
            case null when FreeCommand is { } free && free.CanExecute(null):
                free.Execute(null);
                break;
        }
    }

    /// <summary>A double click at <paramref name="at"/>: on free room fit (the way back from a cluster's zoom, P4); true if it did.</summary>
    internal bool DoubleClickAt(Point at)
    {
        if (Hit(at) is not null)
        {
            return false;
        }

        Fit();
        return true;
    }

    // A node's place under the pointer at the new zoom: at = c + zoom (p − c) + pan, for the node's p.
    private void ZoomInto(string key, double zoom, Point at)
    {
        if (_layout is not { } layout)
        {
            return;
        }

        var (c, p) = (layout.Centre, _points[key]);
        _pan = new MapPoint(at.X - c.X - (zoom * (p.X - c.X)), at.Y - c.Y - (zoom * (p.Y - c.Y)));
        SetZoom(zoom);
        Redraw();
    }

    // Every change of the zoom passes here: the hysteresis's sides follow it (K19c.2, K21b).
    private void SetZoom(double zoom)
    {
        Zoom = zoom;
        _open = _open ? Zoom >= CollapseZoom : Zoom >= ExpandZoom;
        _places = _places ? Zoom >= PlaceCloseZoom : Zoom >= PlaceZoom;
    }

    /// <summary>One wheel's worth of zoom about <paramref name="at"/>: what lies under the pointer stays there.</summary>
    internal void ZoomAt(Point at, int delta)
    {
        if (_layout is not { } layout || delta == 0)
        {
            return;
        }

        var zoom = Math.Clamp(Zoom * Math.Pow(ZoomStep, delta / (double)Mouse.MouseWheelDeltaForOneLine), MinZoom, MaxZoom);
        var c = layout.Centre;

        // The layout's point under the pointer: at = c + zoom (p − c) + pan, kept for the new zoom.
        var (px, py) = ((at.X - c.X - _pan.X) / Zoom, (at.Y - c.Y - _pan.Y) / Zoom);
        _pan = new MapPoint(at.X - c.X - (zoom * px), at.Y - c.Y - (zoom * py));
        SetZoom(zoom);
        Redraw();
    }

    internal void PanBy(Vector by) => Project(Zoom, new MapPoint(_pan.X + by.X, _pan.Y + by.Y));

    /// <summary>Shows the layout at <paramref name="zoom"/> (clamped) and <paramref name="pan"/>: a projection only (K4; the frame measurement drives it).</summary>
    internal void Project(double zoom, MapPoint pan)
    {
        _pan = pan;
        SetZoom(Math.Clamp(zoom, MinZoom, MaxZoom));
        Redraw();
    }

    protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
    {
        base.OnRenderSizeChanged(sizeInfo);

        // A new size lays the system out anew for it, then fits: the layout belongs to the view's size.
        Rebuild(sizeInfo.NewSize);
    }

    protected override void OnMouseWheel(MouseWheelEventArgs e)
    {
        base.OnMouseWheel(e);
        ZoomAt(e.GetPosition(this), e.Delta);
        e.Handled = true;
    }

    protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        base.OnMouseLeftButtonDown(e);

        // Ours, not the window's DragMove (OverlayWindow.OnMouseLeftButtonDown): free room here pans.
        e.Handled = true;
        var at = e.GetPosition(this);
        if (e.ClickCount == 2 && DoubleClickAt(at))
        {
            return;
        }

        (_press, _panning) = (at, false);
        CaptureMouse();
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        var at = e.GetPosition(this);
        if (_press is { } press && e.LeftButton == MouseButtonState.Pressed)
        {
            if (!_panning && (at - press).Length >= DragPx && Hit(press) is not MapNode)
            {
                _panning = true;
                CloseTip();
            }

            if (_panning)
            {
                PanBy(at - press);
                _press = at;
            }

            return;
        }

        HoverAt(at);
    }

    protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
    {
        base.OnMouseLeftButtonUp(e);
        if (_press is not null && !_panning)
        {
            ClickAt(e.GetPosition(this));
        }

        (_press, _panning) = (null, false);
        ReleaseMouseCapture();
        e.Handled = true;
    }

    protected override void OnMouseRightButtonUp(MouseButtonEventArgs e)
    {
        base.OnMouseRightButtonUp(e);

        // T13.7b: the edge's last contract out of the custom route.
        if (Scene is { CanPick: true } && Hit(e.GetPosition(this)) is MapEdge edge && RemoveEdgeCommand is { } remove && remove.CanExecute(edge))
        {
            remove.Execute(edge);
            e.Handled = true;
        }
    }

    protected override void OnMouseLeave(MouseEventArgs e)
    {
        base.OnMouseLeave(e);
        CloseTip();
        Light(default);
    }

    private void Rebuild() => Rebuild(new Size(ActualWidth, ActualHeight));

    // A new scene or size: the layout when the nodes or the size are new, the labels for the graph's nodes. The zoom stays
    // and the pan follows the new scale, so the part of the map in the middle stays there (gate finding 7b, Martin: the
    // window resized, or the custom route's bar taking room, reset the zoom). Fit only on opening and by double click.
    private void Rebuild(Size size)
    {
        CloseTip();
        if (Scene is not { } scene || size.Width <= 0 || size.Height <= 0)
        {
            ClearLabels();
            _drawing.Clear();
            return;
        }

        if (!ReferenceEquals(scene.Universe, _laidOut) || size != _laidOutFor)
        {
            var style = TryFindResource(LabelStyleKey) as Style;
            var before = _layout;
            _layout = MapLayout.For(scene.Universe, new MapSize(size.Width, size.Height), text => Measure(text, style));
            (_laidOut, _laidOutFor, _ringsLaidOut) = (scene.Universe, size, false);
            var ratio = before is { PixelsPerGm: > 0 } old ? _layout.PixelsPerGm / old.PixelsPerGm : 0;
            _pan = new MapPoint(_pan.X * ratio, _pan.Y * ratio);
        }

        // K21b (D139): the surfaces' places on their rings once a scene has a place level (not under Stellar, whose layout
        // and its time stay as they were); the points and labels laid out before stay.
        if (!_ringsLaidOut && scene is { PlaceGraph: not null, Places: { } places })
        {
            var style = TryFindResource(LabelStyleKey) as Style;
            _layout = _layout!.WithPlaces(scene.Universe, places, text => Measure(text, style));
            _ringsLaidOut = true;
            if (_layout.Crowded.Count > 0)
            {
                AppLog.Write("Routes", $"map {scene.System}: no ring clear of the stations for {string.Join(", ", _layout.Crowded)}");
            }
        }

        ClearLabels();
        _points = new Dictionary<string, MapPoint>(_layout!.Points, StringComparer.Ordinal);
        _labelOf = new Dictionary<string, MapLabel>(_layout.Labels, StringComparer.Ordinal);
        foreach (var node in scene.Graph.Nodes.Concat(scene.PlaceGraph?.Nodes ?? []).Where(n => _points.ContainsKey(n.Key)).DistinctBy(n => n.Key))
        {
            _labels[node.Key] = Label(node.Label, LabelStyleKey);
        }

        // K21b (P5): with a place level a surface names how many of its places it draws there, "Hurston (surface) · 25";
        // the wider label keeps its side towards the node.
        if (scene.PlaceGraph is { } placeGraph)
        {
            foreach (var surface in scene.Graph.Nodes.Where(n => n.Kind == MapNodeKind.Surface && _labels.ContainsKey(n.Key)))
            {
                var count = placeGraph.Nodes.Count(n => n.Kind == MapNodeKind.Place && surface.Places.Contains(n.Places[0]));
                if (count > 0)
                {
                    var text = Invariant($"{surface.Label} · {count}");
                    _labels[surface.Key].Text = text;
                    _labelOf[surface.Key] = _labelOf[surface.Key].Widened(Measure(text, TryFindResource(LabelStyleKey) as Style).Width);
                }
            }
        }

        // K19c.2: a cluster lies at its planet, its label ("Hurston · 6 · 23 inside") placed for its text, per scene.
        var labelStyle = TryFindResource(LabelStyleKey) as Style;
        foreach (var cluster in scene.Clusters?.Nodes.Where(n => n.Kind == MapNodeKind.Cluster) ?? [])
        {
            _points[cluster.Key] = _layout.PointOf(cluster);
            _labelOf[cluster.Key] = _layout.ClusterLabel(cluster, Measure(cluster.Label, labelStyle));
            _labels[cluster.Key] = Label(cluster.Label, LabelStyleKey);
        }

        Redraw();
    }

    // The plans' pills of the graph drawn, made anew when it changes (K21b: the place level numbers its places).
    private void MakeBadges(RouteMap graph)
    {
        foreach (var badge in _badges.Values.Concat(_draftBadges.Values))
        {
            Children.Remove(badge);
        }

        _badges.Clear();
        _draftBadges.Clear();
        foreach (var (key, number) in graph.Active.Numbers)
        {
            _badges[key] = Badge(number, RouteBrushKey);
        }

        foreach (var (key, number) in graph.Draft.Numbers)
        {
            _draftBadges[key] = Badge(number, LineBrushKey);
        }

        _badgesOf = graph;
    }

    // A station's number in a pill of the plan's colour, the number dark in it (gate finding 7a/7b).
    private Border Badge(string number, string backgroundKey)
    {
        var block = new TextBlock { Text = number, FontWeight = FontWeights.Bold, IsHitTestVisible = false, TextWrapping = TextWrapping.NoWrap };
        block.SetResourceReference(StyleProperty, LabelStyleKey);
        block.SetResourceReference(TextBlock.ForegroundProperty, HaloBrushKey);
        var badge = new Border { Child = block, Padding = new Thickness(BadgePaddingPx, 0, BadgePaddingPx, 0), IsHitTestVisible = false };
        badge.SetResourceReference(Border.BackgroundProperty, backgroundKey);
        Children.Add(badge);
        return badge;
    }

    private TextBlock Label(string text, string styleKey)
    {
        var block = new TextBlock { Text = text, IsHitTestVisible = false, TextWrapping = TextWrapping.NoWrap };
        block.SetResourceReference(StyleProperty, styleKey);
        Children.Add(block);
        return block;
    }

    private void ClearLabels()
    {
        foreach (var element in _labels.Values.Cast<FrameworkElement>().Concat(_badges.Values).Concat(_draftBadges.Values))
        {
            Children.Remove(element);
        }

        _labels.Clear();
        _badges.Clear();
        _draftBadges.Clear();
        _badgesOf = null;
    }

    private static MapSize Measure(string text, Style? style)
    {
        var block = new TextBlock { Text = text, Style = style, TextWrapping = TextWrapping.NoWrap };
        block.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        return new MapSize(Math.Ceiling(block.DesiredSize.Width), Math.Ceiling(block.DesiredSize.Height));
    }

    private MapPoint At(string key) => _layout!.Project(_points[key], Zoom, _pan);

    // The labels that show: a node's of the graph drawn by the layout's rule at this zoom, a cluster's always (K19c.2).
    private HashSet<string> ShownLabels(RouteMap graph)
    {
        var byZoom = _layout!.ShownLabels(Zoom).ToHashSet(StringComparer.Ordinal);
        return graph.Nodes.Where(n => n.Kind == MapNodeKind.Cluster || byZoom.Contains(n.Key)).Select(n => n.Key).ToHashSet(StringComparer.Ordinal);
    }

    // The star where it is drawn: the layout's centre, zoomed about itself, then panned.
    private MapPoint Star => _layout!.Project(_layout.Centre, Zoom, _pan);

    // Zoom and pan: draw anew from the layout, move the labels; nothing is built.
    private void Redraw()
    {
        _lines.Clear();
        if (Scene is not { } scene || _layout is null || Shown is not { } graph)
        {
            _drawing.Clear();
            return;
        }

        Redraws++;
        if (!ReferenceEquals(_badgesOf, graph))
        {
            MakeBadges(graph);
        }

        var line = TryFindResource(LineBrushKey) as Brush ?? Brushes.White;
        var route = TryFindResource(RouteBrushKey) as Brush ?? Brushes.Magenta;
        var halo = TryFindResource(HaloBrushKey) as Brush ?? Brushes.Black;
        var kinds = graph.Nodes.ToDictionary(n => n.Key, n => n.Kind, StringComparer.Ordinal);
        using (var dc = _drawing.Visual.RenderOpen())
        {
            // K19c.1: lit by the pointer (in every state) or by a focus, the route or a draft: full, in its strength; the rest
            // thin, at DimOpacity beside what they light (the pointer's too, K19c.1b P1), else (at rest) at RestOpacity. The
            // faint first, the lit over them, the pointer's over all edges, then the plans over everything.
            bool Lifted(MapEdge e) => _lift.Node is { } node ? e.From == node || e.To == node : e.From == _lift.From && e.To == _lift.To;
            int Rank(MapEdge e) => Lifted(e) ? 2 : graph.Dims && graph.IsLit(e) ? 1 : 0;
            var faint = graph.Dims || _lift != default ? DimOpacity : RestOpacity;
            // K21b: the place level draws ten times the edges (Stanton all areas 1,368); one brush and pen per look, not per
            // edge, and no arc wholly outside the view (its pixels are clipped anyway).
            Dictionary<HaulRank, Brush> brushes = [];
            Dictionary<(HaulRank, double, bool), Pen> pens = [];
            foreach (var edge in graph.Edges.OrderBy(Rank))
            {
                if (!_points.ContainsKey(edge.From) || !_points.ContainsKey(edge.To))
                {
                    continue;
                }

                var arc = MapGeometry.Arc(At(edge.From), At(edge.To), MapLayout.Radius(kinds[edge.From]), MapLayout.Radius(kinds[edge.To]), edge.TwoWay, Star);
                if (Outside(arc))
                {
                    continue;
                }

                _lines.Add((edge, arc));
                var lit = Rank(edge) > 0;
                if (!brushes.TryGetValue(edge.TopRank, out var brush))
                {
                    brushes[edge.TopRank] = brush = Frozen(new SolidColorBrush(Palette.ColorOf((int)edge.TopRank)));
                }

                var look = (edge.TopRank, lit ? Thickness[edge.Strength - 1] : RestThickness, edge.Observed);
                if (!pens.TryGetValue(look, out var pen))
                {
                    pens[look] = pen = Frozen(new Pen(brush, look.Item2) { DashStyle = edge.Observed ? DashStyles.Solid : Dashed });
                }
                if (!lit)
                {
                    dc.PushOpacity(faint);
                }

                DrawArc(dc, pen, arc);
                Arrow(dc, arc, brush);
                if (edge.Observed)
                {
                    dc.DrawEllipse(brush, null, P(arc.Mid), ObservedMarkRadius, ObservedMarkRadius);
                }

                if (!lit)
                {
                    dc.Pop();
                }
            }

            // The plans (gate finding 7a/7b): the draft (T13.7b) in the line's colour under the active route in its own; the
            // contracts solid on their edge's line, the extras dashed, then the order dotted over all of them. Each on its
            // edge's arc (K19b), the order between a two-way pair's, so its dots stay on the contract.
            bool Drawn((string From, string To) l) => _points.ContainsKey(l.From) && _points.ContainsKey(l.To);
            MapArc Segment((string From, string To) l, bool onEdge) =>
                MapGeometry.Arc(At(l.From), At(l.To), MapLayout.Radius(kinds[l.From]), MapLayout.Radius(kinds[l.To]), onEdge && graph.Edge(l.From, l.To) is { TwoWay: true }, Star);

            foreach (var (lines, brush) in new[] { (graph.Draft, line), (graph.Active, route) })
            {
                var pen = Frozen(new Pen(brush, RouteThickness));
                foreach (var arc in lines.Edges.Where(Drawn).Select(l => Segment(l, onEdge: true)))
                {
                    DrawArc(dc, pen, arc);
                    Arrow(dc, arc, brush);
                }
            }

            var extraPen = Frozen(new Pen(route, ExtraThickness) { DashStyle = ExtraDashes });
            foreach (var extra in graph.Extras.Where(x => Drawn((x.From, x.To))))
            {
                var arc = Segment((extra.From, extra.To), onEdge: true);
                if (graph.Edge(extra.From, extra.To) is null)
                {
                    // On an edge of the filter its tool tip names the extra; else the extra takes the pointer itself.
                    _lines.Add((extra, arc));
                }

                DrawArc(dc, extraPen, arc);
                Arrow(dc, arc, route);
            }

            foreach (var (lines, brush) in new[] { (graph.Draft, line), (graph.Active, route) })
            {
                var (haloPen, dotPen) = (Dotted(halo, DotThickness + (2 * HaloPx)), Dotted(brush, DotThickness));
                foreach (var arc in lines.Legs.Where(Drawn).Select(l => Segment(l, onEdge: false)))
                {
                    DrawArc(dc, haloPen, arc);
                    DrawArc(dc, dotPen, arc);
                }
            }

            var ringPen = Frozen(new Pen(line, 1.5));
            var focusPen = Frozen(new Pen(line, 2.5));
            foreach (var node in graph.Nodes.Where(n => _points.ContainsKey(n.Key)))
            {
                var at = P(At(node.Key));
                var r = MapLayout.Radius(node.Kind);
                dc.DrawEllipse(node.Kind == MapNodeKind.Surface ? null : line, node.Kind == MapNodeKind.Surface ? ringPen : null, at, r, r);
                // The recipe's hub ringed; at the cluster level its planet's board (K19c.2).
                if (node.Key == scene.Hub || (node.Kind == MapNodeKind.Cluster && scene.Hub is { } hub && node.Places.Contains(hub)))
                {
                    dc.DrawEllipse(null, ringPen, at, r + RingGap, r + RingGap);
                }

                if (node.Key == graph.Focus)
                {
                    // The start a click chose: a second, bolder ring in the line's colour (the route's colour is the route's).
                    dc.DrawEllipse(null, focusPen, at, r + (2 * RingGap), r + (2 * RingGap));
                }
            }
        }

        var shown = ShownLabels(graph);
        foreach (var (key, block) in _labels)
        {
            var box = _labelOf[key].Box(At(key));
            SetLeft(block, box.X);
            SetTop(block, box.Y);
            block.Visibility = shown.Contains(key) ? Visibility.Visible : Visibility.Collapsed;
        }

        // The route's pills above left of the node, the draft's above right (Martin's condition 2): clear of each other
        // and of the label's usual place outwards.
        foreach (var (badges, left) in new[] { (_badges, true), (_draftBadges, false) })
        {
            foreach (var (key, badge) in badges.Where(n => _points.ContainsKey(n.Key)))
            {
                var at = At(key);
                var r = MapLayout.Radius(kinds.GetValueOrDefault(key, MapNodeKind.Station)) + RingGap;
                badge.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                badge.CornerRadius = new CornerRadius(badge.DesiredSize.Height / 2);
                SetLeft(badge, left ? at.X - r - badge.DesiredSize.Width : at.X + r);
                SetTop(badge, at.Y - r - badge.DesiredSize.Height);
            }
        }
    }

    // Round dots DotPeriodPx apart whatever the pen's thickness: a dash style's lengths are in the thickness, so the halo's
    // dots and the line's lie on the same centres. Source: https://learn.microsoft.com/dotnet/api/system.windows.media.dashstyle.dashes
    private static Pen Dotted(Brush brush, double thickness) => Frozen(new Pen(brush, thickness)
    {
        DashStyle = new DashStyle([0, DotPeriodPx / thickness], 0),
        DashCap = PenLineCap.Round,
        StartLineCap = PenLineCap.Round,
        EndLineCap = PenLineCap.Round,
    });

    // One line between two nodes as its arc (K19b): a stroked quadratic Bézier, frozen. A straight one is an arc too.
    // Source: https://learn.microsoft.com/dotnet/api/system.windows.media.streamgeometrycontext.quadraticbezierto
    private static void DrawArc(DrawingContext dc, Pen pen, MapArc arc)
    {
        var geometry = new StreamGeometry();
        using (var g = geometry.Open())
        {
            g.BeginFigure(P(arc.A), false, false);
            g.QuadraticBezierTo(P(arc.Control), P(arc.B), true, false);
        }

        geometry.Freeze();
        dc.DrawGeometry(null, pen, geometry);
    }

    // The arrow's head in the middle of the arc, pointing to its end; from ArrowsFromZoom on (gate finding 7b, Martin:
    // below it, too much). The way back is the line beside (two-way offset), the route's order its numbers. It covers an
    // observed edge's mark at the middle; the solid line still says observed.
    private void Arrow(DrawingContext dc, MapArc arc, Brush brush)
    {
        var (a, b) = (arc.A, arc.B);
        var (dx, dy) = (b.X - a.X, b.Y - a.Y);
        var length = Math.Sqrt((dx * dx) + (dy * dy));
        if (Zoom < ArrowsFromZoom || length < ArrowLength)
        {
            return;
        }

        // In the middle of the arc (gate finding 7b, Martin): the tip half a head ahead of its vertex, the base half
        // behind. A quadratic Bézier's tangent at t = ½ runs along its chord (B'(½) = B − A), so the head points as before.
        var (ux, uy) = (dx / length, dy / length);
        var (mx, my) = (arc.Mid.X, arc.Mid.Y);
        var tip = new Point(mx + (ux * ArrowLength / 2), my + (uy * ArrowLength / 2));
        var (bx, by) = (mx - (ux * ArrowLength / 2), my - (uy * ArrowLength / 2));
        var head = new StreamGeometry();
        using (var g = head.Open())
        {
            g.BeginFigure(tip, true, true);
            g.LineTo(new Point(bx - (uy * ArrowHalfWidth), by + (ux * ArrowHalfWidth)), false, false);
            g.LineTo(new Point(bx + (uy * ArrowHalfWidth), by - (ux * ArrowHalfWidth)), false, false);
        }

        head.Freeze();
        dc.DrawGeometry(brush, null, head);
    }

    // A node under the pointer (its disc or its shown label), else the nearest edge within MapGeometry.HitPx.
    private object? Hit(Point point)
    {
        if (_layout is null || Shown is not { } graph)
        {
            return null;
        }

        var p = new MapPoint(point.X, point.Y);
        var shown = ShownLabels(graph);
        foreach (var node in graph.Nodes.Where(n => _points.ContainsKey(n.Key)))
        {
            var at = At(node.Key);
            var onDisc = Math.Sqrt(Math.Pow(p.X - at.X, 2) + Math.Pow(p.Y - at.Y, 2)) <= MapLayout.Radius(node.Kind) + NodeHitPx;
            var box = _labelOf[node.Key].Box(at);
            var onLabel = shown.Contains(node.Key) && p.X >= box.X && p.X <= box.Right && p.Y >= box.Y && p.Y <= box.Bottom;
            if (onDisc || onLabel)
            {
                return node;
            }
        }

        return MapGeometry.Nearest(p, [.. _lines.Select(l => l.Arc)], MapGeometry.HitPx) is { } index ? _lines[index].Target : null;
    }

    /// <summary>
    /// The pointer at <paramref name="at"/> (K19c.1): a node lights its edges both ways, an edge itself, free room nothing;
    /// redrawn only when that changes. Then the tool tip's wait as ever.
    /// </summary>
    internal void HoverAt(Point at)
    {
        var hit = Hit(at);
        Light(hit switch
        {
            MapNode node => (node.Key, null, null),
            MapEdge edge => (null, edge.From, edge.To),
            _ => default,
        });
        if (Equals(hit, _hovered))
        {
            return;
        }

        CloseTip();
        _hovered = hit;
        if (hit is not null)
        {
            _tipDelay.Start();
        }
    }

    private void Light((string? Node, string? From, string? To) lift)
    {
        if (lift == _lift)
        {
            return;
        }

        _lift = lift;
        Redraw();
    }

    private void OpenTip()
    {
        _tipDelay.Stop();
        if (_hovered is null || !IsMouseOver)
        {
            return;
        }

        var at = Mouse.GetPosition(this);
        _tip.Content = ToolTipAt(at);
        (_tip.HorizontalOffset, _tip.VerticalOffset) = (at.X + 16, at.Y + 16);
        _tip.IsOpen = _tip.Content is not null;
    }

    private void CloseTip()
    {
        _tipDelay.Stop();
        _tip.IsOpen = false;
        _hovered = null;
    }

    private static Point P(MapPoint p) => new(p.X, p.Y);

    // An arc whose hull (its ends and control point hold it) lies wholly outside the view and its margin: a line's
    // thickness, an arrow head and the observed mark reach no pixel inside (K21b).
    private bool Outside(MapArc arc)
    {
        if (ActualWidth <= 0 || ActualHeight <= 0)
        {
            return false;
        }

        var (left, right) = (Math.Min(arc.A.X, Math.Min(arc.Control.X, arc.B.X)), Math.Max(arc.A.X, Math.Max(arc.Control.X, arc.B.X)));
        var (top, bottom) = (Math.Min(arc.A.Y, Math.Min(arc.Control.Y, arc.B.Y)), Math.Max(arc.A.Y, Math.Max(arc.Control.Y, arc.B.Y)));
        return right < -CullPx || bottom < -CullPx || left > ActualWidth + CullPx || top > ActualHeight + CullPx;
    }

    private static T Frozen<T>(T freezable)
        where T : Freezable
    {
        freezable.Freeze();
        return freezable;
    }

    /// <summary>The one drawing of the map, as a child of the canvas; it takes no pointer, the canvas does.</summary>
    private sealed class DrawingHost : FrameworkElement
    {
        public DrawingHost()
        {
            IsHitTestVisible = false;
            AddVisualChild(Visual);
        }

        public DrawingVisual Visual { get; } = new();

        protected override int VisualChildrenCount => 1;

        public void Clear() => Visual.RenderOpen().Close();

        protected override Visual GetVisualChild(int index) => Visual;
    }
}
