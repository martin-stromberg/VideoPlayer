# Übersetzte Anforderung: Logging auf der 11er-Linie absichern (Schritt 3)

## Anforderungstyp

`Feature-Wunsch`

Es liegt kein beobachtetes Fehlverhalten vor. Die Anforderung verlangt die verhaltenerhaltende Absicherung und gegebenenfalls Anhebung der Serilog-Logging-Pipeline nach der bereits erfolgten Umstellung auf `net11.0`.

## Fachliche Zusammenfassung

Die Anwendung `VideoWebPlayer` soll unter .NET 11 weiterhin wie bisher auf Konsole und in täglich rotierende, begrenzt aufbewahrte Dateien protokollieren. Die Pakete `Serilog.AspNetCore` und `Serilog.Settings.Configuration` sowie die verwendeten Sinks `Serilog.Sinks.Console` und `Serilog.Sinks.File` werden auf Kompatibilität mit der neuesten stabilen 11er-Linie geprüft; nur bei nachgewiesener Kompatibilität werden die beiden ersten Pakete angehoben. Da bisher kein automatisierter Test das Logging absichert, werden plattformunabhängige Tests ergänzt, die Konsolen- und Dateiausgabe sowie die konfigurierten Mindestlevel nachweisen. Ist die Kompatibilität nicht nachweisbar, bleiben die Pakete unverändert, und der Verzicht wird als begründeter Folgepunkt dokumentiert.

## Fachlicher Scope

- **Verarbeitungseinheit:** Die Serilog-Logging-Pipeline einer `VideoWebPlayer`-Anwendungsinstanz je Laufzeitumgebung (Standard, Entwicklung, Produktion), vom Einlesen der Konfiguration beim Anwendungsstart bis zur Ausgabe einzelner Logereignisse an Konsole und Datei.
- **Auslösende Ereignisse:**
  - Anwendungsstart: `builder.Host.UseSerilog(...)` liest die Konfiguration ein und richtet die Logging-Pipeline ein.
  - Laufzeitereignis: Anwendungscode oder Framework-Code erzeugt ein Logereignis, das je nach Kategorie und Mindestlevel gefiltert und an die konfigurierten Sinks weitergereicht wird.
  - Entwicklungsereignis: Build, Testsuite und lokaler CI-äquivalenter Lauf werden ausgeführt. Es gibt keine Nutzeraktion und keinen externen Trigger.
- **Erwartete Wirkung:**
  - Logereignisse erscheinen weiterhin auf der Konsole und in Dateien nach dem Muster `Logs/web-.log`.
  - Die Dateirotation bleibt täglich (`rollingInterval`: `Day`), die Aufbewahrung bleibt auf drei Dateien begrenzt (`retainedFileCountLimit`: `3`), und die Datei bleibt gemeinsam nutzbar (`shared`: `true`).
  - Die dokumentierten Mindestlevel bleiben wirksam: im Standard `Warning`, in Entwicklung und Produktion `Information`; die Überschreibungen für `Microsoft.AspNetCore` und `Microsoft.EntityFrameworkCore` bleiben `Warning`, für `VideoWebPlayer.Services` `Debug`, jeweils unter Berücksichtigung der Konfigurationsüberlagerung der Umgebungsdateien.
  - Kontextanreicherung über `FromLogContext` bleibt wirksam.
  - Für Nutzer und nachgelagerte Systeme bleibt Diagnose- und Betriebsverhalten unter .NET 11 unverändert beobachtbar; es entsteht keine neue Oberflächenfunktion.
  - Die Entscheidung über die Serilog-Pakete ist nachvollziehbar dokumentiert: angehoben mit Kompatibilitäts- und Lizenznachweis oder nicht angehoben mit begründeter Rückfallregel.
- **Umgang mit fehlenden Objekten:**
  - Bestehende Konfigurationsdateien `appsettings.json`, `appsettings.Development.json` und `appsettings.Production.json`: wiederverwenden; nur anpassen, wenn ein nachgewiesener Breaking Change das Konfigurationsschema erzwingt.
  - Lokale Konfiguration `appsettings.Local.json`: weiterhin als bestehende Überschreibungsebene berücksichtigen, nicht neu einführen.
  - Logverzeichnis `Logs` unterhalb des Inhaltsverzeichnisses: beim Anwendungsstart erzeugen (bestehendes Verhalten in `Program.cs`).
  - Logdateien: durch den Datei-Sink erzeugen lassen; keine leeren Produktivdateien ins Repository aufnehmen.
  - Neue stabile 11er-Paketversionen: verwenden, wenn Existenz, Zielframework-Kompatibilität und Laufzeitverhalten nachgewiesen sind; andernfalls verwerfen und die bisherigen Versionen behalten.
  - Testspezifische temporäre Inhalts- und Logverzeichnisse: je Test erzeugen und wieder aufräumen.
- **Scope-Ausschlüsse:**
  - Keine Läufe der CI auf Linux-Runnern und keine Linux-Ausführung als Abnahmekriterium dieses Schritts. Die Plattformunabhängigkeit der Tests ist dennoch verbindlich, weil die CI sie später auf Linux ausführt.
  - Keine neue Logging-Oberfläche, keine geänderten Berechtigungen und keine fachliche Änderung daran, welche Anwendungsereignisse grundsätzlich protokolliert werden.
  - Keine zusätzlichen Sinks, keine neue zentrale Logging-Architektur und keine freiwillige Umstellung des Konfigurationsschemas.
  - Keine Anhebung der Serilog-Pakete ohne nachgewiesene Kompatibilität; keine Vorabversion, wenn die Anforderung eine stabile 11er-Version verlangt.
  - Keine Erweiterung der Ausnahmeliste der statischen Analyse und keine pauschale Unterdrückung neuer Warnungen.
  - Keine Deaktivierung oder Abschwächung von Tests, insbesondere nicht der drei bekannt instabilen Tests (Off-Air-Bild bei Live-TV, Live-TV-Clipblock-Zeile, Sendeplan-Clipfüllblock).
  - Keine Änderung anderer Paketgruppen wie Microsoft-Pakete, `msTools.Backup`, `msTools.Updater` oder Testwerkzeuge in diesem Schritt.
  - Keine Migration, keine Datenbankschemaänderung und kein Backup-Regressionstest, solange das Logging keine Datenhaltung verändert.
  - Kein direkter PR oder Push eines Schritt-Branches nach `staging`.

## Betroffene Klassen und Komponenten

**Projektdateien und Pakete:**
- `VideoWebPlayer/VideoWebPlayer.csproj`
  - `Serilog.AspNetCore` derzeit `10.0.0`
  - `Serilog.Settings.Configuration` derzeit `10.0.1`
  - `Serilog.Sinks.Console` derzeit `6.1.1`
  - `Serilog.Sinks.File` derzeit `7.0.0`
- Transitiv relevante Serilog-Pakete wie `Serilog`, `Serilog.Extensions.Hosting` und `Serilog.Extensions.Logging` sind bei der Kompatibilitätsbewertung mitzuberücksichtigen.

**Start und Konfiguration:**
- `VideoWebPlayer/Program.cs`
  - `Directory.CreateDirectory(Path.Combine(builder.Environment.ContentRootPath, "Logs"))`
  - `builder.Host.UseSerilog((ctx, services, cfg) => cfg.ReadFrom.Configuration(ctx.Configuration).ReadFrom.Services(services).Enrich.FromLogContext())`
- `VideoWebPlayer/appsettings.json`
  - `Serilog:Using`
  - `Serilog:MinimumLevel`
  - `Serilog:WriteTo`
  - `Serilog:Enrich`
  - parallel vorhandene `Logging:LogLevel`-Werte
- `VideoWebPlayer/appsettings.Development.json`
- `VideoWebPlayer/appsettings.Production.json`
- `VideoWebPlayer/appsettings.Testing.json` nur als Ausgangsbasis der Testumgebung; sie enthält derzeit keine eigene Serilog-Überschreibung.

**Tests:**
- Neue plattformunabhängige Tests in `VideoWebPlayer.Tests` für Konfigurationseinlesung, Konsolensenke, Dateisenke und Mindestlevel. Eine eigene Testklasse wie `SerilogConfigurationTests` ist voraussichtlich neu zu erstellen; der konkrete Name ist ein Implementierungsvorschlag, keine bestehende Konvention.
- Bestehende Hilfsmittel für temporäre Verzeichnisse, insbesondere `TempDirectoryCleanup`, können wiederverwendet werden.
- Die volle bestehende Testsuite einschließlich Oberflächen-, Linkprüfer- und Secret-Scanner-Prüfungen bleibt Abnahmegegenstand.

**Dokumentation und Nachweis:**
- `docs/RELEASE_NOTES.md` für die Paketentscheidung und gegebenenfalls den begründeten Folgepunkt.
- Dokumentation unter `docs/help/` und gegebenenfalls `README.md`, falls sich bedien- oder betriebsrelevante Logging-Konfiguration ändert.
- Abnahmebericht und projektbezogene Nachweise für Befehle, Exit-Codes, Lizenzprüfung, Paketentscheidung und Konfigurationsschema.
- `.github/workflows/pr-staging-ci.yml` sowie die übrigen CI-/Release-Skripte sind zu prüfen, wenn neue Hauptversionen eingeführt werden; eine Änderung ist nicht automatisch Teil des Scopes.

**Voraussichtlich nicht betroffen:**
- Datenmodellklassen, EF-Migrationen und `VideoWebPlayerBackupData`
- Fachliche Services, Controller, Razor-Komponenten und Berechtigungslogik
- Interfaces und Enums, sofern keine testbedingte Auslagerung des Serilog-Setups erforderlich wird

## Implementierungsansatz

- **Ausgangspunkt:** Schritt 2 ist abgeschlossen. Build und volle Testsuite laufen unter `net11.0` bereits mit den bisherigen Serilog-Versionen; dies belegt Grundlauffähigkeit, aber noch nicht die geforderte Kompatibilität der 11er-Serilog-Linie und noch nicht das konfigurierte Ausgabeverhalten.
- **Paketentscheidung:** Für `Serilog.AspNetCore` und `Serilog.Settings.Configuration` die jeweils neueste stabile 11.x-Version ermitteln, deren Zielframeworks und Abhängigkeiten prüfen und die Kompatibilität von `Serilog.Sinks.Console` sowie `Serilog.Sinks.File` belegen. Erst danach die Paketversionen in `VideoWebPlayer.csproj` anheben.
- **Kompatibilitätsnachweis:** Restore, Debug- und Release-Build, die neuen Logging-Tests und die volle Testsuite bilden zusammen den technischen Nachweis. Ein reiner Restore- oder Compile-Erfolg allein genügt nicht, weil die Anforderung sichtbares Laufzeitverhalten verlangt.
- **Rückfallregel:** Ist keine stabile kompatible 11er-Version nachweisbar oder zeigt die Prüfung unauflösbare Inkompatibilitäten, bleiben die Versionen unverändert. Der Folgepunkt wird mit konkreter Begründung und Prüfstand dokumentiert und in `docs/RELEASE_NOTES.md` aufgenommen.
- **Lizenz und CI:** Für jede neu eingeführte NuGet-Hauptversion Lizenz, Release-Build und CI-Skripte prüfen und das Ergebnis paketweise dokumentieren.
- **Konfiguration:** Die vorhandene Konfiguration bleibt Ausgangspunkt. Breaking Changes werden nur durch die minimal nötige Schemaanpassung behoben; jede solche Anpassung wird beschrieben. Die parallel vorhandene `Logging`-Konfiguration wird nicht unreflektiert entfernt.
- **Testbarkeit:** Der Serilog-Aufruf liegt derzeit direkt in `Program.cs`. Falls er so nicht isoliert prüfbar ist, kann das Setup in eine interne, vom Produktivstart weiterhin identisch aufgerufene Erweiterungsmethode ausgelagert werden. Diese Auslagerung ist eine Annahme beziehungsweise ein zulässiges Refactoring, keine fachliche Verhaltensänderung.
- **Logging-Tests:** Tests sollen mit isolierten temporären Inhaltsverzeichnissen die tatsächlichen `appsettings`-Werte einlesen beziehungsweise die gleiche Konfigurationsüberlagerung wie die Anwendung nutzen. Sie prüfen positive und negative Fälle der Mindestlevel, also sowohl sichtbar werdende als auch verworfene Logereignisse. Dateipfade werden über `Path.Combine` beziehungsweise plattformneutrale APIs behandelt; Zeilenenden werden nicht wörtlich als `\r\n` angenommen.
- **Konsolen- und Dateinachweis:** Die Konsolenausgabe ist ohne Beeinflussung parallel laufender Tests zu belegen. Für die Dateiausgabe ist eine tatsächlich geschriebene temporäre Logdatei mit Datumsmuster und erwartetem Inhalt zu prüfen. Rotation und Aufbewahrung sind mindestens als wirksam eingelesene Konfiguration nachzuweisen; ob ein zeitgesteuerter Verhaltenstest nötig ist, bleibt eine offene Klärung.
- **Warnungen:** Neue Warnungen aus der Paket- oder API-Anhebung, die der Pflicht-CI-Job als Fehler wertet, durch vorgesehene Ersatz-APIs beheben. Keine Unterdrückung und keine Erweiterung der Ausnahmeliste.
- **Instabile Tests:** Bei einem Fehlschlag der drei bekannt instabilen Tests diese nach Repository-Regel einzeln mehrfach wiederholen und das Ergebnis ehrlich berichten. Andere Fehlschläge oder veränderte Fehlerbilder gelten als Regression.
- **CI-äquivalenter Lauf:** Die Befehlsfolgen der Pflicht-Jobs der PR-CI nach `staging`, insbesondere Formatprüfung, Sicherheitsprüfung, statische Analyse mit Warnungen als Fehler, Testbuild, reguläre Tests mit Abdeckung und OS-Schnittstellentests, lokal mit dem festgelegten SDK ausführen. Befehle, Exit-Codes und Ergebnisse werden im Abnahmebericht belegt.
- **Abhängigkeiten:** Der Schritt setzt auf dem gemergten Stand von Schritt 2 auf und verändert weder Zielframework noch die bereits angehobene Microsoft-Paketlinie.

## Konfiguration

Keine neue fachliche Konfiguration. Die Verhaltensteuerung bleibt in den bestehenden Anwendungseinstellungen:

- `Serilog` in `appsettings.json` als Basis
- umgebungsspezifische Überschreibungen in `appsettings.Development.json` und `appsettings.Production.json`
- lokale Überschreibung über `appsettings.Local.json` entsprechend dem bestehenden Lademechanismus `AddLocalJsonConfiguration()`

Eine Schemaänderung ist nur zulässig, wenn ein nachgewiesener Breaking Change der angehobenen Serilog-Version sie erzwingt. Sie muss zusammen mit der Paketentscheidung dokumentiert werden.

## Offene Fragen

1. **Zielversionen und TFM-Matrix:** Welche stabilen 11.x-Versionen von `Serilog.AspNetCore` und `Serilog.Settings.Configuration` sind zum Umsetzungszeitpunkt die neuesten, welche Zielframeworks unterstützen sie, und welche transitive Serilog-Version ziehen sie nach? Das ist vor der Implementierung durch Paketrecherche zu klären.
2. **Sink-Kompatibilität:** Sind `Serilog.Sinks.Console` `6.1.1` und `Serilog.Sinks.File` `7.0.0` mit der gewählten 11er-Linie nachweisbar kompatibel, oder erzwingt die Anhebung auch Sink-Updates? Die Anforderung verlangt hier nur eine Verträglichkeitsprüfung, keine automatische Anhebung.
3. **Prüftiefe für Rotation und Aufbewahrung:** Genügt für `rollingInterval` und `retainedFileCountLimit` der Nachweis der wirksam eingelesenen Konfiguration plus Dateiausgabe, oder muss das Rotations- beziehungsweise Aufbewahrungsverhalten zeit- beziehungsweise dateibasiert ausgelöst werden? Das Abnahmekriterium nennt ausdrücklich nur Konsolen- und Dateilogging mit Mindestleveln, die Beschreibung aber auch die tägliche Rotation und begrenzte Aufbewahrung.
4. **Verhältnis von `Serilog`- und `Logging`-Konfiguration:** Sollen die Tests ausschließlich die effektive Serilog-Pipeline prüfen oder zusätzlich die parallel vorhandenen `Logging:LogLevel`-Werte als Konfigurationsbestand absichern? Die Laufzeitwirkung der Anwendung wird durch Serilog bestimmt; eine Entfernung der parallelen Werte ist nicht Teil des Auftrags.
5. **Konsolen-Nachweis unter Testparallelität:** Wie wird die Konsolenausgabe in xunit so abgefangen oder beobachtet, dass parallele Tests keine fremden Ausgaben in den Nachweis mischen? Diese technische Klärung muss vor der Implementierung der Tests erfolgen, ohne Testparallelität global abzuschalten.
6. **Dokumentationskontext:** Die Datei `docs/features.md`, auf die die Übersetzungsanleitung verweist, existiert in diesem Repository nicht. Der Bezug auf vergleichbare Features wurde deshalb nicht über diese Datei hergestellt; diese Einschränkung ist dokumentiert, statt eine fehlende Bestandsdatei anzunehmen.
