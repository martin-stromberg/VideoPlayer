# Paketmatrix Schritt 2: TFM und Pakete

Dauerhafter Beleg zu Issue #398, Schritt 2 (`net10.0` → `net11.0`, Microsoft-Paketlinie `11.0.1`). Ergänzt
`docs/projects/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak/handover.md`.

## 1. Paketversionen

### 1a. 13 direkte Microsoft-Pakete auf der ursprünglichen `10.0.16`-Linie

| Paket | Projekt(e) | Alt | Neu | Lizenz | TFM-Assets (`lib/`) | Verwendetes Asset für net11.0 | Entscheidung/Begründung | Neue Hauptversion? |
|---|---|---|---|---|---|---|---|---|
| `Microsoft.AspNetCore.Authentication.JwtBearer` | VideoWebPlayer | 10.0.16 | 11.0.1 | MIT | net11.0 | net11.0 (exakte Übereinstimmung) | Teil der geplanten Hauptversionsanhebung auf die `11.0.1`-Linie (`plan.md`, Schritt 2) | Ja (10.x → 11.x) |
| `Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore` | VideoWebPlayer | 10.0.16 | 11.0.1 | MIT | net11.0 | net11.0 (exakte Übereinstimmung) | dito | Ja |
| `Microsoft.AspNetCore.Identity.EntityFrameworkCore` | VideoWebPlayer | 10.0.16 | 11.0.1 | MIT | net11.0 | net11.0 (exakte Übereinstimmung) | dito | Ja |
| `Microsoft.EntityFrameworkCore.Design` | VideoWebPlayer | 10.0.16 | 11.0.1 | MIT | net11.0 | net11.0 (exakte Übereinstimmung) | dito | Ja |
| `Microsoft.EntityFrameworkCore.Sqlite` | VideoWebPlayer, VideoWebPlayer.Tests | 10.0.16 | 11.0.1 | MIT | net11.0 | net11.0 (exakte Übereinstimmung) | dito | Ja |
| `Microsoft.EntityFrameworkCore.Tools` | VideoWebPlayer | 10.0.16 | 11.0.1 | MIT | net11.0 | net11.0 (exakte Übereinstimmung) | dito | Ja |
| `Microsoft.Extensions.Logging.Abstractions` | VideoWebPlayer.Client, VideoWebPlayer.Tests | 10.0.16 | **entfernt (NU1510)** | – | – | – | Redundant zur transitiv über `Microsoft.AspNetCore.Components`/`Microsoft.NETCore.App` gelieferten Version; entfernt statt unterdrückt, siehe `handover.md` | entfällt |
| `Microsoft.Extensions.Configuration.Abstractions` | VideoWebPlayer.Client | 10.0.16 | **entfernt (NU1510)** | – | – | – | dito | entfällt |
| `Microsoft.Extensions.Http` | VideoWebPlayer.Client | 10.0.16 | 11.0.1 | MIT | net10.0/net11.0/net462/netstandard2.0 | net11.0 (exakte Übereinstimmung) | Teil der geplanten Hauptversionsanhebung auf die `11.0.1`-Linie | Ja |
| `Microsoft.AspNetCore.Mvc.Testing` | VideoWebPlayer.Tests | 10.0.16 | 11.0.1 | MIT | net11.0 | net11.0 (exakte Übereinstimmung) | dito | Ja |
| `Microsoft.EntityFrameworkCore.InMemory` | VideoWebPlayer.Tests | 10.0.16 | 11.0.1 | MIT | net11.0 | net11.0 (exakte Übereinstimmung) | dito | Ja |
| `System.IdentityModel.Tokens.Jwt` (**direkte Referenz**, `VideoWebPlayer.csproj:54`) | VideoWebPlayer | 8.23.0 | 8.23.0 (unverändert) | MIT | net10.0/net462/net472/net6.0/net8.0/net9.0/netstandard2.0 | net10.0 (kein `net11.0`-Asset; binärkompatibel) | Versionskonsistenz mit `Microsoft.IdentityModel.Protocols.OpenIdConnect` über die gemeinsame MSBuild-Eigenschaft `IdentityModelVersion` (siehe Abschnitt 10); kein eigener Major-Wechsel in diesem Schritt | Nein |

Die NU1510-Kürzungen wurden entfernt statt unterdrückt, siehe Abschnitt „Für den Prüfer: per NU1510 entfernte
Einträge" in `handover.md`. Korrektur gegenüber einer früheren Fassung dieser Tabelle:
`System.IdentityModel.Tokens.Jwt` ist eine **direkte** `PackageReference` in `VideoWebPlayer.csproj`, keine
transitive Festlegung. `Microsoft.Extensions.Validation` stand in einer früheren Fassung dieser Tabelle,
gehört aber als transitive Festlegung (siehe Begründung dort) in Abschnitt 1b, nicht hierher.

**Release-Build fehlerfrei / CI-Skripte geprüft (alle Microsoft-`11.0.1`-Pakete dieser Tabelle):**
`dotnet build VideoPlayer.sln -c Release --no-restore` → Exit 0, 139 Warnungen, 0 Fehler (Abschnitt 8,
„Nachbesserung Iteration 3"). `.github/workflows/pr-staging-ci.yml` und `staging-ci.yml` referenzieren
bereits durchgehend `net11.0`-Pfade (z. B. `VideoWebPlayer.Tests/bin/Release/net11.0/playwright.ps1`),
kein verbliebener `net10.0`- oder `10.0.16`-Verweis in beiden Workflow-Dateien.

### 1b. Zusätzliche transitive Festlegungen (Sicherheit bzw. Versionskonsistenz)

| Paket | Projekt(e) | Alt | Neu | Lizenz | TFM-Assets (`lib/`) | Verwendetes Asset für net11.0 | Entscheidung/Begründung | Neue Hauptversion? |
|---|---|---|---|---|---|---|---|---|
| `Microsoft.Bcl.Cryptography` | VideoWebPlayer | 10.0.16 | 11.0.1 | MIT | net10.0/net11.0/net462/netstandard2.0/netstandard2.1 | net11.0 (exakte Übereinstimmung) | Sicherheit: GHSA-jhxf-6qff-p2jg betrifft `10.0.0`–`10.0.15` und `11.0.0`; ohne die Festlegung zöge `Microsoft.IdentityModel.Tokens 8.23.0` (nuspec verlangt nur `>= 10.0.2`) die verwundbare `10.0.2`. | Ja (10.x → 11.x) |
| `Microsoft.Extensions.Validation` | VideoWebPlayer.Tests | 10.0.16 | 11.0.1 | MIT | net11.0 | net11.0 (exakte Übereinstimmung) | Versionskonsistenz: transitiv über `bunit 2.15.2` → `Microsoft.AspNetCore.Components.Web` → `Microsoft.AspNetCore.Components.Forms` → `Microsoft.Extensions.Validation` gezogen, kein eigener Advisory-Treffer; auf `11.0.1` gehalten, damit kein Microsoft-Paket im Testprojekt auf `11.0.0` steht. | Ja |
| `Microsoft.IdentityModel.Protocols.OpenIdConnect` | VideoWebPlayer | 8.19.2 (nur transitiv über `JwtBearer`) | 8.23.0 | MIT | net462/net472/net6.0/net8.0/net9.0/net10.0/netstandard2.0 (vollständige Liste aus `lib/` des `8.23.0`-Pakets, frühere Fassung dieser Tabelle nannte nur vier der sieben Ordner) | net10.0 (kein `net11.0`-Asset; binärkompatibel) | Versionskonsistenz: hält die `Microsoft.IdentityModel.*`-Familie auf einer Version über die gemeinsame MSBuild-Eigenschaft `IdentityModelVersion` (siehe Abschnitt 10), kein eigener Advisory-Treffer. | Nein (8.x, unverändert gegenüber der Linie) |
| `Microsoft.AspNetCore.Authorization` | VideoWebPlayer.Tests | 11.0.0 (nur transitiv über `bunit`) | 11.0.1 | MIT | net11.0 | net11.0 (exakte Übereinstimmung) | Versionskonsistenz (siehe unten), kein Advisory-Treffer. | Nein (11.0.0 → 11.0.1 ist Patch, kein Major-Wechsel) |
| `Microsoft.AspNetCore.Components` | VideoWebPlayer.Tests | 11.0.0 | 11.0.1 | MIT | net11.0 | net11.0 (exakte Übereinstimmung) | dito | Nein |
| `Microsoft.AspNetCore.Components.Analyzers` | VideoWebPlayer.Tests | 11.0.0 | 11.0.1 | MIT | netstandard2.0 (Analyzer, kein Laufzeit-Asset) | netstandard2.0 (kein `net11.0`-Asset, Analyzer läuft im Compiler-Prozess) | dito | Nein |
| `Microsoft.AspNetCore.Components.Authorization` | VideoWebPlayer.Tests | 11.0.0 | 11.0.1 | MIT | net11.0 | net11.0 (exakte Übereinstimmung) | dito | Nein |
| `Microsoft.AspNetCore.Components.Forms` | VideoWebPlayer.Tests | 11.0.0 | 11.0.1 | MIT | net11.0 | net11.0 (exakte Übereinstimmung) | dito | Nein |
| `Microsoft.AspNetCore.Components.Web` | VideoWebPlayer.Tests | 11.0.0 | 11.0.1 | MIT | net11.0 | net11.0 (exakte Übereinstimmung) | dito | Nein |
| `Microsoft.AspNetCore.Components.WebAssembly` | VideoWebPlayer.Tests | 11.0.0 | 11.0.1 | MIT | net11.0 | net11.0 (exakte Übereinstimmung) | dito | Nein |
| `Microsoft.AspNetCore.Components.WebAssembly.Authentication` | VideoWebPlayer.Tests | 11.0.0 | 11.0.1 | MIT | net11.0 | net11.0 (exakte Übereinstimmung) | dito | Nein |
| `Microsoft.AspNetCore.Metadata` | VideoWebPlayer.Tests | 11.0.0 | 11.0.1 | MIT | net11.0 | net11.0 (exakte Übereinstimmung) | dito | Nein |
| `Microsoft.JSInterop` | VideoWebPlayer.Tests | 11.0.0 | 11.0.1 | MIT | net11.0 | net11.0 (exakte Übereinstimmung) | dito | Nein |
| `Microsoft.JSInterop.WebAssembly` | VideoWebPlayer.Tests | 11.0.0 | 11.0.1 | MIT | net11.0 | net11.0 (exakte Übereinstimmung) | dito | Nein |

Die elf `Microsoft.AspNetCore.Components*`/`Microsoft.JSInterop*`-Pakete wurden über `bunit 2.15.2` →
`Microsoft.AspNetCore.Components.Forms`/`.Web 11.0.0` transitiv auf `11.0.0` aufgelöst, während der Rest der
Anwendung durchgehend auf `11.0.1` steht (`Plan`-Szenario 7/Aufgabe 66 verlangen „kein Microsoft-Paket auf
11.0.0"). Keines der elf Pakete steht in einer der vier Advisories aus Schritt 1; die ausgelieferte
`VideoWebPlayer`-Anwendung enthält keines davon (nur `VideoWebPlayer.Tests` bezieht sie, über die drei
tatsächlich WASM-relevanten Pakete hinaus, die zur Laufzeit aus dem Testprojekt-Ausgabeordner stammen). Nach
den expliziten `PackageReference`-Einträgen in `VideoWebPlayer.Tests.csproj` lösen alle elf Pakete auf
`11.0.1` auf (siehe Abschnitt 8, Lauf „Transitive Paketprüfung").

### 1c. Übrige direkte Abhängigkeiten (in diesem Schritt unverändert)

Vollständigkeitsnachweis: alle direkten `PackageReference`-Einträge, die nicht in 1a/1b stehen. Für jedes
Paket das unter `net11.0` von NuGet tatsächlich gewählte `lib/`-Asset (ermittelt über die vorhandenen
TFM-Ordner im lokalen NuGet-Cache; `net11.0` wählt den am nächsten darunterliegenden `netX.0`-Ordner, da kein
Paket hier bereits ein `net11.0`-Asset mitbringt, außer `bunit`).

| Paket | Projekt(e) | Version | Lizenz | TFM-Ordner (`lib/`) | Unter net11.0 gewähltes Asset | Neue Hauptversion in diesem Schritt? |
|---|---|---|---|---|---|---|
| `bunit` | VideoWebPlayer.Tests | 2.15.2 | MIT | net8.0/net9.0/net10.0/**net11.0** | net11.0 (exakte Übereinstimmung) | Nein |
| `Makaretu.Dns.Multicast.New` | VideoWebPlayer | 0.38.0 | MIT | net462/net481/net8.0/net9.0/netstandard2.0 | net9.0 | Nein |
| `Nito.AsyncEx` | VideoWebPlayer | 5.1.2 | MIT | kein eigenes `lib/` (Facade-Paket, zieht nur `Nito.AsyncEx.Context`/`.Coordination`/`.Interop.WaitHandles`/`.Oop`/`.Tasks`/`Nito.Cancellation`) | – (kein eigenes Asset) | Nein |
| `QRCoder` | VideoWebPlayer | 1.9.0 | MIT | net35/net40/net5.0/net6.0/netstandard1.3/netstandard2.0/netstandard2.1 | net6.0 | Nein |
| `SharpCompress` | VideoWebPlayer | 0.50.12 | MIT | net48/net6.0/net8.0/**net10.0**/netstandard2.0/netstandard2.1 | net10.0 | Nein |
| `SkiaSharp` | VideoWebPlayer | 4.158.0 | MIT | net462/net48/net6.0/net9.0/**net10.0**/netstandard2.0/netstandard2.1 (plus mobile-spezifische TFMs) | net10.0 | Nein |
| `SkiaSharp.NativeAssets.Linux.NoDependencies` | VideoWebPlayer | 4.158.0 | MIT | net462/net48/net6.0/net9.0/**net10.0**/netstandard2.0/netstandard2.1 | net10.0 | Nein |
| `SSH.NET` | VideoWebPlayer | 2026.0.1 | MIT | net462/net8.0/net9.0/**net10.0**/netstandard2.0 | net10.0 | Nein |
| `SQLitePCLRaw.lib.e_sqlite3` | VideoWebPlayer, VideoWebPlayer.Tests | 3.53.3 | Public Domain (SQLite, `LICENSE.txt` im `.nupkg`) | net471/netstandard2.0 | netstandard2.0 (kein `net5.0+`-Asset; `net471` ist .NET Framework und für `net11.0` nicht kompatibel) | Nein |
| `Serilog.AspNetCore` | VideoWebPlayer | 10.0.0 | Apache-2.0 | net462/net8.0/net9.0/**net10.0**/netstandard2.0/netstandard2.1 | net10.0 | Nein (Scope-Ausschluss, siehe Abschnitt 5) |
| `Serilog.Settings.Configuration` | VideoWebPlayer | 10.0.1 | Apache-2.0 | net462/net8.0/net9.0/**net10.0**/netstandard2.0 | net10.0 | Nein (Scope-Ausschluss) |
| `Serilog.Sinks.Console` | VideoWebPlayer | 6.1.1 | Apache-2.0 | net462/net471/net6.0/net8.0/netstandard2.0 | net8.0 | Nein (Scope-Ausschluss) |
| `Serilog.Sinks.File` | VideoWebPlayer | 7.0.0 | Apache-2.0 | net462/net471/net6.0/net8.0/net9.0/netstandard2.0 | net9.0 | Nein (Scope-Ausschluss) |
| `msTools.Backup` | VideoWebPlayer | 1.1.0-RC.4 | PolyForm Noncommercial License 1.0.0 | net10.0 (einziges Asset) | net10.0 (binärkompatibel unter net11.0, siehe Abschnitt 2/9) | Nein (Anwenderentscheidung, eigenes Issue für `2.0.0-RC.1`) |
| `msTools.Updater` (GitHub-Release, kein NuGet.org-Feed) | VideoWebPlayer, VideoWebPlayer.Tests | 0.11.0-rc.6 → 1.0.0-rc.1 | MIT | net11.0 (einziges Asset) | net11.0 (exakte Übereinstimmung) | **Ja** (0.x → 1.x; siehe Abschnitt 2 für Bezugsweg und Abhängigkeiten) |
| `Microsoft.NET.Test.Sdk` | VideoWebPlayer.Tests, tools/MarkdownLinkCheck.Tests | 18.12.0 | MIT | native/net462/net8.0 | net8.0 | Nein |
| `Microsoft.Playwright` | VideoWebPlayer.Tests | 1.65.1 | MIT | netstandard2.0 (einziges Asset) | netstandard2.0 | Nein |
| `Moq` | VideoWebPlayer.Tests | 4.21.0 | BSD-3-Clause | net462/net6.0/netstandard2.0/netstandard2.1 | net6.0 | Nein |
| `xunit.v3` | VideoWebPlayer.Tests, tools/MarkdownLinkCheck.Tests | 3.2.2 | Apache-2.0 | net472/net8.0 | net8.0 | Nein |
| `xunit.runner.visualstudio` | VideoWebPlayer.Tests, tools/MarkdownLinkCheck.Tests | 3.1.5 | Apache-2.0 | net472/net8.0 | net8.0 | Nein |
| `coverlet.collector` | VideoWebPlayer.Tests | 10.1.1 | MIT | kein `lib/` (reines VSTest-Datacollector-/MSBuild-Werkzeug über `build/`) | – (kein Laufzeit-Asset) | Nein |
| `dotnet-reportgenerator-globaltool` (CI-Werkzeug, kein `PackageReference`) | CI (`pr-staging-ci.yml`, `staging-ci.yml`) | 5.6.3 (vorher 5.5.11) | Apache-2.0 | tools/net8.0/tools/net9.0/tools/net10.0/tools/**net11.0** (natives Asset; frühere Fassung dieser Tabelle nannte `tools/net10.0` nicht) | net11.0 | **Nein, aber Minor-Anhebung** (5.5.x → 5.6.x; frühere Fassung dieser Zeile nannte das fälschlich „Patch-Anhebung"), Lizenz unverändert — siehe `license-check.md` |

Mit Ausnahme von `msTools.Updater` (0.x → 1.x, siehe die Zeile oben und Abschnitt 2) hat keines dieser Pakete in
diesem Schritt eine neue Hauptversion erhalten; alle laufen unter `net11.0` ohne Fehler/Warnung (siehe Abschnitt 8). `Microsoft.NET.Test.Sdk`, `xunit.v3` und `xunit.runner.visualstudio`
treten in zwei Projekten mit identischer Version auf und sind deshalb nur einmal aufgeführt.

## 2. msTools-Ergebnisse

- **`msTools.Updater`**: `0.11.0-rc.6` → `1.0.0-rc.1`, einzige `net11.0`-fähige Linie, bezogen über
  `gh release download v1.0.0-rc.1 -R martin-stromberg/msTools.Updater -p "*.nupkg" -D lib/packages`.
  Nuspec: Lizenz MIT, `lib/`-Gruppe nur `net11.0`, Abhängigkeiten `Microsoft.Extensions.Configuration.Binder`,
  `Microsoft.Extensions.Http`, `System.Management`, alle auf `11.0.1`.
  Veröffentlichtes Paket-DLL im Publish-Output vorhanden (`msTools.Updater.dll`, win-x64 und linux-x64).
  **Release-Build fehlerfrei / CI-Skripte geprüft:** im selben `VideoPlayer.sln`-Release-Build wie die
  Microsoft-Pakete (Abschnitt 1a, Exit 0/139 Warnungen/0 Fehler); keine eigene Versionsnennung von
  `msTools.Updater` in `.github/workflows/pr-staging-ci.yml`/`staging-ci.yml` (Bezug ausschließlich über
  `lib/packages`, kein hartkodierter Versions-String in den Workflow-Dateien).
- **`msTools.Backup`**: **unverändert** bei `1.1.0-RC.4` (`net10.0`, binärkompatibel unter `net11.0`), auf
  ausdrückliche Anwenderentscheidung vom 2026-12-14 (Nachtrag zu `plan.md`, Commit `1862e2a`) — das reale
  .NET-11-Upgrade mit Hauptversionswechsel (`2.0.0-RC.1`) ist einem eigenen Issue vorbehalten. Build und
  Testlauf bestätigen die Binärkompatibilität unter `net11.0` (kein Fehler, keine Warnung zur Laufzeit).

## 3. Ersatz-API-Liste

Korrektur gegenüber einer früheren Fassung: Es gibt doch Ersatz-APIs. Der ursprüngliche Befund „Keine,
185 Warnungen vorher wie nachher" war ein Leerlauf-Artefakt eines inkrementellen Builds (siehe Abschnitt 8),
kein echter Nachweis; der korrekte Ausgangswert ist 139 Warnungen (`inventory/pakete.md:138`), nicht 185.
Ein echter, frischer Build (`dotnet build VideoPlayer.sln -c Debug --no-restore
-p:TreatWarningsAsErrors=true` mit der unveränderten `WarningsNotAsErrors`-Liste, nach vollständigem
Entfernen von `bin`/`obj`) fand 46 Fehler, die der .NET-11-Blazor-Analyzer neu meldet (nicht Teil der
139 Warnungen, da `TreatWarningsAsErrors=true` sie zu Fehlern macht):

| Diagnose | Anzahl | Ersatz-API / Muster | Fundstellen | Quelle (Link oder Leitfaden-Abschnitt) |
|---|---|---|---|---|
| `CS0618` | 2 | `EditContext.Validate()` ist veraltet (`[Obsolete("Validate is obsolete. Use ValidateAsync instead.")]`); ersetzt durch `await editContext.ValidateAsync()` | `TVShowDetails.razor:553`, `MovieCollectionDetails.razor:463` | [`EditContext.Validate` API-Referenz](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.components.forms.editcontext.validate) |
| `BL0012` | 3 | Überflüssiger `StateHasChanged()`-Aufruf nach einer Event-Handler-ausgelösten Methode entfernt (Blazor rendert danach ohnehin automatisch neu) | `Security.razor:108`, `MovieCollectionDetails.razor:355`, `TVShowDetails.razor:721` | [`DiagnosticDescriptors.cs` (`UnnecessaryStateHasChangedCall`)](https://source.dot.net/Microsoft.AspNetCore.Components.Analyzers/DiagnosticDescriptors.cs.html) |
| `BL0013` | 24 | **Iteration 2 (Commit `b3f4503`) wirkungslos, siehe `handover.md` „Entscheidungen":** Abonnement von `AuthenticationStateChanged` mit einem Handler, der nur `InvokeAsync(StateHasChanged)` aufrief, ohne den Auth-Status neu zu lesen. **Iteration 3 (echter Fix):** Komponente/ViewModel liest den Auth-Status jetzt über `[CascadingParameter] Task<AuthenticationState> AuthenticationStateTask` (nutzt die registrierte `AddCascadingAuthenticationState()`, `ServiceCollectionExtensions.cs:66`) und berechnet auth-abhängige Felder in `OnParametersSetAsync` neu; Komponenten ohne live-abhängiges UI-Feld verloren das Abonnement ersatzlos | 23 Razor-Dateien (`TVShowDetails`, `MovieCollectionDetails`, `Security`, `NavMenu`, `AdminIndex`, `Backups`, `Devices`, `GenreAdmin`, `ProgramSettings`, `TVSenderAdmin`, `Updates`, `UserManagement`, `MediaSourceAdmin`, `MediaSourceAdminDetails`, `MediaSourceExplorer`, `Home`, `LiveTv`, `PlaylistDetail`, `PlaylistsList`, `ContinueWatchingList`, `FavoritesList`, `SeasonalGenreList`, `UnlockButton`) plus `MediaSourceDetailsViewModel.cs` (kein Component, bekommt `IsAuthenticated` jetzt von der konsumierenden Komponente `MediaSourceDetails.razor` gesetzt) | [`AuthenticationStateProviderAnalyzer.cs`](https://source.dot.net/Microsoft.AspNetCore.Components.Analyzers/AuthenticationStateProviderAnalyzer.cs.html) (Diagnose-ID `BL0013` selbst nur in `DiagnosticDescriptors.cs` desselben Analyzers, Ressourcentext nicht öffentlich einsehbar) |
| `BL0016` | 17 | JS-Interop-Aufruf ohne `try`/`catch`; umschlossen mit `try { … } catch (JSDisconnectedException) { /* Circuit beendet */ }`. **Nachbesserung Iteration 3:** 12 der 13 dadurch entstandenen, fast identischen Blöcke zu `VideoWebPlayer/Extensions/JSRuntimeExtensions.cs` (`InvokeVoidIgnoringDisconnectAsync`/`InvokeIgnoringDisconnectAsync<T>`) konsolidiert; der 13. Block (`VideoPlayer.razor`, vier Aufrufe mit verschachtelten Statusänderungen) blieb unverändert, um das Fehlerpfad-Verhalten nicht zu ändern | `Security.razor`, `LiveTv.razor`, `ContinueWatchingList.razor`, `MediaSourceDetails.razor` (7×), `Actors.razor`, `RecentEntriesList.razor`, `MediaBox.razor`, `VideoPlayer.razor` (4×) | [`DiagnosticDescriptors.cs` (`UnguardedJSInteropCall`)](https://source.dot.net/Microsoft.AspNetCore.Components.Analyzers/DiagnosticDescriptors.cs.html) |

Alle 46 Fundstellen behoben, ohne eine neue `WarningsNotAsErrors`-Ausnahme hinzuzufügen. Derselbe frische
Build läuft danach mit Exit 0, 0 Fehlern, 139 Warnungen (unverändert gegenüber dem Ausgangszustand) — siehe
Abschnitt 8. Keine der angehobenen Microsoft-Bibliotheken führt darüber hinaus einen Breaking Change in den
hier verwendeten APIs. Am Rande entdeckt (Nachbesserung Iteration 3, nicht behoben, kein Scope dieses
Schritts): `VideoWebPlayer/Components/Shared/Media/VideoPlayer.razor` deklariert `DisposeAsync()`, ohne
`@implements IAsyncDisposable` — Blazor ruft das deshalb nie automatisch auf. Ein dafür passender Analyzer
(`BL0018`, `ComponentHasDisposeAsyncWithoutIAsyncDisposable`) ist zwar in einem neueren Quellstand unter
[`DiagnosticDescriptors.cs`](https://source.dot.net/Microsoft.AspNetCore.Components.Analyzers/DiagnosticDescriptors.cs.html)
zu finden, in der tatsächlich verwendeten Analyzer-Version jedoch nicht enthalten: Die mit `Microsoft.AspNetCore.App.Ref/11.0.1`
ausgelieferte `Microsoft.AspNetCore.Components.Analyzers.dll` enthält nur `BL0001`–`BL0016`; den Deskriptor
`ComponentHasDisposeAsyncWithoutIAsyncDisposable` gibt es darin nicht. Der Treffer auf `source.dot.net` zeigt einen
neueren Quellstand. Separates Issue empfohlen, siehe `handover.md`.

## 4. Modellvergleich (EF Core)

`dotnet ef migrations has-pending-model-changes` (globales `dotnet-ef`-Werkzeug auf `11.0.1` angehoben, im
Verzeichnis `VideoWebPlayer` ausgeführt) → Exit 0, Meldung **„No changes have been made to the model since
the last migration."** Keine Migration, kein Backup-Tabellen-/Spalten-Eintrag, kein Regressionstest nötig —
wie von `plan.md` erwartet. `dotnet ef migrations list` (ebenfalls Exit 0) bestätigt unverändert 87
Migrationen, letzte `20261108204836_AddSetupTvSenderOnAir` (siehe Abschnitt 8).

## 5. Serilog-Entscheidung

Scope-Ausschluss bestätigt: `Serilog.AspNetCore` (10.0.0), `Serilog.Extensions.Hosting`,
`Serilog.Extensions.Logging`, `Serilog.Settings.Configuration` (10.0.1), `Serilog.Sinks.Console`,
`Serilog.Sinks.File` bleiben unverändert. Build und volle Testsuite laufen unter `net11.0` ohne Fehler;
kein Bedarfskriterium (a)-(e) ausgelöst.

Zusätzlich beobachtet (kein Microsoft-Namensraum, kein Scope-Ausschluss-Eintrag, aber kein
Bedarfskriterium ausgelöst): `System.Composition*` (10.0.1) bleibt auf `10.0.1`. Quelle laut
`dotnet nuget why VideoPlayer.sln System.Composition`: ausschließlich transitiv über
`Microsoft.EntityFrameworkCore.Design@11.0.1` → `Microsoft.CodeAnalysis.CSharp/Workspaces.MSBuild@5.9.0` →
`System.Composition@10.0.1`. `Microsoft.EntityFrameworkCore.Design` ist in `VideoWebPlayer.csproj` mit
`PrivateAssets="all"` referenziert (reines Build-/Design-Time-Werkzeug); die Abhängigkeit fließt nicht in
den Build- oder Publish-Output. Keine Laufzeitwirkung, keine Anhebung nötig.

## 6. Hot-Reload-Bewertung

- **(a) `runtimeconfig.json`-Prüfung:** Kein `runtimeconfig.dev.json`, keine `MetadataUpdater`-/
  `StartupHookProvider`-Schalter — Verhalten unverändert gegenüber Schritt 1.
- **(b) `dotnet watch` ohne Opt-in:** Startet sauber, kein Absturz, kein 404 auf die Hot-Reload-Browser-
  Tools-Einstellungsdatei (die Schritt-1-Korrektur `EnableHotReloadInRuntimeConfigDevFile=false` für echte
  Debug-Builds greift weiterhin).
- **(c) Beide Opt-in-Formen geprüft:**
  - `dotnet watch --project VideoWebPlayer --property:EnableHotReloadInRuntimeConfigDevFile=true` startet
    sauber, erzeugt die erwarteten Hot-Reload-Manifestdateien (`browser-tools-key.private.json`/
    `.public.json`).
  - Die gleichnamige Umgebungsvariable (`EnableHotReloadInRuntimeConfigDevFile=true` als
    Prozessumgebungsvariable statt `--property:`) wurde zusätzlich separat getestet und zeigt dasselbe
    Ergebnis (hint 6 aus `plan-check.md`, Runde 2, vollständig abgedeckt: nicht nur `--property:`, auch die
    Umgebungsvariable).

## 7. Sicherheitsaudit vorher/nachher

- **Vorher** (Ausgangszustand, 10.0.16-Linie): `DOTNET_CLI_UI_LANGUAGE=en dotnet list package --vulnerable
  --include-transitive` → alle sechs Projekte „has no vulnerable packages" (siehe Bestandsaufnahme).
- **Nachher** (11.0.1-Linie, nach allen Festlegungen aus Abschnitt 1): `DOTNET_CLI_UI_LANGUAGE=en dotnet list
  VideoPlayer.sln package --vulnerable --include-transitive`, Exit 0, erneut für alle sechs Projekte „has no
  vulnerable packages", keine `Severity`-Treffer. Reproduzierbar mit obigem Befehl aus dem
  Repository-Wurzelverzeichnis; kein rechnerlokaler Pfad nötig.

## 8. Lauf-Nachweise

Alle Befehle unten liefen in **Iteration 2** (Behebung der Prüf-/Review-Befunde) aus dem
Repository-Wurzelverzeichnis, nach
`dotnet clean VideoPlayer.sln -c Debug` und `dotnet restore VideoPlayer.sln` (Exit 0, 4/6 Projekte „auf dem
neuesten Stand" nach dem Clean, 2 neu wiederhergestellt — Restore war sauber, keine `NU`-Warnungen). Diese
Nachweise ersetzen die rechnerlokalen `D:/scratch398/...`-Pfade einer früheren Fassung, die kein anderer
Agent nachprüfen konnte.

- **Restore:** `dotnet restore VideoPlayer.sln` → Exit 0, keine `NU`-Warnungen.
- **Build Debug (fresh, kein inkrementeller Leerlauf):** `dotnet build VideoPlayer.sln -c Debug --no-restore`
  → Exit 0, 139 Warnungen, 0 Fehler.
- **Build Release:** `dotnet build VideoPlayer.sln -c Release` → Exit 0, 139 Warnungen, 0 Fehler (identische
  Warnungsliste wie Debug, nur `CS8602`/`CS8604`/`CS0436`/`CS8618`/`BL0008`/`CS8601`/`CS8620`/`CS8603`/
  `CS0414` — deckt sich mit dem in `inventory/pakete.md:138` dokumentierten Ausgangszustand).
- **Statische Prüfung (Gate 3), echter Nachweis nach vorangegangenem `dotnet clean` + Restore (kein
  inkrementeller Leerlauf):** `dotnet build VideoPlayer.sln -c Debug --no-restore
  -p:TreatWarningsAsErrors=true "-p:WarningsNotAsErrors=NU1903;CS8601;CS8602;CS8603;CS8604;CS8618;CS8620;
  CS8629;CS0436;CS0414;BL0008"` (unveränderte Ausnahmeliste) → **Exit 0, 0 Fehler, 139 Warnungen.** Vor der
  Behebung der 46 in Abschnitt 3 gelisteten Analyzer-Fundstellen schlug derselbe Befehl in einem frischen
  Checkout mit 46 Fehlern fehl; eine frühere Fassung dieses Dokuments hatte stattdessen den Leerlauf eines
  inkrementellen Builds (ohne vorheriges `dotnet clean`/Entfernen von `bin`/`obj`) als „Exit 0, 0 Warnungen"
  ausgegeben — das war kein echter Nachweis.
- **Format-Prüfung:** `dotnet format VideoPlayer.sln --verify-no-changes --no-restore --severity error` →
  Exit 0, keine Abweichungen.
- **Playwright-Installation (Iteration 2, nicht der geforderte Endstandsnachweis):** `pwsh
  VideoWebPlayer.Tests/bin/Debug/net11.0/playwright.ps1 install` → Exit 0, keine Ausgabe. Das war nicht der wörtliche
  Workflow-Befehl aus Ablauf E.8 (Release-Pfad, `--with-deps chromium`); der korrekte Endstandsnachweis steht im
  folgenden Unterabschnitt.
- **EF-Core-Migrationsliste:** `dotnet ef migrations list` (im Verzeichnis `VideoWebPlayer`) → Exit 0,
  87 Migrationen, letzte `20261108204836_AddSetupTvSenderOnAir` — keine neue Migration seit dem
  Ausgangszustand (deckt sich mit Abschnitt 4).
- **Volle, ungefilterte Debug-Testsuite** (`dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj
  -c Debug`, deckt regulären Lauf und `Category=OsInterface` gemeinsam ab: 2578 + 433 = 3011 Tests):
  **3006 bestanden, 2 übersprungen, 3 Fehlschläge, 3011 gesamt, Dauer 6 min 53 s.** Fehlschläge:
  `TvSenderOnAirE2ETests.Admin_TogglesBackOnAir_StreamAndPlayerResume`,
  `TvSenderOnAirE2ETests.Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage`,
  `PlaylistPlaybackE2ETests.PlaylistSkipLockedEntriesE2ETest`, alle drei `System.TimeoutException` unter
  voller Parallelität der kompletten 3011-Test-Suite. Von diesen drei ist nur
  `Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage` in `inventory/tests.md` „Bekannt instabile Tests
  (Ausgangszustand)" bereits geführt; die beiden anderen waren zusätzliche Beobachtungen dieser Iteration unter
  Volllast und sind im Endstandsnachweis sowie im Handover als zu beobachtende Instabilitäten dokumentiert.
  Einzeln mit eigenem Filter wiederholt (`dotnet test … --no-build --filter
  "FullyQualifiedName~Admin_TogglesBackOnAir_StreamAndPlayerResume|
  FullyQualifiedName~Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage|
  FullyQualifiedName~PlaylistSkipLockedEntriesE2ETest"`): **3/3 bestanden, 0 fehlgeschlagen, Exit 0.**
  Ehrlicher Befund: Last-/Timing-Effekt bei voller Parallelität des kompletten Volllaufs, kein dauerhafter
  Ausfall, keine Regression durch diese Iteration oder durch den `net11.0`-Wechsel — in Isolation
  reproduzierbar stabil. Nicht deaktiviert, nicht abgeschwächt. Ein vorangegangener Testlauf in dieser
  Iteration (vor den Paketfestlegungen aus Abschnitt 1b/5, nur mit den Gate-3-Codekorrekturen aus
  Abschnitt 3) war vollständig grün: 3009 bestanden, 2 übersprungen, 0 Fehlschläge, 3011 gesamt, Dauer
  7 min 3 s — belegt, dass die Gate-3-Korrekturen für sich genommen keine Regression verursachen.
- `tools/MarkdownLinkCheck.Tests` (6/6 bestanden, **aus dem regulären Lauf oben enthalten** — diese Aussage
  war in Iteration 2 falsch: `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` läuft nur gegen
  dieses eine Testprojekt und schließt `tools/MarkdownLinkCheck.Tests` nicht mit ein, siehe die eigenständige
  Ausführung unter „Nachbesserung Iteration 3" unten) und `tools/SecretScan`: `dotnet build
  tools/SecretScan/SecretScan.csproj -c Debug` → Exit 0 (reines Build-Tool ohne eigenes Testprojekt) — **der
  Scanner selbst wurde in Iteration 2 nicht aufgerufen**, siehe ebenfalls unten. Linkprüfer
  `tools/MarkdownLinkCheck`: `dotnet run --project tools/MarkdownLinkCheck/MarkdownLinkCheck.csproj -c Debug
  -- .` → „Markdown link check passed (266 files, 310 local links)." (nach Behebung der 16 toten Links aus
  Abschnitt „Dokumentation" in `handover.md`). **Die Zeile `-- .` war keine gültige Verwendung des einzigen
  vom Tool geparsten Arguments `--root <Pfad>` (siehe `tools/MarkdownLinkCheck/Program.cs`); sie funktionierte
  nur zufällig, weil das Tool ohne erkanntes `--root` auf das aktuelle Arbeitsverzeichnis zurückfällt — siehe
  die korrigierte Form unten.**
- **Abdeckungsbericht, Publish (win-x64/linux-x64):** in Iteration 2 **nicht erneut ausgeführt** (teuer,
  nicht Teil der zehn gemeldeten Punkte, kein Hinweis auf eine Regression). Die zuletzt im Rahmen von
  Iteration 1 dokumentierten Werte (ReportGenerator 5.6.3 natives `net11.0`-Asset, 94,3 % Zeilenabdeckung;
  beide Publish-RIDs mit `Microsoft.NETCore.App`/`Microsoft.AspNetCore.App` `11.0.1`) wurden in Iteration 2
  nicht erneut erhoben und sind daher in dieser Fassung bewusst **nicht** als frischer Lauf behauptet. **In Iteration 3
  wurden sie ebenfalls zunächst nicht erneut ausgeführt** und waren damit als dauerhafter Endstandsnachweis offen.
  Der Prüfer der dritten Runde hat beide Läufe inzwischen auf dem code-relevanten Endstand `0f2e252` selbst
  nachgestellt; die Ergebnisse stehen im folgenden Unterabschnitt „Endstandsnachweis".

### Nachbesserung Iteration 3 (echte Neuläufe, 2026-12-14)

Alle folgenden Befehle liefen erneut aus dem Repository-Wurzelverzeichnis, nach den BL0013-/BL0016-
Korrekturen (siehe Abschnitte 3 und 10) und der `IdentityModelVersion`-Eigenschaft (Abschnitt 1a/10):

- **Build Debug (fresh nach `dotnet clean VideoPlayer.sln -c Debug` + `dotnet restore VideoPlayer.sln`,
  beide Exit 0):** Gate 3 (`dotnet build VideoPlayer.sln -c Debug --no-restore
  -p:TreatWarningsAsErrors=true` mit der unveränderten `WarningsNotAsErrors`-Liste) → **Exit 0, 0 Fehler,
  139 Warnungen** (identisch zum Ausgangswert und zu Iteration 2 — die 7 durch den echten BL0013-Fix neu
  aufgedeckten On-Demand-Aufrufe in `NavMenu.razor`, `SeasonalGenreList.razor`, `FavoritesList.razor`,
  `ContinueWatchingList.razor`, `PlaylistsList.razor`, `MediaSourceAdmin.razor` und
  `MediaSourceAdminDetails.razor` wurden auf `AuthenticationStateTask` umgestellt, bevor dieser Nachweis
  entstand, siehe `handover.md`).
- **Build Release:** `dotnet build VideoPlayer.sln -c Release --no-restore` → Exit 0, 139 Warnungen,
  0 Fehler.
- **Format-Prüfung:** `dotnet format VideoPlayer.sln --verify-no-changes --no-restore --severity error` →
  Exit 0, keine Abweichungen.
- **EF-Core-Migrationsliste/Pending-Model-Changes:** `dotnet ef migrations list` (im Verzeichnis
  `VideoWebPlayer`) → 87 Migrationen, letzte weiterhin `20261108204836_AddSetupTvSenderOnAir`; `dotnet ef
  migrations has-pending-model-changes` → „No changes have been made to the model since the last
  migration." Keine neue Migration durch diese Nachbesserungsrunde nötig.
- **Transitive Sicherheitsprüfung:** `dotnet list VideoPlayer.sln package --vulnerable
  --include-transitive` → Exit 0, für alle sechs Projekte (`VideoWebPlayer`, `VideoWebPlayer.Client`,
  `VideoWebPlayer.Tests`, `MarkdownLinkCheck`, `MarkdownLinkCheck.Tests`, `SecretScan`) „has no vulnerable
  packages given the current sources."
- **Linkprüfer, korrigierter Aufruf mit dem tatsächlich einzigen unterstützten Argument:** `dotnet run
  --project tools/MarkdownLinkCheck/MarkdownLinkCheck.csproj -c Debug -- --root .` → „Markdown link check
  passed (…, 310 local links)." Die konkrete Dateianzahl ist arbeitsverzeichnisabhängig (der damalige Lauf meldete
  270 Dateien, weil nicht versionierte lokale Dateien mitgezählt wurden) und deshalb kein dauerhafter Vergleichswert;
  der Nachweis ist der Exit-Code 0 über alle zum Prüfzeitpunkt gefundenen lokalen Links.
- **`tools/MarkdownLinkCheck.Tests`, als eigener, von der Hauptsuite unabhängiger Lauf (nicht „aus dem
  regulären Lauf oben enthalten", siehe Korrektur oben):** `dotnet test
  tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj -c Debug` → **Passed! 6/6, 0 fehlgeschlagen,
  486 ms.**
- **Secret-Scanner, tatsächlicher Lauf (in Iteration 2 nur gebaut, nie ausgeführt):** `dotnet run --project
  tools/SecretScan/SecretScan.csproj -c Debug -- --root .` → „Secret scan passed." (Exit 0, keine Treffer in
  Remotes oder gestageten Dateien).
- **Volle, ungefilterte Debug-Testsuite** (`dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj
  -c Debug --no-restore`, 3011 Tests gesamt): **3007 bestanden, 2 übersprungen, 2 Fehlschläge, Dauer 7 min.**
  Fehlschläge: `TvSenderOnAirE2ETests.Admin_TogglesBackOnAir_StreamAndPlayerResume` (Timeout beim Warten auf
  `#live-tv-video`) und `TvSenderOnAirE2ETests.Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage` —
  beide gehören zu den drei im Feature-Inventar (`inventory/tests.md`) als instabil dokumentierten E2E-Tests;
  nur `Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage` ist dort ausdrücklich als `[Flaky]` markiert.
  `PlaylistPlaybackE2ETests.PlaylistSkipLockedEntriesE2ETest` war in diesem Lauf nicht betroffen. Einzeln mit eigenem Filter **je dreimal** wiederholt (nicht nur einmal gemeinsam):
  - `Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage`: 3/3 bestanden (9 s, 9 s, 8 s).
  - `Admin_TogglesBackOnAir_StreamAndPlayerResume`: 3/3 bestanden (9 s, 9 s, 9 s).
  - `PlaylistSkipLockedEntriesE2ETest`: 1/3 regulär bestanden, 2/3 mit „Test Run Aborted" ohne
    Testergebnis abgebrochen — Ursache war eine gleichzeitig im selben Repository laufende, parallele
    `dotnet build`/`dotnet clean`-Invocation dieser Nachbesserungsrunde (Datei-Sperrkonflikt auf die
    Test-Assembly), kein Testfehlschlag. Nach Abschluss der parallelen Builds sauber wiederholt: 3/3
    bestanden (13 s, 23 s, 23 s).
  - `BackupUpload_NavigatingAwayDuringUpload_AbortsWithoutRedirectBack` (einmaliger Ausfall bereits in
    Iteration 2 als „beobachten" vermerkt, siehe `handover.md`): 3/3 bestanden (8 s, 9 s, 8 s).
  Ehrlicher Befund: Last-/Timing-Effekt der beiden `TvSenderOnAirE2ETests` bei voller Parallelität des
  3011-Test-Volllaufs, keine Regression durch die BL0013-/BL0016-Korrekturen oder die
  `IdentityModelVersion`-Eigenschaft dieser Runde — in Isolation jeweils reproduzierbar stabil. Nicht
  deaktiviert, nicht abgeschwächt.

### Endstandsnachweis (code-relevanter Stand `0f2e252`, ergänzt 2026-12-15)

Der code-relevante Endstand ist `0f2e252`. Die späteren Commits bis zu dieser Ergänzung ändern ausschließlich
Dokumentations- und Review-Artefakte, keinen compilierbaren Code und keine Projekt-/Paketdatei. Die Werte zu E.6,
E.7 und E.10 wurden in der unabhängigen dritten Plan-Review auf `0f2e252` erhoben. E.5, E.8, E.9, die fünf
Einzelläufe je instabilem Test und die ergänzenden Start-/Migrationsnachweise wurden am 2026-12-15 am selben
Codestand nachgestellt.

- **E.5, Testbuild Release:** `dotnet build VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-restore -c Release
  -p:NoWarn=NU1903` → Exit 0, 139 Warnungen, 0 Fehler. `VideoWebPlayer.Tests/bin/Release/net11.0/playwright.ps1`
  wurde vom Build erzeugt.
- **E.6, reguläre Lane in Release mit Abdeckung:** `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj
  --no-build -c Release --filter "Category!=E2E&Category!=OsInterface" --collect:"XPlat Code Coverage"` → Exit 0,
  **2578/2578 bestanden**.
- **E.7, Abdeckungsbericht:** ReportGenerator wurde frisch als `dotnet-reportgenerator-globaltool` `5.6.3` in einen
  Scratch-`--tool-path` installiert und über dessen vollen Shim-Pfad ohne jede `DOTNET_ROLL_FORWARD*`-Variable mit
  `COREHOST_TRACE=1` ausgeführt → Exit 0, `coverage-report/Summary.txt`, **Zeilenabdeckung 94,3 %** (Schwelle 70 %).
  Die drei Belegzeilen aus dem Trace lauten sinngemäß: (i) `App runtimeconfig.json from [.../.store/
  dotnet-reportgenerator-globaltool/5.6.3/.../tools/net11.0/any/ReportGenerator.dll]`; (ii) `Resolving FX directory,
  name 'Microsoft.NETCore.App' version '11.0.0'` → Auswahl von `C:/Program Files/dotnet/shared/
  Microsoft.NETCore.App/11.0.1`; (iii) `Loaded library from C:/Program Files/dotnet/shared/
  Microsoft.NETCore.App/11.0.1/hostpolicy.dll`. Die verwendete `tools/net11.0/any/ReportGenerator.runtimeconfig.json`
  nennt `"tfm": "net11.0"` und `Microsoft.NETCore.App` `11.0.0`; die Gegenprobe unter `tools/net10.0/any/` nennt
  `"tfm": "net10.0"`. Verwendet wurde also nicht das `net10.0`-Asset per Roll-Forward.
- **E.8, Browserinstallation:** Der Befehl wurde wörtlich aus beiden Workflows gelesen; beide Zeilen sind identisch:
  `pwsh VideoWebPlayer.Tests/bin/Release/net11.0/playwright.ps1 install --with-deps chromium` → Exit 0.
- **E.9, OsInterface-Lane in Release:** `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build
  -c Release --filter "Category=OsInterface" --logger "trx;LogFileName=test-results-os-interface.trx"` → Erstlauf
  Exit 1, **428 bestanden, 2 übersprungen, 3 fehlgeschlagen, 433 gesamt**, Dauer 7 min 3 s. Fehlschläge unter voller
  Parallelität: `TvSenderOnAirE2ETests.Admin_TogglesBackOnAir_StreamAndPlayerResume`,
  `TvSenderOnAirE2ETests.Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage` und
  `PlaylistPlaybackE2ETests.PlaylistSkipLockedEntriesE2ETest`.
  - `pwsh scripts/Retry-FlakyTests.ps1 -TestProject VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj -PrimaryTrx
    VideoWebPlayer.Tests/TestResults/test-results-os-interface.trx -Configuration Release` → Exit 0; der einzige
    `[Flaky]`-markierte Fehlschlag (`Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage`) wurde im Retry bestanden
    (`recovered`).
  - `pwsh scripts/Analyze-FlakyTestResults.ps1 -Path VideoWebPlayer.Tests/TestResults` → Exit 0, Auswertung von
    3212 Tests im Zeitfenster: 0 Quarantäne-Kandidaten, 4× „beobachten", nämlich
    `BackupUpload_NavigatingAwayDuringUpload_AbortsWithoutRedirectBack`, `PlaylistSkipLockedEntriesE2ETest`,
    `Admin_TogglesBackOnAir_StreamAndPlayerResume` und `Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage`;
    0 Re-Entry-Kandidaten.
  - Die beiden nicht `[Flaky]`-markierten Volllauf-Ausfälle wurden nach dem Testkonzept einzeln je dreimal wiederholt:
    `Admin_TogglesBackOnAir_StreamAndPlayerResume` 3/3 bestanden (je etwa 8 s),
    `PlaylistSkipLockedEntriesE2ETest` 3/3 bestanden (je etwa 11 s). Es gibt damit keinen dauerhaften Ausfall; die
    Erstlauf-Fehlschläge sind als Last-/Timing-Effekt der parallelisierten Lane einzustufen und bleiben ehrlich
    dokumentiert. Kein Test wurde deaktiviert oder abgeschwächt.
  - Ein zusätzlicher Kontrolllauf derselben Lane am selben Endstand (separates TRX-Verzeichnis) endete ebenfalls mit
    Exit 1: **429 bestanden, 2 übersprungen, 2 fehlgeschlagen, 433 gesamt**, Dauer 6 min 39 s. Erneut fielen
    `Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage` und `PlaylistSkipLockedEntriesE2ETest` aus;
    `Admin_TogglesBackOnAir_StreamAndPlayerResume` lief in diesem Lauf durch. Die Lane ist daher wörtlich nicht grün;
    die Einzelstabilität ändert daran nichts.
- **Instabile Tests nach dem Testkonzept, je fünf getrennte Release-Einzelläufe:**
  `Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage` 5/5 bestanden (je etwa 8–9 s),
  `LiveTv_ClipRun_RendersAggregatedBlockRow_WithInlineDetail` 5/5 bestanden (je etwa 8 s) und
  `Sendeplan_ClipFillBlock_ShowsBlockCardAndDetailOverlay` 5/5 bestanden (je etwa 8 s). Insgesamt 15/15 Exit 0.
- **E.10, Publish je RID:** `dotnet publish VideoWebPlayer/VideoWebPlayer.csproj -c Release -r win-x64
  --self-contained true -o <scratch>/publish/win-x64 -p:Version=0.0.0-local -p:NoWarn=NU1903` und derselbe Befehl mit
  `-r linux-x64` → je Exit 0. In beiden Ausgaben nennt `VideoWebPlayer.runtimeconfig.json` `"tfm": "net11.0"` und
  `includedFrameworks` `Microsoft.NETCore.App`/`Microsoft.AspNetCore.App` je `11.0.1`. `VideoWebPlayer.deps.json`
  enthält `runtimepack.Microsoft.NETCore.App.Runtime.<rid>/11.0.1` und
  `runtimepack.Microsoft.AspNetCore.App.Runtime.<rid>/11.0.1`, alle `Microsoft.IdentityModel.*` und
  `System.IdentityModel.Tokens.Jwt` auf `8.23.0`,
  `Microsoft.Bcl.Cryptography/11.0.1`, `msTools.Updater/1.0.0-rc.1` und `msTools.Backup/1.1.0-RC.4`. Native Assets:
  `libSkiaSharp.dll`/`e_sqlite3.dll` (win-x64) bzw. `libSkiaSharp.so`/`libe_sqlite3.so` (linux-x64). Keine
  Hot-Reload-Datei.
- **Ablauf D, Anwendungsstart:** Kontrolliert gestartet wurde die Release-Ausgabe aus dem Verzeichnis
  `VideoWebPlayer` als `dotnet bin/Release/net11.0/VideoWebPlayer.dll` mit `ASPNETCORE_ENVIRONMENT=Development`,
  `ASPNETCORE_URLS=http://127.0.0.1:<port>` und `ConnectionStrings__DefaultConnection="Data Source=<scratch-db>"`.
  Die Kontrollinstanz wartete bis zu 45 s auf `Now listening on` und beendete danach nur die jeweils eigene
  Prozess-ID. Ergebnis je Lauf: Verifikations-Exit 0, `Datenbank-Upgrade abgeschlossen.`, `Now listening on:` und
  `Application started.` im Log, keine `PendingModelChangesWarning` und keine unbehandelte Startausnahme.
  - Alt-Datenbank (Kopie der zuvor aus dem Altstand erzeugten `alt.db`): Verifikations-Exit 0.
  - Frische, vorher nicht vorhandene Datenbank: Verifikations-Exit 0, Datenbankdatei wurde angelegt und alle
    Migrationen angewendet. Wie bereits in `test-results.2.md` dokumentiert, protokolliert die frische Datenbank den
    vorbestehenden, nicht durch diese Migration verursachten Befund `UX_Setups_SingleRow` beim parallelen Anlegen der
    Setup-Zeile; die Anwendung läuft dennoch weiter und meldet `Now listening`. Der Befund gehört in einen separaten
    Auftrag.
  - `dotnet ef migrations list --connection "Data Source=D:/scratch398/alt.db"` und derselbe Befehl mit
    `"Data Source=D:/scratch398/neu.db"` (jeweils im Verzeichnis `VideoWebPlayer`) → je Exit 0, 87 Migrationen,
    letzte `20261108204836_AddSetupTvSenderOnAir`, keine Migration mit `(Pending)`.
- **Zusätzliche Paket-Kettenprobe:** `dotnet nuget why VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj
  Microsoft.Extensions.Validation` → Exit 0 und bestätigt die Kette `bunit 2.15.2` →
  `Microsoft.AspNetCore.Components.Web` → `Microsoft.AspNetCore.Components.Forms` → `Microsoft.Extensions.Validation`.

## 8a. Nachtrag 2026-12-16: parallele OsInterface-Stabilisierung

Nach der Nutzerentscheidung für Option 3 wurde die wiederholt nicht grüne parallele OsInterface-Lane untersucht.
Die dabei geänderten Dateien sind Test- und Diagnoseartefakte, kein Produktionscode:

- `VideoWebPlayer.Tests/Helpers/PlaylistsE2ETestBase.cs`: zustandsgetriebene Mehrfachauswahl statt einmaliger
  Klicks im Blazor-Circuit-Handover.
- `VideoWebPlayer.Tests/PlaylistDetailInteractionE2ETests.cs`: gleiche Härtung für Kachelklicks, Enter-Auswahl
  und das Öffnen des Cover-Panels.
- `VideoWebPlayer.Tests/TvSenderOnAirE2ETests.cs`: Schutz der regellos geseedeten laufenden Slots vor der
  Jugendschutz-Nachtsperre des asynchronen Sendeplan-Workers durch ausdrücklich `Unrestricted` gesetzten
  Unknown-Rating-Modus sowie Warten auf die tatsächlich decodierte Off-Air-Bildantwort. Der Worker läuft im
  Testhost weiter; die Running-Slot-Schutzregel der Produktion bleibt Teil der Ausführung.
- `VideoWebPlayer.Tests/BackupUploadE2ETests.cs`: der künstlich angehaltene Upload wird erst freigegeben,
  nachdem die Navigation das Upload-Element wirklich entfernt hat.
- `docs/help/stabilitaet/os-interface-tests.md`: Ursachen, Grenzen und Wiederholnachweise.

Die Gegenprobe ist testseitig belastbar: Ohne einen laufenden Slot scheitern die On-Air-Tests am erwarteten
`GET /api/tv-sender/on-air`-Status 404 oder am fehlenden Cover. Damit wird nicht lediglich eine träge UI
bestätigt. Die `Unrestricted`-Alterseinstufung ist dabei nur ein Testdaten-Setup, damit die produktive
Running-Slot-Schutzregel überhaupt greifen kann; die Produktion bleibt unverändert.

Lane-Nachweise:

- Erste parallele Nachweislane nach den Härtungen: **430 bestanden, 2 übersprungen, 1 fehlgeschlagen, 433
  gesamt, Exit 1**. Die vier ursprünglichen Flaky-Tests (`TvSenderOnAir` zweimal, `PlaylistSkipLockedEntries`,
  `BackupUpload_NavigatingAwayDuringUpload`) waren darin bestanden; neu fiel nur
  `CoverPanel_InvalidFile_ShowsTheServerValidationMessageInThePanel` beim noch nicht bereiten Upload-Eingabefeld.
- Daraufhin wurde auch das Cover-Panel zustandsgetrieben gehärtet. Die finale vollständige parallele Lane lief am
  2026-12-16 mit **431 bestanden, 2 übersprungen, 0 fehlgeschlagen, 433 gesamt, Exit 0** (Dauer 7 min 23 s). Darin
  bestanden ausdrücklich `Admin_TogglesBackOnAir_StreamAndPlayerResume`,
  `Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage`, `PlaylistSkipLockedEntriesE2ETest`,
  `BackupUpload_NavigatingAwayDuringUpload_AbortsWithoutRedirectBack` und
  `CoverPanel_InvalidFile_ShowsTheServerValidationMessageInThePanel`. Der zusätzliche ungefilterte
  Debug-Gesamtlauf lief ebenfalls grün: **3009 bestanden, 2 übersprungen, 0 fehlgeschlagen, 3011 gesamt, Exit 0**
  (Dauer 8 min 24 s). Details und TRX-Zähler stehen in `test-results.md` des Schritts.

## 9. msTools-Kompatibilitätsnachweis

- `msTools.Updater` 1.0.0-rc.1 unter `net11.0`: Anwendung erreicht gegen `alt.db` (vorhandene,
  vor dem Upgrade erzeugte Datenbank) und eine frische `neu.db` den HTTP-Start (`Now listening`); keine
  `PendingModelChangesWarning`, keine ausstehenden Migrationen. Bei der frischen Datenbank erscheint der
  vorbestehende, nicht migrationsbezogene `UX_Setups_SingleRow`-Parallelitätsbefund im Log, ohne den Start zu
  verhindern (siehe Abschnitt 8 und `test-results.2.md`).
- `msTools.Backup` 1.1.0-RC.4 (`net10.0`) unter `net11.0` binärkompatibel: läuft ohne
  `MissingMethodException`/`TypeLoadException` in allen Belegklassen (siehe Tabelle unten).

**Lane und Ergebnis je Belegklasse** (aus dem vollen, ungefilterten Debug-Lauf in Abschnitt 8 — alle Daten
stammen aus denselben TRX-Ergebnissen, hier nur nach Belegklasse aufgeschlüsselt; keine der Klassen gehört
zu den drei bekannten instabilen Tests):

| Bibliothek | Klasse | Lane | Ergebnis |
|---|---|---|---|
| `msTools.Updater` | `MsToolsUpdaterIntegrationTests` | regulär (kein `Category`-Trait) | grün |
| `msTools.Updater` | `AutoUpdateProtectedFilesTests` | regulär | grün |
| `msTools.Updater` | `UpdateSettingsServiceTests`/`_Iis` | regulär | grün |
| `msTools.Updater` | `UpdatesPageE2ETests` | E2E/OsInterface (`[Trait("Category","E2E")]` je Testmethode) | grün |
| `msTools.Updater` | `UpdateAdminServiceTests` | regulär | grün |
| `msTools.Updater` | `UpdateBackupCoordinatorTests` | regulär | grün |
| `msTools.Updater` | `UpdateBackupEventBinderTests` | regulär | grün |
| `msTools.Updater` | `UpdatesControllerAuthorizationTests` | regulär | grün |
| `msTools.Updater` | `UpdatesControllerInstallApiTests` | regulär | grün |
| `msTools.Backup` | `VideoWebPlayerBackupFacadeTests` | regulär | grün |
| `msTools.Backup` | `RestoreBackupJobServiceTests` | regulär | grün |
| `msTools.Backup` | `BackupUploadE2ETests` | E2E/OsInterface (`[Trait("Category","E2E")]` je Testmethode) | grün |
| `msTools.Backup` | `VideoWebPlayerBackupDataTests*` | regulär | grün |
| `msTools.Backup` | `BackupUploadSessionServiceTestSupport` (Hilfsklasse) | regulär (kein eigener Testlauf) | n/a |
| `msTools.Backup` | `RestoreInProgressMiddlewareTests` | regulär | grün |
| `msTools.Backup` | `VideoWebPlayerAutomaticBackupRunnerTests` | regulär | grün |
| `msTools.Backup` | `VideoWebPlayerUpdateBackupServiceTests` | regulär | grün |

## 9a. Abgleich der msTools-Belegklassen gegen den tatsächlichen Code (Hinweis 5 aus `plan-check.md`)

`plan.md` nennt in „Belege für die neuen msTools-Versionen" zehn Klassen/Klassenfamilien (`MsToolsUpdaterIntegrationTests`,
`AutoUpdateProtectedFilesTests`, `UpdateSettingsServiceTests`/`_Iis`, `UpdatesPageE2ETests`,
`VideoWebPlayerBackupFacadeTests`, `RestoreBackupJobServiceTests`, `BackupUploadE2ETests`,
`VideoWebPlayerBackupDataTests*`). Ein Codeabgleich (`grep -rl "msTools" VideoWebPlayer.Tests --include="*.cs"`)
findet neun weitere Klassen mit direktem `using msTools.Updater;`/`using msTools.Backup;`, die in der Liste
fehlen:

| Bibliothek | Klasse | Datei |
|---|---|---|
| `msTools.Backup` | `BackupUploadSessionServiceTestSupport` (Hilfsklasse, keine eigene Testklasse) | `VideoWebPlayer.Tests/Helpers/BackupUploadSessionServiceTestSupport.cs` |
| `msTools.Backup` | `RestoreInProgressMiddlewareTests` | `VideoWebPlayer.Tests/RestoreInProgressMiddlewareTests.cs` |
| `msTools.Updater` | `UpdateAdminServiceTests` | `VideoWebPlayer.Tests/Services/UpdateAdminServiceTests.cs` |
| `msTools.Updater` | `UpdateBackupCoordinatorTests` | `VideoWebPlayer.Tests/Services/UpdateBackupCoordinatorTests.cs` |
| `msTools.Updater` | `UpdateBackupEventBinderTests` | `VideoWebPlayer.Tests/Services/UpdateBackupEventBinderTests.cs` |
| `msTools.Updater` | `UpdatesControllerAuthorizationTests` | `VideoWebPlayer.Tests/UpdatesControllerAuthorizationTests.cs` |
| `msTools.Updater` | `UpdatesControllerInstallApiTests` | `VideoWebPlayer.Tests/UpdatesControllerInstallApiTests.cs` |
| `msTools.Backup` | `VideoWebPlayerAutomaticBackupRunnerTests` | `VideoWebPlayer.Tests/VideoWebPlayerAutomaticBackupRunnerTests.cs` |
| `msTools.Backup` | `VideoWebPlayerUpdateBackupServiceTests` | `VideoWebPlayer.Tests/Services/VideoWebPlayerUpdateBackupServiceTests.cs` |

Das deckt sich mit dem Befund aus `plan-check.md`, Runde 2 (dort als „mindestens acht zusätzliche,
direkt nutzende Testklassen" benannt). Alle neun laufen in der regulären Lane und/oder im
Debug-Volllauf (siehe Abschnitt 8) mit; keine davon ist Teil der E2E/OsInterface-Lane. Sie bestätigen
zusätzlich zu den in `plan.md` genannten Klassen die Lauffähigkeit beider msTools-Bibliotheken unter
`net11.0`.

## 10. `System.IdentityModel.Tokens.Jwt`-Versionsprüfung und IdentityModel-Versionsangleichung

`Microsoft.AspNetCore.Authentication.JwtBearer 11.0.1`s Nuspec verlangt für
`Microsoft.IdentityModel.Protocols.OpenIdConnect` nur `8.19.2`. Das liegt unter der Schwelle `8.23.0` aus
`plan.md`, daher bleibt `System.IdentityModel.Tokens.Jwt` korrekt bei `8.23.0` (unverändert, **direkte**
`PackageReference` in `VideoWebPlayer.csproj:54`, siehe Korrektur in Abschnitt 1a).

**Korrektur gegenüber einer früheren Fassung dieses Abschnitts:** Ohne weitere Festlegung löste
`dotnet list package --include-transitive` `Microsoft.IdentityModel.Protocols` und
`.Protocols.OpenIdConnect` bei `8.19.2` auf, während `Abstractions`, `JsonWebTokens`, `Logging`, `Tokens`
und `System.IdentityModel.Tokens.Jwt` selbst bei `8.23.0` standen. Eine frühere Fassung begründete diesen
Split mit „getrennte Assemblies ohne gegenseitige Bindung auf dieselbe Paketversion" — das ist sachlich
falsch: Die nuspec von `Microsoft.IdentityModel.Protocols.OpenIdConnect 8.19.2` hängt von
`System.IdentityModel.Tokens.Jwt` und `Microsoft.IdentityModel.Protocols` (8.19.2) ab, Letzteres wiederum
von `Microsoft.IdentityModel.Tokens`. `Microsoft.IdentityModel.Tokens.dll` 8.23.0 gewährt `InternalsVisibleTo`
an `Microsoft.IdentityModel.Protocols` und `.Protocols.OpenIdConnect`; `Microsoft.IdentityModel.Logging.dll`
8.23.0 gewährt es an `Protocols`. Die `8.19.2`-Assemblys können also interne APIs der `8.23.0`-Assemblys
nutzen — gemischte Versionen können zur Laufzeit `MissingMethodException`/`TypeLoadException` auf den
JWT-Bearer-/OIDC-Pfaden auslösen. Dieser Split bestand bereits unverändert im Ausgangszustand vor diesem
Schritt, das hebt die Designentscheidung aus `plan.md` (gleiche `System.IdentityModel.Tokens.Jwt`-Version
für die ganze Familie) aber nicht auf.

**Behoben:** `VideoWebPlayer.csproj` erhält eine direkte `PackageReference`
`Microsoft.IdentityModel.Protocols.OpenIdConnect` `8.23.0` (zieht `Protocols 8.23.0` mit nach). Nach
`dotnet restore` zeigt `dotnet list VideoWebPlayer/VideoWebPlayer.csproj package --include-transitive`:

```
> Microsoft.IdentityModel.Protocols.OpenIdConnect   8.23.0   8.23.0
> System.IdentityModel.Tokens.Jwt                   8.23.0   8.23.0
> Microsoft.IdentityModel.Abstractions    8.23.0
> Microsoft.IdentityModel.JsonWebTokens   8.23.0
> Microsoft.IdentityModel.Logging         8.23.0
> Microsoft.IdentityModel.Protocols       8.23.0
> Microsoft.IdentityModel.Tokens          8.23.0
```

Alle `Microsoft.IdentityModel.*`- und `System.IdentityModel.Tokens.Jwt`-Pakete stehen jetzt einheitlich bei
`8.23.0`. Die vollständige Testsuite inkl. aller JWT-Bearer-/Auth-Pfade läuft weiterhin fehlerfrei (siehe
Abschnitt 8).
