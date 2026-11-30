← [Zurück zur Übersicht](index.md)

# Persistenz — Technischer Ablauf: UTC-Konvention für `DateTime`-Spalten

## Übersicht

SQLite speichert `DateTime` als kindlosen `TEXT`-Wert; EF Core materialisierte deshalb
bislang `DateTimeKind.Unspecified`, obwohl nahezu alle persistierten Zeitstempel
vertraglich UTC sind. Seit Issue #270 registriert
`ApplicationDbContext.ConfigureConventions` eine zentrale Konvention, die jede
persistierte `DateTime`- und `DateTime?`-Spalte beim Lesen mit `DateTimeKind.Utc`
versieht — die 18 geprüften Datumsfelder ohne UTC-Semantik sind per explizitem Opt-out
ausgenommen. Speicherformat, Bestandsdaten und Schema bleiben unverändert; es gibt keine
Migration.

## Ablauf

### 1. Konverter-Registrierung per Konvention

Beim Modellbau wendet `ApplicationDbContext.ConfigureConventions` die Konverter auf alle
`DateTime`- und `DateTime?`-Properties aller Entitätstypen an.

Beteiligte Komponenten:

- `ApplicationDbContext.ConfigureConventions` — registriert
  `Properties<DateTime>().HaveConversion<UtcDateTimeConverter>()` und
  `Properties<DateTime?>().HaveConversion<UtcNullableDateTimeConverter>()`.
- `UtcDateTimeConverter` (`VideoWebPlayer/Data/UtcDateTimeConverters.cs`) —
  `ValueConverter<DateTime, DateTime>`: Schreibseite `v => v` (Identität), Leseseite
  `DateTime.SpecifyKind(v, DateTimeKind.Utc)`.
- `UtcNullableDateTimeConverter` (gleiche Datei) — null-sichere nullable Variante; EF Core
  wendet einen `DateTime`-Konverter nicht auf `DateTime?`-Properties an, die eigene
  Klasse ist deshalb zwingend (`HaveConversion<T>` verlangt außerdem einen
  parameterlosen Konstruktor).

### 2. Opt-outs für Nicht-UTC-Spalten

Anschließend laufen die `IEntityTypeConfiguration<T>`-Klassen
(`ApplyConfigurationsFromAssembly` in `OnModelCreating`); explizite
Property-Konfiguration schlägt die Konvention. 18 Spalten entfernen den Konverter per
`HasConversion((ValueConverter?)null)`:

| Entität | Spalten | Konfigurationsklasse | Begründung |
|---------|---------|----------------------|------------|
| `Genre` | `StartDate`, `EndDate` | `GenreConfiguration` | Reine Datumsfenster saisonaler Listen; `SeasonalGenreWindow` arbeitet auf `.Date`. |
| `Movie` | `ReleaseDate`, `PremieredAt`, `EndedAt` | `MovieConfiguration` | NFO-XML-Datumsfelder via `DateTime.TryParse` — keine Zeitzone. |
| `TVShow` | `ReleaseDate`, `PremieredAt`, `EndedAt` | `TVShowConfiguration` | Ebenso (geerbt von `MediaBaseEntry`). |
| `TVShowSeason` | `ReleaseDate`, `PremieredAt`, `EndedAt` | `TVShowSeasonConfiguration` | Ebenso. |
| `TVShowEpisode` | `ReleaseDate`, `PremieredAt`, `EndedAt` | `TVShowEpisodeConfiguration` | Ebenso. |
| `MovieCollection` | `ReleaseDate`, `PremieredAt`, `EndedAt` | `MovieCollectionConfiguration` | Ebenso. |
| `RecentEntry` | `PublishedAt` | `RecentEntryConfiguration` | Hybride Semantik: `RecentEntryService` kopiert `PremieredAt ?? ReleaseDate ?? CreatedAt` — trägt je nach Quelle einen NFO-Datumswert oder einen UTC-Zeitstempel; pauschale UTC-Markierung wäre falsch. |

### 3. Materialisierung beim Lesen

- **UTC-Spalte:** EF wendet den Konverter an → `Kind == Utc`. `new DateTimeOffset(wert)`
  ergibt Offset `Zero`, `ToUniversalTime()` ist ein exakter Round-Trip,
  JSON-Serialisierung erzeugt das `Z`-Suffix, `ToLocalTime()` konvertiert korrekt.
- **Opt-out-Spalte:** ohne Konverter → `Kind == Unspecified` (unverändert).
- **Schreiben:** die Schreibseite der Konverter ist Identität — Speicherformat (`TEXT`),
  Bestandsdaten und die Query-Übersetzung sind unverändert. `ExecuteUpdateAsync`- und
  `SqliteParameter`-Schreibwege (z. B. `PlaylistBackfillMarking`, `PairingService`)
  laufen an der Materialisierung ohnehin vorbei und sind unberührt. Backup/Restore liest
  über `DbDataReader` ebenfalls an der EF-Materialisierung vorbei.

## Pflegeregel für neue Spalten

Jede neue `DateTime`-/`DateTime?`-Spalte wird durch die Konvention automatisch als UTC
materialisiert. Eine neue Spalte **ohne** UTC-Semantik (reines Datumsfeld, NFO-Datum,
gemischte Herkunft) braucht ein explizites Opt-out per
`HasConversion((ValueConverter?)null)` in ihrer `IEntityTypeConfiguration<T>`-Klasse —
dieselbe Regel steht als Kommentar an `ConfigureConventions`. Der Metadaten-Audit-Test
`DateTimeKindUtcTests.Model_NonUtcColumns_HaveNoConverter` schreibt die Nicht-UTC-Menge
fest und schlägt fehl, sobald die tatsächliche Menge abweicht — eine fehlende
Opt-out-Entscheidung fällt damit im Test auf.

## Fehlerbehandlung

Die Konvention hat keinen eigenen Fehlerpfad; EF Core übergibt `null` nie an Konverter
(die nullable Variante ist trotzdem null-sicher implementiert). Regressionssicherung
liegt in `VideoWebPlayer.Tests/DateTimeKindUtcTests.cs` gegen echtes SQLite:
`Kind == Utc`-Nachweise je Konverter-Pfad (nullable/nicht-nullable), `Unspecified`-Nachweise
für die Opt-outs, sabotage-diskriminierende Asserts (`DateTimeOffset.Offset == Zero`,
`ToUniversalTime()`-Identität) sowie der Metadaten-Audit-Test für die 18er-Menge.
