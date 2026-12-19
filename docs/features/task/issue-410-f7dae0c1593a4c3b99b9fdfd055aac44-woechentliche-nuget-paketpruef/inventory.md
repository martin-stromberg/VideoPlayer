# Bestandsaufnahme: Wöchentliche NuGet-Paketprüfung (Issue #410)

Bestandsaufnahme der NuGet-Abhängigkeiten, CI-/Scan-Infrastruktur, Testinfrastruktur und Dokumentationskonventionen der `VideoPlayer.sln` auf dem Prüfstand `staging`-Spitze `59dee0a` — bezogen auf die übersetzte Anforderung `requirement.md` (wöchentlicher NuGet-Prüfzyklus, automatisch erzeugtes Issue #410, 2026-W51).

## Zusammenfassung

- **Sechs Projekte** in der Solution, alle `net10.0`: `VideoWebPlayer` (Web), `VideoWebPlayer.Client`, `VideoWebPlayer.Tests`, `tools/MarkdownLinkCheck`, `tools/MarkdownLinkCheck.Tests`, `tools/SecretScan`. Keine zentrale Paketverwaltung; Versionen stehen in den `.csproj`-Dateien. Details: [inventory/pakete.md](inventory/pakete.md).
- **Lokale Paketquelle** `lib/packages` (in `NuGet.config`) mit den einzigen internen Paketen `msTools.Backup` 1.1.0-RC.4 und `msTools.Updater` 0.11.0-rc.6 (beide Pre-release, nur lokal; `dotnet list --outdated` kann sie nicht bewerten: „Nicht in den Quellen gefunden").
- **Vier vulnerable Paketbefunde auf dem Prüfstand** (lokaler Scan, deckungsgleich mit dem fehlgeschlagenen Wochenscan der CI vom 2026-12-14): `Microsoft.Bcl.Cryptography` 10.0.2 (High, transitiv), `Microsoft.Extensions.Identity.Core` 10.0.15 (Moderate+High, transitiv), `Microsoft.Extensions.Validation` 10.0.13 (High, transitiv), `Microsoft.AspNetCore.Identity.EntityFrameworkCore` 10.0.15 (Moderate, direkt). Da die Scan-Logik Gate 2 der PR-CI ist, würde ein PR auf diesem Stand am Security-Gate scheitern. Keine deprecated-Pakete gemeldet.
- **Veraltete Pakete** sind vorhanden, darunter die Microsoft-Zugpakete 10.0.15 → 11.0.1 (Major-Linie), Serilog-Gruppe (teils Major), `SkiaSharp`-Paar 4.158.0 → 4.159.0, `System.IdentityModel.Tokens.Jwt` 8.23.0 → 8.25.0, `QRCoder` 1.9.0 → 1.10.0, `Microsoft.NET.Test.Sdk` 18.12.0 → 18.13.0. **Auffälligkeit:** Die neuesten Microsoft-Versionen (11.x) gehören zur .NET-11-Linie, während das Projekt auf `net10.0` zielt und die CI .NET 10 pinnt — die eigentliche Bewertung (z. B. 10.0.x-Patches statt 11.x) ist nicht Teil dieser Bestandsaufnahme.
- **Infrastrukturproblem beim Inventar-Werkzeug:** `dotnet list package --outdated` bricht solution-weit und für `VideoWebPlayer.Tests` mit `error: Sequence contains no matching element` ab; für `VideoWebPlayer.Tests` liegt daher kein vollständiger Outdated-Befund vor.
- **Branch-Kontext:** Task-Branch = `staging`-Spitze; `staging` ist 8 Commits vor `main`, keine Divergenz in Gegenrichtung. Zielbranch für Umsetzungs-PRs ist `staging`. Details: [inventory/ci.md](inventory/ci.md).
- **Testinfrastruktur:** xunit.v3-4.x auf VSTest-Weg (frisch migriert, PR #409), Lane-Trennung deterministisch (blockierend, Coverage-Gate 70 %) vs. `OsInterface` (best-effort, Playwright/ffmpeg/Ports/Dateibanken). Details: [inventory/testinfrastruktur.md](inventory/testinfrastruktur.md).
- **EF-/native Abhängigkeiten:** 87 EF-Migrationen + Model-Snapshot, SQLite als Produktivprovider mit benutzerdefinierter Funktion `lower_invariant`, `SQLitePCLRaw.lib.e_sqlite3` direkt gepinnt, `SkiaSharp` mit nativen Assets für RID-spezifische Verpackung (`release-win-x64`/`release-linux-x64`).

**Test-Ausgangszustand:** siehe [inventory/tests.md](inventory/tests.md) — Kurzfassung: deterministische Lane (2581 Tests) und `MarkdownLinkCheck.Tests` (6 Tests) lokal vollständig **grün**, keine nachgewiesenen Testfehler; die ungefilterte Volllauf-Variante inklusive OS-/E2E-Lane wurde nach ca. 13 Minuten abgebrochen (lokal nicht in vertretbarer Zeit abschließbar; die dabei beobachteten E2E-Fehlschläge unter Volllast sind keine belegbaren preexisting Fehler im Sinne der Nachweisregel). Die OS-Lane selbst wurde nicht standardkonform ausgeführt — über ihren Zustand wird keine Aussage getroffen.

## Details

- [Projekte, Paketreferenzen und Paketquellen](inventory/pakete.md) — Frameworks, alle Paketversionen, lokaler Feed, Scan-Rohbefunde
- [CI-/Security-Scan-Workflows und Branch-/Staging-Kontext](inventory/ci.md) — Gates, Artefakte, Branch-Lage
- [Testinfrastruktur, EF-/SQLite-/native Abhängigkeiten](inventory/testinfrastruktur.md) — Lanes, Migrationen, native Pakete
- [Dokumentations- und Release-Notes-Konventionen](inventory/dokumentation.md) — RELEASE_NOTES.md, changes.log, Hilfe-/Prozessdoku
- [Tests und Test-Ausgangszustand](inventory/tests.md) — Testläufe, Nachweise, Fehler und Lücken

Hinweis zur Methodik: Diese Bestandsaufnahme trifft bewusst **keine** Update-Entscheidungen. Die Versionsbewertung (insbesondere 10.0.x-Patch vs. 11.x-Major für die Microsoft-Zugpakete sowie die Prüfung von Lizenz/Pflegezustand/Breaking Changes je Paket) ist Gegenstand der Umsetzungsphase.
