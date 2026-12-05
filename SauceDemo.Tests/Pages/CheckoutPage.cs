using Microsoft.Playwright;

namespace SauceDemo.Tests.Pages;

public class CheckoutPage
{
    private readonly IPage _page;

    public CheckoutPage(IPage page) => _page = page;

    private ILocator FirstNameInput => _page.Locator("[data-test='firstName']");
    private ILocator LastNameInput => _page.Locator("[data-test='lastName']");
    private ILocator PostalCodeInput => _page.Locator("[data-test='postalCode']");
    private ILocator ContinueButton => _page.Locator("[data-test='continue']");
    private ILocator FinishButton => _page.Locator("[data-test='finish']");

    public ILocator Title => _page.Locator("[data-test='title']");
    public ILocator ErrorMessage => _page.Locator("[data-test='error']");
    public ILocator CompleteHeader => _page.Locator("[data-test='complete-header']");

    public async Task FillCustomerInfoAsync(string firstName, string lastName, string postalCode)
    {
        await FirstNameInput.FillAsync(firstName);
        await LastNameInput.FillAsync(lastName);
        await PostalCodeInput.FillAsync(postalCode);
        await ContinueButton.ClickAsync();
    }

    public async Task FinishAsync() => await FinishButton.ClickAsync();
}
