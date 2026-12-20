# Implementierung Schritt 1 – Issue 411

## Umsetzung

- `Helpers/ChromiumTestLauncher` startet ausschließlich Chromium mit frischen Optionen, `--disable-custom-jumplist` und standardmäßig `Headless=true`; der echte Windows-Nachweis nutzt `false`.
- Alle 19 vorhandenen Startstellen umgestellt. Kontext-/Server-/Datenbankbesitz, Fehlerverhalten und Dispose bleiben unverändert.
- Browserfreier Repository-Guard für C#, Skripte, Workflow-/Projektbefehle und Paketdateien, neue Verzeichnisse und Shebang-Dateien. Ausgeschlossen sind Buildausgaben, .git, node_modules und vendorte wwwroot/lib-Dateien. C#-Kommentare/Literale werden zeilentreu ausgeblendet; Skripte bewusst konservativ geprüft. Nur der genaue Launcherpfad darf selbst starten. Scannerbeispiele bleiben In-Memory, keine Testklassen-Allowlist.
- Options-Tests prüfen Pflichtargument, beide Modi, Standard und unabhängige Optionen. Guard-Gegenbeispiele prüfen Receiver-Aliase, mehrzeilige Aufrufe, persistente Starts, dynamischen JS/Python-Zugriff, PowerShell und Screenshot-CLI.
- Windows-Test in OsInterface und nicht parallelisierter Collection. Außerhalb Windows explizit nicht anwendbar; auf Windows keine Skip-Abkürzung bei fehlendem Browser oder Nachweiszugriff.
- Release Notes ergänzt. Keine Abhängigkeiten, Tabellen, Migrationen oder Backup-Vertragsänderungen.

## Selbst ausgeführte Nachweise

Arbeitsverzeichnis: `C:/Users/Martin/AppData/Local/Temp/ci411-implement`. Alle Befehle mit erforderlichem erhöhtem Zugriff auf NuGet/Browser/AppData ausgeführt. Logs/TRX unter `evidence/`.

1. Vor Fix: `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --filter FullyQualifiedName~ChromiumLaunchConventionTests --logger 'trx;LogFileName=guard-red.trx' --results-directory <evidence>`: 1 fehlgeschlagen, 11 erfolgreich, 0 übersprungen; Guard meldet exakt die 19 ungeschützten Starts. Kein Browser gestartet.
2. Nach allen 19 Umstellungen: Filter `FullyQualifiedName~ChromiumLaunchConventionTests|FullyQualifiedName~ChromiumTestLauncherTests`, `guard-green` und `guard-final`: jeweils 15 erfolgreich, 0 Fehler/Skips (vor zusätzlichen Scanner-Gegenbeispielen).
3. Mutation Pflichtargument auf `--mutation-removed`: Filter `FullyQualifiedName~ChromiumTestLauncherTests`, `options-mutation`: alle 3 Tests erwartungsgemäß fehlgeschlagen.
4. Mutation neue `Helpers/MutationProbe.cs` mit `var alias = p.Chromium; await alias.LaunchAsync(new());`: Filter `FullyQualifiedName~ChromiumStarts_WhenTemporaryProfilesAreUsed`, `guard-mutation`: 1 erwarteter Fehler mit Datei/Zeile. Beide Mutationen vollständig zurückgenommen. Danach Schutztests grün.
5. Erster geschützter Windows-Versuch (`windows.log/.trx`) scheiterte an CDP `Browser.getBrowserCommandLine`: aktueller Browser hat kein `--enable-automation`. Browser wurde im finally geschlossen. Kein ungeschützter Baselinelauf. Nachweis daraufhin planmäßig über `SystemInfo.getProcessInfo`-Browser-PID und genau dessen Windows-CIM-CommandLine umgestellt; keine zusätzliche Launcheroption.
6. `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --filter FullyQualifiedName~ChromiumJumpListWindowsTests --logger 'trx;LogFileName=windows-process.trx' --results-directory <evidence>`: 1 erfolgreich, 0 Fehler/Skips. Manifestordner `evidence/windows-20261220T190718229/`. Windows 10.0.26300, Playwright 1.65.1, Chromium 159.0.8154.6; Browser-PID 29232. Tatsächliche Kommandozeile enthält Pflichtflag und kein Headless-Argument. Profil `playwright_chromiumdev_profile-OGWa8Y`, erfolgreicher data:-Seitenaufruf mit Titel `protected-launch`, Start 19:07:19Z, Ende 19:07:49Z, Profil durch Playwright entfernt. Drei nach Browserende im Abstand von 2 Sekunden aufgenommene Manifeste identisch zum Ausgangszustand: keine neue/geänderte/gelöschte Datei, damit auch keine neue profilspezifische Sprungliste. Keine fremden Dateien/Prozesse verändert.

## Grenzen und auftragsfremde Befunde

Der Guard ist eine konservative textuelle Konvention, keine vollständige Analyse beliebig verschleierter Programme. Die Windows-Prüfung schlägt bei jeder Shell-Differenz als uneindeutig fehl, statt unbekannte neue Dateien als Erfolg einzustufen. Vorhandene Compilerwarnungen wurden nicht bereinigt. Kein eigener Abnahmebericht; unabhängige Prüfung folgt.

Zwischenstand: vollständige Suite läuft seit 20:08:20+01:00; ein BackupUpload-URL-Timeout gemeldet, isolierte Wiederholungen nach Abschluss offen. Finale Scanner-Gegenbeispiele erweitert; abschließender gefilterter Lauf und finale Builds offen. Debug/Release vor diesen ausschließlich Guard-/Dokuergänzungen jeweils 0 Fehler.

Blockierende Artefaktkorrektur: defekten Markdownlink im versionierten inventory/tests.md durch Klartext mit Herkunftshinweis ersetzt. Automatische Freigabeprüfung lehnte Kopieren/Commit des fremden untracked Baselinelogs ab (AGENTS-Regel zu fremden Dateien); keine fremde Datei übernommen. Sichere Alternative nach Koordinatorweisung ausgeführt.
