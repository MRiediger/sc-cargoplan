using System.Windows;
using System.Windows.Threading;
using CargoPlan.App.Settings;

namespace CargoPlan.App.Tests;

/// <summary>
/// The saver on a real, shown window (K14: overlay, settings window and editor share it). No wall clock: the debounce is
/// 1 ms or an hour, and the test pumps until the save comes, capped at <see cref="Cap"/> (lesson T7.1d).
/// </summary>
public class WindowBoundsSaverTests
{
    private static readonly TimeSpan Cap = TimeSpan.FromSeconds(5);
    private static readonly TimeSpan Short = TimeSpan.FromMilliseconds(1);
    private static readonly TimeSpan Long = TimeSpan.FromHours(1);

    // Left goes DIP → device pixels → DIP: off by a fraction at a scaled monitor's DPI, exact at 96 DPI.
    private const double Dip = 1;

    [Fact]
    public void Three_moves_save_once_after_the_rest() => Sta.Run(() =>
    {
        List<WindowBounds> saved = [];
        var window = ShownWith(saved, Short);

        window.Left = -9000;
        window.Left = -8000;
        window.Left = -7000;
        PumpUntil(() => saved.Count > 0);
        Pump(TimeSpan.FromMilliseconds(100));

        saved.Should().ContainSingle().Which.Left.Should().BeApproximately(-7000, Dip);
        window.Close();
    });

    [Fact]
    public void Closing_with_a_pending_move_saves_it_once() => Sta.Run(() =>
    {
        List<WindowBounds> saved = [];
        var window = ShownWith(saved, Long);

        window.Left = -8000;
        window.Close();

        saved.Should().ContainSingle().Which.Left.Should().BeApproximately(-8000, Dip);
    });

    [Fact]
    public void Closing_without_a_move_saves_nothing() => Sta.Run(() =>
    {
        List<WindowBounds> saved = [];
        var window = ShownWith(saved, Long);

        window.Close();

        saved.Should().BeEmpty();
    });

    [Fact]
    public void A_minimized_window_saves_nothing() => Sta.Run(() =>
    {
        // Minimized, Windows reports Left/Top = -32000.
        List<WindowBounds> saved = [];
        var window = ShownWith(saved, Long);

        window.WindowState = WindowState.Minimized;
        window.Close();

        saved.Should().BeEmpty();
    });

    /// <summary>Shown off screen with a saver attached before Show, as the app does; returns after the first render.</summary>
    private static Window ShownWith(List<WindowBounds> saved, TimeSpan debounce)
    {
        Window window = new()
        {
            Width = 120,
            Height = 80,
            Left = -10000,
            Top = -10000,
            ShowActivated = false,
            ShowInTaskbar = false,
            WindowStyle = WindowStyle.None,

            // Without content WPF never raises ContentRendered, and the saver would never listen.
            // Source: https://learn.microsoft.com/dotnet/api/system.windows.window.contentrendered
            Content = new System.Windows.Controls.Border(),
        };
        _ = new WindowBoundsSaver(window, saved.Add, debounce);
        var rendered = false;
        window.ContentRendered += (_, _) => rendered = true;
        window.Show();
        PumpUntil(() => rendered);
        return window;
    }

    private static void PumpUntil(Func<bool> done)
    {
        var deadline = DateTime.UtcNow + Cap;
        while (!done())
        {
            if (DateTime.UtcNow > deadline)
            {
                throw new TimeoutException($"Not done within {Cap}.");
            }

            Pump(TimeSpan.FromMilliseconds(10));
        }
    }

    /// <summary>Runs the dispatcher for <paramref name="time"/>: timers tick, renders happen.</summary>
    private static void Pump(TimeSpan time)
    {
        DispatcherFrame frame = new();
        DispatcherTimer stop = new(DispatcherPriority.Background) { Interval = time };
        stop.Tick += (_, _) =>
        {
            stop.Stop();
            frame.Continue = false;
        };
        stop.Start();
        Dispatcher.PushFrame(frame);
    }
}
