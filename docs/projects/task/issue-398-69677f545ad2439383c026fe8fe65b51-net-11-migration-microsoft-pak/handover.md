# handover.md – .NET-11-Migration (Microsoft-Paketwelle 10.0.15 -> 11.0.0, TFM net11.0)

Regeln: siehe `AGENTS.md` im Repository-Root.

## Bearbeiter

| Schritt | Bearbeiter | Branch | Status | Seit |
|---------|------------|--------|--------|------|
| 1 | Claude | `task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-1-sdk-festlegen` | aktiv | 2026-12-12 |

## Übergabestand je Schritt

### Schritt 1: Build-Umgebung auf das .NET-11-SDK festlegen

- **Stand vom:** 2026-12-13, letzte Commits `64257b4` (global.json + CI-Setup), `bb6f4ad` (Entwicklertexte + Release Notes)
- **Bearbeiter / Übernehmer:** Claude / –

**Erledigt**
- `global.json` im Repository-Wurzelverzeichnis angelegt (`sdk.version` `11.0.101`, `rollForward` `latestFeature`, `allowPrerelease` `false`).
- Alle 9 `actions/setup-dotnet@v6`-Stellen (`pr-staging-ci.yml` 3x, `staging-ci.yml` 3x, `release.yml` 1x, `security-scan.yml` 1x, `build-and-package/action.yml` 1x) auf den mehrzeiligen `dotnet-version`-Wert (`11.0.x` + `10.0.x`) mit Übergangskommentar und neuem Schrittnamen `Setup .NET 11 SDK (+ .NET 10 runtime, transitional)` umgestellt; `build-and-package/action.yml:3` Beschreibung entsprechend angepasst.
- `.githooks/pre-push:56`, `README.md:56`, `docs/GUIDE_Installation.md` (Zeilen 6, 12, neuer Laufzeit-Punkt, Visual-Studio-Zeile) auf das .NET-11-SDK umgestellt.
- `docs/RELEASE_NOTES.md`: neuer EN/DE-Eintrag oben in „Important Notes Before Update" / „Wichtige Hinweise vor dem Update".
- Vollständiger CI-äquivalenter Testplan P0–P9 aus `plan.md` ausgeführt (Details unten unter „Tests").

**Offen**
- Plan-Review, Usability-Review (falls einschlägig), `/run-tests`, Dokumentationsabgleich und Abnahmebericht laut `todo.md` – das macht laut Auftrag ein anderer Lauf/Agent (AGENTS.md §4, „Wer implementiert, prüft nicht").
- Projektschritt 2 (siehe „Hinweise für den nächsten Schritt" unten).

**Entscheidungen**
- `rollForward: latestFeature` statt `latestPatch`/`disable`/`latestMajor` (siehe Designentscheidung „`global.json` – Rollforward" in `plan.md`): akzeptiert neuere 11.0.x-Feature-Bänder, wählt nie ein 10er-SDK, bricht bei fehlendem 11er-SDK ab statt auszuweichen.
- Die übergangsweise .NET-10-Laufzeit wird über eine zweite `dotnet-version`-Zeile (`10.0.x`) bereitgestellt, nicht über eine eigene `dotnet-runtime`-Eingabe – diese existiert bei `actions/setup-dotnet@v6` (Tag-Stand, Commit `0f4a354`) nicht, nur auf `main` nach dem Tag (per `gh api repos/actions/setup-dotnet/contents/action.yml?ref=v6` erneut belegt: 13 Eingaben, kein `dotnet-runtime`).
- Der LTS-Vorlauf von `setup-dotnet@v6` (`skip-lts-prepass` bleibt `false`) ist kein tragfähiger Laufzeit-Lieferant (nur `Microsoft.NETCore.App`, kein ASP.NET Core) und wurde nicht verändert.
- `WarningsNotAsErrors` wurde nicht angefasst (harte Vorgabe der Anforderung); keine Paketversionen geändert; Zielframework bleibt `net10.0`.

**Außerhalb des Auftrags**
- Keine Änderungen außerhalb des Auftrags vorgenommen. Ein zusätzlicher, bislang in `plan.md`/`plan-check.md` nicht genannter vierter Gate-2-Befund wurde beim CI-äquivalenten Lauf entdeckt (siehe „Achtung").

**Tests**
- `dotnet build VideoPlayer.sln -c Debug` und `-c Release`: beide Exit 0 (P6.1/P6.2).
- Gate 1 (`dotnet format --verify-no-changes`): Exit 0 (P1.2).
- Gate 2 (`dotnet list package --vulnerable`): rot wie erwartet, vorbestehend/datumsbedingt (siehe „Achtung").
- Gate 3 (`dotnet build -p:TreatWarningsAsErrors=true` mit unveränderter `WarningsNotAsErrors`-Liste, nach `dotnet clean` + frischem `dotnet restore`): Exit 0, 0 Fehler; 139 Warnungen in denselben Codes (BL0008, CS0414, CS0436, CS8601, CS8602, CS8603, CS8604, CS8618, CS8620) wie Staging-Lauf `48360396669` (SDK 10.0.405) – keine neuen Analysator-Befunde durch das 11er-SDK. Zusätzlich 7 NU1902/NU1903-Warnungen (vorbestehend, s.u.).
- Testbuild + volle reguläre/E2E-Suite ohne OsInterface (P2/P4): 2578/2578 bestanden, Abdeckung 94,3 % (≥ 70 %-Schwelle).
- OsInterface-Suite (P3, mit Playwright-Chromium): 431 bestanden, 2 übersprungen (exakt wie Ausgangszustand).
- Volle, ungefilterte Suite in einem Lauf (`dotnet test` ohne Filter, AGENTS.md §7 „DoD"): 3000/3011 bestanden, 9 fehlgeschlagen, 2 übersprungen. Alle 9 Fehlschläge traten nur in diesem einen gemeinsamen Lauf auf (nicht in den separaten P2/P3/P4-Läufen) und waren auf `[response] 404 .../_framework/…` bzw. Playwright-Timing zurückzuführen – typisches Bild von Ressourcen-Konkurrenz, wenn alle E2E- und OsInterface-Tests gleichzeitig im selben Prozess mit voller Parallelität laufen. Einzeln/isoliert erneut ausgeführt (`--filter` mit den 9 FQNs): alle 9 bestanden (9/9). Keiner der drei in `plan.md` als „bekannt instabil" benannten Tests war betroffen; es handelt sich um einen Lastartefakt der lokalen Maschine, nicht um eine Regression durch das 11er-SDK. Kein Test wurde deaktiviert oder abgeschwächt (AGENTS.md §7).
- `dotnet test tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj -c Release`: 6/6 bestanden.
- Publish `-r win-x64`/`-r linux-x64 --self-contained true`: beide Exit 0, Ausgabeordner nicht leer; ausgelieferte Laufzeit laut `runtimeconfig.json` weiterhin `Microsoft.NETCore.App`/`Microsoft.AspNetCore.App` 10.0.16 (bereits die gepatchte Version, Advisories gelten für `< 10.0.16`).
- YAML-/Strukturprüfung (PyYAML + eigenes Prüfskript, P8.1): alle 14 Workflow-/Action-Dateien gültig; genau 9 `setup-dotnet@v6`-Schritte, je `with` ausschließlich `dotnet-version` = `11.0.x`/`10.0.x`; drei Gegenproben (zusätzliche `dotnet-runtime`-Eingabe, dritte Version `9.0.x`, fehlende `10.0.x`-Zeile) lassen das Skript wie erwartet fehlschlagen.
- `git grep`-Restprüfungen P7.2a–e, P8.2–P8.4: alle wie in `plan-check.md` erwartet (0 Treffer für „NET 10 SDK"/alte Visual-Studio-Zeile, genau 9/9/1/1 Treffer für die neuen Texte, `global.json` getrackt und valide).
- Simulierte Parallelinstallation (P0.6, Junctions auf die echte Installation + Platzhalter-SDK `10.0.405`): Auswahl fällt im Repository nachweislich auf `sdk\11.0.101`; Gegenprobe mit `global.json`-Version `10.0.100` wählt den Platzhalter (Kandidat gültig); ohne `global.json` gewinnt `11.0.101`. Simulationsverzeichnis per Junction-`rmdir` (ohne `/s`) wieder entfernt.
- Echter Commit (P7.3) lief beide Male durch `pre-commit` (SecretScan, MarkdownLinkCheck) mit Exit 0.

**Achtung**
- **Gate 2 ist weiterhin rot, vorbestehend und datumsbedingt, nicht SDK-bedingt** (Designentscheidung „Gate 2" in `plan.md`): Die Advisories GHSA-47j5-f64q-w7xc, GHSA-jhxf-6qff-p2jg und GHSA-rqwp-67g9-2w53 (veröffentlicht 2026-12-10) betreffen weiterhin `Microsoft.AspNetCore.Identity.EntityFrameworkCore` 10.0.15, `Microsoft.Bcl.Cryptography` 10.0.2, `Microsoft.Extensions.Identity.Core` 10.0.15 und `Microsoft.Extensions.Validation` 10.0.13. **Zusätzlich** wurde beim lokalen Lauf eine **vierte**, in `plan.md`/`plan-check.md` nicht genannte Advisory beobachtet: GHSA-fq9x-gv3c-8fxr (High, CVE-2026-133289, ASP.NET-Core-DoS, veröffentlicht 2026-12-10T23:34Z laut `gh api advisories/GHSA-fq9x-gv3c-8fxr`), ebenfalls gegen `Microsoft.Extensions.Identity.Core` 10.0.15. Sie war bereits im vorhandenen Inventory-Baseline-Log (`inventory/test-results/build-debug-ci-equivalent-baseline.log`) sichtbar, wurde in der Designentscheidung „Gate 2" aber nur mit den anderen drei GHSA-IDs benannt. Sie ändert nichts an der Bewertung (gleiches Veröffentlichungsdatum 2026-12-10, nach dem letzten grünen Staging-Lauf `48360396669` vom 2026-12-09, unabhängig vom SDK) – AK3 bleibt für Gate 2 wörtlich nicht erfüllt. `staging`/`main` und die wöchentliche `security-scan.yml` zeigen damit ab sofort ebenfalls Gate 2 rot; das ist reine Information an den Anwender, die Behebung (Paketanhebung) ist Projektschritt 2 vorbehalten.
- 7 NU1902/NU1903-Warnungen im Gate-3-Lauf (nicht in der `WarningsNotAsErrors`-Liste, aber auch nicht als Fehler promoviert, weil der Build mit `--no-restore` lief und die Audit-Prüfung nur beim Restore selbst läuft) – erwartete Folge der vier Advisories, kein neuer Analysator-Befund, kein Gate-3-Bruch.
- Abweichungen vom Plan-Testlauf, alle wie in `plan.md`/`plan-check.md` vorgesehen: Windows statt Linux; Playwright-Installation ohne `--with-deps`; `--tool-path` statt `-g` für ReportGenerator; `dotnet clean` vor dem Gate-3-Lauf, weil der erste `--no-restore`-Lauf nach `dotnet clean` nur einen Teil der Projekte neu compilierte (Inkrementalitäts-Artefakt) – nach vollständigem Entfernen von `bin`/`obj` (ohne `dotnet clean`) wiederholt, danach konsistent mit Lauf `48360396669`; simulierte statt echter Parallelinstallation (Downloads sind in dieser Umgebung gesperrt); 9 Testfehlschläge in der vollen ungefilterten Suite durch Lastartefakt, einzeln wiederholt, alle bestanden (siehe „Tests").
- Projektschritt 2 (Hinweise für den nächsten Bearbeiter): an allen 9 Setup-Stellen die zweite `dotnet-version`-Zeile `10.0.x` samt Übergangskommentar entfernen (bleibt einzeilig `11.0.x`); Schrittnamen auf `Setup .NET 11 SDK` kürzen; in `build-and-package/action.yml:3` den Zusatz „(plus, transitionally, the .NET 10 runtime)" streichen; Playwright-Pfade `net10.0` → `net11.0` (`pr-staging-ci.yml:216`, `staging-ci.yml:193`); Laufzeithinweis 10.0 in README/Leitfaden/Release Notes entfernen; die (jetzt vier) Gate-2-Advisories über die Paketwelle beheben (gepatcht ab 10.0.16 bzw. 11.0.1); `global.json` beibehalten.
