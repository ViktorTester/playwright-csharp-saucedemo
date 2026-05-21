using Microsoft.Playwright;
using SauceDemo.Tests.Config;

namespace SauceDemo.Tests.Pages;

public class LoginPage
{
    private readonly IPage _page;

    public LoginPage(IPage page)
    {
        _page = page;
    }

    private ILocator UsernameInput =>
        _page.GetByPlaceholder("Username");

    private ILocator PasswordInput =>
        _page.GetByPlaceholder("Password");

    private ILocator LoginButton =>
        _page.GetByRole(AriaRole.Button, new() { Name = "Login" });
    
    public async Task Open()
    {
        await _page.GotoAsync(TestSettings.BaseUrl);
        await AssertPageLoaded();
    }

    private async Task AssertPageLoaded()
    {
        await Assertions.Expect(_page).ToHaveURLAsync(TestSettings.BaseUrl);
        await Assertions.Expect(UsernameInput).ToBeVisibleAsync();
        await Assertions.Expect(PasswordInput).ToBeVisibleAsync();
        await Assertions.Expect(LoginButton).ToBeVisibleAsync();
    }
    
    public async Task Login(string username, string password)
    {
        await UsernameInput.FillAsync(username);
        await PasswordInput.FillAsync(password);

        await LoginButton.ClickAsync();
    }
}