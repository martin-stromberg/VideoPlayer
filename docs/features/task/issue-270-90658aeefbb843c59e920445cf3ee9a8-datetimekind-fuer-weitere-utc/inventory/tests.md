# Tests — Bestandsaufnahme und Ausgangszustand

## Test-Ausgangszustand vor der Umsetzung

- Zeitpunkt (mit Zeitzone): 2026-11-29, Lauf ca. 20:44–20:46 (UTC+1, lokale Rechnerzeit)
- Branch und Commit-ID: `task/issue-270-90658aeefbb843c59e920445cf3ee9a8-datetimekind-fuer-weitere-utc`, `32ea227dbea7f2e3031538933fce46d7dd61ffa0`
- Uncommittete Änderungen im getesteten Stand: nur Lifecycle-Artefakte unter
  `docs/features/task/issue-270-…/` (`requirement.md`, `todo.md`, `inventory/` — kein
  Produktivcode, keine Tests geändert)
- Testumgebung und Runtime-/SDK-Versionen: Windows (DESKTOP-CM8OBSG), .NET SDK `11.0.100`
  (installiert: 10.0.404 + 11.0.100, kein `global.json`), Ziel `net10.0`, Laufzeit
  `Microsoft.NETCore.App 10.0.15`, dotnet-ef `11.0.0`, xunit.v3 `3.2.2`,
  `Microsoft.EntityFrameworkCore.Sqlite` `10.0.15`
- Ermittelte Testsuiten und Quellen der Testbefehle:
  - AGENTS.md §7: `dotnet build VideoPlayer.sln` (Debug + Release),
    `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` (volle Suite)
  - README.md Z. 119–121: `dotnet build VideoPlayer.sln`,
    `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj`,
    `dotnet test tools/MarkdownLinkCheck.Tests/…` (zweite Suite, siehe unten)
  - `.github/workflows/pr-staging-ci.yml` Z. 144: deterministische Lane
    `dotnet test VideoWebPlayer.Tests/… -c Release --filter "Category!=E2E&Category!=OsInterface"`
    (bindender PR-Check `ci-gate`); Z. 219: Best-effort-Lane `--filter "Category=OsInterface"`
    (umgebungssensitive Tests: Browser-E2E, echte Prozesse, Ports)
  - `dotnet ef migrations has-pending-model-changes --project VideoWebPlayer` (Modell-Diff-Prüfung)

### Build-Nachweis

| Befehl | Ergebnis |
|---|---|
| `dotnet build VideoPlayer.sln -c Debug` | 0 Fehler, 139 Warnungen (u. a. BL0008, Vorab-Befund) |
| `dotnet build VideoPlayer.sln -c Release` | 0 Fehler, 139 Warnungen (identisch) |
| `dotnet ef migrations has-pending-model-changes --project VideoWebPlayer` | „No changes have been made to the model since the last migration." (letzte Migration `20261108204836_AddSetupTvSenderOnAir`) |

### Testläufe

| Lauf | Befehl inkl. Filter | Arbeitsverzeichnis | Exit-Code | Erfolgreich | Fehlgeschlagen | Übersprungen | Nachweis |
|------|--------------------|--------------------|-----------|-------------|----------------|--------------|----------|
| Baseline (deterministische Lane, CI-Filter) | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj -c Release --filter "Category!=E2E&Category!=OsInterface" --logger "trx;LogFileName=baseline-issue270.trx" --results-directory docs/features/task/issue-270-…/inventory/test-results` | Repo-Root | 0 | 2571 | 0 | 0 | [baseline-issue270.trx](test-results/baseline-issue270.trx) |

TRX-Zähler: `total="2571" executed="2571" passed="2571" failed="0" notExecuted="0"`.
Darunter die drei `ProgramSlotTests_DateTimeKind`-Tests — alle `Passed`
(Nachweis, dass die #260-Konvertierung auf dem Baseline-Stand intakt ist).

### Nachgewiesene bestehende Testfehler

Keine — der Baseline-Lauf der deterministischen Lane war vollständig grün.

### Testlücken und Ausführungsprobleme

- **Nicht ausgeführte Suite:** `[OsInterface]`-/E2E-Tests (63 Dateien mit `E2E`-Trait bzw.
  `[OsInterface]`-Attribut, `VideoWebPlayer.Tests/Infrastructure/Testing/OsInterfaceAttribute.cs`)
  — umgebungssensitiv (Playwright-Browser, ffmpeg-Downloads, Ports); in der CI eine eigene
  Best-effort-Lane. Für den Baseline-Nachweis nicht ausgeführt — über deren Zustand wird
  **keine Aussage** getroffen. Bei der Umsetzung ist die volle Suite laut AGENTS.md §7
  fällig (`dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` ohne Filter).
- **Zweite Testsuite nicht ausgeführt:** `tools/MarkdownLinkCheck.Tests` (README Z. 121) —
  thematisch unbetroffen (Markdown-Link-Check), in der CI separat.
- **Testlücke fachlich:** Kein Test prüft `DateTimeKind` außerhalb von `ProgramSlot` —
  alle anderen UTC-Spalten materialisieren aktuell `Unspecified` (d. h. ein neuer
  `Kind == Utc`-Test für z. B. `WatchedEntry.WatchedAt` würde auf diesem Stand rot sein —
  erwartetes TDD-Verhalten).

## Testprojekt-Setup

- `VideoWebPlayer.Tests.csproj`: `net10.0`, xunit.v3, bUnit, Moq, Playwright,
  `Microsoft.EntityFrameworkCore.Sqlite` **und** `Microsoft.EntityFrameworkCore.InMemory`
  (beide Provider vorhanden — beide werden in der Suite benutzt).
- **Echtes SQLite (Shared-Cache-In-Memory):** `SqliteConnection("Data Source=file:{name}?mode=memory&cache=shared")`
  + `EnsureCreated` — Pflicht für alle Konverter-/Constraint-Tests, da EF `InMemory`
  weder `ValueConverter` noch Unique-Indizes/FKs ausübt (Konvention lt. AGENTS.md §7).
  Zentrale Fixtures:
  - `Helpers/ProgramScheduleTestDb.cs` — Sender-/Slot-nahe Tests; `CreateAsync(dbName, ct)`
    (Z. 27), Seed-Helfer `CreateSlotAsync` (Z. 108), `CreateMediaItemAsync` (Z. 164),
    `GetChannelAsync`, `SlotsAsync` u. a.
  - `Helpers/PairingTestDb.cs` — Pairing-/Geräte-/Token-Tests (DI-Scope-Fixture,
    `CreateRefreshTokenService`/`CreateDeviceTokenService`/`CreatePairingService`)
  - `Helpers/PlaylistServiceTestBase.cs`, `Helpers/PlaylistBackfillTestServices.cs`,
    `Helpers/ContinueWatchingServiceTestBase.cs`, `Helpers/ItemsControllerTestFactory.cs`
    u. a. — gleiche SQLite-Technik
- **EF `InMemory`:** wird in Service-Tests ohne Persistenz-Assert eingesetzt
  (`BackupSettingsServiceTests`, `UpdateSettingsServiceTests`, `NavMenuTestContext`,
  `ContinueWatchingServiceTestBase` u. a.) — ungeeignet für DateTimeKind-Nachweise.
- Kategorien: `Trait("Category","E2E")` (89 Stellen), `[OsInterface]`/`[OsInterfaceFact]`/
  `[OsInterfaceTheory]` (`Infrastructure/Testing/`); `FlakyConventionTests` erzwingt
  `E2E ⊆ OsInterface`. `FlakyAttribute` für bekannte Flacker.
- Teststil: xunit.v3 mit `TestContext.Current.CancellationToken`, kleine fokussierte
  Klassen, `internal sealed` Fixtures mit `CreateAsync`-Factory.
- `SpecifyKind`-Workarounds **in Tests** (werden durch die Umsetzung zu No-ops — offene
  Frage 4 der Anforderung): `Helpers/PrimetimeSeed.cs:52`,
  `ProgramScheduleServiceTests_Generation.cs` (13 Stellen),
  `ProgramScheduleServiceTests_Reconcile.cs:161,165,195`,
  `ProgramScheduleServiceTests_Interleaving.cs:22`,
  `ProgramScheduleServiceTests_AgeWindow.cs:68,383,598,599`,
  `TVSenderAdminE2ETests_AgeWindow.cs:138` — alle der Form
  `ConvertTimeFromUtc(DateTime.SpecifyKind(x, Utc), Tz)`.

## Testklassen (themenrelevant)

### `ProgramSlotTests_DateTimeKind` (`VideoWebPlayer.Tests/ProgramSlotTests_DateTimeKind.cs`)
- `ReadSlot_AfterSaveAndReload_ExposesUtcKind` — schreibt Slot via `ProgramScheduleTestDb`,
  liest neu: `Start`/`End`/`CreatedAt`.`Kind == DateTimeKind.Utc` + Wertgleichheit
- `ReadSlot_ToLocalTime_ConvertsInNonUtcZone` — `ToLocalTime()` gegen lokale Zone und
  feste Zone `Asia/Tokyo` (maschinenunabhängig)
- `ReadSlot_KindAwareApis_TreatValueAsUtc` — sabotage-diskriminierende Asserts:
  `new DateTimeOffset(read.Start).Offset == Zero`, `ToUniversalTime()`-Identität —
  schlägt fehl, wenn der Konverter entfernt wird
- Läuft gegen echtes SQLite (`ProgramScheduleTestDb`); das Klassen-Doc nennt explizit,
  dass EF `InMemory` die Konvertierung nicht ausüben würde — **Muster für die neuen
  Regressionstests**.

### `ProgramScheduleServiceTests_*` (`VideoWebPlayer.Tests/ProgramScheduleServiceTests_*.cs`)
- Slot-Generierung/-Reconciliation gegen `ProgramScheduleTestDb`; Asserts kapseln
  `slot.Start` in `SpecifyKind` + `ConvertTimeFromUtc` (oben).

### `ProgramRuleCursorUniquenessTests`, `ProgramRuleCursorNullStrandKeyMigrationTests`, `ProgramClipGroupTests`
- Beispiele der Konvention „echtes SQLite für Unique-Index-/FK-/Migrations-Nachweise".

### `WatchedStatusService`-Tests
- `Services/`-nahe Tests für `WatchedEntry`-Schreibweg (Suite vorhanden; `WatchedAt`
  wird über den normalisierten Parameter geschrieben).

## Hilfsmethoden

### `ProgramScheduleTestDb` (`VideoWebPlayer.Tests/Helpers/ProgramScheduleTestDb.cs`)
- `CreateAsync(dbName, ct)` — Shared-In-Memory-SQLite, `EnsureCreated`, seedet
  `Setups`-Zeile (`TvSenderEnabled`) + Trailer-Clipgruppe
- `CreateSlotAsync`, `CreateMediaItemAsync`, `SeedProbeItemAsync` (setzt
  `DurationProbedAt`/`DurationProbeAttempts`), `CreateMovieAsync`, `CreateShowAsync`,
  `EnsureSourceAsync`, `AddUserAsync`, `SaveDiagAsync` — Seed-Helfer, schreiben
  `DateTime.UtcNow` in die UTC-Spalten

### `PairingTestDb` (`VideoWebPlayer.Tests/Helpers/PairingTestDb.cs`)
- SQLite-Fixture + DI-Scopes für `PairingService`/`DeviceTokenService`/`RefreshTokenService`
  — natürlicher Ort für `Kind`-Nachweise an `PairingCode`/`PairedDevice`/`RefreshToken`
