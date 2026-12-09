# Bestandsaufnahme — Issue #401: kalenderabhängiger Testfehlschlag

Stand: 2026-12-08. Reine Leseanalyse; Produktivcode und Tests wurden nicht geändert.

## 1. Ausgangslage und Scope

Die übersetzte Anforderung (`requirement.md`) verlangt ausschließlich eine Testverbesserung: Die Genre-Material-Optionen sollen beidseitig — in-season und out-of-season — datumsunabhängig abgesichert werden. Der frühere Fehler des Out-of-Season-Tests ist bereits durch Commit `b5f9604` behoben: Das feste Fenster `01.12.–26.12.` wurde durch ein relatives Fenster `heute+30` bis `heute+60` ersetzt.

Zentrale Einschränkung: `ProgramRuleService.GetGenreMaterialOptionsAsync` ruft die Saisonlogik mit `DateTime.UtcNow` auf; eine `TimeProvider`-Injektion ist ausdrücklich außerhalb des Scopes. Der neue In-Season-Test muss daher ebenfalls ein relatives Fenster um den aktuellen UTC-Tag legen.

## 2. Testdatei `VideoWebPlayer.Tests/ProgramRuleServiceTests_GenreMaterial.cs`

### 2.1 Klassen- und Fixture-Aufbau

Die Klasse ist als thematisch passende Testklasse für Genre-Material deklariert:

- `ProgramRuleServiceTests_GenreMaterial` in `VideoWebPlayer.Tests/ProgramRuleServiceTests_GenreMaterial.cs:14`.
- Ihr Kommentar nennt in den Zeilen 9–13 ausdrücklich die sender-spezifische Genre-Optionsquelle einschließlich „season visibility“.

`SetupAsync` (`VideoWebPlayer.Tests/ProgramRuleServiceTests_GenreMaterial.cs:16-24`) hat die Signatur:

```csharp
private static async Task<(ProgramRuleService Service, string AdminId, string UserId, long ChannelId)> SetupAsync(
    PairingTestDb fixture, CancellationToken ct)
```

Ablauf:

- Zeile 19: Admin über `fixture.CreateUserAsync("admin@test.com", isAdmin: true)`
- Zeile 20: Nicht-Admin über `fixture.CreateUserAsync("user@test.com", isAdmin: false)`
- Zeile 21: `new ProgramRuleService(fixture.Db)`
- Zeile 22: `service.GetOrCreateChannelAsync(ct)`
- Zeile 23: Rückgabe `(service, admin.Id, user.Id, channel.Id)`

### 2.2 `AddGenreAsync` — exakte Helper-Signatur

`AddGenreAsync` steht in `VideoWebPlayer.Tests/ProgramRuleServiceTests_GenreMaterial.cs:32-50`:

```csharp
private static async Task<Genre> AddGenreAsync(PairingTestDb fixture, string name, CancellationToken ct, long sourceId = 1,
    bool isHidden = false, IEnumerable<string>? alternates = null, DateTime? start = null, DateTime? end = null)
```

Wichtige Details:

- `start` und `end` sind die optionalen Saison-Grenzen und werden direkt in `Genre.StartDate` bzw. `Genre.EndDate` geschrieben (Zeile 40):

  ```csharp
  var genre = new Genre { Name = name, MediaSourceId = sourceId, IsHidden = isHidden, StartDate = start, EndDate = end };
  ```

- Zeilen 35–39 legen bei Bedarf die `MediaSource` mit der übergebenen `sourceId` an.
- Zeilen 43–48 ergänzen optionale Alternativnamen als `GenreName`-Zeilen.
- Für den neuen In-Season-Test genügt daher:

  ```csharp
  await AddGenreAsync(fixture, "Weihnachten", ct, start: start, end: end);
  ```

### 2.3 `PairingTestDb`: echtes SQLite, nicht EF InMemory

`PairingTestDb` liegt in `VideoWebPlayer.Tests/Helpers/PairingTestDb.cs`:

- Zeilen 14–17: „Shared in-memory SQLite database fixture“.
- Zeilen 102–106 erzeugen eine SQLite-Verbindung der Form `Data Source=file:{dbName}?mode=memory&cache=shared` und öffnen sie.
- Zeile 110 registriert `ApplicationDbContext` mit `UseSqlite(connectionString)`.
- Zeile 126 ruft `db.Database.EnsureCreatedAsync(ct)` auf.
- Zeilen 85–100 legen Benutzer über den echten `UserManager<ApplicationUser>` an.

Damit laufen die Genre-Optionstests gegen echtes SQLite im Speicher, nicht gegen den EF-Core-InMemory-Provider.

### 2.4 Bestehender Out-of-Season-Test

Der bestehende Test steht in `VideoWebPlayer.Tests/ProgramRuleServiceTests_GenreMaterial.cs:227-243`:

```csharp
[Fact]
public async Task GetGenreMaterialOptions_OutOfSeasonGenre_ListedWithWindowLabel()
{
    var ct = TestContext.Current.CancellationToken;
    using var fixture = await PairingTestDb.CreateAsync("rule-options-season", ct);
    var (service, adminId, _, _) = await SetupAsync(fixture, ct);
    // Fenster liegt garantiert in der Zukunft (heute+30..+60) — ein festes Datum wie
    // 01.12.–26.12. wäre jährlich wiederkehrend und im Dezember selbst in Season.
    var start = DateTime.UtcNow.Date.AddDays(30);
    var end = start.AddDays(30);
    await AddGenreAsync(fixture, "Weihnachten", ct, start: start, end: end);
    await AddGenreAsync(fixture, "Immer", ct);

    var options = await service.GetGenreMaterialOptionsAsync(adminId, null, ct);

    Assert.Equal(["Immer", $"Weihnachten ({start:dd.MM.}–{end:dd.MM.})"], options.Select(o => o.Name).ToArray());
}
```

Wichtige Beobachtungen:

1. Die Datenbasis ist relativ zur Laufzeit (`DateTime.UtcNow.Date`, Zeile 235), nicht mehr fest verdrahtet.
2. `start` liegt 30 Tage in der Zukunft, `end` weitere 30 Tage später (Zeilen 235–236). Selbst ein Mitternachtswechsel während des Tests lässt das Fenster eindeutig out-of-season.
3. Der erwartete Name enthält einen Gedankenstrich/en dash `–` (U+2013), keinen einfachen Bindestrich (Zeile 242).
4. Die Ausgabe ist namens-sortiert; deshalb steht `"Immer"` vor dem Weihnachts-Genre.
5. Der Testname folgt der Konvention `Methode_Szenario_ErwartetesErgebnis`.

### 2.5 Direkter Bauplan für den fehlenden In-Season-Gegenpart

Ohne Produktivcode- oder Helper-Änderung kann der neue Test in derselben Klasse ergänzt werden. Naheliegender Name nach der Testkonvention:

`GetGenreMaterialOptions_InSeasonGenre_ListedWithoutWindowLabel`

Geeignetes datumsunabhängiges Fenster:

```csharp
var start = DateTime.UtcNow.Date.AddDays(-1);
var end = DateTime.UtcNow.Date.AddDays(1);
```

Erwartung: Das saisonale Genre erscheint nur als `"Weihnachten"`, ohne Fenster-Label; zusammen mit `"Immer"` also voraussichtlich `["Immer", "Weihnachten"]`. Ein Fenster von gestern bis morgen bleibt auch dann in-season, wenn der Testlauf genau über eine UTC-Mitternacht läuft. Noch großzügiger wäre z. B. ±2 Tage; wichtig ist nur, dass beide Grenzen gesetzt sind und das Produktivdatum (`DateTime.UtcNow` im Service) eindeutig eingeschlossen ist.

## 3. Saison- und Label-Logik in `GenreCanonicalResolver`

Die relevante Logik liegt in `VideoWebPlayer/Services/GenreCanonicalResolver.cs`; `BuildOptions` ist dort Zeile 92.

### 3.1 `IsVisible`: in/out of season

`IsVisible` steht in `VideoWebPlayer/Services/GenreCanonicalResolver.cs:25-42`:

```csharp
public static bool IsVisible(Genre genre, DateTime now)
{
    if (genre.IsHidden)
        return false;

    if (genre.StartDate is null || genre.EndDate is null)
        return true;

    var start = genre.StartDate.Value;
    var end = genre.EndDate.Value;
    var date = now.Date;
    while (end < date)
    {
        start = start.AddYears(1);
        end = end.AddYears(1);
    }
    return start <= date && end >= date;
}
```

Semantik:

- Versteckte Genres sind nie sichtbar (Zeilen 27–28).
- Fehlt mindestens eine Saison-Grenze, gilt das Genre als dauerhaft sichtbar (Zeilen 30–31).
- Das Referenzdatum ist `now.Date` (Zeile 35). Für den hier betrachteten Produktivpfad ist `now` ein UTC-`DateTime`.
- Liegt `end` vor dem Referenzdatum, werden beide Grenzen jährlich weitergeschoben (Zeilen 36–40). Das Fenster ist damit jährlich wiederkehrend.
- Der in-season-Test ist inklusiv: `start <= date && end >= date` (Zeile 41).

### 3.2 `BuildOptions` und `includeOutOfSeason`

`BuildOptions` steht in `VideoWebPlayer/Services/GenreCanonicalResolver.cs:92-98`:

```csharp
public static List<DtoGenreOption> BuildOptions(IReadOnlyCollection<Genre> genres, DateTime now, bool includeOutOfSeason = false)
    => genres
        .Where(g => !string.IsNullOrWhiteSpace(g.Name) && !g.IsHidden && !HasEffectiveAlternates(g) && (includeOutOfSeason || IsVisible(g, now)))
        .GroupBy(g => g.Name.Trim(), StringComparer.OrdinalIgnoreCase)
        .Select(g => new DtoGenreOption { Id = g.Min(x => x.Id), Name = OptionName(g.First(), g.Key, now) })
        .OrderBy(o => o.Name, StringComparer.OrdinalIgnoreCase)
        .ToList();
```

Bedeutung der Filterbedingung in Zeile 94:

- leere/whitespace-Namen fallen weg,
- `IsHidden` fällt weg,
- Genres mit effektiven Alternativnamen fallen weg,
- bei `includeOutOfSeason: false` zusätzlich out-of-season-Genres weg,
- bei `includeOutOfSeason: true` bleiben out-of-season-Genres in der Liste.

Die XML-Doku in den Zeilen 84–89 beschreibt dieselbe Semantik: `true` hält Genres außerhalb ihres Fensters für Konfigurations-UIs wählbar und labelt sie; `false` filtert wie zuvor.

Die Ergebnismenge wird in Zeile 95 case-insensitiv nach getrimmtem Namen dedupliziert. Die Option-ID ist die kleinste reale Genre-ID der Gruppe (Zeile 96). Die Sortierung erfolgt case-insensitiv nach dem finalen Optionsnamen (Zeile 97). Bei mehreren gleichnamigen Genre-Zeilen mit unterschiedlichen Fenstern entscheidet `g.First()` in Zeile 96 darüber, welche Zeile für die Label-Bildung herangezogen wird; für die hier betrachteten Tests mit nur je einer Zeile pro Name ist das irrelevant.

### 3.3 Fenster-Label

`OptionName` und `includeWindow` stehen in `VideoWebPlayer/Services/GenreCanonicalResolver.cs:104-110`:

```csharp
private static string OptionName(Genre genre, string name, DateTime now)
    => includeWindow(genre, now)
        ? $"{name} ({genre.StartDate:dd.MM.}–{genre.EndDate:dd.MM.})"
        : name;

private static bool includeWindow(Genre genre, DateTime now)
    => genre.StartDate is not null && genre.EndDate is not null && !IsVisible(genre, now);
```

Konsequenzen:

- Das Label wird nur ergänzt, wenn **beide** Grenzen gesetzt sind **und** das Genre zum Referenzzeitpunkt nicht sichtbar ist (Zeile 110).
- Ein in-season-Genre erhält folglich den nackten Namen ohne Klammerzusatz (Zeilen 105–107).
- Das Format ist `Name (dd.MM.–dd.MM.)`; das Trennzeichen zwischen den Datumswerten ist der en dash `–`.
- Das Label verwendet die konfigurierten Originalgrenzen, nicht die jährlich weitergeschobenen Vergleichswerte aus `IsVisible`.

## 4. Aufruf in `ProgramRuleService`

`GetGenreMaterialOptionsAsync` steht in `VideoWebPlayer/Services/ProgramRuleService.cs:102-113`:

```csharp
public async Task<List<DtoGenreOption>> GetGenreMaterialOptionsAsync(string userId, IReadOnlyCollection<long>? mediaSourceIds, CancellationToken cancellationToken = default)
{
    await RequireAdminAsync(userId, cancellationToken);

    var filter = mediaSourceIds is { Count: > 0 } ? mediaSourceIds.ToHashSet() : null;
    var genres = await _db.Genres
        .AsNoTracking()
        .Include(g => g.AlternateNames)
        .Where(g => filter == null || filter.Contains(g.MediaSourceId))
        .ToListAsync(cancellationToken);
    return GenreCanonicalResolver.BuildOptions(genres, DateTime.UtcNow, includeOutOfSeason: true);
}
```

Wichtig:

- Admin-Rechte werden serverseitig erzwungen (Zeile 104).
- Alternativnamen werden für die kanonische Auflösung eager geladen (Zeile 109).
- Der einzige relevante Produktivaufruf von `BuildOptions` verwendet `DateTime.UtcNow` und `includeOutOfSeason: true` (Zeile 112).
- Da `TimeProvider` hier nicht injiziert wird, kann der Test die Zeit nicht einfrieren. Die Testdaten müssen relativ zu `DateTime.UtcNow.Date` angelegt werden.

## 5. UTC- versus lokale Datumssemantik

`Genre.StartDate` und `Genre.EndDate` sind reine Kalenderdaten ohne UTC-Konvention:

- `VideoWebPlayer/Data/Genre.cs:36` und `:41`: beide optional, `null = immer sichtbar`.
- `VideoWebPlayer/Data/Configurations/GenreConfiguration.cs:15-17`: explizites Opt-out aus der zentralen UTC-Konvertierung:

  ```csharp
  // Reines Datumsfenster ohne UTC-Semantik: Opt-out aus der zentralen UTC-Konvention.
  builder.Property(g => g.StartDate).HasConversion((ValueConverter?)null);
  builder.Property(g => g.EndDate).HasConversion((ValueConverter?)null);
  ```

- Die zentrale Konvention in `VideoWebPlayer/Data/ApplicationDbContext.cs:729-748` materialisiert andere `DateTime`-Spalten als UTC, nimmt `Genre.StartDate/EndDate` aber ausdrücklich aus (Zeilen 735–739).
- `VideoWebPlayer.Tests/DateTimeKindUtcTests.cs:23-31` listet `Genre.StartDate`/`EndDate` als geprüfte Nicht-UTC-Spalten; Zeilen 154–157 behaupten `DateTimeKind.Unspecified` und exakten Roundtrip.

Für die Implementierung heißt das: Die Testdaten sollten auf derselben Basis wie der Produktivaufruf aufbauen, also `DateTime.UtcNow.Date`, nicht `DateTime.Now` oder lokalem Kalendertag. Die Label-Formatierung selbst ist eine reine Datumsformatierung der gespeicherten Werte.

## 6. Repoweiter Scan nach kalenderabhängigen Tests

Gescannt wurde `VideoWebPlayer.Tests` nach festen Dezember-/Weihnachtsdaten (`new DateTime(..., 12, ...)`, target-typed `new(..., 12, ...)`, `yyyy-12-*`), Begriffen wie `Weihnachten`/`Christmas`/`December`, saisonalen `StartDate`/`EndDate` sowie `DateTime.Now`/`Today`/`UtcNow` in Verbindung mit Zeitfenstern. Die sehr zahlreichen `DateTime.UtcNow`-Verwendungen als Timeout, CreatedAt-Zeitstempel oder technische Frist ohne kalenderlogische Assertion wurden nicht als Zeitbomben gewertet.

### 6.1 Ergebnis im Genre-/Saisonbereich

| Fundstelle | Bewertung | Begründung |
|---|---|---|
| `VideoWebPlayer.Tests/ProgramRuleServiceTests_GenreMaterial.cs:227-243` | **sicher; ursprünglicher Befund bereits behoben** | Fenster relativ zu `DateTime.UtcNow.Date` (`+30` bis `+60`, Zeilen 235–236); dadurch an jedem Kalendertag out-of-season. |
| `VideoWebPlayer.Tests/ProgramScheduleServiceTests_Genres.cs:157-177` | **sicher** | Festes Weihnachtsfenster `2025-12-01` bis `2025-12-26` (Zeilen 162–164), aber der Planungszeitpunkt ist explizit injiziert: `now = ... 2026-10-24 ...` in Zeile 168 und Übergabe in Zeile 173. Kein Bezug zur Wanduhr. |
| `VideoWebPlayer.Tests/ProgramScheduleServiceTests_Genres.cs:180-199` | **sicher** | In-Season-Gegenstück der Planung mit festem Oktoberfenster (Zeilen 185–188) und ebenfalls explizit injiziertem `now` (Zeilen 191, 196). |
| `VideoWebPlayer.Tests/ProgramScheduleServiceTests_Genres.cs:276-318` | **sicher** | `runNow` wird zwar von der Wanduhr abgeleitet (`DateTime.UtcNow.Date.AddDays(-3)`, Zeile 288), aber sowohl Saisonfenster als auch sämtliche Service-Aufrufe benutzen genau diesen injizierten Laufzeitpunkt (Zeilen 299–300, 305–317). Der Test prüft gerade diese utcNow-Basis und hängt nicht vom aktuellen Kalenderdatum ab. |
| `VideoWebPlayer.Tests/SeasonalHomeServiceTests.cs:14-40` | **sicher** | Reine Funktionstests von `SeasonalGenreWindow.GetExpiry` mit explizit übergebenen Stichtagen (u. a. Zeilen 21–29, 35–39). |
| `VideoWebPlayer.Tests/SeasonalHomeServiceTests.cs:56-58,77-93` | **sicher** | Feste Halloween-/Dezemberfenster, aber ein `ManualTimeProvider` fixiert den Stichtag in Zeile 77 und wird kontrolliert weitergeschaltet (Zeilen 92–93). |
| `VideoWebPlayer.Tests/SeasonalGenresE2ETests.cs:31,58,172-175,216-225` | **sicher** | Feste saisonale Fenster, aber der `TimeProvider` der Anwendung wird durch die steuerbare `SeasonalClock` ersetzt (Registrierung Zeile 58; Initialwert/Setter Zeilen 216–225). |
| `VideoWebPlayer.Tests/MediaSourceClassifierGenreInheritanceTests.cs:80-137` | **sicher** | Festes Weihnachtsfenster in Zeilen 100–108 wird nur als Konfiguration vererbt; die Assertions vergleichen die kopierten Grenzen (Zeilen 124–130). Es findet keine Auswertung gegen das aktuelle Datum statt. |
| `VideoWebPlayer.Tests/MediaSourceClassifierGenreInheritanceTests.cs:262-291` | **sicher** | Festes Sommerfenster dient als bereits vorhandene Konfiguration und wird nur auf Nicht-Überschreiben geprüft. |
| `VideoWebPlayer.Tests/ProgramScheduleServiceTests_Generation.cs:83-106` | **sicher** | Weihnachts-/Feiertagsszenario mit festem Datum, aber `now` ist explizit auf 2026-12-24 gesetzt und wird in den Service übergeben (Zeilen 91–97). |
| `VideoWebPlayer.Tests/ProgramScheduleServiceTests_Generation.cs:290-316` | **sicher** | Holiday-Window um Weihnachten; Stichtag ist explizit injiziert (Zeilen 297–307). |
| `VideoWebPlayer.Tests/ProgramScheduleServiceTests_Halloween.cs:21-24,97-100,145-180` | **sicher** | Das jährliche Halloween-Fenster ist ein fester fachlicher Testinput; die Planungsläufe erhalten feste Zeitpunkte wie 2026-10-30 (Zeilen 155–156). |
| `VideoWebPlayer.Tests/ProgramRuleValidityTests.cs:17-235` | **sicher** | Reine Unit-Tests der statischen Validity-Logik mit expliziten `DateOnly`-Prüftagen; keine Wanduhr. |
| `VideoWebPlayer.Tests/GermanHolidayCalendarTests.cs:9-95` | **sicher** | Reine Kalenderberechnung für explizit übergebene Jahre/Daten; feste Weihnachtstage sind erwartete Rechenergebnisse, keine Laufzeitabhängigkeit. |
| `VideoWebPlayer.Tests/ProgramRuleServiceTests_Crud.cs:82-184` | **sicher** | Feste Validity-Daten werden nur auf Persistierung/Roundtrip geprüft, nicht gegen „heute“ ausgewertet. |
| `VideoWebPlayer.Tests/ProgramRuleServiceTests_Validation.cs:137-358` | **sicher** | Feste Datumswerte dienen Validierungs- und Normalisierungsregeln; keine Auswertung gegen die Wanduhr. |
| `VideoWebPlayer.Tests/TVSenderAdminValidityE2ETests.cs:94-147` | **sicher für die getestete Behauptung** | Feste Dezember-2026-Eingaben prüfen Editor/Label-Formatierung. Nach Ablauf dieses Zeitraums können die Regeln fachlich ungültig sein, die Assertions verlangen aber nur vorhandene Zeilen und Labeltexte, nicht „gültig“. |
| `VideoWebPlayer.Tests/DateTimeKindUtcTests.cs:133-164` | **sicher** | Feste `Genre.StartDate/EndDate` prüfen nur `DateTimeKind.Unspecified` und Roundtrip, keine Saisonlogik. |

### 6.2 Dynamische Datumswerte außerhalb der Genre-Saisonlogik

Diese Stellen sind nicht Teil der Genre-Fensterlogik, fielen aber beim Scan auf:

| Fundstelle | Bewertung | Begründung |
|---|---|---|
| `VideoWebPlayer.Tests/ProgramRuleServiceTests_Crud.cs:217-247` | **betroffen, aber nur als sehr schmale Mitternachts-Race** | Das „ungültige“ Jahresfenster wird als Monat/Tag des morgigen Tages berechnet (Zeilen 229–237). `GetRulesAsync` bestimmt sein „heute“ später erneut aus `DateTime.UtcNow` (`VideoWebPlayer/Services/ProgramRuleService.cs:97-98`). Läuft der Test exakt über Mitternacht, wird das Fenster zum heutigen Fenster und die Regel wäre gültig. Kein festes Kalenderdatum, aber ein sehr schmaler uhrzeitabhängiger Restrand. |
| `VideoWebPlayer.Tests/TVSenderAdminValidityE2ETests.cs:150-175` | **betroffen, aber nur als sehr schmale Mitternachts-Race** | Gleiche Konstruktion per `DateTime.Now.AddDays(1)` in Zeilen 156–161; die E2E-Seite bewertet später erneut. Wegen der längeren Laufzeit ist die Race praktisch etwas relevanter, aber weiterhin auf den exakten Mitternachtsübergang beschränkt. |
| `VideoWebPlayer.Tests/TVSenderAdminValidityE2ETests.cs:177-211` | **sicher** | „Gestern“ als Enddatum (Zeile 185) bleibt auch bei einem Mitternachtswechsel abgelaufen. |
| `VideoWebPlayer.Tests/ProgramScheduleWorkerTests.cs:90-133` | **sicher** | `ValidTo = localYesterday` bleibt nach einem Mitternachtswechsel weiterhin in der Vergangenheit; die Erwartung „abgelaufen“ kippt nicht. |
| `VideoWebPlayer.Tests/Components/TVSenderAdminTests_DayBar.cs:27-40,52-97,135-178` | **sicher** | Slots werden relativ zum aktuellen lokalen Tag bzw. Morgen geseedet; die heute-Seeds wählen bewusst eine Uhrzeit innerhalb des Ladefernsters (Zeilen 27–36). Erwartete `data-day`-Werte werden aus denselben Seeds berechnet. |
| `VideoWebPlayer.Tests/TVSenderAdminE2ETests.cs:282-333` | **sicher** | Nach Issue #321 wird ein fester lokaler Zeitpunkt am Folgetag (`DateTime.Today.AddDays(1).AddHours(12)`, Zeilen 288–293) verwendet und der Tag explizit in der UI ausgewählt (Zeilen 319-325). Das ist eine bereits behobene frühere Uhrzeitabhängigkeit. |
| `VideoWebPlayer.Tests/TVSenderAdminDayBarE2ETests.cs:41-62` und `65-106` | **sicher** | Die beiden Plantage werden relativ zum aktuellen Datum gelegt und die erwarteten Werte aus denselben Variablen formatiert. |
| `VideoWebPlayer.Tests/TVSenderAdminClipBlocksE2ETests.cs:57-97` | **sicher für die eigentliche Clipblock-Behauptung** | Slots beginnen relativ am nächsten UTC-Tag um 08:00 (Zeile 57); die Assertions betreffen Gruppierung/Anzeige, nicht saisonale Sichtbarkeit. |

### 6.3 Scan-Fazit

Im direkten Genre-/Saisonbereich wurde **keine weitere akute kalenderabhängige Zeitbombe** gefunden. Die festen Weihnachts-/Dezemberdaten sind entweder reine Testeingaben für deterministische Logik oder durch injizierte Zeitpunkte abgesichert. Die einzige relevante nicht injizierbare Produktivzeit ist weiterhin `ProgramRuleService.GetGenreMaterialOptionsAsync` → `BuildOptions(..., DateTime.UtcNow, includeOutOfSeason: true)`; genau deshalb gehört der neue In-Season-Test in die bereits relativ aufgebaute `ProgramRuleServiceTests_GenreMaterial`-Datei.

Die beiden Mitternachts-Races in Validity-Sortiertests sind reale, aber sehr schmale Restrisiken außerhalb des Issue-Scopes. Sie sind keine festen Saisonfenster und keine Weihnachts-Zeitbomben; eine Behebung wäre eher ein separates Testhärtungs-Thema.

## 7. Testkonventionen und Definition of Done

### 7.1 Testklassen- und Namenskonvention

Aus `~/.claude/skills/test-class-structure/SKILL.md`:

- Zeilen 14–16: Klassen werden nach Thema getrennt und `{TestedClass}Tests_{Topic}` benannt.
- Zeilen 17–18: eine Methode testet genau ein Verhalten; Methodennamen folgen `MethodName_Scenario_ExpectedOutcome`.
- Zeilen 31–34: neue Methoden nur in thematisch passende bestehende Klassen.

`ProgramRuleServiceTests_GenreMaterial` ist thematisch passend, weil die Klasse bereits die Genre-Optionsquelle und deren Saison-Sichtbarkeit abdeckt. Ein zusätzlicher Test `GetGenreMaterialOptions_InSeasonGenre_ListedWithoutWindowLabel` erfüllt die Benennungskonvention und prüft genau ein Verhalten.

### 7.2 Repository-Regeln aus `AGENTS.md`

Für die spätere Umsetzung relevant:

- `AGENTS.md:79-80`: Build in Debug **und** Release muss fehlerfrei sein.
- `AGENTS.md:81-83`: volle Testsuite `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` grün; Flaky-Ausfälle ehrlich wiederholen/berichten, nichts deaktivieren oder abschwächen.
- `AGENTS.md:87-88`: datenbanknahe Tests gegen echtes SQLite; diese Erwartung erfüllt `PairingTestDb` bereits.
- `AGENTS.md:89`: Berechtigungen serverseitig erzwingen — hier bereits durch `RequireAdminAsync` gegeben.
- `AGENTS.md:92-93`: Änderungen außerhalb des Auftrags gehören in eigene Commits und müssen berichtet werden.
- Für diese Aufgabe nicht relevant, aber im DoD-Kontext: Keine neue Tabelle/Spalte, keine Migration, keine neue NuGet-Abhängigkeit, keine UI-Änderung.

## 8. Konsequenz für die Umsetzungsplanung

1. Nur `VideoWebPlayer.Tests/ProgramRuleServiceTests_GenreMaterial.cs` muss voraussichtlich geändert werden.
2. Es sind keine neuen Helper nötig; `SetupAsync`, `AddGenreAsync` und `PairingTestDb` decken den Fall ab.
3. Der In-Season-Test sollte ein UTC-relativ gesetztes Mehr-Tages-Fenster um den aktuellen Tag verwenden und den nackten Genre-Namen ohne Fenster-Label erwarten.
4. Der bestehende Out-of-Season-Test kann unverändert bleiben; er ist bereits datumsunabhängig.
5. Die Negativprobe kann später gezielt an zwei Produktivstellen erfolgen, ohne sie dauerhaft zu ändern: `includeWindow`/Label-Bedingung in `GenreCanonicalResolver.cs:104-110` oder in/out-Erkennung in `IsVisible` (`:25-42`). Beide Tests zusammen unterscheiden dann tatsächlich beide Verhaltensseiten.
