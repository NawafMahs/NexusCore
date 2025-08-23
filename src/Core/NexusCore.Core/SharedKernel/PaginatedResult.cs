using Microsoft.EntityFrameworkCore;

namespace NexusCore.Core.SharedKernel;

/// <summary>
/// Represents a paged result that wraps a single value along with pagination metadata.
/// Useful for returning both a single item and its pagination context.
/// </summary>
/// <typeparam name="T">The type of the item contained in the result.</typeparam>
public class PagedResult<T> : Result<T>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PagedResult{T}"/> class.
    /// </summary>
    /// <param name="pagedInfo">The pagination information.</param>
    /// <param name="value">The single value result.</param>
    public PagedResult(PaginatedList<T> pagedInfo, T value) : base(value)
    {
        PagedInfo = pagedInfo;
    }

    /// <summary>
    /// Gets the pagination information of the result.
    /// </summary>
    public PaginatedList<T> PagedInfo { get; }
}

/// <summary>
/// Represents a paginated list of items with metadata such as total count, page size, and navigation helpers.
/// Uses composition instead of inheriting from <see cref="List{T}"/>.
/// </summary>
/// <typeparam name="T">The type of the items in the list.</typeparam>
public class PaginatedList<T>
{
    private readonly List<T> _items;

    /// <summary>
    /// Initializes a new instance of the <see cref="PaginatedList{T}"/> class.
    /// </summary>
    /// <param name="items">The list of items for the current page.</param>
    /// <param name="count">The total number of items.</param>
    /// <param name="pageNumber">The current page number.</param>
    /// <param name="pageSize">The number of items per page.</param>
    public PaginatedList(IEnumerable<T> items, int count, int pageNumber, int pageSize)
    {
        _items = [.. items ?? Enumerable.Empty<T>()];
        TotalCount = count;
        PageSize = pageSize;
        PageIndex = pageNumber;
        TotalPage = (int)Math.Ceiling(count / (double)PageSize);
    }

    /// <summary>
    /// Parameterless constructor for serialization/deserialization purposes.
    /// </summary>
    public PaginatedList()
    {
        _items = new List<T>();
    }

    /// <summary>
    /// Gets the items in the current page.
    /// </summary>
    public IReadOnlyList<T> Items => _items.AsReadOnly();

    /// <summary>
    /// Gets the current page number (1-based).
    /// </summary>
    public int PageIndex { get; private set; }

    /// <summary>
    /// Gets the total number of pages.
    /// </summary>
    public int TotalPage { get; private set; }

    /// <summary>
    /// Gets the number of items per page.
    /// </summary>
    public int PageSize { get; private set; }

    /// <summary>
    /// Gets the total number of items across all pages.
    /// </summary>
    public int TotalCount { get; private set; }

    /// <summary>
    /// Indicates whether there is a previous page available.
    /// </summary>
    public bool HasPreviousPage => PageIndex > 1;

    /// <summary>
    /// Indicates whether there is a next page available.
    /// </summary>
    public bool HasNextPage => PageIndex < TotalPage;

    /// <summary>
    /// Creates a paginated list asynchronously from an <see cref="IQueryable{T}"/>.
    /// </summary>
    /// <param name="source">The queryable data source.</param>
    /// <param name="pageNumber">The page number (1-based).</param>
    /// <param name="pageSize">The number of items per page.</param>
    /// <returns>A task representing the asynchronous operation. The result contains the paginated list.</returns>
    public static async Task<PaginatedList<T>> CreateAsync(IQueryable<T> source, int pageNumber, int pageSize)
    {
        if (pageNumber <= 0) pageNumber = 1;
        if (pageSize <= 0) pageSize = 10;

        var count = await source.CountAsync().ConfigureAwait(false);

        var items = await source
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync()
            .ConfigureAwait(false);

        return new PaginatedList<T>(items, count, pageNumber, pageSize);
    }
}
