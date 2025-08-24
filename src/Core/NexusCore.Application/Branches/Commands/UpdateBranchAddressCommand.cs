using MediatR;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Branches.Commands;

/// <summary>
/// Command to update the address of a branch.
/// </summary>
public sealed class UpdateBranchAddressCommand : IRequest<Result>
{
    /// <summary>
    /// Gets or sets the branch ID.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the new branch address.
    /// </summary>
    public string Value { get; set; } = string.Empty;
}
