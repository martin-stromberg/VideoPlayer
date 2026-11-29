# Bestandsaufnahme: Referenzimplementierung martin-stromberg/Softwareschmiede

Das Schwesterprojekt ist **nicht** lokal geklont; alle Artefakte wurden schreibgeschützt
per `gh api repos/martin-stromberg/Softwareschmiede/contents/...` vom Branch `main`
geholt (Stand 2026-11-29). Gesicherte Kopien liegen in diesem Verzeichnis:

- [referenz-sw-pr-staging-ci.yml](referenz-sw-pr-staging-ci.yml)
- [referenz-sw-staging-ci.yml](referenz-sw-staging-ci.yml)
- [referenz-sw-CI_CD.md](referenz-sw-CI_CD.md)
- [pr-pipeline-checks-referenz.svg](pr-pipeline-checks-referenz.svg)

## Referenz `ci-gate` (SW `pr-staging-ci.yml`, Z. 275–300)

```yaml
  ci-gate:
    name: ci gate
    # ... (ausführlicher Kommentarblock, s. Dateikopie)
    needs: [detect-backmerge, static-checks, build-and-test]
    if: always()
    runs-on: ubuntu-latest
    steps:
      - name: Evaluate result
        run: |
          if [[ "${{ needs.detect-backmerge.outputs.is_backmerge }}" == "true" ]]; then
            echo "Back-merge - static checks/build & test were skipped by design, nothing to gate on."
            exit 0
          fi
          if [[ "${{ needs.static-checks.result }}" != "success" || "${{ needs.build-and-test.result }}" != "success" ]]; then
            echo "::error::static checks or build & test did not succeed."
            exit 1
          fi
          echo "static checks and build & test both succeeded."
```

Eigenschaften: `if: always()` hebt das implizite `success()`-Gate von `needs:` auf;
kein `timeout-minutes`, kein `permissions:` auf Job-Ebene, Auswertung in einem
einzigen Bash-Step mit `::error::`-Annotation und `exit 1`.

## Referenz `release-gate` (SW `staging-ci.yml`, Z. 358–393)

```yaml
  release-gate:
    name: release gate
    # ... (ausführlicher Kommentarblock, s. Dateikopie)
    needs: [detect-backmerge, static-checks, build-and-test, version, prerelease]
    if: always()
    runs-on: ubuntu-latest
    steps:
      - name: Evaluate result
        run: |
          if [[ "${{ needs.detect-backmerge.outputs.is_backmerge }}" == "true" ]]; then
            echo "Back-merge - nothing to gate on."
            exit 0
          fi
          if [[ "${{ needs.static-checks.result }}" != "success" || "${{ needs.build-and-test.result }}" != "success" ]]; then
            echo "::error::static checks or build & test did not succeed."
            exit 1
          fi
          if [[ "${{ needs.version.outputs.changed }}" != "true" ]]; then
            echo "No release-worthy changes in this push - nothing to gate on."
            exit 0
          fi
          if [[ "${{ needs.prerelease.result }}" != "success" ]]; then
            echo "::error::prerelease did not succeed."
            exit 1
          fi
          echo "Pre-release succeeded."
```

**Bewertungsreihenfolge der Referenz:** Backmerge → `static-checks`/`build-and-test`-Resultate
→ `version.outputs.changed` → `prerelease`-Resultat. Dadurch fängt die Referenz die
Konstellation „`version` wurde wegen eines Gate-Fehlschlags übersprungen" bereits über die
`result`-Prüfung von `static-checks`/`build-and-test` ab. **Nicht** abgedeckt ist dagegen
ein Fehlschlag von `version` selbst oder von `detect-backmerge`: dann bleibt
`changed` leer → `!= 'true'` → Gate passt trivial. Genau dieser Fall ist in der
Anforderung als offene Frage 1 markiert und vom Anwender entschieden worden
(„`version`-Fehlschlag lässt das Gate fehlschlagen — Ja") — die VideoPlayer-Umsetzung
muss hier **bewusst von der Referenz abweichen** (bzw. der `result`-Wert von `version`
muss zusätzlich geprüft werden; analog `detect-backmerge`-Fehlschlag, der in `ci gate`
explizit als Gate-Fehlschlag gefordert ist).

## Abweichungen Softwareschmiede ↔ VideoPlayer (aus den Dateikopien)

| Aspekt | Softwareschmiede | VideoPlayer |
|--------|------------------|-------------|
| `ci-gate`-`needs:` | `[detect-backmerge, static-checks, build-and-test]` | Anforderung: `[detect-backmerge, no-pending-backmerge, static-checks, build-and-test]` — Job `no-pending-backmerge` existiert in SW nicht |
| .NET-Version | `dotnet-version: '11.0.x'` | `dotnet-version: '10.0.x'` |
| Runner | `windows-latest` (WPF) | `ubuntu-latest` |
| Testprojekte | drei (`Softwareschmiede.Tests`, `IntegrationTests`, `StatusServer.Tests`) | eines (`VideoWebPlayer.Tests`) |
| OS-Lane-Inhalt | FlaUI / ConPTY / Clipboard | Playwright/Chromium-E2E, Prozesse, Ports, SQLite-Dateibanken |
| `prerelease`-Shell | `pwsh` | `bash` |
| Release-Artefakte | ein ZIP (win-x64) | zwei ZIPs + `update.json` (`RELEASE_ASSET_PATHS`, Multi-RID) |
| Doku-Struktur | `docs/CI_CD.md` (ein Dokument, enthält required-Check-Beschreibung + Diagramm-Einbindung `images/pr-pipeline-checks.svg`) | `docs/STAGING_WORKFLOW.md` + `docs/BRANCH_PROTECTION_SETUP.md` getrennt |
| Branch-Protection-Doku | in `CI_CD.md` Abschnitt „Required Status Checks und Auto-Merge" (Z. 37–67) inkl. Falltabellen | eigene Datei; aktuell veraltete Check-Listen |

## Referenz-Dokumentation der Gates (SW `docs/CI_CD.md`, Z. 37–67)

- Einbettung des Diagramms: `![alt](images/pr-pipeline-checks.svg)` (Z. 39).
- Required-Liste: `main`: `verify-source` + `release gate`; `staging`: nur `ci gate`.
- Begründung, warum Einzel-Jobs nicht required sind (Z. 48) und wie `if: always()`
  wirkt (Z. 50) — inkl. dreizeiliger Falltabelle für `ci-gate` (Z. 52–56) und
  vierzeiliger Falltabelle für `release-gate` (Z. 62–67).
- Erklärung der SHA-Zuordnung für den Promotion-PR (Z. 46).

## Referenz-SVG `docs/images/pr-pipeline-checks.svg` (10 488 Bytes, 172 Zeilen)

Vollständig als Kopie vorliegend. Stil-Elemente:

- `viewBox="0 0 1800 1060"`, weißer Hintergrund, `<style>`-Block mit CSS-Klassen
  (keine Inline-Styles), eingebettetes `role="img"` + `aria-label` mit Langtext-Beschreibung.
- Drei umrandete Phasen-Panels (`panel-box`, rx=16): „PR → staging", „PR → main (Draft)",
  „PR Backmerge"; je mit Dateiname + Trigger-Zeile und Trennlinie.
- Checks als `job-box`-Rechtecke (rx=8); required = Klasse `required` (orange Kontur
  `#c9460c`, 2.5px) plus runder orangener `badge-circle` mit „!" oben rechts.
- Übersprungene Checks = Klasse `skip` (gestrichelt `stroke-dasharray: 6 4`, `opacity: 0.55`);
  best-effort = Klasse `besteffort` (nur gestrichelt, ohne Opacity).
- Branch-Knoten als `pill`-Ellipsen (`feature/*`, `staging`, `main`), verbunden über
  `flow-line` mit Pfeil-Marker; unten ein geschwungener Rückführungspfad für den
  Backmerge („merge (Backmerge) — per Vorgabe: 'Create a merge commit'").
- Inhaltliche SW-Besonderheiten, die für VideoPlayer angepasst werden müssten:
  `ci-gate`-Beschriftung „needs: static checks, build & test" (VideoPlayer: plus
  `no pending backmerge`), OS-Lane-Detail „FlaUI / ConPTY / Clipboard",
  `back-merge-skip`-Panel (existiert in VideoPlayer ebenfalls).
