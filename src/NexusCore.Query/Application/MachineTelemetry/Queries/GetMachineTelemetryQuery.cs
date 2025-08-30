using MediatR;
using NexusCore.Core.SharedKernel;
using NexusCore.Query.QueriesModel.MachineTelemetry;

namespace NexusCore.Query.Application.MachineTelemetry.Queries;

/// <summary>
/// Query to get machine telemetry with optional filtering and pagination.
/// </summary>
public sealed class GetMachineTelemetryQuery : IRequest<Result<PaginatedList<MachineTelemetryQueryModel>>>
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
    /// Gets or sets whether to return only active telemetry records.
    /// </summary>
    public bool ActiveOnly { get; set; } = false;

    /// <summary>
    /// Gets or sets the search term.
    /// </summary>
    public string? SearchTerm { get; set; }
}
