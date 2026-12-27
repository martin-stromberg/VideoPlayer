using Microsoft.Playwright;
using VideoWebPlayer.Tests.Helpers;
using System.Security.Cryptography;
var url = args[0];
using var playwright = await Playwright.CreateAsync();
await using var browser = await ChromiumTestLauncher.LaunchAsync(playwright);
var page = await browser.NewPageAsync();
page.SetDefaultTimeout(45000);
try
{
    var password = Convert.ToBase64String(RandomNumberGenerator.GetBytes(24)) + "Aa1!";
    await page.GotoAsync(url + "/Account/Register");
    await page.Locator("input[autocomplete=username]").FillAsync("runtime400@example.invalid");
    await page.Locator("input[type=password]").Nth(0).FillAsync(password);
    await page.Locator("input[type=password]").Nth(1).FillAsync(password);
    await page.GetByRole(AriaRole.Button, new() { Name = "Register", Exact = true }).ClickAsync();
    await page.GetByRole(AriaRole.Link, new() { Name = "Click here to confirm your account" }).ClickAsync();
    await page.GotoAsync(url + "/Account/Login");
    await page.Locator("#email").FillAsync("runtime400@example.invalid");
    await page.Locator("#password").FillAsync(password);
    await page.GetByRole(AriaRole.Button, new() { Name = "Log in", Exact = true }).ClickAsync();
    await page.GotoAsync(url + "/admin/program-settings");
    await page.GetByRole(AriaRole.Heading, new() { Name = "Allgemein", Exact = true }).WaitForAsync();
    await page.WaitForTimeoutAsync(2000);
    var toggle = page.GetByLabel("Server per mDNS im Netzwerk ankündigen");
    if (!await toggle.IsCheckedAsync()) throw new Exception("Initial admin switch was not enabled");
    Console.WriteLine("ready");
    foreach (var enabled in new[] {false,true})
    {
        if (Console.ReadLine() != (enabled ? "on" : "off")) throw new Exception("Unexpected coordination command");
        await toggle.SetCheckedAsync(enabled);
        await page.GetByRole(AriaRole.Button, new() { Name = "Speichern", Exact = true }).ClickAsync();
        await page.GetByText("Gespeichert.", new() { Exact = true }).WaitForAsync();
        Console.WriteLine(enabled ? "on" : "off");
    }
    Console.ReadLine();
}
catch (Exception ex)
{
    Console.Error.WriteLine("UI failure: " + ex.Message + " URL=" + page.Url);
    Console.Error.WriteLine(await page.Locator("body").InnerTextAsync());
    throw;
}
