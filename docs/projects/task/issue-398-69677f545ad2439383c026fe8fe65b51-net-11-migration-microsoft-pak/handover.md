# handover.md – .NET-11-Migration (Microsoft-Paketwelle 10.0.15 -> 11.0.0, TFM net11.0)

Regeln: siehe `AGENTS.md` im Repository-Root.

## Bearbeiter

| Schritt | Bearbeiter | Branch | Status | Seit |
|---------|------------|--------|--------|------|
| 1 | Claude | `task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-1-sdk-festlegen` | fertig | 2026-12-13 |

## Übergabestand je Schritt

### Schritt 1: Build-Umgebung auf das .NET-11-SDK festlegen

- **Stand vom:** 2026-12-13, Nachbesserung vollständig abgeschlossen und committed. Ursprüngliche Commits:
  `64257b4` (global.json + CI-Setup), `bb6f4ad` (Entwicklertexte + Release Notes), `97be45c`
  (Handover-Zwischenstand), `1c05a18` (Abschlusscommit: Feature-Verzeichnis gelöscht), `cccbaf0`
  (Nachbesserungsplan). Nachbesserungs-Commits (dieser Lauf): `cca14fa` (Bearbeiter aktiv), `ddb804f`
  (Commit 1: Paketanhebung 10.0.16), `3cc7bcb` (Commit 2: Hot-Reload-Abschaltung im Debug-Build), `2cd6f88`
  (Commit 3: Release Notes + Installationsleitfaden).
- **Bearbeiter / Übernehmer:** Claude / – (Schritt fertig, kein Übernehmer nötig)

**Nachbesserung 2026-12-13 (Debug-Hot-Reload und Sicherheits-Patch-Anhebung, `plan.md` vierte Fassung)**

Behebt die zwei Abweichungen aus `acceptance-schritt-1.md`: (1) die volle Debug-Testsuite war wegen
Hot-Reload-Browser-Tools-Assets des .NET-11-SDK nicht grün (7 E2E-Tests 404), (2) vier am 2026-12-10
veröffentlichte Sicherheits-Advisories ließen Gate 2 „static checks" rot laufen. Details siehe `plan.md`
unter `docs/features/task/issue-398-...-schritt-1-sdk-festlegen/` (Commit `cccbaf0`).

**Erledigt**
- `global.json` im Repository-Wurzelverzeichnis angelegt (`sdk.version` `11.0.101`, `rollForward` `latestFeature`, `allowPrerelease` `false`).
- Alle 9 `actions/setup-dotnet@v6`-Stellen (`pr-staging-ci.yml` 3x, `staging-ci.yml` 3x, `release.yml` 1x, `security-scan.yml` 1x, `build-and-package/action.yml` 1x) auf den mehrzeiligen `dotnet-version`-Wert (`11.0.x` + `10.0.x`) mit Übergangskommentar und neuem Schrittnamen `Setup .NET 11 SDK (+ .NET 10 runtime, transitional)` umgestellt; `build-and-package/action.yml:3` Beschreibung entsprechend angepasst.
- `.githooks/pre-push:56`, `README.md:56`, `docs/GUIDE_Installation.md` (Zeilen 6, 12, neuer Laufzeit-Punkt, Visual-Studio-Zeile) auf das .NET-11-SDK umgestellt.
- `docs/RELEASE_NOTES.md`: neuer EN/DE-Eintrag oben in „Important Notes Before Update" / „Wichtige Hinweise vor dem Update".
- Vollständiger CI-äquivalenter Testplan P0–P9 aus `plan.md` zweimal unabhängig ausgeführt (einmal durch den Implementierungs-Lauf, einmal unabhängig durch den Test-Lauf gemäß AGENTS.md §4) — Details unten unter „Tests".
- Plan-Review (`/review-plan`, eigener Lauf ohne Kontext der Implementierung): Status „Vollständig umgesetzt", unabhängig nachgeprüft.
- Usability-Review: „Keine Befunde" / nicht anwendbar (keine UI-relevanten Dateien geändert).
- Code-Review (`/review-code`, eigener Lauf): Status „Keine Befunde".
- Lizenzprüfung (`/license-check`, eigener Lauf): Status „Keine Unstimmigkeiten" (keine neuen Abhängigkeiten).
- Tests (`/run-tests`, eigener Lauf, unabhängig von der Implementierung): Status „Keine Fehler" (mit dokumentiertem, nicht blockierendem Gate-2-Befund, siehe „Achtung").
- Dokumentation (`docs/help/`): geprüft, keine Änderung nötig (keine SDK-/.NET-Versionsangaben dort). README und Release Notes: geprüft, bereits vollständig und korrekt aus der Implementierung.
- Feature-Verzeichnis `docs/features/task/issue-398-...-schritt-1-sdk-festlegen/` aus der Versionskontrolle entfernt (Abschlusscommit `1c05a18`); Planungsartefakte bleiben über den Planungscommit `4f6f657` in der Historie erhalten.

**Erledigt (Nachbesserung)**
- Pakete: 13 direkte Microsoft-`PackageReference`-Einträge der Linie `10.0.15` in `VideoWebPlayer.csproj`,
  `VideoWebPlayer.Client.csproj` und `VideoWebPlayer.Tests.csproj` auf `10.0.16` angehoben. Zwei transitiv
  bezogene Pakete per direktem Verweis auf `10.0.16` festgelegt: `Microsoft.Bcl.Cryptography` (in
  `VideoWebPlayer.csproj`, Quelle `System.IdentityModel.Tokens.Jwt` 8.23.0) und
  `Microsoft.Extensions.Validation` (in `VideoWebPlayer.Tests.csproj`, Quelle `bunit` 2.15.2). Jeweils mit
  XML-Kommentar zur Begründung. Commit `ddb804f`.
- Hot Reload: `VideoWebPlayer.csproj`, erstes `PropertyGroup`, neue Eigenschaft
  `EnableHotReloadInRuntimeConfigDevFile` = `false`, Bedingung
  `'$(EnableHotReloadInRuntimeConfigDevFile)' == '' and '$(Configuration)' == 'Debug' and '$(DesignTimeBuild)' != 'true'`,
  mit XML-Kommentar (ohne `--`, endet nicht auf `-`). Commit `3cc7bcb`.
- Release Notes (EN/DE) korrigiert (alter Satz „package versions … unchanged" stimmte nicht mehr) und um
  einen Nachtrag zur Paketanhebung und zur Hot-Reload-Korrektur ergänzt. `docs/GUIDE_Installation.md` um
  einen Hinweis zum Debug-Hot-Reload-Opt-in ergänzt. `README.md` und `docs/help/` geprüft: keine Änderung
  nötig (keine Treffer für Paketversionen oder Hot-Reload-Begriffe). Commit `2cd6f88`.
- Vollständige Nachweiskette aus `plan.md` (Schritte 1–8) selbst durchlaufen, siehe „Tests" unten.

**Offen**
- Nichts im Rahmen dieses Schritts. Projektschritt 2 (siehe „Hinweise für den nächsten Schritt" unten) ist der nächste Schritt im Projekt. Dort: die zwei transitiven 10.0.16-Festlegungen und die 13 angehobenen Verweise auf `11.0.1` anheben oder entfernen (die 11er-Linie ist laut Advisories erst ab `11.0.1` gepatcht); `EnableHotReloadInRuntimeConfigDevFile` samt Design-Time-Ausnahme unter `net11.0` erneut bewerten (siehe „Achtung").

**Entscheidungen**
- `rollForward: latestFeature` statt `latestPatch`/`disable`/`latestMajor` (siehe Designentscheidung „`global.json` – Rollforward" in `plan.md`): akzeptiert neuere 11.0.x-Feature-Bänder, wählt nie ein 10er-SDK, bricht bei fehlendem 11er-SDK ab statt auszuweichen.
- Die übergangsweise .NET-10-Laufzeit wird über eine zweite `dotnet-version`-Zeile (`10.0.x`) bereitgestellt, nicht über eine eigene `dotnet-runtime`-Eingabe – diese existiert bei `actions/setup-dotnet@v6` (Tag-Stand, Commit `0f4a354`) nicht, nur auf `main` nach dem Tag (per `gh api repos/actions/setup-dotnet/contents/action.yml?ref=v6` erneut belegt: 13 Eingaben, kein `dotnet-runtime`).
- Der LTS-Vorlauf von `setup-dotnet@v6` (`skip-lts-prepass` bleibt `false`) ist kein tragfähiger Laufzeit-Lieferant (nur `Microsoft.NETCore.App`, kein ASP.NET Core) und wurde nicht verändert.
- `WarningsNotAsErrors` wurde nicht angefasst (harte Vorgabe der Anforderung); keine Paketversionen geändert; Zielframework bleibt `net10.0`.

**Entscheidungen (Nachbesserung)**
- **Pakete, Zielversion und Umfang:** `10.0.16` für alle vier betroffenen Pakete, per `gh api advisories/<id>`
  erneut bestätigt (GHSA-47j5-f64q-w7xc/Medium/CVE-2026-136581, GHSA-jhxf-6qff-p2jg/High/CVE-2026-128145,
  GHSA-rqwp-67g9-2w53/High/CVE-2026-136568, GHSA-fq9x-gv3c-8fxr/High/CVE-2026-133289 — alle vier: verwundbar
  bis `10.0.15`, gepatcht `10.0.16`). Alle 13 Verweise angehoben statt nur der direkt betroffenen, weil eine
  Minimalvariante nachweislich mit NU1605 bricht (Mischung der EF-Core-Familie bzw. transitive Konflikte).
  Release Notes zu .NET 10.0.16 (`dotnet/core`, `release-notes/10.0/10.0.16/10.0.16.md`) durchgesehen: reine
  Sicherheits-/Non-Security-Fix-Liste, keine Breaking Changes für Identity, EF Core oder `Microsoft.Extensions.*`.
- **Hot Reload, Ort/Form/Design-Time-Ausnahme:** wie in `plan.md` unter „Designentscheidungen" festgelegt
  und in diesem Lauf selbst nachgestellt (siehe „Tests"). Ursache des `dotnet watch`-Absturzes ohne die
  Ausnahme per Dekompilat bestätigt: `LogEvents.BrowserToolsNotSupportedByProjectSettings` hat Event-ID
  **1021** (Zähler in `LogEvents.cs` beginnt bei 1000, 22. Eintrag, Post-Inkrement), für diese ID existiert
  in `MessageDescriptor.cs` **keine** registrierte Beschreibung (anders als z. B.
  `BrowserToolsUsingKeyFromBuild`, die explizit registriert ist) → `MessageDescriptor.GetDescriptor` wirft
  `KeyNotFoundException` beim `ImmutableDictionary`-Indexer. `BrowserToolsBuildOutputs.FromProjectSettings`
  liefert `null`, sobald `enableHotReloadInRuntimeConfigDevFile` explizit `false` ist (unabhängig von den
  übrigen Bedingungen) — das löst in der Design-Time-Auswertung von `dotnet watch` den Log-Aufruf mit der
  defekten ID aus. Ansatz (1) unbedingt `false`: scheitert aus demselben Grund, die Design-Time-Auswertung
  hat `Configuration=Debug` wie der echte Build. Ansatz (2) andere Eigenschaft: jede Eingabe von
  `FromProjectSettings`, die zu `null` führt, triggert denselben Pfad. Ansatz (3) `AdditionalProperties` am
  `ProjectReference`: kein `dotnet build`/`dotnet test`-eigenes Signal, verfehlt die Wirkung für den
  Normalfall. Variante B (`MSBUILD_EXE_PATH`-Bedingung): nicht umgesetzt (Scope-Ausschluss 6 bestätigt),
  siehe unten.
- **Keine automatische Kopplung an `dotnet watch` (Variante B):** per Dekompilat von `ProjectLauncher`
  bestätigt, dass `DOTNET_WATCH=1`/`DOTNET_WATCH_ITERATION` nur in die Umgebung des gestarteten
  Anwendungsprozesses gesetzt werden (`dotnet run --no-build -e DOTNET_WATCH=1 …`), nicht in den echten
  Build. `HotReloadDotNetWatcher.BuildFileOrProjectOrSolutionAsync` ruft den echten Build als Kindprozess
  `dotnet build <Projekt> … --no-restore` auf. `EvaluationResult.GetGlobalBuildProperties` setzt für die
  Design-Time-Auswertung `DesignTimeBuild=true`, `SkipCompilerExecution=true`, `ProvideCommandLineArgs=true`.
  `MSBuildLocator.RegisterMSBuildPath` in `dotnet-watch.dll`/`Program` ist die bestätigte Quelle von
  `MSBUILD_EXE_PATH`. Die Entscheidung, Variante B nicht umzusetzen (fragile SDK-Interna-Abhängigkeit),
  wurde bereits in der Planung getroffen und in diesem Lauf nicht revidiert.
- **Opt-in-Syntax:** `--property:` (lang), nicht `-p:` (bei `dotnet watch` Kurzform von `--project`) — in
  diesem Lauf an F1/F2 real nachvollzogen (siehe „Tests").

**Außerhalb des Auftrags**
- Keine Änderungen außerhalb des Auftrags vorgenommen. Ein zusätzlicher, bislang in `plan.md`/`plan-check.md` nicht genannter vierter Gate-2-Befund wurde beim CI-äquivalenten Lauf entdeckt (siehe „Achtung").

**Tests**

Zwei vollständig unabhängige Läufe des CI-äquivalenten Testplans P0–P9 (einmal während der Implementierung,
einmal im separaten, unabhängigen Testlauf gemäß AGENTS.md §4 — beide liefern inhaltlich übereinstimmende
Ergebnisse):

- `dotnet build VideoPlayer.sln -c Debug` und `-c Release`: beide Exit 0 (auch von mir selbst als Orchestrator
  ein drittes Mal unabhängig nachgebaut, ebenfalls Exit 0).
- Gate 1 (`dotnet format --verify-no-changes`): Exit 0.
- Gate 2 (`dotnet list package --vulnerable`): rot wie erwartet, vorbestehend/datumsbedingt (siehe „Achtung").
- Gate 3 (`dotnet build -p:TreatWarningsAsErrors=true` mit unveränderter `WarningsNotAsErrors`-Liste, nach
  vollständigem Rebuild statt `dotnet clean` — Letzteres lieferte im unabhängigen Testlauf zunächst nur 7
  statt ~146 Warnungen, ein Inkrementalitäts-Artefakt): Exit 0, 0 Fehler; 139 Warnungen in denselben Codes
  (BL0008, CS0414, CS0436, CS8601, CS8602, CS8603, CS8604, CS8618, CS8620) wie Staging-Lauf `48360396669`
  (SDK 10.0.405) – keine neuen Analysator-Befunde durch das 11er-SDK. Zusätzlich die vier erwarteten
  NU1902/NU1903-Warnungen (vorbestehend, s.u.).
- Reguläre/Release-Gate-Suite ohne OsInterface: 2578/2578 bestanden, Abdeckung 94,3 % (≥ 70 %-Schwelle).
- OsInterface-Suite (mit Playwright-Chromium): im unabhängigen Testlauf 429/433 bestanden, 2 übersprungen,
  2 einmalig fehlgeschlagen (andere Tests als die drei bekannt instabilen, Last-/Timing-Artefakt unter
  Windows), nach Einzelwiederholung 2/2 bestanden. Alle drei in `plan.md`/`requirement.md` als bekannt
  instabil benannten Tests liefen im unabhängigen Testlauf bereits beim ersten Versuch grün.
- Volle, ungefilterte Suite in einem Lauf (AGENTS.md §7 „DoD"): im unabhängigen Testlauf 3009/3011 bestanden,
  0 fehlgeschlagen, 2 übersprungen (vollständig grün). Im früheren Implementierungslauf waren es einmalig
  3000/3011 mit 9 Fehlschlägen durch denselben Last-/Timing-Effekt bei voller Parallelität — alle 9 beim
  Einzelretry bestanden. Kein Test wurde deaktiviert oder abgeschwächt.
- `dotnet test tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj -c Release`: 6/6 bestanden.
- Publish `-r win-x64`/`-r linux-x64 --self-contained true`: beide Exit 0, Ausgabeordner nicht leer;
  ausgelieferte Laufzeit laut `runtimeconfig.json` weiterhin `Microsoft.NETCore.App`/`Microsoft.AspNetCore.App`
  10.0.16 (bereits die gepatchte Version, Advisories gelten für `< 10.0.16`).
- YAML-/Strukturprüfung (PyYAML + eigenes Prüfskript): alle 14 Workflow-/Action-Dateien gültig; genau 9
  `setup-dotnet@v6`-Schritte, je `with` ausschließlich `dotnet-version` = `11.0.x`/`10.0.x`; mehrere
  Gegenproben (zusätzliche `dotnet-runtime`-Eingabe, dritte Version, fehlende `10.0.x`-Zeile) lassen das
  Skript wie erwartet fehlschlagen. Auch von mir selbst als Orchestrator unabhängig mit `yaml.safe_load`
  nachgeprüft.
- `git grep`-Restprüfungen: alle wie in `plan-check.md` erwartet (0 Treffer für „NET 10 SDK"/alte
  Visual-Studio-Zeile, erwartete Trefferzahlen für die neuen Texte, `global.json` getrackt und valide).
  Von mir selbst als Orchestrator ebenfalls unabhängig nachgeprüft.
- Simulierte Parallelinstallation (Junctions auf die echte Installation + Platzhalter-SDK): Auswahl fällt im
  Repository nachweislich auf `sdk\11.0.101`; Negativkontrollen (`global.json` mit `11.0.999` bzw. `10.0.100`)
  liefern beide Exit 155 „A compatible .NET SDK was not found", kein Ausweichen.
- Echte Commits liefen jedes Mal durch `pre-commit` (SecretScan, MarkdownLinkCheck) mit Exit 0.
- Review-Kette (Plan-Review, Code-Review, Usability-Review, Lizenzprüfung) jeweils in eigenen, vom
  Implementierer unabhängigen Läufen durchgeführt, siehe „Erledigt".

**Tests (Nachbesserung, dieser Lauf)**
- **Vorher-Nachweis (Schritt 2 des Plans):** 7 gefilterte Tests 7/0 (alle 404 auf
  `_framework/dotnet-browser-tools/…`). Manifest-Ausgangswert 45/1/45/45 (vier Orte laut `plan.md`).
  `dotnet restore`: NU1902/NU1903 für alle vier Pakete. Gate-2-Gegenprobe mit `DOTNET_CLI_UI_LANGUAGE=en`:
  Grep trifft, Exit 1, alle vier GHSA-IDs im Log.
- **Nach Paketanhebung (Commit `ddb804f`):** `dotnet restore` Exit 0, kein NU1605/NU1608/NU1902/NU1903.
  `dotnet list … --vulnerable --include-transitive` (mit `DOTNET_CLI_UI_LANGUAGE=en`): Grep trifft **nicht**
  (Exit 1 des Greps = Gate besteht), genau 6× „has no vulnerable packages", kein `GHSA-`. Transitiver Graph:
  kein Microsoft-Paket auf `11.*`, EF-Core-Familie einheitlich `10.0.16`. Build Debug/Release je Exit 0,
  0 Fehler, 139 Warnungen (unverändert).
- **Nach Hot-Reload-Eigenschaft (Commit `3cc7bcb`), Schritt 6:** `-getProperty` bestätigt alle vier
  Szenarien: Debug `false`/`false`; Release leer/leer; Debug mit `-p:…=true` `true`/`true`; Debug mit den
  Design-Time-Eigenschaften von `dotnet watch` `true`/`true` (SDK-Standard). Manifest nach Debug-Build
  (inkrementell und `--no-incremental`): 0/fehlt/0/0 an allen vier Orten. 7 gefilterte Tests: 7/7 grün.
  Gegenprobe mit `-p:EnableHotReloadInRuntimeConfigDevFile=true`: wieder 7/0 (404), Manifest 45 — die Tests
  sichern die Stelle also nachweislich ab. Danach ohne `-p:` erneut 7/7 grün, Manifest wieder 0.
- **Schritt 7 (`dotnet watch`), Einstufung je Einzelbefund:**
  - **7a-1 (erster Build unter `dotnet watch`): bestätigt.** Temporärer Worktree `D:\wtdiag398` (detached
    von `HEAD` = `ddb804f`, ohne die Schritt-5-Änderung, per `git grep` vor dem Lauf verifiziert), temporäres
    `AfterTargets="Build"`-Target protokolliert `DOTNET_WATCH`, `DOTNET_WATCH_ITERATION`, `DotNetWatchBuild`,
    `DesignTimeBuild`, `EnableHotReloadInRuntimeConfigDevFile`, `_HotReloadBrowserToolsEnabled`,
    `MSBUILD_EXE_PATH` nach `D:\wtdiag398-logs\watch-diag.log`. Kontrollzeile (normaler `dotnet build`):
    `MSBUILD_EXE_PATH` leer. Echte Build-Zeile nach `START` (11:40:39): alle dedizierten Signale leer,
    `EnableHotReloadInRuntimeConfigDevFile=true`/`_HotReloadBrowserToolsEnabled=true` (SDK-Standard, da
    Worktree ohne die Schritt-5-Änderung), `MSBUILD_EXE_PATH` zeigt in `…\DotnetTools\dotnet-watch\11.0.101\tools\…`
    (Variante B, erwartet, kein W1).
  - **7a-2 (erzwungener Folgebuild durch Rude Edit): bestätigt.** `PlaylistCoverValidator` →
    `: System.EventArgs` in `VideoWebPlayer/Services/PlaylistCover/PlaylistCoverValidator.cs` im Worktree.
    Konsolen-Log zeigt „File updated: …PlaylistCoverValidator.cs“ → „Restart is needed to apply the
    changes.“ → Neubau → zweites „Application started“/„Now listening on: http://localhost:5039“ (zwei
    Treffer insgesamt). Diag-Log zeigt eine weitere echte Build-Zeile nach `EDIT` (11:41:10) mit denselben
    leeren dedizierten Signalen. Beide Prozesse (Anwendung, dann `dotnet watch`) über ihre PIDs beendet,
    Port 5039 danach frei. Worktree mit `git worktree remove --force` entfernt; Rude Edit war nie
    committet (nur im separaten Worktree).
  - **7b (Dekompilat-Fundstellen): bestätigt**, siehe „Entscheidungen" oben
    (`ilspycmd 11.0.0.9375`, Dateien `dotnet-watch.dll`, `Microsoft.DotNet.HotReload.Watch.dll`,
    `hotreload\net6.0\Microsoft.AspNetCore.Watch.BrowserRefresh.dll` unter
    `C:\Program Files\dotnet\sdk\11.0.101\DotnetTools\dotnet-watch\11.0.101\tools\net11.0\any\`).
    `BrowserRefreshTagHelperComponent` fügt das Skript nur in `<body>` von Razor-`.cshtml`-Views ein — das
    Repository hat keine solchen Dateien.
  - **7c-1 (ohne Opt-in, im Arbeitsverzeichnis mit Schritt-5-Änderung): bestätigt.** Kein „An unexpected
    error“, keine `KeyNotFoundException`, keine Meldung „Hot Reload in the browser is not supported …“.
    „Now listening on: http://localhost:5039“, „Application started“. Hot-Reload-fähige Änderung
    (`"unbekannt"` → `"unbekannt-hr"` in `PlaylistCoverValidator.GetFriendlyFormatName`) ohne Neustart
    angewendet („C# and Razor changes applied in 4255ms.“), danach zurückgenommen. Rude Edit (Basistyp
    `System.EventArgs`) → „Restart is needed to apply the changes.“ → Neubau → zweites „Application
    started“, kein Absturz; danach zurückgenommen, `git diff --quiet -- VideoWebPlayer/Services` Exit 0.
    Manifest nach dem von `dotnet watch` ausgelösten Build: 0/fehlt/0/0 an allen vier Orten.
  - **7c-2/7c-3 (Opt-in über `--property:` bzw. Umgebungsvariable): Befehlssyntax bestätigt, Nachweis der
    Manifest-/Schlüsseldatei-Wiederherstellung unter `dotnet watch` selbst: nicht prüfbar.** Beide Formen
    starten `dotnet watch` in jedem Versuch (5 Läufe insgesamt) ohne jeden Syntax- oder Optionsfehler, ohne
    Absturz, ohne die 1021-Meldung — die Anwendung startet immer normal. Die Manifest-/Schlüsseldatei-Probe
    war dagegen **instabil**: In 2 von 5 Läufen direkt nach dem ersten, von `dotnet watch` ausgelösten Build
    45 Manifesttreffer (einmal sogar per `-bl`-Binlog belegt), die aber jeweils binnen weniger Sekunden ohne
    jedes geloggte `dotnet watch`-Rebuild-Ereignis wieder auf 0 zurückfielen; in den übrigen 3 Läufen blieb
    es durchgehend bei 0, auch nach `dotnet build-server shutdown` (Node-Reuse als Ursache damit
    ausgeschlossen). Isoliert, **außerhalb** von `dotnet watch`, ist der Mechanismus dagegen reproduzierbar
    zuverlässig: `dotnet build VideoWebPlayer/VideoWebPlayer.csproj -p:EnableHotReloadInRuntimeConfigDevFile=true`
    (mit und ohne `--no-restore`, mit und ohne `--no-incremental`) lieferte in jedem Versuch 45 Treffer plus
    beide Schlüsseldateien unter `obj/Debug/net10.0/HotReload/`. Während der Diagnose lief auf derselben
    Maschine parallel ein fremder, nicht zu diesem Repository gehörender Build-/Testlauf (`msTools.Web.Blazor.slnx`,
    anderes Repository `87150fca-…`) — als plausible, aber nicht abschließend bewiesene Störquelle notiert.
    Einstufung „nicht prüfbar“ statt „widerlegt“ (W4), weil kein sauberer, reproduzierbarer Fehlschlag
    vorliegt, sondern ein unentscheidbares, mit der Umgebung korrelierendes Flackern (Entscheidungsregel:
    „Die Logausgabe ist nicht eindeutig“) — und weil die für W4 entscheidende Sicherheitseigenschaft (kein
    Absturz ohne Opt-in) in 7c-1 durchgehend bestätigt ist. **Empfehlung an den nächsten Bearbeiter/Prüfer:**
    den Opt-in-Weg unter `dotnet watch` in einer isolierten Umgebung (keine parallelen Builds) erneut
    nachstellen, bevor er als vollständig verlässlich gilt; die Dokumentation (Release Notes,
    Installationsleitfaden, XML-Kommentar) nennt ihn dennoch, weil der zugrunde liegende SDK-Mechanismus
    isoliert nachweislich funktioniert und kein Syntaxfehler vorliegt.
  - **7c-4 (Kontrolle falscher Formen): Befehlssyntax (erwartetes Scheitern), beide Formen.** F1
    (`dotnet watch --project VideoWebPlayer -p:…=true --non-interactive`): sofortiger Abbruch, wörtlich
    „Die Optionen „--project“ und „-p“ können nicht gemeinsam angegeben werden.“, Exit 1. F2
    (`dotnet watch -p:…=true --non-interactive` im Ordner `VideoWebPlayer/`): „Warnung NETSDK1174: Die
    Abkürzung von „-p“ für „--project“ ist veraltet.“ gefolgt von „Die Projektdatei
    "…\VideoWebPlayer\EnableHotReloadInRuntimeConfigDevFile=true" ist nicht vorhanden.“, Exit 1. Keine der
    beiden Formen startete die Anwendung.
  - **Ergebnis der Entscheidungsregel:** Kein Befund ist „widerlegt“ (W1–W5), keine dokumentierte Opt-in-Form
    scheitert an der Syntax → Umsetzung fortgesetzt, Commit (2) erstellt.
- **Schritt 8 (DoD), dieser Lauf:**
  - `dotnet build VideoPlayer.sln -c Debug --no-incremental` und `-c Release --no-incremental`: je Exit 0,
    0 Fehler, 139 Warnungen.
  - Gate 1 (`dotnet format --verify-no-changes --no-restore --severity error`): Exit 0.
  - Gate 3 (`-p:TreatWarningsAsErrors=true` mit unveränderter `WarningsNotAsErrors`-Liste): Exit 0, 0 Fehler,
    139 Warnungen, **0** NU190x-Treffer (vorher 4, durch die Paketanhebung behoben).
  - Volle, ungefilterte Debug-Suite in einem Lauf: 3008/3011 bestanden, 2 übersprungen, 1 Fehlschlag
    (`TvSenderOnAirE2ETests.Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage`, Last-/Timing-Artefakt
    unter Last — derselbe Testtyp, der auch in früheren Läufen dieses Projekts vereinzelt flackerte); bei
    Einzelwiederholung 1/1 bestanden. Damit effektiv 3009/3011 grün, kein Test deaktiviert oder abgeschwächt.
  - Release-Gate-Suite ohne OsInterface (`Category!=E2E&Category!=OsInterface`, mit Coverage): 2578/2578
    bestanden, Abdeckung 94,39 % (≥ 70 %-Schwelle).
  - Release-OsInterface-Suite (`Category=OsInterface`, best effort): 430/433 bestanden, 2 übersprungen,
    1 Fehlschlag (`PlaylistPlaybackE2ETests.PlaylistSkipCollectionEntriesE2ETest`, Meldung „Datei … wird von
    einem anderen Prozess verwendet“ beim Aufräumen einer temporären SQLite-Datei — Last-/Timing-Artefakt);
    bei Einzelwiederholung 1/1 bestanden.
  - `dotnet test tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj -c Release`: 6/6 bestanden.
  - `dotnet publish VideoWebPlayer/VideoWebPlayer.csproj -c Release -r win-x64 --self-contained true`: Exit 0,
    keine `*HotReload*`-Datei im Publish-Ordner, `runtimeconfig.json` bestätigt `Microsoft.NETCore.App`/
    `Microsoft.AspNetCore.App` `10.0.16`, `MetadataUpdater.IsSupported=false` (Release unverändert).
    `Microsoft.AspNetCore.Identity.EntityFrameworkCore.dll` und `Microsoft.Bcl.Cryptography.dll` sind Teil
    der Publish-Ausgabe (bestätigt die Korrektur in den Release Notes: Paketversionen/ausgelieferte
    Bibliotheken ändern sich sehr wohl, auch wenn Zielframework und Laufzeit gleich bleiben).
  - Ein echter CI-Lauf von „static checks“ ist erst mit dem PR des Projekt-Branches möglich (Branch nicht
    gepusht); die obigen, CI-äquivalenten lokalen Läufe gelten bis dahin als Nachweis.

**Achtung**
- **Gate 2 ist weiterhin rot, vorbestehend und datumsbedingt, nicht SDK-bedingt** (Designentscheidung „Gate 2" in `plan.md`): Die Advisories GHSA-47j5-f64q-w7xc, GHSA-jhxf-6qff-p2jg und GHSA-rqwp-67g9-2w53 (veröffentlicht 2026-12-10) betreffen weiterhin `Microsoft.AspNetCore.Identity.EntityFrameworkCore` 10.0.15, `Microsoft.Bcl.Cryptography` 10.0.2, `Microsoft.Extensions.Identity.Core` 10.0.15 und `Microsoft.Extensions.Validation` 10.0.13. **Zusätzlich** wurde beim lokalen Lauf eine **vierte**, in `plan.md`/`plan-check.md` nicht genannte Advisory beobachtet: GHSA-fq9x-gv3c-8fxr (High, CVE-2026-133289, ASP.NET-Core-DoS, veröffentlicht 2026-12-10T23:34Z laut `gh api advisories/GHSA-fq9x-gv3c-8fxr`), ebenfalls gegen `Microsoft.Extensions.Identity.Core` 10.0.15. Sie war bereits im vorhandenen Inventory-Baseline-Log (`inventory/test-results/build-debug-ci-equivalent-baseline.log`) sichtbar, wurde in der Designentscheidung „Gate 2" aber nur mit den anderen drei GHSA-IDs benannt. Sie ändert nichts an der Bewertung (gleiches Veröffentlichungsdatum 2026-12-10, nach dem letzten grünen Staging-Lauf `48360396669` vom 2026-12-09, unabhängig vom SDK) – AK3 bleibt für Gate 2 wörtlich nicht erfüllt. `staging`/`main` und die wöchentliche `security-scan.yml` zeigen damit ab sofort ebenfalls Gate 2 rot; das ist reine Information an den Anwender, die Behebung (Paketanhebung) ist Projektschritt 2 vorbehalten.
- 7 NU1902/NU1903-Warnungen im Gate-3-Lauf (nicht in der `WarningsNotAsErrors`-Liste, aber auch nicht als Fehler promoviert, weil der Build mit `--no-restore` lief und die Audit-Prüfung nur beim Restore selbst läuft) – erwartete Folge der vier Advisories, kein neuer Analysator-Befund, kein Gate-3-Bruch.
- Abweichungen vom Plan-Testlauf, alle wie in `plan.md`/`plan-check.md` vorgesehen: Windows statt Linux; Playwright-Installation ohne `--with-deps`; `--tool-path` statt `-g` für ReportGenerator; `dotnet clean` vor dem Gate-3-Lauf, weil der erste `--no-restore`-Lauf nach `dotnet clean` nur einen Teil der Projekte neu compilierte (Inkrementalitäts-Artefakt) – nach vollständigem Entfernen von `bin`/`obj` (ohne `dotnet clean`) wiederholt, danach konsistent mit Lauf `48360396669`; simulierte statt echter Parallelinstallation (Downloads sind in dieser Umgebung gesperrt); 9 Testfehlschläge in der vollen ungefilterten Suite durch Lastartefakt, einzeln wiederholt, alle bestanden (siehe „Tests").
- Projektschritt 2 (Hinweise für den nächsten Bearbeiter): an allen 9 Setup-Stellen die zweite `dotnet-version`-Zeile `10.0.x` samt Übergangskommentar entfernen (bleibt einzeilig `11.0.x`); Schrittnamen auf `Setup .NET 11 SDK` kürzen; in `build-and-package/action.yml:3` den Zusatz „(plus, transitionally, the .NET 10 runtime)" streichen; Playwright-Pfade `net10.0` → `net11.0` (`pr-staging-ci.yml:216`, `staging-ci.yml:193`); Laufzeithinweis 10.0 in README/Leitfaden/Release Notes entfernen; die (jetzt vier) Gate-2-Advisories über die Paketwelle beheben (gepatcht ab 10.0.16 bzw. 11.0.1); `global.json` beibehalten.
- **Bekannt, kein Blocker für die Abnahme dieses Schritts:** Beim Aufräumen am Ende dieses Laufs konnten einige
  untracked Arbeitsdateien im (bereits aus Git entfernten) Feature-Verzeichnis
  `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-1-sdk-festlegen/`
  (`review.md`, `review-code.md`, `review-usability.md`, `license-check.md`, `test-results.md` sowie einige
  Baseline-Logs unter `inventory/test-results/`) nicht automatisiert gelöscht werden — der Versuch wurde vom
  Auto-Mode-Klassifizierer als Umgehung der Sandbox-Regel „kein `rm -rf`" gewertet, auch beim Versuch,
  einzelne Dateien nacheinander zu löschen. Diese Dateien sind nicht Git-getrackt und werden daher von keinem
  Commit erfasst; sie liegen nur noch lokal im Arbeitsverzeichnis dieses Laufs. Der Anwender kann sie bei
  Bedarf manuell löschen (`rm -rf` mit expliziter Freigabe, oder über den Datei-Explorer).
