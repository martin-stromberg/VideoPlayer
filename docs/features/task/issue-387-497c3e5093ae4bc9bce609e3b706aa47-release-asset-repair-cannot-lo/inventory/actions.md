# Bestandsaufnahme: Composite Actions unter `.github/actions/`

Das Verzeichnis existiert auf dem aktuellen Branch mit drei Actions:
`build-and-package`, `security-scan`, `create-review-issue`.

## `build-and-package` (`.github/actions/build-and-package/action.yml`, 142 Zeilen)

Referenziert von `release.yml` (Zeile 110) und `staging-ci.yml` (Zeile 303, Job
`prerelease`). Die einzige Action, die im Reparaturpfad benötigt wird.

### Inputs

| Input | Pflicht | Default | Verwendung |
|---|---|---|---|
| `release-version` | nein | `''` | `-p:Version=` beim Publish; `version` in `release-metadata.json` und `update.json` |
| `release-tag` | nein | `''` | Download-URLs in `update.json`; Fallback `v0.0.0` |

### Schritte und aufgerufene Werkzeuge

| Zeilen | Schritt | Aufruf |
|---|---|---|
| 23–26 | `Setup .NET 10` | `uses: actions/setup-dotnet@v6` (Remote-Action) |
| 28–30 | `Publish (win-x64, self-contained)` | `dotnet publish VideoWebPlayer/VideoWebPlayer.csproj -c Release -r win-x64 --self-contained -o publish/win-x64 -p:Version=... -p:NoWarn=NU1903` |
| 32–34 | `Publish (linux-x64, self-contained)` | analog `-r linux-x64 -o publish/linux-x64` |
| 36–45 | `Verify publish output` | prüft `publish/<rid>` nicht-leer (Bash, `ls -A`) |
| 47–74 | `Write release metadata` | `jq -n` erzeugt `publish/<rid>/release-metadata.json` |
| 76–85 | `Create release ZIPs` | `zip -r` → `release-win-x64.zip`, `release-linux-x64.zip` im Workspace-Root |
| 87–142 | `Create update manifest` | `sha256sum`, `stat`, `jq` → `update.json` |

### Repo-Datei-Abhängigkeiten

- Einzige Repo-Datei, die die Action selbst liest: `VideoWebPlayer/VideoWebPlayer.csproj`
  (harter Relativpfad, Zeilen 29/33). Ausgabepfade `publish/`, `release-*.zip`,
  `update.json` sind ebenfalls hart auf den Workspace-Root relativiert — relevant für
  Ansatz 2 der Anforderung (Quellpfad konfigurierbar), aktuell nicht parametrisierbar.
- Externe Tools: `dotnet` (via `setup-dotnet`), `jq`, `zip`, `sha256sum`, `stat`, `date` —
  alles Runner-Image-Bestandteile.

### `commitSha`-Nebenbefund

Zeile 64: `--arg commitSha "$GITHUB_SHA"`. `GITHUB_SHA` ist der Commit, der den Workflow
ausgelöst hat — im Reparaturpfad **nicht** der getaggte Commit, der tatsächlich gebaut
wurde (HEAD wurde auf den Tag detachiert, `GITHUB_SHA` ändert sich nicht). Der korrekte
Tag-Commit wäre nach dem Detach `git rev-parse HEAD`. `release-metadata.json` landet in
beiden ZIPs; `msTools.Updater` liest daraus die installierte Version.

### Versionsunterschied Tag ↔ Trigger

Die Action existiert seit `v1.12.1-rc.1` in den Tag-Trees, aber in älterer Version:
`git diff v1.12.1-rc.1 HEAD` zeigt, dass der Schritt `Write release metadata` (inkl.
`commitSha`) erst später hinzukam. Bei Reparaturläufen auf Tags ≥ `v1.12.1-rc.1` würde
heute die **Tag-Version** der Action verwendet — ein Reparaturlauf würde dann keine
`release-metadata.json` in die ZIPs legen (Verhaltensunterschied zum `create`-Pfad).

## `security-scan` (`.github/actions/security-scan/action.yml`, 42 Zeilen)

- Inputs: `solution-path` (Default `VideoPlayer.sln`), `artifact-name` (Default
  `vulnerable-packages-scan`).
- Schritte: `dotnet list <sln> package --vulnerable --include-transitive` in
  `vulnerable-packages-scan.log` tee'en, bei Treffer auf `vulnerable packages|Severity`
  Exit 1; danach `actions/upload-artifact@v7` des Logs.
- Referenziert von `security-scan.yml` (Zeile 38), `staging-ci.yml` (Zeile 82),
  `pr-staging-ci.yml` (Zeile 92). **Nicht** in `release.yml` — im Reparaturpfad irrelevant.

## `create-review-issue` (`.github/actions/create-review-issue/action.yml`, 66 Zeilen)

- Inputs: `label-name`, `label-color`, `label-description`, `issue-title`, `issue-body`
  (alle Pflicht), `title-suffix-format` (optional).
- Schritte: `gh label create --force`, dann `gh issue create` nur wenn kein offenes Issue
  mit dem Label existiert.
- Referenziert von `review-architecture-security.yml`, `review-nuget-weekly.yml`,
  `review-compliance-yearly.yml` (je Zeile 35/37). **Nicht** in `release.yml` — im
  Reparaturpfad irrelevant. Bei einem generellen „Tooling wiederherstellen"-Ansatz wäre
  das Verzeichnis aber mitbetroffen, da es in Tags < `v1.12.1-rc.1` ebenfalls fehlt und in
  `v1.12.1-rc.1` noch nicht existiert (dort nur `build-and-package` + `security-scan`).
