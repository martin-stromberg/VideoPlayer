# Bestandsaufnahme: `DateTimeKind` für weitere UTC-Spalten klären (Issue #270)

Analysiert wurde die EF-Core-Persistenzschicht (`ApplicationDbContext`, SQLite-Provider) aller
Entitäten mit `DateTime`/`DateTime?`-Eigenschaften, die vorhandene #260-`ValueConverter`-Lösung,
sämtliche `SpecifyKind`-Workarounds und der Test-Ausgangszustand — bezogen auf die Anforderung
in [requirement.md](requirement.md).

## Zusammenfassung

- **Spalten-Audit abgeschlossen:** 79 persistierte `DateTime`/`DateTime?`-Spalten in 32
  Entitätstypen. Davon **61 mit verifizierter UTC-Semantik** (Schreibseiten:
  `DateTime.UtcNow`, `TimeProvider.GetUtcNow().UtcDateTime`, `*LastWriteTimeUtc`,
  `UtcDateTime`-Parameter, `SpecifyKind`-Normalisierung) — 3 davon bereits konvertiert
  (`ProgramSlot.Start`/`End`/`CreatedAt`, Issue #260) → **58 noch zu konvertierende
  UTC-Kandidaten**. **18 Spalten ohne UTC-Semantik** (`Genre.StartDate`/`EndDate`,
  `ReleaseDate`/`PremieredAt`/`EndedAt` an allen 5 `MediaBaseEntry`-Erben,
  `RecentEntry.PublishedAt` als Hybrid). Vollständige Liste mit Belegen:
  [models.md](inventory/models.md).
- **Konverter heute:** Einziger `ValueConverter` im Projekt ist `private static readonly
  ValueConverter<DateTime, DateTime> UtcOnRead` in `ProgramSlotConfiguration.cs:17-18`
  (`v => v` schreibend, `DateTime.SpecifyKind(v, Utc)` lesend). 39
  `IEntityTypeConfiguration<T>`-Klassen existieren; 7 betroffene Entitäten haben **keine**
  Konfigurationsklasse (`MediaSource`, `TVShow`, `MovieCollection`, `Genre`, `RecentEntry`,
  `Setup`, `FavoriteEntry`). `ConfigureConventions` ist **nicht** überschrieben —
  zentraler Konventions-Ansatz wäre neu (EF Core 10 bietet
  `Properties<DateTime>()`/`Properties<DateTime?>()` + `HaveConversion<TConverter>()`;
  Opt-out für Nicht-UTC-Spalten via explizitem `HasConversion`-Identitätskonverter).
- **`SpecifyKind`-Workarounds:** 7 Produktiv-Fundstellen —
  `PlaylistBackfillCoordinator.cs:189` (Lese-Workaround auf
  `Setup.PlaylistBackfillLastSweepAt`, durch Konvertierung obsolet),
  `ProgramGuideService.cs:144-145` (bereits seit #260 No-op),
  `MediaSourceScanner.cs:56,108,133,182` (redundant auf der Schreibseite —
  `UtcDateTime` ist bereits `Utc`), `WatchedStatusService.cs:43`
  (Input-Normalisierung, belassen), `SeasonalGenreWindow.cs:28`
  (berechneter Rückgabewert, belassen). Dazu ~20 `SpecifyKind`-Stellen in Tests
  (`ProgramScheduleServiceTests_*`, `PrimetimeSeed`). Details: [logic.md](inventory/logic.md).
- **Migrationen:** Nicht erwartet und verifiziert — `ValueConverter` sind kein
  Schema-Merkmal (der `ApplicationDbContextModelSnapshot` enthält für `ProgramSlot`
  keine Conversion-Annotation; #260 fügte keine Migration hinzu). Baseline-Check
  `dotnet ef migrations has-pending-model-changes` → „No changes … since the last
  migration". Letzte Migration: `20261108204836_AddSetupTvSenderOnAir`.
  Details: [ef-persistence.md](inventory/ef-persistence.md).
- **Offene Fachpunkte für die Planung** (aus dem Code, nicht neu erfunden):
  `MediaBaseEntry.ClassifiedAt`/`MediaSource.ClassifiedAt` werden derzeit **nie**
  beschrieben (Schema-Spalten ohne Schreibquelle); `MediaCollection.ScanDueAt`/
  `MediaSource.LastScannedAt` tragen den Sentinel `DateTime.MinValue` (`Unspecified`);
  `EnsureMediaItemExistsAsync` (Z. 566/575) rundet `CreatedAt` auf Minuten und
  verwirft dabei ein gesetztes Kind — alle drei Punkte sind mit einem Lesekonverter
  kompatibel, aber als Beobachtungen festgehalten.
- **#260-Referenz:** Die Lifecycle-Artefakte des Vorgänger-Issues liegen nicht mehr im
  Tree, sind aber in Commit `305f749` (Planung) bzw. `1954a5e` (Umsetzung) lesbar —
  inkl. der damaligen bewussten Entscheidung **gegen** einen globalen
  `ConfigureConventions`-Konverter (wegen fehlender Ausnahmeliste, jetzt vorhanden).
  Fundstellen: [logic.md](inventory/logic.md), Abschnitt „Referenz".

**Test-Ausgangszustand:** Deterministische CI-Lane
(`--filter "Category!=E2E&Category!=OsInterface"`, Release): **2571/2571 Tests grün**,
0 fehlgeschlagen, 0 übersprungen — inkl. aller 3 `ProgramSlotTests_DateTimeKind`.
Debug- und Release-Build fehlerfrei (je 139 Warnungen, Vorab-Befund).
OsInterface-/E2E-Lane (Playwright etc.) nicht ausgeführt — Best-effort in der CI;
keine Aussage über deren Zustand. Nachweis:
[tests.md](inventory/tests.md) + [baseline-issue270.trx](inventory/test-results/baseline-issue270.trx).

## Details

- [Datenmodell / Spalten-Audit](inventory/models.md) — vollständige Liste aller 79
  `DateTime`-/`DateTime?`-Spalten: Entität, Typ, Nullable, UTC-Semantik, Schreibquelle,
  `*Configuration`-Status
- [EF-Persistenz](inventory/ef-persistence.md) — `ApplicationDbContext`, `OnModelCreating`,
  alle Konfigurationsklassen, `UtcOnRead`-Konverter, Migrationen/Snapshot, Provider-Versionen
- [Logik / Workarounds](inventory/logic.md) — alle `SpecifyKind`-Fundstellen mit Zweck,
  konsumierende Lesewege, Schreibseiten-Gesamtbefund, #260-Referenz
- [Tests](inventory/tests.md) — Test-Ausgangszustand mit TRX-Nachweis, Testprojekt-Setup
  (echtes SQLite vs. EF `InMemory`), themenrelevante Testklassen und Hilfsmethoden
