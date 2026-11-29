# Umsetzungsplan: `DateTimeKind` für weitere UTC-Spalten klären (Issue #270)

## Übersicht

Die in Issue #260 für `ProgramSlot.Start`/`End`/`CreatedAt` eingeführte `UtcOnRead`-Konvertierung
(Schreibseite Identität, Leseseite `DateTime.SpecifyKind(v, DateTimeKind.Utc)`) wird auf alle übrigen
persistierten `DateTime`-/`DateTime?`-Spalten mit UTC-Semantik ausgeweitet. Umgesetzt wird das über
einen zentralen Konventions-Konverter (`ConfigureConventions` im `ApplicationDbContext`, EF Core 10)
mit expliziten Opt-outs für die 18 geprüften Nicht-UTC-Spalten. Zusätzlich werden die obsoleten
`SpecifyKind`-Lese-Workarounds entfernt und ein Kind-verlierender Rundungsbefund in
`EnsureMediaItemExistsAsync` korrigiert. Betroffen sind ausschließlich die EF-Modellkonfiguration,
zwei Service-Stellen und das Testprojekt — keine UI-, Schema- oder Datenänderung.

## Scope-Klärung

Verbindliche fachliche Abgrenzung vor der Umsetzung — übernommen bzw. konkretisiert aus dem Abschnitt
`Fachlicher Scope` der `requirement.md`:

| Feld | Festlegung |
|------|------------|
| Verarbeitungseinheit | Die EF-Core-Materialisierung einer persistierten `DateTime`-/`DateTime?`-Eigenschaft einer Entität des `ApplicationDbContext` (SQLite-Provider). `DateTimeOffset`-Werte, `DateOnly`/`TimeOnly`-Spalten (`ProgramRule`, `Setup`) und In-Memory-DTOs ohne Persistenz sind nicht Teil des Problems. |
| Auslösende Ereignisse | Kein Nutzerereignis — technische Härtung der Persistenzschicht, wirksam bei jeder EF-Materialisierung über die Modellkonfiguration (`ConfigureConventions` im `ApplicationDbContext` + `IEntityTypeConfiguration<T>`-Klassen für Opt-outs). |
| Erwartete Wirkung | Geladene UTC-Spalten tragen `Kind == Utc` (`new DateTimeOffset(wert)` → Offset `Zero`, `ToUniversalTime()` → exakter Round-Trip, JSON → `Z`-Suffix, `ToLocalTime()` → korrekte Konvertierung statt zufällig richtiger). Die 18 Nicht-UTC-Spalten bleiben nachweislich `Unspecified`. Obsolete `SpecifyKind`-Lese-Workarounds entfallen. |
| Umgang mit fehlenden Objekten | Fachlich nicht zutreffend. Technisch: die verbindliche Nicht-UTC-Liste aus dem Spalten-Audit (18 Spalten, `inventory/models.md`) wird als explizite Opt-out-Konfiguration im Code erzeugt und im PR dokumentiert. |

### Scope-Ausschlüsse

| # | Einschränkung / Ausschluss | Begründung | Status |
|---|----------------------------|------------|--------|
| 1 | `RecentEntry.PublishedAt` wird **nicht** als UTC deklariert (bleibt `Unspecified`, Opt-out). | Hybrid-Semantik: `RecentEntryService` kopiert `PremieredAt ?? ReleaseDate ?? CreatedAt` — trägt je nach Quelle einen NFO-Datumswert oder einen UTC-Zeitstempel. Pauschale UTC-Markierung würde Datums-Herkünfte fälschlich kind-markieren und `ToLocalTime()`-Aufrufe verfälschen. | bestätigt (2026-11-29, Issue-Kommentar) |
| 2 | Die ~20 `SpecifyKind`-Stellen in Tests (`ProgramScheduleServiceTests_*`, `PrimetimeSeed`, `TVSenderAdminE2ETests_AgeWindow`) werden nicht aufgeräumt. | Sie werden durch die Konvertierung zu No-ops, bleiben aber korrekt — reine Kosmetik, kein Funktionsfehler. Aufräumchurn gehört nicht zum Issue-Umfang. | bestätigt (2026-11-29, Issue-Kommentar) |
| 3 | Die `SpecifyKind`-Aufrufe auf der Schreibseite bleiben bestehen: `MediaSourceScanner` (4× auf `GetUtcNow().UtcDateTime`), `WatchedStatusService.cs:43` (Parameter-Normalisierung), `SeasonalGenreWindow.cs:28` (deklarierter API-Vertrag des Rückgabewerts). | Sie sind keine Kompensation der `Unspecified`-Materialisierung, sondern Eingangs-/Vertragsnormalisierung — vom Lesekonverter nicht berührt. Nur Lese-Workarounds werden durch das Issue obsolet. | bestätigt (2026-11-29, Issue-Kommentar) |
| 4 | Nebenbefund ohne Fix: `MediaBaseEntry.ClassifiedAt`/`MediaSource.ClassifiedAt` werden derzeit nie beschrieben (Schema-Spalten ohne Schreibquelle). | Die Konvention versorgt sie korrekt für den Fall künftiger Schreibzugriffe; das fehlende Beschreiben ist ein separater fachlicher Befund, kein Kind-Problem. | bestätigt (2026-11-29, Issue-Kommentar) |
| 5 | Nebenbefund ohne Fix: Sentinel `DateTime.MinValue` bei `MediaCollection.ScanDueAt`/`MediaSource.LastScannedAt` trägt `Unspecified`-Kind beim Schreiben. | Nach dem Lesen via Konverter `Utc` — tick-gleich zu `MinValue`, alle Vergleiche gegen `nowUtc` bleiben korrekt. Der Sentinel ist ein Datumswert ohne Zeitzonenbedeutung; die Harmonisierung der Schreibseite ist nicht Teil des Issues. | bestätigt (2026-11-29, Issue-Kommentar) |
| 6 | Kein Schema-Eingriff, keine Migration, keine `VideoWebPlayerBackupData`-Einträge, keine UI-/Anzeigeänderung. | Konverter sind kein Schema-Merkmal (verifiziert am `ProgramSlot`-Eintrag im `ApplicationDbContextModelSnapshot` ohne Conversion-Annotation); die Schreibseite bleibt Identität; keine neuen Tabellen/Spalten; keine neue Benutzerfunktion. | bestätigt (2026-11-29, Issue-Kommentar) |

> Ausschlüsse 1–6 am 2026-11-29 per Issue-Kommentar vom Anwender bestätigt.

## Designentscheidungen

| Komponente / Bereich | Gewählter Ansatz | Begründung |
|----------------------|-----------------|------------|
| `ApplicationDbContext` (Konverter-Registrierung) | Zentrale Konvention via `ConfigureConventions`: `Properties<DateTime>().HaveConversion<UtcDateTimeConverter>()` und `Properties<DateTime?>().HaveConversion<UtcNullableDateTimeConverter>()`; Opt-out je Nicht-UTC-Spalte über explizites `builder.Property(x => x.Prop).HasConversion((ValueConverter?)null)` in den `IEntityTypeConfiguration<T>`-Klassen. | 58 UTC-Kandidaten gegenüber 18 Ausnahmen — der Konventionsansatz braucht ~18 Opt-out-Zeilen statt ~58 `HasConversion`-Aufrufe und versorgt künftige UTC-Spalten automatisch. Die verbindliche Nicht-UTC-Liste liegt dadurch erzwungen im Code (nicht nur im PR-Text). Explizite Property-Konfiguration schlägt die Pre-convention-Konfiguration zuverlässig; `HasConversion(null)` entfernt den Konverter mit `ConfigurationSource.Explicit`. #260 entschied gegen die Konvention nur wegen des damals fehlenden Spalten-Audits — der liegt jetzt vollständig vor (79 Spalten, 32 Entitätstypen). |
| Konverter-Klassen | Zwei `ValueConverter`-Klassen `UtcDateTimeConverter` (`DateTime`→`DateTime`) und `UtcNullableDateTimeConverter` (`DateTime?`→`DateTime?`) in einer gemeinsamen Datei unter `VideoWebPlayer/Data/`. | `HaveConversion<TConverter>()` verlangt Konverter-Klassen mit parameterlosem Konstruktor; EF Core wendet einen `DateTime`-Konverter nicht auf `DateTime?` an — die nullable Variante ist zwingend separat nötig. Logik identisch zu #260: Schreibseite `v => v`, Leseseite `DateTime.SpecifyKind(v, DateTimeKind.Utc)` (nullable Variante null-sicher). |
| `ProgramSlotConfiguration` | Die privaten `UtcOnRead`-Instanz und die drei `HasConversion`-Aufrufe entfernen — `Start`/`End`/`CreatedAt` werden von der Konvention mitversorgt. | Vermeidet zwei parallele Mechanismen für dieselbe Wirkung; die bestehenden `ProgramSlotTests_DateTimeKind` bleiben als Regressionssicherung grün. |
| `RecentEntry.PublishedAt` | Nicht-UTC (Opt-out in neuer `RecentEntryConfiguration`). | Hybrid-Semantik (siehe Scope-Ausschluss 1); fachlich nicht eindeutig UTC, daher bewusst unmarkiert. |
| `SpecifyKind`-Fundstellen | Trennlinie „Lese-Workaround vs. Schreibseiten-Normalisierung": `PlaylistBackfillCoordinator.cs:189` und `ProgramGuideService.cs:144-145` entfernen (Lese-Workarounds, durch die Konvertierung obsolet/No-op); `MediaSourceScanner`, `WatchedStatusService`, `SeasonalGenreWindow` belassen. | Obsolet ist nur, was die `Unspecified`-Materialisierung kompensierte. Schreibseiten-`SpecifyKind` normalisiert Eingaben/berechnete Werte unabhängig vom EF-Leseweg (u. a. Schutz gegen nicht-UTC-`TimeProvider`-Doubles in Tests). |
| `EnsureMediaItemExistsAsync` (`ApplicationDbContext.cs:566,575`) | In Scope: die Minuten-Rundung `new DateTime(y,m,d,h,min,0,0)` erhält `DateTimeKind.Utc` als Argument. | Die Quellwerte kommen aus `GetLastWriteTimeUtc`/`LastWriteTimeUtc` (UTC); die Rundung verwirft derzeit das Kind — frisch geschriebene, noch getrackte Entitäten hätten `Unspecified`, neu gelesene `Utc`. Ein-Zeilen-Fix, der eine latente Inkonsistenz beseitigt. |
| Entitäten ohne `*Configuration`-Klasse | Neue Konfigurationsklassen nur für die vier Entitäten mit Opt-out-Bedarf: `GenreConfiguration`, `TVShowConfiguration`, `MovieCollectionConfiguration`, `RecentEntryConfiguration`. `FavoriteEntry`, `MediaSource` und `Setup` erhalten **keine** Klasse. | Reine UTC-Entitäten werden vollständig von der Konvention abgedeckt; eine Konfigurationsklasse nur für Opt-outs anzulegen hält den Diff minimal. `ApplyConfigurationsFromAssembly` nimmt die neuen Klassen automatisch auf. |

## Programmabläufe

### EF-Materialisierung mit UTC-Konvention

1. Beim Modellbau wendet `ConfigureConventions` den `UtcDateTimeConverter` auf alle `DateTime`- und
   `UtcNullableDateTimeConverter` auf alle `DateTime?`-Properties aller Entitätstypen an.
2. Anschließend laufen die `IEntityTypeConfiguration<T>`-Klassen (`ApplyConfigurationsFromAssembly`);
   explizite `HasConversion((ValueConverter?)null)`-Aufrufe entfernen den Konverter auf den 18
   Nicht-UTC-Spalten.
3. Beim Lesen aus SQLite materialisiert EF einen `DateTime`-Wert: ohne Konverter `Unspecified`
   (Opt-out-Spalten, unverändert), mit Konverter `Utc` (alle übrigen).
4. Beim Schreiben bleibt die Konverter-Richtung Identität — Speicherformat (`TEXT`) und Bestandsdaten
   unverändert; `ExecuteUpdateAsync`-/`SqliteParameter`-Schreibwege (z. B.
   `PlaylistBackfillMarking`, `PairingService`) laufen an der Materialisierung vorbei und sind
   unberührt.

Beteiligte Klassen/Komponenten: `ApplicationDbContext`, `UtcDateTimeConverter`,
`UtcNullableDateTimeConverter`, alle `*Configuration`-Klassen.

### `GetSafetySweepDueAtAsync` ohne Lese-Workaround

1. `PlaylistBackfillCoordinator.GetSafetySweepDueAtAsync` liest `Setup.PlaylistBackfillLastSweepAt`
   via `ProgramSettingsService.GetOrCreateSetupAsync`.
2. Der Wert materialisiert künftig mit `Kind == Utc`; `new DateTimeOffset(last)` liefert direkt
   Offset `Zero` — das `DateTime.SpecifyKind(last, DateTimeKind.Utc)` entfällt.
3. Vergleich gegen `_timeProvider.GetUtcNow()` und `AddHours(hours)` unverändert.

Beteiligte Klassen/Komponenten: `PlaylistBackfillCoordinator`, `ProgramSettingsService`, `Setup`.

### Programmguide-DTO-Abbildung ohne No-op

1. `ProgramGuideService.ToEntry` bildet `ProgramSlot`-Entitäten auf `DtoProgramGuideEntry` ab.
2. `slot.Start`/`slot.End` materialisieren seit #260 `Utc`; `new DateTimeOffset(slot.Start)` ergibt
   direkt Offset `Zero` — die `SpecifyKind`-Kapselung entfällt.

Beteiligte Klassen/Komponenten: `ProgramGuideService`, `ProgramSlot`, `DtoProgramGuideEntry`.

### Minuten-Rundung mit Kind-Erhalt

1. `EnsureMediaItemExistsAsync` rundet `MediaItem.CreatedAt` auf volle Minuten (Dedupe-Schüssel-
   Stabilität).
2. Das `new DateTime(...)` erhält `DateTimeKind.Utc`, sodass der gerundete Wert sein UTC-Kind
   behält — konsistent zu den Schreibquellen (`File.GetLastWriteTimeUtc`, `entry.LastWriteTimeUtc`)
   und zur Konvertierung beim erneuten Lesen.

Beteiligte Klassen/Komponenten: `ApplicationDbContext` (`EnsureMediaItemExistsAsync`), `MediaItem`.

## Neue Klassen

| Klasse | Typ | Zweck |
|--------|-----|-------|
| `UtcDateTimeConverter` | `ValueConverter<DateTime, DateTime>` (Klasse mit parameterlosem Konstruktor) | Zentraler Konverter: Schreibseite `v => v`, Leseseite `DateTime.SpecifyKind(v, DateTimeKind.Utc)`; Registrierung via `HaveConversion<UtcDateTimeConverter>()` für `Properties<DateTime>()`. Datei: `VideoWebPlayer/Data/UtcDateTimeConverters.cs` (beide Konverter gemeinsam). |
| `UtcNullableDateTimeConverter` | `ValueConverter<DateTime?, DateTime?>` | Nullable Variante derselben Konvertierung (null-sicher, obwohl EF `null` nie an Konverter übergibt) für `Properties<DateTime?>()`. |
| `GenreConfiguration` | `IEntityTypeConfiguration<Genre>` | Opt-out `HasConversion((ValueConverter?)null)` auf `StartDate`, `EndDate`. |
| `TVShowConfiguration` | `IEntityTypeConfiguration<TVShow>` | Opt-out auf `ReleaseDate`, `PremieredAt`, `EndedAt`. |
| `MovieCollectionConfiguration` | `IEntityTypeConfiguration<MovieCollection>` | Opt-out auf `ReleaseDate`, `PremieredAt`, `EndedAt`. |
| `RecentEntryConfiguration` | `IEntityTypeConfiguration<RecentEntry>` | Opt-out auf `PublishedAt` (Hybrid). |

## Änderungen an bestehenden Klassen

### `ApplicationDbContext` (DbContext)

- **Neue Methoden:** `ConfigureConventions(ModelConfigurationBuilder)` — Override; registriert
  `Properties<DateTime>().HaveConversion<UtcDateTimeConverter>()` und
  `Properties<DateTime?>().HaveConversion<UtcNullableDateTimeConverter>()`. Mit erklärendem
  Kommentar: UTC ist Konvention, Nicht-UTC-Spalten werden per `HasConversion(null)`-Opt-out in den
  Konfigurationsklassen ausgenommen; neue `DateTime`-Spalten ohne UTC-Semantik brauchen ein Opt-out.
- **Geänderte Methoden:** `EnsureMediaItemExistsAsync` — beide Rundungsstellen erhalten
  `DateTimeKind.Utc` im `new DateTime(...)`-Aufruf (Kind-Erhalt, s. Designentscheidung).

### `ProgramSlotConfiguration` (`IEntityTypeConfiguration<ProgramSlot>`)

- **Geänderte Methoden:** `Configure` — die drei `HasConversion(UtcOnRead)`-Aufrufe entfernen;
  privates Feld `UtcOnRead` entfernen (Konvention versorgt die Spalten). Keys/Index/FK unverändert.

### `MovieConfiguration` (`IEntityTypeConfiguration<Movie>`)

- **Geänderte Methoden:** `Configure` — Opt-outs `HasConversion((ValueConverter?)null)` auf
  `ReleaseDate`, `PremieredAt`, `EndedAt` ergänzen.

### `TVShowSeasonConfiguration` (`IEntityTypeConfiguration<TVShowSeason>`)

- **Geänderte Methoden:** `Configure` — Opt-outs auf `ReleaseDate`, `PremieredAt`, `EndedAt` ergänzen.

### `TVShowEpisodeConfiguration` (`IEntityTypeConfiguration<TVShowEpisode>`)

- **Geänderte Methoden:** `Configure` — Opt-outs auf `ReleaseDate`, `PremieredAt`, `EndedAt` ergänzen.

### `PlaylistBackfillCoordinator` (Service)

- **Geänderte Methoden:** `GetSafetySweepDueAtAsync` — `new DateTimeOffset(DateTime.SpecifyKind(last, DateTimeKind.Utc))`
  wird zu `new DateTimeOffset(last)`; der Wert ist durch den Konverter bereits `Utc`.

### `ProgramGuideService` (Service)

- **Geänderte Methoden:** `ToEntry` — `SpecifyKind`-Kapselung bei `StartUtc`/`EndUtc` entfernen
  (`new DateTimeOffset(slot.Start)` bzw. `slot.End`); seit #260 No-op.

## Datenbankmigrationen

Keine. `ValueConverter` sind kein Schema-Merkmal — der `ApplicationDbContextModelSnapshot` enthält
für `ProgramSlot` keine Conversion-Annotation, und #260 fügte keine Migration hinzu. Pflicht-
Verifikation am Ende: `dotnet ef migrations has-pending-model-changes --project VideoWebPlayer`
muss „No changes" melden.

## Validierungsregeln

Keine.

## Konfigurationsänderungen

Keine — die Wirkung wird ausschließlich über die EF-Modellkonfiguration verdrahtet.

## Seiteneffekte und Risiken

- **Kind-sensitive Verbraucher (gewollt):** `new DateTimeOffset(wert)` erhält Offset `Zero` statt des
  lokalen Offsets; `ToUniversalTime()` wird zum Round-Trip; JSON-Ausgaben erhalten `Z`-Suffix.
  `ToLocalTime()`-Anzeigen bleiben korrekt (heute nur zufällig richtig). Kein Verbraucher ist
  bekannt, der `Unspecified` voraussetzt.
- **Gefahr zukünftiger Spalten:** Eine künftige `DateTime`-Spalte ohne UTC-Semantik wird durch die
  Konvention automatisch UTC-markiert. Mitigiert durch: Kommentar in `ConfigureConventions`,
  Metadaten-Audit-Test (siehe Tests), der die Nicht-UTC-Liste als erwartete Menge festschreibt, und
  PR-Dokumentation.
- **`GetSafetySweepDueAtAsync`:** Verhaltensgleich — `new DateTimeOffset(Utc-Wert)` = bisheriges
  Ergebnis; bestehende `PlaylistBackfillCoordinatorTests` decken den Pfad gegen echtes SQLite ab.
- **EF `InMemory`-Tests:** unverändert — der Provider speichert Objekte direkt und materialisiert
  nicht über Konverter; gesetzte Kinds bleiben wie bisher.
- **Backup/Restore:** unberührt (`VideoWebPlayerBackupData` liest via `DbDataReader` an der
  EF-Materialisierung vorbei).
- **Query-Übersetzung:** unverändert — die Schreibseite der Konverter ist Identität; Parameter in
  `Where`/`SetProperty` werden unverändert ins SQL übernommen.
- **Identity-Entitäten:** geprüft — `ApplicationUser` und die Identity-Tabellen enthalten keine
  `DateTime`-Properties (`LockoutEnd` ist `DateTimeOffset?`); die Konvention erfasst sie nicht.
- **Test-`SpecifyKind`-Stellen:** werden zu No-ops und bleiben grün; sie könnten einen fälschlich
  entfernten Konverter in ihren Asserts maskieren — abgefangen durch die neuen dedizierten
  Kind-Tests.

## Umsetzungsreihenfolge

1. **Konverter-Klassen anlegen**
   - Voraussetzungen: Keine (EF Core 10 stellt `ValueConverter<,>`; `Microsoft.EntityFrameworkCore.Storage.ValueConversion` ist bereits im Gebrauch).
   - Beschreibung: `UtcDateTimeConverter` und `UtcNullableDateTimeConverter` in `VideoWebPlayer/Data/UtcDateTimeConverters.cs` mit dem #260-Konverter-Muster (Schreibseite Identität, Leseseite `SpecifyKind(Utc)`).

2. **`ConfigureConventions` im `ApplicationDbContext` überschreiben**
   - Voraussetzungen: Schritt 1 (Konverter-Klassen vorhanden).
   - Beschreibung: `Properties<DateTime>()` + `Properties<DateTime?>()` mit `HaveConversion<…>`; erklärender Kommentar inkl. Pflegehinweis für die Nicht-UTC-Opt-out-Liste. Vorab im selben Schritt verifizieren: kein `DateTime`-Property in Identity-Entitäten, keine Shadow-`DateTime`-Properties (Audit-Stand: keine).

3. **Opt-out-Konfigurationen ergänzen/anlegen**
   - Voraussetzungen: Schritt 2 (Konvention aktiv — sonst wären die Opt-outs wirkungslos/no-op).
   - Beschreibung: `HasConversion((ValueConverter?)null)` auf `ReleaseDate`/`PremieredAt`/`EndedAt` in `MovieConfiguration`, `TVShowSeasonConfiguration`, `TVShowEpisodeConfiguration` (bestehend) sowie `StartDate`/`EndDate` in neuer `GenreConfiguration`, `ReleaseDate`/`PremieredAt`/`EndedAt` in neuen `TVShowConfiguration`/`MovieCollectionConfiguration`, `PublishedAt` in neuer `RecentEntryConfiguration`. Jede Opt-out-Zeile mit Kurzkommentar (Datumsfenster/NFO-Datum/Hybrid).

4. **`ProgramSlotConfiguration` vereinfachen**
   - Voraussetzungen: Schritt 2 (Konvention versorgt `Start`/`End`/`CreatedAt`).
   - Beschreibung: `HasConversion(UtcOnRead)`-Aufrufe und privates `UtcOnRead`-Feld entfernen.

5. **Obsolete `SpecifyKind`-Lese-Workarounds entfernen**
   - Voraussetzungen: Schritt 2–3 (Leseseite materialisiert `Utc`).
   - Beschreibung: `PlaylistBackfillCoordinator.cs:189` → `new DateTimeOffset(last)`;
     `ProgramGuideService.cs:144-145` → `new DateTimeOffset(slot.Start)`/`slot.End`.

6. **`EnsureMediaItemExistsAsync`-Rundung kind-erhaltend korrigieren**
   - Voraussetzungen: Keine (unabhängig; Schreibseite).
   - Beschreibung: `DateTimeKind.Utc` als Argument in beiden `new DateTime(...)`-Rundungen ergänzen. Als eigener Commit (Änderung am Rand des Auftrags, im Bericht zu nennen).

7. **Regressionstests gegen echtes SQLite**
   - Voraussetzungen: Schritte 1–6; vorhandene Fixtures `ProgramScheduleTestDb` / `PairingTestDb` (Shared-Cache-In-Memory-SQLite + `EnsureCreated`) — bereits im Repo.
   - Beschreibung: Neue Testklasse mit `Kind == Utc`-Nachweisen je Ansatzpfad (nicht-nullable + nullable Spalte), Opt-out-Nachweisen (`Kind == Unspecified` nach Re-Read) und Metadaten-Audit-Test; sabotage-diskriminierende Asserts (`DateTimeOffset.Offset == Zero`, `ToUniversalTime()`-Identität).

8. **Verifikation**
   - Voraussetzungen: Schritte 1–7.
   - Beschreibung: `dotnet ef migrations has-pending-model-changes` (muss „No changes" melden);
     `dotnet build VideoPlayer.sln` Debug + Release fehlerfrei; volle Suite
     `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` grün; Sabotageprobe
     (Konvention bzw. ein Opt-out temporär entfernen → neue Tests müssen rot werden); PR-Text mit
     der vollständigen Nicht-UTC-Liste.

## Tests

### Neue Tests

| Test / Hilfsmethode | Testklasse | Was wird geprüft / bereitgestellt? |
|--------------------|------------|-------------------------------------|
| `ReadWatchedEntry_AfterSaveAndReload_ExposesUtcKind` | neue Klasse `DateTimeKindUtcTests` (z. B. `VideoWebPlayer.Tests/DateTimeKindUtcTests.cs`) | Nicht-nullable UTC-Spalte via Konvention: `WatchedEntry.WatchedAt` schreiben (via `ProgramScheduleTestDb`-Fixture + `WatchedEntries`), neu laden → `Kind == Utc` + Wertgleichheit. |
| `ReadNullableUtcColumn_AfterSaveAndReload_ExposesUtcKind` | `DateTimeKindUtcTests` | Nullable UTC-Spalte: `Setup.PlaylistBackfillLastSweepAt` (auch der frühere Workaround-Fall) und/oder `MediaItem.DurationProbedAt` (`SeedProbeItemAsync`) → `Kind == Utc` nach Re-Read. |
| `ReadUtcColumns_KindAwareApis_TreatValuesAsUtc` | `DateTimeKindUtcTests` | Sabotage-diskriminierend: `new DateTimeOffset(read.X).Offset == TimeSpan.Zero`, `ToUniversalTime()`-Identität auf mindestens einer nicht-nullable und einer nullable Spalte — rot, wenn der Konverter fehlt. |
| `PairingEntities_ReadAfterReload_ExposeUtcKind` | `DateTimeKindUtcTests` (Fixture: `PairingTestDb`) | Zweiter Entity-Bereich als Stichprobe: `PairingCode.CreatedAtUtc`/`ExpiresAtUtc`/`ConsumedAtUtc` bzw. `PairedDevice.IssuedAtUtc`/`RefreshToken.CreatedAtUtc` → `Kind == Utc`. |
| `NonUtcColumns_ReadAfterReload_RemainUnspecified` | `DateTimeKindUtcTests` | Opt-out-Pfad: `Genre.StartDate`/`EndDate` (nullable) und `Movie.ReleaseDate`/`PremieredAt`/`EndedAt` → nach Re-Read `Kind == Unspecified`, Werte tick-identisch. Rot, wenn ein Opt-out fehlt. |
| `RecentEntryPublishedAt_ReadAfterReload_RemainsUnspecified` | `DateTimeKindUtcTests` | Hybrid-Spalte: `PublishedAt` bleibt `Unspecified` (nicht-nullable Opt-out-Spalte). |
| `Model_NonUtcColumns_HaveNoConverter` | `DateTimeKindUtcTests` | Metadaten-Audit: über `db.Model.GetEntityTypes()` iterieren; die Menge aller `DateTime`/`DateTime?`-Properties **ohne** `GetValueConverter()` entspricht exakt der 18er-Nicht-UTC-Liste; Stichprobe der UTC-Spalten hat einen Konverter. Schreibt die PR-Pflichtliste als Code fest. |
| (Hilfe) Seed-/Reload-Helfer | `DateTimeKindUtcTests` | Entity speichern, `ChangeTracker.Clear()`/frischer Kontext, Re-Read (Muster `ProgramSlotTests_DateTimeKind`). |

### Betroffene bestehende Tests

| Test / Testklasse | Grund der Anpassung |
|-------------------|---------------------|
| `ProgramSlotTests_DateTimeKind` | Keine Codeänderung, aber Regressionssicherung für die Konvention: muss nach dem Entfernen des expliziten `HasConversion` weiterhin grün sein. |
| `PlaylistBackfillCoordinatorTests` | Kein Anpassungsbedarf erwartet — deckt `GetSafetySweepDueAtAsync` gegen echtes SQLite ab; Verhaltensgleichheit ist der Nachweis für die Workaround-Entfernung (beobachten). |
| `ProgramGuideServiceTests*` | Unverändert grün — `StartUtc`/`EndUtc`-Werte ändern sich nicht. |
| `ProgramScheduleServiceTests_*`, `PrimetimeSeed`, `TVSenderAdminE2ETests_AgeWindow` | Test-`SpecifyKind` wird No-op — bleibt grün, wird bewusst nicht aufgeräumt (Scope-Ausschluss 2). |

### E2E-Tests (primärer Funktionsnachweis)

Keine E2E-Tests erforderlich. Begründung: Die Anforderung ändert ausschließlich die
EF-Materialisierung (`Kind`-Flag von `DateTime`-Werten) — es gibt keinen neuen oder geänderten,
über UI oder Nutzeraktion erreichbaren Ablauf. Die sichtbare Anzeige (`ToLocalTime()`) ist bereits
heute korrekt und ändert ihr Ergebnis nicht. Der Nachweis kann nicht über die UI geführt werden,
weil `Kind` ein internes CLR-Attribut ist — der wirksame Prüfpunkt ist die SQLite-Materialisierung,
die durch die neuen Integrationstests gegen echtes SQLite (nicht EF `InMemory`, das Konverter nicht
ausübt) abgedeckt wird. Zusätzlich sichert die deterministische CI-Lane die gesamte Suite ab.

## Akzeptanzszenarien

| # | Szenario | Auslöser | Ausgangszustand | Schritte | Sichtbare Wirkung | Nachweis |
|---|----------|----------|------------------|----------|-------------------|----------|
| 1 | UTC-Spalte wird mit `Kind == Utc` materialisiert (Happy Path) | Beliebiger Schreib-/Lesepfad, z. B. `WatchedStatusService.MarkWatchedAsync` gefolgt von Neuladen | DB-Zeile mit UTC-Zeitstempel (oder frisch geschrieben) | Entität speichern → Kontext verwerfen/`ChangeTracker.Clear()` → Entität neu laden | `WatchedAt.Kind == Utc`; `new DateTimeOffset(WatchedAt).Offset == Zero`; `ToUniversalTime()` identisch | `DateTimeKindUtcTests` (echtes SQLite) |
| 2 | Nicht-UTC-Spalte bleibt unverändert | `Genre`-Datumsfenster bzw. `Movie.ReleaseDate` speichern und laden | Entität mit Datumswert | Speichern → neu laden | `Kind == Unspecified`, Wert tick-identisch — keine fälschliche UTC-Markierung | `NonUtcColumns_ReadAfterReload_RemainUnspecified` |
| 3 | Obsoleter Lese-Workaround entfernt, Verhalten identisch | `GetSafetySweepDueAtAsync` bei gesetztem `PlaylistBackfillLastSweepAt` | `Setup`-Zeile mit Sweep-Zeitstempel in der Vergangenheit | Methode aufrufen | `DateTimeOffset` mit Offset `Zero`, korrekte Fälligkeit — wie zuvor | `PlaylistBackfillCoordinatorTests` (bestehend, grün) + `ReadNullableUtcColumn_…` |
| 4 | Kein Schema-Eingriff | `dotnet ef migrations has-pending-model-changes --project VideoWebPlayer` | Modell nach Umsetzung | Befehl ausführen | „No changes have been made to the model since the last migration." | Tool-Ausgabe (manuelle Verifikation, im PR dokumentiert) |
| 5 | Nicht-UTC-Liste ist im Code festgeschrieben | Neuer `DateTime`-Property-Stand (heute 79 Spalten) | Modell mit Konvention + Opt-outs | Metadaten-Audit-Test | Die Menge der konverterfreien `DateTime`-Properties = exakt die 18 dokumentierten Nicht-UTC-Spalten | `Model_NonUtcColumns_HaveNoConverter` |
| 6 | Konverter-Verlust wird erkannt (Sabotage) | Entfernen von `ConfigureConventions` oder eines Opt-outs im Review | Umgesetzter Stand | Testlauf nach Sabotage | Neue Kind-Tests schlagen fehl | Sabotageprobe in der Abnahme |

## Offene Punkte

Keine.
