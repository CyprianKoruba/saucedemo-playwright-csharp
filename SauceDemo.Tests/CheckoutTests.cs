using Microsoft.Playwright.MSTest;
using SauceDemo.Tests.Pages;

namespace SauceDemo.Tests;

[TestClass]
public class CheckoutTests : PageTest
{
    private InventoryPage _inventory = null!;
    private CartPage _cart = null!;
    private CheckoutPage _checkout = null!;

    [TestInitialize]
    public async Task LogInAsStandardUser()
    {
        _inventory = new InventoryPage(Page);
        _cart = new CartPage(Page);
        _checkout = new CheckoutPage(Page);
        await new LoginPage(Page).GoToAndLoginAsync(TestData.StandardUser);
    }

    [TestMethod]
    public async Task FullCheckout_WithOneProduct_ShowsOrderConfirmation()
    {
        await GoToCustomerInfoWithBackpackAsync();
        await _checkout.FillCustomerInfoAsync(TestData.FirstName, TestData.LastName, TestData.PostalCode);
        await Expect(_checkout.Title).ToHaveTextAsync("Checkout: Overview");
        await _checkout.FinishAsync();

        await Expect(_checkout.CompleteHeader).ToHaveTextAsync("Thank you for your order!");
    }

    [TestMethod]
    [DataRow("", TestData.LastName, TestData.PostalCode, "First Name is required")]
    [DataRow(TestData.FirstName, "", TestData.PostalCode, "Last Name is required")]
    [DataRow(TestData.FirstName, TestData.LastName, "", "Postal Code is required")]
    public async Task CustomerInfo_WithMissingField_ShowsRequiredFieldError(
        string firstName, string lastName, string postalCode, string expectedError)
    {
        await GoToCustomerInfoWithBackpackAsync();

        await _checkout.FillCustomerInfoAsync(firstName, lastName, postalCode);

        await Expect(_checkout.ErrorMessage).ToContainTextAsync(expectedError);
        await Expect(_checkout.Title).ToHaveTextAsync("Checkout: Your Information");
    }

    private async Task GoToCustomerInfoWithBackpackAsync()
    {
        await _inventory.AddToCartAsync(TestData.BackpackName);
        await _inventory.OpenCartAsync();
        await Expect(_cart.Title).ToHaveTextAsync("Your Cart");
        await _cart.CheckoutAsync();
    }
}
