# Chromium-Guard pflegen

Der browserfreie Guard ist eine konservative textuelle Konvention, kein C#-Parser. Strings und Kommentare werden bewusst mitgeprüft: C#-Interpolationen können ausführbare Ausdrücke mit verschachtelten Strings enthalten; Regex-Ausblenden kann echte Startstellen verdecken. Eine Meldung in einem Diagnose- oder Kommentartext ist daher beabsichtigt.

Scanner-Gegenbeispiele werden aus konstanten Stringteilen zusammengesetzt, damit ihre eigenen Quellen keine zusammenhängenden C#-Sink-Tokens enthalten. Keine Testdatei ist pauschal ausgenommen. Geschützte Launcheraufrufe bleiben erlaubt; nur Helpers/ChromiumTestLauncher.cs darf den eigentlichen Browserstart enthalten. Bei Änderungen sowohl Gegenbeispiele als auch den Repositoryscan ausführen. Die bestehenden Skript- und Installationsregeln gelten weiterhin.
