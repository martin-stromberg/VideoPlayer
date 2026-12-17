# Serilog-Paketmatrix Schritt 3: Logging auf der 11er-Linie

Dauerhafter Beleg zu Issue #398, Schritt 3 (Logging): verhaltenerhaltende Absicherung der Serilog-Pipeline
unter `net11.0` und Anhebung der Serilog-Pakete auf die stabile 11er-Linie nach nachgewiesener Kompatibilität.
Ergänzt `docs/projects/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak/handover.md`
und `paketmatrix-schritt-2.md`. Stand der Belege: 2026-12-16, SDK 11.0.101, Windows 11 x64.

## 1. Paketentscheidung

Die NuGet-Versionlisten der vier direkten Serilog-Pakete wurden vor der Umsetzung erneut abgefragt
(Flat-Container `https://api.nuget.org/v3-flatcontainer/<paket>/index.json`, 2026-12-16): Neueste stabile
11er-Version von `Serilog.AspNetCore` und `Serilog.Settings.Configuration` ist unverändert **11.0.1**
(neuere `11.0.2-dev-*`-Einträge sind Vorabversionen und keine Kandidaten); `Serilog.Sinks.Console` steht bei
**6.1.2**, `Serilog.Sinks.File` bietet zwar eine 8.0.0, die evidenzbasiert nicht angehoben wird (siehe
Abschnitt 3). Ergebnis: Anhebung wie geplant, kein Rückfall.

| Paket | Alt | Neu | Art der Änderung | Lizenz (Nuspec `<license type="expression">`) | NuGet-Status |
|---|---|---|---|---|---|
| `Serilog.AspNetCore` | 10.0.0 | **11.0.1** | Hauptversionsanhebung | Apache-2.0 | gelistet, keine Deprecation-/Vulnerability-Metadaten |
| `Serilog.Settings.Configuration` | 10.0.1 | **11.0.1** | Hauptversionsanhebung | Apache-2.0 | gelistet, keine Deprecation-/Vulnerability-Metadaten |
| `Serilog.Sinks.Console` | 6.1.1 | **6.1.2** | Kohärenz-Patch (kleinste kohärente Auflösung, s. u.) | Apache-2.0 | gelistet, keine Deprecation-/Vulnerability-Metadaten |
| `Serilog.Sinks.File` | 7.0.0 | **7.0.0 (unverändert)** | keine | Apache-2.0 | gelistet, keine Deprecation-/Vulnerability-Metadaten |

Transitiv aufgelöst (Beleg: `dotnet list VideoWebPlayer/VideoWebPlayer.csproj package --include-transitive`):
`Serilog` **4.4.2** (zuvor 4.3.0), `Serilog.Extensions.Hosting` **11.0.1** (zuvor 10.0.0),
`Serilog.Extensions.Logging` **11.0.1** (zuvor 10.0.0), `Serilog.Formatting.Compact` **3.1.0** (zuvor 3.0.0),
`Serilog.Sinks.Debug` **3.0.1** (zuvor 3.0.0). Alle neun Nuspecs nennen `Apache-2.0` als Lizenzexpression
(`https://licenses.nuget.org/Apache-2.0`); kein GPL/AGPL-Risiko. Lizenzbeleg: lokale Nuspec-Auswertung der
installierten Pakete am 2026-12-16.

**Warum Console 6.1.2 kein freiwilliges Feature-Upgrade ist:** `Serilog.AspNetCore 11.0.1` verlangt in seiner
`net11.0`-Abhängigkeitsgruppe `Serilog.Sinks.Console >= 6.1.2` (Nuspec-Beleg unten). Ein direkter Pin 6.1.1
würde nach NuGets Direct-dependency-wins-Regel NU1605 erzeugen; Unterdrücken neuer Warnungen ist im Projekt
verboten. 6.1.2 ist damit der kleinste kohärente Patch. **Warum File 7.0.0 bleibt:** dieselbe Gruppe verlangt
`Serilog.Sinks.File >= 7.0.0`; die vorhandene 7.0.0 ist exakt die vom 11er-Paket deklarierte Untergrenze und
damit die kleinste kohärente Auflösung. Die Anforderung verlangt für den Sink keine neue Hauptversion.

## 2. TFM-/Abhängigkeitsmatrix

TFM-Assets aus den `lib/`-Ordnern der installierten Pakete (lokaler NuGet-Cache, 2026-12-16):

| Paket | Version | `lib/`-Assets | Unter `net11.0` gewählt |
|---|---|---|---|
| `Serilog.AspNetCore` | 11.0.1 | net10.0, **net11.0**, net462, netstandard2.0, netstandard2.1 | net11.0 (exakt) |
| `Serilog.Settings.Configuration` | 11.0.1 | net10.0, **net11.0**, net462, netstandard2.0 | net11.0 (exakt) |
| `Serilog.Extensions.Hosting` | 11.0.1 | net10.0, **net11.0**, net462, netstandard2.0, netstandard2.1 | net11.0 (exakt) |
| `Serilog.Extensions.Logging` | 11.0.1 | net10.0, **net11.0**, net462, netstandard2.0, netstandard2.1 | net11.0 (exakt) |
| `Serilog.Sinks.Console` | 6.1.2 | net10.0, net462, net471, net6.0, net8.0, net9.0, netstandard2.0 | net10.0 (kompatibel) |
| `Serilog` | 4.4.2 | net10.0, net462, net471, net6.0, net8.0, net9.0, netstandard2.0 | net10.0 (kompatibel) |
| `Serilog.Formatting.Compact` | 3.1.0 | net10.0, net462, net471, net6.0, net8.0, net9.0, netstandard2.0 | net10.0 (kompatibel) |
| `Serilog.Sinks.Debug` | 3.0.1 | net10.0, net462, net471, net6.0, net8.0, net9.0, netstandard2.0 | net10.0 (kompatibel) |
| `Serilog.Sinks.File` | 7.0.0 | net462, net471, net6.0, net8.0, net9.0, netstandard2.0 | net9.0 (kompatibel) |

`net11.0`-Abhängigkeitsgruppe von `Serilog.AspNetCore 11.0.1` (Nuspec): `Serilog.Extensions.Hosting 11.0.1`,
`Serilog.Formatting.Compact 3.1.0`, `Serilog.Settings.Configuration 11.0.1`, `Serilog.Sinks.Console 6.1.2`,
`Serilog.Sinks.Debug 3.0.1`, `Serilog 4.4.2`, `Serilog.Sinks.File 7.0.0` — exakt die aufgelöste Kombination.
`Serilog.Settings.Configuration 11.0.1` verlangt `Microsoft.Extensions.Configuration.Binder >= 11.0.0` und
`Microsoft.Extensions.DependencyModel >= 11.0.0`; die Microsoft-Linie steht im Projekt seit Schritt 2 auf 11.0.1.

**Transparenz zum File-Sink:** 7.0.0 hat unter `net11.0` kein näheres Asset als `net9.0`, während die nicht
angewählte Hauptversion 8.0.0 ein `net10.0`-Asset besitzt. Die Entscheidung für 7.0.0 ist nicht aus der
Paketnummer abgeleitet, sondern über Restore, NuGet-Graph, Datei-/Aufbewahrungstests mit echtem Schreiben,
den Kindprozess-Test, die reale Prozessabnahme und die Publish-Läufe belegt (Abschnitte 5–8).

## 3. Schemaaussage und Release-Hinweise

Keine Konfigurationsschemaänderung: `appsettings.json`, `appsettings.Development.json`,
`appsettings.Production.json` und `appsettings.Testing.json` sind unverändert. Für
`Serilog.Settings.Configuration 11.0.x` ist kein Konfigurationsschema-Bruch dokumentiert; die wirksame
Konfiguration ist zusätzlich durch `SerilogConfigurationTests` abgesichert. Relevanter Release-Hinweis:
`Serilog.AspNetCore 11.0.0` ändert das Verhalten des optionalen Request-Loggings bei abgebrochenen Anfragen —
die Anwendung verwendet `UseSerilogRequestLogging` nicht (einzige Produktivverwendung ist das Host-Logging
über `Program.cs`/`SerilogSetupExtensions`); der Hinweis ist daher nicht tragend. Das Setup wurde
verhaltenerhaltend in die interne Erweiterung `SerilogSetupExtensions.UseVideoWebPlayerSerilog` ausgelagert
(gleiche Kette `ReadFrom.Configuration` → `ReadFrom.Services` → `Enrich.FromLogContext`); Reihenfolge und
Konfigurationseingang in `Program.cs` sind unverändert.

## 4. Mutationstests (Gegenprobe der neuen Tests)

Uncommitted durchgeführte Mutationen mit anschließendem vollständigem Revert (`git checkout HEAD --` bzw.
Rücknahme der Dateiänderung), jeweils `dotnet test` in Debug gefiltert:

| Mutation | Erwarteter Befund | Tatsächlicher Befund |
|---|---|---|
| `Enrich.FromLogContext()` aus `SerilogSetupExtensions` entfernt **und** `"Enrich": ["FromLogContext"]` aus `appsettings.json` entfernt | `LogContextProperty_IsPresentOnCapturedLogEvent` schlägt fehl | schlug fehl (1/1) — die Anreicherung ist redundant über Code **und** Konfiguration abgesichert; die Mutation nur einer der beiden Quellen ließ den Test erwartbar grün (zwischendurch verifiziert) |
| Console-Sink-Eintrag aus `Serilog:WriteTo` in `appsettings.json` entfernt | alle `SerilogConsoleTests` schlagen fehl | 4/4 fehlgeschlagen, 0 bestanden |
| `retainedFileCountLimit` in `appsettings.json` von 3 auf 5 gesetzt | Aufbewahrungs- und Konfigurationstest schlagen fehl | `FileSink_AppliesRetainedFileCountLimit_WhenOpeningFile` und `BaseConfiguration_ContainsConsoleAndFileSink_WithRetentionArguments` fehlgeschlagen (2/2) |

Nach dem Revert aller Mutationen: alle 20 neuen Serilog-Tests wieder grün.

## 5. Reale Prozessabnahme

Ablauf (2026-12-16, Windows 11 x64, SDK 11.0.101):

1. `dotnet publish VideoWebPlayer/VideoWebPlayer.csproj -c Release -o <scratch>/app` → Exit 0 (frische
   Release-Veröffentlichung, framework-abhängig).
2. `<scratch>/app/Data`, `<scratch>/app/home` und `<scratch>/app/tmp` erzeugt; ein temporärer
   .NET-Prozessstarter (Scratch-Verzeichnis, kein Repositorybestandteil) startete `dotnet <scratch>/app/VideoWebPlayer.dll`
   mit WorkingDirectory `<scratch>/app`, `UseShellExecute=false`, umgeleiteten stdout/stderr und einer aus
   `Environment.Clear()` neu aufgebauten Whitelist-Umgebung exakt gemäß Plan (`Path`+`SystemRoot`/`USERPROFILE`/`TEMP`/`TMP`
   auf Windows, `ASPNETCORE_ENVIRONMENT`/`DOTNET_ENVIRONMENT=Testing`, paarweise Levelwerte `Information`,
   exakter absoluter SQLite-Pfad `Data Source=<scratch>/app/Data/WebVideoPlayer.db`, JWT-Testwerte,
   `Mdns__Enabled=false`, AutoUpdate vollständig deaktiviert).
3. stdout/stderr wurden asynchron zeilenweise gelesen und in `<scratch>/stdout.log` bzw. `<scratch>/stderr.log`
   gespiegelt; nach den Startmarkern wurde der Prozess mit `Kill(entireProcessTree: true)` beendet und maximal
   zehn Sekunden über `WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(10))` gewartet.

Ergebnis (Belegausschnitte, Rohlogs temporär im Feature-Verzeichnis):

- stdout enthielt `Now listening on: http://127.0.0.1:56095` (dynamisch zugewiesener Port),
  `Application started.`, `Hosting environment: Testing` und `Content root path:` gefolgt vom vollständigen
  Scratch-Pfad `...\vwp-schritt3-abnahme\app` — exakt dem erwarteten temporären Arbeitsverzeichnis.
- stderr war vollständig leer (0 Bytes); weder stdout noch stderr enthielten `Unhandled exception` oder eine
  unbehandelte Startausnahme.
- `<scratch>/app/Logs/web-20261216.log` existierte mit 10.568 Bytes und enthielt Start-/Hosting-Einträge
  (`Now listening on`/`Application started`/`Hosting environment`, 3 Treffer) sowie die erwarteten
  EF-Migrations-Warnungen eines frischen Starts.
- Exit-Code des Kindprozesses nach dem bewussten Abbruch: -1 (kein Erfolgskriterium; Erfolgskriterien sind
  die vorherigen Marker und der Dateibefund). Prozessstarter selbst: Exit 0.

Die Scratch-Veröffentlichung und der Prozessstarter wurden nach der Dokumentation entfernt; sie waren nie
Repositorybestandteil.

## 6. Lokale Pflichtläufe

Aus dem Repository-Wurzelverzeichnis, SDK 11.0.101. Rohprotokolle/TRX temporär im Feature-Verzeichnis
(`evidence/`), nicht im Projektordner.

| # | Befehl | Exit | Ergebnis |
|---|--------|------|----------|
| 1 | `dotnet restore VideoPlayer.sln` | 0 | ohne NU1605/NU1608/NU1107 |
| 2 | `dotnet build VideoPlayer.sln -c Debug` | 0 | 0 Fehler |
| 3 | `dotnet build VideoPlayer.sln -c Release` | 0 | 0 Fehler |
| 4 | `dotnet format VideoPlayer.sln --verify-no-changes --no-restore --severity error` | 0 | keine Abweichung |
| 5 | Security-Scan `dotnet list VideoPlayer.sln package --vulnerable --include-transitive` (en) | 0 | keine Treffer für `has the following vulnerable packages`/`Severity`; alle Projekte „no vulnerable packages" |
| 6 | Statische Analyse exakt wie CI (`TreatWarningsAsErrors=true`, feste `WarningsNotAsErrors`-Liste) | 0 | 0 Fehler, keine neue Ausnahme |
| 7 | `dotnet build VideoWebPlayer.Tests/... -c Release -p:NoWarn=NU1903` | 0 | 0 Fehler |
| 8 | Reguläre Release-Lane (`Category!=E2E&Category!=OsInterface`, Coverage, TRX) | 0 | 2597/2597 bestanden, 0 fehlgeschlagen, 1,3 min |
| 9 | ReportGenerator 5.6.3, `coverage-report/Summary.txt` | 0 | Line coverage **94,3 %** (frischer Lauf, >= 70 % gefordert) |
| 10 | `pwsh .../playwright.ps1 install --with-deps chromium` | 0 | Browser installiert/vorhanden |
| 11 | OsInterface-Lane (`Category=OsInterface`, TRX) | 0 | 432/434 bestanden, 0 fehlgeschlagen, 2 übersprungen (die beiden bekannten, dokumentierten Skips) |
| 12 | Volle ungefilterte Debug-Suite | 0 | 3029/3031 bestanden, **0 fehlgeschlagen**, 2 übersprungen (bekannte Skips), 6 min 28 s |
| 13 | `dotnet test tools/MarkdownLinkCheck.Tests/...` | 0 | 6/6 bestanden |
| 14 | `dotnet run --project tools/SecretScan/...` | 0 | Secret scan passed. |
| 15 | `dotnet run --project tools/MarkdownLinkCheck/...` | 0 | Markdown link check passed (286 files, 322 local links) |
| 16 | Publish win-x64/linux-x64 (`-p:Version=0.0.0-schritt3-local`, self-contained) | 0/0 | beide Ausgabeverzeichnisse nicht leer (win-x64: 404 Dateien inkl. VideoWebPlayer.exe; linux-x64: 402 Dateien inkl. VideoWebPlayer); Linux erzeugt, nicht gestartet; Artefakte anschließend entfernt |

## 7. Testergebnisse im Detail

- **Neue Serilog-Tests (20):** 19 reguläre Tests (`SerilogConfigurationTests`, `SerilogConsoleTests`,
  `SerilogFileTests` inklusive Theorie-Fälle) plus `SerilogProcessTests.Application_WritesStartupLogs_ToConsoleAndFile`
  (OsInterface) — alle grün, sowohl gefiltert einzeln als auch in den Gesamtläufen. Der Prozess-Test lief
  abschließend auch in Release mit dem endgültigen Code-Stand grün (1/1, 3 s).
- **Format- und Analyseeingang auf dem endgültigen Stand:** `dotnet format --verify-no-changes` nach allen
  Quelländerungen erneut Exit 0; die statische Analyse wurde zusätzlich als Rebuild des Testprojekts mit den
  CI-Flags wiederholt (Exit 0, ausschließlich ausgenommene Nullable-Warnungen wie im CI-Bild).
- **Bekannte instabile Tests:** Keiner der drei (`Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage`,
  `LiveTv_ClipRun_RendersAggregatedBlockRow_WithInlineDetail`,
  `Sendeplan_ClipFillBlock_ShowsBlockCardAndDetailOverlay`) fiel in irgendeinem Lauf aus — 0 Fehlschläge in
  Release-Lane, OsInterface-Lane und voller Debug-Suite; eine Einzelwiederholung war daher nicht erforderlich.
- **Übersprungene Tests:** unverändert die beiden dokumentierten Skips
  (`PairedDevice_ReportsProgressForMovieWithoutCollection_ContinueWatchingListStillLoads` — vorbestehender
  Produktivbefund; `Run_OnUnix_SetsExecutableBit` — Unix-only auf Windows). Kein Test wurde deaktiviert oder
  abgeschwächt.
- **Coverage-Bemessung:** Der CI-Glob `VideoWebPlayer.Tests/TestResults/**/coverage.cobertura.xml` griff lokal
  auch zwei ältere Coverage-Dateien (93,7 % kombiniert); die dokumentierten 94,3 % stammen aus dem Report über
  ausschließlich die Coverage-Datei dieses Laufs (`acc41861-e43b-46fb-9074-cc0bd0753e91`).


## 8. CI-/Release-Skript-Prüfung der neuen Hauptversionen

`.github/workflows/pr-staging-ci.yml` und die Release-Skripte referenzieren keine Serilog-Versionsnummern;
die Anhebung erfordert keine CI-Skriptänderung. Der Publish-Nachweis der Build-and-Package-Strecke erfolgt
über Pflichtlauf 16 (beide RIDs). Release-Build fehlerfrei: Pflichtläufe 3 und 7 (Exit 0). Die
`WarningsNotAsErrors`-Ausnahmeliste wurde nicht erweitert; keine neue Warnung wurde unterdrückt.
