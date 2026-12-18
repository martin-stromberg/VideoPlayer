# Tasks: Auslieferung und Auto-Update unter .NET 11 verifizieren

| Thema | Aufgabe | Status |
|-------|---------|--------|
| Testabsicherung | `BackupRestoreConfirmation_ValidBackup_RestoresBackup` in `BackupUploadE2ETests` ergänzen | erledigt |
| Testabsicherung | Zeitabhängigkeit des neuen Tests nach dem Upload-Redirect beheben und gezielt wiederholen | erledigt |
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
| Update-Pfad | Datenbestand nach Update vor dem Restore prüfen | erledigt |
| Update-Pfad | vor dem Update erzeugtes Backup mit neuer Version über UI wiederherstellen | erledigt |
| Reparaturpfad | Tag `v1.19.0` in separatem Worktree auschecken | erledigt |
| Reparaturpfad | `.github/actions` aus dem aktuellen Stand wiederherstellen | erledigt |
| Reparaturpfad | net10.0-Tag mit SDK `11.0.101` für win-x64 publishen und native Dateien prüfen | erledigt |
| Reparaturpfad | separaten Reparatur-Worktree nach dem Nachweis entfernen | erledigt |
| Prüfungen | Vulnerability-Scan der CI lokal ausführen | erledigt |
| Prüfungen | SecretScan ausführen | erledigt |
| Prüfungen | Paketinventar und Outdated-Review inklusive SDK-Bug-Workaround dokumentieren | erledigt |
| CI | Formatprüfung lokal ausführen | erledigt |
| CI | statische Analyse mit CI-MSBuild-Eigenschaften ausführen | erledigt |
| CI | Release-Testbuild ausführen | erledigt |
| CI | reguläre Release-Lane mit Coverage ausführen | erledigt |
| CI | ReportGenerator `5.6.3` installieren und Coverage-Summary erzeugen | erledigt |
| CI | ReportGenerator nachweislich mit .NET-11-Laufzeit ausführen | erledigt |
| CI | OS-/E2E-Lane ausführen und instabile Tests nach Regel behandeln | erledigt |
| Tests | Debug-Build der Solution ausführen | erledigt |
| Tests | Release-Build der Solution nach Ende sperrender Testhosts seriell wiederholen | erledigt |
| Tests | volle ungefilterte Debug-Testsuite nach Testkorrektur wiederholen | erledigt |
| Tests | volle ungefilterte Release-Testsuite gegen Endstand ausführen | erledigt |
| Lizenz | alle direkten/transitiven NuGet-Abhängigkeiten inventarisieren | erledigt |
| Lizenz | Lizenzdateien/Metadaten bewerten und `license-check.md` schreiben | erledigt |
| Dokumentation | Release-Notes-Abschnitt „Nach der Migration zu beobachten“ einpflegen | erledigt |
| Dokumentation | NuGet-Outdated-Werkzeugbug als bekannte Einschränkung dokumentieren | erledigt |
| Dokumentation | `docs/TECH_Auto_Update.md` an den realen Workflowstand anpassen | erledigt |
| Dokumentation | Installations-/Betriebsdoku auf .NET-11-Aktualität prüfen | erledigt |
| Lifecycle | implementation.md erstellen | erledigt |
| Lifecycle | verification.md erstellen | erledigt |
| Lifecycle | review.md, review-code.md, review-usability.md erstellen | erledigt |
| Lifecycle | test-results.md erstellen | erledigt |
| Abschluss | Handover und changes.log aktualisieren | erledigt |
| Abschluss | temporäre Artefakte bereinigen oder begründet behalten | erledigt |
| Abschluss | Commits auf dem Schritt-Branch ohne Closing-Keyword für #398 erstellen | erledigt |
