# Tasks: Nachbesserung Entwicklungsschritt 1 – Debug-Hot-Reload und Sicherheits-Patch-Anhebung

| # | Bereich | Aufgabe | Status | Testnachweis |
|---|---------|---------|--------|--------------|
| 1 | Vorbereitung | Bearbeiter-Zeile Schritt 1 in `docs/projects/…/handover.md` auf `aktiv` setzen, `step:`-Commit | Offen | — |
| 2 | Vorbereitung | Advisory-Daten der vier GHSA-IDs per `gh api advisories/<id>` erneut abrufen, Zielversion `10.0.16` je Paket bestätigen | Offen | — |
| 3 | Vorbereitung | Release Notes .NET 10.0.16 (dotnet/core) auf Breaking Changes für Identity, EF Core und `Microsoft.Extensions.*` prüfen, Ergebnis notieren | Offen | — |
| 4 | Vorbereitung | Vorher-Nachweis: die 7 Tests gefiltert im Debug-Build ausführen, 7/7 Fehlschläge (404 `_framework/dotnet-browser-tools/…`) protokollieren | Offen | — |
| 5 | Vorbereitung | Manifest-Ausgangswert: Treffer für `Microsoft.NET.Sdk.BlazorWeb.HotReload` in den vier Manifest-Orten (obj-Endpunkt-Manifeste, `jsmodules.build.manifest.json`, `VideoWebPlayer/bin/…`, `VideoWebPlayer.Tests/bin/…`) zählen und notieren | Offen | — |
| 6 | Vorbereitung | Gegenprobe Restore am unveränderten Stand: `dotnet restore VideoPlayer.sln` zeigt `NU1902`/`NU1903` | Offen | — |
| 7 | Vorbereitung | Gegenprobe Gate 2 am unveränderten Stand: `DOTNET_CLI_UI_LANGUAGE=en dotnet list … --vulnerable --include-transitive` + Grep der Action → Exit 1, englischer Text „has the following vulnerable packages“, genau die vier GHSA-IDs | Offen | — |
| 8 | Pakete | `VideoWebPlayer.csproj`: 6 Verweise `10.0.15` → `10.0.16` (JwtBearer, Diagnostics.EntityFrameworkCore, Identity.EntityFrameworkCore, EF Design, EF Sqlite, EF Tools) | Offen | — |
| 9 | Pakete | `VideoWebPlayer.csproj`: `Microsoft.Bcl.Cryptography` 10.0.16 als direkten Verweis mit XML-Kommentar (GHSA-jhxf-6qff-p2jg) ergänzen | Offen | — |
| 10 | Pakete | `VideoWebPlayer.Client.csproj`: 3 Verweise `10.0.15` → `10.0.16` (Logging.Abstractions, Http, Configuration.Abstractions) | Offen | — |
| 11 | Pakete | `VideoWebPlayer.Tests.csproj`: 4 Verweise `10.0.15` → `10.0.16` (Mvc.Testing, EF InMemory, Logging.Abstractions, EF Sqlite) | Offen | — |
| 12 | Pakete | `VideoWebPlayer.Tests.csproj`: `Microsoft.Extensions.Validation` 10.0.16 als direkten Verweis mit XML-Kommentar (GHSA-rqwp-67g9-2w53) ergänzen | Offen | — |
| 13 | Nachweis Pakete | `dotnet restore VideoPlayer.sln`: Exit 0, keine NU1605/NU1608/NU1902/NU1903 | Offen | — |
| 14 | Nachweis Pakete | `DOTNET_CLI_UI_LANGUAGE=en dotnet list VideoPlayer.sln package --vulnerable --include-transitive` + Grep der Security-Scan-Action: Exit 0, genau 6 Zeilen „has no vulnerable packages“, kein `GHSA-` | Offen | — |
| 15 | Nachweis Pakete | `dotnet list … --include-transitive`: keine `11.*`-Microsoft-Pakete; die vier betroffenen Pakete und EF-Core-Familie auf 10.0.16 | Offen | — |
| 16 | Nachweis Pakete | `dotnet build VideoPlayer.sln` Debug und Release: Exit 0, 0 Fehler | Offen | — |
| 17 | Commit | Commit (1) Paketanhebung (nur die drei Projektdateien, deutsche Nachricht, Autor `Claude (Softwareschmiede Bot)`, `Co-Authored-By`) | Offen | — |
| 18 | Konfiguration | `VideoWebPlayer.csproj`: `EnableHotReloadInRuntimeConfigDevFile` = `false` mit Bedingung (leer, Debug, `DesignTimeBuild` nicht `true`) im ersten `PropertyGroup` ergänzen; bis Ende Schritt 7 uncommittet | Offen | — |
| 19 | Konfiguration | XML-Kommentar über der Eigenschaft: Zweck (404, Issue #398), Grund der Design-Time-Ausnahme, Opt-in in Worten, Verweis auf `docs/GUIDE_Installation.md`; kein `--`, nicht auf `-` endend | Offen | — |
| 20 | Nachweis Hot Reload | `dotnet msbuild -getProperty`: Debug `false`/`false`, Release leer, Debug mit `-p:…=true` `true`/`true`, Debug mit `-p:DesignTimeBuild=true -p:SkipCompilerExecution=true -p:ProvideCommandLineArgs=true` `true`/`true`; Projektdatei lädt fehlerfrei | Offen | — |
| 21 | Nachweis Hot Reload | Manifestprüfung: 0 Treffer bzw. Datei nicht vorhanden an allen vier Manifest-Orten, inkrementell und nach `--no-incremental` | Offen | — |
| 22 | Nachweis Hot Reload | Die 7 Tests gefiltert im Debug-Build: 7/7 bestanden | Offen | — |
| 23 | Nachweis Hot Reload | Gegenprobe `dotnet test … -p:EnableHotReloadInRuntimeConfigDevFile=true`: 7/7 schlagen fehl; danach erneuter Lauf ohne `-p`: 7/7 bestanden, Manifestprüfung wieder 0 Treffer | Offen | — |
| 24 | Diagnose `dotnet watch` | Temporären Worktree `git worktree add --detach <scratchpad>/watch-diag HEAD` (Commit (1), ohne Schritt-5-Änderung) anlegen; per `git grep` prüfen, dass `EnableHotReloadInRuntimeConfigDevFile` dort fehlt | Offen | — |
| 25 | Diagnose `dotnet watch` | Im Worktree temporäres Diagnose-Target (`AfterTargets="Build"`, `WriteLinesToFile`/`Message`: Zeitstempel, `DOTNET_WATCH`, `DOTNET_WATCH_ITERATION`, `DotNetWatchBuild`, `DesignTimeBuild`, `EnableHotReloadInRuntimeConfigDevFile`, `_HotReloadBrowserToolsEnabled`, `MSBUILD_EXE_PATH`) ergänzen, nicht committen | Offen | — |
| 26 | Diagnose `dotnet watch` | Kontrollzeile durch normalen `dotnet build` im Worktree (`MSBUILD_EXE_PATH` leer) | Offen | — |
| 27 | Diagnose `dotnet watch` | `START`-Zeile schreiben, `dotnet watch --project VideoWebPlayer --non-interactive` im Worktree starten; mindestens eine echte Build-Zeile (nach `START`, `DesignTimeBuild` leer/false), sonst „nicht prüfbar“ (Befund 7a-1) | Offen | — |
| 28 | Diagnose `dotnet watch` | `EDIT`-Zeile schreiben, Rude Edit (Basistyp `PlaylistCoverValidator` → `System.EventArgs`) als erzwungener Folgebuild; Beleg durch `dotnet watch`-Log („Restart is needed to apply the changes.“, Neubau) UND echte Build-Zeile nach `EDIT` (Befund 7a-2) | Offen | — |
| 29 | Diagnose `dotnet watch` | Anwendungsprozess und `dotnet watch` über ihre PIDs beenden, Port 5039 frei prüfen, Worktree mit `git worktree remove --force` entfernen | Offen | — |
| 30 | Diagnose `dotnet watch` | Dekompilat (`ilspycmd`) von `dotnet-watch.dll`, `Microsoft.DotNet.HotReload.Watch.dll` und `Microsoft.AspNetCore.Watch.BrowserRefresh.dll` (SDK 11.0.101): Fundstellenliste aus Schritt 7b mit Datei/Zeile/Typ/Methode und Befehl notieren; neue dedizierte Signalkandidaten ins Diagnose-Target aufnehmen und 7a wiederholen | Offen | — |
| 31 | Sichtprüfung | 7c-1: `dotnet watch --project VideoWebPlayer --non-interactive` ohne Opt-in: kein Absturz/keine `KeyNotFoundException`/keine Browser-Tools-Meldung, Anwendung startet, Hot-Reload-fähige Änderung ohne Neustart angewendet, Rude Edit → Neustart ohne Absturz, Änderungen zurückgenommen (`git diff --quiet`), Manifest 0 Treffer | Offen | — |
| 32 | Sichtprüfung | 7c-2: `dotnet watch --project VideoWebPlayer --property:EnableHotReloadInRuntimeConfigDevFile=true --non-interactive`: kein Syntaxfehler, Manifesttreffer > 0, Schlüsseldateien vorhanden, Änderung angewendet | Offen | — |
| 33 | Sichtprüfung | Zwischen-Build `dotnet build VideoWebPlayer/… -c Debug` vor 7c-3: Manifest wieder 0 Treffer | Offen | — |
| 34 | Sichtprüfung | 7c-3: `EnableHotReloadInRuntimeConfigDevFile=true dotnet watch --project VideoWebPlayer --non-interactive`: Prüfungen wie 7c-2, Manifesttreffer mit Zeitstempel nach dem Zwischen-Build | Offen | — |
| 35 | Sichtprüfung | 7c-4: Kontrollformen F1 (`--project … -p:…`, Optionskonflikt) und F2 (`-p:…` im Ordner `VideoWebPlayer/`, NETSDK1174) ausführen, Exit-Code und Meldung wörtlich notieren, Einstufung „Befehlssyntax (erwartetes Scheitern)“ | Offen | — |
| 36 | Sichtprüfung | Nach 7c-2/7c-3: `dotnet build VideoWebPlayer.Tests/… -c Debug --no-incremental` und Manifestprüfung (0 Treffer bzw. Datei nicht vorhanden an allen vier Orten) | Offen | — |
| 37 | Entscheidungsregel | Einzelbefunde 7a-1, 7a-2, 7b, 7c-1 bis 7c-4 einstufen (bestätigt / nicht prüfbar / Befehlssyntax (erwartetes Scheitern) / widerlegt W1–W5); bei „widerlegt“ oder Syntaxfehler einer dokumentierten Form: `git restore VideoWebPlayer/VideoWebPlayer.csproj`, kein Commit (2), Handover `pausiert` (nur `step:`-Commit), Orchestrator/Anwender informieren | Offen | — |
| 38 | Commit | Commit (2) Hot-Reload-Behebung nur ohne widerlegten Befund und ohne Syntaxfehler einer dokumentierten Form (nur `VideoWebPlayer.csproj`) | Offen | — |
| 39 | Tests | `dotnet build VideoPlayer.sln -c Debug --no-incremental`: Exit 0; Manifestprüfung erneut 0 Treffer | Offen | — |
| 40 | Tests | `dotnet build VideoPlayer.sln -c Release --no-incremental`: Exit 0 | Offen | — |
| 41 | Tests | Gate 1 (`dotnet format --verify-no-changes`) und Gate 3 (`TreatWarningsAsErrors`, unveränderte `WarningsNotAsErrors`): Exit 0, Warnungen je Code wie Abnahme, NU190x = 0 | Offen | — |
| 42 | Tests | Volle Suite `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` (Debug, frisch, ohne Filter): alle grün inkl. der 7 Tests | Offen | — |
| 43 | Tests | Release-Lanes wie CI: regulär mit Abdeckung ≥ 70 %, OsInterface best effort; `tools/MarkdownLinkCheck.Tests` | Offen | — |
| 44 | Tests | `dotnet publish … -c Release -r win-x64`: Exit 0, keine `*HotReload*`-Dateien im Publish-Ordner | Offen | — |
| 45 | Dokumentation | `docs/RELEASE_NOTES.md` (EN, Z. 5): Zusatz „CI/build only, no application change“ und Satz „package versions … unchanged“ im Schritt-1-Eintrag korrigieren | Offen | — |
| 46 | Dokumentation | `docs/RELEASE_NOTES.md` (DE, Z. 182): Zusatz „nur CI/Build, keine Anwendungsänderung“ und Satz „Paketversionen … unverändert“ im Schritt-1-Eintrag korrigieren | Offen | — |
| 47 | Dokumentation | `docs/RELEASE_NOTES.md` (EN): Folgeeintrag zu vorgezogener Patch-Anhebung (13 Verweise + 2 Festlegungen; Begründung: Anwenderentscheidung, vier GHSA-IDs) und Debug-Hot-Reload-Kompromiss (`dotnet watch` ohne Opt-in mit C#-/Razor-Hot-Reload, ohne Browser-Tools; Opt-in `--property:` bzw. Umgebungsvariable, nicht `-p:`), Befehl aus dem Log übernommen | Offen | — |
| 48 | Dokumentation | `docs/RELEASE_NOTES.md` (DE): entsprechender Folgeeintrag | Offen | — |
| 49 | Dokumentation | `docs/GUIDE_Installation.md`: Hinweis zum Debug-Hot-Reload (ohne Opt-in C#-/Razor-Hot-Reload ohne Browser-Tools; Opt-in `dotnet watch --project VideoWebPlayer --property:…` bzw. Umgebungsvariable, ausdrücklich nicht `-p:`) bei den Entwicklungsvoraussetzungen, Befehl aus dem Log übernommen | Offen | — |
| 50 | Dokumentation | `README.md` und `docs/help/` auf Änderungsbedarf prüfen, Ergebnis vermerken | Offen | — |
| 51 | Commit | Commit (3) Dokumentation (`docs:`) | Offen | — |
| 52 | Handover | `handover.md` Schritt 1: Erledigt, Entscheidungen (Hot-Reload-Ort/-Form mit Design-Time-Ausnahme, Absturzursache Ereignis 1021, verworfene Ansätze 1–3 und Variante B bzw. Entscheidung zu Offenem Punkt 1, Dekompilat-Fundstellen reproduzierbar, Diagnoselauf mit Worktree-Stand, Kontrollzeile, `START`/`EDIT`, Build-Zeilen samt `MSBUILD_EXE_PATH` und Rude Edit als Auslöser, Opt-in-Syntax mit F1/F2-Meldungen, Paketumfang mit NU1605-Beleg, Festlegungen), Abweichung vom Schrittauftrag mit Begründung | Offen | — |
| 53 | Handover | `handover.md` Schritt 1: Tests (Zahlen, Gegenproben 7 Tests und Gate 2, Manifestwerte, `-getProperty` inkl. Design-Time-Auswertung, Einstufung der Einzelbefunde aus Schritt 7, Hinweis CI erst mit PR), Achtung (VS nicht prüfbar, Abhängigkeit vom Verhalten von `dotnet watch` 11.0.101, Sprachabhängigkeit Security-Scan-Action, Hinweise für Schritt 2) | Offen | — |
| 54 | Handover | Bearbeiter-Status Schritt 1 auf `fertig`, `step:`-Commit | Offen | — |
