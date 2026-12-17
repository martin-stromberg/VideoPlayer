# Testbestand und Ausgangslauf

## Test-Ausgangszustand vor der Umsetzung

- Zeitpunkt (mit Zeitzone): Start 2026-12-17 19:01:16 +01:00 (Logdatei angelegt; Testhost laut Prozessliste 19:01:38), Abschlusszeile 2026-12-17 19:08:48 +01:00.
- Branch und Commit-ID: `task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-5-breaking-changes`, `c8fcff7bb1d815990a1f56d7a3195184035627da`.
- Uncommittete Änderungen im getesteten Stand: keine getrackten Änderungen. Schon vorhandene untracked Dateien/Ordner waren das Schritt-5-Feature mit `requirement.md` und `todo.md` sowie der ausdrücklich fremde Schritt-1-Ordner; letzterer wurde nicht gelesen oder verändert. Der Logpfad-Tippfehler während des Laufs wurde danach korrigiert, das Log liegt nun an diesem vorgesehenen Feature-Ort.
- Testumgebung: Windows 10 (Build 26300), win-x64; .NET SDK 11.0.101, MSBuild 18.12.4, `Microsoft.NETCore.App` und `Microsoft.AspNetCore.App` 11.0.1. Laufzeitprojekte auf `net11.0`.
- Ermittelte Testsuiten und Quellen der Testbefehle: `VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` ist die umfassende Anwendungs- und E2E-Suite und wird in README/Installationsanleitung und PR-CI genutzt. `tools/MarkdownLinkCheck.Tests` ist eine separate Dokumentationssuite und gehört nicht zu diesem Anwendungsbereich oder zum verpflichtenden PR-Workflow. PR-CI reguläre und `OsInterface`-Läufe sind in [ci.md](ci.md) dokumentiert.

### Testläufe

| Lauf | Befehl inkl. Filter | Arbeitsverzeichnis | Exit-Code | Erfolgreich | Fehlgeschlagen | Übersprungen | Nachweis |
|---|---|---|---:|---:|---:|---:|---|
| 1 | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` (kein Filter) | Repository-Wurzel | 0 | 3034 | 0 | 2 | [Konsolenlog](test-results/dotnet-test-full.txt), [Exit-Code](test-results/dotnet-test-full.exit.txt) |

Laufzeit laut Testausgabe 7 m 9 s. Exit-Datei enthält `EXIT_CODE=0`. Es wurden weder TRX noch zusätzliche Maschinenberichte angefordert oder erzeugt; `VideoWebPlayer.Tests/TestResults` wurde nicht verändert. Das Konsolenlog wurde unverändert im Schritt-5-Verzeichnis abgelegt.

### Nachgewiesene bestehende Testfehler

Keine Testfehler nachgewiesen. Der vollständige Lauf endete mit 0 Fehlern.

### Testlücken und Ausführungsprobleme

Zwei vorhandene Tests waren auf dieser Windows-Umgebung als übersprungen gemeldet:

- `VideoWebPlayer.Tests.Services.FfmpegToolDownloadServiceTests_Install.Run_OnUnix_SetsExecutableBit` — Unix-spezifischer Test; als Skip ausgewiesen.
- `VideoWebPlayer.Tests.DevicePlaylistE2ETests_Playback.PairedDevice_ReportsProgressForMovieWithoutCollection_ContinueWatchingListStillLoads` — als Skip ausgewiesen; der Testlauf lieferte keinen Skip-Grund im Konsolenoutput.

Die übersprungenen Tests werden nicht als erfolgreich gewertet. Aus den vorhandenen Projektunterlagen ist die Markdown-Link-Prüfung als gesonderte Dokumentationssuite bekannt; sie wurde in diesem anwendungsbezogenen Ausgangslauf nicht ausgeführt. Die Prüfschritte der PR-CI (Format, Security, statische Analyse, Release-/Coverage- und OS-Interface-Lanes) wurden in diesem Ausgangslauf nicht ausgeführt.

## Relevante Testklassen

- `ApiTokenConfigurationTests`, `ApiTokenScopeTests` — JWT-/API-Key-Konfiguration und 401-Verhalten.
- `ApiDocumentationContractTests_Runtime` — direkte HTTP-Verträge für Login, geschützte Items-API, Pairing, Refresh und Logout einschließlich Statuscodes und Tokenrotation.
- `BackupsControllerAuthorizationTests`, `UpdatesControllerAuthorizationTests` — Administratorpolicy.
- `IdentityRedirectManagerE2ETests`, `DemoDataRegistrationE2ETests` — Identity-Redirect und Registrierung/Login-UI-Pfade.
- `DevicePairingE2ETests`, `DeviceTokenServiceTests`, `RefreshTokenServiceTests`, `DevicePlaylistE2ETests_MultiUser` — Device-Token-, Refresh- und Mehrbenutzerberechtigungen.
- `RestoreInProgressMiddlewareTests` — 503-Antwort während Restore.
- Clientbibliothek: `InternalVideoWebPlayerClientTests_Impersonation`, `VideoWebPlayerClientTests_Reauthorization`, `_Session`, `_Pairing`, `_DeviceTokenHeader`, `_PathBase`, `_RequestUriResolution`, `_PlaylistSessionRenewal`, `_RenewalCoverage`, `_StaleUnauthorized`.
- Controller: `ItemsControllerAccessTests`, `ItemsControllerErrorMappingTests`, `PlaylistsControllerTests_Auth`, `ProgramGuideControllerTests` und weitere controllerbezogene Klassen.

Die Testdateien liegen unter `VideoWebPlayer.Tests/`, `VideoWebPlayer.Tests/ClientLibrary/`, `VideoWebPlayer.Tests/Controllers/` und `VideoWebPlayer.Tests/Services/`.
