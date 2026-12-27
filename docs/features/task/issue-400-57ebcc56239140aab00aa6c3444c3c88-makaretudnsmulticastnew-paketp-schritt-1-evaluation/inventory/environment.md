# Betriebsumfeld und Lieferkette im Bestand

## Nachweisbare Plattform- und Laufzeitbasis

- `global.json`: SDK 11.0.101, `rollForward=latestFeature`, keine Preview. Anwendung, Clientbibliothek, Tests und Hook-Werkzeuge zielen auf `net11.0`.
- `docs/GUIDE_Installation.md` beschreibt Linux und Windows, ausdrücklich .NET 11 und keinen zusätzlichen .NET-10-Bedarf. `.github/actions/build-and-package/action.yml` publiziert selbstenthalten `win-x64` und `linux-x64`. `docs/INSTALL_Server.md` beschreibt systemd; die Anleitung umfasst Windows/IIS ebenfalls.
- `docs/INSTALL_AVAHI.md` nennt das eingebaute mDNS ausdrücklich plattformübergreifend für Windows und Linux. Avahi ist ein optionaler Linux-Alternativweg, kein aktueller Standard und keine Abnahmereferenz eines hier ausgeführten Tests. Die Anleitung warnt vor Doppel-Advertisement und verlangt für den Avahi-Weg das Abschalten des eingebauten Betreiber-Schalters.
- Im gelesenen Installations-/Auslieferungsbestand ist keine verbindliche mDNS-Unterstützungszusage für macOS, Container oder Appliances enthalten. Das begründet keinen Scope-Ausschluss; die verbindliche Zielumfeldentscheidung bleibt offen.
- IPv4 ist im UDP-Discovery-Code und in Avahi-Firewallhinweisen (`224.0.0.251`) konkret. Der mDNS-Worker delegiert Adressfamilien und Mehrkartenverhalten vollständig an das Paket. `docs/help/netzwerk-erkennung/beschreibung.md` nennt IPv4-Präferenz und explizite URL für reine IPv6-Netze beim UDP-URL-Fallback. Daraus folgt keine Entscheidung über den IPv6-Bedarf des mDNS-Advertisements.
- Mehrere Interfaces, VPN, Docker/VM-Netze und nicht multicastfähige Interfaces sind weder im Worker konfiguriert noch durch die Bestandstests abgedeckt. Die Dokumentation grenzt die Erreichbarkeit auf das lokale Segment ein und nennt Subnetz-/VPN-Grenzen als gewöhnliche Grenze für Rundrufe und mDNS. VLAN-Übergreifung wird nicht zugesichert.

## Fachlicher Bedarf und Dokumentation

`README.md`, `docs/help/einrichtung.md`, `docs/help/netzwerk-erkennung/beschreibung.md` und `docs/GUIDE_Installation.md` beschreiben automatische Suche ohne Adresseingabe, standardmäßig aktiv. UDP-Broadcast ist ein unabhängiger Fallback. Das belegt einen Bedienkomfort, aber weder dessen garantierte Verfügbarkeit in jeder Netzwerkform noch eine Berechtigung, mDNS aus der Anforderung zu streichen. Ein allgemeiner DNS-SD-Client ist im hier untersuchten Serverbereich nicht implementiert; zukünftiger Clientbedarf ist aus dem Bestand nicht festgelegt.

Dokumentiert sind Firewall UDP 5353, die fünf `Mdns:*`-Werte, 60-s-Admin-Umschaltung, Portpriorität, TXT-Profil und ein expliziter `Mdns:Port` bei IIS OutOfProcess. Für den separaten UDP-Kanal sind 5001, öffentliche Basis-URL, Reverse-Proxy-/TLS-Grenzen und Subnetzbeschränkungen dokumentiert.

## Paketmetadaten und Governance

Die restaurierte [nuspec von 0.38.0](test-results/makaretu-0.38.0.nuspec) nennt MIT, Autoren Richard Schneider/jdomnitz, Repository-Commit `4795cc1905f762be0e6fe87c0ab7211847210d3b`, Zielgruppen .NET Framework 4.6.2/4.8.1, net8.0, net9.0 und .NET Standard 2.0. Alle Gruppen hängen von `Common.Logging >=3.4.1` und `Makaretu.Dns.New >=3.1.2` ab. Dies sind lokale Paketmetadaten, keine aktuelle Maintenance- oder Sicherheitsbewertung. Aktuelle Releases, Nutzung, Reife und Kandidaten-Lizenzen sind hier noch nicht recherchiert.

`README.md` und `LICENSE` setzen die Projektlizenz PolyForm Noncommercial 1.0.0. AGENTS.md fordert Lizenzprüfung bei neuen NuGet-Hauptversionen und eigenständige Lizenzabnahme ist im Lifecycle vorgesehen. Eine weitergehende pauschale Kandidatenlizenz-Whitelist oder organisationsweite Lieferkettenvorgabe wurde im untersuchten Bestand nicht gefunden; dies bleibt eine offene Vorgabe und kein angenommenes Verbot.

## Wiederkehrende Prüfung

`.github/workflows/review-nuget-weekly.yml` läuft montags 05:00 UTC bzw. manuell und erzeugt über `.github/actions/create-review-issue` höchstens einen offenen Review-Vorgang mit Label `automated-review-nuget`. Der bestehende Auftrag verlangt Updates, Sicherheitsupdates, bekannte Schwachstellen, ungepflegte Pakete, Nachfolgepakete und Breaking Changes samt Risikobewertung. Niedriges/mittleres Risiko soll als PR umgesetzt werden, aufgeschobene/riskante Empfehlungen werden dokumentiert. Ein expliziter mDNS-Paketeintrag, konkrete nächste Prüfung oder mDNS-Migrationstrigger sind dort noch nicht enthalten. Die separate `security-scan.yml` läuft montags 04:00 UTC. Zeitpläne werden erst auf dem Default-Branch wirksam; tatsächliche vergangene Ausführungen wurden hier nicht geprüft.

## Vorbereitete LAN-Umgebung, noch kein Nachweis

Der Koordinator stellte in `artifacts/issue-400-network-info.md` des ursprünglichen Workspace folgende Vorbereitung bereit: unabhängiger Python-3.13.14-Browser mit zeroconf 0.154.1/ifaddr 0.2.0, Ethernet mit `SupportsMulticast=True`, zusätzlich Tailscale. Bonjour/Avahi-CLI fehlen. Diese Fremdbeobachtung wurde in der Bestandsaufnahme nicht als eigener Netzwerkversuch ausgegeben. Ein auf Ethernet begrenzter tatsächlicher Browserlauf, Query-Auflösung, Start/Umschaltung/Goodbye und IPv4-/IPv6- sowie Mehrkartenverhalten bleiben offen. Die Vorbereitung steht der späteren Testphase zur Verfügung; geeignete Umgebung ist damit vorbereitet, A11 jedoch noch nicht erfüllt.
