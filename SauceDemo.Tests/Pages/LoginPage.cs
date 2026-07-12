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

    private ILocator ErrorMessage =>
        _page.Locator("[data-test='error']");

    public async Task Open()
    {
        await _page.GotoAsync(TestSettings.BaseUrl);
        await AssertPageLoaded();
    }

    public async Task AssertPageLoaded()
    {
        await Assertions.Expect(_page).ToHaveURLAsync(TestSettings.BaseUrl);
        await Assertions.Expect(_page).ToHaveTitleAsync("Swag Labs");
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

    public async Task AssertLoginError(string expectedMessage)
    {
        await Assertions.Expect(ErrorMessage).ToBeVisibleAsync();
        await Assertions.Expect(ErrorMessage).ToContainTextAsync(expectedMessage);
    }
}