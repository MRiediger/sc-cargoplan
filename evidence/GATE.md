# S14.7 – Halt 1 (Ablauf für Martin)

PowerShell im Ordner `..\sc-cargoplan-s147-run`.
Build `spike\` = `spike/s14-7-wgc` b04f01b (Release): `SetOverlayTexture` mit ColorSpace Gamma (Default, umschaltbar mit `-Color`), `IsPremultiplied` an. Kein Lauf berührt dein Profil: jeder hat einen eigenen `--data-dir`
(`data-vr` = Kopie deines Profils mit deinem Plan von heute früh, Holo 6 %, VR an, deine VR-Lage).
Vorher: **keine CargoPlan-Instanz offen** (auch nicht der `feat/p14-vr`-Build: zweite Instanz = `KeyInUse`), SteamVR mit Luma über VRto3D (läuft schon, von CC gestartet), SC läuft.

## A – G2 Frame-Zeit über dem Spiel – **übersprungen (Martin, 01.12.)**; Desktop-Runde und T14.7a-Gate (`t145.ps1 -G3`) tragen die Zahl

1. SC in den Vordergrund, Brille auf.
2. `.\s147.ps1 -G2` – 5 Runden `hull_c` / `vr_printwindow` / `vr_wgc`, je 30 s. Maus und Tastatur in Ruhe lassen.
3. Die letzten vier Zeilen an CC. Regel E1 wie T14.5 (je Zeile gegen `hull_c`).

## B – Brille: Bild (WGC)

Vorab belegt (CC, Log, 30.11.): GPU-Kopie und WGC-Frame **Format 87 = `DXGI_FORMAT_B8G8R8A8_UNORM`** (nicht `_SRGB` 91,
nicht `_TYPELESS` 90); `Texture_t` ist Valves Struct aus der Binding, Größe 16, Offsets handle 0 / eType 8 /
eColorSpace 12 (= C-Layout void* + 2 × enum); `IsPremultiplied` gesetzt und von SteamVR zurückgelesen: True.

1. ~~Gegenprobe Gamma / Auto / Linear~~ **erledigt (30.11., Log + openvr.h v2.15.6):** Gamma und Auto sehen gleich aus,
   weil Auto bei 8-Bit-Formaten als Gamma gilt (openvr.h Z. 153). Linear lehnt SteamVR bei `B8G8R8A8_UNORM` mit
   `InvalidTexture` ab: 64 Fehler, 0 Uploads in drei Läufen (18:16:43, 18:17:00, 18:17:34). SteamVR liest das Feld
   also (Offset 12 stimmt); bei Linear kam gar kein WGC-Bild in die Brille.
   **Martin (01.12.):** Gamma und Auto beide richtig; der helle Eindruck kam von der Brille auf 100 % Helligkeit
   (Bedienfehler), nicht vom Farbraum. **B bestanden** (Martin).
2. `.\s147.ps1 -Look -PrintWindow` gegen `.\s147.ps1 -Look` über derselben Stelle: gleich hell oder ist nur WGC heller?
3. **Erst danach Helligkeit:** in der Brille **Overlay-Weiß gegen Spiel-Weiß** (weiße Schrift im Overlay neben weißer
   Schrift/UI im Spiel), nicht gegen den Mirror am Monitor (anderes Display). Gleich hell? Dann Holo 6 % über einer
   dunklen Stelle: blass, kein schwarzer Block?
4. **Farben:** rot/blau richtig (kein Tausch)?
5. **Erst danach Single/Double:** Maus übers Overlay, Buttons hovern – flackert es mit `-Look`? Dann `-Look -Single`.
6. Optional `.\s147.ps1 -Look -PrintWindow` (heutiger Stand) zum Vergleich.

## C – G5 gelber Rahmen

Während B am Desktop: ist um das Overlay ein **gelber Rahmen** zu sehen (Windows-Capture-Rahmen)? Erwartet: nein.
**Martin (01.12.): kein gelber Rahmen – bestanden.**

## D – G7 Freeze und Profil (mit SC, E1)

**Ergebnis Martin (01.12.):** Profil während CargoPlan verbunden: `Cargoplan.App.exe_config.json`, Depth 0,1, Conv 1
(aus dem Kopf); `-Look -Keep` hebt den Freeze auf (App-Connect); Schließen = Freeze **und die Maus läuft nicht mehr
flüssig, bis der Task-Manager aufgeht.**

### D2 – Maus nach dem Schließen (Beleg für die Ursache)

Vorher: SC läuft in VR, SteamVR mit VRto3D, keine CargoPlan-Instanz offen.

1. `.\s147.ps1 -Watch` – startet unsichtbar einen Logger (4 min, nur lesen): wer hat den Vordergrund, ist das
   VRto3D-Fenster topmost / click-through.
2. Sofort `.\s147.ps1 -Look`, dann **zurück ins Spiel** und 30 s spielen (ab ≈ 8 s nach dem Start: wechselt der Fokus
   von selbst? Taucht ein Alt-Druck auf, z. B. Menüleiste?).
3. CargoPlan schließen (X). Maus bewegen – ruckelt sie? **Uhrzeit merken.** 20 s warten.
4. Task-Manager öffnen (Strg+Umschalt+Esc), wieder schließen, Maus flüssig? **Uhrzeit merken.**
5. Uhrzeiten aus 3 und 4 an CC; das Log `watch-fg.log` liest CC selbst.

**Ergebnis D2 (01.12., Martin + `watch-fg.log`):** alle CargoPlan-Profile gelöscht, nur `StarCitizen.exe_config.json`.
SC-Start → Piepton (Profil gefunden), Tracking geht; `-Look -Single` → Piepton (kein Profil: „No profile … CargoPlan.App.exe“);
Schließen → Freeze, Maus zäh bis Task-Manager (beides 08:21). Log: VRto3D-Fenster **die ganze Zeit topmost und
click-through** (auch nach dem Schließen), CargoPlan **nie** im Vordergrund (SC 08:21:08–08:21:43, dann explorer/Code,
CargoPlan weg 08:21:49, Taskmgr 08:21:55). → Hypothese „Fokus-Klau / Klickdurchlässigkeit weg“ **widerlegt**; Ursache
der zähen Maus offen (nur zusammen mit dem Freeze).

### D3 – Freeze beim Schließen: Exit-Varianten (Martins Punkte 1–2, 01.12.)

**Was das Log schon zeigt (vrserver.txt + vrto3d.txt, 08:30–08:33):** SteamVR meldet bei **jedem** Trennen
`ProcessDisconnected`, auch im guten Fall. VRto3D pausiert nur, wenn das Trennen **später als ≈ 5 s nach dem letzten
Connect** kommt: 3,0 / 3,2 / 4,4 s → kein `Unload`; 7,8 / 10,3 / 41 s → `Unload` + pausiert. Quelle:
`device_provider.cpp:228` (`wait_count_ == 0`), `wait_count_ = 500` bei jedem App-Event (Z. 210), −1 je RunFrame (Z. 147–149).
„VR aus, dann schließen“ war nur dann ohne Freeze, wenn das letzte „VR an“ kurz davor lag; ein „VR aus“ ≥ 5 s nach dem
Connect pausiert selbst (08:31:02, 41 s → `Unload`, Z. 673).

Je Variante **dreimal**: SC in VR vorn, `.\s147.ps1 -Look <Variante>`, **mindestens 15 s warten** (Overlay sichtbar),
dann CargoPlan mit X schließen → Freeze ja/nein (Kopf bewegen). Uhrzeit des Schließens notieren.

| Variante | Aufruf | Erwartung (Quelle) |
|---|---|---|
| heute (zerstören, 0 ms, Shutdown) | `.\s147.ps1 -Look` | Freeze |
| 250 ms | `.\s147.ps1 -Look -Exit wait:250` | Freeze |
| 1000 ms | `.\s147.ps1 -Look -Exit wait:1000` | Freeze |
| Re-Init | `.\s147.ps1 -Look -Exit reinit` | **kein Freeze** (Trennen direkt nach einem Connect) |

Danach `.\s147.ps1 -VrLog` an CC (zeigt nur den letzten Lauf; CC liest den Rest selbst).

**Ergebnis D3 (01.12., Martin, je ein Lauf; Logs CC):**

| Variante | Martin | vrserver.txt | vrto3d.txt |
|---|---|---|---|
| heute | Freeze 08:39 | Connect 08:39:31.091, Trennen 08:39:40.208 (9,1 s) | `Unload`, pausiert (Z. 1137) |
| wait:250 | Freeze 08:40 | 08:40:30.244 → 08:40:45.731 (15,5 s) | `Unload`, pausiert (Z. 1237) |
| wait:1000 | Freeze (1 s nach Schließen) 08:41 | 08:41:00.878 → 08:41:17.313 (16,4 s) | `Unload`, pausiert (Z. 1334) |
| reinit | **kein Freeze** 08:42 | 08:41:50.332 → 08:42:08.549, **Re-Connect 08:42:08.626 → Trennen 08:42:08.639 (13 ms)** | `Unload`, pausiert (Z. 1435), `AppName = CargoPlan (1306)` + **`renderer resumed`** (Z. 1437–1438), letztes Trennen ignoriert |

Die Wartezeit ändert nichts; nur ein Trennen direkt nach einem Connect (VRto3Ds `wait_count_`) vermeidet die Pause. Im
Re-Init-Fall war der Renderer ≈ 77 ms pausiert (08:42:08.549 → .626). Danach hält VRto3D die tote CargoPlan-PID als
App (SC nicht).
