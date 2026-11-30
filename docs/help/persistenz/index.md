# Persistenz

Technische Konventionen der Datenspeicherung der VideoWebPlayer-Anwendung. Aktuell
dokumentiert: die zentrale UTC-Konvention für `DateTime`-Spalten — alle persistierten
UTC-Zeitstempel materialisieren beim Lesen mit `DateTimeKind.Utc`, Datumsfelder ohne
UTC-Semantik sind per Opt-out ausgenommen.

## Inhalt

- [Technischer Ablauf: UTC-Konvention für DateTime-Spalten](ablauf-technisch.md)
