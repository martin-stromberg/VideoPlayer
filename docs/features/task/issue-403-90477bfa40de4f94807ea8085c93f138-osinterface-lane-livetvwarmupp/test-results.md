# Test-Ergebnisse

## Ergebnis

**Status:** Keine Fehler

Unabhängige Prüfung am 2026-12-27 durch Codex Ersatzprüfer, exklusiver Worktree `C:/Users/Martin/AppData/Local/Temp/issue403-tests`, Stand `cf66bc33`, Vergleichsbasis `cdc5b422`. Der ursprüngliche unabhängige Prüflauf endete am Nutzungslimit ohne Abschlussbericht. Dessen fertige Build-/Gesamtsuite-/Markdown-Artefakte wurden hier selbst geprüft; ihre Befehle wurden nicht erneut ausgeführt. Fokus, Schutzmutationen, Wiederherstellungsbuild, Grünlauf und Trait-Discovery wurden im Ersatzlauf selbst ausgeführt. Der Implementierungsbericht allein trägt keine Erfolgsaussage.

## Zusammenfassung

- Vollständige Hauptsuite (übernommene Ausführung, TRX/Log selbst geprüft): Gesamt 3111, bestanden 3109, fehlgeschlagen 0, übersprungen 2.
- Eigener Fokus: Gesamt 96, bestanden 96, fehlgeschlagen 0, übersprungen 0; Exit 0.
- Eigener Grünlauf nach Mutation/Rücknahme: Gesamt 45, bestanden 45, fehlgeschlagen 0, übersprungen 0; Exit 0.
- Eigene Schutzmutationen: Gesamt 5, bestanden 0, erwartete Fehler 5, übersprungen 0; Test-Exit 1. Keine verbliebenen Quelländerungen.
- Markdown-Prüfsuite (übernommene Ausführung, Artefakte selbst geprüft): Gesamt 6, bestanden 6, fehlgeschlagen 0, übersprungen 0.

Die zwei Skips der Hauptsuite sind unverändert: `DevicePlaylistE2ETests_Playback.PairedDevice_ReportsProgressForMovieWithoutCollection_ContinueWatchingListStillLoads` dokumentiert einen bestehenden Continue-Watching-500-Befund; `FfmpegToolDownloadServiceTests_Install.Run_OnUnix_SetsExecutableBit` ist unter Windows nicht anwendbar. Die Gründe wurden in TRX und Quellcode geprüft. Sie zählen nicht als bestandene Tests. Kein neuer Test wurde deaktiviert oder abgeschwächt. Im eigenen Fokus trat kein Flake auf; individuelle Retryläufe waren nicht erforderlich. Logs enthalten Hinweise auf beim Cleanup gesperrte temporäre SQLite-Dateien, ohne Testfehler; es wird kein fehlerfreies Cleanup behauptet.

## E2E-Abdeckung

| Szenario aus plan.md | Selbst ausgeführter Nachweis | Ergebnis |
|---|---|---|
| Fehlende produktive Playlist, Seed/Login, authentifizierte Standby-Playlist/Segment und vollständiges Fehlerfenster | `LiveTv_Warmup_PlaysStandbyWithoutErrorHint`, Fokus 20,454 s; 200/Auth/DOM- und abschließende Response-Assertions | Bestanden |
| Tatsächlicher Standby-404 vor erster 200, nach 200 und während letzter Hint-Prüfung | Drei `Warmup_Standby404*_IsRejected` mit Chromium-fetch/Route-404 im echten Warmup-Pfad | Bestanden |
| Bereits zugelassener Callback bei Abschluss; Abmeldung bei Assertion/Timeout/Cancellation | Alle sieben `SynchronizedEventBufferTests`, einschließlich drei Fehlerarten | Bestanden |
| Admin On-Air → Off-Air, Stream-404, Guide-200 und geladenes Ersatzbild | `Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage`, Fokus 6,314 s | Bestanden |
| Wiederaufnahme Off-Air → On-Air | `Admin_TogglesBackOnAir_StreamAndPlayerResume`, Fokus 21,951 s | Bestanden |
| Verzögertes/defektes Bild sowie isoliertes complete=false bei positiver Breite | `OffAirImage_IncompleteOrBroken_IsNotAccepted`, Fokus 14,918 s | Bestanden |
| Vorhandene Playlistbilder und Diagnosepfade sämtlicher migrierter Klassen | Alle elf geänderten Browserklassen vollständig im Fokus: 61 Tests | Bestanden |
| Lane-/Launcher-Konventionen | Fokus enthält Flaky-Metatests und sämtliche per `Chromium` gefundenen Tests; gezielter Grünlauf enthält beide Launcher-Konventionsklassen | Bestanden |

Die elf Klassen im Fokus umfassen BackupUpload 12, LiveTV 7, MediaSourceDelete 1, HiddenInMenu 4, LocalDirectory 4, SourceSwitch 1, PlaylistDetail 17, ProgramSettings 4, TvSenderOnAir 3, UnlockedSource 1 und UpdatesPage 7. Hinzu kommen 7 Puffer-, 2 Flaky- und 26 Chromium-Tests = 96. Jede Browserklasse hatte im Fokus Mindestdauern über 3 Sekunden, die neuen Browserregressionen erzwingen ausdrücklich einen verfügbaren Browser. Der Prozessnachweis `resume-owned-browser-processes.json` verfolgt testhost 47304 → VideoWebPlayer.Tests 60732 → Playwright Node 6120 → Chromium headless shell 37504 mit Nachkommen im eigenen Worktree. Erfolgreiche Setup-Returns werden nicht als Browsernachweis benutzt.

Die drei im Plan verlangten fokussierten Primärläufe des Implementierers wurden zusätzlich selbst anhand der Original-TRX geprüft: jeweils 61 gesamt/61 bestanden/0 Fehler/0 Skips; lokale unveränderte Kopien `implementation-focused-1.trx` bis `-3.trx`. Diese Ausführung ist übernommen und keine eigene dreifache Wiederholung. Der Ersatzprüfer führte zusätzlich den vollständigen 96er-Fokus und den 45er-Grünlauf aus.

## Reale End-to-End-Abnahme

Reale Abnahme außerhalb des Test-Frameworks: Nicht erforderlich für den abgegrenzten Änderungsumfang aus Testcode und Testwartungsdokumentation; keine Produkt-UI, CLI, produktive Integration oder Persistenz wurde geändert. Die bestehenden Browserflüsse wurden dennoch gegen die durch die Fixtures tatsächlich gestartete Anwendung mit Chromium selbst ausgeführt und oben belegt. Das ist ein realer Browser-/HTTP-Lauf innerhalb des Test-Harness, keine behauptete zusätzliche manuelle Produktabnahme außerhalb des Frameworks.

## Sichtprüfung der Abnahme-Screenshots

**Status:** Nicht erforderlich

Keine Produkt-UI oder Darstellung geändert; keine neuen Benutzerflüsse, Dialoge oder Layouts. Keine Screenshots erzeugt oder als geprüft ausgegeben. Vorhandene fachliche Browserflüsse wurden ausgeführt; ein Usability-/Geometrie-Review wäre für diese reine Testkorrektur nicht einschlägig.

## Schutzmutationen und Gegenbeispiele

Das bereits vorbereitete, zuvor unbenutzte `TestResults/acceptance403/mutate.ps1` wurde vollständig gelesen und danach selbst ausgeführt. Es mutiert vier Schutzstellen gemeinsam, baut zuerst die komplette Solution und stellt alle drei betroffenen Quelldateien im `finally` aus den vorab gelesenen Originalbytes wieder her. Die fünf Tests üben verschiedene Schutzpfade aus; die tatsächlich unterschiedlichen Fehlermeldungen wurden in `mutations.trx` geprüft.

| Mutation | Erwarteter und tatsächlich beobachteter Fehler |
|---|---|
| Snapshot liefert Live-Liste statt gesperrter Arraykopie | `Capture_ResponseArrivesDuringAssertion...`: `InvalidOperationException: Collection was modified` in der Assertion |
| `CompleteAsync` wartet nicht auf laufende Aufnahme | `Complete_AdmittedCallbackStillRunning...`: `Assert.False` entdeckt bereits abgeschlossenen Completion-Task |
| Nur finalen Standby-404-Ausschluss entfernen | Beide späten Browser-404-Regressionen: erwartete XunitException fehlt (`Actual: null`); echte 404 waren eingetroffen |
| Nur `img.complete &&` entfernen | Bildregression: erwarteter Timeout bleibt aus (`No exception was thrown`) |

Mutation kompilierte mit 0 Fehlern/0 Warnungen, Test-Exit 1, genau 5 Fehler; Skript meldete `RESTORED_BYTES=True`. Anschließend war `git diff --exit-code -- VideoWebPlayer.Tests` erfolgreich, der Solutionbuild erneut grün und alle 45 Regressionen/Browser-/Konventionsprüfungen bestanden. Kein Mutant und keine Testkorrektur wurde dauerhaft belassen.

## Ausführungsnachweise

Alle relativen Artefaktpfade in diesem Abschnitt liegen im ignorierten Verzeichnis `TestResults/acceptance403/` dieses Prüf-Worktrees. Sie sind lokale Laufartefakte und kein zugesichertes CI-Archiv.

| Behauptung | Selbst ausgeführter Befehl oder selbst geprüftes Artefakt | Ergebnis / Grenze |
|---|---|---|
| Debug-/Release-Build des ursprünglichen Prüflaufs | `build-debug.log`, `build-release.log`, jeweils Schlusszusammenfassung selbst gelesen | Jeweils 0 Fehler/127 Warnungen; erfolgreiche Ausführung übernommen, ursprünglicher Shell-Exit nicht separat erhalten |
| Volle Hauptsuite mit Coverage | `full.trx`, `full.log`, `browser-processes.json`, Cobertura-XML | 3111/3109 bestanden/2 Skips/0 Fehler; TRX und Log erfolgreich; Ausführung übernommen, kein nachträglich erfundener Shell-Exit |
| Markdown-Suite | `markdown.trx`, `markdown.log` | 6/6 erfolgreich; Ausführung übernommen |
| Eigener vorausgehender Solutionbuild | `dotnet build VideoPlayer.sln --no-restore`, `resume-build.log` | Exit 0, 0 Fehler/0 Warnungen |
| Eigener vollständiger Fokus | Befehl unten; `resume-focus.trx`, `resume-focus.log` | Exit 0; 96/96, 0 Skips |
| Tatsächlicher Browserlauf | `Get-CimInstance Win32_Process`, aus Worktree-Prozessen ermittelte Nachkommen; `resume-owned-browser-processes.json` | Eigene Testhost-/Playwright-/Chromium-Prozesskette; TRX enthält ausgeführte UI-/Netzwerkassertions |
| Eigene Schutzmutationen | `& ./TestResults/acceptance403/mutate.ps1`; `mutation-build.log`, `mutations.trx`, `mutations.log` | Mutationbuild 0; Test-Exit 1 mit 5 erwarteten Fehlern, bytegenau zurückgenommen |
| Wiederherstellung und erneuter Solutionbuild | `git diff --exit-code -- VideoWebPlayer.Tests`; `dotnet build VideoPlayer.sln --no-restore`; `restored-build.log` | Beide Exit 0; Build 0 Fehler/0 Warnungen |
| Eigener abschließender Grünlauf | Befehl unten; `resume-restored.trx`, `resume-restored.log` | Exit 0, 45/45, 0 Skips |
| Eigene Trait-Discovery | Befehl unten; `resume-discovery.log` | Exit 0, genau der geforderte Warmup als OsInterface UND Flaky |

Die originale Shell-Schreibweise der übernommenen Build-/Full-/Markdown-Befehle ist nicht vollständig erhalten und wird deshalb nicht erfunden. Der im Prozessartefakt vorhandene tatsächliche VSTest-Aufruf belegt die Haupt-Testassembly, `console;verbosity=normal`, `trx;LogFileName=full.trx` und `--collect:"XPlat Code Coverage"`. Die selbst geprüften Artefakte belegen die fertige Ausführung. Alle eigenen Testläufe hatten einen zuvor erfolgreichen Build der gesamten Solution; während der jeweiligen Tests wurden keine Quellen verändert.

Exakte eigene zentrale Befehle (jeweils im oben genannten exklusiven Worktree):

```powershell
$focus='FullyQualifiedName~LiveTvE2ETests|FullyQualifiedName~PlaylistDetailE2ETests|FullyQualifiedName~MediaSourceSwitchE2ETests|FullyQualifiedName~UnlockedSourceE2ETests|FullyQualifiedName~ProgramSettingsE2ETests|FullyQualifiedName~UpdatesPageE2ETests|FullyQualifiedName~MediaSourceLocalDirectoryE2ETests|FullyQualifiedName~MediaSourceDeleteE2ETests|FullyQualifiedName~MediaSourceHiddenInMenuE2ETests|FullyQualifiedName~BackupUploadE2ETests|FullyQualifiedName~TvSenderOnAirE2ETests|FullyQualifiedName~SynchronizedEventBufferTests|FullyQualifiedName~FlakyConventionTests|FullyQualifiedName~Chromium'
dotnet build VideoPlayer.sln --no-restore
dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build --no-restore --filter $focus --logger 'console;verbosity=normal' --logger 'trx;LogFileName=resume-focus.trx' --results-directory TestResults/acceptance403
& ./TestResults/acceptance403/mutate.ps1
git diff --exit-code -- VideoWebPlayer.Tests
dotnet build VideoPlayer.sln --no-restore
$green='FullyQualifiedName~SynchronizedEventBufferTests|FullyQualifiedName~LiveTvE2ETests|FullyQualifiedName~TvSenderOnAirE2ETests|FullyQualifiedName~PlaylistDetail_DisplaysImageForEachEntry|FullyQualifiedName~FlakyConventionTests|FullyQualifiedName~ChromiumTestLauncherTests|FullyQualifiedName~ChromiumLaunchConventionTests'
dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build --no-restore --filter $green --logger 'console;verbosity=normal' --logger 'trx;LogFileName=resume-restored.trx' --results-directory TestResults/acceptance403
dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build --no-restore --list-tests --filter 'Category=OsInterface&Category=Flaky&FullyQualifiedName~LiveTvE2ETests'
```

Das Mutationsskript führt nach seinem Solutionbuild exakt diesen Testfilter aus:

```powershell
dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build --no-restore --filter 'FullyQualifiedName~Complete_AdmittedCallbackStillRunning|FullyQualifiedName~Capture_ResponseArrivesDuringAssertion|FullyQualifiedName~Warmup_Standby404After200|FullyQualifiedName~Warmup_Standby404DuringFinalHintCheck|FullyQualifiedName~OffAirImage_IncompleteOrBroken' --logger 'console;verbosity=normal' --logger 'trx;LogFileName=mutations.trx' --results-directory TestResults/acceptance403
```

## Testabdeckung

**Abdeckung:** 96,11 % Zeilen und 71,44 % Branches laut selbst geprüftem Root des übernommenen Reports `030109aa-f432-4d08-b181-615b7983bd35/coverage.cobertura.xml` (176948/184105 Zeilen, 8619/12063 Branches). Diese gewichteten Instrumentierungswerte enthalten mehrere Klassen/Assemblypfade; sie sind keine Aussage zur Abdeckung des geänderten Testcodes. Dafür liegen die ausgeführten Regressionen und Schutzmutationen vor.

Die eigene Auswertung gruppiert Klassen nach Dateiname und Zeilennummer und nimmt bei Mehrfachinstrumentierung die maximale Trefferzahl je Zeile. Generierte `.g.cs`/`.generated.cs` und `obj`-Dateien werden ausgeschlossen. Ergebnis: 627 Dateien, 184 unter 80 %, darunter 30 Dateien mit 0 %. Vollständige Dateitabelle im lokalen Artefakt `coverage-files.csv`; nachfolgend ausschließlich die Dateien unter 80 %.

| Datei | Zeilenabdeckung |
|---|---:|
| `VideoWebPlayer.Client/Models/DtoRecentEntry.cs` | 0.0 % |
| `VideoWebPlayer.Client/Models/DtoSource.cs` | 75.0 % |
| `VideoWebPlayer.Client/Models/ImpersonateRequest.cs` | 0.0 % |
| `VideoWebPlayer.Client/VideoWebPlayerClient.cs` | 72.38 % |
| `VideoWebPlayer/Components/Account/IdentityComponentsEndpointRouteBuilderExtensions.cs` | 69.12 % |
| `VideoWebPlayer/Components/Account/IdentityNoOpEmailSender.cs` | 0.0 % |
| `VideoWebPlayer/Components/Account/IdentityRedirectManager.cs` | 60.47 % |
| `VideoWebPlayer/Components/Account/IdentityUserAccessor.cs` | 66.67 % |
| `VideoWebPlayer/Components/Account/Pages/ConfirmEmail.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Pages/ConfirmEmailChange.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Pages/ExternalLogin.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Pages/ForgotPassword.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Pages/Login.razor` | 50.0 % |
| `VideoWebPlayer/Components/Account/Pages/LoginWith2fa.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Pages/LoginWithRecoveryCode.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Pages/Manage/ChangePassword.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Pages/Manage/DeletePersonalData.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Pages/Manage/Disable2fa.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Pages/Manage/Email.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Pages/Manage/EnableAuthenticator.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Pages/Manage/ExternalLogins.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Pages/Manage/GenerateRecoveryCodes.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Pages/Manage/Index.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Pages/Manage/PersonalData.razor` | 71.43 % |
| `VideoWebPlayer/Components/Account/Pages/Manage/ResetAuthenticator.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Pages/Manage/SetPassword.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Pages/Manage/TwoFactorAuthentication.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Pages/RegisterConfirmation.razor` | 67.86 % |
| `VideoWebPlayer/Components/Account/Pages/ResendEmailConfirmation.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Pages/ResetPassword.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Pages/Shared/LoginForm.razor` | 46.15 % |
| `VideoWebPlayer/Components/Account/Shared/AccountLayout.razor` | 61.54 % |
| `VideoWebPlayer/Components/Account/Shared/RedirectToLogin.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Shared/ShowRecoveryCodes.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Shared/StatusMessage.razor` | 52.94 % |
| `VideoWebPlayer/Components/Layout/NavMenu.razor` | 77.53 % |
| `VideoWebPlayer/Components/Pages/Actors/ActorDetails.razor` | 3.57 % |
| `VideoWebPlayer/Components/Pages/Actors/Actors.razor` | 0.78 % |
| `VideoWebPlayer/Components/Pages/Admin/Backups.razor` | 68.14 % |
| `VideoWebPlayer/Components/Pages/Admin/GenreAdmin.razor` | 63.8 % |
| `VideoWebPlayer/Components/Pages/Admin/MediaSources/MediaSourceAdmin.razor` | 75.81 % |
| `VideoWebPlayer/Components/Pages/Admin/MediaSources/MediaSourceAdminDetails.razor` | 61.18 % |
| `VideoWebPlayer/Components/Pages/Admin/MediaSources/MediaSourceExplorer.razor` | 77.19 % |
| `VideoWebPlayer/Components/Pages/Admin/Security.razor` | 56.86 % |
| `VideoWebPlayer/Components/Pages/Admin/UserManagement.razor` | 0.68 % |
| `VideoWebPlayer/Components/Pages/Errors/Error.razor` | 0.0 % |
| `VideoWebPlayer/Components/Pages/MediaSources/MediaSourceDetails.razor` | 61.97 % |
| `VideoWebPlayer/Components/Pages/Movies/MovieCollectionDetails.razor` | 62.6 % |
| `VideoWebPlayer/Components/Pages/Samples/Auth.razor` | 0.0 % |
| `VideoWebPlayer/Components/Pages/Samples/Counter.razor` | 16.67 % |
| `VideoWebPlayer/Components/Pages/Samples/Weather.razor` | 0.0 % |
| `VideoWebPlayer/Components/Pages/TV/TVShowDetails.razor` | 35.8 % |
| `VideoWebPlayer/Components/Playlists/PlaylistGenreEditor.razor` | 50.91 % |
| `VideoWebPlayer/Components/Playlists/PlaylistSortModeIcon.razor` | 75.0 % |
| `VideoWebPlayer/Components/Shared/Home/FavoritesList.razor` | 58.93 % |
| `VideoWebPlayer/Components/Shared/Home/RecentEntriesList.razor` | 31.25 % |
| `VideoWebPlayer/Components/Shared/Media/ActorList.razor` | 15.79 % |
| `VideoWebPlayer/Components/Shared/Media/UnlockButton.razor` | 75.56 % |
| `VideoWebPlayer/Components/Shared/Media/VideoPlayer.razor` | 72.61 % |
| `VideoWebPlayer/Controllers/ActorsController.cs` | 69.9 % |
| `VideoWebPlayer/Controllers/AdminSourcesController.cs` | 57.69 % |
| `VideoWebPlayer/Controllers/Attributes/ConnectionCheckAttribute.cs` | 0.0 % |
| `VideoWebPlayer/Controllers/AuthController.cs` | 72.73 % |
| `VideoWebPlayer/Controllers/BackupsController.cs` | 72.46 % |
| `VideoWebPlayer/Controllers/Exceptions/ForbiddenAccessException.cs` | 33.33 % |
| `VideoWebPlayer/Controllers/Exceptions/RecordNotFoundException.cs` | 33.33 % |
| `VideoWebPlayer/Controllers/FavoritesController.cs` | 31.37 % |
| `VideoWebPlayer/Controllers/HomeController.cs` | 66.67 % |
| `VideoWebPlayer/Controllers/ItemsController.cs` | 77.71 % |
| `VideoWebPlayer/Controllers/MediaFileContentTypes.cs` | 50.0 % |
| `VideoWebPlayer/Controllers/PicturesController.cs` | 57.69 % |
| `VideoWebPlayer/Controllers/SourceGenresController.cs` | 34.17 % |
| `VideoWebPlayer/Controllers/SourceIconsController.cs` | 65.52 % |
| `VideoWebPlayer/Controllers/SourcesController.cs` | 68.42 % |
| `VideoWebPlayer/Controllers/UnlockedMediaController.cs` | 60.42 % |
| `VideoWebPlayer/Data/ApplicationDbContext.PlaylistBackfillMarking.cs` | 77.62 % |
| `VideoWebPlayer/Data/ApplicationDbContext.cs` | 70.59 % |
| `VideoWebPlayer/Data/Entities/ContinueWatchingEntry.cs` | 75.0 % |
| `VideoWebPlayer/Data/Entities/WatchedEntry.cs` | 62.5 % |
| `VideoWebPlayer/Data/Genre.cs` | 61.54 % |
| `VideoWebPlayer/Data/GenreName.cs` | 50.0 % |
| `VideoWebPlayer/Data/MediaSourceUser.cs` | 50.0 % |
| `VideoWebPlayer/Data/MovieGenre.cs` | 50.0 % |
| `VideoWebPlayer/Data/TVShowEpisode.cs` | 55.56 % |
| `VideoWebPlayer/Data/TVShowGenre.cs` | 50.0 % |
| `VideoWebPlayer/Data/UnlockedMediaEntry.cs` | 66.67 % |
| `VideoWebPlayer/Extensions/JSRuntimeExtensions.cs` | 60.0 % |
| `VideoWebPlayer/Extensions/LocalConfigurationExtensions.cs` | 70.27 % |
| `VideoWebPlayer/Hubs/MediaUpdateHub.cs` | 57.14 % |
| `VideoWebPlayer/Migrations/20250810082431_AddIsAdminToApplicationUser.cs` | 63.64 % |
| `VideoWebPlayer/Migrations/20250810140938_UpdateMediaModels1.cs` | 54.55 % |
| `VideoWebPlayer/Migrations/20250810141338_UpdateMediaModels2.cs` | 47.71 % |
| `VideoWebPlayer/Migrations/20250812164844_UpdateMediaModels4.cs` | 74.47 % |
| `VideoWebPlayer/Migrations/20250812173712_UpdateMediaModels5.cs` | 62.24 % |
| `VideoWebPlayer/Migrations/20250813051648_UpdateMediaModels6.cs` | 63.64 % |
| `VideoWebPlayer/Migrations/20250814162930_UpdateMediaModels7.cs` | 62.1 % |
| `VideoWebPlayer/Migrations/20250814180536_UpdateMediaModels8.cs` | 59.62 % |
| `VideoWebPlayer/Migrations/20250815153324_UpdateMediaModels10.cs` | 61.54 % |
| `VideoWebPlayer/Migrations/20250816071104_UpdateMediaModels12.cs` | 60.0 % |
| `VideoWebPlayer/Migrations/20250816072812_UpdateMediaModels13.cs` | 58.33 % |
| `VideoWebPlayer/Migrations/20250817060241_UpdateMediaModels16.cs` | 61.54 % |
| `VideoWebPlayer/Migrations/20250817063844_UpdateMediaModels18.cs` | 67.27 % |
| `VideoWebPlayer/Migrations/20250817074737_UpdateMediaModels19.cs` | 61.9 % |
| `VideoWebPlayer/Migrations/20250817090813_UpdateMediaModels21.cs` | 50.0 % |
| `VideoWebPlayer/Migrations/20250817132350_UpdateMediaModels22.cs` | 60.0 % |
| `VideoWebPlayer/Migrations/20250817135431_UpdateMediaModels23.cs` | 61.36 % |
| `VideoWebPlayer/Migrations/20250818183736_UpdateMediaModels24.cs` | 61.54 % |
| `VideoWebPlayer/Migrations/20260225191438_AddMediaCollectionClassifyable.cs` | 61.54 % |
| `VideoWebPlayer/Migrations/20260305091241_AddMediaSourceIcon.cs` | 58.33 % |
| `VideoWebPlayer/Migrations/20260305103130_AddMediaSourceIconUpload.cs` | 69.77 % |
| `VideoWebPlayer/Migrations/20260307042726_RemoveMediaSourceTextIcon.cs` | 41.67 % |
| `VideoWebPlayer/Migrations/20260307073741_AddScanSettingsToSetup.cs` | 63.64 % |
| `VideoWebPlayer/Migrations/20260810051034_AddApplicationTitleToSetup.cs` | 61.54 % |
| `VideoWebPlayer/Migrations/20260810144442_AddEpisodeBackgroundImageProperties.cs` | 62.22 % |
| `VideoWebPlayer/Migrations/20260810144513_AddPictureGeneratedBackgroundProperties.cs` | 60.71 % |
| `VideoWebPlayer/Migrations/20260810152703_RenameEpisodeBackgroundImageColumns.cs` | 50.0 % |
| `VideoWebPlayer/Migrations/20260820183537_AddManualMetadataEditFlag.cs` | 65.31 % |
| `VideoWebPlayer/Migrations/20260822103156_AddContinueWatchingListOrder.cs` | 68.0 % |
| `VideoWebPlayer/Migrations/20260827164650_AddContinueWatchingEndThresholdSeconds.cs` | 61.54 % |
| `VideoWebPlayer/Migrations/20260830182331_MakePictureMediaItemIdNullable.cs` | 46.15 % |
| `VideoWebPlayer/Migrations/20260830193357_ResetActorsClassifiedAt.cs` | 75.0 % |
| `VideoWebPlayer/Migrations/20260830194227_UpdateMediaItemNavigations.cs` | 38.0 % |
| `VideoWebPlayer/Migrations/20260831050031_AddActorRoleAndOrder.cs` | 65.0 % |
| `VideoWebPlayer/Migrations/20260905220309_NormalizePlaylistEntryMediaTypes.cs` | 77.78 % |
| `VideoWebPlayer/Migrations/20260907043451_AddSortOrderToPlaylistEntries.cs` | 57.89 % |
| `VideoWebPlayer/Migrations/20260913154406_AddPlaylistIdToContinueWatchingEntry.cs` | 59.02 % |
| `VideoWebPlayer/Migrations/20260913160621_FixContinueWatchingEntryNullPlaylistUniqueness.cs` | 63.64 % |
| `VideoWebPlayer/Migrations/20260914210317_AddPlaylistCoverFields.cs` | 61.54 % |
| `VideoWebPlayer/Migrations/20260920024035_AddPlaylistIsPublic.cs` | 61.54 % |
| `VideoWebPlayer/Migrations/20260920165219_AddPlaylistBackfillMarkers.cs` | 75.61 % |
| `VideoWebPlayer/Migrations/20260922180232_AddMediaSourceSourceType.cs` | 61.54 % |
| `VideoWebPlayer/Migrations/20260924103134_AddPairingBootstrapAndRefreshTokens.cs` | 76.81 % |
| `VideoWebPlayer/Migrations/20261004173814_AddSetupMdnsAdvertisementEnabled.cs` | 61.54 % |
| `VideoWebPlayer/Migrations/20261005171612_AddSetupDiscoveryPublicBaseUrl.cs` | 58.33 % |
| `VideoWebPlayer/Migrations/20261021033436_AddMediaItemDuration.cs` | 59.26 % |
| `VideoWebPlayer/Migrations/20261021053951_AddProgramSlotStatus.cs` | 61.54 % |
| `VideoWebPlayer/Migrations/20261021065049_AddSetupLiveStreamSettings.cs` | 63.33 % |
| `VideoWebPlayer/Migrations/20261021122743_AddMediaItemDurationProbeAttempts.cs` | 61.54 % |
| `VideoWebPlayer/Migrations/20261022074936_AddMovieMediaItemIsTrailer.cs` | 61.54 % |
| `VideoWebPlayer/Migrations/20261022190000_AddProgramRuleCursorStrandKey.cs` | 53.57 % |
| `VideoWebPlayer/Migrations/20261023050115_AddSetupTvSenderEnabled.cs` | 61.54 % |
| `VideoWebPlayer/Migrations/20261025073905_AddSetupsSingleRowIndex.cs` | 66.67 % |
| `VideoWebPlayer/Migrations/20261025181945_AddAgeRatings.cs` | 61.76 % |
| `VideoWebPlayer/Migrations/20261026054645_AddMediaSourceHiddenInMenu.cs` | 61.54 % |
| `VideoWebPlayer/Migrations/20261026154346_AddSetupLiveStreamStandbyMediaItem.cs` | 58.33 % |
| `VideoWebPlayer/Migrations/20261027051751_AddSetupProgramScheduleContentScope.cs` | 61.54 % |
| `VideoWebPlayer/Migrations/20261027093212_AddProgramSlotIsClipFill.cs` | 61.54 % |
| `VideoWebPlayer/Migrations/20261027130009_AddProgramScheduleAgeWindows.cs` | 65.31 % |
| `VideoWebPlayer/Migrations/20261028185914_AddProgramRuleValidity.cs` | 62.34 % |
| `VideoWebPlayer/Migrations/20261108204836_AddSetupTvSenderOnAir.cs` | 61.54 % |
| `VideoWebPlayer/Program.cs` | 64.29 % |
| `VideoWebPlayer/Services/Authentication/IAuthService.cs` | 77.14 % |
| `VideoWebPlayer/Services/Backups/ManualBackupJobService.cs` | 29.49 % |
| `VideoWebPlayer/Services/Backups/RestoreInProgressMiddleware.cs` | 56.7 % |
| `VideoWebPlayer/Services/Backups/VideoWebPlayerBackupData.cs` | 79.51 % |
| `VideoWebPlayer/Services/Backups/VideoWebPlayerBackupFacade.cs` | 61.4 % |
| `VideoWebPlayer/Services/ContinueWatchingWorker.cs` | 79.49 % |
| `VideoWebPlayer/Services/DiscoveryBaseUrlResolver.cs` | 75.51 % |
| `VideoWebPlayer/Services/EpisodeBackgroundImage/EpisodeBackgroundImageOptionsValidator.cs` | 60.0 % |
| `VideoWebPlayer/Services/Exceptions/ContinueWatchingConfirmationRequiredException.cs` | 33.33 % |
| `VideoWebPlayer/Services/Exceptions/DiscoveryUrlValidationException.cs` | 33.33 % |
| `VideoWebPlayer/Services/Exceptions/ManualSortOrderConfirmationRequiredException.cs` | 33.33 % |
| `VideoWebPlayer/Services/Exceptions/PlaylistAccessDeniedException.cs` | 33.33 % |
| `VideoWebPlayer/Services/Exceptions/PlaylistNameAlreadyExistsException.cs` | 33.33 % |
| `VideoWebPlayer/Services/Exceptions/PlaylistNotInManualSortModeException.cs` | 33.33 % |
| `VideoWebPlayer/Services/Exceptions/UploadedCoverReplacementConfirmationRequiredException.cs` | 33.33 % |
| `VideoWebPlayer/Services/FavoritesService.cs` | 39.77 % |
| `VideoWebPlayer/Services/GenreService.cs` | 50.0 % |
| `VideoWebPlayer/Services/HomeBackgroundImage/HomeBackgroundImageGenerator.cs` | 79.25 % |
| `VideoWebPlayer/Services/IProgramScheduleService.cs` | 70.97 % |
| `VideoWebPlayer/Services/InternalConnectionService.cs` | 25.0 % |
| `VideoWebPlayer/Services/LiveStreamWorker.cs` | 70.69 % |
| `VideoWebPlayer/Services/MdnsAdvertiserWorker.cs` | 44.06 % |
| `VideoWebPlayer/Services/MediaUpdateNotificationService.cs` | 58.73 % |
| `VideoWebPlayer/Services/ProgramGuideEntryText.cs` | 65.0 % |
| `VideoWebPlayer/Services/RecentEntryService.cs` | 49.34 % |
| `VideoWebPlayer/Services/SftpMediaSourceReader.cs` | 11.35 % |
| `VideoWebPlayer/Services/SftpStreamWrapper.cs` | 0.0 % |
| `VideoWebPlayer/Services/StaticAssetVersioner.cs` | 77.78 % |
| `VideoWebPlayer/Services/Updates/UpdateSettingsInitializer.cs` | 76.47 % |
| `VideoWebPlayer/Services/Updates/VideoWebPlayerUpdateSourceFactory.cs` | 52.0 % |
| `VideoWebPlayer/Services/WatchedStatusService.cs` | 78.89 % |
| `VideoWebPlayer/Services/WhitelistIpMiddleware.cs` | 61.54 % |
| `VideoWebPlayer/Utils/LocalNetworkHelper.cs` | 0.0 % |

## Fehlende Tests

Quelle: Coverage-Daten, pro Datei/Zeile aggregiert. Folgende **unveränderte Bestandsdateien** haben in diesem Lauf 0 % Zeilenabdeckung; das ist keine Behauptung, dass im Repository überhaupt keine Tests dazu existieren. Keine dieser Dateien wurde im Issue geändert.

- `VideoWebPlayer.Client/Models/DtoRecentEntry.cs` — 0 % Zeilenabdeckung.
- `VideoWebPlayer.Client/Models/ImpersonateRequest.cs` — 0 % Zeilenabdeckung.
- `VideoWebPlayer/Components/Account/IdentityNoOpEmailSender.cs` — 0 % Zeilenabdeckung.
- `VideoWebPlayer/Components/Account/Pages/ConfirmEmail.razor` — 0 % Zeilenabdeckung.
- `VideoWebPlayer/Components/Account/Pages/ConfirmEmailChange.razor` — 0 % Zeilenabdeckung.
- `VideoWebPlayer/Components/Account/Pages/ExternalLogin.razor` — 0 % Zeilenabdeckung.
- `VideoWebPlayer/Components/Account/Pages/ForgotPassword.razor` — 0 % Zeilenabdeckung.
- `VideoWebPlayer/Components/Account/Pages/LoginWith2fa.razor` — 0 % Zeilenabdeckung.
- `VideoWebPlayer/Components/Account/Pages/LoginWithRecoveryCode.razor` — 0 % Zeilenabdeckung.
- `VideoWebPlayer/Components/Account/Pages/Manage/ChangePassword.razor` — 0 % Zeilenabdeckung.
- `VideoWebPlayer/Components/Account/Pages/Manage/DeletePersonalData.razor` — 0 % Zeilenabdeckung.
- `VideoWebPlayer/Components/Account/Pages/Manage/Disable2fa.razor` — 0 % Zeilenabdeckung.
- `VideoWebPlayer/Components/Account/Pages/Manage/Email.razor` — 0 % Zeilenabdeckung.
- `VideoWebPlayer/Components/Account/Pages/Manage/EnableAuthenticator.razor` — 0 % Zeilenabdeckung.
- `VideoWebPlayer/Components/Account/Pages/Manage/ExternalLogins.razor` — 0 % Zeilenabdeckung.
- `VideoWebPlayer/Components/Account/Pages/Manage/GenerateRecoveryCodes.razor` — 0 % Zeilenabdeckung.
- `VideoWebPlayer/Components/Account/Pages/Manage/Index.razor` — 0 % Zeilenabdeckung.
- `VideoWebPlayer/Components/Account/Pages/Manage/ResetAuthenticator.razor` — 0 % Zeilenabdeckung.
- `VideoWebPlayer/Components/Account/Pages/Manage/SetPassword.razor` — 0 % Zeilenabdeckung.
- `VideoWebPlayer/Components/Account/Pages/Manage/TwoFactorAuthentication.razor` — 0 % Zeilenabdeckung.
- `VideoWebPlayer/Components/Account/Pages/ResendEmailConfirmation.razor` — 0 % Zeilenabdeckung.
- `VideoWebPlayer/Components/Account/Pages/ResetPassword.razor` — 0 % Zeilenabdeckung.
- `VideoWebPlayer/Components/Account/Shared/RedirectToLogin.razor` — 0 % Zeilenabdeckung.
- `VideoWebPlayer/Components/Account/Shared/ShowRecoveryCodes.razor` — 0 % Zeilenabdeckung.
- `VideoWebPlayer/Components/Pages/Errors/Error.razor` — 0 % Zeilenabdeckung.
- `VideoWebPlayer/Components/Pages/Samples/Auth.razor` — 0 % Zeilenabdeckung.
- `VideoWebPlayer/Components/Pages/Samples/Weather.razor` — 0 % Zeilenabdeckung.
- `VideoWebPlayer/Controllers/Attributes/ConnectionCheckAttribute.cs` — 0 % Zeilenabdeckung.
- `VideoWebPlayer/Services/SftpStreamWrapper.cs` — 0 % Zeilenabdeckung.
- `VideoWebPlayer/Utils/LocalNetworkHelper.cs` — 0 % Zeilenabdeckung.

## Abnahmegrenzen

Keine Produkt-, Paket-, Schema-, Backup-, CI- oder Retryänderungen im geprüften Diff. Keine unabhängigen Stabilitätsprobleme still korrigiert. Die geänderte Hilfe erklärt Audit, gezielte Quarantäne und Re-Entry. Zehn erfolgreiche enthaltene OS-Primärläufe sind **nicht** nachgewiesen; lokale Fokusläufe und recovered Retries ersetzen diese spätere Re-Entry-Messung nicht. Der laufende Snapshot fixiert Collection-Sicherheit, nicht die generelle Stabilität sämtlicher OS-/Browsertests. Diese Prüfung setzt bestehende Skips und die genannten Bestands-Coveragelücken nicht gleich mit bestandener Abdeckung.
