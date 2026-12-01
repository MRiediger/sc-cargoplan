# Archiv: Release v0.9.0

Wortgleich aus [`TASKS.md`](../../TASKS.md) verschoben am 01.12.2026 (T14.6, Nachlauf); Index und offene Tasks stehen dort. Phase 14 selbst: [`phase-14-vr.md`](phase-14-vr.md); K13: [`k13-plan-tab-toggle.md`](k13-plan-tab-toggle.md); B19: [`bugfix-b19-station-bar-scroll.md`](bugfix-b19-station-bar-scroll.md).

## Release v0.9.0 – T14.6 (Abschluss Phase 14, Branch `release/v0.9.0`)

Phase 14 (S14.0–T14.7a, D131) steht im [Archiv](docs/tasks-archive/phase-14-vr.md), dazu B19 und K13 (Index oben); hier bleibt der Release bis zu seinem Abschluss.

### [x] T14.6 Release v0.9.0 (abgeschlossen 01.12.2026)

**Warum:** Phase 14 geht als v0.9.0 raus; VR braucht eine Voraussetzungskette, die kein Spieler errät.
- Muster T13.8 (`docs/tasks-archive/release-v0.8.0.md`)
- Wiki-Seite „VR“: Voraussetzungskette aus Martins Setup, Empfehlung Numpad 5 für Recenter, VRto3D-Piepton beim
  Einschalten von VR: VRto3D sucht `CargoPlan.App.exe_config.json` (S14.7 E3, nicht `SC-CargoPlan.exe_config.json`).
  ~~Profil anlegen~~ **kein eigenes Profil empfehlen:** ein CargoPlan-Profil ersetzt Depth/Convergence des Spiels,
  solange CargoPlan verbunden ist (S14.7 E1); höchstens als Kopie des SC-Profils, bis VRto3D CargoPlan überspringt (PR,
  S14.7 E2) (Auflage 4 S14.0, korrigiert durch S14.7)
- Known issues: ~~„content in the exact background color turns see-through in VR“ (Auflage 2 S14.0)~~ (entfällt mit dem
  Key, T14.7a), VR nur ab Windows 11 (unter Windows 10 zeigt der Abschnitt „VR“ eine Zeile, T14.7a), Kante ≤ 4096 px,
  Takt über dem Spiel, Downgrade v0.9.0 → v0.8.0 startet mit Defaults, nur wenn `vr` oder ein VR-Hotkey in
  settings.json gesetzt ist (T14.3a, Punkt 1; T14.3b, Punkt 3; ohne VR-Nutzung schreibt v0.9.0 keins von beiden)
- Known issues aus T14.2: Popups (Tooltips, Schiffsliste, Kontextmenüs) erscheinen in VR nicht, nur das Overlay-Fenster
  wird gespiegelt (K8, E2); „Der Cursor ist in VR erst sichtbar, wenn er über dem CargoPlan-Fenster steht; ohne
  See-through: ESC-Menü öffnen, Maus bewegen, bis der Cursor im Overlay erscheint.“ (E3: Luma-Nutzer sehen den Monitor,
  Quest-Nutzer nicht)
- Befund T14.3b (VRto3D): Known issue und Wiki-Satz im VRto3D-Abschnitt, etwa „Closing CargoPlan without a running
  game leaves its last picture in the headset; VRto3D pauses its renderer.“ – mit laufendem SC gilt das auch (T14.5
  G5a), Text je nach Ergebnis von S14.7 G7 / T14.7a (Re-Init beim Trennen, Gate T14.7a; Nebenwirkung des Re-Inits
  als Known issue „with VRto3D“, falls das Gate eine zeigt, K1); dazu **T14.5 G5b: VRto3Ds `auto_focus` recentert ≈ 12 s nach dem
  Connect auch die Sicht in SC** (Known issue + Wiki-Satz; Ursache laut S14.7: VRto3D hält CargoPlan für die App und
  startet sein `auto_focus` für sie); Profilname: `CargoPlan.App.exe` (S14.7 E3)
- VR-Scan (Befund T14.2, T14.5 G3: 0 von 7 mit Reward): Known issue „F3 in VR liest nur, was im gezoomten
  Desktop-Mirror im Scanbereich liegt“ **mit Folge**: Zielnamen können abgeschnitten werden, eine Station wird dann zu
  mehreren Stopps (Plan in VR prüfen oder am Desktop scannen); Wiki-Satz (englisch, Text liefert Claude.ai). Der Satz
  „mit Blick auf Reward und Vertragstext liegt der Vertrag vollständig im Bereich“ hält nach T14.5 nicht
- ~~Takt über dem Spiel (T14.5 G1 +3,3 pp, E1): „VR feed costs about N % frame rate while the overlay changes“, N aus der
  Wiederholung in T14.7a~~ entfällt: T14.7a mit WGC +0,3 pp, bestanden
- Cursor (T14.5 G2): mit F1 (Interaktionsmodus) behält SC die Maus und zeigt seinen Kreis; bedienen über ESC und die
  Maus am Desktop-Fenster (Ergänzung zum Cursor-Known-issue aus T14.2)
- README, Release-Notes, OpenVR-NOTICE
- README-Credits nennen OpenVR (Valve, BSD-3) neben Fleetyards/Motherlode: `openvr\LICENSE.txt` liegt im ZIP, aber kein
  Nutzer liest ein ZIP; die Credits sind die sichtbare Stelle (E3 der Freigabe T14.1)
- Nachmessen (Größen, Delta) inkl. Auto-Update v0.8.0 → v0.9.0 auf `cargotest`
- Phase 14 samt S14.0 archivieren; Verweise in `docs/design/vr-overlay.md` §2 und D131 aufs Archiv umstellen

**Akzeptanz:** wie T13.8; Wiki-Seite, Known issues und NOTICE im Release; Auto-Update auf `cargotest` von v0.8.0 auf
v0.9.0 belegt; Phase 14 archiviert mit Index-Zeile.

**Startprompt 1.12.:** Ablauf wie T13.8 in vier Stufen mit Halt: (1) Textabgleich + Phasenabschluss (Archiv: Phase 14
inkl. S14.0, S14.7, T14.7a; K13 eigener Abschnitt), (2) Release-Notes zur Freigabe an Claude.ai, (3) Merge, Tag,
Nachmessen inkl. Auto-Update v0.8.0 → v0.9.0 auf `cargotest`, (4) Wiki, Nexus, Ankündigungen (Martin). Kein
Produktcode; Blocker → eigener Bugfix-Branch, Release stoppt. Pflichtinhalte der Wiki-Seite, README-Credits OpenVR,
„Not affiliated with … Valve“, Notes mit K13, Windows 11, ZIP-Größe und einmaligem Delta; drei Lehren-Kandidaten für
Halt 1.

**Befund vor dem Plan (1.12.2026):**
- `git log v0.8.0..main`: 43 Commits ohne Merges, 6 Merges; bis auf `e0a3310` (Test) und 2 × T13.8-Nachlauf alle
  `T14`/`S14`/`K13`/`B19`. `main` = `origin/main`, CI grün (Run 46628789190).
- Pin `ships-2026.11.2` = Latest im Shipdata-Repo → kein Pin-Bump.
- Wiki: lokaler Branch `v0.9.0` mit `893eb9d` (K13), ungepusht; keine VR-Zeile im Wiki. README ohne VR, Credits ohne
  OpenVR. `openvr\LICENSE.txt` liegt schon im Publish (`check-portable.ps1`).
- Martins Issue liegt bei `oneup03/VRto3DLib` (#4), nicht VRto3D. Defaults im Code 28° / 1° / 1,45 m / 0,10 m /
  0,60 m / 100 % (T14.5 Präzisierung 8), nicht 0,5 m / 1,2 m.
- K13: v0.8.0 verweigert `routes.showPlanTab` wie `vr` → gehört in den Downgrade-Known-issue.

**Präzisierung in der Planphase, ratifiziert durch Freigabe (1.12.2026, „Freigabe T14.6, P1–P10 ratifiziert, mit E1
und E2“):**
- **P1** Takt: kein Known issue (T14.7a +0,3 pp). **P2** VR-Scan: Tipp „look at the reward and the contract text“ als
  notwendige Bedingung, dazu Known issue mit Folge (abgeschnittene Namen → mehrere Stopps; Plan prüfen oder am Desktop
  scannen; Beobachtung nur mit Reward; nur mit VRto3D geprüft, Reports mit `--keep-scans`). **P3** Wiki-Seite
  `VR-mode.md` („VR mode“). **P4** Breite: Default 0,60 m bei 1,45 m, „on wide-FOV headsets try 0.8–1.0 m“. **P5** Link
  auf `oneup03/VRto3DLib#4`. **P6** Downgrade-Known-issue mit `vr`, VR-Hotkeys und `showPlanTab: false`. **P7** Archiv:
  Phase 14, K13 und B19 je eigene Datei; T14.6 als eigener Abschnitt bis zum Nachlauf. **P8** Branch `release/v0.9.0`,
  Draft-PR nur für CI, Merge lokal, Martin pusht und taggt. **P9** Größen der Notes lokal gemessen (Stufe 2), am Download
  bestätigt (Stufe 3). **P10** Hotkey-Empfehlung Num5 / NumDivide ist Martins Spielwissen, von CC nicht geprüft (A3).
- **E1** Invariante 3 am ZIP relativ: Modulliste v0.9.0 ohne `vr` gegen v0.8.0, beide mit leerem `--data-dir`;
  Kriterium „keine zusätzlichen Module außer denen, die das TFM ohnehin lädt“ (Methode T14.7a).
- **E2** Wiki-Voraussetzungen wörtlich: „Works with any SteamVR headset when SteamVR is the active OpenXR runtime – Meta
  Quest via Steam Link, Virtual Desktop in SteamVR mode (not VDXR), Quest Link with SteamVR selected as the runtime. Not
  with the Meta runtime.“

**Befund Stufe 1 (CC, 1.12.2026):**
- Archiv (K11): `phase-14-vr.md` (960 Zeilen: Kopf, S14.0, T14.0–T14.5, T14.7/S14.7/T14.7a), `k13-plan-tab-toggle.md`
  (45), `bugfix-b19-station-bar-scroll.md` (24), je wortgleich gegen `e076cdb` geprüft; drei Index-Zeilen.
- Verweise aufs Archiv: D131 (Kontext) und Design `vr-overlay.md` (Kopf, §2.2); Design neu §6 „Endstand“ (Pfad c statt
  b, Known issues Color-Key und Takt entfallen, offener Punkt 1 geklärt: VRto3Ds `auto_focus`).
- `settings-format.md`: Windows-11-Satz im Abschnitt `vr`; sonst deckungsgleich mit dem Code (Defaults, Bereiche,
  Hotkeys, Numpad, `showPlanTab`, Rückweg auf v0.8.0).
- Backlog: Settings-Reader-Zeile raus (umgesetzt T14.3a), Pfad c erledigt (T14.7a), Popups auf WGC umformuliert,
  Cursor-Neuzeichnen entfällt (WGC), neu „Re-Init entfernen, sobald VRto3D CargoPlan überspringt“ (Auslöser VRto3D-Fix).
- README: Feature-Zeile VR mode, Requirements, Known issues „The VR mode is new in v0.9.0“, Netz-Satz, Credits OpenVR,
  „Not affiliated with … Valve …“, OpenVR im Nicht-MIT-Absatz. Nexus-Texte auf 0.9.0 (Feature, Requirements, Known
  issues, Credits, Disclaimer, Lizenzzeile; Checkliste `$version`).
- Wiki-Branch `v0.9.0`: neue Seite `VR-mode` (alle Pflichtinhalte, E2 wörtlich), Sidebar, Home, Footer (0.9.0, Valve),
  Preferences (`### VR`, Reset-Liste), Overlay basics (VR-Hotkeys, Numpad-Regel), Troubleshooting (Known issues VR,
  Rückweg auf v0.8.0), Installation („Coming from v0.8.0“, Rückweg, Dateitabelle), FAQ (EAC-Liste, VR-Frage), Updates
  (Delta einmalig ≈ 8 MB, Zahl in Stufe 2 bestätigen). Link-Check 172 interne Links, 0 kaputt (Gegenprobe: 2 von 2
  gemeldet).
- **Zu prüfen von Martin (Halt 1):** „Depth 0.1, Convergence 1“ steht im Wiki als Wert im **Star-Citizen-Profil** von
  VRto3D (CC-Annahme aus S14.7 E1: ohne CargoPlan-Profil gelten die SC-Werte); SC-Einstellungen „One Eye / Fill“ wie im
  Startprompt.

**Halt 1 abgenommen (Martin, 1.12.2026)** mit beiden Lehren (oben unter „Lehren“) und:
- **E1** Hotkey-Vorschlag für Place `NumMultiply` (Numpad *) statt `Num0`: feuert mit NumLock an und aus; Martin
  bestätigt, dass SC Numpad * nicht belegt. Wiki `VR-mode` nachgezogen.
- **E2** VR-Smoke in Stufe 3: VR aus → 15 s warten → springt die Spielsicht, piept es? Ja → Satz „expect the beep and
  the 12-s recenter once more when VR goes off“ ins Freeze-Bullet der Wiki-Seite; nein → bleibt (T14.7a K1 aus den
  Logs: nach dem Re-Init weder „No profile“ noch `auto_focus`).
- **E3** „in the Star Citizen profile“ bleibt; Martin nennt das Profil seiner Werte (`StarCitizen.exe` oder
  `default`), die Doku folgt dem.

**Befund Stufe 2 (CC, 1.12.2026):**
- Lokaler Pack auf `release/v0.9.0` (`publish.ps1 -Version 0.9.0 -DeltaBase github`): `Delta base` v0.8.0, 17 Dateien
  gepatcht, 375 gleich, 4 neu; Delta 8 281 493 B (**8,3 MB** = 7,9 MiB); Layout-Check passed (394 Dateien in
  `current\`, 110 Schiffsdateien `ships-2026.11.2`, 5 PDBs, Version 0.9.0); Tarball-Check passed (328 Dateien).
  ZIP 104 794 874 B (99,9 MiB) gegen v0.8.0 97 221 218 B: **+7,57 MB** (+7,2 MiB). Die +6,7 / 7,9 des Startprompts
  stammen aus S14.7 (MiB, gegen einen lokalen 0.8.1-Pack mit OpenVR); die Notes nennen die gemessenen Werte
  (+7,6 MB, Delta ≈ 8 MB).
- Entwurf `docs/release-notes/v0.9.0.md`, Aufbau v0.8.0: Headline · Updating · New: VR mode · Changed (K13, Numpad,
  B19) · Files · Size · Known issues (VR + gültige aus v0.8.0) · Fuß mit OpenVR-Credit, Valve im Disclaimer, OpenVR im
  Nicht-MIT-Satz. Jede Zeile hat Commits in der Vollständigkeitstabelle. Link-Check: 9 externe URLs 200; `VR-mode`
  ist erst nach dem Wiki-Push online (Anker gegen den Wiki-Branch geprüft).

**Notes freigegeben (Halt 2, 1.12.2026):** `a0f0ba6` von Claude.ai freigegeben mit **E1** (Known issue „One CargoPlan at
a time in VR“ wie im Wiki, Anlass: zweiter Start über den Velopack-Stub). **E3 belegt (Martin):** Depth 0.1 /
Convergence 1 stehen in `StarCitizen.exe_config.json`, der Wiki-Satz „in the Star Citizen profile“ bleibt. CLAUDE.md
(Distribution) mit den gemessenen Größen, nicht den S14.7-Zahlen: Publish-Ordner 229 MiB, 394 Dateien; ZIP 99,9 MiB
(+7,6 MB); Delta von v0.8.0 8,3 MB; Tarball unverändert 66,7 MB, 328 Dateien.

**Stufe 3 – Draft-PR, Merge, Probe (CC, 1.12.2026):**
- Draft-PR [#36](https://github.com/MRiediger/sc-cargoplan/pull/36) nur für CI: Run 46645318214 grün auf `ubuntu-latest`,
  `windows-latest` und „Linux CLI from the release tarball“; mit dem Push von `main` auf *merged*.
- Sauberer Worktree auf `791d6dd` (Inhalt = Merge): Build `0 Warnung(en)`, `dotnet format --verify-no-changes` Exit 0,
  Tests Core 2543/2543, App 2518/2518, Import 430/430, Ocr 34/34.
- Merge `--no-ff` lokal → **`2503263`**. `publish.ps1 -Version 0.9.0 -DeltaBase github` darauf: `Delta base:
  CargoPlan-0.8.0-full.nupkg`, 17 Dateien gepatcht, 375 gleich, 4 neu, Delta 8 281 414 B; Layout- und Tarball-Check
  passed; ZIP 104 794 857 B. B7-Referenz: Runtime 10.0.15, `coreclr.dll` 10.0.1526.53008.
- Wiki `v0.9.0` → `master` lokal `--no-ff` (`e990f9b`). Martin (1.12.): `main` gepusht, CI grün (Run 46646963029), Tag
  `v0.9.0` (annotiert) auf `2503263`, Wiki gepusht.

**Release-Prüfung (CC, 1.12.2026)**, alle Assets frisch in einen leeren Ordner geladen:

| Prüfung | Soll | Ist |
|---|---|---|
| CI auf `main` (Merge-Push) | grün | Run 46646963029 success |
| Workflow „Release“ | grün | Run 46652397556 success, 3 min 43 s |
| Tag | auf dem Merge | `v0.9.0` annotiert, zeigt auf `2503263` |
| Release | Latest, kein Pre-Release, kein Draft | `isPrerelease false`, `isDraft false`, `releases/latest` = `v0.9.0`, 13:07:16 UTC |
| Body | = `docs/release-notes/v0.9.0.md` | zeichengleich nach CRLF→LF (8 217 Zeichen) |
| Assets | 7 | ZIP 104 794 406, `.sha256` 98, Full 104 838 417, Delta 8 270 794, Feed 734, Tarball 66 680 744, `.sha256` 107 |
| SHA256 ZIP / Tarball | = `.sha256` | beide gleich |
| `releases.win.json` | 0.9.0 voll + Delta, Size/SHA1 = Asset | beide gleich; dazu `Full 0.8.0` 97 265 229 = Asset von v0.8.0 |
| `check-portable.ps1` gegen den Download | passed | `passed (394 files in current\, 110 ship files of ships-2026.11.2, 5 PDBs, version 0.9.0)` |
| `check-cli-tarball.ps1` gegen den Download | passed | `passed (328 files in SC-CargoPlan-Cli/, 110 ship files of ships-2026.11.2, CargoPlan.Cli executable, version 0.9.0)` |
| ZIP-Wurzel | `SC-CargoPlan.exe`, `Update.exe`, `.portable`, `current\` | genau diese |
| Runtime (B7) | = lokales Pack | 10.0.15 beide, `coreclr.dll` 10.0.1526.53008 |
| Cli-Version | `0.9.0+2503263…` | `0.9.0+2503263dd665213a25c28e2e5ab3e3ba578b147d`; `ships --version` mit leerem Datenordner `ships-2026.11.2 (baseline)` |
| OpenVR im ZIP | DLL + Lizenz, byte-gleich mit dem Pin | `current\openvr_api.dll` und `current\openvr\LICENSE.txt`, SHA256 = T14.1 |
| Windows-SDK-Projektion | im ZIP | `Microsoft.Windows.SDK.NET.dll`, `WinRT.Runtime.dll` |
| Linux unter WSL (Ubuntu 24.04.2) | entpackt, startet ohne `chmod` | `CargoPlan.Cli` `-rwxr-xr-x`, `--version` `0.9.0+2503263…`, `ships --version` `ships-2026.11.2 (baseline)`, beide Hauling-Dateien |
| Invariante 3 relativ (E1) | ohne `vr` keine Zusatzmodule außer TFM-bedingten | v0.8.0 gegen v0.9.0 aus den Downloads, je leerer `--data-dir`, 3 Paare: in jedem Paar nur **`winrt.runtime.dll`** dazu (TFM, T14.7a); dazu je Lauf schwankend `system.net.quic`/`system.net.requests` (Update-Check, in beiden Versionen) und einmal `apphelp.dll`; kein `openvr_api`, `d3d11`, `graphicscapture`, `microsoft.windows.sdk.net` in keinem Lauf; Exit 0, keine settings.json |
| Erster Frame gegen v0.8.0 | unverändert | abwechselnd, leerer Datenordner, aus den Downloads: Serie 1 (3 Paare) v0.8.0 795/769/768, v0.9.0 934/770/**1 655**; Serie 2 (5 Paare) v0.8.0 770/757/776/760/799 → 770, v0.9.0 787/794/780/774/783 → 783. Median aller 8: v0.8.0 769,5 ms, v0.9.0 785 ms (**+16 ms**); ein Ausreißer über 1 s (Serie 1) → Entscheidung Martin (Backlog-Auslöser „erster Frame über 1 s in einer Release-Prüfung“) |
| Größe | +7,6 MB gegen v0.8.0 | ZIP 99,9 MiB (104 794 406 B), +7 573 188 B gegen v0.8.0; Delta von v0.8.0 8,27 MB; Tarball 66,7 MB (CLAUDE.md seit Halt 2) |
| Wiki | live | `VR-mode` mit Footer v0.9.0 und dem E2-Satz, Home und Troubleshooting mit Footer v0.9.0 |

**Halt 3 (Martin, 1.12.2026), Teil 1:** „Erster Frame akzeptiert, Backlog-Zeile wie vorgeschlagen; Aufräumen OK.“

**Nachlauf (CC, 1.12.2026):**
- Vor dem Löschen die Belege von S14.7 ohne Bilder (Holo = CIG-Material) auf den Spike-Branch (Lehre S14.0):
  `spike/s14-7-wgc` `ff50fca` (fünf `probe.log`, `GATE.md`, `s147.ps1`, `g1ana.py`, `watch-fg.ps1`), nur lokal.
- Worktrees `..\sc-cargoplan-s147` und `..\sc-cargoplan-t145-main` entfernt (beide sauber), Run-Ordner `s147-run`,
  `t145-run`, `t147a-run` (mit den Profil-Sicherungen der Gates) gelöscht.
- Gemergte Branches `feat/p14-vr` und `release/v0.9.0` lokal und remote gelöscht, Wiki-Branch `v0.9.0` gelöscht.
  Bleiben: `spike/s14-vr`, `spike/s14-vr-finding`, `spike/s14-7-wgc` (Belege).
- Wiki `6ab0cf8` (lokal): Satz zum 12-s-Recenter von VRto3D (Befund unten).

**Gates am veröffentlichten ZIP (Martin, 1.12.2026):**

| Gate | Ergebnis | Beleg |
|---|---|---|
| Auto-Update v0.8.0 → v0.9.0 auf `cargotest` | **bestanden** (Martin) | Notice → Download → Neustart → 0.9.0 |
| VR-Smoke: Bild in der Brille | **bestanden** (Martin) | Lauf aus `Downloads\SC-CargoPlan-v0.9.0-win-x64`; `cargoplan.log` 13:24:27Z verbunden, „capture up in 201.9 ms … border required False“, Uploads; 13:27:14Z nach SteamVR-Neustart wieder verbunden (33 ms) |
| VR-Smoke: kein Freeze beim Schließen | **bestanden** (Martin), **ohne SC** | Schließen 13:27:19Z, 5,7 s nach dem Connect: „re-init: None in 110.2 ms“; `vrto3d.txt` `Unload` → `renderer paused` → Re-Connect → `renderer resumed`; nach dem Re-Init kein zweites „No profile“. In dieser SteamVR-Sitzung lief SC nicht (`vrserver.txt` nennt nur CargoPlan); mit SC bestanden im Gate T14.7a (3×) |
| E2: VR aus → 15 s → Piepton, Sprung? | **nicht gefahren**; aus den Logs von T14.7a (K1) belegt (Martin) | in T14.7a nach keinem Re-Init „No profile“ oder `auto_focus`; Wiki-Freeze-Bullet bleibt |

**Befund beim Smoke (CC):** VRto3Ds `auto_focus#1` kam erst **nach** dem Schließen (`vrto3d.txt` Z. 98, nach `Unload`
und Re-Connect Z. 90/92): er hängt am Connect (≈ 12 s danach) und läuft auch, wenn CargoPlan vorher trennt. Mit SC
springt die Spielsicht dann trotzdem einmal, nur später. Kein neuer Sprung, aber das Wiki las sich, als hinge er am
Verbundensein → Satz „It comes 12 s after VR connects even if you turn VR off or close CargoPlan sooner.“ (Martin:
„Dann ergänze ich nur den Wiki-Satz und schließe T14.6 ab“).

**Halt 3 (Martin, 1.12.2026), Teil 2:** „Auto-Update auf cargotest bestanden, VR-Smoke: passt, bild an brille, kein
freeze“; E2 aus T14.7a angenommen, Wiki-Satz ergänzt, T14.6 abgeschlossen.

**Akzeptanz (Startprompt 1.12.):**
- [x] Archiv Phase 14 (S14.0–T14.7a), K13 und B19 je eigene Datei, wortgleich, mit Index-Zeilen; Verweise in D131 und
  Design umgestellt
- [x] Doku gegen Code geprüft (Befund Stufe 1), README mit OpenVR-Credit und Valve-Disclaimer, Wiki live mit `VR-mode`
- [x] Notes freigegeben (Halt 2, mit E1), mit K13, Windows 11, ZIP +7,6 MB und Delta ≈ 8 MB samt Grund
- [x] Tag `v0.9.0` mit Nachmess-Tabelle, Invariante 3 relativ (E1), Auto-Update v0.8.0 → v0.9.0 und VR-Smoke (Martin)
- [x] Known issues und NOTICE (`openvr\LICENSE.txt`) im Release; Nexus-Texte auf 0.9.0 (Upload und Ankündigungen:
  Martin, außerhalb von TASKS.md)
- [x] keine offene Zeile in Phase 14; DoD auf `main` (Zahlen im Abschlusscommit)

**Vollständigkeit `git log --no-merges v0.8.0..main` (43 Commits) → Abschnitt der Notes:**

| Commits | Inhalt | In den Notes |
|---|---|---|
| `814d69e`, `46a2937` | T13.8: Nachlauf v0.8.0 | nein (betrifft v0.8.0) |
| `61fec4d`, `32986ae`, `f127775`, `91c3f26`, `6ed6abb`, `57997c5` | S14.0/S14.7-Befunde, Phase-14-Doku (D131) | nein |
| `e2aea49`, `f3ed136` | OpenVR v2.15.6, Sitzung, Overlay | New: VR mode; Credits |
| `4762e8c`, `ba505c5`, `b861e56`, `f4e4c01` | Feed (PrintWindow → WGC), TFM mit Windows-SDK-Projektion | New: VR mode; Size (ZIP, Delta) |
| `e59dc92` | `vr` in settings.json, unbekannte Abschnitte bleiben | Files |
| `5bdad5f` | Hotkeys `toggleVr`/`recenterVr`/`placeVr`, Numpad ohne Modifier, Recenter, Place | New: VR mode; Changed (Numpad) |
| `2bc5668` | Abschnitt „VR“ im Einstellungsfenster | New: VR mode |
| `0bcd93d` | neue VR-Defaults aus dem Spiel-Gate | New: VR mode (Defaults) |
| `c3493a6` | B19: Stationsleiste scrollt mit der Legende | Changed |
| `f31ee5d`, `1c96e02` | K13: „Show the Plan tab“ (`routes.showPlanTab`) | New/Changed: Plan tab hideable; Files |
| `f94a77d`, `4c601a7`, `e0a3310` | Tests | nein |
| `4b5e8e7`, `2e11115`, `b4a1bbb`, `3caf851`, `5231a49`, `eae88fa`, `3ec8fe5`, `48ec9a0`, `a3a9238`, `6f9417b`, `22b084e`, `23acc4c`, `108cfee`, `88ed379`, `bc8e488`, `bf201be`, `651880a`, `5343185`, `6c9328c` | Doku, Gates, Testzahlen, Abnahmen | nein (TASKS.md, Formatdoku) |
