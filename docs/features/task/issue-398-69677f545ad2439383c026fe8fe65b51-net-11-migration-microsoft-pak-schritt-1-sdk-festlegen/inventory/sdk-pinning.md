# SDK-Pinning und Build-Umgebung

Stand: HEAD `47a4a4e83015c835510bc2e254789f917f80e4c5`, Zeitpunkt siehe [tests.md](tests.md).

## global.json

Nicht vorhanden. `git ls-files` findet keine `global.json` im Repository. Die Anforderung verlangt, sie im Wurzelverzeichnis neu anzulegen.

Weitere SDK-steuernde Dateien: keine `Directory.Build.props`, `Directory.Build.targets`, `Directory.Packages.props`, `*.rsp` oder `dotnet-tools.json` (geprüft mit `git ls-files`).

## Lokale Umgebung zum Zeitpunkt der Bestandsaufnahme

Quelle: `dotnet --version`, `dotnet --list-runtimes` (Datei `test-results/ausgangszustand.txt`).

- SDK-Version: `11.0.101` (`C:\Program Files\dotnet\sdk`). Einzige installierte SDK-Version. Ein 10.x-SDK ist lokal nicht installiert.
- Laufzeiten (Auszug, relevant für `net10.0`-Ziele): `Microsoft.NETCore.App 10.0.16`, `Microsoft.AspNetCore.App 10.0.16`, `Microsoft.WindowsDesktop.App 10.0.16`.
- Weitere Laufzeiten: `Microsoft.NETCore.App`/`AspNetCore.App` 8.0.34, 9.0.23 und 11.0.1 (und `WindowsDesktop.App` 8.0.34, 9.0.23, 10.0.16, 11.0.1).
- Da nur das 11er-SDK vorhanden ist und die Projekte `net10.0` zielen, wird ohne `global.json` mit dem 11er-SDK für `net10.0` gebaut. Das ist die aktuelle Festlegung durch die Systeminstallation, keine Repository-Festlegung.

## CI-Pinning mit `actions/setup-dotnet`

Alle Stellen verwenden `actions/setup-dotnet@v6` mit `dotnet-version: '10.0.x'`. Damit wird in jedem Job ein 10er-SDK installiert. Ein Build mit einem 10er-SDK findet dadurch in der CI derzeit statt.

| Datei | Zeile(n) | Job bzw. Verwendung |
|---|---|---|
| `.github/actions/build-and-package/action.yml` | 23–26 | Composite Action (Publish win-x64/linux-x64) |
| `.github/workflows/pr-staging-ci.yml` | 75–78 | Job Statische Prüfung (Gate 1 und 3) |
| `.github/workflows/pr-staging-ci.yml` | 124–127 | Job Build und Test |
| `.github/workflows/pr-staging-ci.yml` | 204–207 | Job OS-Schnittstellen |
| `.github/workflows/staging-ci.yml` | 69–72 | Job Statische Prüfung |
| `.github/workflows/staging-ci.yml` | 104–107 | Job Build und Test |
| `.github/workflows/staging-ci.yml` | 181–184 | Job OS-Schnittstellen |
| `.github/workflows/release.yml` | 36–39 | Release-Workflow (vor Build-Aktion und Tests) |
| `.github/workflows/security-scan.yml` | 29–32 | Wöchentliche Sicherheitsprüfung |

Summe: 9 Pinning-Stellen in 5 Dateien (1 Composite Action, 4 Workflows).

Die Anforderung nennt die Stellen `pr-staging-ci.yml` (75–78, 124–127, 204–207), `staging-ci.yml` (69–72, 104 ff. und weitere), `release.yml` (36–39), `security-scan.yml` (29–32) und die Composite Action (23–26). Die Zeilennummern stimmen mit dem Stand überein.

## Ausnahmeliste der statischen Analyse (Gate 3)

In `pr-staging-ci.yml:111` und `staging-ci.yml:91` (`dotnet build … -p:TreatWarningsAsErrors=true`) wird `WarningsNotAsErrors` als `NU1903%3BCS8601%3BCS8602%3BCS8603%3BCS8604%3BCS8618%3BCS8620%3BCS8629%3BCS0436%3BCS0414%3BBL0008` übergeben. Die Liste enthält NU1903 und die übrigen Codes der Anforderung. NU1902 ist in dieser Liste nicht enthalten. Das ist ein Befund des Ist-Zustands: Der Ausgangslauf der Gate-3-Befehlsfolge bricht bei NU1902 ab (siehe [tests.md](tests.md)).

## Build-Befunde mit Bezug zur SDK-Festlegung

- Der Restore-Schritt (`dotnet restore VideoPlayer.sln`) gibt NU1902/NU1903-Befunde als Warnung aus und endet mit Exit 0.
- Build-Läufe mit `-p:TreatWarningsAsErrors=true` (lokal wörtlich und Gate 3) brechen mit NU1902/NU1903 als Fehler ab. Details und Log-Nachweise: [tests.md](tests.md).
- Die Projekte setzen `TreatWarningsAsErrors` nicht selbst (geprüft mit `git grep`, und `dotnet msbuild -getProperty` liefert `TreatWarningsAsErrors=false`).

## Lokale Build-Skripte

- `build_script.bat:4`: `dotnet build "c:\Users\Martin\Documents\Repositories\VideoPlayer\VideoWebPlayer.Maui\VideoWebPlayer.Maui.csproj" -f net9.0-android --no-restore`. Altbestand. Das Projekt liegt nicht im Repository. Die Stelle ist nicht Teil der Anforderung, wird hier nur als Fundstelle geführt.
