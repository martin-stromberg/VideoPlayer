# Plan-Gegenprüfung

## Ergebnis

**Status:** Plan lückenhaft

## Abgleich Akzeptanzkriterien

| Akzeptanzkriterium | Umsetzung im Plan | Testnachweis im Plan | Status |
|--------------------|-------------------|----------------------|--------|
| Vollständige systematische Bewertung aller einschlägigen .NET-11-Breaking-Changes | 22 einzelne ASP.NET-Core-/Blazor-Zeilen und 9 einzelne Microsoft-Extensions-Zeilen sind mit Prüffundstelle und Maßnahme vorgesehen; der Migrationsleitfaden wird zusätzlich als Checkliste abgearbeitet. | Projektbeleg, Quellenstand und je Zeile Betroffenheit/Fundstelle/Nachweis vorgesehen. | Abgedeckt |
| Verbleibende veraltete APIs ersetzt oder konkret begründet dokumentiert | Schritt-2-Entscheidungen zu `CS0618`, `BL0012`, `BL0013` und `BL0016` sowie vollständige Obsolete-/Deprecation-Suche sind geplant. | Frische Debug-/Release-Builds und Befundentscheidung je Diagnose sind vorgesehen. | Lücke |
| Serverseitige Berechtigungen und HTTP-Verträge bleiben erhalten | Bestehende Auth-/Authorization-Fundstellen, Controller-Filter und Statusverträge werden geprüft; Änderung nur bei konkretem Befund. | Direkte HTTP-Negativtests ohne Anmeldung und als Nicht-Administrator sowie kontrollierter Loopback-Lauf sind geplant. | Abgedeckt |
| Identity-/Migration-/Backup-Folgen vollständig geprüft | `has-pending-model-changes`, bedingte EF-Migration, optionales Restore-Schema und echtes SQLite-Alt-Backup sind als Entscheidungspunkte geplant. | EF-Ausgabe, bedingter Migrationstest und bedingter Alt-Backup-Regressionstest sind benannt. | Abgedeckt |
| CI-Pflichtläufe lokal nachgestellt und dauerhaft belegt | Format, Security-Scan, statische Debug-Analyse, Release-Build, reguläre Release-Tests, Coverage und 70%-Grenze sind als lokale Befehle geplant. | Artefaktordner, Projektbeleg, volatile bzw. nicht anwendbare GitHub-Gates und Volllauf sind festgelegt. | Abgedeckt |
| UI-/Blazor-Verhalten bei Änderung real abgenommen | Ein bedingter Flow für Auth-Statuswechsel und Sichtprüfung ist vorgesehen; ohne UI-Codeänderung soll Nichtanwendbarkeit begründet werden. | Die E2E-/Screenshot-Anforderung ist enthalten, aber kein konkreter Benutzerfluss oder keine konkrete Testklasse/Setup-/Sichtprüfung benannt. | Lücke |
| Vollständige Befundmatrix, Migrationscheckliste und Abweichungen dauerhaft dokumentiert | Projektbeleg, Quellen, Matrix, Checkliste, Test-/CI-Ergebnisse und Abweichungen sind vorgesehen. | Dauerhafte Ablage im Projektbeleg und temporäre Artefaktbereinigung sind als Schritte festgelegt. | Abgedeckt |

## Fehlende oder unvollständige Testanforderungen

- [ ] {Kriterium Veraltete-/Analysehinweise} Die Inventurabweichung BL0008 ist im Plan nicht ausdrücklich als eigene Diagnoseklasse mit Fundstelle, frischem Build-Befund und Entscheidung `behoben` oder `begründet unverändert` benannt. Die allgemeine Obsolete-/Deprecation-Inventur muss BL0008 und weitere aus der Inventur bekannte Analysehinweise ausdrücklich einschließen.
- [ ] {Kriterium UI-/Blazor-Abnahme} Bei einer Änderung von Razor-/Blazor-Komponenten ist ein konkreter Playwright-E2E-Test mit exaktem Setup, auslösender Nutzeraktion, sichtbarem Endzustand, Screenshotpfad und visueller Bounding-/Sichtprüfung festzulegen; der Verweis auf eine „bestehende betroffene ... Klasse, konkret in Umsetzung zuzuordnen“ ist keine konkrete Testanforderung.
- [ ] {Kriterium HTTP-Abnahme} Der konkrete Loopback-HTTP-Harness für Bearer-401 und AdminOnly-403/401 ist noch nicht mit Startkonfiguration, temporärer Datenbank, Testidentitäten, aufzurufender Route und exakt erwarteter Antwort benannt. Die vorhandene allgemeine Forderung ist zwar gerichtet, ersetzt aber noch keine ausführbare Testfestlegung.

## E2E-Abdeckung

| Benutzerfluss / Akzeptanzkriterium | Geplanter E2E-Test | Status |
|------------------------------------|--------------------|--------|
| Nicht angemeldeter Aufruf eines geschützten Bearer-Endpunkts | Kontrollierter App-Start plus Loopback-Request ohne Credentials an einen repräsentativen Endpunkt, Status-/Antwortvertrag prüfen. | Abgedeckt |
| Authentifizierter Nicht-Administrator ruft einen geschützten AdminOnly-Endpunkt auf | HTTP-Integrationstest/Loopback-Lauf gegen Backups oder Updates mit explizitem Nicht-Admin-Benutzer. | Abgedeckt |
| Auth-/Sichtbarkeit nach Identity-Revalidierung bei Blazor-Codeänderung | Bedingt vorgesehener Blazor-Flow mit Screenshot-Sichtprüfung, ohne konkret benannte Klasse, Aktion und Ergebnis. | Lücke |
| Keine UI-Codeänderung | Keine neuen UI-Screenshots; begründete Nichtanwendbarkeit im Abschlussbericht festhalten. | Nicht erforderlich mit Begründung |

## Fehlende oder unvollständige Planbestandteile

- [ ] Jede Fundstelle aus `inventory/querschnitt.md` muss in einer expliziten Querschnittsliste des Plans als `migriert` oder `bewusst unverändert` mit nachvollziehbarer Begründung aufgeführt werden; der Plan enthält bisher nur breite Prüfbereiche, aber keine vollständige Zuordnung der einzelnen Auth-, HttpClient-, Controller-, Identity-, Status- und Middleware-Fundstellen.
- [ ] Die verbleibenden Veraltet-/Analysehinweise müssen konkret inventarisiert werden, einschließlich der in `inventory/ci.md` ausdrücklich als Analyseausnahme geführten BL0008-Warnung; für jeden Befund sind Entscheidung und Begründung im Projektbeleg vorzusehen.
- [ ] Bei einer Komponentenänderung ist die spätere reale UI-Abnahme als konkreter Playwright-/E2E-Schritt mit Setup, auslösender Nutzeraktion, sichtbarem Ergebnis und Screenshotablage/Sichtprüfung auszulösen.
- [ ] Der konkrete HTTP-Abnahmeweg für unauthentifizierte Bearer-Aufrufe und authentifizierte Nicht-Administratoren ist mit Start-, Fixture-, Identitäten- und Endpunktdetails auszuführen; allgemeine Verweise auf bestehende Testklassen reichen dafür nicht.

## Hinweise

Die Einzelbewertung aller 22 ASP.NET-Core-/Blazor- und 9 Microsoft-Extensions-Breaking-Changes sowie die Migrationsleitfadenpunkte sind grundsätzlich als vollständige Struktur vorgesehen. Die Hauptlücken liegen in der verbindlichen Zuordnung der Querschnittsfundstellen und in der Konkretisierung der BL0008-/Analysewarnung sowie der UI- und HTTP-E2E-Nachweise.
