← [Zurück zu den OS-Schnittstellen-Tests](os-interface-tests.md#event-collection-audit-issue-403-2026-12-27)

# Event-/Collection-Audit: vollständiges Inventar (Issue 403)

Technischer Audit vom 2026-12-27. Ausgangsstand: `4311f53e47b1295d501616bf283b5eb7bb98734b`; Umsetzung: `9ec89cdfcfb85e606400021bf4f11da649a32ae6` (Übergabestand `cf66bc33`). Quellpfade und Zeilen im Inventar beziehen sich auf den Ausgangsstand und können im aktuellen Code verschoben sein. Die Quellen bleiben über `git show 4311f53e:VideoWebPlayer.Tests/<Datei>.cs` lesbar.

Umfang: **446 effektiv mit OsInterface und ohne Flaky markierte Testmethoden in 98 Klassen**, einschließlich Klassen-/Methodenattribute, Basisketten und gemeinsam genutzter Fixtures. Theory-Datenzeilen zählen jeweils als eine Methode. Einziger bereits quarantänisierter Ausschluss im Ausgangsstand: `TvSenderOnAirE2ETests.Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage`; seine zusätzliche Bildkorrektur steht im verlinkten Haupttext. Warmup gehört zum Ausgangsinventar und erhält erst durch diese Änderung Flaky. Die Basisklassen haben keine eigenen Testmethoden; ihre gemeinsam genutzten Eventpfade wurden mitbetrachtet.

Dies ist eine statische Prüfung auf von Events mutierte Collections mit Assertion-/Diagnose-Lesern. Sie belegt weder die allgemeine Flake-Freiheit noch erfolgreiche Ausführung aller inventarisierten Methoden. Runtime-Discovery war bei der ersten Bestandsaufnahme wegen fehlenden Zugriffs auf NuGet.Config nicht verfügbar; das Inventar ist deshalb ausdrücklich quellenbasiert. Spätere Testabnahme und Re-Entry sind getrennte Nachweise. Der Snapshot schützt Enumeration, während nur der geordnete Abschluss eines Beobachtungsfensters auch bereits zugelassene Aufnahmen vollständig abwartet. Diagnose-Snapshots werden weiterhin am bisherigen Leserzeitpunkt genommen; sie versprechen keine Beobachtung nach der Assertion.

## Befunde und Maßnahmen

Jede Inventarmethode verweist auf genau eine Gruppe. „Fixture“ bedeutet einen geänderten gemeinsam genutzten Pfad, keine neue Assertion in jeder Methode. Unabhängige OS-/Timing-Probleme und zusätzliche Flaky-Kandidaten wurden durch diesen Collection-Audit nicht belegt; es wurde keine weitere Quarantäne daraus abgeleitet.

| Gruppe | Methoden | Entscheidung | Befund / Maßnahme |
|---|---:|---|---|
| G1 | 1 | Bewusst unverändert | ConcurrentQueue, benannter Handler und finally-Abmeldung bereits vorhanden; kein Live-List-Race. |
| G2 | 2 | Bewusst unverändert | Einzelergebnis per TCS statt mutabler Collection; kein Race. Vorhandene Handlerlebensdauer/Seitencleanup ausreichend für diesen unveränderten Pfad. |
| G3 | 405 | Bewusst unverändert | Keine Event-Abonnements und kein Event-/Collection-Lesepfad; kein entsprechender Race. |
| G4 | 2 | Bewusst unverändert | Nur Event-Schreiber, keinerlei Leser; kein Enumerationsrace und kein fachlicher Nutzen einer Puffer-Migration. |
| G5 | 1 | Migriert | Aktive Response-Liste wird assertiert; sichere Aufnahme/Snapshot und finally bis nach Bildassertions. |
| G6 | 1 | Migriert | Gepaarte Response-Aufnahme, vollständiges Fenster, finale 404-Assertion, finally-Abmeldung; gezieltes Flaky. |
| G7 | 11 | Migriert (Fixture) | Gemeinsame Event-Schreiber und tatsächliche Assertion-/Diagnose-Leser sicher synchronisieren. |
| G8 | 7 | Migriert (Fixture) | Gemeinsame Schreiber migrieren; nur mobile Methode liest SevereErrors. Andere Methoden erhalten keine neue Assertion. |
| G9 | 16 | Migriert (Fixture) | Setup-Fehlerdiagnose kann noch aktive Event-Liste enumerieren; Snapshot auch im Fehlerpfad. Interlocked/Route-TCS unverändert. |

## Ausführungsnachweise und Grenzen

Die [unabhängige fachliche Abnahme](../../projects/task/issue-403-90477bfa40de4f94807ea8085c93f138-osinterface-lane-livetvwarmupp/acceptance-schritt-1.md) dokumentiert einen selbst ausgeführten Fokus mit 96/96 bestandenen Tests ohne Skips: elf geänderte Browserklassen (61 Tests), sieben Pufferregressionen, zwei Flaky-Konventionen und 26 Chromium-Tests. Fünf erwartete Fehler bei vier Schutzmutationen sowie ein anschließender Grünlauf mit 45/45 sichern die Schutzwirkung ab. Die vollständige Hauptsuite wurde vom Prüfer anhand übernommener TRX/Logs geprüft: 3109 bestanden, keine Fehler, zwei vorhandene Skips (Continue-Watching-Befund und Unix-Dateirechte unter Windows). Das sind keine zehn erfolgreichen enthaltenen OS-Primärläufe und damit kein Re-Entry-Nachweis. Der neue Warmup-Flaky-Grund und die verbindliche Zehn-Primärläufe-Regel stehen im Haupttext; die Markierung bleibt bis zu diesem getrennten Nachweis bestehen.
## Vollständiges Inventar

Je Klasse sind Quellpfad und anschließend Methodenname, Ausgangszeile und Befundgruppe angegeben. Der vollqualifizierte Testname ergibt sich aus Klasse und Methode.

### AboutPageE2ETests

Quelle: `VideoWebPlayer.Tests/AboutPageE2ETests.cs`.

- `AboutPage_ReturnsFirstStepsAndGitHubLink` — Zeile 40, G3.

### AccountRegisterPageE2ETests

Quelle: `VideoWebPlayer.Tests/AccountRegisterPageE2ETests.cs`.

- `RegisterValidData_ShowsConfirmationAndLink` — Zeile 60, G3.
- `RegisterMismatchedPasswords_ShowsValidationAndNoUser` — Zeile 103, G3.

### AgeRatingE2ETests

Quelle: `VideoWebPlayer.Tests/AgeRatingE2ETests.cs`.

- `MovieNfoRating_ShowsBadgeOnMovieDetails` — Zeile 128, G3.
- `TvShowNfoRating_ShowsBadge_AndEpisodeInheritsIt` — Zeile 140, G3.
- `Admin_SetsAgeRating_ViaEditDropdown` — Zeile 156, G3.

### AntiforgerySsrHttpTests

Quelle: `VideoWebPlayer.Tests/AntiforgerySsrHttpTests.cs`.

- `RegisterPostWithoutToken_Returns400AndCreatesNoUser` — Zeile 26, G3.
- `RegisterPostWithValidTokenAndCrossSiteHeaders_RedirectsBecauseTokenValidationIsAuthoritative` — Zeile 47, G3.
- `RegisterPostWithValidToken_RedirectsToConfirmationAndCreatesUser` — Zeile 68, G3.

### ApiDocumentationContractTests_Runtime

Quelle: `VideoWebPlayer.Tests/ApiDocumentationContractTests_Runtime.cs`.

- `MauiLogin_RejectsNonMauiApiTokens` — Zeile 54, G3.
- `MauiContract_RuntimeLoginHealthAndAuthenticatedRead_Succeeds` — Zeile 74, G3.
- `PlaylistWalkthrough_SignInCreateAddPlayNext_MatchesDocumentedContract` — Zeile 102, G3.
- `SessionEndpoints_BootstrapRefreshLogout_MatchDocumentedContract` — Zeile 156, G3.

### AuthenticationAuthorizationHttpTests

Quelle: `VideoWebPlayer.Tests/AuthenticationAuthorizationHttpTests.cs`.

- `ItemsWithoutAuthorization_ReturnsProblemDetails401` — Zeile 22, G3.
- `AdminUploadWithoutCookie_ReturnsLoginChallenge` — Zeile 41, G3.
- `ConfirmedNonAdminLogin_FollowupAdminUpload_Returns403Challenge` — Zeile 57, G3.
- `FavoritesWithoutAuthorization_Returns401FromControllerRoute` — Zeile 93, G3.

### BackupUploadE2ETests

Quelle: `VideoWebPlayer.Tests/BackupUploadE2ETests.cs`.

- `BackupUpload_ValidFile_ShowsProgressAndImportsBackup` — Zeile 126, G9.
- `BackupRestoreConfirmation_ValidBackup_RestoresBackup` — Zeile 147, G9.
- `BackupUpload_LargeFile_UsesMultipleChunks` — Zeile 185, G9.
- `BackupUpload_Interrupted_ResumesFromServerOffset` — Zeile 212, G9.
- `BackupUpload_InvalidFile_ShowsError` — Zeile 253, G9.
- `BackupUpload_ExceedingLimit_ShowsError` — Zeile 281, G9.
- `BackupUpload_WhileRunning_DisablesUploadButton` — Zeile 301, G9.
- `BackupUpload_InterruptedSession_ShowsResumeHint` — Zeile 330, G9.
- `BackupUpload_InterruptedSession_CanDiscardResumeHint` — Zeile 344, G9.
- `BackupUpload_NonJsonErrorResponse_ShowsFriendlyMessage` — Zeile 364, G9.
- `BackupUpload_NavigatingAwayDuringUpload_AbortsWithoutRedirectBack` — Zeile 390, G9.
- `BackupUpload_NonAdmin_SeesNoUploadControl` — Zeile 435, G9.

### ChromiumJumpListWindowsTests

Quelle: `VideoWebPlayer.Tests/ChromiumJumpListWindowsTests.cs`.

- `ProtectedLaunch_OnWindows_DoesNotCreateProfileJumpLists` — Zeile 18, G3.

### ContinueWatchingE2ETests

Quelle: `VideoWebPlayer.Tests/ContinueWatchingE2ETests.cs`.

- `HappyPath_EpisodeCompleted_NextEpisodeAppearsInContinueWatchingList` — Zeile 55, G3.
- `EpisodeGap_EpisodeCompleted_NextAvailableEpisodeAppearsInContinueWatchingList` — Zeile 70, G3.
- `SeasonTransition_LastEpisodeOfSeasonCompleted_FirstEpisodeOfNextSeasonAppears` — Zeile 85, G3.
- `SeriesEnd_LastEpisodeOfLastSeasonCompleted_NoContinueWatchingEntryCreated` — Zeile 101, G3.
- `E2E_Playlist_CreateAndReportProgress_EntryCreated` — Zeile 115, G3.
- `E2E_MultipleEntriesPlaylist_AllThreeVariantsVisible` — Zeile 132, G3.
- `E2E_MarkWatchedPlaylist_RemovesAllVariants` — Zeile 154, G3.
- `E2E_ResumeFromPlaylistEntry_PlaylistContextRecovered` — Zeile 184, G3.
- `E2E_HideWithPlaylistId_OnlyRemovesMatching` — Zeile 218, G3.
- `E2E_SkipWithPlaylistId_NextWithSamePlaylistId` — Zeile 258, G3.
- `E2E_PlaylistWithTwoShows_EndOfFirstShow_ContinuesWithSecondShow` — Zeile 296, G3.
- `E2E_PlaylistDeleted_EntryBecomesFree` — Zeile 328, G3.

### DemoDataRegistrationE2ETests

Quelle: `VideoWebPlayer.Tests/DemoDataRegistrationE2ETests.cs`.

- `RegisterPage_FirstUser_ShowsDemoDataSetOption` — Zeile 52, G3.
- `RegisterFirstUser_WithDemoDataSet_FillsLibrary` — Zeile 63, G3.
- `RegisterFirstUser_WithoutDemoDataSet_StaysEmpty` — Zeile 86, G3.

### DevicePairingE2ETests

Quelle: `VideoWebPlayer.Tests/DevicePairingE2ETests.cs`.

- `Admin_Creates_Pairing_Code_And_Sees_Code_With_Ttl` — Zeile 96, G3.
- `Admin_Renames_Paired_Device` — Zeile 123, G3.
- `Pairing_Flow_UiCode_Exchange_Login_Succeeds` — Zeile 148, G3.
- `Revoked_Device_Token_Login_Fails` — Zeile 170, G3.
- `Revoke_Requires_Confirmation_And_Can_Be_Cancelled` — Zeile 205, G3.
- `Invalid_Codes_Block_Ip_And_Show_In_Security` — Zeile 234, G3.
- `NonAdmin_Sees_NotAuthorized_On_Devices_Page` — Zeile 272, G3.

### DevicePlaylistE2ETests_MultiUser

Quelle: `VideoWebPlayer.Tests/DevicePlaylistE2ETests_MultiUser.cs`.

- `SecondUserDevice_SeesOnlyOwnAndPublicPlaylists` — Zeile 20, G3.
- `SecondUserDevice_RequestsForeignPrivatePlaylist_IsRefused` — Zeile 36, G3.
- `SecondUserDevice_AddsEntryToForeignPrivatePlaylist_IsRefused` — Zeile 46, G3.
- `SecondUserDevice_AddsEntryToForeignPublicPlaylist_IsRefused` — Zeile 57, G3.

### DevicePlaylistE2ETests_Playback

Quelle: `VideoWebPlayer.Tests/DevicePlaylistE2ETests_Playback.cs`.

- `PairedDevice_ReportsProgressFromPlaylist_ContinueWatchingCarriesPlaylistName` — Zeile 24, G3.
- `PairedDevice_ReportsProgressForUnknownPlaylist_IsRefusedAsNotFound` — Zeile 57, G3.
- `PairedDevice_ReportsProgressForMovieWithoutCollection_ContinueWatchingListStillLoads` — Zeile 79, G3.

### DevicePlaylistE2ETests_PlaylistAccess

Quelle: `VideoWebPlayer.Tests/DevicePlaylistE2ETests_PlaylistAccess.cs`.

- `PairedDevice_RequestPlaylists_ReturnsOwnPlaylistWithItsEntries` — Zeile 24, G3.
- `PairedDevice_RequestPlaylistCoverWithAccessTokenQuery_ReturnsGeneratedImage` — Zeile 44, G3.
- `PairedDevice_RequestPlaylistCoverWithoutCredential_IsRefused` — Zeile 66, G3.

### DevicePlaylistE2ETests_SessionRenewal

Quelle: `VideoWebPlayer.Tests/DevicePlaylistE2ETests_SessionRenewal.cs`.

- `PairedDevice_RenewsSessionWhilePlaylistIsInUse_ContinuesWithTheNewSession` — Zeile 23, G3.
- `PairedDevice_UsesAlreadyRotatedRefreshToken_IsRefused` — Zeile 46, G3.
- `RevokedDevice_RenewalIsRefused_ButRunningPlaylistSessionKeepsWorking` — Zeile 57, G3.
- `RevokedDevice_DeviceTokenIsNoLongerAcceptedAsApiKey` — Zeile 92, G3.

### EpisodesBackgroundImageAccessTokenE2ETests

Quelle: `VideoWebPlayer.Tests/EpisodesBackgroundImageAccessTokenE2ETests.cs`.

- `GetBackgroundImage_WithAccessTokenQueryParameter_ReturnsGeneratedImage` — Zeile 50, G3.
- `GetBackgroundImage_WithoutAccessToken_ReturnsUnauthorized` — Zeile 61, G3.
- `GetBackgroundImage_WithValidTokenButNoAccessToTheSource_ReturnsForbidden` — Zeile 76, G3.

### FfmpegLiveStreamSegmenterE2ETests

Quelle: `VideoWebPlayer.Tests/Services/FfmpegLiveStreamSegmenterE2ETests.cs`.

- `RealFfmpeg_ProducesPlaylistAndSegments` — Zeile 23, G3.
- `SecondJob_PlaylistContinuesAndMarksDiscontinuity` — Zeile 79, G3.
- `RealFfmpeg_PipeInputStop_LogsNoExceptionStacktrace` — Zeile 154, G3.
- `RealFfmpeg_MoovAtEndPipeInput_FlagsUndecodableInput` — Zeile 216, G3.
- `RealFfmpeg_MoovAtEndFileInputWithOffset_ProducesSegments` — Zeile 266, G3.
- `RealFfmpeg_SftpInputUnreachable_SetsSftpInputFailure` — Zeile 318, G3.

### FfmpegToolDownloadServiceTests_Extraction

Quelle: `VideoWebPlayer.Tests/Services/FfmpegToolDownloadServiceTests_Extraction.cs`.

- `Run_ZipWithMaliciousEntries_ExtractsOnlyAllowlistBinaries` — Zeile 18, G3.
- `Run_TarXzWithMaliciousEntries_ExtractsOnlyAllowlistBinaries` — Zeile 50, G3.

### FfmpegToolDownloadServiceTests_Failures

Quelle: `VideoWebPlayer.Tests/Services/FfmpegToolDownloadServiceTests_Failures.cs`.

- `Run_HttpError_Fails` — Zeile 19, G3.
- `Run_CorruptArchive_Fails` — Zeile 40, G3.
- `Run_MissingBinaryInArchive_Fails` — Zeile 60, G3.
- `Run_UnsupportedPlatform_Fails` — Zeile 84, G3.
- `Run_TargetDirectoryNotWritable_Fails` — Zeile 107, G3.
- `Run_StalledDownload_FailsAfterStallTimeout` — Zeile 135, G3.
- `Run_NetworkError_ShowsComprehensibleMessage` — Zeile 162, G3.
- `Run_UnexpectedError_ShowsGenericMessage` — Zeile 184, G3.
- `Run_OversizedArchiveEntry_FailsAndLeavesNoTmpFiles` — Zeile 202, G3.

### FfmpegToolDownloadServiceTests_Install

Quelle: `VideoWebPlayer.Tests/Services/FfmpegToolDownloadServiceTests_Install.cs`.

- `Run_ZipArchive_InstallsBothBinariesToToolsFfmpeg` — Zeile 21, G3.
- `Run_TarXzArchive_InstallsBothBinaries` — Zeile 52, G3.
- `Run_OnUnix_SetsExecutableBit` — Zeile 79, G3.
- `Run_ReportsProgress` — Zeile 111, G3.
- `AfterInstall_LocatorResolveFindsBinaries` — Zeile 153, G3.
- `Run_ConfiguredPaths_RemainUntouched` — Zeile 180, G3.

### FfmpegToolDownloadServiceTests_Start

Quelle: `VideoWebPlayer.Tests/Services/FfmpegToolDownloadServiceTests_Start.cs`.

- `StartDownloadAsync_NonAdmin_Throws` — Zeile 17, G3.
- `StartDownloadAsync_AnonymousUser_Throws` — Zeile 33, G3.
- `StartDownloadAsync_WhileRunning_ReturnsNotStarted` — Zeile 48, G3.
- `AcknowledgeTerminalState_ClearsFinishedSnapshot` — Zeile 80, G3.
- `AcknowledgeTerminalState_StaleId_KeepsSnapshot` — Zeile 100, G3.
- `AcknowledgeTerminalState_KeepsActiveJob` — Zeile 128, G3.

### FileSystemDemoDataSetServiceE2ETests

Quelle: `VideoWebPlayer.Tests/FileSystemDemoDataSetServiceE2ETests.cs`.

- `GetAvailableAsync_ReturnsDemobibliothek` — Zeile 54, G3.
- `DemoVideoFile_IsValidMp4Container` — Zeile 67, G3.
- `ApplyAsync_CreatesLocalDirectorySourceWithAccess` — Zeile 83, G3.
- `ApplyAsync_MaterializesMediaDirectory` — Zeile 109, G3.
- `ApplyAsync_LibraryIsFilledAfterScan` — Zeile 134, G3.

### FirstUserRedirectE2ETests

Quelle: `VideoWebPlayer.Tests/FirstUserRedirectE2ETests.cs`.

- `LoginPage_WithoutUsers_RedirectsToRegisterPreservingReturnUrl` — Zeile 50, G3.
- `HomePage_WithoutUsers_RedirectsToRegisterPreservingReturnUrl` — Zeile 68, G3.
- `RegisterFirstUser_SubmitsAndSetsAuthCookie` — Zeile 86, G3.

### HostHeaderHttpTests

Quelle: `VideoWebPlayer.Tests/HostHeaderHttpTests.cs`.

- `EmptyHostHeader_Returns400` — Zeile 41, G3.
- `MalformedHostHeader_Returns400` — Zeile 49, G3.

### IdentityEndpointAntiforgeryHttpTests

Quelle: `VideoWebPlayer.Tests/IdentityEndpointAntiforgeryHttpTests.cs`.

- `LoginProcess_WithoutToken_Returns400AndIssuesNoAuthCookie` — Zeile 23, G3.
- `LoginProcess_WithValidTokenAndValidCredentials_RedirectsAndIssuesLaxCookie` — Zeile 54, G3.
- `Logout_WithoutToken_Returns400AndKeepsSession` — Zeile 79, G3.
- `DownloadPersonalData_WithoutToken_Returns400` — Zeile 102, G3.

### IdentityEndpointAntiforgeryHttpTests_TokenContracts

Quelle: `VideoWebPlayer.Tests/IdentityEndpointAntiforgeryHttpTests_TokenContracts.cs`.

- `Logout_WithValidToken_RedirectsAndSignsOut` — Zeile 29, G3.
- `DownloadPersonalData_WithValidToken_ReturnsJsonAttachment` — Zeile 49, G3.
- `PerformExternalLogin_WithoutTokenOrCrossSiteHeaders_Returns400` — Zeile 78, G3.
- `LinkExternalLogin_WithoutTokenOrCrossSiteHeaders_Returns400` — Zeile 94, G3.

### IdentityRedirectManagerE2ETests

Quelle: `VideoWebPlayer.Tests/IdentityRedirectManagerE2ETests.cs`.

- `RegisterWithConfirmedAccount_DoesNotThrowNavigationException` — Zeile 44, G1.

### InternalMediaStreamControllerTests

Quelle: `VideoWebPlayer.Tests/InternalMediaStreamControllerTests.cs`.

- `Stream_InvalidToken_Returns404` — Zeile 59, G3.
- `Stream_ValidToken_ReturnsFile` — Zeile 71, G3.
- `Stream_ValidToken_RangeRequest_Returns206PartialContent` — Zeile 85, G3.
- `Stream_TokenIsBoundToIssuedItem_UnknownAfterInvalid` — Zeile 101, G3.
- `Stream_FeatureDisabled_ValidToken_Returns404` — Zeile 116, G3.

### InternalVideoWebPlayerClientTests_Impersonation

Quelle: `VideoWebPlayer.Tests/ClientLibrary/InternalVideoWebPlayerClientTests_Impersonation.cs`.

- `PagedReadWithCancellationToken_Impersonates` — Zeile 25, G3.
- `UpdateWithPut_Impersonates` — Zeile 36, G3.
- `ReorderWithPut_Impersonates` — Zeile 47, G3.
- `SortModeChangeWithPatch_Impersonates` — Zeile 66, G3.
- `CoverDeletionWithDelete_Impersonates` — Zeile 81, G3.
- `PlaylistDeletionWithDelete_Impersonates` — Zeile 92, G3.
- `PlaybackNavigation_Impersonates` — Zeile 103, G3.

### LiveStreamE2ETests

Quelle: `VideoWebPlayer.Tests/LiveStreamE2ETests.cs`.

- `Anonymous_RequestPlaylist_Returns401` — Zeile 43, G3.
- `Anonymous_RequestSegment_Returns401` — Zeile 55, G3.
- `PairedDevice_RequestPlaylistWithAccessToken_ReturnsRewrittenPlaylist` — Zeile 67, G3.
- `PairedDevice_RequestSegmentWithAccessToken_ReturnsSegment` — Zeile 84, G3.
- `PairedDevice_RequestInvalidOrMissing_Returns404` — Zeile 102, G3.
- `PairedDevice_RequestPlaylistWithoutProducedStream_ReturnsStandbyPlaylist` — Zeile 115, G3.
- `PairedDevice_RequestStandbySegment_ReturnsSegment` — Zeile 133, G3.
- `PairedDevice_OffAir_PlaylistAndStandby_Return404` — Zeile 150, G3.
- `PairedDevice_RequestPlaylist_TransitionsStandbyToReal_Discontinuity` — Zeile 171, G3.
- `PairedDevice_RequestSegment_ReturnsNoStore` — Zeile 197, G3.
- `PairedDevice_ConfiguredStandbyClip_PreparesAndServes` — Zeile 212, G3.

### LiveTvClipBlocksE2ETests

Quelle: `VideoWebPlayer.Tests/LiveTvClipBlocksE2ETests.cs`.

- `LiveTv_ClipRun_RendersAggregatedBlockRow_WithInlineDetail` — Zeile 24, G3.

### LiveTvE2ETests

Quelle: `VideoWebPlayer.Tests/LiveTvE2ETests.cs`.

- `LiveTv_ViaNavMenu_ShowsPlayerAndProgram` — Zeile 90, G2.
- `LiveTv_ProgramGap_ShowsFriendlyHintAndUpcoming` — Zeile 134, G3.
- `LiveTv_OffAir_ShowsOffAirImage_GuideStillRenders` — Zeile 169, G3.
- `LiveTv_Warmup_PlaysStandbyWithoutErrorHint` — Zeile 198, G6.

### LocalMediaPlaylistE2ETests_Backfill

Quelle: `VideoWebPlayer.Tests/LocalMediaPlaylistE2ETests_Backfill.cs`.

- `NewEpisodeInLocalDirectory_AfterRescan_IsBackfilledIntoThePlaylist` — Zeile 22, G3.
- `RescanWithoutNewFiles_LeavesThePlaylistUnchanged` — Zeile 43, G3.

### LocalMediaPlaylistE2ETests_Cover

Quelle: `VideoWebPlayer.Tests/LocalMediaPlaylistE2ETests_Cover.cs`.

- `PlaylistCover_IsGeneratedFromThePostersOfTheLocalDirectory` — Zeile 21, G3.
- `PlaylistCover_WithoutImagesInTheLocalDirectory_ReportsNoImagesAvailable` — Zeile 52, G3.

### LocalMediaPlaylistE2ETests_Playback

Quelle: `VideoWebPlayer.Tests/LocalMediaPlaylistE2ETests_Playback.cs`.

- `LocalDirectoryTitleInPlaylist_IsPlayedFromTheLocalFile` — Zeile 25, G3.
- `LocalDirectoryTitleInPlaylist_WithoutSourceAccess_IsRefused` — Zeile 63, G3.

### LocalMediaPlaylistE2ETests_SourceDeletion

Quelle: `VideoWebPlayer.Tests/LocalMediaPlaylistE2ETests_SourceDeletion.cs`.

- `DeletingTheLocalSource_ReplacesThePlaylistBoundContinueWatchingEntry` — Zeile 22, G3.
- `DeletingTheLocalSource_WithoutAnyRemainingTitle_RemovesTheContinueWatchingEntry` — Zeile 54, G3.

### LocalMediaSourcePipelineE2ETests

Quelle: `VideoWebPlayer.Tests/LocalMediaSourcePipelineE2ETests.cs`.

- `LocalSource_ScanAndClassify_ExposesTvShowViaApi` — Zeile 66, G3.

### LocalMediaSourceReaderTests

Quelle: `VideoWebPlayer.Tests/Services/LocalMediaSourceReaderTests.cs`.

- `ReadRootDirectory_ReturnsLocalRoot` — Zeile 41, G3.
- `ReadRootDirectory_InvalidSourcePath_ReturnsEmpty` — Zeile 55, G3.
- `ReadRootDirectory_InvalidSourcePath_LogsWarning` — Zeile 72, G3.
- `ReadDirectoryEntries_ListsFoldersAndFiles_IgnoresDotEntries` — Zeile 98, G3.
- `ReadDirectoryEntries_SkipsReparsePoints` — Zeile 123, G3.
- `FileExistsAsync_MatchesCaseInsensitive` — Zeile 143, G3.
- `ReadFileAsync_ReturnsContent_AndNullWhenMissing` — Zeile 153, G3.
- `ReadFileAsync_ReadsRelativeSubPath` — Zeile 166, G3.
- `FileExistsAsync_RejectsTraversalOutsideRoot` — Zeile 180, G3.
- `ReadFileAsync_RejectsTraversalOutsideRoot` — Zeile 189, G3.
- `ReadFileStreamAsync_RejectsTraversalOutsideRoot` — Zeile 198, G3.
- `OpenFileStream_RejectsTraversalOutsideRoot` — Zeile 207, G3.
- `FileExistsAsync_RejectsReparsePointPath` — Zeile 225, G3.
- `FileExistsAsync_InvalidFileName_LogsAndReturnsFalse` — Zeile 242, G3.
- `OpenFileStream_ReturnsReadableFileStream` — Zeile 257, G3.

### LocalMediaSourceStreamingE2ETests

Quelle: `VideoWebPlayer.Tests/LocalMediaSourceStreamingE2ETests.cs`.

- `Stream_LocalMovie_ReturnsOkWithVideoContent` — Zeile 58, G3.
- `Download_LocalMovie_ReturnsOkWithFileName` — Zeile 73, G3.
- `Stream_LocalMovie_WithoutSourceAccess_ReturnsForbidden` — Zeile 89, G3.

### MediaBoxContextMenuInteractionE2ETests

Quelle: `VideoWebPlayer.Tests/MediaBoxContextMenuInteractionE2ETests.cs`.

- `LongPress_ExactlyThreeSeconds_OpensMenuWithActions` — Zeile 18, G3.
- `PointerReleaseBeforeDelay_DoesNotOpenMenu_AndNavigatesNormally` — Zeile 41, G3.
- `MovementOverTolerance_CancelsPendingLongPress` — Zeile 61, G3.
- `NativeContextMenu_RightClick_DoesNotOpenActionMenu` — Zeile 82, G3.
- `PointerCancel_ClosesOpenMenu` — Zeile 100, G3.
- `EscapeKey_ClosesOpenMenuAndRestoresLinkFocus` — Zeile 129, G3.
- `ClickOutside_ClosesOpenMenu` — Zeile 153, G3.
- `MenuAction_Remove_ClosesMenuAndRemovesCard` — Zeile 177, G3.

### MediaBoxContextMenuPositionE2ETests

Quelle: `VideoWebPlayer.Tests/MediaBoxContextMenuPositionE2ETests.cs`.

- `OpenMenu_OnFirstCard_StaysWithinViewportBounds` — Zeile 20, G3.
- `OpenMenu_OnLastCard_StaysWithinViewportBounds` — Zeile 34, G3.

### MediaProbeHttpIntegrationTests

Quelle: `VideoWebPlayer.Tests/MediaProbeHttpIntegrationTests.cs`.

- `HttpProbe_RangeEndpoint_ReturnsDuration` — Zeile 92, G3.
- `InternalStream_RangeRequest_ReturnsPartialContent` — Zeile 118, G3.

### MediaSourceAdminDetailsValidationTests

Quelle: `VideoWebPlayer.Tests/MediaSourceAdminDetailsValidationTests.cs`.

- `TryValidateLocalDirectory_WithExistingDirectory_ReturnsTrue` — Zeile 25, G3.
- `TryValidateLocalDirectory_WithMissingDirectory_ReturnsNotFoundMessage` — Zeile 34, G3.
- `TryValidateLocalDirectory_WithRelativePath_ReturnsInvalidPathMessage` — Zeile 45, G3.
- `TryValidateLocalDirectory_WithIllegalPathCharacters_ReturnsInvalidPathMessage` — Zeile 54, G3.
- `TryValidateLocalDirectory_WithInaccessibleDirectory_ReturnsAccessDeniedMessage` — Zeile 65, G3.

### MediaSourceAdminFullScanE2ETests

Quelle: `VideoWebPlayer.Tests/MediaSourceAdminFullScanE2ETests.cs`.

- `Admin_RunsFullScan_AndNewEpisodeAppearsInExplorer` — Zeile 112, G3.
- `Admin_FullScanBlocked_WhileRestoreIsActive` — Zeile 143, G3.

### MediaSourceDeleteE2ETests

Quelle: `VideoWebPlayer.Tests/MediaSourceDeleteE2ETests.cs`.

- `Admin_Can_Delete_MediaSource_And_It_Disappears` — Zeile 110, G7.

### MediaSourceExplorerRescanE2ETests

Quelle: `VideoWebPlayer.Tests/MediaSourceExplorerRescanE2ETests.cs`.

- `RescanCurrent_FindsNewFile_InSubtreeOnly_SiblingUnchanged` — Zeile 123, G3.
- `RescanCurrent_WhileClassificationRunning_ShowsDeferredHint` — Zeile 148, G3.

### MediaSourceHiddenInMenuE2ETests

Quelle: `VideoWebPlayer.Tests/MediaSourceHiddenInMenuE2ETests.cs`.

- `Admin_HidesSource_ViaCheckbox_FlagPersists_AndMenuEntryDisappears` — Zeile 120, G9.
- `Regular_User_Sees_Only_Visible_Source_In_Menu` — Zeile 154, G9.
- `Direct_Access_To_Hidden_Source_Remains_Reachable` — Zeile 168, G9.
- `Menu_Hides_Sources_Section_When_All_Shared_Sources_Hidden` — Zeile 182, G9.

### MediaSourceLocalDirectoryE2ETests

Quelle: `VideoWebPlayer.Tests/MediaSourceLocalDirectoryE2ETests.cs`.

- `Admin_Can_Create_LocalDirectory_Source_And_SftpFields_Are_Hidden` — Zeile 110, G7.
- `Admin_SeesError_When_Local_Directory_Does_Not_Exist` — Zeile 151, G7.
- `Admin_SeesError_When_Local_Directory_Is_Not_Accessible` — Zeile 182, G7.
- `Edit_LocalSource_TypeSelect_Is_Disabled` — Zeile 223, G7.

### MediaSourceSwitchE2ETests

Quelle: `VideoWebPlayer.Tests/MediaSourceSwitchE2ETests.cs`.

- `User_Can_Switch_Source_From_Menu_And_Sees_Only_Selected_Source_Titles` — Zeile 116, G7.

### MediaUpdateHubTests_Authorization

Quelle: `VideoWebPlayer.Tests/MediaUpdateHubTests_Authorization.cs`.

- `Negotiate_WithoutToken_Returns401` — Zeile 32, G3.
- `Negotiate_WithInvalidToken_Returns401` — Zeile 43, G3.
- `Negotiate_WithValidJwt_ReturnsNegotiationPayload` — Zeile 57, G3.
- `WebSocket_WithValidJwt_ConnectsAndCompletesSignalRHandshake` — Zeile 85, G3.

### MovieCollectionEditE2ETests

Quelle: `VideoWebPlayer.Tests/MovieCollectionEditE2ETests.cs`.

- `Admin_Can_Edit_And_Save_Single_Movie_Title` — Zeile 109, G4.

### PairingBootstrapE2ETests

Quelle: `VideoWebPlayer.Tests/PairingBootstrapE2ETests.cs`.

- `Profile_DevicesPage_CreateTicket_Bootstrap_Succeeds` — Zeile 97, G3.
- `DevicesPage_RequiresAuthentication` — Zeile 171, G3.

### PairingBootstrapEndpointsTests

Quelle: `VideoWebPlayer.Tests/PairingBootstrapEndpointsTests.cs`.

- `Bootstrap_HappyPath_ReturnsEncryptedTrio_AndRefreshWorks` — Zeile 53, G3.
- `Bootstrap_ShortCodeAlias_ReturnsOk` — Zeile 93, G3.
- `Bootstrap_UnknownTicket_Returns401` — Zeile 110, G3.
- `Bootstrap_InvalidRequest_Returns400` — Zeile 127, G3.
- `Bootstrap_InvalidClientKey_Returns400` — Zeile 143, G3.
- `Bootstrap_ConsumedTicket_Returns401` — Zeile 162, G3.
- `Exchange_AdminCode_StillWorksUnchanged` — Zeile 181, G3.
- `BootstrapTicket_IsNotRedeemableViaExchange` — Zeile 203, G3.
- `Refresh_UnknownToken_Returns401` — Zeile 220, G3.
- `Refresh_WithoutGateKey_Returns401` — Zeile 233, G3.
- `Refresh_EmptyRequest_Returns400` — Zeile 244, G3.
- `Logout_RevokesRefreshToken` — Zeile 257, G3.

### PairingExchangeContractTests_Flow

Quelle: `VideoWebPlayer.Tests/PairingExchangeContractTests_Flow.cs`.

- `Exchange_RequiresNoAuth_Returns200OnValidCode` — Zeile 18, G3.
- `Exchange_Returns401OnInvalidCode` — Zeile 42, G3.
- `Exchange_Returns429AfterRepeatedFailures` — Zeile 60, G3.
- `Exchange_ResponseDecryptsToWorkingLoginToken` — Zeile 85, G3.

### PairingExchangeContractTests_JsonContract

Quelle: `VideoWebPlayer.Tests/PairingExchangeContractTests_JsonContract.cs`.

- `Exchange_UsesBindingJsonFieldNames` — Zeile 15, G3.

### PairingExchangeContractTests_Validation

Quelle: `VideoWebPlayer.Tests/PairingExchangeContractTests_Validation.cs`.

- `Exchange_Returns400OnMissingOrEmptyCode` — Zeile 18, G3.
- `Exchange_Returns400OnDeviceNameTooLong` — Zeile 53, G3.
- `Exchange_Returns400OnNonP256ClientPublicKey` — Zeile 72, G3.

### PlaylistDetailE2ETests

Quelle: `VideoWebPlayer.Tests/PlaylistDetailE2ETests.cs`.

- `Load_Detail_Page_Unauthenticated_Shows_Error` — Zeile 21, G3.
- `Load_Detail_Page_ValidPlaylist_ShowsMetadata` — Zeile 34, G3.
- `Open_Button_In_List_Navigates_To_Detail` — Zeile 55, G3.
- `Detail_Page_Edit_Opens_Form_And_Saves` — Zeile 69, G3.
- `Detail_Page_Delete_Shows_Confirmation_And_Deletes` — Zeile 89, G3.
- `Detail_Page_Back_Button_Navigates_To_List` — Zeile 110, G3.
- `Detail_Page_Foreign_Playlist_Shows_403_Error` — Zeile 128, G3.
- `Detail_Page_Nonexistent_Playlist_Shows_404_Error` — Zeile 149, G3.
- `PlaylistDetail_LoadsFirstPage_OnInitialize` — Zeile 163, G3.
- `PlaylistDetail_LoadsNextPage_OnScrollNearEnd` — Zeile 184, G3.
- `PlaylistDetail_StopsLoading_WhenHasNextPageFalse` — Zeile 216, G3.
- `PlaylistDetail_ShowsReducedOpacity_WhenEntryNotAccessible` — Zeile 249, G3.
- `PlaylistDetail_RemoveButton_EnabledForAllEntries` — Zeile 273, G3.
- `PlaylistDetail_DoesNotShowReducedOpacity_WhenUserHasSourceAccess` — Zeile 305, G3.
- `PlaylistDetail_DoesNotShowReducedOpacity_WhenMovieCollectionIsUnlocked` — Zeile 328, G3.
- `PlaylistDetail_DoesNotShowReducedOpacity_WhenEpisodeShowIsUnlocked` — Zeile 351, G3.
- `PlaylistDetail_DisplaysImageForEachEntry` — Zeile 373, G5.

### PlaylistDetailInteractionE2ETests

Quelle: `VideoWebPlayer.Tests/PlaylistDetailInteractionE2ETests.cs`.

- `SelectingATitle_ShowsItsInformationInTheHeader_MarksTheTile_AndCanBeCleared` — Zeile 56, G3.
- `SelectingATitle_WorksWithTheKeyboard_EnterSelects_EscapeClears` — Zeile 89, G3.
- `Selection_DoesNotChangeTheUrl_AndTilesHaveNoButtonsExceptTheReorderControls` — Zeile 121, G3.
- `EmptyPlaylist_StartsInAddMode_AddingStaysThere_ListShowsTheTitles_RemovingTheLastOneReturnsToAdding` — Zeile 141, G3.
- `NonEmptyPlaylist_StartsInListMode_TogglingSwitchesAreasAndClearsTheSelection` — Zeile 184, G3.
- `CoverPanel_UploadFile_PreviewThenHochladen_SavesAnUploadedCover` — Zeile 210, G3.
- `CoverPanel_Generate_PreviewIsNotSavedUntilAnwenden` — Zeile 239, G3.
- `CoverPanel_Generate_WithoutPosterImages_ShowsAMessageInThePanel` — Zeile 275, G3.
- `CoverPanel_ReplacingAnUploadedCover_WarnsFirst_AndApplyReplacesIt` — Zeile 291, G3.
- `CoverPanel_RemoveUploadedCover_AsksFirst_GeneratedCoverIsRemovedDirectly` — Zeile 316, G3.
- `CoverPanel_InvalidFile_ShowsTheServerValidationMessageInThePanel` — Zeile 350, G3.
- `PublishButton_AdminOwner_ShowsDifferentSymbolsForPrivateAndPublic` — Zeile 371, G3.
- `PublishButton_RegularUser_IsNotRendered` — Zeile 399, G3.
- `ForeignPublicPlaylist_Viewer_SeesNoEditingElements_ButCanSelectAndPlay` — Zeile 413, G3.

### PlaylistDetailLayoutE2ETests

Quelle: `VideoWebPlayer.Tests/PlaylistDetailLayoutE2ETests.cs`.

- `Header_HasTheSameFixedHeight_ForExtremeCoverImages_AsOnTheSeriesPage` — Zeile 58, G3.
- `Header_HeightDoesNotDependOnTheImage_AlsoOnASmallScreen` — Zeile 90, G3.
- `Header_ImageIsDimmedLikeOnTheSeriesPage_AndActionButtonsSitOnTheImage` — Zeile 119, G3.
- `Dates_AreReadableAndClearlySeparated` — Zeile 174, G3.
- `EveryOverlayPanelOfThePlaylistFeature_HasAVisibleFrameAndOpaqueBackground` — Zeile 209, G3.
- `CoverPanel_PreviewNeverExceedsThePanel_AndCausesNoScrollbars` — Zeile 264, G3.
- `Header_KeepsItsHeight_WithAVeryLongTitleAndDescription` — Zeile 313, G3.
- `GenreAdminDialog_StillHasItsFrame` — Zeile 354, G3.
- `NarrowScreen_KeepsHeaderButtonsAndModeToggleInsideTheViewport` — Zeile 376, G3.

### PlaylistDragDropFeedbackE2ETests

Quelle: `VideoWebPlayer.Tests/PlaylistDragDropFeedbackE2ETests.cs`.

- `E2E_DropInGapBetweenTiles_MovesEntryToNearestTile` — Zeile 31, G3.
- `E2E_DropFarOutsideTheList_KeepsOrder_AndShowsHint` — Zeile 60, G3.
- `E2E_EscapeDuringDrag_KeepsOrder_AndDoesNotSelectEntry` — Zeile 86, G3.
- `E2E_ServerRefusesReorder_ShowsError_AndReloadsList` — Zeile 126, G3.

### PlaylistDragDropReorderE2ETests

Quelle: `VideoWebPlayer.Tests/PlaylistDragDropReorderE2ETests.cs`.

- `E2E_DragWithMouse_OntoThirdEntry_ReordersAndPersistsAfterReload` — Zeile 31, G3.
- `E2E_DragWithMouse_OntoFirstEntry_MovesEntryToFront` — Zeile 56, G3.
- `E2E_DragStartedOnPosterImage_ReordersEntry` — Zeile 74, G3.
- `E2E_DragStartedOnTitleText_ReordersEntry` — Zeile 91, G3.
- `E2E_WhileDragging_SourceAndTargetTileAreMarked` — Zeile 109, G3.
- `E2E_Drag_DoesNotSelectEntry_AndDoesNotStartPlayback` — Zeile 135, G3.
- `E2E_DoubleClickOnEntry_StartsPlayback` — Zeile 159, G3.
- `E2E_ClickAfterDrag_StillSelectsEntry` — Zeile 181, G3.
- `E2E_DragWithMouse_FirstMessageDelayed_StillReordersEntry` — Zeile 214, G3.
- `E2E_ServerCallNeverCompletes_ReportsItAfterTheTimeLimit_AndAcceptsANewDrag` — Zeile 247, G3.
- `E2E_DragWithTouch_AfterLongPress_ReordersEntry` — Zeile 282, G3.
- `E2E_DragWithTouch_OnPhoneScreen_AutoScrollsToATileBelowTheFold` — Zeile 333, G3.
- `E2E_DateSortMode_DraggingDoesNotChangeOrder` — Zeile 404, G3.
- `E2E_ForeignPublicPlaylist_DraggingDoesNotChangeOrder` — Zeile 432, G3.

### PlaylistEntriesE2ETests

Quelle: `VideoWebPlayer.Tests/PlaylistEntriesE2ETests.cs`.

- `AddMovie_HappyPath_AppearsInList` — Zeile 19, G3.
- `RemoveMovie_HappyPath_DisappearsFromList` — Zeile 40, G3.
- `AddMovie_WithSourceAccess_AppearsAccessible` — Zeile 77, G3.
- `AddMovie_Duplicate_ShowsSuccessMessage` — Zeile 98, G3.
- `AddTVShow_CascadesSeasonsAndEpisodes` — Zeile 128, G3.
- `AddMovie_ForeignPlaylist_ShowsErrorMessage` — Zeile 155, G3.

### PlaylistForbiddenEntryE2ETests

Quelle: `VideoWebPlayer.Tests/PlaylistForbiddenEntryE2ETests.cs`.

- `ForeignPublicPlaylist_LockedEntry_ShowsNoAccessMessage_AndNoSignIn` — Zeile 21, G3.
- `OwnPlaylist_UnknownEntry_ShowsNotFoundMessage` — Zeile 43, G3.

### PlaylistMediaSearchE2ETests

Quelle: `VideoWebPlayer.Tests/PlaylistMediaSearchE2ETests.cs`.

- `SelectSeason_CascadesOnlyThatSeasonsEpisodes` — Zeile 27, G3.
- `SelectEpisode_AddsOnlyThatEpisode_NoCascade` — Zeile 52, G3.
- `SelectMovieCollection_AddsCollection` — Zeile 80, G3.
- `Search_UserWithoutAccess_MediumNotInResults` — Zeile 103, G3.
- `Search_NoMatches_ShowsEmptyResultsMessage` — Zeile 128, G3.
- `AddMedia_SearchCaseInsensitive_FindsMedia` — Zeile 148, G3.
- `AddMedia_Search_ReturnsAll5Types` — Zeile 169, G3.

### PlaylistPlaybackE2ETests

Quelle: `VideoWebPlayer.Tests/PlaylistPlaybackE2ETests.cs`.

- `PlaylistPlaybackStartTest` — Zeile 28, G3.
- `PlaylistNextEntryE2ETest` — Zeile 50, G3.
- `PlaylistPreviousEntryE2ETest` — Zeile 77, G3.
- `PlaylistAutoAdvanceE2ETest` — Zeile 104, G3.
- `PlaylistEndBehaviorE2ETest` — Zeile 131, G3.
- `PlaylistSkipLockedEntriesE2ETest` — Zeile 158, G3.
- `PlaylistBadgeDisplayE2ETest` — Zeile 194, G3.
- `VideoPlaybackOutsidePlaylistE2ETest` — Zeile 217, G3.
- `PlaylistSkipCollectionEntriesE2ETest` — Zeile 238, G3.
- `PlaylistPreviousAtBeginningDoesNotShowEndReachedE2ETest` — Zeile 283, G3.
- `PlaylistLockedEntryPlayButtonHiddenAndDoubleClickHasNoEffectE2ETest` — Zeile 318, G3.
- `PlaylistDoubleClickCollectionEntryHasNoEffectE2ETest` — Zeile 356, G3.
- `PlaylistReloadContextRecoveryE2ETest` — Zeile 375, G3.

### PlaylistPlaybackViewportE2ETests

Quelle: `VideoWebPlayer.Tests/PlaylistPlaybackViewportE2ETests.cs`.

- `StreamErrorMessage_KeepsPlaylistControlsInTheViewport` — Zeile 21, G3.

### PlaylistReorderE2ETests

Quelle: `VideoWebPlayer.Tests/PlaylistReorderE2ETests.cs`.

- `E2E_SortModeChange_ByReleaseDateToManual_ActivatesManualModeControls` — Zeile 28, G3.
- `E2E_SortModeChange_ManualToByReleaseDate_ShowsWarningModal_AndConfirmingDeactivatesControls` — Zeile 56, G3.
- `E2E_SortModeChange_Manual_ToByReleaseDate_Cancel_KeepsManualMode` — Zeile 86, G3.
- `E2E_QuickActionButton_MoveToEnd_MovesEntryToLastPosition` — Zeile 116, G3.
- `E2E_QuickActionButton_MoveToBeginning_MovesEntryToFirstPosition` — Zeile 138, G3.

### PlaylistsE2ETests

Quelle: `VideoWebPlayer.Tests/PlaylistsE2ETests.cs`.

- `Create_List_Edit_And_Delete_Playlist_HappyPath` — Zeile 25, G3.
- `Click_On_Any_Visible_Part_Of_The_Tile_Opens_Detail` — Zeile 66, G3.
- `EmptyName_ShowsValidationError` — Zeile 91, G3.
- `DuplicateName_ShowsConflictError` — Zeile 110, G3.
- `Unauthenticated_Access_Shows_Error` — Zeile 128, G3.
- `UserB_Does_Not_See_UserA_Playlists` — Zeile 141, G3.

### PlaylistsOverviewE2ETests

Quelle: `VideoWebPlayer.Tests/PlaylistsOverviewE2ETests.cs`.

- `Overview_ListsOwnFirstThenForeignPublic_WithoutDuplicates_AndFilterBar` — Zeile 21, G3.
- `ForeignPublicPlaylist_OpensReadOnlyDetail_AndOldPublicRouteStillWorks` — Zeile 75, G3.
- `Menu_HasOnePlaylistEntry_AndCreateButtonIsAnIconWithAccessibleName` — Zeile 99, G3.

### PlaylistsOverviewLayoutE2ETests

Quelle: `VideoWebPlayer.Tests/PlaylistsOverviewLayoutE2ETests.cs`.

- `FilterButtonsAndCreateButton_ShareOneLine_AndTheSameHeightAndShape` — Zeile 36, G3.
- `FilterBar_IsOnePanelWithThreeSwitchAreasAndVerticalRules` — Zeile 73, G3.
- `Tile_CoverFillsTheWholeTile_TitleAtTheBottom_NoFurtherTexts` — Zeile 133, G3.
- `LongTitle_WrapsOverSeveralLines_AndUsesTheFullTileWidth` — Zeile 175, G3.
- `VeryLongTitle_IsNeverTruncatedInTheTile` — Zeile 212, G3.
- `StaticCssAndJavaScript_AreServedWithNoCache` — Zeile 237, G3.
- `PlaylistWithoutImage_ShowsNoListSymbolOnTheTile` — Zeile 255, G3.
- `PlaylistsMenuEntry_ShowsAMaskedSymbol_NotAFilledSquare` — Zeile 276, G3.
- `StylesheetAndScriptLinks_CarryAContentFingerprint` — Zeile 295, G3.
- `NarrowScreen_KeepsTheActionRowOnOneLine_AndTilesReadable` — Zeile 317, G3.

### ProgramGuideE2ETests

Quelle: `VideoWebPlayer.Tests/ProgramGuideE2ETests.cs`.

- `Anonymous_RequestNow_Returns401` — Zeile 68, G3.
- `Anonymous_RequestUpcoming_Returns401` — Zeile 79, G3.
- `PairedDevice_RequestNow_ReturnsCurrentAndNext` — Zeile 90, G3.
- `PairedDevice_RequestNowWithAccessTokenQuery_Returns200` — Zeile 114, G3.
- `PairedDevice_RequestUpcoming_ReturnsBoundedEntries` — Zeile 129, G3.
- `PairedDevice_RequestUpcomingBeyondLimit_Returns400` — Zeile 148, G3.

### ProgramSettingsE2ETests

Quelle: `VideoWebPlayer.Tests/ProgramSettingsE2ETests.cs`.

- `Admin_TogglesMdnsAdvertisement_AndSettingPersists` — Zeile 113, G7.
- `Admin_SavesDiscoveryPublicBaseUrl_AndSettingPersists` — Zeile 147, G7.
- `Admin_EntersInvalidDiscoveryPublicBaseUrl_ValidationBlocksSave` — Zeile 175, G7.
- `NonAdmin_GetsNotAuthorized_OnProgramSettings` — Zeile 195, G7.

### SeasonalGenresE2ETests

Quelle: `VideoWebPlayer.Tests/SeasonalGenresE2ETests.cs`.

- `Login_ShowsOnlyActiveAuthorizedSectionsInOrder_WithWatchedMark` — Zeile 85, G3.
- `SeasonalCards_OpenMatchingMovieCollectionShowAndSingletonTargets` — Zeile 100, G3.
- `WebUsesAuthenticatedHttpContract_AndAnonymousApiIsUnauthorized` — Zeile 114, G3.
- `OpenHome_RemovesExpiredSectionsWithoutNavigation_AndReloadStaysEmpty` — Zeile 134, G3.

### SegmenterProcessSupportTests

Quelle: `VideoWebPlayer.Tests/Services/SegmenterProcessSupportTests.cs`.

- `StartRealProcess_UnstartableBinary_LogsCauseAndReturnsNull` — Zeile 86, G3.

### SerilogProcessTests

Quelle: `VideoWebPlayer.Tests/SerilogProcessTests.cs`.

- `Application_WritesStartupLogs_ToConsoleAndFile` — Zeile 21, G3.

### TempDirectoryCleanupTests

Quelle: `VideoWebPlayer.Tests/Helpers/TempDirectoryCleanupTests.cs`.

- `DeleteBestEffort_KillsRegisteredProcessTree` — Zeile 66, G3.

### TVSenderAdminClipBlocksE2ETests

Quelle: `VideoWebPlayer.Tests/TVSenderAdminClipBlocksE2ETests.cs`.

- `Sendeplan_ClipFillBlock_ShowsBlockCardAndDetailOverlay` — Zeile 102, G3.

### TVSenderAdminClipGroupsE2ETests

Quelle: `VideoWebPlayer.Tests/TVSenderAdminClipGroupsE2ETests.cs`.

- `ClipGroupsTab_CreateRenameDeleteGroup` — Zeile 79, G3.
- `ClipGroupsTab_TrailerGroupVisible_ButProtected` — Zeile 106, G3.
- `ClipGroupsTab_AssignAndRemoveClipViaCandidates` — Zeile 132, G3.
- `RuleEditor_ShowsClipGroupSelectionAndGraceField` — Zeile 171, G3.
- `GeneratedSchedule_ContainsVisibleClipSlots` — Zeile 243, G3.

### TVSenderAdminDayBarE2ETests

Quelle: `VideoWebPlayer.Tests/TVSenderAdminDayBarE2ETests.cs`.

- `Sendeplan_DayBar_SelectsSingleDay` — Zeile 66, G3.

### TVSenderAdminE2ETests

Quelle: `VideoWebPlayer.Tests/TVSenderAdminE2ETests.cs`.

- `Admin_CreateEditDeactivateDeleteRule` — Zeile 87, G3.
- `Admin_ProbeReset_SingleItemAndAllFailed` — Zeile 336, G3.
- `Admin_GenreRule_MultiSelectAndSourceFilter` — Zeile 377, G3.
- `Admin_GenreRotationRule_WithoutGenreSelection_SavesAllGenres` — Zeile 455, G3.
- `NonAdmin_SeesNotAuthorized` — Zeile 514, G3.
- `Admin_StandbyClip_PickAndPersist` — Zeile 534, G3.
- `Admin_ContentScope_SelectAndPersist` — Zeile 563, G3.
- `Admin_ContentScope_AllContent_SchedulesUnreleased` — Zeile 594, G3.
- `TVSenderAdmin_RepeatGenerate_ProducesNoDisplacedSeries` — Zeile 669, G3.

### TVSenderAdminE2ETests_AgeWindow

Quelle: `VideoWebPlayer.Tests/TVSenderAdminE2ETests_AgeWindow.cs`.

- `Admin_AgeWindows_SetAndPersist` — Zeile 26, G3.
- `Admin_UnknownRatingMode_SelectAndPersist` — Zeile 48, G3.
- `Admin_AgeWindows_InvalidInput_ShowsError` — Zeile 72, G3.
- `Admin_RuleDiagnosis_ShowsAgeWindowReason` — Zeile 86, G3.
- `Admin_AgeWindowedContent_ScheduledAtNight` — Zeile 101, G3.

### TVSenderAdminE2ETests_FfmpegDownload

Quelle: `VideoWebPlayer.Tests/TVSenderAdminE2ETests_FfmpegDownload.cs`.

- `Admin_DownloadsFfmpegTools_WhenMissing` — Zeile 76, G3.
- `Admin_DownloadFails_ShowsErrorAlert` — Zeile 121, G3.

### TVSenderAdminValidityE2ETests

Quelle: `VideoWebPlayer.Tests/TVSenderAdminValidityE2ETests.cs`.

- `Admin_OneTimeRule_CreateViaDialog_ShowsWindowLabel` — Zeile 95, G3.
- `Admin_OneTimeDialog_WithoutBoundsOrReversedBounds_ShowsEditError` — Zeile 128, G3.
- `Admin_InvalidRecurringRule_SortsLastWithWarningChip` — Zeile 150, G3.
- `Admin_ExpiredOneTimeRule_PurgedByGenerateNow` — Zeile 178, G3.
- `Admin_WeeklyValidity_CreateViaDialog` — Zeile 214, G3.
- `Admin_HolidayWindow_CreateViaDialog` — Zeile 240, G3.
- `Admin_AnnualWindow_CreateAndEditRoundtrip` — Zeile 262, G3.
- `Admin_MonthlyWindow_CreateAndEditRoundtrip` — Zeile 295, G3.

### TvSenderOnAirE2ETests

Quelle: `VideoWebPlayer.Tests/TvSenderOnAirE2ETests.cs`.

- `Admin_TogglesBackOnAir_StreamAndPlayerResume` — Zeile 109, G2.

### UdpDiscoveryListenerTests

Quelle: `VideoWebPlayer.Tests/UdpDiscoveryListenerTests.cs`.

- `Start_AnswersDiscoveryRequest_WithResolvedAddress` — Zeile 18, G3.
- `Start_ResolvesAddress_PerRequest` — Zeile 40, G3.
- `Start_LogsWarning_AndKeepsListening_WhenFactoryThrows` — Zeile 66, G3.
- `Stop_ReleasesSocket_WithoutIncomingDatagram` — Zeile 113, G3.
- `Start_LogsError_WhenPortAlreadyBound` — Zeile 158, G3.
- `Start_AfterStop_RebindsPort_AndAnswers` — Zeile 186, G3.
- `Start_CalledTwice_KeepsSingleListener_AndStopReleasesPort` — Zeile 223, G3.

### UnlockedMediaE2ETests

Quelle: `VideoWebPlayer.Tests/UnlockedMediaE2ETests.cs`.

- `Admin_Can_Unlock_TVShow_And_MovieCollection_For_User` — Zeile 110, G4.

### UnlockedSourceE2ETests

Quelle: `VideoWebPlayer.Tests/UnlockedSourceE2ETests.cs`.

- `Regular_User_Can_Open_Unlock_Source_And_Only_Unlocked_Entries_Are_Shown` — Zeile 115, G7.

### UpdatesPageE2ETests

Quelle: `VideoWebPlayer.Tests/UpdatesPageE2ETests.cs`.

- `Admin_Navigates_To_Updates_Page_And_Sees_Structured_Status` — Zeile 122, G8.
- `Admin_Checks_For_Updates_And_Refreshes_Changed_Data` — Zeile 155, G8.
- `Admin_Edits_Resets_And_Saves_Update_Configuration` — Zeile 191, G8.
- `Admin_Installs_Update_Via_Static_Progress_Page` — Zeile 262, G8.
- `Update_Progress_Page_Returns_To_Admin_When_Nothing_Is_Installable` — Zeile 293, G8.
- `Updates_Page_Disables_Manual_Actions_When_Busy_Or_Locked` — Zeile 311, G8.
- `Updates_Page_Remains_Usable_On_Mobile_Viewport` — Zeile 340, G8.

### VideoWebPlayerClientTests_DeviceRunEndToEnd

Quelle: `VideoWebPlayer.Tests/ClientLibrary/VideoWebPlayerClientTests_DeviceRunEndToEnd.cs`.

- `PairedDevice_ListsPlaylists_StartsPlayback_ReportsProgressAndAdvances` — Zeile 17, G3.
- `RevokedDevice_ReportsOneClearErrorOnNextRenewal` — Zeile 49, G3.

### VideoWebPlayerClientTests_DeviceTokenHeader

Quelle: `VideoWebPlayer.Tests/ClientLibrary/VideoWebPlayerClientTests_DeviceTokenHeader.cs`.

- `DeviceToken_IsSentAsApiKeyOnEveryRequest` — Zeile 18, G3.
- `WithoutDeviceToken_NoApiKeyHeaderIsSent` — Zeile 35, G3.
- `ForeignApiKeyOnTheHttpClient_SurvivesTheDeviceToken` — Zeile 56, G3.
- `DeviceToken_IsPerClientInstance_AndNotShared` — Zeile 80, G3.

### VideoWebPlayerClientTests_Pairing

Quelle: `VideoWebPlayer.Tests/ClientLibrary/VideoWebPlayerClientTests_Pairing.cs`.

- `PairingExchangeAsync_WithValidCode_ReturnsDecryptableDeviceToken` — Zeile 23, G3.
- `PairingExchangeAsync_WithInvalidCode_ThrowsUnauthorized` — Zeile 40, G3.
- `PairingBootstrapAsync_WithValidTicket_ReturnsDeviceTokenSessionAndRefreshToken` — Zeile 54, G3.
- `PairingBootstrapAsync_WithUnknownTicket_ThrowsUnauthorized` — Zeile 76, G3.

### VideoWebPlayerClientTests_PathBase

Quelle: `VideoWebPlayer.Tests/ClientLibrary/VideoWebPlayerClientTests_PathBase.cs`.

- `RequestItems_UnderSimulatedProxyPathBase_ReachesApi` — Zeile 64, G3.

### VideoWebPlayerClientTests_PlaylistSessionRenewal

Quelle: `VideoWebPlayer.Tests/ClientLibrary/VideoWebPlayerClientTests_PlaylistSessionRenewal.cs`.

- `PlaybackNavigation_SurvivesExpiredSessionBetweenCalls` — Zeile 19, G3.
- `PagedReadWithCancellationToken_SurvivesExpiredSession` — Zeile 43, G3.
- `RenameWithPut_SurvivesExpiredSession` — Zeile 55, G3.
- `SortModeChangeWithPatch_SurvivesExpiredSession` — Zeile 67, G3.
- `ReorderWithPut_SurvivesExpiredSession` — Zeile 87, G3.
- `CoverDeletionWithDelete_SurvivesExpiredSession` — Zeile 106, G3.
- `PlaylistDeletionWithDelete_SurvivesExpiredSession` — Zeile 118, G3.

### VideoWebPlayerClientTests_ProgramGuide

Quelle: `VideoWebPlayer.Tests/ClientLibrary/VideoWebPlayerClientTests_ProgramGuide.cs`.

- `PairedDevice_RequestProgramGuideNow_ReturnsCurrentAndNext` — Zeile 55, G3.
- `PairedDevice_RequestProgramGuideUpcoming_ReturnsBoundedEntries` — Zeile 76, G3.

### VideoWebPlayerClientTests_Reauthorization

Quelle: `VideoWebPlayer.Tests/ClientLibrary/VideoWebPlayerClientTests_Reauthorization.cs`.

- `ExpiredSession_IsRenewedOnce_AndRequestRepeated` — Zeile 22, G3.
- `ForbiddenAnswer_IsFinal_AndTriggersNoRenewal` — Zeile 36, G3.
- `NotFoundAnswer_IsFinal_AndTriggersNoRenewal` — Zeile 52, G3.
- `ParallelRequestsAfterExpiry_RenewTheSessionOnlyOnce` — Zeile 65, G3.
- `AfterDeviceRevocation_ExpiredSessionFailsWithoutEndlessRetry` — Zeile 80, G3.
- `AfterRepairing_UnauthorizedCarriesNoStaleCause` — Zeile 106, G3.
- `WithoutDeviceSession_UnauthorizedStaysPlain` — Zeile 135, G3.

### VideoWebPlayerClientTests_RenewalCoverage

Quelle: `VideoWebPlayer.Tests/ClientLibrary/VideoWebPlayerClientTests_RenewalCoverage.cs`.

- `PictureFetch_SurvivesExpiredSession` — Zeile 23, G3.
- `SourceIconFetch_SurvivesExpiredSession` — Zeile 36, G3.
- `DeleteSource_SurvivesExpiredSession` — Zeile 49, G3.
- `ProgressReport_SurvivesExpiredSession` — Zeile 64, G3.
- `ProgressReport_WithoutRenewal_FailsWithStatusCode` — Zeile 81, G3.

### VideoWebPlayerClientTests_Session

Quelle: `VideoWebPlayer.Tests/ClientLibrary/VideoWebPlayerClientTests_Session.cs`.

- `RefreshAsync_WithValidRefreshToken_AppliesNewSessionAndRotatesToken` — Zeile 15, G3.
- `RefreshAsync_WithAlreadyUsedRefreshToken_ThrowsInvalidOperation` — Zeile 28, G3.
- `RefreshAsync_WithoutRefreshToken_ThrowsInvalidOperation` — Zeile 41, G3.
- `RefreshAsync_AfterDeviceRevocation_ThrowsInvalidOperationWithClearMessage` — Zeile 49, G3.
- `LogoutAsync_ClearsTokens_AndRevokesSessionOnServer` — Zeile 60, G3.
- `LogoutAsync_WhenServerRefuses_StillClearsTokensLocally` — Zeile 81, G3.
- `LogoutAsync_WithoutSession_ClearsTokensWithoutCallingTheServer` — Zeile 96, G3.

### VideoWebPlayerClientTests_StaleUnauthorized

Quelle: `VideoWebPlayer.Tests/ClientLibrary/VideoWebPlayerClientTests_StaleUnauthorized.cs`.

- `UnauthorizedHandledAfterAnotherRenewal_RepeatsWithoutRenewingAgain` — Zeile 23, G3.
