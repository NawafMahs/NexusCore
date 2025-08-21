using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace NexusCore.Query.Abstractions.Cache;

public class CachingBehavior<TRequest, TResponse>(
    ILogger<CachingBehavior<TRequest, TResponse>> logger,
    IDistributedCache cache) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private static readonly JsonSerializerOptions JsonSerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false,
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    };

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        TResponse finalResponse;

        // Handle cache invalidation and refreshing
        if (request is ICacheInvalidation cacheInvalidation)
        {
            await InvalidateAndRefreshCache(cacheInvalidation, next, cancellationToken);
            finalResponse = await next(); // Make sure to return the final response after cache handling
        }
        else if (request is ICacheable cacheableRequest)
        {
            finalResponse = await HandleCacheableRequest(cacheableRequest, next, cancellationToken);
        }
        else
        {
            // Proceed without caching
            finalResponse = await next();
        }

        return finalResponse;
    }

    private async Task<TResponse> InvalidateAndRefreshCache(
        ICacheInvalidation cacheInvalidation,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        // Invalidate the cache
        await cache.RemoveAsync(cacheInvalidation.CacheKey, cancellationToken);
        logger.LogInformation("Cache invalidated for key: {CacheKey}", cacheInvalidation.CacheKey);

        // Process the request
        var invalidateResponse = await next();

        // Refresh the cache with the new value
        if (invalidateResponse is not null)
        {
            logger.LogInformation("Refreshing cache for key: {CacheKey}", cacheInvalidation.CacheKey);

            try
            {
                var options = new DistributedCacheEntryOptions()
                    .SetSlidingExpiration(TimeSpan.FromMinutes(30))
                    .SetAbsoluteExpiration(TimeSpan.FromMinutes(60));

                var serializedData = JsonSerializer.SerializeToUtf8Bytes(invalidateResponse, JsonSerializerOptions);
                await cache.SetAsync(cacheInvalidation.CacheKey, serializedData, options, cancellationToken);

                logger.LogInformation("Cache refreshed for key: {CacheKey}", cacheInvalidation.CacheKey);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to refresh cache for key: {CacheKey}", cacheInvalidation.CacheKey);
            }
        }
        else
        {
            logger.LogWarning("No response received to refresh cache for key: {CacheKey}", cacheInvalidation.CacheKey);
        }

        return invalidateResponse;
    }

    private async Task<TResponse> HandleCacheableRequest(
        ICacheable cacheableRequest,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (cacheableRequest.ByPassCache)
            return await next();

        var cachedResponse = await cache.GetAsync(cacheableRequest.CacheKey, cancellationToken);

        if (cachedResponse is { })
        {
            try
            {
                var deserializedResponse = JsonSerializer.Deserialize<TResponse>(cachedResponse, JsonSerializerOptions);
                logger.LogInformation("Fetched from cache with key: {CacheKey}", cacheableRequest.CacheKey);

                await cache.RefreshAsync(cacheableRequest.CacheKey, cancellationToken);
                return deserializedResponse!;
            }
            catch (JsonException ex)
            {
                logger.LogError(ex, "Failed to deserialize cached data for key: {CacheKey}", cacheableRequest.CacheKey);
                // Handle the case where deserialization fails by returning null or some fallback response
                return await GetResponseAndAddToCache(next, cacheableRequest, cancellationToken);
            }
        }

        return await GetResponseAndAddToCache(next, cacheableRequest, cancellationToken);
    }

    private async Task<TResponse> GetResponseAndAddToCache(
        RequestHandlerDelegate<TResponse> next,
        ICacheable cacheableRequest,
        CancellationToken cancellationToken)
    {
        var responseFromRequest = await next();

        if (responseFromRequest is not null)
        {
            try
            {
                var slidingExpiration = cacheableRequest.SlidingExpirationInMinutes == 0 ? 30 : cacheableRequest.SlidingExpirationInMinutes;
                var absoluteExpiration = cacheableRequest.AbsoluteExpirationInMinutes == 0 ? 60 : cacheableRequest.AbsoluteExpirationInMinutes;

                var options = new DistributedCacheEntryOptions()
                    .SetSlidingExpiration(TimeSpan.FromMinutes(slidingExpiration))
                    .SetAbsoluteExpiration(TimeSpan.FromMinutes(absoluteExpiration));

                var serializedData = JsonSerializer.SerializeToUtf8Bytes(responseFromRequest, JsonSerializerOptions);
                await cache.SetAsync(cacheableRequest.CacheKey, serializedData, options, cancellationToken);

                logger.LogInformation("Added to cache with key: {CacheKey}", cacheableRequest.CacheKey);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to serialize response for caching.");
            }
        }

        return responseFromRequest;
    }
}
