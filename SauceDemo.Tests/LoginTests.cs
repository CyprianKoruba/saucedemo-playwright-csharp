using Microsoft.Playwright.MSTest;
using SauceDemo.Tests.Pages;

namespace SauceDemo.Tests;

[TestClass]
public class LoginTests : PageTest
{
    [TestMethod]
    public async Task StandardUser_WithValidCredentials_SeesProductList()
    {
        var login = new LoginPage(Page);
        var inventory = new InventoryPage(Page);

        await login.GoToAndLoginAsync(TestData.StandardUser);

        await Expect(Page).ToHaveURLAsync($"{TestData.BaseUrl}/inventory.html");
        await Expect(inventory.Title).ToHaveTextAsync("Products");
        await Expect(inventory.Items).Not.ToHaveCountAsync(0);
    }

    [TestMethod]
    [DataRow("", TestData.Password, "Username is required")]
    [DataRow(TestData.StandardUser, "", "Password is required")]
    [DataRow(TestData.StandardUser, "wrong_password", "Username and password do not match")]
    public async Task Login_WithInvalidInput_ShowsExpectedError(string username, string password, string expectedError)
    {
        var login = new LoginPage(Page);

        await login.GoToAndLoginAsync(username, password);

        await Expect(login.ErrorMessage).ToContainTextAsync(expectedError);
    }

    [TestMethod]
    public async Task LockedOutUser_CannotLogIn_SeesLockedOutMessage()
    {
        var login = new LoginPage(Page);

        await login.GoToAndLoginAsync(TestData.LockedOutUser);

        await Expect(login.ErrorMessage).ToContainTextAsync("this user has been locked out");
    }

    [TestMethod]
    public async Task LoggedInUser_CanLogOutThroughMenu_ReturnsToLoginPage()
    {
        var login = new LoginPage(Page);
        var inventory = new InventoryPage(Page);
        await login.GoToAndLoginAsync(TestData.StandardUser);

        await inventory.LogoutAsync();

        await Expect(Page).ToHaveURLAsync($"{TestData.BaseUrl}/");
        await Expect(login.LoginButton).ToBeVisibleAsync();
    }
}
