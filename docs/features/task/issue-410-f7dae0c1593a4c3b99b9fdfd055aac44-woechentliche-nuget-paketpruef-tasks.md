# Tasks: Wöchentliche NuGet-Paketprüfung (Issue #410)

| # | Bereich | Aufgabe | Status | Testnachweis |
|---|---------|---------|--------|--------------|
| 1 | Ausgangsnachweis | `dotnet restore` und Ausgangs-Vulnerability-Scan (`--vulnerable --include-transitive`) auf dem unveränderten Prüfstand ausführen, Log als Vorher-Nachweis ablegen | Offen | — |
| 2 | Paketupdates (Security) | Microsoft-Zugpaket 10.0.15 → 10.0.16 in `VideoWebPlayer.csproj` (6 Referenzen), `VideoWebPlayer.Client.csproj` (3 Referenzen) und `VideoWebPlayer.Tests.csproj` (4 Referenzen) anheben, eigener Commit mit Security-Bezug | Offen | — |
| 3 | Paketupdates (Security) | Vulnerability-Scan nach dem Zugpaket ausführen; falls `Microsoft.Bcl.Cryptography` oder `Microsoft.Extensions.Validation` weiterhin ≤ 10.0.15 transitiv auflösen, direkte Referenz 10.0.16 als Transitive-Pin im betroffenen Projekt ergänzen und Scan wiederholen | Offen | — |
| 4 | Paketupdates (Third-Party) | Release-Notes-/Breaking-Change-Auswertung für `Serilog.Sinks.Console` 6.1.1 → 6.1.2 mit konkreter Quelle (URL/Versionsbereich) festhalten, dann anheben | Offen | — |
| 5 | Paketupdates (Third-Party) | Release-Notes-/Breaking-Change-Auswertung für `System.IdentityModel.Tokens.Jwt` 8.23.0 → 8.25.0 mit konkreter Quelle festhalten, dann anheben | Offen | — |
| 6 | Paketupdates (Third-Party) | Release-Notes-/Breaking-Change-Auswertung für `QRCoder` 1.9.0 → 1.10.0 mit konkreter Quelle festhalten, dann anheben | Offen | — |
| 7 | Paketupdates (Testinfrastruktur) | Release-Notes-/Breaking-Change-Auswertung für `Microsoft.NET.Test.Sdk` 18.12.0 → 18.13.0 mit konkreter Quelle festhalten, dann in beiden Testprojekten versionsgleich anheben | Offen | — |
| 8 | Paketupdates (Testinfrastruktur) | Release-Notes-/Breaking-Change-Auswertung für `Microsoft.Playwright` 1.65.1 → 1.66.1 mit konkreter Quelle festhalten, dann anheben (bei struktureller Nicht-Ausführbarkeit der OS-/E2E-Lane oder update-bedingten reproduzierbaren Fehlschlägen: Update entfernen und zurückstellen) | Offen | — |
| 9 | Paketupdates (Third-Party) | Release-Notes-/Breaking-Change-Auswertung für das `SkiaSharp`-Paar mit konkreter Quelle festhalten; `SkiaSharp`-Paar (`SkiaSharp` + `SkiaSharp.NativeAssets.Linux.NoDependencies`) 4.158.0 → 4.159.0 in einem eigenen Commit anheben, inkl. Release-Build-Verifikation; bei Bruch nur diesen Commit revertieren und als zurückgestellt dokumentieren | Offen | — |
| 10 | Verifikation | `dotnet build VideoPlayer.sln` in Debug fehlerfrei ausführen | Offen | — |
| 11 | Verifikation | `dotnet build VideoPlayer.sln` in Release fehlerfrei ausführen | Offen | — |
| 12 | Verifikation | Vollen ungefilterten Lauf `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` vollständig durchlaufen lassen (kein Abbruch); einzelne E2E-/OS-Fehlschläge je mindestens zweimal gezielt wiederholen, als Flake oder reproduzierbaren Befund klassifizieren, preexisting-Bewertung im Zweifel per Gegenprobe auf Baseline-Commit `59dee0a`; Ergebnisse ehrlich dokumentieren; kein Test deaktivieren oder abschwächen; bei struktureller Nicht-Ausführbarkeit der OS-/E2E-Lane als Blocker dokumentieren und Playwright-Update zurückstellen | Offen | — |
| 13 | Verifikation | `dotnet test tools/MarkdownLinkCheck.Tests` grün ausführen | Offen | — |
| 14 | Verifikation | Erneuten Vulnerability-Scan als Null-Befund-Nachweis sowie Deprecated-Scan ausführen | Offen | — |
| 15 | Verifikation | `dotnet format --verify-no-changes` unverändert sauber prüfen | Offen | — |
| 16 | Verifikation | Prüfen, dass `ApplicationDbContextModelSnapshot.cs` und die 87 Migrationen unverändert bleiben (keine neue Migration, keine Snapshot-Änderung) | Offen | — |
| 17 | Dokumentation | `changes.log`-Eintrag nach etabliertem Duktus erstellen; Release-Notes-Konvention beachten (kein nutzerrelevanter Eintrag) | Offen | — |
| 18 | Dokumentation | PR gegen `staging` erstellen: Body-Tabelle (Paket/alt/neu/Grund/Risiko/Quelle/Teststatus) mit je Paket konkreter Release-Notes-Quelle samt Versionsbereich, Tabelle der zurückgestellten Empfehlungen mit Grund, Security-Relevanz und nächstem Schritt je Eintrag, `Closes #410` im Body | Offen | — |
| 19 | Verifikation | PR-Checks mit Fail-fast-Überwachung verfolgen; Ergebnis des nicht-blockierenden OS-Lane-CI-Laufs (`Category=OsInterface`) auswerten: Fehlschläge einzeln als Flake/Befund bewerten, Bewertung im PR dokumentieren (auch bei Grün); bei update-bedingten reproduzierbaren Befunden Playwright-Commit revertieren und zurückstellen | Offen | — |
