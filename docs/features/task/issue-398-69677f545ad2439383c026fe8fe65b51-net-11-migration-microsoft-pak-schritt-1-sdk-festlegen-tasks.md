# Tasks: Build-Umgebung auf das .NET-11-SDK festlegen

| # | Bereich | Aufgabe | Status | Testnachweis |
|---|---------|---------|--------|--------------|
| 1 | Vorbereitung | Bearbeiter-Eintrag in `docs/projects/…/handover.md` prüfen (Commit `47a4a4e`), fehlt er: nachholen | Offen | — |
| 2 | Vorbereitung | Vorher-Lauf P1 nach `dotnet clean VideoPlayer.sln -c Debug` protokollieren: Gate-2-Befundliste, Gate-3-Warnungen nach Code mit Anzahl | Offen | — |
| 3 | Vorbereitung | Vergleichsbasis SDK 10.0.405 sichern: Log von Job „static checks“ aus Staging-Lauf `48360396669` (`gh run view --job <id> --log`): Gate-2-Ausgabe „No vulnerable packages found“, Gate-3-Warnungen nach Code (Planungsstand 139) | Offen | — |
| 4 | Vorbereitung | `published_at` der Advisories GHSA-47j5-f64q-w7xc, GHSA-jhxf-6qff-p2jg, GHSA-rqwp-67g9-2w53 per `gh api advisories/<id>` festhalten (Datumsbeleg Gate 2) | Offen | — |
| 5 | Vorbereitung | Release-Index abrufen: Kanal 11.0 und 10.0 (`latest-sdk`, `latest-release-date`, `release-type`, `support-phase`) mit URL und Datum festhalten | Offen | — |
| 6 | Vorbereitung | `actions/setup-dotnet` am Tag `v6` belegen (`gh api …/action.yml?ref=v6`, `…/README.md?ref=v6`): Eingabeliste ohne `dotnet-runtime`, `x`-Platzhalter, Abschnitt „Multiple version installation“ (mehrzeiliges `dotnet-version`), `skip-lts-prepass` | Offen | — |
| 7 | Vorbereitung | Eingabeliste `setup-dotnet@v6` als Datei im Scratchpad ablegen (Referenz für P8.1) | Offen | — |
| 8 | Vorbereitung | Aus dem Log von Lauf `48360396669`, Job „build & test“ belegen: LTS-Vorlauf installiert nur `--runtime dotnet`; ASP.NET-Core-Tests laufen mit `dotnet-version: '10.0.x'` erfolgreich | Offen | — |
| 9 | Konfiguration | `global.json` im Wurzelverzeichnis anlegen (`sdk.version` `11.0.101`, `rollForward` `latestFeature`, `allowPrerelease` `false`, keine weiteren Schlüssel) | Offen | — |
| 10 | CI | `pr-staging-ci.yml:75–78` (Job `static-checks`): Schrittname `Setup .NET 11 SDK (+ .NET 10 runtime, transitional)`, `dotnet-version` als Blockskalar mit Zeilen `11.0.x` und `10.0.x`, Übergangskommentar darüber | Offen | — |
| 11 | CI | `pr-staging-ci.yml:124–127` (Job `build-and-test`): einheitliche Setup-Form wie Nr. 10 | Offen | — |
| 12 | CI | `pr-staging-ci.yml:204–207` (Job `os-interface-tests`): einheitliche Setup-Form wie Nr. 10 | Offen | — |
| 13 | CI | `staging-ci.yml:69–72` (Job `static-checks`): einheitliche Setup-Form wie Nr. 10 | Offen | — |
| 14 | CI | `staging-ci.yml:104–107` (Job `build-and-test`): einheitliche Setup-Form wie Nr. 10 | Offen | — |
| 15 | CI | `staging-ci.yml:181–184` (Job `os-interface-tests`): einheitliche Setup-Form wie Nr. 10 | Offen | — |
| 16 | CI | `release.yml:36–39`: einheitliche Setup-Form wie Nr. 10 | Offen | — |
| 17 | CI | `security-scan.yml:29–32`: einheitliche Setup-Form wie Nr. 10 | Offen | — |
| 18 | CI | `build-and-package/action.yml:23–26`: einheitliche Setup-Form wie Nr. 10 | Offen | — |
| 19 | CI | `build-and-package/action.yml:3`: „Provisions the .NET 10 SDK, …“ → „Provisions the .NET 11 SDK (plus, transitionally, the .NET 10 runtime), …“ (ohne Neuumbruch der Zeilen 4–8) | Offen | — |
| 20 | Hooks | `.githooks/pre-push:56` Fehlermeldung → „Install the .NET 11 SDK (see global.json) or set SKIP_COVERAGE_HOOK=1 for this push.“; Dateimodus `100755` erhalten | Offen | — |
| 21 | Dokumentation | `README.md:56`: .NET 11 SDK (≥ 11.0.101, `global.json`) plus übergangsweise .NET-/ASP.NET-Core-Laufzeit 10.0 (bzw. vorhandenes .NET-10-SDK); Badge Zeile 7 unverändert | Offen | — |
| 22 | Dokumentation | `docs/GUIDE_Installation.md:6` „Letzte Aktualisierung“ auf Umsetzungsdatum | Offen | — |
| 23 | Dokumentation | `docs/GUIDE_Installation.md:12` „.NET 10 SDK.“ → „.NET 11 SDK (11.0.101 oder neuer; festgelegt über `global.json` im Repository-Wurzelverzeichnis).“ | Offen | — |
| 24 | Dokumentation | `docs/GUIDE_Installation.md`: neuen Punkt unter Zeile 12 für die übergangsweise .NET- und ASP.NET-Core-Laufzeit 10.0 einfügen | Offen | — |
| 25 | Dokumentation | `docs/GUIDE_Installation.md:17` (danach Zeile 18) „Optional: Visual Studio 2022 oder neuer …“ → „Optional: eine Visual-Studio-Version mit Unterstützung für das .NET-11-SDK, mit ASP.NET-/Web-Workload.“ (ohne konkrete Versionsnummer) | Offen | — |
| 26 | Dokumentation | `docs/RELEASE_NOTES.md` EN-Eintrag oben unter „Important Notes Before Update“ (11er-SDK zum Bauen, 10er-SDK in der CI nur als Laufzeitträger, Entwicklervoraussetzungen, Visual Studio) | Offen | — |
| 27 | Dokumentation | `docs/RELEASE_NOTES.md` DE-Eintrag oben unter „Wichtige Hinweise vor dem Update“ (gespiegelt zu Nr. 26) | Offen | — |
| 28 | Dokumentation | `docs/help/` auf SDK-Angaben prüfen (P9.2, kein Änderungsbedarf erwartet) | Offen | — |
| 29 | Tests | P0.1–P0.2: `dotnet --version`, `--list-sdks`, `--list-runtimes`; `NETCoreSdkVersion` = 11.0.101, `TargetFramework` = `net10.0` | Offen | — |
| 30 | Tests | P0.3–P0.5: `global.json`-Gegenproben im Scratchpad (Kopie → 11.0.101; `11.0.999` und `10.0.100` mit `latestFeature` → Exit ≠ 0) | Offen | — |
| 31 | Tests | P0.6a–f: simulierte Parallelinstallation 10er- und 11er-SDK (Junctions + Platzhalter `sdk/10.0.405`): Auswahl `sdk\11.0.101` im Repository, Gegenprobe mit 10er-Festlegung wählt Platzhalter, ohne `global.json` gewinnt 11.0.101; Aufräumen nur mit `rmdir` ohne `/s` | Offen | — |
| 32 | Tests | P1 Job `static-checks`: `dotnet clean`, Restore, Gate 1, Gate 2 (`DOTNET_CLI_UI_LANGUAGE=en`, keine zusätzlichen Befunde gegenüber Vorher-Lauf), Gate 3 Exit 0 | Offen | — |
| 33 | Tests | P1.4 Warnungsvergleich Gate 3 nach Code mit Anzahl gegen Vorher-Lauf und Lauf `48360396669`; neue Codes außer NU1902/NU1903 benennen bzw. beheben | Offen | — |
| 34 | Tests | P2 Job `build-and-test`: Restore, Testbuild, reguläre Tests 0 Fehler, ReportGenerator 5.5.11 (`--tool-path`), Abdeckung ≥ 70 % | Offen | — |
| 35 | Tests | P3 Job `os-interface-tests`: Playwright-Installation ohne `--with-deps`, OsInterface-Tests; bei Fehlschlag Retry-Skript und Einzelwiederholung | Offen | — |
| 36 | Tests | P4 Release-Gate (`Category!=OsInterface`) Exit 0 | Offen | — |
| 37 | Tests | P5 Publish win-x64/linux-x64 self-contained, Ausgabe nicht leer, gebündelte Laufzeitversion 10.0.x festhalten und Advisory-Bereichen gegenüberstellen; danach Restore | Offen | — |
| 38 | Tests | P6.1–P6.2 Build `VideoPlayer.sln` Debug und Release Exit 0 | Offen | — |
| 39 | Tests | P6.3 volle Testsuite ungefiltert grün; instabile Tests ggf. einzeln mehrfach wiederholen und nennen | Offen | — |
| 40 | Tests | P6.4 `MarkdownLinkCheck.Tests` Exit 0 | Offen | — |
| 41 | Tests | P7.1 `sh -n .githooks/pre-push` Exit 0, Modus `100755` | Offen | — |
| 42 | Tests | P7.2a Restprüfung `git grep -E "NET 10 SDK\|Visual Studio 20[0-9]{2}"` (ohne `.gitignore`, `docs/features`, `docs/projects`, `docs/RELEASE_NOTES.md`) → keine Treffer (vorher 5: Hook, `action.yml:3`, README, Leitfaden Zeile 12 und Visual-Studio-Zeile 17) | Offen | — |
| 43 | Tests | P7.2b–e Positivprüfung: Schrittname `Setup .NET 11 SDK (+ .NET 10 runtime, transitional)` genau 9-mal in `.github`, kein alter Schrittname; neue Beschreibung `action.yml:3` genau 1-mal; `Visual.Studio` im Leitfaden genau 1 Treffer (neue Formulierung); „.NET 11 SDK“ in Hook, README und Leitfaden | Offen | — |
| 44 | Tests | P7.3 echter Commit läuft durch `pre-commit` (SecretScan, MarkdownLinkCheck) mit Exit 0 | Offen | — |
| 45 | Tests | P8.1 YAML-/Strukturskript: alle Dateien gültiges YAML, genau 9 `setup-dotnet@v6`-Schritte, `with` genau `dotnet-version` (gültig laut Eingabeliste `v6`), Werte genau `[11.0.x, 10.0.x]`, keine SDK-Erzwingung in `env:`/`run:` | Offen | — |
| 46 | Tests | P8.1 Gegenproben des Strukturskripts: `dotnet-runtime`, dritte Version `9.0.x`, fehlende Zeile `10.0.x` → Skript schlägt jeweils fehl | Offen | — |
| 47 | Tests | P8.2 `git grep`: `dotnet-version` genau 9, `11.0.x`/`10.0.x`-Zeilen genau 18, keine Treffer für `dotnet-runtime\|DOTNET_ROOT\|DOTNET_INSTALL_DIR\|MSBuildSDKsPath\|dotnet-install\|global-json-file\|skip-lts-prepass` | Offen | — |
| 48 | Tests | P8.3 Diff `.github`: nur die 9 Setup-Schritte und `action.yml:3` geändert, `WarningsNotAsErrors` byteidentisch | Offen | — |
| 49 | Tests | P8.4 `global.json` versioniert, genau die drei Schlüssel unter `sdk` | Offen | — |
| 50 | Tests | P9.1 MarkdownLinkCheck über geänderte Markdown-Dateien Exit 0 | Offen | — |
| 51 | Abschluss | Commits auf dem Schritt-Branch (deutsch, `GIT_AUTHOR_NAME`/`GIT_COMMITTER_NAME` „Claude (Softwareschmiede Bot)“, `Co-Authored-By`): `global.json` + Workflows/Action; Hook/Doku/Release Notes; Code-Behebungen nur falls nötig in eigenen Commits | Offen | — |
| 52 | Abschluss | Handover: Stand, Entscheidungen (`latestFeature`, zweite `dotnet-version`-Zeile `10.0.x` statt der in `v6` fehlenden Eingabe `dotnet-runtime`, LTS-Vorlauf nicht tragfähig, Übergangstexte „.NET 10 runtime“) | Offen | — |
| 53 | Abschluss | Handover/Bericht: Gate 2 „AK3 nicht erfüllt, vorbestehend, datumsbedingt“ mit Datumsbeleg; Hinweis, dass `staging`/`main`/wöchentliche Prüfung ebenfalls rot sind; Befunde ohne Gate-Bruch mit Anzahl; alle Abweichungen (Windows, `--with-deps`, `--tool-path`, `dotnet clean`, Simulation, Wiederholungen) | Offen | — |
| 54 | Abschluss | Handover-Hinweise für Projektschritt 2: zweite `dotnet-version`-Zeile `10.0.x` samt Kommentar an allen 9 Stellen entfernen, Schrittnamen auf `Setup .NET 11 SDK` kürzen, Zusatz in `action.yml:3` streichen, Playwright-Pfade `net10.0` → `net11.0`, Laufzeithinweis 10.0 in README/Leitfaden/Release Notes entfernen, Gate-2-Advisories per Paketwelle beheben, `global.json` beibehalten | Offen | — |
