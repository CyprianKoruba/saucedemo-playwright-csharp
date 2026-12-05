namespace SauceDemo.Tests.Pages;

/// <summary>Builds the product part of SauceDemo's data-test ids.</summary>
public static class ProductSlug
{
    // "Sauce Labs Backpack" -> "sauce-labs-backpack"
    public static string From(string productName) => productName.ToLowerInvariant().Replace(' ', '-');
}
