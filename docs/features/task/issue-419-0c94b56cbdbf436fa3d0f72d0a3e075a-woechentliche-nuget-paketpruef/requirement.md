# Übersetzte Anforderungsbeschreibung: Wöchentliche NuGet-Paketprüfung (2026-W52, Issue #419)

## Anforderungstyp

`Feature-Wunsch` (wiederkehrende Wartungsaufgabe; kein Fehlerbericht — es wird kein von der Spezifikation abweichendes bestehendes Verhalten beschrieben, sondern eine periodische Prüf- und Pflegeleistung).

## Fachliche Zusammenfassung

Für den aktuellen Stand des Branches `staging` ist eine vollständige Prüfung aller direkten und transitiven NuGet-Abhängigkeiten der `VideoPlayer.sln` durchzuführen. Verfügbare, ausgereifte und unbedenkliche Updates (niedriges bis mittleres Risiko) werden begründet und nachweisbar in einem einzelnen Sammel-Pull-Request gegen `staging` umgesetzt; risikoreiche oder unreife Kandidaten werden dokumentiert zurückgestellt. Die Prüfung ergänzt den wöchentlichen automatischen Vulnerability-Scan (`security-scan.yml`) und nutzt dessen Befunde als Eingangsinformation, ersetzt ihn aber nicht.

## Fachlicher Scope

- **Verarbeitungseinheit:** Ein „NuGet-Paket" (direkte oder transitive Abhängigkeit) im Kontext eines Prüfzyklus der Kalenderwoche 2026-W52. Zum Scope gehören alle Pakete aller Projekte der `VideoPlayer.sln` (`VideoWebPlayer`, `VideoWebPlayer.Client`, `VideoWebPlayer.Tests`, `tools/MarkdownLinkCheck`, `tools/MarkdownLinkCheck.Tests`, `tools/SecretScan`). Je Paket ist genau eine Bewertung mit Ergebnis „umgesetzt", „zurückgestellt" oder „kein Update erforderlich" zu dokumentieren.
- **Auslösende Ereignisse:** Wöchentlich wiederkehrender Zeitpunkt (Wochenzyklus), ausgelöst durch den automatisierten Lifecycle-Auftrag aus GitHub-Issue #419; zeitlich eine Stunde nach dem automatischen Vulnerability-Scan (`security-scan.yml`).
- **Erwartete Wirkung:** Ein Pull Request gegen `staging`, der (a) die unbedenklichen Paketupdates mit klar getrennten Commits enthält und (b) im PR-Body eine vollständige Ergebnisdokumentation liefert: Tabelle mit Paket/alt/neu/Grund/Risiko/Quelle inkl. Veröffentlichungsdatum/Teststatus sowie Liste zurückgestellter oder risikoreicher Empfehlungen mit Grund, Version, Security-Relevanz und nächstem Schritt. Auch wenn keine Updates erforderlich sind, ist der geprüfte Stand (Branch, Datum, SDK-Version, Anzahl geprüfter Pakete, transitive Befunde, Restrisiken) zu dokumentieren.
- **Umgang mit fehlenden Objekten:**
  - Ergebnis des wöchentlichen Security-Scans (Artefakt `vulnerable-packages-scan`): wiederverwenden, falls vorhanden; falls nicht verfügbar, eigenständig per `dotnet list ... --vulnerable --include-transitive` ermitteln (Annahme, explizit so in der Anforderung als Eingangsinformation benannt, nicht als harte Voraussetzung).
  - Branch `staging`: als Arbeitsbasis wiederverwenden; ändert er sich während der Bearbeitung grundlegend (z. B. Framework-Migration), wird der Arbeitsbranch auf den neuen Stand gemergt und bereits erledigter Teilscope verworfen statt doppelt umgesetzt (Präzedenzfall: Issue #410).
  - Risikoreiche Updates, die nicht implementiert werden dürfen: nicht verwerfen, sondern im PR-Body oder als Folge-Issue dokumentieren/eskaliert festhalten.
- **Scope-Ausschlüsse:**
  - Keine Updates der internen Pakete `msTools.Backup`/`msTools.Updater` (lokaler Feed `lib/packages` laut `NuGet.config`) — diese unterliegen einem internen Freigabeprozess und werden auch nicht auf andere Pre-release-Stände gehoben.
  - Keine Paketstände, deren Veröffentlichung auf nuget.org nicht älter als sieben Tage ist; diese werden zurückgestellt und im nächsten Zyklus erneut bewertet.
  - Keine neuen Hauptversionen ohne geprüfte Lizenz, erfolgreichen Release-Build und CI-Prüfung; im Zweifel Zurückstellung.
  - Keine risikoreichen Updates werden implementiert — sie werden nur dokumentiert/esklatiert.
  - Keine Pre-release-Erhöhungen (Pre-release → neueres Pre-release), solange keine stabile Alternative existiert.
  - Keine Versionsänderung allein wegen Existenz einer neueren Version — jede Änderung braucht eine kurze Begründung.
  - Keine Deaktivierung oder Abschwächung von Tests, auch nicht bei flackernden Playwright-Tests.
  - Kein Ersetzen des automatischen Vulnerability-Scans durch diese Prüfung.

## Betroffene Klassen und Komponenten

Es werden voraussichtlich keine Produktivcode-Klassen verändert. Betroffene oder zu erstellende Artefakte:

- **Projektdateien/Versionszentralen:** `VideoWebPlayer/VideoWebPlayer.csproj`, `VideoWebPlayer.Client/VideoWebPlayer.Client.csproj`, `VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj`, `tools/MarkdownLinkCheck/MarkdownLinkCheck.csproj`, `tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj`, `tools/SecretScan/SecretScan.csproj` sowie zentrale Versionsvariablen wie `$(IdentityModelVersion)` (versionsgleiche Paketfamilien).
- **Versionsgleiche Paketfamilien (Konsistenzgebot):** IdentityModel-Familie über `$(IdentityModelVersion)`, SkiaSharp-Paar (`SkiaSharp` + `SkiaSharp.NativeAssets.Linux.NoDependencies`), Microsoft-`11.0.x`-Zuglinie; vorhandene transitive Security-Pins (z. B. `Microsoft.Bcl.Cryptography`, Präzedenzfall Issue #410) dürfen nicht zurückgeworfen werden, solange sie benötigt werden.
- **Konfiguration:** `NuGet.config` mit lokaler Paketquelle `lib/packages` (nur lesend relevant, keine Änderung erwartet), `global.json` (SDK `11.0.x`, Zielframework `net11.0`).
- **CI:** `.github/workflows/security-scan.yml` (Eingangsinformation), übrige CI-Checks als Qualitätsgates.
- **Dokumentation:** PR-Body als primäres Ergebnisartefakt; bedarfsweise `docs/RELEASE_NOTES.md`/`changes.log` gemäß bisheriger Wochenzyklen-Praxis.
- **Tests:** keine neuen fachlichen Tests erforderlich (Wartungsaufgabe); Nachweis über die bestehende Testsuite `VideoWebPlayer.Tests` und `tools/MarkdownLinkCheck.Tests`.

## Implementierungsansatz

1. Auf Basis von `staging` einen Feature-Branch erstellen (Staging-Workflow: Feature-Branch → staging → main).
2. `dotnet restore VideoPlayer.sln` ausführen; anschließend `dotnet list VideoPlayer.sln package --outdated --include-transitive`, `--vulnerable --include-transitive` und `--deprecated` (soweit SDK-unterstützt) auswerten; Ergebnis des Security-Scan-Artefakts `vulnerable-packages-scan` einbeziehen.
3. Je relevantem Paket ermitteln und dokumentieren: verwendete vs. neueste gelistete stabile Version (deprecated/unlisted Stände zählen nicht als Update-Ziel, sind aber als Befund zu dokumentieren), Patch-/Minor-/Major-Abstände, Security-Befunde inkl. Schweregrad und CVE/GHSA, Deprecated-/Pflegestatus, Nachfolgepakete/Migrationspfade, Breaking Changes, Verhaltens- und Lizenzänderungen, Kompatibilität mit `net11.0`, transitive Auswirkungen/Versionskonflikte. Quellen: offizielle NuGet-Seiten, NuGet-Registration (Veröffentlichungsdatum als Reifezeitnachweis > 7 Tage), Release Notes, Advisories.
4. Risikobewertung je Update-Empfehlung als niedrig/mittel/hoch unter Berücksichtigung von: Art des Versionssprungs, Security-Nutzen, API-/Verhaltensänderungen, betroffenen Laufzeitbereichen (ASP.NET Core/Identity/EF Core/SQLite/SSH/Medien/Blazor), Testinfrastruktur (xUnit/bunit/Playwright/Coverage), EF-Migrations-/Snapshot-Auswirkungen, Release-Build/RID-Publish (`win-x64`+`linux-x64`)/CI, Lizenz-/Supply-Chain-Risiken und Nachweisaufwand.
5. Updates mit niedrigem bis mittlerem Risiko sinnvoll gruppieren (versionsgleiche Paketfamilien gemeinsam, unterschiedliches Risiko/unklare Wechselwirkungen trennen) und in klar getrennten Commits in einem Sammel-PR umsetzen.
6. Qualitätsnachweise erbringen: `dotnet restore VideoPlayer.sln` erfolgreich; `dotnet build VideoPlayer.sln` in Debug UND Release fehlerfrei; voller Lauf `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` grün (flackernde Playwright-Tests einzeln mehrfach wiederholen und ehrlich ausweisen); `dotnet list VideoPlayer.sln package --vulnerable --include-transitive` ohne Befund; CI-Prüfungen/Security-Gates erfolgreich.
7. PR-Body mit der geforderten Tabelle (Paket, alt, neu, Grund, Risiko, Quelle/Nachweis inkl. Veröffentlichungsdatum, Teststatus) und der Liste zurückgestellter/risikoreicher Empfehlungen (Grund, Version, Security-Relevanz, nächster Schritt) erstellen.

Abhängigkeiten bestehen ausschließlich zu externen Paketquellen und zur CI-Infrastruktur; keine Abhängigkeiten zu bestehenden Fachklassen.

## Konfiguration

Kein neuer Konfigurationsbedarf. Die Prüfparameter (wöchentlicher Rhythmus, 7-Tage-Reifezeit, lokaler Feed `lib/packages`) sind feste, im Issue bzw. in `NuGet.config` vereinbarte Randbedingungen und nicht anwendungsseitig konfigurierbar.

## Offene Fragen

Die im Issue selbst genannten offenen Punkte sind vor bzw. während der Umsetzung konservativ zu entscheiden und die Entscheidung im PR zu dokumentieren:

1. Security-Major-Upgrades, wenn kein Patch verfügbar ist: im selben Lauf umsetzen oder immer als gesondertes Issue behandeln? — Konservative Vorgabe des Issues: zurückstellen und als Folge-Issue dokumentieren.
2. Pre-release-Ersatz bei Security-Befund ohne stabile Alternative? — Konservative Vorgabe des Issues: zurückstellen und dokumentieren.

Darüber hinaus zu klären bzw. bei der Bestandsaufnahme zu beantworten:

3. Ist das Artefakt `vulnerable-packages-scan` des aktuellen Wochenlaufs von `security-scan.yml` verfügbar, oder muss der Schwachstellenbefund vollständig eigenständig erhoben werden?
4. Hat sich `staging` seit Erstellung des Issues grundlegend geändert (Framework-Migration o. ä.), so dass der Präzedenzfall aus Issue #410 (Merge und Verwerfen von Teilscope) greift?
