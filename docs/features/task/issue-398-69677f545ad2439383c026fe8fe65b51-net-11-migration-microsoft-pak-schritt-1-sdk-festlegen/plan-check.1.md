# Plan-Gegenprüfung

## Ergebnis

**Status:** Plan lückenhaft

## Abgleich Akzeptanzkriterien

Prüfbasis: Abschnitt „Erwartete Wirkung“, Scope-Ausschlüsse, Implementierungsansatz und offene Fragen aus `requirement.md`
sowie die zwei Abweichungen aus `docs/projects/…/acceptance-schritt-1.md`.

| Akzeptanzkriterium | Umsetzung im Plan | Testnachweis im Plan | Status |
|--------------------|-------------------|----------------------|--------|
| Volle Debug-Testsuite (`dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj`, ohne `-c`) ist grün, die 7 bisher fehlschlagenden Tests bestehen | Schritt 3: `EnableHotReloadInRuntimeConfigDevFile=false` in `VideoWebPlayer.csproj` (Bedingung „leer und Debug“, XML-Kommentar) | Schritt 2 (Vorher: 7/7 rot), Schritt 4 (gefiltert 7/7 grün, Gegenprobe mit `-p:…=true` 7/7 rot), Schritt 8 (volle Suite Debug, frischer Build), Szenarien 1 und 2 | Abgedeckt |
| Im Debug-Build ohne `dotnet watch` wird kein Hot-Reload-Skript mehr angefordert (kein 404 auf `hot-reload-settings.json`) | Schritte 3 und 4, Programmablauf „Debug-Build und E2E-Testlauf“ | Schritt 4: `-getProperty` (Debug `false`/`false`), Manifestprüfung inkrementell und `--no-incremental`, 4xx-Prüfung der 7 E2E-Tests; Szenario 3 | Abgedeckt (siehe Hinweis zur Manifestprüfung) |
| `dotnet list package --vulnerable` meldet keine der vier Advisories mehr | Schritt 6: 13 Verweise `10.0.15` → `10.0.16`, Festlegung `Microsoft.Bcl.Cryptography` 10.0.16 (App) und `Microsoft.Extensions.Validation` 10.0.16 (Tests) | Schritt 7: Restore ohne NU1605/NU1608/NU1902/NU1903, Scan mit Grep-Logik der Security-Scan-Action, Graphprüfung; Szenario 6 | Lücke: Der Scan-Nachweis mit der Grep-Logik ist in dieser Umgebung nicht aussagekräftig (lokalisierte CLI-Ausgabe, keine Gegenprobe), siehe unten |
| CI-Job „static checks“ ist wieder grün | Schritte 7 und 8 (Gate 1, Gate 2, Gate 3 CI-äquivalent) | Schritt 7 (Gate 2), Schritt 8 (Gate 1, Gate 3 mit `TreatWarningsAsErrors`, Warnungsvergleich je Code) | Lücke: Gate 2 wie oben; Gate 1 und Gate 3 abgedeckt |
| Build Debug und Release fehlerfrei | Schritt 8 | `dotnet build VideoPlayer.sln -c Debug/-c Release --no-incremental`, Exit 0 | Abgedeckt |
| Zielversion ist die niedrigste `10.0.x`, die alle vier Advisories behebt (Vermutung `10.0.16` belegen, nicht annehmen) | Designentscheidung „Pakete: Zielversion“ mit Bereichen je GHSA-ID; Schritt 1 ruft die Advisories erneut ab | Schritt 1 (`gh api advisories/<id>`), Schritt 7 (Scan) | Abgedeckt (vom Prüfer eigenständig per `gh api` bestätigt, siehe Hinweise) |
| Kein Wechsel des Zielframeworks, keine `11.x`-Pakete (auch transitiv) | Scope-Ausschlüsse 1 und 2, keine TFM-Änderung in den Schritten | Schritt 7: `dotnet list … --include-transitive` ohne `11.*`; Szenario 7 | Abgedeckt |
| Keine Deaktivierung/Abschwächung der E2E-Tests, kein Tolerieren von 4xx, keine Testcode-Workarounds, keine nur für den Testlauf gesetzten Umgebungsvariablen | Scope-Ausschlüsse 3 und 4; Behebung ausschließlich in der Projektdatei der Anwendung, keine `.cs`-Änderungen in Tests | Gegenprobe Schritt 4 belegt, dass die unveränderten Tests die Stelle absichern | Abgedeckt |
| Hot Reload mit `dotnet watch` bleibt erhalten, soweit technisch vermeidbar | Designentscheidung „unbedingt statt bedingt“, Scope-Ausschluss 6 (Opt-in `-p:EnableHotReloadInRuntimeConfigDevFile=true`), Programmablauf „Lokale Entwicklung mit `dotnet watch`“ | Schritt 4 (`-getProperty` mit Opt-in = `true`), Schritt 5 (Sichtprüfung `dotnet watch` mit/ohne Opt-in, best effort); Szenario 5 | Lücke: Die Unvermeidbarkeit (kein Erkennen von `dotnet watch` zur Build-Zeit) ist nur per Dekompilat begründet und wird in der Umsetzung nicht empirisch gegengeprüft; für widersprechende Ergebnisse aus Schritt 5 fehlt eine Entscheidungsregel, siehe unten |
| Release und Publish bleiben unverändert | Debug-Bedingung der Eigenschaft | Schritt 4 (`-getProperty` Release leer), Schritt 8 (Publish win-x64 ohne `*HotReload*`-Dateien); Szenario 4 | Abgedeckt |
| Verhaltensänderung durch den Patch geprüft (offene Frage 3), Lizenz unverändert (offene Frage 4) | Schritt 1 (Release Notes .NET 10.0.16 auf Breaking Changes), Abschnitt „Lizenz“ (nuspec MIT), endgültig in `/license-check` | Volle Suite Debug und Release (Schritt 8) als Regressionsnachweis | Abgedeckt |
| Abweichung vom Schrittauftrag und Begründung (Anwenderentscheidung, vier Advisories) in Release Notes und projektweitem Handover dokumentiert | Schritt 9 (`docs/RELEASE_NOTES.md` EN Z. 5 und DE Z. 182 korrigieren, Folgeeinträge a–c, `docs/GUIDE_Installation.md`), Schritt 10 (Handover-Abschnitte Erledigt/Entscheidungen/Abweichung/Tests/Achtung, Bearbeiter-Status) | Szenario 8 (Sichtprüfung Diff) | Abgedeckt (siehe Hinweis zur Kennzeichnung des bestehenden Eintrags) |
| AGENTS.md: Bearbeiter eintragen, getrennte Commits, Autorname, DoD | Schritt 1 (Bearbeiter `aktiv`, `step:`-Commit), Commits (1)–(3), Schritt 10 (Status `fertig`) | – | Abgedeckt |

## Fehlende oder unvollständige Testanforderungen

Nur ausfüllen, wenn Status `Plan lückenhaft`:

- [ ] **Gate-2-Nachweis ist in der Prüfumgebung nicht aussagekräftig (Kriterien „`--vulnerable` meldet keine Advisories“ und „static checks grün“, Schritt 7, Szenario 6).** Die Grep-Logik der Action `.github/actions/security-scan/action.yml` (`has the following vulnerable packages|Severity`) wertet englische CLI-Ausgabe aus. In dieser Umgebung gibt `dotnet list` deutsch aus. Das zeigt die Rohausgabe `inventory/dotnet-list-vulnerable.txt` („liegen die folgenden anfälligen Pakete vor“, „Schweregrad“). Gegenprobe des Prüfers: Die Grep-Logik der Action auf genau diese **verwundbare** Ausgangslage angewandt findet nichts. Die Action würde also „No vulnerable packages found“ mit Exit 0 melden. Der Plan muss deshalb festlegen:
  - Der Scan läuft mit `DOTNET_CLI_UI_LANGUAGE=en`, wie im Abnahmebericht.
  - Gegenprobe nach AGENTS.md §4: Derselbe Befehl samt Grep liefert auf dem unveränderten Stand (vor Schritt 6 oder in einem Scratch-Klon) Exit 1 mit den vier GHSA-IDs.

  Erst danach gilt Exit 0 nach Schritt 6 als Beleg. Die sprachunabhängige Restore-Prüfung auf `NU1902`/`NU1903` in Schritt 7 bleibt als zweiter Nachweis bestehen.

## E2E-Abdeckung

| Benutzerfluss / Akzeptanzkriterium | Geplanter E2E-Test | Status |
|------------------------------------|--------------------|--------|
| Admin- und Nutzerseiten im Debug-Build laden ohne 4xx (kein 404 auf `hot-reload-settings.json`) | Bestehende 7 Tests in `ProgramSettingsE2ETests`, `UpdatesPageE2ETests`, `MediaSourceSwitchE2ETests`, `UnlockedSourceE2ETests`, unverändert. Vorher rot (Schritt 2), nachher grün (Schritt 4), Gegenprobe rot (Schritt 4) | Abgedeckt |
| Anmeldung, Berechtigungen und Navigation nach Paketanhebung (Identity, JWT, EF Core/SQLite, Validation) | Alle bestehenden `*E2ETests` in Debug (volle Suite) und Release (OsInterface-Lane, best effort) laut Schritt 8 | Abgedeckt |
| Lokale Entwicklung mit `dotnet watch` (mit und ohne Opt-in) | Kein E2E-Test, Sichtprüfung in Schritt 5 | Nicht erforderlich: Entwicklerwerkzeug, kein Anwender-Benutzerfluss (Lücke beim Nachweis siehe „Fehlende oder unvollständige Planbestandteile“) |
| Gate 2 / Restore / Build | Kein E2E-Test | Nicht erforderlich: Build- und CI-Verhalten, kein Benutzerfluss |
| Neue E2E-Szenarien | Keine | Nicht erforderlich: Es werden weder UI-Code noch Benutzerflüsse geändert. Die Begründung im Plan (Abschnitt „E2E-Tests“, Scope-Ausschluss 7) ist nachvollziehbar |

## Fehlende oder unvollständige Planbestandteile

Nur ausfüllen, wenn Status `Plan lückenhaft`:

- [ ] **Die Begründung für Scope-Ausschluss 6 (`dotnet watch` ist zur Build-Zeit nicht erkennbar) wird bei der Umsetzung nicht empirisch abgesichert.**
  - Belegt sind die MSBuild-seitigen Aussagen: Fundstellen mit Datei und Zeile (`Microsoft.NET.Sdk.targets:86`, `Microsoft.NET.Sdk.StaticWebAssets.HotReload.targets:30–31/75`) und `-getProperty`-Ergebnisse. Beide sind nachprüfbar und stimmen mit dem installierten SDK 11.0.101 überein.
  - Die Aussagen (a) und (b) zu `dotnet-watch` stützt der Plan nur mit Typ- und Methodennamen aus einer `ilspycmd`-Dekompilierung. Es fehlen Assembly-Pfade, der genaue Befehl und abgelegte Auszüge.
  - Schritt 5 prüft nur die Wirkung der gewählten Variante, nicht die Machbarkeit der verworfenen. Wäre (a) oder (b) falsch, fiele das bei der Umsetzung nicht auf, und `dotnet watch` würde ohne Not eingeschränkt. Das widerspräche dem Requirement-Ausschluss „soweit technisch vermeidbar“.
  - Zu ergänzen in Schritt 5: ein einmaliger Diagnoselauf von `dotnet watch` in einer Scratch-Kopie. Darin gibt ein temporäres Target mit `Importance="high"` die Werte `$(DOTNET_WATCH)` und `$(DotNetWatchBuild)` während des von `dotnet watch` ausgelösten Builds aus (alternativ ein Binlog). Erwartet ist, dass beide leer sind.
  - Im Handover sind die Fundstellen des Dekompilats reproduzierbar festzuhalten: Assemblies `sdk/11.0.101/DotnetTools/dotnet-watch/11.0.101/tools/net11.0/any/dotnet-watch.dll` und `Microsoft.DotNet.HotReload.Watch.dll`, Befehl, betroffene Methoden.
- [ ] **Für Schritt 5 fehlt eine Entscheidungsregel für widersprechende Ergebnisse.** Schritt 5 ist „best effort“, Ergebnisse wandern nur ins Handover. Die Bestätigung von Scope-Ausschluss 6 beruht aber auf zwei Annahmen:
  - C#-Hot-Reload unter `dotnet watch` funktioniert ohne Opt-in weiter (für `net10.0` laut Dekompilat).
  - Das Opt-in stellt die Browser-Tools wieder her.

  Der Plan muss zwei Fälle unterscheiden:
  - „Nicht prüfbar“ (Umgebungsgrenze): im Handover vermerken.
  - „Widerlegt“: C#-Hot-Reload ohne Opt-in geht nicht, das Opt-in wirkt nicht, oder der Diagnoselauf zeigt `DOTNET_WATCH`/`DotNetWatchBuild` im Build gesetzt. Dann stoppt die Umsetzung, und der Scope-Ausschluss 6 wird beim Anwender bzw. Orchestrator erneut bestätigt oder die bedingte Variante neu geplant.

## Hinweise

- **13 Paketverweise eigenständig nachgeprüft:** Im echten Repository stehen genau 13 `PackageReference` auf `10.0.15`:
  - `VideoWebPlayer.csproj` Z. 18–21, 25, 26 (6)
  - `VideoWebPlayer.Client.csproj` Z. 13–15 (3)
  - `VideoWebPlayer.Tests.csproj` Z. 13, 14, 20, 21 (4)

  Der Plan nennt sie vollständig und namentlich richtig. Weitere `10.0.15`-Treffer außerhalb von `docs/` gibt es nicht. Es gibt keine `Directory.*.props`, die `tools/*`-Projekte referenzieren keine `10.0.x`-Microsoft-Pakete, und eine `dotnet-tools.json` existiert nicht. `docs/RELEASE_NOTES.md` enthält `10.0.15` nur im historischen Eintrag zu Issue #380, der unverändert bleibt.
- **NU1605-Beleg plausibel und nachvollziehbar:** Die nuspecs im lokalen NuGet-Cache bestätigen die Kette:
  - `Microsoft.AspNetCore.Identity.EntityFrameworkCore` 10.0.16 → `Microsoft.EntityFrameworkCore.Relational` 10.0.16 → `Microsoft.EntityFrameworkCore` 10.0.16 → `Microsoft.Extensions.Logging` 10.0.16 → `Microsoft.Extensions.Logging.Abstractions` 10.0.16.
  - Dem steht der direkte Verweis `Logging.Abstractions` 10.0.15 in `VideoWebPlayer.Tests.csproj` gegenüber, also eine Herabstufung (NU1605).
  - Ebenso bestätigt: Identity.EFCore/Identity.Stores 10.0.16 ziehen `Microsoft.Extensions.Identity.Core` 10.0.16. Eine eigene Festlegung dafür ist zu Recht nicht vorgesehen.
  - Zwingend nötig sind über die Minimalvariante hinaus nur die Anhebung von `Logging.Abstractions` im Testprojekt und, aus Konsistenzgründen, die EF-Core-Familie. Die übrigen Anhebungen (die 3 Client-Verweise, `JwtBearer`, `Diagnostics.EntityFrameworkCore`, `Mvc.Testing`) begründet der Plan mit Einheitlichkeit.
  - Das ist zulässig: Es bleibt in der `10.0.x`-Linie (kein Verstoß gegen Scope-Ausschluss 5), und das Requirement nennt ausdrücklich „Microsoft-Pakete der `10.0.15`-Linie (`Microsoft.AspNetCore.*`, `Microsoft.EntityFrameworkCore.*`, `Microsoft.Extensions.*`)“. Die Release Notes sollten den Umfang (13 Verweise plus 2 Festlegungen) klar nennen.
- **Advisories eigenständig verifiziert** (`gh api advisories/<id>`, 2026-12-13). Alle Angaben im Plan stimmen exakt:
  - GHSA-47j5-f64q-w7xc: CVE-2026-136581, medium. `Microsoft.AspNetCore.Identity.EntityFrameworkCore` und `Microsoft.Extensions.Identity.Core` `>= 10.0.0, < 10.0.16`, gepatcht 10.0.16.
  - GHSA-jhxf-6qff-p2jg: CVE-2026-128145, high. `Microsoft.Bcl.Cryptography` `>= 10.0.0, <= 10.0.15`, gepatcht 10.0.16.
  - GHSA-rqwp-67g9-2w53: CVE-2026-136568, high. `Microsoft.Extensions.Validation` `>= 10.0.0, < 10.0.16`, gepatcht 10.0.16.
  - GHSA-fq9x-gv3c-8fxr: CVE-2026-133289, high. `Microsoft.Extensions.Identity.Core` `>= 10.0.0, <= 10.0.15`, gepatcht 10.0.16.
  - Keine Advisory ist zurückgezogen. Die 11er-Linie ist jeweils erst ab `11.0.1` gepatcht, passend zum Schritt-2-Hinweis im Plan.
  - GHSA-jhxf-6qff-p2jg betrifft zusätzlich `System.Text.Json` und `System.Formats.Cbor` ≤ 10.0.15. Beide kommen laut `inventory/dotnet-list-packages-transitive.txt` nicht als Paket im Graphen vor. Der Scan in Schritt 7 würde sie ohnehin erfassen.
  - Die nuspecs von `Microsoft.Bcl.Cryptography` und `Microsoft.Extensions.Validation` 10.0.16 nennen MIT und haben nur `10.0.16`-Abhängigkeiten. Es wird also kein `11.x` gezogen.
- **Plausibilität des Dekompilats** (ohne eigene Dekompilierung): Alle im Plan genannten Bezeichner sind in den ausgelieferten Assemblies vorhanden:
  - in `Microsoft.DotNet.HotReload.Watch.dll`: `ProjectLauncher`, `BrowserToolsBuildOutputsExtensions`, `HotReloadAppModel`, `IsManagedAgentSupported`, `BrowserToolsNotSupportedByProjectSettings`, `EnableHotReloadInRuntimeConfigDevFile`, `MetadataUpdaterSupport`, `StartupHookSupport`
  - in `dotnet-watch.dll`: `MSBuildFileSetFactory`, `GenerateWatchList`
  - `DotNetWatchBuild`: nur in `dotnet-watch.dll`, also im alten Pfad, nicht in der Hot-Reload-Assembly. Das passt zu Aussage (b).

  Die Aussagen sind damit in sich stimmig und plausibel. Die Lücke liegt nur in der fehlenden empirischen Gegenprobe während der Umsetzung (siehe oben).
- **Manifestprüfung in Schritt 4 schärfen:** Im aktuellen Debug-Stand enthalten die Endpunkt-Manifeste 0 Treffer für `dotnet-browser-tools`, aber 45 für `BlazorWeb.HotReload`. Die Route `dotnet-browser-tools` liefert nie die Anwendung aus, sondern der Hot-Reload-Host. Genau deshalb entsteht der 404. Trennscharf sind nur:
  - `Microsoft.NET.Sdk.BlazorWeb.HotReload` in den Endpunkt-Manifesten
  - der Initializer-Eintrag in `obj/Debug/net10.0/jsmodules/jsmodules.build.manifest.json`

  Zusätzlich sollte die Kopie im Testausgabeordner geprüft werden (`VideoWebPlayer.Tests/bin/Debug/net10.0/VideoWebPlayer.staticwebassets.endpoints.json`), denn die nutzt `WebApplicationFactory` tatsächlich. Nach der Gegenprobe (Build mit `-p:…=true`) entsteht der alte Zustand in `obj/` erneut. Das anschließende „normal bauen“ sollte dieselbe Manifestprüfung wiederholen, oder Schritt 8 baut ohnehin mit `--no-incremental`.
- **Release Notes:** Der bestehende Schritt-1-Eintrag trägt den Zusatz „(CI/build only, no application change …)“ bzw. „(nur CI/Build, keine Anwendungsänderung …)“. Nach der Paketanhebung ändert sich die ausgelieferte Anwendung (neue Paket-DLLs in der Publish-Ausgabe). Der Zusatz sollte zusammen mit dem in Schritt 9 genannten Satz korrigiert werden.
- **Nicht dokumentierte Alternative:** Ein `AdditionalProperties="EnableHotReloadInRuntimeConfigDevFile=false"` am `ProjectReference` in `VideoWebPlayer.Tests.csproj` würde `dotnet watch` gar nicht berühren. Die Variante verfehlt aber das Requirement-Ziel „projektweit im Debug-Build“, denn `dotnet run` in Debug würde weiter den 404 erzeugen. Außerdem baut sie `VideoWebPlayer` mit abweichenden globalen Eigenschaften doppelt in dieselben Ausgabeordner. Ein kurzer Satz dazu in den Designentscheidungen würde den Scope-Ausschluss 6 zusätzlich stützen. Das ist keine Lücke.
- **CI-Nachweis:** Ein echter Lauf von „static checks“ ist erst mit dem PR des Projekt-Branches möglich, der Branch ist nicht gepusht. Der CI-äquivalente lokale Lauf in den Schritten 7 und 8 ist, wie in der bisherigen Abnahme, der Nachweis. Das Handover sollte das ausdrücklich nennen.
- **Visual Studio:** Laut Kommentar im SDK-Target (`HotReload.targets:26–29`, „can be explicitly enabled or disabled by the build host“) kann VS die Eigenschaft selbst setzen. Der Plan vermerkt das richtigerweise als ungeprüft.
- **Scope-Ausschlüsse:** Alle sieben sind mit Begründung und Status „bestätigt“ (2026-12-13) versehen. Das ist wie beabsichtigt und kein offener Punkt. Die Scope-Klärung ist vollständig gefüllt, Akzeptanzszenarien mit Happy Path für beide Abweichungen (1 und 6) sind vorhanden, jedes Szenario nennt seinen Ausgangszustand. Eine `inventory/querschnitt.md` existiert nicht, die Querschnittsliste entfällt zu Recht.
- **Scope-Treue:** Der Plan sieht keinen TFM-Wechsel, keine `11.x`-Pakete und keine Änderung an Testcode (`.cs`) vor. Geändert werden nur drei Projektdateien, Release Notes, Installationsleitfaden und Handover.
