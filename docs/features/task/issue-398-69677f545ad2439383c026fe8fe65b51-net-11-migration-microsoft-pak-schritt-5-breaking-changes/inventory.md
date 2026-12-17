# Bestandsaufnahme: .NET-11-Breaking-Changes in Authentifizierung und Blazor

Diese Bestandsaufnahme erfasst den Schritt-5-Branch zur Prüfung nicht buildzeitlich sichtbarer .NET-11-Verhaltensänderungen mit Schwerpunkt ASP.NET Core, Identity, JWT-Bearer, Microsoft.Extensions, HTTP-Client und Blazor. Sie dokumentiert den vorhandenen Code, Versions- und Quellenstand, CI-Pflichtläufe sowie den unmodifizierten Test-Ausgangszustand.

## Zusammenfassung

- Webanwendung, Client-Bibliothek und Tests zielen auf `net11.0`, SDK-Pin ist 11.0.101. Die zentralen ASP.NET Core-, Identity-, JWT-Bearer-, EF- und Extensions-Pakete sind im Branch auf 11.0.1; IdentityModel JWT/OIDC ist auf 8.23.0 festgelegt. Vollständiges Register und offizielle .NET-11-Dokumentationsquellen stehen in [sources.md](inventory/sources.md).
- Anwendungsbestand umfasst Cookie- und JWT-Authentifizierung, Identity Core/EF Stores, `AdminOnly`-Claimpolicy, MVC-Bearerfilter, Identity-Account-Endpunkte, geschützte Controller und SignalR-Hub sowie interaktive serverseitige Blazor-Komponenten. Details in [system.md](inventory/system.md).
- Querschnittlich nutzen API-Controller sowohl den benutzerdefinierten `BearerTokenCheckAttribute` als auch `[Authorize(Policy="AdminOnly")]`. Client-Requests laufen zentral über `VideoWebPlayerClient`, mit gesondertem Geräte-Session-/Gate-Key-Pfad und internem Web-User-Impersonation-Client. Die Datei [querschnitt.md](inventory/querschnitt.md) listet die projektweiten Schutz- und HTTP-Nutzungsmuster sowie Statusantworten.
- Die PR-CI für `staging` hat Format-, Sicherheits-, Debug-Analyse-, Release-Test-/Coverage- und Back-Merge-Gates; der OS-/E2E-Lauf ist als best-effort konfiguriert. Job- und Kommando-Fakten: [ci.md](inventory/ci.md).
- Test-Ausgangszustand: volle ungefilterte Anwendungs-Testsuite bestanden, 3034 erfolgreich, 0 fehlgeschlagen, 2 übersprungen (3036 gesamt). Nachweis und Testlücken: [tests.md](inventory/tests.md).
- Der Schritt-4-Beleg behandelt EF-Core-/SQLite-Datenhaltung, Migrationen und Backup-Verhalten separat; diese Themen wurden hier nicht erneut inventarisiert, abgesehen vom Identity-Kontext, der für Schemafolgen relevant ist.

## Details

- [Anwendungsstruktur, Authentifizierung, Identity, API und Blazor](inventory/system.md)
- [Querschnitt Authentifizierung, Berechtigungsprüfung, HTTP-Client-Nutzung und Statusantworten](inventory/querschnitt.md)
- [Versionen und offizielle .NET-11-Quellen](inventory/sources.md)
- [CI-Pflichtjobs und Kommandos](inventory/ci.md)
- [Testbestand und Test-Ausgangszustand](inventory/tests.md)
