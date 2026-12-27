# Evaluation der mDNS-Paketentscheidung

Stand: 2026-12-27. Technische Umsetzung der geprüften Planung; keine unabhängige Abnahme. Die dauerhafte operative Entscheidung steht in [decision.md](../../../projects/task/issue-400-57ebcc56239140aab00aa6c3444c3c88-makaretudnsmulticastnew-paketp/decision.md).

## Kriterien vor dem Vergleich

Harte Gates: G1 echter serverseitiger Advertiser (A2); G2 konfigurierbares vollständiges Profil (A3); G3 Query/Announce/Goodbye und dynamische Umschaltung (A4/A5); G4 bestehende IP-Familien erhalten (A6/A10). Unbekannt ist kein bestandenes Gate. G3 erfordert für die Produktabnahme den unabhängigen LAN-Lauf A11; Quellen und PoC allein schließen es nicht. Linux-Ausführung und zusätzliche Umgebungen werden separat als Evidenzgrenzen geführt, nicht als erfüllt angenommen.

Bewertungsskala 0–5: 0 = nicht belegt/fehlend, 1 = erhebliche Defizite, 2 = eingeschränkt, 3 = brauchbar mit offenen Risiken, 4 = gut belegt, 5 = starke auftragsbezogene Evidenz. Gewichte vor Kandidatenvergleich aus Plan: Pflege/Lieferkette 40 %, API-/Betriebsreife 25 %, Plattform/Netz 25 %, Aufwand 10 %. Summe = Punkte/5 × Gewicht. Gates haben Vorrang; Zahlen sind eine nachvollziehbare technische Einordnung, keine objektive Qualitätsmessung.

## Anforderungsmatrix

| Anforderung | Gewicht/Gate | Bestand 0.38.0 | Haukcode 1.1.24 | TinyDNS 0.9.0 | Tmds 0.10.1 |
|---|---|---|---|---|---|
| A1 Entscheidung | Ergebnis | Weiterverwendung unter Risiken und Abnahmevorbehalt | bester serverfähiger Herausforderer, ausgeschlossen | ausgeschlossen | ausgeschlossen |
| A2 Server | G1 | ServiceDiscovery | MdnsAdvertiser | Client, Gate verletzt | Browser, Gate verletzt |
| A3 Profil | G2/API | vollständig vorhandene Integration | API-PoC bildet Profil ab; Hostsanitisierung kann abweichen | keine Server-API | keine Server-API |
| A4 Lifecycle | G3/API | Quellen vorhanden, Produkt-LAN separat erforderlich | Start/Dispose/Queries im IPv4-PoC; nur PTR-Goodbye; keine volle Konfliktauflösung | fehlt | fehlt |
| A5 Schalter | G3/Aufwand | unveränderte Konjunktion und 60-s-Poll | neue Instanz pro Aktivierung nötig | eigene Serverlogik nötig | eigene Serverlogik nötig |
| A6 Interfaces/IP | G4/Netz | IPv4 und IPv6-Link-local; offene Interfacefehler | IPv4-only: Gate verletzt; keine NetworkChange-Subscription | Client IPv4/IPv6, offener Scope-Crash | Client IPv4/IPv6 |
| A7 Laufzeit/Plattform | Netz | isolierter net11/net10-Lauf, Windows; Linux offen | isolierter net11/net10-Lauf, Windows; Linux offen | net8-Metadaten, kein Lauf | net8/netstandard-Metadaten, kein Lauf |
| A8 Pflege/Lieferkette | 40 % | MIT, zwei direkte Abhängigkeiten, längere Releasepause | MIT, keine direkte Abhängigkeit, jung und zuletzt aktiv, kleine Nutzung | AGPL-3.0-or-later, geringe Aktivität/Verbreitung | MIT, aktive 2026-Releases, bewährter Browserumfang |
| A9 Beobachtung | Ergebnis | wöchentlich, nächster Termin und Trigger dauerhaft dokumentiert | künftig erneut prüfen | nur bei neuem Serverangebot prüfen | nur bei neuem Serverangebot prüfen |
| A10 Regression | G2–G4 | keine Integrationsänderung; Abnahme bleibt notwendig | IPv6-Verlust verhindert Migration | Server fehlt | Server fehlt |
| A11 LAN | Pflichtnachweis | separater Produktlauf durch anderen Agenten | PoC ersetzt keinen Produktlauf | nicht ausgeführt | nicht ausgeführt |

## Gewichteter Vergleich

| Kandidat | Pflege 40 | API/Reife 25 | Netz 25 | Aufwand 10 | Summe /100 | Gate-Ergebnis |
|---|---|---|---|---|---|---|
| Makaretu | 2/5 →16 | 4/5 →20 | 3/5 →15 | 5/5 →10 | 61 | Bestand unverändert erhalten; Produkt-LAN-Gate separat |
| Haukcode | 3/5 →24 | 2/5 →10 | 1/5 →5 | 3/5 →6 | 45 | G4 verletzt; G3 nur eingeschränkt belegt |
| TinyDNS | 1/5 →8 | 0/5 →0 | 0/5 →0 | 0/5 →0 | 8 | G1 verletzt; Servernetz/-aufwand nicht belegt |
| Tmds | 3/5 →24 | 0/5 →0 | 0/5 →0 | 0/5 →0 | 24 | G1 verletzt; gute Browserevidenz liefert keine Serverpunkte |
| Eigenimplementierung | 0/5 →0 | 0/5 →0 | 0/5 →0 | 0/5 →0 | 0 | nicht vorhanden, Gates unbelegt |

Begründung: Makaretu erhält hohe Integrations-/Aufwandspunkte durch den bereits genutzten überschaubaren Worker und vorhandene Tests, aber reduzierte Pflege- und Netzpunkte wegen offener Fehler und Releasepause. Haukcode verbessert Abhängigkeitszahl und Aktualität; sein junges Alter, geringe Verbreitung, jüngste Protokollkorrekturen innerhalb 1.x, IPv4-Beschränkung, fehlende Konfliktauflösung und begrenzte Fehlerdiagnostik überwiegen diesen Vorteil. TinyDNS erfordert zusätzlich zur Serverentwicklung eine konkrete AGPL-Integrationsprüfung gegen die Projektlizenz PolyForm Noncommercial; dies ist keine erfundene Lizenz-Whitelist oder Rechtsfreigabe. Tmds ist aktiv, aber fachlich ein Browser. Selbst entwickelte Serverlogik würde Parser, komprimierte Namen, Probing/Konflikte, bekannte Antworten, Timing/Rate-Limits, Interfaceänderungen, Scope-IDs, Cache-Flush und vollständigen Lifecycle langfristig in die eigene Verantwortung ziehen. Dafür ist kein erforderlicher Mehrwert belegt.

## Primärquellen und API-Abgleich

Vollständige datierte Versionen/Quellrevisionen, Lizenz-/Abhängigkeitsdaten, konkrete offene Issues/PRs, Download-/Repository-Zähler und Fehlerbehandlung: [Quellenbestand](inventory/candidate-sources.md), [Metadaten](inventory/candidate-source-metadata.json). Die am Umsetzungstag nochmals live abgefragten NuGet-Indizes bestätigen dieselben stabilen Versionen: [Nachprüfung](inventory/poc/version-recheck.json). Release-Quellcode von Haukcodes ServiceProfile/MdnsAdvertiser wurde während der Umsetzung nochmals live gelesen.

Bestandsfläche `ServiceDiscovery`/`ServiceProfile`/`DomainName`, `Advertise`, `Announce`, `Unadvertise`, `Dispose`, `HostName`, `AddProperty` ist vollständig vorhanden. Haukcode benötigt stattdessen `ServiceProfile(instance, typeWithoutLocal, port, dictionary, host)`, `MdnsAdvertiser.Start` und `Dispose[Async]`; keine direkte `Advertise`-/`Announce`-/`Unadvertise`-Entsprechung. Instanz-/Port-/TXT-Konfiguration ist übertragbar, Hostsanitisierung und IP-Familien ändern den Vertrag. Eine Migration wäre daher kein bloßer PackageReference-Tausch und ist nicht beauftragt/umgesetzt.

## Isolierter API-/LAN-PoC

[Projekt](inventory/poc/MdnsApiPoc.csproj), [Programm](inventory/poc/Program.cs), [Browser](inventory/poc/verify_poc.py), [Ergebnisse](inventory/poc/results.json). Das Projekt gehört nicht zur Solution, seine Pakete nicht zum Produkt. SDK 11.0.101 baut beide TFMs; net10.0 läuft mit tatsächlich vorhandener Runtime 10.0.16, net11.0 mit 11.0.1. Das ist ein historischer API-/Laufzeitnachweis der Bibliotheken, kein .NET-10-Produktbuild und kein Retargeting.

Reproduktion im Repositoryroot, Python-venv mit `zeroconf==0.154.1` erforderlich:

```powershell
$poc = 'docs/features/task/issue-400-57ebcc56239140aab00aa6c3444c3c88-makaretudnsmulticastnew-paketp-schritt-1-evaluation/inventory/poc'
dotnet build "$poc/MdnsApiPoc.csproj" -c Release
$lanAddress = Get-NetIPAddress -InterfaceAlias Ethernet -AddressFamily IPv4 | Where-Object AddressState -EQ Preferred | Select-Object -First 1 -ExpandProperty IPAddress
& <venv>/Scripts/python.exe "$poc/verify_poc.py" $lanAddress
```

Der Browser startet jeden PoC mit eindeutigem Namen und prüft unabhängig vollständiges Profil mit Port 18401, Maschinenhostname `.local.`, TXT und Adressen. Nach fünf Sekunden Startpuffer folgen frische Auflösung und explizite PTR/SRV/TXT-Queries im Abstand von 1,2 s (Haukcodes Rate-Limit). Ein separater Multicast-Socket beobachtet TTL=0, dann nach Prozessende drei frische Query-Sätze über sechs Sekunden ohne positive Profilrecords. Das begrenzte Fenster prüft unmittelbare Nachantworten nach Stop, nicht jede langfristige Netzsituation. Haukcode zieht nur PTR mit TTL=0 zurück; Makaretu zusätzlich SRV/TXT. Kein eigener IPv6-/Linux-/Container-/VPN-Lauf. Die mehrmals frisch erzeugten Instanzen pro TFM zeigen Start/Dispose-Neuanlage; sie testen nicht den Adminpfad des Produkts.

## Netz- und Evidenzgrenzen

Quellbefund Makaretu: Up/SupportsMulticast, kein ReceiveOnly/Loopback, mehrere IPv4-/Link-local-IPv6-Adressen, Behandlung `AddressNotAvailable` für VPN; Netzwerkänderungsereignis nur unter Windows im Paket. Ethernet und Tailscale sind verfügbar; daraus folgt keine geprüfte VPN-/Mehrkartenparität. Docker-/VM-Netze, Interfaces ohne Multicast, Linux zur Laufzeit, IPv6 auf dem Draht und weitere Plattformen bleiben ungetestet. Ein IPv4-only Wechsel würde vorhandenen Umfang verlieren, auch ohne bereits beantwortete zusätzliche IPv6-Anforderung.

Die unabhängige Bestandsverifikation läuft getrennt. Ihre Produktbuilds, Suite, Admin-Umschaltung, Goodbye und positiven/negativen Queries werden nicht aus diesem PoC abgeleitet. Bis zur dokumentierten erfolgreichen A11-Prüfung ist die technische Paketentscheidung kein Abschluss der Abnahme. Ein dort reproduzierter Bestandfehler löst sofort Wiederbewertung und gegebenenfalls separate konkrete Korrekturplanung aus.


## Ergänzung: unabhängiger Produktbefund

Fremdbefund des parallel beauftragten Runtime-Agenten, gelesen am 2026-12-27 aus dessen `inventory/runtime-verification.md` (noch laufende Vollsuite, keine eigene Wiederholung): echtes Production-Produktprofil, erfolgreiche Admin-Aus/An-Umschaltung bei gleicher PID, TTL-0-PTR/SRV/TXT bei Aus und Shutdown, neue cachefreie Browser jeweils negativ und drei gezielte Query-Sätze über sechs Sekunden ohne TTL>0-Profilrecords nach Aus/Shutdown. Admin-Aus beantwortet SRV/TXT weiterhin mit TTL 0; keine vollständige Antwortstille behauptet. Auflösung enthält Ethernet-/Tailscale-IPv4 und zwei Link-local-IPv6-Adressen, ohne deren Erreichbarkeit separat zu belegen.

Technische Bewertung: Die geplante Bedingung lautet keine **positiven** Profilantworten und kein Wiedererscheinen. TTL 0 fordert die sofortige Entfernung aus dem Cache, liefert kein nutzbares fortbestehendes Advertisement. Der beobachtete Restkatalog ist deshalb dokumentiertes Restrisiko, aber anhand dieses Befunds keine notwendige Migration/Produktkorrektur. Positive TTL oder Wiedererscheinen wären dagegen ein Trigger. Abschließende unabhängige Tests/Reviews müssen die Originalbelege prüfen; lokale Linux-Laufzeit fehlt weiterhin.
