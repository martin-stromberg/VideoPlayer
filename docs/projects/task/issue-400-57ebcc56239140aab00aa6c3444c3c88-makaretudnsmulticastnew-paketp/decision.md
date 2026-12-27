# mDNS-Paketentscheidung zu Issue #400

Entscheidungsstand: **2026-12-27**, technische Risikoentscheidung dieses Evaluationsauftrags durch Codex. Keine behauptete Nutzer-, Lizenz- oder Governance-Freigabe. Die unabhängige Produktabnahme bleibt ein gesondertes Gate; diese Entscheidung allein erklärt A11 nicht für erfüllt.

## Operative Entscheidung

`Makaretu.Dns.Multicast.New` **0.38.0 weiterverwenden**. Kein Wechsel allein aufgrund des Release-Alters. Produktcode, Paketverweise, Konfiguration, Schalterkonjunktion und Datenmodell bleiben unverändert. Der beste serverfähige Ersatz `Haukcode.Mdns` 1.1.24 verbessert Aktualität und direkte Abhängigkeitszahl, verliert aber vorhandenen IPv6-Transport und ist deshalb derzeit kein zulässiger Ersatz. TinyDNS und Tmds.MDns bieten im geprüften Release keine Server-Advertisement-API. Eine Eigenimplementierung ist gegenüber dem unveränderten Bestand ohne belegten Zusatznutzen unverhältnismäßig riskant.

Bewertung mit vorab festgelegten Gewichten: Pflege/Lieferkette 40 %, API-/Betriebsreife 25 %, Plattform/Netz 25 %, Integrations-/Wartungsaufwand 10 %; Skala 0–5, unbekannt = 0. Makaretu (2/4/3/5) erreicht 61/100, Haukcode (3/2/1/3) 45/100, TinyDNS (1/0/0/0) 8/100, Tmds (3/0/0/0) 24/100, nicht vorhandene Eigenimplementierung 0/100. Dies ist eine begründete technische Einordnung, kein Qualitätsmesswert. Serverfähigkeit, vollständiges konfigurierbares Profil, Query/Announce/Goodbye, dynamische Umschaltung und Erhalt bestehender IP-Familien sind harte Gates, die kein Punktwert ausgleicht. Die API-/Netzpunkte der Clientpakete sind im benötigten Serverpfad null.

## Kompakte bewertete Quellen

Alle Quellen am 2026-12-27 geprüft; NuGet-Index zusätzlich in der Umsetzung live bestätigt. Versionen sind veröffentlichte Pakete, nicht unveröffentlichte Repository-Heads. Download-/Repository-Zähler sind Momentaufnahmen und liefern keine Qualitätsgarantie.

| Kandidat | Konkrete Primärquellen | Bewerteter Befund |
|---|---|---|
| Makaretu 0.38.0, 2024-11-23 | [NuGet](https://www.nuget.org/packages/Makaretu.Dns.Multicast.New/0.38.0), [Server/Goodbye](https://github.com/jdomnitz/net-mdns/blob/4795cc1905f762be0e6fe87c0ab7211847210d3b/src/ServiceDiscovery.cs), [Transport](https://github.com/jdomnitz/net-mdns/blob/4795cc1905f762be0e6fe87c0ab7211847210d3b/src/MulticastService.cs) | MIT; direkte Abhängigkeiten Common.Logging ≥3.4.1 und Makaretu.Dns.New ≥3.1.2; net8/net9/netstandard2.0 u. a.; erprobte vorhandene Integrationsfläche, IPv4/IPv6-Link-local. NuGet gesamt 379.509 Downloads, Repository 44 Sterne/16 Forks. Neuester Head 2025-05-16 ist nicht das installierte Paket. |
| Haukcode 1.1.24, 2026-11-10 | [NuGet](https://www.nuget.org/packages/Haukcode.Mdns/1.1.24), [Advertiser](https://github.com/HakanL/Haukcode.Mdns/blob/71d4ba2ea4e032398b3453928d456220bacea5a3/src/MdnsAdvertiser.cs), [Transport](https://github.com/HakanL/Haukcode.Mdns/blob/71d4ba2ea4e032398b3453928d456220bacea5a3/src/MulticastTransport.cs) | MIT, net8, keine direkten Paketabhängigkeiten; echter Advertiser. IPv4-only, keine vollständige Namenskonfliktauflösung, Goodbye nur PTR, keine NetworkChange-Subscription; Bindefehler teilweise still übersprungen und Subscriberfehler verschluckt. Jung (Repository seit April 2026), 40.983 Downloads, 6 Sterne/2 Forks; jüngste 1.x-Protokollkorrekturen belegen Aktivität, keine API-Stabilitätsgarantie. |
| TinyDNS 0.9.0, 2024-09-01 | [NuGet](https://www.nuget.org/packages/TinyDNS/0.9.0), [veröffentlichte Client-API](https://github.com/SmartHomeOS/TinyDNS/blob/fe39ef0245f35c9ea1fb93739b21e6ebde4c7771/TinyDNS/MDNS.cs), [IPv6-Fehler #3](https://github.com/SmartHomeOS/TinyDNS/issues/3) | Identität SmartHomeOS/TinyDNS, nicht djbdns. AGPL-3.0-or-later, net8, keine direkten Abhängigkeiten; Query-Ereignis ist kein Advertiser. 3.612 Downloads, 5 Sterne/1 Fork; kleine Nutzung und offene IPv6-Scope-Probleme. Eine Servererweiterung einschließlich Lizenzintegration wäre ein neuer Auftrag. |
| Tmds.MDns 0.10.1, 2026-09-28 | [NuGet](https://www.nuget.org/packages/Tmds.MDns/0.10.1), [ServiceBrowser](https://github.com/tmds/Tmds.MDns/blob/2c3c6c55fb74c5c0d5d92e8e7d4b7f348d3e03a8/src/Tmds.MDns/ServiceBrowser.cs), [Advertisement-Wunsch #34](https://github.com/tmds/Tmds.MDns/issues/34) | MIT, net8/netstandard2.0, keine direkten Abhängigkeiten; Browser ohne Serverregistrierung/Announce/Goodbye. 322.895 Downloads, 103 Sterne/35 Forks, mehrere Releases 2026; die Annahme völliger Inaktivität wäre veraltet. |

Die gezielten NuGet-Katalog-/GitHub-Advisory-Abfragen für genau diese vier Paketversionen/-namen lieferten keine Einträge. Das ist keine globale Sicherheitsfreigabe: transitive Pakete, andere Namen/Forks, unveröffentlichte Befunde und Protokoll-/Parserfehler sind dadurch nicht ausgeschlossen. Kein eigener Parseraudit oder Penetrationstest.

## Praktischer Vergleich und Evidenzgrenzen

Eigenständig ausgeführter isolierter PoC am 2026-12-27, Windows/Ethernet IPv4, Python 3.13.14/zeroconf 0.154.1: Haukcode 1.1.24 und Makaretu 0.38.0 mit SDK 11.0.101 für net11.0 und net10.0 gebaut (0 Warnungen/0 Fehler), alle vier Prozesse Exit 0. Tatsächliche Runtimes 11.0.1 bzw. 10.0.16. Vollständiges Profil `_videowebplayer._tcp.local.`, Port 18401, Maschinenhostname `.local.`, TXT `path=/` und `app=VideoWebPlayer`, Adressrecords sowie frische PTR/SRV/TXT-Queries wurden unabhängig geprüft. Bei Stop TTL-0-PTR für beide, zusätzlich TTL-0-SRV/TXT bei Makaretu; drei Query-Sätze über sechs Sekunden nach Prozessende ohne positive Profilrecords. Dieser PoC prüft eine mögliche API-Abbildung; er ersetzt weder den Adminpfad noch den unabhängigen LAN-Nachweis des echten Produkts.

Bestehende Auslieferungsbasis: Windows x64 und Linux x64, aktuelles Produkt net11.0. Historischer net10-PoC ist kein Produkt-Retargeting oder .NET-10-Produktbuild. Kein lokaler Linux-Lauf, kein IPv6-Drahtnachweis und keine neue Freigabe für Docker, VMs, VPN, macOS oder Appliances. Bestehende IP-Familien bleiben erhalten; eine ungeklärte zusätzliche IPv6-Zusage erlaubt keinen Verlust des vorhandenen Umfangs.

## Explizit akzeptierte Restrisiken

Für die unveränderte Integration werden technisch folgende Risiken unter Beobachtung weitergetragen: längerer Releaseabstand und fehlende vertragliche Pflegezusage; indirekte Abhängigkeiten; bekannte unaufgelöste Interface-/Rücknahmerandfälle und unvollständige Zusatzumgebungsevidenz. Das ist eine begründete technische Risikoentscheidung im Auftrag, keine Zusicherung störungsfreien Betriebs.

Besonders zu beobachten: [Unadvertise/Subtypes #78](https://github.com/jdomnitz/net-mdns/issues/78), [fremde Interface-Adressen #40](https://github.com/jdomnitz/net-mdns/issues/40), [NetworkChange außerhalb Windows PR #73](https://github.com/jdomnitz/net-mdns/pull/73). Der nach 0.38.0 gemergte [IPv6-Scope-PR #75](https://github.com/jdomnitz/net-mdns/pull/75) steckt nicht im installierten Paket. Quellen zeigen verbleibende Katalogzustände nach Unadvertise; nur ein Produktlauf mit frischen negativen PTR/SRV/TXT-Queries bei Admin-Aus kann den konkreten Integrationspfad beurteilen. Ein dabei reproduzierter Fehler darf nicht durch diese Risikoentscheidung übergangen werden und verlangt eine konkrete Korrekturplanung.

## Beobachtung, nächster Termin und Migrationstrigger

**Intervall: wöchentlich. Nächste Prüfung: Montag, 2026-12-28, 05:00 UTC.** Danach jeden Montag. Umsetzung im [vorhandenen Wochenworkflow](../../../../.github/workflows/review-nuget-weekly.yml); dessen Cron, Rechte und Deduplizierung bleiben erhalten. Scheduleränderungen werden erst auf dem Default-Branch wirksam. Bis zur Wirksamkeit auf dem Default-Branch dient [PR #422](https://github.com/martin-stromberg/VideoPlayer/pull/422) als konkretes Übergangsprotokoll für die nächste Prüfung am 2026-12-28 um 05:00 UTC; die zugehörige [Aufgabe #400](https://github.com/martin-stromberg/VideoPlayer/issues/400) bleibt der fachliche Bezug. Sobald ein Wochenvorgang mit Label `automated-review-nuget` existiert, dort Datum/Quellen/Triggerstatus und Folgetermin festhalten und aus dem Übergangsprotokoll verweisen. Die bloße Existenz dieses PR führt keine Prüfung aus. Hiermit ist kein zukünftiger oder vergangener Schedulerlauf behauptet.

Jede Folgeprüfung dokumentiert Datum, Paket-/Quellversion, neue relevante Releases/Issues/Advisories, Triggerstatus und nächsten Termin im offenen Review-Vorgang. Bleibt ein Vorgang offen, dort fortschreiben: Die Deduplizierung erzeugt keinen zweiten Vorgang.

Konkrete Trigger für sofortige Wiederbewertung mit Dringlichkeit und gegebenenfalls Migrationsvorschlag:

1. Reproduzierter Profil-, Query-, Admin-Umschalt- oder Goodbye-Fehler im unterstützten Betrieb; negative Queries nach Aus/Shutdown antworten weiterhin positiv.
2. Relevantes Sicherheitsadvisory im Paket oder transitiven Abhängigkeiten ohne zeitgerechte beherrschbare Abhilfe; neue verbindliche Lizenz-/Lieferkettenvorgabe mit echtem Konflikt.
3. Nachgewiesene Inkompatibilität mit unterstützter .NET-/Windows-/Linux-Version oder benötigten Interfaces/IP-Familien.
4. Neuer verbindlicher Bedarf für IPv6, Container/VM/VPN, zusätzliche Plattformen oder Betriebszusagen, den der Bestand nachweislich nicht erfüllt.
5. Gepflegter serverfähiger Ersatz mit belegter Profil-/Lifecycle-/IPv4-und-IPv6-Parität und geringerem Gesamtrisiko; etwa Haukcode nach überprüfbarer IPv6-/Goodbye-/Interfaceverbesserung. Releaseaktivität allein genügt nicht.
6. Upstream archiviert/unerreichbar oder relevante Fehler bleiben ohne tragfähigen Fixpfad; veränderte transitive Abhängigkeiten oder Lieferkettenübernahme.

Ein Trigger erzwingt keine ungeprüfte Migration. Zuerst Befund und Funktionsparität konkret prüfen, anschließend Migration oder gezielte Bestandskorrektur planen, unabhängig reviewen und mit vollständigen Builds/Tests sowie externen LAN-Queries abnehmen.

## Einordnung des unabhängig beobachteten Produktlaufs

Der getrennt beauftragte Runtime-Agent meldete am 2026-12-27 einen echten Production-Lauf auf Ethernet: vollständiges Profil, Admin-Aus/An ohne Neustart, TTL-0-PTR/SRV/TXT bei Aus und Shutdown sowie cachefreie negative Browserqueries und drei explizite PTR/SRV/TXT-Query-Sätze über sechs Sekunden ohne TTL>0-Profilrecords. Dies ist ein zugeordneter Fremdnachweis, keine eigene Produktabnahme des Implementierers. Die abschließende Prüfphase bewertet den vollständigen Bericht und die finalen Suiteergebnisse.

Nach Admin-Aus werden SRV/TXT weiterhin mit TTL 0 beantwortet. **Vollständige Antwortstille ist nicht belegt.** Die technische Bewertung akzeptiert dies unter Beobachtung: Die geplante Negativbedingung verlangt keine positiven Profilantworten und kein Wiedererscheinen; TTL 0 zieht Records zurück und erzeugt kein nutzbares Advertisement. Der Restkatalog bleibt ausdrücklich ein Risiko. Positive TTL, Wiedererscheinen oder ein nachgewiesener Clientfehler erzwingen Wiederbewertung. Linux und Erreichbarkeit über andere Interfaces/IP-Familien bleiben ohne Ausführung offen.

