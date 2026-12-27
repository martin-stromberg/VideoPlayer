# Abschließende Testkonsolidierung

**Status:** Keine Fehler; lokale Nachweise und Linux-Pflicht-CI erfolgreich.

Die Testausführung erfolgte durch den unabhängigen Runtime-Agenten im eigenen Worktree `artifacts/400-runtime`. Nach dessen Nutzungslimit hat Codex Root die Ergebnisdateien selbst gelesen und die vorgesehenen kleinen Nachweise übernommen. Diese Konsolidierung ist keine selbst geschriebene Abnahme des Implementierers. Die unabhängige Abschlussprüfung erfolgt gesondert.

| Prüfung | Nachweis und Ergebnis |
|---|---|
| `dotnet build VideoPlayer.sln -c Debug` | Exit 0, 0 Fehler, 127 bestehende Warnungen; inkrementelle Abschlussbuilds ebenfalls Exit 0 |
| `dotnet build VideoPlayer.sln -c Release` | Exit 0, 0 Fehler, 127 bestehende Warnungen |
| Vollsuite ohne Filter: `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build` mit Console-/TRX-Logger | Final Exit 0, 3100 gesamt, 3098 bestanden, 0 Fehler, 2 bestehende Skips; 7,8760 Minuten. Root hat `inventory/runtime/tests-full-final.log` und `.exit` im Runtime-Worktree gelesen. Große Rohlogs bleiben dort ignoriert. |
| Bekannte Skips | ContinueWatching-Regression und Unix-Dateirechte unter Windows; keine neuen Skips, kein Test deaktiviert/abgeschwächt |
| Wiederholungen | Zwei frühe Gesamtläufe mit 1 bzw. 2 Fehlern sind im Laufzeitbericht aufgeführt. Eigene Skript-/Publishablage korrigiert; Chromium-Konvention und LiveTvClipBlocks-E2E danach jeweils dreimal gezielt grün (je 2/2). Anschließend finaler Gesamtlauf wie oben. |
| Link-Prüfwerkzeug | `dotnet test tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj`: 6/6, Exit 0 |
| Produkt-LAN | Echter Production-Publish, unabhängiger Python-zeroconf-Client und separater Multicastempfänger, Ethernet/IPv4, eindeutige Testinstanz. Start/Profil/Queries, Admin-Aus/An mit gleicher PID, Goodbye bei Aus/Shutdown, keine positiven Profilrecords bei frischen negativen Queries; Betreiber-Aus ebenfalls negativ. |
| API-PoC | Getrennter Vergleich Haukcode/Makaretu auf net10/net11; vier erfolgreiche IPv4-LAN-Läufe, Profil/Queries/Goodbye. Bibliotheksnachweis, kein historischer .NET-10-Produktbuild. |

Die vollständigen Befehle, Fehlversuche, Umgebungsgrenzen, Ergebnisbewertung und fokussierten Datensätze stehen im [Laufzeitbericht](inventory/runtime-verification.md), die Wiederholung im [LAN-README](inventory/runtime/README.md), der Kandidatenvergleich unter [PoC](inventory/poc/README.md).

Es gibt keine UI-Änderung; ein neues Layout-/Screenshotreview ist daher nicht erforderlich. Der vorhandene Adminfluss wurde am echten Produkt ausgeführt.

Nach Deaktivierung antwortet der Bestand teilweise weiter mit TTL 0. Das ist keine positive Veröffentlichung; vollständige Antwortstille wird nicht behauptet. Browser und Server liefen auf demselben Windows-Rechner über Ethernet-Multicast. Kein zweiter physischer Client, kein IPv6-Drahtnachweis und keine zusätzliche Container-/VPN-/VM-Zusage. Linux-Build/Test soll die echte PR-CI liefern; der grüne Backmerge-Lauf der Basis hatte seine Build-/Testjobs übersprungen und wird nicht als Nachweis verwendet.

Zusätzlicher lokaler Pushversuch von Root war zunächst korrekt blockiert: Die Browser-venv unter dem ursprünglichen Repository-Root wurde vom Quellscanner erfasst. Nur die eigene venv wurde nach `artifacts/bin/issue-400-browser` verlegt; der Guard bleibt unverändert. Der Push wird aus einem sauberen eigenen Veröffentlichungs-Worktree erneut geprüft.

## Eigener Veröffentlichungscheck durch Codex Root

Auf dem bereinigten Branch im sauberen Veröffentlichungs-Worktree führte der normale Pre-Push-Hook selbst `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --configuration Release --filter "Category!=E2E" --collect:"XPlat Code Coverage"` aus. Ergebnis: Exit 0, 2799 gesamt, 2798 bestanden, 0 Fehler, 1 bestehender Windows-/Unix-Dateirechte-Skip, Dauer 2 m 9 s. Auch Stub-/Razor-/Enum-Hooks bestanden. Dies ist ein zusätzlicher eigener Lauf und ersetzt nicht den oben dokumentierten vollständigen Debug-Lauf mit E2E.

[PR #422](https://github.com/martin-stromberg/VideoPlayer/pull/422) wurde als Entwurf gegen staging erstellt. Dessen tatsächliche Linux-Jobs sind noch auszuwerten; kein CI-Erfolg wird vorweggenommen.

## Tatsächliche Linux-CI

PR422, Lauf52065925243 für2dc9c967: detect-backmerge, no pending backmerge, static checks, build & test und ci gate jeweils SUCCESS, live von Root und unabhängigem Prüfer abgefragt. OS-interface-Lane ist laut tatsächlichem Workflow best-effort und lief zu diesem Zeitpunkt noch; kein Erfolg aus ihr behauptet. Nach rein dokumentarischer Archivierung wird die Pflicht-CI des endgültigen PR-Heads erneut geprüft.

