# Archiv: Bugfix B19 – Stationsleiste im Scrollbereich der Legende

Wortgleich aus [`TASKS.md`](../../TASKS.md) verschoben am 01.12.2026 (T14.6, Stand `e076cdb`); Index und offene Tasks stehen dort. Gebaut von `main` während Phase 14 ([`phase-14-vr.md`](phase-14-vr.md)).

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
