# Anforderung: Build-Umgebung auf das .NET-11-SDK festlegen

### Fachliche Zusammenfassung

Die Solution `VideoPlayer.sln` wird lokal und in allen automatisierten Abläufen (PR-CI, Staging-CI, Release, Sicherheitsprüfung, Build-Aktion) einheitlich mit der neuesten stabilen `11.0.x`-SDK-Linie gebaut. Die SDK-Festlegung erfolgt zentral über eine neu anzulegende `global.json` im Repository-Wurzelverzeichnis. Die Zielframeworks (`net10.0`) und Paketversionen bleiben unverändert; die CI-Einrichtungen stellen zusätzlich, soweit für den Übergang nötig, die .NET-10-Laufzeit bereit. Neue Analysator- und NuGet-Audit-Befunde des 11er-SDK, die das Gate der statischen Analyse brechen, werden behoben, ohne die Ausnahmeliste zu erweitern. Entwicklerhinweise (Pre-Push-Hook, Build-Aktion, README, Installationsleitfaden) und die Release Notes nennen das .NET-11-SDK.

### Fachlicher Scope

- **Verarbeitungseinheit:** Ein Build-, Test- oder Publish-Lauf der Solution `VideoPlayer.sln` (lokal oder in einem CI-Job) mit dem über `global.json` und die Setup-Schritte festgelegten SDK.
- **Auslösende Ereignisse:**
  - Lokal: `dotnet build` / `dotnet test` durch Entwickler; `git push` über den Pre-Push-Hook (`.githooks/pre-push`).
  - CI: Pull Request nach `staging` (`pr-staging-ci.yml`), Push auf `staging` (`staging-ci.yml`), Release (`release.yml`, inkl. Aufruf der Build-Aktion), wöchentliche Sicherheitsprüfung (`security-scan.yml`) und die gemeinsam genutzte Sicherheits-Aktion (`.github/actions/security-scan`).
- **Erwartete Wirkung:**
  - Alle Builds, Tests und Publish-Läufe verwenden ausschließlich die 11.0.x-SDK-Linie. Kein Build nutzt ein 10er-SDK.
  - Tests und Werkzeuge, die auf `net10.0` zielen, laufen mit der bereitgestellten .NET-10-Laufzeit.
  - Entwickler erhalten bei fehlendem SDK den Hinweis auf .NET 11.
  - Release Notes dokumentieren die Umstellung.
  - Für Anwender und den ausgelieferten Build ergibt sich keine fachliche Änderung (Badge und Laufzeitangaben der Anwendung bleiben bis zum Zielframework-Wechsel unverändert).
- **Umgang mit fehlenden Objekten:**
  - `global.json` (SDK-Festlegung auf `11.0.x`): **erzeugen** (existiert im Repository derzeit nicht).
  - .NET-10-Laufzeit in den CI-Setup-Schritten: **zusätzlich bereitstellen** (als reine Laufzeit oder als zusätzlicher 10er-Eintrag in derselben Einrichtung), mit Kennzeichnung als Übergangslösung; Entfernung erfolgt im späteren Zielframework-Schritt.
  - Build-Artefakte der 11er-SDK-Linie: werden bei jedem Lauf neu erzeugt, keine Wiederverwendung über Läufe hinweg.
- **Scope-Ausschlüsse:**
  - Kein Wechsel des Zielframeworks von `net10.0` auf `net11.0` in Projekten (`VideoWebPlayer`, `VideoWebPlayer.Client`, `VideoWebPlayer.Tests`, `tools/*`).
  - Keine Anhebung von Paketversionen (NuGet-Hauptversionen).
  - Kein Entfernen der übergangsweisen .NET-10-Laufzeit.
  - Keine inhaltliche Breaking-Change-Analyse des SDK und der Laufzeit.
  - Keine Erweiterung, Änderung oder Kürzung der Ausnahmeliste `WarningsNotAsErrors` (NU1903, CS8601, CS8602, CS8603, CS8604, CS8618, CS8620, CS8629, CS0436, CS0414, BL0008).
  - Keine pauschale Unterdrückung neuer Befunde (kein globales `NoWarn`, kein `SuppressMessage`-Massenabschalten, keine NuGet-Audit-Ausnahme).
  - Keine Deaktivierung oder Abschwächung von Tests, auch nicht der drei bekannt instabilen E2E-Tests.
  - Kein Lauf der CI auf den Linux-Runnern als Teil der Abnahme (erfolgt nach Abschluss des Gesamtprojekts mit dem PR des Projekt-Branches nach `staging`).
  - Keine Änderung des Badge in der README (Zeile 7) und keine Änderung der Laufzeitangaben der Anwendung.
  - Keine Änderung am Zielserver-Leitfaden (`docs/INSTALL_Server.md`): Der Zielserver benötigt laut Dokument kein SDK.

### Betroffene Klassen und Komponenten

- **Datenmodellklassen:** keine.
- **Logikklassen / Services:** keine Anwendungsklassen. Projektdateien: keine Änderung an `TargetFramework` oder `PackageReference`. Änderungen an Code nur dort, wo neue Analysator- oder NuGet-Audit-Befunde des 11er-SDK als Fehler im Gate der statischen Analyse auftreten (Stellen erst nach dem ersten Build bekannt).
- **Interfaces:** keine.
- **Enums:** keine.
- **UI-Komponenten / Controller:** keine.
- **Konfiguration (neu):**
  - `global.json` im Repository-Wurzelverzeichnis (SDK-Festlegung `11.0.x`, Rollforward-Regel offen, siehe Offene Fragen).
- **CI-Workflows (`.github/workflows/`):**
  - `pr-staging-ci.yml`: drei Setup-Stellen mit `dotnet-version: '10.0.x'` (Zeilen 75–78, 124–127, 204–207). Gate 3 (Static analysis, Zeile 111) mit unveränderter `WarningsNotAsErrors`-Liste.
  - `staging-ci.yml`: drei Setup-Stellen mit `dotnet-version: '10.0.x'` (Zeilen 69–72, 104 ff. und weitere).
  - `release.yml`: eine Setup-Stelle (Zeilen 36–39).
  - `security-scan.yml`: eine Setup-Stelle (Zeilen 29–32).
  - `review-nuget-weekly.yml`, `review-architecture-security.yml`, `review-compliance-yearly.yml`: keine eigene SDK-Einrichtung und kein `dotnet`-Aufruf; prüfen, dass nichts Hart codiertes auf .NET 10 verweist (Befund der Bestandsaufnahme: keine 10er-Angaben gefunden).
- **Gemeinsam genutzte Aktionen (`.github/actions/`):**
  - `build-and-package/action.yml`: Beschreibung (Zeile 3, „Provisions the .NET 10 SDK“) und Setup-Schritt (Zeilen 23–26, `10.0.x`) auf 11 umstellen; Publish-Befehle (`--framework`/Runtime-Identifier) mit dem neuen SDK prüfen.
  - `security-scan/action.yml`: kein eigenes SDK-Setup; verwendet das Aufrufer-SDK (`dotnet list ... package --vulnerable`). Keine Änderung der Aktion selbst erwartet, nur Prüfung der Wirkung mit 11.0.x.
  - `create-review-issue/`: keine .NET-Angaben gefunden.
- **Hook:** `.githooks/pre-push` (Zeile 56): Fehlermeldung „Install the .NET 10 SDK …“ auf .NET 11 aktualisieren.
- **Dokumentation:**
  - `README.md`: Zeile 56 (Entwicklungsvoraussetzungen „.NET 10 SDK“) auf .NET 11 SDK. Badge Zeile 7 bleibt unverändert.
  - `docs/GUIDE_Installation.md`: Zeile 12 („.NET 10 SDK.“) auf .NET 11 SDK.
  - `docs/RELEASE_NOTES.md`: Eintrag zur SDK-Umstellung ergänzen.
  - `docs/help/`: nur prüfen, ob dort SDK-Angaben stehen; Anpassung nur bei Bedarf.
- **Tests:** keine neuen fachlichen Tests. Abnahme über Build-, Test- und Befehlsläufe der Pflicht-Jobs lokal; Syntaxprüfung der Workflow-Dateien (Werkzeug offen).

### Implementierungsansatz

- **Events / Hooks / Erweiterungspunkte:** Keine Anwendungs-Events betroffen. Relevante Erweiterungspunkte sind:
  - `global.json` als SDK-Auswahl für alle `dotnet`-Aufrufe im Repository (lokal und in CI),
  - die Setup-Einträge von `actions/setup-dotnet@v6` (`dotnet-version`, Mehrfacheinträge möglich),
  - die gemeinsame Build-Aktion `build-and-package`,
  - das Gate 3 der statischen Analyse (`TreatWarningsAsErrors` mit fester Ausnahmeliste).
- **Verfügbarkeit belegen (Vorbedingung):** Vor der Festlegung ist die gewählte 11.0.x-Version im offiziellen .NET-Release-Verzeichnis (Release-Index unter `builds.dotnet.microsoft.com`, aus dem `actions/setup-dotnet` seine Versionen bezieht) nachzuweisen; zusätzlich ist zu belegen, dass die in den Workflows verwendete Setup-Aktion (`@v6`) diese Version auflösen kann. Der Beleg (URL, Version, Datum) gehört in den Abnahmebericht.
- **Neue Klassen / Erweiterungen / Interfaces:** keine.
- **Abhängigkeiten:**
  - Die 10er-Laufzeit wird nur für Tests und Werkzeuge benötigt, die auf `net10.0` zielen (Testprojekt, `tools/*`, Anwendung zur Laufzeit).
  - Die Installation eines 10er-SDK neben dem 11er-SDK darf nicht dazu führen, dass gebaut wird. Dies ist über `global.json` (Pin und Rollforward-Regel) sicherzustellen und lokal zu belegen.
  - Der Neuaufbau mit dem 11er-SDK kann neue Befunde auslösen (Analysatoren, NuGet-Audit). Diese sind im Gate 3 (`TreatWarningsAsErrors=true`) zu beheben, andere Befunde zu benennen.
  - `dotnet format --verify-no-changes --severity error` (Gate 1), `dotnet list package --vulnerable` (Gate 2), `dotnet tool install dotnet-reportgenerator-globaltool --version 5.5.11` und `playwright.ps1 install` laufen mit dem neuen SDK; Verhalten ist lokal zu prüfen.
- **Lokale Nachstellung der CI:** Die Befehlsfolgen der Pflicht-Jobs (Formatprüfung, Sicherheitsprüfung, statische Analyse mit Ausnahmeliste, Testbuild, reguläre Tests mit Abdeckungsbericht und -schwelle, OS-Schnittstellentests mit Browserinstallation) und die Publish-Befehle der Build-Aktion werden mit dem festgelegten SDK ausgeführt; Befehle, Exit-Codes und Ergebnisse werden protokolliert. Die Umgebung ist Windows; Abweichungen (z. B. Browserinstallation ohne Linux-Systempakete) sind im Bericht zu benennen.

### Konfiguration

Keine fachliche Konfiguration (keine Anwendungseinstellungen, keine benutzerspezifische oder datensatzbezogene Einstellung).

Technische Konfiguration auf Repository- bzw. CI-Ebene:

- SDK-Festlegung: repositoryweit in `global.json`.
- .NET-10-Laufzeit: CI-Workflow-Ebene (Setup-Schritte), als Übergangslösung gekennzeichnet und mit dem Zielframework-Wechsel zu entfernen.

### Offene Fragen

1. **Konkrete Patchversion und Rollforward-Regel:** Welche 11.0.x-Version ist zum Umsetzungszeitpunkt die neueste stabile (Stichtag und Belegquelle festhalten)? Soll `global.json` exakt pinnen oder mit einer Rollforward-Regel (z. B. innerhalb der 11.0-Feature-Linie) arbeiten? Vorschlag: Entscheidung bei der Umsetzung nach Prüfung des Release-Verzeichnisses dokumentieren.
2. **Form der 10er-Laufzeit:** Soll die Laufzeit über einen zusätzlichen `10.0.x`-Eintrag in `actions/setup-dotnet` (installiert dann auch ein 10er-SDK, das durch `global.json` nicht zum Bauen verwendet wird) oder über eine reine Laufzeitinstallation erfolgen, falls die Setup-Aktion das unterstützt? Die Anforderung erlaubt beides, verlangt aber „kein Build mit einem 10er-SDK“. Bitte bestätigen, dass ein installiertes, nicht genutztes 10er-SDK zulässig ist.
3. **Ausnahmeliste:** Bestätigen, dass die `WarningsNotAsErrors`-Liste in `pr-staging-ci.yml` und `staging-ci.yml` exakt unverändert bleibt, auch wenn das 11er-SDK Befunde in anderen Kategorien erzeugt (diese werden dann im Code behoben).
4. **Lokaler Browser-Schritt:** Der OS-Schnittstellen-Job installiert Chromium mit `--with-deps` (Linux-Systempakete). Auf Windows ist lokal nur die Browserinstallation ohne Systempakete möglich. Bestätigen, dass dieser Unterschied im Bericht als Abweichung genannt wird.
5. **Pre-Push-Hook:** Annahme: Es wird nur die Fehlermeldung-Zeile angepasst, keine neue Versionsprüfung. Bitte bestätigen.
6. **Weekly-Workflows ohne SDK:** Annahme: `review-nuget-weekly.yml` und die übrigen `review-*`-Workflows enthalten keine .NET-10-Angaben und benötigen keine Änderung. Bitte bestätigen, falls dort eine andere Erwartung besteht.
