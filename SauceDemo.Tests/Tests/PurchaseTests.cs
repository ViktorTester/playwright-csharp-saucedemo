using Allure.Net.Commons;
using Allure.NUnit;
using Allure.NUnit.Attributes;
using SauceDemo.Tests.Base;
using SauceDemo.Tests.Config;
using SauceDemo.Tests.Pages;
using SauceDemo.Tests.TestData;

namespace SauceDemo.Tests.Tests;

[AllureNUnit]
[AllureSuite("SauceDemo")]
[AllureFeature("Checkout")]
public class PurchaseTShirtTests : BaseUiTest
{
    private const string ProductName = "Sauce Labs Bolt T-Shirt";

    [Test]
    [AllureSeverity(SeverityLevel.critical)]
    [AllureStory("Standard user can purchase a T-shirt")]
    [AllureDescription("Verifies that a standard user can login, add a T-shirt to the cart, complete checkout, and see order confirmation.")] 
    public async Task Standard_User_Can_Purchase_T_Shirt()
    {

        var loginPage = new LoginPage(Page);
        var inventoryPage = new InventoryPage(Page);
        var cartPage = new CartPage(Page);
        var checkoutPage = new CheckoutPage(Page);

        // Step 1: Open SauceDemo login page
        // Expected result: Login page is displayed and ready for authentication
        await AllureApi.Step("Open SauceDemo login page", async () =>
        {
            await loginPage.Open();
        });
        
        // Step 2: Login with valid standard user credentials
        // Expected result: User is redirected to the inventory page
        await AllureApi.Step("Log in as standard user", async () =>
        {
            await loginPage.Login(Credentials.Username, Credentials.Password);
            await inventoryPage.AssertPageLoaded();
        });


        // Step 3: Add "Sauce Labs Bolt T-Shirt" to the cart
        // Expected result: Cart badge shows 1 item
        await AllureApi.Step("Add T-shirt to the cart", async () =>
        {
            await inventoryPage.AddProductToCart(ProductName);
            await inventoryPage.AssertCartBadgeCount("1");
        });

        // Step 4: Open the cart
        // Expected result: Selected T-shirt is displayed in the cart
        await AllureApi.Step("Open cart and verify selected product", async () =>
        {
            await inventoryPage.OpenCart();
            await cartPage.AssertProductVisible(ProductName);
        });

        // Step 5: Proceed to checkout
        // Expected result: Checkout information page is opened
        await AllureApi.Step("Proceed to checkout", async () =>
        {
            await cartPage.ProceedToCheckout();
        });


        // Step 6: Fill checkout information
        // Expected result: Checkout overview page is opened
        await AllureApi.Step("Fill checkout information", async () =>
        {
            await checkoutPage.FillCheckoutInformation(
                CheckoutTestData.FirstName,
                CheckoutTestData.LastName,
                CheckoutTestData.PostalCode);
        });

        // Step 7: Verify order overview
        // Expected result: Correct T-shirt is displayed in the order summary
        await AllureApi.Step("Verify order overview", async () =>
        {
            await checkoutPage.AssertOverviewProduct(ProductName);
        });

        // Step 8: Finish the order
        // Expected result: Order confirmation message is displayed
        await AllureApi.Step("Finish order and verify confirmation", async () =>
        {
            await checkoutPage.FinishOrder();
            await checkoutPage.AssertOrderCompleted();
        });
    }
}