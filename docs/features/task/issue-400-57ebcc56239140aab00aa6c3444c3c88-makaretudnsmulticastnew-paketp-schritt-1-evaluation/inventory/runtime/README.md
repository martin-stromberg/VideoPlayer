# LAN-Nachweis wiederholen

Aus dem Repository-Root in PowerShell ausführen. Voraussetzung sind das unveränderte .NET-11-Produkt, Python 3.13 mit zeroconf 0.154.1 und ein multicastfähiger IPv4-LAN-Adapter. Der Browser darf auf demselben Rechner laufen; für eine zweite physische Gegenstelle sind diese Befehle anzupassen und ein eigener Lauf zu dokumentieren.

```powershell
$runtime = 'docs/features/task/issue-400-57ebcc56239140aab00aa6c3444c3c88-makaretudnsmulticastnew-paketp-schritt-1-evaluation/inventory/runtime'
dotnet build VideoPlayer.sln -c Debug
dotnet publish VideoWebPlayer/VideoWebPlayer.csproj -c Debug --no-build -o artifacts/bin/400-lan-publish
dotnet build "$runtime/admin-ui/AdminUi.csproj" --artifacts-path artifacts/400-ui-build
$lan = Get-NetIPAddress -InterfaceAlias Ethernet -AddressFamily IPv4 | Where-Object AddressState -EQ Preferred | Select-Object -First 1 -ExpandProperty IPAddress
$python = '<ursprünglicher Repository-Root>/artifacts/bin/issue-400-browser/Scripts/python.exe'
& $python "$runtime/verify_lan.py" $lan
```

Für ein anderes unabhängiges Python-venv dessen Interpreter statt `$python` angeben; es benötigt ausschließlich `zeroconf==0.154.1`. Der endgültige Helfer startet keinen Browser direkt aus Python. [AdminUi.csproj](admin-ui/AdminUi.csproj) bindet die vorhandene geschützte C#-Launcherdatei des Repositorys ein. Ein zu dieser Playwright-Version installierter Chromium-Browser muss verfügbar sein.

Das [Python-Skript](verify_lan.py) startet eine lokal veröffentlichte echte Production-Instanz auf Port 18400 mit je Lauf neuem Dienstnamen und isolierter SQLite-Datei. Der [UI-Helfer](admin-ui/Program.cs) registriert den ersten Admin, bestätigt ihn über den vorhandenen lokalen Bestätigungslink und meldet ihn an. Danach bedient er den vorhandenen mDNS-Schalter. Die Prüfungen warten pro Umschaltung 70 Sekunden und kontrollieren frische Browserauflösung sowie gezielte PTR/SRV/TXT-Queries. Der Server erhält zum normalen Shutdown CTRL_BREAK; ein erzwungenes Cleanup würde eigens protokolliert.

`lan-events.jsonl` und `server-enabled.log`, `server-disabled.log`, `admin-ui.log` entstehen im Runtime-Verzeichnis. Die isolierten Datenbanken unter `artifacts/400-lan-instance` sowie der Publish und die Helfer-Buildausgabe bleiben lokale Prüfartefakte. Temporäre Passwörter und JWT-Secrets werden pro Lauf erzeugt und nicht in die Nachweise geschrieben.

Der Exitcode 0 des Skripts bedeutet, dass der vollständige Ablauf ausgeführt wurde. Er ersetzt keine Bewertung seiner Datensätze: insbesondere TTL-0-Restantworten, Null-/Positivantworten und das finale Goodbye-Ergebnis im JSONL prüfen. Die Bewertung des dokumentierten Laufs steht im [Laufzeitbericht](../runtime-verification.md).


