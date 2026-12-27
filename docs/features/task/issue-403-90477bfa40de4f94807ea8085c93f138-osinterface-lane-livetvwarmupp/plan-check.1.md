# Plan-Gegenprüfung

## Ergebnis

**Status:** Plan lückenhaft

## Abgleich Akzeptanzkriterien

| Akzeptanzkriterium | Umsetzung im Plan | Testnachweis im Plan | Status |
|--------------------|-------------------|----------------------|--------|
| Warmup ohne unsynchronisierte Live-Listen; benannter Handler mit finally-Abmeldung | Designentscheidungen und Warmup-Ablauf 1–7; synchronisierte Aufnahme, vollständiges Fenster und Callback-Abschluss | Rote Mutation-vor-Fix-Regression, stabile Snapshot-Kopie, In-flight-Abschluss und Exception/Timeout/Cancellation-Cleanup | Abgedeckt |
| Atomare URL-/Status-Paarung | Ein unveränderliches Paar je Response; TCS erst nach Speicherung, keine indexbasierte Zusammenführung | Capture_InterleavedResponses_PreservesUrlStatusPairs; reale Warmup-E2E | Abgedeckt |
| Echte 404 und Netzwerkfehler bleiben sichtbar | Finale Response-Assertions erst nach 3-s-Delay und sämtlichen DOM-/Fehlerartprüfungen; zugelassene Callbacks werden abgeschlossen | Browser-404 nach 200 und während letzter Hint-Prüfung; zusätzlich 404 vor 200/in-flight; gezieltes Entfernen des finalen Checks muss Regression rot machen | Abgedeckt |
| Gezieltes Flaky zusätzlich zu OsInterface; Grund und Re-Entry dokumentiert | Nur methodische Warmup-Markierung; vorhandene Off-Air-Markierung erhalten; zehn enthaltene erfolgreiche OS-Primärläufe | Trait-Discovery, FlakyConventionTests, Dokuprüfung und getrennte Primär-/Retry-Artefakte | Abgedeckt |
| Tatsächlich geladenes Off-Air-Bild | Bestehendes Polling um complete ergänzen, vorhandenen UI-/API-Fluss und Timeout erhalten | OffAirImage_IncompleteOrBroken_IsNotAccepted plus vorhandene On-/Off-Air-E2E; Mutation der complete-Bedingung | Abgedeckt |
| Vollständiger nachvollziehbarer Audit; alle Assertion-Races im selben PR | Klassenänderungen sowie verbindlicher Plan-Anhang mit Entscheidungen für sämtliche 446 Inventarmethoden; auch Diagnose-Leser und Setup-Fehlerpfade | Alle geänderten Browserklassen dreimal; neue Pufferregressionen; unabhängige Integrations-/Mutationsprüfung | Abgedeckt |
| Relevante Läufe und ehrlicher Umgang mit unrelated Flakes | Fokusläufe, Metatests, Debug-/Release-Build, volle Haupt- und Markdown-Suite; kein Deaktivieren/Abschwächen, kein pauschales preexisting | Exakte Befehle, TRX, Erfolg/Fehler/Skip und wirkliche Browserausführung dokumentieren | Abgedeckt |
| Vollständige Scope-Klärung einschließlich Status der Ausschlüsse | Verarbeitungseinheit, Ereignisse, Wirkung und fehlende Objekte vollständig; Ausschlüsse begründet aus issue.md übernommen, aber ohne Status offen/bestätigt | Dokumentenprüfung | Lücke |

## Fehlende oder unvollständige Testanforderungen

Keine festgestellt.

## E2E-Abdeckung

| Benutzerfluss / Akzeptanzkriterium | Geplanter E2E-Test | Status |
|------------------------------------|--------------------|--------|
| Fehlende produktive Playlist → Seed/Login → live-tv → authentifizierte Standby-Auslieferung → vollständiges Fehlerfenster | Bestehender Warmup mit integrierter Erfassung und fokussierten Wiederholungen | Abgedeckt |
| Echter Standby-404 vor/nach 200 und während letzter DOM-Prüfung | Warmup_Standby404After200_IsRejected und Warmup_Standby404DuringFinalHintCheck_IsRejected auf realem Browser-/Prüfpfad | Abgedeckt |
| On-Air → Off-Air → Playlist/Standby-404, Guide-200 und geladenes Ersatzbild | Bestehender Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage plus verzögerte/defekte Bildantwort | Abgedeckt |
| Playlistbilder und Diagnose-Assertions der migrierten Klassen | Alle betroffenen Klassen vollständig und dreimal fokussiert; bestehende fachliche Assertions bleiben erhalten | Abgedeckt |
| Trait-Konvention, Quarantänedokumentation und Scope-Status | Metatests/Discovery bzw. Dokumentenprüfung; keine neue Nutzeraktion | Nicht erforderlich mit Begründung |

## Fehlende oder unvollständige Planbestandteile

- [ ] In plan.md:16–18 die übernommenen Scope-Ausschlüsse ausdrücklich mit Status `bestätigt` kennzeichnen (Produktcodeänderungen, pauschale Flaky-Vergabe, deaktivierte/abgeschwächte Tests sowie gesonderte Einordnung unabhängiger Stabilitätsbefunde). Ihre Begründung durch den expliziten Issue-Scope ist vorhanden. lifecycle/plan-check.md verlangt für **alle** Ausschlüsse einen Status `offen`/`bestätigt` und wertet einen fehlenden Status ausdrücklich als Lücke. Es fehlt keine fachliche Entscheidung; eine erneute Nutzerbestätigung ist hierfür nicht nötig.

## Hinweise

- Unabhängige statische Planprüfung am 2026-12-27 gegen issue.md im Repository-Root, requirement.md, inventory.md und sämtliche verlinkten Inventardetails sowie plan.md/plan-audit.md; keine Implementierung und keine Laufabnahme.
- Inventar und Plan-Anhang maschinell nach Methodenschlüsseln verglichen: jeweils 446 Einträge, keine Differenz. Alle unterschiedlichen Befund-/Entscheidungsgruppen geprüft; die repositoryweite Eventsuche und gezielte Quellenlektüre bestätigen die relevanten Listenpfade. Insbesondere LiveTvE2ETests.cs:208–280, PlaylistDetailE2ETests.cs:378–406, MediaSourceLocalDirectoryE2ETests.cs:283, MediaSourceDeleteE2ETests.cs:156 sowie SevereErrors in ProgramSettings/Updates und die übrigen Diagnose-Schreiber/-Leser sind im Plan enthalten.
- TvSenderOnAirE2ETests.cs:101 pollt bereits naturalWidth; der Plan berücksichtigt diesen tatsächlichen Bestand und ergänzt gezielt complete. Reine Event-Schreiber sowie bestehende sichere TCS-/ConcurrentQueue-Pfade werden begründet unverändert belassen.
- Kein fachlicher Scopeverlust, keine flächige Flaky-Verdeckung und keine fehlende Testanforderung festgestellt. Callback-Grenze, späte 404, Red/Green am verwendeten Pfad und unabhängige Gegen-/Mutationsprüfung sind ausdrücklich geplant. Die einzige Lücke ist der formale Ausschlussstatus.
- Der bekannte NuGet.Config-Sandboxzugriff ist im Plan als lösbare Laufvoraussetzung behandelt; er begründet keinen Scopeausschluss. In dieser Planprüfung wurden keine Builds/Tests ausgeführt und keine Erfolge behauptet.
