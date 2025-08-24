using MediatR;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Branches.Commands;

/// <summary>
/// Command to update the phone number of a branch.
/// </summary>
public sealed class UpdateBranchPhoneNumberCommand : IRequest<Result>
{
    /// <summary>
    /// Gets or sets the branch ID.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the new branch phone number.
    /// </summary>
    public string Value { get; set; } = string.Empty;
}
