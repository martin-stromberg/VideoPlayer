# Umsetzungsplan: Pflegeentscheidung zur mDNS-Integration

## Übersicht

Issue #400 wird durch eine quellenbasierte Kandidatenevaluation, eine begründete Paketentscheidung und überprüfbare API-/Netzwerknachweise bearbeitet. Weiterverwendung von `Makaretu.Dns.Multicast.New` ist ausdrücklich zulässig; ein Wechsel wird erst durch belegten Nutzen gegenüber Integrations-, Betriebs- und Wartungsrisiken begründet. Dieser Plan trifft noch keine Paketentscheidung und verändert kein Laufzeitverhalten.

## Scope-Klärung

| Feld | Festlegung |
|------|------------|
| Verarbeitungseinheit | Serverseitiges DNS-SD-Dienstprofil einschließlich Veröffentlichung, Query-Beantwortung und Rücknahme; Paketpflegeentscheidung für diese Integration. |
| Auslösende Ereignisse | Betriebsbereiter Anwendungsstart, bestehender Admin-Schalter, passende Netzwerkquery, Anwendungsshutdown; wiederkehrende Paketprüfung für die Pflegeentscheidung. |
| Erwartete Wirkung | Auffindbares und auflösbares Profil im LAN bei beiden aktiven Schaltern; Rücknahme bei Deaktivierung/Shutdown; nachvollziehbare Entscheidung und künftige Überwachung. |
| Umgang mit fehlenden Objekten | Worker erstellt das Profil bei Aktivierung; `ProgramSettingsService` erstellt fehlendes Setup nach bestehendem Muster. Ohne aktive Schalterkonjunktion kein Advertisement. Unlesbare Einstellungen, Startwartezeit und Fehlerwiederholung behalten das bestehende Verhalten. Kandidaten ohne Serverfunktion werden verworfen. Ein fehlender Netzwerk-/Plattformnachweis bleibt offen. |
| Belegte Basis | Windows x64 und Linux x64 laut Auslieferung/Installationsdokumentation; aktuelles `net11.0` und SDK 11.0.101. Laufende Umgebung ist Windows; Linux wurde bisher nicht getestet. |
| Noch unbestimmte Umgebung | IPv6-Pflicht, zusätzliche Plattformen, verbindliche VPN-/VM-/Container-/Mehrkartenfälle und Betriebszusagen werden nicht erfunden. Beobachtungen hierzu ausdrücklich von zugesicherter Abdeckung trennen. |

### Scope-Ausschlüsse

Keine zusätzlichen Einschränkungen gegenüber [requirement.md](requirement.md). Insbesondere werden IPv6, Container oder weitere Plattformen nicht pauschal ausgeschlossen. Die dort festgelegte serverseitige Evaluation verlangt keine neue Clientfunktion oder UI. Eine vollständige Neuentwicklung wird nur als Rückfalloption bewertet, falls kein Kandidat fachlich trägt.

## Designentscheidungen

| Bereich | Geplanter Ansatz | Begründung |
|---------|------------------|------------|
| Entscheidung | Bestand als gleichberechtigten Kandidaten bewerten; keine Migration allein wegen Release-Alters. | A1/A9 verlangen Nutzen-/Risikoabwägung, keinen automatischen Austausch. |
| Auswahl | Serverfähigkeit und Profil-/Lifecycle-Parität als harte Gates; danach Pflege/Lieferkette, Plattform-/Netzverhalten und Aufwand gewichten. | Reines Browsing erfüllt A2 nicht; ein aktiveres Repository ersetzt keine benötigte API. |
| Nachweise | Öffentliche Primärquellen mit Abrufdatum und konkreter Version/Commit, kleine isolierte API-Prüfung bei geeignetem Ersatz; Produkt-LAN-Test unabhängig vom verwendeten Paket. | Aktuelle Recherche und tatsächlich genutzte Fähigkeiten müssen nachprüfbar sein. |
| Ungeklärte Umgebung | Konservative Weiterverwendung bei unverändertem Laufzeitvertrag ist grundsätzlich bewertbar; offene zusätzliche Zusagen als Einschränkung der Evidenz und Wiederbewertungstrigger führen. | Keine neue Abdeckungszusage entsteht durch Beibehaltung. Ein nachgewiesener bestehender Defekt oder verbindlicher unerfüllter Bedarf darf dadurch nicht übergangen werden. |
| Monitoring | Bestehenden Wochenauftrag ergänzen, keine neue Automatisierung. | `.github/workflows/review-nuget-weekly.yml` führt bereits montags 05:00 UTC eine deduplizierte Paketprüfung an. |

## Programmabläufe

### Evaluation und Entscheidung

1. In `evaluation.md` Anforderungen A1–A11, harte Gates und Gewichtung vor dem Vergleich festhalten: Pflege/Lieferkette 40 %, API-/Betriebsreife 25 %, Plattform-/Netzwerkeignung 25 %, Integrations-/Wartungsaufwand 10 %. Belege und offene Werte neben jeder Bewertung führen; unbekannt zählt nicht als erfüllt. Ein Gate-Fehler kann nicht durch Punkte ausgeglichen werden.
2. Für Bestand 0.38.0, `Haukcode.Mdns`, `TinyDNS` und `Tmds.MDns` jeweils konkrete Paket-/Quellversion, Repository, Server-API, Abhängigkeiten, Lizenz, Releases/Maintenance, offene relevante Fehler, Verbreitungsindikatoren, Fehlerbehandlung und API-Stabilität prüfen. Issue-Vermutungen ausdrücklich bestätigen oder widerlegen. Falls der Name nicht eindeutig ist, die Identität klären statt einen ähnlich benannten Client zu bewerten.
3. Die direkt verwendete Fläche von `MdnsAdvertiserWorker` abgleichen: `ServiceDiscovery`, `ServiceProfile`, `DomainName`, `Advertise`, `Announce`, `Unadvertise`, `Dispose`, Hostname und TXT. Query-Antworten, Goodbye, Interfaceauswahl und IP-Familien anhand Quellcode/Dokumentation bewerten und mit Laufzeitbelegen abgleichen.
4. Für den besten serverfähigen Ersatz einen kleinen isolierten Proof of Concept ausführen, sofern ein solcher Kandidat existiert: Kompilierbarkeit auf der aktuellen Projektbasis, gleiches Profil, Queries und Start/Stop prüfen. Kein neuer Produktadapter allein für den Vergleich. Falls kein Ersatz fachlich trägt, Eigenimplementierung mit Protokoll-, Timing-, Konflikt-, Interface- und Wartungsrisiken vergleichen; keine pauschale Implementierungszusage.
5. Windows/Linux und heutiges .NET 11 anhand Bestand plus verfügbaren Ausführungsnachweisen bewerten. Die historische .NET-10-Frage getrennt als Metadaten-/Kompatibilitätsbefund oder tatsächlichen Test kennzeichnen; .NET-11-Erfolg nie als .NET-10-Test ausgeben. Kein Retargeting des Produkts für einen historischen Issue-Stand.
6. Entscheidung samt Matrix, Kosten/Nutzen, verworfenen Optionen, Restrisiken und Evidenzgrenzen dokumentieren. Begründete Weiterverwendung bevorzugen, wenn kein belegter Mehrwert die Wechselrisiken überwiegt. Bei notwendig werdender Migration die konkrete Änderungsliste und Tests anhand der gewählten API ergänzen und vor Produktänderungen erneut prüfen; dieser Evaluationsplan enthält keine spekulativen Klassen oder API-Versprechen.

### Weiterverwendung und Beobachtung

1. Bei Weiterverwendung die dauerhafte Entscheidung unter `docs/projects/task/issue-400-57ebcc56239140aab00aa6c3444c3c88-makaretudnsmulticastnew-paketp/decision.md` mit Version, Gründen und ausdrücklich akzeptierten Pflege-/Lieferketten-/Netzwerkrisiken erstellen. Dieser Ablageort liegt außerhalb des transienten Featureverzeichnisses und bleibt beim Lifecycle-Aufräumen erhalten; der Wochenauftrag verlinkt direkt dorthin. Technische Empfehlung und erteilte Produktfreigabe unterscheiden; keine unbekannte Governance-Freigabe behaupten.
2. Den Issue-Text der bestehenden Wochenprüfung um das ausgewählte mDNS-Paket, Link auf die Entscheidung und folgende Trigger ergänzen: neue relevante Schwachstelle; depreziertes/archiviertes Paket oder verlorene Bezugsquelle; reproduzierter Advertise-/Query-/Goodbye-Defekt; Bruch mit unterstütztem .NET/Windows/Linux; neu verbindlicher IPv6-/Plattform-/Netzbedarf; neue Lizenz-/Governance-Vorgabe; nachweislich geeigneter gepflegter Ersatz mit relevantem Vorteil.
3. Intervall ausdrücklich wöchentlich festhalten, erste Folgeprüfung nach dem geplanten Ergebnisdatum 2026-12-27 am 2026-12-28 (bei späterem Abschluss nächster Montag). Zeitplan wird erst auf Default-Branch wirksam. Bis dahin nächsten bestehenden Review-Vorgang benennen; keinen bereits erfolgten Schedulerlauf behaupten.
4. Bei einem Trigger erneute Bewertung mit Befund, Dringlichkeit und gegebenenfalls Migrationsvorschlag im Review-Vorgang dokumentieren. Ein unverändert offener Review-Vorgang muss die Folgeprüfung aufnehmen, da der Workflow dedupliziert. Keine pauschale Migration ohne Funktionsprüfung.

### Laufzeit- und Netzwerknachweis

1. Produkt außerhalb `Testing` mit isolierter Datenbank, eindeutigem Instanznamen und dokumentierter Bindung starten. Erwartete Portableitung, Hostname und TXT vorab aus Konfiguration festhalten. Kein Produktionssetup verändern.
2. Unabhängigen Python-zeroconf-Browser aus der vorbereiteten venv auf dem Ethernet-LAN-Interface benutzen. Empfangs-Preflight ist bereits gelungen; das beweist noch kein VideoWebPlayer-Profil. Paket-/Browser-Version, Adapter/IP-Familie, weitere aktive Adapter und Firewallbedingungen protokollieren.
3. Aktives Profil beobachten und mit frischer Browserinstanz passende Query auslösen/auflösen. PTR, SRV mit Port/Zielhostname und TXT sowie erreichbare Adressrecords gegen die Sollwerte prüfen. Eine reine Server-Logzeile oder lokaler Cache ist kein Nachweis.
4. Über den bestehenden administrativen Einstellungsweg deaktivieren; nach dem dokumentierten 60-s-Poll plus begründetem Messpuffer muss die Veröffentlichung zurückgenommen sein. Goodbye/Browser-Remove dokumentieren, dann bei weiterhin deaktiviertem Admin-Schalter und identischer Serverprozess-ID mit einer frischen cachefreien Browserinstanz gezielte PTR-, SRV- und TXT-Queries für das eindeutige Testprofil senden. Ein vorab begründetes, begrenztes Beobachtungsfenster einschließlich Query-Wiederholungen protokollieren: keine positiven Profilantworten des Testservers, kein erneutes Advertisement und kein Wiedererscheinen des Profils. Fremde Instanzen und Browsercache anhand Instanzname, Zielhostname, Port und Antwortquelle unterscheiden; Goodbye/Remove allein genügt nicht. Erst nach diesem Negativnachweis wieder aktivieren, ohne den Serverprozess zu ändern; Profil muss erneut erscheinen und eine frische positive Query vollständig beantworten. Zeitpunkte, Abfragen, Fensterdauer und Resultate beider Phasen dokumentieren; fehlender Negativnachweis bleibt offen.
5. Geordnet herunterfahren und Goodbye beobachten. Browser-Remove-Callbacks und, soweit nötig, unabhängige Paketbeobachtung mit TTL 0 dokumentieren; Cacheablauf allein nicht als Goodbye ausgeben. Anschließend bei beendetem Testprozess frische cachefreie gezielte PTR-/SRV-/TXT-Queries im dokumentierten begrenzten Beobachtungsfenster senden: keine positiven Antworten für das Testprofil und kein Wiedererscheinen. Fremde Instanzen wie im Umschaltnachweis unterscheiden. Falls Shutdown-Goodbye oder anschließender Negativnachweis nicht beobachtbar ist, Ursache und verbleibende Nachweislücke benennen.
6. Mehrkartenverhalten (vorhanden: Ethernet und Tailscale), VM/Docker/VPN und nicht multicastfähige Interfaces anhand Paketimplementierung und tatsächlich verfügbarer Adapter untersuchen. Nicht vorhandene Umgebungen und IPv6-Nachweise als ungetestet ausweisen. Keine flächendeckende Zusage aus einem Ethernetlauf ableiten.

Beteiligte Komponenten: `MdnsAdvertiserWorker`, `MdnsServiceProfileBuilder`, `ProgramSettingsService`, unabhängiger DNS-SD-Browser. Bei Start wird auf `ApplicationStarted` gewartet; bei fehlgeschlagenem Advertisement erfolgt der vorhandene nächste Versuch im 60-s-Zyklus. Bei fehlender LAN-Voraussetzung bleibt A11 offen, bis der unabhängige Browserlauf gelingt.

## Neue Klassen

Keine für die Evaluation oder begründete Weiterverwendung erforderlich. Ein isolierter Kandidaten-PoC ist Testmaterial und keine zugesagte Produktarchitektur.

## Änderungen an bestehenden Klassen

Keine bei Weiterverwendung. `MdnsAdvertiserWorker`, Profilbuilder, Optionen/Validator, Registrierung, Setup und Admin-Seite behalten ihre bestehenden Verträge. Ergibt die Evaluation eine erforderliche Migration, muss deren konkrete API-Abbildung hier vor Umsetzung ergänzt werden; keine Migration durch bloßes Austauschen des Paketnamens.

## Datenbankmigrationen

Keine. Vorhandene Setup-Spalte und Alt-Backup-Regel bleiben erhalten.

## Validierungsregeln

Keine neuen Eingaben oder Regeln. Instanzname, Diensttyp, Portbereich und bestehende Schalterlogik bleiben erhalten. Im Nachweis gelten Port 1–65535, Hostname mit `.local`, Diensttyp `_videowebplayer._tcp.local.` und TXT `path=/`, `app=VideoWebPlayer` beziehungsweise die vorhandene erlaubte Konfiguration als Sollvertrag.

## Konfigurationsänderungen

Keine neuen Anwendungseinstellungen. Nur der Prüfauftrag in `.github/workflows/review-nuget-weekly.yml` wird konkretisiert; Cron, Rechte und Deduplizierung bleiben erhalten.

## Seiteneffekte und Risiken

- **Abdeckung:** Windows/Linux sind belegter Bestand, aber bislang fehlt ein Linux-Lauf. Ohne Laufzeitumgebung die Lücke ausdrücklich berichten; fehlende Ausführung nicht mit einem Quellbeleg verwechseln.
- **Umfeldzusagen:** Offene IPv6-/Zusatzplattform-/Governance-Fragen blockieren Recherche und konservative Beibehaltung nicht automatisch. Eine neue Zusage, nachgewiesene Regelverletzung oder eine Entscheidung mit geänderter Laufzeitwirkung benötigt dagegen konkrete Klärung vor Freigabe.
- **Lieferkette:** Alter, geringe Aktivität und indirekte Abhängigkeiten sind zu bewerten, kein automatisches Sicherheitsurteil. Bei Kandidaten mit Copyleft-Lizenz rechtliche Integrationsrisiken kennzeichnen und Lizenzprüfung durchführen; keine Lizenz-Whitelist erfinden.
- **Netzwerk:** Firewall, Caches, konkurrierende Instanzen, andere Interfaces und geänderte Adapter können Messungen verfälschen. Ausgangsbedingungen, Zeitfenster und frische Queries sind Teil des Nachweises.
- **Dokumentation:** Hilfe/README nur bei geänderter Bedienung, Installation oder belegtem Korrekturbedarf anpassen; Release Notes mit dem tatsächlichen Evaluationsergebnis aktualisieren. Keine neue UI und keine Screenshots ohne betroffene Oberfläche.
- **Querschnitt:** Keine projektweite Konventionsänderung und keine `inventory/querschnitt.md` vorhanden. Separater UDP-Discovery-Kanal bleibt funktional unabhängig.

## Umsetzungsreihenfolge

1. **Matrix und Quellenvergleich erstellen.** Voraussetzungen: vollständige Anforderung/Bestandsaufnahme, Zugriff auf aktuelle Primärquellen. Ergebnis: `evaluation.md` mit Abrufdatum, Versionen, Gate-/Gewichtungsbewertung und API-/Netzwerkbefunden.
2. **Geeigneten Ersatz praktisch abgleichen.** Voraussetzungen: identifizierter serverfähiger Kandidat, .NET-11-SDK, erforderliche Pakete und unabhängiger Browser. Ergebnis: kleiner isolierter API-PoC oder belegte Ausschlussgründe, Aufwand und Risiken; keine Produktänderung.
3. **Entscheidung und Monitoring festhalten.** Voraussetzungen: Vergleich und PoC-Befunde. Ergebnis: dauerhaftes `docs/projects/task/issue-400-57ebcc56239140aab00aa6c3444c3c88-makaretudnsmulticastnew-paketp/decision.md`, explizite Risikoakzeptanz/Trigger bei Weiterverwendung und Wochenauftrag mit nach Lifecycle-Aufräumen stabilem Entscheidungslink. Bei nötiger Migration zuerst Plan um konkrete APIs und Regressionstests ergänzen.
4. **Build-/Test- und LAN-Abnahme durchführen.** Voraussetzungen: finaler Entscheidungsstand, SDK/Restore und Playwright, vorbereitete Browser-venv, freies LAN-Testprofil und erforderliche Netzwerkberechtigungen. Ergebnis: `test-results.md` mit exakten Befehlen, Umgebung, Logs und offenen Nachweisen. Fehlende Voraussetzungen nicht als erfolgreichen Test überspringen.
5. **Unabhängig prüfen und Dokumentation abschließen.** Voraussetzungen: tatsächliche Änderungen und Belege. Entscheidung, Wochenauftrag und Nachweise gegen A1–A11 prüfen lassen; Hilfe/README/Release Notes bedarfsgerecht aktualisieren. Ergebnis und offene Produktentscheidungen vollständig übergeben.

## Tests

### Neue Tests

Keine neuen Produkt-Unit-Tests bei unverändertem Code allein zur Dokumentationsabsicherung. Ein unabhängiger Browserlauf ist neu erforderlich; ein reproduzierbares Hilfsskript darf beim Nachweis dokumentiert werden. Bei Migration sind neue API-/Lifecycle-Regressionstests vor Implementierung konkret zu planen; Netzwerkannahmen dürfen nicht durch Mocks als erfüllt gelten.

### Betroffene bestehende Tests

Bei Weiterverwendung keine Anpassung. Bestehende `MdnsServiceProfileBuilderTests`, `MdnsAdvertiserWorkerTests`, `MdnsOptionsValidatorTests`, `MdnsConfigurationTests`, `MdnsRegistrationTests`, `ProgramSettingsServiceTests`, `ProgramSettingsE2ETests` und der Alt-Backup-Test müssen unverändert grün bleiben.

Verpflichtend ausführen und mit Exit-Code/Ergebnis dokumentieren:

- `dotnet build VideoPlayer.sln -c Debug`
- `dotnet build VideoPlayer.sln -c Release`
- `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` als volle Suite ohne Filter; einmalige Playwright-Ausfälle einzeln mehrfach wiederholen und ehrlich berichten, nichts abschwächen/deaktivieren.
- `dotnet test tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj` und Markdown-/Secret-Hooks für geänderte Dokumentation/Workflow.

### E2E-Tests (primärer Funktionsnachweis)

| Priorität | Szenario | Nachweis | Kriterium | Warum erforderlich |
|-----------|----------|----------|-----------|--------------------|
| Pflicht | Start, frische Query, vollständiges Profil | Produktprozess außerhalb `Testing` und unabhängiger LAN-Browser | A3/A4/A11 | Bibliothek und reale Netzwerkschnittstelle sind im Bestandstest nicht aktiv. |
| Pflicht | Admin aus: Goodbye/Remove und frische negative Queries; danach an und positive Query ohne Neustart | Bestehender Admin-Einstellungsweg plus cachefreie gezielte PTR-/SRV-/TXT-Queries, begründetes Beobachtungsfenster und LAN-Zeitlinie mit identischer Prozess-ID | A4/A5/A11 | Rücknahme allein schließt erneute Antworten oder Wiedererscheinen während Admin-Aus nicht aus. |
| Pflicht | Geordneter Shutdown, Rücknahme und anschließende negative Queries | Browser-/Goodbye-Nachweis, bei Bedarf TTL-0-Beobachtung; danach cachefreie gezielte PTR-/SRV-/TXT-Queries ohne positive Profilantwort oder Wiedererscheinen im begründeten Beobachtungsfenster | A4/A11 | Stop-Aufruf allein beweist keine Rücknahme im LAN. |

Keine neue UI-Interaktion oder Layoutänderung; daher keine zusätzlichen UI-E2E-Tests oder Screenshots erforderlich. Bestehende Browserfälle bleiben Bestandteil der vollen Suite. LAN-Abnahme wird durch sie nicht ersetzt.

## Akzeptanzszenarien

| # | Szenario | Auslöser/Ausgangszustand | Vollständiger Ablauf und sichtbare Wirkung | Nachweis |
|---|----------|-------------------------|--------------------------------------------|----------|
| 1 | Happy Path | Betriebsbereiter Start, beide Schalter an, Profil noch nicht vorhanden | Worker erstellt Profil und announced; unabhängiger Browser findet den Dienst, frische Query löst Instanz, Typ, Port, `.local`-Ziel und TXT korrekt auf. | Zeitgestempelter LAN-Nachweis, Soll-/Ist-Vergleich. |
| 2 | Dynamische Umschaltung | Laufender veröffentlichter Dienst | Admin speichert aus; während Pollwartezeit dokumentiert aktiv, danach Goodbye/Rücknahme. Bei weiter ausgeschaltetem Admin-Schalter frische cachefreie gezielte PTR-/SRV-/TXT-Queries wiederholen: im begründeten begrenzten Beobachtungsfenster keine positiven Profilantworten, kein erneutes Advertisement und kein Wiedererscheinen. Erst danach Admin an; nächster Poll erstellt Profil und frische positive Query löst es vollständig auf. Prozess-ID bleibt durchgehend gleich. | Admin-/Browser-Zeitlinie mit 60-s-Intervall, begründetem Messpuffer und negativem Query-Fenster; Abfragen/Antwortquellen unterscheiden Testprofil, fremde Instanzen und Cache. |
| 3 | Betreiber aus / fehlendes Setup | Kein aktives Profil; Betreiber aus oder Setup noch nicht angelegt | Kein Advertisement bei Betreiber aus unabhängig vom Admin-Wert. Bei Setup-Anlage bleibt vorhandener Standard maßgeblich; Veröffentlichung nur nach beiden aktiven Schaltern und Betriebsbereitschaft. | Bestehende Schalter-/Setup-Tests plus dokumentierter LAN-Negativfall bei Betreiber aus. |
| 4 | Shutdown | Aktives Profil, Browser hört bereits zu | Geordnetes Stoppen führt zu Rücknahme; Browser bzw. TTL-0-Beobachtung zeigt Goodbye. Bei beendetem Prozess bleiben anschließende frische cachefreie PTR-/SRV-/TXT-Queries im begründeten begrenzten Fenster ohne positive Antworten für das Testprofil oder Wiedererscheinen. Beobachtungslücke bleibt als solche offen. | Zeitgestempeltes Stop-/Netzwerkprotokoll mit Query-Fenster, Abfragen und Zuordnung der Antwortquellen. |
| 5 | Netz-/Startfehler | Browser/LAN nicht verfügbar oder Advertisement misslingt | Anwendung behält bestehende Warnung und Wiederholungslogik; nach wiederhergestellter Voraussetzung erneuter wirksamer Messlauf. Kein Erfolg durch Serverlogs allein. | Fehlerbedingungen und erneuter Browserlauf; andernfalls A11 offen. |
| 6 | Weiterverwendung und Folgeprüfung | Vergleich abgeschlossen, keine Migration gewählt | Entscheidung nennt Risiken und Trigger; Wochenauftrag fordert konkrete mDNS-Prüfung an, nächste Prüfung ist terminiert. Ein neuer verbindlicher Bedarf führt zur Wiederbewertung. | Entscheidungsdokument und Review des Workflow-Issue-Texts; kein behaupteter zukünftiger Lauf. |

## Klärungsstand vor Planprüfung (Koordination, 2026-12-27)

Der Root-Koordinator hat die im Plan genannten Punkte anhand des Nutzerauftrags eingeordnet. Dies ist eine dokumentierte Arbeitsannahme, keine eingegangene Nutzerbestätigung oder erfundene Risiko-/Governance-Freigabe:

- **IPv6 und zusätzliche Umgebungen:** Die optionale IPv6-Rückfrage ist weiterhin unbeantwortet. Autorisiert ist die Evaluation auf aktuellem `staging`, kein neuer Plattform- oder IPv6-Support. Bestehenden Umfang einschließlich vorhandener IP-Familien erhalten, IPv6-Befunde/Bedarfslücke ausdrücklich bewerten und keine neue Zusage abgeben. IPv6 bleibt Bestandteil der Bewertung, es entsteht kein neuer Scope-Ausschluss. Eine spätere verbindliche IPv6-Vorgabe verschärft gegebenenfalls die Kriterien; Wegfall bestehender Funktion oder neue Zusage bleibt ohne Klärung unzulässig.
- **Discovery/Governance:** Bestehende dokumentierte Regeln gelten. Unbekannte Zusatzregeln werden als unbekannt bezeichnet, nicht als Freigabe und nicht als erfundene Einschränkung. Keine neue Betriebszusage vorgesehen. Falls Recherche einen echten Konflikt findet, ist dieser vor einer davon abhängigen Entscheidung zu klären.
- **Linux/.NET:** Linux-/CI-Verfügbarkeit ist technisch zu prüfen. `.NET 11` ist der autorisierte aktuelle `staging`-Stand; historisches `.NET 10` separat anhand Metadaten oder isolierter Ausführung bewerten, kein Produkt-Retargeting. Nicht ausgeführte Nachweise bleiben ausdrücklich offen.

Browserreferenz und LAN-Voraussetzung sind konkretisiert: Python 3.13.14, zeroconf 0.154.1 auf Ethernet; Preflight empfängt LAN-Multicast. Das Produktprofil und sein Lifecycle sind weiterhin zu prüfen. Künftige Clientfunktion wird ohne Folgeauftrag nicht implementiert.

## Offene Punkte

Keine die ergebnisoffene Evaluation des unveränderten Bestands blockierende Produktentscheidung. Die genannten Evidenzlücken sind Gegenstand der verpflichtenden Recherche und Verifikation und dürfen den Abschluss nicht ohne Nachweis tragen. Ergibt sich aus ihnen ein erforderlicher neuer Supportvertrag, ein Funktionswegfall oder eine notwendige Migration, erfolgt vor abhängiger Umsetzung eine erneute konkrete Plan-/Scope-Klärung.