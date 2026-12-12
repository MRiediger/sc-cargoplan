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
| Phase 14 – VR-Modus (S14.0–T14.7a, v0.9.0) | 27.11.–01.12.2026 | D131 | [phase-14-vr.md](docs/tasks-archive/phase-14-vr.md) |
| Bugfix B19 – Stationsleiste im Scrollbereich | 29.11.2026 | D126 | [bugfix-b19-station-bar-scroll.md](docs/tasks-archive/bugfix-b19-station-bar-scroll.md) |
| K13 Plan-Reiter ausblendbar | 01.12.2026 | D120 | [k13-plan-tab-toggle.md](docs/tasks-archive/k13-plan-tab-toggle.md) |
| Release v0.9.0 | 01.12.2026 | – | [release-v0.9.0.md](docs/tasks-archive/release-v0.9.0.md) |
| Backlog III (K14, K15), Release v0.9.1, Bugfix B20 | 03.12.2026 | D132 | [backlog-iii.md](docs/tasks-archive/backlog-iii.md) |
| Backlog IV (K16, K17, K18), Release v0.9.2 | 04.–05.12.2026 | D133–D134 | [backlog-iv.md](docs/tasks-archive/backlog-iv.md) |
| Backlog V (T13.9, B21, K19–K21), Release v0.10.0 | 08.–09.12.2026 | D135–D139 | [backlog-v.md](docs/tasks-archive/backlog-v.md) |
| Bugfixes B23, B24, B23b, Release v0.10.1 | 10.12.2026 | D140 | [release-v0.10.1.md](docs/tasks-archive/release-v0.10.1.md) |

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
- **Darstellungs-Gates mit den Extremwerten der Settings fahren**, nicht nur mit den Defaults: kleinste und größte
  Deckkraft, Breite, Größe, die ein Spieler einstellen kann. Anlass Phase 14: Holo-Deckkraft 6 % kam in der Brille als
  schwarze, deckende Silhouette an (`PrintWindow` liefert kein Alpha); die Gates T14.1–T14.4 fanden es nicht, erst
  Martins eigene Einstellung im Spiel-Gate T14.5 zeigte es, und der Merge musste auf S14.7/T14.7a warten.
- **Fremd-Treiber-Verhalten gehört in den Spike**, nicht ins Gate: wie reagiert jede Komponente der Kette (Treiber,
  Runtime, Compositor) auf Connect, Trennen und Beenden unseres Prozesses. Anlass Phase 14: dass VRto3D CargoPlan zur
  App macht (Profil, `auto_focus`-Recenter, pausierter Renderer beim Trennen), zeigte sich erst in den Gates T14.3b
  und T14.5; geklärt erst in S14.7 aus VRto3Ds Quelle und Log. Im Spike gehören dazu die Logs jeder Komponente
  (`vrto3d.txt`, `vrserver.txt`) bei Connect, Trennen und Beenden.
- **Textdateien für fremde Werkzeuge mit explizitem Zeilenende schreiben, nie mit dem Plattform-Default.** Anlass B20:
  `publish.ps1` schrieb die mtree-Liste für bsdtar mit `WriteAllLines` (CRLF unter Windows); libarchive 3.8.1 aus dem
  Windows-Update vom 03.12.2026 lehnt das ab und packte einen leeren Tarball, ältere Versionen schluckten es still. Dazu
  ein Wächter, der unabhängig von der Werkzeugversion anschlägt, sonst bleibt der Fehler auf ungepatchten Runnern
  unsichtbar.
- **Ein Release ist erst abgeschlossen, wenn der Wiki-Push in seinem Abschnitt steht.** Anlass v0.10.0: Tag und
  GitHub-Release am 09.12.2026, der Wiki-Branch `v0.10.0` blieb lokal, `master` stand bis 10.12. auf v0.9.2.

---

## Release v0.10.0 (Abschluss Backlog V, Branch `release/v0.10.0`)

Backlog V (T13.9, B21, K19, K19b, K19c.1/1b, K19c.2, K20, K21a, K21c, K21b, D135–D139) steht im
[Archiv](docs/tasks-archive/backlog-v.md); hier bleibt der Release bis zu seinem Abschluss. Nächste freie D-Nummer:
**D141** (D140 an Bugfix B23).

### [ ] Release v0.10.0

Muster [Release v0.9.2](docs/tasks-archive/backlog-iv.md), Branch `release/v0.10.0` ab `3ab13bf` (Startprompt Martin,
09.12.2026): Textabgleich → Release-Notes mit Freigabe durch Claude.ai → Tag → ZIP nachmessen → Auto-Update prüfen →
Wiki-Push → Archivierung. Inhalt laut `git log v0.9.2..main`; K19c.3 ist nicht gemergt und nicht im Release.

**Befund vor dem Plan (09.12.2026):**
- `main` = `origin/main` = `3ab13bf`, CI grün (Run 48324847435). Dependabot #37 (coverlet, nur Tests) ist mit `d93ef9d`
  drin.
- Pin `ships-2026.11.2`, Latest im Shipdata-Repo `ships-2026.12` (kein `.12.1`). Vergleich der beiden Stände Datei für
  Datei: Hauling-Templates und Positionen inhaltlich gleich (nur `dataVersion`, `source`), 105 Schiffsdateien nur mit
  neuem `source`, neu `hy_n.json` (111 Dateien). Als Baseline brächte `ships-2026.12` jedem Start die B21-Notice.
- Neue Schlüssel seit v0.9.2 (additiv, nur geschrieben, wenn nicht Default): `routes.loopsType`, `routes.times.surface`,
  `appearance.map`, routes.json `kind: "shuttle"` (Route und Lauf).
- README und Nexus seit v0.9.2 unverändert; Wiki-Branch `v0.10.0` lokal mit 11 Commits über `master` `7510788`
  (= `origin/master`), nur `Plan-tab.md` und `Preferences.md`.

**Präzisierungen in der Planphase, ratifiziert durch Freigabe (09.12.2026, „Freigabe Release v0.10.0 mit E1–E4, dazu
E5“):** Stufen wie v0.9.2: (1) Textabgleich, Rückweg-Messung, D113-Addendum, Archiv → Halt 1, (2) Notes mit lokalem
Pack → Halt 2 (Claude.ai), (3) Draft-PR nur für CI, Merge `--no-ff` lokal, Martin pusht und taggt, Release-Prüfung,
erster Frame, Gate Auto-Update v0.9.2 → v0.10.0 auf `cargotest` → Halt 3, (4) Wiki-Merge, Nachlauf.
- **E1 Kein Pin-Bump**, Pin bleibt `ships-2026.11.2`: der Bump brächte inhaltlich nur `hy_n` und jedem Nutzer bei jedem
  Start eine Notice für einen Pipeline-Fehler. D113 wird für v0.10.0 einmal bewusst ausgesetzt, als D113-Addendum mit
  diesem Grund; Bump mit `ships-2026.12.1` im nächsten Release. `ShipDuplicateDataTests` bleibt Handtest, die Fixture
  deckt CI. Gegen: CI sieht das echte Paar weiter nicht.
- **E2 Hyun-Texte auf die Notice umschreiben** (Wiki-Troubleshooting, Nexus, Notes, ein Wortlaut): die amber Zeile
  „Ship file hyun.json skipped: same ship as hy_n.json (newer).“ ist harmlos und verschwindet mit dem nächsten
  Data-Release; v0.9.2 und älter zeigen die Hyun doppelt.
- **E3 Screenshots P3 und P4 neu**, beide zu Halt 1 von Martin, Dateinamen bleiben (Wiki-Links): P3 Loops mit
  Type-Knopf, Area-Knopf und einer Shuttle-Zeile, P4 Karte mit Bögen, Clustern bei Fit und Dimmen.
- **E4 Rückweg auf v0.9.2 messen statt annehmen**, je neuen Schlüssel einzeln am Download.
- **E5 Regel P3 der Karte (K19c.2) für Nutzer erklären**, weil sie B22 ausgelöst hat (09.12.2026); kein Code. Im Wiki
  „Plan tab“, Abschnitt Map, und in den Notes unter New (Karte): „Clusters show while no route, draft or focus is on the
  map; with a running plan the map stays expanded – end the plan or clear the focus to see the clusters.“

**Befund Stufe 1 (CC, 09.12.2026):**
- **Rückweg auf v0.9.2, am Download gemessen** (`SC-CargoPlan-v0.9.2-win-x64.zip`, SHA256 = `.sha256`, App-Exe aus
  `current\`, je Fall ein leerer `--data-dir`, genau eine Abweichung vom Kontrollfall; Notices per UI Automation
  gelesen). Kontrollfälle: Settings = Beispiel aus `settings-format.md`, routes.json = Custom-Beispiel aus
  `routes-format.md`. Die Shuttle-, Planetary- und Local-Dateien hat v0.10.0 selbst geschrieben (Release-Build von
  `3ab13bf`, Loops → Type bzw. Area → Zeile → Start plan per UI Automation); Planetary und Local aus zwei synthetischen
  Beobachtungen nach dem Muster `SyntheticScans` (Rookie Direct XS Aluminum Everus Harbor → HDMS-Lathan, Junior Direct
  Small Stims HDPC-Cassillo → HDMS-Lathan; v0.10.0: `2 observations: 2 matched`).

  | Fall | v0.9.2 sagt | Was verloren geht |
  |---|---|---|
  | Kontrolle Settings | nichts | nichts |
  | `routes.loopsType: "shuttle"` bzw. `"ring"` | Notice `Settings not loaded, using defaults (The JSON property 'loopsType' could not be mapped to any .NET member contained in type '…RoutesSettings'.) …` | **alle Settings**; erstes Speichern legt `settings.json.bak` an |
  | `routes.times.surface: 12` | dasselbe mit `'surface'` (`…RoutesTimes`) | **alle Settings**, wie oben |
  | `appearance.map` eigene Werte | dasselbe mit `'map'` (`…AppearanceSettings`), bestätigt die Messung vom 08.12. | **alle Settings**, wie oben |
  | `ship: "hy_n"` mit heruntergeladenem `ships-2026.12` | nichts; `ships-2026.12 (downloaded) …, 111 ships`, Loops mit „GAMA Hyūn“ | nichts (Hyun doppelt in der Liste wie bisher) |
  | Kontrolle routes.json (Custom-Route) | `0 observations`, Stationsleiste `(0/5)` | nichts |
  | laufende Shuttle-Route | nur Logzeile `Routes not loaded (… LoopKind 'shuttle' is unknown, use "localRing", "direct", "systemWide", "custom".). The next save keeps the file aside.`, **keine Notice** | **Route, Beobachtungen und Läufe**; erstes Speichern verschiebt die Datei nach `routes.json.unreadable-…` (wie `seenBy` in v0.9.1) |
  | Shuttle-Lauf in `runs[]` | Logzeile `runs[0] left out: LoopKind 'shuttle' is unknown …` | der Lauf; **beim ersten Speichern von v0.9.2 (Start plan) ist `runs` weg** (gemessen) |
  | laufende Planetary-Direct-Route (Hub Everus Harbor) | `2 observations: 0 matched … 2 none`, Stationsleiste `(0/2)` | nichts; die Beobachtungen bleiben beim Speichern in der Datei (gemessen: 2 → 2 nach ›) |
  | laufende Local-Direct-Route (Hub `HDPC-Cassillo`) | dasselbe, Stationsleiste `HDPC-Cassillo (0/2)` | nichts |
  | Custom-Route mit Oberflächen-Hub (Kontrolle von Hand geändert) | Stationsleiste `HDPC-Cassillo (0/5)` | nichts |
  | Shuttle: **End plan** in v0.10.0 (UI Automation), dann v0.9.2 | v0.10.0 `plan ended: Port Tressler ⇄ MIC-L1`, Datei ohne Route; v0.9.2 liest sie, nur `runs[0] left out` | nur der Shuttle-Lauf (s. o.) |

  Look-Datei mit `map`: nicht erneut gemessen (Import per Dateidialog), es gilt die Messung vom 08.12. mit v0.9.2s Leser
  (`settings-format.md`). Folgerung: README, Nexus, Wiki (Installation, Troubleshooting) und Notes raten „End plan“ vor
  dem Rückweg, `Type: all` und „Reset to defaults“ in Plan tab und Map; `settings-format.md` und `routes-format.md`
  stimmen mit der Messung (keine Korrektur).
- **`ShipDuplicateDataTests` von Hand** gegen Martins Download `ships-2026.12` (`CARGOPLAN_SHIP_DATA`): 2/2 bestanden
  (genau `hy_n`, Paar `(hyun, hy_n, Newer)`, Varianten 4/3/2/2).
- README: Plan-Zeile (Shuttles, Planetary/Local aus Scans, Karte mit Clustern), Known-issue-Block „… new in v0.10.0“
  (Planetary/Local aus Scans, zwei Rückweg-Zeilen). Nexus: dieselben Zeilen, Hyun-Zeile nach E2, Versionsbeispiel 0.10.0
  (auch `checklist.md`); Schiffszahl 109 bleibt (Pin unverändert).
- Wiki-Branch `v0.10.0` (`e3d11c0`, lokal): `_Footer` 0.10.0, `Home` (Neues in v0.10.0), `Installation-and-first-start`
  („Coming from v0.9.2“, Rückweg-Absatz), `Troubleshooting` (Hyun nach E2; Block v0.10.0: Planetary/Local aus Scans,
  Cluster unter laufendem Plan, Rückweg Shuttle-Route, Shuttle-Läufe, Rückweg Settings mit Fehlermeldungen und
  Handweg), `Plan-tab` (E5-Satz im Abschnitt Map). Der K21b-Commit `c9eab9c` nach `c8b21d0` und die übrigen Commits seit
  `7510788` gegen Loops/Shuttle/Type/Area/Planetary/Local/Map und „Preferences“ (Map, Oberflächenzeit) geprüft: stimmen.
  Link-Check 265 Links (Wiki intern, README und Nexus ins Wiki), 0 kaputt; Gegenprobe 1 von 1 gemeldet.
- D113-Addendum (E1) in `docs/decisions.md`.
- Archiv (K11): Backlog V nach `docs/tasks-archive/backlog-v.md`, zeichengleich gegen `3ab13bf` geprüft; Index-Zeile.
  K19c.3–c.5 als bedingte Zeilen ins Backlog.
- **Offen für Halt 1:** Screenshots P3 und P4 (E3), Aufnahme durch Martin.

**Halt 1 abgenommen (Claude.ai, 09.12.2026):** Troubleshooting-Eintrag „No clusters on the map“ bleibt. Screenshots
P3/P4 geliefert (Martin): P3 im Wiki `media/plan-loops.png` (756 × 993), P4 lag im Wiki als `media/plan-map.png` und ist
nach `docs/images/plan-map.png` verschoben (1056 × 1002; das Wiki zeigt P4 per Raw-URL aus dem App-Repo). SHOTLIST und
Alt-Texte beschreiben, was die Bilder zeigen. **Abweichung von E3, offen für Halt 2:** P3 zeigt `Type: direct`, also
keine Shuttle-Zeile; P4 ist hineingezoomt (Bögen, Dimmen, Fokus Everus Harbor), keine Cluster bei Fit; beide tragen die
amber Hyun-Notice.

**Befund Stufe 2 (CC, 09.12.2026):**
- Lokaler Pack auf `release/v0.10.0` (`publish.ps1 -Version 0.10.0 -DeltaBase github`): `Delta 0.9.2 -> 0.10.0`, 16
  Dateien gepatcht, 380 gleich, 0 neu; Delta 1 195 571 B (**1,20 MB**, v0.9.2: 1,00 MB; zehn Sessions App-Code);
  Layout-Check passed (394 Dateien in `current\`, 110 Schiffsdateien `ships-2026.11.2`, 5 PDBs, Version 0.10.0);
  Tarball-Check passed (328 Dateien, 66 718 931 B, +32 994 B). ZIP 104 874 390 B (100,02 MiB) gegen v0.9.2
  104 819 448 B: **+54 942 B**. Publish-Ordner 394 Dateien, 229,5 MiB.
- Notes `docs/release-notes/v0.10.0.md`, Aufbau v0.9.2: Headline · Updating (≈ 1,2 MB) · New: shuttles (K20) · New:
  planetary and local contracts (K21a, K21c) · New: the map (K19, K19b, K19c.1/1b, K19c.2 mit E5-Satz, K21b) · Changed
  (Oberflächenzeit, Start T13.9, Hyun B21 im E2-Wortlaut) · Files · Size (Pin `ships-2026.11.2`, E1) · Known issues
  (Rückweg auf v0.9.2 exakt nach der Messung: Shuttle-Route mit Dateiname und Rückweg, Shuttle-Läufe, Settings mit allen
  drei Schlüsseln, `.bak`-Regel „jeder Start ersetzt das Backup“, Look-Datei, Planetary/Local, `hy_n`; die v0.9.1-Zeilen
  zu einer zusammengefasst; die übrigen gültigen aus v0.9.2) · Fuß unverändert. Link-Check: 7 externe URLs 200,
  Wiki-Anker gegen den Branch `v0.10.0` 0 kaputt.
- **Präzisierung zu Punkt (1) der Halt-1-Antwort:** eine Look-Datei mit `map` verwirft in v0.9.2 *nicht* die Settings,
  sondern wird als Ganzes nicht importiert (Messung 08.12. mit v0.9.2s Leser, `settings-format.md`); die Notes sagen das
  so. Zum Rückweg per `.bak`: v0.9.2 ersetzt das Backup beim ersten Speichern jedes Starts (`settings-format.md`), also
  zurückbenennen, bevor irgendeine Version wieder startet.
- CLAUDE.md (Distribution): v0.10.0 100,0 MiB (+55 KB), Delta von v0.9.2 1,20 MB, Stand v0.10.0.

**Halt 2 abgenommen (Claude.ai, 09.12.2026)** mit vier Wortlaut-Korrekturen, eingearbeitet: K1 Shuttle-Beispiel
durchgehend `Port Tressler ⇄ MIC-L2`; K2 „are now on the planet's board“; K3 Nebensatz zu 20 % auf zwei Meter
gestrichen; K4 Pyro-Klammer gestrichen. Screenshots (E3): beide neu, Aufnahme Martin. Vorbereitet durch CC: Datenordner
als Kopie von Martins Daten ohne Download `ships-2026.12` (nur Pin, keine Hyun-Notice), Plan beendet, Hull B,
Update-Checks aus, `routes.loopsType` = shuttle; Probe am Pack: keine Notice, Loops zeigt `Port Tressler ⇄ MIC-L2`
oben, Karte bei Fit vier Cluster (ArcCorp · 6 · 108, Crusader · 4 · 44, Hurston · 6 · 116, microTech · 6 · 95 inside).
**Aufnahme Martin (09.12.2026, 17:04), E3 erfüllt, Abweichung aus Halt 1 erledigt:** P3 (756 × 993) `Type: shuttle`,
Stellar, `Port Tressler ⇄ MIC-L2` oben; P4 (768 × 856) Karte bei Fit mit vier Clustern und Bündelkanten; beide ohne
Notice. SHOTLIST, README- und Wiki-Alt-Texte auf die Bilder nachgezogen.

**Stufe 4 Wiki-Push (CC, 10.12.2026):** Wiki-`master` `25c75cf` lokal, `--no-ff` aus `v0.10.0` (`11ff2a7`, Baum =
`v0.10.0`) über `7510788` (= `origin/master`): 14 Commits, 7 Dateien (`Home`, `Installation-and-first-start`,
`Plan-tab`, `Preferences`, `Troubleshooting`, `_Footer`, `media/plan-loops.png`). Link-Check gegen `master`: 274 Links
(Wiki intern mit `media/`, README, Nexus `description.bbcode`, `checklist.md`, `summary.txt` und Notes v0.10.0 ins
Wiki), 0 kaputt; Gegenprobe 1 von 1 gemeldet. Wiki-Branch `v0.10.1` (`43f36b1`: B24-Satz, Planetary und Local nach B23)
bleibt über `v0.10.0` und wird nach dem Tag `v0.10.1` gemergt. **Push: Martin.**

**Stufe 3 nachgeholt in Release v0.10.1, Stufe 1 (CC, 10.12.2026):** der Befund zu Tag, ZIP und erstem Frame fehlte in
diesem Abschnitt. Alle Assets frisch in einen leeren Ordner geladen:

| Prüfung | Soll | Ist |
|---|---|---|
| Workflow „Release“ | grün | Run 48350040678 success auf `7cb8b77` |
| Tag | auf dem Merge | `v0.10.0` annotiert („v0.10.0 - shuttles, planetary and local runs, map clusters“), zeigt auf `7cb8b77` |
| Release | Latest, kein Pre-Release, kein Draft | `isPrerelease false`, `isDraft false`, `releases/latest` = `v0.10.0`, 09.12.2026 16:35:19 UTC |
| Body | = `docs/release-notes/v0.10.0.md` | zeichengleich nach CRLF→LF bis auf einen Zeilenumbruch am Ende (13 527 / 13 526 Zeichen) |
| Assets | 7 | ZIP 104 874 450, `.sha256` 99, Full 104 918 461, Delta 1 189 002, Feed 739, Tarball 66 719 342, `.sha256` 108 |
| SHA256 ZIP / Tarball | = `.sha256` | beide gleich |
| `releases.win.json` | 0.10.0 voll + Delta, SHA1/SHA256/Size = Asset | alle gleich; dazu `Full 0.9.2` 104 863 459 = Asset von v0.9.2 |
| `check-portable.ps1` gegen den Download | passed | `passed (394 files in current\, 110 ship files of ships-2026.11.2, 5 PDBs, version 0.10.0)` (PublishDir = lokaler Pack von `7cb8b77`) |
| `check-cli-tarball.ps1` gegen den Download | passed | `passed (328 files in SC-CargoPlan-Cli/, 110 ship files of ships-2026.11.2, CargoPlan.Cli executable, version 0.10.0)` |
| ZIP-Wurzel | `SC-CargoPlan.exe`, `Update.exe`, `.portable`, `current\` | genau diese |
| Runtime (B7) | = v0.9.2 | `coreclr.dll` 10.0.1526.53008 |
| Cli-Version | `0.10.0+7cb8b77…` | `0.10.0+7cb8b77e8dd70159b5eccd5347c006c0e7b05e13`; `ships --version` mit leerem Datenordner `ships-2026.11.2 (baseline)` |
| Erster Frame gegen v0.9.2 | T13.9-Zahl bestätigt, keiner über 1 s | abwechselnd, je leerer `--data-dir`, aus den Downloads, 5 Paare: v0.9.2 **1038**/749/742/738/744 → **744 ms**, v0.10.0 890/701/698/687/686 → **698 ms** (−46 ms); v0.10.0 ohne Lauf über 1 s, v0.9.2 wieder mit dem Kaltstart der Serie |
| Größe | ≈ v0.9.2, Delta ≈ 1,2 MB | ZIP +55 002 B gegen v0.9.2; Delta 1,19 MB (Notes „about 1.2 MB“ stimmt) |

**E2 Release v0.10.1 (Martin, 10.12.2026):** das Auto-Update v0.9.2 → v0.10.0 auf `cargotest` ist nicht gelaufen. Das
Gate gilt als **ersetzt durch v0.10.0 → v0.10.1** (Halt 3 von v0.10.1): v0.9.2-Nutzer landen ab jetzt bei v0.10.1;
über eine Version hinweg lädt Velopack das volle Paket.

**Vollständigkeit `git log --no-merges v0.9.2..main` (35 Commits) → Abschnitt der Notes:**

| Commits | Inhalt | In den Notes |
|---|---|---|
| `efd019b` | Dependabot: coverlet (nur Testprojekte) | nein |
| `e8230c4`, `dd6c681` | Release v0.9.2: Prüfung, Abschluss | nein (betrifft v0.9.2) |
| `7c9dd77`, `7eab188`, `5d8e49f` | T13.9: Hauling-Templates nach dem ersten Frame, Messskript | Changed: faster start |
| `5ef68c1`, `9e2ec59` | K19: Panel-Farben (`appearance.map`), Zoom bis 24× | New: the map (Zoom, Panel); Files |
| `cf7a4db`, `2383c72` | K19b: Bögen | New: the map (lines bend) |
| `49cac26` | K19c.1: blass in Ruhe, Zeiger hebt | New: the map (faint at rest) |
| `4c8181b`, `c61d16b` | K19c.1b: Abschnitt „Map“, zwei Regler, Defaults 40/40 aus dem Gate | New: the map; Files; Known issues Rückweg |
| `eb3fd9d`, `a93b924`, `81afcf8` | K19c.2: Cluster je Planet unter 2×, Bündelkanten | New: the map (one dot per planet, E5-Satz) |
| `bd56bdb`, `c32a854` | B21: eine Hyun, Notice | Changed: GAMA Hyun once; Known issues |
| `19069a0`, `2a6745f` | K20: Shuttle-Loops, Type-Filter (D135) | New: shuttles; Files; Known issues Rückweg |
| `f5b8060`, `c0d0322`, `aa2f4ae`, `b8b5da9`, `85a37b2` | K21a: Planetary, Oberflächenzeit, Area-Filter in Loops, Leerzustände (D136) | New: planetary and local; Changed: surface time; Files; Known issues Rückweg |
| `a43cefb`, `c5135af`, `871c58c`, `b73eaee`, `72349a1` | K21c: Local (D138) | New: planetary and local |
| `a0272a0`, `13198e1`, `4fb1f29`, `e88bf9e`, `8cce603` | K21b: Oberflächenorte auf der Karte ab 8× (D139) | New: the map (outposts one by one) |

**Akzeptanz (Task-Text):**
- [ ] Textabgleich README, Nexus, Wiki (Plan tab, Preferences, Troubleshooting, Footer, Home, Installation), Rückweg auf
  v0.9.2 gemessen, Link-Check
- [ ] Release-Notes freigegeben durch Claude.ai (Halt 2)
- [ ] Tag `v0.10.0` auf dem Merge, ZIP nachgemessen (`check-portable.ps1`, Delta zu v0.9.2 plausibel)
- [ ] Erster Frame gegen v0.9.2 aus den Downloads (`tools/measure-first-frame.ps1`, T13.9-Zahl bestätigt)
- [ ] Auto-Update v0.9.2 → v0.10.0 auf `cargotest` (Martin)
- [ ] Screenshots P3 und P4 neu (Martin), Wiki live
- [ ] Archivierung Backlog V (Stufe 1) und Release (Nachlauf) nach `backlog-v.md`

---

## Release v0.10.1 (Bugfixes B23, B24, B23b, Branch `release/v0.10.1`)

B23, B24 und B23b (D140) stehen im [Archiv](docs/tasks-archive/release-v0.10.1.md); hier bleibt der Release bis zu
seinem Abschluss. Nächste freie D-Nummer: **D141**.

### [ ] Release v0.10.1

Muster [Release v0.10.0](#release-v0100-abschluss-backlog-v-branch-releasev0100), Branch `release/v0.10.1` ab `e5119d0`
(Startprompt Martin, 10.12.2026): Textabgleich → Release-Notes mit Freigabe durch Claude.ai → Tag → ZIP nachmessen →
Auto-Update prüfen → Wiki-Push → Archivierung. Inhalt laut `git log v0.10.0..main`; T13.10 ist nicht im Release.

**Befund vor dem Plan (10.12.2026):**
- `main` = `origin/main` = `e5119d0`, CI grün (Run 48535543248), keine offenen PRs.
- `git log --no-merges v0.10.0..main`: 10 Commits, B23 (4), B24 (1), B23b (2), dazu drei TASKS-Commits. Kein
  Schema-Bump (routes.json 3, plan.json 11, settings.json unverändert, B23).
- Pin `ships-2026.11.2`; `ships-2026.12.1` gibt es nicht, Latest im Shipdata-Repo weiter `ships-2026.12`.
- Wiki `master` = `origin/master` = `25c75cf` (v0.10.0 live); Branch `v0.10.1` (`43f36b1`) mit B24- und B23-Sätzen in
  `Plan-tab`.
- Abschnitt Release v0.10.0 ohne Befund zu Stufe 3 (Tag, ZIP, erster Frame, Auto-Update), daher nicht geschlossen.

**Präzisierungen in der Planphase, ratifiziert durch Freigabe (10.12.2026, „Freigabe Release v0.10.1 mit E1 und E3 wie
empfohlen“):** Stufen wie v0.10.0: (1) Textabgleich, Rückweg-Messung, D113-Addendum, Archiv → Halt 1, (2) Notes mit
lokalem Pack → Halt 2 (Claude.ai), (3) Draft-PR nur für CI, Merge `--no-ff` lokal, Martin pusht und taggt,
Release-Prüfung, erster Frame gegen v0.10.0, Gate Auto-Update v0.10.0 → v0.10.1 auf `cargotest` → Halt 3, (4) Wiki
`master` ← `v0.10.1` nach dem Tag, Nachlauf.
- **E1 Kein Pin-Bump**, Pin bleibt `ships-2026.11.2`; zweites D113-Addendum mit hartem Auslöser: die Shipdata-Session
  `ships-2026.12.1` (Hyun, Rayari/Shubin-Positionen mit Mond, Hub-Pools Tin 56.000 / Tungsten 50.250) kommt vor dem
  nächsten App-Release, unabhängig von Sciirofs Antwort; Schlüssel des Duplikats: stabile Id, wenn vorhanden, sonst
  `modelKey` + normalisierter Name. „Als Nächstes“ entsprechend.
- **E2 Stufe 3 von v0.10.0:** hat Martin Auto-Update v0.9.2 → v0.10.0 auf `cargotest` und die ZIP-Prüfung gemacht,
  trägt CC die Ergebnisse ein; sonst ZIP-Check und erster Frame von v0.10.0 am Download in Stufe 1 und das
  Auto-Update-Gate beschriftet als „ersetzt durch v0.10.0 → v0.10.1“ (v0.9.2-Nutzer landen ab jetzt bei v0.10.1, über
  eine Version = volles Paket). Danach Abschnitt v0.10.0 schließen und archivieren; die Lehre „Release ist zu, wenn
  Stufe 3 und Wiki-Push im Abschnitt stehen“ bleibt.
- **E3 Leertext Planetary unverändert** („No planetary loops yet – scan offers at a surface location …“).
- Rückweg v0.10.1 → v0.10.0 am Download messen (routes.json mit vollen Rohnamen); Notes mit Fixed (B23, B23b, B24) und
  der Zahl 138/148, Known issues mit den none-Gruppen, Delta gemessen.

**Befund Stufe 1 (CC, 10.12.2026):**
- **E2, Teil CC:** ZIP-Check, Tarball-Check und erster Frame von v0.10.0 am Download nachgeholt, Tabelle im Abschnitt
  v0.10.0 (alles bestanden; erster Frame v0.10.0 698 ms gegen v0.9.2 744 ms). Offen: Antwort Martin zum Auto-Update.
- **Rückweg auf v0.10.0, am Download gemessen** (`SC-CargoPlan-v0.10.0-win-x64.zip`, SHA256 = `.sha256`). Eingabe:
  Kopie von Martins routes.json (95 533 B, 148 Beobachtungen, laufende Route, 1 Lauf), zuletzt geschrieben 10.12.2026
  11:55 vom B23b-Build (= Code von `main`), also mit vollen Rohnamen und E1-Heilung.

  | Fall | v0.10.0 | v0.10.1 (`main`, Release) |
  |---|---|---|
  | Start auf einer Kopie des Datenordners (ohne `holo`) | keine Notice; `148 observations: 100 matched, 0 ambiguous, 48 none`; Stationsleiste `Port Tressler (2/2)` | `148 observations: 138 matched, 0 ambiguous, 10 none`; drei Zeilen `resolved … (distance 1)` |
  | Speichern (Harness gegen die ausgelieferte `CargoPlan.Core.dll`: `RoutesFile.Read` → `Named(positions)` → `RoutesFile.Write`, wie `RoutesBook.Save`) | 148 → 148, Route und Lauf bleiben; Datei **byte-gleich** (SHA256 `CC9C844B…`) | dieselbe Datei wieder gelesen und geschrieben: byte-gleich |

  Folgerung: der Rückweg verliert nichts; v0.10.0 ordnet weniger Scans zu (altes Matching). Ein Satz in Wiki
  (Installation, Troubleshooting), README und Notes; kein Handweg nötig.
- Wiki-Branch `v0.10.1` (`08f9818`, lokal): `_Footer` 0.10.1; `Home` (Fixed in v0.10.1); `Installation-and-first-start`
  (Rückweg-Zeile, Abschnitt „Coming from v0.10.0“, Planetary-Satz in „Coming from v0.9.2“ nachgezogen);
  `Troubleshooting` (Block v0.10.1: Scan ohne Vertrag mit den vier Fällen, Rückweg; im Block v0.10.0 der Punkt
  „No planetary or local loops“ → „No local loops“, Planetary ab dem Hub). `⌂` im Code belegt (`RoutesViewModel.HubMark`),
  Leertexte wörtlich aus `RoutesViewModel`. Link-Check gegen den Branch: 279 Links (Wiki intern mit `media/`, README,
  Nexus `description.bbcode`, `checklist.md`, `summary.txt`, Notes v0.10.0 ins Wiki), 0 kaputt; Gegenprobe 2 von 2
  gemeldet (kaputter Anker, fehlende Seite).
- README: Plan-Zeile (Planetary ab dem Hub), Known-issue-Block „new in v0.10.1“ (Scans ohne Vertrag, Rückweg), Block
  v0.10.0 Planetary-Zeile korrigiert. Nexus: dieselben Zeilen, Versionsbeispiel 0.10.1 (auch `checklist.md`); dazu
  **Fehler aus v0.10.0 behoben:** zwei Known-issue-Einträge waren zu einem verklebt („… drops finished shuttle rounds.
  once you scanned an offer of it, v0.9.1 …“), jetzt wieder zwei.
- D113-Addendum Release v0.10.1 (E1) in `docs/decisions.md`.
- Archiv (K11): B23, B24, B23b nach `docs/tasks-archive/release-v0.10.1.md`, zeichengleich gegen `e5119d0` geprüft
  (165 Zeilen); Index-Zeile.

**Halt 1 abgenommen (Claude.ai, 10.12.2026):** v0.10.0 Stufe 3 am Download nachgeholt und belegt, Rückweg
v0.10.1 → v0.10.0 gemessen, Texte und Link-Check, D113-Addendum, Archiv. Notes-Satz „in a test with 148 real scans,
138 now match (88 before)“ freigegeben. E2 beantwortet Martin; ohne Antwort gilt „ersetzt durch v0.10.0 → v0.10.1“,
Auto-Update-Gate bei Halt 3 auf `cargotest`.

**Befund Stufe 2 (CC, 10.12.2026):**
- Lokaler Pack auf `release/v0.10.1` (`9fb35a0`, `publish.ps1 -Version 0.10.1 -DeltaBase github`): `Delta 0.10.0 ->
  0.10.1`, 16 Dateien gepatcht, 380 gleich, 0 neu; Delta 1 098 350 B (**1,10 MB**, v0.10.0: 1,20 MB); Layout-Check
  passed (394 Dateien in `current\`, 110 Schiffsdateien `ships-2026.11.2`, 5 PDBs, Version 0.10.1); Tarball-Check
  passed (328 Dateien, 66 737 690 B, +18 348 B). ZIP 104 894 363 B (100,04 MiB) gegen v0.10.0 104 874 450 B:
  **+19 913 B**. Publish-Ordner 394 Dateien, 229,5 MiB.
- Notes `docs/release-notes/v0.10.1.md`, Aufbau v0.10.0: Headline (mit dem freigegebenen 138/148-Satz) · Updating
  (≈ 1,1 MB; ab v0.9.2 volles Paket mit Verweis auf v0.10.0) · Fixed (Planetary ab dem Hub B23, Scans an der Oberfläche
  B23/B23b mit 138/148, Zeilenklick B24) · Files (nichts Neues, Schemas gleich) · Size (Pin `ships-2026.11.2`, E1) ·
  Known issues (neu: Scan ohne Vertrag mit den vier Fällen, Local nur aus Scans und Planetary-Leertext nach E3, Rückweg
  v0.10.0 nach der Messung; die gültigen aus v0.10.0 übernommen, „in v0.10.0“ → „in v0.10.1“) · Fuß unverändert.
  Link-Check: 7 externe URLs 200, Wiki-Anker gegen den Branch `v0.10.1` 0 kaputt (277 Links mit README und Nexus).
- **Korrektur am Wiki (B23-Text):** `⌂` steht im Tooltip der Zelle vor dem Vertrag, nicht an der Zelle
  (`RoutesViewModel.HubLines`/`TemplateLines`); `Plan-tab` und `Installation` nachgezogen (`38a142f`), Notes so.
- CLAUDE.md (Distribution): v0.10.1 100,0 MiB (+20 KB), Delta von v0.10.0 1,10 MB, Stand v0.10.1.
- „Als Nächstes“ (3) mit dem Stand Sciirof (Martin, 10.12.2026).

**Halt 2 (Claude.ai, 10.12.2026): Notes freigegeben mit drei Auflagen, eingearbeitet:**
- **K1** Hyun-Zeile: der Satz „A GAMA Hyūn you picked in … is no problem in v0.9.2 with the same data.“ wieder drin (für
  v0.10.1).
- **P1** „The line goes with the next data release“ → **„The line goes once the data have the Hyun once“** (Entscheidung
  Martin, 10.12.2026), in Notes, Wiki `Troubleshooting` und Nexus; die Shipdata-Session bleibt ohne Zusatzauflage.
- **P2 (A8, Beleg):** die Bereinigung ist `Observation.Joined` (ein Name geht, dessen Wörter die ersten Wörter eines
  anderen Namens derselben Seite desselben Eintrags sind); sie läuft in `With` (neuer Scan), `Folded` (beim Lesen,
  `RoutesFile.Read`) und `Named` (vor dem Speichern). Tests `ObservationsTests.A_torn_start_of_a_name_goes_once_a_scan_names_the_whole_place`,
  `…A_torn_start_alone_stays_and_names_that_share_first_words_stay_both`,
  `…Folding_heals_a_file_that_holds_a_torn_start_beside_the_whole_name`. Log von Martins Start (10.12.2026 11:16):
  `covalex junior small 65250: places outside the template's pools: microTech`; der Eintrag hält neben `microTech` nur
  Greycat, zweimal Rayari und Sakura Sun – kein Name beginnt mit „microTech“, also bleibt er (Known issue stimmt).
  **Befund am eigenen Text:** „cut off at its start“ war falsch herum (gelesen ist der *Anfang*, abgeschnitten das
  *Ende*; `PlaceMatch.MinPrefixLength` = 5, „NB Int“). Notes (Fixed, Files, Known issues), Wiki `Installation` und
  `Troubleshooting` sagen jetzt „read only by its first words“; der Files-Satz beschreibt genau die Regel.
- **P3 (A4, Beleg):** „freight elevator at Port Tressler above microTech“ steht **15-mal** in Martins scans.log (Scan an
  S4DC05, B23) – Zitat bleibt. Der Hub-Fall: Junior Direct Medium 56.000 Tin, Pickup laut Karte `Port Tressler`, Log
  `places outside the template's pools: Port Tressler`. Dass das Terminal *am Hub* anbietet, belegt das Log nicht, nur
  den Pickup → Wortlaut „a contract whose card picks up at the hub (Port Tressler) while the game data name only surface
  places for its pickup“ in Notes, Wiki, README, Nexus.
- **E1** Headline „(148 real scans: 138 match, 88 before)“.
- **Timing-Frage (Loops kalt 2 762 ms):** die 2 762 ms sind Martins Start-Log, keine LoopsTimingTests-Zahl. Gemessen mit
  Martins routes.json (Backlog-Zeile, 10.12.2026): kalt 3 591 gegen 2 498 ms vor B23 = **1,44×**, Median warm 1,85×;
  LoopsTimingTests gegen den Pin (B23-Archiv): kalt höchstens **1,62×**. K21a-Budget kalt ≤ 2× → **kein Task**,
  Backlog-Zeile mit Auslöser steht. Dazu der Start-Test der Stufe 1 (Kopie von Martins Daten, je ein Lauf): Loops
  v0.10.0 1 081 ms (85 Kandidaten), v0.10.1 1 349 ms (168 Kandidaten), 1,25×.
- Link-Check nach den Auflagen: 277 Links, 0 kaputt.

**Stufe 3 (CC, 10.12.2026):** Draft-PR #42 nur für CI (Run 48548653922 success, alle drei Jobs auf `f4d29d4`); DoD im
sauberen Worktree `..\sc-cargoplan-rel0101` auf `f4d29d4`: Build `0 Warnung(en)`, `dotnet format --verify-no-changes`
Exit 0, Tests 6010/6010 (Import 472, Ocr 34, App 2758, Core 2746). Merge `--no-ff` nach `main` (`e82c46d`, Baum =
`f4d29d4`), Pack auf dem Merge grün (Delta 1 097 978 B, ZIP 104 894 343 B). Martin hat `main` gepusht und `v0.10.1`
getaggt; PR #42 damit merged.

**Release-Prüfung (CC, 10.12.2026)**, alle Assets frisch in einen leeren Ordner geladen:

| Prüfung | Soll | Ist |
|---|---|---|
| CI auf `main` (Merge-Push) | grün | Run 48550651996 success |
| Workflow „Release“ | grün | Run 48550692542 success auf `e82c46d` |
| Tag | auf dem Merge | `v0.10.1` annotiert („v0.10.1 - planetary contracts from the hub, surface scans that count“), zeigt auf `e82c46d` = `origin/main` |
| Release | Latest, kein Pre-Release, kein Draft | `isPrerelease false`, `isDraft false`, `releases/latest` = `v0.10.1`, 12:59:39 UTC |
| Body | = `docs/release-notes/v0.10.1.md` | zeichengleich nach CRLF→LF bis auf eine Leerzeile am Ende (wie v0.10.0) |
| Assets | 7 | ZIP 104 894 382, `.sha256` 99, Full 104 938 393, Delta 1 090 477, Feed 741, Tarball 66 737 952, `.sha256` 108 |
| SHA256 ZIP / Tarball | = `.sha256` | beide gleich |
| `releases.win.json` | 0.10.1 voll + Delta, SHA1/SHA256/Size = Asset | alle gleich; dazu `Full 0.10.0` 104 918 461 = Asset von v0.10.0 |
| `check-portable.ps1` gegen den Download | passed | `passed (394 files in current\, 110 ship files of ships-2026.11.2, 5 PDBs, version 0.10.1)` (PublishDir = Pack von `e82c46d`) |
| `check-cli-tarball.ps1` gegen den Download | passed | `passed (328 files in SC-CargoPlan-Cli/, 110 ship files of ships-2026.11.2, CargoPlan.Cli executable, version 0.10.1)` |
| ZIP-Wurzel | `SC-CargoPlan.exe`, `Update.exe`, `.portable`, `current\` | genau diese |
| Runtime (B7) | = v0.10.0 | `coreclr.dll` 10.0.1526.53008 |
| Cli-Version | `0.10.1+e82c46d…` | `0.10.1+e82c46d67a426eebf5a248cdfa51e5c48b114b73`; `ships --version` mit leerem Datenordner `ships-2026.11.2 (baseline)` |
| OpenVR im ZIP | byte-gleich | `openvr_api.dll` SHA256 `BAB8AC6E…` = v0.9.2 |
| Erster Frame gegen v0.10.0 | unverändert, keiner über 1 s | abwechselnd, je leerer `--data-dir`, aus den Downloads, 5 Paare: v0.10.0 688/666/700/676/670 → **676 ms**, v0.10.1 968/669/683/675/683 → **683 ms** (+7 ms, Rauschen; 968 = Kaltstart der frisch entpackten Exe) |
| Größe | ≈ v0.10.0, Delta ≈ 1,1 MB | ZIP +19 932 B gegen v0.10.0; Delta 1,09 MB (Notes „about 1.1 MB“, „about 100 MB“ stimmen) |
| Wiki | live nach Push | `master` `5b7a2d7` lokal (`--no-ff` aus `v0.10.1`, Baum = `v0.10.1`, 6 Commits, 5 Dateien: `Home`, `Installation-and-first-start`, `Plan-tab`, `Troubleshooting`, `_Footer`), Link-Check 277 Links (Wiki, README, Nexus, Notes v0.10.1), 0 kaputt; Push Martin |

**Offen für Halt 3 (Martin):** Gate Auto-Update v0.10.0 → v0.10.1 auf `cargotest` (ersetzt zugleich das v0.9.2 → v0.10.0-Gate,
E2); Push von `main` (dieser Eintrag) und Wiki-`master` `5b7a2d7`.

**Vollständigkeit `git log --no-merges v0.10.0..main` (10 Commits) → Abschnitt der Notes:**

| Commits | Inhalt | In den Notes |
|---|---|---|
| `3da9d1c`, `0569092`, `7f9cc76`, `4b2d272` | B23: Orte über Zeilen, Orte wie gelesen, Hub für Planetary (D140) | Fixed: hub, scans; Files; Known issues |
| `1fa2bd2` | B24: Zeilenklick zeigt die Verträge der Zeile | Fixed: a click on a loop row |
| `051de29`, `dd37f1e` | B23b: Orte über den Körper sind eigene Stopps | Fixed: scans (two outposts on one moon) |
| `028ecf4`, `c978151`, `e5119d0` | TASKS: Merge, Wiki-Stufe v0.10.0, Abnahme B23b | nein |

**Akzeptanz:**
- [ ] Textabgleich README, Nexus, Wiki (Footer, Home, Installation, Troubleshooting, Plan tab), Rückweg auf v0.10.0
  gemessen, Link-Check
- [ ] Release-Notes freigegeben durch Claude.ai (Halt 2)
- [ ] Tag `v0.10.1` auf dem Merge, ZIP nachgemessen (`check-portable.ps1`, Delta zu v0.10.0 plausibel)
- [ ] Erster Frame gegen v0.10.0 aus den Downloads (`tools/measure-first-frame.ps1`)
- [ ] Auto-Update v0.10.0 → v0.10.1 auf `cargotest` (Martin)
- [ ] Wiki live (`master` ← `v0.10.1`)
- [ ] Abschnitt v0.10.0 geschlossen und nach `backlog-v.md` archiviert (E2); Release v0.10.1 (Nachlauf) nach
  `release-v0.10.1.md`

---

## Als Nächstes

Reihenfolge (Freigabe Release v0.10.1, 10.12.2026):
1. **Release v0.10.1** (oben).
2. **T13.10** routes.json beim Start schneller lesen (unten).
3. **Shipdata-Session `ships-2026.12.1`** im Repo [`sc-cargoplan-shipdata`](https://github.com/MRiediger/sc-cargoplan-shipdata):
   Hyun-Duplikat (stabile Id, wenn vorhanden, sonst `modelKey` + normalisierter Name), Rayari- und Shubin-Positionen mit
   Mond, Port Tressler in den Pools von Junior Direct Medium 56.000 Tin und Rookie Direct XS 50.250 Tungsten.
   **Harter Auslöser (D113-Addendum Release v0.10.1):** vor dem nächsten App-Release, unabhängig von Sciirofs Antwort;
   ohne sie kein App-Release. Danach Pin-Bump und die Troubleshooting-Zeile „GAMA Hyun“ im Wiki raus (H3 v0.9.1).
   **Stand Sciirof (10.12.2026, Martin):** vermutet das Hyūn-Duplikat in seinem Datensatz, Bereinigung nach seiner
   Genesung; stabile Id weiter offen. Umfang unverändert: Umbenennung erkennen und stoppen (Auflage H2 v0.9.1),
   Rayari/Shubin-Orte mit Mond, Hub-Pools-Befund; Schlüssel bis zur stabilen Id `modelKey` + normalisierter Name.
   Bereinigt Motherlode die Quelle, liefert der nächste Monatslauf nur noch eine Hyūn-Datei; B21 K1 (keine stillen
   Id-Umschreibungen) deckt den Übergang.
4. **`surface[]` einlesen und `InPools` über den Parent prüfen** (aus SD-D/SD16 im Shipdata-Repo, 12.12.2026; Format:
   Addendum SD-D in `docs/hauling-data-format.md`). Ab `ships-2026.12.1` stehen alle übrigen Outposts in `surface[]`
   (Parent Mond oder Planet). Erst dann passen Rayari-/Shubin-Karten ohne Mond zu ihrem Pool („Clio“). Nicht bauen,
   bis der Task eingeplant ist (A4).

---

## T13.10 – routes.json beim Start schneller lesen (nach Release v0.10.1)

### [ ] T13.10 Lesezeit von routes.json messen und senken

**Warum:** Auslöser der T13.9-Backlog-Zeile eingetreten. Martins Start am 10.12.2026 (11:16): routes.json lesen
**81 ms** vor dem ersten Frame (T13.9: 17–20 ms für 56 KB / 91 Beobachtungen), jetzt 148 Beobachtungen, 95 KB, volle
Rohnamen. Gemessen (CC, 10.12.2026, Release, `RoutesFile.Read` auf einer Kopie der Datei, je frischer Prozess, 5
Runden): vor B23 (`7cb8b77`) 86–121 ms, `main` nach B23b (`a766258`) 59–122 ms – also nicht von B23 verursacht,
sondern mit der Datei gewachsen. Kein Blocker für v0.10.1, nicht in den Notes.

**Vorgehen:** messen, nicht raten. Zuerst die Stufen von `RoutesFile.Read` einzeln (JSON-Deserialisierung,
`ToObservations`, Schlüsselauflösung, `Observations.Folded`/`Joined`) kalt und warm, mit Martins Datei als lokaler
Eingabe (CIG-Material, nie ins Repo; Fixture nur reduziert wie `B23Surface`). Dann gezielt die größte Stufe.

**Akzeptanz:**
- [ ] Messung je Stufe (kalt, Median warm) vor dem Code, Tabelle hier
- [ ] routes.json lesen mit Martins Datei unter 50 ms (Log `read N ms`), oder begründete neue Grenze
- [ ] Tests zuerst rot, wo Logik sich ändert; Rundweg schreiben → lesen → schreiben unverändert (Lehre B18)
- [ ] Erster Frame mit Spielerdaten nicht schlechter (`tools/measure-first-frame.ps1 -DataTemplate`)

---

## Backlog (nur bei Bedarf)

Kein Plan, sondern Reaktion: wird erst zum Task, wenn der Anlass eintritt.

- Schlüssel-Kollision (B23b, 10.12.2026): zwei Templates mit gleichem Rang/Größe/Reward/Ware und verschiedenen Pools –
  die Beobachtung vereinigt die Orte beider Angebote (Rookie Small 48,500 Stims, Rookie Direct Small 37,250 Agricultural
  Supplies). Lösung im Entwurf: Ortsmengen je Scan als Instanzen in der Beobachtung führen und je Instanz matchen
  (routes.json additiv). **Auslöser:** zweiter Fall dieser Art im Log oder Nutzer-Report.
- Shipdata-Session (B23, B23b): Rayari- und Shubin-Orte mit Mond in positions.json (die Collect-Zeilen nennen keinen
  Mond); die Pools von Tin 56.000 und Tungsten 50.250 kennen Port Tressler nicht, obwohl das Spiel sie von dort
  anbietet. → **eingeplant** in „Als Nächstes“ (3), harter Auslöser vor dem nächsten App-Release (D113-Addendum
  Release v0.10.1).
- Altes Bruchstück „microTech“ in Junior Small 65.250 (B23b): bleibt. **Auslöser** für ein Aufräumen beim
  Zusammenführen: ein weiterer Fall.

- K19c.3 Ports am Cluster-Rand (Backlog V, optional): im aufgeklappten Cluster enden Außenkanten gebündelt am Cluster-Rand
  mit Beschriftung „→ ArcCorp · 12“, Panel wie in K19c.2. **Auslöser:** Martin will ihn nach dem Spielen mit K19c.2
  (vorher Rückfrage, kein Plan). Archiv: [backlog-v.md](docs/tasks-archive/backlog-v.md).
- K19c.4 Plan auf Cluster (Backlog V, bedingt): Route, Entwurf und Nummern-Pillen auf Cluster abbilden (K19c.2 klappt bei
  Fokus, Route oder Entwurf auf, Regel P3). B22 (09.12.2026) hat die Regel ausgelöst; Antwort in v0.10.0 nur Doku (E5 des
  Release). **Auslöser:** Nutzer will bei laufender Route die Fit-Übersicht.
- K19c.5 Pyro bündelt (Backlog V, bedingt): Pyro-Stationen mit Stern-Parent dem nächsten Planeten zuordnen, wie
  Oberflächen in `MapNodes.Nearest`; dann bündelt Pyro-Fit. **Auslöser:** erste Pyro-Session.

- Admin-Erkennung ausbauen (K18, D134): CargoPlan öffnet das Prozess-Handle von Star Citizen nur lesend
  (`PROCESS_QUERY_LIMITED_INFORMATION`, `TOKEN_QUERY`); dass EAC das duldet, ist eine Beobachtung (04.12.2026, Build
  13220821), keine Zusage. `ElevationCheck` hat einen Aufrufer (`HotkeyService`) und geht ohne Umbau heraus; die Doku
  (README, Wiki) bleibt. **Auslöser:** EAC-Report eines Nutzers.

- Doppelte Schiffsdatei im Loader (Release v0.9.1, E1): heute lädt er zwei Dateien desselben Schiffs unter
  verschiedenen IDs, die Schiffsliste zeigt es doppelt. **`modelKey` allein taugt nicht als Kriterium:** den teilen im
  Pin `ships-2026.11.2` legitime Varianten (4 × `anvl-carrack`, 3 × `argo-mole`, 2 × `anvl-valkyrie`,
  2 × `cnou-mustang-alpha`). Kriterium (Martin, Halt 1 v0.9.1): gleicher `modelKey` **und** gleicher normalisierter
  Name (Diakritika weg per NFD ohne Klasse Mn, Groß/Klein, Leerzeichen: „GAMA Hyūn“ = „GAMA Hyun“) → Duplikat; die neuere
  Datei (`source`-Zeitstempel) gewinnt, eine Notice nennt die verworfene. Führt die Shipdata-Session eine stabile Id
  ein, ist sie der Schlüssel und der Name nur Rückfall. Gegen: rettet nur Umbenennungen per Schreibweise, keine echte
  Namensänderung. **Auslöser eingetreten (03.12.2026):** `ships-2026.12`
  liefert `hyun.json` und `hy_n.json`. Nicht in v0.9.1; bis **17.12.2026** einplanen, damit die Zeile nicht liegen
  bleibt. Nach dem Datenfix der Shipdata-Session (`ships-2026.12.1`, Auflagen aus Halt 1 v0.9.1 H2) die
  Troubleshooting-Zeile „GAMA Hyun“ im Wiki entfernen (H3). **Stand Release v0.9.2 (E6):** die Shipdata-Session ist
  liegengeblieben (Latest weiterhin `ships-2026.12`). **Stand 09.12.2026 (Weg 2, Präzisierung in der Planphase,
  ratifiziert durch Freigabe):** B21 wartet nicht mehr auf die Shipdata-Session, sondern wird gegen `ships-2026.12`
  gebaut → Task B21 in Backlog V.

- routes.json-Lesen beim Start (T13.9, E1): 17–20 ms für 56 KB / 91 Beobachtungen ist hoch, vermutlich die
  Schlüsselauflösung der Beobachtungen; bleibt synchron vor dem ersten Frame (P2 T13.9), nicht in T13.9 angefasst.
  **Auslöser:** routes.json-Lesen > 50 ms im Log (`Routes: … read N ms`) oder > 300 Beobachtungen.
  **Auslöser eingetreten (10.12.2026, 81 ms bei 148 Beobachtungen)** → Task **T13.10** nach v0.10.1.

- Loops kalt mit echten Scans (B23, 10.12.2026): Martins Start 2 762 ms für 168 Kandidaten (80 beobachtet), parallel
  zum OCR-Warm-up. Gemessen (CC, Release, Martins routes.json mit 148 Beobachtungen, Hull B, Master, Port Tressler, je
  frischer Prozess, 5 Runden abwechselnd): vor B23 (`7cb8b77`) **kalt 2 498 ms**, Median warm 480 ms, 85 Kandidaten
  (40 beobachtet, 100 matched); `main` nach B23b (`a766258`) **kalt 3 591 ms (1,44×)**, Median warm 890 ms (1,85×), 168
  Kandidaten (80 beobachtet, 138 matched). Unter dem K21a-Budget (kalt ≤ 2× vorher), daher kein Task; je Kandidat
  schneller als vorher (doppelt so viele Zeilen durch den Planetary-Hub). D124s 200 ms gelten nur ohne Scans und waren
  schon vor B23 überschritten. Die Liste rechnet im Hintergrund, der erste Frame wartet nicht. **Auslöser:** kalt > 2×
  des vorigen Release in einer Release-Prüfung oder ein Nutzer-Report über eine langsame Loops-Liste.

- Erster Frame mit Spielerdaten über 1 s (T13.9, Serie B): Martins Datenordner 1 075 ms gegen 767 ms leer, nach T13.9
  ohne Hauling-Anteil; Ursache nicht untersucht (Kandidaten: heruntergeladener Datenstand mit 111 Schiffen, Plan mit
  Missionen, Holo-Cache, Look). **Auslöser:** Nutzer-Report über einen langsamen Start oder Median über 1,2 s mit
  Spielerdaten in einer Release-Prüfung; dann je Kandidat mit `tools/measure-first-frame.ps1 -DataTemplate` messen.

- → **T13.9** (Backlog V). Hauling-Daten und `routes.json` erst nach dem ersten Frame laden (T13.8, Halt 3): v0.8.0 zeigt den ersten Frame im
  Median 79 ms später als v0.7.0 (785 zu 706 ms, abwechselnd je 3 Starts aus den veröffentlichten ZIPs; Hauling allein
  39 ms), von Martin akzeptiert. Gegen: ohne Umbau wird jeder Start mit jeder Schicht ein Stück langsamer; mit Umbau
  muss der Plan-Reiter einen Ladezustand zeigen. **Auslöser:** Nutzer-Report über einen langsamen Start oder ein erster
  Frame über 1 s in einer Release-Prüfung.
  **Stand v0.9.0 (T14.6, Halt 3):** abwechselnd aus den Downloads, Median aus 8 Starts v0.8.0 769,5 ms, v0.9.0 785 ms
  (+16 ms); ein Start von v0.9.0 mit 1 655 ms (Serie 1), Serie 2 ohne Ausreißer (783 ms Median). Von Martin als
  Ausreißer akzeptiert, kein Task. Auslöser bleibt; ein zweiter Ausreißer über 1 s in einer Release-Prüfung zählt.
  **Auslöser eingetreten (Release v0.9.2, Halt 3, 05.12.2026):** v0.9.1 mit 1 432 ms beim ersten Start der Serie
  (Kaltstart), Median v0.9.1 724 ms, v0.9.2 714 ms ohne Lauf über 1 s; Martin: „Ausreißer zählt“. Reihenfolge in
  „Als Nächstes“. Vorschlag CC für den Plan des Tasks: zuerst Kalt- gegen Warmstart messen (beide Ausreißer waren der
  erste Start einer Serie).
- ~~VR-Textur als D3D11-Textur per `SetOverlayTexture` (Pfad c, D131)~~ → umgesetzt in T14.7a (WGC-Feed, D131-Addendum
  T14.7a), ausgeliefert mit v0.9.0.
- Owned Popups (Tooltip, Schiffsliste, Kontextmenü) je Popup-HWND aufnehmen (WGC wie das Overlay, `WgcSource`) und an
  ihrer Bildschirmposition einkomponieren (T14.2, E2; seit T14.7a ohne `PrintWindow`). Gegen: je Popup eine
  Capture-Session mehr, Lage und Z-Ordnung selbst nachbauen. **Auslöser:** VR-Nutzer vermissen Kisten-Tooltips oder die
  Schiffswahl am Aufzug.
- Vertrag im ganzen Mirror suchen (T14.2-Befund): in VR ist der Desktop-Mirror von SC gezoomt (≈ 2×), der feste
  Scanbereich (D99) hält den Vertrag nur bei Blick auf Reward und Vertragstext; Ansatz: das ganze Mirror-Fenster in
  halber Auflösung lesen (ähnlich viele Pixel wie der Ausschnitt am Monitor) und den Vertrag darin finden. Gegen: OCR
  auf dem ganzen Fenster, Zeit gegen die 1500-ms-Grenze (T10.1b), braucht ganze Mirror-Bilder als Testmaterial; ein
  Scan aus dem Compositor-Bild hilft nicht (Lage hängt ebenso an der Kopfhaltung). **Auslöser:** Scans ohne Reward trotz
  Blick auf den Vertrag, oder < 8/10 im Gate T14.5. → **Eingetreten (T14.5: 0 von 7 mit Reward, abgeschnittene
  Zielnamen)**; Entscheidung Martin: für v0.9.0 Known issue, bleibt hier bis zum nächsten Anlass.
- Re-Init beim Trennen (T14.7a, D131-Addendum) entfernen, sobald VRto3D Background-Apps wie CargoPlan nicht mehr zur
  App macht ([oneup03/VRto3DLib#4](https://github.com/oneup03/VRto3DLib/issues/4), Martin, 01.12.2026): dann entfallen
  Freeze-Abhilfe, „No profile“-Piepton und `auto_focus`-Recenter beim Connect. Gegen: ältere VRto3D-Versionen brauchen
  den Re-Init weiter. **Auslöser:** ein VRto3D-Release mit dem Fix; dann Gate „schließen ohne Freeze“ ohne Re-Init.
- ~~Reset-Knopf für den Abschnitt „Plan tab“ (D30: jeder Abschnitt hat „Reset to defaults“; fehlt seit T13.3, gefunden in
  K13, H1). **Auslöser:** nächster Task, der den Abschnitt anfasst.~~ → umgesetzt in K17.
- ~~VR-Feed: bei reiner Cursor-Bewegung nur den Cursor neu zeichnen statt `PrintWindow` (T14.2, K3)~~ → entfällt mit
  T14.7a: WGC nimmt den Cursor selbst auf, das 100-ms-Tor begrenzt die Frames, G1 über dem Spiel +0,3 pp.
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
- Entwurfs-Autosave, Undo im Editor, falls der Zwei-Minuten-Durchlauf daran scheitert (D19). Undo-Teil → K2; Editor-Position erledigt in K14 (`toolWindows.editor`).
- Backdrop-Blur hinter dem Fenster (Spike: DWM vs. AllowsTransparency) (D28). Auslöser: Hauler-Report „Legende trotz Halo unlesbar“.
- IBM-Palette (`648FFF 785EF0 DC267F FE6100 FFB000`) als vierte Stop-Palette, sobald eine IBM-eigene Quelle die Hex-Werte nennt; Orange liegt ΔE76 26 am Problemrot (unter der Schwelle 33,6), müsste also ohne Orange kommen (K4.2). Auslöser: Hauler fragt danach.
- `appearance.crates.customStopColors` (Hex-Liste, aktiv bei `stopPalette = custom`), falls ein Hauler mit seltener Farbfehlsicht keine der drei Paletten lesen kann. Gegen: ungeprüfte Farben (D29), und eine Liste im Look-Record bricht die Gleichheit, an der K4.3 „Custom“ erkennt (K4.2).
- Startordner der Look-Dialoge (Export/Import, K4.3): ohne `InitialDirectory` nimmt Windows den zuletzt benutzten Ordner der App, bei Martin `AppData\Roaming\VoiceAccess\UserPhrases\de-DE`. „Dokumente“ als Start beim ersten Export, falls Hauler ihre Datei nicht wiederfinden. Auslöser: Meldung.
- `MissionFrame` (weiß, D68) ist dieselbe Farbe wie Okabe-Weiß (ΔE 0), obwohl der Kommentar „white is in no stop colour“ sagt: ein ausgewählter Missionsrahmen um eine weiße Kiste trägt nichts. Befund aus K4.2, kein Task; Auslöser: Look-Gate oder Hauler-Meldung.
- Starbreaker (Fleetyards-Extractor, Rust) als Quelle für die Gitter von Frachtmodulen. Auslöser: zweites Schiff mit Frachtmodul.
- VR-Edit am Terminal (K15, Gate 2): Das Terminal wird mit F bedient, nicht mit F1, also schaltet dort nichts VR-Edit. Optionen: eine zweite Taste für denselben Schalter (`editVr2`, Numpad) oder eine Taste für beides ohne mobiGlas-Takt; dazu, wie man das Terminal verlässt (ESC, F, Weggehen).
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
  Sync-Tick; `PlanSaver`, `WindowBoundsSaver` (bis K14 `OverlayBoundsSaver`), `CursorStateMonitor`, `HotkeyService`, `SettingsSession` laufen in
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
- Board-Hub für local (D121): dort bleibt eine leere Pool-Seite leer. Auslöser: ein Scan zeigt, wo ein solches Board
  steht. (Planetary geschlossen mit K21a, D136; Local im Planer seit K21c, D138, nach derselben Regel ohne Hub.)
- Pyro local (Red Wind `RegionA` 2, `RegionC` 4 Templates, alle Trainee Direct Small ohne Reward; K21c-Befund, D138):
  heute auf keinem Board. Auslöser: erste Pyro-Session (Scans zeigen, an welcher Station die Region steht).
- Zwei Local-Varianten eines Schlüssels in einer Area (K21c-Befund, D122-Addendum K21c: Hurston Member Waste 108.500
  nach HDPC-Farnesway oder Lorville; microTech Junior Direct Agricultural Supplies 52.500 von oder nach S4LD13): beide
  gescannt = eine Beobachtung, als Ganzes passt keine, beide verlieren ihre Kanten. Auslöser: ein echtes routes.json
  zeigt einen dieser Schlüssel mit „places outside the template's pools“.
- Zähler-Überwachung „HAULING – STELLAR n“ (Phase 13, Design §1.4, §4.3 Schritt 8): ändert sich n, Hinweis zum
  Nachscannen; nur Komfort, keine Planer-Logik (Invariante 4; den Pool gibt es seit U3 nicht mehr). Auslöser:
  Nutzer-Report „Angebote veraltet“.
- CrossStanton-Verträge im Planer (Phase 13 plant Stellar, seit K21a auch Planetary; Design §5: Sichtbarkeitsregel
  offen, vermutlich Nähe zum Pickup). Auslöser: Sichtbarkeitsregel geklärt oder Nutzer-Report.
- Oberflächen-Ring (K21a, D136): Planetary nur als Direct und Pendel, kein Ring über mehrere Outposts eines Planeten.
  Auslöser: Nutzer will mehrere Outposts in einer Runde, oder Scans zeigen ab einem Ort drei und mehr Planetary-Ziele.
- Stationslandung messen wie die Oberfläche; Auslöser: nächster gemessener Ring in runs[].
- Stellar-Schlüssel zweier Local-Blöcke, an beiden Hubs gescannt (K21a-Befund, D122-Addendum): eine Beobachtung, als
  Ganzes außerhalb beider Pools, bleibt unzugeordnet wie vor K21a; die Teilung nach Area gilt nur für Planetary.
  Auslöser: ein echtes routes.json zeigt einen Local-Schlüssel mit „places outside the template's pools“.
- Planetary-Pendel ab Hub und Stellar-Pendel zum selben Ort sind zwei Zeilen (K21a, D136). Auslöser: Nutzer-Report.
- Loops-Rechenzeit mit vielen Planetary-Scans (K21a: Median 220 ms mit je Template einem synthetischen Scan, D124-Budget
  200 ms). Auslöser: gemessene Rechenzeit über 200 ms mit einem echten routes.json.
- Pyro-Fraktionsgate HH/CFP (Design §7.6): sieht ein Spieler nur eine Seite? Bis dahin Fraktion als Filter in den
  Settings (T13.3). Auslöser: empirischer Befund im Spiel.
- Karte, Place-Ebene (K21b, D139): Hurstons Ring ist ein Knäuel (936 Ortspaare), die Raste bei 8× liegt unter Spiellast
  bei 9–11 ms. Optionen: blasse Kanten je Look als eine Geometrie (andere Überlagerung der Linien) oder Ort-Ort-Kanten
  erst mit Zeiger oder Fokus. Auslöser: Gate K21b oder Nutzer-Report „Rad ruckelt“.
- Place-Labels im Ring (K21b): ohne Platz außen sucht ein Label innen und liegt über dem Knäuel. Auslöser: Gate K21b.
- Red-Wind-Regionen (`RegionA`–`RegionD`) auf dem Pyro-Board (T13.3, Design §5, §7.6): heute nur `Solar`, der Reiter sagt
  es. Auslöser: erster Pyro-Scan einer Region-Variante zeigt, welche Station welche Region hat.
