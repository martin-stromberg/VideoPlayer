# Detail: Testinfrastruktur, EF-/SQLite-/native Abhängigkeiten

## Testinfrastruktur

### Projekte und Frameworks

- `VideoWebPlayer.Tests` (204 Dateien im Projektverzeichnis, davon u. a. Unterordner `ClientLibrary/` mit 12 Client-Testdateien, `Controllers/`, `Components/`): xunit.v3 in der 4.x-Linie über `xunit.v3.mtp-off` 4.0.4 (VSTest-Weg, Microsoft.Testing.Platform deaktiviert) + `xunit.runner.visualstudio` 4.0.2, `Microsoft.NET.Test.Sdk` 18.12.0, `Moq` 4.21.0, `bunit` 2.15.2, `Microsoft.AspNetCore.Mvc.Testing` 10.0.15, `Microsoft.Playwright` 1.65.1, `coverlet.collector` 10.1.1, `Microsoft.EntityFrameworkCore.InMemory` **und** `Microsoft.EntityFrameworkCore.Sqlite` 10.0.15, `SQLitePCLRaw.lib.e_sqlite3` 3.53.3. Migration auf xunit.v3-4.x zuletzt in PR #409 (Commit `59dee0a`, unser Prüfstand), dokumentiert in `changes.log` (2026-12-09).
- `tools/MarkdownLinkCheck.Tests`: gleiche xunit.v3-4.x-Konstellation ohne Moq/bunit/Playwright.

### Lane-Trennung (Konvention: `docs/help/stabilitaet/os-interface-tests.md`)

Zwei Achsen: `Category=E2E` und `Category=OsInterface`.

- **Reguläre/deterministische Lane** (`--filter "Category!=E2E&Category!=OsInterface"`): blockierend in der CI, speist das 70-%-Coverage-Gate. Keine echten Browser, Prozesse, Ports, UDP-Sockets, Junctions, OS-Rechte oder SQLite-Dateibanken.
- **OS-Lane** (`--filter "Category=OsInterface"`): best-effort (`continue-on-error: true` auf Job-Ebene), enthält alle Playwright/Chromium-E2E-Tests (46 Dateien mit Playwright-Bezug im Testprojekt), echte ffmpeg/ffprobe-Prozessstarts, gebundene Ports, SQLite-Dateibanken unter `Path.GetTempPath()` u. a. `E2E ⊆ OsInterface` wird per `FlakyConventionTests` erzwungen.
- Flaky-Handling: `scripts/Retry-FlakyTests.ps1` (genau ein Wiederholungslauf gefiltert auf Flaky-Fehlschläge), `scripts/Analyze-FlakyTestResults.ps1` (TRX-basierte Flake-Statistik, immer Exit 0), `TempDirectoryCleanup`-Hilfsklasse im Testprojekt.
- Playwright-Browserinstallation in der CI: `pwsh VideoWebPlayer.Tests/bin/Release/net10.0/playwright.ps1 install --with-deps chromium` (nur OS-Lane).
- README dokumentiert als lokale Testbefehle: `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` und `dotnet test tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj` (ungefiltert).

## EF-Core-/SQLite-Befunde

- `VideoWebPlayer/Data/ApplicationDbContext.cs`: `partial class ApplicationDbContext : IdentityDbContext<ApplicationUser>` (ASP.NET Core Identity auf EF Core), zusätzliche partielle Datei `ApplicationDbContext.PlaylistBackfillMarking.cs`. Registriert die benutzerdefinierte SQLite-Funktion `lower_invariant` per `SqliteConnection.CreateFunction` (`Microsoft.Data.Sqlite`), wenn relational.
- Provider: `Microsoft.EntityFrameworkCore.Sqlite` 10.0.15 in Produktivcode und Tests; `Microsoft.EntityFrameworkCore.InMemory` 10.0.15 nur in Tests. AGENTS.md verlangt ausdrücklich, dass Tests zu Unique-Indizes/Fremdschlüsseln/Löschverhalten gegen echtes SQLite laufen — beide Provider sind daher update-relevant.
- Migrationen: 87 Migrationen unter `VideoWebPlayer/Migrations/` (InitialCreate 2025-08-10 bis zuletzt u. a. `AddProgramScheduleAgeWindows`, `AddMediaSourceHiddenInMenu`, `AddSetupsSingleRowIndex`), plus `ApplicationDbContextModelSnapshot.cs`. AGENTS.md warnt vor Snapshot-Konflikten bei parallelen Migrationen und verlangt eine EF-Migration samt Backup-Regressionspflege (`VideoWebPlayerBackupData`, `OptionalRestoreTables`/`OptionalRestoreColumns`) bei neuen Tabellen/Spalten.
- `VideoWebPlayer/Services/Backups/VideoWebPlayerBackupData.cs` + `VideoWebPlayerBackupDataFactory.cs`: Backup-/Restore-Implementierung auf Basis von `msTools.Backup` (`IBackupDataSource`-Registrierung in `ServiceCollectionExtensions.cs`).

## Native / plattformspezifische Abhängigkeiten

- `SkiaSharp` 4.158.0 + `SkiaSharp.NativeAssets.Linux.NoDependencies` 4.158.0 (direkt), transitiv `SkiaSharp.NativeAssets.Win32`/`macOS`. AGENTS.md nennt ausdrücklich einen früheren **Release-Build-Bruch durch `SixLabors.ImageSharp` 4.x** bzw. behandelt native Pakete als CI-/Release-sensibel; die Verpackung erfolgt je RID (`release-win-x64.zip`, `release-linux-x64.zip`).
- `SQLitePCLRaw.lib.e_sqlite3` 3.53.3 (native e_sqlite3-Bibliothek) direkt in `VideoWebPlayer` und `VideoWebPlayer.Tests` — Version bewusst direkt gepinnt, transitiv wäre sonst das ältere `SQLitePCLRaw.bundle_e_sqlite3` 2.1.13 im Spiel (Outdated-Scan zeigt 3.0.5 als neueste Bundle-Version; Versionsverhältnis lib vs. bundle ist bei der Bewertung zu beachten).
- Playwright/Chromium nur Testseite.

## Sonstige paketbezogene Laufzeitbereiche (Querverweise)

- ASP.NET Core Identity + JWT: `Microsoft.AspNetCore.Identity.EntityFrameworkCore`/`Microsoft.Extensions.Identity.Core` (beide aktuell mit Advisories belegt) und `Microsoft.AspNetCore.Authentication.JwtBearer`/`System.IdentityModel.Tokens.Jwt` — Geräte-Pairing/Token-Erneuerung (siehe umfangreiche `ClientLibrary`-Tests zu Sessions/Renewal).
- Serilog-Pipeline: `Serilog.AspNetCore` 10.0.0 + Sinks; Versionslinie ist an die ASP.NET-Core-Hauptversion gekoppelt (10.x ↔ net10).
- Update-/Backup-Funktionen laufen über die internen Pre-release-Pakete `msTools.Updater`/`msTools.Backup` (siehe [pakete.md](pakete.md)).
