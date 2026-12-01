# Archiv: Komfort K13 – Plan-Reiter ausblendbar

Wortgleich aus [`TASKS.md`](../../TASKS.md) verschoben am 01.12.2026 (T14.6, Stand `e076cdb`); Index und offene Tasks stehen dort. Ausgeliefert mit [Release v0.9.0](release-v0.9.0.md).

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
