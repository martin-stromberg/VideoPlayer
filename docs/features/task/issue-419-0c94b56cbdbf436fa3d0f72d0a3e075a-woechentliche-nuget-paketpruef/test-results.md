# Test-Ergebnisse

## Ergebnis

**Status:** Keine Fehler

Geprüfter Stand: Branch `task/issue-419-0c94b56cbdbf436fa3d0f72d0a3e075a-woechentliche-nuget-paketpruef`, HEAD `bb60f8798d7f91c714b72980f1a59bd28bfa80a4`; `origin/staging` war zum Prüfzeitpunkt weiterhin `35a6fd66fbdcdf6570e63e6e3621cf3058281528` (keine zusätzliche Drift während dieses Laufs). Laufzeitpunkt: 2026-12-21, .NET SDK `11.0.101`. Einzige Produktivcode-/Paketänderung des Prüfstands: `Serilog.Sinks.File` 7.0.0 → 8.0.0 in `VideoWebPlayer/VideoWebPlayer.csproj` (Commit `b534ccc1`).

Alle geforderten Abschlussnachweise sind grün: Debug- und Release-Build je 0 Fehler, vollständiger ungefilterter `VideoWebPlayer.Tests`-Lauf 3098/3100 bestanden plus 2 begründet übersprungen, `MarkdownLinkCheck.Tests` 6/6 bestanden, Vulnerability-Scan ohne Befund, `dotnet format --verify-no-changes` Exit 0. Es gab **keinen** Testfehlschlag und daher auch keinen Flake, der wiederholt werden musste.

## Fehlgeschlagene Tests

Keine. Der ungefilterte Volllauf endete mit Exit-Code 0 ohne fehlgeschlagene Tests; insbesondere trat der bekannte preexisting Flake `TVSenderAdminE2ETests.Admin_CreateEditDeactivateDeleteRule` in diesem Lauf nicht auf. Flake-Wiederholungen waren deshalb nicht erforderlich; es wurde kein Test deaktiviert, abgeschwächt oder verändert.

## E2E-Abdeckung

| Szenario | Test / Testklasse | Ergebnis |
|----------|-------------------|----------|
| Kein Benutzerfluss und keine UI-Änderung — reine NuGet-Wartung; daher sind keine neuen E2E-Szenarien geplant | `plan.md` Abschnitt „E2E-Tests" / `plan-check.md` Abschnitt „E2E-Abdeckung" | Nicht erforderlich mit Begründung |
| Bestehende E2E-/Playwright-Suite als Regressionsnetz für das Paketupdate | ungefilterter Volllauf `VideoWebPlayer.Tests` (enthält E2E- und OsInterface-Tests) | Bestanden |

## Reale End-to-End-Abnahme

Die Akzeptanzszenarien dieses Wartungsplans sind nicht UI-basiert. Die reale End-to-End-Abnahme bestand daher gemäß Auftrag in der tatsächlichen Ausführung der vollständigen Testsuite als Regressionsnetz sowie in der Verifikation der Scan- und Build-Nachweise auf dem finalen Stand. E2E-Screenshots und eine UI-Sichtprüfung entfallen mangels UI-Änderung; das ist eine begründete Nicht-Erforderlichkeit und kein „Nicht durchführbar"-Blocker.

| Szenario / Nachweisgegenstand | Durchgeführt über | Ergebnis |
|-------------------------------|-------------------|----------|
| Scan-Sequenz und vollständige transitive Veraltungsprüfung | geprüfte Artefakte aus `ergebnisse/` plus maschinelle Nachprüfung in `testevidenz/scan-evidence-verification.txt` | Bestanden |
| Umgesetzter Ausgang (a): `Serilog.Sinks.File` 8.0.0 ist die einzige Paketänderung | `git show`/csproj-Nachweis in `testevidenz/serilog-update-nachweis.txt` | Bestanden |
| Debug- und Release-Build der gesamten Solution | real ausgeführte Befehle, Logs in `testevidenz/build-debug.txt` und `build-release.txt` | Bestanden |
| Vollständige Testsuite inklusive Playwright-/E2E-Anteilen als Regressionsnetz | real ausgeführter ungefilterter Testlauf, Log `testevidenz/videowebplayer-tests.txt` | Bestanden |
| Versionskritisches Serilog-Dateisinkenverhalten (Retention, Datumsdateiname, Kategorie-/Kontextverhalten) | 5 von 5 `SerilogFileTests`-Fällen im Volllauf | Bestanden |
| MarkdownLinkCheck-Testsuite | real ausgeführter Testlauf, Log `testevidenz/markdownlinkcheck-tests.txt` | Bestanden |
| Finale Security-/Format-Gates | real ausgeführter Vulnerability-Scan und `dotnet format --verify-no-changes` | Bestanden |

### Einordnung der planmäßigen Akzeptanzszenarien

| Plan-Szenario | Befund dieses Laufs | Ergebnis |
|---------------|---------------------|----------|
| 1 — Happy Path Ausgang (b), kein Update | Nicht eingetreten: Die Recherche hatte Ausgang (a) ergeben; genau ein Update wurde umgesetzt | Entfällt |
| 2 — Happy Path Ausgang (a), `Serilog.Sinks.File` 8.0.0 umgesetzt | Update-Commit und csproj-Stand nachgewiesen; Builds, Volllauf, Markdown-Tests, Vulnerability-Scan und Format-Gate grün | Bestanden |
| 3 — Zweifel an `Serilog.Sinks.File` 8.0.0 | Nicht eingetreten: Die dokumentierten Kriterien wurden im Implementierungslauf als erfüllt bewertet; kein regressiver Testbefund in diesem Lauf | Entfällt |
| 4 — Reifezeit-Neubewertung | Bewertungsdatum 2026-12-21 in `ergebnisse/entscheidungen.md`; QRCoder/Playwright zu diesem Datum weiterhin unreif bzw. breaking-change-behaftet und zurückgestellt | Bestanden |
| 5 — Werkzeugbefund `--outdated --include-transitive` | Abbruch artefaktisch nachgewiesen (`Sequence contains no matching element`); Workaround-Scan und vollständiger Registration-Abgleich maschinell verifiziert: 147/147 Pakete, 26/26 Veraltungen konsistent | Bestanden |
| 6 — Wiederauftretender Flake im Abschlusslauf | Nicht eingetreten: 0 fehlgeschlagene Tests, insbesondere kein Fehlschlag von `TVSenderAdminE2ETests.Admin_CreateEditDeactivateDeleteRule`; daher keine Wiederholungsläufe | Nicht eingetreten |
| 7 — `staging`-Drift während der Bearbeitung | Nicht eingetreten in diesem Abschlusslauf: `origin/staging` blieb `35a6fd66`; Nachweis `testevidenz/git-stand.txt` | Nicht eingetreten |

## Sichtprüfung der Abnahme-Screenshots

**Status:** Nicht erforderlich

Begründung: Der Branch enthält keine UI-Änderung und keinen UI-basierten Akzeptanzfall; es wurden daher keine Abnahme-Screenshots erzeugt. Diese Feststellung beruht auf der Aufgabenstellung und dem bestätigten Diff-Umfang (einzige Codeänderung: csproj-Paketversion), nicht auf einer technischen Unmöglichkeit.

## Ausführungsnachweise

| Behauptung / Nachweis | Selbst ausgeführter Befehl oder geprüftes Artefakt | Ergebnis / Beleg |
|------------------------|----------------------------------------------------|------------------|
| Debug-Build | `dotnet build VideoPlayer.sln`; Log `testevidenz/build-debug.txt`, Exit-Code-Datei `build-debug.exitcode.txt` | Exit 0; **0 Fehler**, 127 Warnungen |
| Release-Build | `dotnet build VideoPlayer.sln -c Release`; Log `testevidenz/build-release.txt`, Exit-Code-Datei `build-release.exitcode.txt` | Exit 0; **0 Fehler**, 127 Warnungen |
| Vulnerability-Scan | `dotnet list VideoPlayer.sln package --vulnerable --include-transitive`; Log `testevidenz/vulnerable-scan.txt`, Exit-Code-Datei | Exit 0; für alle sechs Projekte „keine anfälligen Pakete" |
| Format-Gate | `dotnet format VideoPlayer.sln --verify-no-changes --no-restore --severity error`; Log `testevidenz/format-verify.txt`, Exit-Code-Datei | Exit 0; Log ist bei Erfolg leer (0 Bytes), daher ist der Exit-Code zusätzlich gesichert |
| Vollständige Testsuite | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build --logger "console;verbosity=normal" --collect "XPlat Code Coverage" --results-directory "<testevidenz>/coverage"`; Log `testevidenz/videowebplayer-tests.txt`, Exit-Code-Datei | Exit 0; **gesamt 3100, bestanden 3098, fehlgeschlagen 0, übersprungen 2**, Dauer 9,1849 Minuten |
| Serilog-Dateisinkenverhalten | dieselbe Volllauf-Datei, gefilterte Zusammenfassung `testevidenz/testzusammenfassung.txt` | 5/5 `SerilogFileTests`-Fälle bestanden: Datumsdateiname/Marker, Kategorie-Overrides Production+Development, Retention, LogContext |
| MarkdownLinkCheck-Tests | `dotnet test tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj --no-build --logger "console;verbosity=normal"`; Log `testevidenz/markdownlinkcheck-tests.txt`, Exit-Code-Datei | Exit 0; **gesamt 6, bestanden 6, fehlgeschlagen 0, übersprungen 0**, Dauer 0,9506 Sekunden |
| Scan-Sequenz / transitive Prüfung | konkret geprüfte Artefakte `ergebnisse/scan-*.txt`, `ergebnisse/list-all-transitive.txt`, `ergebnisse/registration-abgleich.csv`; maschinelle Auswertung `testevidenz/scan-evidence-verification.txt` | Registration-CSV: 147 Datenzeilen/147 eindeutige Pakete, Status 119 aktuell + 26 stabiler Nachfolger + 2 Scope-Ausschluss; Workaround-Scan: 53 Paketzeilen/35 eindeutige Pakete; Gesamtauflistung: 231 Projektzeilen/147 eindeutige Pakete; Konsistenzprobe 26/26 ohne Fehlende; Toolbug-Text nachgewiesen |
| Update-Umfang `Serilog.Sinks.File` | `git show`/grep-Nachweis `testevidenz/serilog-update-nachweis.txt` | Commit `b534ccc1` ändert genau eine Zeile: 7.0.0 → 8.0.0; aktuelle csproj-Zeile 61 enthält 8.0.0 |
| Kein Staging-Drift im Testlauf | `git rev-parse`/Status-Nachweis `testevidenz/git-stand.txt` | HEAD `bb60f879`; `origin/staging` weiterhin `35a6fd66` |
| Coverage | `docs/features/task/issue-419-0c94b56cbdbf436fa3d0f72d0a3e075a-woechentliche-nuget-paketpruef/testevidenz/coverage/f24e5bf4-2adc-4764-a25c-f4a1d768309a/coverage.cobertura.xml`; Auswertung `testevidenz/coverage-auswertung.txt` | Zeilenabdeckung 96.11 % (176953/184105); Zweigabdeckung 71.49 % (8624/12063) |

## Zusammenfassung

Summiert über beide ausgeführte Testsuiten:

- Gesamt: 3106
- Bestanden: 3104
- Fehlgeschlagen: 0
- Übersprungen: 2

Übersprungen im Hauptlauf:

| Test | Grund laut Testausgabe |
|------|------------------------|
| `VideoWebPlayer.Tests.DevicePlaylistE2ETests_Playback.PairedDevice_ReportsProgressForMovieWithoutCollection_ContinueWatchingListStillLoads` | Dokumentierter Befund: `api/continue-watching` antwortet mit 500, wenn ein Film zu keiner Filmsammlung gehört; wird laut Auftrag in diesem Lauf nicht behoben |
| `VideoWebPlayer.Tests.Services.FfmpegToolDownloadServiceTests_Install.Run_OnUnix_SetsExecutableBit` | Unix-Dateirechte lassen sich nur unter Unix prüfen; Lauf erfolgte unter Windows |

## Testabdeckung

**Abdeckung:** 96.11 % Zeilenabdeckung (176953/184105 Zeilen); Zweigabdeckung 71.49 % (8624/12063 Zweige)

Auswertungsmethode: `XPlat Code Coverage`/coverlet im **ungefilterten Debug-Volllauf**; die Cobertura-Gesamtwerte wurden direkt aus `coverage.cobertura.xml` gelesen. Die CI-Coverage-Lane ist gefiltert (`Category!=E2E&Category!=OsInterface`) und daher nicht zahlenidentisch mit diesem strengeren Volllauf. Dateiweise Werte wurden aus den Cobertura-Zeilen aggregiert; die vollständige Auswertung liegt zusätzlich als `testevidenz/coverage-auswertung.txt` vor.

| Assembly | Zeilenabdeckung | Zweigabdeckung |
|----------|-----------------|----------------|
| `VideoWebPlayer.Client` | 82.42 % | 59.83 % |
| `VideoWebPlayer` | 96.17 % | 71.61 % |

Dateien unter 80 % Zeilenabdeckung (vollständig; 184 von 628 erfassten Dateien):

| Datei | Abdeckung |
|-------|-----------|
| `VideoWebPlayer.Client/Models/ImpersonateRequest.cs` | 0.00 % (0/1) |
| `VideoWebPlayer/Components/Pages/Samples/Auth.razor` | 0.00 % (0/1) |
| `VideoWebPlayer/Components/Account/IdentityNoOpEmailSender.cs` | 0.00 % (0/4) |
| `VideoWebPlayer/Components/Account/Shared/RedirectToLogin.razor` | 0.00 % (0/5) |
| `VideoWebPlayer.Client/Models/DtoRecentEntry.cs` | 0.00 % (0/6) |
| `VideoWebPlayer/Components/Account/Shared/ShowRecoveryCodes.razor` | 0.00 % (0/6) |
| `VideoWebPlayer/Components/Pages/Errors/Error.razor` | 0.00 % (0/8) |
| `VideoWebPlayer/Controllers/Attributes/ConnectionCheckAttribute.cs` | 0.00 % (0/14) |
| `VideoWebPlayer/Components/Account/Pages/Manage/ResetAuthenticator.razor` | 0.00 % (0/17) |
| `VideoWebPlayer/Utils/LocalNetworkHelper.cs` | 0.00 % (0/17) |
| `VideoWebPlayer/Components/Account/Pages/ConfirmEmail.razor` | 0.00 % (0/20) |
| `VideoWebPlayer/Components/Account/Pages/ForgotPassword.razor` | 0.00 % (0/20) |
| `VideoWebPlayer/Components/Account/Pages/ResendEmailConfirmation.razor` | 0.00 % (0/20) |
| `VideoWebPlayer/Components/Account/Pages/Manage/GenerateRecoveryCodes.razor` | 0.00 % (0/24) |
| `VideoWebPlayer/Components/Account/Pages/Manage/Disable2fa.razor` | 0.00 % (0/25) |
| `VideoWebPlayer/Components/Pages/Samples/Weather.razor` | 0.00 % (0/27) |
| `VideoWebPlayer/Components/Account/Pages/LoginWithRecoveryCode.razor` | 0.00 % (0/28) |
| `VideoWebPlayer/Components/Account/Pages/Manage/Index.razor` | 0.00 % (0/28) |
| `VideoWebPlayer/Components/Account/Pages/Manage/SetPassword.razor` | 0.00 % (0/28) |
| `VideoWebPlayer/Components/Account/Pages/ResetPassword.razor` | 0.00 % (0/28) |
| `VideoWebPlayer/Services/SftpStreamWrapper.cs` | 0.00 % (0/28) |
| `VideoWebPlayer/Components/Account/Pages/ConfirmEmailChange.razor` | 0.00 % (0/29) |
| `VideoWebPlayer/Components/Account/Pages/LoginWith2fa.razor` | 0.00 % (0/30) |
| `VideoWebPlayer/Components/Account/Pages/Manage/ChangePassword.razor` | 0.00 % (0/30) |
| `VideoWebPlayer/Components/Account/Pages/Manage/DeletePersonalData.razor` | 0.00 % (0/32) |
| `VideoWebPlayer/Components/Account/Pages/Manage/TwoFactorAuthentication.razor` | 0.00 % (0/45) |
| `VideoWebPlayer/Components/Account/Pages/Manage/Email.razor` | 0.00 % (0/47) |
| `VideoWebPlayer/Components/Account/Pages/Manage/ExternalLogins.razor` | 0.00 % (0/71) |
| `VideoWebPlayer/Components/Account/Pages/Manage/EnableAuthenticator.razor` | 0.00 % (0/72) |
| `VideoWebPlayer/Components/Account/Pages/ExternalLogin.razor` | 0.00 % (0/97) |
| `VideoWebPlayer/Components/Pages/Admin/UserManagement.razor` | 0.68 % (1/148) |
| `VideoWebPlayer/Components/Pages/Actors/Actors.razor` | 0.78 % (1/129) |
| `VideoWebPlayer/Components/Pages/Actors/ActorDetails.razor` | 3.57 % (1/28) |
| `VideoWebPlayer/Services/SftpMediaSourceReader.cs` | 11.35 % (21/185) |
| `VideoWebPlayer/Components/Shared/Media/ActorList.razor` | 15.79 % (3/19) |
| `VideoWebPlayer/Components/Pages/Samples/Counter.razor` | 16.67 % (1/6) |
| `VideoWebPlayer/Services/InternalConnectionService.cs` | 25.00 % (5/20) |
| `VideoWebPlayer/Services/Backups/ManualBackupJobService.cs` | 29.49 % (23/78) |
| `VideoWebPlayer/Components/Shared/Home/RecentEntriesList.razor` | 31.25 % (40/128) |
| `VideoWebPlayer/Controllers/Exceptions/ForbiddenAccessException.cs` | 33.33 % (3/9) |
| `VideoWebPlayer/Controllers/Exceptions/RecordNotFoundException.cs` | 33.33 % (3/9) |
| `VideoWebPlayer/Services/Exceptions/ContinueWatchingConfirmationRequiredException.cs` | 33.33 % (3/9) |
| `VideoWebPlayer/Services/Exceptions/DiscoveryUrlValidationException.cs` | 33.33 % (3/9) |
| `VideoWebPlayer/Services/Exceptions/ManualSortOrderConfirmationRequiredException.cs` | 33.33 % (3/9) |
| `VideoWebPlayer/Services/Exceptions/PlaylistAccessDeniedException.cs` | 33.33 % (3/9) |
| `VideoWebPlayer/Services/Exceptions/PlaylistNameAlreadyExistsException.cs` | 33.33 % (3/9) |
| `VideoWebPlayer/Services/Exceptions/PlaylistNotInManualSortModeException.cs` | 33.33 % (3/9) |
| `VideoWebPlayer/Services/Exceptions/UploadedCoverReplacementConfirmationRequiredException.cs` | 33.33 % (3/9) |
| `VideoWebPlayer/Controllers/SourceGenresController.cs` | 34.17 % (41/120) |
| `VideoWebPlayer/Components/Pages/TV/TVShowDetails.razor` | 35.80 % (174/486) |
| `VideoWebPlayer/Migrations/20260830194227_UpdateMediaItemNavigations.cs` | 38.00 % (38/100) |
| `VideoWebPlayer/Controllers/FavoritesController.cs` | 39.22 % (20/51) |
| `VideoWebPlayer/Services/FavoritesService.cs` | 39.77 % (70/176) |
| `VideoWebPlayer/Migrations/20260307042726_RemoveMediaSourceTextIcon.cs` | 41.67 % (5/12) |
| `VideoWebPlayer/Services/MdnsAdvertiserWorker.cs` | 44.06 % (63/143) |
| `VideoWebPlayer/Components/Account/Pages/Shared/LoginForm.razor` | 46.15 % (6/13) |
| `VideoWebPlayer/Migrations/20260830182331_MakePictureMediaItemIdNullable.cs` | 46.15 % (18/39) |
| `VideoWebPlayer/Migrations/20250810141338_UpdateMediaModels2.cs` | 47.71 % (52/109) |
| `VideoWebPlayer/Services/RecentEntryService.cs` | 49.34 % (113/229) |
| `VideoWebPlayer/Data/GenreName.cs` | 50.00 % (2/4) |
| `VideoWebPlayer/Data/MediaSourceUser.cs` | 50.00 % (2/4) |
| `VideoWebPlayer/Data/MovieGenre.cs` | 50.00 % (2/4) |
| `VideoWebPlayer/Data/TVShowGenre.cs` | 50.00 % (2/4) |
| `VideoWebPlayer/Migrations/20250817090813_UpdateMediaModels21.cs` | 50.00 % (2/4) |
| `VideoWebPlayer/Components/Account/Pages/Login.razor` | 50.00 % (3/6) |
| `VideoWebPlayer/Controllers/MediaFileContentTypes.cs` | 50.00 % (4/8) |
| `VideoWebPlayer/Services/GenreService.cs` | 50.00 % (9/18) |
| `VideoWebPlayer/Migrations/20260810152703_RenameEpisodeBackgroundImageColumns.cs` | 50.00 % (27/54) |
| `VideoWebPlayer/Components/Playlists/PlaylistGenreEditor.razor` | 50.91 % (28/55) |
| `VideoWebPlayer/Services/Updates/VideoWebPlayerUpdateSourceFactory.cs` | 52.00 % (13/25) |
| `VideoWebPlayer/Components/Account/Shared/StatusMessage.razor` | 52.94 % (9/17) |
| `VideoWebPlayer/Migrations/20261022190000_AddProgramRuleCursorStrandKey.cs` | 53.57 % (15/28) |
| `VideoWebPlayer/Migrations/20250810140938_UpdateMediaModels1.cs` | 54.55 % (54/99) |
| `VideoWebPlayer/Data/TVShowEpisode.cs` | 55.56 % (10/18) |
| `VideoWebPlayer/Services/Backups/RestoreInProgressMiddleware.cs` | 56.70 % (55/97) |
| `VideoWebPlayer/Components/Pages/Admin/Security.razor` | 56.86 % (29/51) |
| `VideoWebPlayer/Hubs/MediaUpdateHub.cs` | 57.14 % (12/21) |
| `VideoWebPlayer/Controllers/AdminSourcesController.cs` | 57.69 % (15/26) |
| `VideoWebPlayer/Controllers/PicturesController.cs` | 57.69 % (30/52) |
| `VideoWebPlayer/Migrations/20260907043451_AddSortOrderToPlaylistEntries.cs` | 57.89 % (11/19) |
| `VideoWebPlayer/Migrations/20250816072812_UpdateMediaModels13.cs` | 58.33 % (7/12) |
| `VideoWebPlayer/Migrations/20260305091241_AddMediaSourceIcon.cs` | 58.33 % (7/12) |
| `VideoWebPlayer/Migrations/20261005171612_AddSetupDiscoveryPublicBaseUrl.cs` | 58.33 % (7/12) |
| `VideoWebPlayer/Migrations/20261026154346_AddSetupLiveStreamStandbyMediaItem.cs` | 58.33 % (7/12) |
| `VideoWebPlayer/Services/MediaUpdateNotificationService.cs` | 58.73 % (37/63) |
| `VideoWebPlayer/Components/Shared/Home/FavoritesList.razor` | 58.93 % (66/112) |
| `VideoWebPlayer/Migrations/20260913154406_AddPlaylistIdToContinueWatchingEntry.cs` | 59.02 % (36/61) |
| `VideoWebPlayer/Migrations/20261021033436_AddMediaItemDuration.cs` | 59.26 % (16/27) |
| `VideoWebPlayer/Migrations/20250814180536_UpdateMediaModels8.cs` | 59.62 % (31/52) |
| `VideoWebPlayer/Extensions/JSRuntimeExtensions.cs` | 60.00 % (9/15) |
| `VideoWebPlayer/Services/EpisodeBackgroundImage/EpisodeBackgroundImageOptionsValidator.cs` | 60.00 % (9/15) |
| `VideoWebPlayer/Migrations/20250816071104_UpdateMediaModels12.cs` | 60.00 % (12/20) |
| `VideoWebPlayer/Migrations/20250817132350_UpdateMediaModels22.cs` | 60.00 % (12/20) |
| `VideoWebPlayer/Controllers/UnlockedMediaController.cs` | 60.42 % (29/48) |
| `VideoWebPlayer/Components/Account/IdentityRedirectManager.cs` | 60.47 % (26/43) |
| `VideoWebPlayer/Migrations/20260810144513_AddPictureGeneratedBackgroundProperties.cs` | 60.71 % (17/28) |
| `VideoWebPlayer/Components/Pages/Admin/MediaSources/MediaSourceAdminDetails.razor` | 61.18 % (156/255) |
| `VideoWebPlayer/Components/Pages/MediaSources/MediaSourceDetails.razor` | 61.27 % (87/142) |
| `VideoWebPlayer/Migrations/20250817135431_UpdateMediaModels23.cs` | 61.36 % (27/44) |
| `VideoWebPlayer/Services/Backups/VideoWebPlayerBackupFacade.cs` | 61.40 % (105/171) |
| `VideoWebPlayer/Components/Account/Shared/AccountLayout.razor` | 61.54 % (8/13) |
| `VideoWebPlayer/Data/Genre.cs` | 61.54 % (8/13) |
| `VideoWebPlayer/Migrations/20250815153324_UpdateMediaModels10.cs` | 61.54 % (8/13) |
| `VideoWebPlayer/Migrations/20250817060241_UpdateMediaModels16.cs` | 61.54 % (8/13) |
| `VideoWebPlayer/Migrations/20250818183736_UpdateMediaModels24.cs` | 61.54 % (8/13) |
| `VideoWebPlayer/Migrations/20260225191438_AddMediaCollectionClassifyable.cs` | 61.54 % (8/13) |
| `VideoWebPlayer/Migrations/20260810051034_AddApplicationTitleToSetup.cs` | 61.54 % (8/13) |
| `VideoWebPlayer/Migrations/20260827164650_AddContinueWatchingEndThresholdSeconds.cs` | 61.54 % (8/13) |
| `VideoWebPlayer/Migrations/20260920024035_AddPlaylistIsPublic.cs` | 61.54 % (8/13) |
| `VideoWebPlayer/Migrations/20260922180232_AddMediaSourceSourceType.cs` | 61.54 % (8/13) |
| `VideoWebPlayer/Migrations/20261004173814_AddSetupMdnsAdvertisementEnabled.cs` | 61.54 % (8/13) |
| `VideoWebPlayer/Migrations/20261021053951_AddProgramSlotStatus.cs` | 61.54 % (8/13) |
| `VideoWebPlayer/Migrations/20261021122743_AddMediaItemDurationProbeAttempts.cs` | 61.54 % (8/13) |
| `VideoWebPlayer/Migrations/20261022074936_AddMovieMediaItemIsTrailer.cs` | 61.54 % (8/13) |
| `VideoWebPlayer/Migrations/20261023050115_AddSetupTvSenderEnabled.cs` | 61.54 % (8/13) |
| `VideoWebPlayer/Migrations/20261026054645_AddMediaSourceHiddenInMenu.cs` | 61.54 % (8/13) |
| `VideoWebPlayer/Migrations/20261027051751_AddSetupProgramScheduleContentScope.cs` | 61.54 % (8/13) |
| `VideoWebPlayer/Migrations/20261027093212_AddProgramSlotIsClipFill.cs` | 61.54 % (8/13) |
| `VideoWebPlayer/Migrations/20261108204836_AddSetupTvSenderOnAir.cs` | 61.54 % (8/13) |
| `VideoWebPlayer/Services/WhitelistIpMiddleware.cs` | 61.54 % (8/13) |
| `VideoWebPlayer/Migrations/20260914210317_AddPlaylistCoverFields.cs` | 61.54 % (32/52) |
| `VideoWebPlayer/Migrations/20261025181945_AddAgeRatings.cs` | 61.76 % (42/68) |
| `VideoWebPlayer/Migrations/20250817074737_UpdateMediaModels19.cs` | 61.90 % (13/21) |
| `VideoWebPlayer/Migrations/20250814162930_UpdateMediaModels7.cs` | 62.10 % (77/124) |
| `VideoWebPlayer/Migrations/20260810144442_AddEpisodeBackgroundImageProperties.cs` | 62.22 % (28/45) |
| `VideoWebPlayer/Migrations/20250812173712_UpdateMediaModels5.cs` | 62.24 % (122/196) |
| `VideoWebPlayer/Migrations/20261028185914_AddProgramRuleValidity.cs` | 62.34 % (48/77) |
| `VideoWebPlayer/Data/Entities/WatchedEntry.cs` | 62.50 % (5/8) |
| `VideoWebPlayer/Components/Pages/Movies/MovieCollectionDetails.razor` | 62.85 % (247/393) |
| `VideoWebPlayer/Migrations/20261021065049_AddSetupLiveStreamSettings.cs` | 63.33 % (19/30) |
| `VideoWebPlayer/Migrations/20250810082431_AddIsAdminToApplicationUser.cs` | 63.64 % (14/22) |
| `VideoWebPlayer/Migrations/20250813051648_UpdateMediaModels6.cs` | 63.64 % (14/22) |
| `VideoWebPlayer/Migrations/20260307073741_AddScanSettingsToSetup.cs` | 63.64 % (14/22) |
| `VideoWebPlayer/Migrations/20260913160621_FixContinueWatchingEntryNullPlaylistUniqueness.cs` | 63.64 % (14/22) |
| `VideoWebPlayer/Components/Pages/Admin/GenreAdmin.razor` | 63.80 % (104/163) |
| `VideoWebPlayer/Program.cs` | 64.29 % (18/28) |
| `VideoWebPlayer/Migrations/20260831050031_AddActorRoleAndOrder.cs` | 65.00 % (26/40) |
| `VideoWebPlayer/Services/ProgramGuideEntryText.cs` | 65.00 % (26/40) |
| `VideoWebPlayer/Migrations/20260820183537_AddManualMetadataEditFlag.cs` | 65.31 % (32/49) |
| `VideoWebPlayer/Migrations/20261027130009_AddProgramScheduleAgeWindows.cs` | 65.31 % (32/49) |
| `VideoWebPlayer/Controllers/SourceIconsController.cs` | 65.52 % (19/29) |
| `VideoWebPlayer/Data/UnlockedMediaEntry.cs` | 66.67 % (4/6) |
| `VideoWebPlayer/Components/Account/IdentityUserAccessor.cs` | 66.67 % (6/9) |
| `VideoWebPlayer/Controllers/HomeController.cs` | 66.67 % (6/9) |
| `VideoWebPlayer/Migrations/20261025073905_AddSetupsSingleRowIndex.cs` | 66.67 % (12/18) |
| `VideoWebPlayer/Migrations/20250817063844_UpdateMediaModels18.cs` | 67.27 % (74/110) |
| `VideoWebPlayer/Components/Account/Pages/RegisterConfirmation.razor` | 67.86 % (19/28) |
| `VideoWebPlayer/Migrations/20260822103156_AddContinueWatchingListOrder.cs` | 68.00 % (17/25) |
| `VideoWebPlayer/Components/Pages/Admin/Backups.razor` | 68.14 % (278/408) |
| `VideoWebPlayer/Controllers/SourcesController.cs` | 68.42 % (39/57) |
| `VideoWebPlayer/Components/Account/IdentityComponentsEndpointRouteBuilderExtensions.cs` | 69.12 % (94/136) |
| `VideoWebPlayer/Migrations/20260305103130_AddMediaSourceIconUpload.cs` | 69.77 % (30/43) |
| `VideoWebPlayer/Controllers/ActorsController.cs` | 69.90 % (339/485) |
| `VideoWebPlayer/Extensions/LocalConfigurationExtensions.cs` | 70.27 % (26/37) |
| `VideoWebPlayer/Data/ApplicationDbContext.cs` | 70.59 % (240/340) |
| `VideoWebPlayer/Services/LiveStreamWorker.cs` | 70.69 % (82/116) |
| `VideoWebPlayer/Services/IProgramScheduleService.cs` | 70.97 % (22/31) |
| `VideoWebPlayer/Components/Account/Pages/Manage/PersonalData.razor` | 71.43 % (5/7) |
| `VideoWebPlayer.Client/VideoWebPlayerClient.cs` | 72.38 % (304/420) |
| `VideoWebPlayer/Controllers/BackupsController.cs` | 72.46 % (100/138) |
| `VideoWebPlayer/Components/Shared/Media/VideoPlayer.razor` | 72.61 % (167/230) |
| `VideoWebPlayer/Controllers/AuthController.cs` | 72.73 % (32/44) |
| `VideoWebPlayer/Migrations/20250812164844_UpdateMediaModels4.cs` | 74.47 % (70/94) |
| `VideoWebPlayer/Components/Playlists/PlaylistSortModeIcon.razor` | 75.00 % (6/8) |
| `VideoWebPlayer/Migrations/20260830193357_ResetActorsClassifiedAt.cs` | 75.00 % (6/8) |
| `VideoWebPlayer.Client/Models/DtoSource.cs` | 75.00 % (9/12) |
| `VideoWebPlayer/Data/Entities/ContinueWatchingEntry.cs` | 75.00 % (9/12) |
| `VideoWebPlayer/Services/DiscoveryBaseUrlResolver.cs` | 75.51 % (37/49) |
| `VideoWebPlayer/Components/Shared/Media/UnlockButton.razor` | 75.56 % (68/90) |
| `VideoWebPlayer/Migrations/20260920165219_AddPlaylistBackfillMarkers.cs` | 75.61 % (31/41) |
| `VideoWebPlayer/Components/Pages/Admin/MediaSources/MediaSourceAdmin.razor` | 75.81 % (94/124) |
| `VideoWebPlayer/Services/Updates/UpdateSettingsInitializer.cs` | 76.47 % (13/17) |
| `VideoWebPlayer/Migrations/20260924103134_AddPairingBootstrapAndRefreshTokens.cs` | 76.81 % (53/69) |
| `VideoWebPlayer/Services/Authentication/IAuthService.cs` | 77.14 % (54/70) |
| `VideoWebPlayer/Components/Pages/Admin/MediaSources/MediaSourceExplorer.razor` | 77.19 % (132/171) |
| `VideoWebPlayer/Components/Layout/NavMenu.razor` | 77.53 % (69/89) |
| `VideoWebPlayer/Data/ApplicationDbContext.PlaylistBackfillMarking.cs` | 77.62 % (163/210) |
| `VideoWebPlayer/Controllers/ItemsController.cs` | 77.71 % (401/516) |
| `VideoWebPlayer/Migrations/20260905220309_NormalizePlaylistEntryMediaTypes.cs` | 77.78 % (7/9) |
| `VideoWebPlayer/Services/StaticAssetVersioner.cs` | 77.78 % (21/27) |
| `VideoWebPlayer/Services/WatchedStatusService.cs` | 78.89 % (71/90) |
| `VideoWebPlayer/Services/HomeBackgroundImage/HomeBackgroundImageGenerator.cs` | 79.25 % (126/159) |
| `VideoWebPlayer/Services/ContinueWatchingWorker.cs` | 79.49 % (31/39) |
| `VideoWebPlayer/Services/Backups/VideoWebPlayerBackupData.cs` | 79.51 % (683/859) |

## Fehlende Tests

Quelle: `Coverage-Daten`

Die folgenden 30 erfassten Quelldateien haben 0 % Zeilenabdeckung. Sie sind Bestandslücken des Projekts und nicht durch die Paketaktualisierung entstanden; generierte Artefakte, reine Konfigurationsdateien und Einstiegspunkte sind hier nicht zusätzlich aufgeführt. Die vollständige maschinelle Liste steht auch in `testevidenz/coverage-auswertung.txt`.

| Quelldatei | Beleg | Grund |
|------------|-------|-------|
| `VideoWebPlayer.Client/Models/ImpersonateRequest.cs` | 0/1 Zeilen abgedeckt | 0 % Abdeckung |
| `VideoWebPlayer/Components/Pages/Samples/Auth.razor` | 0/1 Zeilen abgedeckt | 0 % Abdeckung |
| `VideoWebPlayer/Components/Account/IdentityNoOpEmailSender.cs` | 0/4 Zeilen abgedeckt | 0 % Abdeckung |
| `VideoWebPlayer/Components/Account/Shared/RedirectToLogin.razor` | 0/5 Zeilen abgedeckt | 0 % Abdeckung |
| `VideoWebPlayer.Client/Models/DtoRecentEntry.cs` | 0/6 Zeilen abgedeckt | 0 % Abdeckung |
| `VideoWebPlayer/Components/Account/Shared/ShowRecoveryCodes.razor` | 0/6 Zeilen abgedeckt | 0 % Abdeckung |
| `VideoWebPlayer/Components/Pages/Errors/Error.razor` | 0/8 Zeilen abgedeckt | 0 % Abdeckung |
| `VideoWebPlayer/Controllers/Attributes/ConnectionCheckAttribute.cs` | 0/14 Zeilen abgedeckt | 0 % Abdeckung |
| `VideoWebPlayer/Components/Account/Pages/Manage/ResetAuthenticator.razor` | 0/17 Zeilen abgedeckt | 0 % Abdeckung |
| `VideoWebPlayer/Utils/LocalNetworkHelper.cs` | 0/17 Zeilen abgedeckt | 0 % Abdeckung |
| `VideoWebPlayer/Components/Account/Pages/ConfirmEmail.razor` | 0/20 Zeilen abgedeckt | 0 % Abdeckung |
| `VideoWebPlayer/Components/Account/Pages/ForgotPassword.razor` | 0/20 Zeilen abgedeckt | 0 % Abdeckung |
| `VideoWebPlayer/Components/Account/Pages/ResendEmailConfirmation.razor` | 0/20 Zeilen abgedeckt | 0 % Abdeckung |
| `VideoWebPlayer/Components/Account/Pages/Manage/GenerateRecoveryCodes.razor` | 0/24 Zeilen abgedeckt | 0 % Abdeckung |
| `VideoWebPlayer/Components/Account/Pages/Manage/Disable2fa.razor` | 0/25 Zeilen abgedeckt | 0 % Abdeckung |
| `VideoWebPlayer/Components/Pages/Samples/Weather.razor` | 0/27 Zeilen abgedeckt | 0 % Abdeckung |
| `VideoWebPlayer/Components/Account/Pages/LoginWithRecoveryCode.razor` | 0/28 Zeilen abgedeckt | 0 % Abdeckung |
| `VideoWebPlayer/Components/Account/Pages/Manage/Index.razor` | 0/28 Zeilen abgedeckt | 0 % Abdeckung |
| `VideoWebPlayer/Components/Account/Pages/Manage/SetPassword.razor` | 0/28 Zeilen abgedeckt | 0 % Abdeckung |
| `VideoWebPlayer/Components/Account/Pages/ResetPassword.razor` | 0/28 Zeilen abgedeckt | 0 % Abdeckung |
| `VideoWebPlayer/Services/SftpStreamWrapper.cs` | 0/28 Zeilen abgedeckt | 0 % Abdeckung |
| `VideoWebPlayer/Components/Account/Pages/ConfirmEmailChange.razor` | 0/29 Zeilen abgedeckt | 0 % Abdeckung |
| `VideoWebPlayer/Components/Account/Pages/LoginWith2fa.razor` | 0/30 Zeilen abgedeckt | 0 % Abdeckung |
| `VideoWebPlayer/Components/Account/Pages/Manage/ChangePassword.razor` | 0/30 Zeilen abgedeckt | 0 % Abdeckung |
| `VideoWebPlayer/Components/Account/Pages/Manage/DeletePersonalData.razor` | 0/32 Zeilen abgedeckt | 0 % Abdeckung |
| `VideoWebPlayer/Components/Account/Pages/Manage/TwoFactorAuthentication.razor` | 0/45 Zeilen abgedeckt | 0 % Abdeckung |
| `VideoWebPlayer/Components/Account/Pages/Manage/Email.razor` | 0/47 Zeilen abgedeckt | 0 % Abdeckung |
| `VideoWebPlayer/Components/Account/Pages/Manage/ExternalLogins.razor` | 0/71 Zeilen abgedeckt | 0 % Abdeckung |
| `VideoWebPlayer/Components/Account/Pages/Manage/EnableAuthenticator.razor` | 0/72 Zeilen abgedeckt | 0 % Abdeckung |
| `VideoWebPlayer/Components/Account/Pages/ExternalLogin.razor` | 0/97 Zeilen abgedeckt | 0 % Abdeckung |
