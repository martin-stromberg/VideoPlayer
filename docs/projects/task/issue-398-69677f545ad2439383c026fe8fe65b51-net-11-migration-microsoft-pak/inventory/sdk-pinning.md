# SDK-Pinning und Build-Umgebung

Stand: HEAD `e13c1560f08c81aa684cd9118bf76c70996b24ef`.

## global.json

Nicht vorhanden. Im Repository-Wurzelverzeichnis und in den Projektverzeichnissen gibt es keine `global.json` (geprüft mit `git ls-files`).

## Lokale Umgebung zum Zeitpunkt der Bestandsaufnahme

- Installierte SDKs: `11.0.101 [C:\Program Files\dotnet\sdk]` (einzige Version). `dotnet --version` liefert `11.0.101`.
- Das Projekt zielt aber auf `net10.0`. Ein SDK 11 baut net10-Projekte, ohne dass ein Pinning existiert. Die Auswahl ist daher nicht durch `global.json` festgelegt.

## CI-Pinning mit `actions/setup-dotnet`

Alle Stellen verwenden `actions/setup-dotnet@v6` und `dotnet-version: '10.0.x'`.

| Datei | Zeile(n) | Ausschnitt |
|---|---|---|
| `.github/actions/build-and-package/action.yml` | 23-26 | Step `Setup .NET 10`, `uses: actions/setup-dotnet@v6`, `dotnet-version: '10.0.x'` (Zeile 26); Beschreibung Zeile 3 |
| `.github/workflows/pr-staging-ci.yml` | 75-78 | Step `Setup .NET 10`, `dotnet-version: '10.0.x'` |
| `.github/workflows/pr-staging-ci.yml` | 124-127 | Step `Setup .NET 10`, `dotnet-version: '10.0.x'` |
| `.github/workflows/pr-staging-ci.yml` | 204-207 | Step `Setup .NET 10`, `dotnet-version: '10.0.x'` |
| `.github/workflows/release.yml` | 36-39 | Step `Setup .NET 10`, `dotnet-version: '10.0.x'` |
| `.github/workflows/security-scan.yml` | 29-32 | Step `Setup .NET 10`, `dotnet-version: '10.0.x'` |
| `.github/workflows/staging-ci.yml` | 69-72 | Step `Setup .NET 10`, `dotnet-version: '10.0.x'` |
| `.github/workflows/staging-ci.yml` | 104-107 | Step `Setup .NET 10`, `dotnet-version: '10.0.x'` |
| `.github/workflows/staging-ci.yml` | 181-184 | Step `Setup .NET 10`, `dotnet-version: '10.0.x'` |

Summe: 9 Pinning-Stellen in 5 Dateien (1 Composite Action, 4 Workflows).

## Weitere Stellen mit SDK-Bezug

- `.githooks/pre-push:56`: Fehlermeldung `Install the .NET 10 SDK or set SKIP_COVERAGE_HOOK=1` (Text, kein Pinning).
- `.github/actions/security-scan/action.yml:6`: Kommentar, dass das Restore bereits gelaufen ist (kein SDK-Pinning).
- Die Workflows rufen `dotnet restore VideoPlayer.sln` auf (`pr-staging-ci.yml` 81, 130, 210; `release.yml` 95; `security-scan.yml` 35; `staging-ci.yml` 75, 110, 187).
- Die Workflows rufen `dotnet build` / `dotnet test` mit `-c Debug` bzw. `-c Release` auf (siehe `tests.md`, Befehlsliste).

## Lokale Build-Skripte

- `build_script.bat:4`: `dotnet build "c:\Users\Martin\Documents\Repositories\VideoPlayer\VideoWebPlayer.Maui\VideoWebPlayer.Maui.csproj" -f net9.0-android --no-restore`. Das Skript zeigt auf einen MAUI-Projektpfad und das TFM `net9.0-android`, der aktuelle Repository-Stand enthält keine MAUI-Projekte. Dieser Befund ist ein Altbestand, keine Bewertung.
