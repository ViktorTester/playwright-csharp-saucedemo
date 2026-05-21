using Allure.Net.Commons;
using Microsoft.Playwright.NUnit;
using NUnit.Framework.Interfaces;
namespace SauceDemo.Tests.Base;

public class BaseUiTest : PageTest
{
    private string ArtifactDirectory =>
        Path.Combine(TestContext.CurrentContext.WorkDirectory, "TestResults");

    [SetUp]
    public async Task StartTracing()
    {
        Directory.CreateDirectory(ArtifactDirectory);

        await Context.Tracing.StartAsync(new()
        {
            Screenshots = true,
            Snapshots = true,
            Sources = true
        });
    }

    [TearDown]
    public async Task SaveArtifacts()
    {
        var testName = TestContext.CurrentContext.Test.Name
            .Replace(" ", "_")
            .Replace("(", "")
            .Replace(")", "")
            .Replace(",", "_");

        var testFailed =
            TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed;

        var tracePath = Path.Combine(ArtifactDirectory, $"{testName}.zip");

        await Context.Tracing.StopAsync(new()
        {
            Path = tracePath
        });

        AllureApi.AddAttachment(
            name: "Playwright trace",
            type: "application/zip",
            tracePath);

        if (!testFailed)
        {
            return;
        }

        var screenshotPath = Path.Combine(ArtifactDirectory, $"{testName}.png");

        await Page.ScreenshotAsync(new()
        {
            Path = screenshotPath,
            FullPage = true
        });

        AllureApi.AddAttachment(
            name: "Failure screenshot",
            type: "image/png",
            screenshotPath);
    }
}