namespace SauceDemo.Tests.Config;

public static class TestSettings
{
    public static readonly string BaseUrl =
        Environment.GetEnvironmentVariable("BASE_URL")
        ?? "https://www.saucedemo.com/";
}