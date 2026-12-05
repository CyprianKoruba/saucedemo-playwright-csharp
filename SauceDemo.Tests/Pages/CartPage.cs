using Microsoft.Playwright;

namespace SauceDemo.Tests.Pages;

public class CartPage
{
    private readonly IPage _page;

    public CartPage(IPage page) => _page = page;

    public ILocator Title => _page.Locator("[data-test='title']");
    public ILocator Items => _page.Locator("[data-test='inventory-item']");
    public ILocator ItemNames => _page.Locator("[data-test='inventory-item-name']");
    private ILocator CheckoutButton => _page.Locator("[data-test='checkout']");

    public async Task RemoveAsync(string productName) =>
        await _page.Locator($"[data-test='remove-{ProductSlug.From(productName)}']").ClickAsync();

    public async Task CheckoutAsync() => await CheckoutButton.ClickAsync();
}
