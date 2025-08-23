using MediatR;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Companies.Commands;

/// <summary>
/// Command to create a new company.
/// </summary>
public sealed record CreateCompanyCommand : IRequest<Result<Guid>>
{
    /// <summary>
    /// Initializes a new instance of <see cref="CreateCompanyCommand"/>.
    /// </summary>
    /// <param name="name">Company name.</param>
    /// <param name="address">Company address.</param>
    /// <param name="phoneNumber">Company contact number.</param>
    /// <param name="email">Company contact email.</param>
    public CreateCompanyCommand(
        string name,
        string address,
        string phoneNumber,
        string email)
    {
        Name = name;
        Address = address;
        PhoneNumber = phoneNumber;
        Email = email;
    }

    /// <summary>
    /// Company name.
    /// </summary>
    public string Name { get; init; }

    /// <summary>
    /// Company address.
    /// </summary>
    public string Address { get; init; }

    /// <summary>
    /// Company phone number.
    /// </summary>
    public string PhoneNumber { get; init; }

    /// <summary>
    /// Company email.
    /// </summary>
    public string Email { get; init; }
}