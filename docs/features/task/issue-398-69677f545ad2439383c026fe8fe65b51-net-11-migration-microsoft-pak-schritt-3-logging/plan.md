# Umsetzungsplan: Logging auf der 11er-Linie absichern (Projekt #398, Schritt 3)

## Übersicht

Die bestehende Serilog-Pipeline von `VideoWebPlayer` wird verhaltenerhaltend unter `net11.0` abgesichert und nach
belastbarer Paketprüfung auf die stabile 11er-Linie angehoben. Betroffen sind die zentrale Einrichtung in
`Program.cs`, vier direkte Serilog-Paketverweise in `VideoWebPlayer.csproj`, neue plattformunabhängige Tests für
Konfiguration, Konsole, Datei, Mindestlevel, Kontextanreicherung und Aufbewahrung sowie Release Notes und ein
schlankes dauerhaftes Nachweisdokument im Projektordner. Es entsteht keine neue Oberflächenfunktion und keine
Änderung daran, welche fachlichen Ereignisse protokolliert werden.

## Scope-Klärung

| Feld | Festlegung |
|------|------------|
| Verarbeitungseinheit | Die Serilog-Logging-Pipeline einer `VideoWebPlayer`-Instanz je Laufzeitumgebung, vom Einlesen der Konfiguration beim Start bis zur Ausgabe einzelner Ereignisse an Konsole und Datei. Fachliche Services und ihre `ILogger<T>`-Aufrufe bleiben unverändert. |
| Auslösende Ereignisse | Produktiv: Anwendungsstart und spätere Laufzeitereignisse. Entwicklung: Build, neue und bestehende Tests, reale Prozessabnahme und lokale CI-äquivalente Pflichtläufe. Es gibt keine Nutzeraktion und keinen externen Trigger. |
| Erwartete Wirkung | Konsole und Datei `Logs/web-.log` erhalten weiterhin Logereignisse; Dateinamen bleiben tagesbasiert (`web-yyyyMMdd.log`), `retainedFileCountLimit` bleibt `3`, `shared` bleibt `true`. Die dokumentierten Mindestlevel und Kategorieüberschreibungen bleiben wirksam, `FromLogContext` bleibt wirksam. Die Paketentscheidung ist mit NuGet-, Release-, Lizenz- und Laufbelegen dokumentiert. |
| Umgang mit fehlenden Objekten | `appsettings*.json`: wiederverwenden, produktiv nicht ändern. `appsettings.Local.json`: optionale bestehende Ebene, nicht neu einführen und in deterministischen Tests nicht voraussetzen. `Logs` unterhalb des Inhaltsverzeichnisses: beim Start weiterhin erzeugen. Logdateien: vom Sink erzeugen lassen, keine Produktivlogs ins Repository. Temporäre Testverzeichnisse: je Test erzeugen und mit `TempDirectoryCleanup` aufräumen. Neue stabile 11er-Pakete: nur bei nachgewiesener Kompatibilität verwenden, sonst verwerfen und bisherige Versionen behalten. |

### Scope-Ausschlüsse

| # | Einschränkung / Ausschluss | Begründung | Status |
|---|----------------------------|------------|--------|
| 1 | Keine CI-Läufe auf Linux-Runnern und keine Linux-Ausführung als Abnahmekriterium dieses Schritts. Tests bleiben dennoch plattformunabhängig. | Ausdrücklich im Projektplan bei „Nachweis von CI-Kriterien innerhalb der Schritte“ und in Schritt 3 festgelegt; Schritt-Branches lösen diese CI nicht aus. | bestätigt (Projektplan, 2026-12-16) |
| 2 | Keine neue Logging-Oberfläche, keine geänderten Berechtigungen und keine fachliche Änderung daran, welche Anwendungsereignisse grundsätzlich protokolliert werden. | Projektplan: fachliches Verhalten und Berechtigungen bleiben unverändert; Schritt 3 verlangt „weiterhin wie bisher protokollieren“. | bestätigt (Projektplan, 2026-12-16) |
| 3 | Keine zusätzlichen Produktiv-Sinks, keine neue zentrale Logging-Architektur und keine freiwillige Umstellung des Konfigurationsschemas. | Projektplan Schritt 3 begrenzt die Prüfung auf die verwendeten Konsole-/Datei-Sinks und erlaubt Schemaänderungen nur bei einem erzwungenen Breaking Change. | bestätigt (Projektplan, 2026-12-16) |
| 4 | Keine Serilog-Anhebung ohne nachgewiesene Kompatibilität und keine Vorabversion. | Projektplan-Zeile „Serilog“ und Schritt 3: nur bei nachgewiesener Kompatibilität anheben, sonst Rückfall mit Folgepunkt. | bestätigt (Projektplan, 2026-12-16) |
| 5 | Keine Erweiterung der `WarningsNotAsErrors`-Ausnahmeliste und keine pauschale Unterdrückung neuer Warnungen. | Projektplan-Zeile „Warnungen als Fehler“ und Schritt-3-Abnahmekriterien. | bestätigt (Projektplan, 2026-12-16) |
| 6 | Keine Deaktivierung oder Abschwächung von Tests, insbesondere nicht der drei bekannt instabilen Tests. | Projektplan-Zeile „Bekannte instabile Tests“ und Schritt-3-Abnahmekriterien. | bestätigt (Projektplan, 2026-12-16) |
| 7 | Keine Änderung anderer Paketgruppen wie Microsoft-Pakete, `msTools.*` oder Testwerkzeuge. | Projektplan ordnet diese Pakete den Schritten 1/2 bzw. späteren Prüfungen zu; Schritt 3 ist auf Serilog begrenzt. | bestätigt (Projektplan, 2026-12-16) |
| 8 | Keine EF-Migration, Datenbankschemaänderung oder Backup-Regressionstest-Erweiterung, solange das Logging keine Datenhaltung verändert. | Schritt 3 ist im Projektplan ausdrücklich auf Logging, Anwendungskonfiguration und Lizenzprüfung begrenzt; Datenhaltung ist Schritt 4. | bestätigt (Projektplan, 2026-12-16) |
| 9 | Kein direkter Push oder PR des Schritt-Branches nach `staging`. | Projektplan-Zeile „Nachweis von CI-Kriterien innerhalb der Schritte“. | bestätigt (Projektplan, 2026-12-16) |

## Designentscheidungen

| Komponente / Bereich | Gewählter Ansatz | Begründung |
|----------------------|-----------------|------------|
| Zielversionen | `Serilog.AspNetCore` **11.0.1** und `Serilog.Settings.Configuration` **11.0.1**. Das sind zum Recherchestand 2026-12-16 die neuesten stabilen 11er-Versionen; neuere `11.0.2-dev-*`-Einträge sind Vorabversionen. Vor der Implementierung wird die NuGet-Versionliste erneut abgefragt. Erscheint bis dahin eine neuere stabile 11er-Version, gilt dieselbe Prüfmatrix erneut; eine dev-Version ist kein Kandidat. | Anforderung: neueste stabile 11er-Version, keine Vorabversion. Beide Pakete enthalten ein exaktes `net11.0`-Asset und sind gelistet, nicht deprecated und ohne NuGet-Vulnerability-Metadaten. |
| Direkte Sink-Pins | `Serilog.Sinks.Console` wird bei erfolgreicher 11er-Anhebung von **6.1.1 auf 6.1.2** angehoben. `Serilog.Sinks.File` bleibt **7.0.0**. | `Serilog.AspNetCore 11.0.1` verlangt in der `net11.0`-Gruppe `Serilog.Sinks.Console >= 6.1.2` und `Serilog.Sinks.File >= 7.0.0`. Ein direkter Pin 6.1.1 würde nach NuGets Direct-dependency-wins-Regel NU1605 erzeugen; Unterdrücken ist verboten. Console 6.1.2 ist daher kein freiwilliges Feature-Upgrade, sondern der kleinste kohärente Patch. File 7.0.0 ist exakt die vom 11er-Paket deklarierte Untergrenze. |
| File-Sink-Hauptversion | `Serilog.Sinks.File` bleibt evidenzbasiert bei **7.0.0**; die vorhandene Hauptversion **8.0.0** wird nicht automatisch angehoben. Das ist keine vom Projektplan bestätigte Scope-Einschränkung, sondern eine Paketentscheidung dieses Plans. | `Serilog.AspNetCore 11.0.1` deklariert `Serilog.Sinks.File >= 7.0.0` als Mindestversion; 7.0.0 erfüllt diese Anforderung und ist damit die kleinste kohärente Auflösung. Die Anforderung verlangt für den Sink keine neue Hauptversion und untersagt nur unreflektierte automatische Updates. Transparent bleibt der TFM-Befund: 7.0.0 hat unter `net11.0` kein näheres Asset als `net9.0`, während 8.0.0 ein `net10.0`-Asset besitzt. Die Entscheidung wird deshalb nicht aus der Paketnummer abgeleitet, sondern durch Restore, NuGet-Graph, echte Datei-/Aufbewahrungstests, Prozesslauf und Publish belegt; bei nicht nachweisbarer Kompatibilität gilt die Rückfallregel. |
| Kompatibilitätsbeleg | Metadatenkompatibilität wird nicht mit Lauffähigkeit verwechselt. Restore, NuGet-Graph, Debug-/Release-Build, neue Verhaltenstests, volle Suite, Publish-Läufe und reale Prozessabnahme bilden zusammen den Nachweis. | File 7.0.0 hat kein `net11.0`-Asset, aber ein unter `net11.0` auswählbares `net9.0`-Asset; Console 6.1.2 hat ein `net10.0`-Asset. Das ist zulässig, muss aber durch echtes Schreiben auf Konsole und Datei belegt werden. Compile-Erfolg allein genügt nicht. |
| Auslagerung des Serilog-Setups | Der bisherige `UseSerilog`-Aufruf wird in eine interne Erweiterung `SerilogSetupExtensions.UseVideoWebPlayerSerilog(this IHostBuilder)` ausgelagert. Zusätzlich enthält die Hilfe eine interne Methode, die dieselbe `LoggerConfiguration`-Kette (`ReadFrom.Configuration`, `ReadFrom.Services`, `Enrich.FromLogContext`) aufbaut. `Program.cs` ruft weiterhin genau diese Produktionshilfe; die bestehende `Logs`-Verzeichniserzeugung bleibt in `Program.cs`. | Tests können exakt dasselbe Setup aufrufen, statt eine Kopie des Lambdas zu pflegen. Das ist ein reines Struktur-Refactoring nach dem vorhandenen `KestrelLimits`-Muster und keine fachliche Verhaltensänderung. |
| Dateipfad-Isolation | Der produktive relative Dateipfad `Logs/web-.log` bleibt unverändert. Tests ändern **nicht** `Environment.CurrentDirectory`. Sie laden die reale Konfiguration, suchen den File-Sink anhand `Name == "File"` und überlagern nur testweise dessen `path` per In-Memory-Konfiguration auf einen eindeutigen absoluten temporären Pfad mit demselben Dateinamensmuster. Alle übrigen Argumente kommen unverändert aus den echten appsettings. | Der File-Sink interpretiert relative Pfade prozessabhängig, nicht automatisch relativ zum testweise gesetzten Content-Root. Ein globaler Arbeitsverzeichniswechsel wäre unter parallelen Tests unsicher. Die kontrollierte Überlagerung prüft die echte Konfiguration und isoliert gleichzeitig die Dateiausgabe. |
| Konsolen-Nachweis | Zweistufig: (1) reguläre, blockierende In-Prozess-Tests erzeugen Logereignisse synchron über dieselbe Produktions-`LoggerConfiguration` und prüfen stdout über xunit.v3-`CaptureConsole`/`ITestOutputHelper` mit eindeutigen GUID-Markern; dabei wird bewusst kein Webhost mit Hintergrundthreads gestartet. (2) Ein zusätzlicher `OsInterface`-Test startet die echte Anwendung als Kindprozess und liest deren stdout/stderr prozesslokal. Es gibt kein eigenes `Console.SetOut`, keine `xunit.runner.json` und keine Reduzierung der Testparallelität. | xunit.v3 3.2.2 ordnet stdout bei `[assembly: CaptureConsole]` über einen async-local Testkontext dem jeweiligen Test zu. Die bekannte Einschränkung für nicht testzugeordnete Hintergrundthreads wird vermieden, weil die Serilog-Console-Senke synchron auf dem Testthread schreibt. Der Kindprozess belegt zusätzlich die wirkliche Produktions-Hosting-Pipeline ohne jedes Eingreifen in den Testprozess. |
| `appsettings.Testing.json` | Die Datei bleibt unverändert und erhält keine statische Serilog-Überschreibung. Testisolation erfolgt pro Test in-memory; der Prozess-Test nutzt kindprozesslokale Umgebungsvariablen. | Eine statische Umstellung auf `Information` würde rund 3000 bestehende Tests mit zusätzlicher Ausgabe belasten; ein statischer temporärer Pfad kann nicht je Test eindeutig sein. |
| Parallelwerte `Logging:LogLevel` | Die Werte bleiben unverändert. Konfigurationstests prüfen ihre Parität mit den Serilog-Werten je Umgebung als Bestandsschutz. In Prozessläufen werden testbedingte Levelüberlagerungen für `Serilog__...` und `Logging__...` paarweise gesetzt. | Die Laufzeitpipeline wird durch Serilog bestimmt, aber die Parallelwerte sind Teil der bestehenden Hosting-/Update-Konfiguration (`AutoUpdate:ProtectedFiles`). Entfernen wäre eine ungeprüfte Verhaltensänderung und nicht Teil des Auftrags. |
| Rotation und Aufbewahrung | Kein Systemuhrtest und kein mehrtägiges Warten. Die tägliche Rotation wird über die wirksam eingelesene Konfiguration und das tatsächlich erzeugte Dateinamensmuster `web-yyyyMMdd.log` belegt. Die Aufbewahrung wird deterministisch dateibasiert getestet: Vor dem ersten Schreiben werden mehrere alt datierte passende Dateien in ein isoliertes Verzeichnis gelegt; danach dürfen einschließlich der aktuellen Datei höchstens drei Dateien bleiben, und die ältesten müssen entfernt sein. | Der unveränderte File-Sink wendet die Aufbewahrung beim Öffnen einer neuen Roll-Datei an. Das lässt sich plattformunabhängig und ohne Zeitmanipulation auslösen. Ein reiner Konfigurationstest allein wäre für das geforderte Aufbewahrungsverhalten zu schwach. |
| Kontextanreicherung | `FromLogContext` wird über einen zusätzlichen Test-Sink (`CapturingSerilogSink`) am Produktiv-`LoggerConfiguration`-Ergebnis nachgewiesen: Das aufgefangene `LogEvent` muss die per `LogContext.PushProperty` gesetzte Eigenschaft tragen. | Die produktiven Konsolen-/Datei-Standardtemplates geben zusätzliche Properties nicht zuverlässig als Text aus. Ein Textvergleich in der Logdatei würde deshalb eine Ausgabeschablonenänderung erzwingen, die nicht zum Scope gehört. |
| Reale End-to-End-Abnahme | Zusätzlich zu den automatisierten Tests wird die Anwendung einmal aus einer frischen Release-Veröffentlichung als echter Kindprozess in einem Wegwerfverzeichnis gestartet. Umgebung `Testing` verhindert den festen UDP-Port und nutzt `http://127.0.0.1:0`; die Kindprozessumgebung wird exakt wie im Prozessablauf aus einer zunächst leeren Whitelist aufgebaut und nur mit den genannten Laufzeitvariablen, dem absoluten SQLite-Pfad, den paarweisen Levelwerten `Information` sowie den genannten JWT-/AutoUpdate-/mDNS-Isolierungswerten gesetzt. Pflichtnachweise in stdout/stderr und Datei sind: `Now listening on:`, `Application started.`, `Hosting environment: Testing`, `Content root path:` mit dem erwarteten temporären Arbeitsverzeichnis, keine unbehandelte Startausnahme und eine nicht leere `Logs/web-yyyyMMdd.log` mit Starteinträgen. Das Beenden erfolgt ohne Shell-Signal über die festgelegte .NET-`Process`-Abfolge, danach wird aufgeräumt. | Die Anforderung verlangt sichtbares Laufzeitverhalten, nicht nur Komponententests. Ein Kindprozess hat eigene Konsole, eigenes Arbeitsverzeichnis und eigene SQLite-Datei und ist dadurch real wie auch parallelitäts-/plattformsicher. |
| Dauerhafte Nachweise | Neue schlanke Datei `docs/projects/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak/serilog-paketmatrix-schritt-3.md` mit Paketentscheidung, TFM-/Abhängigkeitsmatrix, Lizenz-/Release-Belegen, Schemaaussage, Sink-Entscheidung, Mutationstests, Pflichtläufen und Prozessabnahme. Rohlogs/TRX bleiben temporär. | Das Feature-Verzeichnis wird am Lifecycle-Ende gelöscht; Paket- und Laufbelege müssen wie bei `paketmatrix-schritt-2.md` erhalten bleiben. |
| Rückfallregel | Zeigt Restore, Build oder einer der Verhaltenstests eine unauflösbare Inkompatibilität, werden alle Serilog-Versionsänderungen vollständig zurückgenommen. Die neuen Tests bleiben dennoch bestehen, weil sie das Bestandsverhalten unabhängig von der Versionsentscheidung absichern. Der Verzicht wird mit Fehlerbild und Prüfstand in Nachweisdatei und Release Notes dokumentiert. | Exakt die im Projektplan vorgegebene Rückfallregel; keine Anhebung um jeden Preis. |

Beleg für die xunit-Entscheidung: Die offizielle [xunit.v3-Dokumentation zur Ausgabeerfassung](https://xunit.net/docs/capturing-output)
beschreibt `CaptureConsole` als Assembly-Funktion mit async-local Zuordnung parallel laufender Tests und zugleich die
Einschränkung, dass Ausgaben nicht testzugeordneter Hintergrundthreads verworfen werden. Die API-Dokumentation zu
[`ITestOutputHelper.Output`](https://api.xunit.net/v3/3.2.2/Xunit.ITestOutputHelper.html) erlaubt das Auslesen des
gesammelten Outputs; die Tests lesen ihn erst nach den synchronen Schreibaufrufen. Der synchrone Schreibweg der
Console-Senke ist im [Quelltext der Zielversion 6.1.2](https://github.com/serilog/serilog/blob/Serilog.Sinks.Console/v6.1.2/src/Serilog.Sinks.Console/Sinks/SystemConsole/ConsoleSink.cs)
belegt (`Emit` schreibt und flusht direkt im Aufrufthread). Der Aufbewahrungszeitpunkt und die Zählweise des
File-Sinks sind im [Quelltext der eingesetzten Version 7.0.0](https://github.com/serilog-archive/serilog-sinks-file/blob/v7.0.0/src/Serilog.Sinks.File/Sinks/File/RollingFileSink.cs)
belegt (`ApplyRetentionPolicy` läuft beim Öffnen der Roll-Datei; ältere Dateien werden newest-first bewertet).

### Paketrecherche und Entscheidungsgrundlage (Stand 2026-12-16)

Primärquellen waren die NuGet-Flat-Container-Versionlisten, `.nuspec`-Metadaten und NuGet-Registrierung, ergänzt um
die verlinkten GitHub-Releases. Die Implementierung wiederholt die Versionlistenabfrage vor der ersten Paketänderung.

| Paket | Neueste stabile/relevante Version und Ziel | TFM-/Abhängigkeitsbefund | Lizenz / Status | Belege |
|-------|--------------------------------------------|---------------------------|-----------------|--------|
| `Serilog.AspNetCore` | Neueste stabile 11er und Ziel **11.0.1** statt 10.0.0; `11.0.2-dev-*` ist nicht stabil. | `lib`: `net10.0`, **`net11.0`**, `net462`, `netstandard2.0`, `netstandard2.1`. `net11.0`-Abhängigkeiten: `Serilog 4.4.2`, `Serilog.Extensions.Hosting 11.0.1`, `Serilog.Formatting.Compact 3.1.0`, `Serilog.Settings.Configuration 11.0.1`, `Serilog.Sinks.Console 6.1.2`, `Serilog.Sinks.Debug 3.0.1`, `Serilog.Sinks.File 7.0.0`. | Apache-2.0; gelistet, keine Deprecation-/Vulnerability-Metadaten. | [NuGet 11.0.1](https://www.nuget.org/packages/Serilog.AspNetCore/11.0.1), [Release v11.0.1](https://github.com/serilog/serilog/releases/tag/Serilog.AspNetCore/v11.0.1), Flat-Container `https://api.nuget.org/v3-flatcontainer/serilog.aspnetcore/index.json` |
| `Serilog.Settings.Configuration` | Neueste stabile 11er und Ziel **11.0.1** statt 10.0.1. | `lib`: `net10.0`, **`net11.0`**, `net462`, `netstandard2.0`. `net11.0`-Abhängigkeiten: `Serilog 4.4.2`, `Microsoft.Extensions.Configuration.Binder >= 11.0.0`, `Microsoft.Extensions.DependencyModel >= 11.0.0`; die Microsoft-Linie steht im Projekt bereits auf 11.0.1. | Apache-2.0; gelistet, keine Deprecation-/Vulnerability-Metadaten. | [NuGet 11.0.1](https://www.nuget.org/packages/Serilog.Settings.Configuration/11.0.1), [Release v11.0.1](https://github.com/serilog/serilog/releases/tag/Serilog.Settings.Configuration/v11.0.1), [v11.0.0-Dependency-Update](https://github.com/serilog-archive/serilog-settings-configuration/releases/tag/v11.0.0) |
| `Serilog.Sinks.Console` | Ziel **6.1.2** statt 6.1.1, ausschließlich als Kohärenz-Patch. | 6.1.2 `lib`: `net10.0`, `net462`, `net471`, `net6.0`, `net8.0`, `net9.0`, `netstandard2.0`; Abhängigkeit `Serilog >= 4.4.2`. Unter `net11.0` wird `net10.0` gewählt. Direct-Pin 6.1.1 würde NU1605 erzeugen. | Apache-2.0; gelistet, keine Deprecation-/Vulnerability-Metadaten. | [NuGet 6.1.2](https://www.nuget.org/packages/Serilog.Sinks.Console/6.1.2), [Release v6.1.2](https://github.com/serilog/serilog/releases/tag/Serilog.Sinks.Console/v6.1.2), [Microsoft NU1605](https://learn.microsoft.com/en-us/nuget/reference/errors-and-warnings/nu1605) |
| `Serilog.Sinks.File` | Bleibt evidenzbasiert **7.0.0**; 8.0.0 ist zwar neuer, wird aber nicht automatisch angehoben (siehe Designentscheidung „File-Sink-Hauptversion“). | 7.0.0 `lib`: `net462`, `net471`, `net6.0`, `net8.0`, `net9.0`, `netstandard2.0`; Abhängigkeit `Serilog >= 4.2.0`. Unter `net11.0` wird `net9.0` gewählt. Zum transparenten Vergleich: 8.0.0 besitzt ein `net10.0`-Asset. Entscheidend für die Minimalauflösung: `Serilog.AspNetCore 11.0.1` verlangt selbst `>= 7.0.0`. | Apache-2.0; gelistet, keine Deprecation-/Vulnerability-Metadaten. | [NuGet 7.0.0](https://www.nuget.org/packages/Serilog.Sinks.File/7.0.0), [v7.0.0-Release](https://github.com/serilog-archive/serilog-sinks-file/releases/tag/v7.0.0), Vergleich: [8.0.0-Release](https://github.com/serilog/serilog/releases/tag/Serilog.Sinks.File/v8.0.0) |
| Transitiv: `Serilog`, `Serilog.Extensions.Hosting`, `Serilog.Extensions.Logging`, `Serilog.Formatting.Compact`, `Serilog.Sinks.Debug` | Erwartete Auflösung: `Serilog 4.4.2`, Hosting/Logging `11.0.1`, Formatting.Compact `3.1.0`, Debug `3.0.1`. | Hosting/Logging haben exakte `net11.0`-Assets; Kern und kleinere Pakete werden über ihre `net10.0`/niedrigeren kompatiblen Assets verwendet. | Alle geprüften Nuspecs: Apache-2.0; kein GPL/AGPL-Risiko absehbar. Endgültige Lizenzprüfung folgt paketweise nach der Implementierung. | NuGet-Nuspecs; finales Ergebnis mit `dotnet list VideoWebPlayer/VideoWebPlayer.csproj package --include-transitive` belegen. |

Relevanter Release-Hinweis: `Serilog.AspNetCore 11.0.0` ändert das Verhalten des optionalen Request-Loggings bei
abgebrochenen Anfragen. Die Anwendung verwendet `UseSerilogRequestLogging` nicht; die Bestandsaufnahme findet als
einzige Produktivverwendung `builder.Host.UseSerilog` in `Program.cs`. Dieser Hinweis ist daher nicht tragend, wird
aber in der Nachweisdatei festgehalten. Für `Serilog.Settings.Configuration 11.0.x` ist kein Konfigurationsschema-Bruch
dokumentiert; die bestehende Konfiguration wird dennoch durch Tests und reale Läufe belegt statt angenommen.

## Programmabläufe

### Produktiver Anwendungsstart nach dem Refactoring

1. `Program.cs` erzeugt den `WebApplicationBuilder` und ruft unverändert `builder.AddLocalJsonConfiguration()`.
2. `Program.cs` erzeugt unverändert `Path.Combine(builder.Environment.ContentRootPath, "Logs")`.
3. `Program.cs` ruft `builder.Host.UseVideoWebPlayerSerilog()` auf; die interne Erweiterung ruft `UseSerilog` mit
   derselben Konfigurationskette wie bisher auf.
4. Services, AutoUpdate, Kestrel, Migrationen, Middleware, UDP-Bedingung und `app.Run` bleiben unverändert.

Beteiligte Klassen/Komponenten: `Program`, `SerilogSetupExtensions` (neu), `Serilog`, `appsettings*.json`.

### Paketentscheidung und Restore-Prüfung

1. Vor der Änderung werden die NuGet-Versionlisten der vier direkten Serilog-Pakete erneut gelesen.
2. Bei unverändertem Befund werden `Serilog.AspNetCore` und `Serilog.Settings.Configuration` auf `11.0.1` sowie
   `Serilog.Sinks.Console` auf `6.1.2` angehoben; `Serilog.Sinks.File` bleibt `7.0.0`.
3. `dotnet restore` muss ohne NU1605/NU1608/NU1107 erfolgen; `dotnet list package --include-transitive` und
   `dotnet list package --vulnerable --include-transitive` belegen den Graphen.
4. Abweichungen werden entweder vorgesehen behoben und dokumentiert oder führen zur Rückfallregel.

Beteiligte Klassen/Komponenten: `VideoWebPlayer.csproj`, NuGet-Auflösung.

### Isolierte Konfigurations- und Pipeline-Tests

1. Pro Test erzeugt der `SerilogTestHarness` ein eindeutiges temporäres Verzeichnis.
2. Er lädt die beim Testbuild im Ausgabeverzeichnis vorhandenen echten `appsettings.json` und optional
   `appsettings.{Environment}.json` in derselben Reihenfolge wie die Anwendung.
3. Maschinenspezifische Umgebungsvariablen, User Secrets und `appsettings.Local.json` werden bewusst nicht
   eingemischt; dadurch ist der Test deterministisch. Die bestehenden `LocalConfigurationTests` decken die
   Local-Ebene gesondert ab.
4. Für Verhaltenstests wird eine In-Memory-Quelle nach den JSON-Dateien ergänzt. Sie setzt nur den dynamisch
   ermittelten `path` des File-Sinks auf das temporäre Verzeichnis.
5. Der Test ruft die produktive `LoggerConfiguration`-Hilfe direkt auf und erzeugt daraus einen Serilog-Logger;
   für Microsoft-Kategorien wird ein `SerilogLoggerProvider` verwendet, damit `CreateLogger(category)` wie in der
   Produktion als `SourceContext` wirkt.

Beteiligte Klassen/Komponenten: `ConfigurationBuilder`, `SerilogTestHarness`, `SerilogLoggerProvider`.

### Konsolen-Emission ohne manuelle globale Umleitung

1. Das Testprojekt aktiviert einmalig `[assembly: CaptureConsole(CaptureError = false)]`.
2. Der Test schreibt positive und negative Logereignisse synchron auf dem Testthread; er startet dafür keinen
   Webhost und keine Hintergrundverarbeitung.
3. `ITestOutputHelper.Output` muss die erlaubten GUID-Marker enthalten und die verworfenen Marker nicht enthalten.
4. Weder `Console.SetOut` noch `Environment.CurrentDirectory` noch eine xunit-Parallelitätskonfiguration werden
   verwendet.

Beteiligte Klassen/Komponenten: `CaptureConsoleAttribute`, `ITestOutputHelper`, `SerilogConsoleTests`.

### Dateiausgabe, Aufbewahrung und Kontextanreicherung

1. Dateitests schreiben positive und negative Ereignisse und verwerfen Logger/Provider kontrolliert.
2. Die Datei wird plattformneutral per `Directory.GetFiles(tempDir, "web-*.log")` gefunden; der Name wird mit
   `web-\d{8}\.log` geprüft, Zeilenenden werden nicht als `\r\n` angenommen.
3. Für die Aufbewahrung erzeugt ein eigener Test vor dem ersten Ereignis vier alt datierte passende Dateien und
   prüft nach dem Schreiben, dass höchstens drei Dateien einschließlich der aktuellen Datei bleiben und die ältesten
   entfernt wurden.
4. Für `FromLogContext` wird ein `CapturingSerilogSink` zusätzlich an die produktiv aufgebaute Konfiguration
   gehängt; das gespeicherte `LogEvent` muss die per `LogContext.PushProperty` gesetzte Eigenschaft enthalten.
5. Temporäre Verzeichnisse werden über `TempDirectoryCleanup` aufgeräumt.

Beteiligte Klassen/Komponenten: `SerilogFileTests`, `CapturingSerilogSink`, `TempDirectoryCleanup`.

### Prozessbasierter End-to-End-Test

1. Ein `OsInterface`-Test ermittelt die zum Testbuild gehörende `VideoWebPlayer.dll` im Testausgabeverzeichnis.
2. Er erzeugt ein eindeutiges temporäres Stammverzeichnis `<temp>`; `<temp>` ist zugleich das WorkingDirectory des
   Kindprozesses und der erwartete Content-Root. Der Test kopiert nur `appsettings.json` und
   `appsettings.Testing.json` dorthin und erzeugt `<temp>/Data`, `<temp>/home` und `<temp>/tmp`;
   `appsettings.Local.json` wird bewusst nicht übernommen. Der SQLite-Pfad ist exakt
   `<db> = Path.Combine(<temp>, "Data", "WebVideoPlayer.db")`. Die Kindkonfiguration setzt
   `ConnectionStrings__DefaultConnection` auf `Data Source=<db>` mit diesem absoluten Pfad. Weder die Datenbank noch
   `Logs` oder sonstige Schreibzugriffe des Tests dürfen unbekannt im Projektverzeichnis landen.
3. Der Kindprozess wird als `dotnet <pfad>/VideoWebPlayer.dll` mit WorkingDirectory `<temp>`, `UseShellExecute=false`
   und umgeleiteten stdout/stderr gestartet. Seine Umgebung ist eine Whitelist, keine Kopie mit Blacklist: Der Test
   merkt sich zuerst nur die benötigten Laufzeitwerte (`PATH` beziehungsweise das windowsübliche `Path` sowie auf
   Windows `SystemRoot`; Windows-Vergleiche case-insensitiv), ruft dann `processStartInfo.Environment.Clear()` auf
   und fügt als Laufzeitbasis nur die folgenden Variablen wieder hinzu. Die vollständige Whitelist besteht aus dieser
   Laufzeitbasis plus den Testwerten in Schritt 4:
   - Auf allen Plattformen genau ein `PATH`-Eintrag (`PATH` unter Linux/macOS beziehungsweise die vorhandene
     Schreibweise `Path`/`PATH` unter Windows) mit dem gemerkten Wert zur Auflösung von `dotnet`.
   - Nur unter Windows: `SystemRoot` mit dem gemerkten Systemwert beziehungsweise bei Fehlen mit
     `Environment.GetFolderPath(Environment.SpecialFolder.Windows)` für betriebssystemnahe Laufzeitpfade, dazu
     `USERPROFILE=<temp>/home`, `TEMP=<temp>/tmp` und `TMP=<temp>/tmp` zur kontrollierten Auflösung profil- und
     tempbezogener Laufzeitpfade einschließlich möglicher SQLite-/Runtime-Hilfsdateien.
   - Nur unter Linux/macOS: `HOME=<temp>/home` und `TMPDIR=<temp>/tmp` zur kontrollierten Auflösung profil- und
     tempbezogener Laufzeitpfade einschließlich möglicher SQLite-/Runtime-Hilfsdateien.
   - `ComSpec` und `PATHEXT` werden nicht übernommen, weil `UseShellExecute=false` weder eine Shell noch deren
     Erweiterungssuche verwendet. `DOTNET_CLI_TELEMETRY_OPTOUT` und `DOTNET_NOLOGO` werden nicht gesetzt, weil der
     direkte Start in der Form `dotnet <pfad>/VideoWebPlayer.dll` kein telemetrie- oder first-run-pflichtiger
     SDK-CLI-Befehl ist. `DOTNET_ROOT`, `DOTNET_ROOT_X64`, `DOTNET_ROOT_X86` und `DOTNET_MULTILEVEL_LOOKUP` werden
     ebenfalls nicht übernommen: Der direkt gestartete `dotnet`-Muxer findet seine Installation ohne diese optionalen
     Auflösungsvariablen, und ihr Verzicht verhindert `DOTNET_`-Konfigurationslecks. Auf Unix sind `TEMP`/`TMP`
     nicht erforderlich, weil .NET dort `TMPDIR` verwendet; umgekehrt ist `TMPDIR` auf Windows nicht erforderlich.
   Auf Windows bleibt `SystemRoot` neben `PATH` der einzige nicht isolierte Maschinenwert; auf Linux/macOS ist das
   nur `PATH`. Profil- und Temp-Pfade werden dagegen bewusst in `<temp>` umgeleitet. Nach dem `Clear` ist keine
   ungeprüft geerbte Variable mehr vorhanden; ausschließlich die zuvor genannten Laufzeitwerte und die Werte aus
   Schritt 4 werden kontrolliert wieder gesetzt.
   Unbemerkt geerbt bleiben insbesondere weder Namen mit doppelten Unterstrichen (`...__...`, zum Beispiel
   `Kestrel__Endpoints__Http__Url`) noch hierarchische Namen in Doppelpunktschreibweise wie
   `Serilog:MinimumLevel:Default`, `Kestrel:Endpoints:Http:Url` oder
   `ConnectionStrings:DefaultConnection`, noch die auf `ConnectionStrings:*` abgebildeten Präfixformen
   `SQLCONNSTR_`, `SQLAZURECONNSTR_`, `MYSQLCONNSTR_` und `CUSTOMCONNSTR_`, noch sonstige geerbte
   `ASPNETCORE_`-, `DOTNET_`-, unpräfixierte oder maschinenspezifische Variablen. Die einzigen später vorhandenen
   Doppelunterstrich-Variablen sind die in Schritt 4 ausdrücklich gesetzten Testwerte.
4. Nach dem leeren Neuaufbau setzt der Test exakt diese zusätzlichen Werte und keine weiteren:
   `ASPNETCORE_ENVIRONMENT=Testing` und `DOTNET_ENVIRONMENT=Testing` (beide bewusst gleich, damit die
   Host-Präzedenz nicht abweichen kann), `Serilog__MinimumLevel__Default=Information`,
   `Logging__LogLevel__Default=Information`, `ConnectionStrings__DefaultConnection=Data Source=<db>`,
   `Jwt__Key=<Base64 aus 32 zufälligen Bytes>`, `Jwt__Issuer=VideoWebPlayer.Tests`,
   `Jwt__ApiToken=test-legacy-api-token`, `Jwt__ApiToken__Web=test-web-api-token`,
   `Jwt__ApiToken__Maui=test-maui-api-token`, `Mdns__Enabled=false`, `AutoUpdate__Enabled=false`,
   `AutoUpdate__EnableAutomaticDownload=false`, `AutoUpdate__EnableAutomaticInstallation=false` und
   `AutoUpdate__HostedServicesEnabled=false`.
5. stdout und stderr werden unmittelbar nach `Process.Start` jeweils in einer eigenen asynchronen Leseschleife bis EOF
   gelesen und threadsicher in getrennten Puffern gesammelt. Der Test wartet niemals synchron auf ein volles Pipe-Ende,
   bevor der Prozess beendet wurde; dadurch gibt es keinen Pipe-Deadlock. Bei Timeout oder Assertionfehler enthalten
   die Testmeldungen die letzten verfügbaren Ausschnitte beider Puffer.
6. Innerhalb einer Gesamtfrist von 45 Sekunden muss stdout alle Pflichtmarker enthalten:
   `Now listening on: http://127.0.0.1:` mit einem tatsächlich zugewiesenen Port, `Application started.`,
   `Hosting environment: Testing` und `Content root path:` gefolgt vom vollständigen erwarteten Pfad `<temp>`.
   Der Content-Root-Vergleich normalisiert `Path.GetFullPath` und abschließende Verzeichnistrennzeichen; unter Windows
   wird case-insensitiv verglichen. Weder stdout noch stderr dürfen den Marker `Unhandled exception` oder eine
   unbehandelte Startausnahme enthalten.
7. Nach den Startmarkern wartet der Test innerhalb derselben Gesamtfrist zusätzlich darauf, dass unter `<temp>/Logs`
   mindestens eine Datei `web-*.log` existiert, deren Name `web-\d{8}\.log` entspricht und die nicht leer ist sowie
   einen Start-/Hosting-Eintrag enthält.
8. Erst danach wird der Prozess portabel und ohne Shell-Signal beendet: Auf genau dem gestarteten
   `System.Diagnostics.Process` wird im `finally`-Block, falls er noch nicht beendet ist,
   `Kill(entireProcessTree: true)` aufgerufen. Danach wartet der Test maximal zehn Sekunden über die verfügbare
   .NET-API `await process.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(10))`; anschließend werden auch die
   stdout/stderr-Lesetasks mit höchstens fünf weiteren Sekunden abgeschlossen. `taskkill`, `pkill`, Ctrl+C oder
   andere Shell-Signale werden nicht verwendet. Ein bereits beendeter Prozess oder ein Kill-/Warte-Restfehler wird als
   best-effort-Aufräumfehler diagnostisch festgehalten, ändert aber nichts an den vorherigen Pflichtassertions. Der
   Exit-Code nach diesem bewussten Abbruch ist kein Erfolgskriterium; Erfolgskriterien sind der vorherige saubere
   Start, die exakten Konsolen-/Content-Root-Marker und die nicht leere Datei.
9. Der Test ist `OsInterface`, weil er einen echten Prozess, einen Loopback-Port und eine Dateidatenbank nutzt.
   Das ist die bestehende Taxonomie und keine Abschwächung: Die Konsolenfilterung selbst bleibt zusätzlich in der
   blockierenden regulären Lane abgesichert.

Beteiligte Klassen/Komponenten: `SerilogProcessTests`, `Program`, `TempDirectoryCleanup`.

### Reale manuelle End-to-End-Abnahme

1. `dotnet publish VideoWebPlayer/VideoWebPlayer.csproj -c Release -o <scratch>/app` erzeugt eine frische
   Release-Ausgabe.
2. `<scratch>/app/Data`, `<scratch>/app/home` und `<scratch>/app/tmp` werden vorher erzeugt. Der SQLite-Pfad ist
   exakt `<scratch>/app/Data/WebVideoPlayer.db`; die Kindkonfiguration setzt `ConnectionStrings__DefaultConnection`
   auf `Data Source=<scratch>/app/Data/WebVideoPlayer.db`. Der leere Whitelist-Neuaufbau, die plattformabhängigen
   Laufzeitvariablen und alle übrigen Kindprozessvariablen entsprechen exakt dem automatisierten Prozess-Test, wobei
   `<temp>` dort durch `<scratch>/app` als WorkingDirectory und erwartetem Content-Root ersetzt ist.
3. Die Prozesssteuerung erfolgt nicht interaktiv und nicht per Ctrl+C, `taskkill` oder `pkill`. Ein temporärer
   .NET-Prozessstarter im Scratch-Verzeichnis (kein Repositorybestandteil) verwendet dieselbe
   `ProcessStartInfo`-/`Process`-Abfolge wie der Test, liest stdout/stderr asynchron zeilenweise und spiegelt beides
   zur Dokumentation in `<scratch>/stdout.log` und `<scratch>/stderr.log`.
4. Pflichtassertions der realen Abnahme sind in stdout: `Now listening on: http://127.0.0.1:` mit zugewiesenem Port,
   `Application started.`, `Hosting environment: Testing` und `Content root path:` gefolgt von `<scratch>/app`.
   stdout/stderr dürfen keine unbehandelte Startausnahme enthalten. Zusätzlich muss eine nicht leere
   `<scratch>/app/Logs/web-yyyyMMdd.log` mit Start-/Hosting-Einträgen existieren.
5. Nach diesen Nachweisen beendet derselbe .NET-Prozessstarter den Prozess mit `Kill(entireProcessTree: true)` und
   wartet maximal zehn Sekunden über `WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(10))`; danach werden die
   asynchronen Lesevorgänge höchstens fünf weitere Sekunden abgewartet.
6. Befehl, Exit-Codes, Startmarker-/Content-Root-Ausschnitte, Fehlerfreiheit und Dateibefund werden in
   `serilog-paketmatrix-schritt-3.md` dokumentiert. Der unabhängige Prüfer kann den Lauf anhand dieser Befehle
   wiederholen; den Abnahmebericht schreibt nicht der Implementierer.

## Neue Klassen

| Klasse | Typ | Zweck |
|--------|-----|-------|
| `SerilogSetupExtensions` | interne statische Produktionserweiterung | Kapselt den bisherigen `UseSerilog`-Aufruf und die gemeinsame `LoggerConfiguration`-Kette für Produktion und Tests. |
| `SerilogTestHarness` | Testhilfsklasse | Lädt reale appsettings je Umgebung, überlagert nur den temporären Dateipfad, baut die produktive `LoggerConfiguration` und räumt temporäre Verzeichnisse auf. |
| `CapturingSerilogSink` | Testhelfer / `ILogEventSink` | Speichert `LogEvent`-Instanzen threadsicher für den Nachweis der `LogContext`-Anreicherung. |
| `SerilogConfigurationTests` | Testklasse | Prüft effektive Konfiguration, Umgebungsüberlagerung, Sink-Argumente und Parität der parallelen `Logging:LogLevel`-Werte. |
| `SerilogConsoleTests` | Testklasse, reguläre Lane | Prüft positive/negative Konsolenausgabe synchron über xunit-`CaptureConsole` und eindeutige Marker. |
| `SerilogFileTests` | Testklasse, reguläre Lane | Prüft reale Dateiausgabe, Datumsdateimuster, Mindestlevel, dateibasierte Aufbewahrung und Kontextanreicherung. |
| `SerilogProcessTests` | Testklasse, `OsInterface` | Startet die echte Anwendung als Kindprozess und prüft stdout/stderr sowie die erzeugte Logdatei. |
| `XunitAssemblyInfo` | Assembly-Attributdatei ohne eigene Logik | Trägt `[assembly: CaptureConsole(CaptureError = false)]`; keine eigene `Console.SetOut`-Infrastruktur. |

## Änderungen an bestehenden Klassen

### `Program` (Top-Level-Programm)

- **Geänderte Aufrufe:** `builder.Host.UseSerilog(...)` in `Program.cs:26-29` wird durch
  `builder.Host.UseVideoWebPlayerSerilog()` ersetzt.
- **Unverändert:** `Directory.CreateDirectory(... "Logs")` in `Program.cs:23`, Services, Middleware, Migrationen,
  UDP-Bedingung und Kestrel-Logik.
- **Verhalten:** Reihenfolge und Konfigurationskette bleiben gleich.

### `VideoWebPlayer.csproj` (Projektdatei)

- **Geänderte Paketversionen bei nachgewiesener Kompatibilität:** `Serilog.AspNetCore` `10.0.0` → `11.0.1`,
  `Serilog.Settings.Configuration` `10.0.1` → `11.0.1`, `Serilog.Sinks.Console` `6.1.1` → `6.1.2`
  (derzeit `VideoWebPlayer.csproj:58-60`).
- **Unverändert:** `Serilog.Sinks.File` `7.0.0` (`VideoWebPlayer.csproj:61`) und alle anderen Paketgruppen.
- **Keine neuen Testpakete:** Serilog-Typen werden im Testprojekt bewusst transitiv über die Projektreferenz
  verwendet, damit die Tests denselben Paketstand prüfen.

### `appsettings.json`, `appsettings.Development.json`, `appsettings.Production.json`, `appsettings.Testing.json`

- **Keine Änderung geplant.** Eine Schemaänderung ist nur zulässig, wenn ein nachgewiesener Breaking Change der
  angehobenen Serilog-Version sie zwingend erfordert; dann wird sie minimal gehalten und ausdrücklich dokumentiert.

### `docs/RELEASE_NOTES.md`

- Ergänzung der Paketentscheidung: entweder Anhebung mit Versions-/Lizenz-/Kompatibilitätsnachweis oder begründeter
  Folgepunkt bei Nichtanhebung.

### `serilog-paketmatrix-schritt-3.md` im Projektordner

- Neu als dauerhafter schlanker Nachweis, analog zur Paketmatrix aus Schritt 2.

### `handover.md` im Projektordner

- Fortschreibung von Erledigt/Offen/Entscheidungen/Tests entsprechend den Repository-Regeln.

## Datenbankmigrationen

Keine. Das Logging verändert keine Datenhaltung; `VideoWebPlayerBackupData` bleibt unverändert.

## Validierungsregeln

Keine fachlichen Eingabevalidierungen. Die technischen Schutzbedingungen (stabile gelistete Version, kein Prerelease,
kein NU1605, keine neue Sicherheitsmeldung, positive/negative Logmarker) sind als Test- und Abnahmebedingungen oben
beschrieben.

## Konfigurationsänderungen

| Eintrag | Typ | Standardwert | Zweck |
|---------|-----|--------------|-------|
| Produktive `appsettings*.json` | unverändert | unverändert | Keine fachliche Konfigurationsänderung. |
| Test-only `Serilog:WriteTo:<Index des File-Sinks>:Args:path` | In-Memory-Überlagerung, nicht persistiert | je Test eindeutiger absoluter temporärer Pfad | Isoliert Dateiausgabe ohne produktive Pfadänderung oder globalen Arbeitsverzeichniswechsel. |
| Test-only Kindprozess-Whitelist | Umgebungsvariablen nur des Kindprozesses | zunächst leer (`processStartInfo.Environment.Clear()`), dann ausschließlich die im Prozessablauf genannten Laufzeit- und Testwerte; keine geerbten `...__...`- oder Doppelpunktnamen und keine geerbten `SQLCONNSTR_`-, `SQLAZURECONNSTR_`-, `MYSQLCONNSTR_`- oder `CUSTOMCONNSTR_`-Werte | Verhindert vollständig und einfach prüfbar, dass Maschinen- oder CI-Umgebung Environment, Content-Root, Kestrel-Endpunkt, mDNS, Serilog/Logging, JWT, AutoUpdate, Datenbankverbindungen oder andere Konfiguration unbemerkt übersteuert. |
| Test-only Laufzeitbasis des Kindprozesses | Umgebungsvariablen nur des Kindprozesses | `PATH`/`Path` aus dem Testprozess zur `dotnet`-Auflösung; Windows: `SystemRoot` aus dem System, `USERPROFILE=<temp>/home`, `TEMP=<temp>/tmp`, `TMP=<temp>/tmp`; Linux/macOS: `HOME=<temp>/home`, `TMPDIR=<temp>/tmp` | Enthält nur die für Prozessstart und deterministische Laufzeitpfade benötigte Basis und leitet Profil-/Temp-Schreiborte kontrolliert in den jeweiligen Wegwerf-Content-Root um; `ComSpec`, `PATHEXT`, `DOTNET_CLI_TELEMETRY_OPTOUT`, `DOTNET_NOLOGO` und `DOTNET_ROOT*` bleiben aus den im Prozessablauf begründeten Gründen außen vor. |
| Test-only `ASPNETCORE_ENVIRONMENT` und `DOTNET_ENVIRONMENT` | Umgebungsvariablen nur des Kindprozesses | beide exakt `Testing` | Nutzt die Testing-Überlagerung und verhindert abweichende Host-Präzedenz zwischen beiden Variablen. |
| Test-only `Serilog__MinimumLevel__Default` und `Logging__LogLevel__Default` | Umgebungsvariablen nur des Kindprozesses | `Information` | Erzeugt sichtbare Start-Logzeilen unter der sonst auf `Warning` stehenden Testing-Basis, ohne `appsettings.Testing.json` zu ändern. |
| Test-only `ConnectionStrings__DefaultConnection` | Umgebungsvariable nur des Kindprozesses | `Data Source=<temp>/Data/WebVideoPlayer.db` bzw. `Data Source=<scratch>/app/Data/WebVideoPlayer.db` | Legt die SQLite-Datei exakt und absolut im isolierten temporären Content-Root fest; keine Datenbanknutzung im Projektverzeichnis. |
| Test-only JWT- und AutoUpdate-Umgebungsvariablen | Umgebungsvariablen nur des Kindprozesses | JWT-Testwerte; AutoUpdate einschließlich Hosted Services deaktiviert | Vermeidet fehlende Secret-Konfiguration und Netz-/Update-Nebeneffekte im echten Prozess, ohne Produktivdateien zu ändern. |
| Test-only `Mdns__Enabled` | Umgebungsvariable nur des Kindprozesses | `false` | Verhindert Netzwerk-/mDNS-Nebeneffekte selbst dann, wenn eine fehlerhafte Konfiguration die Testing-Datei überlagern würde. |
| `appsettings.Testing.json` | unverändert | keine Serilog-/Logging-Überschreibung | Bleibt sicherheits- und portbezogene Testumgebung; keine statische Logging-Überlagerung. |

## Seiteneffekte und Risiken

- **Serilog-Verhalten:** `Serilog.AspNetCore 11.0.0` ändert Request-Logging bei abgebrochenen Anfragen. Die Anwendung
  nutzt `UseSerilogRequestLogging` nicht; die Implementierung prüft diese Fundstelle erneut. Risiko gering, dokumentiert.
- **Console-Patch 6.1.2:** Der Rendering-Fix kann theoretisch Ausgaben mit Theme-/Sequence-Arrays verändern. Die
  Anwendung nutzt den Standard-Console-Sink ohne eigene Ausgabeschablone oder Theme; reale Konsolen- und Prozesstests
  prüfen die Ausgabe.
- **File-Sink ohne exaktes `net11.0`-Asset:** File 7.0.0 nutzt unter `net11.0` das `net9.0`-Asset. Das ist die von
  `Serilog.AspNetCore 11.0.1` selbst deklarierte Kombination und wird durch echte Dateitests, Prozessläufe und Publish belegt.
- **Whitelist-Kindprozessumgebung:** Sie ist bewusst minimal und damit strenger als ein gewöhnlicher Benutzerprozess.
  Ein Startfehler darf nicht durch pauschales Wiedererben der Außenumgebung „behoben“ werden; zulässig ist nur eine
  einzeln begründete Whitelist-Erweiterung. Auf Standard-.NET-Installationen genügt der benannte Satz, weil `dotnet`
  über `PATH` gefunden wird und der Muxer seine Installation selbst auflöst.
- **Assembly-weites xunit-`CaptureConsole`:** Es verändert die stdout-Sammelweise des Testprojekts, aber nicht die
  Parallelität und nicht stderr. xunit ordnet Ausgaben async-local dem jeweiligen Test zu; Ausgaben nicht
  testzugeordneter Hintergrundthreads können verloren gehen. Bestehende Tests nutzen stdout nicht als Assertions- oder
  Synchronisationsmechanismus; vereinzelte Diagnoseausgaben können dadurch in der Runner-Ausgabe fehlen. Diese bewusste
  Entscheidung wird im Handover genannt.
- **Keine vollständig hergestellte Isolation bestehender WebApplicationFactory-Tests:** Diese schreiben weiterhin
  entsprechend der bestehenden Testing-Konfiguration in das Projekt-`Logs`-Verzeichnis. Das ist Ausgangszustand und
  wird nicht verschlimmert; die neuen Tests selbst sind isoliert.
- **Aufbewahrungs-Test:** Er nutzt das Sink-Verhalten beim Öffnen einer Roll-Datei und prüft bewusst keine reale
  Mitternachtsrotation, weil das zeitabhängig und instabil wäre.
- **Lizenz:** Alle neu relevanten Serilog-Nuspecs nennen Apache-2.0; kein GPL/AGPL-Risiko absehbar. Die endgültige
  projektweise Lizenzprüfung bleibt Pflicht.

### Querschnittsliste

Nicht erforderlich. Die Bestandsaufnahme enthält kein `inventory/querschnitt.md`, weil es genau eine zentrale
Serilog-Einrichtungsstelle gibt und keine projektweite Konvention verteilt umgestellt wird.

## Umsetzungsreihenfolge

1. **Paketstand vor der Umsetzung erneut belegen**
   - Voraussetzungen: Netzwerkzugriff auf NuGet.org; keine Codeänderung.
   - Beschreibung: Versionlisten und Nuspecs erneut abfragen und mit diesem Plan abgleichen. Bei einer neueren
     stabilen 11er-Version dieselbe Prüfmatrix anwenden und die spätere Nachweisdatei konkretisieren; bei nur neuen
     dev-Versionen bei `11.0.1` bleiben.

2. **Serilog-Setup verhaltenerhaltend auslagern**
   - Voraussetzungen: keine.
   - Beschreibung: `SerilogSetupExtensions` anlegen, `Program.cs` darauf umstellen, keine Paketversion ändern,
     Debug-Build als Rauchprobe. Eigenständiger Commit oder klar abgegrenzter Teilcommit.

3. **Paketversionen anheben und Restore-Graph prüfen**
   - Voraussetzungen: Schritte 1–2.
   - Beschreibung: `VideoWebPlayer.csproj` anpassen, Restore und transitive/vulnerable Paketlisten ausführen.
     NU1605/NU1608/NU1107 oder neue Warnungen vorgesehen beheben; keine Ausnahme ergänzen. Bei unauflösbarer
     Inkompatibilität Rückfallablauf.

4. **xunit-Konsolenerfassung und Testharness anlegen**
   - Voraussetzungen: Schritt 2; xunit.v3 3.2.2 ist bereits vorhanden.
   - Beschreibung: Assembly-Attributdatei, `SerilogTestHarness` und `CapturingSerilogSink` erstellen. Keine
     `xunit.runner.json`, kein `CollectionBehavior`, kein `Console.SetOut`.

5. **Konfigurationstests schreiben**
   - Voraussetzungen: Schritt 4.
   - Beschreibung: Basis-, Development-, Production- und Testing-Überlagerung, Sink-Argumente und Parität von
     `Serilog`- und `Logging:LogLevel`-Werten absichern.

6. **Konsolen- und Dateiverhaltenstests schreiben**
   - Voraussetzungen: Schritte 4–5.
   - Beschreibung: Positive/negative Mindestlevel nach Kategorie und Umgebung, synchrone Konsolenausgabe, reale Datei
     mit Datumsmuster, Aufbewahrung und `LogContext`-Anreicherung implementieren.

7. **Prozessbasierten End-to-End-Test schreiben**
   - Voraussetzungen: Schritte 2–6.
   - Beschreibung: `SerilogProcessTests` mit einer Kindprozessumgebung implementieren, die aus `Environment.Clear()`
     und der festgelegten Whitelist neu aufgebaut wird; dazu exakter temporärer SQLite-/Content-Root, asynchrone
     stdout/stderr-Erfassung, Pflichtmarker, Timeout, `Kill(entireProcessTree: true)` sowie begrenztes Warten und
     Aufräumen. In der `OsInterface`-Lane ausführen.

8. **Neue Tests gegen die abgesicherte Stelle gegenprüfen**
   - Voraussetzungen: Schritte 6–7.
   - Beschreibung: Kurz und uncommitted die produktive Konfiguration bzw. das Setup mutieren (z. B. Console-Sink
     entfernen, `retainedFileCountLimit` ändern, `Enrich.FromLogContext` entfernen) und prüfen, dass die zugehörigen
     Tests fehlschlagen. Mutationen vollständig zurücknehmen und die Gegenprobe dokumentieren.

9. **Reale Prozessabnahme durchführen**
   - Voraussetzungen: Schritte 3 und 7, Release-Build-fähiger Stand.
   - Beschreibung: Manuellen realen Publish-/Prozesslauf mit demselben leeren Whitelist-Neuaufbau der Umgebung und
     derselben .NET-Prozesssteuerung ausführen; Befehle, Startmarker einschließlich `Hosting environment: Testing` und
     Content-Root, Fehlerfreiheit, Dateibefund und Exit-Codes sichern.

10. **Dokumentation und Nachweisdatei schreiben**
    - Voraussetzungen: Ergebnisse der Schritte 1–9.
    - Beschreibung: `serilog-paketmatrix-schritt-3.md` im Projektordner anlegen und `docs/RELEASE_NOTES.md`
      aktualisieren. `docs/help/` und `README.md` nur ändern, wenn entgegen der Erwartung eine betriebsrelevante
      Konfigurationsänderung nötig wurde; andernfalls im Handover begründen, warum keine Änderung nötig ist.

11. **Lokale Pflichtläufe, Lizenzprüfung und Handover**
    - Voraussetzungen: Schritte 1–10; Playwright-Browser entsprechend CI-Befehl installierbar.
    - Beschreibung: Alle Befehle im Abschnitt „Lokale Pflichtläufe“ ausführen, Ergebnisse dokumentieren, Lizenzprüfung
      der neuen Hauptversionen und geänderten Serilog-Pakete durchführen bzw. den separaten `/license-check`-Lauf
      vorbereiten, anschließend `handover.md` aktualisieren.

## Tests

### Neue Tests

| Test / Hilfsmethode | Testklasse | Was wird geprüft / bereitgestellt? |
|--------------------|------------|-------------------------------------|
| `BaseConfiguration_ContainsConsoleAndFileSink_WithRetentionArguments` | `SerilogConfigurationTests` | Effektive Basis: `Using`, zwei Sinks, `path=Logs/web-.log`, `rollingInterval=Day`, `retainedFileCountLimit=3`, `shared=true`, `Enrich=FromLogContext`. |
| `EnvironmentOverlay_UsesExpectedMinimumLevels` | `SerilogConfigurationTests` | Theory für Basis/Testing, Development und Production: Default plus `Microsoft.AspNetCore`, `Microsoft.EntityFrameworkCore`, `VideoWebPlayer.Services` nach Überlagerung. |
| `SerilogAndLoggingValues_RemainMirrored` | `SerilogConfigurationTests` | Parallel vorhandene `Logging:LogLevel`-Werte bleiben vorhanden und deckungsgleich. |
| `TestingConfiguration_DoesNotAddStaticSerilogOverride` | `SerilogConfigurationTests` | Dokumentiert, dass `appsettings.Testing.json` keine statische Logging-Überlagerung trägt. |
| `ConsoleSink_WritesWarningButNotInformation_ForDefaultLevel` | `SerilogConsoleTests` | Positive/negative Marker in stdout über `ITestOutputHelper.Output` bei Basis-/Testing-Default `Warning`; synchroner Schreibweg ohne Webhost. |
| `ConsoleSink_AppliesEnvironmentAndCategoryOverrides` | `SerilogConsoleTests` | Development/Production: allgemeine `Information` sichtbar, `Microsoft.AspNetCore`-Information verworfen, `VideoWebPlayer.Services`-Debug sichtbar; nur eindeutige Marker, keine Farbcodes/Zeilenenden. |
| `FileSink_WritesDatedLogFile_WithExpectedVisibleAndHiddenMarkers` | `SerilogFileTests` | Reale temporäre Datei `web-\d{8}\.log`; positiver Marker enthalten, negativer Marker nicht enthalten; keine `\r\n`-Annahme. |
| `FileSink_AppliesCategoryOverrides` | `SerilogFileTests` | Kategorie-/Umgebungsmatrix gegen die Datei. |
| `FileSink_AppliesRetainedFileCountLimit_WhenOpeningFile` | `SerilogFileTests` | Vorab angelegte alt datierte Dateien werden beim ersten Schreiben auf insgesamt drei passende Dateien einschließlich der aktuellen reduziert; die ältesten sind entfernt. |
| `LogContextProperty_IsPresentOnCapturedLogEvent` | `SerilogFileTests` oder eigene `SerilogEnrichmentTests` | `CapturingSerilogSink` erhält ein `LogEvent` mit der per `LogContext.PushProperty` gesetzten Eigenschaft. |
| `Application_WritesStartupLogs_ToConsoleAndFile` | `SerilogProcessTests` (`OsInterface`) | Echter Kindprozess mit leer neu aufgebauter Whitelist-Umgebung: `Now listening on:`, `Application started.`, `Hosting environment: Testing` und erwarteter temporärer Content-Root auf stdout; keine unbehandelte Startausnahme auf stdout/stderr; exakt isolierte SQLite-Datei und nicht leere temporäre `Logs/web-*.log`; timeoutbegrenzt, per `Kill(entireProcessTree: true)` beendet und aufgeräumt. |
| `SerilogTestHarness` | Hilfsmethode | Lädt reale Konfiguration plattformneutral, findet den File-Sink ohne hart codierten Index, erzeugt temporäre Verzeichnisse und räumt sie wieder auf. |
| `CapturingSerilogSink` | Hilfsmethode | Threadsichere `LogEvent`-Ablage für Anreicherungsassertions. |

### Betroffene bestehende Tests

| Test / Testklasse | Grund der Anpassung |
|-------------------|---------------------|
| Keine fachliche Anpassung erwartet. | Das Setup-Refactoring ist verhaltenerhaltend und keine bestehende Testsignatur ändert sich. |
| Alle bestehenden Tests indirekt | `[assembly: CaptureConsole]` verändert die stdout-Sammelweise des Testframeworks. Es sind keine Codeanpassungen vorgesehen; die volle Suite muss die Unversehrtheit belegen. |
| Drei bekannt instabile Tests | Keine Änderung. Bei Ausfall im Gesamtlauf einzeln mehrfach wiederholen und ehrlich berichten. |

### E2E-Tests (primärer Funktionsnachweis)

Diese Anforderung betrifft keinen über UI oder Nutzeraktion erreichbaren Benutzerfluss; es gibt keine neue oder
geänderte Oberflächeninteraktion. Deshalb ist kein Playwright-/Browser-E2E-Test der primäre Funktionsnachweis.
Eine bloße Komponentenprüfung genügt aber nicht: Der vollständige Systemablauf wird durch den automatisierten
`OsInterface`-Prozess-Test und zusätzlich durch die dokumentierte reale Publish-/Prozessabnahme ohne UI nachgewiesen.
Die direkten Konsolen-/Dateitests bleiben reguläre blockierende Tests.

| Priorität | Szenario | Testdatei / Testklasse | Abgedecktes Akzeptanzkriterium | Warum E2E/Systemnachweis nötig ist |
|-----------|----------|------------------------|-------------------------------|-----------------------------------|
| Pflicht | Reale Anwendung startet und schreibt Startlogs auf Konsole und in die tagesbasierte Datei | `SerilogProcessTests` plus dokumentierte reale Prozessabnahme | Konsolen- und Dateilogging unter der tatsächlich ausgelieferten Paketkombination | Nur ein echter Prozess belegt Host-Integration, relatives Arbeitsverzeichnis, Paketauflösung und Laufzeitverhalten gemeinsam. |
| Pflicht | Positive und negative Mindestlevel wirken an realen Sinks | `SerilogConsoleTests`, `SerilogFileTests` | Dokumentierte Mindestlevel | Verhindert, dass lediglich Konfigurationswerte gelesen, aber nicht angewendet werden. |

Bestehende E2E-Tests müssen nicht angepasst werden.

| Test / Testklasse | Grund der Anpassung |
|-------------------|---------------------|
| — | Keine bestehenden E2E-Tests betroffen; sie laufen unverändert als Regressionsschutz in der vollen Suite. |

### Lokale Pflichtläufe

Alle Befehle werden aus dem Repository-Wurzelverzeichnis mit dem festgelegten SDK 11.0.101 ausgeführt. Befehle,
Exit-Codes und Zahlen kommen in `serilog-paketmatrix-schritt-3.md`; Rohprotokolle bleiben temporär.

1. `dotnet restore VideoPlayer.sln`
2. `dotnet build VideoPlayer.sln -c Debug`
3. `dotnet build VideoPlayer.sln -c Release`
4. `dotnet format VideoPlayer.sln --verify-no-changes --no-restore --severity error`
5. Security-Scan wie `.github/actions/security-scan`: `dotnet list VideoPlayer.sln package --vulnerable --include-transitive`,
   Ausgabe in `vulnerable-packages-scan.log` sichern und auf `has the following vulnerable packages` sowie `Severity`
   auswerten (lokal bei Bedarf `DOTNET_CLI_UI_LANGUAGE=en`).
6. Statische Analyse exakt wie der CI-Job:
   `dotnet build VideoPlayer.sln -c Debug --no-restore -p:TreatWarningsAsErrors=true "-p:WarningsNotAsErrors=NU1903%3BCS8601%3BCS8602%3BCS8603%3BCS8604%3BCS8618%3BCS8620%3BCS8629%3BCS0436%3BCS0414%3BBL0008"`
7. `dotnet build VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-restore -c Release -p:NoWarn=NU1903`
8. Reguläre Release-Lane:
   `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --filter "Category!=E2E&Category!=OsInterface" --collect:"XPlat Code Coverage" --logger "trx;LogFileName=test-results.trx" --logger "console;verbosity=normal"`
9. ReportGenerator `5.6.3` installieren und wie im CI ausführen:
   `reportgenerator "-reports:VideoWebPlayer.Tests/TestResults/**/coverage.cobertura.xml" "-targetdir:coverage-report" "-reporttypes:TextSummary"`;
   `coverage-report/Summary.txt` muss mindestens 70 % Zeilenabdeckung zeigen.
10. `pwsh VideoWebPlayer.Tests/bin/Release/net11.0/playwright.ps1 install --with-deps chromium`
11. OsInterface-Lane:
    `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --filter "Category=OsInterface" --logger "trx;LogFileName=test-results-os-interface.trx" --logger "console;verbosity=normal"`;
    bei Fehlschlägen `scripts/Retry-FlakyTests.ps1` und `scripts/Analyze-FlakyTestResults.ps1` wie im CI verwenden.
12. Volle ungefilterte Debug-Suite: `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj -c Debug`.
13. `dotnet test tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj -c Debug`.
14. `dotnet run --no-restore --project tools/SecretScan/SecretScan.csproj -- --root . --solution VideoPlayer.sln`.
15. `dotnet run --no-restore --project tools/MarkdownLinkCheck/MarkdownLinkCheck.csproj -- --root . --solution VideoPlayer.sln`.
16. Publish-Nachweis der Build-and-Package-Composite-Action lokal nachstellen, mit lokaler Versionsbezeichnung
    `0.0.0-schritt3-local` als einziger Ersetzung:
    `dotnet publish VideoWebPlayer/VideoWebPlayer.csproj -c Release -r win-x64 --self-contained true -o publish/win-x64 -p:Version=0.0.0-schritt3-local -p:NoWarn=NU1903`
    und
    `dotnet publish VideoWebPlayer/VideoWebPlayer.csproj -c Release -r linux-x64 --self-contained true -o publish/linux-x64 -p:Version=0.0.0-schritt3-local -p:NoWarn=NU1903`.
    Beide Ausgabeverzeichnisse müssen nicht leer sein; Linux wird wie vereinbart erzeugt, aber nicht gestartet.
    Die großen Publish-Artefakte werden nach der Dokumentation wieder entfernt.
17. Die drei bekannt instabilen Tests bei Bedarf einzeln mehrfach wiederholen:
    `Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage`,
    `LiveTv_ClipRun_RendersAggregatedBlockRow_WithInlineDetail`,
    `Sendeplan_ClipFillBlock_ShowsBlockCardAndDetailOverlay`.

## Akzeptanzszenarien

| # | Szenario | Auslöser | Ausgangszustand | Schritte | Sichtbare Wirkung | Nachweis |
|---|----------|----------|------------------|----------|-------------------|----------|
| 1 | Happy Path: Reale Anwendung protokolliert nach dem Start auf Konsole und Datei | Start des Release-Builds als Kindprozess | Kein `Logs`-Verzeichnis im Scratch-Content-Root; keine bestehende Scratch-Datenbank | Publish, isolierter Start mit leer neu aufgebauter Whitelist-Testing-/Prozessüberlagerung und exaktem SQLite-Pfad, Warten auf Lifetime-/Environment-/Content-Root-Marker, portables Beenden per .NET-`Process.Kill(entireProcessTree: true)` und begrenztem Warten | stdout enthält `Now listening on:`, `Application started.`, `Hosting environment: Testing` und den erwarteten Content-Root; keine unbehandelte Startausnahme; `Logs/web-yyyyMMdd.log` existiert, ist nicht leer und enthält Starteinträge | `SerilogProcessTests` und reale Prozessabnahme mit Befehl/Exit-Code |
| 2 | Mindestlevel filtern positiv und negativ | Test schreibt synchron `Debug`/`Information`/`Warning` in verschiedenen Kategorien | Frische temporäre Konfiguration und temporärer Dateipfad | Produktive Konfiguration wird aufgebaut, Marker werden geschrieben, Logger wird disposed | Erlaubte Marker erscheinen in Konsole/Datei, verworfene Marker fehlen | `SerilogConsoleTests`, `SerilogFileTests` |
| 3 | Umgebungsüberlagerung bleibt wirksam | Konfigurationstest wählt Basis/Development/Production/Testing | Reale appsettings-Dateien, keine maschinenspezifische Local-/Env-Überlagerung | JSON-Überlagerung in Anwendungsreihenfolge laden | Erwartete Defaults und Kategorie-Overrides je Umgebung sind wirksam; `Logging`- und `Serilog`-Werte bleiben gespiegelt | `SerilogConfigurationTests` |
| 4 | Aufbewahrung begrenzt die Anzahl passender Logdateien | Erstes Schreiben in ein Verzeichnis mit vorab alt datierten Dateien | Vier alt datierte Dateien `web-20000101.log` bis `web-20000104.log`; keine aktuelle Datei | Logger schreibt ein Ereignis; Sink öffnet aktuelle Datei | Höchstens drei passende Dateien bleiben; die ältesten sind entfernt, die aktuelle Datei ist enthalten | `FileSink_AppliesRetainedFileCountLimit_WhenOpeningFile` |
| 5 | Kontextanreicherung bleibt erhalten | Test schreibt ein Ereignis innerhalb `LogContext.PushProperty` | Produktive `LoggerConfiguration` plus zusätzlicher Test-Sink | Eigenschaft pushen, Ereignis schreiben, `LogEvent` prüfen | Das Ereignisobjekt trägt die Kontexteigenschaft | `LogContextProperty_IsPresentOnCapturedLogEvent` |
| 6 | Rückfall: 11er-Kompatibilität nicht nachweisbar | Restore/Build/Test zeigt unauflösbare Inkompatibilität | Zielversionen zunächst eingetragen oder noch nicht eingetragen | Versionsänderung vollständig zurücknehmen, Tests gegen Ausgangsstand laufen lassen | Pakete bleiben beim bisherigen Stand; Verzicht ist mit Fehlerbild und Datum nachvollziehbar | `serilog-paketmatrix-schritt-3.md`, Release Notes, grüne Testsuite |

## Offene Punkte

Keine.
