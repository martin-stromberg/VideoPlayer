# Test-Ausgangszustand vor der Umsetzung

## Randbedingungen des Ausgangslaufs

- **Zeitpunkt:** 2026-12-01, ca. 03:20–03:35 Uhr +01:00 (CET)
- **Branch / Commit:** `task/issue-396-ea9c234fe5cf44739f677ec13cad915a-woechentliche-nuget-paketpruef`
  @ `0f6f470e3b11f55578350abf8d300b49f33fcc9d`
- **Uncommittete Änderungen im getesteten Stand:** ausschließlich untracked
  Lifecycle-Dateien unter `docs/features/task/issue-396-.../` — keine
  Änderungen an Produktiv- oder Testcode.
- **Testumgebung:** Windows (Git Bash), lokale Maschine `DESKTOP-CM8OBSG`;
  SDK `11.0.100` (kein `global.json`), Testlaufzeit .NET 10.0.15; Release-Build
  zuvor mit `dotnet build VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj
  --no-restore -c Release -p:NoWarn=NU1903` erstellt (0 Fehler, 139 vorhandene
  Warnungen — u. a. bekannte CS86xx-Nullable- und BL0008-Warnungen, die auch in
  der CI als `WarningsNotAsErrors` ausgenommen sind).
- **Ermittelte Testsuiten / Quellen der Testbefehle:**
  - `VideoWebPlayer.Tests` — deterministische Lane und OsInterface-Lane
    (Filter aus `pr-staging-ci.yml`/`staging-ci.yml` bzw.
    `docs/help/stabilitaet/os-interface-tests.md`)
  - `tools/MarkdownLinkCheck.Tests` — zweite Testsuite der Solution
    (in keiner CI-Teststufe explizit gelistet; Teil von `VideoPlayer.sln`)

## Testläufe

| Lauf | Befehl inkl. Filter | Arbeitsverzeichnis | Exit-Code | Erfolgreich | Fehlgeschlagen | Übersprungen | Nachweis |
|------|--------------------|--------------------|-----------|-------------|----------------|--------------|----------|
| Reguläre (blockierende) Lane | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --filter "Category!=E2E&Category!=OsInterface" --logger "trx;LogFileName=test-results-inventory-baseline.trx"` | Repo-Stamm | 1 (`dotnet test` meldet „Fehler beim Testlauf") | 2577 | **1** | 0 | [TRX](test-results/test-results-inventory-baseline.trx), [Konsollog](test-results/baseline-regular-tests.log) |
| OS-Interface-Lane (best-effort) | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --filter "Category=OsInterface" --logger "trx;LogFileName=test-results-os-interface-inventory.trx" --logger "console;verbosity=minimal"` | Repo-Stamm | 0 | 431 | 0 | 2 | [TRX](test-results/test-results-os-interface-inventory.trx), [Konsollog](test-results/baseline-os-interface-tests.log) |
| Tool-Testsuite | `dotnet test tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj -c Release` | Repo-Stamm | 0 | 6 | 0 | 0 | Konsolausgabe (klein, direkt reproduzierbar) |

## Nachgewiesene bestehende Testfehler

| Test-ID | Suite / Dateipfad | Fehlerbild | Lauf und Nachweis |
|---------|------------------|------------|-------------------|
| `VideoWebPlayer.Tests.ProgramRuleServiceTests_GenreMaterial.GetGenreMaterialOptions_OutOfSeasonGenre_ListedWithWindowLabel` | `VideoWebPlayer.Tests/ProgramRuleServiceTests_GenreMaterial.cs:228` (Assertion Z. 238) | `Assert.Equal`: erwartet `"Weihnachten (01.12.–26.12.)"` an Index 1, tatsächlich `"Weihnachten"`. **Kalenderabhängiger Test:** Der Test legt ein saisonales Genre mit Fenster 01.12.–26.12. an und erwartet den Window-Label-Text, den der Produktivcode nur bei „out of season" anzeigt. Am 2026-12-01 ist das Genre *in* Saison → Label fehlt. Fehlschlag daher nur zwischen 01.12. und 26.12. reproduzierbar; **preexisting, nicht paket- oder änderungsbedingt**. | Reguläre Lane, TRX `test-results-inventory-baseline.trx` |

Wichtig für die Umsetzung: Dieser Fehlschlag darf später als „preexisting"
gewertet werden (Nachweis oben), ist aber **zeitlich begrenzt** — ab 27.12.
läuft derselbe Test ohne Codeänderung wieder grün. Er ist kein Paket- oder
Build-Problem.

## Testlücken und Ausführungsprobleme

- **Übersprungen (plattformbedingt, OS-Lane):**
  - `DevicePlaylistE2ETests_Playback.PairedDevice_ReportsProgressForMovieWithoutCollection_ContinueWatchingListStillLoads` — E2E-Skip (Test-Infrastruktur-Bedingung)
  - `FfmpegToolDownloadServiceTests_Install.Run_OnUnix_SetsExecutableBit` — Unix-only-Assertion, unter Windows erwartbar übersprungen
  Beide sind weder Erfolg noch Fehlschlag; in der CI (Ubuntu) kann die
  Ausführungsmenge anders ausfallen.
- **Keine Build-, Setup- oder Infrastrukturfehler** in beiden Lanes.
- Lokaler OsInterface-Lauf erfolgte **ohne** `scripts/Retry-FlakyTests.ps1`
  (kein Fehlschlag → kein Retry nötig) und ohne `Analyze-FlakyTestResults.ps1`.
- Playwright-Browser waren lokal bereits installiert (chromium-1255 u. a.);
  die E2E-Tests in der OS-Lane liefen vollständig lokal (6 m 49 s).

## Testklassen (Kontext, keine Neu-Anlagen erforderlich)

Die Anforderung ist ein reiner Wartungslauf ohne neue fachliche Funktionalität;
neue Testklassen sind nicht vorgesehen (Scope: „keine neuen Testklassen
erforderlich; Verifikation über die bestehende volle Testsuite"). Relevante
Bestandteile:

- `VideoWebPlayer.Tests` (231 `*Tests.cs`-Dateien): Unit-, Service-,
  Komponenten- (bUnit) und E2E-Tests (Playwright). Zentrale Kategorien:
  `TestCategories.E2E`, `OsInterface`, `Flaky` in
  `VideoWebPlayer.Tests/Infrastructure/Testing/`; Meta-Konvention in
  `FlakyConventionTests` (E2E ⊆ OsInterface, Flaky ⇒ OsInterface).
- `tools/MarkdownLinkCheck.Tests`: 6 Tests für das interne
  Markdown-Linkcheck-Tool.
