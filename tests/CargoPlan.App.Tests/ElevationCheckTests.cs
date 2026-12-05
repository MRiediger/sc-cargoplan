using CargoPlan.App.Hotkeys;

namespace CargoPlan.App.Tests;

/// <summary>
/// Star Citizen as administrator, CargoPlan not (K18, D134): Windows hides the keys from the polled hotkeys while the game
/// is in front (UIPI, D97), and the player sees nothing happen. The check asks once per game process, only when its
/// window comes to the front, and never when CargoPlan runs as administrator itself.
/// </summary>
public sealed class ElevationCheckTests
{
    private const int Game = 16912;
    private const int Restarted = 20480;

    private readonly Dictionary<int, bool?> _elevated = [];
    private readonly HashSet<int> _running = [Game, Restarted];
    private readonly List<int> _asked = [];
    private readonly List<string> _log = [];

    private ElevationCheck Create(bool selfElevated = false) => new(
        selfElevated,
        pid =>
        {
            _asked.Add(pid);
            return _elevated.GetValueOrDefault(pid);
        },
        _running.Contains,
        _log.Add);

    [Fact]
    public void The_game_as_administrator_in_front_gives_the_notice()
    {
        _elevated[Game] = true;
        var check = Create();

        check.Foreground(Game).Should().BeTrue("the notice changed");
        check.Notice(anyHotkey: true).Should().Be(ElevationCheck.Text);
    }

    [Fact]
    public void The_notice_names_the_cause_and_the_way_out()
    {
        ElevationCheck.Text.Should().Be(
            "Star Citizen runs as administrator – hotkeys can't reach CargoPlan over the game. Start both normally, the RSI Launcher too.");
    }

    [Fact]
    public void The_game_started_normally_gives_none()
    {
        _elevated[Game] = false;
        var check = Create();

        check.Foreground(Game).Should().BeFalse();
        check.Notice(anyHotkey: true).Should().BeNull();
    }

    [Fact]
    public void Denied_is_unknown_not_administrator()
    {
        // A launcher subprocess gave ERROR_ACCESS_DENIED in the measurement of 04.12.2026: no notice on a guess.
        _elevated[Game] = null;
        var check = Create();

        check.Foreground(Game).Should().BeFalse();
        check.Notice(anyHotkey: true).Should().BeNull();
        _log.Should().ContainSingle().Which.Should().Contain("unknown");
    }

    [Fact]
    public void CargoPlan_as_administrator_never_asks()
    {
        _elevated[Game] = true;
        var check = Create(selfElevated: true);

        check.Foreground(Game).Should().BeFalse();
        check.Notice(anyHotkey: true).Should().BeNull();
        _asked.Should().BeEmpty();
    }

    [Fact]
    public void Each_game_process_is_asked_and_logged_once()
    {
        _elevated[Game] = true;
        var check = Create();

        check.Foreground(Game);
        check.Foreground(null);
        check.Foreground(Game).Should().BeFalse("nothing changed");

        _asked.Should().Equal(Game);
        _log.Should().ContainSingle().Which.Should().Contain("16912").And.Contain("administrator");
    }

    [Fact]
    public void The_game_started_normally_is_logged_too()
    {
        _elevated[Game] = false;
        Create().Foreground(Game);

        _log.Should().ContainSingle().Which.Should().Contain("not as administrator");
    }

    [Fact]
    public void Without_a_hotkey_there_is_none()
    {
        _elevated[Game] = true;
        var check = Create();
        check.Foreground(Game);

        check.Notice(anyHotkey: false).Should().BeNull();
    }

    [Fact]
    public void It_stays_while_another_window_is_in_front_and_the_game_runs()
    {
        _elevated[Game] = true;
        var check = Create();
        check.Foreground(Game);

        check.Foreground(null).Should().BeFalse();
        check.Notice(anyHotkey: true).Should().Be(ElevationCheck.Text);
    }

    [Fact]
    public void The_game_started_again_normally_ends_it()
    {
        _elevated[Game] = true;
        _elevated[Restarted] = false;
        var check = Create();
        check.Foreground(Game);

        check.Foreground(Restarted).Should().BeTrue();
        check.Notice(anyHotkey: true).Should().BeNull();
    }

    [Fact]
    public void It_goes_at_the_next_window_change_after_the_game_ended()
    {
        // E3 of the K18 release: no timer, the window change the poller sees anyway.
        _elevated[Game] = true;
        var check = Create();
        check.Foreground(Game);
        _running.Remove(Game);

        check.Foreground(null).Should().BeTrue();
        check.Notice(anyHotkey: true).Should().BeNull();
        _log.Should().HaveCount(2).And.Contain(l => l.Contains("ended"));
    }

    [Fact]
    public void A_running_game_is_not_looked_up_while_nothing_shows()
    {
        // The process lookup only while the notice stands: a normal game costs nothing on a window change.
        _elevated[Game] = false;
        _running.Clear();
        var check = Create();
        check.Foreground(Game);

        check.Foreground(null).Should().BeFalse();
        _log.Should().ContainSingle();
    }
}
