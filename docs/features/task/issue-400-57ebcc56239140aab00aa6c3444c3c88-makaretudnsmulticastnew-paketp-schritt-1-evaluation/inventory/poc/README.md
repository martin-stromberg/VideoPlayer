# PoC-Ausführung

Stand 2026-12-27, selbst ausgeführt von Codex. Isoliertes Projekt außerhalb der Solution, keine Produktabhängigkeiten geändert.

- Build: `dotnet build <dieser Ordner>/MdnsApiPoc.csproj -c Release`, Exit 0, 0 Fehler/0 Warnungen, 1,40 s, beide TFMs.
- Browser: Python 3.13.14 mit `zeroconf==0.154.1`; `python <dieser Ordner>/verify_poc.py <Ethernet-IPv4>`, Exit 0. Das venv wird separat bereitgestellt, nicht eingecheckt.
- Ergebnisse: [results.json](results.json), vier tatsächliche Laufzeitprüfungen einschließlich Queries und TTL0-Beobachtung. Umgebungsabhängig, IPv4 auf einem Windowsrechner; keine IPv6-/Linux-/Produktabnahme.
- Pakete fest auf Makaretu 0.38.0 und Haukcode 1.1.24. Live-NuGet-Indexabgleich: [version-recheck.json](version-recheck.json). Dessen UTC-Zeit liegt wegen Europe/Berlin eine Stunde vor dem lokalen Datum.
- `bin`, `obj` und rohe Buildlogs sind lokale Artefakte. Das Skript erzeugt eindeutige Testnamen und beendet ausschließlich eigene Prozesse. Port 18401 ist allein Profilwert, kein zusätzlich gestarteter HTTP-Server.

## Reproduzierbarer kurzer Buildpfad unter Windows

Ein direkter Build im langen Featurepfad kann beim Kopieren transitiver Buildartefakte mit MSB3030 scheitern. Die unabhängige Prüfung hat denselben Quellstand in einem kurzen Ordner erfolgreich für beide TFMs gebaut. Deshalb für eine Wiederholung diese drei Quelldateien in einen kurzen, regulär ausgeschlossenen Buildordner kopieren:

```powershell
$source = 'docs/features/task/issue-400-57ebcc56239140aab00aa6c3444c3c88-makaretudnsmulticastnew-paketp-schritt-1-evaluation/inventory/poc'
$short = 'artifacts/bin/mdns-poc'
New-Item -ItemType Directory -Force $short | Out-Null
@('MdnsApiPoc.csproj', 'Program.cs', 'verify_poc.py') | ForEach-Object {
    Copy-Item -LiteralPath (Join-Path $source $_) -Destination $short
}
dotnet build "$short/MdnsApiPoc.csproj" -c Release
python -m venv artifacts/bin/mdns-browser
$python = 'artifacts/bin/mdns-browser/Scripts/python.exe'
& $python -m pip install zeroconf==0.154.1
$lan = Get-NetIPAddress -InterfaceAlias Ethernet -AddressFamily IPv4 |
    Where-Object AddressState -EQ Preferred | Select-Object -First 1 -ExpandProperty IPAddress
& $python "$short/verify_poc.py" $lan
```

Das Ergebnis entsteht im kurzen Ordner als `results.json`. Der Adaptername ist der eigenen Umgebung anzupassen; bei nicht verfügbarem .NET-10-Runtime ist der net10-Lauf nicht bestanden. Die veröffentlichten Umgebungsbelege verwenden pseudonymisierte Adressen/Namen; siehe [Publikationshinweis](../../PUBLICATION.md).
