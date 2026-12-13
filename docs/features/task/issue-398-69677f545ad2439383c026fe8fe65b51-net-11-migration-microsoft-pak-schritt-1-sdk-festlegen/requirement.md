# Nachbesserung Entwicklungsschritt 1: Debug-Hot-Reload und Sicherheits-Patch-Anhebung

## Fachliche Zusammenfassung

Die Nachbesserung behebt zwei Abweichungen von der Anforderung des Entwicklungsschritts 1 („Build-Umgebung auf das .NET-11-SDK festlegen“). Erstens soll der Debug-Build mit dem .NET-11-SDK so konfiguriert werden, dass die volle Testsuite (`dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj`, Debug) ohne laufendes `dotnet watch` vollständig grün ist. Dazu wird das neu mitgelieferte Hot-Reload-Verhalten im Debug-Build projektweit unterbunden, ohne Tests anzupassen. Zweitens werden die Pakete, die vier neu veröffentlichte Sicherheits-Advisories betreffen, innerhalb der `10.0.x`-Servicing-Linie angehoben, damit der CI-Job „static checks“ wieder grün wird. Das Zielframework bleibt `net10.0`.

## Fachlicher Scope

- **Verarbeitungseinheit:** Der Debug-Build der Anwendung (`VideoWebPlayer`, `VideoWebPlayer.Client`, `VideoWebPlayer.Tests`) und die in den Projektdateien referenzierten NuGet-Pakete.
- **Auslösende Ereignisse:** Ein Debug-Build (`dotnet build`, `dotnet test`) ohne laufendes `dotnet watch`. Für Teil 2 die Anhebung der Paketversionen durch den Entwickler.
- **Erwartete Wirkung:**
  - Die volle Debug-Testsuite ist vollständig grün, die 7 bisher fehlschlagenden Tests bestehen.
  - Im Debug-Build wird ohne `dotnet watch` kein Hot-Reload-Skript mehr angefordert, das als 404 fehlschlägt.
  - `dotnet list package --vulnerable` meldet keine der vier Advisories mehr (GHSA-47j5-f64q-w7xc, GHSA-jhxf-6qff-p2jg, GHSA-rqwp-67g9-2w53, GHSA-fq9x-gv3c-8fxr).
  - Der CI-Job „static checks“ ist wieder grün.
  - Build in Debug und Release ist fehlerfrei.
- **Umgang mit fehlenden Objekten:** Nicht zutreffend. Es werden keine fachlichen Objekte, Sitzungen oder Konfigurationen zur Laufzeit erzeugt oder benötigt.
- **Scope-Ausschlüsse:**
  - Kein Wechsel des Zielframeworks (`net10.0` bleibt, der TFM-Wechsel ist Entwicklungsschritt 2).
  - Keine Pakete der `11.x`-Linie, auch nicht als Transitivabhängigkeit, die über die Anhebung hinaus gezogen werden.
  - Keine Deaktivierung, Abschwächung oder Lockerung der betroffenen E2E-Tests, kein pauschales Tolerieren von 4xx-Antworten.
  - Keine Testcode-Workarounds und keine Umgebungsvariablen, die nur für den Testlauf gesetzt werden.
  - Keine Anhebung über die `10.0.x`-Linie hinaus, auch wenn andere Pakete veraltet sind und nicht von den Advisories betroffen sind.
  - Keine Änderung an der Hot-Reload-Funktion für echte lokale Entwicklung mit `dotnet watch`, soweit technisch vermeidbar.

## Betroffene Klassen und Komponenten

- **Datenmodellklassen:** keine.
- **Logikklassen / Services:** keine fachlichen Services. Betroffen ist die Build-Konfiguration.
- **Interfaces:** keine.
- **Enums:** keine.
- **UI-Komponenten / Controller:** keine Änderung am Code. Die Hot-Reload-Anpassung wirkt auf die ausgelieferten Debug-Assets des Browser-Clients.
- **Build-Konfiguration (neu oder geändert):**
  - `VideoWebPlayer/VideoWebPlayer.csproj` (Hot-Reload-Eigenschaft und PackageReferences)
  - `VideoWebPlayer.Client/VideoWebPlayer.Client.csproj` (PackageReferences)
  - `VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` (PackageReferences)
  - Falls vorhanden oder sinnvoll: `Directory.Build.props` für eine projektweite Eigenschaft
- **Tests:**
  - Bestehende Tests: `ProgramSettingsE2ETests`, `UpdatesPageE2ETests.Updates_Page_Remains_Usable_On_Mobile_Viewport`, `MediaSourceSwitchE2ETests.User_Can_Switch_Source_From_Menu_And_Sees_Only_Selected_Source_Titles`, `UnlockedSourceE2ETests.Regular_User_Can_Open_Unlock_Source_And_Only_Unlocked_Entries_Are_Shown` (unverändert, nur als Abnahmekriterium).
  - Die volle Testsuite (Debug und Release) dient als Regressionsnachweis.
  - Ein Nachweis, dass Paketanhebung keine Verhaltensänderung auslöst, geschieht durch die bestehende Testsuite.

## Implementierungsansatz

- **Teil 1, Hot-Reload:**
  - Laut Abnahmeprüfung wirkt im Debug-Build die MSBuild-Eigenschaft `EnableHotReloadInRuntimeConfigDevFile`. Mit `false` ist die Testsuite grün (7/7). Diese Eigenschaft ist also der belegte Ansatz.
  - Zu klären ist, ob sie projektweit ausschließlich im Debug-Build gesetzt wird, so dass Release unverändert bleibt.
  - Zu klären ist, ob sie nur für Läufe ohne `dotnet watch` wirkt oder unabhängig davon. Hot Reload mit `dotnet watch` soll nach Möglichkeit erhalten bleiben. Eine Bedingung auf die von `dotnet watch` gesetzten Laufzeitinformationen ist eine denkbare Option, muss aber geprüft werden.
  - Die Eigenschaft wird in der Projektdatei der Anwendung oder in `Directory.Build.props` gesetzt, je nach Geltungsbereich.
- **Teil 2, Paketanhebung:**
  - Betroffene Pakete mit `dotnet list package --vulnerable` (und Advisory-Details) identifizieren.
  - Ziel ist die niedrigste Version in der `10.0.x`-Linie, die alle vier Advisories behebt. Die Vermutung `10.0.16` ist anhand der Advisory-Daten zu bestätigen, nicht anzunehmen.
  - Betroffen sind laut Anforderung u. a. Microsoft-Pakete der `10.0.15`-Linie (z. B. `Microsoft.AspNetCore.*`, `Microsoft.EntityFrameworkCore.*`, `Microsoft.Extensions.*`). Ob auch Drittpakete betroffen sind, ist noch nicht belegt.
  - Die Anhebung ist rein versionsbezogen. Zu prüfen: Release Notes der neuen Patch-Version, Lizenz unverändert, Build in Debug und Release, volle Testsuite.
- **Dokumentation:**
  - Die Abweichung vom ursprünglichen Schrittauftrag (Paket-Patch-Anhebung im Entwicklungsschritt 1) sowie die Begründung (vom Anwender entschiedene Vorziehung wegen neu veröffentlichter Advisories) sind in den Release Notes und im projektweiten Handover festzuhalten.

## Konfiguration

Nicht konfigurierbar. Die Hot-Reload-Eigenschaft ist eine feste Build-Einstellung im Projekt, keine Laufzeitoption. Die Paketversionen sind feste Projektabhängigkeiten. Es gibt keine Einstellungsebene für Anwender.

## Offene Fragen

1. **Hot-Reload, Geltungsbereich:** Soll die Eigenschaft nur im Debug-Build gelten (Release unverändert) und unabhängig von `dotnet watch`, oder nur, wenn `dotnet watch` nicht läuft? Die zweite Variante bewahrt Hot Reload in der lokalen Entwicklung, ist aber technisch aufwendiger. Entscheidung durch den Anwender oder Prüfer erforderlich.
2. **Paketliste und Zielversion:** Welche genauen Pakete und Transitivabhängigkeiten sind betroffen, und ist `10.0.16` für alle vier Advisories ausreichend? Muss anhand von `dotnet list package --vulnerable` und der Advisory-Daten bestätigt werden.
3. **Verhaltensänderung durch Patch:** Gibt es in den Release Notes der neuen Patch-Version Verhaltensänderungen, die die Anwendung oder die Tests betreffen könnten? Muss geprüft werden.
4. **Lizenzprüfung:** Ist die Lizenz der neuen Patch-Versionen unverändert (Prüfung durch den Lizenz-Check-Skill oder manuell)?
5. **Dokumentation:** Wo genau im Projekt sollen die Abweichungen dokumentiert werden (Release Notes Abschnitt, projektweites Handover-Dokument)? Vorgabe aus der Anforderung ist ausreichend, die konkrete Stelle ist festzulegen.
6. **Vorlage in `docs/features.md`:** Die in der Vorgabe genannte Datei `docs/features.md` existiert im Repository nicht. Der Projektkontext wurde daher aus den Projektdateien unter `docs/features/` und den Projektdokumenten abgeleitet.
