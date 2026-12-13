# Plan-Gegenprüfung

## Ergebnis

**Status:** Plan lückenhaft

## Abgleich Akzeptanzkriterien

Prüfbasis: Abschnitt „Erwartete Wirkung“, Scope-Ausschlüsse, Implementierungsansatz und offene Fragen aus `requirement.md`,
die zwei Abweichungen aus `docs/projects/…/acceptance-schritt-1.md` sowie die drei Lücken aus `plan-check.1.md`
(zweite Prüfrunde, überarbeiteter Plan).

| Akzeptanzkriterium | Umsetzung im Plan | Testnachweis im Plan | Status |
|--------------------|-------------------|----------------------|--------|
| Volle Debug-Testsuite (`dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj`, ohne `-c`) ist grün, die 7 bisher fehlschlagenden Tests bestehen | Schritt 3: `EnableHotReloadInRuntimeConfigDevFile=false` in `VideoWebPlayer.csproj` (Bedingung „leer und Debug“, XML-Kommentar) | Schritt 2 (vorher 7/7 rot), Schritt 4 (gefiltert 7/7 grün, Gegenprobe mit `dotnet test … -p:…=true` 7/7 rot), Schritt 8 (volle Suite Debug, frischer Build), Szenarien 1 und 2 | Abgedeckt |
| Im Debug-Build ohne `dotnet watch` wird kein Hot-Reload-Skript mehr angefordert (kein 404) | Schritte 3 und 4, Programmablauf „Debug-Build und E2E-Testlauf“ | Schritt 2 (Ausgangswert der Manifestprüfung), Schritt 4 (`-getProperty`, Manifestprüfung auf `Microsoft.NET.Sdk.BlazorWeb.HotReload` an vier Orten inkl. Kopie im Testausgabeordner, inkrementell und `--no-incremental`, Wiederholung nach der Gegenprobe), Schritt 8 (Wiederholung nach `--no-incremental`); Szenario 3 | Abgedeckt |
| `dotnet list package --vulnerable` meldet keine der vier Advisories mehr | Schritt 6: 13 Verweise `10.0.15` → `10.0.16`, Festlegungen `Microsoft.Bcl.Cryptography` (App) und `Microsoft.Extensions.Validation` (Tests) | Schritt 2 (Gegenprobe am unveränderten Stand: `DOTNET_CLI_UI_LANGUAGE=en`, Grep der Action, Exit 1, englischer Text, genau vier GHSA-IDs), Schritt 7 (Nachher: Exit 0, englischer Positivtreffer je Projekt, kein `GHSA-`, Restore ohne NU1902/NU1903); Szenarien 6 und 9 | Abgedeckt (Gegenprobe vom Prüfer nachgestellt, siehe Hinweise) |
| CI-Job „static checks“ ist wieder grün | Schritte 7 und 8 (Gate 1, Gate 2, Gate 3 CI-äquivalent) | Schritt 7 (Gate 2), Schritt 8 (Gate 1, Gate 3 mit `TreatWarningsAsErrors`, Warnungsvergleich je Code); Hinweis im Handover, dass ein echter CI-Lauf erst mit dem PR möglich ist | Abgedeckt |
| Build Debug und Release fehlerfrei | Schritt 8 | `dotnet build VideoPlayer.sln -c Debug/-c Release --no-incremental`, Exit 0 | Abgedeckt |
| Zielversion ist die niedrigste `10.0.x`, die alle vier Advisories behebt (belegt, nicht angenommen) | Designentscheidung „Pakete: Zielversion“ mit Bereichen je GHSA-ID; Schritt 1 ruft die Advisories erneut ab | Schritt 1 (`gh api advisories/<id>`), Schritte 2 und 7 (Scan vorher/nachher) | Abgedeckt |
| Kein Wechsel des Zielframeworks, keine `11.x`-Pakete (auch transitiv) | Scope-Ausschlüsse 1 und 2 | Schritt 7 (`dotnet list … --include-transitive` ohne `11.*`); Szenario 7 | Abgedeckt |
| Keine Deaktivierung/Abschwächung der E2E-Tests, kein Tolerieren von 4xx, keine Testcode-Workarounds, keine nur für den Testlauf gesetzten Umgebungsvariablen | Scope-Ausschlüsse 3 und 4; Behebung nur in der Projektdatei. `DOTNET_CLI_UI_LANGUAGE=en` gilt nur für den lokalen Scan-Nachweis, nicht für Testlauf oder Behebung, und widerspricht dem Ausschluss deshalb nicht | Gegenprobe Schritt 4 | Abgedeckt |
| Hot Reload mit `dotnet watch` bleibt erhalten, soweit technisch vermeidbar | Designentscheidung „unbedingt statt bedingt“ mit dokumentiertem Opt-in, Scope-Ausschluss 6, Programmablauf „Lokale Entwicklung mit `dotnet watch`“, Entscheidungsregel W1–W4 in Schritt 5 | Schritt 5a (Diagnoselauf), 5b (Dekompilat-Fundstellen), 5c (Sichtprüfung mit/ohne Opt-in); Szenarien 5, 10, 11 | **Lücke:** Der im Plan festgelegte Opt-in-Befehl für `dotnet watch` (`-p:EnableHotReloadInRuntimeConfigDevFile=true`) funktioniert mit SDK 11.0.101 nicht. Außerdem kann der Nachweis in 5a ohne Mindestbedingung leer bleiben, siehe unten |
| Release und Publish bleiben unverändert | Debug-Bedingung der Eigenschaft | Schritt 4 (`-getProperty` Release leer), Schritt 8 (Publish win-x64 ohne `*HotReload*`-Dateien); Szenario 4 | Abgedeckt |
| Verhaltensänderung durch den Patch geprüft (offene Frage 3), Lizenz unverändert (offene Frage 4) | Schritt 1 (Release Notes .NET 10.0.16), Abschnitt „Lizenz“, endgültig in `/license-check` | Volle Suite Debug und Release (Schritt 8) | Abgedeckt |
| Abweichung vom Schrittauftrag samt Begründung in Release Notes und projektweitem Handover dokumentiert | Schritt 9 (Korrektur von Klammerzusatz „no application change“ und Satz „package versions … unchanged“ in EN Z. 5/DE Z. 182, Folgeeinträge a–c, Installationsleitfaden), Schritt 10 (Handover) | Szenario 8 (Sichtprüfung Diff) | **Lücke (nur Opt-in-Angabe):** Folgeeintrag (c), Installationsleitfaden und XML-Kommentar sollen den nicht funktionierenden Befehl `dotnet watch -p:…` dokumentieren, siehe unten. Alles andere ist abgedeckt |
| AGENTS.md: Bearbeiter eintragen, getrennte Commits, Autorname, Übergabe bei Abbruch, DoD | Schritt 1 (`aktiv`, `step:`-Commit), Commits (1)–(3), Entscheidungsregel Schritt 5 (`pausiert`, `step:`-Commit), Schritt 10 (`fertig`) | – | Abgedeckt |

## Fehlende oder unvollständige Testanforderungen

Nur ausfüllen, wenn Status `Plan lückenhaft`:

- [ ] **Diagnoselauf 5a kann leer und damit scheinbar „bestätigt“ ausgehen (Kriterium „Hot Reload mit `dotnet watch` bleibt erhalten, soweit technisch vermeidbar“, Lücke 2 aus `plan-check.1.md`).**
  - Erwartet ist laut Plan: „In allen Zeilen ohne `DesignTimeBuild=true` … sind `DOTNET_WATCH` und `DotNetWatchBuild` leer.“ Wie die Gate-2-Prüfung vor der Überarbeitung ist das auch dann erfüllt, wenn gar keine Zeile aus einem echten Build entsteht. Eine Mindestbedingung fehlt.
  - Das Beispiel für den zweiten Build ist fachlich falsch. Eine neue Methode ist seit .NET 6 eine unterstützte Hot-Reload-Änderung. `dotnet watch` wendet sie als Delta an und baut nicht neu. Den zweiten, ausdrücklich gewollten Build gibt es dann nicht.
  - Der Plan muss deshalb festlegen:
    - Mindestens eine Logzeile aus einem echten Build (`DesignTimeBuild` leer oder `false`) mit einem Zeitstempel nach dem Start von `dotnet watch` (der erste Build). Für den zweiten Build ist ein Auslöser zu nehmen, der tatsächlich neu baut, z. B. eine Änderung an der Projektdatei oder eine nicht unterstützte Änderung (Rude Edit). Den Neubau belegt das `dotnet watch`-Log und eine zweite Zeile mit späterem Zeitstempel.
    - Ohne Zeile aus einem echten Build lautet die Einstufung „nicht prüfbar“, nie „bestätigt“.

## E2E-Abdeckung

| Benutzerfluss / Akzeptanzkriterium | Geplanter E2E-Test | Status |
|------------------------------------|--------------------|--------|
| Admin- und Nutzerseiten im Debug-Build laden ohne 4xx (kein 404 auf `hot-reload-settings.json`) | Bestehende 7 Tests in `ProgramSettingsE2ETests`, `UpdatesPageE2ETests`, `MediaSourceSwitchE2ETests`, `UnlockedSourceE2ETests`, unverändert. Vorher rot (Schritt 2), nachher grün (Schritt 4), Gegenprobe rot (Schritt 4), volle Suite (Schritt 8) | Abgedeckt |
| Anmeldung, Berechtigungen und Navigation nach Paketanhebung (Identity, JWT, EF Core/SQLite, Validation) | Alle bestehenden `*E2ETests` in Debug (volle Suite) und Release (OsInterface-Lane, best effort), Schritt 8 | Abgedeckt |
| Lokale Entwicklung mit `dotnet watch` (mit und ohne Opt-in) | Kein E2E-Test, Sichtprüfung 5c mit Entscheidungsregel | Nicht erforderlich: Entwicklerwerkzeug, kein Anwender-Benutzerfluss. Der Nachweisbefehl selbst ist fehlerhaft, siehe „Fehlende oder unvollständige Planbestandteile“ |
| Gate 2 / Restore / Build | Kein E2E-Test | Nicht erforderlich: Build- und CI-Verhalten, kein Benutzerfluss |
| Neue E2E-Szenarien | Keine | Nicht erforderlich: Weder UI-Code noch Benutzerflüsse werden geändert. Die Begründung im Plan (Abschnitt „E2E-Tests“, Scope-Ausschluss 7) ist nachvollziehbar |

## Fehlende oder unvollständige Planbestandteile

Nur ausfüllen, wenn Status `Plan lückenhaft`:

- [ ] **Der Opt-in-Befehl für `dotnet watch` funktioniert mit SDK 11.0.101 nicht.** Bei `dotnet watch` ist `-p` die veraltete Kurzform von `--project`, nicht `--property`. Vom Prüfer an einem Probeprojekt im Scratchpad nachgestellt:
  - `dotnet watch --non-interactive --project app.csproj -p:MyProbe=hello` bricht sofort ab: „Die Optionen „--project“ und „-p“ können nicht gemeinsam angegeben werden.“ Genau diese Form schreibt Schritt 5c vor, ebenso der Programmablauf und Szenario 5.
  - `dotnet watch --non-interactive -p:MyProbe=hello` meldet „NETSDK1174: Die Abkürzung von „-p“ für „--project“ ist veraltet“ und danach „Die Projektdatei „…\MyProbe=hello“ ist nicht vorhanden“. Diese Form nennt Scope-Ausschluss 6.
  - `dotnet watch --non-interactive --project app.csproj --property:MyProbe=hello` funktioniert. Im von `dotnet watch` ausgelösten Build kommt `MyProbe=hello` an.
  - Betroffen sind Scope-Ausschluss 6 (Z. 25), die Designentscheidung „unbedingt statt bedingt“ („Ein ausdrücklich gesetztes `-p:…` an `dotnet watch` wirkt … als globale Eigenschaft“, Z. 34), Programmablauf Opt-in Schritt 2 (Z. 57), der XML-Kommentar in `VideoWebPlayer.csproj` (Z. 81), Konfigurationsänderungen (Z. 106), Schritt 5c (Z. 188), Release-Notes-Folgeeintrag (c) (Z. 242), der Hinweis im Installationsleitfaden (Z. 243) und Szenario 5 (Z. 311).
  - Folge: Schritt 5c scheitert so, wie er beschrieben ist, schon beim Start. Die Entscheidungsregel ordnet diesen Fall nicht eindeutig ein:
    - Wird er als „nicht prüfbar“ eingestuft („`dotnet watch` startet nicht“), läuft die Umsetzung weiter. Dann landet ein nicht funktionierender Opt-in-Befehl in XML-Kommentar, Release Notes und Installationsleitfaden, und das Opt-in bleibt unbelegt.
    - Wird er als W4 eingestuft, hält die Umsetzung ohne Not an.
  - Der Plan muss deshalb:
    - für `dotnet watch` überall die funktionierende Form `--property:EnableHotReloadInRuntimeConfigDevFile=true` (bzw. die Umgebungsvariable) festlegen;
    - `-p:` nur für `dotnet build`/`dotnet test`/`dotnet msbuild` beibehalten (Schritte 4 und 8 und Szenario 2 sind korrekt);
    - in 5c genau die dokumentierte(n) Form(en) prüfen, also auch die Umgebungsvariable, wenn sie als Alternative dokumentiert wird;
    - klarstellen, dass ein Syntaxfehler der Befehlszeile weder „nicht prüfbar“ noch „widerlegt“ ist, sondern ein Planfehler, der vor dem Weiterarbeiten zu korrigieren ist.

## Hinweise

### Nachprüfung der drei Lücken aus `plan-check.1.md`

| Lücke Runde 1 | Behebung im Plan | Bewertung |
|---------------|------------------|-----------|
| 1. Gate-2-Nachweis kann wegen deutscher CLI-Ausgabe fälschlich grün melden | Designentscheidung „Gate-2-Nachweis: Sprache“, Schritt 2 (Gegenprobe, Exit 1 mit genau vier IDs, Abbruchregel bei fehlendem englischem Text/fehlender ID), Schritt 7 (Exit 0 nur mit `DOTNET_CLI_UI_LANGUAGE=en`, englischem Positivtreffer je Projekt, kein `GHSA-` und vorheriger Gegenprobe), Szenarien 6 und 9, Seiteneffekte (ohne Netz „nicht prüfbar“) | **Behoben.** Die Bedingungen sind präzise und schließen den zufälligen Exit 0 aus. Vom Prüfer im Arbeitsverzeichnis nachgestellt (unveränderter Stand, Befehl und Grep wie in der Action, `DOTNET_CLI_UI_LANGUAGE=en`). Ergebnis: `dotnet list` Exit 0, Grep trifft, also Action-Exit 1, `grep -oE "GHSA-[0-9a-z-]+" \| sort -u` ergibt genau GHSA-47j5-f64q-w7xc, GHSA-fq9x-gv3c-8fxr, GHSA-jhxf-6qff-p2jg und GHSA-rqwp-67g9-2w53. Ausgabe englisch: „Project \`VideoWebPlayer\` has the following vulnerable packages“, „The given project \`VideoWebPlayer.Client\` has no vulnerable packages given the current sources.“ |
| 2. Unerkennbarkeit von `dotnet watch` zur Build-Zeit nicht gegengeprüft | Schritt 5a (Diagnose-Target im temporären Worktree, Logdatei als maßgeblicher Nachweis, Entfernen des Worktrees, ausdrücklich nicht committet), 5b (reproduzierbare Dekompilat-Fundstellen mit Pfaden, Befehl, Version, Datei/Zeile/Typ/Methode), Handover-Abschnitt „Entscheidungen“ | **Im Kern behoben.** Technisch sinnvoll, durchführbar und klar als nicht zu committen markiert (Z. 169, 175, 277). Offen bleibt nur die Mindestbedingung bzw. der falsche Neubau-Auslöser (siehe Testanforderungen) |
| 3. Keine Regel „nicht prüfbar“ vs. „widerlegt“ | Entscheidungsregel mit Definition „nicht prüfbar“, W1–W4, Folgen (sofortiger Halt auch für Schritte 6 ff., Rücknahme der eigenen Projektdateiänderung, kein Commit (1), Handover `pausiert` mit `step:`-Commit, Orchestrator/Anwender informieren, keine eigenmächtige Alternative), Szenario 11 | **Behoben.** Die Folge ist konkret genug, ein Weitermachen ist ausdrücklich ausgeschlossen. Die Einordnung eines fehlerhaften Befehls fehlt (siehe Planbestandteile), außerdem die Anmerkungen zu W2 unten |

### Weitere Prüfergebnisse

- **Commit-Reihenfolge stimmig:**
  - Schritt 3 lässt die Änderung bis zum Ende von Schritt 5 uncommittet, Schritt 4 committet nicht.
  - Commit (1) folgt am Ende von Schritt 5, nur ohne Befund „widerlegt“.
  - Schritt 6 setzt „Schritt 5 ohne Befund ‚widerlegt‘ (Commit (1) liegt vor)“ voraus.
  - Designentscheidung „Commits“, Seiteneffekte und Szenario 11 stimmen damit überein.
- **Drei kleinere Verbesserungen sind vorhanden:**
  - Manifestprüfung mit `Microsoft.NET.Sdk.BlazorWeb.HotReload` an vier Orten, mit Begründung, warum `dotnet-browser-tools` nicht trennscharf ist (Z. 156–162, Ausgangswert Z. 140).
  - Korrektur von Klammerzusatz und Satz in den Release Notes (Z. 234–238, Szenario 8).
  - `AdditionalProperties` als verworfene Alternative (d) (Z. 34, Handover Z. 253).
- **Eigene Probe zur Build-Zeit-Erkennbarkeit** (Hinweis, kein Ersatz für 5a):
  - Aufbau: minimales `net10.0`-Konsolenprojekt im Scratchpad, SDK 11.0.101, Target `AfterTargets="Build"` mit `WriteLinesToFile`.
  - Der von `dotnet watch --non-interactive --project app.csproj --property:MyProbe=hello` ausgelöste erste Build schrieb `DOTNET_WATCH=[] DotNetWatchBuild=[] DOTNET_WATCH_ITERATION=[] DesignTimeBuild=[] MyProbe=[hello] EnableHR=[true]`.
  - Die entscheidende Annahme (kein Signal im Build) ist damit für den ersten Build gestützt, und das Target wird unter `dotnet watch` tatsächlich ausgeführt. Damit ist ein leeres Log unwahrscheinlich, ausgeschlossen ist es aber nicht.
  - Eine Probe mit einer Codeänderung während des laufenden `dotnet watch` hat der Auto-Modus-Prüfer abgelehnt. Die Aussage zur „neuen Methode“ stützt sich deshalb auf die dokumentierten unterstützten Hot-Reload-Änderungen.
- **W2 enger fassen (Empfehlung):**
  - W2 greift bei jedem Widerspruch zu den Aussagen (a) oder (b), auch bei einem Detail des Mechanismus. Beispiel: (a) behauptet, der Build laufe „im Watch-Prozess über die MSBuild-API“.
  - Dagegen sprechen zwei Beobachtungen. `dotnet watch --help` (11.0.101) sagt, `DOTNET_WATCH` werde „für alle gestarteten untergeordneten Prozesse“ gesetzt. Und die Probe zeigt die klassische `dotnet build`-Konsolenausgabe („Determining projects to restore…“, „Build succeeded … Time Elapsed“).
  - Zeigt das Dekompilat, dass der Build ein Kindprozess ist, während 5a kein Signal findet, hält die Umsetzung nach W2 unnötig an.
  - Empfehlung: W2 an die entscheidende Aussage binden („im Build ist kein `dotnet watch`-spezifisches Signal sichtbar“) und festlegen, dass der empirische Befund aus 5a Vorrang vor Mechanismusdetails hat.
- **Nicht eingeordneter Fall:** „C#-Hot-Reload ohne Opt-in erfolgreich, mit Opt-in nicht“ deckt keine der Regeln ab. Da das Opt-in dem SDK-Standard entspricht, wäre „nicht prüfbar“ mit Vermerk naheliegend. Ein Satz dazu würde die Regel vollständig machen.
- **Kleinere Präzisierungen (keine Lücken):**
  - Schritt 7: „Anzahl gleich der Projektzahl“ ausdrücklich mit **6** benennen. Die Solution enthält `VideoWebPlayer`, `VideoWebPlayer.Client`, `VideoWebPlayer.Tests`, `MarkdownLinkCheck`, `MarkdownLinkCheck.Tests` und `SecretScan`. Am unveränderten Stand sind es 4 Positivtreffer.
  - Den `run:`-Block der Action möglichst wörtlich ausführen, z. B. mit `bash -eo pipefail` wie unter GitHub Actions. Der Exit-Code von `grep -q` ist dem Action-Exit entgegengesetzt. Der Plan formuliert das korrekt über „Grep trifft/trifft nicht“, eine wörtliche Ausführung vermeidet aber Abschreibfehler.
  - 5a: Der Worktree aus `HEAD` enthält die uncommittete Änderung aus Schritt 3 nicht. `EnableHotReloadInRuntimeConfigDevFile`/`_HotReloadBrowserToolsEnabled` stehen dort also auf `true`. Für die Frage ist das unerheblich, sollte aber erwähnt werden, damit das niemand als Fehlbefund liest.
  - 5a: Neben `dotnet watch` auch den gestarteten Anwendungsprozess über seine ID beenden. Sonst bleiben Port 5039 und Dateisperren belegt, und `git worktree remove --force` bzw. 5c scheitern.
- **Unverändert korrekt:**
  - Die Scope-Klärung ist vollständig.
  - Alle 7 Scope-Ausschlüsse haben eine Begründung und den Status „bestätigt“.
  - Die Akzeptanzszenarien 1–11 nennen jeweils ihren Ausgangszustand. Szenario 1 ist der Happy Path für Abweichung 1, Szenario 6 der für Abweichung 2.
  - Es gibt keine `inventory/querschnitt.md`, die Querschnittsliste entfällt zu Recht.
  - DoD (AGENTS.md §7): Build Debug/Release, volle Suite, keine Migration/Backup-Änderung nötig (begründet), Dokumentation, Lizenz und getrennte Commits sind abgedeckt.
  - Untracked Dateien anderer bleiben unberührt (AGENTS.md §8).
- **Nebenwirkungen der Prüfung:** Im Arbeitsverzeichnis lief nur `dotnet list … --vulnerable`, ein No-op-Restore ohne Änderung am Git-Status. Alle Proben lagen im Scratchpad, es läuft kein Prozess mehr.
