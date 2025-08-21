using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace NexusCore.Query.Extensions;

public static class DistributedCacheExtensions
{
    public static async Task<T> GetOrCreateAsync<T>(this IDistributedCache cache, string key, Func<DistributedCacheEntryOptions, Task<T>> factory)
    {
        var cachedData = await cache.GetStringAsync(key);

        if (string.IsNullOrEmpty(cachedData))
        {
            // If no data in the cache, use the factory method to generate the data
            var options = new DistributedCacheEntryOptions();
            var value = await factory(options);

            var serializedData = JsonSerializer.Serialize(value);
            await cache.SetStringAsync(key, serializedData, options);

            return value;
        }

        // Attempt to deserialize the cached data
        try
        {
            return JsonSerializer.Deserialize<T>(cachedData);
        }
        catch (JsonException)
        {
            // If deserialization fails, log the error and fallback to the factory method
            // Log here if necessary
            var options = new DistributedCacheEntryOptions();
            var value = await factory(options);

            // Re-cache the data in case of failure
            var serializedData = JsonSerializer.Serialize(value);
            await cache.SetStringAsync(key, serializedData, options);

            return value;
        }
    }


    public static async Task SetAsync<T>(this IDistributedCache cache, string key, T value, DistributedCacheEntryOptions options)
    {
        var serializedData = JsonSerializer.Serialize(value);
        await cache.SetStringAsync(key, serializedData, options);
    }
}