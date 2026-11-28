using Microsoft.Playwright;
using Microsoft.Playwright.Xunit;

namespace RSSFeedReader.E2E.Tests;

public class SubscriptionManagementTests : PageTest
{
    [Fact]
    public async Task User_can_add_duplicate_urls_without_fetching_feeds_or_removing_entries()
    {
        var feedRequestCount = 0;
        var feedUrl = $"https://example.invalid/{Guid.NewGuid():N}/feed.xml";
        var baseUrl = Environment.GetEnvironmentVariable("RSSFEEDREADER_UI_URL") ?? "http://localhost:5213";

        await Page.RouteAsync("https://example.invalid/**", async route =>
        {
            feedRequestCount++;
            await route.AbortAsync();
        });

        var initialLoad = Page.WaitForResponseAsync("**/api/subscriptions");
        await Page.GotoAsync(baseUrl);
        var initialResponse = await initialLoad;
        Assert.True(initialResponse.Ok, $"Initial subscription request failed with HTTP {initialResponse.Status}.");

        var urlInput = Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Feed URL" });
        var addButton = Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Add subscription" });
        var subscriptionList = Page.GetByRole(AriaRole.List, new PageGetByRoleOptions { Name = "Subscriptions" });
        var entries = subscriptionList.GetByRole(AriaRole.Listitem);
        var existingEntryCount = await entries.CountAsync();

        await urlInput.FillAsync(feedUrl);
        await addButton.ClickAsync();
        await Expect(entries).ToHaveCountAsync(existingEntryCount + 1);
        await urlInput.FillAsync(feedUrl);
        await addButton.ClickAsync();

        await Expect(entries).ToHaveCountAsync(existingEntryCount + 2);
        Assert.Equal(feedUrl, (await entries.Nth(existingEntryCount).InnerTextAsync()).Trim());
        Assert.Equal(feedUrl, (await entries.Nth(existingEntryCount + 1).InnerTextAsync()).Trim());

        await urlInput.FillAsync("   ");
        await addButton.ClickAsync();
        await Expect(entries).ToHaveCountAsync(existingEntryCount + 2);

        var buttonLabels = await Page.GetByRole(AriaRole.Button).AllInnerTextsAsync();
        Assert.DoesNotContain(buttonLabels, label => label.Contains("remove", StringComparison.OrdinalIgnoreCase));
        Assert.Equal(0, feedRequestCount);
    }
}
