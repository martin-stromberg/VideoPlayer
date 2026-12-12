# Bestandsaufnahme: Build-Umgebung auf das .NET-11-SDK festlegen

Die Bestandsaufnahme erfasst Build-, CI- und Dokumentationsstellen der Solution `VideoPlayer.sln`, die die Anforderung auf das .NET-11-SDK (`11.0.x`) festlegen soll. Grundlage ist [requirement.md](requirement.md). Sie beschreibt nur den Ist-Zustand und trifft keine Planungsentscheidungen.

## Zusammenfassung

- Keine `global.json` im Repository. Das SDK wird nicht repositoryweit festgelegt, lokal ist das SDK `11.0.101` die einzige installierte Version.
- Alle Projekte zielen auf `net10.0` (6 Projekte, kein `TargetFrameworks`). Die Anforderung ändert das nicht.
- CI: 9 Setup-Stellen mit `actions/setup-dotnet@v6` und `dotnet-version: '10.0.x'` in 5 Dateien (1 Composite Action, 4 Workflows). Jeder Job installiert damit ein 10er-SDK.
- Hart codierte `net10.0`-Pfade in zwei Playwright-Installationsschritten (`staging-ci.yml:193`, `pr-staging-ci.yml:216`).
- Hooks und Skripte mit `dotnet`-Aufrufen: `pre-commit` (SecretScan, MarkdownLinkCheck), `pre-push` (Coverage-Test und Fehlermeldung „.NET 10 SDK“), `scripts/Retry-FlakyTests.ps1`, `scripts/lib/TestDiscovery.ps1`.
- Dokumentation mit .NET-10-Angabe, die die Anforderung ändern soll: `README.md:56`, `docs/GUIDE_Installation.md:12`, `.githooks/pre-push:56`. Ein Release-Notes-Eintrag zur Umstellung fehlt. Der Badge `README.md:7` und `docs/INSTALL_Server.md` bleiben nach der Anforderung unverändert.
- Keine Datenmodell-, Logik-, Enum- oder Interface-Klassen betroffen. Keine Anwendungslogik wird geändert.
- Die Anforderung nennt die Ausnahmeliste `WarningsNotAsErrors` (Gate 3). Sie ist in `pr-staging-ci.yml:111` und `staging-ci.yml:91` identisch hinterlegt.

### Test-Ausgangszustand

Ausführliche Nachweise: [Tests](inventory/tests.md) und Logs unter [inventory/test-results/](inventory/test-results/).

- Alle vier Testläufe (Suite ohne E2E/OsInterface, E2E, OsInterface, MarkdownLinkCheck-Tests) endeten mit Exit 0: 2578, 297 (+1 übersprungen), 431 (+2 übersprungen) und 6 Tests bestanden, keine fehlgeschlagen. Nachweis: [tests.md](inventory/tests.md).
- Die Testläufe liefen mit `--no-build` gegen Binaries eines früheren Builds, weil alle Build-Schritte in diesem Lauf fehlschlugen.
- Build-Befunde: Debug (wörtlich und CI-äquivalent), Release (im ersten Lauf) und das Testprojekt brechen mit NU1902/NU1903-Fehlern „Warnung als Fehler“ ab. Der Release-Build der Solution war bei der Wiederholung grün. Die Ursache für den Unterschied und für die Fehler im Testprojekt ist nicht ermittelt.
- Gegenüber dem Vorlauf (Projektordner `docs/projects/task/issue-398-…/inventory/`, 20:32) weichen die Ergebnisse ab: dort war der CI-äquivalente Debug-Build fehlerfrei, und die drei dort gemeldeten Testfehlschläge treten in diesem Lauf nicht auf.
- Verbleibende Testlücken: keine Tests für die SDK-Festlegung (es gibt keine `global.json`), keine automatisierte Prüfung der Workflow-YAML-Dateien, Linux-spezifische OsInterface-Tests laufen unter Windows nicht.

## Details

- [Querschnitt: SDK-Auswahl und Build-Konvention](inventory/querschnitt.md): alle `dotnet`-Aufrufe in Workflows, Composite Actions, Hooks und Skripten sowie hart codierte `net10.0`-Pfade.
- [SDK-Pinning und Build-Umgebung](inventory/sdk-pinning.md): Abwesenheit von `global.json`, lokale SDK- und Laufzeitversionen, CI-Pinning je Datei und Zeile, Ausnahmeliste.
- [Projektdateien und Zielframework](inventory/projektdateien.md): `TargetFramework` je Projekt und die Microsoft-Paketreferenzen (unverändert laut Anforderung).
- [Dokumentation](inventory/dokumentation.md): Stellen mit .NET-Versionsangaben, die die Anforderung ändern soll, und solche, die unverändert bleiben.
- [Tests (Ausgangszustand)](inventory/tests.md): Befehle, Exit-Codes, Zählungen, Build-Befunde, Einschränkungen und Nachweise.

Nicht erstellt, da für die Anforderung nicht einschlägig: Datenmodell (keine Anwendungsklassen betroffen), Logik (keine Services betroffen), Enums und Interfaces. Die Anforderung nennt dazu „keine“.

Der Abschnitt Querschnitt wurde aufgenommen, weil die Anforderung die projektweite SDK-Auswahl ändert. Die Liste ist vollständig über `git grep` erhoben.

## Hinweise

- Die Anforderung nennt als Vorbedingung die Belegung der 11.0.x-Version im .NET-Release-Verzeichnis. Dieser Beleg ist nicht Teil der Bestandsaufnahme und wurde nicht erhoben.
- Das Verzeichnis `docs/projects/task/issue-398-…/` enthält einen früheren Projekt-Inventarstand mit eigenen Logs. Er wurde nicht verändert und nicht als Nachweis dieses Ausgangslaufs verwendet. Er dient nur als Vergleich, siehe [tests.md](inventory/tests.md).
- Untracked Dateien, die nicht von dieser Bestandsaufnahme stammen (`.claude/`, `requirement.md`), wurden nicht verändert oder committet. Der Ordner `inventory/` ist neu. Es wurde nichts committet.
- Gebaut und getestet wurde auf Windows 11 mit SDK `11.0.101`. Abweichungen zur CI (Linux-Runner, `dotnet format`-Gate, Sicherheitsscan) sind nicht gelaufen.
