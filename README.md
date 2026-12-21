# VideoWebPlayer

VideoWebPlayer ist eine selbst gehostete ASP.NET-Core-/Blazor-Anwendung für die private Verwaltung und Wiedergabe einer eigenen Videobibliothek im Browser.

[![Pre-Release](https://img.shields.io/github/actions/workflow/status/martin-stromberg/VideoPlayer/staging-ci.yml?label=Pre-Release)](https://github.com/martin-stromberg/VideoPlayer/actions/workflows/staging-ci.yml)
[![License: PolyForm Noncommercial 1.0.0](https://img.shields.io/badge/license-PolyForm%20Noncommercial%201.0.0-blue)](./LICENSE)
[![.NET 11](https://img.shields.io/badge/.NET-11.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com)
[![Blazor](https://img.shields.io/badge/Blazor-Server-512BD4?logo=blazor)](https://dotnet.microsoft.com/apps/aspnet/web-apps/blazor)

## Funktionen

- Medienquellen vom Typ `SFTP-Server` oder `Lokales Verzeichnis` (Verzeichnis auf dem Server, auch UNC-Pfad) verwalten; über das Merkmal „Im Menü ausblenden" lässt sich eine Quelle aus dem Navigationsmenü aller Benutzer entfernen — gedacht für reine Clip-/Füller-Quellen, die für Scanner, Füller-Regeln und Clip-Gruppen nutzbar und direkt über ihre Adresse erreichbar bleiben.
- Optionaler Demodatenbestand bei der Erstregistrierung: Der mitgelieferte Bestand `Demobibliothek` legt eine lokale Medienquelle an und füllt die Bibliothek sofort mit fiktiven Filmen und Serien — inklusive Metadaten, Anzeigebildern und einem kurzen, abspielbaren Platzhalter-Video.
- Filme, Serien, Staffeln und Episoden indizieren und kategorisieren.
- Poster, Banner, Fanart und Hintergrundbilder anzeigen.
- Favoriten, Weiterschauen-Positionen (mit optionalem Playlist-Bezug) und Gesehen-Kennzeichen pro Benutzer speichern.
- Eigene Playlists anlegen, öffnen (mit Detailseite), bearbeiten und löschen; Filme, Serien, Staffeln,
  Episoden und Filmsammlungen per Namenssuche mit Live-Ergebnisliste (inkl. Titelbild) auswählen und
  per Kaskaden-Logik hinzufügen oder entfernen. Die Suche funktioniert case-insensitiv (z. B. findet
  die Suche nach „breaking bad" den Titel „Breaking Bad"). Duplikat-Handling mit benutzerfreundlicher
  Rückmeldung (z. B. „3 Titel hinzugefügt, 2 bereits vorhanden"); MediaType-Normalisierung für
  konsistente API-Aufrufe. Wahlweise automatische Sortierung nach Erscheinungsdatum (mit Fallback auf
  Serien-/Staffelreihenfolge und Hinzufügedatum) oder manuelle Sortierung per Drag & Drop bzw.
  Schnellaktionen („An Anfang"/„An Ende"); ein Wechsel von manueller zu automatischer Sortierung
  erfordert wegen des damit verbundenen Datenverlusts eine ausdrückliche Bestätigung. Dazu fortlaufend
  nachladende, virtualisierte Anzeige der Einträge für flüssiges Scrollen auch bei sehr großen
  Playlists. Jeder Eintrag zeigt ein Titelbild; Einträge, auf die der Anwender weder über regulären
  Quellenzugriff noch über eine individuelle Freischaltung zugreifen kann, werden abgeblendet
  dargestellt, lassen sich aber weiterhin aus der Playlist entfernen. Titel lassen sich direkt aus
  der Playlist heraus abspielen, mit manuellem und automatischem Weiterschalten zum nächsten
  abspielbaren und zugänglichen Titel (nicht-abspielbare Sammel-Einträge und nicht freigeschaltete
  Einträge werden dabei übersprungen), Playlist-Badge mit Name und aktueller Position sowie
  reload-resistenter Fortsetzung der Wiedergabeposition. Jede Playlist besitzt außerdem ein
  Coverbild, das in Übersicht und Detailansicht angezeigt wird: entweder manuell hochgeladen
  (JPEG, PNG oder WebP, max. 5 MB) oder auf Knopfdruck („Neu erzeugen") automatisch als Collage
  aus bis zu fünf Titelbildern der Einträge erzeugt — mit Priorität Serien- vor Episoden-,
  Filmsammlungs- und Filmbildern; ein hochgeladenes Bild hat stets Vorrang, ohne Coverbild greift
  ein Platzhalter. Administratoren können eigene Playlists als „öffentlich" kennzeichnen: Sie sind
  dann für alle Anwender in einer eigenen Übersicht sichtbar und abspielbar, aber ausschließlich
  lesend (nur der Besitzer darf sie ändern); nicht freigeschaltete Titel erscheinen abgeblendet, und
  der Fortschritt eines Betrachters landet in dessen eigener Weiterschauen-Liste.
- Einzelne Serien und Filmsammlungen für andere Anwender freischalten, ohne die gesamte Quelle freizugeben.
- Altersfreigaben aus den NFO-Dateien (`<mpaa>`/`<certification>`) für Filme und Serien erfassen, normalisieren (FSK 0/6/12/16/18, MPAA G/PG/PG-13/R/NC-17) und als Badge in den Detailansichten anzeigen; optional fehlertolerante Ergänzung über TMDB (`Tmdb`-Konfiguration, API-Key außerhalb des Repositorys) und Pflege im Admin-Editiermodus.
- Browserbasierte Oberfläche für Bibliothek, Wiedergabe und Administration.
- Saisonale Genre-Listen auf der Startseite: Webansicht und mobile App nutzen gemeinsam `GET /api/home/seasonal-genres`; der authentifizierte Vertrag liefert nur aktive, nichtleere und für den Benutzer freigegebene Sektionen samt UTC-Ablaufzeitpunkt. Die Webansicht blendet Sektionen am Saisonende auch ohne Seitenwechsel aus. Vor dem Ausrollen einer App-Version mit Saisonlisten muss dieser Serverstand bereitgestellt sein. Details: [API-Vertrag](./docs/api/seasonal-genres.md) und [Anwenderhilfe](./docs/help/saisonale-startseitenlisten.md).
- Automatische Erfassung und Übersicht von Schauspielern inklusive Such- und Filtermöglichkeiten.
- Backups, strukturierte Programmupdates, Benutzer, Genres und Sicherheitseinstellungen verwalten.
- Backup-Dateien chunked hochladen — auch sehr große Archive über 6 GB — mit Fortschrittsanzeige und Wiederaufnahme nach Unterbrechungen.
- Client-Apps per Einmal-Pairing-Code koppeln — jedes Gerät erhält ein individuelles, widerrufbares Geräte-Token statt eines geteilten statischen API-Keys.
- Automatische Server-Erkennung im lokalen Netzwerk per mDNS (Diensttyp `_videowebplayer._tcp.local.`) — Apps finden den Server ohne Adresseingabe; schaltbar über den Admin-Schalter „Netzwerk-Erkennung (mDNS)" und die Konfiguration `Mdns:*`, mit UDP-Broadcast (Port 5001) als Fallback, der die erreichbare Basis-URL meldet (konfigurierbar über das Admin-Feld „Öffentliche Basis-URL" oder `Discovery:PublicBaseUrl`).
- QR-Bootstrap aus der Profilseite: Angemeldete Benutzer erzeugen unter `Profil` > `Geräte` ein Einmal-Ticket mit QR-Code und Kurzcode; die App scannt den Code und erhält Geräte-Token, Benutzersitzung und Refresh-Token — ohne Passworteingabe auf dem Gerät.
- Automatisierter TV-Sender („Live-TV" in der Navigation): angemeldete Benutzer schauen den gemeinsamen HLS-Live-Stream des Senders — eingebaute HLS-Wiedergabe, wo der Browser sie kann, sonst über die mitgelieferte Bibliothek hls.js — mit „Jetzt läuft", „Gleich" und begrenzter Programmvorschau als Poster-Karten (Bild, Genre-Badge, Episoden-Info, Beschreibung) sowie verständlichen Hinweisen bei Sendelücke, ausgefallenem Stream oder fehlender Unterstützung. Solange nach einem Server-Start noch keine echte Wiedergabeliste steht, liefert der Stream in der Warm-up-Phase statt `404` einen im Speicher gehaltenen Standby-Clip — standardmäßig den eingebetteten Funki-Clip „Gleich geht's los!", in der Sender-Verwaltung über die Karte „Standby-Clip (Überbrückung)" gegen einen Clip aus den Medienquellen austauschbar — und geht per `#EXT-X-DISCONTINUITY` nahtlos in den echten Stream über; alle Live-Stream-Antworten tragen `Cache-Control: no-store`. Sender-Verwaltung unter `Einrichtung` > `TV-Sender` (freischaltbar in `Einrichtung` > `Allgemein`) (siehe `docs/help/tv-sender.md`); Trailer-Dateien (`-trailer`-Suffix, `trailers/`-Unterordner) füllen Lücken vor ihren anstehenden Filmen, und eine „Clip-Quelle"-Füller-Regel lässt uneingeordnete Maskottchen-/Kennzeichen-Clips einer Medienquelle rotieren (Beispiele unter `docs/projects/`). Benannte Clip-Gruppen (eigener Tab „Clip-Gruppen" in der Sender-Verwaltung) mit je-regeliger Karenzzeit füllen Restzeiten im Sendeplatz gezielt mit Clip-Slots vor, zwischen und nach den Titeln — inklusive automatisch befüllter Systemgruppe „Trailer" für Vorlauf-Werbung direkt im Sendeplatz; zusammenhängende Clip-Läufe fasst die Sendeplan-Anzeige dabei als kompakte „Platzhalter-Clips"-Block-Karte mit Detailansicht zusammen. Die Sendeplanung berücksichtigt standardmäßig nur Inhalte, die für das gesamte (Nicht-Administrator-)Publikum freigegeben sind; die Einstellung „Inhaltsspektrum" (Tab „Einstellungen", Gruppe „Planung") hebt diese Zuschauer-Freigabe-Prüfung wahlweise senderweit auf — Zuschauer sehen im Stream dann auch Inhalte, die ihnen in der Mediathek nicht freigegeben sind. Zusätzlich legt ein konfigurierbares Jugendschutzfenster („Altersgerechte Sendezeiten (Jugendschutz)", gleiche Gruppe) senderweit fest, ab welcher lokalen Uhrzeit Titel der Freigabestufen 12/16/18 frühestens eingeplant werden (Standard 20:00/22:00/23:00, gemeinsames Nachtende 06:00); Material ohne Altersfreigabe — einschließlich Clips, Trailer und Füller — ist wahlweise nur im Nachtfenster oder jederzeit planbar. Programmregeln lassen sich zudem unabhängig vom Sende-Rhythmus zeitlich begrenzen: neben der uneingeschränkten Gültigkeit (Standard) stehen ein einmaliger Von–Bis-Zeitraum mit einseitig offenen Grenzen, jährlich (Monat/Tag), monatlich (Tag im Monat) und wöchentlich (Wochentage) wiederkehrende Fenster sowie ein Fenster relativ zu einem Feiertags-Anker (z. B. „Ostersonntag −3 bis +0 Tage") zur Wahl. Außerhalb ihrer Gültigkeit erzeugt eine Regel keine Sendeplätze — auch als Füller-Regel; abgelaufene einmalige Regeln löscht der Sendeplan-Worker automatisch, und aktuell ungültige Regeln wandern in der Verwaltung mit dem Chip „Derzeit ungültig" ans Ende der Regelübersicht. Ein Hintergrundlauf führt den Sendeplan periodisch und nach jeder planrelevanten Änderung fort — etwa an Regeln, Clip-Gruppen oder am Medienbestand: bereits geplante Sendungen bleiben dabei bestehen, auch wenn die Materialmenge wächst (neue Filme, Serien oder Genres treten hinzu); verdrängt und neu eingeplant wird nur bei sachlichen Änderungen wie gelöschtem Material, geänderten Regeln oder verschärften Jugendschutzfenstern, und eine neu angelegte Regel beginnt ihre Rotation sauber am Anfang. Ein separater, sofort wirkender „On Air"-Schalter in der Sender-Verwaltung (Karte „Sendebetrieb") stoppt bei Bedarf ausschließlich den Live-Stream — Segmentierung und `/api/live-stream/*`-Auslieferung pausieren und Zuschauer sehen ein Off-Air-Testbild, während Sendeplan und Programmauskunft unverändert weiterlaufen.

## Schnellstart

Vorausgesetzt werden das .NET 11 SDK (11.0.101 oder neuer, festgelegt über `global.json`), Git und Zugriff auf die im Repository konfigurierte lokale Paketquelle unter `lib/`. Tests, Hook-Werkzeuge und Anwendung zielen auf `net11.0`; eine zusätzliche .NET-10-Laufzeit ist nicht mehr erforderlich.

```bash
git clone https://github.com/martin-stromberg/VideoPlayer.git VideoWebPlayer
cd VideoWebPlayer
dotnet restore VideoPlayer.sln
dotnet build VideoPlayer.sln
dotnet run --project VideoWebPlayer/VideoWebPlayer.csproj
```

Die vollständige Einrichtung für Linux und Windows steht in [docs/GUIDE_Installation.md](./docs/GUIDE_Installation.md).

## Erste Schritte in der Anwendung

1. Anwendung starten und den ersten Benutzer anlegen.
2. In `Einrichtung` unter `Quellen` eine Medienquelle hinzufügen und als `Quelltyp` `SFTP-Server` oder `Lokales Verzeichnis` wählen.
3. Quelle speichern und Scan/Klassifizierung starten oder den automatischen Scan abwarten.
4. Die Quelle in der Navigation öffnen.
5. Film, Serie, Staffel oder Episode auswählen und abspielen.

Client-Apps (z. B. die TV-App) werden in `Einrichtung` unter `Geräte` mit einem Einmal-Pairing-Code gekoppelt.

## Konfiguration

Produktive Secrets dürfen nicht im Repository abgelegt werden. Konfiguriere JWT-Schlüssel, API-Tokens und ähnliche Werte über User Secrets, Umgebungsvariablen oder ein Secret-Management-System.

Details stehen in [docs/SECRETS_MANAGEMENT.md](./docs/SECRETS_MANAGEMENT.md).

Deployment-seitige Overrides — inklusive Secrets — können zusätzlich in der optionalen `appsettings.Local.json` im Anwendungsverzeichnis abgelegt werden: Die Datei wird nie ins Update-Paket aufgenommen, übersteht Programmupdates vollständig und überlagert die Werte der mitgelieferten `appsettings*.json` (nicht aber User Secrets, Umgebungsvariablen oder Kommandozeilenargumente). Zudem übernimmt das Update-Installationsskript konfigurierte Bereiche der `web.config` und aufgezählte deployment-eigene Schlüssel der `appsettings*.json` aus der Bestandsinstallation (`AutoUpdate:ProtectedFiles`). Details stehen in [docs/GUIDE_Installation.md](./docs/GUIDE_Installation.md).

Für den Backup-Upload sind produktiv zwei Werte relevant: `Backups:MaxUploadSizeBytes` (Standard 5 GiB, auch in der Admin-Oberfläche änderbar) begrenzt die akzeptierte Dateigröße, und `Kestrel:Limits:MaxRequestBodySize` (in `appsettings.Production.json` auf `0` = unbegrenzt gesetzt) deaktiviert das serverseitige Request-Limit, damit große Uploads nicht blockiert werden. Unter IIS ist dafür das OutOfProcess-Hosting-Modell erforderlich (in der Projektdatei über `AspNetCoreHostingModel` festgelegt); Details stehen in [docs/help/backups.md](./docs/help/backups.md).

Für das Geräte-Pairing sind optional `Pairing:CodeLength` (Standard 8 Zeichen) und `Pairing:CodeTtlMinutes` (Standard 5 Minuten) konfigurierbar; `Jwt:ApiToken:Maui` bleibt in Produktion als Fallback-Gate-Token Pflicht. Details stehen in [docs/GUIDE_Installation.md](./docs/GUIDE_Installation.md).

Die mDNS-Netzwerk-Erkennung ist standardmäßig aktiv und optional über `Mdns:Enabled`, `Mdns:InstanceName`, `Mdns:ServiceType` und `Mdns:Port` konfigurierbar (unter IIS `OutOfProcess` ist `Mdns:Port` auf den Site-Port zu setzen); Voraussetzung ist eine offene Firewall für UDP 5353. Die UDP-Broadcast-Erkennung (Port 5001) meldet die öffentliche Basis-URL des Servers — sie wird in dieser Reihenfolge aufgelöst: Admin-Feld „Öffentliche Basis-URL" (`Einrichtung` → `Allgemein`) → `Discovery:PublicBaseUrl` → automatische Ableitung aus LAN-Adresse und Port; unter IIS/Reverse-Proxy/TLS-Terminierung ist eine explizite URL Pflicht. Details stehen in [docs/GUIDE_Installation.md](./docs/GUIDE_Installation.md).

Für die automatische Ermittlung der Videolaufzeiten wird `ffprobe` benötigt, der HLS-Live-Stream des TV-Senders `ffmpeg` zur Segmentierung (beide Bestandteile von FFmpeg); sie werden nicht mitgeliefert, sondern separat installiert und über `MediaProbe:FfprobePath` bzw. `MediaProbe:FfmpegPath`, das Verzeichnis `tools/ffmpeg/` im Anwendungsverzeichnis oder den `PATH` gefunden. Fehlende Programme lassen sich alternativ direkt auf der Admin-Seite `Einrichtung` > `TV-Sender` per Schaltfläche „ffmpeg/ffprobe herunterladen" nachinstallieren — nach einem Bestätigungsdialog mit GPL-Lizenzhinweis lädt die Anwendung das zum Server passende statische Paket und legt beide Programme gemeinsam in `tools/ffmpeg/` ab (nur Administratoren); die manuellen Installationswege bleiben unverändert. Fortschritt und dauerhaft fehlgeschlagene Dateien der Laufzeitermittlung zeigt die Karte „Laufzeitermittlung" auf derselben Seite; dort lassen sich fehlgeschlagene Dateien einzeln („Erneut ermitteln") oder gesammelt („Alle zurücksetzen") wieder in die Ermittlung aufnehmen — sie werden beim nächsten Ermittlungslauf erneut geprüft. Details stehen in [docs/help/videolaufzeit.md](./docs/help/videolaufzeit.md) und [docs/help/tv-sender.md](./docs/help/tv-sender.md).

Für den HLS-Live-Stream werden Medien aus entfernten Quellen (SFTP) `ffmpeg` bevorzugt seekbar gereicht: primär über den internen, token-gesicherten HTTP-Range-Endpunkt, dessen Loopback-Basis-URL dreistufig aus `MediaProbe:HttpProbeBaseUrl` → den gebundenen `http`-Adressen → den konfigurierten `Kestrel:Endpoints` ermittelt wird; bei SFTP-Quellen mit hinterlegten Zugangsdaten kommt als Mittelstufe eine direkte `sftp://`-Eingangs-URI infrage — sie erfordert einen ffmpeg-Build mit `sftp`-Protokoll (libssh, prüfbar per `ffmpeg -protocols`) und legt die Zugangsdaten in der Prozess-Kommandozeile offen. Letzter Ausweg ist das Pumpen in die Standardeingabe (`pipe:0`). Die Stufen lassen sich über `LiveStream:UseHttpInput` bzw. `LiveStream:UseSftpInput` (Standard jeweils `true`) abschalten. Details stehen in [docs/help/tv-sender.md](./docs/help/tv-sender.md).

## Dokumentation

- [Installationsanleitung](./docs/GUIDE_Installation.md)
- [Produktionsinstallation unter Linux (systemd)](./docs/INSTALL_Server.md)
- [API-Vertrag](./docs/API.md)
- [Secrets Management](./docs/SECRETS_MANAGEMENT.md)
- [Dokumentationsindex](./docs/INDEX.md)
- [Hilfe zu Backups](./docs/help/backups.md)
- [Hilfe zur Einrichtung](./docs/help/einrichtung.md)
- [Hilfe zu Medienquellen](./docs/help/medienquellen/index.md)
- [Hilfe zu Programmupdates](./docs/help/updates.md)
- [Hilfe zum Gesehen-Kennzeichen](./docs/help/gesehen-status.md)
- [Hilfe zu Playlists](./docs/help/playlists.md) (inkl. öffentliche Playlists)
- [Hilfe zu Geräten und Pairing](./docs/help/geraete/index.md)
- [Hilfe zur Netzwerk-Erkennung](./docs/help/netzwerk-erkennung/index.md)
- [Hilfe zum TV-Sender](./docs/help/tv-sender.md)
- [Review-Automatisierung](./docs/REVIEW_AUTOMATION.md) (zeitgesteuerte Review-Issues für @softwarewerkstatt)
- [GitHub Page](./docs/GITHUB_PAGE.md) — öffentliche Präsentationsseite unter [martin-stromberg.github.io/VideoPlayer](https://martin-stromberg.github.io/VideoPlayer/) (Quellen in `pages/`, Deployment-Workflow, Pflegeanleitung)

## Entwicklung

```bash
dotnet restore VideoPlayer.sln
dotnet build VideoPlayer.sln
dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj
dotnet test tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj
```

Die `VideoWebPlayer.Tests`-Suite ist in zwei Lanes getrennt: die deterministische reguläre Lane (`--filter "Category!=E2E&Category!=OsInterface"`, blockierend, Coverage-Gate) und die best-effort-OS-Lane (`--filter "Category=OsInterface"`: Browser-E2E via Playwright, echte Prozesse/Ports/Dateibanken). Tagging-Konvention, Flaky-Einmal-Retry und Flake-Statistik: [docs/help/stabilitaet/os-interface-tests.md](./docs/help/stabilitaet/os-interface-tests.md).

Chromium-Starts in Tests verwenden den gemeinsamen `ChromiumTestLauncher`, der das Pflichtflag `--disable-custom-jumplist` setzt und damit Windows-Custom-Jump-Lists für temporäre Testprofile unterbindet. `ChromiumLaunchConventionTests` prüft die Einhaltung dieser Konvention; der separate Windows-OS-Test prüft den tatsächlichen Browserstart und den Shell-Zustand.

Der versionierte Pre-Commit-Hook unter `.githooks/pre-commit` blockiert direkte Commits auf `main`/`staging` und führt Übersetzungsprüfung, Secret-Scan und Markdown-Linkcheck aus. Details zur Aktivierung stehen in [docs/GUIDE_Installation.md](./docs/GUIDE_Installation.md).

## Lizenz

Dieses Projekt steht unter der **PolyForm Noncommercial License 1.0.0**. Die Software darf für private, persönliche, nicht-kommerzielle oder edukative Zwecke genutzt, verändert und weitergegeben werden.

Kommerzielle Nutzung, einschließlich direkter oder indirekter Einnahmeerzielung, gewerblicher Nutzung, Nutzung in Unternehmen oder Nutzung zur Erzielung finanzieller Vorteile, ist ohne vorherige schriftliche Zustimmung des Urhebers untersagt.

Für kommerzielle Nutzung ist ein separater Lizenzvertrag erforderlich. Kontakt für kommerzielle Lizenzanfragen: mstromberg84+videoplayer@gmail.com

## Autor

Martin Stromberg
GitHub: [@martin-stromberg](https://github.com/martin-stromberg)
