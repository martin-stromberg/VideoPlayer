# Gezielte CI-Korrektur vom 2026-12-21

Implementierungsbericht, keine unabhängige Abnahme.

Der frische strenge Debug-Rebuild auf e2b9407b reproduziert 11 Fehler: neun xUnit1051 und zwei xUnit2031, ausschließlich in ChromiumJumpListWindowsTests.cs. Der vorhandene Analyzer-Build ist der reproduzierende Regressionstest: vor Korrektur rot, danach grün; kein zusätzlicher spiegelnder Implementierungstest.

Die neun Async-Aufrufe übergeben nun explizite CancellationTokens. Reguläre Testarbeit verwendet TestContext.Current.CancellationToken. Die begrenzte Wartephase auf Profilbereinigung und das Cleanup-Manifest verwenden begründet CancellationToken.None, damit Testabbruch die Ressourcenbereinigung nicht unterbricht. Die beiden Assert.Single-Aufrufe verwenden den semantisch äquivalenten Prädikat-Overload, nach ausdrücklicher Scope-Freigabe durch die Koordination. Keine Assertion abgeschwächt, kein Launcher-/Guard-/Produktcode geändert, keine Warnung unterdrückt.

## Prüfung

- Restore erfolgreich.
- Repro: Exit 1, 127 Warnungen, 11 Fehler (9 xUnit1051 + 2 xUnit2031).
- Strenger Debug-Rebuild: Exit 0, 127 erlaubte Bestandswarnungen, 0 Fehler.
- Release-Build: Exit 0, 127 Bestandswarnungen, 0 Fehler.
- Browserfreie Schutztests: 25 bestanden, 0 fehlgeschlagen, 0 übersprungen.
- Keine echte Browserausführung oder Vollsuite in diesem Implementiererlauf; unabhängige Nachprüfung folgt.

Befehle:

```powershell
dotnet restore VideoPlayer.sln
dotnet build VideoPlayer.sln -t:Rebuild -c Debug --no-restore -p:TreatWarningsAsErrors=true '-p:WarningsNotAsErrors=NU1903%3BCS8601%3BCS8602%3BCS8603%3BCS8604%3BCS8618%3BCS8620%3BCS8629%3BCS0436%3BCS0414'
dotnet build VideoPlayer.sln -c Release --no-restore
dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build --no-restore --filter 'FullyQualifiedName~ChromiumTestLauncherTests|FullyQualifiedName~ChromiumLaunchConventionTests'
```

Vollständige Protokolle stehen im Unterordner ci-fix-logs. Keine auftragsfremden Änderungen.
