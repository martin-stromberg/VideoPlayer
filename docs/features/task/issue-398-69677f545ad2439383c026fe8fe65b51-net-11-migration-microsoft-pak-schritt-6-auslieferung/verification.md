# Verifikation

## Ergebnis

**Status:** Verifikation erfolgreich

## Umgebung und Ausgangszustand

- Branch: `task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-6-auslieferung`
- Ausgangscommit der Verifikationspakete: `1a2a68b0ea3391e95e7b35de234c5783c48539b4`
- SDK: `11.0.101` (aus `global.json`)
- installierte relevante Runtimes: `Microsoft.NETCore.App 10.0.16` und `11.0.1`
- Betriebssystem der lokalen Verifikation: Windows mit Git Bash; WSL/Linux ist nicht installiert
- Es wurde kein produktiver Workflow ausgelöst: kein Push nach `main`, kein Tag-Push, kein
  `gh release`-Upload.

## Nachweismatrix

| Abnahmepunkt | Ergebnis | Zentraler Nachweis |
|--------------|----------|--------------------|
| win-x64-Publish mit denselben Befehlen wie `build-and-package` | Erfüllt | `artifacts/schritt6/logs/publish-win-x64.log`, Exit 0 |
| linux-x64-Publish mit denselben Befehlen wie `build-and-package` | Erfüllt | `artifacts/schritt6/logs/publish-linux-x64.log`, Exit 0 |
| native SQLite/SkiaSharp-Dateien in beiden Paketen | Erfüllt | `verification/package-verification.txt` |
| self-contained .NET-11-Laufzeit in beiden Paketen | Erfüllt | `verification/runtime-verification.txt`: `net11.0`, `Microsoft.NETCore.App 11.0.1`, `Microsoft.AspNetCore.App 11.0.1`; `coreclr`/Host nativ enthalten |
| `release-metadata.json` in beiden ZIPs korrekt | Erfüllt | `package-verification.txt`; Felder `version`, `publishedAt`, `commitSha`, `repository`, `runtimeIdentifier` |
| `update.json` vollständig, Größen und SHA-256 korrekt | Erfüllt | `package-verification.txt`; beide `match=True` |
| `update.json` von `msTools.Updater` verarbeitbar | Erfüllt | `verification/updater-harness-result.log`: `AVAILABLE_VERSION=1.20.0-net11.1`, `PACKAGE_PRESENT=True` |
| Windows-Paket frisch startbar, Datenbank/Migration/Login/Bilddaten | Erfüllt | `windows-pkg-app.log`, `windows-pkg-evidence/flow.out`, `data-counts.txt` |
| Update von letztem .NET-10-Release `v1.19.0` | Erfüllt | `verification/update-repeat/counts-before-update.txt` und `verification/update-repeat/counts-after-update-before-restore.txt` identisch; Login/Adminseite erfolgreich |
| Sicherung vor dem Update und Restore mit neuer Version | Erfüllt | manuelles Backup `manual-20261218-072827.bak`; `restore-harness.log` endet mit `RESTORE_UI_OK`; Zählwerte nach Restore identisch |
| ReportGenerator 5.6.3 ohne .NET-10-Laufzeitanforderung | Erfüllt | erzwungener Lauf mit `dotnet exec --fx-version 11.0.1`, Exit 0, Line Coverage 94,5 % |
| Reparaturpfad für net10.0-Tag mit 11er-SDK | Erfüllt | Worktree `v1.19.0`; `repair-publish.log`: `PUBLISH_EXIT=0`, `NATIVE_FILES_OK` |
| Vulnerability-Scan | Erfüllt | `security/vulnerable-packages-scan.log`: für alle sechs Projekte keine anfälligen Pakete |
| SecretScan | Erfüllt | `verification/security/secret-scan.log`: `Secret scan passed.` |
| Lizenzprüfung Endstand | Erfüllt | `license-check.md`: 152 Pakete, keine Unstimmigkeiten |
| wöchentliche Paketprüfung | Erfüllt mit externer Werkzeugbeobachtung | Originalbefehl scheitert an NuGet/Home#15134; `--include-prerelease`-Workaround Exit 0 |
| CI-äquivalente Pflichtprüfungen | Erfüllt | Format/Static/Release-Testbuild/regular Lane/Coverage/OS-Lane; Details in `test-results.md` |
| Debug-/Release-Build und volle Testsuite | Erfüllt nach Korrektur des neuen Tests | Debug-/Release-Builds Exit 0 in `verification/final-checks.log`; volle Debug-/Release-Suite je 3069 bestanden, 2 übersprungen, 0 fehlgeschlagen, 3071 gesamt; Details und ehrliche Wiederholung in `test-results.md` |
| Dokumentation/Release Notes | Erfüllt | `docs/RELEASE_NOTES.md`, `docs/TECH_Auto_Update.md` |

## Entscheidungen zu den offenen Fragen der Anforderung

1. **Release Notes:** Dieser Schritt pflegt den Abschnitt „Nach der Migration zu beobachten“ selbst in
   `docs/RELEASE_NOTES.md`; die spätere Beobachtung nach dem staging-PR bleibt beim Anwender/PR-Prozess.
2. **Letztes .NET-10-Release:** Es ist `v1.19.0` (`8eb0311a8fe7c6231728fd1ad89f6c7fd65e7090`). Das
   vorhandene GitHub-Asset `release-win-x64.zip` wurde heruntergeladen und als Ausgangsinstallation genutzt.
3. **Update-Nachweisform:** Ausreichend ist die dokumentierte lokale Nachstellung mit realem Updater-Manifest-
   Verarbeitungsnachweis plus manueller Installationsersetzung. Der produktive entkoppelte Updater-Prozess und
   ein echter GitHub-Release wurden bewusst nicht ausgelöst; die Abweichung ist benannt.
4. **Werkzeugäquivalente:** Die Linux-Runner-Werkzeuge `jq`, `zip`, `sha256sum` und `stat` wurden in Git Bash
   mit denselben Befehlsformen genutzt; nur die lokale Ablage der Nachweise weicht vom CI-Arbeitsverzeichnis ab.
5. **Linux-Prüftiefe:** Es genügt der statische Nachweis. WSL ist nicht installiert; Paket, native Linux-
   Bibliotheken und Manifeste wurden geprüft. Der Start des RC-Linux-Pakets bleibt Beobachtungspunkt.
6. **Lizenzumfang:** Geprüft wurden alle direkten und transitiven Pakete der Solution im Endstand. Ergebnis:
   152 eindeutige Pakete, keine Unstimmigkeiten.

## Paketbau und Manifeste

### Ausgeführte Kernbefehle

Die Publish-Befehle entsprechen `.github/actions/build-and-package/action.yml` wörtlich, jeweils mit
Version `1.20.0-net11.1` und Ausgabe unter `publish/<rid>`:

```bash
dotnet publish VideoWebPlayer/VideoWebPlayer.csproj -c Release -r win-x64 --self-contained true -o publish/win-x64 -p:Version=1.20.0-net11.1 -p:NoWarn=NU1903
dotnet publish VideoWebPlayer/VideoWebPlayer.csproj -c Release -r linux-x64 --self-contained true -o publish/linux-x64 -p:Version=1.20.0-net11.1 -p:NoWarn=NU1903
```

Ergebnisse:

- win-x64: Exit 0; `publish-win-x64.log` endet mit erfolgreichem Publish.
- linux-x64: Exit 0; `publish-linux-x64.log` endet mit erfolgreichem Publish.
- Metadaten wurden mit denselben `jq`-Feldern je RID erzeugt.
- ZIPs wurden wie in der Aktion aus dem Publish-Verzeichnis erzeugt.
- `update.json` wurde mit `sha256sum`, `stat` und `jq` erzeugt. Git Bash stellte dieselben Werkzeuge
  bereit; nur die Ablage der lokalen Nachweisdateien erfolgte unter `artifacts/schritt6/`.

### Maschinelle Validierung

`verification/package-verification.txt` belegt:

- `release-win-x64.zip`: 96.147.173 Bytes, SHA-256
  `9e7998fd4ced3a765f46cea9a302ce809c9eece56c1d63838ec2ddbf6e6020df`, Größen-/Hashvergleich mit
  `update.json` jeweils `match=True`, ZIP-Test `OK`, 503 Einträge.
- `release-linux-x64.zip`: 69.386.488 Bytes, SHA-256
  `7e4463fcd205ad785e92c1297034b70f7e3249cf1d7c952eec9c3351d842bac2`, Größen-/Hashvergleich mit
  `update.json` jeweils `match=True`, ZIP-Test `OK`, 501 Einträge.
- Windows-native Dateien u. a. `e_sqlite3.dll`, `libSkiaSharp.dll`; Linux-native Dateien u. a.
  `libe_sqlite3.so`, `libSkiaSharp.so`.
- `verification/runtime-verification.txt`: beide Pakete sind self-contained für `net11.0` mit eingebetteter
  Laufzeit `11.0.1` und enthalten die native CoreCLR-/Host-Datei ihrer Plattform.

### msTools.Updater-Verarbeitung

Der Harness unter `artifacts/schritt6/updater-schema/harness/` nutzte die reale Assembly
`msTools.Updater 1.0.0-rc.1` und einen lokalen HTTP-Stub für die GitHub-Releases-API. Ergebnis aus
`harness-result.log`:

```text
AVAILABLE_VERSION=1.20.0-net11.1
PACKAGE_PRESENT=True
PACKAGE=windows;win-x64;release-win-x64.zip;https://github.com/martin-stromberg/VideoPlayer/releases/download/v1.20.0-net11.1/release-win-x64.zip;9e7998fd...;96147173
API_REQUESTS=1;MANIFEST_REQUESTS=1
```

Damit ist belegt, dass das erzeugte Manifest nicht nur syntaktisch JSON ist, sondern vom produktiv
verwendeten Updater-Vertrag gelesen und das Windows-Paket ausgewählt wird.

## Windows-Frischinstallation

Das Windows-ZIP wurde in `artifacts/schritt6/windows-pkg-run/` entpackt und mit Production-
Konfiguration auf `127.0.0.1:5118` gestartet. Nachweis:

- `windows-pkg-app.log`: `Starte Datenbank-Upgrade`, `Datenbank-Upgrade abgeschlossen`,
  `Now listening on: http://127.0.0.1:5118`, `Application started`.
- `windows-pkg-evidence/flow.out`: Registrierung mit Demodatensatz, Bestätigungslink, Login,
  Admin-Backupseite und manueller Backup-Start jeweils erfolgreich; endet mit `FLOW_OK`.
- `windows-pkg-evidence/data-counts.txt`: 7 MediaCollections, 40 MediaItems, 3 MovieMediaItems,
  6 TVShowEpisodeMediaItems, 20 Pictures, 475.847 Bytes Bilddaten, 1 Backup-Historieneintrag.
- `native-files.txt`: `e_sqlite3.dll` und `libSkiaSharp.dll` liegen im gestarteten Paket.

Die 20 Picture-Zeilen mit Bildbytes sind der praktische Beleg, dass der SkiaSharp-/Bilddatenpfad im
gepackten Produktivlauf nicht nur statisch vorhanden, sondern im Demodatenlauf materialisiert ist.

## Update-Pfad vom letzten .NET-10-Release

### Ausgangspunkt

- Letztes stabiles .NET-10-Release: `v1.19.0`, Commit
  `8eb0311a8fe7c6231728fd1ad89f6c7fd65e7090`.
- Das GitHub-Asset `release-win-x64.zip` war vorhanden und wurde nach
  `artifacts/schritt6/downloads/release-win-x64-v1.19.0.zip` heruntergeladen.
- Die frische .NET-10-Installation wurde auf `127.0.0.1:5013` gestartet, mit Demodaten befüllt und
  über die echte Admin-Oberfläche gesichert.

### Datenstand vor dem Update

`verification/update-repeat/counts-before-update.txt`:

```text
AspNetUsers=2
MediaCollections=7
MediaItems=40
MovieMediaItems=3
TVShowEpisodeMediaItems=6
Pictures=20
MediaSources=1
Movies=3
TVShows=2
Genres=8
BackupOperationHistories=1
```

Die Backup-Zeilenanzahlen des erzeugten `manual-20261218-072827.bak` stimmen für die fachlich
relevanten Tabellen mit diesen Werten überein. `BackupOperationHistories` ist im Backupobjekt selbst
bewusst nicht enthalten bzw. 0 und wurde daher nicht als fachlicher Datenverlust gewertet.

### Update und Datenstand vor Restore

Das neue `release-win-x64.zip` wurde über die bestehende Installation entpackt. Danach startete die
neue Version mit `release-metadata.json` `1.20.0-net11.1`; das Log zeigt Datenbank-Upgrade und
erfolgreichen Start. `verification/update-repeat/counts-after-update-before-restore.txt` enthält exakt dieselben fachlichen
Zählwerte wie vor dem Update:

- 2 Benutzer, 7 Collections, 40 MediaItems, 3 MovieMediaItems, 6 TVShowEpisodeMediaItems,
  20 Pictures, 1 MediaSource, 3 Movies, 2 TVShows, 8 Genres.
- Login mit dem vor dem Update angelegten Benutzer: HTTP 302 auf `/`, `login_success=True`.
- Admin-Backupseite: HTTP 200; das vor dem Update erzeugte Backup ist sichtbar.

Damit ist die verlustfreie Übernahme ausdrücklich **vor** einem etwa maskierenden Restore belegt.

### Restore unter der neuen Version

Der korrigierte Playwright-Harness klickte die Checkbox im durch die Überschrift „Restore bestätigen“
eingegrenzten Abschnitt direkt und startete den Restore. Ergebnis:

- `verification/update-repeat/restore-harness.log`: `RESTORE_UI_OK`, Exit 0.
- `verification/restore-evidence/03-restore-success.png` zeigt den erfolgreichen Abschluss in der echten UI.
- `updated-app.log`: `Restored 1 entries from manual-20261218-072827.bak.`
- `verification/update-repeat/counts-after-restore.txt`: dieselben fachlichen Zählwerte wie vor Update/Restore.

Zusätzlich liegt aus dem ersten Update-Durchlauf die Vollseiten-Sichtprüfung
`artifacts/schritt6/restore-evidence/04-restore-final.png` vor; sie zeigt „Wiederherstellung:
abgeschlossen“, den erfolgreichen Restore-Historieneintrag und den Datenbestand 55 von 55.

## Reparaturpfad des Release-Workflows

Der Reparaturpfad wurde in einem separaten Worktree ausgeführt:

1. `git worktree add --detach D:\Repositories\v119wt v1.19.0` — Tag-Commit `8eb0311`.
2. `.github/actions` aus dem aktuellen Schrittstand wiederhergestellt (entsprechend dem Workflow-
   Kommentar: Tooling vom Trigger-Commit, Bauquelle vom Tag).
3. `dotnet publish` für `win-x64` mit SDK `11.0.101` ausgeführt.

Nachweis `artifacts/schritt6/repair-case/repair-publish.log`:

```text
VideoWebPlayer -> D:\Repositories\v119wt\publish\win-x64\
PUBLISH_EXIT=0
NATIVE_FILES_OK
```

`verification/repair-file-hashes.txt` enthält die SHA-256-Werte von `VideoWebPlayer.exe`, `e_sqlite3.dll`,
`libSkiaSharp.dll` und `VideoWebPlayer.dll`. Der Worktree wurde nach erfolgreichem Nachweis entfernt;
das Lösch-Exit ist in `worktree-remove.exit` dokumentiert.

## ReportGenerator und Coverage

ReportGenerator `5.6.3` war als globales Tool installiert. Sein Tool-Asset ist aktuell `net10.0` mit
Roll-Forward-Konfiguration. Um die Anforderung dennoch hart zu prüfen, wurde die DLL ausdrücklich mit
der .NET-11-Laufzeit gestartet:

```bash
dotnet exec --fx-version 11.0.1 <ReportGenerator.dll> \
  -reports:artifacts/schritt6/test-results/regular-release/.../coverage.cobertura.xml \
  -targetdir:artifacts/schritt6/coverage-report-net11 \
  -reporttypes:TextSummary
```

Ergebnis:

- Exit 0 (`reportgenerator/run-net11.exit`).
- `verification/reportgenerator/Summary.txt` wurde erzeugt.
- Line coverage: **94,5 %**, damit oberhalb der CI-Schwelle 70 %.

Die drei Meldungen über nicht mehr vorhandene generierte Regex-Dateien sind ReportGenerator-
Quellpfad-Hinweise beim Lesen der Coverage und keine Fehler; der Bericht wurde dennoch vollständig
geschrieben.

## Sicherheits-, Paket- und Lizenzprüfung

### Vulnerability-Scan

Entsprechend `.github/actions/security-scan/action.yml` wurde ausgeführt:

```bash
dotnet list VideoPlayer.sln package --vulnerable --include-transitive
```

Ergebnis: Exit 0; für `VideoWebPlayer`, `VideoWebPlayer.Client`, `VideoWebPlayer.Tests`,
`MarkdownLinkCheck`, `MarkdownLinkCheck.Tests` und `SecretScan` liegen keine anfälligen Pakete vor.
Der CI-Befundmarker (`has the following vulnerable packages`/`Severity`) trifft nicht.

### SecretScan

```bash
dotnet run --project tools/SecretScan/SecretScan.csproj -- --root .
```

Ergebnis: Exit 0, `Secret scan passed.`

### Wöchentliche Paketprüfung

Der zu prüfende Inventar-/Aktualitätsweg wurde lokal ausgeführt. Ergebnis:

- `dotnet list package --outdated --include-transitive`: Exit 1 mit
  `error: Sequence contains no matching element`.
- Recherchezufuhr und Fehlerbild entsprechen dem bekannten NuGet-Problem
  [NuGet/Home#15134](https://github.com/NuGet/Home/issues/15134).
- Workaround `dotnet list package --outdated --include-transitive --include-prerelease`: Exit 0,
  vollständige Ausgabe in `dotnet-list-package-outdated-include-transitive-prerelease.log`.
- Relevante verfügbare Updates werden dort transparent aufgelistet (u. a. SkiaSharp 4.159.0,
  IdentityModel 8.25.0, xunit-4.x-Linie, Testplatform 18.13.0). Sie sind keine Pflichtaktion dieses
  Schritts, weil die wöchentliche Bewertung in dem separaten automatisierten Review-Issue erfolgt und
  keine migrationsbedingte Abweichung vorliegt.

### Lizenzprüfung

Die Lizenzprüfung ist in `license-check.md` dokumentiert: 152 eindeutige Pakete aus direkter und
transitiver Auflösung aller sechs Projekte; keine Unstimmigkeiten. Besonders geprüft wurden
`msTools.Backup` (PolyForm Noncommercial 1.0.0, deckungsgleich mit Projektlizenz), `msTools.Updater`
(MIT), SQLite-Pakete (Public Domain) und Common.Logging/Core (fehlende nuspec-Expression, Apache-2.0
laut Projektquelle).

## CI-äquivalente lokale Prüfungen

| Schritt | Befehl/Quelle | Ergebnis |
|---------|---------------|----------|
| Format | `dotnet format VideoPlayer.sln --verify-no-changes --no-restore --severity error` | `FORMAT_EXIT=0` im Endstandslauf, `verification/final-checks.log` |
| Static analysis | `dotnet build VideoPlayer.sln -c Debug --no-restore -p:TreatWarningsAsErrors=true` mit denselben `WarningsNotAsErrors` wie `pr-staging-ci.yml` | `STATIC_EXIT=0` im Endstandslauf, `verification/final-checks.log` |
| Release-Testbuild | `dotnet build VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-restore -c Release -p:NoWarn=NU1903` | erfolgreich, siehe `ci/build-and-regular-tests.log` |
| reguläre Release-Lane | `dotnet test ... -c Release --filter "Category!=E2E&Category!=OsInterface" --collect:"XPlat Code Coverage"` | **2613/2613**, 0 Fehler |
| Coverage-Schwelle | ReportGenerator/Summary | **94,5 %** ≥ 70 % |
| OS-Interface-Lane | `dotnet test ... -c Release --filter "Category=OsInterface"` | **456 erfolgreich, 0 Fehler, 2 übersprungen** (458 gesamt), Exit 0 |
| MarkdownLinkCheck | Commit-Hook bzw. Toollauf | 297 Dateien, 317 lokale Links, erfolgreich |

## Bekannte Einschränkungen und ehrliche Abweichungen

- Linux wurde nicht gestartet. WSL ist nicht installiert; der statische Nachweis ist für diesen
  Schritt ausreichend, der RC-Start bleibt Beobachtungspunkt.
- Es wurde kein produktiver GitHub-Release- oder Auto-Update-Prozess ausgelöst. Die Nachstellung
  deckt Paket, Manifestverarbeitung, Installationsersetzung, Datenübernahme und Restore ab, nicht den
  echten entkoppelten Updater-Installationsprozess gegen GitHub.
- Der erste manuelle Harness scheiterte, weil auf Text statt auf die eigentliche Checkbox geklickt
  wurde. Der korrigierte Harness und der persistente E2E-Test belegen jetzt den funktionierenden
  Bestätigungsfluss.
- Der neue E2E-Test hatte im ersten vollständigen Debug-Lauf eine eigene Zeitabhängigkeit nach dem
  Upload-Redirect. Er wurde korrigiert; der gezielte Testlauf ist grün. Der erste fehlgeschlagene
  Gesamtlauf wird in `test-results.md` transparent berichtet.
- Der erste Release-Solution-Build schlug wegen einer Dateisperre durch parallel laufende Testhosts
  fehl (`MSB3027/MSB3021`). Nach Ende der Test-Lane war der serielle Release-Build erfolgreich; die
  Sperre ist keine Produktabweichung.
