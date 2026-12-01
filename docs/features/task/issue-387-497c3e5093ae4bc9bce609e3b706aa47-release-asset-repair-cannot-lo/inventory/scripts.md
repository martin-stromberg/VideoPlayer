# Bestandsaufnahme: `scripts/` und Node-Tooling

## `scripts/resolve-release-version.mjs` (356 Zeilen, vollständig gelesen)

Wird in `release.yml` Zeile 54 als `node scripts/resolve-release-version.mjs` **vor** dem
Tag-Checkout ausgeführt — vom Detach nicht betroffen. Schreibt Outputs via
`GITHUB_OUTPUT` (`writeOutputs`, Zeilen 187–190).

### Outputs

`releaseOutputs` (Zeilen 230–239) emittiert: `released`, `reason`, `version`, `tag`,
`release_kind`, `release_action`. Davon steuern den Reparaturpfad: `released == 'true'`,
`release_action == 'upload-existing'`, `tag` (Checkout + Upload), `version`
(Action-Input).

### Logik für `upload-existing`

- `classifyWorkflowRef` (Zeilen 43–53): `refType == 'tag'` → `kind: 'manual'`, Version aus
  dem Tag (`parseManualTag`, strenges `vX.Y.Z`-Pattern Zeile 18); `refType == 'branch'` +
  `refName == 'main'` → `kind: 'automatic'` (Konstante `AUTOMATIC_RELEASE_BRANCHES`,
  Zeile 22). Alles andere → Fehler.
- `expectedReleaseAssetNames` (Zeilen 58–60): `release-win-x64.zip`,
  `release-linux-x64.zip`, `update.json` — exakt die Dateinamen, die `build-and-package`
  erzeugt und der Upload-Schritt hochlädt.
- `releaseHasExpectedAsset` (Zeilen 62–67): prüft `state === 'uploaded' && size > 0`.
- `repairRelease` (Zeilen 241–251): emittiert `released=true`,
  `reason=missing-release-asset`, `release_action=upload-existing`, `tag` aus
  `release.tag_name` der GitHub-API.
- Drei Einsprungspunkte in den Reparaturpfad:
  1. Manueller Tag-Push mit existierendem, unvollständigem Release (Zeilen 275–278).
  2. Automatischer `main`-Push, dessen per `semantic-release --dry-run` ermittelter
     nächster Tag schon ein unvollständiges Release hat (Zeilen 308–312).
  3. Auto-Sweep: kein neuer Release fällig, aber `incompleteReleases` (Zeilen 219–228)
     findet ein **nicht-`prerelease`**-Release ohne komplette Assets → ältestes zuerst
     (Zeilen 334–338). Der `prerelease`-Filter verweist im Kommentar auf einen realen
     Vorfall mit `v0.5.2-rc.5` auf `msTools.Updater`.
- API-Zugriffe: `getGitHubRelease` (`/releases/tags/<tag>`), `listGitHubReleases`
  (paginiert `/releases?per_page=100`), `remoteTagExists` via `git ls-remote`.
  `runSemanticReleaseDryRun` startet `node_modules/semantic-release/bin/semantic-release.js`
  mit `RESOLVE_DRY_RUN=true` (Zeilen 77–104) — braucht `npm ci`, das vorher läuft.
- Kein Output für den Tag-Commit-SHA vorhanden — falls der `commitSha`-Nebenbefund
  mitgefixt wird, fehlt dieser Bezug heute (Alternative: `git rev-parse HEAD` nach Checkout).

## Weitere Dateien in `scripts/`

- `scripts/Retry-FlakyTests.ps1` und `scripts/Analyze-FlakyTestResults.ps1` — nur von
  `pr-staging-ci.yml` (Zeilen 228/235) und `staging-ci.yml` (Zeilen 205/212) referenziert,
  nicht von `release.yml`. `scripts/lib/` enthält dazugehörige Bibliotheksdateien.
- `release.yml` ruft nach dem Tag-Checkout **kein** Skript aus `scripts/` mehr auf —
  `scripts/` muss für den Reparaturpfad nicht wiederhergestellt werden.
- Historisch: `v1.12.0` enthält noch `.github/scripts/compute-version.sh` und
  `create-update-manifest.sh` (statt `scripts/` und `.github/actions`); `.github/scripts`
  existiert auf dem aktuellen Branch nicht mehr und wird nur noch in einem
  `staging-ci.yml`-Kommentar (Zeile 255) erwähnt.

## `package.json` / `release.config.js`

- `package.json`: einziges Skript `"release": "semantic-release"`; devDependencies
  `semantic-release ^25.0.9`, `@semantic-release/commit-analyzer ^13.0.1`,
  `@semantic-release/github ^12.0.9`, `@semantic-release/release-notes-generator ^14.1.1`,
  `conventional-changelog-conventionalcommits ^9.3.1`. `npm ci` (Zeile 42 `release.yml`)
  und der Resolve-Schritt laufen vor dem Detach.
- `release.config.js`: `releasePlugins` mit `commit-analyzer` (Preset
  `conventionalcommits`), `release-notes-generator`, `@semantic-release/github` mit Assets
  aus `RELEASE_ASSET_PATHS` + `RELEASE_MANIFEST_PATH`; `dryRunPlugins` (nur Analyzer) bei
  `RESOLVE_DRY_RUN`. Wird im Reparaturpfad nach dem Detach nicht mehr gelesen
  (`npm run release` läuft nur bei `release_action == 'create'`).

## Projektdateien im Reparatur-Build

- `VideoWebPlayer/VideoWebPlayer.csproj`: `Microsoft.NET.Sdk.Web`, `TargetFramework
  net10.0` — identisch bei `v1.12.0` und HEAD; kein `global.json` (weder damals noch
  heute). `actions/setup-dotnet@v6` mit `10.0.x` passt damit auch zum Tag-Stand.
- Publish-Profile: keine separaten `.pubxml`-Dateien nötig — die Action publiziert direkt
  per `dotnet publish ... -r <rid> --self-contained true`.
