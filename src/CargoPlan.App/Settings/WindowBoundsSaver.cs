using System.Windows;
using System.Windows.Threading;

namespace CargoPlan.App.Settings;

/// <summary>
/// Saves a window's bounds whenever they change, debounced, not only on exit: a Star Citizen crash often
/// takes the whole PC down, and the position would be lost every time (D13). The overlay's go to
/// <see cref="SettingsSession.ChangeBounds"/>, the tool windows' to their own method (K14); the session holds the rest of
/// the settings (D34). One saver per window: a tool window gets a new one each time it opens.
/// </summary>
public sealed class WindowBoundsSaver
{
    /// <summary>Saves once the window has rested this long; while dragging or resizing, events keep restarting it.</summary>
    public static readonly TimeSpan Debounce = TimeSpan.FromMilliseconds(500);

    private readonly Window _window;
    private readonly Action<WindowBounds> _save;
    private readonly DispatcherTimer _timer;

    /// <param name="save">Gets the bounds after the rest; it compares with what it holds, unchanged bounds write nothing.</param>
    /// <param name="debounce">null = <see cref="Debounce"/>; tests pass their own, so they need no wall clock.</param>
    public WindowBoundsSaver(Window window, Action<WindowBounds> save, TimeSpan? debounce = null)
    {
        _window = window;
        _save = save;
        _timer = new() { Interval = debounce ?? Debounce };
        _timer.Tick += OnTick;

        // Listens only from the first render on: positioning and first layout at startup are no change by the
        // user, and must not overwrite a broken file with defaults.
        // Source: https://learn.microsoft.com/dotnet/api/system.windows.window.contentrendered
        window.ContentRendered += OnContentRendered;
        window.Closed += OnClosed;
    }

    private void OnContentRendered(object? sender, EventArgs e)
    {
        _window.ContentRendered -= OnContentRendered;
        _window.LocationChanged += OnBoundsChanged;
        _window.SizeChanged += OnBoundsChanged;
    }

    private void OnBoundsChanged(object? sender, EventArgs e)
    {
        _timer.Stop();
        _timer.Start();
    }

    private void OnTick(object? sender, EventArgs e)
    {
        _timer.Stop();
        Save();
    }

    /// <summary>Hands over only what is still pending: closing without a change leaves the file alone.</summary>
    private void OnClosed(object? sender, EventArgs e)
    {
        _window.ContentRendered -= OnContentRendered;
        _window.LocationChanged -= OnBoundsChanged;
        _window.SizeChanged -= OnBoundsChanged;
        _window.Closed -= OnClosed;

        if (_timer.IsEnabled)
        {
            _timer.Stop();
            Save();
        }
    }

    private void Save()
    {
        // Minimized, Windows reports Left/Top = -32000; maximized is not the size the player chose.
        if (_window.WindowState != WindowState.Normal)
        {
            return;
        }

        _save(Current());
    }

    // ActualWidth/Height instead of Width/Height: the rendered size, as the lock window uses it too.
    private WindowBounds Current() => new(_window.Left, _window.Top, _window.ActualWidth, _window.ActualHeight);
}
