using System.Collections.Concurrent;
using System.Diagnostics;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using CargoPlan.App.Settings;
using CargoPlan.App.ViewModels;
using CargoPlan.App.Vr;
using CargoPlan.Core.Tests;

namespace CargoPlan.App.Tests;

// T14.4: the settings window's VR section. Its changes go to the session like the Plan tab section's; on and off and the
// place are the overlay's, as the hotkeys run them.
public sealed class VrSettingsViewModelTests
{
    private readonly OverlayViewModel _overlay = new(FrozenShips.Load("hull_a"));
    private readonly List<VrSettings> _written = [];
    private readonly ConcurrentQueue<VrGesture> _gestures = new();
    private readonly ConcurrentQueue<TaskCompletionSource> _delays = new();
    private readonly List<TimeSpan> _waited = [];

    // What the session holds and tells (SettingsSession.ChangeVr, VrChanged): the same values twice are no change.
    private VrSettings _session = VrSettings.Default;
    private EventHandler<VrSettings>? _changed;

    public VrSettingsViewModelTests() => _overlay.VrGestured += _gestures.Enqueue;

    private VrSettingsViewModel Create(VrSettings? current = null)
    {
        _session = current ?? VrSettings.Default;
        return new VrSettingsViewModel(
            _session,
            vr =>
            {
                _written.Add(vr);
                Session(vr);
            },
            handler => _changed += handler,
            handler => _changed -= handler,
            _overlay,
            wait =>
            {
                _waited.Add(wait);
                TaskCompletionSource delay = new();
                _delays.Enqueue(delay);
                return delay.Task;
            });
    }

    private void Session(VrSettings vr)
    {
        if (vr != _session)
        {
            _session = vr;
            _changed?.Invoke(this, vr);
        }
    }

    [Fact]
    public void From_Windows_11_the_section_shows_its_controls()
    {
        var viewModel = Create();

        viewModel.IsAvailable.Should().Be(_overlay.IsVrAvailable);
        viewModel.IsUnavailable.Should().Be(!_overlay.IsVrAvailable);
    }

    [Fact]
    public void Below_Windows_11_the_section_says_why_instead_of_its_controls()
    {
        // T14.7a, E1: a missing section reads as a missing feature; one line says why.
        var overlay = new OverlayViewModel(FrozenShips.Load("hull_a")) { IsVrAvailable = false };

        var viewModel = new VrSettingsViewModel(VrSettings.Default, _ => { }, _ => { }, _ => { }, overlay);

        viewModel.IsAvailable.Should().BeFalse();
        viewModel.IsUnavailable.Should().BeTrue();
        VrSettingsViewModel.UnavailableText.Should().Be("VR mode requires Windows 11.");
    }

    [Fact]
    public void Opening_shows_the_values_and_writes_nothing()
    {
        var viewModel = Create(VrSettings.Default with { YawDegrees = 17.55, PitchDegrees = -0.98, DistanceMeters = 2, HeightMeters = -0.25, WidthMeters = 0.7, Opacity = 0.35 });

        (viewModel.YawDegrees, viewModel.PitchDegrees, viewModel.DistanceMeters, viewModel.HeightMeters, viewModel.WidthMeters)
            .Should().Be((17.55, -0.98, 2.0, -0.25, 0.7));
        viewModel.OpacityPercent.Should().Be(35);
        (viewModel.YawText, viewModel.PitchText, viewModel.DistanceText, viewModel.HeightText, viewModel.WidthText, viewModel.OpacityText)
            .Should().Be(("18°", "-1°", "2.00 m", "-0.25 m", "0.70 m", "35 %"));
        _written.Should().BeEmpty();
    }

    [Fact]
    public void The_slider_ranges_are_those_of_the_settings()
    {
        // T14.3a: the reader clamps to these ranges, so nothing set here is ever corrected with a line.
        (VrSettingsViewModel.MinYawDegrees, VrSettingsViewModel.MaxYawDegrees).Should().Be((-90.0, 90.0));
        (VrSettingsViewModel.MinPitchDegrees, VrSettingsViewModel.MaxPitchDegrees).Should().Be((-60.0, 60.0));
        (VrSettingsViewModel.MinDistanceMeters, VrSettingsViewModel.MaxDistanceMeters).Should().Be((0.3, 5.0));
        (VrSettingsViewModel.MinHeightMeters, VrSettingsViewModel.MaxHeightMeters).Should().Be((-1.0, 1.0));
        (VrSettingsViewModel.MinWidthMeters, VrSettingsViewModel.MaxWidthMeters).Should().Be((0.1, 3.0));
        (VrSettingsViewModel.MinOpacityPercent, VrSettingsViewModel.MaxOpacityPercent).Should().Be((10.0, 100.0));
    }

    [Fact]
    public void A_slider_writes_its_own_value_rounded_and_the_others_as_they_are()
    {
        // A placed yaw (17.55) stays when the width moves; a slider step's float noise doesn't reach the file.
        var viewModel = Create(VrSettings.Default with { Enabled = true, YawDegrees = 17.55 });

        viewModel.WidthMeters = 0.15000000000000002;
        viewModel.PitchDegrees = -12.4;
        viewModel.OpacityPercent = 80;

        _written.Should().Equal(
            VrSettings.Default with { Enabled = true, YawDegrees = 17.55, WidthMeters = 0.15 },
            VrSettings.Default with { Enabled = true, YawDegrees = 17.55, WidthMeters = 0.15, PitchDegrees = -12 },
            VrSettings.Default with { Enabled = true, YawDegrees = 17.55, WidthMeters = 0.15, PitchDegrees = -12, Opacity = 0.8 });
        viewModel.PitchDegrees.Should().Be(-12.0, "the session's value comes back");
    }

    [Fact]
    public void Every_value_reaches_its_own_key()
    {
        var viewModel = Create();

        viewModel.YawDegrees = -40;
        viewModel.DistanceMeters = 2.35;
        viewModel.HeightMeters = 0.1;

        _session.Should().Be(VrSettings.Default with { YawDegrees = -40, DistanceMeters = 2.35, HeightMeters = 0.1 });
    }

    [Fact]
    public void A_place_from_the_hotkey_shows_and_is_not_written_back()
    {
        var viewModel = Create();
        List<string?> changes = [];
        viewModel.PropertyChanged += (_, e) => changes.Add(e.PropertyName);

        Session(VrSettings.Default with { YawDegrees = 17.55, PitchDegrees = -0.98 });

        viewModel.YawDegrees.Should().Be(17.55);
        viewModel.PitchDegrees.Should().Be(-0.98);
        changes.Should().Contain([nameof(VrSettingsViewModel.YawText), nameof(VrSettingsViewModel.PitchText)]);
        _written.Should().BeEmpty();
    }

    [Fact]
    public void Reset_sets_the_placement_defaults_and_keeps_on_and_off()
    {
        // Approval T14.4 answer 3 (D30): every section has its reset; on and off stays like the download switch (D63).
        var viewModel = Create(new VrSettings(true, -20, 10, 3, 0.5, 1.5, 0.4));

        viewModel.ResetCommand.Execute(null);

        _written.Should().Equal(VrSettings.Default with { Enabled = true });
        (viewModel.YawDegrees, viewModel.PitchDegrees, viewModel.DistanceMeters, viewModel.HeightMeters, viewModel.WidthMeters, viewModel.OpacityPercent)
            .Should().Be((28.0, 1.0, 1.45, 0.1, 0.6, 100));
    }

    [Fact]
    public void The_switch_shows_whether_vr_is_on_and_turns_it_like_the_hotkey()
    {
        var viewModel = Create();
        List<bool> toggled = [];
        _overlay.VrToggled += toggled.Add;
        List<string?> changes = [];
        viewModel.PropertyChanged += (_, e) => changes.Add(e.PropertyName);

        viewModel.IsOn.Should().BeFalse();
        viewModel.IsOn = true;

        _overlay.IsVrOn.Should().BeTrue();
        toggled.Should().Equal(true);
        changes.Should().Contain(nameof(VrSettingsViewModel.IsOn));

        // The binding writes the value back once more: no second toggle.
        viewModel.IsOn = true;
        toggled.Should().Equal(true);

        // SteamVR missing: the session ends by itself, the switch follows, vr.enabled is no business of this (T14.3b).
        changes.Clear();
        _overlay.ApplyVrReport(new VrReport(false, OpenVrSession.NotRunningText));

        viewModel.IsOn.Should().BeFalse();
        changes.Should().Contain(nameof(VrSettingsViewModel.IsOn));
        toggled.Should().Equal(true);
    }

    [Fact]
    public void Place_cannot_start_while_vr_is_off()
    {
        var viewModel = Create();

        viewModel.PlaceCommand.CanExecute(null).Should().BeFalse();

        _overlay.IsVrOn = true;
        viewModel.PlaceCommand.CanExecute(null).Should().BeTrue();
    }

    [Fact]
    public async Task Place_holds_from_the_click_counts_down_and_releases_after_three_seconds()
    {
        // Approval T14.4 answer 1: the overlay follows the head from the click; the headset doesn't see this window.
        var viewModel = Create();
        _overlay.IsVrOn = true;
        viewModel.PlaceText.Should().Be("Place in 3 s");

        var running = viewModel.PlaceCommand.ExecuteAsync(null);

        _gestures.Should().Equal(VrGesture.BeginPlace);
        viewModel.PlaceText.Should().Be("Placing… 3");
        viewModel.PlaceCommand.CanExecute(null).Should().BeFalse("one countdown at a time");

        await Next();
        await Until(() => viewModel.PlaceText == "Placing… 2");
        await Next();
        await Until(() => viewModel.PlaceText == "Placing… 1");
        _gestures.Should().Equal(VrGesture.BeginPlace);
        await Next();
        await running;

        _gestures.Should().Equal(VrGesture.BeginPlace, VrGesture.EndPlace);
        _waited.Should().Equal(TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(1));
        viewModel.PlaceText.Should().Be("Place in 3 s");
        viewModel.PlaceCommand.CanExecute(null).Should().BeTrue();
    }

    [Fact]
    public async Task The_release_comes_even_when_vr_ends_or_the_window_closes_during_the_countdown()
    {
        // Never left head-locked: the session drops a release it doesn't hold (T14.3b).
        var viewModel = Create();
        _overlay.IsVrOn = true;
        var running = viewModel.PlaceCommand.ExecuteAsync(null);

        _overlay.ApplyVrReport(new VrReport(false, OpenVrSession.ClosedText));
        viewModel.Detach();
        while (!running.IsCompleted)
        {
            await Next();
        }

        await running;
        _gestures.Should().Equal(VrGesture.BeginPlace, VrGesture.EndPlace);
    }

    [Fact]
    public void Detach_stops_following_the_session_and_the_overlay()
    {
        var viewModel = Create();
        viewModel.Detach();
        List<string?> changes = [];
        viewModel.PropertyChanged += (_, e) => changes.Add(e.PropertyName);

        Session(VrSettings.Default with { WidthMeters = 2 });
        _overlay.IsVrOn = true;

        viewModel.WidthMeters.Should().Be(0.6);
        changes.Should().BeEmpty();
    }

    [Fact]
    public void A_snapping_slider_keeps_a_placed_value_and_writes_nothing_back()
    {
        // A3: the window's sliders snap to their ticks (ValueSliderStyle); WPF snaps only what the player moves, not a
        // value set through the binding, so opening the window doesn't round a placed 17.55° to 18°.
        Sta.Run(() =>
        {
            var viewModel = Create(VrSettings.Default with { YawDegrees = 17.55 });
            Slider slider = new()
            {
                Minimum = VrSettingsViewModel.MinYawDegrees,
                Maximum = VrSettingsViewModel.MaxYawDegrees,
                IsSnapToTickEnabled = true,
                TickFrequency = 1,
            };

            slider.SetBinding(RangeBase.ValueProperty, new Binding(nameof(VrSettingsViewModel.YawDegrees)) { Source = viewModel, Mode = BindingMode.TwoWay });

            slider.Value.Should().Be(17.55);
            viewModel.YawDegrees.Should().Be(17.55);
            _written.Should().BeEmpty();
        });
    }

    // Finishes the oldest pending second of the countdown, once the command has asked for it.
    private async Task Next()
    {
        TaskCompletionSource? delay = null;
        await Until(() => _delays.TryDequeue(out delay));
        delay!.SetResult();
    }

    private static async Task Until(Func<bool> condition)
    {
        var watch = Stopwatch.StartNew();
        while (!condition())
        {
            watch.Elapsed.Should().BeLessThan(TimeSpan.FromSeconds(5), "the countdown should have got there");
            await Task.Delay(5);
        }
    }
}
