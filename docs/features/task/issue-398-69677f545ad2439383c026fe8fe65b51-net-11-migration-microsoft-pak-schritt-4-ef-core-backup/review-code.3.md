# Code-Review

## Ergebnis

**Status:** Befunde vorhanden

## Befunde

### review.md (Plan-Review)

- **Dokumentationsgenauigkeit / Nachverfolgbarkeit — Schwere: niedrig** — Mehrere Zeilenverweise des aktuellen, unnummerierten Endstandsberichts zeigen nach den Nachbesserungen nicht mehr auf die benannten Stellen. Beispiele: `review.md:11` nennt `ProgramClipGroupServiceTests_CandidateSearch.cs:40` für den Wildcard-Test, tatsächlich beginnt er in Zeile 42; `review.md:13` nennt `VideoWebPlayerBackupDataTests_CurrentRoundtrip.cs:127` für `SeedRepresentativeDataAsync`, tatsächlich beginnt die Methode in Zeile 137; `review.md:15` nennt Zeile 60 für den Werte-/Beziehungs-Roundtrip, tatsächlich beginnt er in Zeile 64; `review.md:24` verweist für die Migrationsentscheidung auf `ef-core-11-verhalten-schritt-4.md:154-164`, dort steht jetzt die Nachimplementierung der Code-Review-Befunde, während `## Migrationsentscheidung` erst in Zeile 173 beginnt; `review.md:30` verweist für die Dokumentationsprüfung auf `test-results.md:56-58`, der Abschnitt `## Dokumentationsprüfung` beginnt jetzt in Zeile 70. Die archivierten Erstberichte werden zwar inzwischen korrekt als `review.1.md`/`review-code.1.md` benannt, aber diese positionsgenauen Verweise des Endberichts sind weiterhin semantisch falsch.

  Empfehlung: Die Zeilenverweise in `review.md` gegen den Endstand aktualisieren oder — robuster — auf stabile Abschnitts-/Methodennamen ohne fragile Zeilennummern umstellen.

### inventory.md, inventory/models.md, inventory/querschnitt.md, inventory/tests.md (Bestandsaufnahme)

- **Dokumentationsgenauigkeit — Schwere: niedrig** — Mehrere nachzählbare Bestandszahlen sind objektiv falsch oder untereinander inkonsistent. `inventory.md:11` und `inventory/models.md:88-91` behaupten 42 `IEntityTypeConfiguration`-Klassen und bezeichnen die 43 der Anforderung als falsch; repoweit implementieren aktuell jedoch 43 Konfigurationsdateien `IEntityTypeConfiguration`, und die Tabelle in `models.md` listet selbst 43 Einträge. `inventory.md:11` und `inventory/models.md:139` nennen 6 gefilterte Unique-Indizes; tatsächlich gibt es 7 (`ContinueWatchingEntry` 4, `ProgramRuleCursor` 1, `WatchedEntry` 2). `inventory/querschnitt.md:70` und `inventory/models.md:142` sprechen von 18 UTC-Opt-out-Spalten in 6 Konfigurationen; die 18 Spalten verteilen sich tatsächlich auf 7 Konfigurationen, weil `RecentEntryConfiguration` neben den sechs genannten Bereichen ebenfalls enthalten ist. `inventory/tests.md:113` nennt `PlaylistServiceTests_*` „22 Dateien"; das Glob trifft aktuell 21 Testdateien (die ebenfalls genannten 233 Testattribute stimmen dagegen).

  Empfehlung: Die Zählungen in den Bestandsaufnahme-Dateien gegen den aktuellen Code korrigieren oder abweichende Zählweisen ausdrücklich definieren; insbesondere die falsche Aussage zur Anforderungszahl 43 umkehren.

## Prüfhinweise

- Die vier Punkte aus `review-code.2.md` sind geschlossen:
  - `test-results.md:23` und `test-results.md:35` beschreiben die Cascade-Mutation jetzt als `Microsoft.Data.Sqlite.SqliteException` mit SQLite Error 19/`FOREIGN KEY constraint failed`.
  - Diese Beschreibung wurde nicht nur gelesen, sondern in dieser Review erneut selbst geprüft: Die erste Beziehung `ProgramClipGroup` → `ProgramClipGroupItem` wurde temporär von `DeleteBehavior.Cascade` auf `DeleteBehavior.Restrict` mutiert. Der gefilterte Test schlug mit Exit 1 und exakt `Microsoft.Data.Sqlite.SqliteException : SQLite Error 19: 'FOREIGN KEY constraint failed'` fehl. Danach wurde die Mutation textuell zurückgenommen; der gezielte Git-Diff auf `ProgramClipGroupItemConfiguration.cs` ist leer und derselbe Test lief unmutiert wieder mit Exit 0, 1/1 bestanden.
  - `test-results.md:29` und `ef-core-11-verhalten-schritt-4.md:156` verweisen für die fünf fachlichen Erstbefunde korrekt auf `review-code.1.md`. In den geprüften aktuellen Nachweisdokumenten blieb kein unnummerierter Verweis auf `review-code.md` als angebliche Quelle dieser Erstbefunde.
  - Die Massen-DML-Zahl wurde selbst repoweit nachgezählt: 38 `ExecuteDeleteAsync`/`ExecuteUpdateAsync`-Aufrufe in 10 Produktivdateien (21/4/4/2/2/1/1/1/1/1), außerhalb `bin/`, `obj/` und `Migrations/`. `inventory.md:13` und `inventory/querschnitt.md:11-24` nennen konsistent 38 in 10 Dateien mit denselben Verteilungen.
- Die fünf fachlichen Korrekturen aus `review-code.1.md` sind im Endstand weiterhin wirksam: Beide Backup-Roundtrips leeren nach dem Export alle exportierten Tabellen und prüfen Zeilenanzahl 0 vor dem Restore (`VideoWebPlayerBackupDataTests_CurrentRoundtrip.cs:49-61`, `77-82`); die klassifizierte Gegenprobe trägt `intro` im Namen (`ProgramClipGroupServiceTests_CandidateSearch.cs:30`); der Cascade-Test leert den ChangeTracker und löscht nach `PRAGMA foreign_keys = ON` über parametrisiertes rohes SQL (`ProgramClipGroupTests.cs:54-57`); die Seed-Orchestrierung ist in benannte Hilfsmethoden aufgeteilt (`VideoWebPlayerBackupDataTests_CurrentRoundtrip.cs:137-161`); der Namespace der Starttestklasse passt zum Ordner (`WebApplicationExtensionsTests_MigrateDatabase.cs:15`). Keine dieser Korrekturen zeigte eine neue fachliche Schwäche.
- Selbst ausgeführte Prüfungen in dieser Runde:
  - `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --filter "FullyQualifiedName~WebApplicationExtensionsTests_MigrateDatabase|FullyQualifiedName~ProgramClipGroupServiceTests_CandidateSearch|FullyQualifiedName~VideoWebPlayerBackupDataTests_CurrentRoundtrip" --no-restore -v minimal` — Exit 0, 5/5 bestanden.
  - `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --filter "FullyQualifiedName~ProgramClipGroupTests.DeleteGroup_CascadesMembersAndRuleLinks" --no-restore -v minimal` — vor der Mutation Exit 0, 1/1 bestanden; nach dem Revert erneut Exit 0, 1/1 bestanden.
  - `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --filter "FullyQualifiedName~VideoWebPlayerBackupDataTests" --no-restore -v minimal` — Exit 0, 56/56 bestanden.
  - `dotnet build VideoPlayer.sln -c Debug --no-restore -v minimal` — Exit 0.
  - `dotnet build VideoPlayer.sln -c Release --no-restore -v minimal` — Exit 0, 0 Fehler, 139 bekannte Warnungen.
  - `dotnet format VideoPlayer.sln --verify-no-changes --no-restore --severity error` — Exit 0.
- Der Produktivcode-Diff des Schritts bleibt leer. Der gezielte Diff auf `ProgramRuleCursorConfiguration.cs`, `TvSenderUserAccessConfiguration.cs`, `ProgramClipGroupItemConfiguration.cs`, `VideoWebPlayerBackupData.cs`, `ProgramClipGroupService.cs` und `WebApplicationExtensions.cs` ist leer; es verblieben keine Mutationsreste.
- Die volle ungefilterte Testsuite wurde in dieser Review nicht erneut vollständig ausgeführt. Die vorhandene `test-results.md` wurde ausdrücklich nur als implementierungsseitiger Bericht gelesen und nicht als unabhängige Abnahme übernommen.
- Der fremde untracked Ordner `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-1-sdk-festlegen/` wurde nicht gelesen, verändert oder bewertet.

## Geprüfte Dateien

Liste aller geprüften Dateien:
- `changes.log`
- `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-4-ef-core-backup-tasks.md`
- `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-4-ef-core-backup/inventory.md`
- `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-4-ef-core-backup/inventory/enums.md`
- `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-4-ef-core-backup/inventory/interfaces.md`
- `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-4-ef-core-backup/inventory/logic.md`
- `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-4-ef-core-backup/inventory/models.md`
- `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-4-ef-core-backup/inventory/querschnitt.md`
- `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-4-ef-core-backup/inventory/tests.md`
- `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-4-ef-core-backup/plan-check.md`
- `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-4-ef-core-backup/plan.md`
- `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-4-ef-core-backup/requirement.md`
- `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-4-ef-core-backup/review.md`
- `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-4-ef-core-backup/review.1.md`
- `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-4-ef-core-backup/review-code.1.md`
- `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-4-ef-core-backup/review-code.2.md`
- `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-4-ef-core-backup/review-usability.md`
- `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-4-ef-core-backup/test-results.md`
- `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-4-ef-core-backup/todo.md`
- `docs/projects/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak/ef-core-11-verhalten-schritt-4.md`
- `docs/projects/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak/handover.md`
- `VideoWebPlayer.Tests/Extensions/WebApplicationExtensionsTests_MigrateDatabase.cs`
- `VideoWebPlayer.Tests/ProgramClipGroupServiceTests_CandidateSearch.cs`
- `VideoWebPlayer.Tests/ProgramClipGroupTests.cs`
- `VideoWebPlayer.Tests/Services/Backups/VideoWebPlayerBackupDataTests_CurrentRoundtrip.cs`

Kontextuell zusätzlich gelesen/geprüft, aber nicht als Branch-Änderung reviewt: `VideoWebPlayer/Extensions/WebApplicationExtensions.cs`, `VideoWebPlayer/Services/ProgramClipGroupService.cs`, `VideoWebPlayer/Services/Backups/VideoWebPlayerBackupData.cs`, `VideoWebPlayer/Data/Configurations/ProgramClipGroupItemConfiguration.cs`, `VideoWebPlayer/Data/Configurations/ProgramRuleCursorConfiguration.cs`, `VideoWebPlayer/Data/Configurations/TvSenderUserAccessConfiguration.cs`, `VideoWebPlayer.Tests/Helpers/ProgramScheduleTestDb.cs`, `VideoWebPlayer.Tests/Services/Backups/LegacyBackupArchiveBuilder.cs`, `VideoWebPlayer.Tests/ProgramClipGroupServiceTests.cs` sowie repoweite Zählungen der Konfigurationen, Massen-DML-, Index-, Collation-, Default-, UTC-Opt-out- und Testbestände.
