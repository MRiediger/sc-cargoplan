using System.Diagnostics;
using static System.FormattableString;

namespace CargoPlan.App.Hotkeys;

/// <summary>
/// Star Citizen as administrator, CargoPlan not (K18, D134): Windows hides the keys from <c>GetAsyncKeyState</c> while
/// the game is in front (UIPI), so the polled hotkeys (D97) read nothing and the player sees F3 do nothing. An RSI Launcher
/// started as administrator passes that on to the game. Asked once per game process, when its window comes to the front;
/// never when CargoPlan runs as administrator itself. The line goes when a game started normally comes to the front or,
/// at the next window change, when the game has ended. Pure but for the delegates, for the tests.
/// </summary>
/// <param name="selfElevated">CargoPlan runs as administrator: nothing to tell, nothing asked.</param>
/// <param name="isElevated"><c>NativeMethods.IsProcessElevated</c> in the app; null = unknown (denied, gone).</param>
/// <param name="isRunning"><see cref="IsRunning"/> in the app; asked only while the line stands.</param>
/// <param name="log">One line per game process, for a bug report.</param>
public sealed class ElevationCheck(bool selfElevated, Func<int, bool?> isElevated, Func<int, bool> isRunning, Action<string> log)
{
    public const string Text =
        "Star Citizen runs as administrator – hotkeys can't reach CargoPlan over the game. Start both normally, the RSI Launcher too.";

    // The game process asked last, and whether it runs as administrator.
    private int? _pid;
    private bool _elevated;

    /// <summary>
    /// On each change of the foreground window: <paramref name="gamePid"/> is the game's process while its window is in
    /// front, otherwise null. True if <see cref="Notice"/> changed.
    /// </summary>
    public bool Foreground(int? gamePid)
    {
        if (selfElevated)
        {
            return false;
        }

        var before = _elevated;
        if (gamePid is { } pid && pid != _pid)
        {
            _pid = pid;
            var elevated = isElevated(pid);
            _elevated = elevated == true;
            log(elevated switch
            {
                true => Invariant($"Star Citizen (pid {pid}) runs as administrator, CargoPlan doesn't: hotkeys read no keys over the game."),
                false => Invariant($"Star Citizen (pid {pid}) runs not as administrator."),
                null => Invariant($"Star Citizen (pid {pid}): administrator unknown, access denied; no notice."),
            });
        }
        else if (gamePid is null && _elevated && _pid is { } gone && !isRunning(gone))
        {
            log(Invariant($"Star Citizen (pid {gone}) ended: the administrator notice goes."));
            _pid = null;
            _elevated = false;
        }

        return _elevated != before;
    }

    /// <summary>The notice line, or null; only with a hotkey set, without one there is nothing to miss.</summary>
    public string? Notice(bool anyHotkey) => _elevated && anyHotkey ? Text : null;

    /// <summary>Whether the process still runs; the process object is disposed at once.</summary>
    // Source: https://learn.microsoft.com/dotnet/api/system.diagnostics.process.getprocessbyid (ArgumentException: not running)
    public static bool IsRunning(int processId)
    {
        try
        {
            using var process = Process.GetProcessById(processId);
            return true;
        }
        catch (ArgumentException)
        {
            return false;
        }
    }
}
