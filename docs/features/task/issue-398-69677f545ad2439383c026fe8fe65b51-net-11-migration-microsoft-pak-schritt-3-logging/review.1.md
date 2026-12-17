# Plan-Review

## Ergebnis

**Status:** Offene Aufgaben vorhanden

## Umgesetzte Planelemente

- [x] `SerilogSetupExtensions` (interne statische Produktionserweiterung) — angelegt in `VideoWebPlayer/Extensions/SerilogSetupExtensions.cs:8-40`
- [x] Methode `UseVideoWebPlayerSerilog(this IHostBuilder)` in `SerilogSetupExtensions` — vorhanden und ruft `UseSerilog` mit der Produktionskonfiguration auf (`SerilogSetupExtensions.cs:16-20`)
- [x] Interne Methode `ApplyVideoWebPlayerConfiguration` in `SerilogSetupExtensions` — vorhanden mit der Kette `ReadFrom.Configuration` → `ReadFrom.Services` → `Enrich.FromLogContext` (`SerilogSetupExtensions.cs:30-39`)
- [x] `Program` — ruft jetzt `builder.Host.UseVideoWebPlayerSerilog()` auf; `Directory.CreateDirectory(... "Logs")`, Services, Kestrel, Migrationen, Middleware, UDP-Bedingung und `app.Run` bleiben unverändert (`VideoWebPlayer/Program.cs:19-60`)
- [x] Paketversion `Serilog.AspNetCore` 11.0.1 — eingetragen (`VideoWebPlayer/VideoWebPlayer.csproj:58`)
- [x] Paketversion `Serilog.Settings.Configuration` 11.0.1 — eingetragen (`VideoWebPlayer/VideoWebPlayer.csproj:59`)
- [x] Paketversion `Serilog.Sinks.Console` 6.1.2 — eingetragen (`VideoWebPlayer/VideoWebPlayer.csproj:60`)
- [x] Paketversion `Serilog.Sinks.File` 7.0.0 — unverändert eingetragen (`VideoWebPlayer/VideoWebPlayer.csproj:61`)
- [x] Keine neuen direkten Serilog-Testpakete — `VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` enthält keinen Serilog-`PackageReference`
- [x] Transitiver Serilog-Graph — im Nachweis als `Serilog` 4.4.2, `Serilog.Extensions.Hosting`/`Logging` 11.0.1, `Serilog.Formatting.Compact` 3.1.0 und `Serilog.Sinks.Debug` 3.0.1 belegt (`evidence/paketgraph-serilog.txt:1-9`)
- [x] `appsettings.json`, `appsettings.Development.json`, `appsettings.Production.json`, `appsettings.Testing.json` — keine Arbeitsbaumänderung vorhanden
- [x] `XunitAssemblyInfo` — Assembly-Attribut `[assembly: CaptureConsole(CaptureError = false)]` vorhanden (`VideoWebPlayer.Tests/XunitAssemblyInfo.cs:1-8`); keine eigene `Console.SetOut`-Infrastruktur, keine `xunit.runner.json`, keine Parallelitätsreduzierung gefunden
- [x] `SerilogTestHarness` (Testhilfsklasse) — angelegt (`VideoWebPlayer.Tests/Helpers/SerilogTestHarness.cs:14-94`)
- [x] `SerilogTestHarness.Create` — erzeugt ein eindeutiges temporäres Verzeichnis, lädt die realen JSON-Konfigurationen aus `AppContext.BaseDirectory` in Basis-/Umgebungsreihenfolge und mischt weder Umgebungsvariablen noch User Secrets noch `appsettings.Local.json` ein (`SerilogTestHarness.cs:32-55`)
- [x] `SerilogTestHarness` Dateipfad-Isolation — sucht den File-Sink anhand `Name == "File"` und überlagert nur `Serilog:WriteTo:<index>:Args:path` per In-Memory-Konfiguration auf einen temporären absoluten Pfad (`SerilogTestHarness.cs:46-52`, `80-93`)
- [x] `SerilogTestHarness.CreateLoggerConfiguration`/`CreateProvider` — verwenden die produktive `ApplyVideoWebPlayerConfiguration` und einen `SerilogLoggerProvider` für kategoriebezogene Logger (`SerilogTestHarness.cs:57-71`)
- [x] `SerilogTestHarness.Dispose` — räumt über `TempDirectoryCleanup.DeleteBestEffort` auf (`SerilogTestHarness.cs:73-78`)
- [x] `CapturingSerilogSink` (Testhelfer / `ILogEventSink`) — threadsichere `ConcurrentQueue<LogEvent>`-Ablage vorhanden (`VideoWebPlayer.Tests/Helpers/CapturingSerilogSink.cs:9-21`)
- [x] `SerilogConfigurationTests` — Testklasse angelegt (`VideoWebPlayer.Tests/SerilogConfigurationTests.cs:11-101`)
- [x] Test `BaseConfiguration_ContainsConsoleAndFileSink_WithRetentionArguments` — prüft `Using`, zwei Sinks, `path`, `rollingInterval`, `retainedFileCountLimit`, `shared` und `Enrich=FromLogContext` (`SerilogConfigurationTests.cs:13-34`)
- [x] Test `EnvironmentOverlay_UsesExpectedMinimumLevels` — Theory für Basis/`Testing`/`Development`/`Production` mit Default und den drei Kategorieüberschreibungen (`SerilogConfigurationTests.cs:36-49`)
- [x] Test `SerilogAndLoggingValues_RemainMirrored` — prüft die Parität der vier `Serilog`- und `Logging:LogLevel`-Werte je Umgebung (`SerilogConfigurationTests.cs:51-72`)
- [x] Test `TestingConfiguration_DoesNotAddStaticSerilogOverride` — prüft, dass `appsettings.Testing.json` weder `Serilog` noch `Logging` statisch enthält (`SerilogConfigurationTests.cs:74-86`)
- [x] `SerilogConsoleTests` — Testklasse in der regulären Lane angelegt; keine `OsInterface`-Markierung (`VideoWebPlayer.Tests/SerilogConsoleTests.cs:10-60`)
- [x] Test `ConsoleSink_WritesWarningButNotInformation_ForDefaultLevel` — positive/negative GUID-Marker synchron über die Produktionskonfiguration und `ITestOutputHelper.Output` für Basis/`Testing` (`SerilogConsoleTests.cs:19-37`)
- [x] Test `ConsoleSink_AppliesEnvironmentAndCategoryOverrides` — Development/Production mit sichtbarer Default-Information, verworfener `Microsoft.AspNetCore`-Information und sichtbarem `VideoWebPlayer.Services`-Debug (`SerilogConsoleTests.cs:39-59`)
- [x] `SerilogFileTests` — Testklasse in der regulären Lane angelegt (`VideoWebPlayer.Tests/SerilogFileTests.cs:12-117`)
- [x] Test `FileSink_WritesDatedLogFile_WithExpectedVisibleAndHiddenMarkers` — reale temporäre Datei `web-\d{8}.log`, positiver Marker enthalten, negativer Marker nicht enthalten, keine Zeilenenden-Annahme (`SerilogFileTests.cs:16-36`)
- [x] Test `FileSink_AppliesCategoryOverrides` — Development/Production-Kategorieüberlagerung gegen die reale Datei (`SerilogFileTests.cs:38-60`)
- [x] Test `FileSink_AppliesRetainedFileCountLimit_WhenOpeningFile` — vier alt datierte Dateien, nach dem ersten Schreiben genau drei passende Dateien einschließlich aktueller Datei, die beiden ältesten entfernt (`SerilogFileTests.cs:62-88`)
- [x] Test `LogContextProperty_IsPresentOnCapturedLogEvent` — zusätzlicher `CapturingSerilogSink` am Produktiv-`LoggerConfiguration`-Ergebnis weist die per `LogContext.PushProperty` gesetzte Eigenschaft am `LogEvent` nach (`SerilogFileTests.cs:90-111`)
- [x] `SerilogProcessTests` — Testklasse mit `OsInterfaceFact` angelegt (`VideoWebPlayer.Tests/SerilogProcessTests.cs:14-20`)
- [x] Prozess-Testinfrastruktur — eindeutiges temporäres Stammverzeichnis mit `Data`, `home` und `tmp`; nur `appsettings.json` und `appsettings.Testing.json` werden kopiert; `VideoWebPlayer.dll` wird aus dem Testausgabeverzeichnis gestartet (`SerilogProcessTests.cs:22-49`)
- [x] Kindprozess-Whitelist — `Environment.Clear()` plus einem `PATH`-Eintrag, plattformabhängig `SystemRoot`/`USERPROFILE`/`TEMP`/`TMP` oder `HOME`/`TMPDIR`, und exakt den geplanten Testing-, Serilog-/Logging-, ConnectionString-, JWT-, mDNS- und AutoUpdate-Werten; keine weiteren Variablen (`SerilogProcessTests.cs:141-209`)
- [x] Kindprozess-Steuerung — `dotnet <dll>`, WorkingDirectory `<temp>`, `UseShellExecute=false`, umgeleitete stdout/stderr und getrennte asynchrone Leseschleifen (`SerilogProcessTests.cs:45-52`, `211-221`)
- [x] Prozess-Beenden und Aufräumen — `Kill(entireProcessTree: true)`, `WaitForExitAsync().WaitAsync(10s)`, höchstens fünf Sekunden für die Lesetasks, anschließend `TempDirectoryCleanup` (`SerilogProcessTests.cs:101-138`)
- [x] Prozess-Pflichtnachweise größtenteils vorhanden — Startmarker, `Hosting environment: Testing`, normalisierter Content-Root-Vergleich, Fehlerfreiheit gegen den Marker `Unhandled exception`, nicht leere tagesbasierte Logdatei mit Start-/Hosting-Eintrag (`SerilogProcessTests.cs:54-99`); zwei Detailabweichungen sind unten offen
- [x] Mutationstests — Entfernen von Konsole/Anreicherung und Änderung der Aufbewahrung sind mit erwarteten Fehlschlägen und anschließendem Revert dokumentiert (`docs/projects/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak/serilog-paketmatrix-schritt-3.md:78-90`)
- [x] Reale Prozessabnahme — frischer Release-Publish, Whitelist-Kindprozess, stdout/stderr-Dateien, Kill-/Warteablauf und Scratch-Aufräumen dokumentiert (`serilog-paketmatrix-schritt-3.md:91-122`); die Rohlogs enthalten `Now listening on: http://127.0.0.1:56095`, `Application started.`, `Hosting environment: Testing`, den erwarteten Content-Root und eine nicht leere Datei-Logspur (`evidence/prozessabnahme-stdout.log:44-47`, `evidence/prozessabnahme-web.log:44-47`); `prozessabnahme-stderr.log` ist leer
- [x] `serilog-paketmatrix-schritt-3.md` — dauerhafter Nachweis mit Paketentscheidung, TFM-/Abhängigkeitsmatrix, Lizenz-/Release-Aussagen, Schemaaussage, Sink-Entscheidung, Mutationstests, Prozessabnahme, Pflichtläufen und CI-/Release-Prüfung angelegt
- [x] Lokale Pflichtläufe — Restore, Debug-/Release-Build, Format, Security-Scan, statische Analyse, Release-Testbuild, reguläre Release-Lane 2597/2597, Coverage 94,3 %, Playwright-Installation, OsInterface-Lane 432/434 mit zwei bekannten Skips, volle Debug-Suite 3029/3031 mit zwei bekannten Skips, MarkdownLinkCheck-Tests 6/6, SecretScan, MarkdownLinkCheck und beide Publish-Läufe sind mit Exit 0 belegt (`serilog-paketmatrix-schritt-3.md:124-147`, `evidence/pflichtlaeufe-summary.txt:1-36`, `evidence/pflichtlauf-08-test-release-lane.log`, `evidence/pflichtlauf-11-osinterface-lane.log`, `evidence/pflichtlauf-12-test-debug-full.log`, `evidence/coverage-summary.txt:1-17`)
- [x] Neue Serilog-Tests in den Pflichtläufen nachgewiesen — die 19 regulären Serilog-Testfälle sind im Release-Lane-Log als bestanden eingetragen, der Prozess-Test im OsInterface-Log als bestanden (`evidence/pflichtlauf-08-test-release-lane.log`, `evidence/pflichtlauf-11-osinterface-lane.log`)
- [x] `docs/RELEASE_NOTES.md` — Paketentscheidung und Verhaltens-/Testnachweis in englischem und deutschem Abschnitt ergänzt (`docs/RELEASE_NOTES.md:68`, `docs/RELEASE_NOTES.md:251`)
- [x] Keine Datenbankmigration und keine Änderung an `VideoWebPlayerBackupData` — keine entsprechende Arbeitsbaumänderung vorhanden
- [x] Keine Erweiterung der `WarningsNotAsErrors`-Ausnahmeliste und keine Deaktivierung/Abschwächung von Tests — keine entsprechende Arbeitsbaumänderung gefunden

## Offene Aufgaben

- [ ] Testmethode `Application_WritesStartupLogs_ToConsoleAndFile` in `SerilogProcessTests` — teilweise umgesetzt: Der Plan verlangt `Now listening on: http://127.0.0.1:` **mit einem tatsächlich zugewiesenen Port**; der Test prüft in `SerilogProcessTests.cs:68` jedoch nur das feste Präfix und keine nachfolgende Portzahl. Außerdem verlangt der Plan, dass Timeout- oder Assertionfehlermeldungen die letzten Ausschnitte **beider** stdout/stderr-Puffer enthalten; die zentralen `Assert.Contains`/`Assert.DoesNotContain`-Assertions in `SerilogProcessTests.cs:68-74` geben diese Diagnose nicht mit. Nur die umliegenden `Assert.True`-Assertions enthalten `diagnostics`.
- [ ] Fortschreibung von `handover.md` im Projektordner — fehlt vollständig für den aktuellen Implementierungsstand: `docs/projects/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak/handover.md:976-1009` steht noch auf „Noch nichts in diesem Schritt“, „Noch kein eigener Lauf“ und listet Implementierung, Tests, Reviews und Dokumentation als offen. Dadurch fehlen auch die im Plan geforderten Handover-Entscheidungen (u. a. die bewusste `CaptureConsole`-Entscheidung) sowie die Begründung, warum `docs/help/` und `README.md` unverändert bleiben konnten.

## Hinweise

- `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-3-logging-tasks.md` ist nicht vorhanden. Wegen der ausdrücklichen Vorgabe wurde keine neue Aufgabenverwaltung erfunden und keine solche Datei erzeugt.
- Die Umsetzungsschritte 8 und 9 des Plans (Mutationstests und reale Prozessabnahme) sind bereits durchgeführt und dokumentiert; sie müssen nicht erst begonnen werden.
- Die Implementierung ist uncommitted. Das wurde wie vorgegeben nur geprüft, nicht korrigiert und nicht committet.
