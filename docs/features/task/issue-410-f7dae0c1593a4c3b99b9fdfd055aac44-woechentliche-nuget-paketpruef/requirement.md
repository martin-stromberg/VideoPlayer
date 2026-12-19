# Übersetzte Anforderung: Wöchentliche NuGet-Paketprüfung

### Anforderungstyp

`Feature-Wunsch`

### Fachliche Zusammenfassung

Für den aktuellen Repository-Stand ist ein vollständiger NuGet-Abhängigkeitsreview der `VideoPlayer.sln` durchzuführen. Dabei sind direkte und transitive Pakete aller Projekte auf Updates, Security-Befunde, Deprecated-Status, Pflegezustand, Nachfolgepakete, Breaking Changes, Lizenz- und Kompatibilitätsrisiken gegen `net10.0` zu bewerten. Unbedenkliche Updates mit niedrigem bis mittlerem Risiko und klar belegtem Nutzen werden in einem oder mehreren sinnvoll gruppierten Pull Requests umgesetzt; risikoreiche oder aufgeschobene Empfehlungen werden nachvollziehbar dokumentiert und eskaliert. Die Prüfung ergänzt den bestehenden automatischen Vulnerability-Scan und nutzt dessen Befunde, ersetzt ihn aber nicht.

### Fachlicher Scope

- **Verarbeitungseinheit:** Ein vollständiger „NuGet-Prüfzyklus" für einen festgelegten Repository-Stand. Zum Scope gehören alle direkten und relevanten transitiven NuGet-Abhängigkeiten aller Projekte der `VideoPlayer.sln` (`VideoWebPlayer`, `VideoWebPlayer.Client`, `VideoWebPlayer.Tests`, `tools/MarkdownLinkCheck`, `tools/MarkdownLinkCheck.Tests`, `tools/SecretScan`) einschließlich der lokalen Paketquelle `lib/packages` aus `NuGet.config`. Nicht zum Scope gehören einzelne, losgelöste Paketbetrachtungen ohne Bewertung ihrer Auswirkungen auf die Gesamtlösung.
- **Auslösende Ereignisse:** Das automatisch erzeugte wöchentliche GitHub-Issue #410 bzw. dessen Bearbeitungsauftrag an `@softwarewerkstatt`; fachlich handelt es sich um die Ausführung des in `review-nuget-weekly.yml` vorgesehenen wöchentlichen Prüfzyklus.
- **Erwartete Wirkung:** Es entsteht ein nachvollziehbar dokumentiertes Prüfergebnis und, bei umsetzbaren Empfehlungen, mindestens ein Pull Request gegen den im Staging-Prozess vorgesehenen Zielbranch. Der Pull Request enthält begründete Paketaktualisierungen sowie eine Übersicht mit altem und neuem Versionsstand, Grund, Risiko, Quelle/Nachweis und Teststatus. Nicht umgesetzte oder risikoreiche Empfehlungen sind einzeln mit Begründung, Security-Relevanz und empfohlenem nächstem Schritt dokumentiert; erforderlichenfalls entsteht ein eigenes Folge-Issue. Wenn keine Updates erforderlich sind, wird dies ebenfalls knapp im Issue oder PR dokumentiert.
- **Umgang mit fehlenden Objekten:**
  - Fehlt ein verwertbares Artefakt `vulnerable-packages-scan` des wöchentlichen Security-Scans oder ist es nicht eindeutig dem geprüften Stand zuzuordnen, ist der Scan lokal bzw. über die vorhandene `security-scan`-Logik erneut auszuführen und die Abweichung im Ergebnis zu vermerken.
  - Fehlen belastbare öffentliche Informationen zu Pflegezustand, Lizenz, Breaking Changes oder Nachfolgepaketen, ist die betroffene Empfehlung nicht als unbedenklich umzusetzen; die Informationslücke wird als Risiko bzw. offener Punkt dokumentiert.
  - Für `msTools.Backup` und `msTools.Updater` ist der lokale Feed `lib/packages` maßgeblich mit einzubeziehen; eine Bewertung allein über nuget.org ist unzulässig. Fehlt ein interner Freigabe- oder Kompatibilitätsnachweis, wird kein automatisches Update dieser Pakete vorgenommen.
  - Ist der maßgebliche Repository-Stand wegen auseinanderlaufender Branches `main` und `staging` unklar, ist das vor der Umsetzung zu klären; bis dahin wird der Prüfstand explizit benannt.
  - Entsteht wegen unterschiedlicher Risiken oder Wechselwirkungen kein sinnvoller Sammel-PR, werden Updates in getrennten PRs gruppiert oder zurückgestellt statt künstlich gemeinsam gemergt.
- **Scope-Ausschlüsse:**
  - Keine implementierende Umsetzung risikoreicher Updates; diese werden ausschließlich dokumentiert und eskaliert.
  - Keine Versionserhöhung nur deshalb, weil eine neuere Version existiert; jede Änderung benötigt eine kurze fachliche oder sicherheitsbezogene Begründung.
  - Keine automatische Aktualisierung interner oder Pre-release-Pakete (`msTools.*`, RC-Versionen) auf andere Pre-release-Versionen ohne nachvollziehbare Begründung und Freigabe.
  - Keine neue Hauptversion eines NuGet-Pakets ohne vorherige Prüfung von Lizenz, Release-Build und CI-Auswirkungen; im Zweifel wird sie nicht umgesetzt.
  - Keine Änderung oder Ablösung des bestehenden wöchentlichen Vulnerability-Scans (`security-scan.yml` bzw. `.github/actions/security-scan`).
  - Keine fachliche Erweiterung der VideoPlayer-Anwendung, keine UI-Änderung und keine Änderung am Datenmodell als Selbstzweck; Datenmodell- oder EF-Migrationsauswirkungen werden nur behandelt, soweit sie aus einem notwendigen Paketupdate entstehen.
  - Kein Dependabot-/Renovate-Ausbau und keine dauerhafte Automatisierung der Update-Entscheidung; der Auftrag betrifft diesen Prüfzyklus.

### Betroffene Klassen und Komponenten

- **Datenmodellklassen:** Voraussichtlich keine neuen oder fachlich geänderten Datenmodellklassen. Bei Updates von `Microsoft.EntityFrameworkCore.*` sind jedoch Auswirkungen auf `ApplicationDbContext`, vorhandene Migrationen und `ApplicationDbContextModelSnapshot.cs` zu prüfen.
- **Projektdateien / Abhängigkeitsdefinitionen:** `VideoWebPlayer/VideoWebPlayer.csproj`, `VideoWebPlayer.Client/VideoWebPlayer.Client.csproj`, `VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj`, `tools/MarkdownLinkCheck/MarkdownLinkCheck.csproj`, `tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj`, `tools/SecretScan/SecretScan.csproj`.
- **Paketquellen und lokale Pakete:** `NuGet.config`, `lib/packages` sowie die internen Pakete `msTools.Backup` und `msTools.Updater`.
- **Logikklassen / Services:** Keine direkte fachliche Service-Erweiterung vorgesehen. Indirekt betroffen sind Laufzeitbereiche, die von aktualisierten Paketen abhängen, insbesondere ASP.NET Core, Identity/Authentifizierung, Entity Framework Core, SQLite/native Assets, SSH, Medien- bzw. Bildverarbeitung, Blazor und Update-/Backup-Funktionen.
- **Interfaces / Enums / UI-Komponenten / Controller:** Voraussichtlich keine neuen Interfaces, Enums, UI-Komponenten oder Controller. Eine Ausnahme ist nur denkbar, wenn ein notwendiges Paketupdate Breaking Changes erzwingt; dann ist das gesondert zu begründen und zu testen.
- **CI- und Qualitätskomponenten:** `.github/workflows/security-scan.yml`, `.github/actions/security-scan/action.yml`, `pr-staging-ci.yml`, `staging-ci.yml` sowie das Artefakt `vulnerable-packages-scan` als Eingangsinformation und Nachweiskontext. Eine Änderung dieser Komponenten ist nicht Kern des Auftrags.
- **Tests:** `VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` als zentrale Testsuite, ergänzend `tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj` sowie paketabhängige Testinfrastruktur (`xunit`, `bunit`, `Microsoft.Playwright`, `Moq`, `coverlet.collector`, `Microsoft.NET.Test.Sdk`). Bei EF-Core-relevanten Updates sind SQLite-basierte Tests und Migrations-/Snapshot-Auswirkungen besonders zu berücksichtigen.
- **Dokumentationsartefakte:** PR-Body, GitHub-Issue #410 bzw. Folge-Issues, gegebenenfalls `docs/RELEASE_NOTES.md` und andere Dokumentation, falls ein Update nutzer- oder betriebsrelevante Auswirkungen hat.

### Implementierungsansatz

- Zuerst ist die Paketinventur auf dem festgelegten Prüfstand zu erstellen: `dotnet restore VideoPlayer.sln`, `dotnet list VideoPlayer.sln package --outdated --include-transitive`, `dotnet list VideoPlayer.sln package --vulnerable --include-transitive` und, sofern vom SDK unterstützt, `dotnet list VideoPlayer.sln package --deprecated --include-transitive`.
- Das vorhandene wöchentliche Security-Scan-Artefakt `vulnerable-packages-scan` ist als Eingangsinformation zu nutzen und mit den lokalen Befunden abzugleichen. Die `security-scan`-Composite-Action bleibt unverändert.
- Für jedes relevante Paket sind offizielle NuGet-Seiten, Release Notes, Projekt-Repositories, Security Advisories und Deprecation-Hinweise der Paketbetreuer auszuwerten. Daraus entsteht je Paket eine Update-Empfehlung mit Risiko `niedrig`, `mittel` oder `hoch` und der Entscheidung `umsetzen`, `zurückstellen` oder `eskalieren`.
- Versionsgleiche oder zusammenhängende Paketgruppen sind kohärent zu behandeln, insbesondere Microsoft-/EF-Core-Pakete, `SkiaSharp` zusammen mit `SkiaSharp.NativeAssets.Linux.NoDependencies`, sowie die gemeinsam verwendete Testinfrastruktur in `VideoWebPlayer.Tests` und `MarkdownLinkCheck.Tests`.
- Umgesetzte Updates werden in den betroffenen `.csproj`-Dateien vorgenommen und sinnvoll gruppiert committet. Für Updates mit unterschiedlichem Risiko oder unklaren Wechselwirkungen sind getrennte PRs oder eine Zurückstellung zulässig.
- Nach jeder Umsetzung sind Restore, Debug-Build, Release-Build und die vollständige zentrale Testsuite auszuführen. Zusätzlich sind relevante statische Prüfungen und Security-Gates der CI zu beachten; ein erneuter Vulnerability-Scan dokumentiert verbleibende oder behobene Befunde.
- Bei EF-Core-Updates ist zu prüfen, ob Migrationen oder der Model-Snapshot betroffen sind. Bei nativen oder plattformspezifischen Paketen sind Release-Build, Verpackung und Linux-/Windows-Laufzeitrisiken gesondert zu berücksichtigen.
- Der PR-Body erhält eine Tabelle oder vergleichbar klare Übersicht mit Paket, alter Version, neuer Version, Grund, Risiko, Quelle/Nachweis und Teststatus. Aufgeschobene oder risikoreiche Empfehlungen werden einzeln mit Grund, betroffener Version, Security-Relevanz und empfohlenem nächstem Schritt dokumentiert.

### Konfiguration

Keine neue Laufzeitkonfiguration vorgesehen. Die Versionskonfiguration bleibt in den jeweiligen `.csproj`-Dateien und der Paketquellenkonfiguration `NuGet.config` abgelegt. Entscheidungen zur Update-Gruppierung, Risikoakzeptanz und Zurückstellung sind keine Anwendungseinstellungen, sondern werden im PR, Issue oder Folge-Issue dokumentiert.

### Offene Fragen

- Sollen bei sicherheitsrelevanten Updates ausnahmsweise auch Major-Upgrades im selben Lauf umgesetzt werden, wenn kein niedrigriskanter Patch verfügbar ist, oder ist dafür immer ein gesondertes Issue vorgesehen?
- Dürfen Pre-release-Abhängigkeiten grundsätzlich durch neuere Pre-release-Versionen ersetzt werden, wenn keine stabile Alternative existiert?
- Gibt es für `msTools.Backup` und `msTools.Updater` einen internen Freigabe- oder Kompatibilitätsprozess, der vor einem Update zwingend einzuhalten ist?
- Soll bei vielen kleinen Updates ein Sammel-PR entstehen oder sind mehrere fachlich getrennte PRs bevorzugt?
- Welcher Repository-Stand ist für diese wöchentliche Prüfung maßgeblich, falls `main` und `staging` zum Prüfzeitpunkt deutlich auseinanderlaufen?
