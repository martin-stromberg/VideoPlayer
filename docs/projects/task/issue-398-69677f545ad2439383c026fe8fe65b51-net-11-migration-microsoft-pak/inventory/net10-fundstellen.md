# Fundstellen `net10.0`, `10.0.x` und `.NET 10` im Repository

Stand: HEAD `e13c1560f08c81aa684cd9118bf76c70996b24ef`. Suche per `git grep -I` über Muster `net10`, `10.0.x`, `.NET 10`, `.NET10`, `dotnet 10`, `net 10`. Historische Treffer in `docs/features/` und `docs/projects/` sind vollständig gelistet (Abschnitt C).

Ausgeschlossene Fehlalarme: `VideoPlayer.sln:5` (`MinimumVisualStudioVersion = 10.0.40219.1`, Visual-Studio-Version), `VideoWebPlayer/Utils/LocalNetworkHelper.cs:25` (`10.0.0.0/8`, IP-Netz), `ProductVersion` in Migrationen (Abschnitt B).

## A. Ausführbare und Konfigurationsdateien (Code, Projekte, CI, Hooks)

### A1. Target Frameworks (`TargetFramework`)

| Datei | Zeile | Inhalt |
|---|---|---|
| `VideoWebPlayer/VideoWebPlayer.csproj` | 3 | `<TargetFramework>net10.0</TargetFramework>` |
| `VideoWebPlayer.Client/VideoWebPlayer.Client.csproj` | 3 | `<TargetFramework>net10.0</TargetFramework>` |
| `VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` | 3 | `<TargetFramework>net10.0</TargetFramework>` |
| `tools/MarkdownLinkCheck/MarkdownLinkCheck.csproj` | 4 | `<TargetFramework>net10.0</TargetFramework>` |
| `tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj` | 3 | `<TargetFramework>net10.0</TargetFramework>` |
| `tools/SecretScan/SecretScan.csproj` | 4 | `<TargetFramework>net10.0</TargetFramework>` |

Keine `<TargetFrameworks>`-Mehrfachangaben gefunden.

### A2. Paketversionen mit `10.0.x` (Details in `packages.md`)

- `VideoWebPlayer/VideoWebPlayer.csproj`: Zeilen 18-21, 25, 26, 38, 39 (Versionsangaben `10.0.15`, `10.0.0`, `10.0.1`).
- `VideoWebPlayer.Client/VideoWebPlayer.Client.csproj`: Zeilen 13-15 (`10.0.15`).
- `VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj`: Zeilen 13, 14, 20, 21 (`10.0.15`).

### A3. CI-Workflows und Composite Action: SDK-Pinning (`10.0.x`)

Siehe `sdk-pinning.md` (9 Stellen in 5 Dateien, Zeilen je Schritt).

### A4. CI-Workflows und Composite Action: Playwright-Ausgabepfad `net10.0`

| Datei | Zeile | Inhalt |
|---|---|---|
| `.github/workflows/staging-ci.yml` | 193 | `pwsh VideoWebPlayer.Tests/bin/Release/net10.0/playwright.ps1 install --with-deps chromium` |
| `.github/workflows/pr-staging-ci.yml` | 216 | `pwsh VideoWebPlayer.Tests/bin/Release/net10.0/playwright.ps1 install --with-deps chromium` |

### A5. Sonstige Code-, Hook- und Textstellen

| Datei | Zeile | Inhalt |
|---|---|---|
| `.githooks/pre-push` | 56 | Fehlermeldung: `Install the .NET 10 SDK ...` |
| `.github/actions/build-and-package/action.yml` | 3 | Beschreibung: `Provisions the .NET 10 SDK, publishes VideoWebPlayer (Release, self-contained) for both ...` |
| `build_script.bat` | 4 | `-f net9.0-android` (anderes TFM, alter MAUI-Pfad, siehe `sdk-pinning.md`) |

Publish-Pfade: Im Repository gibt es keine weiteren hart codierten `bin/Release/net10.0`- oder `publish/net10.0`-Pfade. Die Publish-Schritte (`build-and-package/action.yml`, `release.yml`) enthalten keinen TFM-Bezug außer dem SDK-Pinning; die Publish-Ausgabe wird über Runtime-Identifier gesteuert (nicht per TFM-Pfad) – siehe `build-and-package/action.yml` vor Ort.

## B. Generierte Migrationsdateien (`ProductVersion`-Annotation)

- `VideoWebPlayer/Migrations/ApplicationDbContextModelSnapshot.cs:18`: `modelBuilder.HasAnnotation("ProductVersion", "10.0.12");`
- 59 von 87 `*.Designer.cs`-Dateien unter `VideoWebPlayer/Migrations/` enthalten in Zeile 21 `modelBuilder.HasAnnotation("ProductVersion", "10.0.x");` (Werte `10.0.3`, `10.0.10`, `10.0.12`). Die übrigen 28 Designer-Dateien enthalten keinen `10.0.`-Treffer; sie wurden nicht einzeln geprüft (Muster `ProductVersion", "10.0.`).

Hinweis: Diese Werte werden von EF Core beim Erzeugen gesetzt. Sie sind keine Vorgabe für das Target Framework.

## C. Dokumentation und Protokolle

### C1. Dokumentation außerhalb `docs/projects/` und `docs/features/`

| Datei | Zeile | Inhalt |
|---|---|---|
| `README.md` | 7 | Badge `[![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)]` |
| `README.md` | 56 | `Vorausgesetzt werden das .NET 10 SDK, Git und ...` |
| `docs/GUIDE_Installation.md` | 12 | `- .NET 10 SDK.` |
| `docs/RELEASE_NOTES.md` | 61 | Eintrag Woche 2026-W48 (Issue #380): `... 13 references ...` mit `Microsoft 10.x family` |
| `docs/RELEASE_NOTES.md` | 232 | Eintrag Woche 2026-W48 (Issue #380), deutsche Fassung mit `Microsoft-10.x-Familie` |
| `issue.md` (Projektwurzel, nicht versioniert, `.gitignore:386`) | 5, 26, 32, 45, 67 | Issue-Text dieser Aufgabe (net10/net11-Verweise) |

`docs/help/` enthält keine Treffer (kein `.NET`- oder SDK-Versionsverweis gefunden).
`docs/STAGING_WORKFLOW.md`, `docs/INSTALL_Server.md`: keine Treffer.

### C2. Anforderungs- und Projektdokumente dieser Aufgabe

- `docs/projects/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak/requirement.md` (Anforderung, enthält `net10`- und `10.0.x`-Verweise, beabsichtigt).

### C3. Protokolle und Abnahmen anderer Aufgaben (historisch, Treffer je Datei)

- `docs/projects/task/issue-207-fd729906880143ee8539fa3e046c88f4-playlists-fuer-serien-staffeln/acceptance-schritt-4.md` (1)
- `docs/projects/task/issue-207-fd729906880143ee8539fa3e046c88f4-playlists-fuer-serien-staffeln/acceptance-korrektur-nuget-aktualisierung.md` (1)
- `docs/projects/task/issue-111-6145c51699f34953bf29a244634a23e2-automatisierter-tvsender/acceptance-schritt-21.md`, `acceptance-schritt-22.md`, `acceptance-schritt-25.md`, `acceptance-schritt-26.md` (je 1)
- `docs/projects/task/issue-111-6145c51699f34953bf29a244634a23e2-automatisierter-tvsender/handover.md` (1)
- `docs/features/task/issue-387-497c3e5093ae4bc9bce609e3b706aa47-release-asset-repair-cannot-lo/plan.md` (2)
- `docs/features/task-issue-111-6145c51699f34953bf29a244634a23e2-automatisierter-tvsender-schritt-17-trailer/plan.md` (1)
- `docs/features/task-issue-111-6145c51699f34953bf29a244634a23e2-automatisierter-tvsender-schritt-11-probe-fortschritt/test-results.md` (1)

### C4. Frühere Bestandsaufnahmen und Testberichte (Artefakte, historisch)

Aus `docs/features/...` und `docs/projects/...`, Ordner `inventory/` und `inventory/test-results/`. Enthalten `net10.0`-Pfade in Testausgaben, TRX-Dateien (`*.trx`) und Logs, teilweise `10.0.x` in Tabellen.

- `docs/features/task/issue-354-521789ae2c934b89a6767f795b0f5e2a-automatisierung-wiederkehrende/inventory/test-results/baseline-test-results.trx` (5567)
- `docs/features/task/issue-354-521789ae2c934b89a6767f795b0f5e2a-automatisierung-wiederkehrende/inventory/test-results/retry-test-results.trx` (5)
- `docs/features/task/issue-354-521789ae2c934b89a6767f795b0f5e2a-automatisierung-wiederkehrende/inventory/tests.md` (2)
- `docs/features/task/issue-354-521789ae2c934b89a6767f795b0f5e2a-automatisierung-wiederkehrende/inventory/workflows.md` (1)
- `docs/features/task-issue-111-6145c51699f34953bf29a244634a23e2-automatisierter-tvsender-schritt-9-genre-auswahl/inventory/test-results/baseline-schritt9.trx` (3593)
- `docs/features/task-issue-111-6145c51699f34953bf29a244634a23e2-automatisierter-tvsender-schritt-9-genre-auswahl/inventory/tests.md` (1)
- `docs/features/task-issue-111-6145c51699f34953bf29a244634a23e2-automatisierter-tvsender-schritt-11-probe-fortschritt/inventory/tests.md` (2)
- `docs/features/task-issue-111-6145c51699f34953bf29a244634a23e2-automatisierter-tvsender-schritt-3-sendeplan-erzeugen/inventory/tests.md` (1)
- `docs/features/task-issue-111-6145c51699f34953bf29a244634a23e2-automatisierter-tvsender-schritt-7-live-tv-ui/inventory/tests.md` (1)
- `docs/features/task-issue-111-6145c51699f34953bf29a244634a23e2-automatisierter-tvsender-schritt-6-live-stream/inventory/tests.md` (1)
- `docs/features/task-issue-111-6145c51699f34953bf29a244634a23e2-automatisierter-tvsender-schritt-6-live-stream/inventory/config.md` (1)
- `docs/features/task-issue-111-6145c51699f34953bf29a244634a23e2-automatisierter-tvsender-schritt-5-programmauskunft/inventory/tests.md` (1)
- `docs/features/task-issue-111-6145c51699f34953bf29a244634a23e2-automatisierter-tvsender-schritt-26-diverse/inventory/settings-workers.md` (1)
- `docs/features/task-issue-111-6145c51699f34953bf29a244634a23e2-automatisierter-tvsender-schritt-17-trailer/inventory/tests.md` (1)
- `docs/features/task-issue-111-6145c51699f34953bf29a244634a23e2-automatisierter-tvsender-schritt-10-diagnose/inventory/tests.md` (1)
- `docs/features/task/issue-387-497c3e5093ae4bc9bce609e3b706aa47-release-asset-repair-cannot-lo/inventory/test-results/dotnet-test-run.log` (5)
- `docs/features/task/issue-387-497c3e5093ae4bc9bce609e3b706aa47-release-asset-repair-cannot-lo/inventory/test-results/dotnet-test-coverage.log` (5)
- `docs/features/task/issue-387-497c3e5093ae4bc9bce609e3b706aa47-release-asset-repair-cannot-lo/inventory/test-results/dotnet-test-baseline.log` (5)
- `docs/features/task/issue-387-497c3e5093ae4bc9bce609e3b706aa47-release-asset-repair-cannot-lo/inventory/test-results/dotnet-test-retry-single-e2e.log` (2)
- `docs/features/task/issue-387-497c3e5093ae4bc9bce609e3b706aa47-release-asset-repair-cannot-lo/inventory/scripts.md` (2)
- `docs/features/task/issue-387-497c3e5093ae4bc9bce609e3b706aa47-release-asset-repair-cannot-lo/inventory/tests.md` (1)
- `docs/features/task/issue-387-497c3e5093ae4bc9bce609e3b706aa47-release-asset-repair-cannot-lo/inventory/tags.md` (1)
- `docs/features/task/issue-387-497c3e5093ae4bc9bce609e3b706aa47-release-asset-repair-cannot-lo/inventory/release-workflow.md` (1)
- `docs/features/task/issue-387-497c3e5093ae4bc9bce609e3b706aa47-release-asset-repair-cannot-lo/inventory/actions.md` (1)
- `docs/projects/task/issue-111-6145c51699f34953bf29a244634a23e2-automatisierter-tvsender/inventory/test-results/test-results-non-e2e.trx` (2745)
- `docs/projects/task/issue-111-6145c51699f34953bf29a244634a23e2-automatisierter-tvsender/inventory/test-results/test-results-e2e.trx` (419)
- `docs/projects/task/issue-111-6145c51699f34953bf29a244634a23e2-automatisierter-tvsender/inventory/test-results/test-results-integration.trx` (2)
- `docs/projects/task/issue-111-6145c51699f34953bf29a244634a23e2-automatisierter-tvsender/inventory/tests.md` (1)

Zahlen in Klammern: Anzahl der Trefferzeilen je Datei (`git grep -c`).
