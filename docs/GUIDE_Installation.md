# Installation und Setup

> **Dokumenttyp**: Allgemeine Dokumentation  
> **Zielgruppe**: Entwickler, Administratoren  
> **Version**: 2.0
> **Letzte Aktualisierung**: 2026-12-13

Diese Anleitung beschreibt die Einrichtung des Web-Repositorys unter Linux und Windows.

## Voraussetzungen

- .NET 11 SDK (11.0.101 oder neuer; festgelegt über `global.json` im Repository-Wurzelverzeichnis).
- .NET- und ASP.NET-Core-Laufzeit 10.0 – übergangsweise, solange die Projekte auf `net10.0` zielen (Tests, Hook-Werkzeuge, `dotnet run`); ein bereits installiertes .NET-10-SDK bringt sie mit und stört dank `global.json` nicht.
- Debug-Hot-Reload: `dotnet watch --project VideoWebPlayer` startet ohne Weiteres und wendet C#-/Razor-Änderungen an, aber ohne die Hot-Reload-Browser-Tools (z. B. automatisches Neuladen der Seite, Issue #398). Wer sie braucht, schaltet sie ausdrücklich ein: `dotnet watch --project VideoWebPlayer --property:EnableHotReloadInRuntimeConfigDevFile=true`, alternativ die gleichnamige Umgebungsvariable vor dem Aufruf. Achtung: `-p:` funktioniert bei `dotnet watch` nicht dafür, dort ist das die veraltete Kurzform von `--project`.
- Git.
- Zugriff auf NuGet.org.
- Lokale Paketquelle `lib/packages/` aus `NuGet.config` — darüber werden `msTools.Backup` und `msTools.Updater` als `PackageReference` bezogen (keine separaten DLLs nötig).
- Schreibrechte im Arbeitsverzeichnis für SQLite-Datenbank, Logs, Backups, Updates und generierte Bilddateien.
- Optional: eine Visual-Studio-Version mit Unterstützung für das .NET-11-SDK, mit ASP.NET-/Web-Workload.

## Linux: Web installieren

```bash
git clone https://github.com/martin-stromberg/VideoPlayer.git VideoWebPlayer
cd VideoWebPlayer
dotnet --version
dotnet restore VideoPlayer.sln
dotnet build VideoPlayer.sln
```

Secrets für Entwicklung setzen:

```bash
cd VideoWebPlayer
dotnet user-secrets init --project VideoWebPlayer/VideoWebPlayer.csproj
dotnet user-secrets set "Jwt:Key" "<ENTWICKLUNGS_JWT_KEY_BASE64_MIN_32_BYTES>" --project VideoWebPlayer/VideoWebPlayer.csproj
dotnet user-secrets set "Jwt:ApiToken:Web" "<ENTWICKLUNGS_WEB_API_TOKEN>" --project VideoWebPlayer/VideoWebPlayer.csproj
dotnet user-secrets set "Jwt:Issuer" "VideoWebPlayer" --project VideoWebPlayer/VideoWebPlayer.csproj
cd ..
```

Anwendung starten:

```bash
dotnet run --project VideoWebPlayer/VideoWebPlayer.csproj
```

Erreichbarkeit prüfen:

```bash
curl http://localhost:5039/api/health
```

Wenn ein anderes Launch-Profil oder `Host:Port` verwendet wird, die URL entsprechend anpassen. Die Projekt-Launch-Profile enthalten `http://127.0.0.1:57331` und `http://127.0.0.1:5039`; die Discovery-Antwort leitet die Adresse ohne Konfiguration aus der LAN-Adresse des Hosts und dem konfigurierten Port ab (Details im Abschnitt „Netzwerk-Erkennung").

## Windows: Web installieren

```powershell
git clone https://github.com/martin-stromberg/VideoPlayer.git VideoWebPlayer
Set-Location VideoWebPlayer
dotnet --version
dotnet restore .\VideoPlayer.sln
dotnet build .\VideoPlayer.sln
```

Secrets für Entwicklung setzen:

```powershell
Set-Location VideoWebPlayer
dotnet user-secrets init --project .\VideoWebPlayer\VideoWebPlayer.csproj
dotnet user-secrets set "Jwt:Key" "<ENTWICKLUNGS_JWT_KEY_BASE64_MIN_32_BYTES>" --project .\VideoWebPlayer\VideoWebPlayer.csproj
dotnet user-secrets set "Jwt:ApiToken:Web" "<ENTWICKLUNGS_WEB_API_TOKEN>" --project .\VideoWebPlayer\VideoWebPlayer.csproj
dotnet user-secrets set "Jwt:Issuer" "VideoWebPlayer" --project .\VideoWebPlayer\VideoWebPlayer.csproj
Set-Location ..
```

Anwendung starten:

```powershell
dotnet run --project .\VideoWebPlayer\VideoWebPlayer.csproj
```

Erreichbarkeit prüfen:

```powershell
Invoke-WebRequest http://localhost:5039/api/health
```

## Produktive Konfiguration

Produktive Werte dürfen nicht aus dieser Dokumentation übernommen werden. Erzeuge eigene Secrets und setze sie als Umgebungsvariablen oder über ein Secret-Management-System:

```bash
export Jwt__Key="<PRODUKTIVER_JWT_KEY>"
export Jwt__ApiToken__Web="<PRODUKTIVER_WEB_API_TOKEN>"
export Jwt__ApiToken__Maui="<PRODUKTIVER_MAUI_API_TOKEN>"
export Jwt__Issuer="VideoWebPlayer"
```

```powershell
$env:Jwt__Key = "<PRODUKTIVER_JWT_KEY>"
$env:Jwt__ApiToken__Web = "<PRODUKTIVER_WEB_API_TOKEN>"
$env:Jwt__ApiToken__Maui = "<PRODUKTIVER_MAUI_API_TOKEN>"
$env:Jwt__Issuer = "VideoWebPlayer"
```

`Jwt:ApiToken:Maui` ist in Produktion Pflicht und dient als Fallback-Gate-Token für ältere App-Versionen. Neuere Apps koppeln sich über das Geräte-Pairing (siehe nächster Abschnitt) und erhalten ein individuelles, widerrufbares Geräte-Token.

**Hinweis für IIS-Bereitstellungen:** Alternativ lassen sich die Werte als `<environmentVariables>` im `aspNetCore`-Element der `web.config` der Site pflegen. Die mitgelieferte `AutoUpdate:ProtectedFiles`-Schutzliste übernimmt dieses Element bei Update-Installationen per `Merge` aus der Bestandsdatei — ebenso `security/ipSecurity`, `system.webServer/httpProtocol` und deployment-eigene `aspNetCore`-Attribute sowie aufgezählte deployment-eigene Schlüssel in `appsettings*.json` (`JsonKeys`). **Migrationslücke beachten:** Der Schutz greift erst ab dem ersten Update **nach** dieser Version — das Update auf diese Version selbst läuft noch mit dem Skript der alten Version; Bestandsinstallationen tragen ihre `web.config`-/`appsettings`-Anpassungen daher einmalig nach dem Update auf diese Version nach. Unter Linux benötigt der `Merge` zusätzlich `python3` auf dem Zielsystem (sonst wird er mit Logeintrag übersprungen; die Dateisicherungen bleiben unter `Updates/backup/`). Für beliebige deployment-seitige Konfigurationswerte außerhalb der `JsonKeys`-Liste steht zusätzlich die optionale `appsettings.Local.json` im Anwendungsverzeichnis (Content-Root) bereit: Sie wird nie paketiert, übersteht Updates vollständig und überlagert die Paket-`appsettings*.json`-Werte (nicht aber User Secrets, Umgebungsvariablen oder die Kommandozeile). Als robusteste Ablage für Secrets gelten weiterhin **maschinenweite Umgebungsvariablen** (`Jwt__*`, z. B. per `setx /M` oder über die Systemumgebung des Servers), weil sie außerhalb des Anwendungsverzeichnisses liegen und unabhängig vom Merge-Mechanismus Updates überstehen.

## Produktionsinstallation (Linux-Server)

Dieser Guide beschreibt die Entwicklungseinrichtung. Für den Produktivbetrieb auf einem Linux-Server — Release-Artefakt, dedizierter Service-Account, gehärtete systemd-Unit, Firewall, wahlweise eigenständig oder hinter TLS-terminierendem Reverse-Proxy (nginx/certbot, eigene (Sub-)Domain oder Unterpfad via `PathBase`) inklusive AutoUpdate-Rechten — steht eine eigene Schritt-für-Schritt-Anleitung für Betreiber bereit: [INSTALL_Server.md](./INSTALL_Server.md).

## Geräte-Pairing

Client-Apps melden sich mit einem individuellen Geräte-Token als `X-API-Key` an. Das Token wird nicht manuell verteilt, sondern über einen Einmal-Pairing-Code eingelöst:

1. Als Administrator die Web-UI öffnen und unter `Einrichtung` die Kachel `Geräte` (`/admin/devices`) aufrufen.
2. `Pairing-Code erzeugen` klicken. Der Code wird einmalig im Klartext angezeigt und ist standardmäßig 5 Minuten gültig.
3. In der App den Code eingeben. Die App ruft `POST /api/pairing/exchange` auf und erhält daraus ein verschlüsseltes Geräte-Token (ECDH P-256 + AES-256-GCM, Details siehe [API-Vertrag](./API.md)).
4. Das Gerät erscheint in der Liste `Gekoppelte Geräte`. Über `Widerrufen` wird das Geräte-Token sofort ungültig; bereits ausgestellte Benutzer-JWTs bleiben bis zum Ablauf (12 Stunden) gültig.

Optionale Konfiguration (Defaults im Code, keine Pflichtwerte):

```bash
export Pairing__CodeLength="8"
export Pairing__CodeTtlMinutes="5"
```

| Schlüssel | Standard | Zweck |
|-----------|----------|-------|
| `Pairing:CodeLength` | `8` | Länge des Pairing-Codes (Alphabet ohne verwechselbare Zeichen `0/O/1/I/L`). |
| `Pairing:CodeTtlMinutes` | `5` | Gültigkeitsdauer eines Pairing-Codes in Minuten. |

Wiederholte Einlöse-Fehlversuche sperren die Client-IP (Schwelle: 5, geteilt mit dem Web-Login); gesperrte IPs werden unter `Einrichtung` → `Sicherheit` angezeigt und können dort entsperrt werden.

## Netzwerk-Erkennung (Discovery)

Die Server-Erkennung läuft über zwei unabhängige Kanäle: das mDNS-Advertisement (UDP 5353) und die UDP-Broadcast-Erkennung (Port 5001). Beide melden Clients, unter welcher Adresse der Server erreichbar ist.

### UDP-Broadcast-Erkennung (Port 5001)

Client-Apps senden die Textnachricht `VIDEOWEBPLAYER_DISCOVERY` als Broadcast an Port 5001; der Server antwortet mit `VIDEOWEBPLAYER_SERVER:<basis-url>` und der öffentlichen Basis-URL **vollständig inklusive Schema, Host, Port und Pfad** (z. B. `https://videos.example.com/videoplayer/`). Die gemeldete URL wird pro Anfrage in dieser Vorrangreihenfolge aufgelöst:

1. der Admin-Wert „Öffentliche Basis-URL" unter `Einrichtung` → `Allgemein` (wirkt sofort, kein Neustart nötig);
2. die Betreiberkonfiguration `Discovery:PublicBaseUrl`;
3. die automatische Ableitung aus den gebundenen Serveradressen, der Kestrel-Konfiguration, `Host:Address`/`Host:Port` und der primären LAN-IPv4 des Hosts — Loopback- (`localhost`, `127.*`, `::1`) und Wildcard-Adressen werden nie gemeldet.

Optionale Konfiguration (Default in `appsettings.json`, übersteuerbar wie üblich):

| Schlüssel | Standard | Zweck |
|-----------|----------|-------|
| `Discovery:PublicBaseUrl` | `null` | Explizite öffentliche Basis-URL für die Discovery-Antwort (absolute `http`-/`https`-URL inkl. Pfad); `null` = Admin-Wert bzw. automatische Ableitung. |
| `Host:Address` | – | Expliziter Host für die Ableitung (LAN-IP oder Hostname; Loopback-/Wildcard-Werte werden ignoriert). |
| `Host:Port` | – | Port-Fallback der Ableitung, wenn weder gebundene Adressen noch `Kestrel:Endpoints` einen Port liefern. |

**IIS `OutOfProcess` / Reverse-Proxy / TLS-Terminierung:** Die Ableitung sieht nur das interne Backend (`http`, interner Port, kein Pfad) — dort ist eine explizite URL Pflichtkonfiguration, entweder als Admin-Wert oder über `Discovery:PublicBaseUrl` (z. B. `https://<site>/videoplayer/` per `appsettings.Local.json` oder Umgebungsvariable `Discovery__PublicBaseUrl`).

### Netzwerk-Erkennung (mDNS)

Der Server kündigt sich per mDNS/DNS-SD (UDP-Port 5353) im lokalen Netzwerk selbst an, damit Client-Apps ihn ohne manuelle Adresseingabe finden. Angekündigt wird der dedizierte Diensttyp `_videowebplayer._tcp.local.` mit dem Instanznamen `VideoWebPlayer` und den TXT-Records `path=/` und `app=VideoWebPlayer`. Der angekündigte Port wird in dieser Reihenfolge ermittelt: `Mdns:Port` → tatsächlich gebundene Serveradresse → `Kestrel:Endpoints:Http:Url` → `Host:Port` → `5000`.

Das Advertisement ist zweistufig schaltbar (Konjunktion — beide Schalter müssen aktiv sein):

- `Mdns:Enabled` in der Serverkonfiguration (Betreiber-Master-Switch, Standard `true`)
- der Admin-Schalter „Server per mDNS im Netzwerk ankündigen" unter `Einrichtung` → `Allgemein` (wirkt zur Laufzeit spätestens nach ca. 60 Sekunden, kein Neustart nötig)

Optionale Konfiguration (Defaults in `appsettings.json`, übersteuerbar wie üblich):

| Schlüssel | Standard | Zweck |
|-----------|----------|-------|
| `Mdns:Enabled` | `true` | Schaltet das mDNS-Advertisement hart aus (`false`), z. B. wenn ein statischer Avahi-Dienst genutzt wird. Ein Admin kann diesen Schalter nicht überstimmen. |
| `Mdns:InstanceName` | `VideoWebPlayer` | Instanzname in der Dienstsuche (max. 63 Zeichen). |
| `Mdns:ServiceType` | `_videowebplayer._tcp.local.` | Angekündigter Diensttyp; Muster `_{label}._tcp`/`_{label}._udp`, optional mit `.local`-Suffix. |
| `Mdns:Port` | `null` | Override des angekündigten Ports (1–65535); `null` = automatische Ableitung. |

**Firewall:** UDP-Port 5353 (eingehend; Multicast-Ziel 224.0.0.251) muss offen sein, sonst schlägt das Advertisement still fehl. Der UDP-Broadcast-Listener auf Port 5001 bleibt als Fallback-Erkennung unverändert aktiv.

**IIS `OutOfProcess`:** Das Advertisement läuft im Backend-Prozess; die gebundene Adresse ist dort der interne Kestrel-Port, nicht der IIS-Site-Port. `Mdns:Port` muss deshalb auf den Site-Port gesetzt werden (z. B. per `appsettings.Local.json` oder Umgebungsvariable `Mdns__Port`).

**Parallel laufende mDNS-Daemons:** Auf einem Linux-Host mit `avahi-daemon` und statischer Dienstdatei nach [INSTALL_AVAHI.md](./INSTALL_AVAHI.md) entsteht Doppel-Advertisement — die Dienstdatei entfernen oder `Mdns:Enabled=false` setzen.

**Hinweis für Clients:** Die MAUI-App wird auf den Diensttyp `_videowebplayer._tcp.local.` umgestellt; die Umsetzung erfolgt im App-Repository. Bis dahin findet die App den Server über den UDP-Fallback (Port 5001).

## Lokale Git-Hooks aktivieren

Die Hooks blockieren direkte Commits und Pushes auf `main` und `staging`, weil diese Branches nur über Pull Requests aktualisiert werden dürfen. Der Pre-Commit-Hook blockiert außerdem mögliche GitHub-Tokens in gestagten Dateien und konfigurierten Remote-URLs. Danach prüft er lokale Markdown-Links ohne externe Netzwerkzugriffe:

```bash
dotnet run --no-restore --project tools/SecretScan/SecretScan.csproj -- --root .
dotnet run --no-restore --project tools/MarkdownLinkCheck/MarkdownLinkCheck.csproj -- --root .
git config core.hooksPath .githooks
git ls-files --stage .githooks/pre-commit
git ls-files --stage .githooks/pre-push
```

Unter Windows PowerShell:

```powershell
dotnet run --no-restore --project .\tools\SecretScan\SecretScan.csproj -- --root .
dotnet run --no-restore --project .\tools\MarkdownLinkCheck\MarkdownLinkCheck.csproj -- --root .
git config core.hooksPath .githooks
git ls-files --stage .githooks/pre-commit
git ls-files --stage .githooks/pre-push
```

Die Hooks laufen lokal vor Commits und Pushes. Sie sind versioniert, werden aber nicht automatisch durch Git aktiviert. Die Stage-Ausgabe muss jeweils mit `100755` beginnen; falls ein Linux-Arbeitsbaum `100644` zeigt, `chmod +x .githooks/pre-commit .githooks/pre-push` ausführen und die Git-Metadaten vor der Veröffentlichung erneut prüfen.

Die lokale Hook-Sperre ersetzt keine serverseitige Branch Protection auf GitHub. `main` und `staging` müssen dort zusätzlich so konfiguriert werden, dass direkte Pushes verhindert und Änderungen nur über Pull Requests gemergt werden.

## Tests

```bash
dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj
dotnet test tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj
```

API-Dokumentationsvertrag:

```bash
dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --filter ApiDocumentationContractTests
```

## Häufige Fehler

### Restore findet lokale Pakete nicht

Prüfe, ob `lib/packages/` vorhanden ist und `NuGet.config` die Quelle enthält:

```bash
dotnet nuget list source
```

### Paket `msTools.Updater` wird nicht gefunden

`msTools.Updater` wird als `PackageReference` aus der lokalen Paketquelle `lib/packages` (`NuGet.config`) bezogen. Schlägt der Restore fehl, prüfe, ob das Paket `lib/packages/msTools.Updater.*.nupkg` vorhanden ist und die Quelle `local` aktiv ist (`dotnet nuget list source`).

### Port ist belegt

Starte mit einer anderen URL:

```bash
dotnet run --project VideoWebPlayer/VideoWebPlayer.csproj --urls http://localhost:5220
```

### Health-Check liefert `401`

`GET /api/health` benötigt keine Authentifizierung. Wird `401` zurückgegeben, wurde vermutlich eine andere Route oder ein Proxy geprüft.

## Nächste Schritte

- [API-Vertrag prüfen](./API.md)
- [Secrets Management prüfen](./SECRETS_MANAGEMENT.md)
- [Veröffentlichungscheckliste abarbeiten](./PUBLICATION_CHECKLIST.md)
