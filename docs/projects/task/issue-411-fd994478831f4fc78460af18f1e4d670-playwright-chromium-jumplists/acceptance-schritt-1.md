# Unabhängige Abnahme Schritt 1

## Ergebnis

**Status:** Erfüllt

Eigene Prüfung des tatsächlichen Codes und unabhängige Build-/Testausführung im getrennten Worktree ci411-test. Zentraler Launcher setzt --disable-custom-jumplist für headed und headless, erzeugt frische Optionen und erhält die bisherigen Headless-Standards. Alle 19 vorhandenen Startstellen sind migriert. Der browserfreie Guard scannt neue Dateien/Skripte, erkennt Aliasstarts und verschachtelte Interpolation konservativ; Installation bleibt erlaubt. Keine Produktfunktion, Schema- oder NuGetänderung.

## Abweichungen

- [x] Einmaliger Playlist-Browser-Timeout im eigenen Volllauf: unverändert dreimal isoliert erfolgreich wiederholt; nicht verschwiegen oder abgeschwächt.
- [x] Windowsmanifest im eigenen Volllauf geändert: streng abgelehnt, Dateien lesend untersucht, danach drei unveränderte isolierte finale Windowsläufe erfolgreich mit jeweils drei identischen Nachmanifesten und Profilcleanup. Kein profilspezifischer Eintrag des geprüften Chromiumprofils in der ursprünglichen Differenz belegt.
Keine offenen fachlichen Abweichungen.

## Hinweise

Die volle Suite auf87ab3472 war nicht komplett grün:3100gesamt,3096bestanden,2fehlgeschlagen,2bestehendeSkips,Exit1. Die sechs isolierten Wiederholungen auf6b37fdf waren alle erfolgreich; final zudem25/25 browserfreie Schutztests. Bewertung gemäß AGENTS mit expliziter Wiederholungsdokumentation. Debug/Release selbst Exit0 mit0Fehlern. Finaldiff selbst geprüft: nur Runtime-Nachweispfad plus Dokumentation; finalen vollständigen Debugbuild selbst wiederholt.

Eigene reale Windowsprüfung: Chromium159.0.8154.6, PID50232/31664/47880, effektive CIM-Argumente enthalten Pflichtflag und kein Headless, echter Seitenaufruf, jeweiliges temporäres Profil entfernt, vorher/nachher0/1/2 identisch. Artefakte TestResults/chromium-jumplists/windows-20261220T194513718, windows-20261220T194632678, windows-20261220T194714020. Keine ungeschützten Starts oder Eingriffe in fremde Prozesse/Profile/Sprunglisten. UI-/Screenshot-Sichtprüfung mangels UIänderung nicht anwendbar.

Befehle, Logs, TRX, genaue Counts, historische Differenz und Coverage stehen im unabhängig verfassten test-results.md des Featureordners. Keine Codekorrekturen oder Testabschwächungen durch diesen Prüfer. Die Mutationsprüfung erfolgte separat durch den unabhängigen Codereviewer; sie wird hier nicht als selbst ausgeführte Prüfung behauptet. Keine eigenen Commits/Merges.
