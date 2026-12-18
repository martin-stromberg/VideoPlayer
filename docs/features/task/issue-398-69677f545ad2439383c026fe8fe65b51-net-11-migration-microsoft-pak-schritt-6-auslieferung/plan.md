# Umsetzungsplan: Auslieferung und Auto-Update unter .NET 11 verifizieren

## Zielbild

Der Auslieferungs- und Updatepfad des VideoWebPlayers ist im migrierten `net11.0`-Stand mit SDK `11.0.101` lokal Ende-zu-ende belegt. Die Nachweise umfassen reale Publish-Pakete für Windows und Linux, Manifest- und Prüfsummenvalidierung, Windows-Start mit Datenbank/Migration/Login/Bilderzeugung, Update einer bestehenden .NET-10-Installation samt Sicherung und Restore, Reparaturpfad für das letzte .NET-10-Release, ReportGenerator, Sicherheits-/Lizenz-/Paketprüfung, CI-äquivalente Prüfungen und vollständige Tests. Produktivverhalten wird nicht geändert; nur ein fehlender automatisierter Restore-Regressionstest wird als Verifikationsverstärkung ergänzt.

## Scope-Klärung

- **Verarbeitungseinheit:** ein Release-Kandidat der Solution im Endstand der Schritte 1–5; Publish, Paketierung, Manifeste, Installation/Update, Restore sowie die zugehörigen Prüf- und Dokumentationsartefakte.
- **Auslösende Ereignisse:** manuelle lokale Ausführung durch den Bearbeiter. Kein produktiver Workflow-Lauf, kein Push nach `main`, kein Tag-Push und kein Upload nach GitHub.
- **Erwartete Wirkung:** nachweisbar funktionierende Pakete und Prüfkette; Abweichungen werden entweder behoben oder — bei externem SDK-/Werkzeugfehler außerhalb des Projektscopes — mit funktionierendem Workaround und Quelle dokumentiert.
- **Umgang mit fehlenden Objekten:** letztes .NET-10-Release und Datenbestand werden wiederverwendet bzw. erzeugt. Fehlt ein GitHub-Asset lokal, wird es aus dem Release heruntergeladen; nur wenn es nicht existiert, wird es nachgebaut. Das Linux-Startsystem fehlt lokal (WSL nicht installiert), daher bleibt Linux statisch geprüft; der Start ist explizit nachgelagert und kein Abnahmekriterium.
- **Scope-Ausschlüsse:**
  - produktives Auslösen des Release-Workflows — **bestätigt**, weil Schritt-Branches keine CI/Release auslösen und kein Risiko für echte Releases entstehen darf;
  - Linux-Paketstart aus dem RC-Pre-Release — **bestätigt**, strukturell nachgelagert;
  - echtes Auto-Update gegen das RC-Pre-Release — **bestätigt**, strukturell nachgelagert;
  - Remote-CI-Auswertung nach `staging` — **bestätigt**, strukturell nachgelagert;
  - keine Testabschwächung/Deaktivierung — **bestätigt**;
  - keine fachlichen Produktivänderungen — **bestätigt**; der ergänzte E2E-Test ändert nur die Testabsicherung eines bereits vorhandenen Verhaltens.

## Klärung der offenen Fragen aus `requirement.md`

1. **Release Notes:** Dieser Schritt pflegt den Abschnitt „Nach der Migration zu beobachten“ mit genau den drei nachgelagerten Punkten in `docs/RELEASE_NOTES.md` ein. Die spätere Beobachtung/Aktualisierung nach dem staging-PR bleibt Anwender-/PR-Prozess.
2. **Letztes .NET-10-Release:** `v1.19.0` (Commit `8eb0311a8fe7c6231728fd1ad89f6c7fd65e7090`) ist das letzte stabile .NET-10-Release. Sein `release-win-x64.zip` ist als GitHub-Asset vorhanden und wurde für den Update-Nachweis heruntergeladen.
3. **Update-Nachweis:** Da kein produktives Release erzeugt wird, gilt die dem Produktivpfad nächstliegende lokale Nachstellung: .NET-10-Installation mit Datenbestand, manuelle Datensicherung über die echte Backup-Oberfläche, Ersetzen der Installation durch Entpacken des neuen Windows-Pakets über die bestehende Installation, Start der neuen Version, Datenprüfung und vollständiger Restore über die echte UI. Abweichung zum produktiven Auto-Update wird transparent dokumentiert.
4. **Lokale Werkzeugäquivalente:** Git Bash stellt `jq`, `zip`, `sha256sum` und `stat` bereit; die Befehle der Composite-Action werden daher wörtlich bzw. mit minimalen Windows-Pfad-Anpassungen in Git Bash nachgestellt.
5. **Linux-Paket-Prüftiefe:** statischer Nachweis genügt; WSL ist nicht installiert und wird nicht zusätzlich eingerichtet. Der Linux-Start bleibt ausdrücklich im Beobachtungsabschnitt.
6. **Lizenzumfang:** alle NuGet-Abhängigkeiten der Solution im Endstand einschließlich transitiver Abhängigkeiten werden inventarisiert. Bewertet werden Lizenzexpression bzw. Lizenzdatei; unbekannte Metadaten werden anhand der Projektquelle/Lizenzdatei konkret geprüft.

## Umsetzungsreihenfolge

1. **Verifikationsartefakte und Baseline strukturieren**
   - Voraussetzungen: SDK `11.0.101`, Schritte 1–5 fertig, keine Produktivänderung.
   - Beschreibung: vollständige Debug-Baseline sichern, Feature-Artefakte anlegen, Befehle/Logs/Reports unter `artifacts/schritt6/` getrennt halten und nur die vorgesehenen Nachweise in den Lifecycle-Dokumenten verlinken.

2. **Restore-Regressionstest ergänzen**
   - Voraussetzungen: bestehende `BackupUploadE2ETests`-Infrastruktur.
   - Beschreibung: einen E2E-Test ergänzen, der ein echtes Backup hochlädt, Restore auswählt, die Checkbox direkt aktiviert, `Restore starten` erst nach Bestätigung ausführt und den erfolgreichen Hintergrund-Restore samt Historieneintrag prüft. Kein Produktivcode wird geändert, weil die Checkbox selbst nachweisbar funktioniert.

3. **Publish-Pakete und Manifeste nachstellen**
   - Voraussetzungen: Git Bash mit `jq`, `zip`, `sha256sum`, `stat`.
   - Beschreibung: exakt die Publish-Befehle der Build-Aktion für `win-x64` und `linux-x64` ausführen, native Dateien prüfen, `release-metadata.json`, beide ZIPs und `update.json` erzeugen. ZIP-Integrität, Größen, SHA-256 und JSON-Felder maschinell prüfen.

4. **Manifestverarbeitung durch msTools.Updater nachweisen**
   - Voraussetzungen: fertiges `update.json`, `msTools.Updater` `1.0.0-rc.1`.
   - Beschreibung: `AutoUpdateGithubSource` mit einem lokalen HTTP-Stub betreiben, der die GitHub-Releases-API und den Manifest-Download simuliert. Nachweis: Version wird gelesen und das Windows-Paket mit RID, Dateiname, URL, SHA-256 und Größe ausgewählt.

5. **Windows-Paket-Lauffähigkeit in sauberer Installation nachweisen**
   - Voraussetzungen: fertiges `release-win-x64.zip`.
   - Beschreibung: Paket in sauberem Verzeichnis entpacken, auf eigenem Port starten, Datenbankanlage/Datenbankupgrade abwarten, Registrierung mit Demodaten, E-Mail-Bestätigung, Login und Backup-Erstellung durch die reale UI/HTTP-Folge ausführen. Bilderzeugung über Demodaten/Picture-Datenbestand und native SkiaSharp-Datei belegen.

6. **Update-Pfad vom letzten .NET-10-Release nachweisen**
   - Voraussetzungen: `v1.19.0`-Asset, neues Windows-ZIP.
   - Beschreibung: alte Installation entpacken, starten, mit Demodaten befüllen, manuelles Backup erzeugen, ZIP der neuen Version über die Installation entpacken, neue Version starten, Datenbankzählwerte und Login/Adminseiten prüfen sowie das vor dem Update erzeugte Backup mit der neuen Version vollständig über die UI wiederherstellen.

7. **Reparaturpfad nachweisen**
   - Voraussetzungen: separater Worktree, Tag `v1.19.0`, aktueller Commit als Tooling-Quelle.
   - Beschreibung: Tag detached auschecken, `.github/actions` aus dem aktuellen Schrittstand wiederherstellen, `dotnet publish` für `win-x64` mit SDK `11.0.101` ausführen und `VideoWebPlayer.exe`, `e_sqlite3.dll` sowie `libSkiaSharp.dll` prüfen. Damit wird die Kompatibilität des 11er-SDK mit einem net10.0-Tag belegt.

8. **Sicherheits-, Paket- und Werkzeugprüfungen ausführen**
   - Voraussetzungen: Restore der Solution.
   - Beschreibung: Vulnerability-Scan der CI, SecretScan, ReportGenerator `5.6.3`, `dotnet list package` inklusive transitiver Abhängigkeiten und Outdated-Review ausführen. Den SDK-`11.0.101`-Fehler bei `--outdated --include-transitive` mit Quelle und `--include-prerelease`-Workaround dokumentieren.

9. **CI-äquivalente lokale Prüfungen und vollständige Tests ausführen**
   - Voraussetzungen: Restore-Test ergänzt, Artefakte gebaut.
   - Beschreibung: Formatprüfung, statische Analyse mit denselben MSBuild-Eigenschaften, Release-Testbuild, reguläre Release-Lane mit Coverage und ReportGenerator, OS-/E2E-Lane sowie Debug- und Release-Vollbuild und volle ungefilterte Testsuite ausführen. Instabile Tests einzeln wiederholen und ehrlich berichten.

10. **Lizenzprüfung des Endstands**
    - Voraussetzungen: erfolgreicher Restore, NuGet-Cache/lokale Pakete.
    - Beschreibung: alle direkten und transitiven Pakete aus `project.assets.json` inventarisieren, `.nuspec`-Lizenzexpressionen und Lizenzdateien lesen, fehlende Metadaten (hier insbesondere Common.Logging) anhand der Projektquelle prüfen und im bisherigen `license-check.md`-Format bewerten.

11. **Dokumentation und Release Notes aktualisieren**
    - Voraussetzungen: technische Nachweise liegen vor.
    - Beschreibung: `docs/RELEASE_NOTES.md` um „Nach der Migration zu beobachten“ mit den drei bestätigten Punkten ergänzen; Installations-/Betriebsdoku auf veraltete .NET-10-Hinweise und nötige Präzisierungen prüfen; Handover und changes.log aktualisieren.

12. **Reviews, Testbericht und Abschluss**
    - Voraussetzungen: Umsetzung/Verifikation abgeschlossen.
    - Beschreibung: implementation.md, verification.md, review.md, review-code.md, review-usability.md bzw. begründete Nichtanwendbarkeit, license-check.md und test-results.md erstellen; temporäre Artefakte bereinigen oder begründet lokal behalten; ohne Closing-Keyword für #398 auf dem Schritt-Branch committen.

## Tests

### Neue Tests

| Test / Hilfsmethode | Testklasse | Was wird geprüft / bereitgestellt? |
|--------------------|------------|-------------------------------------|
| `BackupRestoreConfirmation_ValidBackup_RestoresBackup` | `VideoWebPlayer.Tests.BackupUploadE2ETests` | echter Browser-Restore-Happy-Path: Upload eines gültigen Backups, Restore-Auswahl, Checkbox direkt aktivieren, Button wird enabled, Hintergrund-Restore erfolgreich, Historieneintrag vorhanden |

### Betroffene bestehende Tests

Keine. Produktivcode bleibt unverändert; vorhandene Upload-/Autorisierungstests bleiben unverändert gültig.

### E2E-Tests (primärer Funktionsnachweis)

| Priorität | Szenario | Testdatei / Testklasse | Abgedecktes Akzeptanzkriterium | Warum E2E nötig ist |
|-----------|----------|------------------------|-------------------------------|-------------------|
| Pflicht | Backup hochladen, Restore bestätigen, Hintergrund-Restore erfolgreich abschließen | `VideoWebPlayer.Tests/BackupUploadE2ETests.cs` | erfolgreiche Wiederherstellung der Sicherung mit der neuen Version | Der Restore hängt an interaktivem Blazor-Verhalten, serverseitigen Jobs und Browser-Events; ein Unit-Test allein kann den Nutzerfluss nicht belegen. |
| Pflicht | Registrierung/Demodaten/Login/Backup in einem gepackten Windows-Release | reale Abnahme unter `artifacts/schritt6/windows-pkg-*` | Windows-Paket lauffähig inklusive SQLite, Migration und Bilderzeugung | Publish-/Native-Asset-Probleme treten nur im gepackten Produktivlauf auf, nicht im Testhost. |
| Pflicht | .NET-10-Installation aktualisieren, Datenbestand prüfen, Alt-Backup restoren | reale Abnahme unter `artifacts/schritt6/update-case/` und `restore-evidence/` | Update-Pfad und Datensicherung/Wiederherstellung | Versions-, Migrations- und Dateiablageeffekte sind nur im realen Paketupdate sichtbar. |

Welche bestehenden E2E-Tests müssen angepasst werden? Keine; ein Test wird ergänzt.

## Akzeptanzszenarien

| # | Szenario | Auslöser | Ausgangszustand | Schritte | Sichtbare Wirkung | Nachweis |
|---|----------|----------|------------------|----------|-------------------|----------|
| 1 | Happy Path Paketbau und Manifest | manueller lokaler Verify-Lauf | `net11.0`-Endstand, SDK `11.0.101`, keine Publish-Artefakte | Publish beider RIDs, native Dateien prüfen, Metadaten/ZIPs/update.json erzeugen, Hashes validieren, `AutoUpdateGithubSource` mit HTTP-Stub lesen | zwei gültige ZIPs und ein von msTools.Updater interpretierbares Manifest | Publish-Logs, `package-verification.txt`, Harness-Log |
| 2 | Windows-Frischinstallation | Start der entpackten EXE | leeres Installationsverzeichnis, keine Datenbank | Produkt starten, Datenbankupgrade abwarten, registrieren, Demodaten erzeugen, Login, Backup erstellen | Datenbank und Demo-Bilder/Pictures vorhanden; UI-Flow endet mit `FLOW_OK` | `windows-pkg-app.log`, `windows-pkg-evidence/flow.out`, DB-Zählwerte |
| 3 | Update einer Bestandsinstallation | Entpacken des neuen ZIP über v1.19.0 | v1.19.0 mit Demodaten, Benutzer, Backup `manual-20261218-064515.bak` | alte Version befüllen und sichern, neue Dateien entpacken, neue Version starten, Zählwerte/Login/Admin prüfen, Restore starten | Datenbestand identisch; Restore endet mit „Wiederherstellung: abgeschlossen“ und Historieneintrag | `updated-app.log`, Restore-Screenshots, SQLite-Zählwerte |
| 4 | Reparaturpfad für .NET-10-Tag | manueller Tag-Checkout | v1.19.0/net10.0, SDK `11.0.101`, Tooling aus aktuellem Commit | Tag auschecken, `.github/actions` wiederherstellen, win-x64 publish ausführen, native Dateien prüfen | Publish Exit 0 und native Dateien vorhanden | `repair-publish.log`, `file-hashes.txt` |
| 5 | CI- und Qualitätsprüfungen | lokale Ausführung der CI-Befehle | Endstand mit zusätzlichem Test | Format, Vulnerability, Static Analysis, Release-Build, reguläre Tests+Coverage, ReportGenerator, OS-Lane, volle Suite | alle Pflichtschritte Exit 0 bzw. dokumentierte nicht blockierende Lane; Coverage über Schwelle | CI-Logs, TRX/Coverage, `test-results.md` |
| 6 | SDK-Outdated-Fehler | wöchentliche Paketprüfung | SDK `11.0.101` | Originalbefehl und Workaround ausführen | Fehlerbild eindeutig reproduziert, erfolgreiche Prüfung mit `--include-prerelease` dokumentiert | Package-Review-Logs, Verweis auf NuGet/Home #15134 |

## Offene Punkte

Keine fachlichen Klärungsfragen mehr offen. Die beiden verbleibenden technischen Einschränkungen sind keine Klärungsfragen, sondern dokumentierte Randbedingungen:

| # | Offener Punkt | Empfohlener Vorschlag |
|---|---------------|----------------------|
| 1 | `dotnet list package --outdated --include-transitive` scheitert unter SDK `11.0.101` im Testprojekt an bekanntem NuGet-Bug | kein SDK- oder Projektumbau in diesem Schritt; `--include-prerelease` als lokaler Workaround verwenden und Upstream-Issue dokumentieren |
| 2 | Kein lokales Linux-System/WSL vorhanden | Linux-Paket statisch prüfen; realer Start bleibt als bestätigter nachgelagerter Beobachtungspunkt im Release-Notes-Abschnitt |
