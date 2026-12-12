# Projektplan-Gegenprüfung

## Ergebnis

**Status:** Projektplan vollständig

## Abgleich Anforderung ↔ Entwicklungsschritte

Prüfbasis: `requirement.md` sowie die Abschnitte „Umfang“ (Punkte 1-9) und „Verifikation und Abnahmekriterien“ des
Issue-Texts (`issue.md`), auf den sich die Anforderung stützt. Die Bestandsaufnahme wurde als Kontext genutzt. Folgende
Aussagen des Plans wurden im Repository nachgeprüft:

- Trigger und Abläufe der Workflows: `release.yml:3-6`, `staging-ci.yml:292-318`, `staging-to-main-promotion.yml`,
  `verify-pr-source.yml`, `docs/STAGING_WORKFLOW.md`.
- Übergabe an `/lifecycle` und an die Abnahme sowie das Aufräumen am Projektende: `~/.claude/commands/project.md`,
  Zeilen 375, 463, 564 und 584.
- Fundstellen von `net10`, `10.0.x` und `.NET 10` per `git grep`.

| Anforderungspunkt | Abgedeckt durch Schritt(e) | Status |
|--------------------|-----------------------------|--------|
| Umfang 1: Alle sechs Projekte der `VideoPlayer.sln` auf `net11.0` | 2 | Abgedeckt |
| Umfang 2: SDK `10.0.x` → 11er-Linie in `build-and-package/action.yml`, `security-scan.yml`, `staging-ci.yml`, `pr-staging-ci.yml`, `release.yml` (9 Stellen) | 1 | Abgedeckt |
| Umfang 2 / Konfiguration / Offene Frage 3: `global.json` einführen, eine SDK-Linie für lokale Builds und CI | 1 | Abgedeckt |
| Offene Frage 2: Verfügbarkeit des 11er-SDK in `actions/setup-dotnet@v6` belegen | 1 (Beschreibung und Abnahmekriterium) | Abgedeckt |
| Übrige Workflows (`review-nuget-weekly.yml` u. a.) und die `security-scan`-Action auf hart codierte `net10.0`/`10.0.x`-Angaben prüfen | 1 | Abgedeckt |
| Umfang 3: Hart codierte `net10.0`-Ausgabepfade, insbesondere Playwright-Installation | 2 (Beschreibung und Abnahmekriterium). `git grep` bestätigt: Außer `staging-ci.yml:193` und `pr-staging-ci.yml:216` gibt es keine weiteren Fundstellen. | Abgedeckt |
| Umfang 4: 13 Microsoft-`PackageReference`-Einträge einheitlich auf 11.0.x, keine unbegründeten Mischversionen | 2 | Abgedeckt |
| Offene Frage 1 / Implementierungsansatz 1: TFM-Matrix je Paket belegen | 2 (für die 13 Microsoft-Pakete und alle übrigen direkten Abhängigkeiten) | Abgedeckt |
| Umfang 5: `Serilog.AspNetCore` und `Serilog.Settings.Configuration` auf 11.0.0 prüfen, anheben oder als Folgepunkt mit Begründung | 3 (Folgepunkt in den Release Notes: 3 und 6) | Abgedeckt |
| Umfang 6: Kompilier- und Analysatorbefunde, veraltete APIs, Behavior Breaking Changes aus ASP.NET Core, EF Core, Microsoft.Extensions und Blazor | 1 (SDK-Befunde), 2 (Build-Fehler und Warnungen, die das CI-Gate brechen), 4 (EF Core), 5 (ASP.NET Core, Identity, JWT, Microsoft.Extensions, Blazor, verbleibende Veraltet-Hinweise) | Abgedeckt |
| Umfang 7 / Offene Frage 6: `msTools.Backup`/`msTools.Updater` in der neuesten Version aus den privaten Repositories, `bunit`, `Microsoft.Playwright`, xunit, `SQLitePCLRaw.*`, SkiaSharp sowie alle übrigen direkten Abhängigkeiten | 2 (Paketliste deckt sich vollständig mit `inventory/packages.md`, msTools-Regel widerspruchsfrei zur Vorgehensentscheidung) | Abgedeckt |
| Umfang 7 / Offene Frage 7: Serilog-Sinks (Console, File) und Konfigurations-Breaking-Changes | 3 | Abgedeckt |
| Umfang 8 / Offene Frage 8: Modellvergleich, Migration nur bei Schemaänderung, sonst Begründung, Snapshot-Regel | 2 (Modellvergleich einschließlich Identity-Schema), 4 und 5 (nur bei modelländernder, verhaltenserhaltender Anpassung) | Abgedeckt |
| Umfang 8: Bei neuer Migration `OptionalRestoreTables`/`OptionalRestoreColumns` und Alt-Backup-Regressionstest gegen echtes SQLite | 2, 4, 5 | Abgedeckt |
| `ApplicationDbContext`, `Data/Configurations/*.cs`, `AppDbFunctions.cs` (Abfrageübersetzung, Standardwerte, Löschverhalten, Indizes, Datenbankfunktionen) | 4 | Abgedeckt |
| Umfang 9: Dokumentation (Pre-Push-Hook, Action-Beschreibung, README mit Badge und SDK-Voraussetzung, `GUIDE_Installation.md`, Installations- und Betriebsdoku, Release Notes). Laut Bestandsaufnahme enthalten `docs/help/`, `STAGING_WORKFLOW.md` und `INSTALL_Server.md` keine Versionsangaben. | 1, 2, 3, 6 | Abgedeckt |
| Abnahme: `dotnet build VideoPlayer.sln` in Debug und Release fehlerfrei | 1-6 | Abgedeckt |
| Abnahme: Volle Testsuite grün, flackernde Playwright-Tests wiederholen und berichten, nichts deaktivieren oder abschwächen | 1-6 (die drei bekannt instabilen Tests stehen in jedem Schritt namentlich) | Abgedeckt |
| Abnahme: Constraint- und Löschverhaltenstests weiterhin gegen echtes SQLite | 4 (mit Gegenprobe) | Abgedeckt |
| Abnahme: CI-Jobs für PRs nach `staging` mit dem .NET-11-SDK fehlerfrei | 1-6: lokaler CI-äquivalenter Lauf mit Befehlen und Exit-Codes. Den Remote-Lauf legt Schritt 6 als Punkt 3 im Release-Notes-Abschnitt „Nach der Migration zu beobachten“ fest. Zuständig ist der Anwender (vom Anwender bestätigte Entscheidung). | Abgedeckt |
| Abnahme: CI-Jobs nach dem Merge (`staging-ci.yml` inkl. RC-Pre-Release) mit dem .NET-11-SDK fehlerfrei | 1, 2, 6: lokal, einschließlich der Paketierung über dieselben Befehle wie die Build-Aktion. Den Remote-Lauf legt Schritt 6 als Punkt 3 in den Release Notes fest. | Abgedeckt |
| Auslösende Ereignisse: Release-Workflow (`release.yml`) mit dem .NET-11-SDK | 1 (SDK-Umstellung), 6 (lokale Paketierung und Reparaturpfad für ein .NET-10-Tag). Der produktive Lauf erfolgt mit der bestehenden Promotion nach `main`. Für Fehler dabei ist ein Folge-Commit festgelegt. | Abgedeckt (Lücke 1 der Vorrunde behoben) |
| Abnahme: Self-contained Publish `win-x64`/`linux-x64`, ZIPs, `release-metadata.json`, `update.json` funktionsfähig | 2 (Publish-Befehle), 6 (Inhalt, native Bibliotheken, Metadaten, Windows-Start) | Abgedeckt |
| Offene Frage 9 / Erwartete Wirkung: `linux-x64` mit nativen Assets lauffähig, Auto-Update über `update.json` funktioniert | 6. Lokal: Paketinhalt, Windows-Start, Update-Pfad mit Sicherung und Wiederherstellung. Nach dem Merge: Linux-Start und echtes Auto-Update. Ablageort sind die Release Notes, befüllt von Schritt 6 (Abnahmekriterium). Zuständig ist der Anwender. | Abgedeckt (Lücke 2 der Vorrunde behoben) |
| Abnahme: Alt-Backup einer Installation vor der Migration wird wiederhergestellt, Migrationen nachvollziehbar geprüft | 2 (Modellvergleich), 4 (Alt-Backup-Test, Start bestehender Datenbank), 5 (ggf. Migration), 6 (Update-Pfad mit Sicherung und Wiederherstellung) | Abgedeckt |
| Abnahme: Serilog erzeugt Console- und File-Logging mit den dokumentierten Mindestleveln, Konfigurationsänderungen dokumentiert | 3 (plattformunabhängige Tests, Linux-Ausführung über Release-Notes-Punkt 3) | Abgedeckt |
| Konfiguration: Serilog weiterhin über `appsettings*.json` (`Using`, `MinimumLevel`, `WriteTo`, `Enrich`) | 3 | Abgedeckt |
| Abnahme: Serverseitige Berechtigungen und sicherheitsrelevantes Verhalten unverändert (Auth-/Identity-Konfiguration, Controller, Blazor, Client-HTTP) | 5 (Tests gegen nicht angemeldete und nicht berechtigte Zugriffe) | Abgedeckt |
| Abnahme: Sicherheitsrelevante Dependency- und Lizenzprüfungen fehlerfrei | 2 (Audit-Neubewertung, Lizenz neuer Hauptversionen), 3 (Lizenz Serilog 11), 6 (Endprüfung: Audit, Secret-Scan, Lizenz, wöchentliche Paketprüfung) | Abgedeckt |
| Tests `MarkdownLinkCheck.Tests` und Lauf von SecretScan | 2, 6 | Abgedeckt |
| Abnahme: Änderungen außerhalb des Auftrags in eigenen Commits | Vorgehensentscheidung „Altbestand außerhalb des Auftrags“, `AGENTS.md` Abschnitt 7 | Abgedeckt |
| Implementierungsansatz 8: Abnahme durch einen anderen Agenten | Prozess (`/project` 7.3a, `AGENTS.md` Abschnitt 4) | Abgedeckt |
| Offene Frage 4: Zeitpunkt (Wechsel von LTS auf STS jetzt) | Vorgehensentscheidung „Zeitpunkt und Versionslinie“ (Anmerkung des Anwenders im Issue) | Abgedeckt |
| Offene Frage 5: Konkrete Breaking Changes für diese Codebasis | 2, 4, 5 (je Breaking Change bzw. je Thema dokumentiert) | Abgedeckt |
| Nicht-Anforderung: Keine neuen Funktionen oder fachlichen Verhaltensänderungen | Übersicht, 2, 4, 5 | Abgedeckt |
| Nicht-Anforderung: Keine Änderung an Berechtigungen oder sicherheitsrelevantem Verhalten | 5 | Abgedeckt |
| Nicht-Anforderung: Kein isolierter Paket-Bump unter `net10.0` | Vorgehensentscheidung „Keine Mischstände“, 1 (Pakete unverändert), 2 (TFM und Pakete gemeinsam) | Abgedeckt |
| Nicht-Anforderung: Keine Abschwächung oder Deaktivierung flackernder Tests | 1-6 | Abgedeckt |
| Nicht-Anforderung: Keine `net11.0`-Vorabversionen für Produktiv-Artefakte ohne Freigabe | 1, 2 („neueste stabile 11.0.x-Version“). Die msTools-RC-Ausnahme ist vom Anwender freigegeben und dokumentiert. | Abgedeckt |
| Konfiguration: Keine neue fachliche Konfiguration | (kein Schritt führt eine ein) | Abgedeckt |

## Abhängigkeitsprüfung

| Prüfpunkt | Befund |
|-----------|--------|
| Zyklen in Abhängigkeiten | Keine gefunden. Die Kette lautet 1 → 2 → {3, 4, 5} → 6. Alle Verweise zeigen auf frühere, vorhandene Schritte. Die Übersichtstabelle stimmt mit den Angaben in den Schritten überein. |
| Reihenfolge konsistent zu inhaltlichen Abhängigkeiten | Ja. Die folgenden inhaltlichen Abhängigkeiten liegen jeweils in der richtigen Reihenfolge: (1) Schritt 1 stellt die .NET-10-Laufzeit übergangsweise bereit, Schritt 2 entfernt sie wieder. (2) Den Modellvergleich und eine etwaige Migration bringt Schritt 2 mit, also der Schritt, der EF Core 11 einführt. Schritt 4 setzt das ausdrücklich voraus. (3) Schritt 5 bewertet die in Schritt 2 ersetzten APIs. (4) Die Lizenzprüfung liegt jeweils im Schritt, der die neue Hauptversion einführt (2 und 3). (5) Gate-brechende Warnungen behebt der auslösende Schritt. (6) Schritt 6 prüft den Endstand nach 3, 4 und 5 und schreibt den abschließenden Release-Notes-Abschnitt. |
| Vereinbarkeit mit `AGENTS.md` Abschnitt 3 (Migrationen nacheinander mergen) | Ja, auch mit der neuen Migrationsmöglichkeit in Schritt 5. Schritt 2 ist Abhängigkeit von 3, 4 und 5 und damit gemergt, bevor diese beginnen. Von den parallel möglichen Schritten können nur 4 und 5 eine Migration erzeugen. Für diesen Fall legen der Plan, die Schritte 4 und 5 und der Absatz „Reihenfolge und Migrationsregel“ fest: nacheinander mergen, der später gemergte Schritt erzeugt seine Migration nach dem Rebase neu. Schritt 3 erzeugt keine Migration. `/project` arbeitet die Schritte ohnehin nacheinander ab (Lifecycle, Abnahme, Merge, dann der nächste Schritt). Ein Snapshot-Konflikt kann daher nur bei echter Parallelarbeit mehrerer Agenten entstehen, und genau dafür gilt die Regel. |

## Fehlende oder unvollständige Punkte

Keine.

## Hinweise

- **Lücken der Vorrunde (`project-plan-check.2.md`):**
  - **Lücke 1 (Release-Workflow-Trigger):** behoben und widerspruchsfrei. Vorgehensentscheidung „Release-Workflow“ und
    Schritt 6 stimmen überein:
    - `release.yml` läuft erst bei Push auf `main` oder bei einem Versions-Tag.
    - Vorher abgesichert ist der Workflow lokal (Schritt 6, einschließlich Reparaturpfad) und über die Staging-CI.
    - Für Fehler im produktiven Lauf ist ein Folge-Commit festgelegt.
    - Die Behauptung „Fehler vor der Promotion beheben“ ist entfallen.

    Das Repository bestätigt die Absicherung über die Staging-CI. Der Job `prerelease` nutzt dieselbe Build-Aktion
    (`staging-ci.yml:302-303`). Der aggregierte Check `release gate`, der `prerelease` einschließt, ist auf dem
    Promotion-PR nach `main` Pflicht (`docs/STAGING_WORKFLOW.md:60, 140`). Ein Paketierungsfehler blockiert die
    Promotion also schon vor dem ersten `release.yml`-Lauf.
  - **Lücke 2 (Nachweise nach dem Merge):** behoben.
    - Ablageort: Die Release Notes erhalten den Abschnitt „Nach der Migration zu beobachten“. Er übersteht das Aufräumen
      des Projektordners, das `project.md:564` vorsieht.
    - Befüllt wird er von Schritt 6, als Beschreibung und als Abnahmekriterium mit genau drei Punkten.
    - Zuständig ist, wer den PR nach `staging` öffnet bzw. die Promotion durchführt, nach bestehendem Ablauf also der
      Anwender. Das ist schlüssig, weil der PR laut `project.md:584` nicht Teil von `/project` ist.

    Durch das Entfernen der Remote-CI-Kriterien aus den Schritten 1 und 2 entsteht keine neue Lücke. Jeder Schritt hat
    den lokalen CI-äquivalenten Lauf als eigenes Abnahmekriterium. Der Remote-Lauf steckt vollständig in Punkt 3 des
    Release-Notes-Abschnitts. Jeder Schritt ist damit innerhalb seiner Bearbeitung abnehmbar.
  - Die Hinweise der Vorrunde sind ebenfalls umgesetzt: Rolle der 10er-Laufzeit in Schritt 1, Migrationsregel in
    Schritt 5, Linux-Hinweis in den Schritten 3-5, msTools-Formulierung, erläuternder Absatz aus „Offene Punkte“
    verschoben.
- **Zusatzänderungen der Überarbeitung:**
  - Plattformunabhängige Logging-Tests (Schritt 3): Beschreibung und Abnahmekriterium stimmen überein. Der
    Linux-Nachweis läuft über Release-Notes-Punkt 3, das ist konsistent.
  - msTools-Regel: Vorgehensentscheidung und Schritt 2 (Beschreibung und Abnahmekriterium) sind deckungsgleich.
- **Bereinigung empfohlen, Zeile „Zeitpunkt und Versionslinie“:**
  - Der Satz „SDK, Microsoft-Pakete und alle übrigen öffentlichen Abhängigkeiten werden in der jeweils neuesten
    stabilen … Paketversion verwendet“ ist weiter gefasst als Schritt 2. Dort werden die übrigen Abhängigkeiten nur
    „bei Bedarf“ angehoben, mit Entscheidung „angehoben oder nicht“. Auch die Serilog-Regel (Anhebung nur bei
    nachgewiesener Kompatibilität) ist enger.
  - Wörtlich genommen würde die Zeile Folgethemen in dieses Projekt ziehen, die laut `docs/RELEASE_NOTES.md` bewusst
    ausgegliedert sind: `xunit.v3` 4.x (Issue #399) und der Ersatz für `Makaretu.Dns.Multicast.New` (Issue #400).
    Das widerspräche der Anforderung („Kompatibilitätsprüfung, ggf. Aktualisierung“, keine Änderungen über die
    Migration hinaus). Die Anmerkung des Anwenders („neueste Version des 11er-Pfads“) deckt das ebenfalls nicht.
  - Das ist keine Lücke: `/lifecycle` und die Abnahme erhalten ausschließlich die Schrittbeschreibung
    (`project.md:375, 463`), und Schritt 2 entspricht der Anforderung.
  - Die Zeile sollte trotzdem vor dem Planungscommit angeglichen werden, z. B. so: „Werden übrige öffentliche
    Abhängigkeiten angehoben, dann auf die neueste stabile Version, keine Vorabversion.“
- **Release-Workflow, Formulierungen:**
  - „Folge-Commit auf `staging` bzw. `main`“: PRs gegen `main` sind nur aus `staging` erlaubt
    (`verify-pr-source.yml`). Ein Fix läuft also immer über `staging` und die Promotion.
  - „Automatisierte Promotion“: Automatisch angelegt wird nur der Entwurfs-PR. Den Merge führt ein Maintainer von Hand
    durch.

  Beides ist unschädlich. Optional ließe sich der erste produktive `release.yml`-Lauf als Beobachtungspunkt ergänzen,
  ebenso der erste geplante Lauf von `security-scan.yml`, der erst auf `main` stattfindet. Zwingend ist das nicht, weil
  der Plan den Release-Workflow ausdrücklich dem bestehenden Promotion-Ablauf zuordnet.
- **Reparaturpfad und `global.json` (technischer Hinweis für die Schritte 1 und 6):**
  - Der Reparaturpfad checkt das Tag aus und stellt danach nur `.github/actions` aus dem auslösenden Commit wieder her
    (`release.yml:66, 87`). Die SDK-Einrichtung der Build-Aktion läuft also im Arbeitsbaum des alten Tags, in dem es
    keine `global.json` gibt.
  - Bezieht die Aktion ihre SDK-Version über die `global.json` (`global-json-file`), schlägt der Reparaturpfad für
    .NET-10-Tags fehl.
  - Das lokale Nachstellen des Paketbaus in Schritt 6 erfasst die Setup-Aktion nicht. Die Umsetzung von Schritt 1 und
    die Prüfung in Schritt 6 sollten das berücksichtigen.
- **Betriebssystem-Voraussetzungen von .NET 11:** Das Auto-Update bringt bestehende Installationen ohne manuellen
  Eingriff auf .NET 11. Unterstützt .NET 11 ältere Betriebssystemstände nicht mehr, betrifft das self-contained Pakete
  direkt, z. B. bei der Mindestversion von glibc oder Windows. Schritt 6 deckt das allgemein ab („Voraussetzungen
  geändert“). Eine ausdrückliche Prüfung der unterstützten Betriebssystemversionen wäre sinnvoll, bei Bedarf mit einem
  Eintrag unter „Important Notes Before Update“.
- **Identity-Schema zwischen den Schritten 2 und 5:**
  - Zeigt der Modellvergleich in Schritt 2 eine Identity-Schemaänderung, sollte schon dort entschieden werden: das
    bisherige Schema festlegen oder migrieren. Sonst kann Schritt 5 eine Migration erzeugen, die die Migration aus
    Schritt 2 wieder zurücknimmt.
  - Die Übersicht verlangt ein unverändertes Datenmodell, sofern nichts anderes erzwungen wird. Das spricht dafür,
    schon in Schritt 2 die bisherige Schemaversion zu bevorzugen.
  - Bei „Betroffene Bereiche“ von Schritt 5 fehlen „Datenbankschema“ und „Datensicherung“, obwohl Schritt 5 eine
    Migration erzeugen darf. Das ist nur kosmetisch.
- **Dauerhaftigkeit der Dokumentation:** Ein Teil der Ergebnisse ist nur in Artefakten dokumentiert, die gelöscht
  werden:
  - TFM-Matrix
  - Lizenzprüfungen
  - Begründung für eine fehlende Migration
  - Breaking-Change-Auswertung

  `/lifecycle` löscht sein Feature-Verzeichnis, `/project` den Projektordner. Danach stehen diese Ergebnisse nur noch
  in der Git-Historie. Für abgeschlossene Prüfungen reicht das nach bisheriger Praxis aus. Offene Folgepunkte wie
  Serilog landen ohnehin in den Release Notes. Wer die zentralen Entscheidungen auch ohne Historie nachvollziehbar
  halten will, nimmt sie kurz in den Release-Notes-Eintrag zur Migration auf, z. B. „keine Migration nötig, weil …“.
- **Offene Punkte:** „Keine.“ ist korrekt, eine echte Stakeholder-Frage bleibt nicht offen.
  - Die Anmerkung des Anwenders beantwortet die Fragen 3, 4 und 6 sowie die msTools-Quelle.
  - Den Nachweisweg für Linux, Auto-Update und Remote-CI hat der Anwender bestätigt.
  - Die übrigen Fragen sind Prüfpunkten der Schritte zugeordnet und haben Rückfallregeln (Serilog-Folgepunkt,
    Begründung bei fehlender Migration).
- **Schnitt der Schritte:** Sechs Schritte sind weiterhin angemessen, jeder hat eigenständige, widerspruchsfreie
  Abnahmekriterien. Schritt 2 ist groß, das begründet das Verbot von Mischständen.
