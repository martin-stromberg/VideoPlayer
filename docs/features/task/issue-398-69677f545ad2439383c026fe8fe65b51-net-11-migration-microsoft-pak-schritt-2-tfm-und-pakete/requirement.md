# Übersetzte Anforderung: Umstellung auf .NET 11 und Anhebung der Microsoft-Paketlinie (Schritt 2)

## Fachliche Zusammenfassung

Alle sechs Projekte der Solution (Webanwendung `VideoWebPlayer`, Client-Bibliothek `VideoWebPlayer.Client`, Testprojekt `VideoWebPlayer.Tests`, Linkprüfer `tools/MarkdownLinkCheck`, dessen Testprojekt `tools/MarkdownLinkCheck.Tests` und Secret-Scanner `tools/SecretScan`) wechseln das Zielframework von `net10.0` auf `net11.0`. Im selben Schritt werden die 13 direkt referenzierten Microsoft-Pakete einheitlich auf die neueste stabile 11.0.x-Version angehoben, und alle übrigen direkten Abhängigkeiten werden auf Verträglichkeit mit .NET 11 geprüft und bei Bedarf aktualisiert. Die Änderung umfasst zusätzlich Build-Anpassungen aus Veraltungs- und Analysatorwarnungen, eine Prüfung des EF-Core-Modells (inkl. Identity-Schema) gegen die letzte Migration mit gegebenenfalls neuer Migration samt Backup-Eintrag, sowie die Anpassung der CI-Pipelines, README, Badge und Release Notes.

## Fachlicher Scope

- **Verarbeitungseinheit:** Die Solution als Ganzes (sechs Projekte) und ihre direkten Paketabhängigkeiten im Zustand Zielframework `net10.0` mit Paketlinie `10.0.x`.
- **Auslösende Ereignisse:** Ausführung des Schritts durch Entwicklung (manuell, lokal); keine Nutzeraktion und kein Laufzeit-Trigger. Die CI-Läufe werden durch Schritt-Branches nicht ausgelöst und sind nicht Teil der Abnahme.
- **Erwartete Wirkung:**
  - Die Solution baut in Debug und Release fehlerfrei gegen `net11.0`.
  - Die volle Testsuite (einschließlich Oberflächentests, Linkprüfer-Tests, Secret-Scanner-Lauf) ist grün.
  - Die Anwendung startet mit dem neuen Stand und wendet ausstehende Migrationen fehlerfrei an.
  - CI-Befehlsfolgen und Publish-Befehle laufen lokal fehlerfrei.
  - Für Anwender sichtbar ist nur die Laufzeitangabe (README, Badge, Release Notes). Das fachliche Verhalten bleibt unverändert.
- **Umgang mit fehlenden Objekte:**
  - Neue Migration (falls der Modellvergleich eine Schemaänderung zeigt): erzeugen, mit Eintrag in `VideoWebPlayerBackupData` (`OptionalRestoreTables` bzw. `OptionalRestoreColumns`) als optional wiederherstellbar und Regressionstest gegen echtes SQLite.
  - Kein Schema-Unterschied: keine Migration; die Begründung wird dokumentiert.
  - Ausstehende Migrationen beim Anwendungsstart: anwenden (bestehendes Verhalten, keine Änderung).
  - Msbuild-Artefakte, Browser-Installationsausgabe für Oberflächentests: werden durch die CI-Schritte auf den neuen Ausgabepfad umgestellt, nicht manuell angelegt.
- **Scope-Ausschlüsse:**
  - Serilog (`Serilog.AspNetCore`, `Serilog.Settings.Configuration`, `Serilog.Sinks.Console`, `Serilog.Sinks.File`) wird nicht angehoben, außer ein Build ist ohne Anhebung nicht möglich.
  - Keine Erweiterung der Ausnahmeliste der statischen Analyse; Warnungen werden nicht pauschal unterdrückt.
  - Keine Läufe der CI auf Linux-Runnern als Teil der Abnahme; diese folgen erst mit dem PR des fertigen Projekt-Branches nach `staging`.
  - Keine fachlichen Verhaltensänderungen; Migrationsanpassungen beschränken sich auf API-Ersatz laut offiziellem Leitfaden.
  - Keine Deaktivierung oder Abschwächung von Tests, insbesondere nicht der drei bekannt instabilen Tests (Off-Air-Bild bei Live-TV, Live-TV-Clipblock-Zeile, Sendeplan-Clipfüllblock).
  - Keine Abnahme auf Linux-Umgebung (lokal nicht verfügbar).

## Betroffene Klassen und Komponenten

**Projektdateien (Zielframework und Paketversionen):**
- `VideoWebPlayer/VideoWebPlayer.csproj` (`net10.0` zu `net11.0`; Microsoft-Pakete, `System.IdentityModel.Tokens.Jwt`, `msTools.Backup`, `msTools.Updater`, `SQLitePCLRaw.lib.e_sqlite3`, `SkiaSharp`, `SkiaSharp.NativeAssets.Linux.NoDependencies`, `SSH.NET`, `SharpCompress`, `QRCoder`, `Makaretu.Dns.Multicast.New`, `Nito.AsyncEx`, `Microsoft.Bcl.Cryptography`)
- `VideoWebPlayer.Client/VideoWebPlayer.Client.csproj` (`net11.0`; `Microsoft.Extensions.Logging.Abstractions`, `Microsoft.Extensions.Http`, `Microsoft.Extensions.Configuration.Abstractions`)
- `VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` (`net11.0`; `bunit`, `Microsoft.Playwright`, `xunit.v3`, `xunit.runner.visualstudio`, `Microsoft.NET.Test.Sdk`, `Moq`, `coverlet.collector`, `Microsoft.Extensions.Validation`, `Microsoft.AspNetCore.Mvc.Testing`, `Microsoft.EntityFrameworkCore.InMemory`, `Microsoft.EntityFrameworkCore.Sqlite`, `Microsoft.Extensions.Logging.Abstractions`, `msTools.Updater`, `SQLitePCLRaw.lib.e_sqlite3`)
- `tools/MarkdownLinkCheck/MarkdownLinkCheck.csproj` (`net11.0`)
- `tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj` (`net11.0`; `Microsoft.NET.Test.Sdk`, `xunit.v3`, `xunit.runner.visualstudio`)
- `tools/SecretScan/SecretScan.csproj` (`net11.0`)
- `global.json` (SDK `11.0.101` bereits gepinnt, unverändert prüfen)

**Datenmodell und Migration:**
- `VideoWebPlayer` EF-Kontext und Identity-Schema (Modellvergleich gegen letzte Migration)
- `ApplicationDbContextModelSnapshot.cs` (nur bei neuer Migration)
- Neue EF-Migration (nur falls Schemaänderung erkannt)
- `VideoWebPlayerBackupData` (`OptionalRestoreTables` bzw. `OptionalRestoreColumns`, nur bei neuen Tabellen/Spalten)

**Logik und Start:**
- Anwendungsstart (Migrationsanwendung, Abbruch bei ausstehenden Modelländerungen) in `VideoWebPlayer`
- Stellen mit veralteten oder geänderten APIs (werden durch Build-Fehler und Analysatorwarnungen ermittelt, derzeit nicht bekannt)

**Tests:**
- Oberflächentests (Playwright, bunit)
- Tests des Linkprüfers (`MarkdownLinkCheck.Tests`)
- Regressionstest für Alt-Backup gegen echtes SQLite (nur bei neuer Migration)
- Tests zu Unique-Indizes, Fremdschlüsseln und Löschverhalten gegen SQLite (falls betroffen)

**CI und Dokumentation:**
- CI-Workflows (Browserinstallation auf neuen Ausgabepfad, Entfernung der .NET-10-Laufzeit, Abdeckungsbericht nur mit .NET 11)
- `README.md`, Badge, `docs/RELEASE_NOTES.md`

**Nicht im Scope dieses Schritts, aber zu prüfen:** `Microsoft.Bcl.Cryptography` (auf `10.0.16`, siehe Offene Fragen).

## Implementierungsansatz

- **Vorgehen:** Zuerst Zielframework und Paketversionen gemeinsam umstellen (Mischstand vermeiden), anschließend Build-Fehler und Warnungen nach offiziellen Migrationsleitfäden beheben.
- **Paketprüfung je Paket:** Unterstützte Zielframeworks in der gewählten 11.0.x-Version über die NuGet-Metadaten belegen (nur `net11.0` oder zusätzlich ältere). Entscheidung (angehoben oder nicht) und Begründung dokumentieren.
- **msTools-Pakete:** Neueste in den privaten Repositories verfügbare Version (auch RC) beziehen und in die lokale Paketquelle übernehmen. Gibt es keine neuere Version als `1.1.0-RC.4` bzw. `0.11.0-rc.6`, bleiben diese. Ergebnis dokumentieren.
- **Sicherheit:** `System.IdentityModel.Tokens.Jwt` (derzeit `8.23.0`) gemeinsam mit `Microsoft.AspNetCore.Authentication.JwtBearer` bewerten. Microsoft-Pakete mindestens auf `11.0.1` anheben (nicht `11.0.0`) und mit `dotnet list package --vulnerable` prüfen.
- **Neue Hauptversionen:** Lizenz, Release-Build und CI-Skripte je neuer Hauptversion prüfen und dokumentieren.
- **EF Core:** Nach Anhebung den Modellvergleich ausführen (`dotnet ef migrations has-pending-model-changes` oder gleichwertig). Bei Schemaänderung Migration erzeugen, Backup-Eintrag und SQLite-Regressionstest ergänzen. Bei keiner Änderung Begründung dokumentieren. Anwendungsstart mit Migrationsanwendung prüfen.
- **Warnungen:** Veraltungs- und Analysatorwarnungen, die die Pflicht-Analyse als Fehler wertet, durch vorgesehene Ersatz-APIs ersetzen. Jede Ersatz-API wird dokumentiert. Keine Unterdrückung, keine Erweiterung der Ausnahmeliste.
- **Tests:** Keine Deaktivierung oder Abschwächung. Instabile Tests (drei genannt) einzeln mehrfach wiederholen und Ergebnis berichten.
- **CI-äquivalenter Lauf:** Befehlsfolgen der Pflicht-Jobs (Formatprüfung, Sicherheitsprüfung, statische Analyse, Testbuild, reguläre Tests mit Abdeckungsbericht und Schwelle, OS-Schnittstellentests mit Browserinstallation) und Publish-Befehle für Windows und Linux lokal mit dem SDK `11.0.101` ausführen. Befehle, Exit-Codes und Ergebnisse im Abnahmebericht festhalten.
- **Abhängigkeiten zwischen Schritten:** Schritt 1 (SDK-Festlegung) ist gemergt. Dieser Schritt ist der einzige Bearbeiter für Projektdateien, solange er aktiv ist.
- **Git-Verlauf:** Änderungen außerhalb des Auftrags in eigenen Commits (Präfix `step:` bei unfertigen Zwischenständen) und im Handover nennen.

## Konfiguration

Keine. Die Umstellung ist eine Build- und Projektkonfiguration ohne fachliche Einstellungsebene. Die Zielframework-Version ist in den Projektdateien und `global.json` festgelegt.

## Offene Fragen

1. **Anzahl der 13 Microsoft-Pakete:** Die Anforderung nennt 13 Pakete. In den Projektdateien finden sich mehr direkte `Microsoft.*`-Referenzen (u. a. `Microsoft.Bcl.Cryptography`, `Microsoft.Extensions.Validation`, `Microsoft.AspNetCore.Mvc.Testing`, `Microsoft.NET.Test.Sdk`). Die genaue Liste der 13 Pakete muss vor der Umsetzung festgelegt werden. Vorschlag: alle `Microsoft.*`-Pakete einheitlich anheben, Zuordnung zur Liste dokumentieren.
2. **Microsoft.Bcl.Cryptography:** Liegt derzeit auf `10.0.16` und ist nicht in der Aufzählung der Anforderung genannt. Soll es der einheitlichen 11.0.x-Linie folgen?
3. **Sicherheitsstand:** Ist `11.0.1` oder eine neuere stabile 11.0.x-Version zum Umsetzungszeitpunkt die Zielversion? Die Entscheidung ist mit `dotnet list package --vulnerable` zu belegen.
4. **Serilog-Schwelle:** Die Anforderung nennt Serilog nur als Ausnahme. Wer entscheidet, ob ein Build ohne Anhebung scheitert, und wird dies vorab getestet?
5. **Migrationsbedarf:** Der Modellvergleich ist noch nicht ausgeführt. Das Ergebnis bestimmt, ob eine Migration und ein Backup-Eintrag nötig sind.
6. **Nicht-.NET-Ersatz:** Die Anforderung nennt `msTools.Backup` und `msTools.Updater` als Pakete aus privaten Repositories. Ist der Zugriff in der Umgebung des Bearbeiters vorhanden? Falls nicht, ist das Vorgehen zu klären.
7. **Abdeckungsbericht:** Das Werkzeug für den Abdeckungsbericht ist in der CI-Konfiguration zu identifizieren, da seine Laufzeitabhängigkeit auf .NET 11 umgestellt werden muss.
8. **Browserinstallation:** Der neue Ausgabepfad der Playwright-Browser ist in der CI-Konfiguration festzulegen. Die Anforderung nennt ihn nicht konkret.
9. **Dokumentationsdatei:** Die Release Notes liegen unter `docs/RELEASE_NOTES.md`. Die Datei `docs/features.md`, auf die die Übersetzungsanleitung verweist, existiert im Repository nicht. Der Bezug auf vergleichbare Features wurde deshalb nicht hergestellt.
