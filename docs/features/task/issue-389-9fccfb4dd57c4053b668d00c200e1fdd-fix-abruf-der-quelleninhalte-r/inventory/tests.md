# Tests: Bestand und Ausgangszustand

## Test-Ausgangszustand vor der Umsetzung

- Zeitpunkt (mit Zeitzone): 2026-11-29, ca. 14:04–14:15 (W. Europe Standard Time, UTC+01:00)
- Branch: `task/issue-389-9fccfb4dd57c4053b668d00c200e1fdd-fix-abruf-der-quelleninhalte-r`
- Commit-ID: `60a0909d0a32bdf78e7bc7a1ad22b169bb6c4440` („Backmerge from main to staging (#386)")
- Uncommittete Änderungen im getesteten Stand: ausschließlich untracked `docs/features/task/issue-389-.../`
  (`requirement.md`, `todo.md`, `inventory/` — nur Dokumentation, kein Code). Keine geänderten
  (tracked) Dateien.
- Testumgebung und Runtime-/SDK-Versionen: Windows (DESKTOP-CM8OBSG), installierte SDKs .NET 10.0.404
  und 11.0.100 (kein `global.json`; Build lief mit SDK 11.0.100), Ziel-Framework `net10.0`,
  Testadapter `xUnit.net VSTest Adapter v3.1.5` / `xunit.v3 3.2.2`, Playwright-Chromium lokal
  installiert (`ms-playwright/chromium-1255` u. a.).
- Ermittelte Testsuiten und Quellen der Testbefehle:
  - `VideoWebPlayer.Tests` (xunit.v3): volle Suite = `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj`
    (AGENTS.md DoD). CI teilt sie in zwei Lanes (`pr-staging-ci.yml`/`staging-ci.yml`):
    blockierend `--filter "Category!=E2E&Category!=OsInterface"` (mit Coverage ≥ 70 %),
    best-effort `--filter "Category=OsInterface"` (Playwright-E2E, echte Prozesse/Ports/DB-Dateien;
    `continue-on-error: true`). E2E ⊆ OsInterface per `FlakyConventionTests` abgesichert.
  - `tools/MarkdownLinkCheck.Tests`: zweite Testprojekt-Suite der Solution (läuft nicht in der
    CI-Teststufe, wird vom `dotnet build VideoPlayer.sln` mitgebaut).
  - Tools statt Tests: `tools/SecretScan`, `tools/MarkdownLinkCheck` (pre-commit-Hook,
    `.githooks/pre-commit:56-71`).
  - Hooks: `.githooks/pre-commit` (translation/csproj-xmldoc/razor-l10n/razor-usage/notimplemented/
    enum-coverage Checks + SecretScan + MarkdownLinkCheck), `.githooks/pre-push`
    (verlangt `docs/RELEASE_NOTES.md`-Änderung je Branch + Coverage-Lauf
    `--filter "Category!=E2E"`).

### Testläufe

| Lauf | Befehl inkl. Filter | Arbeitsverzeichnis | Exit-Code | Erfolgreich | Fehlgeschlagen | Übersprungen | Nachweis |
|------|--------------------|--------------------|-----------|-------------|----------------|--------------|----------|
| Build Debug | `dotnet build VideoPlayer.sln -c Debug` | Repo-Root | 0 | – (139 Warnungen, 0 Fehler) | – | – | – |
| Build Release | `dotnet build VideoPlayer.sln -c Release` | Repo-Root | 0 | – (139 Warnungen, 0 Fehler) | – | – | – |
| Deterministische Lane | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --filter "Category!=E2E&Category!=OsInterface" --logger "trx;LogFileName=inventory-baseline-deterministic.trx" --logger "console;verbosity=normal"` | Repo-Root | 0 | 2553 | 0 | 0 | [TRX](test-results/inventory-baseline-deterministic.trx), [Konsole](test-results/run-deterministic-console.log) |
| OsInterface-Lane (inkl. E2E/Playwright) | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --filter "Category=OsInterface" --logger "trx;LogFileName=inventory-baseline-osinterface.trx" --logger "console;verbosity=normal"` | Repo-Root | 0 | 430 | 0 | 2 | [TRX](test-results/inventory-baseline-osinterface.trx), [Konsole](test-results/run-osinterface-console.log) |
| MarkdownLinkCheck.Tests | `dotnet test tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj -c Release` | Repo-Root | 0 | 6 | 0 | 0 | Konsolenausgabe (kein TRX) |
| SecretScan (Tool) | `dotnet run --no-restore --project tools/SecretScan/SecretScan.csproj -c Release -- --root . --solution VideoPlayer.sln` | Repo-Root | 0 | „Secret scan passed." | – | – | – |
| MarkdownLinkCheck (Tool) | `dotnet run --no-restore --project tools/MarkdownLinkCheck/MarkdownLinkCheck.csproj -c Release -- --root . --solution VideoPlayer.sln` | Repo-Root | 0 | „450 files, 319 local links" | – | – | – |

Summe `VideoWebPlayer.Tests`: 2985 Tests (2553 + 430 bestanden, 2 übersprungen, 0 fehlgeschlagen).
Laufzeit: deterministische Lane ~59 s, OsInterface-Lane ~6,8 min.

### Nachgewiesene bestehende Testfehler

Keine. Beide Lanes und alle Nebensuiten liefen im dokumentierten Ausgangslauf fehlerfrei durch.
Ein später auftretender Fehlschlag kann damit **nicht** als preexisting gelten, solange er nicht
in einem dokumentierten späteren Lauf nachgewiesen ist.

### Testlücken und Ausführungsprobleme

Übersprungene Tests (2, beide im OsInterface-Lauf):

| Test-ID | Grund |
|---------|-------|
| `VideoWebPlayer.Tests.DevicePlaylistE2ETests_Playback.PairedDevice_ReportsProgressForMovieWithoutCollection_ContinueWatchingListStillLoads` | Bewusstes `[Fact(Skip = ...)]`: dokumentierter, bekannter Server-Befund — `GET api/continue-watching` antwortet mit HTTP 500 statt der Liste, wenn ein Film zu keiner Filmsammlung gehört (`ContinueWatchingService.cs:122`, NullReferenceException). Außerhalb dieses Auftrags; die Skip-Markierung nennt den Grund. |
| `VideoWebPlayer.Tests.Services.FfmpegToolDownloadServiceTests_Install.Run_OnUnix_SetsExecutableBit` | `Assert.SkipWhen(OperatingSystem.IsWindows(), ...)` — Unix-Dateirechte nur unter Unix prüfbar; auf Windows erwartbarer Skip. |

Sonstige Auffälligkeiten im OsInterface-Lauf (kein Testfehler): wiederholte
`TempDirectoryCleanup`-Warnungen — temporäre SQLite-E2E-Datenbankdateien konnten nach 5 Versuchen
nicht gelöscht werden (Datei noch von anderem Prozess belegt, Windows). Rein kosmetisch im Log;
kein Test ist daran gescheitert.

Testlücke für die Anforderung: **Es existiert kein Test, der die effektive Request-URI gegen eine
`BaseAddress` mit Pfad-Anteil prüft** — weder für `RequestSourceItems`/`RequestItemsAsync` noch
generisch für alle Client-Endpunkte. Die vorhandenen ClientTests fahren gegen einen echten
In-Process-Server ohne PathBase. Zusätzlich existiert mit
`MediaSearchSelectorTests.HttpCall_ItemsEndpoint_ReceivesCorrectUrl` ein bUnit-Test, der den
fehlerhaften `"/api/items"`-String explizit erwartet (s. u.) — er wird bei Entfernen des Slash
fehlschlagen und muss mitangepasst werden.

## Testklassen (relevant für diese Anforderung)

### `VideoWebPlayer.Tests/ClientLibrary/` — `VideoWebPlayerClient`-Tests

Alle fahren den echten Client gegen `PairingWebApplicationFactory` (In-Process-Server, Temp-SQLite)
und sind mit `[OsInterface]` markiert (best-effort-Lane).

- `VideoWebPlayerClientTests_DeviceTokenHeader` — `X-API-Key`-Gate-Key je Request; nutzt `Requests.Entries` (Pfad-Protokoll)
- `VideoWebPlayerClientTests_Pairing` — Pairing-Exchange/Bootstrap-Flows
- `VideoWebPlayerClientTests_Reauthorization` — 401 → einmalige Erneuerung + Wiederholung
- `VideoWebPlayerClientTests_StaleUnauthorized` — 401-Verhalten bei bereits erneuerter Sitzung
- `VideoWebPlayerClientTests_Session` — Sitzungsverhalten
- `VideoWebPlayerClientTests_RenewalCoverage` — Erneuerungs-Abdeckung
- `VideoWebPlayerClientTests_PlaylistSessionRenewal` — Erneuerung im Playlist-Betrieb
- `VideoWebPlayerClientTests_DeviceRunEndToEnd` — kompletter Geräte-Fluss; prüft u. a. `start.StreamUrl == "api/items/movie/{id}/stream"` (relative Form)
- `VideoWebPlayerClientTests_ProgramGuide` — Program-Guide-Endpunkte
- `InternalVideoWebPlayerClientTests_Impersonation` — Impersonation des serverseitigen Clients

Kein Test darunter prüft `RequestSourceItems`/`RequestItemsAsync` oder URL-Auflösung gegen
PathBase-`BaseAddress`.

### `VideoWebPlayer.Tests/Components/MediaSearchSelectorTests` (bUnit, deterministische Lane)

- `SearchTermInput_DebounceWorks_RespectsDelay` — Debounce des Suchfelds
- **`HttpCall_ItemsEndpoint_ReceivesCorrectUrl` (Zeile 47-60)** — bUnit + `FakeVideoWebPlayerClient`;
  protokolliert die `endPoint`-Strings und erwartet `Contains("/api/items")` + `Contains("search=Breaking")`.
  **Testiert aktuell das Fehlerbild: schlägt fehl, sobald der führende Slash entfernt wird**
  (`api/items?...` erfüllt `Contains("/api/items")` nicht mehr). Muss mit dem Fix angepasst werden.
- `EventCallback_OnMediaSelected_InvokedWithCorrectParameters`, `Search_NoResults_ShowsEmptyMessage`,
  `Search_HttpRequestFails_LogsAndShowsDistinctErrorState`,
  `Dispose_CancelsPendingDebouncedSearch_WithoutThrowing`,
  `AllowedMediaTypes_FiltersResultsToPermittedTypes`

### Sonstige berührte Tests

- `ApiDocumentationContractTests` / `..._Runtime` — dokumentierte API-Oberfläche;
  `ApiDocumentationContractTests_Runtime.cs:87` ruft serverseitig `/api/items?mediaSourceId=...`
  gegen die Testfactory (pfad-absolut ist dort korrekt — `HttpClient` der Testfactory hat
  wurzel-BaseAddress).
- `TVShowDetailsBackgroundImageUrlBuilderTests` — URL-Builder für Episoden-Hintergrundbilder (relativ).
- `Components/VideoPlayerStreamErrorTests` — `VideoPlayer`-Stream-URLs (relativ).

## Hilfsmethoden / Test-Infrastruktur

### `DeviceClientTestBase` (`VideoWebPlayer.Tests/Helpers/DeviceClientTestBase.cs`)

- `InitializeAsync`: baut `Client` = `new VideoWebPlayerClient(_factory.CreateDefaultClient(Requests, ...extraHandlers), NullLogger<>...)`.
- `CreateUserAsync` / `CreateUserAndPairDeviceAsync` / `CreateBootstrapTicketAsync` / `PairDeviceAsync` — Benutzer + QR-Bootstrap über den Client selbst.
- `SeedTwoAccessibleMoviesAsync` / `CreatePlaylistWithTwoMoviesAsync` / `GrantTvSenderAccessAsync` / `SetOnAirAsync` — DB-Seeding.
- `CreateRecordedClient(Action<HttpClient>?)` — zweiter unabhängiger Client mit eigenem `RecordingHttpHandler`.
- `ExpireSession` / `RevokeDeviceAsync` — Sitzungs-/Gerätezustand steuern.

### `RecordingHttpHandler` (derselben Datei, `DelegatingHandler`)

- Protokolliert je Request `Method`, `Path` (`request.RequestUri?.AbsolutePath`), `ApiKey` in `Entries`; `CountTo(path)` zum Zählen.
- Konvention für den geplanten Regressionstest: ein Handler, der die **effektive Request-URI**
  prüft, kann dasselbe Muster nutzen — mit `new HttpClient(handler) { BaseAddress = new Uri("https://host/videoplayer/") }`
  fällt ein pfad-absoluter Endpunkt sofort auf (`RequestUri.AbsolutePath` = `/api/items` statt
  `/videoplayer/api/items`), ohne echten Server.

### `PairingWebApplicationFactory` (`VideoWebPlayer.Tests/Helpers/PairingWebApplicationFactory.cs`)

- `Create(dbPath, configure)` — `WebApplicationFactory<Program>` mit `Environment=Testing`,
  Temp-SQLite, generiertem JWT-Key, drei API-Gate-Keys (`MauiApiToken`, `WebApiToken`,
  `LegacyApiToken`), `HttpsPort = null`.

### `NoOpVideoWebPlayerClient` (`VideoWebPlayer.Tests/Helpers/NoOpVideoWebPlayerClient.cs`)

- bUnit-Ersatz: überschreibt `HttpGetAsync`, liefert gepufferte/leere Ergebnisse, kein echter HTTP.

### Testkonventionen (xunit.v3)

- `[Fact]`, `[Theory]`/`[InlineData]`, `Assert.*`; Abbruch via `TestContext.Current.CancellationToken`.
- Kategorien: `[OsInterface]` (`Infrastructure/Testing/OsInterfaceAttribute.cs` → Trait `Category=OsInterface`),
  `[Flaky]` (nur in Kombination mit `[OsInterface]`, per `FlakyConventionTests` erzwungen);
  `Category=E2E` (fachlicher Marker, ⊆ OsInterface).
- Logger in Unit-Tests: `NullLogger<T>.Instance` (`Microsoft.Extensions.Logging.Abstractions`),
  `ListLogger<T>`/`CapturingLogger` für Log-Assertions.
- Fake-`HttpMessageHandler`-Muster existiert bereits: `BytesHandler` in
  `FfmpegToolDownloadTestSupport` (antwortet mit Bytes) — dasselbe Minimalmuster genügt für einen
  URI-Assert-Handler.
- Der geplante URI-Auflösungstest (`BaseAddress` mit Pfad + Fake-Handler) braucht keinen Server und
  landet damit korrekt in der **deterministischen (blockierenden) Lane** — ohne `[OsInterface]`.
