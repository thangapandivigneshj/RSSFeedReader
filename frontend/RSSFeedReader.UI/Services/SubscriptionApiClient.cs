using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace RSSFeedReader.UI.Services;

public sealed class SubscriptionApiClient(HttpClient httpClient)
{
    public async Task<IReadOnlyList<SubscriptionDto>> GetSubscriptionsAsync(CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync("subscriptions", cancellationToken);
        await EnsureSuccessStatusCodeAsync(response, cancellationToken);

        return await response.Content.ReadFromJsonAsync<SubscriptionDto[]>(cancellationToken)
            ?? throw new JsonException("The subscription API returned an empty response.");
    }

    public async Task<SubscriptionDto> AddSubscriptionAsync(string url, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync("subscriptions", new AddSubscriptionRequest(url), cancellationToken);
        await EnsureSuccessStatusCodeAsync(response, cancellationToken);

        return await response.Content.ReadFromJsonAsync<SubscriptionDto>(cancellationToken)
            ?? throw new JsonException("The subscription API returned an empty response.");
    }

    private static async Task EnsureSuccessStatusCodeAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
        var message = string.IsNullOrWhiteSpace(responseBody)
            ? response.ReasonPhrase
            : responseBody;

        throw new HttpRequestException(
            $"Subscription API request failed with {(int)response.StatusCode} {response.StatusCode}: {message}",
            null,
            response.StatusCode);
    }

    private sealed record AddSubscriptionRequest(string Url);
}

public sealed record SubscriptionDto(string Url, int Position);
