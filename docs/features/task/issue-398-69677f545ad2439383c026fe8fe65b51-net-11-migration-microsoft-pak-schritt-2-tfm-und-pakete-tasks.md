# Tasks: Umstellung auf .NET 11 und Anhebung der Microsoft-Paketlinie (Projekt #398, Schritt 2)

| # | Bereich | Aufgabe | Status | Testnachweis |
|---|---------|---------|--------|--------------|
| 1 | Organisation | Bearbeiter-Eintrag Schritt 2 in `handover.md` (Status „aktiv“) per `step:`-Commit auf dem Projekt-Branch über temporären Worktree, danach Projekt-Branch in den Schritt-Branch mergen | Offen | — |
| 2 | Organisation | Bei Unterbrechung: Arbeitsstand als `step:` auf dem Schritt-Branch, Bearbeiter-Status „pausiert“ auf dem Projekt-Branch (`AGENTS.md` §5) | Offen | — |
| 3 | Organisation | Ausgangsgraph `dotnet list VideoPlayer.sln package --include-transitive` vor Änderungen protokollieren | Offen | — |
| 4 | Organisation | Alt-Datenbank `alt.db` aus dem Ausgangsstand erzeugen (Anwendungsstart mit eigener Verbindungszeichenfolge) | Offen | — |
| 5 | Pakete – msTools | Releases von `martin-stromberg/msTools.Updater` per `gh release list` ermitteln, höchste SemVer-Version wählen | Offen | — |
| 6 | Pakete – msTools | ~~Releases von `martin-stromberg/msTools.Backup` per `gh release list` ermitteln~~ — **entfällt** (Anwenderentscheidung 2026-12-14, Planänderung: `msTools.Backup` bleibt bei `1.1.0-RC.4`, separates Issue für den echten .NET-11-Upgrade mit Major-Wechsel) | Entfällt | — |
| 7 | Pakete – msTools | Neue nupkg `msTools.Updater` nach `lib/packages` laden, alte nupkg per `git rm` entfernen | Offen | — |
| 8 | Pakete – msTools | ~~Neue nupkg `msTools.Backup` nach `lib/packages` laden~~ — **entfällt** (siehe Zeile 6, `msTools.Backup.1.1.0-RC.4.nupkg` bleibt unverändert liegen) | Entfällt | — |
| 9 | Pakete – msTools | `PackageReference` `msTools.Updater` in `VideoWebPlayer.csproj` und `VideoWebPlayer.Tests.csproj` anheben | Offen | — |
| 10 | Pakete – msTools | ~~`PackageReference` `msTools.Backup` in `VideoWebPlayer.csproj` anheben~~ — **entfällt** (siehe Zeile 6, `PackageReference`-Version bleibt `1.1.0-RC.4`) | Entfällt | — |
| 11 | Zielframework | `VideoWebPlayer/VideoWebPlayer.csproj` auf `net11.0` umstellen (Hot-Reload-Eigenschaft unverändert lassen) | Offen | — |
| 12 | Zielframework | `VideoWebPlayer.Client/VideoWebPlayer.Client.csproj` auf `net11.0` umstellen | Offen | — |
| 13 | Zielframework | `VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` auf `net11.0` umstellen | Offen | — |
| 14 | Zielframework | `tools/MarkdownLinkCheck/MarkdownLinkCheck.csproj` auf `net11.0` umstellen | Offen | — |
| 15 | Zielframework | `tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj` auf `net11.0` umstellen | Offen | — |
| 16 | Zielframework | `tools/SecretScan/SecretScan.csproj` auf `net11.0` umstellen | Offen | — |
| 17 | Pakete – Microsoft | Gemeinsame Zielversion (neueste stabile 11.0.x, ≥ 11.0.1) per `dotnet package search` ermitteln | Offen | — |
| 18 | Pakete – Microsoft | 6 Microsoft-Einträge in `VideoWebPlayer.csproj` auf die Zielversion heben | Offen | — |
| 19 | Pakete – Microsoft | 3 Microsoft-Einträge in `VideoWebPlayer.Client.csproj` auf die Zielversion heben | Offen | — |
| 20 | Pakete – Microsoft | 4 Microsoft-Einträge in `VideoWebPlayer.Tests.csproj` auf die Zielversion heben | Offen | — |
| 21 | Pakete – Microsoft | Festlegung `Microsoft.Bcl.Cryptography` anheben oder bei NU1510 entfernen, Kommentar aktualisieren | Offen | — |
| 22 | Pakete – Microsoft | Festlegung `Microsoft.Extensions.Validation` anheben oder bei NU1510 entfernen, Kommentar aktualisieren | Offen | — |
| 23 | Pakete – Sicherheit | `System.IdentityModel.Tokens.Jwt` nach JwtBearer-Abhängigkeit bestimmen, IdentityModel-Versionen im Graphen einheitlich | Offen | — |
| 24 | Pakete – übrige | NU-Befunde nach Restore auswerten (NU1510/NU1605/NU1608/NU1701/NU190x) und nach Bedarfskriterien auflösen | Offen | — |
| 25 | Pakete – übrige | Transitiven Graphen auf verbliebene `Microsoft.*` 10.0.x prüfen (`dotnet nuget why`), auflösen oder begründen | Offen | — |
| 26 | Pakete – Serilog | Serilog-Entscheidung nach Build: unverändert lassen oder bei nachgewiesenem Abbruch minimal anheben, dokumentieren | Offen | — |
| 27 | Build | Debug-Build `net11.0` fehlerfrei, Compilerfehler über Ersatz-APIs beheben | Offen | — |
| 28 | Build | Release-Build `net11.0` fehlerfrei, Warnungen gegen Ausgangswert (139) vergleichen | Offen | — |
| 29 | Statische Analyse | Gate 3 mit unveränderter `WarningsNotAsErrors`-Liste fehlerfrei, neue Warnungen über Ersatz-APIs beheben | Offen | — |
| 30 | Datenbank | `dotnet ef migrations has-pending-model-changes` nach der Anhebung ausführen und Ergebnis dokumentieren | Offen | — |
| 31 | Datenbank | (bedingt) Migration erzeugen und Operationen prüfen, leere Migration wieder entfernen | Offen | — |
| 32 | Datenbank | (bedingt) `VideoWebPlayerBackupData.OptionalRestoreTables`/`OptionalRestoreColumns`/`OptionalRestore*Defaults` ergänzen | Offen | — |
| 33 | Datenbank | (bedingt) Bei Konventionsänderung an Unique-Index/Fremdschlüssel/Löschverhalten: fachlich bewerten, Migration behalten oder bisherige Festlegung in `OnModelCreating` ausdrücklich beibehalten, Entscheidung in Paketmatrix | Offen | — |
| 34 | Start | Start mit `alt.db`: kein Fehler, `dotnet ef migrations list` ohne „(Pending)“ | Offen | — |
| 35 | Start | Start ohne Datenbank: Datenbank angelegt, Migrationen angewendet | Offen | — |
| 36 | Hot Reload | Bewertung (a) Runtimeconfig-Schalter, (b) `dotnet watch` ohne Opt-in, (c) Opt-in unter `net11.0` dokumentieren | Offen | — |
| 37 | CI | `pr-staging-ci.yml`: 3 Setup-Schritte auf `11.0.x`, Übergangskommentar und Schrittnamen anpassen | Offen | — |
| 38 | CI | `staging-ci.yml`: 3 Setup-Schritte auf `11.0.x`, Übergangskommentar und Schrittnamen anpassen | Offen | — |
| 39 | CI | `release.yml`: Setup-Schritt auf `11.0.x`, Kommentar und Schrittname anpassen | Offen | — |
| 40 | CI | `security-scan.yml`: Setup-Schritt auf `11.0.x`, Kommentar und Schrittname anpassen | Offen | — |
| 41 | CI | `build-and-package/action.yml`: Beschreibung Zeile 3 und Setup-Schritt auf `11.0.x` anpassen | Offen | — |
| 42 | CI | Playwright-Pfad in `pr-staging-ci.yml` (Zeile 231) auf `net11.0` umstellen | Offen | — |
| 43 | CI | Playwright-Pfad in `staging-ci.yml` (Zeile 208) auf `net11.0` umstellen | Offen | — |
| 44 | CI | ReportGenerator-Version mit `tools/net11.0`-Asset ermitteln (Begründung: natives Asset statt Roll-Forward über die Hauptversion, nicht Lauffähigkeit) | Offen | — |
| 45 | CI | ReportGenerator-Version in `pr-staging-ci.yml` (Zeile 157) anheben | Offen | — |
| 46 | CI | ReportGenerator-Version in `staging-ci.yml` (Zeile 136) anheben | Offen | — |
| 47 | Dokumentation | `README.md` Zeile 7: Badge auf .NET 11 | Offen | — |
| 48 | Dokumentation | `README.md` Zeile 56: Übergangssatz zur .NET-10-Laufzeit entfernen | Offen | — |
| 49 | Dokumentation | `docs/GUIDE_Installation.md` Zeile 13: .NET-10-Laufzeit entfernen, Kopfdatum aktualisieren | Offen | — |
| 50 | Dokumentation | `docs/RELEASE_NOTES.md`: EN-Eintrag „Important Notes Before Update“ | Offen | — |
| 51 | Dokumentation | `docs/RELEASE_NOTES.md`: DE-Eintrag „Wichtige Hinweise vor dem Update“ | Offen | — |
| 52 | Dokumentation | Repositoryweite Restsuche nach `net10`/`10.0.x`/`.NET 10`/`NET-10` und Bewertung jedes Treffers | Offen | — |
| 53 | Nachweise | `paketmatrix-schritt-2.md` anlegen: TFM-Assets, Entscheidung, Begründung je direkter `PackageReference` aller sechs Projekte | Offen | — |
| 54 | Nachweise | Paketmatrix: Lizenz und neue Hauptversion je Paket, Release-Build- und CI-Skript-Beleg je neuer Hauptversion | Offen | — |
| 55 | Nachweise | Paketmatrix: msTools-Prüfung (Befehle, Tags, Wahl), Ersatz-APIs, Modellvergleich, Serilog, Hot Reload, Sicherheitsaudit vorher/nachher | Offen | — |
| 56 | Nachweise | Paketmatrix Punkt (8): Laufnachweise (Befehl, Exit-Code, Zahlen) für CI-äquivalenten Lauf E.1–E.10, Anwendungsstart, Publish, Builds, volle Suite, Linkprüfer, Secret-Scanner, jeden Einzellauf der instabilen Tests | Offen | — |
| 57 | Nachweise | Paketmatrix Punkt (9): msTools-Belegklassen (`MsToolsUpdaterIntegrationTests`, `AutoUpdateProtectedFilesTests`, `UpdateSettingsServiceTests*`, `UpdatesPageE2ETests`, `VideoWebPlayerBackupFacadeTests`, `RestoreBackupJobServiceTests`, `BackupUploadE2ETests`, `VideoWebPlayerBackupDataTests*`) mit Lane und Ergebnis aus TRX | Offen | — |
| 58 | Nachweise | ReportGenerator-Zeile der Paketmatrix und Release Notes mit korrigierter Begründung (kein „5.5.11 liefe nicht“) | Offen | — |
| 59 | Tests | (bedingt) Alt-Backup-Regressionstest gegen echtes SQLite in `VideoWebPlayerBackupDataTests_{Migrationsthema}` | Offen | — |
| 60 | Tests | (bedingt) Roundtrip-Test des aktuellen Backups inklusive neuer Struktur | Offen | — |
| 61 | Tests | (bedingt) SQLite-Test Unique-Index: Duplikat scheitert, erlaubte Kombinationen gespeichert, Gegenprobe ohne Index schlägt fehl | Offen | — |
| 62 | Tests | (bedingt) SQLite-Test Fremdschlüssel: abhängiger Datensatz ohne Prinzipal scheitert, Gegenprobe | Offen | — |
| 63 | Tests | (bedingt) SQLite-Test Löschverhalten: Löschen des Prinzipals bewirkt festgelegtes Verhalten (Kaskade/Null/Abbruch), Gegenprobe | Offen | — |
| 64 | Tests | (bedingt) Migrationstest über Bestandsdaten nach Muster `SetupsSingleRowMigrationTests` (Vorgänger-Migration, Roh-SQL-Seed, Migration gelingt) | Offen | — |
| 65 | Verifikation | Gate 1 Formatprüfung lokal | Offen | — |
| 66 | Verifikation | Gate 2 Sicherheitsprüfung mit `DOTNET_CLI_UI_LANGUAGE=en`, keine Befunde, kein Paket auf `11.0.0` | Offen | — |
| 67 | Verifikation | Testbuild Release (`-p:NoWarn=NU1903`) | Offen | — |
| 68 | Verifikation | Reguläre Lane mit Abdeckungserfassung (Gate 4a) | Offen | — |
| 69 | Verifikation | Gate 4b wie in der CI ohne Roll-Forward-Variable mit `COREHOST_TRACE=1`: Asset `tools\net11.0\any`, Framework `Microsoft.NETCore.App` 11.0.x, `runtimeconfig.json` mit `"tfm": "net11.0"`, Schwelle ≥ 70 % | Offen | — |
| 70 | Verifikation | Playwright-Installation mit wörtlichem Workflow-Befehl über `net11.0`-Pfad | Offen | — |
| 71 | Verifikation | OsInterface-Lane plus `Retry-FlakyTests.ps1`/`Analyze-FlakyTestResults.ps1` | Offen | — |
| 72 | Verifikation | Volle ungefilterte Debug-Suite `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` | Offen | — |
| 73 | Verifikation | `MarkdownLinkCheck.Tests` (6/6) und Linkprüfer-Lauf | Offen | — |
| 74 | Verifikation | Secret-Scanner-Lauf (`--root . --solution VideoPlayer.sln`) mit Exit 0 | Offen | — |
| 75 | E2E-Tests | Instabiler Test `Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage` 5× einzeln | Offen | — |
| 76 | E2E-Tests | Instabiler Test `LiveTv_ClipRun_RendersAggregatedBlockRow_WithInlineDetail` 5× einzeln | Offen | — |
| 77 | E2E-Tests | Instabiler Test `Sendeplan_ClipFillBlock_ShowsBlockCardAndDetailOverlay` 5× einzeln | Offen | — |
| 78 | Verifikation | Publish `win-x64`: Exit 0, Runtimeconfig `net11.0` mit `includedFrameworks` ≥ 11.0.1, `runtimepack.*` in `deps.json` ≥ 11.0.1, native Assets, msTools-DLLs, keine Hot-Reload-Datei | Offen | — |
| 79 | Verifikation | Publish `linux-x64`: Exit 0, Runtimeconfig `net11.0` mit `includedFrameworks` ≥ 11.0.1, `runtimepack.*` in `deps.json` ≥ 11.0.1, `libSkiaSharp.so`/`libe_sqlite3.so`, msTools-DLLs | Offen | — |
| 80 | Verifikation | `dotnet list VideoPlayer.sln package`: alle Microsoft-Einträge der Linie einheitlich ≥ 11.0.1 | Offen | — |
| 81 | Organisation | `handover.md` Abschnitt Schritt 2 nach Vorlage auf dem Schritt-Branch, Verweis auf Paketmatrix, Abschnitt „Für den Prüfer: per NU1510 entfernte Einträge“ (oder „keine“) | Offen | — |
