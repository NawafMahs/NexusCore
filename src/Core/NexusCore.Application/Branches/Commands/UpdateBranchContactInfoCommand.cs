using MediatR;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Branches.Commands;

/// <summary>
/// Command to update the contact information of a branch.
/// </summary>
public sealed class UpdateBranchContactInfoCommand : IRequest<Result>
{
    /// <summary>
    /// Gets or sets the branch ID.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the branch name.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Gets or sets the branch address.
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// Gets or sets the branch phone number.
    /// </summary>
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// Gets or sets the branch email.
    /// </summary>
    public string? Email { get; set; }
}
