using Microsoft.Playwright;

namespace SauceDemo.Tests.Pages;

public class LoginPage
{
    private readonly IPage _page;

    public LoginPage(IPage page) => _page = page;

    private ILocator UsernameInput => _page.Locator("[data-test='username']");
    private ILocator PasswordInput => _page.Locator("[data-test='password']");
    public ILocator LoginButton => _page.Locator("[data-test='login-button']");
    public ILocator ErrorMessage => _page.Locator("[data-test='error']");

    public async Task GoToAsync() => await _page.GotoAsync(TestData.BaseUrl);

    public async Task LoginAsync(string username, string password)
    {
        await UsernameInput.FillAsync(username);
        await PasswordInput.FillAsync(password);
        await LoginButton.ClickAsync();
    }

    /// <summary>Opens the login page and signs in with the given user (default password).</summary>
    public async Task GoToAndLoginAsync(string username, string password = TestData.Password)
    {
        await GoToAsync();
        await LoginAsync(username, password);
    }
}
