# Archiv: Bugfixes B23, B24, B23b – v0.10.1 (Release v0.10.1)

Wortgleich aus [`TASKS.md`](../../TASKS.md) verschoben am 10.12.2026 (Release v0.10.1, Stand `e5119d0`); Index und offene Tasks stehen dort. Der Release-Abschnitt folgt mit dem Abschluss des Release, wortgleich.

## Bugfix B23 – Planetary-Scans werden nicht zugeordnet (Branch `fix/b23-surface-places`)

### [x] B23 Orte wie gelesen auflösen, Hub für Planetary

**Warum:** `cargoplan.log` vom 10.12.2026 (07:49): 145 Beobachtungen, **88 matched, 57 none**, fast alle „places outside
the template's pools“; Martins microTech-Planetary-Scans kamen weder in Loops noch ins Rezept. Ursache 1: der Parser
schnitt Objective-Zeilen ab, die die Karte umbricht („NB Int“, „Covalex Distribution Center⏎S4DC05 on microTech.“).
Ursache 2: die Spielnamen weichen von positions.json ab („Teasa Spaceport in Lorville“, „Port Tressiler“, „… on Clio“),
und routes.json hält die abgeschnittenen Namen schon. Dazu fehlte Planetary der Hub (D121-Addendum K21a), obwohl die
Karten „from a freight elevator at Port Tressler above microTech“ lesen, gescannt an S4DC05.

**Präzisierungen in der Planphase, ratifiziert durch Freigabe** (Antworten Martin und Freigabe, Claude.ai, 10.12.2026):
- **P1 Hub-Seite:** jede leere Seite eines Covalex-Planetary-Templates in Stanton = LEO-Hub der Area, Pickup wie
  Drop-off, wenn die andere Seite einen Pool hat; beide leer → kein Hub; Local ohne Hub. Grundlage ist der
  Vertragstext, nicht der Scan-Ort (nicht „Board = Standort“).
- **P2 Körper-Regel:** unbekannter Ort „X on <Körper>“ → der Körper, wenn er eine Position ist; der Rohname bleibt in
  routes.json, aufgelöst wird nur beim Matching (Rundweg-Test).
- **P3 OCR-Toleranz:** Editierdistanz 1, eindeutig, Schlüssel ≥ 8 Zeichen, je Auflösung eine Logzeile
  `resolved '<read>' as <Position> (distance 1)`.
- **P4 Keine Aliasliste:** `contractNames` reicht; Datentest der vier Spaceport-Formen.
- **P5 Reihenfolge:** exakt → bereinigt → Präfix → Distanz → Körper (der Körper ist die gröbste Antwort).
- **P6 ObservedEdges** nutzt den Resolver, schreibt keine Datei.
- **P7 Parser-Fortsetzung** nur mit kurzem Namensende, kein freies Anhängen bis zum Punkt.
- **Anker 126 statt 130** (Stopp bei 126, Option 1): die 19 none unten mit Grund; keine Regel „Pool entscheidet
  Präfix“.
- **E1 Heilen durch neue Scans:** ein Name, dessen Wörter die ersten Wörter eines anderen Namens derselben Seite sind,
  geht beim Zusammenführen und beim Laden (A1-Befund: „microTech“ löst exakt auf den Planeten auf, eine Regel „das
  Unauflösbare streichen“ griffe nicht; Wörter statt Schlüssel, damit „CRU-L4 Shallow Fields Station“ neben „… Hurston“
  bleibt).
- Testgenerator `SyntheticScans.Planetary` liefert neben einem Pickup-Pool an den Hub (P1 im Golden).

**Befund (CC, 10.12.2026):**
- Commit 1 `3da9d1c` Parser (vier Rohtext-Fixtures aus Martins scans.log, nur Titel, Orte, Objectives, Reward), Commit 2
  `0569092` `PlaceMatch` + E1 + Log + Fixture `Routes/B23Surface` (145 Beobachtungen ohne Vertragstext), Commit 3
  `7f9cc76` Hub für Planetary, Commit 4 Doku (D121-/D136-Addenda B23, D140, `hauling-data-format.md`,
  `routes-format.md`, CLAUDE.md).
- Anker: `SurfaceScansMatchTests` **126 von 145** (vorher 88), Handtest `A_real_routes_json_matches_as_at_the_start`
  auf einer Kopie von Martins routes.json **126 matched, 0 ambiguous, 19 none**, dazu drei Distanz-Zeilen
  (S4aco5 → S4DC05, Baiini → Baijini, Tressiler → Port Tressler). Mit dem Hub unverändert 126.
- Fixtures: Covalex 10 von 11 matched (vorher 6 von 11), `waste_torn_abov` bleibt none (Capture).
- Golden (`LoopsGoldenTests` gegen `main`): 254 Match-Zeilen und jede Stellar-Zeile bitgleich; Planetary-Zeilen ohne
  Scans **0 → 208**, mit allen Planetary-Scans **168 → 306** (Hull A/B/C, Senior und Master).
- Timing (`LoopsTimingTests`, Release, `main` und B23 abwechselnd, Median aus 3): kalt höchstens **1,62×** (Hull A
  Master 21 → 34 ms), Hull B 1,20–1,47×, Median höchstens 1,88×; Hull B Senior 61 → 130 Loops. D124s 200 ms reißt auf
  dieser Maschine auch `main` (Hull B Senior kalt 612–683 ms).
- Nachfolger der Tests mit altem Verhalten: K20-Baseline und Everus-Direct nehmen die Stellar-Zeilen, die
  Vorrang-Tests scannen Planetary vom Hub, `PortMatrixTests` „without a hub“ mit zwei leeren Seiten, neu
  `An_empty_side_of_a_planetary_template_is_its_areas_hub_where_the_other_has_a_pool`.
- Offen, nicht angefasst: der Leertext „No planetary loops yet – scan offers at a surface location …“ (ratifiziert
  „bleibt“) rät zum Scan auf der Oberfläche, obwohl das Board auch am Hub sichtbar ist; er erscheint nur noch ohne
  Zeile.

**Die 19 none nach B23 (Martins routes.json vom 10.12.2026), mit Grund:**

| Gruppe | Schlüssel (Covalex) | Grund |
|---|---|---|
| Alte Reste: Rayari ohne Körper (6) | Rookie Small 48,500 Stims · Junior Small 59,750 Scrap/Waste · Junior Small 65,250 Hydrogen Fuel/QT Fuel/Ammo · Rookie Small 55,000 Hydrogen · Junior Small 59,750 Agricultural Supplies (Anvik/Kaltag, Calliope) · Rookie Small 48,500 Agricultural Supplies | erste Zeile abgeschnitten („Rayari Cantwell“ ohne „on Clio“), Calliope ohne Position; heilt mit Neuscan (E1) |
| Alte Reste: Shubin ohne Code (2) | Junior Small 59,750 Corundum/Quartz (raw) · Member Small 123,500 | „Shubin Mining Facility“ ohne Code, Stopp-Zahl passt nicht; heilt mit Neuscan |
| Alte Reste: „microTech“ (2) | Junior Small 65,250 Pressurized Ice/Processed Food · Rookie Direct Small 45,000 Agricultural Supplies | nur der Rest „microTech“ gelesen (= Planet, in keinem Pool); heilt mit Neuscan (Test E1) |
| Alte Reste: „microTech Logistics“ (3) | Senior Medium 332,250 · Member Small 90,250 Stims · Member Small 95,000 Scrap/Waste | mehrdeutig S4LD01/S4LD13 in derselben Area; heilt mit Neuscan |
| **Datenbefund: Pool kennt den Hub nicht** (2) | Junior Direct Medium 56,000 Tin · Rookie Direct XS 50,250 Tungsten | **Spiel bietet vom Hub (Port Tressler), der Pin-Pool nennt nur Oberflächenorte**; nicht umgangen (Martin) |
| Stellar / OCR (4) | Senior Large 209,500 Waste · Junior Direct Medium 55,250 Quartz · Senior Medium 318,250 Aluminum · Member Medium 84,000 Scrap/Waste | Stopps passen nicht (ein Pickup statt zwei bzw. Large); Schlüssel über mehrere Boards; „CRU-L4 Shallow Fields Hurston“ (OCR) |

**Akzeptanz:**
- [x] Tests zuerst rot, dann grün (Parser, `PlaceMatch`, E1, Hub)
- [x] Fixture-Test ≥ 126 von 145; Handtest auf Martins routes.json dieselbe Zahl (126)
- [x] Stellar-Golden bitgleich, Planetary-Zeilen gezählt; Timing kalt ≤ 2×
- [x] Kein Schema-Bump (routes.json 3, plan.json 11, settings.json unverändert)
- [x] D121-/D136-Addenda B23, D140, Format-Doku, CLAUDE.md
- [x] **Gate B23 (neu gefasst, Martin 10.12.2026):** „Handtest ≥ 138; die übrigen none ausschließlich aus
  Schlüssel-Kollision, Datenbefund Rayari/Shubin, Datenbefund Hub (Tin 56.000, Tungsten 50.250), altes Bruchstück,
  Stellar/OCR – je Gruppe mit Liste in TASKS.md“. Ergebnis mit B23b: **138 von 148, 10 none**, Liste unten. Das alte
  Ziel ≥ 139 (126 + 13 Reste) beruhte auf „heilt mit Neuscan“; das stimmte für Kollision, Rayari-Pickups und das
  Bruchstück nicht.

**Die 10 none nach B23b** (Handtest `A_real_routes_json_matches_as_at_the_start` auf einer Kopie von Martins
routes.json vom 10.12.2026, 11:55, nach den Neuscans an Port Tressler 11:40 und ab 11:50; vorher 129/146, dann 136/148
ohne B23b):

| Gruppe | Schlüssel (Covalex) | Grund |
|---|---|---|
| Schlüssel-Kollision (2) | Rookie Small 48,500 Stims · Rookie Direct Small 37,250 Agricultural Supplies | zwei Templates mit gleichem Rang/Größe/Reward/Ware und verschiedenen Pools (Port Tressler → Rayari auf Clio bzw. → S4DC05/Greycat/S4LD01; Port Tressler → NB Int. bzw. → S4LD13); die Beobachtung vereinigt die Orte beider Angebote |
| Datenbefund Rayari/Shubin (2) | Junior Small 59,750 Scrap/Waste (Cantwell/McGrath) · Junior Small 59,750 Agricultural Supplies (Anvik/Kaltag) | Collect-Zeilen nennen keinen Mond („Collect Waste from Rayari McGrath Research Outpost.“), Rayari, Shubin und Calliope fehlen in positions.json (Pin und `ships-2026.12`) |
| Datenbefund Hub (2) | Junior Direct Medium 56,000 Tin · Rookie Direct XS 50,250 Tungsten | Spiel bietet vom Hub (Port Tressler), der Pin-Pool nennt nur Oberflächenorte |
| Altes Bruchstück (1) | Junior Small 65,250 Pressurized Ice/Processed Food | „microTech“ vom Morgen bleibt neben den ganz gelesenen Zielen; E1 heilt nur, wenn ein Name es verlängert |
| Stellar / OCR (3) | Senior Large 209,500 Waste · Junior Direct Medium 55,250 Quartz · Senior Medium 318,250 Aluminum | Stopps passen nicht; Schlüssel über mehrere Boards; „CRU-L4 Shallow Fields Hurston“ (OCR) |
- [x] Merge `--no-ff` nach `main` (`2e7d02a`, 10.12.2026, Anweisung Martin); Release v0.10.1 in eigener Session

---

## Bugfix B24 – Loop-Zeile zeigt ihre eigenen Verträge (Branch `fix/b24-loop-recipe`)

### [x] B24 Zeilenklick zeigt die Rollen der Zeile für jede Art außer Ring

**Warum:** Martin, 10.12.2026: Loops, Type direct, Klick auf „Port Tressler → New Babbage · Experienced Direct Medium“
öffnete „Recipe · Hub: Port Tressler“ mit Bulk, Smalls, Back und Planetary-Abschnitt; „Start plan“ nahm dagegen nur den
Direct mit Rückläufer. Ursache: die Rollen-Ansicht (`_shownShuttle`, K20 A1.1/P8) gab es nur für Shuttle-Zeilen.

**Präzisierungen in der Planphase, ratifiziert durch Freigabe** (Antwort und Freigabe, Claude.ai, 10.12.2026):
- Zeilenklick zeigt die Verträge der Zeile für jede `LoopKind` außer `LocalRing` (Ring = Hub-Rezept wie heute), **auch
  Oberflächen- und Pyro-Zeilen**; das Rezept wechselt dann ins System der Zeile. Kopf `Direct: Port Tressler → New
  Babbage (from Loops)`, `LEO ring from Everus Harbor (from Loops)`, `Shuttle: …` wie bisher; Zeilen und Σ wie beim
  Shuttle.
- Der Hub-Button löscht die Auswahl und zeigt einen Stanton-Hub wie heute, auch nach einer Pyro-Zeile.
- Zeilen ohne Verträge (LEO „needs scans“) und Ringe ohne Hub (Pyro) bleiben nur markiert.
- Schlüssel `(Kind, Start, Title)` wie `_chosen`; ein Pfad (`_shownShuttle` → `_shownLoop`), keine zweite Ansicht.
- Start plan unverändert; im Recipe-Reiter nimmt er die angezeigte Zeile, wo immer sie startet.
- Kein D-Eintrag: D135-Addendum B24, D136-Addendum B24 („no recipe at an outpost“ entfällt), Wiki „Plan tab“.
- Merge nach B23; der TASKS-Konflikt an derselben Stelle ist erwartet.

**Befund (CC, 10.12.2026):**
- Tests zuerst rot (4): Direct-Zeile (Kopf, genau ein Outbound plus Rückläufer, Σ, Hub-Button), LEO-Zeile mit Verträgen
  (systemweites Template mit beobachteter Kante), Oberflächen-Zeile `Lorville → Ita` (Nachfolger von
  `…one_from_an_outpost_opens_no_recipe`), Pyro-Shuttle `Ruin Station ⇄ Checkmate` (Kopf, Rollen, Hub-Button zurück
  nach Stanton); dazu `A_Pyro_ring_stays_only_marked` als Wächter. Unverändert grün: Baijini-Ring (Hub-Rezept), LEO
  „needs scans“ nur markiert, Start plan aus Loops und Recipe, Shuttle-Ansicht.
- `LoopRowView.CanOpen`: Ring = hat Hub, jede andere Art = hat Verträge.
- Wiki: Branch `b24-loop-recipe` ab `v0.10.0` (`8899952`, lokal), Abschnitte „Loops“ und „Planetary“ von
  `Plan-tab.md`.

**Akzeptanz:**
- [x] Tests zuerst rot, dann grün; Ring-Golden und Start plan unverändert
- [x] D135-/D136-Addenda B24, CLAUDE.md, Wiki-Satz
- [x] Gate Martin (abgenommen 10.12.2026): Klick auf eine Direct-, Shuttle-, LEO-, Oberflächen- und Pyro-Zeile zeigt deren Verträge; Ring zeigt
  das Hub-Rezept; Hub-Button zurück; Start plan wie vorher
- [x] Merge `--no-ff` nach B23 (`bfc8fbd`, Doku-Konflikte als Anhänge B23 → B24 gelöst), Release mit v0.10.1

---

## Bugfix B23b – Orte über den Körper zählen als eigene Stopps (Branch `fix/b23b-body-stops`)

### [x] B23b Ein über den Körper aufgelöster Ort ist ein eigener Stopp

**Warum:** Handtest nach Martins Neuscans an Port Tressler (10.12.2026, 11:55): Rookie Small 48,500 Agricultural
Supplies und Rookie Small 55,000 Hydrogen lesen beide Ziele ganz, „Rayari Cantwell Research Outpost on Clio“ und
„Rayari McGrath Research Outpost on Clio“. Beide lösen über die Körper-Regel (D140) zu Clio auf, `TemplateMatch.Places`
fasste gleiche Positionen zusammen: 1 Ziel, das Template (Stanton4, `singleToMulti`, 2 Stopps) will 2. Das
Gegenargument von D140 hatte es vorhergesagt.

**Präzisierungen in der Planphase, ratifiziert durch Freigabe** (Martin, 10.12.2026):
- P1 Stopp-Identität = Ankerform des gelesenen Namens (`OcrText.AnchorForm`, bereinigt wie in `PlaceMatch.Cleaned`, also
  ohne „on Clio“); eine OCR-Doppellesung („0utpost“) ist ein Stopp.
- P2 nur bei `PlaceStep.Body`; Präfix und Distanz 1 bleiben „eine Position, ein Stopp“. Der Pool prüft weiter die
  Position (Clio).
- P3 der Körper selbst („Clio“) und ein Outpost darauf sind zwei Stopps.
- P4 Gate B23, Backlog und Testkommentar auf demselben Branch.

**Befund (CC, 10.12.2026):**
- Tests zuerst rot (3 von 4, `TemplateMatchTests`): zwei Rayari auf Clio → matched; Pool Euterpe → none „places outside
  the template's pools: Clio“ (rot vor dem Fix, weil die Stopp-Prüfung vor der Pool-Prüfung kommt); Körper + Outpost →
  matched. Grün schon vorher: Doppellesung → 1 Stopp (Wächter gegen Verdoppeln).
- `Outside` nennt jeden Ort einmal (sonst „Clio, Clio“).
- Fixture `SurfaceScansMatchTests` gemessen: bleibt **126 von 145** (die Rayari-Namen der Fixture sind abgerissen, kein
  Körper); Anker unverändert.
- Handtest auf der Kopie von 11:55: **136 → 138 von 148**, 10 none (Liste im Abschnitt B23).
- Golden (`LoopsGoldenTests`, Datei aus einem Worktree auf `main`): zeilengleich.
- `ObservedEdges` unverändert (Kante je Position, Port Tressler → Clio einmal).

**Akzeptanz:**
- [x] Tests zuerst rot, dann grün
- [x] Fixture-Anker gemessen (126, nur steigend), Handtest ≥ 138 von 148, Golden zeilengleich gegen `main`
- [x] D140-Addendum B23b, `hauling-data-format.md`, CLAUDE.md
- [x] Gate B23 neu gefasst und abgehakt, Backlog (1)–(3)
- [x] Abnahme Martin (Log 10.12.2026 11:16: 148 Beobachtungen, 138 matched, 0 ambiguous, 10 none, alle in den fünf
  Gruppen; Distanz-Zeilen für S4aco5, Baiini, Tressiler), Merge `--no-ff` nach `main` (`a766258`), Release mit v0.10.1
