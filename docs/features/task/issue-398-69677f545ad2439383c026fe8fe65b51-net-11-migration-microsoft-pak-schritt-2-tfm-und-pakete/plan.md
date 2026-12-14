# Umsetzungsplan: Umstellung auf .NET 11 und Anhebung der Microsoft-Paketlinie (Projekt #398, Schritt 2)

## Übersicht

Alle sechs Projekte der `VideoPlayer.sln` wechseln in einem Zug von `net10.0` auf `net11.0`. Gleichzeitig werden
die 13 Microsoft-`PackageReference`-Einträge aus dem Projektauftrag und die zwei Sicherheits-Festlegungen aus
Schritt 1 einheitlich auf die neueste stabile 11.0.x-Version angehoben, mindestens `11.0.1`. Die msTools-Pakete
werden aus den privaten GitHub-Repositories auf die neueste verfügbare Version gebracht, und alle übrigen direkten
Abhängigkeiten werden einzeln geprüft. Betroffen sind die Projektdateien, die lokale Paketquelle `lib/packages`, die
CI-Workflows samt Composite Actions, README, Installationsleitfaden und Release Notes. Je nach Ergebnis des
EF-Core-Modellvergleichs kommen eine Migration und ein Backup-Eintrag dazu. Fachliches Verhalten ändert sich nicht.
Nachgewiesen wird das durch einen CI-äquivalenten lokalen Lauf auf Windows.

## Scope-Klärung

| Feld | Festlegung |
|------|------------|
| Verarbeitungseinheit | Die Solution `VideoPlayer.sln` (sechs Projekte) mit ihren direkten Paketabhängigkeiten, der lokalen Paketquelle `lib/packages`, den CI-Definitionen unter `.github/` und der Entwickler- und Release-Dokumentation. Ausgangsstand: Commit `7132dbd`, `net10.0`, Microsoft-Linie `10.0.16`. |
| Auslösende Ereignisse | Manuelle Umsetzung durch den Bearbeiter von Schritt 2 auf dem Schritt-Branch. Es gibt keinen Laufzeit-Trigger und keine Nutzeraktion. CI-Läufe werden durch den Schritt-Branch nicht ausgelöst und lokal nachgestellt. |
| Erwartete Wirkung | Erstens bauen Debug und Release fehlerfrei gegen `net11.0`. Zweitens sind die volle Testsuite, die Linkprüfer-Tests und der Secret-Scanner-Lauf grün. Drittens startet die Anwendung mit einer bestehenden und mit einer fehlenden Datenbank und wendet Migrationen an. Viertens sind CI-Befehlsfolgen und Publish lokal fehlerfrei. Fünftens nennen README, Badge, Installationsleitfaden und Release Notes .NET 11. Sechstens belegt eine dauerhafte Paketmatrix TFM, Entscheidung, Begründung und Lizenz je direkter Abhängigkeit. |
| Umgang mit fehlenden Objekten | **Neue EF-Migration:** nur erzeugen, wenn der Modellvergleich nach der Anhebung eine Schemaänderung meldet. Dann kommt ein Eintrag in `VideoWebPlayerBackupData.OptionalRestoreTables`/`OptionalRestoreColumns` (plus `OptionalRestore*Defaults` bei Nicht-Null-Spalten) dazu, außerdem ein Alt-Backup-Regressionstest gegen echtes SQLite. Betrifft die Änderung Unique-Indizes, Fremdschlüssel oder Löschverhalten, kommen SQLite-Tests für deren Durchsetzung dazu (Ablauf C.4). Ohne Änderung wird keine Migration angelegt und die Begründung in der Paketmatrix dokumentiert. **Fehlende Datenbank beim Start:** erzeugen (bestehendes Verhalten von `WebApplicationExtensions.MigrateDatabase`). **Bestehende Datenbank im Altstand:** wiederverwenden, ausstehende Migrationen anwenden. **Neuere msTools-nupkg:** aus dem privaten Repository herunterladen, in `lib/packages` ablegen, alte nupkg entfernen. **Ausgabeordner `bin/Release/net11.0/` mit `playwright.ps1`:** entsteht durch den Build und wird nicht von Hand angelegt. Ein veralteter Ordner `net10.0` bleibt liegen, wird aber nicht benutzt (Nachweis über den wörtlich übernommenen Workflow-Befehl). **Paketmatrix-Dokument:** neu erzeugen (siehe Designentscheidungen). **Bearbeiter-Eintrag für Schritt 2 in `handover.md`:** erzeugen, falls er fehlt (aktuell steht nur Schritt 1 in der Tabelle). |

### Scope-Ausschlüsse

| # | Einschränkung / Ausschluss | Begründung | Status |
|---|----------------------------|------------|--------|
| 1 | Keine CI-Läufe auf den Linux-Runnern und keine Abnahme unter Linux (auch nicht für Linux-Publish und `Run_OnUnix_SetsExecutableBit`). Das Linux-Publish wird lokal unter Windows nur erzeugt und auf Inhalt geprüft, nicht gestartet. | Schritt-Branches lösen die CI nicht aus, und lokal gibt es keine Linux-Umgebung. Laut Projektplan folgen die CI-Läufe mit dem PR des fertigen Projekt-Branches nach `staging`, die Laufzeitprüfung der Auslieferung in Schritt 6. | bestätigt (Anwender, 2026-12-14) |
| 2 | Serilog (`Serilog.AspNetCore`, `Serilog.Settings.Configuration`, `Serilog.Sinks.Console`, `Serilog.Sinks.File`) wird nicht angehoben. Ausnahme: Der Build nach dem TFM-/Paketwechsel scheitert nachweislich an Serilog. | Vorgabe der Anforderung. Die Logging-Prüfung auf der 11er-Linie ist Schritt 3. | bestätigt (Anwender, 2026-12-14) |
| 3 | Die übrigen direkten Abhängigkeiten werden nur bei Bedarf angehoben (Bedarfskriterien siehe Designentscheidungen). Verfügbare neuere Versionen ohne Bedarf bleiben stehen, darunter `xunit.v3` 4.x, `xunit.runner.visualstudio` 4.x, `Microsoft.NET.Test.Sdk` 18.13, `Microsoft.Playwright` 1.66 und `SkiaSharp` 4.159. | Anforderung: „bei Bedarf aktualisiert“. Neue Hauptversionen ohne Notwendigkeit vergrößern das Risiko und den Prüfaufwand für Lizenz, Release-Build und CI. | bestätigt (Anwender, 2026-12-14) |
| 4 | Neue Funktionen von `msTools.Updater` ab `0.11.0` werden nicht eingeschaltet, etwa die konfigurierbare Dateierhalt-Liste. Übernommen wird nur das, was die Bibliothek ohne Konfigurationsänderung mitbringt. | Keine fachlichen Verhaltensänderungen in diesem Schritt. Die Auto-Update-Prüfung ist Schritt 6. | bestätigt (Anwender, 2026-12-14) |
| 5 | Die Hot-Reload-Ausnahme `EnableHotReloadInRuntimeConfigDevFile` aus Schritt 1 bleibt unverändert. Unter `net11.0` wird sie nur gemäß Übergabehinweis (a)–(c) bewertet und das Ergebnis dokumentiert. | Sie stammt aus Schritt 1 und ist keine Folge des TFM-Wechsels. Ein Entfernen wäre eine eigene Änderung mit eigenem Nachweis. | bestätigt (Anwender, 2026-12-14) |
| 6 | Die bekannte Sprachabhängigkeit der Composite Action `security-scan` (sie wertet nur englische Ausgabe aus) wird nicht behoben. Lokal wird deshalb mit `DOTNET_CLI_UI_LANGUAGE=en` geprüft. | Bestehende Schwäche, die nicht der TFM-Wechsel verursacht hat (Übergabe Schritt 1, „Achtung“). | bestätigt (Anwender, 2026-12-14) |
| 7 | Die 139 vorbestehenden Release-Warnungen (Nullable, `BL0008`, `CS0436`, `CS0414`) werden nicht behoben, und die `WarningsNotAsErrors`-Liste der statischen Analyse wird nicht erweitert. | Vorgabe der Anforderung. Diese Codes stehen bereits auf der Ausnahmeliste. Behoben werden nur neue Warnungen, die die Pflicht-Analyse als Fehler wertet. | bestätigt (Anwender, 2026-12-14) |
| 8 | Der bekannte, übersprungene Test `DevicePlaylistE2ETests_Playback.PairedDevice_ReportsProgressForMovieWithoutCollection_ContinueWatchingListStillLoads` (Befund `ContinueWatchingService.Create`) wird nicht behoben. | Vorbestehender, dokumentierter Fachfehler ohne Bezug zur Migration. | bestätigt (Anwender, 2026-12-14) |

## Designentscheidungen

| Komponente / Bereich | Gewählter Ansatz | Begründung |
|----------------------|-----------------|------------|
| Festlegung der „13 Microsoft-Pakete“ | Die 13 sind die 13 **`PackageReference`-Einträge** aus Issue #398 und `requirement.md` des Projekts, also 11 verschiedene IDs. `VideoWebPlayer` hat 6: `Microsoft.AspNetCore.Authentication.JwtBearer`, `Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore`, `Microsoft.AspNetCore.Identity.EntityFrameworkCore`, `Microsoft.EntityFrameworkCore.Design`, `Microsoft.EntityFrameworkCore.Sqlite`, `Microsoft.EntityFrameworkCore.Tools`. `VideoWebPlayer.Client` hat 3: `Microsoft.Extensions.Logging.Abstractions`, `Microsoft.Extensions.Http`, `Microsoft.Extensions.Configuration.Abstractions`. `VideoWebPlayer.Tests` hat 4: `Microsoft.AspNetCore.Mvc.Testing`, `Microsoft.EntityFrameworkCore.InMemory`, `Microsoft.EntityFrameworkCore.Sqlite`, `Microsoft.Extensions.Logging.Abstractions`. **Zusätzlich** folgen die zwei Sicherheits-Festlegungen aus Schritt 1, `Microsoft.Bcl.Cryptography` (`VideoWebPlayer`) und `Microsoft.Extensions.Validation` (`VideoWebPlayer.Tests`), derselben 11.0.x-Version. `Microsoft.NET.Test.Sdk` (Linie 18.x) und `Microsoft.Playwright` (Linie 1.x) gehören **nicht** dazu: Sie haben eigene Versionslinien ohne 11.0.x und werden als „übrige Abhängigkeiten / Testwerkzeuge“ geprüft. | So erklärt sich die Zählung der Bestandsaufnahme: 11 IDs + 2 Festlegungen + `Microsoft.NET.Test.Sdk` = 14 verschiedene `Microsoft.*`-IDs. Issue-Text und Release Notes zu Schritt 1 zählen genau diese 13 Einträge plus 2 transitive Festlegungen. Die zwei Festlegungen ziehen mit, weil die 11er-Linie laut Advisories erst ab `11.0.1` gepatcht ist (Übergabe Schritt 1) und ein 10.0.16-Rest unter `net11.0` ein Mischstand wäre. |
| Behandlung der zwei Festlegungen bei NU1510 | Meldet NuGet nach dem Wechsel für `Microsoft.Bcl.Cryptography` oder `Microsoft.Extensions.Validation` die Warnung `NU1510`, entfällt die Festlegung. `NU1510` bedeutet: Das Paket würde gekürzt (Pruning), weil das Shared Framework von `net11.0` es enthält. Der Eintrag wird dann entfernt, statt die Warnung zu unterdrücken, und das wird dokumentiert. Andernfalls wird die Festlegung auf dieselbe 11.0.x-Version angehoben. Der XML-Kommentar wird angepasst: Quelle der transitiven Referenz laut `dotnet nuget why`, Advisory-Bezug. Dasselbe gilt sinngemäß, falls einer der 13 Einträge `NU1510` auslöst. Er gilt dann als „über das Shared Framework auf der 11er-Linie“. Das weicht vom Wortlaut des Abnahmekriteriums ab („alle 13 … einheitlich auf derselben 11.0.x-Version“). Deshalb wird jeder so entfernte Eintrag (Festlegung wie Haupteintrag) im Abschnitt „Schritt 2“ von `handover.md` unter einer eigenen Überschrift **„Für den Prüfer: per NU1510 entfernte Einträge“** aufgeführt. Dazu gehören Projekt, Paket-ID, alte Version, die vollständige `NU1510`-Meldung und die Shared-Framework-Version, die das Paket jetzt stellt (aus `dotnet list package --include-transitive` bzw. `project.assets.json`). Die Paketmatrix enthält dieselbe Angabe. Tritt der Fall nicht ein, steht dort „keine“. | Unterdrücken ist ausgeschlossen. `NU1510` würde in der statischen Analyse (`TreatWarningsAsErrors`) als Fehler gelten. Mit der Shared-Framework-Version 11.0.x ist der Sicherheitszweck erfüllt. |
| Zielversion Microsoft-Linie | Die neueste stabile 11.0.x-Version zum Umsetzungszeitpunkt, mindestens `11.0.1` und niemals `11.0.0`. Ermittelt wird sie mit `dotnet package search <id> --exact-match` je ID. Die Bestandsaufnahme meldet `11.0.1`. Alle 13 Einträge und die Festlegungen bekommen **dieselbe** Version. | Anforderung und Advisories: `11.0.0` ist verwundbar. Eine einheitliche Version vermeidet NU1605/NU1608 innerhalb der EF-Core-/ASP.NET-Familie (in Schritt 1 nachgewiesen). |
| `System.IdentityModel.Tokens.Jwt` | Wird mindestens auf die Version der `Microsoft.IdentityModel.*`-Abhängigkeit gehoben, die `Microsoft.AspNetCore.Authentication.JwtBearer` in der gewählten 11.0.x-Version verlangt (aus deren nuspec, Abhängigkeit `Microsoft.IdentityModel.Protocols.OpenIdConnect`). Liegt die verlangte Version über `8.23.0`, kommt die neueste stabile 8.x-Version (Bestandsaufnahme: `8.25.0`), sonst bleibt `8.23.0`. Danach muss `dotnet list package --include-transitive` für alle `Microsoft.IdentityModel.*`- und `System.IdentityModel.*`-Pakete dieselbe Version zeigen. | Gemischte IdentityModel-Versionen führen bekanntermaßen zu Laufzeitfehlern (MissingMethod/TypeLoad). Die Sicherheitsbewertung zusammen mit JwtBearer verlangt die Anforderung. |
| Bedarfskriterien für übrige Abhängigkeiten | Ein Paket wird nur angehoben, wenn mindestens eines gilt: (a) Es hat kein mit `net11.0` kompatibles Asset (NU1202/NU1701). (b) Restore oder Build meldet NU1605/NU1608/NU1107 oder einen Compilerfehler, der vom Paket kommt. (c) `dotnet list package --vulnerable --include-transitive` meldet es oder eine seiner transitiven Abhängigkeiten. (d) Ein Test scheitert nachweislich am Paket. (e) Es zieht ein Microsoft-Paket der Linie 10.0.x in den aufgelösten Graphen, das nicht vom Shared Framework gekürzt wird. Angehoben wird dann auf die kleinste stabile Version, die das Kriterium behebt. Gibt es keine kleinere passende, kommt die neueste stabile. | Anforderung „bei Bedarf“, wenig Risiko, keine unnötigen Hauptversionen. Die Kriterien lassen sich prüfen, die Entscheidung wird damit reproduzierbar. |
| Nachweis der Zielframeworks je Paket | Nach `dotnet restore` werden im NuGet-Cache (`%USERPROFILE%\.nuget\packages\<id>\<version>\`) die Ordner `lib/`, `ref/`, `build*/` und `tools/` aufgelistet, dazu die `<group targetFramework>`-Einträge der `.nuspec`. Belegt wird so, ob das Paket nur `net11.0` oder zusätzlich ältere TFMs enthält und welches Asset `net11.0` tatsächlich verwendet (`obj/project.assets.json`, Abschnitt `targets` → `net11.0`). | Belegt statt angenommen, wie die Anforderung verlangt. Es braucht kein Netzwerk-Tooling außer `dotnet` und bleibt lokal nachvollziehbar. |
| msTools-Bezug aus den privaten Repositories | Die Quelle sind die GitHub-Releases von `martin-stromberg/msTools.Backup` und `martin-stromberg/msTools.Updater`, Zugriff über die vorhandene `gh`-Anmeldung. Der Ablauf: `gh release list -R <repo> --limit 50` (inklusive Vorabversionen), dann die höchste SemVer-Version wählen. Bei mehreren Kandidaten gilt die SemVer-Ordnung, nicht das Datum. Anschließend `gh release download <tag> -R <repo> -p "*.nupkg" -D lib/packages`, alte nupkg aus `lib/packages` per `git rm` entfernen (Muster aus Commit `9e149eb`) und `PackageReference` in beiden Projekten anheben. TFM, Abhängigkeiten und Lizenz aus der `.nuspec` des heruntergeladenen Pakets belegen. **Vorab-Prüfung beim Planen (2026-12-14, nur zur Information):** `msTools.Updater` hat `v1.0.0-rc.1` (Vorabversion, `lib/net11.0`, Abhängigkeiten `Microsoft.Extensions.Configuration.Binder`/`Microsoft.Extensions.Http`/`System.Management` je `11.0.1`, Lizenz MIT) und `v0.11.0` (stabil, letzte `net10.0`-Version). `msTools.Backup` hat `v2.0.0-RC.1` (`lib/net10.0`, keine Abhängigkeiten, Lizenzdatei „PolyForm Noncommercial License 1.0.0“, identisch mit `1.1.0-RC.4`; öffentliche Typen laut XML-Doku identisch, reiner Major-Versionsmarker „chore: trigger major version bump“). Erwartetes Ergebnis: `msTools.Updater 1.0.0-rc.1`, `msTools.Backup 2.0.0-RC.1`. **Rückfall:** Wenn `gh` keinen Zugriff hat, bleiben die bisherigen Versionen. Das Ergebnis wird mit Fehlermeldung dokumentiert und der Punkt dem Anwender vorgelegt. Bei `msTools.Updater` (`0.11.0-rc.6`, `net10.0`) ist dann zusätzlich zu belegen, dass es unter `net11.0` baut und die Tests grün sind. | Der Projektplan verlangt die neueste Version aus den privaten Repositories, ausdrücklich auch RC. Der Zugriff ist nachweislich vorhanden, ein bloßes „nicht prüfbar“ wäre nicht zulässig. `msTools.Updater 1.x` ist die einzige Linie für `net11.0` und hängt selbst an `11.0.1`. |
| Werkzeug für den Abdeckungsbericht | `dotnet-reportgenerator-globaltool` wird in `pr-staging-ci.yml` (Zeile 157) und `staging-ci.yml` (Zeile 136) von `5.5.11` auf die neueste stabile 5.x-Version mit Asset `tools/net11.0` angehoben. Beim Planen ist das `5.6.3` (in einen Scratch-`--tool-path` installiert: `tools/net8.0`, `net9.0`, `net10.0`, `net11.0`; `5.5.11` hat kein `net11.0`). In den Workflows kommt **keine** Roll-Forward-Umgebungsvariable dazu, der Befehl bleibt bis auf die Versionsnummer gleich. Nachweis siehe Ablauf E.7. | Die Anhebung ist **keine** Lauffähigkeitsfrage: Auch `5.5.11` startet auf einem Runner mit nur .NET 11, weil die `runtimeconfig.json` seines `net10.0`-Assets `"rollForwardOnNoCandidateFx": 2` enthält (Roll-Forward über die Hauptversion; vom Plan-Prüfer nachgestellt). Gewählt wird `5.6.3`, weil das Werkzeug dann auf seinem nativen, gegen `net11.0` gebauten Asset läuft und nicht über eine Hauptversion hinweg auf einer Laufzeit, gegen die es nie gebaut und getestet wurde. Das ist robuster gegen Verhaltensänderungen der Laufzeit, und das Kriterium „Abdeckungsbericht läuft allein mit .NET 11“ ist ohne Umweg über Roll-Forward belegbar. Die Hauptversion bleibt gleich, die Lizenz ist Apache-2.0. **Diese Begründung** (nicht „5.5.11 liefe nicht“) wird wörtlich so in Paketmatrix und Release Notes übernommen. |
| Ort der dauerhaften Nachweise | Neue Datei `docs/projects/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak/paketmatrix-schritt-2.md`. Inhalt: (1) Tabelle je direkter `PackageReference` mit Projekt, alter Version, neuer Version, TFM-Assets, verwendetem Asset für `net11.0`, Entscheidung, Begründung, neuer Hauptversion (ja/nein) und Lizenz (SPDX bzw. Lizenzdatei). (2) Ergebnis der msTools-Prüfung mit Befehlen. (3) Ersatz-APIs je behobener Warnung. (4) Ergebnis des Modellvergleichs. (5) Serilog-Entscheidung. (6) Ergebnis der Hot-Reload-Bewertung (a)–(c). (7) Sicherheitsaudit vorher/nachher. (8) **Laufnachweise** je Lauf mit Befehl, Exit-Code und Zahlen (bestanden/fehlgeschlagen/übersprungen, Abdeckung, Dauer): CI-äquivalenter Lauf E.1–E.10 einschließlich der Belegzeilen aus dem `COREHOST_TRACE` von Gate 4b, Anwendungsstart Ablauf D (Alt- und Neu-Datenbank, Ausgabe von `migrations list`), Publish-Prüfung E.10 je RID (Runtime-Version aus `includedFrameworks`), Debug-/Release-Build, volle Debug-Suite, Linkprüfer und Secret-Scanner sowie **jeder Einzellauf** der instabilen Tests. (9) **Belege für die msTools-Verträglichkeit:** die namentlich genannten Testklassen (siehe Tests, „Belege für die neuen msTools-Versionen“) mit Lane und Ergebnis. Rohprotokolle (Logs, TRX) liegen nur vorübergehend unter `test-results/` im Feature-Ordner. Dauerhaft ist allein die Zusammenfassung in (8). Der Abschnitt „Schritt 2“ in `handover.md` verweist auf die Paketmatrix und nennt nur die Kurzfassung (grün/Abweichung je Lauf). Den Abnahmebericht `acceptance-schritt-2.md` schreibt laut `AGENTS.md` §4 ein anderer Agent. Er ist deshalb **kein** Ablageort des Implementierers. | Das Feature-Verzeichnis wird am Ende des Lifecycles gelöscht. Die Abnahmekriterien verlangen eine dauerhafte Dokumentation je Paket und die festgehaltenen Befehle, Exit-Codes und Ergebnisse des CI-äquivalenten Laufs. Ein späterer Prüfer und die Schritte 3–6 müssen das lesen können. Ein einziges Dokument neben `handover.md` vermeidet doppelte Pflege. |
| Bearbeiter-Tabelle auf dem Projekt-Branch | Jede Änderung der Bearbeiter-Tabelle in `handover.md` (Eintrag „aktiv“ zu Beginn, „pausiert“ bei Unterbrechung nach `AGENTS.md` §5, „fertig“ am Ende) wird auf dem **Projekt-Branch** `task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak` committet, nicht auf dem Schritt-Branch. Der Schritt-Branch bleibt im eigenen Arbeitsverzeichnis ausgecheckt. Für den Commit wird ein temporärer Worktree des Projekt-Branches im Scratch-Verzeichnis angelegt (`git worktree add <scratch>/projekt-branch <projekt-branch>`), dort wird committet und der Worktree danach mit `git worktree remove` entfernt. Anschließend wird der Projekt-Branch in den Schritt-Branch gemergt (Fast-Forward, wenn möglich, sonst ein normaler Merge-Commit, nie ein Rebase). So bauen spätere Änderungen am Abschnitt „Schritt 2“ auf dem aktuellen Stand auf und erzeugen keinen Konflikt. Der Übergabe-Abschnitt „Schritt 2“ selbst entsteht auf dem Schritt-Branch und kommt mit dem Merge des Schritts auf den Projekt-Branch. | `AGENTS.md` §2 verlangt den Bearbeiter-Commit ausdrücklich auf dem Projekt-Branch, damit andere Agenten ihn sehen, ohne den Schritt-Branch zu kennen. Nach §3 arbeitet jeder Agent in seinem eigenen Arbeitsverzeichnis. Ein kurzlebiger eigener Worktree erfüllt beides, ohne das eigene Arbeitsverzeichnis umzuschalten. Der Projekt-Branch hat derzeit keinen aktiven fremden Bearbeiter. |
| Commit-Schnitt | Getrennte Commits für: (1) Bearbeiter-Eintrag (auf dem Projekt-Branch, siehe vorige Zeile), (2) msTools-nupkg plus TFM/Pakete in allen `.csproj`, gemeinsam, damit kein Mischstand entsteht, (3) Code-Anpassungen für Ersatz-APIs, falls nötig, (4) Migration samt Backup-Eintrag und Regressionstest, falls nötig, (5) CI-Workflows, (6) Dokumentation (README, Leitfaden, Release Notes), (7) Paketmatrix und Handover. Änderungen außerhalb des Auftrags kommen in eigene Commits. Autor laut `AGENTS.md` §6 über `GIT_AUTHOR_NAME`/`GIT_COMMITTER_NAME`, Nachrichten auf Deutsch. | `AGENTS.md` §3/§6/§7, gezielte Prüfbarkeit. |

## Programmabläufe

### A. Paketumstellung (ohne Mischstand)

1. Ausgangsdaten sichern: `dotnet list VideoPlayer.sln package --include-transitive` (Ausgangsgraph) und eine Alt-Datenbank (siehe Ablauf D, Schritt 1) erzeugen, beides **vor** der ersten Änderung.
2. msTools-Pakete aus den privaten Repositories ermitteln und in `lib/packages` ablegen (Designentscheidung „msTools-Bezug“).
3. In einem Arbeitsgang in allen sechs `.csproj` `TargetFramework` von `net10.0` auf `net11.0` setzen. Die 13 Microsoft-Einträge und die zwei Festlegungen auf die gemeinsame 11.0.x-Version heben, die msTools-Versionen eintragen und `System.IdentityModel.Tokens.Jwt` nach der Regel bestimmen. Die Hot-Reload-Eigenschaft in `VideoWebPlayer.csproj` (Zeile 24) bleibt unverändert.
4. `dotnet restore VideoPlayer.sln --force-evaluate` und alle NU-Warnungen sammeln (NU1510, NU1605, NU1608, NU1701, NU1902–NU1904). Build-Ausgaben werden nicht von Hand gelöscht. Alte Ordner `bin/*/net10.0/` stören nicht, weil alle Nachweise ausdrücklich die Pfade unter `net11.0` verwenden (siehe Ablauf E.8 und Szenario 16).
5. NU-Befunde nach den Designentscheidungen auflösen (NU1510 → Eintrag entfernen; NU1605/NU1608 → betroffenes Paket nach den Bedarfskriterien heben).
6. `dotnet build VideoPlayer.sln -c Debug` und `-c Release`. Compilerfehler nach den offiziellen Leitfäden beheben („Breaking changes in .NET 11“, „ASP.NET Core 10 → 11“, „EF Core 11 breaking changes“), Ersatz-API notieren.
7. Serilog-Prüfung: Scheitert Restore oder Build nachweislich an einem Serilog-Paket (Fehlercode und Paket-ID im Log), wird nur das betroffene Paket auf die kleinste passende stabile Version gehoben und das dokumentiert. Andernfalls bleibt Serilog unverändert, ebenfalls dokumentiert.
8. Aufgelösten Graphen prüfen: `dotnet list VideoPlayer.sln package --include-transitive` darf kein `Microsoft.*`-Paket der Linie `10.0.x` mehr enthalten. Für jeden Rest wird mit `dotnet nuget why <projekt> <paket>` die Quelle bestimmt und nach Bedarfskriterium (e) gehandelt, oder es wird begründet, warum das Paket bleibt (z. B. ein reines Build-Asset ohne Laufzeitwirkung).

Beteiligt: alle `.csproj`, `NuGet.config` (unverändert), `lib/packages/`, `global.json` (unverändert, `11.0.101`).

### B. Statische Analyse und Ersatz-APIs

1. `dotnet build VideoPlayer.sln -c Debug --no-restore -p:TreatWarningsAsErrors=true "-p:WarningsNotAsErrors=NU1903%3BCS8601%3BCS8602%3BCS8603%3BCS8604%3BCS8618%3BCS8620%3BCS8629%3BCS0436%3BCS0414%3BBL0008"` mit genau der Liste aus `pr-staging-ci.yml` Zeile 117.
2. Jeden Fehler (z. B. `CS0618`/`CS0619`, `SYSLIB*`, `ASPDEPR*`, `EF*`, neue `CA*`-Regeln des Analyse-Levels 11) über die in der Veraltungsmeldung oder im offiziellen Leitfaden genannte Ersatz-API beheben. Das fachliche Verhalten bleibt dabei gleich.
3. Je Warnung in der Paketmatrix festhalten: Code, Fundstelle, verwendete Ersatz-API, Quelle (Link oder Leitfaden-Abschnitt).
4. Release-Build erneut: Anzahl und Codes der Warnungen gegen den Ausgangswert (139) vergleichen. Neue Codes außerhalb der Ausnahmeliste dürfen nicht übrig bleiben.

### C. EF-Core-Modellvergleich

1. `dotnet ef` auf die Paketversion bringen, nur in der lokalen Umgebung (`dotnet tool update -g dotnet-ef --version <gewählte 11.0.x>`). Das ändert nichts im Repository. Alternativ den vorhandenen Stand `11.0.0` verwenden und die Versionswarnung dokumentieren.
2. Im Verzeichnis `VideoWebPlayer`: `dotnet ef migrations has-pending-model-changes`.
3. **Keine Änderung (erwartet):** Meldung und Exit-Code dokumentieren. Begründung: EF Core 11 ändert das Modell von `ApplicationDbContext` und Identity nicht, ein Snapshot-Abgleich zeigt keine Differenz. Es wird keine Migration angelegt.
4. **Änderung gemeldet:** Mit `dotnet ef migrations add <ModellAbgleichNet11>` eine Probe-Migration erzeugen und die Operationen prüfen.
   - Sind `Up`/`Down` leer (reine Annotation), wird die Migration wieder entfernt (`dotnet ef migrations remove`). Das wird dokumentiert, und der erneute Vergleich muss „No changes“ ergeben.
   - Gibt es Schemaoperationen, wird die Ursache bestimmt (geänderte Konvention, Identity-Schema-Version) und laut Leitfaden bewertet. Die Migration bleibt. Neue Tabellen kommen in `OptionalRestoreTables`, neue Spalten in `OptionalRestoreColumns`, bei Nicht-Null-Spalten mit passendem `OptionalRestore*Defaults`-Eintrag. Dazu kommt ein Regressionstest (siehe Tests). Hinweis für den Merge: `AGENTS.md` §3 verlangt, dass Schritte mit Migration nacheinander gemergt werden.
   - Betreffen die Schemaoperationen einen **Unique-Index** (`CreateIndex`/`DropIndex` mit `unique`, geänderter Filter), einen **Fremdschlüssel** (`AddForeignKey`/`DropForeignKey`, geänderte Prinzipal-/Abhängigkeitsspalte) oder das **Löschverhalten** (geändertes `onDelete`, z. B. `Cascade` ↔ `Restrict`/`SetNull`/`ClientSetNull`), wird zusätzlich je betroffener Operation ein Test gegen **echtes SQLite** geschrieben, nicht gegen EF InMemory (`AGENTS.md` §7, Anforderung „Tests zu Unique-Indizes, Fremdschlüsseln und Löschverhalten gegen SQLite (falls betroffen)“). Er prüft das Verhalten nach der neuen Migration. Unique-Index: Ein zweiter Datensatz mit demselben Schlüssel scheitert mit `DbUpdateException` (innere Ausnahme `SqliteException`), erlaubte Kombinationen werden gespeichert. Fremdschlüssel: Ein abhängiger Datensatz mit nicht vorhandenem Prinzipal scheitert. Löschverhalten: Das Löschen des Prinzipals bewirkt genau das in der Migration festgelegte Verhalten (Kaskade, Null-Setzen oder Abbruch), geprüft über den tatsächlichen Datenbankzustand. Fällt die Migration über Bestandsdaten (z. B. ein neuer Unique-Index auf Spalten mit Dubletten), kommt ein Migrationstest dazu. Er migriert eine SQLite-Datenbank per `IMigrator.MigrateAsync` auf die Vorgänger-Migration, legt Bestandsdaten per Roh-SQL an, migriert auf die neue Migration und prüft, dass die Migration gelingt und die Daten wie festgelegt erhalten bleiben. Muster: `SetupsSingleRowMigrationTests` (Vorgänger-Migration, Roh-SQL-Seed) und `ProgramRuleCursorUniquenessTests` (Index-Durchsetzung über `ProgramScheduleTestDb`). Jeder Test wird gegengeprüft: Mit vorübergehend zurückgenommener Index- bzw. Fremdschlüsseldefinition muss er fehlschlagen (`AGENTS.md` §4, Beleg in der Paketmatrix). Ändert EF Core 11 ein solches Verhalten, ohne dass das fachlich gewollt ist, wird die bisherige Festlegung im Modell (`OnModelCreating`) ausdrücklich beibehalten, statt die Konventionsänderung zu übernehmen. Dann entfällt die Schemaoperation, und der Vergleich muss wieder „No changes“ ergeben. Auch dann wird das bisherige Verhalten durch einen SQLite-Test abgesichert, wie oben beschrieben, und die Entscheidung in der Paketmatrix begründet.
5. Ergebnis und Ablauf in der Paketmatrix dokumentieren.

Beteiligt: `ApplicationDbContext`, `ApplicationDbContextModelSnapshot`, ggf. `VideoWebPlayerBackupData`.

### D. Anwendungsstart mit Migrationsanwendung

1. **Vor** der Umstellung, in einem eigenen Scratch-Worktree auf `7132dbd` oder vor Schritt A.3 im eigenen Arbeitsverzeichnis: die Anwendung einmal mit `ASPNETCORE_ENVIRONMENT=Development` und `ConnectionStrings__DefaultConnection="Data Source=<scratch>/alt.db"` starten. `WebApplicationExtensions.MigrateDatabase` → `db.Database.Migrate()` legt die Datenbank im Altstand an (letzte Migration `20261108204836_AddSetupTvSenderOnAir`). Danach die Anwendung beenden.
2. Nach der Umstellung mit derselben `alt.db` starten. Erwartet: Das Konsolen-Log zeigt „Now listening on“, es gibt keine Ausnahme beim Start, insbesondere keine `PendingModelChangesWarning`-Ausnahme aus `Migrate()`. Danach die Anwendung beenden.
3. `dotnet ef migrations list --connection "Data Source=<scratch>/alt.db"` im Verzeichnis `VideoWebPlayer` zeigt keine Migration als „(Pending)“. Gab es eine neue Migration, ist sie jetzt angewendet.
4. Start mit nicht vorhandener Datei `<scratch>/neu.db`: Die Datenbank wird angelegt, alle Migrationen werden angewendet, der Start klappt (gleiche Prüfungen wie in 2 und 3).
5. Prozess-IDs der gestarteten Anwendung notieren und nur diese beenden.

### E. CI-äquivalenter Lauf (lokal, SDK `11.0.101`, Windows)

Jeder Befehl wird mit Exit-Code und Ergebnis protokolliert. Rohprotokolle liegen vorübergehend im Feature-Ordner unter `test-results/`. Die dauerhafte Zusammenfassung mit Befehl, Exit-Code und Zahlen steht in Punkt (8) der Paketmatrix (Designentscheidung „Ort der dauerhaften Nachweise“), nicht im Abnahmebericht.

1. `dotnet restore VideoPlayer.sln`
2. Gate 1: `dotnet format VideoPlayer.sln --verify-no-changes --no-restore --severity error`
3. Gate 2 mit `DOTNET_CLI_UI_LANGUAGE=en`: `dotnet list VideoPlayer.sln package --vulnerable --include-transitive`. Erwartet ist 6× „has no vulnerable packages“, kein Treffer auf `has the following vulnerable packages|Severity` (Prüfmuster der Action `security-scan`).
4. Gate 3: statische Analyse wie in Ablauf B, Schritt 1.
5. `dotnet build VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-restore -c Release -p:NoWarn=NU1903`
6. Gate 4a: `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --filter "Category!=E2E&Category!=OsInterface" --collect:"XPlat Code Coverage" --logger "trx;LogFileName=test-results.trx"`
7. Gate 4b, ausgeführt **wie in der CI**, also ohne `DOTNET_ROLL_FORWARD` oder eine andere Roll-Forward-Variable:
   1. ReportGenerator in der neuen Version mit dem SDK `11.0.101` in einen Scratch-`--tool-path` installieren: `dotnet tool install dotnet-reportgenerator-globaltool --version <neu> --tool-path <scratch>/rgtool`. Es wird ausdrücklich der Shim `<scratch>/rgtool/reportgenerator.exe` mit vollem Pfad aufgerufen, damit die lokal global installierte `5.5.11` nicht versehentlich verwendet wird. Vor dem Lauf sicherstellen, dass `DOTNET_ROLL_FORWARD`, `DOTNET_ROLL_FORWARD_TO_PRERELEASE` und `DOTNET_ROLL_FORWARD_ON_NO_CANDIDATE_FX` nicht gesetzt sind, und das protokollieren.
   2. Den Lauf mit Host-Trace ausführen: `COREHOST_TRACE=1`, `COREHOST_TRACEFILE=<scratch>/rg-corehost-trace.txt` und `<scratch>/rgtool/reportgenerator.exe "-reports:VideoWebPlayer.Tests/TestResults/**/coverage.cobertura.xml" "-targetdir:coverage-report" "-reporttypes:TextSummary"`. Erwartet: Exit 0 und ein erzeugter `coverage-report/Summary.txt`.
   3. Nachweis, dass das `net11.0`-Asset auf einer .NET-11-Laufzeit läuft. Aus der Trace-Datei werden drei Belegzeilen in die Paketmatrix übernommen. (i) Die verwendete Anwendung bzw. `runtimeconfig.json` liegt unter `…\.store\dotnet-reportgenerator-globaltool\<neu>\…\tools\net11.0\any\`. (ii) Das aufgelöste Framework `Microsoft.NETCore.App` hat die Version `11.0.x` (installiert ist `11.0.1`; das Asset verlangt `11.0.0` und rollt laut Standardregel `Minor` auf den neuesten installierten Patch). (iii) Geladen wird `…\shared\Microsoft.NETCore.App\11.0.x\hostpolicy.dll`. Zusätzlich wird der Inhalt der verwendeten `ReportGenerator.runtimeconfig.json` aus `tools\net11.0\any\` abgelegt. Er muss `"tfm": "net11.0"` und das Framework `Microsoft.NETCore.App` in Version `11.0.0` nennen. Gegenprobe zur Abgrenzung: Unter `tools\net10.0\any\` nennt die `runtimeconfig.json` `net10.0`, der Trace verweist aber auf `net11.0`. Damit ist belegt, dass nicht das `net10.0`-Asset per Roll-Forward über die Hauptversion verwendet wurde.
   4. `DOTNET_ROLL_FORWARD=Disable` wird **nicht** verwendet. Das `net11.0`-Asset fordert exakt `11.0.0` an, installiert ist `11.0.1`, der Lauf würde also zwangsläufig scheitern (vom Plan-Prüfer nachgestellt). Ebenso entfällt ein Lauf mit `LatestMajor`: Er gelingt mit jedem Asset und unterscheidet deshalb nicht zwischen ihnen.
   5. Die Zeilenabdeckung in `Summary.txt` muss ≥ 70 % sein (Ausgangswert 94,39 %). Die Trace-Datei kann groß werden. Sie bleibt nur im Scratch- bzw. `test-results/`-Ordner und wird nicht committet.
8. OS-Lane: Den Installationsbefehl **wörtlich aus den geänderten Workflow-Dateien übernehmen**, per Grep aus `pr-staging-ci.yml` und `staging-ci.yml` gelesen. Beide Zeilen müssen identisch sein und `VideoWebPlayer.Tests/bin/Release/net11.0/playwright.ps1 install --with-deps chromium` lauten. So kann ein alter Ordner `net10.0` nichts verdecken. Belegen, dass `VideoWebPlayer.Tests/bin/Release/net11.0/playwright.ps1` vom Build in Schritt 5 erzeugt wurde (Zeitstempel nach dem Build). Braucht `--with-deps` unter Windows erhöhte Rechte, wird ohne den Schalter ausgeführt und die Abweichung dokumentiert (wie in Schritt 1).
9. `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --filter "Category=OsInterface" --logger "trx;LogFileName=test-results-os-interface.trx"`. Bei Fehlschlag folgt `pwsh scripts/Retry-FlakyTests.ps1 -TestProject VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj -PrimaryTrx VideoWebPlayer.Tests/TestResults/test-results-os-interface.trx -Configuration Release`, danach immer `pwsh scripts/Analyze-FlakyTestResults.ps1 -Path VideoWebPlayer.Tests/TestResults`.
10. Publish wie `.github/actions/build-and-package/action.yml` (Zeilen 34/38): `dotnet publish VideoWebPlayer/VideoWebPlayer.csproj -c Release -r win-x64 --self-contained true -o <scratch>/publish/win-x64 -p:Version=0.0.0-local -p:NoWarn=NU1903` und dasselbe mit `linux-x64`. Prüfen: Exit 0. `VideoWebPlayer.runtimeconfig.json` nennt `"tfm": "net11.0"`, und unter `includedFrameworks` stehen `Microsoft.NETCore.App` und `Microsoft.AspNetCore.App` je in einer Version **≥ `11.0.1`**. Die ausgelieferte Laufzeit darf nicht `11.0.0` sein, weil `11.0.0` laut Advisories verwundbar ist. Gegenbeleg in `VideoWebPlayer.deps.json`: Die Einträge `runtimepack.Microsoft.NETCore.App.Runtime.<rid>` und `runtimepack.Microsoft.AspNetCore.App.Runtime.<rid>` tragen dieselbe Version ≥ `11.0.1`. Beide Werte je RID werden in Punkt (8) der Paketmatrix festgehalten. Native Assets sind vorhanden (win-x64: `libSkiaSharp.dll`, `e_sqlite3.dll`; linux-x64: `libSkiaSharp.so`, `libe_sqlite3.so`). Es gibt keine `*HotReload*`-Datei. `msTools.Updater.dll`/`msTools.Backup.dll` liegen in der neuen Version vor (`VideoWebPlayer.deps.json`).

## Neue Klassen

Keine. Einzige mögliche Ausnahme: Ergibt der Modellvergleich eine Schemaänderung, entstehen die von EF erzeugte Migrationsklasse `{Zeitstempel}_{Name}` mit `.Designer.cs` sowie eine Testklasse für das Alt-Backup. Betrifft die Änderung Unique-Indizes, Fremdschlüssel oder Löschverhalten, kommt eine weitere Testklasse für die SQLite-Durchsetzung dazu (siehe Tests).

## Änderungen an bestehenden Klassen

Der Schritt ändert vorrangig Projekt-, CI- und Dokumentationsdateien. Klassenänderungen gibt es nur in den zwei Fällen unten.

### Klassen mit veralteten oder geänderten APIs (Umfang erst nach Build bekannt)

- **Geänderte Methoden:** Nur die Stellen, die der Build unter `net11.0` bzw. die statische Analyse als Fehler meldet. Sie werden auf die vorgesehene Ersatz-API umgestellt, das Verhalten bleibt gleich, und jede Stelle wird in der Paketmatrix dokumentiert. Laut Bestandsaufnahme ist derzeit keine Stelle bekannt.

### `VideoWebPlayerBackupData` (Klasse, `VideoWebPlayer/Services/Backups/VideoWebPlayerBackupData.cs`), nur bei Schemaänderung

- **Geänderte statische Felder:** `OptionalRestoreTables` (Zeile 23) und/oder `OptionalRestoreColumns` (Zeile 51) bekommen die neuen Tabellen bzw. Spalten (`Tabelle.Spalte`). Bei Nicht-Null-Spalten kommt ein Standardwert im passenden `OptionalRestore*Defaults`-Feld dazu.

### Geänderte Nicht-Klassen-Dateien (vollständige Fundstellenliste)

| Datei | Stelle | Änderung |
|-------|--------|----------|
| `VideoWebPlayer/VideoWebPlayer.csproj` | Zeile 3, Paketverweise (u. a. Zeilen 30–56, 72–73) | `net11.0`. 6 Microsoft-Einträge und `Microsoft.Bcl.Cryptography` auf 11.0.x (oder Entfernen bei NU1510). Kommentar der Festlegung aktualisieren. `System.IdentityModel.Tokens.Jwt` nach Regel. `msTools.Backup`/`msTools.Updater` neue Version. Übrige nach Bedarfskriterien. Hot-Reload-Eigenschaft (Zeile 24) unverändert. |
| `VideoWebPlayer.Client/VideoWebPlayer.Client.csproj` | `TargetFramework`, 3 Paketverweise | `net11.0`, 3 Microsoft-Einträge auf 11.0.x |
| `VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` | Zeile 3, Paketverweise (Zeilen 12–24) | `net11.0`. 4 Microsoft-Einträge und `Microsoft.Extensions.Validation` auf 11.0.x (Kommentar Zeile 13 aktualisieren). `msTools.Updater` neue Version. Testwerkzeuge nach Bedarfskriterien. |
| `tools/MarkdownLinkCheck/MarkdownLinkCheck.csproj` | `TargetFramework` | `net11.0` |
| `tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj` | `TargetFramework`, Pakete | `net11.0`. `Microsoft.NET.Test.Sdk`/`xunit.v3`/`xunit.runner.visualstudio` nach Bedarfskriterien, gleiche Versionen wie in `VideoWebPlayer.Tests` |
| `tools/SecretScan/SecretScan.csproj` | `TargetFramework` | `net11.0` |
| `lib/packages/` | nupkg | Neue nupkg `msTools.Backup.<neu>.nupkg` und `msTools.Updater.<neu>.nupkg` hinzufügen, alte per `git rm` entfernen |
| `.github/workflows/pr-staging-ci.yml` | Zeilen 75–83, 129–137, 214–222 | Zweite `dotnet-version`-Zeile `10.0.x` und den dreizeiligen Übergangskommentar entfernen. `dotnet-version: 11.0.x` einzeilig. Schrittname `Setup .NET 11 SDK` |
| `.github/workflows/pr-staging-ci.yml` | Zeile 157 | ReportGenerator-Version anheben (Designentscheidung) |
| `.github/workflows/pr-staging-ci.yml` | Zeile 231 | `VideoWebPlayer.Tests/bin/Release/net10.0/playwright.ps1` → `…/net11.0/playwright.ps1` |
| `.github/workflows/staging-ci.yml` | Zeilen 69–77, 109–117, 191–199 | wie bei `pr-staging-ci.yml` |
| `.github/workflows/staging-ci.yml` | Zeile 136 | ReportGenerator-Version anheben |
| `.github/workflows/staging-ci.yml` | Zeile 208 | Playwright-Pfad `net10.0` → `net11.0` |
| `.github/workflows/release.yml` | Zeilen 36–44 | `10.0.x` samt Kommentar entfernen, Schrittname `Setup .NET 11 SDK` |
| `.github/workflows/security-scan.yml` | Zeilen 29–37 | wie bei `release.yml` |
| `.github/actions/build-and-package/action.yml` | Zeile 3 (Beschreibung), Zeilen 23–31 | Zusatz „(plus, transitionally, the .NET 10 runtime)“ streichen. `10.0.x` samt Kommentar entfernen, Schrittname `Setup .NET 11 SDK` |
| `README.md` | Zeile 7 | Badge `[![.NET 11](https://img.shields.io/badge/.NET-11.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com)` |
| `README.md` | Zeile 56 | Übergangssatz zur .NET-10-Laufzeit streichen. Voraussetzung ist nur noch das .NET 11 SDK (≥ 11.0.101), die Anwendung läuft auf .NET 11 |
| `docs/GUIDE_Installation.md` | Zeile 13, Kopf „Letzte Aktualisierung“ (Zeile 6) | Den Punkt zur .NET-10-Laufzeit streichen, Datum aktualisieren |
| `docs/RELEASE_NOTES.md` | Abschnitt „Important Notes Before Update“ (Zeile 3 ff.) und „Wichtige Hinweise vor dem Update“ (Zeile 184 ff.) | Neuer EN/DE-Eintrag oben: Zielframework `net11.0`, ausgelieferte Laufzeit .NET 11 (≥ 11.0.1), Microsoft-Paketlinie 11.0.x, msTools-Versionen mit Hinweis auf Verhaltensänderungen laut deren Release Notes, ReportGenerator mit der Begründung aus der Designentscheidung (natives `net11.0`-Asset statt Roll-Forward über die Hauptversion; **nicht** „die alte Version liefe nicht“), Wegfall der .NET-10-Laufzeit in der CI und bei Entwicklern, Ergebnis des Modellvergleichs, ggf. Serilog-Ausnahme |
| `docs/projects/task/issue-398-…-microsoft-pak/paketmatrix-schritt-2.md` | neu | Siehe Designentscheidung „Ort der dauerhaften Nachweise“ |
| `docs/projects/task/issue-398-…-microsoft-pak/handover.md` | Bearbeiter-Tabelle, neuer Abschnitt „Schritt 2“ | Eintrag nach `docs/projects/HANDOVER_VORLAGE.md` |

Nachgeprüft, keine Änderung nötig: `docs/help/` (keine .NET-Versionsangaben), `docs/STAGING_WORKFLOW.md`, `docs/INSTALL_Server.md` (keine Treffer für `net10`/`.NET 10`), `.githooks/pre-push` (nennt bereits das .NET 11 SDK), `global.json` (bleibt `11.0.101`, `latestFeature`), `NuGet.config`. Die Umsetzung sucht vor dem Abschluss erneut repositoryweit nach `net10`, `10.0.x`, `.NET 10` und `NET-10` (ohne `docs/features`, `docs/projects`, Build-Ausgaben und ältere Release-Notes-Einträge). Jeder Rest wird bewertet.

## Datenbankmigrationen

| Migrationsname | Betroffene Tabellen/Spalten | Beschreibung der Änderung |
|----------------|----------------------------|---------------------------|
| (bedingt) `{Zeitstempel}_ModellAbgleichNet11` | Laut Ergebnis von `has-pending-model-changes` | Nur bei einer Schemaänderung nach der Anhebung (Ablauf C). Der Ausgangsvergleich meldet keine Änderung. Erwartet wird deshalb **keine** Migration. Das Fehlen wird in der Paketmatrix begründet: Befehl, Ausgabe, Exit-Code und Paketversion. |

## Validierungsregeln

Keine. Es kommen keine Eingaben, Schnittstellen oder Felder dazu. Prüfregeln dieses Schritts sind Build- und Abnahmekriterien (siehe Akzeptanzszenarien).

## Konfigurationsänderungen

| Eintrag | Typ | Standardwert | Zweck |
|---------|-----|--------------|-------|
| `TargetFramework` (6 `.csproj`) | MSBuild-Eigenschaft | `net11.0` (vorher `net10.0`) | Zielframework-Wechsel |
| `dotnet-version` in 9 `actions/setup-dotnet@v6`-Schritten | Workflow-Eingabe | `11.0.x` (vorher `11.0.x` + `10.0.x`) | Übergangslaufzeit .NET 10 entfernen |
| `dotnet-reportgenerator-globaltool --version` (2 Workflows) | Workflow-Befehl | neueste stabile 5.x mit `net11.0`-Asset (Planungsstand `5.6.3`) | Abdeckungsbericht auf dem nativen `net11.0`-Asset statt per Roll-Forward über die Hauptversion. Keine Roll-Forward-Variable im Workflow. |
| Playwright-Installationspfad (2 Workflows) | Workflow-Befehl | `VideoWebPlayer.Tests/bin/Release/net11.0/playwright.ps1` | neuer Ausgabepfad |

Fachliche `appsettings` ändern sich nicht.

## Seiteneffekte und Risiken

- **Neue Hauptversionen und Lizenz:** Neu sind: Microsoft 11.x (MIT, erwartet), `msTools.Updater` 1.x (MIT laut nuspec), `msTools.Backup` 2.x (Lizenzdatei PolyForm Noncommercial 1.0.0, unverändert gegenüber `1.1.0-RC.4`, also kein neues Lizenzrisiko, aber als neue Hauptversion zu dokumentieren), ggf. `System.IdentityModel.Tokens.Jwt` (MIT, gleiche Hauptversion 8). Kopyleft ist nicht absehbar. Die endgültige Prüfung erfolgt in `/license-check` (Lifecycle 9b). Die Paketmatrix führt die Lizenz je Paket.
- **Verhaltensänderungen über `msTools.Updater`:** Zwischen `0.11.0-rc.6` und `1.0.0-rc.1` liegen das Release `0.11.0` (u. a. Korrektur der Nachhollogik des Install-Schedulers #84/#85, IIS-Robustheit, konfigurierbarer Dateierhalt) und die .NET-11-Umstellung (`feat!`). Die Anwendung nutzt `AutoUpdateOptions` (`AutoUpdateExtensions`, `UpdateSettingsService`). Neue Optionen bleiben ungesetzt (Scope-Ausschluss 4). Die Release Notes nennen die übernommenen Bibliotheksänderungen. Die Laufzeitprüfung des Auto-Updates erfolgt in Schritt 6. Die Anhebung hat der Anwender am 2026-12-14 entschieden (siehe Abschnitt „Offene Punkte“). Belegt wird die Verträglichkeit durch die namentlich genannten Testklassen (Tests, „Belege für die neuen msTools-Versionen“).
- **`msTools.Backup` 2.0.0-RC.1:** Die öffentlichen Typen sind laut XML-Doku identisch, das Paket zielt weiter auf `net10.0` (kompatibel mit `net11.0`). Restrisiko gering. Die Backup-Regressionstests im regulären Lauf decken es ab.
- **Shared-Framework-Pruning (NU1510):** Die zwei Festlegungen oder einzelne der 13 Einträge können unter `net11.0` als gekürzt gemeldet werden. Dann wird der Eintrag entfernt (Designentscheidung). Damit ändert sich die Anzahl der expliziten Einträge, nicht die Versionslinie.
- **IdentityModel-Versionsmischung:** Eine Anhebung von JwtBearer kann neuere `Microsoft.IdentityModel.*` verlangen. Ohne Anpassung von `System.IdentityModel.Tokens.Jwt` drohen Laufzeitfehler bei der Token-Validierung. Abgesichert wird das durch die Regel und durch Auth-Tests in beiden Lanes.
- **Analysatorregeln des Analyse-Levels 11:** Neue Regeln oder Veraltungen können Gate 3 brechen und Code-Änderungen erzwingen. Das Risiko einer Verhaltensänderung wird mit der vollen Suite abgefangen.
- **EF Core 11:** Geänderte Konventionen könnten eine Migration erzwingen. Kommt sie, müssen die Schritte 4/5 sie nach dem Merge berücksichtigen (`AGENTS.md` §3). Besonders heikel wären still geänderte Unique-Indizes, Fremdschlüssel oder ein anderes Löschverhalten. Sie würden Datenintegrität bzw. Löschfolgen ändern, ohne dass ein InMemory-Test das bemerkt. Abgesichert wird das durch die SQLite-Tests aus Ablauf C.4 und die bestehenden Constraint-Tests (z. B. `ProgramRuleCursorUniquenessTests`, `SetupsSingleRowMigrationTests`, `PlaylistServiceTests_DeleteWithConflictResolution`), die unverändert grün laufen müssen.
- **ReportGenerator und Roll-Forward:** Das `net11.0`-Asset fordert `Microsoft.NETCore.App` `11.0.0` an. Wer den Lauf lokal oder in der CI mit `DOTNET_ROLL_FORWARD=Disable` ausführt, bekommt einen Startfehler, obwohl `11.0.1` installiert ist. Die Workflows setzen keine solche Variable. Der Nachweis in E.7 läuft deshalb mit Standard-Roll-Forward und belegt das verwendete Asset über `COREHOST_TRACE`.
- **Veralteter Ausgabeordner `net10.0`:** Lokal könnte ein alter `bin/Release/net10.0/playwright.ps1` einen vergessenen CI-Pfad verdecken. Gegenmaßnahme: Der Installationsbefehl wird wörtlich aus den Workflow-Dateien übernommen, und die Grep-Prüfung in Szenario 16 schließt `net10` in `.github` aus.
- **CI erst mit dem Projekt-PR:** Linux-spezifische Fehler (Pfade, `--with-deps`, native `.so`) zeigen sich erst im PR des Projekt-Branches (Scope-Ausschluss 1).
- **Hot Reload unter `net11.0`:** Die Ausnahme aus Schritt 1 könnte sich anders verhalten (Übergabe Schritt 1, Punkte a–c). Abgesichert durch die volle Debug-Suite (vorher 404 bei `hot-reload-settings.json` in 7 E2E-Tests) und den `dotnet watch`-Check.
- **Flackernde Tests unter Last:** Einzelne OsInterface-Tests können in Volläufen ausfallen. Sie werden einzeln mehrfach wiederholt und ehrlich berichtet (Testkonzept).

### Querschnittsliste (nur bei projektweiter Konventionsänderung)

Entfällt. Es gibt keine `inventory/querschnitt.md`, und die Anforderung ändert keine Laufzeitkonvention. Die vollständige Liste der Versionsfundstellen steht oben unter „Geänderte Nicht-Klassen-Dateien“.

## Umsetzungsreihenfolge

1. **Bearbeiter eintragen**
   - Voraussetzungen: Keine.
   - Beschreibung: Fehlt Schritt 2 in der Bearbeiter-Tabelle von `docs/projects/task/issue-398-…-microsoft-pak/handover.md`, wird er mit Status „aktiv“, Bearbeiter, Schritt-Branch `task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-2-tfm-und-pakete` und Datum eingetragen. Committet wird mit Präfix `step:` **auf dem Projekt-Branch** `task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak` (`AGENTS.md` §2), über einen temporären Worktree im Scratch-Verzeichnis. Danach wird der Projekt-Branch in den Schritt-Branch gemergt (Designentscheidung „Bearbeiter-Tabelle auf dem Projekt-Branch“). Geprüft wird auf dem aktuellen Stand des Projekt-Branches, nicht auf dem des Schritt-Branches. Steht dort ein anderer aktiver Bearbeiter, wird abgebrochen und beim Anwender nachgefragt. Bei einer Unterbrechung gilt `AGENTS.md` §5: Arbeitsstand als `step:` auf dem Schritt-Branch, Status „pausiert“ auf demselben Weg auf dem Projekt-Branch.

2. **Ausgangsdaten sichern**
   - Voraussetzungen: Unveränderter Stand `7132dbd` (oder eigener Scratch-Worktree darauf).
   - Beschreibung: Erstens den transitiven Ausgangsgraphen protokollieren (`dotnet list VideoPlayer.sln package --include-transitive`). Zweitens die Alt-Datenbank `<scratch>/alt.db` erzeugen (Ablauf D, Schritt 1). Drittens das Ausgangsaudit mit `DOTNET_CLI_UI_LANGUAGE=en` festhalten (laut Bestandsaufnahme: keine Befunde).

3. **msTools-Versionen aus den privaten Repositories bestimmen und ablegen**
   - Voraussetzungen: `gh`-Anmeldung mit Lesezugriff auf `martin-stromberg/msTools.Backup` und `martin-stromberg/msTools.Updater`.
   - Beschreibung: Ablauf laut Designentscheidung „msTools-Bezug“. Befehle, gefundene Tags, gewählte Version, TFM, Abhängigkeiten und Lizenz in der Paketmatrix festhalten. Neue nupkg nach `lib/packages`, alte per `git rm`. Bei fehlendem Zugriff gilt der Rückfall: Versionen beibehalten, Fehlermeldung dokumentieren, Anwender informieren.

4. **Zielframework und Pakete gemeinsam umstellen**
   - Voraussetzungen: Schritt 3 (nupkg in `lib/packages`). Gewählte 11.0.x-Version ermittelt (`dotnet package search … --exact-match`). Benötigte `Microsoft.IdentityModel`-Version aus der nuspec von JwtBearer 11.0.x.
   - Beschreibung: Ablauf A, Schritte 3–5, in allen sechs `.csproj` in einem Arbeitsgang. Commit erst, wenn Restore und Build (Schritt 5) fehlerfrei sind. Bis dahin höchstens ein `step:`-Zwischencommit bei drohender Unterbrechung (`AGENTS.md` §5).

5. **Build-Fehler beheben, Serilog-Entscheidung, Graph prüfen**
   - Voraussetzungen: Schritt 4.
   - Beschreibung: Ablauf A, Schritte 6–8. Serilog nur bei nachgewiesenem Build-Abbruch anheben. Übrige Abhängigkeiten nach den Bedarfskriterien. Commit „TFM und Pakete“ (`.csproj` + `lib/packages`).

6. **Statische Analyse und Ersatz-APIs**
   - Voraussetzungen: Schritt 5 (Build fehlerfrei).
   - Beschreibung: Ablauf B. Code-Anpassungen in eigenem Commit, jede Ersatz-API in der Paketmatrix.

7. **EF-Modellvergleich und ggf. Migration**
   - Voraussetzungen: Schritt 5. `dotnet-ef` lokal verfügbar.
   - Beschreibung: Ablauf C. Bei einer Migration kommen der Eintrag in `VideoWebPlayerBackupData` und der Alt-Backup-Regressionstest dazu. Betrifft die Migration bzw. die Konventionsänderung einen Unique-Index, einen Fremdschlüssel oder das Löschverhalten, kommen die SQLite-Tests aus Ablauf C.4 dazu, jeweils mit Gegenprobe (Test schlägt ohne die abgesicherte Definition fehl). Alles in einem eigenen Commit.

8. **Anwendungsstart prüfen**
   - Voraussetzungen: Schritt 2 (`alt.db`), Schritt 7.
   - Beschreibung: Ablauf D, Schritte 2–5.

9. **Hot-Reload-Ausnahme bewerten (nur dokumentieren)**
   - Voraussetzungen: Schritt 5.
   - Beschreibung: Laut Übergabe Schritt 1 („Achtung“, Punkte a–c). (a) In der Debug-Ausgabe `VideoWebPlayer.runtimeconfig.dev.json` (bzw. `runtimeconfig.json`) die Schalter `System.Reflection.Metadata.MetadataUpdater.IsSupported` und `System.StartupHookProvider.IsSupported` prüfen. (b) `dotnet watch --project VideoWebPlayer --non-interactive` ohne Opt-in starten. Ohne „An unexpected error occurred“/`KeyNotFoundException` startet es fehlerfrei. (c) Den Opt-in `--property:EnableHotReloadInRuntimeConfigDevFile=true` nachstellen. Ergebnis in die Paketmatrix. Die Eigenschaft bleibt unverändert (Scope-Ausschluss 5). Gestartete Prozesse nur über ihre eigene Prozess-ID beenden.

10. **CI-Workflows anpassen**
    - Voraussetzungen: Schritt 5 (Ausgabepfad `net11.0` existiert). ReportGenerator-Version ermittelt (`dotnet package search dotnet-reportgenerator-globaltool --exact-match`, Asset `tools/net11.0` per Scratch-Installation vorhanden). Der Laufzeitnachweis folgt in Schritt 13 über Ablauf E.7.
    - Beschreibung: Alle Fundstellen aus der Tabelle (9 Setup-Schritte, 1 Action-Beschreibung, 2 Playwright-Pfade, 2 ReportGenerator-Versionen). Danach `grep -rn "10.0.x\|net10" .github` ohne Treffer. Eigener Commit.

11. **Dokumentation aktualisieren**
    - Voraussetzungen: Schritte 3–10 (Versionen und Ergebnisse stehen fest).
    - Beschreibung: `README.md` (Zeile 7, Zeile 56), `docs/GUIDE_Installation.md` (Zeile 13, Kopf), `docs/RELEASE_NOTES.md` (EN und DE). Repositoryweite Restsuche nach `net10`/`10.0.x`/`.NET 10`. Eigener Commit. Die Lifecycle-Schritte 12, 12b und 12c prüfen und ergänzen das später nur noch.

12. **Paketmatrix und Lizenzen dokumentieren**
    - Voraussetzungen: Schritte 3–9.
    - Beschreibung: `paketmatrix-schritt-2.md` vollständig befüllen. Für **jede** direkte `PackageReference` aller sechs Projekte (13 Microsoft-Einträge, 2 Festlegungen, `System.IdentityModel.Tokens.Jwt`, msTools ×3 Einträge, `bunit`, `Microsoft.Playwright`, `xunit.v3` ×2, `xunit.runner.visualstudio` ×2, `Microsoft.NET.Test.Sdk` ×2, `Moq`, `coverlet.collector`, `SQLitePCLRaw.lib.e_sqlite3` ×2, `SkiaSharp`, `SkiaSharp.NativeAssets.Linux.NoDependencies`, `SSH.NET`, `SharpCompress`, `QRCoder`, `Makaretu.Dns.Multicast.New`, `Nito.AsyncEx`, Serilog ×4) sowie für das CI-Werkzeug ReportGenerator gilt: TFM-Assets, verwendetes Asset, Entscheidung, Begründung, neue Hauptversion und Lizenz. Für jede neue Hauptversion zusätzlich der Beleg „Release-Build fehlerfrei“ und „CI-Skripte geprüft“ (`AGENTS.md` §7). Punkte (1)–(7) und (9) werden hier befüllt. Bei (9) stehen zunächst nur die Testklassen, die Ergebnisse folgen in Schritt 13. Die Laufnachweise (8) werden in Schritt 13 ergänzt. Die ReportGenerator-Zeile nutzt die korrigierte Begründung aus der Designentscheidung.

13. **Vollständige Verifikation (Definition of Done)**
    - Voraussetzungen: Schritte 4–12.
    - Beschreibung: Erstens `dotnet build VideoPlayer.sln -c Debug` und `-c Release` (je `--no-incremental`). Zweitens der CI-äquivalente Lauf (Ablauf E, 1–10). Drittens die volle ungefilterte Debug-Suite `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` (DoD `AGENTS.md` §7). Viertens `dotnet test tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj`. Fünftens den Secret-Scanner wie im Pre-Commit-Hook bzw. in `docs/GUIDE_Installation.md` Zeile 191 (`dotnet run --no-restore --project tools/SecretScan/SecretScan.csproj -- --root . --solution VideoPlayer.sln`), Exit 0 erwartet. Sechstens den Linkprüfer-Lauf `dotnet run --no-restore --project tools/MarkdownLinkCheck/MarkdownLinkCheck.csproj -- --root . --solution VideoPlayer.sln`. Siebtens die Wiederholungen der instabilen Tests (Testkonzept). Achtens `dotnet list VideoPlayer.sln package` als Beleg für einheitlich ≥ 11.0.1 bei allen Microsoft-Einträgen der Linie. Neuntens die Ergebnisse aller Läufe mit Befehl, Exit-Code und Zahlen in Punkt (8) der Paketmatrix eintragen, die Ergebnisse der msTools-Belegklassen in Punkt (9). Commit zusammen mit Schritt 14.

14. **Übergabe aktualisieren**
    - Voraussetzungen: Schritt 13.
    - Beschreibung: Abschnitt „Schritt 2“ in `handover.md` nach Vorlage (`docs/projects/HANDOVER_VORLAGE.md`), auf dem Schritt-Branch: erledigt, offen, Entscheidungen, Änderungen außerhalb des Auftrags, Testausführung (Kurzfassung je Lauf, Details in Paketmatrix (8)), Verweis auf die Paketmatrix. Wurde ein Eintrag per NU1510 entfernt, kommt die Überschrift „Für den Prüfer: per NU1510 entfernte Einträge“ dazu (Designentscheidung „Behandlung der zwei Festlegungen bei NU1510“), andernfalls der Satz „Keine Einträge per NU1510 entfernt“. Commit auf dem Schritt-Branch. Den Status in der Bearbeiter-Tabelle setzt der Lifecycle beim Abschluss des Schritts auf dem Projekt-Branch (Designentscheidung „Bearbeiter-Tabelle auf dem Projekt-Branch“).

## Tests

### Neue Tests

| Test / Hilfsmethode | Testklasse | Was wird geprüft / bereitgestellt? |
|--------------------|------------|-------------------------------------|
| (bedingt, nur bei Migration) `ReadFromAsync_LegacyBackupWithout{NeueTabelleOderSpalte}_RestoresSuccessfully` | neue Klasse `VideoWebPlayerBackupDataTests_{Migrationsthema}` in `VideoWebPlayer.Tests/Services/Backups/` (Muster: `VideoWebPlayerBackupDataTests_TvSenderOnAir`) | Ein Alt-Backup ohne die neue Tabelle/Spalte wird gegen **echtes SQLite** wiederhergestellt. Fehlende Werte bekommen den Standardwert. |
| (bedingt, nur bei Migration) `WriteToAndReadFromAsync_CurrentBackup_Restores{…}Completely` | dieselbe Klasse | Roundtrip des aktuellen Backups inklusive neuer Struktur |
| (bedingt, nur bei geändertem Unique-Index) `{Tabelle}_{Schlüssel}_DuplicateRejectedByUniqueIndex` und `{Tabelle}_{Schlüssel}_AllowedCombinationsSaved` | neue Klasse `{Tabelle}ConstraintTests_Net11` in `VideoWebPlayer.Tests/` (Muster: `ProgramRuleCursorUniquenessTests`, Fixture `ProgramScheduleTestDb` bzw. passende vorhandene SQLite-Fixture wie `PairingTestDb`/`PlaylistServiceTestBase`) | Gegen **echtes SQLite**: Ein Duplikat scheitert mit `DbUpdateException` (innere `SqliteException`), erlaubte Kombinationen werden gespeichert. Gegenprobe: Ohne die Indexdefinition schlägt der Test fehl. |
| (bedingt, nur bei geändertem Fremdschlüssel) `{Abhängig}_WithMissingPrincipal_RejectedByForeignKey` | dieselbe Klasse | Gegen echtes SQLite (Fremdschlüsselprüfung aktiv, wie in der Anwendung): Ein abhängiger Datensatz ohne Prinzipal scheitert. Gegenprobe wie oben. |
| (bedingt, nur bei geändertem Löschverhalten) `Delete{Prinzipal}_{Erwartung}` (z. B. `_CascadesTo{Abhängig}`, `_SetsNull{Spalte}`, `_IsRejected`) | dieselbe Klasse | Gegen echtes SQLite: Das Löschen des Prinzipals bewirkt genau das festgelegte Verhalten, geprüft über den Datenbankzustand nach `SaveChangesAsync` und einem frischen Kontext (kein Change-Tracker-Effekt). Gegenprobe wie oben. |
| (bedingt, nur wenn die Migration Bestandsdaten berührt, z. B. neuer Unique-Index über Spalten mit möglichen Dubletten) `Migration_{Name}_{Erwartung}` | neue Klasse `{Name}MigrationTests` (Muster: `SetupsSingleRowMigrationTests`) | SQLite-In-Memory-Datenbank per `IMigrator.MigrateAsync` auf die Vorgänger-Migration, Bestandsdaten per Roh-SQL, Migration auf den neuen Stand. Sie gelingt, und die Daten bleiben wie festgelegt erhalten. |

Sonst sind keine neuen Tests nötig. Der Schritt ändert kein Verhalten, sein Nachweis ist die unveränderte, vollständig grüne Bestandssuite unter `net11.0`. Bei einem Build ohne Migration bleibt die Tabelle leer.

### Betroffene bestehende Tests

Keine geplant. Scheitern Tests nach der Umstellung, gilt:
- Ursache ist eine dokumentierte API- oder Verhaltensänderung (Framework, EF Core, `msTools.Updater`, Testwerkzeug): Der **Produktivcode** wird auf die Ersatz-API umgestellt. Testcode wird nur geändert, wenn die Testinfrastruktur selbst eine entfernte API nutzt. Dabei werden Erwartungen nicht abgeschwächt, und es gibt kein `Skip`. Jede solche Anpassung kommt mit Begründung in die Paketmatrix.
- Ursache sind Last oder Timing: einzelne Wiederholung gemäß Testkonzept, ehrlicher Bericht.
- Backup-Regressionstests (`VideoWebPlayerBackupDataTests_DevicePairing`, `_TvSenderOnAir`, `_ProgramSlotIsClipFill`) und Constraint-/Löschverhaltenstests (u. a. `ProgramRuleCursorUniquenessTests`, `SetupsSingleRowMigrationTests`, `PlaylistServiceTests_DeleteWithConflictResolution`) müssen unverändert gegen echtes SQLite grün laufen.

### Belege für die neuen msTools-Versionen

Die neuen Hauptversionen `msTools.Updater` 1.x und `msTools.Backup` 2.x bekommen keine eigenen neuen Tests, weil sich ihre Nutzung nicht ändert. Als Beleg dienen die bestehenden Testklassen, die die Bibliotheken direkt verwenden (`using msTools.Updater` bzw. `using msTools.Backup`, beim Planen geprüft). Sie werden in Punkt (9) der Paketmatrix namentlich mit Lane und Ergebnis aufgeführt:

| Paket | Testklasse | Datei | Lane |
|-------|------------|-------|------|
| `msTools.Updater` | `MsToolsUpdaterIntegrationTests` | `VideoWebPlayer.Tests/Services/MsToolsUpdaterIntegrationTests.cs` | regulär (E.6) und Debug-Volllauf |
| `msTools.Updater` | `AutoUpdateProtectedFilesTests` | `VideoWebPlayer.Tests/Services/AutoUpdateProtectedFilesTests.cs` | regulär und Debug-Volllauf |
| `msTools.Updater` | `UpdateSettingsServiceTests`, `UpdateSettingsServiceTests_Iis` | `VideoWebPlayer.Tests/Services/UpdateSettingsServiceTests*.cs` | regulär und Debug-Volllauf |
| `msTools.Updater` | `UpdatesPageE2ETests` | `VideoWebPlayer.Tests/UpdatesPageE2ETests.cs` | die Lane, in der die Klasse laut Kategorie läuft (E.6 oder E.9), und der Debug-Volllauf |
| `msTools.Backup` | `VideoWebPlayerBackupFacadeTests` | `VideoWebPlayer.Tests/Services/Backups/VideoWebPlayerBackupFacadeTests.cs` | regulär und Debug-Volllauf |
| `msTools.Backup` | `RestoreBackupJobServiceTests` | `VideoWebPlayer.Tests/RestoreBackupJobServiceTests.cs` | regulär und Debug-Volllauf |
| `msTools.Backup` | `BackupUploadE2ETests` | `VideoWebPlayer.Tests/BackupUploadE2ETests.cs` | die Lane laut Kategorie (E.6 oder E.9) und der Debug-Volllauf |
| `msTools.Backup` | `VideoWebPlayerBackupDataTests*` | `VideoWebPlayer.Tests/Services/Backups/` | regulär und Debug-Volllauf |

Die tatsächliche Lane je Klasse wird aus den TRX-Dateien bestimmt und nicht angenommen. Läuft eine dieser Klassen in keiner der Lanes (z. B. weil sie übersprungen wird), ist das eine Abweichung, die im Handover genannt wird.

### Testkonzept und Wiederholung instabiler Tests

| Lauf | Befehl / Filter | Erwartung |
|------|-----------------|-----------|
| Regulär (Release, Abdeckung) | Ablauf E.6 | 2578 bestanden (± neue Tests), 0 fehlgeschlagen, Abdeckung ≥ 70 % |
| OsInterface (Release) | Ablauf E.9 inklusive Retry- und Analyse-Skript | 433 Tests, 0 fehlgeschlagen nach Wiederholung, 2 dokumentierte Skips |
| Voll ungefiltert (Debug) | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` | alle grün bis auf 2 dokumentierte Skips. Insbesondere kein 404 auf `hot-reload-settings.json` |
| Instabil 1 einzeln | `--filter "FullyQualifiedName~TvSenderOnAirE2ETests.Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage"` (Release, `--no-build`), **5 getrennte Läufe** | Ergebnis je Lauf protokolliert |
| Instabil 2 einzeln | `--filter "FullyQualifiedName~LiveTvClipBlocksE2ETests.LiveTv_ClipRun_RendersAggregatedBlockRow_WithInlineDetail"`, **5 getrennte Läufe** | Ergebnis je Lauf protokolliert |
| Instabil 3 einzeln | `--filter "FullyQualifiedName~TVSenderAdminClipBlocksE2ETests.Sendeplan_ClipFillBlock_ShowsBlockCardAndDetailOverlay"`, **5 getrennte Läufe** | Ergebnis je Lauf protokolliert |
| Weitere Ausfälle in Volläufen | Betroffenen Test einzeln mit eigenem Filter mindestens 3× wiederholen | Ergebnis ehrlich berichten. Ein dauerhafter Ausfall ist ein Befund, kein Flackern. |
| Linkprüfer | `dotnet test tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj` | 6/6 |
| Secret-Scanner | Schritt 13 | Exit 0 |

Ein Test, der in allen 5 Einzelläufen scheitert oder in Einzelläufen mehr als einmal ausfällt, gilt als Abweichung und wird nicht als Flackern abgetan.

### E2E-Tests (primärer Funktionsnachweis)

| Priorität | Szenario | Testdatei / Testklasse | Abgedecktes Akzeptanzkriterium | Warum E2E nötig ist |
|-----------|----------|------------------------|-------------------------------|-------------------|
| Pflicht | Gesamter bestehender E2E-Bestand (`Category=OsInterface`, Playwright, rund 45 Dateien, u. a. `TvSenderOnAirE2ETests`, `LiveTvClipBlocksE2ETests`, `TVSenderAdminClipBlocksE2ETests`, `DevicePlaylistE2ETests_*`) läuft unverändert unter `net11.0` mit Browserinstallation über den neuen Pfad | bestehende Klassen in `VideoWebPlayer.Tests` | „Volle Testsuite grün inkl. Oberflächentests“, „Browserinstallation nutzt neuen Ausgabepfad“, „fachliches Verhalten unverändert“ | Nur echte Browserläufe gegen den realen Host belegen, dass Blazor-Rendering, Identity-Anmeldung (JwtBearer/Cookies), statische Assets und Hot-Reload-Assets unter dem neuen Framework funktionieren. Unit- und bunit-Tests sehen weder Middleware-Pipeline noch Browserverhalten. |
| Pflicht | Debug-E2E ohne 404 auf `/_framework/dotnet-browser-tools/hot-reload-settings.json` | die 7 in Schritt 1 betroffenen E2E-Tests im ungefilterten Debug-Lauf | Hot-Reload-Ausnahme wirkt unter `net11.0` weiter | Der Fehler war nur im Browser sichtbar |

Neue E2E-Tests sind nicht erforderlich. Der Schritt führt keinen neuen oder geänderten Benutzerfluss ein, und alle über die UI erreichbaren Abläufe bleiben fachlich gleich. Ihr Nachweis ist der vollständige bestehende E2E-Bestand. Er ist hier der primäre Funktionsnachweis und wird vollständig mit neuem Installationspfad ausgeführt.

Bestehende E2E-Tests, die angepasst werden müssen: Keine.

## Akzeptanzszenarien

| # | Szenario | Auslöser | Ausgangszustand | Schritte | Sichtbare Wirkung | Nachweis |
|---|----------|----------|------------------|----------|-------------------|----------|
| 1 | **Happy Path: vollständige Umstellung** | Bearbeiter führt Schritt 2 aus | Stand `7132dbd`, alle Projekte `net10.0`, Microsoft `10.0.16`, `lib/packages` mit alten msTools, CI mit `10.0.x`, README mit .NET-10-Badge. Es gibt noch keine Paketmatrix, keinen Bearbeiter-Eintrag für Schritt 2 und keinen Ausgabeordner `net11.0`. | Umsetzungsreihenfolge 1–14 | Erstens: Alle sechs `.csproj` zielen auf `net11.0`, alle 13 Microsoft-Einträge und beide Festlegungen (bzw. die über NU1510 begründet entfernten) stehen einheitlich auf derselben 11.0.x-Version ≥ 11.0.1. Zweitens: msTools in der neuesten Version aus den privaten Repositories. Drittens: Build Debug/Release fehlerfrei, alle CI-Gates lokal grün, volle Suite grün. Viertens: Publish win-x64/linux-x64 mit `net11.0`-Runtimeconfig. Fünftens: README-Badge „.NET 11“, Release Notes mit Eintrag. Sechstens: Paketmatrix vollständig. | Laufnachweise aus Schritt 13 in Paketmatrix (8), `dotnet list package`, Paketmatrix, Git-Diff, Bearbeiter-Commit auf dem Projekt-Branch |
| 2 | Bestehende Installation (Datenbank im Altstand) startet mit neuem Stand | Start der neuen Build-Ausgabe | `alt.db` aus dem Ausgangsstand, letzte angewendete Migration `20261108204836_AddSetupTvSenderOnAir` | Ablauf D.2–D.3 | Start ohne Ausnahme, „Now listening on“ im Log, `migrations list` ohne „(Pending)“ | Konsolenlog, Ausgabe `dotnet ef migrations list` |
| 3 | Neuinstallation ohne Datenbank | Start der neuen Build-Ausgabe | Datenbankdatei fehlt | Ablauf D.4 | Datenbank wird erzeugt, alle Migrationen angewendet, Start fehlerfrei | wie 2 |
| 4 | Modellvergleich ohne Änderung (erwartet) | `dotnet ef migrations has-pending-model-changes` | Pakete auf 11.0.x | Ablauf C.2–C.3 | „No changes have been made to the model since the last migration.“, Exit 0. Keine neue Migration, Begründung in der Paketmatrix. | Log, Paketmatrix |
| 5 | Modellvergleich mit Änderung (Alternative) | wie 4 | EF Core 11 ändert eine Konvention | Ablauf C.4 | Migration vorhanden, `VideoWebPlayerBackupData` erweitert, Alt-Backup-Test gegen SQLite grün, Vergleich danach „No changes“. Betrifft die Änderung Unique-Index, Fremdschlüssel oder Löschverhalten, laufen zusätzlich die SQLite-Constraint-Tests grün, und ihre Gegenprobe ist belegt. | neuer Regressionstest, Constraint-Tests (bedingt), Log, Paketmatrix |
| 5a | Konventionsänderung bei Unique-Index, Fremdschlüssel oder Löschverhalten (Alternative) | wie 4 | EF Core 11 würde einen Index, Fremdschlüssel oder das `onDelete`-Verhalten ändern | Ablauf C.4, letzter Unterpunkt | Entweder die Migration bleibt (fachlich gewollt), oder die bisherige Festlegung wird im Modell ausdrücklich beibehalten und der Vergleich ergibt „No changes“. In beiden Fällen sichert ein SQLite-Test das tatsächlich geltende Verhalten ab und schlägt in der Gegenprobe fehl. | neue Constraint-Testklasse, TRX, Gegenprobe in der Paketmatrix |
| 6 | Alt-Backup-Wiederherstellung unter EF Core 11 | regulärer Testlauf | bestehende Alt-Backup-Testdaten | Ablauf E.6 | `VideoWebPlayerBackupDataTests_*` grün gegen echtes SQLite | TRX |
| 7 | Sicherheitsstand | Gate 2 lokal | Pakete auf 11.0.x | `DOTNET_CLI_UI_LANGUAGE=en dotnet list VideoPlayer.sln package --vulnerable --include-transitive` | 6× „has no vulnerable packages“, kein `Severity`-Treffer. Kein Microsoft-Paket auf `11.0.0`. Neubewertung gegenüber dem Ausgangsaudit in der Paketmatrix. | Log, `dotnet list package` |
| 8 | Browserinstallation über den neuen Pfad | CI-Befehl lokal | Release-Build des Testprojekts unter `net11.0` vorhanden. Ein alter Ordner `net10.0` darf existieren, wird aber nicht benutzt. | Ablauf E.8 mit dem wörtlich aus den Workflow-Dateien übernommenen Befehl | Installation erfolgreich, anschließend OsInterface-Lane grün | Log, TRX |
| 9 | Abdeckungsbericht nur mit .NET 11 | Gate 4b lokal | ReportGenerator in neuer Version in einem Scratch-`--tool-path`. Lokal ist zusätzlich die globale `5.5.11` installiert und `11.0.1` die einzige 11er-Laufzeit. Es ist keine Roll-Forward-Variable gesetzt. | Ablauf E.7 wie in der CI, ohne Roll-Forward-Variable, mit `COREHOST_TRACE=1`/`COREHOST_TRACEFILE` | Exit 0, `Summary.txt` mit Zeilenabdeckung ≥ 70 %. Der Trace zeigt die Anwendung aus `tools\net11.0\any\`, das aufgelöste Framework `Microsoft.NETCore.App` 11.0.x und `hostpolicy.dll` aus `shared\Microsoft.NETCore.App\11.0.x\`. Die verwendete `ReportGenerator.runtimeconfig.json` nennt `"tfm": "net11.0"`. | Trace-Auszug und `runtimeconfig.json` in Paketmatrix (8), `Summary.txt` |
| 10 | Pflicht-Analyse ohne neue Ausnahmen | Gate 3 lokal | `WarningsNotAsErrors`-Liste unverändert | Ablauf B | Exit 0. Jede behobene Warnung mit Ersatz-API in der Paketmatrix. Diff der Workflow-Zeile 117 leer. | Log, Git-Diff |
| 11 | Serilog bleibt (erwartet) | Build nach Paketwechsel | Serilog `10.0.0`/`10.0.1`/`6.1.1`/`7.0.0` | Ablauf A.7 | Build grün, Serilog unverändert, Entscheidung dokumentiert | Build-Log, Paketmatrix |
| 12 | Serilog erzwingt Anhebung (Alternative) | wie 11 | Restore/Build scheitert mit Fehlercode zu einem Serilog-Paket | Ablauf A.7 | Nur das betroffene Paket minimal angehoben, Fehlerlog und Begründung dokumentiert, Hinweis an Schritt 3 im Handover | Build-Log vorher/nachher |
| 13 | Private msTools-Quelle nicht erreichbar (Rückfall) | `gh release list` scheitert | keine Leseberechtigung oder kein Netz | Designentscheidung „msTools-Bezug“, Rückfall | Bisherige Versionen bleiben, Fehlermeldung dokumentiert, Punkt im Handover und im Bericht an den Anwender. Build und Tests unter `net11.0` belegen die Verträglichkeit der alten Versionen. | Paketmatrix, Handover |
| 14 | Instabile Tests | Einzelwiederholung | volle Suite gelaufen | Testkonzept, je Test 5 getrennte Läufe | Ergebnis je Test und Lauf im Bericht, kein Test deaktiviert | Logs/TRX je Lauf |
| 15 | Publish für Windows und Linux | Publish-Befehle der Build-Aktion lokal | Release-Stand | Ablauf E.10 | Exit 0, `runtimeconfig.json` mit `"tfm": "net11.0"` und `includedFrameworks` `Microsoft.NETCore.App`/`Microsoft.AspNetCore.App` je ≥ `11.0.1` (nicht `11.0.0`), passende `runtimepack.*`-Versionen in `deps.json`, native SkiaSharp- und SQLite-Assets je RID, neue msTools-DLLs, keine Hot-Reload-Datei | Verzeichnislisten, `runtimeconfig.json`, `deps.json`-Auszug in Paketmatrix (8) |
| 16 | CI-Definitionen ohne .NET 10 | Suche nach `10.0.x`/`net10` in `.github` | nach Schritt 10 | `grep -rn "10.0.x\|net10" .github` | Keine Treffer. 9× `dotnet-version: 11.0.x`, 2× Playwright-Pfad `net11.0`. | Grep-Ausgabe |

## Offene Punkte

Keine. Die beiden ursprünglich offenen Punkte wurden am 2026-12-14 vom Anwender jeweils gemäß der empfohlenen
Lösung entschieden:

1. `msTools.Updater` wird auf `1.0.0-rc.1` angehoben (einzige Updater-Linie für `net11.0`, baut selbst auf
   `11.0.1` auf). Die mitgebrachten Bibliotheksänderungen (Korrektur der Nachhollogik des Install-Schedulers
   #84/#85, robusteres IIS-Update, neuer optionaler Dateierhalt) werden übernommen, da sie Fehlerkorrekturen
   bzw. Opt-in-Funktionen sind, die dieses Projekt selbst angefordert hat
   (`docs/Anforderung_msTools_Updater_Dateierhalt.md`). Neue Optionen/Konfigurationen bleiben ausgeschaltet
   (Scope-Ausschluss 4); die Laufzeitprüfung des Auto-Updates erfolgt in Schritt 6. Die Release Notes nennen
   die übernommenen Änderungen.
2. `msTools.Backup` wird auf `2.0.0-RC.1` angehoben (Regel „neueste verfügbare Version, auch RC"). Die
   Lizenz „PolyForm Noncommercial 1.0.0" ist unverändert gegenüber `1.1.0-RC.4` und wird in der Paketmatrix und
   in `/license-check` erneut dokumentiert.

