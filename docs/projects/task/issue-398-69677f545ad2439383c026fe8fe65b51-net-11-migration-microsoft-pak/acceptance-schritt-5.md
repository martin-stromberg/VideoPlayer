# Abnahmeprüfung – Entwicklungsschritt 5

Prüfer: unabhängiger frischer Lauf (Devin, subagent), ohne Kontext des Implementierers und ohne
Kontext des ersten Prüflaufs. Geprüfter Endstand: Branch
`task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-5-breaking-changes`,
HEAD `57a173d` („feat: ASP.NET-Core-11-Verhalten absichern", 2026-12-18 03:20). Keine Korrekturen am
Code, keine Commits, kein Staging, kein Branchwechsel durch diesen Prüfer.

## Ergebnis

**Status:** Anforderung vollständig erfüllt

## Abweichungen

Keine.

## Hinweise

### Vorgehen

Ein erster unabhängiger Prüfer hatte umfangreiche Artefakte unter `artifacts/acceptance-schritt5/`
hinterlassen, aber keinen Abschlussbericht geschrieben. Diese Artefakte wurden nicht blind
übernommen, sondern forensisch auf Konsistenz mit dem Endstand geprüft; die entscheidenden Nachweise
wurden zusätzlich vollständig selbst wiederholt (Ergebnisse unter
`artifacts/acceptance-schritt5-verify/`).

### Eigene Prüfungen und Kennzahlen (alle gegen HEAD `57a173d`)

| Nachweis | Ergebnis |
|---|---|
| `dotnet build VideoPlayer.sln -c Debug` (eigen) | Exit 0, 0 Fehler (`build-debug.log/.exit`) |
| `dotnet build VideoPlayer.sln -c Release` (eigen) | Exit 0, 0 Fehler (`build-release.log/.exit`) |
| Volle ungefilterte Testsuite `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` (eigen, TRX unter `artifacts/acceptance-schritt5-verify/trx/`) | Exit 0, **3068/3070 bestanden, 0 Fehler, 2 übersprungen**, Dauer 7 min 53 s |
| Gezielte Lane (eigen): `AntiforgerySsrHttpTests`, `IdentityEndpointAntiforgeryHttpTests` (beide Teile), `AuthenticationAuthorizationHttpTests`, `HostHeaderHttpTests`, `MediaUpdateHubTests_Authorization`, `AdminIndexAuthenticationStateTests`, `AccountRegisterPageE2ETests`, `IdentityRevalidatingAuthenticationStateProviderTests` | Exit 0, **27/27 grün** |
| Eigene Mutationsprobe: `.WithMetadata(new RequireAntiforgeryTokenAttribute())` am Endpunkt `/Account/LoginProcess` durch `.DisableAntiforgery()` ersetzt | Der Test `IdentityEndpointAntiforgeryHttpTests.LoginProcess_WithoutToken_Returns400AndIssuesNoAuthCookie` **schlägt fehl** (1/8 fehlgeschlagen, Exit 1) — die Absicherung ist also tatsächlich testbewehrt |
| Byteidentische Rücksetzung der Mutation | sha256 der Produktivdatei nach Rücksetzung identisch zum vorher protokollierten Hash (`d09e26e5…`, `pre-mutation.sha256`, `sha256sum -c` → OK); `git status` anschließend sauber |

Die beiden Übersprungenen in der Vollsuite sind begründet und nicht durch diesen Schritt entstanden:
`Run_OnUnix_SetsExecutableBit` ist ein reiner Unix-Test (Windows-Lauf) und
`PairedDevice_ReportsProgressForMovieWithoutCollection_ContinueWatchingListStillLoads` trägt einen
bereits im Basisbranch vorhandenen, dokumentierten `Skip` zu einem älteren Befund (500er in
`api/continue-watching` bei Film ohne Filmsammlung); die Datei ist im Schritt-Diff unverändert.
Kein Test wurde in diesem Schritt deaktiviert oder abgeschwächt. Die im Plan genannten bekannt
instabilen Tests (Off-Air-Bild, Live-TV-Clipblock, Sendeplan-Clipfüllblock) fielen in meinem Lauf
nicht aus — keine Wiederholung nötig.

### Forensische Bewertung der Artefakte des ersten Prüfers

Die Artefakte sind konsistent und glaubwürdig zum Endstand:

- Zeitliche Konsistenz: Alle Artefakte (03:23–04:29) sind jünger als der letzte Commit (03:20) —
  sie beziehen sich auf den Endstand inklusive der BL0013-Nachbesserung (`AdminIndexAuthenticationStateTests`
  ist in `full-suite.trx` enthalten, 3 Treffer).
- `full-suite.trx` enthält exakt 3068× `outcome="Passed"`, 0× `Failed` — identisch zu meiner eigenen
  Wiederholung (3068 Passed). Gleiches gilt für die gezielte Lane (27/27 in beiden Läufen).
- `pre-mutation.sha256` des ersten Prüfers stimmt mit den aktuellen Dateihashes der beiden mutierten
  Produktivdateien überein (`sha256sum` geprüft) — seine Mutationen wurden byteidentisch zurückgesetzt.
- Seine Mutationsdiffs/`-logs` zeigen das erwartete Bild: Antiforgery-Mutation → 1 Testfehler,
  AdminIndex-Mutation (Entfernen von `OnParametersSetAsync`) → 1 Testfehler
  (`AuthenticationState_AfterFailedSecurityStampRevalidation_HidesAdminDashboard`). Exit-Codes 1 sind
  hier das *erwartete* Ergebnis einer erfolgreichen Mutationsprobe, kein Mangel.
- `ef-model.log`: „No changes have been made to the model since the last migration" — konsistent mit
  der inhaltlichen Prüfung: Die Schritt-5-Änderungen (Antiforgery, BL0008-Formularmuster) ändern das
  Datenmodell nicht; eine Migration samt Backup-Eintrag ist daher zu Recht nicht entstanden.
- `static-analysis.log` (Exit 0): ausschließlich die inventarisierten Bestands-IDs
  (`CS8601/8602/8603/8604/8618/8620/0436/0414`); **keine** `BL0008`-, `BL0012`-, `BL0013`-, `BL0016`-
  oder `CS0618`-Diagnose. Stichprobe selbst verifiziert: kein `BL0008`/`BL0013`/`ME04`/`ME08`/`AC03`-Eintrag
  im Log, und in `.github/workflows/pr-staging-ci.yml` ist die `BL0008`-Ausnahme aus der
  `WarningsNotAsErrors`-Liste entfernt (Liste wurde nicht erweitert, sondern verkürzt).
- `security-scan.log` (Exit 0): keine anfälligen Pakete in allen Projekten. `format.exit` 0 (Log leer,
  bei `dotnet format`-Verify ohne Befund erwartbar — als schwächerer Beleg vermerkt, aber durch den
  eigenen fehlerfreien Build und die grüne Suite gestützt). Release-Lane `test-regular-release.log`:
  2613/2613 grün in Release; Coverage-Report: **94,5 % Zeilenabdeckung** (Schwelle 70 %).
- Einschränkung: Die `coverage-report`-Generierung weist fehlende generierte Regex-Dateien aus
  (Hinweis im Log), was die Prozentzahl geringfügig verzerren kann; angesichts 94,5 % vs. Schwelle 70 %
  ohne Belang.

### Fachliche Stichproben (selbst geprüft)

- **Diff** (`basisbranch...HEAD`): 34 Dateien, ausschließlich erwartete Bereiche — Produktivcode
  nur `IdentityComponentsEndpointRouteBuilderExtensions.cs`, zwölf Account-Razor-Seiten plus
  `LoginForm.razor`, Workflow-Ausnahmeliste, Release Notes, Belegdokument, Handover; dazu neue
  Testdateien und Testhelfer (`KestrelHttpTestHost` mit echtem Kestrel auf Loopback-Port 0 und
  echter SQLite-Datenbank, `HtmlFormFields`). Keine EF-Migrationsdateien, keine Änderung an der
  Backup-Datenstruktur — konsistent mit „keine Modelländerung".
- **Antiforgery-Blöcke**: Alle fünf Identity-POST-Endpunkte (`PerformExternalLogin`, `LoginProcess`,
  `Logout`, `Manage/LinkExternalLogin`, `Manage/DownloadPersonalData`) tragen
  `RequireAntiforgeryTokenAttribute`; kein `DisableAntiforgery` mehr im Produktivcode; `UseAntiforgery()`
  steht in der Pipeline; `LoginForm.razor` sendet `<AntiforgeryToken />`; `DownloadPersonalData` bindet
  `__RequestVerificationToken` per `[FromForm]`. Die Release-Notes-Behauptungen sind damit wahr.
- **Serverseitige Berechtigungen**: `MediaUpdateHub` ist per `RequireAuthorization` mit
  JwtBearer-Schema abgesichert; die Tests weisen nicht angemeldete Zugriffe mit echten HTTP-Statuscodes
  ab (401 mit `application/problem+json` auf `/api/items`, Login-Challenge auf Admin-Endpunkte,
  403 für bestätigte Nicht-Admin-Benutzer, 401 auf SignalR-negotiate ohne/mit ungültigem Token).
  `AdminIndex.razor` liest den Authentication-State in `OnInitializedAsync` **und**
  `OnParametersSetAsync` erneut — die BL0013-Revalidierungslücke ist geschlossen und per bUnit-Test
  belegt (eigene Mutationsprobe des ersten Prüfers dazu plausibel, siehe oben).
- **Matrixstichproben**: AC03 (Antiforgery-Middleware/SSR) — durch eigene Mutation und gezielte Tests
  verifiziert; ME04/ME08 — `LocalConfigurationExtensions.cs` setzt keinen `OnLoadException`-Callback
  (selbst nachvollzogen), Produktivstartnachweise vorhanden; BL0008 — alle 13 Account-Seiten nutzen
  `Input = default!` + `Input ??= new()` (selbst gezählt), Ausnahme aus der CI-Liste entfernt;
  BL0013 — Revalidierungstests 3/3 plus bUnit-UI-Test vorhanden und in meiner Vollsuite grün.
- **Breaking-Change-Dokumentation**: `aspnet-core-11-verhalten-schritt-5.md` wertet 31 Breaking
  Changes (AC01–AC22, ME01–ME09) je mit betroffen ja/nein, Befund und Maßnahme aus — das
  Abnahmekriterium „je Breaking Change dokumentiert" ist erfüllt; verbleibende Veraltet-Hinweise sind
  behoben (keine CS0618/BL-Diagnosen mehr).
- **Nebenbefund `pairing-bootstrap-devices-page.png`**, nachträglich korrigiert am 2026-12-18 nach
  post-hoc-Hinweis des ersten Prüflaufs: Der bestehende Test `PairingBootstrapE2ETests.cs` schreibt
  über einen hart kodierten Pfad in `VideoWebPlayer.Tests/TestResults/`, und Testläufe schreiben die
  Datei tatsächlich erneut. Die ursprüngliche Aussage in diesem Bericht, der Rewrite sei byteidentisch
  zu einem committeten Stand, war falsch: Die Datei ist über `.gitignore` ignoriert und gar nicht
  versioniert; `git status` zeigt sie deshalb unabhängig vom Inhalt nicht an. Beobachtete Größen
  zwischen zwei Läufen (145264 → 145484 Bytes) zeigen zudem, dass die Screenshots nicht byteidentisch
  sind. Für das versionierte Repository entsteht dennoch kein Diff und keine Produktabweichung; der
  Befund ist als unerwünschter Test-Artefakt-Seiteneffekt transparent, aber für diese Abnahme
  fachlich folgenlos.
- **Release Notes**: deutsch und englisch, zutreffend (alle fünf Endpunkte, kein `DisableAntiforgery`,
  Token im Login-Formular — alles im Code verifiziert), aus Anwendersicht formuliert.

### Nachträgliche Dokumentationskorrekturen (2026-12-18)

Nach Abschluss und Merge meldete der zuerst gestartete, zeitweise hängengebliebene Prüflauf zwei
Dokumentationsfehler post-hoc zurück. Sie wurden geprüft und sind hiermit korrigiert:

1. Die Matrixeinordnung von AC11 war fälschlich `Ja`. Die im offiziellen AC11-Artikel konkret
   aufgeführten entfernten APIs kommen im Produktiv- und Testcode nicht vor; die Zeile ist jetzt
   korrekt als `Nein` geführt. Die vorgenommene `EditContext.Validate()`-Modernisierung bleibt
   sinnvoll, ist aber kein AC11-Befund. Diese Korrektur ändert nichts am Produktivverhalten und
   nichts an den ausgeführten Tests.
2. Die PNG-Begründung in diesem Bericht war objektiv falsch und ist oben im Nebenbefund korrigiert.

Beide Punkte sind reine Dokumentations-/Begründungsfehler. Sie verändern die fachlichen Nachweise
(Builds, 3068/3070-Suite, gezielte Lanes, Mutationsproben, Release-Lane und Coverage) nicht; der
Abnahmestatus bleibt daher **Anforderung vollständig erfüllt**.

### Einschränkungen dieser Prüfung

- CI-Läufe auf den Linux-Runnern sind per Auftrag nicht Teil dieser Abnahme (entstehen erst mit dem
  PR des Projekt-Branches nach `staging`); die Pflichtjobs wurden lokal nachgestellt.
- Der positive End-to-End-Fluss der externen Provider-Endpunkte (`PerformExternalLogin`,
  `LinkExternalLogin`) ist nicht testbar, weil kein externer Authentication-Provider registriert ist —
  im Belegdokument nachvollziehbar begründet; die Negative-Pfade (400 ohne Token) sind belegt.
- Die Debug-/Release-Builds des ersten Prüfers (jeweils `-t:Rebuild`, Exit 0) habe ich zusätzlich durch
  eigene inkrementelle Builds verifiziert (beide Exit 0, 0 Fehler); einen eigenen vollständigen
  `-t:Rebuild`-Lauf habe ich nicht wiederholt, da die frischen Rebuild-Logs des Erstprüfers eindeutig
  sind (105 KB Build-Output aller Projekte, Summary 0 Fehler, zeitlich nach dem Endstand-Commit).
- Der fremde untracked Ordner `docs/features/task/…-schritt-1-sdk-festlegen/` wurde nicht gelesen,
  nicht verändert und nicht committet.
