# Unabhängiges Code- und Entscheidungsreview

## Ergebnis

Kein fachlicher Fehler in der geprüften Weiterverwendungsentscheidung oder der Workflowänderung gefunden. Prüfstand f3463390 gegen 0bb05959; Nachtrag zur Testkonsolidierung df982c95 separat gelesen. Kein Produktcode korrigiert. Reviewer im eigenen Worktree `artifacts/bin/400-final-review` auf `issue-400-final-review`.

## Selbst ausgeführte Nachweise

- `git diff --stat 0bb05959...HEAD` und tatsächliche Dateien gelesen: ausschließlich Evaluation, PoC, Prozessdokumente, Release Notes und 19 zusätzliche Workflowzeilen; keine Änderung an Produktprojekt, Worker, Datenmodell oder Paketversion. Deshalb keine neue Migration oder Berechtigungsfläche.
- `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --filter FullyQualifiedName~Mdns --logger 'console;verbosity=minimal'`: Exit 0, 44 bestanden, 0 Fehler, 0 Skips.
- Gegenprobe: im eigenen Worktree `IsAdvertisementEnabled` kurz von `&&` auf `||` geändert; `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-restore --filter FullyQualifiedName~IsAdvertisementEnabled_RequiresBothSwitches --verbosity quiet`: 2 Fehler/2 bestanden aus 4, Exit 1. Genau die beiden Mischzustände fallen durch. Quelle per `finally` byteinhaltlich zurückgesetzt; erneuter identischer Filter (zusätzlich `-p:WarningLevel=0`) 4/4 grün, Exit 0; `git diff -- VideoWebPlayer/Services/MdnsAdvertiserWorker.cs` leer.
- PoC unverändert in `.review-poc` kopiert (nur `Program.cs` und `MdnsApiPoc.csproj`): `dotnet build .review-poc/MdnsApiPoc.csproj -c Release`, Exit 0, net10.0 und net11.0, 0 Warnungen/0 Fehler. Keine eigenständige Wiederholung seiner vier Netzwerkprozesse.
- Reproduzierbarkeitsgrenze: direkter Build des tiefen Featurepfads im Review-Worktree scheitert MSB3030 (fehlender Apphost); `UseAppHost=false` behebt den langen Ausgabepfad nicht. Externe kurze Intermediatepfade führten ohne Restore zu NETSDK1004, danach wegen mitgefundener alter obj-Quellen zu CS0579. Diese Diagnoseversuche sind kein Produktfehler und kein erfolgreicher Originalpfadbuild. Die identische kurze Kopie grenzt den Befund auf Buildablage/Windows-Pfade ein. Kurze Anleitung vor Abschluss ergänzen.
- Live über `Invoke-WebRequest` abgerufene konkrete Primärrevisionen: Haukcode `71d4ba2.../src/MulticastTransport.cs` verwendet IPv4-Gruppe und filtert auf `AddressFamily.InterNetwork`; `MdnsAdvertiser.cs` enthält echte Advertisement-/Goodbye-Logik. TinyDNS `fe39ef0.../README.md` beschreibt einen DNS-/MDNS-/DNS-SD-Client. Das bestätigt die entscheidenden Gates; nicht jede Quellen-/Downloadzahl erneut recherchiert. Web-Raw-Abruf und unprivilegierter Socketzugriff scheiterten zunächst, freigegebener öffentlicher Read war erfolgreich.

## Bewertung der Fundstellen

`decision.md`, Operative Entscheidung: Beibehaltung von Makaretu 0.38.0 ist zulässig und nachvollziehbar. Haukcode ist serverfähig, sein IPv4-only-Transport würde vorhandene IP-Familien verlieren. Clientpakete sind kein Ersatz. Gewichte 40/25/25/10 und Werte ergeben rechnerisch 61/45/8/24/0; harte Gates werden nicht durch Punkte überstimmt. Technische Risikoakzeptanz wird korrekt von unbekannter Nutzer-/Governancefreigabe getrennt.

`.github/workflows/review-nuget-weekly.yml`, `issue-body` ab „mDNS gezielt prüfen“: Dauerlink, konkrete Version, transitive Pakete, Security-/Maintenance-/Interface-/Lifecycletrigger und Folgetermin vorhanden. Cron, Rechte, Action und Deduplizierung unverändert. Tatsächliche Composite Action beendet sich bei offenem Labelissue ohne Aktualisierung; automatisches wöchentliches Fortschreiben eines bestehenden Issues findet nicht statt. Der Text fordert diese Arbeit an, behauptet aber keine Umsetzung durch den Scheduler. Konkreter Übergangstracker bleibt am geprüften Stand offen.

## Fremdevidenz selbst eingesehen

Im getrennten Runtime-Worktree `artifacts/400-runtime` den finalen Rohlog `inventory/runtime/tests-full-final.log` gelesen: 3100 gesamt, 3098 bestanden, 2 übersprungen, erfolgreicher Lauf. Debugabschlusslog: 0 Fehler/0 Warnungen inkrementell; Releaselog: 0 Fehler/127 Warnungen. Dies sind nicht von mir gestartete Vollbuilds/-tests.

`inventory/runtime/lan-events.jsonl` selbst mit `ConvertFrom-Json` ausgewertet: explizite positive Records initial/an jeweils 18; aus/shutdown/Betreiber-aus jeweils 0, pro Phase sechs Sekunden mit drei PTR/SRV/TXT-Sätzen. Adminspeicherevents tragen dieselbe Prozess-ID. Bericht und Ereignisse belegen TTL-0-Goodbyes; verbleibende TTL-0-SRV/TXT-Antworten bei Admin-aus sind ausdrücklich keine vollständige Antwortstille. Der Plan verlangt keine positiven Profilrecords und kein Wiedererscheinen, nicht absolute Paketstille. Endliche Fenster, gleicher Rechner, kein Linux-/IPv6-Drahtnachweis oder weiterer Netzwerkvertrag bleiben Grenzen.

## Offene Abschlussarbeit

Testkonsolidierung unter df982c95 ist vorhanden und stimmt mit gelesenem finalem Rohlog überein. Konkreter Übergangstracker und kurze PoC-Anleitung müssen noch nachgeprüft werden. Die automatische Freigabeprüfung hat laut Root den ursprünglichen Push wegen lokaler Netzwerkkennungen abgelehnt; ein bereinigter Veröffentlichungsstand und dessen Review sind noch ausstehend. Kein PR-/CI-Erfolg behauptet.

## Erneute Prüfung der Korrekturen (Stand 9d2a63e0)

Den bereinigten Veröffentlichungsstand persönlich aus Git sowie im separaten, nur gelesenen Worktree `artifacts/bin/400-clean-pr` geprüft. `git merge-base --is-ancestor df982c95 9d2a63e0` ergibt Exit 1: die zurückgewiesene lokale Historie ist nicht Vorfahr. `git diff --exit-code 0bb05959 9d2a63e0 -- VideoWebPlayer VideoWebPlayer.Client VideoWebPlayer.Tests` ergibt Exit 0: Produkt und Produkttests weiterhin unverändert.

Die drei PoC-Quelldateien `MdnsApiPoc.csproj`, `Program.cs`, `verify_poc.py` haben per `Get-FileHash` denselben Hash wie der zuerst geprüfte Stand. Die neue README beschreibt genau die kurze Kopie, die bereits eigenständig erfolgreich gebaut wurde, einschließlich externer Browserinstallation und umgebungsabhängigem Adapter. Damit ist der zuvor offene Reproduktionshinweis behoben; kein erneut erfundener Netzwerk-/Linuxnachweis.

`PUBLICATION.md` kennzeichnet Dokumentationsadressen, generische Namen und lokale Originale ausdrücklich. Beide LAN-JSONL-Dateien (lokales Original und Veröffentlichung) haben 148 Events. Persönlicher `ConvertFrom-Json`-/`Compare-Object`-Abgleich der Felder `t`, `phase`, `kind`, `label`, `attempt`, `seconds`, `positive_records`, `enabled`, `pid`, `ttl`, `type`, `status`, `admin_goodbye_ttl0`, `shutdown_goodbye_ttl0`: 0 Unterschiede. Eine konkret aus dem Original extrahierte private IPv4 findet sich 0-mal im neuen Diff. Dies ist ein gezielter Bereinigungs- und Aussageabgleich, keine pauschale forensische Garantie für jedes historische Artefakt.

Die nachprüfbaren Test-/LAN-Aussagen sind somit durch die Pseudonymisierung nicht verändert. Der bereinigte Dokumentationsstand ist geprüft; eine Veröffentlichung oder deren CI-Erfolg ist damit nicht behauptet. Als tatsächlich offene lokale Prozessabweichung bleibt bis zur konkreten Zuordnung der Übergangstracker. Linux-Produktbuild/-LAN, IPv6 auf dem Draht und zweite physische Gegenstelle bleiben weiterhin fehlende Ausführungsnachweise. Sie werden nicht als erfüllt gezählt; die Evaluation erhält den bisherigen Umfang ohne neue Supportzusage.

## Konkreter Übergangstracker (Stand 2dc9c967)

`git show 2dc9c967` und `gh pr view 422 --repo martin-stromberg/VideoPlayer --json number,url,state,isDraft,baseRefName,headRefName,statusCheckRollup` persönlich ausgeführt: Der konkrete Übergangsverweis ist vorhanden und der PR real, offen, als Entwurf gegen staging mit dem vorgesehenen Head. Dieser lokale Befund ist behoben. Die drei relevanten CI-Jobs waren bei Liveprüfung noch IN_PROGRESS; kein Erfolg unterstellt. Damit bleibt allein das tatsächliche vollständige CI-Abschlussgate offen. Zweite Abnahme enthält ausschließlich diesen ausstehenden Pflichtnachweis und archiviert die erste Runde.

## Dritte und letzte Nachprüfung der CI-Gates

Aktueller Head über `gh pr view 422 --repo martin-stromberg/VideoPlayer --json headRefOid,statusCheckRollup` persönlich bestätigt: 2dc9c967. `gh run view 52065925243 --repo martin-stromberg/VideoPlayer --json headSha,status,conclusion,jobs` bestätigt success für detect-backmerge, no pending backmerge, static checks, build & test und ci gate. Die tatsächliche Workflowdatei wurde gelesen: ci-gate needs nur detect-backmerge, no-pending-backmerge, static-checks, build-and-test. OS-interface ist best-effort mit continue-on-error, kein Gatebedarf, bei Prüfung weiter IN_PROGRESS. Meine zweite Abnahme hatte diese Lane fälschlich Pflichtjob genannt; die dritte Abnahme korrigiert das ausdrücklich. Kein Gesamterfolg des noch laufenden Workflows oder OS-Testerfolg behauptet.

Linux/ubuntu Buildtestprojekt und reguläre Tests sind im aktuellen Job erfolgreich, damit liegt nun ein realer Linux-Build-/Regular-Testnachweis vor. Linux-LAN und IPv6 auf dem Draht bleiben ungetestet. Die aktuelle Evaluationsabnahme ist Erfüllt unter den genau bezeichneten Evidenzgrenzen; Root muss nach der nur geplanten Artefaktarchivierung Links/Diff und Pflichtchecks des endgültigen Heads prüfen. Keine zukünftige Archivierung oder neue Fachänderung durch diesen Bericht freigeprüft.
