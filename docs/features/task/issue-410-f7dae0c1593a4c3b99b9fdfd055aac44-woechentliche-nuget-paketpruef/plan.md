# Umsetzungsplan: Wöchentliche NuGet-Paketprüfung (Issue #410)

## Übersicht

Durchführung des wöchentlichen NuGet-Prüfzyklus auf dem Prüfstand `staging`-Spitze `59dee0a` (Zielbranch des PR: `staging`). Kern der Umsetzung ist die Beseitigung der vier vorhandenen Vulnerability-Befunde durch das Microsoft-Zugpaket-Update auf die net10-Patchlinie **10.0.16** (alle vier Advisories sind dort nachweislich gepatcht), ergänzt um eine kohärente Gruppe kleiner Third-Party-/Testinfrastruktur-Updates in einem Sammel-PR. Major-Upgrades in die .NET-11-Linie, Major-Sprünge bei Serilog/SharpCompress und die internen Pre-release-Pakete `msTools.*` werden nicht umgesetzt, sondern begründet zurückgestellt bzw. eskaliert. Es gibt keine UI- oder Verhaltensänderung.

## Scope-Klärung

| Feld | Festlegung |
|------|------------|
| Verarbeitungseinheit | Ein vollständiger NuGet-Prüfzyklus für den Stand `staging`-Spitze `59dee0a` über alle sechs Projekte der `VideoPlayer.sln` inkl. lokalem Feed `lib/packages` |
| Auslösende Ereignisse | Automatisch erzeugtes Issue #410 (wöchentlicher Prüfzyklus aus `review-nuget-weekly.yml`) |
| Erwartete Wirkung | Ein PR gegen `staging` mit begründeten, versionsdokumentierten Paketaktualisierungen; der Vulnerability-Scan (Gate 2 der PR-CI) ist auf dem PR-Stand wieder grün; zurückgestellte Empfehlungen sind einzeln dokumentiert |
| Umgang mit fehlenden Objekten | Scan-Artefakt `vulnerable-packages-scan` der CI bezieht sich auf `main`, nicht auf den Prüfstand → maßgeblich ist der lokale Scan auf dem Prüfstand (bereits in der Bestandsaufnahme dokumentiert, Abweichung vermerkt). Interner Kompatibilitätsnachweis für `msTools.Backup`/`msTools.Updater` fehlt → **kein Update** dieser Pakete (Festlegung des Auftrags). Branch-Klärung `main`/`staging` entfällt: Zielbranch `staging` ist verbindlich vorgegeben, `staging` läuft `main` nur voraus, nicht auseinander. |

### Scope-Ausschlüsse

| # | Einschränkung / Ausschluss | Begründung | Status |
|---|----------------------------|------------|--------|
| 1 | Kein Upgrade der Microsoft-Zugpakete in die 11.x-Linie (obwohl 11.0.1 neuer ist) | Projekt zielt auf `net10.0`, CI pinnt SDK 10.0.x; die 11.x-Linie ist die .NET-11-Hauptversionslinie und verbindlich als nicht unbedenklich eingestuft (Auftrags-Leitplanke) | bestätigt (Auftragsvorgabe, 2026-12-19) |
| 2 | Keine Major-Upgrades bei `Serilog.AspNetCore`/`Serilog.Settings.Configuration` (10.x → 11.x) und `Serilog.Sinks.File` (7.0.0 → 8.0.0) | Major-Sprung ohne vorherige Lizenz-/Breaking-Change-/CI-Prüfung ist durch den Auftrag ausgeschlossen; die 11.x-Linie folgt zudem der .NET-11-Kopplung | bestätigt (Auftragsvorgabe, 2026-12-19) |
| 3 | Kein Update von `msTools.Backup` 1.1.0-RC.4 und `msTools.Updater` 0.11.0-rc.6 | Kein belegbarer Kompatibilitäts-/Freigabenachweis vorhanden; beide Pakete existieren nur im lokalen Feed | bestätigt (Auftragsvorgabe, 2026-12-19) |
| 4 | Kein Update von `SharpCompress` 0.50.12 → 1.0.0 | Versionswechsel 0.x → 1.0 mit nicht verifiziertem Breaking-Change-Umfang; kein Security-Druck vorhanden → zurückgestellt statt umgesetzt | bestätigt (Auftragsvorgabe, 2026-12-19) |
| 5 | Keine Änderung an `security-scan.yml`, `.github/actions/security-scan`, `review-nuget-weekly.yml` oder sonstiger CI-Infrastruktur | Expliziter Scope-Ausschluss der Anforderung | bestätigt (requirement.md) |
| 6 | Keine UI-, Datenmodell- oder Verhaltensänderung; keine EF-Migration | Reine Paketpflege; EF-Patch 10.0.15 → 10.0.16 ändert das Modell nicht (Patchlinie, verifiziert im Umsetzungsschritt) | bestätigt (requirement.md) |

## Designentscheidungen

| Komponente / Bereich | Gewählter Ansatz | Begründung |
|----------------------|-----------------|------------|
| PR-Struktur | Ein Sammel-PR gegen `staging` mit zwei fachlich getrennten Commit-Gruppen: (A) Security-relevantes Microsoft-Zugpaket 10.0.15 → 10.0.16, (B) kleine Third-Party-/Testinfrastruktur-Updates | Auftrag erlaubt Sammel-PR bei fachlicher Kohärenz; alle Updates sind Patch/Minor ohne bekannte Breaking Changes und ohne Wechselwirkungen. Gruppe A ist zwingend (Security-Gate), Gruppe B ist niedrigriskant und einzeln im PR-Body begründet. Stark divergierende Updates (SkiaSharp nativ) erhalten eigenen Commit mit eigenständiger Release-Build-Verifikation und klarem Revert-Pfad. |
| Korrektur transitiv vulnerabler Pakete | Primär über das Hochziehen der direkten 10.0.15-Referenzen auf 10.0.16; falls `Microsoft.Bcl.Cryptography` (10.0.2) oder `Microsoft.Extensions.Validation` (10.0.13) danach weiterhin in vulnerabler Version auflösen, direkte Referenz auf 10.0.16 im betroffenen Projekt als Transitive-Pin ergänzen | NuGet-Auflösung zieht transitiv nicht automatisch auf Patchhöhe, wenn keine direkte Kante besteht; der verbindliche Nachweis ist der erneute `--vulnerable`-Scan mit null Befunden. |
| Verbleib auf 10.0.x statt 11.x für Microsoft-Pakete | Patchlinie 10.0.16 | Alle vier Advisories (GHSA-47j5-f64q-w7xc, GHSA-jhxf-6qff-p2jg, GHSA-fq9x-gv3c-8fxr, GHSA-rqwp-67g9-2w53) sind laut GitHub Advisory Database jeweils mit `first_patched_version: 10.0.16` für die 10.x-Linie gepatcht — die Sicherheitsziele sind ohne Major-Risiko erreichbar. |
| Testverifikation / `Microsoft.Playwright`-Update | Voller ungefilterter Lauf der zentralen Testsuite als verbindlicher Nachweis; `Microsoft.Playwright` 1.66.1 bleibt in der Umsetzung | Anforderung (Implementierungsansatz) und AGENTS.md-DoD verlangen die vollständige zentrale Testsuite. Die Bestandsaufnahme belegt, dass die Browser-E2E-Tests lokal prinzipiell ausführbar sind (echte Browser-Assertions liefen im Baseline-Volllauf) — der Volltest ist damit ausführbar, wenn auch langsam (>13 Minuten). Da der Volltest die einzige Konsumentin des Playwright-Pakets einschließt, ist der Nachweis des Playwright-Updates verantwortbar; die Entfernung/Zurückstellung des Playwright-Updates greift nur im strukturellen Blockerfall (Schritt 5, Punkt 4). |
| `SkiaSharp`-Paar | Versionsgleiche Aktualisierung beider Pakete (`SkiaSharp` + `SkiaSharp.NativeAssets.Linux.NoDependencies`) in einem Commit, mit Release-Build- und Verpackungs-Verifikation; bei Bruch: Revert dieses einen Commits und Dokumentation als zurückgestellt | Native Assets sind release-/CI-sensibel (AGENTS.md-Hinweis); Paarkohärenz ist Pflicht, sonst drohen Native-Asset-Mismatches. |

## Programmabläufe

### Prüf- und Umsetzungsablauf des Paketzyklus

1. `git`-Stand verifizieren (Branch = staging-Spitze), `dotnet restore VideoPlayer.sln`.
2. Ausgangsbefund festhalten: `dotnet list VideoPlayer.sln package --vulnerable --include-transitive` (vier Befunde, bereits in der Bestandsaufnahme belegt) — dient als Vorher-Nachweis.
3. **Gruppe A (Security):** In `VideoWebPlayer/VideoWebPlayer.csproj` die sechs Microsoft-Referenzen 10.0.15 → 10.0.16 (`Microsoft.AspNetCore.Authentication.JwtBearer`, `Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore`, `Microsoft.AspNetCore.Identity.EntityFrameworkCore`, `Microsoft.EntityFrameworkCore.Design`, `Microsoft.EntityFrameworkCore.Sqlite`, `Microsoft.EntityFrameworkCore.Tools`); in `VideoWebPlayer.Client/VideoWebPlayer.Client.csproj` die drei `Microsoft.Extensions.*` 10.0.15 → 10.0.16; in `VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` `Microsoft.AspNetCore.Mvc.Testing`, `Microsoft.EntityFrameworkCore.InMemory`, `Microsoft.EntityFrameworkCore.Sqlite`, `Microsoft.Extensions.Logging.Abstractions` 10.0.15 → 10.0.16.
4. Restore, dann `dotnet list VideoPlayer.sln package --vulnerable --include-transitive` erneut ausführen:
   - Sind alle vier Befunde weg → weiter.
   - Lösen `Microsoft.Bcl.Cryptography` ≤ 10.0.15 oder `Microsoft.Extensions.Validation` ≤ 10.0.15 weiterhin transitiv auf → direkte Referenz 10.0.16 als Transitive-Pin in `VideoWebPlayer.csproj` bzw. `VideoWebPlayer.Tests.csproj` ergänzen und Scan wiederholen. Das ist die festgelegte Eskalationsstufe innerhalb der Patchlinie, kein offener Punkt.
5. **Gruppe B (kleine Updates):** Vor jeder Anhebung paketbezogene Release-Notes-/Breaking-Change-Auswertung mit konkreter Quelle festhalten (Details siehe Umsetzungsschritt 4); dann: `Serilog.Sinks.Console` 6.1.1 → 6.1.2; `System.IdentityModel.Tokens.Jwt` 8.23.0 → 8.25.0; `QRCoder` 1.9.0 → 1.10.0; `Microsoft.NET.Test.Sdk` 18.12.0 → 18.13.0 (in beiden Testprojekten); `Microsoft.Playwright` 1.65.1 → 1.66.1; `SkiaSharp` + `SkiaSharp.NativeAssets.Linux.NoDependencies` 4.158.0 → 4.159.0 (eigener Commit).
6. Verifikation: `dotnet build VideoPlayer.sln` Debug und Release fehlerfrei; **voller ungefilterter Lauf** `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` vollständig durchlaufen lassen (verbindlicher Nachweis; einzelne E2E-/OS-Fehlschläge je mindestens zweimal gezielt wiederholen, Flake/Befund-Klassifikation und preexisting-Bewertung dokumentieren, kein Test deaktivieren oder abschwächen — Details und Blockerfall siehe Umsetzungsschritt 5); `dotnet test tools/MarkdownLinkCheck.Tests` grün; erneuter Vulnerability-Scan ohne Befunde; `dotnet format --verify-no-changes` unverändert sauber (keine Codeänderung erwartet).
7. EF-Verifikation: prüfen, dass `ApplicationDbContextModelSnapshot.cs` und die 87 Migrationen unverändert bleiben (Patch-Update erzeugt keine Migration; Soll-Zustand: keine neue Migration, keine Snapshot-Änderung).
8. PR gegen `staging` erstellen: Body-Tabelle mit Paket / alt / neu / Grund / Risiko / Quelle (je Paket konkrete Release-Notes-Quelle samt Versionsbereich) / Teststatus; separate Dokumentation der zurückgestellten Punkte inkl. Security-Relevanz und nächstem Schritt; `Closes #410` im Body.
9. PR-CI verfolgen (Fail-fast, kein blindes Warten): blockierende Gates **und** den nicht-blockierenden OS-Lane-Lauf auswerten; Fehlschläge einzeln als Flake/Befund bewerten und das Ergebnis inklusive Bewertung im PR dokumentieren; bei update-bedingten reproduzierbaren OS-Lane-Befunden Revert des Playwright-Commits und Zurückstellung.
10. `changes.log`-Eintrag nach etabliertem Duktus (vgl. xunit.v3-Eintrag vom 2026-12-09). Release Notes: kein Eintrag bzw. nur Infrastruktur-vermerk, da keine nutzerrelevante Änderung (Konvention aus inventory/dokumentation.md).

Beteiligte Komponenten: die sechs `.csproj`-Dateien, `NuGet.config` (nur lesend), CI-Gates `pr-staging-ci.yml` (Gate 2 Security-Scan als externer Nachweis).

## Neue Klassen

Keine.

## Änderungen an bestehenden Klassen

Keine — es wird kein C#-Code geändert. Geändert werden ausschließlich `PackageReference`-Versionsangaben in den `.csproj`-Dateien.

## Datenbankmigrationen

Keine. EF Core 10.0.15 → 10.0.16 ist ein Patch-Update ohne Modelländerung; der Snapshot bleibt unverändert. Verifikation im Umsetzungsschritt 7: Soll eine unerwartete Migration/Snapshot-Änderung nötig erscheinen, ist das ein Abbruchkriterium für Gruppe A und wird eskaliert statt implementiert.

## Validierungsregeln

Keine.

## Konfigurationsänderungen

Keine. Versionsänderungen stehen ausschließlich in den `.csproj`-Dateien; `NuGet.config` bleibt unverändert.

## Seiteneffekte und Risiken

- **CI-Security-Gate (positiver Zwangseffekt):** Ohne Gruppe A scheitert jeder PR gegen `staging` an Gate 2 (`security-scan`). Gruppe A ist damit nicht optional, sondern Voraussetzung für die Mergefähigkeit des Sammel-PRs selbst.
- **`Microsoft.IdentityModel.*`-Versionsmix:** `System.IdentityModel.Tokens.Jwt` 8.25.0 zieht die Familie (`Microsoft.IdentityModel.Tokens`, `Protocols` u. a.) auf ein konsistentes 8.25.0-Niveau und beseitigt den in der Bestandsaufnahme festgestellten Mix (Tokens.Jwt 8.23.0 vs. Protocols 8.19.2). Betroffener Laufzeitbereich: JWT/Geräte-Pairing/Token-Renewal — abgesichert durch die umfangreichen `ClientLibrary`- und Token-Tests in der deterministischen Lane.
- **`Microsoft.Playwright` 1.66.1:** Testseitig; Browserinstallation in der CI erfolgt versionsbezogen über `playwright.ps1`, daher kein Versionsskew. Risiko: vereinzelt geänderte Browser-Verhaltensweisen in der OS-/E2E-Lane. Mitigation: Der volle ungefilterte Testlauf (Schritt 5) schließt genau diese Lane als einzige Konsumentin des Pakets mit ein; zusätzlich wird der OS-Lane-CI-Lauf im PR ausgewertet (Schritt 7). Bei update-bedingten, reproduzierbaren Fehlschlägen: Revert des Playwright-Commits und Zurückstellung. Kein Produktivrisiko.
- **Laufzeitrisiko Volltest:** Der ungefilterte Volllauf dauert deutlich länger als 13 Minuten und lastet die Maschine aus (E2E-Tests sind lastabhängig flaky). Mitigation: Lauf vollständig durchlaufen lassen, kein paralleler Last erzeugender Betrieb während des Laufs, Flake-Wiederholungen einzeln und damit lastarm.
- **`SkiaSharp` 4.159.0 (nativ):** Release-Verpackung je RID (`release-win-x64`/`release-linux-x64`) ist betroffen. Risiko mittel; Mitigation: lokaler Release-Build als Mindestnachweis, CI-Release-Ergebnis als verbindlicher Nachweis, klar abgrenzbarer Revert-Commit.
- **`QRCoder` 1.10.0:** Minor-Update einer reinen Generierungsbibliothek (QR für Gerätekopplung); Risiko niedrig, keine nativen Assets.
- **Transitive Altlasten `System.Drawing.Common` 6.0.0 / `Microsoft.Win32.SystemEvents` 6.0.0:** bleiben unverändert; sie sind nicht Teil eines vulnerability-Befunds und werden im PR als Beobachtung (nicht als Maßnahme) dokumentiert.
- **Lizenzrisiken:** Alle umgesetzten Pakete sind etablierte MIT-/Apache-lizenzierte bzw. Microsoft-Pakete; keine kopyleft-pflichtige Lizenz absehbar. Endgültige Prüfung erfolgt in `/license-check`.
- **`dotnet list --outdated`-Infrastrukturproblem:** Solution-weiter Scan bricht mit `Sequence contains no matching element` ab (SDK-Fehler); die Versionsbewertung wurde deshalb direkt über die nuget.org-Flatcontainer-API geführt (Nachweise in diesem Plan). Keine Änderung am Werkzeug vorgesehen.

## Umsetzungsreihenfolge

1. **Ausgangsbefund sichern**
   - Voraussetzungen: Keine (bereits in der Bestandsaufnahme dokumentiert; erneute Ausführung als Vorher/Nachher-Nachweis).
   - Beschreibung: `dotnet restore`, Vulnerability-Scan auf dem unveränderten Stand, Logablage unter `docs/features/task/.../` bzw. PR-Anhang.

2. **Gruppe A: Microsoft-Zugpaket 10.0.15 → 10.0.16 in drei `.csproj`-Dateien**
   - Voraussetzungen: Vorliegen der Advisory-Festlegungen (in diesem Plan dokumentiert: alle vier Advisories patched in 10.0.16).
   - Beschreibung: Versionsanhebung der 13 Referenzen in `VideoWebPlayer.csproj` (6), `VideoWebPlayer.Client.csproj` (3), `VideoWebPlayer.Tests.csproj` (4). Eigener Commit („fix: …" mit Security-Bezug).

3. **Transitive Nachschärfung (bedingt)**
   - Voraussetzungen: Schritt 2 ausgeführt.
   - Beschreibung: Vulnerability-Scan; falls `Microsoft.Bcl.Cryptography`/`Microsoft.Extensions.Validation` weiterhin ≤ 10.0.15 auflösen, direkte Referenz 10.0.16 im jeweiligen Projekt ergänzen (Transitive-Pin), im selben Commit oder direkt folgendem Commit.

4. **Gruppe B: Kleine Third-Party-/Testinfrastruktur-Updates — mit paketbezogener Quellenauswertung vor jeder Anhebung**
   - Voraussetzungen: Schritt 2/3 grün verifiziert (Restore + Build), damit Fehler eindeutig zuordenbar sind.
   - Beschreibung: **Vor** der Anhebung jedes einzelnen Pakets ist dessen paketbezogene Auswertung konkret zu führen und festzuhalten: offizielle Release Notes bzw. Changelog des Pakets (GitHub-Releases/NuGet-Seite) für genau den übersprungenen Versionsbereich, Breaking-Change-Hinweise, Deprecation-Status. Die Auswertung wird je Paket mit konkreter Quelle (URL des Release-Notes-Eintrags/Changelog-Abschnitts und geprüftem Versionsbereich) in einer Arbeitsnotiz unter `docs/features/task/.../` abgelegt; sie bildet später den verbindlichen Inhalt der PR-Spalte „Quelle/Nachweis". Zeigt die Auswertung für ein Paket ein Breaking Change im relevanten Nutzungsbereich oder fehlt jede belastbare Quelle, wird genau dieses Paket aus dem Commit herausgenommen und stattdessen zurückgestellt dokumentiert — keine Versionserhöhung auf Vertrauensbasis. Danach: `Serilog.Sinks.Console` → 6.1.2, `System.IdentityModel.Tokens.Jwt` → 8.25.0, `QRCoder` → 1.10.0, `Microsoft.NET.Test.Sdk` → 18.13.0 (beide Testprojekte), `Microsoft.Playwright` → 1.66.1. Ein Commit. Anschließend separater Commit: `SkiaSharp`-Paar → 4.159.0.

5. **Verifikationslauf — verbindlich mit voller, ungefilterter zentraler Testsuite**
   - Voraussetzungen: Schritte 2–4 committed.
   - Beschreibung:
     1. Debug-Build und Release-Build der `VideoPlayer.sln` fehlerfrei.
     2. **Verbindlicher Nachweis: voller ungefilterter Lauf** `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` (ohne Category-Filter, entsprechend README und der Anforderungs-/AGENTS.md-Formulierung „vollständige zentrale Testsuite"). Dieser Lauf schließt die OS-/E2E-Tests mit echten Playwright-Browsern ein; er ist prinzipiell lokal ausführbar — die Bestandsaufnahme belegt, dass die Browser-E2E-Tests lokal echte Browser-Assertions ausführen (Playwright-Browser sind installiert und lauffähig). Laufzeitgroßordnung deutlich über 13 Minuten ist einzuplanen; der Lauf ist **nicht** abzubrechen, sondern vollständig durchlaufen zu lassen.
     3. **Flake-Vorgehen (verbindlich):** Einzelne Fehlschläge in E2E-/OS-Tests werden nicht als Gesamtfehlschlag gewertet, sondern gezielt **einzeln und mehrfach** (mindestens zwei Wiederholungsläufe des einzelnen Tests, gefiltert über `--filter` auf den Testnamen) wiederholt — unterstützend kann `scripts/Retry-FlakyTests.ps1` herangezogen werden. Ergebnis je Fehlschlag: konsistent reproduzierbar (= echter Befund, der der Umsetzung zuzuordnen oder als preexisting nachzuweisen ist) oder flake-artig (besteht im Wiederholungslauf). Jedes Ergebnis wird ehrlich im Verifikationsprotokoll und im PR dokumentiert, inklusive der Frage, ob der Fehlschlag bereits auf dem Ausgangsstand reproduzierbar ist (im Zweifel Gegenprobe auf dem unveränderten Stash-Stand bzw. `git stash`/`worktree` des Baseline-Commits `59dee0a`). **Kein Test wird deaktiviert, abgeschwächt oder übersprungen** (AGENTS.md-DoD). Ein konsistent reproduzierbarer Fehlschlag, der erst nach den Updates auftritt und nicht preexisting ist, ist ein Abbruchkriterium für das zugehörige Paket-Update (Revert des betroffenen Commits, Zurückstellung mit Grund) — nicht für den Gesamtlauf.
     4. **Strukturelle Nicht-Ausführbarkeit:** Sollte sich die OS-/E2E-Lane in der lokalen Umgebung tatsächlich strukturell nicht ausführen lassen (z. B. Browser-Installation grundsätzlich unmöglich — entgegen dem Bestandsaufnahme-Befund), ist das **kein stiller Erfolg**: Der Testnachweis gilt dann als nicht durchführbar, wird als Blocker dokumentiert, und das `Microsoft.Playwright`-Update 1.65.1 → 1.66.1 ist aus der Umsetzung zu entfernen und zurückzustellen (seine einzige Konsumentin wäre unverifiziert). Auf die CI als Ersatznachweis darf dabei nicht ausgewichen werden, solange ihr OS-Lane-Lauf `continue-on-error` und damit nicht verbindlich ist.
     5. `dotnet test tools/MarkdownLinkCheck.Tests` vollständig grün.
     6. Erneuter Vulnerability-Scan (Soll: null Befunde), Deprecated-Scan als Null-Befund-Nachweis, Prüfung auf unbeabsichtigte Snapshot-/Migrationsänderungen (`git status` auf `Migrations/`). Bei Release-Build-Bruch durch SkiaSharp: nur dessen Commit revertieren und SkiaSharp als zurückgestellt dokumentieren.

6. **Dokumentation und PR**
   - Voraussetzungen: Schritt 5 grün.
   - Beschreibung: `changes.log`-Eintrag; PR gegen `staging` mit Body-Tabelle (Paket/alt/neu/Grund/Risiko/Quelle/Teststatus). Die Spalte „Quelle/Nachweis" enthält **je Paket konkret** die in Schritt 4 ausgewertete Quelle: URL bzw. Bezeichnung des Release-Notes-/Changelog-Nachweises samt geprüftem Versionsbereich (keine Pauschalangaben wie „NuGet-Seite"). Zusätzlich Liste der zurückgestellten Empfehlungen (11.x-Linie, Serilog-Majors, SharpCompress 1.0.0, msTools.*) mit Security-Relevanz und nächstem Schritt je Eintrag; `Closes #410` im PR-Body. Kein Folge-Issue nötig, solange alle risikoreichen Punkte im PR nachvollziehbar zurückgestellt sind — die strategische 11.x-Bewertung ist ohnehin Gegenstand des nächsten Wochenzyklus bzw. eines separaten .NET-11-Migrationsvorhabens; falls im PR-Review gewünscht, wird dafür ein Folge-Issue angelegt.

7. **PR-CI-Auswertung inkl. OS-Lane**
   - Voraussetzungen: Schritt 6 abgeschlossen, PR geöffnet.
   - Beschreibung: Alle PR-Checks werden mit Fail-fast-Überwachung verfolgt (kein blindes Warten). Neben den blockierenden Gates (`static-checks` inkl. Security-Scan-Gate, `build-and-test` inkl. Coverage-Gate) wird ausdrücklich das Ergebnis des **OS-Lane-CI-Laufs** (`Category=OsInterface`, `continue-on-error`) ausgewertet — er ist der einzige CI-Nachweis, der das aktualisierte `Microsoft.Playwright` 1.66.1 mit versionsbezogen frisch installierten Browsern ausführt. Fehlschläge werden einzeln bewertet: Flake oder konsistenter Befund; bei Flakes dokumentierte Einzelwiederholung bzw. Bezugnahme auf die lokale Wiederholungsbewertung aus Schritt 5; bei konsistenten, update-bedingten Befunden Revert des Playwright-Commits und Zurückstellung. Das OS-Lane-Ergebnis inklusive dieser Bewertung wird im PR dokumentiert (auch dann, wenn die Lane grün ist).

## Tests

### Neue Tests

Keine neuen Testmethoden erforderlich — die Anforderung ist reine Paketpflege ohne Verhaltensänderung. Der Funktionsnachweis erfolgt über die bestehende Suite (2 581 deterministische Tests + 6 MarkdownLinkCheck-Tests) und den erneuten Vulnerability-Scan als Null-Befund-Nachweis.

### Betroffene bestehende Tests

Keine. Es ändern sich weder Signaturen noch Verhalten oder Datenstrukturen. Paketabhängige Testgruppen, die als Regressionsnachweis besonders relevant sind (keine Anpassung, nur Beobachtung): `ApplicationDbContextTests` (EF/SQLite), `ClientLibrary/VideoWebPlayerClientTests_*` (JWT/Renewal), `ApiToken*`/`DeviceTokenServiceTests` (IdentityModel), SkiaSharp-nahe Tests (`DemoMediaImageGeneratorTests` u. a.).

### E2E-Tests (primärer Funktionsnachweis)

Keine neuen E2E-Tests erforderlich. Begründung: Die Anforderung berührt keinen über UI oder Nutzeraktion erreichbaren Ablauf — es gibt keine neue, geänderte oder entfernte Benutzerinteraktion, keine sichtbare Verhaltensänderung und keinen neuen Benutzerfluss. Die **bestehenden** E2E-/OS-Tests sind jedoch als Regressionsnachweis verbindlich einzubeziehen: Da `Microsoft.Playwright` ausschließlich von dieser Lane konsumiert wird und die Anforderung (Implementierungsansatz) bzw. AGENTS.md-DoD die vollständige zentrale Testsuite verlangen, erfolgt der Nachweis über den vollen ungefilterten Lauf `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` (Umsetzungsschritt 5) samt Flake-Vorgehen und ergänzend die Auswertung des OS-Lane-CI-Laufs im PR (Umsetzungsschritt 7). Eine Reduktion auf die deterministische Lane wäre eine stille Verengung des geforderten Nachweises und ist kein zulässiger Planansatz.

Bestehende E2E-Tests müssen nicht angepasst werden: „Keine."

## Akzeptanzszenarien

| # | Szenario | Auslöser | Ausgangszustand | Schritte | Sichtbare Wirkung | Nachweis |
|---|----------|----------|------------------|----------|-------------------|----------|
| 1 | Happy Path: Security-Befunde beseitigt (vollständiger Systemablauf) | PR des Task-Branches gegen `staging` wird geöffnet | Prüfstand mit vier Vulnerability-Befunden; Scan-Artefakt der CI bezieht sich auf `main` und ist für den Prüfstand nicht verwertbar (Festlegung: lokaler Scan maßgeblich) | CI führt Gate 2 (`security-scan`) auf dem PR-Stand aus; zuvor lokaler Scan nach Umsetzung | `dotnet list package --vulnerable --include-transitive` zeigt **keine** vulnerablen Pakete mehr; Gate 2 des PR wird grün; die vier Advisories sind jeweils in der PR-Tabelle mit gepatchter Version 10.0.16 belegt | CI-Check `static-checks` grün + Scan-Log im PR (Artefakt `vulnerable-packages-pr`) |
| 2 | Build- und Testintegrität nach Updates (volle zentrale Testsuite) | Umsetzung der Commits | Deterministische Lane 2 581/0 grün auf dem Ausgangsstand; für die OS-/E2E-Lane liegt kein vollständiger Ausgangsnachweis vor — einmalig beobachtete E2E-Fehlschläge im abgebrochenen Baseline-Volllauf unter Volllast sind mögliche preexisting Flakes | Debug-Build, Release-Build, **voller ungefilterter Lauf** `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` vollständig durchlaufen lassen, MarkdownLinkCheck-Tests; einzelne E2E-/OS-Fehlschläge je mindestens zweimal gezielt wiederholt und als Flake oder reproduzierbarer Befund klassifiziert, im Zweifel Gegenprobe auf dem Baseline-Commit `59dee0a` | Beide Builds fehlerfrei; die deterministischen Tests vollständig grün; jeder E2E-/OS-Einzelfehlschlag dokumentiert mit Wiederholungsergebnis und preexisting-Bewertung; kein Test deaktiviert oder abgeschwächt; ein update-bedingter, reproduzierbarer Fehlschlag führt zum Revert des betroffenen Paket-Commits, nicht zur stillen Akzeptanz | Build-/Testlogs, TRX-Dateien inkl. Wiederholungsläufe; CI `build-and-test` inkl. 70-%-Coverage-Gate grün; Auswertung des OS-Lane-CI-Laufs im PR dokumentiert |
| 3 | Bedingte transitive Nachschärfung | Scan nach Schritt 2 zeigt weiterhin `Microsoft.Bcl.Cryptography` ≤ 10.0.15 oder `Microsoft.Extensions.Validation` ≤ 10.0.15 | Zustand nach Gruppe A ohne ausreichende transitive Auflösung | Direkte Referenz 10.0.16 im betroffenen Projekt ergänzen, Scan wiederholen | Scan ohne Befunde; die Pin-Referenz ist im PR mit Grund „transitive Pinning-Absicherung" begründet | Scan-Log vorher/nachher im PR |
| 4 | SkiaSharp-Release-Risiko (Warte-/Fehlerfall mit Wiederaufnahmeweg) | Release-Build oder CI-Verpackung bricht nach dem SkiaSharp-Commit | Zustand nach Gruppe B | Diagnose; Revert genau des SkiaSharp-Commits; übrige Updates bleiben bestehen | PR enthält alle Updates außer SkiaSharp; SkiaSharp 4.158.0 → 4.159.0 ist als zurückgestellt mit Grund und Build-Nachweis dokumentiert; der PR bleibt mergebar | Revert-Commit + Dokumentation im PR-Body |
| 5 | Zurückgestellte Empfehlungen nachvollziehbar | PR-Review / Issue #410 | Keine Freigabenachweise für msTools.*; 11.x-Linie verbindlich ausgeschlossen | Dokumentation im PR-Body | Je zurückgestelltem Paket/Gruppe: Grund, betroffene Version, Security-Relevanz (keine — für alle Zurückstellungen besteht aktuell kein ungelöster Security-Befund, da alle vier Advisories über 10.0.16 adressiert sind), empfohlener nächster Schritt (11.x strategische Bewertung bei .NET-11-Migration; msTools.* interner Freigabeprozess; Serilog/SharpCompress-Major separater Prüfzyklus) | PR-Body-Tabelle „Zurückgestellt" |

## Offene Punkte

Keine. Alle in `requirement.md` genannten offenen Fragen sind durch die verbindlichen Kontextentscheidungen des Auftrags geklärt und oben eingearbeitet: Security-Major-Upgrades nur innerhalb der net10-Patchlinie (hier ausreichend, da 10.0.16 alle Advisories patcht); keine Pre-release-Ersetzungen (msTools.* zurückgestellt); Sammel-PR zulässig; Prüfstand/Zielbranch `staging` festgelegt.

---

### Anhang: Konkrete Versionsfestlegungen (ermittelt über nuget.org-Flatcontainer-API und GitHub Advisory Database, 2026-12-19)

**Gruppe A — Security/Pflicht (Risiko niedrig, Patchlinie):**

| Paket | Alt | Neu | Grund |
|-------|-----|-----|-------|
| `Microsoft.AspNetCore.Identity.EntityFrameworkCore` | 10.0.15 | 10.0.16 | GHSA-47j5-f64q-w7xc (Moderate), patched 10.0.16 |
| `Microsoft.AspNetCore.Authentication.JwtBearer` | 10.0.15 | 10.0.16 | Zugpaket-Kohärenz mit Identity/EF |
| `Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore` | 10.0.15 | 10.0.16 | Zugpaket-Kohärenz |
| `Microsoft.EntityFrameworkCore.Design` / `.Sqlite` / `.Tools` / `.InMemory` | 10.0.15 | 10.0.16 | Zugpaket-Kohärenz (EF-Provider versionsgleich halten) |
| `Microsoft.Extensions.Logging.Abstractions` / `.Http` / `.Configuration.Abstractions` | 10.0.15 | 10.0.16 | Zugpaket-Kohärenz |
| `Microsoft.AspNetCore.Mvc.Testing` | 10.0.15 | 10.0.16 | Zugpaket-Kohärenz (Testinfrastruktur) |
| `Microsoft.Extensions.Identity.Core` (transitiv) | 10.0.15 | 10.0.16 | GHSA-47j5-f64q-w7xc + GHSA-fq9x-gv3c-8fxr (Moderate+High), patched 10.0.16 |
| `Microsoft.Extensions.Validation` (transitiv) | 10.0.13 | 10.0.16 | GHSA-rqwp-67g9-2w53 (High), patched 10.0.16 |
| `Microsoft.Bcl.Cryptography` (transitiv, ggf. Pin) | 10.0.2 | 10.0.16 | GHSA-jhxf-6qff-p2jg (High), patched 10.0.16 |

**Gruppe B — Klein, niedrigriskant (umsetzen):**

| Paket | Alt | Neu | Grund |
|-------|-----|-----|-------|
| `Serilog.Sinks.Console` | 6.1.1 | 6.1.2 | Patch (Bugfixes innerhalb der stabilen Linie) |
| `System.IdentityModel.Tokens.Jwt` | 8.23.0 | 8.25.0 | Minor; beseitigt zusätzlich den IdentityModel-Versionsmix (Protocols 8.19.2) |
| `QRCoder` | 1.9.0 | 1.10.0 | Minor, reine Managed-Bibliothek |
| `Microsoft.NET.Test.Sdk` | 18.12.0 | 18.13.0 | Patch/Minor der Testplattform (beide Testprojekte versionsgleich) |
| `Microsoft.Playwright` | 1.65.1 | 1.66.1 | Minor, testseitig; Browser werden versionsbezogen installiert |
| `SkiaSharp` + `SkiaSharp.NativeAssets.Linux.NoDependencies` | 4.158.0 | 4.159.0 | Minor, paarweise; nativ → eigener Commit mit Release-Build-Verifikation und Revert-Pfad |

**Zurückgestellt / eskaliert (nicht umsetzen):**

| Paket/Gruppe | Grund | Nächster Schritt |
|--------------|-------|-------------------|
| Microsoft-Zugpaket 11.x (`*.11.0.1`) | .NET-11-Hauptversionslinie, verbindlich ausgeschlossen für net10.0 | Strategische Bewertung im Rahmen einer eigenen .NET-11-Migration |
| `Serilog.AspNetCore` 10.0.0 → 11.x, `Serilog.Settings.Configuration` 10.0.1 → 11.x | Major, an .NET-11-Linie gekoppelt | Wie oben; keine Security-Relevanz aktuell |
| `Serilog.Sinks.File` 7.0.0 → 8.0.0 | Major ohne geprüfte Breaking Changes | Separater Prüfzyklus mit Breaking-Change-Analyse |
| `SharpCompress` 0.50.12 → 1.0.0 | 0.x→1.0-Sprung, Breaking-Change-Umfang unklar, kein Security-Druck | Separater Prüfzyklus |
| `msTools.Backup` 1.1.0-RC.4, `msTools.Updater` 0.11.0-rc.6 | Kein interner Kompatibilitäts-/Freigabenachweis | Interner Freigabeprozess; kein automatisches Update |
| `SQLitePCLRaw.lib.e_sqlite3` 3.53.3 | Neueres nur als Pre-release (3.53.4.1-pre1) | Auf stabile Version warten |
| Bereits aktuell, keine Aktion: `SSH.NET` 2026.0.1, `Makaretu.Dns.Multicast.New` 0.38.0, `Nito.AsyncEx` 5.1.2, `xunit.v3.mtp-off` 4.0.4, `xunit.runner.visualstudio` 4.0.2, `bunit` 2.15.2, `Moq` 4.21.0, `coverlet.collector` 10.1.1, `SharpCompress`-Bestand, `SQLitePCLRaw`-Bestand | — | — |
