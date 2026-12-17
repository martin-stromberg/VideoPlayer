# Enums

Enums, die in EF-Konfigurationen (`HasDefaultValue`), Backup-Restore-Defaults
(`OptionalRestore*Defaults` in `VideoWebPlayerBackupData`) oder den zu prüfenden Tabellen eine
Rolle spielen. Alle liegen unter `VideoWebPlayer/Data/`.

## `MediaSourceType`

Datei: `VideoWebPlayer/Data/MediaSourceType.cs`

| Wert | Bedeutung |
|------|-----------|
| `Sftp = 0` | SFTP-Quelle; Restore-Default für `MediaSources.SourceType` |
| `LocalDirectory = 1` | Lokale Quelle |

## `PairingCodeKind`

Datei: `VideoWebPlayer/Data/PairingCodeKind.cs`

| Wert | Bedeutung |
|------|-----------|
| `AdminCode = 0` | Admin-Pairing-Code; Restore-Default für `PairingCodes.Kind` |
| `BootstrapTicket = 1` | Bootstrap-Ticket |
| `DeviceInitiated = 2` | Geräte-initiiert |

## `PlaylistSortMode`

Datei: `VideoWebPlayer/Data/PlaylistSortMode.cs`

| Wert | Bedeutung |
|------|-----------|
| `ByReleaseDate` | `HasDefaultValue` für `Playlist.SortMode` |
| `Manual` | Manuelle Reihenfolge (`PlaylistEntry.SortOrder`) |

## `ProgramSlotStatus`

Datei: `VideoWebPlayer/Data/ProgramSlotStatus.cs`

| Wert | Bedeutung |
|------|-----------|
| `Scheduled = 0` | Geplant; Restore-Default für `ProgramSlots.Status` |
| `Displaced = 1` | Verdrängt |

## `ProgramRuleValidityMode`

Datei: `VideoWebPlayer/Data/ProgramRuleValidityMode.cs`

| Wert | Bedeutung |
|------|-----------|
| `Unrestricted = 0` | Ohne Gültigkeitsfenster; `HasDefaultValue` und Restore-Default für `ProgramRules.ValidityMode` |
| `OneTime = 1` | Einmalig (`ValidFrom`/`ValidTo`) |
| `AnnualWindow = 2` | Jährliches Fenster (`ValidFromDay`/`ValidToDay`) |
| `MonthlyWindow = 3` | Monatliches Fenster |
| `WeeklyWindow = 4` | Wochentage (`ValidWeekdays`) |
| `HolidayWindow = 5` | Feiertagsfenster (`ValidHolidayAnchor` ± Tage) |

## `ProgramScheduleContentScope`

Datei: `VideoWebPlayer/Data/ProgramScheduleContentScope.cs`

| Wert | Bedeutung |
|------|-----------|
| `SharedOnly = 0` | Nur freigegebene Inhalte; Restore-Default für `Setups.ProgramScheduleContentScope` |
| `AllContent = 1` | Alle Inhalte |

## `ProgramScheduleUnknownRatingMode`

Datei: `VideoWebPlayer/Data/ProgramScheduleUnknownRatingMode.cs`

| Wert | Bedeutung |
|------|-----------|
| `RestrictToNightWindow = 0` | Unbekannte Freigabe nur im Nachtfenster; Restore-Default für `Setups.ProgramScheduleUnknownRatingMode` (produktiver Default; Tests seeden explizit `Unrestricted`) |
| `Unrestricted = 1` | Unbekannte Freigabe jederzeit |

## `ProgramCursorContentType`

Datei: `VideoWebPlayer/Data/ProgramCursorContentType.cs`

| Wert | Bedeutung |
|------|-----------|
| `Movie = 0` | Cursor zeigt auf Film |
| `TVShowEpisode = 1` | Cursor zeigt auf Episode |
| `PlaylistEntry = 2` | Cursor zeigt auf Playlist-Eintrag |
| `Trailer = 3` | Cursor zeigt auf Trailer |
| `MediaItem = 4` | Cursor zeigt auf MediaItem |

## `ProgramRuleType`

Datei: `VideoWebPlayer/Data/ProgramRuleType.cs`

| Wert | Bedeutung |
|------|-----------|
| `SeriesFixedTime = 0` | Serie zur festen Zeit |
| `MoviePrimeTime = 1` | Spielfilm-Hauptzeit |
| `GenreRotation = 2` | Genre-Rotation |
| `Repeat = 3` | Wiederholung |
| `HolidaySpecial = 4` | Feiertags-Special |
| `Filler = 5` | Füllmaterial |

## `ProgramRuleRecurrence`

Datei: `VideoWebPlayer/Data/ProgramRuleRecurrence.cs`

| Wert | Bedeutung |
|------|-----------|
| `Daily = 0` | Täglich |
| `Weekly = 1` | Wöchentlich |
| `Once = 2` | Einmalig |
| `Holiday = 3` | An Feiertagen |
| `Weekday = 4` | Werktags |
| `Weekend = 5` | Wochenende |

## `ProgramRuleMaterialType`

Datei: `VideoWebPlayer/Data/ProgramRuleMaterialType.cs`

| Wert | Bedeutung |
|------|-----------|
| `TVShow = 0` | Serie |
| `Movie = 1` | Film |
| `MovieCollection = 2` | Filmsammlung |
| `Genre = 3` | Genre-Material (über `ProgramRuleGenres`/`ProgramRuleMediaSources`) |
| `Playlist = 4` | Playlist |
| `Trailer = 5` | Trailer |
| `MediaSourceClips = 6` | Clips einer Quelle |

## `ProgramRuleHolidayAnchor`

Datei: `VideoWebPlayer/Data/ProgramRuleHolidayAnchor.cs`

| Wert | Bedeutung |
|------|-----------|
| `NewYear = 0` … `NewYearsEve = 11` | Deutsche Feiertagsanker: Neujahr, Karfreitag, Ostersonntag/-montag, Himmelfahrt, Pfingstsonntag/-montag, 1. Advent, Heiligabend, 1./2. Weihnachtstag, Silvester |
