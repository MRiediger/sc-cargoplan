# Archiv: Backlog IV – v0.9.2 (K16, K17, K18, Release v0.9.2)

Wortgleich aus [`TASKS.md`](../../TASKS.md) verschoben am 05.12.2026 (Release v0.9.2, Stand `7bc7afe`); Index und offene Tasks stehen dort. Der Release-Abschnitt folgt mit dem Abschluss des Release.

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
