using MediatR;
using NexusCore.Core.SharedKernel;
using NexusCore.Query.QueriesModel.Branch;

namespace NexusCore.Query.Application.Branch.Queries;

/// <summary>
/// Query to retrieve branches with optional filtering by company and active status.
/// </summary>
/// <param name="CompanyId">Optional company ID to filter by.</param>
/// <param name="ActiveOnly">Whether to return only active branches.</param>
/// <param name="PageNumber">Page number for pagination (starts at 1).</param>
/// <param name="PageSize">Number of items per page.</param>
public record GetBranchesQuery(
    Guid? CompanyId = null,
    bool ActiveOnly = false,
    int PageNumber = 1,
    int PageSize = 10
) : IRequest<Result<PaginatedList<BranchQueryModel>>>;
