# SC-CargoPlan

Open-Source Ladeplan-Overlay für Star Citizen Hauling (Alpha 4.10.x). Windows-Desktop-App, .NET / WPF.
**Ziel: möglichst viele Hauler nutzen es.** Reichweite und Einfachheit schlagen Eleganz.

## Wer hier arbeitet

Martin, 20+ Jahre IT (PowerShell, M365, Power Platform, Netzwerk). C# ist neu, PowerShell-Hintergrund hilft (gleiche .NET-Typen, ähnliche Syntax). Will den Code verstehen, nicht nur ausführen.

## Arbeitsweise (verbindlich)

- Wir sind per Du. Prägnant, direkt, keine Höflichkeitsfloskeln.
- **Bei jedem Schritt und jedem Befehl in einem Satz erklären, warum er nötig ist.**
- **Unterhaltung Deutsch. Code, Kommentare, Commits, README, UI-Texte: Englisch.** Warum: Open Source mit internationaler Zielgruppe.
- Moderne C#-Syntax (file-scoped namespaces, `record`, Pattern Matching, Collection Expressions, Primary Constructors), knappe Kommentare.
- Bei Mehrdeutigkeit **nachfragen statt raten**.
- Fachbegriffe korrigieren, wenn Martin sie falsch verwendet. Wo C# anders tickt als PowerShell, kurz darauf hinweisen.
- **Ein Task aus `TASKS.md` pro Session.** Vorher Task vorlesen, nachher Akzeptanzkriterien einzeln abhaken.
- **Tests vor Implementierung** bei allem mit Logik (Planer, Modelle, Reader).
- Keine neuen NuGet-Pakete ohne kurze Begründung. Weniger Pakete = kleinere EXE = weniger Angriffsfläche.
- **Session-Branches mit `git merge --no-ff` nach `main` mergen**, erst nach Martins Abnahme. Warum: Die Session bleibt als ein Merge-Commit sichtbar und lässt sich als Ganzes zurücknehmen (Anlass: B1–B5 wurden fast-forwarded).

## Das Problem

Hauling-Aufträge für Covalex sind oft **1 Abholort → n Ziele**. Jeder Container ist intern an Mission + Ziel gebunden. Der Frachtaufzug am Ziel nimmt nur passende Container und **verweigert die ganze Übergabe**, sobald ein fremder Container auf der Plattform liegt. Das Spiel zeigt nicht, welcher Container wohin gehört.

## Der Ansatz

**Nicht erkennen, sondern festlegen.** Vor dem Beladen wird bestimmt, welches Ziel in welchen Schiffsabschnitt kommt. Der Spieler lädt nach Plan, das Overlay hält die Zuordnung fest, am Ziel wird der Block abgehakt.

- **Input:** pro Mission: Ziel → Ware → SCU → maximale Kistengröße (1/2/4/8/16/24/32 SCU), wie im Vertrag; Kistenmix abgeleitet (gierig, größte zuerst), pro Item übersteuerbar (D23)
- **Verarbeitung:** Bin-Packing ohne Reihenfolge (D64): Ziel zusammenhalten, ein Ziel pro Rack, keine Kiste auf fremder Fracht, wenn vermeidbar. Die Route entscheidet der Spieler am Terminal; die App sagt nur, was auf wem liegt. Zellreihenfolge wählbar (`fillRows`, D88); optional Sektionen pro Ziel mit Lücken als Durchgang nach dem Planer (`grouping`, `sectionGap`, D89); optional seitenweise: Rackbreite in zwei Bahnen, erst eine Seite voll (`sides`, `sideOverflow`, D116); auf Schiffen mit Racks links und rechts erst alle Racks einer Seite, Mitte zuletzt (Seitengruppen vor D64, D117).
- **Output:** halbtransparentes Always-on-top-Overlay mit **Click-through als Modus** (Lock, D11), Schiff schematisch, farbige Blöcke pro Ziel mit Label („Riker · 12 SCU Titanium“), abhakbar.

**Routenplaner (Phase 13, D118, D119):** eine Schicht über den F3-Scans, der Klassik-Ablauf bleibt. Reiterleiste „Cargo | Plan“ unter der Kopfzeile (D120; „Plan“ ist der Routes-Reiter, im Code bleibt „Routes“); bei gewähltem Reiter „Plan“ kommt ein Angebot per F3 nicht in die Ladung, sonst wie heute, die Wahl steht in settings.json (`routes.tab`); abschaltbar per `routes.showPlanTab` (K13: aus = Overlay wie v0.7.0, Daten bleiben, eine laufende Route hält den Reiter sichtbar und sperrt den Schalter); jeder lesbare Scan schreibt Beobachtungen je Template nach `routes.json` neben plan.json (U3; Schlüssel mit Waren, T13.3; seit T13.6 Schema 3 mit `route` und `runs`), plan.json bleibt Schema 11. Beobachtungen werden Templates zugeordnet (Schlüssel, Waren, Bänder, Stopps, Orte, nie der Titeltext, D122); die Hafen-Matrix markiert beobachtete Kanten (●) und zeigt beobachtete Red-Wind-Rewards.
Hauling-Templates und Stationspositionen kommen aus dem Data-Release von `sc-cargoplan-shipdata` (Abschnitt `hauling` im Manifest, `docs/hauling-data-format.md`); fehlen sie, gibt es den Reiter ohne Templates. Erster Inhalt: die Hafen-Matrix (Pickup × Dropoff, T13.2); in den lokalen Stellar-Blöcken steht der Hub des Boards für die leere Pool-Seite (D121). Zweite Ansicht „Recipe“ (Umschalter in der Filterzeile, T13.3b, D123): Rezept des Hubs (`routes.hub`) fürs Schiff des Overlays, gierig Bulk → Direct → Smalls, höchstens 10 Verträge, Worst Case per `LoadPlanner.Lays` (First Fit des Planers, nie eine Summe), Rückwege je Ringstation als Liste; F3 auf ein Angebot nennt „fits as …“ oder „too big for …“ (immer gegen `routes.hub`). Dritte Ansicht „Loops“ (T13.4, D124): Kandidaten über alle Hubs – Ring je Stanton-Hub (Stationen = alles, was die Pools ziehen können, Rückfracht je Station), Direct-Lauf hin + zurück (immer 2 Landungen), LEO-Ring ab `routes.hub` nur aus beobachteten Kanten („needs scans at …“), Ring je Pyro-Station (nur Struktur, aUEC aus Beobachtung); Folge = kürzeste Rundreise (Gleichstand ≤ 0,1 Gm), ~aUEC/h mit `routes.times` (nur lange Sprünge > 10 Gm), Anreise als eigene Spalte; Rechnung im Hintergrund mit `FitCache`, Zeilenklick zeigt das Rezept des Hubs nur für die Sitzung. Route (T13.6, D125): „Start plan“ in der Filterzeile (Recipe, Loops) macht aus der zuletzt geklickten Loop-Zeile (sonst oberste mit Zahlen bzw. Ring des Hubs) eine Route mit einem Platzhalter je Rolle in `routes.json`, dann Reiter „Cargo“; dort ein grauer Block „Plan“ über der Legende (eine Zeile je Platzhalter, „End plan“, keine Kisten im Schiff); ein Accepted-Scan füllt den ersten offenen Platzhalter seines Templates (`Route.Fill`, `TemplateMatch`), sonst Extra; erfüllt wird aus dem Plan gelesen (Scan-Key der Mission), Undo öffnet ihn wieder; „Start plan“ übernimmt angenommene Covalex-Missionen der Ladung, die genau ein Platzhalter-Template treffen (`Route.Adopt`), der Rest wird Extra. Darüber die Stationsleiste (6b, D126): Start · Stationen in Flugfolge · Hub, je Stopp Abladen, gehaltene Verträge und freie Slots, Rückläufer mit Slot-Simulation auf dem echten Plan (`RouteProgress`, nur am Stopp der Leiste), ‹ › von Hand und mit dem Abhaken (Stand per Stationsname in `routes.json`, B18), „Finish plan“ am Hub schreibt `runs[]` (Σ aUEC, Zeit ab Abflug; Direct mit `direct`: Rang, Größe, Reward). Gemessene Zeiten (T13.6c, D127): eine Loop mit ≥ 3 Läufen desselben Schiffs rechnet ~aUEC/h mit dem Median ihrer letzten 7 Zeiten statt `routes.times` („measured 3× · 1 h 20 min“, ohne „~“), Schalter `routes.useMeasured` (Default an), darunter im Einstellungsfenster die Zahl gemessener Loops des Schiffs (`IMeasuredSummary`); ein kaputter Lauf in `runs[]` fällt allein mit Logzeile raus. Vierte Ansicht „Map“ (T13.7, D128): dieselben Matrixzellen unter denselben Filtern als gerichteter Graph über der Geometrie, polar um den Stern, Winkel und Radius maßstabsgetreu, dichte Knoten (Hub + L1 + L2) gespreizt; Knoten = Station oder „<Planet> (surface)“ (jeder andere Ort zum nächsten Planeten), Kante = Zelle bzw. Summe der Zellen ihrer Orte; gestrichelt = Pools, durchgezogen + Punkt = beobachtet, Dicke Σ aUEC in drei Stufen, Farbe höchster Rang; Klick auf Knoten = Fokus der Sitzung (ab dort und zurück voll, Rest 25 %), aktive Route in Violett #E040FB, `MapRouteBrush`, ΔE ≥ 20 zu jeder Rangfarbe (Verträge durchgezogen, Flugfolge gepunktet mit Halo, Nummern als Pillen, Extras gestrichelt, Rest ohne Fokus 25 %; Entwurf in Weiß, D128-Addendum); Rad = Zoom um den Cursor (0,5×–6×, nur Projektion; eine neue Größe behält den Zoom), Ziehen = Pan, Doppelklick = Fit. Eigener Plan (T13.7b, D129; aus einzelnen Missionen T13.7c, D130): Klick auf eine Kante öffnet ein Panel (oben rechts in der Karte, kein Popup) mit ihren Missionen, je Zeile [+] mit „fits“ / „likely doesn't fit at …“ / „different board“; Board = das von routes.hub (Stanton-Bereich + systemweit, Pyro `Solar`), Start = sein Hub; Stopps = Pickups ∪ Ziele, Folge berechnet (kürzeste Rundreise, Pickup vor Ziel, `Loops.Order` mit Regeln); Kapazität = First Fit an jedem Pickup mit dem, was an Bord ist (nicht passend: markiert, nicht gesperrt); Stationsklick nur Filter, darunter „Missions at <Station>“ mit [+]; Rechtsklick nimmt die letzte Mission der Kante zurück, Tooltip „k/n in plan“; Leiste unter der Karte mit Plan-Zeilen [−], Σ, Landungen, Kisten, Sprüngen, Peak, fits (Höhe `routes.mapLegendHeight`, Regler „Map legend height“, dann scrollt sie); „Start plan“ in Map macht eine Route `custom`; ein unterwegs angenommener Vertrag trägt `acceptAt` (jede Rolle, auch im LEO-Ring), die Stationsleiste listet ihn an seiner Station. Texte (U4): Route = „plan“, Ladeplan = „cargo“ („Discard cargo“, „No cargo“).
Kein Netzzugriff zur Laufzeit dafür, keine API-Calls; der Planer kennt keine Verfügbarkeit, Rewards nur aus Scan oder Template. Design: `docs/design/cargo-routes.md`.

## Domänenfakten

- **MISC Hull A:** 64 SCU, Spindel mit **4 Platten à 16 SCU**, getrennt beladbar (bestätigt). Rack = Ziel ist umsetzbar.
- **Lage:** 2 Seiten × 2 Ebenen, **nicht vorne→hinten**. Rack 1 = Backbord oben, Rack 2 = Backbord unten, Rack 3 = Steuerbord oben, Rack 4 = Steuerbord unten. Rack-Reihenfolge = Planungsreihenfolge, unabhängig von der Lage. Gestapelt wird **von der Spindel nach außen** (Rack 1/2 `+y`, Rack 3/4 `-y`); jedes Rack nennt seine Stapelachse im Schiffs-JSON (D26).
- **Raster:** jede Platte 4 × 2 × 2 Zellen (Length entlang der Spindel × Width quer × Stack weg von der Platte), 1 Zelle = 1 SCU = 1,25 m. Kisten in fester Orientierung: 1 = 1×1×1, 2 = 2×1×1, 4 = 2×2×1, 8 = 2×2×2, 16 = 4×2×2, 24 = 6×2×2, 32 = 8×2×2 (D57). Jede Mischung ≤ 16 passt in eine Platte, deshalb **kein 3D-Packer** (D9).
- Später: Cutlass Black, RAFT, Community-Beiträge für weitere Schiffe.
- Begriffe: **Rack** = Schiffsabschnitt (Platte), **Grid** = Zellraster eines Racks, **Cell** = 1 SCU, **Position** = Seite + Ebene (Spieler-Sprache), **Origin** = Min-Ecke des Racks in Schiffskoordinaten (x Bug, y Backbord, z oben, in Zellen; D14; Nullpunkt = der Datei, Holo und Umriss liegen unabhängig davon, D90), **Rotation** = optionale Drehung des Racks um seine Mitte (`[yaw, pitch, roll]` in Grad, D91), **gerade** = wo das Rack vor der Drehung liegt: dort rechnen Core und die Boxen der Szene ganzzahlig, nur `RackTransform` in der App kennt die Drehung, **Stop** = Zielhafen in Reihenfolge, **Placement** = Fracht → Rack.
- Star Citizen nutzt Easy Anti-Cheat. **Externes Fenster = unkritisch. Nichts in den Spielprozess injizieren, keine Hooks.** Das SteamVR-Overlay des VR-Modus bleibt ein eigener Prozess, der per IPC mit `vrserver` spricht (D131).

## Technische Entscheidungen

| Was | Entscheidung | Warum |
|---|---|---|
| Runtime | **.NET 10** (aktuelles LTS), SDK exakt gepinnt per `global.json` (`rollForward: disable`), Updates per Dependabot `dotnet-sdk` (D86) | Support bis 2028. .NET 8 läuft Nov 2026 aus. Self-contained: die Runtime des SDK liegt im ZIP, lokal = CI nur mit demselben SDK. |
| UI | **WPF** | Rahmenlose transparente Fenster seit 15 Jahren stabil, Win32-Handle direkt greifbar. WinUI 3 kann Transparenz schlecht, Avalonia bringt Cross-Platform, das wir nicht brauchen. |
| Schiffsansicht | **Ein `Viewport3D`**, `PerspectiveCamera` (FOV 40°), Text (Rack-Nummern, Tooltips) in einer 2D-Overlay-Ebene, `CameraMath` als einzige Projektion für Bild, Overlay und Hit-Test (D83, Phase 8) | Ortho pumpt beim Drehen (S8.0); eine Szene und eine Kamera statt zwei Zeichnern im Abgleich. |
| MVVM | **CommunityToolkit.Mvvm** | Source-Generatoren sparen Boilerplate (`[ObservableProperty]`, `[RelayCommand]`). Einziges UI-Paket. |
| JSON | `System.Text.Json` | Stdlib, kein Newtonsoft. |
| OCR | **RapidOcrNet** (PP-OCRv5 latin) auf ONNX Runtime 1.31.1 (explizit), SkiaSharp transitiv 3.x, in `CargoPlan.Ocr` (`net10.0`, ohne Windows-API); Modelle aus dem Paket als `None`-Items nach `models/v5/` neben der Exe, Lizenzen in `models/NOTICE.md` (D99) | Eigenes Lesen statt ContractTracker (A11-Exit, S10.0): 100 % der Lieferfelder bei 21:9, offline ≈ 1,2 s je Vertrag. Kein Download, kein Netz. Aufnahme: GDI `BitBlt` nur aufs ROI unter Per-Monitor-DPI im Capture-Thread, eigene Fenster über dem ROI für die Aufnahme per DWM-Cloak verborgen, je Owner-Kette nur der oberste (D100, B12); Engine wärmt nach dem ersten Frame vor, nur mit Scan-Taste, sonst beim ersten Scan (`ContractScanner`, D108). |
| Tests | **xUnit** + `AwesomeAssertions` | Standard im .NET-Ökosystem. AwesomeAssertions ist der Apache-2.0-Fork von FluentAssertions (ab v8 kommerziell lizenziert). |
| Click-through | Win32 `SetWindowLongPtrW` schaltet `WS_EX_TRANSPARENT` via `[LibraryImport]`, HWND aus `WindowInteropHelper`; `WS_EX_LAYERED` setzt WPF selbst (D11) | Keine Lib nötig. |
| Hotkeys | **Gepollt:** `GetAsyncKeyState` auf einem `DispatcherTimer` (33 ms), Flanke + exakte Modifier (`HotkeyPoller`), scharf nur mit SC oder CargoPlan vorne (D97); Ctrl/Alt/Win Pflicht außer bei F-Tasten und Numpad (`Num5` = `VK_NUMPAD5` oder `VK_CLEAR`, NumLock an/aus; Shift allein + Numpad abgelehnt, T14.3b), einziger Default Scan = F3 (D104); Loslass-Flanke nur für Aktionen, die sie anmelden (`placeVr`) | `RegisterHotKey` kommt mit SC vorne nie an; kein Hook (EAC), keine Lib. Die Taste erreicht auch das Spiel. |
| VR | **SteamVR-Overlay über OpenVR** `IVROverlay` als `VRApplication_Background` (startet SteamVR nie), Valves `ValveSoftware/openvr` v2.15.6 als Dateien in `App/Vr/OpenVR/` (BSD-3, byte-gleich, kein NuGet); **Windows.Graphics.Capture** aufs Overlay-Fenster (`WgcSource`, eigenes D3D11-Gerät per Vtable-COM `D3D11.cs`, Pool 2 × B8G8R8A8, Cursor an, Rahmen aus ab 20348 nach `RequestAccessAsync(Borderless)` mit 5 s Timeout, `MinUpdateInterval` 100 ms ab 26100), GPU-Kopie in eigene Textur → `SetOverlayTexture` (DirectX, Gamma, `IsPremultiplied`): echtes Alpha; Quelle und alle OpenVR-Aufrufe auf **einem** VR-Thread, Pool bei jedem Poll geleert, neuester Frame höchstens alle 100 ms hoch (D131 erlaubt 15, G3 von T14.2 nicht), Frames nur bei Änderung, ein Overlay `cargoplan.vr`, neue Fenstergröße = neue Capture-Session, Kante > 4096 px abgelehnt mit Notice; VR aus und App-Ende mit Re-Init (Shutdown, Init, Shutdown) gegen VRto3Ds Freeze (S14.7 G7); nur ab Windows 11 (`VrSupport`, darunter im Abschnitt „VR“ eine Zeile statt der Regler) (T14.7a, Pfad c); absolut in `TrackingUniverseSeated` relativ zum Kopf beim Recenter, Settings halten nur den Offset (`vr`), Yaw positiv = rechts; Recenter (Connect, `recenterVr`, `SeatedZeroPoseReset`) = Referenz-Yaw aus dem Kopf + Offset, Place (`placeVr` halten) = kopffest, beim Loslassen Yaw/Pitch in `vr`; an/aus = `vr.enabled` (`toggleVr`); VR-Hotkeys nur geschrieben, wenn gesetzt (T14.3b); Settings-Abschnitt „VR“ wirkt sofort (`VrChanged` → `Configure` auf dem VR-Thread, Lage aus dem Referenz-Yaw, kein Recenter), Schalter = `IsVrOn`, „Place in 3 s“ = `placeVr` halten und loslassen, Log beim Ziehen ≤ 1 Zeile/s (T14.4); Eingabe nur am Desktop-Fenster (D131) | Eigener Prozess, nichts im Spiel (EAC). `PrintWindow` (Pfad b, S14.0–T14.5) lieferte kein Alpha; WGC (S14.7): 100 % der Pixel ±1, Kopie 0,09 ms, Submit 0,02 ms, in Ruhe 0 Frames; Kante ≤ 4096 px; Quit nicht quittiert → SteamVR beendet die App nach ≈ 5 s. |
| Netz | **Drei Netzzugriffe, nur GET:** (1) `HoloSource` (App) lädt Schiffs-Hologramme per BCL-`HttpClient` aus dem Data-Release des **aktiven** Stands, `sc-cargoplan-shipdata/releases/download/<dataVersion>/<file>`; Liste, Länge und SHA aus dem `holo`-Abschnitt seines Manifests (lokal, kein Manifest-GET), `holo: null` oder unbekanntes Format = Umriss, 404 = Umriss ohne Notice; Schalter `downloadShipHolograms` (D63, D114); der Cache `holo\<dataVersion>\` behält nur den aktiven Stand (D95). (2) `UpdateService` (App) fragt einmal pro Start über Velopacks `GithubSource` die Release-Liste ab, ohne Pre-Releases (außer mit Dev-Schalter `--updates-prerelease`), Schalter `updates.checkOnStartup`; geladen wird erst auf Klick (D109). **Seit v0.6.0:** (3) `ShipDataSource` (App) fragt einmal pro Start nach dem Update-Check `…/releases/latest/download/manifest.json` aus `MRiediger/sc-cargoplan-shipdata` ab, Schalter `shipData.checkOnStartup`; auf Klick `ships.zip` aus dem Data-Release `ships-*`, geprüft und atomar nach `ships\<tag>\` im Datenordner (`ShipDataStore`, Core), übernommen per Neustart; auf demselben Klick die zwei Hauling-Dateien des Release, geprüft, ein Fehler kostet die Schiffe nicht (D112-Addendum T13.2); Dev-Build nur mit `--ship-data-source` (D111, D112). Der VR-Modus macht keinen Netzzugriff (D131). | Hologramme stammen aus CIG-Modellen und müssen zurückziehbar sein: eigenes Daten-Release statt ZIP oder Repo. Jeder weitere Netzzugriff braucht einen eigenen D-Eintrag. Nicht die App, sondern der Build: `tools/fetch-ship-data.ps1` lädt einmal den gepinnten Data-Release als Baseline (D113). |
| Distribution | `build/publish.ps1 -Version` → App + Cli self-contained `win-x64` in **einem Ordner** (`out/publish/SC-CargoPlan`, 229 MiB, 394 Dateien inkl. `ship-data/` (gepinnter Data-Release, D113), `models/`, `openvr_api.dll` + `openvr\LICENSE.txt` und Windows-SDK-Projektion; Stand v0.9.0), dann `vpk pack` (Version aus der `Velopack`-PackageReference, `out/tools/`) → **Velopack-Portable-ZIP** `SC-CargoPlan-v<v>-win-x64.zip` mit SHA256 (Stub `SC-CargoPlan.exe`, `Update.exe`, App in `current\`, kein Wurzelordner; 0.9.x lokal 90,3 MB, v0.4.0 85,2 MB, v0.5.1 92,2 MB, v0.6.0 92,3 MiB, Delta von v0.5.1 0,85 MB, v0.7.0 92,3 MiB, Delta von v0.6.0 0,65 MB, v0.8.0 92,7 MiB (+0,43 MB, Hauling-Dateien und Plan-Reiter), Delta von v0.7.0 1,30 MB, v0.9.0 99,9 MiB (+7,6 MB gegen v0.8.0, OpenVR und Windows-SDK-Projektion `Microsoft.Windows.SDK.NET.dll`), Delta von v0.8.0 8,3 MB einmalig) + Feed (`releases.win.json`, Full-, Delta-nupkg) in `out/release/`, Layout-Prüfung `check-portable.ps1`; kein Single-File, kein pubxml, keine Setup.exe, Satellites nur `en` (D46, D48, D49, D50, D99, D109). Dazu die **Linux-CLI** `SC-CargoPlan-Cli-v<v>-linux-x64.tar.gz` mit SHA256: Cli self-contained `linux-x64` nach `out/publish/linux/SC-CargoPlan-Cli`, gepackt mit Windows-bsdtar über eine mtree-Liste (sonst fehlt `+x`), geprüft von `check-cli-tarball.ps1`; kein Overlay, kein Velopack, kein Datenupdate (66,7 MB, 328 Dateien, Stand v0.9.0; erstes Release mit Tarball war v0.7.0, D115) | Nutzer sollen nichts installieren müssen; Hauler haben .NET 8, nicht 10. WPF kann nicht getrimmt werden. |
| CI/CD | GitHub Actions, Matrix `ubuntu-latest` + `windows-latest` (App-Tests und `dotnet format` nur unter Windows, D12), Release bei Git-Tag; Job `cli-linux` startet den Linux-CLI-Tarball des Windows-Jobs auf `ubuntu-latest` (Artefakt 1 Tag, `upload-artifact@v7`/`download-artifact@v8`, D115) | Niemand baut von Hand; Ubuntu deckt Pfadtrenner und Kultur für Core, Import, Cli ab. |
| Lizenz | **MIT** | Maximale Verbreitung. |

**Kernregel:** `CargoPlan.Core` referenziert **nichts** aus WPF oder Windows-APIs. UI und Import referenzieren Core, nie umgekehrt. Warum: Planer bleibt testbar und tauschbar. Ebenso enthält `CargoPlan.Ocr` keine Windows-API: Bildschirmaufnahme und Fenstersuche (Win32) gehören in die App (`App/Win32`), Ocr bekommt nur das Bild (D99).

## Projektstruktur (Soll)

```
sc-cargoplan/
├── CLAUDE.md · TASKS.md · README.md · LICENSE · CONTRIBUTING.md · SECURITY.md
├── SC-CargoPlan.sln
├── Directory.Build.props          # gemeinsame Settings: LangVersion, Nullable, TreatWarningsAsErrors, Version, Metadaten
├── build/
│   ├── publish.ps1                # Publish nach out/publish, vpk pack, Release-Dateien nach out/release (D48, D49, D109)
│   ├── check-portable.ps1         # Layout-Prüfung des Portable-ZIPs: current\ = Publish-Ordner, ships, PDBs, Version (D109)
│   └── check-cli-tarball.ps1      # Prüfung des Linux-CLI-Tarballs: Dateien = Publish-Ordner, Modi, NOTICE, Version, Pin (D115)
├── build/ship-data.json           # Pin des Data-Release (`ships-YYYY.MM[.N]`), Bump je App-Release (D113)
├── .ship-data/                    # gitignored: der gepinnte Release, vom Build geholt und geprüft; `current` nennt den Ordner (D113)
├── tools/fetch-ship-data.ps1      # holt den Pin aus sc-cargoplan-shipdata, prüft jede Datei gegen das Manifest (PS 5.1 + 7); der Build ruft es einmal (D113)
├── src/
│   ├── CargoPlan.Core/            # net10.0 – Modelle, Planer, Ship-Loader (liest ships/ und outlines.json des aktiven Datenstands; Baseline = `ship-data\` neben der Exe mit Manifest, `ActiveShipData.ReadBaseline`, D113); csproj-Target holt die Baseline beim Build, Holo-Leser SCH2 (D63), `ShipData/`: Tag, Manifest-Leser (inkl. `holo`-Abschnitt → `HoloOffer`, D114), `ShipDataStore` (aktiver Stand, Install, Aufräumen; kein Netz, D112); `Routing/`: Titel-Enums, Beobachtungen + `routes.json` (T13.1), Hauling-Loader (`HaulingFiles`, Templates + Positionen des aktiven Stands, Manifest-Abschnitt `hauling` → `HaulingOffer`), `BoardHubs` (D121), `PlaceNames` (Ordnung Hubs → L-Stationen je Planet → Rest, Kurznamen `HUR-L1`), `RouteFilter` (Default Stanton/stellar), `PortMatrix` (T13.2), `Board` (Board eines Hubs, `Matchable`), `Positions.Resolve` (B1-Schlüssel gegen Name, Name ohne L-Code, `contractNames`), `TemplateMatch` (D122), `ObservedEdges` (T13.3), `ContractorSystems` (Auftraggeber → System, eine Tabelle); `Recipe` (Rezept je Hub fürs Schiff, Prüfung per `LoadPlanner.Lays`) und `RecipeFit` (fits / too big beim Offer-Scan, D123); `Loops` + `LoopCandidate` (Loop-Ranking, D124) und `FitCache` (Antworten des First Fit über Läufe); `Route` + `Placeholder` + `Route.Fill` (Route aus einer Loop, Füllen per Accepted-Scan, D125), `RouteProgress` (Stopps, Abladen, Slots, Rückläufer-Simulation, D126), `RouteRun` (abgeschlossene Route, Direct mit `DirectContract`) und `RouteFileDto` (routes.json Schema 3, Läufe einzeln gelesen, `at` per Stationsname, B18); `MeasuredTimes` + `LoopKey` (gemessene Loop-Zeiten je Schiff, D127); `MapNodes`, `MapLayout`, `RouteMap` + `MapGeometry`, `MapPlan` (Route und Entwurf auf der Karte, Extras) (Karte: Knoten, Layout, Graph aus der Matrix, Hit-Test, T13.7, D128); `CustomPlan` (eigener Plan aus einzelnen Missionen eines Boards, Folge mit Pickup vor Ziel, Peak und First Fit, `Loops.Custom` für die Kennzahlen, T13.7b/c, D129, D130); `Text/`: `DestinationNames` (B1) und `OcrText.AnchorForm`, seit T13.3 in Core
│   ├── CargoPlan.Import/          # net10.0 – Contracts/: Vertragstext → `ScannedContract` mit Inhaltsschlüssel (D101)
│   ├── CargoPlan.Ocr/             # net10.0 – Vertrag aus einem Bild lesen: ROI, up2-gray, RapidOcrNet, Lesereihenfolge (D99); keine Windows-API; NOTICE.md → models/NOTICE.md
│   ├── CargoPlan.Cli/             # net10.0 – Plan im Terminal ausgeben (Debugging ohne UI), `scan <png>`, `ships --version`
│   └── CargoPlan.App/             # net10.0-windows10.0.26100.0 (ab 19041, WGC-Projektion, T14.7a), WPF – Overlay, ViewModels, Settings (Schema 3, Migration D105, unbekannte Abschnitte bleiben und `vr` nur wenn gesetzt, T14.3a), Win32-Interop (inkl. Fenstersuche und Bildschirmaufnahme), Scan (`Scanning/`: Aufnahme D100, `ScanIntake` mit zweiter Lesung bei Verdacht und `scans.log` D103, `ScanRunner` für Hotkey und Editor-Button mit Notice je Ergebnis D104, `ScanPictures` für `--keep-scans` D108), Holo-Download aus dem Data-Release des aktiven Stands und Cache `holo\<dataVersion>\` (`HoloSource`, Netzzugriff 1, D63, D114), `Program.Main` mit `VelopackApp.Run()` zuerst und `Updates/` (Check nach dem ersten Frame, `UpdateGate` ohne Velopack, Netzzugriff 2, D109), `ShipData/` (`ShipDataGate`, `ShipDataSource`, Netzzugriff 3, Neustart nach dem Install, D112), `Routing/` (Plan-Reiter `RoutesViewModel`, `ActiveRouteViewModel` für Block, Stationsleiste und Füllen der Route, `RoutesBook` als einziger Schreiber von routes.json, `RoleText`, `RouteMapView` + `MapScene` für die Karte, T13.2–T13.7), `Vr/` (VR-Modus, D131: `OpenVrSession` mit Re-Init, `VrOverlayHost` (ein Overlay, Textur), Feed: `VrFeed` (Pump auf dem VR-Thread), `IVrFrameSource` + `WgcSource` (Windows.Graphics.Capture), `D3D11` (Vtable-COM), `VrSupport` (ab Windows 11), `VrMirror` (ein Fenster gespiegelt), Placement; Phase 14, T14.7a) mit `Vr/OpenVR/` (Valves `openvr_api.cs`, `openvr_api.dll`, `LICENSE` v2.15.6, byte-gleich, `-text` in `.gitattributes`, `generated_code` in `.editorconfig`)
├── tests/
│   ├── CargoPlan.Core.Tests/      # Fixtures/, FrozenShips/ (A10)
│   ├── CargoPlan.Import.Tests/    # Fixtures/RawText: echte Vertragstexte (CIG-Material nur als Text)
│   ├── CargoPlan.App.Tests/       # läuft nur unter Windows (D12), WPF nur über Sta.Run (A12)
│   └── CargoPlan.Ocr.Tests/       # läuft nur unter Windows (D12-Muster, Schrift der Testbilder)
├── docs/
│   ├── decisions.md               # D1…, nummeriert, mit Addenda
│   ├── tasks-archive/             # Geschichte: abgeschlossene Phasen, Releases, Sessions aus TASKS.md, wortgleich (K11); Index und Lehren in TASKS.md
│   ├── design/                    # Entwürfe vor einer Phase, Stand ihres Datums (cargo-routes.md: Phase 13, vr-overlay.md: Phase 14); D-Einträge gehen vor
│   ├── mission-format.md · plan-format.md · settings-format.md · ship-format.md · holo-format.md · hauling-data-format.md · routes-format.md
│   ├── update-testing.md          # Entwickler: lokaler Feed, --updates-prerelease, Release-Dateien, 10er-Fenster (D109)
│   ├── release-notes/             # je Release, Geschichte: nie nachträglich ändern
│   ├── review/                    # Repo-Durchsichten (2026-11-pre-p10)
│   ├── nexus/                     # Nexus-Seite, Checkliste, Staff-Anfrage
│   ├── shots/                     # SHOTLIST.md + Pläne für Screenshots
│   └── images/
└── .github/
    ├── dependabot.yml             # nuget + github-actions, je eine Gruppe, monatlich (D51)
    ├── PULL_REQUEST_TEMPLATE.md
    ├── ISSUE_TEMPLATE/            # bug, ship, feature + config (keine leeren Issues, Fragen → Discussions)
    └── workflows/
        ├── ci.yml                 # build + test bei jedem Push/PR
        └── release.yml            # publish + GitHub Release bei Tag v*
```

## Befehle

```powershell
dotnet build                                   # alles kompilieren
dotnet test                                    # alle Tests
dotnet test tests/CargoPlan.Core.Tests -p:RunSettingsFilePath= --filter Category=Exhaustive   # Layout-Vollprüfung (~9 min), nicht im Standardlauf
dotnet test tests/CargoPlan.Core.Tests -p:RunSettingsFilePath= --filter Category=Slow         # große Pläne (Stresslast, Freelancer; < 1 s seit D64), nicht im Standardlauf, CI eigener Schritt
dotnet test tests/CargoPlan.Core.Tests -c Release -p:RunSettingsFilePath= --filter Category=Timing --logger "console;verbosity=detailed"   # Kosten je Verschiebe-Stufe als Tabelle (D65), nur von Hand
dotnet test tests/CargoPlan.Core.Tests -c Release -p:RunSettingsFilePath= --filter FullyQualifiedName~RecipeTimingTests --logger "console;verbosity=detailed"   # Rezept des Everus-Boards je Schiff (Hull A/B/C) mit Laufzeit und Rollen als Tabelle, gegen den Pin (T13.3b, D123), nur von Hand
dotnet test tests/CargoPlan.Core.Tests -c Release -p:RunSettingsFilePath= --filter FullyQualifiedName~LoopsTimingTests --logger "console;verbosity=detailed"   # alle Loops (Stanton + Pyro) je Schiff (Hull A/B/C) mit erstem Lauf, Median und zweitem Lauf mit FitCache, gegen den Pin (T13.4, D124, Budget 200 ms), dazu `Loops.Rank` mit gemessenen Zeiten (T13.6c, D127, Budget 1 ms), nur von Hand
dotnet test tests/CargoPlan.Core.Tests -c Release -p:RunSettingsFilePath= --filter FullyQualifiedName~RouteProgressTimingTests --logger "console;verbosity=detailed"   # Stationsleiste je Stopp des Everus-Rings (Hull B, Worst Case an Bord) mit erstem Aufruf und Median, gegen den Pin (T13.6, D126), nur von Hand
dotnet test tests/CargoPlan.App.Tests -c Release -p:RunSettingsFilePath= --filter FullyQualifiedName~RouteMapTimingTests --logger "console;verbosity=detailed"   # Karte des Pins (Stanton, Pyro): Aufbau (erster und Median) und Zeit je Rad-Raste als Tabelle (T13.7, D128, Budget Stanton 50 ms, Pyro 20 ms, Raste 5 ms), nur von Hand
dotnet test tests/CargoPlan.App.Tests -c Release -p:RunSettingsFilePath= --filter Category=Timing --logger "console;verbosity=detailed"    # Speicher je Schnappschuss, Undo/Redo-Dauer (D74), Renderzeit Schraffur (D29), Hit-Test auf gedrehten Racks (D91), nur von Hand
dotnet test tests/CargoPlan.App.Tests -c Release -p:RunSettingsFilePath= --filter FullyQualifiedName~ShipPictureTests     # jedes Schiff pixelweise gegen eine Baseline, auch mit Ladung (~3,5 min, 1381 Bilder inkl. Draufsicht für den Kontaktabzug, D90, D91, D92), nur von Hand; Env: CARGOPLAN_PICTURES_OUT, CARGOPLAN_HOLO_FOLDER, optional CARGOPLAN_PICTURES_BASELINE, CARGOPLAN_PICTURES_EXPECTED, CARGOPLAN_SHIP_DATA (anderer Datenstand im Download-Layout statt der Baseline, D113)
dotnet run --project src/CargoPlan.App         # Overlay starten
dotnet run --project src/CargoPlan.App -- --plan tests/CargoPlan.Core.Tests/Fixtures/Plans/split_and_shared.json
dotnet run --project src/CargoPlan.Cli -- plan tests/CargoPlan.Core.Tests/Fixtures/example_missions.json
dotnet run --project src/CargoPlan.App -- --data-dir <voller Pfad>   # alle Dateien des Laufs (Settings, Plan, Logs, Holo-Cache) in diesem Ordner statt im Profil; für Gate- und Testläufe (T10.4a)
dotnet run --project src/CargoPlan.Cli -- scan <screenshot.png>   # Vertrag aus einem Fenster-Screenshot lesen: Rohtext, dann geparster Vertrag mit Inhaltsschlüssel nach stdout, Stufenzeiten nach stderr (D99, D101)
dotnet test tests/CargoPlan.Import.Tests -c Release -p:RunSettingsFilePath= --filter FullyQualifiedName~OcrSampleTests   # echte Aufnahmen aus S10.0 durch OCR und Parser gegen truth.json: Lieferungen, Pickup, Max, Reward, Ansicht, Schlüssel je Paar (~1 min), nur von Hand; Env: CARGOPLAN_OCR_SAMPLES (sc-ocr-samples, CIG-Material, nie ins Repo), CARGOPLAN_OCR_OUT
dotnet test tests/CargoPlan.Import.Tests -c Release -p:RunSettingsFilePath= --filter FullyQualifiedName~ScanProbeLogTests --logger "console;verbosity=detailed"   # jeden Rohtext eines scan-probe.log durch den Parser, strukturelle Asserts, Zahlen je Schlüssel im Output (T10.2a), nur von Hand; Env: CARGOPLAN_SCAN_PROBE_LOG (CIG-Material, nie ins Repo)
dotnet test tests/CargoPlan.Import.Tests -c Release -p:RunSettingsFilePath= --filter FullyQualifiedName~ScansLogMatchTests --logger "console;verbosity=detailed"   # jeden Rohtext eines scans.log beobachten, falten und gegen den Pin matchen, Quote je Scan und je Eintrag im Output (T13.3, D122), nur von Hand; Env: CARGOPLAN_SCANS_LOG (CIG-Material, nie ins Repo)
dotnet test tests/CargoPlan.Ocr.Tests -c Release -p:RunSettingsFilePath= --filter FullyQualifiedName~OcrMemoryTests --logger "console;verbosity=detailed"   # Speicher über 100 Lesevorgänge, nur von Hand; Env: CARGOPLAN_OCR_SAMPLES
dotnet run --project src/CargoPlan.App -c Release -- --scan-probe [N] [--scan-probe-images]   # Overlay + Scan-Probe: F8 = 1 Scan, F9 = N Scans (Default 100); scan-probe.log + scan-probe\*.png neben cargoplan.log (CIG-Material, nie ins Repo); Env optional CARGOPLAN_SC_CAPTURE_PROCESS = anderes Fenster für einen Probelauf ohne SC
dotnet run --project src/CargoPlan.App -c Release -- --keep-scans   # Overlay wie immer, jede Aufnahme von F3/Scan-Button als PNG nach scans\ neben plan.json (die letzten 20, Name Zeit-Ansicht-Ergebnis, auch bei „No contract in frame“), Name am Ende der Ergebniszeile in scans.log; für Bug-Reports anderer Auflösungen (D108, CIG-Material, nie ins Repo)
dotnet run --project src/CargoPlan.App -c Release -- --log-input   # Overlay wie immer, dazu WM_ACTIVATE/WM_MOUSEACTIVATE/WM_CAPTURECHANGED, Taste, Rad und WPF-Capture je Zeile mit Vordergrund und Ex-Style nach cargoplan.log (T13.3a, Scroll-Check über dem Spiel)
dotnet run --project src/CargoPlan.App -c Release -- --log-lock   # Overlay wie immer, dazu je Änderung Vordergrundprozess, Cursor-`flags` und `hCursor` (Hex), Klemm-Rechteck (`clip`) und Auto-Lock als Zeile `Lock:` nach cargoplan.log, dazu `pos=(x,y)` höchstens 1/s nach einer Bewegung (K15 Schritt 0/0b, Messung in VR); nur lesend
dotnet run --project src/CargoPlan.App -c Release -- --measure-frames vr --over-game   # G3 des VR-Feeds: hull_c-Szene mit dem Feed auf dem Messfenster wie S14.0, VR an nach dem ersten Frame; abwechselnd mit `--measure-frames hull_c --over-game` (5 Runden, Median, `vr` ≤ `hull_c` + 2 pp); SteamVR muss laufen, sonst „VR NOT CONNECTED“ und Exit 1; Zeilen `feed:` in cargoplan.log (T14.2, E4)
dotnet run --project src/CargoPlan.App -c Release -- --measure-frames <ziel> --over-game [--scan-load]   # Frame-Zeit über dem Spiel (D83) mit vorgewärmter Engine; Ziel `routes` = Hafen-Matrix des Plan-Reiters, scrollt statt Kamera (T13.2); Ziel `map` = Karte des Plan-Reiters, zoomt und schiebt (T13.7); --scan-load scannt während der 30 s in Schleife; measure-frames.log neben der Exe
dotnet test tests/CargoPlan.App.Tests -c Release -p:RunSettingsFilePath= --filter FullyQualifiedName~OverlayCaptureTests   # eigenes Fenster über dem ROI je Capture-Variante (D100), SC muss laufen, nur von Hand; Env: CARGOPLAN_SC_CAPTURE (Ausgabeordner außerhalb des Repos), optional CARGOPLAN_SC_CAPTURE_PROCESS
./tools/fetch-ship-data.ps1 -ReadableSchemaVersions 4,5,6   # gepinnten Data-Release nach .ship-data/<tag>/ holen und prüfen; macht der Build selbst, wenn er fehlt (D113); Racks, Umrisse, Anker baut die Pipeline (sc-cargoplan-shipdata)
./build/publish.ps1 -Version 0.1.0 [-DeltaBase github|<full.nupkg>]   # App + Cli nach out/publish/SC-CargoPlan, vpk pack, Portable-ZIP + SHA256 + Feed nach out/release, Layout-Prüfung (D48, D49, D109), dann Linux-CLI-Tarball + SHA256 mit Prüfung (D115); Reihenfolge im Skript nicht ändern
dotnet run --project src/CargoPlan.App -- --updates-source <voller Pfad> | --updates-prerelease   # Update-Check gegen einen lokalen Feed bzw. mit GitHub-Pre-Releases (D109), nur für Gates; docs/update-testing.md
dotnet run --project src/CargoPlan.App -- --data-dir <voller Pfad> --ship-data-source <voller Pfad | https://github.com/<owner>/<repo>>   # Schiffsdaten-Check gegen einen Ordner (manifest.json + ships.zip) oder ein anderes Repo; Dev-Build prüft nur so (D112); docs/update-testing.md
dotnet run --project src/CargoPlan.Cli -- ships --version [--data-dir <voller Pfad>]   # aktiver Schiffsdatenstand: Tag, baseline/downloaded, Ordner (T12.3)
dotnet run --project src/CargoPlan.Cli -- --version
```

## Anti-Patterns – wovor Claude Code sich schützen soll

| # | Stichwort | Regel |
|---|---|---|
| A1 | **Grep-first** | Vor jedem neuen Typ, jeder Methode, jeder Datei: `Grep` nach dem Namen **und nach Synonymen des Zwecks** (`Render`, `Format`, `Print`…). Treffer ⇒ Ist-Zustand melden und stoppen, nicht daneben neu bauen. Der Compiler fängt nur exakte Doppelnamen im selben Namespace. |
| A2 | Rück-Sweep | Neue Hausregel gelernt ⇒ Grep über den Bestand als eigener Mini-Task, nicht nur in künftigen Code anwenden. |
| A3 | Confident Hallucination | P/Invoke-Signaturen, NuGet-APIs, Attribute (`[LibraryImport]`, `[ObservableProperty]`, STJ-Generatoren) **gegen aktuelle Doku prüfen**, Quelle als Kommentar an die Stelle. Gedächtnis reicht nicht. |
| A4 | YAGNI / Minimal zuerst | Kein Interface ohne zweite Implementierung, kein DI-Container ohne Bedarf, keine Abstraktion „für später“. Erst die kleinste lauffähige Version, dann erweitern. |
| A5 | Sycophancy | Jede Architekturentscheidung mit mindestens einem Gegenargument. Martin ist C#-Einsteiger und kann nur abwägen, was er sieht. |
| A6 | Defensiv nur an Grenzen | Grenzen: JSON-Laden, SQLite-Reader, Win32-Calls, Nutzereingaben. Innen (Core) sind Records validiert – kein Null-Check-Teppich. |
| A7 | Plan-Mode-Stopp | Task berührt ≥ 3 Dateien ⇒ erst Plan vorlegen, dann auf wörtliche **„Freigabe“** warten. Ein Neustart des Plan Mode hebt eine ausstehende Freigabe nicht auf. |
| A8 | Stille Annahmen | Fragen statt raten. |
| A9 | **Renderer-Flicken** | Kommt ein neues Darstellungselement, wird die Renderarchitektur neu entschieden – nicht das Element in die bestehende eingepasst. Zwei Renderer für ein Bild sind ein Provisorium, kein Entwurf (Anlass: Holo-Kulisse hinter dem 2D-Painter, D83). |
| A10 | **Fixture-Kopplung** | Mechanik-Tests (Treffertest, Drag, Szene, Kamera, Planer, Importskripte) laden Schiffe aus dem Test-Ordner (`tests/CargoPlan.Core.Tests/FrozenShips`, `TestPlans.HullA()`, `FrozenShips.Load`), **nie aus den ausgelieferten Daten** (`ship-data\`, D113). Datentests prüfen die Baseline selbst. Sonst bricht der nächste Datenimport UI-Tests, ohne dass die App einen Fehler hat (Anlass: D92, 70 Tests). |
| A11 | **Fremdquelle mit Exit-Plan** | Eine fremde Datenquelle ohne Lizenz und ohne Ansprechpartner kommt nur mit Exit-Plan ins Projekt (Anlass: ContractTracker, closed source, Autor nicht erreichbar; Ausbau quer durch Planer und Plan-Schema, S10.0). |
| A12 | **WPF in Tests** | WPF-Elemente in Tests nur über `Sta.Run`. Der Testprozess rendert nur in Software (`Sta.RenderInSoftware`, D98), kein Test schaltet das zurück oder setzt `RenderMode` pro Fenster. Eine GPU macht lokal sonst andere Tests als CI (Anlass: B11, Deadlock in `d3d9` in 5 von 10 Läufen). |
| A13 | **Notice-Zeile mit mehreren Schreibern** | Wer eine Notice-Quelle setzt oder löscht, grept alle Schreiber dieser Quelle (`SetNotice(NoticeSource.X`) und testet ihr Zusammenspiel: Fehler dürfen verschwinden, Hinweise müssen stehen bleiben. Billiger als jede Upgrade-Probe (Anlass: B14, B13 baute das Löschen nach dem Speichern, T10.4b das Setzen des Konvertierungshinweises, ohne gemeinsamen Test; die Notice stand 500 ms). |
| A14 | **Velopack zuerst** | `VelopackApp.Build().Run()` ist die erste Zeile in `Program.Main`. Code davor läuft bei jedem Install- und Update-Hook (`--veloapp-*`) erneut, und Velopack beendet den Prozess in diesen Fällen innerhalb von `Run()` (D109, S11.0 G4). |

## NIEMALS

- `catch { }` oder `catch (Exception) { }` ohne Logging/Rethrow (stille Fehler)
- `.Result` / `.Wait()` / `GetAwaiter().GetResult()` im UI-Thread (Deadlock in WPF)
- `async void` außer bei Event-Handlern
- Magic Numbers für Win32 – jede Konstante benannt (`WS_EX_TRANSPARENT = 0x20`)
- `Console.WriteLine` in Core/App (nur in `CargoPlan.Cli`)
- Hardcoded Pfade, Hotkeys, Farben – gehört in `settings.json` oder eine zentrale Konstanten-Datei
- `TODO` ohne Issue-Nummer
- Planungslogik in Views oder ViewModels
- Einen Parameter streichen, ohne jede Aufrufstelle anzusehen: ein übrig gebliebenes int-Literal `0` wandelt sich still in jedes Enum (T10.4b: 33 Watermark-Aufrufe wären in `FillRows` gerutscht)

## IMMER

- `Nullable` enabled, Warnungen sind Fehler (steht in `Directory.Build.props`)
- Records immutable, Änderung via `with`
- Externe Library-Aufrufe gegen aktuelle Doku verifiziert (A3)
- Entscheidungen mit Alternativen in `docs/decisions.md` festhalten – nummeriert, je 5–10 Zeilen: Kontext, Entscheidung, Gegenargument, Konsequenz

## Kommunikation mit Martin

- Deutsch, prägnant, Markdown mit fetten Schlüsselbegriffen, Trade-offs statt nur Lösungen
- **Abweichungen vom Task-Text in der Planphase nie als „Martins Entscheidung“ etikettieren.** Korrektes Label: „Präzisierung in der Planphase, ratifiziert durch Freigabe“ (nie „Abweichung“), auch im Commit – **auch für Präzisierungen, die Martin selbst gewählt hat** (Startprompt, Antwort auf eine Rückfrage): in Plan, TASKS.md und Commit-Body ein Label für alle Punkte.
- Niemals ungefragt Framework-Wechsel, „neuere Library“ oder Cross-Platform vorschlagen – Stack ist gesetzt, Änderung nur per Eintrag in `docs/decisions.md` nach Diskussion.

## Definition of Done (jeder Task)

1. Akzeptanzkriterien aus `TASKS.md` erfüllt und einzeln vorgeführt.
2. Unmittelbar vor der Fertig-Meldung `dotnet build` und `dotnet test`
   komplett ausführen und die Zusammenfassung der Ausgabe wörtlich zitieren
   (Warnungen: 0, Tests: bestanden/gesamt). Keine Fertig-Meldung ohne
   diesen Nachweis aus demselben Durchlauf.
3. `dotnet build` ohne Warnungen (`TreatWarningsAsErrors`), `dotnet test` grün.
4. Martin hat jede neue Datei einmal erklärt bekommen (Zweck, Kernidee, nicht Zeile für Zeile).
5. Task in `TASKS.md` auf `[x]`, Commit mit Task-Prefix (`T2.1: ...`), englische Message.