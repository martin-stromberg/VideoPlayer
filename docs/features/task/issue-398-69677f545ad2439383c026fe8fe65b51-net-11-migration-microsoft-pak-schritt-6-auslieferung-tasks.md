# Tasks: Auslieferung und Auto-Update unter .NET 11 verifizieren

| Thema | Aufgabe | Status |
|-------|---------|--------|
| Testabsicherung | `BackupRestoreConfirmation_ValidBackup_RestoresBackup` in `BackupUploadE2ETests` ergänzen | erledigt |
| Paketbau | win-x64-Publish mit den Befehlen der Build-Aktion ausführen | erledigt |
| Paketbau | linux-x64-Publish mit den Befehlen der Build-Aktion ausführen | erledigt |
| Paketbau | `release-metadata.json` je RID erzeugen und prüfen | erledigt |
| Paketbau | `release-win-x64.zip` und `release-linux-x64.zip` erzeugen und ZIP-Integrität prüfen | erledigt |
| Paketbau | `update.json` erzeugen und SHA-256/Größen maschinell validieren | erledigt |
| Update-Manifest | `AutoUpdateGithubSource` mit lokalem HTTP-Stub gegen `update.json` nachweisen | erledigt |
| Windows-Nachweis | Windows-ZIP in sauberem Verzeichnis starten | erledigt |
| Windows-Nachweis | Registrierung, Demodaten, Login und Backup im frischen Paket ausführen | erledigt |
| Update-Pfad | letztes .NET-10-Release `v1.19.0` ermitteln und Asset herunterladen | erledigt |
| Update-Pfad | v1.19.0 installieren, Datenbestand erzeugen und Backup erstellen | erledigt |
| Update-Pfad | neues .NET-11-Paket über die alte Installation entpacken und starten | erledigt |
| Update-Pfad | Datenbestand nach Update prüfen | erledigt |
| Update-Pfad | vor dem Update erzeugtes Backup mit neuer Version über UI wiederherstellen | erledigt |
| Reparaturpfad | Tag `v1.19.0` in separatem Worktree auschecken | erledigt |
| Reparaturpfad | `.github/actions` aus dem aktuellen Stand wiederherstellen | erledigt |
| Reparaturpfad | net10.0-Tag mit SDK `11.0.101` für win-x64 publishen und native Dateien prüfen | erledigt |
| Prüfungen | Vulnerability-Scan der CI lokal ausführen | erledigt |
| Prüfungen | SecretScan ausführen | offen |
| Prüfungen | Paketinventar und Outdated-Review inklusive SDK-Bug-Workaround dokumentieren | erledigt |
| CI | Formatprüfung lokal ausführen | erledigt |
| CI | statische Analyse mit CI-MSBuild-Eigenschaften ausführen | erledigt |
| CI | Release-Testbuild ausführen | erledigt |
| CI | reguläre Release-Lane mit Coverage ausführen | in Arbeit |
| CI | ReportGenerator `5.6.3` installieren und Coverage-Summary erzeugen | offen |
| CI | OS-/E2E-Lane ausführen und instabile Tests nach Regel behandeln | offen |
| Tests | Debug- und Release-Build der Solution ausführen | offen |
| Tests | volle ungefilterte Testsuite gegen Endstand ausführen | offen |
| Lizenz | alle direkten/transitiven NuGet-Abhängigkeiten inventarisieren | erledigt |
| Lizenz | Lizenzdateien/Metadaten bewerten und `license-check.md` schreiben | offen |
| Dokumentation | Release-Notes-Abschnitt „Nach der Migration zu beobachten“ einpflegen | offen |
| Dokumentation | Installations-/Betriebsdoku auf .NET-11-Aktualität prüfen | offen |
| Lifecycle | implementation.md und verification.md erstellen | offen |
| Lifecycle | review.md, review-code.md, review-usability.md erstellen | offen |
| Lifecycle | test-results.md erstellen | offen |
| Abschluss | Handover und changes.log aktualisieren | offen |
| Abschluss | temporäre Artefakte bereinigen oder begründet behalten | offen |
| Abschluss | Commits auf dem Schritt-Branch ohne Closing-Keyword für #398 erstellen | offen |
