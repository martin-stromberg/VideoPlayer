# Abnahmeprüfung – Entwicklungsschritt 6

## Ergebnis

**Status:** Anforderung vollständig erfüllt

## Abweichungen

Keine.

## Hinweise

Unabhängige projektseitige Abnahme nach `AGENTS.md` §4 durch frischen Lauf ohne Implementierungskontext
(Prüfer: Devin, 2026-12-18). Keine Korrekturen am Code, keine Commits, kein Branchwechsel; als einzige
Datei wurde dieser Bericht geschrieben.

### Diff-Prüfung

`git diff <basis>...HEAD` umfasst exakt die fünf erwarteten Dateien (`BackupUploadE2ETests.cs` +38/-0,
`changes.log`, `docs/RELEASE_NOTES.md`, `docs/TECH_Auto_Update.md`, `handover.md`). Keine unerwarteten
oder fehlenden Änderungen, keine csproj-/Produktivcodeänderung, kein Test deaktiviert oder abgeschwächt —
der Test-Diff ist rein additiv. Die Lifecycle-Artefakte wurden über `git show ed5136c:<pfad>` eingesehen;
`ed5136c` selbst ist nur ein Statuscommit, die Inhalte liegen in den vorausgehenden Commits des Branches
und sind im Tree von `ed5136c` vollständig vorhanden.

### Eigene Ausführung (nicht übernommen)

- `dotnet build VideoPlayer.sln -c Debug`: **Exit 0, 0 Fehler** (127 Warnungen, unverändert bekannter
  Bestand), eigenes Log `artifacts/acceptance-schritt6/build-debug.log`.
- Volle ungefilterte Debug-Testsuite `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj`:
  **Exit 0, 3069 bestanden, 2 übersprungen, 0 fehlgeschlagen, 3071 gesamt, Dauer 7 min 29 s**,
  eigenes TRX `artifacts/acceptance-schritt6/testresults/full-debug-acceptance.trx`
  (`<Counters total="3071" executed="3069" passed="3069" failed="0" .../>`). Kein einziger Ausfall,
  daher keine Wiederholungen nötig.
- Release-Lane nicht erneut selbst gelaufen (je ~7 min); stattdessen die behaupteten TRX-Dateien
  forensisch ausgewertet: `artifacts/schritt6/test-results/full-release/full-release.trx` und
  `full-debug-rerun2/full-debug-rerun2.trx` enthalten beide maschinell geprüft
  `total=3071 executed=3069 passed=3069 failed=0` — konsistent mit meinem eigenen Debug-Ergebnis
  und der behaupteten Zählung. Der verworfene Parallel-Lauf ist in `test-results.md` ehrlich
  dokumentiert und zählt nachweislich nicht als Nachweis.

### Mutationsprobe (Gegenbeispiel selbst gebaut)

Probe am neuen E2E-Test `BackupRestoreConfirmation_ValidBackup_RestoresBackup`: die Zeile
`await confirmationCheckbox.ClickAsync();` wurde probehalber entfernt, sodass `ToBeEnabledAsync()`
ohne echte Bestätigung geprüft würde. Ergebnis des gefilterten Laufs: **Exit 1, Test schlägt fehl** —
Playwright meldet 14× `locator resolved to <button disabled class="btn btn-danger">Restore starten</button>`,
`unexpected value "disabled"` (Log: `artifacts/acceptance-schritt6/mutation-test.log`). Damit ist belegt:
Die Checkbox-Sperre existiert real in der UI, und der Test ist sensitiv — kein falscher Erfolg durch
tautologische Assertions. Datei anschließend byteidentisch zurückgesetzt: SHA-256 vorher/nachher identisch
`a88edd722e0714e194f877896059320d20e34ded55e5bec94216ceabe7163b4e` (Vergleich in
`artifacts/acceptance-schritt6/backuptest-hash-before.txt`), `git status` ohne tracked Änderungen.
Der unmutierte Test ist zudem in meiner eigenen Vollsuite grün gelaufen.

### Forensische Bewertung der Implementierungsartefakte

1. **Pakete (win-x64/linux-x64):** `verification/package-verification.txt` (im Lifecycle-Commit
   eingesehen) weist je Paket Größe/SHA-256 mit `match=True` gegen `update.json` nach, ZIP-Test OK,
   503/501 Einträge. Native Dateien plattformgerecht: Windows `e_sqlite3.dll`, `libSkiaSharp.dll`;
   Linux `libe_sqlite3.so`, `libSkiaSharp.so`. `runtime-verification.txt` belegt self-contained
   `net11.0` mit eingebetteter Laufzeit `Microsoft.NETCore.App 11.0.1`/`AspNetCore.App 11.0.1` und
   nativen Hosts (`coreclr.dll`/`libcoreclr.so`). Publish-Logs enden mit erfolgreichem Publish;
   die Befehle entsprechen wörtlich `.github/actions/build-and-package/action.yml`. Bewertung:
   **belegt die Anforderung**, nicht nur Logexistenz. Einschränkung: Die ZIPs selbst wurden
   prozessgemäß bereinigt; die Nachweise sind aber in den Lifecycle-Commit übernommen und intern
   konsistent (Hashes in update.json, package-verification, harness-result und Handover stimmen
   alle überein: win 96.147.173 Bytes / `9e7998fd…`, linux 69.386.488 Bytes / `7e4463fc…`).
2. **Windows-Start:** `windows-pkg-app.log` zeigt Datenbank-Upgrade, `Application started`;
   `flow.out` endet mit `FLOW_OK` (Registrierung 302, Bestätigung, Login, Admin-Backups 200);
   `data-counts.txt` weist 20 Pictures mit 475.847 Bytes Bilddaten und `libSkiaSharp.dll` im
   gestarteten Paket nach — Bilderzeugung/Anmeldung/DB-Anlage belegt.
3. **update.json/Metadaten:** Konsistenz maschinell geprüft (s. o.); zusätzlich verarbeitet die
   reale Assembly `msTools.Updater 1.0.0-rc.1` das Manifest gegen einen lokalen API-Stub:
   `AVAILABLE_VERSION=1.20.0-net11.1`, `PACKAGE_PRESENT=True` — ein Vertragsnachweis, kein
   reiner JSON-Syntaxcheck.
4. **Updatepfad v1.19.0:** `update-repeat/evidence/counts-before-update.txt` und
   `counts-after-update-before-restore.txt` sind in allen zehn fachlichen Zählwerten identisch
   (2 Benutzer, 7 Collections, 40 MediaItems, 3/6 Movie/TVShowEpisode, 20 Pictures, 1 MediaSource,
   3 Movies, 2 TVShows, 8 Genres); `release_metadata_version=1.20.0-net11.1` nach dem Update.
   Die erklärte `BackupOperationHistories`-Differenz im Backup-Inhalt (0 vs. 1) ist transparent
   dokumentiert und fachlich korrekt (Historie ist nicht Teil des Backup-Inhalts).
5. **Restore über echte Browser-UI:** Der Harness (`artifacts/schritt6/restore-harness/Program.cs`)
   ist echtes Playwright/Chromium — Login, Klick auf „Backup wiederherstellen“, Checkbox,
   „Restore starten“, Warten auf Abschluss. Endet `RESTORE_UI_OK`, Exit 0. Screenshot
   `03-restore-success.png` von mir gesichtet: sichtbar „Wiederherstellung: abgeschlossen. Backup
   wurde wiederhergestellt … Datenbestand 55 von 55“, Historieneintrag „Restore — Erfolgreich“,
   Backup-Datei `manual-20261218-072827.bak` konsistent zum Logeintrag
   `Restored 1 entries from manual-20261218-072827.bak` bzw. `…064515.bak` im ersten Durchlauf.
   **Echte UI-Evidenz, kein Selbstbericht.**
6. **Reparaturpfad:** `repair-case/repair-publish.log` zeigt net10.0-Publish des `v1.19.0`-Worktrees
   mit SDK 11.0.101, `PUBLISH_EXIT=0`, `NATIVE_FILES_OK`; `file-hashes.txt` listet `e_sqlite3.dll`/
   `libSkiaSharp.dll` mit Größen/Hashes. Worktree entfernt (`worktree-remove.exit`).
7. **Security/Lizenz/Paketprüfung:** Vulnerability-Scan-Log: für alle sechs Projekte „keine
   anfälligen Pakete“, Exit 0; SecretScan „Secret scan passed.“, Exit 0. Lizenzartefakte:
   153 Zeilen in `package-licenses.psv` (152 Pakete + Header), Tabelle vollständig permissiv
   (MIT/Apache-2.0), `license-check.md` Status „Keine Unstimmigkeiten“ — mit ehrlich dokumentierter
   Metadatenlücke bei `Common.Logging` (keine nuspec-Lizenzexpression, Apache-2.0 aus Projektquelle).
   NuGet/Home#15134: Originalbefehl scheitert nachweislich mit `error: Sequence contains no matching
   element` (Exit 1), der `--include-prerelease`-Workaround läuft mit Exit 0 und liefert echte
   Ergebnisdaten. Die Einordnung als externer Werkzeugfehler steht in den Release Notes und ist
   **nicht** als kaschierter Produktmangel behandelt — die Fehlermeldung ist die dokumentierte
   Signatur des upstream NuGet-Bugs.
8. **CI-Äquivalente:** Exit-Dateien allesamt 0 (`static-checks`, `regular-tests-coverage`,
   `os-interface-tests`, Build Debug/Release); reguläre Lane 2613/2613, OS-Lane 456/456 (+2
   übersprungen), Coverage 94,5 % (Schwelle 70 %). ReportGenerator 5.6.3 nachweislich erzwungen
   unter `Microsoft.NETCore.App 11.0.1` (`--fx-version 11.0.1`, Exit 0) — die Release-Notes-
   Korrektur zur net10.0-Tool-Asset-Rollforward-Thematik ist damit sachlich gedeckt.
9. **Dokumentation:** `docs/RELEASE_NOTES.md` enthält den Abschnitt „Nach der Migration zu
   beobachten“ mit **exakt drei** Aufzählungspunkten in genau den vereinbarten Themen
   (Linux-Paketstart aus dem ersten RC, erstes echtes Auto-Update auf das RC, Remote-CI-Auswertung
   nach dem staging-PR). `docs/TECH_Auto_Update.md` wurde gegen die Workflows verifiziert:
   `.github/workflows/release.yml` nutzt `./.github/actions/build-and-package`, die Action erzeugt
   `update.json` inline (action.yml Z. 145); das früher referenzierte `.github/scripts/` existiert
   nicht mehr — die Dokumentationskorrektur entspricht dem Ist-Stand.

### Einschränkungen dieser Abnahme

- Die Release-Testsuite wurde nicht selbst erneut ausgeführt (je ~7 min); sie ist durch die
  maschinell ausgewerteten TRX-Zähler plus die eigene identische Debug-Suite hinreichend belegt.
- Die großen Paket-ZIPs und entpackten Installationen wurden prozessgemäß bereinigt und konnten
  nicht bitweise re-verifiziert werden; die Hash-/Größen-/Inhaltsnachweise sind jedoch in den
  Lifecycle-Commit übernommen und über drei unabhängige Artefakte hinweg konsistent.
- Die drei RC-/Remote-Beobachtungspunkte sind per Scope-Klärung strukturell nachgelagert und
  wurden nicht als Abnahmekriterium gewertet.
- Dass mehrere Lifecycle-Artefakte wegen Kontingenten direkt vom Implementierer statt von frischen
  Unteragenten erstellt wurden, ist im Handover transparent deklariert; die vorliegende unabhängige
  Prüfung hat die zentralen Behauptungen eigenständig nachvollzogen (eigene Suite, eigene Mutation,
  eigene TRX-/Screenshot-/Log-Forensik), sodass der Status tragbar ist.

### Eigene Kennzahlen

- Debug-Build: Exit 0, 0 Fehler.
- Eigene volle Debug-Suite: 3069/3069 bestanden, 2 übersprungen, 0 fehlgeschlagen, Exit 0, 7 min 29 s.
- Mutationsprobe: Exit 1 mit exakt erwarteter Fehlerart (Button bleibt `disabled`), Restore byteidentisch.
- Fremde Bestände (`docs/features/task/…schritt-1-sdk-festlegen/`, `artifacts/e2e-schritt5/`,
  `artifacts/ci-local/`, `VideoWebPlayer.Tests/TestResults`) wurden nicht angefasst.
- Eigene Prüfartefakte liegen unter `artifacts/acceptance-schritt6/` (klein: Logs, TRX, ein PNG);
  keine großen Temp-Artefakte erzeugt, nichts Fremdes gelöscht.
