# Test-Ergebnisse

## Ergebnis

**Status:** Keine Fehler

Endstandskontrolle für Schritt 6 auf SDK `11.0.101` unter Windows. Dieser Bericht wurde direkt durch den
bearbeitenden Agenten erstellt, nicht durch einen frischen Subagenten. Die aktuelle Devin-CLI-Umgebung konnte
wegen erschöpfter Subagenten-Kontingente keine externen Agenten starten; die projektseitige unabhängige Abnahme
nach `AGENTS.md` §4 bleibt daher weiterhin erforderlich.

Die Testaussage ist bewusst getrennt in:

1. **CI-äquivalente Lanes** (reguläre Release-Lane mit Coverage und OS-Interface-Lane),
2. **vollständige ungefilterte Debug- und Release-Gesamtläufe** (Definition of Done),
3. **Auslieferungs-/Update-End-to-End-Nachweise** (kein xUnit-Lauf, sondern echte Paketinstallationen).

## Fehlgeschlagene Tests

Im aktuellen Endstand keine.

### Historischer Fehlschlag vor der Testkorrektur

Der erste vollständige Debug-Gesamtlauf vor der Korrektur des neuen Restore-Tests endete mit
Exit 1: **3068 erfolgreich, 1 fehlgeschlagen, 2 übersprungen, 3071 gesamt**. Der einzige Fehlschlag war:

- `VideoWebPlayer.Tests.BackupUploadE2ETests.BackupRestoreConfirmation_ValidBackup_RestoresBackup`
- Fehlerbild: `Locator expected to be visible`, `element(s) not found`; die Restore-Box war nach dem
  Upload-Redirect noch nicht bedienbar, als der Test auf „Backup wiederherstellen“ klickte.
- TRX: `artifacts/schritt6/test-results/full-debug/full-debug.trx` (lokaler Nachweis, nicht committed).

Ursache und Bewertung: Das war eine Zeitabhängigkeit des neu geschriebenen Tests, nicht ein Produktfehler.
Der Klick konnte im Handover von Blazors vorgerendertem HTML zum verbundenen Circuit verloren gehen. Der
Test wartet nach dem Upload-Redirect jetzt erneut mit dem vorhandenen Interaktivitäts-Helfer, bevor er den
Restore startet. Kein Test wurde deaktiviert, abgeschwächt oder durch eine schwächere Assertion ersetzt.

Nachweis der Korrektur:

- gezielter Wiederholungslauf des neuen Tests: **1/1 bestanden, Exit 0**, Dauer 10 s,
  TRX `artifacts/schritt6/test-results/restore-e2e-rerun/restore-confirmation-rerun.trx`.
- vollständiger Debug-Gesamtlauf nach der Korrektur: **Exit 0, 3069 bestanden, 2 übersprungen, 0 fehlgeschlagen, 3071 gesamt, Dauer 7 min 11 s**; TRX `artifacts/schritt6/test-results/full-debug-rerun2/full-debug-rerun2.trx`.
- vollständiger Release-Gesamtlauf nach der Korrektur: **Exit 0, 3069 bestanden, 2 übersprungen, 0 fehlgeschlagen, 3071 gesamt, Dauer 7 min 12 s**; TRX `artifacts/schritt6/test-results/full-release/full-release.trx`.

## Verworfener erster Debug-Wiederholungslauf

Der erste Wiederholungslauf nach der Testkorrektur wurde irrtümlich zeitgleich mit anderen
Diagnose-/Testaktivitäten gestartet und blieb ohne TRX über 30 Minuten aktiv. Speicherabbilder zeigten
wiederkehrende SQLite-/Klassifizierungsarbeit in `MediaSourceClassifier.ProcessMediaCollectionsAsync`;
gleichzeitig waren mehrere scanbasierte Testfakturen aktiv. Der Lauf war damit weder zeitlich noch
hinsichtlich seiner Isolation ein belastbarer Endstandsnachweis und wurde kontrolliert abgebrochen. Er
wird **nicht** als Testfehler gewertet, aber auch nicht als Nachweis. Anschließend wurden alle Testprozesse
beendet und derselbe ungefilterte Debug-Gesamtlauf allein, ohne parallele Testlane, wiederholt. Dieser
saubere Wiederholungslauf ist der oben genannte finale Debug-Nachweis.

## CI-äquivalente Lanes

### Reguläre Release-Lane mit Coverage

Befehl:

```text
dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release \
  --filter "Category!=E2E&Category!=OsInterface" \
  --collect:"XPlat Code Coverage" \
  --logger "trx;LogFileName=test-results.trx" \
  --results-directory artifacts/schritt6/test-results/regular-release
```

Ergebnis: Exit 0, **2613 bestanden, 0 übersprungen, 0 fehlgeschlagen, 2613 gesamt**.
TRX-Zähler: `total=2613`, `executed=2613`, `passed=2613`, `failed=0`.

Die Coverage-Ausgabe wurde mit ReportGenerator `5.6.3` ausgewertet. Weil dessen Tool-Asset aktuell
`net10.0` ist und zusätzlich ältere Runtimes akzeptiert, wurde die DLL ausdrücklich mit der installierten
.NET-11-Laufzeit gestartet:

```text
dotnet exec --fx-version 11.0.1 <ReportGenerator.dll> \
  -reports:<coverage.cobertura.xml> \
  -targetdir:artifacts/schritt6/coverage-report-net11 \
  -reporttypes:TextSummary
```

Ergebnis: Exit 0. Der erzeugte Bericht ist committed als
`verification/reportgenerator/Summary.txt` und weist **94,5 % Zeilenabdeckung** aus. Die CI-Schwelle von
70 % ist damit erfüllt. Drei Hinweise auf nicht mehr vorhandene generierte Regex-Quelldateien sind reine
Lesepfad-Hinweise des ReportGenerators; sie verhinderten weder Exit 0 noch den vollständig erzeugten Bericht.

### OS-Interface-Lane in Release

Befehl:

```text
dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release \
  --filter "Category=OsInterface" \
  --logger "trx;LogFileName=test-results-os-interface.trx" \
  --results-directory artifacts/schritt6/test-results/os-interface
```

Ergebnis: Exit 0, **456 bestanden, 2 übersprungen, 0 fehlgeschlagen, 458 gesamt**.
TRX-Zähler: `total=458`, `executed=456`, `passed=456`, `failed=0`.

Die zwei Übersprungenen sind die unter Windows erwarteten betriebssystemabhängigen Skipps, keine neuen
Deaktivierungen dieses Schritts.

## Definition-of-Done-Gesamtläufe

### Debug

Erstlauf vor der Testkorrektur: Exit 1, 3068 bestanden, 1 fehlgeschlagen, 2 übersprungen, 3071 gesamt
(siehe oben). Der einzige Fehlschlag war der neue Restore-Test selbst.

Nach der Testkorrektur wurde derselbe ungefilterte Gesamtlauf erneut ausgeführt:

```text
dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj -c Debug --no-build \
  --logger "trx;LogFileName=full-debug-rerun2.trx" \
  --results-directory artifacts/schritt6/test-results/full-debug-rerun2
```

Ergebnis: **Exit 0, 3069 bestanden, 2 übersprungen, 0 fehlgeschlagen, 3071 gesamt, Dauer 7 min 11 s**; TRX `artifacts/schritt6/test-results/full-debug-rerun2/full-debug-rerun2.trx`.

### Release

Zusätzlich zur CI-Laneaufteilung wurde die Definition-of-Done-Anforderung „volle Testsuite“ auch als
ungefilterter Release-Gesamtlauf gegen den Endstand ausgeführt:

```text
dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj -c Release --no-build \
  --logger "trx;LogFileName=full-release.trx" \
  --results-directory artifacts/schritt6/test-results/full-release
```

Ergebnis: **Exit 0, 3069 bestanden, 2 übersprungen, 0 fehlgeschlagen, 3071 gesamt, Dauer 7 min 12 s**; TRX `artifacts/schritt6/test-results/full-release/full-release.trx`.

## E2E-Abdeckung

| Szenario | Nachweis | Ergebnis |
|---|---|---|
| Neuer Restore-Bestätigungsfluss | `BackupRestoreConfirmation_ValidBackup_RestoresBackup` | gezielt 1/1 grün; zusätzlich in den finalen Gesamtläufen enthalten |
| Deaktivierter Restore-Button vor Bestätigung | Assertion im neuen E2E-Test | grün |
| Aktivierung durch echte Checkbox | direkter Klick auf `input[type=checkbox]` im durch „Restore bestätigen“ eingegrenzten Abschnitt | grün |
| Erfolgreicher Restore | sichtbare Erfolgsmeldung und Restore-Historieneintrag | grün |
| OS-Interface-Gesamtheit | `Category=OsInterface` | 456 bestanden, 2 übersprungen, 0 fehlgeschlagen |
| Reguläre nicht-visuelle Suite | `Category!=E2E&Category!=OsInterface` | 2613/2613 grün |
| Backup-Nebenläufigkeit und Upload-Abbruch | bestehende `BackupUploadE2ETests` | in grünen Gesamtläufen enthalten |

## Auslieferungs- und Update-End-to-End-Nachweise

Diese Nachweise sind keine xUnit-Tests, sondern kontrollierte reale Produktausführungen. Die zentralen,
kleinen Nachweisdateien sind committed. Große ZIPs, entpackte Installationen, Datenbanken, Harness-Builds und
Speicherabbilder wurden nach ihrer Auswertung aus `artifacts/schritt6/` bereinigt; verbleibende TRX-/Coverage-Dateien,
kleine Rohlogs, Harness-Quellen und Screenshots sind nicht Teil der Versionskontrolle.

| Nachweis | Ergebnis | Committed evidence |
|---|---|---|
| win-x64/linux-x64-ZIPs, native Dateien, Metadaten, Manifestgrößen und SHA-256 | erfüllt | `verification/package-verification.txt`, `verification/runtime-verification.txt` |
| `msTools.Updater 1.0.0-rc.1` verarbeitet `update.json` gegen einen lokalen GitHub-API-Stub | erfüllt | `verification/updater-harness-result.log` |
| Windows-Paket frisch startbar, Migration und Demodaten inklusive Bildbytes | erfüllt | `verification/windows-package/data-counts.txt`, `verification/windows-package/flow.out`; vollständige Rohlogs unter `artifacts/schritt6/windows-pkg-evidence/` |
| Update von `v1.19.0` auf das .NET-11-Paket ohne fachlichen Datenverlust | erfüllt | `verification/update-repeat/counts-before-update.txt`, `verification/update-repeat/counts-after-update-before-restore.txt` |
| Restore des vor dem Update erzeugten Backups unter der neuen Version | erfüllt | `verification/update-repeat/counts-after-restore.txt`, `verification/update-repeat/restore-harness.log` |
| Erfolgreiche Restore-Oberfläche | visuell geprüft | `verification/restore-evidence/03-restore-success.png` |
| Reparaturpfad net10.0-Tag mit 11er-SDK und wiederhergestelltem Workflow-Tooling | erfüllt | `verification/repair-file-hashes.txt` |
| Paket-Sicherheitsaudit | keine anfälligen Pakete | `verification/security/vulnerable-packages-scan.log` |
| SecretScan | `Secret scan passed.` | `verification/security/secret-scan.log` |

### Datenübernahme vor Restore

Der entscheidende Datenvergleich erfolgte nach dem Update und **vor** dem Restore, damit ein Restore keinen
etwaigen Update-Datenverlust maskieren kann. Die fachlich relevanten Tabellen waren vor und nach dem Update
identisch:

- `AspNetUsers=2`
- `MediaCollections=7`
- `MediaItems=40`
- `MovieMediaItems=3`
- `TVShowEpisodeMediaItems=6`
- `Pictures=20`
- `MediaSources=1`
- `Movies=3`
- `TVShows=2`
- `Genres=8`

`BackupOperationHistories` ist im Backupobjekt selbst nicht als fachliche Nutzdaten-Tabelle enthalten und
wurde daher nicht als Verlust gewertet. Nach dem Restore blieben dieselben fachlichen Zählwerte erhalten.
Das Produktlog enthielt zusätzlich `Restored 1 entries from manual-20261218-072827.bak.`.

## Sichtprüfung der Abnahme-Screenshots

Der committed Screenshot `verification/restore-evidence/03-restore-success.png` wurde direkt angesehen.
Er zeigt:

- die Meldung `Restore wurde im Hintergrund gestartet.`,
- `Wiederherstellung: abgeschlossen. Backup wurde wiederhergestellt.`,
- `Datenbestand 55 von 55`,
- das Backup `manual-20261218-072827.bak` in der Liste,
- einen erfolgreichen Restore-Eintrag in der Historie.

Die Sichtprüfung deckt sich mit den maschinellen Count-Nachweisen und dem Produktlog. Zusätzliche
Screenshots der Restore-Maske und des ersten vollständigen Restore-Durchlaufs liegen lokal unter
`artifacts/schritt6/update-repeat/restore-evidence/` beziehungsweise `artifacts/schritt6/restore-evidence/`.

## Gates

| Gate | Ergebnis |
|---|---|
| `dotnet build VideoPlayer.sln` Debug | Exit 0 im Endstandslauf; `verification/final-checks.log` |
| `dotnet build VideoPlayer.sln` Release | Exit 0 im Endstandslauf; `verification/final-checks.log` |
| `dotnet format VideoPlayer.sln --verify-no-changes --no-restore --severity error` | `FORMAT_EXIT=0` im Endstandslauf; `verification/final-checks.log` |
| Static analysis mit CI-Ausnahmeliste | `STATIC_EXIT=0` im Endstandslauf; `verification/final-checks.log` |
| Release-Testbuild für CI-Lanes | erfolgreich |
| reguläre Release-Lane mit Coverage | 2613/2613, Exit 0 |
| Coverage | 94,5 % ≥ 70 % |
| OS-Interface-Lane Release | 456 bestanden, 2 übersprungen, 0 fehlgeschlagen, Exit 0 |
| vollständiger ungefilterter Debug-Gesamtlauf | Exit 0, 3069 bestanden, 2 übersprungen, 0 fehlgeschlagen, 3071 gesamt, Dauer 7 min 11 s; TRX `artifacts/schritt6/test-results/full-debug-rerun2/full-debug-rerun2.trx` |
| vollständiger ungefilterter Release-Gesamtlauf | Exit 0, 3069 bestanden, 2 übersprungen, 0 fehlgeschlagen, 3071 gesamt, Dauer 7 min 12 s; TRX `artifacts/schritt6/test-results/full-release/full-release.trx` |
| Paket-Sicherheitsaudit | Exit 0, keine anfälligen Pakete |
| SecretScan | Exit 0 |
| MarkdownLinkCheck | erfolgreich im Pre-commit-Hook des Planungscommits; abschließender Hooklauf erfolgt bei den finalen Commits |

## Zusammenfassung

| Lauf | Gesamt | Bestanden | Übersprungen | Fehlgeschlagen |
|---|---:|---:|---:|---:|
| Release, reguläre Lane mit Coverage | 2613 | 2613 | 0 | 0 |
| Release, OS-Interface-Lane | 458 | 456 | 2 | 0 |
| Debug, ungefilterter Gesamtlauf vor Testkorrektur | 3071 | 3068 | 2 | 1 |
| Debug, ungefilterter Gesamtlauf nach Testkorrektur | 3071 | 3069 | 2 | 0 |
| Release, ungefilterter Gesamtlauf nach Testkorrektur | 3071 | 3069 | 2 | 0 |
| gezielter neuer Restore-E2E-Test | 1 | 1 | 0 | 0 |

## Einschränkungen

- Der erste manuelle Harness scheiterte an seinem eigenen Klickziel (Text statt Checkbox). Der korrigierte
  Harness und der persistente E2E-Test belegen den tatsächlichen UI-Vertrag.
- Linux wurde nicht gestartet, weil WSL nicht installiert ist. Der statische Paketnachweis ist für diesen
  Schritt ausreichend; der reale RC-Start bleibt ausdrücklich Beobachtungspunkt.
- Es wurde kein produktiver GitHub-Release oder echtes entkoppeltes Auto-Update ausgelöst. Die Nachstellung
  prüft Paketinhalt, Updater-Manifestverarbeitung, Installationsersetzung, Datenübernahme und Restore, aber
  nicht den produktiven GitHub-Release-Upload.
