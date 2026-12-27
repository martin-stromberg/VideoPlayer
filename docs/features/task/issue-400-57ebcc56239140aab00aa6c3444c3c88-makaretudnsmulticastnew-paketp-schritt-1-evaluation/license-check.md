# Lizenzprüfung Issue #400

## Ergebnis

Kein neuer Produktlizenzkonflikt durch die geprüfte Änderung. Produktabhängigkeiten unverändert; kein AGPL-Kandidat integriert. Prüfung ist eine technische Abhängigkeitsprüfung, keine neue rechtliche Freigabe.

## Geprüfte Abhängigkeiten und Verwendung

| Paket | Lizenz / Beleg | Verwendung / Bewertung |
|---|---|---|
| Haukcode.Mdns 1.1.24 | MIT; selbst gelesene installierte nuspec, repository commit 71d4ba2... | Nur isolierter PoC; keine Produktreferenz. MIT-Hinweise bei Weitergabe mitführen. |
| Makaretu.Dns.Multicast.New 0.38.0 | MIT; selbst gelesene installierte nuspec | Bestehende Produktabhängigkeit, außerdem PoC. Version unverändert. |
| Makaretu.Dns.New 3.1.2 | MIT; selbst gelesene installierte nuspec | Bestehende transitive Abhängigkeit; keine Änderung. |
| Common.Logging 3.4.1 | Bereits bestehend; installierte alte nuspec ohne SPDX-Ausdruck | Keine neu eingeführte Lizenz/Version. Kein vollständiger historischer Lieferkettenaudit behauptet. |
| zeroconf 0.154.1 | LGPL-2.1-or-later; PyPI-Versionsmetadaten live gelesen | Separat installierter unabhängiger Python-Testclient, kein Produkt-Linking, keine eingebundene Paketkopie. Skript importiert ihn lediglich. |
| TinyDNS 0.9.0 | AGPL-3.0-or-later laut dokumentierten Paketquellen | Bewerteter und verworfener Kandidat; weder Produkt noch PoC referenziert ihn. Keine Integration freigegeben. |
| Tmds.MDns 0.10.1 | MIT laut dokumentierten Paketquellen | Bewerteter und verworfener Kandidat; nicht integriert. |

Projektlizenz `LICENSE` selbst gelesen: PolyForm Noncommercial 1.0.0. Die neuen PoC-Referenzen sind MIT; sie erzwingen keine zusätzliche Copyleft-Lizenz für den Produktcode. zeroconf bleibt eigenständiges Testwerkzeug; bei späterer Bündelung, Änderung oder Weitergabe seiner Distribution sind LGPL-Pflichten gesondert zu prüfen. Das jetzige Diff bündelt es nicht.

Quelle zeroconf: [PyPI 0.154.1](https://pypi.org/pypi/zeroconf/0.154.1/json), dort `license_expression` und Beschreibung LGPL-2.1-or-later. Kein eigener Audit sämtlicher historischer Produkttransitive; keine neue Sicherheits-/Governancefreigabe behauptet.
