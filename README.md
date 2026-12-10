# SC-CargoPlan

[![CI](https://github.com/MRiediger/sc-cargoplan/actions/workflows/ci.yml/badge.svg)](https://github.com/MRiediger/sc-cargoplan/actions/workflows/ci.yml)

A load-plan overlay for Star Citizen haulers: it decides which destination goes into which rack before you load, and
shows it in a translucent window next to the game.

![F3 on a contract in the mobiGlas: its crates appear in the racks of the MISC Hull A](docs/images/hero.gif)
<!-- SHOT: E1 -->

## Features

- One color per destination, one rack per destination where the ship allows it, every crate named in the legend.
- Optionally a block per destination in a shared rack, with a gap to get at the crates.
- Optionally one side first: the racks of one side before the other, and in a wide rack its port or starboard half.
- Press F3 on an open contract: CargoPlan reads it itself and adds it to the plan; or type it in the editor.
- Drag, turn, split and merge crates to match what the cargo elevator really did.
- Mark each delivery loaded, then delivered at its stop; undo any step.
- A **Plan** tab for the run before you fly it: the hauling contracts of your hub as a matrix, a recipe for your ship,
  loops ranked by aUEC per hour or per crate (hub rings, direct runs, shuttles to one station and back, planetary runs
  from the planet's hub, more planetary and local runs from your scans), and a map that folds each planet's board into one dot when zoomed out. Start a plan; at
  the terminal F3 on an offer marks its line seen, F3 on the accepted contract fills it, and a station bar takes you
  through the stops.
- **VR mode** (Windows 11, SteamVR): the overlay mirrored into your headset, placed relative to your head; you still
  work it at the desktop window, and in the mobiGlas a key of yours unlocks it (VR edit). More:
  [VR mode](https://github.com/MRiediger/sc-cargoplan/wiki/VR-mode).
- Click-through while the game has the mouse. A separate window: nothing is injected into the game.
- 109 ships and one cargo module configuration. Racks, hull and outline of all but two come from the game files; the
  135c and the 600i Executive Edition still use Fleetyards data.

![The MISC Hull B with its tilted racks in the ship's hologram](docs/images/ships-hull-b.png)
<!-- SHOT: H15 -->

![The Plan tab's map of Stanton at fit: one dot per planet with the contracts inside, bundled contracts between them as faint arcs](docs/images/plan-map.png)
<!-- SHOT: P4 -->

More: [Plan tab](https://github.com/MRiediger/sc-cargoplan/wiki/Plan-tab).

## Install

1. Download `SC-CargoPlan-v<version>-win-x64.zip` from the [latest release](https://github.com/MRiediger/sc-cargoplan/releases/latest).
   Also on [Nexus Mods](https://www.nexusmods.com/starcitizen/mods/52) – the same ZIP; updates still come from GitHub.
2. Right-click it → **Extract All** into a new folder you can write to (not `Program Files`).
3. Start `SC-CargoPlan.exe` in that folder. Windows warns that the app is unsigned: **More info → Run anyway**.

Run Star Citizen in **Borderless** window mode; exclusive fullscreen covers the overlay.

**Linux:** no overlay ([D115](docs/decisions.md)). From v0.7.0, each release carries the command-line planner,
`SC-CargoPlan-Cli-v<version>-linux-x64.tar.gz` (`plan`, `scan <screenshot>`, `ships --version`; x64 with glibc and
libicu). It has no app or
ship data updates: it plans with the ship data of its release, and newer data come with the next tarball.

Coming from v0.4.0 or older: extract v0.5.0 into a new folder, not over the old one; your settings and plan stay. Steps:
[release notes of v0.5.0](https://github.com/MRiediger/sc-cargoplan/releases/tag/v0.5.0).

## Updates

From v0.5.0 on, CargoPlan checks GitHub for a new version once per start and offers it at the bottom of the overlay;
it downloads only when you click **Update**. Switch it off in the settings, section **Updates**. More:
[Updates](https://github.com/MRiediger/sc-cargoplan/wiki/Updates).

## Ship data

The ships come with the app: cargo grids and ship models from the game files, by way of
[cryon.rocks (Motherlode)](https://cryon.rocks/ops/cargo). They are built once a month in a repository of their own,
[sc-cargoplan-shipdata](https://github.com/MRiediger/sc-cargoplan-shipdata). If anything changed, there is a new data
release, and from v0.6.0 on CargoPlan offers it at the bottom of the overlay like a new version: **Update** or **Skip
this version**, section **Ship data** in the settings. More:
[Ships and cargo grids](https://github.com/MRiediger/sc-cargoplan/wiki/Ships-and-cargo-grids).

The same data releases carry the hauling contract templates and the station positions for the **Plan** tab; v0.8.0
comes with them, and they update with the ship data on the same click.

A rack that doesn't match the game: open a
[ship correction](https://github.com/MRiediger/sc-cargoplan/issues/new?template=ship-correction.yml) here or an issue in
[sc-cargoplan-shipdata](https://github.com/MRiediger/sc-cargoplan-shipdata/issues). We check it and pass it on to
Motherlode, so the next data release fixes it for everyone. The ship files are rebuilt each month, so they take no pull
requests: an issue is the way.

## Network access

CargoPlan downloads (GET) from GitHub, three kinds, each with its own switch in the settings; no account, no token.
GitHub sees your IP address and the User-Agent (`SC-CargoPlan/<version>`, for the update check `Velopack/<version>`);
nothing else is sent.

- **App update check:** once per start, the release list of this project (*Updates*, **Check for updates on startup**).
- **Ship data check:** once per start, the `manifest.json` of the latest data release, about 130 KB (*Ship data*,
  **Check for ship data updates on startup**).
- **Ship holograms:** one file per ship, about 0.3 MB, when you pick a ship while a hologram look is on (*Ship view*,
  **Download ship holograms**).

A new version or new ship data are downloaded only when you click **Update**. Without a network CargoPlan works as
before: the ship data are in the ZIP. The VR mode uses no network.

## Requirements

- Windows 10/11 x64 (tested on Windows 11). Nothing else to install: .NET comes with it.
- VR mode: Windows 11 and SteamVR as the active OpenXR runtime
  ([VR mode](https://github.com/MRiediger/sc-cargoplan/wiki/VR-mode)).

## Known issues

- F3 works while CargoPlan is in front, but does nothing over the game: Star Citizen runs as administrator and CargoPlan
  doesn't, so Windows hides the key from CargoPlan; since v0.9.2 an amber line says so. If the RSI Launcher runs as
  administrator, it starts the game as administrator too. Start both without administrator rights (or run CargoPlan as
  administrator too; [Troubleshooting](https://github.com/MRiediger/sc-cargoplan/wiki/Troubleshooting#a-hotkey-does-nothing)).

Reading contracts is new in v0.4.0:

- Checked at 3440×1440 and 1920×1080 only. If a scan finds no contract on 32:9, 16:10 or 4K, start
  `SC-CargoPlan.exe --keep-scans`, scan again and attach the picture from `%LocalAppData%\SC-CargoPlan\scans` to a
  [bug report](https://github.com/MRiediger/sc-cargoplan/issues/new?template=bug.yml).
- A contract whose destinations run past one mobiGlas page is read as far as it shows; the legend says
  `⚠ 1 of 3 destinations` when the contract tells.
- ContractTracker also reacts to F3: while it runs, CargoPlan says so. Pick another key or close ContractTracker.
- Two contracts with the same route and reward count as one: add the second in the editor.
- CargoPlan's windows over the contract blink briefly during a scan.
- After many scans CargoPlan uses up to about 900 MB of memory. Clear the scan key in the settings and the reader
  doesn't load at start.

The Plan tab is new in v0.8.0:

- Red Wind contracts show no reward until you scan one: the game data have none.
- Red Wind's regional contracts in Pyro are not shown yet.
- The planner assumes every contract of your board exists; which ones the terminal offers right now, only the terminal
  shows.

The VR mode is new in v0.9.0:

- Only the overlay window is mirrored: tool tips, the ship list and menus don't show in the headset.
- F3 in VR reads what Star Citizen's desktop mirror shows. Look at the reward and the contract text when you press F3;
  even then a destination name at the right edge can be cut off and make one station two stops. Check the plan, or scan
  at the desktop.
- With VRto3D: a "no profile" beep when VR connects and one recenter of the game's view about 12 s later. Don't create
  a CargoPlan profile in VRto3D ([why](https://github.com/MRiediger/sc-cargoplan/wiki/VR-mode#vrto3d)).
- Going back to v0.8.0 after you set up VR or hid the Plan tab: v0.8.0 starts with the default settings
  ([Troubleshooting](https://github.com/MRiediger/sc-cargoplan/wiki/Troubleshooting#known-issues)).

VR edit is new in v0.9.1:

- At the cargo elevator terminal in VR the overlay stays locked: you use the terminal with F, and nothing there
  switches VR edit. Open the ESC menu instead: Star Citizen shows its cursor there, and the overlay unlocks.
- VR edit needs the overlay's desktop window inside the Star Citizen window; otherwise the bottom line says so.
- Going back to v0.9.0 after you set the VR edit key: v0.9.0 starts with the default settings. Clear the key first.

Seen lines in the plan are new in v0.9.2:

- Going back to v0.9.1 while a plan runs: once you scanned an offer of it, v0.9.1 can't read `routes.json` and shows no
  plan, no observed contracts and no measured loop times. Click **End plan** first.
- Going back to v0.9.1 after you changed the plan colours or the plan block: v0.9.1 starts with the default settings.
  Use **Reset to defaults** in the Plan tab section first.

Planetary contracts from the hub and planetary scans that count are new in v0.10.1:

- Some planetary scans still count for no contract: outposts the game data don't place yet (Rayari, Shubin), contracts
  that pick up at the hub while the game data name only surface places for their pickup, and two contracts with the
  same rank, size, reward and commodity. They stay in `routes.json`.
- Going back to v0.10.0 loses nothing; v0.10.0 matches fewer planetary scans.

Shuttles, planetary and local contracts and the new map are new in v0.10.0:

- Local loops come only from your scans: the game data leave one side of these contracts open. Scan offers where the
  terminal shows them first. Planetary contracts start at the planet's hub without a scan since v0.10.1.
- Going back to v0.9.2 while a shuttle plan runs: v0.9.2 can't read `routes.json` and shows no plan, no observed
  contracts and no measured loop times. Click **End plan** first. v0.9.2 drops finished shuttle rounds.
- Going back to v0.9.2 after you changed the loop list's **Type**, the time per surface landing or the map's lines or
  panel colours: v0.9.2 starts with the default settings. Set **Type: all** and use **Reset to defaults** in the Plan
  tab and Map sections first.

All known issues: [Troubleshooting](https://github.com/MRiediger/sc-cargoplan/wiki/Troubleshooting#known-issues).

## Documentation

- [Wiki](https://github.com/MRiediger/sc-cargoplan/wiki) ·
  [Quick start](https://github.com/MRiediger/sc-cargoplan/wiki/Quick-start-at-the-cargo-elevator) ·
  [Troubleshooting](https://github.com/MRiediger/sc-cargoplan/wiki/Troubleshooting)
- Bugs, wrong cargo grids, ideas: [Issues](https://github.com/MRiediger/sc-cargoplan/issues/new/choose) ·
  questions: [Discussions](https://github.com/MRiediger/sc-cargoplan/discussions)
- Build, test, contribute a ship: [CONTRIBUTING.md](CONTRIBUTING.md) · security: [SECURITY.md](SECURITY.md)

## Credits & disclaimer

- Cargo grid data and ship models from [cryon.rocks (Motherlode)](https://cryon.rocks/ops/cargo), extracted from the
  Star Citizen game files and used with its operators' permission: the racks, the hull holograms and the outlines come
  from the same game data.
- Two ships (135c, 600i Executive Edition) still use hull data from
  [fleetyards.net](https://fleetyards.net): their grids, hologram and outline. Fleetyards' data made the first ship list
  possible.
- Thanks to both for letting this project use their data.
- Hauling contract templates and the positions of stations and places from the Star Citizen game files, extracted with
  [octfx/ScDataDumper](https://github.com/octfx/ScDataDumper) and published by the Star Citizen Wiki as
  [StarCitizenWiki/scunpacked-data](https://github.com/StarCitizenWiki/scunpacked-data) – the same extraction
  [api.star-citizen.wiki](https://api.star-citizen.wiki) serves. Thanks to the Star Citizen Wiki and octfx.
- VR mode through Valve's [OpenVR SDK](https://github.com/ValveSoftware/openvr) (v2.15.6, BSD-3-Clause; the licence is
  `openvr\LICENSE.txt` next to the app).
- Stop colors: the [Okabe-Ito palette](https://jfly.uni-koeln.de/color/) and [Paul Tol's](https://sronpersonalpages.nl/~pault/) schemes.
- Not affiliated with Motherlode, Fleetyards, the Star Citizen Wiki, Valve or CIG. Star Citizen is a trademark of Cloud
  Imperium Rights LLC.

[MIT](LICENSE). Not under MIT: the ship data and silhouettes and the hauling data (`ship-data\NOTICE.md` next to the
app, from the [ship data releases](https://github.com/MRiediger/sc-cargoplan-shipdata/releases)) and the ship holograms
(assets of the same releases, under the same `NOTICE.md`), and Valve's OpenVR library `openvr_api.dll`
(BSD-3-Clause, `openvr\LICENSE.txt`).

If it helps you:

[![Ko-fi](https://img.shields.io/badge/Ko--fi-Buy%20me%20a%20coffee-FF5E5B?logo=kofi&logoColor=white)](https://ko-fi.com/plintonium)
