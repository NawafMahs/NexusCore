using MediatR;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Companies.Commands;

/// <summary>
/// Command to update the phone number of a company.
/// </summary>
public sealed class UpdateCompanyPhoneNumberCommand : IRequest<Result>
{
    /// <summary>
    /// Gets or sets the company ID.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the new company phone number.
    /// </summary>
    public string Value { get; set; } = string.Empty;
}
