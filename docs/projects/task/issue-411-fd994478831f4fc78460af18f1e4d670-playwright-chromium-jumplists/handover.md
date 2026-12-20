# Übergabe – Chromium-Sprunglisten (Issue 411)

## Bearbeiter

| Schritt | Bearbeiter | Branch | Status | Seit |
|---------|------------|--------|--------|------|
| Koordination | Codex | `task/issue-411-fd994478831f4fc78460af18f1e4d670-playwright-chromium-jumplists` | aktiv | 2026-12-20 |

| Unabhängige Prüfung | Codex Prüfagenten (sequenziell) | `task/issue-411-fd994478831f4fc78460af18f1e4d670-playwright-chromium-jumplists` | aktiv | 2026-12-20 |

| 1: zweite Nachbesserung | Codex Implementierung 2 | `task/issue-411-fd994478831f4fc78460af18f1e4d670-playwright-chromium-jumplists-schritt-1-launcher-korrektur` | aktiv | 2026-12-20 |

## Übergabestand

- Lifecycle-Phasen laufen sequenziell in getrennten Worktrees im Windows-Temp-Verzeichnis (`ci411-*`).
- Ausgangscommit: `cd5ffaab`.
- Anforderung und Akzeptanzkriterien: Nutzerauftrag, danach `docs/features/task/issue-411-fd994478831f4fc78460af18f1e4d670-playwright-chromium-jumplists/requirement.md`.
- Offen: Planung, Umsetzung, unabhängige Prüfung und Windows-Abnahme.
- Keine Änderungen außerhalb des Auftrags.


| Schritt | Bearbeiter | Branch | Status | Seit |
|---------|------------|--------|--------|------|
| 1: Umsetzung | Codex Implementierung | `task/issue-411-fd994478831f4fc78460af18f1e4d670-playwright-chromium-jumplists-schritt-1-launcher` | pausiert | 2026-12-20 |

### Schritt 1: Launcher und Guard

- **Stand vom:** 20.12.2026, 20:22 CET; Zwischencommit `7aeb9427`, nachfolgender Nachbesserungscommit enthält diesen Stand.
- **Bearbeiter / Übernehmer:** Codex Implementierung / unabhängige Prüfung durch Koordinator.

**Erledigt**
- Zentraler geschützter Launcher, alle 19 Migrationen, Options- und repositoryweiter browserfreier Guard sowie isolierter Windows-Systemtest.
- Beide unabhängigen Befunde (ausführbare C#-Interpolation, Playwright-.ps1-CLI) jeweils konkret zuerst rot reproduziert und minimal korrigiert, siehe implementation.md und evidence.
- Echter Windows-Lauf mit PID/CIM-Argumenten, temporärem Profil, Seitenaufruf, Cleanup und drei identischen Nachmanifesten erfolgreich; Release Notes ergänzt.

**Offen**
- Unabhängige Nachprüfung beider Reviewkorrekturen und eigene vollständige Tests/Abnahme des Prüfers. Keine eigene Abnahme geschrieben, Schritt nicht als Fertig erklärt, kein Merge.

**Entscheidungen**
- CDP Browser.getBrowserCommandLine war ohne --enable-automation nicht verfügbar; deshalb planmäßig CDP-Browser-PID und genau dessen CIM-CommandLine genutzt, keine zusätzliche Launcheroption.
- Konservative Interpolations-/Skripterkennung; Shell-Differenzen gelten als uneindeutig und schlagen fehl.

**Außerhalb des Auftrags**
- Defekten Link im versionierten inventory/tests.md zu Klartext/Herkunftshinweis korrigiert, weil Commit-Hook blockiert. Fremdes untracked Baselinelog wurde nach automatischer Ablehnung nicht kopiert oder committet. Keine auftragsfremden Produktcodeänderungen.

**Tests**
- Finale Schutztests 24/24 erfolgreich; Debug und Release jeweils 0 Fehler.
- Vollsuite vor zwei reinen Guardkorrekturen: 3087 erfolgreich, 1 BackupUpload-URL-Timeout, 2 vorhandene Skips (3090 gesamt). Der Timeout-Test danach unverändert dreimal isoliert grün. Unabhängige Phase wiederholt Gesamtsuite auf Endstand.
- Windows-Nachweis separat und auch in Gesamtsuite grün. Logs/TRX/Manifeste unter Feature-evidence, exakte Befehle/Zahlen in implementation.md.

**Achtung**
- Builds/Tests benötigen in dieser Umgebung erhöhten Zugriff auf NuGet/Browser/AppData. Keine ungeschützten Chromium-Baseline-Läufe, keine fremden Profile/Sprunglisten/Prozesse verändern. Testnachweis mit nicht parallelisierter Collection; externe parallele Browseraktivität vermeiden.

### Zweite Nachbesserung

| Schritt | Bearbeiter | Branch | Status | Seit |
|---|---|---|---|---|
| Guard-Korrektur | Codex Implementierung 2 | schritt-1-launcher-korrektur | pausiert | 2026-12-20 |

Übernommen: verschachtelte Strings in Interpolationsausdrücken verdecken Starts. Nur Guard und Gegenbeispiele ändern; unabhängige Abnahme folgt.

Erledigt: Gegenbeispiel selbst rot (1 Fehler/21 grün), konservativer Fix und Schutztests 25/25 grün; Debug 0 Fehler/0 Warnungen, Release 0 Fehler/138 vorhandene Warnungen. Details/Befehle/Belege in implementation.md und evidence/nested-interpolation-*. Offen: unabhängige Prüfung, vollständige Suite und Windows-Abnahme auf Endstand. Keine Browserstarts in dieser Phase, keine eigene Abnahme, kein Merge. Keine Änderungen außerhalb Guard/Gegenbeispiele/Dokumentation. Entscheidung: keine C#-String-/Kommentarausblendung, keine neue Abhängigkeit, keine Testdatei-Ausnahme.


Ergänzung bei pausiertem Übergabestand: Windows-Laufzeitbelege nach TestResults/chromium-jumplists verschoben (einzeiliger Pfaddiff, gitignored bestätigt); historische Evidence unverändert. Debug 0 Fehler/138 vorhandene Warnungen. Kein Browser gestartet. Unabhängiger Prüfer prüft Diff und Windows-Test isoliert.
