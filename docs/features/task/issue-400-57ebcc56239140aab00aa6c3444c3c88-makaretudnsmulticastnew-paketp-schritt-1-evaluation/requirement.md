# Anforderung: Entscheidung zur mDNS-Paketpflege

Quelle: [Issue #400](https://github.com/martin-stromberg/VideoPlayer/issues/400) einschließlich des Analysekommentars, vollständig gelesen am 2026-12-27. Paket- und Maintenance-Aussagen im Issue sind Rechercheausgangspunkte und noch keine verifizierten aktuellen Befunde.

## Anforderungstyp

**Feature-Wunsch:** technische Evaluation mit dokumentierter Entscheidung über Weiterverwendung oder Migration. Das Issue beschreibt keinen konkret reproduzierten Produktfehler und verlangt keinen Paketwechsel allein aufgrund des Release-Alters.

## Fachliche Zusammenfassung

Für das serverseitige mDNS-/DNS-SD-Advertisement des VideoWebPlayers ist eine nachvollziehbare Nutzen-/Risikoentscheidung zu `Makaretu.Dns.Multicast.New` zu treffen. Zulässige Ergebnisse sind die Weiterverwendung mit expliziter Risikoakzeptanz, Beobachtungsintervall und Migrationstriggern oder die Migration auf einen geeigneten gepflegten Ersatz ohne fachliche Regression. Die Sichtbarkeit des Dienstes und dessen Lebenszyklus müssen neben den bestehenden netzwerkunabhängigen Tests mindestens einmal mit einem unabhängigen DNS-SD-Browser im lokalen Netz verifiziert werden.

## Fachlicher Scope

- **Verarbeitungseinheit:** ein serverseitiges Dienstprofil des VideoWebPlayers einschließlich Veröffentlichung, Beantwortung passender Anfragen und Rücknahme; die Evaluation betrachtet die dafür eingesetzte Bibliothek samt Integrations- und Betriebsrisiken.
- **Auslösende Ereignisse:** Anwendungsstart nach Betriebsbereitschaft; Aktivierung beziehungsweise Deaktivierung durch den bestehenden Admin-Schalter; passende eingehende DNS-SD-/mDNS-Queries; Anwendungsshutdown. Die Evaluation selbst wird durch die Paketprüfung aus Issue #396 und Issue #400 ausgelöst.
- **Erwartete Wirkung:** Clients im lokalen Netz können den aktivierten Dienst mit korrektem Profil finden und auflösen; nach Deaktivierung oder Shutdown wird das Advertisement mit Goodbye zurückgenommen. Für Betreiber liegt eine begründete Paketentscheidung mit Nachweisen und verbleibenden Risiken vor.
- **Umgang mit fehlenden Objekten:** Für Veröffentlichung ist ein aus vorhandener Konfiguration abgeleitetes Dienstprofil erforderlich; der bestehende Worker erstellt es bei Aktivierung. Ohne aktive Schalterkonjunktion darf kein Advertisement entstehen. Für fehlende oder nicht lesbare Einstellungen bleibt das bestehende Verhalten maßgeblich; die Evaluation beauftragt weder neue Datenobjekte noch eine Änderung der Fallback- und Fehlerregeln. Falls ein Kandidat benötigte Serverfunktionen nicht besitzt, ist dies als Ausschlussgrund zu dokumentieren; fehlende Funktion wird nicht stillschweigend durch Clientfunktion ersetzt.
- **Benutzerinteraktion:** Der vorhandene Admin-Schalter muss ohne Prozessneustart wirksam bleiben. Eine neue UI, Auswahlinteraktion oder Eingabe interner Kennungen wird nicht verlangt.
- **Scope-Ausschlüsse:** kein allgemeiner DNS-SD-Client; keine Änderung von `Mdns:Enabled && Setup.MdnsAdvertisementEnabled`; kein Paketwechsel allein aufgrund des Release-Alters; keine automatisch vorausgesetzte Unterstützung aller denkbaren Plattformen und Netzwerkformen. Der tatsächliche Zielumfang ist ausdrücklich zu klären. Eigenimplementierung ist lediglich die im Issue genannte Rückfalloption, falls kein Kandidat fachlich trägt.

## Verbindliche Anforderungen und Abnahme

| ID | Anforderung | Nachweis / Entscheidungskriterium |
|----|-------------|----------------------------------|
| A1 | Begründete Entscheidung zwischen Weiterverwendung und Migration | Dokumentierte Anforderungsmatrix, Gewichtung, Kandidatenvergleich, Nutzen, Risiken und Entscheidung |
| A2 | Serverseitiges Advertisement als fachliche Voraussetzung eines Ersatzes | Tatsächliche Serverfähigkeit verifizieren; reines Browsing oder Client-DNS-SD genügt nicht |
| A3 | Dienstprofil erhalten | Instanzname, Diensttyp `_videowebplayer._tcp.local.`, Port, Hostname mit `.local` und TXT `path=/`, `app=VideoWebPlayer` nachweisen; vorhandene Konfigurierbarkeit erhalten |
| A4 | Lebenszyklus erhalten | Passende Queries beantworten; Announce bei Start/Aktivierung; Goodbye bei Deaktivierung/Shutdown; dynamische Umschaltung ohne Prozessneustart |
| A5 | Schalterlogik erhalten | Nur beide aktiven Schalter erlauben Advertisement; vorhandene Profil- und Schaltertests bleiben netzwerkunabhängig und grün, bei geänderter Integrationsfläche sinnvoll ergänzen/anpassen |
| A6 | Netzwerkverhalten bewerten | Mehrere Interfaces, Docker/VM/VPN sowie multicast-fähige und nicht multicast-fähige Interfaces untersuchen; IPv4-/IPv6-Bedarf zuerst festlegen und Verhalten daran bewerten |
| A7 | Laufzeit und Betriebsplattformen bewerten | .NET 10 sowie die verbindlich festzulegenden unterstützten Plattformen prüfen; abweichende aktuelle Projektbasis bei der Bestandsaufnahme explizit ausweisen |
| A8 | Pflege und Lieferkette bewerten | Lizenz, Maintenance, Releaseaktivität, Abhängigkeiten, Verbreitung, Reife, API-Stabilität, Fehlerbehandlung und langfristige Risiken anhand nachvollziehbarer Quellen bewerten |
| A9 | Weiterverwendung nur als explizite Entscheidung | Risikoakzeptanz, konkretes Beobachtungsintervall beziehungsweise nächste Prüfung und konkrete Migrationstrigger dokumentieren; Beobachtung in der wiederkehrenden Paketprüfung vorsehen |
| A10 | Migration nur ohne fachliche Regression | Betroffene API-Fläche, Aufwand, Testnachweise und verbleibende Einschränkungen dokumentieren; A3 bis A8 nachweisen |
| A11 | Unabhängige LAN-Verifikation als Muss-Kriterium für das Ergebnis | Mindestens ein manueller oder automatisierter netzwerkbasierter Nachweis mit unabhängigem DNS-SD-Browser im lokalen Netz; Browser, Umgebung, Durchführung und beobachtetes Ergebnis dokumentieren |

A11 gilt auch bei Weiterverwendung. Unit-Tests, Paketdokumentation, Logs oder reine Simulation ersetzen diesen Nachweis nicht. Fehlt die geeignete Umgebung oder der Nachweis, bleibt dieses Abnahmekriterium offen; es wird nicht durch Annahmen als erfüllt gewertet.

## Zu evaluierende Optionen

1. `Makaretu.Dns.Multicast.New` weiterverwenden: ausdrücklich zulässige Option mit den Anforderungen aus A9.
2. `Haukcode.Mdns`: Serverfähigkeit sowie Reife, API-Stabilität, Fehlerbehandlung und Langzeitpflege kritisch verifizieren; die positiven Ersteinschätzungen des Issues sind zu prüfen.
3. `TinyDNS`: tatsächliches serverseitiges Advertisement prüfen; bei reinem Clientumfang als Ersatz ausschließen.
4. `Tmds.MDns`: die vermutete Beschränkung auf `ServiceBrowser`/Discovery verifizieren; ohne Serverfähigkeit als Ersatz ausschließen.
5. Minimale Eigenimplementierung: nur erwägen, falls kein Kandidat fachlich trägt; Protokoll-, Interface-, IPv4-/IPv6-, Timing-, Konflikt- und Wartungsrisiken ausdrücklich berücksichtigen.

## Betroffene Klassen und Komponenten

Die folgenden bestehenden Komponenten begrenzen den Prüfbereich; eine Änderung ergibt sich erst aus der Entscheidung:

- Paketverweis `Makaretu.Dns.Multicast.New` in `VideoWebPlayer.csproj`.
- `MdnsAdvertiserWorker` mit `ServiceDiscovery`, `ServiceProfile`, `DomainName`, `Advertise`, `Announce`, `Unadvertise` und `Dispose` als direkt genutzter Integrationsfläche.
- `MdnsAdvertisement` und `MdnsServiceProfileBuilder` für Profilableitung und TXT-Records.
- `MdnsOptions`, `MdnsOptionsValidator`, `Setup.MdnsAdvertisementEnabled` und `ProgramSettingsService` für bestehende Konfiguration und Admin-Schalter; keine neue Datenmodellklasse oder Migration aus der Anforderung ableitbar.
- Registrierung in `ServiceCollectionExtensions` sowie bestehende Admin-Einstellung in `ProgramSettings.razor`; keine UI-Erweiterung gefordert.
- `MdnsServiceProfileBuilderTests`, `MdnsAdvertiserWorkerTests`, `MdnsOptionsValidatorTests`, `MdnsConfigurationTests`, `MdnsRegistrationTests`, relevante `ProgramSettingsServiceTests` und `ProgramSettingsE2ETests` sowie der zusätzliche unabhängige LAN-Nachweis.
- Keine neuen Interfaces oder Enums verbindlich vorgegeben.

## Implementierungsansatz

Die Anforderung gibt eine Evaluation vor, keine vorweggenommene Lösung: Anforderungen gewichten, Kandidaten anhand belastbarer Quellen vergleichen und insbesondere die Advertise-Fähigkeit zuerst prüfen. Das Issue empfiehlt einen kleinen Proof of Concept für den besten Ersatzkandidaten außerhalb oder hinter einer Adapterabstraktion des `MdnsAdvertiserWorker`; eine neue Abstraktion ist damit keine bereits festgelegte Produktänderung. Bei einer Migration sind Start, dynamische Umschaltung, Query-Beantwortung und Stop-/Goodbye-Verhalten sowie Logging, Fehlerbehandlung und Feature-Parität die relevanten Integrationspunkte. Bei Weiterverwendung stehen Entscheidungs- und Beobachtungsdokumentation im Mittelpunkt.

## Konfiguration

Die bestehenden Ebenen bleiben erhalten: Betreiberkonfiguration über `Mdns:Enabled`, `Mdns:InstanceName`, `Mdns:ServiceType`, `Mdns:Port` und persistierter Admin-Schalter `Setup.MdnsAdvertisementEnabled`. Neue Anwendungseinstellungen sind nicht angefordert. Das Beobachtungsintervall und die Migrationstrigger sind Teil der dokumentierten Entscheidung und der wiederkehrenden Paketprüfung.

## Offene Fragen

Diese Punkte stammen aus dem Issue und sind vor verbindlichen Aussagen zur Zielumfeldabdeckung zu klären; sie verhindern die Quellenrecherche und Bestandsaufnahme nicht:

- Welche Plattformen gehören zum zugesicherten Zielumfang: Windows, Linux, macOS, Container oder Appliances?
- Ist IPv6 verbindlich erforderlich oder genügt IPv4 im tatsächlichen Zielumfeld?
- Ist mDNS Komfort-Discovery oder Bestandteil eines zugesicherten Installations-/Betriebskonzepts?
- Welche Lizenz-, Lieferketten- oder Governance-Vorgaben gelten für Kandidaten?
- Bleibt der Bedarf serverseitig oder ist spätere DNS-SD-Clientfunktionalität geplant? Die Clienterweiterung gehört ohne Folgeauftrag nicht zum Scope.
- Welcher unabhängige Browser gilt als Abnahmereferenz, und welche LAN-Testumgebung steht bereit?
- Welche Zielumgebungen mit mehreren Netzwerkkarten, VLANs, Docker-/VM-Netzen oder VPN-Adaptern sind verbindlich abzudecken?

## Projektkontext

`docs/features.md` ist im Ausgangsstand nicht vorhanden. Gelesen wurden die relevanten Detailaufgaben zu Issue #223 (mDNS-Advertisement) und #224 (getrennte UDP-Discovery) sowie die bestehenden Profil-, Konfigurations- und Workerklassen. Die dort beschriebenen Bestandstests ersetzen nicht den eigenständigen Nachweis dieses Issues; eine historische offene LAN-Prüfung wird nicht als erledigt übernommen.
