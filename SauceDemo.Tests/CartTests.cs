using Microsoft.Playwright.MSTest;
using SauceDemo.Tests.Pages;

namespace SauceDemo.Tests;

[TestClass]
public class CartTests : PageTest
{
    private InventoryPage _inventory = null!;
    private CartPage _cart = null!;

    [TestInitialize]
    public async Task LogInAsStandardUser()
    {
        _inventory = new InventoryPage(Page);
        _cart = new CartPage(Page);
        await new LoginPage(Page).GoToAndLoginAsync(TestData.StandardUser);
    }

    [TestMethod]
    public async Task AddingProduct_ToCart_SetsCartBadgeToOne()
    {
        await _inventory.AddToCartAsync(TestData.BackpackName);

        await Expect(_inventory.CartBadge).ToHaveTextAsync("1");
    }

    [TestMethod]
    public async Task RemovingProduct_FromInventoryList_HidesCartBadge()
    {
        await _inventory.AddToCartAsync(TestData.BackpackName);
        await Expect(_inventory.CartBadge).ToHaveTextAsync("1");

        await _inventory.RemoveFromCartAsync(TestData.BackpackName);

        await Expect(_inventory.CartBadge).ToHaveCountAsync(0);
    }

    [TestMethod]
    public async Task RemovingProduct_FromCart_LeavesCartEmpty()
    {
        await _inventory.AddToCartAsync(TestData.BackpackName);
        await _inventory.OpenCartAsync();
        await Expect(_cart.Title).ToHaveTextAsync("Your Cart");
        await Expect(_cart.ItemNames).ToHaveTextAsync(TestData.BackpackName);

        await _cart.RemoveAsync(TestData.BackpackName);

        await Expect(_cart.Items).ToHaveCountAsync(0);
        await Expect(_inventory.CartBadge).ToHaveCountAsync(0);
    }
}
