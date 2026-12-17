# Code-Review

## Ergebnis

**Status:** Keine Befunde

## Prüfhinweise

Endstandsprüfung nach drei archivierten Runden (`review-code.1.md` bis `.3`). Die beiden Befunde
aus `review-code.3.md` wurden gezielt nachgeprüft und sind geschlossen:

- **Zeilenverweise in `review.md`:** Der Endstandsbericht verwendet jetzt durchgehend stabile
  Datei-, Methoden- und Abschnittsnamen statt fragiler Zeilennummern (z. B. `## Migrationsentscheidung`,
  `## Dokumentationsprüfung`, Methodennamen statt `:42`). Alle referenzierten Abschnitte existieren
  tatsächlich: `## Migrationsentscheidung` in `ef-core-11-verhalten-schritt-4.md:173`,
  `## Dokumentationsprüfung` in `test-results.md:70`, `## Quellenlage`/`## EF-11-Themenmatrix`/
  `## Querschnittsbefunde zu den Projektfundstellen`/`## Mutationsproben`/`## Lokale CI-äquivalente
  Pflichtläufe` im dauerhaften Beleg — selbst per grep verifiziert.
- **Inventory-Zahlen:** Alle beanstandeten Zählungen wurden selbst repoweit nachgezählt und stimmen
  jetzt mit den Dokumenten überein: 43 `IEntityTypeConfiguration`-Dateien unter
  `VideoWebPlayer/Data/Configurations/` (die Anforderungsangabe „43" wird jetzt korrekt als exakt
  bezeichnet); 7 gefilterte Unique-Indizes (`HasFilter`: ContinueWatchingEntry 4, ProgramRuleCursor 1,
  WatchedEntry 2); 18 UTC-Opt-out-Spalten (`HasConversion((ValueConverter?)null)`) in exakt 7
  Konfigurationen mit der dokumentierten Verteilung (Genre 2, MovieCollection 3, Movie 3, TVShow 3,
  TVShowSeason 3, TVShowEpisode 3, RecentEntry 1); `PlaylistServiceTests_*` trifft 21 Dateien mit
  233 `[Fact]`/`[Theory]`-Attributen; 38 `ExecuteDeleteAsync`/`ExecuteUpdateAsync`-Aufrufe in 10
  Produktivdateien; 54 Alt-Backup-Tests ohne die neue Roundtrip-Klasse; 87 Migrationen.

Code-Endstand der vier Quelldateien vollständig gelesen und geprüft:

- `VideoWebPlayerBackupDataTests_CurrentRoundtrip.cs` — beide Roundtrips leeren nach dem Export alle
  exportierten Tabellen und verifizieren Zeilenanzahl 0 vor dem Restore (Zeilen 49-52, 77-79); die
  Seed-Orchestrierung ist in benannte Hilfsmethoden aufgeteilt (Zeilen 137-161); Tabellenquoting ist
  gegen Identifier-Injektion abgesichert; Arrange-Act-Assert klar, je Test ein fachlicher Fall.
- `ProgramClipGroupServiceTests_CandidateSearch.cs` — echtes SQLite via `ProgramScheduleTestDb`,
  Wildcard-Gegenprobe mit Lookalike-Namen (Prozent/Unterstrich als Literale), kein eingefrorener
  Fehler, positive und negative Assertions je Pfad.
- `WebApplicationExtensionsTests_MigrateDatabase.cs` — produktiver Einstiegspunkt
  `app.MigrateDatabase()` (kein künstlicher Ablauf), Keeper-Connection für shared-cache SQLite,
  Vorgängerstand per `IMigrator.MigrateAsync`, Daten- und Warnungsprüfung vollständig, Namespace
  passt zum Ordner `Extensions/`.
- `ProgramClipGroupTests.cs` — die in diesem Schritt geänderte Cascade-Probe leert den ChangeTracker,
  aktiviert `PRAGMA foreign_keys = ON` explizit und löscht über parametrisiertes SQL
  (`FormattableString`, keine Stringverkettung). Keine God-Methoden, kein toter Code, keine
  Duplikate über die vier Dateien hinweg.

Selbst ausgeführte Prüfungen in dieser Runde:

- `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --filter "FullyQualifiedName~WebApplicationExtensionsTests_MigrateDatabase|FullyQualifiedName~ProgramClipGroupServiceTests_CandidateSearch|FullyQualifiedName~VideoWebPlayerBackupDataTests_CurrentRoundtrip|FullyQualifiedName~ProgramClipGroupTests" --no-restore -v minimal` — **Exit 0, 10/10 bestanden** (inkl. Kompilierung beider Projekte, Exit 0).
- Repoweite Zählungen per grep/find für Konfigurationen, gefilterte Indizes, UTC-Opt-outs,
  Massen-DML, Playlist- und Alt-Backup-Tests, Migrationen (siehe oben).
- Verifikation der in `review.md` referenzierten Abschnittsüberschriften per grep.

Hinweise ohne Befundcharakter:

- Die volle ungefilterte Testsuite wurde in dieser Runde nicht erneut ausgeführt (in Runde 3 ohnehin
  nur gefiltert); `test-results.md` wurde als implementierungsseitiger Bericht gelesen, nicht als
  unabhängige Abnahme.
- Der Fremdpfad `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-1-sdk-festlegen/` wurde nicht gelesen oder verändert.
- Der Arbeitsstand ist noch uncommittet (die drei neuen Testdateien sind untracked, die Korrekturen
  liegen als Working-Tree-Änderungen vor); bewertet wurde der aktuelle Endstand inklusive dieser
  Änderungen. Das Committen ist Aufgabe des Implementierers/Anwenders, nicht des Reviews.

## Geprüfte Dateien

Liste aller geprüften Dateien:
- `VideoWebPlayer.Tests/ProgramClipGroupTests.cs`
- `VideoWebPlayer.Tests/ProgramClipGroupServiceTests_CandidateSearch.cs`
- `VideoWebPlayer.Tests/Extensions/WebApplicationExtensionsTests_MigrateDatabase.cs`
- `VideoWebPlayer.Tests/Services/Backups/VideoWebPlayerBackupDataTests_CurrentRoundtrip.cs`
- `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-4-ef-core-backup/inventory.md`
- `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-4-ef-core-backup/inventory/models.md`
- `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-4-ef-core-backup/inventory/querschnitt.md`
- `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-4-ef-core-backup/inventory/tests.md`
- `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-4-ef-core-backup/review.md`
- `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-4-ef-core-backup/review-code.3.md`
- `docs/projects/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak/ef-core-11-verhalten-schritt-4.md`
