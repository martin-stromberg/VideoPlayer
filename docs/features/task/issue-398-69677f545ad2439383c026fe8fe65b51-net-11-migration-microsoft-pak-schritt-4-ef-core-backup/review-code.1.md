# Code-Review

## Ergebnis

**Status:** Befunde vorhanden

## Befunde

### VideoWebPlayerBackupDataTests_CurrentRoundtrip.cs (VideoWebPlayerBackupDataTests_CurrentRoundtrip)

- **Testqualität — Schwere: hoch** — Beide Roundtrip-Tests schreiben das Archiv aus dem unveränderten Datenbankbestand und stellen es anschließend in denselben unveränderten Bestand zurück (Zeilen 49–56 und 69–72). Der Endzustand entspricht damit bereits vor `ReadFromAsync` dem Backup. Eine Implementierung, die den Restore frühzeitig als No-op beendet, würde beide Tests bestehen; die Tests belegen deshalb nicht kausal, dass Zeilen, Werte und Beziehungen tatsächlich aus dem Archiv wiederhergestellt werden.

  Empfehlung: Nach `WriteToAsync` und vor `ReadFromAsync` den Datenbestand nachweisbar divergieren lassen (repräsentative Zeilen verändern/löschen oder in eine frische SQLite-Datenbank mit identischem Schema wiederherstellen) und erst danach Zeilenanzahlen, Werte und Beziehungen vergleichen.

- **God-Methode / fehlende Kapselung — Schwere: niedrig** — `SeedRepresentativeDataAsync` (Zeilen 127–277, etwa 150 Zeilen) seedet nacheinander Setup, Medienquelle/-sammlung/-elemente, Film, Sender, Programmregel, Cursor, Clip-Gruppen und Playlist. Das sind mehrere konzeptuell getrennte Arrange-Blöcke in einer sehr langen Methode.

  Empfehlung: Die einzelnen Seed-Bereiche in kleine benannte Hilfsmethoden auslagern und `SeedRepresentativeDataAsync` nur noch als kurze Orchestrierung behalten.

### ProgramClipGroupServiceTests_CandidateSearch.cs (ProgramClipGroupServiceTests_CandidateSearch)

- **Testqualität — Schwere: mittel** — In `GetClipCandidatesAsync_SearchWithSubstring_ReturnsOnlyMatchingUnclassifiedVideos` soll die klassifizierte Gegenprobe den Ausschluss verknüpfter Medien beweisen (Zeilen 25–35). `CreateMovieAsync` legt das verknüpfte `MediaItem` jedoch über `CreateMediaItemAsync` mit zufälligem Namen `file-{Guid}.mkv` an (`ProgramScheduleTestDb.cs`, Zeilen 170–178 und 235–237); der Dateiname enthält daher nicht den Suchtext `intro`. Die Assertion `DoesNotContain(... classifiedItemId ...)` ist folglich von vornherein erfüllt und würde auch dann grün bleiben, wenn der Klassifizierungsfilter in `GetClipCandidatesAsync` vollständig entfiele.

  Empfehlung: Das verknüpfte `MediaItem` explizit mit einem `intro`-haltigen Dateinamen seeden oder nach dem Anlegen umbenennen, sodass es ohne den Unclassified-Filter zwingend im Suchergebnis läge.

### ef-core-11-verhalten-schritt-4.md (Mutationsproben)

- **Testqualität / Dokumentationsaussage — Schwere: mittel** — Die Dokumentation stellt die `DeleteBehavior.Restrict`-Mutation als Nachweis dar, dass der SQLite-Löschverhaltenstest die abgesicherte Löschverhaltenskonfiguration trifft (Zeilen 139–152). In `ProgramClipGroupTests.DeleteGroup_CascadesMembersAndRuleLinks` werden die abhängigen Join-Zeilen jedoch über denselben `DbContext` geseedet und bleiben getrackt (`ProgramClipGroupTests.cs`, Zeilen 44–58). EF Core kann sie deshalb clientseitig kaskadieren; der dokumentierte `InvalidOperationException`-Fehlschlag unter `Restrict` entsteht ebenfalls bereits aus dem EF-Löschverhalten im Change Tracker, ohne dass SQLite eine `ON DELETE CASCADE`-Constraint ausführen muss. Die Probe beweist daher nicht isoliert, dass der Test sensitiv auf datenbankseitiges Kaskadierungsverhalten ist.

  Empfehlung: Den Test bzw. die Probe so schärfen, dass die abhängigen Zeilen beim Löschen nicht getrackt sind (z. B. `ChangeTracker.Clear()`/frischer Kontext oder Löschen über rohes SQL), und die Dokumentation erst dann als datenbankseitigen SQLite-Löschverhaltensnachweis formulieren. Alternativ die dokumentierte Aussage ausdrücklich auf EF-Verhaltenskonfiguration statt SQLite-Datenbankkaskade begrenzen.

### WebApplicationExtensionsTests_MigrateDatabase.cs (WebApplicationExtensionsTests_MigrateDatabase)

- **Namenskonvention / Einheitlichkeit — Schwere: niedrig** — Die Datei liegt unter `VideoWebPlayer.Tests/Extensions`, deklariert aber in Zeile 15 den Namespace `VideoWebPlayer.Tests`. Die vorhandene Schwesterdatei `LocalConfigurationTests.cs` im selben Ordner verwendet `VideoWebPlayer.Tests.Extensions`, ebenso wie die übrigen thematischen Testunterverzeichnisse ihre Ordnerstruktur im Namespace abbilden.

  Empfehlung: Den Namespace auf `VideoWebPlayer.Tests.Extensions` angleichen.

## Prüfhinweise

- Gegenprobe ausgeführt: `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --filter "FullyQualifiedName~WebApplicationExtensionsTests_MigrateDatabase|FullyQualifiedName~ProgramClipGroupServiceTests_CandidateSearch|FullyQualifiedName~VideoWebPlayerBackupDataTests_CurrentRoundtrip" --no-restore -v minimal` — Exit 0, 5/5 bestanden. Der grüne Lauf ändert nichts an den oben beschriebenen Aussage-Lücken der Tests.
- Produktivcode-Diff gegen Basisbranch und Arbeitsverzeichnis: leer. Bestehende Produktiv- und Testdateien wurden im Diff nicht abgeschwächt.
- Gezielter Mutationsrest-Check: `git diff -- VideoWebPlayer/Data/Configurations/ProgramRuleCursorConfiguration.cs VideoWebPlayer/Data/Configurations/TvSenderUserAccessConfiguration.cs VideoWebPlayer/Data/Configurations/ProgramClipGroupItemConfiguration.cs` ist leer; die drei Dateien enthalten weiterhin `.IsUnique()`, `.OnDelete(DeleteBehavior.Cascade)` bzw. die beiden Cascade-Beziehungen.
- Die neuen Tests verwenden reale SQLite-Verbindungen (`mode=memory&cache=shared`). Keine zeit-, port- oder browserabhängige Flaky-Annahme gefunden. Die Shared-Cache-Namen sind je Testfall eindeutig.
- Keine unmittelbare nicht entsorgte Ressource in den drei neuen Testklassen gefunden: Keeper-Connections, Kontexte, Streams, ZIP-Archive und die `WebApplication` werden geschlossen bzw. disposed. `ProgramScheduleTestDb` entsorgt weiterhin nur die Connection und nicht den Kontext; das ist bestehende Fixture-Struktur und wurde hier nicht als neuer Befund gewertet.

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
- `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-4-ef-core-backup/todo.md`
- `docs/projects/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak/ef-core-11-verhalten-schritt-4.md`
- `docs/projects/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak/handover.md`
- `VideoWebPlayer.Tests/Extensions/WebApplicationExtensionsTests_MigrateDatabase.cs`
- `VideoWebPlayer.Tests/ProgramClipGroupServiceTests_CandidateSearch.cs`
- `VideoWebPlayer.Tests/Services/Backups/VideoWebPlayerBackupDataTests_CurrentRoundtrip.cs`

Kontextuell zusätzlich gelesen, aber nicht als Branch-Änderung reviewt: `VideoWebPlayer/Services/ProgramClipGroupService.cs`, `VideoWebPlayer/Extensions/WebApplicationExtensions.cs`, `VideoWebPlayer/Services/Backups/VideoWebPlayerBackupData.cs`, `VideoWebPlayer.Tests/Helpers/ProgramScheduleTestDb.cs`, `VideoWebPlayer.Tests/Services/Backups/LegacyBackupArchiveBuilder.cs`, `VideoWebPlayer.Tests/ProgramClipGroupTests.cs`, `VideoWebPlayer.Tests/ProgramRuleCursorUniquenessTests.cs`, `VideoWebPlayer.Tests/TvSenderUserAccessTests.cs` sowie die drei genannten Konfigurationsdateien.
