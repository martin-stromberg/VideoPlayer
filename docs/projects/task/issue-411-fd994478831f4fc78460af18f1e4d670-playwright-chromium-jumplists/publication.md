# Veröffentlichung von Issue 411

- Nutzerauftrag vom 2026-12-21: PR gegen staging, Konflikte beheben, Actions vollständig prüfen, bei Erfolg Admin-Merge und Pre-Release abwarten; Ursachen von Fehlern beheben.
- PR: https://github.com/martin-stromberg/VideoPlayer/pull/417; Closing-Tag `Closes #411` vorhanden.
- Erstlauf: PR CI for Staging, Run `50726576547`, Head `b9cda1b9`. Static checks scheitert im Format check; keine Build-/Testursache behauptet.
- Konkreter Befund: drei WHITESPACE-Diagnosen in `ChromiumJumpListWindowsTests.cs:39` (Spalten 41/64/95); die vier Eigenschaften des ProcessStartInfo-Initialisierers müssen auf getrennte Zeilen.
- Lokaler Pre-Push-Lauf vor PR-Erstellung: 2798 erfolgreich, 1 erwarteter Windows-/Unix-Skip, 0 Fehler, gesamt 2799; Coverage ausgeführt.

## Bearbeitung

| Schritt | Bearbeiter | Branch | Status |
|---------|------------|--------|--------|
| Veröffentlichung koordinieren | Codex | Aufgabenbranch | aktiv |
| CI-Formatierung | Codex Format-Korrektur | `task/issue-411-fd994478831f4fc78460af18f1e4d670-playwright-chromium-jumplists-schritt-1-ci-format` | fertig |
| Unabhängige Format-Nachprüfung | frischer Codex-Prüfer | eigener Prüfworktree | fertig |

Keine Formatregeln, Warnungen oder Tests unterdrücken. Nur die gemeldete Formatierung korrigieren; Codeverhalten und Testaussagen bleiben erhalten. Nach Nachprüfung Push, vollständige neue Actions und Admin-Merge; anschließend Pre-Release prüfen. Promotion nach main nicht beauftragt.

## Formatkorrektur: Übergabe zur unabhängigen Nachprüfung

- Codex Format-Korrektur, 2026-12-21; eigener Worktree `ci411-pr-format`, Basis `e7aeef45`. Aktiv-Zuordnung bereits in diesem Basiscommit dokumentiert; jetzt pausiert zur frischen Nachprüfung.
- Ausschließlich den Initialisierer in `VideoWebPlayer.Tests/ChromiumJumpListWindowsTests.cs` von einer Zeile auf vier Property-Zeilen aufgeteilt (Diff: 1 entfernte, 4 hinzugefügte Zeilen). Keine Tokens, Strings, Assertionen, Optionen oder Regeln geändert; keine auftragsfremden Änderungen.
- `dotnet restore VideoPlayer.sln`: Exit 0, frische Assets im eigenen Worktree.
- `dotnet format VideoPlayer.sln --no-restore --severity error --include VideoWebPlayer.Tests/ChromiumJumpListWindowsTests.cs`: Exit 0.
- `dotnet format VideoPlayer.sln --verify-no-changes --no-restore --severity error`: Exit 0, gesamte Solution ohne Formatdiagnosen.
- Whitespace-normalisierter Vergleich von `git show HEAD:VideoWebPlayer.Tests/ChromiumJumpListWindowsTests.cs` und Arbeitsdatei (`-replace '\s',''`, case-sensitiv): identisch, Exit 0. `git diff -w --exit-code -- '*.cs'` bleibt wegen der Zeilenaufteilung ungleich leer; Git ignoriert damit keine Zeilengrenzen. Der konkrete Minimaldiff muss daher zusätzlich gelesen werden.
- Keine Unit-/Browsertests für diese reine Formatkorrektur ausgeführt. Offene Schritte: unabhängige Lesenachprüfung, Integration durch Koordination, Pre-Push-Hook und vollständige GitHub Actions. Keine eigene Abnahme, kein Push/Merge/PR durch den Implementierer.
Unabhängige Nachprüfung durch frischen Prüfer erfüllt: eigener Restore und vollständiger Solution-Formatcheck Exit 0; nur Trenn-Leerraum der vier Properties geändert. Bericht: acceptance-pr-format.md. Die Regeln, Optionen und Testaussagen sind unverändert. Nächster Schritt: erneuter Push und neue Actions für PR #417.
