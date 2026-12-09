# Anforderung: Migration der Testprojekte auf xunit.v3 4.x

## Fachliche Zusammenfassung

Die beiden Testprojekte `VideoWebPlayer.Tests` und `tools/MarkdownLinkCheck.Tests` sollen kontrolliert von `xunit.v3` 3.2.2 auf die xunit.v3-4.x-Linie aktualisiert werden. Die Migration darf Testentdeckung, Kategorie-/Trait-Filterung, CI-Lanes, TRX-Auswertung, Coverage-Erzeugung und den Flaky-Retry nicht unbeabsichtigt verändern. Vor der Umsetzung ist verbindlich zu entscheiden, ob die Testsuite weiterhin über VSTest (Paket `xunit.v3.mtp-off`) oder bereits über Microsoft.Testing.Platform (MTP) v2 laufen soll. Die Entscheidung ist zu dokumentieren und konsistent umzusetzen.

Herkunft: wöchentliche NuGet-Paketprüfung 2026-W49 (#396).

## Fachlicher Scope

- **Verarbeitungseinheit:** Eine vollständige, versionsgleiche Migration beider Testprojekte (`VideoWebPlayer.Tests` und `tools/MarkdownLinkCheck.Tests`) auf dieselbe xunit-4.x-Zielversion, inklusive der davon abhängigen CI-Workflows und Auswerteskripte. Keine gemischten xunit-3.x-/4.x-Referenzen.
- **Auslösende Ereignisse:** Ergebnis der wöchentlichen NuGet-Paketprüfung; Umsetzung als einmalige, kontrollierte Migration — kein wiederkehrender Laufzeitablauf, keine Nutzerinteraktion in der Anwendung.
- **Erwartete Wirkung:** Sichtbares Ergebnis ist eine weiterhin vollständig grüne und funktional unveränderte Testinfrastruktur auf xunit.v3 4.x: alle CI-Lanes laufen, TRX- und Coverage-Artefakte werden erzeugt und ausgewertet, der Flaky-Retry funktioniert, die entdeckten Testanzahlen je Lane sind vor/nach der Migration dokumentiert und ohne unerklärten Testverlust. Die getroffene Plattform-Entscheidung (VSTest vs. MTP v2) ist im PR oder in den Lifecycle-Artefakten dokumentiert.
- **Umgang mit fehlenden Objekten:** Nicht zutreffend (Infrastruktur-Migration ohne fachliche Laufzeitobjekte). Die konkrete xunit-Zielversion ist unmittelbar vor Umsetzung erneut zu prüfen, da seit 2026-12-04 bereits Core Framework 4.0.4 und Visual-Studio-Adapter 4.0.2 stabil verfügbar sind; die Versionsangaben im Issue-Titel beschreiben nur den Stand der Wochenprüfung.
- **Scope-Ausschlüsse (Nichtziele):**
  - Keine fachliche Um- oder Abschwächung vorhandener Tests und keine Deaktivierung flaky wirkender Tests.
  - Keine Parallelisierungs- oder Native-AOT-Umstellung; diese neuen 4.x-Themen werden nur insoweit geprüft, wie sie die bestehende Suite beeinflussen.
  - Keine vollständige MTP-Infrastrukturmigration innerhalb dieses Issues, sofern dieser Weg nicht vorher ausdrücklich gewählt wird.
  - Die in der Wochenprüfung genannte Zahl von 231 Testdateien ist nicht als verbindliche Abnahmemenge zu verwenden; maßgeblich sind die protokollierten entdeckten Testanzahlen je Lane.

## Ausgangslage und zentraler technischer Befund

Ausgangslage:
- Aktuell eingesetzt: `xunit.v3` 3.2.2, `xunit.runner.visualstudio` 3.1.5 und `Microsoft.NET.Test.Sdk` 18.12.0 in beiden Testprojekten; Zielframework `net10.0`.
- Die CI installiert .NET SDK `10.0.x`; es gibt keine `global.json`; `dotnet test` läuft derzeit im VSTest-Modus.
- Die Workflows `pr-staging-ci.yml`, `staging-ci.yml` und `release.yml` nutzen VSTest-spezifische Argumente und Artefakte: `--filter`, `--logger "trx;LogFileName=..."`, `--collect:"XPlat Code Coverage"` sowie `VideoWebPlayer.Tests/TestResults/*.trx`.
- `scripts/Retry-FlakyTests.ps1` und `scripts/lib/TestDiscovery.ps1` hängen an `dotnet test --list-tests --filter ...` und am TRX-Format.
- Die Kategoriesteuerung basiert auf `[Trait("Category", ...)]`, `Xunit.v3.ITraitAttribute` und den benutzerdefinierten Attributen `OsInterfaceFactAttribute`/`OsInterfaceTheoryAttribute`; `FlakyConventionTests` sichert die Lane-Matrix reflektiv ab.

Zentraler Befund:
- xunit.v3 4.x ist kein mechanisches Patch-Upgrade: Mit 4.0 wurde MTP v1 entfernt, MTP v2 ist Standard. Auf .NET 10+ ist der bisherige VSTest-Fallback über MTP nicht mehr verfügbar; ein unverändertes Ersetzen von `xunit.v3` durch 4.x kann die bestehenden `dotnet test`-Aufrufe brechen oder deren Optionen unerwartet verhalten.
- Für eine Migration bei Beibehaltung von VSTest stellt xunit das Paket `xunit.v3.mtp-off` bereit.
- Der Visual-Studio-Adapter 4.x unterstützt xunit.v3 4.x. Bei Core Framework >= 4.0.3 ist jedoch `xunit.runner.visualstudio` >= 4.0.2 erforderlich, da sonst ein JSON-Parsing-Problem Testergebnisse unabhängig vom Ausgang unterschlagen kann. Die ursprünglich genannte Kombination Core 4.0.3 + Adapter 4.0.1 ist nicht zielführend.

## Betroffene Klassen und Komponenten

- Projektdateien: `VideoWebPlayer.Tests.csproj`, `tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj` (Paketreferenzen `xunit.v3` bzw. `xunit.v3.mtp-off`, `xunit.runner.visualstudio`, ggf. `Microsoft.NET.Test.Sdk`).
- CI-Workflows: `pr-staging-ci.yml`, `staging-ci.yml`, `release.yml` (Filter-, Logger-, Coverage-Argumente und Artefaktpfade).
- Skripte: `scripts/Retry-FlakyTests.ps1`, `scripts/lib/TestDiscovery.ps1` (Testentdeckung und TRX-Auswertung).
- Testinfrastruktur-Code: benutzerdefinierte Attribute `OsInterfaceFactAttribute`/`OsInterfaceTheoryAttribute`, Verwendungen von `Xunit.v3.ITraitAttribute` und `[Trait("Category", ...)]`; Konventionstest `FlakyConventionTests`.
- Bei Wahl von MTP v2 zusätzlich: neue `global.json` sowie Dokumentation.
- Tests: bestehende Suite als Ganzes; keine neuen fachlichen Testklassen, aber Baseline-/Vergleichsprotokolle der entdeckten Testanzahlen je Lane.

## Implementierungsansatz

1. Release Notes von xunit.v3 4.0.0 bis zur gewählten Zielversion sowie des Visual-Studio-Adapters 4.x auf Breaking Changes prüfen, insbesondere Extensibility-APIs, Trait-/Discovery-Verhalten, Parallelisierung und MTP-/VSTest-Integration.
2. Entscheidung VSTest (`xunit.v3.mtp-off`) versus MTP v2 treffen und im PR oder in den Lifecycle-Artefakten dokumentieren.
3. Beide Testprojekte versionsgleich und ohne gemischte xunit-3.x-/4.x-Referenzen aktualisieren; bei Core Framework >= 4.0.3 mit VSTest-Adapter mindestens `xunit.runner.visualstudio` 4.0.2 referenzieren.
4. Vor der Migration eine Baseline erfassen: entdeckte und ausgeführte Testanzahl je CI-Filter, Ergebnisstatus, TRX-/Coverage-Artefakte und ungefähre Laufzeit.
5. Nach der Migration dieselben Werte erfassen und Abweichungen erklären.
6. Die exakten CI-Pfade verifizieren:
   - reguläre Lane: `--filter "Category!=E2E&Category!=OsInterface"`
   - OS-Interface-Lane: `--filter "Category=OsInterface"`
   - Release-Gate: `--filter "Category!=OsInterface"`
7. TRX-Erzeugung und -Auswertung, Coverage-Erzeugung und den Flaky-Retry (`scripts/Retry-FlakyTests.ps1`) gegen die neue Version verifizieren.
8. Bei Wahl des MTP-Weges Workflows und Skripte ausdrücklich auf MTP-Argumente umstellen; VSTest-spezifische Optionen dürfen nicht still ignoriert werden.

## Konfiguration

Keine Anwendungskonfiguration betroffen. Plattformwahl (VSTest vs. MTP v2) ist eine Build-/CI-Konfiguration; bei MTP v2 wird u. a. eine `global.json` benötigt.

## Abnahmekriterien (aus der Anforderung übernommen)

- Die Entscheidung für VSTest (`xunit.v3.mtp-off`) oder MTP v2 ist dokumentiert und in den Projekten konsistent umgesetzt.
- Beide Testprojekte verwenden dieselbe xunit-4.x-Zielversion; bei Einsatz des VSTest-Adapters mit Core Framework >= 4.0.3 ist `xunit.runner.visualstudio` >= 4.0.2 referenziert.
- `dotnet build VideoPlayer.sln` ist in Debug und Release fehlerfrei.
- `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` ist vollständig in Release erfolgreich; zusätzlich laufen die oben genannten CI-Filter in Release erfolgreich.
- `dotnet test tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj` ist erfolgreich.
- Die entdeckten Testanzahlen je Lane vor und nach der Migration sind dokumentiert; es gibt keinen unerklärten Testverlust.
- Kategorien/Traits werden weiterhin erkannt; `FlakyConventionTests` ist grün, und `OsInterface`-Attribute landen in den erwarteten Filtern.
- TRX-Artefakte werden erzeugt und von den vorhandenen Skripten ausgewertet; Coverage wird in der regulären Lane weiterhin erzeugt.
- Die CI-Pipelines sind grün; neue Analyzer-, Build- oder NuGet-Warnungen sind entweder behoben oder ausdrücklich begründet.
- Bei Wahl von MTP v2 sind `global.json`, Workflows, Retry-/Auswerteskripte und Dokumentation konsistent aktualisiert; bei Wahl von VSTest bleiben diese Pfade nachweisbar funktionsfähig.

## Offene Fragen

1. **Plattform-Entscheidung (verbindlich vor Implementierung zu klären):** Gilt für dieses Issue der konservative Weg (VSTest via `xunit.v3.mtp-off`, empfohlener kleiner Migrationsumfang) oder der strategische Weg (Umstellung auf MTP v2 mit `global.json`, neuen Filter-/TRX-/Coverage-/Retry-Aufrufen und IDE-/Runner-Prüfung)? Ohne diese Festlegung ist die Implementierung nicht eindeutig; die Anforderung empfiehlt den konservativen Weg und schlägt vor, MTP v2 ggf. als eigenes Folgevorhaben zu planen.
2. **Konkrete Zielversion:** Welche 4.x-Zielversion (Core Framework und Adapter) ist zum Umsetzungszeitpunkt die neueste stabile kompatibelste Kombination? (Stand der Wochenprüfung: 4.0.4/4.0.2 verfügbar; vor Umsetzung erneut zu prüfen.)
