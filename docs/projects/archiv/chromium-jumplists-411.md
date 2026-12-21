# Featurearchiv: Chromium-Testbrowser ohne Windows-Sprunglisten (Issue 411)

- Branch: `task/issue-411-fd994478831f4fc78460af18f1e4d670-playwright-chromium-jumplists`
- Abgeschlossen am: 2026-12-21
- Erhaltungscommit aller Lifecycle-Artefakte: `2a6f799a2c78b93b9cf18372d656ce4f65529b45`
- Unabhängig geprüfter Code-Endstand: `12111dec34f34abe85947bdc3b8daba08360f346`
- Dauerhafte Berichte: [Schrittabnahme](../task/issue-411-fd994478831f4fc78460af18f1e4d670-playwright-chromium-jumplists/acceptance-schritt-1.md), [ergänzende CI-Abnahme](../task/issue-411-fd994478831f4fc78460af18f1e4d670-playwright-chromium-jumplists/acceptance-schritt-1-ci.md), [Handover](../task/issue-411-fd994478831f4fc78460af18f1e4d670-playwright-chromium-jumplists/handover.md).

## Ergebnis

Alle 19 vorhandenen Chromium-Starts verwenden den gemeinsamen `ChromiumTestLauncher` mit `--disable-custom-jumplist`. Ein browserfreier repositoryweiter Guard prüft Quellen, Fixtures, Skripte und CLI-Startmuster; die Optionen werden separat geprüft. Der Windows-Systemtest kontrolliert effektive Prozessargumente, echten Seitenaufruf, Profilbereinigung und drei unveränderte Shell-Nachaufnahmen. Laufzeitbelege liegen künftig im ignorierten `TestResults/chromium-jumplists/`.

## Nachweise und Grenzen

- Unabhängiger frischer strenger Debug-Rebuild mit der CI-Warnungsregel sowie Release: jeweils 127 Bestandswarnungen, 0 Fehler. Keine neuen Warnungsunterdrückungen.
- Endstand: 25 browserfreie Schutztests und ein echter headed Windows-Lauf, 26/26 grün, keine Skips. Zuletzt 204 Sprunglistendateien vor und nachher identisch; eigenes Profil entfernt.
- Historische unabhängige Vollsuite vor der semantisch gleichwertigen CI-Testkorrektur: 3100 gesamt, 3096 bestanden, 2 Ausfälle, 2 bestehende Skips. Playlist-Timeout und durch andere Edge-Profile veränderter Shellzustand danach jeweils dreimal unverändert isoliert erfolgreich wiederholt. Der vollständige Lauf war nicht durchgehend grün; die Abnahme berücksichtigt die nach AGENTS dokumentierten Wiederholungen.
- Guard-/Optionsmutationen wurden von unabhängigen Prüfern rot ausgeführt und exakt zurückgenommen. Keine Assertions abgeschwächt oder Tests deaktiviert.
- Keine Produkt-, Schema- oder Paketänderungen. Keine UI-/Layoutabnahme erforderlich. Keine offenen fachlichen Abweichungen.

## Historische Lifecycle-Dateien abrufen

Alle Dateien lagen unter `docs/features/task/issue-411-fd994478831f4fc78460af18f1e4d670-playwright-chromium-jumplists/`. Beispiele:

```text
git show 2a6f799a:docs/features/task/issue-411-fd994478831f4fc78460af18f1e4d670-playwright-chromium-jumplists/requirement.md
git show 2a6f799a:docs/features/task/issue-411-fd994478831f4fc78460af18f1e4d670-playwright-chromium-jumplists/test-results.md
git show 2a6f799a:docs/features/task/issue-411-fd994478831f4fc78460af18f1e4d670-playwright-chromium-jumplists/ci-verification.md
```

Zu diesem Stand gehören auch Planung, Inventar, archivierte Reviewrunden, Implementierungsberichte, Testlogs, TRX/Coverage und Windows-Manifeste. Die transienten Dateien sind im Arbeitsbaum entfernt und bleiben in der Git-Historie erhalten. Technische Wartungsanleitung: `docs/help/stabilitaet/os-interface-tests.md`.
