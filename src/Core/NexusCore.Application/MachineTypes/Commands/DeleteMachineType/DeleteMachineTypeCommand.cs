using MediatR;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.MachineTypes.Commands.DeleteMachineType;

/// <summary>
/// Command to delete a machine type.
/// </summary>
public sealed record DeleteMachineTypeCommand : IRequest<Result>
{
    /// <summary>
    /// Initializes a new instance of <see cref="DeleteMachineTypeCommand"/>.
    /// </summary>
    /// <param name="id">The machine type ID.</param>
    public DeleteMachineTypeCommand(Guid id)
    {
        Id = id;
    }

    /// <summary>
    /// Gets the machine type ID.
    /// </summary>
    public Guid Id { get; }
}


