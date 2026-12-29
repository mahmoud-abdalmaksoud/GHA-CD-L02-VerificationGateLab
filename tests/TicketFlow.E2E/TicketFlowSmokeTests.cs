using Microsoft.Playwright;
using Xunit;

namespace TicketFlow.E2E;

public sealed class TicketFlowSmokeTests : IAsyncLifetime
{
    private IPlaywright _playwright = null!;
    private IBrowser _browser = null!;
    private readonly string _baseUrl;
    private readonly string _artifactsDir;

    public TicketFlowSmokeTests()
    {
        _baseUrl = (Environment.GetEnvironmentVariable("APP_URL") ?? "http://localhost:8080").TrimEnd('/');
        _artifactsDir = Path.Combine(Directory.GetCurrentDirectory(), "playwright-artifacts");
        Directory.CreateDirectory(_artifactsDir);
    }

    public async Task InitializeAsync()
    {
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = true
        });
    }

    public async Task DisposeAsync()
    {
        await _browser.DisposeAsync();
        _playwright.Dispose();
    }

    [Fact]
    public async Task HomePage_LoadsCatalogEventsAndEnvironmentBadge()
    {
        await RunWithFailureCaptureAsync(nameof(HomePage_LoadsCatalogEventsAndEnvironmentBadge), async page =>
        {
            await page.GotoAsync(_baseUrl, new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });

            var envBadge = page.GetByTestId("env-badge");
            await envBadge.WaitForAsync(new LocatorWaitForOptions { Timeout = 10_000 });
            Assert.False(string.IsNullOrWhiteSpace(await envBadge.TextContentAsync()));

            var cards = page.GetByTestId("event-card");
            await cards.First.WaitForAsync(new LocatorWaitForOptions { Timeout = 10_000 });
            var count = await cards.CountAsync();
            Assert.True(count >= 3, $"Expected at least 3 catalog events, found {count}.");
        });
    }

    [Fact]
    public async Task EventDetails_CanBeSelectedAndDisplayed()
    {
        await RunWithFailureCaptureAsync(nameof(EventDetails_CanBeSelectedAndDisplayed), async page =>
        {
            await page.GotoAsync(_baseUrl, new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });

            var firstSelectBtn = page.GetByTestId("select-event-btn").First;
            await firstSelectBtn.ClickAsync();

            var detailTitle = page.GetByTestId("selected-event-title");
            await detailTitle.WaitForAsync(new LocatorWaitForOptions { Timeout = 10_000 });
            var text = await detailTitle.TextContentAsync();
            Assert.False(string.IsNullOrWhiteSpace(text));
        });
    }

    [Fact]
    public async Task BookingFlow_CreatesReservationAndShowsConfirmationCode()
    {
        await RunWithFailureCaptureAsync(nameof(BookingFlow_CreatesReservationAndShowsConfirmationCode), async page =>
        {
            await page.GotoAsync(_baseUrl, new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });

            await page.GetByTestId("select-event-btn").First.ClickAsync();
            await page.GetByTestId("customer-name-input").FillAsync("Playwright Smoke Tester");
            await page.GetByTestId("quantity-input").FillAsync("2");
            await page.GetByTestId("reserve-btn").ClickAsync();

            var confirmation = page.GetByTestId("booking-confirmation");
            await confirmation.WaitForAsync(new LocatorWaitForOptions { Timeout = 10_000 });
            var confirmationText = await confirmation.TextContentAsync();
            Assert.Contains("TF-", confirmationText ?? string.Empty);
        });
    }

    private async Task RunWithFailureCaptureAsync(string testName, Func<IPage, Task> action)
    {
        var context = await _browser.NewContextAsync();
        await context.Tracing.StartAsync(new TracingStartOptions
        {
            Screenshots = true,
            Snapshots = true,
            Sources = false
        });

        var page = await context.NewPageAsync();
        try
        {
            await action(page);
            await context.Tracing.StopAsync();
        }
        catch
        {
            var screenshotPath = Path.Combine(_artifactsDir, $"{testName}-failure.png");
            var tracePath = Path.Combine(_artifactsDir, $"{testName}-trace.zip");
            await page.ScreenshotAsync(new PageScreenshotOptions { Path = screenshotPath, FullPage = true });
            await context.Tracing.StopAsync(new TracingStopOptions { Path = tracePath });
            throw;
        }
        finally
        {
            await context.CloseAsync();
        }
    }
}
