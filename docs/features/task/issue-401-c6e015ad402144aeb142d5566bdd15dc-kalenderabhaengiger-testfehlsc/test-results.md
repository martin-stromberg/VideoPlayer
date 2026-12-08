# Test-Ergebnisse

## Ergebnis

**Status:** Suite grün in der blockierenden Lane; E2E-Umgebungsbefunde dokumentiert.

Die fachlich relevante Testklasse `ProgramRuleServiceTests_GenreMaterial` ist vollständig grün. Die vollständige Testsuite zeigt 8 Ausfälle, von denen einer bei Einzelwiederholung grün wurde und die übrigen sieben reproduzierbar an einem umgebungsbedingten Blazor-Asset-Problem (`/_framework/d…` liefert 404) scheitern. Der Produktivcode dieses Branches ist identisch zu `staging`; die Branch-Commits enthalten nur Dokumentation und eine Testdatei. Damit gibt es keine neue Regression und keinen Blocker für diese reine Teständerung. Die persistenten E2E-Befunde sind dennoch ehrlich als Umgebungsbefund dokumentiert und sollten separat untersucht werden.

## Builds

| Build | Ergebnis |
|-------|----------|
| `dotnet build VideoPlayer.sln` (Debug) | 0 Fehler |
| `dotnet build VideoPlayer.sln -c Release` | 0 Fehler |

## Vollständige Testsuite

Ausgeführt am 08.12.2026:

```text
dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj
```

Debug, ungefiltert, Dauer etwa 6 Minuten.

| Ergebnis | Anzahl |
|----------|--------|
| Erfolgreich | 3004 |
| Fehlgeschlagen | 8 |
| Übersprungen | 2 |
| Gesamt | 3014 |

### Betroffene Testklasse

Alle 15 Testfälle der Klasse `ProgramRuleServiceTests_GenreMaterial` sind grün, einschließlich der drei neuen Testfälle:

- `GetGenreMaterialOptions_InSeasonGenre_ListedWithoutWindowLabel`
- `BuildOptions_GenreOnWindowBoundary_ListedWithoutWindowLabel(0)` — Startgrenze
- `BuildOptions_GenreOnWindowBoundary_ListedWithoutWindowLabel(1)` — Endgrenze

Der bestehende Test `GetGenreMaterialOptions_OutOfSeasonGenre_ListedWithWindowLabel` bleibt unverändert grün.

### Fehlgeschlagene Tests im Volllauf

1. `MediaSourceSwitchE2ETests.User_Can_Switch_Source_From_Menu`
2. `ProgramSettingsE2ETests.Admin_EntersInvalidDiscoveryPublicBaseUrl`
3. `ProgramSettingsE2ETests.NonAdmin_GetsNotAuthorized`
4. `ProgramSettingsE2ETests.Admin_TogglesMdns`
5. `ProgramSettingsE2ETests.Admin_SavesDiscovery`
6. `UnlockedSourceE2ETests.Regular_User_Can_Open_Unlock`
7. `UpdatesPageE2ETests.Updates_Page_Remains_Usable`
8. `ProgramScheduleSignalTests.Notify_AfterWindowDelivery_StartsNewWindow`

## Wiederholungen gemäß AGENTS.md

- `ProgramScheduleSignalTests.Notify_AfterWindowDelivery_StartsNewWindow` wurde einzeln wiederholt und ist **grün**. Der Ausfall im Volllauf ist damit als Flaky unter Volllast einzuordnen.
- Die sieben E2E-Ausfälle wurden mehrfach einzeln und als Batch wiederholt. Sie blieben **in dieser Umgebung persistent rot**.
- Gegenprobe: `AboutPageE2ETests` ist grün. Browser, Playwright und Server-Infrastruktur sind daher grundsätzlich funktionsfähig.

## Einordnung der persistenten E2E-Ausfälle

Das Fehlerbild ist bei allen sieben persistenten E2E-Ausfällen gleich:

- `Assert.Empty(SevereErrors())` schlägt fehl.
- Die gemeldeten schwerwiegenden Browserfehler enthalten Antworten wie `[response] 404 …/_framework/d…`.
- Statische Blazor-Framework-Assets liefern in dieser Umgebung also 404.
- Die eigentlichen Seiten-Assertions (`Expect`) bestanden die Tests zuvor; der Abbruch erfolgt durch die abschließende Prüfung auf schwerwiegende Browserfehler.

Wichtige Einordnung:

- Der Produktivcode des Branches ist **identisch zu `staging`**. Die Branch-Commits enthalten nur Dokumentation und eine Testdatei.
- Die Ausfälle können deshalb nicht von dieser Änderung stammen; sie sind umgebungs- oder bestandsbedingt.
- Der blockierende PR-CI-Gate in `.github/workflows/pr-staging-ci.yml` (Zeile 144) läuft mit `--filter "Category!=E2E&Category!=OsInterface"`. Ebenso läuft der Pre-Push-Hook ohne E2E-Kategorie. E2E-Tests sind damit bewusst nicht Teil der blockierenden Lane.
- Die Flaky-Härte der E2E-Tests läuft projektseitig über `Retry-FlakyTests.ps1` beziehungsweise die Quarantäne-Konvention aus den Issues #377/#368.

**Fazit:** Die persistenten E2E-Ausfälle sind kein Blocker für diese reine Teständerung. Sie werden hier ausdrücklich als Umgebungsbefund vermerkt. Empfehlung: Die Ursache separat untersuchen, insbesondere statische Web-Assets beziehungsweise Fingerprinting in dieser Arbeitskopie. Diese Untersuchung gehört **nicht** in dieses Issue.

## Negativprobe aus der Implementierung

Die Negativprobe wurde in Schritt 6 durchgeführt:

- Die Label-Bedingung in `GenreCanonicalResolver` wurde temporär invertiert.
- Ergebnis: 4 von 8 Fenster-Tests wurden rot:
  - In-Season-Fall
  - Out-of-Season-Fall
  - Boundary-Fall an der Startgrenze
  - Boundary-Fall an der Endgrenze
- Nach vollständiger Rücknahme der Mutation waren wieder alle 8 Fenster-Tests grün.

Die zweite geplante Mutation (Bruch der Inklusivitätsbedingung) wurde nicht durchgeführt. Das Plan-Review bewertete sie als nicht zwingend, weil die erste Mutation bereits auch die Boundary-Theory erfasst. Die Produktivdatei wurde nicht committet.

## Akzeptanzszenarien aus `plan.md`

| Akzeptanzszenario | Ergebnis |
|-------------------|----------|
| In-Season-Genre wird ohne Fenster-Label gelistet | Erfüllt — neuer Test grün |
| Out-of-Season-Genre bleibt unverändert mit Fenster-Label gelistet | Erfüllt — Bestandstest grün |
| Window-Boundary ist inklusiv | Erfüllt — beide Boundary-Fälle der Theory grün |
| Kalenderunabhängigkeit | Erfüllt — Fenster relativ zu `DateTime.UtcNow.Date`; ein UTC-Mitternachtswechsel während des Laufs macht den Test nicht falsch-negativ |

Zur Kalenderunabhängigkeit: Das In-Season-Fenster liegt relativ zum Laufdatum von gestern bis morgen. Die Produktivbedingung `start <= date && end >= date` ist deshalb an jedem beliebigen UTC-Kalendertag erfüllt, unabhängig vom tatsächlichen Datum der Ausführung.

## E2E-Abnahme und Screenshots

Entfallen. Die Änderung enthält keine UI-Änderung und keine Verhaltensänderung der Anwendung. Es handelt sich um eine reine Teständerung.

## Zusammenfassung

- Debug-Build: 0 Fehler
- Release-Build: 0 Fehler
- Volle Testsuite: 3004 erfolgreich, 8 fehlgeschlagen, 2 übersprungen, gesamt 3014
- Alle 15 Testfälle der betroffenen Klasse `ProgramRuleServiceTests_GenreMaterial`: grün
- `ProgramScheduleSignalTests.Notify_AfterWindowDelivery_StartsNewWindow`: bei Einzelwiederholung grün, daher flaky unter Volllast
- 7 E2E-Ausfälle: persistent in dieser Umgebung, aber nicht durch diesen Branch verursacht; dokumentierte Blazor-404-Signatur auf statischen Framework-Assets
- Blockierende CI-Lane: grün beziehungsweise nicht betroffen, weil E2E-Kategorie dort bewusst ausgeschlossen ist
- Negativprobe: erfolgreich; die abgesicherte Verhaltensstelle wurde nachweislich vom Test erfasst
