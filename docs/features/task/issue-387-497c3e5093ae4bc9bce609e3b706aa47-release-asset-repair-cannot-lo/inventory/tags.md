# Bestandsaufnahme: `.github/actions` in den Tag-Trees

Alle Belege lokal nachvollzogen im Repo (`git ls-tree` / `git log` / `git tag`).

## Kernbeleg

- `v1.12.0` = Commit `63f3775db357f8571a99d674e0b22ffac79df642`
  („Automated promotion from staging to main (#196)").
  `git ls-tree v1.12.0 -- .github/` listet `ISSUE_TEMPLATE`, `agents`, `scripts`,
  `skills`, `workflows` — **kein `actions`**. `git ls-tree v1.12.0 -- .github/actions`
  liefert leer. Auch `scripts/` existiert in `v1.12.0` nicht (das Resolve-Skript ist
  dort noch `.github/scripts/compute-version.sh` + `create-update-manifest.sh`).
- `.github/actions` wurde mit Commit `63a952cbc6114c0594f1972d79c31033170640b6`
  („ci: add shared composite actions for security scan and build/package") eingeführt.
  `git tag --contains 63a952c` beginnt bei `v1.12.1-rc.1` — erster Tag mit dem Verzeichnis.
- `git ls-tree -r v1.12.1-rc.1 -- .github/actions`: `build-and-package/action.yml` +
  `security-scan/action.yml` (noch ohne `create-review-issue`, das kam mit
  `08f6345de8dd021b7d20b5dd1911aaac328e1ba2` dazu).

## Stabile Tags ohne `.github/actions` (reparaturrelevant)

`incompleteReleases` filtert `release.prerelease`, d. h. nur stabile Releases können in den
Sweep geraten. `git tag --no-contains 63a952c` liefert u. a. folgende stabile Tags —
alle wären bei einem Reparaturlauf betroffen:

`v1.0.0`, `v1.1.0`, `v1.1.1`, `v1.2.0`, `v1.3.0`, `v1.4.0`, `v1.4.1`, `v1.5.0`, `v1.6.0`,
`v1.6.1`, `v1.7.0`, `v1.8.0`, `v1.9.0`, `v1.9.1`, `v1.9.2`, `v1.9.3`, `v1.10.0`,
`v1.11.0`, `v1.12.0`.

Erste stabile Version mit `.github/actions` im Tree: `v1.12.1` (Tree
`cae6f990…`, enthält `build-and-package` + `security-scan`, noch ohne
`create-review-issue`).

## Beobachtungen

- `v1.12.0` enthält als Workflow noch `main-release.yml` (statt `release.yml`) — für den
  Reparaturpfad unerheblich, da die Workflow-Definition immer vom auslösenden Ref kommt;
  relevant ist nur der Workspace-Stand nach dem Detach.
- `VideoWebPlayer.csproj` existiert in `v1.12.0` mit `TargetFramework net10.0` — der
  Tag-Stand ist mit dem provisionierten .NET-10-SDK baubar.
- Tag-Version der Action ≠ Trigger-Version: `build-and-package` in `v1.12.1-rc.1`/
  `v1.12.1` enthält den Schritt `Write release metadata` noch nicht (Diff-Beleg in
  `actions.md`).
