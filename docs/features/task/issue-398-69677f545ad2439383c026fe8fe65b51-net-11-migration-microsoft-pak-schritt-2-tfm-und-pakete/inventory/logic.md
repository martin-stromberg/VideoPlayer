# Logik und Start

## Datenbank-Migration beim Start

Datei: `VideoWebPlayer/Extensions/WebApplicationExtensions.cs`

Klasse `WebApplicationExtensions` (statisch):

| Methode | Sichtbarkeit | Kurzbeschreibung |
|---------|-------------|------------------|
| `MigrateDatabase(this WebApplication app)` | public | Erstellt einen Scope, löst `ApplicationDbContext` auf und ruft `db.Database.Migrate()` auf. Wendet ausstehende Migrationen an. Gibt die App zurück. |
| `UseVideoWebPlayer(this WebApplication app)` | public | Konfiguriert Middleware und Endpunkte. |

Der Aufruf von `MigrateDatabase` ist die einzige Migrationsstelle im Produktivcode (Suche in `VideoWebPlayer` ohne `Migrations/`: nur `db.Database.Migrate()` in `WebApplicationExtensions.cs`). Die Anforderung verlangt dieses Verhalten unverändert; eine Abbruchbedingung bei ausstehenden Modelländerungen ist im Code nicht vorhanden.

## Backup-Lese- und Schreiblogik

Datei: `VideoWebPlayer/Services/Backups/VideoWebPlayerBackupData.cs`

| Methode | Sichtbarkeit | Kurzbeschreibung |
|---------|-------------|------------------|
| `WriteToAsync(Stream, CancellationToken)` | public | Schreibt alle Tabellen als JSON-Payload. |
| `ReadFromAsync(Stream, CancellationToken)` | public | Liest das Backup, validiert es (`ValidatePayloadAsync`), mappt Benutzer-IDs und stellt die Tabellen wieder her. Fehlende optionale Tabellen/Spalten werden über die `OptionalRestore*`-Mengen und Standardwerte ergänzt (siehe [models.md](models.md)). |
| `ValidatePayloadAsync(...)` | private | Prüft das Payload vor dem Restore. |
| `CreateRestoreUserIdMapAsync(...)`, `ApplyRestoreUserIdMap(...)` | private | Benutzer-ID-Zuordnung beim Restore. |
| `EnsureAdminAccountAsync(...)` | private | Stellt sicher, dass nach dem Restore ein Admin-Konto existiert. |
| `DeleteConflictingUsersAsync(...)` | private | Entfernt kollidierende Benutzer vor dem Einspielen. |

Abhängigkeiten laut Konstruktor: `ApplicationDbContext` (EF Core, SQLite über `Microsoft.EntityFrameworkCore.Sqlite`), `IWebHostEnvironment`, `ILogger<VideoWebPlayerBackupData>`, optional `VideoWebPlayerBackupDataFactory`.

## Nicht in dieser Datei

- Keine Logik mit Event-Abonnement oder -Veröffentlichung wurde im Zusammenhang mit der Anforderung gefunden; die Anforderung betrifft Build und Pakete.
- Veraltete APIs sind nicht bekannt; sie werden erst durch den Build mit `net11.0` ermittelt (Anforderung, Abschnitt „Stellen mit veralteten oder geänderten APIs“).
