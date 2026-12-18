# Code-Review

## Ergebnis

**Status:** Befunde vorhanden

Iteration 2. Die erste Runde ist als `review-code.1.md` archiviert (Stand `ed599a0`). Basisbranch:
`task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak` (vorgegeben), Merge-Base
`4e9c849`, geprüfter Stand `5e45a2b`. Im Fokus stehen die vier neuen Commits `b3f4503`, `49f208f`, `574c582` und
`5e45a2b` (40 Dateien). Die übrigen Dateien des Schritt-Diffs sind seit `ed599a0` unverändert und in
`review-code.1.md` geprüft.

Den Selbstbericht und `review.md` habe ich nicht übernommen. Alles lief in einem eigenen, abgetrennten Worktree von
`5e45a2b` (`D:/rc398-iter2`, vor dem ersten Lauf ohne `bin/` und `obj/`, danach per `git worktree remove` entfernt).
Umgebung: SDK `11.0.101`, `DOTNET_CLI_UI_LANGUAGE=en`.

| Lauf | Ergebnis |
|---|---|
| `dotnet restore VideoPlayer.sln` | Exit 0, keine NU-Warnung |
| Gate 3, wörtlich wie `pr-staging-ci.yml:111–112`, Frischbau | **Exit 0, 0 Fehler, 139 Warnungen** (`CS8602` 54, `CS8604` 24, `CS0436` 19, `CS8618` 16, `BL0008` 12, `CS8601` 9, `CS8603` 2, `CS8620` 2, `CS0414` 1) |
| Gegenprobe Gate 3: Änderungen von `b3f4503` an `Components/` und `ViewModels/` per `git apply -R` zurückgenommen | **Exit 1, 46 Fehler** (`BL0013` 24, `BL0016` 17, `BL0012` 3, `CS0618` 2), danach Worktree wiederhergestellt |
| `dotnet format … --verify-no-changes --no-restore --severity error` | Exit 0 |
| Linkprüfer wie im Pre-Commit-Hook (`-- --root . --solution VideoPlayer.sln`) | Exit 0, 255 Dateien, 310 Links |
| `dotnet list VideoPlayer.sln package --include-transitive` | kein Paket auf `11.0.0`, kein `8.19.x`, alle `Microsoft.IdentityModel.*` und `System.IdentityModel.Tokens.Jwt` auf `8.23.0`; einziger 10.x-Rest `System.Composition*` 10.0.1 (Design-Time) |
| Auth-/JWT-Tests gegen IdentityModel `8.23.0` (Filter `Pairing\|Token\|Auth\|Bearer\|SessionRenewal`, ohne E2E/OsInterface) | 188/188 bestanden |
| bUnit-Probe zum BL0013-Handler (temporär, wieder gelöscht), siehe Befund 1 | bestätigt: nur ein zusätzliches Rendern mit unverändertem Inhalt |
| Heuristik-Gegenbeispiele für `5e45a2b` (16 Fälle) und Vergleich alt/neu über das ganze Repository | neue Fassung korrekt, siehe Hinweise |

Kurzfassung:

- Gate 3 ist wirklich grün. Die Codeänderungen sind fehlerfrei und verhaltensneutral, und `49f208f` sowie `5e45a2b`
  sind technisch sauber.
- Befunde gibt es zur Codequalität der Analyzer-Korrekturen (1–3) und zur Wartbarkeit der neuen Festlegungen (4).
  Dazu kommen die Dokumentationspunkte aus `review.md`, die ich bestätige und um drei neue Teilpunkte ergänze (5–7).
- Keiner der Befunde blockiert die Funktion. Befund 1 und 2 betreffen aber die Vorgabe „Ersatz-APIs statt
  Unterdrückung“: Fachlich wirken die Abonnements wie eine Unterdrückung im Code. Das muss mindestens transparent
  dokumentiert sein.

## Befunde

### Befund 1: 23 Razor-Komponenten unter `VideoWebPlayer/Components/` (BL0013-Korrektur aus `b3f4503`)

- **Toter Code / Doppelter Code: Das Abonnement ist wirkungslos und 23-mal identisch kopiert.**
  - Betroffene Handler:
    - `NavMenu.razor:207`
    - `Admin/`: `AdminIndex.razor:81`, `Backups.razor:761`, `Devices.razor:306`, `GenreAdmin.razor:177`,
      `ProgramSettings.razor:202`, `Security.razor:137`, `TVSenderAdmin.razor:1883`, `Updates.razor:519`,
      `UserManagement.razor:297`
    - `Admin/MediaSources/`: `MediaSourceAdmin.razor:239`, `MediaSourceAdminDetails.razor:449`,
      `MediaSourceExplorer.razor:287`
    - `Pages/`: `Home.razor:51`, `LiveTv.razor:531`, `MovieCollectionDetails.razor:608`, `TVShowDetails.razor:759`
    - `Playlists/`: `PlaylistDetail.razor:839`, `PlaylistsList.razor:242`
    - `Shared/`: `ContinueWatchingList.razor:146`, `FavoritesList.razor:137`, `SeasonalGenreList.razor:92`,
      `UnlockButton.razor:150`
  - Jede Komponente bekommt denselben Block: `@implements IDisposable`, Abonnement, Handler
    `OnAuthenticationStateChanged(...) => InvokeAsync(StateHasChanged)` und Abmeldung in `Dispose`.
  - Der Handler liest den Anmeldestatus nicht neu ein. Die in `OnInitialized(Async)` zwischengespeicherten Felder
    (`isAdmin`, `isAuthenticated` …) bleiben unverändert. Er rendert also nur noch einmal mit demselben Inhalt neu.
  - Belegt mit einer bUnit-Probe gegen `AdminIndex`:
    - Aufbau: mit `IsAdmin`-Claim rendern, dann `SetNotAuthorized()`.
    - Ergebnis: `RenderCount` steigt (der Handler greift), das Markup zeigt aber weiter das Admin-Dashboard und nicht
      „Nicht autorisiert.“.
    - Gegenprobe mit `AdminIndex.razor` von `b3f4503^`: Kein Neurendern, die Probe scheitert an `RenderCount`.
  - Der einzige Effekt des Abonnements ist also ein Rendern mit gleichem Inhalt. Der Code legt aber nahe, dass die
    Komponenten auf einen Wechsel des Anmeldestatus reagieren. Das stimmt nicht. Ausgelöst wird das Ereignis im
    laufenden Circuit durch `IdentityRevalidatingAuthenticationStateProvider` (`RevalidationInterval` 30 min,
    `Components/Account/IdentityRevalidatingAuthenticationStateProvider.cs:18`), wenn er die Sitzung zwangsweise
    abmeldet.
  - Technisch ist die Umsetzung sonst korrekt:
    - Jede Komponente meldet sich vor dem ersten `await` und genau einmal an.
    - Jede meldet sich im einzigen Dispose-Pfad wieder ab.
    - Keine Komponente implementiert zugleich `IDisposable` und `IAsyncDisposable`.
    - Der Handler dispatcht korrekt über `InvokeAsync`.
  - Zwei kleinere Unstimmigkeiten im kopierten Muster:
    - Die Abmeldung steht in `Backups.razor:770`, `TVSenderAdmin.razor:1892`, `Updates.razor:529` und
      `SeasonalGenreList.razor:99` als letzte Anweisung hinter `Cancel()`/`Dispose()`-Aufrufen. Wirft einer davon, hält
      der circuit-weite Provider die entsorgte Komponente bis zum Circuit-Ende fest. `LiveTv.razor:536` meldet sich
      dagegen als Erstes ab.
    - Der Handler verwirft den `Task` stillschweigend. In derselben Datei steht dafür `_ = InvokeAsync(StateHasChanged);`
      (`PlaylistsList.razor:239`).

  Empfehlung:
  - Bevorzugt das idiomatische Muster verwenden: `[CascadingParameter] private Task<AuthenticationState>
    AuthenticationStateTask { get; set; } = default!;` statt `@inject AuthenticationStateProvider` und
    `GetAuthenticationStateAsync()`.
    - `services.AddCascadingAuthenticationState()` ist bereits registriert
      (`Extensions/ServiceCollectionExtensions.cs:66`).
    - BL0013 greift dann nicht mehr, weil `GetAuthenticationStateAsync` nicht mehr aufgerufen wird.
    - Abonnement, Handler, `Dispose` und `@implements IDisposable` entfallen in allen 23 Dateien, wo sie nur dafür
      dazukamen.
    - Vorher je Komponente prüfen: Ein Wechsel des kaskadierenden Werts ruft `OnParametersSet(Async)` auf. Bei
      `MediaSourceExplorer` lädt das Daten nach. Eine solche Abweichung bei der Zwangsabmeldung dem Anwender vorlegen.
  - Bleibt das Abonnement:
    - Das Muster einmal kapseln, z. B. als Basisklasse oder Hilfsmethode, die liest und abonniert.
    - Am Handler ehrlich kommentieren, dass zwischengespeicherte Berechtigungsfelder bewusst nicht neu bewertet
      werden, um das Verhalten nicht zu ändern.
    - In `Dispose` zuerst abmelden.
    - `_ =` einheitlich verwenden.
  - Danach Gate 3 erneut frisch ausführen.

### Befund 2: `VideoWebPlayer/ViewModels/MediaSourceDetailsViewModel.cs` (`MediaSourceDetailsViewModel`)

- **Toter Code / irreführender Kommentar.**
  - Der Konstruktor abonniert `AuthenticationStateChanged` (Zeile 18), der Handler ist leer (Zeilen 143–145).
  - Der Kommentar in den Zeilen 141–142 behauptet: „Abonniert, damit IsAuthenticated nicht veraltet
    zwischengespeichert bleibt“. Der leere Handler ändert `IsAuthenticated` aber nicht. Der Wert ist genauso alt wie
    vor der Änderung und wird nur beim nächsten `InitializeAsync` frisch gelesen (Zeile 47).
  - `IDisposable` samt `Dispose` (Zeilen 8, 147–150) kam nur für dieses Schein-Abonnement dazu.
  - Fachlich ist das eine Unterdrückung von BL0013 mit Code statt mit `#pragma`, und der Kommentar verschleiert das.
    `review.md` hat diesen Punkt ausdrücklich an das Code-Review verwiesen.

  Empfehlung:
  - Bevorzugt den Anmeldestatus nicht mehr im ViewModel lesen. `MediaSourceDetails.razor` bezieht ihn über den
    kaskadierenden `Task<AuthenticationState>` (siehe Befund 1) und übergibt Benutzer bzw. `IsAuthenticated` an
    `InitializeAsync`. Damit entfallen Abonnement, leerer Handler, `IDisposable` und `Dispose`.
  - Alternativ den Kommentar wahrheitsgemäß fassen, z. B. „Nur für Analyzer BL0013; der Handler ist bewusst leer, weil
    `InitializeAsync` den Status bei jedem Aufruf frisch liest. Eine Neubewertung im laufenden Circuit würde das
    Verhalten ändern.“ Den Punkt dann im Handover unter „Entscheidungen“ als bewusste Abweichung nennen.

### Befund 3: Acht Razor-Dateien mit BL0016-Korrektur (`b3f4503`)

- **Doppelter Code (geringe Priorität).**
  - 13 nahezu identische Blöcke `try { await JS.Invoke…; } catch (JSDisconnectedException) { // Circuit wurde beendet
    … }` verteilen sich auf `Actors.razor`, `Security.razor`, `LiveTv.razor`, `MediaSourceDetails.razor` (allein
    sechs Blöcke), `ContinueWatchingList.razor`, `RecentEntriesList.razor`, `MediaBox.razor` und `VideoPlayer.razor`.
  - Fachlich sind sie korrekt:
    - Gefangen wird nur `JSDisconnectedException`.
    - Andere `JSException` und `TaskCanceledException` laufen wie bisher durch.
    - Nichts Relevantes wird verschluckt.
    - Der breitere Block in `VideoPlayer.razor:200–232` fängt ebenfalls nur den Verbindungsabbruch und überspringt
      die Statusflags folgerichtig.
  - In `MediaSourceDetails.LoadNextPageAsync` läuft die Methode nach einem Abbruch weiter: `TryParse`, zweiter
    Interop-Versuch, `StateHasChanged`. Das ist harmlos, aber unnötig.

  Empfehlung:
  - Eine Erweiterung, z. B. `VideoWebPlayer/Extensions/JSRuntimeExtensions.cs`, mit
    `InvokeVoidIgnoringDisconnectAsync(...)` und `InvokeIgnoringDisconnectAsync<T>(...)` einführen. Die zweite Methode
    liefert bei Abbruch `default`.
  - Die 13 Blöcke durch Einzeiler ersetzen. Das Verhalten bleibt identisch.
  - Mit Gate 3 bestätigen, dass BL0016 die Hilfsmethode akzeptiert.
  - In `LoadNextPageAsync` nach einem Abbruch direkt zurückkehren.

### Befund 4: `VideoWebPlayer/VideoWebPlayer.csproj` und `VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` (Festlegungen aus `49f208f`)

- **Hardcodierte Werte / Wartbarkeit: eine Versionskopplung ohne gemeinsame Quelle.**
  - Ihre ganze Begründung (Kommentar Zeilen 55–62) setzt voraus, dass `System.IdentityModel.Tokens.Jwt` (Zeile 54) und
    `Microsoft.IdentityModel.Protocols.OpenIdConnect` (Zeile 63) immer dieselbe Version führen. Die beiden stehen aber
    als zwei unabhängige Literale da.
  - Hebt jemand nur `System.IdentityModel.Tokens.Jwt` an, entsteht der gerade behobene Versions-Split still wieder.
    Alle nuspec-Abhängigkeiten sind `>=`, deshalb gibt es kein NU1605/NU1608.
  - Die neue Festlegung hat kein Entfernungskriterium. Die `Microsoft.Bcl.Cryptography`-Festlegung direkt darunter hat
    eines.

  Empfehlung:
  - Eine gemeinsame Eigenschaft `<IdentityModelVersion>8.23.0</IdentityModelVersion>` in `VideoWebPlayer.csproj`
    anlegen und in beiden `PackageReference`-Einträgen verwenden.
  - Im Kommentar ergänzen: „Entfernen, sobald `Microsoft.AspNetCore.Authentication.JwtBearer` selbst
    `Microsoft.IdentityModel.Protocols.OpenIdConnect >= $(IdentityModelVersion)` verlangt.“
- **Kommentar mit projektinternem Kontextverweis und ungenauer Abhängigkeitskette** (`VideoWebPlayer.Tests.csproj`,
  Zeilen 13–32):
  - Der Kommentar begründet die elf Festlegungen mit „Keine der vier Advisories aus Schritt 1“. Nach Projektabschluss
    ist das ohne den dann entfernten Ordner `docs/projects/…` nicht mehr nachvollziehbar. Es ist dieselbe Fehlerklasse
    wie die NU1510-Kommentarverweise aus `review-code.1.md`, die derselbe Commit behoben hat.
  - Die Kette „bunit 2.15.2 zieht über Components.Forms/Web 11.0.0 die folgenden elf Pakete“ ist ungenau. Laut nuspec
    verlangt `bunit` 2.15.2 (`net11.0`) fünf der elf Pakete direkt: `Components`, `.Authorization`, `.Web`,
    `.WebAssembly` und `.WebAssembly.Authentication`.
  - Für die zwölf Festlegungen (`Microsoft.Extensions.Validation` und die elf Pakete) fehlt ein Entfernungskriterium.

  Empfehlung:
  - Statt „Schritt 1“ die Advisory-IDs nennen (GHSA-47j5-f64q-w7xc, GHSA-fq9x-gv3c-8fxr, GHSA-jhxf-6qff-p2jg,
    GHSA-rqwp-67g9-2w53).
  - Die Kette korrigieren: „direkt über bunit bzw. über dessen Abhängigkeiten“.
  - Ein Kriterium ergänzen: „Entfernen, sobald bunit für net11.0 selbst >= 11.0.1 verlangt“.

### Befund 5: `docs/projects/task/issue-398-…-microsoft-pak/paketmatrix-schritt-2.md`

- **Dokumentation, sachlich falsch bzw. lückenhaft.** Die Punkte 1–3 aus `review.md` treffen zu. Ich habe sie
  geprüft und wiederhole sie hier nicht im Einzelnen.
  - §1a Zeile 23: `Microsoft.Extensions.Validation` steht unter den direkten Paketen.
  - `msTools.Updater` fehlt als Tabellenzeile.
  - §1b Zeile 36: Für `Protocols.OpenIdConnect` sind die TFM-Assets unvollständig. Die nuspec hat zusätzlich `net6.0`,
    `net8.0` und `net472`.
  - §1c Zeile 87: Die ReportGenerator-Anhebung ist als „Patch“ bezeichnet, es ist aber eine Minor-Anhebung.
  - §3 hat keine Quellenangaben.
  - In §8 fehlen E.5–E.10.
  - Zur Code-Seite von Punkt 1 habe ich die Aussage in §8 (Zeilen 229–235) „keine Änderung an … den für Publish
    relevanten Einstellungen“ selbst gegengeprüft. Sie ist **falsch**:
    - `VideoWebPlayer/bin/Debug/net11.0/VideoWebPlayer.deps.json` von `5e45a2b` führt
      `Microsoft.IdentityModel.Protocols(.OpenIdConnect)/8.23.0`.
    - Mit der `VideoWebPlayer.csproj` von `ed599a0` löst derselbe Restore beide auf `8.19.2` auf.
    - `49f208f` ändert also die ausgelieferten Assemblys.
  - **Neu, Zeilen 177–178:** §8 nennt als Ausführungsort das rechnerlokale Verzeichnis
    `D:\Repositories\softwareschmiede\69677f54-…`. Der Abschnitt und die Commit-Nachricht von `574c582` behaupten
    zugleich, rechnerlokale Pfade seien entfernt („keine rechnerlokalen Pfade mehr“).
  - **Neu, Zeile 227:** Der belegte Linkprüfer-Aufruf `dotnet run … -- .` wertet das `.` nicht aus.
    `Program.Main` kennt nur `--root` (`tools/MarkdownLinkCheck/Program.cs:14–21`). Der Aufruf funktioniert nur, weil
    das Arbeitsverzeichnis zufällig die Wurzel ist. Die „266 files“ stammen aus dem Arbeitsverzeichnis mit lokalen,
    nicht versionierten Dateien. Ein sauberer Checkout hat 255.

  Empfehlung:
  - Die Punkte 1–3 aus `review.md` umsetzen.
  - Den Ausführungsort als „Repository-Wurzel“ angeben, ohne absoluten Pfad.
  - Den Linkprüfer wörtlich wie im Pre-Commit-Hook belegen (`-- --root . --solution VideoPlayer.sln`), mit dem
    Ergebnis aus einem sauberen Checkout.

### Befund 6: `docs/projects/task/issue-398-…-microsoft-pak/handover.md` (Abschnitt „Schritt 2“)

- **Dokumentation, inkonsistent zum Stand.** Punkt 5 aus `review.md` trifft zu und ist geprüft:
  - Zeilen 674–678 beschreiben den IdentityModel-Split noch als bestehend.
  - Die zwölf Festlegungen aus `49f208f` fehlen unter „Erledigt“.
  - `5e45a2b` fehlt unter „Außerhalb des Auftrags“ (`AGENTS.md` §7).
  - Die Verweise auf Paketmatrix §8 laufen ins Leere.
  - Zeile 545 („Stand vom“) ist nicht nachgezogen.
  - Die Neutralitätsbegründung in den Zeilen 657–668 ist falsch. `AddCascadingAuthenticationState()` steht in
    `ServiceCollectionExtensions.cs:66`, und der Revalidierungs-Provider löst das Ereignis im laufenden Circuit aus.
    Die Schlussfolgerung „keine Rückfrage nötig“ beruhte damit auf einer falschen Prämisse. Das Ergebnis
    „verhaltensneutral“ trägt trotzdem, aber aus einem anderen Grund: Der Handler rendert nur neu (bUnit-Probe aus
    Befund 1).
  - **Neu:** Die Commit-Nachricht von `b3f4503` enthält dieselbe falsche Begründung („es ist kein
    CascadingAuthenticationState eingerichtet“). Die Historie wird nicht umgeschrieben. Deshalb muss der Handover die
    Aussage ausdrücklich richtigstellen, so wie er es bei `a40ae77` schon tut.

  Empfehlung:
  - Punkt 5 aus `review.md` umsetzen.
  - Die Neutralitätsbegründung durch die tatsächliche Lage ersetzen: Revalidierung alle 30 min mit Zwangsabmeldung;
    der Handler bewertet die zwischengespeicherten Felder nicht neu; Seiten mit `[Authorize]` leitet
    `AuthorizeRouteView` (`Components/Routes.razor`) weiter.
  - Die Richtigstellung zur Commit-Nachricht `b3f4503` ergänzen.
  - Setzt die Nachbesserung Befund 1 oder 2 um, die Entscheidung dort festhalten.

### Befund 7: `docs/RELEASE_NOTES.md` (Einträge zu Schritt 2, EN Zeile 5, DE Zeile 188)

- **Dokumentation, sachlich falsch.** Punkt 4 aus `review.md` trifft zu und ist geprüft:
  - `Microsoft.IdentityModel.Protocols.OpenIdConnect` sei „pinned directly to `11.0.1` for the same reason“
    (sinngemäß auch DE). Tatsächlich steht es auf `8.23.0`, und der Grund ist Versionskonsistenz, kein Advisory.
  - Die Begründung der Verhaltensneutralität lautet „no `CascadingAuthenticationState` is configured“. Das ist falsch,
    siehe Befund 6.
  - „across 26 files“: `b3f4503` ändert 29 Dateien (`git show --name-only` zählt 29).

  Empfehlung: Punkt 4 aus `review.md` umsetzen, EN und DE gleich.

## Geprüfte Dateien

Code und Projektdateien (alle Änderungen aus `b3f4503`, `49f208f` und `5e45a2b` zeilenweise; die Dateien selbst im
nötigen Umfang, z. B. Dispose-Pfade, Lebenszyklusmethoden, Aufrufer):

- `.githooks/csproj-xmldoc-check.py`
- `VideoWebPlayer/VideoWebPlayer.csproj`
- `VideoWebPlayer.Client/VideoWebPlayer.Client.csproj`
- `VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj`
- `VideoWebPlayer/ViewModels/MediaSourceDetailsViewModel.cs`
- `VideoWebPlayer/Components/Layout/NavMenu.razor`
- `VideoWebPlayer/Components/Pages/Actors/Actors.razor`
- `VideoWebPlayer/Components/Pages/Admin/AdminIndex.razor`
- `VideoWebPlayer/Components/Pages/Admin/Backups.razor`
- `VideoWebPlayer/Components/Pages/Admin/Devices.razor`
- `VideoWebPlayer/Components/Pages/Admin/GenreAdmin.razor`
- `VideoWebPlayer/Components/Pages/Admin/MediaSources/MediaSourceAdmin.razor`
- `VideoWebPlayer/Components/Pages/Admin/MediaSources/MediaSourceAdminDetails.razor`
- `VideoWebPlayer/Components/Pages/Admin/MediaSources/MediaSourceExplorer.razor`
- `VideoWebPlayer/Components/Pages/Admin/ProgramSettings.razor`
- `VideoWebPlayer/Components/Pages/Admin/Security.razor`
- `VideoWebPlayer/Components/Pages/Admin/TVSenderAdmin.razor`
- `VideoWebPlayer/Components/Pages/Admin/Updates.razor`
- `VideoWebPlayer/Components/Pages/Admin/UserManagement.razor`
- `VideoWebPlayer/Components/Pages/Home/Home.razor`
- `VideoWebPlayer/Components/Pages/LiveTv.razor`
- `VideoWebPlayer/Components/Pages/MediaSources/MediaSourceDetails.razor`
- `VideoWebPlayer/Components/Pages/Movies/MovieCollectionDetails.razor`
- `VideoWebPlayer/Components/Pages/TV/TVShowDetails.razor`
- `VideoWebPlayer/Components/Playlists/PlaylistDetail.razor`
- `VideoWebPlayer/Components/Playlists/PlaylistsList.razor`
- `VideoWebPlayer/Components/Shared/Home/ContinueWatchingList.razor`
- `VideoWebPlayer/Components/Shared/Home/FavoritesList.razor`
- `VideoWebPlayer/Components/Shared/Home/RecentEntriesList.razor`
- `VideoWebPlayer/Components/Shared/Home/SeasonalGenreList.razor`
- `VideoWebPlayer/Components/Shared/Media/MediaBox.razor`
- `VideoWebPlayer/Components/Shared/Media/UnlockButton.razor`
- `VideoWebPlayer/Components/Shared/Media/VideoPlayer.razor`
- `tools/MarkdownLinkCheck/Program.cs`

Dokumentation (`574c582`):

- `docs/RELEASE_NOTES.md`
- `docs/projects/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak/handover.md`
  (Abschnitt „Schritt 2“)
- `docs/projects/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak/paketmatrix-schritt-2.md`
- `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-2-tfm-und-pakete/inventory/models.md`,
  `inventory/pakete.md`, `inventory/tests.md`: nur die umgewandelten Links, Linkprüfer grün

Unverändert seit `ed599a0` und in `review-code.1.md` geprüft: CI-Dateien unter `.github/`, `.gitignore`, `README.md`,
`docs/GUIDE_Installation.md`, `lib/packages/msTools.Updater.1.0.0-rc.1.nupkg`, `tools/**/*.csproj`.

Zusätzlich herangezogen (nicht im Diff):

- `VideoWebPlayer/Extensions/ServiceCollectionExtensions.cs`: Registrierungen (Zeilen 66, 74, 348) und
  JWT-Bearer-Konfiguration (Zeilen 92–124)
- `VideoWebPlayer/Components/Account/IdentityRevalidatingAuthenticationStateProvider.cs`
- `VideoWebPlayer/Components/Routes.razor`
- `.githooks/pre-commit`
- nuspec-Dateien im NuGet-Cache:
  - `microsoft.aspnetcore.authentication.jwtbearer/11.0.1`
  - `microsoft.identitymodel.protocols(.openidconnect)/8.23.0`
  - `microsoft.identitymodel.tokens/8.23.0`
  - `bunit/2.15.2`
  - `microsoft.aspnetcore.components*/11.0.0`/`11.0.1`
- `review-code.1.md`, `review.md`

## Hinweise (ohne Befund, nachgeprüft)

- **Gate 3 ist unabhängig bestätigt:**
  - Frischbau: Exit 0, 0 Fehler, 139 Warnungen. Die Codes stimmen mit dem Ausgangswert aus
    `inventory/pakete.md:138` überein.
  - Gegenprobe ohne die Codeänderungen aus `b3f4503`: wieder genau die 46 Fehler aus `review-code.1.md`.
  - Keine Unterdrückung: Im Diff `ed599a0..5e45a2b` gibt es kein `#pragma`, kein `NoWarn` und keine neue
    `WarningsNotAsErrors`-Ausnahme.
- **CS0618** ist korrekt umgesetzt:
  - `!await editContext.ValidateAsync()` hat die richtige Bindung, also `!(await …)`.
  - `SaveEditAsync` war schon `async Task`, und beide Aufrufer (`@onclick`, `EditForm OnSubmit`) verarbeiten den Task.
  - Das Rückgabe-`bool` wird wie vorher als Abbruchbedingung genutzt.
- **BL0012** ist korrekt:
  - `Security.Reload` hängt an `@onclick`, `HidePlayer` am `EventCallback OnClose`.
  - Blazor rendert danach über `IHandleEvent` ohnehin neu.
  - `OnClose` wird nirgends außerhalb eines Ereignisses aufgerufen.
- **`49f208f` ist technisch sauber:**
  - Keine Bedingungen nötig, alle Projekte haben ein einziges TFM.
  - Kein NU1605/NU1608, kein Downgrade an anderer Stelle.
  - `System.Composition*` 10.0.1 bleibt der einzige 10.x-Rest (Design-Time, wie bisher begründet).
  - Die Analyzer-Menge des Testprojekts ist unverändert. `Microsoft.AspNetCore.Components.Analyzers` war schon vorher
    aktiv, nur in `11.0.0` statt `11.0.1`. Geprüft über `ResolveLockFileAnalyzers` vor und nach `49f208f`.
- **Kein Breaking Change durch IdentityModel `8.19.2` → `8.23.0`:**
  - Die JWT-Bearer-Konfiguration nutzt einen symmetrischen Schlüssel ohne `Authority`/`MetadataAddress`. Der
    OIDC-`ConfigurationManager` wird also nicht verwendet.
  - `BearerTokenCheckAttribute` und `IAuthService` nutzen nur `JwtSecurityTokenHandler`/`TokenValidationParameters`
    aus den ohnehin schon auf `8.23.0` stehenden Paketen.
  - 188 Auth-/Token-/Pairing-Tests sind grün.
  - Die Kommentare an `Microsoft.Bcl.Cryptography` und `Protocols.OpenIdConnect` sind sachlich richtig. Die Angaben
    `>= 10.0.2` und `>= 8.19.2` sind per nuspec geprüft.
- **`5e45a2b` ist robust, nicht nur für `LinkCheckResult` gepatcht.** Geprüft mit 16 Gegenbeispielen:
  - Zehn Typdeklarationen, alle mit der neuen Fassung korrekt ohne `<returns>`-Forderung, mit der alten Fassung alle
    fälschlich mit:
    - positionaler `record`
    - generischer `record Result<T>(T Value)`
    - Attributzeile `[JsonSerializable(typeof(Foo))]` davor
    - `[property: JsonPropertyName("a")]` am Parameter
    - mehrzeilige Parameterliste
    - `readonly record struct`
    - `record class … : Bar(A)`
    - `class` mit Primärkonstruktor
    - `file sealed record` (Modifier nicht in `MODIFIER_RE`)
    - verschachtelte Generics
  - Sechs Methoden, bei denen `<returns>` weiter verlangt wird:
    - Rückgabetyp `Record`
    - Rückgabetyp `Task<IReadOnlyList<RecordType>>`
    - `T Get<T>() where T : class`
    - mehrzeilige generische Methode mit `where T : struct`
    - Parametername `classId`
    - `delegate` mit Rückgabewert
  - Über das ganze Repository (`--all`) entfallen genau 41 `<returns>`-Meldungen, alle auf Typdeklarationen (Records
    und Klassen mit Primärkonstruktor, z. B. `HomeController`, `FriendlyJobException`). Sonst ändert sich nichts.
  - Eine Testinfrastruktur für die Hooks gibt es im Repository nicht, deshalb kein Befund zum fehlenden
    Regressionstest.
  - Nebenbei: Der `--all`-Modus ist schon vorher mit rund 400 Zeilen rot. Der Pre-Commit-Hook prüft nur
    bereitgestellte Dateien, das ist vorbestehend.
- **Vorbestehend, nicht Teil dieses Schritts:** `VideoPlayer.razor` hat `public async ValueTask DisposeAsync()`, aber
  kein `@implements IAsyncDisposable`.
  - Blazor ruft die Methode deshalb nie auf. Wird der Player bei `Show == true` entfernt, laufen
    `CleanupAsync`/`_dotNetRef.Dispose()` nicht.
  - Eine Behebung würde das Verhalten ändern. Empfehlung: eigenes Issue.
- **Commit-Konventionen (`AGENTS.md` §6):**
  - Alle vier Commits laufen als Autor und Committer unter `Claude (Softwareschmiede Bot)
    <bot@softwareschmiede.local>`.
  - Die Nachrichten sind deutsch und haben `Co-Authored-By`.
  - `5e45a2b` ist als eigener Commit abgelegt und als „ausserhalb des … Auftrags“ gekennzeichnet. Im Handover fehlt er
    noch (Befund 6).
- **Ablauf:**
  - Alle Läufe fanden im Worktree `D:/rc398-iter2` statt.
  - Die bUnit-Probe lag dort nur temporär und ist gelöscht.
  - Der Worktree wurde per `git worktree remove` entfernt.
  - Im Arbeitsverzeichnis ist nur diese Datei neu. `review-code.1.md` bleibt unverändert als Archiv.
  - Nichts ist committet.
