# Tasks: OS-Interface-Collection-Race (Issue 403)

| # | Bereich | Aufgabe | Status | Testnachweis |
|---|---|---|---|---|
| 1 | Regression | Deterministische Mutation während des bisherigen echten Auswertungspfads reproduzieren; ausführbaren roten Nachweis vor Fix sichern. | Offen | — |
| 2 | Testhelfer | `SynchronizedEventBuffer<T>` für Aufnahme, stabile Kopie und geordneten Beobachtungsabschluss anlegen. | Offen | — |
| 3 | Regression | Parallelitäts-, Snapshot- und URL-/Status-Paarungsregressionen ergänzen. | Offen | — |
| 4 | Regression | In-flight-Aufnahme und finally-Abmeldung bei Assertion/Timeout/Cancellation prüfen. | Offen | — |
| 5 | Warmup | `LiveTv_Warmup_PlaysStandbyWithoutErrorHint` mit gepaarten Antworten und synchronisierten Lesern integrieren. | Offen | — |
| 6 | Warmup | Beobachtungsfenster bis nach allen Hint-Assertions offenhalten; finalen 404-Check und finally-Cleanup integrieren. | Offen | — |
| 7 | E2E | Echte Standby-404 vor/nach 200, während Delay/letzter DOM-Prüfung und im laufenden Abschluss als Gegenbeispiele absichern. | Offen | — |
| 8 | Audit | `PlaylistDetail_DisplaysImageForEachEntry` inklusive benanntem Handler, vollständigem Fenster und Cleanup migrieren. | Offen | — |
| 9 | Audit | `MediaSourceSwitchE2ETests`-Event-Schreiber und Assertion-Leser migrieren. | Offen | — |
| 10 | Audit | `UnlockedSourceE2ETests` einschließlich API-Diagnoseeinträgen migrieren. | Offen | — |
| 11 | Audit | `ProgramSettingsE2ETests` und sämtliche `SevereErrors`-Leser migrieren. | Offen | — |
| 12 | Audit | `UpdatesPageE2ETests`-Schreiber und mobilen `SevereErrors`-Leser migrieren. | Offen | — |
| 13 | Audit | `MediaSourceLocalDirectoryE2ETests` inklusive interpolierter Login-Diagnose migrieren. | Offen | — |
| 14 | Audit | `MediaSourceDeleteE2ETests`-Fehlerdiagnose aus einem Snapshot erstellen. | Offen | — |
| 15 | Audit | `MediaSourceHiddenInMenuE2ETests`-Setup-Fehlerdiagnose sicher erfassen/lesen. | Offen | — |
| 16 | Audit | `BackupUploadE2ETests`-Setup-Fehlerdiagnose sicher erfassen/lesen; Zähler/Route-TCS erhalten. | Offen | — |
| 17 | Bild | Off-Air-Polling auf `complete && naturalWidth > 0` ergänzen und verzögerte/defekte Bilder regressionsprüfen. | Offen | — |
| 18 | Traits | Nur Warmup methodisch `[Flaky]` markieren und effektive Discovery/Konventions-Metatests prüfen. | Offen | — |
| 19 | Dokumentation | Dauerhaften Audit, Quarantänegrund, Laufgrenzen und Zehn-Primärläufe-Re-Entry in Stabilitätshilfe dokumentieren. | Offen | — |
| 20 | Dokumentation | README/Release-Notes-Bedarf prüfen und Änderung oder begründetes Belassen dokumentieren. | Offen | — |
| 21 | Verifikation | Alle geänderten Browserklassen dreimal fokussiert laufen lassen; Flakes zusätzlich einzeln wiederholen und berichten. | Offen | — |
| 22 | Verifikation | Regressionen/Konventionen und temporäre Mutationsnachweise ausführen; Änderungen anschließend zurücknehmen. | Offen | — |
| 23 | Verifikation | Debug-/Release-Build und beide vollständigen Testsuiten mit TRX und echten Browsernachweisen ausführen. | Offen | — |
| 24 | Abnahme | Unabhängigen Prüfer reale Integration, Gegenbeispiele und Laufartefakte kontrollieren lassen; Implementierer schreibt keine eigene Abnahme. | Offen | — |
