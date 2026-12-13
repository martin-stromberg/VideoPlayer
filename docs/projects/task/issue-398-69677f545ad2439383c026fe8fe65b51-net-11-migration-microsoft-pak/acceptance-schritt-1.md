# Abnahmeprüfung – Entwicklungsschritt 1

Schritt: Build-Umgebung auf das .NET-11-SDK festlegen (Nachbesserungsrunde 2, die erste Runde ist als `acceptance-schritt-1.1.md` archiviert)
Geprüfter Stand: Branch `task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-1-sdk-festlegen`, HEAD `db83186`
Prüfer: Claude (eigener Lauf ohne Kontext des Implementierers, AGENTS.md §4), 2026-12-13
Prüfumgebung: Windows 11 Pro 10.0.26300, SDK 11.0.101, Laufzeiten 10.0.16 und 11.0.1. Alle Läufe fanden in einem frischen Klon des Branches im Scratchpad statt (`git clone -c core.longpaths=true`, kein `bin`/`obj`), mit `DOTNET_CLI_UI_LANGUAGE=en`. Das Arbeitsverzeichnis des Repositorys blieb bis auf diesen Bericht unverändert.

## Ergebnis

**Status:** Anforderung vollständig erfüllt

## Abweichungen

Keine.

## Hinweise

### Behobene Abweichung 1 (Debug-Testsuite, Hot Reload): selbst nachgeprüft

- **Code:** `VideoWebPlayer/VideoWebPlayer.csproj:24` setzt `EnableHotReloadInRuntimeConfigDevFile` auf `false`, und zwar nur, wenn die Eigenschaft leer ist, `Configuration` = `Debug` gilt und kein Design-Time-Build läuft. Ein XML-Kommentar begründet das. Das SDK-Target (`Microsoft.NET.Sdk.StaticWebAssets.HotReload.targets:30-31`) leitet `_HotReloadBrowserToolsEnabled` genau aus dieser Eigenschaft ab. Testdateien sind nicht geändert, der Diff enthält keine `*.cs`-Datei. Nichts wurde deaktiviert, kein 404-Filter wurde eingebaut.
- **Auswertung mit `dotnet msbuild -getProperty`** (Werte für `EnableHotReloadInRuntimeConfigDevFile` / `_HotReloadBrowserToolsEnabled`):
  - Debug: `false` / `false`
  - Release: leer / leer
  - Debug mit `-p:…=true`: `true` / `true`
  - Debug mit gesetzter Umgebungsvariable: `true` / `true`
  - Debug mit `DesignTimeBuild=true`: `true` / `true` (Design-Time-Ausnahme wirkt)
- **Build-Ausgabe Debug:** In `VideoWebPlayer.staticwebassets.endpoints.json` (App und Testausgabe) und in `MvcTestingAppManifest.json` gibt es 0 Treffer für `HotReload`/`browser-tools`. Es gibt keine Schlüsseldateien unter `obj/Debug/net10.0/HotReload/`.
- **Die 7 vormals fehlschlagenden Tests** (Debug, gefiltert): 7/7 bestanden.
- **Gegenprobe (Korrektur ausgehebelt):** Derselbe Lauf mit `-p:EnableHotReloadInRuntimeConfigDevFile=true` ergibt 7/7 fehlgeschlagen, jeweils mit `[response] 404 http://127.0.0.1:<port>/_framework/d…`. Die Tests sichern die Stelle also nachweislich ab. Danach wurde ohne Opt-in neu gebaut (`--no-incremental`) und die Manifeste erneut geprüft: wieder 0 Treffer.
- **Volle DoD-Suite** `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` (ohne `-c`, also Debug, ungefiltert, ein Lauf): Exit 0, 3009 bestanden, 0 fehlgeschlagen, 2 übersprungen, 3011 gesamt, Dauer 6 min 11 s. Es waren keine Wiederholungen nötig, auch die drei bekannt instabilen Tests liefen grün. Die zwei übersprungenen Tests bestanden schon vorher und sind nicht Teil des Diffs:
  - `DevicePlaylistE2ETests_Playback.PairedDevice_ReportsProgressForMovieWithoutCollection_ContinueWatchingListStillLoads` mit `Skip`-Begründung (bekannter Befund)
  - `FfmpegToolDownloadServiceTests_Install.Run_OnUnix_SetsExecutableBit`, ein reiner Unix-Test

### Behobene Abweichung 2 (Gate 2, Sicherheitsprüfung): selbst nachgeprüft

- **Paketverweise:** 13 direkte Microsoft-Verweise stehen auf `10.0.16`: 6 in `VideoWebPlayer.csproj`, 3 in `VideoWebPlayer.Client.csproj`, 4 in `VideoWebPlayer.Tests.csproj`. Dazu kommen 2 neue Festlegungen mit Begründungskommentar:
  - `Microsoft.Bcl.Cryptography` 10.0.16 in `VideoWebPlayer.csproj`
  - `Microsoft.Extensions.Validation` 10.0.16 in `VideoWebPlayer.Tests.csproj`

  In keiner Projektdatei steht noch `10.0.15`. Alle 6 Projekte zielen weiter auf `net10.0`. Die Paketversionen der drei Hilfswerkzeuge sind unverändert.
- **Aufgelöster Graph** (`dotnet list package --include-transitive`): Die EF-Core-Familie, `Microsoft.AspNetCore.Identity.EntityFrameworkCore`, `Microsoft.Extensions.Identity.Core`, `Microsoft.Bcl.Cryptography` und `Microsoft.Extensions.Validation` stehen einheitlich auf `10.0.16`. Kein Microsoft-Paket steht auf `11.*`.
- **Gate 2** (`dotnet list VideoPlayer.sln package --vulnerable --include-transitive` mit der Grep-Logik aus `.github/actions/security-scan/action.yml`): Exit 0, 6× „has no vulnerable packages“, keine `GHSA-`-ID, das Gate besteht. `dotnet restore` meldet 0 NU190x.
- **Gegenprobe:** Mit den drei Projektdateien vom Stand `cccbaf0` (vor der Anhebung) meldet derselbe Scan wieder alle 4 Advisories zu 4 Paketen: GHSA-47j5-f64q-w7xc, GHSA-jhxf-6qff-p2jg, GHSA-fq9x-gv3c-8fxr und GHSA-rqwp-67g9-2w53. Das Gate schlägt dann fehl. Danach wurde der HEAD-Stand wiederhergestellt und erneut restauriert.
- **Ausnahme vom Paketverbot:** Die Anhebung weicht von der Regel „keine Paketänderungen“ in Schritt 1 ab. Sie ist im Handover („Außerhalb des Auftrags“, „Entscheidungen (Nachbesserung)“) und in den Release Notes (EN/DE) als vom Anwender freigegebene Ausnahme ausgewiesen und liegt in einem eigenen Commit (`ddb804f`). Es gibt nur Patch-Versionen derselben Hauptversion und keine neue NuGet-Hauptversion.

### Weitere Abnahmekriterien und CI-äquivalenter Lauf (Prüfklon, SDK 11.0.101)

| Schritt | Befehl | Exit | Ergebnis |
|---|---|---|---|
| Restore | `dotnet restore VideoPlayer.sln` | 0 | 0 NU190x |
| Gate 1 | `dotnet format VideoPlayer.sln --verify-no-changes --no-restore --severity error` | 0 | keine Änderungen |
| Gate 2 | `dotnet list VideoPlayer.sln package --vulnerable --include-transitive` + Grep der Action | 0 (Gate besteht) | keine verwundbaren Pakete |
| Gate 3 / DoD Debug | `dotnet build VideoPlayer.sln -c Debug --no-restore -p:TreatWarningsAsErrors=true "-p:WarningsNotAsErrors=NU1903%3B…%3BBL0008"` | 0 | 0 Fehler, 139 Warnungen (BL0008 12, CS0414 1, CS0436 19, CS8601 9, CS8602 54, CS8603 2, CS8604 24, CS8618 16, CS8620 2), also je Code dieselbe Zahl wie in der Baseline der ersten Runde; 0 NU190x |
| DoD Release | `dotnet build VideoPlayer.sln -c Release --no-restore` | 0 | 0 Fehler, 139 Warnungen |
| DoD Debug (Neubau) | `dotnet build VideoPlayer.sln -c Debug --no-incremental` | 0 | 0 Fehler |
| DoD volle Suite | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` (Debug) | 0 | 3009/3011 bestanden, 2 übersprungen, 0 fehlgeschlagen |
| Testbuild | `dotnet build VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-restore -c Release -p:NoWarn=NU1903` | 0 | – |
| Reguläre Tests | `dotnet test … --no-build -c Release --filter "Category!=E2E&Category!=OsInterface" --collect:"XPlat Code Coverage"` | 0 | 2578/2578 bestanden; Cobertura `line-rate` 0,9439 (Schwelle 70 %; ReportGenerator nicht erneut ausgeführt) |
| Publish linux-x64 | `dotnet publish VideoWebPlayer/VideoWebPlayer.csproj -c Release -r linux-x64 --self-contained true -o <scratch> -p:Version=0.0.0-acceptance -p:NoWarn=NU1903` | 0 | 476 Dateien, keine Hot-Reload-Dateien, `runtimeconfig.json`: `Microsoft.NETCore.App`/`Microsoft.AspNetCore.App` 10.0.16 |
| Publish win-x64 | analog `-r win-x64` | 0 | 479 Dateien, keine Hot-Reload-Dateien, Laufzeit 10.0.16 |

- Die OsInterface-Kategorie lief in dieser Runde nicht als eigene Release-Lane. Sie ist aber vollständig in der grünen Debug-Gesamtsuite enthalten.
- Workflow-Dateien, `.githooks`, `global.json` und `README.md` sind seit dem in Runde 1 geprüften Stand `be2f54c` unverändert (`git diff be2f54c..HEAD` leer). Damit gelten die dortigen Nachweise weiter, ohne dass ich sie erneut geführt habe:
  - YAML-Gültigkeit
  - 9 `setup-dotnet@v6`-Schritte mit `11.0.x`/`10.0.x`
  - Verfügbarkeit von 11.0.101 in der Setup-Aktion
  - Wirkung von `global.json` gegen ein 10er-SDK
- Die Publish-Ausgabe entspricht dateigenau dem Paket `v1.19.0`. Ausnahme sind zwei Laufzeitdateien (`Updates/status.json`, `Data/LiveStreamStandby/standby-source.json`, beide git-ignoriert). Sie entstanden durch meine vorausgegangenen Testläufe im Projektordner des Prüfklons. Die CI publiziert aus einem frischen Checkout und ist davon nicht betroffen, die Änderung dieses Schritts auch nicht.

### Firewall-/`launchSettings`-Änderung (`8e0dbfc`, außerhalb des Auftrags)

- **Inhalt:** Nur die beiden `applicationUrl`-Einträge in `VideoWebPlayer/Properties/launchSettings.json` wurden von `localhost` auf `127.0.0.1` geändert. Die Änderung liegt in einem eigenen Commit und ist im Handover als „außerhalb des Auftrags“ ausgewiesen. `docs/GUIDE_Installation.md` nennt die neuen URLs. `launchSettings.json` ist nicht Teil der Publish-Ausgabe, auf ausgelieferte Pakete wirkt die Änderung also nicht.
- **Unschädlich, selbst geprüft:**
  - `DiscoveryResponseBuilder.IsUsableHost` verwirft `localhost` und Loopback-IPs gleichermaßen. Die Discovery-Ableitung verhält sich daher identisch.
  - Ein reiner IPv4-Loopback-Listener ist über `http://localhost:<port>` weiter erreichbar: `Invoke-WebRequest` lieferte Status 200, unter Windows wegen des vorherigen `::1`-Versuchs nach etwa 2 s. Die Prüfbefehle mit `localhost:5039` im Installationsleitfaden funktionieren also weiter, unter Windows nur mit dieser kurzen Verzögerung.
- **Darstellung im Handover:** Sie ist ehrlich und nicht überzogen. Sie nennt die Änderung ausdrücklich „kein nachgewiesener Fix“ und „harmlose Hygiene-Änderung“. Die mögliche tatsächliche Ursache ist als „vermutet“ gekennzeichnet. Der eigene `dotnet run`-Lauf wird nur als Startnachweis gewertet. Die dort genannten Code-Stellen habe ich nachgeprüft:
  - `Program.cs:51-53`: UDP-Discovery auf Port 5001 nur außerhalb von `Testing`
  - `UdpDiscoveryListener.cs:131`: `new UdpClient(_port)`, also alle Schnittstellen
  - `ServiceCollectionExtensions.cs:337`: mDNS-Worker nicht in `Testing`
  - `appsettings.Testing.json`: `Mdns:Enabled=false`
  - `appsettings.json`: `Mdns:Enabled=true`

  Der Abschlusscommit `db83186` formuliert die Änderung ebenfalls korrekt. Die Release Notes erwähnen sie nicht. Das ist für eine reine Entwickler-Startkonfiguration angemessen und enthält damit auch keine falsche Behauptung.
- **Verbleibende Unschärfe (kein Abnahmehindernis):** Die Commit-Nachricht von `8e0dbfc` selbst enthält weiterhin die widerlegte Kausalbehauptung. Sie lautet „Firewall-Dialog bei lokalem Start vermeiden“ bzw. „Windows erkennt einen Hostname-Listener nicht eindeutig als reinen Loopback-Socket und zeigt deshalb … den Firewall-Freigabe-Dialog“. Richtiggestellt ist das in `0452b57` (Handover) und `db83186`. Wer den Projekt-Branch nach `staging` führt, sollte das beim Merge (z. B. in der PR-Beschreibung oder Squash-Nachricht) berücksichtigen.

### Aussage der Release Notes zur Laufzeit 10.0.15 → 10.0.16: selbst nachgeprüft, zutreffend

Die Release Notes führen die Anhebung der ausgelieferten Laufzeit auf `10.0.16` auf den SDK-Wechsel zurück. Die offiziellen Release-Metadaten (`dotnet/core`, `release-notes/10.0/releases.json`) ordnen allerdings auch SDK 10.0.405 dem Release 10.0.16 zu. Deshalb habe ich die Aussage empirisch geprüft:

- Der Prerelease-Job von Lauf `48360396669` (2026-12-09) installierte nachweislich SDK 10.0.405 und lud danach die Assets von `v1.20.0-rc.1` hoch.
- Deren `VideoWebPlayer.runtimeconfig.json` nennt trotzdem `Microsoft.NETCore.App` 10.0.15, ebenso das Paket von `v1.19.0`.
- `Microsoft.NETCoreSdk.BundledVersions.props` von SDK 11.0.101 setzt für `net10.0` `LatestRuntimeFrameworkVersion="10.0.16"`. Mein eigener Publish liefert 10.0.16.

Die Aussage, dass die Laufzeit durch den SDK-Wechsel steigt und nicht durch die Paketanhebung, ist damit belegt.

### Sonstige Beobachtungen (keine Abweichungen)

- **Handover, kleine Ungenauigkeiten:**
  - Der Kopfbereich (Zeilen 31-37) kündigt noch eine abschließende Review-Runde „vor dem Abschlusscommit“ an, obwohl dieser mit `db83186` bereits erfolgt ist.
  - Der Hinweis für Schritt 2 (Zeile 514) nennt die Playwright-Pfade mit `pr-staging-ci.yml:216` und `staging-ci.yml:193`. Tatsächlich stehen sie in Zeile 231 bzw. 208.
  - Die Verweise auf `acceptance-schritt-1.md` (Zeilen 41, 218, 221) meinen die erste Runde, die jetzt als `acceptance-schritt-1.1.md` archiviert ist.
- **Nicht selbst nachgestellt:** `dotnet watch` mit und ohne Opt-in sowie Visual-Studio-F5-Hot-Reload. Der Grund: Ein Start der Anwendung im `Development`-Modus öffnet UDP 5001 und mDNS auf allen Schnittstellen und kann auf dem interaktiven Desktop einen Firewall-Dialog auslösen. Geprüft habe ich nur die Design-Time-Auswertung per `-getProperty` (siehe oben). Beides ist kein Abnahmekriterium dieses Schritts. Der Handover nennt F5 ausdrücklich als ungeprüft und hält die Neubewertung unter `net11.0` für Schritt 2 fest.

  Ergänzend aus dem SDK (`Microsoft.NET.Sdk.targets:86-88, 428`): Dieselbe Eigenschaft steuert auch, ob im Debug-Build `runtimeconfig.dev.json` mit Hot-Reload-Laufzeitoptionen erzeugt wird. Im Debug-Build von `VideoWebPlayer` entsteht diese Datei jetzt nicht mehr. Das deckt sich mit dem Handover (Punkt (a) für Schritt 2).
- **Hinweis für Schritt 2:** Im Testprojekt bleiben über `bunit` 2.15.2 die Pakete `Microsoft.AspNetCore.Components*`, `Microsoft.JSInterop*` u. a. transitiv auf `10.0.13`. Sie sind derzeit nicht als verwundbar gemeldet.
- **Commits:** Autor und Committer sind durchgehend `Claude (Softwareschmiede Bot)`, die Nachrichten deutsch, die `Co-Authored-By`-Zeile ist vorhanden. Die Änderungen außerhalb des Auftrags (`ddb804f`, `8e0dbfc`) liegen in eigenen Commits.
- **Status-Dateien:** `steps.md` führt Schritt 1 weiterhin als „In Arbeit“, `handover.md` als „fertig“. Das passt, solange die Abnahme offen ist.
- **Fremde Dateien:** Untracked Dateien unter `docs/features/…-schritt-1-sdk-festlegen/` und `acceptance-schritt-1.1.md` stammen nicht vom Prüfer. Sie wurden nicht verändert (AGENTS.md §8).
