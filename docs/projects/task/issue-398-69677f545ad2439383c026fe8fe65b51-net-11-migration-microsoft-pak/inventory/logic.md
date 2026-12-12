# Logik-Bestandteile mit Bezug zur Migration

Stand: HEAD `e13c1560f08c81aa684cd9118bf76c70996b24ef`.

Die Anforderung ist eine technische Migration. Fachliche Domänenmodelle, Enums und Interfaces sind davon nicht betroffen und werden hier nicht im CRUD-Sinn dokumentiert. Die Abschnitte Modelle, Enums und Interfaces entfallen. Eine Querschnitt-Analyse entfällt ebenfalls, da die Anforderung keine projektweite Konvention (URL-Aufbau, Auth-Schema, Serialisierung) ändert.

## Betroffene Logik-Bereiche (Dateireferenzen)

| Datei | Bezug zur Anforderung |
|---|---|
| `VideoWebPlayer/Data/ApplicationDbContext.cs` | EF-Core-Kontext, SQLite-Provider (siehe `ef-core-und-backup.md`) |
| `VideoWebPlayer/Data/Configurations/*.cs` (43 Dateien) | EF-Konfiguration, Indizes, Löschverhalten |
| `VideoWebPlayer/Data/AppDbFunctions.cs` | vorhanden, Inhalt nicht Teil dieser Bestandsaufnahme |
| `VideoWebPlayer/Services/Backups/VideoWebPlayerBackupData.cs` | Backup-/Restore-Datenstruktur, `OptionalRestoreTables`/`OptionalRestoreColumns` (Zeilen 23-49 und 51-127) |
| `VideoWebPlayer/Program.cs:26-29` | Serilog-Initialisierung |
| `VideoWebPlayer/Extensions/ServiceCollectionExtensions.cs:84-92` | Authentifizierung: Cookies, JwtBearer |
| `VideoWebPlayer/Extensions/ServiceCollectionExtensions.cs:162-165` | DbContext (SQLite), Identity Core |
| `VideoWebPlayer.Client/VideoWebPlayerClient.cs`, `VideoWebPlayerClient.Pairing.cs` | verwenden `Microsoft.Extensions.Configuration` und `Logging` (Abstractions) |

## Events

Die Anforderung verlangt keine Event-Änderung. Eine Suche nach abonnierten oder publizierten Events wurde nicht durchgeführt, da sie für die TFM-/Paketmigration nicht ausschlaggebend ist.

## Controller und Komponenten

`VideoWebPlayer/Controllers/*.cs` und Blazor-Komponenten in `VideoWebPlayer.Client` sind nur betroffen, falls APIs der Microsoft-11-Pakete geändert sind. Diese Bestandsaufnahme prüft das nicht.
