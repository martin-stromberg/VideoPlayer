# Bestandsaufnahme: Wöchentliche NuGet-Paketprüfung (2026-W49)

Analyse des NuGet-Abhängigkeitsbestands der `VideoPlayer.sln` für den
wiederkehrenden Wartungslauf aus Issue #396 (Label `automated-review-nuget`,
ausgelöst durch `.github/workflows/review-nuget-weekly.yml`). Es wurde
festgehalten, welche Pakete in welchen Versionen referenziert sind, über welche
Feeds sie aufgelöst werden, welche CI-Mechanismen bereits existieren und wie
der Test-Ausgangszustand aussieht.

## Zusammenfassung

- **Solution:** 6 Projekte in `VideoPlayer.sln` — `VideoWebPlayer` (Blazor
  Server + WASM-Client-Referenz), `VideoWebPlayer.Client`,
  `VideoWebPlayer.Tests` sowie drei Tool-Projekte unter `tools/`
  (`MarkdownLinkCheck`, `MarkdownLinkCheck.Tests`, `SecretScan`). Alle auf
  `net10.0`.
- **Direkte Paketreferenzen:** 40 `PackageReference`-Einträge in 4 Projekten
  (21 in `VideoWebPlayer`, 3 in `VideoWebPlayer.Client`, 13 in
  `VideoWebPlayer.Tests`, 3 in `MarkdownLinkCheck.Tests`; zwei Tool-Projekte
  ohne Pakete). Keine zentrale Versionsverwaltung — keine
  `Directory.Packages.props`/`Directory.Build.props`, keine
  `packages.lock.json`. Details: [Pakete](inventory/packages.md).
- **Feeds:** `NuGet.config` mit `<clear />` + nuget.org + lokalem Feed
  `lib/packages`. Dort liegen genau die zwei referenzierten Prerelease-Pakete:
  `msTools.Backup 1.1.0-RC.4`, `msTools.Updater 0.11.0-rc.6` (beide nur lokal;
  Updater deklariert `Microsoft.Extensions.* 10.0.7`/`System.Management 10.0.11`
  als transitive Abhängigkeiten). Details:
  [Feeds und Verwendung](inventory/feeds-und-verwendung.md).
- **Bestehende Automatik:** wöchentlicher Vulnerability-Scan
  (`security-scan.yml`, Mo 04:00 UTC) + Security-Scan-Gate in PR- und
  Staging-CI über dieselbe Composite-Action
  (`dotnet list package --vulnerable --include-transitive`). Kein Dependabot,
  kein Renovate. NU1903 ist in allen Builds als Nicht-Fehler ausgenommen.
  Details: [CI-Kontext](inventory/ci.md).
- **Umgebung:** SDK 11.0.100 lokal (kein `global.json`), CI nutzt 10.0.x;
  `dotnet restore` und `dotnet list package` laufen erfolgreich, nuget.org
  erreichbar → `--outdated`/`--vulnerable`/`--deprecated` sind direkt nutzbar.
  Details: [Umgebung](inventory/umgebung.md).
- **Historischer Präzedenzfall:** `SixLabors.ImageSharp` ist nicht mehr
  referenziert — wurde wegen des 4.x-Release-Build-/Lizenz-Bruchs durch
  `SkiaSharp` 4.157.0 (MIT) ersetzt. AGENTS.md §7 verlangt entsprechend Debug-
  **und** Release-Build-Verifikation bei Updates.
- **Breaking-Change-sensible Paketnutzung:** SkiaSharp wird breit für
  Cover-/Bildgenerierung und Integritätsprüfung genutzt; `SSH.NET` trägt die
  SFTP-Medienquellen; `System.IdentityModel.Tokens.Jwt` die API-Token;
  `msTools.*` das Backup-/Update-Subsystem (~20 Dateien).
  Details: [Feeds und Verwendung](inventory/feeds-und-verwendung.md).

**Test-Ausgangszustand:** Reguläre Lane 2577/2578 grün — **1 kalenderabhängiger
preexisting Fehlschlag** (`ProgramRuleServiceTests_GenreMaterial.
GetGenreMaterialOptions_OutOfSeasonGenre_ListedWithWindowLabel`, nur zwischen
01.12.–26.12. reproduzierbar); OS-Interface-Lane 431/433 grün (2
plattformbedingte Skips); `MarkdownLinkCheck.Tests` 6/6 grün. Nachweis:
[Tests](inventory/tests.md).

## Details

- [Paketreferenzen (alle Projekte, exakte Versionen)](inventory/packages.md)
- [NuGet-Feeds, lokaler Feed, Paket-Verwendung im Code](inventory/feeds-und-verwendung.md)
- [CI/CD-Kontext (Workflows, Security-Scan-Gate, NU190x)](inventory/ci.md)
- [Werkzeug- und Umgebungsbestand (SDK, Machbarkeit)](inventory/umgebung.md)
- [Test-Ausgangszustand](inventory/tests.md)
