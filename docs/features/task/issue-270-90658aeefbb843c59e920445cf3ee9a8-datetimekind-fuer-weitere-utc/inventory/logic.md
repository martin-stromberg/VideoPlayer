# Logik: `SpecifyKind`-/Kind-Workarounds und konsumierende Lesewege

## `DateTime.SpecifyKind`-Fundstellen (Produktivcode)

Vollständige Fundliste (`grep SpecifyKind` über `VideoWebPlayer/`, `VideoWebPlayer.Client/`,
ohne Testprojekt — Teststellen separat in [tests.md](tests.md)):

| Fundstelle | Code | Wert-Herkunft | Zweck / Einordnung |
|---|---|---|---|
| `Services/PlaylistBackfillCoordinator.cs:189` | `var lastSweep = new DateTimeOffset(DateTime.SpecifyKind(last, DateTimeKind.Utc));` | `Setup.PlaylistBackfillLastSweepAt` aus DB gelesen (`GetLastSweepDueAsync`, Z. 185–189) | **Lese-Workaround** — kompensiert `Unspecified`; wird durch Konverter auf `Setup.PlaylistBackfillLastSweepAt` obsolet (`SpecifyKind(Utc)` auf bereits `Utc`-Wert = No-op) |
| `Services/ProgramGuideService.cs:144-145` | `StartUtc = new DateTimeOffset(DateTime.SpecifyKind(slot.Start, DateTimeKind.Utc))`, dto. `EndUtc` | `ProgramSlot.Start`/`End` aus DB (`ToEntry`, Z. 135–190) | **Lese-Workaround** — bereits seit #260 obsolet (No-op auf konvertiertem `Utc`-Wert); laut #260-Plan bewusst belassen worden |
| `Services/MediaSourceScanner.cs:56` | `var nowUtc = DateTime.SpecifyKind(now, DateTimeKind.Utc);` | `now = _timeProvider.GetUtcNow().UtcDateTime` (Z. 55) | **Schreibseite, redundant** — `DateTimeOffset.UtcDateTime` liefert bereits `Kind=Utc`; Kommentar Z. 56 erklärt die Absicht („EF/core and tests don't mix kinds") |
| `Services/MediaSourceScanner.cs:108` | identisch | `now = _timeProvider.GetUtcNow().UtcDateTime` | dto. (Root-Collection-Scan) |
| `Services/MediaSourceScanner.cs:133` | identisch | `now = _timeProvider.GetUtcNow().UtcDateTime` | dto. (`ScanDueAt`-Query in `ScanMediaCollectionsAsync`-Pfad) |
| `Services/MediaSourceScanner.cs:182` | identisch | `now = _timeProvider.GetUtcNow().UtcDateTime` | dto. (Collection-Scan) |
| `Services/WatchedStatusService.cs:43` | `watchedAtUtc = DateTime.SpecifyKind(watchedAtUtc, DateTimeKind.Utc);` | Methodenparameter `watchedAtUtc` (Aufrufer-Eingabe) in `MarkWatchedAsync` | **Schreibseite / Input-Normalisierung** — deklariert den vom Aufrufer gelieferten Wert als UTC, unabhängig vom übergebenen Kind. Kein DB-Lese-Workaround; vom Konverter nicht berührt → voraussichtlich bewusst zu belassen |
| `Services/SeasonalGenreWindow.cs:28` | `return DateTime.SpecifyKind(end.AddDays(1), DateTimeKind.Utc);` | aus `Genre.EndDate` (Datumsfenster) + `AddDays` berechneter Rückgabewert | **Berechnetes Ergebnis**, kein DB-Workaround: `GetExpiry` deklariert das exklusive Fenster-Ende als UTC (API-Vertrag) → belassen; betrifft ohnehin die Nicht-UTC-Spalten `Genre.StartDate`/`EndDate` |

Weitere `DateTimeKind`-Verwendungen ohne `SpecifyKind` im Produktivcode: keine
(`grep DateTimeKind` findet außerhalb der aufgeführten Stellen nur Doku/Testdateien).

## Konsumierende Lesewege (kind-sensitive Verbraucher)

Aus #260-Inventar übernommen und auf aktuellem Stand verifiziert:

- `Components/Pages/Admin/TVSenderAdmin.razor` — `ToLocalTime()` auf
  `probeProgress.LastActivityAt` (~Z. 531), `item.LastAttemptAt` (~Z. 557, 594),
  `item.ProbedAt` (~Z. 630) — Quelle: `MediaItem.DurationProbedAt` (über
  `MediaDurationProbeProgress`/`MediaDurationProbeDetailItem`/`MediaDurationProbeRecentItem`
  abgeleitet). Bei `Unspecified` deutet .NET `ToLocalTime()` zufällig als UTC → Anzeige
  stimmt heute, bleibt aber fragil.
- `Components/Pages/Admin/Backups.razor` — `entry.StartedAtUtc`/`CompletedAtUtc`
  (`BackupOperationHistory`) Anzeige via `ToLocalTime()`.
- `Components/Pages/Admin/Devices.razor`, `Components/Account/Pages/Manage/Devices.razor` —
  `PairedDevice.IssuedAtUtc`/`LastUsedAtUtc`, `PairingCode`-Zeitstempel.
- `Components/Pages/Admin/Updates.razor` — `UpdateSettings.UpdatedAtUtc`; die dortigen
  `DateTimeOffset`-Snapshots (`snapshot.*AtUtc`, `result.StartedAt`) sind unbetroffen.
- `Components/Playlists/PlaylistDetail.razor`, `Components/Playlists/PlaylistEntriesList.razor` —
  `Playlist.UpdatedAt`, `PlaylistEntry.AddedAt`.
- `PlaylistBackfillCoordinator` (s. o.) — `new DateTimeOffset(gelesener Wert)`; bei
  `Unspecified` würde der lokale Offset angenommen → potenziell falsche Sweep-Fälligkeit
  (heute durch `SpecifyKind` kompensiert).
- Backup-Pfad: **unbetroffen** — `VideoWebPlayerBackupData` liest per `DbDataReader`
  an der EF-Materialisierung vorbei (siehe [ef-persistence.md](ef-persistence.md)).

## Schreibseiten-Gesamtbefund

Alle als UTC klassifizierten Spalten werden ausschließlich aus UTC-Quellen beschrieben
(Belege pro Spalte in [models.md](models.md)):

- `DateTime.UtcNow` (direkt oder via `now`-Variable / Entity-Default-Initialisierer)
- `TimeProvider.GetUtcNow().UtcDateTime` (`MediaSourceScanner`, `MediaDurationProbeService`)
- `File.GetLastWriteTimeUtc`/`Directory.GetLastWriteTimeUtc` (`LocalMediaSourceReader`),
  `entry.LastWriteTimeUtc` (`SftpMediaSourceReader` — SFTP-Attribut ist UTC)
- `completedAt.UtcDateTime` (`PlaylistBackfillCoordinator.SetLastSweepAsync`)
- Parameternormalisierung `SpecifyKind(..., Utc)` (`WatchedStatusService`)
- Sentinel-Werte `DateTime.MinValue` (`MediaCollection.ScanDueAt`,
  `MediaSource.LastScannedAt`-Reset) — `Unspecified`-Kind, als Datumssentinel unproblematisch
- **Nebenbefund:** `ApplicationDbContext.EnsureMediaItemExistsAsync` (Z. 566, 575) rundet
  `MediaItem.CreatedAt` via `new DateTime(y,m,d,h,min,0)` — erzeugt `Unspecified` und
  verwirft ein ggf. gesetztes `Utc`-Kind des Quellwerts. Durch einen Lesekonverter
  abgesichert, als Schreibseiten-Beobachtung vermerkt.

## Referenz: Issue-#260-Artefakte

Aus Commit `305f749` (`plan: ProgramSlot-Zeitwerte als UTC materialisieren (Issue #260)`,
lesbar via `git show 305f749:<pfad>`; nicht im aktuellen Tree — Feature-Verzeichnis wurde
nach Abschluss entfernt):

- `docs/features/task/issue-260-…-tv-sender-programslotstart-utc/requirement.md`
- `…/inventory.md`, `…/inventory/models.md`, `…/inventory/logic.md`, `…/inventory/tests.md`
- `…/plan.md` — dort dokumentierte Designentscheidung: bewusst **kein** globaler
  `ConfigureConventions`-Konverter, weil Spalten ohne UTC-Semantik (`Movie.ReleaseDate`,
  `Genre.StartDate`, `ProgramRule`-Datumswerte) sonst fälschlich UTC-markiert würden —
  genau die Abwägung, die Issue #270 nun erneut verlangt (diesmal mit kompletter
  Spaltenliste als Ausnahmebasis).
- `…/plan-check.md`, `…/todo.md`, `…/inventory/test-results/baseline-issue260.trx`
- Umsetzungs-Commit: `1954a5e` (`feat: ProgramSlot-Zeitwerte als UTC materialisieren`) —
  führte `UtcOnRead` ein, **keine** Migration.

Kernaussagen der #260-Bestandsaufnahme, weiterhin gültig: SQLite-TEXT ohne Kind →
`Unspecified` beim Lesen; `ProgramGuideService`-`SpecifyKind` war der erste manuelle
Workaround; Backup-Pfad unbetroffen; Abschnitt „Beobachtung außerhalb des Issue-Umfangs"
nannte genau die weiteren UTC-Spalten, die #270 jetzt abdeckt.
