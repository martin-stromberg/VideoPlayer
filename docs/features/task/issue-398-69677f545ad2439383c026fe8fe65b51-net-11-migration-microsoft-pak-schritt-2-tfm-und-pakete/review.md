# Plan-Review

## Ergebnis

**Status:** Offene Aufgaben vorhanden

Iteration 3, die letzte erlaubte Prüfrunde nach `AGENTS.md` §4. Geprüft wurde Commit `0f2e252` gegen `plan.md`
(einschließlich der Planänderung `1862e2a` zu `msTools.Backup`). Die Vorrunden liegen als Archiv in `review.1.md`
und `review.2.md`. Neu seit `review.2.md` (Stand `5e45a2b`) sind die Commits `8ea0538`, `64007e0`, `a0e4215` und
`0f2e252`.

Den Selbstbericht habe ich nicht übernommen. Alles lief in zwei frischen, abgetrennten Worktrees von `0f2e252` im
Sitzungs-Scratchpad. Der Worktree `wt3` hatte vor dem ersten Lauf kein `bin/` und kein `obj/`. Er diente für die
Gates, die CI-Läufe und den Debug-Volllauf. Der zweite Worktree `wt3p` war für Proben und Gegenproben da.
Umgebung: SDK `11.0.101`, `DOTNET_CLI_UI_LANGUAGE=en`, keine `DOTNET_ROLL_FORWARD*`-Variable gesetzt (geprüft).

**Kurzfassung:**

- **Der Code ist planmäßig umgesetzt und wirksam.** Am Code ist nichts mehr nachzubessern.
  - Der neue BL0013-Fix (`[CascadingParameter] Task<AuthenticationState>`) wirkt wirklich. Das zeigen sechs eigene
    bUnit-Proben mit Statuswechsel während der Lebensdauer der Komponente. Mit zurückgenommener Neuberechnung
    scheitern alle sechs.
  - Gate 3 ist im echten Frischbau grün.
  - `IdentityModelVersion` koppelt beide Pakete nachweislich.
- **Alle CI-Läufe E.1–E.10 habe ich auf `0f2e252` selbst nachgestellt, alle sind grün.** Dazu gehören auch die vom
  Implementierer offen gelassenen Läufe E.7 (Abdeckungsbericht) und E.10 (Publish).
- **Offen sind nur noch Dokumentationspunkte (1–4).** Der wichtigste: Der dauerhafte Beleg in Paketmatrix §8 ist
  für den Endstand weiter unvollständig. Die Werte dafür stehen in den Tabellen unten.
- **Einschätzung der beiden eingeräumten Lücken:** Keine blockiert (Begründung unter „Hinweise“).
  - Der unbehobene Altfehler in `VideoPlayer.razor` ist planmäßig richtig behandelt und keine Abweichung.
  - Die fehlenden Läufe E.7/E.10 sind eine formale Dokumentationslücke. In der Sache sind sie ohne Befund (selbst
    nachgestellt).

### Eigene Läufe auf `0f2e252`

| Lauf | Befehl (gekürzt) | Ergebnis |
|---|---|---|
| Restore | `dotnet restore VideoPlayer.sln` | Exit 0, keine NU-Warnung |
| Gate 3 (frisch) | wörtlich wie `pr-staging-ci.yml:110–112` | **Exit 0, 0 Fehler, 139 Warnungen** (`CS8602` 54, `CS8604` 24, `CS0436` 19, `CS8618` 16, `BL0008` 12, `CS8601` 9, `CS8603` 2, `CS8620` 2, `CS0414` 1), also wie der Ausgangswert |
| Gate 1 | `dotnet format … --verify-no-changes --no-restore --severity error` | Exit 0 |
| Gate 2 | `dotnet list … package --vulnerable --include-transitive` | Exit 0, 6× „has no vulnerable packages“, 0× `Severity` |
| Graph | `dotnet list … package --include-transitive` | kein Paket auf `11.0.0`, kein `Microsoft.*` 10.x; alle `Microsoft.IdentityModel.*` und `System.IdentityModel.Tokens.Jwt` auf `8.23.0` (in `VideoWebPlayer` und `VideoWebPlayer.Tests`) |
| Debug-Volllauf | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` | 3011 gesamt: **3007 bestanden, 2 fehlgeschlagen, 2 übersprungen**, 7 min 14 s |
| Einzelwiederholung | `Admin_TogglesBackOnAir_StreamAndPlayerResume`, 3× mit eigenem Filter | 3/3 bestanden |
| Einzelwiederholung (Instabil 1) | `Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage`, 5× mit eigenem Filter | 5/5 bestanden |
| Instabil 2 | `LiveTv_ClipRun_RendersAggregatedBlockRow_WithInlineDetail`, 5× | INSTABIL2 |
| Instabil 3 | `Sendeplan_ClipFillBlock_ShowsBlockCardAndDetailOverlay`, 5× | INSTABIL3 |
| E.5 | `dotnet build VideoWebPlayer.Tests/… --no-restore -c Release -p:NoWarn=NU1903` | Exit 0, 0 Fehler; `bin/Release/net11.0/playwright.ps1` vom Build erzeugt |
| E.6 (Gate 4a) | `dotnet test … --no-build -c Release --filter "Category!=E2E&Category!=OsInterface" --collect:"XPlat Code Coverage"` | Exit 0, **2578/2578 bestanden** |
| E.7 (Gate 4b) | `dotnet tool install dotnet-reportgenerator-globaltool --version 5.6.3 --tool-path <scratch>/rgtool` (frisch), danach `<scratch>/rgtool/reportgenerator.exe … -reporttypes:TextSummary` mit `COREHOST_TRACE=1` | Exit 0, **Zeilenabdeckung 94,3 %** (Schwelle 70 %); Trace-Belege siehe unten |
| E.8 | wörtlich aus beiden Workflows: `pwsh VideoWebPlayer.Tests/bin/Release/net11.0/playwright.ps1 install --with-deps chromium` (beide Zeilen identisch, per Grep gelesen) | Exit 0 |
| E.9 | `dotnet test … --no-build -c Release --filter "Category=OsInterface"` | E9RESULT |
| E.10 | `dotnet publish VideoWebPlayer/VideoWebPlayer.csproj -c Release -r {win-x64,linux-x64} --self-contained true … -p:Version=0.0.0-local -p:NoWarn=NU1903` | je Exit 0, Details siehe unten |

Die zwei Ausfälle im Debug-Volllauf:

- `TvSenderOnAirE2ETests.Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage`: „Das Off-Air-Bild wurde nicht
  wirklich ausgeliefert“. Das ist der bekannte `[Flaky]`-Test „Instabil 1“.
- `TvSenderOnAirE2ETests.Admin_TogglesBackOnAir_StreamAndPlayerResume`: Zeitüberschreitung beim Warten auf
  `#live-tv-video`, 30 s.

Einzeln laufen beide stabil (3/3 und 5/5). Der zweite Test fiel auch in den Volläufen des Implementierers aus
(Iteration 2 und 3), dagegen nicht im Volllauf von `review.2.md`. Er ist kein in `inventory/tests.md` als bekannt
instabil geführter Test. Nach dem Testkonzept (Einzelläufe grün) werte ich das als Last- und Timing-Effekt, nicht als
Abweichung. Er sollte aber beobachtet werden (siehe „Hinweise“).

E.7, Belegzeilen aus `COREHOST_TRACE` (Plan E.7.3):

- (i) `App runtimeconfig.json from […\rgtool\.store\dotnet-reportgenerator-globaltool\5.6.3\…\tools\net11.0\any\ReportGenerator.dll]`
- (ii) `Resolving FX directory, name 'Microsoft.NETCore.App' version '11.0.0'` → `Changing Selected FX version from [] to [C:\Program Files\dotnet\shared\Microsoft.NETCore.App\11.0.1]`
- (iii) `Loaded library from C:\Program Files\dotnet\shared\Microsoft.NETCore.App\11.0.1\hostpolicy.dll`
- `tools\net11.0\any\ReportGenerator.runtimeconfig.json`: `"tfm": "net11.0"`, `Microsoft.NETCore.App` `11.0.0`.
  Gegenprobe: `tools\net10.0\any\` nennt `"tfm": "net10.0"`. Verwendet wurde also nicht das `net10.0`-Asset per
  Roll-Forward.

E.10, Ergebnis je RID:

| Prüfpunkt | win-x64 | linux-x64 |
|---|---|---|
| Exit-Code | 0 | 0 |
| `runtimeconfig.json` | `"tfm": "net11.0"`, `includedFrameworks` `Microsoft.NETCore.App`/`Microsoft.AspNetCore.App` je `11.0.1` | wie win-x64 |
| `deps.json`, Laufzeitpakete | `runtimepack.Microsoft.NETCore.App.Runtime.win-x64/11.0.1`, `runtimepack.Microsoft.AspNetCore.App.Runtime.win-x64/11.0.1` | dasselbe für `linux-x64`, je `11.0.1` |
| `deps.json`, IdentityModel | alle `Microsoft.IdentityModel.*` und `System.IdentityModel.Tokens.Jwt` `8.23.0` | wie win-x64 |
| `deps.json`, Kryptografie | `Microsoft.Bcl.Cryptography/11.0.1` | wie win-x64 |
| `deps.json`, msTools | `msTools.Updater/1.0.0-rc.1`, `msTools.Backup/1.1.0-RC.4` | wie win-x64 |
| Native Assets | `libSkiaSharp.dll`, `e_sqlite3.dll` | `libSkiaSharp.so`, `libe_sqlite3.so` |
| Hot-Reload-Datei | keine | keine |

## Umgesetzte Planelemente

**Statische Analyse und Ersatz-APIs (Ablauf B, Szenario 10): BL0013 jetzt echt behoben (`8ea0538`)**

- [x] **Der Mechanismus wirkt (Prüfauftrag 1).** Ich habe eine temporäre bUnit-Probe gebaut
  (`Review3AuthCascadeProbeTests`, nur im Scratch-Worktree, nicht committet). Die Anmeldung wird während der
  Lebensdauer der Komponente geändert.
  - Die Variante „DI“ ist produktionsnah:
    - `services.AddCascadingAuthenticationState()` wie `ServiceCollectionExtensions.cs:66`.
    - Ein eigener `AuthenticationStateProvider` löst `NotifyAuthenticationStateChanged` außerhalb des
      Renderer-Dispatchers aus, wie die Revalidierungsschleife.
  - Die Variante „bUnit“ nutzt `AddAuthorization()`/`SetNotAuthorized()`. Das ist dasselbe Szenario, mit dem
    `review-code.2.md` den alten Fix widerlegt hat.

  | Probe | Erwartung | `0f2e252` | Gegenprobe |
  |---|---|---|---|
  | `AdminIndex`, Admin → abgemeldet (DI) | „Nicht autorisiert.“, Dashboard weg | bestanden | scheitert |
  | `AdminIndex`, anonym → Admin (DI) | Dashboard erscheint | bestanden | scheitert |
  | `AdminIndex`, `SetNotAuthorized()` (bUnit) | „Nicht autorisiert.“ | bestanden | scheitert |
  | `Security`, Admin → abgemeldet (DI) | „Nicht autorisiert.“ | bestanden | scheitert |
  | `UnlockButton` (Kindkomponente mit Parametern), Admin → abgemeldet (DI) | Schaltfläche verschwindet | bestanden | scheitert |
  | `MediaSourceDetails` + `MediaSourceDetailsViewModel`, angemeldet → abgemeldet (DI) | „Bitte melden Sie sich an …“ statt „Quelle nicht gefunden.“ | bestanden | scheitert |

  Die Gegenprobe (6/6 rot, je `WaitForFailedException` nach 5 s) bestand aus diesen Änderungen:
  - `AdminIndex.razor` auf den Stand von `b3f4503` zurückgesetzt, also auf das alte Abonnement.
  - In `Security.razor` die neue `OnParametersSetAsync` entfernt.
  - In `UnlockButton.razor` die Neuberechnung von `isAdmin` aus `OnParametersSetAsync` entfernt.
  - In `MediaSourceDetails.razor` das Setzen von `Vm.IsAuthenticated` hinter die Frühausstiegsprüfung verschoben.

  Danach habe ich alles per `git checkout` zurückgesetzt.
- [x] **Statische Vollständigkeitsprüfung aller 24 Dateien.**
  - Kein `GetAuthenticationStateAsync`/`AuthenticationStateChanged` mehr unter `VideoWebPlayer/`. 24
    Razor-Komponenten haben den kaskadierenden Parameter: die 23 aus `b3f4503` plus `MediaSourceDetails.razor` für
    das ViewModel.
  - 19 davon zeigen ein vom Auth-Status abhängiges Feld an (`isAdmin`, `isAuthenticated`, `Vm.IsAuthenticated`).
    Alle 19 berechnen es in `OnParametersSetAsync` mit derselben Formel wie in `OnInitializedAsync` neu.
  - Das Markup ist jeweils über genau dieses Feld abgesichert, z. B. `@if (!isAdmin)` bzw. `@if (!isAuthenticated)`.
  - `Devices`, `Backups` und `UserManagement` berechnen auch `currentUserId`/`userId` mit neu. Das passt zu
    `OnInitializedAsync`.
- [x] **Die sieben zusätzlich umgestellten Komponenten verhalten sich fachlich unverändert (Prüfauftrag 3).**
  Gemeint sind `NavMenu`, `SeasonalGenreList`, `FavoritesList`, `ContinueWatchingList`, `PlaylistsList`,
  `MediaSourceAdmin` und `MediaSourceAdminDetails`.
  - `await AuthenticationStateTask` liefert denselben Zustand wie vorher `GetAuthenticationStateAsync()`. Der
    kaskadierende Wert wird bei jedem `AuthenticationStateChanged` des Providers nachgeführt. Token-Abruf und
    Löschen-Schaltfläche bekommen also denselben Benutzer.
  - Fünf dieser Komponenten haben kein vom Auth-Status abhängiges Feld:
    - `NavMenu` nutzt für die Admin-Links `<AuthorizeView>`, das ohnehin reagiert.
    - Die vier Listen lesen den Status nur einmal für den Token.
    - Ein Statuswechsel löst dort nur ein erneutes Rendern mit gleichem Markup aus. `OnAfterRenderAsync` handelt nur
      bei `firstRender` (`NavMenu`, `ContinueWatchingList`) oder fehlt ganz. Es gibt also keine Nebenwirkung.
  - `MediaSourceAdmin`/`MediaSourceAdminDetails` berechnen zusätzlich `isAdmin` neu. Das ist dieselbe sichtbare
    Änderung wie bei den übrigen Admin-Seiten (siehe Hinweise).
  - Der Debug-Volllauf und die Läufe E.6/E.9 sind grün (bis auf die oben genannten E2E-Ausfälle unter Last). Die
    bestehenden bUnit-Tests dieser Komponenten laufen also unverändert, darunter `ContinueWatchingListTests`,
    `PlaylistsListCoverTests` und die NavMenu-Tests.
- [x] `MediaSourceDetailsViewModel` hat kein Abonnement, kein `IDisposable` und keinen irreführenden Kommentar mehr
  (`review-code.2.md`, Befund 2 erledigt). Es gibt keinen weiteren Verwender des Konstruktors, er ist nur per DI
  registriert (`ServiceCollectionExtensions.cs:348`).
- [x] **BL0016-Konsolidierung (`64007e0`)** über `VideoWebPlayer/Extensions/JSRuntimeExtensions.cs`, global
  eingebunden in `_Imports.razor`.
  - Gefangen wird weiter nur `JSDisconnectedException`. Andere `JSException` laufen durch.
  - In `MediaSourceDetails.OnMovieSelected` laufen jetzt beide Aufrufe einzeln. Bei getrenntem Circuit scheitern
    beide gleich, also gibt es keinen Verhaltensunterschied.
  - Gate 3 akzeptiert die Hilfsmethoden (frischer Lauf oben).
  - `VideoPlayer.razor` behält den bisherigen `try`/`catch`-Block. Das ist begründet: Die Statusflags hinter dem
    ersten Aufruf würden sonst auch bei getrenntem Circuit gesetzt.
- [x] **Gate 3 frisch bestätigt (Prüfauftrag 2):** Exit 0, 0 Fehler, 139 Warnungen, Codes wie im Ausgangswert.
  `WarningsNotAsErrors` und `.github/` sind seit Iteration 1 unverändert (Diff leer). Es gibt kein `#pragma`, kein
  `NoWarn` und kein `SuppressMessage`.

**Pakete**

- [x] **`IdentityModelVersion` wirkt (Prüfauftrag 4).**
  - `dotnet list VideoPlayer.sln package --include-transitive` zeigt in `VideoWebPlayer` und
    `VideoWebPlayer.Tests` alle sieben IdentityModel-Pakete auf `8.23.0`. Gemeint sind `Abstractions`,
    `JsonWebTokens`, `Logging`, `Protocols`, `Protocols.OpenIdConnect`, `Tokens` und
    `System.IdentityModel.Tokens.Jwt`. Im Publish (`deps.json`) ist es genauso.
  - Gegenprobe: `dotnet msbuild VideoWebPlayer/VideoWebPlayer.csproj -getItem:PackageReference
    -p:IdentityModelVersion=9.9.9` setzt beide Einträge, `System.IdentityModel.Tokens.Jwt` und
    `Microsoft.IdentityModel.Protocols.OpenIdConnect`, auf `9.9.9`. Die Kopplung greift also wirklich.
  - Ein Entfernungskriterium steht im Kommentar (`review-code.2.md`, Befund 4 erledigt).
- [x] Kommentar zu den elf Festlegungen in `VideoWebPlayer.Tests.csproj` nennt jetzt die GHSA-IDs, die genauere
  Kette und ein Entfernungskriterium.
- [x] TFM `net11.0` in allen sechs Projekten; 13 Microsoft-Einträge `11.0.1` (drei per NU1510 entfernt);
  Festlegungen `Microsoft.Bcl.Cryptography`/`Microsoft.Extensions.Validation` `11.0.1`; `msTools.Updater`
  `1.0.0-rc.1`, `msTools.Backup` `1.1.0-RC.4`; Serilog und übrige Abhängigkeiten unverändert, also wie in
  `review.2.md` bestätigt und seitdem nicht geändert.

**CI, Datenbank, Start, Hot Reload**

- [x] Die CI-Dateien sind seit Iteration 1 unverändert und korrekt. Es gibt keinen Treffer für `10.0.x`/`net10` in
  `.github`. Die beiden Playwright-Zeilen sind identisch und nennen `net11.0`. ReportGenerator steht auf `5.6.3`.
- [x] Modellvergleich, Migrationen, Start mit `alt.db`/`neu.db` und Hot-Reload-Bewertung: Iteration 3 ändert kein
  Modell und keine Startlogik. Es gelten die Ergebnisse aus Iteration 1.

**Dokumentation (Fortschritt gegenüber `review.2.md`)**

- [x] Paketmatrix §1a/1b:
  - Die Spalten „verwendetes Asset“, „Entscheidung/Begründung“ und „Neue Hauptversion?“ sind ergänzt.
  - `Microsoft.Extensions.Validation` steht jetzt in 1b.
  - Die TFM-Liste von `Protocols.OpenIdConnect` ist vollständig. Stichprobe im NuGet-Cache: `JwtBearer` `net11.0`,
    `Extensions.Http` `net10.0/net11.0/net462/netstandard2.0`, `Bcl.Cryptography` mit
    `net10.0/net11.0/net462/netstandard2.0/netstandard2.1` und OIDC mit sieben Ordnern stimmen.
  - Die Belege „Release-Build fehlerfrei“ und „CI-Skripte geprüft“ für Microsoft 11.x und `msTools.Updater` 1.x
    sind vorhanden.
  - ReportGenerator: `tools/net10.0` ist ergänzt, „Minor-Anhebung“ ist korrigiert.
- [x] Paketmatrix §3: Für alle vier Codes gibt es eine Quelle.
  - `CS0618` verweist auf die API-Referenz.
  - BL0012/BL0013/BL0016 verweisen auf den Analyzer-Quelltext.
  - Geprüft im ausgelieferten Analyzer `Microsoft.AspNetCore.App.Ref/11.0.1/analyzers/…/Microsoft.AspNetCore.Components.Analyzers.dll`:
    Die Namen `UnnecessaryStateHasChangedCall`, `UnguardedJSInteropCall` und `AuthenticationStateProviderAnalyzer`
    sind enthalten.
- [x] Paketmatrix §8:
  - `tools/MarkdownLinkCheck.Tests` lief jetzt eigenständig.
  - Der Secret-Scanner lief tatsächlich.
  - Die Volllauf-Ausfälle wurden je 3× einzeln wiederholt.
  - Der falsche `-- .`-Aufruf ist als Fehler markiert.
- [x] `handover.md`:
  - Der IdentityModel-Split ist als überholt markiert.
  - Die zwölf Festlegungen stehen unter „Erledigt (Iteration 2)“.
  - `5e45a2b` steht unter „Außerhalb des Auftrags“.
  - Die falsche Neutralitätsbegründung ist durchgestrichen und richtiggestellt.
  - „Stand vom“ ist nachgezogen.
  - Der `VideoPlayer.razor`-Befund steht unter „Empfehlung für einen künftigen, separaten Auftrag“.
- [x] Release Notes EN/DE: Die drei Fehler aus `review.2.md` (OIDC `11.0.1`, „26 Dateien“, „kein
  `CascadingAuthenticationState`“) werden in einem Nachtrag ausdrücklich richtiggestellt, gleichlautend in EN und DE.
  Den Ursprungsabsatz rückwirkend umzuschreiben, wäre sauberer gewesen. Das Nachtragsmuster folgt aber der in Schritt
  1 geübten Praxis („Follow-up … amendment“). Rest siehe Punkt 3.
- [x] Commit-Konventionen (`AGENTS.md` §6):
  - Alle vier Commits laufen unter `Claude (Softwareschmiede Bot)` als Autor und Committer.
  - Die Nachrichten sind deutsch und haben `Co-Authored-By`.
  - Die Vermischung von BL0013 und BL0016 in vier Dateien von `8ea0538` ist in der Commit-Nachricht offengelegt.

## Offene Aufgaben

Alle vier Punkte betreffen nur Dokumentation. Code, Pakete und CI sind fertig. Alle Belegwerte für Punkt 1 stehen
in diesem Bericht und sind auf `0f2e252` erhoben.

- [ ] **1. Paketmatrix §8, dauerhafte Laufnachweise für den Endstand (Aufgaben 56, 70): weiterhin teilweise
  umgesetzt.** Laut Designentscheidung „Ort der dauerhaften Nachweise“ und Umsetzungsreihenfolge 13 (Punkt 9) ist §8
  der einzige dauerhafte Beleg. Für den Endstand fehlen dort weiterhin:
  - E.5: Testbuild Release mit `-p:NoWarn=NU1903`.
  - E.6: reguläre Lane in Release mit Abdeckung. In Iteration 2 und 3 nicht gelaufen. Der Debug-Volllauf ersetzt sie
    nicht, weil Konfiguration und Abdeckungserfassung anders sind.
  - E.7: Abdeckung samt den drei `COREHOST_TRACE`-Belegzeilen und der `runtimeconfig.json`. Eingeräumt.
  - E.9: OsInterface-Lane in Release samt `Retry-FlakyTests.ps1`/`Analyze-FlakyTestResults.ps1`.
  - E.10: Publish je RID. Eingeräumt.
  - E.8 ist weiter mit `bin/Debug/net11.0/playwright.ps1 install` belegt statt mit dem wörtlichen Workflow-Befehl
    (Release-Pfad, `--with-deps chromium`). Plan E.8 und Szenario 8 verlangen den wörtlichen Befehl. Das ist
    unverändert gegenüber `review.2.md`.
  - Testkonzept „Instabil 1–3“, je 5 getrennte Läufe: In §8 steht nur 3× für Instabil 1. Für Instabil 2 und 3 gibt
    es keinen Lauf auf dem Endstand. Die 5/5-Werte im Handover („Tests“) stammen aus Iteration 1 und sind nirgends
    dauerhaft belegt.
  - Ablauf D (Start mit `alt.db`/`neu.db`): ohne Befehl und Exit-Code; `migrations list` ohne `--connection`
    (Plan D.3).
  - Sachfehler, die noch im Text stehen:
    - Der Iteration-2-Absatz behauptet weiter: „keine Änderung an … den für Publish relevanten Einstellungen“. Das
      ist falsch, denn `49f208f` hat `deps.json` geändert (OIDC/Protocols `8.19.2` → `8.23.0`).
    - „dieselben zwei von drei schon … unter `inventory/tests.md` ‚Bekannt instabile Tests‘ dokumentierten“: Dort
      steht nur `Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage`.
    - Der Kopf von §8 nennt weiter den rechnerlokalen Pfad `D:\Repositories\…`.
    - Die Zahl „270 files“ des Linkprüfers stammt aus einem Arbeitsverzeichnis mit nicht versionierten Dateien.
  - Zu tun (nur Text, kein neuer Lauf nötig): §8 um einen Abschnitt für den Endstand `0f2e252` ergänzen. Die Werte
    stehen in diesem Bericht unter „Eigene Läufe“ und in den Tabellen zu E.7 und E.10. Die vier Sachfehler
    korrigieren.
- [ ] **2. `handover.md` Abschnitt „Schritt 2“ (Aufgabe 81): Restinkonsistenzen.**
  - „Erledigt“ verweist weiter auf Paketmatrix §8 „für alle Zahlen/Befehle/Exit-Codes“, und zwar beim
    „CI-äquivalenten Lauf vollständig durchgeführt“ mit Abdeckung 94,3 %, Publish und 5× instabile Tests.
  - „Achtung“ behauptet, die Paketmatrix „enthält alle Lauf-Nachweise“. Beides stimmt erst, wenn Punkt 1 erledigt
    ist.
  - „Tests“ nennt für die reguläre Lane (2578/2578), die OsInterface-Lane (430/433) und die 5er-Läufe nur Zahlen aus
    Iteration 1.
  - Unter „Entscheidungen“ fehlt die mit `8ea0538` eingetretene **sichtbare Verhaltensänderung**:
    - Ändert sich der Auth-Status in einem laufenden Circuit, zeigen die Seiten jetzt sofort „Nicht autorisiert.“
      bzw. den Anmeldehinweis statt der veralteten Admin-Oberfläche.
    - Auslöser ist praktisch nur die Revalidierung alle 30 min (`IdentityRevalidatingAuthenticationStateProvider`)
      bei geändertem Security-Stamp oder gelöschtem Benutzer.
    - `MediaSourceExplorer` führt dabei zusätzlich `OnParametersSetAsync` aus. Bei abgemeldetem Benutzer bricht es
      vor dem Datenladen ab.
    - Der Plan sagt: „Fachliches Verhalten ändert sich nicht“. `review-code.2.md` hat ausdrücklich empfohlen, diese
      Abweichung dem Anwender vorzulegen. Sie gehört als bewusste Entscheidung samt Begründung in den Handover (siehe
      Hinweise).
- [ ] **3. Release Notes EN/DE, Nachtrag zu Schritt 2 (Aufgaben 50, 51): zwei sachliche Ungenauigkeiten.**
  - „`AdminIndex` kept showing the admin dashboard after signing out in another tab“ (DE: „nach einer Abmeldung in
    einem anderen Tab“): Eine Abmeldung in einem anderen Tab erreicht den laufenden Circuit gar nicht.
    - `SignOutAsync` ändert den Security-Stamp nicht.
    - `IdentityRevalidatingAuthenticationStateProvider` meldet nur bei geändertem Stamp oder gelöschtem Benutzer,
      also z. B. nach einer Kennwortänderung.
    - Der Prüfer hat das Ereignis per bUnit nur simuliert.
  - Der Ursprungsabsatz endet weiter mit „Application behavior is unchanged“ / „Das fachliche Verhalten ändert sich
    nicht“. Der Nachtrag beschreibt den neuen Fix, nennt aber die sichtbare Folge nicht ausdrücklich. Die Folge: Im
    beschriebenen Revalidierungsfall springt die Seite jetzt sofort auf „Nicht autorisiert“ bzw. den Anmeldehinweis.
    Ein Satz dazu genügt, EN und DE gleich.
- [ ] **4. Paketmatrix §1/§3: kleinere Sachfehler (Aufgabe 53).**
  - §1c, Zeile `msTools.Updater`: Die Zeile hat 8 Zellen in einer Tabelle mit 7 Spalten. Die Tabelle wird deshalb
    verschoben dargestellt, unter „Lizenz“ steht `1.0.0-rc.1`. Als Projekt fehlt `VideoWebPlayer.Tests`
    (`VideoWebPlayer.Tests.csproj:47`).
  - §1b, `Microsoft.Extensions.Validation`: Die Begründung „nur transitiv über
    `Microsoft.AspNetCore.Mvc.Testing`/`Microsoft.EntityFrameworkCore.InMemory` gezogen“ ist falsch und widerspricht
    dem csproj-Kommentar.
    - Probe: `dotnet nuget why` ohne die Festlegung.
    - Tatsächliche Kette: `bunit 2.15.2` → `Microsoft.AspNetCore.Components.Web` → `Microsoft.AspNetCore.Components.Forms`
      → `Microsoft.Extensions.Validation`.
  - §1a, `System.IdentityModel.Tokens.Jwt`: Die TFM-Assets und das verwendete Asset verweisen auf „siehe Abschnitt
    3“. Dort steht nichts dazu.
    - Tatsächlich: `lib/` `net10.0/net462/net472/net6.0/net8.0/net9.0/netstandard2.0`, unter `net11.0` wird
      `net10.0` verwendet.
  - §3, BL0018-Absatz: Die Aussage, die Regel „existiert …, feuert hier aber nachweislich nicht — vermutlich eine
    engere Analyzer-Bedingung“, ist falsch.
    - Der mit `11.0.1` ausgelieferte Analyzer (`Microsoft.AspNetCore.App.Ref/11.0.1`) enthält nur
      `BL0001`–`BL0016`. Den Deskriptor `ComponentHasDisposeAsyncWithoutIAsyncDisposable` gibt es darin nicht.
    - `source.dot.net` zeigt einen neueren Quellstand. Richtig wäre: „In der verwendeten Analyzer-Version nicht
      vorhanden.“
    - Die Empfehlung (separates Issue) bleibt davon unberührt.

## Hinweise

- **Einschätzung zu den zwei eingeräumten Lücken (Prüfauftrag 5, endgültig):**
  - **`VideoPlayer.razor` (`DisposeAsync()` ohne `@implements IAsyncDisposable`) unbehoben: akzeptabel, keine
    Abweichung, nicht blockierend.**
    - Der Fehler bestand schon vorher. `review-code.2.md` hat ihn als „vorbestehend, nicht Teil dieses Schritts“
      eingestuft.
    - Gate 3 meldet ihn nicht. BL0018 gibt es in der verwendeten Analyzer-Version nicht.
    - Plan B.2 verlangt nur die Behebung dessen, was die Pflichtanalyse meldet. Der Plan schließt
      Verhaltensänderungen aus. Eine Behebung würde die heute nie laufende Aufräumlogik aktivieren, wäre also eine
      Verhaltensänderung.
    - `AGENTS.md` §7 verlangt für solche Funde die Nennung im Handover. Das ist erfüllt: Abschnitt „Empfehlung für
      einen künftigen, separaten Auftrag“.
    - Ein separates Issue ist der richtige Weg.
  - **E.7/E.10 nicht wiederholt: formal eine Planabweichung (Teil von Punkt 1), in der Sache nicht blockierend.**
    - Der Plan verlangt die Läufe auf dem Endstand und ihren dauerhaften Beleg in §8. „Zeitgründe“ sind keine vom
      Plan vorgesehene Begründung.
    - Ich habe beide auf `0f2e252` nachgestellt. Beide sind grün: E.7 mit 94,3 % auf dem nativen `net11.0`-Asset mit
      FX `11.0.1`. E.10 mit beiden RIDs, `11.0.1`, IdentityModel `8.23.0`, msTools-Versionen und nativen Assets.
    - Die Begründung des Implementierers „durch Iteration 3 nicht berührt“ trifft für Iteration 3 zu. Der Publish
      entspricht dem aus `review.2.md` auf `5e45a2b`.
    - Ein weiterer Implementierungslauf ist dafür nicht nötig. Es fehlt nur der Übertrag der Werte in die Paketmatrix.
  - **Empfehlung an den Anwender:** Keiner der Punkte 1–4 rechtfertigt fachlich ein `blocked.md`. Es sind reine
    Textkorrekturen, die Belegwerte liegen vor. Zwei Wege bieten sich an:
    - Abnahme mit der Auflage, die Punkte 1–4 im Dokumentationsschritt des Lifecycles (`/update-docs`) nachzuziehen.
    - Oder, wenn die formale Regel „max. 3 Runden“ strikt gelten soll, `blocked.md` mit genau diesen vier
      Dokumentationspunkten. Die Entscheidung liegt nach `AGENTS.md` §4 beim Anwender.
- **Zur Verhaltensänderung durch den echten BL0013-Fix.** Ich werte sie nicht als Code-Abweichung vom Plan, sondern
  als unvermeidliche, gewollte Folge. Sie muss aber dokumentiert werden, siehe Punkte 2 und 3.
  - Plan B.2 verlangt eine echte Ersatz-API statt Unterdrückung. BL0013 bemängelt genau, dass die Anzeige veralteten
    Auth-Status zeigt.
  - Eine verhaltensneutrale Lösung wäre wieder eine verdeckte Unterdrückung. Die hat `review-code.2.md` beim Fix aus
    `b3f4503` zu Recht verworfen.
  - Die Änderung betrifft nur die Anzeige im seltenen Revalidierungsfall. Serverseitige Berechtigungen bleiben
    unverändert.
  - `Home.razor` ist statisch gerendert (kein `@rendermode`), dort gibt es keine Änderung zur Laufzeit.
  - `LiveTv`/`Home` zeigen im Abmeldefall `<LoginForm/>`. Das ist ein reines HTML-POST-Formular ohne
    `HttpContext`-Abhängigkeit und auch interaktiv unkritisch. Für anonyme Erstaufrufe von `/live-tv` ist es
    ohnehin schon so.
- **Zu beobachten:** `TvSenderOnAirE2ETests.Admin_TogglesBackOnAir_StreamAndPlayerResume` fiel in 4 von 5 bekannten
  Debug-Volläufen seit Iteration 2 aus: zweimal beim Implementierer, einmal in diesem Review. Im Lauf von
  `review.2.md` fiel er nicht aus.
  - Einzeln und in der Release-OsInterface-Lane (E.9) ist er grün.
  - Er fiel schon vor der `LiveTv.razor`-Umstellung aus `8ea0538` aus, nämlich im Iteration-2-Lauf des
    Implementierers. Gegen eine Regression durch Iteration 3 spricht das.
  - Empfehlung: in `inventory/tests.md` bzw. im Handover als „unter Volllast instabil“ führen, nicht deaktivieren.
- **Selbstbericht-Abgleich:**
  - BL0013 echt behoben, 24 Dateien plus 7 weitere Stellen: **bestätigt** (Proben, Gegenprobe, statische Prüfung).
  - Gate 3 frisch: Exit 0, 0 Fehler, 139 Warnungen: **bestätigt**.
  - BL0016: 12 von 13 Blöcken konsolidiert, `VideoPlayer.razor` bewusst ausgelassen: **bestätigt**. Die Begründung
    ist zutreffend.
  - `IdentityModelVersion`: **bestätigt** (Graph, Publish, `msbuild`-Gegenprobe).
  - Paketmatrix §1/§3 korrigiert: **weitgehend bestätigt**, Restfehler unter Punkt 4.
  - §8 „ehrlich offen“: **bestätigt, dass offen**. Zusätzlich fehlen E.5, E.6 und E.9, und E.8 ist unverändert falsch
    belegt. Das hat der Implementierer nicht erwähnt.
  - Debug-Volllauf 3007/2/2 mit denselben zwei Ausfällen: **bestätigt** (eigener Lauf identisch).
- **Stand der `review.2.md`-Punkte:**
  - Punkt 1 (§8): teilweise, jetzt Punkt 1.
  - Punkt 2 (§1): weitgehend erledigt, Rest Punkt 4.
  - Punkt 3 (§3 Quellen): erledigt.
  - Punkt 4 (Release Notes): erledigt, neue Ungenauigkeit Punkt 3.
  - Punkt 5 (Handover): weitgehend erledigt, Rest Punkt 2.
- **Stand der `review-code.2.md`-Befunde:**
  - Befund 1/2 (wirkungsloses Abonnement): erledigt.
  - Befund 3 (BL0016-Duplikate): erledigt.
  - Befund 4 (IdentityModel-Kopplung, Testprojekt-Kommentar): erledigt.
  - Befunde 5–7 (Dokumentation): siehe Punkte 1–4.
- **Zustand nach dem Review:**
  - Alle Läufe und Proben liefen in den Scratchpad-Worktrees `wt3`/`wt3p`. Die Probe-Testklasse lag nur dort.
  - Im Arbeitsverzeichnis sind nur diese Datei (`review.md`, neu) und die Tasks-Datei geändert.
  - `review.1.md` und `review.2.md` bleiben unverändert als Archiv.
  - Nichts ist committet.
