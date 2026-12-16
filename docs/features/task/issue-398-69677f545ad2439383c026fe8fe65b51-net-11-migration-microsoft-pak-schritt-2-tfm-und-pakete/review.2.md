# Plan-Review

## Ergebnis

**Status:** Offene Aufgaben vorhanden

Iteration 2. Geprüft wurde Commit `5e45a2b` gegen `plan.md` (inklusive Planänderung `1862e2a` zu `msTools.Backup`).
Die erste Runde ist als `review.1.md` archiviert. Neu seit `review.1.md` (Stand `ed599a0`) sind die Commits
`b3f4503`, `49f208f`, `574c582` und `5e45a2b`.

Den Selbstbericht habe ich nicht übernommen, sondern alles in einem frischen, abgetrennten Worktree von `5e45a2b`
nachgestellt. Der Worktree lag im Sitzungs-Scratchpad und hatte vor dem ersten Lauf kein `bin/` und kein `obj/`.
Umgebung: SDK `11.0.101`, `DOTNET_CLI_UI_LANGUAGE=en`, keine `DOTNET_ROLL_FORWARD*`-Variable gesetzt.

| Lauf | Befehl (gekürzt) | Ergebnis |
|---|---|---|
| Restore | `dotnet restore VideoPlayer.sln` | Exit 0, keine NU-Warnung |
| Gate 3 | wörtlich wie `pr-staging-ci.yml:111–112` | **Exit 0, 0 Fehler, 139 Warnungen** (nur `CS8602` 54, `CS8604` 24, `CS0436` 19, `CS8618` 16, `BL0008` 12, `CS8601` 9, `CS8603` 2, `CS8620` 2, `CS0414` 1) |
| Gegenprobe Gate 3 | Code-Änderungen aus `b3f4503` (`Components/`, `ViewModels/`) zurückgenommen, derselbe Befehl | **Exit 1, 46 Fehler** (`BL0013` 24, `BL0016` 17, `BL0012` 3, `CS0618` 2). Danach Worktree wieder auf `5e45a2b` gesetzt. |
| Gate 1 | `dotnet format … --verify-no-changes --no-restore --severity error` | Exit 0 |
| Gate 2 | `dotnet list … package --vulnerable --include-transitive` | Exit 0, 6× „has no vulnerable packages“, kein `Severity` |
| Graph | `dotnet list … package --include-transitive` | kein Paket auf `11.0.0`, kein `Microsoft.*` 10.0.x, alle `Microsoft.IdentityModel.*` und `System.IdentityModel.Tokens.Jwt` auf `8.23.0`; einziger 10.x-Rest `System.Composition*` 10.0.1 (Design-Time, wie zuvor begründet) |
| Release-Build | `dotnet build VideoPlayer.sln -c Release --no-restore` | Exit 0, 139 Warnungen, dieselben Codes wie oben |
| E.5 | `dotnet build VideoWebPlayer.Tests/… --no-restore -c Release -p:NoWarn=NU1903` | Exit 0 |
| E.8 | wörtlich aus beiden Workflows (`pwsh VideoWebPlayer.Tests/bin/Release/net11.0/playwright.ps1 install --with-deps chromium`) | Exit 0. Das Skript stammt aus dem Release-Build dieses frischen Worktrees. |
| Debug-Volllauf | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` | 3011 gesamt, **3008 bestanden, 1 fehlgeschlagen, 2 übersprungen**, 6 min 50 s |
| Einzelwiederholung | `Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage` 5× einzeln | 5/5 bestanden |
| Einzelwiederholung | `LiveTv_ClipRun_RendersAggregatedBlockRow_WithInlineDetail` 3× einzeln | 3/3 bestanden (Zusatzprobe, weil `LiveTv.razor` geändert wurde) |
| `MarkdownLinkCheck.Tests` | `dotnet test tools/MarkdownLinkCheck.Tests/…` | 6/6 |
| Linkprüfer | `dotnet run … MarkdownLinkCheck … -- --root . --solution VideoPlayer.sln` (sauberer Checkout) | Exit 0, „255 files, 310 local links“ |
| Secret-Scanner | `dotnet run … SecretScan … -- --root . --solution VideoPlayer.sln` | Exit 0, „Secret scan passed.“ |
| Publish | `dotnet publish … -r win-x64` bzw. `-r linux-x64 --self-contained true …` | siehe nächste Tabelle |

Ergebnis der beiden Publish-Läufe:

| Prüfpunkt | win-x64 | linux-x64 |
|---|---|---|
| Exit-Code | 0 | 0 |
| `runtimeconfig.json` | `"tfm": "net11.0"`, `Microsoft.NETCore.App`/`Microsoft.AspNetCore.App` je `11.0.1` | wie win-x64 |
| `deps.json`, Laufzeitpakete | `runtimepack.*.Runtime.win-x64/11.0.1` | `runtimepack.*.Runtime.linux-x64/11.0.1` |
| `deps.json`, IdentityModel | `Microsoft.IdentityModel.Protocols(.OpenIdConnect)/8.23.0` | wie win-x64 |
| `deps.json`, Kryptografie | `Microsoft.Bcl.Cryptography/11.0.1` | wie win-x64 |
| `deps.json`, msTools | `msTools.Updater/1.0.0-rc.1`, `msTools.Backup/1.1.0-RC.4` | wie win-x64 |
| Native Assets | `libSkiaSharp.dll`, `e_sqlite3.dll` | `libSkiaSharp.so`, `libe_sqlite3.so` |
| Hot-Reload-Datei | keine | keine |

**Kurzfassung:**

- **Code und Konfiguration:** Alles ist jetzt planmäßig umgesetzt.
  - Gate 3 ist im echten Frischbau grün. Die Gegenprobe beweist, dass dieser Lauf kein Leerlauf war.
  - Kein Paket steht mehr auf `11.0.0`.
  - Die IdentityModel-Familie ist einheitlich.
  - Die Analyzer-Korrekturen sind nach Einzelprüfung aller 29 geänderten Dateien verhaltensneutral (siehe Hinweise).
- **Offen sind nur noch Dokumentationspunkte:**
  - Paketmatrix: Abschnitt (8) ist in Iteration 2 schlechter geworden, (1) und (3) sind weiter lückenhaft.
  - Release Notes: Iteration 2 hat neue sachliche Fehler eingeführt.
  - Handover: Er ist inkonsistent zum neuen Stand.

## Umgesetzte Planelemente

**Zielframework und Pakete**

- [x] `TargetFramework` `net11.0` in allen sechs `.csproj`, unverändert seit Iteration 1.
- [x] 13 Microsoft-Einträge einheitlich auf `11.0.1`. Drei Einträge sind per NU1510 entfernt (unverändert, in
  Iteration 1 nachgeprüft).
- [x] Festlegung `Microsoft.Bcl.Cryptography` `11.0.1`. Der XML-Kommentar ist jetzt sachlich richtig:
  - Die Tokens-nuspec verlangt nur `>= 10.0.2`.
  - GHSA-jhxf-6qff-p2jg betrifft `10.0.0`–`10.0.15` und `11.0.0`.
  - Die Festlegung bleibt also nötig. Gate 2 ist ohne Befund.
  - (`review.1.md`, Punkt „XML-Kommentare“, erledigt.)
- [x] Festlegung `Microsoft.Extensions.Validation` `11.0.1`. Der Kommentar nennt jetzt die tatsächliche Kette
  (`bunit 2.15.2` → `Components.Forms 11.0.0`) und den Zweck „Versionskonsistenz“. GHSA-rqwp-67g9-2w53 ist
  richtig auf `10.0.0`–`10.0.15` eingegrenzt.
- [x] Szenario 7 / Aufgabe 66 „kein Microsoft-Paket auf `11.0.0`“:
  - Die elf über `bunit` auf `11.0.0` aufgelösten `Microsoft.AspNetCore.Components*`/`Microsoft.AspNetCore.Authorization`/
    `.Metadata`/`Microsoft.JSInterop*`-Pakete sind in `VideoWebPlayer.Tests.csproj` direkt auf `11.0.1` festgelegt.
  - Im Graphen steht kein Paket mehr auf `11.0.0`.
  - Der Restore meldet keine NU-Warnung, auch kein NU1510.
  - (`review.1.md`-Punkt erledigt.)
- [x] Designentscheidung `System.IdentityModel.Tokens.Jwt`:
  - Neue direkte `PackageReference` `Microsoft.IdentityModel.Protocols.OpenIdConnect` `8.23.0` in `VideoWebPlayer.csproj`.
  - Im Graphen stehen alle `Microsoft.IdentityModel.*` und `System.IdentityModel.Tokens.Jwt` auf `8.23.0`, auch im
    Publish-Output.
  - (`review.1.md`-Punkt erledigt.)
- [x] Die NU1510-Kommentare in `VideoWebPlayer.Client.csproj` und `VideoWebPlayer.Tests.csproj` verweisen nicht mehr auf
  `handover.md` (Befund aus `review-code.1.md`).
- [x] `msTools.Updater` `1.0.0-rc.1` und `msTools.Backup` `1.1.0-RC.4` sind unverändert, Serilog und die übrigen
  Abhängigkeiten ebenfalls.
- [x] Keine Unterdrückung: Im Diff `ed599a0..5e45a2b` gibt es kein `#pragma`, kein `NoWarn`, kein `SuppressMessage` und
  keine `dotnet_diagnostic`-Zeile. Die `WarningsNotAsErrors`-Liste und `.github/` sind unverändert.

**Statische Analyse und Ersatz-APIs (Ablauf B, Szenario 10)**

- [x] **Gate 3 grün im echten Frischbau.** Gegenprobe: Ohne `b3f4503` scheitert Gate 3 mit 46 Fehlern. Der Selbstbericht
  „Exit 0, 0 Fehler, 139 Warnungen“ ist damit **bestätigt** (`review.1.md`-Punkt erledigt).
- [x] **CS0618** (2×): `editContext.Validate()` ist durch `await editContext.ValidateAsync()` ersetzt, laut
  Veraltungsmeldung die vorgesehene Ersatz-API. Fundorte: `MovieCollectionDetails.razor`, `TVShowDetails.razor`.
- [x] **BL0012** (3×): `StateHasChanged()` ist in `Security.Reload`, `MovieCollectionDetails.HidePlayer` und
  `TVShowDetails.HidePlayer` entfernt.
- [x] **BL0013** (24×): Das Abo von `AuthenticationStateChanged` mit Abmeldung ist in 23 Komponenten umgesetzt, dazu ein
  Abo in `MediaSourceDetailsViewModel`.
- [x] **BL0016** (17×): Die Aufrufe sind in `try/catch (JSDisconnectedException)` gefasst.
- [x] Release-Build: 139 Warnungen, dieselben Codes wie im Ausgangswert (`inventory/pakete.md:138`). Neue Codes
  außerhalb der Ausnahmeliste gibt es nicht.
- [x] Fachliches Verhalten unverändert: Ich habe die Einzelstellen geprüft (siehe Hinweise). Der Debug-Volllauf ist grün
  bis auf einen bekannten Flaky-Test, der einzeln 5/5 bestand.

**CI, Datenbank, Start, Hot Reload**

- [x] CI-Dateien sind seit Iteration 1 unverändert (Diff `.github` leer) und weiter korrekt.
- [x] Modellvergleich, Migrationen, Start mit `alt.db`/`neu.db` und Hot-Reload-Bewertung: Iteration 2 ändert kein
  Modell und keine Startlogik. Es gelten die Ergebnisse aus Iteration 1.

**Dokumentation (Fortschritt gegenüber `review.1.md`)**

- [x] Die 16 toten Links in `inventory/models.md`, `inventory/pakete.md` und `inventory/tests.md` sind in Pfadangaben
  ohne Link umgewandelt. Der Linkprüfer im sauberen Checkout meldet Exit 0, 255 Dateien und 310 Links. Die vom
  Implementierer genannten 266 Dateien kommen von lokalen, nicht versionierten Dateien in dessen Arbeitsverzeichnis.
- [x] `handover.md`:
  - Die NU1510-Tabelle nennt jetzt `Microsoft.NETCore.App 11.0.1`.
  - Der `msTools.Backup`-Eintrag unter „Erledigt“ ist richtiggestellt.
  - Commit `23806fb` steht unter „Außerhalb des Auftrags“.
  - (Befunde aus `review.1.md`/`review-code.1.md` erledigt.)
- [x] Release Notes EN/DE ergänzen jetzt drei Punkte:
  - ausgelieferte Laufzeit `11.0.1` (win-x64/linux-x64)
  - Wegfall der .NET-10-Laufzeit für Entwickler
  - die Gate-3-Ersatz-APIs
  - Neue Fehler siehe „Offene Aufgaben“.
- [x] Paketmatrix:
  - (1c) führt jetzt alle übrigen direkten Abhängigkeiten. Ausnahme: `msTools.Updater`, siehe unten.
  - `System.IdentityModel.Tokens.Jwt` ist als direkte Referenz korrigiert.
  - (3) enthält die 46 Fundstellen mit Ersatz-API.
  - (4) nennt den Exit-Code.
  - (7) bewertet die 11.0.0-Reste und die Festlegungen.
  - (9) nennt alle Belegklassen mit Lane und Ergebnis.
  - (10) ist inhaltlich korrigiert.
- [x] Paketmatrix (9), Belegklassen: Im TRX des Review-Volllaufs haben alle bestanden:
  - `MsToolsUpdaterIntegrationTests` 1
  - `AutoUpdateProtectedFilesTests` 4
  - `UpdateSettingsServiceTests` 13, `UpdateSettingsServiceTests_Iis` 4
  - `UpdatesPageE2ETests` 7
  - `VideoWebPlayerBackupFacadeTests` 6
  - `RestoreBackupJobServiceTests` 1
  - `BackupUploadE2ETests` 11
  - `VideoWebPlayerBackupDataTests*` 54

  Die Constraint- und Backup-Regressionstests sind ebenfalls grün:
  - `ProgramRuleCursorUniquenessTests` 3
  - `SetupsSingleRowMigrationTests` 2
  - `PlaylistServiceTests_DeleteWithConflictResolution` 2
  - `VideoWebPlayerBackupDataTests_DevicePairing`, `_TvSenderOnAir`, `_ProgramSlotIsClipFill`

## Offene Aufgaben

- [ ] **1. Paketmatrix (8), Laufnachweise (Aufgaben 56, 70): teilweise umgesetzt, in Iteration 2 verschlechtert.**
  - Die Neufassung von Abschnitt 8 hat die Nachweise zu folgenden Läufen **entfernt**, statt sie zu aktualisieren:
    - E.6 Gate 4a (reguläre Lane Release mit Abdeckung, 2578/2578)
    - E.7 Gate 4b mit den drei `COREHOST_TRACE`-Belegzeilen und dem Inhalt der `ReportGenerator.runtimeconfig.json`
    - E.9 OsInterface-Lane samt `Retry-FlakyTests.ps1`/`Analyze-FlakyTestResults.ps1`
    - E.10 Publish je RID (`includedFrameworks`, `runtimepack.*`, native Assets, msTools-DLLs, keine Hot-Reload-Datei)
    - die je 5 Einzelläufe der drei instabilen Tests (Testkonzept „Instabil 1–3“)
    - den Secret-Scanner-Lauf selbst. Belegt ist nur noch `dotnet build tools/SecretScan/…`.

    Abschnitt 8 verweist auf „die zuletzt im Rahmen von Iteration 1 dokumentierten Werte“, die im Dokument aber nicht
    mehr stehen. Laut Designentscheidung „Ort der dauerhaften Nachweise“ ist die Paketmatrix der einzige dauerhafte
    Beleg. Der Verweis von `handover.md` auf „Paketmatrix Abschnitt 8 für alle Zahlen“ läuft damit ins Leere.
  - Die Begründung für das Nicht-Wiederholen stimmt nicht: „keine Änderung an … den für Publish relevanten
    Einstellungen“.
    - `49f208f` fügt `VideoWebPlayer.csproj` eine neue direkte `PackageReference` hinzu
      (`Microsoft.IdentityModel.Protocols.OpenIdConnect 8.23.0`). Im Review-Publish stehen deshalb jetzt
      `Microsoft.IdentityModel.Protocols(.OpenIdConnect)/8.23.0` statt `8.19.2` in `deps.json`.
    - `b3f4503` ändert 29 Produktivdateien.
    - Plan, Umsetzungsreihenfolge 13, verlangt die Verifikation E.1–E.10 auf dem fertigen Stand.
  - Abweichungen vom Plan in Abschnitt 8:
    - E.5 (Testbuild Release mit `-p:NoWarn=NU1903`) fehlt.
    - E.8 ist mit `pwsh VideoWebPlayer.Tests/bin/Debug/net11.0/playwright.ps1 install` belegt, also mit Debug-Pfad und
      ohne `--with-deps chromium`. Das ist nicht der wörtlich übernommene Workflow-Befehl (Plan E.8, Szenario 8). Im
      Review lief der wörtliche Befehl mit Exit 0.
    - Ablauf D (Start mit `alt.db`/`neu.db`) steht ohne Befehl und Exit-Code da.
    - `dotnet ef migrations list` läuft ohne `--connection` gegen `alt.db`/`neu.db` (Plan D.3).
    - Die drei Ausfälle des Debug-Volllaufs wurden nur **einmal gemeinsam** mit einem Sammelfilter wiederholt. Das
      Testkonzept verlangt „Betroffenen Test einzeln mit eigenem Filter mindestens 3× wiederholen“, für
      `Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage` (Instabil 1) 5 getrennte Läufe.
    - Die Aussage „`tools/MarkdownLinkCheck.Tests` (6/6 bestanden, aus dem regulären Lauf oben enthalten)“ ist falsch:
      `dotnet test VideoWebPlayer.Tests/…` führt dieses Projekt nicht aus.
    - „Alle drei stehen bereits in `inventory/tests.md` ‚Bekannt instabile Tests‘“ stimmt nur für
      `Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage`.
  - Zu tun:
    - E.5–E.10 auf dem aktuellen Stand erneut ausführen, ebenso die 5er-Einzelläufe und die Einzelwiederholungen der
      Volllauf-Ausfälle (je ≥ 3× mit eigenem Filter).
    - Abschnitt 8 mit Befehl, Exit-Code und Zahlen vollständig neu befüllen.
    - E.8 wörtlich belegen.
- [ ] **2. Paketmatrix (1) (Aufgaben 53, 54): weiterhin teilweise umgesetzt.**
  - `msTools.Updater` fehlt als Tabellenzeile, obwohl es zwei direkte `PackageReference` sind (`VideoWebPlayer`,
    `VideoWebPlayer.Tests`). Es ist die einzige neue Nicht-Microsoft-Hauptversion des Schritts: `0.11.0-rc.6` →
    `1.0.0-rc.1`, MIT, nur `lib/net11.0`. Abschnitt 2 erwähnt es nur im Fließtext, `review.1.md` hatte das ausdrücklich
    benannt. `msTools.Backup` wurde dagegen ergänzt.
  - In 1a und 1b fehlen die vom Plan verlangten Spalten:
    - „verwendetes Asset für `net11.0`“
    - „Entscheidung“ und „Begründung“
    - „neue Hauptversion (ja/nein)“. Die Microsoft-Linie 10 → 11 ist eine neue Hauptversion.
  - Für jede neue Hauptversion (Microsoft 11.x, `msTools.Updater` 1.x) fehlen weiterhin die Belege „Release-Build
    fehlerfrei“ und „CI-Skripte geprüft“ (Umsetzungsreihenfolge 12, `AGENTS.md` §7).
  - `Microsoft.Extensions.Validation` steht in 1a („13 direkte Microsoft-Pakete“). Es ist aber eine der zwei
    Festlegungen und gehört nach 1b.
  - Kleinere Sachfehler:
    - `Microsoft.IdentityModel.Protocols.OpenIdConnect 8.23.0` hat laut NuGet-Cache `lib/` net10.0, net462, net472,
      net6.0, net8.0, net9.0 und netstandard2.0. Die Tabelle nennt nur net9.0, net10.0, net462 und netstandard2.0.
    - In der ReportGenerator-Zeile fehlt `tools/net10.0`.
    - Dieselbe Zeile nennt `5.5.11` → `5.6.3` eine „Patch-Anhebung“. Das ist eine Minor-Anhebung.
- [ ] **3. Paketmatrix (3), Ersatz-API-Liste (Aufgabe 55): teilweise umgesetzt.**
  - Plan B.3 verlangt je Warnung: Code, Fundstelle, Ersatz-API und **Quelle (Link oder Leitfaden-Abschnitt)**. Die
    Quelle fehlt für alle vier Codes.
  - Für CS0618 reicht z. B. die Veraltungsmeldung („Use ValidateAsync instead“). Für BL0012, BL0013 und BL0016 die
    jeweilige Analyzer-Regel bzw. der Abschnitt im ASP.NET-Core-Leitfaden.
- [ ] **4. Release Notes EN/DE (Aufgaben 50, 51): neue sachliche Fehler aus Iteration 2.**
  - Satz „Two transitive packages in `VideoWebPlayer` are additionally pinned directly to `11.0.1` for the same reason:
    `Microsoft.Bcl.Cryptography` … and the newly added `Microsoft.IdentityModel.Protocols.OpenIdConnect`“, DE sinngemäß
    gleich.
    - `Microsoft.IdentityModel.Protocols.OpenIdConnect` ist auf `8.23.0` festgelegt, nicht auf `11.0.1`.
    - Der Grund ist Versionskonsistenz, nicht Sicherheit. Der Satz widerspricht sich selbst („not itself part of an
      advisory“).
  - Die Begründung der Verhaltensneutralität ist falsch: „no `CascadingAuthenticationState` is configured“ bzw. „es ist
    kein `CascadingAuthenticationState` eingerichtet“.
    - `VideoWebPlayer/Extensions/ServiceCollectionExtensions.cs:66` ruft `services.AddCascadingAuthenticationState()` auf.
    - Zeile 74 registriert `IdentityRevalidatingAuthenticationStateProvider`, einen
      `RevalidatingServerAuthenticationStateProvider`. Der prüft alle 30 Minuten im laufenden Circuit und löst bei
      ungültigem Security-Stamp `AuthenticationStateChanged` aus.
    - Die Schlussfolgerung „verhaltensneutral“ trägt trotzdem (siehe Hinweise), die Begründung muss aber ersetzt werden.
  - „across 26 files“ / „über 26 Dateien verteilt“: `b3f4503` ändert 29 Dateien (BL0013: 24, dazu fünf weitere
    BL0016-Dateien).
- [ ] **5. `handover.md` Abschnitt „Schritt 2“ (Aufgabe 81): inkonsistent zum Stand nach Iteration 2.**
  - „Entscheidungen“ (Zeilen 674–678) beschreibt den IdentityModel-Split `8.19.2`/`8.23.0` weiter als bestehend und
    „keine Folge dieses Schritts“. `49f208f` hat ihn behoben.
  - Die zwölf neuen Festlegungen aus `49f208f` fehlen unter „Erledigt“: die elf Components-/JSInterop-Pakete in
    `VideoWebPlayer.Tests` und `Protocols.OpenIdConnect 8.23.0` in `VideoWebPlayer`.
  - Commit `5e45a2b` fehlt unter „Außerhalb des Auftrags“. Er ändert `.githooks/csproj-xmldoc-check.py` und
    `tools/MarkdownLinkCheck/Program.cs` und ist laut eigener Commit-Nachricht „ausserhalb des eigentlichen
    Net-11-Migrationsauftrags“. `AGENTS.md` §7 und die Designentscheidung „Commit-Schnitt“ verlangen die Nennung im
    Handover.
  - Drei Stellen verweisen für die Zahlen auf Paketmatrix (8), die sie nicht mehr enthält (siehe Punkt 1): „Erledigt“
    (CI-äquivalenter Lauf, Zeilen 605–613), „Tests“ (Zeilen 710–730) und „Achtung“ („enthält alle Lauf-Nachweise“).
    „Tests“ nennt außerdem nur Zahlen aus Iteration 1. Der Debug-Volllauf aus Iteration 2 (3006 bestanden,
    3 Ausfälle) fehlt.
  - Die Neutralitätsbegründung unter „Entscheidungen“ (Zeilen 657–668) ist falsch, ebenso wie in den Release Notes
    (Punkt 4):
    - „es existiert keine … `AddCascadingAuthenticationState()`-Einrichtung“
    - „das Abonnement greift damit faktisch nie zur Laufzeit eines bestehenden Circuits“
    - Gegriffen wurde nur in `Program.cs`, `App.razor` und `Routes.razor`, die Registrierung steht aber in
      `ServiceCollectionExtensions.cs`.
  - „Stand vom“ (Zeile 545) ist nicht auf Iteration 2 nachgezogen.

## Hinweise

- **Prüfung der Verhaltensneutralität der Iteration-2-Codeänderungen (Vorgabe „Fachliches Verhalten ändert sich
  nicht“).** Ergebnis: verhaltensneutral. Alle 29 Dateien aus `b3f4503` sind einzeln gelesen.
  - **CS0618:** `ValidateAsync()` ist laut Veraltungsmeldung die vorgesehene Ersatz-API. `SaveEditAsync` war schon
    `async`. Die Abbruchbedingung bleibt gleich.
  - **BL0012:** Alle drei Methoden werden nur über Ereignisse aufgerufen. Blazor rendert danach ohnehin automatisch
    über `IHandleEvent` neu, der entfernte Aufruf war also wirkungslos.
    - `Security.Reload` hängt an `@onclick="Reload"` (`Security.razor:26`).
    - `HidePlayer` wird als `OnClose` übergeben. Das ist ein `EventCallback` (`VideoPlayer.razor:76`), aufgerufen über
      `@onclick="OnClose"`.
  - **BL0013:**
    - Der Handler ruft nur `InvokeAsync(StateHasChanged)` auf. Zwischengespeicherte Felder (`isAdmin`,
      `isAuthenticated` …) berechnet er nicht neu. Ein Auslösen erzeugt also nur ein erneutes Rendern mit demselben
      Markup.
    - Auslöser im laufenden Circuit ist praktisch nur die Revalidierung alle 30 Minuten mit erzwungener Abmeldung.
    - Keine der geänderten Komponenten implementiert zugleich `IDisposable` und `IAsyncDisposable`. Sonst riefe Blazor
      nur `DisposeAsync` auf, und die Abmeldung entfiele. Die Abmeldung erfolgt also überall.
    - `MediaSourceDetailsViewModel` ist `AddScoped` (`ServiceCollectionExtensions.cs:348`), der DI-Container entsorgt es
      am Circuit-Ende. Sein Handler ist leer.
    - Der Kommentar dort („Abonniert, damit IsAuthenticated nicht veraltet zwischengespeichert bleibt“) behauptet eine
      Wirkung, die der Code nicht hat. Es ist ein reiner Analyzer-Workaround. Kein Planverstoß, aber für das Code-Review
      einen ehrlichen Kommentar empfehlen.
  - **BL0016:** Gefangen wird nur `JSDisconnectedException`, also nur bei bereits beendetem Circuit. Andere
    `JSException` laufen wie bisher durch.
    - `VideoPlayer.OnAfterRenderAsync`: Der anschließende `if (!Show) CleanupAsync()` läuft nur bei `Show == false`,
      alle eingefassten Aufrufe nur bei `Show == true`. Kein geänderter Pfad.
    - `MediaSourceDetails.OnMovieSelected` erreicht nach einem Verbindungsabbruch jetzt `NavigateTo`. Auf einem toten
      Circuit hat das keine Wirkung.
- **Instabiler Test im Review-Volllauf:** `TvSenderOnAirE2ETests.Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage`
  scheiterte einmal (`#live-tv-now-title` enthielt „Off-Air-Film“ nicht innerhalb von 5 s). Einzeln 5/5 grün.
  `LiveTv_ClipRun_…` lief einzeln 3/3 grün. Das ist der bekannte `[Flaky]`-Test „Instabil 1“ aus der Bestandsaufnahme.
  Ich werte es als Flackern unter Last, nicht als Regression durch die `LiveTv.razor`-Änderung.
- **Selbstbericht-Abgleich (Auftrag der Iteration 2):**
  - Gate 3 frisch grün: **bestätigt**.
  - 16 tote Links entfernt: **bestätigt**. Die Zahl „266 files“ gilt nur im Arbeitsverzeichnis, ein sauberer Checkout
    hat 255.
  - Elf Pakete auf `11.0.1` festgelegt: **bestätigt**.
  - IdentityModel einheitlich `8.23.0`: **bestätigt**.
  - XML-Kommentare korrigiert: **bestätigt**.
  - Handover korrigiert:
    - NU1510, `msTools.Backup` und `23806fb`: **bestätigt**.
    - Neue Inkonsistenzen, siehe Punkt 5.
  - Release Notes ergänzt:
    - Laufzeit `11.0.1` und Wegfall der .NET-10-Laufzeit für Entwickler: **bestätigt**.
    - Neue Fehler, siehe Punkt 4.
  - Paketmatrix grundlegend überarbeitet: **teilweise**, siehe Punkte 1–3. Abschnitt 8 hat Nachweise verloren.
  - Volle Debug-Suite ohne Regression: **bestätigt** (Review-Lauf 3008/1/2, Ausfall einzeln 5/5).
  - Coverage und Publish bewusst nicht wiederholt und so vermerkt: **vermerkt, aber nicht zulässig begründet**. Die
    Iteration-1-Werte wurden gelöscht statt markiert, und die Änderung war publish-relevant (Punkt 1). Der
    Review-Publish ist fachlich in Ordnung (Tabelle oben).
- **Stand der `review.1.md`-Punkte:**
  - Gate 3: erledigt.
  - Szenario 7 / `11.0.0`: erledigt.
  - XML-Kommentare: erledigt.
  - IdentityModel: erledigt.
  - Paketmatrix (1): teilweise, Punkt 2.
  - Paketmatrix (8): verschlechtert, Punkt 1.
  - Paketmatrix (9): erledigt.
  - `handover.md`: alte Fehler erledigt, neue offen, Punkt 5.
  - Release Notes: alte Lücken erledigt, neue Fehler offen, Punkt 4.
- **Befunde aus `review-code.1.md`, soweit planbezogen:**
  - Tote Links: erledigt.
  - NU1510-Kommentare: erledigt.
  - `LinkCheckResult`-`<returns>`: erledigt über `5e45a2b`.
    - Die Hook-Änderung ist plausibel: `TYPE_DECL_RE` prüft nur den Text vor der ersten Klammer, ganzwortig und mit
      Groß-/Kleinschreibung.
    - Methoden mit Rückgabetypen wie `SomeRecord` oder `Enum` sind nicht betroffen.
    - Sie ist korrekt als eigener Commit abgelegt, fehlt aber im Handover (Punkt 5).
  - `23806fb` im Handover: erledigt.
- **Reihenfolge der Nachbesserung:**
  1. Punkt 1: Läufe wiederholen, Abschnitt 8 neu befüllen. Danach stehen die Zahlen fest, auf die Punkt 5 verweist.
  2. Punkte 2–3: Paketmatrix-Tabellen und Quellen.
  3. Punkte 4–5: Release Notes und Handover. Bei der Neutralitätsbegründung die oben beschriebene tatsächliche Lage
     verwenden: Revalidierung, `AddCascadingAuthenticationState`, Handler rendert nur neu.

  Am Code ist nichts mehr nachzubessern.
- **Commit-Konventionen (`AGENTS.md` §6):**
  - Alle vier Commits laufen unter `Claude (Softwareschmiede Bot)`.
  - Die Nachrichten sind deutsch und haben `Co-Authored-By`.
  - Die Änderung außerhalb des Auftrags (`5e45a2b`) steht in einem eigenen Commit.
- **Zustand nach dem Review:**
  - Alle Läufe fanden im Scratchpad-Worktree statt. Er wird nach dem Review per `git worktree remove` entfernt.
  - Im Arbeitsverzeichnis sind nur diese Datei (`review.md`, neu) und die Tasks-Datei geändert.
  - `review.1.md` bleibt unverändert als Archiv.
  - Nichts ist committet.
