using System;
using MediatR;
using NexusCore.Application.Machines.Responses;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Machines.Commands.RegisterMachine;

/// <summary>
/// Command to register a new machine in the system.
/// </summary>
public sealed record RegisterMachineCommand : IRequest<Result<RegisterMachineResponse>>
{
    /// <summary>
    /// Gets the machine name.
    /// </summary>
    public string Name { get; init; } = default!;

    /// <summary>
    /// Gets the unique serial number.
    /// </summary>
    public string SerialNumber { get; init; } = default!;

    /// <summary>
    /// Gets the model number.
    /// </summary>
    public string ModelNumber { get; init; } = default!;

    /// <summary>
    /// Gets the manufacture date.
    /// </summary>
    public DateOnly ManufactureDate { get; init; }

    /// <summary>
    /// Gets the power rating in watts.
    /// </summary>
    public decimal Power { get; init; }

    /// <summary>
    /// Gets the voltage rating in volts.
    /// </summary>
    public decimal Voltage { get; init; }

    /// <summary>
    /// Gets the frequency rating in hertz.
    /// </summary>
    public decimal Frequency { get; init; }

    /// <summary>
    /// Gets the machine address/location.
    /// </summary>
    public string Address { get; init; } = default!;

    /// <summary>
    /// Gets the branch ID where the machine is located.
    /// </summary>
    public Guid BranchId { get; init; }

    /// <summary>
    /// Gets the machine type ID.
    /// </summary>
    public Guid MachineTypeRef { get; init; }

    /// <summary>
    /// Gets optional description.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Gets optional installation date.
    /// </summary>
    public DateOnly? InstallationDate { get; init; }
}

