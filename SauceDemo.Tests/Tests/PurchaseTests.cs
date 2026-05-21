using Allure.NUnit.Attributes;
using SauceDemo.Tests.Base;
using SauceDemo.Tests.Config;
using SauceDemo.Tests.Pages;
using SauceDemo.Tests.TestData;

namespace SauceDemo.Tests.Tests;

public class PurchaseTShirtTests : BaseUiTest
{
    private const string ProductName = "Sauce Labs Bolt T-Shirt";

    [Test]
    [AllureSeverity(Allure.Net.Commons.SeverityLevel.critical)]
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
        await loginPage.Open();

        // Step 2: Login with valid standard user credentials
        // Expected result: User is redirected to the inventory page
        await loginPage.Login(Credentials.Username, Credentials.Password);
        await inventoryPage.AssertPageLoaded();

        // Step 3: Add "Sauce Labs Bolt T-Shirt" to the cart
        // Expected result: Cart badge shows 1 item
        await inventoryPage.AddProductToCart(ProductName);
        await inventoryPage.AssertCartBadgeCount("1");

        // Step 4: Open the cart
        // Expected result: Selected T-shirt is displayed in the cart
        await inventoryPage.OpenCart();
        await cartPage.AssertProductVisible(ProductName);

        // Step 5: Proceed to checkout
        // Expected result: Checkout information page is opened
        await cartPage.ProceedToCheckout();

        // Step 6: Fill checkout information
        // Expected result: Checkout overview page is opened
        await checkoutPage.FillCheckoutInformation(
            CheckoutTestData.FirstName,
            CheckoutTestData.LastName,
            CheckoutTestData.PostalCode);

        // Step 7: Verify order overview
        // Expected result: Correct T-shirt is displayed in the order summary
        await checkoutPage.AssertOverviewProduct(ProductName);

        // Step 8: Finish the order
        // Expected result: Order confirmation message is displayed
        await checkoutPage.FinishOrder();
        await checkoutPage.AssertOrderCompleted();
    }
}