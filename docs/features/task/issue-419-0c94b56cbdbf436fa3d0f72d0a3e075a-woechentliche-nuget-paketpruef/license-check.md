# Lizenzprüfung der Abhängigkeiten

## Ergebnis

**Status:** Keine Unstimmigkeiten

## Projektlizenz und Vertriebsmodell

- Projektlizenz: PolyForm Noncommercial License 1.0.0 (Quelle: `LICENSE` im Repo-Root, eingebunden über `<PackageLicenseFile>LICENSE</PackageLicenseFile>` in `VideoWebPlayer/VideoWebPlayer.csproj`)
- Vertriebsmodell: Weitergabe als Open-Source-Release für nichtkommerzielle Nutzung (ableitbar aus der gewählten PolyForm-Noncommercial-Lizenz; die Software wird als selbst gehosteter Dienst/Anwendung verteilt)

## Abhängigkeiten

Geprüft wurde die einzige Abhängigkeitsänderung des Branches gegenüber `origin/staging`
(`git diff origin/staging..HEAD -- VideoWebPlayer/VideoWebPlayer.csproj`): das Versionsupdate von
`Serilog.Sinks.File` 7.0.0 → 8.0.0. Da es sich um ein reines Versionsupdate eines bereits im Projekt
genutzten Pakets handelt (keine neuen Pakete), wurde die Lizenz beider Versionen vergleichend geprüft.

| Paket | Version | Neu/geändert in diesem Branch | Lizenz | Kategorie | Bewertung |
|-------|---------|-------------------------------|--------|-----------|-----------|
| Serilog.Sinks.File | 8.0.0 | Ja (Version 7.0.0 → 8.0.0) | Apache-2.0 | Permissiv | Unauffällig |

### Belege (abgerufen am 2026-12-21)

NuGet-Registration (Paketmetadaten, `licenseExpression` je Version):

- Version 7.0.0: `licenseExpression: Apache-2.0`, Projekt-URL `https://github.com/serilog/serilog-sinks-file`
- Version 8.0.0: `licenseExpression: Apache-2.0`, Projekt-URL `https://github.com/serilog/serilog/tree/main/src/Serilog.Sinks.File`
- Quelle: `https://api.nuget.org/v3/registration5-gz-semver2/serilog.sinks.file/index.json`
  bzw. `https://www.nuget.org/packages/Serilog.Sinks.File/8.0.0/license`

Umzug ins serilog-Monorepo: Mit Version 8.0.0 verweist die Projekt-URL nicht mehr auf das Einzelrepository
`serilog/serilog-sinks-file`, sondern auf das Monorepo `serilog/serilog` (Pfad `src/Serilog.Sinks.File`).
Die Lizenzdateien beider Repositories wurden geprüft:

- `https://raw.githubusercontent.com/serilog/serilog/main/LICENSE` — Apache License, Version 2.0
- `https://raw.githubusercontent.com/serilog/serilog-sinks-file/dev/LICENSE` — Apache License, Version 2.0

Der Umzug ins Monorepo hat die Lizenz **nicht** geändert: Beide Repositories stehen unter Apache-2.0,
und die NuGet-Metadaten deklarieren für beide Paketversionen denselben Lizenzausdruck `Apache-2.0`.

### Bewertung

Apache-2.0 ist eine permissive Lizenz und mit dem Vertriebsmodell des Projekts vereinbar — auch mit der
nichtkommerziellen Einschränkung der Projektlizenz (PolyForm Noncommercial 1.0.0), da Apache-2.0 die
Weitergabe und Nutzung als Teil eines größeren Werks ohne Copyleft-Anforderungen gestattet und keine
kommerzielle Nutzung des Pakets selbst erfordert. Es gibt kein starkes oder Netzwerk-Copyleft, keine
proprietären Einschränkungen. Gegenüber Version 7.0.0 hat sich weder die Lizenz noch deren Kategorie
geändert.

## Einschränkungen der Prüfung

- Geprüft wurde nur die in diesem Branch geänderte Abhängigkeit (`Serilog.Sinks.File` 7.0.0 → 8.0.0).
  Die übrigen, unveränderten Abhängigkeiten wurden nicht erneut vollständig geprüft; sie sind seit
  langem unverändert im Projekt und waren nicht Gegenstand dieser Wartungsaufgabe.
- Transitive Abhängigkeiten von `Serilog.Sinks.File` 8.0.0 (insbesondere `Serilog` selbst) sind
  unverändert ebenfalls Apache-2.0-lizenziertes Serilog-Ökosystem; eine erneute vollständige transitive
  Lizenzaufstellung erfolgte nicht, da sich die Paketmenge nicht geändert hat.
