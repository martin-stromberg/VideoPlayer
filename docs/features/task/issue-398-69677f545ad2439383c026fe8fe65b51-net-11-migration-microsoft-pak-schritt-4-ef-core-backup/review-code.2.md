# Code-Review

## Ergebnis

**Status:** Befunde vorhanden

## Befunde

### test-results.md (Implementierungsbericht)

- **Dokumentationsgenauigkeit — Schwere: niedrig** — Zeile 31 behauptet für die Cascade-Mutationsprobe weiterhin eine `InvalidOperationException`. Der aktuelle geschärfte Test löscht die Clip-Gruppe jedoch direkt per rohem SQLite-`DELETE` (`VideoWebPlayer.Tests/ProgramClipGroupTests.cs:54-57`). Die im Review selbst wiederholte Mutation der ersten Kaskade auf `DeleteBehavior.Restrict` schlug daher mit `Microsoft.Data.Sqlite.SqliteException: SQLite Error 19: 'FOREIGN KEY constraint failed'` fehl, nicht mit einer `InvalidOperationException`. Der dauerhafte Themenbeleg dokumentiert das in `ef-core-11-verhalten-schritt-4.md:147-149` bereits zutreffend; der Implementierungsbericht widerspricht ihm.

  Empfehlung: Die Fehlerart in `test-results.md` auf die tatsächlich beobachtete `SqliteException` mit `FOREIGN KEY constraint failed` korrigieren oder eindeutig kennzeichnen, dass die `InvalidOperationException` nur eine überholte Beobachtung vor der Testschärfung war.

- **Dokumentationsgenauigkeit / Nachverfolgbarkeit — Schwere: niedrig** — Zeile 59 verweist für die „ersten fünf Befunde" auf `review-code.md` (und im selben Halbsatz pauschal auf `review.md`). Die erste Code-Review-Runde mit diesen fünf Befunden liegt nach der Archivierung jedoch in `review-code.1.md`; die erste Plan-Review-Runde liegt entsprechend in `review.1.md`. Die jeweils unnummerierten Dateien sind die späteren Runden und enthalten nicht die ursprünglichen Befundlisten, auf die sich der Satz bezieht.

  Empfehlung: Die Verweise in diesem Satz auf die archivierten Erstberichte `review.1.md` bzw. `review-code.1.md` präzisieren.

### ef-core-11-verhalten-schritt-4.md (Nachimplementierungsnachweise)

- **Dokumentationsgenauigkeit / Nachverfolgbarkeit — Schwere: niedrig** — Zeile 210 verweist für die „ersten fünf Befunde" auf `review-code.md`. Diese fünf Befunde stehen nach der Archivierung in `review-code.1.md`; die unnummerierte `review-code.md` ist die aktuelle Folgeprüfung und enthält nicht die ursprüngliche Befundliste. Damit ist die Quellenangabe für die behauptete Nachimplementierung semantisch falsch.

  Empfehlung: Den Verweis auf `review-code.1.md` ändern.

### inventory/querschnitt.md (Massen-DML-Bestandsaufnahme)

- **Dokumentationsgenauigkeit — Schwere: niedrig** — Zeile 11 nennt „40 Aufrufe in 10 Dateien". Die unmittelbar folgende Tabelle enthält jedoch die Aufrufzahlen 21, 4, 4, 2, 2 und fünfmal 1; das ergibt 38. Eine eigene repoweite Nachzählung der produktiven `ExecuteDeleteAsync`-/`ExecuteUpdateAsync`-Aufrufe außerhalb `bin/`, `obj/` und `Migrations/` bestätigte ebenfalls 38 Aufrufe in denselben zehn Dateien. Die Zahl 40 ist damit objektiv falsch.

  Empfehlung: Die Gesamtzahl auf 38 korrigieren oder die abweichende Zählweise explizit definieren.

## Prüfhinweise

- Alle fünf Befunde aus `review-code.1.md` wurden im aktuellen Code selbst nachgeprüft und sind behoben:
  - Der Backup-Roundtrip leert nach dem Export alle Modelltabellen per rohem SQL mit abgeschalteten SQLite-Fremdschlüsseln und prüft vor dem Restore null Zeilen (`VideoWebPlayerBackupDataTests_CurrentRoundtrip.cs:49-61`). Eine zuvor im Review durchgeführte No-op-Mutation des Restore-Pfads ließ den Test erwartungsgemäß fehlschlagen; die Mutation ist revertiert.
  - Die klassifizierte Gegenprobe trägt jetzt den Suchtext im Dateinamen (`ProgramClipGroupServiceTests_CandidateSearch.cs:30`). Eine zuvor im Review durchgeführte Entfernung des Unclassified-Filters ließ den Test erwartungsgemäß fehlschlagen; die Mutation ist revertiert.
  - Der Cascade-Test nutzt `ChangeTracker.Clear()`, aktiviert SQLite-Fremdschlüssel und löscht parametrisiert per rohem SQL (`ProgramClipGroupTests.cs:54-57`). Die Restrict-Mutation wurde in dieser Review-Runde selbst wiederholt: mutiert Exit 1 mit `SqliteException`/`FOREIGN KEY constraint failed`, nach exaktem Revert Exit 0, 1/1 bestanden, Diff leer.
  - Die frühere sehr lange Seed-Methode ist in benannte Hilfsmethoden aufgeteilt; `SeedRepresentativeDataAsync` ist nur noch eine kurze Orchestrierung (`VideoWebPlayerBackupDataTests_CurrentRoundtrip.cs:84-98`).
  - Der Namespace der Migrations-Testklasse ist `VideoWebPlayer.Tests.Extensions` und passt zum Ordner (`WebApplicationExtensionsTests_MigrateDatabase.cs:15`).
- Selbst ausgeführte Prüfungen in dieser Review-Runde:
  - `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --filter "FullyQualifiedName~WebApplicationExtensionsTests_MigrateDatabase|FullyQualifiedName~ProgramClipGroupServiceTests_CandidateSearch|FullyQualifiedName~VideoWebPlayerBackupDataTests_CurrentRoundtrip" --no-restore -v minimal` — Exit 0, 5/5 bestanden.
  - `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --filter "FullyQualifiedName~VideoWebPlayerBackupDataTests" --no-restore -v minimal` — Exit 0, 56/56 bestanden. Das bestätigt auch die dokumentierte Zahl von 54 Alt-Backup-Tests plus zwei neuen Roundtrip-Tests.
  - `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --filter "FullyQualifiedName~ProgramClipGroupTests.DeleteGroup_CascadesMembersAndRuleLinks" --no-restore -v minimal` nach Revert der Probe — Exit 0, 1/1 bestanden.
  - `dotnet build VideoPlayer.sln -c Debug --no-restore -v minimal` — Exit 0, 0 Fehler, 139 Warnungen.
  - `dotnet build VideoPlayer.sln -c Release --no-restore -v minimal` — Exit 0, 0 Fehler, 139 Warnungen.
  - `dotnet format VideoPlayer.sln --verify-no-changes --no-restore --severity error` — Exit 0.
- Frühere eigene Sensitivitätsproben dieser Review wurden berücksichtigt: Die Backup-No-op-Probe, die Entfernung des Kandidatenfilters und die Mutation der Snapshot-`ProductVersion` führten jeweils zu erwarteten Testfehlschlägen; insbesondere wurde bei der Snapshot-Mutation `OldMigrationVersionWarning` im Test-Logger erfasst. Abschließend waren die Produktiv-/Konfigurationsdiffs leer.
- `git diff` auf `VideoWebPlayer/Services/Backups/VideoWebPlayerBackupData.cs`, `VideoWebPlayer/Services/ProgramClipGroupService.cs`, `VideoWebPlayer/Data/Migrations/ApplicationDbContextModelSnapshot.cs`, `ProgramClipGroupItemConfiguration.cs`, `ProgramRuleCursorConfiguration.cs` und `TvSenderUserAccessConfiguration.cs` ist leer. Es verblieben keine Mutationsreste.
- Der Produktivcode-Diff des Schritts bleibt leer; fachlich handelt es sich um Test- und Dokumentationsänderungen. Die drei neuen Testklassen verwenden echtes SQLite, besitzen eindeutige Shared-Cache-Namen und keine Port-, Browser- oder Zeitabhängigkeit. Die wesentlichen Ressourcen werden per `await using`/`using` bzw. `DisposeAsync` entsorgt.
- Die volle ungefilterte Testsuite wurde in dieser Code-Review nicht erneut vollständig ausgeführt; die implementierungsseitig berichteten 3034/3036 wurden nicht als eigener Nachweis übernommen. Die oben genannten gezielten Läufe und Builds wurden dagegen selbst ausgeführt.
- Der fremde untracked Ordner `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-1-sdk-festlegen/` wurde nicht gelesen, verändert oder in die Bewertung einbezogen.

## Geprüfte Dateien

Liste aller geprüften Dateien:
- `changes.log`
- `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-4-ef-core-backup-tasks.md`
- `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-4-ef-core-backup/inventory.md`
- `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-4-ef-core-backup/inventory/querschnitt.md`
- `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-4-ef-core-backup/plan.md`
- `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-4-ef-core-backup/plan-check.md`
- `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-4-ef-core-backup/requirement.md`
- `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-4-ef-core-backup/review.md`
- `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-4-ef-core-backup/review-code.1.md`
- `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-4-ef-core-backup/review-usability.md`
- `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-4-ef-core-backup/test-results.md`
- `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-4-ef-core-backup/todo.md`
- `docs/projects/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak/ef-core-11-verhalten-schritt-4.md`
- `docs/projects/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak/handover.md`
- `VideoWebPlayer.Tests/Extensions/WebApplicationExtensionsTests_MigrateDatabase.cs`
- `VideoWebPlayer.Tests/ProgramClipGroupServiceTests_CandidateSearch.cs`
- `VideoWebPlayer.Tests/ProgramClipGroupTests.cs`
- `VideoWebPlayer.Tests/Services/Backups/VideoWebPlayerBackupDataTests_CurrentRoundtrip.cs`

Kontextuell zusätzlich gelesen/geprüft, aber nicht als Branch-Änderung reviewt: `VideoWebPlayer/Extensions/WebApplicationExtensions.cs`, `VideoWebPlayer/Services/ProgramClipGroupService.cs`, `VideoWebPlayer/Services/Backups/VideoWebPlayerBackupData.cs`, `VideoWebPlayer/Data/Configurations/ProgramClipGroupItemConfiguration.cs`, `VideoWebPlayer/Data/Configurations/ProgramRuleCursorConfiguration.cs`, `VideoWebPlayer/Data/Configurations/TvSenderUserAccessConfiguration.cs`, `VideoWebPlayer/Data/Migrations/ApplicationDbContextModelSnapshot.cs`, `VideoWebPlayer.Tests/Helpers/ProgramScheduleTestDb.cs`, `VideoWebPlayer.Tests/Services/Backups/LegacyBackupArchiveBuilder.cs` sowie repoweite Zählungen der Massen-DML-, Default-, Collation- und InMemory-Fundstellen.
