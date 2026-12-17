# Tasks: .NET-11-Breaking-Changes in Anmeldung, Berechtigungen und Blazor

| # | Bereich | Aufgabe | Status | Testnachweis |
|---:|---|---|---|---|
| 1 | Breaking-Change-Matrix | ASP.NET Core: `Blazor custom event registration throws when name matches a browser event` einzeln bewerten | Offen | — |
| 2 | Breaking-Change-Matrix | ASP.NET Core: `Blazor enhanced navigation no longer preloads resources` einzeln bewerten | Offen | — |
| 3 | Breaking-Change-Matrix | ASP.NET Core: `Blazor server-side rendering defers antiforgery validation to middleware` einzeln bewerten | Offen | — |
| 4 | Breaking-Change-Matrix | ASP.NET Core: `ConcurrencyLimiter middleware removed` einzeln bewerten | Offen | — |
| 5 | Breaking-Change-Matrix | ASP.NET Core: `Hosting emits OpenTelemetry HTTP semantic-convention tags by default` einzeln bewerten | Offen | — |
| 6 | Breaking-Change-Matrix | ASP.NET Core: `HttpSys enables TLS channel binding token exposure by default` einzeln bewerten | Offen | — |
| 7 | Breaking-Change-Matrix | ASP.NET Core: `Identity external login keys use ordinal equality` einzeln bewerten | Offen | — |
| 8 | Breaking-Change-Matrix | ASP.NET Core: `Kestrel tightens HTTP protocol compliance` einzeln bewerten | Offen | — |
| 9 | Breaking-Change-Matrix | ASP.NET Core: `Microsoft.OpenApi upgraded to 3.x` einzeln bewerten | Offen | — |
| 10 | Breaking-Change-Matrix | ASP.NET Core: `MVC compatibility options removed` einzeln bewerten | Offen | — |
| 11 | Breaking-Change-Matrix | ASP.NET Core: `Obsolete Blazor APIs removed` einzeln bewerten | Offen | — |
| 12 | Breaking-Change-Matrix | ASP.NET Core: `Obsolete ImageTagHelper members removed` einzeln bewerten | Offen | — |
| 13 | Breaking-Change-Matrix | ASP.NET Core: `Obsolete ModelMetadataIdentity.ForProperty overload removed` einzeln bewerten | Offen | — |
| 14 | Breaking-Change-Matrix | ASP.NET Core: `OpenAPI document includes all ProducesResponseType entries per status code` einzeln bewerten | Offen | — |
| 15 | Breaking-Change-Matrix | ASP.NET Core: `OpenAPI server URL no longer has a trailing slash when PathBase is empty` einzeln bewerten | Offen | — |
| 16 | Breaking-Change-Matrix | ASP.NET Core: `OpenApiVersion defaults to OpenApi3_2` einzeln bewerten | Offen | — |
| 17 | Breaking-Change-Matrix | ASP.NET Core: `OpenID Connect max_age validates auth_time` einzeln bewerten | Offen | — |
| 18 | Breaking-Change-Matrix | ASP.NET Core: `Passkey sign-in enforces email/phone confirmation and lockout` einzeln bewerten | Offen | — |
| 19 | Breaking-Change-Matrix | ASP.NET Core: `QuickGrid sorting and pagination controls render as links` einzeln bewerten | Offen | — |
| 20 | Breaking-Change-Matrix | ASP.NET Core: `Response compression always emits Vary: Accept-Encoding` einzeln bewerten | Offen | — |
| 21 | Breaking-Change-Matrix | ASP.NET Core: `SqlClient Active Directory authentication moved to a separate package` einzeln bewerten | Offen | — |
| 22 | Breaking-Change-Matrix | ASP.NET Core: `WebAssemblyHostBuilder loads environment variables into IConfiguration` einzeln bewerten | Offen | — |
| 23 | Breaking-Change-Matrix | Extensions: `ChangeToken.OnChange async overloads rebind existing Task-returning callbacks` einzeln bewerten | Offen | — |
| 24 | Breaking-Change-Matrix | Extensions: `Dependency injection scope disposal aggregates exceptions` einzeln bewerten | Offen | — |
| 25 | Breaking-Change-Matrix | Extensions: `Empty strings in chained configuration override earlier providers` einzeln bewerten | Offen | — |
| 26 | Breaking-Change-Matrix | Extensions: `FileConfigurationProvider doesn't raise reload token after ignored load failure` einzeln bewerten | Offen | — |
| 27 | Breaking-Change-Matrix | Extensions: `FileConfigurationSource.OnLoadException callback is called for IO errors` einzeln bewerten | Offen | — |
| 28 | Breaking-Change-Matrix | Extensions: `IHost.RunAsync and IHost.StopAsync throw when a BackgroundService fails` einzeln bewerten | Offen | — |
| 29 | Breaking-Change-Matrix | Extensions: `Options validation generator reports SYSLIB1205 for explicit Validate implementations` einzeln bewerten | Offen | — |
| 30 | Breaking-Change-Matrix | Extensions: `PhysicalFilesWatcher validates root and FileSystemWatcher paths` einzeln bewerten | Offen | — |
| 31 | Breaking-Change-Matrix | Extensions: `Some Microsoft.Extensions packages included in shared framework` einzeln bewerten | Offen | — |
| 32 | Migration-Checkliste | SDK-Pin `global.json` und Zielframeworke aller Projekte gegen den ASP.NET-Core-11-Migrationsleitfaden prüfen | Offen | — |
| 33 | Migration-Checkliste | Microsoft-Paketreferenzen und Restoregraph gemäß Migrationsleitfaden verifizieren | Offen | — |
| 34 | Migration-Checkliste | Blazor-Template-/`NavMenu`-Hinweise und QuickGrid-Verwendung prüfen | Offen | — |
| 35 | Migration-Checkliste | Validation-Attribute, `Microsoft.Extensions.Validation.Embedded` und ASP0029-Suppressionen prüfen | Offen | — |
| 36 | Migration-Checkliste | Automatischen CSRF-Schutz, `UseAntiforgery` und explizite Ausnahmen bewerten | Offen | — |
| 37 | Migration-Checkliste | F#-MVC- und OpenAPI-3.x-Hinweise auf Anwendbarkeit prüfen | Offen | — |
| 38 | Schritt-2-Verhalten | `EditContext.ValidateAsync()` und frühere `CS0618`-Ersetzungen in den Formularen bewerten | Offen | — |
| 39 | Schritt-2-Verhalten | `BL0012`-Änderungen an `StateHasChanged()` auf unveränderte UI-Aktualisierung prüfen | Offen | — |
| 40 | Schritt-2-Verhalten | `BL0013`-Auth-State-Neuberechnung samt sichtbarer Admin-UI-Korrektur dokumentieren und absichern | Offen | — |
| 41 | Schritt-2-Verhalten | `BL0016`-JS-Interop-/Disconnect-Behandlung einschließlich `VideoPlayer.razor` bewerten | Offen | — |
| 42 | Schritt-2-Verhalten | Gemeinsame IdentityModel-Versionierung und OIDC-Anwendbarkeit verifizieren | Offen | — |
| 43 | HTTP-Autorisierung | Gemessene .NET-11-Bestandsverträge für `GET /api/items` und `/admin/backups/api/upload/{Guid}` als feste HTTP-Testassertions übernehmen; dynamische Trace-ID, GUID und Loopback-Port dynamisch behandeln | Offen | — |
| 44 | HTTP-Autorisierung | `GET /api/items` ohne Authorization im echten Loopback-Host prüfen; exakt 401, ProblemDetails-Content-Type und festgelegte JSON-Felder vom bestehenden `BearerTokenCheck` assertieren | Offen | Siehe `[Tests]`-Block 44 |
| 45 | HTTP-Autorisierung | Cookie-losen Zugriff auf `/admin/backups/api/upload/{zufällige-Guid}` exakt als 401 mit leerem Body und Login-`Location` assertieren; bestätigten Nicht-Admin nach `POST /Account/LoginProcess` exakt als 302/`Location: /` mit Auth-Cookie und anschließenden 403/leerem Body/AccessDenied-`Location` prüfen | Offen | Siehe `[Tests]`-Block 45 |
| 46 | HTTP-Autorisierung | `AuthenticationAuthorizationHttpTests` mit echtem Loopback-Kestrel, temporärer SQLite-Datei, zufälligem JWT-Schlüssel, `UseStaticWebAssets`, deaktivierter HTTPS-Umleitung und Redirect-freiem `HttpClient` ergänzen | Offen | Siehe `[Tests]`-Block 46 |
| 47 | UI-Abnahme | `AccountRegisterPageE2ETests` für Registrierungshappy-path mit tatsächlichem RegisterConfirmation-Hinweis und sichtbarem Bestätigungslinktext sowie Passwortvalidierungsfall ausführen; Screenshots und Bounding-/Sichtprüfung durchführen | Offen | Siehe `[Tests]`-Block 47 |
| 48 | Identity / Migration | `dotnet ef migrations has-pending-model-changes` ausführen und Modelländerung belegen oder ausschließen | Offen | — |
| 49 | Identity / Migration | Nur bei erforderlichem Modellunterschied EF-Migration und Backup-Optionalstruktur ergänzen | Offen | — |
| 50 | Identity / Migration | Nur bei neuen Tabellen/Spalten Alt-Backup-Wiederherstellung gegen echtes SQLite regressionsprüfen | Offen | — |
| 51 | Warnungsinventur | Frische Debug-/Release-Logs diagnoseweise für `CS0618`, `BL0008`, `BL0012`, `BL0013`, `BL0016` und alle neu gefundenen IDs auswerten; je Fundstelle Entscheidung, Risiko, Maßnahme, Test und Doku-Ort erfassen | Offen | Siehe `[Tests]`-Block 51 |
| 52 | CI-Pflichtläufe | Formatprüfung und lokalen Security-Scan ausführen und in `artifacts/ci-schritt5` belegen | Offen | — |
| 53 | CI-Pflichtläufe | Statische Debug-Analyse nach der BL0008-Ausnahmeentscheidung mit dem aktuellen `WarningsNotAsErrors`-Wert aus `.github/workflows/pr-staging-ci.yml` lokal nachstellen; Release-Testprojekt-Build ausführen | Offen | Frische Analyse-Logs und Workflow-Stand im Schritt-5-Projektbeleg |
| 54 | CI-Pflichtläufe | Reguläre Release-Tests mit Coverage, ReportGenerator und 70%-Schwelle lokal nachstellen | Offen | — |
| 55 | DoD-Tests | Debug- und Release-Solution-Builds sowie ungefilterte volle Testsuite ausführen | Offen | — |
| 56 | CI-Dokumentation | Back-Merge-/`gh`-Gates korrekt als lokal nicht anwendbar und best-effort-OS-Lane als nicht verpflichtend dokumentieren | Offen | — |
| 57 | Projektbeleg | Matrix, Migrationscheckliste, Test-/CI-Ergebnisse, Quellen und Abweichungen dauerhaft dokumentieren | Offen | — |
| 58 | Artefakte | Eigene temporäre Ergebnisse aus `artifacts/ci-schritt5` erst nach Übernahme in den Projektbeleg bereinigen | Offen | — |
| 59 | Account-/Blazor | Nur in denjenigen der zwölf in `plan.md` benannten Account-Pages, für die frische Debug-/Release-Builds `BL0008` bestätigen, `= new()` durch `= default!` ersetzen und `Input ??= new();` in `OnInitialized`/`OnInitializedAsync` ergänzen; Formularsemantik nicht ändern | Offen | Siehe `[Tests]`-Block 59 |
| 60 | UI-E2E | `AccountRegisterPageE2ETests` mit echtem Loopback-Kestrel, temporärer SQLite-Datei und Chromium erstellen; Register rendern, Formular absenden, gemessenen Bestätigungshinweis und Linktext sowie Validierungsfehler prüfen | Offen | Siehe `[Tests]`-Block 60 |
| 61 | HTTP-Testfixture | Echte Loopback-/SQLite-Testumgebung in `AuthenticationAuthorizationHttpTests` einrichten; echte Ports/Prozess-/Dateiinteraktion als `OsInterface` begründen und deterministische reguläre Lane abgrenzen | Offen | Siehe `[Tests]`-Block 61 |
| 62 | HTTP-Autorisierung | `GET /api/items` ohne Authorization gegen `BearerTokenCheck` mit exakt 401, ProblemDetails-Medientyp und festgelegten Feldern testen; dynamische `traceId` nicht fest assertieren | Offen | Siehe `[Tests]`-Block 62 |
| 63 | HTTP-Autorisierung | Cookie-losen Admin-Upload mit Redirect-Follow=false exakt als 401, leerem Body und absoluter Loopback-`Location` auf `/Account/Login` mit URL-kodiertem `ReturnUrl` testen; Port dynamisch halten | Offen | Siehe `[Tests]`-Block 63 |
| 64 | HTTP-Autorisierung | Bestätigten Nicht-Administrator über `POST /Account/LoginProcess` anmelden; Login exakt 302/`Location: /` und Auth-Cookie, Admin-Upload exakt 403/leerem Body/absolute Loopback-`Location` auf `/Account/AccessDenied` mit URL-kodiertem `ReturnUrl` assertieren | Offen | Siehe `[Tests]`-Block 64 |
| 65 | CI-Ausnahmen | Nach der frischen BL0008-Inventur `BL0008` aus `WarningsNotAsErrors` in `.github/workflows/pr-staging-ci.yml` entfernen und den erklärenden Kommentar aktualisieren, wenn die Debug-/Release-Logs keine Befunde mehr enthalten (weil keine auftreten oder alle bestätigten Fundstellen behoben sind); bei einzeln begründet verbleibendem Befund Ausnahme und dokumentierte Begründung beibehalten; statische Analyse gegen den aktuellen Workflow-Stand nachweisen | Offen | Frische Debug-/Release-Logs, dokumentierter Ausnahmeentscheid und lokaler statischer Analyse-Lauf mit aktuellem Workflow-Wert |

## Verbindliche [Tests]-Blöcke

Die folgenden Blöcke sind verbindliche Abnahmekriterien für die zugehörigen Task-IDs. Status `Offen` in der Tabelle bedeutet, dass keiner dieser Nachweise in dieser Planrevision ausgeführt wurde.

### Task 44

[Tests]
- Echter Loopback-Kestrel-Request `GET /api/items` ohne Authorization.
- Gemessener .NET-11-Bestandsvertrag: exakt `401 Unauthorized`, `Content-Type: application/problem+json; charset=utf-8` und JSON-ProblemDetails mit `type=https://tools.ietf.org/html/rfc9110#section-15.5.2`, `title=Unauthorized`, `status=401` und dynamischer `traceId`; `traceId` nur auf Vorhandensein/Format prüfen, nie fest assertieren.
- Test schlägt fehl, wenn der Endpunkt stillschweigend erfolgreich oder mit einem anderen Status antwortet.
[/Tests]

### Task 45

[Tests]
- Ohne Cookie `GET /admin/backups/api/upload/{zufällige-Guid}` mit HttpClient ohne Redirect-Follow: exakt `401 Unauthorized`, Body leer (`Content-Length: 0`) und absolute Loopback-`Location` mit Pfad `/Account/Login`.
- In `Location` Schema/Host/Port als dynamische Loopback-Adresse prüfen; den `ReturnUrl`-Querywert exakt als `/admin/backups/api/upload/{urlencoded-guid}` prüfen, übertragen als `%2Fadmin%2Fbackups%2Fapi%2Fupload%2F{urlencoded-guid}`.
- Bestätigten Nicht-Administrator über `POST /Account/LoginProcess` mit `email`/`password` anmelden; Login exakt `302 Found` mit `Location: /`, Cookie `VideoWebPlayer.Auth` setzen; CookieContainer weiterverwenden und Redirect-Follow=false beibehalten.
- Folgezugriff auf denselben Upload-Endpunkt exakt `403 Forbidden`, Body leer (`Content-Length: 0`) und absolute Loopback-`Location` auf `/Account/AccessDenied` mit demselben exakt URL-kodierten `ReturnUrl`.
- Dies sind die unter .NET 11 gemessenen Bestandsverträge; keine bewusste Änderung dieser Status-, Body- oder Redirect-Semantik einführen.
[/Tests]

### Task 46

[Tests]
- Testfixture startet echte Anwendung mit Loopback-Kestrel und zufälligem freien Port, temporärer SQLite-Datei, zufälligem JWT-Schlüssel, `UseStaticWebAssets` und deaktivierter HTTPS-Umleitung.
- Test-HttpClient folgt Redirects nicht; Setup erstellt nötige Testidentitäten isoliert und setzt keine Produktionscredentials.
- Fixture gibt Host/Prozess, SQLite-Verbindung und temporäre Datei auch bei Testfehlern frei.
- Kennzeichnung `OsInterface` mit Begründung: Socket/Port, echter Host-/Prozesslebenszyklus und Dateisystem. Deterministische Policy-/Mappingtests ohne diese Interaktionen laufen regulär.
[/Tests]

### Task 47

[Tests]
- `AccountRegisterPageE2ETests` startet Loopback-Kestrel mit temporärer SQLite-Datei und Chromium; Screenshot-Ausgabe nach `artifacts/e2e-schritt5/AccountRegister`.
- Happy Path öffnet `/Account/Register`, prüft sichtbare/innerhalb des Formularbereichs liegende `#Input_Email`, `#Input_Password`, `#Input_ConfirmPassword` und `Register`-Button, füllt valide eindeutige Testwerte aus und sendet ab.
- Assert auf gerenderte RegisterConfirmation mit dem tatsächlichen Template-Hinweis `This app does not currently have a real email sender registered` und dem sichtbaren Linktext `Click here to confirm your account` (alternativ den konkreten Bestätigungslink); den generischen Text `Please check your email...` nicht erwarten. Damit Rendering und Verarbeitung nach BL0008 belegen.
- Screenshot plus Sicht-/Bounding-Prüfung mindestens für die drei Felder, Button und Ergebnis- bzw. Bestätigungselement.
- Negativfall mit abweichenden Passwortwerten bleibt auf `/Account/Register`, zeigt Validierung und erzeugt keinen Benutzer; frische DB pro Fall verhindert Nebenwirkungen. Fehlerzustand ebenfalls screenshotten.
[/Tests]

### Task 51

[Tests]
- `dotnet clean` und `dotnet restore`, danach vollständige Debug- und Release-Builds; keine inkrementellen Builds und keine Warnungsunterdrückung.
- `CS0618`, `BL0008`, `BL0012`, `BL0013`, `BL0016` und jede neue Diagnose-ID jeweils mit Fundstelle und Entscheidung erfassen.
- Jede tatsächlich behobene `BL0008`-Warnung muss in beiden frischen Build-Logs verschwunden sein; bewusst verbliebene Warnung nur einzeln mit Begründung, Risiko und geeignetem Testnachweis.
- Dokumentiere für jede Diagnose Maßnahme, fachliches Risiko, Regressionstest und Abschnitt/Fundstelle im Schritt-5-Projektbeleg.
[/Tests]

### Task 59

[Tests]
- Nur bei durch frische Builds bestätigtem `BL0008`-Befund ändern: betroffene der zwölf gelisteten Account-Pages erhalten `= default!` und sichere `Input ??= new();`-Initialisierung in `OnInitialized`/`OnInitializedAsync`.
- Keine Änderungen an Formnamen, Attributen, Validierung, Feldbindung, Login-/Register-POST oder Redirectsemantik.
- Frische Debug-/Release-Builds zeigen keine behobenen `BL0008`-Meldungen; alle verbleibenden Befunde einzeln begründen.
[/Tests]

### Task 60

[Tests]
- `AccountRegisterPageE2ETests` nutzt echte Loopback-Ports, temporäre SQLite-Datei und Chromium; kein externer Mailversand, falls die vorhandene Registrierungsfixture einen Test-Mail-Sender benötigt.
- Gültige Registrierung erreicht RegisterConfirmation; assertiere `This app does not currently have a real email sender registered` sowie den sichtbaren Linktext `Click here to confirm your account` oder den konkreten Bestätigungslink. Den generischen Text `Please check your email...` nicht erwarten.
- Formularfelder, Schaltfläche und Ergebnis sind sichtbar und innerhalb ihrer erwarteten UI-Grenzen.
- Nicht übereinstimmende Passwörter zeigen sichtbare Validierung und lassen die Seite auf Register; kein Testbenutzer wird angelegt.
- Beide Zustände unter `artifacts/e2e-schritt5/AccountRegister` screenshotten und visuell/BBox prüfen.
[/Tests]

### Task 61

[Tests]
- Fixture-Einstellungen wie in Task 46; bei Bedarf erforderliche Testidentität/SQLite-Schema nur in temporärer DB anlegen.
- `UseStaticWebAssets` aktivieren und HTTPS-Umleitung für Loopback deaktivieren, damit Assets und HTTP-Assertionen deterministisch erreichbar sind.
- Echte Prozess-, Port- und Dateisysteminteraktion der `OsInterface`-Lane zuordnen; unabhängige deterministische Komponenten-/Policytests verbleiben in der regulären Lane.
[/Tests]

### Task 62

[Tests]
- Ohne Cookie und Bearer `GET /api/items` ausführen.
- Gemessenen .NET-11-Bestandsvertrag direkt assertieren: exakt `401 Unauthorized`, `Content-Type: application/problem+json; charset=utf-8`, ProblemDetails `type=https://tools.ietf.org/html/rfc9110#section-15.5.2`, `title=Unauthorized`, `status=401` und vorhandene dynamische `traceId` ohne festen Vergleichswert.
[/Tests]

### Task 63

[Tests]
- Ohne Cookie `GET /admin/backups/api/upload/{zufällige-Guid}` ausführen, Redirect-Follow deaktiviert.
- Exakt `401 Unauthorized`, leerer Body (`Content-Length: 0`) und absolute Loopback-`Location` mit Pfad `/Account/Login` assertieren; Schema/Host/Port dynamisch lassen.
- `ReturnUrl` exakt `/admin/backups/api/upload/{urlencoded-guid}` erwarten; Querywert muss URL-kodiert sein (`%2Fadmin%2Fbackups%2Fapi%2Fupload%2F{urlencoded-guid}`).
[/Tests]

### Task 64

[Tests]
- Testnutzer ist bestätigt und besitzt ausdrücklich keinen Administrator-Claim.
- Login per `POST /Account/LoginProcess` mit `email`/`password`; exakt `302 Found`, `Location: /` und Cookie `VideoWebPlayer.Auth` assertieren. Cookies in `CookieContainer`, Redirect-Follow deaktiviert.
- Admin-Upload-Request mit authentifiziertem Cookie muss exakt `403 Forbidden`, leeren Body (`Content-Length: 0`) und absolute Loopback-`Location` mit Pfad `/Account/AccessDenied` liefern; Schema/Host/Port dynamisch lassen.
- `ReturnUrl` exakt `/admin/backups/api/upload/{urlencoded-guid}` erwarten; Querywert muss URL-kodiert sein (`%2Fadmin%2Fbackups%2Fapi%2Fupload%2F{urlencoded-guid}`). Diese .NET-11-Bestandssemantik nicht bewusst ändern.
[/Tests]
