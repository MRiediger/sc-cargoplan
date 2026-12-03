using System.Diagnostics;
using System.Windows.Threading;
using CargoPlan.App.Diagnostics;
using CargoPlan.App.ViewModels;
using CargoPlan.App.Win32;

namespace CargoPlan.App;

/// <summary>
/// Polls the foreground process and the cursor state and sets <see cref="OverlayViewModel.IsAutoLocked"/>;
/// the decision itself is <see cref="AutoLockRule"/>. The DispatcherTimer ticks on the UI thread, so the
/// view model is only touched there. No thread, no hook: Windows has no event for the cursor state,
/// so polling is needed anyway (D11, addendum T3.3).
/// </summary>
public sealed class CursorStateMonitor
{
    /// <summary>Well below the time it takes to release a crate after the cursor hides.</summary>
    public static readonly TimeSpan Interval = TimeSpan.FromMilliseconds(150);

    private readonly OverlayViewModel _viewModel;
    private readonly LockLog? _log;

    // The position lines' clock (K15 step 0b); monotonic, unlike DateTime.Now.
    private readonly Stopwatch _clock = Stopwatch.StartNew();
    private readonly DispatcherTimer _timer = new() { Interval = Interval };

    // GetForegroundWindow is cheap, resolving the process name is not: only on a window change.
    private nint _lastWindow;
    private string? _lastProcessName;

    /// <param name="log">Set by <c>--log-lock</c> (K15 step 0): every change of the readings goes to cargoplan.log.</param>
    public CursorStateMonitor(OverlayViewModel viewModel, LockLog? log = null)
    {
        _viewModel = viewModel;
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

        // Unchanged values raise no PropertyChanged, so setting it every tick is free.
        _viewModel.IsAutoLocked = AutoLockRule.ShouldLock(_lastProcessName, cursor?.IsShowing ?? true);

        if (_log is not null)
        {
            WriteLog(_log, cursor);
        }
    }

    /// <summary>
    /// <c>--log-lock</c> (K15 step 0, 0b): the readings behind the decision, the clip rectangle and, at most once a second
    /// after a move, the position. Reads only; nothing here feeds back into the lock.
    /// </summary>
    private void WriteLog(LockLog log, NativeMethods.CursorState? cursor)
    {
        var sample = new LockSample(_lastProcessName, cursor?.Flags, cursor?.Handle ?? 0, NativeMethods.GetCursorClip(), _viewModel.IsAutoLocked);
        if (log.Next(sample) is { } line)
        {
            AppLog.Write("Lock", line);
        }

        if (log.Position(NativeMethods.GetCursorPosition(), _clock.Elapsed) is { } position)
        {
            AppLog.Write("Lock", position);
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
