# Bestandsaufnahme: Tests und Test-Ausgangszustand

## Test-Ausgangszustand vor der Umsetzung

- Zeitpunkt (mit Zeitzone): Lauf begonnen am 2026-12-18 zwischen ca. 07:45 und 07:52 +01:00, Ergebnisdatei geschrieben um 2026-12-18 07:59:01 +01:00.
- Branch: `task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-6-auslieferung`
- Commit-ID: `1a2a68b0ea3391e95e7b35de234c5783c48539b4`
- Uncommittete Änderungen beim Start des Laufs: keine Produktiv- oder Testcodeänderungen; nur das neue Feature-Verzeichnis dieses Schritts (`requirement.md`, `todo.md`) sowie nicht versionskontrollierte Verifikationsartefakte unter `artifacts/schritt6/`. Der fremde Ordner des Schritt-1-Feature-Verzeichnisses war ebenfalls untracked und wurde nicht gelesen, verändert oder eingeschlossen.
- Wichtige Verlaufstransparenz: Während/nach diesem bereits gestarteten Baseline-Lauf wurde der neue Restore-E2E-Test in `VideoWebPlayer.Tests/BackupUploadE2ETests.cs` vorbereitet. Die Baseline-Testassembly war zu diesem Zeitpunkt bereits kompiliert und enthielt diesen neuen Test daher nicht. Die Baseline bleibt für alle bereits vorhandenen 3070 Tests gültig; sie ist kein Lauf des später hinzugefügten Tests.
- Testumgebung: Windows, Git Bash, .NET SDK `11.0.101`; installierte relevante Runtimes `Microsoft.NETCore.App 10.0.16` und `11.0.1`.
- Ermittelte Testsuiten und Quellen der Testbefehle: `VideoWebPlayer.Tests` gemäß `AGENTS.md` (volle Suite in Debug und Release) sowie `pr-staging-ci.yml` (reguläre Release-Lane ohne E2E/OsInterface mit Coverage; OS-Schnittstellen-Lane separat). Zusätzlich Tool-Testprojekte in der Solution, die von Solution-Builds erfasst werden.

### Testläufe

| Lauf | Befehl inkl. Filter | Arbeitsverzeichnis | Exit-Code | Erfolgreich | Fehlgeschlagen | Übersprungen | Nachweis |
|------|--------------------|--------------------|-----------|-------------|----------------|--------------|----------|
| Inventory-Baseline, vollständige Debug-Suite | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj -c Debug --results-directory artifacts/schritt6/test-results/inventory-baseline --logger 'trx;LogFileName=inventory-baseline.trx' --logger 'console;verbosity=minimal'` | Repository-Wurzel | 0 | 3068 | 0 | 2 | [TRX](test-results/inventory-baseline.trx), [Log](test-results/inventory-baseline-test.log) |

### Nachgewiesene bestehende Testfehler

Keine. Im Ausgangslauf schlug kein Test fehl.

### Testlücken und Ausführungsprobleme

- Zwei Tests wurden mit vorhandenen Skip-Regeln übersprungen:
  - `VideoWebPlayer.Tests.Services.FfmpegToolDownloadServiceTests_Install.Run_OnUnix_SetsExecutableBit` — Unix-spezifisch, unter Windows übersprungen.
  - `VideoWebPlayer.Tests.DevicePlaylistE2ETests_Playback.PairedDevice_ReportsProgressForMovieWithoutCollection_ContinueWatchingListStillLoads` — durch die bestehende Skip-Logik des Tests; kein neuer Ausfall.
- Die Baseline enthält nicht den später hinzugefügten Restore-E2E-Test, weil die Assembly bereits kompiliert war, bevor der Test entstand. Der neue Test muss im Implementierungs-/Verifikationslauf separat und in der finalen Vollsuite nachgewiesen werden.
- Es gab keinen Build-, Setup- oder Infrastrukturfehler im Baseline-Lauf.

## Bestehende relevante Testklassen

### `BackupUploadE2ETests`
Datei: `VideoWebPlayer.Tests/BackupUploadE2ETests.cs`

- `BackupUpload_ValidFile_ShowsProgressAndImportsBackup` — gültiger Upload wird importiert und in Liste/Historie sichtbar.
- `BackupUpload_LargeFile_UsesMultipleChunks` — große Dateien werden in mehreren Chunks übertragen.
- `BackupUpload_Interrupted_ResumesFromServerOffset` — abgebrochene Uploads werden fortgesetzt.
- `BackupUpload_InvalidFile_ShowsError` — ungültige Archive erzeugen eine fachliche Fehlermeldung.
- `BackupUpload_ExceedingLimit_ShowsError` — Upload-Limit wird durchgesetzt.
- `BackupUpload_WhileRunning_DisablesUploadButton` — parallele Uploads werden UI-seitig verhindert.
- `BackupUpload_InterruptedSession_ShowsResumeHint` und `..._CanDiscardResumeHint` — Wiederaufnahmehinweise.
- `BackupUpload_NonJsonErrorResponse_ShowsFriendlyMessage` — nicht JSON-förmige Serverfehler werden verständlich angezeigt.
- `BackupUpload_NavigatingAwayDuringUpload_AbortsWithoutRedirectBack` — Navigation bricht Upload ohne Rücksprung ab.
- `BackupUpload_NonAdmin_SeesNoUploadControl` — Nicht-Admins sehen keinen Upload und erhalten `Nicht autorisiert.`

Vor der Umsetzung fehlte ein E2E-Test, der den Restore-Bestätigungsfluss bis zum erfolgreichen Restore absichert.

### `BackupSettingsServiceTests`
Datei: `VideoWebPlayer.Tests/BackupSettingsServiceTests.cs`

- Service-Tests der Backup-Einstellungen und Aufbewahrungslogik; relevant für die Betriebs-/Restore-Prüfung, aber kein Publish-/Update-Nachweis.

### `BackupsControllerAuthorizationTests`
Datei: `VideoWebPlayer.Tests/BackupsControllerAuthorizationTests.cs`

- serverseitige Autorisierung der Backup-Endpunkte; relevant, weil UI-Sichtbarkeit allein keine Absicherung ist.

### Update- und Release-bezogene Tests

- Tests für `UpdateSettings`/Admin-Update-Status existieren in der Suite, aber kein Test erzeugt die realen Release-ZIPs oder validiert ein GitHub-`update.json` gegen `AutoUpdateGithubSource`.
- `scripts/resolve-release-version.mjs` besitzt eigene JavaScript-Tests nur soweit im Repository vorhanden; der Schritt prüft den Reparaturpfad zusätzlich real durch Paketbau vom Tag.

## Hilfsmethoden

### `BackupUploadE2ETests`
- `CreateValidBackupFileAsync()` — erzeugt über den echten `IBackupDataSource`/`IBackupService` ein gültiges `.bak` und kopiert es in ein Upload-Verzeichnis.
- `SeedAdminAsync()` / `SeedRegularUserAsync()` — legen bestätigte Testbenutzer mit bzw. ohne Admin-Anspruch an.
- `LoginAsync(email, password)` — führt den Browser-Login aus.
- `WaitForInteractivePageAsync()` — wartet auf die interactive Backup-Seite.

### `TempDirectoryCleanup`
Datei: `VideoWebPlayer.Tests/Infrastructure/Testing/TempDirectoryCleanup.cs` bzw. vorhandene Testinfrastruktur

- Löscht temporäre Datenbanken und Verzeichnisse best-effort, ohne Testergebnisse zu verfälschen.
