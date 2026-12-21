# Repository-Regeln (AGENTS.md), soweit für den NuGet-Zyklus relevant

Quelle: `AGENTS.md` im Projektwurzelverzeichnis. Reine Faktenwiedergabe.

## Definition of Done je Schritt (Abschnitt 7)

- `dotnet build VideoPlayer.sln` in Debug **und** Release fehlerfrei. Release verhält sich anders als Debug und wird in der CI gebaut; Präzedenz: NuGet `SixLabors.ImageSharp` 4.x brach dort den Release-Build.
- Volle Testsuite `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` grün. Einzelne Playwright-Tests flackern gelegentlich unter Last; ein einmaliger Ausfall wird einzeln (mehrfach) wiederholt und im Bericht ehrlich genannt. **Kein Test wird deshalb deaktiviert oder abgeschwächt.**
- Neue Tabellen/Spalten müssen in `VideoWebPlayerBackupData` (`OptionalRestoreTables`/`OptionalRestoreColumns`) samt Regressionstest (Alt-Backup ohne sie wiederherstellen) und EF-Migration stehen.
- Tests zu Unique-Indizes, Fremdschlüsseln und Löschverhalten laufen gegen echtes SQLite, nicht gegen EF InMemory.
- Berechtigungen serverseitig erzwingen.
- Hilfe-Doku `docs/help/`, `README.md`, Release Notes bei Bedarf aktualisieren.
- **Keine neuen NuGet-Hauptversionen ohne Prüfung von Lizenz, Release-Build und CI-Skripten.**
- Änderungen außerhalb des Auftrags in eigenen Commits, im Handover/Bericht genannt.

## Mehragenten-Regeln (Abschnitte 1–6)

- Zustand steht im Repository (`steps.md`, `handover.md`, `acceptance-*.md`, Git-Historie).
- Ein Bearbeiter je Schritt, Eintrag in `handover.md` vor Beginn.
- Eigenes Arbeitsverzeichnis je Agent; Schritt-Branches `{projekt-branch}-schritt-{n}-{slug}`.
- EF-Migrationen kollidieren im Model-Snapshot: Schritte mit Migration nacheinander mergen; spätere Migrationen nach Rebase neu erzeugen statt Snapshot-Konflikte von Hand zu lösen.
- Wer implementiert, prüft nicht selbst; Prüfer baut Gegenbeispiele selbst nach (abgesicherte Stelle kaputtmachen, Test muss fehlschlagen).
- Abnahmeberichte `acceptance-schritt-{n}.md`, ältere Runden archiviert (`.{k}.md`), max. 3 Nachbesserungsrunden, dann `blocked.md`.
- Übergabe bei Pause: Arbeitsstand committen (Präfix `step:`), `handover.md` aktualisieren, Status „pausiert“.
- Commit-Autor nennt den Agenten über `GIT_AUTHOR_NAME`/`GIT_COMMITTER_NAME` (z. B. `Devin (Softwareschmiede Bot)`), `Co-Authored-By`-Zeile zusätzlich; Commit-Nachrichten deutsch.

## Globale Regeln (Benutzerebene, für diesen Zyklus relevant)

- Keine `nul`-Umleitungen in Bash/PowerShell (nur `/dev/null` bzw. `$null`).
- PR-Checks mit `--watch --fail-fast` überwachen; bei `fail` sofort in Diagnose (`gh run view --job <id> --log-failed`).
- Commit-Messages: Closing-Keywords (`Closes #N`/`Fixes #N`) für GitHub-Issues — im Staging-Workflow schließt das Issue erst bei Promotion nach main.

## Workflow-Struktur

Staging-Workflow: Feature-Branch → `staging` → `main` (Promotion). Geplante CI-Workflows laufen nur vom Default-Branch `main`.
