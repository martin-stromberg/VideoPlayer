# Dokumentation: Angaben zu .NET-Version und SDK

Die Anforderung verlangt, dass Entwicklerhinweise, Installationsleitfaden und Release Notes das .NET-11-SDK nennen. Die Anwendungsbadges und die Laufzeitangaben für Anwender bleiben unverändert. Quelle: `git grep` auf getrackten Dateien, HEAD `47a4a4e83015c835510bc2e254789f917f80e4c5`.

## Stellen, die die Anforderung ändern soll

| Datei:Zeile | Aktueller Text | Anforderung |
|---|---|---|
| `README.md:56` | „Vorausgesetzt werden das .NET 10 SDK, Git und Zugriff auf die … lokale Paketquelle unter `lib/`.“ | auf .NET 11 SDK ändern |
| `docs/GUIDE_Installation.md:12` | `- .NET 10 SDK.` (Abschnitt „Voraussetzungen“) | auf .NET 11 SDK ändern |
| `.githooks/pre-push:56` | „Install the .NET 10 SDK or set SKIP_COVERAGE_HOOK=1 for this push.“ | auf .NET 11 ändern (nur Text, keine Versionsprüfung) |
| `docs/RELEASE_NOTES.md` | Kein Eintrag zur SDK-Umstellung vorhanden | Eintrag ergänzen (Abschnitte „Important Notes Before Update“ Zeile 3 bzw. „What's New“ Zeile 56; deutscher Teil „Wichtige Hinweise vor dem Update“ Zeile 178 bzw. „Neuerungen“ Zeile 227) |

## Stellen, die die Anforderung nicht ändern soll

| Datei:Zeile | Aktueller Text | Grund |
|---|---|---|
| `README.md:7` | Badge mit Anzeigetext „.NET 10“, Bildquelle `shields.io/badge/.NET-10.0-512BD4`, Link auf `dotnet.microsoft.com` | Scope-Ausschluss: Badge bleibt unverändert |
| `docs/INSTALL_Server.md:35` | „Kein .NET SDK und keine .NET-Runtime auf dem Zielserver nötig“ | Scope-Ausschluss: Zielserver-Leitfaden bleibt unverändert |
| `docs/RELEASE_NOTES.md:58, 61, 229, 232` | Historische Einträge mit „Microsoft 10.x family“ bzw. Paketversionen | Historie, keine Änderung |

## Weitere Fundstellen ohne Änderungsauftrag

- `README.md:61–63` und `README.md:118–121`: Befehlsfolgen (`dotnet restore`, `dotnet build`, `dotnet run`, `dotnet test`) ohne Versionsangabe. Keine Änderung nötig.
- `docs/STAGING_WORKFLOW.md:350`: Checkliste „Verify .NET SDK version compatibility“ ohne Versionsangabe. Die Anforderung nennt diese Datei nicht.
- `docs/help/`: keine Angabe zur .NET-Version. Die Treffer für `10.` beziehen sich auf Zahlen („10.000 Episoden“) oder Bibliotheksnamen (`System.Net.Dns`, SSH.NET). Der Anforderung entsprechend ist keine Anpassung nötig, sofern sich nichts ändert (Abschnitt „dokumentation“ der Anforderung: „nur prüfen“).
- `issue.md` im Wurzelverzeichnis: laut Projektdokumentation per `.gitignore` ignoriert (nicht getrackt). Nicht Teil der Dokumentationsprüfung.

## Hinweise

- Die Anforderung nennt `docs/help/` mit dem Auftrag „nur prüfen, Anpassung nur bei Bedarf“. Die Prüfung ergab keinen Bedarf.
- Ein Eintrag in `docs/RELEASE_NOTES.md` muss den Stil der bestehenden Einträge übernehmen. Das ist Teil der späteren Umsetzung, nicht dieser Bestandsaufnahme.
