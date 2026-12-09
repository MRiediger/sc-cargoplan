using System.Diagnostics;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using CargoPlan.App.Routing;
using CargoPlan.App.Settings;
using CargoPlan.Core.Routing;
using CargoPlan.Core.ShipData;
using Xunit.Abstractions;

namespace CargoPlan.App.Tests;

/// <summary>
/// What the map costs (T13.7, D128; E of the approval: by hand, the numbers into TASKS.md): building it from the pin's
/// hauling data (the view model's graph and the view's layout and labels; budget Stanton 50 ms, Pyro 20 ms) and one wheel
/// notch (a projection only, K4; target under 5 ms), from fit and about 24x (K19), per area and at 8x on the largest surface (K21b, P10). No time is asserted; frames over the game are Martin's gate.
/// <c>dotnet test tests/CargoPlan.App.Tests -c Release -p:RunSettingsFilePath= --filter FullyQualifiedName~RouteMapTimingTests --logger "console;verbosity=detailed"</c>.
/// </summary>
[Trait("Category", "Timing")]
public class RouteMapTimingTests(ITestOutputHelper output)
{
    private const int Rounds = 15;

    private static readonly Size Wide = new(1100, 700);

    [Fact]
    public void Build_and_wheel_notch() => Sta.Run(() =>
    {
        var load = HaulingFiles.Load(ActiveShipData.ReadBaseline(ActiveShipData.BaselineFolder));
        output.WriteLine("| Map | Area | first build ms | build ms (median) | notch ms (median) | notch ms (max) | notch at 24x ms (median) | notch at 24x ms (max) | notch opening or closing the clusters ms (median) | (max) | notch at 8x on the surface ms (median) | (max) | notch into 8x on the surface ms (median) | (max) |");
        output.WriteLine("|---|---|---|---|---|---|---|---|---|---|---|---|---|---|");
        foreach (var (system, area) in new[] { (StarSystem.Stanton, "Stellar"), (StarSystem.Stanton, "All areas"), (StarSystem.Pyro, "Stellar"), (StarSystem.Pyro, "All areas") })
        {
            List<double> builds = [];
            List<double> surface = [];
            List<double> into = [];
            List<double> notches = [];
            List<double> deep = [];
            List<double> switches = [];
            for (var round = 0; round < Rounds; round++)
            {
                var watch = Stopwatch.StartNew();
                var model = new RoutesViewModel(load, new ShipDataVersion(2026, 11, 2), RoutesSettings.Default with { Rank = "senior" }, null);
                if (system == StarSystem.Pyro)
                {
                    model.NextCommand.Execute("system");
                }

                // K21b (P10): the area before the view opens, so the build is the area's.
                while (model.AreaLabel != area)
                {
                    model.NextCommand.Execute("area");
                }

                // The view model's part alone: the matrix it has, the map it builds when the view opens.
                watch.Restart();
                model.PreviousCommand.Execute("view");
                var view = new RouteMapView();
                view.Resources["LegendTextStyle"] = new Style(typeof(TextBlock)) { Setters = { new Setter(TextBlock.FontSizeProperty, 12.0) } };
                view.Scene = model.Map;
                view.Measure(Wide);
                view.Arrange(new Rect(Wide));
                view.UpdateLayout();
                builds.Add(watch.Elapsed.TotalMilliseconds);

                for (var notch = 0; notch < 10; notch++)
                {
                    // K19c.2: in to 2.49x and out again, so the clusters open (4th notch) and close (9th); those notches apart too.
                    var clustered = view.Clustered;
                    watch.Restart();
                    view.ZoomAt(new Point(500, 300), notch < 5 ? 120 : -120);
                    view.UpdateLayout();
                    (view.Clustered != clustered ? switches : notches).Add(watch.Elapsed.TotalMilliseconds);
                }

                // K19: at the end of the zoom, out one notch and in again; most of the map lies outside the view there.
                view.Project(RouteMapView.MaxZoom, default);
                view.UpdateLayout();
                for (var notch = 0; notch < 10; notch++)
                {
                    watch.Restart();
                    view.ZoomAt(new Point(500, 300), notch % 2 == 0 ? -120 : 120);
                    view.UpdateLayout();
                    deep.Add(watch.Elapsed.TotalMilliseconds);
                }

                // K21b (P10): the system's largest surface in the middle at 8x, out one notch and in again; then from one notch
                // below 8x into it, where the places open (D139).
                var key = model.Map!.Universe.Where(n => n.Kind == MapNodeKind.Surface).MaxBy(n => n.Places.Count)!.Key;
                for (var notch = 0; notch < 10; notch++)
                {
                    CentreOn(view, key, 8);
                    var at = view.ScreenOf(key);
                    watch.Restart();
                    view.ZoomAt(at, notch % 2 == 0 ? -120 : 120);
                    view.UpdateLayout();
                    surface.Add(watch.Elapsed.TotalMilliseconds);
                }

                CentreOn(view, key, 8 / 1.2);
                var below = view.ScreenOf(key);
                watch.Restart();
                view.ZoomAt(below, 120);
                view.UpdateLayout();
                into.Add(watch.Elapsed.TotalMilliseconds);
            }

            output.WriteLine(string.Create(CultureInfo.InvariantCulture,
                $"| {system} | {area} | {builds[0]:0.0} | {Median(builds.Skip(1)):0.0} | {Median(notches):0.00} | {notches.Max():0.00} | {Median(deep):0.00} | {deep.Max():0.00} | {Median(switches):0.00} | {switches.Max():0.00} | {Median(surface):0.00} | {surface.Max():0.00} | {Median(into):0.00} | {into.Max():0.00} |"));
        }

        output.WriteLine("Build = switching the view to the map (matrix → graph → scene) plus the view's layout and labels; it runs on the UI thread.");
    });

    // One node in the middle of the view at zoom: at = c + zoom (p − c) + pan.
    private static void CentreOn(RouteMapView view, string key, double zoom)
    {
        var (c, p) = (view.Layout!.Centre, view.Layout.Points[key]);
        view.Project(zoom, new MapPoint(-zoom * (p.X - c.X), -zoom * (p.Y - c.Y)));
        view.UpdateLayout();
    }

    private static double Median(IEnumerable<double> values)
    {
        var sorted = values.Order().ToArray();
        return sorted.Length % 2 == 1 ? sorted[sorted.Length / 2] : (sorted[(sorted.Length / 2) - 1] + sorted[sorted.Length / 2]) / 2;
    }
}
