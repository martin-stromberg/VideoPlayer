# EF-Persistenz: DbContext, Konfigurationen, Konverter, Migrationen

## `ApplicationDbContext`

Datei: `VideoWebPlayer/Data/ApplicationDbContext.cs` (775 Zeilen, `partial`; zweite Datei:
`ApplicationDbContext.PlaylistBackfillMarking.cs`)

- Erbt von `IdentityDbContext<ApplicationUser>` (`Microsoft.AspNetCore.Identity.EntityFrameworkCore`).
- Konstruktor (Z. 28–40): `DbContextOptions<ApplicationDbContext>`, `EventManager`, optional
  `IPlaylistBackfillSignal`, `IProgramScheduleSignal`. Registriert zusätzlich die
  benutzerdefinierte SQLite-Funktion `lower_invariant` auf der Verbindung
  (`sqliteConnection.CreateFunction`, Z. 38–39).
- `DbSet`-Properties: Z. 41–245 — u. a. alle Entitäten aus dem Spalten-Audit
  ([models.md](models.md)). `DbSet<MediaEntry>`/`DbSet<MediaBaseEntry>` existieren nicht
  (Basisklassen sind nicht gemappt).
- `OnModelCreating` (Z. 766–773):
  ```csharp
  base.OnModelCreating(modelBuilder);
  modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
  modelBuilder.HasDbFunction(typeof(AppDbFunctions).GetMethod(nameof(AppDbFunctions.LowerInvariant))!);
  ```
- **`ConfigureConventions` ist nicht überschrieben** — der Ansatz-2-Haken
  (`ModelConfigurationBuilder.Properties<DateTime>().HaveConversion<…>()`) wäre neu.
  Die Methode ist in EF Core 10 verfügbar (`protected override void ConfigureConventions(
  ModelConfigurationBuilder configurationBuilder)`).
- Geschäftsmethoden mit Zeitbezug im Kontext: `AddMediaSourceAsync` setzt
  `source.CreatedAt = DateTime.UtcNow` (Z. 253); `EnsureMediaItemExistsAsync` rundet
  `MediaItem.CreatedAt` auf Minuten (Z. 566, 575 — `new DateTime(…,0,0)` ohne Kind, nimmt
  Kind der Quelle nicht mit!). **Achtung:** `new DateTime(y,m,d,h,min,0)` ohne
  `DateTimeKind`-Argument erzeugt `Unspecified` — die Rundung in
  `EnsureMediaItemExistsAsync` verwirft ein übergebenes `Utc`-Kind. Für die
  UTC-Konvertierung unschädlich (Converter setzt beim Lesen `Utc`), aber relevant als
  Code-Beobachtung.
- `ApplicationDbContext.PlaylistBackfillMarking.cs`: rohe SQL-Parameter
  (`new SqliteParameter("@at", DateTime.UtcNow)`, Z. 297) und `MarkedAt = now`
  (`now = DateTime.UtcNow`, Z. 344–353) — schreibt UTC, umgeht teilweise die EF-Materialisierung.

## `IEntityTypeConfiguration<T>`-Inventar (`VideoWebPlayer/Data/Configurations/`)

39 Konfigurationsklassen (alle `internal`/`public sealed class … : IEntityTypeConfiguration<T>`),
automatisch via `ApplyConfigurationsFromAssembly` aufgenommen:

`Actor`, `BackupOperationHistory`, `BackupSettings`, `BlockedLoginIp`,
`ContinueWatchingEntry`, `MediaCollection`, `MediaItem`, `MediaSourceUser`, `Movie`,
`MovieActor`, `MovieGenre`, `MovieMediaItem`, `PairedDevice`, `PairingCode`, `Picture`,
`Playlist`, `PlaylistBackfillMarker`, `PlaylistEntry`, `PlaylistEntryExclusion`,
`PlaylistGenre`, `ProgramClipGroup`, `ProgramClipGroupItem`, `ProgramRule`,
`ProgramRuleClipGroup`, `ProgramRuleCursor`, `ProgramRuleGenre`, `ProgramRuleMediaSource`,
`ProgramSlot`, `RefreshToken`, `TVChannel`, `TVShowEpisode`, `TVShowEpisodeActor`,
`TVShowEpisodeMediaItem`, `TVShowGenre`, `TVShowSeason`, `TvSenderUserAccess`,
`UnlockedMediaEntry`, `UpdateSettings`, `WatchedEntry`.

**Einzige `HasConversion`-/`ValueConverter`-Nutzung im gesamten Projekt:** `ProgramSlotConfiguration`
(Issue #260). Keine andere Konfiguration setzt einen Konverter.

## Der `UtcOnRead`-Konverter (Muster aus #260)

`VideoWebPlayer/Data/Configurations/ProgramSlotConfiguration.cs:12-18`:

```csharp
private static readonly ValueConverter<DateTime, DateTime> UtcOnRead =
    new(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
```

- Schreibrichtung Identität → Speicherformat und Bestandsdaten unverändert.
- Angewendet auf `Start`, `End`, `CreatedAt` (Z. 25, 26, 31).
- `private static readonly` — derzeit nur in dieser Klasse sichtbar; für Ausweitung ist eine
  gemeinsame Stelle nötig (z. B. statische Klasse in `Data/` bzw. `Data/Configurations/`).
- Für `DateTime?`-Properties: `ValueConverter<DateTime?, DateTime?>`-Variante nötig
  (in `ProgramSlotConfiguration` nicht vorhanden — alle drei Properties sind nicht-nullable).
  EF Core wendet Konverter `DateTime→DateTime` nicht automatisch auf `DateTime?` an;
  `HasConversion` auf einer nullable Property mit nicht-nullablem Konverter-Typ kompiliert
  nicht ohne explizite nullable Variante.
- Für `ConfigureConventions` (Ansatz 2) bietet EF Core
  `Properties<T>().HaveConversion(...)`: als generische Variante `HaveConversion<TConverter>()`
  (Konverter-Klasse mit parameterlosem Konstruktor) sowie als Instanz-Overload
  `HaveConversion(ValueConverter)` — die vorhandene `UtcOnRead`-Instanz ließe sich also
  direkt registrieren. Nötig sind zwei Registrierungen: `Properties<DateTime>()` **und**
  `Properties<DateTime?>()` (separate generische Property-Sets).
- Opt-out-Mechanismus für Nicht-UTC-Spalten bei Ansatz 2: explizite Property-Konfiguration
  `builder.Property(x => x.Prop).HasConversion(Identitaetskonverter)` schlägt die
  `ConfigureConventions`-Konvention (explizite Konfiguration hat Vorrang). Betroffene
  Stellen: `Genre.StartDate`/`EndDate`, `ReleaseDate`/`PremieredAt`/`EndedAt` an den fünf
  `MediaBaseEntry`-Erben, ggf. `RecentEntry.PublishedAt` — siehe
  [models.md](models.md), Abschnitt „Nicht-UTC-Spalten" und „Entitäten ohne Configuration".

## Migrationen

- Ordner: `VideoWebPlayer/Migrations/` — 175 Dateien, davon 87 Migrationspaare
  (`<14stelligeUTC>_<Name>.cs` + `.Designer.cs`) plus
  `ApplicationDbContextModelSnapshot.cs`.
- Naming: `yyyyMMddHHmmss_Add<Feature>` (UTC-Zeitstempel-Präfix).
- Letzte Migration: `20261108204836_AddSetupTvSenderOnAir`.
- **Snapshot enthält keine Konverter-Annotationen:** In `ApplicationDbContextModelSnapshot.cs`
  taucht `ProgramSlot` (Z. 1578, 2541) ohne Conversion-Eintrag auf — `ValueConverter` sind
  kein Schema-Merkmal und erzeugen **keine** Migration. Der #260-Commit (`1954a5e`)
  fügte entsprechend auch keine Migration hinzu.
- Verifikations-Kommando (Baseline ausgeführt):
  `dotnet ef migrations has-pending-model-changes --project VideoWebPlayer` →
  *„No changes have been made to the model since the last migration."* (Exit 0).
  dotnet-ef `11.0.0` ist installiert; kein `IDesignTimeDbContextFactory` nötig — die Tools
  bauen den Host aus `Program.cs` (`services.AddDbContext<ApplicationDbContext>(options =>
  options.UseSqlite(connectionString))`, `Extensions/ServiceCollectionExtensions.cs:162`).
- Keine neue Tabelle/Spalte nötig → `VideoWebPlayerBackupData`
  (`OptionalRestoreTables` Z. 23, `OptionalRestoreColumns` Z. 51) ist nicht zu ergänzen.
  Backup/Restore liest/schreibt via rohem ADO.NET (`DbDataReader`/`SqliteCommand`,
  `VideoWebPlayerBackupData.cs` Z. ~371–399) — EF-Konverter haben auf den
  Backup-/Restore-Pfad **keinen** Einfluss.

## Provider-/Laufzeitversionen

- `Microsoft.EntityFrameworkCore.Sqlite` `10.0.15`, `net10.0`
  (`VideoWebPlayer/VideoWebPlayer.csproj` Z. 3, 25).
- SQLite speichert `DateTime` als `TEXT` (`yyyy-MM-dd HH:mm:ss.FFFFFFF`) — die
  Kind-Information geht verloren → EF materialisiert `DateTimeKind.Unspecified`
  (Befund aus #260, unverändert gültig).
