# Anforderungsübersetzung: Migration auf .NET 11 (Microsoft-Stacks 11.0.x)

## Fachliche Zusammenfassung

Die Solution `VideoPlayer.sln` wird als eigenes Migrationsprojekt vollständig von `net10.0` auf `net11.0` angehoben. Alle direkt referenzierten Microsoft-Pakete (13 `PackageReference`-Einträge der Stacks ASP.NET Core, EF Core, Microsoft.Extensions, Authentication/Identity sowie Testpakete) werden einheitlich auf die 11er-Linie geführt (Zielversion vorläufig `11.0.0`, bzw. neueste 11.0.x-Version, sofern die Kompatibilitätsprüfung dies erfordert). Zusätzlich werden `Serilog.AspNetCore` und `Serilog.Settings.Configuration` auf 11.0.0 geprüfen und bei nachgewiesener Kompatibilität mitgezogen. CI-/Release-Definitionen werden auf das .NET-11-SDK umgestellt, eine `global.json` wird eingeführt. Die Migration umfasst Build, Tests, Publish-Artefakte (`win-x64`, `linux-x64`), Release-Metadaten (`release-metadata.json`, `update.json`), Backup-Wiederherstellung sowie die Dokumentation. Verhalten, Berechtigungen und Datenmodell sollen fachlich unverändert bleiben, sofern nicht durch Breaking Changes erzwungen.

## Fachlicher Scope

- **Verarbeitungseinheit:** Nicht zutreffend im fachlichen Sinn (technische Migration). Betrachtete Einheit ist die Solution `VideoPlayer.sln` mit ihren Projekten und deren Build-, Test- und Release-Pipelines.
- **Auslösende Ereignisse:** Umsetzung durch Entwicklung (manuell, als Migrationslauf); danach automatisch durch CI-Jobs bei PRs nach `staging` und nach Merge sowie beim Release-Workflow.
- **Erwartete Wirkung:** Build, Tests und Publish-Artefakte laufen mit .NET 11 fehlerfrei; Endanwender erhalten lauffähige Releases mit unveränderter Funktion, unveränderten Berechtigungen und funktionierendem Auto-Update (`update.json`) sowie unveränderter Logging-Funktion (Console und File, dokumentierte Mindestlevel).
- **Umgang mit fehlenden Objekten:**
  - `global.json`: erzeugen (SDK-Linie 11.x für lokale Builds und CI).
  - EF-Migration: nur erzeugen, falls die Prüfung eine Schemaänderung ergibt; sonst Begründung dokumentieren.
  - Bestandsdaten (Alt-Backup): wiederverwenden, Wiederherstellung muss mit dem neuen Stand erfolgreich sein.
  - Serilog-Folgepunkt: falls keine nachgewiesene Kompatibilität, als separater Folgepunkt mit Begründung dokumentieren statt zu aktualisieren.
- **Scope-Ausschlüsse:**
  - Keine neuen Funktionen oder fachlichen Verhaltensänderungen über die Migration hinaus.
  - Keine Änderung an serverseitigen Berechtigungen oder sicherheitsrelevantem Verhalten.
  - Kein isolierter Paket-Bump unter `net10.0`.
  - Keine Abschwächung oder Deaktivierung flackernder Tests.
  - Keine Verwendung von `net11.0`-Vorabversionen für Produktiv-Artefakte ohne ausdrückliche Freigabe, soweit die Verfügbarkeit nicht geklärt ist (Annahme, siehe Offene Fragen).
  - Änderungen außerhalb des Migrationsauftrags (z. B. unterwegs gefundene Fehler) werden nicht im selben Commit vermischt, sondern separat ausgewiesen.

## Betroffene Klassen und Komponenten

**Projektdateien (TargetFramework-Umstellung `net10.0` → `net11.0`):**
- `VideoWebPlayer/VideoWebPlayer.csproj`
- `VideoWebPlayer.Client/VideoWebPlayer.Client.csproj`
- `VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj`
- `tools/MarkdownLinkCheck/MarkdownLinkCheck.csproj`
- `tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj`
- `tools/SecretScan/SecretScan.csproj`

**Paketreferenzen (Microsoft-Stacks, auf 11.x anheben):**
- `VideoWebPlayer`: `Microsoft.AspNetCore.Authentication.JwtBearer`, `Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore`, `Microsoft.AspNetCore.Identity.EntityFrameworkCore`, `Microsoft.EntityFrameworkCore.Design`, `Microsoft.EntityFrameworkCore.Sqlite`, `Microsoft.EntityFrameworkCore.Tools`
- `VideoWebPlayer.Client`: `Microsoft.Extensions.Logging.Abstractions`, `Microsoft.Extensions.Http`, `Microsoft.Extensions.Configuration.Abstractions`
- `VideoWebPlayer.Tests`: `Microsoft.AspNetCore.Mvc.Testing`, `Microsoft.EntityFrameworkCore.InMemory`, `Microsoft.EntityFrameworkCore.Sqlite`, `Microsoft.Extensions.Logging.Abstractions`

**Weitere Abhängigkeiten (Kompatibilitätsprüfung, ggf. Aktualisierung):**
- `Serilog.AspNetCore`, `Serilog.Settings.Configuration` (auf 11.0.0 prüfen), Serilog-Sinks
- `msTools.Backup`, `msTools.Updater` (neueste Versionen aus den privaten Repositories)
- `bunit`, `Microsoft.Playwright`, xunit, `SQLitePCLRaw.*`, SkiaSharp

**Logikklassen / Services (Anpassung bei Breaking Changes, Umfang offen):**
- `VideoWebPlayer/Data/ApplicationDbContext.cs` und `VideoWebPlayer/Data/Configurations/*.cs` (EF-Core-Verhalten)
- `VideoWebPlayer/Data/AppDbFunctions.cs`
- Backup-/Restore-Logik inkl. `VideoWebPlayerBackupData` (`OptionalRestoreTables`, `OptionalRestoreColumns`)
- Logging-Konfiguration (Serilog, `appsettings*.json` mit `Using`, `MinimumLevel`, `WriteTo`, `Enrich`)
- Auth-/Identity-Konfiguration (JwtBearer, Identity)

**Interfaces:** Keine Neuanlage erwartet; betroffen nur, falls API-Signaturen der 11er-Pakete sich ändern.

**Enums:** Keine erwartet.

**UI-Komponenten / Controller:** `VideoWebPlayer/Controllers/*.cs` und Blazor-Komponenten in `VideoWebPlayer.Client` nur bei veralteten APIs oder Breaking Changes.

**Build-, CI- und Release-Artefakte:**
- `global.json` (neu)
- `.github/actions/build-and-package/action.yml`
- `.github/actions/security-scan/` (SDK-Pinning prüfen)
- `.github/workflows/security-scan.yml`
- `.github/workflows/staging-ci.yml` (inkl. Playwright-Installationspfade auf `net11.0`)
- `.github/workflows/pr-staging-ci.yml` (inkl. Playwright-Installationspfade)
- `.github/workflows/release.yml`
- `.github/workflows/review-nuget-weekly.yml` und übrige Workflows auf hart codierte `net10.0`/`10.0.x`-Angaben prüfen

**Tests:**
- Volle Testsuite `VideoWebPlayer.Tests` (inkl. Playwright-Tests)
- Constraint- und Löschverhaltenstests gegen echtes SQLite (nicht EF InMemory)
- Regressionstest: Wiederherstellung eines Alt-Backups vor der Migration
- Tests für `MarkdownLinkCheck.Tests` und SecretScan-Lauf
- Publish-Verifikation für `win-x64` und `linux-x64` (ZIP, `release-metadata.json`, `update.json`)

**Dokumentation:** `docs/help/`, `README.md`, `docs/RELEASE_NOTES.md`, `docs/STAGING_WORKFLOW.md`, `docs/INSTALL_Server.md`, `docs/GUIDE_Installation.md` und weitere Dateien mit .NET-/SDK-Versionsangaben.

## Implementierungsansatz

1. **Vorbereitung:** Verfügbarkeit des .NET-11-SDK in lokaler Umgebung und in `actions/setup-dotnet@v6` prüfen; TFM-Matrix je Microsoft-Paket belegen (welche Pakete nur `net11.0`, welche zusätzlich ältere TFMs unterstützen).
2. **Pinning:** `global.json` mit 11.0.x-SDK-Linie einführen; CI-Workflows und Action auf dieselbe Linie umstellen.
3. **TFM-Umstellung:** Alle sechs Projekte auf `net11.0`; Build (Debug und Release) gegen Breaking Changes und Analysatorbefunde prüfen.
4. **Paketanhebung:** Microsoft-Pakete einheitlich auf 11.0.x; Serilog-Pakete nach Kompatibilitätsprüfung; msTools/Testwerkzeuge/native Assets prüfen und ggf. zuerst aktualisieren.
5. **Code-Anpassung:** Veraltete APIs und Verhaltensänderungen (ASP.NET Core, EF Core, Microsoft.Extensions, Blazor) gemäß offiziellen Migrationsleitfäden beheben; Änderungen je Thema in eigenen Commits mit Präfix `step:` bzw. thematisch sauber getrennt.
6. **EF Core / Migrationen:** Modellvergleich auf Schemaänderungen prüfen; nur bei tatsächlicher Änderung neue Migration erzeugen (Snapshot-Konflikte beachten, Migration nach Rebase neu erzeugen). Bei neuer Migration: `VideoWebPlayerBackupData`-Eintrag und Regressionstest mit Alt-Backup.
7. **Tests und Verifikation:** `dotnet build VideoPlayer.sln` (Debug und Release), volle Testsuite, Playwright-Flaky-Wiederholungen transparent berichten, Publish für `win-x64` und `linux-x64`.
8. **Abnahme:** Prüfung durch einen anderen Agenten als den Implementierer (Abschnitt 4 der `AGENTS.md`).
9. **Dokumentation:** SDK- und .NET-Versionsangaben in Hilfe, README, Release Notes und CI-Dokumentation aktualisieren.

Abhängigkeiten: Die Migration ist bewusst in einem Lauf zu planen; Schritte mit Migrationen werden nacheinander gemergt (siehe `AGENTS.md`, Abschnitt 3).

## Konfiguration

- **SDK-Pinning:** `global.json` auf Repository-Ebene (eine SDK-Linie für lokale Builds und CI).
- **Serilog:** Konfiguration weiterhin über `appsettings*.json` (`Using`, `MinimumLevel`, `WriteTo`, `Enrich`); Änderungen am Schema sind zu dokumentieren, bei Breaking Changes anzupassen.
- **Fachliche Konfiguration:** Keine neue Konfiguration vorgesehen.

## Offene Fragen

1. Welche der gemeldeten Microsoft-11.0.0-Pakete unterstützen ausschließlich `net11.0`, welche zusätzlich ältere TFMs? Ist die TFM-Matrix paketweise belegt?
2. Ist .NET 11 (SDK 11.0.x) zum Umsetzungszeitpunkt in allen benötigten Build-Umgebungen und in `actions/setup-dotnet@v6` verfügbar? Falls nicht: Welche Alternative ist gewünscht?
3. Wird die Einführung von `global.json` mit der 11.0.x-SDK-Linie bestätigt (Annahme: ja, laut Anwenderhinweis)?
4. Bestätigung, dass der Wechsel von .NET 10 LTS auf .NET 11 STS jetzt gewünscht ist (Anwenderhinweis spricht dafür); oder soll ein frühes 11.0.x-Servicing-Release abgewartet werden?
5. Welche konkreten Breaking Changes aus den Migrationsleitfäden ASP.NET Core 11, EF Core 11 und Microsoft.Extensions gelten für diese Codebasis? (Umsetzungsschritt, Ergebnis vor Abschluss zu dokumentieren.)
6. Sind `msTools.Backup`, `msTools.Updater` und Testwerkzeuge mit `net11.0` freigegeben, oder müssen einzelne zuerst aktualisiert werden? Annahme: neueste Versionen aus den privaten Repositories beziehen.
7. Enthalten die Serilog-11er-Releases Konfigurations-Breaking-Changes für `Using`, `MinimumLevel`, `WriteTo`, `Enrich` oder inkompatible Sink-Versionen? Falls nicht zeitnah klärbar: separater Folgepunkt mit Begründung.
8. Ist eine EF-Migration erforderlich? Annahme: Nein, bis der Modellvergleich das Gegenteil zeigt; Begründung ist dann zu dokumentieren.
9. Sind die Publish-Artefakte (`win-x64`, `linux-x64`) mit den nativen Assets (SkiaSharp, SQLitePCLRaw) auf `net11.0` lauffähig? Verifikation erforderlich.
