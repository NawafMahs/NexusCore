using MediatR;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Machines.Commands.UpdateMachinePartial;

/// <summary>
/// Command to partially update a machine.
/// </summary>
public sealed class UpdateMachinePartialCommand : IRequest<Result>
{
    /// <summary>
    /// Gets or sets the machine ID.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the machine name (optional).
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Gets or sets the machine description (optional).
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the machine location (optional).
    /// </summary>
    public string? Location { get; set; }

    /// <summary>
    /// Gets or sets whether the machine is active (optional).
    /// </summary>
    public bool? IsActive { get; set; }
}

