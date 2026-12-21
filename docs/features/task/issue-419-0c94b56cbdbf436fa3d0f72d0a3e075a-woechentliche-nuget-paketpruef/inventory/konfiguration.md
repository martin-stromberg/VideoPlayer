# Konfiguration: NuGet, SDK, Zielframework

## `NuGet.config` (Projektwurzel)

```xml
<packageSources>
  <clear />
  <add key="nuget" value="https://api.nuget.org/v3/index.json" />
  <add key="local" value="lib/packages" />
</packageSources>
```

Zwei Paketquellen: nuget.org und der lokale Feed `lib/packages` (relativer Pfad). `<clear />` entfernt geerbte Quellen.

## Inhalt von `lib/packages`

| Datei | Paket | Version |
|-------|-------|---------|
| `msTools.Backup.1.1.0-RC.4.nupkg` | `msTools.Backup` | 1.1.0-RC.4 |
| `msTools.Updater.1.0.0-rc.1.nupkg` | `msTools.Updater` | 1.0.0-rc.1 |

Beide internen Pakete existieren nur in diesem lokalen Feed (Pre-release-Stände). Laut Anforderung/AGENTS.md unterliegen sie einem internen Freigabeprozess und sind vom wöchentlichen Update-Zyklus ausgeschlossen.

## `global.json`

```json
{
  "sdk": {
    "version": "11.0.101",
    "rollForward": "latestFeature",
    "allowPrerelease": false
  }
}
```

Lokal installiert/verwendet: .NET SDK `11.0.101` (`dotnet --version` = 11.0.101). CI verwendet `dotnet-version: 11.0.x` (actions/setup-dotnet@v6).

## Zielframework

Alle sechs Projekte der `VideoPlayer.sln`: `net11.0` (`<TargetFramework>net11.0</TargetFramework>`). Die .NET-11-Migration (Issue #398) ist auf `staging` abgeschlossen; `staging` hat sich seit dem Vorzyklus nicht grundlegend geändert — der aktuelle Branch ist exakt auf dem Stand von `origin/staging` (Commit `35a6fd66`, „Wöchentliche NuGet-Paketprüfung 2026-W51 (#416)", Merge des Vorzyklus-PRs).

## EF-Migrationsbestand

`VideoWebPlayer/Migrations`: letzte Migrationen `20261028185914_AddProgramRuleValidity`, `20261108204836_AddSetupTvSenderOnAir` plus `ApplicationDbContextModelSnapshot.cs`. Die AGENTS.md-Regel zu Snapshot-Konflikten bei parallelen Migrationen ist relevant, falls Paketupdates EF-Verhaltensänderungen mit sich brächten (im Vorzyklus keine Migrationsänderung nötig).

## Backup-/Restore-Regelwerk

`VideoWebPlayer/Services/Backups/VideoWebPlayerBackupData.cs` enthält `OptionalRestoreTables` (Zeile 23), `OptionalRestoreColumns` (Zeile 51) sowie Default-Wert-Arrays (`OptionalRestoreBoolDefaults` u. a.). AGENTS.md verlangt: neue Tabellen/Spalten müssen dort samt Regressionstest (Alt-Backup ohne sie wiederherstellen) und EF-Migration stehen — für eine reine Paketprüfung ohne Modelländerung normalerweise nicht auslösend.
