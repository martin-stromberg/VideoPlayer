# Bestandsaufnahme: .NET-11-Migration und Microsoft-Paketlinie (Schritt 2: TFM und Pakete)

Analysiert wurde die gesamte Solution `VideoPlayer.sln` (sechs Projekte) im Ausgangszustand `net10.0` mit Paketlinie `10.0.x` bezogen auf die Anforderung in [requirement.md](requirement.md): Zielframework-Wechsel auf `net11.0`, Anhebung der Microsoft-Pakete, Prüfung der übrigen Abhängigkeiten, EF-Core-Modellvergleich, Backup-Eintrag und CI/Dokumentation.

## Zusammenfassung

- **Ausgangsstand:** Git-Branch `task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-2-tfm-und-pakete`, Commit `7132dbd`. Tracked-Dateien ohne Änderungen; untracked sind nur die beiden Anforderungsordner unter `docs/features/task/` (inkl. dieser Bestandsaufnahme). Details: [inventory/tests.md](inventory/tests.md).
- **Zielframework:** Alle sechs Projekte stehen auf `net10.0` ([inventory/pakete.md](inventory/pakete.md)). `global.json` pinnt bereits das SDK `11.0.101` (Schritt 1, `rollForward: latestFeature`). Die CI-Workflows installieren zusätzlich `10.0.x` als Laufzeitträger.
- **Paketstand:** 14 verschiedene `Microsoft.*`-Pakete sind direkt referenziert (16 Referenzen in drei Projekten), alle auf `10.0.16` (Sicherheitsanhebung aus Schritt 1). Die Anforderung nennt 13 Pakete; die Zuordnung ist offen (siehe unten). `Microsoft.Bcl.Cryptography` und `Microsoft.Extensions.Validation` sind explizit gepinnt. NuGet meldet für alle genannten `Microsoft.*`-Pakete `11.0.1` als neueste Version.
- **Lokale Paketquelle:** `NuGet.config` enthält nuget.org und `lib/packages`. Dort liegen nur `msTools.Backup 1.1.0-RC.4` und `msTools.Updater 0.11.0-rc.6`. Eine neuere Version ist im Repository nicht nachweisbar (private Quelle nicht geprüft).
- **Sicherheit:** `dotnet list package --vulnerable --include-transitive` meldet für alle sechs Projekte keine anfälligen Pakete.
- **Build-Ausgangszustand:** Debug mit `TreatWarningsAsErrors=true` (wie CI) fehlerfrei (0 Warnungen). Release fehlerfrei mit 139 Warnungen (überwiegend Nullable-Warnungen `CS8602`, `CS8604`, `CS8618`, `CS8601`, dazu 24x `BL0008`, 38x `CS0436`). `dotnet format --verify-no-changes` ist fehlerfrei.
- **Testergebnis Ausgangszustand (alle ausführbaren Suiten grün, nichts fehlgeschlagen):**
  - Regulärer Lauf (CI-Filter `Category!=E2E&Category!=OsInterface`, mit Abdeckung): 2578 bestanden, 0 fehlgeschlagen. Zeilenabdeckung laut Cobertura-Report 94,39 % (CI-Schwelle 70 %).
  - OS-Schnittstellen-/E2E-Lauf (`Category=OsInterface`): 433 Tests, 431 bestanden, 2 übersprungen (`Assert.SkipWhen`/`Skip` mit dokumentiertem Grund), 0 fehlgeschlagen.
  - Die drei bekannt instabilen Tests liefen in drei Wiederholungsläufen je 3/3 grün.
  - `MarkdownLinkCheck.Tests`: 6/6 grün.
  - Es gibt keinen Testfehler im Ausgangszustand. Ein Nachweis für bestehende Fehlschläge existiert daher nicht.
- **Testlücken:** Für `tools/SecretScan` gibt es kein Testprojekt; der Scanner wurde nur gebaut, nicht ausgeführt (Aufrufparameter in der Dokumentation nicht gefunden). Die Linux-spezifische Variante des Test `Run_OnUnix_SetsExecutableBit` ist auf Windows übersprungen und wurde nicht ausgeführt. Ein Linux-Lauf ist laut Anforderung nicht Teil der Abnahme.
- **EF Core:** Der Modellvergleich (`dotnet ef migrations has-pending-model-changes`) meldet **keine Änderungen** gegenüber der letzten Migration `20261108204836_AddSetupTvSenderOnAir`. Eine neue Migration und ein Backup-Eintrag sind damit nach dem Ausgangsstand nicht erforderlich, sofern die Anhebung das Modell nicht ändert. Der Anwendungsstart ruft `db.Database.Migrate()` auf ([inventory/logic.md](inventory/logic.md)).
- **Backup:** `VideoWebPlayerBackupData` führt die optional wiederherstellbaren Tabellen, Spalten und Standardwerte. Die Regressionstests für Alt-Backups liegen in `VideoWebPlayerBackupDataTests_DevicePairing` und sind grün ([inventory/models.md](inventory/models.md)).
- **CI und Dokumentation:** Die Playwright-Installation ist in `staging-ci.yml` (Zeile 208) und `pr-staging-ci.yml` (Zeile 231) mit hartem Pfad `VideoWebPlayer.Tests/bin/Release/net10.0/playwright.ps1` verdrahtet. `release.yml` und `build-and-package` enthalten keine Playwright-Schritte. README-Badge (Zeile 7) und Laufzeitangabe (Zeile 56) nennen .NET 10 bzw. die Übergangsregel. Details: [inventory/ci.md](inventory/ci.md).
- **Bekannte instabile Tests:** `TvSenderOnAirE2ETests.Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage` (Flaky-Attribut), `LiveTvClipBlocksE2ETests.LiveTv_ClipRun_RendersAggregatedBlockRow_WithInlineDetail`, `TVSenderAdminClipBlocksE2ETests.Sendeplan_ClipFillBlock_ShowsBlockCardAndDetailOverlay`. Alle drei sind im Ausgangszustand grün ([inventory/tests.md](inventory/tests.md)).

## Offene Punkte aus der Anforderung (Befunde)

1. **Anzahl der 13 Pakete:** Im Repository sind 14 verschiedene `Microsoft.*`-IDs direkt referenziert. Die Release Notes (Schritt 1, Nachtrag) sprechen von 13 direkten plus 2 nur transitiv erreichten Paketen (`Microsoft.Bcl.Cryptography`, `Microsoft.Extensions.Validation`), die direkt gepinnt wurden. Die Zählung ist im Repository nicht eindeutig nachvollziehbar.
2. **msTools-Versionen:** Die Quelle für eine neuere Version ist nicht im Repository und nicht erreichbar geprüft. `dotnet list package --outdated` meldet beide Pakete als „Nicht in den Quellen gefunden“.
3. **Modellvergleich:** Ergebnis liegt vor (keine Änderung). Eine Schemaänderung durch die Anhebung ist erst nach dem Wechsel zu prüfen.
4. **Serilog:** Serilog-Pakete stehen auf `10.0.0` / `10.0.1`; NuGet liefert `11.0.1` (`Serilog.AspNetCore`, `Serilog.Settings.Configuration`), Sinks `6.1.2` / `8.0.0`. Sie sind außerhalb des Microsoft-Scopes.
5. **Hot-Reload-Ausnahme (Schritt 1):** `VideoWebPlayer.csproj` setzt `EnableHotReloadInRuntimeConfigDevFile=false` für Debug. Dies ist eine Build-Eigenschaft, die beim TFM-Wechsel erhalten bleiben muss.
6. **Dokumentationsdatei:** `docs/features.md` existiert nicht (siehe Anforderung, offene Frage 9); nicht geprüft.

## Details

- [Projekte, Zielframeworks und Paketreferenzen](inventory/pakete.md): alle `.csproj`, NuGet-Quellen, `global.json`, `lib/packages`, Ergebnisse von `--vulnerable` und `--outdated`, Warnungsstatistik.
- [Datenmodell, Migrationen und Backup-Datenstruktur](inventory/models.md): `ApplicationDbContext`, Identity-Basis, Migrationsbestand, Modellvergleich, `VideoWebPlayerBackupData`.
- [Logik und Start](inventory/logic.md): Migrationsaufruf beim Start, Backup-Lese-/Schreiblogik.
- [CI-Workflows, README und Release Notes](inventory/ci.md): Jobs, SDK-Pinning, Playwright-Pfade, Publish-Befehle, Badge.
- [Tests und Test-Ausgangszustand](inventory/tests.md): Testläufe, Befehle, Ergebnisse, Nachweise unter `inventory/test-results/`, Testklassen.

Nicht angelegt, weil nicht relevant:
- `enums.md` und `interfaces.md`: Die Anforderung ändert keine Enum-Werte oder Interface-Verträge.
- `querschnitt.md`: Die Anforderung ist eine Framework- und Paketanhebung und ändert keine projektweite Laufzeit-Konvention (Pfadaufbau, Auth-Schema, Serialisierung o. ä.).
