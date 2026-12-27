# Tests und Test-Ausgangszustand

## Test-Ausgangszustand vor der Umsetzung

- Erfasst: 2026-12-27 00:27:30 +01:00 (Europe/Berlin). Testlauf laut TRX 00:28:01 bis 00:28:18 +01:00.
- Branch `issue-400-phase-inventory`, Commit `a1f17c3a0c9e8e3f346c486f447217dfc4a97d07`.
- Vor dem Lauf: `git -c core.longpaths=true status --short` ohne Änderungen. Nur das eigene leere Nachweisverzeichnis und anschließend `environment.txt`/Restore-Log wurden für diese Aufnahme angelegt; Produktivcode, Tests und Testkonfiguration blieben unverändert. Kein fremder untracked Bestand wurde übernommen.
- Windows 10.0.26300, win-x64, SDK 11.0.101, MSBuild 18.12.4, Host/ASP.NET Core/.NET Runtime 11.0.1. Weitere installierte Runtime 10.0.16; kein .NET-10-SDK. [Vollständige Umgebung](test-results/environment.txt).
- Alle folgenden Befehle liefen im Worktree `[WORKSPACE]/artifacts/400-inventory` (in Tabelle `W`). Restore und Test/Build außerhalb der Sandbox wegen Netzwerk-/Buildzugriff.

### Ermittelte Testsuiten

`README.md` nennt `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` sowie `dotnet test tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj`. CI (`.github/workflows/pr-staging-ci.yml`, `staging-ci.yml`) teilt Release-Tests in regulär `--filter "Category!=E2E&Category!=OsInterface"` und OS-Lane `--filter "Category=OsInterface"`; Playwright-Chromium wird über `pwsh VideoWebPlayer.Tests/bin/Release/net11.0/playwright.ps1 install --with-deps chromium` installiert. Release-Gate (`release.yml`) verwendet `Category!=OsInterface`. Debug-/Release-Build der Lösung und volle Suite gehören zur abschließenden Abnahme, nicht zum Umfang dieses gezielten Bestandslaufs.

### Testläufe

| Lauf | Exakter Befehl | Arbeitsverzeichnis | Exit-Code | Erfolgreich | Fehlgeschlagen | Übersprungen | Nachweis |
|------|----------------|--------------------|-----------|-------------|----------------|--------------|----------|
| Restore | `dotnet restore VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` | W | 0 | nicht anwendbar | nicht anwendbar | nicht anwendbar | Lokal ausgeführter Restore, Exit 0; Rohlog bleibt lokal |
| Baseline | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-restore -c Debug --filter "FullyQualifiedName~Mdns|FullyQualifiedName~ProgramSettingsServiceTests" --logger "trx;LogFileName=mdns-baseline.trx" --results-directory "docs/features/task/issue-400-57ebcc56239140aab00aa6c3444c3c88-makaretudnsmulticastnew-paketp-schritt-1-evaluation/inventory/test-results"` | W | 0 | 65 | 0 | 0 | [TRX](test-results/mdns-baseline.trx); Konsolenrohlog bleibt lokal |

Keine fehlgeschlagenen Testfälle nachgewiesen. Der Debug-Build erzeugte bestehende Compiler-Warnungen, aber keinen Buildfehler; exakte Meldungen stehen im unveränderten Log. Aussagen über andere Testfälle werden hieraus nicht abgeleitet.

### Testlücken und Ausführungsprobleme

Die volle Anwendungssuite und MarkdownLinkCheck-Testsuite wurden gemäß Phasenauftrag noch nicht ausgeführt. Release-/Linux-/ .NET-10-Läufe fehlen. Der Filter enthält wegen Methodennamen auch einen Browser-E2E-Test und den Alt-Backup-mDNS-Test; beide waren erfolgreich. Alle anderen Browserfälle, UDP-Netzwerktests und sonstigen Tests sind außerhalb dieser Baseline. Der tatsächliche Ausgangszustand dieser nicht ausgeführten Fälle ist unbekannt. Keine Tests wurden deaktiviert, abgeschwächt oder repariert.

Kein unabhängiger LAN-Browserlauf in dieser Phase: Start/Announce, passende Queries, Goodbye, Umschaltung auf dem Draht, mehrere Interfaces, VPN/Docker/VM und IPv6 bleiben als Nachweise offen. `Testing` schließt den realen mDNS-Worker aus, daher ist der Browser-Schaltertest kein LAN-Nachweis.

## Bestehende Testoberfläche

Alle Testklassen stehen unter `VideoWebPlayer.Tests/`, außer explizit genannt. Vollständige aufgelöste Fallnamen und Parameter sind im TRX erhalten.

| Klasse | Bestehende Methoden / geprüfter Inhalt | Baseline-Fälle |
|--------|--------------------------------------|----------------|
| `MdnsServiceProfileBuilderTests` | `Build_UsesDefaults_WhenNothingConfigured`, `Build_PrefersMdnsPort_OverAllSources`, `Build_UsesBoundServerAddressPort`, `Build_UsesKestrelEndpointUrlPort`, `Build_UsesHostPortFallback`, `Build_UsesConfiguredServiceType`, `Build_UsesConfiguredInstanceName` | 7 |
| `MdnsAdvertiserWorkerTests` | `IsAdvertisementEnabled_RequiresBothSwitches` (vier Kombinationen), `ExecuteAsync_ConfigDisabled_ExitsWithoutPollingAdminSwitch`, `ExecuteAsync_AdminSwitchInitialReadFails_DoesNotAdvertise` | 6 |
| `MdnsOptionsValidatorTests` | `Validate_AcceptsDefaults`, `Validate_RejectsInvalidPort`, `Validate_RejectsInvalidServiceType`, `Validate_AcceptsValidServiceType`, `Validate_RejectsEmptyInstanceName`, `Validate_RejectsInstanceNameLongerThan63Characters`, `Validate_AcceptsEmptyInstanceName_WhenDisabled` | 23 |
| `MdnsConfigurationTests` | `MdnsSection_BindsToOptions` | 1 |
| `MdnsRegistrationTests` | `AddVideoWebPlayerServices_DoesNotRegisterWorker_InTesting`, `AddVideoWebPlayerServices_RegistersWorker_OutsideTesting` | 2 |
| `ProgramSettingsServiceTests` | `GetMdnsAdvertisementEnabledAsync_DefaultsToTrue`, `UpdateGeneralSettingsAsync_PersistsMdnsAdvertisementEnabled`, `UpdateMdnsAdvertisementEnabledAsync_Persists`, dazu bestehende URL-/OnAir-Tests derselben Klasse | 11 |
| `ProgramSettingsServiceTests_AgeWindow`, `ProgramSettingsServiceTests_SetupRace` | Durch Klassenpräfix mit erfasst: bestehende Fensterregeln und SQLite-Setup-Anlagerennen | 11 + 2 |
| `ProgramSettingsE2ETests` | `Admin_TogglesMdnsAdvertisement_AndSettingPersists`; echte Chromium-UI, Persistenz und Reload | 1 |
| `Services/Backups/VideoWebPlayerBackupDataTests` | `ReadFromAsync_LegacyBackupWithoutMdnsAdvertisementEnabledColumn_RestoresAsEnabled` | 1 |

`ProgramSettingsE2ETests` enthält zusätzlich `NonAdmin_GetsNotAuthorized_OnProgramSettings` und zwei PublicBaseUrl-Browserfälle; sie wurden hier nicht ausgeführt. Der bestehende mDNS-Schaltertest prüft keine Worker-Aktivierung, da der Host `Testing` verwendet.

## Hilfsmethoden

- `MdnsServiceProfileBuilderTests.EmptyConfiguration` / `CreateConfiguration`: InMemory-Konfiguration, keine Netzwerkverbindung.
- `MdnsAdvertiserWorkerTests.CreateWorker`: Moq-Server und ScopeFactory, bereits gestartete Lifetime. Features-Zugriff kann werfen, damit keine echte `ServiceDiscovery` entsteht.
- `MdnsRegistrationTests.RegistersWorker`: DI-Deskriptoren aus WebApplicationBuilder prüfen, ohne Advertisement zu starten.
- `Helpers/PairingTestDb.CreateAsync`: echte SQLite-InMemory-Datenbank über `UseSqlite`, keine EF-InMemory-Simulation; `EnsureCreatedAsync` für Testschema.
- `ProgramSettingsE2ETests`: lokales Kestrel mit dynamischem Port, SQLite-Datei, Benutzeranlage, Login, gemeinsamer `ChromiumTestLauncher`; Browser-Infrastrukturfehler werden als Testfehler ausgewiesen.
- `LegacyBackupArchiveBuilder.RemoveColumnsAsync`: vorhandenen Backup-Stream um mDNS-Spalte reduzieren; der Regressionstest stellt ihn wieder her und verlangt Standard `true`.

