# Code-Review

## Ergebnis

**Status:** Keine Befunde

Endstandskontrolle nach der dritten Nachbesserungsrunde, code-relevanter Stand `0f2e252`. Die beiden früheren
Code-Review-Runden liegen als `review-code.1.md` und `review-code.2.md` vor. Diese Datei ergänzt sie um den
Endstand; sie schreibt die früheren Berichte nicht um.

Wichtig zur Einordnung: Diese Endstandskontrolle wurde nicht durch einen frischen Subagenten erstellt. Die aktuelle
Devin-CLI-Umgebung darf Subagenten nur auf ausdrückliche Nutzeranweisung starten; eine solche Anweisung lag nicht vor.
Sie ist deshalb eine direkte, dokumentierte Konsolidierung durch den fortsetzenden Agenten und ersetzt nicht die
projektseitige unabhängige Abnahme nach `AGENTS.md` §4. Die fachlich unabhängigen Gegenproben der dritten Plan-Review
(`review.md`) werden ausdrücklich als Beleg herangezogen, nicht als eigene neue unabhängige Prüfung ausgegeben.

## Bewertung der früheren Befunde im Endstand

| Früherer Befund | Endstand |
|---|---|
| `review-code.2.md` Befund 1/2: BL0013-Abonnements wirkungslos beziehungsweise nicht idiotisch | Behoben. Es gibt in `VideoWebPlayer` keine `AuthenticationStateChanged`-Abonnements und keine direkten `GetAuthenticationStateAsync()`-Aufrufe in den geprüften Komponenten/ViewModels mehr. Stattdessen verwenden 24 Stellen das kaskadierende `Task<AuthenticationState>`-Muster. Die dritte Plan-Review belegt die Wirksamkeit mit sechs bUnit-Gegenproben: Ohne Neuberechnung scheitern alle sechs Proben. |
| `review-code.2.md` Befund 3: wiederholte BL0016-`try`/`catch`-Blöcke | Behoben, soweit ohne Verhaltensänderung möglich. Zwölf gleichförmige Blöcke sind in `JSRuntimeExtensions` konsolidiert; allein der komplexere Mehraufruf-Fehlerpfad in `VideoPlayer.razor` blieb bewusst unverändert. Das ist im Handover begründet. |
| `review-code.2.md` Befund 4: Versionslinkung der IdentityModel-Pins | Behoben über die gemeinsame MSBuild-Eigenschaft `IdentityModelVersion` (`8.23.0`). |
| Dokumentationsbefunde aus `review-code.2.md`/`review.md` | In der Paketmatrix und im Handover nachgezogen. Sie betreffen keine Codeänderung. |

## Eigene Endstandsprüfung

- Statische Sichtprüfung der relevanten Endstandsdifferenzen seit `review-code.2.md` (`8ea0538`, `64007e0`,
  `a0e4215`, `0f2e252`): keine neue Produktlogik außerhalb der geplanten Analyzer-/Paketkorrekturen.
- Grep-Gegenprobe im Endstand:
  - `AuthenticationStateChanged`: 0 Treffer in `VideoWebPlayer`.
  - `GetAuthenticationStateAsync`: 0 Treffer in `VideoWebPlayer`.
  - `InvokeVoidIgnoringDisconnectAsync`/`InvokeIgnoringDisconnectAsync`: 15 Treffer einschließlich der zentralen
    Erweiterungsmethoden und ihrer Aufrufstellen.
- Die unabhängige dritte Plan-Review meldet für denselben Codestand zusätzlich: frischer Gate-3-Build Exit 0,
  `dotnet format` Exit 0, Sicherheitsaudit Exit 0, Paketgraph ohne `11.0.0`-Rest und ohne `Microsoft.*`-10.x-Rest,
  Publish beider RIDs mit Runtime `11.0.1` sowie wirksame BL0013-Gegenproben.

## Befunde

Keine neuen Befunde im Scope dieses Schritts.

## Nachtrag 2026-12-16: Testinfrastruktur nach Nutzeroption 3

Nach der Nutzerentscheidung für Option 3 wurde die wiederholte parallele OsInterface-Instabilität untersucht.
Die Änderungen sind ausschließlich Test-/Diagnoseartefakte; Produktionscode wurde nicht geändert. Direkt geprüft
wurden die vier betroffenen Testdateien, die Hilfsbasisklasse und die Stabilitätsdokumentation. Die Ursachen sind
nicht migrationsbedingt, sondern zeit-/lastabhängige Testinfrastrukturprobleme: verlorene Klicks im
Blazor-Circuit-Handover, durch den gehosteten Sendeplan-Worker verdrängte regellose Probedaten und ein zu früh
freigegebener Upload-Gate beim Backup-Navigationstest. Die Gegenprobe ist belastbar: Zieltests liefen nach der
Härtung wiederholt grün. Die vollständig parallele OsInterface-Endlane lief danach einmal vollständig grün
(431 bestanden, 2 übersprungen, 0 fehlgeschlagen, 433 gesamt, Exit 0); der zusätzliche Debug-Gesamtlauf ist in
`test-results.md` dokumentiert.

## Hinweise außerhalb des Scopes

- `VideoPlayer.razor` deklariert `DisposeAsync()` ohne `@implements IAsyncDisposable`. Das ist vorbestehend,
  wird von der ausgelieferten Analyzer-Version nicht gemeldet und ist bewusst als separates Issue empfohlen.
- Beim Start mit einer frischen Datenbank kann der vorbestehende `UX_Setups_SingleRow`-Parallelitätsbefund in den
  Logs erscheinen. Er ist in net10 und net11 reproduzierbar, nicht Teil dieser Migration und gehört in einen
  separaten Auftrag.
