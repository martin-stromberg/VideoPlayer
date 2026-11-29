# Offene Aufgaben

Erstellt am: 2026-11-29
Abbruchgrund: Maximale Iterationsanzahl erreicht

Die folgenden Aufgaben konnten im automatisierten Zyklus nicht abgeschlossen werden
und müssen manuell oder in einem erneuten Lauf bearbeitet werden.

## Offene Planelemente

Keine. (`review.md`: Vollständig umgesetzt.)

## Code-Review-Befunde

- [x] `PathBaseUrlConventionTests.cs` — falsch-positive Fläche: Die Attribut-Alternative
  `(?:src|srcset|href|action|poster|data)\s*=\s*['"]/` in `RazorPattern` (Z. 47) und
  `WebAssetPattern` (Z. 57) hat keine linke Wortgrenze; `variable = "/x"` (z. B.
  `metadata = "/pfad"`, `location = '/x'` als lokale Variable) wird fälschlich als
  Verstoß gemeldet. Empfehlung des Reviews: Lookbehind `(?<![\w-])` vor die Alternation
  setzen und die Restfläche im `<remarks>`-Block dokumentieren.
  (Quelle: `review-code.md`, Befund 1 — niedrige Schwere)
  → Erledigt in Commit `66a7bef`: Lookbehind gesetzt, Restfläche in `<remarks>`
  dokumentiert, Regressionstheorien + Mutationsprobe (siehe aktualisiertes
  `review-code.md`).

## Usability-Befunde

Keine. (`review-usability.md`: Keine Befunde.)

## Fehlgeschlagene Tests

Keine. (`test-results.md`: Keine Fehler — beide Lanes grün, 2 Flaker einzeln wiederholt
und bestanden, reale E2E-Abnahme per Proxy-Simulation bestanden.)
