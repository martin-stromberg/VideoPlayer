# Plan-Gegenprüfung

## Ergebnis

**Status:** Plan vollständig

## Abgleich Akzeptanzkriterien

| Akzeptanzkriterium | Umsetzung im Plan | Testnachweis im Plan | Status |
|--------------------|-------------------|----------------------|--------|
| A1: Begründete Paketentscheidung | „Evaluation und Entscheidung“ 1–6: Matrix, harte Gates, Gewichtung, Vergleich und begründetes Ergebnis einschließlich Restrisiken. | Quellen-/Versionsbelege in `evaluation.md`, isolierter Kandidaten-PoC und unabhängige Prüfung in Umsetzungsreihenfolge 1–5. | Abgedeckt |
| A2: Serverseitiges Advertisement | „Designentscheidungen / Auswahl“ und „Evaluation und Entscheidung“ 2–4: tatsächliche API prüfen; reine Client-/Browserfunktion reicht nicht. | Quell-/API-Abgleich und praktischer PoC für den besten geeigneten serverfähigen Ersatz oder belegte Ausschlussgründe. | Abgedeckt |
| A3: Vollständiges konfigurierbares Profil | „Evaluation und Entscheidung“ 3 sowie „Validierungsregeln“ erhalten Instanz, Typ, Port, `.local`-Hostname und TXT einschließlich Konfigurierbarkeit. | Bestehende Profil-/Options-/Konfigurationstests, Soll-/Ist-Vergleich von PTR/SRV/TXT und Adressrecords bei frischer LAN-Query; Akzeptanzszenario 1. | Abgedeckt |
| A4: Start, Queries, Umschaltung und Shutdown | „Laufzeit- und Netzwerknachweis“ 1–5 beschreibt Announce, Antworten, Goodbye und Umschaltung mit identischer Prozess-ID. | Drei verpflichtende E2E-Zeilen; frische cachefreie gezielte PTR-/SRV-/TXT-Negativqueries nach Deaktivierung und Shutdown mit begründetem begrenztem Fenster; erst danach Reaktivierung mit frischer vollständiger Positivquery. | Abgedeckt |
| A5: Beide Schalter und bestehende Tests | „Scope-Klärung“, „Änderungen an bestehenden Klassen“ und Akzeptanzszenario 3 erhalten die Konjunktion und bestehende Setup-Regeln. | Vollständige bestehende Suite einschließlich Worker-/Schalter-/Setup-/Browser-/Alt-Backup-Tests; LAN-Negativfall bei Betreiber-Aus und Umschaltlauf ohne Neustart. | Abgedeckt |
| A6: Netzwerkumfelder und IP-Familien | „Evaluation und Entscheidung“ 3, „Laufzeit- und Netzwerknachweis“ 6 sowie Koordinationsklärung: bestehende IP-Familien erhalten, keine neue IPv6-Zusage; Ethernet/Tailscale, Mehrkarten-/VM-/Docker-/VPN-/Multicastgrenzen bewerten. | Quellenbefund plus verfügbare Adapter-/LAN-Beobachtung; nicht vorhandene Umgebungen und IPv6-Nachweise ausdrücklich ungetestet, keine flächendeckende Zusage aus Ethernet. | Abgedeckt |
| A7: Laufzeit und Plattformen | „Evaluation und Entscheidung“ 5 und Koordinationsklärung: belegter Windows-/Linux-x64-Bestand, aktuelles .NET 11 und historische .NET-10-Frage getrennt. | Debug-/Release-Build und volle Testsuite; verfügbare Plattformläufe technisch prüfen. Linux-Lücke sowie Metadatenbefund gegenüber tatsächlichem .NET-10-Lauf explizit kennzeichnen. | Abgedeckt |
| A8: Pflege und Lieferkette | „Evaluation und Entscheidung“ 2 und „Seiteneffekte und Risiken / Lieferkette“ umfassen konkrete Version, Lizenz, Abhängigkeiten, Maintenance, Reife, Verbreitung, API-Stabilität und Fehlerbehandlung. | Datierte Primärquellen und nachvollziehbare Bewertung; Lizenzprüfung; unbekannte Governance nicht als Freigabe behandeln. | Abgedeckt |
| A9: Explizite Weiterverwendung | „Weiterverwendung und Beobachtung“ 1–4: dauerhaftes Entscheidungsdokument, akzeptierte Risiken, wöchentliches Intervall, nächste Prüfung und konkrete Migrationstrigger. | Prüfung von Entscheidung und geändertem Wochenauftrag einschließlich dauerhaftem Link, Deduplizierung und Wirksamkeit erst auf Default-Branch; Akzeptanzszenario 6. | Abgedeckt |
| A10: Migration ohne Regression | „Evaluation und Entscheidung“ 4–6 und „Änderungen an bestehenden Klassen“: API, Aufwand und Grenzen bewerten; bei notwendiger Migration konkrete API-Abbildung und Regressionstests ergänzen und erneut prüfen, bevor Produktänderungen erfolgen. | PoC sowie A3–A8-Nachweise; zusätzliche migrationsspezifische Planung als zwingendes Gate. Dieser Evaluationsplan gibt keine unbestimmte Migration zur Umsetzung frei. | Abgedeckt |
| A11: Unabhängiger LAN-Nachweis | „Laufzeit- und Netzwerknachweis“ 1–6 nennt echten Produktprozess außerhalb `Testing`, unabhängigen Python-zeroconf-Browser und Ethernet-Umgebung. | Profilauflösung, Start/Umschaltung/Goodbye, gezielte positive und negative Queries, Zeitlinie, Adapter/Version/Firewall und Antwortquellen; fehlender Nachweis bleibt offen. | Abgedeckt |

## Fehlende oder unvollständige Testanforderungen

Keine.

## E2E-Abdeckung

| Benutzerfluss / Akzeptanzkriterium | Geplanter E2E-Test | Status |
|------------------------------------|--------------------|--------|
| Start bis auffindbares, auflösbares Profil / A3, A4, A11 | Akzeptanzszenario 1 und erste Pflichtzeile: echtes Produkt außerhalb `Testing`, unabhängiger LAN-Browser, frische Query und vollständiger Soll-/Ist-Vergleich. | Abgedeckt |
| Admin deaktiviert und reaktiviert ohne Neustart / A4, A5, A11 | Akzeptanzszenario 2 und zweite Pflichtzeile: bestehender Admin-Einstellungsweg, Pollwartezeit, Goodbye, negative PTR-/SRV-/TXT-Queries bei weiter deaktiviertem Schalter, anschließend positive Query nach Reaktivierung bei unveränderter Prozess-ID. | Abgedeckt |
| Betreiber-Aus und fehlendes Setup / A5 | Akzeptanzszenario 3: vorhandene Setup-/Schaltertests und dokumentierter LAN-Negativfall bei Betreiber-Aus. | Abgedeckt |
| Shutdown bis Rücknahme und ausbleibende Antworten / A4, A11 | Akzeptanzszenario 4 und dritte Pflichtzeile: geordnetes Stoppen, Goodbye gegebenenfalls mit TTL 0, anschließend gezielte cachefreie Negativqueries und kein Wiedererscheinen im begründeten Fenster. | Abgedeckt |
| Externe Voraussetzung fehlt oder Advertise scheitert / A4, A11 | Akzeptanzszenario 5: Warnung, bestehender Wiederholungszyklus und erneuter wirksamer Browserlauf nach Wiederherstellung; sonst offener Nachweis. | Abgedeckt |
| Entscheidungs-/Quellen-/Monitoringarbeit / A1, A2, A6–A10 | Dokumenten-, Quellen-, API-/PoC- und Workflowprüfung; keine neue UI, Dialoge oder Navigation. Bestehende ProgramSettings-Browserfälle laufen in der vollen Suite. | Nicht erforderlich mit Begründung: diese Evaluationsarbeit erzeugt keinen neuen Benutzerfluss. |

## Fehlende oder unvollständige Planbestandteile

Keine.

## Hinweise

- Frische unabhängige Wiederprüfung am 2026-12-27 im eigenen Worktree/Branch `issue-400-phase-plancheck2`. Vollständig gelesen: `requirement.md`, `inventory.md`, alle fünf fachlichen Detaildokumente einschließlich `inventory/candidate-sources.md`, aktueller `plan.md` und `todo.md`. Geprüfter Planstand: Commit `629a5138`, enthalten in Ausgangs-HEAD `201a93af`. Keine Plankorrektur oder Produktänderung vorgenommen.
- Der Quellenbestand nennt insbesondere verbleibende Katalogzustände nach Makaretu-Unadvertise. Der aktuelle Plan deckt dieses Gegenbeispiel ausdrücklich ab: Goodbye/Remove allein genügt nicht; während Admin-Aus werden frische gezielte negative Queries wiederholt. Instanz, Hostname, Port und Antwortquelle unterscheiden fremde Instanzen und Cache. Nach Shutdown gilt ein eigener entsprechender Negativnachweis. Ein bloßer Cacheablauf zählt nicht als Goodbye.
- Scope-Klärung, Happy Path, fehlendes Setup, Startwartezeit, 60-s-Poll, Fehlerwiederholung und Wiederaufnahme sind beschrieben. Es gibt keine zusätzliche UI oder projektweite Konventionsänderung und keine `inventory/querschnitt.md`; die Bestands- und Hilfsmitteloberfläche ist berücksichtigt. Bestehende serverseitige Bedienwege und Berechtigungen bleiben unverändert, deren bestehende Browserfälle gehören zur vollen Suite.
- Die Koordinationsklärung ist ausdrücklich eine Arbeitsannahme zur Evaluation des bestehenden Umfangs, keine Nutzerbestätigung und keine neue IPv6-/Plattform-/Governance-Freigabe. Bestehende IP-Familien dürfen nicht entfallen. Bei neuer Zusage, Funktionswegfall oder nötiger Migration verlangt der Plan erneute konkrete Klärung. Damit wird kein ungeklärter Bedarf stillschweigend ausgeschlossen.
- „Plan vollständig“ bewertet ausschließlich die vollständige Planung, keine bereits erfüllte Produktabnahme. LAN-Preflight beweist kein Produktprofil. A11 bleibt bis zum echten unabhängigen Browserlauf offen. Linux-Ausführung, IPv6-/Zusatzumgebungsnachweise und historische .NET-10-Laufzeitbelege dürfen aus Windows/.NET-11-Erfolgen oder Paketmetadaten nicht abgeleitet werden. Die spätere Entscheidung und Abnahme müssen diese Evidenzgrenzen ehrlich ausweisen.
