using MediatR;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Companies.Commands;

/// <summary>
/// Command to delete (deactivate) an existing company.
/// </summary>
public sealed record DeleteCompanyCommand : IRequest<Result<bool>>
{
    /// <summary>
    /// Initializes a new instance of <see cref="DeleteCompanyCommand"/>.
    /// </summary>
    /// <param name="id">Company ID to delete.</param>
    public DeleteCompanyCommand(Guid id)
    {
        Id = id;
    }

    /// <summary>
    /// ID of the company to delete.
    /// </summary>
    public Guid Id { get; init; }
}
