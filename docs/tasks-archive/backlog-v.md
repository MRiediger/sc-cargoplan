# Archiv: Backlog V – v0.10.0 (T13.9, K19–K21, B21, Release v0.10.0)

Wortgleich aus [`TASKS.md`](../../TASKS.md) verschoben am 09.12.2026 (Release v0.10.0, Stand `3ab13bf`); Index und offene Tasks stehen dort. Der Release-Abschnitt folgt mit dem Abschluss des Release, wortgleich.

## Backlog V – v0.10.0 (08.12.2026)

Reihenfolge (Startprompt Martin, 07.12.2026): Shipdata-Session `ships-2026.12.1` (im Repo
[`sc-cargoplan-shipdata`](https://github.com/MRiediger/sc-cargoplan-shipdata), nicht Teil dieses Blocks) → **B21**
Loader-Duplikat (bis 17.12.2026) → **T13.9** Hauling-Daten nach dem ersten Frame, danach Dependabot-PR #37 → **K19**
Karte: Panel-Farben und Zoom (F18, F19) → **K19b** Bogenkanten (F19, vor K21b, Martin 08.12.2026; vorgezogen, Startprompt
08.12.2026) → **K19c** Semantisches Zoom (F19-Folge, Martin 08.12.2026: c.1 Fokus-Dimmen, c.1b Lock-Fallback nur bei
Bedarf, c.2 Cluster-Ebene, c.3 Ports optional; c.4 Plan auf Cluster und c.5 Pyro bündelt nur bei Auslöser) → **K20** Pendel-Loops (F20, D135) → **K21a** Planetary im Planer (F21,
D136) → **K21c** Local im Planer (D138, Startprompt Martin 09.12.2026, vor K21b) → **K21b** Planetary und Local auf der Karte (hinter K19c: K19c ändert die Fit-Ansicht, K21b verlangt „Karte bitgleich“) →
**Release v0.10.0**. Ein Task pro Session, A7-Stopp ab drei Dateien, Merge `--no-ff`
erst nach Abnahme. **Version 0.10.0 (Minor, Martin 07.12.2026) ohne Schema-Bump:** routes.json und settings.json bleiben
Schema 3, alles Neue additiv (D105-Muster); Minor wegen der zwei Planer-Klassen und des neuen `kind`-Worts `shuttle`, das
v0.9.2 nicht liest. Nächste freie D-Nummer: **D135** (K20), D136 (K21a). Die Abschluss-Session archiviert nach
`docs/tasks-archive/backlog-v.md` (K11).

Stand 08.12.2026: `ships-2026.12.1` ist nicht veröffentlicht (Latest `ships-2026.12`); der Block begann mit T13.9
(Startprompt: „sonst mit T13.8 beginnen und B21 nachziehen“). **Stand 09.12.2026 (Weg 2, Präzisierung in der
Planphase, ratifiziert durch Freigabe):** B21 wird in diesem Repo gebaut und gegen `ships-2026.12` getestet, ohne auf
die Shipdata-Session zu warten; K20 kommt nach B21 auf `main`.

### [x] K21b Planetary und Local auf der Karte (D139) (09.12.2026)

**Warum:** Seit K21a/K21c plant der Planer Planetary und Local, die Karte faltete aber jeden Oberflächenort auf
„<Planet> (surface)“ (D128 K1); Verträge zwischen zwei Orten eines Planeten waren eine Zahl („… not drawn“). Martin will
sie sehen und per Panel in den Plan nehmen.

**Plan (09.12.2026, Branch `feat/k21b-surface-map` ab `0aa9955`, Freigabe „K21b mit D139 und P1–P10, dazu K1“; alle
Punkte Präzisierung in der Planphase, ratifiziert durch Freigabe):**
- A1-Befunde: Surface-Knoten in `MapNodes.For` auf den Koordinaten des Planeten; Layout `MapLayout.For` (polar,
  `Spread`, Labels in zwei Durchgängen); kein Bild-Baseline im Repo, nur Zahlen-Tests. Orte je Planet (Pin, alle Areas,
  ohne Scans): Hurston 25, microTech 16, ArcCorp 4, Pyro 14 (Crusader 9 nur mit Scans: leere Pool-Seite, kein Hub, D121).
  **Maßstäblich trennen sie sich nie:** 6,5 px/Gm bei 1100 × 700, Hurston-Orte Median 54 Mm (8,4 px bei 24×),
  Oberflächen-Outposts ≈ 1.000 km vom Zentrum, microTech Median 1,3 Mm; 22 px bräuchten 63× bis 3.500×. Stellar-Templates
  nennen 23 der 25 Hurston-Orte. Leser von `MapNodeKind.Surface`: Radius, Priorität, Label, `MapClusters`, `Collapse`,
  Zeichnen, Tooltip.
- Rückfragen: Ring um den Planeten (statt Log-Skala oder eigener Planetenansicht); Orte nur bei Area ≠ Stellar.
- P1 `MapNodeKind.Place`, `MapNodes.Places`. P2 `MapLayout.WithPlaces` (Ring, realer Winkel, Mindestwinkel, Labels).
  P3 `PlaceZoom` 8, Hysterese bis 8/1,44. P4 zweiter Graph außerhalb Stellar. P5 drei Ebenen, Sammelknoten „· n“,
  Klick zoomt. P6 Cluster aus dem Place-Graph. P7 Panel, Fokus, Tooltip. P8 MapNote. P9 Pyro gleich. P10 Timing je Area.
- **K1 (Freigabe):** bei 8× hält jeder Ort ≥ 22 px Abstand zu jedem Hub- und Stationsknoten und zu deren Labels.
  Gewählt: der Radius wächst (0,25 px bis 30 px), die Winkel bleiben. Präzisierung zur Rechnung der Freigabe: 8,4 px
  ist der ungespreizte Abstand Hurston ↔ HUR-L1; nach `Spread` liegt der Surface-Knoten 30 px von Everus.

**Stand (09.12.2026, vor der Abnahme):**
- **Commit 0** (`a0272a0`): Golden von Hand (`RouteMapViewTests.The_pins_map_under_Stellar_matches_its_golden_pictures`,
  `CARGOPLAN_MAP_GOLDEN`, nie ins Repo): 18 Stellar-Szenen (Stanton, Pyro: Fit, 2×, 3×, Surface und Hub bei 8× und
  24×, Fokus, Everus-Ring), auf `0aa9955` erzeugt und zweimal gleich; 6 All-areas-Szenen nur geschrieben. Timing je Area.
- **Commit 1** (`13198e1`, P1–P3, P6, K1): Tests rot (15), dann grün. Befund beim Bau: „Hurston“ und „microTech“ stehen
  als Ort in den Pools; der Ort-Knoten hätte den Schlüssel des Clusters → „Hurston (planet)“.
- **Commit 2** (`4fb1f29`, P4, P5, P7, P8, P10): Tests rot (5), dann grün. Golden: **18 verglichen, 0 verschieden.**
- Pin (K1-Test): Hurston 25 Orte auf 10,97 px, microTech 16 durch K1 auf 17,30 px gewachsen, alle 22 px auseinander
  und ≥ 23,8 px von Stationen und Labels bei 8×; 38 von 45 Stanton-Labels frei bei 8×, alle ab 16×.
- **Befund Winkel:** der Ring hält die Reihenfolge um den Planeten, den realen Winkel nur grob (Hurston Median 16°, max
  49°; microTech Median 53°, max 113°; ArcCorp 60°): die Orte drängen sich in schmalen Sektoren.
- **Befund Bild:** Hurstons Planetary-Pools sind fast vollständige Graphen; im Ring liegen bei 8× 936 Ortspaare als
  dichtes Knäuel, einzelne Labels landen innen. Ein Ort zeigt seine Kanten per Zeiger oder Klick.
- Laufzeit (`RouteMapTimingTests`, Release, Median je Lauf; **Star Citizen lief bei allen Messungen**, daher etwa 2–3×
  über den K19c.2-Zahlen ohne Spiel):

  | Messung | vorher (3 Läufe) | nachher (3 Läufe) |
  |---|---|---|
  | Aufbau Stanton Stellar | 18,6–19,4 ms | 17,2–25,0 ms |
  | Raste Stanton Stellar ab Fit / um 24× | 1,96–2,14 / 3,95–4,51 ms | 1,84–2,80 / 3,13–5,19 ms |
  | Aufbau Stanton All areas | 28,4–33,6 ms | 43,4–64,2 ms (≈ 1,9×, Budget 2×) |
  | Raste Stanton All areas um 24× | 3,86–4,71 ms | 6,5–8,5 ms |
  | Raste Stanton All areas bei 8× an Hurston | 3,74–4,37 ms | 8,9–10,9 ms |
  | Pyro, alle Spalten | ≈ 2–3,5 ms | ≈ 2–3 ms |

  Die Place-Ebene in Stanton verfehlt das Ziel 5 ms je Raste unter Spiellast (innerhalb eines 60-Hz-Frames). Dagegen
  im Commit 2: ein Pinsel und Stift je Look statt je Kante, keine Bögen ganz außerhalb der Sicht (pixelneutral, Golden
  unverändert); damit 24× von 12–13 auf 6,5–8,5 ms, 8× von 12 auf 9–11 ms. Die Ringe werden erst mit der ersten Szene
  mit Place-Ebene gelegt: der Stellar-Aufbau stieg zuerst auf 28–39 ms, danach wieder wie vorher.
- Mutationen, je zurückgenommen: K1 aus → 2 rot; kein Mindestwinkel → 3; ohne Gleichverteilung → 2; Stellar mit
  Place-Graph → 3; Place-Hysterese aus → 1; Cluster ohne Orte → 1; Sammelknoten-Klick = Fokus → 1; Panel ohne
  Place-Graph → 1. Beim Bau gefunden: der Start nach dem breitesten Bogen zählte bei gleichen Winkeln jeden Bogen als
  volle Runde; der Test lief nur über die Gleichverteilung grün, korrigiert vor Commit 1.
- Zeilen für die v0.10.0-Notes: *Map: outside "Stellar" a planet's surface opens into its places from 8× – "Hurston
  (surface) · 25" below, a click zooms in; outpost → outpost contracts are lines you can click and take into your plan;
  a cluster counts them inside.*
- Nächste freie D-Nummer: D140.

**Gate (Martin):** Area „All areas“, Fit: Cluster wie K19c.2 (Label zählt Oberflächenverträge); Klick Hurston →
Stationen + „Hurston (surface) · n“; Klick darauf → Outposts einzeln mit Kanten, Outpost-Kante anklickbar, „+“ in den
Plan; Area „Stellar“: Karte wie vor K21b; gesperrt über dem Spiel lesbar mit den K19c.1b-Reglern; Rad flüssig.

**Abnahme (09.12.2026, Martin):** K21b abgenommen. Danach Release v0.10.0.

### [x] K21c Local hauling im Planer (D138) (09.12.2026)

**Warum:** Martin will auch die Covalex-Local-Verträge („Hauling - Local“, Design §7.2) mitplanen. Vorher legte ein
Local-Scan die Mission in den Cargo-Reiter, im Planer war er Unmatched (`Board.Matchable` kannte Local nicht); Matrix und
Karte zeigten Local nur aus Pool-Daten, Loops gar nicht (E4: „not planned“). Martins Entscheidung (09.12.2026): Local
kommt in den Block, wie Planetary über Scans, kein Hub-Raten.

**Akzeptanz (Startprompt 09.12.2026):**
1. Board einer Stanton-Area = Stellar (Area + Stanton-weit) + Planetary (Area) + Local (Area); kein Hub für Local
   (D121), leere Pool-Seiten nur über beobachtete Kanten, Pools ≤ 5 zählen.
2. Matching: `Board.Matchable` mit Local, Area-Test aus den Orten wie Planetary, Vorrang Stellar vor Planetary vor
   Local, Rest je Typ und Area Ambiguous.
3. Loops: Local als Direct und Pendel ab Pickup-Orten, nie im L-/LEO-Ring; Area-Zuordnung gemischter Zeilen im Plan
   festlegen; Oberflächenzeit unverändert.
4. Recipe-Abschnitt „Local“ nach „Planetary (surface)“, nur aus Kanten am Hub; `RecipeFit` gegen diesen Abschnitt.
5. Custom-Route: `Board.On` mit Local der Area, Start wie Planetary.
6. Leerzustand Local: „No local loops yet – scan local offers where they are shown; loops appear from your scans.“;
   der Satz „local and interstellar show …“ nur noch für Interstellar.
7. Golden mit dem K21a-Harness: Stellar- und Planetary-Zeilen bitgleich; Laufzeit kalt höchstens das Doppelte.
8. D138, D136- und D122-Addendum, routes-format, Wiki „Plan tab“, Backlog-Zeile Pyro local.

**Plan (09.12.2026, Branch `feat/k21c-local` ab `95bb929`, Freigabe „K21c mit P1–P11, Commits 0–3 wie geplant“, dazu
die Doku-Ergänzung zum Mechanismus; alle Punkte Präzisierung in der Planphase, ratifiziert durch Freigabe):**
- A1-Befunde: 28 Covalex-Local (Hurston 16, microTech 12; Junior–Experienced, 27 Small, 1 XS, 52.500–163.750 aUEC);
  jedes mit einer Pool-Seite aus genau einem Ort (Outpost oder Lorville) gegen die ganze Area (30 bzw. 21 Orte, mit den
  L-Stationen) oder mit leerer Seite (5); kein Hub in einem Local-Pool; also ohne Scans 0 Local-Zeilen. Red Wind local
  6 (RegionA 2, RegionC 4), Backlog. Schlüssel (mit Waren): Local ↔ Stellar 0, Local ↔ Planetary 0, Local ↔ Local 5
  (3 Paare Hurston/microTech, 2 in einer Area, die die Pools trennen). `Board.Local` filterte `!= Planetary`: Local
  auf dem Board wäre still in Ring, Directs, Shuttles und Rezept gelaufen.
- P1 `Board.Block(type)` ersetzt `Local`/`Planetary`. P2 `On`/`Matchable` mit Local, Area-Test für Planetary und
  Local, Vorrang Stellar → Planetary → Local. P3 Teilung nach Area in `ObservedEdges.From` auch für Local. P4 Loops-Pfad
  je Typ (`OfThePlanet`), Rückläufer nur gleichen Typs: nie eine gemischte Zeile. P5 Area-Filter: Local-Vertrag →
  local, sonst Planetary → planetary, sonst stellar. P6 Leertexte. P7 `Recipe.Local`, Abschnitt „Local“. P8
  `RecipeFit` über `Recipe.SectionOf`. P9 Custom über `Board.On`. P10 Logzeile „matched … · Stanton1 local“. P11
  Golden-Harness mit Planetary-Zeilen und Szenarien je Scan-Typ (Commit 0, vor der Änderung erzeugt).
- Ehrliche Erwartung (P7): die Kante beginnt am Pickup, nicht am Board; ein Pickup am Hub geht nur bei den 5 Templates
  mit leerer Pickup-Seite. Der Abschnitt „Local“ bleibt deshalb meist leer, gebraucht wird er als Bezug für „fits as …“.
- Doku-Ergänzung bei der Freigabe: der Mechanismus in D138 (Konsequenz) und im Wiki – jedes Local-Template hat eine
  Seite mit genau einem Ort (zählt nach der Pool-Regel), die andere kommt aus der beobachteten Kante; ein Scan schaltet
  die Direct-Zeile ab dem Pickup des gescannten Vertrags frei, ein Pendel braucht je Richtung einen.

**Stand (09.12.2026, vor der Abnahme):**
- **Commit 0** (`a43cefb`): Golden-Harness schreibt Stellar- und Planetary-Zeilen, Szenarien ohne Scans, Stellar-,
  Planetary-, Local-Scans (`SyntheticScans.Local`), Local-Zeilen nur gezählt; Golden-Datei auf dem alten Code: 1374
  Zeilen (254 Match-Zeilen). Timing-Test mit Szenario-Wort.
- **Commit 1** (`c5135af`, P1–P3, P10): P1 als reiner Umbau zuerst (alle Tests grün), dann Tests rot (13: `BoardTests`
  3, `BaselineHaulingDataTests` 6, `TemplateMatchTests` 2, `ObservedEdgesTests` 1, App `MatchLogTextTests` 1, neu),
  danach grün. Echter Pin-Fall: Junior Direct Small Stims 52.500 von HDPC-Cassillo → Lorville = Stanton1-Template, von
  S4LD13 → New Babbage = Stanton4-Template.
- **Commit 2** (`871c58c`, P4–P9): Tests rot (Core `LocalLoopsTests` neu, 6 von 7; der Custom-Test war durch P2 schon
  grün und bleibt Wächter für P9; App `RoutesViewModelTests` 3), danach grün.
- Befund beim Bau: von 28 synthetischen Local-Scans werden 23 Beobachtungen (gleiche Schlüssel fallen zusammen), 21
  zugeordnet; die 3 Hurston/microTech-Paare über die Teilung nach Area, 2 Paare in einer Area nicht (Backlog-Zeile,
  D122-Addendum K21c). Der synthetische Scan eines Multi-to-Single mit leerer Pickup-Seite nahm zuerst nur einen Ort,
  korrigiert in Commit 2.
- Golden (Release, `CARGOPLAN_LOOPS_GOLDEN`, Hull A/B/C × Senior/Master, vier Szenarien): 1374 Stellar- und
  Planetary-Zeilen bitgleich nach Commit 1 und nach Commit 2; 48 Local-Zeilen im Szenario „local scans“.
- Laufzeit (`LoopsTimingTests`, Release, je 2 Läufe; „Local-Scans“ = je Local-Template ein synthetischer Scan, vorher
  0 zugeordnet, nachher 21; Hull B Senior ohne Scans ist der erste Fall des Laufs, „kalt“ dort mit JIT):

  | Schiff, Rang, Scans | Loops vorher → nachher | kalt vorher | kalt nachher | Median vorher | Median nachher | Cache |
  |---|---|---|---|---|---|---|
  | Hull B, Senior | 61 → 61 | 682–693 ms | 637–640 ms | 173–175 ms | 163–165 ms | 6–7 ms |
  | Hull B, Master | 61 → 61 | 139–141 ms | 147–150 ms | 141–142 ms | 150–153 ms | 4 ms |
  | Hull A, Master | 51 → 51 | 11 ms | 11–12 ms | 11 ms | 11–12 ms | 3–4 ms |
  | Hull B, Senior, Planetary-Scans | 118 → 118 | 195–197 ms | 214–216 ms | 186–187 ms | 200–205 ms | 5–6 ms |
  | Hull B, Master, Planetary-Scans | 118 → 118 | 184 ms | 196–201 ms | 187 ms | 199–201 ms | 5–6 ms |
  | Hull A, Master, Planetary-Scans | 78 → 78 | 17–18 ms | 18–19 ms | 17 ms | 18 ms | 4–5 ms |
  | Hull B, Senior, Local-Scans | 61 → 73 (12 local) | 141 ms | 141–154 ms | 141–142 ms | 144–155 ms | 4 ms |
  | Hull B, Master, Local-Scans | 61 → 73 (12 local) | 139–142 ms | 141–155 ms | 141–143 ms | 145–155 ms | 4–5 ms |
  | Hull A, Master, Local-Scans | 51 → 63 (12 local) | 11–12 ms | 12 ms | 11 ms | 12–13 ms | 4–5 ms |

  Kalt höchstens ≈ 1,12× (Hull B Master mit Local-Scans, 155 gegen 139 ms; Budget 2×). Ohne Scans und mit Planetary-Scans ist die
  Arbeit dieselbe bis auf den leeren Local-Pfad je Area; die +5–8 % im Median liegen im Rahmen der Streuung zwischen
  Läufen von K21a (Tabelle dort).
- Mutationen, je zurückgenommen: Stellar-Block mit Local → 5 rot; Area-Test ohne Local → 2; Local vor Planetary → 1;
  Teilung ohne Local → 1; Local nicht matchbar → 6; Logzeile ohne Local → 1; gemischte Zeilen → 5; kein Local-Pfad →
  4; Pool-Grenze aus → 5; Rezept ohne Local → 1; Offer gegen Outbound → 1; Area-Filter ohne Local → 1; kein Leertext
  → 2; Rezeptzeilen ohne Local → 1.
- Zeilen für die v0.10.0-Notes: *New: local contracts in the planner (Hurston and microTech) – one scan of a local
  offer opens the direct run from its pickup in Loops (Area: Local), a shuttle needs one scan each way; the recipe
  shows a "Local" section, F3 checks a local offer against it, and your own plan on the map takes them.* *Loops: the
  Area button has a Local setting that says how to get rows when it is empty.*
- Wiki (Branch `v0.10.0`, lokal, `c8b21d0`): `Plan-tab.md` Abschnitt „Local“ mit dem Mechanismus; Area-Zeile der
  Filtertabelle nennt Loops (seit E3 von K21a veraltet), Satz unter der Tabelle nennt Planetary und Local.
- Nächste freie D-Nummer: D139.

**Gate (Martin):** Area „Local“ in Loops zeigt den Scan-Hinweis; nach einem Local-Scan an Lorville oder New Babbage
Logzeile `matched … · Stanton1 local` (bzw. Stanton4), danach eine Zeile in Loops (Area Local) ab dem Pickup des
Vertrags, wenn er ein Direct ist (ein Pendel braucht einen Scan je Richtung); Abschnitt „Local“ im Rezept nur bei
Pickup am Hub; F3 sagt „fits as …“; Stellar und Planetary unverändert (Golden).

**Abnahme (09.12.2026, Martin):** K21c abgenommen. Danach K21b.

### [x] K21a Planetary im Planer (F21, D136) (09.12.2026)

**Warum:** Recipe, Loops, Pendel und Custom-Route kannten nur Covalex Stellar. Die 189 Planetary-Verträge des Pins
(63/30/26/70 je Stanton1–4) standen in der Matrix, aber nicht im Planer, und ein Planetary-Scan traf kein oder ein
falsches Template. Martin will sie mitplanen.

**Akzeptanz (Startprompt 09.12.2026, mit Ergänzung):**
1. Board einer Stanton-Area = Covalex Stellar (Area + Stanton-weit) + Covalex Planetary (Area); D121 bleibt (kein Hub
   für Planetary), Planetary erreicht Recipe/Loops über beobachtete Kanten.
2. `Board.Matchable` nimmt Planetary; Area aus den gescannten Orten (Ort → Parent / nächster Planet → Stanton<n>), Rest
   Ambiguous, ohne auflösbaren Ort Unmatched.
3. Loops: Planetary als Direct und Pendel ab ihren Pickup-Orten, Anreise ab `routes.hub`; L-Ring bleibt Stellar;
   Oberflächen-Ring ins Backlog. Die 11 Multi-Stopp-Templates mit einelementiger Mehrfachseite sind Pendel-Kandidat,
   wenn dieser Pool genau {B} ist (Test).
4. Recipe am Hub: eigener Abschnitt „Planetary (surface)“. Custom-Route: Planetary der Area auf dem Board, Start am
   Pickup, wenn die erste Mission am Outpost beginnt.
5. Zeitmodell: `LoopTimes.SurfaceMinutes` (Slider „Per surface landing“, Default 7 = Martins Messung Hull B, nur
   geschrieben, wenn ≠ 7), `LoopCandidate.SurfaceLandings`; `MeasuredTimes` unverändert; Pyro-Regionen bleiben Backlog.
6. routes.json und settings.json bleiben Schema 3, alles additiv. Golden mit `CARGOPLAN_LOOPS_GOLDEN`; Laufzeit kalt
   höchstens das Doppelte.
7. D136, D121-/D122-Addendum, routes-format, settings-format, Wiki „Plan tab“ Abschnitt „Planetary“, Backlog-Zeilen.

**Plan (09.12.2026, Branch `feat/k21a-planetary` ab `c82deb7`, Freigabe „P1–P13, dazu E1 und E2“; alle Punkte
Präzisierung in der Planphase, ratifiziert durch Freigabe):**
- A1-Befunde: mit Waren (echter `ObservationKey`) nur 3 Schlüssel-Kollisionen Stellar/Planetary, eine echt (Rookie XS
  Direct Silicon 50.250 auf Hurstons L-Stationen); kein Hub in einem Planetary-Pool; von 45 Templates mit Pickup-Pool
  haben 3 auch einen Drop-off-Pool, zwei davon mit dem ganzen Planeten (72 Directs + 1.290 Pendel aus Pools allein);
  `Board.Local` war die ganze Area; Planet eines Ortes gab es zweimal privat (`MapClusters`, `MapNodes`); routes.json
  ist strikt; 28 Oberflächenorte stehen in Stellar-Pools.
- P1 `Board.Local` bleibt Stellar, neu `Board.Planetary`; `Board.On`/`Matchable` mit Planetary der Area. P2 `Planets`
  aus Karte herausgezogen, `BoardHubs.AreaOf`. P3 Area-Test im Matching, Stellar vor Planetary (Rückfrage). P4 Area
  abgeleitet, nicht gespeichert (Rückfrage). P5 Planetary-Direct und -Pendel, Pool-Seite ≤ 5 Orte (Rückfrage), sonst
  Kanten. P6 Zeitmodell. P7 Recipe-Abschnitt. P8 `RecipeFit` gegen den Abschnitt. P9 Custom-Start. P10
  `routes.times.surface` (Rückfrage). P11 Details „(n surface)“, kein Rezept auf eine Zeile ohne Hub-Start. P12 Golden
  schreibt alle Zeilen (auch Pendel), Planetary getrennt. P13 Pyro unverändert außer `Hours`.
- E1: P6 ändert ~aUEC/h von Stellar-Zeilen mit Oberflächenlandung – sichtbar in D136, Release-Notes und Tabelle unten.
  E2: zwei Commits (1: P1–P4, P6, P10, P12; 2: P5, P7, P8, P9, P11).

**Stand (09.12.2026, vor der Abnahme):**
- **Commit 1** (`f5b8060`): Tests zuerst rot, danach grün: `PlanetsTests` (neu), `BoardTests`, `TemplateMatchTests`
  (+5), `LoopsTests`, `BaselineHaulingDataTests` (Planetary-Spalte 62/30/26/69 bis Senior, je Area bei Master, jeder
  Pool-Ort → Area seines Templates, jeder Hub → seine Area), `LoopsBaselineTests` (+1, Vorher/Nachher-Tabelle), App
  `SettingsStoreTests` (+2 Facts, +2 Fälle), `SettingsSessionTests` (+1), `RoutesViewModelTests`. Prüfung danach: Karte
  bitgleich (Kartentests), Golden 645 Zeilen bitgleich ohne und mit Stellar-Beobachtungen, Match-Zeilen unverändert,
  0 Planetary-Zeilen.
- **Commit 2:** Tests zuerst rot (9 Core, 2 App; Signaturen vorab leer angelegt, damit Assertions scheitern), danach
  grün: `PlanetaryLoopsTests` (neu, 11: Direct ab Landezone mit 2 Oberflächenlandungen und Anreise ab Everus,
  Rückläufer und Pendel beide Richtungen, Drop-off-Pool 5/6, Pickup-Pool 6 erst mit Scan, Multi-Stopp {Ita} ja /
  {Ita, Ruptura} nein, nie im Ring/LEO, Recipe-Abschnitt ohne Einfluss auf Outbound/Σ, Offer gegen den Abschnitt,
  Custom-Start am Outpost), `ObservedEdgesTests` (+3), `CustomPlanTests` (`Start(positions)`), App
  `RoutesViewModelTests` (+2). Neue Dateien: `PlanetaryReach.cs`, `PlanetaryLoopsTests.cs`, `SyntheticScans.cs`.
- **Befund beim Bau (D122-Addendum):** der Schlüssel hat keine Area – Scans einer Planetary-Variante auf zwei Planeten
  sind eine Beobachtung, als Ganzes in zwei Areas, also None (synthetisch 7 von 97). `ObservedEdges.From` teilt sie nach
  Area (`TemplateMatch.ByArea`), **nur für Planetary-Treffer**: die erste Fassung teilte auch Stellar und änderte drei
  Golden-Zeilen je Szenario (ein neues Ziel Cutter's Rig, ein zusätzlicher Rückläufer, ein „observed“); zurückgenommen,
  Stellar-Fall ins Backlog.
- **E1 – Vorher/Nachher** (`LoopsBaselineTests`, Pin, Hull B Senior ab Everus, ohne Scans, Rang nach ~aUEC/h; 41
  Stanton-Zeilen, nur eine landet an einer Oberfläche):

  | Zeile | ~aUEC/h vorher (10 min) | nachher (7 min) | Platz vorher → nachher |
  |---|---|---|---|
  | Port Tressler → Covalex Distribution Centre S4DC05 · Experienced Direct Medium | 330.169 | 367.312 | 24 → 23 |
  | Port Tressler → MIC-L3 | 330.261 | 330.261 | 23 → 24 |

  Alle anderen Zeilen gleich in Wert und Platz.
- Golden (Release, `CARGOPLAN_LOOPS_GOLDEN`, Hull A/B/C × Senior/Master, ohne und mit Stellar-Scans): 645 Zeilen
  bitgleich mit dem Stand vor Commit 1, 0 Planetary-Zeilen.
- Laufzeit (`LoopsTimingTests`, Release, je 2 Läufe; „Planetary-Scans“ = je Template ein synthetischer Scan,
  `SyntheticScans.Planetary`):

  | Schiff, Rang | Loops | kalt vorher | kalt nachher | Median vorher | Median nachher | Cache |
  |---|---|---|---|---|---|---|
  | Hull B, Senior | 61 | 141–230 ms | 152–161 ms | 222–271 ms | 155–160 ms | 5 ms |
  | Hull B, Master | 61 | 139–167 ms | 156–157 ms | 135–153 ms | 158–161 ms | 4 ms |
  | Hull A, Master | 51 | 11–23 ms | 13 ms | 11–19 ms | 12 ms | 4 ms |
  | Hull B, Senior, Planetary-Scans | 61 → 118 (57 planetary) | 544–561 ms | 330–534 ms | 183–195 ms | 220–224 ms | 6–7 ms |
  | Hull B, Master, Planetary-Scans | 61 → 118 (57 planetary) | 151–220 ms | 205–209 ms | 152–234 ms | 206–208 ms | 6 ms |
  | Hull A, Master, Planetary-Scans | 51 → 78 (27 planetary) | 24–46 ms | 19 ms | – | 19–20 ms | 5–6 ms |

  Kalt höchstens ≈ 1,4× (Hull B Master mit Planetary-Scans gegen den schnelleren Vorher-Lauf; Budget 2×). „Vorher“ mit Planetary-Scans = Commit 1 (45 Treffer, ohne Planetary-Pfad). Der Median mit
  allen 94 synthetischen Planetary-Scans liegt bei 220 ms, über D124s 200 ms (Worst Case, Rechnung im Hintergrund).
- Mutationen, je zurückgenommen: Planetary in `Local` → 9 rot; Area-Test aus → 3; Stellar-Vorrang aus → 1; `surface`
  immer geschrieben → 75; Surface nicht in `Hours` → 2; keine Oberflächenlandungen → 1; Pool-Grenze aus → 2;
  Multi-Stopp {B} aus → 1; kein Planetary-Pfad → 6; Recipe ohne Abschnitt → 1; Offer gegen Stellar → 1; Custom-Start
  immer Hub → 1; Teilung auch Stellar → 1; Rückläufer-Prädikat aus → 1; Details ohne „surface“ → 1; Outpost-Zeile
  öffnet Rezept → 1; keine Abschnittszeilen → 1.
- Zeilen für die v0.10.0-Notes: *New: planetary contracts in the planner – scan them on the surface, then Loops show
  direct runs and shuttles from the outpost, the recipe a "Planetary (surface)" section, and your own plan on the map
  takes them.* *Loops: rows that land on a surface now use the surface time (7 min by default) instead of the station
  time.* *New setting: Per surface landing (Settings › Plan tab).* *Going back to v0.9.2: set Per surface landing to 7
  first (v0.9.2 refuses settings.json with `routes.times.surface`).*
- Wiki (Branch `v0.10.0`, lokal): `Plan-tab.md` Abschnitt „Planetary“, Zeitmodell in Loops; `Preferences.md` Slider.
- Nächste freie D-Nummer: D138.

**E3 (Gate-Befund Martin, 09.12.2026, vor dem Merge):** Loops hatte keinen Area-Schalter, Planetary-Zeilen wären nach
Scans nicht ein-/ausblendbar. Der Area-Filter der Matrix gilt auch für Loops (ein Zustand für Matrix, Karte und Loops
wie der System-Filter, U8; Default Stellar, T13.2), Button in der Loops-Filterzeile direkt vor „Stanton“ (eigener
Button, nur in Loops sichtbar; Matrix und Karte behalten ihren rechts). Filter im ViewModel in `BuildLoops` wie Type
(`InArea`, nicht in `Loops.Rank`): eine Zeile mit mindestens einem Planetary-Vertrag ist planetary, jede andere
stellar, All areas zeigt beide; Local und Interstellar zeigen in Loops keine Zeile. „Start plan“ nimmt die oberste
Zeile des Filters.
- Tests zuerst rot (1), danach grün: App `RoutesViewModelTests` (+1: Stellar zeigt den Ring mit Oberflächenlandung,
  nicht die Lorville-Zeile; Planetary nur die Lorville-Zeile, Start plan nimmt sie; All areas beide; kein Loops-Lauf
  beim Wechsel), der K21a-Zeilentest schaltet auf Planetary, `OverlayRouteXamlTests` prüft den Loops-Button vor dem
  System-Button. Golden unverändert (645 Zeilen, 0 Planetary).
- Mutationen, je zurückgenommen: Area filtert Loops nicht → 1 rot; Oberflächenlandung zählt als Planetary → 2;
  Area-Wechsel rechnet Loops neu → 1.
- Release-Notes-Zeile dazu: *Loops: the Area button (Stellar, Planetary, All areas) now filters the loops too.*
- Gate-Punkt: Area auf Planetary → nach einem Lorville-Scan erscheinen die Zeilen, auf Stellar verschwinden sie wieder.

**E4 (Gate-Befund Martin zu E3, 09.12.2026, vor dem Merge):** Area „Planetary“ und „Local“ zeigten in Loops eine
leere Fläche ohne Hinweis. Leerzustand je Area als Textzeile an der Stelle der Liste (`LoopsNote`, Muster „needs
scans“, keine Notice): Planetary ohne Zeilen → „No planetary loops yet – scan offers at a surface location (Lorville,
an outpost); loops appear from your scans.“; Local und Interstellar → „Loops plan stellar and planetary contracts;
local and interstellar show in the matrix and on the map.“; Stellar und All areas unverändert (dort steht immer
mindestens der LEO-Ring, bisher ohne eigenen Leertext). Vorrang wie bisher: kein Schiff, wird gerechnet, kein System.
- Tests zuerst rot (1), danach grün: App `RoutesViewModelTests` (+1: Stellar ohne Zeile, Planetary leer mit Zeile,
  nach dem Scan Zeile und keine Zeile Text, Local und Interstellar mit Zeile, All areas ohne). Golden unverändert.
- Mutationen, je zurückgenommen: Planetary-Zeile auch mit Zeilen → 1 rot; Local/Interstellar ohne Zeile → 1 rot.

**Abnahme (09.12.2026, Martin):** K21a mit E3 und E4 abgenommen. Danach K21b.

### [x] K20 Pendel-Loops (F20, D135) (09.12.2026)

**Warum:** Martin will die besten Pendelrouten zwischen zwei Orten sehen, hin **und** zurück mit den Verträgen, die ins
Schiff passen (Port Tressler → MIC-L2 → Port Tressler). `LoopKind.Direct` ist ein Vertrag hin und höchstens ein
Rückläufer, der Ring füllt nur den Hinweg.

**Akzeptanz (Startprompt 09.12.2026):**
1. `LoopKind.Shuttle`, Wort `shuttle` in routes.json `kind` (Route und Lauf, additiv in Schema 3) und als viertes
   Type-Wort der Loops-Liste.
2. Je Stanton-Hub (Pyro: je Pickup-Station) zu jedem Ort B: hin jeder A→B-Vertrag (nicht Large/Bulk, Stanton-weit nur
   mit beobachteter Kante), der aufs leere Schiff passt, ≤ 10; zurück ebenso, als Rückläufer an B (`acceptAt` B,
   `collectAt` []). Zeile nur mit Vertrag je Richtung; Landings 2; kein Dedupe gegen Direct.
3. Multi-Stopp-Templates nie Kandidat.
4. Type-Filter „Type: all | ring | direct | system | shuttle“, `routes.loopsType`, unbekanntes Wort → all mit Zeile.
5. Recipe-Ansicht aus einer Shuttle-Zeile zeigt deren Rollen, Kopf „Shuttle: Port Tressler ⇄ MIC-L2 (from Loops)“;
   Start plan wie heute; Stationsleiste an B listet alle Rückläufer.
6. Alle bisherigen Loops-Zeilen bitgleich; Laufzeit kalt höchstens das Doppelte.
7. D135, routes-format, settings-format, Wiki „Plan tab“, DoD.

**Plan (09.12.2026, Branch `feat/k20-shuttle` ab `b91b263`, Freigabe; alle Punkte Präzisierung in der Planphase,
ratifiziert durch Freigabe):**
- A1-Befunde: Recipe-Ansicht zeigte nur `Recipe.For(board)`, auch auf eine Direct-Zeile (→ zweiter Quellpfad über
  `Shown(Recipe)`); 11 Multi-Stopp-Templates mit einelementiger Mehrfachseite, alle planetary, nie auf einem
  Stellar-Board; `TypeOf`/`Title` hatten Default-Zweige („system“, „LEO ring“), die eine Shuttle-Zeile still falsch
  benannt hätten. **B-a:** `Recipe.Pick` nimmt einen Direct, im Pin ist jeder getragene A→B-Vertrag ein Direct.
  **B-b:** Pyro `Solar` hat keinen A→B-Vertrag. **B-c/B-d:** v0.9.2 lehnt `routes.loopsType` (unbekannter Schlüssel)
  und eine Route `kind: "shuttle"` (ganze routes.json) ab.
- P1 `Recipe.Pick(…, directs)`, Default 1 (bitgleich), Shuttle `directs: 10`. P2 Rolle als „mit Ziel B angeboten“
  (`Recipe.Role(t, [B])`), nicht `Farthest`; ein Template darf in beiden Richtungen vorkommen. P3 Ziele = Dropoffs bzw.
  beobachtete Ziele ohne S, Oberflächen-Orte eingeschlossen. P4 Pyro dieselbe Funktion, im Pin 0 Zeilen. P5
  Multi-Stopp-Ausnahme gestrichen. P6 `loopsType` nur geschrieben, wenn nicht `all`. P7 Filter im ViewModel, Start plan
  nimmt die oberste Zeile des Filters. P8 Recipe aus der Shuttle-Zeile im bestehenden Zeilenformat (`Back · … · accept
  at B`), Kopf über `HubLabel`, Hub-Button beendet die Ansicht; die Zeile gilt nur für die Loops der aktuellen
  Eingaben. P9 `Shuttle` ans Ende von `LoopKind`. P10 Titel „S ⇄ B“, Glyphe ⇄ per WPF-Fallback (Sichtprüfung). P11
  Rückläufer an B einzeln simuliert wie heute (D126). P12 Golden von Hand (`LoopsGoldenTests`, `CARGOPLAN_LOOPS_GOLDEN`).

**Stand (09.12.2026, vor der Abnahme):**
- Tests zuerst rot (Compile-Fehler an `Pick(directs:)`, `TypeLabel`, `RoutesSettings.LoopsType`/`Type`), danach grün:
  Core `LoopsTests` (+5: PT ⇄ MIC-L2 mit drei hin und zwei zurück, MIC-L5 ohne Rückweg keine Zeile; Multi-Stopp;
  Stanton-weit ohne/mit Kante; Pyro mit Zwillingen; Route.From → Leiste mit allen Rückläufern an B, `LoopKey` des
  Laufs), `RecipeTests` (+1), `RoutesFileTests` (+1, Rundweg im Zustand der Leiste an B: `at`, `departedUtc`, drei
  Rückläufer offen/seen/filled, Lauf `shuttle`), `LoopsBaselineTests` (+1, Pin); App `RoutesViewModelTests` (+4),
  `SettingsStoreTests` (+6).
- Golden (`LoopsGoldenTests`, Hull A/B/C × Senior/Master, Release): 160 Zeilen bitgleich mit dem Stand vor dem Code,
  72 Shuttle-Zeilen dazu.
- Pin, Hull B Senior: Port Tressler ⇄ MIC-L1/L2/L5 je 402.000 aUEC (3 hin: Rookie Small, Junior Small, Experienced
  Medium = 480/512 SCU; 3 zurück: Rookie Small, Rookie XS, Rookie Medium), MIC-L3/L4 je 305.000 (1 zurück); S4DC05 ohne
  Rückweg keine Zeile. Pyro: 0 Shuttles.
- Laufzeit (`LoopsTimingTests`, Release, je 2–3 Läufe):

  | Schiff, Rang | Loops vorher → nachher | kalt vorher | kalt nachher | Median vorher | Median nachher | Cache |
  |---|---|---|---|---|---|---|
  | Hull B, Master | 43 → 61 | 285–353 ms | 405–444 ms | 111–125 ms | 148–152 ms | 5–7 → 5 ms |
  | Hull B, Senior | 43 → 61 | 88–107 ms | 133–140 ms | 89–94 ms | 133–138 ms | 3–4 → 4 ms |
  | Hull A, Master | 33 → 51 | 105–109 ms | 112–119 ms | 33 ms | 43–44 ms | 13–14 → 18–20 ms |

  Kalt ≈ 1,3× (Budget 2×). Hull C (FrozenShips) liefert vorher wie nachher nur den LEO-Ring: unverändert, nicht K20.
- Mutationen, je per Edit zurückgenommen: Shuttle mit einem Direct → 2 rot; Rückweg ohne `AcceptedAt` → 4 rot; Zeile
  ohne Rückweg → 3 rot; Multi-Stopp zugelassen → 2 rot; `TypeOf` ohne Shuttle-Zweig → die ganze VM-Testklasse rot
  (Typ-Initialisierer von `Types`); `loopsType` immer geschrieben → 2 rot.
- Zeilen für die v0.10.0-Notes: *New: shuttle loops – the best runs from a hub to one station and back, with every
  contract that fits each way; a Type button in the Loops view.* *Going back to v0.9.2: end a shuttle plan first (v0.9.2
  refuses a routes.json whose plan is a shuttle) and set Type to all (v0.9.2 refuses settings.json with
  `routes.loopsType`).*
- Wiki `Plan-tab.md` (Branch `v0.10.0`, lokal): Type-Button, Shuttle in der Loops-Liste, Klick auf eine Shuttle-Zeile.

**Abnahme (09.12.2026, Martin):** K20 abgenommen. Danach K21a.

### [x] B21 Doppelte Schiffsdatei im Loader (09.12.2026)

**Warum:** `ships-2026.12` liefert `hyun.json` („GAMA Hyun“) und `hy_n.json` („GAMA Hyūn“), beide `modelKey: gama-hyun`,
gleiches Raster; die Schiffsliste zeigt die Hyun doppelt. Kriterium aus Halt 1 v0.9.1 (Backlog-Zeile unten): gleicher
`modelKey` **und** gleicher normalisierter Name (NFD ohne Klasse Mn, Groß/Klein, Leerzeichen) → Duplikat; die neuere
Datei (`source`-Zeitstempel) gewinnt, eine Notice nennt die verworfene. Termin 17.12.2026.

**Akzeptanz:**
1. Mit `ships-2026.12` genau ein GAMA Hyun in der Schiffsliste (`hy_n`), beim Start die Notice
   „Ship file hyun.json skipped: same ship as hy_n.json (newer).“ und eine Logzeile „Ship data“.
2. Die Varianten mit gleichem `modelKey` (4 × `anvl-carrack`, 3 × `argo-mole`, 2 × `anvl-valkyrie`,
   2 × `cnou-mustang-alpha`) bleiben in Pin und `ships-2026.12`.
3. settings.json `ship: hyun` → Start mit `hy_n`, keine Hull-A-Notice, settings.json bleibt `hyun`; plan.json
   `shipId: hyun` → kein Replan, `shipId` bleibt `hyun` (Save nach Laden schreibt die gespeicherte Id unverändert).
4. CLI (`plan`, `ships --version`) nennt die verworfene Datei auf stderr („Skipped: …“).
5. Mutationen (nur `modelKey`; Name ohne NFD; ältere Datei gewinnt; keine Notice) je mindestens ein roter Test.
6. D137, Doku, DoD (build, test, format).

**Plan (09.12.2026, Branch `fix/b21-ship-duplicates` ab `c7bab4c`, Freigabe mit K1, E1; alle Punkte Präzisierung in
der Planphase, ratifiziert durch Freigabe):**
- P1 Ort: Core `ShipLoader.LoadAll`, nach dem Lesen, vor den Modulen; `ShipCatalog` führt die verworfenen Dateien.
  Gilt für App, CLI, Baseline und Download gleich.
- P2 Alte Id: verworfen → Gewinner (`ShipCatalog.FindOrWinner`). Kamera, Recent und gemessene Loops unter der alten Id
  gehen verloren: bewusste Grenze (ein Schiff, keine Läufe damit), nicht abgefangen.
- P3 Notice wie Akzeptanz 1, bei mehreren „(+N more)“ wie Outlines; eigene Quelle `NoticeSource.ShipDuplicates`, einmal
  beim Start für den Lauf, nicht in „Not loaded“. Logzeile je Paar, CLI nach stderr.
- P4 Pin bleibt `ships-2026.11.2` bis Release v0.10.0 (D113); Datentest gegen `ships-2026.12` von Hand per
  `CARGOPLAN_SHIP_DATA`, CI prüft das Hyun-Paar über Fixtures.
- P5 Zeitstempel = letzter ISO-Treffer in `source` (`yyyy-MM-dd`, optional `THH:mm[:ss[.fff]]Z`, UTC); kein Treffer = älteste.
- P6 Gleichstand: ordinal kleinere Id gewinnt, Text „(same date)“ statt „(newer)“.
- P7 `hull_a` verliert nie. P8 Gruppen > 2: ein Gewinner, jede andere Datei ein Eintrag; ohne `modelKey` nie Duplikat.
- P9 Ein Modul auf die verworfene Id bekommt die heutige Problemzeile. P10 D137 (D135/D136 reserviert).
- K1 Keine stille Umschreibung gespeicherter Ids: `FindOrWinner` löst bei jedem Laden auf (`ShipChoices.Resolve`,
  `ShowPlan`, `CrateCap`-Prüfung); eine neue Id wird nur geschrieben, wenn der Spieler ein Schiff aktiv wählt. Grund:
  Rückweg auf v0.9.2 (Pin ohne `hy_n`) und Daten-Fix (vermutlich wieder nur `hyun.json`). Replan-Pfad und D59 unverändert.
- E1 D137 nennt: verschwindet `hy_n.json` mit `ships-2026.12.1`, fallen Spieler, die `hy_n` aktiv gewählt haben, einmal
  auf Hull A (D59); hinnehmbar, Zeile für die Release-Notes des Data-Release vormerken (Shipdata-TASKS).
- K1a Umsetzung (Rückfrage nach dem Grep: eine Plan-Id `hyun` im Speicher bricht `LoadPlan.EnsureBelongsTo`,
  `RouteProgress`, `LoadPlanner`): **Übersetzen an der Dateigrenze.** `PlanFile.ReadContent(…, sameShip)` liest den Plan
  als `hy_n` (Rasterprüfung normal), `PlanLoad.FileShipId` trägt `hyun`, `PlanSaver` schreibt sie per
  `PlanFile.Write(…, fileShipId)` zurück, bis ein Schiffswechsel im Header sie löscht. Core bleibt strikt. Rundweg-Tests
  zuerst rot (Lehre B18). `ShowPlan` braucht dadurch keine Änderung.

**Stand (09.12.2026, vor der Abnahme):**
- Tests zuerst rot (Compile-Fehler an `ShipDuplicate`, `Duplicates`, `FindOrWinner`, `ReplacedBy`, den neuen Überladungen
  von `ReadContent`/`Write`), danach grün: `ShipDuplicateTests` (24 Fälle), `ShipDuplicateDataTests` (Baseline immer,
  ships-2026.12 von Hand: grün), `PlanFileSameShipTests` (6), App: `ShipChoicesTests` (+3), `OverlayViewModelTests` (+2,
  A13 mit Outlines und Schiffswechsel), `PlanSaverTests` (+4: Rundweg byteidentisch, Änderung behält `hyun`, aktiver
  Wechsel schreibt die neue Id, ohne Duplikat Identität). `ShipLoaderTests.ShipFolder` wiederverwendet (internal statt private).
- Mutationen, je per Edit zurückgenommen: nur `modelKey` → 5 rot (Varianten-Test, Baseline-Datentest); Name ohne NFD →
  8 rot, dazu der Hand-Datentest gegen ships-2026.12; ältere Datei gewinnt → 15 rot; Notice-Text immer null → 2 rot;
  zusätzlich PlanSaver ohne Datei-Id → 2 rot (Rundweg). Das `SetNotice` in `App.xaml.cs` selbst deckt kein Test (Wurzel
  der Komposition), nur der Start in der Abnahme.
- CLI `ships --version` mit Martins Profil: `Ship file hyun.json skipped: same ship as hy_n.json (newer).` auf stderr,
  dann `ships-2026.12 (downloaded) …`. Präzisierung bei der Umsetzung: die CLI schreibt die Meldung ohne Präfix
  „Skipped: “, weil sie selbst mit „… skipped: …“ beginnt.
- H3: `docs/nexus/description.bbcode` Zeile 36 („GAMA Hyun twice …“) bleibt bis zum Daten-Fix; Wiki nicht im Repo, nicht geprüft.

**Abnahme (09.12.2026, Martin):** B21 abgenommen; CLI-Meldung ohne Präfix „Skipped: “ bestätigt. Danach K20.

### [x] T13.9 Hauling-Daten nach dem ersten Frame laden (08.12.2026)

**Warum:** v0.8.0 zeichnet den ersten Frame im Median 79 ms später als v0.7.0 (785 zu 706 ms, Hauling allein 39 ms),
v0.9.1 kalt 1 432 ms (Auslöser der Backlog-Zeile, Release v0.9.2 Halt 3). Vor dem Fenster laufen heute synchron Hauling
(38–48 ms), routes.json lesen (17–20 ms) und das Matching (9–10 ms), und der Loops-Startlauf (≈ 260 ms auf dem Pool)
startet beim Aufbau des Overlays; in Martins Log vom 07.12. endet er in allen drei Starts 9–25 ms vor dem ersten Frame.

**Akzeptanz:**
- Erster Frame im Median im Bereich von v0.7.0 (706 ms) bei leerem Datenordner, über dem Spiel, abwechselnd gegen
  v0.7.0 und v0.9.2; Martins Datenordner als zweite Zeile. Tabelle vorher/nachher unten.
- Cargo-Reiter im ersten Frame bildgleich zu v0.9.2 (Kurznamen, Plan-Block, Stationsleiste einer laufenden Route):
  Sichtprüfung Martin über dem Spiel.
- Plan-Reiter zeigt bis zum Laden eine Zeile „Loading hauling data …“ (kein Spinner), danach Matrix, Recipe, Loops, Map
  wie heute; genau ein Loops-Lauf nach dem Laden.
- Ein Scan kurz nach dem Start füllt bzw. markiert wie heute (der Scan wartet auf die Templates).
- `tools/measure-first-frame.ps1` im Repo; Messtabellen in diesem Abschnitt.

**Plan (08.12.2026, Branch `perf/t13-9-late-load` ab `dd6c681`, Freigabe mit K1, K2, E1):**

1. Basislinie vor dem Code mit `tools/measure-first-frame.ps1` (Build-Ordner, Datenordner, Starts; wartet auf
   `Start: overlay first frame`, beendet den Prozess, Median; erster Start der Serie getrennt ausgewiesen = kalt).
2. Tests zuerst rot: `HaulingFiles` in zwei Stufen, `RoutesViewModel`-Ladezustand mit genau einem `LoopInputsChanged`
   nach `Load`, Plan-Block mit Positionen allein, `ScanRunner` wartet auf `ready`.
3. Core: `HaulingFiles.LoadPositions` (sync) und `LoadTemplates` (spät); `Load` = beide Stufen.
4. App: `RoutesViewModel` ohne Daten im Ladezustand + `Load`; `ActiveRouteViewModel` mit Positionen, `UseTemplates`;
   `ScanRunner` mit `ready`; `App.xaml.cs` lädt Stufe 2, Matching und den ersten Loops-Lauf nach `ContentRendered`.
5. Halt 1 (Messpunkt, K1): Stufe 1 (Positionen + routes.json), drei Starts, Median, beide Datenordner; Stopp nur bei
   Regression gegen den heutigen synchronen Anteil derselben Lesevorgänge.
6. Halt 2 (Gate): erster Frame, Sichtprüfung Cargo-Reiter mit laufender Route.
7. D118-Addendum T13.9, `docs/hauling-data-format.md`, CLAUDE.md; danach Dependabot #37 bei grünen Checks auf Martins
   Wort.

Befunde vor dem Code (Auflagen a–c, Freigabe):
- a) Der Plan-Block braucht keine Templates: `Placeholder` trägt Titel, Reward, Legs und Ziele aus routes.json;
  `ActiveRouteViewModel` zeichnet mit `_positions` allein, Templates nur in `Route.Adopt`, `Route.Finish`, `Match`.
- b) routes.json lesen kostet heute schon 17–20 ms synchron (56 KB, 91 Beobachtungen). Halt 1 ist deshalb ein
  Messpunkt, kein Stopp (K1).
- c) Leser beim Start: `HaulingFiles.Load` (Startpfad), `RoutesBook.Load` (Positionen), `ObserveAtStart` (Templates),
  `RoutesViewModel`-ctor (Matrix), `OverlayViewModel.Routes` init → `ShowShip` → `AskForLoops` (Loops-Startlauf E1
  T13.4), Wiederherstellung Rang/Fraktion/Hub/Sort aus settings.json (keine Hauling-Daten), `ActiveRouteViewModel`-ctor,
  `PlaceShort` (Positionen), `routesBook.Recorded` und der Scan (`FitOf`, `See`, `Fill`: Templates); `--measure-frames`
  bleibt bei `HaulingFiles.Load`.

Präzisierungen in der Planphase, ratifiziert durch Freigabe:
- P1 Task-ID T13.9 statt T13.8 (T13.8 = Release v0.8.0; die Backlog-Zeile nannte den Fundort). K19–K21 behalten ihre
  Nummern.
- P2 Cargo-Reiter exakt wie heute: `positions.json` und `routes.json` bleiben vor dem ersten Frame; Templates, Matching,
  Matrix und Loops-Lauf danach.
- P3 Das späte Laden startet bei `ContentRendered`, nicht parallel zum Start (keine Konkurrenz mit dem Fensteraufbau;
  Matrix ≈ 50 ms später sichtbar).
- P4 Randfall: `hauling-templates.json` kaputt, `positions.json` gut → Kurznamen im Cargo-Reiter bleiben, der
  Plan-Reiter sagt „can't be used“ wie heute.
- P5 Entscheidung als D118-Addendum T13.9, D135/D136 bleiben für K20/K21a.
- K1 Halt 1 ohne Stopp (siehe b); einzige Stoppbedingung: Regression der Stufe 1.
- K2 Messskript `tools/measure-first-frame.ps1` im Repo, Scratchpad nur für Publish-Ausgaben und ZIPs.
- E1 Backlog-Zeile „routes.json-Lesen“ (unten).

**Umsetzung (08.12.2026, `7c9dd77`):** Tests zuerst rot (Compile-Fehler in allen fünf Testdateien an den neuen APIs),
danach grün; Mutation: ohne `await ready`, ohne `AskForLoops` in `Load` und „Finish“ ohne Template-Bedingung werden genau
die drei neuen Tests rot. Fund: Ladezeile und Filterzeile des Plan-Reiters waren `Mode=OneTime` gebunden und wären dem
späten Laden nie gefolgt; jetzt `OneWay`.

**Messung (08.12.2026, über dem Spiel, SC vorne, `tools/measure-first-frame.ps1`, je Start frischer Datenordner,
Builds abwechselnd je Runde; `main` und Branch als Release-Publish self-contained, v0.7.0 und v0.9.2 aus den ZIPs):**

| Serie | Build | Starts (ms) | kalt (1.) | Median |
|---|---|---|---|---|
| A, leerer Datenordner | v0.7.0 | 984, 722, 729 | 984 | **729** |
| A | v0.9.2 | 1 088, 829, 826 | 1 088 | **829** |
| A | `main` (`dd6c681`) | 838, 825, 821 | 838 | **825** |
| A | Branch (`7c9dd77`) | 942, 767, 766 | 942 | **767** |
| B, Martins Datenordner (Plan-Reiter gewählt, 91 Beobachtungen, 3 Missionen, `ships-2026.12`) | `main` | 1 542, 1 505, 1 501 | 1 542 | **1 505** |
| B | Branch | 1 075, 1 087, 1 057 | 1 075 | **1 075** |

Halt 1 (Messpunkt, K1), synchrone Stufe des Branch in Serie B: Positionen 15 / 18 / 16 ms, routes.json 30 / 33 / 30 ms
(davon Lesen 26 / 29 / 26), Median **16 + 30 = 46 ms**; `main` davor synchron: Hauling 50 / 54 / 59 ms + routes.json
lesen ≈ 26 ms + Matching ≈ 10 ms. Keine Regression, kein Stopp. Serie A: Positionen 17 / 11 / 11 ms (leere
routes.json 0–1 ms). Die Positionen tragen jetzt den Kaltstart des JSON-Lesens, der vorher im Hauling-Block steckte.

Ergebnis gegen das Ziel: leerer Ordner −58 ms gegen `main` (767 zu 825), +38 ms gegen v0.7.0 (729, heute gemessen;
706 in Halt 3 v0.8.0); Martins Ordner −430 ms (1 075 zu 1 505), dort bleibt der erste Frame über 1 s.

**Abnahme (Martin, 08.12.2026): Halt 2 bestanden, +38 ms gegen v0.7.0 akzeptiert.**

| Kriterium | Ergebnis |
|---|---|
| Erster Frame im Bereich von v0.7.0 | **erfüllt (Martin):** 767 zu 729 ms Median, leerer Ordner, über dem Spiel; +38 ms akzeptiert |
| Cargo-Reiter im ersten Frame bildgleich zu v0.9.2 | **bestanden:** Sichtprüfung Martin über dem Spiel mit laufender Route (Gate-Ordner, abwechselnd v0.9.2 und Branch); Test `The_block_and_the_bar_draw_from_the_positions_alone_before_the_templates_come` |
| Plan-Reiter: Ladezeile, danach wie heute, genau ein Loops-Lauf | **bestanden:** Sichtprüfung Martin; Tests `Until_the_hauling_data_come_…`, `The_late_data_show_…_ask_for_the_loops_once` |
| Scan kurz nach dem Start wie heute | **erfüllt:** `ScanRunner` wartet auf die Templates, Test `A_scan_waits_for_the_hauling_data_and_then_runs_as_ever` |
| Messskript im Repo, Tabellen hier | **erfüllt:** `tools/measure-first-frame.ps1`, Tabelle oben |

Doku: D118-Addendum T13.9, `docs/hauling-data-format.md` (Addendum T13.9), CLAUDE.md (Struktur, Befehle).


### [x] K19 Karte: Panel-Farben und Zoom (F18, F19) (08.12.2026)

**Warum:** Das Missions-Panel der Karte (`EdgePanel`, T13.7c) hat keine eigene Farbe: Hintergrund ist der
Fensterhintergrund auf 100 % Deckkraft (`WindowOpaqueBackgroundBrush`, bei Martins Look cyan), Rand und Text die
Legendenfarbe (F18). Kanten in ähnliche Richtung liegen bei 6× noch übereinander (Port Tressler, MIC-L1, MIC-L2), der
Zoom endet zu früh (F19).

**Akzeptanz (Bild-Gate, Martin):** Panel in beiden Extrem-Looks lesbar; Farben im Settings-Fenster ändern → Panel und
Leiste unter der Karte folgen sofort; Port Tressler bei 24× – MIC-L1, MIC-L2 und die Fernkanten einzeln anklickbar;
Neustart behält den Look. Gate-Material: Bild von Port Tressler bei 6× und 24× (Knoten und Labels konstant in
Bildschirmpixeln, Pfeile ab √3); Rückweg auf v0.9.2 gemessen (settings.json und Look-Import).

**Plan (08.12.2026, Branch `feat/k19-map-panel-zoom` ab `d93ef9d`, Freigabe mit K1, E1, E2):**

1. Tests zuerst rot: `appearance.map` fehlend / Default / eigen / ungültig in settings.json und Look-Datei, Look-Gleichheit
   Preset ↔ Custom, `ThemeResources` mit zwei Brushes, WCAG-Kontrast des Defaults ≥ 7:1, `MaxZoom` 24 mit Clamp,
   `ArrowsFromZoom` = √3, Treffertest bei 24× um Port Tressler.
2. App: `MapAppearance(PanelBackground, PanelForeground)` nach dem Muster `PlanAppearance` (`OwnOnly`, `EffectiveMap`,
   `AppearanceRules`, `LookFile`, `ThemeResources`, zwei `ColourField`s, Reset im Abschnitt „Plan tab“).
3. XAML: Panel-Hintergrund und -Rand aus `map`; Text der Missionszeilen, Kopf- und Summenzeilen in Panel und Leiste aus
   `map.panelForeground`; Status-Run bleibt Notice-Farbe; Buttons in Panel und Leiste ebenfalls (P7).
4. Zoom: `MaxZoom` 6 → 24, `ArrowsFromZoom` als Konstante √3; `RouteMapTimingTests` je Rad-Raste auch bei 24×.
5. Doku: D128-Addendum K19 (mit D30), `docs/settings-format.md` (`appearance.map`, Rückweg), CLAUDE.md.
6. Bild-Gate (Martin) mit Bildern bei 6× / 24× und Rückweg-Messung.

Präzisierungen in der Planphase, ratifiziert durch Freigabe:
- P1 (mit K1): `map.panelBackground` gilt nur für das Panel (deckend über der Karte); `map.panelForeground` für Panel
  und Leiste unter der Karte. Die Leiste bleibt auf dem Fensterhintergrund wie die Legende; zeigt das Gate sie im
  hellsten Look unlesbar, entscheidet Martin dort.
- P2 `ArrowsFromZoom` fest √3 ≈ 1,73 (das geometrische Mittel ergäbe mit 24 3,46).
- P3 `appearance.map` nur geschrieben, wenn nicht Default (v0.9.2 lehnt einen unbekannten Schlüssel in `appearance` ab,
  `UnmappedMemberHandling.Disallow`).
- P4 Reset im Abschnitt „Plan tab“ nimmt die Map-Farben mit (D30).
- P5 WCAG-Kontrast ≥ 7:1 statt ΔE gegen die Stopfarben (der Text ist unbunt).
- P6 D128-Addendum statt neuer D-Nummer (D135/D136 bleiben für K20/K21a).
- E1 24× am gerenderten Bild: `RenderTargetBitmap` von Port Tressler bei 6× und 24× ins Gate-Material.
- E2 Rückweg auch für die Look-Datei: v0.9.2 am Download, settings.json und Look-Import; die Zeile für die
  v0.10.0-Notes nennt beides.
- P7 [+], [−], × und „Clear“ in Panel und Leiste nehmen `map.panelForeground`; der Rahmen eines Text-Buttons folgt seiner
  Textfarbe (`TemplateBinding Foreground`, alle anderen Buttons unverändert). Sonst verschwinden sie bei eigenen Farben.
- P8 F19 bleibt offen: Kollineare Kanten sind zoomunabhängig (Befund unten); K19 behält 24× für Knoten und die übrigen
  Kanten, die Trennung kommt mit K19b (Bogenkanten), kein Bündel-Panel.

**Abnahme (08.12.2026, Martin):** Bild-Gate der Farben bestanden; F19 bleibt offen (P8 → K19b).

**Stand (08.12.2026, vor dem Bild-Gate):**
- Tests zuerst rot: 26 Compile-Fehler (`MapAppearance`, `Map`, `EffectiveMap`, Theme-Keys); der 24×-Test fiel zur
  Laufzeit an `MaxZoom`. Mutationen: `ArrowsFromZoom` = √(Min · Max) → 2 rot; Map-Textfarbe = Legendenfarbe → 1 rot.
- Buttons in Panel und Leiste: P7 (Präzisierung in der Planphase, ratifiziert durch Freigabe).
- E1, gemessen (Pin, 1100 × 700, Rang senior, Stanton): Knoten je bei 24× zentriert auf der Scheibe getroffen;
  Scheiben und Label-Größe bei 6× und 24× gleich. Bilder per `CARGOPLAN_MAP_PNG` (`map-Stanton-tressler-6x.png`,
  `-24x.png`). **Befund (P8, F19 bleibt offen → K19b):** Kanten je Knoten mit ±2 px Zieltoleranz einzeln treffbar (Pixel der
  eigenen Linie, alle 5 Querversätze treffen sie):

  | Kanten | 6× | 24× |
  |---|---|---|
  | auf der Achse MIC-L2 – Port Tressler – MIC-L1 – MIC-L3 (Tressler ↔ L1, ↔ L2, ↔ L3, L1 ↔ L2, L1/L2 → L3) | 0 px | 0 px |
  | Port Tressler → microTech (surface) | 143 px | 475 px |
  | zu MIC-L4, MIC-L5 | 373–543 px | 373–546 px |

  Die Lagrange-Punkte liegen auf der Linie Stern–Planet, Port Tressler fast darauf; Zoom spreizt Knoten, keine
  kollinearen Linien (sie liegen 3 px versetzt übereinander, `TwoWayOffsetPx`). 24× löst F19 für diese Achse nicht.
- Rad-Raste (`RouteMapTimingTests`, Release, Median aus 3 Läufen): ab Fit Stanton 1,20 ms, Pyro 2,03 ms; um 24×
  Stanton 1,25 ms, Pyro 2,27 ms. Max-Ausreißer bis 12,6 ms auch ab Fit (150 Proben, nicht 24×-spezifisch).
- **Rückweg v0.9.2 (Download `SC-CargoPlan-v0.9.2-win-x64.zip`):**

  | Datei | ohne eigene Map-Farben | mit eigenen Map-Farben |
  |---|---|---|
  | settings.json (`--data-dir`) | liest wie bisher | „Settings not loaded, using defaults (The JSON property 'map' could not be mapped to any .NET member contained in type 'CargoPlan.App.Settings.AppearanceSettings'.)“, Defaults, `.bak` beim ersten Speichern |
  | Look-Export (v0.9.2-`LookFile.Read` per Reflection) | importiert, keine Zeile | ganze Datei abgelehnt: „The JSON property 'map' could not be mapped to any .NET member contained in type 'CargoPlan.App.Settings.LookAppearance'.“ |

  Zeile für die v0.10.0-Notes: *Going back to v0.9.2 with map panel colours of your own: v0.9.2 ignores settings.json and
  starts with defaults (your file is kept as settings.json.bak), and refuses a look file exported with them; reset the
  "Plan tab" colours before going back.*

### [x] K19b Karte: Bogenkanten (F19) (08.12.2026)

**Warum:** K19 hat gemessen, dass kollineare Kanten zoomunabhängig übereinanderliegen: MIC-L1/L2/L3 liegen auf der
Geraden Stern–microTech, Port Tressler dicht daran; die vier Achsenkanten um Port Tressler sind mit ±2 px Zieltoleranz
bei 6× und 24× auf 0 px einzeln treffbar (Tabelle in K19). Vor K21b, das „Karte bitgleich“ verlangt: K19b ändert die
Map-Bilder.

**Auftrag (Martin, 08.12.2026):**
- Kanten als flache Bögen statt Geraden (quadratische Bézier; Standard in Graphdarstellungen, z. B. D3 linkArc, Gephi).
- Wölbung in Bildschirmpixeln, proportional zur Kantenlänge auf dem Bildschirm, geklemmt (Vorschlag 8–40 px; Bild-Gate
  entscheidet). Kollineare Kanten verschiedener Länge bekommen verschiedene Bögen und trennen sich in der Mitte um die
  Differenz – bei jedem Zoom.
- Seite deterministisch: immer rechts in kanonischer Richtung (vom sternnäheren Knoten aus), damit das Bild stabil ist
  und Hin/Rück nicht wandert. Beide Richtungen bleiben eine Kante mit Panel wie heute.
- Pfeile, Route-Markierung (violett), Fokus-Dimmung folgen der Kurve (Tangente am Stützpunkt).
- Treffertest: Abstand zum Bogen über ~16 Stützpunkte, `NodeHitPx` unverändert. Rad-Raste weiter im 5-ms-Budget,
  Messung wie K19.
- Tests zuerst (rot): Bogen degeneriert bei sehr kurzen Kanten zur Geraden (Wölbung ≥ Minimum erst ab Mindestlänge);
  zwei kollineare Kanten verschiedener Länge haben in der Mitte ≥ 8 px Abstand bei 1× und bei 24×; Treffertest trifft
  jede der vier Achsenkanten um Port Tressler einzeln (K19-Tabelle als Soll, 0 px → > 0 px); Seite der Wölbung
  unabhängig von der Reihenfolge der Endpunkte.
- Baselines: Map-Bilder ändern sich – neue Baselines, kein „bitgleich“ gegen heute.
- Doku: D128-Addendum (Bogen statt Gerade; Gegenargument: Bögen suggerieren Flugbahnen, die es nicht gibt – Konsequenz:
  Wölbung klein halten), CLAUDE.md Zeile Karte, Wiki „Plan tab“ ein Satz.

**Akzeptanz (Bild-Gate, Martin):** Port Tressler bei 1×, 6×, 24× – vier Achsenkanten unterscheidbar und einzeln
anklickbar; Stanton gesamt bei Fit nicht unruhiger als heute. Fallback bei Ablehnung: Gerade bleibt, F19 zurück ins
Backlog mit Auslöser.

Branch `feat/k19b-arc-edges` ab `main` nach dem K19-Merge; Plan zur Freigabe (A7).

**Plan (08.12.2026, Branch `feat/k19b-arc-edges` ab `1674b44`, Freigabe mit E1, E2):**

0. Vorher-Bilder auf `main` (`CARGOPLAN_MAP_PNG`), fürs Gate „nicht unruhiger als heute“.
1. Tests zuerst rot: Core `Bend` (0, 40, 80, 400, 800 px), Martins 24×-Fall, Seite unabhängig von der Reihenfolge,
   Zweiweg ±3 px, Ränder, `Nearest` über Bögen; App Achsen-Test (K19-Maß), Helfer auf Bögen, Scheitel statt Sehnenmitte.
2. Core `MapGeometry`: `MapArc`, `Bend`, `Arc` (ersetzt `Line`), `Nearest`/`Distance` über Bögen.
3. App `RouteMapView`: jede Linie zwischen zwei Knoten als Bogen, Pfeil und Beobachtungspunkt am Scheitel, Treffertest am Bogen.
4. Messung `RouteMapTimingTests` gegen K19.
5. Doku: D128-Addendum K19b, CLAUDE.md, Wiki `Plan-tab.md` (Branch `v0.10.0`, lokal), TASKS.md.
6. Bild-Gate (Martin).

Präzisierungen in der Planphase, ratifiziert durch Freigabe:
- P1 Knick statt harter Klemme: h = k · Länge bis zum Knick, darüber Knick + (k/4) · (Länge − Knick/k); zwei benannte
  Konstanten `BendPerPx` k = 0,1 und `BendKneePx` = 40 px, k/4 abgeleitet. Test: zwei kollineare Kanten mit gleicher Mitte
  und Längenverhältnis 2 trennen sich bei 24× um ≥ 8 px in der Mitte (der Fall, den die harte Klemme reißt).
- P2 Unten stetig: keine Klemme auf 8 px, k · Länge erreicht 8 px ab 80 px; kein Sprung beim Zoomen.
- P3 Alle Linien zwischen zwei Knoten folgen dem Bogen ihrer Kante: Verträge von Route und Entwurf, Extras, Flugfolge
  (ohne Zweiweg-Versatz), damit die Punkte der Folge auf dem Vertrag bleiben (Bedingung 1 aus 7a/7b).
- P4 „Sternnäher“ in der Lage, wie gezeichnet; Gleichstand: kleineres x, dann y. Gleich gerichtete kollineare Kanten
  bekommen absichtlich dieselbe Seite (Trennung über die Länge, nicht über Alternieren).
- P5 Achsenkanten = alle gerichteten Kanten der K19-Zeile unter Senior/Stanton (10 statt „vier“).
- P6 `MapGeometry.Line` und Segment-`Nearest` ersetzt, nicht daneben gebaut (A1).
- P7 K19b vor K20/K21a (Startprompt), Reihenfolge-Zeile oben.
- P8 Wiki: auch „0.5× to 6×“ → „0.5× to 24×“ (Rest aus K19).
- E1 Achsen-Test hart bei 6× und 24×, bei 1× nur ausgegeben; bei Fit sind die L-Punkte zum Auswählen zu dicht, zoomen.
- E2 „≤ 40 px bei Fit“ ist Gate-Richtschnur; Halt nur bei einer längsten Kante über ~800 px; k nicht verkleinern.
- E3 (Rückfrage nach der Messung, Martin): Tressler → MIC-L1 ist bei 6× und 7× nicht einzeln treffbar (das MIC-L3-Paar
  liegt 4–6 px daneben), hart erst ab 8×; alle übrigen Achsenkanten hart bei 6×, alle bei 24×.
- E4 Gleichstand mit relativer Toleranz 1e-9: MIC-L3 liegt exakt gespiegelt zu Port Tressler, ohne Toleranz entschiede
  das Rundungsrauschen der Projektion die Seite je Zoom neu (Test `Ends_as_far_from_the_star_up_to_rounding_keep_one_side`).
- E5 Die px-Tabelle des Achsen-Tests nur mit `CARGOPLAN_MAP_PNG` (Handlauf, ≈ 10 s); im Standardlauf bricht er je Kante am
  ersten eigenen Punkt ab (1 s).

**Abnahme (08.12.2026, Martin): Bild-Gate bestanden, F19 geschlossen.**

| Kriterium | Ergebnis |
|---|---|
| Port Tressler bei 6× und 24×: Achsenkanten unterscheidbar und einzeln anklickbar | **bestanden:** 24× alle 10 (219–764 px), 6× 9 von 10 (40–477 px), Tressler → MIC-L1 ab 8× (E3); Test `The_axis_edges_about_Port_Tressler_are_hit_one_by_one_at_6x_and_24x`; Bild-Gate Martin |
| Port Tressler bei 1× | **erfüllt nach E1:** nur ausgegeben, nicht schlechter als K19 (dort 0 px); MIC-L1 → MIC-L3 328 px, Tressler → MIC-L3 148 px |
| Stanton gesamt bei Fit nicht unruhiger als heute | **bestanden:** Bild-Gate Martin, vorher/nachher; längste Kante 584 px, Wölbung 44,8 px (E2) |
| Bogen degeneriert bei kurzen Kanten zur Geraden, Wölbung ≥ 8 px erst ab Mindestlänge | **erfüllt:** `A_very_short_edge_is_a_straight_line`, `The_bend_grows_…` (0 / 4 / 8 / 40 / 50 px), `The_bend_grows_strictly_with_the_length` |
| Zwei kollineare Kanten gleicher Mitte, Längenverhältnis 2, ≥ 8 px in der Mitte bei 24× | **erfüllt:** `Two_collinear_edges_…(zoom: 1 / 24)`; Mutation harte Klemme → rot |
| Seite unabhängig von der Reihenfolge der Endpunkte | **erfüllt:** `The_side_is_right_of_the_way_out_from_the_star_…`, `Ends_as_far_from_the_star_up_to_rounding_keep_one_side`; Mutation eigene Richtung → 2 rot |
| Pfeile, Route, Fokus-Dimmung folgen der Kurve | **erfüllt:** Pfeil am Scheitel (`An_arrow_head_sits_in_the_middle_…`), Route/Extras/Flugfolge auf dem Bogen (Route-, Halo- und Extra-Tests), Dimmung je Kante unverändert |
| Treffertest am Bogen, `NodeHitPx` unverändert | **erfüllt:** `An_arc_is_hit_on_its_curve_not_on_its_chord`; Mutation Sehne → 3 rot |
| Rad-Raste im 5-ms-Budget | **erfüllt:** Stanton 1,21 / 1,23 ms, Pyro 2,12 / 2,24 ms (ab Fit / um 24×) |
| Doku | **erfüllt:** D128-Addendum K19b, CLAUDE.md, Wiki `Plan-tab.md` (Branch `v0.10.0`, lokal, `2306c4b`) |

**Stand (08.12.2026, vor dem Bild-Gate):**
- Tests zuerst rot (Compile-Fehler an `MapArc` in beiden Testprojekten). Mutationen: Seite nach eigener Richtung → 2 rot;
  harte Klemme 40 px → 3 rot (der 24×-Fall darunter); Treffertest auf der Sehne → 3 rot.
- Längste Stanton-Kante bei Fit: MIC-L2 → MIC-L3, 584 px Rand zu Rand, Wölbung 44,8 px (E2: unter 800 px, kein Halt).
- Achsenkanten, eigene Pixel nach dem K19-Maß (±2 px quer, je Achsenknoten in der Mitte, das Beste; Pin, Senior,
  1100 × 700); K19: 0 px bei 6× und 24× für alle:

  | Kante | 1× | 6× | 8× | 24× |
  |---|---|---|---|---|
  | Tressler → MIC-L1 | 0 | 0 | 57 | 237 |
  | Tressler → MIC-L2 | 0 | 40 | 68 | 250 |
  | Tressler → MIC-L3 | 148 | 406 | 451 | 345 |
  | MIC-L1 → Tressler | 0 | 54 | 84 | 235 |
  | MIC-L1 → MIC-L2 | 0 | 159 | 214 | 528 |
  | MIC-L1 → MIC-L3 | 328 | 434 | 433 | 428 |
  | MIC-L2 → Tressler | 0 | 60 | 94 | 252 |
  | MIC-L2 → MIC-L1 | 0 | 90 | 141 | 425 |
  | MIC-L2 → MIC-L3 | 4 | 477 | 606 | 764 |
  | MIC-L3 → Tressler | 0 | 375 | 422 | 660 |

  Tressler → MIC-L1 je Zoom: 6× 0, 7× 0, 8× 57, 9× 90, 10× 97, 12× 105, 20× 186 px; mit Zweiweg-Abstand 4 px statt 3
  erst ab 9× (verworfen).
- Rad-Raste (`RouteMapTimingTests`, Release, Median aus 3 Läufen): ab Fit Stanton 1,21 ms, Pyro 2,12 ms; um 24×
  Stanton 1,23 ms, Pyro 2,24 ms (K19: 1,20 / 2,03 / 1,25 / 2,27). Max-Ausreißer bis 10,1 ms (wie K19).
- Gate-Material: vorher (`main`) `map-Stanton.png`, `-focus`, `-tressler-6x/24x.png`; nachher dieselben und
  `-tressler-1x/8x.png`.

### [ ] K19c Karte: Semantisches Zoom (F19-Folge, Lesbarkeit)

**Befund (Martin, 08.12.2026):** Mit Bögen sind die Kanten einzeln treffbar, aber die Karte bleibt bei Fit ein Knäuel
(~30 Knoten, jede Kante gleich präsent, dicke Ring-Routen über allem). **Ziel:** jede Zoomstufe zeigt nur, was auf ihr
entscheidbar ist. Drei Teiltasks, je eigene Session und Freigabe (A7):

- **K19c.1 Fokus-Dimmen als Default.** Standard: alle Kanten dünn und ≈ 40 % Deckung; Hover auf Knoten oder Kante hebt
  ihn mit seinen direkten Nachbarn auf 100 %, der Rest bleibt blass; Klick-Fokus (25 %) wie heute. Nur RouteMapView,
  kein Layout, kein Setting. Bild-Gate: Stanton bei Fit vorher/nachher.
- **K19c.1b Settings-Abschnitt Map mit Reglern** (umdefiniert 09.12.2026, Martin; vorher „Lock-Fallback“): Auslöser
  eingetreten, E1 von c.1 nicht bestanden (40 % / 1 px gesperrt über dem Spiel aus zwei Metern nicht lesbar); kein
  fester Fallback, sondern zwei Regler. Auf `feat/k19c1-focus-dim` vor dem Merge, Plan unten.
- **K19c.2 Cluster-Ebene.** Unter einer Zoomschwelle (Vorschlag ≈ 2×, mit Hysterese gegen Flackern am Rad) wird jeder
  Planet ein Cluster-Knoten „microTech · 6“ (Zahl = Stationen; Pyro-Stationen und Stellar-Orte ohne Planet bleiben
  einzeln); Kanten zwischen Clustern = eine Bündelkante (Dicke Σ aUEC, beobachtet-Punkt wenn eine Kante beobachtet ist),
  Panel listet alle Missionen des Bündels. Über der Schwelle: aufgeklappt wie heute, Bögen aus K19b. A1: `MapLayout` kennt
  die Planetenzuordnung schon (polar, Spreizung um den Hub) – Cluster-Mitte = Planetposition. Tests: Clusterbildung aus
  dem Pin (4 Stanton-Cluster, Zählung), Σ der Bündelkante = Σ ihrer Kanten, Hysterese (eine Raste hoch/runter um die
  Schwelle wechselt nicht hin und her). Bild-Gate: Fit, 2×, 3× auf Stanton.
- **K19c.3 Ports am Cluster-Rand** (optional, erst nach dem Gate von c.2): im aufgeklappten Cluster enden Außenkanten
  gebündelt am Cluster-Rand mit Beschriftung „→ ArcCorp · 12“, Panel wie in c.2. Entfällt, wenn c.2 im Gate schon reicht.
- **K19c.4 Plan auf Cluster** (bedingt, Martin 09.12.2026): Route, Entwurf und Nummern-Pillen auf Cluster abbilden
  (c.2 klappt bei Fokus, Route oder Entwurf auf). **Auslöser:** Nutzer will bei laufender Route die Fit-Übersicht.
- **K19c.5 Pyro bündelt** (bedingt, Martin 09.12.2026): Pyro-Stationen mit Stern-Parent dem nächsten Planeten zuordnen,
  wie Oberflächen in `MapNodes.Nearest`; dann bündelt Pyro-Fit. **Auslöser:** erste Pyro-Session (Gate von c.2: zwei
  Cluster reichen vorerst).

#### [x] K19c.1 Fokus-Dimmen als Default

**Plan (08.12.2026, Branch `feat/k19c1-focus-dim` ab `4900ef2`, Freigabe mit E1, E2):**

1. Vorher-Bilder auf `main` (`CARGOPLAN_MAP_PNG`): `map-Stanton.png`, `map-Stanton-focus.png`.
2. Tests zuerst rot: Ruhe 40 %/1 px; Hover Knoten (hin und weg 100 % in Stärke), Hover Kante (nur diese gerichtete);
   freie Fläche und Maus raus = Ruhe; Fokus-Rest 25 %/1 px, Hover hebt eine 25-%-Kante; Route ohne Fokus; gehobene oben;
   Hover-Wechsel genau ein `Redraw`; Core `RouteMap.Dims`; Legendenzeile.
3. Core `RouteMap.Dims` (eine Eigenschaft).
4. App `RouteMapView`: `RestOpacity` 0,4, `RestThickness` 1, `_lift` per Schlüssel, `HoverAt`, Neuzeichnen bei Wechsel
   und beim Verlassen; `RoutesViewModel.MapLegend` neu.
5. Mutationen, Messung `RouteMapTimingTests` gegen K19b.
6. Bild-Gate-Material: Ruhe, Hover auf Everus Harbor, Klick-Fokus plus Hover auf einen gedimmten Knoten.
7. Doku: D128-Addendum K19c.1, CLAUDE.md, Wiki `Plan-tab.md` (Branch `v0.10.0`, lokal).

Präzisierungen in der Planphase, ratifiziert durch Freigabe:
- P1 „dünn“ = 1 px für jede nicht gehobene Kante (Ruhe 40 %, Fokus-Rest 25 %); gehobene in ihrer Stärkestufe. Das
  Fokusbild ändert sich dadurch (Rest dünner).
- P2 Hover hebt in jedem Zustand, auch über Fokus und Route; Maus weg = Fokusbild.
- P3 Knoten, Labels und Pillen bleiben immer 100 %; nur Kanten werden blass.
- P4 Hover auf eine Kante hebt nur diese gerichtete Kante (Zweiweg-Partner nicht); auf einen Knoten alle Kanten hin und
  weg. „Direkte Nachbarn“ = die Endknoten, die ohnehin 100 % sind. Extras heben nichts.
- P5 Eine Zeile Core (`RouteMap.Dims`) statt „nur RouteMapView“: sonst müsste die View die Lit-Regel aus
  `RouteMap.Build` nachbauen (A1). Kein Layout, kein Setting.
- P6 Planlinien (aktive Route, Entwurf, Extras, Flugfolge) bleiben wie heute über allem; „dicke Ring-Routen“ im Befund =
  Stärke-3-Kanten der Ring-Templates.
- P7 D128-Addendum statt neuer D-Nummer (D135/D136 bleiben für K20/K21a).
- P8 Legendenzeile: Linienstärke nur noch beim Zeigen.
- E1 Gesperrtes Ruhebild ist Gate-Punkt (Overlay sperren, Plan-Reiter → Map, Blick aus zwei Metern); das Ruhebild ist
  bewusst der Default; reicht es nicht, kommt K19c.1b vor c.2.
- E2 Legendenzeile kurz: „Line: contracts there · point at it: lights up, thicker = more aUEC · solid ●: seen in your
  scans · dashed: game data only · click a station: from there“; Test: „point at“ drin, „· thicker:“ raus.

**Stand (08.12.2026, vor dem Bild-Gate):**
- Tests zuerst rot (Compile-Fehler an `HoverAt` und `RouteMap.Dims`), danach grün. Mutationen: Knoten hebt nur
  ausgehende Kanten → 2 rot; `RestOpacity` 1 → 4 rot; Fokus-Rest in Stärkestufe → 3 rot; Hover ohne Neuzeichnen → 5 rot.
- Fund beim Gate-Material: Die Datei nach den Mutationen per `Copy-Item` zurückgelegt behielt den alten Zeitstempel, der
  inkrementelle Build hielt die Mutante M4 für aktuell; die Hover-Bilder zeigten das Ruhebild. Datei neu gestempelt,
  `--no-incremental`, Bilder und Messung wiederholt. Lehre: nach einer Mutation die Datei neu stempeln (oder `git
  stash`), nie per Kopie mit altem Zeitstempel zurücklegen.
- Rad-Raste (`RouteMapTimingTests`, Release, Median aus 3): ab Fit Stanton 1,15 ms, Pyro 2,13 ms; um 24× Stanton
  1,21 ms, Pyro 2,25 ms (K19b: 1,21 / 2,12 / 1,23 / 2,24).
- Gate-Material (`CARGOPLAN_MAP_PNG`, Pin, Senior, 1100 × 700): vorher (`main`) `map-Stanton.png`, `-focus.png`; nachher
  `map-Stanton.png` (Ruhe), `-hover-start.png` (Zeiger auf Everus Harbor), `-focus.png`, `-focus-hover.png` (Fokus
  Everus Harbor, Zeiger auf Seraphim Station, alle Kanten dort gedimmt). Pyro hat unter dem Fokus Ruin Station keinen
  ganz gedimmten Knoten, dort kein Fokus-Hover-Bild.
- Doku: D128-Addendum K19c.1, CLAUDE.md (Zeile Karte), Wiki `Plan-tab.md` (Branch `v0.10.0`, lokal), SHOTLIST P4.
- Offen: Bild-Gate Martin inkl. E1 (gesperrt, Plan-Reiter → Map, aus zwei Metern).

**Gate K19c.1 (09.12.2026, Martin):** E1 nicht bestanden – 40 % / 1 px sind gesperrt über dem Spiel aus zwei Metern
nicht lesbar. Entscheidung: kein fester Lock-Fallback, sondern K19c.1b (Regler); Abnahme von c.1 gemeinsam mit c.1b.

#### [x] K19c.1b Settings-Abschnitt Map mit Reglern

**Auftrag (Martin, 09.12.2026):** neuer Abschnitt „Map“ im Settings-Fenster; dorthin die beiden Panel-Farbwähler aus K19
(bisher „Plan tab“), „Plan tab“ behält Plan-Farben und Plan-Block. Zwei Regler „Lines at rest“ (Ruhe ohne Fokus) und
„Lines dimmed“ (Rest unter Fokus oder Hover), 10–100 % in 5er-Schritten, Anzeige in Prozent wie die Kisten-Deckkraft.
Felder `appearance.map.restOpacity` und `appearance.map.dimOpacity` im `MapAppearance`-Record (Look, D77): additiv,
fehlend = Default, OwnOnly-Muster, Reset je Abschnitt, Preset ↔ Custom-Gleichheit, `docs/settings-format.md`. Untergrenze
10 % (bei 0 zeigt die Karte nur Knoten). Linienbreite bleibt fest (A4). Defaults aus dem Gate, nicht aus dem Code.

**Plan (09.12.2026, Branch `feat/k19c1-focus-dim` ab `49cac26`, Freigabe mit P1/P2 präzisiert, E1/E2 im Gate):**

1. Tests zuerst rot: Settings-Rundweg `appearance.map` mit beiden Feldern, einem, keinem (schreiben–lesen–schreiben,
   Lehre B18); Clamp 0,1–1 mit Zeile; Look-Gleichheit Preset ↔ Custom, Look-Export/Import; Settings-Fenster Regler,
   Prozent-Text, Reset „Map“ (Farben + Regler), Reset „Plan tab“ nur Plan-Farben; `ThemeResources` `MapRestOpacity`,
   `MapDimOpacity`; `RouteMapView` aus den Ressourcen, Änderung zeichnet sofort neu (D30); XAML Abschnitt „Map“, Karte
   per `DynamicResource`.
2. `MapAppearance(…, RestOpacity, DimOpacity)` als Anteil 0,1–1; `AppearanceRules` per `Checker.Range`.
3. `ThemeResources`: zwei Ressourcen (double).
4. `RouteMapView`: zwei Dependency Properties statt Konstanten, Neuzeichnen bei Änderung; Regel: gezeigt oder gehoben →
   100 % in Stärke; sonst mit Fokus, Route, Entwurf oder Zeiger → „dimmed“, 1 px; sonst → „at rest“, 1 px.
5. Settings-Fenster: Abschnitt „Map“ nach „Plan tab“ (2 Farben, 2 Regler, Reset).
6. Commit mit Platzhalter 40/25 und TODO-Marker im D128-Addendum.
7. Gate Martin gesperrt über dem Spiel: Werte ermitteln (Ruhe aus zwei Metern lesbar, Dimmen setzt den Fokus noch ab);
   E1/E2.
8. Commit „K19c.1b: defaults from the lock gate“ (Code, D128-Addendum, settings-format.md, Wiki); K19c.1-Desktopbilder
   mit den neuen Defaults wiederholen; gemeinsame Abnahme K19c.1 + K19c.1b, `[x]`, Merge `--no-ff`.

Präzisierungen in der Planphase, ratifiziert durch Freigabe:
- P1 Zeigen in Ruhe: Gezeigtes 100 % in Stärke, der Rest auf „Lines dimmed“ (sonst hebt sich eine Hover-Kante bei hohem
  Ruhewert nur über die Stärke ab). Die drei K19c.1-Tests, die 40 % für den Rest erwarten, werden bewusst auf den
  Dimm-Wert geändert.
- P2 „Map legend height“ (`routes.mapLegendHeight`, ein routes-Feld) bleibt in „Plan tab“; „Map“ enthält nur Look-Werte
  (2 Farben, 2 Regler) mit eigenem Reset und im Look-Export; sein Tooltip verweist für die Leistenhöhe auf „Plan tab“.
- P3 Gespeichert als Anteil (0,1–1) wie `holoOpacity`, angezeigt in Prozent; ein Dateiwert neben dem 5er-Raster (0,42)
  zeigt 42 % und rastet beim nächsten Ziehen ein.
- P4 Beide Werte ungekoppelt (A4): „dimmed“ heller als „at rest“ ist erlaubt.
- P5 D128-Addendum K19c.1 statt neuer D-Nummer.
- E1 Gate-Vorbehalt: Beim Überstreichen der Karte darf das Bild nicht flackern; sonst Rückfall „Dimmen nur bei Hover auf
  einen Knoten, nicht auf eine Kante“ – Martins Urteil im Gate, kein Umbau vorher.
- E2 Gate gesperrt über dem Spiel: je Regler 10 % und 100 %, hellster und dunkelster Overlay-Hintergrund, kein Flackern
  beim Überstreichen.
- K1 Reihenfolge (Martin): „kein Commit“ gilt nur für die Default-Werte; der Branch bekommt den Commit mit Platzhalter,
  die Gate-Werte einen eigenen.

**Stand (09.12.2026):**
- Schritte 1–6 erledigt, Platzhalter 40/25 (`MapAppearance.PlaceholderRestOpacity`, `…DimOpacity`), TODO-Marker im
  D128-Addendum K19c.1b. Zu P1: Es ändern sich nur zwei K19c.1-Tests, nicht drei (`Pointing_at_a_node…`,
  `Pointing_at_an_edge…`). Der dritte Test, der 40 % für den Rest erwartet, ist das Ruhebild ohne Zeiger, und das gilt weiter.
- Tests neu oder geändert: `SettingsStoreTests` (Rundweg mit eins/beiden/keinem, fehlend = Default, Clamp mit Zeile),
  `LookFileTests` (Custom mit Reglern, Clamp im Look), `SettingsViewModelTests` (Regler in Prozent, sofort, Reset Map
  vs. Plan), `ThemeResourcesTests`, `SettingsWindowXamlTests` (Abschnitt Map nach Plan tab, VR folgt Map),
  `OverlayRouteXamlTests`, `RouteMapViewTests` (Werte aus dem Look, Neuzeichnen).
- Mutationen: Zeiger ohne Dimmen → 2 rot; kein Neuzeichnen im DP-Callback → 1 rot; Reset „Plan tab“ mit Map → 1 rot;
  kein Clamp → 3 rot.
- Doku: D128-Addendum K19c.1b, `settings-format.md` (`map.restOpacity`, `map.dimOpacity`, Abschnitt „Map“), CLAUDE.md
  (Zeile Karte), Wiki `Preferences.md` (Abschnitt Map, auch die Panel-Farben aus K19 fehlten dort) und `Plan-tab.md`.

**Gate K19c.1b (09.12.2026, Martin):** gesperrt über dem Spiel aus zwei Metern ist 20 % bei beiden Reglern der niedrigste
lesbare Wert. Entscheidung Martin: Funktion bleibt wie gebaut (10–100 %, 5er-Schritte), Default **40 % für beide**.
Abgenommen (E1, E2).

**Schritt 8 (09.12.2026):**
- `MapAppearance.GateOpacity` = 0,4 für „at rest“ und „dimmed“; Test `The_map_colours_survive…` hält (0,4; 0,4) fest,
  vorher rot (0,25).
- `RouteMapViewTests` rechnen die Mechanik seither mit eigenen Werten 0,4 / 0,25 statt der Look-Defaults, gesetzt in
  `Shown`: bei Ruhe = Dimmen fiele ein Zeiger, der den Rest nicht dimmt, sonst nicht mehr auf (wie A10 für Schiffe). Die
  Gate-Bilder nehmen die Defaults; dass eine View ohne Look die Defaults hat, prüft
  `The_opacities_at_rest_and_dimmed_come_from_the_look…` an einer frischen View.
- Doku: D128-Addendum K19c.1b (Defaults statt TODO), `settings-format.md` (`dimOpacity` 0,4), CLAUDE.md, Wiki
  `Preferences.md` und `Plan-tab.md` (bei 40/40 bleibt der Rest blass, nur das Gezeigte leuchtet; „the rest fades“ raus).
- Desktop-Bilder mit den neuen Defaults (`CARGOPLAN_MAP_PNG`, Pin, Senior, 1100 × 700): `map-Stanton.png`,
  `-hover-start.png`, `-focus.png`, `-focus-hover.png` (Fokus Everus Harbor, Zeiger auf Seraphim Station), Pyro dazu.

**Abnahme K19c.1 + K19c.1b (09.12.2026, Martin):**
- [x] In Ruhe jede Kante 1 px bei „Lines at rest“ (`At_rest_every_edge_is_thin_and_faint…`).
- [x] Zeiger auf Knoten hebt alle Kanten hin und weg in Stärke, auf Kante nur diese gerichtete; der Rest auf „Lines
  dimmed“ (`Pointing_at_a_node…`, `Pointing_at_an_edge…`).
- [x] Freie Fläche und Maus raus = Ruhe; mit Fokus zurück ins Fokusbild (`Free_room…`, `With_a_focus_pointing…`).
- [x] Klick-Fokus und Route: Rest auf „Lines dimmed“ in 1 px (`A_template_edge_is_dashed…`, `While_a_route_runs…`).
- [x] Knoten, Labels, Pillen immer 100 %; ein Zeigerwechsel zeichnet genau einmal neu.
- [x] Legendenzeile E2 (`RoutesMapViewModelTests`).
- [x] Abschnitt „Map“ nach „Plan tab“ mit zwei Reglern (10–100 %, 5er), zwei Panel-Farben, eigenem Reset; „Plan tab“
  ohne Map-Werte, Leistenhöhe bleibt dort (`SettingsWindowXamlTests`, `SettingsViewModelTests`).
- [x] `appearance.map.restOpacity` / `dimOpacity`: Rundweg mit eins/beiden/keinem, fehlend = Default, Clamp 0,1–1 mit
  Zeile, im Look wie die Farben (`SettingsStoreTests`, `LookFileTests`, `ThemeResourcesTests`).
- [x] Reglerwechsel wirkt sofort (`The_opacities_at_rest_and_dimmed_come_from_the_look_and_a_change_redraws_at_once`).
- [x] Gate gesperrt über dem Spiel (E1, E2), Defaults daraus (40 % / 40 %).

#### [x] K19c.2 Cluster-Ebene

**Plan (09.12.2026, Branch `feat/k19c2-clusters` ab `8e72be8`, Freigabe mit P1–P8 und K1):**

0. TASKS.md (dieser Abschnitt, K19c.4, K19c.5).
1. Vorher-Bilder auf `main`: Stanton Fit, 2×, 3×, Pyro Fit.
2. Tests zuerst rot: `MapClustersTests` (Mitglieder je Planet, Parent-Kette, Stern-Parent einzeln, P8), Datentest K1 gegen
   den Pin, `RouteMapTests` (Collapse: Σ Bündel = Σ Teile, beobachtet, Zweiweg, Innen-Zahl und -Σ, Stationen je Cluster,
   Einzelkanten bleiben), `RouteMapViewTests` (Cluster bei Fit, auf ab 2×, Hysterese, aufgeklappt bei Fokus/Route/Entwurf,
   Klick zoomt auf 2× mit dem Cluster unter dem Zeiger, Doppelklick = Fit = Cluster, Zeiger hebt Bündelkanten, Klick auf
   Bündelkante → `EdgeCommand`, Cluster-Labels ohne Überdeckung), `RoutesMapViewModelTests` (Panel einer Bündelkante,
   bleibt bei [+], Tooltips).
3. Core: `MapClusters` (Knoten → Planet, Cluster-Knoten `MapNodeKind.Cluster` an der Planetposition),
   `RouteMap.Collapse` (Bündelkanten = `MapEdge` mit allen Teilen, Innen-Zahlen), `PlaceNames.PlanetCode`,
   `MapLayout.PointOf` / `ClusterLabel`.
4. App: `MapScene.Clusters`; `RouteMapView` zeichnet den Cluster-Graphen in Ruhe bei zugeklappter Hysterese (auf ≥ 2,
   zu < 2 / 1,2² ≈ 1,39), Klick auf Cluster zoomt; VM: Panel-Kante aus beiden Graphen, Tooltips von Cluster und Bündel.
5. Mutationen: Hysterese ohne Band; Collapse zählt nur eine Richtung; Cluster trotz Fokus; Klick auf Cluster = Fokus.
6. Messung `RouteMapTimingTests` (Raste auch über die Schwelle, Budget 5 ms) gegen K19c.1 (1,15 / 1,21 / 2,13 / 2,25 ms).
7. Bild-Gate Martin: Stanton Fit, 2×, 3×, Pyro Fit (Pflicht), gesperrt über dem Spiel bei Fit.
8. Doku: D128-Addendum K19c.2 (Cluster = Board des Planeten; Pyro nur zwei Cluster und warum), CLAUDE.md, Wiki.

Präzisierungen in der Planphase, ratifiziert durch Freigabe:
- P1 Mitglieder: Hub, L1–L5 und die Oberfläche des Planeten; gezählt nur Stationen, die unter dem Filter gezeigt werden.
  Das Cluster ist das Board des Planeten (Hub + lokaler Block, D121), semantisch, nicht geometrisch; Entfernungen rechnet
  `Positions`, nie die Karte. Zuordnung: `Parent` ist ein Planet; sonst `Parent` ein Mond mit Planet als Parent; sonst das
  L-Kürzel (HUR/CRU/ARC/MIC, `Parent` der L-Stationen ist `Stanton`). Stern-Parent bleibt einzeln (Gateways, Wikelo, in
  Pyro Checkmate, Gaslight …). Pin: Stanton 4 Cluster, Pyro 2 (Terminus: Ruin Station + Oberfläche; Bloom: Orbituary +
  Oberfläche).
- P2 Innenkanten als Zahl: Label „Hurston · 6 · 23 inside“, Tooltip mit Σ aUEC der Innen-Verträge ohne Schätzung.
- P3 Cluster nur in Ruhe; mit Fokus, Route oder Entwurf aufgeklappt wie heute, c.1 dimmt den Rest (K19c.4 bedingt).
- P4 Klick auf Cluster zoomt auf die Schwelle, der Cluster danach unter dem Zeiger; Doppelklick = Fit bleibt der Rückweg.
- P5 Stärke-Schwellen bleiben (60k / 350k); Bündel sind fast immer Stärke 3, sichtbar nur beim Zeigen.
- P6 Planetenzuordnung neu (Parent, Kette, Kürzel), nicht aus `MapLayout` (das spreizt nur nach Pixelabstand).
- P7 D128-Addendum statt neuer D-Nummer.
- P8 Ein Cluster entsteht nur mit mindestens zwei gezeigten Knoten, davon mindestens eine Station; sonst bleibt der Knoten
  einzeln unter seinem Namen.
- K1 Datentest gegen den Pin: jede Stanton-Station `Manmade_VisibleOnInteraction` genau einem der vier Planeten (HUR →
  Hurston, CRU → Crusader, ARC → ArcCorp, MIC → microTech), keine doppelt; Pyro genau Ruin Station → Terminus und
  Orbituary → Bloom. Das Kürzel ist eine Annahme über fremde Daten (A11): ein neuer Pin bricht den Test laut. Zu K1: die
  drei Wikelo-Stationen (gleicher Typ, Stern-Parent, kein Kürzel) stehen auf einer ausdrücklichen Ausnahmeliste, dazu
  die Zahl je Planet (HUR 5, CRU 3, ARC 5, MIC 5).

**Stand (09.12.2026, vor dem Bild-Gate):**
- Tests zuerst rot (Compile-Fehler an `MapClusters`, `RouteMap.Collapse`, `ClickAt`, `ExpandZoom`), danach grün. Die
  Collapse-Tests stehen in `MapClustersTests` statt in `RouteMapTests` (eine Datei für Zuordnung und Bündel).
  Mutationen: Collapse nur über die From-Seite → 5 rot; Hysterese ohne Band → 1 rot; Cluster trotz Fokus → 1 rot; Klick
  auf Cluster = Fokus → 1 rot. Jede per Edit zurückgenommen (neuer Zeitstempel, Lehre aus K19c.1).
- Rad-Raste (`RouteMapTimingTests`, Release, Median aus 3): ab Fit Stanton 0,85 ms, Pyro 1,91 ms; um 24× 1,23 / 2,16 ms;
  Raste, die auf- oder zuklappt, 1,09 ms (max 4,31) / 2,08 ms (max 3,26), Budget 5 ms (K19c.1: 1,15 / 2,13 / 1,21 /
  2,25). Der Tressler-Test misst die längste Kante jetzt ab `ExpandZoom`: bei Fit gibt es keine Stationskanten mehr.
- **Befund (Gate-Frage):** Mit dem Default-Filter (Stanton stellar) bleibt jeder Vertrag im Board seines Planeten. Bei
  Fit stehen deshalb vier Cluster **ohne eine Linie dazwischen** („ArcCorp · 6 · 111 inside“, „Crusader · 4 · 44 inside“,
  „Hurston · 6 · 126 inside“, „microTech · 6 · 95 inside“); Bündelkanten gibt es nur mit „all areas“. Hebel, falls das
  nicht als Übersicht taugt: die Schwelle, oder nur die nahen Mitglieder (Hub, L1, L2, Oberfläche) clustern.
- Pyro bei Fit: „Bloom · 1 · 14 inside“, „Terminus · 1 · 9 inside“, dazu 14 Einzelknoten wie bisher (K19c.5 bedingt).
- Gate-Material (`CARGOPLAN_MAP_PNG`, Pin, 1100 × 700): vorher (`main`) und nachher je `map-Stanton.png`, `-2x.png`,
  `-3x.png`, `map-Pyro.png`.

**Abnahme (09.12.2026, Martin):** Spiel-Gate gesperrt über dem Spiel bei Fit bestanden; Bilder vorher/nachher gesichtet.
- [x] Stanton-Fit mit vier Cluster-Punkten bleibt so (keine niedrigere Schwelle, kein „nur die nahen“): ein Cluster ist
  das Board (D121), „inside“ entspricht dem Rezept.
- [x] Bedingung vor dem Merge: beobachtete systemweite Kanten zwischen Hubs stehen bei Fit als Bündel zwischen den
  Clustern. Beleg mit Martins routes.json (91 Beobachtungen, 80 zugeordnet) durch die Faltung des Starts, neuer Test von
  Hand `RouteMapViewTests.Observed_edges_between_two_boards_are_bundled_between_their_clusters_at_fit` (Env
  `CARGOPLAN_ROUTES_JSON`): unter „Stellar“ wie unter „All areas“ 34 beobachtete Kanten zwischen Boards, jede Teil eines
  beobachteten Bündels, 12 beobachtete Bündel von 12 Linien bei Fit; darunter Everus Harbor → Baijini Point ● im Bündel
  Hurston → ArcCorp (6 Paare, Σ 1.286.250 aUEC) und alle zehn beobachteten Hub → Hub-Kanten. Der Befund „keine Linie bei
  Fit“ gilt also nur für die Daten ohne Scans. Bild `map-Stanton-observed-stellar.png`.
- [x] Pyro mit zwei Clustern reicht; K19c.5 bleibt bedingt, Auslöser erste Pyro-Session.
- [x] K1 mit Wikelo-Ausnahmeliste (Dasi, Selo, Kinga einzeln) und Zählung HUR 5 / CRU 3 / ARC 5 / MIC 5 bestätigt.
- K19c.3 (Ports am Cluster-Rand) nur, wenn Martin ihn nach dem Spielen mit c.2 noch will: vorher Rückfrage, kein Plan.
