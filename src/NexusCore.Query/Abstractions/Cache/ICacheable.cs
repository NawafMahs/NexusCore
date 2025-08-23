namespace NexusCore.Query.Abstractions.Cache;

/// <summary>
/// Represents a cacheable request or query that can define its caching behavior.
/// Implement this interface on queries or commands that support caching.
/// </summary>
public interface ICacheable
{
    /// <summary>
    /// Gets a value indicating whether the cache should be bypassed.
    /// If <c>true</c>, the caching mechanism will ignore the cache and fetch fresh data.
    /// </summary>
    bool ByPassCache { get; }

    /// <summary>
    /// Gets the unique key used to store/retrieve the cached data.
    /// This key should uniquely identify the request and its parameters.
    /// </summary>
    string CacheKey { get; }

    /// <summary>
    /// Gets the sliding expiration time for the cache entry, in minutes.
    /// The sliding expiration resets every time the cached item is accessed.
    /// </summary>
    int SlidingExpirationInMinutes { get; }

    /// <summary>
    /// Gets the absolute expiration time for the cache entry, in minutes.
    /// The cache entry will be removed after this duration, regardless of access.
    /// </summary>
    int AbsoluteExpirationInMinutes { get; }
}
