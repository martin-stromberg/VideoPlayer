# Projektarchiv: mDNS-Paketentscheidung (Issue #400)

- Ergebnis: Makaretu.Dns.Multicast.New 0.38.0 unter explizit dokumentierten Risiken weiterverwenden; wöchentlich beobachten, bei konkreten Triggern neu entscheiden.
- Branch: `task/issue-400-mdns-evaluation-pr`; [PR #422 gegen staging](https://github.com/martin-stromberg/VideoPlayer/pull/422).
- Abgeschlossen am: 2026-12-27.
- Erhaltungscommit aller pseudonymisierten Arbeits- und Prüfnachweise: `7d391dbd26f412b83fdaa7a546e3a2f6291f2f48`.
- Dauerhaft im aktuellen Baum: [Entscheidung](../task/issue-400-57ebcc56239140aab00aa6c3444c3c88-makaretudnsmulticastnew-paketp/decision.md), [unabhängige Schlussabnahme](../task/issue-400-57ebcc56239140aab00aa6c3444c3c88-makaretudnsmulticastnew-paketp/acceptance-schritt-1.md), Vorberichte, Handover und Schrittstatus.
- [Vollständige Evaluation, Quellen, Plan, PoC, Produkt-LAN-Nachweis und Testberichte im Erhaltungscommit](https://github.com/martin-stromberg/VideoPlayer/tree/7d391dbd26f412b83fdaa7a546e3a2f6291f2f48/docs/features/task/issue-400-57ebcc56239140aab00aa6c3444c3c88-makaretudnsmulticastnew-paketp-schritt-1-evaluation).

Beispiel für die lokale Historie:

```text
git show 7d391dbd:docs/features/task/issue-400-57ebcc56239140aab00aa6c3444c3c88-makaretudnsmulticastnew-paketp-schritt-1-evaluation/test-results.md
```

Die Prüfung ergab keine Produkt-, Paket-, Schema- oder Schalteränderung. Debug/Release ohne Fehler; volle Suite: 3098 bestanden, 0 Fehler, 2 bestehende Skips (3100 gesamt). Zusätzlicher eigener Release-Pushcheck: 2798 bestanden, 0 Fehler, 1 bestehender Skip (2799 gesamt). Frische unabhängige Prüfung mit 44 mDNS-Tests und erfolgreicher Mutationsgegenprobe. Echte LAN-Verifikation des Production-Produkts sowie isolierter Bibliotheksvergleich auf net10/net11. Die tatsächliche Linux-Pflicht-CI zum abgenommenen Stand 2dc9c967 ist erfolgreich; nach reiner Archivierung wird die finale PR-CI erneut geprüft.

Grenzen: gleicher Windows-Rechner für Browser/Server, Ethernet/IPv4; kein separater Linux-/IPv6-LAN-Nachweis. Verbleibende TTL-0-Antworten nach Deaktivierung und weitere Umfeldrisiken sind ausdrücklich dokumentiert. Originale lokale Netzwerkkennungen/Rohbelege wurden nicht veröffentlicht; die bereinigten Ereignisse behalten Zeiten, TTL und Ergebniszähler. Die nächste Prüfung ist für 2026-12-28 um 05:00 UTC vorgesehen; PR #422 ist der konkrete Übergangsverweis, kein behaupteter bereits ausgeführter Schedulerlauf.

Retrospektive: Die unabhängige Planprüfung ergänzte wichtige frische Negativqueries nach Deaktivierung. Nutzungslimits wurden mit gesicherten Artefakten und einem frischen Prüfer aufgefangen. Für künftige Windows-PoCs kurze Buildpfade und isolierte Tools unter regulären Buildverzeichnissen verwenden; veröffentlichte Nachweise von Anfang an pseudonymisieren.
