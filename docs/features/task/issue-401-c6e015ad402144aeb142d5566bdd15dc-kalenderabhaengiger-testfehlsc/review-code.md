# Code-Review — Issue #401: datumsunabhängige Genre-Fenster-Tests

Schritt 9 (reine Prüfung). Geprüft: uncommittete Änderungen an
`VideoWebPlayer.Tests/ProgramRuleServiceTests_GenreMaterial.cs` (zwei neue Tests) im aktuellen
Arbeitsbaum, Stand 2026-12-08.

## Ergebnis

**Status:** Keine Befunde

## Prüfung im Einzelnen

### 1. Korrektheit

- `GetGenreMaterialOptions_InSeasonGenre_ListedWithoutWindowLabel` (Zeilen 246–262):
  Fenster `UtcNow.Date − 1` bis `UtcNow.Date + 1` korrekt als UTC-Basis, passend zum
  Produktivaufruf `DateTime.UtcNow` (`ProgramRuleService.cs:112`). Assertion
  `["Immer", "Weihnachten"]` stimmt mit der OrdinalIgnoreCase-Sortierung in
  `GenreCanonicalResolver.BuildOptions` überein; In-Season ⇒ kein Klammerzusatz, da
  `includeWindow` (`GenreCanonicalResolver.cs:104-110`) `!IsVisible` verlangt. Negativbedingung
  der Label-Logik wird damit exakt getroffen.
- `BuildOptions_GenreOnWindowBoundary_ListedWithoutWindowLabel` (Zeilen 264–277): `now` ist um
  12:00 Uhr mittags auf den Grenztagen 10.06./11.06.2026 angesiedelt, damit `now.Date` exakt die
  Grenze trifft. Nachgerechnet gegen `IsVisible` (Zeile 41, inklusiv): beide Fälle sichtbar ⇒
  kein Label, Name „Saison", `Assert.Single` korrekt (ein Genre, keine Duplikate).
  `InternalsVisibleTo` für die Tests ist vorhanden (`VideoWebPlayer.csproj:15`), der direkte
  Resolver-Aufruf kompiliert und ist beabsichtigt.
- En-Dash-Problematik entfällt: keiner der neuen Tests erwartet einen Label-Text.

### 2. Versteckte Zeitbomben (konkret nachgerechnet)

- **UTC-Mitternachtswechsel während des Service-Tests:** Seeding an Tag D, Service-Aufruf an
  D+1 ⇒ `end` (D+1) `>= date` (D+1) wegen Inklusivität weiterhin erfüllt, `while (end < date)`
  feuert nicht (Gleichheit). Test bleibt grün. Erst ein Wechsel um **zwei** Mitternächte (>24 h
  Laufzeit) ließe die Jahresschiebe-Schleife das Fenster nach vorn wandern — praktisch
  ausgeschlossen und im Plan benannt.
- **Jahresgrenze:** D = 31.12. ⇒ start 30.12., end 01.01. des Folgejahres; `end >= date` gilt an
  beiden Tagen, kein Schub. Grün.
- **Schaltjahr/Monatsgrenzen:** `AddDays` auf `DateTime` ist kalenderkorrekt; keine festen
  Daten im Service-Test. Der Boundary-Test verwendet feste Daten, injiziert `now` aber explizit
  — vollständig wanduhrunabhängig, kein Datum der Welt kann ihn brechen.
- Kein `DateTime.Now`/`Today` (Lokalzeit) eingeführt; UTC-Konvention des Plans eingehalten.

### 3. Konventionen

- Naming `Methode_Szenario_ErwartetesErgebnis`, Platzierung direkt hinter dem Out-of-Season-
  Test, `TestContext.Current.CancellationToken`, eigener Fixture-Name `rule-options-in-season`,
  `using var` — alles konform mit den Nachbartests.
- Inline-Kommentare sind deutsch, knapp und erklären den Race-Schutz — kein toter Kommentar.
- Die Klassen-Dokumentation (Zeilen 9–13) nennt „season visibility" ausdrücklich als Thema;
  der direkte Resolver-Test ist damit thematisch gedeckt (im Plan als dokumentierte Entscheidung
  vorgesehen).

### 4. Sauberkeit

- `git status`: nur die Testdatei und `todo.md` (Prozessdatei) geändert. **Kein Produktivcode
  geändert**, keine untracked Fremddateien angefasst, keine Mutationsreste
  (`GenreCanonicalResolver.cs` unverändert — gegen `git diff` verifiziert), keine Secrets.

### 5. Ausführungsprobe

`dotnet test --filter "FullyQualifiedName~ProgramRuleServiceTests_GenreMaterial"` selbst
ausgeführt: **15/15 grün** (inkl. der 3 neuen Testfälle: 1 Fact + 2 Theory-Cases), Dauer 2 s.

## Hinweise

- Der Boundary-Test prüft den Resolver statisch statt über den Service. Das ist die einzig
  wanduhrstabile Variante für exakt-heute-Fenster (Begründung in `plan.md` Abschnitt 3 trifft
  zu: ein Service-Level-Test mit `start = end = heute` wäre selbst wieder mitternachtsrace-
  anfällig). Fachlich korrekte Entscheidung, kein Befund.
- Die im Plan vorgesehene Negativprobe (Produktivcode kurz mutieren) ist Aufgabe der
  Implementierung/Abnahme und war nicht Teil dieser reinen Code-Prüfung; dass keine Mutationsreste
  verblieben sind, wurde verifiziert.
