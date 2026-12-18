# Bestandsaufnahme: Auslieferung und Auto-Update unter .NET 11 verifizieren

Diese Bestandsaufnahme bezieht sich auf den Auslieferungs-, Update-, Prüfungs- und Dokumentationspfad der Solution im migrierten `net11.0`-Stand. Grundlage ist `requirement.md`; sie dokumentiert den vorhandenen Code und den Test-Ausgangszustand, noch ohne Umsetzungsplanung.

## Zusammenfassung

- Die gemeinsame Build-Aktion `.github/actions/build-and-package/action.yml` enthält bereits alle Publish-, Metadaten-, ZIP- und `update.json`-Schritte für `win-x64` und `linux-x64` und ist auf das .NET-11-SDK umgestellt.
- Der Release-Workflow enthält bereits den Reparaturpfad `release_action == 'upload-existing'`: Tag-Checkout, Wiederherstellung von `.github/actions` aus dem auslösenden Commit und erneuter Paketbau.
- `msTools.Updater` `1.0.0-rc.1` liegt als lokales NuGet-Paket vor und versteht das GitHub-Manifestformat mit `assets`, `assetName`, `assetUrl`, `sha256` und `sizeBytes` über `AutoUpdateGithubSource`. Die lokale Ordnerquelle verwendet dagegen das interne kanonische Modell (`packages`, `fileName`, `uri`) und ist daher kein geeigneter alleiniger Schema-Nachweis für das GitHub-Release-Manifest.
- `AutoUpdateExtensions` registriert Quelle, Update-Unit, Einstellungsinitialisierung und die Datensicherung vor Updates über `UpdateBackupCoordinator`/`UpdateBackupEventBinder`; keine migrationsbedingte Lücke im Code erkennbar.
- Die Backup-Oberfläche `/admin/backups` enthält bereits Upload, Download, Restore und Löschen. Die Restore-Bestätigung verwendet ein `InputCheckbox` außerhalb eines `EditForm`; das ist seit ASP.NET Core ein unterstütztes Muster. Eine erste automatisierte Interaktion scheiterte nur, weil das Label kein `for`-Attribut besitzt und daher nicht wie ein nativer Label-Klick aktiviert; das Checkbox-Control selbst ist vorhanden, sichtbar und funktionsfähig.
- Die PR-CI besitzt die Pflichtprüfungen Format, Vulnerability-Scan, statische Analyse, Release-Testbuild, reguläre Tests mit Coverage/ReportGenerator sowie eine nicht blockierende OS-/E2E-Lane. Deren Befehle können lokal nachgestellt werden.
- `tools/SecretScan` prüft Git-Remotes und den Index auf GitHub-Tokenmuster; es scannt nicht den gesamten Arbeitsbaum.
- Die wöchentliche NuGet-Review-Workflowdatei erzeugt primär ein Analyse-Issue. Eine eigenständige Paketprüfung muss daher aus den `dotnet list package`-Befehlen lokal abgeleitet werden.
- Auffällige SDK-Beobachtung vor der Umsetzung: `dotnet list ... --outdated --include-transitive` bricht unter SDK `11.0.101` für das Testprojekt mit `error: Sequence contains no matching element` ab; mit zusätzlichem `--include-prerelease` läuft derselbe Befehl erfolgreich. Das entspricht dem bekannten NuGet/Home-Issue #15134 (Fix erst in einem späteren SDK-Featureband).

Test-Ausgangszustand: Volle ungefilterte Debug-Testsuite vor Produktivänderungen: **3068 erfolgreich, 0 fehlgeschlagen, 2 übersprungen, 3070 gesamt**, Exit-Code 0. Details und Abgrenzung des getesteten Arbeitsstands stehen in [inventory/tests.md](inventory/tests.md).

## Details

- [CI-, Release- und Update-Logik](inventory/logic.md)
- [Datenmodell und Manifeststrukturen](inventory/models.md)
- [Interfaces und Verträge](inventory/interfaces.md)
- [Tests und Test-Ausgangszustand](inventory/tests.md)
