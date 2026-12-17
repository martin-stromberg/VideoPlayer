# Tests: Ausgangszustand und bestehende Abdeckung

## Test-Ausgangszustand vor der Umsetzung

- **Zeitpunkt:** 2026-12-17, Lauf gestartet ca. 05:56 Uhr, beendet ca. 06:07 Uhr (W. Europe
  Standard Time, UTC+1)
- **Branch:** `task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-4-ef-core-backup`
- **Commit-ID:** `50087739c29730fb225495721f21c75b034335d0` (`step: Entwicklungsschritt 4 (EF
  Core und Backup) auf In Arbeit gesetzt`)
- **Uncommittete Änderungen im getesteten Stand:** keine Code-Änderungen; nur untracked
  Dokumentationsverzeichnisse — `docs/features/task/...-schritt-1-sdk-festlegen/` (fremdes
  Arbeitsverzeichnis eines anderen Agenten, nicht angefasst) und
  `docs/features/task/...-schritt-4-ef-core-backup/` (dieser Auftrag: `requirement.md`, neu
  geschriebene `inventory/`-Artefakte). Produktivcode, Tests und Testkonfiguration sind
  unverändert gegenüber dem Commit.
- **Testumgebung:** Windows (MINGW64_NT-10.0-26300, Git Bash), .NET SDK `11.0.101` (einzige
  installierte SDK-Version, via `global.json` gepinnt: `version 11.0.101`,
  `rollForward latestFeature`, `allowPrerelease false`), Playwright-Chromium lokal installiert
  (`~/AppData/Local/ms-playwright`, u. a. chromium-1259) — E2E-/OsInterface-Tests laufen real
  und nicht im `SkipBrowser`-Frühausstieg.
- **Ermittelte Testsuiten und Quellen der Testbefehle:** einzige Testsuite des Repos ist
  `VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` (xunit.v3 3.2.2, `net11.0`, 473
  `.cs`-Dateien). Projektüblicher Befehl laut AGENTS.md §7 und Auftrag:
  `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj`. Die PR-CI
  (`.github/workflows/pr-staging-ci.yml`) fährt zusätzlich Release-gefilterte Lanes:
  blockierend `--filter "Category!=E2E&Category!=OsInterface"` mit Coverage-Gate (70 %
  Zeilenabdeckung, ReportGenerator 5.6.3) und best-effort `--filter "Category=OsInterface"`
  (`continue-on-error: true`, Retry über `scripts/Retry-FlakyTests.ps1`). Lane-Zugehörigkeit
  über `Category`-Traits (`E2E`, `OsInterface`, `Flaky`); `E2E ⊆ OsInterface` und
  `Flaky ⊆ OsInterface` werden von `FlakyConventionTests` abgesichert.

### Testläufe

| Lauf | Befehl inkl. Filter | Arbeitsverzeichnis | Exit-Code | Erfolgreich | Fehlgeschlagen | Übersprungen | Nachweis |
|------|--------------------|--------------------|-----------|-------------|----------------|--------------|----------|
| Baseline (Debug, ungefiltert) | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` | Repo-Root | 0 | 3029 | 0 | 2 | [dotnet-test-baseline.log](test-results/dotnet-test-baseline.log) |

Ausgabe des Laufs: `Bestanden! : Fehler: 0, erfolgreich: 3029, übersprungen: 2, gesamt: 3031,
Dauer: 6 m 51 s - VideoWebPlayer.Tests.dll (net11.0)`. Der Build im Lauf zeigt nur
vorhandene Warnungen (u. a. `CS0436` `RecentEntryType`-Namenskonflikt, `BL0008` in den
Identity-Scaffold-Seiten — beide bereits in der CI-`WarningsNotAsErrors`-Liste verzeichnet).

### Nachgewiesene bestehende Testfehler

Keine. Der Ausgangslauf ist vollständig grün (Exit-Code 0, 0 Fehler).

### Testlücken und Ausführungsprobleme

| Test | Grund / Umfang |
|------|----------------|
| `VideoWebPlayer.Tests.DevicePlaylistE2ETests_Playback.PairedDevice_ReportsProgressForMovieWithoutCollection_ContinueWatchingListStillLoads` | Explizit `[Fact(Skip = "Befund: api/continue-watching antwortet mit 500, wenn ein Film zu keiner Filmsammlung gehoert …")] ` — dokumentierter Produktiv-Befund, bewusst übersprungen (`DevicePlaylistE2ETests_Playback.cs:78`) |
| `VideoWebPlayer.Tests.Services.FfmpegToolDownloadServiceTests_Install.Run_OnUnix_SetsExecutableBit` | Plattform-Skip: Unix-Verhalten, unter Windows nicht ausführbar |

- Bekannt instabile Tests (Repository-Regel: einzeln wiederholen, nichts deaktivieren) — im
  Ausgangslauf **nicht** gefehlt: `TvSenderOnAirE2ETests.Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage`
  (einziger `[Flaky]`-Marker, `TvSenderOnAirE2ETests.cs:67`),
  `LiveTvClipBlocksE2ETests.LiveTv_ClipRun_RendersAggregatedBlockRow_WithInlineDetail`,
  `TVSenderAdminClipBlocksE2ETests.Sendeplan_ClipFillBlock_ShowsBlockCardAndDetailOverlay`.
- E2E-Tests ohne installierten Playwright-Browser steigen über `SkipBrowser = true` früh aus
  und zählen als erfolgreich (`PlaylistsE2ETestBase.InitializeAsync`, `MediaBoxContextMenuE2ETestBase`).
  In diesem Lauf sind Browser installiert; ob jeder E2E-Test den Browserpfad real durchlief,
  ist im Konsolenlog nicht je Test sichtbar (xUnit listet nur Skips/Fehler).
- 17 Testdateien laufen gegen EF InMemory (`UseInMemoryDatabase`, Liste in `querschnitt.md`):
  InMemory erzwingt weder Unique-Indizes noch Fremdschlüssel noch `DeleteBehavior` — für die
  Themen dieses Schritts nicht aussagekräftig; die relevanten Tests laufen gegen echtes SQLite.

## Testklassen (bereichsbezogen)

### Alt-Backup-Regressionstests — echtes SQLite (`mode=memory&cache=shared`) über `LegacyBackupArchiveBuilder`

`VideoWebPlayer.Tests/Services/Backups/` — Muster: `CreateSeededBackupAsync` (EnsureCreated-DB,
Admin + Setup seeden, `VideoWebPlayerBackupData` mit `UserId` in Factory) → aktuelles Archiv
schreiben → archivseitig auf Alt-Stand zurückschreiben (`RemoveTablesAsync`,
`RemoveColumnsAsync`, `AppendRowsAsync`) → `ReadFromAsync` muss ohne Fehler wiederherstellen.

- `VideoWebPlayerBackupDataTests` (27 Fakten/Theorien) — Legacy-Backups ohne
  `UnlockedMediaEntries`/`WatchedEntries`/`ContinueWatchingEndThresholdSeconds` u. a.;
  Validierungsfehlerfälle (Provider-Id, Schemaversion, unbekannte Tabellen/Spalten)
- `VideoWebPlayerBackupDataTests_AgeRatings` (1), `_AgeWindows` (1), `_ClipGroups` (2),
  `_DevicePairing` (6), `_HiddenInMenu` (1), `_LiveStreamStandbyMediaItem` (1),
  `_ProgramRuleLinks` (2), `_ProgramRuleValidity` (1), `_ProgramScheduleContentScope` (1),
  `_ProgramSlotIsClipFill` (2), `_StrandKey` (4), `_Trailer` (1), `_TvSenderEnabled` (1),
  `_TvSenderOnAir` (1), `_TvSenderUserAccess` (2) — je themenbezogener Alt-Stand
  (fehlende Tabellen/Spalten, teils angehängte verletzende Zeilen)
- `VideoWebPlayerBackupFacadeTests` — Fassadenlogik, EF InMemory
- `RestoreBackupJobServiceTests`, `RestoreInProgressMiddlewareTests`,
  `VideoWebPlayerAutomaticBackupRunnerTests`, `BackupSettingsServiceTests`,
  `BackupUploadSessionServiceTests_*` (5 Dateien), `BackupUploadE2ETests`,
  `BackupsControllerAuthorizationTests` — Job-/Middleware-/Upload-Pfade
  (InMemory bzw. ohne DB-Provider)

### Migrationstests gegen echtes SQLite (`IMigrator`, Vorgängerstand → latest)

- `SetupsSingleRowMigrationTests` (2) — `AddSetupsSingleRowIndex`: Dedup vorhandener
  `Setups`-Zeilen (älteste gewinnt), danach Single-Row-Unique-Index `UX_Setups_SingleRow`;
  Vorgänger `20261024072426_EnforceProgramRuleCursorNullStrandKeyUnique`
- `ProgramRuleCursorNullStrandKeyMigrationTests` (2) — Datenmigration der NULL-StrandKey-
  Duplikate (jüngste Zeile gewinnt) + gefilterter Unique-Index danach;
  Vorgänger `20261023055517_AddTvSenderUserAccess`

### Unique-Index-/FK-/Löschverhalten-Tests — echtes SQLite

- `ProgramRuleCursorUniquenessTests` (3, via `ProgramScheduleTestDb`) — filtered Unique
  (2. NULL-StrandKey → `DbUpdateException`), verschiedene StrandKeys erlaubt, doppelter
  nicht-NULL StrandKey abgelehnt
- `ProgramClipGroupTests` (5, via `ProgramScheduleTestDb`) — NOCASE-Unique Gruppenname,
  Komposit-PK-Duplikat (rohe SQL-Probe), Kaskaden `DeleteGroup`/`DeleteRule`
- `TvSenderUserAccessTests` (3, via `ProgramScheduleTestDb`) — Allowlist mit
  `AspNetUsers`-FK, atomare Replace-Semantik
- `ApplicationDbContextTests` (12, eigener `DeleteTestContext` auf `SqliteConnection`) —
  `DeleteMediaSourceAsync`-Löschverhalten inkl. Events, `Update`-Kopien,
  `MediaSource`-Default `Sftp`
- `PlaylistServiceTests_*` (22 Dateien, 233 Tests, via `PlaylistServiceTestBase` auf
  `UseSqlite` + `EnsureCreated`) — u. a. `_DeleteWithConflictResolution`, `_Exclusion`,
  `_RemoveMediaWithContinueWatching` (FK-/Löschbezüge)
- `PlaylistBackfillMarkerHookTests` (16) — SaveChanges-Marker-Hook; enthält bewusst auch den
  InMemory-Fall (`InMemoryProvider_StillMarks_ThroughTheNonRelationalFallback`)
- `DateTimeKindUtcTests` (7, via `ProgramScheduleTestDb`/`PairingTestDb`) — UTC-`Kind` nach
  Materialisierung; 18 auditierte Nicht-UTC-Opt-out-Spalten bleiben `Unspecified`
- `WatchedStatusServiceTests`, `ProgramRuleServiceTests_Channel` (via `PairingTestDb`),
  `ContinueWatchingPlaylistBindingTests` u. a. — weitere SQLite-Bezüge
- `ItemsControllerTests_Search` (31, via `ItemsControllerTestFactory` auf SQLite) —
  `ApplySearchFilter`/`lower_invariant`-Pfad über alle fünf Medientypen inkl. Escaping

### Konventions-/Lane-Tests

- `FlakyConventionTests` (2, in der blockierenden Lane) — `Flaky ⊆ OsInterface`,
  `E2E ⊆ OsInterface`
- `ProgramScheduleConventionTests`, `PathBaseUrlConventionTests`, `EnumContractTests`,
  `ApiDocumentationContractTests` — projektweite Konventionsabsicherung

## Hilfsmethoden / Testinfrastruktur

### `LegacyBackupArchiveBuilder` (`VideoWebPlayer.Tests/Services/Backups/LegacyBackupArchiveBuilder.cs`)

- `CreateSeededBackupAsync(SqliteConnection, ct)` — aktuelles Schema via `EnsureCreated`,
  Admin-User + `Setup` seeden, `VideoWebPlayerBackupData` mit `TestWebHostEnvironment`,
  `NullLogger` und Factory (UserId gesetzt) zurückgeben
- `RemoveTablesAsync(backup, tableNames, ct)` — Archiv ohne Tabellen neu aufbauen
- `RemoveColumnsAsync(backup|stream, table, columns, ct)` — Archiv ohne Spalten (Index +
  Zeilen) neu aufbauen
- `AppendRowsAsync(backup|stream, table, rows, ct)` — Zeilen an Tabellen-Payload anhängen
  (simuliert heute unmögliche Alt-Daten, z. B. Unique-Verletzungen)
- `ReadTableColumnsAsync(stream, table, ct)` — Spaltenliste aus `index.json` für die
  Vorbedingungs-Prüfung (Archive enthält die Spalte wirklich nicht)
- intern: `RewriteTablePayloadAsync`, `ReadIndexAsync`, `WriteJsonEntryAsync`,
  `CopyEntryAsync`, `EmptyServiceProvider`

### `ProgramScheduleTestDb` (`VideoWebPlayer.Tests/Helpers/ProgramScheduleTestDb.cs`)

`CreateAsync(dbName, ct)`: `SqliteConnection(file:{dbName}?mode=memory&cache=shared)` +
`UseSqlite` + `EnsureCreated` + `Setups`-Seed (`TvSenderEnabled = true`,
`ProgramScheduleUnknownRatingMode = Unrestricted`) + `SeedTrailerClipGroupAsync` (die
Migration-`InsertData` läuft unter `EnsureCreated` nicht). Seed-Helfer: `CreateClipGroupAsync`,
`AddClipToGroupAsync`, `CreateMediaItemAsync`, `CreateMovieAsync`, `CreateRuleAsync`,
`GetChannelAsync`, `AddUserAsync`, `SeedProbeItemAsync`, `SaveDiagAsync`.

### Weitere SQLite-Fixtures

- `PairingTestDb` — `UseSqlite` + `EnsureCreatedAsync`, ServiceCollection-Aufbau
- `PlaylistServiceTestBase` — `UseSqlite(connectionString)` + `EnsureCreated`
- `ItemsControllerTestFactory` — `UseSqlite` + `EnsureCreatedAsync`, Controller-Aufbau
- `ContinueWatchingServiceTestBase`, `NavMenuTestContext` — EF InMemory
- `PlaylistsE2ETestBase`, `MediaBoxContextMenuE2ETestBase`, `TVSenderAdminE2ETestBase`,
  `LocalMediaPlaylistE2ETestBase`, `PairingWebApplicationFactory` — E2E (Kestrel + Playwright,
  `SkipBrowser`-Frühausstieg ohne Browser)
- `Infrastructure/Testing/`: `OsInterfaceAttribute`, `OsInterfaceFactAttribute`,
  `OsInterfaceTheoryAttribute`, `FlakyAttribute`, `TestCategories` (`E2E`, `OsInterface`,
  `Flaky`)
