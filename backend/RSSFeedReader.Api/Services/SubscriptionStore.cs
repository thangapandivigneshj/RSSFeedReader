using RSSFeedReader.Api.Models;

namespace RSSFeedReader.Api.Services;

public sealed class SubscriptionStore
{
    private readonly object _gate = new();
    private readonly List<Subscription> _subscriptions = [];

    public IReadOnlyList<Subscription> GetAll()
    {
        lock (_gate)
        {
            return _subscriptions.ToArray();
        }
    }

    public Subscription Add(string url)
    {
        lock (_gate)
        {
            var subscription = new Subscription(url, _subscriptions.Count);
            _subscriptions.Add(subscription);
            return subscription;
        }
    }
}
