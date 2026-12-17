# Übersetzte Anforderung: Datenbankverhalten und Backup-Wiederherstellung unter EF Core 11 verifizieren (Schritt 4)

## Anforderungstyp

`Feature-Wunsch` (Verifikations- und Anpassungsschritt; kein beobachtetes Fehlverhalten beschrieben).

## Fachliche Zusammenfassung

Nach der in Schritt 2 erfolgten Umstellung auf `net11.0` mit `Microsoft.EntityFrameworkCore.Sqlite`/`Design` `11.0.1` ist das Datenbankverhalten bestehender Installationen unter EF Core 11 zu verifizieren. Die für den SQLite-Provider relevanten Verhaltensänderungen von EF Core 11 werden themenweise geprüft (Abfrageübersetzung, Standardwerte, Löschverhalten, Indizes, benutzerdefinierte Datenbankfunktionen), betroffene Stellen werden verhaltenerhaltend angepasst, und das Ergebnis wird je Thema dokumentiert. Unabhängig davon ist nachzuweisen, dass sich ein Alt-Backup aus dem Stand vor der Migration vollständig wiederherstellen lässt, dass die bestehenden Tests zu eindeutigen Indizes, Fremdschlüsseln und Löschverhalten weiterhin gegen echtes SQLite laufen und greifen (Gegenprobe durch kurzzeitiges Verändern der abgesicherten Stelle), und dass eine bestehende Datenbank aus dem Stand vor der Migration beim Start unter .NET 11 ohne Datenverlust weiterläuft.

## Fachlicher Scope

- **Verarbeitungseinheit:** Die EF-Core-/SQLite-basierte Datenhaltung einer bestehenden Installation: die `ApplicationDbContext`-Datenbank (Schema, Indizes, Fremdschlüssel, Löschverhalten, Standardwerte, benutzerdefinierte Funktionen), der Datenbankpfad beim Anwendungsstart sowie Datensicherungs-Archive im Format vor der Migration (Wiederherstellung über die Backup-Datenstruktur).
- **Auslösende Ereignisse:**
  - Ausführung des Schritts durch Entwicklung (manuell, lokal); die CI-Workflows werden durch Schritt-Branches nicht ausgelöst, ihre Wirkung wird lokal nachgestellt.
  - Laufzeit-Auslöser, deren Verhalten geprüft wird: Anwendungsstart (`Program.cs` → `app.MigrateDatabase()` → `db.Database.Migrate()` in `WebApplicationExtensions`) sowie die Wiederherstellung eines Datensicherungs-Archivs.
- **Erwartete Wirkung:**
  - Je geprüftem Thema liegt ein dokumentierter Befund vor: betroffen ja/nein und ggf. die Maßnahme, die das bisherige Verhalten erhält.
  - Build in Debug und Release fehlerfrei, volle Testsuite grün (bekannt instabile Tests einzeln wiederholt und berichtet, kein Test deaktiviert oder abgeschwächt).
  - Der CI-äquivalente Lauf der Pflicht-Jobs der PR-CI nach `staging` ist lokal fehlerfrei und im Abnahmebericht belegt.
  - Die Wiederherstellung eines Alt-Backups ist durch Tests gegen echtes SQLite belegt.
  - Die Gegenprobe der Tests zu eindeutigen Indizes, Fremdschlüsseln und Löschverhalten ist dokumentiert: Die Tests laufen gegen echtes SQLite und schlagen fehl, wenn die abgesicherte Stelle verändert wird.
  - Eine bestehende Datenbank aus dem Stand vor der Migration startet unter .NET 11 ohne Datenverlust weiter, einschließlich Anwenden ausstehender Migrationen und der Datenbank-Prüfung beim Hochfahren.
- **Umgang mit fehlenden Objekten:**
  - Modelländernde Anpassung: Migration erzeugen; neue Tabellen oder Spalten in `VideoWebPlayerBackupData` als optional wiederherstellbar eintragen (`OptionalRestoreTables` bzw. `OptionalRestoreColumns`) und Regressionstest gegen echtes SQLite ergänzen, der ein Alt-Backup ohne sie wiederherstellt. Entsteht keine Modelländerung, wird keine Migration erzeugt; die Begründung steht in der Themen-Dokumentation.
  - Alt-Backup-Prüfartefakt: über das vorhandene Muster `LegacyBackupArchiveBuilder` erzeugen (Annahme, siehe Offene Fragen).
  - Bestehende Datenbank im Stand vor der Migration für den Startnachweis: als Prüfdatenbank auf einem älteren Migrationsstand erzeugen und dann die ausstehenden Migrationen anwenden lassen (Annahme zum Nachweisweg, siehe Offene Fragen).
- **Scope-Ausschlüsse:**
  - Kein eigenständiger Modellvergleich gegen die letzte Migration: Der Abgleich des Datenmodells mit der letzten Migration ist bereits mit der Umstellung des Zielframeworks (Schritt 2) erfolgt. Eine Migration entsteht hier nur als Folge einer verhaltenerhaltenden Anpassung.
  - Verhaltensänderungen außerhalb der Datenhaltung (Anmeldung, Berechtigungen, Oberfläche, ASP.NET Core 11, Identity, JWT, `Microsoft.Extensions`) gehören zu Schritt 5 und sind hier nicht zu prüfen.
  - Logging-Verhalten (`Serilog`) wurde in Schritt 3 abgenommen und ist nicht Gegenstand.
  - Keine Läufe der CI auf Linux-Runnern als Teil der Abnahme; diese folgen erst mit dem PR des fertigen Projekt-Branches nach `staging` nach Abschluss des Gesamtprojekts.
  - Keine fachlichen Verhaltensänderungen; Anpassungen erfolgen ausschließlich verhaltenerhaltend.
  - Keine Deaktivierung oder Abschwächung von Tests, insbesondere nicht der drei bekannt instabilen Tests (Off-Air-Bild bei Live-TV, Live-TV-Clipblock-Zeile, Sendeplan-Clipfüllblock).
  - Keine Linux-Abnahme (lokal nicht verfügbar).

## Betroffene Klassen und Komponenten

**Datenmodell und EF-Konfiguration:**

- `VideoWebPlayer/Data/ApplicationDbContext.cs` und `VideoWebPlayer/Data/ApplicationDbContext.PlaylistBackfillMarking.cs`
- `VideoWebPlayer/Data/Configurations/` (43 `IEntityTypeConfiguration`-Klassen; Standardwerte, `DeleteBehavior`, Indizes)
- `VideoWebPlayer/Data/AppDbFunctions.cs` (benutzerdefinierte SQLite-Funktion `lower_invariant` per `[DbFunction]`/`HasDbFunction` in `OnModelCreating`, Zeile ~761, sowie `SqliteConnection.CreateFunction` im `ApplicationDbContext`-Konstruktor)
- `VideoWebPlayer/Controllers/ItemsController.cs` (Aufrufstelle `AppDbFunctions.LowerInvariant` in `EF.Functions.Like`, Zeile ~233)
- `VideoWebPlayer/Migrations/` und `VideoWebPlayer/Migrations/ApplicationDbContextModelSnapshot.cs` (nur bei neuer Migration; Stand: 87 Migrationen, letzte `20261108204836_AddSetupTvSenderOnAir`, Snapshot-`ProductVersion` `10.0.12`)

**Anwendungsstart:**

- `VideoWebPlayer/Program.cs` (`app.MigrateDatabase()`, Zeile 43)
- `VideoWebPlayer/Extensions/WebApplicationExtensions.cs` (`MigrateDatabase` → `db.Database.Migrate()`)

**Backup und Wiederherstellung:**

- `VideoWebPlayer/Services/Backups/VideoWebPlayerBackupData.cs` (`OptionalRestoreTables`, `OptionalRestoreColumns`, `CurrentSchemaVersion`)
- `VideoWebPlayer/Services/Backups/VideoWebPlayerBackupDataFactory.cs`, `VideoWebPlayer/Services/Backups/VideoWebPlayerBackupDataSource.cs`
- Wiederherstellungspfad über `msTools.Backup` (`UseBackups` in `WebApplicationExtensions`, `RestoreInProgressMiddleware`, `RestoreBackupJobService`)

**Tests:**

- `VideoWebPlayer.Tests/Services/Backups/LegacyBackupArchiveBuilder.cs` und `VideoWebPlayer.Tests/Services/Backups/VideoWebPlayerBackupDataTests*.cs` (15 Alt-Backup-Regressionstests gegen SQLite)
- SQLite-Tests zu eindeutigen Indizes, Fremdschlüsseln und Löschverhalten, u. a. `ProgramRuleCursorUniquenessTests.cs`, `SetupsSingleRowMigrationTests.cs`, `ProgramRuleCursorNullStrandKeyMigrationTests.cs`, `ApplicationDbContextTests.cs`, `ProgramClipGroupTests.cs`, `TvSenderUserAccessTests.cs`, `PlaylistServiceTests_*`
- Ggf. neuer Test für den Start einer bestehenden Datenbank (ausstehende Migrationen anwenden, Datenbestand erhalten)

**CI und Dokumentation:**

- `.github/workflows/pr-staging-ci.yml` (Pflicht-Jobs: `static-checks` mit Formatprüfung, Sicherheitsprüfung und statischer Analyse; `build-and-test`; `os-interface-tests`; Abschluss-Gate `ci-gate`) sowie die Publish-Befehle für `win-x64` und `linux-x64` für den lokalen CI-äquivalenten Lauf
- Themen-Dokumentation der EF-Core-11-Prüfung (Ablageort offen, siehe Offene Fragen)
- `docs/help/`, `README.md`, `docs/RELEASE_NOTES.md` nur bei Bedarf (verhaltenerhaltende Wartung voraussichtlich ohne Dokuänderung)

## Implementierungsansatz

- **Themenprüfung:** Die offiziellen EF-Core-11-Quellen (Breaking Changes bzw. „What's New", soweit für den SQLite-Provider relevant) je Thema sichten: Abfrageübersetzung, Standardwerte, Löschverhalten, Indizes, benutzerdefinierte Datenbankfunktionen. Befund je Thema dokumentieren: betroffen ja/nein, Maßnahme. Annahme: Als Quelle dienen die offiziellen Microsoft-EF-Core-Dokumente zur Version 11; die Auswahl der tatsächlich relevanten Änderungen ist Teil der Prüfung.
- **Abfrageübersetzung:** Übersetzung und Ergebnis der relevanten LINQ-Abfragen unter EF Core 11 prüfen, insbesondere den `lower_invariant`-Pfad in `ItemsController` (`EF.Functions.Like` mit benutzerdefinierter Funktion).
- **Standardwerte, Indizes, Löschverhalten:** Die Konfigurationen unter `Data/Configurations/` gegen das dokumentierte Verhalten von EF Core 11 prüfen; betroffene Stellen verhaltenerhaltend anpassen.
- **Benutzerdefinierte Datenbankfunktionen:** Die doppelte Registrierung von `lower_invariant` (`HasDbFunction` im Modell plus `CreateFunction` auf der `SqliteConnection` im Kontext-Konstruktor) unter EF Core 11 verifizieren.
- **Alt-Backup-Nachweis:** Test gegen echtes SQLite, der ein Backup im Format vor der Migration vollständig wiederherstellt. Annahme: Erzeugung über das vorhandene Muster `LegacyBackupArchiveBuilder` (15 vorhandene `VideoWebPlayerBackupDataTests_*`-Dateien bilden dieses Muster bereits ab); ob zusätzlich ein reales Archiv aus einer `net10.0`-Installation nötig ist, siehe Offene Fragen.
- **Gegenprobe:** Die abgesicherte Stelle (z. B. Unique-Index, Fremdschlüssel, Löschverhalten) kurz verändern und zeigen, dass der zugehörige SQLite-Test fehlschlägt; die Veränderung wird nicht committet, das Ergebnis wird dokumentiert. Umfang siehe Offene Fragen.
- **Bestandsdatenbank-Start:** Eine Datenbank im Stand vor der Migration unter .NET 11 starten bzw. `MigrateDatabase()`/`Database.Migrate()` darauf anwenden und den Erhalt der Daten prüfen (ausstehende Migrationen werden angewendet, Datenbank-Prüfung beim Hochfahren erfolgt). Annahme zum Begriff „Datenbank-Prüfung", siehe Offene Fragen.
- **Migration nur bei Modelländerung:** Migration erzeugen, neue Tabellen/Spalten in `OptionalRestoreTables`/`OptionalRestoreColumns` eintragen, Alt-Backup-Regressionstest gegen echtes SQLite ergänzen. Schritte mit Migration werden nacheinander gemergt; wer später mergt (hier ggf. gegenüber Schritt 5), erzeugt die Migration nach dem Rebase neu, statt Snapshot-Konflikte in `ApplicationDbContextModelSnapshot.cs` von Hand zu lösen.
- **CI-äquivalenter Lauf:** Die Befehlsfolgen der Pflicht-Jobs (Formatprüfung, Sicherheitsprüfung, statische Analyse, Testbuild, reguläre Tests mit Abdeckungsbericht und Schwelle, OS-Schnittstellentests mit Browserinstallation) und die Publish-Befehle für Windows und Linux lokal mit dem gepinnten SDK (`global.json`, `11.0.101`) ausführen; Befehle, Exit-Codes und Ergebnisse im Abnahmebericht festhalten.
- **Git-Verlauf:** Änderungen außerhalb des Auftrags in eigenen Commits (Präfix `step:` bei unfertigen Zwischenständen) und im Handover nennen.

## Konfiguration

Keine. Der Schritt ist eine verhaltenerhaltende Verifikation ohne neue Einstellungsebene.

## Offene Fragen

1. **Ablageort der Themen-Dokumentation:** Die Anforderung verlangt eine Dokumentation je geprüftem Thema (betroffen ja/nein, Maßnahme), nennt aber keinen Ort. Annahme: dauerhaftes Projektartefakt unter `docs/projects/task/issue-398-...-net-11-migration-microsoft-pak/` analog `serilog-paketmatrix-schritt-3.md` aus Schritt 3.
2. **Alt-Backup-Artefakt:** Genügt das bestehende `LegacyBackupArchiveBuilder`-Muster (ein aktuelles Backup wird archivseitig auf den Alt-Stand zurückgeschrieben), oder ist zusätzlich ein reales Archiv aus einer `net10.0`-Installation für den Wiederherstellungsnachweis erforderlich? Annahme: das vorhandene Muster genügt, solange das Archiv den Stand vor der Migration getreulich abbildet.
3. **„Datenbank-Prüfung beim Hochfahren":** Im Code existiert mit `MigrateDatabase()` nur `db.Database.Migrate()` beim Start; eine explizite Modell-Drift-Prüfung (z. B. Abbruch bei ausstehenden Modelländerungen) ist nicht vorhanden. Annahme: Mit „Datenbank-Prüfung" ist das vorhandene Startverhalten gemeint (Anwenden ausstehender Migrationen samt dabei greifender EF-Core-11-Prüfungen, etwa `PendingModelChangesWarning`), keine neue zu bauende Prüfung.
4. **Umfang der Gegenprobe:** Ist die Veränderungs-Gegenprobe für jeden einzelnen Test zu eindeutigen Indizes, Fremdschlüsseln und Löschverhalten gefordert oder für mindestens einen repräsentativen Test je Thema? Annahme: mindestens einer je Thema.
5. **Startnachweis-Umfang:** Genügt ein automatisierter Test (Datenbank auf älterem Migrationsstand, dann `Migrate()` samt Datenbestandsprüfung), oder ist zusätzlich ein realer Anwendungsstart gegen eine solche Datenbank gefordert? Annahme: automatisierter Test genügt, da der Startpfad über `MigrateDatabase()` identisch ist.
6. **Dokumentationsdatei:** Die Datei `docs/features.md`, auf die die Übersetzungsanleitung verweist, existiert im Repository nicht (Befund bereits in Schritt 2). Der Bezug auf vergleichbare Features wurde deshalb nicht hergestellt.
