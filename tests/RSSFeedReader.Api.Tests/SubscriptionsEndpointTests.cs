using System.Net;
using System.Net.Http.Json;
using System.Net.Sockets;
using Microsoft.AspNetCore.Mvc.Testing;

namespace RSSFeedReader.Api.Tests;

public class SubscriptionsEndpointTests
{
    [Fact]
    public async Task Get_returns_empty_list_for_a_new_session()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/api/subscriptions");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var subscriptions = await response.Content.ReadFromJsonAsync<SubscriptionResponse[]>();
        Assert.NotNull(subscriptions);
        Assert.Empty(subscriptions);
    }

    [Fact]
    public async Task Post_accepts_url_text_without_checking_reachability()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        const string url = "not a reachable feed URL";

        using var response = await client.PostAsJsonAsync("/api/subscriptions", new { url });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var subscription = await response.Content.ReadFromJsonAsync<SubscriptionResponse>();
        Assert.NotNull(subscription);
        Assert.Equal(url, subscription.Url);
        Assert.Equal(0, subscription.Position);
    }

    [Fact]
    public async Task Post_does_not_request_the_submitted_feed_url()
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        using var cancellation = new CancellationTokenSource();
        var incomingConnection = listener.AcceptTcpClientAsync(cancellation.Token).AsTask();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        client.Timeout = TimeSpan.FromSeconds(2);
        var url = $"http://127.0.0.1:{port}/feed.xml";

        using var response = await client.PostAsJsonAsync("/api/subscriptions", new { url });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        await Task.Delay(TimeSpan.FromMilliseconds(500));
        var feedWasRequested = incomingConnection.IsCompletedSuccessfully;
        if (feedWasRequested)
        {
            using var connection = await incomingConnection;
        }
        else
        {
            cancellation.Cancel();
            await Assert.ThrowsAnyAsync<OperationCanceledException>(async () => await incomingConnection);
        }

        Assert.False(feedWasRequested, "The API made a network request to the submitted feed URL.");
    }

    [Fact]
    public async Task Get_returns_subscriptions_in_insertion_order_including_duplicates()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        var expectedUrls = new[]
        {
            "https://example.invalid/first.xml",
            "https://example.invalid/second.xml",
            "https://example.invalid/first.xml"
        };

        foreach (var url in expectedUrls)
        {
            using var postResponse = await client.PostAsJsonAsync("/api/subscriptions", new { url });
            Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);
        }

        var subscriptions = await client.GetFromJsonAsync<SubscriptionResponse[]>("/api/subscriptions");

        Assert.NotNull(subscriptions);
        Assert.Equal(expectedUrls, subscriptions.Select(subscription => subscription.Url));
        Assert.Equal(Enumerable.Range(0, expectedUrls.Length), subscriptions.Select(subscription => subscription.Position));
    }

    [Fact]
    public async Task Post_rejects_whitespace_only_url_text()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        using var response = await client.PostAsJsonAsync("/api/subscriptions", new { url = " \t " });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var subscriptions = await client.GetFromJsonAsync<SubscriptionResponse[]>("/api/subscriptions");
        Assert.NotNull(subscriptions);
        Assert.Empty(subscriptions);
    }

    private sealed record SubscriptionResponse(string Url, int Position);
}
