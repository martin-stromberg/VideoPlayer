# Code-Review

## Ergebnis

**Status:** Keine Befunde

## Verifikation der Nachbesserung zu `review-code.1.md`

Alle drei Befunde der ersten Runde sind geschlossen:

1. **Deterministisches Disposal der `loginResponse`-Instanzen** — erfüllt:
   `AuthenticationAuthorizationHttpTests.cs:70` (`using var loginResponse`),
   `MediaUpdateHubTests_Authorization.cs:64` und `MediaUpdateHubTests_Authorization.cs:124`
   (jeweils `using var loginResponse`).

2. **Gemeinsame Testhelper ohne falsche Abstraktion oder Verhaltensänderung** — erfüllt:
   - `VideoWebPlayer.Tests/Helpers/KestrelHttpTestHost.cs` kapselt den bisher vierfach kopierten
     Kestrel-/Factory-Aufbau, die Client-Erzeugung und das Anlegen bestätigter Benutzer. Alle
     öffentlichen Member werden tatsächlich genutzt (`CreateClient` in `MediaUpdateHubTests_Authorization`,
     `CreateRedirectFreeClient` in den drei Cookie-führenden Testklassen, `CreateConfirmedUserAsync`
     und `ServerUrl` mehrfach); kein toter Code, keine spekulative Abstraktion.
   - Die Verhaltensvarianten sind korrekt erhalten geblieben: `MediaUpdateHubTests_Authorization.cs:28`
     startet den Host mit `useStaticWebAssets: false` wie zuvor ohne `UseStaticWebAssets()`, die drei
     anderen Klassen mit `true` wie zuvor. Der Cookie-Container liegt nun pro erzeugtem Client statt
     pro Testklasse; da jede Klasse genau einen Client erzeugt, ist das Verhalten identisch.
   - `VideoWebPlayer.Tests/Helpers/HtmlFormFields.cs` zieht die identische Hidden-Field-Extraktion
     zusammen; `ExtractHiddenFieldsFromForm` wird von `IdentityEndpointAntiforgeryHttpTests_TokenContracts`
     genutzt und ist kein toter Code.

3. **Stabile fachliche Validierungstext-Assertion im Registrierungs-E2E** — erfüllt:
   `AccountRegisterPageE2ETests.cs:114-117` prüft den fachlichen Fehlertext
   „The password and confirmation password do not match." (steht im Domain-Vertrag
   `Register.razor:185` als `Compare`-ErrorMessage) statt der generierten ID. Die Einordnung über das
   `.form-floating`-Element mit `#Input_ConfirmPassword` ist korrekt, weil die `ValidationMessage`
   in `Register.razor:42-46` innerhalb genau dieser Gruppe gerendert wird; die gleichlautende
   `ValidationSummary`-Ausgabe (`Register.razor:31`) liegt außerhalb und stört die Eindeutigkeit nicht.

## Verifikation und Hinweise

- Gezielte Stichprobe: `IdentityEndpointAntiforgeryHttpTests` + `IdentityEndpointAntiforgeryHttpTests_TokenContracts`
  + `AuthenticationAuthorizationHttpTests` — 12/12 grün; `MediaUpdateHubTests_Authorization` +
  beide `AccountRegisterPageE2ETests` (inklusive der geänderten E2E-Assertion) — 6/6 grün.
- Die E2E-Assertion ist nicht vakuum: Der exakte Validierungstext wird nur bei fehlschlagender
  Passwortgleichheit gerendert; `ToBeVisibleAsync` schlägt sonst fehl. Zusätzlich prüft der Test
  das Nicht-Anlegen des Benutzers in der Datenbank.
- Antiforgery-/Identity-Security unverändert korrekt: Kein `DisableAntiforgery` mehr im gesamten
  Produktivcode und in den Tests (grep über `VideoWebPlayer` und `VideoWebPlayer.Tests` ohne Treffer);
  alle fünf Identity-POST-Endpunkte tragen `RequireAntiforgeryTokenAttribute`-Metadaten, die Pipeline
  enthält `UseAntiforgery()` (`WebApplicationExtensions.cs:121`). Das Token-Formbinding
  `[FromForm(Name = "__RequestVerificationToken")] string? antiforgeryToken` an `DownloadPersonalData`
  (`IdentityComponentsEndpointRouteBuilderExtensions.cs:133`) ist bewusst ungenutzt und erzwingt das
  Form-Parsing für die Minimal-API-Antiforgery-Durchsetzung — kein Befund.
- `Logout_WithoutToken_Returns400AndKeepsSession` belegt den Session-Erhalt korrekt: 403 (angemeldeter
  Nicht-Administrator) ist vom 401-Fall (anonym) unterscheidbar.
- Die BL0008-Behebung ist projektweit vollständig: Alle `[SupplyParameterFromForm]`-Eigenschaften der
  Account-Pages verwenden `= default!` mit `Input ??= new()` im Lifecycle (inklusive der nicht im Diff
  befindlichen `ResendEmailConfirmation.razor` und `Manage/ExternalLogins.razor`); im Debug-Build des
  Testlaufs traten keine BL0008-Warnungen auf. Die Entfernung von BL0008 aus der CI-Warnungsausnahme
  in `.github/workflows/pr-staging-ci.yml` ist damit konsistent.
- Open-Redirect-Seite: `LoginProcess`/`Logout` nutzen `TypedResults.LocalRedirect` mit
  leading-slash-Normalisierung — nicht-lokale Ziele werden vom Framework abgelehnt.
- Hinweis ohne Befundcharakter: `IdentityRevalidatingAuthenticationStateProviderTests` erzeugt den
  Provider manuell und entsorgt ihn nicht. Praktisch folgenlos, da der Revalidierungsloop von
  `RevalidatingServerAuthenticationStateProvider` erst mit dem ersten `AuthenticationStateChanged`-Ereignis
  startet, das im Test nie ausgelöst wird; es verbleibt lediglich eine leere CancellationTokenSource-Allokation.
- `SqliteConnection.ClearAllPools()` im Testhost-Dispose entspricht dem bisherigen Projektmuster und
  ist keine Verschlechterung der Parallelisierung.
- Der fremde untracked Schritt-1-Ordner wurde nicht gelesen oder verändert. Es wurden keine Commits,
  kein Staging und kein Branchwechsel ausgeführt; keine Datei wurde mutiert.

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
- `VideoWebPlayer.Tests/Helpers/HtmlFormFields.cs`
- `VideoWebPlayer.Tests/Helpers/KestrelHttpTestHost.cs`
- `VideoWebPlayer.Tests/HostHeaderHttpTests.cs`
- `VideoWebPlayer.Tests/IdentityEndpointAntiforgeryHttpTests.cs`
- `VideoWebPlayer.Tests/IdentityEndpointAntiforgeryHttpTests_TokenContracts.cs`
- `VideoWebPlayer.Tests/IdentityRevalidatingAuthenticationStateProviderTests.cs`
- `VideoWebPlayer.Tests/MediaUpdateHubTests_Authorization.cs`
