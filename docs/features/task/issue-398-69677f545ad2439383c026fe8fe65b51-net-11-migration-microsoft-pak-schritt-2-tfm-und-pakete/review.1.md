# Plan-Review

## Ergebnis

**Status:** Offene Aufgaben vorhanden

Geprüft wurde der Arbeitsbaum auf `ed599a0` gegen `plan.md` (inkl. Planänderung `1862e2a` zu `msTools.Backup`)
und `requirement.md`. Der Selbstbericht (`paketmatrix-schritt-2.md`, `handover.md`) wurde nicht übernommen,
sondern nachgestellt. Selbst ausgeführt (SDK `11.0.101`, `DOTNET_CLI_UI_LANGUAGE=en`): `dotnet restore
--force-evaluate`, `dotnet list package --include-transitive` und `--vulnerable`, `dotnet nuget why`, Release-Build
`--no-incremental`, Gate 3 wörtlich wie in `pr-staging-ci.yml` Zeile 111–112 (mit `--no-incremental`), Gate 1,
`dotnet ef migrations has-pending-model-changes`, `dotnet ef migrations list` gegen Kopien von `alt.db`/`neu.db`,
`MarkdownLinkCheck.Tests`, Linkprüfer, Secret-Scanner, `gh release list`. Ausgewertet: TRX der drei Lanes, die
Einzellauf-Logs, der `COREHOST_TRACE` und die Publish-Ausgaben des Implementierers.

**Blockierend ist vor allem Gate 3:** Die statische Analyse, wie sie die CI ausführt, scheitert unter `net11.0` mit
46 Fehlern. Der Beleg „Gate 3 → Exit 0“ in der Paketmatrix beruht auf einem inkrementellen Leerlauf.

## Umgesetzte Planelemente

**Zielframework und Pakete**

- [x] `TargetFramework` = `net11.0` in allen sechs `.csproj` (`VideoWebPlayer`, `VideoWebPlayer.Client`,
  `VideoWebPlayer.Tests`, `tools/MarkdownLinkCheck`, `tools/MarkdownLinkCheck.Tests`, `tools/SecretScan`), vorhanden.
- [x] 13 Microsoft-Einträge, einheitlich `11.0.1` (nicht `11.0.0`). `VideoWebPlayer`: 6 Einträge auf `11.0.1`.
  `VideoWebPlayer.Client`: `Microsoft.Extensions.Http` auf `11.0.1`, `Microsoft.Extensions.Logging.Abstractions` und
  `Microsoft.Extensions.Configuration.Abstractions` per NU1510 entfernt. `VideoWebPlayer.Tests`: `Mvc.Testing`,
  `EntityFrameworkCore.InMemory` und `EntityFrameworkCore.Sqlite` auf `11.0.1`, `Logging.Abstractions` per NU1510
  entfernt.
  - Die Entfernung ist nachgeprüft: `obj/project.assets.json` von Client und Tests führt beide IDs in
    `packagesToPrune` mit `(,11.0.32767]`. `shared/Microsoft.NETCore.App/11.0.1` enthält
    `Microsoft.Extensions.Logging.Abstractions.dll` und `Microsoft.Extensions.Configuration.Abstractions.dll`.
  - Ein Restore ohne die Einträge meldet keine NU-Warnung.
- [x] Festlegungen `Microsoft.Bcl.Cryptography` und `Microsoft.Extensions.Validation` stehen auf `11.0.1`. Beide sind
  nicht im Prune-Satz, also kein NU1510. Zum Kommentar siehe „Offene Aufgaben“.
- [x] `System.IdentityModel.Tokens.Jwt` bleibt bei `8.23.0` nach der Planregel: Die nuspec von JwtBearer `11.0.1`
  verlangt `Microsoft.IdentityModel.Protocols.OpenIdConnect` `8.19.2`, also weniger als `8.23.0`. Die Folgebedingung
  ist offen, siehe unten.
- [x] `msTools.Updater` steht auf `1.0.0-rc.1` in `VideoWebPlayer.csproj` und `VideoWebPlayer.Tests.csproj`.
  - `gh release list` zeigt `v1.0.0-rc.1` als höchste Version.
  - Die nuspec belegt `lib/net11.0`, MIT und Abhängigkeiten auf `11.0.1`.
  - Die alte nupkg ist per `git rm` entfernt (`a40ae77`).
- [x] `msTools.Backup` ist unverändert `1.1.0-RC.4`: `PackageReference` und `lib/packages/msTools.Backup.1.1.0-RC.4.nupkg`
  sind byte-identisch zu `fc0392e`. Das entspricht der Anwenderentscheidung.
- [x] Serilog (4 Pakete) ist unverändert, die übrigen direkten Abhängigkeiten auch. `dotnet restore --force-evaluate`
  meldet keine NU-Warnung, also ist kein Bedarfskriterium ausgelöst.
- [x] Der aufgelöste Graph enthält kein `Microsoft.*` der Linie 10.0.x. Einziger `System.*`-10.0.x-Rest ist
  `System.Composition*` `10.0.1`. Er ist als Design-Time-Abhängigkeit von `EntityFrameworkCore.Design`
  (`PrivateAssets=all`) begründet (Hinweis 7). `System.Management`, `System.CodeDom` und
  `System.Diagnostics.EventLog` stehen auf `11.0.1`.
- [x] `global.json` (`11.0.101`) und `NuGet.config` sind unverändert.

**Datenbank und Start**

- [x] Modellvergleich, im Review wiederholt: `dotnet ef` `11.0.1` meldet „No changes have been made to the model since
  the last migration.“, Exit 0. Es gibt keine Migration und keinen Eintrag in `VideoWebPlayerBackupData`. Die bedingten
  Tests und die Fälle C.4 und 5a entfallen damit zu Recht.
- [x] Anwendungsstart mit `alt.db` und `neu.db`: In beiden Startlogs steht „Now listening on“. `dotnet ef migrations
  list`, im Review gegen Kopien beider Datenbanken ausgeführt, zeigt 0× „(Pending)“.
- [x] Hot-Reload-Bewertung (a)–(c) ist dokumentiert. (a) ist am Debug-`runtimeconfig.json` nachgeprüft: kein
  `runtimeconfig.dev.json`, keine `MetadataUpdater`/`StartupHookProvider`-Schalter. Die Eigenschaft in
  `VideoWebPlayer.csproj` Zeile 24 ist unverändert.

**CI**

- [x] 9× `dotnet-version: 11.0.x` (einzeilig), Schrittname `Setup .NET 11 SDK`, Übergangskommentare entfernt.
  `build-and-package/action.yml` Zeile 3 ist ohne den .NET-10-Zusatz.
- [x] Playwright-Pfad `VideoWebPlayer.Tests/bin/Release/net11.0/playwright.ps1` in beiden Workflows, identisch
  (`pr-staging-ci.yml:216`, `staging-ci.yml:193`).
- [x] ReportGenerator steht auf `5.6.3` in beiden Workflows (`:147`, `:126`). Es gibt keine Roll-Forward-Variable.
- [x] Grep nach `10.0.x|net10|NET 10|.NET-10` in `.github` ohne Treffer (Szenario 16). Die
  `WarningsNotAsErrors`-Zeile ist unverändert (Szenario 10, Diff leer).

**Dokumentation**

- [x] `README.md` hat das Badge „.NET 11“ (Zeile 7). Der Übergangssatz in Zeile 56 ist ersetzt.
- [x] `docs/GUIDE_Installation.md`: Der .NET-10-Laufzeitpunkt ist entfernt, das Datum steht auf `2026-12-14`.
- [x] `docs/RELEASE_NOTES.md` hat neue EN- und DE-Einträge mit der korrigierten ReportGenerator-Begründung („native
  `net11.0` asset instead of rolling forward across a major runtime version“, ohne Plan-Prüfer-Einschub). Lücken siehe
  unten.
- [x] Die repositoryweite Restsuche, im Review wiederholt, findet nur beabsichtigte Treffer.
- [x] Die Paketmatrix `docs/projects/.../paketmatrix-schritt-2.md` ist angelegt. Inhaltliche Lücken siehe unten.
- [x] `handover.md` hat den Abschnitt „Schritt 2“ mit der Überschrift „Für den Prüfer: per NU1510 entfernte Einträge“.
  Fehler darin siehe unten.
- [x] Der Bearbeiter-Eintrag „aktiv“ ist auf dem Projekt-Branch (`4e9c849`) und in den Schritt-Branch gemergt
  (`6e8b676`).

**Verifikation**

- [x] Gate 1 (`dotnet format … --verify-no-changes --no-restore --severity error`): Exit 0, im Review ausgeführt.
- [x] Gate 2: 6× „has no vulnerable packages“, kein `Severity`-Treffer, im Review ausgeführt. Zur Zusatzbedingung
  „kein Paket auf 11.0.0“ siehe unten.
- [x] Release-Build (`--no-incremental`): Exit 0. Debug-Build ohne `TreatWarningsAsErrors`: Exit 0.
- [x] Gate 4a, TRX `net11-regular`: 2578/2578 bestanden, frisches `--results-directory` (Hinweis 2).
- [x] Gate 4b: ReportGenerator `5.6.3` mit `-reports:` auf `net11-regular`. Der Trace enthält alle drei Belegzeilen:
  `tools\net11.0\any\ReportGenerator.dll`, „Chose FX version … 11.0.1“ und `hostpolicy.dll` aus `11.0.1`. Abdeckung
  94,3 %.
- [x] OsInterface-Lane, TRX `net11-osinterface`: 430 bestanden, 1 Ausfall, 2 übersprungen. Der Ausfall ist
  `BackupUploadE2ETests.BackupUpload_NavigatingAwayDuringUpload_AbortsWithoutRedirectBack`, einzeln 3/3 grün.
  `Retry-FlakyTests.ps1` und `Analyze-FlakyTestResults.ps1` sind ausgeführt.
- [x] Volle Debug-Suite, TRX `net11-full-debug`: 3007 bestanden, 2 Ausfälle, 2 übersprungen. Beide Ausfälle sind
  einzeln je 3/3 grün.
- [x] Die drei instabilen Tests sind je 5× einzeln gelaufen, alle 15 Logs „Bestanden“.
- [x] `MarkdownLinkCheck.Tests` 6/6, Linkprüfer Exit 0, Secret-Scanner Exit 0, alle im Review wiederholt.
- [x] Publish `win-x64` und `linux-x64`:
  - `runtimeconfig.json` nennt `"tfm": "net11.0"` und `includedFrameworks` `Microsoft.NETCore.App`/`Microsoft.AspNetCore.App`
    je `11.0.1`.
  - `deps.json` nennt `runtimepack.*.Runtime.<rid>/11.0.1`, `msTools.Updater/1.0.0-rc.1` und `msTools.Backup/1.1.0-RC.4`.
  - Native Assets sind je RID vorhanden, es gibt keine `*HotReload*`-Datei.
- [x] Die Lane der msTools-Belegklassen ist aus den TRX ermittelt, alle bestanden:
  - Regulär (Release):
    - `MsToolsUpdaterIntegrationTests` 1
    - `AutoUpdateProtectedFilesTests` 4
    - `UpdateSettingsServiceTests` 13
    - `UpdateSettingsServiceTests_Iis` 4
    - `VideoWebPlayerBackupFacadeTests` 6
    - `RestoreBackupJobServiceTests` 1
    - `VideoWebPlayerBackupDataTests*` 54
  - OsInterface: `UpdatesPageE2ETests` 7/7, `BackupUploadE2ETests` 10/11 (der Ausfall oben).
  - Debug-Volllauf: alle genannten grün, `BackupUploadE2ETests` 11/11.

  In der Paketmatrix fehlt das, siehe unten.

## Offene Aufgaben

- [ ] **Ablauf B / Gate 3 / Szenario 10 (Aufgaben 28, 29): teilweise umgesetzt. Die statische Analyse scheitert.**
  - Gate 3 wörtlich wie in `pr-staging-ci.yml` Zeile 111–112 (`dotnet build VideoPlayer.sln -c Debug --no-restore
    -p:TreatWarningsAsErrors=true "-p:WarningsNotAsErrors=NU1903%3B…%3BBL0008"`, zusätzlich `--no-incremental`)
    endet mit **Exit 1 und 46 Fehlern**. Diese Codes sind durch `net11.0` bzw. die Analyzer von ASP.NET Core 11 neu:
    - **CS0618** (2×): `EditContext.Validate()` ist veraltet, Ersatz-API laut Meldung `ValidateAsync`. Fundstellen
      `VideoWebPlayer/Components/Pages/Movies/MovieCollectionDetails.razor:463` und
      `VideoWebPlayer/Components/Pages/TV/TVShowDetails.razor:553`.
    - **BL0012** (3×): unnötiges `StateHasChanged`. Fundstellen `Security.razor:108`,
      `MovieCollectionDetails.razor:355` und `TVShowDetails.razor:721`.
    - **BL0013** (24×): `GetAuthenticationStateAsync` ohne Abo auf `AuthenticationStateChanged`. Betroffen sind 23
      Razor-Komponenten (u. a. `NavMenu.razor`, `TVSenderAdmin.razor`, `MediaSourceAdminDetails.razor`, `Home.razor`)
      und `ViewModels/MediaSourceDetailsViewModel.cs:46`.
    - **BL0016** (17×): JS-Interop-Aufruf ohne `try/catch`. Betroffen sind `Actors.razor`, `Security.razor`,
      `LiveTv.razor`, `MediaSourceDetails.razor`, `ContinueWatchingList.razor`, `RecentEntriesList.razor`,
      `MediaBox.razor` und `VideoPlayer.razor`.
  - Der Ausgangswert laut Bestandsaufnahme (`inventory/test-results/build-release.log`) war **139** Warnungen, nur
    `BL0008`, `CS0414`, `CS0436` und `CS86xx`. Jetzt sind es **185**, darunter die 46 neuen.
  - Folgende Aussagen der Paketmatrix sind deshalb falsch:
    - Abschnitt 3 „Ersatz-API-Liste: Keine … 185 Warnungen vorher wie nachher, ausschließlich … BL00xx“
    - Abschnitt 8 „Gate 3 … Exit 0, 0 Warnungen“
  - Der zugehörige Rohbeleg `D:/scratch398/gate3.log` (0,28 s, „0 Warnung(en)“) ist ein inkrementeller Leerlauf.
    Außerdem lief er laut Paketmatrix in Release statt in Debug wie in der CI.
  - Nach Plan B.2 und Scope-Ausschluss 7 sind die Stellen über die Ersatz-API bzw. eine Code-Anpassung zu beheben.
    Unterdrückung und eine Erweiterung von `WarningsNotAsErrors` sind ausgeschlossen. Jede Stelle gehört in die
    Paketmatrix (3): Code, Fundstelle, Ersatz, Quelle.
  - Ohne Behebung scheitert der Job „Static analysis“ im Projekt-PR.
- [ ] **Szenario 7 / Aufgabe 66 „kein Microsoft-Paket auf `11.0.0`“: nicht erfüllt und nicht bewertet.**
  - `VideoWebPlayer.Tests` löst über `bunit 2.15.2` (`>= 11.0.0`, belegt per `dotnet nuget why`) 11 Pakete auf
    `11.0.0` auf: `Microsoft.AspNetCore.Components`, `.Analyzers`, `.Authorization`, `.Forms`, `.Web`,
    `.WebAssembly`, `.WebAssembly.Authentication`, `Microsoft.AspNetCore.Authorization`,
    `Microsoft.AspNetCore.Metadata`, `Microsoft.JSInterop` und `Microsoft.JSInterop.WebAssembly`.
  - Das Testprojekt hat nur `Microsoft.NETCore.App` als Framework-Referenz. Diese Pakete werden deshalb nicht gekürzt.
  - Gate 2 meldet derzeit nichts. Trotzdem fehlt beides: eine Anhebung bzw. Festlegung auf `11.0.1` oder eine
    begründete Bewertung in Paketmatrix (7).
- [ ] **XML-Kommentare der zwei Festlegungen (Aufgaben 21, 22): teilweise umgesetzt, Inhalt sachlich falsch.**
  - `VideoWebPlayer.csproj` Zeile 55 sagt „Microsoft.IdentityModel.Tokens 8.23.0 zieht 11.0.1“. Die nuspec von
    `Microsoft.IdentityModel.Tokens 8.23.0` verlangt aber `Microsoft.Bcl.Cryptography` `>= 10.0.2` (Gruppe `net10.0`,
    gilt auch für `net11.0`). Die `11.0.1` entsteht nur durch die Festlegung selbst.
  - Zusammen mit „Entfernen …, sobald die Elternabhängigkeit eine gepatchte Version zieht“ legt der Kommentar nahe,
    die Festlegung sei schon entbehrlich. Das ist falsch.
  - `VideoWebPlayer.Tests.csproj` Zeile 13 sagt „bunit 2.15.2 -> Microsoft.AspNetCore.Components.* 11.0.1“.
    Aufgelöst wird `11.0.0`.
- [ ] **Designentscheidung `System.IdentityModel.Tokens.Jwt` (Aufgabe 23): Folgebedingung nicht erfüllt.**
  - Der Plan verlangt: „Danach muss `dotnet list package --include-transitive` für alle `Microsoft.IdentityModel.*`-
    und `System.IdentityModel.*`-Pakete dieselbe Version zeigen.“
  - Tatsächlich stehen `Microsoft.IdentityModel.Protocols` und `.Protocols.OpenIdConnect` auf `8.19.2`, die übrigen
    auf `8.23.0` (in `VideoWebPlayer` und `VideoWebPlayer.Tests`).
  - Die Paketmatrix (Abschnitt 10) begründet das als vorbestehend. Das stimmt: JwtBearer `10.0.16` verlangte ebenfalls
    `8.19.2`. Eine Planänderung oder Anwenderentscheidung für diese Abweichung gibt es aber nicht.
  - Zwei Wege: angleichen (z. B. direkter Verweis `Microsoft.IdentityModel.Protocols.OpenIdConnect` `8.23.0`) oder die
    Abweichung vom Anwender bestätigen lassen.
- [ ] **Paketmatrix (1) (Aufgaben 53, 54): teilweise umgesetzt.**
  - Die Tabelle führt nur die Microsoft-Einträge und `System.IdentityModel.Tokens.Jwt`. Letzteres ist fälschlich als
    „(transitiv, gepinnt)“ geführt, obwohl es eine direkte Referenz ist.
  - Umsetzungsreihenfolge 12 und Abnahmekriterium 4 verlangen eine Zeile für **jede** direkte `PackageReference` aller
    sechs Projekte. Es fehlen:
    - `msTools.Updater` ×2 und `msTools.Backup` als Tabellenzeilen (nur Fließtext in Abschnitt 2)
    - `bunit`, `Microsoft.Playwright`, `Moq`, `coverlet.collector`
    - `xunit.v3` ×2, `xunit.runner.visualstudio` ×2, `Microsoft.NET.Test.Sdk` ×2
    - `SQLitePCLRaw.lib.e_sqlite3` ×2, `SkiaSharp`, `SkiaSharp.NativeAssets.Linux.NoDependencies`
    - `SSH.NET`, `SharpCompress`, `QRCoder`, `Makaretu.Dns.Multicast.New`, `Nito.AsyncEx`
    - Serilog ×4 (nur Fließtext in Abschnitt 5)
    - das CI-Werkzeug ReportGenerator (TFM-Assets, Lizenz Apache-2.0)
  - Es fehlen auch die Spalten „verwendetes Asset für `net11.0`“, „Entscheidung“, „Begründung“ und „neue Hauptversion
    (ja/nein)“.
  - Für jede neue Hauptversion fehlen die Belege „Release-Build fehlerfrei“ und „CI-Skripte geprüft“ (Microsoft 11.x,
    `msTools.Updater` 1.x).
- [ ] **Paketmatrix (8), Laufnachweise (Aufgaben 56, 70): teilweise umgesetzt.**
  - Es fehlen:
    - E.1 Restore
    - E.2 Gate 1 Formatprüfung (im Review: Exit 0)
    - E.5 Testbuild
    - E.8 Playwright-Installation mit dem wörtlichen Workflow-Befehl (`D:/scratch398/playwright-install.log` ist
      leer, 0 Byte)
    - die Ausgabe von `dotnet ef migrations list` aus Ablauf D.3 (im Review: 0× „Pending“)
  - Für die meisten Läufe fehlen Exit-Code und Dauer.
  - Der Gate-3-Beleg ist ungültig, siehe erster Punkt.
  - Paketmatrix (4) nennt keinen Exit-Code (im Review: 0).
- [ ] **Paketmatrix (9), msTools-Belegklassen (Aufgabe 57): teilweise umgesetzt.**
  - Die im Plan namentlich genannten Klassen stehen nicht mit Lane und Ergebnis aus der TRX in der Paketmatrix.
    Abschnitt 9 nennt nur App-Start sowie `BackupUploadE2ETests` und `VideoWebPlayerAutomaticBackupRunnerTests`.
  - Abschnitt 9a listet die neun Zusatzklassen ohne Lane und Ergebnis.
  - Die Daten liegen in den TRX vor (siehe „Umgesetzte Planelemente“) und müssen nur übernommen werden.
- [ ] **`handover.md` Abschnitt „Schritt 2“ (Aufgabe 81): teilweise umgesetzt.**
  - Die NU1510-Tabelle nennt als Quelle „`Microsoft.AspNetCore.App` 11.0.1“. `VideoWebPlayer.Client` und
    `VideoWebPlayer.Tests` haben aber nur `Microsoft.NETCore.App` als Framework-Referenz. Die Pakete werden von
    `Microsoft.NETCore.App` 11.0.1 gekürzt und gestellt.
  - Unter „Erledigt“ steht noch „`msTools.Backup` → `2.0.0-RC.1`“. Das widerspricht dem aktuellen Stand; der
    Folgepunkt korrigiert es nur indirekt.
- [ ] **Release Notes EN/DE (Aufgaben 50, 51): teilweise umgesetzt.**
  - Laut Plan-Tabelle „Geänderte Nicht-Klassen-Dateien“ fehlen die ausdrückliche Angabe der ausgelieferten Laufzeit
    (.NET 11, `11.0.1` in den self-contained Paketen) und der Wegfall der .NET-10-Laufzeit **bei Entwicklern**.
    Genannt ist nur die CI.
  - Nach der Behebung von Gate 3 kommen die Ersatz-APIs bzw. Code-Anpassungen dazu.

## Hinweise

- **Reihenfolge:** Zuerst Gate 3 beheben. Die Ersatz-APIs ändern Produktivcode. Danach volle Verifikation erneut
  ausführen (Release und Debug, Gate 3 mit `--no-incremental`, beide Lanes, Debug-Volllauf), dann Paketmatrix (3)
  und (8) und die Release Notes nachziehen.
  - Bei BL0013 und BL0016 kann eine Behebung das Verhalten berühren, etwa durch ein Abo auf Änderungen des
    Anmeldestatus oder durch Fehlerbehandlung bei JS-Interop.
  - Die Anforderung schließt fachliche Verhaltensänderungen aus, Unterdrückung und eine Erweiterung der
    Ausnahmeliste aber auch. Ist eine Stelle ohne Verhaltensänderung nicht behebbar, braucht es eine
    Anwenderentscheidung.
- **Aussagen zu Gate 3 und Warnungen:** Die Aussagen „185 Warnungen vorher wie nachher“ und „Gate 3 Exit 0, 0
  Warnungen“ in Paketmatrix und Handover sind nach der Behebung zu ersetzen, nicht nur zu ergänzen. Der Prüfer sollte
  Gate 3 immer mit `--no-incremental` (oder nach `dotnet clean`) nachstellen. Dasselbe Leerlauf-Artefakt ist schon in
  Schritt 1 aufgefallen (`handover.md`, Schritt 1, Tests).
- **Startlog mit `neu.db`:** Beim Start mit frischer `neu.db` loggt EF zwei `DbUpdateException` (`UNIQUE constraint
  failed: index 'UX_Setups_SingleRow'`), ausgelöst durch parallele Anlage der Setup-Zeile. Das ist vorbestehend: Es
  steht genauso im `net10.0`-Lauf `D:/scratch398/alt-db-create-run.log` und ist keine Regression. Die Formulierung
  „startet fehlerfrei“ in der Paketmatrix ist deshalb ungenau. Die `SocketException` auf UDP 5001 kommt von der
  Umgebung (Port belegt).
- **Hinweis 6 aus `plan-check.md` (Umgebungsvariablen-Opt-in):** Nur in der Paketmatrix behauptet. Im Scratch-Ordner
  des Implementierers liegt kein Rohlog eines `dotnet watch`-Laufs. Der Prüfer kann das bei der Abnahme gezielt
  nachstellen.
- **Die sieben nicht blockierenden Hinweise aus `plan-check.md`:**
  - 1 (Roll-Forward-Wortlaut): aufgegriffen.
  - 2 (frische Ergebnisordner): aufgegriffen, `net11-regular`, `net11-osinterface` und `net11-full-debug`;
    ReportGenerator liest nur `net11-regular`.
  - 3 (`coverage-report/` in `.gitignore`): aufgegriffen.
  - 4: gegenstandslos, weil es keine Modelländerung gibt.
  - 5: nur teilweise, siehe Offene Aufgabe zu (9).
  - 6: siehe oben.
  - 7 (`System.*`-Reste): aufgegriffen.
- **Bearbeiterstatus „pausiert“:** Er wurde einmal auf dem Schritt-Branch committet (`31c11e0`) statt auf dem
  Projekt-Branch, entgegen der Designentscheidung „Bearbeiter-Tabelle auf dem Projekt-Branch“. Das ist im Handover
  offen genannt, Auswirkung keine.
- **Commit-Nachricht `a40ae77`:** Sie spricht von „zwei verbleibenden 10.0.16-Festlegungen“. Gemeint und umgesetzt
  ist `11.0.1`. Nur kosmetisch.
- **OsInterface-Lane:** In der CI ist sie `continue-on-error`, der Einzelausfall von `BackupUploadE2ETests` blockiert
  dort also nicht. Er ist als neuer Beobachtungskandidat ehrlich berichtet.
- **Commit außerhalb des Auftrags:** `b34a2ef` (XML-Dokumentationspflicht in `MarkdownLinkCheck.csproj` und
  `SecretScan.csproj` sowie Dokumentation in `tools/MarkdownLinkCheck/Program.cs`) steht korrekt in einem eigenen
  Commit und ist im Handover genannt.
- **Zustand nach dem Review:** Die Prüfläufe haben nur Build-Ausgaben und Dateien im Scratch-Verzeichnis erzeugt.
  Außer `review.md` und der Tasks-Datei ist keine Repository-Datei geändert.
