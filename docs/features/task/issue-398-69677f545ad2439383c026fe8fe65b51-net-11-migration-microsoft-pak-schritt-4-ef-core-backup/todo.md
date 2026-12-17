# Aufgabenliste – Anforderungsbearbeitung

Branch: `task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-4-ef-core-backup`

| Status | Schritt | Beschreibung | Artefakt |
|--------|---------|--------------|----------|
| [x] | 1 | Branch-Name ermitteln | – |
| [x] | 2 | Verzeichnisstruktur vorbereiten | `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-4-ef-core-backup/` |
| [x] | – | Einstiegspunkt ermitteln | – |
| [x] | 3 | Anforderung übersetzen (Unteragent) | `requirement.md` |
| [x] | 4 | Bestandsaufnahme (Unteragent) | `inventory.md`, `inventory/` |
| [x] | 5 | Umsetzungsplanung (Unteragent) | `plan.md` |
| [x] | 5a | Offene Punkte prüfen und ggf. Planung wiederholen (keine offenen Punkte) | `plan.md` |
| [x] | 5b | Plan gegen Anforderung und Testbedarf prüfen (Unteragent) | `plan-check.md` |
| [x] | 5c | Planungscommit | – |
| [x] | 6 | Implementierung (Unteragent) | Code-/Teständerungen; Produktivcode bewusst unverändert |
| [x] | 7 | Plan-Review (Unteragent, bedingt) | `review.md` |
| [x] | 8 | Usability-Review (Unteragent, bei UI-Änderungen) | `review-usability.md` |
| [x] | 9 | Code-Review (Unteragent) | `review-code.md` |
| [x] | 9b | Lizenzprüfung der Abhängigkeiten (Unteragent) | `license-check.md` |
| [x] | 10 | Tests ausführen inkl. Sichtprüfung der Abnahme-Screenshots (Unteragent) | `test-results.md` |
| [x] | – | Iteration oder Abschluss entscheiden | – |
| [x] | 11 | Folgeaufgaben dokumentieren (bei Schleifenabbruch) | entfällt: erfolgreich ohne Schleifenabbruch |
| [x] | 12 | Dokumentation erstellen (Unteragent) | geprüft: keine `docs/help/`-Änderung nötig |
| [x] | 12b | README aktualisieren (Unteragent) | geprüft: keine `README.md`-Änderung nötig |
| [x] | 12c | Release Notes aktualisieren (Unteragent) | geprüft: keine `docs/RELEASE_NOTES.md`-Änderung nötig |
| [ ] | – | Feature-Verzeichnis löschen | – |
| [ ] | – | Commit durchführen | – |

## Hinweis zur Fortsetzung

Die Implementierung wurde bewusst ohne eigenen Commit abgeschlossen, weil der Implementierungs-Unteragent keine Git-Aktionen ausführen sollte; die vorgesehenen Lifecycle-Commits erfolgen durch den übergeordneten Ablauf. Die aktuelle `test-results.md` ist die unabhängige Testdokumentation aus Schritt 10. Die unabhängige Projekt-Abnahme nach `AGENTS.md` §4 wird dadurch nicht ersetzt.
