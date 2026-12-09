using CargoPlan.App.Editor;
using CargoPlan.App.Holo;
using CargoPlan.App.Routing;
using CargoPlan.App.Scanning;
using CargoPlan.App.Settings;
using CargoPlan.App.ShipView;
using CargoPlan.App.Vr;
using CargoPlan.Core.Missions;
using CargoPlan.Core.Models;
using CargoPlan.Core.Planning;
using CargoPlan.Core.Plans;
using CargoPlan.Core.Routing;
using CargoPlan.Core.Ships;
using CargoPlan.Core.Text;
using CargoPlan.Import.Contracts;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CargoPlan.App.ViewModels;

/// <summary>State of the overlay window. Shows what Core computes; no planning here.</summary>
/// <param name="ships">The ships there are (D59: a ship is a catalog entry); null = only <paramref name="ship"/>.</param>
public sealed partial class OverlayViewModel(Ship ship, ShipCatalog? ships = null) : ObservableObject
{
    public const string NoPlanText = "No cargo. Open the editor to enter missions.";

    /// <summary>The editVr key without a VR connection (K15, D132): VR edit is for the headset only.</summary>
    public const string VrEditNeedsVrText = "VR edit needs VR on.";

    /// <summary>
    /// VR edit on, but the overlay's window lies outside the rectangle Star Citizen clips the hidden cursor to (K15 0b).
    /// </summary>
    public const string VrEditOutOfReachText = "VR edit: move the overlay into the game window, Star Citizen keeps the cursor there.";

    public const string MoveRefusedPrefix = "Move refused: ";

    public const string TickRefusedPrefix = "Tick refused: ";

    public const string SplitRefusedPrefix = "Split refused: ";

    public const string MergeRefusedPrefix = "Merge refused: ";

    public const string SplitText = "Split crate";

    public const string MergeText = "Merge crates";

    public const string SelectOneCrateText = "Select one crate to split.";

    public const string SelectCratesText = "Select two or more crates to merge.";

    public static string ReplannedText(string madeFor, string current) => $"Plan was made for {madeFor}, re-planned for {current}.";

    /// <summary>A plan whose crate mixes were split for other racks (a file from before D70) was planned anew.</summary>
    public static string RacksReplannedText(string current) => $"Plan was made for other racks, re-planned for {current}.";

    public const string PlanUnchangedText = "Plan unchanged";

    public const string ReplanToolTipText = "Re-plan: lay out the cargo on board anew – loaded cargo stays where it lies; ticks, crate sizes and fill order stay. You restack the ship.";

    public const string NothingToReplanText = "Re-plan: no cargo on board";

    /// <summary>Re-plan with loaded cargo kept the layout the player let grow: laid in anew, more would wait (K6.4, E2).</summary>
    public const string ReplanNoBetterText = "Re-plan found no better layout";

    /// <summary>
    /// What fell into the room a delivery or a removed mission left (K6.4): "2 loaded crates settled", "· 1 planned crate
    /// moved down"; null if nothing fell.
    /// </summary>
    public static string? SettledText((int Loaded, int Planned) settled)
    {
        string[] parts =
        [
            .. settled.Loaded > 0 ? [$"{settled.Loaded} loaded {(settled.Loaded == 1 ? "crate" : "crates")} settled"] : (string[])[],
            .. settled.Planned > 0 ? [$"{settled.Planned} planned {(settled.Planned == 1 ? "crate" : "crates")} moved down"] : (string[])[],
        ];
        return parts.Length == 0 ? null : string.Join(" · ", parts);
    }

    /// <summary>Loaded is this ship's state (K6.4): on other racks the crates are planned again.</summary>
    public static string LoadedClearedText(int crates, string ship) =>
        $"{crates} {(crates == 1 ? "crate was" : "crates were")} marked loaded – cleared for {ship}";

    /// <summary>Why the header's ↶ and ↷ went away (K2.4): a ship change empties the history.</summary>
    public const string HistoryClearedByShipChangeText = "Undo history cleared by ship change";

    /// <summary>What Discard plan did (K2.3): a notice, no question (D66).</summary>
    public const string DiscardedText = "Cargo discarded – scan your contracts to plan them again.";

    /// <summary>What the overlay asks before every re-plan (D66): no way past it, button or hotkey.</summary>
    public const string ReplanConfirmText =
        "Re-plan? The cargo on board is laid out anew: crates change racks and cells, you restack the ship, and manual moves are lost. Loaded cargo stays where it lies; ticks and crate sizes stay.";

    /// <summary>
    /// Asks the player before a re-plan and says whether to go on; the overlay window shows a message box. The view model
    /// stays WPF-free, and without a window the answer is no: a re-plan never runs unconfirmed.
    /// </summary>
    public Func<string, bool> ConfirmReplan { get; set; } = _ => false;

    /// <summary>
    /// What the player's Re-plan did (D66), instead of asking first: how many crates on board moved, or that nothing did;
    /// then the missions that still wait.
    /// </summary>
    public static string ReplanText(bool changed, int moved, IReadOnlyList<string> waiting)
    {
        var text = changed ? $"Plan rebuilt – {moved} {(moved == 1 ? "crate" : "crates")} moved" : PlanUnchangedText;
        return waiting.Count switch
        {
            0 => text,
            1 => $"{text} – {waiting[0]} still doesn't fit",
            _ => $"{text} – {string.Join(", ", waiting)} still don't fit",
        };
    }

    public const string StopsMergedPrefix = "Stops merged: ";

    /// <summary>The notice for stops renamed to another name of their place (B1); null if none was.</summary>
    public static string? StopsMergedText(IReadOnlyList<(string From, string To)> merged) =>
        merged.Count == 0 ? null : StopsMergedPrefix + string.Join(", ", merged.Select(m => $"{m.From} → {m.To}"));

    /// <summary>What the overlay asks before a ship change with a plan (D59).</summary>
    public static string ReplanQuestionText(string ship) =>
        $"Re-plan for {ship}? Crate positions change and manual moves are lost; split crates keep their sizes.";

    /// <summary>A delivery is a legend line, a mission's cargo for one destination (D69); each keeps its tick (K2.2).</summary>
    public static string TicksStayText(int deliveries) =>
        $"{deliveries} {(deliveries == 1 ? "delivery" : "deliveries")} already ticked – ticks stay.";

    /// <summary>One line for what went wrong with the outlines (D62): the first problem and how many more; null if none.</summary>
    public static string? OutlinesNoticeText(IReadOnlyList<string> problems) => problems.Count switch
    {
        0 => null,
        1 => $"Ship outlines: {problems[0]} – ships without one show the bow wedge.",
        _ => $"Ship outlines: {problems[0]} (+{problems.Count - 1} more) – ships without one show the bow wedge.",
    };

    /// <summary>The notice line for ship files skipped as second files of a loaded ship (B21, D137), like the outlines'.</summary>
    public static string? ShipDuplicatesNoticeText(IReadOnlyList<ShipDuplicate> duplicates) => duplicates.Count switch
    {
        0 => null,
        1 => duplicates[0].Message,
        _ => $"{duplicates[0].Message} (+{duplicates.Count - 1} more)",
    };

    /// <summary>The notice line when a hologram can't be shown (D63); one per run, from <see cref="HoloLoader"/>.</summary>
    public static string HoloNoticeText(string reason) => $"Ship hologram not available: {reason} – showing the outline";

    /// <summary>The notice line after a hologram tag change (D95), with the reason if the old cache stays.</summary>
    public static string HoloUpdateNoticeText(string? problem) =>
        $"Ship holograms updated to match the new rack data – {problem ?? "each ship re-downloads when first shown"}";

    /// <summary>
    /// The outlines loaded at the start (D55), matched to a ship by its model key. Set once by the composition root;
    /// the scene built before it gets its marker here.
    /// </summary>
    public ShipOutlineCatalog Outlines
    {
        get;
        init
        {
            field = value;
            Scene = Marked(Scene);
        }
    } = ShipOutlineCatalog.Empty;

    /// <summary>What lies behind the racks (D62, D63), from the settings; a change redraws the ship view at once, plan and camera stay.</summary>
    public ShipOutlineMode OutlineMode
    {
        get;
        set
        {
            if (field == value)
            {
                return;
            }

            field = value;
            Scene = Marked(Scene);
            OnPropertyChanged(nameof(Scene));
            OnPropertyChanged(nameof(SelectionInfo));
            OnPropertyChanged(nameof(Holo));
        }
    }

    /// <summary>The hologram's opacity (D63), from the settings; bound by the ship view, so the slider applies live.</summary>
    public double HoloOpacity
    {
        get;
        set => SetProperty(ref field, value);
    } = AppearanceRules.DefaultHoloOpacity;

    /// <summary>The hologram's hull in the shaded and flat looks (D63), "#AARRGGBB" from the settings; bound by the ship view.</summary>
    public string HoloHullColor
    {
        get;
        set => SetProperty(ref field, value);
    } = AppearanceRules.DefaultHoloHullColor;

    /// <summary>The hologram's edges in the hidden-line look, like <see cref="HoloHullColor"/>.</summary>
    public string HoloEdgeColor
    {
        get;
        set => SetProperty(ref field, value);
    } = AppearanceRules.DefaultHoloEdgeColor;

    /// <summary>How far the ship view zooms in, in pixels per cell (D76), from the settings; bound by the view, so the slider applies live.</summary>
    public double MaxZoomPxPerCell
    {
        get;
        set => SetProperty(ref field, value);
    } = AppearanceRules.DefaultMaxZoom;

    // The last hologram the loader handed over; shown only while it fits (Holo).
    private PreparedHolo? _holo;

    /// <summary>
    /// The hologram the ship view draws in its scene (D63): the one <see cref="HoloLoader"/> handed over, while a hologram look is chosen
    /// and it belongs to <see cref="Ship"/>; null otherwise, so another ship or the outline hides it at once, before the
    /// loader answers. Not loaded here: the view model only shows.
    /// </summary>
    public PreparedHolo? Holo => OutlineMode.IsHologram() && _holo is { } holo && holo.ShipId == Ship.Id ? holo : null;

    /// <summary>
    /// From <see cref="HoloLoader"/>: the hologram for the current ship and look, or null for the outline. The scene is
    /// built anew only when the hologram's box changes, since a new scene empties the selection (D25): another look of the
    /// same ship only redraws the hologram.
    /// </summary>
    public void ShowHolo(PreparedHolo? holo)
    {
        if (ReferenceEquals(holo, _holo))
        {
            return;
        }

        var before = Holo?.Placement;
        _holo = holo;
        if (!Equals(before, Holo?.Placement))
        {
            Scene = Marked(Scene);
            OnPropertyChanged(nameof(Scene));
            OnPropertyChanged(nameof(SelectionInfo));
        }

        OnPropertyChanged(nameof(Holo));
    }

    /// <summary>The ship the plan, the ship view and the header are for; changed only by <see cref="ChangeShip"/>.</summary>
    public Ship Ship { get; private set; } = ship;

    public ShipCatalog Ships { get; } = ships ?? new ShipCatalog([ship], []);

    private IReadOnlyList<string> _recentShips = [];

    private IReadOnlyList<ShipChoice>? _shipSelection;

    /// <summary>
    /// The ships chosen last, latest first, the current one included (T7.2c): from settings.json at the start, then kept
    /// by <see cref="ChangeShip"/>, which updates them before it tells <see cref="Ship"/>, so the settings get both at once.
    /// </summary>
    public IReadOnlyList<string> RecentShips
    {
        get => _recentShips;
        init => _recentShips = value;
    }

    private IReadOnlyDictionary<string, ShipCamera> _cameras = new Dictionary<string, ShipCamera>();

    /// <summary>
    /// The view per ship as the player left it (K1.2, D76): from settings.json at the start, then kept by <see cref="Camera"/>,
    /// for the recent ships and the current one only. Not a step (K2.4): undo never turns the camera.
    /// </summary>
    public IReadOnlyDictionary<string, ShipCamera> Cameras
    {
        get => _cameras;
        init => _cameras = value;
    }

    /// <summary>
    /// The ship view's camera on <see cref="Ship"/>, two-way with the view; null = the ship's default camera, fitted (the
    /// reset). Changes with the ship; a change tells <see cref="Cameras"/> too, so the settings can save it.
    /// </summary>
    public ShipCamera? Camera
    {
        get => _cameras.GetValueOrDefault(Ship.Id);
        set
        {
            if (Equals(value, Camera))
            {
                return;
            }

            // Written on every frame of a drag: only the ships Recent knows, so the file stays small (T7.2c: 4 ids).
            var kept = _cameras.Where(c => c.Key != Ship.Id && _recentShips.Contains(c.Key));
            _cameras = value is null ? kept.ToDictionary() : kept.Append(new(Ship.Id, value)).ToDictionary();
            OnPropertyChanged();
            OnPropertyChanged(nameof(Cameras));
        }
    }

    /// <summary>
    /// The header's reset next to the gear and the resetView hotkey (K1.3), like a double-click next to the cargo: the
    /// ship's default camera, fitted, also at the next start. Always on, also while locked: the hotkey works in the game.
    /// </summary>
    [RelayCommand]
    private void ResetView() => Camera = null;

    /// <summary>
    /// The header's ship selection (T7.2b): the recent ships on top (T7.2c), then the catalog grouped by manufacturer,
    /// ships that didn't load last. Built anew by <see cref="ChangeShip"/>, since Recent changes with the ship.
    /// </summary>
    public IReadOnlyList<ShipChoice> ShipSelection => _shipSelection ??= ShipChoices.Of(Ships, RecentShips, Ship.Id);

    /// <summary>The entry of <see cref="Ship"/> in <see cref="ShipSelection"/>; follows <see cref="ChangeShip"/>.</summary>
    public ShipChoice CurrentShipChoice => ShipSelection.First(c => c.Id == Ship.Id);

    /// <summary>
    /// The plan with its missions: the one state every change goes through and <c>PlanSaver</c> saves (D18, T5.4). Set by
    /// <see cref="ShowPlan"/>, ticks, moves, split and merge, a scan and removing a mission. Written by hand like <see cref="Selection"/>: the scene is built before PropertyChanged, so
    /// bindings read the new one. A new plan builds a new scene, which empties the selection (D25): buttons and tool tips
    /// follow.
    /// </summary>
    public SavedPlan? Saved
    {
        get;
        private set
        {
            // The equality SetProperty used: no caller sets an equal plan to rebuild the scene (D82, checked at the approval).
            if (EqualityComparer<SavedPlan?>.Default.Equals(field, value))
            {
                return;
            }

            // Scene first, then the plan (D82): a scene that fails to build leaves plan and scene as they were, and the
            // plan saver never sees a plan whose scene isn't there.
            var scene = Marked(value is null ? EmptyScene(Ship) : ShipViewBuilder.Build(value, Ship, LoadPlanner.Validate(value.Plan, Ship), PlaceShort));
            field = value;
            Scene = scene;
            OnPropertyChanged(nameof(Saved));
            SetNotice(NoticeSource.CrateCap, value is { CratesCapped: true } ? value.CrateCap.Notice : null);
            SetNotice(NoticeSource.Sections, value?.Plan.Warnings.Where(SectionNotes.IsNote).Select(w => w.Message).ToArray() is { Length: > 0 } notes ? string.Join(" · ", notes) : null);
            OnPropertyChanged(nameof(Plan));
            OnPropertyChanged(nameof(Missions));
            OnPropertyChanged(nameof(Scene));
            OnPropertyChanged(nameof(SelectionInfo));
            OnPropertyChanged(nameof(HasPlan));
            OnPropertyChanged(nameof(SplitToolTip));
            OnPropertyChanged(nameof(MergeToolTip));
            OnPropertyChanged(nameof(ReplanToolTip));
            SplitCommand.NotifyCanExecuteChanged();
            MergeCommand.NotifyCanExecuteChanged();
            ReplanCommand.NotifyCanExecuteChanged();
            DiscardPlanCommand.NotifyCanExecuteChanged();

            // What the route's placeholders show as filled is read from the plan (T13.6, D125).
            ActiveRoute?.Show(value, Ship);
        }
    }

    /// <summary>The crates of <see cref="Saved"/>; null without a plan.</summary>
    public LoadPlan? Plan => Saved?.Plan;

    /// <summary>
    /// The crates picked by right click in the ship view (D25), bound two-way: the view picks, split and merge select
    /// the crates they made (D27). Written by hand, not generated: a partial property can't take the initial value.
    /// </summary>
    public CrateSelection Selection
    {
        get;
        set
        {
            if (SetProperty(ref field, value))
            {
                OnPropertyChanged(nameof(SplitToolTip));
                OnPropertyChanged(nameof(MergeToolTip));
                OnPropertyChanged(nameof(SelectionInfo));
                SplitCommand.NotifyCanExecuteChanged();
                MergeCommand.NotifyCanExecuteChanged();
            }
        }
    } = CrateSelection.Empty;

    /// <summary>
    /// The info line above the ship view (T7.4d): pickup, commodity and destination of the one selected crate; null for
    /// none or several, and with every new scene, which empties the selection (D25).
    /// </summary>
    public string? SelectionInfo => SelectionFocus.InfoLine(Saved, Selection.In(Scene));

    /// <summary>The split button's tool tip: what it does, or why it can't (D25: the reason Core would refuse with).</summary>
    public string SplitToolTip => SplitProblem() ?? SplitText;

    /// <summary>The merge button's tool tip, like <see cref="SplitToolTip"/>.</summary>
    public string MergeToolTip => MergeProblem() ?? MergeText;

    /// <summary>The header's Re-plan button's tool tip (D66), like <see cref="SplitToolTip"/>: what it does, or why it can't.</summary>
    public string ReplanToolTip => CanReplan() ? ReplanToolTipText : NothingToReplanText;

    /// <summary>
    /// The player's lock: --locked sets the start value, the lock window switches it via <see cref="ToggleLockCommand"/>.
    /// </summary>
    // Source: https://learn.microsoft.com/dotnet/communitytoolkit/mvvm/generators/observableproperty#notifying-dependent-properties
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsLocked))]
    public partial bool IsManuallyLocked { get; set; }

    /// <summary>Set by the cursor state monitor while Star Citizen has the mouse (T3.3).</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsLocked))]
    [NotifyPropertyChangedFor(nameof(AreToolWindowsHidden))]
    public partial bool IsAutoLocked { get; set; }

    /// <summary>
    /// VR edit (K15, D132), switched by the editVr key: in VR the auto-lock gives way while the cursor is over the overlay.
    /// Leaving the overlay only pauses it (B), so a key shared with the mobiGlas stays in step; the key, a lost connection,
    /// VR off and a hidden overlay end it.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsLocked))]
    public partial bool IsVrEditing { get; private set; }

    /// <summary>Set by the cursor state monitor: the cursor is inside the overlay's window (K15, D132).</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsLocked))]
    public partial bool IsCursorOverOverlay { get; set; }

    /// <summary>Set by the cursor state monitor: Star Citizen clips the cursor to a rectangle that misses the overlay (K15 0b).</summary>
    [ObservableProperty]
    public partial bool IsOverlayOutOfReach { get; set; }

    /// <summary>
    /// The session's last report said connected (D131); unlike <see cref="IsVrOn"/>, the wish, this is SteamVR being there.
    /// VR edit needs it.
    /// </summary>
    public bool IsVrConnected { get; private set; }

    // The editVr key ran without a connection; its notice stands until VR connects or the key works (A13).
    private bool _vrEditRefused;

    /// <summary>
    /// true = click-through: mouse input goes to the window below. Default false, see D11.
    /// The manual lock forces locked but doesn't lift the auto-lock: unlocked by hand still locks
    /// while flying, or the next tractor-beam click would be lost. VR edit lifts the auto-lock only with the cursor
    /// over the overlay (K15, D132); the manual lock still wins.
    /// </summary>
    public bool IsLocked => IsManuallyLocked || (IsAutoLocked && !(IsVrEditing && IsCursorOverOverlay));

    /// <summary>
    /// The update line below the notices (T11.2, D109): set once at the start; its state says whether it shows. An element
    /// of its own, not a notice: it has controls and a state machine, and the notices stay plain text.
    /// </summary>
    [ObservableProperty]
    public partial UpdateViewModel? Update { get; set; }

    /// <summary>The ship data line (T12.3, D112) below the update line: the same element with its own words and versions.</summary>
    [ObservableProperty]
    public partial UpdateViewModel? ShipData { get; set; }

    partial void OnUpdateChanged(UpdateViewModel? value) => FollowLock();

    partial void OnShipDataChanged(UpdateViewModel? value) => FollowLock();

    partial void OnIsManuallyLockedChanged(bool value) => FollowLock();

    partial void OnIsAutoLockedChanged(bool value) => FollowLock();

    partial void OnIsVrEditingChanged(bool value)
    {
        FollowLock();
        ShowVrEditNotice();
    }

    partial void OnIsCursorOverOverlayChanged(bool value) => FollowLock();

    partial void OnIsOverlayOutOfReachChanged(bool value) => ShowVrEditNotice();

    partial void OnIsVrOnChanged(bool value)
    {
        if (!value)
        {
            // A new session reports again; until then there is no SteamVR to edit in.
            IsVrConnected = false;
            IsVrEditing = false;
        }
    }

    partial void OnIsOverlayHiddenChanged(bool value)
    {
        if (value)
        {
            IsVrEditing = false;
        }
    }

    /// <summary>
    /// VR edit went on by the key (K15, D132): the app puts the cursor in the overlay's middle. In VR the desktop cursor has
    /// nothing to do with the view, and hidden by the game it can't be found (gate 3 Dec 2026). Not on an end or a refusal.
    /// </summary>
    public event Action? VrEditStarted;

    /// <summary>Run by the editVr hotkey (K15, D132). Without a VR connection it only says why (A13: the one writer).</summary>
    [RelayCommand]
    private void ToggleVrEdit()
    {
        if (!IsVrEditing && !IsVrConnected)
        {
            _vrEditRefused = true;
            ShowVrEditNotice();
            return;
        }

        _vrEditRefused = false;
        IsVrEditing = !IsVrEditing;
        ShowVrEditNotice();
        if (IsVrEditing)
        {
            VrEditStarted?.Invoke();
        }
    }

    /// <summary>
    /// Esc with the game in front (K15, D132, gate 2): it closes the mobiGlas like F1, so VR edit ends with it and a key
    /// shared with the mobiGlas stays in step. Only ends: no warp, no notice; off already, nothing changes.
    /// </summary>
    public void EndVrEdit() => IsVrEditing = false;

    /// <summary>The one writer of <see cref="NoticeSource.VrEdit"/> (A13).</summary>
    private void ShowVrEditNotice() => SetNotice(
        NoticeSource.VrEdit,
        _vrEditRefused ? VrEditNeedsVrText : IsVrEditing && IsOverlayOutOfReach ? VrEditOutOfReachText : null);

    /// <summary>U2: locked, the update lines keep their text and hide their controls, like the header's buttons.</summary>
    private void FollowLock()
    {
        foreach (var line in (UpdateViewModel?[])[Update, ShipData])
        {
            if (line is not null)
            {
                line.IsLocked = IsLocked;
            }
        }
    }

    private readonly Dictionary<NoticeSource, string> _notices = [];

    /// <summary>Problems the player should know about, one line per source in <see cref="NoticeSource"/> order; empty hides them.</summary>
    public IReadOnlyList<string> Notices { get; private set; } = [];

    /// <summary>
    /// Sets or clears (null) the line of one source and leaves the others alone: a successful settings save must not
    /// clear a hotkey problem, which stays until the next start (D18).
    /// </summary>
    public void SetNotice(NoticeSource source, string? text)
    {
        if (_notices.GetValueOrDefault(source) == text)
        {
            return;
        }

        if (text is null)
        {
            _notices.Remove(source);
        }
        else
        {
            _notices[source] = text;
        }

        Notices = [.. Enum.GetValues<NoticeSource>().Where(_notices.ContainsKey).Select(s => _notices[s])];
        OnPropertyChanged(nameof(Notices));
    }

    /// <summary>The missions of <see cref="Saved"/>, as entered or captured (D23, D42); empty without a plan.</summary>
    public IReadOnlyList<Mission> Missions => Saved?.Missions ?? [];

    /// <summary>
    /// The last scan number given (D102), beside the plan and outside its undo steps, so an undo never gives a number
    /// twice; saved with the plan. Discard plan starts it again; the next number goes above the plan's highest too
    /// (<see cref="SavedPlan.HighestScanNo"/>), so a discard undone continues above its scans.
    /// </summary>
    public int LastScanNo { get; set; }

    // Undo and redo of the player's steps (K2.4); not saved, so a restart starts without.
    private readonly PlanHistory _history = new();

    /// <summary>
    /// Shows a plan made in the editor or loaded. A plan for another ship (plan.json) is planned anew
    /// for this one and says so (D59), and so is one whose crate mixes were split for other racks (D70): every other way
    /// into <see cref="Saved"/> goes through Core with <see cref="Ship"/>, so the ship view never gets a plan of another ship.
    /// </summary>
    public void ShowPlan(SavedPlan saved)
    {
        var loaded = saved.Plan.Crates.Count(c => c.Loaded);
        if (saved.Plan.ShipId != Ship.Id)
        {
            SetNotice(NoticeSource.Replan, WithLoadedCleared(ReplannedText(Ships.Find(saved.Plan.ShipId)?.Name ?? saved.Plan.ShipId, Ship.Name), loaded));
            saved = LoadPlanner.Replan(saved, Ship);
        }
        else if (saved.CrateCap != CrateCap.Of(Ship))
        {
            SetNotice(NoticeSource.Replan, WithLoadedCleared(RacksReplannedText(Ship.Name), loaded));
            saved = LoadPlanner.Replan(saved, Ship);
        }
        else
        {
            SetNotice(NoticeSource.Replan, null);
        }

        // A plan from before B1 may hold two names of one place; the editor's plans never do.
        var unified = DestinationNames.Unify(saved, Ship, []);
        SetNotice(NoticeSource.Stops, StopsMergedText(unified.Merged));
        Step(unified.Saved);
        SetNotice(NoticeSource.Move, null);
    }

    private string WithLoadedCleared(string text, int loaded) => loaded == 0 ? text : $"{text} {LoadedClearedText(loaded, Ship.Name)}.";

    /// <summary>
    /// The question before <see cref="ChangeShip"/> (D59), for the overlay's dialog; null = change at once (no mission in
    /// the plan, or the same ship). Counts the ticked deliveries, which keep their ticks (K2.2).
    /// </summary>
    public string? ShipChangeQuestion(Ship ship)
    {
        if (Missions.Count == 0 || ship.Id == Ship.Id)
        {
            return null;
        }

        // Every ticked line keeps its tick on the other ship (K2.2), a stop with two ticked lines too.
        var ticked = Scene.Legend.Count(l => l.Delivered);
        return ticked == 0
            ? ReplanQuestionText(ship.Name)
            : ReplanQuestionText(ship.Name) + Environment.NewLine + TicksStayText(ticked);
    }

    /// <summary>
    /// Puts the overlay on another ship (D59): the plan is planned anew for it (<see cref="LoadPlanner.Replan"/>), the
    /// missions and ticks (off the ship, K2.2) stay. Without a plan only the ship view changes. Clears the start's ship and replan notices: the player chose.
    /// </summary>
    public void ChangeShip(Ship ship)
    {
        if (ship.Id == Ship.Id)
        {
            return;
        }

        // Planned before the switch: the scene is built once, for the new ship with its plan.
        var replanned = Saved is { } saved ? LoadPlanner.Replan(saved, ship) : null;
        var loaded = Plan?.Crates.Count(c => c.Loaded) ?? 0;
        _recentShips = ShipChoices.Remember(_recentShips, Ship.Id, ship.Id);
        _shipSelection = null;
        Ship = ship;
        Routes?.ShowShip(ship);
        ActiveRoute?.Show(Saved, ship);

        // Before the scene: the view takes the new ship's camera, or its default camera fitted (D61, K1.2).
        OnPropertyChanged(nameof(Camera));
        SetNotice(NoticeSource.Ship, loaded == 0 ? null : LoadedClearedText(loaded, ship.Name));
        SetNotice(NoticeSource.Replan, null);

        // The snapshots are the old ship's layouts (K2.4, Martin): going back would have to turn the ship back too.
        if (ClearHistory())
        {
            SetNotice(NoticeSource.Move, HistoryClearedByShipChangeText);
        }
        if (replanned is null)
        {
            Scene = Marked(EmptyScene(ship));
            OnPropertyChanged(nameof(Scene));
            OnPropertyChanged(nameof(SelectionInfo));
        }
        else
        {
            Saved = replanned;
        }

        OnPropertyChanged(nameof(Ship));
        OnPropertyChanged(nameof(ShipSelection));
        OnPropertyChanged(nameof(CurrentShipChoice));
        OnPropertyChanged(nameof(Holo));
    }

    /// <summary>
    /// A scanned contract into the plan (T10.2b2, D103): one undo step, also the first into no plan; nothing for a text still
    /// typing in or without a delivery, nor for an offer while a route runs (K17, D133). One name per place first (B1), as for a capture; Core matches the key
    /// (<see cref="ScanSync"/>). The next number goes above every number given and every scan in the plan (D102). The
    /// notice comes from <see cref="ShowScanReport"/> (T10.3).
    /// </summary>
    public ScanReport ApplyScan(ScannedContract scanned)
    {
        if (scanned.InHardDoubt)
        {
            return new(ScanReportKind.Incomplete);
        }

        if (scanned.Stops.Count == 0)
        {
            return new(ScanReportKind.NoContract);
        }

        // U1, U3 (T13.1, D118): an offer scanned for the Routes tab is an observation only; no step, no number, no save.
        // A hidden Plan tab keeps nothing out (K13), whatever routes.tab says.
        if (IsPlanTabActive && scanned.View == ContractView.Offer)
        {
            return scanned.ToObservation(DateTime.UtcNow) is { } observed
                ? new(ScanReportKind.Observed, Observed: observed.Key, Fit: Routes?.FitOf(observed), Route: ActiveRoute?.See(scanned))
                : new(ScanReportKind.NotObserved, Reason: scanned.NotObservedReason);
        }

        // K17 (D133): while a plan runs only an accepted contract goes into the cargo; an offer marks a placeholder of its
        // template seen, a view not told apart changes nothing. No step, no number. Without a plan every scan is as before.
        if (ActiveRoute is { HasRoute: true } active && scanned.View != ContractView.Accepted)
        {
            if (scanned.View != ContractView.Offer)
            {
                return new(ScanReportKind.ViewUnclear);
            }

            var seen = active.See(scanned);
            return scanned.ToObservation(DateTime.UtcNow) is { } offer
                ? new(ScanReportKind.PlanOffer, Observed: offer.Key, Route: seen)
                : new(ScanReportKind.PlanOffer, Reason: scanned.NotObservedReason, Route: seen);
        }

        var current = Saved ?? new SavedPlan([], new LoadPlan(Ship.Id, [], []), CrateCap.Of(Ship));
        var nextNo = Math.Max(LastScanNo, current.HighestScanNo) + 1;
        var unified = DestinationNames.Unify(current, Ship, [scanned.ToCapture(nextNo)]);
        var merge = ScanSync.Apply(unified.Saved, Ship, unified.Captures[0], nextNo);
        if (!ReferenceEquals(merge.Saved, current))
        {
            SetNotice(NoticeSource.Stops, StopsMergedText(unified.Merged));
            Step(merge.Saved, from: current);
        }

        if (merge.Change == ScanChange.Added)
        {
            LastScanNo = merge.ScanNo;
        }

        var kind = merge.Change switch
        {
            ScanChange.Added => ScanReportKind.Added,
            ScanChange.Updated => ScanReportKind.Updated,
            ScanChange.AlreadyInPlan => ScanReportKind.AlreadyInPlan,
            _ => ScanReportKind.Refused,
        };

        // T13.6 (D125): after the plan took it, the scan fills the route's placeholder; the note ends the notice.
        var route = ActiveRoute?.Fill(scanned, unified.Captures[0].Source.Scan, merge.Change, merge.Saved);
        return new(kind, merge.ScanNo, merge.QuantitiesChanged, merge.Cleared, merge.Refusal, Route: route);
    }

    /// <summary>
    /// "Routes" is the selected tab of the tab strip, labelled Plan (D118, D120; K1 of the T13.2 approval), also while
    /// locked (E2): an offer's scan stays out of the cargo (U1, U3). Starts from settings.json (<c>routes.tab</c>).
    /// The player's choice only: with the Plan tab hidden (K13) it stays as it was, and <see cref="IsPlanTabActive"/> decides.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsPlanTabActive))]
    public partial bool IsRoutesTabSelected { get; set; }

    /// <summary>
    /// The player wants the tab strip with the Plan tab (K13, <c>routes.showPlanTab</c>); false = the overlay as in v0.7.0.
    /// Set from settings.json at the start and by the settings window's switch.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsPlanTabShown), nameof(IsPlanTabActive))]
    public partial bool IsPlanTabWanted { get; set; } = true;

    /// <summary>The tab strip shows (K13): wanted, or a route runs (point 3), whose block and station bar need it.</summary>
    public bool IsPlanTabShown => IsPlanTabWanted || ActiveRoute?.HasRoute == true;

    /// <summary>
    /// The Plan tab is shown and selected (K13): its view takes the room of legend and ship view, the overlay takes the
    /// focus on a click, and an offer's scan stays out of the cargo.
    /// </summary>
    public bool IsPlanTabActive => IsPlanTabShown && IsRoutesTabSelected;

    /// <summary>The Plan tab went away with its route (K13, E1, H2 of the approval).</summary>
    public const string PlanTabHiddenText = "Plan tab hidden. Turn it on again in Settings › Plan tab.";

    partial void OnIsPlanTabWantedChanged(bool value)
    {
        if (value)
        {
            SetNotice(NoticeSource.PlanTab, null);
        }
    }

    /// <summary>
    /// The Plan tab's content (T13.2): the port matrix of the hauling data in use; null in tests without it. Its recipe is
    /// for the overlay's ship, from the start and after every change (T13.3b).
    /// </summary>
    public RoutesViewModel? Routes
    {
        get;
        init
        {
            field = value;
            value?.ShowShip(Ship);
            if (value is not null)
            {
                value.StartRequested += (_, start) => StartPlan(start);

                // The map draws the active route (T13.7); whichever of the two is set first.
                value.ShowRoute(ActiveRoute?.Route, ActiveRoute?.ExtraWays);
            }
        }
    }

    /// <summary>
    /// "Start plan" (T13.6, U9): the route of the chosen loop with a placeholder per role; then the Cargo tab, since the
    /// player goes to the terminal. A route already started is replaced only when the player says yes; the cargo stays.
    /// </summary>
    public void StartPlan(PlanStart start)
    {
        if (ActiveRoute?.Start(Route.From(start.Loop, start.Name, start.Edges, DateTime.UtcNow)) == true)
        {
            IsRoutesTabSelected = false;
        }
    }

    /// <summary>
    /// The route in the Cargo tab (T13.6, D125): the block "Plan" above the legend; an accepted scan fills its
    /// placeholders. Null in tests without it. It reads what is filled from <see cref="Saved"/>, from the start and after
    /// every change.
    /// </summary>
    public ActiveRouteViewModel? ActiveRoute
    {
        get;
        init
        {
            field = value;
            value?.Show(Saved, Ship);
            if (value is not null)
            {
                // 6b: what the round paid in what time, in the line of the last action's result (a scan, a move).
                value.Finished += (_, run) => SetNotice(NoticeSource.Move, ActiveRouteViewModel.FinishedText(run));

                // The map draws the route (T13.7): from the start and after every change (start, end, a station on), its
                // extras with every change of the plan (gate finding 7a/7b).
                Routes?.ShowRoute(value.Route, value.ExtraWays);
                value.PropertyChanged += (_, e) =>
                {
                    if (e.PropertyName is nameof(ActiveRouteViewModel.Route) or nameof(ActiveRouteViewModel.ExtraWays))
                    {
                        Routes?.ShowRoute(value.Route, value.ExtraWays);
                    }

                    // K13: a route keeps the Plan tab shown; as it ends with the switch off, the tab goes and says so (E1).
                    if (e.PropertyName == nameof(ActiveRouteViewModel.HasRoute))
                    {
                        OnPropertyChanged(nameof(IsPlanTabShown));
                        OnPropertyChanged(nameof(IsPlanTabActive));
                        if (!value.HasRoute && !IsPlanTabWanted)
                        {
                            SetNotice(NoticeSource.PlanTab, PlanTabHiddenText);
                        }
                    }
                };
            }
        }
    }

    /// <summary>
    /// The short form of a place for the legend's header, "From Everus Harbor · to HUR-L5 · #1" (T13.6, Martin): the hauling
    /// data's positions; null in tests without them, then the place as written.
    /// </summary>
    public Func<string, string>? PlaceShort { get; init; }

    /// <summary>The tab "Cargo": the loading plan and the ship, as before T13.2.</summary>
    [RelayCommand]
    private void ShowCargo() => IsRoutesTabSelected = false;

    /// <summary>The tab "Plan" (the Routes tab, D120): the port matrix; offer scans go to routes.json only.</summary>
    [RelayCommand]
    private void ShowPlan() => IsRoutesTabSelected = true;

    /// <summary>A scan runs (T10.3): the editor's Scan button is off meanwhile. Set by the scan runner on the UI thread.</summary>
    [ObservableProperty]
    public partial bool IsScanning { get; set; }

    /// <summary>
    /// A scan's result in the last notice line, where a move or a re-plan says what it did (T10.3, Martin): the next step or
    /// an undo clears it. The scanner's own state (warming up, unavailable) keeps its line.
    /// </summary>
    public void ShowScanReport(ScanReport report)
    {
        var mission = report.ScanNo is { } no ? Missions.FirstOrDefault(m => m.Contract?.Scan.No == no) : null;
        if (ScanNotices.Text(report, mission) is { } text)
        {
            SetNotice(NoticeSource.Move, text);
        }
    }

    /// <summary>Takes a mission out with its crates (D42), from the editor's Delete mission; nothing else moves.</summary>
    public void RemoveMission(int missionId)
    {
        // Unreachable without a plan: the editor has no mission rows and the legend no lines then.
        var saved = Saved ?? throw new InvalidOperationException(NoPlanText);
        var removed = LoadPlanner.RemoveMission(saved, Ship, missionId);
        Step(removed);
        SetNotice(NoticeSource.Move, SettledText(LoadPlanner.SettledCrates(saved.Plan, removed.Plan)));
    }

    /// <summary>
    /// Lays out the cargo on board anew, as a fresh plan of the same missions would (D66): the header's and the editor's
    /// Re-plan button and the replan hotkey. Ticks, crate sizes and fill order stay, waiting missions get placed where
    /// they fit. Only after the player said yes (<see cref="ConfirmReplan"/>); then the notice line says what happened. If
    /// nothing moved and nothing came in, the plan stays as it is (no new scene, the selection stays). Synchronous: the
    /// measured cases take a few milliseconds (B4).
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanReplan))]
    private void Replan()
    {
        var saved = Saved ?? throw new InvalidOperationException(NoPlanText);
        if (!ConfirmReplan(ReplanConfirmText))
        {
            return;
        }

        var replanned = LoadPlanner.Replan(saved, Ship);
        if (ReferenceEquals(replanned, saved) && saved.Plan.Crates.Any(c => c.Loaded))
        {
            SetNotice(NoticeSource.Replan, null);
            SetNotice(NoticeSource.Move, ReplanNoBetterText);
            return;
        }

        var moved = LoadPlanner.MovedCrates(saved.Plan, replanned.Plan);
        var changed = moved > 0 || replanned.Missions.Count(m => m.Unplaced) < saved.Missions.Count(m => m.Unplaced);
        if (changed)
        {
            Step(replanned);
        }

        SetNotice(NoticeSource.Replan, null);
        SetNotice(NoticeSource.Move, ReplanText(changed, moved, [.. replanned.Missions.Where(m => m.Unplaced).Select(MissionText.Name)]));
    }

    private bool CanReplan() => Plan?.Crates.Any(c => !c.Delivered) == true;

    /// <summary>
    /// Empties the plan (K2.3, Martin's variant a): the editor's Discard plan button and the discardPlan hotkey. Ticks go
    /// with the plan, fill order and ship stay; the scan numbers start again. A notice, no question (D66).
    /// </summary>
    [RelayCommand(CanExecute = nameof(HasPlan))]
    private void DiscardPlan()
    {
        var saved = Saved ?? throw new InvalidOperationException(NoPlanText);
        LastScanNo = 0;
        Step(LoadPlanner.Discard(saved, Ship));
        SetNotice(NoticeSource.Replan, null);
        SetNotice(NoticeSource.Move, DiscardedText);
    }

    /// <summary>Ticking the line of a mission that didn't fit drops it (D41): abandoned, out of the plan.</summary>
    [RelayCommand]
    private void DropMission(int missionId) => RemoveMission(missionId);

    /// <summary>Both windows hide while true. Hiding resets nothing: position, zoom, orbit and lock stay as they are.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(AreToolWindowsHidden))]
    public partial bool IsOverlayHidden { get; set; }

    /// <summary>
    /// Editor and settings window hide with the overlay, and while Star Citizen has the mouse: owned by the topmost overlay
    /// they are topmost too and would catch the tractor-beam click (D11, D19). Not with the manual lock: that is the
    /// player's choice with a free cursor.
    /// </summary>
    public bool AreToolWindowsHidden => IsOverlayHidden || IsAutoLocked;

    /// <summary>
    /// false hides the legend's stop lines; warnings and notices stay (D33). Bound by the window, so the settings
    /// window (T4.2) can switch it live. By hand, not generated: a partial property can't take the initial value.
    /// </summary>
    public bool IsLegendVisible
    {
        get;
        set => SetProperty(ref field, value);
    } = true;

    /// <summary>Where the legend stands (D33); bound like <see cref="IsLegendVisible"/>.</summary>
    public LegendPosition LegendPosition
    {
        get;
        set => SetProperty(ref field, value);
    } = LegendPosition.Default;

    /// <summary>The stop lines' share of the overlay's height before they scroll (K7); bound like <see cref="IsLegendVisible"/>.</summary>
    public double LegendMaxHeightShare
    {
        get;
        set => SetProperty(ref field, value);
    } = AppearanceRules.DefaultLegendMaxHeightShare;

    /// <summary>
    /// The stop colours (K4.2), from the settings; bound by the ship view and the legend's swatches and notice. Not part of
    /// <see cref="Scene"/>: a new scene empties the selection (D25), a new palette only repaints.
    /// </summary>
    public StopPalette StopPalette
    {
        get;
        set => SetProperty(ref field, value);
    } = StopPalettes.OkabeIto;

    // Generates ToggleLockCommand (IRelayCommand), bound by the lock window's button and run by the toggleLock hotkey.
    // Source: https://learn.microsoft.com/dotnet/communitytoolkit/mvvm/generators/relaycommand
    [RelayCommand]
    private void ToggleLock() => IsManuallyLocked = !IsManuallyLocked;

    /// <summary>
    /// The wish for the VR mode (T14.1, D131): the app turns the OpenVR session on and off with it, and sets it back when
    /// the session ends (SteamVR closed or missing, <see cref="ApplyVrReport"/>). Off by default (invariant 3); on at the
    /// start with vr.enabled (T14.3b).
    /// </summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(RecenterVrCommand))]
    [NotifyCanExecuteChangedFor(nameof(BeginPlaceVrCommand))]
    public partial bool IsVrOn { get; set; }

    /// <summary>
    /// Whether this Windows runs the VR mode (T14.7a: Windows 11 and up, <see cref="VrSupport"/>). Without it the toggle
    /// can't run, so neither the hotkey nor vr.enabled turns VR on; the settings window says why (E1 of the approval).
    /// </summary>
    public bool IsVrAvailable { get; init; } = VrSupport.IsAvailable;

    /// <summary>The player turned VR on or off (T14.3b): the app keeps the choice as vr.enabled. Not for a session that ended by itself.</summary>
    public event Action<bool>? VrToggled;

    /// <summary>The player's recenter and place mode (T14.3b, K1): the app hands them to the mirror.</summary>
    public event Action<VrGesture>? VrGestured;

    /// <summary>Run by the toggleVr hotkey (T14.3b) and the settings window's VR switch (T14.4); from Windows 11 only.</summary>
    [RelayCommand(CanExecute = nameof(IsVrAvailable))]
    private void ToggleVr()
    {
        if (!IsVrAvailable)
        {
            // Execute doesn't ask CanExecute; the hotkey service does, the settings window's switch is hidden.
            return;
        }

        IsVrOn = !IsVrOn;
        VrToggled?.Invoke(IsVrOn);
    }

    /// <summary>Run by the recenterVr hotkey: the overlay relative to the head's yaw of now (T14.3b). Only while VR is on.</summary>
    [RelayCommand(CanExecute = nameof(IsVrOn))]
    private void RecenterVr() => VrGestured?.Invoke(VrGesture.Recenter);

    /// <summary>
    /// The placeVr hotkey's press: the overlay follows the head while held (T14.3b, K1). Only while VR is on. The settings
    /// window's "Place in 3 s" runs it and the release too (T14.4).
    /// </summary>
    [RelayCommand(CanExecute = nameof(IsVrOn))]
    private void BeginPlaceVr() => VrGestured?.Invoke(VrGesture.BeginPlace);

    /// <summary>The placeVr hotkey's release: always, so a hold never stays open; the session drops it when not holding.</summary>
    [RelayCommand]
    private void EndPlaceVr() => VrGestured?.Invoke(VrGesture.EndPlace);

    /// <summary>
    /// The one writer of <see cref="NoticeSource.Vr"/> (A13, T14.3b): the session's line, and a session that ended by itself
    /// (SteamVR closed or missing) turns the wish off, so the next toggle turns it on again. No <see cref="VrToggled"/>:
    /// that was no choice of the player's, vr.enabled stays.
    /// </summary>
    internal void ApplyVrReport(VrReport report)
    {
        SetNotice(NoticeSource.Vr, report.Notice);
        IsVrConnected = report.Connected;
        if (report.Connected)
        {
            _vrEditRefused = false;
            ShowVrEditNotice();
        }
        else
        {
            IsVrOn = false;
            IsVrEditing = false;
        }
    }

    /// <summary>Run by the toggleOverlay hotkey: with a hidden cursor nobody can click the overlay away (D17).</summary>
    [RelayCommand]
    private void ToggleOverlay() => IsOverlayHidden = !IsOverlayHidden;

    /// <summary>
    /// A check box in the legend (B6, D69): selects a line's or a mission header's crates on board, or takes them out
    /// once all are selected; the rest of the selection stays. The same selection as a right click in the view (D25), so
    /// the same drag moves it.
    /// </summary>
    [RelayCommand]
    private void ToggleCrates(IReadOnlyList<Crate>? crates)
    {
        if (crates is { Count: > 0 })
        {
            Selection = SelectionFocus.Toggled(Selection, Scene, crates);
        }
    }

    /// <summary>
    /// Ticks a stop off, or back after a misclick: the whole stop, split parts and every mission included (D16); run by a
    /// click on a crate in the ship view, where the station is the unit of unloading at the elevator (D69), loaded or not
    /// (K6.4). Back, it is planned again, laid in elsewhere where its cells were taken; refused only without room, the
    /// reason on the notice line. A step (K6.4). A method parameter makes the generator write an
    /// <c>IRelayCommand&lt;string&gt;</c>; the view passes the destination.
    /// </summary>
    // Source: https://learn.microsoft.com/dotnet/communitytoolkit/mvvm/generators/relaycommand#command-parameters
    [RelayCommand]
    private void ToggleDelivered(string destination)
    {
        // Unreachable without a plan: the view has no cargo then.
        var plan = Plan ?? throw new InvalidOperationException(NoPlanText);
        var delivered = plan.PlacementsForStop(destination).All(p => p.Delivered);
        Tick(() => LoadPlanner.SetDelivered(plan, Ship, destination, !delivered));
    }

    /// <summary>
    /// A legend line clicked: one mission's crates for one destination (B6, D69) go planned → loaded → delivered → planned
    /// (K6.4, D79). Loaded is set here only: the crates are on board in the game. Back to planned like
    /// <see cref="ToggleDelivered"/>. A step.
    /// </summary>
    [RelayCommand]
    private void ToggleLine(LegendEntry line)
    {
        // Unreachable without a plan: the legend has no lines then.
        var plan = Plan ?? throw new InvalidOperationException(NoPlanText);
        Tick(() => line.Delivered ? LoadPlanner.SetDelivered(plan, Ship, line.Destination, line.Mission, false)
            : line.Loaded ? LoadPlanner.SetDelivered(plan, Ship, line.Destination, line.Mission, true)
            : LoadPlanner.SetLoaded(plan, Ship, line.Destination, line.Mission, true));
    }

    /// <summary>A change of state (K6.4): a step of the undo; what fell into the room left says so.</summary>
    private void Tick(Func<LoadPlan> tick)
    {
        var before = Plan ?? throw new InvalidOperationException(NoPlanText);
        try
        {
            var after = tick();
            Step(WithCrates(after));
            SetNotice(NoticeSource.Move, SettledText(LoadPlanner.SettledCrates(before, after)));
        }
        catch (PlanException ex)
        {
            SetNotice(NoticeSource.Move, TickRefusedPrefix + ex.Message);
        }
    }

    /// <summary>
    /// Puts crates on cells, run by a right drag in the ship view (D25). Core finds room where the cells don't hold them
    /// and derives the hints anew (D65); what moved besides the dragged crates goes to the notice line. Only if no rack
    /// takes them does the plan stay, with "Move refused: …" as the preview showed it. Saved like every change of
    /// <see cref="Plan"/>. One record as parameter: a generated command takes at most one.
    /// </summary>
    [RelayCommand]
    private void MoveCrates(Gesture.MoveCrates move) => Apply(plan => CrateDrop.Outcome(plan, Ship, move));

    /// <summary>
    /// Puts a legend line's or a mission header's crates into a rack, run by a right drag from the legend into the ship view
    /// (D25, B6); atomic like a selection, like <see cref="MoveCrates"/>.
    /// </summary>
    [RelayCommand]
    private void MoveLegend(Gesture.MoveLegend move) => Apply(plan => CrateDrop.LegendOutcome(plan, Ship, move));

    private void Apply(Func<LoadPlan, MoveOutcome> resolve)
    {
        // Unreachable without a plan: the view has no cargo and the legend no lines to drag then.
        var outcome = resolve(Plan ?? throw new InvalidOperationException(NoPlanText));
        if (outcome.Plan is not { } moved)
        {
            SetNotice(NoticeSource.Move, MoveRefusedPrefix + outcome.Refusal);
            return;
        }

        Step(WithCrates(moved));
        SetNotice(NoticeSource.Move, outcome.Notices.Count == 0 ? null : string.Join(" · ", outcome.Notices));
    }

    /// <summary>
    /// A player's action on the plan (K2.4): moves, legend drags and turns, split and merge, re-plan, the editor's Plan,
    /// deleting a mission, discard, and every change of a delivery's state (K6.4). Shown and saved like every change, and
    /// recorded so it can be undone; a new step drops what was undone. Syncs set <see cref="Saved"/> directly: they are no
    /// steps and carry over instead.
    /// </summary>
    private void Step(SavedPlan next) => Step(next, from: Saved);

    /// <param name="from">The plan the step leaves: <see cref="Saved"/>, or the empty plan a first scan starts from, so it
    /// can be undone too (T10.2b2).</param>
    private void Step(SavedPlan next, SavedPlan? from)
    {
        var before = from;
        Saved = next;
        if (before is not null && !ReferenceEquals(before, Saved))
        {
            _history.Record(before, Saved);
            HistoryChanged();
        }
    }

    /// <summary>The header's ↶ is shown while there is a step to undo.</summary>
    public bool CanUndo => _history.CanUndo;

    /// <summary>The header's ↷ is shown while there is an undone step to redo.</summary>
    public bool CanRedo => _history.CanRedo;

    /// <summary>
    /// Goes back one step (K2.4): the header's ↶ and the undo hotkey. The plan before the step comes back, its waiting
    /// missions placed where they fit now (<see cref="Restored"/>).
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanUndo))]
    private void Undo()
    {
        var current = Saved ?? throw new InvalidOperationException(NoPlanText);
        var restored = Restored(_history.PopUndo());
        _history.PushRedo(current, restored);
        Saved = restored;
        HistoryChanged();
    }

    /// <summary>Goes forward again one undone step (K2.4): the header's ↷ and the redo hotkey; like <see cref="Undo"/>.</summary>
    [RelayCommand(CanExecute = nameof(CanRedo))]
    private void Redo()
    {
        var current = Saved ?? throw new InvalidOperationException(NoPlanText);
        var restored = Restored(_history.PopRedo());
        _history.PushUndo(current, restored);
        Saved = restored;
        HistoryChanged();
    }

    /// <summary>
    /// The entry's plan with its waiting missions placed where they fit now (K2.4, D41). Nothing comes in from the plan
    /// being left: since the ContractTracker sync went (D107) every change is a step of its own, and a scan too (D103).
    /// The state of every delivery is the snapshot's (K6.4, D74 addendum).
    /// </summary>
    private SavedPlan Restored(PlanHistory.Entry entry)
    {
        SetNotice(NoticeSource.Replan, null);
        SetNotice(NoticeSource.Move, null);
        return LoadPlanner.RetryUnplaced(entry.Target, Ship);
    }

    /// <summary>Empties both stacks (K2.4); false if there was nothing to empty.</summary>
    private bool ClearHistory()
    {
        if (!_history.CanUndo && !_history.CanRedo)
        {
            return false;
        }

        _history.Clear();
        HistoryChanged();
        return true;
    }

    private void HistoryChanged()
    {
        SetNotice(NoticeSource.PlanTab, null); // K13: the next step of the plan clears it, as a move's line
        OnPropertyChanged(nameof(CanUndo));
        OnPropertyChanged(nameof(CanRedo));
        UndoCommand.NotifyCanExecuteChanged();
        RedoCommand.NotifyCanExecuteChanged();
    }

    /// <summary>
    /// Splits the one selected crate into the two largest parts, the way the kiosk delivered it (D27); run by the header
    /// button. Both parts stay selected, so splitting again or merging back needs no new pick.
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanSplit))]
    private void Split() => Edit(SplitRefusedPrefix, saved => LoadPlanner.SplitCrate(saved, Ship, Selected.Single()));

    /// <summary>Merges the selected crates into one (D27), which stays selected; like <see cref="Split"/>.</summary>
    [RelayCommand(CanExecute = nameof(CanMerge))]
    private void Merge() => Edit(MergeRefusedPrefix, saved => LoadPlanner.MergeCrates(saved, Ship, [.. Selected]));

    private bool CanSplit() => SplitProblem() is null;

    private bool CanMerge() => MergeProblem() is null;

    /// <summary>The selected crates of the current scene; empty after every plan change (D25).</summary>
    private IReadOnlySet<Crate> Selected => Selection.In(Scene);

    // Selected crates belong to the current plan, so Plan isn't null here.
    private string? SplitProblem() => Selected.Count == 1 && Plan is { } plan
        ? LoadPlanner.SplitProblem(Saved!, Ship, Selected.Single())
        : SelectOneCrateText;

    private string? MergeProblem() => Selected.Count >= 2 && Plan is { } plan
        ? LoadPlanner.MergeProblem(Saved!, Ship, [.. Selected])
        : SelectCratesText;

    /// <summary>
    /// Runs a split or merge on plan and missions together, shows and saves the result (<see cref="ShowPlan"/>) and
    /// selects the crates it made. A refusal goes to the notice line, like a refused move (D24).
    /// </summary>
    private void Edit(string refusedPrefix, Func<SavedPlan, SavedPlan> edit)
    {
        // Unreachable without a plan: the selection is empty then, so the buttons are disabled.
        var plan = Plan ?? throw new InvalidOperationException(NoPlanText);
        try
        {
            var saved = edit(Saved!);
            HashSet<Crate> before = [.. plan.Crates];
            ShowPlan(saved);
            Selection = CrateSelection.Of(Scene, saved.Plan.Crates.Where(c => !before.Contains(c)));
        }
        catch (PlanException ex)
        {
            SetNotice(NoticeSource.Move, refusedPrefix + ex.Message);
        }
    }

    /// <summary>
    /// There are missions to show: the legend and the editor's Copy as text. A plan without missions (discarded, K2.3, or
    /// emptied) shows the empty state like the first start (T3.8a); it still holds the fill order and the ship.
    /// </summary>
    public bool HasPlan => Missions.Count > 0;

    /// <summary>
    /// What the ship view and the legend draw: the plan with Core's validation (D24), or the empty ship without a plan.
    /// Built once per change of <see cref="Plan"/>, not per binding.
    /// </summary>
    public ShipScene Scene { get; private set; } = EmptyScene(ship);

    /// <summary>The plan with new crates (a tick, a move); the missions stay.</summary>
    private SavedPlan WithCrates(LoadPlan plan) => new(Missions, plan, Saved?.CrateCap ?? CrateCap.Of(Ship));

    private static ShipScene EmptyScene(Ship ship) => ShipViewBuilder.Build(new LoadPlan(ship.Id, [], []), ship, []);

    /// <summary>
    /// The scene with its bow marker (D62, D63): the hologram where one is shown for the scene's ship, else the ship's
    /// outline, the wedge for a ship without one, or none. Every scene the overlay shows passes here; placing an outline
    /// costs a pass over its points.
    /// </summary>
    private ShipScene Marked(ShipScene scene) => scene with
    {
        Marker = OutlineMode == ShipOutlineMode.None ? new BowMarker.None()
            : Holo is { } holo && holo.ShipId == scene.Ship.Id ? new BowMarker.Holo(holo.Placement.Min, holo.Placement.Max)
            : Outlines.For(scene.Ship) is { } outline ? new BowMarker.Outline(OutlinePlacement.Place(outline, scene.Ship))
            : new BowMarker.Wedge(),
    };
}
