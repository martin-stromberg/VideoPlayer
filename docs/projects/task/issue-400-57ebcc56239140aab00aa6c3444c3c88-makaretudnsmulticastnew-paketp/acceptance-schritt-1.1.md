# Abnahmeprüfung – Schritt 1: mDNS-Paketevaluation

## Ergebnis

**Status:** Abweichungen gefunden

Fachliches Ergebnis der Evaluation und unveränderter Produktvertrag sind am Stand f3463390 nachvollziehbar. Die nachstehende offene Abschlussarbeit verhindert das uneingeschränkte Endurteil für den noch unbereinigten Publikationsstand. Keine Produktkorrekturen durch den Prüfer.

## Abweichungen

- [ ] Konkreten Übergangstracker für die nächste Wochenprüfung benennen und prüfen; decision.md nennt am geprüften Stand nur Label/Ersatzvorgang. Der Scheduler aktualisiert bestehende Review-Issues nicht selbst.
- [ ] Reproduzierbare kurze PoC-Buildanleitung ergänzen: direkter Build im tiefen Windows-Reviewpfad scheitert MSB3030; identische kurze Kopie baut beide TFMs erfolgreich.
- [ ] Bereinigten endgültigen Veröffentlichungsstand prüfen. Laut Root wurde der ursprüngliche Push wegen lokaler Netzwerkkennungen automatisch abgelehnt; Ersatzstand/PR/CI noch nicht vorliegend.

## Verifikationsnachweise

| Kriterium | Selbst ausgeführter Nachweis | Ergebnis |
|---|---|---|
| Unveränderter Produktvertrag | Diff gegen 0bb05959 und Worker/csproj tatsächlich gelesen | Keine Produkt-/Schema-/Paketänderung |
| Profil, Konfiguration, Schalter | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --filter FullyQualifiedName~Mdns` | 44 bestanden, 0 Fehler/Skips, Exit 0 |
| Aussagekraft Konjunktionstest | Temporäre &&→||-Mutation, Filter `IsAdvertisementEnabled_RequiresBothSwitches` | 2 der 4 Fälle fehlgeschlagen, Exit 1; restauriert 4/4 grün |
| Isolierter API-PoC | Unveränderte csproj/Program-Kopie, `dotnet build .review-poc/MdnsApiPoc.csproj -c Release` | net10/net11, 0 Fehler/Warnungen, Exit 0 |
| Kandidatenentscheidung | Konkrete Haukcode-Transport-/Advertiserrevision und TinyDNS-README live gelesen | IPv4-only bzw. Client bestätigt |
| Workflow | YAML-Diff und verwendete Composite Action gelesen | Trigger/Intervall vorhanden, Deduplizierung unverändert |
| Lizenz | Neue PoC-nuspecs, Produktlizenz und zeroconf-PyPI selbst gelesen | Keine neue Produktlizenzkollision; getrenntes Testtool LGPL |

## Hinweise

Die bisher offene finale Testkonsolidierung ist in Nachtrag df982c95 vorhanden und gegen die selbst gelesenen getrennten Runtime-Rohdaten bestätigt: 3098 bestanden, 0 Fehler, 2 bestehende Skips aus 3100. Nicht vom Abschlussprüfer ausgeführte Vollsuite. Debug/Release-Rohlogs mit 0 Fehlern gelesen; bestehende Warnungen bleiben sichtbar. LAN-Ereignisse selbst geparst: initial/an je 18 positive Records, aus/shutdown/Betreiber-aus je 0 im sechssekündigen Queryfenster; Admin aus/an gleiche Prozess-ID. Keine eigene erneute Produkt-LAN-Ausführung.

A11 ist durch den unabhängig beauftragten Runtime-Agenten konkret belegt, nicht durch Bibliothekslogs ersetzt. TTL-0-SRV/TXT bei Admin-aus bleiben erhalten; keine absolute Antwortstille behauptet. Kein Linux-Lauf, kein IPv6-Drahttest, keine zweite physische Gegenstelle und keine neue Container/VPN/VM-Zusage. Historischer net10-PoC ist kein net10-Produktbuild. Detailnachweise, Fehlversuche und Grenzen im separaten review-code.md und license-check.md des Features.

Dieser Bericht bewertet ausschließlich den genannten Stand und Nachtrag. Root bearbeitet Übergangstracker/Veröffentlichungsbereinigung parallel; deren Erfolg wurde nicht vorweggenommen.
