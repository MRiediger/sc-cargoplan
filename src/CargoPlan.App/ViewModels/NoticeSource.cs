namespace CargoPlan.App.ViewModels;

/// <summary>
/// Who reported a notice line. Each source sets and clears only its own line; lines show in this order (D18). The update
/// line is no source: it has controls and lies below all of these as an element of its own (T11.2, <see cref="OverlayViewModel.Update"/>).
/// </summary>
public enum NoticeSource
{
    Settings,

    /// <summary>
    /// A preset applied, a look file imported or exported, or why not (K4.3); its own line, because a settings save
    /// rewrites <see cref="Settings"/>. Cleared by the next change in the settings window and when it closes.
    /// </summary>
    Look,

    /// <summary>The outlines of the ship data in use or some of their entries didn't load (D62); set once at the start.</summary>
    Outlines,

    /// <summary>
    /// Ship files skipped as second files of a loaded ship (B21, D137); set once at the start, for the run. Its own source:
    /// a ship change clears <see cref="Ship"/>, and the data's fault isn't the player's choice.
    /// </summary>
    ShipDuplicates,

    /// <summary>The first hologram that couldn't be shown in this run, and why (D63); cleared when one shows or the look is no hologram.</summary>
    Holo,

    /// <summary>
    /// The holograms changed tag since the last start and download again (D95); cleared like <see cref="Holo"/>, but kept
    /// for the run when it names an old cache that couldn't be deleted.
    /// </summary>
    HoloUpdate,

    /// <summary>
    /// The ship data (T12.3, D112): the downloaded release in use didn't load and the built-in one runs, or the latest
    /// release needs an app update (P6). Set by the start alone, for the run; the ship data line with Update and Skip is no
    /// source but an element like the update line.
    /// </summary>
    ShipData,

    Hotkeys,
    Plan,

    /// <summary>The chosen ship didn't load and the overlay uses another (T7.2); cleared by a ship change.</summary>
    Ship,

    /// <summary>A plan made for another ship was planned anew (D59); cleared by the next plan or ship change.</summary>
    Replan,

    /// <summary>How the plan's sections came out (D89); follows the plan, which carries it.</summary>
    Sections,

    /// <summary>A derived crate mix on board is split into smaller crates than its contract allows (D70); follows the plan.</summary>
    CrateCap,

    /// <summary>
    /// Stops of the plan renamed to another name of the same place (B1), on loading or by a scan; cleared by the next plan
    /// and by the next scan that changes the plan without a merge.
    /// </summary>
    Stops,

    /// <summary>
    /// The contract scanner's state (T10.1b): the OCR still warming up, or unavailable and why; cleared when the engine is
    /// ready. A scan's result goes to <see cref="Move"/> (T10.3).
    /// </summary>
    Scan,

    /// <summary>
    /// The VR mode's connection (T14.1, D131): SteamVR not running, openvr_api.dll missing, a second instance (KeyInUse),
    /// SteamVR closed; cleared when VR connects or is turned off.
    /// </summary>
    Vr,

    /// <summary>
    /// VR edit (K15, D132): the key ran without a VR connection, or Star Citizen keeps the cursor out of the overlay's
    /// window. One writer, the view model; the refusal goes when VR connects or the key works, the reach with VR edit.
    /// </summary>
    VrEdit,

    /// <summary>
    /// The Plan tab went away as its route ended, since routes.showPlanTab is false (K13, E1); its own line, so
    /// "Plan finished …" in <see cref="Move"/> stays. Cleared when the switch goes on and by the next step of the plan.
    /// </summary>
    PlanTab,

    /// <summary>
    /// What the last move, Re-plan or scan did, or why it was refused (D24, D65, D66, D104); cleared by the next move, tick,
    /// plan or undo.
    /// </summary>
    Move,
}
