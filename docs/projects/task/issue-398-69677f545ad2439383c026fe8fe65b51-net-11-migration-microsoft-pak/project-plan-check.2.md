# Projektplan-Gegenprüfung

## Ergebnis

**Status:** Projektplan lückenhaft

## Abgleich Anforderung ↔ Entwicklungsschritte

Prüfbasis: `requirement.md` sowie die Abschnitte „Umfang“ (Punkte 1-9) und „Verifikation und Abnahmekriterien“ des
Issue-Texts (`issue.md`), auf den sich die Anforderung stützt. Die Trigger der Workflows wurden im Repository
nachgeprüft (`.github/workflows/*.yml`).

| Anforderungspunkt | Abgedeckt durch Schritt(e) | Status |
|--------------------|-----------------------------|--------|
| Umfang 1: Alle sechs Projekte der `VideoPlayer.sln` auf `net11.0` | 2 | Abgedeckt |
| Umfang 2: SDK `10.0.x` → 11er-Linie in `build-and-package/action.yml`, `security-scan.yml`, `staging-ci.yml`, `pr-staging-ci.yml`, `release.yml` (9 Stellen) | 1 | Abgedeckt |
| Umfang 2 / Konfiguration: `global.json` einführen, eine SDK-Linie für lokale Builds und CI | 1 | Abgedeckt |
| Offene Frage 2: Verfügbarkeit des 11er-SDK in `actions/setup-dotnet@v6` belegen | 1 (Beschreibung und Abnahmekriterium) | Abgedeckt |
| Übrige Workflows (`review-nuget-weekly.yml` u. a.) und `security-scan`-Action auf hart codierte `net10.0`/`10.0.x`-Angaben prüfen | 1, 6 | Abgedeckt |
| Umfang 3: Hart codierte `net10.0`-Ausgabepfade, insbesondere Playwright-Installation (`staging-ci.yml:193`, `pr-staging-ci.yml:216`) | 2 | Abgedeckt |
| Umfang 4: 13 Microsoft-`PackageReference`-Einträge einheitlich auf 11.0.x, keine unbegründeten Mischversionen | 2 | Abgedeckt |
| Offene Frage 1 / Implementierungsansatz 1: TFM-Matrix je Microsoft-Paket paketweise belegen | 2 (Beschreibung und Abnahmekriterium) | Abgedeckt (Lücke 4 der Vorrunde behoben) |
| Umfang 5: `Serilog.AspNetCore`/`Serilog.Settings.Configuration` auf 11.0.0 prüfen, anheben oder Folgepunkt mit Begründung | 3 (Folgepunkt zusätzlich in den Release Notes: 6) | Abgedeckt |
| Umfang 6: Kompilier- und Analysatorbefunde, veraltete APIs, behavior breaking changes (ASP.NET Core, EF Core, Microsoft.Extensions, Blazor) | 1 (SDK-Befunde), 2 (Build-Fehler und alle Warnungen, die das CI-Gate brechen), 4 (EF Core), 5 (ASP.NET Core, Identity, JWT, Microsoft.Extensions, Blazor, verbleibende Veraltet-Hinweise) | Abgedeckt (Lücke 2 der Vorrunde behoben) |
| Umfang 7: `msTools.Backup`/`msTools.Updater` (neueste Version aus den privaten Repositories), `bunit`, `Microsoft.Playwright`, xunit, `SQLitePCLRaw.*`, SkiaSharp sowie alle übrigen direkten Abhängigkeiten | 2 (vollständige Paketliste, deckt sich mit `inventory/packages.md`) | Abgedeckt |
| Umfang 7: Serilog-Sinks (Console, File) | 3 | Abgedeckt |
| Umfang 8 / Offene Frage 8: Modellvergleich, Migration nur bei Schemaänderung, sonst Begründung, Snapshot-Regel | 2 (Modellvergleich einschließlich Identity-Schema, ggf. Migration), 4 (nur bei modelländernder Verhaltensanpassung) | Abgedeckt (Lücke 1 der Vorrunde behoben) |
| Umfang 8: Bei neuer Migration `OptionalRestoreTables`/`OptionalRestoreColumns` und Alt-Backup-Regressionstest | 2, 4 | Abgedeckt |
| `ApplicationDbContext`, `Data/Configurations/*.cs`, `AppDbFunctions.cs` (Abfrageübersetzung, Standardwerte, Löschverhalten, Indizes, Datenbankfunktionen) | 4 | Abgedeckt |
| Umfang 9: Dokumentation (Pre-Push-Hook, Action-Beschreibung, README-Badge und SDK-Voraussetzung, `GUIDE_Installation.md`, `docs/help/`, Installations- und Betriebsdoku, Release Notes) | 1, 2, 3, 6 (Release Notes je Schritt laut Vorgehensentscheidung) | Abgedeckt |
| Abnahme: `dotnet build VideoPlayer.sln` in Debug und Release fehlerfrei | 1-6 | Abgedeckt |
| Abnahme: Volle Testsuite grün, flackernde Playwright-Tests wiederholen und berichten, nichts deaktivieren oder abschwächen | 1-6, Vorgehensentscheidung „Bekannte instabile Tests“ | Abgedeckt |
| Abnahme: Constraint- und Löschverhaltenstests weiterhin gegen echtes SQLite | 4 (Beschreibung und Abnahmekriterium mit Gegenprobe) | Abgedeckt |
| Abnahme: CI-Jobs für PRs nach `staging` mit dem .NET-11-SDK fehlerfrei | 1-6 (lokaler CI-äquivalenter Lauf), Remote-Lauf über den PR des Projekt-Branches nach `staging` | Abgedeckt (der genannte PR löst `pr-staging-ci.yml` tatsächlich aus) |
| Abnahme: CI-Jobs nach dem Merge (`staging-ci.yml`) mit dem .NET-11-SDK fehlerfrei | 1, 2, 6 (lokal), Remote-Lauf nach dem Merge nach `staging` | Abgedeckt (Push auf `staging` löst `staging-ci.yml` aus) |
| Auslösende Ereignisse / Abnahme: Release-Workflow (`release.yml`) läuft mit dem .NET-11-SDK fehlerfrei | 1 (SDK-Umstellung), 6 (lokaler Paketbau, Reparaturpfad, Remote-Lauf als „Nachweis nach dem Merge“) | Lücke: Der genannte Nachweisweg kann den Release-Workflow nicht auslösen (siehe Punkt 1 unten) |
| Abnahme: Self-contained Publish `win-x64`/`linux-x64`, ZIPs, `release-metadata.json`, `update.json` funktionsfähig | 2 (Publish-Befehle), 6 (Inhalt, native Bibliotheken, Metadaten, Windows-Start) | Abgedeckt |
| Offene Frage 9 / Erwartete Wirkung: `linux-x64` mit nativen Assets lauffähig, Auto-Update über `update.json` funktioniert | 6 (Windows lokal, Linux-Start und echtes Auto-Update als „Nachweis nach dem Merge“) | Lücke: Für die Nachweise nach dem Merge fehlen der Durchführende und ein dauerhafter Ablageort (siehe Punkt 2 unten) |
| Abnahme: Alt-Backup einer Installation vor der Migration wird wiederhergestellt, Migrationen nachvollziehbar geprüft | 2 (Modellvergleich), 4 (Alt-Backup-Test, Start bestehender Datenbank), 6 (Update-Pfad mit Sicherung und Wiederherstellung) | Abgedeckt |
| Abnahme: Serilog erzeugt Console- und File-Logging mit den dokumentierten Mindestleveln, Konfigurationsänderungen dokumentiert | 3 | Abgedeckt |
| Konfiguration: Serilog weiterhin über `appsettings*.json` (`Using`, `MinimumLevel`, `WriteTo`, `Enrich`) | 3 | Abgedeckt |
| Abnahme: Serverseitige Berechtigungen und sicherheitsrelevantes Verhalten unverändert (Auth-/Identity-Konfiguration, Controller, Blazor, Client-HTTP) | 5 | Abgedeckt |
| Abnahme: Sicherheitsrelevante Dependency- und Lizenzprüfungen fehlerfrei | 2 (Audit-Neubewertung, Lizenz neuer Hauptversionen), 3 (Lizenz Serilog 11), 6 (Endprüfung: Audit, Secret-Scan, Lizenz, wöchentliche Paketprüfung) | Abgedeckt (Lücke 5 der Vorrunde behoben) |
| Tests `MarkdownLinkCheck.Tests` und Lauf von SecretScan | 2, 6 | Abgedeckt |
| Abnahme: Änderungen außerhalb des Auftrags in eigenen Commits | Vorgehensentscheidung „Altbestand außerhalb des Auftrags“ | Abgedeckt |
| Implementierungsansatz 8: Abnahme durch einen anderen Agenten | Prozess (`/project`, `AGENTS.md` Abschnitt 4) | Abgedeckt |
| Offene Fragen 3, 4, 6: `global.json`, Zeitpunkt (LTS → STS), msTools aus den privaten Repositories | Vorgehensentscheidungen (Anmerkung des Anwenders im Issue) | Abgedeckt |
| Offene Frage 5: Konkrete Breaking Changes für diese Codebasis | 2, 4, 5 (je Breaking Change dokumentiert) | Abgedeckt |
| Nicht-Anforderung: Keine neuen Funktionen oder fachlichen Verhaltensänderungen | Übersicht, 2, 4, 5 | Abgedeckt |
| Nicht-Anforderung: Keine Änderung an Berechtigungen oder sicherheitsrelevantem Verhalten | 5 | Abgedeckt |
| Nicht-Anforderung: Kein isolierter Paket-Bump unter `net10.0` | Vorgehensentscheidung „Keine Mischstände“, 1 (Pakete bleiben unverändert) | Abgedeckt |
| Nicht-Anforderung: Keine Abschwächung oder Deaktivierung flackernder Tests | Vorgehensentscheidung „Bekannte instabile Tests“, 1-6 | Abgedeckt |
| Nicht-Anforderung: Keine `net11.0`-Vorabversionen für Produktiv-Artefakte ohne Freigabe | Vorgehensentscheidung „Zeitpunkt und Versionslinie“, 1, 2 („neueste stabile 11.0.x-Version“) | Abgedeckt |
| Konfiguration: Keine neue fachliche Konfiguration | (kein Schritt führt eine ein) | Abgedeckt |

## Abhängigkeitsprüfung

| Prüfpunkt | Befund |
|-----------|--------|
| Zyklen in Abhängigkeiten | Keine gefunden. Kette 1 → 2 → {3, 4, 5} → 6. Alle Verweise zeigen auf frühere, vorhandene Schritte. |
| Reihenfolge konsistent zu inhaltlichen Abhängigkeiten | Ja. Der Modellvergleich liegt jetzt in Schritt 2, wo EF Core 11 eingeführt wird. Die Lizenzprüfung liegt in den Schritten, die neue Hauptversionen einführen (2, 3). Gate-brechende Warnungen werden im auslösenden Schritt behoben. Schritt 4 setzt den Modellvergleich aus Schritt 2 ausdrücklich voraus. Schritt 6 prüft den Endstand nach 3, 4 und 5. |
| Vereinbarkeit mit `AGENTS.md` Abschnitt 3 (Migrationen nacheinander mergen) | Ja. Schritt 2 ist Abhängigkeit von 3, 4 und 5 und damit vor deren Beginn gemergt. Von den parallel möglichen Schritten 3, 4 und 5 darf laut Plan nur Schritt 4 eine Migration erzeugen. Die Regel „wer später mergt, erzeugt die Migration nach dem Rebase neu“ ist in Schritt 2, Schritt 4 und den Vorgehensentscheidungen wiedergegeben. Randfall siehe Hinweise (Schritt 5). |

## Fehlende oder unvollständige Punkte

- [ ] **1. Der Nachweisweg für den Release-Workflow widerspricht dessen Auslösern.**
  Die Vorgehensentscheidung „Nachweis nach dem Merge“ und Schritt 6 führen den Lauf des Release-Workflows als
  Nachweis nach dem Merge. Erbracht werden soll er „mit dem regulären PR des Projekt-Branches nach `staging` und
  dem daraus entstehenden RC-Pre-Release“, und „Fehler werden vor der Promotion nach `main` behoben“.
  `release.yml` läuft aber nur bei Push auf `main` oder auf `v*.*.*`-Tags (`release.yml:3-6`). Weder der PR nach
  `staging` noch die Staging-CI lösen ihn aus. Der erste echte Lauf geschieht also erst mit der Promotion nach
  `main`. Fehler darin lassen sich nicht vor der Promotion beheben.
  Der Plan muss das widerspruchsfrei festlegen. Möglich ist z. B. eine der folgenden Festlegungen:
  - Der Release-Workflow-Lauf wird mit der Promotion nach `main` nachgewiesen. Wie mit Fehlern danach umgegangen
    wird, ist dann ausdrücklich festgelegt.
  - Die .NET-relevanten Teile des Release-Workflows werden vor der Promotion durch die Staging-CI abgedeckt. Diese
    nutzt dieselbe Build-Aktion (`build-and-package`) und dieselben Build- und Testbefehle. Der reale Lauf auf
    `main` wird nur noch beobachtet.

  Der Reparaturpfad ist bereits lokal in Schritt 6 abgedeckt.

- [ ] **2. Für die Nachweise nach dem Merge fehlen der Durchführende und ein dauerhafter Ablageort.**
  Folgende Nachweise sind nach dem Merge zu erbringen:
  - Start des Linux-Pakets (Datenbankanlage, Anmeldung, Bilderzeugung). Linux mit systemd ist laut
    `docs/INSTALL_Server.md` der vollständig dokumentierte Server-Betriebsweg.
  - Auto-Update einer Testinstallation mit aktivierten Vorabversionen vom letzten .NET-10-Release auf den RC.
  - Auswertung der Remote-CI-Läufe.

  Der Plan legt nur fest, dass die Abnahmeberichte diese Nachweise als „Nachweis nach dem Merge“ aufführen.
  Drei Dinge sind offen:
  - Wer die Nachweise erbringt. Lokal steht keine Linux-Umgebung zur Verfügung, ein Agent kann den Linux-Start also
    nicht selbst durchführen.
  - Wo das Ergebnis festgehalten wird.
  - Wie die offene Liste dorthin gelangt.

  Das ist nötig, weil `/project` mit dem Abschlusscommit endet. Der PR nach `staging` ist ausdrücklich nicht Teil des
  Kommandos. Vorher wird `docs/projects/{branchname}/` mitsamt den Abnahmeberichten gelöscht. Ohne Festlegung
  existiert die Liste der offenen Nachweise danach nur noch in der Git-Historie. `AGENTS.md` Abschnitt 1 verlangt
  aber, dass der Arbeitsstand im Repository steht. Das Abnahmekriterium der Anforderung „`linux-x64` lauffähig,
  Auto-Update funktioniert“ hätte dann keinen verantwortlichen Abschluss.
  Der Plan muss festlegen:
  - einen Ablageort, der das Aufräumen übersteht, z. B. einen Abschnitt in den Release Notes, eine Checkliste in der
    PR-Beschreibung oder einen Kommentar im Issue #398, samt dem Schritt, der ihn befüllt (naheliegend: Schritt 6),
  - den Durchführenden.

  Lässt sich der Durchführende nicht aus der Anwenderentscheidung ableiten (vermutlich der Anwender mit einer
  Linux-Testinstallation), gehört diese Frage als echter offener Punkt in den Abschnitt „Offene Punkte“.

## Hinweise

- **Lücken der Vorrunde (`project-plan-check.1.md`):**
  - Lücke 1 (Modellvergleich und Migration): behoben. Schritt 2 führt den Modellvergleich einschließlich
    Identity-Schema durch und darf die Migration samt `OptionalRestore*`-Eintrag und Alt-Backup-Regressionstest
    erzeugen. Schritt 4 nur noch bei modelländernder Verhaltensanpassung. Vorgehensentscheidung, Schritt 2,
    Schritt 4 und Übersichtstabelle sind widerspruchsfrei.
  - Lücke 2 (Warnungen als Fehler): behoben. Schritt 2 behebt alle Warnungen, die das Gate brechen, durch
    Ersatz-APIs, ohne die Ausnahmeliste zu erweitern. Schritt 5 übernimmt nur Veraltet-Hinweise, die das Gate nicht
    erfasst. Die Vorgehensentscheidung gilt für jeden Schritt.
  - Lücke 3 (Nachweisweg nach dem Merge): teilweise behoben. Der lokale CI-äquivalente Lauf ist in allen Schritten
    verankert. Die Aufteilung lokal / nach dem Merge ist benannt. Offen sind die Punkte 1 und 2 oben.
  - Lücke 4 (TFM-Matrix): behoben, Beschreibung und Abnahmekriterium von Schritt 2.
  - Lücke 5 (Lizenzprüfung): behoben, Schritte 2 und 3 mit eigenem Abnahmekriterium, Schritt 6 als Endprüfung.
- **Offene Punkte:** Bis auf die Frage nach dem Durchführenden aus Punkt 2 ist die leere Liste korrekt. Die
  Stakeholderfragen 3, 4 und 6 beantwortet die Anmerkung des Anwenders. Die übrigen Fragen sind Prüfpunkten der
  Schritte zugeordnet und haben Rückfallregeln (Serilog-Folgepunkt, Begründung bei fehlender Migration). Der
  Abschnitt enthält vor „Keine.“ einen erläuternden Absatz. Damit die Prüfung in Schritt 5a ihn nicht als Eintrag
  wertet, sollte er besser unter die Vorgehensentscheidungen verschoben werden.
- **Schritt 1, .NET-10-Laufzeit:** Die Abnahmekriterien „keine SDK-Einrichtung verweist mehr auf die 10er-Linie“
  und „die .NET-10-Laufzeit wird … weiterhin bereitgestellt“ können sich widersprechen. `actions/setup-dotnet`
  richtet SDKs ein, die Laufzeit kommt üblicherweise mit einem zweiten Eintrag `10.0.x`. Klarer wäre: Gebaut wird
  per `global.json` mit dem 11er-SDK. Wie die 10er-Laufzeit bereitgestellt wird, ist frei, z. B. reine
  Laufzeitinstallation oder zusätzlicher SDK-Eintrag nur für die Laufzeit.
- **Schritt 5 und Migrationen:** Eine verhaltenserhaltende Anpassung der Identity-Konfiguration in Schritt 5 kann
  das Modell ändern, z. B. wenn die Identity-Schemaversion festgelegt wird. Laut Plan ist von 3, 4 und 5 nur
  Schritt 4 migrationsführend. `AGENTS.md` Abschnitt 3 und 7 decken den Fall allgemein ab. Ein Satz in Schritt 5
  wäre trotzdem eindeutiger: Ändert eine Anpassung das Modell, gelten dieselben Migrations- und Backup-Regeln, und
  Schritt 5 wird nicht parallel zu einem migrationsführenden Schritt 4 gemergt.
- **„Pflicht-Jobs“:** Der Plan zählt die OS-Schnittstellentests zu den Pflicht-Jobs der PR-CI. In
  `pr-staging-ci.yml` sind sie best-effort (`continue-on-error: true`, nicht in `ci-gate`). Die strengere lokale
  Anforderung ist unschädlich. Die Regel für die bekannt instabilen Tests deckt sie ab.
- **Schritte 3-5 und Linux-Runner:** Nur die Schritte 1, 2 und 6 führen Remote-CI-Läufe als „Nachweis nach dem
  Merge“ auf. Die Schritte 3-5 können Tests mit plattformabhängigem Verhalten hinzufügen, z. B. Dateilogging-Tests
  in Schritt 3. Der abschließende PR nach `staging` deckt das zwar ab. Eine kurze Nennung in diesen Schritten würde
  die Vorgehensentscheidung „In jedem Schritt …“ aber einheitlich umsetzen.
- **msTools-Formulierung:** „bleiben auf den freigegebenen RC-Versionen“ (Zeile „Zeitpunkt und Versionslinie“) und
  „in der jeweils neuesten Version … bezogen“ (Zeile „msTools-Bibliotheken“, Schritt 2) lassen sich
  unterschiedlich lesen. Gemeint ist vermutlich: die neueste Version, auch wenn sie ein RC ist.
- **Schnitt der Schritte:** Sechs Schritte sind weiterhin angemessen. Jeder Schritt hat eigenständige, prüfbare
  Abnahmekriterien. Schritt 2 ist groß, das begründet das Verbot von Mischständen.
