# Bestandsaufnahme: Test-Ausgangszustand

## Ausgangszustand vor der Umsetzung

- **Zeitpunkt des Laufs:** 2026-11-29, ~17:33–17:34 UTC+1 (16:33 UTC), Windows
- **Branch und Commit-ID:** `task/issue-388-2771dfb22b21495d9d5b659e01e65b2c-feat-ci-gaterelease-gate-fuer`, `1a6c3050e6848777021906beaa7620b385b8c8fb` (`fix: Abruf der Quelleninhalte unter Reverse-Proxy-Unterpfad reparieren (#390)`)
- **Uncommittete Änderungen im getesteten Stand:** zum Zeitpunkt des Testlaufs nur die
  untracked Feature-Arbeitsdateien unter `docs/features/task/issue-388-…/` (requirement.md,
  todo.md, inventory/*) — keine Änderungen an Produktivcode oder Tests.
- **Testumgebung / Runtime:** Windows, PowerShell-/Git-Bash-Shell; .NET SDK 10.0.404
  (zusätzlich 11.0.100 installiert), Projekt-Target `net10.0`; kein `global.json`.
- **Ermittelte Testsuiten und Quellen der Testbefehle:**
  - `VideoWebPlayer.Tests` (xunit.v3, `net10.0`) — die einzige .NET-Testsuite.
    Befehle aus CI (`build-and-test`-Jobs beider Workflows) und `docs/INDEX.md`:
    `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj`.
    Lane-Trennung über Traits: `Category=OsInterface` (inkl. aller `Category=E2E`)
    läuft in CI in der best-effort-Lane `os-interface tests` mit Playwright-Chromium.
  - `tools/MarkdownLinkCheck.Tests` — Testsuite des Doku-Linkcheckers (aus `docs/INDEX.md`).
  - Der einzige Test-Build: `dotnet build VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj -c Release -p:NoWarn=NU1903` (aus CI übernommen).

### Testläufe

| Lauf | Befehl inkl. Filter | Arbeitsverzeichnis | Exit-Code | Erfolgreich | Fehlgeschlagen | Übersprungen | Nachweis |
|------|--------------------|--------------------|-----------|-------------|----------------|--------------|----------|
| Build | `dotnet build VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj -c Release -p:NoWarn=NU1903` | Repo-Root | 0 | — (139 Warnungen, 0 Fehler) | — | — | Konsolenausgabe (nur Warnungsliste) |
| 1 | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --filter "Category!=E2E&Category!=OsInterface" --logger "trx;LogFileName=test-results-inventory.trx" --logger "console;verbosity=normal"` | Repo-Root | 0 | 2571 | 0 | 0* | [TRX](test-results/test-results-deterministic-lane.trx) |

\* Der Filter schließt E2E-/OsInterface-Tests von vornherein aus; „übersprungen" im
xUnit-/TRX-Sinne = 0. TRX-Summary: `total="2571" executed="2571" passed="2571" failed="0"`.
Laufzeit ~58 s.

### Nachgewiesene bestehende Testfehler

Keine. Alle 2571 ausgeführten Tests der deterministischen Lane bestanden.
Über nicht ausgeführte Tests wird keine Aussage getroffen (siehe Testlücken).

### Testlücken und Ausführungsprobleme

- **`Category=OsInterface`/`Category=E2E` nicht ausgeführt** (lokaler Lauf): diese
  Lane benötigt Playwright-Chromium-Browser (`playwright.ps1 install --with-deps`),
  echte Prozesse/Ports/SQLite-Dateibanken. In der CI ist sie best-effort
  (`continue-on-error`) und für die Anforderung bewusst irrelevant — lokal nicht
  eingerichtet/ausgeführt, Umfang unbekannt.
- **`tools/MarkdownLinkCheck.Tests` nicht ausgeführt**: separate Tool-Testsuite,
  für die Anforderung nicht erforderlich, wurde nicht gestartet.
- Keine Build-, Setup- oder Infrastrukturfehler aufgetreten (Build Exit 0,
  139 bekannte Warnungen — die in `static-checks` dokumentierten, pre-existing
  Kategorien CS860x/CS0436/CS0414/BL0008/NU1903).
- Die 139 Build-Warnungen entsprechen den im `static-checks`-Job kommentierten
  Ausschlusskategorien (NU1903 wurde hier via `-p:NoWarn` unterdrückt, den Rest
  deckt die `WarningsNotAsErrors`-Liste der CI ab).

## Bezug zur Anforderung

Die Anforderung ist eine reine CI-/Dokumentationsänderung (`requirement.md`,
Scope-Ausschluss: „keine Anwendungs-Code-Änderungen, keine EF-Migrationen, keine
Erweiterung der Test-Suite"). Es gibt keine Testklassen oder -hilfsmethoden, die
Workflow-Verhalten abbilden — im Repo existieren **keine Tests für Workflow-YAML**
(`grep` nach `ci-gate`/`release-gate`/Workflow-Namen in `VideoWebPlayer.Tests/`
ohne Treffer; Verifikation erfolgt laut Issue über beobachtetes Check-Verhalten
auf dem implementierenden PR).

Damit dient der dokumentierte Lauf ausschließlich als Nachweis, dass die
deterministische Testsuite vor der Umsetzung grün ist — als Referenz, falls
spätere Schritte unerwartet Code oder Tests anfassen müssten.

## Testklassen

Für den Anforderungsbereich (Workflows/Branch Protection/Dokumentation) existieren
keine Testklassen. Zur Vollständigkeit: die Suite `VideoWebPlayer.Tests` enthält
u. a. Konventionstests (z. B. `FlakyConventionTests`, die `E2E ⊆ OsInterface`
erzwingen — erwähnt in den Workflow-Kommentaren), aber nichts, das GitHub-Actions-
YAML validiert.

## Hilfsmethoden

Keine für den Anforderungsbereich relevanten Test-Hilfsmethoden vorhanden.
