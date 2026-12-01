# Dokumentation

Übersicht über alle dokumentierten Funktionsbereiche der VideoWebPlayer-Anwendung.

## Inhalt & Ansichten

- [Episoden](episoden/index.md) — Funktionen und Einstellungen für Episode-Detailansichten, einschließlich dynamisch generierter Hintergrundbilder
- [Medienbibliothek](medienbibliothek.md) — Überarbeitete Oberfläche und Navigation durch Ihre Mediencollection
- [TV-Sender](tv-sender.md) — Automatischer TV-Sender: Programmregeln, Sendeplan und Clip-Gruppen verwalten (zusammenhängende Platzhalter-Clip-Läufe als kompakte Block-Karte mit Detailansicht); HLS-Live-Stream in der Live-TV-Ansicht — Warm-up-Phase und Zustände ohne Segmente überbrückt ein Standby-Clip (Standard-Clip oder eigener Clip aus den Medienquellen)
- [Playlists](playlists.md) — Eigene Playlists anlegen, öffnen, bearbeiten und löschen; als Administrator eigene Playlists für alle Anwender öffentlich (lesend) machen; Medieninhalte hinzufügen und entfernen; automatisch sortierte, fortlaufend nachladende Anzeige der Inhalte; Abbildung hochladen oder aus den Inhalten neu erzeugen
- [Gesehen-Kennzeichen](gesehen-status.md) — Benutzerbezogene Markierung bereits gesehener Filme und Episoden
- [Medienmetadaten bearbeiten](medien-editiermodus.md) — Administrativer Editiermodus für Serien, Staffeln, Episoden, Filme und Filmsammlungen
- [Startseite – Hero-Hintergrund](startseite-hero-hintergrund.md) — Zusammengesetztes Hintergrundbild aus der „Weiterschauen"-Liste
- [Saisonale Startseitenlisten](saisonale-startseitenlisten.md) — Zeitlich begrenzte Genre-Listen und deren Anzeige auf der Startseite
- [Weiterschauen](weiterschauen/index.md) — Speichern und Fortsetzen von Serien und Filmen an der zuletzt angesehenen Position

## Systemverwaltung (Administratoren)

- [Backups](backups.md) — Erstellen, herunterladen und wiederherstellen von Anwendungs-Backups
- [Einrichtung](einrichtung.md) — Administrativer Bereich mit Verwaltungsfunktionen für die Anwendung
- [Geräte](geraete/index.md) — Pairing-Codes erzeugen und gekoppelte Client-Geräte verwalten
- [Medienquellen](medienquellen/index.md) — Medienquellen vom Typ SFTP-Server oder lokales Verzeichnis verwalten
- [Netzwerk-Erkennung](netzwerk-erkennung/index.md) — Server-Erkennung im lokalen Netzwerk per mDNS-Ankündigung und UDP-Broadcast mit auflösbarer öffentlicher Basis-URL
- [Produktionsinstallation unter Linux](../INSTALL_Server.md) — Schritt-für-Schritt-Anleitung für Betreiber: Release-Artefakt, Service-Account, gehärtete systemd-Unit, Firewall, wahlweise eigenständig oder hinter TLS-terminierendem Reverse-Proxy inklusive AutoUpdate-Einrichtung
- [Updates](updates.md) — Prüfen, installieren und konfigurieren von Programmupdates inklusive Schutz deployment-seitiger Dateianpassungen
- [Videolaufzeit](videolaufzeit.md) — Automatische Laufzeitermittlung per ffprobe: Fortschritt im TV-Sender-Tab „Laufzeitermittlung" beobachten, fehlgeschlagene Ermittlungen zurücksetzen, ffprobe-Einrichtung und Konfiguration

## Projekt und Entwicklung

- [API: Saisonale Startseitenlisten](../api/seasonal-genres.md) — Authentifizierter Endpunkt, Medienantwort und Saisonablauf

- [Aktuelle Projektstruktur](projektstruktur.md) — Verbleibende Solution-Projekte und Hinweise zur Webanwendung
- [Persistenz](persistenz/index.md) — Zentrale UTC-Konvention der `DateTime`-Materialisierung: UTC-Spalten mit `DateTimeKind.Utc`, 18 Nicht-UTC-Datumsfelder per Opt-out, Pflegeregel für neue Spalten
- [Stabilität](stabilitaet/index.md) — Test-Lane-Trennung (`OsInterface`/`Flaky`), Einmal-Retry, Flake-Statistik mit Quarantäne-/Re-Entry-Regel und Cleanup-Konvention
- [Staging-Workflow und Merge-Gates](../STAGING_WORKFLOW.md) — Zweistufige CI/CD-Pipeline über den `staging`-Branch mit den aggregierten required Checks `ci gate` (PRs nach `staging`) und `release gate` (Promotion-PR nach `main`), Backmerge-Behandlung und Falltabellen; die verbindliche Umstellungsreihenfolge der Branch Protection steht in [BRANCH_PROTECTION_SETUP.md](../BRANCH_PROTECTION_SETUP.md)
