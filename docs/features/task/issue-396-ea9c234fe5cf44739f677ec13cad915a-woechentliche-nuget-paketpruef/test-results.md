# Test-Ergebnisse

**Laufzeitpunkt:** 2026-12-01, ca. 04:05–04:20 Uhr +01:00 (CET)
**Branch:** `task/issue-396-ea9c234fe5cf44739f677ec13cad915a-woechentliche-nuget-paketpruef` @ `12a1b4b`
**Umgebung:** Windows (Git Bash), `DESKTOP-CM8OBSG`, SDK 11.0.100, Testlaufzeit .NET 10.0.15
**Konfiguration:** Release (entspricht Baseline `inventory/tests.md` und pre-push-Hook; ein ungefilterter Debug-Lauf erzeugt bekannte E2E-Artefakt-Fehlschläge via 404 auf `/_framework/…`, siehe `ergebnis.md` „Testabgleich")

## Ergebnis

**Status:** Keine Fehler

Hinweis: Genau ein Fehlschlag trat auf — der dokumentierte, kalenderabhängige
**preexisting** Fehlschlag `GetGenreMaterialOptions_OutOfSeasonGenre_ListedWithWindowLabel`
(schlägt nur 01.12.–26.12. fehl; Baseline-Nachweis in `inventory/tests.md` und
`inventory/test-results/test-results-inventory-baseline.trx`). Er ist identisch
zur Baseline, nicht paketbedingt und zählt gemäß Auftrag/Baseline nicht als
neuer Fehler. Kein weiterer Test schlug fehl; kein Test wurde deaktiviert oder
abgeschwächt.

## Fehlgeschlagene Tests

Keine neuen Fehlschläge. Der einzige Fehlschlag des Laufs ist der dokumentierte
preexisting Kalender-Fehlschlag:

### ProgramRuleServiceTests_GenreMaterial (preexisting, Baseline-konform)

- **VideoWebPlayer.Tests.ProgramRuleServiceTests_GenreMaterial.GetGenreMaterialOptions_OutOfSeasonGenre_ListedWithWindowLabel** — `Assert.Equal`: erwartet `"Weihnachten (01.12.–26.12.)"` an Index 1, tatsächlich `"Weihnachten"` (`ProgramRuleServiceTests_GenreMaterial.cs:238`). Kalenderabhängig: das Test-Genre ist am 2026-12-01 *in* Saison, der Test erwartet „out of season". Preexisting laut `inventory/tests.md` (schlug bereits vor den Paket-Updates fehl, TRX-Nachweis `inventory/test-results/test-results-inventory-baseline.trx`). Wird in diesem Lauf nicht behoben (Scope-Ausschluss 6; Folge-Issue empfohlen, siehe `ergebnis.md` §6).

## Testläufe und Nachweise

| Lauf | Befehl | Ergebnis | Nachweis |
|------|--------|----------|----------|
| Restore | `dotnet restore VideoPlayer.sln` | fehlerfrei | Konsolenausgabe |
| Build Debug | `dotnet build VideoPlayer.sln --no-restore` | **0 Fehler**, 139 Warnungen (Baseline-konform: bekannte CS86xx/BL0008) | `test-results/build-debug.log` |
| Build Release | `dotnet build VideoPlayer.sln --no-restore -c Release` | **0 Fehler** | `test-results/build-release.log` |
| Volle Testsuite (ungefiltert, beide Lanes inkl. Playwright-E2E) | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --collect:"XPlat Code Coverage" --logger trx` | **3011 gesamt: 3008 bestanden, 1 fehlgeschlagen (preexisting Kalender-Test), 2 übersprungen** — 7,8 min | `test-results/test-results-full-release.trx`, `test-results/test-run-full-release.log` |
| Tool-Testsuite | `dotnet test tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj -c Release` | **6/6 bestanden** | `test-results/test-results-markdownlinkcheck.trx` |
| Vulnerability-Scan | `dotnet list VideoPlayer.sln package --vulnerable --include-transitive` | **keine anfälligen Pakete** in allen 6 Projekten | `test-results/vulnerability-scan.log` |

**Übersprungen (plattformbedingt, identisch zur Baseline):**

- `DevicePlaylistE2ETests_Playback.PairedDevice_ReportsProgressForMovieWithoutCollection_ContinueWatchingListStillLoads` — E2E-Skip (Test-Infrastruktur-Bedingung)
- `FfmpegToolDownloadServiceTests_Install.Run_OnUnix_SetsExecutableBit` — Unix-only-Assertion, unter Windows erwartbar übersprungen

**Baseline-Abgleich (`inventory/tests.md`):** reguläre Lane 2577/2578 + 1 Kalender-Fehlschlag; OS-Lane 431/433 + 2 Skips → ungefiltert 3011 Tests, Erwartung exakt 1 preexisting Fehlschlag + 2 Skips. **Getroffen: exakt dieser eine Fehlschlag, exakt diese zwei Skips.** Kein paketbedingter Fehlschlag, keine Flake-Wiederholung nötig (kein einmaliger Ausfall aufgetreten).

## E2E-Abdeckung

| Szenario | Test / Testklasse | Ergebnis |
|----------|-------------------|----------|
| Paketprüflauf (kein UI-/Nutzerfluss; Wirkung = geänderte `Version`-Attribute + PR) | Keine neuen E2E-Tests gefordert (Begründung `plan.md` §E2E-Tests und `plan-check.md` §E2E-Abdeckung: kein über UI/Nutzeraktion erreichbarer Ablauf, kein neuer Benutzerfluss). Die bestehende Playwright-E2E-Lane lief regressionsprüfend im ungefilterten Lauf mit. | Nicht erforderlich (begründet); bestehende E2E-Lane bestanden |

## Reale End-to-End-Abnahme

Die Anforderung ist ein Wartungslauf ohne fachliche Funktionsänderung — Auslöser
ist ein automatisiertes Issue, Wirkung sind drei `Version`-Attribute in
`VideoWebPlayer.csproj`. Es gibt kein neues Akzeptanzszenario mit UI-/CLI-Fluss.
Die reale Abnahme besteht hier in der tatsächlich ausgeführten Verifikation der
Anwendung mit den aktualisierten Paketen:

| Szenario | Durchgeführt über | Ergebnis |
|----------|-------------------|----------|
| Happy Path (Akzeptanzszenario 1 aus `plan.md`): Restore → Build Debug+Release → volle Testsuite → Vulnerability-Re-Scan | Real ausgeführte Kommandos auf dem Task-Branch (s. Tabelle oben) | **Bestanden** — 0 Build-Fehler in beiden Konfigurationen, Testsuite Baseline-konform, kein Advisory-Befund |
| Reale Anwendung unter aktualisierten Paketen (SharpCompress 0.50.12, SkiaSharp-Paar 4.158.0) | Die ungefilterte Testsuite startet die reale Anwendung: Playwright-E2E-Lane fährt Kestrel-Host + WASM-Client + SQLite hoch und steuert einen echten Chromium-Browser (u. a. Backup-Upload/-Restore → SharpCompress-Archivpfade; Cover-/Poster-/Hintergrund-Generierung → SkiaSharp-Bildpfade, ~20 Verwendungsstellen). Kein Mock, keine Simulation. | **Bestanden** — alle E2E-Tests inkl. der Paketpfade grün; 404-Artefakt aus dem Debug-Lauf tritt in Release nicht auf |

## Sichtprüfung der Abnahme-Screenshots

**Status:** Nicht erforderlich

Begründung: nicht anwendbar — der Lauf enthält keine UI-Änderung und es wurden
keine Abnahme-Screenshots erzeugt (Wartungslauf; die Playwright-E2E-Tests
erstellen keine persistenten Abnahme-Screenshots). Es gibt keine sichtbare
Wirkung, die per Screenshot nachzuweisen wäre.

## Zusammenfassung

- Gesamt: 3017 (3011 `VideoWebPlayer.Tests` + 6 `MarkdownLinkCheck.Tests`)
- Bestanden: 3014 (3008 + 6)
- Fehlgeschlagen: 1 (ausschließlich dokumentierter preexisting Kalender-Fehlschlag — keine neuen Fehlschläge)
- Übersprungen: 2 (plattformbedingt, Baseline-identisch)

## Testabdeckung

**Abdeckung:** 96,78 % Zeilen (171.852 / 177.561), 71,23 % Branches — gemessen via `coverlet.collector` / „XPlat Code Coverage" auf dem ungefilterten Release-Lauf; Rohdaten `test-results/c70da853-e314-4034-8785-e8e96b588ecc/coverage.cobertura.xml` (auch unter `test-results/Martin_DESKTOP-CM8OBSG_2026-12-01_04_11_51/In/DESKTOP-CM8OBSG/`).

**Hinweis zur Messung:** `MarkdownLinkCheck.Tests` referenziert keinen Coverage-Collector („XPlat Code Coverage" wurde dort nicht gefunden) — die 6 Tool-Tests liefen ohne Coverage, Abdeckungsdaten stammen aus `VideoWebPlayer.Tests` (identisch zur CI-Nutzung in `staging-ci.yml`/`pr-staging-ci.yml`).

Dateien unter 80 % Abdeckung (Quelle: Coverage-Daten, aggregiert je Datei): **187 von 626 Dateien**. Dominiert von preexisting-Lücken: ASP.NET-Identity-Scaffold-Seiten (`Components/Account/**`), Sample-Seiten (`Samples/Counter|Weather|Auth.razor`), DTOs sowie plattformspezifischem Code. Vollständige Liste in der Cobertura-XML; die Dateien mit 0 % Abdeckung:

| Datei | Abdeckung |
|-------|-----------|
| `VideoWebPlayer.Client/Models/DtoRecentEntry.cs` | 0 % |
| `VideoWebPlayer.Client/Models/ImpersonateRequest.cs` | 0 % |
| `VideoWebPlayer/Components/Account/IdentityNoOpEmailSender.cs` | 0 % |
| `VideoWebPlayer/Components/Account/Pages/**` (ConfirmEmail, ConfirmEmailChange, ExternalLogin, ForgotPassword, LoginWith2fa, LoginWithRecoveryCode, RegisterConfirmation, ResendEmailConfirmation, ResetPassword u. a.) | 0 % |
| `VideoWebPlayer/Components/Account/Pages/Manage/**` (ChangePassword, DeletePersonalData, Disable2fa, Email, EnableAuthenticator, ExternalLogins, GenerateRecoveryCodes, Index, PersonalData, ResetAuthenticator, SetPassword, TwoFactorAuthentication) | 0 % |
| `VideoWebPlayer/Components/Account/Shared/{RedirectToLogin,ShowRecoveryCodes}.razor` | 0 % |
| `VideoWebPlayer/Components/Pages/Actors/{ActorDetails,Actors}.razor` | 0 % |
| `VideoWebPlayer/Components/Pages/Admin/UserManagement.razor` | 0 % |
| `VideoWebPlayer/Components/Pages/Errors/Error.razor` | 0 % |
| `VideoWebPlayer/Components/Pages/Samples/{Auth,Counter,Weather}.razor` | 0 % |
| `VideoWebPlayer/Controllers/Attributes/ConnectionCheckAttribute.cs` | 0 % |
| `VideoWebPlayer/Hubs/MediaUpdateHub.cs` | 0 % |
| `VideoWebPlayer/Services/SftpStreamWrapper.cs` | 0 % |
| `VideoWebPlayer/Utils/LocalNetworkHelper.cs` | 0 % |

(37 Dateien mit 0 %; weitere 150 Dateien zwischen >0 % und <80 % — sämtlich preexisting, keine durch diesen Lauf neu hinzugekommen.)

## Fehlende Tests

Quelle: `Coverage-Daten`

Die 0-%-Dateien oben (u. a. Identity-Scaffold-Seiten, Sample-Seiten,
`SftpStreamWrapper`, `LocalNetworkHelper`, `MediaUpdateHub`,
`ConnectionCheckAttribute`, einzelne Client-DTOs) haben keine Testabdeckung —
alle preexisting. **Durch diesen Wartungslauf wurde keine Quelldatei geändert
oder neu angelegt** (Diff: nur drei `Version`-Attribute in
`VideoWebPlayer/VideoWebPlayer.csproj`); es sind keine neuen ungetesteten
Dateien entstanden. Neue Tests sind für diesen Lauf nicht vorgesehen
(`plan.md` §Tests: „Keine — Verifikation über die bestehende volle Testsuite").
