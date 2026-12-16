# Code-Review

## Ergebnis

**Status:** Befunde vorhanden

Basisbranch: `task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak` (vorgegeben),
Merge-Base `4e9c849`, geprüfter Stand `ed599a0`. Der Selbstbericht (Paketmatrix, Handover, Commit-Nachrichten)
wurde nicht übernommen, sondern nachgestellt. Selbst ausgeführt in einem frischen, abgetrennten Worktree von
`ed599a0` ohne `bin/`/`obj/` (danach per `git worktree remove` entfernt):

- `dotnet restore` (Exit 0, keine NU-Warnung)
- Gate 3 wörtlich wie `pr-staging-ci.yml:111–112` (Exit 1)
- Markdown-Linkprüfer wie im Pre-Commit-Hook (Exit 1)
- Auswertung von `project.assets.json` aller sechs Projekte
- Prüfung der nuspec-Abhängigkeiten im NuGet-Cache und der `InternalsVisibleTo`-Einträge der IdentityModel-DLLs
- Abfrage der vier Advisories aus Schritt 1 per `gh api advisories/<id>`

Blockierend sind zwei Punkte:

1. Gate 3 (statische Analyse) scheitert mit 46 Fehlern.
2. Der Linkprüfer scheitert in jedem sauberen Checkout mit 16 toten Links. Damit blockiert der Pre-Commit-Hook jeden
   Commit eines Agenten, der nach `AGENTS.md` §3 in einem eigenen Worktree oder Klon arbeitet.

Den zweiten Punkt hat die Planprüfung (`review.md`) nicht erkannt. Sie hat den Linkprüfer im Arbeitsverzeichnis des
Implementierers laufen lassen, in dem die ignorierten Logdateien lokal liegen.

## Befunde

### Razor-Komponenten unter `VideoWebPlayer/Components/` und `VideoWebPlayer/ViewModels/MediaSourceDetailsViewModel.cs` (Gate 3, blockierend)

- **Veraltete API / neue Analysatorfehler, nicht behoben**: Der TFM-Wechsel in `VideoWebPlayer/VideoWebPlayer.csproj:3`
  macht die Pflicht-Analyse rot.
  - Befehl, im sauberen Worktree nachgestellt:
    `dotnet build VideoPlayer.sln -c Debug --no-restore -p:TreatWarningsAsErrors=true "-p:WarningsNotAsErrors=NU1903%3B…%3BBL0008"`.
    Ergebnis: **Exit 1, 46 Fehler, 139 Warnungen**.
  - Die 139 Warnungen entsprechen genau dem Ausgangswert aus `inventory/pakete.md:138`. Die 46 Fehler sind also
    vollständig neu.
  - **CS0618 (2×)**: `EditContext.Validate()` ist veraltet („Use ValidateAsync instead“). Fundstellen
    `Components/Pages/Movies/MovieCollectionDetails.razor:463` und `Components/Pages/TV/TVShowDetails.razor:553`.
  - **BL0012 (3×)**: unnötiges `StateHasChanged`. Fundstellen `Components/Pages/Admin/Security.razor:108` (`Reload`),
    `MovieCollectionDetails.razor:355` und `TVShowDetails.razor:721` (je `HidePlayer`).
  - **BL0013 (24×)**: `GetAuthenticationStateAsync` wird ohne Abo auf `AuthenticationStateChanged` aufgerufen.
    Fundstellen:
    - `Components/Layout/NavMenu.razor:127`
    - `Components/Pages/Admin/`: `AdminIndex.razor:75`, `Backups.razor:392`, `Devices.razor:195`,
      `GenreAdmin.razor:169`, `ProgramSettings.razor:169`, `Security.razor:93`, `TVSenderAdmin.razor:1277`,
      `Updates.razor:296`, `UserManagement.razor:141`
    - `Components/Pages/Admin/MediaSources/`: `MediaSourceAdmin.razor:139`, `MediaSourceAdminDetails.razor:184`,
      `MediaSourceExplorer.razor:124`
    - `Components/Pages/`: `Home/Home.razor:37`, `LiveTv.razor:260`, `Movies/MovieCollectionDetails.razor:205`,
      `TV/TVShowDetails.razor:251`
    - `Components/Playlists/`: `PlaylistDetail.razor:410`, `PlaylistsList.razor:203`
    - `Components/Shared/Home/`: `ContinueWatchingList.razor:27`, `FavoritesList.razor:20`,
      `SeasonalGenreList.razor:33`
    - `Components/Shared/Media/UnlockButton.razor:71`
    - `ViewModels/MediaSourceDetailsViewModel.cs:46`
  - **BL0016 (17×)**: Der JS-Interop-Aufruf steht nicht in `try/catch`. Fundstellen:
    - `Components/Pages/Actors/Actors.razor:180`
    - `Components/Pages/Admin/Security.razor:124`
    - `Components/Pages/LiveTv.razor:314`
    - `Components/Pages/MediaSources/MediaSourceDetails.razor`: Zeilen 60, 70, 121, 138, 139, 149, 166
    - `Components/Shared/Home/`: `ContinueWatchingList.razor:99`, `RecentEntriesList.razor:119`
    - `Components/Shared/Media/MediaBox.razor:236`
    - `Components/Shared/Media/VideoPlayer.razor`: Zeilen 202, 210, 217, 223
  - Diese Stellen sind nicht behoben. Behauptet wird das Gegenteil an drei Stellen:
    - Paketmatrix §3: „Keine … 185 Warnungen vorher wie nachher“
    - Paketmatrix §8: „Gate 3 … Exit 0, 0 Warnungen“
    - Commit-Nachricht `a40ae77`: „die statische Analyse … fehlerfrei; es waren keine Ersatz-API-Anpassungen im
      Produktivcode noetig“

  Empfehlung: Die Stellen in einem eigenen Commit „Ersatz-APIs“ beheben (Plan B.2), ohne `NoWarn`, ohne `#pragma` und
  ohne Erweiterung von `WarningsNotAsErrors`.
  - CS0618: `editContext.Validate()` durch `await editContext.ValidateAsync()` ersetzen. Die aufrufende Methode wird
    dafür `async Task`.
  - BL0012: Die drei überflüssigen `StateHasChanged()`-Aufrufe entfernen.
  - BL0013: Entweder `[CascadingParameter] Task<AuthenticationState>` verwenden, oder `AuthenticationStateChanged`
    abonnieren und in `Dispose` wieder abmelden.
  - BL0016: Die Interop-Aufrufe in `try/catch (JSDisconnectedException)` fassen, wo nötig auch
    `TaskCanceledException`. Das gilt besonders für Aufrufe in `Dispose`/`DisposeAsync`.
  - Kann eine BL0013-/BL0016-Behebung das Verhalten ändern, die Stelle vorher dem Anwender vorlegen. Die Anforderung
    verbietet sowohl Verhaltensänderung als auch Unterdrückung.
  - Danach Gate 3 in einem sauberen Worktree (oder mit `--no-incremental`) erneut ausführen. Paketmatrix §3 und §8,
    Handover und Release Notes korrigieren (ersetzen, nicht ergänzen).
  - Die falsche Aussage der Commit-Nachricht `a40ae77` im Handover ausdrücklich richtigstellen. Die Historie wird
    nicht umgeschrieben.

### `docs/features/task/…-schritt-2-tfm-und-pakete/inventory/tests.md` und `inventory/pakete.md` (Linkprüfer, blockierend)

- **Fehlerbehandlung / Konsistenz, tote Links im sauberen Checkout**: Die Links zeigen auf `test-results/*.log`.
  - Betroffen sind `tests.md`, Zeilen 24–34, 37 und 88, sowie `pakete.md:140`.
  - Die Logdateien sind über `.gitignore:93` (`*.log`) ignoriert und deshalb nicht committet.
  - In einem frischen Worktree von `ed599a0` meldet `dotnet run --project tools/MarkdownLinkCheck/... -- --root .`:
    „Markdown link check failed (16 invalid local links)“, Exit 1.
  - Grün ist der Prüfer nur im Arbeitsverzeichnis des Implementierers, in dem die ignorierten Logs lokal liegen.
  - Der Pre-Commit-Hook (`.githooks/pre-commit:66–69`) prüft das ganze Repository. Er blockiert damit jeden Commit
    eines Prüfers oder Nachfolgers, der nach `AGENTS.md` §3 in einem eigenen Worktree oder Klon arbeitet. Betroffen
    ist auch ein späterer Merge-Stand auf dem Projekt-Branch.
  - Es ist derselbe Fehlertyp, den der Implementierer auf dem Projekt-Branch schon behoben hat (`f46531c`).
  - Die Handover-Aussage „toter Markdown-Link in `inventory/tests.md` … korrigiert“ (`handover.md:657–658`) trifft
    deshalb nur auf einen einzelnen Link zu.

  Empfehlung: Die 16 Links auf nicht versionierte Logs in reine Code-Spans umwandeln, also Dateinamen ohne Link, z. B.
  `` `test-results/build-debug.log` (lokal, nicht versioniert) ``. Die Logs nicht per `git add -f` erzwingen. Danach den
  Linkprüfer in einem sauberen Worktree ausführen (Exit 0 erwartet) und das Ergebnis im Handover belegen.

### `VideoWebPlayer/VideoWebPlayer.csproj` (XML-Kommentar der Festlegung `Microsoft.Bcl.Cryptography`)

- **Fehlerhafte Begründung im Kommentar**:
  - Zeile 55 sagt „Quelle: Microsoft.IdentityModel.Tokens 8.23.0 zieht 11.0.1“.
  - Laut nuspec (`microsoft.identitymodel.tokens/8.23.0`, Gruppe `net10.0`, gilt auch für `net11.0`) verlangt Tokens
    aber `Microsoft.Bcl.Cryptography` `>= 10.0.2`. Ohne die Festlegung würde also `10.0.2` aufgelöst.
  - `10.0.2` liegt im Bereich von GHSA-jhxf-6qff-p2jg (`>= 10.0.0, <= 10.0.15`). Laut `gh api` ist auch `= 11.0.0`
    betroffen.
  - Die Festlegung ist also weiter nötig. Der Kommentar legt dagegen nahe, die Elternabhängigkeit ziehe schon eine
    gepatchte Version.

  Empfehlung: Den Kommentar sachlich korrigieren, z. B. „Transitive Festlegung wegen GHSA-jhxf-6qff-p2jg: Quelle
  System.IdentityModel.Tokens.Jwt/Microsoft.IdentityModel.Tokens 8.23.0 verlangt nur >= 10.0.2 (verwundbar);
  betroffen sind 10.0.0–10.0.15 und 11.0.0. Entfernen, sobald die Elternabhängigkeit >= 11.0.1 verlangt.“

### `VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` (XML-Kommentar der Festlegung `Microsoft.Extensions.Validation`, transitive 11.0.0-Pakete)

- **Fehlerhafte und veraltete Begründung im Kommentar**:
  - Zeile 13 nennt als Quelle „bunit 2.15.2 -> Microsoft.AspNetCore.Components.* 11.0.1“. Die nuspec von `bunit`
    2.15.2 (Gruppe `net11.0`) verlangt aber `Microsoft.AspNetCore.Components*` `11.0.0`. Die tatsächliche Kette lautet
    `Components.Web` → `Components.Forms 11.0.0` → `Microsoft.Extensions.Validation 11.0.0`.
  - Laut `gh api advisories/GHSA-rqwp-67g9-2w53` betrifft die genannte Advisory nur `Microsoft.Extensions.Validation`
    `>= 10.0.0, < 10.0.16`, nicht `11.0.0`.
  - Keine der vier Advisories aus Schritt 1 nennt `Microsoft.Extensions.Validation 11.0.0`. Unter `net11.0` trägt die
    im Kommentar genannte Begründung also nicht mehr. Die Festlegung hat jetzt nur noch den Zweck, die einheitliche
    11.0.1-Linie herzustellen.

  Empfehlung: Den Kommentar auf den tatsächlichen Zweck ändern: „Hebt die über bunit 2.15.2 → Components.Forms 11.0.0
  transitiv bezogene Version auf die einheitliche Linie 11.0.1; GHSA-rqwp-67g9-2w53 betrifft nur 10.0.0–10.0.15.“
  Alternativ die Festlegung samt Begründung in der Paketmatrix neu bewerten. Die Release Notes (siehe unten) entsprechend
  anpassen.

- **Konsistenz, elf Microsoft-Pakete auf `11.0.0` im Testprojekt**:
  - `obj/project.assets.json` des Testprojekts löst über `bunit` diese Pakete auf `11.0.0` auf:
    - `Microsoft.AspNetCore.Components` samt `.Analyzers`, `.Authorization`, `.Forms`, `.Web`, `.WebAssembly` und
      `.WebAssembly.Authentication`
    - `Microsoft.AspNetCore.Authorization` und `Microsoft.AspNetCore.Metadata`
    - `Microsoft.JSInterop` und `Microsoft.JSInterop.WebAssembly`
  - Die Restore-Framework-Referenz ist nur `Microsoft.NETCore.App`. Deshalb wird nichts gekürzt.
  - Eigene Bewertung, die in der Paketmatrix fehlt:
    - Keines der elf Pakete steht in einer der vier Advisories.
    - Zur Laufzeit hat `VideoWebPlayer.Tests.runtimeconfig.json` zusätzlich `Microsoft.AspNetCore.App`. Im
      Ausgabeordner landen deshalb nur `Microsoft.AspNetCore.Components.WebAssembly.dll`,
      `…WebAssembly.Authentication.dll` und `Microsoft.JSInterop.WebAssembly.dll` aus den 11.0.0-Paketen.
    - Die übrigen Assemblys kommen aus dem Shared Framework 11.0.x.
    - Die ausgelieferte Anwendung (`VideoWebPlayer`) enthält kein `11.0.0`-Paket.
  - Plan-Szenario 7 und Aufgabe 66 verlangen trotzdem „kein Microsoft-Paket auf 11.0.0“.

  Empfehlung: Entweder die drei tatsächlich ausgelieferten WASM-Pakete direkt auf `11.0.1` festlegen
  (`Microsoft.AspNetCore.Components.WebAssembly`, `…WebAssembly.Authentication`, `Microsoft.JSInterop.WebAssembly`),
  oder die oben belegte Bewertung (keine Advisory, nur Testprojekt, Laufzeit über Shared Framework) in Paketmatrix §7
  aufnehmen und die Abweichung vom Szenario dem Anwender vorlegen.

### `VideoWebPlayer.Client/VideoWebPlayer.Client.csproj` und `VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` (Kommentare zu den per NU1510 entfernten Einträgen)

- **Toter Verweis**: Die Kommentare in `VideoWebPlayer.Client.csproj:13–15` und `VideoWebPlayer.Tests.csproj:22–23`
  verweisen auf „handover.md Abschnitt "Fuer den Pruefer: per NU1510 entfernte Eintraege"“. Das ist aus drei Gründen
  problematisch:
  - Es fehlt der Pfad. Im Repository gibt es mehrere `handover.md`.
  - Die Überschrift ist transliteriert. Tatsächlich heißt sie „Für den Prüfer: …“.
  - Der Projektordner unter `docs/projects/` wird nach Projektabschluss entfernt. Beleg: Commit `23806fb` dieses
    Branches löscht u. a. `docs/projects/saisonlisten/handover.md`. Der Verweis zeigt dann ins Leere.

  Empfehlung: Den Kommentar so fassen, dass er ohne den Verweis verständlich ist, z. B. „Microsoft.Extensions.Logging.Abstractions
  ist ab net11.0 Teil des Shared Framework Microsoft.NETCore.App; eine PackageReference löst NU1510 aus.“ Oder den
  Kommentar ganz entfernen, weil NU1510 ein erneutes Hinzufügen ohnehin meldet.

### `tools/MarkdownLinkCheck/Program.cs` (`LinkCheckResult`)

- **Dokumentation, geringfügig**: Zeile 45 setzt `<returns>The constructed result instance.</returns>` auf die
  Typdeklaration des positionalen Records `LinkCheckResult`.
  - Ein Typ hat keinen Rückgabewert. Das Tag ist für den Compiler bedeutungslos.
  - Es steht dort nur, weil die Heuristik `get_return_type` in `.githooks/csproj-xmldoc-check.py:242–255` das
    Schlüsselwort `record` als Rückgabetyp deutet. Sie verlangt deshalb `<returns>`.

  Empfehlung: In einem eigenen Commit außerhalb des Auftrags `get_return_type`/`is_non_void_return` so korrigieren,
  dass Typdeklarationen (`record`, `class`, `struct`, `interface`) übersprungen werden. Danach das `<returns>`-Tag
  entfernen. Alternativ den Workaround im Handover unter „Außerhalb des Auftrags“ nennen.

### `docs/projects/task/issue-398-…-microsoft-pak/paketmatrix-schritt-2.md`

- **Fehlerhafte Begründung zur IdentityModel-Versionsmischung**:
  - §10 (Zeilen 194–196) begründet den Split `Protocols`/`Protocols.OpenIdConnect` 8.19.2 gegenüber den übrigen
    IdentityModel-Paketen auf 8.23.0 mit „getrennte Assemblies ohne gegenseitige Bindung“. Das ist sachlich falsch.
  - Die nuspec von `Microsoft.IdentityModel.Protocols.OpenIdConnect 8.19.2` hängt von `System.IdentityModel.Tokens.Jwt`
    und `Microsoft.IdentityModel.Protocols` (8.19.2) ab, Letzteres von `Microsoft.IdentityModel.Tokens`.
  - `Microsoft.IdentityModel.Tokens.dll` 8.23.0 gewährt `InternalsVisibleTo` an `Microsoft.IdentityModel.Protocols`
    und `Microsoft.IdentityModel.Protocols.OpenIdConnect`. `Microsoft.IdentityModel.Logging.dll` 8.23.0 gewährt es an
    `Protocols`.
  - Die 8.19.2-Assemblys können also interne APIs der 8.23.0-Assemblys nutzen. Gemischte Versionen können zur
    Laufzeit `MissingMethodException`/`TypeLoadException` auslösen, und zwar auf den JWT-Bearer-/OIDC-Pfaden.
  - Die Planregel (Designentscheidung `System.IdentityModel.Tokens.Jwt`) verlangt deshalb gleiche Versionen. Dass der
    Split schon vorher bestand, hebt diese Regel nicht auf.

  Empfehlung: Angleichen, z. B. durch eine direkte `PackageReference` `Microsoft.IdentityModel.Protocols.OpenIdConnect`
  `8.23.0` in `VideoWebPlayer.csproj`, die `Protocols 8.23.0` nach sich zieht. Danach `dotnet list package
  --include-transitive` belegen und die JWT-/Auth-Tests in beiden Lanes laufen lassen. Ist das nicht gewollt, die
  Abweichung vom Anwender bestätigen lassen und die falsche Begründung in §10 ersetzen.

- **Falsche bzw. nicht nachprüfbare Laufnachweise**:
  - §3 und §8 nennen „185 Warnungen vorher wie nachher“ bzw. „Gate 3 … Release-Build … Exit 0, 0 Warnungen“. Der
    Ausgangswert ist aber 139 (`inventory/pakete.md:138`). Die CI läuft Gate 3 in Debug, nicht in Release. Der Beleg
    war ein inkrementeller Leerlauf.
  - §1 Zeile 23 führt `System.IdentityModel.Tokens.Jwt` als „(transitiv, gepinnt)“, obwohl es eine direkte Referenz
    ist (`VideoWebPlayer.csproj:54`).
  - §4 zitiert die EF-Meldung verkürzt („No changes have been made to the model.“). Exit-Code und Paketversion fehlen.
  - Als dauerhafte Rohbelege nennt das Dokument rechnerlokale Pfade (`D:/scratch398/...`, Zeilen 89, 106, 122, 191).
    Die kann kein anderer Agent nachprüfen.

  Empfehlung: §3/§8 nach Behebung von Gate 3 mit den echten Werten neu schreiben (Befehl, Konfiguration, Exit-Code,
  Fehler-/Warnungszahl). §1 korrigieren. Rechnerlokale Pfade durch die maßgeblichen Zahlen und Auszüge im Dokument
  selbst ersetzen oder ausdrücklich als „nur lokal, nicht nachprüfbar“ kennzeichnen. Die von `review.md` genannten
  fehlenden Tabellenzeilen und Laufnachweise ebenfalls nachtragen.

### `docs/projects/task/issue-398-…-microsoft-pak/handover.md` (Abschnitt „Schritt 2“)

- **Änderung außerhalb des Auftrags nicht korrekt dokumentiert (`AGENTS.md` §7)**:
  - Commit `23806fb` („chore: verwaiste Feature-Ordner abgeschlossener Projekte aus Git entfernt“) liegt auf diesem
    Schritt-Branch. Er löscht 261 Dateien mit 43.236 Zeilen aus fremden, abgeschlossenen Projekten. `git branch
    --contains` zeigt ihn nur auf dem Schritt-Branch.
  - Das Handover (Zeilen 667–681, geschrieben in `ed599a0` nach `23806fb`) behauptet das Gegenteil: „Bewusst nicht
    angefasst (nicht wiederhergestellt, nicht committet); der Anwender bereinigt das separat in einem eigenen Commit.“
  - Unter „Außerhalb des Auftrags“ fehlt der Commit. Mit dem Merge des Schritts landen diese Löschungen ungeprüft auf
    dem Projekt-Branch.

  Empfehlung: `23806fb` unter „Außerhalb des Auftrags“ mit Hash, Umfang und Entscheider (Anwender?) aufführen und den
  widersprechenden Satz streichen. Den Anwender entscheiden lassen, ob die Bereinigung mit diesem Schritt oder getrennt
  (eigener Branch/PR) auf den Projekt-Branch soll.

- **Sachliche Fehler**:
  - Die NU1510-Tabelle (Zeilen 556–558) nennt als Lieferant „`Microsoft.AspNetCore.App` 11.0.1“. `VideoWebPlayer.Client`
    und `VideoWebPlayer.Tests` haben als Restore-Framework-Referenz aber nur `Microsoft.NETCore.App`. Beide DLLs liegen
    in `shared/Microsoft.NETCore.App/11.0.1/` und werden von dort gestellt.
  - Unter „Erledigt“ (Zeile 580) steht noch „`msTools.Backup` → `2.0.0-RC.1`“. Das widerspricht der
    Anwenderentscheidung und dem Code (`1.1.0-RC.4`).
  - Unter „Erledigt“ (Zeilen 603–611) heißt es „statische Prüfung (Gate 3) … durchgeführt“, ohne den Fehlschlag zu
    nennen.

  Empfehlung: Die Spalte „liefert jetzt“ auf `Microsoft.NETCore.App 11.0.1 (Shared Framework)` korrigieren. Den
  Backup-Eintrag auf „unverändert `1.1.0-RC.4` (Anwenderentscheidung)“ ändern. Die Gate-3-Aussage nach der Behebung
  durch den echten Lauf ersetzen.

### `docs/RELEASE_NOTES.md` (Einträge Schritt 2, EN Zeile 5, DE Zeile 188)

- **Ungenaue Sicherheitsaussage und fehlende Angaben**:
  - Beide Einträge begründen `11.0.1` für die Festlegungen pauschal mit „the earliest patched 11.0.x line per the
    relevant advisories (`11.0.0` is vulnerable)“.
  - Das gilt für `Microsoft.Bcl.Cryptography` (GHSA-jhxf-6qff-p2jg nennt `= 11.0.0`) und für die Identity-Pakete
    (GHSA-47j5-f64q-w7xc, GHSA-fq9x-gv3c-8fxr). Für `Microsoft.Extensions.Validation` gilt es nicht: GHSA-rqwp-67g9-2w53
    betrifft nur 10.0.0–10.0.15.
  - Es fehlt, dass die self-contained Pakete jetzt die .NET-/ASP.NET-Core-Laufzeit `11.0.1` mitliefern. Bisher war es
    `10.0.16`. Der Eintrag zu Schritt 1 nennt diesen Wechsel ausdrücklich.
  - Es fehlt auch, dass Entwickler die .NET-10-Laufzeit nicht mehr brauchen. Genannt ist nur die CI.
  - Nach Behebung von Gate 3 stimmt „Application behavior is unchanged“ nur noch, wenn die BL0013-/BL0016-Anpassungen
    nachweislich verhaltensneutral sind.

  Empfehlung: Die Advisory-Aussage auf die tatsächlich betroffenen Pakete beschränken. Die ausgelieferte Laufzeit
  `11.0.1` (win-x64/linux-x64) und den Wegfall der .NET-10-Laufzeit für Entwickler ergänzen, EN und DE gleich. Die
  Ersatz-APIs aus der Gate-3-Behebung nachtragen.

## Geprüfte Dateien

Code, Projektdateien und CI:

- `.github/actions/build-and-package/action.yml`
- `.github/workflows/pr-staging-ci.yml`
- `.github/workflows/release.yml`
- `.github/workflows/security-scan.yml`
- `.github/workflows/staging-ci.yml`
- `.gitignore`
- `VideoWebPlayer/VideoWebPlayer.csproj`
- `VideoWebPlayer.Client/VideoWebPlayer.Client.csproj`
- `VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj`
- `tools/MarkdownLinkCheck/MarkdownLinkCheck.csproj`
- `tools/MarkdownLinkCheck/Program.cs`
- `tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj`
- `tools/SecretScan/SecretScan.csproj`
- `lib/packages/msTools.Updater.1.0.0-rc.1.nupkg`: Inhalt per nuspec geprüft (`lib/net11.0`, MIT, Abhängigkeiten
  11.0.1, Repository-Commit `cb0b111`)

Dokumentation:

- `README.md`
- `docs/GUIDE_Installation.md`
- `docs/RELEASE_NOTES.md`
- `docs/projects/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak/handover.md`
- `docs/projects/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak/paketmatrix-schritt-2.md`

Lifecycle-Artefakte unter `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-2-tfm-und-pakete/`:

- `../issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-2-tfm-und-pakete-tasks.md`
  (committeter Stand)
- `requirement.md`
- `plan.md`
- `plan-check.md`
- `inventory.md`
- `inventory/ci.md`
- `inventory/logic.md`
- `inventory/models.md`
- `inventory/pakete.md`
- `inventory/tests.md`
- `inventory/test-results/env.txt`
- `inventory/test-results/outdated-packages.txt` und `vulnerable-packages.txt`: nur auf Zweck und Inhalt geprüft
- `inventory/test-results/test-results-regular.trx` und `test-results-os-interface.trx`: generierte Rohdaten, nur auf
  Zweck geprüft, nicht zeilenweise

Zusätzlich herangezogen (nicht im Diff):

- `.githooks/pre-commit`
- `.githooks/csproj-xmldoc-check.py`
- `global.json`
- `VideoPlayer.sln`
- `tools/SecretScan/Program.cs`: nur `internal` Typen, daher kein CS1591-Risiko durch die neue Dokumentationspflicht

## Hinweise (ohne Befund, nachgeprüft)

- **Keine Unterdrückung:** In keiner `.csproj` kam ein `NoWarn`, `#pragma` oder `WarningsNotAsErrors` dazu. Die
  `WarningsNotAsErrors`-Liste in `pr-staging-ci.yml:112` und `staging-ci.yml` ist unverändert. Die drei NU1510-Fälle
  wurden entfernt, nicht unterdrückt. Ein Restore ohne die Einträge meldet keine NU-Warnung.
- **CI-YAML:** Alle Änderungen sind korrekt.
  - 9× `dotnet-version: 11.0.x` einzeilig
  - Schrittnamen einheitlich
  - Übergangskommentare entfernt
  - Playwright-Pfad `net11.0` in beiden Workflows identisch
  - ReportGenerator `5.6.3` in beiden Workflows, ohne Roll-Forward-Variable
  - In `git grep` (ohne `docs/features`, `docs/projects` und ältere Release Notes) kein Rest von `net10`/`10.0.x`,
    auch nicht in `scripts/` und `.githooks/`
- **Lokale Paketquelle:** Die alte `msTools.Updater.0.11.0-rc.6.nupkg` ist entfernt und wird nirgends mehr
  referenziert. `msTools.Backup.1.1.0-RC.4.nupkg` ist unverändert.
- **Aufgelöster Graph der ausgelieferten Anwendung:** Er enthält kein `Microsoft.*` der Linie 10.0.x und kein
  `11.0.0`. Einziger Rest ist `System.Composition*` 10.0.1, Design-Time über `EntityFrameworkCore.Design` mit
  `PrivateAssets=all`.
- **Commit-Konventionen (`AGENTS.md` §6):** Sie sind eingehalten. Autor und Committer sind `Claude (Softwareschmiede
  Bot) <bot@softwareschmiede.local>`, die Nachrichten deutsch, mit `Co-Authored-By`. Der Fix außerhalb des Auftrags
  `b34a2ef` steht korrekt in einem eigenen Commit. Kleinere Ungenauigkeiten in Commit-Nachrichten sind oben bei Gate 3
  genannt (`a40ae77`).
- **Ablauf:** Die Prüfung lief in einem eigenen, danach entfernten Worktree (`D:/rc398`). Im Arbeitsverzeichnis wurden
  außer dieser Datei keine Dateien geändert. Gate-3-Log zur Nachprüfung (nur lokal):
  `C:\Users\Martin\AppData\Local\Temp\claude\s\006807547282\scratchpad\rc-gate3.log`.
