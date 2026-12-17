# Umsetzungsplan: Datenbankverhalten und Backup-Wiederherstellung unter EF Core 11 verifizieren (Schritt 4)

## Übersicht

Schritt 4 verifiziert die bestehende EF-Core-/SQLite-Datenhaltung nach der Umstellung auf `net11.0` und `Microsoft.EntityFrameworkCore.Sqlite`/`Design` `11.0.1`. Die EF-Core-11-Quellen werden thematisch ausgewertet, fehlende SQLite-Nachweise werden durch wenige gezielte Tests ergänzt, die vorhandenen Constraint-Tests werden durch vollständig revertierte Mutationsproben belegt, und Alt-Backup-Wiederherstellung sowie Start einer Datenbank mit ausstehender Migration werden gegen echtes SQLite nachgewiesen. Eine Produktivänderung erfolgt nur dann, wenn die Verifikation eine tatsächliche EF-11-Verhaltensabweichung zeigt; sie muss verhaltenerhaltend sein.

## Scope-Klärung

Verbindliche fachliche Abgrenzung vor der Umsetzung — übernommen und mit den Orchestrator-Festlegungen konkretisiert aus dem Abschnitt `Fachlicher Scope` der `requirement.md`:

| Feld | Festlegung |
|------|------------|
| Verarbeitungseinheit | Die EF-Core-/SQLite-basierte Datenhaltung einer bestehenden Installation: `ApplicationDbContext`-Schema inklusive Indizes, Fremdschlüsseln, Löschverhalten, Standardwerten und `lower_invariant`; der Startpfad `Program.cs` → `app.MigrateDatabase()` → `db.Database.Migrate()`; Datensicherungs-Archive im Format vor der Migration und aktuelle Archive desselben Formats. |
| Auslösende Ereignisse | Entwicklungsseitig: lokale Verifikations-, Test- und CI-äquivalente Läufe auf dem Schritt-Branch. Laufzeitseitig geprüft: Anwendungsstart mit ausstehenden EF-Migrationen und Wiederherstellung eines Backup-Archivs über `VideoWebPlayerBackupData.ReadFromAsync`. Die PR-CI wird durch diesen Branch nicht ausgelöst; ihre Pflichtbestandteile werden lokal nachgestellt. |
| Erwartete Wirkung | Je EF-11-Thema liegt im dauerhaften Projektartefakt `docs/projects/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak/ef-core-11-verhalten-schritt-4.md` ein Befund mit „betroffen ja/nein“, Quelle, Projektfundstelle, Maßnahme und Nachweis vor. Debug-/Release-Builds, volle Debug-Suite und die lokal nachgestellten CI-Pflichtläufe sind fehlerfrei. Backup-, Constraint-, Mutations- und Startnachweise sind dokumentiert. |
| Umgang mit fehlenden Objekten | Modelländernde Anpassung: nur bei tatsächlich nachgewiesenem Bedarf per EF-CLI erzeugen, Backup-Optionaleinträge und Alt-Backup-Regressionstest ergänzen. Ohne Modelländerung keine Migration; die Nichtentstehung wird begründet. Alt-Backup-Artefakt: archivseitig mit dem vorhandenen `LegacyBackupArchiveBuilder` erzeugen; kein Binärfixture committen. Bestandsdatenbank: im Test als echte SQLite-Datenbank auf einem älteren Migrationsstand erzeugen und anschließend über den tatsächlichen Start-Migrationspfad aktualisieren. Fehlende UI-/Benutzerflüsse: keine, da kein Benutzerfluss geändert wird. |

### Scope-Ausschlüsse

| # | Einschränkung / Ausschluss | Begründung | Status |
|---|----------------------------|------------|--------|
| 1 | Kein eigenständiger Modellvergleich gegen die letzte Migration. | Schritt 2 hat `dotnet ef migrations has-pending-model-changes` bereits mit „No pending model changes“ nachgewiesen; Schritt 4 erzeugt eine Migration nur als Folge einer verhaltenerhaltenden Anpassung. | bestätigt (2026-12-17, durch die wörtliche Schritt-Anforderung) |
| 2 | Verhaltensänderungen außerhalb der Datenhaltung (Anmeldung, Berechtigungen, Oberfläche, ASP.NET Core 11, Identity, JWT, `Microsoft.Extensions`) werden nicht geprüft. | Sie gehören zu Schritt 5. | bestätigt (2026-12-17, durch die wörtliche Schritt-Anforderung) |
| 3 | Logging-Verhalten (`Serilog`) wird nicht erneut geprüft. | Es wurde in Schritt 3 unabhängig abgenommen. | bestätigt (2026-12-17, durch die wörtliche Schritt-Anforderung) |
| 4 | Keine CI-Läufe auf Linux-Runnern als Teil dieser Abnahme. | Diese folgen erst mit dem PR des fertigen Projekt-Branches nach `staging`; lokal wird kein Linux-Verhalten behauptet. | bestätigt (2026-12-17, durch die wörtliche Schritt-Anforderung) |
| 5 | Keine fachlichen Verhaltensänderungen. | Der Schritt ist eine Verifikation; etwaige Anpassungen sind ausschließlich verhaltenerhaltend. | bestätigt (2026-12-17, durch die wörtliche Schritt-Anforderung) |
| 6 | Keine Deaktivierung oder Abschwächung von Tests, insbesondere nicht der drei bekannt instabilen Tests. | Flaky-Verhalten wird einzeln wiederholt und ehrlich berichtet; die Absicherung bleibt unverändert. | bestätigt (2026-12-17, durch die wörtliche Schritt-Anforderung) |
| 7 | Keine Linux-Abnahme. | Lokal ist Linux nicht verfügbar; ein Linux-Publish wird nur erzeugt und auf Vorhandensein geprüft, nicht gestartet. | bestätigt (2026-12-17, durch die wörtliche Schritt-Anforderung) |

## Designentscheidungen

| Komponente / Bereich | Gewählter Ansatz | Begründung |
|----------------------|------------------|------------|
| Ablage der Themen-Dokumentation | Dauerhaft als `docs/projects/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak/ef-core-11-verhalten-schritt-4.md` | Vom Orchestrator verbindlich festgelegt und analog zum dauerhaften Schritt-3-Beleg `serilog-paketmatrix-schritt-3.md`; das Feature-Verzeichnis wird am Lebensende entfernt. |
| Alt-Backup-Nachweis | Vorhandenes `LegacyBackupArchiveBuilder`-Muster plus ein neuer vollständiger aktueller Roundtrip-Test gegen echtes SQLite | Die archivseitige Simulation ist der zulässige Nachweisweg und erzeugt kein Binärfixture. Ein kumulativer „alles-optionale-fehlt“-Test wird nicht als Hauptnachweis gewählt, weil er ein künstliches Archiv ohne repräsentative Nutzdaten erzeugen würde; die 54 vorhandenen Alt-Backup-Tests decken die konkreten historischen Auslassungen bereits ab. Der neue Roundtrip prüft Export und Restore desselben vollständigen Archivformats mit repräsentativen Daten. |
| Startnachweis | Automatisierter Test, der die tatsächliche öffentliche Schicht `WebApplicationExtensions.MigrateDatabase()` auf einem minimalen `WebApplication`-Service-Setup aufruft | `MigrateDatabase()` macht selbst nur Scope-Auflösung und `db.Database.Migrate()`; der Test trifft dadurch denselben Produktivcode wie `Program.cs`, ohne die Anwendung starten oder Produktivcode ändern zu müssen. Eine manuelle UI-Abnahme ist nicht nötig, weil kein Benutzerfluss geändert wird. |
| SQLite-Art der Startprüfdatenbank | In-memory SQLite mit `mode=memory&cache=shared` und offener Keeper-Connection | Das ist echtes SQLite, aber deterministisch und keine SQLite-Dateibank im Sinne der OS-Schnittstellen-Konvention. Die erste Kontextverbindung wird geschlossen; die Keeper-Connection hält die bestehende Datenbank am Leben, während der Startpfad eine neue Verbindung öffnet. |
| Beobachtung der EF-Modellprüfung | Testseitiger Logging-Provider im Service-Setup des Tests, keine Produktivinfrastruktur | Der Test kann so feststellen, dass weder `PendingModelChangesWarning` noch `OldMigrationVersionWarning` ausgelöst werden, ohne das produktive Warnverhalten zu ändern. Ein auftretendes Warning ist ein Untersuchungsbefund und wird nicht unterdrückt. |
| Abfrageübersetzung | Ergebnis- und Verhaltensnachweise gegen echtes SQLite statt fragiler SQL-Text-Snapshots | EF Core 11 ändert bewusst SQL-Formen (z. B. `NULLIF`, weniger no-op-`CAST`s, weniger redundante Joins/ORDER-BY-Spalten). Maßgeblich ist semantische Gleichheit; konkrete SQL-Textgestalt ist kein stabiler Vertrag. `SqlCommandRecorder` bleibt nur Diagnosehilfe bei einem Fehler, nicht geplanter Assertionsschwerpunkt. |
| Mutationsproben | Genau eine repräsentative, direkt abgesicherte Probe je Thema eindeutiger Index, Fremdschlüssel und Löschverhalten | Vom Orchestrator so festgelegt. Die Proben treffen vorhandene SQLite-Tests, werden einzeln ausgeführt, dokumentiert und vollständig revertiert. |
| Migration | Keine Migration vorschnell; Entscheidungspunkt nach der Verhaltensanalyse | Eine Migration entsteht nur bei modelländernder verhaltenerhaltender Anpassung. Die alte Snapshot-`ProductVersion` `10.0.12` allein ist kein Grund für eine leere Migration, weil Schritt 2 keine ausstehenden Modelländerungen nachgewiesen hat und die Anforderung einen eigenständigen Modellvergleich ausschließt. |
| Testklassenstruktur | Neue Tests in themenfokussierten Klassen nach `{TestedClass}Tests_{Topic}` | `ProgramClipGroupServiceTests` enthält bereits mehrere Themen; neue Suchtests werden nicht dort hinein erweitert, sondern in einer fokussierten Klasse angelegt. |

## Programmabläufe

### EF-Core-11-Themenprüfung und Querschnittsentscheidung

1. Die Implementierung sichtet erneut die offiziellen EF-Core-11-Quellen zum Stand der Umsetzung: „Breaking changes in EF Core 11“, „What's New in EF Core 11“ und „Provider-facing changes in EF Core 11“ auf Microsoft Learn.
2. Cosmos- und SQL-Server-spezifische Punkte werden als nicht projekt-relevant abgehakt; SQLite-/Relational-relevante Punkte werden einzeln den Projektfundstellen aus `inventory/querschnitt.md` zugeordnet.
3. Für jedes Pflichtthema wird festgehalten: betroffen ja/nein, konkrete Projektfundstelle, vorhandener oder neuer Nachweis, Maßnahme oder begründete Nichtmaßnahme.
4. Ergänzend werden die allgemein relevanten EF-11-Punkte `MigrationsNotFound`, `OldMigrationVersionWarning`/Snapshot-`ProductVersion`, Migrationsscaffolding, `Property` vs. primitive Collections, Split-Query-Concurrency, gemeinsame Owned-Instanzen, `EFOptimizeContext`, EF-Tools-/Design-Referenz und Microsoft.Data.Sqlite/SQLitePCLRaw bewertet.
5. Ergibt die Prüfung eine echte Verhaltensabweichung, wird nur die betroffene Stelle verhaltenerhaltend angepasst und ein vorher fehlschlagender Test ergänzt oder geschärft. Ergibt sie keine Abweichung, bleibt Produktivcode unverändert.

Beteiligte Klassen/Komponenten: `ApplicationDbContext`, `AppDbFunctions`, `ItemsController`, `ProgramClipGroupService`, Konfigurationen unter `VideoWebPlayer/Data/Configurations/`, `VideoWebPlayerBackupData`, Migrationsbestand unter `VideoWebPlayer/Migrations/`.

### Fehlende Abfrageübersetzungs-Nachweise ergänzen

1. `ItemsController.ApplySearchFilter` bleibt unverändert; die vorhandenen 31 Tests in `ItemsControllerTests_Search` sind der Nachweis für `lower_invariant` inklusive Unicode und LIKE-Escaping.
2. Für den zweiten provider-übersetzten LIKE-Pfad in `ProgramClipGroupService.GetClipCandidatesAsync` wird eine neue, fokussierte SQLite-Testklasse angelegt.
3. Ein Test prüft die Ergebnisfilterung mit Suchtext; ein zweiter prüft, dass mindestens `%` und `_` als Literal behandelt werden. Der Test nutzt `ProgramScheduleTestDb` bzw. dessen Seed-Helfer und damit echtes SQLite.
4. Die Implementierung kartiert zusätzlich die datenbankseitig ausgeführten `GroupBy`- und sonstigen von EF 11 genannten Abfrageformen. Nur wenn dabei eine relevante, ungetestete Datenbankabfrage gefunden wird, wird ein weiterer gezielter Test ergänzt; eine bloße SQL-Textänderung ist kein Fehler.

Beteiligte Klassen/Komponenten: `ProgramClipGroupService`, `ProgramClipGroupServiceTests_CandidateSearch`, `ProgramScheduleTestDb`, `ItemsController`, `ItemsControllerTests_Search`.

### Backup-Wiederherstellung gegen echtes SQLite nachweisen

1. Die bestehenden 54 Alt-Backup-Tests bleiben unverändert und werden als vorhandene Alt-Stand-Abdeckung ausgewertet.
2. Ein neuer themenfokussierter Testtyp `VideoWebPlayerBackupDataTests_CurrentRoundtrip` seedet über das vorhandene Builder-/SQLite-Muster eine repräsentative Datenbasis: mindestens `Setup` mit nicht trivialen `TimeOnly`-Werten, `MediaSource`/`MediaCollection`/`MediaItem` mit `TimeSpan`, `Movie` oder eine vergleichbare verknüpfte Entität mit UTC-/Nicht-UTC-Datum, `TVChannel`, `ProgramRule` mit `TimeOnly`/`DateOnly`/`TimeSpan`/Enum-Werten sowie Clip-Gruppen-/Cursor-Beziehungen, soweit ohne übergroße Fixture-Komplexität möglich.
3. Der Test schreibt das vollständige aktuelle Archiv mit `WriteToAsync`, prüft die Tabellenabdeckung im `index.json`, stellt es mit `ReadFromAsync` wieder her und vergleicht Zeilenanzahl je exportierter Modelltabelle sowie repräsentative skalare Werte und Beziehungs-Ids.
4. Der Test läuft gegen echtes SQLite (`mode=memory&cache=shared`) und ohne Binärfixture. Spezialfälle, die bewusst nicht exportiert oder beim Export normalisiert werden (z. B. generierte Hintergrundbilder), werden in diesem vollständigen Basistest nicht geseedet; sie bleiben den bereits vorhandenen Spezialtests vorbehalten.

Beteiligte Klassen/Komponenten: `VideoWebPlayerBackupData`, `LegacyBackupArchiveBuilder`, `VideoWebPlayerBackupDataTests_CurrentRoundtrip`, `ApplicationDbContext`.

### Bestandsdatenbank mit ausstehender Migration unter dem Startpfad migrieren

1. Der neue Test erzeugt eine echte SQLite-Datenbank (`mode=memory&cache=shared`, Keeper-Connection) und migriert sie zunächst nur bis `20261028185914_AddProgramRuleValidity`, der Vorgängermigration der aktuell letzten Migration `20261108204836_AddSetupTvSenderOnAir`.
2. Er seedet vor der Migration repräsentative Alt-Daten: mindestens eine `Setups`-Zeile ohne die damals noch fehlende Spalte `TvSenderOnAir` per schema-kompatiblem Roh-SQL sowie eine `TVChannel`/`ProgramRule`-Kette mit markanten Werten.
3. Der erste `ApplicationDbContext` wird geschlossen. Danach wird ein minimales `WebApplication`-Service-Setup mit derselben SQLite-Verbindung, `AddDbContext<ApplicationDbContext>(options => options.UseSqlite(...))`, `EventManager` und einem testseitigen Logging-Provider gebaut.
4. Der Test ruft die echte Produktivmethode `app.MigrateDatabase()` auf — nicht eine handkopierte Migrationsfolge.
5. Anschließend wird in einem frischen Kontext geprüft: `20261108204836_AddSetupTvSenderOnAir` ist in `__EFMigrationsHistory`, die `Setups`-Zeile existiert weiter und erhielt den Migrationsdefault `TvSenderOnAir = true`, alle markanten Alt-Daten sind unverändert, und im testseitigen Log sind weder `PendingModelChangesWarning` noch `OldMigrationVersionWarning` aufgetreten.
6. Falls Schritt 4 doch eine neue Migration erzeugt, wird der Vorgängerstand des Tests auf `20261108204836_AddSetupTvSenderOnAir` verschoben, damit die neue Migration die ausstehende Migration des Tests ist. Der Nachweiszweck bleibt identisch.

Beteiligte Klassen/Komponenten: `WebApplicationExtensions.MigrateDatabase`, `ApplicationDbContext`, `IMigrator`, `WebApplication`, `WebApplicationExtensionsTests_MigrateDatabase`.

### Mutationsproben mit vollständiger Revertierung

1. Pro Thema wird genau eine Konfiguration temporär verändert, danach der zugehörige Test einzeln ausgeführt, das Fehlschlagsergebnis mit exaktem Befehl, Exit-Code und ausreichendem Log-Auszug festgehalten.
2. Die Mutation wird sofort exakt rückgängig gemacht; danach wird derselbe Test erneut ausgeführt und muss grün sein.
3. Die drei Mutationen laufen niemals gleichzeitig und werden nicht committet.
4. Nach allen Proben wird mit einem gezielten `git diff` auf die drei Konfigurationsdateien geprüft, dass keine Mutation verblieben ist.

Geplante Proben:

| Thema | Temporäre Mutation | Erwarteter fehlschlagender Test | Warum die Probe den abgesicherten Punkt trifft |
|-------|--------------------|--------------------------------|------------------------------------------------|
| Eindeutiger Index | In `ProgramRuleCursorConfiguration` die gefilterte NULL-StrandKey-Unique-Index-Kette von `.IsUnique()` auf `.IsUnique(false)` ändern | `ProgramRuleCursorUniquenessTests.ProgramRuleCursors_SecondNullStrandKeyRow_RejectedByUniqueIndex` | Ohne Unique-Eigenschaft akzeptiert SQLite die zweite NULL-StrandKey-Zeile; der Test erwartet eine `DbUpdateException` und muss deshalb fehlschlagen. |
| Fremdschlüssel | In `TvSenderUserAccessConfiguration` die Beziehung `.OnDelete(DeleteBehavior.Cascade)` durch `.IsConstrained(false)` ersetzen | `TvSenderUserAccessTests.AccessRow_RequiresExistingUser_FkEnforced` | `IsConstrained(false)` erzeugt keine Datenbank-FK; die nicht existierende Benutzer-ID wird akzeptiert, die erwartete `DbUpdateException` bleibt aus. Das vermeidet eine irreführende Probe, bei der die Zeile aus einem anderen Grund abgelehnt würde. |
| Löschverhalten | In `ProgramClipGroupItemConfiguration` die erste Kaskade `ProgramClipGroup` → `ProgramClipGroupItem` von `DeleteBehavior.Cascade` auf `DeleteBehavior.Restrict` ändern | `ProgramClipGroupTests.DeleteGroup_CascadesMembersAndRuleLinks` | Beim Löschen der Gruppe verhindert `Restrict` das automatische Entfernen der Mitgliedschaft; der Test schlägt entweder mit `DbUpdateException` oder an den anschließenden Bestandsasserts fehl. |

Beteiligte Klassen/Komponenten: `ProgramRuleCursorConfiguration`, `TvSenderUserAccessConfiguration`, `ProgramClipGroupItemConfiguration`, die drei genannten SQLite-Testklassen.

### Migrations-Entscheidungspunkt

1. Nach Abschluss der Themenprüfung und der neuen Tests wird entschieden, ob eine verhaltenerhaltende Produktivänderung das EF-Modell ändert.
2. Wenn nein: keine Migration. In der Themen-Dokumentation wird ausdrücklich begründet, dass keine modelländernde Maßnahme entstanden ist, Schritt 2 bereits „No pending model changes“ belegt hat und die Snapshot-`ProductVersion` `10.0.12` allein keine leere Migration rechtfertigt.
3. Wenn ja: die Migration wird ausschließlich per EF-CLI erzeugt, niemals handschriftlich. Danach werden generierte `Up`/`Down` auf Datensicherheit geprüft, neue Tabellen/Spalten in `OptionalRestoreTables` bzw. `OptionalRestoreColumns` eingetragen und ein Alt-Backup-Regressionstest ergänzt.
4. Bei einer Migration sind die EF-11-Scaffolding-Änderungen zu prüfen: Klassenname mit Migrations-ID, file-scoped Namespace, `LastMigrationId` im Snapshot. Falls CA1707 die statische Analyse bricht, wird die offizielle migrationsbezogene `.editorconfig`-Unterdrückung als eigene, begründete Maßnahme geprüft. Snapshot-Konflikte werden nicht von Hand gelöst; bei späterem Rebase wird die Migration neu erzeugt.

Beteiligte Klassen/Komponenten: `VideoWebPlayer/Migrations/`, `ApplicationDbContextModelSnapshot`, `VideoWebPlayerBackupData`, Alt-Backup-Tests.

### CI-äquivalente lokale Nachweisführung

1. Die Pflichtbestandteile von `.github/workflows/pr-staging-ci.yml` werden lokal aus dem Repository-Wurzelverzeichnis mit SDK `11.0.101` nachgestellt.
2. Für Test- und Coverage-Artefakte wird vor dem ersten Coverage-/TRX-tragenden Testlauf ein neues, leeres laufspezifisches Wurzelverzeichnis `artifacts/ci-schritt4` verwendet (`artifacts/` ist in `.gitignore` enthalten). Darin werden die Unterverzeichnisse `regular`, `osinterface` und `coverage-report` geführt. Das Wurzelverzeichnis muss neu und leer sein. Nur eindeutig selbst erzeugte Reste eines eigenen Vorversuchs dieses Schritts dürfen vorher entfernt werden; ist die Herkunft nicht eindeutig, wird nichts gelöscht oder überschrieben, sondern ein eindeutig suffixiertes Wurzelverzeichnis wie `artifacts/ci-schritt4-<yyyyMMdd-HHmmss>` gewählt und in allen Befehlen und Nachweisen konsistent ersetzt. Der Bestand unter `VideoWebPlayer.Tests/TestResults` bleibt unangetastet.
3. Die reguläre Release-Lane schreibt TRX- und Coverage-Dateien ausschließlich nach `artifacts/ci-schritt4/regular`; ReportGenerator wertet ausschließlich `artifacts/ci-schritt4/regular/**/coverage.cobertura.xml` aus und schreibt nach `artifacts/ci-schritt4/coverage-report`. Die OsInterface-Lane, ihr Retry und `Analyze-FlakyTestResults.ps1` verwenden ausschließlich `artifacts/ci-schritt4/osinterface`.
4. Die Abweichung vom CI-Glob `VideoWebPlayer.Tests/TestResults/**` wird im Themenbeleg ausdrücklich als CI-äquivalente Nachbildung der frischen Runner-Umgebung begründet: Lokal würde dieser Glob Altbestände einmischen. Zusätzlich werden die tatsächlich einbezogenen Cobertura-Dateipfade im Nachweis aufgelistet, damit die eindeutige Zuordnung zum Lauf prüfbar ist.
5. `os-interface-tests` ist in der CI best-effort/non-blocking; lokal wird die Lane dennoch ausgeführt. Die volle ungefilterte Debug-Suite enthält dieselben Tests zusätzlich und ist der verbindliche Gesamtnachweis.
6. Es wird keine Linux-CI behauptet. Der Linux-Publish wird nur cross-erzeugt und auf nicht leeres Ausgabeverzeichnis geprüft, nicht gestartet.
7. Befehle, Exit-Codes und Ergebnisse werden im dauerhaften Themenbeleg und in der späteren `test-results.md` dokumentiert. Rohprotokolle/TRX-Dateien bleiben temporär und werden nicht committet. Nach der Auswertung und Dokumentation wird nur das selbst erzeugte laufspezifische Wurzelverzeichnis unter `artifacts/` vollständig entfernt; `VideoWebPlayer.Tests/TestResults` bleibt unangetastet.

## Neue Klassen

| Klasse | Typ | Zweck |
|--------|-----|-------|
| `ProgramClipGroupServiceTests_CandidateSearch` | Testklasse | Fokussierte SQLite-Tests des bisher nicht direkt getesteten LIKE-Suchpfads in `GetClipCandidatesAsync`. |
| `VideoWebPlayerBackupDataTests_CurrentRoundtrip` | Testklasse | Vollständiger aktueller Backup-Roundtrip gegen echtes SQLite mit repräsentativen Daten und modellweiter Tabellenabdeckung. |
| `WebApplicationExtensionsTests_MigrateDatabase` | Testklasse | Startnachweis über die echte `MigrateDatabase()`-Schicht: ausstehende Migration anwenden, Datenbestand erhalten, EF-Modellwarnungen beobachten. |

Private Hilfsmethoden/innenliegende Testlogger werden in den jeweiligen Testklassen gehalten. Es sind keine neuen Produktivklassen geplant.

## Änderungen an bestehenden Klassen

Keine unbedingten Produktivänderungen. Die Verifikation ist so angelegt, dass vorhandene Produktivpfade nur bei einem nachgewiesenen EF-11-Verhaltensproblem angepasst werden.

### `VideoWebPlayerBackupData` (Service)

- **Bedingte Änderung:** Nur wenn der Migrations-Entscheidungspunkt neue Tabellen oder Spalten erzeugt, werden diese in `OptionalRestoreTables` bzw. `OptionalRestoreColumns` samt passendem Alt-Backup-Default eingetragen.
- **Keine Änderung bei leerem Migrationsszenario:** Ohne neue Migration bleibt die Klasse unverändert.

### Betroffene EF-Konfigurationen unter `VideoWebPlayer/Data/Configurations/` (Konfigurationsklassen)

- **Bedingte Änderung:** Nur wenn die EF-11-Analyse eine konkrete Verhaltensabweichung belegt, wird die jeweils betroffene Konfiguration minimal und verhaltenerhaltend angepasst.
- **Mutationsproben sind keine Änderungen:** Die drei befristeten Mutationsproben werden vollständig revertiert und tauchen nicht im finalen Diff auf.

### `docs/help/`, `README.md`, `docs/RELEASE_NOTES.md`, `changes.log` (Dokumentation, keine Klassen)

- `docs/help/` und `README.md` bleiben voraussichtlich unverändert, weil sich weder Bedienung noch Betrieb ändern. Die Implementierung prüft das explizit und dokumentiert die Begründung.
- `docs/RELEASE_NOTES.md` wird nur geändert, wenn entgegen der Erwartung eine betreiberrelevante Verhaltens- oder Upgrade-Anweisung entsteht. Eine reine Verifikation ohne Verhaltensänderung erzeugt keinen neuen Endnutzer-Hinweis.
- `changes.log` erhält analog zum Schritt-3-Projektmuster einen kurzen Wartungs-/Verifikationseintrag, der auf den dauerhaften Themenbeleg verweist.

## Datenbankmigrationen

Voraussichtlich keine. Eine Migration wird ausschließlich dann erzeugt, wenn die Verhaltensanalyse eine modelländernde verhaltenerhaltende Anpassung erforderlich macht.

| Migrationsname | Betroffene Tabellen/Spalten | Beschreibung der Änderung |
|----------------|----------------------------|---------------------------|
| bedingt, erst nach dem Entscheidungspunkt zu benennen | bedingt | Nur bei nachgewiesener modelländernder Anpassung; Erzeugung per `dotnet ef migrations add <Name> --project VideoWebPlayer/VideoWebPlayer.csproj --startup-project VideoWebPlayer/VideoWebPlayer.csproj`, anschließende Prüfung der generierten `Up`/`Down`, des Snapshots und der Backup-Optional-Restore-Einträge. |

Die Nichtentstehung einer Migration ist selbst ein Pflichtbeleg in `ef-core-11-verhalten-schritt-4.md`, wenn der Entscheidungspunkt ohne Modelländerung endet.

## Validierungsregeln

Keine. Es werden keine neuen oder geänderten externen Eingaben, APIs, CLI-Parameter oder UI-Felder eingeführt.

## Konfigurationsänderungen

Keine. Es wird keine neue Einstellungsebene und kein produktiver Konfigurationsschlüssel eingeführt.

## Seiteneffekte und Risiken

- **SQL-Formänderungen durch EF Core 11:** `NULLIF`-Kompaktifizierung, Entfernen no-op-`CAST`s (auch relevant bei value-converted `DateTime`-Spalten), weniger redundante Joins/`ORDER BY`-Schlüssel und erweiterte `GroupBy`-Übersetzung können SQL-Text und Ausführungspläne ändern. Das ist semantisch neutral; dennoch werden ergebnisbasierte SQLite-Tests und die volle Suite als Schutznetz ausgeführt.
- **Älterer Model-Snapshot:** Der Snapshot trägt `ProductVersion` `10.0.12`. EF Core 11 würde bei erkannten ausstehenden Modelländerungen nur noch `OldMigrationVersionWarning` protokollieren statt mit `PendingModelChangesWarning` zu werfen. Da Schritt 2 keine ausstehenden Modelländerungen ergab, ist kein Warning zu erwarten; der Starttest beobachtet beide Ereignisse ausdrücklich.
- **Backup-Roh-SQL:** `VideoWebPlayerBackupData` umgeht beim Restore bewusst EF-Übersetzung und verwendet direkte SQLite-Kommandos. Der neue Roundtrip muss daher Werte- und Tabellenbestand prüfen, nicht nur fehlerfreie Ausführung.
- **`TimeOnly`/`DateOnly`/`TimeSpan` im Backup:** Diese Typen werden teilweise über den JSON-Fallback des Restore-Pfads materialisiert. Der Roundtrip seedet repräsentative Werte dieser Typen.
- **cp1252-Kodierung:** `ApplicationDbContext.cs` ist cp1252-kodiert. Produktivänderungen an dieser Datei sind nicht geplant; falls sie unerwartet nötig werden, muss die Kodierung erhalten bleiben.
- **Flaky-Tests:** Die drei bekannten instabilen Tests bleiben aktiv. Ein einmaliger Ausfall wird einzeln (erforderlichenfalls mehrfach) wiederholt und im Testbericht genannt; kein Test wird deaktiviert oder abgeschwächt.
- **Migrationskonflikte:** Falls doch eine Migration entsteht, kollidiert sie potenziell mit späteren Schritten im Model-Snapshot. Dann gilt die Projektregel: Migration nach dem Rebase neu erzeugen statt Snapshot-Konflikte manuell zu lösen.
- **Temporäre Mutationen:** Das größte Prozessrisiko ist ein versehentlich verbliebener Mutationsdiff. Deshalb gilt: nur eine Probe gleichzeitig, sofortige exakte Rücknahme, grüner Rücklauf und abschließender gezielter Diff.
- **Lokale Artefakte:** Scanlogs, TRX, Coverage- und Publish-Ausgaben sind temporär und werden nicht committet. Publish-Verzeichnisse werden nach der Leer-/Inhaltsprüfung entfernt. Die isolierten Laufverzeichnisse unter `artifacts/ci-schritt4/` sind selbst erzeugt und werden nach der Dokumentation entfernt. `VideoWebPlayer.Tests/TestResults` enthält fremde Altbestände (ältere Cobertura-/TRX-Dateien), die weder gelöscht, überschrieben noch committet werden; die Eindeutigkeit des Coverage-/TRX-Nachweises wird ausschließlich über die isolierte Ablage hergestellt.
- **Fremde untracked Dateien:** `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-1-sdk-festlegen/` ist fremd und wird weder gelesen, verändert noch committet. Es gibt kein `git add -A` oder `git add .`.
- **Neue Abhängigkeiten/Lizenzen:** Es ist keine neue oder geänderte Drittanbieter-Abhängigkeit geplant. Daher ist kein Lizenzrisiko erkennbar; die reguläre Lizenzprüfung im Lifecycle bestätigt das abschließend.

### Querschnittsliste

Die folgende Tabelle übernimmt jede Fundstelle aus `inventory/querschnitt.md` und legt die geplante Entscheidung fest. „Bewusst unverändert“ bedeutet: Der Produktivcode bleibt unverändert, sofern die Umsetzungsprüfung nicht entgegen der vorläufigen Analyse eine echte EF-11-Abweichung belegt.

| Fundstelle | Entscheidung | Begründung |
|------------|-------------|------------|
| `VideoWebPlayer/Data/ApplicationDbContext.cs` — 21 Massen-DML-Aufrufe in `DeleteMediaSourceAsync` | Bewusst unverändert | EF Core 11 dokumentiert keinen Breaking Change für `ExecuteDeleteAsync`/`ExecuteUpdateAsync`; die transaktionale Löschung ist durch `ApplicationDbContextTests` gegen echtes SQLite abgedeckt. SQL-Formänderungen sind semantisch neutral. |
| `VideoWebPlayer/Services/ProgramScheduleService.cs` — 4 Massen-DML-Aufrufe | Bewusst unverändert | Kein EF-11-Breaking Change; Sendeplan-Service- und Komponententests decken die Planbereinigung fachlich ab. |
| `VideoWebPlayer/Services/RefreshTokenService.cs` — 4 Massen-DML-Aufrufe | Bewusst unverändert | Kein EF-11-Breaking Change; `RefreshTokenServiceTests` und Pairing-/Device-Tests laufen gegen reale SQLite-Fixtures. |
| `VideoWebPlayer/Services/MediaDurationProbeService.cs` — 2 Massen-DML-Aufrufe | Bewusst unverändert | Kein EF-11-Breaking Change; `MediaDurationProbeServiceTests*` decken Probe-Ergebnisse und Reset-Verhalten. |
| `VideoWebPlayer/Services/PlaylistEntryReorderService.cs` — 2 Massen-DML-Aufrufe | Bewusst unverändert | Kein EF-11-Breaking Change; `PlaylistServiceTests_Reorder` und Controller-Tests decken SortOrder-Umnummerierung ab. |
| `VideoWebPlayer/Services/DataUpgradeManager.cs` — 1 Massen-DML-Aufruf | Bewusst unverändert | Kein EF-11-Breaking Change; Daten-Upgrades werden durch Scan-/Classifier-Tests indirekt und durch die volle Suite abgesichert. |
| `VideoWebPlayer/Services/PairingBootstrapService.cs` — 1 Massen-DML-Aufruf | Bewusst unverändert | Kein EF-11-Breaking Change; `PairingBootstrapServiceTests` läuft gegen das SQLite-Fixture `PairingTestDb`. |
| `VideoWebPlayer/Services/PairingService.cs` — 1 Massen-DML-Aufruf | Bewusst unverändert | Kein EF-11-Breaking Change; Pairing-Service- und Endpoint-Tests decken Bereinigung und Lebenszyklus ab. |
| `VideoWebPlayer/Services/PlaylistBackfillCoordinator.cs` — 1 Massen-DML-Aufruf | Bewusst unverändert | Kein EF-11-Breaking Change; `PlaylistBackfillCoordinatorTests` und Worker-Tests sichern Marker-Verarbeitung. |
| `VideoWebPlayer/Services/PlaylistBackfillService.cs` — 1 Massen-DML-Aufruf | Bewusst unverändert | Kein EF-11-Breaking Change; `PlaylistBackfillServiceTests*` laufen über das SQLite-Playlist-Fixture. |
| `VideoWebPlayer/Data/ApplicationDbContext.PlaylistBackfillMarking.cs:316,325` — rohes SQLite-Upsert | Bewusst unverändert | Das SQL ist parametrisiert und providerbewusst; EF 11 ändert `ExecuteSqlRaw` nicht vertragsbrechend. `PlaylistBackfillMarkerHookTests` decken den relationalen Pfad und den InMemory-Fallback ab. |
| `VideoWebPlayer/Services/Backups/VideoWebPlayerBackupData.cs` — direkte `DbCommand`-Statements/PRAGMAs | Bewusst unverändert | Der Restore nutzt bewusst Rohe-SQLite statt EF-Übersetzung. 54 Alt-Backup-Tests plus neuer vollständiger Roundtrip sind der Verhaltensnachweis. |
| `VideoWebPlayer/Migrations/*.cs` — `migrationBuilder.Sql(...)`/`InsertData` in Datenmigrationen | Bewusst unverändert | Bestehende Migrationen bleiben historisch unverändert. `SetupsSingleRowMigrationTests`, `ProgramRuleCursorNullStrandKeyMigrationTests` und der neue Starttest führen echte Migration-SQL aus. |
| `VideoWebPlayer/Controllers/ItemsController.cs:233` — `EF.Functions.Like(AppDbFunctions.LowerInvariant(...))` | Bewusst unverändert | 31 vorhandene `ItemsControllerTests_Search` prüfen Unicode, Groß-/Kleinschreibung und Escaping gegen echtes SQLite. Kein EF-11-Breaking Change für `DbFunction`/`Like`. |
| `VideoWebPlayer/Services/ProgramClipGroupService.cs:133` — `EF.Functions.Like(mi.Name, ...)` | Bewusst unverändert; Testlücke schließen | Produktivcode bleibt gleich, aber der Suchpfad ist ohne Suchtext nicht direkt getestet. Zwei neue SQLite-Tests prüfen Filterung und Wildcard-Escaping. |
| `ContinueWatchingEntryConfiguration.cs:14–35` — 4 gefilterte Unique-Indizes | Bewusst unverändert | EF Core 11 ändert gefilterte Indizes nicht vertragsbrechend; vorhandene Continue-Watching-Service- und Löschtests sowie die volle SQLite-Suite bleiben das Schutznetz. Keine projektspezifische Maßnahme. |
| `ProgramRuleCursorConfiguration.cs:32–35` — Composite-Unique plus gefilterter NULL-Unique-Index | Bewusst unverändert | Direkte Tests existieren; eine davon ist die Mutationsprobe für eindeutige Indizes. Keine Produktivänderung. |
| `WatchedEntryConfiguration.cs:14–25` — XOR-Check-Constraint und 2 gefilterte Unique-Indizes | Bewusst unverändert | `WatchedStatusServiceTests` enthält direkte SQLite-Ablehnungsproben für Duplikate/ungültige FK-Kombinationen. Kein EF-11-Breaking Change. |
| `UseCollation("NOCASE")` auf `Playlist`, `ProgramClipGroup`, `ProgramRule`, `TVChannel` | Bewusst unverändert | EF Core 11 quotiert Kollationsnamen providerintern jetzt wie Bezeichner; SQLite akzeptiert quotierte Kollationsnamen, und die Änderung ist laut Microsoft provider-facing ohne Endanwender-Bruch. `ProgramClipGroupTests.GroupName_IsUnique_NoCase` und die volle Suite bleiben Nachweis. |
| 8 `HasDefaultValue`-Konfigurationen | Bewusst unverändert | EF Core 11 dokumentiert keine Verhaltensänderung relationaler Defaultwerte. Bestehende Alt-Backup-Defaults (z. B. `PlaceholderGrace`, Altersfenster, Validity) und der neue Starttest mit Migrationsdefault `TvSenderOnAir = true` liefern reale SQLite-Evidenz. |
| `ApplicationDbContext.ConfigureConventions` — globale UTC-`DateTime`-Konverter | Bewusst unverändert | EF 11 entfernt lediglich no-op-`CAST`s, was für value-converted Properties relevant, aber semantisch neutral ist. `DateTimeKindUtcTests` prüft UTC-/Opt-out-Verhalten gegen SQLite. |
| 18 UTC-Opt-out-Spalten in 6 Konfigurationen | Bewusst unverändert | Dieselbe Begründung wie globale UTC-Konverter; die 18 Spalten werden von `DateTimeKindUtcTests` explizit auditiert. |
| `AppDbFunctions.LowerInvariant` — `[DbFunction("lower_invariant")]` | Bewusst unverändert | EF Core 11 dokumentiert keine Änderung an `DbFunction`; die Methode bleibt die benutzerdefinierte Funktion für Übersetzung und Laufzeit. |
| `ApplicationDbContext.OnModelCreating` — `modelBuilder.HasDbFunction(...)` | Bewusst unverändert | Modellregistrierung ist weiterhin für die Übersetzung erforderlich; keine EF-11-Verhaltensänderung. |
| `ApplicationDbContext`-Konstruktor — `sqliteConnection.CreateFunction(...)` | Bewusst unverändert | SQLite stellt `lower_invariant` nicht selbst bereit; die Verbindungsregistrierung bleibt erforderlich. Die 31 Suchtests würden bei einem Übersetzungs- oder Registrierungsbruch fehlschlagen. |
| Gemappte `TimeOnly`-/`DateOnly`-/`TimeSpan`-Eigenschaften | Bewusst unverändert | EF 11 ergänzt nur SQLite-Übersetzungen für `TimeOnly.Hour/Minute/Second`; das Projekt nutzt diese Komponenten nicht in EF-übersetzten LINQ-Abfragen. Backup-Roundtrip und bestehende Validity-/Age-Window-Tests decken die Persistenz. |
| `ApplicationDbContext.PlaylistBackfillMarking.cs:67,111` — `Database.IsRelational()`-Zweig | Bewusst unverändert | Der relationale SQLite-Pfad und der bewusst testseitige InMemory-Fallback sind bereits getrennt getestet; EF 11 ändert die Providererkennung nicht. |
| `ApplicationDbContext`-Konstruktor — relationale SQLite-Erkennung für `CreateFunction` | Bewusst unverändert | Die Erkennung ist notwendig, damit InMemory-Tests keine SQLite-Funktion registrieren müssen; kein EF-11-Bruch. |
| `VideoWebPlayerBackupData.IsSqliteConnection` — Typname-Prüfung `Contains("Sqlite")` | Bewusst unverändert | Diese Prüfung ist bewusst paketunabhängig und steuert nur Restore-PRAGMAs; Microsoft.Data.Sqlite bleibt unter `net11.0` derselbe Provider. Backup-Tests belegen das Verhalten. |
| Migration-Ausführung in `SetupsSingleRowMigrationTests` und `ProgramRuleCursorNullStrandKeyMigrationTests` über `IMigrator` | Bewusst unverändert | Diese Tests sind bereits die projektweite Konvention für echte Migration-SQL. Der neue Starttest ergänzt sie um den tatsächlichen `MigrateDatabase()`-Startpfad. |
| 17 EF-InMemory-Testdateien | Bewusst unverändert | InMemory bleibt für nicht constraintrelevante Unit-/Component-Tests zulässig. Constraint-, Backup-, Migrations- und Suchtests dieses Schritts laufen ausdrücklich gegen echtes SQLite; keine Migration dieser Testdateien nötig. |

## Umsetzungsreihenfolge

1. **EF-Core-11-Quellenlage und Fundstellenmatrix finalisieren**
   - Voraussetzungen: `requirement.md`, `inventory.md` und alle Detaildokumente sind vorhanden; Zugriff auf die offiziellen Microsoft-EF-11-Dokumente.
   - Beschreibung: Quellen mit Abrufdatum sichten; SQLite-/Relational-relevante Änderungen und bewusst ausgeschlossene Cosmos-/SQL-Server-Themen in einer Arbeitsmatrix erfassen; jede Querschnittsfundstelle mit vorhandenem Testnachweis oder fehlendem Nachweis verknüpfen.

2. **Neue SQLite-Tests für den `ProgramClipGroupService`-Suchpfad schreiben**
   - Voraussetzungen: vorhandene Infrastruktur `ProgramScheduleTestDb`, `SeedProbeItemAsync`, xunit.v3; keine neuen Pakete.
   - Beschreibung: `ProgramClipGroupServiceTests_CandidateSearch` anlegen, Substring- und Wildcard-Literal-Test implementieren und gefiltert ausführen.

3. **Vollständigen aktuellen Backup-Roundtrip ergänzen**
   - Voraussetzungen: `LegacyBackupArchiveBuilder`, `VideoWebPlayerBackupDataTests*` und SQLite-Infrastruktur sind vorhanden.
   - Beschreibung: `VideoWebPlayerBackupDataTests_CurrentRoundtrip` mit repräsentativem Seeding und zwei fokussierten Tests für Tabellen-/Zeilenabdeckung sowie skalare Werte und Beziehungen implementieren; gefiltert ausführen.

4. **Startnachweis für eine Datenbank mit ausstehender Migration implementieren**
   - Voraussetzungen: Migrationsbestand bis `20261108204836_AddSetupTvSenderOnAir`, öffentliche `WebApplicationExtensions.MigrateDatabase`, `EventManager`; keine neuen Pakete.
   - Beschreibung: `WebApplicationExtensionsTests_MigrateDatabase` mit shared-cache SQLite, Vorgängermigrationsstand, Alt-Daten, echtem `app.MigrateDatabase()`, Migrations-/Datenbestandsasserts und testseitiger Warning-Beobachtung implementieren; gefiltert ausführen.

5. **Verhaltensbefunde auswerten und nur bei Bedarf verhaltenerhaltend anpassen**
   - Voraussetzungen: Schritte 1–4 liefern ausgewertete Quellenlage und Testergebnisse.
   - Beschreibung: Bei einem echten EF-11-Bruch zuerst den fehlschlagenden Verhaltensnachtest benennen bzw. ergänzen, dann die kleinstmögliche verhaltenerhaltende Produktivänderung vornehmen. Ohne Befund keine Produktivänderung.

6. **Migrations-Entscheidungspunkt ausführen**
   - Voraussetzungen: Schritt 5 ist abgeschlossen.
   - Beschreibung: Entweder Nichtentstehung einer Migration begründen oder bei Modelländerung Migration per EF-CLI erzeugen, generiertes SQL/Snapshot prüfen, Backup-Optionaleinträge und Alt-Backup-Regressionstest ergänzen. In diesem Fall Starttest-Vorgängerstand auf die bisher letzte Migration vor der neuen Migration anpassen.

7. **Drei Mutationsproben einzeln ausführen und vollständig revertieren**
   - Voraussetzungen: finale Produktivkonfiguration; keine parallel veränderten Konfigurationsdateien.
   - Beschreibung: Unique-Index-, FK- und Löschverhalten-Probe nacheinander nach der Tabelle im Abschnitt „Mutationsproben“ ausführen, erwartete Fehlschläge dokumentieren, exakt revertieren, Rückläufe grün ausführen und gezielten Diff auf Leere prüfen.

8. **Dauerhaften Themenbeleg `ef-core-11-verhalten-schritt-4.md` schreiben**
   - Voraussetzungen: Schritte 1–7 sind abgeschlossen; alle Befund- und Mutationsdaten liegen vor.
   - Beschreibung: Quellen, Themenmatrix, Breaking-Change-Bewertung, Querschnittsentscheidungen, Backup-/Startnachweis, Mutationsproben, Migrationsentscheidung und lokale Pflichtläufe im Projektordner dokumentieren. Das Dokument ist technisch-präzise, aber ohne Binärartefakte oder große Logs.

9. **Lokale CI-äquivalente Pflichtläufe und Publish-Nachweise ausführen**
   - Voraussetzungen: finaler Code-/Teststand inklusive Themenbeleg; SDK `11.0.101`; Playwright-Zugang wie im Projekt üblich.
   - Beschreibung: Zuerst das lauffrisch isolierte Wurzelverzeichnis `artifacts/ci-schritt4` mit den Unterverzeichnissen `regular`, `osinterface` und `coverage-report` nach den Regeln des Abschnitts „CI-äquivalente lokale Nachweisführung“ festlegen (bei nicht eindeutig selbst erzeugtem Bestand suffixieren statt löschen; `VideoWebPlayer.Tests/TestResults` bleibt unangetastet). Dann Restore, Debug-/Release-Builds, Formatcheck, Security-Scan, statische Analyse mit exakter CI-Argumentation, Release-Testbuild, reguläre Release-Lane mit Coverage und 70-%-Schwelle (ReportGenerator-Glob nur auf das isolierte Lane-Verzeichnis), Playwright-Installation, OsInterface-Lane, bedarfsweise Flaky-Retry und anschließend die rein berichtende `Analyze-FlakyTestResults.ps1`-Auswertung, volle ungefilterte Debug-Suite, MarkdownLinkCheck/SecretScan sowie Publish für `win-x64` und `linux-x64` ausführen und Ergebnisse inklusive der einbezogenen Cobertura-Dateipfade dokumentieren. Nach der Dokumentation das selbst erzeugte `artifacts/ci-schritt4`-Wurzelverzeichnis entfernen und nicht committen.

10. **Dokumentationsbedarf prüfen und Projekt-/Lifecycle-Artefakte konsistent abschließen**
    - Voraussetzungen: Schritte 1–9 abgeschlossen.
    - Beschreibung: `docs/help/`, `README.md`, `docs/RELEASE_NOTES.md` auf Bedarf prüfen; `changes.log` um den Schritt-4-Verifikationseintrag ergänzen; Befehle, Exit-Codes, Flaky-Wiederholungen, keine Linux-Behauptung und Abnahmekriterien-Zuordnung in den Nachweisartefakten konsistent machen.

## Tests

### Neue Tests

| Test / Hilfsmethode | Testklasse | Was wird geprüft / bereitgestellt? |
|--------------------|------------|-------------------------------------|
| `GetClipCandidatesAsync_SearchWithSubstring_ReturnsOnlyMatchingUnclassifiedVideos` | `ProgramClipGroupServiceTests_CandidateSearch` | `ProgramClipGroupService.GetClipCandidatesAsync` mit nicht leerem Suchtext filtert auf echtes SQLite-LIKE und lässt klassifizierte Medien weiterhin außen vor. |
| `GetClipCandidatesAsync_SearchWithLikeWildcards_TreatsThemAsLiterals` | `ProgramClipGroupServiceTests_CandidateSearch` | `%` und `_` im Suchtext werden über das Escape-Zeichen als Literale behandelt; der provider-übersetzte Escape-Pfad wird auf SQLite ausgeführt. |
| Seeding-Hilfsmethode für repräsentative Backup-Daten | `VideoWebPlayerBackupDataTests_CurrentRoundtrip` (privat) | Erzeugt kompakt die vereinbarten Typ-/Beziehungsdaten (`TimeOnly`, `DateOnly`, `TimeSpan`, UTC-/Nicht-UTC-`DateTime`, Enum, Kerntabellen-Beziehungen) ohne Binärfixture. |
| `WriteToAndReadFromAsync_CurrentArchive_RestoresAllExportedTableRowCounts` | `VideoWebPlayerBackupDataTests_CurrentRoundtrip` | Das aktuelle Archiv enthält alle erwarteten Modelltabellen, wird vollständig wiederhergestellt, und die Zeilenanzahl je exportierter Tabelle bleibt erhalten. |
| `WriteToAndReadFromAsync_CurrentArchive_PreservesRepresentativeValuesAndRelationships` | `VideoWebPlayerBackupDataTests_CurrentRoundtrip` | Repräsentative CLR-/SQLite-Typen und Beziehungs-Ids überstehen Export und Restore unverändert auf echtem SQLite. |
| Datei-/verbindungsbezogene Arrange-Hilfen und testseitiger Logging-Provider | `WebApplicationExtensionsTests_MigrateDatabase` (privat) | Aufbau einer shared-cache SQLite-Datenbank auf altem Migrationsstand, minimale `WebApplication`-Dienste und Aufzeichnung relationaler EF-Warnungen ohne Produktivinfrastruktur. |
| `MigrateDatabase_PreMigrationDatabase_AppliesPendingMigrationPreservesDataAndLogsNoModelWarning` | `WebApplicationExtensionsTests_MigrateDatabase` | Echter `MigrateDatabase()`-Aufruf migriert von `20261028185914_AddProgramRuleValidity` auf den aktuellen Stand, wendet `AddSetupTvSenderOnAir` an, erhält markante Alt-Daten und zeigt weder `PendingModelChangesWarning` noch `OldMigrationVersionWarning`. |

### Betroffene bestehende Tests

Keine. Die vorhandenen Tests bleiben unverändert; insbesondere werden die 54 Alt-Backup-Tests, die SQLite-Constraint-Tests und die 31 `ItemsControllerTests_Search` nicht abgeschwächt. Nur wenn die Verhaltensanalyse einen echten EF-11-Bruch zeigt, wird ein bestehender Test präzisiert oder ein neuer Regressionstest ergänzt — niemals abgeschwächt.

### Mutationsproben (temporär, nicht committet)

Die folgenden gefilterten Befehle werden jeweils zuerst mit Mutation (erwarteter Exit ungleich 0) und nach exakter Revertierung (erwarteter Exit 0) ausgeführt:

```bash
dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --filter "FullyQualifiedName~ProgramRuleCursorUniquenessTests.ProgramRuleCursors_SecondNullStrandKeyRow_RejectedByUniqueIndex"
dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --filter "FullyQualifiedName~TvSenderUserAccessTests.AccessRow_RequiresExistingUser_FkEnforced"
dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --filter "FullyQualifiedName~ProgramClipGroupTests.DeleteGroup_CascadesMembersAndRuleLinks"
```

Pro Probe werden in der Themen-Dokumentation mindestens festgehalten: mutierte Datei/Eigenschaft, exakter Befehl, Exit-Code, kurzer Fehlschlagauszug, Rücknahmebestätigung und Exit-Code des grünen Rücklaufs.

### E2E-Tests (primärer Funktionsnachweis)

| Priorität | Szenario | Testdatei / Testklasse | Abgedecktes Akzeptanzkriterium | Warum E2E nötig ist |
|-----------|----------|------------------------|-------------------------------|-------------------|
| Pflicht | Persistenz-End-to-End: bestehende Datenbank mit ausstehender Migration wird über den echten Start-Migrationspfad aktualisiert | `WebApplicationExtensionsTests_MigrateDatabase` | Bestandsdatenbank startet unter .NET 11 ohne Datenverlust inklusive Migrationen und Start-DB-Prüfung | Der Nachweis muss vom realen SQLite-Zustand über den produktiven `MigrateDatabase()`-Aufruf bis zum migrierten, unveränderten Datenbestand reichen; ein reiner Unit-Test der Einzelteile würde den Startpfad nicht treffen. |
| Pflicht | Persistenz-End-to-End: aktuelles vollständiges Backup wird exportiert und wiederhergestellt | `VideoWebPlayerBackupDataTests_CurrentRoundtrip` | Backup-/Restore-Verhalten gegen echtes SQLite | Nur der reale SQLite-Restore erzwingt Fremdschlüssel, Typbindung und Tabellen-/Spaltenvalidierung; EF InMemory würde den Nachweis nicht erbringen. |

**Keine neuen UI-E2E-Tests:** Die Anforderung ändert keinen Benutzerfluss, keine sichtbare Oberfläche und keine UI-Interaktion. Die betroffenen Laufzeitereignisse sind Anwendungsstart und Persistenz/Restore. Deshalb wäre ein Browser- oder Dialogtest keine zusätzliche Verhaltensprüfung der geänderten Sache, sondern nur eine Wiederholung unveränderter UI-Pfade. Die Orchestrator-Festlegung bestätigt ausdrücklich, dass ein automatisierter SQLite-Test des tatsächlichen Startpfads genügt und keine manuelle UI-Abnahme erforderlich ist. Persistenzbezogene End-to-End-Abnahme erfolgt dennoch über die beiden oben genannten realen SQLite-Szenarien.

Welche bestehenden E2E-Tests müssen angepasst werden? Keine.

### Lokale CI-äquivalente Pflichtläufe

Alle Befehle werden aus dem Repository-Wurzelverzeichnis mit dem durch `global.json` gepinnten SDK `11.0.101` ausgeführt. Ergebnis dokumentiert: Befehl, Exit-Code, Test-/Warnzahlen, Coverage und Besonderheiten. Die folgende Liste ist Mindestumfang; Rohlogs werden nicht committet. Coverage- und TRX-tragende Läufe (8, 10, 11, 13, 14, 15) verwenden die lauffrisch isolierten Ergebnisverzeichnisse unter `artifacts/ci-schritt4/` gemäß Abschnitt „CI-äquivalente lokale Nachweisführung“; `VideoWebPlayer.Tests/TestResults` mit seinen Altbeständen bleibt unverändert. Falls das Wurzelverzeichnis wegen eines nicht eindeutig selbst erzeugten Bestands suffixiert werden muss, werden alle betroffenen Pfade in dieser Tabelle und in den Nachweisen konsistent ersetzt. Nach der Auswertung wird das Wurzelverzeichnis entfernt und nicht committet.

| # | Lauf | Exakter Befehl / Nachweis |
|---|------|----------------------------|
| 1 | Restore | `dotnet restore VideoPlayer.sln` |
| 2 | Debug-Build | `dotnet build VideoPlayer.sln -c Debug` |
| 3 | Release-Build | `dotnet build VideoPlayer.sln -c Release` |
| 4 | Formatcheck wie CI | `dotnet format VideoPlayer.sln --verify-no-changes --no-restore --severity error` |
| 5 | Security-Scan wie Composite Action | `dotnet list VideoPlayer.sln package --vulnerable --include-transitive`; Ausgabe darf keine Treffer für `has the following vulnerable packages` oder `Severity` enthalten; temporäres Scanlog danach entfernen |
| 6 | Statische Analyse exakt wie CI | `dotnet build VideoPlayer.sln -c Debug --no-restore -p:TreatWarningsAsErrors=true "-p:WarningsNotAsErrors=NU1903%3BCS8601%3BCS8602%3BCS8603%3BCS8604%3BCS8618%3BCS8620%3BCS8629%3BCS0436%3BCS0414%3BBL0008"` |
| 7 | Release-Testbuild wie CI | `dotnet build VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-restore -c Release -p:NoWarn=NU1903` |
| 8 | Reguläre Release-Lane, lauffrisch isoliert | Vorbedingung: `artifacts/ci-schritt4/regular` liegt in einem neuen, leeren Wurzelverzeichnis (oder dessen dokumentiertem suffixiertem Ersatz). Befehl: `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --filter "Category!=E2E&Category!=OsInterface" --collect:"XPlat Code Coverage" --logger "trx;LogFileName=test-results.trx" --logger "console;verbosity=normal" --results-directory artifacts/ci-schritt4/regular` — TRX und Cobertura-Dateien landen ausschließlich in diesem Verzeichnis; der Altbestand unter `VideoWebPlayer.Tests/TestResults` wird weder gelesen noch verändert. |
| 9 | ReportGenerator installieren | `dotnet tool install -g dotnet-reportgenerator-globaltool --version 5.6.3` bzw. dokumentierte Verwendung der bereits installierten exakten Version |
| 10 | Coverage-Report, lauffrisch isoliert | `reportgenerator "-reports:artifacts/ci-schritt4/regular/**/coverage.cobertura.xml" "-targetdir:artifacts/ci-schritt4/coverage-report" "-reporttypes:TextSummary"` — der Glob ist auf das leer begonnene Laufverzeichnis eingeschränkt und kann damit nur Cobertura-Dateien des aktuellen Laufs erfassen. Abweichung vom CI-Glob `VideoWebPlayer.Tests/TestResults/**` wird im Themenbeleg als CI-äquivalente Nachbildung der frischen Runner-Umgebung begründet; zusätzlich werden die einbezogenen Cobertura-Dateipfade im Nachweis aufgelistet, damit die Eindeutigkeit prüfbar ist. |
| 11 | Coverage-Schwelle | `artifacts/ci-schritt4/coverage-report/Summary.txt` auswerten; Line coverage muss mindestens 70 % betragen, Auswertung analog zum CI-Shellblock |
| 12 | Playwright-Browser | `pwsh -File VideoWebPlayer.Tests/bin/Release/net11.0/playwright.ps1 install --with-deps chromium` |
| 13 | OsInterface-Release-Lane, lauffrisch isoliert | Vorbedingung: `artifacts/ci-schritt4/osinterface` liegt im selben neuen, leeren Wurzelverzeichnis. Befehl: `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --filter "Category=OsInterface" --logger "trx;LogFileName=test-results-os-interface.trx" --logger "console;verbosity=normal" --results-directory artifacts/ci-schritt4/osinterface` — die OsInterface-TRX landet ausschließlich in diesem Verzeichnis. |
| 14 | Flaky-Retry bei Bedarf | Nur bei OsInterface-Fehlschlägen, ausdrücklich über PowerShell 7 wie in der CI (`shell: pwsh`), weil die Skriptzeile in Git Bash syntaktisch scheitern würde: `pwsh -File scripts/Retry-FlakyTests.ps1 -TestProject VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj -PrimaryTrx artifacts/ci-schritt4/osinterface/test-results-os-interface.trx -Configuration Release`; Erstfehler und Retry-Ergebnis berichten. Auch die Retry-TRX verbleibt im isolierten Laufverzeichnis. |
| 15 | Flaky-Analyse (rein berichtend) | Immer nach der OsInterface-Lane und nach einem etwaigen Retry ausführen: `pwsh -File scripts/Analyze-FlakyTestResults.ps1 -Path artifacts/ci-schritt4/osinterface`; wie in der CI `shell: pwsh` und Exit immer 0. Der Schritt dient nur der Flaky-Sichtbarkeit und ist kein Erfolgsgate. |
| 16 | Volle ungefilterte Debug-Suite | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj`; erwartet 0 Fehler, nur die beiden bereits dokumentierten Skips; neue Tests erhöhen die Gesamtzahl entsprechend |
| 17 | MarkdownLinkCheck-Tests | `dotnet test tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj` |
| 18 | SecretScan | `dotnet run --project tools/SecretScan/SecretScan.csproj` |
| 19 | MarkdownLinkCheck | `dotnet run --project tools/MarkdownLinkCheck/MarkdownLinkCheck.csproj` |
| 20 | Windows-Publish | `dotnet publish VideoWebPlayer/VideoWebPlayer.csproj -c Release -r win-x64 --self-contained true -o publish/win-x64 -p:Version=0.0.0-schritt4-local -p:NoWarn=NU1903`; Ausgabeverzeichnis nicht leer |
| 21 | Linux-Publish | `dotnet publish VideoWebPlayer/VideoWebPlayer.csproj -c Release -r linux-x64 --self-contained true -o publish/linux-x64 -p:Version=0.0.0-schritt4-local -p:NoWarn=NU1903`; Ausgabeverzeichnis nicht leer, aber ausdrücklich nicht gestartet und keine Linux-Abnahme behauptet |

### Abnahmekriterien-Zuordnung

| Abnahmekriterium aus `requirement.md` | Konkreter Test/Nachweis im Plan |
|----------------------------------------|--------------------------------|
| Je geprüftem Thema dokumentierter Befund: betroffen ja/nein und Maßnahme | Themenmatrix und Breaking-Change-Bewertung in `ef-core-11-verhalten-schritt-4.md`; Querschnittstabelle im Plan wird dort mit finalem Befund und Testverweisen fortgeschrieben. |
| Betroffene Stellen werden verhaltenerhaltend angepasst | Entscheidungspunkt in Umsetzungsschritt 5/6: Bei Befund kleinster Produktivfix plus Regressionstest; ohne Befund dokumentierte Nichtmaßnahme. |
| Debug- und Release-Build fehlerfrei | Pflichtläufe 2 und 3. |
| Volle Testsuite grün; instabile Tests einzeln wiederholt/berichtet; keine Deaktivierung/Abschwächung | Pflichtlauf 16 sowie bei Bedarf dokumentierte Einzelwiederholungen; keine Teständerung zur Abschwächung. |
| CI-äquivalenter lokaler Lauf der Pflicht-Jobs fehlerfrei und im Abnahmebericht belegt | Pflichtläufe 1, 4–15 mit lauffrisch isolierten Test-/Coverage-Artefakten; Ergebnisse in `ef-core-11-verhalten-schritt-4.md` und später `test-results.md`. |
| Wiederherstellung eines Alt-Backups durch Tests gegen echtes SQLite belegt | 54 vorhandene `VideoWebPlayerBackupDataTests*` bleiben Teil der vollen Suite; ergänzend `VideoWebPlayerBackupDataTests_CurrentRoundtrip` als vollständiger aktueller Roundtrip und reale SQLite-Persistenzabnahme. |
| Mutationsprobe zu eindeutigen Indizes, Fremdschlüsseln und Löschverhalten dokumentiert; Tests laufen gegen echtes SQLite und schlagen bei Veränderung fehl | Drei geplante Proben in `ProgramRuleCursorConfiguration`, `TvSenderUserAccessConfiguration`, `ProgramClipGroupItemConfiguration`; gefilterte SQLite-Testbefehle, Fehlschlag-/Revert-Nachweise in der Themen-Dokumentation. |
| Bestehende Datenbank aus dem Stand vor der Migration startet unter .NET 11 ohne Datenverlust weiter, einschließlich ausstehender Migrationen und Datenbank-Prüfung beim Hochfahren | `WebApplicationExtensionsTests_MigrateDatabase.MigrateDatabase_PreMigrationDatabase_AppliesPendingMigrationPreservesDataAndLogsNoModelWarning` über die echte `MigrateDatabase()`-Schicht. |
| Persistenzbezogene reale End-to-End-Abnahme trotz fehlender UI-Änderung | Die beiden Pflichtszenarien in „E2E-Tests“: Backup-Roundtrip und Startmigration gegen echtes SQLite. |
| Scope-Ausschlüsse eingehalten | Bestätigte Ausschlusstabelle; keine Schritt-5-/Serilog-Prüfung, keine Linux-Claims, keine Testabschwächung, keine fachliche Verhaltensänderung. |

## Akzeptanzszenarien

Es werden keine neuen Wartesituationen, asynchronen Benutzerprozesse oder externen Schnittstellen eingeführt. Der vorhandene Restore-Job-/Middleware-Ablauf bleibt unverändert; die Tests rufen `ReadFromAsync` direkt und deterministisch mit CancellationToken auf. Die folgenden Szenarien beschreiben die vollständige Systemwirkung vom Auslöser bis zum prüfbaren Ergebnis.

| # | Szenario | Auslöser | Ausgangszustand | Schritte | Sichtbare Wirkung | Nachweis |
|---|----------|----------|-----------------|----------|-------------------|----------|
| 1 | Happy Path Startmigration: bestehende Datenbank wird unter .NET 11 aktualisiert | Test ruft die echte Produktivmethode `app.MigrateDatabase()` auf | SQLite-Datenbank steht auf `20261028185914_AddProgramRuleValidity`; `Setups.TvSenderOnAir` fehlt noch; markante `TVChannel`/`ProgramRule`-Alt-Daten existieren | Vorgängerstand migrieren → Alt-Daten seeden → ersten Kontext schließen → minimales WebApplication-Service-Setup aufbauen → `MigrateDatabase()` ausführen → frischen Kontext lesen | Letzte Migration ist angewendet, `TvSenderOnAir` ist mit Default `true` vorhanden, Alt-Daten sind unverändert, keine EF-Modellwarnung | `WebApplicationExtensionsTests_MigrateDatabase` grün; Testbefehl und Ergebnis in Themen-Dokumentation |
| 2 | Happy Path Backup-Roundtrip: aktuelles vollständiges Archiv wird wiederhergestellt | `WriteToAsync` gefolgt von `ReadFromAsync` auf echtem SQLite | Repräsentative aktuelle Datenbank mit Setup, Medien-, TV-Sender- und typträchtigen Werten; kein Binärfixture | Repräsentative Daten seeden → vollständiges Archiv schreiben → Tabellenabdeckung prüfen → Archiv in dieselbe SQLite-Datenbank restoren → Bestand und Werte prüfen | Alle exportierten Tabellen sind wiederhergestellt; repräsentative Werte und Beziehungen bleiben erhalten; keine FK-/Validierungsverletzung | `VideoWebPlayerBackupDataTests_CurrentRoundtrip` grün; 54 Alt-Backup-Tests bleiben zusätzlich grün |
| 3 | Alt-Backup-Wiederherstellung aus vor migratorischem Format | `ReadFromAsync` mit archivseitig zurückgeschriebenem Alt-Archiv | Alt-Archiv ohne jeweils später eingeführte Tabelle/Spalte; keine Binärdatei im Repo | Aktuelles Archiv erzeugen → mit `LegacyBackupArchiveBuilder` gezielt Alt-Stand herstellen → restoren → optionale Defaults/Deduplikation/FK-Check prüfen | Alt-Backup lässt sich vollständig wiederherstellen; fehlende neue Objekte werden als optional behandelt oder mit fachlichem Default ergänzt | 54 vorhandene Backup-Regressionstests gegen echtes SQLite in voller Suite |
| 4 | Negative Sicherheitsprobe: abgesicherte Constraint-Stelle ist verändert | Entwickler mutiert temporär genau eine Konfiguration | Produktivstand grün; Tests unverändert | Eine Mutation anwenden → zugehörigen SQLite-Test gefiltert ausführen → Fehlschlag dokumentieren → Mutation exakt zurücknehmen → Test erneut ausführen | Der Test schlägt mutiert nachweislich fehl und ist nach Rücknahme wieder grün; finaler Diff enthält keine Mutation | Drei dokumentierte Mutationsproben in `ef-core-11-verhalten-schritt-4.md` |
| 5 | Verifikationsabschluss ohne Benutzerflussänderung | Entwickler führt lokale Pflichtläufe aus | Finaler Branchstand mit neuen Tests und Dokumentation, ohne veränderte UI | Lauffrisch isoliertes Artefakt-Wurzelverzeichnis festlegen → Builds, Format, Security, statische Analyse, Release-Lanes, Flaky-Retry bei Bedarf, berichtende Flaky-Analyse, volle Debug-Suite, Toolchecks und Publishes ausführen → Artefakte nach der Auswertung entfernen | Nachweisbericht enthält erfolgreiche Befehle/Exit-Codes und eindeutig diesem Lauf zugeordnete Coverage-/TRX-Nachweise; kein Linux-Lauf wird behauptet; keine Tests deaktiviert | Pflichtlauf-Tabelle in Themen-Dokumentation und später `test-results.md` |

## Offene Punkte

Keine.
