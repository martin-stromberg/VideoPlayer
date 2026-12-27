# Abnahmeprüfung – Schritt 1: mDNS-Paketevaluation, dritte Runde

## Ergebnis

**Status:** Erfüllt

Die beauftragte Evaluation ist am bereinigten PR-Stand `2dc9c96722591a258965c1201a947a6f00f50011` nachvollziehbar erfüllt. Die lokalen Abweichungen sind behoben; die tatsächlich verpflichtenden CI-Gates sind nun erfolgreich. Dies ist die dritte und letzte Prüfrunde. Die Vorgänger bleiben unverändert unter `acceptance-schritt-1.1.md` und `acceptance-schritt-1.2.md` erhalten. Keine Produktkorrekturen durch den Prüfer.

## Abweichungen

- [x] Konkreter Übergangsverweis: realer [PR #422](https://github.com/martin-stromberg/VideoPlayer/pull/422) und nächster Prüftermin 2026-12-28 05:00 UTC in decision.md; kein schon ausgeführter Schedulerlauf behauptet.
- [x] Reproduzierbare PoC-Anleitung für kurzen Windows-Buildpfad vorhanden und passend zur selbst erfolgreichen Buildprobe.
- [x] Bereinigter Publikationsstand persönlich geprüft; unveränderte Produktquellen und entscheidungsrelevante LAN-Ergebnisfelder bestätigt.
- [x] Tatsächliche Pflicht-CI für den geprüften Head erfolgreich. Falsche Einordnung der OS-Lane als Pflichtjob in Runde 2 hier ausdrücklich korrigiert.

Keine verbleibende fachliche Abweichung im beauftragten Evaluationsumfang festgestellt.

## Verifikationsnachweise

| Kriterium | Selbst ausgeführter Nachweis | Ergebnis |
|---|---|---|
| Aktueller PR-Head und Checks | `gh pr view 422 --repo martin-stromberg/VideoPlayer --json headRefOid,statusCheckRollup` | Head 2dc9c967; Pflichtchecks und ci gate SUCCESS |
| Zugehöriger aktueller Lauf | `gh run view 52065925243 --repo martin-stromberg/VideoPlayer --json headSha,status,conclusion,jobs` | Derselbe Head; detect-backmerge, no pending backmerge, static checks, build & test sowie ci gate abgeschlossen/success |
| Richtige Gate-Abhängigkeiten | Tatsächliche `.github/workflows/pr-staging-ci.yml` gelesen | ci-gate needs exakt detect-backmerge, no-pending-backmerge, static-checks, build-and-test; sämtliche erfolgreich |
| Linux-Nachweis | Workflow `runs-on: ubuntu-latest`, Job-/Step-Ergebnisse des aktuellen Laufs selbst abgefragt | Restore, Build test project, Run regular tests und Coverageprüfung erfolgreich; kein Linux-LAN-Lauf daraus abgeleitet |
| OS-Lane separat | Workflow und aktuelle Livejobs gelesen | `continue-on-error: true`, kein needs des ci-gate, ausdrücklich best-effort; bei Prüfung IN_PROGRESS, nicht als Erfolg gezählt |
| Produkt unverändert | Produktdiff gegen 0bb05959 und nachfolgenden Textdiff persönlich geprüft | Keine Produkt-/Schema-/Paketänderung |
| Netzunabhängige Regressionen | Erste Runde selbst ausgeführter mDNS-Filter | 44 bestanden, 0 Fehler/Skips, Exit 0 |
| Testgegenprobe | Erste Runde temporäre &&→||-Mutation, garantierte Rücksetzung | 2 Fehler aus 4; restauriert wieder 4/4 grün |
| Isolierter API-PoC | Erste Runde unveränderte kurze Kopie, Releasebuild | net10/net11, 0 Fehler/Warnungen, Exit 0; drei Quellen gegenüber bereinigtem Stand per Hash identisch |
| LAN-Evidenzbereinigung | Original/publizierte JSONL persönlich geparst und relevante Ergebnisfelder verglichen | Je 148 Events; 0 Unterschiede bei Zeit/Phase/Typ/TTL/Abfrage-/Ergebniszählern/Adminzustand/PID/Goodbye-Flags |
| Entscheidung und Lizenz | Quellen, tatsächlicher Workflow, installierte nuspecs, Produktlizenz und zeroconf-Metadaten selbst gelesen | Weiterverwendung begründet; keine neue Produktabhängigkeit, PoC MIT, unabhängiges zeroconf-Testtool LGPL getrennt |

## Hinweise

Die beiden früheren Berichte haben den damals fehlenden Nachweis konservativ offengehalten. Runde 2 bezeichnete irrtümlich auch `os-interface tests` als Pflichtjob. Maßgeblich ist die tatsächliche ci-gate-needs-Liste; die OS-Lane ist bereits im unveränderten Repositoryworkflow ausdrücklich best-effort. Ihr aktueller Zustand ist weiterhin IN_PROGRESS, der Gesamtworkflow daher noch laufend. Es wird weder dessen Gesamterfolg noch ein erfolgreicher OS-Lauf behauptet. `back-merge-skip` ist für diesen normalen PR nicht zutreffend und SKIPPED; er ist kein bestandener Build-/Testnachweis. Der abgelöste Lauf 52065702888 trägt keine Erfolgsbehauptung.

Die vollständige Windows-Suite wurde vom getrennten Runtime-Prüfer ausgeführt. Den finalen Rohlog habe ich persönlich gelesen: 3098 bestanden, 0 Fehler, 2 Bestandsskips aus 3100. Debug-/Release-Rohlogs mit 0 Fehlern gelesen; bestehende Warnungen sichtbar. Kein eigener erneuter Volltest dieses Abschlussprüfers. Der zusätzliche Release-Pre-Push-Lauf 2798/0/1 aus 2799 wird von Root berichtet und nicht allein zur Abnahme herangezogen.

A11 ist konkret durch den unabhängigen Runtime-Agenten am echten Produkt auf Ethernet und unabhängigem Python-Client belegt; Ereignisse vom Abschlussprüfer gegengeprüft. Initial/an jeweils 18 positive Records, aus/shutdown/Betreiber-aus jeweils 0 im sechssekündigen Queryfenster; Admin-Aus/An gleiche PID. TTL-0-SRV/TXT-Antworten bei Admin-aus bleiben erhalten; die geforderte negative Bedingung ist keine positiven Profilrecords und kein Wiedererscheinen. Keine absolute Antwortstille oder zeitlich unbegrenzte Abwesenheit behauptet.

Weiterhin ungetestet: Linux-LAN, IPv6 auf dem Draht, zweite physische Gegenstelle und zusätzliche Container/VPN/VM-Netze. Sie werden als Evidenzgrenzen bewertet und nicht als erfolgreich abgenommen. Die Evaluation begründet unveränderte Weiterverwendung ohne neue Supportzusage; kein vorhandener IP-Familienumfang wird entfernt. Der historische net10-PoC ist kein net10-Produktbuild. Das positive Ergebnis gilt für den Evaluationsauftrag und die dokumentierte technische Risikoentscheidung, nicht als universelle Netzwerk-/Plattformgarantie oder neue Governancefreigabe.

Root plant anschließend ausschließlich Archivierung temporärer Featureunterlagen mit festem bereinigtem Erhaltungscommit und dauerhaftem Archivindex. Diese künftige Text-/Ablageänderung ist noch nicht geprüft oder als bereits ausgeführt behauptet. Nach Archivierung sind die Link-/Diff-Prüfung und aktuellen Pflichtchecks erneut gegen den endgültigen PR-Head durch Root auszuführen. Bei Produktänderung oder materiell geänderten Nachweisen wäre dieses Urteil nicht unverändert übertragbar.
