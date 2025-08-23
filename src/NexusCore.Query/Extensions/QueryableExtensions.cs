using Microsoft.EntityFrameworkCore;
using NexusCore.Core.SharedKernel;
using System.Linq.Expressions;

namespace NexusCore.Query.Extensions;

public static class QueryableExtensions
{
    /// <summary>
    /// Converts an <see cref="IQueryable{T}"/> into a <see cref="PaginatedList{T}"/> asynchronously
    /// with optional filtering and ordering parsed directly from a query string.
    /// </summary>
    /// <typeparam name="T">The type of the elements.</typeparam>
    /// <param name="source">The queryable source.</param>
    /// <param name="pageNumber">The page number (1-based).</param>
    /// <param name="pageSize">The number of items per page.</param>
    /// <param name="filter">Optional filter expression (WHERE).</param>
    /// <param name="sortQuery">Sorting query string (e.g., "LastName,-FirstName").</param>
    /// <returns>A task representing the asynchronous operation. The result contains the paginated list.</returns>
    public static async Task<PaginatedList<T>> ToPaginatedListAsync<T>(
        this IQueryable<T> source,
        int pageNumber,
        int pageSize,
        Expression<Func<T, bool>>? filter = null,
        string? sortQuery = null)
    {
        if (pageNumber <= 0) pageNumber = 1;
        if (pageSize <= 0) pageSize = 10;

        // Apply filter if exists
        if (filter != null)
        {
            source = source.Where(filter);
        }

        // Parse sort query: "LastName,-FirstName"
        var orderBy = ParseSortQuery<T>(sortQuery);

        // Apply ordering if any
        if (orderBy.Length > 0)
        {
            IOrderedQueryable<T>? orderedQuery = null;

            for (int i = 0; i < orderBy.Length; i++)
            {
                var (propertyName, descending) = orderBy[i];

                var parameter = Expression.Parameter(typeof(T), "x");
                var property = Expression.PropertyOrField(parameter, propertyName);
                var lambda = Expression.Lambda<Func<T, object>>(
                    Expression.Convert(property, typeof(object)), parameter);

                if (i == 0)
                {
                    orderedQuery = descending
                        ? source.OrderByDescending(lambda)
                        : source.OrderBy(lambda);
                }
                else
                {
                    orderedQuery = descending
                        ? orderedQuery!.ThenByDescending(lambda)
                        : orderedQuery!.ThenBy(lambda);
                }
            }

            if (orderedQuery != null)
                source = orderedQuery;
        }

        var count = await source.CountAsync().ConfigureAwait(false);

        var items = await source
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync()
            .ConfigureAwait(false);

        return new PaginatedList<T>(items, count, pageNumber, pageSize);
    }

    /// <summary>
    /// Parses a sort query string into an array of (PropertyName, Descending).
    /// </summary>
    private static (string PropertyName, bool Descending)[] ParseSortQuery<T>(string? sortQuery)
    {
        if (string.IsNullOrWhiteSpace(sortQuery))
            return Array.Empty<(string, bool)>();

        return sortQuery
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(s => s.Trim())
            .Select(s =>
                s.StartsWith("-")
                    ? (s.Substring(1), true)   // "-Name" → (Name, DESC)
                    : (s, false))              // "Name" → (Name, ASC)
            .ToArray();
    }
 
}
