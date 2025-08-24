using MediatR;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Branches.Commands;

/// <summary>
/// Command to update the active status of a branch.
/// </summary>
public sealed class UpdateBranchStatusCommand : IRequest<Result>
{
    /// <summary>
    /// Gets or sets the branch ID.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the new branch active status.
    /// </summary>
    public bool Value { get; set; }
}
