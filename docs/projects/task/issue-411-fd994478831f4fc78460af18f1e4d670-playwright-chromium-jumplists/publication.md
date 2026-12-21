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
| CI-Formatierung | Codex Format-Korrektur | `task/issue-411-fd994478831f4fc78460af18f1e4d670-playwright-chromium-jumplists-schritt-1-ci-format` | aktiv |
| Unabhängige Format-Nachprüfung | frischer Codex-Prüfer | eigener Prüfworktree | vorgesehen |

Keine Formatregeln, Warnungen oder Tests unterdrücken. Nur die gemeldete Formatierung korrigieren; Codeverhalten und Testaussagen bleiben erhalten. Nach Nachprüfung Push, vollständige neue Actions und Admin-Merge; anschließend Pre-Release prüfen. Promotion nach main nicht beauftragt.
