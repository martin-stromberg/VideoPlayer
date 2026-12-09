# Planprüfung — Issue #401 (Schritt 5b)

**Status: Plan vollständig**

Geprüft: `plan.md` gegen `requirement.md` und den realen Code. Keine Änderungen außer diesem Bericht.

## 1. Abdeckung der Anforderungen und Akzeptanzkriterien

| Anforderung / Akzeptanzkriterium | Abgedeckt |
|---|---|
| In-Season-Absicherung datumsunabhängig (Kern) | Ja — neuer Test `GetGenreMaterialOptions_InSeasonGenre_ListedWithoutWindowLabel` mit Fenster gestern..morgen (plan.md Abschnitt 2) |
| Out-of-Season-Test bleibt erhalten/grün | Ja — Bestandstest bleibt unverändert, ist seit `b5f9604` relativ und grün (verifiziert im Code, Zeilen 227–243) |
| Kalenderunabhängigkeit (keine festen Fenster) | Ja — relatives ±1-Tage-Fenster; der optionale Boundary-Test injiziert `now` explizit und ist dadurch trotz fester Daten wanduhrunabhängig |
| Beidseitige Absicherung in/out of season | Ja — Haupttest (in) plus Bestandstest (out); optionaler Boundary-Test sichert zusätzlich die inklusive Grenzsemantik |
| Volle Testsuite grün, Build Debug+Release | Ja — DoD in Abschnitt 4.3 übernommen |
| Negativprobe | Ja — zwei konkrete, realistische Mutationen (Abschnitt 4.2) mit korrekten Fehlschlag-Erwartungen und Rücknahme-Anweisung |

## 2. Stichproben-Verifizierung der technischen Annahmen im Code

- **`GenreCanonicalResolver.cs:25-42` (IsVisible):** Deckt sich exakt mit der Beschreibung — inklusive Grenzen `start <= date && end >= date` (Zeile 41), Jahresweiterschiebe-Schleife (Zeilen 36–40), `null`-Grenzen ⇒ dauerhaft sichtbar. ✅
- **`GenreCanonicalResolver.cs:104-110` (Label-Bedingung):** `includeWindow` verlangt beide Grenzen gesetzt **und** `!IsVisible` — die Kernannahme des Plans („komplettes Fenster, aber in-season ⇒ nackter Name") ist korrekt. ✅
- **`BuildOptions` (Zeilen 92–98):** statisch, `now` als Parameter — der optionale direkte Resolver-Test ist damit ohne Service/Datenbank möglich. `InternalsVisibleTo VideoWebPlayer.Tests` ist in `VideoWebPlayer.csproj:15` gesetzt, der Zugriff auf die `internal`-Klasse kompiliert also. ✅
- **Sortierung:** `OrderBy(o => o.Name, StringComparer.OrdinalIgnoreCase)` (Zeile 97) — `"Immer"` vor `"Weihnachten"` stimmt. ✅
- **`ProgramRuleServiceTests_GenreMaterial.cs`:** `AddGenreAsync`-Signatur (Zeilen 32–33) exakt wie im Plan verwendet (`start`/`end` optional, werden in `Genre.StartDate`/`EndDate` geschrieben, Zeile 40). `SetupAsync`-Tupel passt. Bestandstest (Zeilen 227–243) entspricht der Beschreibung inkl. en dash. ✅
- **Mitternachts-/Datumsstabilität:** stichhaltig. Das ±1-Fenster toleriert einen UTC-Mitternachtswechsel während des Laufs: `end` (D+1) ist am Folgetag wegen Inklusivität noch `>= date` (D+1); ein Kippen erforderte date ≥ D+2, also >24 h Laufzeit — praktisch ausgeschlossen. Die Argumentation gegen einen Service-Level-Boundary-Test (`start = end = heute`) ist korrekt: Nach Mitternacht schiebt die Jahresschleife das Fenster weg, der Test würde genau die zu beseitigende Fehlerklasse reproduzieren. Die Verlagerung auf den statischen Resolver-Aufruf mit injiziertem `now` löst das sauber. ✅
- **Negativprobe-Erwartungen gegengeprüft:** Mutation 1 (Invertierung von `!IsVisible` in Zeile 110) lässt in-season-Genres labeln und out-of-season-Genres ungelabelt — beide Tests schlagen fehl, wie behauptet. Mutation 2 (strikte statt inklusiver Grenzen) trifft nur den Boundary-Test; das ehrliche Benennen, dass der ±1-Haupttest dabei grün bleibt, ist korrekt und kein Mangel. ✅

## 3. Scope-Begrenzung

- Einzige geänderte Datei ist eine Testdatei; kein Produktivcode, keine Migration, keine UI, keine neuen Abhängigkeiten — konform zu den Scope-Ausschlüssen der requirement.md. ✅
- TimeProvider-Injektion und Konventionsfestlegung sind explizit ausgeschlossen und als nicht blockierend eingeordnet — korrekt. ✅
- Die temporären Mutations des Produktivcodes für die Negativprobe werden ausdrücklich nicht committet (Abschnitt 4.2/6). ✅

## 4. Testbedarf / Infrastruktur

- **Echtes SQLite:** `PairingTestDb` nutzt shared-in-memory-SQLite (`UseSqlite`, `inventory.md` Abschnitt 2.3) — die Fixture-Anforderung ist erfüllt, kein EF InMemory. ✅
- Eigener Fixture-Name `rule-options-in-season` vermeidet State-Bleed. ✅
- Kein fehlender Testbedarf erkennbar: Die beiden Kernfälle (in/out) plus optionaler Grenzfall sind abgedeckt; weitere Aspekte (hidden, alternates, Admin-Gate) sind bereits durch Bestandstests derselben Klasse gesichert und nicht Teil dieser Anforderung.

## 5. Kleinere Hinweise (keine Lücken, nicht blockierend)

- Der optionale Boundary-Test konstruiert `Genre` ohne `AlternateNames` — unproblematisch, da `EffectiveAlternateNames` null-sicher ist (`GenreCanonicalResolver.cs:113`).
- `Closes #401` im Commit ist korrekt; im Staging-Workflow schließt das Issue erst bei Promotion nach main — gewünscht gemäß globaler Regel.
- Die Optionalität des Boundary-Tests ist sauber begründet (thematische Passung); die Kernlieferung hängt nicht davon ab.

## Ergebnis

Der Plan deckt alle fachlichen Anforderungen und Akzeptanzkriterien ab, seine technischen Annahmen sind im Code verifiziert, der Scope ist korrekt begrenzt, Akzeptanzszenarien und Negativprobe sind überprüfbar und realistisch. **Plan vollständig** — Implementierung kann beginnen.
