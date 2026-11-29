# Übersetzte Anforderung: `DateTimeKind` für weitere UTC-Spalten klären (Issue #270)

## Fachliche Zusammenfassung

Die in Issue #260 für `ProgramSlot.Start`/`End`/`CreatedAt` eingeführte Deklaration von `DateTimeKind.Utc` beim Lesen (per EF-`ValueConverter`, Schreibseite Identität) soll auf alle weiteren `DateTime`-Spalten mit UTC-Semantik ausgeweitet werden. SQLite speichert `DateTime` als kindlosen Text und EF Core materialisiert deshalb `DateTimeKind.Unspecified`; kind-sensitive Verbraucher (`new DateTimeOffset(wert)`, `ToUniversalTime()`, JSON-Serialisierung, explizite `Kind`-Prüfungen) interpretieren solche Werte falsch. Nach der Umsetzung wird jede UTC-Spalte mit `Kind == Utc` materialisiert, Spalten ohne UTC-Semantik bleiben nachweislich unverändert, und überflüssig gewordene `SpecifyKind`-Workarounds werden entfernt oder begründet belassen.

## Fachlicher Scope

- **Verarbeitungseinheit:** Die EF-Core-Materialisierung einer persistierten `DateTime`-/`DateTime?`-Eigenschaft einer Entität des `ApplicationDbContext` (SQLite-Provider). Zum Scope gehört jede Entitätseigenschaft vom CLR-Typ `DateTime`/`DateTime?`; nicht zum Scope gehören `DateTimeOffset`-Werte (sie tragen ihren Offset selbst und haben kein Kind-Problem) und In-Memory-DTOs ohne Persistenz.
- **Auslösende Ereignisse:** Kein Nutzerereignis — technische Härtung der Persistenzschicht, ausgelöst bei jeder EF-Materialisierung (Lesen aus SQLite). Wirksam wird die Änderung über die Entity-Framework-Modellkonfiguration (`IEntityTypeConfiguration<T>`-Klassen in `VideoWebPlayer/Data/Configurations/` bzw. `ConfigureConventions` im `ApplicationDbContext`).
- **Erwartete Wirkung:** Beim Lesen geladenen UTC-Spalten tragen `Kind == Utc`. Sichtbar wird das für nachgelagerte Verarbeitungen, nicht direkt in der Anzeige: `new DateTimeOffset(wert)` bekommt Offset `Zero` statt des lokalen Offsets, `ToUniversalTime()` wird zum exakten Round-Trip, JSON-Serialisierung erzeugt ein `Z`-Suffix, und `ToLocalTime()` konvertiert korrekt (heute nur zufällig richtig, weil .NET `Unspecified` bei `ToLocalTime()` als UTC deutet). Serverseitige `SpecifyKind`-Kompensationen entfallen.
- **Umgang mit fehlenden Objekten:** Nicht zutreffend im fachlichen Sinn. Technische Voraussetzung: Für den Konventionsansatz (Ansatz 2) muss eine gepflegte Liste der Nicht-UTC-Spalten existieren, die von der Konvention ausgenommen bzw. explizit anders konfiguriert werden; diese Liste ist im Zuge der Umsetzung zu erzeugen und im PR zu dokumentieren (Akzeptanzkriterium).
- **Scope-Ausschlüsse:**
  - `ProgramSlot.Start`/`End`/`CreatedAt` sind seit #260 bereits konvertiert (`ProgramSlotConfiguration`, `UtcOnRead`-Converter) — nur Regressionssicherung, keine Neuarbeit.
  - Spalten ohne UTC-Semantik werden bewusst nicht als UTC deklariert: `Genre.StartDate`/`Genre.EndDate` (reine Datumsfenster, `SeasonalGenreWindow` arbeitet auf `.Date`), `MediaBaseEntry.ReleaseDate`/`PremieredAt`/`EndedAt` (aus NFO-XML via `DateTime.TryParse` gelesene Datumsfelder — betrifft `Movie`, `TVShow`, `TVShowSeason`, `TVShowEpisode`, `MovieCollection`).
  - `RecentEntry.PublishedAt` ist ein Hybrid (kopiert `PremieredAt`/`ReleaseDate`/`CreatedAt` in `RecentEntryService`) — vorsorglich nicht pauschal als UTC deklarieren; Entscheidung siehe Offene Fragen.
  - Keine Änderung des Speicherformats und keine Datenmigration: die Schreibseite der Konverter bleibt Identität (`v => v`), Bestandsdaten bleiben unverändert lesbar.
  - `DateTimeOffset`-Werte in DTOs/Entities (z. B. `BackupDescriptor.CreatedAtUtc`, Job-Snapshots `StartedAtUtc`/`CompletedAtUtc` in `ManualBackupJobService`/`RestoreBackupJobService`, `AutoUpdateStatusSnapshot`/`AutoUpdateInstallResult` in `Updates.razor`) sind fachlich korrekt, aber **nicht** Teil des Problems und bleiben unangetastet.
  - Keine neue UI-Funktionalität und keine sichtbare Anzeigeänderung: die `ToLocalTime()`-Anzeigen stimmen bereits; die Anforderung zielt auf Robustheit gegen kind-sensitive Verwendungen.
  - Neue Tabellen/Spalten werden nicht angelegt; `VideoWebPlayerBackupData`-Einträge (`OptionalRestoreTables`/`OptionalRestoreColumns`) sind deshalb nicht erforderlich.

## Betroffene Klassen und Komponenten

Voraussichtlich betroffen bzw. neu zu erstellen:

- **Datenmodell / EF-Konfiguration:**
  - `VideoWebPlayer/Data/Configurations/*.cs` — je nach Ansatz `HasConversion` auf allen UTC-`DateTime`-/`DateTime?`-Eigenschaften, oder
  - `VideoWebPlayer/Data/ApplicationDbContext.cs` — bei Ansatz 2 `ConfigureConventions` mit `Properties<DateTime>()`/`Properties<DateTime?>()` und Konverter-Registrierung (EF Core 10, .NET 10).
  - Neuer gemeinsamer `ValueConverter<DateTime, DateTime>` (Muster: `UtcOnRead` in `ProgramSlotConfiguration.cs:17-18` — Leseseite `DateTime.SpecifyKind(v, DateTimeKind.Utc)`, Schreibseite Identität); für `DateTime?` eine nullable Variante oder generischer Konverter.
- **Zu klassifizierende UTC-Spalten** (Schreibseiten schreiben `DateTime.UtcNow`, `TimeProvider.GetUtcNow()` oder `LastWriteTimeUtc` — Annahme, in der Bestandsaufnahme zu verifizieren):
  - `Actor.CreatedAt`; `BackupOperationHistory.StartedAtUtc`/`CompletedAtUtc`; `BackupSettings.UpdatedAtUtc`; `BlockedLoginIp.BlockedAtUtc`; `ContinueWatchingEntry.UpdatedAt`; `WatchedEntry.WatchedAt`; `FavoriteEntry.CreatedAt`
  - `MediaBaseEntry.CreatedAt`/`ClassifiedAt`; `MediaEntry.CreatedAt`/`ClassifiedAt` (ererbt u. a. an `MediaItem`); `MediaItem.DurationProbedAt`; `MediaCollection.LastScannedAt`/`ScanDueAt`; `MediaSource.LastScannedAt`
  - `Movie.AgeRatingClassifiedAt`/`ActorsClassifiedAt`; `TVShow.AgeRatingClassifiedAt`; `TVShowEpisode.ActorsClassifiedAt`/`BackgroundImageGeneratedAt`
  - `PairedDevice.IssuedAtUtc`/`LastUsedAtUtc`/`RevokedAtUtc`; `PairingCode.CreatedAtUtc`/`ExpiresAtUtc`/`ConsumedAtUtc`; `RefreshToken.CreatedAtUtc`/`ExpiresAtUtc`/`RevokedAtUtc`
  - `Playlist.CreatedAt`/`UpdatedAt`; `PlaylistEntry.AddedAt`; `PlaylistEntryExclusion.ExcludedAt`; `PlaylistBackfillMarker.MarkedAt`
  - `ProgramClipGroup.CreatedAt`/`UpdatedAt`; `ProgramRule.CreatedAt`/`UpdatedAt`; `ProgramRuleCursor.UpdatedAt`
  - `RecentEntry.CreatedAt` (UTC; `PublishedAt` siehe Ausschluss/Offene Fragen); `Setup.PlaylistBackfillLastSweepAt`; `TVChannel.CreatedAt`/`UpdatedAt`; `UnlockedMediaEntry.CreatedAt`; `UpdateSettings.UpdatedAtUtc`
- **Nicht-UTC-Spalten** (Liste im PR zu dokumentieren, unberührt lassen): `Genre.StartDate`/`EndDate`, `MediaBaseEntry.ReleaseDate`/`PremieredAt`/`EndedAt` (ererbt an `Movie`, `TVShow`, `TVShowSeason`, `TVShowEpisode`, `MovieCollection`), ggf. `RecentEntry.PublishedAt`.
- **Logikklassen / Services — `SpecifyKind`-Stellen prüfen und ggf. entfernen:**
  - `VideoWebPlayer/Services/PlaylistBackfillCoordinator.cs:189` — `new DateTimeOffset(DateTime.SpecifyKind(last, Utc))` auf dem gelesenen `Setup.PlaylistBackfillLastSweepAt`: durch die Konvertierung obsolet.
  - `VideoWebPlayer/Services/ProgramGuideService.cs:144-145` — `SpecifyKind` auf `slot.Start`/`slot.End`: bereits seit #260 obsolet (No-op auf bereits `Utc`-Werten).
  - `VideoWebPlayer/Services/MediaSourceScanner.cs:56,108,133,182` — `SpecifyKind` auf `_timeProvider.GetUtcNow().UtcDateTime` (Schreibseite, bereits `Utc`): nicht durch diesen Schritt verursacht/obsolet, aber als Redundanz zu bewerten.
  - `VideoWebPlayer/Services/WatchedStatusService.cs:43` — `SpecifyKind` auf dem Methodenparameter `watchedAtUtc` (Schreibseite/Input-Normalisierung): voraussichtlich bewusst zu belassen.
  - `VideoWebPlayer/Services/SeasonalGenreWindow.cs:28` — erzeugt einen Rückgabewert mit deklariertem UTC-Kind: kein DB-Workaround, belassen.
- **UI-Komponenten (indirekt betroffen, ohne Codeänderung):** `Components/Pages/Admin/TVSenderAdmin.razor`, `Components/Pages/Admin/Backups.razor` (`entry.StartedAtUtc` = `BackupOperationHistory`), `Components/Pages/Admin/Devices.razor`, `Components/Account/Pages/Manage/Devices.razor`, `Components/Playlists/PlaylistDetail.razor`, `Components/Playlists/PlaylistEntriesList.razor`. Die dort verwendeten `DateTimeOffset`-DTOs (`backup.CreatedAtUtc`, `snapshot.*AtUtc`, `result.StartedAt`) sind nicht betroffen.
- **In-Memory-DTOs (transitiv mitversorgt, keine eigene Konvertierung):** `MediaDurationProbeProgress.LastActivityAt`, `MediaDurationProbeDetailItem.LastAttemptAt`, `MediaDurationProbeRecentItem.ProbedAt` — alle aus `MediaItem.DurationProbedAt` abgeleitet.
- **Tests:**
  - Neue Regressionstests nach Muster `VideoWebPlayer.Tests/ProgramSlotTests_DateTimeKind.cs` gegen echtes SQLite (`ProgramScheduleTestDb` bzw. SQLite-In-Memory-Fixture — nicht EF `InMemory`, der die Konvertierung nicht ausübt): mindestens eine repräsentative Entität je gewähltem Ansatzpfad mit `Kind == Utc`-Nachweis, inkl. sabotage-diskriminierender Asserts (Muster: `ReadSlot_KindAwareApis_TreatValueAsUtc`).
  - Nachweis, dass Nicht-UTC-Spalten unberührt bleiben (z. B. `Kind != Utc` bzw. unveränderte Materialisierung für eine Datumsfeld-Entität).
  - Verifikation `dotnet ef migrations has-pending-model-changes` ohne Befund (Konverter ändern das Speicherformat nicht — wie in #260 verifiziert); Debug- und Release-Build sowie volle Testsuite grün.

## Implementierungsansatz

Zwei vom Auftraggeber benannte Alternativen; Entscheidung in der Umsetzungsplanung nach Prüfung der Spaltensemantik:

1. **Pro Entität/Spalte (kontrolliert, Fleißarbeit):** In jeder betroffenen `*Configuration`-Klasse (`IEntityTypeConfiguration<T>`, automatisch via `modelBuilder.ApplyConfigurationsFromAssembly` in `ApplicationDbContext.OnModelCreating`, `ApplicationDbContext.cs:770`) `builder.Property(x => x.Prop).HasConversion(UtcOnRead)` ergänzen — exakt das #260-Muster aus `ProgramSlotConfiguration`. Der `UtcOnRead`-Converter sollte dafür in eine gemeinsam genutzte Stelle ausgelagert werden (z. B. statische Klasse im `Data`-/Konfigurationsbereich), statt ihn je Klasse zu duplizieren.
2. **Zentraler Konventions-Konverter:** `protected override void ConfigureConventions(ModelConfigurationBuilder)` im `ApplicationDbContext` mit `configurationBuilder.Properties<DateTime>().HaveConversion<UtcOnReadConverter>()` und analog `Properties<DateTime?>()` für nullable Spalten. Voraussetzung: vollständiges Audit aller `DateTime`-Eigenschaften (Liste oben); Nicht-UTC-Spalten müssen von der Konvention ausgenommen werden — in EF Core durch explizite, die Konvention übersteuernde Property-Konfiguration (Annahme, in der Bestandsaufnahme zu verifizieren, welcher Ausnahmemechanismus für `Genre.StartDate`/`EndDate`, `MediaBaseEntry.ReleaseDate`/`PremieredAt`/`EndedAt` und ggf. `RecentEntry.PublishedAt` am saubersten ist).

Anschließend: `SpecifyKind`-Stellen in den genannten Services auf Obsoleszenz prüfen und entfernen oder begründet belassen (Akzeptanzkriterium); Regressionstests ergänzen; `has-pending-model-changes`, Debug-/Release-Build und volle Suite prüfen. Keine Migration erwartet (Store-Typ bleibt `TEXT`, Schreibseite Identität — Bestätigungspflicht über `dotnet ef migrations has-pending-model-changes`).

## Konfiguration

Keine konfigurierbare Funktion — die Laufzeitwirkung wird ausschließlich über die EF-Modellkonfiguration fest verdrahtet. Eine Anwendungseinstellung o. ä. ist nicht vorgesehen und aus der Anforderung nicht ableitbar.

## Offene Fragen

1. **Ansatzwahl:** Pro-Spalten-`HasConversion` (explizit, auditierbar, redundant bei ~60 Spalten) vs. `ConfigureConventions` (zentral, erfordert verlässlichen Ausnahmemechanismus und Pflege der Nicht-UTC-Liste bei neuen Spalten)? Die Anforderung lässt beide zu — Entscheidung in der Planung dokumentieren.
2. **`RecentEntry.PublishedAt`:** gemischte Semantik (kann einen NFO-Datumswert oder einen UTC-Zeitstempel tragen). Als Nicht-UTC-Spalte unberührt lassen oder bewusst als UTC deklarieren (was Datums-Herkünfte fälschlich kind-markiert)? Vorschlag: unberührt lassen und in der Nicht-UTC-Liste führen.
3. **`MediaEntry`/`MediaBaseEntry.CreatedAt`:** wird u. a. aus `GetLastWriteTimeUtc`/`LastWriteTimeUtc` befüllt — UTC-konform; in der Bestandsaufnahme gegen alle Schreibstellen verifizieren (Annahme).
4. **Test-`SpecifyKind`-Stellen** in `ProgramScheduleServiceTests_*`, `PrimetimeSeed` etc.: Mit Konvertierung werden sie zu No-ops — im selben Schritt aufräumen oder aus dem Scope lassen (Kosmetik)?
5. **Ausnahmemechanismus für Ansatz 2:** Welche konkrete Technik zum Opt-out einzelner Spalten aus `HaveConversion` gewählt wird (explizites `HasConversion` mit Identitätskonverter vs. Konvention nur auf markierte Property-Sets), ist in der Bestandsaufnahme/Planung zu klären.
