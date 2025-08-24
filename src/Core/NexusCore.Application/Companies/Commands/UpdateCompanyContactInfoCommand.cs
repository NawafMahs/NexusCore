using MediatR;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Companies.Commands;

/// <summary>
/// Command to update the contact information of a company.
/// </summary>
public sealed class UpdateCompanyContactInfoCommand : IRequest<Result>
{
    /// <summary>
    /// Gets or sets the company ID.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the company name.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Gets or sets the company address.
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// Gets or sets the company phone number.
    /// </summary>
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// Gets or sets the company email.
    /// </summary>
    public string? Email { get; set; }
}
