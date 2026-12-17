# Umsetzungsplan: .NET-11-Breaking-Changes in Anmeldung, Berechtigungen und Blazor

## Übersicht

Schritt 5 bewertet die ASP.NET-Core-11- und Microsoft.Extensions-11-Breaking-Changes einzeln gegen den aktuellen `net11.0`-Anwendungsstand und prüft ergänzend den offiziellen Migrationsleitfaden. Betroffene Verhaltensweisen werden gezielt abgesichert oder angepasst; das Ergebnis einschließlich Quellen, Warnungsbewertung, Sicherheitsnachweisen und lokal nachgestellten CI-Pflichtläufen wird dauerhaft im Projektbeleg dokumentiert.

## Scope-Klärung

| Feld | Festlegung |
|---|---|
| Verarbeitungseinheit | Jeder einzelne Eintrag der offiziellen ASP.NET-Core-11-Breaking-Change-Übersicht und der Extensions-Sektion der .NET-11-Breaking-Change-Übersicht sowie jeder einschlägige Migrationsleitfaden-Hinweis und jede Schritt-2-Ersatz-API. |
| Auslösende Ereignisse | Umsetzung von Entwicklungsschritt 5; zusätzlich die Laufzeitpfade für Cookie-/Token-Anmeldung, externe Identity-Logins, geschützte HTTP-Endpunkte, Konfigurationsreload, Hintergrunddienste, HTTP-Client und Blazor-Authentifizierungszustand. |
| Erwartete Wirkung | Jede Änderung erhält eine eigene Betroffenheitsentscheidung mit konkreter Fundstelle/Prüfung und Maßnahme/Nachweis. Serverseitige Berechtigungen und vorhandene HTTP-Verträge bleiben erhalten. Die bereits in Schritt 2 eingeführte sichtbare Aktualisierung auth-abhängiger UI-Zustände wird ausdrücklich als bestehende, beabsichtigte Korrektur festgehalten und nicht fälschlich als vollständig verhaltensneutral bezeichnet. |
| Umgang mit fehlenden Objekten | Es werden keine Produktionskonten, Credentials, Konfigurationen oder Sitzungen stillschweigend angelegt. Für Integrationstests dürfen ausschließlich explizite Fixtures mit temporärer Datenbank und Test-Credentials verwendet werden. Eine Identity-Modelländerung wird nur vorgenommen, falls ein konkreter Breaking-Change-Befund sie erfordert. |

### Scope-Ausschlüsse

| # | Einschränkung / Ausschluss | Begründung | Status |
|---|---|---|---|
| 1 | EF-Core-11-Datenhaltungs-Breaking-Change-Matrix nicht erneut erstellen. | Die vollständige Datenhaltungsprüfung und SQLite-Nachweise sind in `docs/projects/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak/ef-core-11-verhalten-schritt-4.md` vorhanden. EF Core wird hier nur für Identity- und Nicht-Datenhaltungsfolgen geprüft. | bestätigt (Anforderung) |
| 2 | Keine Linux-CI-Runner, kein späterer PR nach `staging`, keine GitHub-Back-Merge-/`gh`-Gate-Ausführung vortäuschen. | Diese Schritte sind laut Projektumfang nicht lokal ausführbar bzw. nicht Teil dieses Branch-Schritts; lokal nachstellbare Pflichtjobs werden separat ausgeführt. | bestätigt (Anforderung) |
| 3 | Kein best-effort `OsInterface`-Lane als Pflicht-CI-Gate behandeln. | Dieser Lane ist in der Workflow-Definition explizit best-effort. Die vollständige Testsuite gemäß DoD bleibt zusätzlich erforderlich. | bestätigt (Anforderung) |
| 4 | Keine unabhängigen fachlichen Änderungen oder neuen Abhängigkeiten. | Nur eine konkrete Breaking-Change-Maßnahme kann eine Änderung begründen; ein zwingend neues Paket würde Lizenzprüfung erfordern. | bestätigt (Anforderung) |

### Quellenlage

Offizielle Dokumentation, abgerufen am **2026-12-17**:

| Quelle | URL | Verwendung |
|---|---|---|
| Breaking changes in ASP.NET Core 11 | https://learn.microsoft.com/en-us/aspnet/core/breaking-changes/11/overview?view=aspnetcore-11.0 | Vollständige Einzelzeilenliste für die ASP.NET-Core-/Blazor-Matrix (22 Einträge im abgerufenen Stand). |
| Breaking changes in .NET 11, Abschnitt Extensions | https://learn.microsoft.com/en-us/dotnet/core/compatibility/11#extensions | Offizielle Extensions-Einträge (9 Einträge im abgerufenen Stand). Die übergeordnete .NET-Übersicht weist darauf hin, dass ihre Liste noch in Arbeit ist. |
| Migrate from ASP.NET Core in .NET 10 to ASP.NET Core in .NET 11 | https://learn.microsoft.com/en-us/aspnet/core/migration/100-to-110?view=aspnetcore-11.0 | Gesonderte Checkliste für SDK/TFM/Pakete, Blazor-Template, QuickGrid, Validation, CSRF, MVC und OpenAPI. |
| What's new in ASP.NET Core in .NET 11 | https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11?view=aspnetcore-11.0 | Ergänzende Einordnung der Blazor-/Template-Hinweise. |
| Breaking changes in EF Core 11 | https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-11.0/breaking-changes | Nur für Identity- oder Nicht-Datenhaltungsfragen; Datenhaltungsbefunde werden nicht wiederholt. |

Der dauerhafte Projektbeleg führt diese URLs samt Abrufdatum und den konkret ausgewerteten Einträgen. Der Bestand in `inventory/sources.md` ist Ausgangspunkt; die endgültige Matrix muss den Quellenstand beim Abschluss erneut bestätigen.

## Designentscheidungen

| Komponente / Bereich | Gewählter Ansatz | Begründung |
|---|---|---|
| Breaking-Change-Nachweis | Pro offiziellem Eintrag eine eigene Zeile mit `Betroffen (Ja/Nein)`, Projektfundstelle/Prüfung und Maßnahme/Nachweis; keine Sammelzeilen. | Nur Einzelbewertungen belegen Vollständigkeit und machen Nichtbetroffenheit nachprüfbar. |
| Projektbeleg | `docs/projects/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak/aspnet-core-11-verhalten-schritt-5.md` | Dauerhafter Nachweis gehört in den Projektordner; temporäre CI-Artefakte werden nach Übernahme der Resultate entfernt. |
| Integrationstests für geschützte Schnittstellen | Direkte HTTP-Anfragen an die gestartete Anwendung; Testfixtures dürfen für Datenbank und Identitäten genutzt werden. | Metadaten-/Controller-Unit-Tests allein belegen weder Middleware-Reihenfolge noch tatsächliche HTTP-Antworten. |
| Identity-Modell | Keine vorsorgliche Migration; zuerst `dotnet ef migrations has-pending-model-changes` und den konkreten Matrixbefund prüfen. | Verhindert leere oder spekulative Migrationen. |
| CI-Artefakte | Isolierter Ordner `artifacts/ci-schritt5`, mit expliziten Ergebnisverzeichnissen für Tests/Coverage. | Verhindert Vermischung mit früheren Läufen und Änderungen an `VideoWebPlayer.Tests/TestResults`. |
| Drittanbieter-Pakete | Keine neuen Pakete einplanen; nur bei zwingender Maßnahme und mit Lizenzprüfung. | Die bestehende Migration enthält bereits die notwendigen Microsoft-Paketversionen. |

## Breaking-Change-Matrix (später dauerhaft im Projektbeleg abzulegen)

Die folgende Liste ist die verbindliche Einzelbewertungsstruktur. Die Vorabeinordnung dient der gezielten Prüfung und ersetzt nicht den finalen Ja/Nein-Befund. In jeder Zeile des Projektbelegs sind das Ergebnis, die genaue Fundstelle oder die reproduzierbare Negativprüfung sowie Maßnahme/Nachweis festzuhalten.

### ASP.NET Core 11

| Breaking Change (ein Eintrag je Zeile) | Vorabeinordnung | Fundstelle / konkrete Prüfung und späterer Nachweis |
|---|---|---|
| Blazor custom event registration throws when name matches a browser event | Vorläufig Nein; keine eigene Custom-Event-Registrierung in den inventarisierten Komponenten gefunden. | Suche nach Custom-Event-Registrierung und zugehörigen JS-Eventnamen; betroffene Komponenten/JS registrieren oder begründet keine Fundstelle dokumentieren. |
| Blazor enhanced navigation no longer preloads resources | Prüfen; interaktive serverseitige Blazor-Anwendung und Navigationsmenü sind vorhanden. | `NavLink`-/Enhanced-Navigation- und Resource-Preload-Nutzung kartieren; falls genutzt, tatsächliche Navigation und geladene Ressourcen prüfen. |
| Blazor server-side rendering defers antiforgery validation to middleware | Ja, einschlägig zu prüfen; SSR, Identity-Endpunkte und `UseAntiforgery()` sind vorhanden. | `WebApplicationExtensions`, Account-Endpunkte und explizite `.DisableAntiforgery()`-Ausnahmen prüfen; gültige/ungültige Formular-Requests und 400-/Redirect-Vertrag nachweisen. |
| ConcurrencyLimiter middleware removed | Vorläufig Nein; keine Verwendung gefunden. | Nach `ConcurrencyLimiter`-/Middleware-Registrierung suchen; fehlende Verwendung mit geprüften Suchbereichen belegen. |
| Hosting emits OpenTelemetry HTTP semantic-convention tags by default | Vorläufig Nein; keine OpenTelemetry-Integration inventarisiert. | Instrumentation, Listener und Tests auf Tag-Verträge prüfen; ohne Verbraucher Nichtbetroffenheit begründen. |
| HttpSys enables TLS channel binding token exposure by default | Vorläufig Nein; Anwendung nutzt nicht HttpSys. | Hostingkonfiguration/CI-Startpfad auf `UseHttpSys`/HttpSys prüfen; Kestrel-Betrieb belegen. |
| Identity external login keys use ordinal equality | Prüfen; externe Login-Endpunkte und Identity-Login-Tabelle existieren, aktive Provider sind aus dem Inventar nicht belegt. | Registrierte Auth-Schemes, Providerkonfiguration und `LoginProvider`/`ProviderKey`-Nutzung prüfen; externen Login-Fall testen oder bei fehlenden Providern/Verwendungen einzeln als Nein begründen. |
| Kestrel tightens HTTP protocol compliance | Ja, Laufzeitprüfung; üblicher App-Start verwendet Kestrel. | Start- und direkte HTTP-Verträge (inkl. Auth-Antworten) mit normal geformten Requests gegen Kestrel ausführen; keine ungültige Protokollakzeptanz als Vertrag voraussetzen. |
| Microsoft.OpenApi upgraded to 3.x | Vorläufig Nein; keine `AddOpenApi`-/`MapOpenApi`- oder OpenAPI-Transformer-Fundstelle gefunden. | Projekt-Referenzen, Endpointregistrierung und Custom-Transformer durchsuchen; API-Dokumentationstests nicht mit OpenAPI-Generierung gleichsetzen. |
| MVC compatibility options removed | Vorläufig Nein; MVC-Controller vorhanden, aber keine Kompatibilitätsoption inventarisiert. | MVC-/API-Registrierungen gezielt nach entfernten Compatibility-Optionen durchsuchen und konkrete Negativprüfung dokumentieren. |
| Obsolete Blazor APIs removed | Ja, besonders frühere Ersatz-API-Befunde aus Schritt 2. | Alle Blazor-Aufrufe nach entfernten APIs durchsuchen; `EditContext.ValidateAsync()` sowie die Änderungen zu `BL0012`, `BL0013`, `BL0016` und ihre Verhaltensnachweise beurteilen. |
| Obsolete ImageTagHelper members removed | Vorläufig Nein; Anwendung ist Blazor-/Controller-basiert, keine MVC-Views inventarisiert. | Razor-/MVC-Views und ImageTagHelper-Verwendungen durchsuchen; gegebenenfalls jede Fundstelle prüfen. |
| Obsolete ModelMetadataIdentity.ForProperty overload removed | Vorläufig Nein; keine Verwendung inventarisiert. | Gesamte Produktivlösung nach `ModelMetadataIdentity.ForProperty` durchsuchen und Negativbefund dokumentieren. |
| OpenAPI document includes all ProducesResponseType entries per status code | Vorläufig Nein; keine OpenAPI-Generierung inventarisiert. | OpenAPI-Registrierung und `ProducesResponseType`-Attribute suchen; falls API-Dokumentgeneration existiert, Dokument je Statuscode vergleichen. |
| OpenAPI server URL no longer has a trailing slash when PathBase is empty | Vorläufig Nein; keine OpenAPI-Generierung inventarisiert. | OpenAPI-Server-URL-/PathBase-Ausgabe prüfen, falls ein Dokumentgenerator vorhanden ist. |
| OpenApiVersion defaults to OpenApi3_2 | Vorläufig Nein; keine OpenAPI-Generierung inventarisiert. | Explizite OpenAPI-Versionskonfiguration und Verbraucher suchen; bei Abwesenheit Einzelbegründung aufnehmen. |
| OpenID Connect `max_age` validates `auth_time` | Vorläufig Nein; Identity-External-Login-Unterstützung ist vorhanden, aber kein OIDC-Handler im Inventar. | Auth-Scheme-Registrierungen und tatsächliche `max_age`-/`auth_time`-Nutzung prüfen; keine OIDC-Unterstützung darf nur aufgrund des IdentityModel-Pakets angenommen werden. |
| Passkey sign-in enforces email/phone confirmation and lockout | Vorläufig Nein; keine Passkey-Endpunkte oder -Nutzung inventarisiert. | Identity-Routen und Passkey-APIs suchen; Negativbefund getrennt dokumentieren. |
| QuickGrid sorting and pagination controls render as links | Vorläufig Nein; keine `QuickGrid`-Nutzung gefunden. | Komponenten-/Projekt-Suche nach `QuickGrid`; falls vorhanden, URL-Parameter, Link-Markup und CSS/Tests prüfen. |
| Response compression always emits Vary: Accept-Encoding | Vorläufig Nein; keine Response-Compression-Konfiguration inventarisiert. | Middleware- und Hostingkonfiguration durchsuchen; bei Verwendung HTTP-Header-Vertrag prüfen. |
| SqlClient Active Directory authentication moved to a separate package | Vorläufig Nein; Inventar weist SQLite statt SQL Server/SqlClient aus. | Provider-/Paketreferenzen auf `Microsoft.Data.SqlClient` und Azure-AD-Nutzung prüfen; Schritt-4-SQLite-Befund referenzieren. |
| WebAssemblyHostBuilder loads environment variables into IConfiguration | Vorläufig Nein; Inventar weist Interactive Server und kein WebAssembly-Host-Projekt aus. | Projekte, TFM und `WebAssemblyHostBuilder`-Nutzung durchsuchen; separate Negativentscheidung festhalten. |

### Microsoft.Extensions 11 (Extensions-Sektion der offiziellen .NET-11-Übersicht)

| Breaking Change (ein Eintrag je Zeile) | Vorabeinordnung | Fundstelle / konkrete Prüfung und späterer Nachweis |
|---|---|---|
| ChangeToken.OnChange async overloads rebind existing Task-returning callbacks | Vorläufig Nein; keine eigene Verwendung inventarisiert. | Produktivcode/Testcode nach `ChangeToken.OnChange` und asynchronen Change-Callbacks durchsuchen; indirekte Konfigurationsreload-Abhängigkeit gesondert beurteilen. |
| Dependency injection scope disposal aggregates exceptions | Prüfen; DI und mehrere gehostete Dienste werden umfangreich genutzt. | Disposable-Services und Scope-/Host-Shutdown-Pfade prüfen; nur wenn die aggregierte Ausnahme projektseitig verarbeitet oder beobachtet wird, Test/Anpassung vorsehen. |
| Empty strings in chained configuration override earlier providers | Vorläufig Nein; Konfigurationsdateien werden direkt ergänzt, keine Chained-Source inventarisiert. | `IConfigurationSource`-Aufbau in `LocalConfigurationExtensions` und Startkonfiguration auf Chained-Provider und leere Werte prüfen. |
| FileConfigurationProvider doesn't raise reload token after ignored load failure | Ja, zu prüfen; `appsettings.Local.json` ist optional und `ReloadOnChange` aktiviert. | `LocalConfigurationExtensions` und `LocalConfigurationTests` auf Ignore-/Fehler-/Reload-Semantik prüfen; Verhalten mit bestehendem Konfigurationsstand absichern. |
| FileConfigurationSource.OnLoadException callback is called for IO errors | Ja, zu prüfen; dieselbe JSON-Dateikonfiguration nutzt einen `FileConfigurationSource`. | `OnLoadException`-Callbacks und IO-Fehlerverhalten untersuchen; vorgesehene Fehler-/Reload-Semantik testen oder begründet unverändert lassen. |
| IHost.RunAsync and IHost.StopAsync throw when a BackgroundService fails | Ja, zu prüfen; mehrere `BackgroundService`-Implementierungen sind registriert. | `BackgroundServiceExceptionBehavior`, Worker-Fehlerpfade, Host-Start/Stop und vorhandene Fehlerbehandlung testen; Fehler dürfen nicht still verschwinden. |
| Options validation generator reports SYSLIB1205 for explicit Validate implementations | Vorläufig Nein; vorhandene Validatoren implementieren `IValidateOptions<T>` manuell. | Generatorattribute/-implementierungen und erzeugte Validatoren durchsuchen; manuelle `Validate`-Implementierungen nicht mit Generatorausgabe verwechseln. |
| PhysicalFilesWatcher validates root and FileSystemWatcher paths | Ja, zu prüfen; Konfiguration nutzt den `ContentRootFileProvider`, statische Assets einen `IFileProvider`. | Content-Root-/Provider-Pfade und Watcher-Initialisierung beim kontrollierten Start testen; ungültige Pfade müssen den bisherigen sichtbaren Fehlerpfad behalten. |
| Some Microsoft.Extensions packages included in shared framework | Vorläufig Nein; Schritt 2 entfernte Framework-Pakete, die Teil des Shared Framework sind. | Projektdateien und tatsächlich aufgelösten Paketgraph für Web-, Client- und Testprojekte kontrollieren; keine unnötigen Referenzen oder Versionsänderungen einführen. |

## Analysewarnungs-Matrix

Die Inventur erfolgt nach `dotnet clean` und `dotnet restore` anhand vollständiger, frischer Debug- und Release-Builds. Die CI-Ausnahmeliste (insbesondere `BL0008`) ist kein Ersatz für die Befundaufnahme. Jede tatsächlich ausgegebene Diagnose erhält im Projektbeleg eine eigene Zeile mit Diagnose-ID und Meldung, Datei/Zeile, Konfiguration, Entscheidung (`behoben` oder `bewusst unverändert`), Maßnahme, fachlichem Risiko, Testnachweis und Dokumentationsort. Eine Diagnoseklasse ohne frischen Befund wird mit beiden Build-Logs als „kein Befund“ dokumentiert; es wird kein Befund vorweg behauptet.

| Diagnoseklasse / Fundstellen | Entscheidung | Technische Maßnahme | Fachliches Risiko | Testnachweis | Dokumentationsort |
|---|---|---|---|---|---|
| `CS0618`: Inventur nennt die früheren `EditContext.Validate()`-Aufrufe in `TVShowDetails.razor` und `MovieCollectionDetails.razor`; frische Logs müssen zeigen, ob diese oder andere veraltete Aufrufe noch Warnungen auslösen. | Bei Warnungsbefund `behoben`; ohne Befund `bewusst unverändert` mit Lognachweis. | Jede tatsächliche Fundstelle auf die vorgesehene Ersatz-API (insbesondere asynchrones `ValidateAsync()`) umstellen; fachliche Validierungsreihenfolge und Fehlermeldungen erhalten. | Ungültige Formulare könnten abgesendet werden oder Validierungsfehler könnten nicht mehr rechtzeitig/sichtbar erscheinen. | Frische Debug-/Release-Logs; vorhandene Formular-/Komponententests und erforderlichenfalls fokussierter Regressionstest für asynchrone Validierung. | Schritt-5-Projektbeleg: Abschnitt Analysewarnungen, mit Datei/Zeile und Logreferenz. |
| `BL0008`: zwölf Account-Pages mit `[SupplyParameterFromForm]` und `Input = new()` sind zu prüfen: `Components/Account/Pages/ResetPassword.razor`, `ExternalLogin.razor`, `LoginWith2fa.razor`, `Register.razor`, `ForgotPassword.razor`, `LoginWithRecoveryCode.razor`, `Manage/ChangePassword.razor`, `Manage/DeletePersonalData.razor`, `Manage/Email.razor`, `Manage/EnableAuthenticator.razor`, `Manage/Index.razor`, `Manage/SetPassword.razor`. Tatsächliche Warnungsfundstellen sind anhand frischer Builds zu bestätigen. | Für jeden bestätigten Befund `behoben`; nur ein einzeln belegter Sonderfall darf `bewusst unverändert` bleiben und muss begründet werden. | Auf betroffenen Pages Initializer `= new()` durch das Microsoft-Muster `= default!` ersetzen und `Input` sicher in `OnInitialized`/`OnInitializedAsync` mit `Input ??= new();` initialisieren. Keine Änderung an Formularnamen, Bindings, Validierung oder Submit-Verhalten. | Fehlende Initialisierung kann Formular-Rendering, Modellbindung oder POST-Verarbeitung brechen; eine semantische Formularänderung ist ausdrücklich nicht beabsichtigt. | Frische Debug-/Release-Logs müssen alle behobenen `BL0008`-Warnungen verschwinden lassen; Playwright-Register-Happy-Path plus bestehende/fokussierte Tests betroffener Account-Flows. | Schritt-5-Projektbeleg: einzelne `BL0008`-Fundstellen und Zuordnung der betroffenen Pages; Testlog und E2E-Artefaktpfad. |
| `BL0012`: konkrete Komponenten-/Zeilen aus Schritt-2-Änderungen sowie alle frischen Buildmeldungen; Inventur ordnet die Änderung dem Entfernen redundanter `StateHasChanged()`-Aufrufe nach Event-Handlern zu. | Jeden frischen Befund separat als `behoben` oder `bewusst unverändert` entscheiden. | Tatsächliche Aufrufstellen gegen Event-Lifecycle und Microsoft-Diagnose prüfen; keine pauschale Entfernung/Unterdrückung, UI-Aktualisierung nur bei nachgewiesen redundantem Aufruf bewahren. | Veraltete oder ausbleibende UI-Aktualisierung nach Nutzeraktionen. | Betroffene bUnit-/Komponententests; bei sichtbarem Benutzerfluss Playwright-E2E und frische Debug-/Release-Logs. | Schritt-5-Projektbeleg: Diagnosezeile pro Fundstelle. |
| `BL0013`: konkrete auth-abhängige Komponente aus Schritt 2, einschließlich `MediaSourceDetailsViewModel`-Übergabe; die Inventur beschreibt `[CascadingParameter] Task<AuthenticationState>`, Auswertung in `OnParametersSetAsync` und sichtbare Admin-UI-Aktualisierung nach Identity-Revalidierung. | Bereits umgesetzter Schritt-2-Fix wird als `behoben` dokumentiert, falls aktuelle Quelle/Build dies bestätigen; jede weitere Fundstelle separat entscheiden. | Auth-State bei Parameteränderung neu auswerten; UI-Abhängigkeiten aktualisieren. Dies ist eine sichtbare Korrektur gegenüber zuvor veralteter Admin-Anzeige und darf nicht als rein verhaltensneutral dargestellt werden. Serverautorisierung bleibt unabhängig maßgeblich. | UI kann Berechtigungen falsch anzeigen; die Anzeige allein darf jedoch nie Schutz ersetzen. | Gezielter Revalidierungs-/Komponententest; bei betroffener UI-Änderung Playwright-Sichtprüfung; HTTP-Autorisierungstests separat. | Schritt-5-Projektbeleg: `BL0013`-Fundstelle, Verhaltensabweichung und getrennte UI-/Servernachweise. |
| `BL0016`: konkrete JS-Interop-Fundstellen aus Schritt 2, insbesondere `JSRuntimeExtensions.cs` und `VideoPlayer.razor`, plus frische Buildmeldungen. | Jeden Befund einzeln als `behoben` oder technisch/fachlich begründet `bewusst unverändert` entscheiden. | JS-Interop-/Disconnect-Behandlung anhand Diagnose und vorhandener Helfer prüfen; Mehrfachaufrufpfad in `VideoPlayer.razor` nicht ohne Verhaltensbeleg semantisch abändern. | Fehler bei Circuit-Disconnect oder doppelte/fehlende Player-Aktionen. | Betroffene Komponententests, JS-Interop-Tests und bei sichtbarem Ablauf E2E; Debug-/Release-Logs. | Schritt-5-Projektbeleg: `BL0016` je Fundstelle und Testreferenz. |
| Alle sonstigen, erst in den frischen Debug-/Release-Builds gefundenen Compiler-, Analyzer- oder Deprecation-Diagnosen (je tatsächlicher ID und Datei/Zeile einzeln, keine Sammelentscheidung). | Pro Fundstelle verpflichtend `behoben` oder `bewusst unverändert`; der Grund für eine unveränderte Diagnose und die Prüfung auf beide Konfigurationen sind einzutragen. | Ursache und empfohlene Ersatz-/Abhilfemaßnahme verifizieren; nur relevante Stellen anpassen, keine Warnungsunterdrückung, kein `NoWarn`-/`WarningsNotAsErrors`-Ausbau. | Hängt von der Diagnose ab; Risiko und möglicher Effekt auf Benutzer-/HTTP-Verhalten sind pro Fundstelle konkret zu benennen. | Frische vollständige Debug-/Release-Builds plus passender fokussierter Test; wenn keine Verhaltensänderung entsteht, Buildlog als Nachweis, nicht als Ersatz für den Risikoeintrag. | Schritt-5-Projektbeleg: dynamisch erweiterte Einzelzeilenmatrix mit Log-/Testpfad. |

## Migrationsleitfaden-Checkliste

Der offizielle Leitfaden wird zusätzlich zur Breaking-Change-Matrix Punkt für Punkt bewertet und im Projektbeleg mit Quelle/Prüfung abgelegt.

| Leitfadenhinweis | Vorläufige Bewertung und Prüfpfad |
|---|---|
| SDK-Update in `global.json` | Bereits auf 11.0.101 gepinnt; SDK-Pin/roll-forward-Einstellung beim Abschluss verifizieren. |
| Zielframework `net11.0` | Bereits für Web-, Client- und Testprojekte inventarisiert; jede Projektdatei bestätigen. |
| `Microsoft.AspNetCore.*`, `Microsoft.EntityFrameworkCore.*`, `Microsoft.Extensions.*`, `System.Net.Http.Json` auf 11.0.0+ | Paketmatrix/Restoregraph aller relevanten Projekte abgleichen; bekannte 11.0.1-Pins und separat versioniertes IdentityModel 8.23.0 nicht verwechseln. |
| Blazor-Release-Notes und Inline-JS-Handler aus dem `NavMenu`-Template | Aktuelles `NavMenu.razor` enthält keinen Inline-`onclick`-Toggler; CSP-/JS-Modul-Hinweis prüfen und im Regelfall ohne Änderung als erledigt dokumentieren. |
| QuickGrid: URL-basierte Sortierung/Paginierung und Link-Markup | Keine `QuickGrid`-Verwendung inventarisiert; erneute gezielte Suche und Einzelentscheidung. |
| Experimental-Validation-Attribute und ASP0029-Workarounds | Nach `ValidatableTypeAttribute`, `SkipValidationAttribute`, `Microsoft.Extensions.Validation.Embedded` und ASP0029-Suppressionen suchen. |
| Automatischer CSRF-Schutz | Einschlägig: `UseAntiforgery()` und Identity-SSR-Endpunkte sind vorhanden. Middleware-Metadaten, explizite Ausnahmen und direkte Formular-/API-Aufrufe vergleichen. JSON-Bindungsendpunkte nicht pauschal als betroffen einstufen. |
| F# MVC-Migration | Nicht anwendbar, da die Webanwendung C# verwendet; im Beleg anhand der Projektdateien festhalten. |
| OpenAPI 3.x / Transformer-Objektmodell | Keine OpenAPI-Generierung oder Transformer inventarisiert; Projekt-/Paket-/Endpoint-Suche belegen. Die API-Vertragsdokumentation allein ist kein OpenAPI-Generator. |

## Programmabläufe

### Quellen- und Befundprüfung

1. Offizielle Quellen erneut abrufen, Abrufdatum festhalten und die oben aufgeführten ASP.NET-Core- und Extensions-Einträge unverändert als einzelne Zeilen in den Projektbeleg übertragen.
2. Für jede Zeile Projektcode, Paketgraph, Middleware, Konfiguration und Tests prüfen; endgültig `Ja` oder `Nein` entscheiden und Fundstelle/Negativprüfung plus Maßnahme/Nachweis eintragen.
3. Die Migrationsleitfaden-Checkliste und die EF-Core-11-Abgrenzung ergänzen. Die Datenhaltungs-Matrix aus Schritt 4 wird nur präzise referenziert.

Beteiligte Bereiche: `VideoWebPlayer/Program.cs`, `VideoWebPlayer/Extensions/ServiceCollectionExtensions.cs`, `VideoWebPlayer/Extensions/WebApplicationExtensions.cs`, `VideoWebPlayer/Extensions/LocalConfigurationExtensions.cs`, Identity-/Controller-Endpunkte, Blazor-Komponenten, `VideoWebPlayer.Client` und deren Tests.

### Schritt-2-Ersatz-APIs und auth-abhängige UI

1. Die früheren `CS0618`-Befunde (`EditContext.Validate()` an den TV- und Film-Metadatenformularen) gegen die aktuellen `ValidateAsync()`-Aufrufe und deren asynchrone Validierungs-/Fehleranzeige prüfen.
2. `BL0012`-Änderungen (entfernte redundante `StateHasChanged()`-Aufrufe nach Event-Handlern) auf unveränderte UI-Aktualisierung prüfen.
3. Den tatsächlichen `BL0013`-Fix nachvollziehen: `[CascadingParameter] Task<AuthenticationState>`, Neuberechnung auth-abhängiger Felder in `OnParametersSetAsync` und Übergabe des Auth-Status an `MediaSourceDetailsViewModel`. Die sichtbare Korrektur nach Security-Stamp-Änderung oder gelöschtem Benutzer — „Nicht autorisiert“/Anmeldehinweis statt veralteter Admin-Anzeige — wird explizit dokumentiert. Serverseitige Rechteprüfung wird separat getestet und nicht als durch diese UI-Korrektur verändert beschrieben.
4. `BL0016`-Behandlung von JS-Interop und `JSDisconnectedException` einschließlich der gemeinsamen Helfer bewerten; den bewusst nicht vereinheitlichten Mehrfachaufrufpfad in `VideoPlayer.razor` nicht durch eine semantisch abweichende Vereinfachung ersetzen.
5. Den Schritt-2-IdentityModel-Pin (`IdentityModelVersion` für JWT/OIDC-Pakete auf 8.23.0) und das Fehlen eines OIDC-Handlers getrennt dokumentieren; keine neue Paketversion ohne einschlägigen Befund.

Beteiligte Fundstellen: `TVShowDetails.razor`, `MovieCollectionDetails.razor`, betroffene Blazor-Komponenten, `MediaSourceDetailsViewModel.cs`, `JSRuntimeExtensions.cs`, `VideoPlayer.razor`, `VideoWebPlayer.csproj` sowie vorhandene bUnit-/E2E-Tests.

### Serverseitige Berechtigungen und reale HTTP-Abnahme

1. Bestehende negative HTTP-Tests nach Authentifizierungsart, Endpunkt und Ergebnis inventarisieren. `ApiDocumentationContractTests_Runtime`, `ProgramGuideE2ETests`, `LiveStreamE2ETests` und `EpisodesBackgroundImageAccessTokenE2ETests` sind gegen die Bearer-/HTTP-Filterpfade abzugleichen.
2. `BackupsControllerAuthorizationTests` und `UpdatesControllerAuthorizationTests` sichern derzeit die Policy-/Route-Metadaten, nicht den vollständigen HTTP-Ablehnungspfad. Daher direkte HTTP-Tests für unauthentifizierte und authentifizierte Nicht-Administratoren an mindestens einem repräsentativen `AdminOnly`-Endpunkt ergänzen; vorhandene Endpunktabdeckung für jeden weiteren geschützten Controller dokumentieren.
3. Mindestens eine reale lokale Anwendung mit temporärer Datenbank und expliziter Testkonfiguration starten und über Loopback-HTTP direkt auf geschützte Schnittstellen zugreifen: ohne Cookie/Bearer sowie mit gültiger Anmeldung ohne Admin-Claim. Status-/Redirect-Vertrag und Antwortinhalt gegen die tatsächlich vorgesehene Semantik prüfen. `WebApplicationFactory`-Tests ergänzen, ersetzen aber diesen kontrollierten Anwendungsstart nicht.
4. Berechtigungen bleiben serverseitig verbindlich; UI-Sichtbarkeit oder `AuthorizeView` ist kein Autorisierungsnachweis.

Beteiligte Testbereiche: `ApiDocumentationContractTests_Runtime`, `BackupsControllerAuthorizationTests`, `UpdatesControllerAuthorizationTests`, `ApiTokenConfigurationTests`, `ApiTokenScopeTests`, die benannten HTTP-E2E-Klassen und Controller-Autorisierung.

### Modell-, Warnungs- und CI-Prüfung

1. Nach einer konkreten Identity-/Modelländerung `dotnet ef migrations has-pending-model-changes` ausführen. Nur bei belegter Modelländerung eine Migration erzeugen; bei neuer Tabelle/Spalte `VideoWebPlayerBackupData.OptionalRestoreTables` bzw. `OptionalRestoreColumns` und einen Alt-Backup-Regressionstest gegen echtes SQLite ergänzen. Bei keiner Modelländerung: keine Migration.
2. Vor den Warnungsberichten `dotnet clean` und `dotnet restore` ausführen, danach vollständige Debug- und Release-Builds (keine inkrementellen Leerlauf-Builds) erstellen und alle Obsolete-/Deprecation-Befunde aus den vollständigen Buildausgaben getrennt auswerten, nicht nur aus der CI-Ausnahmeliste. Pro Befund ID, Message, Datei, Konfiguration und Entscheidung `behoben` oder `begründet unverändert` dokumentieren. Keine neuen `WarningsNotAsErrors`-/`NoWarn`-Ausnahmen ergänzen und keine Warnungen unterdrücken. Die bestehende `BL0008`-Ausnahme wird nach der unten festgelegten bedingten Regel behandelt.
3. PR-Pflichtjobs lokal in `artifacts/ci-schritt5` nachstellen: Formatprüfung, Vulnerability-Scan, Debug-Analyse, Release-Testprojekt-Build, reguläre Release-Tests mit Cobertura und ReportGenerator, 70%-Line-Coverage-Schwelle. Alle Testresultate/Coverage explizit in diesem Artefaktordner ablegen; `VideoWebPlayer.Tests/TestResults` bleibt unverändert.
4. Zusätzlich `dotnet build VideoPlayer.sln` in Debug und Release sowie `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` ohne Filter gemäß DoD ausführen. Flaky-Fehler nach Repository-Regel einzeln wiederholen und berichten; keine Tests deaktivieren oder abschwächen.
5. `detect-backmerge`/`no-pending-backmerge`/`gh`-Abfragen als lokal nicht reproduzierbare GitHub-Kontext-Gates im Beleg `nicht anwendbar` markieren, nicht als bestanden. Die best-effort `OsInterface`-Lane ist kein Pflichtgate; der volle Testlauf bleibt ein zusätzlicher DoD-Nachweis.
6. Permanente Ergebnisse, Abweichungen und Artefaktpfade in den Projektbeleg übernehmen; erst danach eigene temporäre Dateien unter `artifacts/ci-schritt5` aufräumen.

Die folgenden Befehle entsprechen den lokalen, runnerunabhängigen PR-Gates; die Test-/Coverage-Ausgabe wird abweichend vom GitHub-Runner in den isolierten Schritt-5-Ordner geschrieben:

| PR-Gate | Lokaler Befehl / Abweichung |
|---|---|
| Restore | `dotnet restore VideoPlayer.sln` |
| Format | `dotnet format VideoPlayer.sln --verify-no-changes --no-restore --severity error` |
| Security-Scan | `dotnet list VideoPlayer.sln package --vulnerable --include-transitive`; Ergebnis analog zur Composite Action auswerten und Scanlog unter `artifacts\ci-schritt5` sichern. |
| Statische Analyse | `dotnet build VideoPlayer.sln -c Debug --no-restore -p:TreatWarningsAsErrors=true` mit dem `WarningsNotAsErrors`-Wert aus der aktuellen Branch-Version von `.github/workflows/pr-staging-ci.yml` ausführen. Die Workflow-Definition ist die maßgebliche Quelle; keinen eingefrorenen Wert aus diesem Plan übernehmen. Wenn frische Debug-/Release-Logs keine `BL0008`-Befunde mehr enthalten (weil keine auftreten oder alle bestätigten Fundstellen behoben sind), `BL0008` aus der Workflow-Ausnahme entfernen und den erklärenden Workflow-Kommentar aktualisieren. Bleibt ein einzelner Befund ausnahmsweise begründet bestehen, `BL0008` beibehalten und Fundstelle, Begründung, Risiko und Nachweis dokumentieren. |
| Release-Testbuild | `dotnet build VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-restore -c Release -p:NoWarn=NU1903` (nur die bestehende Workflow-Konfiguration; separate Obsolete-Inventur ohne Warnungsausnahmen ausführen). |
| Reguläre Release-Tests | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --filter "Category!=E2E&Category!=OsInterface" --collect:"XPlat Code Coverage" --results-directory artifacts\ci-schritt5\regular --logger "trx;LogFileName=test-results.trx" --logger "console;verbosity=normal"` |
| Coverage-Report | Bei Bedarf `dotnet tool install -g dotnet-reportgenerator-globaltool --version 5.6.3`; ReportGenerator-Input ausschließlich `artifacts\ci-schritt5\regular\**\coverage.cobertura.xml`, Ausgabe `artifacts\ci-schritt5\coverage-report`; die in `Summary.txt` ausgewiesene Line Coverage muss mindestens 70% betragen. |
| Volle Testsuite zusätzlich zum PR-Gate | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --results-directory artifacts\ci-schritt5\full-tests`; kein Category-Filter. |
| Back-merge-/`gh`-Gates | Nicht lokal als bestanden ausgeben: Abhängigkeit von PR-Merge-Commit, `origin/main`-Beziehung und GitHub-PR-Abfrage im Bericht als `nicht anwendbar` erklären. |

Beteiligte Bereiche: `.github/workflows/pr-staging-ci.yml`, `.github/actions/security-scan/action.yml`, `VideoPlayer.sln`, `VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj`, EF-Migrationswerkzeuge und Projektbeleg.

## Neue Klassen

Keine neuen Produktivklassen vorgesehen. Produktivcode ist ausschließlich für die bedingte `BL0008`-Korrektur in den zwölf benannten Account-Razor-Dateien eingeplant, wenn frische Builds dort einen Befund bestätigen; jede weitere Produktivänderung erfordert einen konkreten Befund in der Breaking-Change-Matrix. Testseitig sind ausdrücklich diese neuen Klassen geplant:

| Klasse | Typ | Zweck |
|--------|-----|-------|
| `AuthenticationAuthorizationHttpTests` | Testklasse | Reale Loopback-HTTP-Abnahme der geschützten Endpunkte mit isolierter SQLite-Testfixture. |
| `AccountRegisterPageE2ETests` | E2E-Testklasse | Registrierungshappy-path und Passwortvalidierung im echten Browser einschließlich Screenshot- und Bounding-Prüfung. |

Keine neue Drittanbieter-Abhängigkeit ist vorgesehen.

## Änderungen an bestehenden Klassen

Produktiv geplant sind ausschließlich bedingte `BL0008`-Anpassungen in den folgenden zwölf Account-Razor-Dateien, jeweils nur dort, wo frische Debug-/Release-Builds den Befund bestätigen: `Components/Account/Pages/ResetPassword.razor`, `ExternalLogin.razor`, `LoginWith2fa.razor`, `Register.razor`, `ForgotPassword.razor`, `LoginWithRecoveryCode.razor`, `Manage/ChangePassword.razor`, `Manage/DeletePersonalData.razor`, `Manage/Email.razor`, `Manage/EnableAuthenticator.razor`, `Manage/Index.razor` und `Manage/SetPassword.razor`. Den Initializer `= new()` durch `= default!` ersetzen und `Input` sicher in `OnInitialized`/`OnInitializedAsync` mit `Input ??= new();` initialisieren, ohne Formularsemantik zu ändern. Darüber hinausgehende Produktivcodeänderungen sind nur bei einem konkreten, in der Matrix belegten Befund geplant.

Die übrigen Matrixzeilen bleiben Prüfbereiche; eine Änderung ist jeweils nur bei einem konkreten Befund geplant:

- `LocalConfigurationExtensions` / Konfigurationstests: Fehler-, Reload- oder Datei-Watcher-Verhalten.
- `ServiceCollectionExtensions` / `WebApplicationExtensions`: Authentication-, Authorization-, CSRF-, Hosting- oder Middleware-Verhalten.
- Identity-Account-Endpunkte und Authentifizierungsdienste: Login-, externer Login- oder Cookie-/Token-Antworten.
- geschützte Controller und HTTP-Integrationstests: unveränderte serverseitige Ablehnung.
- betroffene Blazor-Komponenten/Services: nur bei nachgewiesener UI-Verhaltensänderung.
- Backup-Datenstruktur und Migrationen: nur bei tatsächlich erforderlichem Modellunterschied.

## Datenbankmigrationen

Keine Migration vorab geplant. `dotnet ef migrations has-pending-model-changes` ist der Entscheidungspunkt. Falls ein Breaking-Change-Fix das Identity-Modell tatsächlich ändert:

| Migrationsname | Betroffene Tabellen/Spalten | Beschreibung |
|---|---|---|
| Nur bei nachgewiesener Modelländerung festlegen | Konkret aus EF-Modellvergleich ableiten | Migration erst nach belegtem Befund erzeugen; neue Strukturen in `VideoWebPlayerBackupData.OptionalRestoreTables`/`OptionalRestoreColumns` eintragen und Alt-Backup-Restore gegen echtes SQLite regressionsprüfen. |

Die vollständige Datenhaltungsprüfung aus Schritt 4 wird nicht wiederholt; maßgeblicher Referenzbeleg ist `docs/projects/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak/ef-core-11-verhalten-schritt-4.md`.

## Validierungsregeln

Keine neuen Endanwender-Eingaben. Bestehende Eingaben, Credentials, Cookie-/Tokenregeln, Antiforgery-Ausnahmen und HTTP-Status-/Redirect-Verträge werden gegen ihre aktuelle Implementierung geprüft; Testfixtures verwenden nur explizite temporäre Daten.

## Konfigurationsänderungen

Keine neuen Endanwenderkonfigurationen. Vorhandene `Jwt`, API-Key, Identity-Cookie, `appsettings.Local.json`, Hosting- und CSRF-Einstellungen werden nur bei einem konkreten Befund geändert; keine neue Unterdrückungs- oder Warnungsausnahmekonfiguration.

## Seiteneffekte und Risiken

- **Auth-abhängige UI:** Der echte `BL0013`-Fix aus Schritt 2 hat die Oberfläche im laufenden Circuit sichtbar korrigiert, wenn Identity-Revalidierung einen geänderten Security-Stamp oder gelöschten Benutzer erkennt. Das ist keine neue serverseitige Berechtigungsänderung. Der Abschlussbericht muss diese Abweichung zur ursprünglichen „Verhalten bleibt gleich“-Formulierung offen benennen.
- **Berechtigungen:** Attribut-/Policy-Tests allein belegen keinen HTTP-Schutz. Fehlende echte HTTP-Negativtests für `AdminOnly` sind gezielt zu schließen; bestehende 401/403-Tests anderer Auth-Pfade dürfen nicht als Beleg für Admin-Verhalten umgedeutet werden.
- **Veraltet-Hinweise:** Ein inkrementeller Leerlauf-Build zeigte in Schritt 2 fälschlich keine Befunde. Deshalb Debug und Release frisch ausführen und alle Befunde vollständig protokollieren.
- **CI-Ausgabe:** CI nutzt standardmäßig `VideoWebPlayer.Tests/TestResults`; Schritt 5 muss seine eigenen Ergebnisverzeichnisse setzen und dieses geschützte Verzeichnis unberührt lassen.
- **Migration/Backup:** Eine vorsorgliche Identity-Schemamigration ist ausgeschlossen; erforderliche neue Tabellen/Spalten ziehen Backup-Optionalstruktur und Alt-Backup-Test nach sich.
- **Externe Quellen:** Die .NET-11-Gesamtübersicht kennzeichnet sich als Work in Progress. Die verbindliche Prüfliste dieses Schritts bleibt die dedizierte ASP.NET-Core-11-Übersicht plus die Extensions-Sektion; andere .NET-Bereiche sind nur bei konkret einschlägiger Identity-/Hosting-Abhängigkeit aufzunehmen.
- **UI-Abnahme:** `AccountRegisterPageE2ETests` samt Screenshots und Sichtprüfung ist für den BL0008-Account-Formularbefund konkret eingeplant; bei zusätzlichen UI-/Blazor-Codeänderungen kommen deren jeweilige Flows hinzu. Entsteht außerhalb dieses Formularpfads keine weitere UI-Änderung, wird das im Abschlussbericht ausdrücklich festgehalten.
- **Abhängigkeiten:** Keine zusätzlichen Pakete geplant. Sollte ein Matrixbefund ein Drittanbieterpaket zwingend machen, ist dessen Lizenz vor Aufnahme zu prüfen.

## Querschnitts-Fundstellenliste

Jede in `inventory/querschnitt.md` genannte Authentifizierungs-/Autorisierungsfundstelle aus den Tabellen ist einzeln aufgeführt. Die darunter in Prosa benannten HttpClient-, Client-, Middleware-, Status- und Testfundstellen sind zur Prüfung ebenfalls in einzeln nachvollziehbare Zeilen aufgeteilt. „Bewusst unverändert“ bedeutet, dass der vorhandene Vertrag erhalten bleibt; ein konkreter .NET-11-Befund hat Vorrang und kann die Zeile auf „zu prüfen/migrieren“ ändern. Jede Zeile erhält im Projektbeleg eine Fundstellenprüfung und den dort genannten Nachweis.

| Gruppe | Fundstelle | Entscheidung, Begründung und geplanter Nachweis |
|---|---|---|
| Auth/Policy | `VideoWebPlayer/Extensions/ServiceCollectionExtensions.cs:67-69` | **Bewusst unverändert:** `AdminOnly` muss weiter `IsAdmin=True` verlangen. Policy-Registrierung nachvollziehen und durch authentifizierten Nicht-Administrator-HTTP-Test am Backup-Endpunkt belegen. |
| Auth/Schemes | `VideoWebPlayer/Extensions/ServiceCollectionExtensions.cs:84-124` | **Zu prüfen/migrieren:** Cookie-Default, External-Sign-In und JWT-Validierung sind zentrale .NET-11-Angriffsflächen. Schemes/Issuer/Audience/Expiry/SigningKey und Hub-Query-Ausnahme kontrollieren; HTTP-Abnahmen dokumentieren und nur bei konkretem Verhaltensbefund anpassen. |
| Auth/Cookies | `VideoWebPlayer/Extensions/ServiceCollectionExtensions.cs:126-158` | **Bewusst unverändert:** Cookie-Namen, Flags, Pfade und Lebensdauer sind bestehender Browservertrag. Registrierte Optionen gegen aktuellen Bestand vergleichen und Login-/AccessDenied-Redirects im Loopback-Test erfassen. |
| Identity | `VideoWebPlayer/Extensions/ServiceCollectionExtensions.cs:165-168` | **Zu prüfen/migrieren:** Confirmed Account, EF Stores, SignInManager und Tokenanbieter auf einschlägige Identity-Änderungen prüfen; Registrierungs-E2E und bedingte EF-Modellprüfung als Nachweis. |
| Pipeline | `VideoWebPlayer/Extensions/WebApplicationExtensions.cs:116-121` | **Zu prüfen/migrieren:** Reihenfolge Authentication/Authorization, Backup-/Restore-/First-User- und Antiforgery-Middleware kann HTTP-Verhalten beeinflussen. Kaltstart sowie HTTP-401-/Cookie-Challenge-/AccessDenied-Tests belegen Reihenfolge und Vertrag. |
| SignalR | `VideoWebPlayer/Extensions/WebApplicationExtensions.cs:131-132` | **Bewusst unverändert:** MediaUpdate-Hub bleibt authentifiziert und JWT-geschützt; Hub-Mapping und bestehende Hub/Auth-Tests prüfen, ohne Query-Token-Scope auszudehnen. |
| Bearer-Filter | `VideoWebPlayer/Controllers/Attributes/BearerTokenCheckAttribute.cs:20-58` | **Zu prüfen/migrieren:** Fehlender/ungültiger Token muss 401 liefern; direkte `GET /api/items`-Abnahme über Loopback muss exakt Filterstatus und Antwortvertrag belegen. |
| Admin-Controller | `VideoWebPlayer/Controllers/UpdatesController.cs:13` | **Bewusst unverändert:** `AdminOnly` serverseitig erhalten; Metadaten-/HTTP-Tests plus vorhandene Updates-Tests belegen Policy und tatsächliche Ablehnung. |
| Admin-Controller | `VideoWebPlayer/Controllers/BackupsController.cs:15` | **Bewusst unverändert:** `AdminOnly` serverseitig erhalten; echte Loopback-Cookie-Challenge und bestätigter Nicht-Admin gegen den Upload-Endpunkt prüfen. |
| Bearer-Controller | `VideoWebPlayer/Controllers/AdminSourcesController.cs:13` | **Bewusst unverändert:** Filter auf dem Controller bleibt Schutzgrenze; Attribut-/Routeprüfung und repräsentative Bearer-401-Abdeckung dokumentieren. |
| Bearer-Controller | `VideoWebPlayer/Controllers/ActorsController.cs:16` | **Bewusst unverändert:** Bearer-Filterzuordnung erhalten; Controller-/API-Vertragstest dokumentieren. |
| Bearer-Controller | `VideoWebPlayer/Controllers/ContinueWatchingController.cs:16` | **Bewusst unverändert:** Bearer-Filterzuordnung erhalten; Controller-/API-Vertragstest dokumentieren. |
| Bearer-Controller | `VideoWebPlayer/Controllers/EpisodesController.cs:15` | **Bewusst unverändert:** Bearer-Filter und weitere Statusverträge erhalten; HTTP-Contract-/Controller-Tests mit 401 und vorhandenen fachlichen Antworten prüfen. |
| Bearer-Controller | `VideoWebPlayer/Controllers/FavoritesController.cs:12` | **Bewusst unverändert:** Bearer-Filterzuordnung erhalten; Controller-/API-Vertragstest dokumentieren. |
| Bearer-Controller | `VideoWebPlayer/Controllers/HomeController.cs:11` | **Bewusst unverändert:** Bearer-Filterzuordnung erhalten; Controller-/API-Vertragstest dokumentieren. |
| Bearer-Controller | `VideoWebPlayer/Controllers/ItemsController.cs:15` | **Zu prüfen/migrieren:** Repräsentativer Filterpfad für `GET /api/items`; Loopback-Test auf exakt 401 und dokumentierten Antwortkörper ist Pflicht. |
| Bearer-Controller | `VideoWebPlayer/Controllers/LiveStreamController.cs:20` | **Bewusst unverändert:** Bearer-Filterzuordnung erhalten; vorhandene Live-Stream-E2E-/Controller-Tests gegen Statusvertrag prüfen. |
| Bearer-Controller | `VideoWebPlayer/Controllers/PicturesController.cs:15` | **Bewusst unverändert:** Bearer-Filterzuordnung erhalten; Controller-/API-Vertragstest dokumentieren. |
| Bearer-Controller | `VideoWebPlayer/Controllers/PlaylistsController.cs:19` | **Bewusst unverändert:** Bearer-Filterzuordnung und fachliche Authorization bleiben; vorhandene Playlist-Auth-/Clienttests abgleichen. |
| Bearer-Controller | `VideoWebPlayer/Controllers/ProgramGuideController.cs:15` | **Bewusst unverändert:** Bearer-Filterzuordnung erhalten; ProgramGuide-HTTP-/E2E-Tests abgleichen. |
| Bearer-Controller | `VideoWebPlayer/Controllers/SourceGenresController.cs:18` | **Bewusst unverändert:** Bearer-Filterzuordnung erhalten; Controller-/API-Vertragstest dokumentieren. |
| Bearer-Controller | `VideoWebPlayer/Controllers/SourcesController.cs:14` | **Bewusst unverändert:** Bearer-Filterzuordnung erhalten; Controller-/API-Vertragstest dokumentieren. |
| Bearer-Controller | `VideoWebPlayer/Controllers/SourceIconsController.cs:13` | **Bewusst unverändert:** Bearer-Filterzuordnung erhalten; Controller-/API-Vertragstest dokumentieren. |
| Bearer-Controller | `VideoWebPlayer/Controllers/UnlockedMediaController.cs:15` | **Bewusst unverändert:** Bearer-Filterzuordnung und Entsperrverhalten erhalten; bestehende Controller-/Mehrbenutzertests abgleichen. |
| Identity-Routen | `VideoWebPlayer/Components/Account/IdentityComponentsEndpointRouteBuilderExtensions.cs:28-102` | **Zu prüfen/migrieren:** Login/Logout/External Login, SignInManager, Redirect/Challenge und einzelne Antiforgery-Ausnahmen prüfen; Register-/Login-E2E und exakte HTTP-Redirectverträge belegen, keine Ausnahme pauschal entfernen. |
| Identity-Management | `VideoWebPlayer/Components/Account/IdentityComponentsEndpointRouteBuilderExtensions.cs:106 ff.` (`/Account/Manage`-Gruppe) | **Bewusst unverändert:** autorisierte Managementgruppe bleibt geschützt; Routen-/Authorizationprüfung sowie betroffene Manage-Page-Tests belegen. |
| Blazor-Router | `VideoWebPlayer/Components/Routes.razor:4-7` | **Bewusst unverändert:** `AuthorizeRouteView` und `RedirectToLogin`-Verhalten erhalten; Redirect-E2E/Komponententest dokumentieren. |
| Auth-Service-Vertrag | `VideoWebPlayer/Services/Authentication/IAuthService.cs:59-90` | **Bewusst unverändert:** Claims-/Tokenservice-Schnittstelle und User-ID/E-Mail/Name/Admin-Aussagen nicht ändern; vorhandene Token-/Scope-Tests belegen. |
| Auth-Service-Vertrag | `VideoWebPlayer/Services/Authentication/IAuthService.cs:163-195` | **Bewusst unverändert:** Passwortsign-in und Administratorprüfung für Impersonation bleiben serverseitig wirksam; vorhandene Auth-/Impersonationstests belegen. |
| Impersonation-Client | `VideoWebPlayer/Services/Authentication/InternalVideoWebPlayerClient.cs:44-166` | **Zu prüfen/migrieren:** Token pro Web-Benutzer für GET/POST/PUT/PATCH/DELETE und optionale Playlist-Navigation auf Authorization-Verhaltensänderungen prüfen; Impersonation- und Nicht-Admin-HTTP-Nachweise vergleichen. |
| HttpClient-Registrierung | `VideoWebPlayer/Extensions/ServiceCollectionExtensions.cs:171-194` (`Internal`) | **Bewusst unverändert:** User-Agent und optionaler Web-API-Key sind bestehende Service-zu-API-Verträge; DI-Registrierung und Client-Header-Tests prüfen, keinen Key neu erzeugen. |
| HttpClient-Registrierung | `VideoWebPlayer/Extensions/ServiceCollectionExtensions.cs:171-194` (`FfmpegTools`) | **Bewusst unverändert:** benannter Client bleibt zweckgebunden; Registrierung und bestehende Download-Service-Tests prüfen. |
| HttpClient-Registrierung | `VideoWebPlayer/Extensions/ServiceCollectionExtensions.cs:171-194` (`Tmdb`) | **Bewusst unverändert:** benannter Client bleibt zweckgebunden; Registrierung und vorhandene TMDB-Service-Tests prüfen. |
| HttpClient-Registrierung | `VideoWebPlayer/Extensions/ServiceCollectionExtensions.cs:243` (scoped Standard-HttpClient) | **Zu prüfen/migrieren:** BaseAddress aus Navigation/Request inkl. PathBase oder `App:BaseUrl` auf unveränderte Auflösung prüfen; PathBase-/URI-Resolution-Tests belegen. |
| HttpClient-Nutzung | `VideoWebPlayer/Services/FfmpegToolDownloadService.cs:271` | **Bewusst unverändert:** Download-Request und Fehlerabbildung beibehalten; Service-Tests bei Änderungen am Clientverhalten ausführen. |
| HttpClient-Nutzung | `VideoWebPlayer/Services/TmdbAgeRatingService.cs:178` | **Bewusst unverändert:** externe Altersfreigaben-Anfrage beibehalten; Service-Tests/HTTP-Fehlerabbildung prüfen. |
| HttpClient-Nutzung | `VideoWebPlayer/Services/MediaSourceClassifier.cs:69` | **Bewusst unverändert:** injizierten HttpClient weiterhin nutzen; Klassifizierungs-/HTTP-Fehlertests abgleichen. |
| HttpClient-Nutzung | `VideoWebPlayer/Services/Updates/VideoWebPlayerUpdateSourceFactory.cs:39` | **Zu prüfen/migrieren:** direkt erzeugter HttpClient mit `SocketsHttpHandler` und zehnminütiger Poollebensdauer gegen Networking-Änderungen prüfen; gezielter Factory-/Update-Source-Test, ansonsten begründete Nichtänderung. |
| Client-Fassade | `VideoWebPlayer.Client/VideoWebPlayerClient.cs:24-33` | **Bewusst unverändert:** HttpClient-Injektion und gemeinsame Fassade beibehalten; Client-Registrierungs-/Konstruktionstests prüfen. |
| Client-Fassade | `VideoWebPlayer.Client/VideoWebPlayerClient.cs:127 ff.` | **Zu prüfen/migrieren:** Response-/Fehler-/Retry-Helfer, inklusive Mapping nicht erfolgreicher Antworten auf `HttpRequestException` mit Statuscode und 401-Reautorisierung, gegen unveränderte Verträge prüfen; Reauthorization-/Stale-Unauthorized-Tests belegen. |
| Client-Fassade | `VideoWebPlayer.Client/VideoWebPlayerClient.cs:158-277` | **Bewusst unverändert:** gemeinsame GET/POST/PUT/PATCH/DELETE-Request-Helfer und Responseverarbeitung beibehalten; Client-Contracttests für Verben, Header und Fehler ausführen. |
| Client-Endpunkte | `VideoWebPlayer.Client/VideoWebPlayerClient.cs` (Login/Auth, Health, Sources, SourceGenres, Actors) | **Bewusst unverändert:** Endpunktpfade und Requests bleiben; bestehende API-/Client-Contracttests abgleichen. |
| Client-Endpunkte | `VideoWebPlayer.Client/VideoWebPlayerClient.cs` (recent Items, Continue Watching, Favorites, UnlockedMedia) | **Bewusst unverändert:** Endpunktpfade und Requests bleiben; Client-Contract-/Mehrbenutzertests abgleichen. |
| Client-Endpunkte | `VideoWebPlayer.Client/VideoWebPlayerClient.cs` (Medien- sowie Bild-/Icon-Endpunkte; Methodenbereiche um 298, 398 ff., 417 ff., 620 ff., 707 ff., 916 ff.) | **Zu prüfen/migrieren:** HTTP-Requests und Responsezuordnung gegen Controllerverträge abgleichen; passende Controller-/Clienttests plus `/api/items`-HTTP-Abnahme. |
| Device Pairing | `VideoWebPlayer.Client/VideoWebPlayerClient.Pairing.cs:110-200` | **Zu prüfen/migrieren:** Pairing-Exchange/Bootstrap, Refresh und Logout senden direkt per `SendAsync`; `X-API-Key` nur bei gesetztem DeviceToken. Header, Rotation und 400/401-Verträge mit Pairing-/Refresh-Tests belegen. |
| Playlist-Client | `VideoWebPlayer.Client/VideoWebPlayerClient.Playlists.cs` | **Bewusst unverändert:** Playlist lesen/schreiben, Cover, Einträge, Genres, Sortierung und Playback bleiben über gemeinsame HTTP-Hilfen; ausgewählte Playback-Navigation behält ihr optionales `204`-Ergebnis. Playlist-Auth-/Session-Tests prüfen. |
| ProgramGuide-Client | `VideoWebPlayer.Client/VideoWebPlayerClient.ProgramGuide.cs` | **Bewusst unverändert:** GET `/api/program-guide/now` und `/upcoming` behalten Vertrag; ProgramGuide-Client-/Controllertests prüfen. |
| SeasonalGenres-Client | `VideoWebPlayer.Client/VideoWebPlayerClient.SeasonalGenres.cs` | **Bewusst unverändert:** GET `/api/home/seasonal-genres` behalten Vertrag; Client-/API-Contracttest prüfen. |
| Komponenten-Clientnutzung | `VideoWebPlayer/Components/Shared/Media/VideoPlayer.razor:8` | **Zu prüfen/migrieren:** DI-Nutzung und JS-/HTTP-Übergänge bei Playereinsatz prüfen; Player-/Interop-Tests sowie bei UI-Änderung E2E-Sichtprüfung. |
| Client-DI | `VideoWebPlayer/Extensions/ServiceCollectionExtensions.cs:226-233` | **Bewusst unverändert:** Clientinterfaces bleiben auf dieselbe Fassade registriert; DI-Auflösungstest oder existierende Integrationstests belegen. |
| HTTP-Fehleranzeige | `VideoWebPlayer/ViewModels/MediaAccessErrorMessages.cs:39-46` | **Bewusst unverändert:** HTTP-Status-zu-Benutzermeldung nicht verändern; gezielte Mappingtests ausführen. |
| HTTP-Fehleranzeige | `VideoWebPlayer/ViewModels/LiveTvErrorMessages.cs:41` | **Bewusst unverändert:** HTTP-Status-zu-Benutzermeldung nicht verändern; gezielte Mappingtests ausführen. |
| Host-Middleware | `VideoWebPlayer/Extensions/WebApplicationExtensions.cs:64-75` | **Bewusst unverändert:** ungültiger/fehlender Host bleibt 400; vorhandene Host-/Middlewaretests oder kontrollierter HTTP-Nachweis dokumentieren. |
| Restore-Middleware | `VideoWebPlayer/Services/Backups/RestoreInProgressMiddleware.cs:34` | **Bewusst unverändert:** Restore-Konflikt bleibt 503; `RestoreInProgressMiddlewareTests` ausführen. |
| Controllerstatus | `VideoWebPlayer/Controllers/EpisodesController.cs:59-98` | **Bewusst unverändert:** bestehende 400/403/404/500-Antworten bleiben; Controller- und Runtime-Contracttests vergleichen Status und Body. |
| Controllerstatus | Controllerantworten mit 204/304 (in `inventory/querschnitt.md` als bestehende Controllerverträge benannt) | **Bewusst unverändert:** NoContent-/NotModified-Vertrag und fachliche Verwendung erhalten; Fundstellen aus der Code-/Testprüfung einzeln in den Projektbeleg übernehmen und konkrete Statusassertions ausführen. |
| Runtime-Contracttests | `ApiDocumentationContractTests_Runtime` | **Zu prüfen/migrieren:** vorhandene Laufzeitverträge gegen neue Tests abgleichen; Klasse um echte HTTP-Tests nur ergänzen, falls Hostfixture nicht vermischt wird. Der neue Kestrel-Harness bleibt separat und explizit dokumentiert. |

### Verbindliche HTTP-Abnahmefestlegung

Neue fokussierte Testklasse `AuthenticationAuthorizationHttpTests` verwendet echten Loopback-Kestrel-Host, temporäre SQLite-Datei, zufälligen JWT-Signaturschlüssel, `UseStaticWebAssets`, deaktivierte HTTPS-Umleitung und einen `HttpClient` mit `AllowAutoRedirect=false`. Testdaten/Benutzer werden pro Testfixture isoliert; SQLite-Dateien und gestartete Hosts werden beim Fixture-Abbau freigegeben. Keine Produktionscredentials oder dauerhaften Daten verwenden.

Die folgenden Erwartungen sind der unter .NET 11 kontrolliert gemessene Bestandsvertrag (Loopback-Kestrel, temporäre SQLite-Datei, Redirect-Follow=false), keine beabsichtigte Verhaltensänderung. Tests assertieren diese konkreten Werte; sie dürfen nicht erst während der Implementierung neu erhoben oder durch andere Status-/Redirect-Antworten ersetzt werden. Die dynamische `traceId`, GUID und Loopback-Port werden nicht als feste Werte codiert.

1. `GET /api/items` ohne `Authorization` muss exakt `401 Unauthorized` vom bestehenden `BearerTokenCheckAttribute` liefern. Assertiere `Content-Type: application/problem+json; charset=utf-8` und JSON-ProblemDetails mit `type=https://tools.ietf.org/html/rfc9110#section-15.5.2`, `title=Unauthorized`, `status=401` sowie vorhandener dynamischer `traceId`; die `traceId` darf nicht fest assertiert werden.
2. `GET /admin/backups/api/upload/{zufällige-Guid}` ohne Cookie muss exakt `401 Unauthorized`, leeren Body (`Content-Length: 0`) und eine absolute Loopback-`Location` liefern. Das Schema/der Host/Port bleibt dynamisch; Pfad ist `/Account/Login`, und `ReturnUrl` muss exakt `/admin/backups/api/upload/{urlencoded-guid}` entsprechen, als Querywert URL-kodiert (`%2Fadmin%2Fbackups%2Fapi%2Fupload%2F{urlencoded-guid}`).
3. Für `AdminOnly` wird ein bestätigter Nicht-Administrator über `POST /Account/LoginProcess` mit `email`/`password` angemeldet; der Login antwortet exakt `302 Found` mit `Location: /` und setzt `VideoWebPlayer.Auth`. `CookieContainer` hält das Cookie, Redirect-Follow bleibt deaktiviert. Der anschließende Request auf denselben Upload-Endpunkt muss exakt `403 Forbidden`, leeren Body (`Content-Length: 0`) und eine absolute Loopback-`Location` liefern. Schema/Host/Port bleiben dynamisch; Pfad ist `/Account/AccessDenied`, und `ReturnUrl` muss exakt `/admin/backups/api/upload/{urlencoded-guid}` entsprechen, als Querywert URL-kodiert (`%2Fadmin%2Fbackups%2Fapi%2Fupload%2F{urlencoded-guid}`).
4. Die Real-Kestrel-Tests laufen als `OsInterface`, weil zufällige Ports/Socket-Bindung, echter Prozess-/Host-Lebenszyklus und temporäre SQLite-Dateien OS-/Datei-Interaktion voraussetzen. Deterministische Policy-, Filter- und Response-Mappingtests ohne Socket-/Prozess-/Dateisystemabhängigkeit bleiben in der regulären Lane; ein TestServer-Test ersetzt die geforderte Loopback-Abnahme nicht.

### Verbindliche UI-E2E-Abnahme

Neue Playwright-Klasse `AccountRegisterPageE2ETests` startet die echte Anwendung über Loopback-Kestrel mit temporärer SQLite-Datei und Chromium. Die Klasse ist `OsInterface`, sofern die bestehende Projektkategorisierung die benötigte echte Prozess-/Port-/Datei-Interaktion erfordert; das Testfixture verwendet isolierte App-Daten und bereinigt eigene Ressourcen. Der Happy Path öffnet `/Account/Register`, prüft Sichtbarkeit und Bounding-Boxen der Eingaben und Schaltfläche, füllt `#Input_Email`, `#Input_Password`, `#Input_ConfirmPassword` mit eindeutigen gültigen Testwerten, klickt den Button `Register` und prüft Redirect sowie gerenderte RegisterConfirmation. Der gemessene Template-Vertrag ist der Hinweis `This app does not currently have a real email sender registered` und der sichtbare Linktext `Click here to confirm your account`; der generische Text `Please check your email...` ist hier nicht zu erwarten. Assertiere die tatsächlich gerenderten Texte bzw. den konkreten Bestätigungslink. Damit beweist der Test, dass die Page nach `BL0008` initialisiert/rendered wird und das Registrierungsformular verarbeitet wird. Screenshot des Formulars und des Ergebniszustands: `artifacts/e2e-schritt5/AccountRegister`; Sicht-/Bounding-Prüfung umfasst mindestens die drei Felder, Register-Schaltfläche und Ergebnis-/Bestätigungselement.

Zusätzlicher Negativfall verwendet pro Test eine frische temporäre DB und unterschiedliche Passwort-/Bestätigungswerte; die Seite bleibt auf `/Account/Register`, zeigt die Feldvalidierung und es wird kein Benutzer angelegt. Dieser Fall hat keine unerwünschte Nebenwirkung und wird daher verbindlich geplant. Validierungsanzeige und Bounding-Box der Fehlermeldung werden mit Screenshot im selben Artefaktordner geprüft.

Alle bei der Plan-/Werkzeugausführung tatsächlich verwendeten Werkzeuge werden im dauerhaften Projektbeleg wahrheitsgemäß festgehalten. Für diesen Planungs- und Nachweisschritt ist Copilot CLI verwendet; falls die ursprüngliche Modellzuordnung andere Agenten vorsah, wird deren Nichtverwendung explizit benannt. Es wird keine nicht belegte Modell- oder Agentenaussage ergänzt.

## Umsetzungsreihenfolge

1. **Quellenstand und Einzelmatrix erstellen**
   - Voraussetzungen: Bestandsaufnahme in `inventory/`, `requirement.md`, ASP.NET-Core-11-Quellenregister und alle aufgeführten offiziellen URLs.
   - Beschreibung: Projektbeleg unter `docs/projects/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak/aspnet-core-11-verhalten-schritt-5.md` anlegen; 22 ASP.NET-Core- und 9 Extensions-Einträge je einzeln mit Betroffenheit, Fundstelle/Prüfung, Maßnahme/Nachweis bewerten; Quellen mit Abrufdatum angeben.

2. **Migrationsleitfaden und Schritt-2-Entscheidungen bewerten**
   - Voraussetzungen: Schritt-2-Quellcode und Projekt-`handover.md`; Schritt-4-Beleg zur Abgrenzung.
   - Beschreibung: Leitfaden als Checkliste für SDK, TFM, Pakete, Blazor-Template/QuickGrid, Validation, automatische CSRF-Prüfung, MVC und OpenAPI abarbeiten. `CS0618`, `BL0012`, `BL0013`, `BL0016` sowie IdentityModel-Versionierung mit tatsächlicher Verhaltenswirkung einzeln dokumentieren.

3. **Konfigurations-, Hosting- und Identity-Befunde prüfen**
   - Voraussetzungen: Matrix mit konkreten Ja-/Prüfzeilen aus Schritt 1.
   - Beschreibung: Nur für betroffene Zeilen gezielte Änderungen vornehmen und fokussierte Regressionstests ergänzen; keine unbetroffenen Bereiche vorsorglich ändern.

4. **HTTP-Autorisierungslücke schließen**
   - Voraussetzungen: `Program`-Startpfad, `PairingWebApplicationFactory` als Vergleichsmuster, Identity-Testdaten und die konkreten Routen aus der Querschnittsliste.
   - Beschreibung: Neue Klasse `AuthenticationAuthorizationHttpTests` mit echtem Loopback-Kestrel, temporärer SQLite-Datei, zufälligem JWT-Key, `UseStaticWebAssets`, deaktivierter HTTPS-Umleitung und HttpClient ohne Redirect-Follow einrichten. Die unter .NET 11 gemessenen Bestandsverträge direkt assertieren: API-Request exakt 401 mit ProblemDetails-Medientyp/-Feldern; cookie-loser Admin-Upload exakt 401 mit leerem Body und absoluter Loopback-Login-`Location`; bestätigter Nicht-Admin erhält beim Login 302/`Location: /` samt `VideoWebPlayer.Auth`, danach Admin-Upload exakt 403 mit leerem Body und absoluter Loopback-AccessDenied-`Location`. Dynamische Trace-ID, GUID und Port nicht fest kodieren; ReturnUrl-Pfad und URL-kodierter Querywert exakt prüfen. Keine bewusste HTTP-Verhaltensänderung einführen. Echte Ports/Hostprozess/SQLite-Datei sind `OsInterface`; deterministische Policy-/Mappingtests ohne OS-Interaktion laufen regulär.

5. **UI-Verhalten und etwaige Screenshots abnehmen**
   - Voraussetzungen: Matrixentscheidung zu Blazor, Schritt-2-Auth-State-Änderung, Playwright-/Chromium-Setup sowie temporäre Testdatenbank.
   - Beschreibung: `AccountRegisterPageE2ETests` mit echtem Loopback-Kestrel und Chromium ausführen: `/Account/Register` öffnen, `#Input_Email`, `#Input_Password`, `#Input_ConfirmPassword` füllen, `Register` absenden und den gemessenen RegisterConfirmation-Vertrag (`This app does not currently have a real email sender registered` sowie sichtbarer Linktext `Click here to confirm your account`, alternativ den konkreten Bestätigungslink) assertieren; `Please check your email...` nicht erwarten. Bounding-/Sichtprüfung und Screenshots unter `artifacts/e2e-schritt5/AccountRegister`. Negativfall mit nicht übereinstimmenden Passwörtern bleibt auf Register, zeigt Validierung und erzeugt keinen Benutzer. Auth-Statuswechsel nach Security-Stamp-Revalidierung zusätzlich prüfen, wenn entsprechende UI-Komponente geändert wird. Keine externe E-Mail versenden.

6. **Identity-Modell und Backup-Folgen entscheiden**
   - Voraussetzungen: Ein konkreter Identity-Befund, der eine Modelländerung verlangt; EF-Werkzeug 11.0.1 und vorhandene Backup-Testinfrastruktur.
   - Beschreibung: `dotnet ef migrations has-pending-model-changes`; nur bei belegtem Unterschied Migration erzeugen und neue Strukturen optional-restorable machen. Alt-Backup-Regressionstest mit echtem SQLite. Ohne Modelländerung keine Migration und keine Backup-Änderung.

7. **Frische Warnungsinventur und Debug-/Release-Builds ausführen**
   - Voraussetzungen: Abgeschlossene produktive Anpassungen, falls welche erforderlich sind.
   - Beschreibung: Nach `dotnet clean` und `dotnet restore` frische Debug-/Release-Builds ausführen und `CS0618`, `BL0008`, `BL0012`, `BL0013`, `BL0016` sowie jede neu auftretende Diagnose einzeln mit Fundstelle, Entscheidung, Maßnahme, Risiko, Test und Doku-Ort protokollieren. Die zwölf Account-Pages aus der Warnungsmatrix bei bestätigtem `BL0008` verhaltenserhaltend auf `= default!` plus `Input ??= new();` in `OnInitialized`/`OnInitializedAsync` umstellen. Danach Debug und Release erneut frisch bauen: behobene `BL0008`-Warnungen müssen in diesen Nachweislogs verschwunden sein; bewusst verbliebene Befunde einzeln begründen. Keine Warnung unterdrücken.

8. **BL0008-Workflow-Ausnahme entscheiden und statische Analyse nachweisen**
   - Voraussetzungen: Frische Debug-/Release-Build-Logs aus Schritt 7 mit einer Entscheidung für jede `BL0008`-Fundstelle.
   - Beschreibung: Enthalten frische Debug-/Release-Logs keine `BL0008`-Befunde mehr (weil keine auftreten oder alle bestätigten Fundstellen behoben sind), `BL0008` aus `WarningsNotAsErrors` in `.github/workflows/pr-staging-ci.yml` entfernen und den erklärenden Workflow-Kommentar aktualisieren. Bleibt ausnahmsweise eine einzelne Warnung begründet bestehen, die Ausnahme beibehalten und Fundstelle, Begründung, Risiko sowie geeigneten Testnachweis im Projektbeleg festhalten. Danach die statische Debug-Analyse mit der aktuellen Branch-Version der Workflow-Definition nachstellen und den Lauf belegen; die lokale Nachstellung darf keine veraltete, fest im Plan kopierte Ausnahmeliste verwenden.

9. **Übrige CI-Pflichtläufe und volle DoD-Tests ausführen**
   - Voraussetzungen: Projekte wiederhergestellt, Workflow-Ausnahmeentscheidung und statischer Analyse-Nachweis aus Schritt 8 abgeschlossen, isolierter Ordner `artifacts/ci-schritt5`.
   - Beschreibung: Format, Security-Scan, Release-Testbuild, reguläre Release-Tests mit Coverage und 70%-Schwelle ausführen; zusätzlich volle Debug-/Release-Solution-Builds und ungefilterte Testsuite. Testausgaben explizit in `artifacts/ci-schritt5` ablegen; `VideoWebPlayer.Tests/TestResults` und den fremden untracked Schritt-1-Ordner `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-1-sdk-festlegen/` nicht lesen, verändern oder bereinigen.

10. **Dauerhaften Beleg abschließen und temporäre Artefakte bereinigen**
   - Voraussetzungen: Befundmatrix, Laufprotokolle einschließlich statischer Analyse, Testergebnisse und etwaige Screenshot-Abnahme vollständig.
   - Beschreibung: Ergebnisse, Querschnitts-Fundstellenliste, diagnoseweise Warnungsmatrix, nicht anwendbare GitHub-Gates, offene Abweichungen, Migrationsergebnis, HTTP-/UI-Abnahmen und Quellen im Projektbeleg festhalten. Werkzeug-/Prozessnachweis ehrlich als Copilot-CLI-Nutzung statt ursprünglich vorgesehener Agenten erfassen, sofern die Modellzuordnung diese vorsah; keine Modellbehauptung erfinden. Danach nur eigene temporäre Dateien unter `artifacts/ci-schritt5` bereinigen.

## Tests

### Neue Tests

| Test / Hilfsmethode | Testklasse | Was wird geprüft / bereitgestellt? |
|---|---|---|
| Kestrel-/SQLite-Testfixture mit zufälligem JWT-Schlüssel, `UseStaticWebAssets`, deaktivierter HTTPS-Umleitung, Redirect-freiem `HttpClient` | `AuthenticationAuthorizationHttpTests` | Echter Loopback-Host und temporäre Datenbank für reproduzierbare Auth-Abnahmen; CookieContainer für Login-Cookie; Host, zufälliger Port und DB-Datei werden nach jedem Lauf freigegeben. |
| `GET /api/items` ohne Authorization | `AuthenticationAuthorizationHttpTests` | Exakt `401 Unauthorized`; `Content-Type: application/problem+json; charset=utf-8`; ProblemDetails `type=https://tools.ietf.org/html/rfc9110#section-15.5.2`, `title=Unauthorized`, `status=401` und dynamische, nicht fest assertierte `traceId`. |
| `GET /admin/backups/api/upload/{zufällige-Guid}` ohne Cookie | `AuthenticationAuthorizationHttpTests` | Exakt `401 Unauthorized`, leerer Body (`Content-Length: 0`) und absolute Loopback-`Location` mit Pfad `/Account/Login` sowie exakt URL-kodiertem `ReturnUrl=/admin/backups/api/upload/{urlencoded-guid}`; Port dynamisch, Redirect-Follow aus. |
| Nicht-Admin-Login über `POST /Account/LoginProcess` (`email`, `password`) plus Request an denselben Backup-Upload-Endpunkt | `AuthenticationAuthorizationHttpTests` | Login exakt `302 Found`, `Location: /`, Cookie `VideoWebPlayer.Auth`; Folgezugriff exakt `403 Forbidden`, leerer Body (`Content-Length: 0`) und absolute Loopback-`Location` mit Pfad `/Account/AccessDenied` sowie exakt URL-kodiertem `ReturnUrl=/admin/backups/api/upload/{urlencoded-guid}`; Port dynamisch. |
| Registrierung rendern und gültiges Formular absenden | `AccountRegisterPageE2ETests` | Echtes Loopback-Kestrel, temporäre SQLite-Datei, Chromium; Registrierungsergebnis/Confirmation-Text beweist Rendering und Formularverarbeitung nach `BL0008`; Screenshot und Bounding-/Sichtprüfung. |
| Ungültige Registrierung mit nicht übereinstimmenden Passwörtern absenden | `AccountRegisterPageE2ETests` | Bleibt auf `/Account/Register`, zeigt Validierung, legt keinen Benutzer an; pro Test frische DB verhindert Nebenwirkungen. |
| Frische Diagnose-Logs nach BL0008-Anpassung | Buildnachweis plus Account-Formular-Regressionstests | Debug und Release enthalten keine behobenen `BL0008`-Warnungen mehr; Formularsemantik bleibt unverändert. |
| Gegebenenfalls fokussierter Host-/Konfigurations-Regressionstest | `LocalConfigurationTests` oder bestehende Host-Testklasse | Nur wenn Matrixbefund die File-Reload-, Worker-Fehler-, DI-Dispose- oder CSRF-Semantik als betroffen einstuft. |
| Auth-Statuswechsel aktualisiert Admin-UI | Bestehende bUnit-/Komponententestklasse für `AdminIndex`/betroffene Blazor-Komponente | Vorhandenen Schritt-2-Regressionstest finden und nachweisen; nur falls nicht vorhanden oder unzureichend, Test ergänzen. Auth-abhängige Anzeige wird neu berechnet, Rechteprüfung bleibt serverseitig. |
| Alt-Backup ohne neue Identity-Struktur wiederherstellen | Backup-Regressionstestklasse gegen echtes SQLite | Nur falls eine tatsächliche Migration neue Tabellen/Spalten erzeugt; Optionale Restore-Struktur funktioniert bei Alt-Backup. |

### Betroffene bestehende Tests

| Test / Testklasse | Grund der Prüfung/Anpassung |
|---|---|
| `ApiDocumentationContractTests_Runtime` | Direkte HTTP-Verträge für öffentliche, angemeldete und geschützte API-Aufrufe; Erweiterung für fehlende 401-/Admin-Negativfälle. |
| `ProgramGuideE2ETests`, `LiveStreamE2ETests`, `EpisodesBackgroundImageAccessTokenE2ETests` | Bestehende HTTP-Ablehnungen für Bearer-geschützte Endpunkte verifizieren und als konkrete Matrix-/Lückennachweise zuordnen. |
| `BackupsControllerAuthorizationTests`, `UpdatesControllerAuthorizationTests` | Derzeitige Policy-Metadaten-/Unit-Abdeckung von tatsächlichem HTTP-Schutz unterscheiden; neue HTTP-Tests ergänzen, nicht diese Tests als alleinigen Nachweis verwenden. |
| `ApiTokenConfigurationTests`, `ApiTokenScopeTests`, `DevicePlaylistE2ETests_MultiUser` | Token-Filter und Ressourcen-/Mehrbenutzerberechtigungen auf bestehende Semantik prüfen; sie ersetzen keine `AdminOnly`-HTTP-Abdeckung. |
| `LocalConfigurationTests` und gegebenenfalls Worker-/Host-Testklassen | Nur bei positivem Befund zu Reload-, IO-Fehler-, File-Watcher- oder BackgroundService-Verhalten anpassen. |
| Schritt-2-Blazor-/bUnit-Tests | Sichtbare Auth-Statuskorrektur verifizieren; nicht als Änderung der serverseitigen Policy auslegen. |

### E2E-Tests (primärer Funktionsnachweis)

Die Server-Schnittstellen erhalten unabhängig davon, ob UI-Code geändert wird, eine reale Laufzeitabnahme: Anwendung kontrolliert starten, explizite temporäre Konfiguration/Testdaten verwenden und geschützte Endpunkte direkt per HTTP über Loopback aufrufen. TestServer-/`WebApplicationFactory`-Fälle sind ergänzend.

| Priorität | Szenario | Testdatei / Testklasse | Abgedecktes Akzeptanzkriterium | Warum E2E nötig ist |
|---|---|---|---|---|
| Pflicht | Unauthentifizierter `GET /api/items`; ProblemDetails-401 | `AuthenticationAuthorizationHttpTests` | Exakt 401, `application/problem+json; charset=utf-8` und ProblemDetails mit festgelegtem `type`, `title`, `status`; dynamische `traceId` wird nicht fest assertiert. | Echter Loopback-Kestrel belegt Middleware-/Filter-/Endpoint-Verkabelung statt nur Metadaten. |
| Pflicht | Cookie-loser `GET /admin/backups/api/upload/{zufällige-Guid}` | `AuthenticationAuthorizationHttpTests` | Exakt 401, leerer Body und absolute Loopback-`Location` auf `/Account/Login`; URL-kodiertes `ReturnUrl` exakt prüfen, Port dynamisch. | Redirect-Follow ist deaktiviert, so dass Challenge und Vertrag nicht durch den Client verborgen werden. |
| Pflicht | Login als bestätigter Nicht-Administrator und Folgezugriff auf denselben Upload-Endpunkt | `AuthenticationAuthorizationHttpTests` | Login exakt 302 mit `Location: /` und `VideoWebPlayer.Auth`; Folgezugriff exakt 403, leerer Body und absolute Loopback-`Location` auf `/Account/AccessDenied` mit exakt URL-kodiertem `ReturnUrl`. | Echte Request-Pipeline verifiziert Identity-Cookie, Claims, Policy und Antwort gemeinsam. |
| Pflicht | Registrierung mit gültigen Daten über `/Account/Register` | `AccountRegisterPageE2ETests` | Rendern, Formularverarbeitung und RegisterConfirmation mit Hinweis `This app does not currently have a real email sender registered` und sichtbarem Linktext `Click here to confirm your account` (oder konkretem Bestätigungslink); generischen Text `Please check your email...` nicht erwarten. Screenshots unter `artifacts/e2e-schritt5/AccountRegister`, Bounding-/Sichtprüfung von Feldern, Button und Ergebnis. | Browser-E2E belegt den tatsächlich benutzten interaktiven Formularfluss, nicht nur Initializer oder Component-Unit-Test. |
| Pflicht | Registrierung mit nicht übereinstimmenden Passwörtern | `AccountRegisterPageE2ETests` | Auf Register bleiben, sichtbare Validierung und kein angelegter Benutzer. | Sichtbarer Validierungsfehler und Formularverhalten müssen im echten Browser bestätigt werden. |
| Pflicht, falls auth-abhängige UI geändert wird | Auth-Statuswechsel nach Identity-Revalidierung; konkrete betroffene Komponente und sichtbares Ergebnis aus Schritt-2-Fundstelle ableiten | Vorhandene/fokussierte Playwright-Klasse; bei UI-Änderung Screenshot und Sichtprüfung | Aktueller Berechtigungs-/Anmeldezustand wird angezeigt, serverseitige Ablehnung bleibt separat wirksam. | Belegt tatsächliches Rendering/Interaktion; Komponententest allein reicht nicht für geänderten Benutzerfluss. |
| Zusatz | Ungefilterte vollständige Anwendungstestsuite | `VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` | Gesamter DoD-Testbestand bleibt grün; bekannte Flakiness wird einzeln wiederholt und berichtet. | Sichert Integration über die gezielt betroffenen Pfade hinaus. |

Vorhandene E2E-Tests sind nur dann anzupassen, wenn ein konkret betroffener Status-, Redirect- oder Sichtbarkeitsvertrag geändert werden muss. Die neue Registrierungs-E2E ist für den inventarisierten BL0008-Account-Formularbefund verbindlich; ob der bedingte Produktivfix erfolgt, entscheidet der frische Build-Befund. Ist darüber hinaus keine auth-abhängige UI-/Blazor-Produktivdatei geändert worden, nennt der Abschluss-/Testbericht dies ausdrücklich; das entfällt nicht die Screenshots und Sichtprüfung für `AccountRegisterPageE2ETests`.

## Akzeptanzszenarien

| # | Szenario | Auslöser | Ausgangszustand | Schritte | Sichtbare Wirkung | Nachweis |
|---|---|---|---|---|---|---|
| 1 | Vollständige Breaking-Change-Bewertung | Schritt 5 wird ausgeführt | `net11.0`-Lösung mit vorhandener Auth-, API- und Blazor-Konfiguration; keine neue Produktionskonfiguration | ASP.NET-Core-11- und Extensions-Einträge einzeln gegen Code und Tests prüfen; Migrationsleitfaden als Checkliste abarbeiten | Projektbeleg enthält je Eintrag ein eindeutiges Ja/Nein, Fundstelle/Prüfung und Maßnahme/Nachweis | `aspnet-core-11-verhalten-schritt-5.md`, Quellen mit URL/Abrufdatum |
| 2 | Nicht angemeldeter Zugriff auf geschützte Schnittstellen | Direkter HTTP-Request beim lokalen App-Start | Loopback-Kestrel mit temporärer SQLite-Datei; einmal ohne Cookie/Bearer auf `/api/items`, einmal ohne Cookie auf `/admin/backups/api/upload/{zufällige-Guid}` | API-Request liefert exakt 401, ProblemDetails-Content-Type und festgelegte Felder; Admin-Upload liefert exakt 401, leeren Body und absolute Loopback-Login-`Location` mit exakt URL-kodiertem `ReturnUrl` | Beide Endpunkte weisen Zugriff gemäß gemessenem .NET-11-Bestandsvertrag ab; dynamische Trace-ID und Port werden nicht fest kodiert | `AuthenticationAuthorizationHttpTests` mit Redirect-Follow=false |
| 3 | Authentifizierter Benutzer ohne Adminrecht | Direkter HTTP-Request beim lokalen App-Start | Expliziter bestätigter Nicht-Admin-Testbenutzer; gültige Cookie-Sitzung, keine Admin-Claim; temporäre SQLite-Datei | `POST /Account/LoginProcess` antwortet 302 mit `Location: /` und setzt `VideoWebPlayer.Auth`; danach Admin-Upload anfordern | Login und Ablehnung entsprechen dem gemessenen Vertrag: Folgezugriff exakt 403, leerer Body und absolute Loopback-AccessDenied-`Location` mit exakt URL-kodiertem `ReturnUrl`; dynamischer Port | `AuthenticationAuthorizationHttpTests` mit Redirect-Follow=false |
| 4 | Identity-/Blazor-Status wird nach Revalidierung neu dargestellt | Identity-Security-Stamp ändert sich oder Benutzer wird entfernt | Interaktiver Circuit enthält zuvor sichtbare Admin-Oberfläche | Authentication-State wird neu ausgewertet; `OnParametersSetAsync` aktualisiert abhängige UI | „Nicht autorisiert“ oder Anmeldehinweis statt veralteter Admin-Oberfläche; serverseitige Berechtigungen unverändert | Bestehender/fokussierter Komponententest und gegebenenfalls E2E, je nach geändertem UI-Code |
| 5 | Identity-Modellprüfung ohne unnötige Migration | Abschluss einer tatsächlich erforderlichen Identity-Anpassung bzw. bestätigter No-op | Vorhandene Schritt-4-Migrationen und Backup-Infrastruktur | `dotnet ef migrations has-pending-model-changes`; bei Änderung Migration plus optionale Backup-Struktur und SQLite-Altbackup-Test | Keine Migration bei unverändertem Modell; bei erforderlichem Schema alle Strukturen abwärtskompatibel wiederherstellbar | EF-Ausgabe, Migration/Diff und gegebenenfalls echter SQLite-Regressionstest |
| 6 | Frische Builds und PR-Pflichtläufe | Abschluss der gezielten Änderungen | Isolierter Ausgabepfad `artifacts/ci-schritt5`; geschütztes `VideoWebPlayer.Tests/TestResults` unberührt | Debug/Release, vollständige Warnungsinventur, CI-Pflichtbefehle und DoD-Vollsuite ausführen | Alle Ergebnisse reproduzierbar; jedes Obsolete-Hinweis einzeln entschieden; Schwelle erfüllt oder Abweichung klar ausgewiesen | Dauerhafter Projektbeleg mit Befehlen/Resultaten; temporäre Artefakte separat |
| 7 | Registrierung und tatsächliche RegisterConfirmation | Gültige Registrierung über `/Account/Register` | Loopback-Kestrel, temporäre Datenbank, eindeutige Testidentität; kein externer Mailversand | Formular absenden und RegisterConfirmation laden | Der gemessene Template-Hinweis `This app does not currently have a real email sender registered` sowie der sichtbare Linktext `Click here to confirm your account` oder der konkrete Bestätigungslink werden angezeigt; kein generischer `Please check your email...`-Text | `AccountRegisterPageE2ETests` mit Sicht-/Bounding-Prüfung und Screenshot des Ergebniszustands |

## Offene Punkte

Keine. Technische Fragen zu Quellen, Codebestand, Testlücken, CI-Befehlen, Identity-Modell und UI-Betroffenheit sind im Plan recherchiert und als konkrete Prüf-/Entscheidungsschritte festgelegt. Die späteren Ja/Nein-Matrixwerte sind Umsetzungsergebnisse, keine ungeklärten Planungsfragen.
