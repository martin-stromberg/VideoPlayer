# Logik und Integrationsoberfläche

## `MdnsAdvertiserWorker`

Datei: `VideoWebPlayer/Services/MdnsAdvertiserWorker.cs`; `BackgroundService`, registriert durch `ServiceCollectionExtensions.AddVideoWebPlayerServices` außerhalb der Umgebung `Testing`.

| Methode | Sichtbarkeit | Bestehendes Verhalten |
|---------|--------------|-----------------------|
| Konstruktor | public | `IOptions<MdnsOptions>`, Konfiguration, Server, Host-Lifetime, ScopeFactory, Logger |
| `IsAdvertisementEnabled` | internal static | Exakte Konjunktion beider Schalter |
| `ExecuteAsync` | protected override | Wartet auf Betriebsbereitschaft; bei Betreiber-Aus sofortiger Exit; sonst DB-Lesung und 60-s-Schleife |
| `StopAsync` | public override | Stoppt Schleife, nimmt aktives Profil zurück, disposed `ServiceDiscovery` |
| `WaitForApplicationStartedAsync` | private | Abbruchfähiges Warten mittels `ApplicationStarted.Register` |
| `RefreshAdminSwitchAsync` | private | Eigener DI-Scope; `ProgramSettingsService.GetMdnsAdvertisementEnabledAsync`; initial `false`, bei Lesefehler vorheriger Wert |
| `TryAdvertise` | private | Profil bauen, `ServiceDiscovery` bei Bedarf erzeugen, `ServiceProfile` erstellen, TXT ergänzen, `Advertise` und `Announce`, Status setzen |
| `TryUnadvertise` | private | `Unadvertise`; im finally Profil löschen und Status zurücksetzen |
| `ToServiceName` | private static | Whitespace, Endpunkt und abschließendes `.local` entfernen, weil das Paket die Domain selbst ergänzt |

Direkt genutzte Pakettypen/-member: `ServiceDiscovery()` / `Advertise(ServiceProfile)` / `Announce(ServiceProfile)` / `Unadvertise(ServiceProfile)` / `Dispose()`, `ServiceProfile(DomainName,DomainName,ushort)`, `HostName`, `AddProperty`, `DomainName(string)`. Hostname wird zu `{Dns.GetHostName()}.local`. Der Worker registriert keine Paket-Events, setzt keine IPv4-/IPv6-Optionen und wählt keine Interfaces aus. Passende Queries beantwortet die Bibliothek hinter `Advertise`; die Anwendung hat hierfür keinen eigenen Handler. Die tatsächliche Paketwirkung ist durch Lesen des Workers allein nicht nachgewiesen.

Fehler werden als Warning protokolliert, ohne die Anwendung zu beenden. Ein fehlgeschlagener Advertise-Versuch lässt `_advertised` false und wird beim nächsten Intervall erneut versucht. Ein erfolgreicher bisheriger Admin-Wert bleibt bei späteren DB-Lesefehlern erhalten. Der Betreiberwert stammt aus statischem `IOptions`, nicht `IOptionsMonitor`; nur der Admin-Schalter wird dynamisch neu gelesen. Es werden keine fachlichen Events publiziert.

## `MdnsServiceProfileBuilder`

Datei: `VideoWebPlayer/Services/MdnsServiceProfileBuilder.cs`.

| Methode | Sichtbarkeit | Bestehendes Verhalten |
|---------|--------------|-----------------------|
| `Build` | public static (interne Klasse) | Erstellt `MdnsAdvertisement` ohne Netzwerkzugriff; Maschinenname über `Dns.GetHostName()` |
| `ResolvePort` | private static | `Mdns:Port` 1–65535 → erste brauchbare gebundene Adresse → `Kestrel:Endpoints:Http:Url` → `Host:Port` → `DefaultPort=5000` |
| `TryGetPort` | private static | Akzeptiert HTTP/HTTPS; normalisiert Kestrel-Wildcards `*`/`+`; ungültige Werte liefern null |

## `MdnsOptionsValidator`

Datei: `VideoWebPlayer/Configuration/MdnsOptionsValidator.cs`. Implementiert vorhandenes Framework-Interface `IValidateOptions<MdnsOptions>` mit `Validate(string? name, MdnsOptions options): ValidateOptionsResult`. Prüft Port 1–65535, Diensttyp mit kleinem alphanumerischem 1–15-Zeichen-Label und inneren Bindestrichen, `_tcp`/`_udp` und optional `.local`/`.local.`. Bei aktivierter Option muss der Instanzname nichtleer und höchstens 63 Zeichen lang sein. Binding und `ValidateOnStart` stehen in `ServiceCollectionExtensions`; kein neues Projektinterface.

## Persistenz und Admin-Seite

`ProgramSettingsService.GetOrCreateSetupAsync` liest die erste Setup-Zeile oder erstellt sie; parallele Anlage wird über den vorhandenen Unique-Index behandelt. `GetMdnsAdvertisementEnabledAsync` liest den Wert, `UpdateMdnsAdvertisementEnabledAsync(bool, CancellationToken)` persistiert ihn. `UpdateGeneralSettingsAsync(GeneralSettingsUpdate, CancellationToken)` speichert ihn zusammen mit den anderen allgemeinen Feldern nach vorgelagerter URL-Validierung.

Datei: `VideoWebPlayer/Components/Pages/Admin/ProgramSettings.razor`. `OnInitializedAsync` liest den Admin-Claim und lädt erst für Administratoren Setup/Model. `OnParametersSetAsync` bewertet den Claim erneut. `SaveAsync` schreibt das serverseitige InteractiveServer-Model über den Service. Der Schalter `#mdnsAdvertisementEnabled` und der bestehende Hinweis nennen die Konjunktion und ca. 60 Sekunden. Der Service selbst hat keinen Benutzerparameter und keine eigene Autorisierungsprüfung; in dieser Aufnahme wurde keine neue Aussage über seine Sicherheit abgeleitet und kein Verhalten geändert.

## Getrennter UDP-Discovery-Kanal

`VideoWebPlayer/Program.cs` startet außerhalb `Testing` einen `UdpDiscoveryListener` auf 5001 unabhängig von mDNS-Schaltern. `Start()` startet höchstens eine Runde; `Stop()` bricht ab und wartet begrenzt; `ListenAsync` bindet standardmäßig alle IPv4-Interfaces, akzeptiert exakt `VIDEOWEBPLAYER_DISCOVERY` und sendet `VIDEOWEBPLAYER_SERVER:<basis-url>` an den Absender. Die Antwort entsteht je Anfrage über `DiscoveryBaseUrlResolver.ResolveAsync`. Netzwerkgrenzen und URL-Fallback sind dokumentiert, aber keine Ausweichlogik im mDNS-Worker selbst.
