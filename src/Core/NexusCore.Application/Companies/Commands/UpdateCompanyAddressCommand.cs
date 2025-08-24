using MediatR;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Companies.Commands;

/// <summary>
/// Command to update the address of a company.
/// </summary>
public sealed class UpdateCompanyAddressCommand : IRequest<Result>
{
    /// <summary>
    /// Gets or sets the company ID.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the new company address.
    /// </summary>
    public string Value { get; set; } = string.Empty;
}
