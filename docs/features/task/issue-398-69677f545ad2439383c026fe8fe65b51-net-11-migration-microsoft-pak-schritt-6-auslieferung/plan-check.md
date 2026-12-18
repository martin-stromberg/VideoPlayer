# Plan-Gegenprüfung

## Ergebnis

**Status:** Plan vollständig

## Abgleich Akzeptanzkriterien

| Akzeptanzkriterium | Umsetzung im Plan | Testnachweis im Plan | Status |
|--------------------|-------------------|----------------------|--------|
| Eigenständige win-x64- und linux-x64-Pakete mit denselben Befehlen wie `build-and-package` und nativen SQLite/SkiaSharp-Bibliotheken | Schritt 3 | Publish-Logs, ZIP-Inventar, `package-verification.txt` | Abgedeckt |
| Windows-Paket lauffähig: Datenbankanlage/Migration, Anmeldung, Bilderzeugung | Schritt 5 | reale Abnahme mit Logs, Flow-Ausgabe, DB-Zählwerten | Abgedeckt |
| `release-win-x64.zip`, `release-linux-x64.zip`, `release-metadata.json`, `update.json` vollständig/formatkorrekt | Schritte 3–4 | Hash-/Größenvergleich, ZIP-Integrität, msTools.Updater-Harness | Abgedeckt |
| Update-Pfad vom letzten .NET-10-Release inklusive Datenbestand, Sicherung und Wiederherstellung | Schritt 6 | reale v1.19.0-Installation, SQLite-Zählwerte, UI-Restore-Screenshots/Erfolgsmeldung | Abgedeckt |
| ReportGenerator `5.6.3` läuft mit .NET 11 | Schritte 8–9 | Installation/Aufruf auf Cobertura-Datei, Summary-Nachweis | Abgedeckt |
| Reparaturpfad für letztes .NET-10-Tag mit 11er-SDK | Schritt 7 | Tag-Checkout `v1.19.0`, Publish Exit 0, native Dateien/Hashes | Abgedeckt |
| Sicherheitsprüfung, SecretScan, Lizenzprüfung Endstand, wöchentliche Paketprüfung | Schritte 8 und 10 | Scan-Logs, `license-check.md`, outdated/package-Inventar inklusive Workaround-Dokumentation | Abgedeckt |
| Debug-/Release-Build fehlerfrei, volle Testsuite grün, CI-äquivalente Pflichtjobs lokal | Schritt 9 | CI-Logs, TRX-Reports, Coverage-Summary, vollständige Suite | Abgedeckt |
| Installations-/Betriebsdokumentation und Release Notes aktualisiert, inklusive „Nach der Migration zu beobachten“ | Schritt 11 | Diff/Dokumentationsprüfung und Review | Abgedeckt |
| Keine produktiven Workflow-Auslösungen und keine nachgelagerten RC-Nachweise in diesem Schritt | Scope-Ausschlüsse, Schritt 11 | explizite Release-Notes-Beobachtungspunkte | Abgedeckt |
| Migrationsbedingte Abweichungen beheben bzw. externe Werkzeugabweichungen belegen | Schritte 8, 11–12 | NuGet-Bug-Reproduktion, erfolgreicher Workaround, Quellenverweis | Abgedeckt |

## Fehlende oder unvollständige Testanforderungen

Entfällt — Status `Plan vollständig`.

## E2E-Abdeckung

| Benutzerfluss / Akzeptanzkriterium | Geplanter E2E-Test | Status |
|------------------------------------|--------------------|--------|
| Restore über die echte Backup-UI | `BackupRestoreConfirmation_ValidBackup_RestoresBackup` in `BackupUploadE2ETests` | Abgedeckt |
| Windows-Paketfrischinstallation mit Registrierung/Login/Backup | reale Paketabnahme mit Browser/HTTP-Flow statt Testhost | Abgedeckt |
| Update von v1.19.0 und Wiederherstellung des Alt-Backups | reale Paketabnahme mit Browser-Restore und Screenshots | Abgedeckt |
| Linux-Paketstart | kein E2E-Test in diesem Schritt | Nicht erforderlich mit Begründung: ausdrücklich bestätigter Scope-Ausschluss; WSL nicht installiert; statischer Paketnachweis plus Beobachtungspunkt |
| produktives Auto-Update gegen GitHub | kein E2E-Test in diesem Schritt | Nicht erforderlich mit Begründung: produktiver Release/Upload ausdrücklich ausgeschlossen; Manifestverarbeitung wird durch HTTP-Stub von `AutoUpdateGithubSource` belegt |

## Fehlende oder unvollständige Planbestandteile

Entfällt — Status `Plan vollständig`.

## Hinweise

- Der Plan trennt bewusst zwischen automatisiertem Regressionstest im Repository und realer Paketabnahme außerhalb der Versionskontrolle. Beide Nachweise sind erforderlich, weil der Testhost weder RID-spezifische native Publish-Assets noch manuelle Installationsersetzung abbildet.
- Die mangelnde Label-Verknüpfung der Restore-Checkbox ist eine Usability-Beobachtung, aber kein funktionaler Blocker: Das Control selbst ist sichtbar und funktioniert. Eine Änderung wäre Produktivverhalten außerhalb des Schrittscopes und wird nicht eingeplant.
- `inventory/querschnitt.md` existiert nicht, weil dieser Schritt keine projektweite Konvention ändert; er verifiziert bestehende Build-/Release-Konventionen nur.
