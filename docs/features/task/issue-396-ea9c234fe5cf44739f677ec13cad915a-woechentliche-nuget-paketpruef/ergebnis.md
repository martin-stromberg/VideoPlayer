# Ergebnis: Wöchentliche NuGet-Paketprüfung (2026-W49, Issue #396)

**Laufzeitpunkt:** 2026-12-01
**Branch:** `task/issue-396-ea9c234fe5cf44739f677ec13cad915a-woechentliche-nuget-paketpruef`
**SDK lokal:** 11.0.100 (kein `global.json`; CI nutzt 10.0.x)
**Quellen:** `dotnet list VideoPlayer.sln package --outdated/--vulnerable --include-transitive/--deprecated` + nuget.org-/Repo-Recherche je Paket.

## Zusammenfassung

- **Vulnerability-Scan (`--vulnerable --include-transitive`):** keine anfälligen Pakete in allen 6 Projekten — vor und nach den Updates. Hinweis: NuGet-Audit kannte das SharpCompress-Advisory GHSA-5rmx-wmjg-v3rg zum Laufzeitpunkt (noch) nicht; der Fix wird über das Update auf 0.50.12 dennoch eingespielt (siehe Tabelle).
- **Deprecated-Scan:** keine veralteten/eingestellten Pakete gemeldet.
- **Angewendete Updates (3 Version-Attribute):** SharpCompress 0.50.12, SkiaSharp 4.158.0 + SkiaSharp.NativeAssets.Linux.NoDependencies 4.158.0 (versionsgleich, Kopplungsregel).
- **Dokumentiert, nicht angewendet:** alle Major-Kandidaten (11.0.0-Linie der Microsoft-Stackpakete, Serilog 11.0.0, xunit.v3 4.x), `Makaretu.Dns.Multicast.New` (Pflege fraglich, kein Update), `msTools.*` (kein neueres `.nupkg` im lokalen Feed).
- **Verifikation:** `dotnet restore` fehlerfrei; `dotnet build VideoPlayer.sln` Debug **und** Release jeweils 0 Fehler / 139 Warnungen (Baseline-konform). Testsuite ungefiltert: 3000/3011 grün, 2 Skips — einziger verbleibender Fehlschlag ist der dokumentierte kalenderabhängige preexisting Fehlschlag (siehe Abschnitt „Testabgleich").

## Ergebnistabelle (alle 40 direkten PackageReference-Einträge)

### `VideoWebPlayer/VideoWebPlayer.csproj`

| Paket | Alt | Neu/Latest | Update-Typ | Advisory/Security | Pflegestatus/Nachfolger | Breaking-Change-Hinweis | Risikostufe | Aktion |
|-------|-----|-----------|------------|-------------------|--------------------------|--------------------------|-------------|--------|
| `Microsoft.AspNetCore.Authentication.JwtBearer` | 10.0.15 | 11.0.0 | Major | kein Befund | aktiv gepflegt (Microsoft); 10.0.15 = neuestes 10.0.x | Major; erfordert TFM `net11.0` | hoch | dokumentiert (siehe „Risikoreiche Empfehlungen") |
| `Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore` | 10.0.15 | 11.0.0 | Major | kein Befund | aktiv gepflegt; 10.0.15 = neuestes 10.0.x | Major; `net11.0` | hoch | dokumentiert |
| `Microsoft.AspNetCore.Identity.EntityFrameworkCore` | 10.0.15 | 11.0.0 | Major | kein Befund | aktiv gepflegt; 10.0.15 = neuestes 10.0.x | Major; `net11.0` | hoch | dokumentiert |
| `Microsoft.EntityFrameworkCore.Design` | 10.0.15 | 11.0.0 | Major | kein Befund | aktiv gepflegt; 10.0.15 = neuestes 10.0.x | Major; `net11.0` | hoch | dokumentiert |
| `Microsoft.EntityFrameworkCore.Sqlite` | 10.0.15 | 11.0.0 | Major | kein Befund | aktiv gepflegt; 10.0.15 = neuestes 10.0.x | Major; `net11.0` | hoch | dokumentiert |
| `Microsoft.EntityFrameworkCore.Tools` | 10.0.15 | 11.0.0 | Major | kein Befund | aktiv gepflegt; 10.0.15 = neuestes 10.0.x | Major; `net11.0` | hoch | dokumentiert |
| `Makaretu.Dns.Multicast.New` | 0.38.0 | 0.38.0 | — | kein Befund | Fork von `jdomnitz/net-mdns`; **letztes Release 2024-11-23 (>2 Jahre)**, Pflege fraglich; README empfiehlt „Tiny DNS" für Client-only-Szenarien | — | mittel (Pflege) | dokumentiert + Folge-Issue empfohlen (entschiedener Offener Punkt 4) |
| `Nito.AsyncEx` | 5.1.2 | 5.1.2 | — | kein Befund | gepflegt, aktuell | — | — | kein Befund |
| `QRCoder` | 1.9.0 | 1.9.0 | — | kein Befund | gepflegt, aktuell | — | — | kein Befund |
| `SharpCompress` | 0.50.11 | **0.50.12** | Patch | **GHSA-5rmx-wmjg-v3rg** („Negative Zip64 compressed size causes infinite loop", Moderate; Fix in 0.50.12 enthalten laut Release-Notes) | aktiv gepflegt (adamhathcock) | keine dokumentiert | mittel (sicherheitsrelevant) | **aktualisiert** |
| `SkiaSharp` | 4.157.0 | **4.158.0** | Minor | kein Befund | aktiv gepflegt (mono/SkiaSharp); MIT | Release Notes 4.158.0: **„None in this release"** — Skia m158-Engine + HarfBuzz 15.0.0 intern, managed API unverändert | niedrig | **aktualisiert** (versionsgleich mit NativeAssets) |
| `SkiaSharp.NativeAssets.Linux.NoDependencies` | 4.157.0 | **4.158.0** | Minor | kein Befund | aktiv gepflegt | wie SkiaSharp; Zwangskopplung versionsgleich | niedrig | **aktualisiert** |
| `SQLitePCLRaw.lib.e_sqlite3` | 3.53.3 | 3.53.3 | — | kein Befund | gepflegt, aktuell | — | — | kein Befund |
| `SSH.NET` | 2026.0.1 | 2026.0.1 | — | kein Befund | gepflegt, aktuell | — | — | kein Befund |
| `Serilog.AspNetCore` | 10.0.0 | 11.0.0 | Major | kein Befund | aktiv gepflegt (serilog); 10.0.0 = neuestes 10.x | Major (Serilog-11-Linie, Zielframework .NET 11) | hoch | dokumentiert |
| `Serilog.Settings.Configuration` | 10.0.1 | 11.0.0 | Major | kein Befund | aktiv gepflegt; 10.0.1 = neuestes 10.x | Major | hoch | dokumentiert |
| `Serilog.Sinks.Console` | 6.1.1 | 6.1.1 | — | kein Befund | gepflegt, aktuell | — | — | kein Befund |
| `Serilog.Sinks.File` | 7.0.0 | 7.0.0 | — | kein Befund | gepflegt, aktuell | — | — | kein Befund |
| `System.IdentityModel.Tokens.Jwt` | 8.23.0 | 8.23.0 | — | kein Befund | aktiv gepflegt (AzureAD/azure-activedirectory-identitymodel-extensions), aktuell | — | — | kein Befund |
| `msTools.Backup` | 1.1.0-RC.4 | 1.1.0-RC.4 | — | kein Befund | internes Prerelease-Paket; **kein neueres `.nupkg` in `lib/packages`**, nicht auf nuget.org | — | — | kein Update verfügbar (nur lokaler Feed) |
| `msTools.Updater` | 0.11.0-rc.6 | 0.11.0-rc.6 | — | kein Befund | internes Prerelease-Paket; kein neueres `.nupkg` | — | — | kein Update verfügbar |

### `VideoWebPlayer.Client/VideoWebPlayer.Client.csproj`

| Paket | Alt | Neu/Latest | Update-Typ | Advisory/Security | Pflegestatus/Nachfolger | Breaking-Change-Hinweis | Risikostufe | Aktion |
|-------|-----|-----------|------------|-------------------|--------------------------|--------------------------|-------------|--------|
| `Microsoft.Extensions.Configuration.Abstractions` | 10.0.15 | 11.0.0 | Major | kein Befund | aktiv gepflegt; 10.0.15 = neuestes 10.0.x | Major; `net11.0` | hoch | dokumentiert |
| `Microsoft.Extensions.Http` | 10.0.15 | 11.0.0 | Major | kein Befund | aktiv gepflegt; 10.0.15 = neuestes 10.0.x | Major; `net11.0` | hoch | dokumentiert |
| `Microsoft.Extensions.Logging.Abstractions` | 10.0.15 | 11.0.0 | Major | kein Befund | aktiv gepflegt; 10.0.15 = neuestes 10.0.x | Major; `net11.0` | hoch | dokumentiert |

### `VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj`

| Paket | Alt | Neu/Latest | Update-Typ | Advisory/Security | Pflegestatus/Nachfolger | Breaking-Change-Hinweis | Risikostufe | Aktion |
|-------|-----|-----------|------------|-------------------|--------------------------|--------------------------|-------------|--------|
| `bunit` | 2.15.2 | 2.15.2 | — | kein Befund | gepflegt, aktuell | — | — | kein Befund |
| `coverlet.collector` | 10.1.1 | 10.1.1 | — | kein Befund | gepflegt, aktuell | — | — | kein Befund |
| `Microsoft.AspNetCore.Mvc.Testing` | 10.0.15 | 11.0.0 | Major | kein Befund | aktiv gepflegt; 10.0.15 = neuestes 10.0.x | Major; `net11.0` | hoch | dokumentiert |
| `Microsoft.EntityFrameworkCore.InMemory` | 10.0.15 | 11.0.0 | Major | kein Befund | aktiv gepflegt; 10.0.15 = neuestes 10.0.x | Major; `net11.0` | hoch | dokumentiert |
| `Microsoft.EntityFrameworkCore.Sqlite` | 10.0.15 | 11.0.0 | Major | kein Befund | aktiv gepflegt; 10.0.15 = neuestes 10.0.x | Major; `net11.0` | hoch | dokumentiert |
| `Microsoft.Extensions.Logging.Abstractions` | 10.0.15 | 11.0.0 | Major | kein Befund | aktiv gepflegt; 10.0.15 = neuestes 10.0.x | Major; `net11.0` | hoch | dokumentiert |
| `Microsoft.NET.Test.Sdk` | 18.12.0 | 18.12.0 | — | kein Befund | gepflegt, aktuell | — | — | kein Befund |
| `Microsoft.Playwright` | 1.65.1 | 1.65.1 | — | kein Befund | gepflegt, aktuell (Browser-Bundle chromium-1255 kompatibel — kein Update anstehend) | — | — | kein Befund |
| `Moq` | 4.21.0 | 4.21.0 | — | kein Befund | gepflegt, aktuell | — | — | kein Befund |
| `msTools.Updater` | 0.11.0-rc.6 | 0.11.0-rc.6 | — | kein Befund | siehe Server-Projekt | — | — | kein Update verfügbar |
| `SQLitePCLRaw.lib.e_sqlite3` | 3.53.3 | 3.53.3 | — | kein Befund | gepflegt, aktuell | — | — | kein Befund |
| `xunit.runner.visualstudio` | 3.1.5 | 4.0.1 | Major | kein Befund | aktiv gepflegt; 3.1.5 = neuestes 3.x | Major (Runner 4.x, gekoppelt an xunit.v3 4.x) | hoch | dokumentiert (entschiedener Offener Punkt 2: kein 4.x-Sprung) |
| `xunit.v3` | 3.2.2 | 4.0.3 | Major | kein Befund | aktiv gepflegt; 3.2.2 = neuestes 3.x | Major 4.x | hoch | dokumentiert + Folge-Issue empfohlen |

### `tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj`

| Paket | Alt | Neu/Latest | Update-Typ | Advisory/Security | Pflegestatus/Nachfolger | Breaking-Change-Hinweis | Risikostufe | Aktion |
|-------|-----|-----------|------------|-------------------|--------------------------|--------------------------|-------------|--------|
| `Microsoft.NET.Test.Sdk` | 18.12.0 | 18.12.0 | — | kein Befund | gepflegt, aktuell | — | — | kein Befund |
| `xunit.runner.visualstudio` | 3.1.5 | 4.0.1 | Major | kein Befund | 3.1.5 = neuestes 3.x | Major | hoch | dokumentiert (analog Haupt-Testsuite) |
| `xunit.v3` | 3.2.2 | 4.0.3 | Major | kein Befund | 3.2.2 = neuestes 3.x | Major | hoch | dokumentiert (analog Haupt-Testsuite) |

### Out of scope / Sonstiges

| Artefakt | Stand | Bemerkung |
|----------|-------|-----------|
| `dotnet-reportgenerator-globaltool` | 5.5.11 | Versionspin ausschließlich in `pr-staging-ci.yml`/`staging-ci.yml` per `dotnet tool install -g` — kein `PackageReference`; Workflow-Änderungen per Scope-Ausschluss nicht Teil des Laufs |
| npm-Pakete (`package.json`, `package-lock.json`) | — | Scope-Ausschluss 2 (nur NuGet) |

## Risikoreiche / nicht angewendete Empfehlungen

Alle folgenden Befunde wurden gemäß AGENTS.md §7 (keine Major-Updates ohne vorherige Prüfung von Lizenz, Release-Build und CI-Skripten) und der entschiedenen Risikoheuristik **dokumentiert, nicht angewendet**. Folge-Issue-Empfehlung jeweils nach dem entschiedenen Kriterium aus Offenem Punkt 3 (eigenständiger Arbeitsaufwand bzw. längerfristige Nachverfolgung).

### 1. .NET-11-Paketwelle (`Microsoft.*` 10.0.15 → 11.0.0)

- **Befund:** 13 direkte Referenzen der Microsoft-Stacks (`Microsoft.AspNetCore.*`, `Microsoft.EntityFrameworkCore.*`, `Microsoft.Extensions.*`, `Microsoft.AspNetCore.Mvc.Testing`) zeigen auf neueste 11.0.0. Die 10.0.x-Servicelinie ist mit 10.0.15 bereits aktuell — ein Update innerhalb der Linie steht **nicht** an.
- **Warum nicht angewendet:** Die 11.0.0-Pakete setzen `net11.0` voraus; die Solution targetet `net10.0`. Ein Update erzwingt den TFM-Wechsel der gesamten Solution — inklusive CI-SDK-Wechsel (CI pinned 10.0.x), Prüfung aller Workflows und vollständiger §7-Prüfung. Klarer Major-Fall.
- **§7-Sicht:** Lizenz unverändert (MIT/Microsoft), aber Release-Build- und CI-Auswirkungen (SDK-Version, `build-and-package`, alle Publish-Pfade) sind nicht geprüft — das ist ein eigenes Migrationsprojekt, kein Paket-Bump.
- **Empfohlenes Vorgehen:** .NET-11-Migration als eigenes Vorhaben/Roadmap-Thema (TFM + Paketlinie + CI-SDK gemeinsam heben).
- **Folge-Issue empfohlen:** ja (sofern die .NET-11-Migration nicht ohnehin bereits geplant/nachverfolgt ist).

### 2. Serilog 11.0.0 (`Serilog.AspNetCore`, `Serilog.Settings.Configuration`)

- **Befund:** Beide Pakete in neuestem Stand ihrer 10.x-Linie (10.0.0 bzw. 10.0.1); 11.0.0 ist ein Major-Release der Serilog-11-Welle.
- **Warum nicht angewendet:** Major-Update; begleitet die .NET-11-Zielplattform und sollte mit Punkt 1 gebündelt geprüft werden (Sink-Ökosystem-Kompatibilität `Serilog.Sinks.*`, Konfigurations-Bindung).
- **Empfohlenes Vorgehen:** Bei der .NET-11-Migration mitnehmen; vorher Changelog der 11.0.0 auf Konfigurations-Breaking-Changes prüfen (`Serilog.Settings.Configuration` bindet `appsettings.json`-Konfiguration — dort genutzte Schlüssel gegen Release Notes abgleichen).
- **Folge-Issue empfohlen:** nein (Teil der .NET-11-Migration, kein eigenständiger Aufwand); im PR-Body dokumentiert.

### 3. `xunit.v3` 3.2.2 → 4.0.3 / `xunit.runner.visualstudio` 3.1.5 → 4.0.1

- **Befund:** xunit hat mit 4.0.x eine neue Major-Linie veröffentlicht (stabil, keine Prerelease). Auf der 3.x-Linie sind 3.2.2 bzw. 3.1.5 bereits die neuesten Versionen — innerhalb der Linie steht kein Update an.
- **Warum nicht angewendet:** Entschiedener Offener Punkt 2: Minor/Patch innerhalb von v3 ja, kein Sprung auf 4.x. Ein Test-Framework-Major wirkt auf die gesamte Suite (231 Testdateien, Custom-Conventions `TestCategories`/`FlakyConventionTests`, MTP-/VSTest-Adapter-Verhalten) und erfordert Breaking-Change-Analyse + Migrationstests.
- **Empfohlenes Vorgehen:** Eigenes Folge-Issue: xunit.v3 4.x-Migration mit Changelog-Prüfung (Test-Discovery, Kategorien/Traits, Adapter-Kompatibilität `xunit.runner.visualstudio`, `Microsoft.NET.Test.Sdk`-Mindestversion) und Voll-Suite-Lauf vor/nach.
- **Folge-Issue empfohlen:** **ja** (eigenständiger Migrationsaufwand).

### 4. `Makaretu.Dns.Multicast.New` 0.38.0 — Pflege fraglich

- **Befund:** Kein Update verfügbar (0.38.0 ist neueste Version), aber das letzte Release datiert auf **2024-11-23** — seit über zwei Jahren keine Veröffentlichung. Das Paket ist selbst schon ein Fork-Nachfolger (`jdomnitz/net-mdns`, geforked von `richardschneider/net-mdns`); nicht als deprecated markiert. Die Projekt-README empfiehlt „Tiny DNS" für rein clientseitige DNS-SD.
- **Warum nicht angewendet:** Es gibt kein Update zum Anwenden; Paketersatz ist ein Code-Change am `MdnsAdvertiserWorker` und damit außerhalb des Update-Scope.
- **Empfohlenes Vorgehen:** Folge-Issue mit Befund: letztes Release-Datum, Alternativen-Recherche (z. B. Tiny DNS, Tmds.MDns, eigene minimale mDNS-Advertise-Implementierung), geschätzter Migrationsaufwand für den `MdnsAdvertiserWorker`. Kurzfristig kein Handlungsdruck — kein Advisory, funktional stabil.
- **Folge-Issue empfohlen:** **ja** (entschiedener Offener Punkt 4).

### 5. `msTools.Backup` 1.1.0-RC.4 / `msTools.Updater` 0.11.0-rc.6

- **Befund:** Interne Prerelease-Pakete ausschließlich aus dem lokalen Feed `lib/packages` (nicht auf nuget.org — `dotnet list --outdated` meldet „Nicht in den Quellen gefunden"). Es liegt kein neueres `.nupkg` vor. Transitive des Updaters (`Microsoft.Extensions.* 10.0.7`, `System.Management 10.0.11`) werden von den direkten 10.0.15-Referenzen bereits übersteuert; der Vulnerability-Scan (inkl. transitiv) meldet keinen Befund.
- **Empfohlenes Vorgehen:** Bei Bereitstellung eines neuen `msTools.*`-`.nupkg` im nächsten Lauf einspielen; bis dahin keine Aktion. Ein Advisory auf `System.Management` ließe sich nur per direktem Pin beheben (entschiedener Offener Punkt 5) — aktuell nicht erforderlich.
- **Folge-Issue empfohlen:** nein (reine „auf nächste Woche"-Verschiebung).

### 6. Preexisting kalenderabhängiger Testfehlschlag

- **Befund:** `VideoWebPlayer.Tests.ProgramRuleServiceTests_GenreMaterial.GetGenreMaterialOptions_OutOfSeasonGenre_ListedWithWindowLabel` schlägt im Verifikationsfenster 01.12.–26.12. fehl (erwartet `"Weihnachten (01.12.–26.12.)"`, ist `"Weihnachten"` — das Genre ist *in* Saison, der Test setzt „out of season" voraus). Nachweis als preexisting: `inventory/tests.md` + `inventory/test-results/test-results-inventory-baseline.trx` (fehlschlug bereits vor den Paket-Updates).
- **Empfohlenes Vorgehen:** Folge-Issue zur inhaltlichen Testkorrektur (Fenster-Logik datumsunabhängig testbar machen). Keine Behebung in diesem Lauf (Scope-Ausschluss 6), kein Abschwächen (AGENTS.md §7).
- **Folge-Issue empfohlen:** **ja** (entschiedener Offener Punkt 6).

## Verifikationsprotokoll

| Schritt | Ergebnis |
|---------|----------|
| `dotnet restore VideoPlayer.sln` | fehlerfrei (nach Versionsanhebung) |
| `dotnet build VideoPlayer.sln` (Debug) | **0 Fehler**, 139 Warnungen (= Baseline: bekannte CS86xx/BL0008) |
| `dotnet build VideoPlayer.sln -c Release` | **0 Fehler**, 139 Warnungen |
| `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` (ungefiltert, Debug) | 3011 gesamt: **3000 grün, 9 fehlgeschlagen, 2 übersprungen** — siehe Testabgleich unten |
| `dotnet test tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj` | **6/6 grün** |
| `dotnet list package --vulnerable --include-transitive` (Re-Scan) | **keine anfälligen Pakete** in allen 6 Projekten |

## Testabgleich gegen Baseline

Baseline (`inventory/tests.md`): reguläre Lane 2577/2578 grün + 1 bekannter Kalender-Fehlschlag; OS-Lane 431/433 grün + 2 plattformbedingte Skips.

**Ungefilterter Lauf (Debug, beide Lanes, 3011 Tests):**

| Fehlschlag | Bewertung |
|-----------|-----------|
| `ProgramRuleServiceTests_GenreMaterial.GetGenreMaterialOptions_OutOfSeasonGenre_ListedWithWindowLabel` | **bekannter preexisting Kalender-Fehlschlag** — identisch zur Baseline-TRX, zulässig |
| `MediaSourceSwitchE2ETests.User_Can_Switch_Source_From_Menu_And_Sees_Only_Selected_Source_Titles` | Debug-Konfigurationsartefakt (s.u.) — in Release **grün** |
| `UnlockedSourceE2ETests.Regular_User_Can_Open_Unlock_Source_And_Only_Unlocked_Entries_Are_Shown` | dto. — in Release **grün** |
| `UpdatesPageE2ETests.Updates_Page_Remains_Usable_On_Mobile_Viewport` | dto. — in Release **grün** |
| `ProgramSettingsE2ETests.Admin_TogglesMdnsAdvertisement_AndSettingPersists` | dto. — in Release **grün** |
| `ProgramSettingsE2ETests.NonAdmin_GetsNotAuthorized_OnProgramSettings` | dto. — in Release **grün** |
| `ProgramSettingsE2ETests.Admin_EntersInvalidDiscoveryPublicBaseUrl_ValidationBlocksSave` | dto. — in Release **grün** |
| `ProgramSettingsE2ETests.Admin_SavesDiscoveryPublicBaseUrl_AndSettingPersists` | dto. — in Release **grün** |
| `BackupUploadE2ETests.BackupUpload_NavigatingAwayDuringUpload_AbortsWithoutRedirectBack` | dto. — in Release **grün** |

**Erläuterung:** 7 der 8 zusätzlichen Fehlschläge sind identische `Assert.Empty`-Verletzungen auf gesammelte 404-Antworten für `/_framework/d…`-Ressourcen der WASM-Client — ein artefakt der **Debug**-Konfiguration (die Baseline lief in **Release**; der ungefilterte `dotnet test` defaultet auf Debug). Der achte (`BackupUploadE2ETests`, URL-Assertion) ist timingabhängig. **Einzel-Wiederholung aller 8 Tests gegen den Release-Build** (`dotnet test … --no-build -c Release`, gefiltert): **8/8 grün** — der 404-Fehler tritt in Release nicht auf und ist nicht paketbedingt. Übereinstimmend mit der Baseline verbleibt also: **genau 1 bekannter Kalender-Fehlschlag + 2 plattformbedingte Skips** (`Run_OnUnix_SetsExecutableBit`, E2E-Skip). Kein Test wurde abgeschwächt oder deaktiviert; kein paketbedingter Fehlschlag festgestellt, kein Paket zurückgestuft.

## Geänderte Dateien

- `VideoWebPlayer/VideoWebPlayer.csproj` — drei `Version`-Attribute: `SharpCompress` 0.50.11→0.50.12, `SkiaSharp` 4.157.0→4.158.0, `SkiaSharp.NativeAssets.Linux.NoDependencies` 4.157.0→4.158.0

Keine weiteren Code-, Test-, Workflow- oder Konfigurationsänderungen.
