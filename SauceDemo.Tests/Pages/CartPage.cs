using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;

namespace SauceDemo.Tests.Pages;

public class CartPage
{
    private readonly IPage _page;

    public CartPage(IPage page)
    {
        _page = page;
    }

    private ILocator CheckoutButton =>
        _page.GetByRole(AriaRole.Button, new() { Name = "Checkout" });

    public ILocator CartItem(string productName) =>
        _page.Locator(".cart_item")
            .Filter(new() { HasText = productName });

    public async Task AssertProductVisible(string productName)
    {
        await Assertions.Expect(CartItem(productName))
            .ToBeVisibleAsync();
    }

    public async Task ProceedToCheckout()
    {
        await CheckoutButton.ClickAsync();
    }
}