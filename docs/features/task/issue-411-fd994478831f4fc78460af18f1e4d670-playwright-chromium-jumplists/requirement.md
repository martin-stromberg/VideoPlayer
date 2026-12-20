# Playwright-Chromium ohne Windows-Sprunglisten

## Anforderungstyp

**Fehlerbericht**

- **Beobachtetes Fehlverhalten:** Laut Fehlerbericht wurden unter Windows 1.984 Dateien in `%AppData%/Microsoft/Windows/Recent/CustomDestinations` durch temporäre Playwright-Chromium-Profile erzeugt. Auslöser sind Chromium-Starts der Tests und unterstützender Skripte. Die Zahl stammt aus dem Auftrag und wurde in dieser Übersetzung nicht eigenständig nachgemessen.
- **Erwartetes Verhalten:** Chromium-Starts für temporäre Playwright-Profile erzeugen keine neuen zugehörigen Windows-Sprunglistendateien. Alle betroffenen Starts verwenden dafür das von Chromium unterstützte Argument `--disable-custom-jumplist`.

## Fachliche Zusammenfassung

Die Chromium-Startkonvention im Repository wird vereinheitlicht, damit automatisierte Browserläufe keine Sprunglistendateien für temporäre Profile hinterlassen. Direkte Chromium-Starts werden auf einen zentralen Testlauncher beziehungsweise eine gemeinsame Basisfunktion mit `--disable-custom-jumplist` konsolidiert. Eine Guard-Prüfung sichert die Konvention gegen spätere Regressionen ab.

## Fachlicher Scope

- **Verarbeitungseinheit:** Jeder Start einer Playwright-Chromium-Instanz mit temporärem Profil durch Code oder Skripte dieses Repositorys.
- **Auslösende Ereignisse:** Ausführung von E2E-Tests, Initialisierung von Browser-Fixtures, Nutzung zentraler Browserhelfer sowie Ausführung von Screenshot- und Diagnoseskripten, die Chromium starten.
- **Erwartete Wirkung:** Nach einem kontrollierten Windows-Lauf existiert keine neue `CustomDestinations`-Datei, die einem dabei verwendeten temporären Chromium-Profil zuzuordnen ist.
- **Umgang mit fehlenden Objekten:** Temporäre Browserprofile werden bei Bedarf durch den bestehenden Startablauf erzeugt. Ein vorhandener zentraler Launcher oder gemeinsamer Starthelfer wird wiederverwendet und ergänzt; fehlt er, wird eine gemeinsame Startfunktion geschaffen. Eine fehlende Sprunglistendatei ist der gewünschte Zustand.
- **Scope-Ausschlüsse:** Keine.

## Betroffene Klassen und Komponenten

Die konkreten Symbole und Dateien sind in der Bestandsaufnahme repo-weit zu ermitteln:

- Zentrale Testlauncher und gemeinsame Chromium-Starthelfer.
- E2E-Tests und Browser-Fixtures mit direkten Chromium-Starts.
- Screenshot- und Diagnoseskripte mit Chromium-Starts.
- Tests beziehungsweise Konventionsprüfungen, die die gemeinsame Startkonfiguration und ihre Verwendung absichern.

## Implementierungsansatz

1. Repo-weit alle Chromium-Startstellen einschließlich Fixtures, Skripten und vorhandener zentraler Helfer erfassen.
2. Zuerst einen reproduzierenden, fehlschlagenden Regressionstest aus dem beobachteten Fehler ableiten.
3. Die Startstellen über den zentralen Testlauncher beziehungsweise eine gemeinsame Basisfunktion führen und dort `--disable-custom-jumplist` in den Startargumenten setzen. Vorhandene erforderliche Startoptionen müssen weiterhin wirksam bleiben.
4. Einen Guard-Test beziehungsweise eine Konventionsprüfung hinzufügen, die neue ungeschützte direkte Starts erkennt und die erforderliche zentrale Konfiguration absichert.
5. Die Testsuite oder mindestens einen repräsentativen Chromium-Lauf ausführen. Zusätzlich einen kontrollierten Windows-Lauf mit temporärem Profil durchführen und den Zustand von `%AppData%/Microsoft/Windows/Recent/CustomDestinations` vor und nach dem Lauf vergleichen. Bereits vorhandene Dateien dürfen den Nachweis nicht verfälschen; neue Dateien sind dem verwendeten Profil zuzuordnen.

### Überprüfbare Akzeptanzszenarien

- Ein Chromium-Lauf mit neu erzeugtem temporärem Profil startet über den gemeinsamen Einstiegspunkt mit `--disable-custom-jumplist`, führt seinen vorgesehenen Test- oder Skriptablauf aus und beendet sich regulär.
- Die Bestandsaufnahme und Umsetzung decken E2E-Tests, Fixtures, Screenshot-/Diagnoseskripte und zentrale Helfer im gesamten Repository ab.
- Ein absichtlich neu eingeführter ungeschützter direkter Chromium-Start wird von der Guard-Prüfung erkannt. Das Entfernen des erforderlichen Arguments aus der zentralen Konfiguration wird ebenfalls erkannt.
- Im kontrollierten Windows-Lauf entsteht keine neue Sprunglistendatei für das verwendete temporäre Profil; Ausgangszustand, Lauf und Ergebnis werden nachvollziehbar dokumentiert.

## Konfiguration

`--disable-custom-jumplist` ist Teil der gemeinsamen Chromium-Startkonfiguration. Eine neue Benutzerkonfiguration ist im Auftrag nicht vorgesehen.

## Offene Fragen

Keine fachlichen Rückfragen aus dem vorliegenden Auftrag. Konkrete Startstellen und Wiederverwendung vorhandener Helfer werden in der Bestandsaufnahme ermittelt.
