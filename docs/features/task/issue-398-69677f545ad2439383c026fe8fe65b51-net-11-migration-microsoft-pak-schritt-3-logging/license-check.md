# Lizenzprüfung der Abhängigkeiten

## Ergebnis

**Status:** Keine Unstimmigkeiten

## Projektlizenz und Vertriebsmodell

- Projektlizenz: PolyForm Noncommercial License 1.0.0 (Quelle: `LICENSE`; zusätzlich in `README.md` im Abschnitt „Lizenz" beschrieben)
- Vertriebsmodell: Open-Source-Release / Weitergabe des Quellcodes und vorgefertigter, selbstgehosteter Binärpakete zu nichtkommerziellen Zwecken (Quelle: `README.md`, `LICENSE`, `.github/workflows/release.yml` sowie `docs/RELEASE_NOTES.md` — der Release-Workflow erzeugt und veröffentlicht Versionsartefakte für Windows und Linux). Es handelt sich nicht um ein kommerzielles SaaS-Angebot des Rechteinhabers.

## Abhängigkeiten

Ermittelte Ökosysteme im Repository: NuGet (`*.csproj`) und npm (`package.json`/`package-lock.json`, ausschließlich Dev-Werkzeuge für `semantic-release`). Python-, Go-, Rust- und Java-Manifeste wurden außerhalb generierter Build-Ausgaben nicht gefunden. Die npm-Manifeste sind gegenüber dem Basisbranch unverändert; der einzige fachlich relevante Manifest-Unterschied dieses Schritts ist `VideoWebPlayer/VideoWebPlayer.csproj` mit den Serilog-Versionsanhebungen.

Hinweis zur Prüfgrundlage: Die Umsetzung liegt derzeit als uncommitteter Arbeitsstand vor. Der Vergleich wurde deshalb zusätzlich zum Merge-base-Diff direkt gegen den Basisbranch beziehungsweise `HEAD` am Arbeitsbaum geprüft. Ergebnis in beiden Fällen: `Serilog.AspNetCore` 10.0.0 → 11.0.1, `Serilog.Settings.Configuration` 10.0.1 → 11.0.1 und `Serilog.Sinks.Console` 6.1.1 → 6.1.2; `Serilog.Sinks.File` bleibt 7.0.0.

Die Lizenzangaben der Serilog-Pakete wurden direkt aus den jeweiligen `.nuspec`-Dateien im lokalen NuGet-Cache unter `%USERPROFILE%\.nuget\packages` gelesen. Der transitive NuGet-Graph wurde mit `dotnet list VideoWebPlayer/VideoWebPlayer.csproj package --include-transitive` ermittelt; die Wiederherstellung war aktuell.

| Paket | Version | Neu/geändert in diesem Branch | Lizenz | Kategorie | Bewertung |
|-------|---------|-------------------------------|--------|-----------|-----------|
| Serilog.AspNetCore | 11.0.1 (vorher 10.0.0) | Ja, direkt | Apache-2.0 (`<license type="expression">Apache-2.0</license>`) | Permissiv | Unauffällig — erlaubt Nutzung, Modifikation und Weitergabe auch in einem unter PolyForm Noncommercial weitergegebenen Gesamtprodukt; keine Copyleft- oder SaaS-Auslöser. |
| Serilog.Settings.Configuration | 11.0.1 (vorher 10.0.1) | Ja, direkt | Apache-2.0 (`<license type="expression">Apache-2.0</license>`) | Permissiv | Unauffällig — keine Beschränkung, die der nichtkommerziellen Weitergabe des Projekts widerspräche. |
| Serilog.Sinks.Console | 6.1.2 (vorher 6.1.1) | Ja, direkt | Apache-2.0 (`<license type="expression">Apache-2.0</license>`) | Permissiv | Unauffällig — kleinste von `Serilog.AspNetCore 11.0.1` geforderte kohärente Version, lizenzseitig unverändert permissiv. |
| Serilog.Sinks.File | 7.0.0 (unverändert) | Nein | Apache-2.0 (`<license type="expression">Apache-2.0</license>`) | Permissiv | Unauffällig — unveränderte Untergrenze der 11er-Serilog-Kombination; keine neue Lizenzbedingung. |
| Serilog | 4.4.2 | Ja, transitiv | Apache-2.0 (`<license type="expression">Apache-2.0</license>`) | Permissiv | Unauffällig — transitive Kernbibliothek der geprüften Serilog-Kombination. |
| Serilog.Extensions.Hosting | 11.0.1 | Ja, transitiv | Apache-2.0 (`<license type="expression">Apache-2.0</license>`) | Permissiv | Unauffällig. |
| Serilog.Extensions.Logging | 11.0.1 | Ja, transitiv | Apache-2.0 (`<license type="expression">Apache-2.0</license>`) | Permissiv | Unauffällig. |
| Serilog.Formatting.Compact | 3.1.0 | Ja, transitiv | Apache-2.0 (`<license type="expression">Apache-2.0</license>`) | Permissiv | Unauffällig. |
| Serilog.Sinks.Debug | 3.0.1 | Ja, transitiv | Apache-2.0 (`<license type="expression">Apache-2.0</license>`) | Permissiv | Unauffällig. |

Kontrollierte übrige Abhängigkeiten:

- Der vollständige aufgelöste NuGet-Bestand aller sechs Projekt-Assets umfasst 152 eindeutige Paket-/Versionskombinationen. Die maschinellen Nuspec-Auswertungen ergaben 122 MIT-, 24 Apache-2.0- und 1 BSD-3-Clause-Paket sowie `msTools.Backup 1.1.0-RC.4` mit mitgelieferter PolyForm-Noncommercial-1.0.0-Datei und `SQLite 3.53.4`/`SQLitePCLRaw.lib.e_sqlite3 3.53.3` mit mitgelieferter Public-Domain-Lizenzdatei. `Common.Logging 3.4.1` und `Common.Logging.Core 3.4.1` enthalten keine maschinenlesbare Nuspec-Lizenz und keine mitgelieferte Lizenzdatei; das im Nuspec verlinkte Projekt und dessen Repository weisen die Versionen jedoch als Apache-2.0 aus. Es wurden keine GPL-, AGPL- oder kommerziell restriktiven Lizenzen gefunden.
- Die unveränderten direkten Produktivpakete sind damit lizenzseitig permissiv oder projektdeckungsgleich: Microsoft-/IdentityModel-Pakete, `Makaretu.Dns.Multicast.New`, `Nito.AsyncEx`, `QRCoder`, `SharpCompress`, `SkiaSharp`, `SSH.NET` und `msTools.Updater` überwiegend MIT; `SQLitePCLRaw`-Pakete Apache-2.0 beziehungsweise SQLite Public Domain; `msTools.Backup` exakt dieselbe Noncommercial-Lizenz wie dieses Projekt. Testpakete wie xunit sind Apache-2.0, Moq BSD-3-Clause, bunit/Microsoft-Testpakete MIT; sie werden nicht als Produktbestandteil vertrieben.
- Die unveränderten direkten npm-Dev-Abhängigkeiten sind `semantic-release` und drei `@semantic-release/*`-Pakete (jeweils MIT) sowie `conventional-changelog-conventionalcommits` (ISC). Der npm-Lock enthält 454 Paketeinträge; 453 Einträge tragen bereits im Lock eine Lizenz. Dabei dominieren MIT, ISC, Apache-2.0, BSD-2/3-Clause, BlueOak-1.0.0, CC0-1.0/CC-BY-3.0 für SPDX-Daten sowie einzelne Artistic-2.0-/Python-2.0-Komponenten der npm-Werkzeugkette. `qrcode-terminal 0.12.0` hat im Lock kein Lizenzfeld, enthält aber upstream eine Apache-2.0-`LICENSE`. Kein npm-Paket steht unter GPL/AGPL. Sämtliche npm-Pakete sind reine Release-/Entwicklungswerkzeuge und werden nicht mit der Anwendung ausgeliefert.

## Unstimmigkeiten

Entfällt — Status „Keine Unstimmigkeiten".

## Einschränkungen der Prüfung

- Die Prüfung bewertet Paketlizenzen anhand von Paketmetadaten, mitgelieferten Lizenzdateien und — nur bei fehlender maschinenlesbarer Angabe — den im Paket verlinkten Projektquellen. Sie ersetzt keine juristische Prüfung.
- `Common.Logging`/`Common.Logging.Core` und `qrcode-terminal` besitzen ältere Paketformate ohne vollständige maschinenlesbare Lizenzmetadaten; ihre Apache-2.0-Einstufung beruht auf den verlinkten Upstream-Projekten beziehungsweise der upstream mitgelieferten Lizenzdatei, nicht allein auf dem Nuspec/Lockfile.
- Das optional separate FFmpeg/ffprobe-Binary ist kein NuGet-/npm-Paket dieses Repositorys und wird nicht mitgeliefert; es war daher nicht Gegenstand dieser Paketlizenzprüfung.
