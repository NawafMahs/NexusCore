using MediatR;
using NexusCore.Application.Branches.Responses;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Branches.Commands;

/// <summary>
/// Command to create a new branch within a company.
/// </summary>
public sealed class CreateBranchCommand : IRequest<Result<CreatedBranchResponse>>
{
    /// <summary>
    /// Initializes a new instance of <see cref="CreateBranchCommand"/>.
    /// </summary>
    /// <param name="name">Branch name.</param>
    /// <param name="address">Branch address.</param>
    /// <param name="phoneNumber">Branch contact number.</param>
    /// <param name="email">Branch contact email.</param>
    /// <param name="companyId">Associated company ID.</param>
    public CreateBranchCommand(
        string name,
        string address,
        string phoneNumber,
        string email,
        Guid companyId)
    {
        Name = name;
        Address = address;
        PhoneNumber = phoneNumber;
        Email = email;
        CompanyId = companyId;
    }
   
    /// <summary>
    /// Branch name.
    /// </summary>
    public string Name { get; init; }

    /// <summary>
    /// Branch address.
    /// </summary>
    public string Address { get; init; }

    /// <summary>
    /// Branch phone number.
    /// </summary>
    public string PhoneNumber { get; init; }

    /// <summary>
    /// Branch email.
    /// </summary>
    public string Email { get; init; }

    /// <summary>
    /// ID of the company this branch belongs to.
    /// </summary>
    public Guid CompanyId { get; init; }
}