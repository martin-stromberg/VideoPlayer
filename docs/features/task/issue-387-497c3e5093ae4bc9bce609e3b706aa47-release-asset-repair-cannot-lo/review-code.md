# Code-Review

## Ergebnis

**Status:** Keine Befunde

## Geprüfte Dateien

- `.github/workflows/release.yml`
- `.github/actions/build-and-package/action.yml`
- `docs/STAGING_WORKFLOW.md`

## Prüfnotizen

- `actions/checkout` läuft mit `fetch-depth: 0` und `fetch-tags: true` (`release.yml:28-29`); `${{ github.sha }}` ist im Reparaturlauf der ausgecheckte Trigger-Commit und liegt damit sicher im Objektbestand — `git checkout "${{ github.sha }}" -- .github/actions` (`release.yml:87`) ist objektseitig abgesichert.
- `if`-Bedingung des neuen Schritts (`release.yml:84`) ist identisch zu „Check out release tag for asset repair" und „Upload missing assets to existing release" und deckt exakt `released == 'true' && release_action == 'upload-existing'` — die von `scripts/resolve-release-version.mjs` emittierten Werte wurden gegen geprüft (`action: "upload-existing"` / `"create"`).
- Platzierung vor `uses: ./.github/actions/build-and-package` (`release.yml:128`) korrekt; die Commit-Verifikation des Tag-Checkouts läuft vorher auf dem sauberen Tag-Tree, und `git checkout <sha> -- <pfad>` bewegt HEAD nicht (Kommentar zutreffend).
- Behauptung „Tag-Trees vor `v1.12.1-rc.1` ohne `.github/actions`" lokal verifiziert: `v1.12.0` hat kein `.github/actions`, `v1.12.1-rc.1` hat es.
- `git rev-parse HEAD` in `action.yml:67` ist semantisch korrekt: `build-and-package` wird nur aus `release.yml` und `staging-ci.yml` (`prerelease`, `staging-ci.yml:303`, Checkout ohne Detach) aufgerufen — dort ist `HEAD == GITHUB_SHA` (verhaltensgleich), im Reparaturpfad liefert `HEAD` den tatsächlich gebauten Tag-Commit.
- Fail-fast gegeben: `set -euo pipefail` lässt ein fehlschlagendes `git checkout` (Pathspec nicht im Quell-Commit → Exit 1) sofort abbrechen; die explizite `::error::`-Prüfung deckt den Fall „Verzeichnis vorhanden, `action.yml` fehlt" ab. Keine still geschluckten Fehler.
- Beide YAML-Dateien parsen fehlerfrei; Stil konsistent (Schritt-Benennung, Kommentar unter `name:`, `::error::`-Meldung, Einrückung).
- `docs/STAGING_WORKFLOW.md` (Zeilen 229-233): Aussage stimmt mit der Implementierung überein (Werkzeugstand = Trigger, Bauquelle = Tag).
- Index-Einträge durch `git checkout <sha> -- <pfad>` sind harmlos: Nachfolgende Schritte committen nichts und prüfen kein `git status`.
