# Bestandsaufnahme: OS-Interface-Collection-Race (Issue 403)

Analysiert wurde der Testbestand zu `requirement.md` am Ausgangscommit `4311f53e47b1295d501616bf283b5eb7bb98734b`. Es wurden ausschließlich Bestandsaufnahme-Artefakte erstellt; Produktcode, Tests und Testkonfiguration blieben unverändert.

## Zusammenfassung

- Warmup erfasst URL und Status getrennt in drei ungeschützten Listen und liest sie bei aktivem anonymem Handler. Der Test besitzt das Klassenmerkmal `OsInterface`, kein `Flaky`; das Beobachtungsfenster reicht im aktuellen Ablauf bis über die nachgelagerte Prüfung nach 3 Sekunden.
- Weitere Assertion-Pfade mit event-mutierten Listen existieren in `PlaylistDetailE2ETests`, `MediaSourceSwitchE2ETests`, `UnlockedSourceE2ETests`, `ProgramSettingsE2ETests` und im mobilen `UpdatesPageE2ETests`-Test. Diagnose-Leser sind ebenfalls vollständig erfasst; reine Schreiber werden getrennt bewertet.
- Der ausdrücklich genannte Off-Air-Test ist bereits `Flaky` und pollt bereits `naturalWidth > 0`; `img.complete` fehlt. Sein URL-Capture nutzt einen TCS und meldet den benannten Handler in `finally` ab.
- Der vollständige statische Audit enthält 446 effektiv nicht quarantänisierte OS-Testmethoden in 98 Klassen (Theories auf Methodenebene); er umfasst Nicht-Browser-OS-Tests und die Basisklassen/Fixtures. Er ist als Grundlage für eine dauerhafte kompakte Review-Tabelle vorbereitet.
- Vorhandene Meta-Tests prüfen die Trait-Implikationen, aber keine Response-Synchronisation, Fenstergrenzen, Abmeldung oder Erhaltung später 404.

Test-Ausgangszustand: Beide ermittelten Testsuiten wurden vor Änderungen an Code/Testkonfiguration gestartet. Beide scheitern beim Restore an fehlendem Lesezugriff auf die Benutzer-`NuGet.Config`; es wurde kein Test ausgeführt, keine Testfehlschläge nachgewiesen. Erfolgs-/Fehler-/Skipzahlen sind unbekannt. Details und unveränderte Logs: [Tests](inventory/tests.md). Damit sind Fehler weder als erfolgreich behoben noch als bereits vorhandene Testfehler klassifizierbar.

## Details

- [Testlogik, Event-Zustände und belastbare Fundstellen](inventory/logic.md)
- [Vollständiger Querschnittsaudit aller OsInterface ohne Flaky](inventory/querschnitt.md)
- [Tests, Konventionen und Ausgangsläufe](inventory/tests.md)
