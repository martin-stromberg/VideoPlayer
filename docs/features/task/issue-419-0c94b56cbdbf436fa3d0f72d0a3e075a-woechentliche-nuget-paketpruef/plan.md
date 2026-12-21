# Umsetzungsplan: Wöchentliche NuGet-Paketprüfung (2026-W52, Issue #419)

## Übersicht

Wartungszyklus ohne Produktivcode-Änderung: Vollständige Prüfung aller direkten **und** transitiven NuGet-Abhängigkeiten der `VideoPlayer.sln`, begründete Umsetzung unbedenklicher Updates in klar getrennten Commits bzw. dokumentierte Zurückstellung risikoreicher oder unreifer Kandidaten. Betroffen sind ausschließlich die sechs csproj-Dateien, die Ergebnisdokumentation (PR-Body) sowie `changes.log`/`docs/RELEASE_NOTES.md` und die Lifecycle-Artefakte (Tasks-Datei mit Nachweisen). Die Ausgangslage (null vulnerable, null deprecated, drei echte direkte Outdated-Kandidaten) ist durch die Bestandsaufnahme erhoben; die transitive Veraltungsprüfung ist — entgegen der ersten Planfassung — **vollständig** möglich: Der bereits in den Release Notes dokumentierte SDK-Workaround (`--include-prerelease`, NuGet/Home#15134) liefert die vollständige transitive Outdated-Liste (in der Planung verifiziert: Exit 0), und ein nicht zu committendes Hilfsskript gleicht alle transitiven Pakete paketweise gegen die nuget.org-Registration ab. Ergebnisform ist in beiden Ausgängen ein PR gegen `staging` (siehe Designentscheidungen).

## Scope-Klärung

|| Feld | Festlegung |
||------|------------|
|| Verarbeitungseinheit | Ein NuGet-Paket (direkt oder transitiv) im Prüfzyklus 2026-W52; je Paket genau eine dokumentierte Bewertung („umgesetzt" / „zurückgestellt" / „kein Update erforderlich") |
|| Auslösende Ereignisse | Wöchentlicher Lifecycle-Auftrag aus GitHub-Issue #419 (nach dem Security-Scan `security-scan.yml`) |
|| Erwartete Wirkung | **In jedem Fall** ein Sammel-PR gegen `staging` mit vollständiger Ergebnisdokumentation im PR-Body: Ausgang (a) mit umgesetzten Updates in getrennten Commits; Ausgang (b) — kein Update umsetzbar — als dokumentationsführender PR, dessen Gegenstand die Ergebnisartefakte sind (Tasks-Datei mit Nachweisen, `changes.log`/`RELEASE_NOTES.md`-Eintrag des Zyklus). Textueller Beleg und Begründung: Designentscheidung „Ergebnisform". |
|| Umgang mit fehlenden Objekten | Security-Scan-Artefakt `vulnerable-packages-scan`: vorhanden (Run 50792500030, null Befunde) → **wiederverwenden**. Transitive Outdated-Auswertung ohne Workaround: mit SDK 11.0.101 nicht verfügbar (Werkzeugfehler NuGet/Home#15134) → dokumentierter Workaround `--include-prerelease` plus paketweisem Registration-Abgleich per Hilfsskript verwenden (beides in der Planung als machbar verifiziert). Branch `staging`: als Arbeitsbasis wiederverwenden; ändert er sich grundlegend, Merge + Teilscope verwerfen (Präzedenz Issue #410). Risikoreiche Kandidaten: nicht verwerfen, sondern dokumentieren/eskalieren |

### Scope-Ausschlüsse

|| # | Einschränkung / Ausschluss | Begründung | Status |
||---|----------------------------|------------|--------|
|| 1 | Keine Updates von `msTools.Backup`/`msTools.Updater` (lokaler Feed `lib/packages`) | Interner Freigabeprozess, in der Anforderung verbindlich ausgeschlossen | bestätigt (Anforderung, Scope-Ausschluss) |
|| 2 | Keine Updates ohne sieben Tage Reifezeit seit Veröffentlichung auf nuget.org — bemessen zum Zeitpunkt der tatsächlichen Umsetzungsentscheidung, nicht zum Planungsdatum | Verbindliche Vorgabe der Anforderung | bestätigt (Anforderung) |
|| 3 | Keine Security-Major-Upgrades im selben Lauf; keine Pre-release-Erhöhungen ohne stabile Alternative | Konservative Vorgabe des Issues (offene Fragen 1+2 der Anforderung damit entschieden) | bestätigt (Anforderung) |
|| 4 | Keine Deaktivierung/Abschwächung von Tests, auch nicht bei Playwright-Flakes | AGENTS.md Definition of Done | bestätigt (Anforderung) |
|| 5 | Keine Versionsänderung ohne kurze Begründung je Paket | Verbindliche Vorgabe der Anforderung | bestätigt (Anforderung) |

Die Ausschlüsse sind keine Einschränkungen gegenüber einer Nutzererwartung, sondern verbindliche Vorgaben der Anforderung selbst; sie werden hier der Vollständigkeit halber geführt und gelten als durch die Anforderung bestätigt.

**Keine weiteren Ausschlüsse erforderlich.** Die zwei in der Plan-Gegenprüfung beanstandeten Einschränkungen entfallen beide: (1) Die Ergebnisform ist kein Ausschluss, weil die Anforderung den Issue-Kommentar-Weg zwar textuell anbietet („Dokumentiere auch dann knapp **im Issue oder PR**, wenn keine Updates erforderlich waren"), der Plan aber die in jeder Lesart voll compliant Variante wählt — den PR in jedem Fall (Begründung in den Designentscheidungen). (2) Die transitive Veraltungsprüfung wird **vollständig** durchgeführt (Workaround + paketweiser Registration-Abgleich), eine selektive Einschränkung existiert nicht mehr.

## Designentscheidungen

|| Komponente / Bereich | Gewählter Ansatz | Begründung |
||----------------------|-----------------|------------|
|| Ergebnisform — einheitlich in beiden Ausgängen | **Immer ein PR gegen `staging`**, auch wenn kein Update umsetzbar ist (Ausgang b). Der PR ist dann kein „leerer" PR: Sein Gegenstand ist die vollständige Ergebnisdokumentation in repofester Form — die Tasks-Datei mit den finalen Nachweisen, der `changes.log`/`RELEASE_NOTES.md`-Eintrag des Zyklus sowie die Prozessartefakte (handover/acceptance gemäß AGENTS.md) — und der PR-Body trägt die geforderte Ergebnistabelle. Der Branch wird **nicht** ohne PR verworfen | Textueller Beleg aus Issue #419 (Originalwortlaut): „Dokumentiere auch dann knapp **im Issue oder PR**, wenn keine Updates erforderlich waren" und „Dokumentiere sie stattdessen im PR-Body **oder, wenn kein PR entsteht**, als eigenes Folge-Issue" — die Anforderung bietet den Issue-Weg an und denkt den PR-losen Fall mit, verlangt aber als erwartete Wirkung und Qualitätsrahmen den PR („Für jeden entstehenden Pull Request gilt: …", PR-Body-Tabelle). Die PR-Variante erfüllt **beide** Lesarten vollständig und ist die dem Staging-Prozess verträglichste: (1) Einheitlicher Abschlussweg — `Closes #419` im PR schließt das Issue bei der Promotion nach main, statt den Staging-Workflow durch direktes `gh issue close` zu umgehen (globale Regel zu Closing-Keywords); ein zyklusweise wechselnder Abschlussweg wäre inkonsistent. (2) Präzedenz PR #416: Die Tasks-Datei mit den finalen Test-/Scan-Nachweisen sowie handover/acceptance wurden dort als PR-Inhalt committed — diese Artefakte entstehen in jedem Zyklus; ohne PR gingen sie verloren oder blieben untracked. Ein „leerer" PR existiert faktisch nicht. (3) `changes.log`/`RELEASE_NOTES.md` werden laut Vorzyklus-Praxis „je Zyklus mit Scope und Zurückstellungen gepflegt" — die Zurückstellungen existieren auch im Leerfall (QRCoder, Playwright, Serilog.Sinks.File u. a.), und die Release Notes kennen wartungs-/verifikationsonly-Einträge ohne Funktionsänderung („maintenance only — no functional change", Issue #410; Verifikationseinträge zu Issue #398). Der Leerfall-Eintrag ist knapp: Prüfung durchgeführt, keine Updates erforderlich, Zurückstellungen mit Grund. Die Issue-Kommentar-Variante ist damit textuell erlaubt, aber bewusst nicht gewählt |
|| Transitive Veraltungsprüfung — vollständig statt Stichprobe | **Vollständiger automatisierter Abgleich** aus zwei unabhängigen Säulen: (1) `dotnet list VideoPlayer.sln package --outdated --include-transitive --include-prerelease` — der dokumentierte Workaround für den SDK-Fehler NuGet/Home#15134 (steht bereits in `docs/RELEASE_NOTES.md`: „wurde lokal der Workaround `--include-prerelease` erfolgreich verwendet"); in der Planung verifiziert: Exit 0, vollständige Liste aller direkten und transitiven Pakete, deren aufgelöste Version vom absolut neuesten Stand abweicht (35 eindeutige Pakete zum Planungszeitpunkt). Diese Liste ist eine vollständige Obermenge der veralteten stabilen Kandidaten: Jedes Paket mit neuerer stabiler Version erscheint darin zwangsläufig; nicht gelistete Pakete sind aktuell. Pre-release-Update-Ziele in der Ausgabe werden nicht als Ziel bewertet, sondern je Paket die neueste **gelistete stabile** Version ermittelt. (2) Nicht zu committendes Hilfsskript (PowerShell/Python), das **jedes** eindeutige Paket der vollständigen transitiven Auflistung (`dotnet list VideoPlayer.sln package --include-transitive` — funktioniert fehlerfrei; zum Planungszeitpunkt 147 eindeutige Pakete in 231 Projektzeilen) einzeln gegen die nuget.org-Registration abfragt: neueste gelistete stabile Version, deren Veröffentlichungsdatum, unlisted-/deprecated-Status. Abweichung aufgelöste Version ≠ neueste gelistete stabile Version wird je Paket gemeldet und in die Bewertungstabelle übernommen. Beide Säulen werden gegengeprüft: Die Menge der scriptseitig gemeldeten Veraltungen muss in der Workaround-Scan-Liste enthalten sein. Der SDK-Werkzeugfehler selbst bleibt dokumentierter Befund (incl. Release-Notes-Verweis) | Machbarkeit in der Planung positiv verifiziert (Workaround-Scan Exit 0; Auflistung ohne `--outdated` funktioniert; 147 Registration-Abfragen sind trivial automatisierbar und in wenigen Minuten gelaufen). Damit entfällt die ursprünglich geplante risikoadäquate Stichprobe — die Anforderung („Prüfe direkte und transitive NuGet-Abhängigkeiten", „`--outdated --include-transitive` auswerten") wird wörtlich erfüllt, ohne dass ein Scope-Ausschluss nötig ist. Das Hilfsskript wird nicht committed (temporäres Prüfwerkzeug), sein Ergebnisprotokoll (CSV/Log mit je Paket: aufgelöst/neueste stabil/Veröffentlichungsdatum) ist dagegen Nachweis und wird in der Ergebnisdokumentation benannt. Pre-release-Rauschen (dev-/beta-Stände in der Scan-Ausgabe) wird durch die registrierungsseitige Stabil-Version-Bewertung herausgefiltert — die Reifezeitregel bleibt unberührt |
|| Reifezeit-Bemessung | Die Sieben-Tage-Reifezeit wird zum **Datum der tatsächlichen Umsetzungsentscheidung** bewertet, nicht zum Planungsdatum 2026-12-21. Konkret: Erfolgt die Umsetzung am/after 2026-12-25 bzw. 2026-12-26, werden `Microsoft.Playwright` 1.66.1 (reif ab 25.12.) und `QRCoder` 1.10.0 (reif ab 26.12.) **neu bewertet** — Veröffentlichungsdaten werden ohnehin je Kandidat an der Registration verifiziert. QRCoder ist dann ein niedrigriskanter Minor-Kandidat (MIT) und wird voraussichtlich umgesetzt; bei Playwright bleibt zusätzlich die Breaking-Change-Analyse der 1.66-Linie gegen die Testinfrastruktur (`ChromiumTestLauncher`, E2E-Suite) verbindlich — bei jedem Zweifel Zurückstellung | Die Regel der Anforderung („deren Veröffentlichung auf nuget.org älter als sieben Tage ist") bezieht sich auf den Zeitpunkt der Übernahmeentscheidung. Eine Zurückstellung allein wegen des Planungsdatums wäre bei späterer Umsetzung sachlich falsch; umgekehrt bleibt die im-Zweifel-konservative Lesart gewahrt, weil die Recherche der Daten ohnehin Teil der Umsetzung ist |
|| Entscheidungsvorwegnahme je Kandidat | Recherche (nuget.org-Registration: Veröffentlichungsdatum; Release Notes/GitHub: Breaking Changes, Lizenz) ist Teil der Umsetzung; der Plan legt je Kandidat die Entscheidungsrichtung und die verbindlichen Kriterien fest (siehe Programmablauf „Kandidatenbewertung") | Unverändert zur ersten Planfassung — begründete Vorwegstrukturierung mit verbindlichen Kriterien statt fertiger Entscheidung |
|| Flake `TVSenderAdminE2ETests.Admin_CreateEditDeactivateDeleteRule` | Kein Paketbefund, keine Teständerung. Im Abschlussbericht ehrlich ausgewiesen (Vorlauf: 1 Fehlschlag, dreimal isoliert bestanden). Tritt er im Abschlusslauf erneut auf: einzeln mehrfach wiederholen und dokumentieren | AGENTS.md-Regel: kein Deaktivieren/Abschwächen; der Fehlschlag ist preexisting dokumentiert (Bestandsaufnahme, tests.md) |

## Programmabläufe

### Scan-Sequenz zu Beginn (Verifikation des Ausgangsstands)

1. `dotnet restore VideoPlayer.sln` (Exit 0 erwartet; Bestand: „auf dem neuesten Stand").
2. `dotnet list VideoPlayer.sln package --vulnerable --include-transitive` — Abgleich mit Artefakt `vulnerable-packages-scan` (Run 50792500030, null Befunde); eigener Lauf bestätigt.
3. **`dotnet list VideoPlayer.sln package --deprecated` und zusätzlich `dotnet list VideoPlayer.sln package --deprecated --include-transitive`** — beide vom SDK unterstützt (in der Planung verifiziert: Exit 0, null Befunde); ausdrücklicher Teil des Programms, nicht nur impliziter Bestand.
4. `dotnet list VideoPlayer.sln package --outdated` (nur direkte) — Ausgangskandidaten.
5. `dotnet list VideoPlayer.sln package --outdated --include-transitive` — dokumentierter Werkzeugbefund: bricht mit `error: Sequence contains no matching element` ab (NuGet/Home#15134); der Abbruch wird einmal nachgewiesen und als Befund festgehalten.
6. `dotnet list VideoPlayer.sln package --outdated --include-transitive --include-prerelease` — **Workaround-Lauf**, liefert die vollständige transitive Veraltungsliste; Ausgabe gesichert als Scan-Log.
7. `dotnet list VideoPlayer.sln package --include-transitive` — vollständige Bestandsauflistung als Eingabe für den Registration-Abgleich.

### Paketweiser Registration-Abgleich (vollständige transitive Veraltungsprüfung)

1. Hilfsskript (PowerShell oder Python, temporär im Arbeitsverzeichnis bzw. außerhalb des Repos, **wird nicht committed**) liest die eindeutigen Pakete (Name + aufgelöste Version) aus der Auflistung.
2. Für **jedes** Paket: nuget.org-Registration abfragen — neueste gelistete stabile Version, deren Veröffentlichungsdatum, unlisted-/deprecated-Status; Pakete aus dem lokalen Feed (`msTools.*` — an nuget.org nicht gefunden) werden als Scope-Ausschluss markiert, nicht als Fehler.
3. Ergebnisprotokoll (CSV/Log) je Paket: aufgelöste Version, neueste gelistete stabile Version, Veröffentlichungsdatum, Bewertungskategorie (aktuell / stabiler Nachfolger vorhanden / nur Pre-release neuer / unlisted- oder deprecated-Befund).
4. Konsistenzprobe gegen den Workaround-Scan: jede scriptseitig gemeldete Veraltung muss dort gelistet sein; Abweichungen werden untersucht (z. B. Auflösungseffekte), nicht still hingenommen.
5. Bewertungsregel für transitive Veraltungen: Transitive Pakete werden grundsätzlich durch ihre direkten Eltern bzw. Zuglinien gesteuert. Eine transitive Veraltung ist nur dann eigenständig verhaltensrelevant, wenn (a) sie security-relevant ist (Pin erwägen — in diesem Zyklus nicht erwartet, da der vulnerable-Scan null Befunde zeigt), (b) ein verfügbares **Eltern**-Update die neuere transitive Version mitzieht, oder (c) die aufgelöste transitive Version deprecated/unlisted ist. Ergebnis je Paket: „kein Update erforderlich — durch Zuglinie/direkte Referenz gesteuert" mit Versionsangabe, oder konkrete Empfehlung. Zum Planungszeitpunkt sichtbare stabile transitive Abweichungen, die zwingend in die Tabelle gehören (Auszug aus dem verifizierten Workaround-Lauf): `SQLite` 3.53.4 → 3.55.0, `Nito.Cancellation`/`Nito.Collections.Deque`/`Nito.Disposables`, `System.Composition*`-Familie 10.0.1 → 11.0.1, `Microsoft.Bcl.AsyncInterfaces` 6.0.0 → 11.0.1, `Microsoft.Win32.SystemEvents`/`System.Drawing.Common` 6.0.0 → 11.0.1, `Microsoft.Build*`/`Microsoft.CodeAnalysis*` (Buildzeit-Kette der EF-Tools), `AngleSharp*` (transitiv via bunit). Buildzeit-only-Pakete (PrivateAssets-Kette `Microsoft.EntityFrameworkCore.Tools`/`Design`) und Shared-Framework-Nebenversionen werden als solche gekennzeichnet — ihre Bewertung unterscheidet sich von Laufzeitpaketen.
6. Entfernungsbedingungen der vorhandenen Pins werden weiterhin geprüft und dokumentiert (`Microsoft.Bcl.Cryptography`: verlangt die IdentityModel-Kette weiterhin nur `>= 10.0.2`? — JwtBearer/IdentityModel 8.25.0; elf bunit-Konsistenz-Pins: verlangt bunit 2.15.2 weiterhin 11.0.0?). Entfernen der Pins ist nicht Scope dieses Zyklus.

### Kandidatenbewertung und -entscheidung

Verbindliche Entscheidungen je Kandidat (Recherche der Veröffentlichungsdaten über die nuget.org-Registration und der Release Notes ist Teil der Umsetzung; die Reifezeit wird **zum Umsetzungsdatum** bemessen — siehe Designentscheidung):

1. **`QRCoder` 1.9.0 → 1.10.0: ZURÜCKSTELLEN, sofern die Umsetzungsentscheidung vor dem 2026-12-26 fällt; andernfalls NEU BEWERTEN.** Veröffentlichung 2026-12-19 (zu verifizieren); Reifezeit am 2026-12-26 erfüllt. Fällt die Entscheidung nach Reife: niedrigriskanter Minor-Kandidat (MIT-Lizenz), Umsetzung nach den üblichen Kriterien (keine relevanten Breaking Changes in den Release Notes). Dokumentation in beiden Fällen: Entscheidung mit Veröffentlichungsdatum und dem tatsächlichen Bewertungsdatum.
2. **`Microsoft.Playwright` 1.65.2 → 1.66.1: ZURÜCKSTELLEN, primär wegen dokumentierter Breaking Changes der 1.66-Linie** (Testinfrastruktur `ChromiumTestLauncher`, E2E-Suite); das Reifezeitkriterium (1.66.1 vom 2026-12-18, reif ab 2026-12-25) ist nur ein Nebengrund und entfällt bei spater Umsetzung — die Breaking-Change-Analyse bleibt in jedem Fall verbindlich: Welche Änderungen betreffen Browser-Start, Context-/Page-APIs, Zeitouts? Nur bei nachweislich nicht zutreffenden Breaking Changes und erfüllter Reifezeit ist eine Umsetzung überhaupt zu erwägen; im Zweifel Zurückstellung mit nächstem Schritt (gesonderte Bewertung/eigenes Issue). Keine Security-Relevanz (kein Advisory-Befund).
3. **`Serilog.Sinks.File` 7.0.0 → 8.0.0: ENTSCHEIDUNG NACH RECHERCHE — Vorgabe: umsetzen nur bei unbedenklichem Major-Befund, sonst zurückstellen.** Verbindliche Prüfkriterien (alle müssen erfüllt sein für „umsetzen"): Veröffentlichungsdatum älter als sieben Tage zum Umsetzungsdatum; Release Notes ohne für diese Anwendung relevante Breaking Changes (Konfiguration des File-Sinks in `Program.cs`/appsettings prüfen: rolling interval, Pfad-Layout, Verhaltensänderungen); Lizenz unverändert unbedenklich (Apache-2.0); Kompatibilität mit `Serilog.AspNetCore` 11.0.1; Release-Build und volle Testsuite grün. Bei **jedem** Zweifel gilt „im Zweifel Zurückstellung". Major-Upgrades sind nach den Repository-Regeln nur mit geprüfter Lizenz, erfolgreichem Release-Build und CI-Prüfung zulässig. Hinweis: Der Workaround-Scan zeigt `8.0.1-dev-02525` als absolut neuesten Stand — Ziel der Bewertung bleibt die neueste **stabile** Linie 8.0.x.
4. **`msTools.Backup`/`msTools.Updater`: kein Update** — Scope-Ausschluss (interner Feed), in der Ergebnistabelle als ausgeschlossen geführt; höchstens Hinweis auf verfügbare neuere Stände, falls bekannt.
5. **`SharpCompress` 0.50.12: kein Update erforderlich** — 1.0.0 ist deprecated/unlisted; zudem zeigt der Scan mit `0.51.0-beta.454` nur einen Pre-release-Kandidaten. Unlisted-Status von 1.0.0 verifizieren, Befund dokumentieren.
6. **`SQLitePCLRaw.lib.e_sqlite3` 3.53.3: ZURÜCKSTELLEN**, falls weiterhin nur `3.53.4.1-pre1` als Pre-release existiert — verifizieren, ob inzwischen eine stabile 3.53.4+ erschienen ist; falls ja und Reifezeit erfüllt: als Patch-Kandidat neu bewerten (niedriges Risiko, NativeAssets beachten — Publish-Nachweis win-x64/linux-x64). Nebenbefund: Das transitiv gezogene `SQLite`-Paket (3.53.4 → 3.55.0) ist nachweislich aktueller als die `lib.e_sqlite3`-Linie — dokumentieren, keine eigenständige Aktion.
7. **Übrige direkte Pakete:** Der direkte Outdated-Scan zeigt keine weiteren Kandidaten; die Zuglinien (Microsoft-`11.0.x`, Serilog 11.0.1, Testzug 18.13.0/4.0.4/4.0.2, xunit, Moq, bunit, SSH.NET, SkiaSharp 4.159.0, IdentityModel 8.25.0 u. a.) werden durch den vollständigen Registration-Abgleich (siehe oben) verifiziert — nicht mehr nur stichprobenartig — und als „kein Update erforderlich" geführt.
8. **Transitive Pakete:** vollständige Bewertung gemäß Programmablauf „Paketweiser Registration-Abgleich" — jedes transitive Paket erhält genau eine dokumentierte Bewertungszeile (gruppierbar nach Familie/Kette, sofern die Begründung identisch ist).

Beteiligte Artefakte: alle sechs csproj-Dateien, nuget.org-Registration/Release-Notes (externe Quellen), Scan-Logs, Ergebnisprotokoll des Hilfsskripts.

### Umsetzung der Updates (nur Ausgang (a))

1. Je umzusetzendem Paket ein eigener Commit mit deutscher Nachricht, die Paket, alt/neu und Grund nennt; bei versionsgleichen Familien ein gemeinsamer Commit je Familie.
2. Nach jedem Update `dotnet restore VideoPlayer.sln`, dann `dotnet list VideoWebPlayer package` auf unerwartete transitive Auflösungsänderungen prüfen.
3. Keine EF-Migration nötig, solange kein EF-Core-Paket verändert wird (kein Kandidat betrifft EF Core); falls wider Erwarten doch, Snapshot-Konfliktregel beachten — hier nicht erwartet.

### Qualitätsnachweise

1. `dotnet restore VideoPlayer.sln` erfolgreich.
2. `dotnet build VideoPlayer.sln` in Debug **und** Release fehlerfrei.
3. Voller ungefilterter Lauf `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` grün; einmalige Playwright-Ausfälle einzeln mehrfach wiederholen und ehrlich ausweisen (Referenz-Flake: `TVSenderAdminE2ETests.Admin_CreateEditDeactivateDeleteRule` — preexisting, kein Paketbefund).
4. `dotnet test tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj` grün.
5. `dotnet list VideoPlayer.sln package --vulnerable --include-transitive` ohne Befund.
6. Bei umgesetzten Updates mit nativen Assets (gälte für SQLitePCLRaw/SkiaSharp): RID-Publish-Nachweis `win-x64`/`linux-x64`.
7. `dotnet format VideoPlayer.sln --verify-no-changes --severity error` (CI-Gate 1 vorwegnehmend).
8. PR-Checks mit `gh pr checks --watch --fail-fast` überwachen; bei `fail` sofort `gh run view --job <id> --log-failed`; bei minutenlang laufenden Checks Zwischenstand melden statt still zu warten.

### Ergebnisdokumentation und Abschluss (einheitlich beide Ausgänge)

Sammel-PR gegen `staging`, Titel nach Vorzyklus-Praxis („Wöchentliche NuGet-Paketprüfung 2026-W52"), Closing-Keyword `Closes #419` im PR (schließt im Staging-Workflow bei Promotion nach main). PR-Body mit:

1. Tabelle Paket/alt/neu/Grund/Risiko/Quelle inkl. Veröffentlichungsdatum/Teststatus für umgesetzte Updates (Ausgang a) bzw. Feststellung „keine Updates umgesetzt" (Ausgang b);
2. Tabelle zurückgestellter/risikoreicher Kandidaten mit Grund, Version, Security-Relevanz, nächstem Schritt;
3. Ergebnis der vollständigen transitiven Veraltungsprüfung: Anzahl geprüfter transitiver Pakete, Bewertungstabelle bzw. gruppierter Befund je Familie, Konsistenzprobe Scan ↔ Registration-Abgleich, SDK-Werkzeugbefund inkl. Workaround-Verweis;
4. Rahmendaten: Branch/Commit, Datum, SDK-Version, Anzahl geprüfter direkter und transitiver Pakete, Restrisiken, Teststatus inkl. ehrlichem Flake-Ausweis.

`changes.log` und `docs/RELEASE_NOTES.md` (beide Sprachabschnitte) werden **in beiden Ausgängen** gepflegt — einheitliche, staging-kompatible Dokumentationslinie: im Ausgang (a) wie gehabt mit den Versionsänderungen, im Ausgang (b) knapp als Wartungs-/Prüfeintrag ohne Funktionsänderung (Präzedenz: „maintenance only — no functional change"-Einträge der Vorzyklen und Verifikationseinträge zu Issue #398), inklusive der Zurückstellungen, die auch im Leerfall existieren. Zusätzlich ist im Ausgang (b) ein knapper Issue-Kommentar zulässig und sinnvoll, der auf den PR verweist — er ersetzt den PR aber nicht, und das Issue wird nicht direkt per `gh issue close` geschlossen. Die Tasks-Datei wird mit den finalen Nachweisen befüllt und ist Teil des PRs (Präzedenz PR #416).

## Neue Klassen

Keine — reine Wartungsaufgabe ohne Produktivcode-Änderung. Das Hilfsskript für den Registration-Abgleich ist ein temporäres Prüfwerkzeug und wird nicht committed.

## Änderungen an bestehenden Klassen

Keine Klassenänderungen. Einzig mögliche Dateiänderung: `PackageReference`-Versionen in `VideoWebPlayer/VideoWebPlayer.csproj` (Kandidaten `Serilog.Sinks.File`, ggf. `QRCoder` bei Reife) und — nur bei positiver Neubewertung — `VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj`. Bestehende Begründungskommentare und Pins bleiben unangetastet.

## Datenbankmigrationen

Keine.

## Validierungsregeln

Keine.

## Konfigurationsänderungen

Keine. `NuGet.config` und `global.json` bleiben unverändert (nur lesend relevant).

## Seiteneffekte und Risiken

- **`Serilog.Sinks.File` 8.0.0 (falls umgesetzt):** Major-Upgrade einer Logging-Senke — Risiko von Verhaltensänderungen beim Rolling/Dateinamen/Sperrverhalten; Mitigation über die verbindlichen Prüfkriterien (Release Notes, Lizenz, Release-Build, Volllauf) und die Im-Zweifel-Zurückstellung. Lizenzprüfung erfolgt zusätzlich in `/license-check` nach der Implementierung; keine kopyleft-pflichtige Lizenz absehbar (Serilog-Projekte stehen üblicherweise unter Apache-2.0).
- **SDK-Werkzeugfehler (`--outdated --include-transitive`):** Dokumentierter Befund (NuGet/Home#15134, bereits in den Release Notes vermerkt). Durch den verifizierten `--include-prerelease`-Workaround plus paketweisem Registration-Abgleich ist die transitive Veraltungsprüfung **vollständig** abgedeckt — kein inhaltliches Restrisiko aus dieser Ursache; verbleibendes Restrisiko: Der Workaround beruht auf einem nicht für diesen Zweck spezifizierten Verhalten des SDK und könnte in künftigen SDK-Versionen entfallen bzw. anders wirken — dokumentierter Beobachtungspunkt für Folgezyklen (SDK-Fix in 11.0.2xx erwartet). Kein SDK-Wechsel oder SDK-Upgrade in diesem Zyklus.
- **Hilfsskript-Abhängigkeit nuget.org:** Der Registration-Abgleich benötigt Netzwerkzugriff auf nuget.org; Rate-Limits/Ausfälle werden durch serielle, fehlertolerante Abfrage mit Wiederholung behandelt; das Ergebnisprotokoll macht Lücken sichtbar statt sie zu verdecken.
- **`staging`-Drift:** Ändert sich `staging` während der Bearbeitung grundlegend, wird gemergt und erledigter Teilscope verworfen (Präzedenzfall Issue #410). Aktuell: Branch = `origin/staging` exakt, kein Abstand.
- **Playwright-Flakes:** Der preexisting Flake ist kein Paketbefund; er darf weder als Update-Grund noch als Blocker missverstanden werden. Kein Test wird deaktiviert oder abgeschwächt.
- **Keine bekannten Seiteneffekte** auf Produktivcode, EF-Migrationen, Backup-Regelwerk oder CI-Skripte — solange nur die genannten Kandidaten (falls überhaupt) angehoben werden.

Eine Querschnittsliste existiert nicht (`inventory/querschnitt.md` entfällt laut Bestandsaufnahme — keine projektweite Konventionsänderung).

## Umsetzungsreihenfolge

1. **Scan-Sequenz und Verifikation des Ausgangsstands**
   - Voraussetzungen: Keine (Bestandsaufnahme liegt vor; Artefakt `vulnerable-packages-scan` ist verfügbar).
   - Beschreibung: Scan-Sequenz gemäß Programmablauf ausführen (restore, vulnerable, deprecated inkl. `--include-transitive`, outdated direkt, outdated-transitiv als Werkzeugbefund-Nachweis, Workaround-Lauf, vollständige Auflistung) und Logs sichern.
2. **Hilfsskript und paketweiser Registration-Abgleich**
   - Voraussetzungen: Schritt 1 (Auflistung liegt vor).
   - Beschreibung: Temporäres Hilfsskript erstellen (nicht committen), alle eindeutigen Pakete gegen die nuget.org-Registration abgleichen, Ergebnisprotokoll erzeugen, Konsistenzprobe gegen den Workaround-Scan, Bewertungstabelle für transitive Pakete nach den verbindlichen Regeln aufstellen; Entfernungsbedingungen der Pins prüfen.
3. **Recherche und Entscheidung der direkten Kandidaten**
   - Voraussetzungen: Schritt 1; parallel zu Schritt 2 möglich.
   - Beschreibung: nuget.org-Registration je Kandidat (Veröffentlichungsdatum — **Reifezeit zum tatsächlichen Entscheidungsdatum bemessen** —, neueste gelistete stabile Version, unlisted-Status): `QRCoder` 1.10.0, `Serilog.Sinks.File` 8.0.x, `Microsoft.Playwright` 1.66.1, `SQLitePCLRaw.lib.e_sqlite3`, `SharpCompress`; Release Notes/Breaking Changes zu `Serilog.Sinks.File` 8.x, zur Playwright-1.66-Linie und — falls reif — zu QRCoder 1.10.0 lesen; Lizenzen prüfen. Ergebnis: verbindliche Entscheidungstabelle je Paket gemäß den festgelegten Kriterien.
4. **Updates umsetzen (nur wenn Ausgang (a))**
   - Voraussetzungen: Schritte 1–3; Entscheidung „umsetzen" nach den verbindlichen Kriterien.
   - Beschreibung: Versionsänderung im jeweiligen csproj, eigener Commit je Paket/Familie, `dotnet restore`, Prüfung der transitiven Auflösung.
5. **Qualitätsnachweise erbringen**
   - Voraussetzungen: Schritt 4 bzw. bei Ausgang (b) direkt nach Schritt 3 — die Nachweise werden in jedem Fall auf dem geprüften Stand geführt, damit die Ergebnisdokumentation den Teststatus benennen kann.
   - Beschreibung: Debug- und Release-Build, voller ungefilterter Testlauf inkl. Flake-Wiederholungen, `MarkdownLinkCheck.Tests`, Vulnerability-Scan null Befund, `dotnet format --verify-no-changes`; ggf. RID-Publish bei nativen Assets.
6. **Ergebnisdokumentation, PR und Abschluss**
   - Voraussetzungen: Schritte 1–5.
   - Beschreibung: `changes.log`/`RELEASE_NOTES.md` pflegen (beide Ausgänge), Tasks-Datei mit finalen Nachweisen befüllen, PR gegen `staging` mit geforderter Tabelle und `Closes #419`, knapper Verweis-Kommentar im Issue optional; PR-Checks mit `--watch --fail-fast` beobachten. Hilfsskript entfernen/committen es nicht.

## Tests

### Neue Tests

Keine neuen Testmethoden erforderlich — Wartungsaufgabe ohne Verhaltensänderung. Der Nachweis erfolgt über die bestehende Testsuite.

### Betroffene bestehende Tests

Keine.

### E2E-Tests (primärer Funktionsnachweis)

Keine E2E-Tests erforderlich. Begründung: Die Anforderung berührt keinen über UI oder Nutzeraktion erreichbaren Ablauf — es gibt keinen Benutzerfluss und keine UI-Änderung. Die fachliche Wirkung (geprüfter Paketbestand, begründete Entscheidungen) ist eine Prozessleistung, deren Nachweis über grüne Builds, die vollständige bestehende Testsuite (die selbst die E2E-Abdeckung der Anwendung enthält und bei einem Paket-Regressionstest anschlagen würde) und die dokumentierte Ergebnistabelle erbracht wird. Die bestehende E2E-Suite fungiert dabei als Regressionsnetz für die umgesetzten Updates — sie wird ausgeführt, aber nicht erweitert.

## Akzeptanzszenarien

|| # | Szenario | Auslöser | Ausgangszustand | Schritte | Sichtbare Wirkung | Nachweis |
||---|----------|----------|------------------|----------|-------------------|----------|
|| 1 | Happy Path (Ausgang b — der nach Ausgangslage wahrscheinlichste): Vollständig geprüfter Zyklus ohne umsetzbares Update, dokumentationsführender PR | Wöchentlicher Lifecycle-Auftrag aus Issue #419 | Branch exakt auf `origin/staging`; Security-Scan-Artefakt vorhanden mit null Befunden; QRCoder/Playwright unreif bzw. breaking-change-behaftet, Serilog.Sinks.File 8.0.0 ungeprüfter Major | Scan-Sequenz → Registration-Abgleich aller transitiven Pakete → Recherche/Entscheidungen dokumentiert → Builds/Tests grün → `changes.log`/`RELEASE_NOTES.md`-Kurzeintrag → PR | PR gegen `staging` enthält Tasks-Datei mit Nachweisen und Dokumentationspflege; PR-Body trägt vollständige Ergebnistabelle (je Paket: Entscheidung, Grund, Veröffentlichungsdatum, nächster Schritt), transitive Gesamtbewertung (Anzahl geprüfter Pakete, Familienbefunde) und Rahmendaten (Branch, Datum, SDK 11.0.101, SDK-Werkzeugbefund inkl. Workaround, Restrisiken); `Closes #419`; kein direktes `gh issue close` | Reale Abnahme: PR-Inhalt gegen die Anforderungs-Tabelle prüfen; Scan-/Test-Logs und Registration-Protokoll als Belege |
|| 2 | Happy Path (Ausgang a): `Serilog.Sinks.File` 8.0.0 (und ggf. `QRCoder` 1.10.0 nach Reife) erweist sich als unbedenklich und wird umgesetzt | dto. | Wie Szenario 1; zusätzlich: Recherche erfüllt alle verbindlichen Kriterien je Kandidat | Kandidatenbewertung → Versionsänderung in eigenen Commits → restore/build Debug+Release → voller Testlauf grün → PR gegen `staging` | PR mit getrennten Update-Commits und PR-Body mit Tabelle Paket/alt/neu/Grund/Risiko/Quelle/Teststatus plus Zurückgestellt-Tabelle; CI-Gates grün | Reale Abnahme: PR-Body, Commit-Trennung, CI-Status, Volllauf-Protokoll |
|| 3 | Recherche zeigt Zweifel an `Serilog.Sinks.File` 8.0.0 (Breaking Changes/Lizenz/Reifezeit) | Zwischenergebnis der Kandidatenbewertung | Wie Szenario 1 | Im-Zweifel-Regel greift: Zurückstellung mit konkretem Grund und nächstem Schritt | Zurückstellung steht begründet in der Ergebnisdokumentation; kein halbes Update im Repo | Reale Abnahme: Begründung in der Zurückgestellt-Tabelle nachvollziehbar |
|| 4 | Umsetzung erfolgt nach dem 2026-12-25/26 — Reifezeit-Neubewertung | Verstrichene Zeit zwischen Planung und Umsetzung | Entscheidungsdatum liegt nach den Reifezeitpunkten von Playwright 1.66.1 (25.12.) und/oder QRCoder 1.10.0 (26.12.) | Veröffentlichungsdaten an der Registration verifizieren; Kandidaten nach den verbindlichen Kriterien neu bewerten (QRCoder: Minor-Kandidat; Playwright: Breaking-Change-Analyse verbindlich); Entscheidungstabelle mit Bewertungsdatum dokumentieren | Ergebnisdokumentation weist je Kandidat das tatsächliche Bewertungsdatum und die daraus folgende Entscheidung aus — keine starre Übernahme der Planungsdatum-Zurückstellung | Abnahme: Veröffentlichungsdatum, Bewertungsdatum und Entscheidung in der Tabelle konsistent |
|| 5 | Werkzeugbefund: `--outdated --include-transitive` bricht ab / Workaround-Verhalten ändert sich | Scan-Sequenz Schritt 5/6 | SDK 11.0.101, Werkzeugfehler bekannt | Abbruch einmal nachweisen; Workaround-Lauf ausführen. **Falls der Workaround selbst scheitert:** Der paketweise Registration-Abgleich (Säule 2) trägt die vollständige Prüfung allein — er ist vom SDK-Werkzeug unabhängig, weil die vollständige Auflistung ohne `--outdated` funktioniert; Befund und eingesetzter Weg werden dokumentiert | Ergebnisdokumentation benennt Werkzeugbefund, Workaround-Einsatz bzw. alleinigen Skriptweg und die Konsistenzprobe; die Prüfung bleibt in allen Varianten vollständig | Abnahme: Auflistung aller transitiven Pakete + Registration-Protokoll vollständig; kein selektiver Ausweis |
|| 6 | Wiederauftretender Flake im Abschluss-Testlauf | Voller ungefilterter Testlauf | Preexisting Flake `TVSenderAdminE2ETests.Admin_CreateEditDeactivateDeleteRule` dokumentiert | Fehlgeschlagener Test wird einzeln mehrfach wiederholt; Ergebnis ehrlich ausgewiesen; keine Teständerung | Ergebnisdokumentation nennt den Flake mit Anzahl der Wiederholungen und Ergebnissen; Suite sonst grün | Abnahme: Teststatus-Angabe im Abschlussartefakt stimmt mit Logs überein |
|| 7 | `staging` driftet während der Bearbeitung | Push nach `staging` durch parallel laufende Arbeit | Arbeitsbranch hinter `staging` | Neuen Stand in den Arbeitsbranch mergen; bereits erledigten, nun überholten Teilscope verwerfen statt doppelt umzusetzen; Scans/Bewertungen auf neuem Stand wiederholen | Ergebnis bezieht sich nachweislich auf den aktuellen `staging`-Stand (Commit im PR benannt) | Abnahme: benannter Prüfstand = damaliges `origin/staging` |

## Offene Punkte

Keine. Die offenen Fragen 1–4 der Anforderung sind entschieden bzw. durch die Bestandsaufnahme beantwortet: Security-Major-Upgrades und Pre-release-Ersatz werden zurückgestellt (konservative Vorgabe, in Scope-Ausschlüsse übernommen); das Security-Scan-Artefakt ist verfügbar (null Befunde); `staging` hat sich nicht grundlegend geändert. Die Ergebnisform ist durch die Designentscheidung verbindlich geklärt (PR in jedem Fall — von der Anforderung in beiden Lesarten gedeckt), die transitive Veraltungsprüfung ist vollständig machbar (in der Planung verifiziert). Die Entscheidungsrichtung für `Serilog.Sinks.File` ist keine offene Frage an den Anwender, sondern eine in diesem Plan verbindlich geregelte, rechercheabhängige Entscheidung der Umsetzung (Kriterien siehe Programmabläufe).
