# Projektplan-Gegenprüfung

## Ergebnis

**Status:** Projektplan lückenhaft

## Abgleich Anforderung ↔ Entwicklungsschritte

Prüfbasis: `requirement.md` sowie die Abschnitte „Umfang“ (Punkte 1-9) und „Verifikation und Abnahmekriterien“ des
Issue-Texts (`issue.md`), auf den sich die Anforderung stützt.

| Anforderungspunkt | Abgedeckt durch Schritt(e) | Status |
|--------------------|-----------------------------|--------|
| Umfang 1: Alle sechs Projekte der `VideoPlayer.sln` auf `net11.0` | 2 | Abgedeckt |
| Umfang 2: SDK-Pinning `10.0.x` → 11er-Linie in `build-and-package/action.yml`, `security-scan.yml`, `staging-ci.yml`, `pr-staging-ci.yml`, `release.yml` (9 Stellen) | 1 | Abgedeckt |
| Umfang 2 / Konfiguration: `global.json` einführen, eine SDK-Linie für lokale Builds und CI | 1 | Abgedeckt |
| Umfang 2 / Frage 2: Verfügbarkeit des 11er-SDK in `actions/setup-dotnet@v6` belegen | 1 | Abgedeckt |
| Übrige Workflows (`review-nuget-weekly.yml` u. a.) und `security-scan`-Action auf hart codierte `net10.0`/`10.0.x`-Angaben prüfen | 1, 6 | Abgedeckt |
| Umfang 3: Hart codierte `net10.0`-Ausgabepfade, insbesondere Playwright-Installation (`staging-ci.yml:193`, `pr-staging-ci.yml:216`) | 2 | Abgedeckt (Bestandsaufnahme belegt nur diese zwei Fundstellen) |
| Umfang 4: 13 Microsoft-`PackageReference`-Einträge einheitlich auf 11.0.x, keine unbegründeten Mischversionen | 2 | Abgedeckt |
| Offene Frage 1 / Implementierungsansatz 1: TFM-Matrix je Microsoft-11-Paket paketweise belegen | 2 (laut „Offene Punkte“ des Plans) | Lücke: Schritt 2 verlangt den Beleg „je Paket“ nur für die „übrigen Abhängigkeiten“, nicht für die 13 Microsoft-Pakete |
| Umfang 5: `Serilog.AspNetCore`/`Serilog.Settings.Configuration` auf 11.0.0 prüfen, anheben oder Folgepunkt mit Begründung | 3 (Folgepunkt in Release Notes: 6) | Abgedeckt |
| Umfang 6: Kompilier- und Analysatorbefunde, veraltete APIs, behavior breaking changes (ASP.NET Core, EF Core, Microsoft.Extensions, Blazor) | 1 (SDK-Analysatoren), 2 (Build-Fehler), 4 (EF Core), 5 (ASP.NET Core, Identity, JWT, Microsoft.Extensions, Blazor, Veraltet-Warnungen) | Lücke (Reihenfolge): Veraltet- und Analysatorwarnungen aus Schritt 2 sollen erst in Schritt 5 behoben werden, das CI-Gate bricht aber schon in Schritt 2 |
| Umfang 7: Kompatibilität `msTools.Backup`/`msTools.Updater` (neueste Version aus privaten Repositories), `bunit`, `Microsoft.Playwright`, xunit, `SQLitePCLRaw.*`, SkiaSharp | 2 | Abgedeckt |
| Umfang 7: Serilog-Sinks (Console, File) | 3 | Abgedeckt |
| Umfang 8: EF-Core-Verhalten, Modellvergleich, Migration nur bei Schemaänderung, sonst Begründung; Snapshot-Regel | 4 | Lücke (Reihenfolge): Modellabweichungen zeigen sich bereits in Schritt 2, eine Migration darf laut Plan aber nur Schritt 4 erzeugen |
| Umfang 8: Bei neuer Migration `OptionalRestoreTables`/`OptionalRestoreColumns` und Regressionstest mit Alt-Backup | 4 | Abgedeckt |
| `ApplicationDbContext`, `Data/Configurations/*.cs`, `AppDbFunctions.cs` (Indizes, Löschverhalten, Datenbankfunktionen) | 4 | Abgedeckt |
| Umfang 9: Dokumentation (README-Badge und SDK-Voraussetzung, `GUIDE_Installation.md`, Pre-Push-Hook-Text, Action-Beschreibung, `docs/help/`, Installations-/Betriebsdoku, Release Notes) | 1, 2, 3, 6 (Release Notes je Schritt) | Abgedeckt |
| Abnahme: `dotnet build VideoPlayer.sln` in Debug und Release fehlerfrei | 1-6 | Abgedeckt |
| Abnahme: Volle Testsuite grün, flackernde Playwright-Tests wiederholen und berichten, nichts deaktivieren oder abschwächen | 1-6, Vorgehensentscheidung „Bekannte instabile Tests“ | Abgedeckt |
| Abnahme: Constraint- und Löschverhaltenstests weiterhin gegen echtes SQLite | 4 | Abgedeckt (nur in der Beschreibung, nicht in der Abnahmeliste, siehe Hinweise) |
| Abnahme: Alle CI-Jobs für PRs nach `staging` und nach dem Merge mit dem .NET-11-SDK fehlerfrei | 1, 2 | Lücke: Nachweisweg vor dem Merge nicht festgelegt, Post-Merge-Jobs sind aus einem Schritt-Branch nicht auslösbar |
| Abnahme: Self-contained Publish `win-x64`/`linux-x64`, ZIPs, `release-metadata.json`, `update.json` funktionsfähig | 6 | Abgedeckt (Nachweisweg „über die Build- und Release-Pipeline“ siehe Lücke 3) |
| Erwartete Wirkung: Funktionierendes Auto-Update (`update.json`), Update-Pfad vom letzten .NET-10-Release | 6 | Lücke: Nachweisweg nicht festgelegt, die Update-Quelle ist GitHub (siehe Lücke 3) |
| Offene Frage 9: Native Assets (SkiaSharp, SQLitePCLRaw) in den Publish-Artefakten lauffähig | 2, 6 | Abgedeckt |
| Abnahme: Alt-Backup einer Installation vor der Migration wird wiederhergestellt; Migrationen nachvollziehbar geprüft | 4 | Abgedeckt |
| Abnahme: Serilog erzeugt Console- und File-Logging mit dokumentierten Mindestleveln; Konfigurationsänderungen dokumentiert | 3 | Abgedeckt |
| Konfiguration: Serilog weiterhin über `appsettings*.json` (`Using`, `MinimumLevel`, `WriteTo`, `Enrich`) | 3 | Abgedeckt |
| Abnahme: Serverseitige Berechtigungen und sicherheitsrelevantes Verhalten unverändert (Auth-/Identity-Konfiguration, Controller, Blazor, Client-HTTP) | 5 | Abgedeckt |
| Abnahme: Sicherheitsrelevante Dependency- und Lizenzprüfungen fehlerfrei | 2 (Audit-Neubewertung), 6 (Audit, Secret-Scan, Lizenzprüfung, wöchentliche Paketprüfung) | Lücke (Reihenfolge): Die Lizenzprüfung neuer Hauptversionen steht erst in Schritt 6, die Hauptversionen kommen aber schon mit Schritt 2 und 3 |
| Tests `MarkdownLinkCheck.Tests` und Lauf von SecretScan | 2, 6 | Abgedeckt |
| Abnahme: Änderungen außerhalb des Auftrags in eigenen Commits | Vorgehensentscheidung „Altbestand außerhalb des Auftrags“ | Abgedeckt |
| Implementierungsansatz 8: Abnahme durch anderen Agenten | Prozess (`/project`, `AGENTS.md` Abschnitt 4) | Abgedeckt |
| Nicht-Anforderung: Keine neuen Funktionen oder fachlichen Verhaltensänderungen | Übersicht, 2, 4, 5 | Abgedeckt |
| Nicht-Anforderung: Keine Änderung an Berechtigungen oder sicherheitsrelevantem Verhalten | 5 | Abgedeckt |
| Nicht-Anforderung: Kein isolierter Paket-Bump unter `net10.0` | Vorgehensentscheidung „Keine Mischstände“, 1 | Abgedeckt |
| Nicht-Anforderung: Keine Abschwächung oder Deaktivierung flackernder Tests | Vorgehensentscheidung „Bekannte instabile Tests“ | Abgedeckt |
| Nicht-Anforderung: Keine `net11.0`-Vorabversionen für Produktiv-Artefakte ohne Freigabe | Vorgehensentscheidung „Zeitpunkt und Versionslinie“ | Abgedeckt (nur implizit, siehe Hinweise) |
| Konfiguration: Keine neue fachliche Konfiguration | (kein Schritt führt eine ein) | Abgedeckt |

## Abhängigkeitsprüfung

| Prüfpunkt | Befund |
|-----------|--------|
| Zyklen in Abhängigkeiten | Keine gefunden. Kette 1 → 2 → {3, 4, 5} → 6. Alle Verweise zeigen auf frühere, vorhandene Schritte. |
| Reihenfolge konsistent zu inhaltlichen Abhängigkeiten | Nein. (a) Schritt 2 hängt inhaltlich vom Modellvergleich und einer etwaigen Migration aus Schritt 4 ab (Lücke 1). (b) Schritt 2 hängt wegen des CI-Gates von der Behebung der Veraltet- und Analysatorwarnungen ab, die der Plan in Schritt 5 legt (Lücke 2). (c) Die Lizenzprüfung neuer Hauptversionen liegt in Schritt 6, wird nach `AGENTS.md` Abschnitt 7 aber schon in den Schritten 2 und 3 gebraucht (Lücke 5). |
| Vereinbarkeit mit `AGENTS.md` Abschnitt 3 (Migrationen nacheinander mergen) | Im Grundsatz ja. Nur ein Schritt erzeugt eine Migration, die Schritte 3 und 5 laufen parallel ohne Migration, also entsteht kein Snapshot-Konflikt. Die Festlegung „Nur Schritt 4 kann eine Migration erzeugen“ passt aber nicht zu Befund (a). Wird die Migration nach Schritt 2 verlegt, bleibt die Regel einhaltbar: Schritt 2 wird vor 3, 4 und 5 gemergt. |

## Fehlende oder unvollständige Punkte

- [ ] **Lücke 1: Eine EF-Modellabweichung zeigt sich schon in Schritt 2, eine Migration ist aber nur in Schritt 4 erlaubt (Reihenfolge).**
  Schritt 2 hebt EF Core auf 11 an und verlangt eine grüne volle Testsuite. Beim Start ruft
  `Program.cs` → `WebApplicationExtensions.MigrateDatabase` die Methode `db.Database.Migrate()` auf
  (`VideoWebPlayer/Extensions/WebApplicationExtensions.cs:30`). Das gilt auch für alle Tests, die die Anwendung
  hochfahren, und für Tests mit `MigrateAsync` (z. B. `ProgramSettingsServiceTests_SetupRace.cs:39`,
  `SetupsSingleRowMigrationTests.cs`). Seit EF Core 9 bricht `Migrate()` bei ausstehenden Modelländerungen
  standardmäßig ab (`PendingModelChangesWarning` als Fehler). Eine Unterdrückung ist im Code nicht konfiguriert.
  Erzeugt EF Core 11 eine Modellabweichung, ist Schritt 2 ohne neue Migration nicht abnehmbar. Dasselbe gilt für
  ein geändertes Identity-Schema aus ASP.NET Core 11 (Themenbereich von Schritt 5). Der Plan legt aber fest:
  „Nur Schritt 4 kann eine Migration erzeugen“.
  Der Modellvergleich gehört deshalb in Schritt 2, ebenso die Erlaubnis, dort bei Bedarf die Migration samt
  `OptionalRestore*`-Eintrag und Alt-Backup-Regressionstest zu erzeugen. Alternativ wird die Modellprüfung aus
  Schritt 4 in Schritt 2 gezogen. Schritt 4 behält die Verhaltensprüfung: Abfrageübersetzung, Löschverhalten,
  Alt-Backup, Gegenprobe der Constraint-Tests.

- [ ] **Lücke 2: Veraltet- und Analysatorwarnungen sollen erst in Schritt 5 behoben werden, Schritt 2 verlangt aber, dass alle CI-Jobs ohne Fehler laufen (Widerspruch).**
  Der Pflichtjob „static checks“ baut mit `-p:TreatWarningsAsErrors=true` (`pr-staging-ci.yml:110-112`,
  `staging-ci.yml:91`). Ausgenommen sind nur NU1903, CS8601-CS8629, CS0436, CS0414 und BL0008. Neue Warnungen aus
  dem Wechsel auf `net11.0` und die 11er-Pakete brechen diesen Job, also z. B. CS0618-, SYSLIB- und
  ASPDEPR-Veraltet-Hinweise oder neue CA-Regeln. Der Satz in Schritt 2 „Ihre inhaltliche Behebung kann in den
  Folgeschritten erfolgen“ widerspricht dem eigenen Abnahmekriterium „Alle CI-Jobs … laufen fehlerfrei“.
  Der Plan muss das auflösen. Entweder gehört die Behebung aller Warnungen, die das CI-Gate brechen, in Schritt 2.
  Oder der Plan regelt ausdrücklich, wie das Gate bis Schritt 5 grün bleibt. Eine Ausnahmeliste würde das Gate
  abschwächen und widerspräche dem Grundsatz „nicht pauschal unterdrücken“ aus Schritt 1.

- [ ] **Lücke 3: Es fehlt ein Nachweisweg für Abnahmekriterien, die erst nach dem Merge greifen.**
  Die Schritte 1 und 2 verlangen „Alle CI-Jobs für PRs nach `staging` und nach dem Merge laufen … fehlerfrei“.
  Schritt 6 verlangt Publish-Pakete „über die Build- und Release-Pipeline“ und den Update-Pfad vom letzten
  .NET-10-Release. Diese Läufe hängen an bestimmten Auslösern:
  - `pr-staging-ci.yml` läuft nur bei PRs nach `staging`.
  - `staging-ci.yml` läuft nur bei Push auf `staging` und erzeugt dabei das Pre-Release.
  - `release.yml` läuft nur bei Push auf `main` oder auf Tags.
  - Das Auto-Update bezieht neue Versionen aus GitHub-Releases (`docs/TECH_Auto_Update.md`).

  Die Schritt-Branches `{projekt-branch}-schritt-{n}-…` lösen keinen dieser Läufe aus. Frühere Abnahmen im
  Repository halten ausdrücklich fest, dass die lokale Abnahme keine grüne Remote-CI ersetzt. Der Plan legt nicht
  fest, wie diese Kriterien bei der Schrittabnahme belegt werden. Möglich wären z. B.:
  - die Befehlsfolgen der Jobs und die Composite Action lokal nachbilden,
  - einen Linux-Lauf für `linux-x64` durchführen (Start mit Datenbankanlage, Anmeldung, Bilderzeugung),
  - den Update-Test gegen eine lokal erzeugte `update.json` bzw. eine lokale Quelle fahren.

  Ebenso fehlt, welcher Teil erst nach dem Merge nach `staging` belegt wird (Remote-CI, RC-Pre-Release) und wo
  dieser Nachweis festgehalten wird. Ohne diese Festlegung lassen sich die Schritte 1, 2 und 6 nicht für sich
  abnehmen.

- [ ] **Lücke 4: Die TFM-Matrix der 13 Microsoft-Pakete fehlt im Text von Schritt 2.**
  Das Issue verlangt sie ausdrücklich („paketweise zu belegen statt pauschal anzunehmen“), ebenso die
  Anforderung (Implementierungsansatz 1, offene Frage 1). Die „Offenen Punkte“ des Plans ordnen sie Schritt 2 zu.
  Schritt 2 verlangt den Beleg „je Paket … welche Zielframeworks es unterstützt“ aber nur für die „übrigen
  Abhängigkeiten“. Für die Microsoft-Pakete fehlt er als Dokumentationspflicht bzw. Abnahmekriterium.

- [ ] **Lücke 5: Die Lizenzprüfung neuer Hauptversionen liegt hinter den Schritten, die diese Versionen einführen.**
  Schritt 2 führt neue NuGet-Hauptversionen ein: Microsoft 11.x und je nach Ergebnis weitere bei msTools,
  Testwerkzeugen und nativen Paketen. Schritt 3 führt Serilog 11.0.0 ein. Nach `AGENTS.md` Abschnitt 7 ist ein
  Schritt erst „Fertig“, wenn bei neuen Hauptversionen Lizenz, Release-Build und CI-Skripte geprüft sind. Die
  Lizenzprüfung steht im Plan nur in Schritt 6, die Abnahmekriterien der Schritte 2 und 3 enthalten sie nicht.
  Schritt 6 kann die Endprüfung behalten.

## Hinweise

- **Offene Punkte:** Die leere Liste ist vertretbar.
  - Die Stakeholderfragen 3 (`global.json`), 4 (Zeitpunkt, Wechsel von LTS auf STS) und 6 (msTools aus den
    privaten Repositories) beantwortet die Anmerkung des Anwenders im Issue.
  - Die Fragen 1, 2, 5, 7, 8 und 9 lassen sich durch Recherche und Umsetzung klären. Für sie gibt es
    Rückfallregeln: Serilog-Folgepunkt, Begründung bei fehlender Migration.
  - Eine echte Anwenderentscheidung kann nur aus Lücke 3 entstehen: Manche Nachweise erfordern Aktionen auf
    GitHub, etwa einen Entwurfs-PR nach `staging` oder ein RC-Pre-Release, das Testinstallationen mit
    `AllowPrereleaseUpdates` erreicht. Dann muss der Anwender entscheiden, ob diese Nachweise vor dem Merge
    erbracht werden müssen oder erst danach erbracht werden dürfen. Lässt sich alles lokal nachbilden, bleibt die
    Liste leer.
- **Vorabversionen:** Der Scope-Ausschluss „keine `net11.0`-Vorabversionen für Produktiv-Artefakte ohne Freigabe“
  ist nur über „neueste verfügbare Version der 11er-Linie“ abgedeckt. Die Formulierung „neueste stabile
  11.0.x-Version“ für SDK und Pakete wäre eindeutiger. msTools bleiben bewusst bei RC-Versionen, das hat der
  Anwender freigegeben.
- **Schritt 2, übrige Abhängigkeiten:** Die Liste „Betroffen sind“ nennt nur msTools, Testwerkzeuge und native
  Pakete. Das Issue verlangt aber, alle übrigen direkten Abhängigkeiten zu prüfen, und nennt einige davon nur als
  Beispiele („insbesondere“). Für einen Beleg „je Paket“ sollten auch diese Pakete genannt werden:
  - `System.IdentityModel.Tokens.Jwt` 8.23.0: sicherheitsrelevant, wirkt mit JwtBearer 11 zusammen.
  - `SSH.NET`, `SharpCompress`, `QRCoder`, `Makaretu.Dns.Multicast.New`, `Nito.AsyncEx`
  - `Moq`, `coverlet.collector`
- **CI-Werkzeuge ohne .NET-10-Laufzeit:** Schritt 2 entfernt die .NET-10-Laufzeit aus der CI. Danach muss
  `dotnet-reportgenerator-globaltool` 5.5.11 (`pr-staging-ci.yml:147`, `staging-ci.yml:126`) allein mit .NET 11
  laufen. Der Asset-Repair-Pfad in `release.yml` (Zeilen 56-91) baut ältere `net10.0`-Tags mit dem dann
  eingerichteten 11er-SDK. Formal decken „alle CI-Jobs“ und Schritt 6 beides ab, eine ausdrückliche Nennung
  erleichtert aber die Abnahme.
- **Abnahmekriterien schärfen:** Einige Pflichten stehen nur in der Beschreibung, nicht in der Liste der
  Abnahmekriterien. Für eine eindeutige Abnahme sollten sie dort aufgenommen werden:
  - Schritt 4: Gegenprobe der Constraint- und Löschverhaltenstests (abgesicherte Stelle kurz verändern, Test muss
    fehlschlagen) und der Start bestehender Datenbanken ohne Datenverlust.
  - Schritt 5: Veraltet-Warnungen beheben oder begründen.
- **Schnitt der Schritte:** Sechs Schritte sind angemessen.
  - Schritt 2 ist groß, aber durch das Verbot von Mischständen begründet. Eine weitere Teilung ist deshalb nicht
    sinnvoll. Mit Lücke 1 und Lücke 2 wird Schritt 2 noch etwas größer, das ist hinnehmbar.
  - Die Schritte 3, 4 und 5 sind thematisch sauber getrennt und parallel bearbeitbar.
  - Schritt 6 bündelt die Endverifikation auf dem ausgelieferten Stand. Eine unnötige Zergliederung liegt nicht vor.
- **`build_script.bat`:** Der Plan lässt den Altbestand bewusst unverändert. Das ist mit dem Scope-Ausschluss
  vereinbar.
