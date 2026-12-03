using System.Diagnostics;
using System.Windows;
using System.Windows.Threading;
using CargoPlan.App.Diagnostics;
using CargoPlan.App.ViewModels;
using CargoPlan.App.Win32;

namespace CargoPlan.App;

/// <summary>
/// Polls the foreground process and the cursor state and sets <see cref="OverlayViewModel.IsAutoLocked"/>;
/// the decision itself is <see cref="AutoLockRule"/>. The DispatcherTimer ticks on the UI thread, so the
/// view model is only touched there. No thread, no hook: Windows has no event for the cursor state,
/// so polling is needed anyway (D11, addendum T3.3). For VR edit (K15, D132) it also tells whether the cursor is over the
/// overlay's window and whether Star Citizen's clip leaves the overlay in reach; reads only, moves nothing.
/// </summary>
public sealed class CursorStateMonitor
{
    /// <summary>Well below the time it takes to release a crate after the cursor hides.</summary>
    public static readonly TimeSpan Interval = TimeSpan.FromMilliseconds(150);

    private readonly OverlayViewModel _viewModel;
    private readonly Func<nint> _overlayWindow;
    private readonly LockLog? _log;

    // The position lines' clock (K15 step 0b); monotonic, unlike DateTime.Now.
    private readonly Stopwatch _clock = Stopwatch.StartNew();
    private readonly DispatcherTimer _timer = new() { Interval = Interval };

    // GetForegroundWindow is cheap, resolving the process name is not: only on a window change.
    private nint _lastWindow;
    private string? _lastProcessName;

    /// <param name="overlayWindow">The overlay's HWND, for its rectangle in screen pixels (K15, D132).</param>
    /// <param name="log">Set by <c>--log-lock</c> (K15 step 0): every change of the readings goes to cargoplan.log.</param>
    public CursorStateMonitor(OverlayViewModel viewModel, Func<nint> overlayWindow, LockLog? log = null)
    {
        _viewModel = viewModel;
        _overlayWindow = overlayWindow;
        _log = log;
        _timer.Tick += OnTick;
    }

    public void Start() => _timer.Start();

    public void Stop() => _timer.Stop();

    private void OnTick(object? sender, EventArgs e)
    {
        var window = NativeMethods.GetForegroundWindow();
        if (window != _lastWindow)
        {
            _lastWindow = window;
            _lastProcessName = ProcessNameOf(window);
        }

        // Read once for the decision and the log. Denied (secure desktop) counts as showing: no auto-lock there.
        var cursor = NativeMethods.ReadCursor();
        var position = NativeMethods.GetCursorPosition();
        var clip = NativeMethods.GetCursorClip();

        // A hidden window keeps its rectangle; the cursor isn't over what nobody sees.
        var overlay = _viewModel.IsOverlayHidden ? null : NativeMethods.GetWindowBounds(_overlayWindow());
        var overOverlay = IsOver(position, overlay);

        // Unchanged values raise no PropertyChanged, so setting them every tick is free. Over first: it decides
        // whether VR edit lifts the lock right now.
        _viewModel.IsCursorOverOverlay = overOverlay;
        _viewModel.IsOverlayOutOfReach = IsOutOfReach(clip, overlay);
        _viewModel.IsAutoLocked = AutoLockRule.Next(
            _viewModel.IsAutoLocked, _lastProcessName, cursor?.IsShowing ?? true, overOverlay && _viewModel.IsVrConnected);

        if (_log is not null)
        {
            WriteLog(_log, cursor, clip, position);
        }
    }

    /// <summary>
    /// Whether <paramref name="cursor"/> lies in <paramref name="window"/> (screen pixels; right and bottom edge out, as
    /// GetWindowRect's). By rectangle, not WindowFromPoint: a locked overlay is click-through, and whether WindowFromPoint
    /// skips such a window is not documented (A3).
    /// </summary>
    internal static bool IsOver(Point? cursor, (int X, int Y, int Width, int Height)? window) =>
        cursor is { } p && window is { } w && p.X >= w.X && p.X < w.X + w.Width && p.Y >= w.Y && p.Y < w.Y + w.Height;

    /// <summary>Where VR edit puts the cursor when it goes on (K15, D132): the window's middle, in whole pixels.</summary>
    internal static Point Middle((int X, int Y, int Width, int Height) window) =>
        new(window.X + (window.Width / 2), window.Y + (window.Height / 2));

    /// <summary>
    /// The clipped cursor can't get onto the overlay at all (K15 0b: Star Citizen clips the hidden cursor to its window).
    /// Partly in reach counts as in reach; nothing known is no reason to tell.
    /// </summary>
    internal static bool IsOutOfReach(Int32Rect? clip, (int X, int Y, int Width, int Height)? window) =>
        clip is { } c && window is { } w
        && (w.X >= c.X + c.Width || w.X + w.Width <= c.X || w.Y >= c.Y + c.Height || w.Y + w.Height <= c.Y);

    /// <summary>
    /// <c>--log-lock</c> (K15 step 0, 0b): the readings behind the decision, the clip rectangle and, at most once a second
    /// after a move, the position. Reads only; nothing here feeds back into the lock.
    /// </summary>
    private void WriteLog(LockLog log, NativeMethods.CursorState? cursor, Int32Rect? clip, Point? position)
    {
        var sample = new LockSample(_lastProcessName, cursor?.Flags, cursor?.Handle ?? 0, clip, _viewModel.IsAutoLocked);
        if (log.Next(sample) is { } line)
        {
            AppLog.Write("Lock", line);
        }

        if (log.Position(position, _clock.Elapsed) is { } text)
        {
            AppLog.Write("Lock", text);
        }
    }

    /// <summary>
    /// null if there is no window or its process is gone by now: that is "not the game", not an error.
    /// Also used by the polled hotkeys (D97), which fire only with the game in front.
    /// </summary>
    internal static string? ProcessNameOf(nint window)
    {
        if (NativeMethods.GetWindowProcessId(window) is not { } processId)
        {
            return null;
        }

        // The process can exit between GetWindowProcessId and here.
        // Sources: https://learn.microsoft.com/dotnet/api/system.diagnostics.process.getprocessbyid (ArgumentException)
        //          https://learn.microsoft.com/dotnet/api/system.diagnostics.process.processname (InvalidOperationException)
        try
        {
            using var process = Process.GetProcessById(processId);
            return process.ProcessName;
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return null;
        }
    }
}
