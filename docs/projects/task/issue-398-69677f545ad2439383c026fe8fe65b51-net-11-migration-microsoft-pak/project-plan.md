# Projektplan: Migration auf .NET 11 (Microsoft-Stacks 11.0.x)

## Übersicht

Die gesamte Solution (Webanwendung, Client-Bibliothek, Testprojekt und drei Hilfswerkzeuge) wird von .NET 10 auf
.NET 11 umgestellt. Dazu gehören die Festlegung der Build-Umgebung auf das .NET-11-SDK lokal und in der CI, der
Wechsel des Zielframeworks, die einheitliche Anhebung der Microsoft-Pakete und der abhängigen Bibliotheken auf die
11er-Linie sowie die Behebung von Breaking Changes. Anschließend werden Datenbank und Backup-Wiederherstellung,
Logging, Anmeldung und Berechtigungen sowie die Auslieferung (Publish-Pakete, Release-Metadaten, Auto-Update)
gezielt verifiziert. Fachliches Verhalten, Berechtigungen und Datenmodell bleiben unverändert, sofern Breaking
Changes nichts anderes erzwingen.

## Grobe Vorgehensentscheidungen

| Bereich | Entscheidung | Begründung |
|---------|-------------|------------|
| Geklärte Fragen der Anforderung | Die Anmerkung des Anwenders im Issue klärt die Stakeholder-Fragen: Migration jetzt, neueste 11er-Version, Einführung von `global.json`, neueste msTools-Versionen aus den privaten Repositories. Die übrigen Fragen der Anforderung werden durch Recherche und Umsetzung geklärt und sind als Prüfpunkte den Schritten zugeordnet: SDK-Verfügbarkeit in der CI (Schritt 1), TFM-Matrix der Pakete und Modellvergleich (Schritt 2), Serilog-Kompatibilität (Schritt 3), EF-Core-Verhalten (Schritt 4), konkrete Breaking Changes (Schritte 2 und 5), Lauffähigkeit der Publish-Pakete (Schritt 6). Die Frage nach dem Nachweisweg für Linux und Auto-Update hat der Anwender beantwortet (siehe Zeile „Nachweis nach dem Merge“). | Keine dieser Fragen bleibt offen. Jede hat einen zuständigen Schritt oder eine Rückfallregel (Serilog-Folgepunkt, Begründung bei fehlender Migration). |
| Zeitpunkt und Versionslinie | Die Migration auf .NET 11 erfolgt jetzt. SDK, Microsoft-Pakete und alle übrigen öffentlichen Abhängigkeiten werden in der jeweils neuesten stabilen 11.0.x- bzw. Paketversion verwendet, keine Vorabversion. Es wird kein späteres Servicing-Release abgewartet. | Vorgabe des Anwenders (Anmerkung im Issue). Scope-Ausschluss der Anforderung: keine Vorabversionen für Produktiv-Artefakte ohne Freigabe. |
| msTools-Bibliotheken (dokumentierte Ausnahme) | `msTools.Backup` und `msTools.Updater` werden in der neuesten in den privaten Repositories verfügbaren Version bezogen, auch wenn diese eine Vorabversion (RC) ist. Gibt es eine neuere Version als die bisher genutzten (`1.1.0-RC.4` bzw. `0.11.0-rc.6`), wird sie übernommen. Gibt es keine neuere, bleiben die bisherigen RC-Versionen. Die Regel „nur stabile Versionen“ gilt für diese beiden Pakete ausdrücklich nicht. | Vorgabe des Anwenders („neueste Version aus den privaten Repositories“). Beide Pakete werden bereits heute als RC produktiv eingesetzt, die Freigabe liegt damit vor. |
| SDK-Festlegung | Es wird eine `global.json` eingeführt. Lokale Builds und alle CI-Jobs bauen mit derselben SDK-Linie. | Vorgabe des Anwenders. Bisher wählt jede Umgebung ihr SDK selbst, CI und lokale Umgebung können auseinanderlaufen. |
| SDK getrennt vom Zielframework | Die Umstellung auf das .NET-11-SDK (Schritt 1) wird vor dem Wechsel des Zielframeworks (Schritt 2) geliefert. Solange das Zielframework noch .NET 10 ist, stellt die CI zusätzlich zum 11er-SDK die .NET-10-Laufzeit bereit. Die Setup-Aktion kann dazu mehrere Versionen gleichzeitig einrichten. Gebaut wird trotzdem ausschließlich mit dem 11er-SDK. Schritt 2 entfernt die 10er-Laufzeit wieder. | Das SDK 11 baut den bisherigen Stand nachweislich fehlerfrei, auch mit der CI-äquivalenten statischen Analyse (Bestandsaufnahme: lokale Baseline mit SDK 11.0.101). So lassen sich Effekte des SDK getrennt von Breaking Changes der Laufzeit und Pakete erkennen. Tests und Werkzeuge, die noch auf .NET 10 zielen, brauchen bis dahin die 10er-Laufzeit. |
| Keine Mischstände | Zielframework, alle Microsoft-Pakete, msTools, Testwerkzeuge, native Laufzeitpakete und die übrigen direkten Abhängigkeiten werden in einem gemeinsamen Schritt umgestellt (Schritt 2). Kein isolierter Paket-Bump unter .NET 10, kein dauerhafter Stand mit .NET 11 und 10er-Microsoft-Paketen. | Vorgabe der Anforderung. Mischversionen scheitern an TFM-Anforderungen oder sind schwer überprüfbar. |
| Warnungen als Fehler | Der Pflicht-CI-Job „static checks“ wertet Warnungen als Fehler (mit fester Ausnahmeliste). Jeder Schritt behebt alle Warnungen, die er neu auslöst und die dieser Job als Fehler wertet, im selben Schritt. Die Ausnahmeliste wird nicht erweitert, Warnungen werden nicht pauschal unterdrückt. Schritt 5 bleibt für die inhaltliche Breaking-Change-Analyse zuständig, die über Compile-Warnungen hinausgeht. | Sonst bricht der Pflichtjob nach dem Merge eines Schritts. Eine erweiterte Ausnahmeliste würde das Gate abschwächen. |
| Datenbank-Modellvergleich und Migration | Der Modellvergleich gegen EF Core 11 (ausstehende Modelländerungen, einschließlich Identity-Schema) erfolgt in Schritt 2, weil die Anwendung beim Start ausstehende Migrationen anwendet und bei ausstehenden Modelländerungen abbricht. Eine Migration entsteht dort nur bei einer tatsächlichen Schemaänderung, sonst wird die Begründung dokumentiert. Die Schritte 4 und 5 erzeugen nur dann eine weitere Migration, wenn eine verhaltenserhaltende Anpassung das Modell ändert (Schritt 4: Datenhaltung, Schritt 5: Identity-Konfiguration). Für jede Migration gelten dieselben Regeln: Eintrag in der Backup-Datenstruktur, Alt-Backup-Regressionstest gegen echtes SQLite. Schritte mit Migration werden nacheinander gemergt, wer später mergt, erzeugt die Migration nach dem Rebase neu. | Ohne Migration wäre Schritt 2 bei einer Modellabweichung nicht abnehmbar. `AGENTS.md` Abschnitte 3 und 7 (Snapshot-Konflikte, Backup-Regeln). Schritt 2 wird vor den Schritten 3, 4 und 5 gemergt, deren Arbeit erst danach beginnt. |
| Lizenzprüfung | Jeder Schritt, der eine neue NuGet-Hauptversion einführt, prüft deren Lizenz, Release-Build und CI-Skripte selbst (Schritt 2: Microsoft 11.x, msTools, Testwerkzeuge, übrige Abhängigkeiten; Schritt 3: Serilog 11). Schritt 6 führt die Endprüfung über den Gesamtstand durch. | `AGENTS.md` Abschnitt 7: Ein Schritt ist erst „Fertig“, wenn diese Prüfung erfolgt ist. |
| Nachweis von CI-Kriterien innerhalb der Schritte | Die PR-CI nach `staging`, die Staging-CI und der Release-Workflow laufen nicht auf Schritt-Branches. Kein Schritt-Branch wird direkt nach `staging` gepusht oder per PR dorthin geführt. Jeder Schritt erbringt deshalb einen CI-äquivalenten Lauf: Die Befehlsfolgen der betroffenen Jobs werden lokal mit dem festgelegten SDK nachgestellt, Befehle, Exit-Codes und Ergebnisse stehen im Abnahmebericht. Damit ist die Abnahme jedes Schritts vollständig innerhalb der Schrittbearbeitung möglich. Remote-CI-Läufe sind kein Abnahmekriterium eines Schritts. | Die Schrittabnahme muss im Rahmen der Schrittbearbeitung durchführbar sein. Die Workflows werden nur durch PRs nach `staging` bzw. Pushes auf `staging`, `main` oder Versions-Tags ausgelöst. Lokal steht keine Linux-Umgebung zur Verfügung (kein WSL, kein Container-Laufzeitsystem). |
| Nachweis nach dem Merge (vom Anwender bestätigt) | Für die Läufe der CI auf den Linux-Runnern (PR-CI nach `staging`, Staging-CI), den Start des Linux-Pakets und ein echtes Auto-Update genügt der Nachweis nach dem Merge. Diese drei Nachweise sind kein Abnahmekriterium eines Entwicklungsschritts dieses Projekts. Sie entstehen strukturell erst nach dessen Abschluss, wie bei jeder anderen Änderung in diesem Repository: mit dem PR des fertigen Projekt-Branches nach `staging` (PR-CI), dem Merge nach `staging` (Staging-CI, die dabei ein RC-Pre-Release erzeugt) und dem Auto-Update einer Testinstallation mit aktivierten Vorabversionen vom letzten .NET-10-Release auf dieses RC. Damit sie nicht übersehen werden, nimmt Schritt 6 sie als Abschnitt „Nach der Migration zu beobachten“ in die Release Notes auf. Zuständig ist, wer den PR nach `staging` öffnet und begutachtet bzw. die Promotion nach `main` durchführt. Nach dem bestehenden Ablauf dieses Repositories ist das der Anwender, ggf. mit Unterstützung bestehender Skills wie `/ship` oder `/steward`. Das ist nicht Teil dieses `/project`-Durchlaufs. | Vom Anwender bestätigte Entscheidung (Antwort „Nachweis nach dem Merge (Empfehlung)“ auf den zuvor offenen Punkt). Diese Zeile verankert sie nur im Plan und ändert sie nicht. `/project` endet mit dem Abschlusscommit auf dem Projekt-Branch, der Projektordner mit den Abnahmeberichten wird dabei gelöscht. Die Release Notes bleiben im Repository und begleiten den PR nach `staging` und das folgende RC-Pre-Release. |
| Release-Workflow | Der Release-Workflow wird ausschließlich durch einen Push auf `main` oder ein Versions-Tag ausgelöst. Er läuft produktiv also erst mit der im Repository bereits etablierten, automatisierten Promotion von `staging` nach `main` (mit anschließendem Backmerge) bzw. mit dem nächsten Versions-Tag. Das ist ein regulärer, bestehender Ablauf dieses Repositories, keine durch diese Migration neu eingeführte Prüfung. Vorher abgesichert wird seine Paketierungslogik auf zwei Wegen: Schritt 6 stellt sie lokal nach (dieselben Befehle wie die gemeinsame Build-Aktion, dazu der Reparaturpfad für ein Tag aus der .NET-10-Zeit). Die Staging-CI nutzt beim RC-Pre-Release dieselbe Build-Aktion auf den Linux-Runnern. Ein beim produktiven Lauf dennoch auftretender Fehler wird wie bei jeder anderen Änderung in einem Folge-Commit auf `staging` bzw. `main` behoben. | Ein Fehler im Release-Workflow kann nicht „vor“ der Promotion nach `main` behoben werden, weil der Workflow vorher gar nicht läuft. Die .NET-relevanten Teile (SDK-Einrichtung, Build, Publish, Paketierung) sind durch Schritt 6 und die Staging-CI bereits vorher geprüft. |
| Nachgelagerte Prüfungen parallelisierbar | Logging (Schritt 3), Datenbank/Backup (Schritt 4) und Anmeldung/Berechtigungen/Oberfläche (Schritt 5) hängen nur von Schritt 2 ab und können parallel bearbeitet werden. Erzeugen Schritt 4 und Schritt 5 beide eine Migration, werden sie nacheinander gemergt. Die Auslieferungsprüfung (Schritt 6) erfolgt auf dem Endstand. | Klare fachliche Trennung, eigenständig testbar. Die Endverifikation soll den tatsächlich ausgelieferten Paketstand prüfen. |
| Serilog | Die Serilog-Pakete werden nur angehoben, wenn die Kompatibilität nachgewiesen ist. Sonst bleiben sie auf dem bisherigen Stand und ein Folgepunkt mit Begründung wird dokumentiert. | Vorgabe der Anforderung. |
| Dokumentation | Es gibt keinen eigenen Dokumentationsschritt. Jeder Schritt aktualisiert die Dokumentation, die er betrifft: SDK-Voraussetzung in Schritt 1, .NET-Version und Badge in Schritt 2, Logging in Schritt 3, Auslieferung und der Abschnitt „Nach der Migration zu beobachten“ in Schritt 6. Release Notes werden je Schritt fortgeschrieben. | Die Dokumentation bleibt mit dem Stand im Code deckungsgleich, auch wenn das Projekt zwischen Schritten pausiert. |
| Bekannte instabile Tests | Drei Tests schlugen bereits im Ausgangslauf vor der Migration fehl und bestanden im Einzellauf (Off-Air-Bild bei Live-TV, Live-TV-Clipblock-Zeile, Sendeplan-Clipfüllblock). Sie gelten als Ausgangszustand, nicht als Migrationsfehler. Bei der Abnahme jedes Schritts werden sie nach den Repository-Regeln einzeln mehrfach wiederholt und ehrlich berichtet. Eine Regression liegt vor, wenn andere Tests fehlschlagen oder einer dieser Tests ein anderes Fehlerbild zeigt oder auch im Einzellauf fehlschlägt. Kein Test wird deaktiviert oder abgeschwächt. | Ausgangszustand laut Bestandsaufnahme. `AGENTS.md`, Abschnitt 7. |
| Altbestand außerhalb des Auftrags | Das lokale Build-Skript mit Verweis auf ein nicht mehr vorhandenes MAUI-Projekt wird nicht angepasst. Unterwegs gefundene Fehler werden in eigenen Commits ausgewiesen. | Keine Erweiterungen über den Migrationsauftrag hinaus. |

## Entwicklungsschritte

### Schritt 1: Build-Umgebung auf das .NET-11-SDK festlegen

**Beschreibung:** Die Solution soll lokal und in allen automatisierten Abläufen einheitlich mit dem .NET-11-SDK
gebaut werden, und zwar mit der neuesten stabilen 11.0.x-Version (keine Vorabversion). Dazu wird im Repository
eine zentrale SDK-Festlegung (`global.json`) eingeführt. Alle CI-, Release-, Sicherheits- und Prüf-Workflows
sowie die gemeinsam genutzte Build-Aktion werden von der .NET-10-SDK-Linie auf dieselbe 11er-SDK-Linie
umgestellt. Workflows ohne eigene SDK-Einrichtung (z. B. die wöchentliche Paketprüfung und die Aktion der
Sicherheitsprüfung) sind auf hart codierte .NET-10-Angaben zu prüfen. Vorher ist zu belegen, dass die gewählte
11er-SDK-Version in der genutzten Setup-Aktion der CI verfügbar ist, z. B. anhand des offiziellen
Release-Verzeichnisses von .NET, aus dem die Setup-Aktion ihre Versionen bezieht.

In diesem Schritt bleiben die Projekte noch auf dem Zielframework .NET 10. Das Zielframework und die Paketversionen
werden nicht geändert. Gebaut wird überall ausschließlich mit dem 11er-SDK. Zum Ausführen der Tests und Werkzeuge,
die noch auf .NET 10 zielen, braucht die CI aber weiterhin die .NET-10-Laufzeit. Das ist kein Widerspruch: Die
Setup-Aktion der CI kann mehrere Versionen gleichzeitig einrichten. Neben der 11er-SDK-Linie zum Bauen wird
deshalb, soweit für den Übergang nötig, zusätzlich die .NET-10-Laufzeit bereitgestellt (als reine
Laufzeitinstallation oder als zusätzlicher Eintrag der 10er-Linie in derselben Einrichtung). Dieser zusätzliche
Eintrag dient nur der Laufzeit und wird mit dem Wechsel des Zielframeworks wieder entfernt.

Neue Befunde des SDK (Analysatoren, NuGet-Audit), die der Pflicht-CI-Job der statischen Analyse als Fehler wertet,
werden in diesem Schritt behoben. Seine Ausnahmeliste wird nicht erweitert, Befunde werden nicht pauschal
unterdrückt. Befunde, die keinen Job brechen, werden benannt.

Texte, die Entwicklern das benötigte SDK nennen, werden auf .NET 11 aktualisiert: Fehlermeldung des
Pre-Push-Hooks, Beschreibung der Build-Aktion, Entwicklungsvoraussetzungen in README und Installationsleitfaden.
Die Badge und Angaben zur Laufzeit der Anwendung bleiben bis zum Wechsel des Zielframeworks unverändert. Die
Release Notes werden um die Umstellung des SDK ergänzt.

Da Schritt-Branches die CI-Workflows nicht auslösen, wird ihre Wirkung lokal nachgestellt: Die Befehlsfolgen
der Pflicht-Jobs der PR-CI nach `staging` (Formatprüfung, Sicherheitsprüfung, statische Analyse mit Warnungen als
Fehler und unveränderter Ausnahmeliste, Testbuild, reguläre Tests mit Abdeckungsbericht und Abdeckungsschwelle,
OS-Schnittstellentests mit Browserinstallation) und die Publish-Befehle der Build-Aktion werden mit dem
festgelegten SDK ausgeführt. Die Workflow-Dateien werden auf gültige Syntax geprüft. Läufe der CI auf ihren
Linux-Runnern sind nicht Teil der Abnahme dieses Schritts. Sie entstehen erst nach Abschluss des Gesamtprojekts
mit dem PR des fertigen Projekt-Branches nach `staging`. So hat es der Anwender bestätigt, da lokal keine
Linux-Umgebung zur Verfügung steht.

Abnahmekriterien:
- Build der Solution in Debug und Release ist mit dem festgelegten SDK fehlerfrei.
- Die volle Testsuite ist grün. Drei Tests aus dem Ausgangszustand sind bekannt instabil (Off-Air-Bild bei
  Live-TV, Live-TV-Clipblock-Zeile, Sendeplan-Clipfüllblock). Schlagen sie im Gesamtlauf fehl, werden sie
  einzeln mehrfach wiederholt und im Bericht genannt. Kein Test wird deaktiviert oder abgeschwächt.
- Der CI-äquivalente Lauf (Befehlsfolgen der Pflicht-Jobs der PR-CI nach `staging` und Publish-Befehle der
  Build-Aktion) ist mit dem festgelegten SDK fehlerfrei. Befehle, Exit-Codes und Ergebnisse stehen im
  Abnahmebericht.
- Die Verfügbarkeit der gewählten SDK-Version in der Setup-Aktion der CI ist belegt.
- Alle Workflow-Dateien sind syntaktisch gültig. Jede SDK-Einrichtung stellt die 11er-SDK-Linie bereit, und
  gebaut wird überall mit ihr. Kein Build verwendet mehr ein 10er-SDK. Eine zusätzlich eingerichtete 10er-Linie
  dient nur dazu, die .NET-10-Laufzeit für Tests und Pakete während des Übergangs bereitzustellen.
- Neue Analysator- und NuGet-Audit-Befunde, die die statische Analyse brechen, sind behoben, die übrigen benannt.
  Die Ausnahmeliste ist unverändert.
- Entwicklerdokumentation und Release Notes nennen das .NET-11-SDK.

**Abhängigkeiten:** Keine

**Betroffene Bereiche:** Build-Umgebung, CI- und Release-Pipelines, Entwicklerdokumentation

### Schritt 2: Zielframework und Microsoft-Pakete auf .NET 11 umstellen

**Beschreibung:** Alle sechs Projekte der Solution (Webanwendung, Client-Bibliothek, Testprojekt, Linkprüfer,
dessen Tests und Secret-Scanner) werden vom Zielframework .NET 10 auf .NET 11 umgestellt. Im selben Schritt
werden alle 13 direkt referenzierten Microsoft-Pakete einheitlich auf die neueste stabile 11.0.x-Version
angehoben: die Pakete für ASP.NET Core, JWT-Bearer-Authentifizierung und Identity, EF Core (SQLite, Design,
Tools, InMemory), Microsoft.Extensions (Logging, HTTP, Konfiguration) und die Testintegration. Ein Mischstand aus
Zielframework und Paketlinien ist zu vermeiden. Für jedes dieser 13 Pakete wird paketweise belegt, welche
Zielframeworks es in der gewählten Version unterstützt (nur .NET 11 oder zusätzlich ältere), statt das pauschal
anzunehmen.

Die übrigen direkten Abhängigkeiten werden auf Verträglichkeit mit .NET 11 geprüft und bei Bedarf auf die neueste
stabile Version aktualisiert. Je Paket ist das Ergebnis zu belegen: welche Zielframeworks es unterstützt, ob es
angehoben wurde und warum. Betroffen sind:
- `msTools.Backup` und `msTools.Updater`: Für diese beiden Pakete gilt eine ausdrückliche Ausnahme von der Regel
  „nur stabile Versionen“. Sie werden in der neuesten in den privaten Repositories verfügbaren Version bezogen,
  auch wenn das eine Vorabversion (RC) ist, und in die lokale Paketquelle übernommen. Gibt es keine neuere Version
  als die bisher genutzten (`1.1.0-RC.4` bzw. `0.11.0-rc.6`), bleiben diese. Das Ergebnis wird dokumentiert.
- `System.IdentityModel.Tokens.Jwt`: sicherheitsrelevant, wirkt mit der JWT-Bearer-Authentifizierung zusammen.
- Testwerkzeuge: `bunit`, `Microsoft.Playwright`, `xunit.v3`, `xunit.runner.visualstudio`,
  `Microsoft.NET.Test.Sdk`, `Moq`, `coverlet.collector`.
- Native Laufzeitpakete: `SQLitePCLRaw.lib.e_sqlite3`, `SkiaSharp` und dessen native Linux-Bibliotheken.
- Weitere Bibliotheken: `SSH.NET`, `SharpCompress`, `QRCoder`, `Makaretu.Dns.Multicast.New`, `Nito.AsyncEx`.

Serilog ist nicht Teil dieses Schritts. Es wird nur dann angehoben, wenn ohne Anhebung kein Build möglich ist.

Für jede neu eingeführte NuGet-Hauptversion werden Lizenz, Release-Build und CI-Skripte geprüft, bevor der Schritt
als fertig gilt. Das Ergebnis der Lizenzprüfung wird je Paket dokumentiert.

Build-Fehler, die das Zielframework oder die neuen Pakete auslösen (entfernte oder geänderte APIs), werden nach
den offiziellen Migrationsleitfäden behoben, ohne das fachliche Verhalten zu ändern. Ebenso werden alle durch den
Wechsel neu entstehenden Warnungen behoben, die der Pflicht-CI-Job der statischen Analyse als Fehler wertet (z. B.
Veraltet-Hinweise und neue Analysatorregeln). Sie werden durch die vorgesehenen Ersatz-APIs ohne fachliche
Verhaltensänderung ersetzt, nicht nur benannt. Die Ausnahmeliste dieses Jobs wird nicht erweitert, Warnungen
werden nicht pauschal unterdrückt. Die je Warnung gewählte Ersatz-API wird dokumentiert.

Nach der Anhebung von EF Core wird geprüft, ob das Datenmodell (einschließlich des Identity-Schemas) vom Stand der
letzten Migration abweicht (ausstehende Modelländerungen). Die Anwendung wendet beim Start ausstehende Migrationen
an und bricht bei ausstehenden Modelländerungen ab; das muss mit dem neuen Stand fehlerfrei gelingen. Zeigt der
Vergleich eine Schemaänderung, wird in diesem Schritt eine Migration erzeugt. Neue Tabellen oder Spalten werden in
der Backup-Datenstruktur als optional wiederherstellbar eingetragen, und ein Regressionstest gegen echtes SQLite
belegt, dass ein Alt-Backup ohne sie wiederhergestellt werden kann. Zeigt der Vergleich keine Schemaänderung, wird
begründet, warum keine Migration nötig ist. Schritte mit Migration werden nacheinander gemergt; wer später mergt,
erzeugt die Migration nach dem Rebase neu.

Die CI-Schritte, die die Browser für die Oberflächentests installieren, werden auf die neuen Ausgabepfade
umgestellt. Die übergangsweise zusätzlich bereitgestellte .NET-10-Laufzeit wird aus der CI entfernt. Werkzeuge der
CI, die eine eigene Laufzeit benötigen (Abdeckungsbericht), müssen danach allein mit .NET 11 lauffähig sein. Die
Angaben zur .NET-Version der Anwendung in README und Badge werden auf .NET 11 aktualisiert, die Release Notes um
den Wechsel des Zielframeworks und der Pakete ergänzt.

Da Schritt-Branches die CI-Workflows nicht auslösen, wird ihre Wirkung lokal nachgestellt: Die Befehlsfolgen der
Pflicht-Jobs der PR-CI nach `staging` (Formatprüfung, Sicherheitsprüfung, statische Analyse mit Warnungen als
Fehler und unveränderter Ausnahmeliste, Testbuild, reguläre Tests mit Abdeckungsbericht und Abdeckungsschwelle,
OS-Schnittstellentests mit Browserinstallation über den neuen Ausgabepfad) und die Publish-Befehle der
Build-Aktion für Windows und Linux werden mit dem festgelegten SDK ausgeführt. Läufe der CI auf ihren
Linux-Runnern sind nicht Teil der Abnahme dieses Schritts. Sie entstehen erst nach Abschluss des Gesamtprojekts
mit dem PR des fertigen Projekt-Branches nach `staging`. So hat es der Anwender bestätigt, da lokal keine
Linux-Umgebung zur Verfügung steht.

Abnahmekriterien:
- Build der Solution in Debug und Release ist fehlerfrei.
- Volle Testsuite grün, einschließlich Oberflächentests, Tests des Linkprüfers und Lauf des Secret-Scanners.
  Für die drei bekannt instabilen Tests aus dem Ausgangszustand (Off-Air-Bild bei Live-TV,
  Live-TV-Clipblock-Zeile, Sendeplan-Clipfüllblock) gilt: einzeln mehrfach wiederholen und ehrlich berichten.
  Kein Test wird deaktiviert oder abgeschwächt.
- Der CI-äquivalente Lauf (Befehlsfolgen der Pflicht-Jobs der PR-CI nach `staging` und Publish-Befehle der
  Build-Aktion) ist fehlerfrei. Befehle, Exit-Codes und Ergebnisse stehen im Abnahmebericht. Die statische
  Analyse läuft mit unveränderter Ausnahmeliste ohne Fehler.
- Alle 13 Microsoft-Pakete stehen einheitlich auf derselben stabilen 11.0.x-Version. Die TFM-Matrix ist für
  jedes dieser 13 Pakete und für jede übrige direkte Abhängigkeit paketweise belegt, samt Entscheidung (angehoben
  oder nicht) und Begründung. Für die msTools-Pakete ist dokumentiert, welche Version die neueste verfügbare ist
  und dass sie verwendet wird.
- Die Lizenzprüfung aller neu eingeführten NuGet-Hauptversionen ist dokumentiert.
- Das Ergebnis des Modellvergleichs ist dokumentiert. Eine Migration ist entweder vorhanden (mit Eintrag in der
  Backup-Datenstruktur und Alt-Backup-Regressionstest gegen echtes SQLite) oder ihr Fehlen ist begründet. Der Start
  der Anwendung mit Anwenden der Migrationen gelingt.
- Die Sicherheitshinweise des Paket-Audits sind gegenüber dem Ausgangszustand neu bewertet.
- In der CI wird keine .NET-10-Laufzeit mehr bereitgestellt, die Browserinstallation nutzt den neuen
  Ausgabepfad, der Abdeckungsbericht läuft allein mit .NET 11.
- README, Badge und Release Notes nennen .NET 11 als Laufzeit der Anwendung.

**Abhängigkeiten:** 1

**Betroffene Bereiche:** Projektstruktur und Paketabhängigkeiten, Webanwendung, Client-Bibliothek, Datenbankschema, Tests, CI-Pipelines, Lizenzprüfung

### Schritt 3: Logging auf der 11er-Linie absichern

**Beschreibung:** Die Anwendung soll nach der Umstellung auf .NET 11 weiterhin wie bisher protokollieren:
Ausgabe auf der Konsole und in täglich rotierende Logdateien mit begrenzter Aufbewahrung, die dokumentierten
Mindestlevel je Umgebung (Standard, Entwicklung, Produktion) und die Anreicherung um Kontextinformationen. Die
Logging-Pakete `Serilog.AspNetCore` und `Serilog.Settings.Configuration` werden auf die Version 11.0.0 bzw. die
neueste stabile 11er-Version geprüft. Die verwendeten Sinks (Konsole, Datei) werden auf Verträglichkeit geprüft.

Ist die Kompatibilität nachgewiesen, werden die Pakete angehoben. Für jede dabei neu eingeführte
NuGet-Hauptversion werden Lizenz, Release-Build und CI-Skripte geprüft und das Ergebnis dokumentiert. Die
Logging-Konfiguration in den Anwendungseinstellungen (eingebundene Sinks, Mindestlevel mit Überschreibungen,
Ausgabeziele, Anreicherung) bleibt dann unverändert lesbar oder wird angepasst, wenn ein Breaking Change das
erzwingt. Jede Änderung am Konfigurationsschema wird dokumentiert. Ist die Kompatibilität nicht nachweisbar,
bleiben die Pakete auf dem bisherigen Stand. Dann wird ein Folgepunkt mit Begründung dokumentiert, auch in den
Release Notes.

Neue Warnungen aus der Anhebung, die der Pflicht-CI-Job der statischen Analyse als Fehler wertet, werden in diesem
Schritt behoben, ohne die Ausnahmeliste zu erweitern.

Bisher sichert kein Test das Logging ab. Mit automatisierten Tests ist deshalb nachzuweisen, dass die
Konfiguration aus den Anwendungseinstellungen tatsächlich Konsolen- und Dateiausgabe mit den erwarteten
Mindestleveln erzeugt. Die Tests müssen plattformunabhängig sein (z. B. bei Dateipfaden und Zeilenenden), weil
die CI sie später auch auf Linux ausführt.

Die Wirkung der CI wird in diesem Schritt lokal nachgestellt, weil Schritt-Branches die CI-Workflows nicht
auslösen. Läufe der CI auf ihren Linux-Runnern sind nicht Teil der Abnahme dieses Schritts. Sie entstehen erst
nach Abschluss des Gesamtprojekts mit dem PR des fertigen Projekt-Branches nach `staging`.

Abnahmekriterien:
- Build in Debug und Release ist fehlerfrei, die volle Testsuite ist grün (bekannt instabile Tests aus dem
  Ausgangszustand – Off-Air-Bild bei Live-TV, Live-TV-Clipblock-Zeile, Sendeplan-Clipfüllblock – nach
  Repository-Regel einzeln wiederholt und berichtet, kein Test deaktiviert oder abgeschwächt).
- Der CI-äquivalente Lauf der Pflicht-Jobs der PR-CI nach `staging` (insbesondere statische Analyse mit Warnungen
  als Fehler und unveränderter Ausnahmeliste) ist lokal fehlerfrei und im Abnahmebericht belegt.
- Konsolen- und Dateilogging mit den dokumentierten Mindestleveln sind durch plattformunabhängige Tests belegt.
- Die Entscheidung zu den Serilog-Paketen ist dokumentiert: angehoben oder als Folgepunkt mit Begründung.
- Bei Anhebung ist die Lizenzprüfung der neuen Hauptversionen dokumentiert, und Änderungen am
  Konfigurationsschema sind beschrieben.

**Abhängigkeiten:** 2

**Betroffene Bereiche:** Logging und Diagnose, Anwendungskonfiguration, Lizenzprüfung

### Schritt 4: Datenbankverhalten und Backup-Wiederherstellung unter EF Core 11 verifizieren

**Beschreibung:** Nach dem Wechsel auf EF Core 11 muss das Datenbankverhalten bestehender Installationen
unverändert bleiben. Datensicherungen aus Installationen vor der Migration müssen sich weiterhin vollständig
wiederherstellen lassen. Der Abgleich des Datenmodells mit der letzten Migration ist bereits mit der Umstellung
des Zielframeworks erfolgt; dieser Schritt prüft das übrige Verhalten.

Zu prüfen sind die relevanten Verhaltensänderungen von EF Core 11 für den SQLite-Provider: Abfrageübersetzung,
Standardwerte, Löschverhalten, Indizes, benutzerdefinierte Datenbankfunktionen. Die betreffenden Stellen werden
bei Bedarf so angepasst, dass das bisherige Verhalten erhalten bleibt. Das Ergebnis wird je geprüftem Thema
dokumentiert: betroffen ja/nein, Maßnahme.

Ändert eine solche Anpassung das Datenmodell, wird eine Migration erzeugt. Neue Tabellen oder Spalten werden dann
in der Backup-Datenstruktur als optional wiederherstellbar eingetragen, und ein Regressionstest gegen echtes
SQLite belegt, dass ein Alt-Backup ohne sie wiederhergestellt werden kann. Schritte mit Migration werden
nacheinander gemergt. Wer später mergt, erzeugt die Migration nach dem Rebase neu.

Unabhängig davon wird nachgewiesen, dass sich ein Alt-Backup einer Installation vor der Migration erfolgreich
wiederherstellen lässt. Ebenso wird nachgewiesen, dass die bestehenden Prüfungen zu eindeutigen Indizes,
Fremdschlüsseln und Löschverhalten weiterhin gegen echtes SQLite laufen und greifen. Dazu wird die
abgesicherte Stelle kurz verändert und gezeigt, dass der Test fehlschlägt. Bestehende Datenbanken müssen beim
Start unter .NET 11 ohne Datenverlust weiterlaufen. Das umfasst das Anwenden ausstehender Migrationen beim
Start und die Datenbank-Prüfung beim Hochfahren.

Die Wirkung der CI wird in diesem Schritt lokal nachgestellt, weil Schritt-Branches die CI-Workflows nicht
auslösen. Läufe der CI auf ihren Linux-Runnern sind nicht Teil der Abnahme dieses Schritts. Sie entstehen erst
nach Abschluss des Gesamtprojekts mit dem PR des fertigen Projekt-Branches nach `staging`.

Abnahmekriterien:
- Build in Debug und Release ist fehlerfrei, die volle Testsuite ist grün (bekannt instabile Tests aus dem
  Ausgangszustand – Off-Air-Bild bei Live-TV, Live-TV-Clipblock-Zeile, Sendeplan-Clipfüllblock – nach
  Repository-Regel einzeln wiederholt und berichtet, kein Test deaktiviert oder abgeschwächt).
- Der CI-äquivalente Lauf der Pflicht-Jobs der PR-CI nach `staging` ist lokal fehlerfrei und im Abnahmebericht
  belegt.
- Die Prüfung der EF-Core-11-Verhaltensänderungen (Abfrageübersetzung, Standardwerte, Löschverhalten, Indizes,
  Datenbankfunktionen) ist je Thema dokumentiert, nötige Anpassungen erhalten das bisherige Verhalten.
- Die Wiederherstellung eines Alt-Backups ist durch Tests gegen echtes SQLite belegt.
- Die Gegenprobe der Tests zu eindeutigen Indizes, Fremdschlüsseln und Löschverhalten ist dokumentiert: Die
  Tests laufen gegen echtes SQLite und schlagen fehl, wenn die abgesicherte Stelle verändert wird.
- Der Start einer bestehenden Datenbank aus dem Stand vor der Migration gelingt ohne Datenverlust, einschließlich
  Anwenden ausstehender Migrationen und Datenbank-Prüfung beim Hochfahren.
- Entsteht eine Migration, ist sie begründet und in der Backup-Datenstruktur samt Alt-Backup-Regressionstest
  berücksichtigt.

**Abhängigkeiten:** 2

**Betroffene Bereiche:** Datenhaltung und Datenbankschema, Datensicherung und Wiederherstellung

### Schritt 5: Anmeldung, Berechtigungen und Oberfläche auf Breaking Changes prüfen

**Beschreibung:** Verhaltensänderungen aus ASP.NET Core 11, Identity, JWT-Bearer-Authentifizierung,
Microsoft.Extensions und Blazor, die sich nicht als Build-Fehler oder Compile-Warnung zeigen, dürfen das
Verhalten für Endanwender nicht verändern. Grundlage sind die offiziellen Migrationsleitfäden für ASP.NET Core 11,
EF Core 11 (soweit nicht Datenhaltung) und Microsoft.Extensions. Es ist systematisch festzustellen, welche dort
genannten Breaking Changes für diese Anwendung gelten. Das Ergebnis wird je Breaking Change dokumentiert:
betroffen ja/nein, Maßnahme. Dabei werden auch die bei der Umstellung des Zielframeworks bereits ersetzten
veralteten APIs im Bereich Anmeldung, Berechtigungen und Schnittstellen auf unverändertes Verhalten bewertet.

Die betroffenen Stellen werden angepasst. Das umfasst Anmeldung per Cookie und Token, Identity-Verwaltung,
serverseitige Berechtigungsprüfungen, Fehler- und Statusantworten der Schnittstellen, Middleware-Verhalten,
HTTP-Client-Nutzung der Client-Bibliothek sowie Blazor-Komponenten. Verbleibende Veraltet-Hinweise aus dem
Wechsel auf .NET 11, die die statische Analyse der CI nicht als Fehler wertet (z. B. nur im Release-Build oder
in ausgenommenen Kategorien sichtbar), werden durch die vorgesehenen Ersatz-APIs behoben, soweit das ohne
fachliche Verhaltensänderung möglich ist. Nicht behebbare Hinweise werden begründet dokumentiert.

Ändert eine verhaltenserhaltende Anpassung der Identity-Konfiguration das Datenmodell (z. B. durch Festlegen der
Identity-Schemaversion), wird eine Migration erzeugt. Dafür gelten dieselben Regeln wie für jede Migration in
diesem Projekt: Neue Tabellen oder Spalten werden in der Backup-Datenstruktur als optional wiederherstellbar
eingetragen. Ein Regressionstest gegen echtes SQLite belegt, dass ein Alt-Backup ohne sie wiederhergestellt
werden kann. Schritte mit Migration werden nacheinander gemergt, nicht parallel zu einem anderen Schritt mit
Migration. Wer später mergt, erzeugt die Migration nach dem Rebase neu.

Serverseitige Berechtigungen und sicherheitsrelevantes Verhalten müssen unverändert bleiben. Das wird durch
Tests belegt, die nicht angemeldete und nicht berechtigte Zugriffe auf geschützte Schnittstellen abweisen,
nicht nur durch die Oberfläche. Wo bestehende Tests eine betroffene Verhaltensänderung nicht abdecken, werden
Tests ergänzt.

Die Wirkung der CI wird in diesem Schritt lokal nachgestellt, weil Schritt-Branches die CI-Workflows nicht
auslösen. Läufe der CI auf ihren Linux-Runnern sind nicht Teil der Abnahme dieses Schritts. Sie entstehen erst
nach Abschluss des Gesamtprojekts mit dem PR des fertigen Projekt-Branches nach `staging`.

Abnahmekriterien:
- Build in Debug und Release ist fehlerfrei, die volle Testsuite ist grün (bekannt instabile Tests aus dem
  Ausgangszustand – Off-Air-Bild bei Live-TV, Live-TV-Clipblock-Zeile, Sendeplan-Clipfüllblock – nach
  Repository-Regel einzeln wiederholt und berichtet, kein Test deaktiviert oder abgeschwächt).
- Der CI-äquivalente Lauf der Pflicht-Jobs der PR-CI nach `staging` ist lokal fehlerfrei und im Abnahmebericht
  belegt.
- Die Auswertung der Breaking Changes ist je Breaking Change dokumentiert (betroffen ja/nein, Maßnahme).
- Verbleibende Veraltet-Hinweise sind behoben oder begründet dokumentiert.
- Unverändertes serverseitiges Berechtigungsverhalten ist durch Tests belegt, die nicht angemeldete und nicht
  berechtigte Zugriffe auf geschützte Schnittstellen abweisen.
- Entsteht eine Migration, ist sie begründet und in der Backup-Datenstruktur samt Alt-Backup-Regressionstest
  gegen echtes SQLite berücksichtigt.

**Abhängigkeiten:** 2

**Betroffene Bereiche:** Anmeldung und Benutzerverwaltung, Berechtigungen, Web-Schnittstellen, Benutzeroberfläche, Client-Bibliothek

### Schritt 6: Auslieferung und Auto-Update unter .NET 11 verifizieren

**Beschreibung:** Endanwender sollen auch nach der Migration lauffähige Releases erhalten und bestehende
Installationen per Auto-Update auf die .NET-11-Version aktualisieren können. Da Schritt-Branches die Staging-CI
und den Release-Workflow nicht auslösen, werden deren Paketierungsschritte lokal mit dem festgelegten SDK
nachgestellt. Folgendes wird geprüft:
- Die eigenständigen Publish-Pakete (ohne vorinstallierte Laufzeit) für Windows (x64) und Linux (x64) werden mit
  denselben Befehlen wie in der gemeinsamen Build-Aktion erzeugt. Beide enthalten die nativen Bibliotheken für
  SQLite und Bildverarbeitung der jeweiligen Plattform.
- Das Windows-Paket startet lauffähig. Belegt werden mindestens ein Start mit Datenbankanlage, Anmeldung und
  Bilderzeugung.
- ZIP-Archive, `release-metadata.json` und `update.json` werden vollständig und im erwarteten Format erzeugt
  (Version, Prüfsummen, Größen, Verweise je Paket).
- Update-Pfad von der Vorversion: Eine Installation mit dem Windows-Paket des letzten .NET-10-Releases und
  vorhandenen Daten wird auf das neue Paket aktualisiert. Die Datensicherung vor dem Update wird erstellt, die neue
  Version übernimmt den Datenbestand ohne Verlust, und die Sicherung lässt sich mit der neuen Version
  wiederherstellen.
- Das Werkzeug für den Abdeckungsbericht der CI läuft allein mit .NET 11.
- Der Reparaturpfad des Release-Workflows, der fehlende Assets eines bereits veröffentlichten Releases aus dessen
  Tag neu baut, funktioniert mit dem 11er-SDK auch für ein Tag aus der .NET-10-Zeit. Das wird durch lokales
  Nachstellen des Paketbaus für das letzte .NET-10-Tag mit dem neuen SDK belegt.

Zusätzlich müssen die Sicherheitsprüfung (Abhängigkeits-Audit, Secret-Scan), die Lizenzprüfung aller
Abhängigkeiten des Endstands und die wöchentliche Paketprüfung mit dem neuen Stand fehlerfrei laufen; ihre
Befehlsfolgen werden lokal nachgestellt. Abweichungen in diesen Abläufen, die durch die Migration entstehen, werden
behoben.

Der Release-Workflow selbst wird nur durch einen Push auf `main` oder ein Versions-Tag ausgelöst. Er läuft
produktiv daher erst mit der im Repository bereits etablierten, automatisierten Promotion von `staging` nach
`main` bzw. mit dem nächsten Versions-Tag. Das ist ein regulärer, bestehender Ablauf und keine durch diese
Migration neu eingeführte Prüfung. Seine Paketierungslogik ist durch die oben genannte lokale Nachstellung
abgesichert. Zusätzlich nutzt die Staging-CI beim RC-Pre-Release dieselbe Build-Aktion. Tritt beim produktiven Lauf
dennoch ein Fehler auf, wird er wie bei jeder anderen Änderung in einem Folge-Commit auf `staging` bzw. `main`
behoben.

Einige Nachweise lassen sich strukturell erst nach Abschluss dieses Projekts erbringen, weil lokal keine
Linux-Umgebung zur Verfügung steht und die CI nur durch den PR des fertigen Projekt-Branches nach `staging` und
den anschließenden Merge ausgelöst wird. Sie sind deshalb kein Abnahmekriterium dieses Schritts. So hat es der
Anwender bestätigt. Damit sie nicht übersehen werden, erhalten die Release Notes einen kurzen Abschnitt „Nach der
Migration zu beobachten“ mit genau diesen drei Punkten:
- Start des Linux-Pakets aus dem RC-Pre-Release (Datenbankanlage, Anmeldung, Bilderzeugung).
- Echtes Auto-Update einer Testinstallation mit aktivierten Vorabversionen vom letzten .NET-10-Release auf das
  RC-Pre-Release.
- Auswertung der Remote-CI-Läufe auf den Linux-Runnern: PR-CI des PR nach `staging` und Staging-CI nach dem
  Merge.

Zuständig für diese Punkte ist, wer den PR nach `staging` öffnet und begutachtet bzw. die Promotion nach `main`
durchführt. Nach dem bestehenden Ablauf des Repositories ist das der Anwender, nicht dieser Schritt.

Die Installations- und Betriebsdokumentation für Server und Endanwender wird geprüft und angepasst, wenn sich
Voraussetzungen geändert haben. Die Release Notes beschreiben die Migration auf .NET 11 abschließend und
vollständig. Dazu gehören offene Folgepunkte, etwa eine nicht durchgeführte Serilog-Anhebung, sowie der Abschnitt
„Nach der Migration zu beobachten“.

Abnahmekriterien:
- Build in Debug und Release ist fehlerfrei, die volle Testsuite ist grün (bekannt instabile Tests aus dem
  Ausgangszustand – Off-Air-Bild bei Live-TV, Live-TV-Clipblock-Zeile, Sendeplan-Clipfüllblock – nach
  Repository-Regel einzeln wiederholt und berichtet, kein Test deaktiviert oder abgeschwächt).
- Der CI-äquivalente Lauf der Pflicht-Jobs der PR-CI nach `staging` ist lokal fehlerfrei und im Abnahmebericht
  belegt.
- Publish-Pakete für beide Plattformen sind erzeugt und enthalten die nativen Bibliotheken. Das Windows-Paket ist
  mit Datenbankanlage, Anmeldung und Bilderzeugung lauffähig belegt.
- Release-Metadaten und Update-Beschreibung sind vollständig und korrekt.
- Der Update-Pfad vom letzten .NET-10-Release ist lokal belegt, einschließlich Datensicherung vor dem Update und
  Wiederherstellung mit der neuen Version.
- Abdeckungsbericht-Werkzeug und Reparaturpfad des Release-Workflows sind mit dem 11er-SDK lokal belegt.
- Sicherheits-, Lizenz- und Paketprüfungen laufen fehlerfrei.
- Installations- und Betriebsdokumentation sowie Release Notes sind aktualisiert. Die Release Notes enthalten den
  Abschnitt „Nach der Migration zu beobachten“ mit den drei Punkten Linux-Paketstart, echtes Auto-Update auf das
  RC-Pre-Release und Auswertung der Remote-CI-Läufe.

**Abhängigkeiten:** 2, 3, 4, 5

**Betroffene Bereiche:** Auslieferung und Release, Auto-Update, Sicherheits- und Lizenzprüfung, Installationsdokumentation, Release Notes

## Übersichtstabelle

| # | Titel | Abhängigkeiten | Betroffene Bereiche |
|---|-------|-----------------|----------------------|
| 1 | Build-Umgebung auf das .NET-11-SDK festlegen | Keine | Build-Umgebung, CI- und Release-Pipelines, Entwicklerdokumentation |
| 2 | Zielframework und Microsoft-Pakete auf .NET 11 umstellen | 1 | Projektstruktur und Paketabhängigkeiten, Webanwendung, Client-Bibliothek, Datenbankschema, Tests, CI-Pipelines, Lizenzprüfung |
| 3 | Logging auf der 11er-Linie absichern | 2 | Logging und Diagnose, Anwendungskonfiguration, Lizenzprüfung |
| 4 | Datenbankverhalten und Backup-Wiederherstellung unter EF Core 11 verifizieren | 2 | Datenhaltung und Datenbankschema, Datensicherung und Wiederherstellung |
| 5 | Anmeldung, Berechtigungen und Oberfläche auf Breaking Changes prüfen | 2 | Anmeldung und Benutzerverwaltung, Berechtigungen, Web-Schnittstellen, Benutzeroberfläche, Client-Bibliothek |
| 6 | Auslieferung und Auto-Update unter .NET 11 verifizieren | 2, 3, 4, 5 | Auslieferung und Release, Auto-Update, Sicherheits- und Lizenzprüfung, Installationsdokumentation, Release Notes |

Reihenfolge und Migrationsregel: Die Kette 1 → 2 → {3, 4, 5} → 6 ist zyklenfrei. Eine Migration kann in Schritt 2
(Modellvergleich) entstehen und nur ausnahmsweise in Schritt 4 (modelländernde Anpassung der Datenhaltung) oder
Schritt 5 (modelländernde Anpassung der Identity-Konfiguration). Schritt 2 ist gemergt, bevor die Schritte 3, 4
und 5 beginnen. Führen sowohl Schritt 4 als auch Schritt 5 eine Migration, werden sie nacheinander gemergt, und
der später gemergte erzeugt seine Migration nach dem Rebase neu. Damit bleibt `AGENTS.md` Abschnitt 3 einhaltbar.

## Offene Punkte

Keine.
