# Paketmatrix Schritt 2: TFM und Pakete

Dauerhafter Beleg zu Issue #398, Schritt 2 (`net10.0` → `net11.0`, Microsoft-Paketlinie `11.0.1`). Ergänzt
`docs/projects/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak/handover.md`.

## 1. Paketversionen (13 direkte Microsoft-Pakete + 2 transitive Festlegungen)

| Paket | Projekt(e) | Alt | Neu | Lizenz | TFM-Assets (`lib/`) |
|---|---|---|---|---|---|
| `Microsoft.AspNetCore.Authentication.JwtBearer` | VideoWebPlayer | 10.0.16 | 11.0.1 | MIT | net11.0 |
| `Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore` | VideoWebPlayer | 10.0.16 | 11.0.1 | MIT | net11.0 |
| `Microsoft.AspNetCore.Identity.EntityFrameworkCore` | VideoWebPlayer | 10.0.16 | 11.0.1 | MIT | net11.0 |
| `Microsoft.EntityFrameworkCore.Design` | VideoWebPlayer | 10.0.16 | 11.0.1 | MIT | net11.0 |
| `Microsoft.EntityFrameworkCore.Sqlite` | VideoWebPlayer, VideoWebPlayer.Tests | 10.0.16 | 11.0.1 | MIT | net11.0 |
| `Microsoft.EntityFrameworkCore.Tools` | VideoWebPlayer | 10.0.16 | 11.0.1 | MIT | net11.0 |
| `Microsoft.Extensions.Logging.Abstractions` | VideoWebPlayer.Client, VideoWebPlayer.Tests | 10.0.16 | **entfernt (NU1510)** | – | – |
| `Microsoft.Extensions.Configuration.Abstractions` | VideoWebPlayer.Client | 10.0.16 | **entfernt (NU1510)** | – | – |
| `Microsoft.Extensions.Http` | VideoWebPlayer.Client | 10.0.16 | 11.0.1 | MIT | net10.0/net11.0/net462/netstandard2.0 |
| `Microsoft.AspNetCore.Mvc.Testing` | VideoWebPlayer.Tests | 10.0.16 | 11.0.1 | MIT | net11.0 |
| `Microsoft.EntityFrameworkCore.InMemory` | VideoWebPlayer.Tests | 10.0.16 | 11.0.1 | MIT | net11.0 |
| `Microsoft.Extensions.Validation` | VideoWebPlayer.Tests | 10.0.16 | 11.0.1 | MIT | net11.0 |
| `Microsoft.Bcl.Cryptography` (transitiv, gepinnt) | VideoWebPlayer | 10.0.16 | 11.0.1 | MIT | net10.0/net11.0/net462/netstandard2.0/netstandard2.1 |
| `System.IdentityModel.Tokens.Jwt` (transitiv, gepinnt) | VideoWebPlayer | 8.23.0 | 8.23.0 (unverändert) | MIT | siehe Abschnitt 3 |

NU1510-Kürzungen wurden entfernt statt unterdrückt, siehe Abschnitt „Für den Prüfer: per NU1510 entfernte
Einträge" in `handover.md`.

## 2. msTools-Ergebnisse

- **`msTools.Updater`**: `0.11.0-rc.6` → `1.0.0-rc.1`, einzige `net11.0`-fähige Linie, bezogen über
  `gh release download v1.0.0-rc.1 -R martin-stromberg/msTools.Updater -p "*.nupkg" -D lib/packages`.
  Nuspec: Lizenz MIT, `lib/`-Gruppe nur `net11.0`, Abhängigkeiten `Microsoft.Extensions.Configuration.Binder`,
  `Microsoft.Extensions.Http`, `System.Management`, alle auf `11.0.1`.
  Veröffentlichtes Paket-DLL im Publish-Output vorhanden (`msTools.Updater.dll`, win-x64 und linux-x64).
- **`msTools.Backup`**: **unverändert** bei `1.1.0-RC.4` (`net10.0`, binärkompatibel unter `net11.0`), auf
  ausdrückliche Anwenderentscheidung vom 2026-12-14 (Nachtrag zu `plan.md`, Commit `1862e2a`) — das reale
  .NET-11-Upgrade mit Hauptversionswechsel (`2.0.0-RC.1`) ist einem eigenen Issue vorbehalten. Build und
  Testlauf bestätigen die Binärkompatibilität unter `net11.0` (kein Fehler, keine Warnung zur Laufzeit).

## 3. Ersatz-API-Liste

Keine. `dotnet build` (Debug und Release) läuft nach dem Paket-/TFM-Wechsel ohne neue Fehler/Warnungen
(185 Warnungen vorher wie nachher, ausschließlich die bereits aus Schritt 1 bekannten `BL00xx`-Hinweise in
Razor-Komponenten). Keine der angehobenen Microsoft-Bibliotheken führt einen Breaking Change in den hier
verwendeten APIs.

## 4. Modellvergleich (EF Core)

`dotnet ef migrations has-pending-model-changes` (nach Anhebung des globalen `dotnet-ef`-Werkzeugs auf
`11.0.1`) meldet **„No changes have been made to the model."** Keine Migration, kein Backup-Tabellen-/
Spalten-Eintrag, kein Regressionstest nötig — wie von `plan.md` erwartet.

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
- **Nachher** (11.0.1-Linie): derselbe Befehl, erneut alle sechs Projekte „has no vulnerable packages",
  keine `Severity`-Treffer (`D:/scratch398/vulnerable-final.log`).

## 8. Lauf-Nachweise

- **Build:** `dotnet build VideoPlayer.sln` Debug und Release je Exit 0, 185 Warnungen (unverändert
  gegenüber dem Ausgangszustand, keine neuen).
- **Statische Prüfung (Gate 3):** Release-Build mit `TreatWarningsAsErrors=true` (unveränderte
  `WarningsNotAsErrors`-Liste) → Exit 0, 0 Warnungen, 0 Fehler.
- **Reguläre Testsuite (ohne E2E/OsInterface-Filter), Release, frisches `--results-directory`
  (`VideoWebPlayer.Tests/TestResults/net11-regular`):** 2578/2578 bestanden, 0 fehlgeschlagen (deckt sich
  exakt mit dem Ausgangszustand).
- **OsInterface-Lauf (`--filter "Category=OsInterface"`, frisches `--results-directory`
  `net11-osinterface`):** 430 bestanden, 2 übersprungen, **1 Fehlschlag**
  (`BackupUploadE2ETests.BackupUpload_NavigatingAwayDuringUpload_AbortsWithoutRedirectBack`), 433 gesamt.
  `scripts/Retry-FlakyTests.ps1` stuft diesen Fehlschlag nicht als bereits bekannten Flaky-Test ein
  („Keine Flaky-Fehlschlaege: 1 Fehlschlag/Fehlschlaege im Primaerlauf, davon keiner Flaky-markiert").
  `scripts/Analyze-FlakyTestResults.ps1` markiert den Test als „beobachten" (3 Läufe, 1 Fehlschlag, 33 %).
  Einzeln mit eigenem Filter **3× wiederholt: 3/3 bestanden** (`D:/scratch398/single-backupupload-1.log` bis
  `-3.log`). Ehrlicher Befund: in der vollen, parallelen OsInterface-Suite ein einmaliger, unter Isolation
  nicht reproduzierbarer Fehlschlag — ein neu beobachteter, nicht vorher bekannter Flaky-Kandidat, kein
  dauerhafter Ausfall. Nicht deaktiviert, nicht abgeschwächt.
- **Drei bekannte instabile Tests** (aus der Bestandsaufnahme), je 5× einzeln wiederholt:
  `TvSenderOnAirE2ETests.Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage` 5/5,
  `LiveTvClipBlocksE2ETests.LiveTv_ClipRun_RendersAggregatedBlockRow_WithInlineDetail` 5/5,
  `TVSenderAdminClipBlocksE2ETests.Sendeplan_ClipFillBlock_ShowsBlockCardAndDetailOverlay` 5/5 — alle
  stabil.
- **Volle, ungefilterte Debug-Testsuite** (`dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj
  --no-build -c Debug`, frisches `--results-directory net11-full-debug`): 3007 bestanden, 2 übersprungen,
  **2 Fehlschläge**, 3011 gesamt, Dauer 7 min 57 s
  (`VideoWebPlayerTests.TvSenderOnAirE2ETests.Admin_TogglesBackOnAir_StreamAndPlayerResume` und
  `PlaylistPlaybackE2ETests.PlaylistSkipLockedEntriesE2ETest`, beide `System.TimeoutException` unter voller
  Parallelität der kompletten 3011-Test-Suite). `scripts/Retry-FlakyTests.ps1` kennt keinen der beiden als
  bereits bekannten Flaky-Test. Beide einzeln mit eigenem Filter 3× wiederholt: **je 3/3 bestanden**
  (`D:/scratch398/single-playlistskip-1.log` bis `-3.log`, `D:/scratch398/single-togglesback-1.log` bis
  `-3.log`). Ehrlicher Befund: Last-/Timing-Effekt bei voller Parallelität des kompletten Debug-Volllaufs,
  kein dauerhafter Ausfall, keine Regression durch den `net11.0`-Wechsel — in Isolation reproduzierbar
  stabil. Nicht deaktiviert, nicht abgeschwächt. Das deckt sich mit dem bereits aus früheren Läufen dieses
  Projekts bekannten Muster (siehe `handover.md`, Schritt 1).
- `tools/MarkdownLinkCheck.Tests` (6/6 bestanden) und `tools/SecretScan` (Exit 0, „Secret scan passed."),
  Linkprüfer `tools/MarkdownLinkCheck` („Markdown link check passed").
- **Abdeckungsbericht (ReportGenerator 5.6.3, natives `net11.0`-Asset, kein `DOTNET_ROLL_FORWARD`-Schalter
  gesetzt):** `COREHOST_TRACE=1` bestätigt den Lauf über
  `tools\net11.0\any\ReportGenerator.dll`, aufgelöstes Framework `Microsoft.NETCore.App 11.0.1`
  (`ReportGenerator.runtimeconfig.json`: `"tfm": "net11.0"`, `"version": "11.0.0"`,
  `rollForwardOnNoCandidateFx: 2` greift auf die installierte `11.0.1`-Laufzeit, **nicht** auf eine
  `net10.0`-Linie — das Tool wählt sein eigenes `net11.0`-Asset, kein Roll-Forward über die Hauptversion),
  `hostpolicy.dll` geladen aus `C:\Program Files\dotnet\shared\Microsoft.NETCore.App\11.0.1\hostpolicy.dll`.
  Zeilenabdeckung 94,3 % (167659/177628 Zeilen) ≥ 70 %, deckt sich mit dem Ausgangszustand.
- **Publish (win-x64, linux-x64), self-contained Release:** beide Exit 0.
  `VideoWebPlayer.runtimeconfig.json` zeigt für beide RIDs `"tfm": "net11.0"`,
  `Microsoft.NETCore.App` und `Microsoft.AspNetCore.App` je `11.0.1` (nicht die verwundbare `11.0.0`).
  `VideoWebPlayer.deps.json` referenziert `runtimepack.Microsoft.NETCore.App.Runtime.<rid>/11.0.1` und
  `runtimepack.Microsoft.AspNetCore.App.Runtime.<rid>/11.0.1` für beide RIDs. Native Assets vorhanden
  (`libSkiaSharp.dll`/`e_sqlite3.dll` unter win-x64; `libSkiaSharp.so`/`libe_sqlite3.so` unter linux-x64).
  Keine Hot-Reload-Datei im Publish-Output. `msTools.Backup.dll` und `msTools.Updater.dll` beide vorhanden.

## 9. msTools-Kompatibilitätsnachweis

- `msTools.Updater` 1.0.0-rc.1 unter `net11.0`: Anwendung startet fehlerfrei gegen `alt.db` (vorhandene,
  vor dem Upgrade erzeugte Datenbank) und eine frische `neu.db`; keine `PendingModelChangesWarning`, keine
  ausstehenden Migrationen.
- `msTools.Backup` 1.1.0-RC.4 (`net10.0`) unter `net11.0` binärkompatibel: `BackupUploadE2ETests` und
  `VideoWebPlayerAutomaticBackupRunnerTests` (u. a. in der vollen Testsuite enthalten) laufen ohne
  `MissingMethodException`/`TypeLoadException`; der einzige im OsInterface-Lauf beobachtete Einzelfehlschlag
  (siehe Abschnitt 8) ist ein Timing-/Navigationsassert, kein Lade- oder Kompatibilitätsfehler.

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

## 10. `System.IdentityModel.Tokens.Jwt`-Versionsprüfung

`Microsoft.AspNetCore.Authentication.JwtBearer 11.0.1`s Nuspec verlangt für
`Microsoft.IdentityModel.Protocols.OpenIdConnect` mindestens `8.19.2`. Das liegt unter der Schwelle
`8.23.0` aus `plan.md`, daher bleibt `System.IdentityModel.Tokens.Jwt` korrekt bei `8.23.0` (unverändert).
`dotnet list package --include-transitive` zeigt dabei `Microsoft.IdentityModel.Protocols` und
`.Protocols.OpenIdConnect` weiterhin bei `8.19.2`, während `Abstractions`, `JsonWebTokens`, `Logging`,
`Tokens` und `System.IdentityModel.Tokens.Jwt` selbst bei `8.23.0` liegen. Dieser Split bestand bereits
unverändert im Ausgangszustand vor diesem Schritt (siehe Bestandsaufnahme-Beleg,
`D:/scratch398/baseline-package-graph.log`): `Protocols`/`Protocols.OpenIdConnect` werden von keinem
Paket im Graphen auf eine höhere Version angehoben, weil nur `JwtBearer` sie direkt anfordert (mit
`8.19.2`) und `System.IdentityModel.Tokens.Jwt`/`Tokens`/`JsonWebTokens` sie nicht transitiv referenzieren.
Es handelt sich um getrennte Assemblies ohne gegenseitige Bindung auf dieselbe Paketversion; die
Anwendungstests (inkl. aller JWT-Bearer-Auth-Pfade in der vollen Testsuite) laufen fehlerfrei. Keine
Änderung durch diesen Schritt nötig oder vorgenommen — der Split ist vorbestehend und nicht neu.
