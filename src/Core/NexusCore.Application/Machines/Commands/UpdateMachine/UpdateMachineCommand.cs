using MediatR;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Machines.Commands.UpdateMachine;

/// <summary>
/// Command to update a machine.
/// </summary>
public sealed class UpdateMachineCommand : IRequest<Result>
{
    /// <summary>
    /// Gets or sets the machine ID.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the machine serial number.
    /// </summary>
    public string SerialNumber { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the machine name.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the machine description.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the machine location.
    /// </summary>
    public string? Location { get; set; }

    /// <summary>
    /// Gets or sets whether the machine is active.
    /// </summary>
    public bool IsActive { get; set; }
}

