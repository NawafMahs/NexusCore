using MediatR;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Branches.Commands;

/// <summary>
/// Command to update the name of a branch.
/// </summary>
public sealed class UpdateBranchNameCommand : IRequest<Result>
{
    /// <summary>
    /// Gets or sets the branch ID.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the new branch name.
    /// </summary>
    public string Value { get; set; } = string.Empty;
}
