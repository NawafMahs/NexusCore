using MediatR;
using NexusCore.Application.Branches.Responses;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Branches.Commands.DeleteBranch;

/// <summary>
/// Command to delete an existing branch.
/// </summary>
public sealed class DeleteBranchCommand : IRequest<Result<DeletedBranchResponse>>
{
    /// <summary>
    /// Initializes a new instance of <see cref="DeleteBranchCommand"/>.
    /// </summary>
    /// <param name="id">Branch ID to delete.</param>
    public DeleteBranchCommand(Guid id)
    {
        Id = id;
    }

    /// <summary>
    /// ID of the branch to delete.
    /// </summary>
    public Guid Id { get; init; }
}
