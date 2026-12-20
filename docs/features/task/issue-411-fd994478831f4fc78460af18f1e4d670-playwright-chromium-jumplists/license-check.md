# Lizenzprüfung der Abhängigkeiten

## Ergebnis

**Status:** Keine Unstimmigkeiten

Für den geprüften Änderungsumfang wurden keine neuen oder geänderten Drittanbieterabhängigkeiten festgestellt. Dies ist eine Prüfung des Branch-Deltas, keine erneute Freigabe sämtlicher bestehender Abhängigkeiten.

## Projektlizenz und Vertriebsmodell

- Projektlizenz: LICENSE bezeichnet sie als „PolyForm Noncommercial License 1.0.0“; README.md nennt dieselbe Bezeichnung. Bewertungsgrundlage ist der tatsächlich enthaltene Lizenztext.
- Vertriebsmodell: selbst gehostete Webanwendung zur privaten Nutzung, Weitergabe des Quellcodes über das im README dokumentierte öffentliche Repository; nichtkommerzielle Nutzung gemäß LICENSE. Quellen: README.md, Abschnitt Schnellstart und Einleitung; LICENSE.

## Abhängigkeiten

Keine Abhängigkeit wurde in diesem Branch neu hinzugefügt oder in ihrer Version geändert. Die vorhandenen Ökosysteme sind NuGet (*.csproj) und npm (package.json, package-lock.json). Microsoft.Playwright 1.65.1 ist bereits unverändert in VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj enthalten. Der neue ChromiumTestLauncher verwendet diese bestehende API und ergänzt ausschließlich die Startoption --disable-custom-jumplist.

## Selbst ausgeführte Belege

Prüfdatum: 20.12.2026. Eigener Prüf-Worktree: C:/Users/Martin/AppData/Local/Temp/ci411-license. Diff-Basis: ece633e3; geprüfter Stand: 7aeb9427.

- `git -c safe.directory=C:/Users/Martin/AppData/Local/Temp/ci411-license diff --name-status ece633e3 7aeb9427`: vollständig gelesen; Änderungen betreffen Testcode, Release Notes und Nachweisdokumentation. Keine Paketmanifeste oder eingebetteten Drittanbieterkomponenten geändert.
- `git ... diff --name-only ece633e3 7aeb9427`, anschließend PowerShell-Filter auf Dateinamen für csproj, Directory.*.props, packages.config, packages.lock.json, package.json, package-lock.json, yarn.lock, pnpm-lock.yaml, go.mod/go.sum, Cargo.toml/Cargo.lock, requirements*.txt, pyproject.toml, Pipfile(.lock), pom.xml und build.gradle(.kts): Ausgabe `Changed manifests: 0`. Der Filter wurde auf vollständige Dateinamen begrenzt, damit etwa UnlockedSourceE2ETests.cs nicht als Lockdatei zählt.
- `git ... diff --numstat ece633e3 7aeb9427 -- VideoWebPlayer/wwwroot/js/vendor lib package.json package-lock.json`: keine Ausgabe.
- `rg -n 'Microsoft.Playwright|PackageReference' VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj`: bestehende Referenz Microsoft.Playwright, Version 1.65.1.
- Diff von VideoWebPlayer.Tests/Helpers/ChromiumTestLauncher.cs selbst gelesen: keine neue Paket- oder Binärabhängigkeit.

## Unstimmigkeiten

Keine im geprüften Änderungsumfang.

## Einschränkungen der Prüfung

Auftragsgemäß wurden unveränderte direkte und transitive Pakete nicht erneut lizenzrechtlich untersucht. Keine Lizenz-Webrecherche, keine Tests und kein Browserlauf; für den unveränderten Abhängigkeitsbestand war dies nicht erforderlich. Der Bericht bewertet ausschließlich das Delta zwischen den oben angegebenen Commits.
