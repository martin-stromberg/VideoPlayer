# Datenmodell und Optionen

## `MdnsAdvertisement`

Datei: `VideoWebPlayer/Services/MdnsAdvertisement.cs`; internes unveränderliches Record, Ausgabe von `MdnsServiceProfileBuilder.Build`, Eingabe des Workers vor Paketübergabe.

| Eigenschaft | Typ | Zweck |
|-------------|-----|-------|
| `InstanceName` | `required string` | Anzeigename in DNS-SD |
| `ServiceType` | `required string` | Konfigurierter Diensttyp einschließlich optionalem `.local.` |
| `Port` | `required int` | Aufgelöster Dienstport |
| `HostName` | `required string` | `Dns.GetHostName()`; `.local` wird erst im Worker ergänzt |
| `TxtRecords` | `required IReadOnlyDictionary<string,string>` | `path=/`, `app=VideoWebPlayer` |

## `MdnsOptions`

Datei: `VideoWebPlayer/Configuration/MdnsOptions.cs`; Binding der Sektion `Mdns`.

| Eigenschaft | Typ | Zweck / Standard |
|-------------|-----|------------------|
| `Enabled` | `bool` | Betreiber-Masterschalter, `true` |
| `InstanceName` | `string` | `VideoWebPlayer` |
| `ServiceType` | `string` | `_videowebplayer._tcp.local.` |
| `Port` | `int?` | Explizite Portübersteuerung, `null` |

## `Setup` und `GeneralSettingsUpdate`

Dateien: `VideoWebPlayer/Data/Setup.cs`, `VideoWebPlayer/Services/ProgramSettingsService.cs`. Von den übrigen Setup-Feldern sind nur folgende für diese Aufnahme relevant:

| Eigenschaft | Typ | Zweck / Standard |
|-------------|-----|------------------|
| `Setup.MdnsAdvertisementEnabled` | `bool` | Persistierter Admin-Schalter, `true` |
| `GeneralSettingsUpdate.MdnsAdvertisementEnabled` | `bool` | Bestandteil des gemeinsamen Speichervorgangs der allgemeinen Einstellungen |
| `Setup.DiscoveryPublicBaseUrl` | `string?` | Unabhängiger öffentlicher URL-Override für UDP-Broadcast |

Die vorhandene Migration `VideoWebPlayer/Migrations/20261004173814_AddSetupMdnsAdvertisementEnabled.cs` legt die boolesche Spalte mit Standard `true` an. `VideoWebPlayer/Services/Backups/VideoWebPlayerBackupData.cs` führt sie in `OptionalRestoreColumns` und setzt sie für Alt-Backups auf `true`. Der vorhandene Regressionstest ist in der Baseline enthalten. Keine Schemaänderung wurde vorgenommen.
