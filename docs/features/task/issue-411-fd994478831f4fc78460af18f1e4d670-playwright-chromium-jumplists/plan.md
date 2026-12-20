# Umsetzungsplan: Playwright-Chromium ohne Windows-Sprunglisten

## Übersicht

Alle 19 vorhandenen Chromium-Starts werden über einen kleinen gemeinsamen Testlauncher geführt, der `--disable-custom-jumplist` setzt. Ein browserfreier Repository-Guard verhindert weitere direkte Starts; der tatsächliche Effekt wird nach dem Fix unter Windows anhand wirksamer Prozessargumente und eines Vorher/Nachher-Vergleichs von `CustomDestinations` geprüft. Grundlage sind `requirement.md`, `inventory.md`, `inventory/querschnitt.md` und `inventory/tests.md` (Basis `cd5ffaab`).

## Scope-Klärung

| Feld | Festlegung |
|---|---|
| Verarbeitungseinheit | Jeder repositoryeigene Playwright-Chromium-Start mit temporärem Profil, einschließlich unterstützender Skripte und Fixtures. |
| Auslösende Ereignisse | E2E-Testinitialisierung, Browserhelfer und Screenshot-/Diagnoseskripte. |
| Erwartete Wirkung | Effektive Startargumente enthalten `--disable-custom-jumplist`; keine neue dem Testprofil zugeordnete Sprunglistendatei. |
| Umgang mit fehlenden Objekten | Gemeinsamen Launcher neu anlegen; Playwright erzeugt temporäre Profile wie bisher. Fehlende Browserinstallation als fehlgeschlagene Voraussetzung melden, niemals als erfolgreichen Nachweis überspringen. Fehlendes `CustomDestinations` als leeren Ausgangszustand dokumentieren, nachher erneut prüfen. |

### Scope-Ausschlüsse

Keine. Es handelt sich um Testinfrastruktur, ohne neues UI-Feature. Die Bestandsaufnahme findet derzeit keine ausführbaren Skripte mit Chromium-Starts; zukünftige Skripte unterliegen demselben Guard.

## Designentscheidungen

| Komponente / Bereich | Gewählter Ansatz | Begründung |
|---|---|---|
| `Helpers/ChromiumTestLauncher.cs` | Kleiner statischer Gateway mit `LaunchAsync(IPlaywright, bool headless = true)` und internem `CreateLaunchOptions(bool headless = true)`; liefert `Task<IBrowser>`. | Alle 19 Stellen benötigen derzeit ausschließlich `Headless = true`. Eine allgemeine Browserabstraktion, DI oder frei überschreibbare Sicherheitsoptionen wären unnötig. |
| Startoptionen | Für jeden Aufruf neue `BrowserTypeLaunchOptions` mit dem übergebenen Headless-Wert (Standard `true`) und dem notwendigen Argument. | Keine veränderbare globale Optionsinstanz; vorhandenes Verhalten bleibt wirksam. Bei während der Umsetzung gefundenen weiteren Optionen diese explizit erhalten und prüfen. |
| Guard | Repositoryweiter, browserfreier Konventionstest mit wiederverwendbarer Dateiprüfung und eng begrenzter Ausnahme nur für den zentralen Launcher. | Keine Liste der heutigen 19 Dateien als Suchumfang; neue Dateien und Skripte müssen automatisch erfasst werden. |
| Aliase und Skripte | Direkte Playwright-Browser-Launch-Aufrufe außerhalb des Launchers verbieten, auch über Variablen/Aliase; C#-Launch-Methodennamen unabhängig vom Receiver erkennen, Skript-Startmuster einschließlich `.launch`, persistentem Start und dynamischem Zugriff konservativ erkennen. | Eine Suche nur nach `Chromium.LaunchAsync` lässt `var browserType = playwright.Chromium; browserType.LaunchAsync(...)` durch. Verdächtige dynamische Startkonstruktionen dürfen nicht stillschweigend bestehen bleiben. Kein zusätzlicher Parser oder NuGet-Hauptversionswechsel. |

## Programmabläufe

### Geschützter Start

1. Die bestehende Initialisierung erzeugt `IPlaywright`.
2. Sie ruft `ChromiumTestLauncher.LaunchAsync` auf; dieser erzeugt frische Optionen und startet Chromium mit dem Pflichtargument.
3. Kontext-, Seiten-, Kestrel- und Datenbankinitialisierung laufen unverändert weiter.
4. Die bisherige Cleanup-Reihenfolge schließt Kontext und Browser und entsorgt Playwright/Testserver auch im Fehlerfall. Der Launcher übernimmt keinen fremden Lebenszyklus.

Beteiligt: `ChromiumTestLauncher`, alle unten aufgeführten Klassen und deren bestehende Dispose-/Cleanup-Methoden.

### Guard vor und nach dem Fix

1. Repository-Root über `VideoPlayer.sln` finden; bei fehlendem Root fehlschlagen statt keine Dateien zu prüfen.
2. Repositoryeigene ausführbare Quellen und Skripte rekursiv prüfen: mindestens `.cs`, `.csx`, `.ps1`, `.sh`, `.bash`, `.cmd`, `.bat`, `.py`, `.js`, `.jsx`, `.mjs`, `.cjs`, `.ts`, `.tsx` sowie eingebettete ausführbare Workflow-/Projektbefehle in `.yml`, `.yaml`, `.csproj`, `.props`, `.targets` und relevante Paket-Skripte. Neue Dateien unter neuen Verzeichnissen sind eingeschlossen. Ausschlüsse für `.git`, `bin`, `obj`, `node_modules`, vendorte Bibliotheken und reine Dokumente begründen und eng halten; kein pauschaler Ausschluss von `scripts` oder Testinfrastruktur.
3. Direkte Starts außerhalb des exakt benannten Launchers mit Datei und Zeile melden. Scanner-Testdaten als In-Memory-Zeichenketten prüfen; keine pauschale Ausnahme für die Testklasse einführen. Kommentare/Strings und bewusst konservative Treffer anhand vorhandener Quellen behandeln, ohne Startcode über Aliase oder mehrzeilige Schreibweise durchzulassen. Dateierweiterungslose eigene Skripte anhand Shebang einbeziehen.
4. Der Regressionstest muss vor dem Fix an den vorhandenen 19 ungeschützten Starts scheitern, ohne Chromium zu starten. Danach nur den Launcher zulassen und dessen Konfiguration separat prüfen.
5. Fehlende oder entfernte Pflichtargumente lassen den Options-Test scheitern; ein vorübergehend eingefügter direkter Start lässt den Guard scheitern. Änderungen zur Mutationsprüfung anschließend vollständig zurücknehmen.

### Kontrollierter Windows-Nachweis

1. Erst nach grünen browserfreien Schutztests ausführen. Windows, installierter Playwright-Browser und lesbarer Prozess-/Profilnachweis sind Pflichtvoraussetzungen; ein Skip ist kein Abnahmeergebnis.
2. Ohne andere gleichzeitig laufende Testbrowser Ausgangszustand von `%AppData%/Microsoft/Windows/Recent/CustomDestinations` aufnehmen: Pfade, Zeitstempel, Größe und Hash vorhandener Dateien, Zeitpunkt und Windows-/Playwright-Version dokumentieren. Vorhandene Dateien weder löschen noch verändern.
3. Über den produktiv verwendeten Launcher einen echten Chromium-Browser mit neuem temporären Profil und `headless: false` starten, damit der Windows-Shellpfad tatsächlich beansprucht wird. Die bestehenden 19 Tests behalten den Standard `true`. Im laufenden Browser dessen tatsächliche Browserprozess-Kommandozeile und `--user-data-dir` dokumentieren (z. B. CDP `Browser.getBrowserCommandLine` am Browser oder nachweislich zugehöriger Windows-Prozess). PID/Profilpfad, Headless-Modus und `--disable-custom-jumplist` müssen zum selben Lauf gehören. Der Inhalt der Optionsklasse allein ist kein Wirkungsnachweis.
4. Einen einfachen Seitenaufruf durchführen und erfolgreich nachweisen; Browser regulär schließen, Playwright entsorgen. Profilbereinigung abwarten und belegen. Kein ungeschützter Kontrollstart als Vergleich.
5. Nach regulärem Browserende und begrenzter Nachbeobachtung erneut inventarisieren; mehrere stabile Aufnahmen statt unmittelbar nach Launch Erfolg behaupten. Neue Dateien auf Zuordnung zum dokumentierten Profil prüfen (Dateiinhalte einschließlich Unicode-Verweise/Profilbezug bzw. belastbarer Shell-Zuordnung), vorhandene Änderungen ebenfalls dokumentieren. Parallelaktivität oder nicht zuordenbare neue Dateien machen den Nachweis uneindeutig: isoliert wiederholen, nicht als Erfolg werten. Bei fehlendem Ordner vor und nach dem Lauf den Zustand ausdrücklich protokollieren.
6. Nachweis mit Vorher-/Nachhermanifest, Differenz, wirksamer Kommandozeile, Start-/Endzeit, erfolgreichem Seitenaufruf und Cleanup-Ergebnis im Feature-Verzeichnis ablegen. Bei Fehlern über `finally` regulär aufräumen; verbleibende eigene Prozesse/temporäre Profile melden und gezielt bereinigen. Keine fremden Browser oder Sprunglistendateien anfassen.

## Neue Klassen

| Klasse | Typ | Zweck |
|---|---|---|
| `Helpers/ChromiumTestLauncher` | Statische Testhilfsklasse | Einziger tatsächlicher Chromium-Start mit geschützten Optionen. |
| `ChromiumLaunchConventionTests` | xUnit-Testklasse | Repository-Guard und isolierte Scanner-Gegenbeispiele ohne Browser. Scanner als private/interne Hilfsmethode derselben Testinfrastruktur halten. |
| `ChromiumTestLauncherTests` | xUnit-Testklasse | Frische Optionsobjekte, Pflichtargument und bestehendes Headless-Verhalten prüfen. |
| `ChromiumJumpListWindowsTests` | Windows-/OsInterface-Testklasse | Echter Lauf, Prozessargumente und reproduzierbarer Vorher/Nachher-Nachweis einschließlich Cleanup. |

## Änderungen an bestehenden Klassen

An allen 19 Fundstellen unten ausschließlich den Browser-Launch durch `ChromiumTestLauncher.LaunchAsync` ersetzen und nötigen Namespace ergänzen. Keine neuen Eigenschaften, Events oder Handler. Bestehende Testmethoden, Browserkontexte, Überspringungsregeln, Ressourcenbesitz und Aufräumlogik unverändert lassen. Insbesondere das harte Fehlerverhalten von `SeasonalGenresE2ETests` und die bestehende `SkipBrowser`-Logik von `PlaylistsE2ETestBase` nicht vereinheitlichen; der neue Nachweistest darf letztere nicht erben.

## Datenbankmigrationen

Keine. Keine neuen Tabellen/Spalten oder Backup-Vertragsänderungen; deshalb keine ergänzende Alt-Backup-Migration erforderlich.

## Validierungsregeln

Keine neuen Benutzereingaben oder externen Fachschnittstellen. Interne Guard- und Nachweisvoraussetzungen sind oben festgelegt; fehlende Browser oder unlesbare Nachweisdaten führen zu einem klaren Fehler.

## Konfigurationsänderungen

Keine neuen `appsettings`- oder Benutzereinstellungen. `--disable-custom-jumplist` wird unveränderlicher Bestandteil der gemeinsamen Startkonvention. Bestehende .NET-/Playwright-/xUnit-Versionen weiterverwenden.

## Seiteneffekte und Risiken

- Alle Browser-Fixtures betroffen: fehlerhafte Umstellung könnte Setup und Dispose verändern; nur Launch austauschen und vorhandene E2E-Suite ausführen.
- Guard darf nicht nur aktuelle Schreibweisen erkennen. Kleine Negativbeispiele für Aliase, mehrzeilige Aufrufe und Skripte sind Pflicht. Vollständige statische Analyse beliebig verschleierter Programme ist keine seriöse Zusage; konservative Verdachtsmeldungen und nachvollziehbare Auflösung statt stiller Allowlist-Erweiterung.
- Windows-Shell schreibt asynchron; fremde Desktopaktivität kann den Nachweis verfälschen. Nachbeobachtung und Zuordnung sind erforderlich.
- Baseline-Restore scheiterte am Lesen von `C:/Users/Martin/AppData/Roaming/NuGet/NuGet.Config`; es liefen keine Tests. Vor Implementierungschecks Zugriff beziehungsweise zulässige NuGet-Konfiguration herstellen, Blockaden protokollieren. Kein Browserlauf vor Fix zum Nachholen der Baseline.
- Keine neuen Drittanbieterpakete oder Lizenzrisiken geplant. Hilfedokumentation und README benötigen keine UI-Anleitung; Release Notes bei bestehender Konvention um die behobene Windows-Testnebenwirkung ergänzen.

### Querschnittsliste

Pfade relativ zu `VideoWebPlayer.Tests`; Zeilen entsprechen der Bestandsaufnahme. Jede Stelle wird migriert, weil sie bislang ohne Pflichtargument startet.

| Fundstelle | Entscheidung | Begründung |
|---|---|---|
| `AccountRegisterPageE2ETests.cs:49` | Migriert | Gemeinsamer Launcher. |
| `AgeRatingE2ETests.cs:100` | Migriert | Gemeinsamer Launcher. |
| `BackupUploadE2ETests.cs:87` | Migriert | Gemeinsamer Launcher. |
| `DevicePairingE2ETests.cs:67` | Migriert | Gemeinsamer Launcher. |
| `Helpers/MediaBoxContextMenuE2ETestBase.cs:74` | Migriert | Auch abgeleitete Tests schützen. |
| `Helpers/PlaylistsE2ETestBase.cs:97` | Migriert | Auch abgeleitete Tests schützen. |
| `MediaSourceAdminFullScanE2ETests.cs:84` | Migriert | Gemeinsamer Launcher. |
| `MediaSourceDeleteE2ETests.cs:75` | Migriert | Gemeinsamer Launcher. |
| `MediaSourceExplorerRescanE2ETests.cs:93` | Migriert | Gemeinsamer Launcher. |
| `MediaSourceHiddenInMenuE2ETests.cs:84` | Migriert | Gemeinsamer Launcher. |
| `MediaSourceLocalDirectoryE2ETests.cs:75` | Migriert | Gemeinsamer Launcher. |
| `MediaSourceSwitchE2ETests.cs:79` | Migriert | Gemeinsamer Launcher. |
| `MovieCollectionEditE2ETests.cs:74` | Migriert | Gemeinsamer Launcher. |
| `PairingBootstrapE2ETests.cs:67` | Migriert | Gemeinsamer Launcher. |
| `ProgramSettingsE2ETests.cs:76` | Migriert | Gemeinsamer Launcher. |
| `SeasonalGenresE2ETests.cs:69` | Migriert | Auch target-typed `new()` ersetzen. |
| `UnlockedMediaE2ETests.cs:75` | Migriert | Gemeinsamer Launcher. |
| `UnlockedSourceE2ETests.cs:77` | Migriert | Gemeinsamer Launcher. |
| `UpdatesPageE2ETests.cs:85` | Migriert | Gemeinsamer Launcher. |

Skripte: derzeit keine weitere Startstelle. CI-`playwright.ps1 install` bleibt unverändert, da es installiert und keinen Testbrowser startet; Guard muss Installation und Start unterscheiden.

## Umsetzungsreihenfolge

1. **Browserfreien Regressionstest und Scanner schreiben.** Voraussetzungen: vorhandenes Testprojekt, Root-Suchmuster und lesbare NuGet-Konfiguration. Guard zuerst gegen unveränderte Quellen ausführen; roten Nachweis mit 19 Fundstellen sichern. Kein Chromium-Start.
2. **Launcher und Options-Tests ergänzen.** Voraussetzungen: Playwright 1.65.1 und xUnit v3 vorhanden; Schritt 1. Pflichtargument und Headless belegen; geteilte mutable Optionen ausschließen.
3. **19 Starts migrieren.** Voraussetzungen: Launcher aus Schritt 2. Alle Querschnittsstellen umstellen, Skriptsuche wiederholen, Guard/Options-Tests grün ausführen. Guard-/Options-Mutationen durchführen und zurücknehmen.
4. **Windows-Nachweis implementieren und ausführen.** Voraussetzungen: Schutztests grün, Windows und Browser installiert, Snapshot-/Prozesszugriff, ruhiges Ausführungsfenster. `OsInterface`-Zuordnung nach bestehenden Projektkonventionen; bei Testklassifizierung vorhandene Reflection-Konvention beachten. Erst geschützten echten Lauf durchführen und vollständig dokumentieren.
5. **Gesamtprüfung und Dokumentation.** Voraussetzungen: Schritte 1–4. `dotnet build VideoPlayer.sln -c Debug`, `dotnet build VideoPlayer.sln -c Release` und volle `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` ausführen. Testzahlen, Skips und TRX/Logs festhalten. Einmalig flackernde Playwright-Tests mehrfach einzeln wiederholen und ehrlich berichten; keine Abschwächung/Deaktivierung. Release Notes bei Bedarf ergänzen. Umsetzung und unabhängige Abnahme gemäß AGENTS getrennt halten; der Implementierer schreibt keinen eigenen Abnahmebericht.

## Tests

### Neue Tests

| Test / Hilfsmethode | Testklasse | Prüfung |
|---|---|---|
| `ChromiumStarts_WhenTemporaryProfilesAreUsed_MustUseProtectedLauncher` | `ChromiumLaunchConventionTests` | Zuerst vor Fix rot: tatsächliche ungeschützte Repository-Starts melden, ohne Chromium auszuführen. Danach grün. |
| `CreateLaunchOptions_ContainsRequiredArgumentAndHeadless` | `ChromiumTestLauncherTests` | Exaktes Pflichtargument für Headless-Standard und headed Nachweislauf; bestehender Standard bleibt `true`. Entfernen des Arguments lässt Test scheitern. |
| `CreateLaunchOptions_ReturnsIndependentOptions` | `ChromiumTestLauncherTests` | Mutation eines Optionsobjekts beeinflusst den nächsten Start nicht. |
| `Guard_RejectsDirectAndAliasedLaunches` | `ChromiumLaunchConventionTests` | C# direkter und Receiver-Alias-Start, mehrzeilig, target-typed Optionen, persistent; Skript-Aliase für Python/JS/TS, PowerShell-Launch und dynamischer Zugriff werden erkannt. |
| `Guard_RejectsNewFilesAndAllowsOnlyCentralLauncher` | `ChromiumLaunchConventionTests` | Temporärer Quellbaum mit neuem Unterverzeichnis und Skriptdatei; Guard findet beide, Ausnahme gilt nur exakt für Launcher. Installation ist kein Browserstart. |
| `ProtectedLaunch_OnWindows_DoesNotCreateProfileJumpLists` | `ChromiumJumpListWindowsTests` | Reale wirksame Kommandozeile, temporäres Profil, erfolgreicher Seitenaufruf, geordneter Cleanup und belegter Windows-Differenznachweis. |

Scanner-Gegenbeispiele müssen sowohl erwartete Treffer als auch saubere Beispiele enthalten; keine Tests, die nur dieselbe Regex erneut formulieren. Bei Abnahme Guard zeitweise durch Einfügen eines direkten aliasbasierten Starts und Optionsschutz durch Entfernen des Arguments brechen; jeweils konkretes Scheitern nachweisen, dann Änderungen zurücknehmen.

### Betroffene bestehende Tests

Alle 19 Klassen/Basen der Querschnittsliste ändern ausschließlich den Setup-Launch. Abgeleitete Playlist-/MediaBox-Tests sind indirekt betroffen; ihre fachlichen Assertions unverändert lassen. Bestehende Konventionstests bleiben gültig; neue Windows-Klasse korrekt in OS-Lane einordnen.

### E2E-Tests (primärer Funktionsnachweis)

| Priorität | Szenario | Testklasse | Akzeptanzkriterium | Warum echter Lauf nötig |
|---|---|---|---|---|
| Pflicht | Geschützter temporärer Browser startet, lädt Seite und endet regulär | `ChromiumJumpListWindowsTests` | Pflichtargument tatsächlich wirksam und keine profilspezifischen neuen Sprunglisten | Quelltext-/Optionstests beweisen weder tatsächliche Prozessargumente noch Verhalten der Windows-Shell. |
| Pflicht | Bestehende fachliche Browserabläufe | Klassen der Querschnittsliste einschließlich abgeleiteter Tests | Alle 19 Migrationen erhalten Verhalten und Cleanup | Launcher wird in realer Testinitialisierung verwendet. |

Keine neue Benutzerinteraktion, Dialoge oder Layouts; deshalb keine neuen fachlichen UI-E2E-Szenarien oder geometrischen Assertions. Der reale Windows-Systemablauf oben ist der primäre Wirkungsnachweis für diesen Infrastrukturfehler.

## Akzeptanzszenarien

| # | Szenario | Auslöser | Ausgangszustand | Schritte | Sichtbare Wirkung | Nachweis |
|---|---|---|---|---|---|---|
| 1 | Happy Path | Geschützter Windows-Testlauf | Browser installiert, neues Profil noch nicht vorhanden, Sprunglistenmanifest aufgenommen | Launcher → neues Profil → wirksame Argumente aufnehmen → Seite laden → schließen → Nachbeobachtung | Erfolgreicher Lauf ohne neue zuordenbare Sprungliste, regulärer Cleanup | Windows-Test und Manifest-/Kommandozeilenprotokoll |
| 2 | Neuer direkter Start | Guard im normalen Testlauf | Zusätzliche Quelldatei/Skript mit aliasbasiertem Start | Repository-Scan ohne Browserstart | Fehler mit Datei/Zeile; nach Launcherumstellung erfolgreich | Guard-Gegenbeispiele und Mutationsnachweis |
| 3 | Pflichtargument entfernt | Options-Test | Launcher vorhanden, Argument fehlt | Optionen erzeugen und prüfen | Klarer Fehler vor realem Browserlauf | Options-Mutation |
| 4 | Fehlender Browser oder unlesbare Nachweisdaten | Windows-Test | Browser nicht installiert oder Snapshot/Prozesszugriff fehlt | Voraussetzung prüfen, Fehler melden, eigene Ressourcen entsorgen | Kein scheinbar erfolgreicher Skip; nach Beheben vollständigen Lauf erneut starten | Fehlermeldung/Log |
| 5 | Asynchrone oder fremde Shellaktivität | Nachbeobachtung | Browser regulär beendet, Shellzustand noch nicht stabil | Begrenzte wiederholte Snapshots; bei nicht zuordenbarer Differenz isoliert wiederholen | Eindeutiger Nachweis oder dokumentierter nicht erfüllter Nachweis statt falschem Grün | Zeitgestempelte Snapshots und Zuordnung |

## Offene Punkte

Keine fachlichen Entscheidungslücken. Zugriffsrechte der Testumgebung und konkrete Windows-Nachweistechnik sind während der Umsetzung zu verifizieren; sie berechtigen nicht zum Abschwächen der Akzeptanzkriterien. Dieses Artefakt enthält ausschließlich Planung; keine Builds, Tests oder Browserläufe wurden in dieser Phase ausgeführt.


## Zusatz: zweite Guard-Nachbesserung (20.12.2026)

Koordinatorentscheidung nach unabhängig rot reproduziertem Reviewbefund: C#-Strings und Kommentare nicht mehr ausblenden. Die bisherige Regex konnte verschachtelte Anführungszeichen innerhalb ausführbarer Interpolationsausdrücke nicht korrekt abgrenzen und verschluckte einen echten Start. Ein vollständiger C#-Parser oder eine neue Abhängigkeit ist dafür nicht vorgesehen. Konservative Erkennung aller Sink-Tokens ist ausdrücklich gewünscht; auch reine Diagnose-/Kommentartexte mit solchen Tokens werden beanstandet. Launcheraufrufe und die exakte einzige Launcherdatei behalten ihre bestehende Ausnahme, Installationsbefehle bleiben erlaubt. Beispiele verwenden konstante Stringteile; keine pauschale Testdatei-Ausnahme. Startabdeckung und alle 19 Migrationen bleiben erhalten.
