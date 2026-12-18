# Übersetzte Anforderung: Auslieferung und Auto-Update unter .NET 11 verifizieren (Schritt 6)

## Anforderungstyp

`Feature-Wunsch` (überwiegend Verifikations- und Nachweisschritt mit punktuellen Behebungen migrationsbedingter Abweichungen)

## Fachliche Zusammenfassung

Der Auslieferungs- und Aktualisierungspfad des VideoWebPlayers wird unter dem migrierten .NET-11-Stand Ende-zu-Ende verifiziert. Da Schritt-Branches weder die Staging-CI (`staging-ci.yml`) noch den Release-Workflow (`release.yml`) auslösen, werden deren Paketierungs- und Prüfschritte lokal mit dem in Schritt 1 festgelegten SDK (`11.0.101` laut `global.json`) nachgestellt: eigenständige Publish-Pakete für Windows x64 und Linux x64 nach den Befehlen der gemeinsamen Build-Aktion `.github/actions/build-and-package/action.yml`, Erzeugung von `release-metadata.json` und `update.json`, Lauffähigkeitsnachweis des Windows-Pakets, Update-Pfad vom letzten .NET-10-Release inklusive Datensicherung und Wiederherstellung, Abdeckungsbericht-Werkzeug (ReportGenerator), Reparaturpfad des Release-Workflows sowie Sicherheits-, Lizenz- und wöchentliche Paketprüfung. Migrationsbedingte Abweichungen werden behoben; das fachliche Verhalten der Anwendung bleibt unverändert.

## Fachlicher Scope

- **Verarbeitungseinheit:** Der Auslieferungsvorgang eines Releases der Solution — vom Publish über Paketierung und Manifeste bis zum Auto-Update einer bestehenden Installation — im Zustand Zielframework `net11.0` mit SDK `11.0.101`.
- **Auslösende Ereignisse:** Ausführung des Schritts durch Entwicklung (manuell, lokal); keine Nutzeraktion und kein Laufzeit-Trigger. Der Release-Workflow selbst wird nicht produktiv ausgelöst — weder durch Push nach `main` noch durch ein Tag.
- **Erwartete Wirkung:**
  - Eigenständige (self-contained) Publish-Pakete für `win-x64` und `linux-x64` existieren, erzeugt mit denselben Befehlen wie in `.github/actions/build-and-package/action.yml`; beide enthalten die nativen Bibliotheken der jeweiligen Plattform für SQLite (`SQLitePCLRaw.lib.e_sqlite3` bzw. `e_sqlite3`-Native-Asset) und Bildverarbeitung (`SkiaSharp`/`SkiaSharp.NativeAssets.Linux.NoDependencies` für Linux).
  - Das Windows-Paket ist lauffähig belegt: Start mit Datenbankanlage (SQLite-Datei wird erzeugt, Migrationen laufen), Anmeldung an der Weboberfläche und Bilderzeugung (SkiaSharp, z. B. Platzhalter-/Off-Air-Bild oder QR-Code) gelingen.
  - `release-win-x64.zip`, `release-linux-x64.zip`, `release-metadata.json` (je Paket im ZIP) und `update.json` werden vollständig und im erwarteten Format erzeugt: Version, `publishedAt`, `commitSha`, `repository`, `runtimeIdentifier` in den Metadaten; SHA-256-Prüfsummen, Größen und Download-Verweise je Paket im Update-Manifest (Rezepte-Format, von `msTools.Updater` verarbeitbar).
  - Der Update-Pfad vom Windows-Paket des letzten .NET-10-Releases auf das neue .NET-11-Paket ist lokal belegt: Installation mit vorhandenem Datenbestand, Datensicherung vor dem Update (über `msTools.Backup`-Export gemäß `docs/TECH_Auto_Update.md`), verlustfreie Übernahme des Datenbestands durch die neue Version, erfolgreiche Wiederherstellung der Sicherung mit der neuen Version.
  - Das Abdeckungsbericht-Werkzeug (`dotnet-reportgenerator-globaltool`, in der CI auf Version `5.6.3` gepinnt) läuft allein mit der .NET-11-Laufzeit.
  - Der Reparaturpfad des Release-Workflows (`scripts/resolve-release-version.mjs`, `release_action == 'upload-existing'`: fehlende Assets eines bereits veröffentlichten Releases aus dem Tag neu bauen) funktioniert mit dem 11er-SDK auch für ein Tag aus der .NET-10-Zeit; lokal durch Paketbau für das letzte .NET-10-Tag belegt (Checkout des Tags, Tooling-Stand des auslösenden Commits gemäß Workflow-Kommentar).
  - Sicherheitsprüfung (Abhängigkeits-Audit `dotnet list package --vulnerable` gemäß `security-scan.yml`, Secret-Scan über `tools/SecretScan`), Lizenzprüfung aller Abhängigkeiten des Endstands (Format gemäß den `license-check.md`-Berichten der früheren Schritte) und die Befehlsfolgen der wöchentlichen Paketprüfung (`review-nuget-weekly.yml`) sind fehlerfrei; migrationsbedingte Abweichungen werden behoben.
  - Debug- und Release-Build fehlerfrei; volle Testsuite grün; CI-äquivalenter lokaler Lauf der Pflicht-Jobs der PR-CI (`pr-staging-ci.yml`) fehlerfrei und belegt.
  - Installations- und Betriebsdokumentation (`docs/GUIDE_Installation.md`, `docs/INSTALL_Server.md`, `docs/help/`, `README.md` bei Bedarf) sowie `docs/RELEASE_NOTES.md` sind aktualisiert.
- **Umgang mit fehlenden Objekten:**
  - Letztes .NET-10-Release als Update-Ausgangspunkt: wiederverwenden — das zuletzt vor der Migration veröffentlichte Release-Tag und dessen `release-win-x64.zip` werden als Ausgangsinstallation genutzt; existiert das Asset nicht mehr lokal/auf GitHub, ist es aus dem Tag mit den damaligen Befehlen neu zu bauen (identisch zum Reparaturpfad-Nachweis).
  - Vorhandener Datenbestand für den Update-Nachweis: erzeugen — die .NET-10-Installation wird gestartet und mit Daten befüllt (Datenbank, Einstellungen, ggf. Medienbestand), bevor das Update erfolgt.
  - Datensicherung vor dem Update: erzeugen — durch den bestehenden `msTools.Updater`/`msTools.Backup`-Mechanismus; kein neuer Mechanismus.
  - Migrationsbedingte Abweichungen in Sicherheits-, Lizenz- oder Paketprüfung: beheben (in eigenen, benannten Commits).
- **Scope-Ausschlüsse:**
  - Kein produktives Auslösen des Release-Workflows (kein Push nach `main`, kein Tag-Push, kein `gh release`-Upload); alle Nachweise lokal.
  - Kein Start des Linux-Pakets aus dem RC-Pre-Release — strukturell nachgelagert, kein Abnahmekriterium dieses Schritts.
  - Kein echtes Auto-Update einer Testinstallation auf das RC-Pre-Release — strukturell nachgelagert, kein Abnahmekriterium dieses Schritts.
  - Keine Auswertung der Remote-CI-Läufe nach `staging` — strukturell nachgelagert, kein Abnahmekriterium dieses Schritts.
  - Keine Deaktivierung oder Abschwächung von Tests; bekannte instabile Tests werden nach Repository-Regel einzeln mehrfach wiederholt und ehrlich berichtet.
  - Keine fachlichen Verhaltensänderungen der Anwendung; Behebungen beschränken sich auf migrationsbedingte Abweichungen in den Prüf- und Paketierungspfaden.

## Betroffene Klassen und Komponenten

**CI/Release-Automatisierung (primär verifiziert, nur bei Abweichungen geändert):**
- `.github/actions/build-and-package/action.yml` (Publish-Befehle `dotnet publish -r win-x64/linux-x64 --self-contained true -p:Version=...`, ZIP-Erzeugung, `release-metadata.json` per `jq`, `update.json` mit SHA-256/Größe/URL je Asset)
- `.github/workflows/release.yml` (Auflösung über `scripts/resolve-release-version.mjs`, Reparaturpfad `release_action == 'upload-existing'` mit Tag-Checkout und Wiederherstellung des Toolings aus dem auslösenden Commit via `git checkout <sha> -- .github/actions`)
- `scripts/resolve-release-version.mjs` (Erwartete-Asset-Liste, Klassifizierung automatisch/manuell/Reparatur)
- `.github/workflows/staging-ci.yml` (Pre-Release-Job, Abdeckungsbericht mit ReportGenerator `5.6.3`, Coverage-Schwelle)
- `.github/workflows/pr-staging-ci.yml` (Pflicht-Jobs: Formatprüfung, Sicherheitsprüfung, statische Analyse, Testbuild, reguläre Tests mit Abdeckung, OS-Schnittstellentests — für den CI-äquivalenten lokalen Lauf)
- `.github/workflows/security-scan.yml` (`dotnet list package --vulnerable`, Secret-Scan)
- `.github/workflows/review-nuget-weekly.yml` (wöchentliche Paketprüfung)
- `release.config.js` / semantic-release-Pipeline (nur soweit für das Verständnis der Asset-Liste nötig)

**Anwendung (verifiziert, nicht geändert, sofern keine Abweichung auftritt):**
- `VideoWebPlayer/Extensions/AutoUpdateExtensions.cs` (`builder.AddVideoWebPlayerAutoUpdate()`)
- `msTools.Updater` (Datei-Referenz unter `lib/msTools.Updater/`), `msTools.Backup` (Update-Datensicherung, `release-metadata.json`-Auswertung über `ReleaseMetadataInstalledVersionProvider`)
- Tabelle `UpdateSettings` und Admin-Oberfläche `/admin/updates` (nur relevant für Verständnis des Update-Ablaufs)
- Native Abhängigkeiten: `SQLitePCLRaw.lib.e_sqlite3`, `SkiaSharp`, `SkiaSharp.NativeAssets.Linux.NoDependencies` in `VideoWebPlayer.csproj`

**Werkzeuge:**
- `tools/SecretScan` (Secret-Scan, auf `net11.0`)
- `dotnet-reportgenerator-globaltool` `5.6.3` (Abdeckungsbericht, muss allein mit .NET 11 laufen)

**Tests:**
- Volle bestehende Testsuite (`VideoWebPlayer.Tests`); keine neuen fachlichen Tests im engeren Sinn, aber Nachweise/Belege des Verifikationsablaufs im Abnahmebericht
- Bekannt instabile Tests (Wiederholung nach Repository-Regel, ehrliche Berichterstattung)

**Dokumentation:**
- `docs/RELEASE_NOTES.md` (einschließlich Abschnitt „Nach der Migration zu beobachten" mit den drei nachgelagerten Punkten, siehe Offene Fragen)
- `docs/GUIDE_Installation.md`, `docs/INSTALL_Server.md`, `docs/help/` (Installations-/Betriebsdokumentation, .NET-11-Laufzeitbezug)
- `README.md` bei Bedarf
- Lizenzprüfungsbericht im Format der bisherigen `license-check.md`

## Implementierungsansatz

- **Vorgehen:** Verifikation vor Änderung. Zuerst werden die Befehlsfolgen der Workflows und der Build-Aktion lokal mit SDK `11.0.101` nachgestellt und jedes Ergebnis mit Befehl, Exit-Code und Beleg festgehalten. Nur bei Abweichungen wird geändert — in eigenen, benannten Commits (Präfix `step:` bei unfertigen Zwischenständen).
- **Paketbau:** Exakt die `dotnet-publish`-Befehle aus `.github/actions/build-and-package/action.yml` für `win-x64` und `linux-x64` ausführen; anschließend Prüfung der Publish-Ausgaben auf native Bibliotheken (z. B. `e_sqlite3.dll`/`libe_sqlite3.so`, `libSkiaSharp` je RID). Die `jq`-/`zip`-/`sha256sum`-basierten Schritte für `release-metadata.json`, ZIPs und `update.json` werden entsprechend nachgestellt (Windows-Umgebung: gleichwertige Werkzeuge oder Git Bash, Abweichungen dokumentiert); Formatprüfung der JSON-Artefakte gegen das Rezepte-Schema, das `msTools.Updater` erwartet.
- **Lauffähigkeitsnachweis Windows:** Windows-Paket in sauberem Verzeichnis entpacken, starten, Datenbankanlage und Migrationen abwarten, Anmeldung durchführen, eine Bilderzeugung auslösen (SkiaSharp-Pfad). Beleg über Logs/Bildschirmfotos oder reproduzierbare Schrittfolge im Abnahmebericht.
- **Update-Pfad:** Letztes .NET-10-Release-Tag ermitteln (Git-Tags vor der Migration), dessen Windows-Paket installieren und mit Daten befüllen, Update auf das neue .NET-11-Paket durchführen (Updater-Mechanismus oder die dokumentierte manuelle Installationsfolge, je nachdem, was lokal ohne produktiven Release nachstellbar ist), Datenbestand prüfen, Sicherung mit der neuen Version wiederherstellen. Jeder Teilschritt einzeln belegt.
- **Reparaturpfad:** Für das letzte .NET-10-Tag: Tag-Checkout wie im Workflow (`git checkout --detach <tag>`), Tooling aus dem aktuellen Stand wiederherstellen (`git checkout <sha> -- .github/actions`), Paketbau mit 11er-SDK ausführen. Belegt damit zugleich, dass Tags ohne `.github/actions` im Baum (vor `v1.12.1-rc.1` laut Workflow-Kommentar) behandelt werden können.
- **Abdeckungsbericht:** ReportGenerator `5.6.3` installieren und auf vorhandene Cobertura-Ergebnisse anwenden; nachweisen, dass keine .NET-10-Laufzeit dafür erforderlich ist (nur installierte 11er-Laufzeit).
- **Prüfungen:** `dotnet list package --vulnerable` (inkl. transitiver Abhängigkeiten, wie in der CI), Secret-Scan über `tools/SecretScan`, Lizenzprüfung aller Abhängigkeiten des Endstands im Format der bisherigen `license-check.md` (Lizenzangaben aus `.nuspec`/NuGet-Cache bzw. `lib/packages/` selbst lesen, nicht behaupten), Befehlsfolgen von `review-nuget-weekly.yml` lokal nachstellen. Abweichungen beheben und dokumentieren.
- **CI-äquivalenter Lauf:** Pflicht-Jobs der PR-CI (`pr-staging-ci.yml`) lokal nachstellen und belegen; instabile Tests einzeln mehrfach wiederholen.
- **Abhängigkeiten zwischen Schritten:** Schritte 1–5 der .NET-11-Migration sind Voraussetzung (SDK-Festlegung, TFM/Pakete, EF-Core/Backup u. a. gemäß `docs/projects/task/`). Dieser Schritt ändert keine Produktivfunktionen; Kollisionen mit anderen Schritten sind nicht zu erwarten, der Bearbeiter-Eintrag in `handover.md` ist dennoch verbindlich.
- **Nachgelagerte Nachweise:** Die drei ausgeklammerten Punkte (Linux-Paket-Start aus dem RC-Pre-Release, echtes Auto-Update auf das RC-Pre-Release, Auswertung der Remote-CI-Läufe nach `staging`) werden nicht ausgeführt, sondern als Abschnitt „Nach der Migration zu beobachten" dokumentiert (Zuständigkeit siehe Offene Fragen).

## Konfiguration

Keine neue. Die Umstellung ist eine Build-/Release-Konfiguration ohne fachliche Einstellungsebene. Bestehende Konfigurationen (`AutoUpdateOptions`, `UpdateSettings`, `appsettings.json`-Initialwerte) bleiben unverändert.

## Offene Fragen

1. **Zuständigkeit für die Release Notes:** Die Scope-Klärung ordnet die Dokumentation des Abschnitts „Nach der Migration zu beobachten" dem Anwender/PR-Prozess zu („nicht dieser Schritt"), während die Abnahmekriterien verlangen, dass die Release Notes diesen Abschnitt mit den drei Punkten enthalten. Naheliegende Lesart: Dieser Schritt pflegt den Abschnitt in `docs/RELEASE_NOTES.md` ein (mit genau den drei Punkten), die nachgelagerte Beobachtung und ggf. Ergänzung nach dem staging-PR liegt dann beim Anwender/PR-Prozess. Abweichende Lesart vor Umsetzung klären.
2. **Letztes .NET-10-Release:** Welches Tag ist das letzte vor der Migration veröffentlichte .NET-10-Release, und liegt dessen `release-win-x64.zip` als GitHub-Release-Asset noch vor (Download für den Update-Nachweis) oder muss es über den Reparaturpfad aus dem Tag neu gebaut werden? Beide Varianten sind im Scope abgedeckt, die konkrete Auswahl ist zu Beginn zu ermitteln und im Bericht festzuhalten.
3. **Update-Nachweis ohne produktiven Release:** Das echte Auto-Update gegen GitHub-Release-Assets ist ausgeklammert. Welche lokale Nachstellungsform gilt als ausreichender Beleg — der vom Updater ausgelöste Installationspfad mit lokal bereitgestelltem Paket/Manifest oder die dokumentierte manuelle Update-Installationsfolge (Sicherung, Ersetzen der Installation, Wiederherstellung)? Vorschlag: der dem produktiven Ablauf nächstliegende lokal mögliche Weg, Abweichungen explizit benennen.
4. **Lokale Werkzeugäquivalente:** Die Paketierungsschritte nutzen `jq`, `zip`, `sha256sum`, `stat` (Linux-Runner). Welche lokalen Äquivalente unter Windows/Git Bash gelten als „dieselben Befehle wie in der gemeinsamen Build-Aktion" — wörtlich gleiche Befehle in Git Bash oder funktional gleiche Werkzeuge mit dokumentierter Abweichung?
5. **Linux-Paket-Prüftiefe:** Der Start des Linux-Pakets ist ausgeklammert. Genügt für diesen Schritt der statische Nachweis (Paket existiert, native Linux-Bibliotheken `libe_sqlite3.so`/`libSkiaSharp.so` enthalten, Manifeste korrekt) oder ist ein Start in einer lokal verfügbaren Linux-Umgebung (z. B. WSL, falls vorhanden) zusätzlich erwünscht, ohne dass er Abnahmekriterium wird?
6. **Umfang der Lizenzprüfung „des Endstands":** Alle Abhängigkeiten der Solution im Endstand (nicht nur die im Schritt geänderten) einschließlich transitiver, oder der bisherige Umfang der schrittwiesen `license-check.md` (direkte Abhängigkeiten, transitive nur bei deklarierter Festlegung) auf den Endstand angewendet?
