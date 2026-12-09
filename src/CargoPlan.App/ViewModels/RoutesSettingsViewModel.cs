using System.Globalization;
using CargoPlan.App.Routing;
using CargoPlan.App.Settings;
using CargoPlan.Core.Json;
using CargoPlan.Core.Routing;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CargoPlan.App.ViewModels;

/// <summary>A choice of the Plan tab section: the word settings.json keeps, and what the list shows.</summary>
public sealed record RoutesChoice(string Value, string Text);

/// <summary>
/// The settings window's section of the Plan tab (T13.3): whether the tab shows at all (K13, routes.showPlanTab); the player's rank and faction, set once instead of through the
/// tab's filter buttons, which write the same values (routes.rank, routes.faction); the loops' times (T13.4,
/// routes.times), which the tab only shows; whether measured loop times count (T13.6c, routes.useMeasured); the height of the custom route's bar under the map (gate finding 7b, routes.mapLegendHeight);
/// how the block "Plan" starts (K17, routes.planBlockStart). Applied at once through the settings
/// session (D30); its own DataContext like the Ship data section's, and it follows the session while the window is open,
/// so a filter button's change shows here too.
/// </summary>
public sealed partial class RoutesSettingsViewModel : ObservableObject
{
    /// <summary>The faction choice for "both sides"; settings.json writes null for it.</summary>
    public const string AnyFaction = "any";

    private readonly Action<string, string?, RoutesTimes, bool, double, bool?, string?> _change;

    private readonly Action<EventHandler<RoutesSettings>> _unfollow;

    // The Plan tab's count of measured loops (gate finding T13.6c), followed until the window closes; null without a tab.
    private readonly IMeasuredSummary? _measured;

    // The running route, which keeps the Plan tab shown (K13); null without one.
    private readonly ActiveRouteViewModel? _route;

    // True while values come from the session: they are what it holds already, nothing to write back.
    private bool _following;

    // The switch as the file has it (K13); the checkbox shows it checked while a route runs, whatever this says.
    private bool _showPlanTab = true;

    /// <param name="change">Writes rank, faction (null = both), the loops' times, the measured times' switch, the map
    /// legend's height (a share), routes.showPlanTab as the file keeps it (null = shown, false = hidden) and
    /// routes.planBlockStart (null = auto) into the session's routes section.</param>
    /// <param name="follow">Subscribes to <see cref="SettingsSession.RoutesChanged"/>.</param>
    /// <param name="unfollow">Unsubscribes, from <see cref="Detach"/> when the window closes.</param>
    /// <param name="measured">How many loops the overlay's ship has measured, for the line under the switch; null hides it.</param>
    /// <param name="route">The overlay's route: while one runs the Plan tab switch is locked (K13); null never locks it.</param>
    public RoutesSettingsViewModel(
        RoutesSettings current,
        Action<string, string?, RoutesTimes, bool, double, bool?, string?> change,
        Action<EventHandler<RoutesSettings>> follow,
        Action<EventHandler<RoutesSettings>> unfollow,
        IMeasuredSummary? measured = null,
        ActiveRouteViewModel? route = null)
    {
        (_change, _unfollow, _measured, _route) = (change, unfollow, measured, route);
        if (route is not null)
        {
            route.PropertyChanged += OnRouteChanged;
        }

        Show(current);
        follow(OnSessionChanged);
        if (measured is not null)
        {
            measured.Changed += OnMeasuredChanged;
            MeasuredText = measured.Text;
        }
    }

    /// <summary>Why the switch can't be changed: the running plan needs the tab (K13, E1).</summary>
    public const string LockedHint = "Shown while a plan is running – end the plan first";

    /// <summary>The checkbox "Show the Plan tab" (K13): checked while a route runs, then the switch is locked.</summary>
    [ObservableProperty]
    public partial bool ShowPlanTab { get; set; } = true;

    /// <summary>A route runs (K13, point 3): the tab stays, the switch is disabled and the hint shows.</summary>
    public bool IsShowPlanTabLocked => _route?.HasRoute == true;

    public bool CanChangeShowPlanTab => !IsShowPlanTabLocked;

    /// <summary>"No loop measured yet with MISC Hull B – finish a plan 3 times.": why the switch changes nothing yet.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasMeasuredText))]
    public partial string MeasuredText { get; private set; } = "";

    public bool HasMeasuredText => MeasuredText.Length > 0;

    /// <summary>How the block "Plan" starts (K17, P1); the settings word, "auto" for null.</summary>
    public static IReadOnlyList<RoutesChoice> BlockStartChoices { get; } =
    [
        new(RoutesSettings.BlockAuto, "Auto – open at Start plan, folded at the first departure"),
        new(RoutesSettings.BlockOpen, "Always open"),
        new(RoutesSettings.BlockClosed, "Always folded"),
    ];

    [ObservableProperty]
    public partial string BlockStart { get; set; } = RoutesSettings.BlockAuto;

    /// <summary>
    /// "Reset to defaults" ran (K17, D30): the window resets the section's colours too, which are the look's
    /// (<see cref="SettingsViewModel.ResetPlan"/>).
    /// </summary>
    public event EventHandler? Resetting;

    public static IReadOnlyList<RoutesChoice> RankChoices { get; } =
        [.. Enum.GetValues<HaulRank>().Select(r => new RoutesChoice(EnumWords.Word(r), r.ToString()))];

    public static IReadOnlyList<RoutesChoice> FactionChoices { get; } =
    [
        new(AnyFaction, "Both sides"),
        new(EnumWords.Word(HaulFaction.Hh), "Headhunters"),
        new(EnumWords.Word(HaulFaction.Cfp), "Citizens for Prosperity"),
    ];

    /// <summary>The rank word ("senior"): the boards show every rank up to it.</summary>
    [ObservableProperty]
    public partial string Rank { get; set; } = RoutesSettings.AnyRank;

    /// <summary>The faction word, or <see cref="AnyFaction"/>; narrows Red Wind in Pyro only.</summary>
    [ObservableProperty]
    public partial string Faction { get; set; } = AnyFaction;

    public static double MinStation => RoutesTimes.MinStation;

    public static double MaxStation => RoutesTimes.MaxStation;

    public static double MinCrate => RoutesTimes.MinCrate;

    public static double MaxCrate => RoutesTimes.MaxCrate;

    public static double MinJump => RoutesTimes.MinJump;

    public static double MaxJump => RoutesTimes.MaxJump;

    public static double MinSurface => RoutesTimes.MinSurface;

    public static double MaxSurface => RoutesTimes.MaxSurface;

    /// <summary>Minutes per landing (a slider's value, whole minutes).</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StationText))]
    public partial double Station { get; set; } = RoutesTimes.Default.Station;

    /// <summary>Seconds per crate.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CrateText))]
    public partial double Crate { get; set; } = RoutesTimes.Default.Crate;

    /// <summary>Minutes per long jump.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(JumpText))]
    public partial double Jump { get; set; } = RoutesTimes.Default.Jump;

    /// <summary>Minutes per landing on a surface (K21a, D136).</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SurfaceText))]
    public partial double Surface { get; set; } = RoutesTimes.Default.SurfaceMinutes;

    /// <summary>Loops flown 3 times or more rank by the player's median time (T13.6c, routes.useMeasured).</summary>
    [ObservableProperty]
    public partial bool UseMeasured { get; set; } = true;

    public static double MinMapLegendHeightPercent => Math.Round(RoutesSettings.MinMapLegendHeight * 100);

    public static double MaxMapLegendHeightPercent => Math.Round(RoutesSettings.MaxMapLegendHeight * 100);

    /// <summary>
    /// The height of the custom route's bar under the map, in percent of the overlay (gate finding 7b, routes.mapLegendHeight):
    /// the file holds the share, the slider percent, like the legend's "Max. height".
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(MapLegendHeightText))]
    public partial int MapLegendHeightPercent { get; set; } = (int)Math.Round(RoutesSettings.DefaultMapLegendHeight * 100);

    public string MapLegendHeightText => string.Create(CultureInfo.InvariantCulture, $"{MapLegendHeightPercent} %");

    public string StationText => string.Create(CultureInfo.InvariantCulture, $"{Station:0} min");

    public string CrateText => string.Create(CultureInfo.InvariantCulture, $"{Crate:0} s");

    public string JumpText => string.Create(CultureInfo.InvariantCulture, $"{Jump:0} min");

    public string SurfaceText => string.Create(CultureInfo.InvariantCulture, $"{Surface:0} min");

    /// <summary>The window closed: no more following the session.</summary>
    public void Detach()
    {
        _unfollow(OnSessionChanged);
        if (_measured is not null)
        {
            _measured.Changed -= OnMeasuredChanged;
        }

        if (_route is not null)
        {
            _route.PropertyChanged -= OnRouteChanged;
        }
    }

    private void OnMeasuredChanged(object? sender, EventArgs e) => MeasuredText = _measured!.Text;

    partial void OnRankChanged(string value) => Write();

    partial void OnFactionChanged(string value) => Write();

    partial void OnStationChanged(double value) => Write();

    partial void OnCrateChanged(double value) => Write();

    partial void OnJumpChanged(double value) => Write();

    partial void OnSurfaceChanged(double value) => Write();

    partial void OnUseMeasuredChanged(bool value) => Write();

    partial void OnMapLegendHeightPercentChanged(int value) => Write();

    partial void OnBlockStartChanged(string value) => Write();

    /// <summary>
    /// "Reset to defaults" of the section (K17, D30): every value it sets back in one write, not "Show the Plan tab", which
    /// is a switch of its own like the hologram download (D63); then <see cref="Resetting"/> for the colours.
    /// </summary>
    [RelayCommand]
    private void Reset()
    {
        var defaults = RoutesSettings.Default;
        _following = true;
        (Rank, Faction, BlockStart) = (defaults.Rank, AnyFaction, RoutesSettings.BlockAuto);
        (Station, Crate, Jump, Surface) = (defaults.Times.Station, defaults.Times.Crate, defaults.Times.Jump, defaults.Times.SurfaceMinutes);
        UseMeasured = defaults.UseMeasured;
        MapLegendHeightPercent = (int)Math.Round(defaults.MapLegendHeight * 100);
        _following = false;
        Write();
        Resetting?.Invoke(this, EventArgs.Empty);
    }

    partial void OnShowPlanTabChanged(bool value)
    {
        if (!_following)
        {
            _showPlanTab = value;
            Write();
        }
    }

    private void OnRouteChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(ActiveRouteViewModel.HasRoute))
        {
            OnPropertyChanged(nameof(IsShowPlanTabLocked));
            OnPropertyChanged(nameof(CanChangeShowPlanTab));
            ShowSwitch();
        }
    }

    // Checked while a route runs, else what the file says; never written back from here.
    private void ShowSwitch()
    {
        var following = _following;
        _following = true;
        ShowPlanTab = _showPlanTab || IsShowPlanTabLocked;
        _following = following;
    }

    private void Write()
    {
        if (!_following)
        {
            var times = new RoutesTimes((int)Math.Round(Station), (int)Math.Round(Crate), (int)Math.Round(Jump)).WithSurface((int)Math.Round(Surface));
            _change(Rank, Faction == AnyFaction ? null : Faction, times, UseMeasured, MapLegendHeightPercent / 100.0,
                _showPlanTab ? null : false, BlockStart == RoutesSettings.BlockAuto ? null : BlockStart);
        }
    }

    private void OnSessionChanged(object? sender, RoutesSettings settings) => Show(settings);

    private void Show(RoutesSettings settings)
    {
        _following = true;
        Rank = settings.Rank;
        Faction = settings.Faction ?? AnyFaction;
        (Station, Crate, Jump, Surface) = (settings.Times.Station, settings.Times.Crate, settings.Times.Jump, settings.Times.SurfaceMinutes);
        UseMeasured = settings.UseMeasured;
        MapLegendHeightPercent = (int)Math.Round(settings.MapLegendHeight * 100);
        BlockStart = settings.PlanBlockStart ?? RoutesSettings.BlockAuto;
        _showPlanTab = settings.IsPlanTabShown;
        ShowSwitch();
        _following = false;
    }
}
