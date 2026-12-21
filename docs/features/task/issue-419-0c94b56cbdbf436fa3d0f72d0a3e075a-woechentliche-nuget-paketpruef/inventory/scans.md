# Paketscan-Ausgangslage (Ausführung am 2026-12-21, lokaler Prüfstand)

Ausgeführt auf dem unveränderten Branch-Stand (Commit `35a6fd66` = `origin/staging`), SDK 11.0.101, Windows. Reine Bestandsaufnahme — keine Bewertung. Nachweise: `test-results/scan-*.log`.

## `dotnet restore VideoPlayer.sln`

Exit 0, „Alle Projekte sind für die Wiederherstellung auf dem neuesten Stand." Quellen: nuget.org + lokaler Feed `lib/packages`. Nachweis: [scan-restore.log](test-results/scan-restore.txt).

## `dotnet list VideoPlayer.sln package --vulnerable --include-transitive`

Exit 0, **null Befunde** in allen sechs Projekten („liegen gemäß den aktuellen Quellen keine anfälligen Pakete vor"). Deckt sich mit dem CI-Artefakt `vulnerable-packages-scan` des Wochenlaufs vom 2026-12-21 (Run 50792500030, success). Nachweis: [scan-vulnerable.log](test-results/scan-vulnerable.txt).

## `dotnet list VideoPlayer.sln package --deprecated`

Exit 0, **null Befunde** in allen sechs Projekten. Nachweis: [scan-deprecated.log](test-results/scan-deprecated.txt).

## `dotnet list VideoPlayer.sln package --outdated` (nur direkte Pakete)

Exit 0. Ergebnis:

| Projekt | Paket | Angefordert/Aufgelöst | Neueste |
|---------|-------|----------------------|---------|
| VideoWebPlayer | `msTools.Backup` | 1.1.0-RC.4 | „Nicht in den Quellen gefunden" (nur lokaler Feed, Pre-release — wird von nuget.org-Abfrage nicht gefunden) |
| VideoWebPlayer | `msTools.Updater` | 1.0.0-rc.1 | „Nicht in den Quellen gefunden" (dto.) |
| VideoWebPlayer | `QRCoder` | 1.9.0 | 1.10.0 |
| VideoWebPlayer | `Serilog.Sinks.File` | 7.0.0 | 8.0.0 |
| VideoWebPlayer.Tests | `Microsoft.Playwright` | 1.65.2 | 1.66.1 |
| VideoWebPlayer.Tests | `msTools.Updater` | 1.0.0-rc.1 | „Nicht in den Quellen gefunden" |

VideoWebPlayer.Client, MarkdownLinkCheck, MarkdownLinkCheck.Tests, SecretScan: keine Updates. Nachweis: [scan-outdated-direct.log](test-results/scan-outdated-direct.txt).

Auffälligkeit im Abgleich mit dem Vorzyklus: `SharpCompress` taucht in dieser Outdated-Liste nicht auf — konsistent mit dem Vorzyklus-Befund, dass 1.0.0 unlisted/deprecated ist und 0.50.12 die neueste gelistete stabile Version bleibt (unlisted Stände erscheinen nicht als Update-Ziel). Der `--deprecated`-Scan meldet keine Befunde, weil das angeforderte 0.50.12 selbst nicht deprecated ist.

## Infrastrukturproblem: `--outdated --include-transitive`

`dotnet list VideoPlayer.sln package --outdated --include-transitive` bricht mit **Exit 1** und der Fehlermeldung `error: Sequence contains no matching element` ab — ohne Paketliste. Die transitive Outdated-Auswertung ist mit SDK 11.0.101 auf diesem Stand damit nicht direkt verfügbar; die direkte Variante (ohne `--include-transitive`) funktioniert. Das ist ein Werkzeugbefund des SDK, keine Paketbewertung.
