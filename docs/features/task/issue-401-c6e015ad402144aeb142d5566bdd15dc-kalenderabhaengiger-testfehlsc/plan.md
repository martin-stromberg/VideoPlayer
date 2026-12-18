# Umsetzungsplan — Issue #401: beidseitige datumsunabhängige Absicherung der Genre-Fensterlogik

Stand: 2026-12-08. Reine Teständerung; kein Produktivcode, keine Migration, keine UI, keine neuen Abhängigkeiten.

## 1. Scope

Einzige geänderte Datei: `VideoWebPlayer.Tests/ProgramRuleServiceTests_GenreMaterial.cs`.

Der bestehende Out-of-Season-Test (`inventory.md` Abschnitt 2.4, Zeilen 227–243) bleibt unverändert — er ist seit Commit `b5f9604` bereits datumsunabhängig (relatives Fenster heute+30 bis heute+60) und grün. Keine Anpassung nötig.

## 2. Kernlieferung: neuer In-Season-Test

Neuer Test `GetGenreMaterialOptions_InSeasonGenre_ListedWithoutWindowLabel` in derselben Klasse, direkt neben dem Out-of-Season-Test platziert. Aufbau exakt nach dem Bauplan in `inventory.md` Abschnitt 2.5:

```csharp
[Fact]
public async Task GetGenreMaterialOptions_InSeasonGenre_ListedWithoutWindowLabel()
{
    var ct = TestContext.Current.CancellationToken;
    using var fixture = await PairingTestDb.CreateAsync("rule-options-in-season", ct);
    var (service, adminId, _, _) = await SetupAsync(fixture, ct);
    // Fenster relativ um heute (gestern..morgen): garantiert in-season an jedem Kalendertag,
    // auch bei einem UTC-Mitternachtswechsel während des Laufs.
    var start = DateTime.UtcNow.Date.AddDays(-1);
    var end = DateTime.UtcNow.Date.AddDays(1);
    await AddGenreAsync(fixture, "Weihnachten", ct, start: start, end: end);
    await AddGenreAsync(fixture, "Immer", ct);

    var options = await service.GetGenreMaterialOptionsAsync(adminId, null, ct);

    Assert.Equal(["Immer", "Weihnachten"], options.Select(o => o.Name).ToArray());
}
```

Begründung der einzelnen Entscheidungen:

- **Fenster gestern..morgen:** `IsVisible` (`GenreCanonicalResolver.cs:25-42`, vgl. `inventory.md` Abschnitt 3.1) prüft inklusiv (`start <= date && end >= date`, Zeile 41). Ein ±1-Tages-Fenster bleibt in-season, selbst wenn der Lauf exakt über eine UTC-Mitternacht geht: Am Folgetag D+1 ist `end` (D+1) weiterhin `>= date` (D+1), kein Jahresweiterschub. Ein größeres Fenster (±2 Tage) wäre ebenso zulässig; ±1 ist die engste race-freie Variante und damit die aussagekräftigste.
- **Beide Grenzen gesetzt:** Das Fenster-Label entsteht nur, wenn beide Grenzen gesetzt sind **und** das Genre nicht sichtbar ist (`includeWindow`, `GenreCanonicalResolver.cs:104-110`, vgl. `inventory.md` Abschnitt 3.3). Der Test prüft damit genau die Negativbedingung der Label-Logik: komplettes Fenster, aber in-season ⇒ nackter Name ohne Klammerzusatz.
- **Sortierung:** `BuildOptions` sortiert case-insensitiv nach Optionsname (`inventory.md` Abschnitt 3.2, Zeile 97); `"Immer"` steht daher vor `"Weihnachten"` — analog zum Bestandstest.
- **Eigener Fixture-Name** (`rule-options-in-season`): Shared-in-memory-SQLite ist je Name isoliert (`inventory.md` Abschnitt 2.3); kein State-Bleed zum Bestandstest.

## 3. Boundary-Test: Prüfung und Entscheidung

**Frage:** Ist ein zweiter Test „Fenster exakt heute..heute ⇒ in-season (inklusive Grenzen)" sinnvoll und datumsstabil?

**Ergebnis: Als Service-Level-Test NEIN — nicht datumsstabil.** Begründung: Wird das Fenster an Tag D mit `start = end = D` geseedet und der Service-Aufruf erfolgt nach einem Mitternachtswechsel an Tag D+1, liegt `end` (D) vor `date` (D+1). Die Jahresweiterschiebe-Schleife in `IsVisible` (`inventory.md` Abschnitt 3.1, Zeilen 36–40) schiebt beide Grenzen um ein Jahr nach vorn; das Genre ist dann out-of-season und der Test schlägt fehl. Das ist zwar ein sehr schmaler Zeitfenster-Rand, aber exakt die Fehlerklasse (wanduhrabhängiges Testergebnis), die dieses Issue beseitigen soll. Ein solcher Test würde das Problem reproduzieren statt es abzusichern.

**Aber:** Die inklusive Grenzsemantik (Zeile 41) ist fachlich relevant und derzeit ungetestet. Sie lässt sich datumsstabil absichern, weil `BuildOptions` statisch ist und `now` als Parameter entgegennimmt (`inventory.md` Abschnitt 3.2, Zeile 92). Daher als **optionalen zweiten Test einplanen**, der den Resolver direkt mit explizit injiziertem `now` aufruft — voll deterministisch, kein Wanduhrbezug:

```csharp
[Theory]
[InlineData(0)]   // now exakt auf der Startgrenze
[InlineData(1)]   // now exakt auf der Endgrenze
public void BuildOptions_GenreOnWindowBoundary_ListedWithoutWindowLabel(int nowOffsetDays)
{
    var start = new DateTime(2026, 6, 10);
    var end = new DateTime(2026, 6, 11);
    var genre = new Genre { Name = "Saison", MediaSourceId = 1, StartDate = start, EndDate = end };
    var now = (nowOffsetDays == 0 ? start : end).AddHours(12);

    var options = GenreCanonicalResolver.BuildOptions(new[] { genre }, now, includeOutOfSeason: true);

    Assert.Equal("Saison", Assert.Single(options).Name);
}
```

- Feste Daten sind hier kein Problem, weil `now` explizit injiziert wird — gleiches bewährtes Muster wie in `ProgramScheduleServiceTests_Genres.cs` (`inventory.md` Abschnitt 6.1, dort als „sicher" bewertet).
- Da dieser Test `GenreCanonicalResolver` direkt prüft (nicht den Service), wird er im selben File nur aufgenommen, wenn er thematisch dort vertretbar ist; die Klassen-Konvention (Kommentar Zeilen 9–13 nennt „season visibility" ausdrücklich als Thema dieser Klasse) deckt das ab. Alternative: Er entfällt ersatzlos, wenn der Implementierer die thematische Passung nicht sieht — die Kernlieferung (Abschnitt 2) ist davon unabhängig. Entscheidung im Implementierungs-Commit dokumentieren.

## 4. Akzeptanzszenarien

### 4.1 Happy Path

1. `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --filter "FullyQualifiedName~ProgramRuleServiceTests_GenreMaterial"` — alle Tests der Klasse grün, inklusive des neuen In-Season-Tests.
2. Volle Testsuite `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` grün.
3. Logik-Prüfung der Kalenderunabhängigkeit (statt auf den Dezember zu warten): Das Fenster ist relativ zu `DateTime.UtcNow.Date` definiert; die Inklusivitätsbedingung `start <= date && end >= date` ist für jeden beliebigen UTC-Tag erfüllt, da `start` stets einen Tag vor und `end` stets einen Tag nach dem Laufdatum liegt. Kurz schriftlich im Bericht festhalten.

### 4.2 Negativprobe (Test sichert das Verhalten tatsächlich ab)

Vorgehen: Produktivcode temporär kaputtmachen, Test muss fehlschlagen, danach rückgängig machen. Zwei geeignete Mutationen (mindestens eine durchführen, idealerweise beide):

1. **Label-Bedingung invertieren** in `GenreCanonicalResolver.cs` Zeile 110: `!IsVisible(genre, now)` → `IsVisible(genre, now)`. Erwartung: Der neue In-Season-Test schlägt fehl (Name enthält jetzt das Fenster-Label); gleichzeitig schlägt der bestehende Out-of-Season-Test fehl — beidseitige Absicherung nachgewiesen.
2. **Inklusivität brechen** in Zeile 41: `start <= date && end >= date` → `start < date && end > date`. Erwartung: Der optionale Boundary-Test (falls umgesetzt) schlägt fehl; der ±1-Tage-Haupttest bleibt bei dieser Mutation grün (innenliegendes Datum) — das ist erwartetes Verhalten, kein Mangel, und wird im Bericht ehrlich benannt.

Anschließend Mutationen vollständig zurücknehmen (`git checkout --` der Produktivdatei) und erneut grün verifizieren. Die Produktivdatei darf in keinem Commit des Schritts enthalten sein.

### 4.3 Definition of Done (gemäß AGENTS.md Abschnitt 7)

- `dotnet build VideoPlayer.sln` in Debug **und** Release fehlerfrei.
- Volle Testsuite grün. Einzelne Playwright-Flakes werden einzeln mehrfach wiederholt und im Bericht benannt, nie deaktiviert oder abgeschwächt.
- Keine neuen Tabellen/Spalten ⇒ kein `VideoWebPlayerBackupData`-Eintrag und keine EF-Migration nötig.
- Keine Berechtigungsänderung (Admin-Erzwang bleibt unangetastet, `inventory.md` Abschnitt 4).
- Hilfe-Doku/README/Release Notes: nicht betroffen (kein Verhaltens- oder Feature-Change). Die optionalen Konventionsnotizen sind explizit ausgeschlossen, siehe Abschnitt 5.
- Keine neuen NuGet-Abhängigkeiten.

## 5. Offene Punkte (nicht blockierend)

Die im `requirement.md` (Abschnitt „Offene Punkte") genannten Issue-Entscheidungen sind **nicht blockierend** für diesen Plan und brauchen keine Anwenderantwort vor der Implementierung:

- **Schließen vs. Prävention:** Der Plan setzt die in `requirement.md` bereits getroffene Übersetzung (Prävention als reine Testverbesserung) um. Wünscht der Anwender nur ein Schließen, entfällt die Umsetzung insgesamt — das ist eine Entscheidung über das Issue als Ganzes, nicht über diesen Plan.
- **Optionale Konvention gegen feste saisonale Fenster:** explizit aus dem Scope ausgeschlossen (`requirement.md` Scope-Ausschlüsse). Kann später als kleine Doku-Notiz ergänzt werden, ist kein Teil dieses Schritts.
- **Optionale TimeProvider-Injektion:** außerhalb des Scopes (tiefergehende Produktivcode-Änderung, ggf. eigenes Follow-up-Issue). Der Plan ist gerade so gebaut, dass er ohne TimeProvider auskommt — relative Fenster bzw. direkter statischer Aufruf mit injiziertem `now`.

## 6. Hinweise zur Implementierung

- **Helper-Nutzung exakt wie in `inventory.md` Abschnitt 2.2:** `AddGenreAsync(fixture, "Weihnachten", ct, start: start, end: end)` — `start`/`end` sind die optionalen Saison-Grenzen und werden direkt in `Genre.StartDate`/`EndDate` geschrieben. Keine Helper-Änderung nötig.
- **Ausschließlich `DateTime.UtcNow.Date`** als Zeitbasis in den Testdaten — niemals `DateTime.Now`/`DateTime.Today` (Lokalzeit). Begründung: Der Produktivaufruf verwendet `DateTime.UtcNow` (`ProgramRuleService.cs:112`, `inventory.md` Abschnitt 4) und `Genre.StartDate/EndDate` sind bewusst UTC-konventionsfreie Kalenderdaten (`inventory.md` Abschnitt 5).
- **Testklassen-Konventionen:** Name nach Muster `Methode_Szenario_ErwartetesErgebnis` (wie der Bestandstest), `[Fact]` (bzw. `[Theory]` für den optionalen Boundary-Test), `TestContext.Current.CancellationToken`, Fixture über `PairingTestDb.CreateAsync` mit eigenem, eindeutigem Namen, `using var` für das Fixture.
- **en dash beachten:** Nur für den Fall, dass im Test Fenster-Label-Texte erwartet werden — der En-Dash `–` (U+2013) ist kein Bindestrich (`inventory.md` Abschnitt 2.4, Punkt 3). Im neuen In-Season-Test kommt kein Label vor; relevant nur bei Verwechslung beim Copy-Paste.
- **Commit-Strategie:** Ein Commit für den neuen Test (plus optionaler Boundary-Test), Nachricht deutsch, mit `Closes #401` im Body (Closing-Keyword gemäß globaler Regel; Issue #401 ist aus dem Kontext bekannt). Autor über `GIT_AUTHOR_NAME`/`GIT_COMMITTER_NAME` auf den Agenten setzen (AGENTS.md Abschnitt 6), `Co-Authored-By`-Zeile bleibt. Die temporären Negativprobe-Mutationen am Produktivcode werden **niemals** committet.
- **Keine Untracked-Dateien anderer anfassen** (AGENTS.md Abschnitt 8); Berichts-/Handover-Pflichten gemäß AGENTS.md Abschnitte 2 und 5: Bearbeiter-Eintrag in `handover.md` vor Beginn, Abnahme durch einen anderen Agenten.

## 7. Schätzung: Iterationen und Risiken

- **Aufwand:** sehr klein. Ein Test (plus optionaler zweiter), keine Produktivcode-Änderung, kein Schema. Erwartet: 1 Implementierungsiteration, 1 Abnahmerunde.
- **Risiken:**
  - *Gering — Sortierreihenfolge:* Falls weitere Genres oder Sortierdetails übersehen werden, schlägt die Array-Assertion fehl; mit dem Bauplan aus `inventory.md` (Sortierung case-insensitiv, `"Immer"` vor `"Weihnachten"`) ist das abgedeckt.
  - *Gering — Fixture-Namenskollision:* Bei Wiederverwendung des bestehenden Fixture-Namens `rule-options-season` könnte State kollidieren; durch eigenen Namen ausgeschlossen.
  - *Sehr gering — Mitternachts-Race des ±1-Fensters bei mehrtägiger Laufzeit:* Praktisch ausgeschlossen (Testlauf dauert Sekunden); der Tag nach dem Fensterende (D+2) läge mehr als 24 h nach dem Seeden.
  - *Kein Risiko durch CI/Release:* reine Testdatei, keine Abhängigkeiten.
  - *Einziger fachlicher Diskussionspunkt in der Abnahme:* thematische Passung des optionalen statischen Resolver-Tests in dieser Klasse (Abschnitt 3). Nicht blockierend, da optional.
