# Bestandsaufnahme – Nachbesserung Entwicklungsschritt 1

Stand: Branch `task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-1-sdk-festlegen`, SDK 11.0.101 (`dotnet --version`).
Reine Faktensammlung, ohne Bewertung und ohne Lösungsvorschlag.

Detaildokumente:
- [dotnet-list-vulnerable.txt](inventory/dotnet-list-vulnerable.txt): rohe Ausgabe von `dotnet list VideoPlayer.sln package --vulnerable --include-transitive`
- [dotnet-list-packages-transitive.txt](inventory/dotnet-list-packages-transitive.txt): vollständige Paketliste inkl. Transitiver je Projekt
- [dotnet-nuget-why.txt](inventory/dotnet-nuget-why.txt): `dotnet nuget why` für die vier betroffenen Pakete, je Projekt
- [hot-reload-fundstellen.txt](inventory/hot-reload-fundstellen.txt): Volltreffer der Hot-Reload-Suche im Repository und im installierten SDK
- [test-results/](inventory/test-results/): bestehende Logs der früheren Abnahmeprüfung (unverändert)

---

## 1. Projektdateien

Solution: `VideoPlayer.sln` (einzige `.sln` im Repository-Root).

Es gibt **keine** `Directory.Build.props`, `Directory.Build.targets` und `Directory.Packages.props` im Repository-Root (Suche per `ls Directory.*`: keine Treffer). Zentrale Paketverwaltung (`ManagePackageVersionsCentrally`) ist damit nicht aktiv; die Versionen stehen in den einzelnen Projektdateien.

### 1.1 `VideoWebPlayer/VideoWebPlayer.csproj` (Sdk `Microsoft.NET.Sdk.Web`)

- `TargetFramework` `net10.0`, `Nullable` enable, `ImplicitUsings` enable, `GenerateDocumentationFile` true, `WarningsAsErrors` 1591.
- Keine Hot-Reload-bezogene MSBuild-Property (weder `EnableHotReloadInRuntimeConfigDevFile`, `HotReloadEnabled` noch `DOTNET_WATCH`).
- Benutzt `Microsoft.AspNetCore.App`-Framework-Verweis (Assets `Microsoft.AspNetCore.App.Internal.Assets` laut `dotnet list`: `[10.0.16, )` aufgelöst 10.0.16).
- PackageReferences (direkt):

| Paket | Version |
|---|---|
| Microsoft.AspNetCore.Authentication.JwtBearer | 10.0.15 |
| Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore | 10.0.15 |
| Microsoft.AspNetCore.Identity.EntityFrameworkCore | 10.0.15 |
| Microsoft.EntityFrameworkCore.Design (PrivateAssets all) | 10.0.15 |
| Microsoft.EntityFrameworkCore.Sqlite | 10.0.15 |
| Microsoft.EntityFrameworkCore.Tools (PrivateAssets all) | 10.0.15 |
| Makaretu.Dns.Multicast.New | 0.38.0 |
| Nito.AsyncEx | 5.1.2 |
| QRCoder | 1.9.0 |
| SharpCompress | 0.50.12 |
| SkiaSharp | 4.158.0 |
| SkiaSharp.NativeAssets.Linux.NoDependencies | 4.158.0 |
| SSH.NET | 2026.0.1 |
| SQLitePCLRaw.lib.e_sqlite3 | 3.53.3 |
| Serilog.AspNetCore | 10.0.0 |
| Serilog.Settings.Configuration | 10.0.1 |
| Serilog.Sinks.Console | 6.1.1 |
| Serilog.Sinks.File | 7.0.0 |
| System.IdentityModel.Tokens.Jwt | 8.23.0 |
| msTools.Backup | 1.1.0-RC.4 |
| msTools.Updater | 0.11.0-rc.6 |

- ProjectReference: `..\VideoWebPlayer.Client\VideoWebPlayer.Client.csproj`.
- Weitere Elemente: `InternalsVisibleTo` für `VideoWebPlayer.Tests`; `DbSet`-Items; `EmbeddedResource` `Assets\LiveStreamStandby\*.ts`; Targets `CopyStandardSourcesDemoData` und `GenerateReleaseMetadata` (AfterTargets Build;Publish).
- `Microsoft.Bcl.Cryptography` 10.0.2 ist in diesem Projekt **nicht** direkt referenziert, sondern transitiv (siehe Abschnitt 3).

### 1.2 `VideoWebPlayer.Client/VideoWebPlayer.Client.csproj` (Sdk `Microsoft.NET.Sdk`)

- `TargetFramework` `net10.0`, `GenerateDocumentationFile` true, `WarningsAsErrors` CS1591.
- Keine Hot-Reload-Property.
- PackageReferences (direkt):
  - Microsoft.Extensions.Logging.Abstractions 10.0.15
  - Microsoft.Extensions.Http 10.0.15
  - Microsoft.Extensions.Configuration.Abstractions 10.0.15
- Keine ProjectReference.

### 1.3 `VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` (Sdk `Microsoft.NET.Sdk`)

- `TargetFramework` `net10.0`, `IsTestProject` true.
- Keine Hot-Reload-Property.
- PackageReferences (direkt):

| Paket | Version |
|---|---|
| bunit | 2.15.2 |
| Microsoft.AspNetCore.Mvc.Testing | 10.0.15 |
| Microsoft.EntityFrameworkCore.InMemory | 10.0.15 |
| Microsoft.EntityFrameworkCore.Sqlite | 10.0.15 |
| Microsoft.Extensions.Logging.Abstractions | 10.0.15 |
| Microsoft.NET.Test.Sdk | 18.12.0 |
| Microsoft.Playwright | 1.65.1 |
| Moq | 4.21.0 |
| xunit.v3 | 3.2.2 |
| xunit.runner.visualstudio | 3.1.5 |
| msTools.Updater | 0.11.0-rc.6 |
| SQLitePCLRaw.lib.e_sqlite3 | 3.53.3 |
| coverlet.collector (PrivateAssets all) | 10.1.1 |

- ProjectReference: `..\VideoWebPlayer\VideoWebPlayer.csproj`.

### 1.4 Hot-Reload-relevante Einstellungen im Repository

Die Suche (Details: [hot-reload-fundstellen.txt](inventory/hot-reload-fundstellen.txt)) nach `DOTNET_WATCH`, `HotReload`, `DOTNET_MODIFIABLE`, `DOTNET_HOTRELOAD`, `dotnet-browser-tools`, `_framework/`, `hot-reload`, `EnableHotReload` in `.cs`, `.csproj`, `.props`, `.targets`, `.json`, `.ps1`, `.yml`, `.sh`, `.config`, `.razor`, `.cshtml`, `.js`, `.md`, `.ts` (ohne bin/obj/artifacts/test-results) liefert:

- Keine Treffer in Projektdateien, Build-Dateien, CI-Workflows (`.github/workflows/*.yml`) oder Test-Code.
- `VideoWebPlayer/Components/App.razor:27`: `<script src="_framework/blazor.web.js"></script>` (regulärer Blazor-Web-Skriptverweis, kein Hot-Reload-Bezug im Text).
- Nur Dokumentationsfundstellen: `acceptance-schritt-1.md` (Abnahmebericht des Schritts 1, s. u.), sowie ältere Issue-Dokumente unter `docs/features/task/issue-356-…` und `docs/features/task/issue-387-…`, die dieselbe 404-Signatur beschreiben.

`VideoWebPlayer/Properties/launchSettings.json`: Profile `http` (`applicationUrl` `http://localhost:5039`, `ASPNETCORE_ENVIRONMENT=Development`) und `IIS Express` (`ASPNETCORE_ENVIRONMENT=Development`). Keine Hot-Reload-Variable, keine `DOTNET_WATCH`-Variable.

Im installierten SDK 11.0.101 (außerhalb des Repositorys), Fundstellen:
- `C:\Program Files\dotnet\sdk\11.0.101\Sdks\Microsoft.NET.Sdk\targets\Microsoft.NET.Sdk.targets:86`: `EnableHotReloadInRuntimeConfigDevFile` wird auf `true` gesetzt, wenn die Eigenschaft leer und `Configuration` = `Debug` ist. Zeile 88 und 428 hängen daran `GenerateRuntimeConfigDevFile` bzw. die Hot-Reload-Runtime-Optionen.
- `C:\Program Files\dotnet\sdk\11.0.101\Sdks\Microsoft.NET.Sdk.StaticWebAssets\targets\Microsoft.NET.Sdk.StaticWebAssets.HotReload.targets:30-31`: `_HotReloadBrowserToolsEnabled` übernimmt `EnableHotReloadInRuntimeConfigDevFile`, bzw. ist `true` bei `Debug`. Zeile 75: Die Browser-Tools-Assets werden nur definiert, wenn diese Variable `true` ist. Standard-Route laut Zeile 21-22: `/_framework/dotnet-browser-tools/hot-reload-settings.json`.

### 1.5 Global.json

`global.json` (Repository-Root):
```json
{
  "sdk": {
    "version": "11.0.101",
    "rollForward": "latestFeature",
    "allowPrerelease": false
  }
}
```
SDK-Version entspricht der Vorgabe 11.0.101.

---

## 2. Sicherheitsbefund `dotnet list --vulnerable`

Befehl: `dotnet list VideoPlayer.sln package --vulnerable --include-transitive` (Exit 0). Rohausgabe: [dotnet-list-vulnerable.txt](inventory/dotnet-list-vulnerable.txt).

Ausgabe-Zusammenfassung (Warnungen NU1902/NU1903 aus Restore und Liste):

| Projekt | Paket | Art | Aufgelöst | Schweregrad | Advisory |
|---|---|---|---|---|---|
| VideoWebPlayer | Microsoft.AspNetCore.Identity.EntityFrameworkCore | direkt | 10.0.15 | Moderate | GHSA-47j5-f64q-w7xc |
| VideoWebPlayer | Microsoft.Bcl.Cryptography | transitiv | 10.0.2 | High | GHSA-jhxf-6qff-p2jg |
| VideoWebPlayer.Tests | Microsoft.AspNetCore.Identity.EntityFrameworkCore | transitiv (über VideoWebPlayer) | 10.0.15 | Moderate | GHSA-47j5-f64q-w7xc |
| VideoWebPlayer.Tests | Microsoft.Bcl.Cryptography | transitiv | 10.0.2 | High | GHSA-jhxf-6qff-p2jg |
| VideoWebPlayer.Tests | Microsoft.Extensions.Identity.Core | transitiv | 10.0.15 | Moderate | GHSA-47j5-f64q-w7xc |
| VideoWebPlayer.Tests | Microsoft.Extensions.Identity.Core | transitiv | 10.0.15 | High | GHSA-fq9x-gv3c-8fxr |
| VideoWebPlayer.Tests | Microsoft.Extensions.Validation | transitiv | 10.0.13 | High | GHSA-rqwp-67g9-2w53 |

VideoWebPlayer.Client: laut Ausgabe keine anfälligen Pakete.

Zuordnung der vier genannten Advisories zu Paketen:

| Advisory | Paket(e) | Eindeutig? |
|---|---|---|
| GHSA-47j5-f64q-w7xc (Moderate) | Microsoft.AspNetCore.Identity.EntityFrameworkCore 10.0.15 (App, direkt; Tests, transitiv) **und** Microsoft.Extensions.Identity.Core 10.0.15 (Tests, transitiv) | Ja, aber betrifft zwei Pakete |
| GHSA-jhxf-6qff-p2jg (High) | Microsoft.Bcl.Cryptography 10.0.2 | Ja |
| GHSA-rqwp-67g9-2w53 (High) | Microsoft.Extensions.Validation 10.0.13 | Ja |
| GHSA-fq9x-gv3c-8fxr (High) | Microsoft.Extensions.Identity.Core 10.0.15 | Ja |

Die vier Advisories betreffen insgesamt vier verschiedene Pakete: Microsoft.AspNetCore.Identity.EntityFrameworkCore, Microsoft.Bcl.Cryptography, Microsoft.Extensions.Identity.Core, Microsoft.Extensions.Validation. Eine Ausnahme: GHSA-47j5-f64q-w7xc trifft zwei Pakete (AspNetCore.Identity.EntityFrameworkCore und Extensions.Identity.Core).

"Patched Versions" laut NuGet/GitHub-Advisory: Die `dotnet list`-Ausgabe enthält keine Angabe dazu. Diese Bestandsaufnahme hat die Patch-Versionen nicht ermittelt. Die Abnahmeprüfung nennt 10.0.16 als Vermutung, ohne Belegung.

Zusätzlich vom Abnahmebericht genannt, in dieser Bestandsaufnahme nicht eigenständig geprüft: Veröffentlichungszeitpunkte der Advisories (`published_at` 2026-12-10, laut `acceptance-schritt-1.md`).

---

## 3. Direkt oder transitiv (`dotnet nuget why`)

Rohausgabe: [dotnet-nuget-why.txt](inventory/dotnet-nuget-why.txt).

- **Microsoft.AspNetCore.Identity.EntityFrameworkCore 10.0.15**: direkt in `VideoWebPlayer.csproj`. In `VideoWebPlayer.Tests` transitiv über `VideoWebPlayer`.
- **Microsoft.Extensions.Identity.Core 10.0.15**: nicht direkt referenziert. Kette in Tests: `VideoWebPlayer` → `Microsoft.AspNetCore.Identity.EntityFrameworkCore@10.0.15` → `Microsoft.Extensions.Identity.Stores@10.0.15` → `Microsoft.Extensions.Identity.Core@10.0.15`. Im App-Projekt nicht vorhanden.
- **Microsoft.Bcl.Cryptography 10.0.2**: nicht direkt referenziert. In beiden Projekten transitiv über `Microsoft.IdentityModel.Tokens@8.23.0`, das u. a. von `Microsoft.AspNetCore.Authentication.JwtBearer@10.0.15` (über `Microsoft.IdentityModel.Protocols.OpenIdConnect@8.19.2`) und von `System.IdentityModel.Tokens.Jwt@8.23.0` (direkt in `VideoWebPlayer.csproj`) gezogen wird.
- **Microsoft.Extensions.Validation 10.0.13**: nicht direkt referenziert. In `VideoWebPlayer.Tests` transitiv über `bunit@2.15.2` → `Microsoft.AspNetCore.Components.Web@10.0.13` / `…Components.Forms@10.0.13`, sowie `Microsoft.AspNetCore.Components.WebAssembly@10.0.13` und `…WebAssembly.Authentication@10.0.13`. Im App-Projekt keine Abhängigkeit.

Ergänzend aus `dotnet list package --include-transitive` (Datei [dotnet-list-packages-transitive.txt](inventory/dotnet-list-packages-transitive.txt)): Die Versionen der Microsoft.AspNetCore.*-Komponenten im Testprojekt sind teilweise `10.0.13`, die Identity-/EF-Pakete `10.0.15`. Diese Mischung kommt aus den Abhängigkeiten, nicht aus direkten Verweisen.

---

## 4. E2E-Testaufbau

- Test-Infrastruktur: xUnit v3 (`xunit.v3` 3.2.2), Playwright (`Microsoft.Playwright` 1.65.1), bUnit (2.15.2), `Microsoft.AspNetCore.Mvc.Testing` 10.0.15.
- Der Testaufbau ist ein **Playwright-Browser gegen einen Server, den der Test selbst startet**. Die Hilfsklassen in `VideoWebPlayer.Tests/Helpers/` nutzen `WebApplicationFactory<global::Program>` mit `WithWebHostBuilder` und `UseUrls("http://127.0.0.1:0")` (Freier Port), u. a. in `PlaylistsE2ETestBase.cs`, `MediaBoxContextMenuE2ETestBase.cs`, `PairingWebApplicationFactory.cs`, `DeviceClientTestBase.cs`, `LocalMediaPlaylistE2ETestBase.cs`, `PairingExchangeContractTestBase.cs`. `MediaBoxContextMenuE2ETestBase.cs` ruft zusätzlich `_factory.UseKestrel()` und `_factory.StartServer()` auf. `FfmpegPackageServer.cs` ist ein eigener Kestrel-Loopback-Host auf `127.0.0.1:0`.
- Umgebung der Testserver: `builder.UseEnvironment("Testing")` in `PlaylistsE2ETestBase.cs:56` und `MediaBoxContextMenuE2ETestBase.cs:47`. Eine Datei `appsettings.Testing.json` existiert im App-Projekt.
- Die 7 betroffenen Tests (laut Abnahmebericht; Klassen in `VideoWebPlayer.Tests/`):
  - `ProgramSettingsE2ETests.cs`: `Admin_EntersInvalidDiscoveryPublicBaseUrl_ValidationBlocksSave`, `Admin_SavesDiscoveryPublicBaseUrl_AndSettingPersists`, `Admin_TogglesMdnsAdvertisement_AndSettingPersists`, `NonAdmin_GetsNotAuthorized_OnProgramSettings`
  - `UpdatesPageE2ETests.cs`: `Updates_Page_Remains_Usable_On_Mobile_Viewport`
  - `MediaSourceSwitchE2ETests.cs`: `User_Can_Switch_Source_From_Menu_And_Sees_Only_Selected_Source_Titles`
  - `UnlockedSourceE2ETests.cs`: `Regular_User_Can_Open_Unlock_Source_And_Only_Unlocked_Entries_Are_Shown`
- Fehlerbild laut Abnahmebericht: `Assert.Empty() Failure`, Browser-Konsole zeigt `404 http://127.0.0.1:<port>/_framework/dotnet-browser-tools/hot-reload-settings.json`.
- Die Tests setzen selbst **keine** Umgebungsvariable und keine MSBuild-Property für Hot Reload (Suche: keine Treffer für `DOTNET_WATCH`/`HotReload` im Testcode).

---

## 5. Dokumentation und Projektstruktur (Fundstellen)

Schritt-Ordner: `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-1-sdk-festlegen/`
- `requirement.md`, `todo.md`, `review.md`, `review-code.md`, `review-usability.md`, `license-check.md`, `test-results.md`
- `inventory/` (dieses Dokument) mit `test-results/` (Logs der früheren Abnahmeprüfung: `build-*-baseline.log`, `rerun-2-*.log`, `test-*-baseline.log`, `restore-baseline.log`, `diag-build-release-verbose.log`) — unverändert

Projektordner: `docs/projects/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak/`
- `handover.md` (Bearbeiter-Tabelle: Schritt 1, Claude, Status „fertig“, seit 2026-12-12) — projektweites Handover
- `steps.md`, `requirement.md`, `todo.md`, `status.html`
- `acceptance-schritt-1.md` (Status „Abweichungen gefunden“; beschreibt den Hot-Reload-Befund und den Gate-2-Befund)
- `project-plan.md`, `project-plan-check.md`, `project-plan-check.1.md`, `project-plan-check.2.md`
- `inventory.md`, `inventory/` (u. a. `packages.md`, `sdk-pinning.md`, `tests.md`, `net10-fundstellen.md`, `ef-core-und-backup.md`, `logic.md`, `serilog.md`, `test-results/`)

Release Notes: `docs/RELEASE_NOTES.md` (Abschnitt „Important Notes Before Update“ mit Eintrag zum .NET-11-SDK, Issue #398, Schritt 1).

Handover-Vorlage: `docs/projects/HANDOVER_VORLAGE.md`.

Hilfe-Dokumentation: `docs/help/` (nicht gesucht, da nicht Teil der Vorgabe).

---

## 6. Quellen-Vermerk

- Befehle: `dotnet --version`, `dotnet list VideoPlayer.sln package --vulnerable --include-transitive`, `dotnet list VideoPlayer.sln package --include-transitive`, `dotnet nuget why` je Projekt und Paket, `grep`/`ls`/`cat` auf Repository-Dateien.
- Keine Änderungen an Quelldateien, keine Build- oder Testläufe, keine Änderungen an bestehenden Logs.
