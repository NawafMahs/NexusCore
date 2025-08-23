using MediatR;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Machines.Commands.DeleteMachine;

/// <summary>
/// Command to delete a machine.
/// </summary>
public sealed class DeleteMachineCommand : IRequest<Result>
{
    /// <summary>
    /// Initializes a new instance of <see cref="DeleteMachineCommand"/>.
    /// </summary>
    /// <param name="id">The machine ID to delete.</param>
    public DeleteMachineCommand(Guid id)
    {
        Id = id;
    }

    /// <summary>
    /// Gets the machine ID to delete.
    /// </summary>
    public Guid Id { get; }
}

