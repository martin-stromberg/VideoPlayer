# Abnahmeprüfung – Entwicklungsschritt 3

## Ergebnis

**Status:** Anforderung vollständig erfüllt

## Abweichungen

- Keine.

## Hinweise

Prüfstand: `a6733d4` auf `task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-3-logging`, SDK 11.0.101 unter Windows x64. Der Arbeitsbaum war vor und nach den Prüfungen bis auf den bekannten fremden untracked Schritt-1-Ordner unverändert; die temporäre Mutation wurde vollständig revertiert.

Eigenständig ausgeführt:

- `dotnet build VideoPlayer.sln -c Debug --nologo`: Exit 0, 0 Fehler (139 bekannte Bestandswarnungen).
- `dotnet build VideoPlayer.sln -c Release --nologo`: Exit 0, 0 Fehler (139 bekannte Bestandswarnungen).
- `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj -c Debug --no-build --filter Serilog`: Exit 0, **20/20 bestanden**, darunter der Kindprozess-End-to-End-Test.
- Vollständige ungefilterte Debug-Suite `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj -c Debug --no-build`: Exit 0, **3031 gesamt, 3029 bestanden, 0 fehlgeschlagen, 2 übersprungen** in 6 min 40 s. Die beiden übersprungenen Tests waren `PairedDevice_ReportsProgressForMovieWithoutCollection_ContinueWatchingListStillLoads` und der Unix-only-Test `Run_OnUnix_SetsExecutableBit`.
- Eigene Mutation: im `Serilog`-Abschnitt der `VideoWebPlayer/appsettings.json` wurde `MinimumLevel:Default` temporär von `Warning` auf `Information` gesetzt. Danach schlugen alle drei ausgewählten Verhaltenstests fehl (`FileSink_WritesDatedLogFile_WithExpectedVisibleAndHiddenMarkers` sowie beide Fälle von `ConsoleSink_WritesWarningButNotInformation_ForDefaultLevel`), weil die zuvor verborgenen Information-Marker in Datei und Konsole erschienen; Exit 1, 0/3 bestanden. Nach vollständigem Revert bestanden dieselben drei Tests wieder (3/3, Exit 0). Damit ist eigenständig belegt, dass die Mindestlevel-Assertions an den realen Sinks wirksam sind.
- `dotnet format VideoPlayer.sln --verify-no-changes --no-restore --severity error`: Exit 0.
- `dotnet list VideoPlayer.sln package --vulnerable --include-transitive`: Exit 0, für alle sechs Projekte keine anfälligen Pakete.
- Statische Analyse mit der unveränderten CI-Ausnahmeliste: sowohl der CI-Befehl als auch ein erzwungener `Rebuild` mit `TreatWarningsAsErrors=true` endeten mit Exit 0 und 0 Fehlern. Der Rebuild zeigte nur die 139 bekannten, ausdrücklich freigestellten Bestandsdiagnostiken; die Ausnahmeliste wurde im Diff nicht erweitert.
- `dotnet run --project tools/SecretScan/...`: Exit 0, `Secret scan passed.`
- `dotnet run --project tools/MarkdownLinkCheck/...`: Exit 0, 276 Dateien/310 lokale Links bestanden.
- `dotnet test tools/MarkdownLinkCheck.Tests/... -c Debug --no-build`: Exit 0, 6/6 bestanden.

Fachliche Nachprüfung:

- Der Produktivcode verwendet weiterhin dieselbe Kette `ReadFrom.Configuration` → `ReadFrom.Services` → `Enrich.FromLogContext`; sie wurde lediglich in `VideoWebPlayer/Extensions/SerilogSetupExtensions.cs` ausgelagert und von `Program.cs` aufgerufen. Die `appsettings*.json` sind im Diff unverändert; eine Schemaänderung liegt nicht vor.
- Die Konfiguration enthält weiterhin Console- und File-Sink, `Logs/web-.log`, `rollingInterval: Day`, `retainedFileCountLimit: 3`, `shared: true` und `FromLogContext`. Die Tests lesen die echten appsettings-Dateien, überlagern für Dateitests nur den Zielpfad in ein temporäres Verzeichnis und prüfen positive wie negative Loglevel an realen Console-/File-Sinks. Der Kindprozess startet die echte Anwendung mit einer neu aufgebauten Whitelist-Umgebung und prüft stdout sowie eine nicht leere datierte `web-yyyyMMdd.log`.
- Die Plattformunabhängigkeit ist im Code durchgängig berücksichtigt (`Path.Combine`, temporaere Verzeichnisse, keine cmd-/PowerShell-Spezifika, OS-bedingte HOME/TMPDIR- bzw. USERPROFILE/TEMP-Behandlung, Symlink-Kanonisierung). Ausgeführt wurde hier nur unter Windows; der Linux-CI-Lauf ist projektplangemäß nicht Teil dieser Schritt-Abnahme.
- NuGet-Versionen eigenständig erneut gegen den Flat-Container geprüft: neueste stabile 11er-Version von `Serilog.AspNetCore` und `Serilog.Settings.Configuration` ist jeweils **11.0.1** (`11.0.2-dev-*` ist Vorabversion); `Serilog.Sinks.Console` ist stabil bei **6.1.2**; `Serilog.Sinks.File` hat mit **8.0.0** zwar eine neuere stabile Hauptversion, verbleibt aber nachvollziehbar auf **7.0.0**, weil `Serilog.AspNetCore 11.0.1` in der `net11.0`-Gruppe genau `Serilog.Sinks.File >= 7.0.0` deklariert und die Kompatibilität durch Datei-/Retentionstests sowie den Kindprozess belegt ist.
- `VideoWebPlayer/obj/project.assets.json` bestätigt die tatsächliche Asset-Auswahl: `Serilog.AspNetCore` und `Serilog.Settings.Configuration` jeweils `lib/net11.0`, `Serilog`/`Serilog.Sinks.Console` `lib/net10.0`, `Serilog.Sinks.File` `lib/net9.0`. Die Nuspec-`net11.0`-Abhängigkeitsgruppe von `Serilog.AspNetCore 11.0.1` entspricht exakt der aufgelösten Serilog-Kombination.
- Alle neun direkten/transitiven Serilog-Nuspecs (`Serilog.AspNetCore`, `Serilog.Settings.Configuration`, `Serilog.Sinks.Console`, `Serilog.Sinks.File`, `Serilog`, `Serilog.Extensions.Hosting`, `Serilog.Extensions.Logging`, `Serilog.Formatting.Compact`, `Serilog.Sinks.Debug`) nennen eigenständig geprüft `Apache-2.0`. `.github`, `scripts`, `build_script.bat`, `release.config.js` und `package.json` enthalten keine Serilog-Versionsreferenzen; eine CI-Skriptanpassung ist nicht erforderlich.
- Die dauerhafte Paketentscheidung ist in `serilog-paketmatrix-schritt-3.md` dokumentiert; `changes.log` und beide Sprachabschnitte der Release Notes beschreiben die Anhebung als verhaltenerhaltende Wartung.

Historische Belege aus Commit `317987b` wurden nicht nur als Selbstbericht übernommen, sondern stichprobenartig ausgewertet: Die TRX-Zähler bestätigen Debug-vollständig 3031/3029/0 Fehler/2 nicht ausgeführt, reguläre Release-Lane 2597/2597/0, OsInterface-Release-Lane 434/432/0/2 nicht ausgeführt und MarkdownLinkCheck.Tests 6/6. Der reale Prozessnachweis enthält Port, Content-Root, leere Fehlerausgabe und die datierte Logdatei. Die Release-Lanes und Publish-Befehle wurden in dieser Abnahme nicht zusätzlich vollständig wiederholt; ihre Belege liegen jedoch in der Historie vor, und die geforderten Kernnachweise (Debug/Release-Build, volle Debug-Suite, Serilog-Tests, Format/Security/statische Analyse) wurden hier selbst erneut ausgeführt. Die historische Coverage-Datei nennt 94,3 % bei `MultiReport (2x Cobertura)`; selbst der im Projektbeleg genannte kombinierte CI-Glob-Wert 93,7 % läge über der 70-%-Schwelle, daher ist diese Dokumentationsunschärfe nicht abnahmerelevant.
