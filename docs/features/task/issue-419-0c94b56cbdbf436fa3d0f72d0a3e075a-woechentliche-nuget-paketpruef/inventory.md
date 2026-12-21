# Bestandsaufnahme: Wöchentliche NuGet-Paketprüfung 2026-W52 (Issue #419)

Analysiert wurde der gesamte NuGet-/Build-/Testbestand der `VideoPlayer.sln` auf dem Branch `task/issue-419-...` (Commit `35a6fd66`, exakt der Stand von `origin/staging` — 0 Commits Abstand in beide Richtungen), bezogen auf die wöchentliche Paketprüfung laut `requirement.md`. Keine Bewertungen, nur Fakten.

## Zusammenfassung

- Alle sechs Projekte zielen auf `net11.0` (SDK 11.0.101 laut `global.json`, lokal wie installiert). Die .NET-11-Migration ist auf `staging` abgeschlossen; `staging` hat sich seit dem Vorzyklus **nicht** grundlegend geändert — der Präzedenzfall aus Issue #410 (Merge/Teilscope verwerfen) greift derzeit nicht (offene Frage 4 der Anforderung).
- Paketbestand ist durchgehend auf der Microsoft-/Serilog-11.0.1-Zuglinie mit mehreren dokumentierten transitiven Security-/Konsistenz-Pins (`Microsoft.Bcl.Cryptography` 11.0.1 wegen GHSA-jhxf-6qff-p2jg, `Microsoft.IdentityModel.Protocols.OpenIdConnect` über `$(IdentityModelVersion)` = 8.25.0, elf bunit-Konsistenz-Pins im Testprojekt). Jede Festlegung ist im csproj mit Begründungskommentar und Entfernungsbedingung versehen.
- Security-Ausgangslage: Der wöchentliche Scan `security-scan.yml` vom 2026-12-21 (Run 50792500030) ist **erfolgreich** gelaufen; das Artefakt `vulnerable-packages-scan` ist verfügbar und zeigt null Befunde in allen sechs Projekten (offene Frage 3 der Anforderung). Der eigene lokale Scan `--vulnerable --include-transitive` bestätigt null Befunde; `--deprecated` ebenfalls null Befunde.
- Outdated-Befund (direkte Pakete): nur `QRCoder` 1.9.0 → 1.10.0, `Serilog.Sinks.File` 7.0.0 → 8.0.0, `Microsoft.Playwright` 1.65.2 → 1.66.1 sowie die internen `msTools`-Pakete (nur lokaler Feed). Alle drei Update-Kandidaten sind bereits die bekannten Rückstellungen des Vorzyklus.
- Werkzeugbefund: `dotnet list package --outdated --include-transitive` bricht mit SDK 11.0.101 mit `error: Sequence contains no matching element` (Exit 1) ab; die transitive Outdated-Auswertung ist auf diesem Stand so nicht verfügbar.
- Test-Ausgangszustand: voller ungefilterter Lauf der zentralen Testsuite auf diesem Stand — 3097/3100 bestanden, 2 begründet übersprungen, 1 Fehlschlag (`TVSenderAdminE2ETests.Admin_CreateEditDeactivateDeleteRule`, E2E strict-mode-violation durch einen zweiten, vom Hintergrund-Worker erzeugten verdrängten Sendeplatz; dreimal isoliert wiederholt, alle bestanden, Test unverändert). `tools/MarkdownLinkCheck.Tests`: 6/6 grün. Details und Nachweise: [Tests](inventory/tests.md).
- Rückstellkandidaten des Vorzyklus (für diesen Zyklus wieder relevant): `QRCoder` 1.10.0 (veröffentlicht 2026-12-19, 7-Tage-Reifezeit zum Prüfdatum 2026-12-21 noch nicht erfüllt), Playwright-1.66-Linie (Breaking Changes; 1.66.1 vom 2026-12-18, ebenfalls noch nicht gereift), `SharpCompress` 1.0.0 (unlisted/deprecated), `Serilog.Sinks.File` 8.x (ungeprüfter Major), `SQLitePCLRaw` 3.53.4.1-pre1 (nur Pre-release), `msTools.*` (Scope-Ausschluss).

## Details

- [Paketbestand aller Projekte inkl. Versionsvariablen und Begründungskommentare](inventory/pakete.md)
- [Konfiguration: NuGet.config, lokaler Feed, global.json, Zielframework, EF/Backup-Regelwerk](inventory/konfiguration.md)
- [CI-Workflows: security-scan, pr-staging-ci, staging-ci, release](inventory/ci.md)
- [Vorzyklus 2026-W51: umgesetzte Updates und zurückgestellte Kandidaten](inventory/vorzyklus.md)
- [Paketscan-Ausgangslage (restore/vulnerable/deprecated/outdated) mit Log-Nachweisen](inventory/scans.md)
- [Repository-Regeln aus AGENTS.md und globalen Regeln](inventory/regeln.md)
- [Tests: Infrastruktur und Test-Ausgangszustand](inventory/tests.md)

Eine Querschnittsanalyse im Sinne einer projektweiten Konventionsänderung entfällt: Die Anforderung ändert keine projektweite Konvention, sondern prüft und pflegt Paketversionen zentral in den csproj-Dateien.
