# Entwicklungsschritte – Projekt .NET-11-Migration (Microsoft-Paketwelle 10.0.15 -> 11.0.0, TFM net11.0)

Branch: `task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak`

| # | Titel | Abhängigkeiten | Branch | Status |
|---|-------|-----------------|--------|--------|
| 1 | Build-Umgebung auf das .NET-11-SDK festlegen | Keine | `task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-1-sdk-festlegen` | Fertig |
| 2 | Zielframework und Microsoft-Pakete auf .NET 11 umstellen | 1 | `task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-2-tfm-und-pakete` | Fertig |
| 3 | Logging auf der 11er-Linie absichern | 2 | `task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-3-logging` | Fertig |
| 4 | Datenbankverhalten und Backup-Wiederherstellung unter EF Core 11 verifizieren | 2 | `task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-4-ef-core-backup` | Fertig |
| 5 | Anmeldung, Berechtigungen und Oberfläche auf Breaking Changes prüfen | 2 | `task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-5-breaking-changes` | Fertig |
| 6 | Auslieferung und Auto-Update unter .NET 11 verifizieren | 2, 3, 4, 5 | `task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-6-auslieferung` | In Arbeit |
