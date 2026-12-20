# Plan-Gegenprüfung

## Ergebnis

**Status:** Plan vollständig

## Abgleich Akzeptanzkriterien

| Akzeptanzkriterium | Umsetzung im Plan | Testnachweis im Plan | Status |
|--------------------|-------------------|----------------------|--------|
| Temporäre Playwright-Chromium-Profile mit Pflichtargument starten und Ablauf regulär beenden | Zentraler ChromiumTestLauncher, frische Optionen, unveränderlicher Pflichtparameter; Reihenfolge 2–4 | Options-Tests und echter Windows-Lauf mit wirksamer Prozesskommandozeile, Seitenaufruf und Cleanup | Abgedeckt |
| Sämtliche Starts einschließlich Fixtures, Helfer und Screenshot-/Diagnoseskripte erfassen und konsolidieren | Alle 19 Fundstellen aus inventory/querschnitt.md einzeln mit Migration und Begründung enthalten; erneute Skriptsuche in Schritt 3 | Repositoryweiter Guard, neue Dateien und Verzeichnisse als Gegenbeispiele; bestehende vollständige E2E-Suite | Abgedeckt |
| Bestehende erforderliche Optionen und Ressourcenlebenszyklen erhalten | Headless-Standard true; ausschließlich Startaufrufe austauschen; bestehende Dispose-/Skip-Unterschiede ausdrücklich erhalten | Options-Test für Headless, unabhängige Optionsobjekte sowie betroffene bestehende Browserabläufe | Abgedeckt |
| Zuerst reproduzierenden fehlschlagenden Regressionstest ableiten | Browserfreier Guard gegen unveränderte Quellen in Schritt 1; erwartete 19 Fundstellen dokumentieren | Roter Guard-Nachweis vor Launcher und Migration | Abgedeckt |
| Neuer ungeschützter direkter Start wird erkannt | Repositoryweite Prüfung mit eng begrenzter Launcher-Ausnahme; Aliase, mehrzeilige Aufrufe, Skripte und neue Verzeichnisse berücksichtigt | Scanner-Gegenbeispiele einschließlich sauberer Beispiele und reale temporäre Alias-Mutation bei Abnahme | Abgedeckt |
| Entfernen des Pflichtarguments wird erkannt | Separate zentrale Optionsprüfung | Options-Test und zeitweiliges Entfernen des Arguments mit erwartetem Fehlschlag | Abgedeckt |
| Unter Windows keine neue profilspezifische CustomDestinations-Datei; nachvollziehbarer Nachweis | Kontrollierter headed Start über denselben Launcher; neues Profil und effektive Argumente; Vorher-/Nachhermanifest, Nachbeobachtung und Zuordnung neuer Dateien | ProtectedLaunch_OnWindows_DoesNotCreateProfileJumpLists mit Prozess-/Profildaten, erfolgreichem Seitenaufruf, Manifestdifferenz und Cleanup | Abgedeckt |
| Testsuite oder repräsentativen Chromium-Lauf ausführen | Repräsentativer Windows-Lauf sowie Debug-/Release-Build und volle Testsuite in Schritten 4–5 | Logs/TRX, Testzahlen, Skips und Wiederholungen etwaiger Flakes festhalten | Abgedeckt |
| Fehlende Objekte und Voraussetzungen korrekt behandeln | Neues temporäres Profil, neuer Launcher, fehlender Sprunglistenordner als leerer Zustand; fehlender Browser oder unlesbare Nachweisdaten als Fehler | Akzeptanzszenarien 1, 4 und 5 mit Wiederaufnahme nach Behebung beziehungsweise isolierter Wiederholung | Abgedeckt |

## Fehlende oder unvollständige Testanforderungen

Keine.

## E2E-Abdeckung

| Benutzerfluss / Akzeptanzkriterium | Geplanter E2E-Test | Status |
|------------------------------------|--------------------|--------|
| Geschützter Start mit neuem temporären Profil bis zum regulären Ende ohne profilspezifische Sprungliste | ChromiumJumpListWindowsTests: headed Browser, tatsächliche Argumente und Profilpfad, Seite laden, schließen, stabile Snapshots und Zuordnung | Abgedeckt |
| Bestehende fachliche Browserabläufe nach Migration aller 19 Startstellen einschließlich abgeleiteter Tests | Vollständige bestehende Testsuite mit Klassen/Basen der Querschnittsliste | Abgedeckt |
| Neue direkte Starts und entfernte Pflichtkonfiguration | Browserfreie Guard-/Options-Gegenbeispiele und Mutationsnachweise | Nicht erforderlich mit Begründung: Quelltextkonvention und interne Optionsbildung ohne Benutzerfluss; realer Systemeffekt separat abgedeckt |
| Neue UI-Aktionen, Berechtigungsregeln oder Dialoggeometrie | Keine Änderung geplant | Nicht erforderlich mit Begründung: ausschließlich Browser-Testinfrastruktur |

## Fehlende oder unvollständige Planbestandteile

Keine.

## Hinweise

Die Prüfung beruht auf requirement.md, inventory.md, beiden verlinkten Detaildokumenten inventory/querschnitt.md und inventory/tests.md sowie plan.md. Alle 19 Querschnittsfundstellen sind mit Entscheidung und Begründung enthalten. Scope-Klärung und vollständiger Happy Path sind vorhanden; es werden keine Scope-Ausschlüsse eingeführt.

Der Plan unterscheidet den browserfreien Regressionsnachweis von der tatsächlichen Windows-Wirkungsprüfung. Ein bloßer Optionsvergleich oder erfolgreicher Skip genügt ausdrücklich nicht. Asynchrone Shellaktivität, nicht zuordenbare neue Dateien, fehlende Voraussetzungen und die Wiederaufnahme sind behandelt. Die konkrete Nachweistechnik bleibt ein Umsetzungsdetail, muss aber die bereits festgelegten Prozess-, Profil- und Dateibelege liefern.

Debug-/Release-Builds und die volle Testsuite sind verbindlich geplant. Die vorhandene Restoreblockade ist als Voraussetzung benannt und wird nicht als grüner Baseline-Test dargestellt. Keine Implementierungsprüfung, Builds, Tests, Browserläufe oder Commits im Rahmen dieser Gegenprüfung durchgeführt.
