using MediatR;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Companies.Commands;

/// <summary>
/// Command to update an existing company.
/// </summary>
public sealed record UpdateCompanyCommand : IRequest<Result<Guid>>
{
    /// <summary>
    /// Initializes a new instance of <see cref="UpdateCompanyCommand"/>.
    /// </summary>
    /// <param name="id">Company ID to update.</param>
    /// <param name="name">Updated company name.</param>
    /// <param name="address">Updated company address.</param>
    /// <param name="phoneNumber">Updated company contact number.</param>
    /// <param name="email">Updated company contact email.</param>
    public UpdateCompanyCommand(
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
    /// ID of the company to update.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Updated company name.
    /// </summary>
    public string Name { get; init; }

    /// <summary>
    /// Updated company address.
    /// </summary>
    public string Address { get; init; }

    /// <summary>
    /// Updated company phone number.
    /// </summary>
    public string PhoneNumber { get; init; }

    /// <summary>
    /// Updated company email.
    /// </summary>
    public string Email { get; init; }
}
