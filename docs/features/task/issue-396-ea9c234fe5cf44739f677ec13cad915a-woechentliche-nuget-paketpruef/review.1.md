# Plan-Review

**Geprüft am:** 2026-12-01 · **Plan:** `plan.md` (Umsetzungsplan 2026-W49) ·
**Ergebnisdokument des Implementierungslaufs:** `ergebnis.md`

## Ergebnis

**Status:** Offene Aufgaben vorhanden

## Umgesetzte Planelemente

- [x] **Ablauf 1 — Paketinventur:** Alle 40 direkten `PackageReference`-Einträge analysiert
      (verifiziert: 21 in `VideoWebPlayer.csproj`, 3 in `VideoWebPlayer.Client.csproj`,
      13 in `VideoWebPlayer.Tests.csproj`, 3 in `tools/MarkdownLinkCheck.Tests.csproj` —
      deckungsgleich mit den 40 Zeilen der Ergebnistabelle). Lokaler Feed `lib/packages`
      geprüft: nur `msTools.Backup.1.1.0-RC.4.nupkg` und `msTools.Updater.0.11.0-rc.6.nupkg`
      vorhanden → Befund „kein neueres `.nupkg`" korrekt.
- [x] **Ablauf 2 — Risikobewertung je Paket:** In `ergebnis.md` je Paket Zeile mit
      alt/neu, Update-Typ, Advisory, Pflegestatus, Breaking-Change-Hinweis, Risikostufe,
      Aktion. Heuristik aus den entschiedenen Offenen Punkten eingehalten
      (Major/`net11.0`-Voraussetzung → „hoch/dokumentiert"; Advisory-Fix → „mittel/angewendet";
      Minor ohne Breaking → „niedrig/angewendet").
- [x] **Unbedenkliche Updates angewendet (Ablauf 3, Schritt 1):** `git diff` bestätigt exakt
      drei `Version`-Attribute in `VideoWebPlayer/VideoWebPlayer.csproj`:
      `SharpCompress` 0.50.11→0.50.12 (mittel, Advisory GHSA-5rmx-wmjg-v3rg),
      `SkiaSharp` 4.157.0→4.158.0 und `SkiaSharp.NativeAssets.Linux.NoDependencies`
      4.157.0→4.158.0 (niedrig, **versionsgleich — Kopplungsregel eingehalten**).
      Keine weiteren `.csproj`-Änderungen.
- [x] **Kopplungsregeln:** SkiaSharp/NativeAssets versionsgleich ✔; Microsoft-Stack konsistent
      auf der 10.0.x-Servicelinie (alle Referenzen 10.0.15, kein Mischstand) ✔;
      `msTools.*` unverändert (kein neues `.nupkg`) ✔.
- [x] **Build-Verifikation (Ablauf 3, Schritte 2–4):** Vom Prüfer selbst nachvollzogen —
      `dotnet restore VideoPlayer.sln` fehlerfrei; `dotnet build VideoPlayer.sln` (Debug)
      und `dotnet build VideoPlayer.sln -c Release` jeweils **0 Fehler**.
- [x] **Vulnerability-Re-Scan (Ablauf 3, Schritt 7):** Vom Prüfer selbst nachvollzogen —
      `dotnet list VideoPlayer.sln package --vulnerable --include-transitive` meldet
      **keine anfälligen Pakete** in allen 6 Projekten. `--outdated`-Stichprobe bestätigt
      die Tabelle: verbleibend nur die dokumentierten Major-Kandidaten (11.0.0-Welle,
      Serilog 11.0.0, xunit 4.x) und „Nicht in den Quellen gefunden" bei `msTools.*` —
      SharpCompress/SkiaSharp tauchen nicht mehr auf, d. h. Updates wirksam.
- [x] **Risikoreiche Empfehlungen dokumentiert (Ablauf 2, Schritt 3):** `ergebnis.md` enthält
      begründete „dokumentiert, nicht angewendet"-Einträge inkl. §7-Sicht für:
      .NET-11-Paketwelle (TFM-Voraussetzung `net11.0`, CI-SDK 10.0.x), Serilog 11.0.0,
      `xunit.v3` 4.x + `xunit.runner.visualstudio` 4.0.1, `Makaretu.Dns.Multicast.New`
      (letztes Release 2024-11-23, Pflege fraglich), `msTools.*` (kein Update verfügbar).
- [x] **Ergebnistabelle vollständig (Ablauf 4, Schritt 1):** Alle 40 Pakete mit allen
      geforderten Spalten; kein Paket ohne Eintrag; kalenderabhängiger preexisting
      Fehlschlag separat dokumentiert und gegen `inventory/tests.md`-Baseline abgeglichen.
- [x] **Testsuite gegen Baseline geprüft (Ablauf 3, Schritt 5) — dokumentiert:**
      `ergebnis.md` weist 3000/3011 grün + 2 Skips aus, erklärt die 8 zusätzlichen
      Debug-Lauf-Fehlschläge als Konfigurationsartefakt und dokumentiert die
      Einzel-Wiederholung gegen Release (8/8 grün). Verbleibender Fehlschlag = exakt der
      bekannte Kalender-Fehlschlag aus `inventory/tests.md`; MarkdownLinkCheck 6/6.
      (Siehe Hinweis 1 — vom Prüfer nicht erneut ausgeführt.)

## Offene Aufgaben

- [ ] **Implementierungs-Commit fehlt (Ablauf 4, Schritt 2 / Umsetzungsreihenfolge 6):**
      Die `VideoWebPlayer.csproj`-Änderung liegt uncommittet im Arbeitsverzeichnis
      (`git status`: modified, unstaged), `ergebnis.md` ist untracked. Es existiert **kein**
      Commit mit dem geforderten Closing-Keyword `Closes #396` — `git log` zeigt auf dem
      Branch nur `3f17150 plan: …` über dem Staging-Stand.
- [ ] **PR auf dem Task-Branch nicht erstellt (Ablauf 4, Schritt 2 / Umsetzungsreihenfolge 6):**
      Kein Push des Branches und kein PR nachweisbar (ohne Commit auch nicht möglich;
      `gh`/`git ls-remote` schlagen in dieser Umgebung mit 401 fehl — PR-Existenz konnte
      nicht geprüft werden, die lokale Vorbedingung fehlt jedenfalls).
- [ ] **Folge-Issues nicht angelegt (Ablauf 4, Schritt 3 / Umsetzungsreihenfolge 7):**
      `ergebnis.md` markiert vier Befunde mit „Folge-Issue empfohlen: **ja**" gemäß dem
      entschiedenen Kriterium (Offener Punkt 3/4/6): xunit.v3-4.x-Migration,
      `Makaretu.Dns.Multicast.New`-Ersatz, kalenderabhängiger Testfehlschlag, sowie
      bedingt die .NET-11-Migration. Kein Issue im Repo oder via `gh` nachweisbar.
- [ ] **PR-Checks-Überwachung ausstehend (Ablauf 4, Schritt 4 / Umsetzungsreihenfolge 8):**
      `gh pr checks --watch --fail-fast` — blockiert durch fehlenden PR; insbesondere
      Security-Scan-Gate und `TreatWarningsAsErrors`-Build stehen noch aus.

## Hinweise

1. **Testlauf-Behauptung ohne persistierte Artefakte:** Die in `ergebnis.md` dokumentierten
   Zahlen (3011 Tests, 3000 grün / 9 failed / 2 skipped; 8/8 grün in der
   Release-Einzelwiederholung) wurden vom Prüfer nicht erneut ausgeführt. Im Repo liegen nur
   die Inventory-Baseline-TRX (`inventory/test-results/*.trx`, Stand 03:23/03:31); ein TRX/Log
   des Implementierungslaufs ist nicht auffindbar. Die Angaben sind plausibel und
   baseline-konsistent, aber ohne Artefakt-Nachweis — ggf. TRX dem Commit beilegen oder den
   Lauf beim Nachziehen der offenen Punkte dokumentiert wiederholen.
2. **Warnungszahl:** `ergebnis.md` nennt 139 Warnungen; der prüferseitige (inkrementelle)
   Build zeigte 0 Warnungen, da nichts neu kompiliert wurde — kein Widerspruch, aber nicht
   verifiziert. Fehlerfreiheit ist verifiziert.
3. **`todo.md`:** markiert Schritt 6 (Implementierung) noch als offen — konsistent mit dem
   Befund (Artefakte vorhanden, aber uncommittet). Die Datei wurde durch den
   Implementierungslauf nur für die Schritte 5b/5c aktualisiert.
4. **`review-usability.md`** liegt als untracked Datei vor (Status „Keine Befunde" — korrekt,
   da keine UI-Änderung) und ist beim Commit mit einzuschließen.
5. **Ablaufreihenfolge beim Nachziehen:** erst committen (deutsch, `Closes #396`), dann
   pushen + PR mit Ergebnistabelle im Body, dann Folge-Issues (`gh issue create`) anlegen und
   im PR verlinken, zuletzt `gh pr checks --watch --fail-fast` (Fail-fast-Regel). Hinweis:
   `gh`-Auth ist in dieser Umgebung aktuell ungültig (401 Bad credentials).
