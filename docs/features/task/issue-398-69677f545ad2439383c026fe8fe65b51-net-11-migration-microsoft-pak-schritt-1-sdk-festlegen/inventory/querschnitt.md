# Querschnitt: SDK-Auswahl und Build-Konvention

Die Anforderung ändert eine projektweite Konvention: Welches .NET-SDK und welche Laufzeit jeder `dotnet`-Aufruf im Repository verwendet (lokal, in Hooks, Skripten und CI). Die Festlegung soll über `global.json` repositoryweit erfolgen. Deshalb sind hier alle Verwendungsstellen erfasst, unabhängig davon, ob sie in der Anforderung einzeln genannt sind.

Stand: HEAD `47a4a4e83015c835510bc2e254789f917f80e4c5`, Suche mit `git grep` auf getrackten Dateien. Ausgenommen: `docs/`-Historie und `.github/skills/`.

Aktuelle Umsetzung aller Stellen: SDK wird nicht über `global.json` gewählt (es gibt keine solche Datei). Die CI installiert je Job mit `actions/setup-dotnet@v6` ein `10.0.x`-SDK. Lokal und in Hooks wird das SDK des Systems verwendet (lokal `11.0.101`). Die Zielframeworks sind `net10.0`.

## A. SDK-Installation in CI (`actions/setup-dotnet`)

Details zu Pinning und Jobs: [sdk-pinning.md](sdk-pinning.md).

## B. `dotnet`-Aufrufe in Workflows

### `.github/workflows/pr-staging-ci.yml`

Job „Statische Prüfung“ (Setup 75–78):
- `.github/workflows/pr-staging-ci.yml:81` — `dotnet restore VideoPlayer.sln`. Zugehörige Funktion: Restore vor Gate 1.
- `.github/workflows/pr-staging-ci.yml:88` — `dotnet format VideoPlayer.sln --verify-no-changes --no-restore --severity error`. Gate 1 (Formatprüfung).
- `.github/workflows/pr-staging-ci.yml:91` — Gate 2: Composite Action `./.github/actions/security-scan`.
- `.github/workflows/pr-staging-ci.yml:111` — `dotnet build VideoPlayer.sln -c Debug --no-restore -p:TreatWarningsAsErrors=true` mit `WarningsNotAsErrors=NU1903%3BCS8601%3B…%3BBL0008`. Gate 3 (statische Analyse, feste Ausnahmeliste).

Job „Build und Test“ (Setup 124–127):
- `.github/workflows/pr-staging-ci.yml:130` — `dotnet restore VideoPlayer.sln`.
- `.github/workflows/pr-staging-ci.yml:133` — `dotnet build VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-restore -c Release -p:NoWarn=NU1903`.
- `.github/workflows/pr-staging-ci.yml:144` — `dotnet test … --no-build -c Release --filter "Category!=E2E&Category!=OsInterface" --collect:"XPlat Code Coverage" …`. Reguläre Tests mit Abdeckung.
- `.github/workflows/pr-staging-ci.yml:147` — `dotnet tool install -g dotnet-reportgenerator-globaltool --version 5.5.11`. Werkzeug für den Abdeckungsbericht.

Job „OS-Schnittstellen“ (Setup 204–207):
- `.github/workflows/pr-staging-ci.yml:210` — `dotnet restore VideoPlayer.sln`.
- `.github/workflows/pr-staging-ci.yml:213` — `dotnet build VideoWebPlayer.Tests/… --no-restore -c Release -p:NoWarn=NU1903`.
- `.github/workflows/pr-staging-ci.yml:216` — `pwsh VideoWebPlayer.Tests/bin/Release/net10.0/playwright.ps1 install --with-deps chromium`. Hart codierter Pfad mit `net10.0` (siehe Abschnitt D).
- `.github/workflows/pr-staging-ci.yml:219` — `dotnet test … --filter "Category=OsInterface"`.

### `.github/workflows/staging-ci.yml`

Job „Statische Prüfung“ (Setup 69–72):
- `.github/workflows/staging-ci.yml:75` — `dotnet restore VideoPlayer.sln`.
- `.github/workflows/staging-ci.yml:79` — `dotnet format VideoPlayer.sln --verify-no-changes --no-restore --severity error` (Gate 1).
- `.github/workflows/staging-ci.yml:82` — Gate 2: Composite Action `./.github/actions/security-scan`.
- `.github/workflows/staging-ci.yml:91` — `dotnet build VideoPlayer.sln -c Debug --no-restore -p:TreatWarningsAsErrors=true` mit `WarningsNotAsErrors`-Liste (Gate 3).

Job „Build und Test“ (Setup 104–107):
- `.github/workflows/staging-ci.yml:110` — `dotnet restore VideoPlayer.sln`.
- `.github/workflows/staging-ci.yml:113` — `dotnet build VideoWebPlayer.Tests/… --no-restore -c Release -p:NoWarn=NU1903`.
- `.github/workflows/staging-ci.yml:123` — `dotnet test … --no-build -c Release --filter "Category!=E2E&Category!=OsInterface" --collect:"XPlat Code Coverage" …`.
- `.github/workflows/staging-ci.yml:126` — `dotnet tool install -g dotnet-reportgenerator-globaltool --version 5.5.11`.

Job „OS-Schnittstellen“ (Setup 181–184):
- `.github/workflows/staging-ci.yml:187` — `dotnet restore VideoPlayer.sln`.
- `.github/workflows/staging-ci.yml:190` — `dotnet build VideoWebPlayer.Tests/… --no-restore -c Release -p:NoWarn=NU1903`.
- `.github/workflows/staging-ci.yml:193` — `pwsh VideoWebPlayer.Tests/bin/Release/net10.0/playwright.ps1 install --with-deps chromium` (hart codierter `net10.0`-Pfad).
- `.github/workflows/staging-ci.yml:196` — `dotnet test … --filter "Category=OsInterface"`.

### `.github/workflows/release.yml`

- `.github/workflows/release.yml:36–39` — Setup `10.0.x`.
- `.github/workflows/release.yml:95` — `dotnet restore VideoPlayer.sln`.
- `.github/workflows/release.yml:99` — `dotnet build VideoWebPlayer.Tests/… --no-restore -c Release -p:NoWarn=NU1903`.
- `.github/workflows/release.yml:116` — `dotnet test … --no-build -c Release --filter "Category!=OsInterface" …`.
- `.github/workflows/release.yml:128` — Aufruf der Composite Action `./.github/actions/build-and-package` (dort Publish, siehe Abschnitt C).

### `.github/workflows/security-scan.yml`

- `.github/workflows/security-scan.yml:29–32` — Setup `10.0.x`.
- `.github/workflows/security-scan.yml:35` — `dotnet restore VideoPlayer.sln`.
- `.github/workflows/security-scan.yml:38` — Aufruf der Composite Action `./.github/actions/security-scan`.

### Workflows ohne SDK-Bezug

- `.github/workflows/review-nuget-weekly.yml`, `review-architecture-security.yml`, `review-compliance-yearly.yml`: kein `dotnet`-Aufruf, kein Setup-Schritt, keine `10.0`-Angabe (Suche nach `dotnet`, `net10`, `10.0`, `setup-dotnet` ohne Treffer). Bestätigt die Annahme 6 der Anforderung.
- `.github/workflows/staging-to-main-promotion.yml`, `sync-staging-with-main.yml`, `verify-pr-source.yml`, `pages.yml`: ebenfalls ohne `dotnet`-Aufruf in der Suche.

## C. Composite Actions (`.github/actions/`)

- `.github/actions/build-and-package/action.yml:3` — Beschreibung „Provisions the .NET 10 SDK …“ (Text).
- `.github/actions/build-and-package/action.yml:23–26` — Setup-Schritt `Setup .NET 10`, `dotnet-version: '10.0.x'`.
- `.github/actions/build-and-package/action.yml:29` — `dotnet publish VideoWebPlayer/VideoWebPlayer.csproj -c Release -r win-x64 --self-contained true -o publish/win-x64 -p:Version=… -p:NoWarn=NU1903`. Publish für Windows.
- `.github/actions/build-and-package/action.yml:33` — `dotnet publish … -r linux-x64 --self-contained true -o publish/linux-x64 …`. Publish für Linux.
- `.github/actions/security-scan/action.yml:27` — `dotnet list "<solution>" package --vulnerable --include-transitive`. Nutzt das vom Aufrufer installierte SDK; kein eigenes Setup.
- `.github/actions/create-review-issue/`: keine .NET-Angaben.

## D. Hart codierte Zielframework-Pfade

- `.github/workflows/staging-ci.yml:193` und `.github/workflows/pr-staging-ci.yml:216` — `VideoWebPlayer.Tests/bin/Release/net10.0/playwright.ps1`. Der Pfad hängt vom Zielframework (`net10.0`) ab. Solange die Projekte `net10.0` zielen, bleibt er gültig. Die Anforderung ändert das Zielframework nicht. Die Stelle ist für den späteren TFM-Wechsel relevant (Scope-Ausschluss in der Anforderung).

## E. Hooks

- `.githooks/pre-commit:60` — `dotnet run --no-restore --project "$secret_scan_proj" -- …` (SecretScan, dynamisch per `find` gesucht). Nutzt das lokale SDK.
- `.githooks/pre-commit:69` — `dotnet run --no-restore --project "$markdown_check_proj" -- …` (MarkdownLinkCheck). Nutzt das lokale SDK.
- `.githooks/pre-push:56` — Fehlermeldung „Install the .NET 10 SDK or set SKIP_COVERAGE_HOOK=1 for this push.“ (nur Text). Anforderung: auf .NET 11 aktualisieren.
- `.githooks/pre-push:64` — `dotnet test "$repo_root/VideoWebPlayer.Tests/…csproj" --configuration Release --filter "Category!=E2E" --collect:"XPlat Code Coverage" --results-directory "$coverage_dir" …`. Lokale Abdeckungsanalyse vor dem Push. Prüft zuerst mit `command -v dotnet`, ob das SDK vorhanden ist (Zeile 55).

## F. Skripte und Batch-Dateien

- `scripts/Retry-FlakyTests.ps1:94` — `& dotnet test $TestProject -c $Configuration --no-build …`. Wiederholung flakiger Tests, nutzt das lokale SDK.
- `scripts/lib/TestDiscovery.ps1:23` — `& dotnet test $ProjectPath -c $Configuration --no-build --list-tests --filter "Category=Flaky"`. Testerkennung.
- `build_script.bat:4` — `dotnet build "c:\Users\Martin\Documents\Repositories\VideoPlayer\VideoWebPlayer.Maui\VideoWebPlayer.Maui.csproj" -f net9.0-android --no-restore`. Altbestand: Das Projekt `VideoWebPlayer.Maui` existiert nicht im Repository (`git ls-files` ohne Treffer für „maui“). Die Stelle ist nicht Teil der CI. Die Anforderung nennt sie nicht; sie wird hier nur als Fundstelle geführt.

## G. Projektdateien

Siehe [projektdateien.md](projektdateien.md) (`TargetFramework` je Projekt, nicht Teil der Änderung).

## Hinweise

- Keine Verwendung von `Directory.Build.props`, `Directory.Build.targets`, `Directory.Packages.props`, `*.rsp` oder `dotnet-tools.json` im Repository (`git ls-files`). Eine `global.json` existiert nicht.
- Die Liste ist eine Bestandsaufnahme. Welche Stellen später angepasst werden, ist nicht Gegenstand dieses Dokuments.
