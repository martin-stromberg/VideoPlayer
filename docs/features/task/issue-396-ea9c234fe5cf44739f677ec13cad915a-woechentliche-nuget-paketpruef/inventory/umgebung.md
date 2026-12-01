# Werkzeug- und Umgebungsbestand

## .NET SDK

| Was | Stand |
|-----|-------|
| Installierte SDKs | `10.0.404`, `11.0.100` (`C:\Program Files\dotnet\sdk`) |
| `dotnet --version` (kein `global.json` → höchstes SDK) | `11.0.100` |
| `global.json` | **nicht vorhanden** — kein Versionspinning im Repo |
| CI-SDK | `actions/setup-dotnet@v6` mit `dotnet-version: '10.0.x'` in allen Workflows |
| Target Framework | `net10.0` in allen 6 Projekten |
| Laufzeit im Testhost | .NET 10.0.15 (xUnit-Adapter-Meldung im Testlauf) |

Auffälligkeit: lokal löst SDK 11.0.100 auf, die CI baut mit 10.0.x. Für diese
Wartungsaufgabe unkritisch, aber `dotnet list package`-Ausgaben können zwischen
SDK-Hauptversionen geringfügig abweichen.

## `dotnet list package`-Machbarkeit (geprüft, ohne Prüflauf auszuführen)

- `dotnet restore VideoPlayer.sln` — **erfolgreich** (alle 6 Projekte,
  inkl. `msTools.*` aus `lib/packages`), 2026-12-01.
- `dotnet list VideoPlayer.sln package` — **erfolgreich**, listet Top-Level- und
  auto-referenzierte Pakete je Projekt.
- nuget.org erreichbar (HTTP 200 auf `api.nuget.org/v3/index.json`).
- Flags `--outdated`, `--vulnerable`, `--deprecated`, `--include-transitive`
  gehören zum Standardumfang des Befehls in SDK 11.0.100 und werden bereits
  produktiv in `.github/actions/security-scan` genutzt (dort
  `--vulnerable --include-transitive` auf `VideoPlayer.sln`).
- Voraussetzung für `--vulnerable`/`--outdated` ist ein erfolgreicher Restore —
  gegeben.

## Git / Arbeitsstand

- Branch: `task/issue-396-ea9c234fe5cf44739f677ec13cad915a-woechentliche-nuget-paketpruef`
- HEAD: `0f6f470` („DateTimeKind.Utc für alle UTC-DateTime-Spalten per
  EF-Konvention (Issue #270) (#394)")
- Uncommittete Änderungen zum Zeitpunkt der Bestandsaufnahme: nur die neuen,
  untracked Lifecycle-Dateien unter
  `docs/features/task/issue-396-.../` (`requirement.md`, `todo.md`,
  `inventory*`). Keine Änderungen an Produktiv- oder Testcode.

## Testinfrastruktur

- Playwright-Browser lokal vorhanden (`%LOCALAPPDATA%\ms-playwright`:
  chromium-1200/1228/1234/1248/1255, headless shells, ffmpeg-1011/1013,
  firefox-1538, webkit-2336). Für `Microsoft.Playwright 1.65.1` ist
  chromium-1255 das passende Bundle — vorhanden.
- Git-Hooks unter `.githooks/` (pre-commit/pre-push, Python-Skripte;
  csproj-xmldoc-check, translation-check u. a.) — für `.csproj`-Änderungen
  potenziell relevant (`csproj-xmldoc-check.py`).
