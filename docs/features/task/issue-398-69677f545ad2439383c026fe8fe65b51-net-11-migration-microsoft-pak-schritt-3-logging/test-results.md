# Test-Ergebnisse

## Ergebnis

**Status:** Keine Fehler

## E2E-Abdeckung

| Szenario | Test / Testklasse | Ergebnis |
|----------|-------------------|----------|
| Reale Anwendung startet und schreibt Startlogs auf Konsole und in die tagesbasierte Datei | `VideoWebPlayer.Tests.SerilogProcessTests.Application_WritesStartupLogs_ToConsoleAndFile` (`Category=OsInterface`, Release) zusätzlich zur realen Prozessabnahme | Bestanden |
| Positive und negative Mindestlevel wirken an realen Sinks | `VideoWebPlayer.Tests.SerilogConsoleTests`, `VideoWebPlayer.Tests.SerilogFileTests`; zusammen mit den Konfigurationstests 19/19 Nicht-Prozess-Serilog-Fälle in der regulären Release-Lane und 20/20 in der vollen Debug-Suite | Bestanden |

## Reale End-to-End-Abnahme

| Szenario | Durchgeführt über | Ergebnis |
|----------|-------------------|----------|
| Happy Path: Reale Anwendung protokolliert nach dem Start auf Konsole und Datei | Frischer `win-x64`-Release-Publish in `C:\Users\Martin\AppData\Local\Temp\vwp-serilog-real-abnahme-20261217-0159\app`; echter Kindprozess `dotnet VideoWebPlayer.dll` mit leer neu aufgebauter Whitelist-Umgebung über temporären .NET-Prozessstarter, asynchroner stdout/stderr-Erfassung und `Kill(entireProcessTree: true)` | Bestanden |

Nachweis der realen Abnahme: Port `51606`; stdout enthielt `Now listening on: http://127.0.0.1:51606`, `Application started.`, `Hosting environment: Testing` und exakt den erwarteten Content-Root `C:\Users\Martin\AppData\Local\Temp\vwp-serilog-real-abnahme-20261217-0159\app`; stderr war leer; weder stdout noch stderr enthielten `Unhandled exception`; `Logs\web-20261217.log` existierte mit 10.242 Bytes und enthielt dieselben Start-/Hosting-Einträge. Die Whitelist enthielt nur die im Plan benannten Laufzeit- und Testvariablen. Rohnachweise: `test-results/raw/real-e2e/`.

## Sichtprüfung der Abnahme-Screenshots

**Status:** Nicht erforderlich

Die Anforderung ändert keine UI-Szenarien; die reale Abnahme wurde ausdrücklich ohne UI durchgeführt, deshalb wurden keine Abnahme-Screenshots erzeugt.

## Zusammenfassung

- Gesamt: 6068
- Bestanden: 6064
- Fehlgeschlagen: 0
- Übersprungen: 4

Die Summen addieren die geforderten, sich fachlich überschneidenden Lanes; sie sind keine Zahl eindeutiger Tests. Lane-Ergebnisse:

- Volle ungefilterte Debug-Suite `VideoWebPlayer.Tests`: 3031 gesamt, 3029 bestanden, 0 fehlgeschlagen, 2 übersprungen, Exit-Code 0. Darin alle 20 neuen Serilog-Testfälle ausgeführt und bestanden.
- Reguläre Release-Lane `Category!=E2E&Category!=OsInterface`: 2597 gesamt/bestanden, 0 fehlgeschlagen, 0 übersprungen, Exit-Code 0. Darin 19/19 nicht prozessbezogene neue Serilog-Testfälle bestanden.
- Release-OsInterface-Lane `Category=OsInterface`: 434 gesamt, 432 bestanden, 0 fehlgeschlagen, 2 übersprungen, Exit-Code 0. Darin `SerilogProcessTests.Application_WritesStartupLogs_ToConsoleAndFile` bestanden; damit sind über Debug und getrennt über die beiden Release-Lanes alle 20 neuen Serilog-Testfälle nachgewiesen.
- `tools/MarkdownLinkCheck.Tests`: 6 gesamt/bestanden, 0 fehlgeschlagen, Exit-Code 0.
- Übersprungen in Debug/OsInterface waren dieselben zwei dokumentierten Fälle: `Run_OnUnix_SetsExecutableBit` (nur Unix) und `PairedDevice_ReportsProgressForMovieWithoutCollection_ContinueWatchingListStillLoads` (vorbestehender Produktivbefund).
- Die drei bekannt instabilen Tests `Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage`, `LiveTv_ClipRun_RendersAggregatedBlockRow_WithInlineDetail` und `Sendeplan_ClipFillBlock_ShowsBlockCardAndDetailOverlay` bestanden sowohl in der vollen Debug-Suite als auch in der Release-OsInterface-Lane jeweils im ersten Lauf; keine Einzelwiederholung nötig.
- Solution-Builds: Debug und Release jeweils 0 Warnungen/0 Fehler, Exit-Code 0. `dotnet format ... --verify-no-changes`: Exit-Code 0. Security-Scan: keine vulnerablen Pakete, Exit-Code 0. Statische Analyse mit CI-`WarningsNotAsErrors`: Exit-Code 0; der zusätzlich nichtinkrementell erzwungene Lauf zeigte 139 gemeldete Warnungen ausschließlich aus den von der CI freigestellten Bestandsdiagnostiken (`CS0436`, `CS0414`, `CS8601`-`CS8604`, `CS8618`, `CS8620`, `BL0008`) und 0 Fehler. SecretScan: bestanden. MarkdownLinkCheck: 298 Dateien/322 lokale Links bestanden (finale Kontrollausführung nach Erstellung dieser Ergebnisdatei).
- Publish-Nachweise: `win-x64` und `linux-x64` jeweils Exit-Code 0; Ausgabeverzeichnisse zum Nachweiszeitpunkt nicht leer (484 beziehungsweise 482 Dateien). Der Linux-Publish wurde wie vorgesehen erzeugt, aber nicht gestartet. Die großen Publish-/Scratch-Artefakte wurden nach Sicherung der Textnachweise entfernt.
- Rohprotokolle, TRX-Dateien, Coverage-Daten und reale Prozessnachweise liegen unter `test-results/raw/` beziehungsweise `test-results/coverage-report/`.

## Testabdeckung

**Abdeckung:** 94.3 %

Quelle: `XPlat Code Coverage` der regulären Release-Lane, ReportGenerator 5.6.3; Schwellenwert 70 % überschritten. Branch-Abdeckung: 56,3 %, Methodenabdeckung: 68,5 %. Die Dateiwerte wurden aus dem Cobertura-XML zeilenweise je Datei zusammengeführt; weil die Coverage-Lane E2E-/OsInterface-Tests ausfiltert, sind UI- und prozessnahe Dateien hier systembedingt schwächer abgedeckt als in der vollen uninstrumentierten Suite.

| Datei | Abdeckung |
|-------|-----------|
| `VideoWebPlayer.Client/Models/AuthenticationRequest.cs` | 0.0 % |
| `VideoWebPlayer.Client/Models/DtoMaxSortOrderResult.cs` | 0.0 % |
| `VideoWebPlayer.Client/Models/DtoRecentEntry.cs` | 0.0 % |
| `VideoWebPlayer.Client/Models/FavoriteEntry.cs` | 0.0 % |
| `VideoWebPlayer.Client/Models/ImpersonateRequest.cs` | 0.0 % |
| `VideoWebPlayer.Client/Models/PairingBootstrapResponse.cs` | 0.0 % |
| `VideoWebPlayer.Client/Models/PairingExchangeResponse.cs` | 0.0 % |
| `VideoWebPlayer.Client/Models/RefreshTokenRequest.cs` | 0.0 % |
| `VideoWebPlayer.Client/Models/RefreshTokenResponse.cs` | 0.0 % |
| `VideoWebPlayer.Client/Models/UnlockedUsersRequest.cs` | 0.0 % |
| `VideoWebPlayer.Client/VideoWebPlayerClient.ProgramGuide.cs` | 0.0 % |
| `VideoWebPlayer.Client/VideoWebPlayerClient.SeasonalGenres.cs` | 0.0 % |
| `VideoWebPlayer/Components/Account/IdentityComponentsEndpointRouteBuilderExtensions.cs` | 0.0 % |
| `VideoWebPlayer/Components/Account/IdentityNoOpEmailSender.cs` | 0.0 % |
| `VideoWebPlayer/Components/Account/IdentityRedirectManager.cs` | 0.0 % |
| `VideoWebPlayer/Components/Account/IdentityRevalidatingAuthenticationStateProvider.cs` | 0.0 % |
| `VideoWebPlayer/Components/Account/IdentityUserAccessor.cs` | 0.0 % |
| `VideoWebPlayer/Components/Account/Pages/ConfirmEmail.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Pages/ConfirmEmailChange.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Pages/ExternalLogin.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Pages/ForgotPassword.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Pages/Login.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Pages/LoginWith2fa.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Pages/LoginWithRecoveryCode.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Pages/Manage/ChangePassword.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Pages/Manage/DeletePersonalData.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Pages/Manage/Devices.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Pages/Manage/Disable2fa.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Pages/Manage/Email.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Pages/Manage/EnableAuthenticator.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Pages/Manage/ExternalLogins.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Pages/Manage/GenerateRecoveryCodes.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Pages/Manage/Index.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Pages/Manage/PersonalData.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Pages/Manage/ResetAuthenticator.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Pages/Manage/SetPassword.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Pages/Manage/TwoFactorAuthentication.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Pages/Register.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Pages/RegisterConfirmation.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Pages/ResendEmailConfirmation.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Pages/ResetPassword.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Shared/AccountLayout.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Shared/ManageLayout.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Shared/ManageNavMenu.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Shared/RedirectToLogin.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Shared/ShowRecoveryCodes.razor` | 0.0 % |
| `VideoWebPlayer/Components/Account/Shared/StatusMessage.razor` | 0.0 % |
| `VideoWebPlayer/Components/App.razor` | 0.0 % |
| `VideoWebPlayer/Components/Layout/MainLayout.razor` | 0.0 % |
| `VideoWebPlayer/Components/Layout/StatusTicker.razor` | 0.0 % |
| `VideoWebPlayer/Components/Pages/Actors/ActorDetails.razor` | 0.0 % |
| `VideoWebPlayer/Components/Pages/Actors/Actors.razor` | 0.0 % |
| `VideoWebPlayer/Components/Pages/Admin/AdminIndex.razor` | 0.0 % |
| `VideoWebPlayer/Components/Pages/Admin/Backups.razor` | 0.0 % |
| `VideoWebPlayer/Components/Pages/Admin/Devices.razor` | 0.0 % |
| `VideoWebPlayer/Components/Pages/Admin/MediaSources/MediaSourceAdmin.razor` | 0.0 % |
| `VideoWebPlayer/Components/Pages/Admin/MediaSources/MediaSourceAdminDetails.razor` | 0.0 % |
| `VideoWebPlayer/Components/Pages/Admin/MediaSources/MediaSourceExplorer.razor` | 0.0 % |
| `VideoWebPlayer/Components/Pages/Admin/ProgramSettings.razor` | 0.0 % |
| `VideoWebPlayer/Components/Pages/Admin/Security.razor` | 0.0 % |
| `VideoWebPlayer/Components/Pages/Admin/Updates.razor` | 0.0 % |
| `VideoWebPlayer/Components/Pages/Admin/UserManagement.razor` | 0.0 % |
| `VideoWebPlayer/Components/Pages/Errors/Error.razor` | 0.0 % |
| `VideoWebPlayer/Components/Pages/Home/Home.razor` | 0.0 % |
| `VideoWebPlayer/Components/Pages/MediaSources/MediaSourceDetails.razor` | 0.0 % |
| `VideoWebPlayer/Components/Pages/Movies/MovieCollectionDetails.razor` | 0.0 % |
| `VideoWebPlayer/Components/Pages/Samples/Auth.razor` | 0.0 % |
| `VideoWebPlayer/Components/Pages/Samples/Counter.razor` | 0.0 % |
| `VideoWebPlayer/Components/Pages/Samples/Weather.razor` | 0.0 % |
| `VideoWebPlayer/Components/Playlists/PlaylistDeleteConfirmationDialog.razor` | 0.0 % |
| `VideoWebPlayer/Components/Playlists/PlaylistSortModeConfirmationDialog.razor` | 0.0 % |
| `VideoWebPlayer/Components/Shared/Home/FavoritesList.razor` | 0.0 % |
| `VideoWebPlayer/Components/Shared/Home/RecentEntriesList.razor` | 0.0 % |
| `VideoWebPlayer/Components/Shared/Home/SeasonalGenreList.razor` | 0.0 % |
| `VideoWebPlayer/Components/Shared/Media/ActorList.razor` | 0.0 % |
| `VideoWebPlayer/Components/Shared/Media/UnlockButton.razor` | 0.0 % |
| `VideoWebPlayer/Components/Shared/Media/WatchedIndicator.razor` | 0.0 % |
| `VideoWebPlayer/Controllers/AdminSourcesController.cs` | 0.0 % |
| `VideoWebPlayer/Controllers/Attributes/BearerTokenCheckAttribute.cs` | 0.0 % |
| `VideoWebPlayer/Controllers/Attributes/ConnectionCheckAttribute.cs` | 0.0 % |
| `VideoWebPlayer/Controllers/AuthController.cs` | 0.0 % |
| `VideoWebPlayer/Controllers/BackupsController.cs` | 0.0 % |
| `VideoWebPlayer/Controllers/ContinueWatchingController.cs` | 0.0 % |
| `VideoWebPlayer/Controllers/FavoritesController.cs` | 0.0 % |
| `VideoWebPlayer/Controllers/HealthController.cs` | 0.0 % |
| `VideoWebPlayer/Controllers/HomeController.cs` | 0.0 % |
| `VideoWebPlayer/Controllers/InternalMediaStreamController.cs` | 0.0 % |
| `VideoWebPlayer/Controllers/PairingController.cs` | 0.0 % |
| `VideoWebPlayer/Controllers/SourceGenresController.cs` | 0.0 % |
| `VideoWebPlayer/Controllers/SourceIconsController.cs` | 0.0 % |
| `VideoWebPlayer/Controllers/UnlockedMediaController.cs` | 0.0 % |
| `VideoWebPlayer/Data/ApplicationUserClaimsPrincipalFactory.cs` | 0.0 % |
| `VideoWebPlayer/Data/MediaSourceIcon.cs` | 0.0 % |
| `VideoWebPlayer/Events/MediaSourceCreatedEvent.cs` | 0.0 % |
| `VideoWebPlayer/Events/MediaSourceUpdatedEvent.cs` | 0.0 % |
| `VideoWebPlayer/Extensions/AutoUpdateExtensions.cs` | 0.0 % |
| `VideoWebPlayer/Extensions/WebApplicationExtensions.cs` | 0.0 % |
| `VideoWebPlayer/Hubs/MediaUpdateHub.cs` | 0.0 % |
| `VideoWebPlayer/Program.cs` | 0.0 % |
| `VideoWebPlayer/Services/Authentication/InternalVideoWebPlayerClient.cs` | 0.0 % |
| `VideoWebPlayer/Services/Backups/ManualBackupJobService.cs` | 0.0 % |
| `VideoWebPlayer/Services/Backups/VideoWebPlayerBackupDataSource.cs` | 0.0 % |
| `VideoWebPlayer/Services/Backups/VideoWebPlayerBackupRestoreGuard.cs` | 0.0 % |
| `VideoWebPlayer/Services/ContinueWatchingWorker.cs` | 0.0 % |
| `VideoWebPlayer/Services/DataUpgradeManager.cs` | 0.0 % |
| `VideoWebPlayer/Services/DemoData/DemoMediaContentMaterializer.cs` | 0.0 % |
| `VideoWebPlayer/Services/DemoData/FileSystemDemoDataSetService.cs` | 0.0 % |
| `VideoWebPlayer/Services/DemoData/IDemoDataSetService.cs` | 0.0 % |
| `VideoWebPlayer/Services/EpisodeBackgroundImage/EpisodeBackgroundImageOptionsValidator.cs` | 0.0 % |
| `VideoWebPlayer/Services/FirstUserRedirectMiddleware.cs` | 0.0 % |
| `VideoWebPlayer/Services/InternalConnectionService.cs` | 0.0 % |
| `VideoWebPlayer/Services/SftpStreamWrapper.cs` | 0.0 % |
| `VideoWebPlayer/Services/UdpDiscoveryListener.cs` | 0.0 % |
| `VideoWebPlayer/Services/Updates/UpdateHostEnvironment.cs` | 0.0 % |
| `VideoWebPlayer/Services/Updates/UpdateSettingsInitializer.cs` | 0.0 % |
| `VideoWebPlayer/Services/WhitelistIpMiddleware.cs` | 0.0 % |
| `VideoWebPlayer/Services/WhitelistIpMiddlewareExtensions.cs` | 0.0 % |
| `VideoWebPlayer/Utils/LocalNetworkHelper.cs` | 0.0 % |
| `VideoWebPlayer/ViewModels/MediaSourceDetailsViewModel.cs` | 0.0 % |
| `VideoWebPlayer/Components/Pages/TV/TVShowDetails.razor` | 0.3 % |
| `VideoWebPlayer/Services/SftpMediaSourceReader.cs` | 1.4 % |
| `VideoWebPlayer/Services/FfmpegToolDownloadService.cs` | 6.6 % |
| `VideoWebPlayer.Client/VideoWebPlayerClient.Playlists.cs` | 9.1 % |
| `VideoWebPlayer.Client/VideoWebPlayerClient.Pairing.cs` | 9.5 % |
| `VideoWebPlayer/Services/FavoritesService.cs` | 15.2 % |
| `VideoWebPlayer.Client/VideoWebPlayerClient.cs` | 17.6 % |
| `VideoWebPlayer/Components/Playlists/PlaylistForm.razor` | 18.8 % |
| `VideoWebPlayer/Components/Playlists/PlaylistDeletePendingState.cs` | 20.0 % |
| `VideoWebPlayer/Controllers/Exceptions/ForbiddenAccessException.cs` | 33.3 % |
| `VideoWebPlayer/Controllers/Exceptions/RecordNotFoundException.cs` | 33.3 % |
| `VideoWebPlayer/Extensions/JSRuntimeExtensions.cs` | 33.3 % |
| `VideoWebPlayer/Services/Exceptions/ContinueWatchingConfirmationRequiredException.cs` | 33.3 % |
| `VideoWebPlayer/Services/Exceptions/DiscoveryUrlValidationException.cs` | 33.3 % |
| `VideoWebPlayer/Services/Exceptions/ManualSortOrderConfirmationRequiredException.cs` | 33.3 % |
| `VideoWebPlayer/Services/Exceptions/PlaylistAccessDeniedException.cs` | 33.3 % |
| `VideoWebPlayer/Services/Exceptions/PlaylistNameAlreadyExistsException.cs` | 33.3 % |
| `VideoWebPlayer/Services/Exceptions/PlaylistNotInManualSortModeException.cs` | 33.3 % |
| `VideoWebPlayer/Services/Exceptions/UploadedCoverReplacementConfirmationRequiredException.cs` | 33.3 % |
| `VideoWebPlayer/Components/Shared/Media/MediaBox.razor` | 35.8 % |
| `VideoWebPlayer/Migrations/20260830194227_UpdateMediaItemNavigations.cs` | 37.8 % |
| `VideoWebPlayer/Controllers/PicturesController.cs` | 39.0 % |
| `VideoWebPlayer/Migrations/20260307042726_RemoveMediaSourceTextIcon.cs` | 40.0 % |
| `VideoWebPlayer/Services/Updates/VideoWebPlayerUpdateSourceFactory.cs` | 42.9 % |
| `VideoWebPlayer/Services/MdnsAdvertiserWorker.cs` | 43.6 % |
| `VideoWebPlayer/Services/Authentication/IAuthService.cs` | 44.1 % |
| `VideoWebPlayer/Components/Account/Pages/Shared/LoginForm.razor` | 44.4 % |
| `VideoWebPlayer/Components/Playlists/PlaylistGenreEditor.razor` | 44.7 % |
| `VideoWebPlayer/Components/Playlists/PlaylistFormState.cs` | 45.5 % |
| `VideoWebPlayer/Migrations/20260830182331_MakePictureMediaItemIdNullable.cs` | 45.9 % |
| `VideoWebPlayer/Migrations/20250810141338_UpdateMediaModels2.cs` | 47.7 % |
| `VideoWebPlayer.Client/Models/DtoSource.cs` | 50.0 % |
| `VideoWebPlayer/Controllers/MediaFileContentTypes.cs` | 50.0 % |
| `VideoWebPlayer/Data/Entities/WatchedEntry.cs` | 50.0 % |
| `VideoWebPlayer/Data/GenreName.cs` | 50.0 % |
| `VideoWebPlayer/Data/MediaSourceUser.cs` | 50.0 % |
| `VideoWebPlayer/Data/MovieGenre.cs` | 50.0 % |
| `VideoWebPlayer/Data/PlaylistGenre.cs` | 50.0 % |
| `VideoWebPlayer/Data/ProgramClipGroupItem.cs` | 50.0 % |
| `VideoWebPlayer/Data/ProgramRuleMediaSource.cs` | 50.0 % |
| `VideoWebPlayer/Data/TVShowGenre.cs` | 50.0 % |
| `VideoWebPlayer/Data/TvSenderUserAccess.cs` | 50.0 % |
| `VideoWebPlayer/Migrations/20250817090813_UpdateMediaModels21.cs` | 50.0 % |
| `VideoWebPlayer/Migrations/20260810152703_RenameEpisodeBackgroundImageColumns.cs` | 50.0 % |
| `VideoWebPlayer/Services/RecentEntryService.cs` | 50.5 % |
| `VideoWebPlayer/Services/Backups/RestoreInProgressMiddleware.cs` | 52.9 % |
| `VideoWebPlayer/Migrations/20261022190000_AddProgramRuleCursorStrandKey.cs` | 53.8 % |
| `VideoWebPlayer/Services/GenreService.cs` | 53.8 % |
| `VideoWebPlayer/Services/EventManager.cs` | 54.1 % |
| `VideoWebPlayer/Migrations/20250810140938_UpdateMediaModels1.cs` | 54.6 % |
| `VideoWebPlayer/Services/UnlockedMediaService.cs` | 56.5 % |
| `VideoWebPlayer/Services/FfprobeMediaDurationProbe.cs` | 58.0 % |
| `VideoWebPlayer/Services/MediaUpdateNotificationService.cs` | 58.7 % |
| `VideoWebPlayer/Data/TVShowEpisode.cs` | 58.8 % |
| `VideoWebPlayer/Migrations/20260907043451_AddSortOrderToPlaylistEntries.cs` | 58.8 % |
| `VideoWebPlayer/Migrations/20260913154406_AddPlaylistIdToContinueWatchingEntry.cs` | 59.3 % |
| `VideoWebPlayer/Migrations/20250814180536_UpdateMediaModels8.cs` | 60.0 % |
| `VideoWebPlayer/Migrations/20250816072812_UpdateMediaModels13.cs` | 60.0 % |
| `VideoWebPlayer/Migrations/20260305091241_AddMediaSourceIcon.cs` | 60.0 % |
| `VideoWebPlayer/Migrations/20261005171612_AddSetupDiscoveryPublicBaseUrl.cs` | 60.0 % |
| `VideoWebPlayer/Migrations/20261021033436_AddMediaItemDuration.cs` | 60.0 % |
| `VideoWebPlayer/Migrations/20261026154346_AddSetupLiveStreamStandbyMediaItem.cs` | 60.0 % |
| `VideoWebPlayer/Services/ProgramGuideEntryText.cs` | 60.0 % |
| `VideoWebPlayer/Migrations/20250816071104_UpdateMediaModels12.cs` | 61.1 % |
| `VideoWebPlayer/Migrations/20250817132350_UpdateMediaModels22.cs` | 61.1 % |
| `VideoWebPlayer/Components/Pages/Admin/TVSenderAdminClipGroups.razor` | 61.3 % |
| `VideoWebPlayer/Services/Backups/VideoWebPlayerBackupFacade.cs` | 61.4 % |
| `VideoWebPlayer/Controllers/ActorsController.cs` | 61.5 % |
| `VideoWebPlayer/Migrations/20260810144513_AddPictureGeneratedBackgroundProperties.cs` | 61.5 % |
| `VideoWebPlayer/Components/Pages/Admin/TVSenderAdmin.razor` | 61.7 % |
| `VideoWebPlayer/Migrations/20250817135431_UpdateMediaModels23.cs` | 61.9 % |
| `VideoWebPlayer/Migrations/20260914210317_AddPlaylistCoverFields.cs` | 62.0 % |
| `VideoWebPlayer/Migrations/20261025181945_AddAgeRatings.cs` | 62.1 % |
| `VideoWebPlayer/Migrations/20250814162930_UpdateMediaModels7.cs` | 62.3 % |
| `VideoWebPlayer/Migrations/20250812173712_UpdateMediaModels5.cs` | 62.4 % |
| `VideoWebPlayer/Migrations/20261028185914_AddProgramRuleValidity.cs` | 62.7 % |
| `VideoWebPlayer/Migrations/20260810144442_AddEpisodeBackgroundImageProperties.cs` | 62.8 % |
| `VideoWebPlayer/Migrations/20250817074737_UpdateMediaModels19.cs` | 63.2 % |
| `VideoWebPlayer/Components/Playlists/PlaylistDetail.razor` | 63.4 % |
| `VideoWebPlayer/Migrations/20250815153324_UpdateMediaModels10.cs` | 63.6 % |
| `VideoWebPlayer/Migrations/20250817060241_UpdateMediaModels16.cs` | 63.6 % |
| `VideoWebPlayer/Migrations/20250818183736_UpdateMediaModels24.cs` | 63.6 % |
| `VideoWebPlayer/Migrations/20260225191438_AddMediaCollectionClassifyable.cs` | 63.6 % |
| `VideoWebPlayer/Migrations/20260810051034_AddApplicationTitleToSetup.cs` | 63.6 % |
| `VideoWebPlayer/Migrations/20260827164650_AddContinueWatchingEndThresholdSeconds.cs` | 63.6 % |
| `VideoWebPlayer/Migrations/20260920024035_AddPlaylistIsPublic.cs` | 63.6 % |
| `VideoWebPlayer/Migrations/20260922180232_AddMediaSourceSourceType.cs` | 63.6 % |
| `VideoWebPlayer/Migrations/20261004173814_AddSetupMdnsAdvertisementEnabled.cs` | 63.6 % |
| `VideoWebPlayer/Migrations/20261021053951_AddProgramSlotStatus.cs` | 63.6 % |
| `VideoWebPlayer/Migrations/20261021122743_AddMediaItemDurationProbeAttempts.cs` | 63.6 % |
| `VideoWebPlayer/Migrations/20261022074936_AddMovieMediaItemIsTrailer.cs` | 63.6 % |
| `VideoWebPlayer/Migrations/20261023050115_AddSetupTvSenderEnabled.cs` | 63.6 % |
| `VideoWebPlayer/Migrations/20261026054645_AddMediaSourceHiddenInMenu.cs` | 63.6 % |
| `VideoWebPlayer/Migrations/20261027051751_AddSetupProgramScheduleContentScope.cs` | 63.6 % |
| `VideoWebPlayer/Migrations/20261027093212_AddProgramSlotIsClipFill.cs` | 63.6 % |
| `VideoWebPlayer/Migrations/20261108204836_AddSetupTvSenderOnAir.cs` | 63.6 % |
| `VideoWebPlayer/Migrations/20261021065049_AddSetupLiveStreamSettings.cs` | 64.3 % |
| `VideoWebPlayer/Migrations/20250810082431_AddIsAdminToApplicationUser.cs` | 65.0 % |
| `VideoWebPlayer/Migrations/20250813051648_UpdateMediaModels6.cs` | 65.0 % |
| `VideoWebPlayer/Migrations/20260307073741_AddScanSettingsToSetup.cs` | 65.0 % |
| `VideoWebPlayer/Migrations/20260913160621_FixContinueWatchingEntryNullPlaylistUniqueness.cs` | 65.0 % |
| `VideoWebPlayer/Components/Layout/NavMenu.razor` | 65.5 % |
| `VideoWebPlayer/Migrations/20260831050031_AddActorRoleAndOrder.cs` | 65.8 % |
| `VideoWebPlayer/Migrations/20260820183537_AddManualMetadataEditFlag.cs` | 66.0 % |
| `VideoWebPlayer/Migrations/20261027130009_AddProgramScheduleAgeWindows.cs` | 66.0 % |
| `VideoWebPlayer/Components/Pages/Admin/GenreAdmin.razor` | 66.1 % |
| `VideoWebPlayer/Services/HomeBackgroundImage/HomeBackgroundImageGenerator.cs` | 66.4 % |
| `VideoWebPlayer/Data/PlaylistEntryExclusion.cs` | 66.7 % |
| `VideoWebPlayer/Data/UnlockedMediaEntry.cs` | 66.7 % |
| `VideoWebPlayer/Extensions/SerilogSetupExtensions.cs` | 66.7 % |
| `VideoWebPlayer/Migrations/20250817063844_UpdateMediaModels18.cs` | 67.6 % |
| `VideoWebPlayer/Data/ApplicationDbContext.cs` | 67.8 % |
| `VideoWebPlayer/Services/StaticAssetVersioner.cs` | 68.4 % |
| `VideoWebPlayer/Migrations/20261025073905_AddSetupsSingleRowIndex.cs` | 68.8 % |
| `VideoWebPlayer/Migrations/20260822103156_AddContinueWatchingListOrder.cs` | 69.6 % |
| `VideoWebPlayer/Services/LoginIpBlockService.cs` | 70.2 % |
| `VideoWebPlayer/Controllers/ItemsController.cs` | 70.5 % |
| `VideoWebPlayer/Migrations/20260305103130_AddMediaSourceIconUpload.cs` | 70.7 % |
| `VideoWebPlayer/Controllers/SourcesController.cs` | 70.8 % |
| `VideoWebPlayer/Services/IProgramScheduleService.cs` | 71.0 % |
| `VideoWebPlayer/Services/Backups/VideoWebPlayerBackupDataFactory.cs` | 71.4 % |
| `VideoWebPlayer/Services/LiveStreamWorker.cs` | 71.9 % |
| `VideoWebPlayer/Services/MediaSourceScanService.cs` | 71.9 % |
| `VideoWebPlayer/Components/Shared/Media/VideoPlayer.razor` | 72.3 % |
| `VideoWebPlayer/Extensions/ServiceCollectionExtensions.cs` | 72.6 % |
| `VideoWebPlayer/Data/Genre.cs` | 72.7 % |
| `VideoWebPlayer/Services/LocalMediaSourceReader.cs` | 73.5 % |
| `VideoWebPlayer/Components/Playlists/PlaylistEntriesList.razor` | 74.4 % |
| `VideoWebPlayer/Data/Entities/ContinueWatchingEntry.cs` | 75.0 % |
| `VideoWebPlayer/Data/ProgramRuleClipGroup.cs` | 75.0 % |
| `VideoWebPlayer/Data/ProgramRuleGenre.cs` | 75.0 % |
| `VideoWebPlayer/Migrations/20250812164844_UpdateMediaModels4.cs` | 75.0 % |
| `VideoWebPlayer/Utils/VideoFileExtensions.cs` | 75.0 % |
| `VideoWebPlayer/Extensions/LocalConfigurationExtensions.cs` | 76.0 % |
| `VideoWebPlayer/Services/Backups/BackupOperationHistoryService.cs` | 76.2 % |
| `VideoWebPlayer/Services/LiveStreamStandbySegmenter.cs` | 76.5 % |
| `VideoWebPlayer/Data/ApplicationDbContext.PlaylistBackfillMarking.cs` | 76.8 % |
| `VideoWebPlayer/Migrations/20260920165219_AddPlaylistBackfillMarkers.cs` | 76.9 % |
| `VideoWebPlayer/Migrations/20260924103134_AddPairingBootstrapAndRefreshTokens.cs` | 77.6 % |
| `VideoWebPlayer/Services/WatchedStatusService.cs` | 77.9 % |
| `VideoWebPlayer/Services/DiscoveryBaseUrlResolver.cs` | 78.0 % |
| `VideoWebPlayer/Services/Backups/VideoWebPlayerBackupData.cs` | 78.8 % |
| `VideoWebPlayer/Services/PlaylistBackfillWorker.cs` | 79.4 % |

## Fehlende Tests

Quelle: `Coverage-Daten`

Hinweis zur Einordnung: Diese Liste folgt der vorgeschriebenen Coverage-Auswertung der regulären Release-Lane. Sie bedeutet nicht zwingend, dass keine E2E- oder OsInterface-Tests existieren; diese Lane ist von der Coverage-Messung ausdrücklich ausgeschlossen. Generierte Dateien, Konfigurationsdateien und der Einstiegspunkt `VideoWebPlayer/Program.cs` sind nicht als fehlende Tests geführt.

- `VideoWebPlayer.Client/Models/AuthenticationRequest.cs` — 0 % Abdeckung
- `VideoWebPlayer.Client/Models/DtoMaxSortOrderResult.cs` — 0 % Abdeckung
- `VideoWebPlayer.Client/Models/DtoRecentEntry.cs` — 0 % Abdeckung
- `VideoWebPlayer.Client/Models/FavoriteEntry.cs` — 0 % Abdeckung
- `VideoWebPlayer.Client/Models/ImpersonateRequest.cs` — 0 % Abdeckung
- `VideoWebPlayer.Client/Models/PairingBootstrapResponse.cs` — 0 % Abdeckung
- `VideoWebPlayer.Client/Models/PairingExchangeResponse.cs` — 0 % Abdeckung
- `VideoWebPlayer.Client/Models/RefreshTokenRequest.cs` — 0 % Abdeckung
- `VideoWebPlayer.Client/Models/RefreshTokenResponse.cs` — 0 % Abdeckung
- `VideoWebPlayer.Client/Models/UnlockedUsersRequest.cs` — 0 % Abdeckung
- `VideoWebPlayer.Client/VideoWebPlayerClient.ProgramGuide.cs` — 0 % Abdeckung
- `VideoWebPlayer.Client/VideoWebPlayerClient.SeasonalGenres.cs` — 0 % Abdeckung
- `VideoWebPlayer/Components/Account/IdentityComponentsEndpointRouteBuilderExtensions.cs` — 0 % Abdeckung
- `VideoWebPlayer/Components/Account/IdentityNoOpEmailSender.cs` — 0 % Abdeckung
- `VideoWebPlayer/Components/Account/IdentityRedirectManager.cs` — 0 % Abdeckung
- `VideoWebPlayer/Components/Account/IdentityRevalidatingAuthenticationStateProvider.cs` — 0 % Abdeckung
- `VideoWebPlayer/Components/Account/IdentityUserAccessor.cs` — 0 % Abdeckung
- `VideoWebPlayer/Components/Account/Pages/ConfirmEmail.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Account/Pages/ConfirmEmailChange.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Account/Pages/ExternalLogin.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Account/Pages/ForgotPassword.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Account/Pages/Login.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Account/Pages/LoginWith2fa.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Account/Pages/LoginWithRecoveryCode.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Account/Pages/Manage/ChangePassword.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Account/Pages/Manage/DeletePersonalData.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Account/Pages/Manage/Devices.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Account/Pages/Manage/Disable2fa.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Account/Pages/Manage/Email.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Account/Pages/Manage/EnableAuthenticator.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Account/Pages/Manage/ExternalLogins.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Account/Pages/Manage/GenerateRecoveryCodes.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Account/Pages/Manage/Index.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Account/Pages/Manage/PersonalData.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Account/Pages/Manage/ResetAuthenticator.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Account/Pages/Manage/SetPassword.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Account/Pages/Manage/TwoFactorAuthentication.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Account/Pages/Register.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Account/Pages/RegisterConfirmation.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Account/Pages/ResendEmailConfirmation.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Account/Pages/ResetPassword.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Account/Shared/AccountLayout.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Account/Shared/ManageLayout.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Account/Shared/ManageNavMenu.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Account/Shared/RedirectToLogin.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Account/Shared/ShowRecoveryCodes.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Account/Shared/StatusMessage.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/App.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Layout/MainLayout.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Layout/StatusTicker.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Pages/Actors/ActorDetails.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Pages/Actors/Actors.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Pages/Admin/AdminIndex.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Pages/Admin/Backups.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Pages/Admin/Devices.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Pages/Admin/MediaSources/MediaSourceAdmin.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Pages/Admin/MediaSources/MediaSourceAdminDetails.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Pages/Admin/MediaSources/MediaSourceExplorer.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Pages/Admin/ProgramSettings.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Pages/Admin/Security.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Pages/Admin/Updates.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Pages/Admin/UserManagement.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Pages/Errors/Error.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Pages/Home/Home.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Pages/MediaSources/MediaSourceDetails.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Pages/Movies/MovieCollectionDetails.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Pages/Samples/Auth.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Pages/Samples/Counter.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Pages/Samples/Weather.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Playlists/PlaylistDeleteConfirmationDialog.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Playlists/PlaylistSortModeConfirmationDialog.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Shared/Home/FavoritesList.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Shared/Home/RecentEntriesList.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Shared/Home/SeasonalGenreList.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Shared/Media/ActorList.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Shared/Media/UnlockButton.razor` — 0 % Abdeckung
- `VideoWebPlayer/Components/Shared/Media/WatchedIndicator.razor` — 0 % Abdeckung
- `VideoWebPlayer/Controllers/AdminSourcesController.cs` — 0 % Abdeckung
- `VideoWebPlayer/Controllers/Attributes/BearerTokenCheckAttribute.cs` — 0 % Abdeckung
- `VideoWebPlayer/Controllers/Attributes/ConnectionCheckAttribute.cs` — 0 % Abdeckung
- `VideoWebPlayer/Controllers/AuthController.cs` — 0 % Abdeckung
- `VideoWebPlayer/Controllers/BackupsController.cs` — 0 % Abdeckung
- `VideoWebPlayer/Controllers/ContinueWatchingController.cs` — 0 % Abdeckung
- `VideoWebPlayer/Controllers/FavoritesController.cs` — 0 % Abdeckung
- `VideoWebPlayer/Controllers/HealthController.cs` — 0 % Abdeckung
- `VideoWebPlayer/Controllers/HomeController.cs` — 0 % Abdeckung
- `VideoWebPlayer/Controllers/InternalMediaStreamController.cs` — 0 % Abdeckung
- `VideoWebPlayer/Controllers/PairingController.cs` — 0 % Abdeckung
- `VideoWebPlayer/Controllers/SourceGenresController.cs` — 0 % Abdeckung
- `VideoWebPlayer/Controllers/SourceIconsController.cs` — 0 % Abdeckung
- `VideoWebPlayer/Controllers/UnlockedMediaController.cs` — 0 % Abdeckung
- `VideoWebPlayer/Data/ApplicationUserClaimsPrincipalFactory.cs` — 0 % Abdeckung
- `VideoWebPlayer/Data/MediaSourceIcon.cs` — 0 % Abdeckung
- `VideoWebPlayer/Events/MediaSourceCreatedEvent.cs` — 0 % Abdeckung
- `VideoWebPlayer/Events/MediaSourceUpdatedEvent.cs` — 0 % Abdeckung
- `VideoWebPlayer/Extensions/AutoUpdateExtensions.cs` — 0 % Abdeckung
- `VideoWebPlayer/Extensions/WebApplicationExtensions.cs` — 0 % Abdeckung
- `VideoWebPlayer/Hubs/MediaUpdateHub.cs` — 0 % Abdeckung
- `VideoWebPlayer/Services/Authentication/InternalVideoWebPlayerClient.cs` — 0 % Abdeckung
- `VideoWebPlayer/Services/Backups/ManualBackupJobService.cs` — 0 % Abdeckung
- `VideoWebPlayer/Services/Backups/VideoWebPlayerBackupDataSource.cs` — 0 % Abdeckung
- `VideoWebPlayer/Services/Backups/VideoWebPlayerBackupRestoreGuard.cs` — 0 % Abdeckung
- `VideoWebPlayer/Services/ContinueWatchingWorker.cs` — 0 % Abdeckung
- `VideoWebPlayer/Services/DataUpgradeManager.cs` — 0 % Abdeckung
- `VideoWebPlayer/Services/DemoData/DemoMediaContentMaterializer.cs` — 0 % Abdeckung
- `VideoWebPlayer/Services/DemoData/FileSystemDemoDataSetService.cs` — 0 % Abdeckung
- `VideoWebPlayer/Services/DemoData/IDemoDataSetService.cs` — 0 % Abdeckung
- `VideoWebPlayer/Services/EpisodeBackgroundImage/EpisodeBackgroundImageOptionsValidator.cs` — 0 % Abdeckung
- `VideoWebPlayer/Services/FirstUserRedirectMiddleware.cs` — 0 % Abdeckung
- `VideoWebPlayer/Services/InternalConnectionService.cs` — 0 % Abdeckung
- `VideoWebPlayer/Services/SftpStreamWrapper.cs` — 0 % Abdeckung
- `VideoWebPlayer/Services/UdpDiscoveryListener.cs` — 0 % Abdeckung
- `VideoWebPlayer/Services/Updates/UpdateHostEnvironment.cs` — 0 % Abdeckung
- `VideoWebPlayer/Services/Updates/UpdateSettingsInitializer.cs` — 0 % Abdeckung
- `VideoWebPlayer/Services/WhitelistIpMiddleware.cs` — 0 % Abdeckung
- `VideoWebPlayer/Services/WhitelistIpMiddlewareExtensions.cs` — 0 % Abdeckung
- `VideoWebPlayer/Utils/LocalNetworkHelper.cs` — 0 % Abdeckung
- `VideoWebPlayer/ViewModels/MediaSourceDetailsViewModel.cs` — 0 % Abdeckung
