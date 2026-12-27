# Unabhängige Laufzeitverifikation des Bestands

## Ergebnis

**Status:** Keine Fehler im finalen Volltest; zwei bestehende Skips

Untersucht am 2026-12-27 im eigenen Worktree `artifacts/400-runtime`, Branch `issue-400-phase-runtime`, Ausgangscommit `6e8c65ad01da9364a0e27d61c0876501e3d16435`. Keine Produktdatei oder Paketversion wurde geändert. Dies ist eine Bestandsvertiefung, keine abschließende Abnahmeentscheidung und keine Paketwahl.

Debug-/Release-Build und MarkdownLinkCheck.Tests sind erfolgreich. Der erste unfiltrierte Volltest fand einen durch das eigene temporäre Prüfskript verursachten Konventionsverstoß; der Browserteil wurde auf den vorhandenen geschützten Launcher umgestellt. Ein zweiter unfiltrierter Volltest fand zusätzlich lokal publizierten Framework-Buildoutput im Quellscanner und einen Playwright-Fehler. Nach Verlegung ausschließlich des eigenen Publishoutputs in einen regulären bin-Pfad bestanden beide betroffenen Tests drei gezielte Wiederholungen; der dritte unfiltrierte Volltest ist erfolgreich abgeschlossen (3098 bestanden, 0 Fehler, 2 bestehende Skips, 3100 gesamt). Zwei unveränderte Bestands-Skips werden ausdrücklich nicht als bestandene Tests gewertet. Linux und ein .NET-10-Produktlauf sind nicht nachgewiesen.

Die echte lokal veröffentlichte Production-Anwendung lässt sich mit einem unabhängigen zeroconf-Browser über Ethernet finden, auflösen, im laufenden Prozess aus-/einschalten und mit TTL-0-Goodbyes zurücknehmen. Im deaktivierten Zustand verbleiben **SRV-/TXT-Antworten mit TTL 0**. Der Dienst ist für den frischen Browser zurückgenommen; vollständige Antwortstille ist für Admin-Aus ausdrücklich nicht belegt.

## Umgebung und Grenzen

- Windows x64, OS-Build 10.0.26300, SDK 11.0.101, .NET-/ASP.NET-Laufzeit 11.0.1. Installierte 10.0.16-Runtimes belegen keine Produktprüfung unter .NET 10. [Umgebungsbeleg](runtime/environment.txt).
- Paket im unveränderten Produkt: `Makaretu.Dns.Multicast.New` 0.38.0; Projektziel `net11.0`.
- Ethernet: Realtek Gaming 2.5GbE, IPv4 `192.0.2.10`. Tailscale ist gleichzeitig aktiv (`198.51.100.10`). Der unabhängige Browser und der separate UDP-Multicastempfänger verwenden explizit Ethernet-IPv4.
- Python 3.13.14, zeroconf 0.154.1. UI-Helfer: Microsoft.Playwright 1.65.2 und der unveränderte `ChromiumTestLauncher` des Repositorys mit `--disable-custom-jumplist`.
- Browser, Paketempfänger und Server laufen auf demselben Rechner. Es werden echte IPv4-Multicast-Datagramme empfangen; dies ist kein zweiter physischer LAN-Rechner und kein pcap-Mitschnitt. Erreichbarkeit von einem zweiten Rechner, IPv6-Transport, VM/Container, VLAN und VPN-Client-Erreichbarkeit werden nicht daraus abgeleitet.
- Rein lesend geprüfte aktuelle CI: [Pre-Release-Lauf 50844014668](https://github.com/martin-stromberg/VideoPlayer/actions/runs/50844014668) für Produktbasiskommit `0bb059596aa2e67f733d3c8c4386c093787fceb5` hat zwar Gesamtstatus `success`, aber **build & test, os-interface tests und static checks sind skipped** (Backmerge-Pfad). Jobmetadaten und Logs wurden mit `gh run view` selbst gelesen. Dieser Status trägt ausdrücklich keinen Linux-Erfolg; [fokussierte Jobübersicht](runtime/ci-current-base-summary.json).
- Linux lokal nicht verfügbar: `wsl --list --quiet` endet mit Exit 1, WSL ist nicht installiert; `docker` fehlt im PATH, ein SSH-Ziel ist nicht bereitgestellt. Die Ubuntu-Jobs in `.github/workflows/staging-ci.yml` und `pr-staging-ci.yml` beschreiben vorhandene CI, ersetzen aber keinen selbst ausgeführten Linux-Lauf. Kein Push oder Remote-CI-Start wurde durchgeführt.

## Ausführungsnachweise

Alle Befehle wurden selbst im oben genannten Worktree ausgeführt. Vollständige lokale Rohlogs und TRX/Coverage bleiben vom PR ausgeschlossen; die exakten Zähler, Ausnahmen und fokussierten LAN-Ereignisse stehen in diesem Bericht beziehungsweise den verlinkten Artefakten.

| Prüfung / Befehl | Ergebnis |
|-----------------|----------|
| `dotnet build VideoPlayer.sln -c Debug` | Exit 0; 0 Fehler, 127 Warnungen; 7,70 s |
| `dotnet build VideoPlayer.sln -c Release` | Exit 0; 0 Fehler, 127 Warnungen; 6,42 s |
| `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build --collect:"XPlat Code Coverage" --logger "console;verbosity=normal" --logger "trx;LogFileName=full.trx" --results-directory <runtime>/test-results` | Exit 1; Gesamt 3100, bestanden 3097, nicht bestanden 1, übersprungen 2; 8,5341 Minuten |
| `dotnet build VideoPlayer.sln -c Debug` unmittelbar vor Volltest-Wiederholung | Exit 0; 0 Fehler, 0 Warnungen (inkrementell); 1,74 s |
| Unfiltrierte Volltest-Wiederholung `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build --logger "console;verbosity=normal" --logger "trx;LogFileName=full-recheck.trx" --results-directory <runtime>/test-results-recheck` | Exit 1; Gesamt 3100, bestanden 3096, nicht bestanden 2, übersprungen 2; 7,8019 Minuten |
| Jeweils `dotnet build VideoPlayer.sln -c Debug`, danach gezielter `dotnet test ... --no-build --filter "FullyQualifiedName=...ChromiumStarts_WhenTemporaryProfilesAreUsed_MustUseProtectedLauncher\|FullyQualifiedName=...LiveTv_ClipRun_RendersAggregatedBlockRow_WithInlineDetail"` | Drei Läufe, jeweils Exit 0, Gesamt 2, bestanden 2, fehlgeschlagen 0, übersprungen 0; 10,3003 / 10,0882 / 10,0713 s |
| `dotnet restore tools/SecretScan/SecretScan.csproj` und `dotnet restore tools/MarkdownLinkCheck/MarkdownLinkCheck.csproj` | Erfolgreich vor Hook-Ausführung vorbereitet |
| `dotnet run --no-restore --project tools/MarkdownLinkCheck/MarkdownLinkCheck.csproj -- --root . --solution VideoPlayer.sln` sowie analog SecretScan | Exit 0; Markdown: 280 Dateien / 311 lokale Links; SecretScan: passed |
| `dotnet test tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj --logger "console;verbosity=normal"` | Exit 0; Gesamt 6, bestanden 6, fehlgeschlagen 0, übersprungen 0; 1,8124 s |
| `dotnet publish VideoWebPlayer/VideoWebPlayer.csproj -c Debug --no-build -o artifacts/bin/400-lan-publish` | Unverändertes Produkt lokal mit vollständigen statischen Assets veröffentlicht |
| `dotnet build <runtime>/admin-ui/AdminUi.csproj --artifacts-path artifacts/400-ui-build` | Exit 0, 0 Fehler, 0 Warnungen |
| `<root>/artifacts/issue-400-browser/Scripts/python.exe <runtime>/verify_lan.py 192.0.2.10` | Exit 0, vollständiger LAN-Lauf über 220,727 s; [strukturierte Ereignisse](runtime/lan-events.jsonl) |

`<runtime>` bezeichnet `inventory/runtime` dieses Features; `<root>` ist das ursprüngliche Repository, in dem das unabhängige Browser-venv liegt. Eine reproduzierbare [Durchführung](runtime/README.md) und die beiden kleinen Helfer sind beigefügt. Rohlogs liegen lokal bei den dokumentierten Dateinamen im Runtime-Verzeichnis, ohne in den Commit aufgenommen zu werden.

## Fehlgeschlagene und übersprungene Tests

- Initial: `ChromiumLaunchConventionTests.ChromiumStarts_WhenTemporaryProfilesAreUsed_MustUseProtectedLauncher` fand den direkten Browserstart in meinem temporären Python-Skript. Dieser Fehler war vermeidbar und wurde ausschließlich im Prüfwerkzeug korrigiert: Der C#-UI-Helfer bindet die vorhandene Launcherdatei ein und ruft sie auf. Weder Test noch Guard noch Produktcode wurden geändert. Der anfängliche Fehllauf bleibt als solcher dokumentiert; er zeigt gleichzeitig, dass der Guard den Verstoß erkennt.
- Zweiter Volltest: Der unveränderte Guard fand nun das lokal publizierte Drittanbieter-Frameworkskript `artifacts/400-lan-publish/wwwroot/_framework/blazor.web.js`. Ausschließlich mein eigener Publishoutput wurde anschließend nach `artifacts/bin/400-lan-publish` verlegt; der Guard wurde nicht geändert. Dies ist ein Fehler des Prüfaufbaus und kein Produktdefekt.
- Zweiter Volltest: `LiveTvClipBlocksE2ETests.LiveTv_ClipRun_RendersAggregatedBlockRow_WithInlineDetail` erwartete 3 Detailzeilen und fand 0 (Playwright-Assertion, 5000-ms-Fenster). Dreimalige gezielte Wiederholungen zusammen mit dem Chromium-Guard nach jeweils vollständigem Solution-Build: jeweils 2 Tests bestanden, 0 Fehler, 0 übersprungen, Exit 0; Laufzeiten 10,3003 s / 10,0882 s / 10,0713 s. Im ersten Volltest war der UI-Test ebenfalls bestanden. Ein Last-/Timing-Flake ist damit plausibel, der ursprüngliche Fehlschlag wird trotzdem nicht gelöscht.
- Bestands-Skip: `DevicePlaylistE2ETests_Playback.PairedDevice_ReportsProgressForMovieWithoutCollection_ContinueWatchingListStillLoads`. Hinterlegter Grund: `api/continue-watching` liefert 500 für einen Film ohne Filmsammlung (`ContinueWatchingService.Create` ohne Null-Prüfung). Keine Behebung im Auftrag dieser Evaluation.
- Bestands-Skip: `FfmpegToolDownloadServiceTests_Install.Run_OnUnix_SetsExecutableBit`. Hinterlegter Grund: Unix-Dateirechte sind auf Windows nicht prüfbar.
- Kein Test wurde von mir deaktiviert, abgeschwächt oder per Filter ausgeschlossen. Der erste Lauf zeigte keinen zusätzlichen Playwright-Fehler; der zweite und dessen Wiederholungen werden oben gesondert dokumentiert.

## Reale End-to-End-Abnahme des unveränderten Produkts

Der isolierte Server nutzt `Production`, eine neue SQLite-Datei unter `artifacts/400-lan-instance/<run-id>/runtime.db`, zufällige nur im Speicher erzeugte Test-Secrets und abgeschaltete AutoUpdate-HostedServices. Die Schalterzustände werden über Registrierung des ersten Admins, den vorhandenen Bestätigungslink, Login und `/admin/program-settings` bedient. Es wird keine produktive Datenbank oder Betreiberkonfiguration verändert. Der durchgängige Produktprozess hat PID 56212.

| Szenario | Tatsächlich beobachtet | Ergebnis / Grenze |
|----------|------------------------|-------------------|
| Start mit beiden Schaltern an | `Issue400Runtime-582f2704._videowebplayer._tcp.local.`, SRV `mdns-test-host.local.:18400`, TXT `txtvers=1`, `path=/`, `app=VideoWebPlayer`; PTR/SRV/TXT vom Produkt auf Ethernet empfangen | Bestanden für diesen IPv4-LAN-Aufbau |
| Gezielte Query im aktiven Zustand | Drei Durchgänge aus PTR-, SRV- und TXT-Query über 6 s; 18 positive Antwortrecords, Typen 12/16/33 | Bestanden |
| Admin-Aus ohne Neustart | Speichern t=21,735; PTR/SRV/TXT TTL 0 bei t=65,889 (44,154 s später), Browser-Remove | Rücknahme mit echtem TTL-0-Beleg bestanden |
| Frische Query nach Admin-Aus | Neuer zeroconf-Client findet nichts (6 s); zusätzlich drei gezielte Durchgänge über 6 s liefern 0 Records mit TTL > 0 | Kein weiter verwendbares Profil; **SRV/TXT werden weiterhin mit TTL 0 beantwortet**. Vollständige Antwortstille nicht erfüllt |
| Admin-An ohne Neustart | Speichern t=103,807, gleicher PID; Announce t=125,919, Auflösung nach 70 s wieder korrekt, drei Querydurchgänge ergeben 18 positive Antwortrecords | Bestanden |
| Shutdown | `CTRL_BREAK_EVENT` t=179,920; PTR/SRV/TXT TTL 0 t=179,926; Prozess Exit 0 t=179,993 | Bestanden |
| Frische Query nach Shutdown | Drei gezielte Durchgänge über 6 s: 0 positive Records; neuer zeroconf-Client findet innerhalb 6 s nichts; keine passenden Antwortrecords nach Shutdown im Empfangsfenster | Bestanden im beobachteten Zeitfenster |
| Betreiber-Aus, Admin-An | Neuer echter Serverprozess mit `Mdns:Enabled=false`, persistiertem Admin-An; neuer zeroconf-Client findet nichts; drei gezielte Durchgänge über 6 s: 0 positive Records | Bestanden im beobachteten Zeitfenster |
| Mehrere Interfaces | Auf Ethernet aufgelöstes Hostprofil enthält LAN-IPv4, Tailscale-IPv4 und zwei Link-Local-IPv6-Adressen | Beobachtung: Paket veröffentlicht mehrere Interfaceadressen; keine separate IPv6-/VPN-Erreichbarkeitszusage |
| Linux | Keine verfügbare lokale Linux-Laufzeit, kein verbundenes Linux-Ziel | Nicht durchführbar; bleibt offen, kein Erfolg |

Sechs Sekunden pro Queryprüfung enthalten drei getrennte Auslösungen im Abstand von zwei Sekunden; der aktive Kontrollfall liefert auf genau diese Queries unmittelbar Antworten. Ein neuer Browser ohne den bisherigen Cache ergänzt die Datensatzprüfung. Endliche Empfangsfenster beweisen keine zeitlich unbegrenzte Abwesenheit.

Der Paketempfänger wertet nur DNS-Antwortpakete aus; Query-Known-Answers zählen nicht als Antwortnachweis. TTL 0 wird aus den dekodierten UDP-Paketen gelesen, nicht aus Browser-Remove oder aus Serverlogs abgeleitet. Die andere bereits im LAN vorhandene generische `VideoWebPlayer`-Instanz ist kein Nachweis für dieses Testprofil und wird bei der Datensatzauswertung ignoriert.

### Fehlversuche des Prüfaufbaus

1. Zwei erste Starts scheiterten an meiner unvollständigen temporären Konfiguration: fehlender Maui-Token beziehungsweise URL-safe statt regulärem Base64 beim JWT-Schlüssel. Kein Produktfehler wurde daraus abgeleitet.
2. Ein Lauf verwendete nur `ASPNETCORE_URLS`, während Production-Kestrel den Port aus seiner eigenen Endpointkonfiguration übernahm. Der Probeprozess wurde gezielt beendet; danach explizit `Kestrel__Endpoints__Http__Url` gesetzt.
3. Ein Lauf stoppte vor Adminwirkung, weil die normale Kontobestätigung noch fehlte.
4. Direkt aus dem Buildverzeichnis gestartete Production-Assets ließen den Admin-Speicherbeleg ausbleiben. Der vollständige lokale Publish und der geschützte UI-Helfer erzeugten anschließend den dokumentierten durchgängigen erfolgreichen Speichervorgang. Kein Produktcode wurde hierfür geändert.

Einzelne frühe Cleanup-Goodbyes aus abgebrochenen Aufbauten werden nicht als erfolgreiche Admin- oder Shutdownabnahme gewertet. Neue UI-Screenshots sind gemäß Koordinationsvorgabe nicht erforderlich, weil keine UI geändert wurde. Der bestehende Adminflow wurde am echten Produkt ausgeführt; Layoutabnahme ist nicht Gegenstand dieses Berichts.

## Testabdeckung

Die gemessene Abdeckung stammt aus dem initialen vollständigen Lauf trotz dessen Konventionsfehler; sie wird nicht als erfolgreicher Testlauf ausgegeben. Cobertura: 176975/184105 Zeilen (96,12 %), 8636/12063 Zweige (71,59 %). Der Gesamtwert enthält generierte EF-Designerquellen und ist kein bereinigter Produktwert. [Rohzähler](runtime/measured-coverage-summary.json), [Dateien unter 80 %](runtime/measured-coverage-under80.json), [30 Dateien mit 0 abgedeckten Zeilen](runtime/measured-coverage-zero-files.json).

Die Dateiauswertung vereinigt nach Dateiname und Zeilennummer und zählt eine Zeile als abgedeckt, sobald mindestens ein zugeordneter Klasseneintrag einen Treffer meldet. Der Pakettransport wird in `Testing` absichtlich nicht gestartet; deshalb braucht es den zusätzlichen echten LAN-Lauf. `MdnsAdvertiserWorker.cs` hat automatisiert 63/143 Zeilen (44,06 %), `MdnsServiceProfileBuilder.cs` 41/45 (91,11 %); Optionen, Validator und Profilmodell jeweils 100 %. Der reale separate Serverprozess fließt nicht in diese Coverage ein.

## Offene Kriterien für die weitere Bewertung

- Beurteilen, ob die nach Admin-Aus verbleibenden TTL-0-Antworten mit der geforderten Rücknahme vereinbar sind oder ein eigenes Folgeproblem verlangen; keine Behauptung vollständiger Query-Stille.
- Linux/.NET-11-Lauf und gegebenenfalls separater Linux-LAN-Nachweis fehlen. Eine manuelle Bestätigung oder ein ausdrücklicher Verzicht kann nur vom Anwender kommen.
- Kein Produktlauf auf historischem .NET 10; separat zur heutigen staging-Basis bewerten, ohne Produkt-Retargeting.
- Keine neue Zusage für IPv6, Container/VM/VPN/VLAN oder zusätzliche Plattformen. Die Beobachtungen erhalten den bisherigen Scope und ersetzen keine entsprechende Prüfung.
- Zwei bestehende übersprungene Tests bleiben sichtbar; eine pauschale Behauptung vollständig bestandener 3100 Tests wäre falsch.

## Konsolidierung nach Unteragentenlimit durch Codex Root

Der Runtime-Agent konnte seinen Schlusscommit wegen Nutzungslimit nicht mehr ausführen. Root hat den finalen Rohlog tests-full-final.log und die Exitdatei tests-full-final.exit selbst gelesen: Exit 0, 3100 gesamt, 3098 bestanden, 0 Fehler, 2 übersprungen; Gesamtzeit 7,8760 Minuten. Befehl: dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build --logger console;verbosity=normal --logger trx;LogFileName=full-final.trx --results-directory [runtime]/test-results-final (Loggerargumente jeweils als ein Argument). Dies ist eine Prüfung des Ergebnisartefakts, keine erneute Testausführung durch Root. Beide Skips bleiben unverändert: ContinueWatching-Regression und Unix-Dateirechte unter Windows. Frühere Fehlversuche bleiben oben sichtbar. Root sichert nur die explizit vorgesehenen kleinen Nachweise; Rohlogs/TRX/Coverage verbleiben im ignorierten Runtime-Worktree.

