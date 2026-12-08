# Anforderung — Issue #401

**Titel:** Kalenderabhängiger Testfehlschlag: GetGenreMaterialOptions_OutOfSeasonGenre_ListedWithWindowLabel (01.–26.12.)
**Quelle:** https://github.com/martin-stromberg/VideoPlayer/issues/401 (Preexisting-Befund aus der wöchentlichen NuGet-Paketprüfung 2026-W49, #396)

## Ziel

Die Fensterlogik saisonaler Genres in den Genre-Material-Optionen (in-season vs.
out-of-season, inkl. Fenster-Label) soll **datumsunabhängig und beidseitig** durch Tests
abgesichert sein, sodass kein Test mehr allein wegen des Kalenderdatums fehlschlagen kann,
an dem er ausgeführt wird. Reine Testverbesserung — keine Änderung am Produktivverhalten.

## Kontext und Hintergrund

- Der Test `VideoWebPlayer.Tests.ProgramRuleServiceTests_GenreMaterial.GetGenreMaterialOptions_OutOfSeasonGenre_ListedWithWindowLabel`
  schlug nur im Zeitraum 01.12.–26.12. fehl: Das Saisonfenster des Test-Genres „Weihnachten"
  war fest auf 01.12.–26.12. verdrahtet und lag im Dezember selbst in Saison. Erwartet wurde
  das Fenster-Label „Weihnachten (01.12.–26.12.)" (out of season), tatsächlich kam
  „Weihnachten" (in Saison).
- **Der ursprüngliche Bug ist bereits behoben** (Commit `b5f9604`): Das Fenster ist jetzt
  relativ zu heute+30 bis heute+60 angelegt, der Fix ist in main und staging, der Test ist
  verifiziert grün — auch mitten im Dezember-Fenster.
- Verbleibende fachliche Lücke: Es existiert **nur** der Out-of-Season-Test. Die
  Fensterlogik ist nicht beidseitig (in-season vs. out-of-season) datumsunabhängig
  abgesichert. Ein Gegenstück, das den In-Season-Fall prüft, fehlt.
- Technischer Kontext: `ProgramRuleService` und `GenreCanonicalResolver` nutzen aktuell
  `DateTime.UtcNow` direkt (`ProgramRuleService.GetGenreMaterialOptionsAsync` ruft
  `GenreCanonicalResolver.BuildOptions(genres, DateTime.UtcNow, includeOutOfSeason: true)`).
  Die Zeit ist damit im Test nicht kontrollierbar; datumsunabhängige Tests müssen sich
  daher über relativ angelegte Fenster absichern.

## Fachliche Anforderungen

1. **In-Season-Absicherung (Kern):** Ein saisonales Genre, dessen Fenster den aktuellen
   Zeitpunkt enthält, wird in den Genre-Material-Optionen als in-season geführt — ohne
   Fenster-Label im Namen (nur der Genre-Name, z. B. „Weihnachten"). Dieser Fall ist heute
   ungetestet und soll datumsunabhängig abgesichert werden.
2. **Out-of-Season-Absicherung (bestehend):** Ein saisonales Genre, dessen Fenster den
   aktuellen Zeitpunkt nicht enthält, wird mit Fenster-Label gelistet
   („Name (dd.MM.–dd.MM.)"). Der bestehende Test bleibt erhalten bzw. wird nur dort
   angepasst, wo es der datumsunabhängigen Absicherung dient.
3. **Kalenderunabhängigkeit:** Kein Test dieser Fensterlogik darf von einem festen
   Kalenderdatum abhängen (keine fest verdrahteten saisonalen Fenster wie 01.12.–26.12.).
   Fenster werden relativ zum Laufzeitpunkt angelegt, sodass der Test an jedem Tag des
   Jahres dasselbe Ergebnis liefert.
4. Die Absicherung bezieht sich auf die beidseitige Unterscheidung in-season vs.
   out-of-season in den Genre-Material-Optionen — also genau die Fehlerklasse, die zum
   kalenderabhängigen Fehlschlag geführt hat.

## Akzeptanzkriterien

- Es existiert ein Test, der den In-Season-Fall datumsunabhängig absichert: Genre mit
  Fenster um „heute" herum erscheint ohne Fenster-Label in den Optionen.
- Der bestehende Out-of-Season-Test (Fenster-Label vorhanden) bleibt grün und ist
  weiterhin datumsunabhängig (relatives Fenster).
- Beide Tests schlagen an jedem beliebigen Kalendertag gleich aus — insbesondere auch im
  Zeitraum 01.12.–26.12. (fehlerfrei reproduzierbar, z. B. durch Prüfung der Logik, nicht
  durch Warten auf den Dezember).
- Volle Testsuite `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` grün;
  Build in Debug und Release fehlerfrei (Definition of Done gemäß AGENTS.md).
- Negativprobe: Die neuen/geänderten Tests schlagen fehl, wenn die Fensterlogik
  (in-season-Erkennung bzw. Fenster-Label) gezielt kaputtgemacht wird — sie sichern das
  Verhalten also tatsächlich ab.

## Scope-Ausschlüsse

- **Keine Produktivcode-Änderung.** Die Fensterlogik selbst (Saisonverhalten, Label-Format,
  Sichtbarkeit in-season/out-of-season) bleibt fachlich unverändert.
- **Keine TimeProvider-Injektion** in `ProgramRuleService`/`GenreCanonicalResolver` — im
  Issue explizit als optional/tiefergehend markiert; nicht Teil dieser Aufgabe. Siehe
  „Offene Punkte".
- Keine Konventions- oder Richtlinienfestlegung für zukünftige Tests als verbindliches
  Repo-Artefakt — siehe „Offene Punkte".
- Keine Änderung an der eigentlichen Fehlerbehebung — der Bug ist bereits in main/staging
  gefixt (Commit `b5f9604`) und wird nicht erneut bearbeitet.
- Keine UI-Änderung, keine Schemaänderung, keine Migration, keine neuen Abhängigkeiten.

## Offene Punkte

- **Entscheidung Schließen vs. Prävention:** Das Issue stellt die Grundsatzfrage, ob es
  nach dem erfolgten Fix geschlossen oder die Fehlerklasse (kalenderabhängige Tests)
  präventiv adressiert werden soll. Diese Übersetzung legt die Präventionsrichtung als
  reine Testverbesserung fest (beidseitige datumsunabhängige Absicherung); sofern der
  Anwender nur ein Schließen wünscht, entfällt die Umsetzung.
- **Optionale Konvention gegen feste saisonale Fenster in Tests:** Ob eine schriftliche
  Konvention (z. B. in AGENTS.md oder einer Entwicklerdoku) festgelegt werden soll, dass
  Tests keine festen saisonalen Datumsfenster verwenden dürfen, ist im Issue offen. Im
  Kern nicht erforderlich — kann als kleine Dokumentationsnotiz optional ergänzt werden.
- **Optionale TimeProvider-Injektion:** `ProgramRuleService` und `GenreCanonicalResolver`
  nutzen `DateTime.UtcNow` direkt; eine `TimeProvider`-Injektion würde die Zeit im Test
  exakt kontrollierbar machen, ist aber eine tiefergehende Produktivcode-Änderung und im
  Issue ausdrücklich als optional markiert. Außerhalb des Scopes dieser Aufgabe — ggf.
  eigenes Follow-up-Issue.
