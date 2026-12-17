# EF Core 11: Verhaltens- und Backup-Verifikation (Schritt 4)

Stand: 2026-12-17, Branch `task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-4-ef-core-backup`, SDK `11.0.101` aus `global.json`, EF Core/SQLite `11.0.1`.

Dieser Beleg dokumentiert die Schritt-4-Prüfung der EF-Core-/SQLite-Datenhaltung, der Backup-Wiederherstellung und des Start-Migrationspfads. Er enthält die Befundmatrix je EF-11-Thema, die neuen SQLite-Nachweise, die Mutationsproben, die Migrationsentscheidung und die lokal nachgestellten CI-Pflichtläufe. Rohlogs und TRX-/Coverage-Dateien sind keine Repository-Artefakte.

## Ergebnisüberblick

- **Produktivcode:** unverändert. Die Verifikation ergab keinen nachgewiesenen EF-11-Verhaltensbruch; deshalb gab es keine verhaltenerhaltende Produktivanpassung.
- **Migration:** keine neue Migration. Es entstand keine modelländernde Maßnahme. Schritt 2 hatte bereits „No pending model changes“ belegt; die alte Snapshot-`ProductVersion` `10.0.12` allein ist kein Grund für eine leere Migration.
- **Neue Tests:** 5 zusätzliche SQLite-/Startpfad-Tests in 3 fokussierten Klassen, alle gefiltert grün.
- **Mutationsproben:** Unique-Index, Fremdschlüssel und Löschverhalten schlugen unter Mutation jeweils wie erwartet fehl und waren nach exakter Revertierung wieder grün. Der gezielte Diff der drei Konfigurationsdateien ist leer.
- **Backup:** Die 54 bereits vorhandenen Alt-Backup-Tests bleiben unverändert; der neue aktuelle Roundtrip ergänzt 2 vollständige Export/Restore-Nachweise gegen echtes SQLite. Beide Tests leeren nach dem Export alle exportierten Modelltabellen roh und prüfen den leeren Zwischenzustand, bevor sie Zeilenanzahlen, Werte und Beziehungen nach dem Restore kausal aus dem Archiv vergleichen.
- **Bestandsdatenbank/Start:** Eine Datenbank auf `20261028185914_AddProgramRuleValidity` wurde über den echten `app.MigrateDatabase()`-Pfad auf `20261108204836_AddSetupTvSenderOnAir` migriert; Alt-Daten blieben erhalten und keine EF-Modellwarnung wurde aufgezeichnet.

## Quellenlage

Gelesene offizielle Microsoft-Learn-Quellen, abgerufen und zur Auswertung temporär unter `artifacts/ef11-docs-schritt4/` gesichert (nicht committet):

| Quelle | Abrufdatum | Verwendung |
|--------|------------|------------|
| [Breaking changes in EF Core 11](https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-11.0/breaking-changes) | 2026-12-17 | verbindliche Bruchmatrix |
| [What's New in EF Core 11](https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-11.0/whatsnew) | 2026-12-17 | neue SQLite-/Migrations-/LINQ-Verhaltensweisen und SQL-Formänderungen |
| [Provider-facing changes in EF Core 11](https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-11.0/provider-facing-changes) | 2026-12-17 | Bewertung von Provider-internen Änderungen, insbesondere Collation-Quoting und no-op-CAST-Entfernung |

Cosmos- und SQL-Server-spezifische Punkte wurden nicht übergangslos übersprungen, sondern einzeln als providerfremd bewertet: Das Projekt verwendet ausschließlich `UseSqlite` (`VideoWebPlayer/Extensions/ServiceCollectionExtensions.cs:162`); `UseCosmos`, `UseSqlServer`, `SqlVector` und SQL-Server-spezifische Index-/Temporal-/Vektorfunktionen kommen nicht vor.

## EF-11-Themenmatrix

| EF-11-Thema | Betroffen? | Projektfundstelle / Prüfung | Maßnahme und Nachweis |
|-------------|-----------:|-----------------------------|------------------------|
| Cosmos: unmapped properties, Sync-I/O, illegale `id`-Zeichen, undefined projections, `__jObject`, leere Owned Collections, Discriminator-Name, Floating-Point-Materialisierung | Nein | Kein Cosmos-Provider im Projekt. | Keine Maßnahme. Providerfremd. |
| SQL Server: `Microsoft.Data.SqlClient` 7.0, Compatibility Level 160, `SqlVector`/Vektorindexe, `DROP_EXISTING`, JSON-/Temporal-/Full-Text-Erweiterungen | Nein | Kein SQL-Server-Provider im Projekt. | Keine Maßnahme. Providerfremd. |
| `MigrationsNotFound`: `Migrate()` wirft bei fehlenden Migrationen jetzt standardmäßig | Nein | `Program.cs:43` ruft `app.MigrateDatabase()`, `WebApplicationExtensions.cs:24` führt `db.Database.Migrate()` aus. Die Assembly enthält 87 Migrationen bis `20261108204836_AddSetupTvSenderOnAir`. | Keine Maßnahme. Der Starttest beweist, dass Migrationen gefunden und angewendet werden; `MigrationsNotFound` tritt nicht auf. |
| Scaffolded migration class names enthalten die Migrations-ID | Nein, aktuell; relevant für künftige Migrationen | Bestehende Migrationen bleiben unverändert. Es wurde keine neue Migration erzeugt. | Keine Maßnahme in diesem Schritt. Bei einer späteren EF-11-Migration sind ID-Klassenname, file-scoped Namespace, `LastMigrationId` und möglicher CA1707-Bedarf gesondert zu prüfen. |
| `EFOptimizeContext` entfernt | Nein | Keine Verwendung von `EFOptimizeContext`, `EFScaffoldModelStage`, `EFPrecompileQueriesStage` oder `PublishAOT` im Repository gefunden. | Keine Maßnahme. |
| EF tools referenzieren `Microsoft.EntityFrameworkCore.Design` nicht mehr transitiv | Nein | `VideoWebPlayer/VideoWebPlayer.csproj:41-51` referenziert `Microsoft.EntityFrameworkCore.Design` und `.Tools` jeweils direkt in `11.0.1`. | Keine Maßnahme; die direkte Design-Referenz ist bereits vorhanden. |
| `Property` konfiguriert primitive Collections nicht mehr | Nein | Die Konfigurationen unter `VideoWebPlayer/Data/Configurations/` verwenden `Property` für skalare Felder (z. B. Längen, Conversions, Required). Keine primitive Collection wird dadurch konfiguriert. | Keine Maßnahme. |
| Split queries werfen bei concurrent modifications | Nein | Kein `AsSplitQuery` im Produktivcode oder in Tests gefunden. | Keine Maßnahme. Die bekannte EF-Warnung zu mehreren Include-Collections betrifft die Standard-Single-Query-Ausführung und ist kein EF-11-Bruch. |
| Dieselbe Owned-Instanz mehreren Navigationen zuweisen wirft | Nein | Kein `OwnsOne`/`OwnsMany` im Projektmodell gefunden. | Keine Maßnahme. |
| `string.Join`/`string.Concat` über Gruppierung erhält SQLite-`group_concat`-Ordering | Nein | `string.Join` kommt in Razor-/Dienstcode zur clientseitigen Textdarstellung vor, nicht als EF-übersetzte String-Aggregation über eine Datenbankgruppierung. Die gefundenen `GroupBy`-Aufrufe dienen entweder bereits materialisierten Daten oder projizieren keine geordnete String-Aggregation. | Keine Maßnahme. Semantik bleibt unverändert; keine SQL-Text-Snapshots nötig. |
| SQLite `TimeOnly.Hour/Minute/Second` werden übersetzt | Nein | `TimeOnly` wird persistiert (z. B. `Setup`-Altersfenster, `ProgramRule.TimeOfDay`), aber die Komponenteneigenschaften werden nicht in EF-übersetzten LINQ-Abfragen verwendet. | Keine Maßnahme. Persistenz wird im neuen Backup-Roundtrip und in den vorhandenen ProgramRule-/Setup-Tests nachgewiesen. |
| SQLite `UInt128`- und `Half`-Unterstützung | Nein | Keine `UInt128`- oder `Half`-Modellfelder. | Keine Maßnahme. |
| SQLitePCLRaw/SQLite-Native-Abhängigkeit | Nein | Direkte native Festlegung `SQLitePCLRaw.lib.e_sqlite3` `3.53.3` in `VideoWebPlayer/VideoWebPlayer.csproj:57` und `VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj:48`; UWP/Xamarin-Träger der bundle-Historie sind irrelevant. | Keine Maßnahme. Builds, Tests und Publish laufen mit dieser Festlegung. |
| Redundante Joins/ORDER-BY-Spalten, kompakteres NULL-Handling, no-op-CAST-Stripping | Kein Verhaltensbruch | SQL-Textgestalt ist kein Projektvertrag. Maßgeblich sind Ergebnisse. `DateTime`-Value-Converter können von entfernten no-op-CASTs betroffen sein, aber die SQLite-Speicher-/Lesesemantik bleibt dieselbe. | Keine Produktivänderung. `DateTimeKindUtcTests`, die SQLite-Testsuite und der neue Backup-Roundtrip sind die semantischen Nachweise. |
| GroupBy-Verbesserungen | Kein Verhaltensbruch | EF-übersetzte GroupBy-Formen wurden kartiert; keine ungetestete, von EF 11 konkret veränderte Datenbankaggregation mit verändertem Ergebnisvertrag gefunden. | Kein zusätzlicher Test erforderlich. Die volle SQLite-Suite bleibt Schutznetz. |
| Provider-facing: Collation-Namen werden in SQL quotiert | Nein | `UseCollation("NOCASE")` auf `Playlist`, `ProgramClipGroup`, `ProgramRule`, `TVChannel`; SQLite akzeptiert quotierte Kollationsnamen. Microsoft beschreibt die Änderung ausdrücklich als provider-facing ohne Endanwender-Bruch. | Keine Maßnahme. `ProgramClipGroupTests.GroupName_IsUnique_NoCase` und die volle SQLite-Suite bleiben Nachweis. |
| `ExcludeForeignKeyFromMigrations` / `IsConstrained(false)` als neue Migrations-/Beziehungsfeatures | Nein | Produktiv werden keine Constraints ausgeschlossen. `IsConstrained(false)` wurde nur temporär als Mutationsprobe verwendet und vollständig revertiert. | Keine Maßnahme. |
| `LastMigrationId` im Snapshot und file-scoped Namespaces bei generierten Migrationen | Nein, aktuell | Keine neue Migration entstanden; der vorhandene Snapshot bleibt unverändert. | Keine Maßnahme. Für künftige Migrationen dokumentiert. |
| `OldMigrationVersionWarning` bei altem Snapshot | Nein | `ApplicationDbContextModelSnapshot.cs:18` enthält `ProductVersion` `10.0.12`. EF 11 würde die Warnung nur in Verbindung mit erkannten pending model changes erwarten. | Keine Migration allein wegen der Versionsmarke. Der Starttest zeichnet auf, dass weder `OldMigrationVersionWarning` noch `PendingModelChangesWarning` ausgelöst werden. |
| `dotnet ef database update --add`, Offline-/Connection-Optionen und weitere CLI-Verbesserungen | Nein | Nicht Teil der Laufzeitdatenhaltung; keine Verwendung im Repository. | Keine Maßnahme. |

## Querschnittsbefunde zu den Projektfundstellen

| Projektfundstelle | Entscheidung | Begründung / Nachweis |
|-------------------|--------------|------------------------|
| `ApplicationDbContext.cs` — SQLite-`DateTime`-Konverter, `lower_invariant`-Registrierung, DbFunction-Modellregistrierung | Bewusst unverändert | Die UTC-Konvention und die Opt-out-Spalten bleiben semantisch erforderlich. EF 11 entfernt nur no-op-CASTs; das ändert keine gespeicherten Werte. `DateTimeKindUtcTests` und die Suchtests decken das Verhalten ab. |
| `AppDbFunctions.LowerInvariant` und `ItemsController.ApplySearchFilter` | Bewusst unverändert | 31 vorhandene `ItemsControllerTests_Search` prüfen Unicode, Groß-/Kleinschreibung und LIKE-Escaping gegen echtes SQLite. Ein Ausfall der benutzerdefinierten Funktion oder der Übersetzung würde dort sichtbar. |
| `ProgramClipGroupService.GetClipCandidatesAsync` (`ProgramClipGroupService.cs:116`, LIKE in Zeile 133) | Produktivcode unverändert, Testlücke geschlossen | Neue `ProgramClipGroupServiceTests_CandidateSearch` prüfen Substring-Filterung und `%`/`_` als Literale auf echtem SQLite. Die klassifizierte Gegenprobe trägt `intro` im Namen des verknüpften `MediaItem` und läge ohne den Unclassified-Filter im Ergebnis. |
| Gefilterte Unique-Indizes in `ContinueWatchingEntryConfiguration`, `ProgramRuleCursorConfiguration`, `WatchedEntryConfiguration` | Bewusst unverändert | EF 11 dokumentiert keine Verhaltensänderung gefilterter SQLite-Indizes. Direkte SQLite-Tests existieren; die Cursor-Probe ist die Unique-Mutationsprobe. |
| XOR-/Check-Constraints und FK-Verhalten, insbesondere `WatchedEntryConfiguration` und `TvSenderUserAccessConfiguration` | Bewusst unverändert | Direkte SQLite-Ablehnungsproben existieren. Die FK-Mutationsprobe beweist, dass der TvSender-Test die Constraint-Absicherung wirklich trifft. |
| Cascade-Delete in `ProgramClipGroupItemConfiguration` | Bewusst unverändert | Die Delete-Mutationsprobe beweist nach der Schärfung auf rohes SQLite-`DELETE` mit aktivierten Fremdschlüsseln und zuvor geleertem ChangeTracker, dass der Kaskadentest die datenbankseitige Konfiguration trifft. |
| `UseCollation("NOCASE")` | Bewusst unverändert | Collation-Quoting ist providerintern und ohne Endanwender-Bruch; SQLite-NOCASE-Verhalten bleibt getestet. |
| `HasDefaultValue`-Konfigurationen | Bewusst unverändert | Keine EF-11-Verhaltensänderung relationaler Defaultwerte. Der Starttest belegt den realen Migrationsdefault `TvSenderOnAir = true`; Alt-Backup-Tests belegen fachliche Defaults. |
| `TimeOnly`/`DateOnly`/`TimeSpan`/Enum-Persistenz | Bewusst unverändert | Der neue vollständige Roundtrip seedet und vergleicht repräsentative Werte dieser Typen. |
| `ApplicationDbContext.PlaylistBackfillMarking.cs` — `Database.IsRelational()` und Roh-SQL | Bewusst unverändert | Providererkennung und bewusstes Roh-SQL sind keine EF-11-Bruchstelle. SQLite-Pfade laufen in der vollen Suite. |
| `VideoWebPlayerBackupData.IsSqliteConnection` und Restore-PRAGMAs | Bewusst unverändert | Microsoft.Data.Sqlite bleibt derselbe Provider. Die 54 Alt-Backup-Tests plus der neue aktuelle Roundtrip belegen Restore-Verhalten gegen echtes SQLite. |
| Migrationen und `migrationBuilder.Sql`/`InsertData` | Bewusst unverändert | Bestehende Migrationen sind historische Schemafakten und werden nicht umgeschrieben. `SetupsSingleRowMigrationTests` und `ProgramRuleCursorNullStrandKeyMigrationTests` nutzen weiterhin `IMigrator` gegen echtes SQLite. |
| EF-InMemory-Testdateien | Bewusst unverändert | InMemory bleibt für nicht constraintrelevante Tests zulässig. Alle constraint-, backup-, migrations- und suchkritischen Nachweise dieses Schritts laufen gegen echtes SQLite. |

### Massen-DML-Fundstellen (`ExecuteDeleteAsync`/`ExecuteUpdateAsync`)

Die vollständige Liste der Massen-DML-Fundstellen aus `inventory/querschnitt.md` wurde in der Umsetzungsprüfung gegen den tatsächlichen Code verifiziert (Aufrufzählung je Datei per Textsuche nach `ExecuteDeleteAsync`/`ExecuteUpdateAsync`; die 21 Aufrufe in `ApplicationDbContext.cs` liegen innerhalb von `DeleteMediaSourceAsync`, Beginn Zeile 293, erste Aufrufe in den Zeilen 323/332/341). Die genannten Testklassen wurden ebenfalls im Bestand verifiziert. EF Core 11 dokumentiert keinen Breaking Change für `ExecuteDeleteAsync`/`ExecuteUpdateAsync`; SQL-Formänderungen sind semantisch neutral. Ergebnis je Fundstelle:

| Fundstelle | Verifizierte Verwendung | Entscheidung | Test-/Begründungsnachweis |
|------------|--------------------------|--------------|----------------------------|
| `VideoWebPlayer/Data/ApplicationDbContext.cs` — `DeleteMediaSourceAsync` | 21 Massen-DML-Aufrufe in der transaktionalen Löschkaskade (verifiziert) | Bewusst unverändert | `ApplicationDbContextTests` läuft gegen echtes SQLite und deckt die transaktionale Löschung ab; kein EF-11-Breaking Change für Massen-DML. |
| `VideoWebPlayer/Services/ProgramScheduleService.cs` | 4 Massen-DML-Aufrufe (verifiziert) | Bewusst unverändert | `ProgramScheduleServiceTests_Purge`, `ProgramScheduleServiceTests_Cleanup`, `ProgramScheduleServiceTests_Reconcile` und die übrigen Sendeplan-Tests decken die Planbereinigung fachlich gegen echtes SQLite ab. |
| `VideoWebPlayer/Services/RefreshTokenService.cs` | 4 Massen-DML-Aufrufe (verifiziert) | Bewusst unverändert | `RefreshTokenServiceTests` sowie die Pairing-/Device-Tests (`PairingServiceTests_*`) laufen gegen reale SQLite-Fixtures. |
| `VideoWebPlayer/Services/MediaDurationProbeService.cs` | 2 Massen-DML-Aufrufe (verifiziert) | Bewusst unverändert | `MediaDurationProbeServiceTests`, `MediaDurationProbeServiceTests_Progress` und `MediaDurationProbeServiceTests_Reset` decken Probe-Ergebnisse und Reset-Verhalten. |
| `VideoWebPlayer/Services/PlaylistEntryReorderService.cs` | 2 Massen-DML-Aufrufe (verifiziert) | Bewusst unverändert | `PlaylistServiceTests_Reorder` sowie die Reorder-E2E-/Controller-Tests decken die SortOrder-Umnummerierung ab. |
| `VideoWebPlayer/Services/DataUpgradeManager.cs` | 1 Massen-DML-Aufruf (verifiziert) | Bewusst unverändert | Daten-Upgrades werden durch Scan-/Classifier-Tests (`LocalMediaSourceClassifierTests*` u. a.) indirekt und durch die volle Suite abgesichert. |
| `VideoWebPlayer/Services/PairingBootstrapService.cs` | 1 Massen-DML-Aufruf (verifiziert) | Bewusst unverändert | `PairingBootstrapServiceTests` läuft gegen das SQLite-Fixture `PairingTestDb`. |
| `VideoWebPlayer/Services/PairingService.cs` | 1 Massen-DML-Aufruf (verifiziert) | Bewusst unverändert | `PairingServiceTests_ActiveCodes`, `PairingServiceTests_CodeCreation`, `PairingServiceTests_Exchange` und Endpoint-Tests decken Bereinigung und Lebenszyklus ab. |
| `VideoWebPlayer/Services/PlaylistBackfillCoordinator.cs` | 1 Massen-DML-Aufruf (verifiziert) | Bewusst unverändert | `PlaylistBackfillCoordinatorTests` und die Worker-Tests sichern die Marker-Verarbeitung. |
| `VideoWebPlayer/Services/PlaylistBackfillService.cs` | 1 Massen-DML-Aufruf (verifiziert) | Bewusst unverändert | `PlaylistBackfillServiceTests` und `PlaylistBackfillServiceTests_Genres` laufen über das SQLite-Playlist-Fixture. |

Da kein EF-11-Breaking Change für Massen-DML existiert und alle zehn Fundstellen durch bestehende, gegen echtes SQLite laufende Tests abgesichert sind, war an keiner dieser Stellen eine Produktivänderung oder ein Zusatztest erforderlich. Der grüne Gesamtnachweis ist die volle Debug-Suite (3036 Tests, 0 Fehler, Pflichtlauf 15).

## Neue SQLite-/Persistenznachweise

### `ProgramClipGroupServiceTests_CandidateSearch`

Datei: `VideoWebPlayer.Tests/ProgramClipGroupServiceTests_CandidateSearch.cs`

| Test | Zweck | Gefilterter Lauf |
|------|-------|------------------|
| `GetClipCandidatesAsync_SearchWithSubstring_ReturnsOnlyMatchingUnclassifiedVideos` (Zeile 18) | Substring-Suche trifft nur passende unklassifizierte Videos; klassifizierte Medien bleiben ausgeschlossen. | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --filter "FullyQualifiedName~ProgramClipGroupServiceTests_CandidateSearch" --no-restore -v minimal`: Exit 0, 2/2 bestanden |
| `GetClipCandidatesAsync_SearchWithLikeWildcards_TreatsThemAsLiterals` (Zeile 42) | `%` und `_` werden über den provider-übersetzten Escape-Pfad als Literale behandelt. | derselbe Lauf |

### `VideoWebPlayerBackupDataTests_CurrentRoundtrip`

Datei: `VideoWebPlayer.Tests/Services/Backups/VideoWebPlayerBackupDataTests_CurrentRoundtrip.cs`

Das Seeding enthält repräsentativ: `Setup` mit nicht trivialen `TimeOnly`-Werten und Enum, `MediaSource`/`MediaCollection`/`MediaItem` mit `TimeSpan` und Beziehungs-IDs, `Movie` mit UTC- und nicht-UTC-`DateTime`, `TVChannel`, `ProgramRule` mit `TimeOnly`/`DateOnly`/`TimeSpan`/Enums, `ProgramRuleCursor`, Clip-Gruppen-Beziehungen sowie `Playlist`/`PlaylistEntry`. Vor jedem `ReadFromAsync` werden sämtliche exportierten Modelltabellen per rohem SQL unter vorübergehend abgeschalteten SQLite-Fremdschlüsseln geleert; der Test prüft für jede Tabelle Zeilenanzahl 0 und aktiviert Fremdschlüssel wieder, bevor der eigentliche Restore erfolgt. Damit können weder ein unveränderter Datenbestand noch der EF-ChangeTracker als unbeabsichtigte Datenquelle dienen.

| Test | Zweck | Gefilterter Lauf |
|------|-------|------------------|
| `WriteToAndReadFromAsync_CurrentArchive_RestoresAllExportedTableRowCounts` (Zeile 31) | `index.json` enthält alle erwarteten Modelltabellen; nach dem nachgewiesen vollständigen Leeren werden alle exportierten Tabellen wiederhergestellt; Zeilenanzahl je Tabelle entspricht wieder dem Export. | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --filter "FullyQualifiedName~VideoWebPlayerBackupDataTests_CurrentRoundtrip" --no-restore -v minimal`: Exit 0, 2/2 bestanden |
| `WriteToAndReadFromAsync_CurrentArchive_PreservesRepresentativeValuesAndRelationships` (Zeile 64) | Repräsentative skalare Werte, `DateTimeKind`-Semantik und Beziehungs-IDs werden nach dem nachgewiesen vollständigen Leeren kausal aus dem Archiv auf echtem SQLite wiederhergestellt. | derselbe Lauf |

Damit ist der aktuelle vollständige Archivpfad ergänzend zu den 54 bestehenden Alt-Backup-Regressionstests abgedeckt. Spezialfälle wie generierte Hintergrundbilder wurden bewusst nicht in diesem Basistest geseedet; sie bleiben den vorhandenen Spezialtests vorbehalten.

### `WebApplicationExtensionsTests_MigrateDatabase`

Datei: `VideoWebPlayer.Tests/Extensions/WebApplicationExtensionsTests_MigrateDatabase.cs`

Ablauf des Tests `MigrateDatabase_PreMigrationDatabase_AppliesPendingMigrationPreservesDataAndLogsNoModelWarning` (Zeile 28):

1. Shared-cache-SQLite (`mode=memory&cache=shared`) mit offener Keeper-Connection erzeugen.
2. Über `IMigrator` nur bis `20261028185914_AddProgramRuleValidity` migrieren.
3. Eine `Setups`-Zeile per schema-kompatiblem Roh-SQL sowie eine markante `TVChannel`/`ProgramRule`-Kette seeden.
4. Ersten Kontext schließen, minimales `WebApplication`-Service-Setup mit `UseSqlite`, `EventManager` und testseitigem Logging-Provider aufbauen.
5. Die echte Produktivmethode `app.MigrateDatabase()` aufrufen.
6. In frischem Kontext prüfen: `20261108204836_AddSetupTvSenderOnAir` ist angewendet, `TvSenderOnAir` hat den Default `true`, Alt-Daten sind unverändert, `PendingModelChangesWarning` und `OldMigrationVersionWarning` wurden nicht aufgezeichnet.

Gefilterter Lauf: `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --filter "FullyQualifiedName~WebApplicationExtensionsTests_MigrateDatabase" --no-restore -v minimal` — Exit 0, 1/1 bestanden.

## Mutationsproben

Alle drei Proben liefen nacheinander, niemals gleichzeitig. Jede Mutation wurde exakt zurückgenommen. Abschließender gezielter Befehl:

`git diff -- VideoWebPlayer/Data/Configurations/ProgramRuleCursorConfiguration.cs VideoWebPlayer/Data/Configurations/TvSenderUserAccessConfiguration.cs VideoWebPlayer/Data/Configurations/ProgramClipGroupItemConfiguration.cs`

Ergebnis: leer.

| Thema | Mutation | Erwarteter Test | Mutiertes Ergebnis | Nach Revert |
|-------|----------|-----------------|--------------------|-------------|
| Eindeutiger Index | `ProgramRuleCursorConfiguration`: gefilterter NULL-StrandKey-Index von `.IsUnique()` auf `.IsUnique(false)` | `ProgramRuleCursorUniquenessTests.ProgramRuleCursors_SecondNullStrandKeyRow_RejectedByUniqueIndex` | Exit 1, 1/1 fehlgeschlagen: `Assert.Throws() Failure: No exception was thrown`, erwartet war `DbUpdateException` | Exit 0, 1/1 bestanden |
| Fremdschlüssel | `TvSenderUserAccessConfiguration`: `.OnDelete(DeleteBehavior.Cascade)` durch `.IsConstrained(false)` ersetzt | `TvSenderUserAccessTests.AccessRow_RequiresExistingUser_FkEnforced` | Exit 1, 1/1 fehlgeschlagen: `Assert.Throws() Failure: No exception was thrown`, erwartet war `DbUpdateException` | Exit 0, 1/1 bestanden |
| Löschverhalten | `ProgramClipGroupItemConfiguration`: `ProgramClipGroup` → `ProgramClipGroupItem` von `DeleteBehavior.Cascade` auf `DeleteBehavior.Restrict` | `ProgramClipGroupTests.DeleteGroup_CascadesMembersAndRuleLinks` | Exit 1, 1/1 fehlgeschlagen: `Microsoft.Data.Sqlite.SqliteException`, SQLite Error 19 `FOREIGN KEY constraint failed` beim rohen Löschen der Gruppe | Exit 0, 1/1 bestanden |

Exakte Befehle je Probe — jeweils zuerst mit angewendeter Mutation (Exit 1, Fehlschlag wie oben) und nach exakter Revertierung derselbe Befehl erneut (Exit 0, grüner Rücklauf) aus dem Repository-Wurzelverzeichnis ausgeführt:

1. Eindeutiger Index:
   `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --filter "FullyQualifiedName~ProgramRuleCursorUniquenessTests.ProgramRuleCursors_SecondNullStrandKeyRow_RejectedByUniqueIndex"` — mutiert Exit 1; nach Revert Exit 0.
2. Fremdschlüssel:
   `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --filter "FullyQualifiedName~TvSenderUserAccessTests.AccessRow_RequiresExistingUser_FkEnforced"` — mutiert Exit 1; nach Revert Exit 0.
3. Löschverhalten:
   `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --filter "FullyQualifiedName~ProgramClipGroupTests.DeleteGroup_CascadesMembersAndRuleLinks"` — mutiert Exit 1; nach Revert Exit 0.

Die Testnamen wurden gegen die Testdateien `VideoWebPlayer.Tests/ProgramRuleCursorUniquenessTests.cs`, `VideoWebPlayer.Tests/TvSenderUserAccessTests.cs` und `VideoWebPlayer.Tests/ProgramClipGroupTests.cs` verifiziert. Der Löschtest wurde zuvor geschärft: `ChangeTracker.Clear()` entfernt sämtliche geseedeten Join-Zeilen aus der EF-Verfolgung, `PRAGMA foreign_keys = ON` aktiviert die SQLite-Prüfung und das Löschen erfolgt als parametrisiertes rohes `DELETE`. EF kann deshalb keine clientseitige Kaskade ausführen; die `Restrict`-Mutation scheitert unmittelbar an der SQLite-Fremdschlüsselprüfung. Die Mutationen belegen damit, dass die drei SQLite-Tests nicht zufällig grün sind, sondern die konkret abgesicherte Unique-, FK- und datenbankseitige Löschverhaltenskonfiguration treffen.

## Nachimplementierung der Code-Review-Befunde

Die fünf Befunde aus `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-4-ef-core-backup/review-code.1.md` wurden ohne Produktivcodeänderung behoben:

1. **Backup-Roundtrip kausal:** Beide Current-Roundtrip-Tests leeren nach `WriteToAsync` sämtliche exportierten Modelltabellen über rohes SQL, verifizieren für jede Tabelle Zeilenanzahl 0 und stellen erst dann aus dem Archiv wieder her. Zeilenanzahlen, repräsentative Werte und Beziehungs-IDs können damit nur aus dem Archiv zurückgekommen sein.
2. **Klassifizierte Gegenprobe:** Das über `MovieMediaItem` klassifizierte Medium im Substring-Test heißt jetzt `klassifizierte intro-Datei.mkv`; ohne den Unclassified-Filter läge es im `intro`-Suchergebnis.
3. **Datenbankseitiges Löschverhalten:** Der Cascade-Zieltest leert vor dem Löschen den ChangeTracker, aktiviert SQLite-Fremdschlüssel und löscht die Gruppe über parametrisiertes rohes SQL. Die erneute Mutationsprobe trifft dadurch nachweislich die datenbankseitige SQLite-Kaskade statt einer clientseitigen EF-Kaskade.
4. **Seed-Kapselung:** `SeedRepresentativeDataAsync` ist eine kurze Orchestrierung; Setup, Medienquelle, Sammlung, Clip-Item, Film, Filmdatei, Sender, Programmregel, Cursor, Clip-Gruppe und Playlist liegen in benannten Hilfsmethoden.
5. **Namespace:** `WebApplicationExtensionsTests_MigrateDatabase` verwendet jetzt `VideoWebPlayer.Tests.Extensions` passend zum Ordner.

Erneute Endstandsnachweise dieser Nachimplementierung:

- Gefilterte fünf neue Tests mit dem Kombinationsfilter über `WebApplicationExtensionsTests_MigrateDatabase`, `ProgramClipGroupServiceTests_CandidateSearch` und `VideoWebPlayerBackupDataTests_CurrentRoundtrip`: Exit 0, **5/5 bestanden**.
- `ProgramClipGroupTests.DeleteGroup_CascadesMembersAndRuleLinks` unmutiert: Exit 0, **1/1 bestanden**.
- Cascade-Mutation `DeleteBehavior.Cascade` → `DeleteBehavior.Restrict` an `ProgramClipGroup` → `ProgramClipGroupItem`: Exit 1, **0 bestanden, 1 fehlgeschlagen**, `SqliteException` SQLite Error 19 `FOREIGN KEY constraint failed` beim rohen Löschen. Nach exakter Revertierung: gezielter Konfigurationsdiff leer, Exit 0, **1/1 bestanden**.
- Volle ungefilterte Debug-Suite `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj`: Exit 0, **3034 bestanden, 2 übersprungen, 0 fehlgeschlagen, 3036 gesamt**, Dauer 8 min.
- `dotnet format VideoPlayer.sln --verify-no-changes --no-restore --severity error`: Exit 0.
- `dotnet run --project tools/MarkdownLinkCheck/MarkdownLinkCheck.csproj --no-restore`: Exit 0, `Markdown link check passed (295 files, 318 local links).`

## Migrationsentscheidung

**Entscheidung: keine neue EF-Migration.**

Begründung:

1. Die EF-11-Verifikation ergab keine echte Verhaltensabweichung und keine modelländernde Produktivanpassung.
2. Schritt 2 hatte den eigenständigen Modellvergleich bereits mit „No pending model changes“ belegt; der Schritt-4-Scope schließt eine Wiederholung dieses Nachweises ausdrücklich aus.
3. `ApplicationDbContextModelSnapshot.cs:18` trägt zwar noch `ProductVersion` `10.0.12`; diese Metainformation allein erzeugt aber keine Schemaänderung und rechtfertigt keine leere Migration.
4. Der neue Starttest beobachtet beim realen `Migrate()`-Pfad weder `PendingModelChangesWarning` noch `OldMigrationVersionWarning`.
5. Neue EF-11-Scaffolding-Aspekte (ID im Klassennamen, file-scoped Namespace, `LastMigrationId`, möglicher CA1707-Umgang) werden erst relevant, wenn fachlich eine neue Migration erzeugt wird.

## Lokale CI-äquivalente Pflichtläufe

Alle folgenden Läufe wurden am 2026-12-17 aus dem Repository-Wurzelverzeichnis mit SDK `11.0.101` ausgeführt. Coverage-/TRX-tragende Läufe verwendeten ausschließlich das lauffrisch isolierte `artifacts/ci-schritt4/`; der Altbestand `VideoWebPlayer.Tests/TestResults` wurde weder gelesen noch verändert. Nach dieser Auswertung werden die temporären Artefakte entfernt und nicht committet.

| # | Lauf | Ergebnis |
|---|------|----------|
| 1 | `dotnet restore VideoPlayer.sln` | Exit 0; alle Projekte auf dem neuesten Stand |
| 2 | `dotnet build VideoPlayer.sln -c Debug` | Exit 0, 0 Fehler |
| 3 | `dotnet build VideoPlayer.sln -c Release` | Exit 0, 0 Fehler, 139 bekannte Warnungen |
| 4 | `dotnet format VideoPlayer.sln --verify-no-changes --no-restore --severity error` | Exit 0, keine Formatabweichung |
| 5 | `dotnet list VideoPlayer.sln package --vulnerable --include-transitive` | Exit 0; für alle sechs Projekte „keine anfälligen Pakete“; keine Treffer für `has the following vulnerable packages` oder `Severity` |
| 6 | statische Analyse exakt mit CI-`WarningsNotAsErrors` (`NU1903;CS8601;CS8602;CS8603;CS8604;CS8618;CS8620;CS8629;CS0436;CS0414;BL0008`) | Exit 0, 0 Fehler. Zur Vermeidung eines nur inkrementellen Scheinbefunds vorher `dotnet clean VideoPlayer.sln -c Debug`; der vollständige Neuaufbau zeigte 139 bekannte Warnungen, alle in den freigegebenen Nicht-Als-Fehler-Kategorien. |
| 7 | `dotnet build VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-restore -c Release -p:NoWarn=NU1903` | Exit 0, 0 Fehler |
| 8 | reguläre Release-Lane `Category!=E2E&Category!=OsInterface` mit Coverage in `artifacts/ci-schritt4/regular` | Exit 0; 2602/2602 bestanden, 0 übersprungen, Dauer 1,32 min |
| 9 | ReportGenerator | bereits global installiert: `dotnet-reportgenerator-globaltool` exakt `5.6.3` (`dotnet tool list -g`) |
| 10 | Coverage-Report nur aus `artifacts/ci-schritt4/regular/**/coverage.cobertura.xml` nach `artifacts/ci-schritt4/coverage-report` | Exit 0. Einbezogene Dateien: `artifacts/ci-schritt4/regular/7602af84-ee3e-4a10-b8ba-54c04f51619d/coverage.cobertura.xml` und `artifacts/ci-schritt4/regular/Martin_DESKTOP-CM8OBSG_2026-12-17_08_52_25/In/DESKTOP-CM8OBSG/coverage.cobertura.xml`; beide stammen aus dem leer begonnenen aktuellen Laufverzeichnis. Der Report wertete `MultiReport (2x Cobertura)` aus. |
| 11 | Line-Coverage-Schwelle mindestens 70 % | bestanden: **94,3 % Line coverage** (`167685` covered, `10014` uncovered, `177699` coverable) |
| 12 | `pwsh VideoWebPlayer.Tests/bin/Release/net11.0/playwright.ps1 install --with-deps chromium` | Exit 0 |
| 13 | OsInterface-Release-Lane `Category=OsInterface` in `artifacts/ci-schritt4/osinterface` | Exit 0; 432 bestanden, 2 übersprungen, 0 fehlgeschlagen, 434 gesamt, Dauer 5,93 min. Nicht fehlerwirksame `TempDirectoryCleanup`-Hinweise auf noch gesperrte temporäre SQLite-Dateien traten im Konsolenlog auf; alle zugehörigen Tests waren bestanden. |
| 14 | Flaky-Retry bei Bedarf | nicht erforderlich, weil die OsInterface-Lane ohne Fehlschlag endete. Rein berichtend: `pwsh scripts/Analyze-FlakyTestResults.ps1 -Path artifacts/ci-schritt4/osinterface` Exit 0; 432 ausgewertete Tests stabil, 0 Quarantäne-Kandidaten, 0 Beobachtungskandidaten, 1 weiterhin flaky-markierter Test ohne Re-Entry-Kandidatur. |
| 15 | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` | Exit 0; **3034 bestanden, 2 übersprungen, 0 fehlgeschlagen, 3036 gesamt**, Dauer 6 min 54 s im ursprünglichen Implementierungslauf. Nach der Review-Nachimplementierung erneut Exit 0 mit denselben Zahlen, Dauer 8 min. Die beiden Skips sind die bekannten plattform-/markierungsbedingten Skips `Run_OnUnix_SetsExecutableBit` und `PairedDevice_ReportsProgressForMovieWithoutCollection_ContinueWatchingListStillLoads`. |
| 16 | `dotnet test tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj` | Exit 0; 6/6 bestanden |
| 17 | `dotnet run --project tools/SecretScan/SecretScan.csproj` | Exit 0; `Secret scan passed.` |
| 18 | `dotnet run --project tools/MarkdownLinkCheck/MarkdownLinkCheck.csproj` | Exit 0; `Markdown link check passed (291 files, 318 local links).` (ursprünglicher Implementierungslauf; nach der Review-Nachimplementierung erneut: 295 Dateien/318 lokale Links) |
| 19 | Windows-Publish `win-x64` mit Version `0.0.0-schritt4-local` | Exit 0; `publish/win-x64` nicht leer (484 Dateien) |
| 20 | Linux-Publish `linux-x64` mit Version `0.0.0-schritt4-local` | Exit 0; `publish/linux-x64` nicht leer (482 Dateien). Ausdrücklich nicht gestartet; keine Linux-Abnahme behauptet. |

## Scope-Einhaltung

- Keine ASP.NET-Core-11-/Identity-/JWT-/`Microsoft.Extensions`-Prüfung: Schritt 5.
- Keine erneute Serilog-Prüfung: bereits Schritt 3.
- Keine Linux-Abnahme: Ein Linux-Publish wird höchstens cross-erzeugt und auf nicht leeres Ausgabeverzeichnis geprüft, nicht gestartet.
- Keine Testabschwächung oder Deaktivierung. Flaky-Ausfälle werden, falls sie auftreten, einzeln wiederholt und berichtet.
- Kein Binärfixture und kein committetes Rohlog/TRX/Coverage-Artefakt.
