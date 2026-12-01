# TASKS – SC-CargoPlan

Regeln: **ein Task pro Session**, Reihenfolge einhalten. Jeder Task hat eine „Warum“-Zeile und prüfbare Akzeptanzkriterien. Erledigt → `[x]`.
Abgeschlossenes wandert mit dem Schließen ins Archiv: die Abschluss-Session verschiebt ihren Abschnitt (Phase, Release oder Session) wortgleich nach `docs/tasks-archive/` und setzt eine Index-Zeile unter „Geschichte (Archiv)“ (K11).

Session-Start-Prompt für Claude Code:
> Lies CLAUDE.md und TASKS.md; die Archivdatei einer Phase nur, wenn der Task darauf verweist. Wir machen Task **Tx.y**. Fass den Task zusammen, dann los.

Schiffsdaten: die Pipeline (Racks, Umrisse, Holos, Data-Release `ships-*`) lebt in [`sc-cargoplan-shipdata`](https://github.com/MRiediger/sc-cargoplan-shipdata) (D111); deren `TASKS.md` ist der Einstieg für Pipeline-Tasks. Die App-Seite ist Phase 12 ([Archiv](docs/tasks-archive/phase-12-ship-data.md)).

---

## Geschichte (Archiv)

Abgeschlossene Phasen, Releases und Sessions, wortgleich verschoben (K11). Zeitraum aus Überschriften und Commits; D = D-Nummern der Überschrift und die, die in TASKS.md in diesem Abschnitt zuerst vorkommen.

| Abschnitt | Zeitraum | D | Archiv |
|---|---|---|---|
| Phase 0 – Fundament | 16.10.2026 | D1–D4 | [phase-00-fundament.md](docs/tasks-archive/phase-00-fundament.md) |
| Phase 1 – Datenmodell (Core) | 16.–17.10.2026 | D7, D9 | [phase-01-datenmodell.md](docs/tasks-archive/phase-01-datenmodell.md) |
| Phase 2 – Verteilalgorithmus | 17.–18.10.2026 | D6, D8, D10 | [phase-02-verteilalgorithmus.md](docs/tasks-archive/phase-02-verteilalgorithmus.md) |
| Phase 3 – Overlay (WPF) | 18.–19.10.2026 | D11–D27 | [phase-03-overlay.md](docs/tasks-archive/phase-03-overlay.md) |
| Phase 4 – Settings & Konfiguration | 19.–20.10.2026 | D28–D36 | [phase-04-settings.md](docs/tasks-archive/phase-04-settings.md) |
| Phase 5 – Import aus ContractTracker V2 | 20.–21.10.2026 | D37–D42, D44 | [phase-05-import-contracttracker.md](docs/tasks-archive/phase-05-import-contracttracker.md) |
| Phase 6 – Release | 21.–22.10.2026 | D45–D52, D87 | [phase-06-release.md](docs/tasks-archive/phase-06-release.md) |
| Phase 7 – Schiffe vor Nexus | 22.–27.10.2026 | D53–D64, D66, D68–D69, D83 | [phase-07-schiffe.md](docs/tasks-archive/phase-07-schiffe.md) |
| Bugfix B1–B6 (Planregeln) | 24.–25.10.2026 | D5, D65 | [bugfix-b1-b6-plan-rules.md](docs/tasks-archive/bugfix-b1-b6-plan-rules.md) |
| Backlog-Session K1–K7 | 25.–26.10.2026 | D67, D70–D80 | [backlog-session-k1-k7.md](docs/tasks-archive/backlog-session-k1-k7.md) |
| Bugfix Sync-Gone (S1) | 29.10.2026 | D43, D81–D82 | [bugfix-sync-gone.md](docs/tasks-archive/bugfix-sync-gone.md) |
| Bugfix Sync-Net (N1) | 29.10.2026 | D82 | [bugfix-sync-net.md](docs/tasks-archive/bugfix-sync-net.md) |
| Bugfix Holo-Pump (P1) | 30.10.2026 | D76 | [bugfix-holo-pump.md](docs/tasks-archive/bugfix-holo-pump.md) |
| Phase 8 – 3D-Schiffsansicht | 30.–31.10.2026 | D83–D84 | [phase-08-3d-view.md](docs/tasks-archive/phase-08-3d-view.md) |
| Phase 9 – Release | 31.10.–02.11.2026 | D85–D86, D94 | [phase-09-release.md](docs/tasks-archive/phase-09-release.md) |
| Bugfix B7 SDK-Pinnung | 02.11.2026 | D86 | [bugfix-b7-sdk-pin.md](docs/tasks-archive/bugfix-b7-sdk-pin.md) |
| K9 Sektionen pro Ziel | 05.11.2026 | D88–D89 | [k9-sections.md](docs/tasks-archive/k9-sections.md) |
| Release v0.2.0 | 05.11.2026 | – | [release-v0.2.0.md](docs/tasks-archive/release-v0.2.0.md) |
| v0.3.0 – Feedback-Release | 06.–08.11.2026 | D90–D93, D95–D96 | [feedback-v0.3.0.md](docs/tasks-archive/feedback-v0.3.0.md) |
| Release v0.3.0 | 08.11.2026 | – | [release-v0.3.0.md](docs/tasks-archive/release-v0.3.0.md) |
| Bugfix B10 – Hotkeys im Spiel | 09.11.2026 | D97 | [bugfix-b10-hotkeys.md](docs/tasks-archive/bugfix-b10-hotkeys.md) |
| Release v0.3.1 | 09.11.2026 | – | [release-v0.3.1.md](docs/tasks-archive/release-v0.3.1.md) |
| K10 Repo-Hygiene | 09.11.2026 | – | [k10-repo-hygiene.md](docs/tasks-archive/k10-repo-hygiene.md) |
| Bugfix B11 App-Tests hängen | 09.11.2026 | D98–D99 | [bugfix-b11-app-tests-hang.md](docs/tasks-archive/bugfix-b11-app-tests-hang.md) |
| Phase 10 – OCR (v0.4.0) | 09.–13.11.2026 | D100–D108 | [phase-10-ocr.md](docs/tasks-archive/phase-10-ocr.md) |
| Release v0.4.0 | 12.–19.11.2026 | – | [release-v0.4.0.md](docs/tasks-archive/release-v0.4.0.md) |
| Phase 11 – nach dem Launch (v0.5.0) | 13.–15.11.2026 | D109 | [phase-11-after-launch.md](docs/tasks-archive/phase-11-after-launch.md) |
| Release v0.5.1 | 16.11.2026 | D110 | [release-v0.5.1.md](docs/tasks-archive/release-v0.5.1.md) |
| Phase 12 – Ship data channel | 16.–19.11.2026 | D111–D114 | [phase-12-ship-data.md](docs/tasks-archive/phase-12-ship-data.md) |
| K12 Doku-Abschluss, Backlog II, F11 | 19.11.2026 | D115 | [k12-docs-backlog-ii.md](docs/tasks-archive/k12-docs-backlog-ii.md) |
| Backlog II (K11, B16, B17, F10a, F10b) | 19.–20.11.2026 | D116–D117 | [backlog-ii.md](docs/tasks-archive/backlog-ii.md) |
| Release v0.7.0 | 20.11.2026 | – | [release-v0.7.0.md](docs/tasks-archive/release-v0.7.0.md) |
| Phase 13 – Cargo-Routen (T13.0–T13.7, v0.8.0) | 21.–26.11.2026 | D118–D130 | [phase-13-cargo-routes.md](docs/tasks-archive/phase-13-cargo-routes.md) |
| Bugfix B18 – Leiste per Stationsname | 26.11.2026 | D126 | [bugfix-b18-route-at.md](docs/tasks-archive/bugfix-b18-route-at.md) |
| Release v0.8.0 | 26.11.2026 | – | [release-v0.8.0.md](docs/tasks-archive/release-v0.8.0.md) |

---

## Lehren

Regeln aus Fehlern, die durchgerutscht sind. Gelten für jeden Task.

- **Vor jedem Push `gh run list -L 3`.** Rote Läufe erst klären, dann pushen. Anlass T7.1d: Die CI war seit T7.0 rot (1-s-Zeit-Assert in `OrderSearchLimitTests`, 1.099 / 1.297 ms auf den Runnern), unbemerkt über mehrere Pushes.
- **Tests vor der Implementierung heißt: erst rot sehen.** Neue Tests vor dem Code laufen lassen und das Scheitern (Compile- oder Assert-Fehler) festhalten, dann implementieren. Anlass T7.2: Die Core-Tests (Replan, PlanFile, Katalog) wurden vor dem Code geschrieben, aber erst danach ausgeführt; in der App lief es richtig.
- **Neues Darstellungselement → Renderarchitektur neu entscheiden**, nicht das Element in die bestehende einpassen. Zwei Renderer für ein Bild sind ein Provisorium, kein Entwurf. Anlass Phase 8: das Holo kam in T7.4c als `Viewport3D`-Kulisse hinter den 2D-Painter; zwei Kameras mussten per Code gleich gehalten und gegeneinander gemessen werden (Holo-Pump Teil 2–5), und die Abhilfe gegen das Pumpen, die Perspektive (S8.0), hätte beide Zeichner getroffen. Umbau in Phase 8 (D83). Ergebnis (T8.7): eine Szene, eine Kamera, ein Hit-Test auf derselben `CameraMath`; im Spiel kein Pumpen auf fünf Schiffen, ≈ 960 Zeilen Painter-Code gelöscht.
- **Laufzeit messen wie Tests laufen lassen: fest geregelt, vorher und nachher.** Drei Läufe je Ziel, gewertet der Median; gegen das leere Fenster desselben Builds; der Anteil später Frames statt p95, weil p95 auf den Bildtakt quantisiert ist. Anlass Phase 8: einzelne Läufe streuten mehr als die Ziele sich unterschieden (`empty` 2,5–14,2 % spät), und ein p95 sprang zwischen 16,9 und 33,1 ms, ohne dass sich etwas geändert hatte. **Ab jetzt immer über dem Spiel messen** (`--over-game`, SC vorn): die Basislinie ohne SC misst den Desktop-Compositor (T8.7: `empty` 13,1 % spät ohne SC, 0,1 % mit SC). Gate-Regel für künftige Phasen: gleiches Ziel vorher/nachher über dem Spiel, nicht relativ zu `empty`.
- **Bestehende Tests sind beim Umbau das Orakel, und jeder gestrichene Test braucht einen benannten Nachfolger.** Nachfolger zuerst schreiben, grün gegen den alten Code, dann löschen; jeden einmal per Mutation rot sehen. Anlass T8.6: die Nachfolger-Tabelle fand drei Pfade, die nur der alte Code getestet hatte (Bow-Label in 3D, Fit-Regeln, Teile der Navigation).
- **Darstellung am gerenderten Bild prüfen, nicht an der Geometrie.** Anlass T8.2–T8.5: alle Kantenstreifen der Szene waren falsch gewickelt und unsichtbar; drei Tasks lang grün, weil die Tests nur Positionen prüften. Gefunden erst mit `RenderTargetBitmap` (`ViewPictures`); in T8.6 bewies ein Byte-Vergleich der Bilder vorher/nachher, dass der Rückbau nichts änderte.
- **Mechanik-Tests laden Fixtures aus dem Test-Ordner, nie aus `ships/`** (CLAUDE.md A10). Datentests prüfen `ships/` selbst. Anlass Session 4a (D92): Die Racks aus den Spieldateien brachen 70 Tests (Treffertest, Drag, Szene, Kamera, Rack-Geometrie), ohne dass die App einen Fehler hatte, weil sie feste Zellen und Pixel der ausgelieferten Hull A, Freelancer und Caterpillar prüften. Seitdem: `tests/CargoPlan.Core.Tests/FrozenShips`, `TestPlans.HullA()`, `FrozenShips.Load`.
- **Mess- und Gate-Befehle selbst einmal laufen lassen, bevor Martin sie bekommt.** Anlass T8.5 (Messbefehl) und T8.7 (`--over-game`): erst der eigene Lauf zeigt, ob das Log das Richtige zählt; die 343 Vorschau-Wechsel des Sweeps hätten einen von SC gefangenen Cursor nicht verraten, daher „path keys“.
- **Eine Notice-Zeile, mehrere Schreiber: alle greppen, Zusammenspiel testen** (CLAUDE.md A13). Anlass B14: B13 baute „nach dem Speichern ist ein Ladeproblem gelöst, Zeile leeren“, T10.4b setzte in dieselbe Zeile den Konvertierungshinweis; jeder Task war für sich getestet, der Hinweis stand im fertigen ZIP 500 ms. Gefunden erst von der Upgrade-Probe in T10.6; ein Grep nach `SetNotice(NoticeSource.Plan` hätte beide Schreiber gezeigt.
- **Fremd-Framework zuerst als Spike mit Gates am echten Layout.** Anlass Phase 11: S11.0 fand vor dem ersten Prod-Commit CS0017 (zwei `Main`), den Setup-Hang mit App-Argumenten (velopack#1039), das Löschverhalten je packId und das 10er-Fenster von `GithubSource`; jedes davon hätte sonst ein Release getroffen.
- **Bei fremden CLIs heißt „leer“ oft „nicht gesetzt“.** Anlass T11.3: `vpk --exclude ""` ließ die PDBs trotzdem weg (Default `.*\.pdb`). Der Wert, der nie matcht, ist `(?!)`, und der Wächter ist ein Test, der einmal provoziert rot war (PDB-Zählung in `check-portable.ps1`).
- **UAC nur im Standardkonto prüfen.** Anlass S11.0 G5: im Admin-Konto mit `ConsentPromptBehaviorAdmin = 0` kam keine Abfrage; erst `cargotest` als Standardnutzer zeigte Abfrage, Ablehnung und `cancelled` (T11.2 Gate 5b).
- **A1-Grep nach dem Zweck, nicht nach dem Schalter.** Anlass `e7d06bb`: `--updates-prerelease` hob nur einen von zwei Pre-Release-Filtern auf (`GithubSource`, nicht `UpdateGate.Offer`); der Grep nach dem Schalternamen fand den zweiten nicht, einer nach „pre-release“ hätte ihn gefunden.
- **Ein Pack-Skript für lokal und CI, und das CI-Artefakt gegen das lokale vergleichen.** Anlass B7 (Runtime des Release-ZIPs nie geprüft) und T11.3: `build/publish.ps1` ist der einzige Ort für Publish und Pack, `ci.yml` und `release.yml` rufen es auf; der lokale Lauf auf dem Merge-Commit ist die Probe für den Tag. T11.5 hat die Lücke geschlossen: Runtime und Cli-Version des CI-ZIPs = lokales Pack mit demselben SDK. Jedes Release so prüfen.
- **Testzahlen aus einem sauberen Worktree.** Anlass T11.3/T11.4: drei gitignorte Scratch-Tests (2 Core, 1 App) zählten mit, gemeldet waren 1772/1969 statt 1770/1968. Zählen mit `git worktree add --detach <scratch> <commit>`, `dotnet test`, dann `git worktree remove`.
- **Abschnitt mit dem Schließen archivieren.** Die Abschluss-Session einer Phase, eines Releases oder einer Session verschiebt ihren Abschnitt wortgleich nach `docs/tasks-archive/` und setzt eine Index-Zeile unter „Geschichte (Archiv)“. Anlass K11: TASKS.md war auf 859 KB / 8 063 Zeilen gewachsen, und jede Session las sie ganz.
- **Schreiber und Leser einer Datei über jeden Zustand testen, den die Oberfläche erreicht.** Rundweg schreiben → lesen → schreiben für jeden Zustand, den die Bedienung herstellen kann, nicht nur für die gebauten Beispiele. Anlass B18: der Rundweg-Test von `routes.json` lief mit `at` innerhalb der Stationen, die Leiste erreichte mit Extras mehr Stopps; die App schrieb eine Datei, die sie nicht las, und erst der Doku-Abgleich in T13.8 fand es.
- **Spike-Belege gehören auf den Spike-Branch, nicht in einen Ordner neben dem Repo.** Der Branch wird nie gemergt,
  kostet `main` nichts und überlebt jeden Shift+Entf. Anlass S14.0: `evidence\` mit Logs und SHA-Datei war nach der
  Abnahme weg; der Befund trug, aber der Beleg fehlt.

---

## Komfort K13 – Plan-Reiter ausblendbar (1.12.2026, Branch `feat/k13-plan-tab-toggle` von `main`)

### [x] K13 Plan-Reiter ausblendbar, `routes.showPlanTab` (D120-Addendum K13, `f31ee5d`, abgenommen 1.12.)

**Warum:** Wer nur nach Ladeplan fliegt, braucht die Leiste „Cargo | Plan“ nicht: 26 px, und F3 auf ein Angebot bleibt aus
der Ladung, wenn zuletzt „Plan“ gewählt war. Abschaltbar, dann sieht das Overlay aus wie v0.7.0; Daten bleiben.
- Einstellungsfenster, Abschnitt „Plan tab“, erste Zeile „Show the Plan tab“ → `routes.showPlanTab`
- aus: Leiste, Plan-Ansicht, Block „Plan“, Stationsleiste weg; F3 auf ein Angebot geht in die Ladung, Beobachtung bleibt
- `routes.tab` und `routes.json` unberührt; Schalter gesperrt, solange eine Route läuft
- Doku: settings-format.md, D120-Addendum, Wiki „Plan tab“ (lokaler Clone `..\sc-cargoplan.wiki`)

**Akzeptanz:**
- [x] Schalter aus → Leiste und Plan-Ansicht weg, Ladung und Legende wie v0.7.0; an → Reiter zurück, Wahl wie vorher
- [x] F3 auf ein Angebot bei ausgeblendetem Reiter → in die Ladung, Beobachtung in routes.json
- [x] `routes.tab` wird beim Ausblenden nie überschrieben
- [x] Laufende Route: Reiter sichtbar trotz `false`, Haken gesetzt und gesperrt mit Hinweis; End plan → Reiter weg + Notice
- [x] settings.json: Schlüssel fehlt = an, nur `false` wird geschrieben

**Präzisierung in der Planphase, ratifiziert durch Freigabe (1.12.2026):**
1. `bool? ShowPlanTab` mit `WhenWritingNull`, fehlt = an; an entfernt den Schlüssel (v0.8.0 verweigert unbekannte Schlüssel
   in einem bekannten Abschnitt). Ein von Hand geschriebenes `true` gilt als fehlend und geht beim nächsten Speichern.
   „Reset“ entfällt: der Abschnitt hat keinen Reset-Knopf (Backlog, H1).
2. `IsRoutesTabSelected` bleibt die Wahl; neu `IsPlanTabWanted` (Schalter), berechnet `IsPlanTabShown` (Schalter oder
   laufende Route) und `IsPlanTabActive` = gezeigt und gewählt; XAML-Trigger, Offer-Zweig von `ApplyScan` und
   `SetOverlayInput` nehmen `IsPlanTabActive` → `routes.tab` wird nie überschrieben.
3. Aktive Route in routes.json beim Start mit `showPlanTab: false` → Reiter trotzdem sichtbar, Logzeile.
4. Block „Plan“ und Stationsleiste brauchen keine eigene Bedingung (`HasRoute`; keine Route ohne Reiter).
- E1: im Fall 3 Haken gesetzt und gesperrt, Hinweis „Shown while a plan is running – end the plan first“; endet die Route,
  geht der Reiter mit Notice.
- E2: CI-Beleg vor dem Push auf `main`.
- Eigene `NoticeSource.PlanTab` statt der Move-Zeile (Finish plan belegt sie mit „Plan finished …“); Text (H2) „Plan tab
  hidden. Turn it on again in Settings › Plan tab.“; gelöscht, wenn der Schalter an geht, und mit dem nächsten Schritt des
  Plans.

**Tests (erst rot: `CS0117 OverlayViewModel enthält keine Definition für IsPlanTabActive`; danach per Mutation rot:
Offer-Zweig zurück auf `IsRoutesTabSelected` → `Offer_with_the_Plan_tab_hidden_…`, Notice beim Routenende entfernt →
`A_running_plan_keeps_the_tab_…`):** `SettingsStoreTests` (Schlüssel fehlt/`false`/`true` von Hand),
`SettingsSessionTests` (Schalter schreibt `false`/`null`, zweites Fenster folgt), `RouteScanTests` (Wahl bleibt, Sperre,
Notice, Löschen der Notice), `RoutesSwitchTests` (Angebot bei ausgeblendetem Reiter), `OverlayTabStripXamlTests`,
`OverlayInputStylesTests`, `SettingsWindowXamlTests`.

**Gate am Aufzug (1.12.2026, eigener `--data-dir` mit Kopie von settings.json ohne `vr`, `showPlanTab: false`, plan.json
und routes.json mit laufender Route „Everus Harbor ring“, Martin):** laufende Route hält den Reiter, Haken gesperrt mit
Hinweis, End plan → Reiter weg + Notice; aus = sieht aus wie v0.7.0, F3 auf ein Angebot landet in der Ladung; an = Reiter
zurück, Matrix voll – **bestanden** (Martin).

---

## Bugfix B19 – Stationsleiste im Scrollbereich der Legende (29.11.2026, Branch `fix/b19-station-bar-scroll` von `main`)

### [x] B19 Stationsleiste im Scrollbereich (D126-Addendum B19, `c3493a6`, abgenommen 29.11.)

**Warum:** Die Stationsleiste (‹ Station 1/6 · … ›, darunter die accept/collect-Zeilen) stand über dem Scrollbereich der
Legende (U9.3, „never scrolls away“); „Max. height“ (D80) hielt nur den Block „Plan“ und die Ziele, die Leiste kam
obendrauf (Martin, Screenshot 29.11.). Sie gehört in den Scrollbereich.
- `StationBar` als erstes Element im `StopLinesScroll`, vor `RouteBlock`; sonst unverändert
- Phase-14-Regel: Fix von `main`, nach der Abnahme `merge --no-ff` nach `main`, dann `main` nach `feat/p14-vr`

**Akzeptanz:** Leiste, Block „Plan“ und Ziele nehmen zusammen höchstens „Max. height“ ein und scrollen gemeinsam; die
Leiste steht weiter über dem Block.

**Präzisierung in der Planphase, ratifiziert durch Freigabe (29.11.2026):** „In die Scrollleiste“ (Martin): die Leiste
scrollt mit, U9.3 „never scrolls away“ entfällt (D126-Addendum B19); keine eigene Höhenrechnung für die Leiste.

**Tests (erst rot: Assert, `RouteBlock` statt `StationBar` als Erstes im Scroll):** Nachfolger
`The_station_bar_is_the_first_thing_in_the_legends_scroll` für `…stands_right_above_the_legends_scroll_so_it_never_scrolls_away`;
`The_block_Plan_is_the_first_thing_in_the_legends_scroll…` wurde beim Umbau rot (Block jetzt Zweiter) und heißt jetzt
`The_block_Plan_follows_the_station_bar_in_the_legends_scroll_so_it_scrolls_with_the_legend` (Leiste, dann Block).

**Gate (29.11.2026, Release, eigener `--data-dir` mit Kopie von plan.json, routes.json, ships und settings.json ohne
`vr`, Martin):** mit aktiver Route (Everus Harbor ring, HUR-L1 1/6) und langer Legende scrollt die Leiste mit; Leiste,
Block und Ziele zusammen höchstens „Max. height“ – **bestanden** (Martin).

---

## Phase 14 – VR-Modus (ab 27.11.2026, letztes Feature vor v0.9.0, D131)

**Zielbild:** CargoPlan spiegelt das Overlay als SteamVR-Overlay in die Brille (Martins Kette Luma Ultra ← VRto3D ←
SteamVR ← SC/OpenXR), lesbar am Frachtaufzug, platziert relativ zum Kopf, bedient am Desktop-Fenster. Design:
[`docs/design/vr-overlay.md`](docs/design/vr-overlay.md) (Stand 27.11.; D131 geht vor). Zahlen stehen im S14.0-Befund
und in D131, nicht in den Tasks.

**Umfang:** letztes Feature vor v0.9.0 – **Umfang nicht erweitern**, Wünsche darüber hinaus → Backlog mit Auslöser.

**Invarianten (gelten für jeden Task der Phase, Design §0):**
1. Das Desktop-Fenster bleibt unverändert; VR ist ein Spiegel.
2. Kein neuer Pflichtschritt: Laden, Abhaken, F3 wie heute.
3. VR aus = heutiges Verhalten: `vr` fehlt → aus, keine OpenVR-DLL geladen, kein Thread, kein Overlay.
4. CargoPlan startet SteamVR nie (`VRApplication_Background`) und macht keinen Netzzugriff.
5. Nichts im Spielprozess (EAC): eigener Prozess, IPC zu `vrserver`.

**Branch und Merge (K1 der Freigabe T14.0):** alle Tasks auf `feat/p14-vr`, Abnahme je Task wie gehabt; **ein** Merge
`--no-ff` nach `main` nach T14.7a (Muster Phase 8), nicht nach jedem Task. **Vorgezogen (Martin, 29.11.2026):** ursprünglich
nach dem Gate T14.5; das Gate fand das Holo-Alpha (`PrintWindow` liefert kein Alpha), das vor Merge und Release behoben
wird. Reihenfolge: T14.5 → S14.7 → T14.7a → Merge → T14.6. Grund für einen Merge: v0.8.0 ist frisch draußen;
ein Bugfix v0.8.x muss von `main` möglich sein, ohne einen halben VR-Modus mitzunehmen (T14.1 = Testbild ohne Schalter,
T14.2 = Feed ohne Settings). Bugfixes während Phase 14 kommen von `main` und werden nach `feat/p14-vr` gemergt. Gates
mit „funktioniert“ brauchen SC im Vordergrund (Lehre B10), Frame-Zeiten über dem Spiel (Lehre Phase 8).

**Spike-Code:** `spike/s14-vr` (ebfbda5, nie gemergt) mit Valves Dateien byte-gleich; bei Bedarf
`git worktree add ..\sc-cargoplan-s14 spike/s14-vr`.

### [x] S14.0 VR-Spike (27.11.2026, kein Prod-Code, abgenommen 27.11.)

**Branches:** Spike-Code auf `spike/s14-vr` (Worktree `..\sc-cargoplan-s14`, vier Commits: `b005d24` Spike, `98f4caf`
Takt/Flags für G3, `e9879f2` Flacker-Schalter, `ebfbda5` Größenreihe; wird nie gemergt), dieser Befund auf
`spike/s14-vr-finding`. Laufordner `..\sc-cargoplan-s14-run` (ein Datenordner je Lauf, Skripte `vr.ps1`, `g3.ps1`,
`g6.ps1`, Belege in `evidence\`), außerhalb des Repos. Profil-Hashes vor und nach allen Läufen gleich.
**Frage:** Lässt sich das Overlay als SteamVR-Overlay in die Brille (Luma über VRto3D) spiegeln, ohne das Spiel, den
UI-Thread oder den Scan zu stören, und welcher Texturpfad trägt D131? **Pin:** `ValveSoftware/openvr` **v2.15.6**
(`openvr_api.dll` 837 272 B, Authenticode Valve Corp., `openvr_api.cs` 371 580 B, `LICENSE` BSD-3), SHA256 in
`evidence\openvr-v2.15.6-sha256.txt`. `openvr_api.cs` bleibt byte-gleich: 226 Nullable-Warnungen (CS86xx) schaltet
`.editorconfig` mit `generated_code = true` für genau diese Datei ab, kein `NoWarn`.

**Präzisierung in der Planphase, ratifiziert durch Freigabe:**
1. K1: Yaw in Nutzersemantik, **positiv = rechts vom Blick** (OpenVR +Yaw = links um +Y); je Recenter roher HMD-Yaw und
   gesetzter Overlay-Yaw im Log.
2. K2: Speicher-Plateau als Teil von G3 (Zwangsmodus 66 ms, 2 min, Pfad a und b, Working Set alle 10 s).
3. K3: `VREvent_Quit` in G6 mit Beleg (`AcknowledgeQuit_Exiting` + `VR_Shutdown` auf dem VR-Thread, Verhalten bei
   ignoriertem Quit, erneutes `VR_Init` im selben Prozess).
4. E1: Settings-Reader-Toleranz nicht im Spike: D105-Addendum in T14.0, Umsetzung T14.3.
5. E2: Numpad ohne Modifier: Addendum D35/D104 im T14.3-Plan; der Spike liefert nur den VK bei NumLock an/aus.
6. E3: CargoPlan startet SteamVR nie; erst Probe, Overlay nur bei laufendem `vrserver`; Retry-Takt nur bei einer Probe
   < 1 ms ohne Prozessstart.
7. E4: eine G1-Probe ohne Brille, die scheitert, ist Umgebung, kein Befund; das Gate bleibt Martins.
8. E5: je Update die Wartezeit des VR-Threads in `PrintWindow` im Log.

**Befunde in der Durchführung:**
- `SetOverlayRaw` ist **asynchron**: ein Rücklesen direkt danach gibt `InvalidTexture`; das Bild steht erst nach
  `VREvent_ImageLoaded`, und das kommt auf der **Overlay-Queue** (`PollNextOverlayEvent`), nicht auf `PollNextEvent`.
  Rücklesen danach: byte-gleich mit dem Gesendeten.
- Hull C nimmt nur 32er: die Fixture für G2/G3 ist eine eigene Missionsdatei (8 Stopps × 32er, 2 560 SCU, 80 Kisten),
  `CARGOPLAN_SPIKE_VR_MISSIONS`.
- In Martins erstem Durchgang liefen **drei Spike-Instanzen gleichzeitig**; die späteren bekamen `CreateOverlay KeyInUse`
  und zeigten nichts. `vr.ps1` schließt seitdem eine laufende Spike-Instanz vor dem Start. Für T14.x: ein zweiter
  Prozess mit VR an muss das melden (Notice), nicht still nichts zeigen.
- **G1 zeigte Rot und Blau vertauscht**: `SetOverlayRaw` liest RGBA, `PrintWindow` liefert BGRA. Mit Tausch stimmen die
  Farben in der Brille (Martin, Hologramm und Kisten); `vr.ps1` tauscht seitdem per Default.
- **Flackern in der Brille**, sobald sich das Bild ändert (Maus über dem Fenster, Holo drehen, Buttons): die Aufnahme ist
  sauber (Lauf `r08`, Dauerrotation: 0 von 378 Aufnahmen leer, schwarz oder mit Helligkeitssprung), aber dasselbe
  Testbild 15× pro Sekunde neu hochgeladen flackert (Martin, `-Test -Force`). Ursache ist der Texturtausch von
  `SetOverlayRaw` selbst. **Abhilfe Double-Buffer:** zwei Overlays, Upload ins verborgene, `ShowOverlay` des neuen und
  `HideOverlay` des alten erst nach dessen `ImageLoaded` → kein Flackern, Farben stimmen (Martin, `-Key -Double`);
  376 Flips bei 376 Uploads, ein Update wartete auf das vorige (`skip.pending=1`).
- Der Hinweis **„No profile found for App SC-CargoPlan.exe“ mit Piepton** in der Brille steht nicht im SteamVR-Log und
  nennt die installierte App (der Spike heißt `CargoPlan.App.exe`); vermutlich VRto3Ds Profilsuche für die App im
  Vordergrund, kein EAC-Hinweis. Nicht belegt.
- Ausreißer von `PrintWindow` (511 ms, 1 555 ms je einmal) fallen auf UI-Latenz-Spitzen (620 ms, 2 372 ms) beim Start:
  `PrintWindow` wartet auf den UI-Thread (`WM_PRINT` im Zielprozess). Ein hängender UI-Thread hält damit den VR-Thread
  fest – und SteamVR beendet einen Prozess, der `VREvent_Quit` nicht binnen ≈ 5 s quittiert (G6).

**Gates:**

| Gate | Ergebnis | Beobachtung |
|---|---|---|
| G1 sichtbar in der Luma über SC | **bestanden** (Martin) | Testbild in beiden Augen; Ecken vertauscht (Rot ↔ Blau, s. o.), mit Tausch richtig; kein EAC-Hinweis |
| G2 Texturpfad | **b bestanden, a gerissen** | Tabelle unten; a rendert Viewport3D per `RenderTargetBitmap` in Software auf dem UI-Thread |
| G3 späte Frames ≤ vorher + 2 pp | **bestanden** über dem Spiel (5 Runden) | Tabellen unten; `vr@15` 11,5 % gegen `hull_c` 14,2 % |
| G3/K2 Speicher | **bestanden** | b: Working Set 312–338 MB, GDI konstant 43; a: 369–401 MB, GDI 51–53; Plateau < 60 s, kein monotones Wachstum |
| G4 Recenter Numpad 5 | **bestanden** (Martin) | NumLock an `VK_NUMPAD5` (0x65), aus `VK_CLEAR` (0x0C), beide recentern; Formel unten |
| G5 Alpha, Lesbarkeit | **bestanden** (Martin) mit Color-Key | Transparenz folgt dem Fensterhintergrund der Preferences (Variante `-Key`); Key stellt Alpha bei 91,9 % der Pixel her, 8,1 % (Kantenglättung) bleiben deckend, 0,8 ms |
| G6 SteamVR fehlt / endet / DLL fehlt | **bestanden** | Tabelle unten |
| G7 F3 mit laufendem Feed | **bestanden** (Martin) | zwei Scans `Added` (je zweite Lesung nach `doubt (NoReward)`, D103), Taste → Notice 2 793 / 2 970 ms; ein Feed-Takt während des Cloaks ausgelassen (`skip.cloak=1`), keine Kollision |
| G8 Packaging, Delta < 2 MB | **bestanden** | `check-portable.ps1` grün, 392 Dateien (390 + `openvr_api.dll`, `openvr\LICENSE.txt`); Delta 0.8.0 → 0.8.1 1 102 908 B (**1,10 MB**); ZIP 97 739 703 B (93,2 MiB, +0,5); Linux-Tarball unverändert 328 Dateien |

**G2** (Hull C, 994 × 773 px bei 110 %, Holo, 80 Kisten, Legende, Notice; je 10-s-Fenster, Median / p95):

| | Pfad a (`RenderTargetBitmap`) | Pfad b (`PrintWindow PW_RENDERFULLCONTENT`) |
|---|---|---|
| Aufnahme | 76 / 80 ms **auf dem UI-Thread** | 8,2 / 13 ms auf dem VR-Thread (Martins Läufe über dem Spiel 9,1–12,3 / 15,6–25,2 ms) |
| UI-Latenz (ohne Feed 0,1–0,2 / 0,4–0,7 ms) | 0,34 / 65–73 ms | 0,33 / 0,9–1,1 ms |
| erreichter Takt (Ziel 15 Hz) | ≈ 6,5 Hz | 12,8 Hz |
| Upload `SetOverlayRaw` | 0,9 ms | 0,85 ms |

- `PrintWindow` liefert das geschichtete Fenster **auf Schwarz vormultipliziert mit Alpha 255** (Hintergrund `0D0D0DFF`
  statt `0D0D0DA0`); ohne `PW_RENDERFULLCONTENT` (`PWFLAGS=0`) ein leeres Bild in 1,9 ms.
- Der Cursor kommt nicht mit: `GetCursorInfo` + `DrawIconEx` zeichnen ihn ein (median 0,01 ms, mit Bewegung 0,12 ms).

**G3** (`--measure-frames hull_c` gegen `vr` = `hull_c` mit Feed, abwechselnd, Anteil später Frames, Median der Runden):

| Lauf | `hull_c` | `vr@15` | `vr@5` |
|---|---|---|---|
| Desktop ohne SC, 3 Runden | 0,9 / 1,0 / 0,7 → **0,9 %** | 7,1 / 6,9 / 7,1 → **7,1 %** (+6,2) | 3,6 / 2,0 / 2,9 → **2,9 %** (+2,0) |
| über dem Spiel, 3 Runden (11:35) | 36,1 / 10,8 / 3,0 → 10,8 % | 29,7 / 10,3 / 13,0 → 13,0 % | 11,7 / 8,7 / 8,6 → 8,7 % |
| **über dem Spiel, 5 Runden (12:08, gewertet)** | 13,8 / 19,2 / 13,0 / 14,2 / 14,4 → **14,2 %** | 6,9 / 11,5 / 11,5 / 12,1 / 10,6 → **11,5 %** | 7,8 / 19,0 / 19,1 / 10,6 / 12,1 → **12,1 %** |

- Der erste Lauf über dem Spiel ist nicht verwertbar: die Basis streut 3–36 % (Runde 1 mit 88 fps, danach 60).
- Über dem Spiel kostet der Feed keinen Anteil später Frames, aber Takt: `vr` 53,5–56,4 fps gegen `hull_c` 57,0–61,4.
  Am Desktop kostet jede Aufnahme etwa einen halben späten Frame.
- G3 lief ohne Kanaltausch und ohne Double-Buffer. Der Tausch ist ein Durchgang über ≈ 3 MB auf dem VR-Thread (nicht
  gemessen), der Double-Buffer nimmt keine Aufnahme dazu.

**G4/K1 Platzierung:** `headYaw = atan2(m2, m10)` (Vorwärtsachse −Z der HMD-Pose in `TrackingUniverseSeated`),
`overlayYaw = headYaw − userYaw`; Transform `R = Ry(overlayYaw) · Rx(pitch)`, `t = Ry(overlayYaw) · (0, height,
−distance) + Kopfposition`. Beispiel Log: `headYaw(openvr)=12.7° userYaw=30.0° → overlayYaw(openvr)=-17.3°`,
Overlay bei (0,371; −0,014; −1,135). Recenter 0,04–0,24 ms.

**G6/K3** (`g6.ps1`, SteamVR ohne Brille):

| Fall | Ergebnis |
|---|---|
| SteamVR aus, Start | `Init_NoServerForBackgroundApp` (59–104 ms), Notice, App läuft |
| `VREvent_Quit` mit `AcknowledgeQuit_Exiting` + `VR_Shutdown` (`ack`) | Quit in 62 ms behandelt, SteamVR nach 2,9 s weg, App läuft |
| nur `VR_Shutdown` (`shutdown`) | wie `ack` |
| Quit ignoriert (`ignore`) | **SteamVR beendet CargoPlan nach 5,1 s** (Exit-Code 0, kein Dispose) |
| Toggle ohne SteamVR / nach SteamVR-Neustart | NoServer-Notice / verbindet im selben Prozess neu (Init 38 ms) |
| `openvr_api.dll` fehlt | `DllNotFoundException` gefangen, Notice, App läuft; die Meldung ist Windows-lokalisiert → T14.x braucht einen eigenen englischen Text |

**Offene Punkte:**
1. **Seated unter VRto3D:** vorhanden, aber beim Verbinden steht der Kopf auf y = 1,5 m (Standing y + 2,0, Raw y + 1,0);
   13–18 s nach jedem Connect kommt ein `SeatedZeroPoseReset` (+ `StandingZeroPoseReset`), danach Kopf (0, 0, 0), Yaw 0.
   Wer ihn auslöst (Luma-Bridge, Desktop+?), ist offen. Folge: Platzierung **relativ zur Kopfposition**, nicht zum Ursprung.
2. **Obergrenze `SetOverlayRaw`:** **Kantenlänge ≤ 4096 px**, die Datenmenge zählt nicht (4000 × 4000 = 61 MiB geht,
   4097 × 100 nicht). Darüber sofort `InvalidParameter` (0,1 ms), kein `ImageFailed`. Kosten des Aufrufs: 2,9 MiB
   1,3 ms, 7,9 MiB 2,9 ms, 31,6 MiB 11,8 ms, 64 MiB 69 ms; `ImageLoaded` nach 29–144 ms.
3. **Alpha bei `PrintWindow`:** nein, immer 255 auf Schwarz (G2); Color-Key aus dem Fensterhintergrund stellt es her (G5).
4. **CargoPlan vor SteamVR:** `VRApplication_Overlay` **startet SteamVR** (vrserver nach 1,1 s, Init 1 545 ms, Desktop+
   startet mit); `VRApplication_Background` startet nichts (`Init_NoServerForBackgroundApp`) und darf trotzdem Overlays
   anlegen (Init 38–77 ms). Proben: `IsRuntimeInstalled` 0,3–5,7 ms, `IsHmdPresent` 61–71 ms, `vrserver`-Prozess
   2,5–3,3 ms – keine unter 1 ms, also **kein Retry-Takt** (E3), nur Toggle.

**Empfehlung für D131: Pfad b mit Double-Buffer.** `PrintWindow PW_RENDERFULLCONTENT` auf einem eigenen VR-Thread,
Rot/Blau tauschen, Color-Key aus dem Fensterhintergrund der Preferences, Upload per `SetOverlayRaw` abwechselnd in zwei
Overlays (sichtbar erst nach `ImageLoaded`), Takt ≤ 15 Hz und nur bei Änderung. Pfad a scheidet aus (76 ms UI-Thread),
Pfad c (WGC bzw. D3D11-Textur per `SetOverlayTexture`) ist nicht nötig. **Gegenargument:** jede Aufnahme kostet am
Desktop einen halben späten Frame und über dem Spiel ≈ 10 % Takt, und `SetOverlayRaw` kopiert über die CPU (31,6 MiB
bei 4K: 11,8 ms je Upload, Grenze 4096 px); eine D3D11-Textur spart Tausch, Kopie und den zweiten Overlay, kostet aber
ein D3D-Gerät, Interop mit WPF und deutlich mehr Code. Kippt, sobald ein Fenster über 4096 px oder der Takt über dem
Spiel stört.

**Vorgaben für T14.x (aus dem Spike, nicht entschieden):**
- Nur `VRApplication_Background`; Quit-Handler Pflicht, auf einem Thread, den ein hängender UI-Thread nicht festhält
  (`PrintWindow` wartet auf ihn).
- Aufnahme nur bei Änderung: der Spike nimmt 12,8×/s auf und verwirft danach 25–100 % je 10 s als unverändert (Martins Läufe); ein Dirty-Signal
  (nicht `CompositionTarget.Rendering`, das bei einem Handler jeden Frame feuert) spart die Kosten im Ruhezustand.
- Fenster über 4096 px verkleinern oder ablehnen, mit Notice.
- Zweite Instanz mit VR: `KeyInUse` melden.
- `.gitattributes`: `src/CargoPlan.App/Vr/OpenVR/* -text`, sonst ändert `* text=auto` Valves Zeilenenden.
- Notice-Texte englisch und eigen (DLL fehlt, SteamVR läuft nicht).
- Eingabe nur am Desktop-Fenster (ESC-Menü in SC, Maus am gespiegelten Fenster); der Cursor wird ins Bild gezeichnet.
- Breite, Abstand und Winkel kommen in die Einstellungen; wie, wird im Fable-Chat festgelegt (Martin, 27.11.). Die
  Spike-Werte: Breite 0,5 m, Abstand 1,2 m, Yaw 30° rechts, Pitch 0, Höhe 0.

### [x] T14.0 Doku: Phase 14 anlegen (27.11.2026, abgenommen 27.11.)

**Warum:** Ohne Entscheidung und Task-Schnitt baut jeder Folgetask auf dem Spike-Code statt auf einem Entwurf, und die
Auflagen der Abnahme S14.0 hätten keinen Ort.
- D131 und Addenda zu D97, D100, D105 in `docs/decisions.md`
- `docs/design/vr-overlay.md` (Stand 27.11.2026)
- CLAUDE.md: Zeile VR, Netz-Zeile, EAC-Satz, Projektstruktur
- dieser Abschnitt: Kopf, T14.1–T14.6, Auflagen verteilt, Backlog bereinigt, Lehre

**Akzeptanz:** alle vier Punkte im Repo; D131 im Hausformat mit Gegenargument und Zahlen nur aus dem S14.0-Befund (wo er
keine hat: „nicht gemessen“); jede der fünf Auflagen der Abnahme S14.0 steht als Zeile in ihrem Task, der Block ist
gestrichen; Backlog ohne F12 und ohne die Zeile zur Reader-Toleranz, mit Pfad c; nur Doku im Diff; `dotnet build` und
`dotnet test` unverändert grün.

**Präzisierung in der Planphase, ratifiziert durch Freigabe (27.11.2026, mit K1, E1, E2):**
1. **Quelle:** `..\sc-cargoplan-s14-run\evidence\` (Logs, SHA-Datei) und beide Spike-Worktree-Ordner waren vor T14.0
   weg; einzige Zahlenquelle ist der S14.0-Befund. `git worktree prune` hat die toten Einträge entfernt, die Zeile
   „Worktrees bleiben bis nach T14.0“ ist gestrichen, die Branches `spike/s14-vr` und `spike/s14-vr-finding` bleiben.
   T14.1 rechnet die SHA256 neu. Daraus die Lehre „Spike-Belege gehören auf den Spike-Branch“.
2. **E2:** Design §2 und D131 verweisen auf den S14.0-Abschnitt per Dateiname + Überschrift („TASKS.md, Abschnitt
   ‚S14.0 VR-Spike‘“), nicht per GitHub-Anker (Umlaute und Sonderzeichen brechen still). Spikes werden mit ihrer Phase
   archiviert (wie S10.0, S11.0); T14.6 stellt die Verweise um.
3. **Belege in D131:** die Desktop+-Befunde als „Phase-Start (Martin, 26.11., Desktop+ 0,5 m, Graphics Capture)“, nicht
   entscheidungstragend; Drift zwischen Compositor und Spiel „nicht gemessen; in G4 (dreimal Recenter) nicht
   aufgefallen“; die Aussage zur OpenXR-Overlay-Erweiterung ist gestrichen (ungeprüft, A3; D131 stützt sich nicht darauf).
4. **K1:** ein Merge nach T14.5 statt je Task (Phasenkopf).
5. **E1:** T14.3 geteilt in T14.3a Settings-Format (ohne Brille) und T14.3b Platzierung (mit Brille): zwei Gates, zwei
   Sessions.
6. **Zwei Threads (T14.0-Befund, mit der Abnahme bestätigt):** die Vorgaben „`PrintWindow` auf dem VR-Thread“ und „Quit-Handler auf
   einem Thread, den ein hängender UI-Thread nicht festhält“ widersprechen sich, weil `PrintWindow` auf den UI-Thread
   wartet (S14.0). D131 trennt daher einen Aufnahme-Thread (`PrintWindow`, Tausch, Key, Cursor; kein OpenVR-Aufruf) vom
   VR-Thread (jeder OpenVR-Aufruf: Events, Upload, Flip, Quit).
7. `vr.enabled` hat den Default aus (Invariante 3); die übrigen Defaults sind die Spike-Werte (Auflage 5 S14.0).
8. `NoticeSource.Vr` entsteht mit den ersten VR-Notices in T14.1; T14.3b prüft nach A13 alle Schreiber, die bis dahin
   dazugekommen sind.

### [x] T14.1 Verbindung: OpenVR-Sitzung, zwei Overlays, Testbild (27.11.2026, abgenommen 27.11.)

**Warum:** Erst eine Sitzung, die SteamVR nie startet, Quit in jedem Zustand quittiert und ohne SteamVR still bleibt,
trägt den Feed. Ein Quit, der hinter dem UI-Thread wartet, kostet die ganze App (S14.0 G6: SteamVR beendet sie nach 5,1 s).
- Valves `openvr_api.cs`, `openvr_api.dll` und `LICENSE` v2.15.6 aus `spike/s14-vr` nach `src/CargoPlan.App/Vr/OpenVR/`,
  byte-gleich; `.gitattributes` `src/CargoPlan.App/Vr/OpenVR/* -text`; `.editorconfig` mit `generated_code = true` nur
  für `openvr_api.cs` (kein `NoWarn`); Lizenz im Publish neben der DLL, `check-portable.ps1` kennt beide Dateien
- `OpenVrSession`: Init als `VRApplication_Background`, Event-Schleife auf dem VR-Thread (`PollNextEvent` und
  `PollNextOverlayEvent`), `VREvent_Quit` → `AcknowledgeQuit_Exiting` + `VR_Shutdown`, Reconnect im selben Prozess, nur
  per Toggle (kein Retry-Takt, E3 S14.0)
- `VrOverlayHost`: zwei Overlays, Breite, Alpha, Transform; Testbild statt Feed
- Toggle im ViewModel (bis T14.3b nur über einen Entwickler-Schalter, Name im Plan); `NoticeSource.Vr` mit eigenen
  englischen Texten für „SteamVR is not running“, „`openvr_api.dll` missing“ und `KeyInUse` (zweite Instanz)

**Akzeptanz:**
- SHA256 der drei Dateien gegen den Tag v2.15.6 von `ValveSoftware/openvr` geprüft und im Task festgehalten
  (`openvr_api.dll` 837 272 B, Authenticode Valve Corp.; `openvr_api.cs` 371 580 B); `git ls-files --eol` zeigt sie
  als `-text`; `dotnet build` 0 Warnungen
- Tests ohne SteamVR, erst rot gesehen: Transform-Mathematik (Vorzeichen positiv = rechts; `R`/`t` aus D131; das
  Logbeispiel aus G4: `headYaw` 12,7°, `userYaw` 30° → `overlayYaw` −17,3°) und der Zustandsautomat (aus → verbunden →
  Quit → aus → Reconnect; NoServer; DLL fehlt; `KeyInUse`)
- VR aus: keine OpenVR-DLL im Prozess geladen (Invariante 3)
- **Gate:** die G6-Tabelle des Spikes erneut grün (alle sechs Fälle), dazu Quit bei blockiertem UI-Thread quittiert in
  < 1 s; Testbild in der Brille in beiden Augen, Farben richtig (Martin)

**Präzisierung in der Planphase, ratifiziert durch Freigabe (27.11.2026, mit E1–E3):**
1. Entwickler-Schalter **`--vr-dev`** (Muster `--scan-probe`): VR an nach dem ersten Frame, **Ctrl+Alt+V** =
   `ToggleVrCommand`, **Ctrl+Alt+B** blockiert den UI-Thread **20 s** (E1: Zeit, SteamVR per Fenster zu schließen);
   Tasten benannt in `Diagnostics/VrDevKeys.cs`, immer scharf; fällt mit T14.3b.
2. G6 „alle sechs Fälle“: ein Quit-Pfad im Prod-Code (Ack + Shutdown); „ack“ und „nur Shutdown“ sind eine Zeile,
   „Quit ignoriert“ ist ersetzt durch „Quit bei blockiertem UI-Thread“; kein Schalter zum Ignorieren.
3. Test-Naht `IOpenVr` (`OpenVrApi` über Valves Klassen, `FakeOpenVr` in den Tests). Gegenargument A4: die zweite
   Implementierung lebt nur in den Tests; ohne sie wäre der Quit unter blockiertem UI-Thread nie automatisch getestet.
4. Quelle der Valve-Dateien ist der Tag v2.15.6, der Spike nur Vergleich (Ergebnis: Blobs identisch).
5. Lizenz im Publish als `openvr\LICENSE.txt`: `LICENSE` im Wurzelordner ist CargoPlans MIT-Lizenz.
6. Log in `cargoplan.log` mit Kontext `VR`; ob die Zeiten je Update (E5 S14.0) eine eigene Datei brauchen, entscheidet
   T14.2.
7. E2: eigener Fake-Test „Quit, während A auf `ImageLoaded` wartet“ → Ack + Shutdown, kein `Show(A)`.
8. E3: Zeile „README-Credits nennen OpenVR“ in T14.6.

**Pin geprüft (27.11.2026):** Download vom Tag v2.15.6 (`raw.githubusercontent.com/ValveSoftware/openvr/v2.15.6/…`),
Git-Blobs identisch mit `spike/s14-vr`; Upstream hat LF, `git ls-files --eol` zeigt alle drei als `attr/-text`.

| Datei | Bytes | SHA256 |
|---|---|---|
| `openvr_api.dll` (`bin/win64`) | 837 272 | `bab8ac6ef64e68a9ca53315b0014d131088584b2efdfa6db511d67ec03cfcb4a` |
| `openvr_api.cs` (`headers`) | 371 580 | `c17e878b7b3b925d1f22ef5382561389c47db8b92019de840705ff5ff28c317a` |
| `LICENSE` | 1 488 | `f56ff606104d4ef18e617921a75c73ad73b5a1a1d70c69590c29de16919e04ad` |

Authenticode der DLL: `Valid`, `CN=Valve Corp., O=Valve Corp., L=Bellevue, S=Washington, C=US`, Zeitstempel DigiCert.

**Tests (erst rot: CS0234/CS0246, `f94a77d`):** `VrPlacementTests` (9), `OpenVrSessionTests` (17, 15 Wiederholungen
grün), `VrOverlayHostTests` (2), dazu `StartOptionsTests` und `OverlayViewModelTests` (je +2). `dotnet format` sauber.

**Gate (27.11.2026, Debug-Build, je Lauf eigener `--data-dir`; SteamVR mit Luma über VRto3D):**

| Fall | Ergebnis | Beleg |
|---|---|---|
| Invariante 3: ohne `--vr-dev` | **bestanden** | `openvr_api.dll` nicht im Prozess; mit `--vr-dev` geladen |
| 1 SteamVR aus, Start | **bestanden** | `Init_NoServerForBackgroundApp` in 74,1 ms, Notice, App läuft, Exit 0 |
| 2 Quit (Ack + Shutdown) | **bestanden** | SteamVR per Fenster geschlossen: quittiert und heruntergefahren in 62,7 ms, App läuft, Notice (Martin); vorher beim SteamVR-Neustart während der Einrichtung 63,2 ms |
| 3 Quit bei blockiertem UI-Thread | **bestanden** (2. Versuch) | Ctrl+Alt+B 14:24:42,04; vrserver „Sending Quit event“ 14:24:45,356, Pipe zu 45,373, unser Log 45,435 → **79 ms**; UI wieder 14:25:02, Notice „…once SteamVR runs“ (Martin) |
| 4 Toggle ohne SteamVR / nach Neustart | **bestanden** | NoServer in 61,5 ms; nach SteamVR-Neustart dieselbe Instanz verbunden in 44,3 ms, Testbild wieder da (Martin) |
| 5 `openvr_api.dll` fehlt | **bestanden** | Kopie des Build-Ordners ohne DLL: „doesn't load“, eigene Notice, App läuft, Exit 0 |
| 6 zweite Instanz | **bestanden** | `CreateOverlay: KeyInUse`, Shutdown, Notice, Exit 0; Testbild der ersten bleibt (Martin) |
| Testbild in der Brille | **bestanden** (Martin) | beide Augen, rot oben links, grün oben rechts, blau unten links, weiß unten rechts |
| Packaging | **bestanden** | `publish.ps1 -Version 0.8.1` lokal: 392 Dateien in `current\` (+ `openvr_api.dll`, `openvr\LICENSE.txt`), ZIP 97 735 143 B; Linux-Tarball 328 Dateien unverändert |

- Init als Background-App mit SteamVR 44,3–57,0 ms, Testbild 27–33 ms danach geladen und gezeigt.
- **Erster Versuch Fall 3 ungültig:** SteamVR schickte während des Blocks keinen Quit (vrmonitor „quit all“ erst
  13:50:23, 30 s nach CargoPlans Ende); Windows beendete CargoPlan über den Dialog „reagiert nicht – Programm
  schließen“ (Ereignis 1002 „Application Hang“, 13:49:53; per Dialog geschlossen: ja), dazu ein zweites Ctrl+Alt+B
  nach dem ersten Block. Kein Befund am Quit-Pfad; im Gate CargoPlan während des Blocks nicht anfassen.
- **Testzahlen (Vorbehalt der Abnahme):** sauberer Worktree auf `4b5e8e7` Core 2543, App 2344, Import 430, Ocr 34. Core
  ist seit v0.8.0 unverändert (`git diff v0.8.0..4b5e8e7 --stat -- tests/CargoPlan.Core.Tests src/CargoPlan.Core` leer;
  v0.8.0 sauber 2543). Die gemeldeten 2549 waren 2551 im Arbeitsordner minus 2 angenommene Scratch-Tests; es sind vier
  gitignorte Dateien (`Scratch*.cs`, alle vor T14.0) mit 8 Fällen.
- Beim Verbinden stand der Kopf auf y = 1,60–1,67 m (S14.0 offener Punkt 1); `SeatedZeroPoseReset` behandelt T14.3b.

### [x] T14.2 Feed: Aufnahme, Double-Buffer, Dirty-Signal (27.11.2026, abgenommen 27.11.)

**Warum:** Das Bild muss das Overlay zeigen, ohne das Spiel, den UI-Thread oder den Scan zu stören, und ohne Änderung
nichts kosten.
- Aufnahme-Thread: `PrintWindow PW_RENDERFULLCONTENT`, Rot/Blau-Tausch, Color-Key aus dem Fensterhintergrund der
  Preferences mit **Toleranz ±1 je Kanal** (Kantenglättung, Auflage 2 S14.0), Cursor (`GetCursorInfo` + `DrawIconEx`)
- Double-Buffer: Upload ins verborgene Overlay, Flip erst nach `VREvent_ImageLoaded`; ein neues Bild ersetzt ein
  wartendes
- Dirty-Signal vom UI-Thread statt `CompositionTarget.Rendering`, ≤ 15 Hz
- Pause während der Scan-Aufnahme (D100-Addendum), je Update die Wartezeit in `PrintWindow` im Log (E5 S14.0)
- Fenster > 4096 px Kante → Notice (verkleinern oder ablehnen entscheidet der Plan)
- `--measure-frames vr` mit Zeile unter „Befehle“ in CLAUDE.md

**Akzeptanz:**
- Tests für Tausch und Key am synthetischen Bild (Hintergrund ±1 je Kanal → transparent, ±2 → deckend) und für die
  Flip-Folge (kein Flip vor `ImageLoaded`)
- **Gate G3 über dem Spiel wie S14.0** (5 Runden, Median, `vr` ≤ `hull_c` + 2 pp) **mit** Tausch, Double-Buffer und
  Dirty-Signal (Auflage 3 S14.0)
- **Ruhezustand ≈ 0 Aufnahmen/s**: Zahl der Aufnahmen über 60 s ohne Eingabe im Log (Auflage 3 S14.0)
- Speicher-Plateau wie K2 S14.0 (2 min, Working Set alle 10 s, GDI konstant)
- F3 mit laufendem Feed wie G7: Scans kommen in den Plan, `skip.cloak` im Log
- In der Brille kein Flackern beim Hovern und Drehen, Farben und Transparenz richtig (Martin)

**Präzisierung in der Planphase, ratifiziert durch Freigabe (27.11.2026, K1–K11 mit E1–E4):**
1. K1 Dirty-Signal: `Dispatcher.Hooks.OperationCompleted` auf Operationen der Priorität `Render` und `Input` (dort
   layoutet und rendert WPF; `Input` = hochgestuftes Rendern); die App-Timer laufen auf `Background`. Gegenargument:
   WPF-Interna, kein Vertrag; Wächter `RenderSignalTests` (Brush-Farbe, Kamera, Animation, Ruhe).
2. K2 Nachlauf-Aufnahme 100 ms nach dem letzten Signal: WPF zeichnet auf seinem Render-Thread nach der Render-Operation.
3. K3 Cursor: Poll alle 33 ms auf dem Aufnahme-Thread, Änderung im Fenster oder Verlassen = dirty, volle Aufnahme;
   Neuzeichnen nur des Cursors → Backlog.
4. K4 > 4096 px ablehnen statt verkleinern, Notice bis das Fenster wieder passt.
5. K5 (ersetzt E5 S14.0): je 10 s eine Zeile `feed:` in `cargoplan.log`, solange verbunden (Zahlen, `PrintWindow`
   Median/p95/max, `prep`, `upload`, Working Set, GDI), dazu eine Zeile je `PrintWindow`-Wartezeit > 100 ms; keine
   Zeile je Update (bei 15 Hz rotierte das Log nach ≈ 15 min).
6. K6 Testbild entfällt, Nachfolger: Tausch-Test, Key-Tests ±1/±2, „…first_frame_in_A“, „A_quit_while_A_is_still_loading…“
   mit Feed-Bild.
7. K7 Zwangsmodus Ctrl+Alt+F unter `--vr-dev` (fällt mit T14.3b): jeden Takt aufnehmen und hochladen.
8. K8 nur das Overlay-Fenster wird gespiegelt; Popups (Schiffsliste, Tooltips, Kontextmenüs), Editor und Settings nicht →
   Known issue T14.6 und Backlog (E2). **E1:** die Ecken (`CornerRadius` 4 des Wurzel-`Border`) werden nach dem Key
   maskiert (Alpha 0), eine Maske je Fenstergröße, statt Known issue.
9. K9 Key = `WindowBackgroundBrush` des Fensters, beim Signal auf dem UI-Thread gelesen, vormultipliziert, RGB bleibt
   vormultipliziert (wie G5).
10. K10 Scan-Pause `VrScanPause` um die ganze Scan-Aufnahme, dazu `Cloaked(hwnd)` vor jedem `PrintWindow`.
11. K11/E4 `--measure-frames vr` = Feed auf dem Messfenster mit der `hull_c`-Szene, genau wie S14.0; ohne Verbindung am
    Ende „VR NOT CONNECTED“ und Exit 1.
12. E3 Known-issue-Zeile „Cursor erst über dem Fenster sichtbar“ steht in T14.6.

**Nach Gate G3 (27.11.2026), ratifiziert durch Martin:** Höchsttakt 10 Hz statt 15 Hz (`VrFeed.MinInterval` 100 ms),
G3 neu messen. Test `A_cloaked_window_is_taken_again` mit zwei Cloaks (bei 10 Hz fallen Wiederholung und Nachlauf auf
denselben Takt), per Mutation rot gesehen. Der Scan in VR wird zuerst gemessen (`--keep-scans`, 10 F3 in natürlicher
Haltung), dann entschieden; die Scan-Pause wird mit Ctrl+Alt+F belegt.

**Tests (erst rot: CS0246, `4c601a7`):** `FramePixelsTests` (10), `VrOverlayHostTests` (7, ersetzt die 2 Testbild-Tests),
`VrFeedTests` (17), `VrScanPauseTests` (4), `RenderSignalTests` (7), `OpenVrSessionTests` (17 → 24); zehn Läufe in
Folge grün (Feed, Session, Signal). Mutationen je einmal rot: Tausch aus (`…swaps_red_and_blue`), Filter des Signals aus
(`At_rest_there_is_no_signal`), Flip ohne offenen Load (`Destroy_forgets_a_load_in_flight`). `dotnet format` sauber.
Testzahlen im sauberen Worktree auf `2e11115`: Core 2543, App 2394 (+50 zu T14.1), Import 430, Ocr 34.

**Eigene Läufe (27.11.2026, SteamVR ohne Brille, je Lauf eigener `--data-dir`):**

| Lauf | Ergebnis |
|---|---|
| `--measure-frames vr` ohne SteamVR | `Init_NoServerForBackgroundApp` in 74,3 ms, Ergebniszeile „VR NOT CONNECTED“, Exit 1 |
| `--measure-frames vr`, Debug | verbunden in 60,1 ms; je 10 s 149/148 Aufnahmen (14,9 Hz), 147/148 Uploads, 146/149 Flips; `PrintWindow` 9,2/15,8/52,1 und 7,6/11,3/11,9 ms; `prep` 6,8 / 4,9 ms Median; GDI 35 konstant |
| `--measure-frames vr`, Release | 148/149 Aufnahmen, `prep` 1,0 / 0,9 ms Median (p95 1,8 / 1,2), Upload 0,7 ms; Working Set 289 → 296 MB, GDI 35 |
| Ruhezustand: Overlay mit `--vr-dev`, Release, 75 s ohne Eingabe | Start 4 Aufnahmen (1 Upload, 3 unverändert), danach **6 × 10 s mit `captures=0`**; Working Set 260–264 MB, GDI 47 konstant |
| Gate-Skript G3, 1 Runde, `--over-game` ohne SC (Desktop) | `hull_c` 0,3 %, `vr` 6,1 % spät (+5,8 pp; S14.0 am Desktop +6,2 pp bei 15 Hz); „holo no“ bei beiden Zielen (kein Hull-C-Holo im Cache dieses Datenstands), Vergleich gleich |

**Gate (27.11.2026, Release, SteamVR mit Luma über VRto3D, SC im Vordergrund):**

| Gate | Ergebnis | Beleg |
|---|---|---|
| G3 über dem Spiel, 5 Runden, 15 Hz | **gerissen** (+3,2 pp, Regel ≤ 2 pp) → 10 Hz, neu messen | `hull_c` 5,9 / 6,6 / 6,4 / 6,0 / 5,6 → **6,0 %** (55,3–60,5 fps); `vr` 7,9 / 12,0 / 8,8 / 9,2 / 12,4 → **9,2 %** (42,0–56,3 fps); Feed 149 Aufnahmen je 10 s, `PrintWindow` 11–14 ms Median, einmal 135 ms; das Messziel dreht 30 s ohne Pause (Dauer-15 Hz), im Ruhezustand nimmt der Feed nichts auf |
| Speicher-Plateau, Zwangsmodus | **bestanden** | 2 min 39 s Ctrl+Alt+F, 128 Aufnahmen je 10 s, Working Set 286,8–294,8 MB ohne Trend, GDI 47 konstant |
| F3 mit laufendem Feed (G7) | Scans **bestanden**, Pause nicht belegt | zwei Scans `Added`, Taste → Notice 3 106 / 3 062 ms; `cloak=0`, weil der Feed während beider Scans ruhte (kein Takt zum Auslassen) |
| Brille | **bestanden** (Martin) | kein Flackern, Farben und Transparenz richtig |
| G3 über dem Spiel, 5 Runden, 10 Hz | **knapp gerissen, angenommen** (+2,4 pp; Martin: T14.5 prüft im Spiel) | `hull_c` 8,6 / 8,3 / 8,8 / 7,4 / 10,5 → **8,6 %** (59,1–60,0 fps); `vr` 12,2 / 11,0 / 6,8 / 12,2 / 7,5 → **11,0 %** (55,9–57,3 fps); Feed 99 Aufnahmen je 10 s, `PrintWindow` 10–12 ms Median |
| Scan-Pause, 3 F3 mit Zwangsmodus | **durch Tests belegt**, im Spiel nicht getroffen (Martin) | `cloak=0`: die Pause dauert so lange wie die Aufnahme (`captureMs` 20–31 ms), bei 10 Hz trifft ein Takt sie mit ≈ 25 % je Scan; drei Fehlschläge in Folge ≈ 42 % |
| VR-Scan, natürliche Haltung (`--keep-scans`) | **0 von 6 übernommen** | 4 × `NoContractInFrame`, 2 × `Incomplete`; die Bilder zeigen scharfen, großen Text, aber nur einen Ausschnitt des Vertrags (Zoom ≈ 2×): einmal alle Lieferzeilen lesbar, aber ohne Titel und Reward; einmal `O/15` statt `0/15` gelesen |

**Befund F3 in VR (Martin):** Der Desktop-Mirror von SC ist gezoomt, damit auch das mobiGlas. Die zwei Scans gelangen nur,
weil Martin beim F3 in den Mirror geschielt und den Kopf so gehalten hat, dass der Vertrag im Scanbereich lag. Ein
Spieler, der das nicht tut, hat den Text nicht im festen Ausschnitt (D99) → Scan scheitert. Das betrifft Invariante 2
(„F3 wie heute“), nicht den Feed. Ein Scan aus dem Compositor-Bild (`GetMirrorTextureD3D11`) löst das nicht: die Lage
des mobiGlas hängt dort ebenso an der Kopfhaltung, dazu Perspektive und ein D3D11-Gerät (Pfad c).

**Offen nach T14.2 (Martin: erst mehr Daten):** Die Bilder zeigen, dass nicht die OCR scheitert, sondern der feste
Ausschnitt: der Vertrag ist durch den Zoom größer als der Scanbereich. Ansatz für später: das ganze Mirror-Fenster in
halber Auflösung lesen (ähnlich viele Pixel wie der Ausschnitt am Monitor). Nächster Schritt: ≈ 10 Verträge in
natürlicher Haltung, je F3 (`--keep-scans`) und ein ganzes Fensterbild (Win+Alt+Druck); dann entscheidet Martin zwischen
Spike vor T14.3 und Known issue für v0.9.0.

**Zweite Serie (27.11.2026, 16:29–16:30, `--keep-scans`, natürliche Haltung laut Martin):** 9 von 10 `Added` (ein F3 während eines laufenden Scans:
`Busy`, zu Recht verworfen), 1 × `NoContractInFrame` (oberste Lieferzeile am oberen Rand abgeschnitten). Der Ausschnitt
zeigt jeweils die rechte Hälfte des Vertrags: `PRIMARY OBJECTIVES` und alle Lieferzeilen, aber **nie Titel, Reward und
Ansicht**. Folgen auch bei Erfolg: jeder Scan braucht eine zweite Lesung (`doubt (NoReward)`, Taste → Notice ≈ 4 s statt
≈ 2–3 s); `View = Unknown` und kein Reward → keine Beobachtung für den Plan-Reiter (`ToObservation`,
`RoutesBook`), das Füllen einer Route hängt vermutlich ebenfalls daran (nicht geprüft). Die 6 F3 der ersten Serie waren
alle (Martin), kein verpasster Hotkey. Ganze Fensterbilder (Win+Shift+S) liegen nicht vor: nicht gespeichert, nur in der
Zwischenablage.

**Entscheidung (Martin, 27.11.2026): Known issue und Doku, kein Spike.** Befund Martin: mit dem Blick auf Reward und
Vertragstext beim F3 liegt der Vertrag vollständig im Scanbereich und wird zuverlässig gelesen. Daraus: Wiki-Satz und
Known issue in T14.6, Gate-Punkt in T14.5, Backlog-Zeile „Vertrag im ganzen Mirror suchen“.

### [x] T14.3a Settings-Format: `vr`-Abschnitt und Reader-Toleranz (27.11.2026, abgenommen 28.11.)

**Warum:** Platzierung und Schalter brauchen einen Ort in settings.json, und ab jetzt soll ein neuer Abschnitt den
Rückweg auf eine Version, die ihn nicht kennt, nicht mehr kosten (D105-Addendum T14.0). Reines Format, ohne Brille.
- `vr { enabled, yawDegrees, pitchDegrees, distanceMeters, heightMeters, widthMeters, opacity }` optional, Schema 3
  bleibt; fehlt oder `null` → Defaults aus / 30 / 0 / 1,2 / 0 / 0,5 / 1,0 (Auflage 5 S14.0); ungültige Werte →
  Korrekturzeile (D34), Bereiche im Plan
- Reader hält unbekannte **Top-Level-Abschnitte** (Objekte auf oberster Ebene) und schreibt sie unverändert zurück;
  unbekannte Schlüssel in bekannten Abschnitten bleiben Fehler
- `docs/settings-format.md`: Abschnitt `vr` und die Toleranz

**Akzeptanz:**
- Rundweg-Tests, erst rot gesehen, für jeden Zustand (Lehre B18): fremder Abschnitt → laden → speichern → wertgleich
  zurück; fremder Abschnitt neben `vr`; Tippfehler in einem bekannten Abschnitt → weiter „settings not loaded“; fremder
  Skalar auf oberster Ebene → Verhalten im Plan festgelegt und getestet
- `vr` fehlt → kein `vr` geschrieben, bis sich etwas ändert (D31); bestehende Settings-Tests unverändert grün

**Präzisierung in der Planphase, ratifiziert durch Freigabe (27.11.2026, Punkte 1–6 mit K1 und E1; D105-Addendum T14.3a):**
1. `vr` wird nur geschrieben, wenn es gesetzt ist (`JsonIgnore(WhenWritingNull)`, Leser nehmen `EffectiveVr`): ohne
   VR-Nutzung bleibt der Weg zurück auf v0.8.0 offen; der Known issue in T14.6 gilt nur, wenn `vr` gesetzt ist.
2. Ein behaltener Abschnitt gibt eine Logzeile je Load (`kept unknown section(s) …`), keine Notice. **K1:** ähnelt sein
   Name einem bekannten (case-insensitiv gleich oder Editierabstand ≤ 2), kommt eine Korrekturzeile dazu: „section
   "hotkey" is unknown and kept as it is – did you mean "hotkeys"? Those settings use their defaults.“
3. Nur Objekte sind tolerant; ein fremder Skalar, ein Array oder `null` auf oberster Ebene kostet weiter die Datei.
4. Abtrennen im Baum nach `Migrate` statt `[JsonExtensionData]` (Zusammenspiel mit `Disallow` undokumentiert, A3);
   bekannte Namen aus dem generierten Vertrag (`[JsonIgnore]`-Properties stehen darin ohne Getter und Setter und zählen
   nicht); `Save` schreibt über einen Pfad (Baum → `Utf8JsonWriter`).
5. Bereiche, außerhalb geklemmt mit Zeile (D31): `yawDegrees` −90…90 (positiv = rechts), `pitchDegrees` −60…60
   (**E1:** positiv = oberhalb der Blickhöhe; die Formel setzt T14.3b um), `distanceMeters` 0,3…5, `heightMeters` −1…1,
   `widthMeters` 0,1…3, `opacity` 0,1…1.
6. `VrOffset.Default` = `From(VrSettings.Default)`; der Mirror des Overlays nimmt den Offset der Start-Settings,
   `--measure-frames vr` die Defaults (vergleichbar mit S14.0).

**Befund bei der Umsetzung:** „bestehende Settings-Tests unverändert grün“ und die Regel widersprechen sich an zwei
Zeilen von `SettingsMigrationTests.An_unknown_key_still_costs_the_file`: `"hotkey": { }` (Schema 2) und `contractTracker`
in Schema 3 sind unbekannte Objekte und werden jetzt behalten. Nachfolger:
`A_section_nobody_knows_is_kept_after_the_migration` (hotkey → K1-Zeile, contractTracker → keine Zeile; Schema 2 verliert
`contractTracker` weiter durch die Migration). Alle übrigen Settings-Tests laufen unverändert, auch die Byte- und
Texttests des Schreibens (`Ctrl+Alt+L`, camelCase, Reihenfolge).

**Tests (erst rot: CS0234/CS0117/CS1061/CS0103):** `SettingsStoreTests` +30 Fälle (fremder Abschnitt verschachtelt mit
Array und `+`, neben `vr`, zwei Abschnitte, Schema 2 nach der Migration; fremder Skalar/Array/`null` und Tippfehler in
`vr`/`routes` → Datei ungültig; Logzeile; K1 für `hotkey`, `Hotkeys`, `apperance`, `ROUTES`, keine Zeile für `future`,
`effectiveVrr`, `unknownSections`; `vr` fehlt/`null` → nicht geschrieben; Rundweg aller sieben Werte; Teil-`vr`; je Wert
geklemmt), `SettingsSessionTests` +2 (fremder Abschnitt überlebt Bounds, Look, Routes, Hotkey ohne `vr`; `vr` überlebt
eine andere Änderung), `SettingsMigrationTests` −2 Zeilen +2 Nachfolger, `VrPlacementTests` +1. Mutationen je einmal rot:
Anhängen beim Speichern aus (5 Tests), Get/Set-Filter aus (`effectiveVrr`, `unknownSections`), `WhenWritingNull` aus
(`…writes_no_vr`, Session-Test, die drei erwarteten Dateien von `An_old_form_loads…`). `dotnet format` sauber.
Testzahlen im sauberen Worktree auf `e59dc92`: Core 2543, App 2427 (+33 zu T14.2), Import 430, Ocr 34.

**Handlauf (27.11.2026, Debug, eigener `--data-dir`):** Datei mit `future` (verschachtelt), `hotkey` und
`"vr": { "widthMeters": 9 }`: Start ohne „settings not loaded“; Log `kept unknown section(s) "future", "hotkey" as they
are`; zwei amber Zeilen „vr.widthMeters 9 is outside 0.1–3, using 3.“ und die K1-Zeile für `hotkey`; Fenster
verschoben → gespeichert mit `future` und `hotkey` wertgleich am Ende, `vr` mit `widthMeters` 3, alter Stand als
`settings.json.bak`. `vr` steht in der Datei nach `holoOpacity` (Reihenfolge des Generators: Parameter ohne
Body-Property zuerst), wie `ship` und `overlay`; kosmetisch, kein Leser hängt an der Reihenfolge.

### [x] T14.3b Platzierung: Hotkeys, Recenter, Place, Reset (28.11.2026, abgenommen 29.11.)

**Warum:** Wo das Overlay hängt, entscheidet der Spieler per Taste, und es muss dort bleiben, auch wenn die Kette den
Ursprung verschiebt (S14.0 offener Punkt 1).
- `hotkeys.toggleVr`, `hotkeys.recenterVr` und `hotkeys.placeVr` (K1 der Freigabe), Default `null`;
  D35/D104-Addendum: Numpad ohne Modifier, `VK_NUMPAD5` und `VK_CLEAR` = eine Belegung (NumLock an/aus, G4 S14.0)
- **Recenter** (Connect, `recenterVr`, Reset): Referenz-Yaw := Kopf-Yaw jetzt, gespeicherten Offset aus `vr` anwenden
- **Place** (`placeVr`, K1; ersetzt „Place in current view“): solange gehalten, hängt das Overlay kopffest vor dem Kopf;
  beim Loslassen werden `yawDegrees` und `pitchDegrees` aus der Pose gesetzt, geklemmt und gespeichert
- `VREvent_SeatedZeroPoseReset` → Recenter mit der neuen Pose (Auflage 1 S14.0: der Reset kommt 13–18 s nach dem
  Connect von unbekannter Quelle; wir reagieren auf das Event, statt auf Timing zu hoffen)
- Toggle aus den Settings (`vr.enabled`) statt Entwickler-Schalter

**Akzeptanz:**
- Tests: Numpad 5 mit NumLock an und aus löst dieselbe Belegung aus; ein Reset-Event wendet die Platzierung neu an
  (Zustandsautomat ohne SteamVR); Defaults aus T14.3a greifen; Place nach K1 d) (Poller-Flanken, Transform folgt der
  Pose, Offset aus Pose minus Referenz, Recenter stellt die Lage wieder her, Klemmung, Loslassen ohne Drücken = No-op)
- A13: alle Schreiber von `NoticeSource.Vr` gegrept, Zusammenspiel getestet (Fehler dürfen verschwinden, Hinweise
  bleiben stehen)
- **Gate (Martin, Brille):** dreimal Recenter in verschiedene Blickrichtungen, Overlay jeweils 30° rechts; nach dem
  Reset 13–18 s nach dem Connect steht es weiter relativ zum Kopf; Yaw im Log; Place: `Num0` halten (**NumLock an**,
  H1), nach links unten schauen, loslassen → Overlay bleibt dort; Numpad 5 → steht wieder dort; settings.json zeigt die
  neuen `yawDegrees` und `pitchDegrees`

**Präzisierung in der Planphase, ratifiziert durch Freigabe (28.11.2026, Punkte 1–10 mit K1, Hinweise H1–H3):**
1. **Numpad:** ohne Modifier `Num0`–`Num9`, `NumAdd`, `NumSubtract`, `NumMultiply`, `NumDivide`, `NumDecimal`
   (`+` trennt die Teile, daher ausgeschrieben). `Num5` = `VK_NUMPAD5` oder `VK_CLEAR` (`HotkeyParser.AlternateKey`),
   ein aufgenommenes `VK_CLEAR` wird `Num5`; die übrigen Ziffern und `NumDecimal` feuern nur mit NumLock an (ohne
   NumLock sind es die Codes der Navigationstasten). Shift allein + Numpad abgelehnt (Windows dreht es zu NumLock aus).
2. **Toggle = `vr.enabled`:** `ToggleVr` schreibt `vr.enabled` (`SettingsSession.ChangeVr`); eine Sitzung, die von
   selbst endet, ändert nur `IsVrOn`. Start mit `enabled` → VR an nach dem ersten Frame. Gegenargument: wer mit
   `enabled` flach startet, bekommt bei jedem Start „SteamVR is not running“.
3. **VR-Hotkeys nur geschrieben, wenn gesetzt** (`WhenWritingNull`): sonst kostete jeder Save v0.8.0 die Datei; Clear
   entfernt sie (abweichend von D35).
4. **Reset = Recenter mit der neuen Pose** (Design §3.3); `StandingZeroPoseReset` nur ins Log.
5. **Platzierungsformel mit Pitch** (E1 T14.3a): `t = R · (0, 0, −distance) + (0, height, 0) + Kopfposition`, bei
   Pitch 0 wie bisher; Kopf-Pitch `asin(−m6)`.
6. Recenter und Place bei VR aus: `CanExecute = IsVrOn`, in der Sitzung ohne Verbindung verworfen; kein Thread.
7. **`--vr-dev` entfällt** samt `VrDevKeys` (Ctrl+Alt+V/B/F), `VrFeed.Forced`, `VrMirror.Feed`, Test
   `Forced_captures_every_tick_without_a_signal` (Funktion entfällt, kein Nachfolger) und den `--vr-dev`-Zeilen in
   `StartOptionsTests` (Nachfolger `Vr_dev_is_gone_and_ignored`); die Gate-Werkzeuge bleiben in der Historie.
8. Doku der Hotkeys in `settings-format.md` schon hier statt in T14.4.
9. Für das Gate setzt Martin die Hotkeys von Hand in settings.json; bis T14.4 prüft `HotkeysViewModel` keine Konflikte
   mit den VR-Hotkeys.
10. **Place im Detail (K1):** beim Loslassen `yawDegrees` = Drehung von der Referenz nach rechts (OpenVR: Referenz −
    Kopf-Yaw, auf ±180° normiert), `pitchDegrees` = Kopf-Pitch, beide auf die T14.3a-Bereiche geklemmt (Logzeile);
    Referenz nur in der Sitzung, Kopfposition immer die aktuelle, `heightMeters` gilt schon beim Halten (kein Sprung).
    Gespeichert über einen eigenen Callback `placed` (VR-Thread → `Dispatcher.InvokeAsync` → `ChangeVr`), nicht über
    `VrReport` (A13). Disconnect beim Halten beendet ohne Speichern; Recenter oder Reset beim Halten verschiebt nur die
    Referenz. Loslass-Flanke auch ungeschärft, wenn der Druck gefeuert hat.
11. **H3:** ein Event `VrGestured` mit `VrGesture { Recenter, BeginPlace, EndPlace }` statt drei; `EndPlaceVr` ohne
    CanExecute.

**A13 (`SetNotice(NoticeSource.Vr`):** ein Schreiber, `OverlayViewModel.ApplyVrReport` (vorher das `Apply`-Lambda in
`App.ComposeVr`), gespeist nur aus den Reports der Sitzung; das Platzieren meldet über `placed`, nie über die Zeile.
Zusammenspiel getestet: Closed-Hinweis bleibt nach Recenter/Place bei VR aus, Erfolg nach NotRunning löscht die Zeile,
TooLarge verschwindet, wenn das Fenster passt, die Hotkey-Zeile bleibt unberührt.

**Tests (erst rot: CS0117 `HotkeyAction.ToggleVr`):** `HotkeyParserTests` (Numpad ohne Modifier, kanonisch, Shift
allein abgelehnt, `VK_CLEAR` → `Num5`, `AlternateKey`), `HotkeyPollerTests` (`Num5` auf beiden Codes, Halten über beide,
`Num8` nicht auf `VK_UP`, Loslass-Flanke genau einmal, auch über beide `Num5`-Codes und ungeschärft, keine ohne Druck
oder Anmeldung), `VrPlacementTests` (Pitch auf dem Bogen zum Kopf, Hold, Release mit Normierung und Klemmung, Lage nach
Recenter), `OpenVrSessionTests` (Recenter, Recenter aus, Seated-/Standing-Reset, Quit vor Reset, Place folgt zwei
Posen, Release → `placed` und Recenter mit dritter Pose, Klemmung, Release ohne Press, Aus beim Halten),
`SettingsStoreTests`/`SettingsSessionTests` (VR-Hotkeys lesen, nicht geschrieben ohne Wert, Rundweg, `ChangeVr`,
Clear entfernt), `OverlayViewModelTests` (Toggle-Event, Report ohne Toggle, CanExecute, Gesten, A13),
`StartOptionsTests` (`--vr-dev` ignoriert). Fünf Läufe in Folge grün (Session, Poller, Placement). Mutationen je
einmal rot: Alternativ-Code aus (2), Loslass-Flanke aus (3), Seated-Reset ignoriert (1), Release ohne Klemmung (5),
`WhenWritingNull` aus (3). `dotnet format` sauber.
Testzahlen im sauberen Worktree auf `5bdad5f`: Core 2543, App 2494 (+67 zu T14.3a), Import 430, Ocr 34.

**Gate (29.11.2026, Release, SteamVR mit Luma über VRto3D, Martin):**

| Gate | Ergebnis | Beleg |
|---|---|---|
| 1 settings.json von Hand | eingerichtet nach Reparatur | der erste Versuch kostete die Datei („A key appears twice … Key: hotkeys“): der Schnipsel der Anleitung stand als zweiter `hotkeys`-Block neben dem bestehenden; aus `settings.json.bak` zusammengeführt, danach geladen |
| 2 dreimal Recenter, 30° rechts | **bestanden** (Martin) | je Num5 `placed (recenter)` mit dem Yaw im Log, z. B. headYaw −12,9° → overlayYaw −30,4°, headYaw 9,9° → −7,6° (userYaw 17,6° aus dem Place davor) |
| 3 Reset nach dem Connect | **bestanden** (Martin) | Connect 06:57:37,51Z, `placed (seated zero pose reset)` 06:57:49,86Z (12,3 s), Kopf (0, 0, 0); das Overlay blieb relativ zum Kopf |
| 4 Place (Num0, NumLock an) | **bestanden** (Martin) | drei Releases, zuletzt „headYaw −5,5° reference 12,0° → userYaw 17,6° pitch −1,0°“; Num5 stellte die Lage wieder her; settings.json `yawDegrees` 17,55, `pitchDegrees` −0,98 |
| 5 Toggle und Neustart | **bestanden** (Martin) | Ctrl+Alt+V „turned off“; Neustart „vr.enabled: on after the first frame“ |
| Tests | **bestanden** (Martin) | |

**Befund beim Gate (Martin): nach dem Schließen bleibt das Bild eingefroren in der Brille.** Nicht unser Overlay:
CargoPlan meldet „turned off in 63.3 ms“, der Compositor zur selben Zeit „Process CargoPlan.App (8704) disconnected“;
`vrto3d.txt` danach „Unload = CargoPlan.App.exe“ und „Dx11Renderer: app-disconnect – caches cleared, renderer paused“.
Ohne laufendes Spiel hält VRto3D CargoPlan für die App, pausiert beim Trennen seinen Renderer, und die Luma zeigt das
letzte Bild weiter. Folgt in T14.5 (mit SC) und T14.6 (Known issue).

**S14.0 offener Punkt 1 geklärt:** den Reset 13–18 s nach dem Connect löst **VRto3D** aus, als Antwort auf unseren
Connect: `vrto3d.txt` „TriggerOpenVRRecenter[auto_focus#1]: ResetZeroPose issued“, der Compositor meldet
„VREvent_StandingZeroPoseReset (bResetManually)“. Offen: ob das mit laufendem SC auch dessen Sicht recentert (T14.5);
ob ein VRto3D-Profil `SC-CargoPlan.exe_config.json` `auto_focus` abschaltet, ist nicht belegt (A3).

**Eigene Läufe (28.11.2026, Debug, je Lauf eigener `--data-dir`, Tasten per `keybd_event`, SteamVR ohne Brille):**

| Lauf | Ergebnis |
|---|---|
| ohne `vr` | `openvr_api.dll` nicht im Prozess (Invariante 3), keine settings.json geschrieben |
| `vr.enabled`, SteamVR aus | „vr.enabled: on after the first frame“, `Init_NoServerForBackgroundApp` in 85,3 ms; `enabled` bleibt `true` |
| `vr.enabled` + drei Hotkeys, SteamVR an | verbunden in 55,5 ms, `placed (connect)` mit Kopf (0; 1,5; 0); `Num5` (0x65) und `VK_CLEAR` (0x0C) je `placed (recenter)`; `Num0` 0,9 s gehalten → „place: held“, „released … userYaw=0.0° pitch=-0.0°“ (Kopf unbewegt); 13 s nach dem Connect kam der Reset von selbst: `standing zero pose reset` und `placed (seated zero pose reset)` mit Kopf (0, 0, 0), also schon im neuen Ursprung (Risiko aus Punkt 4 hier nicht eingetreten); Ctrl+Alt+V → „turned off“; settings.json danach `enabled: false`, `yawDegrees: 0`, VR-Hotkeys wie gesetzt |

### [x] T14.4 Settings-Fenster: Abschnitt „VR“ (29.11.2026, abgenommen 29.11.)

**Warum:** Nichts in settings.json soll von Hand nötig sein (D35); Breite, Abstand und Winkel stellt der Spieler im
Fenster ein.
- Abschnitt „VR“: An/Aus, Breite, Abstand, Yaw, Pitch, Höhe, Deckkraft, „Place in 3 s“ (Countdown, dann die
  Loslass-Logik von `placeVr` mit der Pose am Ende, T14.3b K1); Änderungen wirken sofort
- Hotkey-Aufnahme für `toggleVr`, `recenterVr` und `placeVr` mit der Numpad-Regel aus T14.3b, Konfliktprüfung mit den
  übrigen Hotkeys

**Akzeptanz:** jede Einstellung wirkt ohne Neustart und überlebt einen Neustart; Hotkey-Aufnahme nimmt Numpad 5 ohne
Modifier und lehnt andere Tasten ohne Modifier ab (außer F-Tasten); VR aus → Abschnitt zeigt keinen Fehler; Look
gehört Martin (Taste-Gate).

**Präzisierung in der Planphase, ratifiziert durch Freigabe (29.11.2026, Punkte 1–7, Antworten 1–3, E1; D131-Addendum T14.4):**
1. `SettingsSession.VrChanged` wie `RoutesChanged`; `ChangeVr` vergleicht mit `EffectiveVr`, die geltenden Werte sind
   keine Änderung (ein Reset ohne `vr` in der Datei schreibt keins, T14.3a Punkt 1).
2. `OpenVrSession.Configure` (`VrWish.Configure`, der neueste wartende Offset gewinnt): verbunden Breite, Alpha und
   Lage aus dem **Referenz-Yaw** und der Kopfposition von jetzt (wie das Loslassen, T14.3b Punkt 10; kein Recenter);
   beim Halten nur der Offset (das Folgen nimmt Abstand und Höhe); getrennt gemerkt für den nächsten Connect, ohne
   Thread (Invariante 3); gleicher Offset = nichts.
3. `VrMirror.Configure` reicht durch, vor dem ersten `On` nur gemerkt; `ComposeVr` hängt an `VrChanged`.
4. `VrSettingsViewModel` (WPF-frei, Muster `RoutesSettingsViewModel`): folgt der Session; ein Slider schreibt nur seinen
   Wert gerundet (1°, 0,01 m, Prozent), die übrigen wie gehalten (ein platzierter Yaw 17,55° bleibt); Schalter =
   `IsVrOn` über `ToggleVrCommand` (wie die Taste); „Place in 3 s“ = asynchroner Befehl, nur bei `IsVrOn`, einer zur Zeit.
5. Drei Editoren in `HotkeysViewModel` (`All`, Konfliktprüfung in beide Richtungen), Labels mit „VR“, Hinweis
   „Numpad keys need NumLock on; Numpad 5 works either way.“
6. Abschnitt „VR“ nach „Plan tab“, vor „Updates“; Schritte 1°, 0,05 m, 5 %; `Func<VrSettingsViewModel>` durch
   `OverlayWindow` bis `App`.
7. Doku: `settings-format.md`, D131-Addendum T14.4, Design §3, CLAUDE.md-Zeile VR, dieser Task.
- **Antwort 1:** Place in 3 s: das Overlay folgt dem Kopf ab dem Klick (`BeginPlace`), nach 3 s `EndPlace`, immer
  (`finally`: VR aus oder Fenster zu mitten im Countdown); das folgende Overlay ist das einzige Feedback in der Brille.
- **Antwort 2:** die drei VR-Hotkeys als Zeilen im Abschnitt „VR“ (`VrHotkeysPanel`, DataContext `HotkeysViewModel`),
  kein Verweis im Abschnitt „Hotkeys“.
- **Antwort 3:** **Reset to defaults** (D30, Pflicht je Abschnitt): Yaw, Pitch, Abstand, Höhe, Breite, Deckkraft auf die
  Defaults, An/Aus und Hotkeys bleiben (Muster D63-Addendum), über `ChangeVr`, also live.
- **E1:** Configure wendet jede Raste an, loggt höchstens eine Zeile je Sekunde, die neueste (`ThrottledLine`); Recenter
  und Place loggen weiter jede Anwendung.

**Befund bei der Umsetzung:** `Every_action_has_its_label` (HotkeysViewModelTests) erwartete `All` mit 8 Editoren;
erweitert auf 11 (Nachfolger ist derselbe Test). A3 Slider: ein Slider mit `IsSnapToTickEnabled` rastet nur, was der
Spieler bewegt, nicht einen Wert aus der Bindung (Test `A_snapping_slider_keeps_a_placed_value_and_writes_nothing_back`,
17,55° bleibt beim Öffnen). A13: kein neuer Schreiber von `NoticeSource.Vr`.

**Tests (erst rot: CS0246 `VrSettingsViewModel`, `ThrottledLine`):** `VrSettingsViewModelTests` (neu, 12: Werte beim
Öffnen, Bereiche, Rundung je Slider, Schlüssel, Session-Änderung ohne Rückschreiben, Reset, Schalter folgt `IsVrOn`,
Place nicht ohne VR, Countdown Begin/3/2/1/End, Release bei VR aus und geschlossenem Fenster, Detach, Slider-Raste),
`ThrottledLineTests` (neu, 4), `OpenVrSessionTests` +5 (verbunden, beim Halten, getrennt vor dem Connect, gleicher
Offset, neuester gewinnt mit Logzeile), `HotkeysViewModelTests` +4 Tests mit 7 Fällen (Datei, Num5 mit `VK_NUMPAD5` und `VK_CLEAR` je
VR-Editor, L abgelehnt / F5 angenommen, Konflikt beide Richtungen, `VK_CLEAR` im Konflikt), `SettingsSessionTests` +2
(`VrChanged` einmal, Defaults ohne `vr` schreiben keins), `SettingsWindowXamlTests` +1. Fünf Läufe in Folge grün
(Session, ViewModel, Throttle). Mutationen je einmal rot: gleicher Offset nicht übersprungen (1), Release nur bei VR an
(1), `ChangeVr` gegen `Vr` statt `EffectiveVr` (1), `VrChanged` mit falschem Wert (1), Drossel aus (2), VR-Editoren
nicht in `All` (6). `dotnet format` sauber.
Testzahlen im sauberen Worktree auf `2bc5668`: Core 2543, App 2525 (+31 zu T14.3b), Import 430, Ocr 34.

**Eigene Läufe (29.11.2026, Debug, je Lauf eigener `--data-dir`, SteamVR ohne Brille, Fenster per UI Automation, Tasten
per `keybd_event`):**

| Lauf | Ergebnis |
|---|---|
| Werte live | Breite 0,8 → „configured: … width=0.80 m“ sofort; Yaw-Zug 10→30 in 21 Schritten → 3 Zeilen in 3 s (28,2 / 29,2 / 30,2 s, die letzte mit Yaw 30 und Deckkraft 0,70); Abstand 2,5 nach Aus/An → „configured … distance=2.50 m“ mit dem platzierten Yaw/Pitch |
| Place in 3 s | Button „Placing… 2“ während des Countdowns, „place: held“ 31,36 s → „released“ 34,40 s (3,0 s), danach wieder „Place in 3 s“ und aktiv |
| Schalter | aus → „turned off“, Place-Button inaktiv; an → verbunden in 43,7 ms |
| Neustart | Slider zeigen 0,003° / −22,8° / 2,5 m / 0 / 0,8 m / 70 %, `enabled: true` |
| Reset | Slider 30 / 0 / 1,2 / 0 / 0,5 / 100, Datei `enabled: true`, `recenterVr: "Num5"` bleibt |
| ohne `vr` | Schalter aus, Place inaktiv, kein Fehlertext; Reset → kein `vr` in der Datei, keine VR-Logzeile |
| Hotkey-Aufnahme | VR on/off + L → „Refused: it needs Ctrl, Alt or Win unless it is an F key or on the numpad …“; + `VK_NUMPAD5` → Num5; Recenter + `VK_CLEAR` → „Num5 is already used for VR on / off.“; + F5 → F5; Place + `VK_NUMPAD0` → Num0; Datei `toggleVr` Num5, `recenterVr` F5, `placeVr` Num0 |

Zwei frühe Läufe zeigten Defaults statt der Werte: das Binary stammte aus der letzten Mutation (`VrChanged` mit
`VrSettings.Default`), nach dem Zurückkopieren nicht neu gebaut; mit frischem Build in drei Läufen nicht mehr.

**Gate (29.11.2026, Martin):**

| Gate | Ergebnis |
|---|---|
| Look des Abschnitts (Taste-Gate) | **bestanden** (Martin) |
| Brille: Slider wirken sofort, Place in 3 s, Neustart behält die Werte | **bestanden** (Martin) |

### [x] T14.5 Gate im Spiel (Martin) (29.11.2026, abgenommen 29.11., ohne Merge)

**Warum:** Erst im Spiel zeigt sich, ob der VR-Modus am Aufzug trägt und die Desktop-Bedienung nichts verloren hat; erst
danach wird gemergt (K1).
- Hull A am Aufzug: laden, abhaken, F3 – alles mit VR an
- Hull C im Overlay: Frame-Zeit über dem Spiel mit Feed (`--measure-frames vr`)
- Breitenreihe in 0,1-m-Schritten an der Luma → Default `widthMeters` korrigieren, falls nötig (Auflage 5 S14.0)
- Handling gegen `main`: Gesten der Desktop-Bedienung Soll `main` / Ist, unverändert
- VR-Scan (Befund T14.2): 10 Scans mit Blick auf den Reward, kein `doubt (NoReward)` in `scans.log`, der Plan-Reiter
  trägt die Beobachtungen; unter 8/10 gilt der Backlog-Auslöser „Vertrag im ganzen Mirror suchen“
- VRto3D mit laufendem SC (Befund T14.3b): CargoPlan schließen – bleibt das letzte Bild in der Brille stehen? VR in
  CargoPlan einschalten – recentert VRto3Ds `auto_focus` nach ≈ 12 s auch die Sicht in SC?

**Akzeptanz:** jeder Punkt mit Ergebnis im Task; Abweichungen in der Desktop-Bedienung sind Rückfragen, keine
Abnahme; ~~danach Merge `feat/p14-vr` → `main` per `--no-ff` (Martin pusht)~~ **kein Merge**: der Merge folgt nach
T14.7a (Entscheidung Martin, 29.11.2026, s. u.).

**Präzisierung in der Planphase, ratifiziert durch Freigabe (29.11.2026; Teil 1: Punkte 1–5 mit K1, E1, E2; Teil 2:
Punkte 1–5 mit E1, E2):**
1. G1 Frame-Zeit = G3 wie T14.2 (5 Runden, Median, 10 Hz, `--over-game`). **E1:** Δ ≤ +2 pp bestanden; +2…+4 pp
   angenommen mit Known issue „VR feed costs about N % frame rate while the overlay changes“ (T14.6); > +4 pp =
   Backlog-Auslöser Pfad c eingetreten.
2. **E2:** Breitenreihe als Paar Abstand + Breite (Winkelgröße zählt), Reihe bei 1,2 m und 1,35 m, erster Kandidat
   Martins Profil 0,4 m / 1,35 m; ändern sich die Defaults, gilt das für beide Werte (Tests zuerst).
3. Handling: Ist = Branch **mit VR an**; VR aus prüft CC (Invariante 3); gewollte Änderungen mit D-Addendum (Abschnitt
   „VR“, Numpad ohne Modifier, Hinweistext „… and the numpad“) zählen nicht als Abweichung, wenn Martin sie bestätigt.
4. Datenordner: `main` nie auf dem echten Profil (es trägt `vr`); G2–G5 auf dem echten Profil mit dem Branch-Build;
   Werkzeug außerhalb des Repos (`..\sc-cargoplan-t145-run`: `t145.ps1`, `GATE.md`, Builds, Datenordner, Sicherung).
5. Doku-Fund: in `HotkeysViewModel.cs` stand seit T14.4 der `<summary>` von `ScanHint` über `VrHint`; im T14.5-Commit
   gerichtet.
6. **K1:** CI vor dem Merge – Draft-PR `feat/p14-vr` → `main` nur als CI-Auslöser, grün abwarten, dann lokal
   `--no-ff`, Martin pusht `main` (gilt jetzt für den Merge nach T14.7a).
7. Teil 2: Umbau der Phase nach der Entscheidung unten; T14.5 endet ohne Merge, Run-Ordner und Worktree
   `..\sc-cargoplan-t145-main` bleiben bis zum Gate T14.7a (G1 und B6 werden dort wiederholt). B6 (Holo-Schwelle) wird
   trotzdem gemessen: Vorher-Wert für T14.7a, kein Known issue.
8. Statt des Paars aus E2 übernimmt Martin im Gate **alle sechs Werte** seines Settings-Abschnitts als Defaults: Yaw
   28°, Pitch 1°, Abstand 1,45 m, Höhe 0,10 m, Breite 0,60 m, Deckkraft 100 % (Tests zuerst, s. u.).
9. Nach dem Gate (Martin): Freeze (G5a) ist Merge-Blocker und wird in S14.7 geklärt (G7); VR-Scan (G3) bleibt
   Known issue für v0.9.0 (T14.6), der Backlog-Auslöser „Vertrag im ganzen Mirror suchen“ ist eingetreten.

**Gate (29.11.2026, Release-Build von `feat/p14-vr` 8ec8a0a, SteamVR mit Luma über VRto3D, SC im Vordergrund, Martin):**

| Punkt | Ergebnis | Beleg |
|---|---|---|
| G1 Frame-Zeit über dem Spiel (`t145.ps1 -G3`, 10:28–10:34) | **+3,3 pp → angenommen mit Known issue (E1)** | `hull_c` 2,0 / 1,9 / 2,2 / 0,2 / 0,8 → **1,9 %** (60,2–78,0 fps); `vr` 5,2 / 7,2 / 4,8 / 7,9 / 0,7 → **5,2 %** (59,9–63,8 fps); „holo no“ bei beiden Zielen wie T14.2; wird in T14.7a mit WGC wiederholt |
| G2 Hull B am Aufzug, VR an | **bestanden** mit Befund Holo-Alpha (oben) | Bild stabil nach dem Connect; alle Buttons und Recenter gehen; bedienbar nur mit ESC und der Maus links auf dem Desktop; mit F1 zeigt SC seinen Kreis-Cursor und behält die Maus (Martin) |
| G3 VR-Scan, 10:46–10:47 | **gerissen: 0 von 7 mit Reward** | 6 × `Added`, 1 × `AlreadyInPlan`, alle 7 mit `doubt (NoReward)`, 0 Beobachtungen; Zielnamen am **rechten Rand** abgeschnitten, je Kopfhaltung anders: `to Greycat St` / `to Gre` / `to Greycat §`, `to Ray` / `to Rayar` / `to Rayari C`, `to Port TI` / `to Port Tress` → eine Station wird mehrere Stopps („to Gre“ doppelt im Plan) |
| G4 Breite/Abstand | **neue Defaults** (Präzisierung 8) | 28° / 1° / 1,45 m / 0,10 m / 0,60 m / 100 % aus Martins Settings-Abschnitt |
| B6 Holo-Schwelle (Vorher-Wert) | **≥ 20 % erträglich**, darunter schwarzer Block | Martin |
| G5a CargoPlan schließen / VR aus mit laufendem SC | **Befund: Brille friert ein** | `vrto3d.txt` nach jedem Disconnect „Unload = CargoPlan.App.exe“, „Dx11Renderer: app-disconnect – caches cleared, renderer paused“, obwohl SC weiter Layer liefert; Standbild, kein Tracking; VR in CargoPlan wieder an → „app-connect – renderer resumed“ |
| G5b VR an mit laufendem SC | **Befund: SC-Sicht springt** beim Recenter durch `auto_focus` ≈ 12 s nach dem Connect (Martin) | `TriggerOpenVRRecenter[auto_focus#1]: ResetZeroPose issued` |
| G6 Handling gegen `main` (H1–H14, `-Main` / `-Hand` mit VR an) | **bestanden** (Martin) | Ist = Soll; gewollte Änderungen (Abschnitt „VR“, Numpad ohne Modifier, Hinweistext) bestätigt |

**Weitere Befunde:**
- VRto3D nennt das Profil nach dem Prozess: „No profile (or unreadable) for CargoPlan.App.exe_config.json“ (die App
  läuft als `CargoPlan.App.exe`, im ZIP unter `current\`); Auflage 4 S14.0 nennt `SC-CargoPlan.exe_config.json`. Welcher
  Name in der Release-Kette zählt, prüft T14.6.
- Um 10:35:52 lief ein `main`-Build aus `t145-run\main\` **ohne `--data-dir`** auf Martins Profil (nicht über
  `t145.ps1 -Main`), meldete „Settings not loaded (… 'vr' …)“ und schrieb Defaults: `vr` und die VR-Hotkeys waren weg,
  darum blieb VR beim folgenden `-Branch` aus und das Bild eingefroren. Wiederhergestellt aus `settings.json.bak` (10:09),
  die zurückgesetzte Datei liegt im Run-Ordner. Das ist der Downgrade-Known-issue aus T14.6 in echt.

**Eigene Läufe (CC, 29.11.2026, Release, Run-Ordner):** Invariante 3 am Merge-Kandidaten (Datenordner ohne `vr`): kein
`openvr*`-Modul, Fenster verschoben → settings.json gespeichert ohne `vr`, keine VR-Logzeile, Exit 0; `t145.ps1 -G3`
eine Runde am Desktop (`hull_c` 2,1 %, `vr` 4,2 %, „vr connected“); `-Scans` gegen die Serie vom 27.11. (9 × `Added`,
9 × `doubt (NoReward)`, 0 Beobachtungen, wie T14.2).

**Tests (Defaults, erst rot: 12 Fehler):** `The_vr_defaults_are_the_values_of_the_game_gate` (SettingsStore) und
`The_defaults_are_the_values_of_the_game_gate` (VrPlacement) als Nachfolger der `…spike_values`-Tests, Reset- und
Detach-Test im `VrSettingsViewModel`, die Aufruffolge `Width 1 0.6` in `OpenVrSessionTests`. Drei Placement-Tests
setzen Pitch und Höhe jetzt selbst (hingen an Pitch 0 / Höhe 0). **Fund:** `OpenVrSessionTests.Placed()` prüfte fest
die Handles 1 und 2; nach einem Reconnect sind es 3 und 4, `Turning_off_while_held…` war nur grün, weil 30° rechts bei
Kopf-Yaw 30° die alte Lage traf. `Placed()` prüft jetzt die zwei jüngsten Handles; Session-Tests dreimal in Folge grün.

**Befund im Gate (29.11.2026, Martin): Holo bei geringer Deckkraft in VR dunkel und deckend.** Holo-Deckkraft 6 % (damit
man die Kisten sieht): am Desktop ein blasses Holo über dem Spiel, in der Brille eine fast schwarze, deckende Silhouette.
Ursache: `PrintWindow` liefert das Fenster auf Schwarz vormultipliziert mit Alpha 255 (S14.0 G2); der Color-Key
(`FramePixels.ApplyKey`) gibt nur Pixeln in der Hintergrundfarbe (±1) ihr Alpha zurück, alles andere bleibt deckend
(ebenso Kisten mit `fillAlpha` 208 und Halos, dort kaum sichtbar). **Scratch-Test im Prozess** (gitignort, gelöscht):
geschichtetes WPF-Fenster mit 50-%-weißem Rechteck, deckend rotem Rechteck und leerer Fläche, `PrintWindow
PW_RENDERFULLCONTENT` in ein DIB, vorher gefüllt mit Schwarz A0, Weiß A255, Weiß A0 und Grau A128: **alle vier Bilder
identisch** (0 von 36 686 Pixeln verschieden; 50 % Weiß → `FF808080`, leer → `FF000000`). `PrintWindow` überschreibt
das Ziel und kann kein Alpha liefern; eine Doppelaufnahme (Schwarz/Weiß) scheidet aus. **Erste Entscheidung (Martin,
ersetzt, s. u.):** für v0.9.0 Known issue (T14.6); der Backlog-Auslöser Pfad c gilt als **eingetreten**, wegen Alpha,
nicht wegen Takt; Spike T14.7 nach dem Release.

**Messung „Holo-Key“ (T14.5a-Vorschlag, Martin; Scratch, gelöscht):** zweiter Key auf der Strecke Hintergrund →
`holoHullColor`, Alpha = t. Hull B mit Martins Plan, Settings und Holo-Cache (die Hull A hat kein Holo im Cache), 420 ×
400, Wahrheit aus `RenderTargetBitmap` (echtes Alpha), PrintWindow-Bild = dieselben RGB mit A 255; Holo-Pixel = die, die
sich zwischen 6 % und 30 % unterscheiden (≈ 16 200), Abstand Chebyshev, Regel ≤ 2:

| Hintergrund | Look | Holo-Pixel erfasst (Ziel ≥ 90 %) | Fremdpixel darauf (Ziel < 1 %) |
|---|---|---|---|
| `#01141414` (Profil jetzt) | flat 6 % / 30 % | 81,9 % / 86,8 % | 3,9 % (103 von 2 619) |
| | shaded 6 % / 30 % | 81,4 % / 86,9 % | 3,9 % |
| `#4A141414` (Profil bei Gate-Start) | flat 6 % / 30 % | 81,4 % / 87,1 % | 4,0 % (105 von 2 611) |
| | shaded 6 % / 30 % | 81,0 % / 87,1 % | 4,0 % |

Beide Ziele gerissen. Die Fremdpixel sind Halos und Schatten (`#E0121212`, `#8C0B0B0B` …): bei fast schwarzem
Hintergrund liegt jedes dunkle Grau nahe am Anfang der Strecke. Dazu stimmt das Alpha nicht: das Holo ist auch in
„flat“ dunkler als `holoHullColor` (≈ 0,78, Licht der Szene), t unterschätzt das wahre Alpha um ≈ 20 % (Stichproben
wahres A 129 → t-Alpha 101, A 210 → 176). **Folge (Martins Regel):** kein T14.5a.

**Entscheidung (Martin, 29.11.2026), ersetzt die erste:** Das Holo-Alpha wird **vor Release und Merge** behoben, kein
Known issue für v0.9.0. T14.7 wird vorgezogen und blockiert den Merge; Reihenfolge T14.5 Gate zu Ende (ohne Merge) →
S14.7 → T14.7a → Merge `--no-ff` → T14.6.

### [x] T14.7 Echtes Alpha im VR-Bild: Pfad c (vorgezogen, Merge-Blocker)

**Warum:** `PrintWindow` kann kein Alpha liefern (Befund T14.5): halbtransparente Inhalte (Holo bei geringer Deckkraft,
Kisten, Halos) kommen in der Brille deckend auf Schwarz an; VR ist an dieser Stelle kein Spiegel (Invariante 1). Der
Backlog-Auslöser Pfad c ist eingetreten, und Martin will es vor v0.9.0 behoben haben (29.11.2026).

#### [x] S14.7 Spike WGC (eine Session, Worktree, kein Prod-Code) (29.11.–01.12.2026, abgenommen 01.12.)

Szene für jede Zahl: Hull B, Holo 6 %, Martins Plan (wie die Holo-Key-Messung T14.5).
- **G1** Liefert `Windows.Graphics.Capture` für das `AllowsTransparency`-Fenster (D11) echtes Alpha? Pixelvergleich
  gegen `RenderTargetBitmap` wie in der Holo-Key-Messung
- **G2** Geht die WGC-Textur ohne CPU-Kopie als D3D11-Shared-Texture an `SetOverlayTexture`, und was kostet ein Frame
  (Median/p95, über dem Spiel)?
- **G3** TFM `net10.0-windows10.0.19041.0` (App und App.Tests) mit der WinRT-Projektion in CI: Windows **und Ubuntu**
  (der Ubuntu-Job baut die App mit `EnableWindowsTargeting`, nur die App-Tests schalten sich ab, D12); ob ein eigenes
  CsWinRT-Paket nötig ist (A3), D3D11-Interop eigenes COM oder Paket mit Begründung; Publish-Größe, Velopack-Delta,
  minimale Windows-Version (Release-Notes T14.6)
- **G4** Cursor (`IsCursorCaptureEnabled`) und Cloak-Pause des Scans (Opacity 0, D100) unter WGC
- **G5** gelber Capture-Rahmen am Desktop (Invariante 1): ab welchem Build `IsBorderRequired = false` geht, ob
  `GraphicsCaptureAccess.RequestAccessAsync(Borderless)` bei einer unpaketierten App still durchgeht; nur Fakten,
  „Windows-11-Pflicht für VR“ oder „Rahmen unter Windows 10 dokumentiert“ entscheidet sich mit dem Befund; keine zwei
  Feeds im Prod-Code (E2 der Freigabe T14.5 Teil 2)
- **G6** Liefert der Frame-Pool Frames nur bei Änderung (`FrameArrived` im Ruhezustand = 0 über 60 s, Zahl wie der
  Ruhezustand T14.2)? Dann ist WGC selbst das Dirty-Signal und `RenderSignal` (`Dispatcher.Hooks`, WPF-Interna) kann in
  T14.7a mit fallen (E1 der Freigabe T14.5 Teil 2)

- **G7** Freeze (Befund T14.5, Merge-Blocker, Martin): trennt CargoPlan die VR-Sitzung, pausiert VRto3D seinen Renderer
  auch bei laufendem SC (`Unload = CargoPlan.App.exe` → `renderer paused`), die Brille friert ein. Fakten: woran VRto3D
  CargoPlan als „App“ festmacht (Events im Log: 1306, 1702, 1703, 409), ob ein anderer Weg (App-Typ, Profil
  `CargoPlan.App.exe_config.json`, Reihenfolge beim Trennen) das verhindert; nur Fakten mit Beleg, Entscheidung mit dem
  Befund

**Stopp-Regel:** liefert WGC kein Alpha (G1), Stopp mit Befund und dem nächsten Kandidaten; keine Umsetzung ohne Zahl.
Das ist die einzige Stelle mit erneuter Rückfrage an Martin.

**Akzeptanz:** jedes Gate mit Zahl bzw. Fakt und Quelle (A3); Empfehlung für T14.7a mit Gegenargument; kein Prod-Code.

**Branches und Werkzeug (29.11.–01.12.2026):** Spike-Code auf `spike/s14-7-wgc` (Worktree `..\sc-cargoplan-s147`, ab
`bc8e488`: `0404b03` TFM 19041, `e1b9bb2` Probe, `6b4e041` Format – gepusht für Draft-PR #33 –, `fa2bd95` G2/G7,
`698efb6`/`8dcac22` Farbraum, `b04f01b` Exit-Varianten; wird nie gemergt). Run-Ordner `..\sc-cargoplan-s147-run`
außerhalb des Repos: `s147.ps1`, `GATE.md`, `watch-fg.ps1`, `g1ana.py`, Datenordner (Kopien des Profils), Belege in
`evidence\` (Holo = CIG-Material). Profil-Hashes vor und nach den CC-Läufen gleich (26 Dateien). VRto3D-Quelle: V5.1.0
(`f7d1e95`) mit VRto3DLib `589ba82`, Logs `Steam\logs\vrto3d.txt` und `vrserver.txt`.

**Präzisierung in der Planphase, ratifiziert durch Freigabe (29.11.2026, Punkte 1–7 mit E1–E3):**
1. Spike-Code auf `spike/s14-7-wgc` im Worktree, nie gemergt; Befund als Commit auf `feat/p14-vr` nach Abnahme.
2. Run-Ordner außerhalb des Repos; Szene aller Zahlen = Kopie von Martins Profil (Plan vom 29.11. 08:57, Hull B,
   Holo 6 %); Profil-Hashes vorher = nachher.
3. G1-Kriterium: WGC gegen `RenderTargetBitmap`, Chebyshev ≤ 2, ≥ 99 % aller und der Holo-Pixel; synthetisches Fenster;
   PrintWindow als Vergleichszeile; gerissen → Stopp-Regel.
4. G2 über dem Spiel nach Regel E1 von T14.5, PrintWindow als dritte Reihe.
5. G3 Ubuntu: Draft-PR `spike/s14-7-wgc` → `feat/p14-vr` nur als CI-Auslöser, danach geschlossen.
6. CC startet SteamVR ohne Brille selbst; Läufe mit SC und Brille bei Martin (Halt 1).
7. G6-Kriterium: Ruhe = 0 `FrameArrived` über 60 s, getrennt ohne Cursor, ruhend und bewegt über dem Fenster.
8. **E1:** welches VRto3D-Profil vor, während und nach CargoPlans Connect aktiv ist (Depth/Convergence).
9. **E2:** Skip-Liste konfigurierbar → Doku-Zeile T14.6; hartkodiert → PR an `oneup03/VRto3D`, bis dahin Variante (c).
10. **E3:** welchen Prozessnamen der Release-Lauf bei VRto3D trägt; Auflage 4 in T14.6 danach korrigieren.
11. Martin (30.11./01.12.): vor dem Urteil Single/Double `IsPremultiplied` und `ColorSpace_Gamma` explizit; Gegenprobe
    Gamma/Auto/Linear; Exit-Varianten 0 / 250 / 1000 ms (Punkte 1–4 vom 01.12.), je ein Lauf reicht (Martin).

**Befunde bei der Umsetzung:**
- **RTB taugt nicht als Wahrheit (G1):** `RenderTargetBitmap` rendert `Viewport3D` in Software (andere Kantenglättung):
  WGC gegen RTB nur 88,1 % aller und 45,5 % der Holo-Pixel ≤ 2, die Abweichungen an den Holo-Kanten. Stattdessen
  **Doppelaufnahme am Bildschirm**: Overlay über einem schwarzen und einem weißen Fenster direkt darunter
  (`BitBlt` + `CAPTUREBLT`), WGC-Bild darüber komponiert und verglichen (`g1ana.py`). Strenger als das Kriterium aus 3:
  zwei Hintergründe, ±1.
- **TFM 19041 reicht nicht (G3/G5/G6):** `IsBorderRequired` ist UniversalApiContract 12 (20348), `MinUpdateInterval`
  und `IncludeSecondaryWindows` sind Contract 19 (26100) (Windows Kits 10.0.26100.0 `winrt\windows.graphics.capture.idl`);
  die Projektion zu 19041 kennt sie nicht. Spike ab `e1b9bb2` mit `net10.0-windows10.0.26100.0` und
  `SupportedOSPlatformVersion` 10.0.19041.0, Aufrufe hinter `OperatingSystem.IsWindowsVersionAtLeast` (CA1416 sauber).
- **Linear ist kein Testfall (G2):** `ColorSpace_Linear` mit `B8G8R8A8_UNORM` lehnt SteamVR mit `InvalidTexture` ab
  (64 Fehler, 0 Uploads in drei Läufen, 30.11. 18:16–18:18 UTC); in diesen Läufen kam kein WGC-Bild in die Brille.
- **Der helle Eindruck (30.11.)** kam von der Brille auf 100 % Helligkeit (Martin), nicht vom Farbraum.

**Befund (Zahlen aus `evidence\`, Logs und Martins Halt 1, 01.12.2026):**

| Gate | Ergebnis | Beleg |
|---|---|---|
| **G1 Alpha** | **bestanden** | Synthetisch (50 % Weiß / deckend Rot / leer): WGC `808080 A80` / `FF0000 AFF` / `000000 A00` = RTB; PrintWindow `808080 AFF` / … / `000000 AFF`. Overlay Hull B 464 × 508 px, WGC über Schwarz und Weiß komponiert = Bildschirm: **100 % von 234 112 Pixeln ±1**, davon 41 503 (Holo 6 %) bzw. 40 061 (30 %) halbtransparent, ebenfalls 100 %; PrintWindow 1,4 % / 1,9 %. Ausgenommen 1 600 Pixel unter dem Schloss-Fenster (`LockWindow`, eigenes Fenster: WGC nimmt es nicht mit, auch nicht mit `IncludeSecondaryWindows`) |
| **G2 Textur** | **bestanden am Desktop; über dem Spiel nicht gemessen** | `SetOverlayTexture` (DirectX) mit GPU-Kopie in eine eigene Textur (`B8G8R8A8_UNORM` 87, `BIND_SHADER_RESOURCE`, ohne `MISC_SHARED`) ohne Fehler; Kopie 0,09 / 0,15 ms, Submit 0,02 / 0,03 ms (Median / p95; PrintWindow 8,2 ms, S14.0); Working Set 322–331 MB über 2 min Dauer-Änderung (≈ 9,1 Uploads/s), GDI 53 konstant; Aufbau der Quelle 0,4–1,2 s auf dem VR-Thread. Frame-Zeit (Martin, 5 Runden, **ohne SC**): `hull_c` 0,5 %, PrintWindow 6,6 % (+6,1 pp), **WGC 0,5 % (+0,0 pp)**. Brille (Martin): Holo 6 % = Desktop, Farben richtig, **`-Single` flackert nicht**. `IsPremultiplied` von SteamVR zurückgelesen: True; Gamma = Auto (openvr.h v2.15.6 Z. 153: Auto = Gamma bei 8 Bit); `Texture_t` 16 Byte, Offsets 0 / 8 / 12 |
| **G3 TFM** | Fakten | Projektion als Targeting Pack `Microsoft.Windows.SDK.NET.Ref` (Download-Abhängigkeit, vom SDK gewählt, keine PackageReference): 10.0.19041.57 → `Microsoft.Windows.SDK.NET.dll` 24,9 MB, 10.0.26100.55 → 26,3 MB, dazu `WinRT.Runtime.dll` 2.2.0 (0,5 MB). Build 0 Warnungen, Tests grün (Core 2543, App 2525, Import 430, Ocr 34). **CI grün auf Ubuntu und Windows** (PR #33, Run 46299184058; Ubuntu baut App und App.Tests mit `EnableWindowsTargeting`). Publish 203,6 → 229,3 MiB (+25,7), 392 → 394 Dateien; ZIP 93,25 → 99,96 MB; Delta von v0.8.0 1,14 → 7,92 MB (einmalig). D3D11-Interop eigenes COM über Vtable-Slots (`D3D.cs`, Slots aus `d3d11.h` 10.0.26100.0), kein Paket. Mindest-Windows je API: `CreateForWindow` 1903, `IsCursorCaptureEnabled` 2004 (19041), `IsBorderRequired` 20348, `MinUpdateInterval` 26100 |
| **G4 Cursor, Cloak** | **bestanden** | `IsCursorCaptureEnabled` an: Cursor im Bild (115 Pixel im 96-px-Feld), Bewegung liefert Frames; aus: 0. `DWMWA_CLOAK` an: 0 Frames in 1 s; danach 1 Frame, identisch mit dem vor dem Cloak – kein verborgenes Bild erreicht die Brille |
| **G5 Rahmen** | **bestanden ab 20348** | `RequestAccessAsync(Borderless)` und `(Programmatic)` = `Allowed` ohne Rückfrage (unpaketiert, Windows 10.0.26300); `IsBorderRequired = false` → 0 gelbe Pixel (sonst 3 872); Martin: kein gelber Rahmen. Unter Windows 10 (< 20348) lässt sich der Rahmen nicht abschalten (learn.microsoft.com, `IsBorderRequired`) |
| **G6 Ruhe** | **bestanden** | 60 s ohne Cursor: **0** `FrameArrived` bei 229 WPF-Render-Operationen; Cursor ruhend über dem Fenster 6; bewegt 1 297 (21,6/s); mit `MinUpdateInterval` 100 ms 190 in 20 s (9,5/s) |
| **G7 Freeze** | Ursache gefunden, eigene Abhilfe belegt | s. u. |

**G7 im Einzelnen (Quelle + Logs):**
- VRto3D macht **jeden** OpenVR-Client, dessen Exe nicht auf der Skip-Liste steht, zur „App“ – auch
  `VRApplication_Background` – bei den Events 1306, 409, 404, 1701–1703 (`device_provider.cpp` Z. 181–222). Die
  Skip-Liste ist **hartkodiert** (`VRto3DLib/include/vrto3dlib/win32_helper.hpp` Z. 771; enthält u. a. `xsoverlay.exe`,
  `ovrtoolkit.exe`, `ovradvancedsettings.exe`) → **E2: PR**, keine Doku-Zeile.
- Folgen bei jedem CargoPlan-Connect (`hmd_device_driver.cpp` Z. 1938–2020): Profil `CargoPlan.App.exe_config.json`
  laden, sonst **Piepton „kein Profil“**; ein vorhandenes CargoPlan-Profil **ersetzt die SC-Werte** (E1; Martins
  Profil vom 30.11. war eine Kopie des SC-Profils, entstanden beim Speichern im VRto3D-Menü, während CargoPlan „App“
  war); `auto_focus` recentert 8 + 4 s nach dem Connect (`TriggerOpenVRRecenter[auto_focus#1]`) = **Ursache von T14.5 G5b**.
- **Freeze:** `Unload` + Renderer pausiert beim Trennen dieses Clients, aber nur bei `wait_count_ == 0`
  (`device_provider.cpp` Z. 228; 500 je App-Event, Z. 210; −1 je RunFrame, Z. 147–149). SteamVR meldet
  `ProcessDisconnected` in jedem Fall (`vrserver.txt`). Gemessen (01.12.): Trennen 3,0 / 3,2 / 4,4 s nach dem Connect
  → kein `Unload`; 7,8 / 10,3 / 41 s → `Unload`. Auch „VR aus“ ≥ ≈ 5 s nach dem Connect pausiert.
- **Exit-Varianten (Martin, je ein Lauf, SC in VR):** heute (Overlays zerstören, 0 ms, Shutdown), 250 ms, 1000 ms →
  **Freeze** (`vrto3d.txt` Z. 1137 / 1237 / 1334); **Re-Init** (Shutdown, sofort `VR_Init` Background, sofort
  Shutdown; 89,6 ms) → **kein Freeze**: `Unload` 08:42:08.549, Re-Connect .626 → `renderer resumed` (Z. 1437–1438),
  letztes Trennen .639 ignoriert. Danach hält VRto3D die PID des beendeten CargoPlan als App.
- **Variante (c)** „VR aus ohne Shutdown“: kein `Unload` bei VR aus (zweimal), wohl beim Beenden.
- **E3:** Der Velopack-Stub `SC-CargoPlan.exe` startet `current\CargoPlan.App.exe` und beendet sich; VRto3D sieht
  **`CargoPlan.App.exe`** (Portable-ZIP von `bc8e488`).
- Ausweg aus dem Freeze heute: CargoPlan neu starten (Martin).

**Empfehlung für T14.7a:**
- WGC ersetzt PrintWindow: `CreateFreeThreaded` (B8G8R8A8), Cursor an, Rahmen aus ab 20348, `MinUpdateInterval`
  100 ms ab 26100 (sonst das Tor im Feed), GPU-Kopie in eine eigene Textur, `SetOverlayTexture` mit
  **`ColorSpace_Gamma` explizit** und **`IsPremultiplied`**, **ein Overlay** (G2 `-Single`). Es fallen: `WindowCapture`
  (PrintWindow, DIB, Cursor-Zeichnen), Key, Rot/Blau-Tausch, Ecken-Maske (WGC liefert echtes Alpha), Double-Buffer,
  `RenderSignal` (G6) und `VrScanPause` (G4: der Cloak liefert keine Frames) – je mit Nachfolger-Test.
- TFM `net10.0-windows10.0.26100.0`, `SupportedOSPlatformVersion` 10.0.19041.0, eigenes COM ohne Paket.
- Freeze: **Re-Init beim Trennen** (VR aus und App-Ende), keine Wartekonstante; parallel PR an `oneup03/VRto3DLib`:
  `cargoplan.app.exe` auf die Skip-Liste, im Text der Mechanismus (Background-App wird App, `Unload` pausiert trotz
  laufender Scene-App).
- **Gegenargumente:** ZIP +6,7 MB und ein einmaliges Update von 7,9 MB; unter Windows 10 bleibt der gelbe Rahmen (VR
  ab Windows 11 oder Rahmen dokumentieren: **Entscheidung Martin**); ≈ 150 Zeilen unsafe Vtable-Code als Wartungslast
  statt eines Pakets; der Aufbau der Quelle hält den VR-Thread beim Connect bis 1,2 s; Re-Init lebt von VRto3Ds
  `wait_count_` und lässt eine tote PID als App zurück (Folge für `auto_exit` beim Spielende nicht gemessen); die
  Frame-Zeit über dem Spiel fehlt bis zum Gate von T14.7a.

**Entscheidung (Martin, 01.12.2026): VR nur ab Windows 11** (Rahmen abschaltbar ab 20348, G5). Folgen: T14.7a legt fest,
was VR unter Windows 10 zeigt (Schalter, Hinweis); `MinUpdateInterval` erst ab 26100, darunter das eigene Tor im Feed;
T14.6 nennt Windows 11 als Voraussetzung für VR (Release-Notes, Wiki-Seite „VR“). **Abgenommen 01.12.2026 (Martin).**

#### [x] T14.7a Umsetzung: WGC-Feed (nach Freigabe des Spikes) (01.12.2026, abgenommen 01.12.)

- WGC-Feed ersetzt `PrintWindow`; Key, Rot/Blau-Tausch und Double-Buffer entfallen, wenn G2 hält; `RenderSignal`, wenn
  G6 hält
- Nachfolger-Test für jeden gestrichenen Test (Lehre Phase 8)
- D131-Addendum: Pfad c ist die Entscheidung, Pfad b die Geschichte
- Freeze (S14.7 G7): umsetzen, was der Spike-Befund trägt; sonst Known issue in T14.6 nach Martins Entscheidung
- Aus dem Befund S14.7: Gate „CargoPlan mit VR an und sichtbarem Overlay schließen, SC in VR vorn → kein Freeze“
  dreimal, dazu „VR aus ≥ 15 s nach dem Connect“ dreimal (Martin, 01.12.); der Workaround „CargoPlan neu starten“ bleibt
  nur als Hinweis für ältere Builds

**Akzeptanz / Gate:** Hull B mit Holo 6 % in der Brille = Desktop-Bild (Martin); G1-Frame-Zeit über dem Spiel
(`t145.ps1 -G3`) und B6 aus T14.5 einmal wiederholen; danach Merge `feat/p14-vr` → `main` nach K1 der Freigabe T14.5
(Draft-PR als CI-Auslöser, grün, lokal `--no-ff`, Martin pusht).

**Präzisierung in der Planphase, ratifiziert durch Freigabe (01.12.2026, Punkte 1–9 mit K1, E1, E2):**
1. Unter Windows 10 (Build < 22000, `VrSupport`) kein VR: der Toggle kann nicht laufen, `vr.enabled` schaltet nichts
   ein, `vr` und die VR-Hotkeys bleiben in settings.json unangetastet, eine Logzeile beim Start. **E1:** der Abschnitt
   „VR“ bleibt mit Kopf und zeigt „VR mode requires Windows 11.“ statt der Regler (ein fehlender Abschnitt liest sich als
   „Feature fehlt“).
2. WGC-Tests im Standardlauf und in CI; kann `windows-latest` nicht, dann mit Martins OK „nur von Hand“.
3. Kein PR an VRto3D in T14.7a: Martin hat beim Entwickler ein Issue eröffnet.
4. Ein Thread: Quelle (D3D11-Kontext) und alle OpenVR-Aufrufe auf dem VR-Thread; der Aufnahme-Thread fällt.
5. Der Pool wird bei jedem Poll geleert, nur der neueste Frame wartet aufs 100-ms-Tor (unter 26100 sonst verlorene Frames).
6. Ein Overlay `cargoplan.vr`, gezeigt mit der ersten angenommenen Textur.
7. Kante > 4096 px bleibt abgelehnt mit Notice.
8. Re-Init nur bei VR aus und App-Ende, nicht bei Quit, Fehler oder abgelehntem Connect. **K1:** vor dem Prod-Code aus
   den Logs belegen, ob Variante (b) „Destroy → Shutdown“ reicht (dann (b), kein Re-Init); ist Re-Init nötig, kommt
   „VR aus → 15 s warten → kein Sprung der Sicht, kein Piepton“ ins Gate und die Nebenwirkung in das D131-Addendum und
   einen Known issue „with VRto3D“.
9. Kein Wiederaufbau nach Device-Removed: gezählt, eine Logzeile je Fenster.
10. **E2:** `RequestAccessAsync(Borderless)` blockierend auf dem VR-Thread (kein Dispatcher dort, nie der UI-Thread),
    Kommentar an der Stelle, Timeout 5 s, damit das Quit nicht hinter einem hängenden WinRT-Aufruf steht.

**K1 aus den Logs (01.12.2026):** Variante (b) ist der Pfad von T14.3b bis T14.5 (`ShutDown`: Overlays zerstören,
`VR_Shutdown`) und **reicht nicht**: S14.7 Exit-Variante „heute“ (08:39, Trennen 9,1 s nach dem Connect) → `Unload`,
`renderer paused`, Freeze (`vrto3d.txt` Z. 1137), ebenso `wait:250` / `wait:1000` (Z. 1237 / 1334); „VR aus“ 41 s nach
dem Connect → `Unload` + pausiert (Z. ≈ 673). Martins Beobachtung „VR aus, dann schließen → kein Freeze“ mit dem
T14.3b-Build fällt in VRto3Ds Fenster: ein Trennen ≤ ≈ 5 s nach dem letzten App-Event wird ignoriert (3,0 / 3,2 / 4,4 s
→ kein `Unload`; 7,8 / 10,3 / 41 s → `Unload`, S14.7 D3). **Re-Init bleibt**, mit Gate-Punkt und Nebenwirkung (Regel
K1). Bisher keine Nebenwirkung gesehen: im S14.7-Lauf `reinit` (08:42:08, danach 26 min SC bis 09:08:42) und in CCs zwei
Läufen (01.12.) nach dem Re-Connect weder „No profile“ noch `auto_focus` in `vrto3d.txt`.

**Befunde bei der Umsetzung:**
- **Cloak:** der Cloak allein liefert keinen Frame; eine Änderung während des Cloaks liefert das Fenster, wie es
  gezeichnet ist, nie ein leeres Bild (`WgcSourceTests`, dreimal: roter Rand deckend, geänderte Stelle in neuer Farbe).
  Feiner als S14.7 G4 („0 Frames in 1 s“, ohne Änderung). Der Schutz von `VrScanPause` (kein leeres Bild in der Brille)
  hält ohne Pause.
- **Neue Fenstergröße:** der erste Frame kommt noch in einer Fläche der alten Größe (abgeschnitten); ein mit `Recreate`
  neu gemachter Pool liefert bis zur nächsten Änderung **nichts** (Test lief 3 s ins Leere). Darum startet eine neue
  Größe eine neue Capture-Session, die liefert ihren ersten Frame sofort.
- **Invariante 3 (CC, Release `b861e56`, Datenordner ohne `vr`):** `openvr_api.dll`, `Microsoft.Windows.SDK.NET.dll`,
  `d3d11.dll`, `GraphicsCapture.dll` nicht geladen, Exit 0. **`WinRT.Runtime.dll` lädt beim Start**, auch ohne VR: mit
  dem neuen TFM löst NuGet von CommunityToolkit.Mvvm 8.4.2 das Asset `net8.0-windows10.0.17763` auf, dessen
  CsWinRT-Modulinitialisierer (`GlobalVtableLookup`) es lädt (Gegenprobe ohne die Datei: Absturz in `<Module>..cctor`
  aus `App.OnStartup`). Kein Teil des VR-Stapels; im D131-Addendum genannt. `main` (1f970b3): `WinRT.Runtime` nicht
  geladen, `dxgi.dll` bei beiden.

**Eigene Läufe (CC, 01.12.2026, Release `b861e56`, SteamVR mit VRto3D ohne SC, Run-Ordner `..\sc-cargoplan-t147a-run`):**
- VR an (Kopie von `data-vr` aus S14.7): „capture up in 1051.8 ms: window 464×508, borderless access Allowed, border
  required False, cursor True, min update interval 100 ms“; in Ruhe `arrived=0 uploads=0`; Schließen → „re-init: None in
  78.9 ms“, „turned off in 136.1 ms“, Exit 0 nach 206 ms; `vrto3d.txt`: `Unload` → `renderer paused` → Re-Connect →
  `renderer resumed`, danach nichts mehr.
- `t147a.ps1 -G3 -Rounds 1` am Desktop: `hull_c` 0,2 %, `vr` 0,2 % (119,7 fps), „vr connected“; Feed bei drehender
  Kamera 95–96 Uploads je 10 s, Kopie 0,15–0,17 ms Median (p95 0,28–0,31), Submit 0,01 ms, Working Set 292–296 MB,
  GDI 27 konstant; Re-Init 87,9 ms; `-Freeze`: „after the last Unload (the re-init): no-profile beeps 0, auto_focus
  recenters 0“, „renderer running at the end“.
- Draft-PR #34 (`feat/p14-vr` → `main`, nur CI-Auslöser): grün auf Ubuntu und Windows, `WgcSourceTests` laufen auf
  `windows-latest` mit (App 2507 = lokal 2508 ohne den lokalen Scratch-Test).

**Nachfolger der gestrichenen Tests (Lehre Phase 8):**

| Gestrichen | Nachfolger |
|---|---|
| `FramePixelsTests` (Key ±1, zwei daneben deckend, Inhalt deckend, vormultipliziert, R/B-Tausch, Ecken-Maske, ohne Rundung, maskiertes Pixel) | `WgcSourceTests.A_frame_carries_the_windows_alpha_premultiplied_in_bgra`: 50 % Weiß `80 80 80 A80`, Rot deckend, leer A0, außerhalb der Rundung A0, Format B8G8R8A8 (kein Tausch) |
| `RenderSignalTests` (Ruhe, Pinsel, Kamera, Animation, Detach) | `WgcSourceTests`: in Ruhe kein Frame, Pinselfarbe → Frame, Kamera im Viewport → Frame, nach Dispose nichts; Animation = Folge von Änderungen (Feed-Takt in `VrFeedTests`) |
| `RenderSignalTests` Style ×2 (`VrFrameStyle`) | entfällt mit dem Key; Rundung im Alpha-Test |
| `VrScanPauseTests` ×4, `VrFeedTests` Scan und Cloak | `WgcSourceTests.A_cloaked_window_shows_no_blank_picture` |
| `VrFeedTests` Start/Trailing, Takt 10 Hz, Ersetzen, Wiederverwenden, Unchanged, TooLarge, Statistikzeile | neue `VrFeedTests`: erster Frame sofort, Burst → neuester am Tor, ≤ 10/s, in Ruhe nichts, > 4096 px bis es passt, Zeile je Fenster auch in Ruhe, Fehler eine Zeile je Fenster, abgelehnte Textur |
| `VrFeedTests` Cursor | `WgcSourceTests.The_overlays_capture_shows_the_cursor_and_no_border` |
| `VrFeedTests` Hänger/Stop/ein Aufnahme-Thread, PrintWindow-Wartezeile | `OpenVrSessionTests`: Quelle auf dem VR-Thread gebaut, benutzt, entsorgt; Quit < 1 s bei blockiertem UI-Thread (besteht); Aufbauzeit der Quelle als Logzeile |
| `VrOverlayHostTests` Double-Buffer ×7 | neue `VrOverlayHostTests`: Flag IsPremultiplied, erste Textur zeigt, abgelehnte zeigt nichts, nach Destroy wieder, Breite/Alpha/Transform aufs eine Overlay |
| `OpenVrSessionTests` Flip, Key in use am zweiten Overlay, Quit während A lädt | ein Overlay: „The_next_frame_goes_up_into_the_same_overlay“, Key in use, Quit ohne Re-Init; neu: Re-Init bei Aus und Dispose, abgelehnter Re-Init nur geloggt, Quelle wirft → Notice |

**Gate (Martin, 01.12.2026, 09:4x–10:00 Ortszeit, SC in VR, Luma/VRto3D, Release `b861e56` im Run-Ordner, `t147a.ps1`;
Belege aus `measure-frames.log`, `cargoplan.log` des Profils, `vrto3d.txt` ab Z. 1554, CC):**

| Punkt | Ergebnis | Beleg |
|---|---|---|
| Hull B, Holo 6 %: Brille = Desktop-Bild | **bestanden** | Martin: „passt“ |
| G1 Frame-Zeit über dem Spiel (`-G3`, 5 Runden, Regel E1 von T14.5) | **bestanden, +0,3 pp** | `hull_c` 24,7 / 0,3 / 0,6 / 0,9 / 1,0 → **0,9 %** (95,8–119,6 fps); `vr` 5,2 / 1,5 / 0,5 / 0,8 / 1,2 → **1,2 %** (113,9–119,4 fps); erste Runde beider Ziele Ausreißer (Anlauf), der Median trägt; T14.5 mit PrintWindow +3,3 pp. Kein Known issue „Takt“ für v0.9.0 |
| B6 Holo-Schwelle (Vorher: ≥ 20 % erträglich) | **keine Schwelle mehr** | Martin: „kein schwarzer Block, so lassen“ |
| Kein gelber Rahmen | **bestanden** | Martin; Log „border required False“, „borderless access Allowed“ (drei Starts) |
| Cursor in der Brille sichtbar | nicht gemeldet | WGC-Session mit „cursor True“ (Log); `WgcSourceTests` |
| F3 mit VR an: kein leeres Bild in der Brille | **bestanden** | Martin: „Brille zeigt KEIN kurzes leeres Display“; 8 Scans 09:57:28–09:57:59 (`NoContractInFrame`, kein Vertrag offen) |
| Freeze: CargoPlan mit VR an schließen, SC vorn | **bestanden, 3×** | Martin: „Freeze nein“; drei `-Branch`-Starts (Sicherungen 09:54:50, 09:57:17, 09:59:15), Schließen 09:56:08 / 09:58:08 / 09:59:56 nach 77 / 49 / 20 s, je „re-init: None in 110.0 / 92.9 / 94.6 ms“ und in `vrto3d.txt` `Unload` → `renderer paused` → Re-Connect → `renderer resumed` |
| Freeze: VR aus ≥ 15 s nach dem Connect | **bestanden, 1×** (Gate: 3×) | 09:59:34, 17 s nach dem Connect, „re-init: None in 94.5 ms“, danach `renderer resumed`; 1 s später VR wieder an (Capture in 33 ms) |
| K1: nach dem Re-Init kein Sprung der Sicht, kein Piepton | **aus den Logs: keiner**; von Martin nicht einzeln gemeldet | In allen 10 Trennungen seit Z. 1554 (5 × G1 `vr`, 4 im Profil, 1 CC) nach dem `Unload` weder „No profile“ noch `TriggerOpenVRRecenter[auto_focus]`; „No profile“ und `auto_focus` nur beim Connect eines **neuen** Prozesses (bekannt, T14.5 G5b); VR wieder an im selben Prozess (09:59:35) ohne „No profile“ und ohne `auto_focus`. Kein Known issue „with VRto3D“ für den Re-Init |

**Abnahme (Martin, 01.12.2026): „Freigabe“.** Gegenüber dem Gate-Text: „VR aus ≥ 15 s“ einmal statt dreimal, K1 und
Cursor nicht einzeln gemeldet (Log-Belege oben); Martins Freigabe nimmt sie an.

### [ ] T14.6 Release v0.9.0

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

---

## Backlog (nur bei Bedarf)

Kein Plan, sondern Reaktion: wird erst zum Task, wenn der Anlass eintritt.

- Hauling-Daten und `routes.json` erst nach dem ersten Frame laden (T13.8, Halt 3): v0.8.0 zeigt den ersten Frame im
  Median 79 ms später als v0.7.0 (785 zu 706 ms, abwechselnd je 3 Starts aus den veröffentlichten ZIPs; Hauling allein
  39 ms), von Martin akzeptiert. Gegen: ohne Umbau wird jeder Start mit jeder Schicht ein Stück langsamer; mit Umbau
  muss der Plan-Reiter einen Ladezustand zeigen. **Auslöser:** Nutzer-Report über einen langsamen Start oder ein erster
  Frame über 1 s in einer Release-Prüfung.
- ~~Settings-Reader toleriert unbekannte Top-Level-Abschnitte~~ → Auslöser eingetreten (`vr`), Umsetzung T14.3a
  (D105-Addendum T14.0).
- VR-Textur als D3D11-Textur per `SetOverlayTexture` (Pfad c, D131): spart Rot/Blau-Tausch, CPU-Kopie und den zweiten
  Overlay, hebt die Grenze von 4096 px. Gegen: ein D3D-Gerät, Interop mit WPF und deutlich mehr Code; bei den Zahlen
  aus S14.0 nicht nötig. **Auslöser:** ein Fenster > 4096 px oder Takt über dem Spiel stört im Gate T14.5 oder per
  Nutzer-Report. → **Eingetreten (T14.5), wegen Alpha:** `PrintWindow` liefert kein Alpha → T14.7 (vorgezogen,
  Merge-Blocker).
- Owned Popups (Tooltip, Schiffsliste, Kontextmenü) per `PrintWindow` je Popup-HWND aufnehmen und an ihrer
  Bildschirmposition einkomponieren (T14.2, E2). Gegen: je Popup eine Aufnahme mehr, Lage und Z-Ordnung selbst
  nachbauen. **Auslöser:** VR-Nutzer vermissen Kisten-Tooltips oder die Schiffswahl am Aufzug.
- Vertrag im ganzen Mirror suchen (T14.2-Befund): in VR ist der Desktop-Mirror von SC gezoomt (≈ 2×), der feste
  Scanbereich (D99) hält den Vertrag nur bei Blick auf Reward und Vertragstext; Ansatz: das ganze Mirror-Fenster in
  halber Auflösung lesen (ähnlich viele Pixel wie der Ausschnitt am Monitor) und den Vertrag darin finden. Gegen: OCR
  auf dem ganzen Fenster, Zeit gegen die 1500-ms-Grenze (T10.1b), braucht ganze Mirror-Bilder als Testmaterial; ein
  Scan aus dem Compositor-Bild hilft nicht (Lage hängt ebenso an der Kopfhaltung). **Auslöser:** Scans ohne Reward trotz
  Blick auf den Vertrag, oder < 8/10 im Gate T14.5. → **Eingetreten (T14.5: 0 von 7 mit Reward, abgeschnittene
  Zielnamen)**; Entscheidung Martin: für v0.9.0 Known issue, bleibt hier bis zum nächsten Anlass.
- Reset-Knopf für den Abschnitt „Plan tab“ (D30: jeder Abschnitt hat „Reset to defaults“; fehlt seit T13.3, gefunden in
  K13, H1). **Auslöser:** nächster Task, der den Abschnitt anfasst.
- VR-Feed: bei reiner Cursor-Bewegung nur den Cursor auf das letzte Bild neu zeichnen statt `PrintWindow` (T14.2, K3).
  Gegen: zweiter Pfad mit gemerktem Bild ohne Cursor; 15 Hz Aufnahme bei Maus über dem Fenster hat G3 in S14.0 bestanden.
  **Auslöser:** Takt über dem Spiel stört, während die Maus über dem Overlay steht (Gate T14.5 oder Nutzer-Report).
- Red-Wind-Zwillinge live prüfen (T13.3, offen aus T13.4): Faktions-Zwillinge HH/CFP teilen heute eine mehrdeutige
  Beobachtung, der Fraktionsfilter zeigt die eigene Seite (D122, U5). Auslöser: die erste Pyro-Session mit Scans.
- Zuordnung per Fraktion, wenn die Rewards der Zwillinge abweichen (D122): ein Scan, dessen Reward nur zu einem Zwilling
  passt, ginge eindeutig an diesen statt `Ambiguous`. Auslöser: ein Pyro-Scan, dessen Reward einen Zwilling ausschließt.
- Tooltip-Zeile anklickbar: in Matrix und Karte ein bestimmtes Template einer Zelle wählen statt der ganzen Zelle.
  Auslöser: Nutzerwunsch, ein einzelnes Template in den Plan zu nehmen.
- Pyro-Kisten gegen `legs[].containerScu` der Red-Wind-Templates prüfen (größte Kiste, `hauling-data-format.md`; bisher
  nicht gegen Pyro-Scans geprüft). Auslöser: ein Pyro-Accepted-Scan, dessen Kisten vom Template abweichen.
- Startlauf nach der Wiederherstellung (E1 T13.4: heute kein Fehler, der Start rechnet einmal mit dem gespeicherten
  Schiff). Auslöser: Startzeit-Budget überschritten oder zweiter `loops`-Lauf innerhalb 10 s im Log.
- Testhost-Hänger (T13.3: ein voller `dotnet test` blieb einmal 10 min im App-Testhost stehen, mit
  `--blame-hang-timeout` nicht reproduziert). Auslöser: zweites Auftreten, dann Dump mit `--blame-hang-timeout`.
- Route überall violett (Variante zum Gate-Befund T13.7, D128-Addendum: heute nur auf der Karte in #E040FB). Auslöser:
  Martin oder ein Nutzer will die aktive Route auch in Matrix und Loops markiert sehen.

- Variante B der gemessenen Loop-Zeiten (T13.6c, D127): ein Korrekturfaktor (gemessen ÷ Modell) über alle Läufe des
  Schiffs, angewandt auf jede Loop, auch ungeflogene; heute rechnet nur eine Loop mit ≥ 3 eigenen Läufen mit ihrem
  Median (Variante A). **Auslöser:** Nutzerwunsch oder ≥ 10 Läufe in einer routes.json.

- Standorterkennung ersetzt den Hub-Button des Rezepts (T13.3b, D123): der Hub, an dem der Spieler steht, statt
  `routes.hub`. Auslöser: Game.log-Location wird gelesen.

- QT-Zeit aus Distanz und der Quantum-Geschwindigkeit des Schiffs statt einer Zeit je langem Sprung (T13.4, D124:
  heute `routes.times.jump` je Sprung > 10 Gm). Auslöser: Nutzer-Report, dass das Ranking lange und kurze Sprünge
  falsch gewichtet, oder Schiffsdaten mit QT-Werten.

- Kipprad (`WM_MOUSEHWHEEL`) scrollt die Hafen-Matrix seitwärts (K der Zwischenabnahme T13.3a: heute nur Shift+Rad).
  WPF hat dafür kein Event, es braucht einen `HwndSource`-Hook; derselbe Hook gälte für jede waagerecht scrollbare Fläche
  des Overlays (schmale Bildlaufleisten im Overlay-Stil, T13.2). Auslöser: Nutzer-Report mit Kipprad-Maus.

- Proben der Zuordnung nach Seite sparen (F10b, D117): `RackAssignment.AssignBySide` prüft jedes Ziel je Seite mit
  einer Machbarkeitssuche; nimmt ein leeres Rack der Seite das Ziel allein, gibt es sicher eine Zuordnung und die Probe
  kann entfallen (Hull B: fast alle 8 Proben). Auslöser: spürbare Planzeit mit Seiten auf einem Schiff mit vielen Racks.

- Kapazitäts-Ausweichweg erst nach den anderen Zielen eines Scans legen (B17, Lauf 135: B 9×1 drängt Cs 4er aus dem
  Block). Heute legt `StopByStop` die Ziele eines Scans größte zuerst; ein Ziel „placed outside sections (capacity)“
  belegt dabei Zellen in fremden Reihen, die für die späteren Ziele feste Hindernisse sind. B17 nimmt solche Racks von
  der Blockregel aus, `SectionBlockTests.A_destination_outside_sections_can_leave_a_gap_in_another_section` hält den
  Fall fest. Auslöser: Hauler-Report über ein Loch in einem Rack mit Kapazitätshinweis.

- winget-Manifest (`winget install SC-CargoPlan`), früher T11.2. Auslöser: Ein Nutzer fragt danach (D109).
- Setup.exe und/oder Code-Signing (D109: heute nur Portable, unsigniert). Auslöser: Nutzer-Reports, dass SmartScreen
  sie abhält (T11.5: Warnung einmal je Download, „More info → Run anyway“).
  **Stand 19.11.2026:** kostenlose Signatur bei der SignPath Foundation beantragt (README-Absatz `7901350`) und am
  19.11.2026 **abgelehnt** (Kriterien: Stars/Forks/Contributors, externe Artikel, Reddit/YouTube-Referenzen). Martins
  Entscheidung: unsigniert bleiben, keine bezahlte Signatur; der README-Absatz ist raus (K12), D109 gilt unverändert.
  **Auslöser neu:** (a) erster Nutzer-Report, dass SmartScreen ihn abhält, oder (b) genug Sichtbarkeit für einen
  SignPath-Reapply. Dann: D-Eintrag (Signatur im Release-Workflow, Gegenargument), „unsigned“-Texte nachziehen – Nexus
  `description.bbcode` (Known issues „Unsigned“, Installationsschritt 3), Wiki Installation (Schritt 4,
  SmartScreen-Bild) und Troubleshooting („Unsigned“), README Schritt 3; Nexus- und SignPath-Bedingungen für
  Herkunftsangaben prüfen (A3).
- Screenreader-Zugang zur Skip-Checkbox der Update-Zeile: Toggle per UIA löst den Command nicht aus (`OnToggle` statt
  `OnClick`, T11.2); dazu die beiden „Clear“-Buttons im Settings-Fenster unterscheidbar benennen. Auslöser: Report eines
  Screenreader-Nutzers.
- Velopack-Log vollständig umleiten: `SetLogger` schreibt heute ab Information und erst ab gesetztem Datenordner nach
  `cargoplan.log`, Velopacks eigene Datei unter `%LocalAppData%\velopack\` bleibt (T11.2, Known issue 6). Auslöser: ein
  Bug-Report, der ohne diese Datei nicht zu klären ist.

- Rechteck-Picker für das Scan-ROI (der Nutzer zieht den Vertragsbereich einmal auf), für Seitenverhältnisse, bei denen
  das relative 16:9-Center-ROI nicht trifft (32:9, 16:10, geänderte HUD-Skalierung; S10.0 nur 21:9 und 16:9 geprüft).
  Auslöser: Nutzer-Report „ROI trifft nicht“.
- `PlanHistory.Entry.Reference` hat seit T10.4b (D107) keinen Leser mehr: `Record`/`PushUndo`/`PushRedo` reichen den Plan
  nach dem Schritt nur noch durch. Auslöser: der nächste Umbau der Undo-Historie (Messung `UndoTimingTests`, Test allein).
- `ScreenCaptureTests.A_hundred_captures_leave_the_gdi_object_count_as_it_was` zählt GDI-Objekte des ganzen Testprozesses,
  während WPF-Tests parallel rendern; einmal rot in T10.4b. Auslöser: zweites Auftreten → eigene Collection ohne
  Parallelität oder Toleranz mit Messung begründen (Lehre T7.1d).
- Vertragsliste in einem Scan statt eines Scans pro Vertrag (S10.0: ein Scan = ein Vertrag). Auslöser: Nutzer-Report.
- Mehrseitige Verträge (Text länger als eine Bildschirmseite, scrollen und zusammensetzen). Auslöser: Nutzer-Report
  oder ein Vertrag, dessen Lieferungen im Scan fehlen.
- **Kiosk-Manifest als autoritative Quelle** für die Mengen. Auslöser: Der Aufzug liefert eine andere SCU-Summe als der
  ACCEPTED-Text. Martins Antwort steht aus; IC STARC-175359/223408 deuten darauf hin.

- `holo-v2`- und `holo-v3`-Release (Pre-Releases im App-Repo) samt Tags löschen. Anlass: D114 – seit v0.6.0 kommen die
  Holos aus dem Data-Release, nur v0.3.0–v0.5.0 fragen noch `holo-v2` und v0.5.1 `holo-v3` (D63-Addendum T12.6a,
  Martin 19.11.: gleiches Datum für beide). **Auslöser: 31.01.2027** (zwei Monate nach v0.6.0). Danach: beide
  Manifest-URLs 404 prüfen, die alten Versionen zeigen den Umriss; CONTRIBUTING „Release hygiene“ (Holo-Releases im
  10er-Fenster) mitziehen.
- Modelle für 135c, 600i Executive Edition und F7C Hornet Mk II bei Sciirof (Motherlode) anfragen, mit Rückmeldung zur
  Handprüfung als Gegenleistung (Session 4a/4c). Auslöser: nach dem Launch, mit der Nachricht zu v0.3.0 (R5).
  **Stand 19.11.:** F7C erledigt (Spieldateien seit `ships-2026.11.1`, T12.2), 135c-Transform angekündigt
  (Shipdata-Backlog), **600i EE angefragt** (Discord 19.11.). **Auslöser: Sciirofs Antwort.**
- Sciirof fragen, warum die **Cyclone** im Katalog 2026-11-16 (4.10.3-LIVE.13165946) fehlt; bis dahin behält sie ihre
  holo-v2-Datei und ihren Umriss, `ships/cyclone.json` bleibt `absent` (V2). Auslöser: nächste Nachricht an Sciirof.
  **Antwort Sciirof (18.11.):** kommt ggf. zurück; die Pipeline deckt das mit SD6 „wieder da“ ab → Shipdata-Backlog
  (T12.6b), hier nichts zu tun. **→ Shipdata-Backlog.**
- Sciirof fragen nach einer Platzierung (Transform) für das Grid der **135c**: Modell `ORIG_135c` ist seit 2026-11-16 im
  Katalog, aber ohne Transform bleibt sie `kept` (Fleetyards-Racks, holo-v1). Mit Transform: Racks und Anker aus dem
  Modell. Auslöser: nächste Nachricht an Sciirof.
  **Antwort Sciirof (18.11.):** Transform kommt voraussichtlich; die Pipeline stoppt dann mit PR „override obsolete“
  (Regel in T12.6b), hier nichts zu tun. **→ Shipdata-Backlog.**

- Sektionsreihenfolge per Legenden-Drag (Spielerreihenfolge). Auslöser: Hauler-Report, dass die Legendenreihenfolge nicht reicht.
- `defaultFillOrder`, `fillRows`/`grouping`-Default pro Schiff in der Schiffs-JSON. Auslöser: zweites Schiff braucht einen anderen Default.
- Neubewertung „Sync-Mission wartet trotz freier Zellen“ (D89, Entscheidung 2). Auslöser: Live-Test, in dem eine Sync-Mission wartet, die mit `none` Platz hätte.
- Sektionsgrenzen in der Schiffsansicht zeichnen. Auslöser: Hauler-Report, die Farben zeigen es heute.
- Legend limit covers stop rows only; warnings stack below unbounded – revisit if a user reports it (K7/D80;
  16.11.: RAFT und Hull A mit 16 Missionen bei 30 % ok). Auslöser: Nutzer-Report.

- Warteeinheit Lieferung statt Mission (K6.4, E1): eine teilweise geladene Mission, deren Rest keinen Platz findet, lässt
  heute den Editor-Plan ablehnen. Auslöser: eine solche Ablehnung am Aufzug, vor allem nach K6.5 (Ziel an geladener
  CT-Mission nachgetragen). Aufwand: ≈ 20 Stellen an `Mission.Unplaced`, Formatfeld `stops[].unplaced`, Wartezeilen pro Lieferung.
- `RackAssignment` mit Hindernissen (K6.4, E2): mit geladenen Kisten legt der Planer nach der D41-Regel statt exakt (D64).
  Auslöser: Hauler-Report „Fragmentierung bei geladenen Kisten“ bzw. „Re-plan found no better layout“ ohne erkennbaren Grund.
- `CODE_OF_CONDUCT.md`, sobald es Contributors gibt; Community Standards mahnt es an, ein Solo-Repo braucht es vor dem ersten Hauler nicht (T6.4).
- Topmost-Fallback (`SetWindowPos(HWND_TOPMOST)` per Timer) nur bei Issue-Report mit Repro. Im T3.1-Test blieb das Overlay über Borderless-SC (D13).
- Vorschau-Maximum mit SC: einzelne Schlüsselwechsel kosten 20–25 ms (T8.7, M5; p95 5,2 ms, ohne SC max 12 ms); die
  16-ms-Regel (D65) fängt sie ab. Erst klären, ob CPU-Konkurrenz mit dem Spiel oder eine GC die Spitzen macht, dann ggf.
  der Recorder im echten Overlay (T8.7 R1). Auslöser: spürbares Nachziehen der Vorschau am Aufzug.
- `ShipCamera.PxPerCell`/`PanX`/`PanY` (Lesefelder für Kameras von vor D83, T8.1) entfernen. Auslöser: der nächste
  Schema-Bump von settings.json; nach v0.1.0 schreibt kein Build sie mehr.
- Hysterese für Rack-Nummern: Fläche wechseln oder ausblenden erst nach einem Mindestabstand, damit eine Nummer beim Drehen
  nicht hin- und herspringt (D83, T8.2). Auslöser: Flackern am Aufzug (T8.7) oder Hauler-Report.
- Kiste unter einem leeren vorderen Rack ist in der Ansicht nicht anklickbar (Regel D21 „erstes Rack entscheidet“);
  Alternative (b) nächste Kiste über alle Racks, Ablage behält „erstes Rack“. Auslöser: Hauler-Report oder Martin am Aufzug
  (Hull A von oben, Rack 1 leer). Wächter: `SceneHitTestTests.An_empty_rack_in_front_covers_the_cargo_behind_it` (T8.3, E1).
- Orbit-Snap auf feste Winkel (z. B. 45°-Raster per Taste), falls freies Drehen schwer wiederholbar ist (D15).
- Editor-Position in `settings.json`, Entwurfs-Autosave, Undo im Editor, falls der Zwei-Minuten-Durchlauf daran scheitert (D19). Undo-Teil → K2.
- Backdrop-Blur hinter dem Fenster (Spike: DWM vs. AllowsTransparency) (D28). Auslöser: Hauler-Report „Legende trotz Halo unlesbar“.
- IBM-Palette (`648FFF 785EF0 DC267F FE6100 FFB000`) als vierte Stop-Palette, sobald eine IBM-eigene Quelle die Hex-Werte nennt; Orange liegt ΔE76 26 am Problemrot (unter der Schwelle 33,6), müsste also ohne Orange kommen (K4.2). Auslöser: Hauler fragt danach.
- `appearance.crates.customStopColors` (Hex-Liste, aktiv bei `stopPalette = custom`), falls ein Hauler mit seltener Farbfehlsicht keine der drei Paletten lesen kann. Gegen: ungeprüfte Farben (D29), und eine Liste im Look-Record bricht die Gleichheit, an der K4.3 „Custom“ erkennt (K4.2).
- Startordner der Look-Dialoge (Export/Import, K4.3): ohne `InitialDirectory` nimmt Windows den zuletzt benutzten Ordner der App, bei Martin `AppData\Roaming\VoiceAccess\UserPhrases\de-DE`. „Dokumente“ als Start beim ersten Export, falls Hauler ihre Datei nicht wiederfinden. Auslöser: Meldung.
- `MissionFrame` (weiß, D68) ist dieselbe Farbe wie Okabe-Weiß (ΔE 0), obwohl der Kommentar „white is in no stop colour“ sagt: ein ausgewählter Missionsrahmen um eine weiße Kiste trägt nichts. Befund aus K4.2, kein Task; Auslöser: Look-Gate oder Hauler-Meldung.
- Starbreaker (Fleetyards-Extractor, Rust) als Quelle für die Gitter von Frachtmodulen. Auslöser: zweites Schiff mit Frachtmodul.
- Sync Ships in der App (Fleetyards-API), falls sich Frachtgitter häufiger ändern als Releases erscheinen oder Hauler zwischen Releases fehlende Schiffe melden. Voraussetzungen: D-Eintrag Netzwerkzugriff des Overlays, Lizenzfrage für Laufzeitabrufe, Merge-Logik aus import-fleetyards.ps1 nach C# (T7.1b; das Skript liegt seit 4c nur noch in der Git-Historie, `a3430b9^`, D94). Seit D92/D94 wäre die Quelle Motherlode, nicht Fleetyards.
- `CrateLayout.InOrder` beschleunigen (`StartingAt` ohne LINQ, Pruning), Auslöser: ein echter Plan mit der Notiz „too many crates to rearrange“ (D54). Erwartet bei Racks ab ~80 Zellen mit vielen 1-SCU-Kisten (T7.1c: 9×3×3, 32 + 40 × 1).
- Optionale Spieler-Reihenfolge (Legende per Drag sortieren) → Stapelhinweise relativ zur Spieler-Reihenfolge („Shubin liegt auf Riker, Riker kommt zuerst“). Auslöser: Hauler wollen wieder wissen, welche Kiste zuerst runter muss (D64).
- B1-Restfall: abgeschnittenes Fragment ohne Ergänzung. Capture 21–25 (24.10.): „to Thur“ bricht um, OCR liest „Thundering“ als „Thur…“, „Melg“ entsprechend; die Ergänzung aus der Drop-off-Liste greift nicht, weil das Fragment kein Präfix ist. Auslöser: weitere Fälle in echten Captures.
- Mengen pro Abholort („collect 3 from A, 2 from B“) statt einer Ortsliste ohne Mengen (D68). Auslöser: CT oder das Spiel
  nennen die Teilmengen.
- Kisten anderer Missionen ausblenden statt dimmen (D68). Auslöser: Martin oder ein Hauler will es nach dem Spieltest.
- Abholort ändern ohne Re-plan (heute braucht jede Editor-Änderung „Plan“, D19). Auslöser: ein Hauler trägt Abholorte erst
  nach dem Beladen nach und verliert dabei Moves.
- Mehrsprachigkeit, falls nicht-englische Hauler danach fragen. Beginnt beim Parser (deutsche CT-Captures als Fixtures), nicht bei `.resx` (D53).
- Fleetyards-Lage für Modul-Laderäume (Carrack, Caterpillar-Module und -Nase): heute modul-lokale Offsets, die überlappen, also generierte Reihe (D78). Auslöser: Fleetyards liefert schiffsweite Offsets für Module.
- Hull C: Stapelrichtung je Arm. Heute quer zum Arm, damit die Gitter 8×8×6/8×4×6 bleiben (D78); radial nach außen wie bei der Hull A hieße 8×6×8/8×6×4 mit Achse vom Kreuz weg. Auslöser: Beobachtung im Spiel oder in einem Beladungsvideo.
- Hull C: innerer und äußerer Block eines Arms ein Gitter oder zwei. Heute zwei Racks wie bei Fleetyards, beide einzeln voll packbar (K3.2). Auslöser: ein Hauler meldet, dass ein 32er über die Blockgrenze liegt.
- Kisten großer Schiffe im Default-Overlay klein: C2 13,2 px, Hull C 5,1 px pro Kistenkante (400 × 302, nach K5.2c), unter dem Hull-A-Wert 27,2 (Befund K5.2c, D62-Addendum). Auslöser: ein Hauler meldet zu kleine Kisten auf einem großen Schiff.
- Railen: die generierte Reihe (53 Zellen) ist länger als der Rumpf (40 Zellen), ragt aus dem maßstabsgetreuen Umriss (K5.2c). Auslöser: Fleetyards-Offsets für die Railen oder eine Meldung aus dem Spiel.
- Doku aus `docs/wiki/` im Hauptrepo per Action ins Wiki spiegeln – Auslöser: erster externer Doku-Beitrag.
- Screenshots/GIFs auf Perspektive nachdrehen (alle Shots von `docs/shots/SHOTLIST.md`, Hero-GIF eingeschlossen; D85) –
  Auslöser: nächstes Release mit sichtbarer Änderung der Ansicht oder erster Nutzer-Report „sieht bei mir anders aus“.
- UI-Text-Konsistenz (Befund T7.5a): Schiffswechsel-Dialog mit Yes als Default, Re-plan mit No; Export… und Remove ohne
  Tooltip, gesperrte Knöpfe nennen ihren Grund nur teilweise (Plan, ↑/↓, Add to mission ja; Export…, Re-plan, Discard plan,
  Delete mission nein); Hotkey-Notice „already in use“ nennt den JSON-Key statt des Fenster-Labels; Notices mal mit, mal
  ohne Schlusspunkt, „crates capped …“ klein; Weiß dreifach belegt (Rand „loaded“, Missionsrahmen, Okabe-Weiß). Auslöser:
  nach v0.1.0.
- Auffangnetz je `DispatcherTimer` (Review F10): das D82-Netz (`GuardedAsync`, Pause nach 5 Fehlern) deckt nur den
  Sync-Tick; `PlanSaver`, `OverlayBoundsSaver`, `CursorStateMonitor`, `HotkeyService`, `SettingsSession` laufen in
  `DispatcherUnhandledException` (Log + Dialog, App endet). Bewusst so, die Ticks fangen selbst. Auslöser: ein Crash-Report
  aus einem dieser Ticks.
- Virtual-Key-Codes an einem Ort (Review F16): `NativeMethods.cs` (Maustasten), `HotkeyPoller.cs` (Modifier),
  `HotkeyParser.cs` (Tasten), kein Wert doppelt. Eine `VirtualKeys`-Datei. Auslöser: T10.3 braucht den Scan-Default als VK
  oder ein vierter Ort.
- Ubuntu-CI ohne WPF (Review F20): Ubuntu kompiliert alle Projekte inkl. WPF (`EnableWindowsTargeting`), testet aber nur
  Core und Import. Auf `Core`, `Import`, `Cli` und ihre Tests beschränken spart die Referenzpack-Kompilierung. Auslöser:
  die CI-Laufzeit stört.
- `HoloLoaderTests.WaitFor` (Review F21): Polling 200 × 10 ms (2 s Deckel), einziger zeitabhängiger Test im Default-Run.
  Auslöser: der erste rote Lauf auf einem Runner (Lehre T7.1d).
- Lange Methoden im Planer (Review F22): `CrateLayout.Apart` (192 Z.), `LoadPlanner.LayStop` (106 Z.); `App.OnStartup`
  schneidet T10.1. Auslöser: die nächste inhaltliche Änderung an einer der beiden.
- Schiffs-Schema 4 nicht mehr lesen (Review F6): v0.1.0 lieferte 5, Community-Dateien sind 5 oder 6. 23 `TestShips` und
  `PlainShip()` in `ShipLoaderTests` stehen auf 4, zwei Theories prüfen 4 ausdrücklich (K10: Umbau größer als der Nutzen).
  Auslöser: der nächste Schiffs-Schema-Sprung (7), im selben Zug.
- `ImportMotherlodeScriptTests` aufteilen (K10, F26): 13,4 s in einer Klasse, jeder Test startet PowerShell; xUnit führt
  eine Klasse nacheinander aus, sie bestimmt die Core-Wandzeit (15,0 s). Zwei bis drei Klassen laufen parallel. Auslöser:
  der Core-Testlauf stört.

- Game.log-Reader (Phase 13, Design §1.6, §4.1): angenommene Verträge, missionId und Abschluss aus dem Log statt aus dem
  Accepted-Scan. Auslöser: Nutzer wollen den Accepted-Scan sparen.
- Hotkey für den Reiterwechsel Cargo | Plan (T13.2, D120): gesperrt lässt sich die Leiste nicht klicken. Auslöser: ein
  Spieler wechselt im Lock-Modus.
- Fenstergröße je Reiter (T13.2, D120): die Matrix nutzt die Fläche von Legende und Schiffsansicht. Auslöser: Bild- oder
  Spieltest zeigt, dass die Standardgröße für die Matrix nicht reicht.
- Board-Hub für planetary und local (D121): dort bleibt eine leere Pool-Seite leer. Auslöser: ein Scan zeigt, wo ein
  solches Board steht.
- Zähler-Überwachung „HAULING – STELLAR n“ (Phase 13, Design §1.4, §4.3 Schritt 8): ändert sich n, Hinweis zum
  Nachscannen; nur Komfort, keine Planer-Logik (Invariante 4; den Pool gibt es seit U3 nicht mehr). Auslöser:
  Nutzer-Report „Angebote veraltet“.
- Planetary- und CrossStanton-Verträge im Planer (Phase 13 plant nur Stellar; Design §5: Sichtbarkeitsregel offen,
  vermutlich Nähe zum Pickup). Auslöser: Sichtbarkeitsregel geklärt oder Nutzer-Report.
- Pyro-Fraktionsgate HH/CFP (Design §7.6): sieht ein Spieler nur eine Seite? Bis dahin Fraktion als Filter in den
  Settings (T13.3). Auslöser: empirischer Befund im Spiel.
- Red-Wind-Regionen (`RegionA`–`RegionD`) auf dem Pyro-Board (T13.3, Design §5, §7.6): heute nur `Solar`, der Reiter sagt
  es. Auslöser: erster Pyro-Scan einer Region-Variante zeigt, welche Station welche Region hat.
