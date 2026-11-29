# Dokumentations-Index

> Zentrale Übersicht über die vorhandene Dokumentation des VideoWebPlayer-Web-Repositorys.

## Einstieg

| Dokument | Beschreibung | Status |
|----------|--------------|--------|
| [Installation und Setup](./GUIDE_Installation.md) | Linux-/Windows-Einrichtung, Start, Tests und Fehlerbehebung | Vollständig |
| [Produktionsinstallation (Linux/systemd)](./INSTALL_Server.md) | Server-Installation: Release-Artefakt, Service-Account, gehärtete systemd-Unit, Firewall, Reverse-Proxy/TLS, AutoUpdate | Vollständig |
| [API-Vertrag](./API.md) | REST- und SignalR-Vertrag des Web-Repositorys | Vollständig |
| [Secrets Management](./SECRETS_MANAGEMENT.md) | Umgang mit Backend-Secrets, JWTs und Client-Gate-Werten | Vollständig |
| [Veröffentlichungscheckliste](./PUBLICATION_CHECKLIST.md) | Technische Prüfliste vor öffentlicher Bereitstellung | Vollständig |
| [Veröffentlichungs-Audit](./PUBLICATION_AUDIT.md) | Lokaler Prüfstand und offene externe Freigaben vor `public` | In Prüfung |

## Technische Dokumentation

| Dokument | Beschreibung |
|----------|--------------|
| [Episode Selection](./TECH_Episode_Selection.md) | Episodenauswahl und Wiedergabe |
| [Automatisierte Programmupdates](./TECH_Auto_Update.md) | Update-Admin-UI, Sicherung und Installation |
| [Avahi-Integration](./INSTALL_AVAHI.md) | Alternativer mDNS-Weg über den Avahi-Daemon (Standard: eingebautes mDNS-Advertisement des Servers) |
| [Review-Automatisierung](./REVIEW_AUTOMATION.md) | Zeitgesteuerte Review-Issues für @softwarewerkstatt (Architektur/Sicherheit, NuGet, Compliance) |
| [Staging-Workflow](./STAGING_WORKFLOW.md) | Zweistufige CI/CD-Pipeline über `staging` mit den aggregierten required Checks `ci gate`/`release gate`, Backmerge und Promotion-PR |
| [Branch Protection Setup](./BRANCH_PROTECTION_SETUP.md) | Einrichtung der Branch-Protection-Regeln inkl. verbindlicher Umstellungsreihenfolge für `ci gate`/`release gate` |
| [GitHub Page](./GITHUB_PAGE.md) | Öffentliche Präsentationsseite unter `pages/`: Inhaltspflege, Screenshot-Aufnahme aus der Demoinstallation, Pages-Deployment und Aktivierung |

## Benutzer- und Admin-Hilfen

| Dokument | Beschreibung |
|----------|--------------|
| [Einrichtung](./help/einrichtung.md) | Zentraler Administrationsbereich |
| [Backups](./help/backups.md) | Backup-Erstellung, Restore und Aufbewahrung |
| [Updates](./help/updates.md) | Manuelle und automatische Update-Verwaltung |
| [Medienbibliothek](./help/medienbibliothek.md) | Bedienung der Weboberfläche |
| [Gesehen-Kennzeichen](./help/gesehen-status.md) | Benutzerbezogene Markierung bereits gesehener Filme und Episoden |
| [Playlists](./help/playlists.md) | Eigene Playlists anlegen, umbenennen und löschen; öffentliche Playlists (lesend) |
| [Medienmetadaten bearbeiten](./help/medien-editiermodus.md) | Administrativer Editiermodus |
| [Projektstruktur](./help/projektstruktur.md) | Solution-Projekte und Repository-Grenzen |

## Lokale Qualitätsprüfungen

```bash
dotnet build VideoPlayer.sln
dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj
dotnet test tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj
dotnet run --no-restore --project tools/MarkdownLinkCheck/MarkdownLinkCheck.csproj -- --root .
```

Der versionierte Git-Hook liegt unter `.githooks/pre-commit` und wird mit `git config core.hooksPath .githooks` aktiviert.
Die Git-Metadaten der Hook-Datei müssen `100755` ausweisen.
