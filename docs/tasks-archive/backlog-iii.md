# Archiv: Backlog III – v0.9.1 (K14, K15, Release v0.9.1, B20)

Wortgleich aus [`TASKS.md`](../../TASKS.md) verschoben am 03.12.2026 (Release v0.9.1, Stand `6af7d43`); Index und offene Tasks stehen dort. Der Release-Abschnitt und Bugfix B20 folgten mit dem Abschluss des Release, wortgleich am 03.12.2026.

## Backlog III – v0.9.1 (03.12.2026)

Drei Sessions in dieser Reihenfolge (Startprompt Martin, 03.12.2026): **K14 → K15 → Release v0.9.1**. Ein Task pro
Session, A7-Stopp ab drei Dateien, Merge `--no-ff` erst nach Abnahme. settings.json bleibt Schema 3, alles Neue optional
(D105-Muster); kein neuer Reiter. Nächste freie D-Nummer: **D132** (K15). Die Abschluss-Session archiviert den Abschnitt
nach `docs/tasks-archive/backlog-iii.md` (K11).

Festlegungen (Präzisierungen, ratifiziert durch den Startprompt): F1 bleibt der Einstieg (mobiGlas), kein CargoPlan-Hotkey
auf F1; der Auto-Lock wird **nur** in VR und **nur** per Taste übergangen, am Desktop bleibt D11; keine Fokusübernahme
(`SetForegroundWindow`), keine Controller-/Laserpointer-Eingabe; Clamp der Fensterlage auf den sichtbaren Desktop ist
Pflicht (Luma als zweites Display); Entwurfs-Autosave bleibt im Backlog; Zahlen nur bei Core/Planer/Daten/Laufzeit, K14
und K15 sind UI (Messung nur in K15 Schritt 0).

### [x] K14 Settings- und Editor-Fenster merken ihre Lage (03.12.2026)

**Warum:** `SettingsWindowPlacement.NextTo` sagte es selbst („Not saved … backlog“); Martin stellt das Settings-Fenster bei
jedem Öffnen neu zurecht. Backlog-Zeile D19 (Editor-Position) wird damit zur Hälfte erledigt.
- Optionaler Abschnitt `toolWindows: { settings: WindowBounds?, editor: WindowBounds? }`; fehlen beide = Verhalten v0.9.0.
- A1, kein zweiter Saver: der Bounds-Saver des Overlays bekommt sein Ziel als Parameter, beide Werkzeugfenster hängen
  denselben an (Debounce 500 ms, ab `ContentRendered`, nur `WindowState.Normal`); `SettingsSession` je Fenster eine
  Schreibmethode, die bei unveränderten Werten nichts schreibt.
- Beim Öffnen `WindowBoundsRestore.Clamp` gegen den virtuellen Bildschirm und `MinWidth/MinHeight` (Pflichtzeile).
- Look-Datei (D77) ohne `toolWindows`; `docs/settings-format.md`; Backlog-Zeile D19 kürzen.

**Tests (zuerst rot):** Rundweg schreiben → lesen → schreiben mit beiden Feldern, einem, keinem (Lehre B18); Clamp-Fall
„rechts außerhalb“ landet am Rand; Saver schreibt nach Verschieben genau einmal.

**Akzeptanz:** Settings-Fenster verschieben, schließen, öffnen → steht wo es war; dasselbe mit dem Editor;
Monitor-Anordnung ändern (Luma ab) → Fenster erscheint sichtbar am Rand; frische settings.json ohne `toolWindows` → wie
v0.9.0.

**Plan (03.12.2026, Branch `feat/k14-tool-window-bounds` ab `4386f85`, Freigabe mit E1–E3):**

1. `ToolWindowBounds(Settings?, Editor?)` als `AppSettings.ToolWindows`, oben und innen nur geschrieben, wenn gesetzt (wie
   `vr`): v0.9.0 bewahrt ein unbekanntes Objekt, scheitert aber an einem unbekannten `null`.
2. Saver mit Schreibfunktion statt Session; **Präzisierung in der Planphase, ratifiziert durch Freigabe:** umbenannt
   `OverlayBoundsSaver` → `WindowBoundsSaver`, Debounce per Konstruktor (E1).
3. `SettingsSession.ChangeSettingsWindowBounds` / `ChangeEditorBounds` schreiben sofort wie `ChangeBounds`.
4. `WindowBoundsRestore.VirtualScreen()` und `Apply(Window, WindowBounds)` (aus `App.RestoreBounds` verschoben, setzt
   `Manual` gegen das `CenterOwner` des Editors); `SettingsWindowPlacement.Place(saved, overlay, size, min, screen)`.
5. `OverlayWindow.OnOpenSettings` / `OnOpenEditor`: gespeicherte Lage oder wie bisher, Saver je Öffnen.
6. Doku: D34-Addendum K14 mit Gegenargument „absolut statt overlay-relativ“ (E3), D19-Verweis, settings-format.md
   Abschnitt „Tool windows“ mit Downgrade-Satz (E2).

- **E1:** Saver-Test ohne Wanduhr: Debounce 1 ms bzw. 1 h, pumpen bis zum Aufruf (Deckel 5 s), danach 100 ms weiter für
  „genau ein“.
- **E2:** Downgrade-Satz präzise. **Befund (Test gegen den Leser von v0.9.0, vor der Umsetzung):**
  `A_kept_section_named_like_none_gets_no_line("toolWindows")` grün, also keine Notice, nur die Logzeile „kept unknown
  section(s)“ (Abstand zu `toolWindowTheme` 5 > `MisspeltDistance` 2). Satz in settings-format.md danach: „v0.9.0
  keeps the section as it is (one line in cargoplan.log, no notice)“.
- **E3:** Gegenargument im D34-Addendum: die Lage ist absolut, das Settings-Fenster kann ein verschobenes Overlay
  überdecken; gewollt.

**Stand (03.12.2026):** Rot: 24 Compile-Fehler (CS0117/CS0246/CS1061) an genau den neuen Typen und Methoden. Grün: 284/284
in den sechs betroffenen Klassen. Der Saver-Test fand eine Fixture-Lücke: ein `Window` ohne `Content` löst
`ContentRendered` nie aus (Doku), das Testfenster bekommt einen `Border`. `Left` geht bei skaliertem Monitor über Pixel
zurück (−6 999,85 statt −7 000), Assert mit 1 DIP Toleranz.

**Abnahme (03.12.2026, Martin, Handprobe mit `--data-dir`):**
- [x] Settings-Fenster verschieben, schließen, öffnen → steht wo es war (auch nach Neustart).
- [x] Dasselbe mit dem Editor.
- [x] Monitor-Anordnung geändert bzw. `left` außerhalb → Fenster sichtbar am Rand.
- [x] Frische settings.json ohne `toolWindows` → wie v0.9.0, kein `toolWindows` in der Datei.
- [x] Tests zuerst rot, dann grün; `dotnet build` 0 Warnungen, `dotnet test` 430 + 34 + 2536 + 2543 bestanden.

### [x] K15 VR-Edit: Overlay in VR ohne ESC bedienen

**Warum:** In VR (OpenXR → SteamVR → VRto3D) bleibt das Overlay im mobiGlas gesperrt: SC hält dort den OS-Cursor
versteckt, der Auto-Lock (D11) greift; im ESC-Menü ist es bedienbar. Am Desktop zeigen mobiGlas und ESC den Cursor
(Befund Martin, 03.12.2026). F1 ist SCs mobiGlas, kein CargoPlan-Hotkey.

**Schritt 0 – Messung vor jedem Code:** Dev-Schalter `--log-lock`: `CursorStateMonitor` schreibt bei jeder Änderung von
Vordergrundprozess, `CURSOR_SHOWING`, `hCursor != 0` und `IsAutoLocked` eine Zeile nach cargoplan.log (Muster
`--log-input`), nur Lesen. Martin in VR, je einmal: Flug → F1 mobiGlas auf → zu → ESC auf → zu → Terminal → weg; dann
am Desktop. **Stopp mit Befund** (Tabelle wie D11-Addendum T3.3), dann Plan. Zeigt das VR-mobiGlas `flags 1` mit fremdem
Prozessnamen, ist K15 ein Bugfix am Prozessvergleich und der Entwurf entfällt.

**Entwurf, wenn der Befund die Lesart bestätigt (D132, Vorschlag):** Hotkey `editVr` (Default `null`, Doku empfiehlt eine
Numpad-Taste), Toggle `IsVrEditing`; `IsLocked = IsManuallyLocked || (IsAutoLocked && !IsVrEditing)`. Nur bei verbundenem
VR, sonst Notice „VR edit needs VR on“ ohne Wirkung. Eigener Cursor im Overlay (WGC nimmt einen versteckten Cursor nicht
auf), Position aus `GetCursorPos`; Einschalten setzt den Cursor per `SetCursorPos` auf die Fenstermitte. Aus per Taste,
VR-Trennung, `toggleVr` aus, Overlay ausblenden, App-Ende; nicht abhängig vom Cursor des Spiels. Kein
`SetForegroundWindow`; Werkzeugfenster bleiben verborgen. Bekannte Grenze ins Gate: ein Klick erreicht SC per Raw-Input
ebenfalls. Doku: D132, D11-Addendum, D97-Addendum, Settings „VR“, settings-format.md, Wiki „VR mode“ (F1 → `editVr` →
bedienen → `editVr` → F1); A13: alle Schreiber von `NoticeSource.Vr` greppen.

**Tests (zuerst rot):** `IsLocked`-Wahrheitstabelle Manual × Auto × VrEditing; VR-Edit geht mit der Trennung aus; Hotkey
ohne Verbindung setzt nur die Notice; ex-Style-Test auf echtem HWND (vier Kombinationen aus T13.3a, mit VrEditing).

**Gate in VR (Martin, Hull B am Aufzug):** mobiGlas auf → `editVr` → Cursor in der Brille → Ziel abhaken, Kiste ziehen,
Reiter wechseln → `editVr` aus → mobiGlas zu; dreimal; einmal im Flug, einmal am Desktop ohne VR (nur Notice).
Desktop-Verhalten gegen `main` unverändert. Offene Punkte: Schritt-0-Tabelle; erreicht ein Klick mit verstecktem Cursor
das Overlay zuverlässig (zählen); reicht das WPF-Cursor-Element bei 100 ms WGC-Intervall (Martins Urteil).

Branch `feat/k15-vr-edit` ab `main` nach dem K14-Merge.

**Plan Schritt 0 (03.12.2026, Branch `feat/k15-vr-edit` ab `2da4dd0`, Freigabe mit E1, E2):**

1. `NativeMethods.ReadCursor()` liefert `CursorState(Flags, Handle)`, `null` auf dem gesicherten Desktop; der Monitor liest
   einmal je Tick für Entscheidung und Log, `null` zählt wie bisher als sichtbar (kein Auto-Lock). `IsCursorShowing`
   entfällt (einziger Aufrufer war der Monitor). **Präzisierung in der Planphase, ratifiziert durch Freigabe:** `flags`
   roh in Hex statt nur `CURSOR_SHOWING` (`CURSOR_SUPPRESSED = 0x2` seit Windows 8).
2. `Diagnostics/LockLog` (rein): `Next(LockSample)` gibt eine Zeile nur bei Änderung von Prozess, `flags`, `hCursor` oder
   Auto-Lock; Format `process=StarCitizen flags=0x0 hCursor=0x0 autoLock=on`, gesicherter Desktop `flags=denied hCursor=-`.
3. `--log-lock` in `StartOptions`, Startzeile im Log, Monitor mit `LockLog` nur mit dem Schalter.
- **E1:** `hCursor` als Handle in Hex, nicht nur ≠ 0: unterscheidet den Cursor des Spiels von Systemcursorn, wo `flags`
  gleich aussehen.
- **E2:** Martins Messung läuft **ohne `--data-dir`** gegen die echte settings.json: der Dev-Build (0.0.0-dev) startet
  bewusst mit `vr.enabled`, Platzierung und VR-Hotkeys aus dem Profil. Nur der eigene Vorab-Lauf läuft im Scratch.

**Stand Schritt 0 (03.12.2026):** Rot: CS0246 (`LockSample` fehlt). Grün: 88/88 (`LockLogTests`, `StartOptionsTests`,
`AutoLockRule` unverändert). Vorab-Lauf im Scratch (`--log-lock --data-dir`): Startzeile, `process=Code flags=0x1
hCursor=0x10007`, `process=Notepad flags=0x1 hCursor=0x10005`; ein Cursor-Wechsel ohne Prozesswechsel gibt ebenfalls
eine Zeile.

**Protokoll Martin (offen):**
```powershell
dotnet run --project src/CargoPlan.App -c Release -- --log-lock
```
In VR, je einmal: Flug → F1 mobiGlas auf → zu → ESC auf → zu → Terminal benutzen → weg. Dann dasselbe am Desktop.
Danach die `Lock:`-Zeilen aus `%LocalAppData%\SC-CargoPlan\cargoplan.log` mit der Uhrzeit je Schritt. Befund als
Tabelle (Zustand · Vordergrund · flags · hCursor · autoLock) hier und im D11-Addendum, rohe Zeilen auf
`spike/k15-lock-log` (nie gemergt).

**Befund Schritt 0 (03.12.2026, Martin, Hull B; Log in UTC, Martin MEZ = UTC+1; Rohzeilen `spike/k15-lock-log`,
`d659901`, `1ae4a1c`):**

| Zustand | Zeit (UTC) | Vordergrund | flags | hCursor | autoLock |
|---|---|---|---|---|---|
| VR: Flug | ab 11:26:34.9 | StarCitizen | 0x0 | 0x0 | on |
| VR: mobiGlas (12:27 MEZ) | 11:26:34.9–11:28:04.9 ohne Änderung | StarCitizen | **0x0** | **0x0** | **on** |
| VR: Terminal (12:29 MEZ) | 11:28:28.5–11:30:00 ohne Änderung | StarCitizen | **0x0** | **0x0** | **on** |
| VR: ESC-Menü (12:31 MEZ) | ab 11:31:49.8, wechselnd bis 11:32:20 | StarCitizen | 0x1 | 0x1180CE5 (SC), kurz 0x10005 | off |
| Desktop: Flug | z. B. 11:41:12–11:41:32 | StarCitizen | 0x0 | 0x0 | on |
| Desktop: mobiGlas und ESC (12:41 MEZ, kurz hintereinander) | 11:41:32.9–11:41:37.1, 11:41:40.5–11:41:43.2 | StarCitizen | 0x1 | 0x450905 / 0x8F0AE1 (SC) | off |

- **Lesart bestätigt:** im VR-mobiGlas hält SC den OS-Cursor versteckt (`flags 0`, kein Handle), Vordergrund ist SC. Kein
  Fall „`flags 1` mit fremdem Prozess“, der Bugfix-Pfad entfällt; D132 bleibt nötig.
- **Neu:** auch das Terminal in VR läuft mit verstecktem Cursor. D11 („the game alone shows the cursor at terminals“) gilt
  am Desktop, nicht in VR; `editVr` hilft also auch am Terminal.
- Zeigt SC einen Cursor, ist es ein eigener (Handle außerhalb der Systemcursor `0x1000x`); die Handles wechseln je
  SC-Sitzung (VR-Sitzung 0x1180CE5/0x16E00A7, Desktop-Sitzung 0x450905/0x8F0AE1), taugen also nicht als feste Kennung.
  Welcher der zwei Desktop-Handles zu mobiGlas und welcher zu ESC gehört, gibt die Zeitangabe nicht her.
- Nebenbefund: 11:26:34 viermal `placeVr` in 0,5 s (userYaw 32,9° → 42,5°); der Desktop-Start um 11:34:32 lief
  `elevated: yes`.

**Plan 0b → D132 (03.12.2026, Freigabe mit E1–E3):** 0b vor jedem D132-Code: bewegt sich der OS-Cursor im VR-mobiGlas
mit der Maus, oder hält SC ihn fest (`ClipCursor` auf einen Punkt, Rücksetzen je Frame)? Davon hängt der ganze Entwurf
ab: steht `GetCursorPos` still, rührt sich ein gezeichneter Cursor nicht, und jeder Klick landet an derselben Stelle.
`--log-lock` schreibt dafür `clip=(l,t,r,b)` (`GetClipCursor`) in die `Lock:`-Zeile und `pos=(x,y)` höchstens einmal je
Sekunde nach einer Bewegung. D132 danach wie im Plan der Antwort vom 03.12. (eigene `NoticeSource.VrEdit`,
`IsVrConnected` aus `VrReport.Connected`, `editVr` nur geschrieben wenn gesetzt, Cursor-Ebene im Overlay, 33-ms-Timer,
`MoveCursor` in die Mitte, kein `SetForegroundWindow`).
- **E1:** Fällt 0b negativ aus (`pos` steht still oder `clip` auf einen Punkt), **hier stoppen, nicht umbauen.** Der
  Ausweg wäre ein virtueller Cursor aus Raw-Input-Deltas (`RIDEV_INPUTSINK`, der K3.2-Fallback) plus `SetCursorPos`-Warp
  vor jedem Klick: ein anderer Entwurf mit eigenen Gegenargumenten (der Klick landet, wo der OS-Cursor steht, nicht wo
  der gezeichnete ist). Dann Befund hierher und Entscheidung neu.
- **E2:** VR-Edit endet, sobald der Cursor die Fensterfläche verlässt (der 33-ms-Timer hat die Position ohnehin); beim
  Einschalten warpt `MoveCursor` in die Mitte, man startet also immer innen. Restrisiko ist D11s Ursprungsfall: VR-Edit
  bleibt versehentlich an, mobiGlas zu, Flug, der versteckte Cursor wandert mit dem Blick, ein Feuer- oder
  Interaktionsklick landet auf dem Overlay. Gegenargument: ein Überschießen am Rand beim Ziehen beendet den Modus, die
  Taste holt ihn zurück. Ins Gate (Martins Urteil, ob das stört) und ins D11-Addendum (Restrisiko und Abhilfe).
- **E3:** Ziehen geht mit verstecktem Cursor ohne Zusatzcode: die Drags in `ShipViewControl` lesen `GetCursorPos` je
  Frame während der Capture, weil SC fremden Fenstern kaum `WM_MOUSEMOVE` liefert (D45). Im D132-Eintrag als Begründung
  nennen; im Gate einmal eine Kiste ziehen, nicht nur abhaken.

**Stand 0b (03.12.2026):** Rot: CS0117/CS1061/CS1744 (`Clip`, `Position` fehlen). Grün: 93/93. Vorab-Lauf im Scratch:
`clip=(0,0,3440,1440)` (nichts klemmt), je Sprung von `SetCursorPos` eine `pos`-Zeile, ein Anfahren derselben Stelle
keine.

**Protokoll Martin 0b:** wie Schritt 0, ohne `--data-dir`. In VR, je mit Uhrzeit: Flug, Maus 5 s bewegen →
F1 mobiGlas auf, Maus 5 s im Kreis bewegen, zu → Terminal benutzen, dabei Maus bewegen → ESC auf, Maus bewegen, zu.
Zwei Läufe: 13:56–13:58 MEZ (Phasen im Log nicht sauber trennbar, Klick landete auf `vrmonitor`) und 16:09 mobiGlas,
16:11 ESC (Mirror „One Eye Left“); ausgewertet wird der zweite. Rohzeilen auf `spike/k15-lock-log`.

**Befund 0b (03.12.2026): positiv, E1 greift nicht.** Log in UTC (MEZ − 1 h). Overlay in Pixeln ≈ x 2505–3002,
y 348–1012 (110 % DPI).

| Phase | UTC | flags / hCursor | clip | autoLock | pos |
|---|---|---|---|---|---|
| Flug (1. Lauf) | 12:56:37–12:57:10 | 0x0 / 0x0 | (440,0,3000,1440) | on | wandert frei, auch an die Clip-Kanten (y 0, x 2999) |
| VR-mobiGlas | 15:08:34–15:10:46 (zwei Blitzer mit SC-Cursor je < 1 s) | 0x0 / 0x0 | (440,0,3000,1440) | on | wandert frei, lange auf dem Overlay, z. B. (2636,551), (2881,544) |
| VR-ESC | ab 15:10:46 | 0x1 / SC 0x49F0C1D, über dem Overlay 0x10005 | meist ganzer Desktop | off | Martin bearbeitet das Overlay am Desktop, Cursor im VR-Spiegel |

- **Kernfrage:** der OS-Cursor bewegt sich mit verstecktem SC-Cursor mit der Maus; kein Klemmen auf einen Punkt, kein
  Rücksetzen je Frame.
- **mobiGlas = Flug in allen Messwerten** (flags, hCursor, clip). Automatisch „wie ESC“ ist aus dem Cursorzustand nicht
  ableitbar; die Taste `editVr` bleibt nötig.
- **Neu, Clip:** solange SC den Cursor versteckt, klemmt es ihn aufs SC-Fenster (hier 2560 × 1440 bei x 440). VR-Edit
  wirkt nur, wenn das Desktop-Fenster des Overlays darin liegt; sonst drückt der Clip `SetCursorPos` an den Rand.
- **Neu, Mitte:** beim Wechsel sichtbar ↔ versteckt setzt SC den Cursor auf die Mitte seines Fensters (1. Lauf:
  (1720,720) viermal). Mit E2 beendet so ein Wechsel VR-Edit.
- **ESC in VR** gibt den Lock schon heute frei (SC zeigt seinen Cursor), am Desktop bearbeitbar, Cursor im Spiegel:
  das ist das Zielverhalten für das mobiGlas.

**Plan Schritt 1 → D132 (03.12.2026, Freigabe mit B und der Abhilfe aus Punkt 2, Auflagen K1, K2):** Präzisierungen in
der Planphase, ratifiziert durch Freigabe:
- Taste `editVr` (Umschalter, Default null, D104) hebt den Auto-Lock in VR auf: `IsLocked = IsManuallyLocked ||
  (IsAutoLocked && !(IsVrEditing && Cursor über dem Overlay))`. Ohne VR-Verbindung tut die Taste nichts und setzt eine
  Notice. Die Cursor-Ebene (Schritt 2) kommt nur, wenn das Gate sie verlangt.
- **E4:** F1 ist empfohlene Belegung, kein Default. Settings-Zeile und Wiki: „Bind the same key as your mobiGlas (F1):
  opening it unlocks the overlay, closing it locks again.“ D132 hält fest, warum die T3.3-Ablehnung der Tastenheuristik
  hier nicht gilt (nur VR, E2 als Netz).
- **E5 (Hypothese fürs Gate):** Die Sichtbarkeit des Cursors hängt am Thread des Fensters unter dem Cursor. Über dem
  entsperrten Overlay zeichnet Windows deshalb den Cursor von CargoPlan.
- **B statt E2-Aus:** Verlässt der Cursor das Overlay, pausiert VR-Edit nur (gesperrt, solange er draußen ist). Es
  endet durch die Taste, durch eine VR-Trennung, durch `IsVrOn` aus oder durch ein ausgeblendetes Overlay. Damit bleibt
  eine mit dem mobiGlas geteilte Taste im Takt. Kein `MoveCursor` beim Einschalten.
- **Abhilfe Punkt 2:** Steht der Cursor über einem eigenen Fenster (`WindowFromPoint` + Prozess-ID, nur lesend), behält
  der Auto-Lock seinen letzten Wert. Sonst sieht er unseren eigenen sichtbaren Cursor, und das Overlay sperrt sich nach
  VR-Edit-Aus nicht wieder.
- **K1:** Der Desync-Fall gehört ins Gate. In VR: mobiGlas per F1 auf, VR-Edit an, mobiGlas per ESC zu, fliegen, den
  versteckten Cursor übers Overlay führen, klicken. Was dabei passiert, kommt als gemessener Satz ins D11-Addendum, dazu
  in die Wiki: „close the mobiGlas with the same key you opened it with“.
- **K2:** Das Terminal ist der Hauptfall. Gate zuerst am Terminal (Hull B, echte Lieferung abhaken, Kiste ziehen), dann
  am mobiGlas. Stört F1 am Terminal (es öffnet das mobiGlas darüber), empfiehlt die Wiki zusätzlich eine eigene Taste
  (Numpad).
- **Umsetzung der Abhilfe (Präzisierung in der Planphase, ratifiziert durch Freigabe):** „über dem Overlay“ prüft das
  Fensterrechteck (`GetWindowBounds` + `GetCursorPos`), nicht `WindowFromPoint`. Wie dieses ein durchklickbares
  Layered-Fenster behandelt, ist nicht dokumentiert (A3). Über dem Overlay in VR darf der Auto-Lock nur einrasten, nicht
  lösen (`AutoLockRule.Next`: `current || reading`). Grund: Nach VR-Edit-Aus kann `GetCursorInfo` bis zur nächsten
  Mausbewegung noch unseren Cursor melden, und das Overlay bliebe entsperrt. Am Desktop gilt die Regel nicht (sie
  braucht eine VR-Verbindung). Dazu kommt die Notice „VR edit: move the overlay into the game window …“, solange VR-Edit
  an ist und der Clip das Overlay verfehlt (Neu 1 aus 0b).

**Stand Schritt 1 (03.12.2026):** Rot: CS0117 (`HotkeyAction.EditVr` fehlt). Grün: 442/442 in den betroffenen Klassen
(`VrEditTests` 21, `AutoLockRuleTests` +6, `CursorStateMonitorTests` 10, Hotkey- und Session-Tests +4, Store- und XAML-Tests erweitert). Voll: App 2589/2589 (vorher 2548), Core 2543, Import 430, Ocr 34; Build 0 Warnungen.
Logzeile `VR: edit on|off` bei jedem Wechsel.

**Gate Schritt 1 (Martin, in VR, ohne `--data-dir`, mit `--log-lock`):** `editVr` auf F1 legen (Settings → VR).
1. **Terminal (K2):** Hull B, Frachtaufzug-Terminal offen, F1 → Overlay klickbar? Cursor im Overlay sichtbar (E5)?
   Echte Lieferung abhaken, **eine Kiste ziehen** (E3). Stört das mobiGlas, das F1 dabei öffnet?
2. **mobiGlas:** F1 auf → Overlay klickbar, Cursor sichtbar? Aus dem Overlay heraus und zurück (B: sperrt und gibt
   wieder frei)? F1 zu → sofort gesperrt?
3. **Desync (K1):** F1 mobiGlas auf, mit ESC schließen, fliegen, den versteckten Cursor übers Overlay führen, klicken.
   Was passiert? (Satz fürs D11-Addendum)
4. Löst ein Klick im Overlay auch eine Aktion im Spiel aus (Raw Input)? Stört es, dass SC den Cursor beim Wechsel
   sichtbar/versteckt in die Mitte setzt?
5. Ohne VR: F1 → Notice „VR edit needs VR on.“, am Desktop sonst alles wie v0.9.0.

**Gate 1 (03.12.2026, 17:04–17:06 MEZ): nicht bestanden.** F1 schaltet VR-Edit im Takt mit dem mobiGlas
(`Hotkey: F1 → editVr`, `VR: edit on/off`), aber beim Öffnen passierte nichts: Der Cursor stand während VR-Edit bei
y 1255–1439, das Overlay liegt bei y 348–1012. Er kam nie hinein. Meine Begründung für „kein `MoveCursor`“ in B („im
mobiGlas steht der Cursor, wo du hinschaust“) war falsch: In VR hat der Desktop-Cursor nichts mit dem Blick zu tun,
und er ist versteckt. Das kurze Entsperren beim Schließen ist SC selbst: Beim Schließen zeigt es etwa 1 s seinen Cursor
(`flags=0x1 hCursor=0x19D0DC7`), wie schon in 0b um 15:09:13. Das kommt nicht von D132.

**Plan nach Gate 1 (Freigabe 03.12.2026: Versetzen beim Einschalten plus Markierung):** Präzisierung in der Planphase,
ratifiziert durch Freigabe.
- VR-Edit an → `SetCursorPos` einmal auf die Mitte des Overlays (`OverlayViewModel.VrEditStarted`,
  `CursorStateMonitor.Middle`, Logzeile `VR: edit: cursor to (x,y)`). Nicht beim Aus, nicht bei Ablehnung, nicht bei
  einem Ende von selbst.
- Cyaner Rahmen `VrEditFrame` (`VrEditBrush` in App.xaml) über dem ganzen Overlay, solange VR-Edit an ist (auch
  pausiert), ohne Hit-Test. Gegenargument: Bei verlorenem Takt legt das Versetzen den versteckten Cursor im Flug genau
  aufs Overlay; der Rahmen zeigt den Zustand.
- Offen fürs Gate: Ob man nach dem Verlassen blind zurückfindet. Wenn nicht, ist der gezeichnete Cursor mit Randpfeil
  Schritt 2.

**Gate 2 (03.12.2026, 17:16–17:20 MEZ):** F1 → unlock → F1 → lock geht. Nach jedem `VR: edit on` folgt `edit: cursor to
(2773,672)`, danach liest der Monitor `flags=0x1 hCursor=0x10005` bei `autoLock=on`: Windows zeichnet unseren Pfeil, E5
stimmt. Kisten ziehen geht (E3). **Fehler:** F1 → unlock → ESC → unlock → F1 → lock (16:16:01 an, 16:16:38 ESC schließt
das mobiGlas, VR-Edit bleibt an, 16:16:41 F1 öffnet und schaltet aus): der Desync aus K1, gemessen. ESC schließt im
VR-mobiGlas immer das ganze mobiGlas, wie F1 (Martin). **Terminal:** Lauf 2 hat kein `F1 → editVr`, weil am Terminal
nur F benutzt wird, nie F1. Mein Gate-Schritt war falsch. **Das Terminal bleibt vorerst draußen (Martin)**, Backlog.

**Plan nach Gate 2 (Martin: „Erstmal das andere funktionierend bauen“):** Präzisierung in der Planphase, ratifiziert
durch Freigabe. `VrEditEscape` liest ESC wie einen Hotkey (Flanken des `HotkeyPoller`, keine Einstellung), nur mit SC
vorne und VR-Edit an, und ruft `EndVrEdit` (nur aus: kein Versetzen, keine Notice). Der Wiki-Satz „close the mobiGlas
with the key that opened it“ entfällt. Restrisiko: F1 mit CargoPlan vorne.

**Gate 3 (03.12.2026, ab 17:30 MEZ): bestanden (Martin: „alles erfolgreich“).** Log ab 16:31:32 UTC:
- F1 → unlock → F1 → lock, zweimal (16:31:41/44, 16:31:47/49): `edit on`, `cursor to (2773,672)`, `flags=0x1
  hCursor=0x10005 autoLock=on`, `edit off`.
- F1 → unlock → ESC → lock → F1 → unlock: `Hotkey: Esc → VR edit off` um 16:31:59 und 16:32:06, das nächste F1 schaltet
  wieder ein (16:32:03).
- Blind aus dem Overlay heraus und wieder hinein: geht. Ein Klick im Overlay löst nichts im Spiel aus (Martin).
- Nebenbefund: Beim Schließen des mobiGlas zeigt SC kurz seinen Cursor (`0x19D0DC7`, `0x49F0C1D`). Liegt der Cursor dabei
  auf dem Overlay, bleibt der Auto-Lock an (16:31:44.9, 16:31:49.9): Die Regel „über dem Overlay nur einrasten“ schließt
  das 1-s-Fenster aus Gate 1 dort mit.
- Nebenbefund: Mit VR verbunden und dem Cursor auf dem Overlay bleibt der Auto-Lock auch nach dem Wechsel zu einem
  anderen Programm an, bis der Cursor das Overlay verlässt (16:32:12 `process=Code … autoLock=on`, 16:32:16 aus). Am
  Desktop ohne VR gilt die Regel nicht.

**Abnahme K15 (Martin, 03.12.2026):** „Abnahme – du merge, ICH push“.

**Akzeptanz K15 (Abgleich mit Aufgabe und Plan):**
- [x] Schritt 0 und 0b gemessen, Befund mit Tabelle (Stopp nach Schritt 0, E1 aus 0b griff nicht).
- [x] D132: `editVr` (Default null, empfohlen F1 statt Numpad, E4), nur mit VR-Verbindung, sonst Notice; Ende per
  Taste, ESC, Trennung, VR aus, Ausblenden; kein `SetForegroundWindow`, Werkzeugfenster bleiben verborgen.
  Präzisierungen in der Planphase, ratifiziert durch Freigabe: Pause statt Aus beim Verlassen (B), kein eigener Cursor
  (E5 bestätigt), Versetzen einmal beim Einschalten, cyaner Rahmen, über dem Overlay in VR nur einrasten, ESC beendet.
- [x] Tests zuerst: Wahrheitstabelle Manual × Auto × VrEditing × über dem Overlay (`VrEditTests`), Trennung beendet,
  Hotkey ohne Verbindung setzt nur die Notice, ex-Style auf echtem HWND mit VR-Edit (`OverlayInputStylesTests`, drei
  Fälle), ESC (`VrEditEscapeTests`).
- [x] Gate in VR: mobiGlas auf → F1 → Cursor in der Brille → bedienen, Kiste ziehen (Gate 2) → F1 → zu, mehrfach;
  Desync gemessen (Gate 2) und mit ESC behoben (Gate 3); Klick löst nichts im Spiel aus.
- [x] Am Desktop ohne VR: F1 zeigt nur „VR edit needs VR on.“, sonst wie `main`. Nicht ausdrücklich geprüft, mit der
  Abnahme in Kauf genommen (Tests: `VrEditTests`, Regel nur mit VR-Verbindung).
- [x] Reiter wechseln in VR (Cargo | Plan). Nicht ausdrücklich geprüft, mit der Abnahme in Kauf genommen.
- Terminal: aus dem Umfang genommen (Martin), Backlog-Zeile.
- Doku: D132 mit Addendum, D11-, D97-Addenda, settings-format.md, CLAUDE.md. Die Wiki „VR mode“ folgt im
  Release-Textabgleich v0.9.1.

## Release v0.9.1 (Abschluss Backlog III, Branch `release/v0.9.1`)

Backlog III (K14, K15, D132) steht im [Archiv](docs/tasks-archive/backlog-iii.md); hier bleibt der Release bis zu seinem Abschluss.

### [x] Release v0.9.1

Muster [release-v0.9.0.md](docs/tasks-archive/release-v0.9.0.md), Branch `release/v0.9.1`: Textabgleich (README, Wiki
„VR mode“, „Settings“) → Release-Notes mit Freigabe durch Claude.ai (K14, K15, D132; Known issue Raw-Input-Klick, falls
das Gate ihn zeigt) → Tag → ZIP nachmessen (`check-portable.ps1`, Delta zu v0.9.0 plausibel) → Auto-Update v0.9.0 →
v0.9.1 auf `cargotest` → Wiki-Push. Archivierung K14/K15/Release nach `backlog-iii.md`.

**Befund vor dem Plan (03.12.2026):**
- `git log v0.9.0..main`: 11 Commits ohne Merges (K14, K15, 3 × T14.6-Nachlauf), 2 Merges (`2da4dd0` K14, `6af7d43`
  K15). `main` = `origin/main`, CI grün (Run 47152725762).
- Pin `ships-2026.11.2`, Latest im Shipdata-Repo `ships-2026.12` (01.12., 23:07 UTC). Inhaltlich neu nur `hy_n.json`
  „GAMA Hyūn“; `hyun.json` „GAMA Hyun“ (alter `source`-Zeitstempel) bleibt drin, gleicher `modelKey`, gleiche Racks.
  Alle anderen Dateien unterscheiden sich nur im `source`-Zeitstempel. Der Loader verwirft keinen doppelten `modelKey`
  (die IDs sind verschieden), die Schiffsliste zeigt den Hyun zweimal; v0.9.0 bekommt das schon über das Datenupdate.
- Dependabot-PR #37 (coverlet 10.1.0 → 10.1.1, nur Testprojekte) offen.
- Wiki-Klon `..\sc-cargoplan.wiki` fehlte, neu geklont (`master` = `6ab0cf8`).
- Raw-Input-Klick: Gate 3 K15 „Ein Klick im Overlay löst nichts im Spiel aus“ → kein Known issue.

**Präzisierung in der Planphase, ratifiziert durch Freigabe (03.12.2026, „Freigabe, mit diesen Entscheidungen“):**
Stufen wie T14.6: (1) Textabgleich und Archiv → Halt 1, (2) Notes mit lokalem Pack → Halt 2 (Claude.ai), (3) Draft-PR
nur für CI, Merge `--no-ff` lokal, Martin pusht und taggt, Release-Prüfung gegen die Downloads, Gates Auto-Update
v0.9.0 → v0.9.1 auf `cargotest` und VR-Edit-Smoke, (4) Wiki-Merge, Nachlauf.
- **E1** Kein Pin-Bump: Release = K14 + K15. Der Bump ist für das Duplikat irrelevant, `ships-2026.12.1` erreicht v0.9.0
  und v0.9.1 gleich über den Datenupdate-Check. Folgen außerhalb dieses Tasks: Shipdata-Session direkt nach dem Release
  (Ursache: Motherlode benennt den Slug um, Hyun → Hyūn, die Pipeline kennt kein „gleicher `modelKey`, neuer Dateiname =
  Umbenennung“; dann `ships-2026.12.1`); App-Backlog-Zeile mit Datum (Loader und doppelter `modelKey`).
- **E2** PR #37 nach dem Release; Release-Diff = genau zwei Sessions.
- **E3** Known issues: Terminal (mit dem, was stattdessen geht: ESC-Menü), Overlay im Spielfenster, „GAMA Hyun appears
  twice after the ships-2026.12 data update; the next data release removes the duplicate“. Raw-Input-Klick raus.
- **K1** Wiki-Text aus D132 und dem K15-Abschnitt, wie gebaut, nicht aus der Planhistorie; jedes Verhalten aus dem Code
  belegbar.

**Befund Stufe 1 (CC, 03.12.2026):**
- K1, Belege im Code: ESC = `VrEditEscape.Poll` (scharf nur mit VR-Edit an und `StarCitizen` vorne, nicht mit eigenem
  Fenster vorne) → `OverlayViewModel.EndVrEdit` (nur aus); `ToggleVrEdit` (ohne Verbindung nur Notice „VR edit needs VR
  on.“, an → `VrEditStarted` → Cursor in die Mitte); Ende auch bei `IsVrOn` aus, `IsOverlayHidden`, Trennung
  (`ApplyVrReport`); `IsLocked` (Manual gewinnt); Notice `VrEditOutOfReachText`; Label „Edit in VR on / off“, Hinweis
  `EditVrHint`; Rahmen `VrEditFrame`.
- **Rückweg auf v0.9.0, am Download von v0.9.0 gemessen** (leerer `--data-dir`): `hotkeys.editVr` gesetzt →
  `Settings not loaded, using defaults (The JSON property 'editVr' could not be mapped to any .NET member contained in
  type 'CargoPlan.App.Settings.HotkeySettings'.)`; `toolWindows` → `kept unknown section(s) "toolWindows" as they are`,
  keine Notice (= K14 E2). Deckt sich mit `settings-format.md`, das deshalb unverändert bleibt.
- Wiki-Branch `v0.9.1` (`6b8d204`, lokal): `VR-mode` (Einleitung, Hotkey-Zeile `editVr`, „Using it“ ohne die überholte
  F1-Zeile aus T14.5 G2, neuer Abschnitt „Edit in the mobiGlas (VR edit)“, Known issues Terminal, Spielfenster, Rückweg
  v0.9.0), `Preferences` (Lage der Werkzeugfenster, vier VR-Hotkeys), `Overlay-basics` (Hotkey-Zeile, Auto-Lock in VR,
  geteilte Tasten), `Troubleshooting` (Hyun, Block v0.9.1 mit Rückweg samt Fehlermeldung, Terminal, Spielfenster;
  Cursor-Zeile), `Installation-and-first-start` („Coming from v0.9.0“, Rückweg, Dateitabelle), `FAQ`, `Home`, `_Footer`
  (0.9.1). Link-Check 189 interne Links, 0 kaputt (Gegenprobe: 1 von 1 gemeldet).
- README: VR-Zeile mit VR-Edit, Known issues „VR edit is new in v0.9.1“ (Terminal, Spielfenster, Rückweg). Nexus:
  dieselben Zeilen, dazu Hyun; `$version` und Versionsbeispiel 0.9.1.
- Archiv (K11): Kopf von Backlog III, K14 und K15 nach `docs/tasks-archive/backlog-iii.md`, zeichengleich gegen
  `6af7d43` geprüft (302 Zeilen); Index-Zeile. Backlog-Zeile „doppelte Schiffsdatei“ mit Datum.
- **Zu E1, offen für Halt 1:** `modelKey` ist nicht eindeutig; im Pin teilen ihn legitime Varianten (4 × Carrack,
  3 × Mole, 2 × Valkyrie, 2 × Mustang Alpha). „Gleicher `modelKey` = Umbenennung“ (Pipeline) bzw. „neuere gewinnt“
  (Loader) würde Varianten löschen. Vorschlag in der Backlog-Zeile: `modelKey` plus Name ohne Diakritika.

**Halt 1 abgenommen (Martin, 03.12.2026)** mit:
- **H1** Rückweg auf v0.9.0 als vierte Known-issue-Zeile der Notes, mit „Clear editVr first“ (gemessen am Download).
- **H2** Kriterium für eine doppelte Schiffsdatei: `modelKey` plus normalisierter Name (Diakritika weg, Groß/Klein,
  Leerzeichen); Termin 17.12. Auflagen für die Shipdata-Session: zuerst prüfen, ob der Motherlode-Export neben dem Slug
  eine stabile Id führt (dann ist sie der Schlüssel, der Namensvergleich nur Rückfall); eine erkannte Umbenennung meldet
  und stoppt die Pipeline, statt still zu löschen (Muster „override obsolete“, T12.6b).
- **H3** Hyun nicht ins README; die Troubleshooting-Zeile im Wiki fällt nach dem Datenfix, Termin an der Shipdata-Session.
- **H4** Die entfernte F1-Zeile war eine Annahme aus T14.5, die neue Aussage ist die 0b-Messung.
- **H5** „Cyan frame while you fly → Esc“ wird im VR-Smoke der Stufe 3 gefahren: VR-Edit an, mobiGlas zu, fliegen,
  ESC → Rahmen weg. Fällt es durch, ändert sich der Satz, nicht der Code.

**Befund Stufe 2 (CC, 03.12.2026):**
- Lokaler Pack auf `release/v0.9.1` (`publish.ps1 -Version 0.9.1 -DeltaBase github`): `Delta base:
  CargoPlan-0.9.0-full.nupkg`, 16 Dateien gepatcht, 380 gleich, 0 neu; Delta 709 768 B (**0,71 MB**); Layout-Check
  passed (394 Dateien in `current\`, 110 Schiffsdateien `ships-2026.11.2`, 5 PDBs, Version 0.9.1). ZIP 104 805 142 B
  (99,9 MiB) gegen v0.9.0 104 794 406 B: **+10 736 B**.
- **Blocker Linux-Tarball:** `tar.exe: Error reading archive …\cli.mtree: Can't parse line 2`, Tarball 29 B. Ursache:
  heute (03.12.) vier Windows-Updates (KB5132688, KB5132061, KB5121794, KB5127694); das lokale `tar.exe` ist bsdtar /
  libarchive 3.8.1 und lehnt CRLF in der mtree-Liste ab. `publish.ps1` schreibt sie mit `WriteAllLines` (CRLF unter
  Windows). Gegenprobe im Scratch: dieselbe Liste mit LF Exit 0, mit CRLF Exit 1; mit und ohne `time` gleich. Die CI
  (`windows-latest`) packt heute noch fehlerfrei (Run 47152725762, „Tarball check … passed“), bricht aber, sobald
  ihre Runner das Update bekommen.
- Notes `docs/release-notes/v0.9.1.md`, Aufbau v0.9.0: Headline · Updating · New: VR edit · Changed (Werkzeugfenster) ·
  Files · Size · Known issues (vier neue, dann die gültigen aus v0.9.0; Cursor-Zeile ohne die T14.5-Annahme zu F1) · Fuß
  unverändert. Link-Check: 6 externe URLs 200, 4 Wiki-Anker gegen den Branch `v0.9.1`.

**Notes freigegeben (Halt 2, 03.12.2026, Claude.ai) mit K1–K3, sprachlich Z. 2 und Z. 23 übernommen:**
- **K1** Rückweg-Zeile: Claude.ai nahm eine Notice „section toolWindows is unknown … did you mean …?“ an. **Gegenbefund
  (CC):** v0.9.0 zeigt keine Notice, nur die Logzeile `kept unknown section(s) "toolWindows" as they are` (K14 E2, Test
  `A_kept_section_named_like_none_gets_no_line("toolWindows")`: Abstand zu `toolWindowTheme` 5 > `MisspeltDistance` 2;
  heute am v0.9.0-Download gemessen). Satz deshalb: „v0.9.0 keeps it untouched, with one line in its log and no notice,
  and opens them as before“, nicht der vorgeschlagene. Martin bestätigt oder verwirft an Halt 3.
- **K2** Terminal-Zeile: F1 am Terminal war **nicht** im Gate (K15 Gate 2: am Terminal nur F). Neuer Smoke-Schritt
  in Stufe 3, bevor der Satz steht: am Frachtaufzug-Terminal F1 drücken: öffnet sich das mobiGlas, schaltet VR-Edit,
  ist das Overlay klickbar? Der Satz folgt dem Ergebnis.
- **K3** ESC-Satz („Esc closes the mobiGlas too, and ends VR edit with it“) und Wiki „Cyan frame while you fly“ unter
  Vorbehalt bis zum Smoke (H5); fällt er durch, wird die Zeile gestrichen, nicht der Code geändert.
- **Blocker:** B20 vor dem Tag (Martin): Fix `fix/b20-mtree-lf` ab `main`, Wächter gegen `\r` unabhängig von der
  tar-Version, Lehre in TASKS.md; publish.ps1 ist Build, nicht App, E2 bleibt.

**Nach B20 (CC, 03.12.2026):** B20 abgenommen und `--no-ff` nach `main` (`43602ae`), `main` in `release/v0.9.1`
(`7aaecb8`). Pack neu mit `-DeltaBase github`: 16 gepatcht, 380 gleich; Delta 709 580 B (0,71 MB), ZIP 104 805 151 B,
Full 104 849 162 B; Layout-Check passed; Tarball-Check passed (328 Dateien, 66 679 296 B). Notes unverändert richtig
(≈ 0,7 MB, ≈ 100 MB). CLAUDE.md (Distribution): v0.9.1 99,9 MiB (+10 KB), Delta von v0.9.0 0,71 MB, Stand v0.9.1.

**Vollständigkeit `git log --no-merges v0.9.0..main` (11 Commits) → Abschnitt der Notes:**

| Commits | Inhalt | In den Notes |
|---|---|---|
| `548ef40`, `35dd8b5`, `4386f85` | T14.6: Nachlauf v0.9.0 | nein (betrifft v0.9.0) |
| `49353a1` | K14: Werkzeugfenster merken ihre Lage (`toolWindows`) | Changed; Files; Known issue Rückweg (Satz „no problem“) |
| `b03fc3f` | K14: Abnahme | nein |
| `d4e832b`, `7fc63fc` | K15: `--log-lock` (Entwickler-Schalter, Schritt 0/0b) | nein (Dev-Schalter) |
| `95b0360`, `dbc9960` | K15: Befunde Schritt 0/0b | nein; Known issues Terminal, Spielfenster stützen sich darauf |
| `bb73a12`, `453fde5`, `fc53928` | K15: `editVr`, Versetzen + Rahmen, ESC (D132) | New: VR edit; Files; Known issues |
| `84cb1ab`, `7075ff3` | K15: Gate 3, Abnahme | nein |

**Stufe 3 (CC, 03.12.2026):** Draft-PR #39 nur für CI (Run 47162497343 success, alle drei Jobs); DoD im sauberen
Worktree `..\sc-cargoplan-rel091` auf `fb57761`: Build `0 Warnung(en)`, `dotnet format --verify-no-changes` Exit 0,
Tests 5609/5609 (Import 430, Ocr 34, App 2602, Core 2543). Merge `--no-ff` nach `main` (`8813121`), Pack auf dem Merge
grün (Delta 709 731 B, ZIP 104 805 220 B). Martin hat `main` gepusht und `v0.9.1` getaggt; PR #39 steht auf „merged“.

**Release-Prüfung (CC, 03.12.2026)**, alle Assets frisch in einen leeren Ordner geladen:

| Prüfung | Soll | Ist |
|---|---|---|
| CI auf `main` (Merge-Push) | grün | Run 47166407987 success |
| Workflow „Release“ | grün | Run 47167945879 success auf `8813121` |
| Tag | auf dem Merge | `v0.9.1` annotiert („v0.9.1 - VR edit“), zeigt auf `8813121` = `origin/main` |
| Release | Latest, kein Pre-Release, kein Draft | `isPrerelease false`, `isDraft false`, `releases/latest` = `v0.9.1`, 17:59:54 UTC |
| Body | = `docs/release-notes/v0.9.1.md` | zeichengleich nach CRLF→LF (8 071 Zeichen) |
| Assets | 7 | ZIP 104 805 136, `.sha256` 98, Full 104 849 147, Delta 704 711, Feed 734, Tarball 66 680 724, `.sha256` 107 |
| SHA256 ZIP / Tarball | = `.sha256` | beide gleich |
| `releases.win.json` | 0.9.1 voll + Delta, Size/SHA1/SHA256 = Asset | alle gleich; dazu `Full 0.9.0` 104 838 417 = Asset von v0.9.0 |
| `check-portable.ps1` gegen den Download | passed | `passed (394 files in current\, 110 ship files of ships-2026.11.2, 5 PDBs, version 0.9.1)` |
| `check-cli-tarball.ps1` gegen den Download | passed | `passed (328 files in SC-CargoPlan-Cli/, 110 ship files of ships-2026.11.2, CargoPlan.Cli executable, version 0.9.1)`; der Tarball der CI ist mit B20 gebaut |
| ZIP-Wurzel | `SC-CargoPlan.exe`, `Update.exe`, `.portable`, `current\` | genau diese |
| Runtime (B7) | = lokales Pack | 10.0.15 (App und Cli), `coreclr.dll` 10.0.1526.53008 beide |
| Cli-Version | `0.9.1+8813121…` | `0.9.1+88131216f7970d7285f86a86434ef6c51e4d9592`; `ships --version` mit leerem Datenordner `ships-2026.11.2 (baseline)` |
| OpenVR im ZIP | byte-gleich mit v0.9.0 | `openvr_api.dll` SHA256 `BAB8AC6E…` = v0.9.0; `openvr\LICENSE.txt`, `Microsoft.Windows.SDK.NET.dll`, `WinRT.Runtime.dll` da |
| Erster Frame gegen v0.9.0 | unverändert, keiner über 1 s | abwechselnd, je leerer `--data-dir`, aus den Downloads, 5 Paare: v0.9.0 768/751/743/744/742 → **744 ms**, v0.9.1 914/742/751/734/740 → **742 ms**; kein Lauf über 1 s (Backlog-Auslöser nicht erreicht) |
| Größe | ≈ v0.9.0, Delta ≈ 0,7 MB | ZIP +10 730 B gegen v0.9.0; Delta 0,70 MB (Notes „≈ 0.7 MB“, „about 100 MB“ stimmen) |
| Wiki | live nach Push | `master` `0b3b82d` lokal (`--no-ff` aus `v0.9.1`), Link-Check 189 interne Links, 0 kaputt; Push Martin |

**Offen für Halt 3 (Martin):** Gates Auto-Update v0.9.0 → v0.9.1 auf `cargotest`, VR-Smoke ESC im Flug (H5, K3) und
F1 am Frachtaufzug-Terminal (K2); K1-Gegenbefund (keine Notice bei `toolWindows`) bestätigen oder verwerfen.

**Halt 3 (Martin, 03.12.2026):** „gepusht, Wiki auch – Gates alle grün, du den rest“. `main` mit `6102cde` und Wiki
`master` mit `0b3b82d` live.

| Gate | Ergebnis |
|---|---|
| Auto-Update v0.9.0 → v0.9.1 auf `cargotest` | **bestanden** (Martin) |
| VR-Smoke: VR-Edit an, mobiGlas zu, fliegen, ESC → Rahmen weg (H5, K3) | **bestanden** (Martin); Notes-Zeile „Esc closes the mobiGlas too, and ends VR edit with it“ und Wiki „Cyan frame while you fly“ bleiben |
| F1 am Frachtaufzug-Terminal (K2) | **bestanden** (Martin), gelesen als: die Terminal-Zeile stimmt wie veröffentlicht (README, Notes, Wiki, Nexus unverändert) |
| K1-Gegenbefund (keine Notice bei `toolWindows`) | ohne Einwand; der gemessene Satz bleibt |

**Nachlauf (CC, 03.12.2026):** DoD-Worktree `..\sc-cargoplan-rel091` entfernt; gemergte Branches `release/v0.9.1` und
`fix/b20-mtree-lf` lokal und remote gelöscht, Wiki-Branch `v0.9.1` gelöscht; `spike/k15-lock-log` bleibt (Beleg).
Release-Abschnitt und B20 wortgleich nach `backlog-iii.md`, Index-Zeile erweitert. Folgen außerhalb: Shipdata-Session
(`ships-2026.12.1`, Auflagen H2), danach die Wiki-Zeile „GAMA Hyun“ entfernen (H3); PR #37 (coverlet) nach dem Release
(E2); Backlog-Zeile Loader-Duplikat bis 17.12.2026.

**Akzeptanz (Task-Text):**
- [x] Textabgleich README, Wiki „VR mode“, „Preferences“ (die Seite „Settings“ heißt im Wiki so) und weitere Seiten
  (Befund Stufe 1), Wiki live (`0b3b82d`)
- [x] Release-Notes freigegeben durch Claude.ai (Halt 2, K1–K3); Raw-Input-Klick kein Known issue (Gate 3 K15)
- [x] Tag `v0.9.1` auf dem Merge, ZIP nachgemessen (`check-portable.ps1` passed, Delta 0,70 MB zu v0.9.0 plausibel)
- [x] Auto-Update v0.9.0 → v0.9.1 auf `cargotest` (Martin)
- [x] Archivierung K14/K15 (Stufe 1) und Release mit B20 (Nachlauf) nach `backlog-iii.md`

## Bugfix B20 – mtree-Liste mit LF (03.12.2026, Branch `fix/b20-mtree-lf` ab `main`)

### [x] B20 Linux-Tarball scheitert mit libarchive 3.8.1

**Warum:** Der lokale Pack für v0.9.1 brach ab: `tar.exe: Error reading archive …\cli.mtree: Can't parse line 2`,
Tarball 29 B. Seit den Windows-Updates vom 03.12.2026 ist `tar.exe` bsdtar / libarchive 3.8.1 und lehnt CRLF in der
mtree-Liste ab; `publish.ps1` schrieb sie mit `WriteAllLines`. Die CI-Runner packen noch, ein gepatchter Runner
würde den Tag-Lauf mit leerem Tarball beenden (Befund Release v0.9.1, Stufe 2). Blocker vor dem Tag (Martin).
- Liste mit LF schreiben; danach Wächter: enthält die Datei ein `\r`, bricht `publish.ps1` mit Meldung ab (Auflage
  Martin: schlägt auf jeder tar-Version an).
- A2-Sweep über `build/`, `tools/`, Workflows: nur diese Stelle nutzt das Plattform-Zeilenende; `.sha256` und
  `.ship-data/current` schreiben schon `` `n ``, `>> $env:GITHUB_ENV` liest GitHub selbst.

**Akzeptanz:** lokaler Pack mit „Tarball check … passed“ (vorher rot), Gegenprobe des Wächters (CRLF wirft, LF still),
CI grün auf `ubuntu-latest`, `windows-latest` und „Linux CLI from the release tarball“, der lokale Tarball startet unter
WSL ohne `chmod`; Merge `--no-ff` nach `main` nach Martins Abnahme.

**Abnahme (Martin, 03.12.2026):** „B20 Abnahme, merge nach main“.
- [x] Lokaler Pack vorher rot (`Can't parse line 2`, 29 B), nachher `Tarball check: … passed (328 files in
  SC-CargoPlan-Cli/, 110 ship files of ships-2026.11.2, CargoPlan.Cli executable, version 0.9.1)`, 66 679 332 B.
- [x] Wächter: CRLF-Liste wirft, LF-Liste still (Scratch).
- [x] CI Run 47161020365 (Draft-PR #38): `windows-latest`, `ubuntu-latest`, „Linux CLI from the release tarball“
  success.
- [ ] WSL-Start: **nicht gefahren**, WSL ist auf dieser Maschine nicht installiert. Ersatz: `check-cli-tarball.ps1`
  prüft den Modus 0755 von `CargoPlan.Cli`, und der CI-Job „Linux CLI from the release tarball“ entpackt und startet
  den Tarball auf `ubuntu-latest` (success). Mit der Abnahme in Kauf genommen.
