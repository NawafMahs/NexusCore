using MediatR;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Branches.Commands;

/// <summary>
/// Command to partially update a branch.
/// </summary>
public sealed class UpdateBranchPartialCommand : IRequest<Result>
{
    /// <summary>
    /// Gets or sets the branch ID.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the branch name (optional).
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Gets or sets the branch address (optional).
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// Gets or sets the branch phone number (optional).
    /// </summary>
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// Gets or sets the branch email (optional).
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// Gets or sets whether the branch is active (optional).
    /// </summary>
    public bool? IsActive { get; set; }
}

