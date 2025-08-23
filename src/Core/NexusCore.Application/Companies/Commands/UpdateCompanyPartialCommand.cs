using MediatR;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Companies.Commands;

/// <summary>
/// Command to partially update a company.
/// </summary>
public sealed class UpdateCompanyPartialCommand : IRequest<Result>
{
    /// <summary>
    /// Gets or sets the company ID.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the company name (optional).
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Gets or sets the company address (optional).
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// Gets or sets the company phone number (optional).
    /// </summary>
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// Gets or sets the company email (optional).
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// Gets or sets whether the company is active (optional).
    /// </summary>
    public bool? IsActive { get; set; }

    /// <summary>
    /// Gets or sets the company website (optional).
    /// </summary>
    public string? Website { get; set; }
}

