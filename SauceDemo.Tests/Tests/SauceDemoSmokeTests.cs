using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;

namespace SauceDemo.Tests.Tests;

public class SauceDemoSmokeTests : PageTest
{
    [Test]
    public async Task Should_Open_SauceDemo_Login_Page()
    {
        await Page.GotoAsync("https://www.saucedemo.com/");

        await Expect(Page.GetByRole(AriaRole.Textbox, new() { Name = "Username" })).ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Textbox, new() { Name = "Password" })).ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Button, new() { Name = "Login" })).ToBeVisibleAsync();
    }
}