# Übergabe – Chromium-Sprunglisten (Issue 411)

## Bearbeiter

| Schritt | Bearbeiter | Branch | Status | Seit |
|---------|------------|--------|--------|------|
| Koordination | Codex | `task/issue-411-fd994478831f4fc78460af18f1e4d670-playwright-chromium-jumplists` | fertig | 2026-12-20 |
| 1: Umsetzung und Nachbesserungen | Codex Implementierung / Implementierung 2 | Schritt-Branches `-schritt-1-launcher` und `-schritt-1-launcher-korrektur` | fertig | 2026-12-20 |
| Unabhängige Prüfung | Codex Prüfagenten (getrennte Worktrees, frischer Kontext) | Code-Endstand `12111dec` | fertig | 2026-12-20 |

## CI-Nachprüfung vom 2026-12-21

- Status: fertig; Bearbeiter Codex CI-Korrektur und frischer unabhängiger Prüfer.
- Frischer Build mit der CI-Warnungsregel reproduziert 9 xUnit1051- und 2 xUnit2031-Fehler im neuen Windows-Test. Gezielte Korrektur der CancellationToken-Übergabe; keine Unterdrückung von Warnungen.
- CI-Korrektur umgesetzt: CancellationTokens und äquivalente Assert.Single-Prädikat-Overloads. Cleanup verwendet begründet ungekündigten Token. Strenger Debug-Rebuild und Release je 127 Warnungen/0 Fehler; browserfreie Schutztests 25/25 grün. Repro vor Fix: 11 Fehler. Bericht/Logs unter docs/features/task/issue-411-fd994478831f4fc78460af18f1e4d670-playwright-chromium-jumplists/ci-fix.md. Unabhängig nachgeprüft und ohne Konflikt integriert. Keine auftragsfremden Änderungen.
- Historische Browser-/Vollsuiteabnahme bleibt dokumentiert. Ergänzende unabhängige Abnahme: [acceptance-schritt-1-ci.md](acceptance-schritt-1-ci.md), **Erfüllt**. Frischer strenger Debug-Rebuild und Release jeweils 127 Bestandswarnungen/0 Fehler; 26/26 Fälle einschließlich echtem headed Windows-Lauf grün. Letzter Lauf: 204 Sprunglistendateien vor und nachher exakt unverändert, eigenes Profil entfernt.

## Ergebnis

- Alle 19 vorhandenen Chromium-Starts verwenden `ChromiumTestLauncher`; dieser setzt immer `--disable-custom-jumplist`.
- Browserfreier repositoryweiter Guard umfasst neue Quellen, Fixtures, Skripte und Playwright-CLI-Starts. Absichtlich konservative Erkennung einschließlich String-/Kommentartokens; keine Testdateiausnahme.
- Eigene Optionsobjekte pro Aufruf, Headless-Standard erhalten. Browser-/Kontext-/Serverlebenszyklen unverändert.
- Runtime-Belege unter dem ignorierten `TestResults/chromium-jumplists/`; keine Profil- oder Sprunglistendateien anderer Anwendungen bereinigt.
- Abnahme: [acceptance-schritt-1.md](acceptance-schritt-1.md), **Erfüllt**. Keine offenen fachlichen Abweichungen.

## Prüfungen und Einschränkungen

- Unabhängig Debug/Release jeweils 0 Fehler; 138 Warnungen. Finale Schutztests 25/25 grün; Guard-/Optionsmutationen nachweislich rot und zurückgenommen.
- Unabhängige Vollsuite: 3100 gesamt, 3096 bestanden, 2 Ausfälle, 2 bestehende Skips. Der Playlist-Timeout und der durch andere Edge-Profile veränderte Windows-Shellzustand wurden jeweils dreimal unverändert isoliert erfolgreich wiederholt. Der Gesamtlauf war ausdrücklich nicht durchgehend grün.
- Drei finale echte headed Windows-Läufe: Pflichtargument in tatsächlicher PID/CIM-Kommandozeile, Seite geladen, eigenes temporäres Profil entfernt, jeweils drei exakt unveränderte Nachmanifeste. Keine neue profilspezifische Sprunglistendatei.
- Vorheriger Implementiererlauf: einmaliger BackupUpload-Timeout, danach dreimal isoliert grün. Keine Assertions abgeschwächt oder Tests deaktiviert.
- Kein UI-Feature, daher keine neue Screenshot-/Layoutabnahme. Keine Paket-, Schema- oder Produktfunktionsänderung.
- Tests benötigen unter Windows lesbare NuGet-/Browser-/AppData-Pfade. Shellnachweis in ruhigem Zeitfenster ausführen; fremde Browseraktivität wird streng als uneindeutige Differenz gemeldet.

## Historie und Dokumentation

- Ausgangscommit `cd5ffaab`; geprüfter Code nach CI-Korrektur `12111dec`; beide Integrationen ohne Konflikte.
- Vollständige unabhängige Testprotokolle/Manifeste: Sicherungscommit `8b771236`; Umsetzungsbelege bleiben ebenfalls in der Git-Historie erhalten.
- Abschlussindex: `docs/projects/archiv/chromium-jumplists-411.md` (mit Erhaltungscommit nach abschließender Sicherung).
- Technische Konvention und lokale Befehle: `docs/help/stabilitaet/os-interface-tests.md`; README und changes.log ergänzt. Interne Teständerung benötigt keinen Eintrag in den Endanwender-Release-Notes.

## Änderungen außerhalb des Auftrags

Keine auftragsfremden Produktcodeänderungen. Ein defekter Link im eigenen Planungsartefakt wurde für den Commit-Hook in einen Klartextverweis korrigiert. Das fremd zugeordnete unversionierte Baselinelog wurde nach automatischer Ablehnung nicht übernommen. Die akzeptierten technischen Nachbesserungen und Runtime-Ablagekorrektur sind getrennt committed.

## Veröffentlichung ab 2026-12-21

- Bearbeiter: Codex; Status: aktiv. Nutzerauftrag: PR gegen `staging`, Konflikte beheben, sämtliche Actions prüfen, bei Erfolg Admin-Merge und Pre-Release abwarten; Ursachen von Fehlern korrigieren.
- Closing-Tag im PR: `Closes #411`. Kein Merge des anschließenden Promotion-PR nach `main` beauftragt.
- Startstand: `origin/staging` = `cd5ffaab`, Featurebranch ohne Rückstand und konfliktfrei. Vorhandener anderer PR #416 gehört nicht zu diesem Auftrag und wird nicht geändert.
- Quelle für den Ablauf: `docs/STAGING_WORKFLOW.md`. Die frühere Implementierungs- und Abnahmehistorie bleibt unverändert erhalten.
- PR und Workflow-Läufe sind über GitHub anhand dieses Featurebranches eindeutig auffindbar. Veröffentlichung erst nach erfolgreicher Prüfung als abgeschlossen melden.
