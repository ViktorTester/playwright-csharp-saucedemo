using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;

namespace SauceDemo.Tests.Pages;

public class InventoryPage
{
    private readonly IPage _page;

    public InventoryPage(IPage page)
    {
        _page = page;
    }

    private ILocator InventoryContainer =>
        _page.Locator(".inventory_list");

    private ILocator CartBadge =>
        _page.Locator(".shopping_cart_badge");

    private ILocator ShoppingCartLink =>
        _page.Locator(".shopping_cart_link");

    public ILocator ProductCard(string productName) =>
        _page.Locator(".inventory_item")
            .Filter(new() { HasText = productName });

    public async Task AssertPageLoaded()
    {
        await Assertions.Expect(InventoryContainer).ToBeVisibleAsync();
    }

    public async Task AddProductToCart(string productName)
    {
        await ProductCard(productName)
            .GetByRole(AriaRole.Button, new() { Name = "Add to cart" })
            .ClickAsync();
    }

    public async Task AssertCartBadgeCount(string expectedCount)
    {
        await Assertions.Expect(CartBadge)
            .ToHaveTextAsync(expectedCount);
    }

    public async Task OpenCart()
    {
        await ShoppingCartLink.ClickAsync();
    }
}