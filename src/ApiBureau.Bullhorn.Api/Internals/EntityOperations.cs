using Microsoft.Extensions.Logging;

namespace ApiBureau.Bullhorn.Api.Internals;

internal class EntityOperations<T>
{
    internal EntityOperations(BullhornHttpClient client, string resourcePath, string defaultFields)
    {
        Client = client;
        ResourcePath = resourcePath;
        DefaultFields = defaultFields;
    }

    protected BullhornHttpClient Client { get; }

    protected string ResourcePath { get; }

    protected string DefaultFields { get; }

    internal async Task<T?> GetByIdAsync(int id, string? fields = null, CancellationToken cancellationToken = default)
    {
        var query = $"entity/{ResourcePath}/{id}?fields={fields ?? DefaultFields}";
        var response = await Client.GetAsync(query, cancellationToken).ConfigureAwait(false);
        var entityResponse = await Client.DeserializeAsync<EntityResponse<T>>(response, cancellationToken).ConfigureAwait(false);

        if (entityResponse is null)
        {
            Client.Logger.LogError("Entity deserialization failed for {ResourcePath}.", ResourcePath);

            return default;
        }

        return entityResponse.Data;
    }

    internal async Task<List<T>> GetByIdsAsync(IEnumerable<int> ids, string? fields = null, CancellationToken cancellationToken = default)
    {
        var idList = ids.ToList();

        if (idList is [var id])
        {
            var entity = await GetByIdAsync(id, fields, cancellationToken).ConfigureAwait(false);

            return entity is null ? [] : [entity];
        }

        var query = $"entity/{ResourcePath}/{string.Join(",", idList)}?fields={fields ?? DefaultFields}";
        var response = await Client.GetAsync(query, cancellationToken).ConfigureAwait(false);
        var entityResponse = await Client.DeserializeAsync<EntityResponse<List<T>>>(response, cancellationToken).ConfigureAwait(false);

        if (entityResponse is null)
        {
            Client.Logger.LogError("Entity deserialization failed for {ResourcePath}.", ResourcePath);
        }

        return entityResponse?.Data ?? [];
    }
}