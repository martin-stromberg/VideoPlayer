# Plan-Gegenprüfung

## Ergebnis

**Status:** Plan vollständig

## Abgleich Akzeptanzkriterien

| Akzeptanzkriterium | Umsetzung im Plan | Testnachweis im Plan | Status |
|--------------------|-------------------|----------------------|--------|
| Alle einschlägigen .NET-11-Breaking-Changes systematisch bewerten | Einzelne Zeilen fuer 22 ASP.NET-Core-/Blazor-Eintraege und 9 Microsoft-Extensions-Eintraege; zusaetzliche Migrationsleitfaden-Checkliste mit Quellen und Einzelbefund. | Projektbeleg mit Ja/Nein, Fundstelle, Massnahme und Nachweis; frische Quellen- und Buildpruefung. | Abgedeckt |
| Veraltete APIs ersetzen oder begruendet unveraendert lassen | Frische CS0618-, BL0012-, BL0013-, BL0016- und sonstige Diagnoseinventur; bedingte BL0008-Umstellung fuer nur bestaetigte Account-Pages; keine pauschale Warnungsunterdrueckung. | Diagnosezeilen je Fundstelle in beiden Konfigurationen, passende Komponententests und Account-Register-E2E fuer BL0008. | Abgedeckt |
| Serverseitige Berechtigungen und HTTP-Vertraege erhalten | AdminOnly-, Bearer-Filter-, Middleware-, Cookie-, Redirect- und Controllerstatus-Vertraege werden einzeln geprüft und nur bei konkret belegtem Befund geaendert. | Echter Loopback-Kestrel fuer 401-, 403-, Login-302-, ProblemDetails- und Location-Vertraege; separate deterministische Policy-/Mappinglane. | Abgedeckt |
| Identity-Modell, EF-Migration und Backup-Kompatibilitaet vollstaendig pruefen | `has-pending-model-changes` als Voraussetzung; Migration, OptionalRestoreTables/Columns und Alt-Backup-Test nur bei belegter Modell-/Schemaaenderung. | EF-Ausgabe, bedingter Migrationsnachweis und echtes SQLite-Alt-Backup-Regressionstest. | Abgedeckt |
| Debug-/Release-Build, volle Testsuite und CI-Pflichtlaeufe lokal nachstellen | Format, Security-Scan, aktuelle Workflow-Analyse-Ausnahme, Release-Build, reguläre Release-Tests/Coverage/70 %, Debug-/Release-Loesungsbuilds und ungefilterte Testsuite eingeplant. | Isolierte Artefakte unter `artifacts/ci-schritt5`, Projektbeleg und ehrliche Kennzeichnung nicht anwendbarer GitHub-Back-Merge-Gates. | Abgedeckt |
| UI-/Blazor-Verhalten bei Aenderung real abnehmen | Konkreter Playwright-Flow fuer Account-Registrierung mit Chromium, Loopback und temporaerer SQLite; bedingte Auth-Status-Revalidierungsabnahme bei geaenderter UI-Komponente. | Screenshots, Sicht- und Bounding-Pruefung fuer Felder, Button und Ergebnis; Negativfall fuer Passwortvalidierung. | Abgedeckt |
| Vollstaendige Befundmatrix, Migrationscheckliste, CI-Nachweise und Abweichungen dauerhaft dokumentieren | Dauerhafter Projektbeleg, Querschnittsliste, Diagnose-Matrix, Quellen, Tests, CI-Ergebnisse und Migrationsergebnis sind als Ergebnisablage vorgesehen. | Projektbeleg, Quellenstand und Artefaktpfade; fremde Schritt-1-Dateien und geschuetztes TestResult-Verzeichnis bleiben unberuehrt. | Abgedeckt |

## Fehlende oder unvollstaendige Testanforderungen

Keine.

## E2E-Abdeckung

| Benutzerfluss / Akzeptanzkriterium | Geplanter E2E-Test | Status |
|------------------------------------|--------------------|--------|
| Nicht angemeldeter `GET /api/items` | Echter Loopback-Kestrel in `AuthenticationAuthorizationHttpTests`; exakt 401, ProblemDetails-Content-Type und festgelegte ProblemDetails-Felder, dynamische traceId. | Abgedeckt |
| Cookie-loser Admin-Upload | Echter Loopback-Kestrel mit Redirect-Follow=false; exakt 401, leerer Body, absolute `/Account/Login`-Location und exakt kodierter ReturnUrl. | Abgedeckt |
| Login als bestaetigter Nicht-Administrator und Folgezugriff auf Admin-Upload | Cookie-Container, Login 302 auf `/`, Auth-Cookie und Folgezugriff exakt 403 mit leerem Body sowie `/Account/AccessDenied`-Location und ReturnUrl. | Abgedeckt |
| Registrierung mit gueltigen Daten | `AccountRegisterPageE2ETests` ueber Loopback-Kestrel/Chromium; Formularfelder, Register-Button, sichtbare RegisterConfirmation, Hinweistext und Linktext sowie Bounding-/Sichtpruefung. | Abgedeckt |
| Registrierung mit nicht uebereinstimmenden Passwoertern | Derselbe Playwright-Flow mit frischer DB; sichtbar auf `/Account/Register` bleibend, Validierung angezeigt, kein Benutzer angelegt. | Abgedeckt |
| Auth-Statuswechsel nach Identity-Revalidierung | Bestehender/fokussierter Komponententest; Playwright-Sichtpruefung, wenn eine betroffene UI-Komponente geaendert wird. | Abgedeckt |
| Keine UI-Codeaenderung ausser bestaetigten BL0008-Fundstellen | Nicht anwendbare zusaetzliche UI-Abnahmen werden nur benoetigt, wenn solcher Code geaendert wird; fuer den verbindlich geplanten Account-Register-Flow bleibt die E2E-Abnahme aktiv. | Nicht erforderlich mit Begruendung |

## Fehlende oder unvollstaendige Planbestandteile

Keine.

## Hinweise

Die aktualisierte Fassung schliesst die in der ersten Runde benannten zentralen Luecken: BL0008 ist als eigene Diagnoseklasse konkret, die Querschnittsfundstellen sind einzeln zugeordnet, HTTP-Abnahmen sind mit Fixture und festen Verträgen ausführbar, und der Browser-Flow enthält Setup, Aktion, sichtbaren Ausgang, Screenshots und Bounding-Prüfungen.
