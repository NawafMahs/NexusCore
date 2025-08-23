using MediatR;
using NexusCore.Application.Branches.Responses;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Branches.Commands.UpdateBranch;

/// <summary>
/// Command to update an existing branch.
/// </summary>
public sealed class UpdateBranchCommand : IRequest<Result<UpdatedBranchResponse>>
{
    /// <summary>
    /// Initializes a new instance of <see cref="UpdateBranchCommand"/>.
    /// </summary>
    /// <param name="id">Branch ID to update.</param>
    /// <param name="name">Updated branch name.</param>
    /// <param name="address">Updated branch address.</param>
    /// <param name="phoneNumber">Updated branch contact number.</param>
    /// <param name="email">Updated branch contact email.</param>
    public UpdateBranchCommand(
        Guid id,
        string name,
        string address,
        string phoneNumber,
        string email)
    {
        Id = id;
        Name = name;
        Address = address;
        PhoneNumber = phoneNumber;
        Email = email;
    }

    /// <summary>
    /// ID of the branch to update.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Updated branch name.
    /// </summary>
    public string Name { get; init; }

    /// <summary>
    /// Updated branch address.
    /// </summary>
    public string Address { get; init; }

    /// <summary>
    /// Updated branch phone number.
    /// </summary>
    public string PhoneNumber { get; init; }

    /// <summary>
    /// Updated branch email.
    /// </summary>
    public string Email { get; init; }
}
