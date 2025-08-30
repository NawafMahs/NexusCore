using MediatR;
using NexusCore.Core.SharedKernel;
using NexusCore.Query.QueriesModel.MachineType;

namespace NexusCore.Query.Application.MachineType.Queries;

/// <summary>
/// Query to get machine types with optional filtering and pagination.
/// </summary>
public sealed class GetMachineTypesQuery : IRequest<Result<PaginatedList<MachineTypeQueryModel>>>
{
    /// <summary>
    /// Gets or sets the page number.
    /// </summary>
    public int PageNumber { get; set; } = 1;

    /// <summary>
    /// Gets or sets the page size.
    /// </summary>
    public int PageSize { get; set; } = 10;

    /// <summary>
    /// Gets or sets whether to return only active machine types.
    /// </summary>
    public bool ActiveOnly { get; set; } = false;

    /// <summary>
    /// Gets or sets the search term for machine type name or description.
    /// </summary>
    public string? SearchTerm { get; set; }

    /// <summary>
    /// Gets or sets the manufacturer to filter by.
    /// </summary>
    public string? Manufacturer { get; set; }

    /// <summary>
    /// Gets or sets the model series to filter by.
    /// </summary>
    public string? ModelSeries { get; set; }
}


