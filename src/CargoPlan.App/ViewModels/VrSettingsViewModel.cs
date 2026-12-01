using System.ComponentModel;
using System.Globalization;
using CargoPlan.App.Settings;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CargoPlan.App.ViewModels;

/// <summary>
/// The settings window's VR section (T14.4, D131): where the overlay hangs in the headset, set while VR runs. Every value
/// goes to the session at once (D30), which saves it and hands it to the mirror (<see cref="SettingsSession.VrChanged"/>);
/// it follows the session while the window is open, so a place from the hotkey shows here too. On and off is the
/// overlay's toggle, as the hotkey runs it; "Place in 3 s" is the hotkey's hold and release with a countdown between. The
/// three VR hotkeys of the section belong to <see cref="HotkeysViewModel"/>, one list for the conflict check.
/// </summary>
public sealed partial class VrSettingsViewModel : ObservableObject
{
    public const string Hint = "Shows the overlay in SteamVR. CargoPlan never starts SteamVR; turn it on once SteamVR runs. Use it with the mouse on this window, in the game's ESC menu.";

    /// <summary>Instead of the section's controls below Windows 11 (T14.7a, E1 of the approval).</summary>
    public const string UnavailableText = "VR mode requires Windows 11.";

    public const string PlaceIdleText = "Place in 3 s";

    public const string PlaceHint = "Click, then look where the overlay should hang: it follows your head for 3 seconds and stays there.";

    public const string ResetHint = "Reset where the overlay hangs to the defaults. On / off and the hotkeys stay as they are.";

    /// <summary>The countdown's length in seconds (D131 design §3.3 step 4).</summary>
    public const int PlaceSeconds = 3;

    private static readonly TimeSpan Second = TimeSpan.FromSeconds(1);

    private readonly Action<VrSettings> _change;
    private readonly Action<EventHandler<VrSettings>> _unfollow;
    private readonly OverlayViewModel _overlay;
    private readonly Func<TimeSpan, Task> _delay;

    // What the session holds, as last shown or written; a slider changes only its own value of it.
    private VrSettings _shown;

    // True while values come from the session: they are what it holds already, nothing to write back.
    private bool _following;

    /// <param name="change">Writes the whole vr section into the session (<see cref="SettingsSession.ChangeVr"/>).</param>
    /// <param name="follow">Subscribes to <see cref="SettingsSession.VrChanged"/>.</param>
    /// <param name="unfollow">Unsubscribes, from <see cref="Detach"/> when the window closes.</param>
    /// <param name="overlay">Its VR wish and gestures, the same the hotkeys use (T14.3b).</param>
    /// <param name="delay">The countdown's second; <see cref="Task.Delay(TimeSpan)"/> outside tests.</param>
    public VrSettingsViewModel(
        VrSettings current,
        Action<VrSettings> change,
        Action<EventHandler<VrSettings>> follow,
        Action<EventHandler<VrSettings>> unfollow,
        OverlayViewModel overlay,
        Func<TimeSpan, Task>? delay = null)
    {
        (_change, _unfollow, _overlay, _delay) = (change, unfollow, overlay, delay ?? (wait => Task.Delay(wait)));
        _shown = current;
        Show(current);
        follow(OnSessionChanged);
        overlay.PropertyChanged += OnOverlayChanged;
    }

    public static double MinYawDegrees => -VrSettings.MaxYawDegrees;

    public static double MaxYawDegrees => VrSettings.MaxYawDegrees;

    public static double MinPitchDegrees => -VrSettings.MaxPitchDegrees;

    public static double MaxPitchDegrees => VrSettings.MaxPitchDegrees;

    public static double MinDistanceMeters => VrSettings.MinDistanceMeters;

    public static double MaxDistanceMeters => VrSettings.MaxDistanceMeters;

    public static double MinHeightMeters => -VrSettings.MaxHeightMeters;

    public static double MaxHeightMeters => VrSettings.MaxHeightMeters;

    public static double MinWidthMeters => VrSettings.MinWidthMeters;

    public static double MaxWidthMeters => VrSettings.MaxWidthMeters;

    public static double MinOpacityPercent => Math.Round(VrSettings.MinOpacity * 100);

    public static double MaxOpacityPercent => 100;

    /// <summary>This Windows runs the VR mode (Windows 11 and up): the section shows its controls (T14.7a).</summary>
    public bool IsAvailable => _overlay.IsVrAvailable;

    /// <summary>Below Windows 11: the section shows <see cref="UnavailableText"/> instead of its controls.</summary>
    public bool IsUnavailable => !_overlay.IsVrAvailable;

    /// <summary>VR shows now (the overlay's wish, which a session that ends by itself turns off); set = the toggle.</summary>
    public bool IsOn
    {
        get => _overlay.IsVrOn;
        set
        {
            if (value != _overlay.IsVrOn)
            {
                _overlay.ToggleVrCommand.Execute(null);
            }
        }
    }

    /// <summary>Degrees, positive = right of the view (vr.yawDegrees); a slider step is a whole degree.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(YawText))]
    public partial double YawDegrees { get; set; }

    /// <summary>Degrees, positive = above eye height (vr.pitchDegrees).</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PitchText))]
    public partial double PitchDegrees { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DistanceText))]
    public partial double DistanceMeters { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HeightText))]
    public partial double HeightMeters { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(WidthText))]
    public partial double WidthMeters { get; set; }

    /// <summary>The file holds the share (vr.opacity), the slider percent, like the hologram's opacity.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(OpacityText))]
    public partial int OpacityPercent { get; set; }

    public string YawText => Invariant($"{YawDegrees:0}°");

    public string PitchText => Invariant($"{PitchDegrees:0}°");

    public string DistanceText => Invariant($"{DistanceMeters:0.00} m");

    public string HeightText => Invariant($"{HeightMeters:0.00} m");

    public string WidthText => Invariant($"{WidthMeters:0.00} m");

    public string OpacityText => Invariant($"{OpacityPercent} %");

    /// <summary>Seconds left of the countdown; 0 = none runs.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PlaceText))]
    public partial int Countdown { get; private set; }

    /// <summary>The button's text: "Place in 3 s", while counting "Placing… 2".</summary>
    public string PlaceText => Countdown > 0 ? Invariant($"Placing… {Countdown}") : PlaceIdleText;

    /// <summary>The window closed: no more following the session or the overlay. A running countdown still releases.</summary>
    public void Detach()
    {
        _unfollow(OnSessionChanged);
        _overlay.PropertyChanged -= OnOverlayChanged;
    }

    /// <summary>
    /// The placeVr hotkey's hold from the click (the overlay follows the head, the only sign of it in the headset: this
    /// window isn't mirrored), its release after <see cref="PlaceSeconds"/>. The release comes whatever happens meanwhile
    /// (VR off, window closed): the session drops one it doesn't hold (T14.3b). One countdown at a time: the toolkit's
    /// async command can't execute while it runs.
    /// </summary>
    // Source: https://learn.microsoft.com/dotnet/communitytoolkit/mvvm/generators/relaycommand (asynchronous commands)
    [RelayCommand(CanExecute = nameof(CanPlace))]
    private async Task Place()
    {
        _overlay.BeginPlaceVrCommand.Execute(null);
        try
        {
            for (var left = PlaceSeconds; left > 0; left--)
            {
                Countdown = left;
                await _delay(Second);
            }
        }
        finally
        {
            Countdown = 0;
            _overlay.EndPlaceVrCommand.Execute(null);
        }
    }

    private bool CanPlace() => _overlay.IsVrOn;

    /// <summary>Where the overlay hangs back to the defaults (D30: a reset per section); on and off stays, like D63's switch.</summary>
    [RelayCommand]
    private void Reset()
    {
        var reset = VrSettings.Default with { Enabled = _shown.Enabled };
        Write(reset);
        Show(reset);
    }

    // A slider writes its own value, rounded to its step; the others stay as the session holds them (a placed 17.55°).
    partial void OnYawDegreesChanged(double value) => Write(_shown with { YawDegrees = Math.Round(value) });

    partial void OnPitchDegreesChanged(double value) => Write(_shown with { PitchDegrees = Math.Round(value) });

    partial void OnDistanceMetersChanged(double value) => Write(_shown with { DistanceMeters = Math.Round(value, 2) });

    partial void OnHeightMetersChanged(double value) => Write(_shown with { HeightMeters = Math.Round(value, 2) });

    partial void OnWidthMetersChanged(double value) => Write(_shown with { WidthMeters = Math.Round(value, 2) });

    partial void OnOpacityPercentChanged(int value) => Write(_shown with { Opacity = value / 100.0 });

    private void Write(VrSettings next)
    {
        if (_following)
        {
            return;
        }

        _shown = next;
        _change(next);
    }

    private void OnSessionChanged(object? sender, VrSettings settings) => Show(settings);

    private void Show(VrSettings settings)
    {
        _following = true;
        _shown = settings;
        (YawDegrees, PitchDegrees, DistanceMeters, HeightMeters, WidthMeters) =
            (settings.YawDegrees, settings.PitchDegrees, settings.DistanceMeters, settings.HeightMeters, settings.WidthMeters);
        OpacityPercent = (int)Math.Round(settings.Opacity * 100);
        _following = false;
    }

    private void OnOverlayChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(OverlayViewModel.IsVrOn))
        {
            OnPropertyChanged(nameof(IsOn));
            PlaceCommand.NotifyCanExecuteChanged();
        }
    }

    private static string Invariant(FormattableString text) => text.ToString(CultureInfo.InvariantCulture);
}
