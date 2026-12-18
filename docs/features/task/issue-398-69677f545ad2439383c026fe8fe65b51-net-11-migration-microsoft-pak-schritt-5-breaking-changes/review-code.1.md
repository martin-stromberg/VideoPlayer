# Code-Review

## Ergebnis

**Status:** Befunde vorhanden

## Befunde

### AuthenticationAuthorizationHttpTests.cs / MediaUpdateHubTests_Authorization.cs

- **Ressourcenlebenszyklus** — `HttpResponseMessage`-Instanzen werden nicht deterministisch freigegeben: `AuthenticationAuthorizationHttpTests.cs:108` (`loginResponse`), `MediaUpdateHubTests_Authorization.cs:83` und `MediaUpdateHubTests_Authorization.cs:146` (jeweils `loginResponse`). Besonders in `AuthenticationAuthorizationHttpTests` wird der Body nicht gelesen; die Verbindung bleibt damit bis zur GC/Finalisierung bzw. zum Schließen des Clients belegt. Da jede Testmethode bereits eine eigene Kestrel-Instanz aufbaut, verstärkt sich der Ressourcenverbrauch in parallelen Läufen.

  Empfehlung: Alle drei Antworten als `using var loginResponse = ...` bzw. in einem umschließenden `using` entsorgen. Für den Login-Redirect in `AuthenticationAuthorizationHttpTests` reicht das deterministische Dispose ohne zusätzliches Body-Lesen.

### HTTP-/Antiforgery-Testklassen

- **Doppelter Code** — Die HTML-Hidden-Field-Extraktion ist nahezu identisch in vier neuen Testklassen kopiert: `AntiforgerySsrHttpTests.cs:131-158`, `IdentityEndpointAntiforgeryHttpTests.cs:173-200`, `IdentityEndpointAntiforgeryHttpTests_TokenContracts.cs:179-202` und `AuthenticationAuthorizationHttpTests.cs:147-174`. Zusätzlich wiederholen die Kestrel-/Factory-Initialisierung und das Anlegen bestätigter Benutzer in `AntiforgerySsrHttpTests.cs:27-53`, `IdentityEndpointAntiforgeryHttpTests.cs:27-53` und `:202-215`, `IdentityEndpointAntiforgeryHttpTests_TokenContracts.cs:33-56` und `:155-167`, `AuthenticationAuthorizationHttpTests.cs:28-45` sowie `MediaUpdateHubTests_Authorization.cs:36-48` und `:156-167` denselben Aufbau mit kleinen Varianten.

  Empfehlung: Einen internen Testhelper für den Kestrel-Factory-Aufbau, die Hidden-Field-Extraktion und das Anlegen bestätigter Benutzer einführen (z. B. unter `VideoWebPlayer.Tests/Helpers`). Die fachlich unterschiedlichen Assertions bleiben in den Testklassen.

### AccountRegisterPageE2ETests.cs

- **Testqualität / fragile Assertions** — `AccountRegisterPageE2ETests.cs:114` prüft die Validierung über die generierte ID `#val-msg-Input-ConfirmPassword-1`. Das numerische Suffix ist ein nicht vereinbarter Render-Implementierungsdetail-Wert; eine korrekte Framework- oder Markup-Änderung kann den Test dadurch falsch negativ machen. Außerdem wird nicht der fachliche Validierungstext selbst geprüft.

  Empfehlung: Die sichtbare Fehlermeldung über ihren fachlichen Text oder eine stabile zugängliche Rolle/Beziehung zum Confirm-Password-Feld prüfen, z. B. `GetByText("The password and confirmation password do not match.")` mit anschließender Viewport-Assertion.

## Verifikation und Hinweise

- Gezielte Stichprobe: Die acht Identity-Endpunkt-Antiforgery-Tests aus `IdentityEndpointAntiforgeryHttpTests` und `IdentityEndpointAntiforgeryHttpTests_TokenContracts` waren grün (8/8).
- Mutationsprobe: Nach temporärem Ersetzen der Login-Antiforgery-Metadaten durch `DisableAntiforgery()` schlug `LoginProcess_WithoutToken_Returns400AndIssuesNoAuthCookie` erwartungsgemäß mit `302` statt `400` fehl. Die Produktionsdatei wurde danach byteidentisch zurückgesetzt (SHA-256 vorher/nachher identisch) und das Testprojekt erneut gebaut.
- Gezielte Stichprobe `AdminIndexAuthenticationStateTests`, `BackgroundServiceFailureTests`, `DependencyInjectionDisposalTests` und `PhysicalFilesWatcherTests`: 5/5 grün.
- Der fokussierte Debug-Build des Testprojekts war erfolgreich; es traten keine `BL0008`-Warnungen auf.
- Kein produktiver Antiforgery-Sicherheitsbefund: Die fünf Identity-POST-Endpunkte tragen validierende Metadaten und konsumieren Formulardaten; das zusätzliche Token-Formbinding bei `DownloadPersonalData` ist für die Minimal-API-Durchsetzung erforderlich. Die BL0008-Initialisierung ist in den zwölf Account-Pages vorhanden. In Produktionscode und Tests wurde kein verbliebenes `DisableAntiforgery` gefunden.
- Der fremde untracked Schritt-1-Ordner wurde nicht gelesen oder verändert. Es wurden keine Commits, kein Staging und kein Branchwechsel ausgeführt.

## Geprüfte Dateien

Liste aller geprüften Dateien:
- `.github/workflows/pr-staging-ci.yml`
- `VideoWebPlayer/Components/Account/IdentityComponentsEndpointRouteBuilderExtensions.cs`
- `VideoWebPlayer/Components/Account/Pages/ExternalLogin.razor`
- `VideoWebPlayer/Components/Account/Pages/ForgotPassword.razor`
- `VideoWebPlayer/Components/Account/Pages/LoginWith2fa.razor`
- `VideoWebPlayer/Components/Account/Pages/LoginWithRecoveryCode.razor`
- `VideoWebPlayer/Components/Account/Pages/Manage/ChangePassword.razor`
- `VideoWebPlayer/Components/Account/Pages/Manage/DeletePersonalData.razor`
- `VideoWebPlayer/Components/Account/Pages/Manage/Email.razor`
- `VideoWebPlayer/Components/Account/Pages/Manage/EnableAuthenticator.razor`
- `VideoWebPlayer/Components/Account/Pages/Manage/Index.razor`
- `VideoWebPlayer/Components/Account/Pages/Manage/SetPassword.razor`
- `VideoWebPlayer/Components/Account/Pages/Register.razor`
- `VideoWebPlayer/Components/Account/Pages/ResetPassword.razor`
- `VideoWebPlayer/Components/Account/Pages/Shared/LoginForm.razor`
- `VideoWebPlayer.Tests/AccountRegisterPageE2ETests.cs`
- `VideoWebPlayer.Tests/AntiforgerySsrHttpTests.cs`
- `VideoWebPlayer.Tests/AuthenticationAuthorizationHttpTests.cs`
- `VideoWebPlayer.Tests/Components/AdminIndexAuthenticationStateTests.cs`
- `VideoWebPlayer.Tests/Extensions/BackgroundServiceFailureTests.cs`
- `VideoWebPlayer.Tests/Extensions/DependencyInjectionDisposalTests.cs`
- `VideoWebPlayer.Tests/Extensions/LocalConfigurationTests.cs`
- `VideoWebPlayer.Tests/Extensions/PhysicalFilesWatcherTests.cs`
- `VideoWebPlayer.Tests/Extensions/ProductionFileProviderStartupTests.cs`
- `VideoWebPlayer.Tests/HostHeaderHttpTests.cs`
- `VideoWebPlayer.Tests/IdentityEndpointAntiforgeryHttpTests.cs`
- `VideoWebPlayer.Tests/IdentityEndpointAntiforgeryHttpTests_TokenContracts.cs`
- `VideoWebPlayer.Tests/IdentityRevalidatingAuthenticationStateProviderTests.cs`
- `VideoWebPlayer.Tests/MediaUpdateHubTests_Authorization.cs`
