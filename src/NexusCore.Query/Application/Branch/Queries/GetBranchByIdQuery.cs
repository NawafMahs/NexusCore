using MediatR;
using NexusCore.Core.SharedKernel;
using NexusCore.Query.QueriesModel.Branch;

namespace NexusCore.Query.Application.Branch.Queries;

/// <summary>
/// Query to retrieve a specific branch by its ID.
/// </summary>
/// <param name="Id">The ID of the branch to retrieve.</param>
public record GetBranchByIdQuery(Guid Id) : IRequest<Result<BranchQueryModel>>;
