namespace SauceDemo.Tests.Config;

public static class Credentials
{
    public static string Username =>
        Environment.GetEnvironmentVariable("SAUCE_USERNAME")
        ?? throw new InvalidOperationException(
            "SAUCE_USERNAME environment variable is not set.");

    public static string Password =>
        Environment.GetEnvironmentVariable("SAUCE_PASSWORD")
        ?? throw new InvalidOperationException(
            "SAUCE_PASSWORD environment variable is not set.");
}