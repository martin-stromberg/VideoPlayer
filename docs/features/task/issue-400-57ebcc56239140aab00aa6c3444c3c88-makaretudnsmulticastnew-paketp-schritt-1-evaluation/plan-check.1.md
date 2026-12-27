# Plan-Gegenprüfung

## Ergebnis

**Status:** Plan lückenhaft

Unabhängige Prüfung durch Codex am 2026-12-27 im Worktree `artifacts/400-plancheck`, Branch `issue-400-phase-plancheck`, Basis `789819c7`. Geprüft wurden [Anforderung](requirement.md), [Bestandsaufnahme](inventory.md), deren Detaildokumente zu Modellen, Logik, Betriebsumfeld und Tests, der ergänzende [Primärquellenbestand](inventory/candidate-sources.md) samt Metadaten und der vollständige [Plan](plan.md). Keine Implementierung und keine Änderung des Plans.

## Abgleich Akzeptanzkriterien

| Akzeptanzkriterium | Umsetzung im Plan | Testnachweis im Plan | Status |
|--------------------|-------------------|----------------------|--------|
| A1: Begründete Paketentscheidung | Evaluation und Entscheidung 1–6: harte Gates, Gewichtung, Vergleich, Kosten/Nutzen und Evidenzgrenzen | Quellen-/Matrixprüfung und unabhängige Ergebnisprüfung | Abgedeckt |
| A2: Tatsächliche Serverfähigkeit | Designentscheidung Auswahl; Evaluation 2–4: API-Prüfung, Ausschluss reiner Clients, isolierter PoC | Quellenbelege und praktischer Abgleich des besten serverfähigen Ersatzes | Abgedeckt |
| A3: Vollständiges Profil und Konfigurierbarkeit | API-Flächenvergleich, bestehender Profilvertrag und unveränderte Konfiguration | LAN-Soll-/Ist-Vergleich für PTR, SRV, Hostname, Port, TXT und Adressen; vorhandene Profil-/Konfigurationstests | Abgedeckt |
| A4: Query-, Announce-, Goodbye- und Umschaltlebenszyklus | Laufzeit- und Netzwerknachweis 1–5; Akzeptanzszenarien 1, 2 und 4 | Positive Queries und Goodbye sind geplant; frische negative Queries nach dynamischer Deaktivierung fehlen | Lücke |
| A5: Beide Schalter erforderlich | Unveränderte Konjunktion; Akzeptanzszenario 3 einschließlich fehlendem Setup | Bestehende vier Schalterkombinationen, Fehlerfalltests und Betreiber-Aus-LAN-Fall; keine Absicherung gegen erneute Auffindbarkeit nach Admin-Aus | Lücke |
| A6: Netzwerkumfelder und IP-Familien | Evaluation 3, Laufzeitnachweis 6, Klärungsstand: Bestand einschließlich IP-Familien erhalten; fehlende Umgebungen offen | Quellbefunde, verfügbare Adapter und unabhängiger Ethernetlauf; unbekannte IPv6-/VM-/Docker-Befunde ausdrücklich ungetestet | Abgedeckt |
| A7: Laufzeit und Betriebsplattformen | Evaluation 5 und Klärungsstand: Windows/Linux, aktuelles .NET 11 und historische .NET-10-Frage getrennt | Debug-/Release-Build und volle Suite; Linux-/CI-Verfügbarkeit prüfen; nicht ausgeführte Nachweise bleiben offen | Abgedeckt |
| A8: Pflege und Lieferkette | Evaluation 2 und 6 mit versionierten Primärquellen, Lizenz, Abhängigkeiten, Reife, Fehlerbehandlung und Risiken | Quellenvergleich, dokumentierte Evidenzgrenzen und eigenständige Prüfung | Abgedeckt |
| A9: Explizite Weiterverwendung und Monitoring | Weiterverwendung und Beobachtung 1–4: Risikoakzeptanz, Wochenintervall, konkrete nächste Prüfung und Trigger | Entscheidungsdokument und Review des bestehenden Workflow-Auftrags einschließlich Deduplizierung | Abgedeckt |
| A10: Migration ohne Regression | Harte Paritätsgates; konkrete API-/Test-Nachplanung vor jeder Migration | PoC und erneute Planprüfung vor Produktänderung; keine pauschale Migrationsfreigabe | Abgedeckt |
| A11: Unabhängiger LAN-Nachweis | Konkreter Python-zeroconf-Browser, Produkt außerhalb Testing, isolierte Datenbank, Zeitlinie und Umgebungsprotokoll | Start, Profilauflösung, Umschaltung und Goodbye verbindlich; ohne Nachweis bleibt A11 offen | Abgedeckt |

„Abgedeckt“ bewertet die Planvollständigkeit und bedeutet keine bereits bestandene Produktabnahme.

## Fehlende oder unvollständige Testanforderungen

- [ ] **A4/A5: Nach dynamischer Deaktivierung darf das alte Profil auch durch neue Queries nicht wieder sichtbar werden.** `plan.md`, Zeilen 55–56, 120 und 130, verlangt Rücknahme/Goodbye und danach bereits die Wiederaktivierung; eine frische Browserinstanz beziehungsweise cachefreie PTR-/SRV-/TXT-Anfrage in der ausgeschalteten Phase ist nicht verlangt. Es fehlt ein begrenztes, begründetes negatives Beobachtungsfenster nach Poll und Goodbye bei weiterlaufendem identischem Serverprozess. Erwartet: kein erneutes Advertisement und keine positiven Profilantworten des ausgeschalteten Dienstes; anschließend Wiederaktivierung und erfolgreiche Auflösung. Der Prüfaufbau muss Serverantworten von fremden Instanzen und Browsercache unterscheiden. Der Quellenbefund `inventory/candidate-sources.md`, Zeile 30, beschreibt bei Makaretu verbleibende interne Profile/Katalogrisiken. Goodbye oder ein Remove-Callback allein schließt erneute Antworten auf frische Queries nicht aus. Das ist eine Prüflücke, kein hier nachgewiesener Produktfehler.

## E2E-Abdeckung

| Benutzerfluss / Akzeptanzkriterium | Geplanter E2E-Test | Status |
|------------------------------------|--------------------|--------|
| Start bis sichtbares vollständiges Profil, A3/A4/A11 | Echter Produktprozess und unabhängiger LAN-Browser mit frischer Auflösung | Abgedeckt |
| Admin-Aus/An ohne Neustart, A4/A5/A11 | Bestehender administrativer Einstellungsweg, identische Prozess-ID und LAN-Zeitlinie | Lücke: negativer Query-Nachweis während Admin-Aus fehlt |
| Betreiber-Aus und fehlendes Setup, A5 | Bestehende Schalter-/Setup-Tests plus LAN-Negativfall bei Betreiber-Aus | Abgedeckt |
| Geordneter Shutdown, A4/A11 | Browser/gegebenenfalls TTL-0-Beobachtung; Cacheablauf zählt nicht als Goodbye | Abgedeckt |
| Fehlende LAN-Voraussetzung und Wiederaufnahme | Fehlerprotokoll und erneuter echter Browserlauf; andernfalls A11 offen | Abgedeckt |
| Paketentscheidung und wiederkehrende Prüfung, A1/A8/A9 | Dokument-/Workflow-Prüfung ohne neuen Produktbenutzerfluss | Nicht erforderlich mit Begründung: Dokumentations-/Prüfauftrag, keine neue UI |

## Fehlende oder unvollständige Planbestandteile

- [ ] Den oben beschriebenen negativen Query-Nachweis als eigenen Teil des ausführbaren LAN-Ablaufs und des Umschaltszenarios einplanen, einschließlich Ausgangszustand, Wartefenster, Sollverhalten und dokumentiertem Resultat.

## Hinweise

- Serverfähigkeit ist ein hartes Gate und darf nicht durch Pflegepunkte kompensiert werden. Die neuen Quellen widerlegen eine Serverannahme für TinyDNS/Tmds; Haukcodes IPv4-Beschränkung ist gegenüber Makaretus vorhandenen IP-Familien zu bewerten. Der Plan erlaubt keinen stillen Verlust vorhandenen IPv6-Verhaltens. Er beauftragt ebenso wenig eine neue IPv6-Zusage.
- Die Koordinationsnotiz am Planende ist ausdrücklich eine Arbeitsannahme und keine Nutzerbestätigung oder Governance-Freigabe. Unbekannte Anforderungen dürfen in der späteren Matrix nicht als bestätigt erscheinen.
- Die Linux-Gate-Behandlung ist auf Planungsebene nachvollziehbar: Verfügbarkeit wird geprüft, fehlende Ausführung bleibt offen, Quellbelege ersetzen sie nicht. Zusammen mit dem letzten Planabsatz darf daraus kein vollständig nachgewiesener Abschluss entstehen. Die spätere Dokumentation muss pro Kriterium zwischen bewertet, praktisch bestanden und offen unterscheiden; die vorläufige Weiterverwendung ist keine Linux-Abnahme.
- .NET 11 ist die aktuelle Projektbasis. Metadatenkompatibilität mit historischem .NET 10 ist ausdrücklich kein Laufzeittest; kein unnötiges Retargeting vorgesehen.
- Umfang, fehlende Objekte, Startwartezeit, Fehlerwiederholung und Wiederaufnahme sind beschrieben. Es entsteht keine neue Einschränkung gegenüber der Anforderung. Neue UI-, Berechtigungs-, Layout- oder Datenmodelländerungen sind nicht geplant; zusätzliche geometrische UI-Assertions und EF-Migrationen sind daher nicht erforderlich. Bestehende relevante Tests sind vollständig berücksichtigt.
- Keine Builds oder Produkttests in dieser reinen Planprüfung ausgeführt; die geplanten Ausführungen sind nicht als bestanden gewertet. Schritt 5b bleibt offen. Der Prüfer hat die Lücke nicht selbst im Plan behoben.
