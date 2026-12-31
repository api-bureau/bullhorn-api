using Microsoft.Extensions.Logging;

namespace ApiBureau.Bullhorn.Api.Endpoints;

public sealed class EventEndpoint
{
    private readonly BullhornHttpClient _client;

    internal EventEndpoint(BullhornHttpClient client, string requestUrl)
    {
        _client = client;
        RequestUrl = requestUrl;
    }

    private string RequestUrl { get; }

    /// <summary>
    /// Lets you subscribe to Bullhorn event types
    /// </summary>
    /// <param name="subscriptionId">Used to retrieve changes, remember this id.</param>
    /// <param name="entityNames">Comma separated entities e.g. "Candidate,ClientContact"</param>
    /// <param name="eventTypes">Comma separated events e.g. "inserted,updated,deleted"</param>
    /// <returns></returns>
    public async Task<EventSubscribeDto?> SubscribeAsync(string subscriptionId, string entityNames, string eventTypes, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(subscriptionId)) throw new ArgumentException(null, nameof(subscriptionId));

        if (string.IsNullOrWhiteSpace(entityNames)) throw new ArgumentException(null, nameof(entityNames));

        if (string.IsNullOrWhiteSpace(eventTypes)) throw new ArgumentException(null, nameof(eventTypes));

        var query = $"{RequestUrl}/subscription/{subscriptionId}?type=entity&names={entityNames}&eventTypes={eventTypes}";

        var response = await _client.ApiPutAsync(query, new StringContent(string.Empty), cancellationToken);

        return await response.DeserializeAsync<EventSubscribeDto>();
    }

    public async Task<EventSubscribeDto?> ReSubscribeAsync(string subscriptionId, string entityNames, string eventTypes, CancellationToken cancellationToken)
    {
        var unsubscribed = await UnSubscribeAsync(subscriptionId, cancellationToken);

        if (unsubscribed != null && unsubscribed.Result) return await SubscribeAsync(subscriptionId, entityNames, eventTypes, cancellationToken);

        return null;
    }

    public async Task<EventUnSubscribeDto?> UnSubscribeAsync(string subscriptionId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(subscriptionId)) throw new ArgumentException(null, nameof(subscriptionId));

        var query = $"{RequestUrl}/subscription/{subscriptionId}";

        var response = await _client.ApiDeleteAsync(query, cancellationToken);

        return await response.DeserializeAsync<EventUnSubscribeDto>();
    }

    /// <summary>
    /// Gets up to 100 new events of a subscription. Bullhorn returns an empty body instead of JSON when there are none,
    /// so catch <see cref="System.Text.Json.JsonException"/> and treat it as no events.
    /// </summary>
    /// <param name="subscriptionId">The id used in <see cref="SubscribeAsync"/>.</param>
    /// <returns>The events, or null when Bullhorn returned an unsuccessful status.</returns>
    /// <exception cref="System.Text.Json.JsonException">The response body is empty or not valid JSON.</exception>
    public async Task<EventsDto?> GetAsync(string subscriptionId, CancellationToken cancellationToken)
    {
        var query = $"{RequestUrl}/subscription/{subscriptionId}?maxEvents=100";

        _client.Logger.LogWarning("Bullhorn returns an empty body instead of JSON when event subscription {SubscriptionId} has no new events, which throws a JsonException. Catch the JsonException and treat it as no events.", subscriptionId);

        var response = await _client.GetAsync(query, cancellationToken);

        return await response.DeserializeAsync<EventsDto>();
    }
}