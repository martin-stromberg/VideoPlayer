# Test-Ergebnisse

Unabhängige Testdokumentation, alle Nachweise am 2026-12-18 gegen den aktuellen Endstand des Branches
`task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-5-breaking-changes`
selbst ausgeführt (kein implementierungsseitiger Bericht übernommen).

## Ergebnis

**Status:** Keine Fehler

## Ausgeführte Kommandos

| # | Kommando | Ergebnis |
|---|----------|----------|
| 1 | `dotnet build VideoPlayer.sln -c Debug --no-incremental` | 0 Fehler, 127 Warnungen; frische DLLs (02:38), kein Leerlauf — vollständige Compilerdiagnosen im Log. Keine `CS0618`/`BL0008`/`BL0012`/`BL0013`/`BL0016`-Befunde. Log: `artifacts/test-schritt5/build-debug.log` |
| 2 | `dotnet build VideoPlayer.sln -c Release --no-incremental` | 0 Fehler, 127 Warnungen; frische DLLs (02:39). Keine `CS0618`/`BL0008`/`BL0012`/`BL0013`/`BL0016`-Befunde. Log: `artifacts/test-schritt5/build-release.log` |
| 3 | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --results-directory artifacts/test-schritt5/full-tests` (ungefiltert, Debug) | 3070 gesamt, 3068 bestanden, 0 fehlgeschlagen, 2 übersprungen, 6,79 min. TRX: `artifacts/test-schritt5/full-tests/test-results-full.trx` |
| 4 | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj -c Release --filter "Category!=E2E&Category!=OsInterface" --collect:"XPlat Code Coverage" --results-directory artifacts/test-schritt5/regular` | 2613 gesamt, 2613 bestanden, 0 fehlgeschlagen, 0 übersprungen, 1,49 min |
| 5 | `reportgenerator -reports:artifacts/test-schritt5/regular/**/coverage.cobertura.xml -targetdir:artifacts/test-schritt5/coverage-report -reporttypes:TextSummary` | Line Coverage **94,5 %** (168058/177712), Schwellenwert 70 % erfüllt; Branch 56,7 % |
| 6 | `dotnet test … --no-build --filter "FullyQualifiedName~AccountRegisterPageE2ETests|…AuthenticationAuthorizationHttpTests|…AntiforgerySsrHttpTests|…IdentityEndpointAntiforgeryHttpTests|…MediaUpdateHubTests_Authorization|…HostHeaderHttpTests"` | 23/23 bestanden, 16,5 s. TRX: `artifacts/test-schritt5/targeted-e2e/test-results-targeted.trx` |

Hinweis zur Build-Frische: Ein erster Probe-Build war nach 6 s ein Leerlauf; die gemeldeten Builds wurden deshalb
mit `--no-incremental` erzwungen. Beide Logs enthalten die vollständige Warnungsausgabe aller Projekte, und die
Ziel-DLLs tragen frische Zeitstempel der Laufzeit. Die 127 Warnungen je Konfiguration sind Bestandswarnungen
(überwiegend Nullable `CS86xx`, `CS0436`, `CS0414`); keine davon ist eine der schritt-relevanten Diagnosen
`CS0618`, `BL0008`, `BL0012`, `BL0013`, `BL0016` (gezielt in beiden Logs vergeblich gesucht).

## Fehlgeschlagene Tests

Keine. Vollsuite: 0 fehlgeschlagene Tests; daher gab es auch keinen Flake-Wiederholungsbedarf. Kein Test wurde
deaktiviert oder abgeschwächt.

### Übersprungene Tests (Vollsuite, wahrheitsgemäß)

| Test | Skip-Grund (aus dem Testcode/TRX) |
|------|-----------------------------------|
| `DevicePlaylistE2ETests_Playback.PairedDevice_ReportsProgressForMovieWithoutCollection_ContinueWatchingListStillLoads` | Bereits im Code begründeter Skip: bekannter Bestandsbefund „api/continue-watching antwortet mit 500, wenn ein Film zu keiner Filmsammlung gehört"; wird laut Auftrag in diesem Schritt nicht behoben. |
| `Services.FfmpegToolDownloadServiceTests_Install.Run_OnUnix_SetsExecutableBit` | Plattformskip: Unix-Dateirechte nur unter Unix prüfbar; Lauf erfolgte unter Windows. |

### Nebenbefunde des Laufs (keine Testfehler)

- Die Vollsuite-Konsole enthält wiederholte `TempDirectoryCleanup`-Warnungen (temporäre SQLite-Dateien nach 5
  Versuchen nicht löschbar, weil noch geöffnet). Alle betroffenen Tests selbst sind bestanden; es handelt sich um
  ein Aufräum-/Timingproblem der E2E-Fixtures unter Windows, nicht um fachliche Fehler.
- Das geschützte Verzeichnis `VideoWebPlayer.Tests/TestResults` wurde von mir weder als Ausgabeverzeichnis
  verwendet noch bereinigt. Unvermeidlich hat der Testcode selbst (`PairingBootstrapE2ETests.cs:131`, hart
  codierter Screenshot-Pfad) die dort bereits vorhandene Datei `pairing-bootstrap-devices-page.png` beim
  ungefilterten Pflichtlauf um 02:40 neu geschrieben. Das ist Verhalten des bestehenden Testcodes, keine
  gezielte Veränderung des Verzeichnisses; alle von mir vergebenen Ergebnisverzeichnisse liegen unter
  `artifacts/test-schritt5`.

## E2E-Abdeckung

| Szenario | Test / Testklasse | Ergebnis |
|----------|-------------------|----------|
| Nicht angemeldeter `GET /api/items` — exakt 401, `application/problem+json; charset=utf-8`, ProblemDetails-Felder, dynamische traceId | `AuthenticationAuthorizationHttpTests.ItemsWithoutAuthorization_ReturnsProblemDetails401` | Bestanden (Vollsuite und gezielt) |
| Cookie-loser `GET /admin/backups/api/upload/{guid}` — exakt 401, leerer Body, absolute Loopback-`Location` `/Account/Login` mit exakt kodiertem ReturnUrl | `AuthenticationAuthorizationHttpTests.AdminUploadWithoutCookie_ReturnsLoginChallenge` | Bestanden (Vollsuite und gezielt) |
| Login bestätigter Nicht-Admin (`POST /Account/LoginProcess` → exakt 302, `Location: /`, Cookie `VideoWebPlayer.Auth`) und Folgezugriff → exakt 403, leerer Body, `/Account/AccessDenied`-Location | `AuthenticationAuthorizationHttpTests.ConfirmedNonAdminLogin_FollowupAdminUpload_Returns403Challenge` | Bestanden (Vollsuite und gezielt) |
| Bearer-401 an weiterem Controller-Endpunkt | `AuthenticationAuthorizationHttpTests.FavoritesWithoutAuthorization_Returns401FromControllerRoute` | Bestanden (Vollsuite und gezielt) |
| Registrierung mit gültigen Daten (`/Account/Register`, RegisterConfirmation-Hinweistext und Linktext, Bounding-Prüfung) | `AccountRegisterPageE2ETests.RegisterValidData_ShowsConfirmationAndLink` | Bestanden (Vollsuite und gezielt) |
| Registrierung mit nicht übereinstimmenden Passwörtern (bleibt auf Register, Validierung sichtbar, kein Benutzer angelegt) | `AccountRegisterPageE2ETests.RegisterMismatchedPasswords_ShowsValidationAndNoUser` | Bestanden (Vollsuite und gezielt) |
| Antiforgery-SSR-Verträge (Register-POST ohne Token 400, mit Token Redirect + Benutzer, Cross-Site-Header) | `AntiforgerySsrHttpTests` (3 Tests) | Bestanden (Vollsuite und gezielt) |
| Identity-Endpunkt-Antiforgery (LoginProcess/Logout/DownloadPersonalData ohne und mit Token) | `IdentityEndpointAntiforgeryHttpTests` + `_TokenContracts` (10 Tests) | Bestanden (Vollsuite und gezielt) |
| SignalR-/WebSocket-Auth (Negotiate ohne/ungültigem Token 401, mit JWT 200, WebSocket-Handshake) | `MediaUpdateHubTests_Authorization` (4 Tests) | Bestanden (Vollsuite und gezielt) |
| Host-Header-Verträge (leerer/malformed Host → 400) | `HostHeaderHttpTests` (2 Tests) | Bestanden (Vollsuite und gezielt) |

Verortung in der Vollsuite: Alle genannten Klassen sind in der ungefilterten Vollsuite (3068 Bestandenen)
enthalten und dort einzeln als bestanden protokolliert; der gezielte Lauf (23/23) wiederholt sie isoliert.

## Reale End-to-End-Abnahme

Die geplanten Szenarien wurden real ausgeführt: Jede genannte Testklasse startet die Anwendung tatsächlich über
Loopback-Kestrel mit temporärer SQLite-Datei und zufälligem Port (kein TestServer, keine Mocks bei den
HTTP-Verträgen), die UI-Szenarien zusätzlich mit echtem Chromium über Playwright. Auslöser sind reale
HTTP-Requests bzw. reale Browser-Eingaben; die Wirkung wird an echten HTTP-Antworten bzw. am gerenderten DOM und
Screenshots geprüft. Ich habe diese Läufe selbst ausgelöst und die Ergebnisse/TRX eigenständig ausgewertet.

| Szenario (Akzeptanzszenarien 2/3 und UI-Abnahme aus plan.md) | Durchgeführt über | Ergebnis |
|----------|-------------------|----------|
| Happy Path Registrierung: `/Account/Register` im Chromium öffnen, `#Input_Email`/`#Input_Password`/`#Input_ConfirmPassword` mit gültigen eindeutigen Werten füllen, `Register` klicken → Redirect auf RegisterConfirmation mit Hinweis „This app does not currently have a real email sender registered" und Link „Click here to confirm your account" | Realer Loopback-Kestrel + Chromium, temporäre SQLite (`AccountRegisterPageE2ETests`) | Bestanden |
| Negativfall Registrierung: nicht übereinstimmende Passwörter → bleibt auf `/Account/Register`, Feldvalidierung „The password and confirmation password do not match." sichtbar, kein Benutzer in der Datenbank | Realer Loopback-Kestrel + Chromium, frische temporäre SQLite | Bestanden |
| Nicht angemeldeter API-Zugriff `GET /api/items` → exakt 401 mit ProblemDetails-Vertrag | Realer Loopback-Kestrel, HttpClient ohne Redirect-Follow | Bestanden |
| Nicht angemeldeter Admin-Zugriff `GET /admin/backups/api/upload/{guid}` → exakt 401, leerer Body, Login-Challenge | Realer Loopback-Kestrel | Bestanden |
| Nicht-Admin mit gültiger Cookie-Sitzung → Admin-Upload exakt 403, AccessDenied-Challenge | Realer Loopback-Kestrel, CookieContainer mit echtem Login über `POST /Account/LoginProcess` | Bestanden |
| Antiforgery-/Host-Header-/SignalR-Verträge (serverseitige Durchsetzung) | Realer Loopback-Kestrel inkl. echtem WebSocket-Handshake | Bestanden |

Nicht durchgeführte Szenarien: keine. Akzeptanzszenario 1 (Breaking-Change-Bewertung/Projektbeleg), 4
(Auth-Revalidierungs-UI), 5 (EF-Modellprüfung) und 6 (CI-Nachweise) sind keine Laufzeit-UI-/HTTP-Szenarien und
der Implementierung/Belegprüfung zugeordnet; die Laufzeit-relevanten Akzeptanzszenarien 2 und 3 sowie beide
UI-E2E-Pflichtszenarien sind oben vollständig real abgenommen.

## Sichtprüfung der Abnahme-Screenshots

**Status:** Alle geprüft, keine Defekte

Alle drei Bilder unter `artifacts/e2e-schritt5/AccountRegister` wurden nach dem letzten E2E-Lauf (Dateizeitstempel
02:54, erzeugt durch den gezielten Lauf) einzeln visuell geöffnet und gesichtet.

| Screenshot | Szenario | Ergebnis |
|------------|----------|----------|
| `AccountRegister-form.png` (1280×760) | Registrierungsformular vor dem Absenden | Unauffällig. Überschrift, die drei Eingabefelder, die Demodaten-Auswahl und der rote Register-Button liegen vollständig innerhalb des Formularcontainers; alle Texte lesbar, keine abgeschnittenen Elemente. Der feine Rahmen um den Überschriftblock ist der Fokusindikator nach der Navigation (fehlt im Fehlerbild nach Formularfokus korrekt) und kein Layout-Fehler. |
| `AccountRegister-result.png` (1280×760) | RegisterConfirmation nach gültiger Registrierung | Unauffällig. Hinweistext und Bestätigungslink vollständig lesbar und im Viewport; keine Überläufe. Fokusrahmen um die Überschrift wie oben. |
| `AccountRegister-error.png` (1280×843, FullPage) | Validierungsfehler bei nicht übereinstimmenden Passwörtern | Unauffällig, mit dokumentiertem Capture-Artefakt: Beide Validierungsmeldungen sind vollständig lesbar, Felder ungeschnitten. Die E-Mail im Eingabefeld ist am Feldrand horizontal abgeschnitten — normales Scrollverhalten von Texteingaben, kein Defekt. Der Register-Button am unteren Bildrand erscheint im FullPage-Capture abgedunkelt/teilweise überlagert. Pixelanalyse: Die Abdunkelung ist exakt buttonförmig mit Weichzeichner-Saum und endet an einer horizontalen Kante bei Viewporthöhe 720 — das ist der auf jeder Seite vorhandene fixed-Positionierte Status-Ticker (`app.css` `.status-ticker`, `rgba(18,18,18,0.82)` + `backdrop-filter: blur(20px)`), den Chromium bei FullPage-Aufnahmen an der ursprünglichen Viewportposition mitrendert. Kein Anwendungsdefekt, belegt durch: (1) `body { padding-bottom: var(--vp-status-ticker-height) }` kompensiert den Ticker, bei maximalem Scroll (Dokumenthöhe 843 − Viewport 720) steht der Button vollständig oberhalb des Tickers; (2) der Playwright-Klick auf genau diesen Button im Negativtest ist bestanden — Playwrights Actionability-Prüfung scrollt das Element in den sichtbaren Bereich und verweigert den Klick bei Überdeckung. |

## Zusammenfassung

**Volle ungefilterte Suite (Debug):**

- Gesamt: 3070
- Bestanden: 3068
- Fehlgeschlagen: 0
- Übersprungen: 2 (beide im Testcode begründete Bestandsskips, siehe oben)
- Flakes: keine aufgetreten, keine Wiederholungen nötig

**Release-Lane (ohne E2E/OsInterface):**

- Gesamt: 2613
- Bestanden: 2613
- Fehlgeschlagen: 0
- Übersprungen: 0

**Gezielte E2E-/HTTP-Lane:** 23/23 bestanden.

## Testabdeckung

**Abdeckung:** 94,5 % Zeilenabdeckung (ReportGenerator Summary, Cobertura der Release-Lane; Schwellenwert 70 % erfüllt). Branch-Abdeckung 56,7 %.

Einordnung: Die Coverage stammt aus der Lane ohne E2E-/OsInterface-Tests. Dateien, die überwiegend durch
Browser-/Loopback-E2E-Tests ausgeübt werden (Account-Razor-Pages, `VideoWebPlayer.Client`-HTTP-Fassade,
Identity-Endpunkt-Helfer), weisen in dieser Lane zwangsläufig niedrige oder 0 %-Werte auf, obwohl sie in der
Vollsuite durch E2E-/HTTP-Tests ausgeübt werden. Die Angabe ist also eine Unterschreitung der tatsächlichen
Ausübung, keine vollständige Abdeckungswahrheit der UI-Schicht.

| Datei (Auswahl relevanter unter 80 %) | Abdeckung (Lane) |
|-------|-----------|
| `VideoWebPlayer.Client/VideoWebPlayerClient.cs` u. Partial-Dateien (Pairing/Playlists/ProgramGuide/SeasonalGenres) | 0 % bzw. 28–68 % — Ausübung überwiegend in OsInterface-/E2E-Tests |
| `VideoWebPlayer/Components/Account/Pages/**` (Login, Register-Nachbarseiten, Manage-Seiten) | 0 % in dieser Lane — SSR-Seiten, Ausübung über HTTP-/Browser-E2E |
| `VideoWebPlayer/Components/Account/IdentityComponentsEndpointRouteBuilderExtensions.cs` | ~55 % — Endpunkt-Verträge zusätzlich durch `IdentityEndpointAntiforgeryHttpTests` ausgeübt |
| `VideoWebPlayer/Components/Layout/NavMenu.razor` | ~39–75 % |

## Fehlende Tests

Quelle: `Coverage-Daten` (Release-Lane). 85 von 628 erfassten Dateien zeigen in dieser Lane 0 % Zeilenabdeckung.
Das ist überwiegend eine Folge des bewussten Lane-Ausschlusses (E2E/OsInterface) und nicht zwingend eine echte
Testlücke; die schritt-relevanten Pfade (Registrierung, Auth-Endpunkte, geschützte Controller) sind durch die
oben bestandenen E2E-/HTTP-Tests nachgewiesen. Beispiele ohne Lane-Abdeckung:

- `VideoWebPlayer/Components/Account/Pages/Login.razor`, `ForgotPassword.razor`, `Manage/*.razor` u. a. — 0 % Abdeckung in der Lane (SSR-Seiten; kein Unit-Test, Ausübung nur über Browser)
- `VideoWebPlayer.Client/VideoWebPlayerClient.Pairing.cs`, `.Playlists.cs`, `.ProgramGuide.cs` — 0 % in der Lane (Ausübung über Device-/OsInterface-Tests)
- `VideoWebPlayer/Components/Account/IdentityRedirectManager.cs`, `IdentityUserAccessor.cs` — 0 % in der Lane

Eine Bewertung, ob hierfür zusätzliche reguläre Unit-/bUnit-Tests wirtschaftlich sind, ist nicht Gegenstand
dieses Testlaufs.
