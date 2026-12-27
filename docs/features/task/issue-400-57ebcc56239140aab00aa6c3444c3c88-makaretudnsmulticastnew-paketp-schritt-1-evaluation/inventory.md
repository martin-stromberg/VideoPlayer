# Bestandsaufnahme: Pflegeentscheidung zur mDNS-Integration

Untersucht wurde die bestehende serverseitige mDNS-/DNS-SD-Integration bezogen auf die vollständige [Anforderung](requirement.md). Die Aufnahme beschreibt den unveränderten Stand; sie enthält keine Paketentscheidung und keine Umsetzungsplanung.

## Zusammenfassung

- `VideoWebPlayer.csproj` referenziert `Makaretu.Dns.Multicast.New` 0.38.0. Nur `MdnsAdvertiserWorker` bindet dessen Transport-API direkt ein.
- Profilableitung und Schalterkonjunktion sind getrennt und netzwerkunabhängig testbar. Das Profil enthält den konfigurierten Instanznamen, Diensttyp, Port, Maschinenhostname und feste TXT-Werte.
- Start nach `ApplicationStarted`, Admin-Neubewertung alle 60 Sekunden, Announce und Unadvertise sind vorhanden. Query-Beantwortung, Interfaceauswahl und IP-Familien werden dem Paket überlassen; eigene Paket-Events oder Interfacefilter gibt es nicht.
- Das Repository hat bereits .NET 11 (`net11.0`, SDK 11.0.101), während A7 aus dem Issue noch .NET 10 nennt. Ein erfolgreiches .NET-11-Ergebnis beweist keine .NET-10-Abnahme.
- Windows x64 und Linux x64 sind durch Auslieferungsworkflow und Installationsdokumentation belegt. Eingebautes mDNS wird ausdrücklich für Windows und Linux beschrieben. Eine Zusage für macOS, Container oder Appliances ist aus diesen Quellen nicht ableitbar.
- Netzwerk-Erkennung vermeidet die manuelle Adresseingabe. Es gibt einen unabhängigen UDP-Broadcast-Kanal auf Port 5001 und eine dokumentierte Avahi-Alternative. Damit ist Discovery als Bedienkomfort belegt; ein verbindliches Verfügbarkeitsversprechen oder die Entbehrlichkeit von mDNS ergibt sich daraus nicht.
- Die wöchentliche NuGet-Prüfung existiert bereits. Sie fragt Maintenance und Nachfolgepakete allgemein ab, enthält aber noch keine expliziten mDNS-Migrationstrigger.
- Keine neue Datenmodellklasse, kein neues Interface und kein fachlich betroffenes Enum sind vorhanden oder durch die Anforderung vorgegeben. Die Evaluation ändert keine projektweite Konvention.

Test-Ausgangszustand: 65 erfolgreich, 0 fehlgeschlagen, 0 übersprungen im gezielten Debug-Lauf einschließlich mDNS-Schalter-Browsertest und Alt-Backup-Test. Volle Suite, Release, Linux und unabhängige LAN-Verifikation wurden in dieser Phase nicht ausgeführt; ihr Zustand ist unbekannt. [Tests und Nachweise](inventory/tests.md).

## Details

- [Datenmodell und Optionen](inventory/models.md)
- [Logik und Integrationsoberfläche](inventory/logic.md)
- [Betriebsumfeld, Dokumentation und Lieferkette](inventory/environment.md)
- [Tests](inventory/tests.md)
