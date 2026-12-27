# Lizenzprüfung der Abhängigkeiten

## Ergebnis

**Status:** Keine Unstimmigkeiten

Geprüfter Änderungsumfang: `cdc5b422..cf66bc33` am 2026-12-27. Ergebnis gilt für die Änderungen dieses Test-/Dokumentations-PRs.

## Projektlizenz und Vertriebsmodell

- Projektlizenz laut `LICENSE` und `README.md`, Abschnitt „Lizenz“: PolyForm Noncommercial License 1.0.0; kommerzielle Nutzung erfordert eine gesonderte Vereinbarung.
- Vertriebsmodell: selbst gehostete Browseranwendung, private/nichtkommerzielle Nutzung und Weitergabe laut `README.md` (Einleitung und Lizenzabschnitt). Der PR ändert dieses Modell nicht.

## Abhängigkeiten

| Bestandteil | Version | Neu/geändert in diesem Branch | Lizenz | Bewertung |
|-------------|---------|-------------------------------|--------|-----------|
| NuGet-/npm-Manifeste, Projekt- und Lockdateien | unverändert | Nein | Bestandsprüfung nicht wiederholt | Keine neue Lizenzbewertung durch diesen Diff erforderlich |
| `SynchronizedEventBuffer<T>` und Regressionstests | PR-Quellcode | Ja | Projektlizenz | Keine erkennbaren Drittcodeübernahmen oder zusätzlichen Bibliotheken |
| Inline-JavaScript, geroutete Testantworten und 1×1-PNG-Testdatum | PR-Testdaten | Ja | Kein Hinweis auf eingebundene Drittanbieter-Komponente | Einfache Testprädikate, künstliche Antworten und minimales Bilddatum; keine zusätzlichen Bibliotheken/Assets |

Die bestehenden Playwright-/xUnit- und .NET-APIs werden weiterverwendet. Der neue Puffer verwendet ausschließlich vorhandene .NET-Typen (`List<T>`, `TaskCompletionSource`, `lock`, Arraykopie). Weder vendorter Quellcode noch neue Binärpakete sind Bestandteil des Diffs. Die Test-URLs unter `image-regression.test` werden durch Playwright-Routen mit lokalen Antworten bedient, nicht als neue externe Komponenten eingebunden.

## Selbst geprüfte Befehle und Fundstellen

- `git log -5 --oneline`: Prüfling `cf66bc33`, Implementierung `9ec89cdf`, Basis `cdc5b422` bestätigt; zugehöriges `docs/projects/task/issue-403-90477bfa40de4f94807ea8085c93f138-osinterface-lane-livetvwarmupp/handover.md` gelesen.
- `git diff --stat cdc5b422 cf66bc33` und `git diff --name-status cdc5b422 cf66bc33`: 17 Dateien, ausschließlich Tests und Dokumentation; zwei neue C#-Dateien.
- `git diff --name-only cdc5b422 cf66bc33 -- '*.csproj' '*.props' '*.targets' '*.lock*' '*packages*' '*package*.json' '*LICENSE*' '*COPYING*'`: keine Ausgabe.
- Zusätzlicher `git diff --numstat` mit Paket-/Ökosystempfaden (`packages.config`, `Directory.Packages.props`, npm-Locks, Python-, Rust-, Go-, Maven-/Gradle-Dateien), `*.dll`, `*.nupkg`, `*vendor*`: keine Ausgabe.
- `git diff cdc5b422 cf66bc33 -- VideoWebPlayer.Tests`: Änderungen einschließlich neuer Helfer und Regressionen selbst gelesen; ergänzende Suche in hinzugefügten Zeilen nach `using`, URLs, Copyright, SPDX, Lizenzhinweisen, PackageReference und dynamischen Ladeaufrufen ohne Hinweis auf zusätzliche Drittkomponenten.
- `LICENSE`, `README.md`, `package.json` und `VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` gelesen. Konkrete neue Inhalte: `Helpers/SynchronizedEventBuffer.cs:1`, `Infrastructure/Testing/SynchronizedEventBufferTests.cs:1`, `LiveTvE2ETests.cs:198`, `TvSenderOnAirE2ETests.cs:136`.

## Unstimmigkeiten

Keine im geprüften Änderungsumfang festgestellt.

## Einschränkungen der Prüfung

Eng begrenzte Änderungsprüfung gemäß Auftrag: kein vollständiger erneuter Audit unveränderter direkter oder transitiver Bestandsabhängigkeiten und keine neue Bewertung bestehender Lizenzentscheidungen. Keine externen Pakete heruntergeladen. Die Feststellung zu Drittcode beruht auf dem tatsächlichen Diff; eine allgemeine Herkunftsgarantie für beliebige kurze Codefragmente ist damit nicht verbunden.
