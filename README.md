# SauceDemo – Playwright + C# UI tests

[![Tests](https://github.com/CyprianKoruba/saucedemo-playwright-csharp/actions/workflows/tests.yml/badge.svg)](https://github.com/CyprianKoruba/saucedemo-playwright-csharp/actions/workflows/tests.yml)

End-to-end UI test suite for the demo shop [saucedemo.com](https://www.saucedemo.com), written in C# with Playwright and MSTest. Tests run headless and are executed on every push and pull request via GitHub Actions.

## Tech stack

- C# / .NET 8
- [Playwright for .NET](https://playwright.dev/dotnet/) (`Microsoft.Playwright.MSTest.v4`)
- MSTest 4 (test classes inherit from `PageTest`)
- Page Object Model with `data-test` locators
- GitHub Actions (CI, TRX results uploaded as an artifact)

## Tested scenarios

| Area | Scenario |
| --- | --- |
| Login | `standard_user` logs in and sees the product list |
| Login | Invalid input shows the matching error (data-driven): empty username, empty password, wrong password |
| Login | `locked_out_user` sees the "locked out" message |
| Login | Logging out through the menu returns to the login page |
| Cart | Adding a product sets the cart badge to 1 |
| Cart | Adding and removing a product on the product list hides the cart badge |
| Cart | Removing a product in the cart leaves the cart empty |
| Sorting | "Price (low to high)" lists prices in ascending order |
| Sorting | "Price (high to low)" lists prices in descending order |
| Checkout | Full flow: cart → customer info → overview → "Thank you for your order!" |
| Checkout | Missing first name, last name or postal code shows the matching "… is required" error (data-driven) |

Each test is independent: `PageTest` gives every test a fresh browser context.

## Running locally

Prerequisites: [.NET 8 SDK](https://dotnet.microsoft.com/download) and PowerShell (`pwsh`) for the browser installer.

```bash
cd SauceDemo.Tests
dotnet build
pwsh bin/Debug/net8.0/playwright.ps1 install      # add --with-deps on Linux
dotnet test
```

To watch the browser while debugging: `HEADED=1 dotnet test`.

## Project structure

```
.github/workflows/tests.yml   CI pipeline
SauceDemo.sln                 Solution file
SauceDemo.Tests/
├── Pages/                    Page objects: LoginPage, InventoryPage, CartPage, CheckoutPage
│   └── ProductSlug.cs        Product name → data-test id slug
├── TestData.cs               URLs, credentials and checkout data in one place
├── LoginTests.cs             Login / logout scenarios
├── CartTests.cs              Add / remove product scenarios
├── CheckoutTests.cs          Checkout flow and form validation
├── SortingTests.cs           Price sorting scenarios
└── MSTestSettings.cs         Parallel execution settings
```
