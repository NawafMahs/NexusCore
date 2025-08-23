using MediatR;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Companies.Entities;

namespace NexusCore.Application.Branches.Queries.GetBranch;

/// <summary>
/// Query to retrieve a specific branch by its ID.
/// </summary>
public class GetBranchQuery : IRequest<Result<Branch>>
{
    /// <summary>
    /// Initializes a new instance of <see cref="GetBranchQuery"/>.
    /// </summary>
    /// <param name="id">The ID of the branch to retrieve.</param>
    public GetBranchQuery(Guid id)
    {
        Id = id;
    }

    /// <summary>
    /// The ID of the branch to retrieve.
    /// </summary>
    public Guid Id { get; init; }
}
