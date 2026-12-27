# Abnahmeprüfung – Schritt 1: mDNS-Paketevaluation, zweite Runde

## Ergebnis

**Status:** Abweichungen gefunden

Am bereinigten Stand `2dc9c967` sind alle drei konkreten lokalen Abweichungen der ersten Runde behoben. Kein fachlicher Produkt- oder Evaluationsfehler verbleibt. Das vollständige Abschlussgate bleibt wegen noch laufender Pflicht-CI offen; dieser Bericht deutet laufende oder übersprungene Jobs nicht als Erfolg. Erstbericht unter `acceptance-schritt-1.1.md` archiviert.

## Abweichungen

- [ ] Tatsächliche Pflicht-CI zu PR #422 abschließen und Ergebnisse auswerten: `static checks`, `build & test` und `os-interface tests` im selbst abgefragten Lauf 52065702888 noch `IN_PROGRESS`. Das ist ein ausstehender Nachweis, kein festgestellter Codefehler. Keine Merge-/Abschlussfreigabe durch diesen Bericht.
- [x] Konkreter Übergangstracker: decision.md verweist jetzt auf den realen PR #422 für die nächste Prüfung am 2026-12-28 05:00 UTC. Fachlicher Bezug #400 und spätere Fortschreibung im Wochenvorgang klar; kein automatischer Schedulererfolg behauptet.
- [x] Kurze PoC-Ausführung: README beschreibt Kopie der drei unveränderten Quellen in kurzen Buildordner und getrennte Browserinstallation; entspricht der erfolgreichen eigenen kurzen Buildprobe.
- [x] Bereinigter Publikationsstand: persönlich geprüft, ursprünglicher unbereinigter Commit nicht Vorfahr; Ereignisaussagen durch Pseudonymisierung nicht verändert.

## Verifikationsnachweise

| Kriterium | Selbst ausgeführter Nachweis | Ergebnis |
|---|---|---|
| Übergangsprotokoll | `git show 2dc9c967 -- <Projekt>/decision.md <Feature>/test-results.md` | Konkreter PR-/Terminbezug ergänzt; kein neuer Produktcode |
| Tatsächlicher PR | `gh pr view 422 --repo martin-stromberg/VideoPlayer --json number,url,state,isDraft,baseRefName,headRefName,statusCheckRollup` | OPEN, Entwurf, Basis staging, Head task/issue-400-mdns-evaluation-pr |
| Tatsächliche CI | Derselbe Liveaufruf | Drei relevante Jobs IN_PROGRESS; detect-backmerge/no pending backmerge SUCCESS; back-merge-skip SKIPPED, kein Build-/Testerfolg daraus abgeleitet |
| Unveränderter Produktvertrag | `git diff --exit-code 0bb05959 9d2a63e0 -- VideoWebPlayer VideoWebPlayer.Client VideoWebPlayer.Tests`, danach Textdiff 2dc9c967 gelesen | Exit 0; keine Produkt-/Schema-/Paketänderung |
| Quellenidentität PoC | `Get-FileHash` für csproj, Program.cs und verify_poc.py gegen bereinigten Stand | Alle drei identisch |
| Bereinigte LAN-Evidenz | Original/publizierte JSONL persönlich mit ConvertFrom-Json und Compare-Object ausgewertet | Je 148 Events; 0 Unterschiede bei Zeit/Phase/Typ/TTL/Abfrage-/Ergebniszählern/Adminzustand/PID/Goodbye-Flags |
| Historientrennung | `git merge-base --is-ancestor df982c95 9d2a63e0` | Exit 1; ursprünglicher zurückgewiesener Commit nicht erreichbar |
| Bestehende eigenständige Funktionsprüfung | Erste Runde: mDNS-Filter und temporäre &&→||-Mutation | 44/44 grün; Mutation 2 Fehler aus 4, restauriert 4/4 grün |
| Bestehende eigenständige PoC-Buildprobe | Erste Runde: unveränderte kurze Kopie, Releasebuild | net10/net11, 0 Fehler/Warnungen, Exit 0 |

## Hinweise

Die finale Windows-Vollsuite wurde durch den getrennten Runtime-Prüfer ausgeführt; ihren Rohlog habe ich selbst gelesen: 3098 bestanden, 0 Fehler, 2 Bestandsskips aus 3100. Das ist keine neue eigene Vollsuite dieses Abschlussprüfers. Debug-/Release-Rohlogs mit 0 Fehlern gelesen; bestehende Warnungen bleiben sichtbar. Die reine Text-/Pseudonymisierungskorrektur begründet keinen erneuten identischen Volltest. Der neue zusätzliche Release-Push-Hook mit 2798/0/1 aus 2799 wird in test-results.md von Root berichtet; von mir nicht erneut ausgeführt und nicht allein zur Abnahme herangezogen.

A11 ist durch unabhängigen Runtime-Agenten konkret mit echtem Produkt auf Ethernet und getrenntem Python-Client belegt. Ereignisse selbst gegengeprüft: initial/an je 18 positive Records, aus/shutdown/Betreiber-aus je 0 im sechssekündigen Queryfenster; Admin-Aus/An gleiche PID. TTL-0-SRV/TXT-Antworten bei Admin-aus bleiben erhalten; keine absolute Antwortstille behauptet. Kein eigener erneuter Produkt-LAN-Lauf.

Linux-Ausführung ist aktuell noch nicht belegt; die laufende CI soll Build/Tests liefern, ersetzt auch bei Erfolg keinen Linux-LAN-Test. IPv6 auf dem Draht, zweite physische Gegenstelle und zusätzliche Container/VPN/VM-Netze bleiben ungetestet. Die Evaluation kennzeichnet diese Grenzen und erhält vorhandenen Umfang ohne neue Supportzusage. Es wird kein fehlender Umgebungsnachweis als erfüllt bezeichnet. Historischer net10-PoC ist kein net10-Produktbuild.

Detailbelege im Feature unter review-code.md und license-check.md. Keine Korrekturen durch den Prüfer, nur eigene Berichte. Nach erfolgreicher tatsächlicher Pflicht-CI verbleibt keine hier bekannte lokale fachliche Abweichung; das Endergebnis ist dann gesondert gegen den aktuellen Stand festzuhalten.
