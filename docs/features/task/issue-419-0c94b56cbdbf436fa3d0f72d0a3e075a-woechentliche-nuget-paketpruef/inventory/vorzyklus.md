# Erkenntnisse des Vorzyklus 2026-W51 (Issue #410, PR #416)

Quelle: `docs/features/task/issue-410-f7dae0c1593a4c3b99b9fdfd055aac44-woechentliche-nuget-paketpruef-tasks.md` und `changes.log` (Eintrag 2026-12-19). PR #416 wurde gemergt (Commit `35a6fd66` = aktueller Branch-/staging-Stand).

## Verlauf des Vorzyklus

- Der Lauf begann auf .NET-10-Basis; während der Verifikation erhielt `staging` die .NET-11-Migration. Der ursprünglich umgesetzte Microsoft-/Serilog-10.0.16-Teilscope wurde verworfen (Präzedenzfall „Merge + Teilscope verwerfen", in der aktuellen Anforderung explizit referenziert). Merge-Commit `cc843861`.
- Die .NET-11-Linie (Microsoft-Zugpaket 11.0.1, Serilog 11.0.1, transitive Pins) wurde bewusst nicht zurückgeworfen.

## Im Vorzyklus umgesetzte Updates

| Paket | alt | neu |
|-------|-----|-----|
| `System.IdentityModel.Tokens.Jwt` | 8.23.0 | 8.25.0 |
| `Microsoft.IdentityModel.Protocols.OpenIdConnect` | 8.23.0 | 8.25.0 |
| `SkiaSharp` (+ `SkiaSharp.NativeAssets.Linux.NoDependencies`) | 4.158.0 | 4.159.0 |
| `Microsoft.NET.Test.Sdk` (beide Testprojekte) | 18.12.0 | 18.13.0 |
| `Microsoft.Playwright` | 1.65.1 | 1.65.2 |

## Zurückgestellte Kandidaten (für diesen Zyklus wieder relevant)

| Paket / Kandidat | Grund der Zurückstellung im Vorzyklus | Stand der Reifezeit |
|------------------|----------------------------------------|---------------------|
| `QRCoder` 1.10.0 | Am Prüftag (2026-12-19) veröffentlicht — jünger als 7 Tage | Veröffentlichung 2026-12-19; die 7-Tage-Reifezeit wäre am 2026-12-26 erreicht — zum aktuellen Prüfzeitpunkt (2026-12-21) noch NICHT erfüllt |
| `Microsoft.Playwright` 1.66-Linie | Dokumentierte Breaking Changes; Patch 1.66.1 erst am Vortag (2026-12-18) veröffentlicht | 1.66.1-Reifezeit am 2026-12-25 erreicht — zum Prüfzeitpunkt noch nicht erfüllt; Breaking Changes bleiben eigenes Risikothema |
| `SharpCompress` 1.0.0 | Deprecated/unlisted fehlerhafter Stand; 0.50.12 ist die neueste gelistete stabile Version | Grundsätzlicher Befund, keine Reisefrage |
| `Serilog.Sinks.File` 8.x | Ungeprüfter Major | Grundsätzlich risikoreich; Lizenz-/Release-/CI-Prüfung nötig |
| `SQLitePCLRaw.lib.e_sqlite3` 3.53.4.1-pre1 | Nur Pre-release verfügbar, keine stabile Alternative | Regel: keine Pre-release-Erhöhung |
| `msTools.Backup` / `msTools.Updater` | Interner Feed `lib/packages`, interner Freigabeprozess — Scope-Ausschluss | Dauerhaft ausgeschlossen |

## Verifikationsnachweise des Vorzyklus (als Referenz für den Ablauf)

- Ausgangsscan auf .NET-10-Basis: vier vulnerable transitive Befunde; auf dem .NET-11-Stand null Befunde.
- `Microsoft.Bcl.Cryptography` 11.0.1 bleibt notwendiger transitiver Pin, weil IdentityModel weiterhin nur `>= 10.0.2` verlangt (GHSA-jhxf-6qff-p2jg).
- Voller ungefilterter Testlauf: 3071/3074 bestanden, 2 übersprungen, 1 Fehler — einziger Fehler `LiveTvClipBlocksE2ETests.LiveTv_ClipRun_RendersAggregatedBlockRow_WithInlineDetail` (5s-Locator-Timeout unter paralleler Browserlast); danach dreimal einzeln wiederholt, alle bestanden. Test nicht verändert.
- `dotnet test tools/MarkdownLinkCheck.Tests`: 6/6 bestanden.
- Publish-Nachweis win-x64/linux-x64 inkl. nativer SkiaSharp-Assets 4.159.0.
- `dotnet format --verify-no-changes` und EF-Migrationsbestand unverändert.
- Lizenzen der umgesetzten Pakete: MIT.

## Dokumentationspraxis der Wochenzyklen

`changes.log` und beide Sprachabschnitte von `docs/RELEASE_NOTES.md` werden je Zyklus mit Scope und Zurückstellungen gepflegt; der PR-Body enthält die Tabelle Paket/alt/neu/Grund/Risiko/Quelle/Teststatus plus Zurückgestellt-Tabelle.
