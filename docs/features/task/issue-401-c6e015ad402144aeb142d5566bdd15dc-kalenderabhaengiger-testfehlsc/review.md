# Plan-Review (Schritt 7) — Issue #401

**Status: Vollständig umgesetzt**

Geprüft: uncommittete Änderungen im Arbeitsbaum gegen `plan.md` und `requirement.md`. Reine Prüfung, keine Änderungen außer diesem Bericht.

## 1. Umsetzung der Planpunkte

| Planpunkt | Ergebnis |
|---|---|
| In-Season-Test `GetGenreMaterialOptions_InSeasonGenre_ListedWithoutWindowLabel` | ✅ Exakt nach Bauplan (plan.md Abschnitt 2): ±1-Tages-Fenster relativ zu `DateTime.UtcNow.Date`, eigener Fixture-Name `rule-options-in-season`, Array-Assertion `["Immer", "Weihnachten"]`, Platzierung direkt neben dem Out-of-Season-Test |
| Optionaler Boundary-Test | ✅ Umgesetzt als `[Theory]` mit beiden Grenzfällen (`InlineData(0/1)`), statischer Direktaufruf von `GenreCanonicalResolver.BuildOptions` mit injiziertem `now` — wie in plan.md Abschnitt 3 vorgesehen |
| Out-of-Season-Bestandstest unverändert | ✅ Diff zeigt nur additive Änderungen |
| Stil/Konventionen | ✅ Namensschema `Methode_Szenario_Ergebnis`, `TestContext.Current.CancellationToken`, `using var fixture`, ausschließlich `UtcNow`, Kommentar zur Race-Begründung vorhanden |
| Scope (nur `ProgramRuleServiceTests_GenreMaterial.cs` fachlich) | ✅ `git diff --stat`: nur Testdatei (+33) und `todo.md` (Orchestrator-Buchführung). Kein Produktivcode im Diff |

## 2. Fachliche Korrektheit gegen `GenreCanonicalResolver.cs`

- **In-Season-Test:** `includeWindow` (Zeile ~110) verlangt beide Grenzen **und** `!IsVisible`. Fenster gestern..morgen ⇒ `IsVisible` wahr ⇒ nackter Name. Erwartung korrekt. Sortierung `"Immer"` vor `"Weihnachten"` (OrdinalIgnoreCase) korrekt.
- **Boundary-Theory gegengerechnet:** Genre 10.06.–11.06.2026, `now` = jeweilige Grenze +12 h.
  - Fall 0: `date` = 10.06.; `start <= date` ist Gleichheit ⇒ inklusiv erfüllt; `end` (11.06.) ≥ `date` ⇒ keine Jahresweiterschiebe. Sichtbar ⇒ kein Label. ✅
  - Fall 1: `date` = 11.06.; `end` (11.06. 00:00) ist nicht `< date` ⇒ Schiebeschleife greift nicht; `end >= date` per Gleichheit inklusiv erfüllt. Sichtbar ⇒ kein Label. ✅
  - Feste Daten sind hier unschädlich, weil `now` injiziert wird — voll deterministisch, wie im Plan begründet.
  - Technisch zulässig: `InternalsVisibleTo VideoWebPlayer.Tests` ist in `VideoWebPlayer.csproj:15` vorhanden; `Genre`-Entity und `BuildOptions` sind erreichbar.
- **Probeausführung:** `dotnet test --filter "FullyQualifiedName~InSeasonGenre|FullyQualifiedName~GenreOnWindowBoundary"` ⇒ 4/4 grün (Debug).

## 3. Datumsstabilität

Die Argumentation hält: Inklusive Grenzen (`start <= date && end >= date`) plus ±1-Tages-Fenster relativ zu `UtcNow.Date` überstehen einen Mitternachtswechsel während des Laufs (am Folgetag D+1 ist `end` = D+1 weiterhin per Gleichheit erfüllt). Ein Fehlschlag erforderte einen Lauf über zwei Mitternächte (>24 h) — bei sekundenschnellen Tests praktisch ausgeschlossen. Zeitbasis ausschließlich UTC, wie gefordert.

## 4. Negativprobe: nur Mutation 1 durchgeführt — Bewertung

Der Plan (Abschnitt 4.2) verlangt ausdrücklich nur „**mindestens eine**, idealerweise beide" Mutationen. Die Durchführung von Mutation 1 allein ist damit **plankonform und für die Abnahme hinreichend**:

- Mutation 1 (Label-Invertierung) lässt neben dem In-Season-Haupttest auch die Boundary-Theory fehlschlagen (in-season-Genre erhält plötzlich ein Label) — die Boundary-Tests sind damit nachweislich nicht wirkungslos.
- Die spezifische Schutzrichtung der Boundary-Theory (Inklusivitätsbruch, Mutation 2) ist zwar nicht empirisch falsifiziert, aber trivial per Inspektion verifizierbar: An beiden Grenzen herrscht Gleichheit; strikte `<`/`>`-Vergleiche machen das Genre zwingend unsichtbar ⇒ Label erscheint ⇒ Assertion bricht. Es gibt keinen denkbaren Pfad, auf dem die Theory bei Mutation 2 grün bliebe.

**Fazit:** Mutation 2 ist nicht zwingend nachzuholen. Empfehlung (nicht blockierend): Wer die Gelegenheit hat, kann sie in einer späteren Runde als zusätzliche Absicherung mitlaufen lassen — Pflicht ist sie nicht.

## 5. Scope-Verstöße

Keine. Nur Testcode geändert; Produktivdatei `GenreCanonicalResolver.cs` ist im Diff nicht enthalten (Mutationen sauber zurückgenommen).

## Hinweise

- Die thematische Passung des direkten Resolver-Tests in der Service-Testklasse war im Plan als Diskussionspunkt vorweggenommen; der Klassenkommentar nennt „season visibility" ausdrücklich als Thema — die Aufnahme ist damit vertretbar und dokumentiert.
- Volle Testsuite/Release-Build sowie die Abnahme durch einen anderen Agenten (AGENTS.md Abschnitt 4) sind nicht Teil dieses Plan-Reviews.
