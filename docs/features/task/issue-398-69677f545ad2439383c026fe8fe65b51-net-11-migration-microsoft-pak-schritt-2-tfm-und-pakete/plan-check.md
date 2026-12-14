# Plan-Gegenprüfung

## Ergebnis

**Status:** Plan vollständig

## Abgleich Akzeptanzkriterien

Prüfbasis: `requirement.md` hat keinen eigenen Abschnitt „Akzeptanzkriterien“. Geprüft wurde deshalb gegen
folgende Quellen:

- die Abnahmekriterien von Schritt 2 im Projektplan
  (`docs/projects/task/issue-398-…-microsoft-pak/project-plan.md`, Zeilen 154–174),
- die Abschnitte „Erwartete Wirkung“, „Umgang mit fehlenden Objekten“, „Scope-Ausschlüsse“ und
  „Implementierungsansatz“ aus `requirement.md`,
- die Definition of Done in `AGENTS.md` §7.

Zweiter Durchlauf. Die drei Pflichtlücken der Vorrunde wurden nicht nur gelesen, sondern nachgestellt (siehe
Hinweise, Abschnitt „Nachprüfung der drei Pflichtlücken“).

| Akzeptanzkriterium | Umsetzung im Plan | Testnachweis im Plan | Status |
|--------------------|-------------------|----------------------|--------|
| 1. Die Solution baut in Debug und Release fehlerfrei gegen `net11.0`. | Ablauf A.3–A.6: TFM und Pakete in einem Arbeitsgang umstellen, Compilerfehler nach den offiziellen Leitfäden beheben. Umsetzungsreihenfolge 4–5. | Umsetzungsreihenfolge 13, erstens: Debug- und Release-Build je mit `--no-incremental`. Dazu Gate 3 (E.4) und der Testbuild (E.5). | Abgedeckt |
| 2. Die volle Testsuite ist grün, einschließlich Oberflächentests, Linkprüfer-Tests und Secret-Scanner-Lauf. Die drei instabilen Tests werden einzeln mehrfach wiederholt. Kein Test wird deaktiviert oder abgeschwächt. | Umsetzungsreihenfolge 13, Testkonzept und die Regeln unter „Betroffene bestehende Tests“: kein `Skip`, keine abgeschwächten Erwartungen, Testcode nur bei entfernter API in der Testinfrastruktur. | E.6 (regulär). E.9 (OsInterface mit Retry- und Analyse-Skript). Volle ungefilterte Debug-Suite. Je instabilem Test 5 getrennte Einzelläufe. `MarkdownLinkCheck.Tests`. `SecretScan` und `MarkdownLinkCheck` wie in `.githooks/pre-commit` (Zeilen 60/69, Aufruf nachgeprüft). Eine klare Regel legt fest, wann ein Ausfall als Abweichung gilt. | Abgedeckt |
| 3. Der CI-äquivalente Lauf (Pflicht-Jobs der PR-CI und Publish-Befehle der Build-Aktion) ist fehlerfrei, und die statische Analyse läuft mit unveränderter Ausnahmeliste. Befehle, Exit-Codes und Ergebnisse werden festgehalten. | E.1–E.10 bilden alle Gates aus `pr-staging-ci.yml` nach. Die Befehle wurden gegen die Workflow-Zeilen 86, 93, 95–100, 115–117, 143, 154, 157–160, 231–250 nachgeprüft. Gate 3 nutzt die `WarningsNotAsErrors`-Liste wörtlich aus Zeile 117. Publish wie in `build-and-package/action.yml`. Ablageort der Ergebnisse ist Paketmatrix (8), weil der Implementierer laut `AGENTS.md` §4 keinen Abnahmebericht schreibt. | Szenarien 7–10 und 15. Szenario 10: Der Diff der Workflow-Zeile 117 bleibt leer. Gate 4b (E.7) ist jetzt ausführbar und wurde nachgestellt (siehe Hinweise). | Abgedeckt |
| 4. Alle 13 Microsoft-Pakete stehen einheitlich auf derselben stabilen 11.0.x-Version. Die TFM-Matrix ist je Paket und je übriger direkter Abhängigkeit belegt, samt Entscheidung und Begründung. Für msTools ist die neueste verfügbare Version dokumentiert und verwendet. | Designentscheidungen: Festlegung der 13 Einträge (6 + 3 + 4, gegen die `.csproj` nachgezählt), Zielversion (≥ 11.0.1, nie 11.0.0, einheitlich), Umgang mit NU1510 samt Prüfer-Markierung im Handover, Bedarfskriterien (a)–(e), TFM-Nachweis über nuspec, NuGet-Cache und `project.assets.json`, msTools-Bezug über `gh release`. Ablauf A.3–A.8, Umsetzungsreihenfolge 3–5 und 12. Die Paketmatrix führt alle 42 direkten `PackageReference`-Einträge auf (nachgezählt) und zusätzlich ReportGenerator. | Umsetzungsreihenfolge 13, achtens (`dotnet list package`). Szenario 1. Szenario 13 (Rückfall, wenn die private Quelle nicht erreichbar ist). A.8 (kein `Microsoft.*` der Linie 10.0.x im aufgelösten Graphen). | Abgedeckt |
| 5. Die Lizenzprüfung aller neu eingeführten NuGet-Hauptversionen ist dokumentiert. | „Seiteneffekte und Risiken“: Microsoft 11.x, `msTools.Updater` 1.x (MIT), `msTools.Backup` 2.x (PolyForm Noncommercial, unverändert). Umsetzungsreihenfolge 12: Lizenz je Paket, für jede neue Hauptversion zusätzlich die Belege „Release-Build fehlerfrei“ und „CI-Skripte geprüft“. | Paketmatrix mit Lizenzspalte, danach `/license-check`. | Abgedeckt |
| 6. Das Ergebnis des Modellvergleichs ist dokumentiert. Entweder gibt es eine Migration (mit Backup-Eintrag und Alt-Backup-Regressionstest gegen echtes SQLite), oder ihr Fehlen ist begründet. Der Anwendungsstart mit Migrationsanwendung gelingt. | Ablauf C: Vergleich, Probe-Migration, Entfernen leerer Migrationen, `OptionalRestore*`-Einträge samt Standardwerten. Neu ist C.4, dritter Unterpunkt: SQLite-Tests für Unique-Index, Fremdschlüssel und Löschverhalten, Migrationstest über Bestandsdaten, Beibehalten der bisherigen Festlegung bei einer ungewollten Konventionsänderung. Ablauf D: Alt-Datenbank vor der Umstellung erzeugen, Start mit Alt- und mit fehlender Datenbank, keine `PendingModelChangesWarning`. Umsetzungsreihenfolge 2, 7 und 8. | Szenarien 2–6 und 5a. Bedingte Testklassen: Alt-Backup und Roundtrip, `{Tabelle}ConstraintTests_Net11` (Duplikat, fehlender Prinzipal, Löschfolge, jeweils mit Gegenprobe), `{Name}MigrationTests`. Die bestehenden Backup- und Constraint-Tests laufen gegen SQLite. | Abgedeckt |
| 7. Die Sicherheitshinweise des Paket-Audits sind gegenüber dem Ausgangszustand neu bewertet. | Umsetzungsreihenfolge 2 (Ausgangsaudit), E.3 mit `DOTNET_CLI_UI_LANGUAGE=en`, Paketmatrix (7). Regel für `System.IdentityModel.Tokens.Jwt` zusammen mit JwtBearer (einheitliche IdentityModel-Versionen). | Szenario 7: 6× „has no vulnerable packages“, kein Microsoft-Paket auf 11.0.0. | Abgedeckt |
| 8. Die CI stellt keine .NET-10-Laufzeit mehr bereit, die Browserinstallation nutzt den neuen Ausgabepfad, und der Abdeckungsbericht läuft allein mit .NET 11. | Umsetzungsreihenfolge 10 mit vollständiger Fundstellenliste. Nachgeprüft: 9 Setup-Schritte, Action-Beschreibung, 2 Playwright-Pfade, 2 ReportGenerator-Versionen, alle Zeilennummern stimmen. ReportGenerator auf 5.6.3 mit nativem `net11.0`-Asset und korrigierter Begründung. | Szenario 16 (Grep ohne Treffer). Szenario 8 (Installationsbefehl wörtlich aus den Workflows). Szenario 9 / E.7: Lauf wie in der CI, ohne Roll-Forward-Variable, Asset- und Laufzeitnachweis über `COREHOST_TRACE`. Nachgestellt: Exit 0, Trace zeigt `tools\net11.0\any\` und `Microsoft.NETCore.App\11.0.1\hostpolicy.dll`. | Abgedeckt |
| 9. README, Badge und Release Notes nennen .NET 11 als Laufzeit der Anwendung. | Umsetzungsreihenfolge 11. Fundstellen: README Zeilen 7 und 56, `docs/GUIDE_Installation.md` Zeilen 6 und 13, `docs/RELEASE_NOTES.md` EN/DE, repositoryweite Restsuche. Nachgeprüft: Außerhalb von `docs/features`, `docs/projects` und älteren Release-Notes-Einträgen gibt es keine weiteren `net10`/`.NET 10`-Fundstellen. `docs/help/` hat keine Treffer. | Szenario 1, fünftens. Restsuche. `MarkdownLinkCheck`-Lauf in Umsetzungsreihenfolge 13. | Abgedeckt |
| 10. Das fachliche Verhalten bleibt unverändert (Erwartete Wirkung, Scope-Ausschluss der Anforderung). | Scope-Ausschlüsse 4, 7 und 8. B.2 (nur Ersatz-APIs). C.4: Bei einer ungewollten Konventionsänderung wird die bisherige Festlegung beibehalten. Testanpassungen nur bei entfernter API in der Testinfrastruktur. | Die unveränderte, vollständig grüne Bestandssuite in beiden Lanes und im Debug-Volllauf, einschließlich des vollständigen E2E-Bestands. | Abgedeckt |
| 11. Ersatz-APIs für neue Veraltungs- und Analysatorwarnungen sind dokumentiert. Nichts wird unterdrückt, und die Ausnahmeliste wird nicht erweitert (Anforderung, „Warnungen“). | Ablauf B.1–B.4 und Scope-Ausschluss 7. Paketmatrix (3): Code, Fundstelle, Ersatz-API und Quelle je Warnung. Der Release-Build wird mit dem Ausgangswert verglichen (139 Warnungen). | Szenario 10, Gate 3 in E.4. | Abgedeckt |
| 12. Serilog wird nur angehoben, wenn der Build ohne Anhebung scheitert (Scope-Ausschluss der Anforderung). | Scope-Ausschluss 2, Ablauf A.7, Paketmatrix (5). | Szenarien 11 und 12. | Abgedeckt |
| 13. DoD `AGENTS.md` §7: Tests zu Unique-Indizes, Fremdschlüsseln und Löschverhalten laufen gegen echtes SQLite, nicht gegen EF InMemory (Anforderung: „falls betroffen“). | C.4, dritter Unterpunkt. Die Musterklassen gibt es tatsächlich, und sie nutzen echtes SQLite (siehe Hinweise). Die Gegenprobe ist Pflicht. | Bedingte Tests in der Tabelle „Neue Tests“, Szenarien 5 und 5a. Die bestehenden Constraint-Tests `ProgramRuleCursorUniquenessTests`, `SetupsSingleRowMigrationTests` und `PlaylistServiceTests_DeleteWithConflictResolution` müssen unverändert grün laufen. | Abgedeckt |

## Fehlende oder unvollständige Testanforderungen

Keine.

## E2E-Abdeckung

| Benutzerfluss / Akzeptanzkriterium | Geplanter E2E-Test | Status |
|------------------------------------|--------------------|--------|
| Alle bestehenden UI-Flows bleiben fachlich unverändert (Kriterien 2 und 10). | Der gesamte bestehende OsInterface-/E2E-Bestand (Playwright, rund 45 Dateien) läuft in E.9 (Release) und im ungefilterten Debug-Volllauf. | Abgedeckt |
| Admin-Flüsse, die die angehobenen msTools-Bibliotheken nutzen (Aktualisierungsseite, Backup-Upload und -Wiederherstellung) | Namentlich genannt: `UpdatesPageE2ETests` (`[OsInterface]`, läuft also in E.9) und `BackupUploadE2ETests`. Die Lane wird aus der TRX bestimmt. Fehlt eine Klasse in allen Lanes, gilt das als Abweichung. | Abgedeckt |
| Browserinstallation über den neuen Ausgabepfad (Kriterium 8) | E.8 mit dem wörtlich aus beiden Workflows übernommenen Befehl, danach die OsInterface-Lane (Szenario 8). | Abgedeckt |
| Die Hot-Reload-Ausnahme wirkt unter `net11.0` weiter (kein 404 auf `hot-reload-settings.json`). | Die 7 aus Schritt 1 betroffenen E2E-Tests im ungefilterten Debug-Lauf. | Abgedeckt |
| Die drei bekannt instabilen E2E-Tests | Je 5 getrennte Einzelläufe mit eigenem Filter. Die Filter passen zu den vollqualifizierten Namen. | Abgedeckt |
| Anwendungsstart mit Alt-Datenbank und ohne Datenbank (Kriterium 6) | Kein Benutzerfluss. Nachweis über Ablauf D: realer Start, Konsolenlog, `migrations list`. | Nicht erforderlich: Start- und Migrationsverhalten ist ohne UI-Interaktion beobachtbar. |
| Neue oder geänderte Benutzerflüsse | Keine. Die Begründung im Plan ist nachvollziehbar: Der Schritt bringt keinen neuen Fluss, und der Bestand ist der primäre Funktionsnachweis. | Nicht erforderlich: keine UI-Änderung |
| CI-Definitionen, Publish, README, Badge, Release Notes (Kriterien 3, 8, 9) | – | Nicht erforderlich: keine UI, Nachweis über lokale Befehle und Grep |
| Bedingter Migrationszweig (Constraint- und Löschverhalten) | – | Nicht erforderlich: Datenbankverhalten, Nachweis über SQLite-Tests auf Service- und Datenebene |
| Dialoge, Overlays, Panels (geometrische Assertions) | – | Nicht erforderlich: keine neuen Dialoge |
| Externe Protokollschnittstellen (z. B. MCP) | – | Nicht erforderlich: nicht betroffen |

## Fehlende oder unvollständige Planbestandteile

Keine.

## Hinweise

### Nachprüfung der drei Pflichtlücken aus der Vorrunde

1. **Nachweis für den Abdeckungsbericht (E.7 / Szenario 9): geschlossen und nachgestellt.**
   - ReportGenerator 5.6.3 wurde mit dem SDK 11.0.101 aus der Repository-Wurzel in einen Scratch-`--tool-path`
     installiert. Assets: `tools/net8.0`, `net9.0`, `net10.0`, `net11.0`.
   - Der Lauf erfolgte ohne `DOTNET_ROLL_FORWARD*` und mit `COREHOST_TRACE=1` und `COREHOST_TRACEFILE` gegen
     eine vorhandene Cobertura-Datei. Ergebnis: Exit 0, `Summary.txt` mit „Line coverage: 94.3%“.
   - Der Trace enthält alle drei geplanten Belegzeilen:
     - (i) `The managed DLL bound to this executable is: '.store\dotnet-reportgenerator-globaltool\5.6.3\…\tools\net11.0\any\ReportGenerator.dll'`
     - (ii) `Chose FX version [C:\Program Files\dotnet\shared\Microsoft.NETCore.App\11.0.1]`
     - (iii) `Loaded library from C:\Program Files\dotnet\shared\Microsoft.NETCore.App\11.0.1\hostpolicy.dll`
   - Die `ReportGenerator.runtimeconfig.json` unter `tools\net11.0\any\` nennt `"tfm": "net11.0"` und
     `Microsoft.NETCore.App` `11.0.0`. Unter `tools\net10.0\any\` stehen `net10.0` und `10.0.0`. Die Gegenprobe
     greift damit wie geplant.
   - Die Begründung in E.7.4 stimmt: Mit `DOTNET_ROLL_FORWARD=Disable` endet der Lauf mit Exit 150 („You must
     install or update .NET … Framework: 'Microsoft.NETCore.App', version '11.0.0'“).
   - Der Nachweis ist damit ausführbar und unterscheidet zwischen den Assets.
2. **Begründung der ReportGenerator-Anhebung: geschlossen.**
   - Nachgesehen in der lokal global installierten 5.5.11: Deren `tools/net10.0/any/ReportGenerator.runtimeconfig.json`
     enthält `"rollForwardOnNoCandidateFx": 2`. Die neue Begründung („keine Lauffähigkeitsfrage, natives
     Asset statt Roll-Forward über die Hauptversion“) stimmt also.
   - Konfigurationsänderungen, Risiken, Release-Notes-Zeile und Umsetzungsreihenfolge 12 verweisen
     einheitlich auf die korrigierte Begründung.
   - Die alte Behauptung („5.5.11 liefe nicht“, „kein Roll-Forward-Schalter“) kommt im Plan nicht mehr vor.
3. **SQLite-Tests im bedingten Migrationszweig: geschlossen.**
   - Geplant sind: Ablauf C.4 (dritter Unterpunkt), vier bedingte Testarten in „Neue Tests“ (Unique-Index,
     Fremdschlüssel, Löschverhalten, Migration über Bestandsdaten), die Szenarien 5 und 5a, Umsetzungsreihenfolge 7
     und „Neue Klassen“.
   - Die genannten Muster gibt es tatsächlich, und sie arbeiten gegen echtes SQLite:
     - `SetupsSingleRowMigrationTests` (`IMigrator.MigrateAsync`, `ExecuteSqlRawAsync`)
     - `ProgramRuleCursorUniquenessTests` mit `ProgramScheduleTestDb` (`UseSqlite`, `DbUpdateException`)
     - `PairingTestDb` und `PlaylistServiceTestBase` (`UseSqlite`)
     - `PlaylistServiceTests_DeleteWithConflictResolution`
   - Die Gegenprobe nach `AGENTS.md` §4 ist für jeden dieser Tests verlangt.

### Übernommene Hinweise der Vorrunde

Alle übernommen:

- Laufnachweise dauerhaft in Paketmatrix (8)
- Bearbeiter-Commit auf dem Projekt-Branch über einen temporären Worktree. Der Projekt-Branch ist derzeit in
  keinem Worktree ausgecheckt, `git worktree add` ist also möglich.
- `includedFrameworks` ≥ 11.0.1 in E.10
- Markierung per NU1510 entfernter Einträge im Handover
- namentliche msTools-Belegklassen

### Weitere Nachprüfungen ohne Befund

- Zeilenangaben der CI-Fundstellen:
  - `pr-staging-ci.yml`: 75–83, 129–137, 214–222, 157 und 231
  - `staging-ci.yml`: 69–77, 109–117, 191–199, 136 und 208
  - `release.yml`: 36–44
  - `security-scan.yml`: 29–37
  - `build-and-package/action.yml`: 3 und 23–31
- Parameter von `Retry-FlakyTests.ps1` und `Analyze-FlakyTestResults.ps1` sowie die TRX-Namen stimmen mit den
  Workflows überein.
- Die Zeilen der `.csproj` stimmen:
  - `VideoWebPlayer.csproj`: 3, 24, 30–56, 72–73
  - `VideoWebPlayer.Tests.csproj`: 3, 12–24, Kommentar Zeile 13
- Der Schlüssel `ConnectionStrings:DefaultConnection` für Ablauf D stimmt, und `MigrateDatabase` ist die
  einzige Migrationsstelle (`Program.cs:47`).
- Für die Übergabepunkte (a)–(c) zur Hot-Reload-Ausnahme aus Schritt 1 ist eine Bewertung und Dokumentation
  geplant (Umsetzungsreihenfolge 9). Kleine Ergänzung dazu siehe unten, Punkt 6.

### Empfehlungen zur Nachschärfung (nicht blockierend)

1. **Wortlaut zum Roll-Forward präzisieren.**
   - In E.7.3 steht: „rollt laut Standardregel `Minor` auf den neuesten installierten Patch“. Das ist
     ungenau.
   - Auch das `net11.0`-Asset von 5.6.3 enthält `"rollForwardOnNoCandidateFx": 2`. Der Trace zeigt deshalb
     `version_compatibility_range=major` und danach `Applying patch roll forward from [11.0.1]`.
   - Am Beweis ändert das nichts: Asset-Pfad und gewählte Laufzeit 11.0.1 sind eindeutig.
   - Die Designentscheidung, die „wörtlich“ in Paketmatrix und Release Notes übernommen werden soll, sagt
     „ohne Umweg über Roll-Forward“. Genauer wäre „ohne Roll-Forward über die Hauptversion“, denn der
     Patch-Roll-Forward 11.0.0 → 11.0.1 findet statt.
   - Planungsinterne Einschübe wie „(vom Plan-Prüfer nachgestellt)“ gehören nicht in die Release Notes.
2. **Veraltete Testergebnisse im Ausgabeordner.**
   - Unter `VideoWebPlayer.Tests/TestResults/` liegen aus früheren `net10.0`-Läufen (Bestandsaufnahme,
     Schritt 1) drei `coverage.cobertura.xml` und acht TRX-Dateien.
   - Der Glob `**/coverage.cobertura.xml` in E.7 würde sie in den Abdeckungsbericht einmischen.
     `Analyze-FlakyTestResults.ps1 -Path VideoWebPlayer.Tests/TestResults` (E.9) würde auch die alten TRX
     auswerten.
   - In der CI gibt es das nicht, weil jeder Lauf frisch auscheckt.
   - Empfehlung: E.6 und E.9 mit `--results-directory` auf ein frisches Verzeichnis ausführen und
     `-reports:`, `-PrimaryTrx` und `-Path` darauf richten, oder die Abweichung dokumentieren. Fremde Dateien
     nicht löschen (`AGENTS.md` §8).
3. **Ausgabeordner des Abdeckungsberichts.** `coverage-report/` in der Repository-Wurzel ist nicht per
   `.gitignore` ausgeschlossen. Nach E.7 entsteht ein untracked Ordner, der nicht committet werden darf.
   Besser ist ein `-targetdir` im Scratch-Verzeichnis, oder die eigene Ausgabe wird danach aufgeräumt.
4. **Bedingter Zweig C.4, Konsistenz.**
   - Die Alternative „bisherige Festlegung im Modell (`OnModelCreating`) beibehalten“ ändert
     `ApplicationDbContext` bzw. dessen Entitätskonfiguration.
   - Der Abschnitt „Änderungen an bestehenden Klassen“ nennt aber nur zwei Fälle. Er sollte diesen dritten,
     bedingten Fall aufführen.
   - Szenario 5a lässt „Migration bleibt (fachlich gewollt)“ zu. Die Anforderung schließt fachliche
     Verhaltensänderungen jedoch aus. Eine durch Konvention geänderte Index-, Fremdschlüssel- oder Löschregel
     sollte deshalb nur nach Bestätigung durch den Anwender bestehen bleiben. Standard ist, die bisherige
     Festlegung beizubehalten.
5. **Liste der msTools-Belegklassen.**
   - Der Plan nennt die Klassen „die die Bibliotheken direkt verwenden“. Die Liste ist aber nicht
     vollständig. `using msTools.*` haben zusätzlich:
     - `UpdateAdminServiceTests`, `UpdateBackupCoordinatorTests`, `UpdateBackupEventBinderTests`
     - `VideoWebPlayerUpdateBackupServiceTests`
     - `UpdatesControllerAuthorizationTests`, `UpdatesControllerInstallApiTests`
     - `RestoreInProgressMiddlewareTests`, `VideoWebPlayerAutomaticBackupRunnerTests`
     - über den Helfer `BackupUploadSessionServiceTestSupport` auch `BackupUploadSessionServiceTests_*`
   - Umgekehrt haben `VideoWebPlayerBackupDataTests*` kein `using msTools.Backup`. Sie prüfen
     `VideoWebPlayerBackupData : IBackupData` und damit msTools.Backup nur indirekt.
   - Alle laufen ohnehin in der vollen Suite, es geht nur um die Genauigkeit der Paketmatrix (9).
6. **Hot-Reload-Bewertung (c).** Die Übergabe aus Schritt 1 verlangt, den `dotnet watch`-Opt-in „über
   `--property:` und Umgebungsvariable“ nachzustellen. Umsetzungsreihenfolge 9 nennt nur `--property:`.
7. **Mischstand bei transitiven `System.*`-Paketen.**
   - A.8 und Bedarfskriterium (e) prüfen nur `Microsoft.*`-Pakete der Linie 10.0.x.
   - Im aktuellen Graphen stehen auch `System.Management`/`System.CodeDom` `10.0.11` (über
     `msTools.Updater 0.11.0-rc.6`) und, im Testprojekt, `System.Diagnostics.EventLog` `10.0.16`.
   - Empfehlung: Die Prüfung in A.8 auf `System.*`-Pakete der 10.0.x-Linie ausweiten. Bleibt ein Rest, wird
     er wie bei `Microsoft.*` begründet.
