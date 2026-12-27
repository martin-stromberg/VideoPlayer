## Anforderungstyp

**Fehlerbericht** (Issue #403).

**Beobachtetes Fehlverhalten:** Laut `issue.md` schlug `LiveTvE2ETests.LiveTv_Warmup_PlaysStandbyWithoutErrorHint` in der OS-Interface-Lane von PR #402 mit `InvalidOperationException: Collection was modified` fehl. `Page.Response` verändert Listen während ihrer Auswertung; getrennte Listen für Playlist-URL und HTTP-Status erlauben zudem eine falsche Zuordnung. Der Handler bleibt registriert. Der Test besitzt das geerbte `[OsInterface]`, aber kein `[Flaky]`, und wird deshalb nicht gezielt erneut ausgeführt. Daneben meldet das Issue eine zu frühe Bildgrößenprüfung in `TvSenderOnAirE2ETests.Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage`. Diese Laufbeobachtungen werden aus dem Issue übernommen und hier nicht als selbst reproduziert ausgegeben.

**Erwartetes Verhalten:** Die Tests werten vollständig erfasste, zusammengehörige Response-Daten auf stabilen Snapshots aus und melden ihre Handler auch im Fehlerfall ab. Echte Standby-404 im relevanten Beobachtungsfenster schlagen weiterhin fehl. Die Bildprüfung wartet auf ein tatsächlich geladenes Bild. Eine gezielte Quarantäne macht den bekannten Warmup-Test retry-berechtigt, während Primärfehler und Re-Entry-Anforderungen sichtbar bleiben.

## Fachliche Zusammenfassung

Die Aussagekraft der vorhandenen OS-Interface-Testlane wird durch Behebung von Test-Synchronisationsfehlern wiederhergestellt. Der Warmup-Test erhält sichere Response-Erfassung, unveränderte fachliche Netzwerkprüfungen und eine begründete `[Flaky]`-Markierung mit dokumentiertem Re-Entry. Ein vollständiges Re-Audit der `[OsInterface]`-Tests ohne `[Flaky]` identifiziert vergleichbare Collection-Races; gefundene Assertion-Races werden testseitig behoben und unabhängige Stabilitätsprobleme getrennt eingeordnet.

## Fachlicher Scope

- **Verarbeitungseinheit:** Ein Testlauf mit seinem zeitlich abgegrenzten Playwright-Response-Beobachtungsfenster; beim Re-Audit zusätzlich jede effektiv `[OsInterface]`-markierte Testmethode ohne effektives `[Flaky]`, einschließlich geerbter Traits und beteiligter Fixtures.
- **Auslösende Ereignisse:** Ausführung der betroffenen E2E-Tests; darin Navigation nach `/live-tv`, eintreffende Playlist-/Standby-Antworten und Umschalten des Senders auf Off-Air. Audit-Auslöser ist die Bestandsaufnahme der genannten Testmenge.
- **Erwartete Wirkung:** Die Lane liefert auswertbare Testresultate ohne Collection-Mutationsfehler oder falsche URL-/Status-Paarungen. Authentifizierte Playlist, erfolgreiche Standby-Auslieferung, echte 404 und Netzwerkfehler bleiben fachlich unterscheidbar. Das Off-Air-Bild wird erst als geladen akzeptiert, wenn `img.complete && naturalWidth > 0` erfüllt ist. Audit, Testläufe, Primärfehler und Quarantänegrund sind für Maintainer nachvollziehbar.
- **Umgang mit fehlenden Objekten:** Testdaten und Browserseite werden über vorhandene Fixtures erzeugt bzw. wiederverwendet. Eine fehlende produktive Playlist ist im Warmup-Szenario absichtlich herzustellen; vorhandenes Standby-Verhalten wird geprüft. Fehlende erwartete Responses oder ein nicht geladenes Bild führen nach gezielter Wartefrist zu einem Testfehler, nicht zu einem Erfolgsersatz. Handler werden für das eigene Fenster registriert und in `finally` abgemeldet; Snapshots enthalten alle im definierten Fenster relevanten Antworten. Es werden keine neuen produktiven Sitzungen, Entitäten oder Konfigurationen verlangt.
- **Scope-Ausschlüsse:** Das Issue fordert keine Produktcodeänderungen. Ein für die Bildkorrektur notwendiger Produkteingriff sowie unabhängige Stabilitätsprobleme werden als Befund/Folge-Issue ausgewiesen. Keine pauschale Vergabe von `[Flaky]`, keine deaktivierten Tests, abgeschwächten Assertions oder verbreiterten Filter zur Verdeckung von Fehlschlägen. Diese Grenzen stammen ausdrücklich aus `issue.md`.
- **Benutzerinteraktion / Auswahl:** Keine neue Endanwenderinteraktion oder Datensatzauswahl. Maintainer prüfen eine Audit-Tabelle und nachvollziehbare Laufnachweise.

## Betroffene Klassen und Komponenten

- `VideoWebPlayer.Tests/LiveTvE2ETests.cs`: `LiveTv_Warmup_PlaysStandbyWithoutErrorHint`, Response-Erfassung, Snapshot-Auswertung, Handler-Lebenszyklus und methodisches `[Flaky]`.
- `VideoWebPlayer.Tests/TvSenderOnAirE2ETests.cs`: `Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage`, vorhandene Bildwartebedingung prüfen und auf den geforderten geladenen Zustand härten.
- `VideoWebPlayer.Tests/PlaylistDetailE2ETests.cs`: konkreter Audit-Einstieg `PlaylistDetail_DisplaysImageForEachEntry` mit `failedImageResponses`.
- Weitere effektiv `[OsInterface]`-/nicht-`[Flaky]`-Tests und gemeinsam genutzte Fixtures mit mutablen Event-Daten, einschließlich Diagnose-Listen; genaue Liste folgt in der Bestandsaufnahme.
- `VideoWebPlayer.Tests/Infrastructure/Testing/FlakyConventionTests.cs` mit `FlakyMarkedTests_AlwaysCarryOsInterface` und `E2eMarkedTests_AlwaysCarryOsInterface`; bestehende Trait-Attribute und `TestCategories` wiederverwenden.
- `docs/help/stabilitaet/os-interface-tests.md`: Fehlerbild, Quarantänegrund, Re-Entry-Erwartung und Abgrenzung zum Race-Fix. Audit-Tabelle als langlebiges Review-Artefakt und später im PR oder Issue-Kommentar bereitstellen.
- `scripts/Retry-FlakyTests.ps1` und `scripts/Analyze-FlakyTestResults.ps1`: vorhandene Verbraucher der Traits/Statistik; keine Änderung ihrer Semantik angefordert.
- Keine neuen produktiven Datenmodelle, Interfaces, Enums, Services, Controller oder UI-Komponenten abgeleitet. Ein kleiner Test-Helfer ist optional und erst nach Bestandsaufnahme zu entscheiden.

## Implementierungsansatz

`Page.Response` erhält einen benannten Handler. Zusammengehörige Playlist-Daten werden pro Response atomar erfasst; Schreiben und Snapshot-Bildung benötigen konsistente Synchronisation. Assertions dürfen keine gleichzeitig veränderliche Live-Liste enumerieren. Die Lösung muss bereits eingegangene 404 erhalten und das Beobachtungsfenster explizit beschreiben, einschließlich laufender Callbacks beim Abmelden und der nachgelagerten Fehlerhinweis-Prüfung. Ein bloßes frühes Abschneiden des Fensters erfüllt die Anforderung nicht.

Der Warmup-Test erhält `[Flaky]` auf Methodenebene, zusätzlich zum Klassen-Trait `[OsInterface]`. Als Begründung dient das im Issue beobachtete wiederholte OS-/Browser-abhängige Fehlerbild; die Markierung ersetzt keinen Fix. Re-Entry folgt der bestehenden Konvention: behobener dokumentierter Grund und zehn aufeinanderfolgende erfolgreiche enthaltene Primärläufe der OS-Lane; ein recovered Retry ersetzt keinen Primärerfolg.

Das Re-Audit erfasst mindestens sämtliche Playwright-Event-Handler der effektiv nicht quarantänisierten OS-Tests und prüft mutierbare Zustände bis zu Enumeration/Assertion. Je Test werden Befund und Maßnahme (`kein Handlungsbedarf`, `Snapshot/Synchronisation`, `Flaky-Kandidat`, `Folge-Issue`) angegeben. Diagnose-Listen sind hinsichtlich tatsächlicher gleichzeitiger Lesezugriffe zu bewerten. Nachgewiesene Collection-Races in Assertions gehören in denselben Auftrag; andere Probleme werden getrennt dokumentiert.

Bestandsstand `4311f53e`: Der On-Air-Test pollt bereits per `WaitForFunctionAsync` auf `naturalWidth > 0`; die Doku beschreibt diese frühere Härtung. Die Umsetzung muss daher den aktuellen Stand prüfen und den ausdrücklich geforderten `complete`-Zustand ergänzen, statt die veraltete Einzelmessung als weiterhin vorhanden anzunehmen. Ein gemeinsamer Bild- oder Response-Helfer ist nur bei erkennbarem Nutzen vorzusehen.

Da es ein Fehlerbericht ist, beginnt die Umsetzung gemäß `/fix-with-test` mit einer reproduzierenden roten Regression für den Collection-Race bzw. die geänderte Erfassungslogik, gefolgt von Fix und grüner Verifikation. Ein Gegenbeispiel mit einem echten 404 im Beobachtungsfenster muss weiterhin rot werden. Geänderte Browsertests werden fokussiert wiederholt, die Konventions-Metatests ausgeführt und Ergebnisse einschließlich unrelated Flakes dokumentiert. Debug-/Release-Build und volle Testsuite bleiben nach `AGENTS.md` erforderlich; gezielte Wiederholungen und die geforderten Laufnachweise ersetzen diese nicht.

## Konfiguration

Keine neue Anwendungskonfiguration. Bestehende Trait-, Retry- und Analyzer-Konventionen bleiben maßgeblich; insbesondere keine globale Retry-Ausweitung. Gezielte Wartebedingungen orientieren sich an den vorhandenen Test-Timeouts.

## Offene Fragen

Keine fachliche Rückfrage blockiert die Übersetzung. Intern in Bestandsaufnahme und Plan zu entscheiden:

- Exakte Grenzen des Response-Beobachtungsfensters und Synchronisation bereits laufender Callbacks so festlegen, dass echte 404 nicht verloren gehen.
- Ob ein kleiner gemeinsamer Test-Helfer die nachgewiesenen Fundstellen sinnvoll abdeckt oder lokale Synchronisation genügt.
- Welche weiteren Audit-Funde tatsächliche Assertion-Races und welche unabhängige Umgebungs-/Timing-Probleme sind.
- Quarantänebegründung nach dem Race-Fix und erwarteten Weg zu den zehn Primärläufen ausdrücklich dokumentieren; derzeit nicht belegte Stabilität darf nicht vorweggenommen werden.
