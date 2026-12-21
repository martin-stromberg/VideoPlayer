# Kandidatenbewertung und Entscheidungen — Prüfzyklus 2026-W52 (Issue #419)

Bewertungsdatum (tatsächliches Umsetzungs-/Entscheidungsdatum): **2026-12-21**.
Prüfstand: Branch `task/issue-419-...` auf Commit `35a6fd66` (= `origin/staging`, kein Abstand), SDK `11.0.101`, Zielframework `net11.0`.
Recherchequellen: nuget.org-Registration v3 (`https://api.nuget.org/v3/registration5-gz-semver2/{paket}/index.json` bzw. `{version}.json`), abgerufen am 2026-12-21; Release Notes auf GitHub (URLs je Kandidat). Vollständiges Maschinenprotokoll aller 147 eindeutigen Pakete: `registration-abgleich.csv` (gleiches Verzeichnis).

## Ausgang: **(a)** — genau ein Update ist umsetzbar und wurde umgesetzt (`Serilog.Sinks.File` 8.0.0).

## 1. Entscheidungstabelle direkte Kandidaten

| Paket | alt | neu | Entscheidung | Veröffentlichung (neueste gelistete stabile) | Reife zum 2026-12-21 | Grund / Beleg | Quelle |
|-------|-----|-----|--------------|-----------------------------------------------|----------------------|----------------|--------|
| `Serilog.Sinks.File` | 7.0.0 | 8.0.0 | **UMGESETZT** | 2026-12-04 | 17 Tage — erfüllt | Alle verbindlichen Kriterien erfüllt, siehe Abschnitt 2 | Registration + github.com/serilog/serilog/releases (Serilog.Sinks.File/v8.0.0) |
| `QRCoder` | 1.9.0 | 1.10.0 | **ZURÜCKGESTELLT** | 2026-12-19 | 2 Tage — **nicht erfüllt** (reif ab 2026-12-26) | Reifezeit zum Bewertungsdatum 2026-12-21 nicht erreicht; Neubewertung nächster Zyklus | Registration qrcoder/index.json |
| `Microsoft.Playwright` | 1.65.2 | 1.66.1 | **ZURÜCKGESTELLT** | 2026-12-18 | 3 Tage — nicht erfüllt (reif ab 2026-12-25) | Primär: dokumentierte Breaking Changes der 1.66-Linie (siehe Abschnitt 3); nebenbei unreif. Keine Security-Relevanz | Registration + github.com/microsoft/playwright-dotnet/releases/tag/v1.66.0 |
| `SQLitePCLRaw.lib.e_sqlite3` | 3.53.3 | — | **ZURÜCKGESTELLT** (kein stabiler Nachfolger) | 3.53.3 vom 2026-07-06 ist selbst die neueste gelistete stabile Version | — | Neuer ist nur `3.53.4.1-pre1` (2026-10-07, Pre-release) — Regel: keine Pre-release-Erhöhung ohne stabile Alternative | Registration sqlitepclraw.lib.e_sqlite3/index.json |
| `SharpCompress` | 0.50.12 | — | **KEIN UPDATE ERFORDERLICH** | 0.50.12 vom 2026-11-25 ist die neueste gelistete stabile Version | — | Verifiziert: `1.0.0` ist **unlisted + deprecated** (Registration: `listed=false`, `published=1900-01-01`, deprecation gesetzt); `0.51.0-beta.454` nur Pre-release | Registration sharpcompress/index.json |
| `msTools.Backup` 1.1.0-RC.4 / `msTools.Updater` 1.0.0-rc.1 | — | — | **AUSGESCHLOSSEN** | — | — | Scope-Ausschluss: interner Feed `lib/packages`, interner Freigabeprozess; an nuget.org nicht vorhanden („Nicht in den Quellen gefunden") | scan-outdated-direct.txt |
| Übrige direkte Pakete (Microsoft-`11.0.x`-Zuglinie, `Serilog.AspNetCore`/`Settings.Configuration` 11.0.1, `Serilog.Sinks.Console` 6.1.2, Testzug `Microsoft.NET.Test.Sdk` 18.13.0 / `xunit.v3.mtp-off` 4.0.4 / `xunit.runner.visualstudio` 4.0.2, `bunit` 2.15.2, `Moq` 4.21.0, `SkiaSharp`-Paar 4.159.0, `SSH.NET` 2026.0.1, IdentityModel-Familie 8.25.0, `Makaretu.Dns.Multicast.New` 0.38.0, `Nito.AsyncEx` 5.1.2, `Microsoft.Bcl.Cryptography` 11.0.1-Pin, `Microsoft.Extensions.Http` 11.0.1, `coverlet.collector` 10.1.1, `Microsoft.AspNetCore.Mvc.Testing`/`EFCore.InMemory`/`EFCore.Sqlite`/`Microsoft.Extensions.Validation` + elf bunit-Konsistenz-Pins 11.0.1) | — | — | **KEIN UPDATE ERFORDERLICH** | jeweils neueste gelistete stabile Version bereits aufgelöst | — | Vollständig über den Registration-Abgleich verifiziert (147/147 Pakete, 0 Abfragefehler): keine dieser Zuglinien weist einen neueren gelisteten stabilen Stand auf; neuere Stände existieren nur als Pre-release (`*-dev-*` der Serilog-Linie, `2.8.0-beta` von BouncyCastle u. a.) und sind nach Regel keine Update-Ziele | registration-abgleich.csv |

## 2. `Serilog.Sinks.File` 8.0.0 — Nachweis der verbindlichen Kriterien (alle erfüllt)

1. **Reifezeit:** Veröffentlicht 2026-12-04T06:31:58Z (Registration `serilog.sinks.file/8.0.0.json`); Bewertungsdatum 2026-12-21 → 17 Tage > 7 Tage. ✔
2. **Release Notes ohne relevante Breaking Changes:** Release `Serilog.Sinks.File/v8.0.0` (github.com/serilog/serilog/releases, abgerufen 2026-12-21) enthält ausschließlich: #368 `ObjectDisposedException`-Race beim periodischen Flush entschärft, #366/#364 Dokumentation/XDOC, #356 Sink flusht bei `Fatal`-Events immer (Verhaltensverbesserung, keine Konfigurationsbrechung), #357 Build-Umstellung, serilog/serilog#2301 Build-/Publishing-Umzug ins serilog-Monorepo (das alte Repo `serilog-archive/serilog-sinks-file` wurde am 2026-12-04 archiviert — der Major-Sprung erklärt sich aus der Repo-Konsolidierung/Versionsangleichung, nicht aus API-Brüchen). **TFM-Vergleich:** 7.0.0: net462/net471/net6.0/net8.0/net9.0/netstandard2.0 → 8.0.0: dieselben **plus net10.0** — keine TFM entfernt, für `net11.0` ohnehin irrelevant. ✔
3. **Anwendungsbezug geprüft:** Die Senke wird ausschließlich deklarativ über `Serilog.Settings.Configuration` konfiguriert (`appsettings.json`: `rollingInterval: Day`, `retainedFileCountLimit: 3`); kein direkter API-Aufruf im Code — kein Compile-/API-Risiko. ✔
4. **Lizenz:** `Apache-2.0` unverändert (Registration catalogEntry `licenseExpression`, 7.0.0 wie 8.0.0). ✔
5. **Kompatibilität mit `Serilog.AspNetCore` 11.0.1:** dessen nuspec verlangt `Serilog.Sinks.File [7.0.0, )` — oberer offen, 8.0.0 zulässig; die eigene Abhängigkeit `Serilog [4.4.2, )` deckt sich mit der aufgelösten Serilog-Version 4.4.2. ✔
6. **Restore/transitive Auflösung:** `dotnet restore` nach dem Update Exit 0; transitive Serilog-Kette unverändert (Serilog 4.4.2, Extensions.Hosting/Logging 11.0.1, Formatting.Compact 3.1.0, Sinks.Debug 3.0.1) — keine unerwarteten Auflösungsänderungen. ✔
7. Release-Build und volle Testsuite: Builds siehe `build-*.txt` (Exit 0); der volle ungefilterte Testlauf folgt im separaten Verifikationsschritt vor dem PR (Lifecycle-Aufteilung) — bei einem dortigen regressiven Befund ist dieser Kandidat zurückzunehmen.

## 3. `Microsoft.Playwright` 1.66.x — Breaking-Change-Befund (Zurückstellungsgrund)

Quelle: github.com/microsoft/playwright-dotnet/releases/tag/v1.66.0 (abgerufen 2026-12-21). Für die Testinfrastruktur (`ChromiumTestLauncher`, E2E-Suite) potenziell relevante Breaking Changes der 1.66-Linie:

- **Event-Handler, Route-Handler, Bindings und Wait-Predicates laufen jetzt auf einem dedizierten Thread pro Verbindung** — dieser erbt den `ExecutionContext` des Aufrufers nicht (AsyncLocal-Werte gehen verloren); blockierendes `.Result`/`.Wait()` auf Playwright-Aufrufen in Handlern ist verboten. Das ist ein strukturelles Verhaltensrisiko für jede E2E-Infrastruktur mit Routen/Handlern und muss gegen `ChromiumTestLauncher` und die Suite geprüft werden, bevor eine Übernahme überhaupt erwogen werden kann.
- `Locator.WaitForFunctionAsync()` wertet jetzt Promises des Prädikats aus (Semantikänderung bei async-Prädikaten).
- Cookies mit `Url` erhalten den RFC-6265-Standardpfad ohne letzten Slash (Sichtbarkeitsänderung).
- Aria-Snapshots enthalten `[required]`; accessible names von `<option>`/`<optgroup>` ändern sich — Snapshot-Erwartungen können brechen.
- Das ungenutzte Interface `IPlaywrightAssertions` wurde entfernt.

Zusätzlich ist 1.66.1 (2026-12-18) zum Bewertungsdatum unreif. **Nächster Schritt:** gesonderte Bewertung/eigenes Vorhaben für die 1.66-Linie nach Reife (frühestens nächster Zyklus 2027-W01), inklusive Analyse der Handler-/AsyncLocal-Nutzung der eigenen Testinfrastruktur. Keine Security-Relevanz (kein Advisory-Befund).

## 4. Transitive Veraltungsprüfung — Gesamtbefund

- **Umfang:** 147 eindeutige Pakete (231 Projektzeilen) vollständig gegen die nuget.org-Registration abgeglichen, **0 Abfragefehler**; Protokoll `registration-abgleich.csv`.
- **Werkzeugbefund:** `dotnet list VideoPlayer.sln package --outdated --include-transitive` bricht reproduzierbar mit Exit 1 / `error: Sequence contains no matching element` ab (NuGet/Home#15134) — Nachweis `scan-outdated-transitive-toolbug.txt`. Der dokumentierte Workaround `--include-prerelease` liefert Exit 0 mit vollständiger Liste (35 Paketzeilen) — Nachweis `scan-outdated-transitive-workaround.txt`. Restrisiko für Folgezyklen: Der Workaround beruht auf nicht spezifiziertem SDK-Verhalten und könnte in künftigen SDK-Versionen entfallen/anders wirken (SDK-Fix in 11.0.2xx erwartet); der paketweise Registration-Abgleich ist davon unabhängig und trägt die Prüfung im Zweifel allein.
- **Konsistenzprobe:** Alle 26 skriptseitig gemeldeten Veraltungen sind in der Workaround-Scan-Liste enthalten (26/26, maschinell geprüft) — keine unerklärte Abweichung.

### Bewertungstabelle transitive Abweichungen (gruppiert nach Familie/Zuglinie)

Regel: Transitive Pakete werden durch ihre direkten Eltern/Zuglinien gesteuert; eigenständiges Handeln nur bei Security-Relevanz (hier nicht gegeben — vulnerable-Scan null Befunde), bei verfügbarem Eltern-Update oder bei deprecated/unlisted aufgelöster Version (beides hier nicht gegeben — der Registration-Abgleich fand **keine** unlisted/deprecated aufgelöste Version). Ergebnis für alle Gruppen: **„kein Update erforderlich — durch Zuglinie/direkte Referenz gesteuert"**.

| Familie / Paket | aufgelöst | neueste gelistete stabile | Steuernde Zuglinie / Einordnung |
|-----------------|-----------|---------------------------|----------------------------------|
| `SQLite` | 3.53.4 | 3.55.0 (2026-12-07) | Nativ-Abhängigkeit der `SQLitePCLRaw`-Linie: Das verwendete `SQLitePCLRaw.lib.e_sqlite3` 3.53.3 zieht `SQLite` 3.53.4; die Version wird vom SQLitePCLRaw-Bundle gesteuert, nicht eigenständig angehoben. Nebenbefund (dokumentiert, keine Aktion): `SQLite` 3.55.0 ist aktueller als die gesamte `lib.e_sqlite3`-Linie. |
| `Nito.Cancellation` 1.1.2→1.2.0, `Nito.Collections.Deque` 1.1.1→1.2.1, `Nito.Disposables` 2.2.1→2.5.0 | — | (2023-12) | Transitive Teile von `Nito.AsyncEx` 5.1.2 (direkte Referenz, selbst aktuell). Kein eigenständiger Handlungsbedarf; ein Versionsgleich erfolgt nur mit einem Eltern-Update. |
| `System.Composition*` (6 Pakete: AttributedModel, Convention, Hosting, Runtime, TypedParts + Metapaket) | 10.0.1 | 11.0.1 (2026-12-08) | **Buildzeit-only**: PrivateAssets-Kette `Microsoft.EntityFrameworkCore.Tools`/`Design` (MEF für `dotnet-ef`); kein Laufzeitbestandteil der Anwendung. Ein Zug erfolgt mit einem EF-Tools-Update, nicht eigenständig. |
| `Microsoft.Bcl.AsyncInterfaces` | 6.0.0 | 11.0.1 | Transitiv (u. a. über xunit/bunit-Ketten); keine Security-Relevanz, Auflösung folgt den Eltern. |
| `Microsoft.Win32.SystemEvents` / `System.Drawing.Common` | 6.0.0 | 11.0.1 | Transitiv; auf Windows nur Legacy-Zug älterer Abhängigkeiten. Kein eigenständiger Zug — Auflösung folgt den Eltern; keine Advisory-Betroffenheit. |
| `Microsoft.Build.Framework`/`Microsoft.NET.StringTools` 18.9.6→18.13.1, `Microsoft.CodeAnalysis*` 5.9.0→5.13.0 (inkl. Analyzers 5.9.0-1.26328.17→5.13.0), `Microsoft.VisualStudio.SolutionPersistence`, `Mono.TextTemplating` u. a. | — | — | **Buildzeit-only**: Buildkette der EF-Tools/Humanizer-Design-Time-Werkzeuge; kein Laufzeitbestandteil. Wird ausschließlich mit Eltern-Updates der EF-Tools mitgezogen. |
| `AngleSharp` 1.10.1→1.11.2, `AngleSharp.Css` 1.4.1→1.6.0 | — | (1.11.2: 2026-12-18) | **Test-only**, transitiv via `bunit` 2.15.2 (direkte Referenz, aktuell). Zusätzlich: AngleSharp 1.11.2 ist zum Bewertungsdatum erst 3 Tage alt. Kein eigenständiger Zug. |
| `QRCoder` (transitiv im Testprojekt) | 1.9.0 | 1.10.0 | Wird durch die direkte Referenz im Hauptprojekt gesteuert — Entscheidung siehe direkter Kandidat (zurückgestellt, Reifezeit). |
| `Serilog.Sinks.File` (transitiv im Testprojekt) | 7.0.0→8.0.0 | 8.0.0 | Zieht mit der umgesetzten direkten Referenz automatisch auf 8.0.0 nach — im Testprojekt nach dem Update aufgelöst 8.0.0. |
| `BouncyCastle.Cryptography` 2.7.0, `Serilog` 4.4.2, `Serilog.Extensions.*` 11.0.1, `SharpCompress` 0.50.12 u. a. im Workaround-Scan | — | — | Erscheinen im Workaround-Scan nur wegen **Pre-release**-Neuständen (`2.8.0-beta.349`, `*-dev-*`, `0.51.0-beta.454`); der Registration-Abgleich bestätigt: neueste gelistete **stabile** Version ist jeweils bereits aufgelöst → kein Update erforderlich. |

### Entfernungsbedingungen der vorhandenen Pins (geprüft, Entfernen ist nicht Scope)

- **`Microsoft.Bcl.Cryptography` 11.0.1-Pin weiterhin erforderlich:** nuspec von `Microsoft.IdentityModel.Tokens` 8.25.0 verlangt weiterhin nur `Microsoft.Bcl.Cryptography [10.0.2, )` (Registration `microsoft.identitymodel.tokens/8.25.0.json`, abgerufen 2026-12-21) — ohne Pin würde die von GHSA-jhxf-6qff-p2jg betroffene 10.0.2 aufgelöst. Pin bleibt.
- **Elf bunit-Konsistenz-Pins weiterhin erforderlich:** nuspec von `bunit` 2.15.2 (Ziel-TFM net11.0) verlangt für die betroffenen `Microsoft.AspNetCore.*`/`Microsoft.JSInterop*`-Pakete weiterhin nur `[11.0.0, )` statt 11.0.1 (Registration `bunit/2.15.2.json`, abgerufen 2026-12-21). Pins bleiben.
- **IdentityModel-Familienpin (`$(IdentityModelVersion)` 8.25.0):** unverändert gültig; JwtBearer 11.0.1 verlangt weiterhin nur >= 8.19.2 (unverändert zum Vorzyklus).

## 5. Rahmendaten und Restrisiken

- Direkte Pakete geprüft: 24 direkte Referenzen über alle sechs Projekte (davon 2 Scope-Ausschluss `msTools.*`); transitive Pakete: 147 eindeutige Gesamtbestand inkl. direkter.
- Vulnerable-Scan (`--vulnerable --include-transitive`): **null Befunde** in allen sechs Projekten — eigenständig bestätigt, deckt sich mit dem CI-Artefakt `vulnerable-packages-scan` (Run 50792500030). Deprecated-Scan (direkt **und** `--include-transitive`): **null Befunde**.
- Restrisiken: (1) Serilog.Sinks.File-8.0.0-Übernahme steht unter dem Vorbehalt des noch folgenden vollen Testlaufs (separater Verifikationsschritt); (2) SDK-Workaround-Abhängigkeit für den transitiven Outdated-Scan (siehe Abschnitt 4); (3) der preexisting Playwright-Flake `TVSenderAdminE2ETests.Admin_CreateEditDeactivateDeleteRule` ist kein Paketbefund und wird im Testschritt ehrlich ausgewiesen.
