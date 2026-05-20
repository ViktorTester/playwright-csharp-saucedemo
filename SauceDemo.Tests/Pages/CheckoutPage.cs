using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;

namespace SauceDemo.Tests.Pages;

public class CheckoutPage
{
    private readonly IPage _page;

    public CheckoutPage(IPage page)
    {
        _page = page;
    }

    private ILocator FirstNameInput =>
        _page.GetByPlaceholder("First Name");

    private ILocator LastNameInput =>
        _page.GetByPlaceholder("Last Name");

    private ILocator PostalCodeInput =>
        _page.GetByPlaceholder("Zip/Postal Code");

    private ILocator ContinueButton =>
        _page.GetByRole(AriaRole.Button, new() { Name = "Continue" });

    private ILocator FinishButton =>
        _page.GetByRole(AriaRole.Button, new() { Name = "Finish" });

    private ILocator CompleteHeader =>
        _page.Locator(".complete-header");

    public async Task FillCheckoutInformation(
        string firstName,
        string lastName,
        string postalCode)
    {
        await FirstNameInput.FillAsync(firstName);
        await LastNameInput.FillAsync(lastName);
        await PostalCodeInput.FillAsync(postalCode);

        await ContinueButton.ClickAsync();
    }

    public async Task AssertOverviewProduct(string productName)
    {
        await Assertions.Expect(
            _page.Locator(".cart_item")
                .Filter(new() { HasText = productName }))
            .ToBeVisibleAsync();
    }

    public async Task FinishOrder()
    {
        await FinishButton.ClickAsync();
    }

    public async Task AssertOrderCompleted()
    {
        await Assertions.Expect(CompleteHeader)
            .ToHaveTextAsync("Thank you for your order!");
    }
}