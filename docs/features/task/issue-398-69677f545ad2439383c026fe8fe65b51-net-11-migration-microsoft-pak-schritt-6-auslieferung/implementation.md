# Implementierung

## Umgesetzte Änderungen

### Testabsicherung des bestehenden Restore-Bestätigungsflusses

`VideoWebPlayer.Tests/BackupUploadE2ETests.cs` wurde um den E2E-Test
`BackupRestoreConfirmation_ValidBackup_RestoresBackup` ergänzt. Der Test verwendet die vorhandene
Testinfrastruktur, lädt ein mit dem echten Backup-Service erzeugtes gültiges `.bak` über die echte
Admin-Seite hoch, wählt dessen Restore aus und prüft anschließend den Bestätigungsfluss:

- Der Restore-Button ist zunächst deaktiviert.
- Die Checkbox selbst wird direkt angeklickt; danach wird der Button aktiviert.
- Nach dem Start endet der Hintergrund-Restore mit der sichtbaren Erfolgsmeldung
  „Wiederherstellung: abgeschlossen“ und einem erfolgreichen Historieneintrag.

Das ist keine fachliche Verhaltensänderung. Produktivcode wurde nicht geändert. Der Test schließt die
in der Bestandsaufnahme festgestellte Lücke, dass der vorhandene Restore-Bestätigungsmechanismus nicht
Ende-zu-Ende automatisiert abgesichert war.

### Dokumentation der Release-Artefakte

`docs/TECH_Auto_Update.md` wurde an den tatsächlichen Workflow-Stand angepasst:

- Der Release-Workflow heißt `.github/workflows/release.yml` (nicht mehr `main-release.yml`).
- Die Artefakte werden über die Composite-Action `.github/actions/build-and-package` erzeugt.
- `update.json` wird inline durch diese Action erzeugt; das früher referenzierte Skript
  `.github/scripts/create-update-manifest.sh` existiert im aktuellen Stand nicht.

### Release Notes

`docs/RELEASE_NOTES.md` erhielt den verbindlich geforderten Abschnitt „Nach der Migration zu
beobachten“ mit genau den drei nachgelagerten Punkten:

1. realer Start des Linux-Pakets aus dem ersten RC-Pre-Release,
2. erstes echtes Auto-Update auf das RC-Pre-Release,
3. Remote-CI-Auswertung nach dem `staging`-PR.

Zusätzlich wird die externe NuGet-Einschränkung bei
`dotnet list package --outdated --include-transitive` unter SDK `11.0.101` dokumentiert.

## Verifikationsausführung ohne Produktivcodeänderung

Die übrige Umsetzung bestand nach Plan in der Ausführung und Belegung der bestehenden Paket- und
Prüfpfade. Da keine migrationsbedingte Produktivabweichung gefunden wurde, entstanden dabei keine
weiteren Codeänderungen:

- Publish- und Paketierungsschritte der Build-Aktion wurden lokal in Git Bash für beide RIDs
  nachgestellt.
- `release-metadata.json` wurde je Paket erzeugt; `release-win-x64.zip`,
  `release-linux-x64.zip` und `update.json` wurden erzeugt und maschinell validiert.
- Ein kleiner temporärer Harness unter `artifacts/schritt6/updater-schema/harness/` prüfte die
  Verarbeitung des Manifests durch die tatsächliche `AutoUpdateGithubSource` aus
  `msTools.Updater 1.0.0-rc.1` gegen einen lokalen HTTP-Stub. Dieser Harness ist kein Repository-
  Produktivcode und wurde nicht committet.
- Ein Windows-Frischinstallationsnachweis und ein Update-Nachweis ausgehend von `v1.19.0` wurden mit
  realen gepackten Installationen durchgeführt. Der Restore wurde zusätzlich per Playwright-Harness
  über die echte Browser-Oberfläche abgenommen; Screenshots und Logs liegen unter
  `artifacts/schritt6/`.
- Der Reparaturpfad wurde in einem separaten Worktree von Tag `v1.19.0` geprüft.
- Sicherheits-, Paket-, Lizenz-, CI- und Coverage-Prüfungen wurden ausgeführt; Details und Befehle
  stehen in `verification.md` und `test-results.md`.

## Getroffene Entscheidungen

- **Update-Nachweisform:** Der produktive GitHub-Auto-Update-Lauf ist bewusst ausgeschlossen. Als
  nächstliegende lokale Nachstellung wurde die dokumentierte Installationsersetzung verwendet:
  .NET-10-Installation mit Datenbestand, manuelles Backup über die echte Oberfläche, Entpacken der
  neuen Paketdateien über die bestehende Installation, Start der neuen Version, Datenprüfung und
  vollständiger Restore. Die Abweichung zum automatischen Updater-Prozess ist transparent in den
  Release Notes und in `verification.md` dokumentiert.
- **Linux-Prüftiefe:** Weil WSL/Linux lokal nicht verfügbar ist und der Linux-Start ausdrücklich
  nachgelagert ist, wurde das Linux-Paket statisch geprüft. Das Ergebnis ist ausreichend für diesen
  Schritt, aber kein Ersatz für den Beobachtungspunkt nach dem RC-Pre-Release.
- **Restore-Checkbox:** Der anfängliche Harness-Fehler entstand dadurch, dass auf Text statt auf die
  Checkbox selbst geklickt wurde. Die Checkbox funktioniert im Produktivstand. Ihre fehlende
  Label-Verknüpfung ist nur eine Usability-Beobachtung und wurde nicht verändert, weil dieses Verhalten
  außerhalb des Schrittscopes liegt.
- **NuGet-Outdated-Problem:** Der Abbruch von
  `dotnet list package --outdated --include-transitive` unter SDK `11.0.101` ist ein bekannter
  NuGet-Fehler (NuGet/Home#15134), keine Migrationsabweichung des Produkts. Er wurde nicht durch
  Projektänderungen kaschiert; der dokumentierte `--include-prerelease`-Workaround liefert die
  benötigte wöchentliche Prüfung.

## Abweichungen vom Plan

- Der anfänglich geplante Testname blieb erhalten, seine konkrete Lokator-Strategie wurde nach dem
  ersten Harness-Befund präzisiert: direkter Klick auf `input[type=checkbox]` statt auf den
  Checkbox-Text.
- Der erste Release-Build der Solution scheiterte einmalig an einer Dateisperre, weil parallel noch
  OS-Interface-Testhosts liefen. Das ist kein Produktiv- oder Quellproblem; der Lauf wird nach Ende der
  Test-Lane sauber wiederholt und nur der Wiederholungslauf gilt als Nachweis.
- Die Reparaturpfad-Ausführung nutzte einen separaten lokalen Worktree statt den Hauptarbeitsbaum,
  damit der Schritt-Branch nicht gefährdet wird. Das entspricht dem Workflow fachlich (Tag-Checkout,
  Tooling aus dem Trigger-Commit), ist aber lokaler Pfad statt GitHub-Runner-Verzeichnis.

## Nicht umgesetzt und warum

- Kein produktiver Release-Workflow, kein Push nach `main`, kein Tag-Push, kein `gh release`-Upload —
  ausdrücklicher Scope-Ausschluss.
- Kein realer Linux-Start — WSL/Linux nicht verfügbar und strukturell nachgelagerter
  Beobachtungspunkt.
- Kein echtes GitHub-Auto-Update gegen ein RC-Pre-Release — strukturell nachgelagerter
  Beobachtungspunkt.
- Keine Produktivänderung an Backup/Restore, Update oder Paketierung — die Verifikation zeigte keine
  migrationsbedingte Produktivabweichung, die eine solche Änderung erfordert hätte.
