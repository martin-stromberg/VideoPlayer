# Bestandsaufnahme: .NET-11-Migration (Microsoft-Stacks 11.0.x, TFM net11.0)

Die Bestandsaufnahme erfasst die technischen Fakten für die Migration der Solution `VideoPlayer.sln` von `net10.0` auf `net11.0` (Issue #398). Sie bewertet nichts und trifft keine Entscheidungen. Grundlage ist `requirement.md` in diesem Ordner.

Abweichung vom Skill-Text: Der Skill nennt `docs/features/{branchname}/`. Der Auftrag nennt `docs/projects/task/issue-398-.../`. Dem Auftrag wurde gefolgt, daher liegen alle Dateien in diesem Ordner.

## Zusammenfassung

- Solution: 6 Projekte, alle `net10.0` (`<TargetFramework>`, kein `<TargetFrameworks>`): `VideoWebPlayer`, `VideoWebPlayer.Client`, `VideoWebPlayer.Tests`, `tools/MarkdownLinkCheck`, `tools/MarkdownLinkCheck.Tests`, `tools/SecretScan`. Details: [Paketinventar](inventory/packages.md).
- Direkte Microsoft-Paketreferenzen der Anforderung: 13 Einträge, alle auf `10.0.15` (6 in `VideoWebPlayer`, 3 in `VideoWebPlayer.Client`, 4 in `VideoWebPlayer.Tests`). Serilog: `Serilog.AspNetCore` `10.0.0`, `Serilog.Settings.Configuration` `10.0.1`, Sinks `Console` `6.1.1` und `File` `7.0.0`. msTools: `msTools.Backup` `1.1.0-RC.4`, `msTools.Updater` `0.11.0-rc.6`.
- Keine `global.json`. SDK-Pinning: 9 Stellen `dotnet-version: '10.0.x'` mit `actions/setup-dotnet@v6` in 5 Dateien (1 Composite Action, 4 Workflows). Details: [SDK-Pinning](inventory/sdk-pinning.md).
- Hart codierte `net10.0`-Pfade in CI: Playwright-Install in `staging-ci.yml:193` und `pr-staging-ci.yml:216`. Vollständige Fundstellenliste (Code, Doku, Migrationen, Historie): [net10-Fundstellen](inventory/net10-fundstellen.md).
- Auffällig in Altbestand: `build_script.bat` verweist auf ein MAUI-Projekt mit `net9.0-android` (Pfad außerhalb des Repos). Details in [SDK-Pinning](inventory/sdk-pinning.md).
- EF Core: 87 Migrationen in `VideoWebPlayer/Migrations/`, letzte `20261108204836_AddSetupTvSenderOnAir.cs`. Snapshot `VideoWebPlayer/Migrations/ApplicationDbContextModelSnapshot.cs` (ProductVersion `10.0.12`). SQLite-Provider. Details: [EF Core und Backup](inventory/ef-core-und-backup.md).
- `VideoWebPlayerBackupData` (`VideoWebPlayer/Services/Backups/VideoWebPlayerBackupData.cs`): `OptionalRestoreTables` (Zeilen 23-49), `OptionalRestoreColumns` (Zeilen 51-127), `CurrentSchemaVersion = 1`. Details: [EF Core und Backup](inventory/ef-core-und-backup.md).
- Serilog: `Program.cs:26-29` initialisiert Serilog aus der Konfiguration. Nur `appsettings.json` enthält `Using`, `WriteTo` und `Enrich`. Development und Production überschreiben nur `MinimumLevel`. Details: [Serilog](inventory/serilog.md).
- Dokumentation mit .NET-Versionsangaben: `README.md` (Zeilen 7 und 56), `docs/GUIDE_Installation.md` (Zeile 12), `docs/RELEASE_NOTES.md` (Zeilen 61 und 232, historische Einträge), `.githooks/pre-push:56`. `docs/help/` enthält keine .NET-Versionsangabe. Vollständige Liste: [net10-Fundstellen](inventory/net10-fundstellen.md), Abschnitt C.
- Skills mit Bezug zur Migration (nur Verweis, nicht zusammengefasst): `.github/skills/dotnet-upgrade/SKILL.md`, `.github/skills/ef-core/SKILL.md`, `.github/skills/ANWEISUNGEN.md`.

### Test-Ausgangszustand

Ausführliche Nachweise: [Tests](inventory/tests.md) und Logs unter [inventory/test-results/](inventory/test-results/).

- Build: Debug mit wörtlichem `-p:TreatWarningsAsErrors=true` schlägt im Restore fehl (NU1902/NU1903 als Fehler). Mit CI-äquivalenten `WarningsNotAsErrors` und Release-Build: 0 Fehler.
- Suite ohne E2E und OsInterface: 2578 bestanden, 0 fehlgeschlagen, 0 übersprungen.
- E2E: 296 bestanden, 1 fehlgeschlagen, 1 übersprungen (bewusst deaktiviert).
- OsInterface: 429 bestanden, 2 fehlgeschlagen, 2 übersprungen.
- Tool-Tests `MarkdownLinkCheck.Tests`: 6 bestanden.
- Die 3 Fehlschläge aus E2E und OsInterface traten im Ausgangslauf auf und bestanden im Einzellauf. Ursache nicht untersucht. Zuordnung als vorhandener Fehler ist nur mit Fehlerbild-Nachweis aus dem Ausgangslauf belegt: für `TvSenderOnAirE2ETests` (Meldung in `e2e.trx`). Für die beiden OsInterface-Tests ist die Fehlermeldung im TRX vorhanden, aber nicht ausgewertet.

## Details

- [Paketinventar je Projekt](inventory/packages.md)
- [SDK-Pinning und Build-Umgebung](inventory/sdk-pinning.md)
- [Fundstellen net10.0 / 10.0.x](inventory/net10-fundstellen.md)
- [EF-Core-Migrationen, Datenkontext und Backup-Datenstruktur](inventory/ef-core-und-backup.md)
- [Serilog-Konfiguration](inventory/serilog.md)
- [Logik-Bestandteile](inventory/logic.md)
- [Tests (Ausgangszustand)](inventory/tests.md)

Nicht erstellt, da für die technische Anforderung nicht einschlägig: Modelle (Domänenmodell), Enums, Interfaces. Querschnitt-Analyse (`inventory/querschnitt.md`): entfällt, da die Anforderung keine projektweite Konvention (URL, Auth-Schema, Serialisierung) ändert.

## Hinweise

- Alle Fundstellen sind mit `git grep` oder `git show HEAD:` belegt. Ausgeschlossen: `.softwareschmiede-scm-exchange/` (Agenten-Austauschdateien, nicht getrackt).
- `issue.md` im Projektwurzel ist per `.gitignore:386` ignoriert und enthält die Issue-Beschreibung mit net10/net11-Verweisen.
- `.claude/` (untracked) wurde nicht verändert.
