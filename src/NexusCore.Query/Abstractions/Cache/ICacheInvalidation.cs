namespace NexusCore.Query.Abstractions.Cache;

public interface ICacheInvalidation
{
    string CacheKey { get; }
}