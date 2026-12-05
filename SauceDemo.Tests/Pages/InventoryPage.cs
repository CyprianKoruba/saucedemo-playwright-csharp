using System.Globalization;
using Microsoft.Playwright;

namespace SauceDemo.Tests.Pages;

public class InventoryPage
{
    private readonly IPage _page;

    public InventoryPage(IPage page) => _page = page;

    public ILocator Title => _page.Locator("[data-test='title']");
    public ILocator Items => _page.Locator("[data-test='inventory-item']");
    public ILocator ItemPrices => _page.Locator("[data-test='inventory-item-price']");
    public ILocator CartBadge => _page.Locator("[data-test='shopping-cart-badge']");
    private ILocator SortDropdown => _page.Locator("[data-test='product-sort-container']");
    private ILocator CartLink => _page.Locator("[data-test='shopping-cart-link']");
    private ILocator MenuButton => _page.Locator("#react-burger-menu-btn");
    private ILocator LogoutLink => _page.Locator("[data-test='logout-sidebar-link']");

    public async Task AddToCartAsync(string productName) =>
        await _page.Locator($"[data-test='add-to-cart-{ProductSlug.From(productName)}']").ClickAsync();

    public async Task RemoveFromCartAsync(string productName) =>
        await _page.Locator($"[data-test='remove-{ProductSlug.From(productName)}']").ClickAsync();

    /// <summary>Selects a sort option by its value: "az", "za", "lohi" or "hilo".</summary>
    public async Task SortByAsync(string option) => await SortDropdown.SelectOptionAsync(option);

    /// <summary>Returns the product prices in the order they are displayed ("$29.99" -> 29.99).</summary>
    public async Task<List<decimal>> GetPricesAsync()
    {
        await ItemPrices.First.WaitForAsync();
        var texts = await ItemPrices.AllInnerTextsAsync();
        return texts.Select(text => decimal.Parse(text.Replace("$", ""), CultureInfo.InvariantCulture)).ToList();
    }

    public async Task OpenCartAsync() => await CartLink.ClickAsync();

    public async Task LogoutAsync()
    {
        await MenuButton.ClickAsync();
        await LogoutLink.ClickAsync();
    }
}
