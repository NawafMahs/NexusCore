using MediatR;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Companies.Commands;

/// <summary>
/// Command to update the active status of a company.
/// </summary>
public sealed class UpdateCompanyStatusCommand : IRequest<Result>
{
    /// <summary>
    /// Gets or sets the company ID.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the new company active status.
    /// </summary>
    public bool Value { get; set; }
}
