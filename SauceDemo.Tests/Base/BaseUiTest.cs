using Allure.Net.Commons;
using Microsoft.Playwright.NUnit;
using NUnit.Framework.Interfaces;

namespace SauceDemo.Tests.Base;

public abstract class BaseUiTest : PageTest
{
    private string ArtifactDirectory =>
        Path.Combine(TestContext.CurrentContext.WorkDirectory, "TestResults");

    [SetUp]
    public async Task StartTracing()
    {
        Directory.CreateDirectory(ArtifactDirectory);

        // Start tracing for every test. This gives reproducible evidence for UI failures.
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
        var safeTestName = CreateSafeFileName(TestContext.CurrentContext.Test.FullName);
        var testFailed = TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed;

        if (testFailed)
        {
            await CaptureFailureScreenshot(safeTestName);
        }

        await StopTracingAndAttachTrace(safeTestName);
    }

    private async Task CaptureFailureScreenshot(string safeTestName)
    {
        var screenshotPath = Path.Combine(ArtifactDirectory, $"{safeTestName}.png");

        try
        {
            // Capture screenshot before stopping the trace
            await Page.ScreenshotAsync(new()
            {
                Path = screenshotPath,
                FullPage = true
            });

            AddAllureAttachmentIfExists(
                name: "Failure screenshot",
                type: "image/png",
                filePath: screenshotPath);
        }
        catch (Exception exception)
        {
            // Do not hide the original test failure with an artifact collection failure.
            TestContext.Progress.WriteLine($"Failed to capture screenshot: {exception.Message}");
        }
    }

    private async Task StopTracingAndAttachTrace(string safeTestName)
    {
        var tracePath = Path.Combine(ArtifactDirectory, $"{safeTestName}.zip");

        try
        {
            await Context.Tracing.StopAsync(new()
            {
                Path = tracePath
            });

            // Attach trace for every test.
            AddAllureAttachmentIfExists(
                name: "Playwright trace",
                type: "application/zip",
                filePath: tracePath);
        }
        catch (Exception exception)
        {
            // Do not hide the original test failure with a trace collection failure.
            TestContext.Progress.WriteLine($"Failed to stop tracing: {exception.Message}");
        }
    }

    private static string CreateSafeFileName(string value)
    {
        var invalidChars = Path.GetInvalidFileNameChars();

        return string.Concat(value.Select(character =>
            invalidChars.Contains(character) ? '_' : character));
    }

    private static void AddAllureAttachmentIfExists(
        string name,
        string type,
        string filePath)
    {
        if (!File.Exists(filePath))
        {
            TestContext.Progress.WriteLine($"Attachment file was not found: {filePath}");
            return;
        }

        AllureApi.AddAttachment(name, type, filePath);
    }
}
