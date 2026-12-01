# Tasks: Wöchentliche NuGet-Paketprüfung (2026-W49, Issue #396)

| # | Bereich | Aufgabe | Status | Testnachweis |
|---|---------|---------|--------|--------------|
| 1 | Paketinventur | `dotnet restore VideoPlayer.sln` ausführen (Baseline, inkl. lokalem Feed `lib/packages`) | Offen | — |
| 2 | Paketinventur | `dotnet list VideoPlayer.sln package --outdated` ausführen und Rohliste sichern | Offen | — |
| 3 | Paketinventur | `dotnet list VideoPlayer.sln package --vulnerable --include-transitive` ausführen und Befunde sichern | Offen | — |
| 4 | Paketinventur | `dotnet list VideoPlayer.sln package --deprecated` ausführen und Befunde sichern | Offen | — |
| 5 | Paketinventur | `lib/packages/` auf neuere `msTools.*`-`.nupkg` prüfen | Offen | — |
| 6 | Paketinventur | Ergebnistabelle initialisieren (alle 40 direkten Pakete + relevante transitive Befunde) | Offen | — |
| 7 | Recherche/Bewertung | Je Update-Befund Pflegestatus, Nachfolger und Breaking Changes auf nuget.org/Paket-Repo recherchieren | Offen | — |
| 8 | Recherche/Bewertung | Risikostufe je Paket nach Heuristik vergeben (niedrig/mittel/hoch) und Aktion festlegen | Offen | — |
| 9 | Recherche/Bewertung | Bei Major-Kandidaten §7-Pflichtprüfung dokumentieren (Lizenz, Release-Build, CI-Skripte) | Offen | — |
| 10 | Recherche/Bewertung | Bei transitivem Advisory-Befund Update-Pfad über direkte Referenz prüfen, sonst Pin vorsehen | Offen | — |
| 11 | Umsetzung | Freigegebene Updates in `VideoWebPlayer/VideoWebPlayer.csproj` anheben (`SkiaSharp`+`NativeAssets` versionsgleich) | Offen | — |
| 12 | Umsetzung | Freigegebene Updates in `VideoWebPlayer.Client/VideoWebPlayer.Client.csproj` anheben | Offen | — |
| 13 | Umsetzung | Freigegebene Updates in `VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` anheben (Playwright-Kompatibilität zu chromium-1255 prüfen) | Offen | — |
| 14 | Umsetzung | Freigegebene Updates in `tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj` anheben (versionsgleich zu Haupt-Testsuite) | Offen | — |
| 15 | Umsetzung | Bei Advisory-Befund ohne Update-Pfad direkten `PackageReference`-Pin auf gepatchte Version setzen | Offen | — |
| 16 | Verifikation | `dotnet restore VideoPlayer.sln` nach den Versionsanhebungen erfolgreich | Offen | — |
| 17 | Verifikation | `dotnet build VideoPlayer.sln` (Debug) fehlerfrei | Offen | — |
| 18 | Verifikation | `dotnet build VideoPlayer.sln -c Release` fehlerfrei | Offen | — |
| 19 | Verifikation | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` ausführen und gegen Baseline abgleichen (nur bekannter Kalender-Fehlschlag) | Offen | — |
| 20 | Verifikation | `dotnet test tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj` ausführen (6/6) | Offen | — |
| 21 | Verifikation | Erneuter `dotnet list package --vulnerable --include-transitive`-Lauf; verbleibende Befunde dokumentieren | Offen | — |
| 22 | Verifikation | Bei paketbedingtem Fehlschlag betroffenes Paket zurückstufen und in Ergebnistabelle vermerken | Offen | — |
| 23 | Dokumentation | Ergebnistabelle vervollständigen (Versionen, Update-Typ, Security, Pflegestatus, Risikostufe, Aktion je Paket) | Offen | — |
| 24 | Dokumentation | Risikoreiche/aufgeschobene Empfehlungen mit Begründung und empfohlenem Vorgehen dokumentieren | Offen | — |
| 25 | Abschluss | PR auf Task-Branch mit Ergebnistabelle im Body erstellen; Commit-Messages deutsch mit `Closes #396` | Offen | — |
| 26 | Abschluss | Folge-Issue(s) für risikoreiche Empfehlungen per `gh issue create` anlegen (gemäß Kriterium Offener Punkt 3) | Offen | — |
| 27 | Abschluss | PR-Checks mit Fail-fast überwachen (`gh pr checks --watch --fail-fast`); bei `fail` sofort `gh run view --job <id> --log-failed` | Offen | — |
