# Test-Ausgangszustand

- Zeitpunkt: 2026-12-20T19:57:03+01:00 (Europe/Berlin).
- Detached HEAD: cd5ffaab5db689db9521be308d83a305ea17d341.
- Änderungen: ausschließlich neu erzeugte untracked Bestandsaufnahmedokumentation unter diesem Feature-Verzeichnis; Produktivcode/Testcode unverändert.
- Arbeitsverzeichnis: C:/Users/Martin/AppData/Local/Temp/ci411-inventory.
- Windows 10.0.26300 win-x64; .NET SDK 11.0.101, MSBuild 18.12.4, Runtime 11.0.1.
- Suite: VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj (Projektanweisungen; CI teilt dieselbe Suite in reguläre und OsInterface-Lane).

| Befehl | Exit-Code | Erfolgreich | Fehlgeschlagen | Übersprungen | Nachweis |
|---|---:|---|---|---|---|
| `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --logger 'trx;LogFileName=baseline.trx' --results-directory docs/features/task/issue-411-fd994478831f4fc78460af18f1e4d670-playwright-chromium-jumplists/inventory/test-results` | 1 | unbekannt | unbekannt | unbekannt | `test-results/baseline.log` (Original verbleibt unversioniert im Bestandsaufnahme-Worktree; fehlgeschlagener Restore ohne Test-/Browserlauf) |

Restore scheitert an fehlender Leseberechtigung für C:/Users/Martin/AppData/Roaming/NuGet/NuGet.Config. Es wurden keine Testfälle ausgeführt und kein TRX erzeugt. Kein bestehender Testfehler nachgewiesen; über den Zustand der nicht ausgeführten Suite ist keine Aussage möglich. Chromium und Windows-Sprunglisten wurden in dieser Phase nicht ausgeführt beziehungsweise gemessen.

Bestehende relevante Klassen: die 19 Starts und ihre Initialisierung sind in [querschnitt.md](querschnitt.md) aufgelistet. ProgramScheduleConventionTests prüft direkte Methodenaufrufe per Quelltextsuche; PathBaseUrlConventionTests prüft Dateien mehrerer Sprachen; FlakyConventionTests prüft E2E/OsInterface-Zuordnung per Reflection. Eine Chromium-/Jumplist-Konventionsprüfung wurde nicht gefunden.

Nach Weisung des koordinierenden Agenten werden weitere Baseline-Chromium-Läufe vor dem Fix unterlassen, weil sie das gemeldete Anlegen unerwünschter Windows-Sprunglistendateien auslösen könnten. Der oben dokumentierte Versuch erreichte wegen des Restorefehlers keinen Browserstart. Browser-Wirkungsprüfung folgt erst nach dem Fix.
