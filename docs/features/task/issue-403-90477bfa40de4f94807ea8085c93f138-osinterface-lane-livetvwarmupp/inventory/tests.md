# Tests und Test-Ausgangszustand

## Test-Ausgangszustand vor der Umsetzung

- Zeitpunkt: 2026-12-27 ab 07:32:54 +01:00 (Europe/Berlin), siehe [Umgebung](test-results/baseline-environment.txt).
- Arbeitsverzeichnis aller Läufe: `C:/Users/Martin/AppData/Local/Temp/issue403-plan`.
- Worktree: detached bei `4311f53e47b1295d501616bf283b5eb7bb98734b`; Zielbranch `task/issue-403-90477bfa40de4f94807ea8085c93f138-osinterface-lane-livetvwarmupp`.
- Uncommittete Änderungen vor Lauf: ausschließlich untracked Planungsdokumente unter `docs/features/task/issue-403-…/` (`requirement.md`, `todo.md`, begonnene Bestandsaufnahme-Logs) und `docs/projects/task/issue-403-…/handover.md`; keine Änderungen an Produktcode/Tests/Konfiguration. Die Statusausgabe ist im Umgebungsnachweis erhalten. Es existierte keine Testausgabe aus früheren Implementierungen in diesem Worktree.
- Umgebung: Windows 10.0.26300, win-x64; .NET SDK 11.0.101/MSBuild 18.12.4, Host/Runtime 11.0.1; Projekt `net11.0`, Playwright-Paket 1.65.2, xunit.v3.mtp-off 4.0.4. Browserverfügbarkeit wurde wegen Restoreabbruch nicht erreicht/geprüft.
- Ermittelte Testsuiten: `VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` und `tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj` (Repositorysuche nach Testprojekten). Hauptsuite-Befehl laut `AGENTS.md`; Lane-Aufteilung und lokale Befehle in `docs/help/stabilitaet/os-interface-tests.md`, `.github/workflows/pr-staging-ci.yml:143,218` und `staging-ci.yml:123,196`. Regulär `Category!=E2E&Category!=OsInterface`, OS-Lane `Category=OsInterface`; die versuchte ungefilterte Hauptsuite umfasst beides. Markdown-Suite ist ein eigenständiges Tool-Testprojekt.

### Testläufe

`{feature}` bezeichnet `docs/features/task/issue-403-90477bfa40de4f94807ea8085c93f138-osinterface-lane-livetvwarmupp`. Keine Filter; Konfiguration jeweils Standard Debug. PowerShell leitete stdout/stderr in die angegebenen Logs um und ergänzte den tatsächlichen Exit-Code.

| Lauf | Exakter dotnet-Befehl (Platzhalter wie oben definiert) | Arbeitsverzeichnis | Exit-Code | Erfolgreich | Fehlgeschlagen | Übersprungen | Nachweis |
|---|---|---|---|---|---|---|---|
| B1 | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --logger 'trx;LogFileName=baseline.trx' --results-directory '{feature}/inventory/test-results'` | oben | 1 | unbekannt | unbekannt | unbekannt | [baseline.log](test-results/baseline.log) |
| B2 | `dotnet test tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj --logger 'trx;LogFileName=markdown-baseline.trx' --results-directory '{feature}/inventory/test-results'` | oben | 1 | unbekannt | unbekannt | unbekannt | [markdown-baseline.log](test-results/markdown-baseline.log) |

### Nachgewiesene bestehende Testfehler

Keine nachgewiesen. Beide Befehle scheiterten **vor Testausführung** im Restore. Es existiert deshalb weder eine Test-ID mit Assertion-Fehler noch eine TRX-Datei. Der Issue-Bericht über `Collection was modified` ist keine eigene Baseline-Reproduktion. Kein nicht ausgeführter Test gilt als Erfolg oder nachgewiesener bestehender Fehler.

### Testlücken und Ausführungsprobleme

Beide Suiten vollständig nicht ausgeführt: `NuGet.targets(784,5): error: Fehler beim Lesen von NuGet.Config aufgrund eines nicht autorisierten Zugriffs`, Pfad `C:/Users/Martin/AppData/Roaming/NuGet/NuGet.Config`, innerer Fehler `Access to the path … is denied`. Dies ist ein Setup-/Berechtigungsfehler; keine Testfehlschläge und keine Skips ableitbar. Es wurden weder Benutzerkonfiguration noch Tests/Filter repariert oder abgeschwächt. Debug-/Release-Build, Browser-Wiederholungen, Runtime-Discovery und volle Suite bleiben für die spätere Verifikation offen. Ein unvollständiger Ausgangslauf erlaubt keine spätere pauschale Einstufung „preexisting“.

## Bestehende Tests und Helfer

Vollständige Namen, Quellzeilen und Traits aller nicht-Flaky-OS-Methoden: [Audit](querschnitt.md). Fachliche Netzwerk-, Bild- und Diagnose-Assertions: [Logik](logic.md).

| Klasse / Quelle | Bestehende Absicherung |
|---|---|
| `Infrastructure/Testing/FlakyConventionTests.cs:16`, `FlakyMarkedTests_AlwaysCarryOsInterface` | Reflection über Assembly-Typen und declared Methoden; Traits von vererbbaren Klassen-/Methodenattributen kombiniert über `ITraitAttribute.GetTraits`. Prüft Flaky ⇒ OsInterface. |
| dieselbe Datei:28, `E2eMarkedTests_AlwaysCarryOsInterface` | Prüft E2E ⇒ OsInterface; beide Meta-Tests selbst untraited/regulär. Keine Tests für Listen-Thread-Sicherheit/Fenster/Handlerlebenszeit. |
| `Infrastructure/Testing/OsInterfaceAttribute.cs`, `FlakyAttribute.cs`, `OsInterfaceFactAttribute.cs`, `OsInterfaceTheoryAttribute.cs`, `TestCategories.cs` | Zentrale Traits `E2E`, `OsInterface`, `Flaky`; Klassen-/Methoden-OsInterface und methodische Fact/Theory-Varianten. Nur eine aktive Flaky-Markierung gefunden (Off-Air-Methode). |
| `ChromiumLaunchConventionTests.cs`, `ChromiumTestLauncherTests.cs` | Browserfreie Quell-/Optionskonvention für zentrale Starts, unabhängig von Response-Erfassung. |
| `Helpers/PlaylistsE2ETestBase.cs`, `TVSenderAdminE2ETestBase.cs`, `MediaBoxContextMenuE2ETestBase.cs`, `DeviceClientTestBase.cs` | Gemeinsames Setup/Cleanup, Seed-/UI-Helfer; keine versteckten Playwright-Event-Listen. |
| `scripts/Retry-FlakyTests.ps1` | Schnittmenge failed Primärtests und effektiv Flaky, genau ein gefilterter Retry; Primär-TRX bleibt erhalten. |
| `scripts/Analyze-FlakyTestResults.ps1` und `docs/help/stabilitaet/os-interface-tests.md` | Primär-/Retry-Statistik und 10 aufeinanderfolgende enthaltene erfolgreiche Primärläufe als Re-Entry. Kein Ersatz durch recovered Retry. |

Eine dedizierte Regression für atomare Response-Paarung, Mutation während Assertion, spätere 404 innerhalb des Beobachtungsfensters oder Handler-Abmeldung im Fehlerfall ist im aktuellen Bestand nicht vorhanden. Keine Aussage über allgemeine Browsersuite-Stabilität aus rein statischer Analyse.
