using Microsoft.Playwright.MSTest;
using SauceDemo.Tests.Pages;

namespace SauceDemo.Tests;

[TestClass]
public class SortingTests : PageTest
{
    private InventoryPage _inventory = null!;

    [TestInitialize]
    public async Task LogInAsStandardUser()
    {
        _inventory = new InventoryPage(Page);
        await new LoginPage(Page).GoToAndLoginAsync(TestData.StandardUser);
    }

    [TestMethod]
    public async Task Products_SortedByPriceLowToHigh_AreInAscendingOrder()
    {
        await _inventory.SortByAsync("lohi");

        var prices = await _inventory.GetPricesAsync();

        Assert.IsGreaterThan(1, prices.Count);
        CollectionAssert.AreEqual(prices.OrderBy(p => p).ToList(), prices);
    }

    [TestMethod]
    public async Task Products_SortedByPriceHighToLow_AreInDescendingOrder()
    {
        await _inventory.SortByAsync("hilo");

        var prices = await _inventory.GetPricesAsync();

        Assert.IsGreaterThan(1, prices.Count);
        CollectionAssert.AreEqual(prices.OrderByDescending(p => p).ToList(), prices);
    }
}
