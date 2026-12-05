# Archiv: Backlog IV – v0.9.2 (K16, K17, K18, Release v0.9.2)

Wortgleich aus [`TASKS.md`](../../TASKS.md) verschoben am 05.12.2026 (Release v0.9.2, Stand `7bc7afe`); Index und offene Tasks stehen dort. Der Release-Abschnitt folgte mit dem Abschluss des Release, wortgleich am 05.12.2026.

## Backlog IV – v0.9.2 (04.12.2026)

Drei Sessions in dieser Reihenfolge (Startprompt Martin, 04.12.2026): **K16 → K17 → Release v0.9.2**; K18 kam aus dem
K17-Gate dazu (Martin, 05.12.2026), vor dem Release. Ein Task pro
Session, A7-Stopp ab drei Dateien, Merge `--no-ff` erst nach Abnahme. **Kein Schema-Bump:** der Platzhalter lebt in
`routes.json` (Schema 3), `seen` kommt additiv wie `custom` und `acceptAt` (D125-Addendum); settings.json bleibt
Schema 3 (D105-Muster). Deshalb v0.9.2 (Patch). Nächste freie D-Nummer: **D135** (D133 K17, D134 K18). Die
Abschluss-Session
archiviert den Abschnitt nach `docs/tasks-archive/backlog-iv.md` (K11).

Anlass (Martin, 04.12.2026): erster Umlauf des Port-Tressler-Rings mit dem Plan-Reiter, Hull B, ~2 h. (1) Die Kisten
kosten die Zeit, nicht die Route – das Ranking braucht eine Sicht pro Kiste; (2) am Terminal musste Martin ständig
zwischen Overlay und Vertragsliste vergleichen, welcher Rezept-Vertrag schon gefunden und welcher schon angenommen ist –
der Platzhalter muss das selbst zeigen.

Festlegungen (Präzisierungen, ratifiziert durch den Startprompt): Type-Wörter `ring | direct | system`, keine Filterung
danach; Offer-Scans füllen die Kisten im Holo **nur bei laufendem Plan nicht**, ohne Plan bleibt der Offer-Scan
unverändert; drei Platzhalter-Zustände open → seen → filled, `seen` überlebt den Neustart (routes.json); konfigurierbar
sind die Textfarben der Vertragszeilen in Stationsleiste und Plan-Sektion, die Warnfarbe von „accept at …“ bleibt die
Notice-Farbe; Plan-Block-Default (expanded/collapsed) konfigurierbar (Ausgestaltung P1 im Plan-Mode von K17); kein
Schema-Bump, Release als Patch v0.9.2 (Martins Wort „Schema hoch“ galt plan.json; der Platzhalter liegt in routes.json).

### [x] K16 Loops: Sort ~aUEC/crate und Type-Tag (F13, F14) (04.12.2026)

**Warum:** Beim Hull-B-Ring ist etwa die Hälfte der Umlaufzeit Traktor-Vorgänge. `LoopCandidate.Crates` steht in jeder
Zeile, aber kein Sort nutzt es; der Typ einer Zeile (Ring, Direct, LEO) steckt heute nur im Titeltext.
- `LoopSort.PerCrate` in Core; `Loops.Value`: `Reward / Crates` (Crates > 0, sonst null wie ohne Reward).
  Settings-Wort `"crate"` neben `hour | loop | landing`; Sort-Button viertes Element `Sort: aUEC/crate`.
- Zeilen-Zahlen: `325k/loop · ~672k/h · 162k/landing · 12.0k/crate`, `Plus` (Partial-Marker) auch hier.
- Type: `LoopRowView.Type` aus `LoopKind` (`LocalRing → ring`, `Direct → direct`, `SystemWide → system`), Tag am Anfang
  der Titelzeile mit gemeinsamer Breite, damit die Titel bündig bleiben. Kein Filter nach Type (A4).

**Tests (zuerst rot):** `Rank` mit `PerCrate` kippt die Reihenfolge gegenüber `PerLoop` an einem Paar; `Value` null bei
`Crates = 0`; Settings-Rundweg `loopsSort` für alle vier Wörter plus ein unbekanntes (fällt auf `hour`, Lehre B18);
Type-Wort je `LoopKind`.

**Akzeptanz:** Sort-Button zyklisch durch vier Werte, Neustart behält `crate`; Port-Tressler-Ring und ein
Direct-Einzellauf zeigen `/crate` plausibel (Direct höher); jede Zeile trägt ihren Type; Wiki „Plan tab“ nennt den
vierten Sort.

**Plan (04.12.2026, Branch `feat/k16-loops-crate-type` ab `fe14f09`, Freigabe mit zwei Anmerkungen):**

1. Befund A1 (offener Punkt 1): die Loops-Liste ist eine **Textzeile** – je Zeile ein `Button` mit drei gestapelten
   `TextBlock`s (`OverlayWindow.xaml`, Template `LoopRowView`), kein Spaltenraster. Type wird ein Tag am Anfang der
   Titelzeile; gemeinsame Breite per `SharedSizeGroup` statt festem `Width` (Extremwerte der Legendenschrift).
2. Core: `LoopSort.PerCrate`, `LoopCandidate.PerCrate` (wie `PerLanding`), `Loops.Value`.
3. App: `RoutesSettings.SortByCrate`, `Sort`, `Word`; Prüfung in `SettingsStore` („hour, loop, landing or crate“);
   `RoutesViewModel.Sorts`, `Row`, `Fine`, `TypeOf`, `LoopRowView.Type`; XAML-Template.
4. Doku: D124-Addendum K16, `docs/settings-format.md`, Wiki „Plan tab“ (lokaler Wiki-Branch `v0.9.2`, Push mit dem
   Release), CLAUDE.md.

Präzisierungen in der Planphase, ratifiziert durch Freigabe:
- **/crate-Format:** `Short` schneidet ab (12 046 → „12k“), pro Kiste liegen die Werte meist bei 5k–20k. Deshalb
  `Fine`: unter 1k wie `Short` ganzzahlig („850/crate“, nicht „0.9k“), 1k–100k eine Nachkommastelle abgeschnitten
  („12.0k“), ab 100k wie `Short`; /loop, /h, /landing bleiben. Test über alle drei Zweige.
- **`TypeOf(Custom)` = `"custom"`:** gleiche Haltung wie `Title(Custom)`, das für die eigene Route der Karte erreichbar
  ist; beide bilden `LoopKind` vollständig ab, kein Wurf an einer inneren Stelle (A6).
- **`Fine` neben `Short`** in `RoutesViewModel`, solange nur die Loops-Zeile es nutzt; braucht K17 die Zahl pro Kiste auch
  in Rezept oder Plan-Sektion, wandern beide zusammen an einen gemeinsamen Ort (A4).

**Stand (04.12.2026):** Rot: Core 7 Compile-Fehler (CS0117/CS1061 an `PerCrate`), App 5 (`Fine`, `TypeOf`, `Type`); mit
den Typen und leerem `Fine` 16 Asserts rot (8 Format-Fälle, Sort-Zyklus, Rundweg `crate`, Fehlerzeile, XAML, Zeilen-Zahlen
in vier Tests). Grün: `LoopsTests` 21/21, App-Klassen 248/248. Mutation je Randzweig von `Fine` (Martin, Planphase):
ohne den Zweig unter 1k rot bei 850 und 999, ohne den Zweig ab 100k rot bei 100 000 und 150 000. Die vier bestehenden
`Figures`-Erwartungen der Measured-Tests enden jetzt auf `· 12.0k/crate` (gleiche Loop, /crate hängt nicht an der Zeit).
Wiki „Plan tab“ auf dem lokalen Branch `v0.9.2` (`26ae006`): Sort-Tabelle, Zeilenbeschreibung mit Tag, ein Absatz zu
aUEC/crate. Voll-Lauf: Build 0 Warnungen, Tests Import 430/430, Ocr 34/34, Core 2545/2545, App 2620/2620.

**Bild-Gate bestanden (Martin, 04.12.2026):** Sort zyklisch durch vier Werte, Neustart behält `crate`; Port-Tressler-Ring
und Direct-Lauf mit plausiblem `/crate`; Tags bündig, jede Zeile trägt ihren Type; Wiki „Plan tab“ nennt den vierten
Sort (lokal, Push mit dem Release). Merge `--no-ff` nach `main`.

### [x] K17 Platzhalter-Zustände, Offer-Scan unter laufendem Plan, Plan-Block-Default (F15, F16, F17)

**Warum:** Am Terminal zeigt das Overlay nicht, welcher Rezept-Vertrag schon gesehen und welcher schon angenommen ist.
Befund (Code): bei laufendem Plan im Cargo-Reiter geht ein Offer-Scan als Schätzung in die Ladung (D102) und bekommt
nur den Notice-Anhang ` · plan: bulk` (`RouteNote.Open`); der Platzhalter ändert sich nicht. Soll: solange ein Plan
läuft, füllt nur ein Accepted-Scan die Ladung, ein Offer-Scan markiert den Platzhalter als „gesehen“.
- **Zustände (D133):** open (Start plan) → seen (Offer-Scan, dessen Match `Route.OpenFor` diesen offenen Platzhalter
  nennt) → filled (Accepted-Scan, `Route.Fill`, Wahrheit `plan.json`, D125). `Placeholder.Seen` → routes.json
  `"seen": true`, optional, nur geschrieben wenn wahr; nie automatisch zurückgenommen (Undo → wieder seen). Ein
  Offer ohne Match ändert die Route nicht. `PlaceholderRowView.Filled` wird `State` (open | seen | filled), jede
  Aufrufstelle ansehen.
- **Offer-Scan bei laufendem Plan (F16):** in `OverlayViewModel.ApplyScan` vor dem Einfügen: Route läuft und Scan ist
  Schätzung → nichts in die Ladung, `ActiveRouteViewModel.See(scanned)`; Notice `Offer seen: … – cargo unchanged` bzw.
  `Offer not in plan – cargo unchanged`; Beobachtung läuft weiter. Ohne Route alles wie heute. A13: alle Schreiber der
  Scan-Notice greppen, `RouteNote.Open` ablösen, nicht beide behalten.
- **Farben (F15):** Appearance-Block `plan` (`PlanAppearance(OpenForeground, SeenForeground, FilledForeground)`) in
  `Look` (D77), Defaults open `#99E6E6E6`, filled `#FFE6E6E6`, seen Vorschlag im Plan, Bild-Gate entscheidet; die
  0,45-Deckkraft der Back-Zeilen entfällt; Warnfarbe ` · accept at …` bleibt. Drei Farbwähler im Abschnitt „Plan tab“.
- **Plan-Block (F17):** `routes.planBlock` `auto` (heute, Default) | `open` | `closed` – P1, Martins Wort im Plan-Mode.

**Tests (zuerst rot):** `Route.See`; `Fill` auf seen; `State` über seen × filled; ApplyScan-Verzweigung mit und ohne
Route (Golden-Test gegen `main`); routes.json-Rundweg mit `seen` wahr/fehlend/mit `filledBy`; Settings-Rundweg
`planBlock` und `appearance.plan`; Look-Gleichheit.

**Akzeptanz (Gate am Aufzug, Martin, Hull B, Port Tressler):** Start plan → F3 aufs Offer → Zeile in Stationsleiste und
Plan-Sektion `seen`, Holo unverändert, Notice „cargo unchanged“ → annehmen, F3 Accepted → `filled`, Kisten → Undo →
`seen`, Kisten weg → F3 auf fremdes Offer → „not in plan“ → End plan → F3 aufs Offer wie v0.9.1. Plan-Block in jedem
Modus über Start plan → Abfahrt → Neustart. Farben mit hellstem und dunkelstem Overlay-Hintergrund.

Branch `feat/k17-placeholder-states` ab `main` nach dem K16-Merge.

**Plan (04.12.2026, Branch `feat/k17-placeholder-states` ab `12457c9`, Freigabe mit einer Auflage):**

1. Core: `Placeholder.SeenBy` + `PlaceholderDto.SeenBy`; `Route.See(route, match, key, keysInPlan)` → `(Route,
   SeeOutcome)`; `Route.Fill` bevorzugt den offenen Platzhalter mit `SeenBy == scan.Key`; `Route.IsSeen`.
2. App Scan: `ApplyScan` verzweigt nach dem Plan-Reiter-Zweig – Route läuft und Ansicht nicht Accepted → `See`, kein
   Schritt, keine Nummer; `ScanReportKind.PlanOffer`, `ViewUnclear`; `RouteNote.Open` umbenannt in `RouteNote.Seen`
   (A13: nicht beide); `OfferNote` und `Route.OpenFor` entfallen.
3. Zeilen: `PlaceholderState` (Open | Seen | Filled, filled gewinnt) statt `Filled` an allen vier Bauorten; die drei
   Templates färben per `DataTrigger` auf `State` mit `PlanOpenBrush`/`PlanSeenBrush`/`PlanFilledBrush`, ohne Opacity.
4. Farben: `PlanAppearance` in `AppearanceSettings.Plan` (nur geschrieben, wenn nicht Default), Prüfung, Theme-Schlüssel,
   Look-Datei; drei Farbzeilen im Abschnitt „Plan tab“.
5. Plan-Block: `routes.planBlockStart` (`PlanBlockMode`), `ActiveRouteViewModel.BlockMode`, ComboBox „Plan block“.
6. Reset „Plan tab“ (D30), Doku (D133, Addenda D125/D30, routes-format, settings-format, CLAUDE.md, Wiki).

Präzisierungen in der Planphase, ratifiziert durch Freigabe:
- **P1 – `routes.planBlockStart`** statt dreier Wörter in `planBlock`: `planBlock` speichert den *Zustand* (Abfahrt,
  Klick); als Modus gelesen würde ein gespeichertes `"closed"` nach dem Update zu „fest zu, ohne Falten“. Neues Feld
  `auto` (Default) | `open` | `closed`, nur geschrieben, wenn nicht `auto` (v0.9.1 lehnt einen unbekannten Schlüssel in
  `routes` ab, Muster `showPlanTab`); `"auto"` von Hand gelesen = Default ohne Zeile, unbekanntes Wort → `auto` mit Zeile.
  Der Modus wirkt sofort (D30): `open`/`closed` setzen den Block, `auto` lässt ihn.
- **`seenBy` statt `seen: true`:** Offer und Accepted haben denselben Inhaltsschlüssel (D101); `seenBy` hält ihn, damit
  das Accepted den Platzhalter findet, den sein Offer markiert hat.
- **Auflage aus der Freigabe – der letzte Scan gewinnt:** sind alle offenen Platzhalter eines Templates schon von einem
  anderen Offer markiert, überschreibt ein weiteres Offer das `SeenBy` des ersten; Notice wie beim ersten. Gegen: der
  erste Scan verliert seine Markierung – zwei Markierungen für einen Platzhalter hätten keine Darstellung.
- **Reset-Knopf „Plan tab“** (Backlog-Auslöser eingetreten): Rang, Fraktion, Zeiten, gemessene Zeiten, Kartenlegende,
  Blockstart und die drei Farben, nicht „Show the Plan tab“; ein Schreiben, dann `Resetting` → `SettingsViewModel.ResetPlan`.
- **`appearance.plan` nur geschrieben, wenn nicht Default** (settings.json und Look-Datei), fehlend = Defaults, auch in
  der Look-Datei (abweichend von „fehlender Abschnitt behält den aktuellen Wert“): v0.9.1 liest Dateien mit
  Standardfarben weiter, die Preset-Dateien bleiben byte-gleich zum Export.
- **Ansicht „Unknown“** unter laufendem Plan: nicht in die Ladung, `View unclear (offer or accepted?) – cargo unchanged
  while a plan runs`, keine Markierung.
- **Seen-Farbe `#FFD0F8C0`** (blasses Lindgrün) statt Mint `#8CF0A8` aus dem Plan: Mint fiel im ΔE-Test durch
  (Protanopie 15,4 zu Tol Muteds Sand `#DDCC77`), der Ersatz Periwinkle `#A0A0FF` ebenfalls (Deuteranopie 11,3 zu
  Okabe-Itos Himmelblau). Gittersuche über helle Farben (L* ≥ 65): nur blasse Gelbgrün-/Cremetöne halten ΔE ≥ 20 zu jeder
  Stoppfarbe, zur Notice, zu open und filled in allen drei Sehweisen; `#D0F8C0` ist der grünste davon (Minimum 22,6 zu
  filled bei Deuteranopie, normal 30,1 zu Sand). Gegen: nah an Weiß – das Bild-Gate entscheidet endgültig.

**Stand (04.12.2026):** Rot: Core vor dem Code (`See`, `SeenBy`, Auflage A/B je Fall rot gesehen); App 9 Compile-Fehler
CS0246/CS0103 an `PlanBlockMode`, dahinter die übrigen neuen Typen und Member. Grün: App-Klassen 569/569. Mutationen:
ohne K17-Zweig in `ApplyScan` 7 RouteScanTests rot; Falten bei Abfahrt auch mit festem Modus 2 RouteBarTests rot;
`appearance.plan` auch als Default geschrieben 34 Settings-/Look-Tests rot (u. a. Preset-Dateien ≠ Export); `Fill` ohne
`SeenBy`-Vorzug fangen die Core-Tests (Auflage B). Doku: D133, Addenda D125 und D30, `routes-format.md` (`seenBy`),
`settings-format.md` (`appearance.plan`, `routes.planBlockStart`, Downgrade), CLAUDE.md; Wiki „Plan tab“ (Ablauf am
Terminal) und „Preferences“ auf dem lokalen Branch `v0.9.2`. Voll-Lauf: format sauber, Build 0 Warnungen, Tests Import
430/430, Ocr 34/34, Core 2552/2552, App 2649/2649.

**Gate bestanden** (Martin, 05.12.2026): Offer → seen, Accepted → filled, alle Einstellungen. Befund im Gate: Accepted-F3
kam über dem Spiel nicht an. Ursache keine K17-Logik, sondern **Rechtestufe**: die Start-Batch startet den RSI Launcher
per RunAs erhöht, der Launcher vererbt das an Star Citizen, der Testbuild lief normal; UIPI verbirgt dann die Tasten vor
`GetAsyncKeyState` (D97), F3 ging nur mit CargoPlan vorne. Beide normal gestartet: alles grün. README („Known issues“)
und Wiki („Troubleshooting“, „Overlay basics“, „Scanning contracts“, Branch `v0.9.2`) nennen jetzt Symptom und
Launcher.

Nachfolger geänderter Tests (Lehre T8.6):

| Vorher | Nachher |
|---|---|
| `RouteScanTests.An_offer_of_an_open_placeholders_template_says_so_and_fills_nothing(false, …)` | `An_offer_under_a_running_plan_marks_its_placeholder_seen_and_leaves_the_cargo` |
| `RouteScanTests.An_offer_of_an_open_placeholders_template_says_so_and_fills_nothing(true, …)` | `An_offer_in_the_Plan_tab_keeps_its_notice_and_marks_its_placeholder_seen_too` |
| `ScanNoticesTests` Fall `(Added, "offer", "Scanned #3 · plan: bulk")` | `An_offer_under_a_running_plan_says_what_it_did_to_the_plan` (Offer kommt unter Plan nicht mehr als `Added`) |
| `RouteTests.Without_a_match_the_contract_is_an_extra_and_an_offer_is_told_its_open_placeholder` | `Without_a_match_the_contract_is_an_extra` + die sechs `See`-Tests (`OpenFor` entfällt) |
| `LookFileTests.Missing_keys_and_sections_leave_the_current_look…` | dieselbe, `plan` fehlend = Defaults |
| `PlaceholderRowView.Filled` in `RouteScanTests`, `RouteBarTests` | `State` mit `PlaceholderState` |

### [x] K18 CargoPlan erkennt Star Citizen als Administrator (05.12.2026)

**Warum:** Im K17-Gate kam F3 über dem Spiel nicht an. Die Start-Batch startet den RSI Launcher per RunAs erhöht, der
Launcher vererbt das an Star Citizen, CargoPlan lief normal; UIPI verbirgt dann die Tasten vor `GetAsyncKeyState`
(D97). Doku allein (README, Wiki, K17) hilft nur, wer sie liest: eine wichtige Fehlerquelle (Martin) braucht eine
Zeile im Overlay.

**Befund (Grep-first):** `HotkeyService.OnTick` löst den Vordergrundprozess nur beim Fensterwechsel auf; der Poller ist
mit erhöhtem SC „scharf“ und liest Nullen. `CheckScanKey` ist der einzige Schreiber von `NoticeSource.Hotkeys` (A13),
Muster `ScanKeyCheck`. `UpdateEnvironment.IsAdministrator()` (`WindowsPrincipal.IsInRole`) kennt nur den eigenen
Prozess: nicht wiederverwendet, beide Seiten dieselbe Abfrage. Messung 04.12.2026 (nicht erhöhte Shell, SC unter EAC,
Alpha 4.10.0 LIVE, ProductVersion 4.10.201.48085, Build 13220821): `OpenProcess(PROCESS_QUERY_LIMITED_INFORMATION)` →
`OpenProcessToken(TOKEN_QUERY)` → `GetTokenInformation(TokenElevation)` liest `StarCitizen elevated`; ein
Launcher-Unterprozess gab `ERROR_ACCESS_DENIED`.

**Plan:**
- `NativeMethods.IsProcessElevated(pid) → bool?`: nur lesend, verweigert oder Prozess weg = null (unbekannt).
- `Hotkeys/ElevationCheck` (rein, Delegates): CargoPlan selbst erhöht → nie gefragt; SC-Fenster vorne → je pid einmal
  gefragt; erhöht und mindestens ein Hotkey gesetzt → Zeile `Star Citizen runs as administrator – hotkeys can't reach
  CargoPlan over the game. Start both normally, the RSI Launcher too.`; unbekannt → keine Zeile, eine Logzeile je pid.
  Die Zeile geht, sobald ein SC ohne Erhöhung vorne ist oder die gemerkte pid beim nächsten Fensterwechsel nicht mehr
  existiert (E3).
- `HotkeyService`: pid beim Fensterwechsel mit SC vorne; Notice-Zeilen als reine Funktion (Probleme → ContractTracker →
  Admin), eine Hotkey-Änderung löscht die Admin-Zeile nicht.
- Doku: D134, D97-Addendum, CLAUDE.md (Hotkeys), README und Wiki (ein Rat, E1).

**Präzisierungen in der Planphase, ratifiziert durch Freigabe:**
- **E1 – ein Rat an allen Stellen:** Primärrat „ohne Administratorrechte starten“ (CargoPlan als Administrator hätte
  Folgen für das Velopack-Update und Drag & Drop aus dem Explorer), Zweitrat „oder CargoPlan auch als Administrator“
  als Halbsatz in README, Wiki-Troubleshooting und Known issues; die Notice bleibt kurz mit dem Primärrat.
- **E2 – EAC-Beleg in D134:** Recht, nur lesend, Messdatum, Alpha-Build; Exit-Plan: der Check ist eine Klasse mit
  einem Aufrufer, herausnehmbar ohne Umbau; Backlog-Zeile mit Auslöser „EAC-Report eines Nutzers“.
- **E3 – Zeile geht auch beim SC-Ende:** beim nächsten Fensterwechsel, wenn die gemerkte pid nicht mehr existiert;
  kein Timer.

**Tests (zuerst rot):** `ElevationCheckTests` (selbst erhöht, SC erhöht/normal/unbekannt, einmal je pid, neue pid
löscht, pid weg löscht, ohne Hotkey keine Zeile, Log einmal); Notice-Zeilen von `HotkeyService` (Reihenfolge, A13);
Interop: eigener Prozess nicht null, beendete pid null.

**Akzeptanz (Gate, Martin):** SC per Batch erhöht, CargoPlan normal → Zeile, sobald SC vorne ist, eine Logzeile; SC
beenden, Fenster wechseln → Zeile weg; SC normal → keine Zeile, F3 geht; beide erhöht → keine Zeile.

**Stand (05.12.2026, Branch `feat/k18-elevation-notice`):** Tests zuerst rot gesehen (Gerüste mit
`NotImplementedException`: 17 von 18 rot, grün nur der Notice-Text). Befund dabei: ein beendeter Prozess lässt sich
noch öffnen, solange jemand ein Handle hält (`cmd /c exit` gab `False` statt null); der Test war falsch, nicht der
Code – das Ende prüft `ElevationCheck.IsRunning` (`Process.GetProcessById`), getestet an echten Prozessen. Neu:
`Win32/NativeMethods.Token.cs`, `Hotkeys/ElevationCheck.cs`, `HotkeyService.NoticeText`; Tests `ElevationCheckTests`
(12), `HotkeyNoticeTests` (3), `ProcessElevationTests` (4). Doku: D134, D97-Addendum, CLAUDE.md, README, Kommentar in
`NativeMethods.IsKeyDown`; Wiki „Troubleshooting“, „Overlay basics“, „Scanning contracts“ auf Branch `v0.9.2`. Der
Fensterwechsel in `HotkeyService.OnTick` ist Verdrahtung ohne eigenen Test (WPF-Fenster); das Gate prüft ihn. Voll-Lauf:
format sauber, Build 0 Warnungen, Tests Import 430/430, Ocr 34/34, Core 2552/2552, App 2668/2668.

**Gate bestanden** (Martin, 05.12.2026): SC über die Batch erhöht, Testbuild normal → die Zeile steht unter der
Legende, sobald SC vorne ist (Bild: Hull B, Port-Tressler-Ring, Plan-Block offen).

## Release v0.9.2 (Abschluss Backlog IV, Branch `release/v0.9.2`)

Backlog IV (K16, K17, K18, D133, D134) steht im [Archiv](docs/tasks-archive/backlog-iv.md); hier bleibt der Release bis zu seinem Abschluss. Nächste freie D-Nummer: **D135**.

### [x] Release v0.9.2

Muster [release-v0.9.1](docs/tasks-archive/backlog-iii.md), Branch `release/v0.9.2`: Textabgleich (README, Wiki „Plan
tab“, „Preferences“, „Troubleshooting“) → Release-Notes mit Freigabe durch Claude.ai (K16, K17, K18, D133, D134) →
Tag → ZIP nachmessen
(`check-portable.ps1`, Delta zu v0.9.1 plausibel) → Auto-Update v0.9.1 → v0.9.2 auf `cargotest` → Wiki-Push.
Screenshot `plan-loops.png` (P3) zeigt die Zeilen ohne `/crate` und Tag: Neuaufnahme prüfen. Archivierung
K16/K17/K18/Release nach `backlog-iv.md`.

**Befund vor dem Plan (05.12.2026):**
- `git log --no-merges v0.9.1..main`: 8 Commits (2 × Release-v0.9.1-Nachlauf, je 2 × K16, K17, K18), 3 Merges
  (`12457c9` K16, `b239eac` K17, `7bc7afe` K18). `main` = `origin/main`, CI grün (Run 47525178713).
- Pin `ships-2026.11.2`; Latest im Shipdata-Repo weiterhin `ships-2026.12` (Hyun-Duplikat), `ships-2026.12.1` gibt es
  nicht: die Shipdata-Session aus dem v0.9.1-Nachlauf ist liegengeblieben.
- Dependabot-PR #37 (coverlet, nur Testprojekte) offen.
- Wiki-Branch `v0.9.2` lokal (`d7e23a7`, 4 Commits aus K16–K18 über `master` `0b3b82d`); `_Footer`, `Home`,
  `Installation-and-first-start` noch auf 0.9.1.
- `plan-loops.png` liegt nur im Wiki (`media/`, Plan-tab.md), nicht im App-Repo.

**Präzisierung in der Planphase, ratifiziert durch Freigabe (05.12.2026, „Freigabe“ mit E5–E7):** Stufen wie v0.9.1:
(1) Textabgleich und Archiv → Halt 1, (2) Notes mit lokalem Pack → Halt 2 (Claude.ai), (3) Draft-PR nur für CI, Merge
`--no-ff` lokal, Martin pusht und taggt, Release-Prüfung gegen die Downloads, Gate Auto-Update v0.9.1 → v0.9.2 auf
`cargotest`, (4) Wiki-Merge, Nachlauf.
- **E1** Kein Pin-Bump: Release = K16 + K17 + K18; `ships-2026.12` brächte das Hyun-Duplikat in die Baseline.
- **E2** PR #37 nach dem Release; Release-Diff = genau drei Sessions.
- **E3** Rückweg auf v0.9.1 messen statt annehmen: `loopsSort: "crate"`, `planBlockStart`, `appearance.plan`,
  routes.json mit `seenBy`; Doku nur korrigieren, wo die Messung widerspricht.
- **E4** Screenshot P3 neu (Hull B, Loops, Sort ~aUEC/h, Zeilen mit Tag und `/crate`), Aufnahme Martin, Ablage auf dem
  Wiki-Branch `v0.9.2`.
- **E5** Der Rückweg sagt, was verloren geht (Settings weg / Route weg / nur Notice); geht die Route verloren, steht
  „End plan before going back“ davor.
- **E6** Hyun-Zeile aus v0.9.1 wörtlich übernommen; im Nachlauf ist die Shipdata-Session (`ships-2026.12.1`) der nächste
  Task vor allem anderen, Kriterium aus Halt 1 v0.9.1 (`modelKey` + normalisierter Name, zuerst stabile Id im
  Motherlode-Export prüfen, Umbenennung melden und stoppen statt löschen); der 17.12. der Loader-Zeile hängt daran.
- **E7** K18-Wortlaut in README, Nexus und Wiki-Troubleshooting gegen K18-E1 prüfen (Primärrat ohne
  Administratorrechte, Admin-Weg als Halbsatz, amber Zeile), im Textabgleich, nicht angenommen.

**Befund Stufe 1 (CC, 05.12.2026):**
- **Rückweg auf v0.9.1, am Download gemessen** (`SC-CargoPlan-v0.9.1-win-x64.zip`, SHA256 = `.sha256`, je Fall ein
  leerer `--data-dir`; Settings aus dem Beispiel in `settings-format.md`, routes.json aus den beiden Beispielen in
  `routes-format.md`, je Fall genau eine Abweichung vom Kontrollfall):

  | Fall | v0.9.1 sagt | Was verloren geht |
  |---|---|---|
  | Kontrolle Settings | nichts | nichts |
  | `routes.loopsSort: "crate"` | Notice `settings.json: routes.loopsSort "crate" is not hour, loop or landing, using hour.` (Bild), keine Logzeile | nur der Sort (→ ~aUEC/h); übrige Settings bleiben |
  | `routes.planBlockStart: "open"` | `Settings not loaded, using defaults (The JSON property 'planBlockStart' could not be mapped …)`, Notice | **alle Settings** (Defaults); erstes Speichern legt `settings.json.bak` an |
  | `appearance.plan` mit eigener Farbe | dasselbe mit `'plan'` | **alle Settings**, wie oben |
  | Kontrolle routes.json (Route ohne `seenBy`, 2 Beobachtungen, 1 Lauf) | `2 observations: 2 matched`, Stationsleiste `(0/5)` | nichts |
  | routes.json mit `seenBy` | nur Logzeile `Routes not loaded (… The JSON property 'seenBy' could not be mapped to any .NET member contained in type '…PlaceholderDto'.). The next save keeps the file aside.`, **keine Notice** | **Route, Beobachtungen und Läufe** (gemessene Zeiten); erstes Speichern (Scan, Start plan) verschiebt die Datei nach `routes.json.unreadable-<yyyyMMdd-HHmmss>` (`PlanStore.KeepUnreadable`) |
  | routes.json nach End plan (Beobachtungen + Lauf, keine Route) | `2 observations: 2 matched` | nichts |

  Folgerung (E5): Rat „End plan first“ vor dem Rückweg; für Farben und Plan-Block „Reset to defaults“ im Abschnitt „Plan
  tab“ (setzt laut `RoutesSettingsViewModel.Reset` Blockstart auf `auto` und per `Resetting` die drei Farben, dazu Rang,
  Fraktion, Zeiten, Kartenlegende). Doku: `settings-format.md` stimmt; `routes-format.md` sagte zum Rückweg nichts →
  ein Satz beim Feld `seenBy` (gemessen).
- **E7:** README (Known issues) und Wiki (Troubleshooting „A hotkey does nothing“ und „Known issues“) tragen den
  K18-E1-Wortlaut schon. **Nexus fehlte die Zeile ganz** → ergänzt im README-Wortlaut.
- README: Plan-Zeile mit /crate und seen/filled; Known-issue-Block „Seen lines in the plan are new in v0.9.2“ (zwei
  Rückweg-Zeilen). Nexus: dieselben Zeilen, `$version` und Versionsbeispiele 0.9.2; Hyun-Zeile unverändert (E6).
- Wiki-Branch `v0.9.2` (`337f1c8`, lokal): `_Footer` 0.9.2, `Home` (Neues in v0.9.2), `Installation-and-first-start`
  („Coming from v0.9.1“, Rückweg-Absatz), `Troubleshooting` (Block v0.9.2: Rückweg Route, Rückweg Settings mit
  Fehlermeldung und Handweg, Sort-Notice). Link-Check 216 Links (Wiki intern, README und Nexus ins Wiki), 0 kaputt;
  Gegenprobe 1 von 1 gemeldet.
- Archiv (K11): Kopf von Backlog IV, K16, K17 und K18 nach `docs/tasks-archive/backlog-iv.md`, zeichengleich gegen
  `7bc7afe` geprüft (222 Zeilen, nach CRLF→LF); Index-Zeile. „Nächste freie D-Nummer“ in den Release-Kopf übernommen.
- **Offen für Halt 1:** Screenshot P3 (E4) – Aufnahme durch Martin.

**Halt 1 abgenommen (Martin, 05.12.2026)**, Screenshot P3 geliefert: Hull B, Loops, `Sort: ~aUEC/h`, Zeilen mit Tag und
`/crate`. Auf dem Wiki-Branch `v0.9.2` (`135e7ab`) mit neuem Alt-Text; `SHOTLIST.md` P3 beschreibt jetzt Tag und `/crate`
statt des LEO-Rings, der im Bild nicht vorkommt.

**Befund Stufe 2 (CC, 05.12.2026):**
- Lokaler Pack auf `release/v0.9.2` (`publish.ps1 -Version 0.9.2 -DeltaBase github`): `Delta base:
  CargoPlan-0.9.1-full.nupkg`, 16 Dateien gepatcht, 380 gleich, 0 neu; Delta 1 003 324 B (**1,00 MB**, v0.9.1: 0,71 MB;
  drei Sessions App-Code statt zwei); Layout-Check passed (394 Dateien in `current\`, 110 Schiffsdateien
  `ships-2026.11.2`, 5 PDBs, Version 0.9.2); Tarball-Check passed (328 Dateien, 66 685 134 B). ZIP 104 819 517 B
  (99,96 MiB) gegen v0.9.1 104 805 136 B: **+14 381 B**. Publish-Ordner 394 Dateien, 229,3 MiB.
- Notes `docs/release-notes/v0.9.2.md`, Aufbau v0.9.1: Headline · Updating (≈ 1 MB) · New: seen, filled, open (K17) ·
  New: loops per crate (K16) · Changed (Admin-Zeile, K18, Wortlaut K18-E1) · Files · Size · Known issues (Rückweg auf
  v0.9.1 aus der Messung, Hyun wörtlich (E6), dann die gültigen aus v0.9.1; die alte Zeile „Star Citizen as
  administrator: run CargoPlan as administrator too“ ist durch „Changed“ ersetzt; „Going back to v0.9.0“ ohne den
  toolWindows-Satz) · Fuß unverändert. Link-Check: 7 externe URLs 200, Wiki-Anker gegen den Branch `v0.9.2` 0 kaputt.
- CLAUDE.md (Distribution): v0.9.2 99,9 MiB (+14 KB), Delta von v0.9.1 1,00 MB, Stand v0.9.2.

**Vollständigkeit `git log --no-merges v0.9.1..main` (8 Commits) → Abschnitt der Notes:**

| Commits | Inhalt | In den Notes |
|---|---|---|
| `6102cde`, `fe14f09` | Release v0.9.1: Prüfung, Abschluss | nein (betrifft v0.9.1) |
| `c86f88d` | K16: Sort aUEC/crate, Type-Tag je Zeile | New: loops per crate; Files (`loopsSort: "crate"`); Known issue Rückweg (Sort) |
| `56d6d31` | K16: Abnahme | nein |
| `2677998` | K17: Zustände open/seen/filled, Offer unter Plan nicht in die Ladung, Farben, Plan-Block-Start (D133) | New: seen, filled, open; Files (`seenBy`, `planBlockStart`, `appearance.plan`); Known issues Rückweg |
| `aa5956e` | K17: Abnahme, README/Wiki zur Rechtestufe | Changed (stützt sich darauf) |
| `46a5b56` | K18: Notice bei erhöhtem Star Citizen (D134) | Changed |
| `09d8539` | K18: Abnahme | nein |

**Notes freigegeben (Halt 2, 05.12.2026, Claude.ai)** mit zwei Punkten:
- **K1 EAC-Satz** präzisiert (D134): „CargoPlan only asks Windows whether the game's process is elevated – a read-only
  question; it reads nothing else from the game and writes nothing to it.“
- **K2 „Click End plan before you go back“ am echten Weg nachgestellt:** der Fall „nach End plan“ der Stufe 1 war eine von
  Hand gekürzte Datei. Neu: v0.9.2 aus dem Pack (`out/publish`) mit der routes.json mit `seenBy` (Ersatz für den
  Offer-Scan im Spiel) → liest sie (`2 observations`, Stationsleiste `(0/5)`) → **End plan** per UI Automation
  (`EndPlanButton`) → Log `plan ended: Own plan from Everus Harbor`, Datei ohne Route und ohne `seenBy`, 2 Beobachtungen
  und 1 Lauf erhalten → v0.9.1 vom Download: `2 observations: 2 matched`, `loops … 1 observed`, kein `Routes not loaded`,
  kein `runs[…] left out`, Datei unverändert. Gemessene Zeiten zeigt v0.9.1 erst ab 3 Läufen eines Schiffs; der Lauf ist
  gelesen (v0.9.1 verwirft eine Datei nur ganz oder einen Lauf mit Logzeile). Der Satz bleibt.

**Stufe 3 (CC, 05.12.2026):** Draft-PR #40 nur für CI (Run 47527506518 success, alle drei Jobs auf `1ddfec2`); DoD im
sauberen Worktree `..\sc-cargoplan-rel092` auf `1ddfec2`: Build `0 Warnung(en)`, `dotnet format --verify-no-changes`
Exit 0, Tests 5684/5684 (Import 430, Ocr 34, Core 2552, App 2668). Merge `--no-ff` nach `main` (`af270a5`, Baum = `1ddfec2`),
Pack auf dem Merge grün (Delta 1 003 953 B, ZIP 104 819 455 B). Martin hat `main` gepusht und `v0.9.2` getaggt.

**Release-Prüfung (CC, 05.12.2026)**, alle Assets frisch in einen leeren Ordner geladen:

| Prüfung | Soll | Ist |
|---|---|---|
| CI auf `main` (Merge-Push) | grün | Run 47527960679 success |
| Workflow „Release“ | grün | Run 47529038894 success auf `af270a5` |
| Tag | auf dem Merge | `v0.9.2` annotiert („v0.9.2 - seen lines in the plan“), zeigt auf `af270a5` = `origin/main` |
| Release | Latest, kein Pre-Release, kein Draft | `isPrerelease false`, `isDraft false`, `releases/latest` = `v0.9.2`, 14:14:42 UTC |
| Body | = `docs/release-notes/v0.9.2.md` | zeichengleich nach CRLF→LF (10 048 Zeichen) |
| Assets | 7 | ZIP 104 819 448, `.sha256` 98, Full 104 863 459, Delta 999 897, Feed 734, Tarball 66 685 937, `.sha256` 107 |
| SHA256 ZIP / Tarball | = `.sha256` | beide gleich |
| `releases.win.json` | 0.9.2 voll + Delta, Size/SHA1/SHA256 = Asset | alle gleich; dazu `Full 0.9.1` 104 849 147 = Asset von v0.9.1 |
| `check-portable.ps1` gegen den Download | passed | `passed (394 files in current\, 110 ship files of ships-2026.11.2, 5 PDBs, version 0.9.2)` |
| `check-cli-tarball.ps1` gegen den Download | passed | `passed (328 files in SC-CargoPlan-Cli/, 110 ship files of ships-2026.11.2, CargoPlan.Cli executable, version 0.9.2)` |
| ZIP-Wurzel | `SC-CargoPlan.exe`, `Update.exe`, `.portable`, `current\` | genau diese |
| Runtime (B7) | = lokales Pack | 10.0.15 (App und Cli), `coreclr.dll` 10.0.1526.53008 beide |
| Cli-Version | `0.9.2+af270a5…` | `0.9.2+af270a5bbdc2f3105a9318704fa345bfff46ff11`; `ships --version` mit leerem Datenordner `ships-2026.11.2 (baseline)` |
| OpenVR im ZIP | byte-gleich mit v0.9.1 | `openvr_api.dll` SHA256 `BAB8AC6E…` = v0.9.1; `openvr\LICENSE.txt`, `Microsoft.Windows.SDK.NET.dll`, `WinRT.Runtime.dll` da |
| Erster Frame gegen v0.9.1 | unverändert, keiner über 1 s | abwechselnd, je leerer `--data-dir`, aus den Downloads, 5 Paare: v0.9.1 **1432**/724/709/729/713 → **724 ms**, v0.9.2 799/711/722/714/705 → **714 ms**; v0.9.2 ohne Lauf über 1 s, v0.9.1 mit einem (erster Start der Serie, Kaltstart; der Kontrolllauf der Stufe 1 lag beim ersten Start bei 1 050 ms) |
| Größe | ≈ v0.9.1, Delta ≈ 1 MB | ZIP +14 312 B gegen v0.9.1; Delta 1,00 MB (Notes „about 1 MB“, „about 100 MB“ stimmen) |
| Wiki | live nach Push | `master` `7510788` lokal (`--no-ff` aus `v0.9.2`), Link-Check 223 Links (Wiki, README, Nexus, Notes), 0 kaputt; Push Martin |

**Offen für Halt 3 (Martin):** Gate Auto-Update v0.9.1 → v0.9.2 auf `cargotest`; Wiki-Push (`master` `7510788`);
Entscheidung, ob der v0.9.1-Kaltstart mit 1 432 ms als „zweiter Ausreißer über 1 s“ für die Backlog-Zeile T13.8 zählt
(gemessen wird die neue Version; v0.9.2 blieb in allen fünf Läufen unter 1 s).

**Halt 3 (Martin, 05.12.2026):** „gepusht, Wiki auch, Auto-Update grün, Ausreißer zählt. Neue Version startet normal“.
`main` mit `e8230c4` und Wiki `master` mit `7510788` live.

| Gate | Ergebnis |
|---|---|
| Auto-Update v0.9.1 → v0.9.2 auf `cargotest` | **bestanden** (Martin); v0.9.2 startet normal |
| v0.9.1-Kaltstart 1 432 ms | **zählt** als zweiter Ausreißer über 1 s (Martin) → Backlog-Zeile T13.8 ausgelöst |

**Nachlauf (CC, 05.12.2026):** DoD-Worktree `..\sc-cargoplan-rel092` entfernt; gemergte Branches `release/v0.9.2` (lokal
und remote), `feat/k17-placeholder-states`, `feat/k18-elevation-notice` und Wiki-Branch `v0.9.2` gelöscht;
`spike/k15-lock-log` bleibt (Beleg). Release-Abschnitt wortgleich nach `backlog-iv.md`, Index-Zeile erweitert.
Folgen in „Als Nächstes“: zuerst die Shipdata-Session `ships-2026.12.1` (E6), dann das Loader-Duplikat bis 17.12.2026,
dann T13.8 (Auslöser eingetreten), PR #37 (coverlet) nach dem Release (E2).

**Akzeptanz (Task-Text):**
- [x] Textabgleich README, Wiki „Plan tab“, „Preferences“, „Troubleshooting“ und weitere Seiten (Befund Stufe 1:
  `_Footer`, `Home`, `Installation-and-first-start`, Nexus), Rückweg auf v0.9.1 gemessen, Wiki live (`7510788`)
- [x] Release-Notes freigegeben durch Claude.ai (Halt 2, K1 Read-only-Satz, K2 End-plan-Weg nachgestellt)
- [x] Tag `v0.9.2` auf dem Merge, ZIP nachgemessen (`check-portable.ps1` passed, Delta 1,00 MB zu v0.9.1 plausibel)
- [x] Auto-Update v0.9.1 → v0.9.2 auf `cargotest` (Martin)
- [x] Screenshot `plan-loops.png` (P3) neu aufgenommen (Martin), im Wiki mit Tag und `/crate`
- [x] Archivierung K16/K17/K18 (Stufe 1) und Release (Nachlauf) nach `backlog-iv.md`
