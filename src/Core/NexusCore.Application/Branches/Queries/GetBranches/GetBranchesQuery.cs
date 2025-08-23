using MediatR;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Companies.Entities;

namespace NexusCore.Application.Branches.Queries.GetBranches;

/// <summary>
/// Query to retrieve all branches, optionally filtered by company ID and/or active status.
/// </summary>
public class GetBranchesQuery : IRequest<Result<List<Branch>>>
{
    /// <summary>
    /// Initializes a new instance of <see cref="GetBranchesQuery"/>.
    /// </summary>
    /// <param name="companyId">Optional company ID to filter branches by company.</param>
    /// <param name="activeOnly">Whether to return only active branches.</param>
    public GetBranchesQuery(Guid? companyId = null, bool activeOnly = false)
    {
        CompanyId = companyId;
        ActiveOnly = activeOnly;
    }

    /// <summary>
    /// The company ID to filter branches by. If null, all branches are returned.
    /// </summary>
    public Guid? CompanyId { get; init; }

    /// <summary>
    /// Whether to return only active branches.
    /// </summary>
    public bool ActiveOnly { get; init; }
}
