using MediatR;
using NexusCore.Core.SharedKernel;
using NexusCore.Query.QueriesModel.Company;

namespace NexusCore.Query.Application.Company.Queries;

/// <summary>
/// Query to retrieve companies with optional filtering by active status and pagination.
/// </summary>
/// <param name="ActiveOnly">Whether to return only active companies.</param>
/// <param name="PageNumber">Page number for pagination (starts at 1).</param>
/// <param name="PageSize">Number of items per page.</param>
public record GetCompaniesQuery(
    bool ActiveOnly = false,
    int PageNumber = 1,
    int PageSize = 10
) : IRequest<Result<PaginatedList<CompanyQueryModel>>>;
