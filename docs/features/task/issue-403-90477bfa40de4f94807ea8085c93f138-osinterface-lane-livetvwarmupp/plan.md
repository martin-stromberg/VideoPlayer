# Umsetzungsplan: OS-Interface-Collection-Race (Issue 403)

## Übersicht

Die betroffenen Playwright-Tests erhalten synchronisierte Event-Erfassung und stabile Auswertungen; der Warmup-Test behält echte Netzwerkfehler über sein vollständiges Beobachtungsfenster. Der vorhandene Off-Air-Bildtest wird um `complete` ergänzt. Produktcode, Pakete, Retry-Semantik und globale Parallelisierung bleiben unverändert.

## Scope-Klärung

| Feld | Festlegung |
|---|---|
| Verarbeitungseinheit | Ein Testlauf und sein Event-Beobachtungsfenster; Audit aller 446 effektiv `OsInterface`-/nicht-`Flaky`-Methoden einschließlich Basisketten und Fixtures. |
| Auslösende Ereignisse | Warmup ohne produktive Playlist, Playlist-/Standby-Responses, Off-Air-Umschalten; Event-Diagnose und ihre tatsächlichen Leser. |
| Erwartete Wirkung | Keine Live-Enumeration, zusammengehörige URL/Status-Werte, weiterhin fehlschlagende echte 404, geladenes Off-Air-Bild; belegte Laufresultate. |
| Fehlende Objekte | Vorhandene Fixtures erzeugen Browser/Testdaten; fehlende produktive Playlist ist Warmup-Voraussetzung. Erwartete Response bzw. Bild fehlt: vorhandener gezielter Timeout führt zu Fehler. Kein Ersatz-Erfolg und keine neue Produktkonfiguration. |

### Scope-Ausschlüsse

Keine zusätzlichen Einschränkungen. **Status aller nachfolgenden Scopegrenzen: bestätigt** (Quelle: `issue.md`, ausdrückliche Scope-Vorgaben des Anwenders; Datum: 2026-12-27). Bereits ausdrücklich im Issue festgelegt: keine Produktänderungen, pauschalen Flaky-Markierungen, deaktivierten Tests oder abgeschwächten Assertions. Unabhängige Stabilitätsbefunde werden mit Beleg gesondert dokumentiert; nachgewiesene Event-/Assertion-Races werden in diesem PR behoben.

## Designentscheidungen

| Bereich | Gewählter Ansatz | Begründung |
|---|---|---|
| Wiederkehrende Event-Listen | Kleiner testinterner `SynchronizedEventBuffer<T>` mit gemeinsamem Gate für Aufnahme und kopierenden Snapshot; keine Live-Collection nach außen. | Mindestens acht Klassen besitzen Leser. Ein Helfer vermeidet abweichende Synchronisationsregeln; ein bloßes `ToList` nach `Where` schützt nicht. Keine neue Bibliothek nötig. |
| Response-Daten | Pro Response unveränderliches `(Url, Status)`-Wertpaar; Klassifikation anhand desselben Paars. | Verhindert auseinanderlaufende parallele Listen. TCS-Erfolg erst nach Aufnahme; erste Playlist-200 kann das konkrete Paar als Ergebnis liefern. |
| Fenster und Cleanup | Benannte synchrone Handler; Fenster bis nach letzter DOM-/Fehlerart-Assertion. Abschluss: Aufnahmegrenze setzen, detach, bereits zugelassene Callback-Aufnahmen abschließen, finaler Snapshot. Detach zusätzlich unbedingt in `finally`. | Ein früher Snapshot darf die abschließende Prüfung später Standby-404 nicht ersetzen. Laufende Callbacks müssen eine definierte Aufnahmegrenze besitzen. |
| Audit-Diagnose | Auch interpolierte Erfolgsdiagnosen und Fehlerzweige synchronisieren; reine Schreiber bleiben bestehen. | Diagnose-Enumeration kann den ursprünglichen Fehler verdecken. Zwei Setup-Fehlerdiagnosen werden gleich mit gehärtet statt als unbelegtes Folgeproblem ausgelagert. |
| Quarantäne | Nur Warmup methodisch `[Flaky]`; vorhandene Off-Air-Markierung bleibt. | Expliziter Auftrag und berichtetes wiederholtes Browser-/OS-Fehlerbild; kein Nachweis allgemeiner Instabilität anderer Tests. Zehn erfolgreiche enthaltene OS-Primärläufe sind späterer Re-Entry, kein lokales Erfüllungsversprechen. |

## Programmabläufe

### Warmup und vollständiges Netzwerkfenster

1. Vor dem bestehenden Seed/Login-/Navigationsablauf benannten `Page.Response`-Handler registrieren. Die Aufnahme eines Callbacks wird an seinem Eintritt erfasst; Klassifikation/URL/Status bleiben synchron, ohne `async void` oder Fire-and-forget.
2. Jede relevante Antwort als vollständiges Paar aufnehmen; danach die vorhandenen Playlist-/Standby-200-Signale bedienen. Alle Leser erhalten kopierte, stabile Snapshots oder das konkrete TCS-Paar.
3. Nach erster Playlist-200 weiterhin `access_token=` und sofort fehlenden Fehlerhinweis prüfen; Standby-200 weiterhin verlangen. Keine neue Netzwerkfreigabe und keine geänderten URL-Filter.
4. Bestehende drei Sekunden und nachgelagerte Fehlerhinweis-/Fehlerartprüfungen vollständig durchlaufen. Native Codes 3/4 und vorhandene zulässige Medienfehler bleiben unverändert; Netzwerkfehler bleiben verboten.
5. Erst nach sämtlichen relevanten DOM-Assertions die Aufnahmegrenze schließen, Handler abmelden und alle vor dieser Grenze zugelassenen, noch laufenden Aufnahmen abwarten. Die Zulassung, Abschlussmarkierung und In-flight-Zählung müssen konsistent synchronisiert sein; Abmelden allein ist keine Callback-Barriere. Der finale Snapshot enthält auch während des Delays und der letzten DOM-Abfragen eingegangene 404.
6. Abschließende fachliche Response-Assertions auf diesem Snapshot ausführen: authentifizierte Playlist-200, Standby-200 und kein Standby-404. Bereits früh mögliche Prüfungen dürfen bleiben, ersetzen diese letzte Prüfung aber nicht.
7. Bei jeder Exception, Timeout oder Cancellation ebenfalls in `finally` detach und laufende Aufnahmen geordnet beenden; Cleanup darf den ursprünglichen Assertion-Fehler nicht durch verlorene Diagnose verdecken. Fenster endet spätestens mit diesem Fehlerabbruch, nicht erst beim Seiten-Dispose.

Beteiligt: `LiveTvE2ETests`, `SynchronizedEventBuffer<T>`, vorhandene Fixtures/TCS.

### Audit-Funde und Bild

1. Alle Event-Schreiber jeder migrierten Diagnoseklasse auf denselben Puffer umstellen, einschließlich zusätzlicher API-Diagnoseeinträge. Vor `Where`, `TakeLast`, `Count`/Bereichsauswahl oder `string.Join` genau einen Snapshot beziehen; vorhandene Filter und Fehlerschwellen erhalten.
2. Beim begrenzten Response-Fenster von `PlaylistDetail_DisplaysImageForEachEntry` benannten Handler mit `try/finally` verwenden; finaler Fehlersnapshot erst nach allen relevanten Bild-/src-Assertions, mit demselben Callback-Abschlussprinzip.
3. Fixture-weite Diagnose-Handler bleiben bis Ende des Testablaufs aktiv. Benannte Abonnements beim Dispose vor Ressourcenabbau abmelden; sichere Snapshots ersetzen keine Diagnosen und verkürzen kein vorhandenes Fenster.
4. `Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage` behält API-/UI-Ablauf und 30-s-Polling; Bedingung wird `img.complete && img.naturalWidth > 0`. Kein zweiter Bildhelfer für diese einzelne Korrektur.
5. Dauerhaften kompakten Audit und Quarantänegrund in `docs/help/stabilitaet/os-interface-tests.md` dokumentieren, einschließlich unveränderter Fälle und Laufgrenzen. Planungsbestandsaufnahme nicht als ausgeführten Stabilitätsnachweis ausgeben.

## Neue Klassen

| Klasse | Typ | Zweck |
|---|---|---|
| `Helpers/SynchronizedEventBuffer<T>` | Testhelfer | Aufnahme und Snapshot synchronisieren; begrenzte Beobachtungen einschließlich Aufnahmeabschluss unterstützen, ohne Playwright-Abhängigkeit. |
| `Infrastructure/Testing/SynchronizedEventBufferTests` | Reguläre xUnit-Testklasse | Deterministische Parallelitäts-, Paarungs-, Fenster- und Cleanup-Regressionen mit kontrollierter Ereignisquelle/Barrieren. |

## Änderungen an bestehenden Klassen

| Klasse | Änderung |
|---|---|
| `LiveTvE2ETests` | Warmup-Erfassung, gepaarte Daten, vollständiger Abschluss, `finally`, methodisches `[Flaky]`; sonstige Methoden unverändert. |
| `PlaylistDetailE2ETests` | `failedImageResponses` auf sicheren Puffer, benannter Handler, vollständiges Fenster und `finally`. |
| `MediaSourceSwitchE2ETests`, `UnlockedSourceE2ETests` | Event-Schreiber und gefilterte Assertion-Leser migrieren. |
| `ProgramSettingsE2ETests` | Alle vier `SevereErrors`-Aufrufpfade migrieren. |
| `UpdatesPageE2ETests` | Gemeinsame Schreiber migrieren; `SevereErrors` des mobilen Tests liest Snapshot. Sechs andere Methoden haben keinen eigenen Leser. |
| `MediaSourceLocalDirectoryE2ETests` | Gemeinsamen Login-Diagnoseleser und alle Schreiber migrieren; betrifft vier Tests. |
| `MediaSourceDeleteE2ETests` | Fehlerdiagnose aus einem Snapshot statt `Count`/Range/Original-Liste. |
| `MediaSourceHiddenInMenuE2ETests`, `BackupUploadE2ETests` | Auch Setup-Fehlerdiagnosen auf sicheren Snapshot umstellen; Request-Zähler/Route-TCS unverändert. |
| `TvSenderOnAirE2ETests` | Ausschließlich geforderte Bildwartebedingung ergänzen. |

Keine neuen produktiven Eigenschaften, Methoden oder Events.

## Datenbankmigrationen

Keine; keine Schema-/Backupänderungen.

## Validierungsregeln

Keine neuen Eingaben oder Schnittstellen. Testbedingungen bleiben fachlich gleich, ergänzt um vollständigen Bildzustand und finalen 404-Nachweis.

## Konfigurationsänderungen

Keine. Vorhandene Trait-Attribute, Timeout-Werte, Retry-/Analyzer-Skripte und CI-Lanes wiederverwenden. Keine Paket-/Versionsänderungen.

## Seiteneffekte und Risiken

- **Callback-Grenze:** Keine Benachrichtigung unter einem Gate ausführen, deren Fortsetzung dasselbe Gate benötigt. TCS verwendet `RunContinuationsAsynchronously`; Abschluss muss ohne Deadlock auch bei Fehler/Cancellation funktionieren.
- **Fensterverlängerung:** Später entdeckte echte 404 können bisher grüne Tests berechtigt rot machen. Nicht durch Filter, frühes Schließen oder Retry verdecken.
- **Browsernachweis:** Früh zurückkehrende Browser-Setupguards sind kein Beleg eines ausgeführten E2E-Ablaufs. Laufartefakte müssen tatsächliche Browserausführung bestätigen.
- **Ausgangsläufe:** Inventar-Baseline brach vor Testausführung am Sandbox-Lesezugriff auf Benutzer-`NuGet.Config` ab. Root hat Restore inzwischen im Ursprungsrepo erfolgreich ausgeführt; der spätere Testlauf darf nötigenfalls `require_escalated` verwenden. Kein solcher Setup-Abbruch gilt als bestehender Assertion-Fehler oder Erfolg.
- **Dokumentation:** Hilfe aktualisieren; README/Release Notes nur soweit ein bestehender passender Wartungsabschnitt betroffen ist, andernfalls begründet ohne Änderung belassen. Keine neue Produktfunktion beschreiben.

### Querschnittsliste

Die einzeln nachvollziehbare Entscheidung für **jede der 446 Fundstellen** steht platzsparend im zugehörigen [Plan-Anhang](plan-audit.md); er gehört verbindlich zu diesem Abschnitt. Quellen/Traits bleiben im [vollständigen Inventar](inventory/querschnitt.md). Der Anhang unterscheidet Änderungen am gemeinsamen Fixture-Pfad von unveränderten Methoden ohne Leser; weder nicht-Browser-OS-Tests noch reine Schreiber werden stillschweigend entfernt. Zusätzlich sind der bereits quarantänisierte Off-Air-Test und die in `inventory/logic.md` genannten Fixture-/Basispfade oben explizit entschieden. Neue Flaky-Kandidaten oder unabhängige Folge-Issues sind statisch nicht belegt.

## Umsetzungsreihenfolge

1. **Rote Regression vor Fix:** Voraussetzung: bestehendes xUnit-Projekt/SDK und nutzbarer Restore. Kontrollierte Event-Mutation gegen den bisherigen unsicheren Erfassungspfad reproduzieren; erwartetes sicheres Verhalten muss rot sein. Exakten Test, Befehl und Fehler protokollieren. Kein fehlender neuer Typ/Compilefehler als roter Nachweis. Danach denselben Test auf den real verwendeten Fixpfad umstellen, nicht auf eine unbenutzte Helferkopie.
2. **Puffer und Warmup:** Voraussetzung: rote Regression aus 1, vorhandene Playwright-Fixtures. Kleinen Helfer implementieren; Warmup vollständig integrieren. Paarungs-/Snapshot-/Abschluss-/finally-Tests und späte 404-Gegenbeispiele hinzufügen. Red/Green belegen.
3. **Audit-Races:** Voraussetzung: geprüfter Puffer aus 2. Alle in obiger Klassentabelle und Anhang bezeichneten Leser/Schreiber im selben PR migrieren. Daten-/Fensterfilter erhalten; Cleanup vervollständigen. Kein Auslagern belegter Assertion-Races.
4. **Bild/Traits/Dokumentation:** Voraussetzung: vorhandene Off-Air-Polling- und Trait-Infrastruktur. `complete` ergänzen, Warmup gezielt markieren, dauerhaften Audit und Re-Entry dokumentieren.
5. **Verifikation und unabhängige Prüfung:** Voraussetzung: 1–4 und verfügbare Browser. Unten stehende Laufmatrix durchführen, Artefakte erhalten. Unabhängiger Prüfer kontrolliert reale Integration, Gegenbeispiele und Mutationsnachweise; Implementierer verfasst keinen eigenen Abnahmebericht.

## Tests

### Neue Tests

| Test / Hilfsmethode | Testklasse | Prüfabsicht |
|---|---|---|
| `Capture_ResponseArrivesDuringAssertion_DoesNotEnumerateMutableCollection` | `SynchronizedEventBufferTests` | **Zuerst rot vor Fix:** deterministische Barrieren erzwingen Mutation während des bisherigen echten Auswertungspfads; danach sicherer integrierter Pfad grün. |
| `Capture_InterleavedResponses_PreservesUrlStatusPairs` | dieselbe | Unterschiedliche URLs/Status, insbesondere 404 vor/nach 200, bleiben korrekt gepaart. |
| `Snapshot_ConcurrentWriter_ReturnsStableIndependentCopy` | dieselbe | Nachträgliche Aufnahme verändert laufende Snapshot-Auswertung nicht; wiederholte parallele Writer/Reader. |
| `Complete_AdmittedCallbackStillRunning_IncludesResponse` | dieselbe | Abschluss wartet kontrolliert auf bereits zugelassene Aufnahme und verliert deren 404 nicht. |
| `Observe_AssertionThrowsOrCancels_DetachesHandler` | dieselbe | Kontrollierte Ereignisquelle mit Teilnehmerzählung: Exception/Timeout/Cancellation melden Handler ab; spätere Ereignisse haben keinen Effekt. |
| `Warmup_Standby404After200_IsRejected` | `LiveTvE2ETests` bzw. testintern wiederverwendeter echter Warmup-Prüfpfad | Gezielte Browser-Route liefert Standby-200, dann tatsächlichen 404 während des 3-s-Fensters; bestehende fachliche Prüfung muss fehlschlagen. Keine bloße künstliche Liste als einziger Nachweis. |
| `Warmup_Standby404DuringFinalHintCheck_IsRejected` | derselbe integrierte Prüfpfad | Kontrollierte Barriere im letzten relevanten DOM-Prüfabschnitt: der dann eintreffende 404 bleibt im finalen Snapshot. Zusätzlich 404 vor erster 200 und in-flight beim Abschluss abdecken. |
| `OffAirImage_IncompleteOrBroken_IsNotAccepted` | Browserregression im betroffenen E2E-Pfad | Verzögerte Bildantwort und defekte Bildantwort werden vor Laden bzw. dauerhaft nicht akzeptiert; erst vollständiges Bild mit positiver natürlicher Breite besteht. |

Negative Szenarien bleiben in der finalen Suite grün, indem sie den erwarteten Assertion-/Timeoutfehler nachweisen. Zusätzlich temporärer Mutationstest: Synchronisation/abschließenden 404-Check/`complete` gezielt entfernen und passende Regression muss rot werden; Änderung anschließend vollständig zurücknehmen. Kein dauerhaft absichtlich fehlschlagender Test.

### Betroffene bestehende Tests und Laufplan

Alle oben aufgeführten Klassen vollständig gefiltert ausführen, nicht nur den ursprünglich gemeldeten Warmup-Test. **Drei aufeinanderfolgende fokussierte Läufe je geänderter Browserklasse** einplanen; bei einmaligem Flake den konkreten Test zusätzlich mehrfach einzeln wiederholen und Primär-/Wiederholungsergebnisse getrennt berichten. Keine Tests deaktivieren oder Assertions abschwächen.

Danach `FlakyConventionTests`, sämtliche neue Regressionen und bestehende Chromium-Konventionstests ausführen; Trait-Discovery muss Warmup als `OsInterface` und `Flaky` zeigen, ohne weitere neue Quarantäne. `dotnet build VideoPlayer.sln -c Debug`, `dotnet build VideoPlayer.sln -c Release`, `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` und `dotnet test tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj` ausführen. Genaue Filter/Befehle, Commit/Umgebung, TRX, Erfolg/Fehler/Skip und Browsernachweise erfassen; unabhängige Flakes einzeln belegen statt pauschal als vorbestehend einzuordnen. Zehn OS-Primärläufe bleiben gesonderte spätere Re-Entry-Messung, lokale Wiederholungen ersetzen sie nicht.

### E2E-Tests (primärer Funktionsnachweis)

| Priorität | Szenario | Testklasse | Akzeptanzkriterium / Warum Browser |
|---|---|---|---|
| Pflicht | Seed ohne produktive Playlist → Login → `/live-tv` → authentifizierte Standby-Playlist/Segment → vollständiges Fehlerfenster | `LiveTvE2ETests` | Reale Browserereignisse, HLS-/native Fehler und DOM werden gemeinsam geprüft; Helfertests allein reichen nicht. |
| Pflicht | Standby-200, später echter HTTP-404, auch während letzter Hint-Prüfung | `LiveTvE2ETests` | Belegt, dass der Synchronisationsfix echte Netzwerkfehler nicht verdeckt. |
| Pflicht | On-Air → Off-Air → Playlist/Standby-404, Guide-200 und vollständig geladenes Ersatzbild | `TvSenderOnAirE2ETests` | Vorhandenen UI-/API-Fluss und verzögertes Bild im Browser erhalten. |
| Pflicht | Vorhandene Playlistbilder und Diagnose-Assertions aller migrierten Klassen | obige Audit-Klassen | Assertions behalten fachlichen Inhalt unter echten Browsercallbacks. |

Keine neue Benutzerinteraktion, Dialoge oder Layoutänderung; deshalb keine neuen geometrischen Assertions erforderlich.

## Akzeptanzszenarien

| # | Szenario / Ausgangszustand | Auslöser und Ablauf | Sichtbare Wirkung / Nachweis |
|---|---|---|---|
| 1 | Happy Path: Fixture/Browser vorhanden, produktive Playlist absichtlich fehlend | Seed/Login, Navigation, Playlist-200 und Segment-200; laufende Aufnahme während sofortiger und später Fehlerhinweis-Prüfung; geordneter Abschluss | Authentifizierte Standby-Auslieferung, kein Netzwerkfehler; Warmup-E2E plus stabiler Endsnapshot. |
| 2 | Response noch ausstehend oder 404 nach erster 200 | TCS wartet mit vorhandenem Timeout; Callback setzt Erfolg erst nach Speicherung. Echter später 404 kommt während Delay/DOM-Abfrage | Fehlende Response führt zu Timeout, 404 zu fachlichem Fehler; Gegenbeispiele belegen beides ohne verlorene Aufnahme. |
| 3 | Assertion schlägt fehl/Cancellation trifft bei aktivem Callback ein | `finally` meldet Handler ab, zugelassene Aufnahme beendet sich; keine Registrierung bleibt zurück | Originalfehler bleibt erkennbar, kontrollierte Quelle meldet keine Teilnehmer; Lifecycle-Regression. |
| 4 | Sender zunächst On-Air, Ersatzbild noch nicht geladen/defekt | Admin schaltet Off-Air; bestehende API-/UI-Abfolge; Polling wartet auf `complete` und positive Breite | Vollständiges Ersatzbild besteht; unvollständiges/defektes Bild erhält keinen falschen Erfolg. |
| 5 | Audit-Methode mit aktiven Diagnose-Events | Bestehender UI-Ablauf, Snapshot vor jeder Diagnose-/Assertion-Enumeration | Fachliche Fehler bleiben lesbar, kein Collection-Fehler; fokussierte Klassenläufe und parallele Pufferregression. |

## Offene Punkte

Keine. Technische Optionen und Scope sind oben entschieden; fehlende Laufnachweise sind auszuführende Verifikation, keine fachlichen Rückfragen. Dieser Plan implementiert nichts und behauptet keine bestandenen Tests.
