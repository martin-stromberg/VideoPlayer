# Test-Ergebnisse

## Ergebnis

**Status:** Keine Fehler

Ausgeführt (Branch `task/issue-389-9fccfb4dd57c4053b668d00c200e1fdd-fix-abruf-der-quelleninhalte-r`):

- `dotnet build VideoPlayer.sln` (Debug): **0 Fehler, 0 Warnungen**
- `dotnet build VideoPlayer.sln -c Release`: **0 Fehler** (139 Warnungen, alle bekannte `BL0008`-Bestandswarnungen in `Components/Account/Pages`, nicht neu)
- Deterministische Lane: `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --filter "Category!=E2E&Category!=OsInterface" --collect:"XPlat Code Coverage"` → **2557/2557 bestanden** (~1,5 min)
- OsInterface-Lane (Browser-E2E, echte Prozesse, Ports): `--filter "Category=OsInterface"` → **433 Tests: 429 bestanden, 2 fehlgeschlagen (Flaker, siehe unten), 2 übersprungen (dokumentierte Skips)** (~5,8 min)

**Flaker (ehrlich benannt, jeweils einzeln zweifach wiederholt, dann bestanden):**

- `VideoWebPlayer.Tests.TVSenderAdminClipBlocksE2ETests.Sendeplan_ClipFillBlock_ShowsBlockCardAndDetailOverlay` — Playwright-Timeout im Volllauf (`ToHaveCountAsync(".tvsender-clip-block")` erwartete 2, war 0). Einzeln wiederholt: 2/2 bestanden. Fachlich unabhängig vom URL-Fix (TV-Sender-Clipblöcke, Browser-Timing unter Last).
- `VideoWebPlayer.Tests.TvSenderOnAirE2ETests.Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage` — Playwright-Timeout (`#live-tv-video` sichtbar, 30 s). Einzeln wiederholt: 2/2 bestanden. Ebenfalls Last-/Timing-Flaker, ohne Bezug zur Änderung.

**Übersprungen (legitime, im Code dokumentierte Bestandsskips — nicht aus diesem Auftrag):**

- `Services.FfmpegToolDownloadServiceTests_Install.Run_OnUnix_SetsExecutableBit` — `Assert.SkipWhen(OperatingSystem.IsWindows())`, Unix-Dateirechte unter Windows nicht prüfbar.
- `DevicePlaylistE2ETests_Playback.PairedDevice_ReportsProgressForMovieWithoutCollection_ContinueWatchingListStillLoads` — `Fact(Skip=…)`; dokumentiert einen separaten, auftragsfremden Bestandsbefund (`api/continue-watching` 500 bei Film ohne Filmsammlung).

## Fehlgeschlagene Tests

Keine — die zwei Volllauf-Ausfälle sind oben genannte Flaker und gingen bei der Pflicht-Einzelwiederholung (2× je Test) durch. Sie sind hier nicht als Fehler geführt, aber benannt.

## Nachlauf-Teillauf (Commit `66a7bef`, Konventionstest-Fix)

Nach der Nachbesserung am `PathBaseUrlConventionTests` (linke Wortgrenze in den
Attribut-Mustern) wurde kein erneuter Volllauf ausgeführt — der Vollaufstrag-Lauf
oben bleibt der Beleg für die Gesamtsuite; der Delta-Commit ändert ausschließlich
Testcode. Ausgeführt und grün:

- `PathBaseUrlConventionTests` (15 Tests, inkl. der drei neuen Theorien) + `VideoWebPlayerClientTests_RequestUriResolution` (3) + `MediaSearchSelectorTests` (7) → **25/25 bestanden** (Debug, `--filter "FullyQualifiedName~PathBaseUrlConventionTests|FullyQualifiedName~RequestUriResolution|FullyQualifiedName~MediaSearchSelectorTests"`)
- `VideoWebPlayerClientTests_PathBase` (`[OsInterface]`, Proxy-Simulation) → **1/1 bestanden** (~5 s)
- Mutationsprobe (außerhalb der Suite): temporäre Probe-Dateien mit echten Verstößen und Fehlalarm-Kandidaten in den Scan-Verzeichnissen → Scan meldete exakt die echten Verstöße, keine Fehlalarme; Probe-Dateien entfernt, Scan gegen Bestand grün. Belegt in `review-code.md`.

## E2E-Abdeckung

| Szenario | Test / Testklasse | Ergebnis |
|----------|-------------------|----------|
| (Pflicht) Client-Request unter PathBase erreicht die API, obwohl ein „Proxy" präfix-lose Requests mit 404 ablehnt | `ClientLibrary/VideoWebPlayerClientTests_PathBase.RequestItems_UnderSimulatedProxyPathBase_ReachesApi` (`[OsInterface]`, `IStartupFilter`-Proxy-Simulation) | Bestanden (22 s) |
| (Optional) Backup-Upload-Redirect bleibt korrekt | `BackupUploadE2ETests` (11 Tests, u. a. `ValidFile_ShowsProgressAndImportsBackup`, `InvalidFile_ShowsError` — asserten `ToHaveURLAsync("/admin/backups?…")`) | Bestanden |

Im Plan geforderte Testszenarien — alle vorhanden und grün:

| Geplanter Test | Ergebnis |
|----------------|----------|
| `RequestSourceItems_ResolvesWithinBaseAddressPath` | Bestanden |
| `RequestItemsAsync_ResolvesWithinBaseAddressPath` | Bestanden |
| `PathAbsoluteEndpoint_IsNormalizedToRelative` | Bestanden |
| `NoPathAbsoluteAppUrls_InClientUiAndJs` (`PathBaseUrlConventionTests`) | Bestanden |
| `RequestItems_UnderSimulatedProxyPathBase_ReachesApi` | Bestanden |
| `MediaSearchSelectorTests.HttpCall_ItemsEndpoint_ReceivesCorrectUrl` (angepasster Bestandstest) | Bestanden |

## Reale End-to-End-Abnahme

Anforderung berührt UI und Netzwerk → reale Abnahme erforderlich. Der vom Plan vorgesehene reale Nachweis ist der `[OsInterface]`-Integrationstest mit Proxy-Simulation (echter HTTP-Stack: `WebApplicationFactory`, volle Middleware-Pipeline inkl. `UsePathBase`-Äquivalent, echtes Routing, echte SQLite-DB; die `IStartupFilter`-Middleware lehnt präfix-lose Requests mit 404 ab wie ein Reverse Proxy). Zusätzlich wurde die Anwendung real unter `PathBase=/videoplayer` gestartet und über TCP/Kestrel sowie mit einem echten Chromium-Browser geprüft.

| Szenario | Durchgeführt über | Ergebnis |
|----------|-------------------|----------|
| Happy Path — Client-Request unter PathBase erreicht die API, obwohl präfix-lose Requests abgelehnt werden (Akzeptanzszenarien 1–3) | `VideoWebPlayerClientTests_PathBase` (echte Gerätepaarung über `PairDeviceAsync`, dann `RequestItemsAsync` durch den echten Sendepfad; aufgezeichnete `RequestUri.AbsolutePath` = `/videoplayer/api/items`, alle Requests innerhalb des Präfixes, Antwort nicht vom Simulations-404) | Bestanden |
| Anwendung läuft real unter PathBase; `<base href>` trägt das Präfix; relativ referenzierte Assets/API lösen im Präfix auf (Akzeptanzszenarien 1, 4, 5, 6 — Auflösungsmechanik) | Real gestarteter Prozess: `dotnet VideoWebPlayer/bin/Release/net10.0/VideoWebPlayer.dll` mit `PathBase=/videoplayer` (über `appsettings.Local.json`, Content-Root = `VideoWebPlayer/`), Kestrel `http://127.0.0.1:5678`. Belege: `GET /videoplayer/` → 200 mit `<base href="/videoplayer/">`; `GET /videoplayer/api/items` → 401 (Endpunkt im Präfix erreicht, Auth erforderlich — kein 404); `GET /videoplayer/js/continueWatching.js` → 200, Inhalt `fetch('api/continue-watching/progress')` relativ; `GET /videoplayer/js/backupUpload.js` → 200, `location.assign('admin/backups?…')` relativ; Erstbenutzer-Redirect blieb im Präfix (`/videoplayer/Account/Register`). Echter Chromium-Browser (Playwright): `page.goto('/videoplayer/')` → 200; im Seitenkontext `fetch("js/continueWatching.js")` → 200 und `fetch("api/items")` → 401 — Browser-Auflösung gegen `<base href>` im Präfix bestätigt | Bestanden |
| Ausgangszustand ohne PathBase / Rückwärtskompatibilität (Akzeptanzszenario 7) | Volle Suite läuft unter Root-PathBase; zusätzlich realer Lauf ohne `PathBase`-Konfiguration: `GET /` → 200, `GET /api/items` → 401 — unverändertes Verhalten | Bestanden |
| Echter Browser-E2E hinter ablehnendem Reverse Proxy (z. B. nginx `location /videoplayer/`) | In dieser Umgebung nicht aufsetzbar (kein echter Proxy konfigurierbar) | Nicht durchführbar — dokumentierter Verzicht: `requirement.md` erklärt den echten Proxy-Nachweis zur Nicht-Voraussetzung; `plan.md` Scope-Ausschluss #4 bestätigt dies und legt die Proxy-Simulation als geplanten Ersatznachweis fest (siehe Zeile 1 dieser Tabelle). Hinweis: `UsePathBase` (.NET 10) lehnt präfix-lose Requests selbst nicht ab — ohne Proxy routet die App auch `/api/items` direkt, ein Browser-E2E ohne ablehnende Instanz könnte den Bug daher gar nicht zeigen |

## Sichtprüfung der Abnahme-Screenshots

**Status:** Alle geprüft, keine Defekte

Einordnung: Der Fix ist ein URL-Fix ohne jede sichtbare Änderung — es gibt kein Pixel-Delta, das ein Screenshot belegen könnte. Im Rahmen der realen Abnahme wurde dennoch ein echter Browser-Screenshot der unter `/videoplayer/` laufenden Anwendung erzeugt, um das Rendern unter PathBase sichtbar zu belegen. Weitere Layout-Screenshots sind nicht sinnvoll erzeugbar: eine ablehnende Proxy-Topologie ist in der Umgebung nicht aufsetzbar (siehe reale Abnahme), und unter Root-PathBase ist die Anzeige identisch zum unveränderten Verhalten (die bestehende Playwright-Lane mit 429 bestandenen Tests — darunter dedizierte Layout-Tests wie `PlaylistDetailLayoutE2ETests` — deckt das Regressionsrisiko ab).

| Screenshot | Szenario | Ergebnis |
|------------|----------|----------|
| `acceptance-pathbase-home.png` (1280×900) | Anwendung rendert unter `PathBase=/videoplayer` (Erstbenutzer-Redirect → `/videoplayer/Account/Register`); Formular vollständig im Viewport, keine abgeschnittenen Texte, kein Überlauf, keine Überlagerung | Unauffällig |

## Zusammenfassung

- Gesamt: 2990 (deterministische Lane 2557 + OsInterface-Lane 433)
- Bestanden: 2988 (davon 2 Flaker erst nach Einzelwiederholung — oben benannt)
- Fehlgeschlagen: 0 (nach Flaker-Wiederholung; Volllauf-Ausfälle dokumentiert)
- Übersprungen: 2 (dokumentierte Bestandsskips)

## Testabdeckung

**Abdeckung:** 94,4 % Zeilen (`coverage.cobertura.xml`, nur deterministische Lane — das CI-Deckungsgate misst ebenfalls nur diese Lane; OsInterface-/Browser-Tests laufen ohne Coverage-Erfassung)

Geänderte Zeilen dieses Auftrags sind gecovert: `VideoWebPlayerClient.cs:698` (`api/items` ohne führenden Slash, 8 Treffer), `VideoWebPlayerClient.Pairing.cs:113` (`endPoint.TrimStart('/')`, 119 Treffer).

Hinweis zur Interpretation: Dateien, die ausschließlich durch die OsInterface-Lane ausgeübt werden (Razor-Seiten, Controller, `Program.cs`, Hosting-Code), zeigen hier 0 % bzw. niedrige Werte — sie sind dadurch nicht ungetestet, sondern in der nicht gemessenen Lane abgedeckt.

| Datei | Abdeckung |
|-------|-----------|
| `VideoWebPlayer/Components/Pages/TV/TVShowDetails.razor` | 0.3% |
| `VideoWebPlayer/Services/SftpMediaSourceReader.cs` | 1.4% |
| `VideoWebPlayer/Services/FfmpegToolDownloadService.cs` | 6.6% |
| `VideoWebPlayer.Client/VideoWebPlayerClient.Playlists.cs` | 9.1% |
| `VideoWebPlayer.Client/VideoWebPlayerClient.Pairing.cs` | 9.5% |
| `VideoWebPlayer/Services/FavoritesService.cs` | 15.2% |
| `VideoWebPlayer.Client/VideoWebPlayerClient.cs` | 17.6% |
| `VideoWebPlayer/Components/Playlists/PlaylistForm.razor` | 18.8% |
| `VideoWebPlayer/Components/Playlists/PlaylistDeletePendingState.cs` | 20.0% |
| `VideoWebPlayer/Controllers/Exceptions/ForbiddenAccessException.cs` | 33.3% |
| `VideoWebPlayer/Controllers/Exceptions/RecordNotFoundException.cs` | 33.3% |
| `VideoWebPlayer/Services/Exceptions/ContinueWatchingConfirmationRequiredException.cs` | 33.3% |
| `VideoWebPlayer/Services/Exceptions/DiscoveryUrlValidationException.cs` | 33.3% |
| `VideoWebPlayer/Services/Exceptions/ManualSortOrderConfirmationRequiredException.cs` | 33.3% |
| `VideoWebPlayer/Services/Exceptions/PlaylistAccessDeniedException.cs` | 33.3% |
| `VideoWebPlayer/Services/Exceptions/PlaylistNameAlreadyExistsException.cs` | 33.3% |
| `VideoWebPlayer/Services/Exceptions/PlaylistNotInManualSortModeException.cs` | 33.3% |
| `VideoWebPlayer/Services/Exceptions/UploadedCoverReplacementConfirmationRequiredException.cs` | 33.3% |
| `VideoWebPlayer/Components/Shared/Media/MediaBox.razor` | 35.8% |
| `VideoWebPlayer/Migrations/20260830194227_UpdateMediaItemNavigations.cs` | 37.8% |
| `VideoWebPlayer/Controllers/PicturesController.cs` | 39.0% |
| `VideoWebPlayer/Migrations/20260307042726_RemoveMediaSourceTextIcon.cs` | 40.0% |
| `VideoWebPlayer/Services/Updates/VideoWebPlayerUpdateSourceFactory.cs` | 42.9% |
| `VideoWebPlayer/Services/MdnsAdvertiserWorker.cs` | 43.6% |
| `VideoWebPlayer/Services/Authentication/IAuthService.cs` | 44.1% |
| `VideoWebPlayer/Components/Account/Pages/Shared/LoginForm.razor` | 44.4% |
| `VideoWebPlayer/Components/Playlists/PlaylistGenreEditor.razor` | 44.7% |
| `VideoWebPlayer/Components/Playlists/PlaylistFormState.cs` | 45.5% |
| `VideoWebPlayer/Migrations/20260830182331_MakePictureMediaItemIdNullable.cs` | 45.9% |
| `VideoWebPlayer/Migrations/20250810141338_UpdateMediaModels2.cs` | 47.7% |
| `VideoWebPlayer.Client/Models/DtoSource.cs` | 50.0% |
| `VideoWebPlayer/Controllers/MediaFileContentTypes.cs` | 50.0% |
| `VideoWebPlayer/Data/Entities/WatchedEntry.cs` | 50.0% |
| `VideoWebPlayer/Data/GenreName.cs` | 50.0% |
| `VideoWebPlayer/Data/MediaSourceUser.cs` | 50.0% |
| `VideoWebPlayer/Data/MovieGenre.cs` | 50.0% |
| `VideoWebPlayer/Data/PlaylistGenre.cs` | 50.0% |
| `VideoWebPlayer/Data/ProgramClipGroupItem.cs` | 50.0% |
| `VideoWebPlayer/Data/ProgramRuleMediaSource.cs` | 50.0% |
| `VideoWebPlayer/Data/TVShowGenre.cs` | 50.0% |
| `VideoWebPlayer/Data/TvSenderUserAccess.cs` | 50.0% |
| `VideoWebPlayer/Migrations/20250817090813_UpdateMediaModels21.cs` | 50.0% |
| `VideoWebPlayer/Migrations/20260810152703_RenameEpisodeBackgroundImageColumns.cs` | 50.0% |
| `VideoWebPlayer/Services/RecentEntryService.cs` | 50.5% |
| `VideoWebPlayer/Services/Backups/RestoreInProgressMiddleware.cs` | 52.9% |
| `VideoWebPlayer/Migrations/20261022190000_AddProgramRuleCursorStrandKey.cs` | 53.8% |
| `VideoWebPlayer/Services/GenreService.cs` | 53.8% |
| `VideoWebPlayer/Services/EventManager.cs` | 54.1% |
| `VideoWebPlayer/Migrations/20250810140938_UpdateMediaModels1.cs` | 54.6% |
| `VideoWebPlayer/Services/UnlockedMediaService.cs` | 56.5% |
| `VideoWebPlayer/Services/FfprobeMediaDurationProbe.cs` | 58.0% |
| `VideoWebPlayer/Services/MediaUpdateNotificationService.cs` | 58.7% |
| `VideoWebPlayer/Data/TVShowEpisode.cs` | 58.8% |
| `VideoWebPlayer/Migrations/20260907043451_AddSortOrderToPlaylistEntries.cs` | 58.8% |
| `VideoWebPlayer/Migrations/20260913154406_AddPlaylistIdToContinueWatchingEntry.cs` | 59.3% |
| `VideoWebPlayer/Migrations/20250814180536_UpdateMediaModels8.cs` | 60.0% |
| `VideoWebPlayer/Migrations/20250816072812_UpdateMediaModels13.cs` | 60.0% |
| `VideoWebPlayer/Migrations/20260305091241_AddMediaSourceIcon.cs` | 60.0% |
| `VideoWebPlayer/Migrations/20261005171612_AddSetupDiscoveryPublicBaseUrl.cs` | 60.0% |
| `VideoWebPlayer/Migrations/20261021033436_AddMediaItemDuration.cs` | 60.0% |
| `VideoWebPlayer/Migrations/20261026154346_AddSetupLiveStreamStandbyMediaItem.cs` | 60.0% |
| `VideoWebPlayer/Services/ProgramGuideEntryText.cs` | 60.0% |
| `VideoWebPlayer/Migrations/20250816071104_UpdateMediaModels12.cs` | 61.1% |
| `VideoWebPlayer/Migrations/20250817132350_UpdateMediaModels22.cs` | 61.1% |
| `VideoWebPlayer/Components/Pages/Admin/TVSenderAdminClipGroups.razor` | 61.3% |
| `VideoWebPlayer/Services/Backups/VideoWebPlayerBackupFacade.cs` | 61.4% |
| `VideoWebPlayer/Controllers/ActorsController.cs` | 61.5% |
| `VideoWebPlayer/Migrations/20260810144513_AddPictureGeneratedBackgroundProperties.cs` | 61.5% |
| `VideoWebPlayer/Components/Pages/Admin/TVSenderAdmin.razor` | 61.6% |
| `VideoWebPlayer/Migrations/20250817135431_UpdateMediaModels23.cs` | 61.9% |
| `VideoWebPlayer/Migrations/20260914210317_AddPlaylistCoverFields.cs` | 62.0% |
| `VideoWebPlayer/Migrations/20261025181945_AddAgeRatings.cs` | 62.1% |
| `VideoWebPlayer/Migrations/20250814162930_UpdateMediaModels7.cs` | 62.3% |
| `VideoWebPlayer/Migrations/20250812173712_UpdateMediaModels5.cs` | 62.4% |
| `VideoWebPlayer/Migrations/20261028185914_AddProgramRuleValidity.cs` | 62.7% |
| `VideoWebPlayer/Components/Playlists/PlaylistDetail.razor` | 62.8% |
| `VideoWebPlayer/Migrations/20260810144442_AddEpisodeBackgroundImageProperties.cs` | 62.8% |
| `VideoWebPlayer/Migrations/20250817074737_UpdateMediaModels19.cs` | 63.2% |
| `VideoWebPlayer/Migrations/20250815153324_UpdateMediaModels10.cs` | 63.6% |
| `VideoWebPlayer/Migrations/20250817060241_UpdateMediaModels16.cs` | 63.6% |
| `VideoWebPlayer/Migrations/20250818183736_UpdateMediaModels24.cs` | 63.6% |
| `VideoWebPlayer/Migrations/20260225191438_AddMediaCollectionClassifyable.cs` | 63.6% |
| `VideoWebPlayer/Migrations/20260810051034_AddApplicationTitleToSetup.cs` | 63.6% |
| `VideoWebPlayer/Migrations/20260827164650_AddContinueWatchingEndThresholdSeconds.cs` | 63.6% |
| `VideoWebPlayer/Migrations/20260920024035_AddPlaylistIsPublic.cs` | 63.6% |
| `VideoWebPlayer/Migrations/20260922180232_AddMediaSourceSourceType.cs` | 63.6% |
| `VideoWebPlayer/Migrations/20261004173814_AddSetupMdnsAdvertisementEnabled.cs` | 63.6% |
| `VideoWebPlayer/Migrations/20261021053951_AddProgramSlotStatus.cs` | 63.6% |
| `VideoWebPlayer/Migrations/20261021122743_AddMediaItemDurationProbeAttempts.cs` | 63.6% |
| `VideoWebPlayer/Migrations/20261022074936_AddMovieMediaItemIsTrailer.cs` | 63.6% |
| `VideoWebPlayer/Migrations/20261023050115_AddSetupTvSenderEnabled.cs` | 63.6% |
| `VideoWebPlayer/Migrations/20261026054645_AddMediaSourceHiddenInMenu.cs` | 63.6% |
| `VideoWebPlayer/Migrations/20261027051751_AddSetupProgramScheduleContentScope.cs` | 63.6% |
| `VideoWebPlayer/Migrations/20261027093212_AddProgramSlotIsClipFill.cs` | 63.6% |
| `VideoWebPlayer/Migrations/20261108204836_AddSetupTvSenderOnAir.cs` | 63.6% |
| `VideoWebPlayer/Data/ApplicationDbContext.cs` | 63.9% |
| `VideoWebPlayer/Components/Layout/NavMenu.razor` | 64.3% |
| `VideoWebPlayer/Migrations/20261021065049_AddSetupLiveStreamSettings.cs` | 64.3% |
| `VideoWebPlayer/Components/Pages/Admin/GenreAdmin.razor` | 64.7% |
| `VideoWebPlayer/Migrations/20250810082431_AddIsAdminToApplicationUser.cs` | 65.0% |
| `VideoWebPlayer/Migrations/20250813051648_UpdateMediaModels6.cs` | 65.0% |
| `VideoWebPlayer/Migrations/20260307073741_AddScanSettingsToSetup.cs` | 65.0% |
| `VideoWebPlayer/Migrations/20260913160621_FixContinueWatchingEntryNullPlaylistUniqueness.cs` | 65.0% |
| `VideoWebPlayer/Migrations/20260831050031_AddActorRoleAndOrder.cs` | 65.8% |
| `VideoWebPlayer/Migrations/20260820183537_AddManualMetadataEditFlag.cs` | 66.0% |
| `VideoWebPlayer/Migrations/20261027130009_AddProgramScheduleAgeWindows.cs` | 66.0% |
| `VideoWebPlayer/Services/HomeBackgroundImage/HomeBackgroundImageGenerator.cs` | 66.4% |
| `VideoWebPlayer/Data/PlaylistEntryExclusion.cs` | 66.7% |
| `VideoWebPlayer/Data/UnlockedMediaEntry.cs` | 66.7% |
| `VideoWebPlayer/Migrations/20250817063844_UpdateMediaModels18.cs` | 67.6% |
| `VideoWebPlayer/Services/StaticAssetVersioner.cs` | 68.4% |
| `VideoWebPlayer/Migrations/20261025073905_AddSetupsSingleRowIndex.cs` | 68.8% |
| `VideoWebPlayer/Migrations/20260822103156_AddContinueWatchingListOrder.cs` | 69.6% |
| `VideoWebPlayer/Services/LoginIpBlockService.cs` | 70.2% |
| `VideoWebPlayer/Controllers/ItemsController.cs` | 70.5% |
| `VideoWebPlayer/Migrations/20260305103130_AddMediaSourceIconUpload.cs` | 70.7% |
| `VideoWebPlayer/Controllers/SourcesController.cs` | 70.8% |
| `VideoWebPlayer/Services/IProgramScheduleService.cs` | 71.0% |
| `VideoWebPlayer/Services/Backups/VideoWebPlayerBackupDataFactory.cs` | 71.4% |
| `VideoWebPlayer/Services/LiveStreamWorker.cs` | 71.9% |
| `VideoWebPlayer/Services/MediaSourceScanService.cs` | 71.9% |
| `VideoWebPlayer/Extensions/ServiceCollectionExtensions.cs` | 72.6% |
| `VideoWebPlayer/Data/Genre.cs` | 72.7% |
| `VideoWebPlayer/Components/Shared/Media/VideoPlayer.razor` | 73.0% |
| `VideoWebPlayer/Services/LocalMediaSourceReader.cs` | 73.5% |
| `VideoWebPlayer/Components/Playlists/PlaylistEntriesList.razor` | 74.4% |
| `VideoWebPlayer/Data/Entities/ContinueWatchingEntry.cs` | 75.0% |
| `VideoWebPlayer/Data/ProgramRuleClipGroup.cs` | 75.0% |
| `VideoWebPlayer/Data/ProgramRuleGenre.cs` | 75.0% |
| `VideoWebPlayer/Migrations/20250812164844_UpdateMediaModels4.cs` | 75.0% |
| `VideoWebPlayer/Utils/VideoFileExtensions.cs` | 75.0% |
| `VideoWebPlayer/Extensions/LocalConfigurationExtensions.cs` | 76.0% |
| `VideoWebPlayer/Services/Backups/BackupOperationHistoryService.cs` | 76.2% |
| `VideoWebPlayer/Services/LiveStreamStandbySegmenter.cs` | 76.5% |
| `VideoWebPlayer/Data/ApplicationDbContext.PlaylistBackfillMarking.cs` | 76.8% |
| `VideoWebPlayer/Migrations/20260920165219_AddPlaylistBackfillMarkers.cs` | 76.9% |
| `VideoWebPlayer/Migrations/20260924103134_AddPairingBootstrapAndRefreshTokens.cs` | 77.6% |
| `VideoWebPlayer/Services/WatchedStatusService.cs` | 77.9% |
| `VideoWebPlayer/Services/DiscoveryBaseUrlResolver.cs` | 78.0% |
| `VideoWebPlayer/Services/Backups/VideoWebPlayerBackupData.cs` | 78.8% |

## Fehlende Tests

Quelle: `Coverage-Daten` (0 % Zeilenabdeckung in der deterministischen Lane — siehe Hinweis oben: größtenteils nur in der OsInterface-Lane ausgeübte Dateien, kein akutes Defizit dieses Auftrags)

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
- `VideoWebPlayer/Program.cs` — 0 % Abdeckung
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
