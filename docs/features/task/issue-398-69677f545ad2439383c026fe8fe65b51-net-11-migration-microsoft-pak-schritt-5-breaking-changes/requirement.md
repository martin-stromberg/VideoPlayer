### Anforderungstyp
Feature-Wunsch

### Fachliche Zusammenfassung
Der Anwendungsschritt prüft die für den Wechsel auf .NET 11 relevanten, nicht durch Buildfehler oder Compile-Warnungen erkennbaren Verhaltensänderungen aus ASP.NET Core, Identity, JWT-Bearer-Authentifizierung, Microsoft.Extensions und Blazor systematisch gegen die Anwendung. Jede einschlägige Breaking Change wird mit Betroffenheit und Maßnahme dokumentiert; betroffene Stellen werden so angepasst und getestet, dass Endanwenderverhalten, Schnittstellenantworten und serverseitige Berechtigungen unverändert bleiben. Übrig gebliebene veraltete APIs werden durch vorgesehene Ersatz-APIs ersetzt oder mit konkretem Grund dokumentiert.

### Fachlicher Scope
- **Verarbeitungseinheit:** Eine relevante Breaking Change aus den offiziellen .NET-11-Migrationsleitfäden und die jeweils davon betroffene Anwendungsfunktion bzw. Codefundstelle, einschließlich bereits beim Zielframework-Wechsel ersetzter veralteter APIs für Anmeldung, Berechtigungen und Schnittstellen.
- **Auslösende Ereignisse:** Die Umsetzung von Entwicklungsschritt 5 der .NET-11-Migration; außerdem die zur Laufzeit ausgelösten Vorgänge Anmeldung per Cookie oder Token, Identity-Verwaltung, geschützte Schnittstellenzugriffe, Middleware-Verarbeitung, HTTP-Aufrufe der Client-Bibliothek und Nutzung der Blazor-Komponenten.
- **Erwartete Wirkung:** Für Endanwender und aufrufende Systeme bleibt das bisherige Verhalten erhalten. Nicht angemeldete und nicht berechtigte Aufrufer erhalten weiterhin die vorgesehenen Ablehnungen geschützter Schnittstellen. Fehler- und Statusantworten, Anmeldung, Berechtigungsentscheidungen und UI-Verhalten bleiben fachlich gleich. Der Schritt liefert eine vollständige Befundmatrix mit Betroffenheit und Maßnahme sowie Build-, Test- und lokal nachgestellte CI-Pflichtlauf-Nachweise.
- **Umgang mit fehlenden Objekten:** Es werden keine neuen fachlichen Objekte vorausgesetzt. Fehlende Konfigurationen, Sitzungen oder Credentials dürfen nicht stillschweigend neu erzeugt oder aktiviert werden; bestehende Fehler- und Ablehnungssemantik ist zu erhalten und anhand der Bestandsimplementierung zu belegen. Falls eine erforderliche Identity-Konfiguration das Datenmodell ändert, ist die daraus erforderliche Migration anzulegen und gemäß den Backup-Regeln auszustatten.
- **Scope-Ausschlüsse:** Eine erneute EF-Core-Datenhaltungs-Verhaltensmatrix ist ausgeschlossen; Schritt 4 hat diesen Bereich bereits geprüft. EF Core wird hier nur betrachtet, soweit Identity oder Verhalten außerhalb der Datenhaltung betroffen ist. Läufe auf den Linux-Runnern der CI sowie der spätere PR des Gesamtprojekts nach `staging` sind nicht Teil dieses Schritts. Eine reale End-to-End-Abnahme und Sichtprüfung von UI-Änderungen erfolgt später; wenn keine UI-Änderung entsteht, ist dies später zu begründen. Sonstige fachliche Erweiterungen oder absichtliche Verhaltensänderungen sind ausgeschlossen.

### Betroffene Klassen und Komponenten
Die konkreten Fundstellen werden bei der Bestandsaufnahme festgestellt; voraussichtlich zu prüfen sind:
- Anwendungsstart und Authentifizierungs-/Autorisierungsregistrierung, einschließlich Cookie- und JWT-Bearer-Konfiguration sowie Identity-Optionen.
- Identity-Verwaltung und Datenmodell-/Migrationsartefakte, falls eine verhaltenserhaltende Konfiguration das Schema ändert.
- Serverseitige Berechtigungsprüfungen, Controller bzw. Minimal-API-Endpunkte, Fehler- und Statusantworten sowie Middleware-Pipeline.
- Client-Bibliothek und ihre HTTP-Client-Nutzung.
- Blazor-Komponenten und zugehörige Services, sofern eine einschlägige Breaking Change diese betrifft.
- Tests zu Cookie-/Token-Anmeldung, Identity, erlaubten und abgewiesenen Schnittstellenzugriffen, Middleware-/Antwortverhalten, HTTP-Client und betroffenen Blazor-Abläufen.
- Backup-Datenstruktur und Alt-Backup-Regressionsprüfungen nur dann, wenn eine Migration neue Tabellen oder Spalten einführt.
- CI-Konfiguration bzw. lokal ausführbare Skripte und Dokumentation der Pflicht-Jobs, soweit zum Nachstellen der PR-CI erforderlich.

### Implementierungsansatz
Zuerst die offiziellen Migrations- und Breaking-Change-Leitfäden der verwendeten ASP.NET-Core-11-, Identity-, JWT-Bearer-, Microsoft.Extensions- und Blazor-Komponenten auswerten und jeden dort aufgeführten, für die tatsächlich verwendeten Features relevanten Punkt in einer Befundmatrix erfassen. Dazu die Anwendungsregistrierungen, veraltete bzw. beim Zielframework-Wechsel ersetzte APIs, Middleware, Schnittstellen, Client-Bibliothek und UI-Fundstellen prüfen; jede Matrixzeile weist Betroffenheit, Fundstelle und Maßnahme bzw. begründete Nichtbetroffenheit aus. EF Core 11 wird nur für Identity-/Nicht-Datenhaltungsaspekte berücksichtigt; die Datenhaltungsprüfung aus Schritt 4 wird nicht wiederholt.

Betroffene Aufrufe werden auf die vorgesehenen Ersatz-APIs umgestellt, soweit das ohne fachliche Verhaltensänderung möglich ist. Ergänzende Regressionstests müssen insbesondere direkte HTTP-Zugriffe ohne Anmeldung und mit unzureichender Berechtigung auf geschützte Endpunkte abweisen und die bestehenden Antwort- und Berechtigungsregeln absichern. Build Debug und Release, die volle Testsuite sowie die Pflicht-Jobs der PR-CI nach `staging` werden lokal nachgestellt und im Ergebnisbericht belegt; bekannte instabile Tests werden nach Repository-Regel einzeln wiederholt und dürfen nicht deaktiviert oder abgeschwächt werden.

Falls die Identity-Anpassung das Schema ändert, wird eine EF-Migration erstellt. Neue Tabellen und Spalten werden in `VideoWebPlayerBackupData` als optional wiederherstellbar aufgenommen; ein Regressionstest gegen echtes SQLite weist die Wiederherstellung eines Alt-Backups ohne diese Struktur nach. Eine Migration ist mit Schritt-4-Bestand und anderen Migrationsschritten sequenziell zu integrieren; nach einem Rebase wird sie neu erzeugt. UI-Änderungen werden für die spätere reale End-to-End-Abnahme und Sichtprüfung festgehalten.

### Konfiguration
Keine neue Endanwenderkonfiguration vorgesehen. Bestehende Authentifizierungs-, Identity-, Berechtigungs- und HTTP-Client-Konfiguration soll funktional unverändert bleiben. Erforderliche technische Versions- oder Schemaeinstellungen sind nur dann anzupassen, wenn die Breaking-Change-Auswertung dies begründet; Auswirkungen auf das Datenmodell sind mit Migration und Backup-Kompatibilität zu behandeln.

### Offene Fragen
- Welche einzelnen Breaking-Change-Einträge der offiziellen Leitfäden sind auf Basis der im Zielbranch tatsächlich verwendeten Framework- und Paketversionen einschlägig? Die Anforderung verlangt die vollständige Inventarisierung, legt aber keine vorab ausgewählte Liste fest.
- Welche ersetzten APIs und verbleibenden Veraltet-Hinweise aus den Schritten zum Zielframework-Wechsel sind im aktuellen Branch noch vorhanden, insbesondere solche, die nur im Release-Build oder in von der CI-Analyse ausgenommenen Kategorien auftreten?
- Welche Pflicht-Jobs und konkreten lokalen Kommandos entsprechen vollständig der PR-CI nach `staging`? Sie sind aus den vorhandenen Workflow-Definitionen zu bestimmen und im Abnahmebeleg festzuhalten.
- Entsteht aus einer Identity-Konfigurationsänderung tatsächlich ein Modellunterschied? Falls ja, welche neuen Tabellen oder Spalten erfordert die resultierende Migration und wie werden sie in der vorhandenen Backup-Optionalstruktur abgebildet?
- Entstehen UI-/Blazor-Änderungen? Falls nein, muss die spätere UI-Abnahme den Verzicht auf Sichtprüfung begründet festhalten; falls ja, sind die betroffenen Flows für End-to-End-Abnahme und Sichtprüfung zu benennen.
