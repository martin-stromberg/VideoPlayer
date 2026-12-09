# xunit-/Trait-Testinfrastruktur und lokale Sonderfälle

## Umfang der Testcodebasis

- `VideoWebPlayer.Tests`: **445 C#-Quelldateien** außerhalb von `bin/` und `obj/` (gezählt am 2026-12-09).
- `tools/MarkdownLinkCheck.Tests`: **1 C#-Quelldatei** (`MarkdownLinkCheckerTests.cs`) mit **6 `[Fact]`-Tests**.
- Die in der Anforderung genannte Zahl „über 230 Testdateien“ beschreibt die Größenordnung, ist aber nicht der aktuelle exakte Zählerstand.

## Zentrale Kategorien

Datei: `VideoWebPlayer.Tests/Infrastructure/Testing/TestCategories.cs`

| Konstante | Wert | Zweck |
|---|---|---|
| `TestCategories.E2E` | `"E2E"` | fachlicher Marker für Browser-/Server-End-to-End-Tests |
| `TestCategories.OsInterface` | `"OsInterface"` | Lane-Steuerung für OS-/umgebungsnahe Tests |
| `TestCategories.Flaky` | `"Flaky"` | Retry-/Quarantänemarker, nur zusammen mit OsInterface |

Die Konstanten sind im Quelltext explizit als Stringliterale initialisiert. Die Lane-Filter wirken daher über die exakten Trait-Werte `E2E`, `OsInterface` und `Flaky`.

## Attribute

Alle Attribute liegen in `VideoWebPlayer.Tests/Infrastructure/Testing/` und verwenden das xunit.v3-spezifische Interface `Xunit.v3.ITraitAttribute`.

### `OsInterfaceAttribute`

`OsInterfaceAttribute.cs` Zeilen 1–12:

- `[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = false)]`
- implementiert `ITraitAttribute`
- `GetTraits()` liefert `Category = TestCategories.OsInterface`

Verwendung: **87 Klassen + 1 Methode = 88 Vorkommen**.

### `OsInterfaceFactAttribute`

`OsInterfaceFactAttribute.cs` Zeilen 1–21:

- erbt von `Xunit.FactAttribute`
- implementiert zusätzlich `ITraitAttribute`
- Konstruktor leitet `[CallerFilePath]` und `[CallerLineNumber]` an `FactAttribute` weiter
- `GetTraits()` liefert `Category = OsInterface`

Verwendung: **1 Methode**, `VideoWebPlayer.Tests/Helpers/TempDirectoryCleanupTests.cs` Zeile 65 (`DeleteBestEffort_KillsRegisteredProcessTree`).

### `OsInterfaceTheoryAttribute`

`OsInterfaceTheoryAttribute.cs` Zeilen 1–25:

- erbt von `Xunit.TheoryAttribute`
- implementiert zusätzlich `ITraitAttribute`
- laut XML-Kommentar bewusst reserviert
- Verwendung: **0 Vorkommen**

### `FlakyAttribute`

`FlakyAttribute.cs` Zeilen 1–15:

- `[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = false)]`
- implementiert `ITraitAttribute`
- liefert `Category = Flaky`
- Kommentar verlangt Kombination mit OsInterface und dokumentiertes Flake-Ereignis/Analyzer-Befund

Verwendung: **1 Methode**, `VideoWebPlayer.Tests/TvSenderOnAirE2ETests.cs` Zeile 58 (`Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage`).

## Direkte xunit-Traits

Die einzige im Testprojekt gefundene direkte `[Trait("...", "...")]`-Form ist `[Trait("Category", "E2E")]`:

- **57 Klassen + 32 Methoden = 89 Vorkommen**
- Beispiele: `AboutPageE2ETests.cs` Zeile 13 (Klasse), `BackupUploadE2ETests.cs` Zeilen 125/146/173 (Methoden)

Es wurde kein direkter `Playwright=true`-Trait im Quellbestand gefunden. In den aktuellen CI-Workflows existiert auch kein Filter `Category=E2E&Playwright=true` mehr; die Browser-E2E-Tests werden über `OsInterface` gesteuert. Das ist eine Abweichung zu älteren Beschreibungen und relevant, weil Filtermigrationen nur den tatsächlich vorhandenen Trait-Satz berücksichtigen müssen.

## Konventionstest

`FlakyConventionTests.cs` Zeilen 7–64 prüft per Reflection über alle Typen und Methoden der Testassembly:

1. Jede Methode/Klasse mit `Category=Flaky` muss zusätzlich `Category=OsInterface` tragen (Zeilen 13–22).
2. Jede Methode/Klasse mit `Category=E2E` muss zusätzlich `Category=OsInterface` tragen (Zeilen 24–34).

Der Test aggregiert Traits über `ITraitAttribute.GetTraits()` und prüft Schlüssel/Wert exakt auf `Category` + jeweiligem Wert. Er trägt selbst keinen Lane-Trait und läuft daher in der regulären blockierenden Lane.

## Parallelisierung und Collections

`VideoWebPlayer.Tests/MediaSourceClassifierCollection.cs` Zeilen 5–9:

```csharp
[CollectionDefinition(Name, DisableParallelization = true)]
public class MediaSourceClassifierCollection
{
    public const string Name = "MediaSourceClassifier";
}
```

Kein assemblyweites `CollectionBehavior`, kein `TestCollectionOrderer` und keine weiteren `CollectionDefinition`-Vorkommen wurden gefunden. Die xunit-Standardparallelisierung bleibt damit grundsätzlich aktiv; die MediaSourceClassifier-Collection ist davon ausgenommen.

## xunit.v3-spezifische API-Nutzung

Im Testquellbestand wurden **87 Vorkommen** von `Xunit.TestContext.Current.CancellationToken` gefunden (ohne `bin/`/`obj/`). Beispiele:

- `VideoWebPlayer.Tests/Components/GenreAdminTests.cs` Zeile 31
- `VideoWebPlayer.Tests/Components/TVSenderAdminTests.cs` Zeilen 75, 112, 161, 193
- `VideoWebPlayer.Tests/ClientLibrary/VideoWebPlayerClientTests_PathBase.cs` Zeile 68

Das ist eine direkte xunit.v3-API. Daneben kommen `FactAttribute`-Konstruktorparameter `sourceFilePath`/`sourceLineNumber` in den eigenen Attributen vor. `Assert.SkipWhen(...)` wird für plattformabhängige Skip-Logik verwendet.

## Skip-/Plattform-Sonderfälle

In der OS-Interface-Baseline waren zwei Tests `NotExecuted`:

1. `VideoWebPlayer.Tests.Services.FfmpegToolDownloadServiceTests_Install.Run_OnUnix_SetsExecutableBit`
   - Grund im Code: `Assert.SkipWhen(OperatingSystem.IsWindows(), ...)` in `VideoWebPlayer.Tests/Services/FfmpegToolDownloadServiceTests_Install.cs` Zeile 81.
   - Auf Windows daher erwartbar nicht ausgeführt.
2. `VideoWebPlayer.Tests.DevicePlaylistE2ETests_Playback.PairedDevice_ReportsProgressForMovieWithoutCollection_ContinueWatchingListStillLoads`
   - `[Fact(Skip = "...")]` in `VideoWebPlayer.Tests/DevicePlaylistE2ETests_Playback.cs` Zeile 78.
   - Dokumentierter bekannter Fachfehler: HTTP 500 bei Film ohne Filmsammlung; Kommentar sagt ausdrücklich, dass das Skip zum Nachstellen entfernt werden kann.

## OS-/Prozess-/Dateisystem-Sonderfälle

Aus dem OS-Lane-Lauf und der Testinfrastruktur ergeben sich folgende umgebungsabhängige Punkte:

- Viele Browser-/Server-E2E-Tests nutzen Playwright und echte HTTP-Endpunkte.
- Es existieren Tests mit echten Prozessen, Ports, SQLite-Dateien und temporären Verzeichnissen.
- `TempDirectoryCleanupTests.DeleteBestEffort_KillsRegisteredProcessTree` gehört ausdrücklich zur OS-Schnittstelle.
- Während des lokalen OS-Lane-Laufs erschienen wiederholt harmlose `TempDirectoryCleanup`-Meldungen zu nicht löschbaren temporären `.db`-Dateien; der Gesamtlauf war trotzdem erfolgreich.
- Die OS-Lane ist in CI best-effort, weil diese Umgebungsabhängigkeiten flakes erzeugen können.

## Browser-/ffmpeg-Voraussetzungen lokal

- Lokal waren Playwright-Browser unter `%USERPROFILE%\AppData\Local\ms-playwright` installiert, darunter `chromium-1255`.
- `Microsoft.Playwright` ist in Version 1.65.1 referenziert.
- In CI wird Chromium über das im Release-Output liegende `playwright.ps1` installiert, nicht über ein separates NuGet-/Tool-Setup im regulären Lane.
- Lokal ist ffmpeg 9.0.2 über winget verfügbar; einzelne Tests nutzen reale ffmpeg-Prozesse bzw. Downloads.

## MarkdownLinkCheck-Testprojekt

`tools/MarkdownLinkCheck.Tests/MarkdownLinkCheckerTests.cs` enthält 6 `[Fact]`-Tests. Es gibt keine eigenen Traits, keine Collections und keine OS-Interface-Infrastruktur in diesem Projekt. Es teilt aber dieselbe xunit.v3-/VSTest-Paketbasis und denselben generierten MTP/VSTest-Einstiegspunkt.
