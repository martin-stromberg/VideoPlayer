# Bestandsaufnahme: `.github/workflows/release.yml`

Stand: Branch `task/issue-387-497c3e5093ae4bc9bce609e3b706aa47-release-asset-repair-cannot-lo`,
Commit `44211411a6a515fdd4e4b95a7ba251545b38415c`. Datei hat 153 Zeilen, wurde vollständig gelesen.

## Rahmen

- Trigger: `push` auf `main` und Tags `v*.*.*` (Zeilen 3–6). Kein `workflow_dispatch`.
- `permissions: contents: write` (Zeilen 8–9).
- `concurrency.group: release`, `cancel-in-progress: false` (Zeilen 15–17) — serialisiert alle Release-Läufe.
- Ein einziger Job `release` auf `ubuntu-latest`, `timeout-minutes: 30` (Zeilen 20–22).

## Schritte in Reihenfolge

| Zeilen | Schritt | Art | Bedingung (`if:`) | Läuft im Reparaturpfad (`upload-existing`)? |
|---|---|---|---|---|
| 25–29 | `Checkout` | `actions/checkout@v7`, `fetch-depth: 0`, `fetch-tags: true` | – | ja (vor Detach, Trigger-Stand) |
| 31–34 | `Setup Node.js` | `actions/setup-node@v7`, Node 24 | – | ja |
| 36–39 | `Setup .NET 10` | `actions/setup-dotnet@v6`, `10.0.x` | – | ja |
| 41–42 | `Install dependencies` | `run: npm ci` | – | ja (vor Detach) |
| 44–54 | `Resolve release version` | `run: node scripts/resolve-release-version.mjs`, `id: version` | – | ja (vor Detach) |
| 56–73 | `Check out release tag for asset repair` | `run:`-Skript | `released == 'true' && release_action == 'upload-existing'` | ja — **Detach-Punkt** |
| 75–77 | `Restore solution` | `run: dotnet restore VideoPlayer.sln` | `released && action == 'create'` | nein |
| 79–81 | `Build test project` | `run: dotnet build ...Tests.csproj -c Release` | `released && action == 'create'` | nein |
| 83–98 | `Release gate - deterministic test suite` | `run: dotnet test --filter "Category!=OsInterface"` | `released && action == 'create'` | nein |
| 100–106 | `Upload release-gate test results` | `actions/upload-artifact@v7` | `always() && released && action == 'create'` | nein |
| 108–113 | `Build and package` | **`uses: ./.github/actions/build-and-package`** | `released == 'true'` | **ja — schlägt nach Detach fehl** |
| 115–129 | `Create automatic GitHub release` | `run: npm run release` | `released && action == 'create' && kind == 'automatic'` | nein |
| 131–144 | `Create manual-tag GitHub release` | `run: gh release create ...` | `released && action == 'create' && kind == 'manual'` | nein |
| 146–153 | `Upload missing assets to existing release` | `run: gh release upload "$tag" ... --clobber` | `released && action == 'upload-existing'` | ja |

## Der Reparaturpfad nach dem Detach (Schritt 56–73)

Der Schritt führt `git checkout --detach "$RELEASE_TAG"` aus und verifiziert anschließend
`checked_out_commit == expected_commit` (`git rev-parse "$RELEASE_TAG^{commit}"` vs.
`git rev-parse HEAD`, Zeilen 68–72). Ab hier liegt der Workspace auf dem getaggten Commit.

Danach laufen im Reparaturpfad noch genau zwei Schritte:

1. `Build and package` (Zeile 110): `uses: ./.github/actions/build-and-package` mit Inputs
   `release-version`/`release-tag` aus `steps.version.outputs.*`. Lokale Composite Actions
   werden aus dem Workspace geladen — nach dem Detach fehlt das Verzeichnis bei Tags ohne
   `.github/actions` (Beleg: `inventory/tags.md`).
2. `Upload missing assets to existing release` (Zeilen 146–153): `gh release upload` mit den
   vom vorherigen Schritt erzeugten Dateien `release-win-x64.zip`, `release-linux-x64.zip`,
   `update.json`, `--clobber`. Benötigt keine Repo-Dateien außer den Build-Artefakten.

## Benötigte Repo-Dateien nach dem Tag-Checkout (vollständige Liste)

Im Reparaturpfad nach `git checkout --detach` referenziert der Workflow bzw. die Composite
Action folgende Pfade aus dem Workspace:

| Pfad | Wo benötigt | Im Tag-Stand vorhanden sein muss? |
|---|---|---|
| `.github/actions/build-and-package/action.yml` | `uses: ./` in Zeile 110 | ja — **fehlt bei Tags < `v1.12.1-rc.1`** |
| `VideoWebPlayer/VideoWebPlayer.csproj` | `dotnet publish` in der Action | ja — ist im Tag enthalten (gewollt: Quellstand des Tags) |
| `publish/`, `release-*.zip`, `update.json` | von der Action erzeugt | werden erzeugt, keine Voraussetzung |

Nicht benötigt nach dem Detach (laufen nur vorher oder nur im `create`-Pfad):
`scripts/resolve-release-version.mjs`, `package.json`/`package-lock.json`/`node_modules`
(`npm ci` läuft vor dem Checkout; `npm run release` nur bei `create`), `VideoPlayer.sln`,
`VideoWebPlayer.Tests/`, `release.config.js`. System-Tools der Action (`jq`, `zip`,
`sha256sum`, `stat`, `gh`) kommen vom Runner-Image, nicht aus dem Repo. `GITHUB_SHA`/
`GITHUB_REPOSITORY` sind Runner-Umgebungsvariablen — `GITHUB_SHA` bleibt der
Trigger-Commit auch nach dem Detach (Nebenbefund `commitSha`, siehe `actions.md`).

## `uses: ./`-Referenzen

`release.yml` enthält genau eine lokale Action-Referenz: `./.github/actions/build-and-package`
(Zeile 110). Alle anderen `uses:` sind versionierte Remote-Actions (`actions/checkout@v7`,
`actions/setup-node@v7`, `actions/setup-dotnet@v6`, `actions/upload-artifact@v7`) und vom
Detach nicht betroffen.
