# SC-CargoPlan – VR-Modus: Erkenntnisse & Design

Stand: 27. November 2026 (Alpha 4.10.x, Martins Kette Luma Ultra ← VRto3D ← SteamVR ← SC/OpenXR). Grundlage: Versuch mit
Desktop+ am 26.11. und Spike S14.0 am 27.11. (Befund in [`phase-14-vr.md`](../tasks-archive/phase-14-vr.md), Abschnitt „S14.0 VR-Spike“; die
Belege aus `evidence\` sind nach der Abnahme verloren gegangen, es zählt der Befund). **D-Einträge gehen vor**, vor allem
[D131](../decisions.md).

## 0. Invarianten (Design-Leitplanken)

1. **Das Desktop-Fenster bleibt unverändert.** Das Overlay sieht aus und wird bedient wie heute; VR ist ein Spiegel.
2. **Kein neuer Pflichtschritt.** Laden, Abhaken, F3 laufen wie heute; wer kein VR hat, merkt nichts.
3. **VR aus = heutiges Verhalten.** `vr` fehlt in settings.json → aus; keine OpenVR-DLL geladen, kein Thread, kein
   Overlay.
4. **CargoPlan startet SteamVR nie** (`VRApplication_Background`) und macht keinen Netzzugriff.
5. **Nichts im Spielprozess** (EAC): CargoPlan ist ein eigener Prozess, der per IPC mit `vrserver` spricht.

## 1. Zielbild

Der Hauler sitzt in VR am Frachtaufzug und sieht den Ladeplan als flaches Fenster rechts neben dem Blick (Default 30°,
1,2 m, 0,5 m breit; seit dem Gate T14.5 28°, 1,45 m, 0,6 m breit, 1° hoch, 0,1 m über Augenhöhe). Wo er ihn haben will, legt er per Taste fest: Place-Taste halten, hinschauen, loslassen; Recenter
auf Numpad 5 holt ihn dorthin zurück (T14.3b). Die Lage gilt relativ zu seinem Kopf, nicht zum Ursprung des Raums. Bedient wird am Desktop-Fenster: ESC-Menü in SC, die Maus
auf dem gespiegelten Fenster, der Cursor ist im VR-Bild zu sehen.

## 2. Spike-Befunde

### 2.1 Desktop+ (Phase-Start, Martin, 26.11., Desktop+ 0,5 m, Graphics Capture)

Das Overlay war in der Brille sichtbar, der Scan lief über den Monitor-Mirror. SCs Recenter verschiebt nur den Space des
Spiels, das Desktop+-Overlay bleibt stehen. Die Befunde sind nicht entscheidungstragend; sie haben gezeigt, dass ein
gespiegeltes Fenster in Martins Kette ankommt.

### 2.2 S14.0 (27.11.)

Gate-Tabellen, G2/G3-Messungen und offene Punkte stehen im Befund ([`phase-14-vr.md`](../tasks-archive/phase-14-vr.md),
Abschnitt „S14.0 VR-Spike“). Hier nur die Kernaussagen:

| Gate | Kernaussage |
|---|---|
| G1 | sichtbar in beiden Augen über SC; Rot/Blau vertauscht, mit Tausch richtig; kein EAC-Hinweis |
| G2 | Pfad b 8,2 / 13 ms auf dem VR-Thread, 12,8 Hz; Pfad a 76 ms auf dem UI-Thread → raus |
| G3 | über dem Spiel kein Mehr an späten Frames (`vr@15` 11,5 % gegen `hull_c` 14,2 %), aber ≈ 10 % Takt |
| G4 | Recenter per Numpad 5 (`VK_NUMPAD5` / `VK_CLEAR`), Formel in D131 |
| G5 | Color-Key aus dem Fensterhintergrund, 91,9 % der Pixel transparent |
| G6 | SteamVR fehlt / endet / DLL fehlt: App läuft weiter; Quit ignoriert → SteamVR beendet die App nach 5,1 s |
| G7 | F3 mit laufendem Feed: zwei Scans `Added`, ein Feed-Takt ausgelassen |
| G8 | 392 Dateien, Delta 1,10 MB |

Zwei Befunde aus der Durchführung prägen die Architektur: `SetOverlayRaw` ist **asynchron** (`VREvent_ImageLoaded` auf
der Overlay-Queue), und **ein Overlay allein flackert** bei jedem Texturtausch – daher der Double-Buffer.

## 3. Architektur

### 3.1 Bausteine (App, `src/CargoPlan.App/Vr/`)

| Baustein | Aufgabe |
|---|---|
| `OpenVR/` | Valves `openvr_api.cs`, `openvr_api.dll`, `LICENSE` v2.15.6, byte-gleich (`-text`, `generated_code`) |
| `OpenVrSession` | Init als Background, Event-Schleife (`PollNextEvent`, `PollNextOverlayEvent`), Quit, Shutdown, Reconnect |
| `VrOverlayHost` | zwei Overlays (Double-Buffer), Breite, Alpha, Transform, Flip nach `ImageLoaded` |
| Feed | `PrintWindow PW_RENDERFULLCONTENT`, Rot/Blau-Tausch, Color-Key, Cursor, Dirty-Signal, ≤ 15 Hz |
| Placement | Kopf-Pose → Transform (reine Mathematik, testbar ohne SteamVR) |

Core bleibt frei von VR (Kernregel); die Transform-Mathematik liegt in der App, weil nur die App sie braucht (A4).

### 3.2 Thread-Modell

- **UI-Thread:** rendert das Fenster wie heute und setzt nur ein **Dirty-Signal**, wenn sich das Bild ändert (nicht
  `CompositionTarget.Rendering`, das feuert mit einem Handler jeden Frame). Er ruft OpenVR nie auf.
- **Aufnahme-Thread:** nimmt bei Dirty höchstens mit 15 Hz per `PrintWindow` auf, tauscht die Kanäle, setzt den Key,
  zeichnet den Cursor ein und reicht das fertige Bild weiter. Er ruft OpenVR nie auf.
- **VR-Thread:** besitzt jeden OpenVR-Aufruf. Er pollt Events (`PollNextEvent`, `PollNextOverlayEvent`), lädt das
  jeweils neueste Bild ins verborgene Overlay hoch und flippt nach `ImageLoaded`; ein Bild, das während eines offenen
  Uploads kommt, ersetzt das wartende (im Spike `skip.pending`).
- **Warum zwei Threads (T14.0-Befund):** `PrintWindow` wartet auf den UI-Thread (`WM_PRINT`; im Spike 511 und 1 555 ms
  beim Start). Hätte der VR-Thread die Aufnahme, hielte ein hängender UI-Thread auch `VREvent_Quit` fest, und SteamVR
  beendet die App nach ≈ 5 s. So hält ein hängender UI-Thread höchstens den Aufnahme-Thread; der VR-Thread quittiert
  den Quit sofort (Ziel < 1 s). Der Spike hatte einen Thread für beides.

### 3.3 Sequenzen

**Toggle an:**
1. Prüfen, ob `openvr_api.dll` geladen werden kann; fehlt sie → Notice, VR bleibt aus.
2. `VR_Init(VRApplication_Background)`; `Init_NoServerForBackgroundApp` → Notice „SteamVR is not running“, VR bleibt
   aus (kein Retry-Takt, nur erneutes Toggle).
3. Zwei Overlays anlegen; `KeyInUse` → Notice (zweite Instanz), Shutdown.
4. Recenter (unten); Feed starten.

**Recenter** (beim Connect, Taste `recenterVr`, `VREvent_SeatedZeroPoseReset`; T14.3b):
1. HMD-Pose in `TrackingUniverseSeated` lesen, `headYaw = atan2(m2, m10)`, Kopfposition.
2. Referenz-Yaw := `headYaw` (lebt nur in der Sitzung).
3. `overlayYaw = Referenz − userYaw`, `R = Ry(overlayYaw) · Rx(pitch)`, `t = R · (0, 0, −distance) + (0, height, 0) +
   Kopfposition` (positiver Pitch hebt das Overlay auf dem Bogen und kippt es zum Kopf; bei Pitch 0 die Formel aus D131).
4. Transform auf beide Overlays; im Log Ursache, Kopfposition, roher HMD-Yaw und gesetzter Overlay-Yaw.

**Place** (Taste `placeVr` halten; T14.3b, K1 der Freigabe):
1. Drücken: Place-Modus an. Solange gehalten, setzt jeder Poll die Transform aus der aktuellen Pose: kopffest geradeaus
   in `distanceMeters` mit `heightMeters` (Kopf-Yaw und Kopf-Pitch, User-Yaw und -Pitch 0).
2. Loslassen: `yawDegrees` := Drehung von der Referenz nach rechts (OpenVR: Referenz − Kopf-Yaw, auf ±180° normiert),
   `pitchDegrees` := Kopf-Pitch `asin(−m6)`, beide auf die Bereiche aus T14.3a geklemmt; Transform anwenden (das Overlay
   bleibt, wo es gehalten wurde), Offset in der Sitzung behalten und per `ChangeVr` speichern.
3. Ein Recenter oder Reset während des Haltens verschiebt nur die Referenz; ein Disconnect beendet den Modus ohne
   Speichern; Loslassen ohne Drücken tut nichts.
4. T14.4: der Button „Place in 3 s“ im Settings-Fenster: Schritt 1 beim Klick (das Overlay folgt dem Kopf, das einzige
   Zeichen in der Brille, das Settings-Fenster wird nicht gespiegelt), nach 3 s Schritt 2 mit der Pose am Ende.

**Settings-Fenster (T14.4):** jede Änderung im Abschnitt „VR“ wirkt sofort: `SettingsSession.VrChanged` → `VrMirror.Configure`
→ Wunsch an den VR-Thread; verbunden setzt er Breite, Alpha und die Lage aus dem Referenz-Yaw und der Kopfposition von
jetzt (kein Recenter), beim Halten nur den Offset; getrennt merkt er ihn für den nächsten Connect.

**`VREvent_SeatedZeroPoseReset`:** Recenter mit der neuen Pose. Grund: unter VRto3D steht der Kopf nach dem Connect auf
y = 1,5 m, 13–18 s später kommt der Reset und setzt ihn auf (0, 0, 0), Yaw 0. `StandingZeroPoseReset` nur ins Log.

**Scan (F3):** solange die Scan-Aufnahme unsere Fenster cloakt (D100), lässt der Feed den Takt aus.

**Quit (`VREvent_Quit`) / Toggle aus:**
1. Feed anhalten, keine neue Aufnahme.
2. `AcknowledgeQuit_Exiting` (nur bei Quit), Overlays zerstören, `VR_Shutdown` – alles auf dem VR-Thread.
3. VR-Thread endet, die App läuft weiter; ein späteres Toggle verbindet im selben Prozess neu.

## 4. Grenzen und Known issues

- **Color-Key:** Inhalt in exakt der Hintergrundfarbe des Fensters wird in VR durchsichtig („content in the exact
  background color turns see-through in VR“). Kantenglättung bleibt deckend (8,1 % der Pixel in G5); Toleranz ±1 je
  Kanal prüft T14.2.
- **4096 px:** `SetOverlayRaw` lehnt eine Kante über 4096 px ab (`InvalidParameter`). Ein größeres Fenster bekommt eine
  Notice (verkleinern oder ablehnen entscheidet T14.2).
- **Takt:** über dem Spiel ≈ 10 % weniger fps mit Feed (53,5–56,4 gegen 57,0–61,4 fps in S14.0), am Desktop ein halber
  später Frame je Aufnahme. Kippt es, kommt Pfad c (Backlog, D3D11-Textur).
- **VRto3D-Piepton:** „No profile found for App SC-CargoPlan.exe“ mit Piepton bei jedem Fokuswechsel auf CargoPlan.
  Abhilfe: Profil `SC-CargoPlan.exe_config.json` neben dem StarCitizen-Profil oder den Hinweis in VRto3D abschalten
  (Wiki, T14.6). Ursache nicht belegt (vermutlich VRto3Ds Profilsuche).
- **Downgrade:** v0.8.0 kennt `vr` nicht und startet mit Defaults (`UnmappedMemberHandling.Disallow`); erst ab der
  Reader-Toleranz (T14.3a) hält eine Version fremde Abschnitte.
- **Zweite Instanz:** nur eine kann die Overlay-Schlüssel halten; die zweite meldet `KeyInUse`.

## 5. Offen

1. **Wer löst `SeatedZeroPoseReset` 13–18 s nach dem Connect aus** (Luma-Bridge, Desktop+)? Das Design hängt nicht davon
   ab: T14.3b reagiert auf das Event, statt auf ein Timing zu hoffen.

## 6. Endstand (01.12.2026, Release v0.9.0, Tag `v0.9.0` auf `2503263`)

- **Gebaut:** T14.1 Sitzung, Quit, Reconnect · T14.2 Feed · T14.3a `vr` in settings.json, Reader hält fremde Abschnitte
  (D105-Addendum) · T14.3b Hotkeys, Recenter, Place, Numpad ohne Modifier · T14.4 Abschnitt „VR“ · T14.5 Gate im Spiel,
  neue Defaults (28° / 1° / 1,45 m / 0,10 m / 0,60 m / 100 %) · S14.7 + T14.7a WGC-Feed, Re-Init gegen VRto3Ds Freeze.
- **Wo der Entwurf überholt ist:** Pfad b (`PrintWindow`, Aufnahme-Thread, Color-Key, Rot/Blau-Tausch, Double-Buffer,
  `RenderSignal`, Scan-Pause) → Pfad c: Windows.Graphics.Capture, D3D11-Textur per `SetOverlayTexture`, ein Overlay, ein
  VR-Thread (D131-Addendum T14.7a). Damit entfallen die Known issues Color-Key und Takt aus §4 (T14.7a: +0,3 pp über dem
  Spiel); VR nur ab Windows 11 (Rahmen abschaltbar ab 20348).
- **Offen 1 geklärt:** den Reset löst **VRto3D** aus (`auto_focus` ≈ 12 s nach dem Connect); VRto3D hält jeden
  OpenVR-Client außerhalb seiner hartkodierten Skip-Liste für die App, sucht das Profil `CargoPlan.App.exe_config.json`
  (nicht `SC-CargoPlan.exe…`) und pausiert beim Trennen seinen Renderer (Freeze) – Abhilfe Re-Init beim Trennen;
  Issue beim Entwickler: [oneup03/VRto3DLib#4](https://github.com/oneup03/VRto3DLib/issues/4).
- **Known issues für Spieler:** Wiki-Seite [VR mode](https://github.com/MRiediger/sc-cargoplan/wiki/VR-mode) und
  Release-Notes v0.9.0.
- Zahlen, Gates und Präzisierungen je Task: [`phase-14-vr.md`](../tasks-archive/phase-14-vr.md); Release-Protokoll
  [`release-v0.9.0.md`](../tasks-archive/release-v0.9.0.md).
