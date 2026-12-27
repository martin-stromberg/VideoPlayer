# Implementierungsprotokoll (Lifecycle 6)

Stand: 2026-12-27. Exklusiver Worktree:
`C:/Users/Martin/AppData/Local/Temp/issue403-impl`.
Basis: `cdc5b422` auf dem Aufgabenbranch; Umsetzung auf dessen
`-schritt-1-race-fix`-Branch. Dieses Protokoll dokumentiert die Implementierung
und ihre eigenen Prüfungen; es ist kein unabhängiger Abnahmebericht.

## Umsetzung

- `SynchronizedEventBuffer<T>` synchronisiert Zulassung, Aufnahme, unabhängige
  Snapshot-Kopien und In-flight-Abschluss. Bei Abschluss wird die Zulassung vor
  dem Abmelden geschlossen und bereits zugelassene Aufnahme fertiggestellt.
- Warmup verwendet vollständige `(Url, Status)`-Paare; Playlist-200 signalisiert
  das konkrete bereits gespeicherte Paar. Bestehende Authentifizierungs-,
  Sofort-Hint-, Segment-200- und Medien-/Netzwerkfehlerbedingungen bleiben erhalten.
  Nach drei Sekunden und sämtlichen Hint-Abfragen folgt die finale Prüfung auf
  authentifizierte Playlist-200, Standby-200 und fehlende Standby-404.
  Benannter Handler und `finally` schließen das Fenster auch bei Fehler ab.
- Playlistbilder verwenden denselben Abschluss erst nach allen Bild-/src-Prüfungen.
- Alle acht im Plan genannten Diagnoseklassen verwenden denselben Puffer für
  Schreiber und einen Snapshot vor jeder Enumeration. Benannte Handler werden
  vor dem Ressourcenabbau abgemeldet. Zusätzliche API-Diagnosen bleiben erhalten.
- Nur der verlangte Warmup erhält neu methodisch `[Flaky]`; vorhandene
  Off-Air-Markierung bleibt. Off-Air pollt dasselbe vollständige Bildprädikat
  `complete && naturalWidth > 0`, das die Browserregression ausführt.
- Hilfe enthält kompakten dauerhaften Audit, Fehlerbild und Re-Entry-Grenzen.
  README und Release Notes bleiben unverändert: keine neue Produktfunktion,
  Schnittstelle, Benutzerinteraktion oder Konfiguration; vorhandene passende
  Wartungsdokumentation ist `docs/help/stabilitaet/os-interface-tests.md`.
- Keine Produkt-, Paket-, Schema-, Backup-, CI- oder Retryänderung. Keine
  auftragsfremden Änderungen vorgenommen.

## Red/Green und Gegenbeispiele

Alle Befehle wurden im oben genannten Worktree ausgeführt. Logs, TRX,
Umgebungsdaten und Prozessbeleg liegen unter dem ignorierten
`TestResults/issue403/`.

1. Zunächst den bisherigen ungeschützten List-Pfad in den später tatsächlich
   integrierten kleinen Erfassungspuffer übertragen (`Add` schreibt direkt,
   `Snapshot` liefert die Live-Liste). Der kompilierende Regressionstest ließ
   einen Writer gezielt zwischen zwei Enumerator-Lesezugriffen antworten.
   Befehl:
   `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --filter FullyQualifiedName~Capture_ResponseArrivesDuringAssertion --logger 'trx;LogFileName=issue403-red.trx' --results-directory TestResults/issue403`.
   Ergebnis: **1 Fehler, 0 bestanden, 0 übersprungen**, tatsächliche
   `InvalidOperationException: Collection was modified; enumeration operation may not execute`.
   Der erste Sandboxversuch brach am Lesen der Benutzer-NuGet.Config ab und wird
   nicht als roter Test gezählt. Der wiederholte freigegebene Lauf kompilierte
   und führte die Assertion aus.
2. Nach Synchronisation und Integration:
   `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-restore --filter FullyQualifiedName~SynchronizedEventBufferTests --logger 'trx;LogFileName=issue403-green.trx' --results-directory TestResults/issue403`.
   Ergebnis: **7 bestanden, 0 Fehler, 0 übersprungen**. Abgedeckt sind
   Snapshot-Unabhängigkeit, parallele Writer/Reader, URL-/Status-Paarung mit 404
   vor/nach 200, in-flight-404 beim Abschluss und Abmeldung bei Assertion,
   Timeout und Cancellation.
3. Integrierte Browser-Gegenbeispiele benutzen den echten Warmup-Prüfpfad mit
   Seed/Login/Navigation und erfolgreich ausgeliefertem Standby. Browser-`fetch`
   erhält über eine Playwright-Route tatsächlichen Status 404; der Status wird
   explizit geprüft. Der 404 vor erster 200 scheitert an der frühen Prüfung;
   der 404 nach200 bzw. während der letzten Hint-Abfrage an der abschließenden
   `Assert.DoesNotContain`-Assertion. Die Negativtests erwarten diesen Fehler.
4. Bildregression verwendet echte verzögerte PNG-200 und defekte Bild-404 im
   Chromium-DOM. Vor Freigabe und bei defektem Bild muss das echte Bildprädikat
   timeouten, nach dem Laden bestehen. Zusätzlich isoliert eine kontrollierte
   `complete=false`-Property bei positiver dekodierter Breite genau die neue
   Bedingung; der ursprüngliche UI-/API-On-Air-Test läuft daneben unverändert.
5. Ein erster Live-TV-Lauf ergab **4 bestanden, 2 Fehler**: Beide neuen
   Negativtests erwarteten zusätzlich den Dateinamen im von xUnit gekürzten
   Fehlermeldungstext, obwohl der richtige fachliche Ausschluss bereits
   ausgelöst hatte. Diese unnötige Textprüfung wurde durch Assertiontyp und
   eindeutigen `Assert.DoesNotContain()`-Beginn ersetzt. Der direkt geprüfte
   Browser-HTTP404 bleibt Voraussetzung. Das ist eine Korrektur neuer
   Testdiagnostik, kein bestehender Flake und keine Abschwächung vorhandener
   Assertions. Der nachfolgende ganze Live-TV-/On-Air-Lauf bestand **9/9**;
   der ergänzte Vor-200-Gegenfall anschließend **1/1**.

## Laufmatrix

Die fokussierte Wiederholung verwendet den folgenden exakten Filter:

```powershell
$filter='FullyQualifiedName~LiveTvE2ETests|FullyQualifiedName~TvSenderOnAirE2ETests|FullyQualifiedName~PlaylistDetailE2ETests|FullyQualifiedName~MediaSourceSwitchE2ETests|FullyQualifiedName~UnlockedSourceE2ETests|FullyQualifiedName~ProgramSettingsE2ETests|FullyQualifiedName~UpdatesPageE2ETests|FullyQualifiedName~MediaSourceLocalDirectoryE2ETests|FullyQualifiedName~MediaSourceDeleteE2ETests|FullyQualifiedName~MediaSourceHiddenInMenuE2ETests|FullyQualifiedName~BackupUploadE2ETests'
foreach ($round in 1..3) {
    dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build --no-restore --filter $filter --logger "trx;LogFileName=focused-$round.trx" --results-directory TestResults/issue403 *> "TestResults/issue403/focused-$round.log"
}
```

| Lauf | Bestanden | Fehler | Übersprungen | Artefakt |
|---|---:|---:|---:|---|
| Collection-Reproduktion | 0 | 1 | 0 | `issue403-red.trx` |
| Puffer/Cleanup nach Fix | 7 | 0 | 0 | `issue403-green.trx` |
| Erste neue Browser-Gegenbeispiele (Textdiagnostik korrigiert) | 4 | 2 | 0 | `livetv-1.trx` |
| Live-TV und On-Air/Bild | 9 | 0 | 0 | `live-image-2.trx` |
| Echter 404 vor erster200 | 1 | 0 | 0 | `before200.trx` |
| Fokus Primär 1 | 61 | 0 | 0 | `focused-1.trx` |
| Fokus Primär 2 | 61 | 0 | 0 | `focused-2.trx` |
| Fokus Primär 3 | 61 | 0 | 0 | `focused-3.trx` |
| Schutzmutationen (erwartet rot) | 0 | 4 | 0 | `mutations.trx` |
| Finaler Greenlauf inkl. Metatests | 45 | 0 | 0 | `final-green.trx` |
| Markdown-Prüfsuite | 6 | 0 | 0 | `markdown.trx` |

Die 61 Tests umfassen je Lauf BackupUpload 12, LiveTV 7, MediaSourceDelete 1,
HiddenInMenu 4, LocalDirectory 4, SourceSwitch 1, PlaylistDetail 17,
ProgramSettings 4, TvSenderOnAir 3, UnlockedSource 1 und UpdatesPage 7.
Keine nachträgliche individuelle Wiederholung ersetzt einen dieser Primärläufe.

`dotnet restore VideoPlayer.sln --ignore-failed-sources` bestand im Worktree.
`dotnet-info.log` enthält SDK-/Runtime-/OS-Daten. `browser-processes.json`
erfasst nur den zu diesem Worktree gehörenden Testhost und dessen Nachkommen,
einschließlich `chrome-headless-shell.exe`, Playwright-Node und temporärer
Browserprofile. Neue Browser-Gegenbeispiele haben ausdrückliche
`Assert.False(SkipBrowser)`-Voraussetzungen. Im ersten Fokuslauf hatte kein
Test eine Dauer unter einer Sekunde; reine erfolgreiche Reports mit frühem
Setup-Return werden nicht als Browsernachweis ausgegeben.

## Mutationsnachweis auf dem final integrierten Pfad

Die Collectionregression wurde abschließend auf das echte
`Assert.DoesNotContain`-Muster verschärft: Zwei Barrieren lassen den Writer
während der Filter-Assertion antworten. Der Puffer veröffentlicht
`IReadOnlyList<T>` (intern weiterhin eine unter demselben Gate erzeugte Arraykopie).
Damit war die Live-List-Mutation ohne Compilefehler am finalen Pfad ausführbar.

Temporär wurden genau diese drei Stellen geändert:

- `Snapshot`: `lock (_gate) return _items.ToArray();` → `return _items;`.
- Nur der **abschließende** Standby-404-Ausschluss in `ObserveWarmupAsync` entfernt;
  früher Ausschluss und alle übrigen Bedingungen blieben bestehen.
- Im gemeinsam benutzten Bildprädikat nur `img.complete &&` entfernt.

Befehl:

`dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-restore --filter 'FullyQualifiedName~Capture_ResponseArrivesDuringAssertion|FullyQualifiedName~Warmup_Standby404After200|FullyQualifiedName~Warmup_Standby404DuringFinalHintCheck|FullyQualifiedName~OffAirImage_IncompleteOrBroken' --logger 'trx;LogFileName=mutations.trx' --results-directory TestResults/issue403`.

Ergebnis: **4 erwartete Fehler, 0 bestanden, 0 übersprungen**, Exit 1.
Die Collectionregression wirft direkt in der Assertion
`InvalidOperationException: Collection was modified`. Beide späten
404-Gegenbeispiele finden beim entfernten Endcheck keinen erwarteten
Assertionfehler. Die Bildregression entdeckt den falschen Erfolg bei
`complete=false` und positiver Breite. Die drei Quelldateien wurden im
`finally` bytegenau aus den vorher gelesenen Originalbytes wiederhergestellt.
Kein Mutant bleibt im Commit.

Danach mit wiederhergestelltem Code:

`dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-restore --filter 'FullyQualifiedName~SynchronizedEventBufferTests|FullyQualifiedName~LiveTvE2ETests|FullyQualifiedName~TvSenderOnAirE2ETests|FullyQualifiedName~PlaylistDetail_DisplaysImageForEachEntry|FullyQualifiedName~FlakyConventionTests|FullyQualifiedName~ChromiumTestLauncherTests|FullyQualifiedName~ChromiumLaunchConventionTests' --logger 'trx;LogFileName=final-green.trx' --results-directory TestResults/issue403`.

Ergebnis: **45 bestanden, 0 Fehler, 0 übersprungen**. Die drei Fokusläufe
liefen zuvor mit denselben fachlichen Browserfixes; die anschließende
`IReadOnlyList`-Rückgabe abstrahiert dieselbe Arraykopie und wird im finalen
Greenlauf mit dem verschärften Assertiontest ausgeführt. Es gab keinen
fokussierten Primär-Flake und daher keinen individuellen Flake-Retry.

Weitere exakte Befehle und Ergebnisse:

- `dotnet build VideoPlayer.sln -c Debug --no-restore`: Exit 0,
  0 Fehler / 0 Warnungen (inkrementeller Build).
- `dotnet build VideoPlayer.sln -c Release --no-restore`: Exit 0,
  0 Fehler / 127 Warnungen. Logs: `build-debug.log`, `build-release.log`.
- `dotnet test tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj --no-restore --logger 'trx;LogFileName=markdown.trx' --results-directory TestResults/issue403`:
  6 bestanden / 0 Fehler / 0 übersprungen.
- `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build --no-restore --list-tests --filter 'Category=OsInterface&Category=Flaky&FullyQualifiedName~LiveTvE2ETests'`:
  genau `LiveTv_Warmup_PlaysStandbyWithoutErrorHint`; Ausgabe
  `warmup-traits.log`. Diff fügt genau ein neues `[Flaky]` hinzu.

## Noch ausstehende unabhängige Prüfung

Die Implementierung ersetzt keine frische Plan-/Code-/Lizenz-/Test-/Dokumentationsprüfung.
Vollständige Hauptsuite und erforderliche Schlussnachweise werden vom
unabhängigen Lauf geprüft. Zehn erfolgreiche enthaltene OS-Primärläufe für
Quarantäne-Re-Entry sind hier nicht nachgewiesen.

## Commit-Hooks und portable Artefakte

Alle unveränderten Hooks bestanden: Übersetzungen/XML-Dokumentation,
Razor-Prüfungen, Stub-/Enum-Prüfung, SecretScan sowie MarkdownLinkCheck
(290 Dateien, 307 lokale Links). Hooklogs: `commit.log`, `commit-retry.log`.
Der erste Commitversuch wurde ausschließlich durch zwei bereits im Basiscommit
verlinkte, aber ignorierte und deshalb im neuen Worktree fehlende Inventarlogs
blockiert: `inventory/test-results/baseline.log` und `markdown-baseline.log`.
Die unveränderten Originaldateien wurden aus dem Ursprungsrepository in den
identischen lokalen relativen Pfad kopiert. Sie bleiben ignoriert; kein
Fremdartefakt wurde verändert oder nachträglich als eigene Quelle committet.
Ein neuer Worktree muss diese alten Laufartefakte ebenfalls übernehmen, solange
die temporäre Inventardokumentation erhalten bleibt. Das ist eine Grenze der
vorhandenen Planungsartefakte, kein durch den Race-Fix erzeugter Fehler.
Der für unveränderte Hooks verwendete vorhandene Python-3.12.14-Interpreter
liegt unter `C:/Users/Martin/.cache/codex-runtimes/codex-primary-runtime/dependencies/python`;
nur der Prozess-PATH wurde ergänzt. Hooks wurden nicht umgangen.
